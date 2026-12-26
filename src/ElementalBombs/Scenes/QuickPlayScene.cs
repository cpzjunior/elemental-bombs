using System;
using ElementalBombs.Rendering;
using ElementalBombs.Settings;
using ElementalBombs.UI;

namespace ElementalBombs.Scenes;

/// <summary>
/// Quick play: a generated arena with custom rules. The choices are remembered between sessions.
/// It gives no stars, so the campaign keeps its meaning.
/// </summary>
public sealed class QuickPlayScene : Scene
{
    private static readonly string[] HelpKeys =
    {
        "quick.enemies.help", "quick.crates.help", "quick.range.help", "quick.lives.help", "quick.arena.help", "quick.start.help", "quick.back.help",
    };

    private readonly IScene _back;
    private readonly Menu _menu;

    /// <summary>Builds the quick play menu.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="back">Scene to go back to.</param>
    public QuickPlayScene(GameServices services, IScene back)
        : base(services)
    {
        _back = back;
        var quick = services.Settings.QuickPlay;
        _menu = new Menu { Top = 150f, Width = 960f, RowHeight = 54f, TextScale = 0.85f, OnBack = GoBack }
            .Add(new ChoiceItem<EnemyLevel>(() => Text.Get("quick.enemies"), Enum.GetValues<EnemyLevel>(), () => quick.Enemies, value => Change(() => quick.Enemies = value), level => Text.Get($"enemies.{level}")))
            .Add(new ChoiceItem<CrateLevel>(() => Text.Get("quick.crates"), Enum.GetValues<CrateLevel>(), () => quick.Crates, value => Change(() => quick.Crates = value), level => Text.Get($"crates.{level}")))
            .Add(new SliderItem(() => Text.Get("quick.range"), () => quick.Range, value => Change(() => quick.Range = value), 1, QuickPlaySettings.MinRange, QuickPlaySettings.MaxRange, Number))
            .Add(new SliderItem(() => Text.Get("quick.lives"), () => quick.Lives, value => Change(() => quick.Lives = value), 1, QuickPlaySettings.MinLives, QuickPlaySettings.MaxLives, Number))
            .Add(new SliderItem(() => Text.Get("quick.arena"), () => quick.Arena, value => Change(() => quick.Arena = value), 1, 0, QuickPlaySettings.MaxArena, value => value == 0 ? Text.Get("quick.arena.new") : Number(value)))
            .Add(new ButtonItem(() => Text.Get("quick.start"), Start))
            .Add(new ButtonItem(() => Text.Get("quick.back"), GoBack));
        _menu.Select(HelpKeys.Length - 2);
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);

        // Narrower with a finger, to leave the sides to its buttons.
        _menu.Width = Input.UsingTouch ? 860f : 960f;
        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        ScreenDrawing.DrawTitle(renderer, Text.Get("quick.title"), 46f);
        _menu.Draw(renderer);
        renderer.DrawWrapped(renderer.UiFont, Text.Get(HelpKeys[_menu.SelectedIndex]), 640f, 560f, 1000f, renderer.Theme.TextDim, 0.68f);
        ScreenDrawing.DrawFooter(renderer, Services.Hint("menu.hint"));
    }

    private string Number(int value) => value.ToString(Text.Culture);

    /// <summary>Applies a change and saves it, so the choices survive a restart.</summary>
    private void Change(Action change)
    {
        change();
        Services.SaveSettings();
    }

    private void Start() => Services.Scenes.Switch(new RunScene(Services, RunSetup.ForQuickPlay(Services.Settings.QuickPlay, this)));

    private void GoBack() => Services.Scenes.Switch(_back);
}
