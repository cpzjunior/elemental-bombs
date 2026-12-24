using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Blasts;
using ElementalBombs.Core.Enemies;

namespace ElementalBombs.Core.Controllers;

/// <summary>How well a bot plays.</summary>
/// <param name="Name">Name shown in the balance reports.</param>
/// <param name="ReactionSeconds">Time it takes to notice a new danger.</param>
/// <param name="SlipChance">Chance of freezing for a moment after dropping a bomb.</param>
/// <param name="PersonalSpace">Steps it tries to keep from enemies.</param>
public sealed record BotProfile(string Name, float ReactionSeconds, float SlipChance, int PersonalSpace)
{
    /// <summary>Somebody who has never played.</summary>
    public static BotProfile Weak { get; } = new("weak", 0.5f, 0.15f, 0);

    /// <summary>A usual player.</summary>
    public static BotProfile Medium { get; } = new("medium", 0.2f, 0.03f, 1);

    /// <summary>Somebody who knows the game well.</summary>
    public static BotProfile Strong { get; } = new("strong", 0f, 0f, 1);
}

/// <summary>
/// Plays the game for the tests and the balance simulation. It follows a short script (go there,
/// drop this, hide) and, where the script says so, decides by itself how to fight or how to get out.
/// </summary>
/// <remarks>
/// Script: orders separated by <c>;</c>. <c>3,2</c> goes to a cell; <c>3,2 fire</c> goes and drops a
/// bomb; <c>hide</c> waits in a safe place until everything has exploded; <c>wait 1.5</c> waits;
/// <c>fight</c> goes on until no enemy is left; <c>exit</c> walks to the exit, opening the way.
/// </remarks>
public sealed class PlayerBot : IPlayerController
{
    /// <summary>The script that plays any stage made of crates and enemies.</summary>
    public const string Improvise = "fight; exit";

    /// <summary>An enemy this close, and coming, is worth a trap.</summary>
    private const int AmbushSteps = 4;

    private const int FramesPerThought = 5;

    private readonly BotProfile _profile;
    private readonly Random _random;
    private readonly Queue<string> _orders;
    private float _pause;
    private float _waited;
    private RunCommand _last;
    private Cell _lastPlace;
    private int _framesToThink;

    /// <summary>Creates a bot.</summary>
    /// <param name="profile">How well it plays.</param>
    /// <param name="random">Seeded randomness.</param>
    /// <param name="script">What to do.</param>
    public PlayerBot(BotProfile profile, Random random, string script = Improvise)
    {
        _profile = profile;
        _random = random;
        _orders = new Queue<string>(script.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));
    }

    /// <summary>The order in progress, or an empty text when the script is over.</summary>
    public string CurrentOrder => _orders.TryPeek(out var order) ? order : string.Empty;

    /// <inheritdoc />
    public RunCommand GetCommand(StageRun run, float deltaSeconds)
    {
        // Looking at the whole arena is the slow part, and nobody does it 60 times per second.
        if (--_framesToThink > 0 && _lastPlace == run.Player.Destination && !_last.DropBomb)
        {
            _waited += deltaSeconds;
            _pause -= deltaSeconds;
            return _last;
        }

        _framesToThink = FramesPerThought;
        _lastPlace = run.Player.Destination;
        _last = Think(run, deltaSeconds);
        return _last;
    }

    private RunCommand Think(StageRun run, float deltaSeconds)
    {
        if (_pause > 0f)
        {
            _pause -= deltaSeconds;
            return RunCommand.None;
        }

        // Plans start where the current step ends: turning halfway would only waste time.
        var here = run.Player.Destination;
        var senses = new BotSenses(run);
        var parts = CurrentOrder.Split(' ');
        if (parts[0] != "wait")
        {
            _waited = 0f;
        }

        if (parts[0].Contains(','))
        {
            return GoAndDrop(run, here, senses, parts);
        }

        switch (parts[0])
        {
            case "hide":
                if (!run.IsBusy)
                {
                    _orders.Dequeue();
                    return RunCommand.None;
                }

                return StaySafe(run, here, senses);
            case "wait":
                _waited += deltaSeconds;
                if (_waited >= float.Parse(parts[1], CultureInfo.InvariantCulture))
                {
                    _waited = 0f;
                    _orders.Dequeue();
                }

                return StaySafe(run, here, senses);
            case "fight" when run.Enemies.Count == 0 || run.IsOutOfBombs:
                _orders.Dequeue();
                return RunCommand.None;
            case "fight":
                return Fight(run, here, senses);
            case "exit":
                return Advance(run, here, run.Map.Exit, senses);
            default:
                return StaySafe(run, here, senses);
        }
    }

    private RunCommand GoAndDrop(StageRun run, Cell here, BotSenses senses, string[] parts)
    {
        var numbers = parts[0].Split(',');
        var goal = new Cell(int.Parse(numbers[0], CultureInfo.InvariantCulture), int.Parse(numbers[1], CultureInfo.InvariantCulture));
        if (here != goal)
        {
            // A script knows what it is doing: it may cross a place that will explode later.
            var step = ArenaPaths.FirstStep(here, goal, cell => run.CanPlayerEnter(cell) && !senses.IsThreatened(cell, 1))
                ?? ArenaPaths.FirstStep(here, goal, run.CanPlayerEnter);
            return step is null ? StaySafe(run, here, senses) : Go(step);
        }

        if (!run.Player.IsAtCenter)
        {
            return RunCommand.None;
        }

        _orders.Dequeue();
        return parts.Length > 1 ? Drop(Enum.Parse<Element>(parts[1], ignoreCase: true)) : RunCommand.None;
    }

    /// <summary>Attacks the closest enemy it has the right bomb for, or opens the way to it.</summary>
    private RunCommand Fight(StageRun run, Cell here, BotSenses senses)
    {
        if (senses.Danger.Contains(here) || run.Bombs.Count > 0)
        {
            return StaySafe(run, here, senses);
        }

        // Whoever comes running gets a bomb on the way: by the time it explodes, they are there.
        foreach (var enemy in run.Enemies)
        {
            if (enemy.IsDangerous && enemy.Cell.StepsTo(here) is >= 1 and <= AmbushSteps && (enemy.IsExcited || run.PlanBlast(here, BlastKind.Fire).Contains(enemy.Cell))
                && WeaponFor(run, enemy) is { } trap && run.Player.IsAtCenter && CanEscape(run, senses, here, trap))
            {
                return Drop(trap);
            }
        }

        if (senses.IsThreatened(here, _profile.PersonalSpace))
        {
            return StaySafe(run, here, senses);
        }

        var distances = ArenaPaths.Distances(here, cell => run.CanPlayerEnter(cell) && !senses.Danger.Contains(cell) && !senses.IsThreatened(cell, _profile.PersonalSpace));
        (Cell Cell, Element Element)? best = null;
        var shortest = 14;
        foreach (var enemy in run.Enemies)
        {
            if (WeaponFor(run, enemy) is not { } weapon)
            {
                continue;
            }

            foreach (var cell in ArenaMap.Cells)
            {
                var steps = distances[cell.X, cell.Y];
                if (steps < shortest && cell.StepsTo(enemy.Cell) <= run.Rules.BlastRange
                    && run.PlanBlast(cell, BlastCatalog.Pure(weapon)).Contains(enemy.Cell) && CanEscape(run, senses, cell, weapon))
                {
                    shortest = steps;
                    best = (cell, weapon);
                }
            }
        }

        if (best is not { } attack)
        {
            var target = run.Enemies.MinBy(enemy => enemy.Cell.StepsTo(here));
            return Advance(run, here, target!.Cell, senses);
        }

        if (attack.Cell == here)
        {
            return run.Player.IsAtCenter ? Drop(attack.Element) : RunCommand.None;
        }

        return Go(ArenaPaths.FirstStep(here, attack.Cell, cell => run.CanPlayerEnter(cell) && !senses.Danger.Contains(cell)));
    }

    /// <summary>Walks to a goal and blows up whatever closes the way.</summary>
    private RunCommand Advance(StageRun run, Cell here, Cell goal, BotSenses senses)
    {
        if (senses.Danger.Contains(here) || senses.IsThreatened(here, 1))
        {
            return StaySafe(run, here, senses);
        }

        var way = BotSenses.WayThrough(run, here, goal, cell => OpenerOf(run, cell));
        var obstacle = way.FindIndex(cell => !run.Map.IsWalkable(cell));
        if (way.Count < 2)
        {
            return StaySafe(run, here, senses);
        }

        if (obstacle < 0 || obstacle > 1)
        {
            var next = way[1];
            var isClear = run.CanPlayerEnter(next) && !senses.Danger.Contains(next) && !senses.IsThreatened(next, _profile.PersonalSpace + 1);
            return isClear ? Go(DirectionTo(here, next)) : StaySafe(run, here, senses);
        }

        if (run.Bombs.Count > 0 || !run.Player.IsAtCenter || !CanEscape(run, senses, here, OpenerOf(run, way[1])!.Value))
        {
            return StaySafe(run, here, senses);
        }

        return Drop(OpenerOf(run, way[1])!.Value);
    }

    /// <summary>Leaves danger; when there is none, only keeps away from enemies.</summary>
    private RunCommand StaySafe(StageRun run, Cell here, BotSenses senses)
    {
        if (senses.Danger.Contains(here))
        {
            return Go(senses.WayToSafety(here, senses.Danger, run.Rules.FuseSeconds, out _)
                ?? senses.WayFromEnemies(here, new HashSet<Cell>()));
        }

        if (!senses.IsThreatened(here, _profile.PersonalSpace * 2 + 1))
        {
            return RunCommand.None;
        }

        return Go(senses.WayFromEnemies(here, senses.Danger));
    }

    private RunCommand Drop(Element element)
    {
        _pause = _random.NextDouble() < _profile.SlipChance ? 2f : _profile.ReactionSeconds;
        return new RunCommand(System.Numerics.Vector2.Zero, DropBomb: true, Select: element);
    }

    /// <summary>True if a bomb dropped on a cell leaves time to reach a safe place.</summary>
    private bool CanEscape(StageRun run, BotSenses senses, Cell cell, Element element)
    {
        var danger = BotSenses.DangerOf(run, (element, cell));
        if (!danger.Contains(cell))
        {
            return true;
        }

        senses.WayToSafety(cell, danger, run.Rules.FuseSeconds - _profile.ReactionSeconds - 0.3f, out var refuge);
        return refuge is not null;
    }

    /// <summary>The bomb that kills an enemy now, or else one that holds it.</summary>
    private static Element? WeaponFor(StageRun run, Enemy enemy)
    {
        var inWater = run.Map.FloorAt(enemy.Cell) == Floor.Puddle;
        Element? holds = null;
        foreach (var element in run.Rules.Elements.Where(element => run.AmmoOf(element) != 0))
        {
            var effect = enemy.EffectOf(BlastCatalog.Pure(element), inWater);
            if (effect == HitEffect.Defeated || (element == Element.Air && enemy.IsFrozen))
            {
                return element;
            }

            if (effect == HitEffect.Frozen && !enemy.IsFrozen)
            {
                holds = element;
            }
        }

        return holds;
    }

    /// <summary>The bomb that opens a closed cell, if the player has one.</summary>
    private static Element? OpenerOf(StageRun run, Cell cell)
    {
        Element? opener = run.Map.BlockAt(cell) switch
        {
            Block.Crate or Block.IceBlock => Element.Fire,
            Block.Flame => Element.Ice,
            Block.None when run.Map.FloorAt(cell) == Floor.Water => Element.Ice,
            _ => null,
        };
        return opener is { } element && run.AmmoOf(element) != 0 ? element : null;
    }

    private static Direction? DirectionTo(Cell from, Cell to)
    {
        foreach (var direction in Directions.All)
        {
            if (from.Step(direction) == to)
            {
                return direction;
            }
        }

        return null;
    }

    private static RunCommand Go(Direction? direction) =>
        direction is { } way ? new RunCommand(Directions.VectorOf(way)) : RunCommand.None;
}
