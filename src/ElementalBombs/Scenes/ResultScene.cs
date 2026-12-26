using System;
using System.Collections.Generic;
using System.Linq;
using ElementalBombs.Audio;
using ElementalBombs.Core;
using ElementalBombs.Core.Events;
using ElementalBombs.Core.Stages;
using ElementalBombs.Rendering;
using ElementalBombs.UI;
using Microsoft.Xna.Framework;

namespace ElementalBombs.Scenes;

/// <summary>
/// After a run: the stars (revealed one by one), the numbers behind them and what was unlocked.
/// The progress is recorded and saved when the screen opens.
/// </summary>
public sealed class ResultScene : Scene
{
    /// <summary>Pause between two stars appearing.</summary>
    private const float StarInterval = 0.45f;

    /// <summary>Distance between the stars, wide enough for the text under them.</summary>
    private const float StarSpacing = 260f;

    private readonly RunSetup _setup;
    private readonly RunResult _result;
    private readonly HarmCause? _cause;
    private readonly Menu _menu;
    private readonly CampaignUpdate? _update;
    private float _time;
    private int _starsShown;

    /// <summary>Records the result and builds the screen.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="setup">What was played.</param>
    /// <param name="ending">How it ended.</param>
    public ResultScene(GameServices services, RunSetup setup, RunEnded ending)
        : base(services)
    {
        _setup = setup;
        _result = ending.Result;
        _cause = ending.Cause;
        if (setup.Stage is { } stage)
        {
            _update = Services.Campaign.Record(stage, _result);
            Services.SaveCampaign();
        }

        _menu = new Menu { Top = 480f, RowHeight = 50f, TextScale = 0.9f, OnBack = GoBack };
        if (NextStage() is { } next)
        {
            _menu.Add(new ButtonItem(() => Text.Format("result.next", Text.Get($"stage.{next}")), () => Services.Scenes.Switch(new StageIntroScene(Services, next, setup.ReturnTo))));
        }

        _menu.Add(new ButtonItem(() => Text.Get("result.retry"), () => Services.Scenes.Switch(new RunScene(Services, _setup))))
            .Add(new ButtonItem(() => Text.Get("result.back"), GoBack));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        _time += deltaSeconds;
        Services.Backdrop.Update(deltaSeconds);

        var due = Math.Min(_result.Stars, (int)((_time - 0.4f) / StarInterval) + 1);
        if (_time > 0.4f && due > _starsShown)
        {
            _starsShown = due;
            Services.Audio.Play(SoundCue.Star, pitch: 0.15f * _starsShown);
        }

        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        var theme = renderer.Theme;
        var font = renderer.UiFont;

        renderer.DrawText(renderer.TitleFont, Text.Get(_result.Cleared ? "run.cleared" : "run.lost"), new Vector2(640f, 60f), _result.Cleared ? theme.Good : theme.Bad, TextAlign.Center, 0.8f);
        var name = _setup.Stage is { } stage ? Text.Get($"stage.{stage}") : Text.Format("hud.arena", _setup.Arena);
        renderer.DrawText(font, name, new Vector2(640f, 130f), theme.TextDim, TextAlign.Center, 0.8f);

        DrawStars(renderer);

        var detail = _result.Cleared
            ? Text.Format("result.chain", _result.LongestChain)
            : Text.Get($"hurt.{_cause ?? HarmCause.Blast}");
        renderer.DrawText(font, detail, new Vector2(640f, 356f), theme.Text, TextAlign.Center, 0.7f);
        DrawNews(renderer);
        _menu.Draw(renderer);
        ScreenDrawing.DrawFooter(renderer, Services.Hint("menu.hint"));
    }

    /// <summary>
    /// Each star over what it asks for. Only the earned ones light up, one by one, so a player who
    /// misses one sees at once which.
    /// </summary>
    private void DrawStars(Renderer renderer)
    {
        var labels = new[]
        {
            Text.Get("result.star.exit"),
            Text.Format("result.star.time", ScreenDrawing.Clock(_result.Seconds), ScreenDrawing.Clock(_result.ParSeconds)),
            Text.Format("result.star.bombs", _result.Bombs, _result.ParBombs),
        };
        var earned = new[] { _result.ClearStar, _result.TimeStar, _result.BombStar };
        var lit = 0;
        for (var i = 0; i < labels.Length; i++)
        {
            var x = 640f + (i - 1) * StarSpacing;
            var isLit = earned[i] && lit++ < _starsShown;
            ScreenDrawing.DrawStar(renderer, new Vector2(x, 238f), 40f, isLit ? renderer.Theme.Accent : renderer.Theme.Line);
            renderer.DrawText(renderer.UiFont, labels[i], new Vector2(x, 292f), earned[i] ? renderer.Theme.Accent : renderer.Theme.TextDim, TextAlign.Center, 0.55f);
        }
    }

    /// <summary>New records and unlocked stages, if any.</summary>
    private void DrawNews(Renderer renderer)
    {
        var news = new List<string>();
        if (_update is null)
        {
            news.Add(Text.Get("result.quickPlayNote"));
        }
        else
        {
            if (_update.NewRecord)
            {
                news.Add(Text.Get("result.newRecord"));
            }

            news.AddRange(_update.Unlocked.Select(stage => Text.Format("result.unlocked", Text.Get($"stage.{stage}"))));
        }

        renderer.DrawWrapped(renderer.UiFont, string.Join("  ·  ", news), 640f, 396f, 1100f, renderer.Theme.Accent, 0.62f);
    }

    /// <summary>The next campaign stage, if this one was cleared and the next one is open.</summary>
    private StageId? NextStage() =>
        _setup.Stage is { } stage && _result.Cleared && StageCatalog.Next(stage) is { } next && Services.Campaign.IsUnlocked(next) ? next : null;

    private void GoBack() => Services.Scenes.Switch(_setup.ReturnTo);
}
