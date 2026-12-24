namespace ElementalBombs.Core;

/// <summary>How a run went.</summary>
/// <param name="Cleared">True if the player reached the exit.</param>
/// <param name="Seconds">How long it took.</param>
/// <param name="Bombs">Bombs dropped.</param>
/// <param name="LongestChain">Bombs in the longest chain reaction.</param>
/// <param name="ParSeconds">Time of the second star.</param>
/// <param name="ParBombs">Bombs of the third star.</param>
public sealed record RunResult(bool Cleared, float Seconds, int Bombs, int LongestChain, float ParSeconds, int ParBombs)
{
    /// <summary>Star for leaving the arena.</summary>
    public bool ClearStar => Cleared;

    /// <summary>Star for the time.</summary>
    public bool TimeStar => Cleared && Seconds <= ParSeconds;

    /// <summary>Star for the bombs.</summary>
    public bool BombStar => Cleared && Bombs <= ParBombs;

    /// <summary>Stars earned, 0 to 3.</summary>
    public int Stars => (ClearStar ? 1 : 0) + (TimeStar ? 1 : 0) + (BombStar ? 1 : 0);
}
