using CrackBolfer.Backend.Services;
using Microsoft.AspNetCore.SignalR;

namespace CrackBolfer.Backend.Hubs
{
    public class RemoteControlHub : Hub
    {
        private readonly ClientManagerService _clientManager;

        public RemoteControlHub(ClientManagerService clientManager)
        {
            _clientManager = clientManager;
        }

        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
            await Clients.Caller.SendAsync("Connected", "Conectado ao servidor de controle remoto");
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
        }

        public async Task ConnectToClient(string ipAddress, int port = 8888)
        {
            try
            {
                var success = await _clientManager.ConnectToClientAsync(ipAddress, port);
                
                if (success)
                {
                    await Clients.Caller.SendAsync("ClientConnected", ipAddress, port);
                    await Clients.All.SendAsync("ClientListUpdated", _clientManager.GetConnectedClients());
                }
                else
                {
                    await Clients.Caller.SendAsync("ConnectionFailed", ipAddress, port);
                }
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", ex.Message);
            }
        }

        public async Task DisconnectFromClient(string clientId)
        {
            try
            {
                var success = await _clientManager.DisconnectFromClientAsync(clientId);
                
                if (success)
                {
                    await Clients.Caller.SendAsync("ClientDisconnected", clientId);
                    await Clients.All.SendAsync("ClientListUpdated", _clientManager.GetConnectedClients());
                }
                else
                {
                    await Clients.Caller.SendAsync("DisconnectionFailed", clientId);
                }
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", ex.Message);
            }
        }

        public async Task GetConnectedClients()
        {
            try
            {
                var clients = _clientManager.GetConnectedClients();
                await Clients.Caller.SendAsync("ClientList", clients);
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", ex.Message);
            }
        }

        public async Task CaptureScreen(string clientId, int quality = 80, bool includeCursor = true)
        {
            try
            {
                var request = new CrackBolfer.Shared.Models.ScreenCaptureRequest
                {
                    Quality = quality,
                    IncludeCursor = includeCursor
                };

                var response = await _clientManager.CaptureScreenAsync(clientId, request);
                
                if (response.Success && response.Capture != null)
                {
                    await Clients.Caller.SendAsync("ScreenCapture", clientId, response.Capture);
                }
                else
                {
                    await Clients.Caller.SendAsync("ScreenCaptureFailed", clientId, response.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", ex.Message);
            }
        }

        public async Task ExecuteMouseAction(string clientId, string action, int x, int y, string button = "left")
        {
            try
            {
                var mouseAction = new CrackBolfer.Shared.Models.MouseAction
                {
                    Action = ParseMouseAction(action),
                    X = x,
                    Y = y,
                    Button = ParseMouseButton(button)
                };

                var request = new CrackBolfer.Shared.Models.RemoteControlRequest
                {
                    Type = "mouse",
                    MouseAction = mouseAction
                };

                var response = await _clientManager.ExecuteRemoteControlAsync(clientId, request);
                
                if (response.Success)
                {
                    await Clients.Caller.SendAsync("MouseActionExecuted", clientId, action);
                }
                else
                {
                    await Clients.Caller.SendAsync("MouseActionFailed", clientId, response.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", ex.Message);
            }
        }

        public async Task ExecuteKeyboardAction(string clientId, string action, int keyCode, string? text = null)
        {
            try
            {
                var keyboardAction = new CrackBolfer.Shared.Models.KeyboardAction
                {
                    Action = ParseKeyboardAction(action),
                    VirtualKeyCode = keyCode,
                    Text = text
                };

                var request = new CrackBolfer.Shared.Models.RemoteControlRequest
                {
                    Type = "keyboard",
                    KeyboardAction = keyboardAction
                };

                var response = await _clientManager.ExecuteRemoteControlAsync(clientId, request);
                
                if (response.Success)
                {
                    await Clients.Caller.SendAsync("KeyboardActionExecuted", clientId, action);
                }
                else
                {
                    await Clients.Caller.SendAsync("KeyboardActionFailed", clientId, response.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", ex.Message);
            }
        }

        public async Task ExecuteSystemCommand(string clientId, string command, string? arguments = null, bool runAsAdmin = false)
        {
            try
            {
                var systemCommand = new CrackBolfer.Shared.Models.SystemCommand
                {
                    Command = command,
                    Arguments = arguments,
                    RunAsAdmin = runAsAdmin,
                    Hidden = true
                };

                var response = await _clientManager.ExecuteSystemCommandAsync(clientId, systemCommand);
                
                if (response.Success)
                {
                    await Clients.Caller.SendAsync("SystemCommandExecuted", clientId, response);
                }
                else
                {
                    await Clients.Caller.SendAsync("SystemCommandFailed", clientId, response.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", ex.Message);
            }
        }

        public async Task ExecuteBypass(string clientId, string bypassType, bool deepClean = false)
        {
            try
            {
                var operation = new CrackBolfer.Shared.Models.BypassOperation
                {
                    Type = ParseBypassType(bypassType),
                    DeepClean = deepClean
                };

                var response = await _clientManager.ExecuteBypassAsync(clientId, operation);
                
                if (response.Success)
                {
                    await Clients.Caller.SendAsync("BypassExecuted", clientId, response);
                }
                else
                {
                    await Clients.Caller.SendAsync("BypassFailed", clientId, response.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", ex.Message);
            }
        }

        public async Task GetSystemInfo(string clientId)
        {
            try
            {
                var response = await _clientManager.GetSystemInfoAsync(clientId);
                
                if (response.Success)
                {
                    await Clients.Caller.SendAsync("SystemInfo", clientId, response.SystemInfo);
                }
                else
                {
                    await Clients.Caller.SendAsync("SystemInfoFailed", clientId, response.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", ex.Message);
            }
        }

        private CrackBolfer.Shared.Models.MouseActionType ParseMouseAction(string action)
        {
            return action.ToLower() switch
            {
                "click" => CrackBolfer.Shared.Models.MouseActionType.Click,
                "doubleclick" => CrackBolfer.Shared.Models.MouseActionType.DoubleClick,
                "rightclick" => CrackBolfer.Shared.Models.MouseActionType.RightClick,
                "move" => CrackBolfer.Shared.Models.MouseActionType.Move,
                "scroll" => CrackBolfer.Shared.Models.MouseActionType.Scroll,
                "drag" => CrackBolfer.Shared.Models.MouseActionType.Drag,
                _ => CrackBolfer.Shared.Models.MouseActionType.Click
            };
        }

        private CrackBolfer.Shared.Models.MouseButton ParseMouseButton(string button)
        {
            return button.ToLower() switch
            {
                "right" => CrackBolfer.Shared.Models.MouseButton.Right,
                "middle" => CrackBolfer.Shared.Models.MouseButton.Middle,
                _ => CrackBolfer.Shared.Models.MouseButton.Left
            };
        }

        private CrackBolfer.Shared.Models.KeyboardActionType ParseKeyboardAction(string action)
        {
            return action.ToLower() switch
            {
                "keydown" => CrackBolfer.Shared.Models.KeyboardActionType.KeyDown,
                "keyup" => CrackBolfer.Shared.Models.KeyboardActionType.KeyUp,
                "keypress" => CrackBolfer.Shared.Models.KeyboardActionType.KeyPress,
                "textinput" => CrackBolfer.Shared.Models.KeyboardActionType.TextInput,
                _ => CrackBolfer.Shared.Models.KeyboardActionType.KeyPress
            };
        }

        private CrackBolfer.Shared.Models.BypassType ParseBypassType(string bypassType)
        {
            return bypassType.ToLower() switch
            {
                "cleareventlogs" => CrackBolfer.Shared.Models.BypassType.ClearEventLogs,
                "cleartempfiles" => CrackBolfer.Shared.Models.BypassType.ClearTempFiles,
                "clearrecentfiles" => CrackBolfer.Shared.Models.BypassType.ClearRecentFiles,
                "clearbrowserhistory" => CrackBolfer.Shared.Models.BypassType.ClearBrowserHistory,
                "clearwindowslogs" => CrackBolfer.Shared.Models.BypassType.ClearWindowsLogs,
                "clearregistrytraces" => CrackBolfer.Shared.Models.BypassType.ClearRegistryTraces,
                "clearnetworktraces" => CrackBolfer.Shared.Models.BypassType.ClearNetworkTraces,
                "clearalltraces" => CrackBolfer.Shared.Models.BypassType.ClearAllTraces,
                _ => CrackBolfer.Shared.Models.BypassType.ClearAllTraces
            };
        }
    }
}
