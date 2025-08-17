namespace CrackBolfer.Shared.Models
{
    public class MouseAction
    {
        public MouseActionType Action { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public MouseButton Button { get; set; }
        public int ScrollDelta { get; set; }
    }

    public enum MouseActionType
    {
        Move,
        Click,
        DoubleClick,
        RightClick,
        Scroll,
        Drag
    }

    public enum MouseButton
    {
        Left,
        Right,
        Middle
    }

    public class KeyboardAction
    {
        public KeyboardActionType Action { get; set; }
        public int VirtualKeyCode { get; set; }
        public string? Text { get; set; }
        public bool IsExtendedKey { get; set; }
        public ModifierKeys Modifiers { get; set; }
    }

    public enum KeyboardActionType
    {
        KeyDown,
        KeyUp,
        KeyPress,
        TextInput
    }

    [Flags]
    public enum ModifierKeys
    {
        None = 0,
        Alt = 1,
        Control = 2,
        Shift = 4,
        Windows = 8
    }

    public class RemoteControlRequest
    {
        public string Type { get; set; } = string.Empty; // "mouse" or "keyboard"
        public MouseAction? MouseAction { get; set; }
        public KeyboardAction? KeyboardAction { get; set; }
    }

    public class RemoteControlResponse
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
