using System.Collections.Generic;
using ElementalBombs.Core.Arena;

namespace ElementalBombs.Core.Blasts;

/// <summary>
/// Works out which cells an explosion reaches, without changing anything. The run uses it to
/// explode, the scene to preview the danger and the bot to look for shelter: since all three
/// ask the same code, the preview never lies.
/// </summary>
public static class BlastPlanner
{
    /// <summary>Cells reached by an explosion, the bomb's own cell first.</summary>
    /// <param name="map">The arena now.</param>
    /// <param name="origin">Cell of the bomb.</param>
    /// <param name="kind">Which explosion.</param>
    /// <param name="stageRange">Range of the plain bombs of the stage.</param>
    /// <param name="targets">Where the enemies are (lightning looks for them).</param>
    public static List<Cell> Plan(ArenaMap map, Cell origin, BlastKind kind, int stageRange, IEnumerable<Cell> targets)
    {
        var profile = BlastCatalog.Get(kind);
        var reach = profile.Reach(stageRange);
        var cells = new List<Cell> { origin };
        var seen = new HashSet<Cell>(cells);

        void Add(Cell cell)
        {
            if (seen.Add(cell))
            {
                cells.Add(cell);
            }
        }

        switch (profile.Shape)
        {
            case BlastShape.Cross:
            case BlastShape.Piercing:
                foreach (var direction in Directions.All)
                {
                    foreach (var cell in Arm(map, origin, direction, reach, profile.Shape == BlastShape.Piercing))
                    {
                        Add(cell);
                    }
                }

                break;

            case BlastShape.Flood:
                var distances = ArenaPaths.Distances(origin, map.IsOpen);
                foreach (var cell in ArenaMap.Cells)
                {
                    if (distances[cell.X, cell.Y] > reach)
                    {
                        continue;
                    }

                    Add(cell);

                    // The edge of the flood still touches the blocks around it.
                    foreach (var direction in Directions.All)
                    {
                        var next = cell.Step(direction);
                        if (distances[cell.X, cell.Y] < reach && map.BlockAt(next) is not (Block.None or Block.Wall))
                        {
                            Add(next);
                        }
                    }
                }

                break;

            case BlastShape.Square:
                foreach (var cell in ArenaMap.Cells)
                {
                    if (IsNear(origin, cell, reach) && map.BlockAt(cell) != Block.Wall)
                    {
                        Add(cell);
                    }
                }

                break;

            case BlastShape.Lightning:
                foreach (var cell in ArenaMap.Cells)
                {
                    var isClose = IsNear(origin, cell, 1) && map.BlockAt(cell) != Block.Wall;
                    var isGenerator = IsNear(origin, cell, reach) && map.BlockAt(cell) == Block.Generator;
                    if (isClose || isGenerator)
                    {
                        Add(cell);
                    }
                }

                foreach (var target in targets)
                {
                    if (IsNear(origin, target, reach))
                    {
                        Add(target);
                    }
                }

                break;
        }

        if (profile.Shocks)
        {
            // The list grows while it is read: each new conductor may lead to the next.
            for (var i = 0; i < cells.Count; i++)
            {
                if (!map.Conducts(cells[i]))
                {
                    continue;
                }

                foreach (var direction in Directions.All)
                {
                    var next = cells[i].Step(direction);
                    if (map.Conducts(next))
                    {
                        Add(next);
                    }
                }
            }
        }

        return cells;
    }

    /// <summary>One arm of a cross, from the bomb outward, ending with the block that stops it.</summary>
    /// <param name="map">The arena now.</param>
    /// <param name="origin">Cell of the bomb.</param>
    /// <param name="direction">Where the arm points.</param>
    /// <param name="reach">Longest it can be.</param>
    /// <param name="pierces">True to go through what plasma breaks or burns.</param>
    public static IEnumerable<Cell> Arm(ArenaMap map, Cell origin, Direction direction, int reach, bool pierces = false)
    {
        for (var step = 1; step <= reach; step++)
        {
            var cell = origin.Step(direction, step);
            var block = map.BlockAt(cell);
            if (block == Block.Wall)
            {
                yield break;
            }

            yield return cell;
            if (block != Block.None && !(pierces && block is not (Block.Generator or Block.Door)))
            {
                yield break;
            }
        }
    }

    /// <summary>
    /// Oil that catches fire when some cells burn. A burning crate passes the fire on to the oil
    /// next to it, so a corridor of oil and crates works as one long fuse.
    /// </summary>
    /// <param name="map">The arena now.</param>
    /// <param name="burning">Cells reached by fire.</param>
    public static List<Cell> FireSpread(ArenaMap map, IEnumerable<Cell> burning)
    {
        var queue = new Queue<Cell>();
        var seen = new HashSet<Cell>();
        foreach (var cell in burning)
        {
            if (IsFuel(map, cell) && seen.Add(cell))
            {
                queue.Enqueue(cell);
            }
        }

        var spread = new List<Cell>();
        while (queue.TryDequeue(out var cell))
        {
            spread.Add(cell);
            var isOil = map.BlockAt(cell) == Block.None;
            foreach (var direction in Directions.All)
            {
                var next = cell.Step(direction);

                // Oil lights oil and crates; a crate only lights oil. Rows of crates stay useful.
                if (IsFuel(map, next) && (isOil || map.BlockAt(next) == Block.None) && seen.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return spread;
    }

    /// <summary>True for what fire feeds on: crates, and oil with nothing on it.</summary>
    private static bool IsFuel(ArenaMap map, Cell cell) =>
        map.BlockAt(cell) == Block.Crate || (map.IsOpen(cell) && map.FloorAt(cell) == Floor.Oil);

    private static bool IsNear(Cell a, Cell b, int reach) =>
        System.Math.Abs(a.X - b.X) <= reach && System.Math.Abs(a.Y - b.Y) <= reach;
}
