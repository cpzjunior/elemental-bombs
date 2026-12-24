namespace ElementalBombs.Core.Blasts;

/// <summary>The four bombs of the player.</summary>
public enum Element
{
    /// <summary>Burns crates, melts ice, lights oil.</summary>
    Fire,

    /// <summary>Freezes water and enemies, puts out flames.</summary>
    Ice,

    /// <summary>Runs through water and metal, powers generators.</summary>
    Electric,

    /// <summary>Pushes crates and enemies.</summary>
    Air,
}

/// <summary>Every explosion: the four pure ones, and one for each pair of elements.</summary>
public enum BlastKind
{
    /// <summary>Fire.</summary>
    Fire,

    /// <summary>Ice.</summary>
    Ice,

    /// <summary>Electricity.</summary>
    Electric,

    /// <summary>Air.</summary>
    Air,

    /// <summary>Fire and ice: a cloud that hides the player.</summary>
    Steam,

    /// <summary>Fire and electricity: goes through almost everything and breaks metal.</summary>
    Plasma,

    /// <summary>Ice and electricity: freezes a square area, even behind walls.</summary>
    Blizzard,

    /// <summary>Fire and air: flames that turn corners.</summary>
    Firestorm,

    /// <summary>Ice and air: freezes enemies and throws them against the wall.</summary>
    FrostGust,

    /// <summary>Electricity and air: lightning strikes enemies and generators around.</summary>
    Thunderstorm,
}
