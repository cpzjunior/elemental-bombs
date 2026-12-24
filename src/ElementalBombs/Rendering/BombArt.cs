using System;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Blasts;
using Microsoft.Xna.Framework;

namespace ElementalBombs.Rendering;

/// <summary>Bombs, element icons and explosions, made of circles, lines and rectangles.</summary>
public static class BombArt
{
    private static readonly Color Shell = new(62, 66, 96);
    private static readonly Color Ink = new(34, 34, 54);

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
                // A chubby flame: a round belly, a leaning tip and a lighter heart.
                pen.Ellipse(-1f, -3f, 5f, 8f, color, -0.35f);
                pen.Ellipse(2.5f, -5f, 3.4f, 7f, color, 0.25f);
                pen.Circle(0f, 3.5f, 8f, color);
                pen.Ellipse(0f, 5f, 4.4f, 5f, new Color(255, 232, 130));
                break;
            case Element.Ice:
                for (var i = 0; i < 3; i++)
                {
                    var angle = i * MathF.PI / 3f + MathF.PI / 2f;
                    var x = MathF.Cos(angle);
                    var y = MathF.Sin(angle);
                    pen.Stroke(-x * 10f, -y * 10f, x * 10f, y * 10f, 3f, color);
                    foreach (var side in new[] { -1f, 1f })
                    {
                        var branch = angle + side * 0.7f;
                        pen.Line(x * 6f, y * 6f, x * 6f + MathF.Cos(branch) * 4.5f, y * 6f + MathF.Sin(branch) * 4.5f, 2f, color);
                        pen.Line(-x * 6f, -y * 6f, -x * 6f - MathF.Cos(branch) * 4.5f, -y * 6f - MathF.Sin(branch) * 4.5f, 2f, color);
                    }
                }

                break;
            case Element.Electric:
                pen.Stroke(3.5f, -9.5f, -4.5f, 1f, 4.6f, color);
                pen.Stroke(-4.5f, 1f, 4.5f, -1f, 4f, color);
                pen.Stroke(4.5f, -1f, -3.5f, 9.5f, 4.6f, color);
                break;
            default:
                // Three gusts, each with a curl at the end.
                for (var i = 0; i < 3; i++)
                {
                    var y = -5f + i * 6f;
                    var length = i == 1 ? 8f : 4f;
                    pen.Stroke(-9f, y, length, y, 2.8f, color);
                    pen.Stroke(length, y, length + 3f, y - 2.5f, 2.8f, color);
                    pen.Stroke(length + 3f, y - 2.5f, length + 0.5f, y - 4.5f, 2.4f, color);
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
        var isNervous = bomb.FuseLeft < 0.8f || bomb.IsTriggered;
        var size = 1f + MathF.Sin(time * (isNervous ? 26f : 9f)) * 0.05f;
        if (bomb.IsTriggered)
        {
            renderer.FillCircle(center, 27f, ElementColors.Of(bomb.Kind) * 0.6f);
        }

        DrawBomb(renderer, bomb.Element, center, size, 1f, isNervous);

        // The spark: a small star that spins.
        var pen = new Pen(renderer, center, size, 1f);
        var glow = 1f + MathF.Sin(time * 40f) * 0.25f;
        pen.Circle(15f, -21f, 6.5f * glow, new Color(255, 190, 80) * 0.6f);
        pen.Sparkle(15f, -21f, 10f * glow, time * 6f, new Color(255, 246, 190));
    }

    /// <summary>A bomb of an element, without its spark (menus and panels).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="element">Which element.</param>
    /// <param name="center">Screen position.</param>
    /// <param name="scale">Size (1 is the size on the arena).</param>
    /// <param name="opacity">0 (invisible) to 1.</param>
    /// <param name="isNervous">True for the face of a bomb about to explode.</param>
    public static void DrawBomb(Renderer renderer, Element element, Vector2 center, float scale, float opacity = 1f, bool isNervous = false)
    {
        var pen = new Pen(renderer, center, scale, opacity);
        var color = ElementColors.Of(element);
        pen.Ellipse(0f, 21f, 17f, 5f, Color.Black * 0.22f);

        // Fuse and cap, behind the body.
        pen.Stroke(6f, -16f, 10f, -21f, 3.4f, new Color(214, 188, 148));
        pen.Stroke(10f, -21f, 15f, -21f, 3.4f, new Color(214, 188, 148));
        pen.RotatedRect(5.5f, -15.5f, 14f, 8f, 0.4f, Ink);
        pen.RotatedRect(5.5f, -15.5f, 10f, 4.5f, 0.4f, new Color(128, 134, 168));

        // Body: element rim, dark shell and a soft shine.
        pen.Ellipse(0f, 3f, 21.5f, 20f, color);
        pen.Ellipse(0f, 3f, 18.5f, 17f, Shell);
        pen.Ellipse(-10f, -6f, 4.5f, 2.6f, Color.White * 0.45f, -0.7f);

        DrawIcon(renderer, element, center + new Vector2(0f, -3.5f) * scale, 0.72f * scale, opacity);

        // The face sits low, so the icon keeps the place of honor.
        var eye = isNervous ? 3.6f : 3f;
        foreach (var side in new[] { -1f, 1f })
        {
            pen.Ellipse(side * 7.5f, 10f, eye, eye * 1.15f, Color.White);
            pen.Circle(side * 7.5f + (isNervous ? 0f : -side * 0.5f), 10.4f, isNervous ? 1.3f : 2f, Ink);
            pen.Ellipse(side * 12.2f, 13f, 2.2f, 1.4f, new Color(255, 140, 160) * 0.85f);
        }

        if (isNervous)
        {
            pen.Ellipse(0f, 14.6f, 2.4f, 2.8f, Color.White);
            pen.Ellipse(17f, -7f, 2.8f, 4.2f, new Color(150, 220, 255), 0.4f);
        }
        else
        {
            pen.Mouth(0f, 12.4f, 5f, 2.2f, 1.6f, Color.White);
        }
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

                // A dark line under the bright one: the marks must show on any floor.
                renderer.DrawLine(corner + new Vector2(x * 1.5f, 0f), corner - new Vector2(x * 13f, 0f), 6f, Ink * (opacity * 0.6f));
                renderer.DrawLine(corner + new Vector2(0f, y * 1.5f), corner - new Vector2(0f, y * 13f), 6f, Ink * (opacity * 0.6f));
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
        var light = Color.Lerp(color, Color.White, 0.55f);
        var profile = BlastCatalog.Get(blast.Kind);

        // It pops up in the first moments and shrinks at the end, like a balloon.
        var size = MathF.Min(1.08f, (1f - life) * 7f + 0.4f) * MathF.Min(1f, life * 3f);
        var pen = new Pen(renderer, center, size, MathF.Min(1f, life * 2.5f));

        // Every cell gets its own angle, always the same: chance inside Draw would flicker.
        var turn = (cell.X * 7 + cell.Y * 13) % 10 * 0.63f;
        pen.RoundedRect(-28f, -28f, 56f, 56f, 14f, color * 0.4f);

        if (profile.Burns)
        {
            DrawPuffs(pen, turn, color, Color.Lerp(color, new Color(255, 214, 110), 0.65f), new Color(255, 250, 214));
        }

        if (profile.Freezes)
        {
            pen.Circle(0f, 0f, 24f, light * 0.75f);
            for (var i = 0; i < 3; i++)
            {
                var angle = turn + i * MathF.PI / 3f;
                var x = MathF.Cos(angle) * 20f;
                var y = MathF.Sin(angle) * 20f;
                pen.Stroke(-x, -y, x, y, 8f, color);
                pen.Stroke(-x, -y, x, y, 4f, Color.White);
            }
        }

        if (profile.Shocks)
        {
            // Twice the same zigzag: a thick one in color and a thin white one inside.
            for (var pass = 0; pass < 2; pass++)
            {
                var previous = 0f;
                for (var i = 1; i <= 5; i++)
                {
                    var next = i == 5 ? 0f : MathF.Sin(turn * 3f + i * 2.4f + blast.SecondsLeft * 50f) * 15f;
                    pen.Stroke(-39f + i * 11f, previous, -28f + i * 11f, next, pass == 0 ? 9f : 4f, pass == 0 ? color : Color.White);
                    previous = next;
                }
            }

            pen.Sparkle(MathF.Cos(turn) * 17f, -17f, 8f, turn, light);
            pen.Sparkle(-MathF.Cos(turn) * 15f, 17f, 6f, -turn, light);
        }

        if (profile.Pushes || blast.Kind == BlastKind.Firestorm)
        {
            DrawGusts(pen, cell, blast.Origin, life, color, light);
        }

        if (blast.Kind == BlastKind.Thunderstorm)
        {
            // The bolt itself, from the bomb to whatever it struck.
            var origin = ArenaLayout.CenterOf(blast.Origin) + shake;
            renderer.DrawLine(origin, center, 8f, color * (0.6f * life));
            renderer.DrawLine(origin, center, 3f, Color.White * life);
        }
    }

    /// <summary>A fluffy cloud: a ring of balls, a lighter ball and a bright heart.</summary>
    private static void DrawPuffs(Pen pen, float turn, Color outside, Color inside, Color heart)
    {
        for (var i = 0; i < 6; i++)
        {
            var angle = turn + i * MathF.Tau / 6f;
            pen.Circle(MathF.Cos(angle) * 16f, MathF.Sin(angle) * 16f, i % 2 == 0 ? 13f : 11f, outside);
        }

        for (var i = 0; i < 5; i++)
        {
            var angle = turn + 0.5f + i * MathF.Tau / 5f;
            pen.Circle(MathF.Cos(angle) * 9f, MathF.Sin(angle) * 9f, 9f, inside);
        }

        pen.Circle(0f, 0f, 10f, heart);
    }

    /// <summary>Wind blowing away from the bomb: three soft lines and a little puff in front.</summary>
    private static void DrawGusts(Pen pen, Cell cell, Cell origin, float life, Color color, Color light)
    {
        if (cell == origin)
        {
            pen.Ring(0f, 0f, 10f + (1f - life) * 16f, 5f, light);
            return;
        }

        var away = Vector2.Normalize(new Vector2(cell.X - origin.X, cell.Y - origin.Y));
        var side = new Vector2(-away.Y, away.X);
        for (var i = -1; i <= 1; i++)
        {
            var start = side * (i * 14f) + away * ((1f - life) * 20f - (i == 0 ? 22f : 14f));
            var end = start + away * (i == 0 ? 28f : 18f);
            pen.Stroke(start.X, start.Y, end.X, end.Y, 7f, color);
            pen.Stroke(start.X, start.Y, end.X, end.Y, 3f, Color.White);
        }

        var puff = away * (6f + (1f - life) * 16f);
        pen.Circle(puff.X + side.X * 7f, puff.Y + side.Y * 7f, 5f, light);
        pen.Circle(puff.X - side.X * 7f, puff.Y - side.Y * 7f, 4f, light);
    }
}
