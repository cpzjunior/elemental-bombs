using System;
using System.Linq;
using ElementalBombs.Core;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Blasts;
using ElementalBombs.Core.Controllers;
using ElementalBombs.Core.Enemies;
using ElementalBombs.Core.Simulation;
using ElementalBombs.Core.Stages;
using ElementalBombs.Settings;
using Xunit;

namespace ElementalBombs.Tests;

public class StageTests
{
    public static TheoryData<StageId, int> Solutions()
    {
        var data = new TheoryData<StageId, int>();
        foreach (var stage in Enum.GetValues<StageId>())
        {
            data.Add(stage, 0);
            data.Add(stage, 1);
        }

        return data;
    }

    [Fact]
    public void Every_stage_is_in_the_catalog_and_parses()
    {
        Assert.Equal(Enum.GetValues<StageId>(), StageCatalog.All.Select(stage => stage.Id));
        Assert.All(StageCatalog.All, stage => stage.CreateMap());
    }

    [Theory]
    [MemberData(nameof(Solutions))]
    public void Every_stage_has_two_solutions_that_work(StageId id, int solution)
    {
        // Enemies move by chance, so a bot may lose a run: a few seeds show the way is there.
        var stage = StageCatalog.Get(id);
        var wins = Enumerable.Range(1, 24)
            .Where(seed => BalanceSimulator.PlayOnce(stage.CreateMap(), stage.Rules, BotProfile.Medium, seed, StageSolutions.All[id][solution])?.Cleared == true)
            .Take(2)
            .Count();

        Assert.True(wins >= 2, $"{id}, solution {solution + 1}: only {wins} of 24 runs got out.");
    }

    [Theory]
    [MemberData(nameof(Solutions))]
    public void Solutions_only_use_what_the_stage_gives(StageId id, int solution)
    {
        var rules = StageCatalog.Get(id).Rules;
        foreach (var element in Enum.GetValues<Element>())
        {
            var used = StageSolutions.All[id][solution].Split(';').Count(order => order.TrimEnd().EndsWith(" " + element, StringComparison.OrdinalIgnoreCase));

            Assert.True(rules.BombsOf(element) == RunRules.Unlimited || used <= rules.BombsOf(element));
        }
    }

    [Fact]
    public void The_first_stage_is_really_easy()
    {
        var stage = StageCatalog.Get(StageId.FirstSpark);

        var report = BalanceSimulator.Measure(_ => stage.CreateMap(), stage.Rules, BotProfile.Weak, 50);

        Assert.True(report.ClearRate >= 0.95, $"The weak bot cleared {report.ClearRate:P0}.");
    }

    [Fact]
    public void Stars_of_earlier_stages_are_always_enough_to_go_on()
    {
        for (var i = 0; i < StageCatalog.All.Count; i++)
        {
            Assert.InRange(StageCatalog.All[i].StarsToUnlock, 0, i * 2);
        }
    }

    [Fact]
    public void Every_combination_is_possible_in_some_stage()
    {
        foreach (var kind in BlastCatalog.Combinations)
        {
            var (first, second) = BlastCatalog.PartsOf(kind);

            Assert.Contains(StageCatalog.All, stage => stage.Rules.BombsOf(first) != 0 && stage.Rules.BombsOf(second) != 0);
        }
    }
}

public class ArenaGeneratorTests
{
    private static string Describe(ArenaMap map) =>
        string.Concat(ArenaMap.Cells.Select(cell => $"{(int)map.BlockAt(cell)}{(int)map.FloorAt(cell)}")) + string.Join(",", map.Enemies);

    [Fact]
    public void The_same_number_draws_the_same_arena()
    {
        var recipe = new QuickPlaySettings { Enemies = EnemyLevel.Hard }.ToRecipe();

        Assert.Equal(Describe(ArenaGenerator.Create(recipe, 42)), Describe(ArenaGenerator.Create(recipe, 42)));
        Assert.NotEqual(Describe(ArenaGenerator.Create(recipe, 42)), Describe(ArenaGenerator.Create(recipe, 43)));
    }

    [Theory]
    [InlineData(EnemyLevel.Easy, CrateLevel.Few)]
    [InlineData(EnemyLevel.Normal, CrateLevel.Normal)]
    [InlineData(EnemyLevel.Hard, CrateLevel.Many)]
    public void Every_arena_can_be_finished_and_starts_fair(EnemyLevel enemies, CrateLevel crates)
    {
        var recipe = new QuickPlaySettings { Enemies = enemies, Crates = crates }.ToRecipe();
        for (var seed = 1; seed <= QuickPlaySettings.MaxArena; seed++)
        {
            var map = ArenaGenerator.Create(recipe, seed);

            Assert.True(ArenaGenerator.CanBeFinished(map));
            Assert.Equal(recipe.Enemies, map.Enemies.Count);
            Assert.All(map.Enemies, enemy => Assert.True(enemy.Cell.StepsTo(map.Start) >= ArenaGenerator.EnemyDistance));
        }
    }

    [Fact]
    public void Easy_arenas_are_easier_than_hard_ones()
    {
        double ClearRate(EnemyLevel level)
        {
            var settings = new QuickPlaySettings { Enemies = level };
            return BalanceSimulator.Measure(seed => ArenaGenerator.Create(settings.ToRecipe(), seed), settings.ToRules(), BotProfile.Medium, 40).ClearRate;
        }

        var easy = ClearRate(EnemyLevel.Easy);
        var hard = ClearRate(EnemyLevel.Hard);

        Assert.True(easy >= 0.75 && easy > hard, $"Easy {easy:P0}, hard {hard:P0}.");
    }
}

public class CampaignProgressTests
{
    private static RunResult Run(int stars) => new(stars > 0, stars > 1 ? 20f : 90f, stars > 2 ? 2 : 9, 1, 30f, 2);

    [Fact]
    public void Only_the_first_stage_is_open_at_the_start()
    {
        var campaign = new CampaignProgress();

        Assert.True(campaign.IsUnlocked(StageId.FirstSpark));
        Assert.All(StageCatalog.All.Skip(1), stage => Assert.False(campaign.IsUnlocked(stage.Id)));
    }

    [Fact]
    public void Stars_count_once_and_open_stages()
    {
        var campaign = new CampaignProgress();

        var first = campaign.Record(StageId.FirstSpark, Run(1));
        var again = campaign.Record(StageId.FirstSpark, Run(1));
        var better = campaign.Record(StageId.FirstSpark, Run(3));

        Assert.Equal(new[] { StageId.Infestation }, first.Unlocked);
        Assert.Equal(0, again.NewStars);
        Assert.Equal(2, better.NewStars);
        Assert.True(better.NewRecord);
        Assert.Equal(new[] { StageId.ThinIce, StageId.LiveWire }, better.Unlocked);
    }

    [Fact]
    public void A_lost_run_is_an_attempt_without_records()
    {
        var campaign = new CampaignProgress();

        campaign.Record(StageId.FirstSpark, Run(0));

        var record = campaign.RecordOf(StageId.FirstSpark);
        Assert.Equal(1, record.Attempts);
        Assert.Equal(0, record.Clears);
        Assert.Equal(-1, record.FewestBombs);
    }

    [Fact]
    public void A_combination_is_discovered_once()
    {
        var campaign = new CampaignProgress();

        Assert.True(campaign.Discover(BlastKind.Steam));
        Assert.False(campaign.Discover(BlastKind.Steam));
        Assert.False(campaign.Discover(BlastKind.Fire));
    }

    [Fact]
    public void Sanitize_repairs_hand_edited_values()
    {
        var campaign = new CampaignProgress();
        campaign.Records[StageId.ThinIce] = new StageRecord { Stars = 9, BestSeconds = float.NaN, FewestBombs = -7, Clears = 3, Attempts = 1 };
        campaign.Records[(StageId)99] = new StageRecord { Stars = 3 };
        campaign.Discovered.AddRange(new[] { BlastKind.Plasma, BlastKind.Plasma, BlastKind.Fire, (BlastKind)42 });

        campaign.Sanitize();

        var record = campaign.RecordOf(StageId.ThinIce);
        Assert.Equal(StageCatalog.StarsPerStage, record.Stars);
        Assert.Equal(0f, record.BestSeconds);
        Assert.Equal(0, record.FewestBombs);
        Assert.Equal(3, record.Attempts);
        Assert.False(campaign.Records.ContainsKey((StageId)99));
        Assert.Equal(new[] { BlastKind.Plasma }, campaign.Discovered);
    }

    [Fact]
    public void Quick_play_choices_become_rules_and_recipes()
    {
        var quick = new QuickPlaySettings { Range = 4, Lives = 1, Enemies = EnemyLevel.Hard };

        Assert.Equal(4, quick.ToRules().BlastRange);
        Assert.Equal(1, quick.ToRules().Lives);
        Assert.Contains(EnemyKind.Armored, quick.ToRecipe().Kinds);
    }
}
