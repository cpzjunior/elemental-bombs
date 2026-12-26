| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# Elemental Bombs: Chain Reactions

An action and puzzle game with four elemental bombs, arenas that change with every explosion and
chain reactions that mix the elements. Built with MonoGame (C#/.NET): a campaign of twelve stages
and a quick play mode with generated arenas.

This is a **didactic game**, built with the skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame): the code is fully documented, and the
[documentation](#learn-from-the-code) explains how and why it is built this way.

## Features

- **Four elements:** fire burns, ice freezes, electricity runs through water and metal, air pushes.
- **Six combinations:** a bomb reached by the explosion of another element mixes with it.
- **An arena that reacts:** crates, ice, water, puddles, oil, metal, generators, doors and flames.
- **Four enemies:** each with its own way of moving and its own weaknesses.
- **Twelve stages, one idea each,** and at least two solutions for every one of them.
- **Three stars per stage:** leave, beat the time, use few bombs. Stars open the next stages.
- **Quick play:** arenas drawn from a number, so a good one can be played again or shared.
- **Options:** 5 languages (English, Português, Español, Italiano, Deutsch), volumes, fullscreen,
  4 color themes, blast preview and a switch for motion effects.
- **No image or sound files:** art is primitive shapes, and effects and menu music are synthesized.

## Screenshots

Taken from the game while the simulation bot was playing.

| | |
|---|---|
| ![Main menu](docs/media/images/main-menu.png) | ![Live Wire: electricity runs through the water](docs/media/images/live-wire.png) |
| ![Long Fuse: oil carries the fire](docs/media/images/long-fuse.png) | ![Meltdown: plasma goes through the metal wall](docs/media/images/meltdown.png) |
| ![Cold Snap: a frost gust freezes and throws an enemy](docs/media/images/cold-snap.png) | ![Laboratory: a firestorm turns corners](docs/media/images/laboratory.png) |

## Videos

> **Note:** the videos have no sound. MonoGame does not expose the mixed audio output, so the
> game's recorder (F3) captures only the picture.

Click an image to open the video.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261224-201359.mp4"><img src="docs/media/images/video-first-spark.png" alt="Stage 1, First Spark: two crates, two bombs (0:20)"></a><br><sub>▶ Stage 1, First Spark: two crates, two bombs (0:20)</sub></td>
<td align="center"><a href="docs/media/videos/video-20261224-201423.mp4"><img src="docs/media/images/video-infestation.png" alt="Stage 2, Infestation: both wanderers defeated (0:38)"></a><br><sub>▶ Stage 2, Infestation: both wanderers defeated (0:38)</sub></td>
<td align="center"><a href="docs/media/videos/video-20261224-201506.mp4"><img src="docs/media/images/video-thin-ice.png" alt="Stage 3, Thin Ice: the ice bridge and the flame (0:21)"></a><br><sub>▶ Stage 3, Thin Ice: the ice bridge and the flame (0:21)</sub></td>
</tr>
</table>

## Requirements

The desktop game only needs the [.NET 10 SDK](https://dotnet.microsoft.com/download). The other
versions are optional:

| Version | Project | MonoGame | Install besides .NET |
|---|---|---|---|
| Desktop (Windows, Linux, macOS) | `src/ElementalBombs` | DesktopGL 3.8.6.1 | Nothing |
| Browser | `src/ElementalBombs.Web` | WebGL2 3.8.7-preview.1 (a preview) | `wasm-tools` workload |
| Android 9 or newer | `src/ElementalBombs.Android` | Android 3.8.6.1 | `android` workload, Android SDK and a JDK |

The commands are in [Build the browser and Android versions](docs/03-how-to/README.md#build-the-browser-and-android-versions).

## Run

```bash
dotnet run --project src/ElementalBombs
dotnet test
```

The first build restores the MonoGame content tools (`.config/dotnet-tools.json`) and builds the
fonts.

## How to play

| | Keyboard | Gamepad | Touch |
|---|---|---|---|
| Move | Arrows or WASD | Left stick or D-pad | Left thumb, anywhere on the left half |
| Drop a bomb | Space | A | Round button at the right |
| Choose the element | 1-4, Q/E | LB/RB | Tap the element |
| Restart the stage | R | Y | Pause menu |
| Pause | Esc or P | Start | Button in the corner |
| Fullscreen | F11 or Alt+Enter | | |
| Screenshot | F2 | | |
| Record video (needs ffmpeg) | F3 | | |

Every device works at the same time. With a finger, the elements move to the right side, next to
the bomb button, and the menus have a directional pad, an **OK** and an **X** (back) on the screen. In Debug builds, **F9** wins and **F10** loses the
stage at once.

| Bomb | Arena | Enemies |
|---|---|---|
| Fire | Burns crates and oil, melts ice | Kills most of them |
| Ice | Freezes water into a bridge, puts out flames | Freezes them; kills embers |
| Electric | Runs through water and metal, powers generators | Stuns them; kills in puddles |
| Air | Pushes crates; a crate in deep water becomes a bridge | Pushes them, even into the water |

| Mix | Result |
|---|---|
| Fire + ice | **Steam:** a cloud that hides you |
| Fire + electric | **Plasma:** long reach, breaks metal |
| Ice + electric | **Blizzard:** freezes a square, even behind walls |
| Fire + air | **Firestorm:** flames that turn corners |
| Ice + air | **Frost gust:** freezes enemies and throws them against the wall |
| Electric + air | **Thunderstorm:** strikes enemies and generators around, even behind walls |

Your own explosions hurt you too, except air and steam.

## Learn from the code

| Chapter | What you will learn |
|---|---|
| [1. Architecture](docs/01-architecture/README.md) | Layers, the "Core does not know MonoGame" rule, patterns, coordinates |
| [2. Elements and reactions](docs/02-elements-and-reactions/README.md) | Game loop, movement on a grid, explosions as data, chains, enemies |
| [3. How-to recipes](docs/03-how-to/README.md) | Add a stage, an enemy, a text, a sound; capture; publish |
| [4. Stages and balance](docs/04-stages-and-balance/README.md) | Stage design, stars, generated arenas, the bot and the simulation |
| [5. Audio](docs/05-audio/README.md) | Sounds and music without files |

Rules enforced by the build: warnings are errors, no implicit usings, nullable reference types and
**mandatory XML documentation** for every public member.

## Release

`scripts/publish.ps1` runs the tests and builds a self-contained package per system in
`artifacts/release/<version>/` ([details](docs/03-how-to/README.md#publish-a-release)).

## Contributing and license

Contributions are welcome: see [CONTRIBUTING](CONTRIBUTING.md). The code is under the
[MIT License](LICENSE).

## Credits

Original concept: [Elemental Bombs: Chain Reactions](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/elemental-bombs-chain-reactions), from the
[project-ideas](https://github.com/cpzjunior/project-ideas) repository. It is inspired by classic
bomb-and-maze action games; characters, arenas, art and sound here are original.

Fonts: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) and Anonymous Pro (Mark
Simonson), both under the SIL Open Font License (see `src/ElementalBombs/Content/Fonts`). Music and
sound effects: original, generated by the game's code.
