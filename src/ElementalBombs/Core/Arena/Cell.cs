using System;
using System.Numerics;

namespace ElementalBombs.Core.Arena;

/// <summary>
/// A square of the grid. Core measures everything in cells: the center of cell (2, 3) is the
/// point (2.5, 3.5). Only the rendering layer knows how many pixels a cell takes.
/// </summary>
/// <param name="X">Column, 0 on the left.</param>
/// <param name="Y">Row, 0 at the top.</param>
public readonly record struct Cell(int X, int Y)
{
    /// <summary>Center of the cell.</summary>
    public Vector2 Center => new(X + 0.5f, Y + 0.5f);

    /// <summary>The cell that contains a point.</summary>
    /// <param name="position">Any position, in cells.</param>
    public static Cell At(Vector2 position) => new((int)MathF.Floor(position.X), (int)MathF.Floor(position.Y));

    /// <summary>Steps between two cells when walking on an empty grid.</summary>
    /// <param name="other">The other cell.</param>
    public int StepsTo(Cell other) => Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
}
