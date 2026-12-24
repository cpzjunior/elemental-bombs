namespace ElementalBombs.Core.Controllers;

/// <summary>Whoever plays: a person with a device, or a bot.</summary>
public interface IPlayerController
{
    /// <summary>What to do in this step.</summary>
    /// <param name="run">The run as it is now.</param>
    /// <param name="deltaSeconds">Duration of the step.</param>
    RunCommand GetCommand(StageRun run, float deltaSeconds);
}
