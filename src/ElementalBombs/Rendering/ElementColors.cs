using ElementalBombs.Core.Blasts;
using Microsoft.Xna.Framework;

namespace ElementalBombs.Rendering;

/// <summary>
/// One color per explosion, the same everywhere: bombs, flames, panels and texts. Color is never
/// the only clue: every element also has its own icon.
/// </summary>
public static class ElementColors
{
    /// <summary>Color of an element.</summary>
    /// <param name="element">Which element.</param>
    public static Color Of(Element element) => Of(BlastCatalog.Pure(element));

    /// <summary>Color of an explosion.</summary>
    /// <param name="kind">Which explosion.</param>
    public static Color Of(BlastKind kind) => kind switch
    {
        BlastKind.Fire => new Color(255, 122, 52),
        BlastKind.Ice => new Color(116, 206, 255),
        BlastKind.Electric => new Color(255, 224, 78),
        BlastKind.Air => new Color(166, 236, 190),
        BlastKind.Steam => new Color(206, 212, 224),
        BlastKind.Plasma => new Color(255, 96, 214),
        BlastKind.Blizzard => new Color(128, 158, 255),
        BlastKind.Firestorm => new Color(255, 74, 40),
        BlastKind.FrostGust => new Color(130, 246, 240),
        _ => new Color(186, 134, 255),
    };
}
