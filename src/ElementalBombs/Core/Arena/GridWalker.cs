using System;
using System.Numerics;

namespace ElementalBombs.Core.Arena;

/// <summary>
/// Movement on the grid, shared by the player and the enemies. A walker goes from the center of a
/// cell to the center of a neighbor and only turns at centers, so it always ends up aligned: a
/// short tap is exactly one cell, and nobody gets stuck on a corner.
/// </summary>
public sealed class GridWalker
{
    private Cell _from;
    private Cell _to;

    /// <summary>Places a walker.</summary>
    /// <param name="cell">Starting cell.</param>
    /// <param name="facing">Where it looks.</param>
    public GridWalker(Cell cell, Direction facing = Direction.Down)
    {
        Facing = facing;
        Place(cell);
    }

    /// <summary>Position, in cells.</summary>
    public Vector2 Position { get; private set; }

    /// <summary>The cell it occupies (the nearest one, while it moves).</summary>
    public Cell Cell => Cell.At(Position);

    /// <summary>Where it looks.</summary>
    public Direction Facing { get; private set; }

    /// <summary>True while it goes from one cell to another.</summary>
    public bool IsMoving { get; private set; }

    /// <summary>The cell where the current step ends (its own cell when it stands still).</summary>
    public Cell Destination => _to;

    /// <summary>True exactly at the center of a cell, where turns are possible.</summary>
    public bool IsAtCenter => _from == _to;

    /// <summary>True while the wind carries it.</summary>
    public bool IsSliding { get; private set; }

    /// <summary>Puts it on a cell at once.</summary>
    /// <param name="cell">New cell.</param>
    public void Place(Cell cell)
    {
        _from = cell;
        _to = cell;
        Position = cell.Center;
        IsMoving = false;
        IsSliding = false;
    }

    /// <summary>Starts a slide: until it ends, the walker does not walk.</summary>
    /// <param name="target">Where the slide ends.</param>
    public void Slide(Cell target)
    {
        _from = target;
        _to = target;
        IsSliding = target.Center != Position;
        IsMoving = false;
    }

    /// <summary>Moves a sliding walker.</summary>
    /// <param name="distance">How far, in cells.</param>
    /// <returns>True when the slide ends in this step.</returns>
    public bool AdvanceSlide(float distance)
    {
        if (!IsSliding)
        {
            return false;
        }

        MoveToward(_to.Center, distance, out _);
        IsSliding = Position != _to.Center;
        return !IsSliding;
    }

    /// <summary>Walks.</summary>
    /// <param name="distance">How far this step goes, in cells.</param>
    /// <param name="first">Wanted direction, or null to stop at the next center.</param>
    /// <param name="second">Taken when the first one is blocked.</param>
    /// <param name="canEnter">Tells whether a cell can be walked into.</param>
    /// <param name="stopAtCenter">True to end the step at the first center, for whoever decides there.</param>
    public void Walk(float distance, Direction? first, Direction? second, Func<Cell, bool> canEnter, bool stopAtCenter = false)
    {
        if (IsSliding)
        {
            return;
        }

        while (distance > 0f)
        {
            if (IsAtCenter)
            {
                if ((Choose(first, canEnter) ?? Choose(second, canEnter)) is { } direction)
                {
                    Facing = direction;
                    _to = _from.Step(direction);
                }
                else
                {
                    // Blocked: it still turns to look at what is in the way.
                    Facing = first ?? Facing;
                    IsMoving = false;
                    return;
                }
            }
            else if ((first == Directions.Opposite(Facing) || !canEnter(_to)) && canEnter(_from))
            {
                // Turning around does not wait for the center, and neither does a crate that
                // slid into the way.
                (_from, _to) = (_to, _from);
                Facing = Directions.Opposite(Facing);
            }

            IsMoving = true;
            MoveToward(_to.Center, distance, out distance);
            if (Position == _to.Center)
            {
                _from = _to;
                if (stopAtCenter)
                {
                    return;
                }
            }
        }
    }

    private Direction? Choose(Direction? wish, Func<Cell, bool> canEnter) =>
        wish is { } direction && canEnter(_from.Step(direction)) ? direction : null;

    private void MoveToward(Vector2 target, float distance, out float left)
    {
        var path = target - Position;
        var length = path.Length();
        if (length <= distance)
        {
            Position = target;
            left = distance - length;
            return;
        }

        Position += path / length * distance;
        left = 0f;
    }
}
