using Microsoft.Xna.Framework;

namespace ElementalBombs.Rendering;

/// <summary>
/// Draws the shapes of a character in its own small coordinate system: (0,0) is its center and
/// one unit is one pixel in the arena. Position, size and opacity are applied in one place, so the
/// art code only has numbers that belong to the drawing.
/// </summary>
public sealed class Pen
{
    private readonly Renderer _renderer;
    private readonly float _scale;
    private readonly float _opacity;
    private Vector2 _center;

    /// <summary>Creates a pen.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Screen position of (0,0).</param>
    /// <param name="scale">Screen pixels per unit.</param>
    /// <param name="opacity">0 (invisible) to 1.</param>
    public Pen(Renderer renderer, Vector2 center, float scale, float opacity)
    {
        _renderer = renderer;
        _center = center;
        _scale = scale;
        _opacity = opacity;
    }

    /// <summary>Color mixed into everything drawn next (the look of a frozen enemy).</summary>
    public Color Tint { get; set; } = Color.Transparent;

    /// <summary>How much of <see cref="Tint"/> is mixed in, 0 to 1.</summary>
    public float TintAmount { get; set; }

    /// <summary>Moves the origin.</summary>
    /// <param name="x">Units to the right.</param>
    /// <param name="y">Units down.</param>
    public void Shift(float x, float y) => _center += new Vector2(x, y) * _scale;

    /// <summary>Fills a rectangle.</summary>
    /// <param name="x">Left edge.</param>
    /// <param name="y">Top edge.</param>
    /// <param name="width">Width.</param>
    /// <param name="height">Height.</param>
    /// <param name="color">Color.</param>
    public void Rect(float x, float y, float width, float height, Color color)
    {
        var corner = At(x, y);
        _renderer.FillRect(corner.X, corner.Y, width * _scale, height * _scale, Mix(color));
    }

    /// <summary>Fills a rectangle rotated around its center.</summary>
    /// <param name="x">Center.</param>
    /// <param name="y">Center.</param>
    /// <param name="width">Width.</param>
    /// <param name="height">Height.</param>
    /// <param name="rotation">Angle in radians.</param>
    /// <param name="color">Color.</param>
    public void RotatedRect(float x, float y, float width, float height, float rotation, Color color) =>
        _renderer.FillRotatedRect(At(x, y), new Vector2(width, height) * _scale, rotation, Mix(color));

    /// <summary>Fills a circle.</summary>
    /// <param name="x">Center.</param>
    /// <param name="y">Center.</param>
    /// <param name="radius">Radius.</param>
    /// <param name="color">Color.</param>
    public void Circle(float x, float y, float radius, Color color) =>
        _renderer.FillCircle(At(x, y), radius * _scale, Mix(color));

    /// <summary>Fills an ellipse.</summary>
    /// <param name="x">Center.</param>
    /// <param name="y">Center.</param>
    /// <param name="radiusX">Horizontal radius, before the rotation.</param>
    /// <param name="radiusY">Vertical radius, before the rotation.</param>
    /// <param name="color">Color.</param>
    /// <param name="rotation">Angle in radians.</param>
    public void Ellipse(float x, float y, float radiusX, float radiusY, Color color, float rotation = 0f) =>
        _renderer.FillEllipse(At(x, y), new Vector2(radiusX, radiusY) * _scale, Mix(color), rotation);

    /// <summary>Fills a rectangle with round corners.</summary>
    /// <param name="x">Left edge.</param>
    /// <param name="y">Top edge.</param>
    /// <param name="width">Width.</param>
    /// <param name="height">Height.</param>
    /// <param name="radius">Radius of the corners.</param>
    /// <param name="color">Color.</param>
    public void RoundedRect(float x, float y, float width, float height, float radius, Color color)
    {
        var corner = At(x, y);
        _renderer.FillRoundedRect(corner.X, corner.Y, width * _scale, height * _scale, radius * _scale, Mix(color));
    }

    /// <summary>Draws a line with round ends.</summary>
    /// <param name="x1">Start.</param>
    /// <param name="y1">Start.</param>
    /// <param name="x2">End.</param>
    /// <param name="y2">End.</param>
    /// <param name="thickness">Line width.</param>
    /// <param name="color">Color.</param>
    public void Stroke(float x1, float y1, float x2, float y2, float thickness, Color color)
    {
        Line(x1, y1, x2, y2, thickness, color);
        if (_opacity < 1f)
        {
            // Translucent ends would show as darker dots where they overlap the line.
            return;
        }

        Circle(x1, y1, thickness / 2f, color);
        Circle(x2, y2, thickness / 2f, color);
    }

    /// <summary>Draws a curved mouth: a smile, or a pout when the depth is negative.</summary>
    /// <param name="x">Center.</param>
    /// <param name="y">Height of its corners.</param>
    /// <param name="width">Distance between the corners.</param>
    /// <param name="depth">How far the middle goes down.</param>
    /// <param name="thickness">Line width.</param>
    /// <param name="color">Color.</param>
    public void Mouth(float x, float y, float width, float depth, float thickness, Color color)
    {
        const int pieces = 6;
        for (var i = 0; i < pieces; i++)
        {
            var from = i / (float)pieces * 2f - 1f;
            var to = (i + 1) / (float)pieces * 2f - 1f;
            Stroke(x + from * width / 2f, y + (1f - from * from) * depth, x + to * width / 2f, y + (1f - to * to) * depth, thickness, color);
        }
    }

    /// <summary>Draws a sparkle: a small star with four points.</summary>
    /// <param name="x">Center.</param>
    /// <param name="y">Center.</param>
    /// <param name="size">Distance between opposite points.</param>
    /// <param name="rotation">Angle in radians.</param>
    /// <param name="color">Color.</param>
    public void Sparkle(float x, float y, float size, float rotation, Color color)
    {
        Ellipse(x, y, size / 2f, size / 6f, color, rotation);
        Ellipse(x, y, size / 6f, size / 2f, color, rotation);
    }

    /// <summary>Draws the outline of a circle.</summary>
    /// <param name="x">Center.</param>
    /// <param name="y">Center.</param>
    /// <param name="radius">Radius.</param>
    /// <param name="thickness">Line width.</param>
    /// <param name="color">Color.</param>
    public void Ring(float x, float y, float radius, float thickness, Color color) =>
        _renderer.DrawRing(At(x, y), radius * _scale, thickness * _scale, Mix(color));

    /// <summary>Draws a line.</summary>
    /// <param name="x1">Start.</param>
    /// <param name="y1">Start.</param>
    /// <param name="x2">End.</param>
    /// <param name="y2">End.</param>
    /// <param name="thickness">Line width.</param>
    /// <param name="color">Color.</param>
    public void Line(float x1, float y1, float x2, float y2, float thickness, Color color) =>
        _renderer.DrawLine(At(x1, y1), At(x2, y2), thickness * _scale, Mix(color));

    private Vector2 At(float x, float y) => _center + new Vector2(x, y) * _scale;

    private Color Mix(Color color)
    {
        // Colors are premultiplied, so a translucent color must not become opaque when tinted.
        var mixed = TintAmount <= 0f ? color : Color.Lerp(color, Tint * (color.A / 255f), TintAmount);
        return mixed * _opacity;
    }
}
