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
        new(new Color(84, 82, 92), new Color(78, 76, 86), new Color(146, 132, 122), new Color(96, 84, 78)),
        new(new Color(66, 84, 96), new Color(61, 78, 90), new Color(122, 148, 164), new Color(74, 94, 110)),
        new(new Color(80, 74, 96), new Color(74, 68, 90), new Color(142, 126, 168), new Color(92, 78, 114)),
    };

    /// <summary>Palette of a part of the campaign (four stages each).</summary>
    /// <param name="stageIndex">Position of the stage, from 0.</param>
    public static ArenaPalette ForStage(int stageIndex) => All[stageIndex / 4 % All.Length];
}

/// <summary>Draws the floor, the blocks and what lingers on them (steam and burning oil).</summary>
public static class ArenaArt
{
    private const float Size = ArenaLayout.CellSize;

    private static readonly Color Water = new(38, 92, 160);
    private static readonly Color Ice = new(178, 226, 246);
    private static readonly Color Metal = new(142, 152, 170);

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
                pen.Line(-18f + wave, -10f, -2f + wave, -10f, 3f, new Color(96, 156, 214));
                pen.Line(2f - wave, 10f, 18f - wave, 10f, 3f, new Color(96, 156, 214));
                break;
            case Floor.Ice:
                Fill(renderer, center, Size, Water);
                Fill(renderer, center, Size - 4f, Ice);
                DrawGlints(pen);
                break;
            case Floor.Puddle:
                pen.Circle(-6f, 3f, 17f, new Color(70, 132, 188) * 0.85f);
                pen.Circle(9f, -4f, 14f, new Color(70, 132, 188) * 0.85f);
                pen.Line(-10f + wave, 0f, 2f + wave, 0f, 2.5f, new Color(150, 200, 236));
                break;
            case Floor.Frost:
                pen.Circle(-6f, 3f, 17f, Ice * 0.9f);
                pen.Circle(9f, -4f, 14f, Ice * 0.9f);
                DrawGlints(pen);
                break;
            case Floor.Plate:
                Fill(renderer, center, Size - 6f, Metal * 0.75f);
                foreach (var x in new[] { -18f, 18f })
                {
                    pen.Circle(x, -18f, 2.5f, new Color(60, 66, 82));
                    pen.Circle(x, 18f, 2.5f, new Color(60, 66, 82));
                }

                pen.Line(-14f, 6f, -4f, -6f, 3f, new Color(196, 178, 96));
                pen.Line(4f, 6f, 14f, -6f, 3f, new Color(196, 178, 96));
                break;
            case Floor.Oil:
                pen.Circle(0f, 0f, 22f, new Color(26, 22, 34));
                pen.Circle(14f, 12f, 11f, new Color(26, 22, 34));
                pen.Circle(-14f, -10f, 12f, new Color(26, 22, 34));
                pen.Line(-8f, -8f, 4f, -12f, 3f, new Color(120, 86, 150));
                pen.Line(-4f, -3f, 9f, -7f, 2f, new Color(76, 124, 140));
                break;
            case Floor.Planks:
                Fill(renderer, center, Size, Water);
                for (var i = 0; i < 3; i++)
                {
                    pen.Rect(-26f, -24f + i * 17f, 52f, 14f, new Color(150, 108, 66));
                    pen.Line(-22f, -17f + i * 17f, 20f, -17f + i * 17f, 1.5f, new Color(108, 74, 44));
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
                Fill(renderer, center, Size, palette.WallSide);
                pen.Rect(-28f, -28f, 56f, 44f, palette.Wall);
                pen.Rect(-28f, -28f, 56f, 3f, Color.White * 0.16f);
                break;
            case Block.Crate:
                pen.Rect(-25f, -25f, 50f, 50f, new Color(104, 70, 40));
                pen.Rect(-22f, -22f, 44f, 44f, new Color(178, 126, 74));
                pen.Line(-20f, -20f, 20f, 20f, 7f, new Color(138, 94, 54));
                pen.Line(-20f, 20f, 20f, -20f, 7f, new Color(138, 94, 54));
                pen.Rect(-22f, -22f, 44f, 6f, new Color(196, 146, 92));
                pen.Rect(-22f, 16f, 44f, 6f, new Color(150, 104, 60));
                break;
            case Block.IceBlock:
                pen.Rect(-26f, -26f, 52f, 52f, new Color(104, 176, 214));
                pen.Rect(-23f, -23f, 46f, 40f, Ice);
                pen.Line(-14f, 6f, 4f, -14f, 5f, Color.White * 0.8f);
                pen.Line(-2f, 10f, 12f, -6f, 3f, Color.White * 0.6f);
                break;
            case Block.Metal:
                pen.Rect(-27f, -27f, 54f, 54f, new Color(82, 90, 108));
                pen.Rect(-24f, -24f, 48f, 44f, Metal);
                pen.Rect(-24f, -4f, 48f, 5f, new Color(108, 118, 138));
                foreach (var x in new[] { -18f, 18f })
                {
                    pen.Circle(x, -17f, 3f, new Color(82, 90, 108));
                    pen.Circle(x, 12f, 3f, new Color(82, 90, 108));
                }

                break;
            case Block.Generator:
                var light = isPowered ? new Color(255, 230, 96) : new Color(92, 96, 112);
                pen.Rect(-24f, -24f, 48f, 48f, new Color(58, 64, 84));
                pen.Rect(-20f, 14f, 40f, 6f, new Color(196, 178, 96));
                if (isPowered)
                {
                    pen.Circle(0f, -3f, 19f + MathF.Sin(time * 8f) * 2f, light * 0.35f);
                }

                pen.Circle(0f, -3f, 13f, new Color(34, 38, 52));
                pen.Line(3f, -12f, -4f, -2f, 3.5f, light);
                pen.Line(-4f, -2f, 4f, -3f, 3f, light);
                pen.Line(4f, -3f, -3f, 6f, 3.5f, light);
                break;
            case Block.Door:
                pen.Rect(-28f, -28f, 56f, 56f, new Color(48, 52, 68));
                for (var i = 0; i < 4; i++)
                {
                    pen.Rect(-22f + i * 12f, -26f, 7f, 52f, new Color(150, 116, 70));
                }

                pen.Rect(-28f, -5f, 56f, 9f, new Color(104, 80, 48));
                pen.Circle(0f, 0f, 7f, new Color(255, 104, 90));
                break;
            case Block.Flame:
                pen.Rect(-20f, 16f, 40f, 7f, new Color(70, 62, 66));
                for (var i = 0; i < 3; i++)
                {
                    var sway = MathF.Sin(time * 7f + i * 2f) * 3f;
                    var height = i == 1 ? 6f : 0f;
                    pen.Circle(-12f + i * 12f, 6f, 12f, new Color(255, 96, 40) * 0.9f);
                    pen.Circle(-12f + i * 12f + sway, -8f - height, 8f, new Color(255, 134, 48) * 0.9f);
                    pen.Circle(-12f + i * 12f + sway * 1.5f, -18f - height, 4f, new Color(255, 190, 80) * 0.8f);
                }

                pen.Circle(0f, 7f, 8f, new Color(255, 232, 140));
                break;
        }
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
            var sway = MathF.Sin(time * 14f + cell.X * 2f + cell.Y) * 4f;
            pen.Circle(0f, 4f, 23f, new Color(255, 98, 36) * 0.85f);
            pen.Circle(sway, -6f, 15f, new Color(255, 160, 60) * 0.9f);
            pen.Circle(-sway, 6f, 9f, new Color(255, 236, 150));
        }
    }

    /// <summary>Draws the steam, over the characters: it is supposed to hide them.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="run">The run.</param>
    /// <param name="time">Seconds, for the animation.</param>
    /// <param name="shake">Screen shake.</param>
    public static void DrawSteam(Renderer renderer, StageRun run, float time, Vector2 shake)
    {
        var color = new Color(214, 220, 232);
        foreach (var cell in ArenaMap.Cells)
        {
            var left = run.SteamAt(cell);
            if (left <= 0f)
            {
                continue;
            }

            var opacity = 0.42f * MathF.Min(1f, left);
            var center = ArenaLayout.CenterOf(cell) + shake;
            var phase = time * 0.9f + cell.X * 1.3f + cell.Y * 2.1f;
            renderer.FillCircle(center + new Vector2(MathF.Sin(phase) * 8f, MathF.Cos(phase) * 6f), 32f, color * opacity);
            renderer.FillCircle(center + new Vector2(MathF.Cos(phase * 1.2f) * 14f, MathF.Sin(phase * 0.8f) * 12f), 20f, color * opacity);
        }
    }

    private static void DrawExit(Renderer renderer, Vector2 center, bool isOpen, float time)
    {
        var color = isOpen ? new Color(116, 232, 150) : new Color(108, 112, 128);
        Fill(renderer, center, Size - 6f, new Color(24, 26, 36));
        if (isOpen)
        {
            var pulse = time * 0.8f % 1f;
            renderer.DrawRing(center, 6f + pulse * 18f, 3f, color * (1f - pulse));
        }

        renderer.DrawRing(center, 21f, 4f, color);

        // An arrow for "leave", or a bar for "not yet".
        renderer.DrawLine(center - new Vector2(10f, 0f), center + new Vector2(8f, 0f), 5f, color);
        if (isOpen)
        {
            renderer.DrawLine(center + new Vector2(10f, 0f), center + new Vector2(1f, -9f), 5f, color);
            renderer.DrawLine(center + new Vector2(10f, 0f), center + new Vector2(1f, 9f), 5f, color);
        }
    }

    private static void DrawGlints(Pen pen)
    {
        pen.Line(-14f, 4f, -4f, -10f, 3f, Color.White * 0.8f);
        pen.Line(4f, 12f, 14f, -2f, 2.5f, Color.White * 0.7f);
    }

    private static void Fill(Renderer renderer, Vector2 center, float size, Color color) =>
        renderer.FillRect(center.X - size / 2f, center.Y - size / 2f, size, size, color);
}
