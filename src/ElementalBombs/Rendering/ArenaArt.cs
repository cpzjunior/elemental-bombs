using System;
using ElementalBombs.Core;
using ElementalBombs.Core.Arena;
using Microsoft.Xna.Framework;

namespace ElementalBombs.Rendering;

/// <summary>Colors of the building a stage takes place in.</summary>
/// <param name="FloorA">Floor tiles.</param>
/// <param name="FloorB">Every second floor tile.</param>
/// <param name="Wall">Top of the walls.</param>
/// <param name="WallSide">Front of the walls.</param>
public sealed record ArenaPalette(Color FloorA, Color FloorB, Color Wall, Color WallSide)
{
    private static readonly ArenaPalette[] All =
    {
        new(new Color(118, 168, 160), new Color(108, 158, 151), new Color(250, 194, 150), new Color(204, 134, 110)),
        new(new Color(128, 146, 200), new Color(118, 136, 191), new Color(204, 226, 250), new Color(140, 168, 216)),
        new(new Color(170, 134, 176), new Color(160, 124, 167), new Color(248, 198, 194), new Color(204, 136, 154)),
    };

    /// <summary>Palette of a part of the campaign (four stages each).</summary>
    /// <param name="stageIndex">Position of the stage, from 0.</param>
    public static ArenaPalette ForStage(int stageIndex) => All[stageIndex / 4 % All.Length];
}

/// <summary>Draws the floor, the blocks and what lingers on them (steam and burning oil).</summary>
public static class ArenaArt
{
    private const float Size = ArenaLayout.CellSize;

    private static readonly Color Water = new(74, 156, 224);
    private static readonly Color Ice = new(200, 238, 252);
    private static readonly Color Metal = new(172, 184, 208);
    private static readonly Color Ink = new(62, 54, 78);

    /// <summary>Draws every floor tile, the exit and the start.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="run">The run.</param>
    /// <param name="palette">Colors of the building.</param>
    /// <param name="time">Seconds, for the animation.</param>
    /// <param name="shake">Screen shake.</param>
    public static void DrawFloor(Renderer renderer, StageRun run, ArenaPalette palette, float time, Vector2 shake)
    {
        foreach (var cell in ArenaMap.Cells)
        {
            var center = ArenaLayout.CenterOf(cell) + shake;
            var tile = (cell.X + cell.Y) % 2 == 0 ? palette.FloorA : palette.FloorB;
            Fill(renderer, center, Size, tile);
            DrawFloor(renderer, run.Map.FloorAt(cell), center, time, cell.X * 1.7f + cell.Y);
        }

        DrawExit(renderer, ArenaLayout.CenterOf(run.Map.Exit) + shake, run.IsExitOpen, time);
        renderer.DrawRing(ArenaLayout.CenterOf(run.Map.Start) + shake, 20f, 2.5f, Color.White * 0.18f);
    }

    /// <summary>Draws one kind of floor (also used by the help of the stages).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="floor">Which floor.</param>
    /// <param name="center">Screen position.</param>
    /// <param name="time">Seconds, for the animation.</param>
    /// <param name="offset">Any number; keeps neighbors from moving in step.</param>
    public static void DrawFloor(Renderer renderer, Floor floor, Vector2 center, float time, float offset)
    {
        var pen = new Pen(renderer, center, 1f, 1f);
        var wave = MathF.Sin(time * 1.6f + offset) * 4f;
        switch (floor)
        {
            case Floor.Water:
                Fill(renderer, center, Size, Water);
                pen.Mouth(-10f + wave, -12f, 14f, 4f, 3f, new Color(170, 220, 250));
                pen.Mouth(10f - wave, 8f, 14f, 4f, 3f, new Color(170, 220, 250));
                break;
            case Floor.Ice:
                Fill(renderer, center, Size, Water);
                pen.RoundedRect(-27f, -27f, 54f, 54f, 9f, Ice);
                DrawGlints(pen);
                break;
            case Floor.Puddle:
                pen.Ellipse(-3f, 3f, 23f, 17f, new Color(70, 140, 206));
                pen.Ellipse(-3f, 2f, 20f, 14f, new Color(112, 184, 240));
                pen.Circle(17f, -13f, 5f, new Color(112, 184, 240));
                pen.Ellipse(-10f + wave * 0.4f, -3f, 6f, 2.4f, Color.White * 0.75f);
                break;
            case Floor.Frost:
                pen.Ellipse(-3f, 3f, 23f, 17f, new Color(134, 196, 226));
                pen.Ellipse(-3f, 2f, 20f, 14f, Ice);
                DrawGlints(pen);
                break;
            case Floor.Plate:
                pen.RoundedRect(-25f, -25f, 50f, 50f, 9f, new Color(108, 118, 150));
                pen.RoundedRect(-22f, -22f, 44f, 42f, 7f, Metal);
                foreach (var x in new[] { -16f, 16f })
                {
                    pen.Circle(x, -16f, 2.6f, new Color(108, 118, 150));
                    pen.Circle(x, 14f, 2.6f, new Color(108, 118, 150));
                }

                pen.Stroke(3f, -9f, -4f, 0f, 3.6f, new Color(240, 196, 70));
                pen.Stroke(-4f, 0f, 4f, -1f, 3.2f, new Color(240, 196, 70));
                pen.Stroke(4f, -1f, -3f, 8f, 3.6f, new Color(240, 196, 70));
                break;
            case Floor.Oil:
                pen.Ellipse(0f, 2f, 24f, 18f, new Color(48, 38, 62));
                pen.Circle(-15f, -11f, 7f, new Color(48, 38, 62));
                pen.Circle(17f, 14f, 6f, new Color(48, 38, 62));
                pen.Ellipse(-7f, -4f, 8f, 3f, new Color(196, 128, 214), -0.2f);
                pen.Ellipse(4f, -6f, 4f, 2f, new Color(110, 190, 206), -0.1f);
                break;
            case Floor.Planks:
                Fill(renderer, center, Size, Water);
                for (var i = 0; i < 3; i++)
                {
                    pen.RoundedRect(-27f, -25f + i * 17f, 54f, 15f, 5f, new Color(140, 92, 60));
                    pen.RoundedRect(-27f, -25f + i * 17f, 54f, 12f, 5f, new Color(214, 160, 106));
                }

                break;
        }
    }

    /// <summary>Draws every block.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="run">The run.</param>
    /// <param name="palette">Colors of the building.</param>
    /// <param name="time">Seconds, for the animation.</param>
    /// <param name="shake">Screen shake.</param>
    /// <param name="isHidden">Cells to skip, because their crate is still sliding.</param>
    public static void DrawBlocks(Renderer renderer, StageRun run, ArenaPalette palette, float time, Vector2 shake, Func<Cell, bool> isHidden)
    {
        foreach (var cell in ArenaMap.Cells)
        {
            var block = run.Map.BlockAt(cell);
            if (block != Block.None && !isHidden(cell))
            {
                DrawBlock(renderer, block, ArenaLayout.CenterOf(cell) + shake, palette, time + cell.X, run.IsPowered(cell));
            }
        }
    }

    /// <summary>Draws one block (also used by the help of the stages).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="block">Which block.</param>
    /// <param name="center">Screen position.</param>
    /// <param name="palette">Colors of the building.</param>
    /// <param name="time">Seconds, for the animation.</param>
    /// <param name="isPowered">For generators: true once they are on.</param>
    public static void DrawBlock(Renderer renderer, Block block, Vector2 center, ArenaPalette palette, float time, bool isPowered = false)
    {
        var pen = new Pen(renderer, center, 1f, 1f);
        switch (block)
        {
            case Block.Wall:
                pen.RoundedRect(-28f, -28f, 56f, 56f, 11f, palette.WallSide);
                pen.RoundedRect(-28f, -28f, 56f, 46f, 11f, palette.Wall);
                pen.RoundedRect(-20f, -23f, 24f, 6f, 3f, Color.White * 0.45f);
                pen.Circle(10f, -20f, 3f, Color.White * 0.45f);
                break;
            case Block.Crate:
                pen.RoundedRect(-26f, -26f, 52f, 53f, 9f, new Color(132, 82, 56));
                pen.RoundedRect(-23f, -23f, 46f, 45f, 7f, new Color(222, 164, 104));
                pen.Stroke(-15f, -15f, 15f, 14f, 6f, new Color(186, 124, 76));
                pen.Stroke(-15f, 14f, 15f, -15f, 6f, new Color(186, 124, 76));
                pen.RoundedRect(-23f, -23f, 46f, 7f, 4f, new Color(244, 196, 136));
                pen.RoundedRect(-23f, 15f, 46f, 7f, 4f, new Color(202, 142, 88));
                foreach (var x in new[] { -19f, 19f })
                {
                    pen.Circle(x, -19.5f, 1.8f, new Color(132, 82, 56));
                    pen.Circle(x, 18.5f, 1.8f, new Color(132, 82, 56));
                }

                break;
            case Block.IceBlock:
                pen.RoundedRect(-26f, -26f, 52f, 53f, 12f, new Color(98, 172, 220));
                pen.RoundedRect(-23f, -24f, 46f, 43f, 10f, Ice);
                pen.Stroke(-13f, 0f, -2f, -14f, 5f, Color.White);
                pen.Stroke(-6f, 8f, 1f, -1f, 3.4f, Color.White * 0.9f);
                pen.Circle(13f, 9f, 3.4f, Color.White * 0.8f);
                pen.Circle(15f, -13f, 2.2f, Color.White * 0.8f);
                break;
            case Block.Metal:
                pen.RoundedRect(-27f, -27f, 54f, 54f, 9f, new Color(92, 100, 132));
                pen.RoundedRect(-24f, -24f, 48f, 44f, 7f, Metal);
                pen.RoundedRect(-24f, -6f, 48f, 7f, 2f, new Color(130, 142, 174));
                pen.RoundedRect(-14f, -20f, 20f, 5f, 2.5f, Color.White * 0.6f);
                foreach (var x in new[] { -17f, 17f })
                {
                    pen.Circle(x, -14f, 3f, new Color(92, 100, 132));
                    pen.Circle(x, 12f, 3f, new Color(92, 100, 132));
                }

                break;
            case Block.Generator:
                DrawGenerator(pen, time, isPowered);
                break;
            case Block.Door:
                pen.RoundedRect(-28f, -28f, 56f, 56f, 9f, Ink);
                for (var i = 0; i < 4; i++)
                {
                    pen.RoundedRect(-24f + i * 12.5f, -25f, 10f, 50f, 5f, new Color(228, 168, 108));
                }

                pen.RoundedRect(-28f, -6f, 56f, 11f, 4f, new Color(168, 112, 76));

                // A padlock in the shape of a heart.
                pen.Circle(-4f, -2f, 6f, new Color(255, 110, 130));
                pen.Circle(4f, -2f, 6f, new Color(255, 110, 130));
                pen.RotatedRect(0f, 2f, 10f, 10f, MathF.PI / 4f, new Color(255, 110, 130));
                pen.Circle(-5f, -4f, 1.8f, Color.White * 0.8f);
                break;
            case Block.Flame:
                pen.Ellipse(0f, 21f, 21f, 5f, Color.Black * 0.2f);
                pen.Stroke(-14f, 21f, 14f, 15f, 7f, new Color(140, 90, 64));
                pen.Stroke(-14f, 15f, 14f, 21f, 7f, new Color(172, 114, 80));
                DrawFlame(pen, time, 1f);
                break;
        }
    }

    /// <summary>A little machine that sleeps until electricity wakes it up.</summary>
    private static void DrawGenerator(Pen pen, float time, bool isPowered)
    {
        var glass = isPowered ? new Color(255, 240, 150) : new Color(84, 90, 124);
        if (isPowered)
        {
            pen.Circle(0f, 0f, 30f + MathF.Sin(time * 6f) * 2f, new Color(255, 230, 110) * 0.35f);
        }

        pen.RoundedRect(-25f, -24f, 50f, 50f, 12f, Ink);
        pen.RoundedRect(-22f, -21f, 44f, 42f, 10f, new Color(150, 130, 214));
        pen.RoundedRect(-17f, -8f, 34f, 22f, 9f, glass);

        // The badge says what it needs.
        var bolt = isPowered ? new Color(255, 240, 130) : new Color(240, 206, 90);
        pen.Stroke(2f, -19f, -2.5f, -14f, 2.8f, bolt);
        pen.Stroke(-2.5f, -14f, 2.5f, -14.5f, 2.4f, bolt);
        pen.Stroke(2.5f, -14.5f, -2f, -9.5f, 2.8f, bolt);

        foreach (var side in new[] { -1f, 1f })
        {
            if (isPowered)
            {
                pen.Ellipse(side * 8f, 1.5f, 2.6f, 3.6f, Ink);
                pen.Circle(side * 8f - 0.8f, 0f, 1.1f, Color.White);
                pen.Ellipse(side * 12.5f, 6.5f, 2.6f, 1.6f, new Color(255, 150, 150));
            }
            else
            {
                pen.Mouth(side * 8f, 2f, 6f, 2.6f, 1.8f, new Color(190, 196, 226));
            }
        }

        if (isPowered)
        {
            pen.Mouth(0f, 5.5f, 6f, 3f, 1.8f, Ink);
        }
        else
        {
            pen.Circle(0f, 7.5f, 1.4f, new Color(190, 196, 226));
        }
    }

    /// <summary>Soft flames made of leaning ellipses, brighter toward the middle.</summary>
    private static void DrawFlame(Pen pen, float time, float size)
    {
        var sway = MathF.Sin(time * 7f) * 0.14f;
        var stretch = 1f + MathF.Sin(time * 11f) * 0.06f;
        pen.Ellipse(-10f * size, 3f, 8f * size, 13f * size * stretch, new Color(255, 120, 70), -0.2f + sway);
        pen.Ellipse(10f * size, 3f, 8f * size, 13f * size / stretch, new Color(255, 120, 70), 0.2f + sway);
        pen.Ellipse(0f, -3f, 11f * size, 21f * size * stretch, new Color(255, 132, 72), sway);
        pen.Ellipse(0f, 3f, 8f * size, 14f * size * stretch, new Color(255, 188, 84), sway);
        pen.Ellipse(0f, 8f, 5f * size, 8f * size, new Color(255, 244, 178), sway);
    }

    /// <summary>Draws burning oil.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="run">The run.</param>
    /// <param name="time">Seconds, for the animation.</param>
    /// <param name="shake">Screen shake.</param>
    public static void DrawFires(Renderer renderer, StageRun run, float time, Vector2 shake)
    {
        foreach (var cell in ArenaMap.Cells)
        {
            var left = run.BurningAt(cell);
            if (left <= 0f)
            {
                continue;
            }

            var pen = new Pen(renderer, ArenaLayout.CenterOf(cell) + shake, 1f, MathF.Min(1f, left * 3f));
            DrawFlame(pen, time * 1.6f + cell.X * 2f + cell.Y, 1.05f);
        }
    }

    /// <summary>Draws the steam, over the characters: it is supposed to hide them.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="run">The run.</param>
    /// <param name="time">Seconds, for the animation.</param>
    /// <param name="shake">Screen shake.</param>
    public static void DrawSteam(Renderer renderer, StageRun run, float time, Vector2 shake)
    {
        var color = new Color(238, 242, 252);
        var shadow = new Color(204, 212, 236);
        foreach (var cell in ArenaMap.Cells)
        {
            var left = run.SteamAt(cell);
            if (left <= 0f)
            {
                continue;
            }

            // Three soft balls with a light top read as one fluffy cloud.
            var pen = new Pen(renderer, ArenaLayout.CenterOf(cell) + shake, 1f, 0.45f * MathF.Min(1f, left));
            var phase = time * 0.9f + cell.X * 1.3f + cell.Y * 2.1f;
            var x = MathF.Sin(phase) * 5f;
            var y = MathF.Cos(phase) * 4f;
            pen.Circle(x - 12f, y + 7f, 21f, shadow);
            pen.Circle(x + 13f, y + 6f, 20f, shadow);
            pen.Circle(x - 1f, y - 7f, 24f, color);
            pen.Ellipse(x - 5f, y - 16f, 11f, 6f, Color.White * 0.8f, -0.3f);
        }
    }

    private static void DrawExit(Renderer renderer, Vector2 center, bool isOpen, float time)
    {
        var color = isOpen ? new Color(120, 236, 156) : new Color(176, 176, 200);
        var pen = new Pen(renderer, center, 1f, 1f);
        pen.RoundedRect(-26f, -26f, 52f, 52f, 13f, Ink);
        pen.RoundedRect(-22f, -22f, 44f, 44f, 10f, color);
        pen.RoundedRect(-18f, -18f, 36f, 36f, 8f, Ink);
        if (isOpen)
        {
            // An arrow for "leave".
            var step = MathF.Sin(time * 5f) * 2f;
            pen.Stroke(-9f + step, 0f, 8f + step, 0f, 6f, color);
            pen.Stroke(9f + step, 0f, 1f + step, -8f, 6f, color);
            pen.Stroke(9f + step, 0f, 1f + step, 8f, 6f, color);
        }
        else
        {
            // A bar for "not yet".
            pen.Stroke(-8f, 0f, 8f, 0f, 6f, color);
        }
    }

    private static void DrawGlints(Pen pen)
    {
        pen.Stroke(-13f, 2f, -5f, -9f, 3.4f, Color.White);
        pen.Stroke(3f, 10f, 9f, 2f, 2.8f, Color.White * 0.9f);
    }

    private static void Fill(Renderer renderer, Vector2 center, float size, Color color) =>
        renderer.FillRect(center.X - size / 2f, center.Y - size / 2f, size, size, color);
}
