using System;
using System.Collections.Generic;
using System.Linq;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Blasts;
using ElementalBombs.Core.Enemies;
using ElementalBombs.Core.Events;

namespace ElementalBombs.Core;

/// <content>What explosions do to the arena and to whoever is in it.</content>
public sealed partial class StageRun
{
    /// <summary>Frozen enemies on their way to something hard.</summary>
    private readonly HashSet<Enemy> _shattering = new();

    /// <summary>Fire on its way to a neighbor.</summary>
    private readonly record struct Spark(Cell Cell, float SecondsLeft, bool OnlyOil);

    private void BurnFuses(float dt)
    {
        // A copy: explosions change the list. Bombs triggered now go off in a later step.
        foreach (var bomb in _bombs.ToArray())
        {
            if (bomb.Tick(dt))
            {
                _bombs.Remove(bomb);
                Explode(bomb);
            }
        }
    }

    private void Explode(Bomb bomb)
    {
        var profile = BlastCatalog.Get(bomb.Kind);
        var cells = PlanBlast(bomb.Cell, bomb.Kind);
        _blasts.Add(new ActiveBlast(bomb.Kind, bomb.Cell, cells, Rules.BlastSeconds));
        _longestChain = Math.Max(_longestChain, bomb.ChainLink);
        _events.Publish(new BombExploded(bomb.Kind, bomb.Cell, cells, bomb.ChainLink));

        if (bomb.Kind == BlastKind.Steam)
        {
            foreach (var cell in cells.Where(Map.IsOpen))
            {
                _steam[cell.X, cell.Y] = Rules.SteamSeconds;
            }

            return;
        }

        // Other bombs first, while the arena is as the explosion found it.
        foreach (var other in _bombs)
        {
            if (cells.Contains(other.Cell))
            {
                other.Trigger(bomb.Kind, bomb.ChainLink, Rules.ChainDelaySeconds);
            }
        }

        foreach (var cell in cells)
        {
            React(cell, profile);
        }

        foreach (var enemy in _enemies.ToArray())
        {
            if (cells.Contains(enemy.Cell))
            {
                HitEnemy(enemy, bomb.Kind);
            }
        }

        if (profile.Pushes)
        {
            Push(bomb.Cell, profile);
        }
    }

    /// <summary>The chemistry of one cell.</summary>
    private void React(Cell cell, BlastProfile blast)
    {
        if (blast.Freezes)
        {
            Freeze(cell);
        }

        if (blast.Burns)
        {
            Burn(cell);
        }

        if (blast.BreaksMetal && Map.BlockAt(cell) == Block.Metal)
        {
            Destroy(cell);
        }

        if (blast.Shocks && Map.BlockAt(cell) == Block.Generator)
        {
            Power(cell);
        }

        if (blast.Pushes)
        {
            _steam[cell.X, cell.Y] = 0f;
        }
    }

    private void Freeze(Cell cell)
    {
        _burning[cell.X, cell.Y] = 0f;
        if (Map.BlockAt(cell) == Block.Flame)
        {
            Destroy(cell);
        }

        if (Map.FloorAt(cell) is Floor.Water or Floor.Puddle)
        {
            Map.SetFloor(cell, Map.FloorAt(cell) == Floor.Water ? Floor.Ice : Floor.Frost);
            _events.Publish(new WaterChanged(cell, Froze: true));
        }
    }

    private void Burn(Cell cell)
    {
        switch (Map.BlockAt(cell))
        {
            case Block.Crate:
                Destroy(cell);
                SparkAround(cell, onlyOil: true);
                return;
            case Block.IceBlock:
                Destroy(cell);
                Map.SetFloor(cell, Floor.Puddle);
                return;
            case not Block.None:
                return;
        }

        switch (Map.FloorAt(cell))
        {
            case Floor.Ice:
                Map.SetFloor(cell, Floor.Water);
                _events.Publish(new WaterChanged(cell, Froze: false));
                break;
            case Floor.Frost:
                Map.SetFloor(cell, Floor.Puddle);
                _events.Publish(new WaterChanged(cell, Froze: false));
                break;
            case Floor.Puddle:
                Map.SetFloor(cell, Floor.Plain);
                break;
            case Floor.Oil when BurningAt(cell) <= 0f:
                _burning[cell.X, cell.Y] = Rules.OilSeconds;
                BombAt(cell)?.Trigger(BlastKind.Fire, 1, Rules.ChainDelaySeconds);
                SparkAround(cell, onlyOil: false);
                _events.Publish(new OilIgnited(cell));
                break;
        }
    }

    private void SparkAround(Cell cell, bool onlyOil)
    {
        foreach (var direction in Directions.All)
        {
            _sparks.Add(new Spark(cell.Step(direction), Rules.SpreadSeconds, onlyOil));
        }
    }

    private void SpreadFire(float dt)
    {
        for (var i = _sparks.Count - 1; i >= 0; i--)
        {
            var spark = _sparks[i] with { SecondsLeft = _sparks[i].SecondsLeft - dt };
            if (spark.SecondsLeft > 0f)
            {
                _sparks[i] = spark;
                continue;
            }

            _sparks.RemoveAt(i);
            var isOil = Map.IsOpen(spark.Cell) && Map.FloorAt(spark.Cell) == Floor.Oil;
            if (isOil || (!spark.OnlyOil && Map.BlockAt(spark.Cell) == Block.Crate))
            {
                Burn(spark.Cell);
            }
        }

        foreach (var cell in ArenaMap.Cells)
        {
            if (_burning[cell.X, cell.Y] <= 0f)
            {
                continue;
            }

            _burning[cell.X, cell.Y] -= dt;
            if (_burning[cell.X, cell.Y] <= 0f)
            {
                _burning[cell.X, cell.Y] = 0f;
                Map.SetFloor(cell, Floor.Plain);
            }
        }
    }

    private void AgeSteam(float dt)
    {
        foreach (var cell in ArenaMap.Cells)
        {
            _steam[cell.X, cell.Y] = MathF.Max(0f, _steam[cell.X, cell.Y] - dt);
        }
    }

    private void AgeBlasts(float dt)
    {
        for (var i = _blasts.Count - 1; i >= 0; i--)
        {
            _blasts[i].Tick(dt);
            if (_blasts[i].SecondsLeft <= 0f)
            {
                _blasts.RemoveAt(i);
            }
        }
    }

    private void Destroy(Cell cell)
    {
        var block = Map.BlockAt(cell);
        Map.SetBlock(cell, Block.None);
        _events.Publish(new BlockDestroyed(block, cell));
    }

    private void Power(Cell cell)
    {
        if (!_powered.Add(cell))
        {
            return;
        }

        _events.Publish(new GeneratorPowered(cell, GeneratorsLeft));
        if (GeneratorsLeft > 0)
        {
            return;
        }

        foreach (var door in ArenaMap.Cells.Where(door => Map.BlockAt(door) == Block.Door))
        {
            Map.SetBlock(door, Block.None);
        }

        _events.Publish(new DoorsOpened());
    }

    /// <summary>Wind: along each arm, whatever is farther moves first, so it leaves room for the rest.</summary>
    private void Push(Cell origin, BlastProfile blast)
    {
        var reach = blast.Reach(Rules.BlastRange);
        foreach (var direction in Directions.All)
        {
            var arm = BlastPlanner.Arm(Map, origin, direction, reach).Reverse().ToList();
            foreach (var cell in arm)
            {
                if (Map.BlockAt(cell) == Block.Crate)
                {
                    PushCrate(cell, direction);
                }

                foreach (var enemy in _enemies.ToArray())
                {
                    if (enemy.Cell == cell && !enemy.IsSliding)
                    {
                        PushEnemy(enemy, direction);
                    }
                }
            }
        }
    }

    private void PushCrate(Cell from, Direction direction)
    {
        var to = from;
        var sank = false;
        for (var step = 0; step < Rules.PushCells && !sank; step++)
        {
            var next = to.Step(direction);
            var isTaken = !Map.IsOpen(next) || BombAt(next) is not null || next == Map.Exit || next == Map.Start
                || next == _player.Cell || _enemies.Any(enemy => enemy.Cell == next);
            if (isTaken)
            {
                break;
            }

            to = next;
            sank = Map.FloorAt(next) == Floor.Water;
        }

        if (to == from)
        {
            return;
        }

        Map.SetBlock(from, Block.None);
        if (sank)
        {
            Map.SetFloor(to, Floor.Planks);
        }
        else
        {
            Map.SetBlock(to, Block.Crate);
        }

        _events.Publish(new CratePushed(from, to, sank));
    }

    /// <summary>
    /// Pushes an enemy. On its feet it slides a few cells; frozen, it slides until something stops
    /// it, and shatters if that something is hard.
    /// </summary>
    private void PushEnemy(Enemy enemy, Direction direction)
    {
        var to = enemy.Cell;
        var longest = enemy.IsFrozen ? ArenaMap.Width : Rules.PushCells;
        for (var step = 0; step < longest; step++)
        {
            var next = to.Step(direction);
            if (!Map.IsOpen(next) || BombAt(next) is not null || next == Map.Exit)
            {
                if (enemy.IsFrozen)
                {
                    _shattering.Add(enemy);
                    if (to == enemy.Cell)
                    {
                        // Already against the wall: there is no slide to wait for.
                        _shattering.Remove(enemy);
                        Defeat(enemy, HarmCause.Shattered);
                        return;
                    }
                }

                break;
            }

            to = next;
            if (Map.FloorAt(next) == Floor.Water)
            {
                break;
            }
        }

        enemy.Stun(SlideDazeSeconds);
        enemy.Slide(to);
    }

    /// <summary>A pushed enemy takes a moment to recover its balance.</summary>
    private const float SlideDazeSeconds = 0.8f;

    private void HitEnemy(Enemy enemy, BlastKind kind)
    {
        var floor = Map.FloorAt(enemy.Cell);
        var effect = enemy.EffectOf(kind, floor is Floor.Puddle or Floor.Water);
        switch (effect)
        {
            case HitEffect.Defeated:
                Defeat(enemy, HarmCause.Blast);
                break;
            case HitEffect.Frozen:
                if (!enemy.IsFrozen)
                {
                    _events.Publish(new EnemyHeld(enemy.Kind, enemy.Position, effect));
                }

                enemy.Freeze(Rules.FreezeSeconds);
                break;
            case HitEffect.Stunned:
                if (enemy.StunLeft <= 0f)
                {
                    _events.Publish(new EnemyHeld(enemy.Kind, enemy.Position, effect));
                }

                enemy.Stun(Rules.StunSeconds);
                break;
        }
    }

    /// <summary>An explosion lasts a moment, and oil burns for longer: walking into them hurts too.</summary>
    private void HarmWhoStandsInDanger()
    {
        foreach (var blast in _blasts.ToArray())
        {
            foreach (var enemy in _enemies.ToArray())
            {
                if (blast.Cells.Contains(enemy.Cell))
                {
                    HitEnemy(enemy, blast.Kind);
                }
            }

            if (BlastCatalog.Get(blast.Kind).HurtsPlayer && blast.Cells.Contains(_player.Cell))
            {
                BlastPlayer(HarmCause.Blast);
            }
        }

        foreach (var enemy in _enemies.ToArray())
        {
            if (BurningAt(enemy.Cell) > 0f && enemy.EffectOf(BlastKind.Fire, false) == HitEffect.Defeated)
            {
                Defeat(enemy, HarmCause.BurningOil);
            }
        }

        if (BurningAt(_player.Cell) > 0f)
        {
            BlastPlayer(HarmCause.BurningOil);
        }
    }

    private void BlastPlayer(HarmCause cause)
    {
        if (ShieldLeft <= 0f)
        {
            HurtPlayer(cause);
        }
    }
}
