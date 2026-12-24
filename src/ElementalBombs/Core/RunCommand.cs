using System.Numerics;
using ElementalBombs.Core.Blasts;

namespace ElementalBombs.Core;

/// <summary>
/// What a controller wants this frame. Keyboard, gamepad and the bot all speak this language, and
/// <see cref="StageRun"/> applies the same limits to all of them.
/// </summary>
/// <param name="Direction">Wanted movement (any length); zero to stand still.</param>
/// <param name="DropBomb">Drop a bomb of the selected element here.</param>
/// <param name="Select">Element to select first, if any.</param>
/// <param name="Cycle">-1 or 1 to select the previous or next element; 0 for no change.</param>
public readonly record struct RunCommand(Vector2 Direction, bool DropBomb = false, Element? Select = null, int Cycle = 0)
{
    /// <summary>Stand still.</summary>
    public static RunCommand None => new(Vector2.Zero);
}
