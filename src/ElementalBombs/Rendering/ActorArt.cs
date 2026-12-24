using System;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Enemies;
using Microsoft.Xna.Framework;

namespace ElementalBombs.Rendering;

/// <summary>What the face of an enemy shows.</summary>
public enum Mood
{
    /// <summary>Minding its own business.</summary>
    Calm,

    /// <summary>Going after the player.</summary>
    Excited,

    /// <summary>Frozen in the middle of a surprise.</summary>
    Shocked,

    /// <summary>Stunned or blown away by the wind.</summary>
    Dizzy,
}

/// <summary>
/// The bomber and the enemies. They share a recipe: a big round body, a soft dark outline, large
/// eyes with a glint, set low and wide apart, and pink cheeks.
/// </summary>
public static class ActorArt
{
    private static readonly Color Ink = new(58, 44, 66);
    private static readonly Color Cheek = new(255, 138, 150);

    /// <summary>Draws the bomber: a small alchemist with goggles and a scarf.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Screen position.</param>
    /// <param name="facing">Where they look.</param>
    /// <param name="time">Seconds, for the animation.</param>
    /// <param name="isMoving">True to swing hands and feet.</param>
    /// <param name="scarf">Color of the scarf: the selected element.</param>
    /// <param name="scale">Size (1 is the size on the arena).</param>
    /// <param name="opacity">0 (invisible) to 1.</param>
    public static void DrawPlayer(Renderer renderer, Vector2 center, Direction facing, float time, bool isMoving, Color scarf, float scale = 1f, float opacity = 1f)
    {
        var pen = new Pen(renderer, center, scale, opacity);
        var swing = isMoving ? MathF.Sin(time * 16f) : 0f;
        var hop = isMoving ? -MathF.Abs(swing) * 2f : MathF.Sin(time * 3f) * 0.6f;
        var look = Directions.VectorOf(facing);
        var isBack = facing == Direction.Up;
        var coat = new Color(255, 250, 238);
        var hair = new Color(150, 92, 66);
        var skin = new Color(255, 220, 190);

        pen.Ellipse(0f, 23f, 14f, 4.5f, Color.Black * 0.22f);

        // Feet, body and hands: small, so the head does the talking.
        foreach (var side in new[] { -1f, 1f })
        {
            pen.Ellipse(side * 5.5f, 21f + MathF.Min(0f, side * swing * 4f), 5.4f, 3.8f, Ink);
        }

        pen.Ellipse(0f, 12f + hop, 12f, 10.5f, Ink);
        pen.Ellipse(0f, 12f + hop, 10f, 8.6f, coat);
        if (!isBack)
        {
            pen.Circle(look.X * 3f, 14f + hop, 1.3f, Ink);
        }

        foreach (var side in new[] { -1f, 1f })
        {
            var y = 13f + hop + side * swing * 3f;
            pen.Circle(side * 12f, y, 4.8f, Ink);
            pen.Circle(side * 12f, y, 3.2f, skin);
        }

        // The end of the scarf flies behind.
        var flutter = MathF.Sin(time * 8f) * 2f;
        pen.Stroke(-look.X * 6f - 3f, 5f + hop, -look.X * 14f - 8f, 9f + hop + flutter, 5.5f, Color.Lerp(scarf, Ink, 0.2f));

        // Head.
        var head = -8f + hop;
        pen.Ellipse(-6f, head - 18f, 4f, 6f, Ink, -0.5f);
        pen.Ellipse(4f, head - 19f, 4.4f, 7f, Ink, 0.45f);
        pen.Ellipse(0f, head, 20f, 18f, Ink);
        pen.Ellipse(-6f, head - 17f, 2.4f, 5f, hair, -0.5f);
        pen.Ellipse(4f, head - 18f, 2.8f, 6f, hair, 0.45f);
        pen.Ellipse(0f, head, 18f, 16f, hair);
        if (!isBack)
        {
            pen.Ellipse(look.X * 2.5f, head + 4f, 15f, 11.6f, skin);

            // Fringe over the forehead.
            pen.Ellipse(-7f + look.X * 2f, head - 5f, 8f, 4.6f, hair, -0.25f);
            pen.Ellipse(6f + look.X * 2f, head - 5.5f, 9f, 4.4f, hair, 0.2f);
            DrawPlayerFace(pen, look, head + 4.5f, time, isMoving);
        }

        // Goggles pushed up on the hair.
        pen.RoundedRect(-18f, head - 11.5f, 36f, 4f, 2f, Ink);
        if (!isBack)
        {
            foreach (var side in new[] { -1f, 1f })
            {
                var x = side * 6.5f + look.X * 4f;
                pen.Circle(x, head - 10f, 5.8f, Ink);
                pen.Circle(x, head - 10f, 4f, new Color(130, 224, 240));
                pen.Circle(x - 1.3f, head - 11.4f, 1.3f, Color.White);
            }
        }

        pen.RoundedRect(-11f, 4.5f + hop, 22f, 6.5f, 3.2f, scarf);
    }

    /// <summary>Draws an enemy of a run, with its ice or its stun.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="enemy">The enemy.</param>
    /// <param name="center">Screen position.</param>
    /// <param name="time">Seconds, for the animation.</param>
    public static void DrawEnemy(Renderer renderer, Enemy enemy, Vector2 center, float time)
    {
        // About to thaw: it trembles, so the player knows it is time to leave.
        if (enemy.IsFrozen && enemy.FrozenLeft < 1.2f)
        {
            center.X += MathF.Sin(time * 60f) * 2f;
        }

        var mood = enemy.IsFrozen ? Mood.Shocked
            : enemy.StunLeft > 0f || enemy.IsSliding ? Mood.Dizzy
            : enemy.IsExcited ? Mood.Excited
            : Mood.Calm;
        DrawEnemy(renderer, enemy.Kind, center, enemy.Facing, time, mood);

        var pen = new Pen(renderer, center, 1f, 1f);
        if (mood == Mood.Shocked)
        {
            pen.RoundedRect(-26f, -28f, 52f, 54f, 11f, new Color(224, 248, 255) * 0.3f);
            pen.RoundedRect(-24f, -26f, 48f, 50f, 9f, new Color(120, 206, 255) * 0.2f);
            pen.Stroke(-17f, -8f, -9f, -19f, 4f, Color.White * 0.9f);
            pen.Stroke(-17f, 1f, -15f, -2f, 3.4f, Color.White * 0.9f);
        }
        else if (mood == Mood.Dizzy)
        {
            for (var i = 0; i < 3; i++)
            {
                var angle = time * 6f + i * MathF.Tau / 3f;
                pen.Sparkle(MathF.Cos(angle) * 19f, -25f + MathF.Sin(angle) * 5f, 10f, angle, new Color(255, 236, 120));
            }
        }
    }

    /// <summary>Draws an enemy (also used by the help of the stages and the menus).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="kind">Which enemy.</param>
    /// <param name="center">Screen position.</param>
    /// <param name="facing">Where it looks.</param>
    /// <param name="time">Seconds, for the animation.</param>
    /// <param name="mood">What its face shows.</param>
    /// <param name="opacity">0 (invisible) to 1.</param>
    public static void DrawEnemy(Renderer renderer, EnemyKind kind, Vector2 center, Direction facing, float time, Mood mood = Mood.Calm, float opacity = 1f)
    {
        var isFrozen = mood == Mood.Shocked;
        var pen = new Pen(renderer, center, 1f, opacity) { Tint = new Color(150, 214, 255), TintAmount = isFrozen ? 0.28f : 0f };
        var look = mood is Mood.Shocked or Mood.Dizzy ? Vector2.Zero : (Vector2)Directions.VectorOf(facing);
        var clock = isFrozen ? 0f : time;
        pen.Ellipse(0f, 22f, 17f, 5f, Color.Black * 0.2f);
        switch (kind)
        {
            case EnemyKind.Wanderer:
                DrawJelly(pen, look, clock, mood);
                break;
            case EnemyKind.Hunter:
                DrawHound(pen, look, clock, mood);
                break;
            case EnemyKind.Ember:
                DrawEmber(pen, look, clock, mood);
                break;
            default:
                DrawRobot(pen, look, clock, mood);
                break;
        }
    }

    /// <summary>A smiling jelly with a sprout, squashing as it goes.</summary>
    private static void DrawJelly(Pen pen, Vector2 look, float time, Mood mood)
    {
        var squash = MathF.Sin(time * 7f);
        var wide = 20f + squash * 1.2f;
        var top = 4f + squash;
        var leaf = new Color(86, 178, 92);
        var body = new Color(156, 230, 122);

        pen.Stroke(0f, top - 15f, 0f, top - 21f, 3f, Ink);
        pen.Ellipse(-5f, top - 23f, 6.4f, 4.2f, Ink, 0.4f);
        pen.Ellipse(5f, top - 24f, 6.4f, 4.2f, Ink, -0.4f);
        pen.Ellipse(-5f, top - 23f, 4.6f, 2.4f, leaf, 0.4f);
        pen.Ellipse(5f, top - 24f, 4.6f, 2.4f, leaf, -0.4f);

        pen.Ellipse(0f, top, wide, 17f, Ink);
        pen.RoundedRect(-wide, top, wide * 2f, 22f - top, 9f, Ink);
        pen.Ellipse(0f, top, wide - 2f, 15f, body);
        pen.RoundedRect(-wide + 2f, top, wide * 2f - 4f, 20f - top, 7.5f, body);
        pen.Ellipse(-9f, top - 8f, 5f, 3f, Color.White * 0.7f, -0.6f);

        Face(pen, look, top + 4f, 8.5f, 1f, mood);
    }

    /// <summary>A grumpy creature with long ears that flap.</summary>
    private static void DrawHound(Pen pen, Vector2 look, float time, Mood mood)
    {
        var bounce = MathF.Sin(time * 8f);
        var fur = new Color(178, 132, 226);
        var light = new Color(236, 214, 250);
        var isUp = mood is Mood.Excited or Mood.Shocked;

        // Ears down when calm, up when it has noticed something.
        foreach (var side in new[] { -1f, 1f })
        {
            var angle = side * (isUp ? 0.35f : 1f + bounce * 0.08f);
            var x = side * (isUp ? 11f : 17f);
            var y = isUp ? -16f : -8f;
            pen.Ellipse(x, y, 6.6f, 13f, Ink, angle);
            pen.Ellipse(x, y, 4.6f, 11f, fur, angle);
            pen.Ellipse(x, y, 2.4f, 7.5f, new Color(255, 176, 206), angle);
            pen.Ellipse(side * 7f, 20f - MathF.Max(0f, side * bounce) * 2f, 6f, 4f, Ink);
        }

        pen.Ellipse(0f, 5f + bounce * 0.6f, 19.5f, 16.5f, Ink);
        pen.Ellipse(0f, 5f + bounce * 0.6f, 17.5f, 14.5f, fur);
        pen.Ellipse(look.X * 4f, 12f + bounce * 0.6f, 9f, 6f, light);
        Face(pen, look, 4f + bounce * 0.6f, 8f, 1f, mood, isGrumpy: true);
        if (mood is Mood.Calm or Mood.Excited)
        {
            pen.Ellipse(look.X * 5f, 8f + bounce * 0.6f, 2.6f, 1.8f, Ink);
        }
    }

    /// <summary>A little flame with a temper.</summary>
    private static void DrawEmber(Pen pen, Vector2 look, float time, Mood mood)
    {
        var sway = MathF.Sin(time * 9f) * 0.12f;
        var grow = mood == Mood.Excited ? 1.15f : 1f;
        var outside = new Color(255, 112, 76);
        for (var pass = 0; pass < 2; pass++)
        {
            // The same shapes twice: larger and dark for the outline, then the color.
            var line = pass == 0 ? 2f : 0f;
            var color = pass == 0 ? new Color(170, 48, 62) : outside;
            pen.Ellipse(-11f, -8f, 5f + line, 10f * grow + line, color, -0.35f + sway);
            pen.Ellipse(11f, -8f, 5f + line, 10f * grow + line, color, 0.35f + sway);
            pen.Ellipse(1f, -13f, 7f + line, 14f * grow + line, color, 0.12f + sway);
            pen.Ellipse(0f, 5f, 17.5f + line, 15.5f + line, color);
        }

        pen.Ellipse(1f, -8f, 4.6f, 10f * grow, new Color(255, 178, 84), 0.12f + sway);
        pen.Ellipse(0f, 7f, 14f, 12f, new Color(255, 178, 84));
        pen.Ellipse(0f, 11f, 9f, 7f, new Color(255, 226, 138));
        Face(pen, look, 4f, 7.5f, 1f, mood, isGrumpy: true);
    }

    /// <summary>A tubby robot with a lamp on its head.</summary>
    private static void DrawRobot(Pen pen, Vector2 look, float time, Mood mood)
    {
        var step = MathF.Sin(time * 6f);
        var steel = new Color(188, 202, 226);
        var shade = new Color(140, 154, 188);
        var lamp = mood == Mood.Excited ? new Color(255, 98, 98) : new Color(255, 214, 104);

        pen.Stroke(0f, -17f, 0f, -23f, 3f, Ink);
        pen.Circle(0f, -24f, 5f, Ink);
        pen.Circle(0f, -24f, 3.4f, lamp);
        foreach (var side in new[] { -1f, 1f })
        {
            pen.RoundedRect(side * 8f - 6f, 15f - MathF.Max(0f, side * step) * 2f, 12f, 8f, 3.5f, Ink);
            pen.Ellipse(side * 21f, 6f + side * step * 2f, 5f, 6.4f, Ink);
            pen.Ellipse(side * 21f, 6f + side * step * 2f, 3.2f, 4.6f, shade);
        }

        pen.RoundedRect(-20f, -19f, 40f, 38f, 13f, Ink);
        pen.RoundedRect(-18f, -17f, 36f, 34f, 11f, shade);
        pen.RoundedRect(-18f, -17f, 36f, 29f, 11f, steel);
        pen.RoundedRect(-12f, -15f, 13f, 3.4f, 1.7f, Color.White * 0.9f);

        // The face is a dark screen, so its eyes glow instead of having pupils.
        pen.RoundedRect(-15f, -9f, 30f, 17f, 7f, new Color(50, 52, 84));
        DrawScreenFace(pen, look, mood, lamp);
        foreach (var side in new[] { -1f, 1f })
        {
            pen.Circle(side * 13f, 12f, 1.7f, Ink);
        }
    }

    private static void DrawScreenFace(Pen pen, Vector2 look, Mood mood, Color light)
    {
        foreach (var side in new[] { -1f, 1f })
        {
            var x = side * 6.5f + look.X * 2.5f;
            var y = -2f + look.Y * 1.5f;
            switch (mood)
            {
                case Mood.Dizzy:
                    pen.Stroke(x - 2.5f, y - 2.5f, x + 2.5f, y + 2.5f, 2f, light);
                    pen.Stroke(x - 2.5f, y + 2.5f, x + 2.5f, y - 2.5f, 2f, light);
                    break;
                case Mood.Excited:
                    pen.Ellipse(x, y, 3.4f, 4f, light);
                    pen.Stroke(x - side * 3.5f, y - 2.4f, x + side * 3.5f, y - 5f, 3f, new Color(50, 52, 84));
                    break;
                default:
                    pen.Ellipse(x, y, mood == Mood.Shocked ? 4.2f : 3.2f, mood == Mood.Shocked ? 4.6f : 4.2f, light);
                    pen.Circle(x - 1f, y - 1.4f, 1.2f, Color.White);
                    break;
            }
        }

        if (mood == Mood.Shocked)
        {
            pen.Circle(0f, 4.5f, 1.8f, light);
        }
        else
        {
            pen.Mouth(look.X * 2.5f, 3.8f, 5f, mood == Mood.Excited ? -1.6f : 1.6f, 1.6f, light);
        }
    }

    private static void DrawPlayerFace(Pen pen, Vector2 look, float y, float time, bool isMoving)
    {
        // A blink now and then keeps them alive while the player thinks.
        var isBlinking = !isMoving && time % 3.4f > 3.26f;
        foreach (var side in new[] { -1f, 1f })
        {
            var x = side * 6.6f + look.X * 5f;
            if (isBlinking)
            {
                pen.Mouth(x, y, 6f, 1.8f, 1.8f, Ink);
            }
            else
            {
                pen.Ellipse(x, y, 3.4f, 4.8f, Ink);
                pen.Circle(x - 1f, y - 1.8f, 1.5f, Color.White);
                pen.Circle(x + 1.1f, y + 2f, 0.8f, Color.White * 0.8f);
            }

            pen.Ellipse(side * 10.6f + look.X * 3.4f, y + 5f, 2.8f, 1.7f, Cheek * 0.8f);
        }

        pen.Mouth(look.X * 5f, y + 4.4f, 4.6f, 2f, 1.5f, new Color(170, 78, 78));
    }

    /// <summary>The face the soft enemies share; the mood changes eyes, brows and mouth.</summary>
    /// <param name="pen">Pen of the character.</param>
    /// <param name="look">Where it looks.</param>
    /// <param name="y">Height of the eyes.</param>
    /// <param name="apart">Distance from the middle to each eye.</param>
    /// <param name="size">Size of the eyes.</param>
    /// <param name="mood">What it shows.</param>
    /// <param name="isGrumpy">True to frown even when calm.</param>
    private static void Face(Pen pen, Vector2 look, float y, float apart, float size, Mood mood, bool isGrumpy = false)
    {
        foreach (var side in new[] { -1f, 1f })
        {
            var x = side * apart + look.X * 3f;
            var eyeY = y + look.Y * 1.5f;
            switch (mood)
            {
                case Mood.Dizzy:
                    pen.Circle(x, eyeY, 5f * size, Color.White);
                    pen.Ring(x, eyeY, 3.4f * size, 1.4f, Ink);
                    pen.Circle(x, eyeY, 1.4f * size, Ink);
                    break;
                case Mood.Shocked:
                    pen.Ellipse(x, eyeY, 5.4f * size, 6.2f * size, Color.White);
                    pen.Circle(x, eyeY, 1.8f * size, Ink);
                    break;
                default:
                    pen.Ellipse(x, eyeY, 4.8f * size, 5.6f * size, Color.White);
                    pen.Ellipse(x + look.X * 1.2f, eyeY + 0.6f + look.Y, 3.2f * size, 4f * size, Ink);
                    pen.Circle(x + look.X * 1.2f - 1f, eyeY - 1.2f + look.Y, 1.4f * size, Color.White);
                    break;
            }

            if (mood == Mood.Excited || (isGrumpy && mood == Mood.Calm))
            {
                var tilt = mood == Mood.Excited ? 2.4f : 1.4f;
                pen.Stroke(x - side * 4.4f, eyeY - 4.6f + tilt, x + side * 4.4f, eyeY - 5.2f - tilt, 2.4f, Ink);
            }

            pen.Ellipse(side * (apart + 4.6f) + look.X * 2f, y + 6.4f, 2.8f, 1.7f, Cheek * 0.85f);
        }

        var mouthX = look.X * 3f;
        switch (mood)
        {
            case Mood.Calm:
                pen.Mouth(mouthX, y + (isGrumpy ? 8.6f : 5.4f), 6f, isGrumpy ? -1.8f : 3f, 1.7f, Ink);
                break;
            case Mood.Excited:
                pen.Ellipse(mouthX, y + 8f, 3.8f, 2.8f, Ink);
                pen.Ellipse(mouthX, y + 9.2f, 2.2f, 1.3f, Cheek);
                break;
            case Mood.Shocked:
                pen.Ellipse(mouthX, y + 8f, 2.4f, 3f, Ink);
                break;
            default:
                pen.Mouth(mouthX - 2.4f, y + 7f, 4.8f, 1.8f, 1.6f, Ink);
                pen.Mouth(mouthX + 2.4f, y + 7f, 4.8f, -1.8f, 1.6f, Ink);
                break;
        }
    }
}
