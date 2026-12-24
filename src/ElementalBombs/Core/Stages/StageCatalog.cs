using System.Collections.Generic;
using System.Linq;
using ElementalBombs.Core.Arena;

namespace ElementalBombs.Core.Stages;

/// <summary>The stages of the campaign, in order.</summary>
public enum StageId
{
    /// <summary>Fire burns crates.</summary>
    FirstSpark,

    /// <summary>The first enemies.</summary>
    Infestation,

    /// <summary>Ice makes bridges and puts out flames.</summary>
    ThinIce,

    /// <summary>Electricity runs through water and metal.</summary>
    LiveWire,

    /// <summary>Wind pushes crates and enemies.</summary>
    Headwind,

    /// <summary>Oil carries fire.</summary>
    LongFuse,

    /// <summary>Fire and electricity: plasma.</summary>
    Meltdown,

    /// <summary>Fire and ice: steam. The first armored enemies.</summary>
    Fogbound,

    /// <summary>Ice and air: frost gust. Embers.</summary>
    ColdSnap,

    /// <summary>Ice and electricity: blizzard.</summary>
    Whiteout,

    /// <summary>Electricity and air: thunderstorm.</summary>
    StormCell,

    /// <summary>Everything at once.</summary>
    Laboratory,
}

/// <summary>A stage: its arena, its rules and what opens it.</summary>
/// <param name="Id">Which stage.</param>
/// <param name="Rows">Arena as text (see <see cref="ArenaMap"/> for the legend).</param>
/// <param name="Rules">Rules of the stage.</param>
/// <param name="StarsToUnlock">Total stars needed to play it.</param>
public sealed record StageDefinition(StageId Id, string[] Rows, RunRules Rules, int StarsToUnlock)
{
    /// <summary>Parses the arena (each call builds a fresh one).</summary>
    public ArenaMap CreateMap() => ArenaMap.Parse(Rows);
}

/// <summary>
/// Every stage as data. Each one teaches a single idea, and each one can be finished in more than
/// one way: the tests replay two recorded solutions of every stage.
/// </summary>
public static class StageCatalog
{
    /// <summary>Stars a single stage can give.</summary>
    public const int StarsPerStage = 3;

    private const int Unlimited = RunRules.Unlimited;

    private static readonly StageDefinition[] Stages =
    {
        new(
            StageId.FirstSpark,
            new[]
            {
                "#################",
                "#@...#.....#....#",
                "#....c.....#....#",
                "#....#.....c....#",
                "#....#.....#....#",
                "###c####.###....#",
                "#....#.....#....#",
                "#....c.....c....#",
                "#....#.....#...E#",
                "#....#.....#....#",
                "#################",
            },
            RunRules.Default with { FireBombs = Unlimited, Lives = 5, ParSeconds = 30f, ParBombs = 2 },
            StarsToUnlock: 0),
        new(
            StageId.Infestation,
            new[]
            {
                "#################",
                "#@..c...c..w....#",
                "#.#.#.#.#.#.#.#.#",
                "#...c...........#",
                "#.#.#.#.#c#.#.#.#",
                "#....c....c....w#",
                "#.#c#.#.#.#.#.#.#",
                "#....c.....c....#",
                "#.#.#.#.#.#.#.#.#",
                "#...c...c......E#",
                "#################",
            },
            RunRules.Default with { FireBombs = Unlimited, Objective = Objective.DefeatEnemies, Lives = 4, ParSeconds = 50f, ParBombs = 7 },
            StarsToUnlock: 1),
        new(
            StageId.ThinIce,
            new[]
            {
                "#################",
                "#@....~~...#....#",
                "#.....~~...F....#",
                "#.....~~...#....#",
                "#.....~~...#....#",
                "##.##########.###",
                "#......#....~...#",
                "#......i....~...#",
                "#......#....~..E#",
                "#......#....~...#",
                "#################",
            },
            RunRules.Default with { FireBombs = 1, IceBombs = 3, ParSeconds = 35f, ParBombs = 2 },
            StarsToUnlock: 2),
        new(
            StageId.LiveWire,
            new[]
            {
                "#################",
                "#@...~~~~~~G#...#",
                "#....~~~~~~##...#",
                "#....########...#",
                "#....#......#...#",
                "#....#..=...D..E#",
                "#....#..=...#...#",
                "#.......=...#...#",
                "#....###G####...#",
                "#..........w#...#",
                "#################",
            },
            RunRules.Default with { ElectricBombs = 4, ParSeconds = 40f, ParBombs = 2 },
            StarsToUnlock: 3),
        new(
            StageId.Headwind,
            new[]
            {
                "#################",
                "#@....c.~..w....#",
                "#.......~.......#",
                "#...#...~...#...#",
                "#.......~.......#",
                "#.....c.~.......#",
                "#.......~####...#",
                "#...#...#####...#",
                "#...c...#####..E#",
                "#.......#####...#",
                "#################",
            },
            RunRules.Default with { AirBombs = 5, ParSeconds = 25f, ParBombs = 1 },
            StarsToUnlock: 4),
        new(
            StageId.LongFuse,
            new[]
            {
                "#################",
                "#@....#oocoo#...#",
                "#.....#o###c#...#",
                "#.....co###o....#",
                "#.....#######...#",
                "#.....#######...#",
                "#.....#######...#",
                "#.....coocooc...#",
                "#.....#######..E#",
                "#.....#######.w.#",
                "#################",
            },
            RunRules.Default with { FireBombs = 3, ParSeconds = 25f, ParBombs = 1 },
            StarsToUnlock: 5),
        new(
            StageId.Meltdown,
            new[]
            {
                "#################",
                "#@......#.......#",
                "#.......#.......#",
                "#.......M...w...#",
                "#.......#.......#",
                "#...#...####M####",
                "#.......#.......#",
                "#.......M.......#",
                "#.......#......E#",
                "#.......#.......#",
                "#################",
            },
            RunRules.Default with { FireBombs = 3, ElectricBombs = 3, ParSeconds = 30f, ParBombs = 2 },
            StarsToUnlock: 6),
        new(
            StageId.Fogbound,
            new[]
            {
                "#################",
                "#@....#...#.....#",
                "#.###.#.#.#.###.#",
                "#...#...#...#...#",
                "###.#.#####.#.###",
                "#.....a...a.....#",
                "###.#.#####.#.###",
                "#...#...#...#...#",
                "#.###.#.#.#.###.#",
                "#.....#...#....E#",
                "#################",
            },
            RunRules.Default with { FireBombs = 6, IceBombs = 6, ParSeconds = 40f, ParBombs = 2 },
            StarsToUnlock: 8),
        new(
            StageId.ColdSnap,
            new[]
            {
                "#################",
                "#@...........e..#",
                "#.##.##.#.##.##.#",
                "#...............#",
                "#.#.~~~.#.~~~.#.#",
                "#.....e.....w...#",
                "#.#.~~~.#.~~~.#.#",
                "#...............#",
                "#.##.##.#.##.##.#",
                "#...h.....e....E#",
                "#################",
            },
            RunRules.Default with { IceBombs = Unlimited, AirBombs = Unlimited, Objective = Objective.DefeatEnemies, Lives = 4, ParSeconds = 80f, ParBombs = 14 },
            StarsToUnlock: 9),
        new(
            StageId.Whiteout,
            new[]
            {
                "#################",
                "#@...##...##....#",
                "#....##.w.##....#",
                "#....##...##....#",
                "#....##...##.w..#",
                "#....FF...FF....#",
                "#....##...##....#",
                "#....##...##....#",
                "#....##...##....#",
                "#....##...##...E#",
                "#################",
            },
            RunRules.Default with { IceBombs = 3, ElectricBombs = 2, ParSeconds = 35f, ParBombs = 4 },
            StarsToUnlock: 11),
        new(
            StageId.StormCell,
            new[]
            {
                "#################",
                "#@......#.......#",
                "#.#####...#####.#",
                "#.#G#.......#G#.#",
                "#.###.#...#.###.#",
                "#.........h.....#",
                "#.###.#...#.###.#",
                "#.#G#.......#G#.#",
                "#.#####.D.#####.#",
                "#......#E#..h...#",
                "#################",
            },
            RunRules.Default with { ElectricBombs = 4, AirBombs = 4, ParSeconds = 35f, ParBombs = 2 },
            StarsToUnlock: 13),
        new(
            StageId.Laboratory,
            new[]
            {
                "#################",
                "#@..c...#...c..G#",
                "#.#.#.#.#.#.#.#.#",
                "#...c.,,,,..c...#",
                "#c#.#.#,#.#.#.#c#",
                "#..oooo.a.....e.#",
                "#.#.#.#,#.#.#.#.#",
                "#...c.,,,,..h...#",
                "#.#c#.#.#.#.#c#D#",
                "#.w.....c.....#E#",
                "#################",
            },
            RunRules.Default with { FireBombs = 10, IceBombs = 10, ElectricBombs = 10, AirBombs = 10, MaxActiveBombs = 4, Objective = Objective.DefeatEnemies, Lives = 4, ParSeconds = 90f, ParBombs = 12 },
            StarsToUnlock: 15),
    };

    /// <summary>Every stage, in campaign order.</summary>
    public static IReadOnlyList<StageDefinition> All => Stages;

    /// <summary>Every star of the campaign.</summary>
    public static int MaxStars => Stages.Length * StarsPerStage;

    /// <summary>A stage by its id.</summary>
    /// <param name="id">Which stage.</param>
    public static StageDefinition Get(StageId id) => Stages.First(stage => stage.Id == id);

    /// <summary>Position of a stage in the campaign (0 for the first).</summary>
    /// <param name="id">Which stage.</param>
    public static int IndexOf(StageId id) => System.Array.FindIndex(Stages, stage => stage.Id == id);

    /// <summary>The stage after another one, or null after the last.</summary>
    /// <param name="id">Which stage.</param>
    public static StageId? Next(StageId id)
    {
        var next = IndexOf(id) + 1;
        return next < Stages.Length ? Stages[next].Id : null;
    }
}
