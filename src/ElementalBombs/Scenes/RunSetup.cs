using System;
using ElementalBombs.Core;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Stages;
using ElementalBombs.Settings;

namespace ElementalBombs.Scenes;

/// <summary>What to play and where to go afterwards.</summary>
/// <param name="Stage">Campaign stage, or null in quick play.</param>
/// <param name="Arena">Number of the generated arena (quick play only).</param>
/// <param name="Rules">Rules of the run.</param>
/// <param name="CreateMap">Builds a fresh arena; every attempt needs its own.</param>
/// <param name="ReturnTo">Scene the result screen goes back to.</param>
public sealed record RunSetup(StageId? Stage, int Arena, RunRules Rules, Func<ArenaMap> CreateMap, IScene ReturnTo)
{
    /// <summary>A stage of the campaign.</summary>
    /// <param name="id">Which stage.</param>
    /// <param name="returnTo">Scene to go back to.</param>
    public static RunSetup ForStage(StageId id, IScene returnTo)
    {
        var stage = StageCatalog.Get(id);
        return new RunSetup(id, 0, stage.Rules, stage.CreateMap, returnTo);
    }

    /// <summary>A generated arena.</summary>
    /// <param name="settings">Choices of the player.</param>
    /// <param name="returnTo">Scene to go back to.</param>
    public static RunSetup ForQuickPlay(QuickPlaySettings settings, IScene returnTo)
    {
        // The number is on the HUD, so a good arena can be played again or sent to a friend.
        var arena = settings.Arena > 0 ? settings.Arena : 1 + GameServices.NewSeed() % QuickPlaySettings.MaxArena;
        var recipe = settings.ToRecipe();
        return new RunSetup(null, arena, settings.ToRules(), () => ArenaGenerator.Create(recipe, arena), returnTo);
    }
}
