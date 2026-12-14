using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

// Leitura de teclado que funciona tanto com o Input antigo quanto com o novo Input System.
public static class GameInput
{
    enum Btn { Left, Right, Up, Down, Run, Jump, Confirm, Pause, Restart }

#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
    static bool K(Key k, bool down)
    {
        var kb = Keyboard.current;
        if (kb == null) return false;
        var c = kb[k];
        return down ? c.wasPressedThisFrame : c.isPressed;
    }
    static bool Check(Btn b, bool down)
    {
        switch (b)
        {
            case Btn.Left: return K(Key.A, down) || K(Key.LeftArrow, down);
            case Btn.Right: return K(Key.D, down) || K(Key.RightArrow, down);
            case Btn.Up: return K(Key.W, down) || K(Key.UpArrow, down);
            case Btn.Down: return K(Key.S, down) || K(Key.DownArrow, down);
            case Btn.Run: return K(Key.LeftShift, down) || K(Key.RightShift, down);
            case Btn.Jump: return K(Key.Space, down);
            case Btn.Confirm: return K(Key.Enter, down) || K(Key.NumpadEnter, down);
            case Btn.Pause: return K(Key.Escape, down) || K(Key.P, down);
            case Btn.Restart: return K(Key.R, down);
        }
        return false;
    }
#else
    static bool K(KeyCode k, bool down)
    {
        return down ? Input.GetKeyDown(k) : Input.GetKey(k);
    }
    static bool Check(Btn b, bool down)
    {
        switch (b)
        {
            case Btn.Left: return K(KeyCode.A, down) || K(KeyCode.LeftArrow, down);
            case Btn.Right: return K(KeyCode.D, down) || K(KeyCode.RightArrow, down);
            case Btn.Up: return K(KeyCode.W, down) || K(KeyCode.UpArrow, down);
            case Btn.Down: return K(KeyCode.S, down) || K(KeyCode.DownArrow, down);
            case Btn.Run: return K(KeyCode.LeftShift, down) || K(KeyCode.RightShift, down);
            case Btn.Jump: return K(KeyCode.Space, down);
            case Btn.Confirm: return K(KeyCode.Return, down) || K(KeyCode.KeypadEnter, down);
            case Btn.Pause: return K(KeyCode.Escape, down) || K(KeyCode.P, down);
            case Btn.Restart: return K(KeyCode.R, down);
        }
        return false;
    }
#endif

    public static bool Left { get { return Check(Btn.Left, false); } }
    public static bool Right { get { return Check(Btn.Right, false); } }
    public static bool Up { get { return Check(Btn.Up, false); } }
    public static bool Down { get { return Check(Btn.Down, false); } }
    public static bool Run { get { return Check(Btn.Run, false); } }
    public static bool JumpHeld { get { return Check(Btn.Jump, false); } }
    public static bool JumpPressed { get { return Check(Btn.Jump, true); } }
    public static bool ConfirmPressed { get { return Check(Btn.Confirm, true); } }
    public static bool PausePressed { get { return Check(Btn.Pause, true); } }
    public static bool RestartPressed { get { return Check(Btn.Restart, true); } }
}
