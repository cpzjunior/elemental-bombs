using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Blasts;
using ElementalBombs.Core.Enemies;
using ElementalBombs.Core.Events;

namespace ElementalBombs.Core;

/// <summary>
/// The rules of one attempt at a stage. It receives commands and time, changes the arena and
/// publishes events; it knows nothing about screens, sounds or keys. This file holds the flow of
/// a step and the player; <c>StageRun.Reactions.cs</c> holds what explosions do.
/// </summary>
public sealed partial class StageRun : IEnemyView
{
    /// <summary>Longest step the rules accept: a hiccup slows the game down instead of breaking it.</summary>
    public const float MaxStepSeconds = 1f / 30f;

    /// <summary>Closer than this, in cells, an enemy touches the player.</summary>
    private const float TouchDistance = 0.62f;

    private readonly IEventBus _events;
    private readonly Dictionary<Element, int> _ammo;
    private readonly List<Bomb> _bombs = new();
    private readonly List<ActiveBlast> _blasts = new();
    private readonly List<Enemy> _enemies;
    private readonly GridWalker _player;
    private readonly HashSet<Cell> _powered = new();
    private readonly int _generators;
    private readonly float[,] _burning = new float[ArenaMap.Width, ArenaMap.Height];
    private readonly float[,] _steam = new float[ArenaMap.Width, ArenaMap.Height];
    private readonly List<Spark> _sparks = new();
    private int[,]? _stepsToPlayer;
    private int _longestChain;
    private bool _outOfBombsSaid;

    /// <summary>Starts a run.</summary>
    /// <param name="map">The arena; the run changes it, so it must be a fresh one.</param>
    /// <param name="rules">Numbers of the stage.</param>
    /// <param name="events">Where to publish what happens.</param>
    /// <param name="seed">Same seed and same commands: same run.</param>
    public StageRun(ArenaMap map, RunRules rules, IEventBus events, int seed)
    {
        Map = map;
        Rules = rules;
        _events = events;
        Random = new Random(seed);
        LivesLeft = rules.Lives;
        _ammo = Enum.GetValues<Element>().ToDictionary(element => element, rules.BombsOf);
        Selected = rules.Elements.FirstOrDefault();
        _enemies = map.Enemies.Select(spawn => new Enemy(spawn)).ToList();
        EnemiesTotal = _enemies.Count;
        _generators = map.Count(Block.Generator);
        _player = new GridWalker(map.Start);
        IsExitOpen = rules.Objective == Objective.ReachExit || _enemies.Count == 0;
    }

    /// <summary>The arena, as it is now.</summary>
    public ArenaMap Map { get; }

    /// <summary>Numbers of the stage.</summary>
    public RunRules Rules { get; }

    /// <summary>Seeded randomness of the run.</summary>
    public Random Random { get; }

    /// <summary>The player.</summary>
    public GridWalker Player => _player;

    /// <summary>Bombs waiting to explode.</summary>
    public IReadOnlyList<Bomb> Bombs => _bombs;

    /// <summary>Explosions still on the arena.</summary>
    public IReadOnlyList<ActiveBlast> Blasts => _blasts;

    /// <summary>Enemies left.</summary>
    public IReadOnlyList<Enemy> Enemies => _enemies;

    /// <summary>Enemies at the start.</summary>
    public int EnemiesTotal { get; }

    /// <summary>Generators still off; the doors open when there are none.</summary>
    public int GeneratorsLeft => _generators - _powered.Count;

    /// <summary>Lives left.</summary>
    public int LivesLeft { get; private set; }

    /// <summary>Element of the next bomb.</summary>
    public Element Selected { get; private set; }

    /// <summary>Bombs dropped so far.</summary>
    public int BombsUsed { get; private set; }

    /// <summary>Length of the run so far.</summary>
    public float ElapsedSeconds { get; private set; }

    /// <summary>Seconds without harm left (after losing a life).</summary>
    public float ShieldLeft { get; private set; }

    /// <summary>True if the exit can be used.</summary>
    public bool IsExitOpen { get; private set; }

    /// <summary>Final numbers, or null while the run goes on.</summary>
    public RunResult? Result { get; private set; }

    /// <summary>True once the run has ended.</summary>
    public bool IsOver => Result is not null;

    /// <summary>True if every bomb is gone and nothing is about to explode.</summary>
    public bool IsOutOfBombs => _bombs.Count == 0 && _blasts.Count == 0 && _ammo.Values.All(left => left == 0);

    /// <summary>True while explosions, fuses or fires are at work.</summary>
    public bool IsBusy => _bombs.Count > 0 || _blasts.Count > 0 || _sparks.Count > 0 || ArenaMap.Cells.Any(cell => BurningAt(cell) > 0f);

    /// <inheritdoc />
    Cell? IEnemyView.PlayerCell => ShieldLeft > 0f || SteamAt(_player.Cell) > 0f ? null : _player.Cell;

    /// <summary>Bombs left of an element (<see cref="RunRules.Unlimited"/> if they never end).</summary>
    /// <param name="element">Which element.</param>
    public int AmmoOf(Element element) => _ammo[element];

    /// <summary>Seconds of fire left on a cell of oil.</summary>
    /// <param name="cell">A cell inside the arena.</param>
    public float BurningAt(Cell cell) => _burning[cell.X, cell.Y];

    /// <summary>Seconds of steam left on a cell.</summary>
    /// <param name="cell">A cell inside the arena.</param>
    public float SteamAt(Cell cell) => _steam[cell.X, cell.Y];

    /// <summary>True if the generator on a cell is on.</summary>
    /// <param name="cell">Any cell.</param>
    public bool IsPowered(Cell cell) => _powered.Contains(cell);

    /// <summary>True if the player may walk into a cell.</summary>
    /// <param name="cell">Any cell.</param>
    public bool CanPlayerEnter(Cell cell) => Map.IsWalkable(cell) && BombAt(cell) is null;

    /// <summary>Cells an explosion would reach now (danger preview and bot).</summary>
    /// <param name="origin">Cell of the bomb.</param>
    /// <param name="kind">Which explosion.</param>
    public List<Cell> PlanBlast(Cell origin, BlastKind kind) =>
        BlastPlanner.Plan(Map, origin, kind, Rules.BlastRange, _enemies.Select(enemy => enemy.Cell));

    /// <summary>Advances the run.</summary>
    /// <param name="deltaSeconds">Duration of the step.</param>
    /// <param name="command">What the player wants.</param>
    public void Update(float deltaSeconds, RunCommand command)
    {
        var dt = MathF.Min(deltaSeconds, MaxStepSeconds);
        if (IsOver)
        {
            // The last explosion fades behind the final message.
            AgeBlasts(dt);
            return;
        }

        ElapsedSeconds += dt;
        ShieldLeft = MathF.Max(0f, ShieldLeft - dt);
        _stepsToPlayer = null;

        ObeySelection(command);
        if (command.DropBomb)
        {
            DropBomb();
        }

        var (first, second) = Directions.Split(command.Direction, _player.Facing);
        _player.Walk(Rules.PlayerSpeed * dt, first, second, CanPlayerEnter);

        BurnFuses(dt);
        SpreadFire(dt);
        AgeSteam(dt);
        MoveEnemies(dt);
        AgeBlasts(dt);
        HarmWhoStandsInDanger();
        CheckTouch();
        CheckDeepWater();
        CheckExit();

        if (!_outOfBombsSaid && !IsOver && BombsUsed > 0 && IsOutOfBombs)
        {
            _outOfBombsSaid = true;
            _events.Publish(new OutOfBombs());
        }
    }

    /// <summary>Debug only: ends the run at once, through the same events as a real ending.</summary>
    /// <param name="cleared">True to win.</param>
    public void ForceEnd(bool cleared)
    {
        if (!IsOver)
        {
            End(cleared, cleared ? null : HarmCause.Blast);
        }
    }

    /// <inheritdoc />
    int IEnemyView.StepsToPlayer(Cell from)
    {
        // One search per step serves every enemy.
        _stepsToPlayer ??= ArenaPaths.Distances(_player.Cell, Map.IsWalkable);
        return _stepsToPlayer[from.X, from.Y];
    }

    /// <inheritdoc />
    bool IEnemyView.CanEnemyEnter(Enemy enemy, Cell cell) =>
        Map.IsWalkable(cell)
        && cell != Map.Exit
        && BombAt(cell) is null
        && (enemy.Profile.FireProof || BurningAt(cell) <= 0f);

    private Bomb? BombAt(Cell cell)
    {
        foreach (var bomb in _bombs)
        {
            if (bomb.Cell == cell)
            {
                return bomb;
            }
        }

        return null;
    }

    private void ObeySelection(RunCommand command)
    {
        var wanted = command.Select;
        if (command.Cycle != 0)
        {
            var elements = Rules.Elements.ToList();
            var index = elements.IndexOf(Selected);
            wanted = elements.Count == 0 ? null : elements[(index + command.Cycle + elements.Count) % elements.Count];
        }

        if (wanted is { } element && element != Selected && Rules.BombsOf(element) != 0)
        {
            Selected = element;
            _events.Publish(new ElementSelected(element));
        }
    }

    private void DropBomb()
    {
        var cell = _player.Cell;
        if (_ammo[Selected] == 0 || _bombs.Count >= Rules.MaxActiveBombs || BombAt(cell) is not null || cell == Map.Exit)
        {
            _events.Publish(new BombDenied());
            return;
        }

        if (_ammo[Selected] > 0)
        {
            _ammo[Selected]--;
        }

        BombsUsed++;
        _bombs.Add(new Bomb(Selected, cell, Rules.FuseSeconds));
        _events.Publish(new BombDropped(Selected, cell));
    }

    private void MoveEnemies(float dt)
    {
        foreach (var enemy in _enemies.ToArray())
        {
            var wasFrozen = enemy.IsFrozen;
            if (enemy.Update(dt, this) && wasFrozen && _shattering.Remove(enemy))
            {
                Defeat(enemy, HarmCause.Shattered);
            }
        }
    }

    private void CheckTouch()
    {
        if (ShieldLeft > 0f || IsOver)
        {
            return;
        }

        foreach (var enemy in _enemies)
        {
            if (enemy.IsDangerous && Vector2.Distance(enemy.Position, _player.Position) < TouchDistance)
            {
                HurtPlayer(HarmCause.Touch);
                return;
            }
        }
    }

    /// <summary>Ice melted under somebody, or the wind threw them in.</summary>
    private void CheckDeepWater()
    {
        foreach (var enemy in _enemies.ToArray())
        {
            if (!enemy.IsSliding && !Map.IsWalkable(enemy.Cell) && Map.FloorAt(enemy.Cell) == Floor.Water)
            {
                Defeat(enemy, HarmCause.Drowned);
            }
        }

        if (!IsOver && Map.FloorAt(_player.Cell) == Floor.Water)
        {
            // The shield protects from harm, but nobody can stand on water.
            HurtPlayer(HarmCause.Drowned);
        }
    }

    private void CheckExit()
    {
        if (!IsOver && IsExitOpen && _player.Cell == Map.Exit)
        {
            End(true, null);
        }
    }

    private void HurtPlayer(HarmCause cause)
    {
        if (IsOver)
        {
            return;
        }

        LivesLeft--;
        _events.Publish(new PlayerHurt(_player.Position, cause, LivesLeft));
        if (LivesLeft <= 0)
        {
            End(false, cause);
            return;
        }

        _player.Place(Map.Start);
        ShieldLeft = Rules.ShieldSeconds;
    }

    private void Defeat(Enemy enemy, HarmCause cause)
    {
        if (!_enemies.Remove(enemy))
        {
            return;
        }

        _events.Publish(new EnemyDefeated(enemy.Kind, enemy.Position, cause, _enemies.Count));
        if (_enemies.Count == 0 && !IsExitOpen)
        {
            IsExitOpen = true;
            _events.Publish(new ExitOpened(Map.Exit));
        }
    }

    private void End(bool cleared, HarmCause? cause)
    {
        Result = new RunResult(cleared, ElapsedSeconds, BombsUsed, _longestChain, Rules.ParSeconds, Rules.ParBombs);
        _events.Publish(new RunEnded(Result, _player.Position, cause));
    }
}
