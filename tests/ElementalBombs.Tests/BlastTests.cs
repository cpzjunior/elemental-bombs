using System;
using System.Linq;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Blasts;
using Xunit;

namespace ElementalBombs.Tests;

public class BlastTests
{
    private static Cell[] Plan(ArenaMap map, Cell origin, BlastKind kind, params Cell[] targets) =>
        BlastPlanner.Plan(map, origin, kind, stageRange: 2, targets).ToArray();

    [Fact]
    public void Order_never_changes_a_combination()
    {
        foreach (var first in Enum.GetValues<Element>())
        {
            foreach (var second in Enum.GetValues<Element>())
            {
                Assert.Equal(BlastCatalog.Combine(first, BlastCatalog.Pure(second)), BlastCatalog.Combine(second, BlastCatalog.Pure(first)));
            }
        }
    }

    [Fact]
    public void Every_pair_of_elements_has_its_own_combination()
    {
        var elements = Enum.GetValues<Element>();
        var results = elements.SelectMany(first => elements.Where(second => second > first).Select(second => BlastCatalog.Combine(first, BlastCatalog.Pure(second))));

        Assert.Equal(BlastCatalog.Combinations.OrderBy(kind => kind), results.OrderBy(kind => kind));
    }

    [Fact]
    public void A_combination_does_not_mix_with_a_third_element()
    {
        Assert.Equal(BlastKind.Air, BlastCatalog.Combine(Element.Air, BlastKind.Plasma));
    }

    [Fact]
    public void The_first_block_stops_a_cross()
    {
        var map = Arenas.Map("...cc..");

        var cells = Plan(map, new Cell(2, 1), BlastKind.Fire);

        Assert.Contains(new Cell(4, 1), cells);
        Assert.DoesNotContain(new Cell(5, 1), cells);
        Assert.Contains(new Cell(2, 3), cells);
        Assert.DoesNotContain(new Cell(2, 4), cells);
    }

    [Fact]
    public void Plasma_goes_through_metal_but_not_through_walls()
    {
        var map = Arenas.Map("..Mc#..");

        var cells = Plan(map, new Cell(1, 1), BlastKind.Plasma);

        Assert.Contains(new Cell(4, 1), cells);
        Assert.DoesNotContain(new Cell(6, 1), cells);
    }

    [Fact]
    public void Electricity_runs_through_everything_that_conducts()
    {
        // The bomb touches the first plate; the generator is far beyond its range.
        var map = Arenas.Map("..==~~,MG...");

        Assert.Contains(new Cell(9, 1), Plan(map, new Cell(2, 1), BlastKind.Electric));
        Assert.DoesNotContain(new Cell(9, 1), Plan(map, new Cell(2, 1), BlastKind.Fire));
    }

    [Fact]
    public void Frost_breaks_the_circuit()
    {
        var map = Arenas.Map("..==,=G");
        map.SetFloor(new Cell(5, 1), Floor.Frost);

        Assert.DoesNotContain(new Cell(7, 1), Plan(map, new Cell(2, 1), BlastKind.Electric));
    }

    [Fact]
    public void A_blizzard_ignores_walls()
    {
        var map = Arenas.Map("..##", ".###", ".#F#");

        Assert.Contains(new Cell(3, 3), Plan(map, new Cell(1, 1), BlastKind.Blizzard));
    }

    [Fact]
    public void A_firestorm_turns_corners()
    {
        var map = Arenas.Map(".#.", "...");

        Assert.Contains(new Cell(2, 2), Plan(map, new Cell(1, 1), BlastKind.Firestorm));
        Assert.DoesNotContain(new Cell(2, 2), Plan(map, new Cell(1, 1), BlastKind.Fire));
    }

    [Fact]
    public void Lightning_finds_enemies_and_generators_behind_walls()
    {
        var map = Arenas.Map("..#G#", "..###");

        var cells = Plan(map, new Cell(1, 1), BlastKind.Thunderstorm, new Cell(6, 5), new Cell(9, 1));

        Assert.Contains(new Cell(4, 1), cells);
        Assert.Contains(new Cell(6, 5), cells);
        Assert.DoesNotContain(new Cell(9, 1), cells);
    }

    [Fact]
    public void Fire_spreads_through_oil_and_the_crates_between()
    {
        var map = Arenas.Map("cocoo.o", "#######");

        var burned = BlastPlanner.FireSpread(map, new[] { new Cell(1, 1) });

        Assert.Equal(5, burned.Count);
        Assert.DoesNotContain(new Cell(7, 1), burned);
    }

    [Fact]
    public void Crates_side_by_side_do_not_burn_each_other()
    {
        var map = Arenas.Map("cccc");

        Assert.Single(BlastPlanner.FireSpread(map, new[] { new Cell(1, 1) }));
    }
}
