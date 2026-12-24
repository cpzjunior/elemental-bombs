using System;
using System.Collections.Generic;
using System.Linq;

namespace ElementalBombs.Core.Blasts;

/// <summary>How an explosion spreads.</summary>
public enum BlastShape
{
    /// <summary>Four straight arms; the first block stops each of them.</summary>
    Cross,

    /// <summary>Four straight arms that only stop at walls, doors and generators.</summary>
    Piercing,

    /// <summary>Fills open cells step by step, turning corners.</summary>
    Flood,

    /// <summary>A square around the bomb; walls do not matter.</summary>
    Square,

    /// <summary>The cells around the bomb, plus every target within reach.</summary>
    Lightning,
}

/// <summary>What an explosion does, as data. The rules only read these switches.</summary>
/// <param name="Kind">Which explosion.</param>
/// <param name="Shape">How it spreads.</param>
/// <param name="ExtraRange">Added to the range of the stage.</param>
/// <param name="FixedRange">Range that ignores the stage, or 0.</param>
/// <param name="Burns">Burns crates and oil, melts ice.</param>
/// <param name="Freezes">Freezes water and enemies, puts out flames.</param>
/// <param name="Shocks">Powers generators and runs through conductors.</param>
/// <param name="Pushes">Moves crates and enemies away.</param>
/// <param name="BreaksMetal">Destroys metal blocks and ignores armor.</param>
/// <param name="HurtsPlayer">Costs a life to whoever dropped it.</param>
public sealed record BlastProfile(
    BlastKind Kind,
    BlastShape Shape,
    int ExtraRange = 0,
    int FixedRange = 0,
    bool Burns = false,
    bool Freezes = false,
    bool Shocks = false,
    bool Pushes = false,
    bool BreaksMetal = false,
    bool HurtsPlayer = true)
{
    /// <summary>How far it reaches in a stage.</summary>
    /// <param name="stageRange">Range of the plain bombs of the stage.</param>
    public int Reach(int stageRange) => FixedRange > 0 ? FixedRange : stageRange + ExtraRange;
}

/// <summary>
/// The chemistry table of the game. Two elements always give the same result, whichever bomb
/// goes off first, so what a player learns in one stage holds in every other.
/// </summary>
public static class BlastCatalog
{
    private static readonly Dictionary<BlastKind, BlastProfile> Profiles = new BlastProfile[]
    {
        new(BlastKind.Fire, BlastShape.Cross, Burns: true),
        new(BlastKind.Ice, BlastShape.Cross, Freezes: true),
        new(BlastKind.Electric, BlastShape.Cross, Shocks: true),
        new(BlastKind.Air, BlastShape.Cross, ExtraRange: 1, Pushes: true, HurtsPlayer: false),
        new(BlastKind.Steam, BlastShape.Flood, FixedRange: 4, HurtsPlayer: false),
        new(BlastKind.Plasma, BlastShape.Piercing, ExtraRange: 2, Burns: true, Shocks: true, BreaksMetal: true),
        new(BlastKind.Blizzard, BlastShape.Square, FixedRange: 2, Freezes: true),
        new(BlastKind.Firestorm, BlastShape.Flood, FixedRange: 3, Burns: true),
        new(BlastKind.FrostGust, BlastShape.Cross, ExtraRange: 3, Freezes: true, Pushes: true),
        new(BlastKind.Thunderstorm, BlastShape.Lightning, FixedRange: 5, Shocks: true),
    }.ToDictionary(profile => profile.Kind);

    /// <summary>The six explosions made of two elements.</summary>
    public static IReadOnlyList<BlastKind> Combinations { get; } = new[]
    {
        BlastKind.Steam, BlastKind.Plasma, BlastKind.Blizzard, BlastKind.Firestorm, BlastKind.FrostGust, BlastKind.Thunderstorm,
    };

    /// <summary>What an explosion does.</summary>
    /// <param name="kind">Which explosion.</param>
    public static BlastProfile Get(BlastKind kind) => Profiles[kind];

    /// <summary>The explosion of a single element.</summary>
    /// <param name="element">The element.</param>
    public static BlastKind Pure(Element element) => element switch
    {
        Element.Fire => BlastKind.Fire,
        Element.Ice => BlastKind.Ice,
        Element.Electric => BlastKind.Electric,
        _ => BlastKind.Air,
    };

    /// <summary>The element of a pure explosion, or null for a combination.</summary>
    /// <param name="kind">Which explosion.</param>
    public static Element? ElementOf(BlastKind kind) => kind switch
    {
        BlastKind.Fire => Element.Fire,
        BlastKind.Ice => Element.Ice,
        BlastKind.Electric => Element.Electric,
        BlastKind.Air => Element.Air,
        _ => null,
    };

    /// <summary>The two elements of a combination.</summary>
    /// <param name="kind">One of <see cref="Combinations"/>.</param>
    public static (Element First, Element Second) PartsOf(BlastKind kind) => kind switch
    {
        BlastKind.Steam => (Element.Fire, Element.Ice),
        BlastKind.Plasma => (Element.Fire, Element.Electric),
        BlastKind.Blizzard => (Element.Ice, Element.Electric),
        BlastKind.Firestorm => (Element.Fire, Element.Air),
        BlastKind.FrostGust => (Element.Ice, Element.Air),
        BlastKind.Thunderstorm => (Element.Electric, Element.Air),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Not a combination."),
    };

    /// <summary>
    /// What a bomb becomes when an explosion sets it off. Only a pure explosion of another
    /// element mixes: a third element would need rules nobody could remember.
    /// </summary>
    /// <param name="bomb">Element of the bomb.</param>
    /// <param name="trigger">The explosion that reached it.</param>
    public static BlastKind Combine(Element bomb, BlastKind trigger)
    {
        if (ElementOf(trigger) is not { } other || other == bomb)
        {
            return Pure(bomb);
        }

        foreach (var kind in Combinations)
        {
            var (first, second) = PartsOf(kind);
            if ((first == bomb && second == other) || (first == other && second == bomb))
            {
                return kind;
            }
        }

        return Pure(bomb);
    }
}
