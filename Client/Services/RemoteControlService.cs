using CrackBolfer.Shared.Models;
using System.Runtime.InteropServices;

namespace CrackBolfer.Client.Services
{
    public class RemoteControlService
    {
        [DllImport("user32.dll")]
        private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);

        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int x, int y);

        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int x;
            public int y;
        }

        // Constantes para mouse
        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const uint MOUSEEVENTF_LEFTUP = 0x0004;
        private const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
        private const uint MOUSEEVENTF_RIGHTUP = 0x0010;
        private const uint MOUSEEVENTF_MIDDLEDOWN = 0x0020;
        private const uint MOUSEEVENTF_MIDDLEUP = 0x0040;
        private const uint MOUSEEVENTF_WHEEL = 0x0800;
        private const uint MOUSEEVENTF_ABSOLUTE = 0x8000;
        private const uint MOUSEEVENTF_MOVE = 0x0001;

        // Constantes para teclado
        private const uint KEYEVENTF_KEYDOWN = 0x0000;
        private const uint KEYEVENTF_KEYUP = 0x0002;
        private const uint KEYEVENTF_EXTENDEDKEY = 0x0001;

        // Constantes para janelas
        private const int SW_SHOW = 5;
        private const int SW_HIDE = 0;

        public async Task<RemoteControlResponse> ExecuteActionAsync(RemoteControlRequest request)
        {
            return await Task.Run(() =>
            {
                try
                {
                    if (request.Type == "mouse" && request.MouseAction != null)
                    {
                        return ExecuteMouseAction(request.MouseAction);
                    }
                    else if (request.Type == "keyboard" && request.KeyboardAction != null)
                    {
                        return ExecuteKeyboardAction(request.KeyboardAction);
                    }
                    else
                    {
                        return new RemoteControlResponse
                        {
                            Success = false,
                            ErrorMessage = "Tipo de ação inválido"
                        };
                    }
                }
                catch (Exception ex)
                {
                    return new RemoteControlResponse
                    {
                        Success = false,
                        ErrorMessage = ex.Message
                    };
                }
            });
        }

        private RemoteControlResponse ExecuteMouseAction(MouseAction action)
        {
            try
            {
                switch (action.Action)
                {
                    case MouseActionType.Move:
                        SetCursorPos(action.X, action.Y);
                        break;

                    case MouseActionType.Click:
                        SetCursorPos(action.X, action.Y);
                        mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
                        Thread.Sleep(50);
                        mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, UIntPtr.Zero);
                        break;

                    case MouseActionType.DoubleClick:
                        SetCursorPos(action.X, action.Y);
                        mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
                        mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, UIntPtr.Zero);
                        Thread.Sleep(50);
                        mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
                        mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, UIntPtr.Zero);
                        break;

                    case MouseActionType.RightClick:
                        SetCursorPos(action.X, action.Y);
                        mouse_event(MOUSEEVENTF_RIGHTDOWN, 0, 0, 0, UIntPtr.Zero);
                        Thread.Sleep(50);
                        mouse_event(MOUSEEVENTF_RIGHTUP, 0, 0, 0, UIntPtr.Zero);
                        break;

                    case MouseActionType.Scroll:
                        SetCursorPos(action.X, action.Y);
                        mouse_event(MOUSEEVENTF_WHEEL, 0, 0, (uint)action.ScrollDelta, UIntPtr.Zero);
                        break;

                    case MouseActionType.Drag:
                        SetCursorPos(action.X, action.Y);
                        mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
                        // O drag seria implementado com movimento contínuo
                        break;

                    default:
                        return new RemoteControlResponse
                        {
                            Success = false,
                            ErrorMessage = "Ação de mouse não suportada"
                        };
                }

                return new RemoteControlResponse { Success = true };
            }
            catch (Exception ex)
            {
                return new RemoteControlResponse
                {
                    Success = false,
                    ErrorMessage = $"Erro na ação de mouse: {ex.Message}"
                };
            }
        }

        private RemoteControlResponse ExecuteKeyboardAction(KeyboardAction action)
        {
            try
            {
                uint flags = KEYEVENTF_KEYDOWN;
                if (action.IsExtendedKey)
                {
                    flags |= KEYEVENTF_EXTENDEDKEY;
                }

                switch (action.Action)
                {
                    case KeyboardActionType.KeyDown:
                        keybd_event((byte)action.VirtualKeyCode, 0, flags, UIntPtr.Zero);
                        break;

                    case KeyboardActionType.KeyUp:
                        keybd_event((byte)action.VirtualKeyCode, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
                        break;

                    case KeyboardActionType.KeyPress:
                        keybd_event((byte)action.VirtualKeyCode, 0, flags, UIntPtr.Zero);
                        Thread.Sleep(50);
                        keybd_event((byte)action.VirtualKeyCode, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
                        break;

                    case KeyboardActionType.TextInput:
                        if (!string.IsNullOrEmpty(action.Text))
                        {
                            foreach (char c in action.Text)
                            {
                                SendKeys.Send(c.ToString());
                                Thread.Sleep(10);
                            }
                        }
                        break;

                    default:
                        return new RemoteControlResponse
                        {
                            Success = false,
                            ErrorMessage = "Ação de teclado não suportada"
                        };
                }

                return new RemoteControlResponse { Success = true };
            }
            catch (Exception ex)
            {
                return new RemoteControlResponse
                {
                    Success = false,
                    ErrorMessage = $"Erro na ação de teclado: {ex.Message}"
                };
            }
        }

        public async Task<RemoteControlResponse> MoveMouseAsync(int x, int y)
        {
            return await Task.Run(() =>
            {
                try
                {
                    SetCursorPos(x, y);
                    return new RemoteControlResponse { Success = true };
                }
                catch (Exception ex)
                {
                    return new RemoteControlResponse
                    {
                        Success = false,
                        ErrorMessage = ex.Message
                    };
                }
            });
        }

        public async Task<RemoteControlResponse> ClickAsync(int x, int y, MouseButton button = MouseButton.Left)
        {
            var action = new MouseAction
            {
                Action = button == MouseButton.Left ? MouseActionType.Click : MouseActionType.RightClick,
                X = x,
                Y = y,
                Button = button
            };

            return await ExecuteActionAsync(new RemoteControlRequest
            {
                Type = "mouse",
                MouseAction = action
            });
        }

        public async Task<RemoteControlResponse> SendKeyAsync(int virtualKeyCode, bool isExtended = false)
        {
            var action = new KeyboardAction
            {
                Action = KeyboardActionType.KeyPress,
                VirtualKeyCode = virtualKeyCode,
                IsExtendedKey = isExtended
            };

            return await ExecuteActionAsync(new RemoteControlRequest
            {
                Type = "keyboard",
                KeyboardAction = action
            });
        }
    }
}
