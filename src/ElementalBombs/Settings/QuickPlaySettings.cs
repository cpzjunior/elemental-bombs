using System;
using ElementalBombs.Core;
using ElementalBombs.Core.Enemies;
using ElementalBombs.Core.Stages;

namespace ElementalBombs.Settings;

/// <summary>Enemies of quick play.</summary>
public enum EnemyLevel
{
    /// <summary>Three wanderers.</summary>
    Easy,

    /// <summary>Four enemies, some of them with a plan.</summary>
    Normal,

    /// <summary>Six enemies, armored ones included.</summary>
    Hard,
}

/// <summary>How full of crates the arena is.</summary>
public enum CrateLevel
{
    /// <summary>Open spaces.</summary>
    Few,

    /// <summary>Balanced.</summary>
    Normal,

    /// <summary>A warehouse.</summary>
    Many,
}

/// <summary>Choices of the quick play screen, remembered between sessions.</summary>
public sealed class QuickPlaySettings
{
    /// <summary>Fewest lives.</summary>
    public const int MinLives = 1;

    /// <summary>Most lives.</summary>
    public const int MaxLives = 5;

    /// <summary>Shortest range.</summary>
    public const int MinRange = 1;

    /// <summary>Longest range.</summary>
    public const int MaxRange = 5;

    /// <summary>Highest arena number.</summary>
    public const int MaxArena = 999;

    /// <summary>Enemies.</summary>
    public EnemyLevel Enemies { get; set; } = EnemyLevel.Easy;

    /// <summary>Crates.</summary>
    public CrateLevel Crates { get; set; } = CrateLevel.Normal;

    /// <summary>Range of the bombs.</summary>
    public int Range { get; set; } = 2;

    /// <summary>Lives at the start.</summary>
    public int Lives { get; set; } = 3;

    /// <summary>Arena number: the same number always draws the same arena. 0 draws a new one each time.</summary>
    public int Arena { get; set; }

    /// <summary>What the generator should draw.</summary>
    public ArenaRecipe ToRecipe()
    {
        var crates = Crates switch
        {
            CrateLevel.Few => 0.18,
            CrateLevel.Many => 0.45,
            _ => 0.3,
        };
        return Enemies switch
        {
            EnemyLevel.Easy => new ArenaRecipe(crates, 0.1, 3, new[] { EnemyKind.Wanderer }),
            EnemyLevel.Hard => new ArenaRecipe(crates, 0.16, 6, new[] { EnemyKind.Hunter, EnemyKind.Ember, EnemyKind.Armored }),
            _ => new ArenaRecipe(crates, 0.14, 4, new[] { EnemyKind.Wanderer, EnemyKind.Hunter, EnemyKind.Ember }),
        };
    }

    /// <summary>The rules: every bomb, without limits.</summary>
    public RunRules ToRules() => RunRules.Default with
    {
        Objective = Objective.DefeatEnemies,
        FireBombs = RunRules.Unlimited,
        IceBombs = RunRules.Unlimited,
        ElectricBombs = RunRules.Unlimited,
        AirBombs = RunRules.Unlimited,
        BlastRange = Range,
        Lives = Lives,
        ParSeconds = Enemies == EnemyLevel.Hard ? 90f : 60f,
        ParBombs = Enemies == EnemyLevel.Hard ? 16 : 10,
    };

    /// <summary>Brings every value back into its valid range.</summary>
    public void Sanitize()
    {
        Enemies = Enum.IsDefined(Enemies) ? Enemies : EnemyLevel.Easy;
        Crates = Enum.IsDefined(Crates) ? Crates : CrateLevel.Normal;
        Range = Math.Clamp(Range, MinRange, MaxRange);
        Lives = Math.Clamp(Lives, MinLives, MaxLives);
        Arena = Math.Clamp(Arena, 0, MaxArena);
    }
}
