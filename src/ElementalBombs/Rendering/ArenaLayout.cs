using ElementalBombs.Core.Arena;
using Microsoft.Xna.Framework;
using NVector2 = System.Numerics.Vector2;

namespace ElementalBombs.Rendering;

/// <summary>
/// Where the arena sits on the virtual screen: below the HUD bar, between the bombs panel (left)
/// and the combinations panel (right). The only place that knows how many pixels a cell has.
/// </summary>
public static class ArenaLayout
{
    /// <summary>Height of the bar on top.</summary>
    public const int HudHeight = 84;

    /// <summary>Pixels per cell.</summary>
    public const int CellSize = 56;

    /// <summary>Left edge of the arena; also the width of each side panel.</summary>
    public const int Left = (GameInfo.VirtualWidth - ArenaMap.Width * CellSize) / 2;

    /// <summary>Top edge of the arena.</summary>
    public const int Top = HudHeight + 10;

    /// <summary>The whole arena.</summary>
    public static Rectangle Bounds => new(Left, Top, ArenaMap.Width * CellSize, ArenaMap.Height * CellSize);

    /// <summary>Converts a position in cells to the virtual screen.</summary>
    /// <param name="position">Position in Core units.</param>
    public static Vector2 ToScreen(NVector2 position) => new(Left + position.X * CellSize, Top + position.Y * CellSize);

    /// <summary>Center of a cell on the virtual screen.</summary>
    /// <param name="cell">Any cell.</param>
    public static Vector2 CenterOf(Cell cell) => ToScreen(cell.Center);
}
