using System.Collections.Generic;
using System.Numerics;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Blasts;
using ElementalBombs.Core.Enemies;

namespace ElementalBombs.Core.Events;

/// <summary>Why something happened to an enemy or to the player.</summary>
public enum HarmCause
{
    /// <summary>An explosion.</summary>
    Blast,

    /// <summary>Burning oil.</summary>
    BurningOil,

    /// <summary>Deep water.</summary>
    Drowned,

    /// <summary>Frozen and thrown against something.</summary>
    Shattered,

    /// <summary>Touched by an enemy.</summary>
    Touch,
}

/// <summary>A bomb was dropped.</summary>
/// <param name="Element">Its element.</param>
/// <param name="Cell">Where.</param>
public readonly record struct BombDropped(Element Element, Cell Cell);

/// <summary>The player asked for a bomb that is not available.</summary>
public readonly record struct BombDenied;

/// <summary>Another element was selected.</summary>
/// <param name="Element">Which one.</param>
public readonly record struct ElementSelected(Element Element);

/// <summary>A bomb exploded.</summary>
/// <param name="Kind">The explosion it made.</param>
/// <param name="Origin">Where.</param>
/// <param name="Cells">Cells it reached.</param>
/// <param name="ChainLink">Position in the chain (1 for the first).</param>
public readonly record struct BombExploded(BlastKind Kind, Cell Origin, IReadOnlyList<Cell> Cells, int ChainLink);

/// <summary>A block is gone (burned, melted, broken or put out).</summary>
/// <param name="Block">What it was.</param>
/// <param name="Cell">Where.</param>
public readonly record struct BlockDestroyed(Block Block, Cell Cell);

/// <summary>Wind moved a crate.</summary>
/// <param name="From">Where it was.</param>
/// <param name="To">Where it stopped.</param>
/// <param name="Sank">True if it fell into deep water and became a bridge.</param>
public readonly record struct CratePushed(Cell From, Cell To, bool Sank);

/// <summary>Water froze or ice melted.</summary>
/// <param name="Cell">Where.</param>
/// <param name="Froze">True for freezing.</param>
public readonly record struct WaterChanged(Cell Cell, bool Froze);

/// <summary>Oil caught fire.</summary>
/// <param name="Cell">Where.</param>
public readonly record struct OilIgnited(Cell Cell);

/// <summary>A generator was powered.</summary>
/// <param name="Cell">Where.</param>
/// <param name="Left">Generators still off.</param>
public readonly record struct GeneratorPowered(Cell Cell, int Left);

/// <summary>Every generator is on: the doors opened.</summary>
public readonly record struct DoorsOpened;

/// <summary>No enemy is left: the exit opened.</summary>
/// <param name="Cell">Where it is.</param>
public readonly record struct ExitOpened(Cell Cell);

/// <summary>An explosion held an enemy.</summary>
/// <param name="Kind">Which enemy.</param>
/// <param name="Position">Where.</param>
/// <param name="Effect">Frozen or stunned.</param>
public readonly record struct EnemyHeld(EnemyKind Kind, Vector2 Position, HitEffect Effect);

/// <summary>An enemy is gone.</summary>
/// <param name="Kind">Which enemy.</param>
/// <param name="Position">Where.</param>
/// <param name="Cause">What did it.</param>
/// <param name="Left">Enemies left.</param>
public readonly record struct EnemyDefeated(EnemyKind Kind, Vector2 Position, HarmCause Cause, int Left);

/// <summary>The player lost a life.</summary>
/// <param name="Position">Where.</param>
/// <param name="Cause">What did it.</param>
/// <param name="LivesLeft">Lives left.</param>
public readonly record struct PlayerHurt(Vector2 Position, HarmCause Cause, int LivesLeft);

/// <summary>The last bomb was used and the stage is not over: it may be time to restart.</summary>
public readonly record struct OutOfBombs;

/// <summary>The run is over.</summary>
/// <param name="Result">How it went.</param>
/// <param name="Position">Where the player was.</param>
/// <param name="Cause">What took the last life, if that is how it ended.</param>
public readonly record struct RunEnded(RunResult Result, Vector2 Position, HarmCause? Cause);
