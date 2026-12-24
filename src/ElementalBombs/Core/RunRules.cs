using System.Collections.Generic;
using ElementalBombs.Core.Blasts;

namespace ElementalBombs.Core;

/// <summary>What opens the exit.</summary>
public enum Objective
{
    /// <summary>The exit is open from the start: getting there is the puzzle.</summary>
    ReachExit,

    /// <summary>The exit opens when no enemy is left.</summary>
    DefeatEnemies,
}

/// <summary>
/// Every number of a run. Stages and quick play change them with <c>with</c>, so the rules read
/// data and never ask "which stage is this?".
/// </summary>
public sealed record RunRules
{
    /// <summary>Ammunition that never ends.</summary>
    public const int Unlimited = -1;

    /// <summary>The normal numbers.</summary>
    public static RunRules Default { get; } = new();

    /// <summary>What opens the exit.</summary>
    public Objective Objective { get; init; } = Objective.ReachExit;

    /// <summary>Lives at the start.</summary>
    public int Lives { get; init; } = 3;

    /// <summary>Fire bombs (0 if the stage has none, <see cref="Unlimited"/> if they never end).</summary>
    public int FireBombs { get; init; }

    /// <summary>Ice bombs.</summary>
    public int IceBombs { get; init; }

    /// <summary>Electric bombs.</summary>
    public int ElectricBombs { get; init; }

    /// <summary>Air bombs.</summary>
    public int AirBombs { get; init; }

    /// <summary>Bombs that may be on the floor at the same time.</summary>
    public int MaxActiveBombs { get; init; } = 3;

    /// <summary>Range of a plain bomb, in cells.</summary>
    public int BlastRange { get; init; } = 2;

    /// <summary>Time of the second star.</summary>
    public float ParSeconds { get; init; } = 60f;

    /// <summary>Bombs of the third star.</summary>
    public int ParBombs { get; init; } = 3;

    /// <summary>Player speed, in cells per second.</summary>
    public float PlayerSpeed { get; init; } = 4.2f;

    /// <summary>Multiplies the speed of every enemy.</summary>
    public float EnemySpeedFactor { get; init; } = 1f;

    /// <summary>Time from dropping a bomb to its explosion.</summary>
    public float FuseSeconds { get; init; } = 2.4f;

    /// <summary>Time between two explosions of a chain.</summary>
    public float ChainDelaySeconds { get; init; } = 0.14f;

    /// <summary>How long an explosion stays dangerous.</summary>
    public float BlastSeconds { get; init; } = 0.4f;

    /// <summary>How long oil burns.</summary>
    public float OilSeconds { get; init; } = 1.1f;

    /// <summary>Time fire takes to reach the next oil.</summary>
    public float SpreadSeconds { get; init; } = 0.08f;

    /// <summary>How long a cloud of steam stays.</summary>
    public float SteamSeconds { get; init; } = 7f;

    /// <summary>How long ice holds an enemy.</summary>
    public float FreezeSeconds { get; init; } = 6f;

    /// <summary>How long electricity holds an enemy.</summary>
    public float StunSeconds { get; init; } = 3f;

    /// <summary>How far wind pushes, in cells.</summary>
    public int PushCells { get; init; } = 3;

    /// <summary>Speed of whatever the wind carries, in cells per second.</summary>
    public float SlideSpeed { get; init; } = 12f;

    /// <summary>Time without harm after losing a life.</summary>
    public float ShieldSeconds { get; init; } = 2.5f;

    /// <summary>Ammunition of an element.</summary>
    /// <param name="element">Which element.</param>
    public int BombsOf(Element element) => element switch
    {
        Element.Fire => FireBombs,
        Element.Ice => IceBombs,
        Element.Electric => ElectricBombs,
        _ => AirBombs,
    };

    /// <summary>The elements the stage gives, in the usual order.</summary>
    public IEnumerable<Element> Elements
    {
        get
        {
            foreach (var element in new[] { Element.Fire, Element.Ice, Element.Electric, Element.Air })
            {
                if (BombsOf(element) != 0)
                {
                    yield return element;
                }
            }
        }
    }
}
