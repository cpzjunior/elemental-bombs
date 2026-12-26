# AI Index

Machine-oriented semantic index for retrieval agents.

## About the Project

Elemental Bombs is a single-player action and puzzle game in C# with MonoGame (DesktopGL, .NET 10): the player drops fire, ice, electric and air bombs in destructible arenas; a bomb reached by the explosion of another element mixes with it. Didactic game built with the skill create-didactic-monogame (https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame). Implements the concept https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/elemental-bombs-chain-reactions

## Project Facts

* Build and run: `dotnet run --project src/ElementalBombs`. Tests: `dotnet test`.
* Solution `ElementalBombs.sln`: game `src/ElementalBombs`, xUnit tests `tests/ElementalBombs.Tests`. `Directory.Build.props`: net10.0, nullable, implicit usings off, warnings as errors; public members need `/// <summary>` (CS1591).
* Layer rule: `Core/` is pure C# (System.Numerics) and never references MonoGame.
* Units: Core measures in cells; arena 17x11; cell (2,3) is centered at (2.5,3.5). `Rendering/ArenaLayout.cs`: 56 pixels per cell, arena at (164,94) of the 1280x720 virtual screen.
* Main types: `StageRun` (flow and player) with `StageRun.Reactions.cs` (chemistry), `RunRules` (numbers), `ArenaMap` (floor and block per cell, parsed from text), `GridWalker`, `ArenaPaths` (breadth-first search), `BlastCatalog` (explosions as data), `BlastPlanner` (cells reached, no side effects), `Enemy` and `EnemyCatalog`, `StageCatalog`, `ArenaGenerator`, `CampaignProgress`, `PlayerBot` with `BotSenses`, `BalanceSimulator`.
* Combinations: fire+ice steam, fire+electric plasma, ice+electric blizzard, fire+air firestorm, ice+air frost gust, electric+air thunderstorm. Order does not matter; combinations do not mix again.
* Texts: `scripts/generate-texts.cs` generates `Content/Lang/{en,pt-BR,es,it,de}.json`; Latin-1 only. Icon: `scripts/make-icon.cs`. Release: `scripts/publish.ps1` (PowerShell 7.4+).
* Platforms: desktop (`src/ElementalBombs`), browser (`src/ElementalBombs.Web`) and Android (`src/ElementalBombs.Android`) share the source files; differences are behind `Platform/IGamePlatform.cs`. The last two are not in the solution and need .NET workloads. With touch, menus draw a directional pad, a confirm and a back button (`Rendering/TouchLayout.cs`, `UI/Menu.cs`) and a tap only selects a row; a second tap activates it. `IGamePlatform.Quit` closes the game (Android asks first and ends its process, because MonoGame's `Exit` only sends it to the background).
* Debug builds: F9 wins, F10 loses. All builds: F2 PNG, F3 MP4 through ffmpeg.
* Saves: `settings.json` and `campaign.json` in the folder chosen by `SaveFolder.Find` (application data, else home, else temporary with an on-screen warning), sanitized on load.
* Media: screenshots in `docs/media/images/` (English, 1280x720), silent gameplay videos of stages 1 to 3 in `docs/media/videos/`.
* Code and comments in English; human docs in en and pt-BR, plus `README.ai.md`. License: MIT.

## Content Index

EB-01 slug: architecture topics: layering, pure-core, composition-root, event-bus, strategy, state-machine, records, coordinates, seeded-randomness thesis: rules live in a MonoGame-free Core that publishes events; scenes, art and audio only react.
source: docs/01-architecture/README.ai.md

EB-02 slug: elements-and-reactions topics: game-loop, grid-movement, floor-and-block, blast-shapes, combinations, chain-reactions, fire-spread, wind, enemies, weaknesses, steam thesis: explosions are data plus a pure planner; chains emerge because every reaction is local.
source: docs/02-elements-and-reactions/README.ai.md

EB-03 slug: how-to topics: add-stage, map-legend, add-enemy, add-text, add-language, add-option, add-scene, add-sound, change-music, change-icon, screenshot, video, publish thesis: common changes are recipes over a few known files.
source: docs/03-how-to/README.ai.md

EB-04 slug: stages-and-balance topics: level-design, stars, unlocks, recorded-solutions, arena-generator, bot-script, balance-simulation thesis: each stage teaches one idea and has two replayed solutions; difficulty was measured with 200 simulated runs.
source: docs/04-stages-and-balance/README.ai.md

EB-05 slug: audio topics: synthesis, oscillators, noise, envelopes, pentatonic, low-pass, looping thesis: every sound and the menu music are synthesized at startup.
source: docs/05-audio/README.ai.md
