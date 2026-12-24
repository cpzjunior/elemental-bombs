using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using ElementalBombs.Core.Enemies;

namespace ElementalBombs.Core.Arena;

/// <summary>An enemy's starting place.</summary>
/// <param name="Kind">Which enemy.</param>
/// <param name="Cell">Where it starts.</param>
public readonly record struct EnemySpawn(EnemyKind Kind, Cell Cell);

/// <summary>
/// The playing field: a floor and a block per cell, parsed from text. It changes during a run
/// (ice melts, crates burn), so every run parses its own copy.
/// </summary>
/// <remarks>
/// Legend: <c>#</c> wall, <c>.</c> floor, <c>~</c> deep water, <c>,</c> puddle, <c>=</c> metal plate,
/// <c>o</c> oil, <c>c</c> crate, <c>i</c> ice block, <c>M</c> metal block, <c>G</c> generator,
/// <c>D</c> door, <c>F</c> flame, <c>@</c> start, <c>E</c> exit, <c>w</c> wanderer, <c>h</c> hunter,
/// <c>e</c> ember, <c>a</c> armored.
/// </remarks>
public sealed class ArenaMap
{
    /// <summary>Columns of every arena.</summary>
    public const int Width = 17;

    /// <summary>Rows of every arena.</summary>
    public const int Height = 11;

    private readonly Floor[,] _floors = new Floor[Width, Height];
    private readonly Block[,] _blocks = new Block[Width, Height];
    private readonly List<EnemySpawn> _enemies = new();

    private ArenaMap()
    {
    }

    /// <summary>Where the player starts and comes back after losing a life.</summary>
    public Cell Start { get; private set; }

    /// <summary>Where the stage ends.</summary>
    public Cell Exit { get; private set; }

    /// <summary>Who waits in the arena.</summary>
    public IReadOnlyList<EnemySpawn> Enemies => _enemies;

    /// <summary>Every cell, row by row. A list made once: the rules walk through it all the time.</summary>
    public static ImmutableArray<Cell> Cells { get; } =
        Enumerable.Range(0, Width * Height).Select(index => new Cell(index % Width, index / Width)).ToImmutableArray();

    /// <summary>Builds an arena from its text.</summary>
    /// <param name="rows">Exactly <see cref="Height"/> rows of <see cref="Width"/> characters.</param>
    /// <exception cref="FormatException">The text breaks a rule; the message says which one.</exception>
    public static ArenaMap Parse(IReadOnlyList<string> rows)
    {
        if (rows.Count != Height || rows.Any(row => row.Length != Width))
        {
            throw new FormatException($"An arena needs {Height} rows of {Width} characters.");
        }

        var map = new ArenaMap();
        var starts = 0;
        var exits = 0;
        foreach (var cell in Cells)
        {
            var symbol = rows[cell.Y][cell.X];
            var isEdge = cell.X is 0 or Width - 1 || cell.Y is 0 or Height - 1;
            if (isEdge && symbol != '#')
            {
                throw new FormatException($"The edge must be wall, but ({cell.X}, {cell.Y}) is '{symbol}'.");
            }

            switch (symbol)
            {
                case '.':
                    break;
                case '@':
                    map.Start = cell;
                    starts++;
                    break;
                case 'E':
                    map.Exit = cell;
                    exits++;
                    break;
                case '#': map._blocks[cell.X, cell.Y] = Block.Wall; break;
                case 'c': map._blocks[cell.X, cell.Y] = Block.Crate; break;
                case 'i': map._blocks[cell.X, cell.Y] = Block.IceBlock; break;
                case 'M': map._blocks[cell.X, cell.Y] = Block.Metal; break;
                case 'G': map._blocks[cell.X, cell.Y] = Block.Generator; break;
                case 'D': map._blocks[cell.X, cell.Y] = Block.Door; break;
                case 'F': map._blocks[cell.X, cell.Y] = Block.Flame; break;
                case '~': map._floors[cell.X, cell.Y] = Floor.Water; break;
                case ',': map._floors[cell.X, cell.Y] = Floor.Puddle; break;
                case '=': map._floors[cell.X, cell.Y] = Floor.Plate; break;
                case 'o': map._floors[cell.X, cell.Y] = Floor.Oil; break;
                case 'w': map._enemies.Add(new EnemySpawn(EnemyKind.Wanderer, cell)); break;
                case 'h': map._enemies.Add(new EnemySpawn(EnemyKind.Hunter, cell)); break;
                case 'e': map._enemies.Add(new EnemySpawn(EnemyKind.Ember, cell)); break;
                case 'a': map._enemies.Add(new EnemySpawn(EnemyKind.Armored, cell)); break;
                default: throw new FormatException($"Unknown symbol '{symbol}' at ({cell.X}, {cell.Y}).");
            }
        }

        if (starts != 1 || exits != 1)
        {
            throw new FormatException("An arena needs exactly one start (@) and one exit (E).");
        }

        return map;
    }

    /// <summary>True if the cell is inside the arena.</summary>
    /// <param name="cell">Any cell.</param>
    public static bool Contains(Cell cell) => cell.X >= 0 && cell.X < Width && cell.Y >= 0 && cell.Y < Height;

    /// <summary>What the cell is made of.</summary>
    /// <param name="cell">A cell inside the arena.</param>
    public Floor FloorAt(Cell cell) => _floors[cell.X, cell.Y];

    /// <summary>What stands on the cell; outside the arena everything is wall.</summary>
    /// <param name="cell">Any cell.</param>
    public Block BlockAt(Cell cell) => Contains(cell) ? _blocks[cell.X, cell.Y] : Block.Wall;

    /// <summary>Changes the floor of a cell.</summary>
    /// <param name="cell">A cell inside the arena.</param>
    /// <param name="floor">New floor.</param>
    public void SetFloor(Cell cell, Floor floor) => _floors[cell.X, cell.Y] = floor;

    /// <summary>Changes the block of a cell.</summary>
    /// <param name="cell">A cell inside the arena.</param>
    /// <param name="block">New block.</param>
    public void SetBlock(Cell cell, Block block) => _blocks[cell.X, cell.Y] = block;

    /// <summary>True if nothing stands on the cell.</summary>
    /// <param name="cell">Any cell.</param>
    public bool IsOpen(Cell cell) => BlockAt(cell) == Block.None;

    /// <summary>True if somebody could stand here: nothing in the way, and no deep water.</summary>
    /// <param name="cell">Any cell.</param>
    public bool IsWalkable(Cell cell) => IsOpen(cell) && FloorAt(cell) != Floor.Water;

    /// <summary>True if electricity runs through the cell.</summary>
    /// <param name="cell">Any cell.</param>
    public bool Conducts(Cell cell) => BlockAt(cell) switch
    {
        Block.Metal or Block.Generator => true,
        Block.None => FloorAt(cell) is Floor.Water or Floor.Puddle or Floor.Plate,
        _ => false,
    };

    /// <summary>How many cells hold a kind of block.</summary>
    /// <param name="block">The block to count.</param>
    public int Count(Block block) => Cells.Count(cell => BlockAt(cell) == block);
}
