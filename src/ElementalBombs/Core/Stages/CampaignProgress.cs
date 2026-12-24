using System;
using System.Collections.Generic;
using System.Linq;
using ElementalBombs.Core.Blasts;

namespace ElementalBombs.Core.Stages;

/// <summary>The best a player has done on one stage.</summary>
public sealed class StageRecord
{
    /// <summary>Most stars earned in a single run (0 to 3).</summary>
    public int Stars { get; set; }

    /// <summary>Fastest clear in seconds; 0 if never cleared.</summary>
    public float BestSeconds { get; set; }

    /// <summary>Fewest bombs of a clear; -1 if never cleared.</summary>
    public int FewestBombs { get; set; } = -1;

    /// <summary>How many times the player cleared it.</summary>
    public int Clears { get; set; }

    /// <summary>How many times the player tried.</summary>
    public int Attempts { get; set; }
}

/// <summary>What a finished run changed in the campaign.</summary>
/// <param name="NewStars">Stars added to the total (only stars better than the previous best count).</param>
/// <param name="NewRecord">True if it beat the time or the bombs of an earlier clear.</param>
/// <param name="Unlocked">Stages opened by the new stars.</param>
public sealed record CampaignUpdate(int NewStars, bool NewRecord, IReadOnlyList<StageId> Unlocked);

/// <summary>
/// The campaign progress, saved as JSON. Stars open the stages, so a player stuck on one can go
/// back and polish another. Combinations are remembered too: the panel beside the arena shows
/// only the ones the player has already caused.
/// </summary>
public sealed class CampaignProgress
{
    /// <summary>Records per stage; a missing entry means never played.</summary>
    public Dictionary<StageId, StageRecord> Records { get; set; } = new();

    /// <summary>Combinations the player has caused at least once.</summary>
    public List<BlastKind> Discovered { get; set; } = new();

    /// <summary>Sum of the best stars of every stage.</summary>
    public int TotalStars => Records.Values.Sum(record => record.Stars);

    /// <summary>Record of a stage (an empty one if never played).</summary>
    /// <param name="stage">Which stage.</param>
    public StageRecord RecordOf(StageId stage) => Records.TryGetValue(stage, out var record) ? record : new StageRecord();

    /// <summary>True if the stage can be played.</summary>
    /// <param name="stage">Which stage.</param>
    public bool IsUnlocked(StageId stage) => TotalStars >= StageCatalog.Get(stage).StarsToUnlock;

    /// <summary>Remembers a combination.</summary>
    /// <param name="kind">Any explosion; pure ones are ignored.</param>
    /// <returns>True if it is new.</returns>
    public bool Discover(BlastKind kind)
    {
        if (!BlastCatalog.Combinations.Contains(kind) || Discovered.Contains(kind))
        {
            return false;
        }

        Discovered.Add(kind);
        return true;
    }

    /// <summary>Stores the result of a run and reports what changed.</summary>
    /// <param name="stage">Stage played.</param>
    /// <param name="result">How it went.</param>
    public CampaignUpdate Record(StageId stage, RunResult result)
    {
        var lockedBefore = StageCatalog.All.Where(definition => !IsUnlocked(definition.Id)).Select(definition => definition.Id).ToList();
        if (!Records.TryGetValue(stage, out var record))
        {
            record = new StageRecord();
            Records[stage] = record;
        }

        record.Attempts++;
        var newStars = Math.Max(0, result.Stars - record.Stars);
        record.Stars = Math.Max(record.Stars, result.Stars);
        var isRecord = false;
        if (result.Cleared)
        {
            isRecord = record.Clears > 0 && (result.Seconds < record.BestSeconds || result.Bombs < record.FewestBombs);
            record.BestSeconds = record.Clears == 0 ? result.Seconds : MathF.Min(record.BestSeconds, result.Seconds);
            record.FewestBombs = record.Clears == 0 ? result.Bombs : Math.Min(record.FewestBombs, result.Bombs);
            record.Clears++;
        }

        return new CampaignUpdate(newStars, isRecord, lockedBefore.Where(IsUnlocked).ToList());
    }

    /// <summary>Fixes values that may have been hand-edited or saved by an older version.</summary>
    public void Sanitize()
    {
        Records = (Records ?? new Dictionary<StageId, StageRecord>())
            .Where(pair => Enum.IsDefined(pair.Key) && pair.Value is not null)
            .ToDictionary(pair => pair.Key, pair => pair.Value);

        foreach (var record in Records.Values)
        {
            record.Stars = Math.Clamp(record.Stars, 0, StageCatalog.StarsPerStage);
            record.Clears = Math.Max(0, record.Clears);
            record.Attempts = Math.Max(record.Clears, record.Attempts);
            record.BestSeconds = float.IsFinite(record.BestSeconds) && record.Clears > 0 ? MathF.Max(0f, record.BestSeconds) : 0f;
            record.FewestBombs = record.Clears > 0 ? Math.Max(0, record.FewestBombs) : -1;
        }

        Discovered = (Discovered ?? new List<BlastKind>()).Where(kind => BlastCatalog.Combinations.Contains(kind)).Distinct().ToList();
    }
}
