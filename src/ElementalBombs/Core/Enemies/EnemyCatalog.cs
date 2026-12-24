using System;

namespace ElementalBombs.Core.Enemies;

/// <summary>The enemies.</summary>
public enum EnemyKind
{
    /// <summary>Walks anywhere, without a goal.</summary>
    Wanderer,

    /// <summary>Goes after the player when it sees one.</summary>
    Hunter,

    /// <summary>Made of fire: immune to it, killed by ice. Charges along straight lines.</summary>
    Ember,

    /// <summary>Slow, never loses track of the player, only hurt while frozen or by plasma.</summary>
    Armored,
}

/// <summary>How an enemy picks its way.</summary>
public enum Behavior
{
    /// <summary>Random turns.</summary>
    Wander,

    /// <summary>Shortest way to a player within sight.</summary>
    Chase,

    /// <summary>Wanders until the player is on a clear straight line, then runs at them.</summary>
    Charge,
}

/// <summary>An enemy as data: a new one is a new entry here, not a new class.</summary>
/// <param name="Kind">Which enemy.</param>
/// <param name="Behavior">How it picks its way.</param>
/// <param name="Speed">Cells per second.</param>
/// <param name="ExcitedSpeed">Cells per second while it goes after the player.</param>
/// <param name="Sight">Longest way, in steps, at which it notices the player.</param>
/// <param name="MistakeChance">Chance of a random turn instead of the right one.</param>
/// <param name="FireProof">Fire does nothing to it.</param>
/// <param name="DiesToIce">Ice kills it instead of freezing it.</param>
/// <param name="Armored">Only hurt while frozen, or by an explosion that breaks metal.</param>
public sealed record EnemyProfile(
    EnemyKind Kind,
    Behavior Behavior,
    float Speed,
    float ExcitedSpeed,
    int Sight,
    float MistakeChance,
    bool FireProof = false,
    bool DiesToIce = false,
    bool Armored = false);

/// <summary>Every enemy of the game.</summary>
public static class EnemyCatalog
{
    private static readonly EnemyProfile Wanderer = new(EnemyKind.Wanderer, Behavior.Wander, 1.5f, 1.5f, 0, 0f);
    private static readonly EnemyProfile Hunter = new(EnemyKind.Hunter, Behavior.Chase, 1.6f, 2.2f, 8, 0.2f);
    private static readonly EnemyProfile Ember = new(EnemyKind.Ember, Behavior.Charge, 1.7f, 3f, 7, 0f, FireProof: true, DiesToIce: true);
    private static readonly EnemyProfile Armored = new(EnemyKind.Armored, Behavior.Chase, 1.1f, 1.4f, 40, 0.15f, Armored: true);

    /// <summary>Data of an enemy.</summary>
    /// <param name="kind">Which enemy.</param>
    public static EnemyProfile Get(EnemyKind kind) => kind switch
    {
        EnemyKind.Wanderer => Wanderer,
        EnemyKind.Hunter => Hunter,
        EnemyKind.Ember => Ember,
        EnemyKind.Armored => Armored,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown enemy."),
    };
}
