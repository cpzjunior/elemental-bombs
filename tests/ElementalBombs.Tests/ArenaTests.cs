using System;
using System.Linq;
using ElementalBombs.Core.Arena;
using Xunit;

namespace ElementalBombs.Tests;

public class ArenaTests
{
    [Fact]
    public void The_legend_becomes_floors_blocks_and_enemies()
    {
        var map = Arenas.Map("c~,=oiMGDFwhea@");

        Assert.Equal(Block.Crate, map.BlockAt(new Cell(1, 1)));
        Assert.Equal(Floor.Water, map.FloorAt(new Cell(2, 1)));
        Assert.Equal(Block.Flame, map.BlockAt(new Cell(10, 1)));
        Assert.Equal(4, map.Enemies.Count);
        Assert.Equal(new Cell(15, 1), map.Start);
        Assert.Equal(new Cell(15, 9), map.Exit);
    }

    [Theory]
    [InlineData("?", "Unknown symbol")]
    [InlineData("@@", "exactly one start")]
    public void Broken_arenas_say_what_is_wrong(string row, string message)
    {
        var error = Assert.Throws<FormatException>(() => Arenas.Map(row));

        Assert.Contains(message, error.Message);
    }

    [Fact]
    public void Paths_go_around_walls()
    {
        var map = Arenas.Map(".#...", ".#.#.", "...#.");

        var steps = ArenaPaths.Distances(new Cell(1, 1), map.IsWalkable);

        Assert.Equal(6, steps[3, 1]);
        Assert.Equal(Direction.Down, ArenaPaths.FirstStep(new Cell(1, 1), new Cell(3, 1), map.IsWalkable));
        Assert.Equal(ArenaPaths.Unreachable, steps[2, 1]);
    }

    [Fact]
    public void A_short_tap_walks_exactly_one_cell()
    {
        var walker = new GridWalker(new Cell(2, 2));

        walker.Walk(0.1f, Direction.Right, null, _ => true);
        for (var i = 0; i < 20; i++)
        {
            walker.Walk(0.1f, null, null, _ => true);
        }

        Assert.Equal(new Cell(3, 2).Center, walker.Position);
        Assert.False(walker.IsMoving);
    }

    [Fact]
    public void The_second_wish_counts_when_the_first_is_blocked()
    {
        var walker = new GridWalker(new Cell(2, 2));

        walker.Walk(1f, Direction.Up, Direction.Right, cell => cell.Y >= 2);

        Assert.Equal(new Cell(3, 2), walker.Cell);
    }

    [Fact]
    public void Turning_around_does_not_wait_for_the_center()
    {
        var walker = new GridWalker(new Cell(2, 2));

        walker.Walk(0.4f, Direction.Right, null, _ => true);
        walker.Walk(0.4f, Direction.Left, null, _ => true);

        Assert.Equal(new Cell(2, 2).Center.X, walker.Position.X, 3);
    }

    [Fact]
    public void Every_cell_is_listed_once()
    {
        Assert.Equal(ArenaMap.Width * ArenaMap.Height, ArenaMap.Cells.Distinct().Count());
    }
}
