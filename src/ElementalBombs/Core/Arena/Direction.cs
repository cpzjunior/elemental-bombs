using System;
using System.Numerics;

namespace ElementalBombs.Core.Arena;

/// <summary>The four ways to move on the grid.</summary>
public enum Direction
{
    /// <summary>Toward smaller Y.</summary>
    Up,

    /// <summary>Toward larger X.</summary>
    Right,

    /// <summary>Toward larger Y.</summary>
    Down,

    /// <summary>Toward smaller X.</summary>
    Left,
}

/// <summary>Small lookups about directions.</summary>
public static class Directions
{
    /// <summary>
    /// The smaller part of a diagonal counts only from this fraction of the larger one. It keeps
    /// an almost straight stick from asking for turns.
    /// </summary>
    private const float DiagonalThreshold = 0.4f;

    private static readonly Direction[] Every = { Direction.Up, Direction.Right, Direction.Down, Direction.Left };

    /// <summary>The four directions, always in the same order so simulations are repeatable.</summary>
    public static ReadOnlySpan<Direction> All => Every;

    /// <summary>The neighbor of a cell in a direction.</summary>
    /// <param name="cell">Starting cell.</param>
    /// <param name="direction">Where to look.</param>
    /// <param name="steps">How many cells away.</param>
    public static Cell Step(this Cell cell, Direction direction, int steps = 1) => direction switch
    {
        Direction.Up => new Cell(cell.X, cell.Y - steps),
        Direction.Right => new Cell(cell.X + steps, cell.Y),
        Direction.Down => new Cell(cell.X, cell.Y + steps),
        _ => new Cell(cell.X - steps, cell.Y),
    };

    /// <summary>The way back.</summary>
    /// <param name="direction">Any direction.</param>
    public static Direction Opposite(Direction direction) => (Direction)(((int)direction + 2) % 4);

    /// <summary>Unit vector of a direction.</summary>
    /// <param name="direction">Any direction.</param>
    public static Vector2 VectorOf(Direction direction) => direction switch
    {
        Direction.Up => new Vector2(0f, -1f),
        Direction.Right => new Vector2(1f, 0f),
        Direction.Down => new Vector2(0f, 1f),
        _ => new Vector2(-1f, 0f),
    };

    /// <summary>
    /// Splits what the player asks for into up to two directions, best first. When two keys are
    /// held, the one that turns comes first: a player who runs right and presses up as well wants
    /// to turn up at the next opening, and to keep running right until then.
    /// </summary>
    /// <param name="wish">Wanted movement, any length.</param>
    /// <param name="current">Direction of the walker now.</param>
    /// <returns>First and second choice; null where there is none.</returns>
    public static (Direction? First, Direction? Second) Split(Vector2 wish, Direction current)
    {
        var x = MathF.Abs(wish.X);
        var y = MathF.Abs(wish.Y);
        var larger = MathF.Max(x, y);
        if (larger <= 0f)
        {
            return (null, null);
        }

        Direction? horizontal = x >= larger * DiagonalThreshold ? (wish.X > 0f ? Direction.Right : Direction.Left) : null;
        Direction? vertical = y >= larger * DiagonalThreshold ? (wish.Y > 0f ? Direction.Down : Direction.Up) : null;
        var movesSideways = current is Direction.Left or Direction.Right;
        var first = movesSideways ? vertical : horizontal;
        var second = movesSideways ? horizontal : vertical;
        return first is null ? (second, null) : (first, second);
    }
}
