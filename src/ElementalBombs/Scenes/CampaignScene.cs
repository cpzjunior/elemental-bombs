using System;
using Microsoft.Xna.Framework;
using ElementalBombs.Core.Stages;
using ElementalBombs.Rendering;
using ElementalBombs.UI;

namespace ElementalBombs.Scenes;

/// <summary>
/// The campaign map: one row per stage with its stars, a panel describing the highlighted stage,
/// and the reset option. Locked stages show how many stars they need.
/// </summary>
public sealed class CampaignScene : Scene
{
    private const float MenuTop = 96f;
    private const float RowHeight = 40f;

    /// <summary>Width of a stage row.</summary>
    internal const float RowWidth = 640f;

    /// <summary>Text size of a stage row.</summary>
    internal const float RowTextScale = 0.66f;
    private const float ConfirmSeconds = 3f;

    private readonly IScene _back;
    private readonly Menu _menu;
    private float _resetConfirm;

    /// <summary>Builds the stage list.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="back">Scene to go back to.</param>
    public CampaignScene(GameServices services, IScene back)
        : base(services)
    {
        _back = back;
        _menu = new Menu { CenterX = 400f, Top = MenuTop, Width = RowWidth, RowHeight = RowHeight, TextScale = RowTextScale, OnBack = GoBack };

        foreach (var stage in StageCatalog.All)
        {
            var id = stage.Id;
            _menu.Add(new ButtonItem(
                () => StageName(id),
                () => Open(id),
                () => StageStatus(id),
                () => Services.Campaign.IsUnlocked(id)));
        }

        _menu.Add(new ButtonItem(
            () => _resetConfirm > 0f ? Services.Hint("campaign.resetConfirm") : Text.Get("campaign.reset"),
            Reset));
        _menu.Add(new ButtonItem(() => Text.Get("campaign.back"), GoBack));

        // Start on the first stage that still has stars to win, where the player most likely wants to go.
        var index = 0;
        for (var i = 0; i < StageCatalog.All.Count; i++)
        {
            var stage = StageCatalog.All[i];
            if (Services.Campaign.IsUnlocked(stage.Id))
            {
                index = i;
                if (Services.Campaign.RecordOf(stage.Id).Stars < StageCatalog.StarsPerStage)
                {
                    break;
                }
            }
        }

        _menu.Select(index);
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        _resetConfirm = MathF.Max(0f, _resetConfirm - deltaSeconds);
        Services.Backdrop.Update(deltaSeconds);

        // Everything moves to the middle with a finger, to leave the sides to its buttons.
        var touch = Input.UsingTouch;
        _menu.CenterX = touch ? 446f : 400f;
        _menu.Width = touch ? 472f : RowWidth;
        _menu.TextScale = touch ? 0.6f : RowTextScale;
        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        ScreenDrawing.DrawTitle(renderer, Text.Get("campaign.title"), 14f);
        _menu.Draw(renderer);

        // Stars next to each stage row (drawn, because the fonts have no star character).
        for (var i = 0; i < StageCatalog.All.Count; i++)
        {
            var stage = StageCatalog.All[i];
            var y = MenuTop + i * RowHeight + (RowHeight - 8f) / 2f;
            var right = _menu.CenterX + _menu.Width / 2f;
            if (!Services.Campaign.IsUnlocked(stage.Id))
            {
                if (Input.UsingTouch)
                {
                    ScreenDrawing.DrawStar(renderer, new Vector2(right - 34f, y), 10f, renderer.Theme.TextDim);
                }

                continue;
            }

            ScreenDrawing.DrawStarRow(renderer, new Vector2(right - 70f, y), Services.Campaign.RecordOf(stage.Id).Stars, StageCatalog.StarsPerStage, 10f);
        }

        DrawPanel(renderer);
        ScreenDrawing.DrawFooter(renderer, Services.Hint("menu.hint"));
    }

    /// <summary>The right-hand panel: what the highlighted stage is about, and its records.</summary>
    private void DrawPanel(Renderer renderer)
    {
        var theme = renderer.Theme;
        var panel = Input.UsingTouch ? new Rectangle(696, 100, 374, 540) : new Rectangle(830, 100, 420, 540);

        // The same lines in a narrower panel, so the texts shrink with it.
        var fit = panel.Width / 420f;
        renderer.FillRect(panel, theme.Panel * 0.85f);
        renderer.DrawRectOutline(panel, theme.Line, 2);

        var font = renderer.UiFont;
        var centerX = panel.Center.X;
        ScreenDrawing.DrawStar(renderer, new Vector2(centerX - 60f, 138f), 16f, theme.Accent);
        renderer.DrawText(font, $"{Services.Campaign.TotalStars}/{StageCatalog.MaxStars}", new Vector2(centerX - 36f, 122f), theme.Text, TextAlign.Left, 0.9f);

        var index = _menu.SelectedIndex;
        if (index >= StageCatalog.All.Count)
        {
            renderer.DrawWrapped(font, Text.Get(index == StageCatalog.All.Count ? "campaign.reset.help" : "campaign.help"), centerX, 210f, 380f * fit, theme.TextDim, 0.7f * fit);
            return;
        }

        var stage = StageCatalog.All[index];
        renderer.DrawText(font, StageName(stage.Id), new Vector2(centerX, 190f), theme.Accent, TextAlign.Center, 0.9f * fit);
        if (!Services.Campaign.IsUnlocked(stage.Id))
        {
            var text = Text.Format(StarsKey("campaign.locked.help", stage.StarsToUnlock), stage.StarsToUnlock);
            renderer.DrawWrapped(font, text, centerX, 250f, 380f * fit, theme.TextDim, 0.7f * fit);
            return;
        }

        var height = renderer.DrawWrapped(font, Text.Get($"stage.{stage.Id}.description"), centerX, 236f, 380f * fit, theme.Text, 0.68f * fit);
        var record = Services.Campaign.RecordOf(stage.Id);
        var y = 256f + height;
        renderer.DrawText(font, Text.Format("campaign.par", ScreenDrawing.Clock(stage.Rules.ParSeconds), stage.Rules.ParBombs), new Vector2(centerX, y), theme.TextDim, TextAlign.Center, 0.6f * fit);
        if (record.Clears > 0)
        {
            renderer.DrawText(font, Text.Format("campaign.best", ScreenDrawing.Clock(record.BestSeconds), record.FewestBombs), new Vector2(centerX, y + 34f), theme.Text, TextAlign.Center, 0.6f * fit);
        }

        ScreenDrawing.DrawArena(renderer, stage, new Vector2(centerX, 506f), 22f * fit);
    }

    /// <summary>Number and name of a stage. Locked ones show theirs too, so the player knows what comes next.</summary>
    private string StageName(StageId id) => $"{StageCatalog.IndexOf(id) + 1}. {Text.Get($"stage.{id}")}";

    /// <summary>Right-hand text of a stage row: the stars it needs, if locked (open ones draw theirs).</summary>
    private string StageStatus(StageId id)
    {
        var needed = StageCatalog.Get(id).StarsToUnlock;
        if (Services.Campaign.IsUnlocked(id))
        {
            return string.Empty;
        }

        // The rows are narrower with a finger: a number and a drawn star say the same. The spaces are for the star.
        return Input.UsingTouch ? needed.ToString(Text.Culture) + "  " : Text.Format(StarsKey("campaign.needs", needed), needed);
    }

    /// <summary>
    /// Key of a text with a number of stars. "1 star" is a text of its own (<c>.one</c>): all
    /// five languages change the noun, and some change the rest of the sentence too.
    /// </summary>
    /// <param name="key">Key of the plural text.</param>
    /// <param name="stars">How many stars.</param>
    internal static string StarsKey(string key, int stars) => stars == 1 ? key + ".one" : key;

    /// <summary>Opens a stage: its briefing first, then the run.</summary>
    private void Open(StageId id) => Services.Scenes.Switch(new StageIntroScene(Services, id, this));

    /// <summary>First press asks for confirmation; the second, within a few seconds, erases the progress.</summary>
    private void Reset()
    {
        if (_resetConfirm <= 0f)
        {
            _resetConfirm = ConfirmSeconds;
            return;
        }

        _resetConfirm = 0f;
        Services.ResetCampaign();
        Services.Scenes.Switch(new CampaignScene(Services, _back));
    }

    private void GoBack() => Services.Scenes.Switch(_back);
}
