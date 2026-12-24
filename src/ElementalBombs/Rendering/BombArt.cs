using System;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Blasts;
using Microsoft.Xna.Framework;

namespace ElementalBombs.Rendering;

/// <summary>Bombs, element icons and explosions, made of circles, lines and rectangles.</summary>
public static class BombArt
{
    private static readonly Color Shell = new(38, 40, 54);

    /// <summary>The symbol of an element, about 24 units wide.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="element">Which element.</param>
    /// <param name="center">Screen position.</param>
    /// <param name="scale">Size (1 is about 24 pixels).</param>
    /// <param name="opacity">0 (invisible) to 1.</param>
    public static void DrawIcon(Renderer renderer, Element element, Vector2 center, float scale = 1f, float opacity = 1f)
    {
        var pen = new Pen(renderer, center, scale, opacity);
        var color = ElementColors.Of(element);
        switch (element)
        {
            case Element.Fire:
                // A drop with a leaning tip, and a lighter heart.
                pen.Circle(0f, 3f, 8f, color);
                pen.RotatedRect(-1.5f, -3f, 9f, 9f, 0.95f, color);
                pen.RotatedRect(2f, -7f, 5f, 8f, 0.35f, color);
                pen.Circle(0.5f, 5f, 4.4f, new Color(255, 226, 120));
                break;
            case Element.Ice:
                for (var i = 0; i < 3; i++)
                {
                    var angle = i * MathF.PI / 3f + MathF.PI / 2f;
                    var x = MathF.Cos(angle);
                    var y = MathF.Sin(angle);
                    pen.Line(-x * 11f, -y * 11f, x * 11f, y * 11f, 2.4f, color);
                    foreach (var side in new[] { -1f, 1f })
                    {
                        var branch = angle + side * 0.7f;
                        pen.Line(x * 6f, y * 6f, x * 6f + MathF.Cos(branch) * 4.5f, y * 6f + MathF.Sin(branch) * 4.5f, 1.8f, color);
                        pen.Line(-x * 6f, -y * 6f, -x * 6f - MathF.Cos(branch) * 4.5f, -y * 6f - MathF.Sin(branch) * 4.5f, 1.8f, color);
                    }
                }

                break;
            case Element.Electric:
                pen.Line(4f, -11f, -5f, 1.5f, 4.4f, color);
                pen.Line(-6f, 0.5f, 6f, -0.5f, 3.6f, color);
                pen.Line(5f, -1.5f, -4f, 11f, 4.4f, color);
                break;
            default:
                // Three gusts, each with a curl at the end.
                for (var i = 0; i < 3; i++)
                {
                    var y = -6f + i * 6f;
                    var length = i == 1 ? 9f : 5f;
                    pen.Line(-10f, y, length, y, 2.4f, color);
                    pen.Line(length, y, length + 3f, y - 2.5f, 2.4f, color);
                    pen.Line(length + 3f, y - 2.5f, length + 0.5f, y - 4.5f, 2f, color);
                }

                break;
        }
    }

    /// <summary>The symbol of any explosion: one icon, or the two elements side by side.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="kind">Which explosion.</param>
    /// <param name="center">Screen position.</param>
    /// <param name="scale">Size.</param>
    /// <param name="opacity">0 (invisible) to 1.</param>
    public static void DrawPair(Renderer renderer, BlastKind kind, Vector2 center, float scale = 1f, float opacity = 1f)
    {
        var (first, second) = BlastCatalog.PartsOf(kind);
        DrawIcon(renderer, first, center - new Vector2(17f * scale, 0f), scale, opacity);
        DrawIcon(renderer, second, center + new Vector2(17f * scale, 0f), scale, opacity);
    }

    /// <summary>A bomb on the floor; it swells faster as the fuse gets shorter.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="bomb">The bomb.</param>
    /// <param name="center">Screen position.</param>
    /// <param name="time">Seconds, for the animation.</param>
    public static void DrawBomb(Renderer renderer, Bomb bomb, Vector2 center, float time)
    {
        var hurry = bomb.FuseLeft < 0.8f || bomb.IsTriggered;
        var size = 1f + MathF.Sin(time * (hurry ? 26f : 9f)) * 0.06f;
        DrawBomb(renderer, bomb.Element, center, size);

        var spark = center + new Vector2(13f, -19f) * size;
        renderer.FillCircle(spark, 4f + MathF.Sin(time * 40f) * 1.5f, new Color(255, 236, 150));
        if (bomb.IsTriggered)
        {
            renderer.DrawRing(center, 24f, 3f, ElementColors.Of(bomb.Kind));
        }
    }

    /// <summary>A bomb of an element, without its spark (menus and panels).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="element">Which element.</param>
    /// <param name="center">Screen position.</param>
    /// <param name="scale">Size (1 is the size on the arena).</param>
    /// <param name="opacity">0 (invisible) to 1.</param>
    public static void DrawBomb(Renderer renderer, Element element, Vector2 center, float scale, float opacity = 1f)
    {
        var pen = new Pen(renderer, center, scale, opacity);
        pen.Circle(2f, 5f, 19f, Color.Black * 0.3f);
        pen.Line(6f, -13f, 13f, -19f, 3f, new Color(190, 168, 130));
        pen.RotatedRect(6f, -14f, 11f, 7f, 0.75f, new Color(96, 100, 122));
        pen.Circle(0f, 1f, 19f, ElementColors.Of(element));
        pen.Circle(0f, 1f, 16.5f, Shell);
        pen.Circle(-7f, -7f, 3f, Color.White * 0.25f);
        DrawIcon(renderer, element, center + new Vector2(0f, 1f) * scale, 0.85f * scale, opacity);
    }

    /// <summary>A mark on a cell that a bomb is about to reach.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="cell">The cell.</param>
    /// <param name="kind">Which explosion.</param>
    /// <param name="opacity">0 (invisible) to 1.</param>
    public static void DrawPreview(Renderer renderer, Cell cell, BlastKind kind, float opacity)
    {
        var center = ArenaLayout.CenterOf(cell);
        const float half = ArenaLayout.CellSize / 2f - 5f;
        var color = ElementColors.Of(kind) * opacity;
        foreach (var x in new[] { -1f, 1f })
        {
            foreach (var y in new[] { -1f, 1f })
            {
                var corner = center + new Vector2(x, y) * half;
                renderer.DrawLine(corner, corner - new Vector2(x * 11f, 0f), 3f, color);
                renderer.DrawLine(corner, corner - new Vector2(0f, y * 11f), 3f, color);
            }
        }
    }

    /// <summary>An explosion on one cell.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="blast">The explosion.</param>
    /// <param name="cell">One of its cells.</param>
    /// <param name="shake">Screen shake.</param>
    public static void DrawBlast(Renderer renderer, ActiveBlast blast, Cell cell, Vector2 shake)
    {
        var center = ArenaLayout.CenterOf(cell) + shake;
        var life = Math.Clamp(blast.SecondsLeft / blast.Duration, 0f, 1f);
        var color = ElementColors.Of(blast.Kind);
        var profile = BlastCatalog.Get(blast.Kind);

        // Every cell gets its own angle, always the same: chance inside Draw would flicker.
        var turn = (cell.X * 7 + cell.Y * 13) % 10 * 0.63f;
        const float size = ArenaLayout.CellSize;
        renderer.FillRect(center.X - size / 2f, center.Y - size / 2f, size, size, color * (0.35f * life));

        if (profile.Burns)
        {
            renderer.FillCircle(center, size * 0.5f * (0.5f + life * 0.5f), color * (0.85f * life));
            renderer.FillCircle(center, size * 0.32f * life, new Color(255, 236, 160) * life);
        }

        if (profile.Freezes)
        {
            for (var i = 0; i < 3; i++)
            {
                var angle = turn + i * MathF.PI / 3f;
                var arm = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * size * 0.46f;
                renderer.DrawLine(center - arm, center + arm, 4f * life + 1f, Color.Lerp(color, Color.White, 0.4f) * life);
            }
        }

        if (profile.Shocks)
        {
            var previous = center + new Vector2(-size / 2f, 0f);
            for (var i = 1; i <= 5; i++)
            {
                var jump = MathF.Sin(turn * 3f + i * 2.4f + blast.SecondsLeft * 50f) * 14f;
                var next = center + new Vector2(-size / 2f + i * size / 5f, i == 5 ? 0f : jump);
                renderer.DrawLine(previous, next, 4f, Color.Lerp(color, Color.White, 0.5f) * life);
                previous = next;
            }
        }

        if (profile.Pushes || blast.Kind == BlastKind.Firestorm)
        {
            var away = cell == blast.Origin ? Vector2.Zero : Vector2.Normalize(center - shake - ArenaLayout.CenterOf(blast.Origin));
            var side = new Vector2(-away.Y, away.X);
            for (var i = -1; i <= 1; i++)
            {
                var start = center + side * (i * 14f) + away * ((1f - life) * 26f - 18f);
                renderer.DrawLine(start, start + away * 26f, 3.5f, Color.Lerp(color, Color.White, 0.4f) * life);
            }
        }

        if (blast.Kind == BlastKind.Thunderstorm)
        {
            // The bolt itself, from the bomb to whatever it struck.
            renderer.DrawLine(ArenaLayout.CenterOf(blast.Origin) + shake, center, 3f, Color.White * (0.7f * life));
        }
    }
}
