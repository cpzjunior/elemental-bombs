| 🇺🇸 [en](CONTRIBUTING.md) | 🇧🇷 [pt-BR](CONTRIBUTING.pt-BR.md) | 🤖 [ai](CONTRIBUTING.ai.md) |
|---|---|---|

# Contributing

Contributions to Elemental Bombs are welcome. This is a didactic game, so the code is meant to be
read as much as played: bug fixes, balance, new stages, translations and clearer code all count.

## Issues

For a bug, provide when possible: game version (on the main menu), operating system, stage or arena
number, steps to reproduce and what you expected. For an idea, explain how it changes the way the
game is played. Discuss significant changes in an issue first.

## Pull requests

Keep them focused and explain what changed and why. Before opening one:

* Run `dotnet build` and `dotnet test`. Warnings are errors.
* Play the change at least once: tests do not show whether something is fun.

## Code guidelines

* Keep `Core/` free of MonoGame.
* Communicate through events (`EventBus`) instead of direct calls between systems.
* Document every public member with `/// <summary>` and write every `using` explicitly.
* Write comments in English and explain why, not only what.
* Add or update tests for changes in `Core/`. A new stage needs two solutions in
  `StageSolutions.cs`.
* Back balance changes with the
  [simulation](docs/04-stages-and-balance/README.md#balance-by-simulation).

## Translations

Game texts live in `scripts/generate-texts.cs`, five languages side by side. Add the line there and
run `dotnet run scripts/generate-texts.cs`; never edit the JSON files by hand. Use Latin-1
characters only and keep texts short. Documentation changes should reach every format; if you cannot
translate, change the English version and say so.

## Assets

Art is primitive shapes and audio is synthesized. Do not add images, sounds, music or fonts you have
no right to share, nor characters from other games.

## License

By contributing, you agree that your contributions may be distributed under the
[MIT License](LICENSE).
