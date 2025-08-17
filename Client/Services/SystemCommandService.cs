using CrackBolfer.Shared.Models;
using System.Diagnostics;

namespace CrackBolfer.Client.Services
{
    public class SystemCommandService
    {
        public async Task<SystemCommandResponse> ExecuteCommandAsync(SystemCommand command)
        {
            return await Task.Run(() =>
            {
                try
                {
                    var startInfo = new ProcessStartInfo
                    {
                        FileName = command.Command,
                        Arguments = command.Arguments ?? string.Empty,
                        WorkingDirectory = command.WorkingDirectory ?? Environment.CurrentDirectory,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = command.Hidden,
                        WindowStyle = command.Hidden ? ProcessWindowStyle.Hidden : ProcessWindowStyle.Normal
                    };

                    if (command.RunAsAdmin)
                    {
                        startInfo.Verb = "runas";
                    }

                    var stopwatch = Stopwatch.StartNew();
                    using var process = new Process { StartInfo = startInfo };
                    
                    process.Start();
                    
                    var output = process.StandardOutput.ReadToEnd();
                    var error = process.StandardError.ReadToEnd();
                    
                    var completed = process.WaitForExit(command.Timeout);
                    stopwatch.Stop();

                    if (!completed)
                    {
                        try
                        {
                            process.Kill();
                        }
                        catch
                        {
                            // Ignorar erros ao matar processo
                        }

                        return new SystemCommandResponse
                        {
                            Success = false,
                            ErrorMessage = "Comando excedeu o tempo limite",
                            ExecutionTime = stopwatch.Elapsed
                        };
                    }

                    return new SystemCommandResponse
                    {
                        Success = process.ExitCode == 0,
                        Output = output,
                        Error = error,
                        ExitCode = process.ExitCode,
                        ExecutionTime = stopwatch.Elapsed
                    };
                }
                catch (Exception ex)
                {
                    return new SystemCommandResponse
                    {
                        Success = false,
                        ErrorMessage = ex.Message
                    };
                }
            });
        }

        public async Task<ProcessListResponse> GetProcessListAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    var processes = new List<ProcessInfo>();
                    var runningProcesses = Process.GetProcesses();

                    foreach (var process in runningProcesses)
                    {
                        try
                        {
                            var processInfo = new ProcessInfo
                            {
                                ProcessId = process.Id,
                                ProcessName = process.ProcessName,
                                WindowTitle = process.MainWindowTitle,
                                IsVisible = !string.IsNullOrEmpty(process.MainWindowTitle),
                                StartTime = process.StartTime,
                                MemoryUsage = process.WorkingSet64,
                                CpuUsage = 0 // Seria calculado com PerformanceCounter
                            };

                            processes.Add(processInfo);
                        }
                        catch
                        {
                            // Ignorar processos que não podem ser acessados
                        }
                    }

                    return new ProcessListResponse
                    {
                        Success = true,
                        Processes = processes
                    };
                }
                catch (Exception ex)
                {
                    return new ProcessListResponse
                    {
                        Success = false,
                        ErrorMessage = ex.Message
                    };
                }
            });
        }

        public async Task<SystemCommandResponse> KillProcessAsync(int processId)
        {
            return await Task.Run(() =>
            {
                try
                {
                    var process = Process.GetProcessById(processId);
                    process.Kill();
                    process.WaitForExit(5000); // Aguardar até 5 segundos

                    return new SystemCommandResponse
                    {
                        Success = true,
                        Output = $"Processo {processId} finalizado com sucesso"
                    };
                }
                catch (Exception ex)
                {
                    return new SystemCommandResponse
                    {
                        Success = false,
                        ErrorMessage = ex.Message
                    };
                }
            });
        }

        public async Task<SystemCommandResponse> StartProcessAsync(string processPath, string? arguments = null, bool hidden = true)
        {
            var command = new SystemCommand
            {
                Command = processPath,
                Arguments = arguments,
                Hidden = hidden,
                RunAsAdmin = false
            };

            return await ExecuteCommandAsync(command);
        }

        public async Task<SystemCommandResponse> ExecutePowerShellAsync(string script, bool runAsAdmin = false)
        {
            var command = new SystemCommand
            {
                Command = "powershell.exe",
                Arguments = $"-ExecutionPolicy Bypass -Command \"{script}\"",
                Hidden = false,
                RunAsAdmin = runAsAdmin
            };

            return await ExecuteCommandAsync(command);
        }

        public async Task<SystemCommandResponse> ExecuteCmdAsync(string command, bool runAsAdmin = false)
        {
            var systemCommand = new SystemCommand
            {
                Command = "cmd.exe",
                Arguments = $"/c {command}",
                Hidden = false,
                RunAsAdmin = runAsAdmin
            };

            return await ExecuteCommandAsync(systemCommand);
        }

        public async Task<SystemCommandResponse> GetSystemInfoAsync()
        {
            var command = new SystemCommand
            {
                Command = "systeminfo",
                Hidden = false,
                RunAsAdmin = false
            };

            return await ExecuteCommandAsync(command);
        }

        public async Task<SystemCommandResponse> GetNetworkInfoAsync()
        {
            var command = new SystemCommand
            {
                Command = "ipconfig",
                Arguments = "/all",
                Hidden = false,
                RunAsAdmin = false
            };

            return await ExecuteCommandAsync(command);
        }

        public async Task<SystemCommandResponse> GetServiceListAsync()
        {
            var command = new SystemCommand
            {
                Command = "sc",
                Arguments = "query type= service state= all",
                Hidden = false,
                RunAsAdmin = false
            };

            return await ExecuteCommandAsync(command);
        }
    }
}
