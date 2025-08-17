using CrackBolfer.Client.Services;
using CrackBolfer.Shared.Models;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Newtonsoft.Json;

namespace CrackBolfer.Client.Services
{
    public class MainService
    {
        private readonly ScreenCaptureService _screenCaptureService;
        private readonly RemoteControlService _remoteControlService;
        private readonly SystemCommandService _systemCommandService;
        private readonly BypassService _bypassService;
        private readonly TcpListener _listener;
        private readonly List<TcpClient> _clients;
        private bool _isRunning;

        public MainService()
        {
            _screenCaptureService = new ScreenCaptureService();
            _remoteControlService = new RemoteControlService();
            _systemCommandService = new SystemCommandService();
            _bypassService = new BypassService();
            _listener = new TcpListener(IPAddress.Any, 8888); // Porta padrão
            _clients = new List<TcpClient>();
        }

        public void Start()
        {
            try
            {
                _isRunning = true;
                _listener.Start();
                
                // Iniciar thread para aceitar conexões
                Task.Run(AcceptClientsAsync);
                
                Console.WriteLine("Cliente CrackBolfer iniciado na porta 8888");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao iniciar serviço: {ex.Message}");
            }
        }

        public void Stop()
        {
            _isRunning = false;
            _listener.Stop();
            
            foreach (var client in _clients)
            {
                client.Close();
            }
            _clients.Clear();
        }

        private async Task AcceptClientsAsync()
        {
            while (_isRunning)
            {
                try
                {
                    var client = await _listener.AcceptTcpClientAsync();
                    _clients.Add(client);
                    
                    // Iniciar thread para cada cliente
                    _ = Task.Run(() => HandleClientAsync(client));
                }
                catch (Exception ex)
                {
                    if (_isRunning)
                    {
                        Console.WriteLine($"Erro ao aceitar cliente: {ex.Message}");
                    }
                }
            }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            try
            {
                var stream = client.GetStream();
                var buffer = new byte[4096];
                
                while (client.Connected && _isRunning)
                {
                    var bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;
                    
                    var message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    var response = await ProcessMessageAsync(message);
                    
                    if (response != null)
                    {
                        var responseBytes = Encoding.UTF8.GetBytes(response);
                        await stream.WriteAsync(responseBytes);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao processar cliente: {ex.Message}");
            }
            finally
            {
                _clients.Remove(client);
                client.Close();
            }
        }

        private async Task<string?> ProcessMessageAsync(string message)
        {
            try
            {
                // Tentar deserializar como comando genérico
                var command = JsonConvert.DeserializeObject<dynamic>(message);
                var commandType = command?.type?.ToString();
                
                return commandType switch
                {
                    "screen_capture" => await HandleScreenCaptureAsync(message),
                    "remote_control" => await HandleRemoteControlAsync(message),
                    "system_command" => await HandleSystemCommandAsync(message),
                    "bypass" => await HandleBypassAsync(message),
                    "system_info" => await HandleSystemInfoAsync(),
                    _ => JsonConvert.SerializeObject(new { error = "Comando desconhecido" })
                };
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new { error = ex.Message });
            }
        }

        private async Task<string> HandleScreenCaptureAsync(string message)
        {
            try
            {
                var request = JsonConvert.DeserializeObject<ScreenCaptureRequest>(message);
                var capture = await _screenCaptureService.CaptureScreenAsync(request);
                
                var response = new ScreenCaptureResponse
                {
                    Success = true,
                    Capture = capture
                };
                
                return JsonConvert.SerializeObject(response);
            }
            catch (Exception ex)
            {
                var response = new ScreenCaptureResponse
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
                
                return JsonConvert.SerializeObject(response);
            }
        }

        private async Task<string> HandleRemoteControlAsync(string message)
        {
            try
            {
                var request = JsonConvert.DeserializeObject<RemoteControlRequest>(message);
                var result = await _remoteControlService.ExecuteActionAsync(request);
                
                return JsonConvert.SerializeObject(result);
            }
            catch (Exception ex)
            {
                var response = new RemoteControlResponse
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
                
                return JsonConvert.SerializeObject(response);
            }
        }

        private async Task<string> HandleSystemCommandAsync(string message)
        {
            try
            {
                var command = JsonConvert.DeserializeObject<SystemCommand>(message);
                var result = await _systemCommandService.ExecuteCommandAsync(command);
                
                return JsonConvert.SerializeObject(result);
            }
            catch (Exception ex)
            {
                var response = new SystemCommandResponse
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
                
                return JsonConvert.SerializeObject(response);
            }
        }

        private async Task<string> HandleBypassAsync(string message)
        {
            try
            {
                var operation = JsonConvert.DeserializeObject<BypassOperation>(message);
                var result = await _bypassService.ExecuteBypassAsync(operation);
                
                return JsonConvert.SerializeObject(result);
            }
            catch (Exception ex)
            {
                var response = new BypassResponse
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
                
                return JsonConvert.SerializeObject(response);
            }
        }

        private async Task<string> HandleSystemInfoAsync()
        {
            try
            {
                var systemInfo = await _bypassService.GetSystemInfoAsync();
                var response = new SystemInfoResponse
                {
                    Success = true,
                    SystemInfo = systemInfo
                };
                
                return JsonConvert.SerializeObject(response);
            }
            catch (Exception ex)
            {
                var response = new SystemInfoResponse
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
                
                return JsonConvert.SerializeObject(response);
            }
        }
    }
}
