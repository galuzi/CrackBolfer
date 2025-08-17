using CrackBolfer.Shared.Models;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Newtonsoft.Json;

namespace CrackBolfer.Backend.Services
{
    public class ClientManagerService
    {
        private readonly Dictionary<string, TcpClient> _clients;
        private readonly Dictionary<string, ClientInfo> _clientInfo;
        private readonly object _lockObject = new object();
        private bool _isRunning;

        public ClientManagerService()
        {
            _clients = new Dictionary<string, TcpClient>();
            _clientInfo = new Dictionary<string, ClientInfo>();
        }

        public void Start()
        {
            _isRunning = true;
            Task.Run(MonitorClientsAsync);
        }

        public void Stop()
        {
            _isRunning = false;
            lock (_lockObject)
            {
                foreach (var client in _clients.Values)
                {
                    client.Close();
                }
                _clients.Clear();
                _clientInfo.Clear();
            }
        }

        public async Task<bool> ConnectToClientAsync(string ipAddress, int port = 8888)
        {
            try
            {
                var client = new TcpClient();
                await client.ConnectAsync(ipAddress, port);
                
                var clientId = $"{ipAddress}:{port}";
                
                lock (_lockObject)
                {
                    _clients[clientId] = client;
                    _clientInfo[clientId] = new ClientInfo
                    {
                        Id = clientId,
                        IpAddress = ipAddress,
                        Port = port,
                        ConnectedAt = DateTime.UtcNow,
                        LastSeen = DateTime.UtcNow,
                        Status = ClientStatus.Connected
                    };
                }

                // Iniciar monitoramento da conexão
                _ = Task.Run(() => MonitorClientConnectionAsync(clientId, client));
                
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao conectar com {ipAddress}:{port} - {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DisconnectFromClientAsync(string clientId)
        {
            lock (_lockObject)
            {
                if (_clients.TryGetValue(clientId, out var client))
                {
                    client.Close();
                    _clients.Remove(clientId);
                    _clientInfo.Remove(clientId);
                    return true;
                }
            }
            return false;
        }

        public List<ClientInfo> GetConnectedClients()
        {
            lock (_lockObject)
            {
                return _clientInfo.Values.ToList();
            }
        }

        public async Task<T?> SendCommandAsync<T>(string clientId, object command) where T : class
        {
            try
            {
                lock (_lockObject)
                {
                    if (!_clients.TryGetValue(clientId, out var client))
                    {
                        return null;
                    }

                    if (!client.Connected)
                    {
                        return null;
                    }
                }

                var jsonCommand = JsonConvert.SerializeObject(command);
                var commandBytes = Encoding.UTF8.GetBytes(jsonCommand);

                lock (_lockObject)
                {
                    if (_clients.TryGetValue(clientId, out var client))
                    {
                        var stream = client.GetStream();
                        stream.Write(commandBytes, 0, commandBytes.Length);

                        // Ler resposta
                        var buffer = new byte[4096];
                        var bytesRead = stream.Read(buffer, 0, buffer.Length);
                        var response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                        return JsonConvert.DeserializeObject<T>(response);
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao enviar comando para {clientId}: {ex.Message}");
                return null;
            }
        }

        public async Task<ScreenCaptureResponse> CaptureScreenAsync(string clientId, ScreenCaptureRequest request)
        {
            var command = new
            {
                type = "screen_capture",
                quality = request.Quality,
                include_cursor = request.IncludeCursor,
                region = request.Region
            };

            return await SendCommandAsync<ScreenCaptureResponse>(clientId, command) 
                   ?? new ScreenCaptureResponse { Success = false, ErrorMessage = "Falha na comunicação" };
        }

        public async Task<RemoteControlResponse> ExecuteRemoteControlAsync(string clientId, RemoteControlRequest request)
        {
            var command = new
            {
                type = "remote_control",
                mouse_action = request.MouseAction,
                keyboard_action = request.KeyboardAction
            };

            return await SendCommandAsync<RemoteControlResponse>(clientId, command)
                   ?? new RemoteControlResponse { Success = false, ErrorMessage = "Falha na comunicação" };
        }

        public async Task<SystemCommandResponse> ExecuteSystemCommandAsync(string clientId, SystemCommand command)
        {
            var commandObj = new
            {
                type = "system_command",
                command = command.Command,
                arguments = command.Arguments,
                working_directory = command.WorkingDirectory,
                run_as_admin = command.RunAsAdmin,
                hidden = command.Hidden,
                timeout = command.Timeout
            };

            return await SendCommandAsync<SystemCommandResponse>(clientId, commandObj)
                   ?? new SystemCommandResponse { Success = false, ErrorMessage = "Falha na comunicação" };
        }

        public async Task<BypassResponse> ExecuteBypassAsync(string clientId, BypassOperation operation)
        {
            var command = new
            {
                type = "bypass",
                bypass_type = operation.Type.ToString(),
                target = operation.Target,
                deep_clean = operation.DeepClean,
                include_registry = operation.IncludeRegistry,
                include_event_logs = operation.IncludeEventLogs,
                include_temp_files = operation.IncludeTempFiles
            };

            return await SendCommandAsync<BypassResponse>(clientId, command)
                   ?? new BypassResponse { Success = false, ErrorMessage = "Falha na comunicação" };
        }

        public async Task<SystemInfoResponse> GetSystemInfoAsync(string clientId)
        {
            var command = new { type = "system_info" };
            return await SendCommandAsync<SystemInfoResponse>(clientId, command)
                   ?? new SystemInfoResponse { Success = false, ErrorMessage = "Falha na comunicação" };
        }

        private async Task MonitorClientConnectionAsync(string clientId, TcpClient client)
        {
            try
            {
                while (client.Connected && _isRunning)
                {
                    await Task.Delay(5000); // Verificar a cada 5 segundos
                    
                    lock (_lockObject)
                    {
                        if (_clientInfo.TryGetValue(clientId, out var info))
                        {
                            info.LastSeen = DateTime.UtcNow;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro no monitoramento da conexão {clientId}: {ex.Message}");
            }
            finally
            {
                // Cliente desconectado
                lock (_lockObject)
                {
                    if (_clientInfo.TryGetValue(clientId, out var info))
                    {
                        info.Status = ClientStatus.Disconnected;
                        info.DisconnectedAt = DateTime.UtcNow;
                    }
                }
            }
        }

        private async Task MonitorClientsAsync()
        {
            while (_isRunning)
            {
                try
                {
                    await Task.Delay(30000); // Verificar a cada 30 segundos
                    
                    lock (_lockObject)
                    {
                        var disconnectedClients = new List<string>();
                        
                        foreach (var kvp in _clients)
                        {
                            if (!kvp.Value.Connected)
                            {
                                disconnectedClients.Add(kvp.Key);
                            }
                        }

                        foreach (var clientId in disconnectedClients)
                        {
                            _clients.Remove(clientId);
                            if (_clientInfo.TryGetValue(clientId, out var info))
                            {
                                info.Status = ClientStatus.Disconnected;
                                info.DisconnectedAt = DateTime.UtcNow;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro no monitoramento de clientes: {ex.Message}");
                }
            }
        }
    }

    public class ClientInfo
    {
        public string Id { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public int Port { get; set; }
        public DateTime ConnectedAt { get; set; }
        public DateTime LastSeen { get; set; }
        public DateTime? DisconnectedAt { get; set; }
        public ClientStatus Status { get; set; }
        public string? ComputerName { get; set; }
        public string? UserName { get; set; }
        public string? OSVersion { get; set; }
    }

    public enum ClientStatus
    {
        Connected,
        Disconnected,
        Error
    }
}
