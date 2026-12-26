using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using ElementalBombs.Audio;
using ElementalBombs.Core;
using ElementalBombs.Core.Blasts;
using ElementalBombs.Core.Enemies;
using ElementalBombs.Core.Events;
using ElementalBombs.Core.Stages;
using ElementalBombs.Localization;
using ElementalBombs.Rendering;
using ElementalBombs.Scenes;
using ElementalBombs.Settings;
using Xunit;

namespace ElementalBombs.Tests;

public class EventBusTests
{
    private sealed record Ping(int Value);

    [Fact]
    public void Subscribers_receive_events_until_disposed()
    {
        var bus = new EventBus();
        var received = new List<int>();
        var subscription = bus.Subscribe<Ping>(ping => received.Add(ping.Value));

        bus.Publish(new Ping(1));
        subscription.Dispose();
        bus.Publish(new Ping(2));

        Assert.Equal(new[] { 1 }, received);
    }

    [Fact]
    public void Publishing_without_subscribers_is_a_no_op()
    {
        new EventBus().Publish(new Ping(1));
    }
}

public class LocalizationTests
{
    private static string LangFile(string code) => Path.Combine(AppContext.BaseDirectory, "Lang", $"{code}.json");

    private static IReadOnlyDictionary<string, string> Table(string code)
    {
        using var stream = File.OpenRead(LangFile(code));
        return Localizer.ParseTable(stream);
    }

    private static Localizer LoadLocalizer(string code) =>
        Localizer.Load(language => File.OpenRead(LangFile(language)), code);

    /// <summary>The sprite fonts contain Basic Latin and Latin-1 only (see Content/Fonts/*.spritefont).</summary>
    private static bool IsSupportedByFont(char character) =>
        character is >= ' ' and <= '~' or >= '\u00A0' and <= '\u00FF';

    [Fact]
    public void Every_language_has_exactly_the_same_keys_as_english()
    {
        var englishKeys = Table(LanguageCatalog.English.Code).Keys.OrderBy(k => k).ToArray();

        foreach (var language in LanguageCatalog.All)
        {
            Assert.Equal(englishKeys, Table(language.Code).Keys.OrderBy(k => k).ToArray());
        }
    }

    [Fact]
    public void Placeholders_match_in_every_language()
    {
        var english = Table(LanguageCatalog.English.Code);
        foreach (var language in LanguageCatalog.All)
        {
            var table = Table(language.Code);
            foreach (var (key, text) in english)
            {
                Assert.True(Placeholders(text) == Placeholders(table[key]), $"{language.Code}: '{key}' has different placeholders.");
            }
        }
    }

    [Fact]
    public void Every_key_built_from_game_data_exists()
    {
        // Many keys are built at runtime from enum names (e.g. $"stage.{stage}"), so a typo or
        // a new enum value would only show up as [missing.key] on screen. This test lists them all.
        var keys = new List<string>();
        foreach (var stage in Enum.GetValues<StageId>())
        {
            keys.AddRange(new[] { $"stage.{stage}", $"stage.{stage}.description", $"stage.{stage}.help" });
        }

        keys.AddRange(Enum.GetValues<Element>().Select(element => $"element.{element}"));
        keys.AddRange(BlastCatalog.Combinations.Select(kind => $"blast.{kind}"));
        keys.AddRange(Enum.GetValues<EnemyKind>().Select(kind => $"enemy.{kind}"));
        keys.AddRange(Enum.GetValues<HarmCause>().SelectMany(cause => new[] { $"hurt.{cause}", $"defeat.{cause}" }));
        keys.AddRange(Enum.GetValues<EnemyLevel>().Select(level => $"enemies.{level}"));
        keys.AddRange(Enum.GetValues<CrateLevel>().Select(level => $"crates.{level}"));
        keys.AddRange(Enum.GetValues<ThemeId>().Select(theme => $"theme.{theme}"));
        keys.AddRange(new[] { "controls.keyboard", "controls.gamepad" });
        keys.AddRange(new[] { "capture.screenshotSaved", "capture.recordingStarted", "capture.videoSaved", "capture.ffmpegMissing", "capture.failed" });
        keys.AddRange(new[] { "campaign.needs.one", "campaign.locked.help.one" });

        var table = Table(LanguageCatalog.English.Code);
        var missing = keys.Where(key => !table.ContainsKey(key)).ToArray();

        Assert.True(missing.Length == 0, "Missing keys: " + string.Join(", ", missing));
    }

    [Fact]
    public void Every_displayed_text_fits_the_font_character_set()
    {
        var texts = LanguageCatalog.All.SelectMany(language => Table(language.Code).Values)
            .Concat(LanguageCatalog.All.Select(language => language.NativeName))
            .Append(GameInfo.Title);

        foreach (var text in texts)
        {
            var unsupported = text.Where(c => !IsSupportedByFont(c)).ToArray();
            Assert.True(unsupported.Length == 0, $"'{text}' has unsupported characters: {new string(unsupported)}");
        }
    }

    [Fact]
    public void Translates_and_switches_language_at_runtime()
    {
        var localizer = LoadLocalizer("en");
        Assert.Equal("Quick play", localizer.Get("menu.quickPlay"));

        localizer.SetLanguage("pt-BR");

        Assert.Equal("Jogo rápido", localizer.Get("menu.quickPlay"));
        Assert.Equal("Inimigos: 3", localizer.Format("hud.enemies", 3));
        Assert.Equal("Elige tu idioma", localizer.GetIn("es", "language.choose"));
    }

    [Fact]
    public void Unknown_key_is_shown_in_brackets()
    {
        Assert.Equal("[nope]", LoadLocalizer("en").Get("nope"));
    }

    [Fact]
    public void Unknown_language_falls_back_to_english()
    {
        Assert.Equal(LanguageCatalog.English, LoadLocalizer("xx").Current);
    }

    [Fact]
    public void Stage_help_fits_the_briefing_in_every_language()
    {
        foreach (var (language, key, text) in TextsOf(key => key.EndsWith(".help") && key.StartsWith("stage.")))
        {
            var bottom = StageIntroScene.HelpTop + Lines(text, StageIntroScene.HelpWidth, StageIntroScene.HelpScale) * UiLineSpacing * StageIntroScene.HelpScale;

            Assert.True(bottom <= StageIntroScene.HelpBottomLimit, $"{language}: '{key}' is too long.");
        }
    }

    [Fact]
    public void Lines_that_do_not_wrap_fit_the_screen_in_every_language()
    {
        // Key, widest it may be and size it is drawn with.
        var limits = new (string Key, float Width, float Scale)[]
        {
            ("controls.keyboard", 1260f, 0.7f), ("controls.gamepad", 1260f, 0.7f), ("menu.hint", 1260f, 0.7f), ("controls.touch", 880f, 0.7f), ("menu.hint.touch", 1260f, 0.7f),
            ("goal.enemies", 960f, 0.68f), ("intro.stars", 960f, 0.6f), ("campaign.par", 400f, 0.6f), ("campaign.best", 400f, 0.6f),
            ("result.star.time", 260f, 0.55f), ("result.star.bombs", 260f, 0.55f), ("options.blastPreview.help", 1260f, 0.7f), ("options.visualEffects.help", 1260f, 0.7f),
        };
        foreach (var (key, width, scale) in limits)
        {
            foreach (var (language, _, text) in TextsOf(candidate => candidate == key))
            {
                // Placeholders become times such as 1:30, one character longer.
                var characters = text.Length + (text.Contains('{') ? 1 : 0);
                Assert.True(characters * UiCharacterWidth * scale <= width, $"{language}: '{key}' is too long ({characters} characters).");
            }
        }
    }

    [Fact]
    public void Stage_names_do_not_touch_the_stars_they_need_in_any_language()
    {
        // The menu leaves 24 pixels on each side of a row; the two texts need a gap between them.
        const float room = CampaignScene.RowWidth - 2f * 24f - 24f;
        foreach (var language in LanguageCatalog.All)
        {
            var text = LoadLocalizer(language.Code);
            foreach (var stage in StageCatalog.All.Where(stage => stage.StarsToUnlock > 0))
            {
                var characters = 4 + text.Get($"stage.{stage.Id}").Length + text.Format(CampaignScene.StarsKey("campaign.needs", stage.StarsToUnlock), stage.StarsToUnlock).Length;

                Assert.True(characters * UiCharacterWidth * CampaignScene.RowTextScale <= room, $"{language.Code}: the row of {stage.Id} is too long.");
            }
        }
    }

    [Fact]
    public void One_star_is_singular()
    {
        var text = LoadLocalizer("pt-BR");

        Assert.Equal("Exige 1 estrela", text.Format(CampaignScene.StarsKey("campaign.needs", 1), 1));
        Assert.Equal("Exige 3 estrelas", text.Format(CampaignScene.StarsKey("campaign.needs", 3), 3));
    }

    private static IEnumerable<(string Language, string Key, string Text)> TextsOf(Func<string, bool> isWanted) =>
        LanguageCatalog.All.SelectMany(language => Table(language.Code).Where(pair => isWanted(pair.Key)).Select(pair => (language.Code, pair.Key, pair.Value)));

    /// <summary>Width of every character of the UI font at scale 1: Anonymous Pro is monospaced.</summary>
    private const float UiCharacterWidth = 20f;

    /// <summary>Height of a line of the UI font at scale 1.</summary>
    private const float UiLineSpacing = 37f;

    private static int Lines(string text, float width, float scale) =>
        Renderer.WrapLines(text, width, line => line.Length * UiCharacterWidth * scale).Count;

    private static string Placeholders(string text) =>
        string.Join(",", Regex.Matches(text, @"\{\d+\}").Select(match => match.Value).OrderBy(value => value));
}

public class JsonFileStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "elemental-tests-" + Guid.NewGuid());

    private string FilePath(string name) => Path.Combine(_directory, name);

    private FileSaves Storage() => new(new SaveFolder(_directory, IsTemporary: false));

    private JsonFileStore<GameSettings> SettingsStore() =>
        new(Storage(), "settings.json", settings => settings.Sanitize(LanguageCatalog.Codes));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void Missing_file_returns_defaults_without_language()
    {
        var settings = SettingsStore().Load();

        Assert.Null(settings.Language);
        Assert.Equal(80, settings.MasterVolume);
        Assert.True(settings.BlastPreview);
    }

    [Fact]
    public void Settings_round_trip()
    {
        var store = SettingsStore();
        var original = new GameSettings
        {
            Language = "de",
            MasterVolume = 30,
            MusicVolume = 10,
            BlastPreview = false,
            Theme = ThemeId.Paper,
            VisualEffects = false,
        };
        original.QuickPlay.Lives = 5;
        original.QuickPlay.Enemies = EnemyLevel.Hard;
        original.QuickPlay.Arena = 77;
        store.Save(original);

        var loaded = store.Load();

        Assert.Equal("de", loaded.Language);
        Assert.Equal(30, loaded.MasterVolume);
        Assert.Equal(10, loaded.MusicVolume);
        Assert.False(loaded.BlastPreview);
        Assert.Equal(ThemeId.Paper, loaded.Theme);
        Assert.False(loaded.VisualEffects);
        Assert.Equal(5, loaded.QuickPlay.Lives);
        Assert.Equal(EnemyLevel.Hard, loaded.QuickPlay.Enemies);
        Assert.Equal(77, loaded.QuickPlay.Arena);
    }

    [Fact]
    public void Corrupted_file_falls_back_to_defaults()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(FilePath("settings.json"), "{ not json");

        Assert.Equal(80, SettingsStore().Load().SfxVolume);
    }

    [Fact]
    public void Out_of_range_values_are_sanitized()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(
            FilePath("settings.json"),
            """{ "Language": "klingon", "MasterVolume": 400, "SfxVolume": -3, "QuickPlay": { "Lives": 99 } }""");

        var settings = SettingsStore().Load();

        Assert.Null(settings.Language);
        Assert.Equal(100, settings.MasterVolume);
        Assert.Equal(0, settings.SfxVolume);
        Assert.Equal(QuickPlaySettings.MaxLives, settings.QuickPlay.Lives);
    }

    [Fact]
    public void Saves_of_version_1_1_still_load()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(FilePath("settings.json"), """
            {
              "Language": "pt-BR", "MasterVolume": 80, "MusicVolume": 60, "SfxVolume": 80, "Fullscreen": true,
              "Theme": "Sunset", "VisualEffects": true, "BlastPreview": false,
              "QuickPlay": { "Enemies": "Easy", "Crates": "Normal", "Range": 3, "Lives": 2, "Arena": 42 }
            }
            """);
        File.WriteAllText(FilePath("campaign.json"), """
            {
              "Records": { "FirstSpark": { "Stars": 3, "BestSeconds": 21.5, "FewestBombs": 2, "Clears": 1, "Attempts": 2 } },
              "Discovered": [ "Steam", "Firestorm" ], "TotalStars": 3
            }
            """);

        var settings = SettingsStore().Load();
        var campaign = new JsonFileStore<CampaignProgress>(Storage(), "campaign.json", progress => progress.Sanitize()).Load();

        Assert.Equal(ThemeId.Sunset, settings.Theme);
        Assert.False(settings.BlastPreview);
        Assert.Equal(42, settings.QuickPlay.Arena);
        Assert.Equal(3, campaign.TotalStars);
        Assert.Equal(21.5f, campaign.RecordOf(StageId.FirstSpark).BestSeconds);
        Assert.Equal(new[] { BlastKind.Steam, BlastKind.Firestorm }, campaign.Discovered);
    }

    [Fact]
    public void Campaign_round_trips()
    {
        var store = new JsonFileStore<CampaignProgress>(Storage(), "campaign.json", campaign => campaign.Sanitize());
        var campaign = new CampaignProgress();
        campaign.Record(StageId.FirstSpark, new RunResult(true, 20f, 4, 1, 30f, 2));
        campaign.Discover(BlastKind.Plasma);
        store.Save(campaign);

        var loaded = store.Load();

        Assert.Equal(2, loaded.RecordOf(StageId.FirstSpark).Stars);
        Assert.Equal(4, loaded.RecordOf(StageId.FirstSpark).FewestBombs);
        Assert.Equal(new[] { BlastKind.Plasma }, loaded.Discovered);
    }
}

public class SaveFolderTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "elemental-bombs-folders-" + Guid.NewGuid());

    private string Place(string name) => Path.Combine(_root, name);

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    [Fact]
    public void The_first_place_that_works_is_used_and_nothing_is_left_behind()
    {
        var folder = SaveFolder.Choose(new[] { () => Place("first"), () => Place("second") }, Place("temporary"));

        Assert.Equal(new SaveFolder(Path.Combine(Place("first"), SaveFolder.FolderName), IsTemporary: false), folder);
        Assert.Empty(Directory.GetFileSystemEntries(folder.FullPath));
        Assert.False(Directory.Exists(Place("second")));
    }

    [Fact]
    public void Empty_failing_and_unusable_places_are_skipped()
    {
        Directory.CreateDirectory(_root);
        File.WriteAllText(Place("file"), "a file cannot hold a folder");

        var folder = SaveFolder.Choose(
            new Func<string>[]
            {
                () => string.Empty,
                () => throw new UnauthorizedAccessException(),
                () => throw new IOException(),
                () => Place("file"),
                () => Place("home"),
            },
            Place("temporary"));

        Assert.False(folder.IsTemporary);
        Assert.StartsWith(Place("home"), folder.FullPath, StringComparison.Ordinal);
    }

    [Fact]
    public void Without_any_place_saves_are_temporary_but_still_work()
    {
        var folder = SaveFolder.Choose(new[] { () => string.Empty }, Place("temporary"));
        var store = new JsonFileStore<GameSettings>(new FileSaves(folder), "settings.json");

        store.Save(new GameSettings { MusicVolume = 10 });

        Assert.True(folder.IsTemporary);
        Assert.Equal(10, store.Load().MusicVolume);
    }
}

public class ToneGeneratorTests
{
    [Fact]
    public void Generates_16_bit_mono_pcm_of_the_requested_length()
    {
        var buffer = ToneGenerator.Generate(440f, 440f, 0.1f);

        Assert.Equal((int)(ToneGenerator.SampleRate * 0.1f) * 2, buffer.Length);
    }

    [Fact]
    public void Samples_stay_within_the_requested_amplitude()
    {
        var buffer = ToneGenerator.Generate(300f, 900f, 0.2f, Waveform.Triangle, amplitude: 0.5f);

        for (var i = 0; i < buffer.Length; i += 2)
        {
            var sample = (short)(buffer[i] | (buffer[i + 1] << 8));
            Assert.InRange(Math.Abs((int)sample), 0, (int)(short.MaxValue * 0.5f) + 1);
        }
    }
}
