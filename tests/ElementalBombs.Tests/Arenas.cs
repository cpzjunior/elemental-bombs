using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using ElementalBombs.Core;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Blasts;
using ElementalBombs.Core.Events;

namespace ElementalBombs.Tests;

/// <summary>Small arenas and helpers for the tests of the rules.</summary>
internal static class Arenas
{
    /// <summary>One frame at 60 Hz.</summary>
    public const float Step = 1f / 60f;

    /// <summary>Every bomb, without limits.</summary>
    public static RunRules Rules { get; } = RunRules.Default with
    {
        FireBombs = RunRules.Unlimited,
        IceBombs = RunRules.Unlimited,
        ElectricBombs = RunRules.Unlimited,
        AirBombs = RunRules.Unlimited,
        MaxActiveBombs = 9,
    };

    /// <summary>
    /// Completes an arena: the rows given go on top, starting at (1, 1), and the rest is floor.
    /// The exit is always at the bottom right; the start is at the bottom left unless a row has it.
    /// </summary>
    public static ArenaMap Map(params string[] rows)
    {
        var hasStart = rows.Any(row => row.Contains('@'));
        var full = new List<string> { new('#', ArenaMap.Width) };
        for (var y = 1; y < ArenaMap.Height - 1; y++)
        {
            var content = (y <= rows.Length ? rows[y - 1] : string.Empty).PadRight(ArenaMap.Width - 2, '.').ToCharArray();
            if (y == ArenaMap.Height - 2)
            {
                content[^1] = 'E';
                content[0] = hasStart ? '.' : '@';
            }

            full.Add("#" + new string(content) + "#");
        }

        full.Add(new string('#', ArenaMap.Width));
        return ArenaMap.Parse(full);
    }

    /// <summary>Lets time pass while the player stands still.</summary>
    public static void Wait(this StageRun run, float seconds)
    {
        for (var time = 0f; time < seconds; time += Step)
        {
            run.Update(Step, RunCommand.None);
        }
    }

    /// <summary>Walks a number of cells.</summary>
    public static void Walk(this StageRun run, Direction direction, int cells = 1)
    {
        var goal = run.Player.Cell.Step(direction, cells);
        for (var i = 0; i < 600 && !(run.Player.IsAtCenter && run.Player.Cell == goal); i++)
        {
            run.Update(Step, run.Player.Destination == goal ? RunCommand.None : new RunCommand(Directions.VectorOf(direction)));
        }
    }

    /// <summary>Drops a bomb where the player stands.</summary>
    public static void Drop(this StageRun run, Element element) =>
        run.Update(Step, new RunCommand(Vector2.Zero, DropBomb: true, Select: element));

    /// <summary>Starts a run and records one kind of event.</summary>
    public static (StageRun Run, List<TEvent> Events) Start<TEvent>(ArenaMap map, RunRules? rules = null)
    {
        var bus = new EventBus();
        var events = new List<TEvent>();
        bus.Subscribe<TEvent>(events.Add);
        return (new StageRun(map, rules ?? Rules, bus, seed: 1), events);
    }
}
