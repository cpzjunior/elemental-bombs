using System.Collections.Generic;
using ElementalBombs.Core.Stages;

namespace ElementalBombs.Tests;

/// <summary>
/// Two different ways to finish every stage, written for <c>PlayerBot</c>. The tests replay them:
/// a change in the rules or in an arena that makes a stage impossible cannot go unnoticed.
/// </summary>
public static class StageSolutions
{
    /// <summary>Scripts per stage.</summary>
    public static IReadOnlyDictionary<StageId, string[]> All { get; } = new Dictionary<StageId, string[]>
    {
        // Across the top, or down and across the bottom.
        [StageId.FirstSpark] = new[] { "4,2 fire; hide; 10,3 fire; hide; exit", "3,4 fire; hide; 4,7 fire; hide; 10,7 fire; hide; exit" },

        // Any order works; the second one opens the lower half first.
        [StageId.Infestation] = new[] { "fight; exit", "3,5 fire; hide; fight; exit" },

        // Bridge and flame, or ice block and bridge.
        [StageId.ThinIce] = new[] { "5,2 ice; hide; 10,2 ice; hide; exit", "6,7 fire; hide; 11,8 ice; hide; exit" },

        // The second generator can be powered through the plates or from below.
        [StageId.LiveWire] = new[] { "4,1 electric; hide; 7,7 electric; hide; exit", "8,9 electric; hide; 4,2 electric; hide; exit" },

        // Either crate makes a bridge.
        [StageId.Headwind] = new[] { "4,1 air; hide; exit", "4,5 air; hide; exit" },

        // Two fuses, one bomb each.
        [StageId.LongFuse] = new[] { "5,3 fire; hide; exit", "5,7 fire; hide; exit" },

        // Straight through the lower wall, or around through the upper room.
        [StageId.Meltdown] = new[] { "6,7 fire; 7,7 electric; hide; exit", "6,3 electric; 7,3 fire; hide; 12,2 fire; 12,3 electric; hide; exit" },

        // Slip past inside the cloud, or freeze and burn.
        [StageId.Fogbound] = new[] { "4,5 ice; 5,5 fire; hide; exit", "fight; exit" },

        // Ice alone, or a gust to start with.
        [StageId.ColdSnap] = new[] { "fight; exit", "4,3 ice; 5,3 air; hide; fight; exit" },

        // Two blizzards, or one blizzard and two ice bombs.
        [StageId.Whiteout] = new[] { "3,5 ice; 4,5 electric; hide; 8,5 electric; 9,5 ice; hide; exit", "3,5 electric; 4,5 ice; hide; 9,5 ice; hide; 9,5 ice; hide; exit" },

        // One storm in the middle, or one on each side.
        [StageId.StormCell] = new[] { "8,4 electric; 8,5 air; hide; exit", "5,4 air; 5,5 electric; hide; 11,4 electric; 11,5 air; hide; exit" },

        // Fight first, or open the door first.
        [StageId.Laboratory] = new[] { "fight; 15,3 electric; hide; exit", "3,3 fire; hide; fight; 14,1 electric; hide; exit" },
    };
}
