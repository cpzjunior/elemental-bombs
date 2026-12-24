using System.Linq;
using ElementalBombs.Core;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Stages;
using ElementalBombs.Input;
using ElementalBombs.Rendering;
using ElementalBombs.UI;
using Microsoft.Xna.Framework;

namespace ElementalBombs.Scenes;

/// <summary>
/// The briefing before a stage: which bombs it gives, what is new, who is inside and what the
/// stars ask for. It says what an element does, never where to use it: that is the puzzle.
/// </summary>
public sealed class StageIntroScene : Scene
{
    /// <summary>Width of the lines of the help.</summary>
    internal const float HelpWidth = 920f;

    /// <summary>Text size of the help.</summary>
    internal const float HelpScale = 0.68f;

    /// <summary>Top of the help.</summary>
    internal const float HelpTop = 246f;

    /// <summary>Lowest the help may reach: the enemies start right below.</summary>
    internal const float HelpBottomLimit = 356f;

    private readonly StageDefinition _stage;
    private readonly ArenaMap _map;
    private readonly IScene _back;
    private readonly Menu _menu;
    private float _time;

    /// <summary>Prepares the briefing.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="stage">Stage about to be played.</param>
    /// <param name="back">Scene to go back to.</param>
    public StageIntroScene(GameServices services, StageId stage, IScene back)
        : base(services)
    {
        _stage = StageCatalog.Get(stage);
        _map = _stage.CreateMap();
        _back = back;
        _menu = new Menu { Top = 556f, RowHeight = 46f, TextScale = 0.9f, OnBack = GoBack }
            .Add(new ButtonItem(() => Text.Get("intro.start"), () => Services.Scenes.Switch(new RunScene(Services, RunSetup.ForStage(stage, back)))))
            .Add(new ButtonItem(() => Text.Get("intro.back"), GoBack));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        _time += deltaSeconds;
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        var theme = renderer.Theme;
        var font = renderer.UiFont;

        renderer.DrawText(font, Text.Format("intro.stage", StageCatalog.IndexOf(_stage.Id) + 1), new Vector2(640f, 26f), theme.TextDim, TextAlign.Center, 0.75f);
        ScreenDrawing.DrawTitle(renderer, Text.Get($"stage.{_stage.Id}"), 58f);
        renderer.FillRect(150f, 142f, 980f, 392f, theme.Panel * 0.88f);

        DrawBombs(renderer);
        renderer.DrawWrapped(font, Text.Get($"stage.{_stage.Id}.help"), 640f, HelpTop, HelpWidth, theme.Text, HelpScale);
        DrawEnemies(renderer);

        var goal = Text.Get(_stage.Rules.Objective == Objective.ReachExit ? "goal.exit" : "goal.enemies");
        renderer.DrawText(font, goal, new Vector2(640f, 462f), theme.Accent, TextAlign.Center, 0.68f);
        var stars = Text.Format("intro.stars", ScreenDrawing.Clock(_stage.Rules.ParSeconds), _stage.Rules.ParBombs);
        renderer.DrawText(font, stars, new Vector2(640f, 494f), theme.TextDim, TextAlign.Center, 0.6f);

        _menu.Draw(renderer);
        ScreenDrawing.DrawFooter(renderer, Text.Get(PlayerController.HelpKey(Input)));
    }

    private void DrawBombs(Renderer renderer)
    {
        const float spacing = 190f;
        var elements = _stage.Rules.Elements.ToList();
        var left = 640f - (elements.Count - 1) * spacing / 2f;
        for (var i = 0; i < elements.Count; i++)
        {
            var x = left + i * spacing;
            BombArt.DrawBomb(renderer, elements[i], new Vector2(x - 40f, 192f), 1.15f);
            renderer.DrawText(renderer.UiFont, Text.Get($"element.{elements[i]}"), new Vector2(x - 10f, 166f), ElementColors.Of(elements[i]), TextAlign.Left, 0.55f);
            RunHud.DrawAmount(renderer, new Vector2(x - 10f, 190f), _stage.Rules.BombsOf(elements[i]), renderer.Theme.Text, 0.75f);
        }
    }

    private void DrawEnemies(Renderer renderer)
    {
        const float spacing = 190f;
        var groups = _map.Enemies.GroupBy(enemy => enemy.Kind).OrderBy(group => group.Key).ToList();
        if (groups.Count == 0)
        {
            renderer.DrawText(renderer.UiFont, Text.Get("intro.noEnemies"), new Vector2(640f, 392f), renderer.Theme.TextDim, TextAlign.Center, 0.6f);
            return;
        }

        var left = 640f - (groups.Count - 1) * spacing / 2f;
        for (var i = 0; i < groups.Count; i++)
        {
            var x = left + i * spacing;
            ActorArt.DrawEnemy(renderer, groups[i].Key, new Vector2(x, 388f), Direction.Down, _time);
            var label = $"{Text.Get($"enemy.{groups[i].Key}")} x{groups[i].Count()}";
            renderer.DrawText(renderer.UiFont, label, new Vector2(x, 418f), renderer.Theme.TextDim, TextAlign.Center, 0.5f);
        }
    }

    private void GoBack() => Services.Scenes.Switch(_back);
}
