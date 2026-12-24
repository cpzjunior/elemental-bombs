using System.Linq;
using ElementalBombs.Core;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Blasts;
using ElementalBombs.Core.Enemies;
using ElementalBombs.Core.Events;
using Xunit;

namespace ElementalBombs.Tests;

public class RunTests
{
    [Fact]
    public void Fire_burns_a_crate_and_melts_an_ice_block_into_a_puddle()
    {
        var (run, _) = Arenas.Start<BombExploded>(Arenas.Map("c@i"));

        run.Drop(Element.Fire);
        run.Walk(Direction.Down, 3);
        run.Wait(3f);

        Assert.True(run.Map.IsOpen(new Cell(1, 1)));
        Assert.True(run.Map.IsOpen(new Cell(3, 1)));
        Assert.Equal(Floor.Puddle, run.Map.FloorAt(new Cell(3, 1)));
    }

    [Fact]
    public void Ice_makes_a_bridge_and_fire_takes_it_away()
    {
        var (run, _) = Arenas.Start<BombExploded>(Arenas.Map("@~~"));

        run.Drop(Element.Ice);
        run.Walk(Direction.Down, 3);
        run.Wait(3f);
        Assert.Equal(Floor.Ice, run.Map.FloorAt(new Cell(3, 1)));

        run.Walk(Direction.Up, 3);
        run.Drop(Element.Fire);
        run.Walk(Direction.Down, 3);
        run.Wait(3f);
        Assert.Equal(Floor.Water, run.Map.FloorAt(new Cell(3, 1)));
    }

    [Fact]
    public void Doors_open_when_every_generator_is_on()
    {
        var (run, powered) = Arenas.Start<GeneratorPowered>(Arenas.Map("G@.", "D..", "..G"));

        run.Drop(Element.Electric);
        run.Walk(Direction.Down, 3);
        run.Wait(3f);
        Assert.Equal(Block.Door, run.Map.BlockAt(new Cell(1, 2)));

        run.Walk(Direction.Up, 1);
        run.Drop(Element.Electric);
        run.Walk(Direction.Down, 3);
        run.Wait(3f);

        Assert.Equal(new[] { 1, 0 }, powered.Select(generator => generator.Left));
        Assert.Equal(Block.None, run.Map.BlockAt(new Cell(1, 2)));
    }

    [Fact]
    public void Wind_moves_a_crate_until_something_stops_it()
    {
        var (run, pushed) = Arenas.Start<CratePushed>(Arenas.Map("@.c...#"));

        run.Drop(Element.Air);
        run.Wait(3f);

        Assert.Equal(new CratePushed(new Cell(3, 1), new Cell(6, 1), Sank: false), Assert.Single(pushed));
        Assert.Equal(3, run.LivesLeft);
    }

    [Fact]
    public void A_crate_in_deep_water_becomes_a_bridge()
    {
        var (run, pushed) = Arenas.Start<CratePushed>(Arenas.Map("@c~~"));

        run.Drop(Element.Air);
        run.Wait(3f);

        Assert.True(Assert.Single(pushed).Sank);
        Assert.True(run.CanPlayerEnter(new Cell(3, 1)));
        Assert.False(run.CanPlayerEnter(new Cell(4, 1)));
    }

    [Fact]
    public void A_bomb_reached_by_another_element_mixes_with_it()
    {
        var (run, blasts) = Arenas.Start<BombExploded>(Arenas.Map("@"));

        run.Drop(Element.Fire);
        run.Walk(Direction.Right);
        run.Drop(Element.Electric);
        run.Walk(Direction.Down, 5);
        run.Wait(3f);

        Assert.Equal(new[] { BlastKind.Fire, BlastKind.Plasma }, blasts.Select(blast => blast.Kind));
        Assert.Equal(new[] { 1, 2 }, blasts.Select(blast => blast.ChainLink));
    }

    [Fact]
    public void Burning_oil_sets_off_a_bomb_and_mixes_with_it()
    {
        var (run, blasts) = Arenas.Start<BombExploded>(Arenas.Map("@oooooo"));

        run.Drop(Element.Fire);
        run.Walk(Direction.Right, 6);
        run.Drop(Element.Air);
        run.Walk(Direction.Down, 6);
        run.Wait(2f);

        Assert.Equal(BlastKind.Firestorm, blasts[1].Kind);
        Assert.Equal(new Cell(7, 1), blasts[1].Origin);
    }

    [Fact]
    public void Oil_carries_fire_through_a_corridor_of_crates()
    {
        var (run, _) = Arenas.Start<BombExploded>(Arenas.Map("@coococ", ".######"));

        run.Drop(Element.Fire);
        run.Walk(Direction.Down, 4);
        run.Wait(4f);

        Assert.Equal(0, run.Map.Count(Block.Crate));
    }

    [Fact]
    public void The_own_explosion_costs_a_life_and_the_player_starts_again_with_a_shield()
    {
        var (run, hurt) = Arenas.Start<PlayerHurt>(Arenas.Map("@"));

        run.Drop(Element.Fire);
        run.Walk(Direction.Right);
        run.Wait(2.4f);

        Assert.Equal(new[] { 2 }, hurt.Select(harm => harm.LivesLeft));
        Assert.Equal(run.Map.Start, run.Player.Cell);
        Assert.True(run.ShieldLeft > 0f);
    }

    [Fact]
    public void Air_and_steam_do_not_hurt_the_player()
    {
        var (run, hurt) = Arenas.Start<PlayerHurt>(Arenas.Map("@"));

        run.Drop(Element.Air);
        run.Wait(3f);

        Assert.Empty(hurt);
        Assert.False(BlastCatalog.Get(BlastKind.Steam).HurtsPlayer);
    }

    [Fact]
    public void Losing_the_last_life_ends_the_run()
    {
        var (run, ended) = Arenas.Start<RunEnded>(Arenas.Map("@"), Arenas.Rules with { Lives = 1 });

        run.Drop(Element.Ice);
        run.Wait(3f);

        Assert.False(Assert.Single(ended).Result.Cleared);
        Assert.Equal(HarmCause.Blast, ended[0].Cause);
        Assert.Equal(0, run.Result!.Stars);
    }

    [Fact]
    public void A_bomb_blocks_the_way_but_lets_its_owner_leave()
    {
        var (run, _) = Arenas.Start<BombDropped>(Arenas.Map("@"));

        run.Drop(Element.Fire);
        run.Walk(Direction.Right);

        Assert.Equal(new Cell(2, 1), run.Player.Cell);
        Assert.False(run.CanPlayerEnter(new Cell(1, 1)));
    }

    [Fact]
    public void Ammunition_and_active_bombs_have_limits()
    {
        var rules = RunRules.Default with { FireBombs = 2, MaxActiveBombs = 1 };
        var (run, denied) = Arenas.Start<BombDenied>(Arenas.Map("@"), rules);

        run.Drop(Element.Fire);
        run.Walk(Direction.Down, 4);
        run.Drop(Element.Fire);

        Assert.Single(denied);
        Assert.Equal(1, run.AmmoOf(Element.Fire));
        Assert.Equal(1, run.BombsUsed);
    }

    [Fact]
    public void Using_the_last_bomb_suggests_a_restart_once()
    {
        var (run, outOfBombs) = Arenas.Start<OutOfBombs>(Arenas.Map("@"), RunRules.Default with { AirBombs = 1 });

        run.Drop(Element.Air);
        run.Wait(5f);

        Assert.Single(outOfBombs);
    }

    [Fact]
    public void The_exit_opens_when_the_last_enemy_is_gone()
    {
        var rules = Arenas.Rules with { Objective = Objective.DefeatEnemies };
        var (run, opened) = Arenas.Start<ExitOpened>(Arenas.Map("w#@", "##"), rules);
        Assert.False(run.IsExitOpen);

        // The wanderer is locked in behind a wall: only lightning gets there.
        run.Drop(Element.Electric);
        run.Walk(Direction.Down);
        run.Drop(Element.Air);
        run.Walk(Direction.Down, 5);
        run.Wait(3f);

        Assert.Single(opened);
        Assert.True(run.IsExitOpen);
    }

    [Fact]
    public void Leaving_gives_a_star_for_each_goal()
    {
        var par = new RunResult(true, 30f, 2, 1, 30f, 2);

        Assert.Equal(3, par.Stars);
        Assert.Equal(1, (par with { Seconds = 31f, Bombs = 3 }).Stars);
        Assert.Equal(0, (par with { Cleared = false }).Stars);
    }

    [Fact]
    public void Same_seed_and_same_commands_give_the_same_run()
    {
        string Play()
        {
            var (run, _) = Arenas.Start<BombExploded>(Arenas.Map("@", "...w..h", ".......e"));
            run.Drop(Element.Fire);
            run.Walk(Direction.Right, 3);
            run.Wait(4f);
            return string.Join(";", run.Enemies.Select(enemy => enemy.Position)) + run.LivesLeft;
        }

        Assert.Equal(Play(), Play());
    }

    [Fact]
    public void The_debug_keys_end_the_run_through_the_normal_event()
    {
        var (run, ended) = Arenas.Start<RunEnded>(Arenas.Map("@"));

        run.ForceEnd(cleared: true);
        run.ForceEnd(cleared: false);

        Assert.True(Assert.Single(ended).Result.Cleared);
    }
}

public class EnemyTests
{
    [Theory]
    [InlineData(EnemyKind.Wanderer, BlastKind.Fire, HitEffect.Defeated)]
    [InlineData(EnemyKind.Wanderer, BlastKind.Ice, HitEffect.Frozen)]
    [InlineData(EnemyKind.Wanderer, BlastKind.Electric, HitEffect.Stunned)]
    [InlineData(EnemyKind.Wanderer, BlastKind.Air, HitEffect.None)]
    [InlineData(EnemyKind.Wanderer, BlastKind.Thunderstorm, HitEffect.Defeated)]
    [InlineData(EnemyKind.Ember, BlastKind.Fire, HitEffect.None)]
    [InlineData(EnemyKind.Ember, BlastKind.Firestorm, HitEffect.None)]
    [InlineData(EnemyKind.Ember, BlastKind.Ice, HitEffect.Defeated)]
    [InlineData(EnemyKind.Ember, BlastKind.Plasma, HitEffect.Defeated)]
    [InlineData(EnemyKind.Armored, BlastKind.Fire, HitEffect.None)]
    [InlineData(EnemyKind.Armored, BlastKind.Thunderstorm, HitEffect.Stunned)]
    [InlineData(EnemyKind.Armored, BlastKind.Plasma, HitEffect.Defeated)]
    public void Each_enemy_has_its_weaknesses(EnemyKind kind, BlastKind blast, HitEffect effect)
    {
        var enemy = new Enemy(new EnemySpawn(kind, new Cell(1, 1)));

        Assert.Equal(effect, enemy.EffectOf(blast, inWater: false));
    }

    [Fact]
    public void Water_makes_electricity_deadly_and_ice_opens_the_armor()
    {
        var wanderer = new Enemy(new EnemySpawn(EnemyKind.Wanderer, new Cell(1, 1)));
        var armored = new Enemy(new EnemySpawn(EnemyKind.Armored, new Cell(1, 1)));

        Assert.Equal(HitEffect.Defeated, wanderer.EffectOf(BlastKind.Electric, inWater: true));
        Assert.Equal(HitEffect.Stunned, armored.EffectOf(BlastKind.Electric, inWater: true));

        armored.Freeze(1f);
        Assert.Equal(HitEffect.Defeated, armored.EffectOf(BlastKind.Fire, inWater: false));
    }

    [Fact]
    public void Wind_throws_an_enemy_into_the_water()
    {
        // The walls leave the wanderer a single cell, right between the bomb and the lake.
        var (run, defeated) = Arenas.Start<EnemyDefeated>(Arenas.Map("@w~", ".##"), Arenas.Rules with { FuseSeconds = 0.1f, EnemySpeedFactor = 0f, ShieldSeconds = 0f });

        run.Drop(Element.Air);
        run.Wait(1f);

        Assert.Equal(HarmCause.Drowned, Assert.Single(defeated).Cause);
    }

    [Fact]
    public void A_frozen_enemy_shatters_against_the_wall()
    {
        var (run, defeated) = Arenas.Start<EnemyDefeated>(Arenas.Map("@.a...#"), Arenas.Rules with { EnemySpeedFactor = 0f });

        run.Drop(Element.Ice);
        run.Walk(Direction.Down);
        run.Drop(Element.Air);
        run.Walk(Direction.Down, 6);
        run.Wait(1.5f);
        Assert.Empty(defeated);

        run.Walk(Direction.Up, 7);
        run.Drop(Element.Air);
        run.Wait(3f);

        Assert.Equal(HarmCause.Shattered, Assert.Single(defeated).Cause);
    }

    [Fact]
    public void Nobody_sees_the_player_inside_the_steam()
    {
        var (run, _) = Arenas.Start<BombExploded>(Arenas.Map("@"));
        IEnemyView view = run;
        Assert.Equal(run.Player.Cell, view.PlayerCell);

        run.Drop(Element.Fire);
        run.Walk(Direction.Right);
        run.Drop(Element.Ice);
        run.Walk(Direction.Down, 2);
        run.Walk(Direction.Right);
        run.Wait(1.8f);

        Assert.Equal(3, run.LivesLeft);
        Assert.True(run.SteamAt(run.Player.Cell) > 0f);
        Assert.Null(view.PlayerCell);
    }
}
