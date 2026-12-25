Add a stage: value in `StageId`, entry in `StageCatalog` (11 rows of 17 characters, wall edge, one `@`, one `E`), texts `stage.<Id>`, `.description`, `.help`, two scripts in `tests/ElementalBombs.Tests/StageSolutions.cs`. Legend: `#` wall, `.` floor, `~` deep water, `,` puddle, `=` plate, `o` oil, `c` crate, `i` ice block, `M` metal, `G` generator, `D` door, `F` flame, `w` wanderer, `h` hunter, `e` ember, `a` armored.

Add an enemy: `EnemyKind`, `EnemyCatalog`, letter in `ArenaMap.Parse`, `ArenaGenerator.SymbolOf` and `ScreenDrawing.DrawArena`, drawing in `ActorArt.DrawEnemy`, text `enemy.<Kind>`; a new `Behavior` only for a new way of walking (case in `Enemy.ChooseDirection`).

Add a text: line in `scripts/generate-texts.cs` with five languages, then `dotnet run scripts/generate-texts.cs`; Latin-1 only. Add a language: column in the script, `LanguageCatalog`, `FromCulture`.

Add an option: property and `Sanitize` in `GameSettings`, method in `GameServices`, row in `OptionsScene`, text. Add a scene: inherit `Scene`, switch with `Services.Scenes.Switch`. Add a sound: `SoundCue`, line in the `AudioService` constructor, `Play` in the event handler. Music: `Audio/Music/MenuTheme.cs`. Icon: `scripts/make-icon.cs`.

Capture: F2 PNG to `Pictures/Elemental Bombs`, F3 silent MP4 to `Videos/Elemental Bombs`, home folder as fallback; 1280x720; ffmpeg on the PATH (`winget install Gyan.FFmpeg`); stop with F3 or by closing the window.

Release: equal `<Version>` and `GameInfo.Version`, then `./scripts/publish.ps1` (PowerShell 7.4+, copied unchanged from the skill); packages (Windows `.zip`, Linux and macOS `.tar.gz`) and SHA-256 in `artifacts/release/<version>/`; every desktop runtime by default (Windows, Linux and macOS, x64 and ARM64); tag `v<version>`. `-Web` and `-Android` need platform projects that do not exist yet.
