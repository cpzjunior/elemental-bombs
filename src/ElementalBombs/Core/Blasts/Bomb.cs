using System.Collections.Generic;
using ElementalBombs.Core.Arena;

namespace ElementalBombs.Core.Blasts;

/// <summary>A bomb on the floor, waiting for its fuse or for another explosion.</summary>
public sealed class Bomb
{
    /// <summary>Drops a bomb.</summary>
    /// <param name="element">Its element.</param>
    /// <param name="cell">Where it is.</param>
    /// <param name="fuseSeconds">Time until it goes off by itself.</param>
    public Bomb(Element element, Cell cell, float fuseSeconds)
    {
        Element = element;
        Cell = cell;
        FuseLeft = fuseSeconds;
        Kind = BlastCatalog.Pure(element);
    }

    /// <summary>Its element.</summary>
    public Element Element { get; }

    /// <summary>Where it is.</summary>
    public Cell Cell { get; }

    /// <summary>Seconds until it goes off.</summary>
    public float FuseLeft { get; private set; }

    /// <summary>The explosion it will make.</summary>
    public BlastKind Kind { get; private set; }

    /// <summary>Position in a chain reaction: 1 for a bomb that went off by itself.</summary>
    public int ChainLink { get; private set; } = 1;

    /// <summary>True once another explosion has reached it.</summary>
    public bool IsTriggered { get; private set; }

    /// <summary>Burns the fuse.</summary>
    /// <param name="deltaSeconds">Time that passed.</param>
    /// <returns>True when it is time to go off.</returns>
    public bool Tick(float deltaSeconds)
    {
        FuseLeft -= deltaSeconds;
        return FuseLeft <= 0f;
    }

    /// <summary>Reached by an explosion: it goes off a moment later, mixed with what reached it.</summary>
    /// <param name="trigger">What reached it.</param>
    /// <param name="link">Position of the trigger in the chain.</param>
    /// <param name="delaySeconds">The moment: short, but long enough to see the chain run.</param>
    public void Trigger(BlastKind trigger, int link, float delaySeconds)
    {
        if (IsTriggered)
        {
            return;
        }

        IsTriggered = true;
        Kind = BlastCatalog.Combine(Element, trigger);
        ChainLink = link + 1;
        FuseLeft = delaySeconds;
    }
}

/// <summary>An explosion still visible, and still dangerous, on the arena.</summary>
public sealed class ActiveBlast
{
    /// <summary>Records an explosion.</summary>
    /// <param name="kind">Which explosion.</param>
    /// <param name="origin">Cell of the bomb.</param>
    /// <param name="cells">Cells it reached.</param>
    /// <param name="seconds">How long it stays.</param>
    public ActiveBlast(BlastKind kind, Cell origin, IReadOnlyList<Cell> cells, float seconds)
    {
        Kind = kind;
        Origin = origin;
        Cells = cells;
        Duration = seconds;
        SecondsLeft = seconds;
    }

    /// <summary>Which explosion.</summary>
    public BlastKind Kind { get; }

    /// <summary>Cell of the bomb.</summary>
    public Cell Origin { get; }

    /// <summary>Cells it reached.</summary>
    public IReadOnlyList<Cell> Cells { get; }

    /// <summary>How long it stays in total.</summary>
    public float Duration { get; }

    /// <summary>How long it still stays.</summary>
    public float SecondsLeft { get; private set; }

    /// <summary>Ages it.</summary>
    /// <param name="deltaSeconds">Time that passed.</param>
    public void Tick(float deltaSeconds) => SecondsLeft -= deltaSeconds;
}
