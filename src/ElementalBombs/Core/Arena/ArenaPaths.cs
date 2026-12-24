using System;
using System.Collections.Generic;

namespace ElementalBombs.Core.Arena;

/// <summary>
/// Breadth-first search on the grid: visits the cells in rings around the start, so the first
/// time it reaches a cell is also the shortest way there. Enemies and the bot share it.
/// </summary>
public static class ArenaPaths
{
    /// <summary>Distance of a cell that cannot be reached.</summary>
    public const int Unreachable = int.MaxValue;

    /// <summary>Steps from a cell to every other one.</summary>
    /// <param name="from">Where to start; it counts even if it is blocked (a bomb under the feet).</param>
    /// <param name="canEnter">Tells whether a cell can be walked into.</param>
    public static int[,] Distances(Cell from, Func<Cell, bool> canEnter)
    {
        var distances = new int[ArenaMap.Width, ArenaMap.Height];
        foreach (var cell in ArenaMap.Cells)
        {
            distances[cell.X, cell.Y] = Unreachable;
        }

        distances[from.X, from.Y] = 0;
        var queue = new Queue<Cell>();
        queue.Enqueue(from);
        while (queue.TryDequeue(out var cell))
        {
            foreach (var direction in Directions.All)
            {
                var next = cell.Step(direction);
                if (ArenaMap.Contains(next) && distances[next.X, next.Y] == Unreachable && canEnter(next))
                {
                    distances[next.X, next.Y] = distances[cell.X, cell.Y] + 1;
                    queue.Enqueue(next);
                }
            }
        }

        return distances;
    }

    /// <summary>First step of a shortest way, or null if there is none (or it is already there).</summary>
    /// <param name="from">Start.</param>
    /// <param name="to">Goal.</param>
    /// <param name="canEnter">Tells whether a cell can be walked into.</param>
    public static Direction? FirstStep(Cell from, Cell to, Func<Cell, bool> canEnter)
    {
        if (from == to)
        {
            return null;
        }

        // Searching backwards, from the goal, tells directly which neighbor of the start is closer.
        var distances = Distances(to, cell => cell == from || canEnter(cell));
        Direction? best = null;
        var shortest = distances[from.X, from.Y];
        if (shortest == Unreachable)
        {
            return null;
        }

        foreach (var direction in Directions.All)
        {
            var next = from.Step(direction);
            if (ArenaMap.Contains(next) && (next == to || canEnter(next)) && distances[next.X, next.Y] < shortest)
            {
                shortest = distances[next.X, next.Y];
                best = direction;
            }
        }

        return best;
    }
}
