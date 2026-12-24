| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 3. How-to recipes

## Add a stage

1. Add a value to `StageId` and an entry to `StageCatalog`, in campaign order.
2. Draw the arena with 11 rows of 17 characters. The edge must be wall; one `@` and one `E`.

| Symbol | Means | Symbol | Means |
|---|---|---|---|
| `#` | Wall | `c` | Crate |
| `.` | Floor | `i` | Ice block |
| `~` | Deep water | `M` | Metal block |
| `,` | Puddle | `G` | Generator |
| `=` | Metal plate | `D` | Door |
| `o` | Oil | `F` | Flame |
| `@` | Start | `E` | Exit |
| `w` | Wanderer | `h` | Hunter |
| `e` | Ember | `a` | Armored |

3. Add `stage.<Id>`, `stage.<Id>.description` and `stage.<Id>.help` ([texts](#add-a-translated-text)).
4. Write two solutions in `tests/ElementalBombs.Tests/StageSolutions.cs`
   ([script](../04-stages-and-balance/README.md#the-bot)).
5. Run the tests. They replay both solutions and complain about texts that do not fit.

## Add an enemy

1. Add a value to `EnemyKind` and an entry to `EnemyCatalog`: behavior, speeds, sight, weaknesses.
2. Give it a letter in `ArenaMap.Parse` and in `ArenaGenerator.SymbolOf`, and list the letter in
   `ScreenDrawing.DrawArena`.
3. Draw it in `ActorArt.DrawEnemy` and add the text `enemy.<Kind>`.

Only a new way of walking needs new code: a value in `Behavior` and a case in `Enemy`.

## Add a translated text

Add a line to the table in `scripts/generate-texts.cs`, with the five languages, and run:

```bash
dotnet run scripts/generate-texts.cs
```

Never edit the JSON files by hand. The fonts only have Latin-1 characters.

## Add a language

Add a column to the script, a `Language` to `LanguageCatalog` and, if needed, its two-letter code to
`FromCulture`. The tests check that no key is missing.

## Add an option

1. A property in `GameSettings`, with its limits in `Sanitize`.
2. A method in `GameServices` that applies and saves it.
3. A row in `OptionsScene`: `ChoiceItem`, `SliderItem` or `ButtonItem`.
4. Its text.

![Options](../media/images/options.png)

## Add a screen (scene)

Inherit from `Scene`, override `Update` and `Draw`, and open it with `Services.Scenes.Switch(...)`.
Subscribe to events in `Enter` and dispose in `Exit`.

## Add a sound effect

Add a value to `SoundCue`, a line in the `AudioService` constructor and a `Play` where the event is
heard ([chapter 5](../05-audio/README.md)).

## Change the music

Edit chords and melody in `Audio/Music/MenuTheme.cs`. The tests keep it inside the scale and below G5.

## Change the icon

Edit `scripts/make-icon.cs` and run `dotnet run scripts/make-icon.cs`.

## Capture screenshots and video

* **F2** saves a PNG in `Pictures/Elemental Bombs/`.
* **F3** starts and stops an MP4 in `Videos/Elemental Bombs/`.

Captures are always 1280x720, whatever the window size. If the system has no such folders, they go to
`Elemental Bombs/` in the home folder. Video needs [ffmpeg](https://ffmpeg.org) on the `PATH`: on
Windows, `winget install Gyan.FFmpeg`, then reopen the terminal or the IDE.

The video has no sound, because MonoGame does not expose the mixed audio. For a trailer with sound,
use a screen recorder such as OBS Studio. Stop recording with F3 or by closing the window; the
debugger's Stop button kills the game and may break the file.

## Publish a release

1. Set the same version in `<Version>` (csproj) and in `GameInfo.Version`.
2. In PowerShell 7:

```powershell
./scripts/publish.ps1
```

It runs the tests and writes one self-contained zip per system (`win-x64` and `linux-x64` by default)
to `artifacts/release/<version>/`, with SHA-256 hashes. Zips made on Windows lose the Unix execute
bit: on Linux, run `chmod +x ElementalBombs` once.
