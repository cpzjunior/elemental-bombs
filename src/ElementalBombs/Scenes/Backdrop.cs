using System;
using ElementalBombs.Core.Arena;
using ElementalBombs.Core.Blasts;
using ElementalBombs.Core.Stages;
using ElementalBombs.Rendering;
using Microsoft.Xna.Framework;

namespace ElementalBombs.Scenes;

/// <summary>Quiet background of the menus: bombs of the four elements drift up and fade away.</summary>
public sealed class Backdrop
{
    private const int Count = 18;
    private const float Opacity = 0.16f;

    private readonly int _width;
    private readonly int _height;
    private float _time;

    /// <summary>Creates the backdrop for a screen size.</summary>
    /// <param name="width">Virtual screen width.</param>
    /// <param name="height">Virtual screen height.</param>
    public Backdrop(int width, int height)
    {
        _width = width;
        _height = height;
    }

    /// <summary>Moves the bombs.</summary>
    /// <param name="deltaSeconds">Frame duration.</param>
    public void Update(float deltaSeconds) => _time += deltaSeconds;

    /// <summary>Draws the faint grid and the bombs.</summary>
    /// <param name="renderer">Where to draw.</param>
    public void Draw(Renderer renderer)
    {
        var line = renderer.Theme.Line * 0.18f;
        for (var x = 0; x < _width; x += 80)
        {
            renderer.FillRect(x, 0f, 2f, _height, line);
        }

        for (var y = 0; y < _height; y += 80)
        {
            renderer.FillRect(0f, y, _width, 2f, line);
        }

        var elements = Enum.GetValues<Element>();
        for (var i = 0; i < Count; i++)
        {
            // Position is a function of time and index, so there is no list of bombs to keep.
            // The golden ratio spreads the columns evenly without looking like a pattern.
            var column = i * 0.618034f % 1f;
            var travel = (_time * (0.03f + i % 5 * 0.008f) + i * 0.37f) % 1f;
            var x = column * _width + MathF.Sin(_time * 0.7f + i) * 18f;
            var y = _height + 40f - travel * (_height + 80f);
            var fade = MathF.Min(1f, MathF.Min(travel, 1f - travel) * 5f);
            BombArt.DrawBomb(renderer, elements[i % elements.Length], new Vector2(x, y), 0.8f + i % 3 * 0.25f, Opacity * fade);
        }
    }
}

/// <summary>Drawing helpers shared by every screen.</summary>
public static class ScreenDrawing
{
    /// <summary>Darkens everything drawn so far, for overlays and pause screens.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="amount">0 (no change) to 1 (black).</param>
    public static void Dim(Renderer renderer, float amount = 0.65f) =>
        renderer.FillRect(0f, 0f, renderer.Width, renderer.Height, Color.Black * amount);

    /// <summary>Screen title in the standard position.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="title">Text of the title.</param>
    /// <param name="y">Top of the title.</param>
    public static void DrawTitle(Renderer renderer, string title, float y = 60f) =>
        renderer.DrawText(renderer.TitleFont, title, new Vector2(renderer.Width / 2f, y), renderer.Theme.Text, TextAlign.Center, 0.8f);

    /// <summary>Small dim text centered near the bottom of the screen (hints, help).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="text">Text to draw.</param>
    /// <param name="y">Top of the text.</param>
    public static void DrawFooter(Renderer renderer, string text, float y = 665f) =>
        renderer.DrawText(renderer.UiFont, text, new Vector2(renderer.Width / 2f, y), renderer.Theme.TextDim, TextAlign.Center, 0.7f);

    /// <summary>
    /// A chubby five-pointed star. The fonts only have Latin-1 characters, so the stars on screen
    /// are drawn, not typed.
    /// </summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Center of the star.</param>
    /// <param name="radius">Distance from the center to a tip.</param>
    /// <param name="color">Fill color.</param>
    public static void DrawStar(Renderer renderer, Vector2 center, float radius, Color color)
    {
        // Each point is a kite, filled with thin slices from the center to the tip. The valleys
        // between two points are 36 degrees away from the tips.
        var valley = radius * 0.56f;
        var widest = valley * MathF.Cos(MathF.PI / 5f);
        var halfWidth = valley * MathF.Sin(MathF.PI / 5f);
        var tip = radius * 0.9f;
        var slices = (int)MathF.Ceiling(radius * 1.2f);
        var step = tip / slices;
        for (var i = 0; i < 5; i++)
        {
            var angle = -MathF.PI / 2f + i * MathF.Tau / 5f;
            var direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
            for (var j = 0; j < slices; j++)
            {
                var distance = (j + 0.5f) * step;
                var width = distance <= widest ? distance / widest * halfWidth : (radius * 1.08f - distance) / (radius * 1.08f - widest) * halfWidth;
                renderer.FillRotatedRect(center + direction * distance, new Vector2(step + 0.8f, width * 2f), angle, color);
            }

            // Round tips look friendlier than sharp ones.
            renderer.FillCircle(center + direction * tip, radius * 0.13f, color);
        }

        renderer.FillCircle(center, valley * 0.8f, color);
    }

    /// <summary>A row of stars: earned ones in the accent color, the rest dim.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="left">Center of the first star.</param>
    /// <param name="earned">Stars earned.</param>
    /// <param name="total">Stars in the row.</param>
    /// <param name="radius">Size of each star.</param>
    /// <param name="spacing">Distance between star centers; 0 packs them close together.</param>
    public static void DrawStarRow(Renderer renderer, Vector2 left, int earned, int total, float radius, float spacing = 0f)
    {
        var step = spacing > 0f ? spacing : radius * 2.4f;
        for (var i = 0; i < total; i++)
        {
            var color = i < earned ? renderer.Theme.Accent : renderer.Theme.Line;
            DrawStar(renderer, left + new Vector2(i * step, 0f), radius, color);
        }
    }

    /// <summary>A time as minutes and seconds, such as "1:05" (rounded up, like a countdown).</summary>
    /// <param name="seconds">Time in seconds.</param>
    public static string Clock(float seconds)
    {
        var whole = (int)MathF.Ceiling(MathF.Max(0f, seconds));
        return $"{whole / 60}:{(whole % 60).ToString("00", System.Globalization.CultureInfo.InvariantCulture)}";
    }

    /// <summary>A miniature of an arena, one small square per cell.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="stage">The stage.</param>
    /// <param name="center">Center of the miniature.</param>
    /// <param name="cellSize">Pixels per cell.</param>
    public static void DrawArena(Renderer renderer, StageDefinition stage, Vector2 center, float cellSize)
    {
        var palette = ArenaPalette.ForStage(StageCatalog.IndexOf(stage.Id));
        var left = center.X - ArenaMap.Width * cellSize / 2f;
        var top = center.Y - ArenaMap.Height * cellSize / 2f;
        for (var y = 0; y < ArenaMap.Height; y++)
        {
            for (var x = 0; x < ArenaMap.Width; x++)
            {
                // The text of the stage is enough: parsing it every frame would be a waste.
                var color = stage.Rows[y][x] switch
                {
                    '#' => palette.Wall,
                    '~' => new Color(46, 108, 184),
                    ',' => new Color(92, 150, 200),
                    '=' or 'M' => new Color(152, 162, 182),
                    'o' => new Color(30, 24, 40),
                    'c' => new Color(178, 126, 74),
                    'i' => new Color(178, 226, 246),
                    'G' => new Color(255, 224, 78),
                    'D' => new Color(150, 116, 70),
                    'F' => new Color(255, 122, 52),
                    '@' => Color.White,
                    'E' => new Color(116, 232, 150),
                    'w' or 'h' or 'e' or 'a' => new Color(236, 84, 110),
                    _ => palette.FloorA,
                };
                renderer.FillRect(left + x * cellSize, top + y * cellSize, cellSize - 1f, cellSize - 1f, color);
            }
        }
    }
}
