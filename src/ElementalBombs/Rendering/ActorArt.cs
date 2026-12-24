using System;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Enemies;
using Microsoft.Xna.Framework;

namespace ElementalBombs.Rendering;

/// <summary>The bomber and the enemies.</summary>
public static class ActorArt
{
    /// <summary>Draws the bomber: a small alchemist with goggles and a scarf.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Screen position.</param>
    /// <param name="facing">Where they look.</param>
    /// <param name="time">Seconds, for the animation.</param>
    /// <param name="isMoving">True to swing the feet.</param>
    /// <param name="scarf">Color of the scarf: the selected element.</param>
    /// <param name="scale">Size (1 is the size on the arena).</param>
    /// <param name="opacity">0 (invisible) to 1.</param>
    public static void DrawPlayer(Renderer renderer, Vector2 center, Direction facing, float time, bool isMoving, Color scarf, float scale = 1f, float opacity = 1f)
    {
        var pen = new Pen(renderer, center, scale, opacity);
        var swing = isMoving ? MathF.Sin(time * 16f) * 4f : 0f;
        var look = Directions.VectorOf(facing);
        var coat = new Color(238, 236, 226);

        pen.Circle(0f, 20f, 13f, Color.Black * 0.22f);
        pen.Circle(-6f, 19f + swing * 0.5f, 5f, new Color(70, 52, 48));
        pen.Circle(6f, 19f - swing * 0.5f, 5f, new Color(70, 52, 48));
        pen.Circle(0f, 9f, 12f, coat);
        pen.Rect(-1f, 4f, 2f, 15f, new Color(186, 182, 170));
        pen.Rect(-10f, -2f, 20f, 6f, scarf);
        pen.Line(-look.X * 8f, 2f, -look.X * 17f - 2f, 6f + MathF.Sin(time * 8f) * 3f, 5f, scarf);

        // Head: hair behind, face, then the goggles on the side they look at.
        pen.Circle(0f, -10f, 14f, new Color(92, 58, 44));
        if (facing != Direction.Up)
        {
            pen.Circle(look.X * 3f, -7f, 11f, new Color(250, 212, 176));
            foreach (var side in new[] { -1f, 1f })
            {
                var x = side * 5.5f + look.X * 4f;
                pen.Circle(x, -9f, 5f, new Color(60, 64, 82));
                pen.Circle(x, -9f, 3.4f, new Color(150, 230, 240));
            }
        }
        else
        {
            pen.Rect(-13f, -12f, 26f, 4f, new Color(60, 64, 82));
        }

        pen.Circle(-5f, -21f, 4f, new Color(92, 58, 44));
        pen.Circle(3f, -23f, 4.5f, new Color(92, 58, 44));
    }

    /// <summary>Draws an enemy of a run, with its ice or its stun.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="enemy">The enemy.</param>
    /// <param name="center">Screen position.</param>
    /// <param name="time">Seconds, for the animation.</param>
    public static void DrawEnemy(Renderer renderer, Enemy enemy, Vector2 center, float time)
    {
        var isHeld = enemy.IsFrozen || enemy.StunLeft > 0f;

        // About to thaw: it trembles, so the player knows it is time to leave.
        if (enemy.IsFrozen && enemy.FrozenLeft < 1.2f)
        {
            center.X += MathF.Sin(time * 60f) * 2f;
        }

        DrawEnemy(renderer, enemy.Kind, center, enemy.Facing, isHeld ? 0f : time, enemy.IsExcited && !isHeld, enemy.IsFrozen);
        if (enemy.IsFrozen)
        {
            renderer.FillRect(center.X - 23f, center.Y - 25f, 46f, 48f, new Color(150, 220, 255) * 0.42f);
            renderer.DrawLine(center + new Vector2(-14f, 4f), center + new Vector2(2f, -16f), 4f, Color.White * 0.75f);
            renderer.DrawRectOutline(new Rectangle((int)center.X - 23, (int)center.Y - 25, 46, 48), new Color(210, 242, 255), 2);
        }
        else if (enemy.StunLeft > 0f)
        {
            for (var i = 0; i < 3; i++)
            {
                var angle = time * 6f + i * MathF.Tau / 3f;
                renderer.FillCircle(center + new Vector2(MathF.Cos(angle) * 18f, -26f + MathF.Sin(angle) * 5f), 3.5f, new Color(255, 230, 96));
            }
        }
    }

    /// <summary>Draws an enemy (also used by the help of the stages and the menus).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="kind">Which enemy.</param>
    /// <param name="center">Screen position.</param>
    /// <param name="facing">Where it looks.</param>
    /// <param name="time">Seconds, for the animation.</param>
    /// <param name="isExcited">True while it goes after the player.</param>
    /// <param name="isFrozen">True for a blue tint.</param>
    /// <param name="opacity">0 (invisible) to 1.</param>
    public static void DrawEnemy(Renderer renderer, EnemyKind kind, Vector2 center, Direction facing, float time, bool isExcited = false, bool isFrozen = false, float opacity = 1f)
    {
        var pen = new Pen(renderer, center, 1f, opacity) { Tint = new Color(150, 214, 255), TintAmount = isFrozen ? 0.55f : 0f };
        var look = Directions.VectorOf(facing);
        var bounce = MathF.Sin(time * 7f);
        pen.Circle(0f, 20f, 15f, Color.Black * 0.22f);
        switch (kind)
        {
            case EnemyKind.Wanderer:
                // A round slime that squashes as it goes.
                pen.Circle(-7f, 8f - bounce, 13f, new Color(104, 186, 92));
                pen.Circle(7f, 8f - bounce, 13f, new Color(104, 186, 92));
                pen.Circle(0f, -2f + bounce * 1.5f, 16f, new Color(124, 210, 108));
                pen.Circle(-6f, -9f + bounce, 4f, new Color(190, 244, 170));
                Eyes(pen, look, 0f, 6f, isExcited);
                break;
            case EnemyKind.Hunter:
                // A purple hound of a creature: ears, narrow eyes.
                pen.RotatedRect(-11f, -17f, 9f, 16f, -0.5f, new Color(112, 62, 140));
                pen.RotatedRect(11f, -17f, 9f, 16f, 0.5f, new Color(112, 62, 140));
                pen.Circle(0f, 7f, 16f, new Color(128, 74, 158));
                pen.Circle(0f, -4f + bounce, 15f, new Color(150, 92, 184));
                pen.Circle(look.X * 7f, 4f + bounce, 6f, new Color(190, 142, 214));
                Eyes(pen, look, -5f + bounce, 6f, isExcited);
                pen.Line(-12f, -13f + bounce, -3f, -9f + bounce, 3f, new Color(84, 42, 110));
                pen.Line(12f, -13f + bounce, 3f, -9f + bounce, 3f, new Color(84, 42, 110));
                break;
            case EnemyKind.Ember:
                for (var i = 0; i < 3; i++)
                {
                    var flicker = MathF.Sin(time * 12f + i * 2f) * 3f;
                    pen.Circle(-9f + i * 9f + flicker, -15f - (i == 1 ? 7f : 0f), 6.5f, new Color(255, 150, 56));
                }

                pen.Circle(0f, 2f, 18f, new Color(236, 74, 36));
                pen.Circle(0f, 4f, 13f, new Color(255, 138, 48));
                Eyes(pen, look, 1f, 6f, isExcited);
                break;
            default:
                // A walking safe: plates, bolts and a slit for the eyes.
                pen.Rect(-13f, 14f + bounce, 9f, 8f, new Color(62, 68, 84));
                pen.Rect(4f, 14f - bounce, 9f, 8f, new Color(62, 68, 84));
                pen.Rect(-20f, -19f, 40f, 36f, new Color(88, 98, 118));
                pen.Rect(-17f, -16f, 34f, 30f, new Color(150, 162, 184));
                pen.Rect(-15f, -9f, 30f, 11f, new Color(34, 38, 52));
                pen.Circle(-7f + look.X * 4f, -3.5f, 3.5f, isExcited ? new Color(255, 92, 80) : new Color(255, 214, 96));
                pen.Circle(7f + look.X * 4f, -3.5f, 3.5f, isExcited ? new Color(255, 92, 80) : new Color(255, 214, 96));
                foreach (var x in new[] { -13f, 13f })
                {
                    pen.Circle(x, -13f, 2f, new Color(88, 98, 118));
                    pen.Circle(x, 9f, 2f, new Color(88, 98, 118));
                }

                break;
        }
    }

    private static void Eyes(Pen pen, System.Numerics.Vector2 look, float y, float apart, bool isExcited)
    {
        foreach (var side in new[] { -1f, 1f })
        {
            pen.Circle(side * apart, y, 5f, Color.White);
            pen.Circle(side * apart + look.X * 2f, y + look.Y * 2f, 2.6f, isExcited ? new Color(210, 30, 40) : new Color(30, 30, 40));
        }
    }
}
