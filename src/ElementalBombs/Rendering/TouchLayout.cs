using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ElementalBombs.Input;

namespace ElementalBombs.Rendering;

/// <summary>Buttons that menus show on the screen for fingers, like the ones of an arcade cabinet.</summary>
public enum MenuButton
{
    /// <summary>Previous row.</summary>
    Up,

    /// <summary>Next row.</summary>
    Down,

    /// <summary>Previous value of the row.</summary>
    Left,

    /// <summary>Next value of the row.</summary>
    Right,

    /// <summary>Choose the row.</summary>
    Confirm,

    /// <summary>Leave the screen.</summary>
    Back,
}

/// <summary>
/// Where the on-screen buttons of the touch controls sit, on the 1280x720 virtual screen.
/// Shared by the drawing and the input, so what is seen is what is touched.
/// </summary>
public static class TouchLayout
{
    /// <summary>Center of the pause button: in the corner, on the bar.</summary>
    public static readonly Vector2 Pause = new(1240f, 41f);

    /// <summary>Drawn radius of the pause button.</summary>
    public const float PauseRadius = 28f;

    /// <summary>Center of the bomb button: under the right thumb, below the elements.</summary>
    public static readonly Vector2 Bomb = new(1198f, 640f);

    /// <summary>Drawn radius of the bomb button.</summary>
    public const float BombRadius = 68f;

    /// <summary>Where the stick is drawn while nobody holds it: below the combinations.</summary>
    public static readonly Vector2 StickHome = new(81f, 640f);

    /// <summary>Height of an element in the side panel, with the gap below it.</summary>
    public const float SlotHeight = 118f;

    /// <summary>
    /// Area of an element in the side panel. The bombs change sides with a finger: the left thumb
    /// only walks, and the right one chooses the element and drops the bomb.
    /// </summary>
    /// <param name="index">Position of the element, from 0.</param>
    /// <param name="onTheRight">True with a finger.</param>
    public static Rectangle Slot(int index, bool onTheRight) => new(
        onTheRight ? ArenaLayout.Bounds.Right + 10 : 8,
        (int)(ArenaLayout.Top + index * SlotHeight),
        ArenaLayout.Left - 18,
        (int)SlotHeight - 10);

    /// <summary>True if a finger that lands here takes the stick: anywhere on the left half, below the bar.</summary>
    /// <param name="point">Position on the virtual screen; negative on the black bars.</param>
    public static bool IsOnStickSide(Vector2 point) => point.X < GameInfo.VirtualWidth / 2f && point.Y > ArenaLayout.HudHeight;

    /// <summary>True if a point touches the bomb button. Its whole corner counts, up to the edge of the phone.</summary>
    /// <param name="point">Position on the virtual screen.</param>
    public static bool IsOnBomb(Vector2 point) =>
        Vector2.Distance(point, Bomb) <= BombRadius + Margin && point.Y > Slot(3, onTheRight: true).Bottom
        || (point.X > ArenaLayout.Bounds.Right && point.Y > Slot(3, onTheRight: true).Bottom);

    /// <summary>The element whose box a finger touches, or null.</summary>
    /// <param name="point">Position on the virtual screen.</param>
    public static int? SlotAt(Vector2 point)
    {
        for (var i = 0; i < 4; i++)
        {
            var slot = Slot(i, onTheRight: true);
            if (point.X >= slot.Left && point.Y >= slot.Top && point.Y <= slot.Bottom)
            {
                return i;
            }
        }

        return null;
    }

    /// <summary>Center of the directional pad of the menus: under the left thumb, beside the rows.</summary>
    public static readonly Vector2 MenuPad = new(106f, 420f);

    /// <summary>Drawn radius of the directional pad.</summary>
    public const float MenuPadRadius = 96f;

    /// <summary>Center of the button that chooses the row: under the right thumb.</summary>
    public static readonly Vector2 MenuConfirm = new(1174f, 450f);

    /// <summary>Drawn radius of the button that chooses the row.</summary>
    public const float MenuConfirmRadius = 70f;

    /// <summary>Center of the button that leaves the screen: above the other one, and smaller.</summary>
    public static readonly Vector2 MenuBack = new(1174f, 290f);

    /// <summary>Drawn radius of the button that leaves the screen.</summary>
    public const float MenuBackRadius = 46f;

    /// <summary>How far down the menu buttons go on screens with something to read above a menu at the bottom.</summary>
    public const float LowMenuShift = 176f;

    /// <summary>The middle of the pad has no direction, so an indecisive tap does nothing.</summary>
    private const float MenuPadDeadZone = 18f;

    /// <summary>Fingers are imprecise: buttons react a little outside their drawing.</summary>
    private const float Margin = 22f;

    /// <summary>True if a point touches the pause button.</summary>
    /// <param name="point">Position on the virtual screen.</param>
    public static bool IsOnPause(Vector2 point) => Vector2.Distance(point, Pause) <= PauseRadius + Margin;

    /// <summary>The menu button that a finger has just pressed, or null.</summary>
    /// <param name="touches">Fingers currently on the screen.</param>
    /// <param name="shift">How far down the buttons are drawn (0 or <see cref="LowMenuShift"/>).</param>
    public static MenuButton? PressedMenuButton(IReadOnlyList<TouchPoint> touches, float shift = 0f)
    {
        foreach (var touch in touches)
        {
            if (touch.Started && MenuButtonAt(touch.Position - new Vector2(0f, shift)) is { } button)
            {
                return button;
            }
        }

        return null;
    }

    /// <summary>
    /// The menu button at a point, or null. The pad is one large circle: the direction is the
    /// side of its center that was touched, so there are no gaps between the arrows.
    /// </summary>
    /// <param name="point">Position on the virtual screen, for buttons that are not shifted.</param>
    public static MenuButton? MenuButtonAt(Vector2 point)
    {
        if (Vector2.Distance(point, MenuConfirm) <= MenuConfirmRadius + Margin)
        {
            return MenuButton.Confirm;
        }

        if (Vector2.Distance(point, MenuBack) <= MenuBackRadius + Margin)
        {
            return MenuButton.Back;
        }

        var side = point - MenuPad;
        if (side.Length() is < MenuPadDeadZone or > MenuPadRadius)
        {
            return null;
        }

        return MathF.Abs(side.X) > MathF.Abs(side.Y)
            ? side.X < 0f ? MenuButton.Left : MenuButton.Right
            : side.Y < 0f ? MenuButton.Up : MenuButton.Down;
    }
}
