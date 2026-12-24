using System;
using System.Linq;
using System.Threading.Tasks;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Controllers;
using ElementalBombs.Core.Events;

namespace ElementalBombs.Core.Simulation;

/// <summary>Summary of many simulated runs.</summary>
/// <param name="Bot">Bot profile name.</param>
/// <param name="Runs">Runs simulated.</param>
/// <param name="ClearRate">Fraction that reached the exit (0 to 1).</param>
/// <param name="AverageSeconds">Average length of the successful runs.</param>
/// <param name="AverageBombs">Average bombs of the successful runs.</param>
/// <param name="TimedOut">Runs stopped at the time limit.</param>
public sealed record BalanceReport(string Bot, int Runs, double ClearRate, double AverageSeconds, double AverageBombs, int TimedOut);

/// <summary>
/// Plays with bots, without graphics, as fast as the CPU allows. It answers two questions: can
/// the stage be finished, and how often does a weak, a medium and a strong player do it?
/// </summary>
public static class BalanceSimulator
{
    /// <summary>Simulated runs stop after this many seconds of play (counted as failures).</summary>
    public const float TimeLimitSeconds = 240f;

    private const float StepSeconds = 1f / 60f;

    /// <summary>Plays one run to the end.</summary>
    /// <param name="map">A fresh arena.</param>
    /// <param name="rules">Numbers of the stage.</param>
    /// <param name="bot">How well the bot plays.</param>
    /// <param name="seed">Seed of the run and of the bot.</param>
    /// <param name="script">What the bot does (see <see cref="PlayerBot"/>).</param>
    /// <returns>The result, or null if the time limit was reached.</returns>
    public static RunResult? PlayOnce(ArenaMap map, RunRules rules, BotProfile bot, int seed, string script = PlayerBot.Improvise)
    {
        var run = new StageRun(map, rules, new EventBus(), seed);
        var controller = new PlayerBot(bot, new Random(seed ^ 0x2F6B), script);
        while (!run.IsOver && run.ElapsedSeconds < TimeLimitSeconds)
        {
            run.Update(StepSeconds, controller.GetCommand(run, StepSeconds));
        }

        return run.Result;
    }

    /// <summary>Plays many runs with consecutive seeds and summarizes them.</summary>
    /// <param name="createMap">Builds the arena of a seed.</param>
    /// <param name="rules">Numbers of the stage.</param>
    /// <param name="bot">How well the bot plays.</param>
    /// <param name="runs">How many runs.</param>
    /// <param name="script">What the bot does.</param>
    public static BalanceReport Measure(Func<int, ArenaMap> createMap, RunRules rules, BotProfile bot, int runs, string script = PlayerBot.Improvise)
    {
        // Each run has its own seed and shares nothing, so the order they finish in is irrelevant.
        var results = new RunResult?[runs];
        Parallel.For(0, runs, i => results[i] = PlayOnce(createMap(i + 1), rules, bot, i + 1, script));

        var cleared = results.OfType<RunResult>().Where(result => result.Cleared).ToList();
        return new BalanceReport(
            bot.Name,
            runs,
            cleared.Count / (double)runs,
            cleared.Count == 0 ? 0 : cleared.Average(result => result.Seconds),
            cleared.Count == 0 ? 0 : cleared.Average(result => result.Bombs),
            results.Count(result => result is null));
    }
}
