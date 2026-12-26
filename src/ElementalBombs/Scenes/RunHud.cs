using System;
using System.Globalization;
using ElementalBombs.Core;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Blasts;
using ElementalBombs.Core.Stages;
using ElementalBombs.Input;
using ElementalBombs.Localization;
using ElementalBombs.Rendering;
using Microsoft.Xna.Framework;

namespace ElementalBombs.Scenes;

/// <summary>
/// Everything around the arena: the bar on top (stage, enemies, time, bombs, lives), the bombs on
/// the left and the combinations on the right. With a finger the panels change sides and leave room
/// for its controls (see <see cref="TouchLayout"/>).
/// </summary>
public static class RunHud
{
    private const float PairHeight = 98f;

    /// <summary>With a finger, the combinations leave room for the stick below them.</summary>
    private const float TouchPairHeight = 78f;

    /// <summary>Widest a name may be in the side panels; longer ones shrink.</summary>
    private const float PanelTextWidth = ArenaLayout.Left - 16f;

    /// <summary>Draws the bar and both panels.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="text">Translations.</param>
    /// <param name="run">The run.</param>
    /// <param name="setup">What is being played.</param>
    /// <param name="campaign">Combinations already discovered.</param>
    /// <param name="time">Seconds, for the animation.</param>
    /// <param name="stick">The stick of a finger, or null when the player uses another device.</param>
    public static void Draw(Renderer renderer, Localizer text, StageRun run, RunSetup setup, CampaignProgress campaign, float time, TouchStick? stick)
    {
        // The panels go over the edges of the arena, so shakes and gusts never spill outside.
        var theme = renderer.Theme;
        renderer.FillRect(0f, 0f, ArenaLayout.Left - 2f, renderer.Height, theme.Background);
        renderer.FillRect(ArenaLayout.Bounds.Right + 2f, 0f, ArenaLayout.Left, renderer.Height, theme.Background);
        renderer.FillRect(0f, 0f, renderer.Width, ArenaLayout.HudHeight, theme.Panel);
        renderer.FillRect(0f, ArenaLayout.HudHeight - 3f, renderer.Width, 3f, theme.Line);

        var touch = stick is not null;
        DrawBar(renderer, text, run, setup, time, touch);
        DrawBombs(renderer, text, run, touch);
        DrawCombinations(renderer, text, campaign, touch);
        if (stick is not null)
        {
            DrawTouchControls(renderer, run, stick);
        }
    }

    /// <summary>Draws an amount of bombs; a lying eight when they never end (the fonts have none).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="position">Left edge and top of the text.</param>
    /// <param name="amount">Bombs, or <see cref="RunRules.Unlimited"/>.</param>
    /// <param name="color">Text color.</param>
    /// <param name="scale">Text size.</param>
    public static void DrawAmount(Renderer renderer, Vector2 position, int amount, Color color, float scale)
    {
        if (amount != RunRules.Unlimited)
        {
            renderer.DrawText(renderer.UiFont, "x" + amount.ToString(CultureInfo.InvariantCulture), position, color, TextAlign.Left, scale);
            return;
        }

        var middle = position.Y + renderer.UiFont.LineSpacing * scale / 2f;
        var radius = 9f * scale;
        renderer.DrawRing(new Vector2(position.X + radius, middle), radius, 3.4f * scale, color);
        renderer.DrawRing(new Vector2(position.X + radius * 2.9f, middle), radius, 3.4f * scale, color);
    }

    private static void DrawBar(Renderer renderer, Localizer text, StageRun run, RunSetup setup, float time, bool touch)
    {
        var theme = renderer.Theme;
        var font = renderer.UiFont;
        var title = setup.Stage is { } id ? text.Get($"stage.{id}") : text.Format("hud.arena", setup.Arena);
        var mode = setup.Stage is { } stage ? text.Format("intro.stage", StageCatalog.IndexOf(stage) + 1) : text.Get("menu.quickPlay");
        renderer.DrawText(font, title, new Vector2(20f, 12f), theme.Text, TextAlign.Left, 0.75f);
        renderer.DrawText(font, mode, new Vector2(20f, 46f), theme.TextDim, TextAlign.Left, 0.55f);

        // What to do now: fight, open the doors, or leave.
        var (goal, goalColor) = !run.IsExitOpen ? (text.Format("hud.enemies", run.Enemies.Count), theme.Text)
            : run.GeneratorsLeft > 0 ? (text.Format("hud.generators", run.GeneratorsLeft), theme.Text)
            : (text.Get("hud.exitOpen"), theme.Good);
        renderer.DrawText(font, goal, new Vector2(520f, 26f), goalColor, TextAlign.Center, 0.65f);

        DrawStat(renderer, 740f, ScreenDrawing.Clock(run.ElapsedSeconds), text.Format("hud.par", ScreenDrawing.Clock(run.Rules.ParSeconds)), run.ElapsedSeconds > run.Rules.ParSeconds);
        DrawStat(renderer, 910f, text.Format("hud.bombs", run.BombsUsed), text.Format("hud.par", run.Rules.ParBombs), run.BombsUsed > run.Rules.ParBombs);

        // The pause button takes the corner.
        var lastLife = touch ? 1176f : 1246f;
        for (var i = 0; i < run.LivesLeft; i++)
        {
            ActorArt.DrawPlayer(renderer, new Vector2(lastLife - i * 38f, 44f), Direction.Down, time, false, ElementColors.Of(run.Selected), 0.85f);
        }
    }

    /// <summary>A number over its par; it turns red once the star is gone.</summary>
    private static void DrawStat(Renderer renderer, float x, string value, string par, bool isOver)
    {
        var theme = renderer.Theme;
        renderer.DrawText(renderer.UiFont, value, new Vector2(x, 10f), isOver ? theme.Bad : theme.Text, TextAlign.Center, 0.8f);
        renderer.DrawText(renderer.UiFont, par, new Vector2(x, 46f), theme.TextDim, TextAlign.Center, 0.5f);
    }

    private static void DrawBombs(Renderer renderer, Localizer text, StageRun run, bool touch)
    {
        var theme = renderer.Theme;
        var elements = Enum.GetValues<Element>();
        for (var i = 0; i < elements.Length; i++)
        {
            var element = elements[i];
            var box = TouchLayout.Slot(i, touch);
            var top = (float)box.Top;
            var given = run.Rules.BombsOf(element) != 0;
            var left = run.AmmoOf(element);
            var opacity = !given ? 0.15f : left == 0 ? 0.35f : 1f;
            var color = ElementColors.Of(element) * opacity;
            renderer.FillRect(box, theme.Panel * (given ? 1f : 0.4f));
            if (given && element == run.Selected)
            {
                renderer.DrawRectOutline(box, ElementColors.Of(element), 3);
            }

            BombArt.DrawBomb(renderer, element, new Vector2(box.Left + 38f, top + 44f), 1.25f, opacity);
            if (given)
            {
                DrawAmount(renderer, new Vector2(box.Left + 76f, top + 28f), left, left == 0 ? theme.Bad : theme.Text, 0.85f);
                if (!touch)
                {
                    renderer.DrawText(renderer.UiFont, (i + 1).ToString(CultureInfo.InvariantCulture), new Vector2(box.Right - 6f, top + 4f), theme.TextDim, TextAlign.Right, 0.45f);
                }
            }

            DrawFitted(renderer, text.Get($"element.{element}"), new Vector2(box.Center.X, top + 80f), color, 0.55f);
        }
    }

    private static void DrawCombinations(Renderer renderer, Localizer text, CampaignProgress campaign, bool touch)
    {
        var theme = renderer.Theme;
        var left = touch ? 8 : ArenaLayout.Bounds.Right + 10;
        var height = touch ? TouchPairHeight : PairHeight;
        var fit = height / PairHeight;
        for (var i = 0; i < BlastCatalog.Combinations.Count; i++)
        {
            var kind = BlastCatalog.Combinations[i];
            var isKnown = campaign.Discovered.Contains(kind);
            var top = ArenaLayout.Top + i * height;
            var box = new Rectangle(left, (int)top, ArenaLayout.Left - 18, (int)height - 10);
            renderer.FillRect(box, theme.Panel * (isKnown ? 1f : 0.6f));
            BombArt.DrawPair(renderer, kind, new Vector2(box.Center.X, top + 34f * fit), 1.15f * fit, isKnown ? 1f : 0.45f);
            var name = isKnown ? text.Get($"blast.{kind}") : "?";
            DrawFitted(renderer, name, new Vector2(box.Center.X, top + 60f * fit), isKnown ? ElementColors.Of(kind) : theme.TextDim, 0.5f);
        }
    }

    /// <summary>The stick, the bomb button in the color of the element, and the pause button.</summary>
    private static void DrawTouchControls(Renderer renderer, StageRun run, TouchStick stick)
    {
        var theme = renderer.Theme;
        var center = stick.IsHeld ? stick.Center : TouchLayout.StickHome;
        var knob = stick.IsHeld ? stick.Finger : TouchLayout.StickHome;
        renderer.FillCircle(center, TouchStick.Radius, theme.Text * (stick.IsHeld ? 0.16f : 0.08f));
        renderer.DrawRing(center, TouchStick.Radius, 3f, theme.Text * 0.35f);
        renderer.FillCircle(knob, 27f, theme.Text * (stick.IsHeld ? 0.5f : 0.3f));

        var color = ElementColors.Of(run.Selected);
        var strength = run.AmmoOf(run.Selected) == 0 ? 0.35f : 1f;
        renderer.FillCircle(TouchLayout.Bomb, TouchLayout.BombRadius, color * strength);
        renderer.FillCircle(TouchLayout.Bomb, TouchLayout.BombRadius - 5f, theme.Panel);
        BombArt.DrawBomb(renderer, run.Selected, TouchLayout.Bomb + new Vector2(0f, 4f), 2.1f, strength);

        renderer.FillCircle(TouchLayout.Pause, TouchLayout.PauseRadius, theme.Line);
        renderer.FillRect(TouchLayout.Pause.X - 10f, TouchLayout.Pause.Y - 11f, 7f, 22f, theme.Text);
        renderer.FillRect(TouchLayout.Pause.X + 3f, TouchLayout.Pause.Y - 11f, 7f, 22f, theme.Text);
    }

    private static void DrawFitted(Renderer renderer, string text, Vector2 position, Color color, float scale)
    {
        var width = renderer.MeasureWidth(renderer.UiFont, text);
        renderer.DrawText(renderer.UiFont, text, position, color, TextAlign.Center, MathF.Min(scale, PanelTextWidth / width));
    }
}
