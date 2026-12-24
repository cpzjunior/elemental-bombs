using System;
using System.Collections.Generic;
using System.Numerics;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Blasts;

namespace ElementalBombs.Core.Enemies;

/// <summary>What an explosion did to an enemy.</summary>
public enum HitEffect
{
    /// <summary>Nothing.</summary>
    None,

    /// <summary>It cannot move for a while.</summary>
    Stunned,

    /// <summary>It cannot move, slides far when pushed, and any harm shatters it.</summary>
    Frozen,

    /// <summary>It is gone.</summary>
    Defeated,
}

/// <summary>An enemy: a walker with a way of choosing where to go and a set of weaknesses.</summary>
public sealed class Enemy
{
    private readonly GridWalker _walker;
    private Direction? _next;

    /// <summary>Creates an enemy.</summary>
    /// <param name="spawn">Who and where.</param>
    public Enemy(EnemySpawn spawn)
    {
        Profile = EnemyCatalog.Get(spawn.Kind);
        _walker = new GridWalker(spawn.Cell);
    }

    /// <summary>Its data.</summary>
    public EnemyProfile Profile { get; }

    /// <summary>Which enemy.</summary>
    public EnemyKind Kind => Profile.Kind;

    /// <summary>Position, in cells.</summary>
    public Vector2 Position => _walker.Position;

    /// <summary>The cell it occupies.</summary>
    public Cell Cell => _walker.Cell;

    /// <summary>Where it looks.</summary>
    public Direction Facing => _walker.Facing;

    /// <summary>Seconds of ice left.</summary>
    public float FrozenLeft { get; private set; }

    /// <summary>Seconds of stun left.</summary>
    public float StunLeft { get; private set; }

    /// <summary>True while it is frozen.</summary>
    public bool IsFrozen => FrozenLeft > 0f;

    /// <summary>True while the wind carries it.</summary>
    public bool IsSliding => _walker.IsSliding;

    /// <summary>True while it goes after the player.</summary>
    public bool IsExcited { get; private set; }

    /// <summary>True if touching it costs a life. Frozen, stunned and sliding enemies are harmless.</summary>
    public bool IsDangerous => !IsFrozen && StunLeft <= 0f && !IsSliding;

    /// <summary>What an explosion would do to it now.</summary>
    /// <param name="kind">Which explosion.</param>
    /// <param name="inWater">True if it stands in water, which conducts.</param>
    public HitEffect EffectOf(BlastKind kind, bool inWater)
    {
        var blast = BlastCatalog.Get(kind);
        if (blast.Freezes)
        {
            return Profile.DiesToIce ? HitEffect.Defeated : HitEffect.Frozen;
        }

        if (blast.BreaksMetal)
        {
            return HitEffect.Defeated;
        }

        if (blast.Burns)
        {
            return Harm(Profile.FireProof ? HitEffect.None : HitEffect.Defeated, HitEffect.None);
        }

        if (blast.Shocks)
        {
            // Lightning always harms; plain electricity needs water (or ice around the target).
            var harms = blast.Shape == BlastShape.Lightning || inWater || IsFrozen;
            return Harm(harms ? HitEffect.Defeated : HitEffect.Stunned, HitEffect.Stunned);
        }

        return HitEffect.None;
    }

    /// <summary>Freezes it.</summary>
    /// <param name="seconds">For how long.</param>
    public void Freeze(float seconds)
    {
        FrozenLeft = MathF.Max(FrozenLeft, seconds);
        StunLeft = 0f;
    }

    /// <summary>Stuns it.</summary>
    /// <param name="seconds">For how long.</param>
    public void Stun(float seconds) => StunLeft = MathF.Max(StunLeft, seconds);

    /// <summary>Starts a slide.</summary>
    /// <param name="target">Where it ends.</param>
    public void Slide(Cell target) => _walker.Slide(target);

    /// <summary>One step of its life.</summary>
    /// <param name="deltaSeconds">Duration of the step.</param>
    /// <param name="view">What it can see.</param>
    /// <returns>True if a slide ended in this step.</returns>
    internal bool Update(float deltaSeconds, IEnemyView view)
    {
        if (IsSliding)
        {
            return _walker.AdvanceSlide(view.Rules.SlideSpeed * deltaSeconds);
        }

        if (IsFrozen || StunLeft > 0f)
        {
            FrozenLeft = MathF.Max(0f, FrozenLeft - deltaSeconds);
            StunLeft = MathF.Max(0f, StunLeft - deltaSeconds);
            return false;
        }

        if (_walker.IsAtCenter)
        {
            _next = ChooseDirection(view);
        }

        var speed = (IsExcited ? Profile.ExcitedSpeed : Profile.Speed) * view.Rules.EnemySpeedFactor;

        // Stopping at each center gives it a decision per cell.
        _walker.Walk(speed * deltaSeconds, _next, null, cell => view.CanEnemyEnter(this, cell), stopAtCenter: true);
        return false;
    }

    private Direction? ChooseDirection(IEnemyView view)
    {
        IsExcited = false;
        if (view.PlayerCell is { } player)
        {
            var chase = Profile.Behavior switch
            {
                Behavior.Chase => ChaseStep(view, player),
                Behavior.Charge => ChargeStep(view, player),
                _ => null,
            };
            if (chase is not null)
            {
                IsExcited = true;
                if (view.Random.NextDouble() >= Profile.MistakeChance)
                {
                    return chase;
                }
            }
        }

        return WanderStep(view);
    }

    private Direction? ChaseStep(IEnemyView view, Cell player) =>
        view.StepsToPlayer(Cell) <= Profile.Sight
            ? ArenaPaths.FirstStep(Cell, player, cell => view.CanEnemyEnter(this, cell))
            : null;

    private Direction? ChargeStep(IEnemyView view, Cell player)
    {
        foreach (var direction in Directions.All)
        {
            for (var step = 1; step <= Profile.Sight; step++)
            {
                var cell = Cell.Step(direction, step);
                if (cell == player)
                {
                    return direction;
                }

                if (!view.CanEnemyEnter(this, cell))
                {
                    break;
                }
            }
        }

        return null;
    }

    /// <summary>Any open way, turning back only in dead ends: it looks busy instead of nervous.</summary>
    private Direction? WanderStep(IEnemyView view)
    {
        var options = new List<Direction>();
        foreach (var direction in Directions.All)
        {
            if (direction != Directions.Opposite(Facing) && view.CanEnemyEnter(this, Cell.Step(direction)))
            {
                options.Add(direction);
            }
        }

        if (options.Count > 0)
        {
            return options[view.Random.Next(options.Count)];
        }

        var back = Directions.Opposite(Facing);
        return view.CanEnemyEnter(this, Cell.Step(back)) ? back : null;
    }

    /// <summary>Applies the armor: without ice around it, harm becomes something milder.</summary>
    private HitEffect Harm(HitEffect effect, HitEffect whenProtected) =>
        effect == HitEffect.Defeated && Profile.Armored && !IsFrozen ? whenProtected : effect;
}

/// <summary>What the enemies may know about the run. A narrow view keeps them from cheating.</summary>
internal interface IEnemyView
{
    /// <summary>Numbers of the stage.</summary>
    RunRules Rules { get; }

    /// <summary>Seeded randomness.</summary>
    Random Random { get; }

    /// <summary>Where the player is, or null while nobody can see them (steam, or just back).</summary>
    Cell? PlayerCell { get; }

    /// <summary>Steps from a cell to the player, for whoever walks.</summary>
    int StepsToPlayer(Cell from);

    /// <summary>True if an enemy may walk into a cell.</summary>
    bool CanEnemyEnter(Enemy enemy, Cell cell);
}
