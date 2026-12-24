Contribute only changes that improve Elemental Bombs' gameplay, correctness, clarity, accessibility or value as a didactic codebase.

When editing:

* Keep `Core/` free of MonoGame references; communicate between systems through `EventBus` events.
* Document every public member with `/// <summary>` (CS1591 is an error), write every `using` explicitly, keep the build free of warnings. Comments in English explain why.
* Run `dotnet build` and `dotnet test`; add or update tests in `tests/` for changes in `Core/`.
* Keep explosions as data in `Core/Blasts/BlastCatalog.cs`, reach in `BlastPlanner.cs`, effects in `Core/StageRun.Reactions.cs`, enemies in `Core/Enemies/EnemyCatalog.cs`, stages in `Core/Stages/StageCatalog.cs`.
* A new or changed stage needs two working scripts in `tests/ElementalBombs.Tests/StageSolutions.cs`.
* Add every UI text to `scripts/generate-texts.cs` in all five languages, then run `dotnet run scripts/generate-texts.cs`; never edit `Content/Lang/*.json` by hand. Latin-1 only.
* Keep documentation in sync across `.md`, `.pt-BR.md` and `.ai.md`; do not mention or compare with other games built with the same skill.
* Back balance changes with `BalanceSimulator` and update the table in `docs/04-stages-and-balance`.
* Add no images, sounds, music or fonts without redistribution rights, nor characters from other games.
* Keep `<Version>` in the csproj and `GameInfo.Version` equal.

Discuss significant changes in an issue first. Contributions are distributed under the MIT License.
