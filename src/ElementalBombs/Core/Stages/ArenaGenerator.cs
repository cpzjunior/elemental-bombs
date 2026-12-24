using System;
using System.Collections.Generic;
using System.Linq;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Enemies;

namespace ElementalBombs.Core.Stages;

/// <summary>What a generated arena should look like.</summary>
/// <param name="CrateChance">Chance of a crate on each free cell (0 to 1).</param>
/// <param name="SpecialChance">Chance of water, oil, metal or ice on each free cell (0 to 1).</param>
/// <param name="Enemies">How many enemies.</param>
/// <param name="Kinds">Kinds to draw from.</param>
public sealed record ArenaRecipe(double CrateChance, double SpecialChance, int Enemies, IReadOnlyList<EnemyKind> Kinds);

/// <summary>
/// Draws arenas for quick play from a seed: the same seed always gives the same arena. Pillars on
/// every second cell keep the classic corridors; the rest is chance, checked before it is used.
/// </summary>
public static class ArenaGenerator
{
    /// <summary>Enemies start at least this many steps from the player.</summary>
    public const int EnemyDistance = 7;

    private const string Specials = "~,=oiM";

    /// <summary>Draws an arena that can be finished.</summary>
    /// <param name="recipe">What it should look like.</param>
    /// <param name="seed">Which one.</param>
    public static ArenaMap Create(ArenaRecipe recipe, int seed)
    {
        var random = new Random(seed);
        while (true)
        {
            // Water and metal may close the way by chance. Drawing again is simpler than
            // repairing, and a few tries are always enough.
            var map = ArenaMap.Parse(Draw(recipe, random));
            if (CanBeFinished(map))
            {
                return map;
            }
        }
    }

    /// <summary>
    /// True if fire alone opens a way from the start to the exit and to every enemy. Bombs are
    /// unlimited in quick play, so crates and ice blocks do not count as closed.
    /// </summary>
    /// <param name="map">The arena.</param>
    public static bool CanBeFinished(ArenaMap map)
    {
        var steps = ArenaPaths.Distances(map.Start, cell => map.IsWalkable(cell) || map.BlockAt(cell) is Block.Crate or Block.IceBlock);
        return steps[map.Exit.X, map.Exit.Y] != ArenaPaths.Unreachable
            && map.Enemies.All(enemy => steps[enemy.Cell.X, enemy.Cell.Y] != ArenaPaths.Unreachable);
    }

    private static string[] Draw(ArenaRecipe recipe, Random random)
    {
        var start = new Cell(1, 1);
        var exit = new Cell(ArenaMap.Width - 2, ArenaMap.Height - 2);
        var symbols = new char[ArenaMap.Width, ArenaMap.Height];
        var free = new List<Cell>();
        foreach (var cell in ArenaMap.Cells)
        {
            var isEdge = cell.X is 0 or ArenaMap.Width - 1 || cell.Y is 0 or ArenaMap.Height - 1;
            if (isEdge || (cell.X % 2 == 0 && cell.Y % 2 == 0))
            {
                symbols[cell.X, cell.Y] = '#';
                continue;
            }

            symbols[cell.X, cell.Y] = '.';

            // The corner of the player stays clear: the first bomb needs a place to hide from it.
            if (cell.StepsTo(start) <= 3 || cell.StepsTo(exit) <= 1)
            {
                continue;
            }

            var roll = random.NextDouble();
            if (roll < recipe.CrateChance)
            {
                symbols[cell.X, cell.Y] = 'c';
            }
            else if (roll < recipe.CrateChance + recipe.SpecialChance)
            {
                symbols[cell.X, cell.Y] = Specials[random.Next(Specials.Length)];
            }
            else if (cell.StepsTo(start) >= EnemyDistance)
            {
                free.Add(cell);
            }
        }

        symbols[start.X, start.Y] = '@';
        symbols[exit.X, exit.Y] = 'E';
        for (var i = 0; i < recipe.Enemies && free.Count > 0; i++)
        {
            var index = random.Next(free.Count);
            var cell = free[index];
            free.RemoveAt(index);
            symbols[cell.X, cell.Y] = SymbolOf(recipe.Kinds[random.Next(recipe.Kinds.Count)]);
        }

        return Enumerable.Range(0, ArenaMap.Height)
            .Select(y => new string(Enumerable.Range(0, ArenaMap.Width).Select(x => symbols[x, y]).ToArray()))
            .ToArray();
    }

    private static char SymbolOf(EnemyKind kind) => kind switch
    {
        EnemyKind.Hunter => 'h',
        EnemyKind.Ember => 'e',
        EnemyKind.Armored => 'a',
        _ => 'w',
    };
}
