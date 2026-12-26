using System;
using ElementalBombs.Core;
using ElementalBombs.Core.Blasts;
using ElementalBombs.Core.Controllers;
using ElementalBombs.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using NVector2 = System.Numerics.Vector2;

namespace ElementalBombs.Input;

/// <summary>
/// Turns keyboard and gamepad into commands. Both work at the same time: there is no option to
/// set, and a gamepad plugged in during a run just starts working.
/// </summary>
public sealed class PlayerController : IPlayerController
{
    /// <summary>Smaller stick movements are ignored.</summary>
    private const float DeadZone = 0.35f;

    private readonly InputState _input;

    /// <summary>The stick for a finger, public because it is also drawn.</summary>
    public TouchStick Stick { get; } = new(TouchLayout.IsOnStickSide);

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public PlayerController(InputState input)
    {
        _input = input;
    }

    /// <summary>Translation key of the line that explains the controls.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public static string HelpKey(InputState input) => input.UsingTouch ? "controls.touch" : input.IsGamePadConnected ? "controls.gamepad" : "controls.keyboard";

    /// <inheritdoc />
    public RunCommand GetCommand(StageRun run, float deltaSeconds) => new(
        Movement(),
        DropBomb: _input.Pressed(Keys.Space) || _input.Pressed(Buttons.A) || Tapped(TouchLayout.IsOnBomb),
        Select: DirectChoice() ?? TappedElement(),
        Cycle: Cycle());

    private NVector2 Movement()
    {
        // Read every frame, even with a key down, or the stick would miss a finger that leaves.
        var finger = Stick.Read(_input.Touches);
        var direction = NVector2.Zero;
        if (_input.IsDown(Keys.W) || _input.IsDown(Keys.Up) || _input.IsDown(Buttons.DPadUp))
        {
            direction.Y -= 1f;
        }

        if (_input.IsDown(Keys.S) || _input.IsDown(Keys.Down) || _input.IsDown(Buttons.DPadDown))
        {
            direction.Y += 1f;
        }

        if (_input.IsDown(Keys.A) || _input.IsDown(Keys.Left) || _input.IsDown(Buttons.DPadLeft))
        {
            direction.X -= 1f;
        }

        if (_input.IsDown(Keys.D) || _input.IsDown(Keys.Right) || _input.IsDown(Buttons.DPadRight))
        {
            direction.X += 1f;
        }

        if (direction != NVector2.Zero)
        {
            return direction;
        }

        if (finger != Vector2.Zero)
        {
            return new NVector2(finger.X, finger.Y);
        }

        // Stick Y is positive when pushed up; screen Y grows downward.
        var thumb = _input.Pad.ThumbSticks.Left;
        var stick = new NVector2(thumb.X, -thumb.Y);
        return stick.Length() < DeadZone ? NVector2.Zero : stick;
    }

    private Element? DirectChoice()
    {
        if (_input.Pressed(Keys.D1) || _input.Pressed(Keys.NumPad1))
        {
            return Element.Fire;
        }

        if (_input.Pressed(Keys.D2) || _input.Pressed(Keys.NumPad2))
        {
            return Element.Ice;
        }

        if (_input.Pressed(Keys.D3) || _input.Pressed(Keys.NumPad3))
        {
            return Element.Electric;
        }

        return _input.Pressed(Keys.D4) || _input.Pressed(Keys.NumPad4) ? Element.Air : null;
    }

    private int Cycle()
    {
        if (_input.Pressed(Keys.Q) || _input.Pressed(Buttons.LeftShoulder))
        {
            return -1;
        }

        return _input.Pressed(Keys.E) || _input.Pressed(Buttons.RightShoulder) ? 1 : 0;
    }

    private Element? TappedElement()
    {
        foreach (var touch in _input.Touches)
        {
            if (touch.Started && TouchLayout.SlotAt(touch.Position) is { } index)
            {
                return Enum.GetValues<Element>()[index];
            }
        }

        return null;
    }

    private bool Tapped(Func<Vector2, bool> isOnButton)
    {
        foreach (var touch in _input.Touches)
        {
            if (touch.Started && isOnButton(touch.Position))
            {
                return true;
            }
        }

        return false;
    }
}
