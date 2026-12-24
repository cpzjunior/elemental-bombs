using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ElementalBombs.Rendering;

namespace ElementalBombs.Scenes;

/// <summary>What a particle looks like.</summary>
public enum ParticleShape
{
    /// <summary>A soft ball.</summary>
    Ball,

    /// <summary>A small star with four points that spins.</summary>
    Sparkle,

    /// <summary>A small piece of whatever broke.</summary>
    Piece,
}

/// <summary>
/// Visual feedback that is not part of the rules: particles (sparks, splinters, ice),
/// floating texts ("Chain x3") and screen shake. When the player turns motion effects off,
/// particles and shake are skipped but floating texts stay, because they carry information.
/// </summary>
public sealed class RunEffects
{
    private const int MaxParticles = 400;

    private readonly List<Particle> _particles = new();
    private readonly List<FloatingText> _texts = new();
    private readonly Random _random = new();
    private float _shake;

    /// <summary>True to show particles and shake.</summary>
    public bool MotionEnabled { get; set; } = true;

    /// <summary>Current shake offset to add to everything drawn in the arena.</summary>
    public Vector2 ShakeOffset { get; private set; }

    /// <summary>Starts a shake (the strongest request wins).</summary>
    /// <param name="strength">Pixels of shake.</param>
    public void Shake(float strength) => _shake = MathF.Max(_shake, strength);

    /// <summary>Throws a few particles in every direction.</summary>
    /// <param name="position">Screen position.</param>
    /// <param name="color">Particle color.</param>
    /// <param name="count">How many.</param>
    /// <param name="speed">Typical speed in pixels per second.</param>
    /// <param name="shape">What they look like.</param>
    public void Burst(Vector2 position, Color color, int count, float speed = 120f, ParticleShape shape = ParticleShape.Ball)
    {
        if (!MotionEnabled)
        {
            return;
        }

        for (var i = 0; i < count && _particles.Count < MaxParticles; i++)
        {
            var angle = (float)(_random.NextDouble() * Math.Tau);
            var velocity = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * speed * (0.4f + (float)_random.NextDouble());
            _particles.Add(new Particle(position, velocity, color, 0.5f + (float)_random.NextDouble() * 0.4f, 3f + (float)_random.NextDouble() * 3f, shape));
        }
    }

    /// <summary>Shows a short text that rises and fades.</summary>
    /// <param name="position">Screen position.</param>
    /// <param name="text">Already translated text.</param>
    /// <param name="color">Text color.</param>
    public void Float(Vector2 position, string text, Color color) =>
        _texts.Add(new FloatingText(position, text, color, 1.1f));

    /// <summary>Moves and ages everything.</summary>
    /// <param name="deltaSeconds">Frame duration.</param>
    public void Update(float deltaSeconds)
    {
        for (var i = _particles.Count - 1; i >= 0; i--)
        {
            var p = _particles[i];
            p.Life -= deltaSeconds;
            if (p.Life <= 0f)
            {
                _particles.RemoveAt(i);
                continue;
            }

            p.Position += p.Velocity * deltaSeconds;
            p.Velocity *= MathF.Exp(-3f * deltaSeconds);
        }

        for (var i = _texts.Count - 1; i >= 0; i--)
        {
            _texts[i].Life -= deltaSeconds;
            _texts[i].Position += new Vector2(0f, -40f * deltaSeconds);
            if (_texts[i].Life <= 0f)
            {
                _texts.RemoveAt(i);
            }
        }

        // Exponential decay: the shake fades the same way at any frame rate.
        _shake *= MathF.Exp(-10f * deltaSeconds);
        if (!MotionEnabled || _shake < 0.3f)
        {
            ShakeOffset = Vector2.Zero;
            return;
        }

        ShakeOffset = new Vector2((float)_random.NextDouble() * 2f - 1f, (float)_random.NextDouble() * 2f - 1f) * _shake;
    }

    /// <summary>Draws the particles (under the characters).</summary>
    /// <param name="renderer">Where to draw.</param>
    public void DrawParticles(Renderer renderer)
    {
        foreach (var p in _particles)
        {
            var alpha = MathF.Min(1f, p.Life * 2f);

            // They shrink while they fade, and the leftover life doubles as the angle of the spin.
            var pen = new Pen(renderer, p.Position, MathF.Min(1f, 0.3f + p.Life * 1.6f), alpha);
            switch (p.Shape)
            {
                case ParticleShape.Sparkle:
                    pen.Sparkle(0f, 0f, p.Size * 3.6f, p.Life * 5f, p.Color);
                    break;
                case ParticleShape.Piece:
                    pen.RoundedRect(-p.Size, -p.Size * 0.6f, p.Size * 2f, p.Size * 1.2f, 2f, p.Color);
                    break;
                default:
                    pen.Circle(0f, 0f, p.Size, p.Color);
                    break;
            }
        }
    }

    /// <summary>Draws the floating texts (over everything in the arena).</summary>
    /// <param name="renderer">Where to draw.</param>
    public void DrawTexts(Renderer renderer)
    {
        foreach (var text in _texts)
        {
            var alpha = MathF.Min(1f, text.Life * 2f);
            renderer.DrawTextCentered(renderer.UiFont, text.Text, text.Position + new Vector2(2f, 2f), Color.Black * 0.5f * alpha, 0.8f);
            renderer.DrawTextCentered(renderer.UiFont, text.Text, text.Position, text.Color * alpha, 0.8f);
        }
    }

    private sealed class Particle
    {
        public Particle(Vector2 position, Vector2 velocity, Color color, float life, float size, ParticleShape shape)
        {
            Position = position;
            Velocity = velocity;
            Color = color;
            Life = life;
            Size = size;
            Shape = shape;
        }

        public Vector2 Position { get; set; }

        public Vector2 Velocity { get; set; }

        public Color Color { get; }

        public float Life { get; set; }

        public float Size { get; }

        public ParticleShape Shape { get; }
    }

    private sealed class FloatingText
    {
        public FloatingText(Vector2 position, string text, Color color, float life)
        {
            Position = position;
            Text = text;
            Color = color;
            Life = life;
        }

        public Vector2 Position { get; set; }

        public string Text { get; }

        public Color Color { get; }

        public float Life { get; set; }
    }
}
