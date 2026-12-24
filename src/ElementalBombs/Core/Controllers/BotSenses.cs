using System;
using System.Collections.Generic;
using System.Linq;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Blasts;

namespace ElementalBombs.Core.Controllers;

/// <summary>What the bot works out by looking at the arena: where it will hurt, and where it is safe.</summary>
internal sealed class BotSenses
{
    private const int FarAway = 99;

    private readonly StageRun _run;
    private readonly int[,] _enemySteps = new int[ArenaMap.Width, ArenaMap.Height];

    /// <summary>Looks at the arena once; the answers hold for this step only.</summary>
    /// <param name="run">The run.</param>
    public BotSenses(StageRun run)
    {
        _run = run;
        var maps = run.Enemies.Where(enemy => enemy.IsDangerous)
            .Select(enemy => ArenaPaths.Distances(enemy.Cell, run.Map.IsWalkable)).ToList();
        foreach (var cell in ArenaMap.Cells)
        {
            _enemySteps[cell.X, cell.Y] = maps.Count == 0 ? FarAway : Math.Min(FarAway, maps.Min(steps => steps[cell.X, cell.Y]));
        }

        Danger = DangerOf(run);
    }

    /// <summary>Every cell that may hurt soon.</summary>
    public HashSet<Cell> Danger { get; }

    /// <summary>
    /// Every cell that may hurt soon. Bombs may mix with each other, so each one counts as itself
    /// and as every combination the other bombs could make of it.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="planned">A bomb about to be dropped, to know beforehand whether it is wise.</param>
    public static HashSet<Cell> DangerOf(StageRun run, (Element Element, Cell Cell)? planned = null)
    {
        var bombs = run.Bombs.Select(bomb => (bomb.Element, bomb.Cell)).ToList();
        if (planned is { } extra)
        {
            bombs.Add(extra);
        }

        var danger = new HashSet<Cell>();
        foreach (var (element, cell) in bombs)
        {
            var kinds = new HashSet<BlastKind> { BlastCatalog.Pure(element) };
            foreach (var (other, _) in bombs)
            {
                kinds.Add(BlastCatalog.Combine(element, BlastCatalog.Pure(other)));
            }

            if (run.Map.FloorAt(cell) == Floor.Oil)
            {
                kinds.Add(BlastCatalog.Combine(element, BlastKind.Fire));
            }

            foreach (var kind in kinds)
            {
                AddBlast(run, danger, kind, run.PlanBlast(cell, kind));
            }
        }

        foreach (var blast in run.Blasts)
        {
            AddBlast(run, danger, blast.Kind, blast.Cells);
        }

        var burning = ArenaMap.Cells.Where(cell => run.BurningAt(cell) > 0f).ToList();
        danger.UnionWith(BlastPlanner.FireSpread(run.Map, burning));
        return danger;
    }

    /// <summary>First step of the shortest way to a cell without danger, or null if there is none in time.</summary>
    /// <param name="from">Where the bot is.</param>
    /// <param name="danger">Cells to leave.</param>
    /// <param name="seconds">Time available.</param>
    /// <param name="refuge">The safe cell found.</param>
    public Direction? WayToSafety(Cell from, HashSet<Cell> danger, float seconds, out Cell? refuge)
    {
        var distances = ArenaPaths.Distances(from, cell => _run.CanPlayerEnter(cell) && !IsThreatened(cell, 1));
        var maxSteps = seconds * _run.Rules.PlayerSpeed;
        refuge = null;
        var best = float.MaxValue;
        foreach (var cell in ArenaMap.Cells)
        {
            var steps = distances[cell.X, cell.Y];
            if (steps > maxSteps || danger.Contains(cell))
            {
                continue;
            }

            // Near beats far, but not next to an enemy.
            var cost = steps + (IsThreatened(cell, 3) ? 4f : 0f);
            if (cost < best)
            {
                best = cost;
                refuge = cell;
            }
        }

        return refuge is { } safe ? ArenaPaths.FirstStep(from, safe, _run.CanPlayerEnter) : null;
    }

    /// <summary>
    /// First step toward the place with the best lead over the enemies: how many steps they need
    /// to get there, minus the steps of the bot. Dead ends lose points.
    /// </summary>
    /// <param name="from">Where the bot is.</param>
    /// <param name="danger">Cells to stay out of.</param>
    public Direction? WayFromEnemies(Cell from, HashSet<Cell> danger)
    {
        bool IsOpen(Cell cell) => _run.CanPlayerEnter(cell) && !danger.Contains(cell) && EnemySteps(cell) > 1;

        var mine = ArenaPaths.Distances(from, IsOpen);
        var goal = from;
        var best = float.MinValue;
        foreach (var cell in ArenaMap.Cells)
        {
            var steps = mine[cell.X, cell.Y];

            // The bot is at least twice as fast as most enemies, so their steps count double.
            if (steps > 10 || EnemySteps(cell) * 2 <= steps)
            {
                continue;
            }

            var ways = 0;
            foreach (var direction in Directions.All)
            {
                ways += _run.CanPlayerEnter(cell.Step(direction)) ? 1 : 0;
            }

            var score = Math.Min(12, EnemySteps(cell)) - steps * 0.4f + (ways >= 2 ? 3f : 0f) + (ways >= 3 ? 1f : 0f);
            if (score > best)
            {
                best = score;
                goal = cell;
            }
        }

        return ArenaPaths.FirstStep(from, goal, IsOpen);
    }

    /// <summary>Steps the closest dangerous enemy needs to reach a cell; walls count.</summary>
    /// <param name="cell">A cell inside the arena.</param>
    public int EnemySteps(Cell cell) => _enemySteps[cell.X, cell.Y];

    /// <summary>True if a dangerous enemy could be on a cell within a number of steps.</summary>
    /// <param name="cell">The cell to check.</param>
    /// <param name="steps">How close is too close.</param>
    public bool IsThreatened(Cell cell, int steps) => EnemySteps(cell) <= steps;

    /// <summary>
    /// Cheapest way to a goal, where what a bomb can open costs extra steps. Returns the cells from
    /// the start to the goal, or an empty list.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="from">Start.</param>
    /// <param name="to">Goal.</param>
    /// <param name="opener">Element that opens a cell, or null if nothing does.</param>
    public static List<Cell> WayThrough(StageRun run, Cell from, Cell to, Func<Cell, Element?> opener)
    {
        const int openingCost = 6;
        var costs = new Dictionary<Cell, int> { [from] = 0 };
        var cameFrom = new Dictionary<Cell, Cell>();
        var queue = new PriorityQueue<Cell, int>();
        queue.Enqueue(from, 0);
        while (queue.TryDequeue(out var cell, out _))
        {
            if (cell == to)
            {
                var way = new List<Cell> { to };
                while (way[^1] != from)
                {
                    way.Add(cameFrom[way[^1]]);
                }

                way.Reverse();
                return way;
            }

            foreach (var direction in Directions.All)
            {
                var next = cell.Step(direction);
                var step = run.Map.IsWalkable(next) ? 1 : opener(next) is null ? 0 : openingCost;
                if (step == 0)
                {
                    continue;
                }

                var cost = costs[cell] + step;
                if (!costs.TryGetValue(next, out var known) || cost < known)
                {
                    costs[next] = cost;
                    cameFrom[next] = cell;
                    queue.Enqueue(next, cost);
                }
            }
        }

        return new List<Cell>();
    }

    private static void AddBlast(StageRun run, HashSet<Cell> danger, BlastKind kind, IReadOnlyList<Cell> cells)
    {
        var profile = BlastCatalog.Get(kind);
        if (profile.HurtsPlayer)
        {
            danger.UnionWith(cells);
        }

        if (profile.Burns)
        {
            danger.UnionWith(BlastPlanner.FireSpread(run.Map, cells));
        }
    }
}
