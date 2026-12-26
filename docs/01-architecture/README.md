| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 1. Architecture

The whole game follows one rule: **`Core/` does not know MonoGame**. Everything else exists to show
what happens in Core or to tell it what the player wants.

```text
Input ──RunCommand──▶ Core (StageRun) ──events──▶ Scenes, Audio
                         │
                         └──read-only state──▶ Rendering
```

If you come from business applications, Core is the domain layer, scenes are the controllers and
MonoGame is the web framework: useful, replaceable and kept outside.

## Folders

| Folder | Responsibility | May depend on |
|---|---|---|
| `Core/` | Arena, bombs, enemies, stages, progress, bot, simulation | Only .NET |
| `Scenes/` | One class per screen; connects everything | All |
| `Rendering/` | Primitives, art, layout, capture | Core, MonoGame |
| `Input/` | Devices turned into commands | Core, MonoGame |
| `Platform/` | What changes between desktop, browser and Android | MonoGame |
| `Audio/` | Synthesizer and playback | MonoGame |
| `UI/`, `Localization/`, `Settings/` | Menus, texts, saved preferences | Core, MonoGame |

What this buys: the tests never open a window, and thousands of runs can be simulated to check that
every stage has a way out ([chapter 4](../04-stages-and-balance/README.md#balance-by-simulation)).

## Patterns and where to find them

| Pattern | Where | Why |
|---|---|---|
| Composition root | `ElementalBombsGame.LoadContent` | Services are created once, in one readable place |
| State machine | `SceneManager` | One active screen; switches wait for the next update |
| Observer | `Core/Events/EventBus.cs` | The run says "a crate moved"; sound and particles react |
| Strategy | `IPlayerController` | The player's devices and the bot are interchangeable |
| Command | `RunCommand` | Controllers ask; `StageRun` decides |
| Data over code | `BlastCatalog`, `EnemyCatalog`, `StageCatalog` | A new variant is a new entry, not a new `if` |

### Events, in practice

```csharp
Listen<DoorsOpened>(_ =>
{
    Services.Audio.Play(SoundCue.Open);
    ShowBanner(Text.Get("run.doorsOpen"), Theme.Good);
});
```

`StageRun` published the event without knowing that sound exists. Scenes subscribe in `Enter` and
dispose in `Exit`; forgetting the second half would keep dead screens reacting forever.

### Rules as records

`RunRules` is an immutable record with every number of a run. A stage is
`RunRules.Default with { FireBombs = 3, ParBombs = 1, ... }`, and quick play builds its own from the
menu. Nobody can change the rules in the middle of a run by accident.

### A narrow view for the enemies

Enemies receive an `IEnemyView`, not the whole `StageRun`. It answers four questions, and one of
them, "where is the player?", may answer `null`. Steam hides the player in a single line of code, and
no enemy can cheat by reading something else.

## One game, several platforms

`Platform/IGamePlatform.cs` lists everything that changes between systems: where the saves go,
whether the game can quit, whether it runs in a window, whether a finger is the usual control.
Scenes ask it questions ("can I quit?") and never check which system they run on.

| Project | Platform class | Saves | Left out |
|---|---|---|---|
| `src/ElementalBombs` | `DesktopPlatform` | Files | — |
| `src/ElementalBombs.Web` | `WebPlatform` | The browser's `localStorage` | Captures, "Quit" |
| `src/ElementalBombs.Android` | `AndroidPlatform` | Files of the app | Captures, window options |

The web and Android projects include the source files of the desktop project, instead of
referencing a library, because each one compiles against a different MonoGame package.

Touch follows the same idea: `TouchStick` turns a finger into a direction and knows nothing about
bombs, `TouchLayout` says where each button is for both the drawing and the input, and
`PlayerController` puts them in the same `RunCommand` as the keyboard. The stick has no fixed place:
its center is wherever the thumb lands, because nobody looks at their thumb while running.

## Coordinates

| Space | Unit | Used by |
|---|---|---|
| Core | Cells: (2, 3) is centered at (2.5, 3.5) | Rules, enemies, bot |
| Virtual screen | 1280x720 pixels | Scenes and art |
| Window | Real pixels | Only `Renderer`, with black bars when needed |

`ArenaLayout` converts the first into the second. Worked example: the center of cell (2, 3) is at
164 + 2.5 × 56 = 304 and 94 + 3.5 × 56 = 290.

## Randomness

Each run has one seeded `Random`. Same seed and same commands, same run: that is what makes a test
with wandering enemies repeatable, and what lets quick play name an arena with a number.

## Saves

`JsonFileStore<T>` keeps `settings.json` and `campaign.json` in the application data folder. Files
can be edited by hand or come from another version, so each type has a `Sanitize` method that brings
every value back into range. A broken file becomes a fresh start, never a crash. If the
application data folder is missing or read-only, `SaveFolder` tries the home folder and then a
temporary one, and in that last case the game shows a warning.
