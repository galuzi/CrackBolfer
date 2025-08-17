using CrackBolfer.Shared.Models;
using System.Diagnostics;
using System.Security.Principal;
using Microsoft.Win32;

namespace CrackBolfer.Client.Services
{
    public class BypassService
    {
        public async Task<BypassResponse> ExecuteBypassAsync(BypassOperation operation)
        {
            return await Task.Run(() =>
            {
                try
                {
                    var stopwatch = Stopwatch.StartNew();
                    var cleanedItems = new List<string>();
                    var itemsCleaned = 0;

                    switch (operation.Type)
                    {
                        case BypassType.ClearEventLogs:
                            if (operation.IncludeEventLogs)
                            {
                                var eventLogs = ClearEventLogs();
                                cleanedItems.AddRange(eventLogs);
                                itemsCleaned += eventLogs.Count;
                            }
                            break;

                        case BypassType.ClearTempFiles:
                            if (operation.IncludeTempFiles)
                            {
                                var tempFiles = ClearTempFiles();
                                cleanedItems.AddRange(tempFiles);
                                itemsCleaned += tempFiles.Count;
                            }
                            break;

                        case BypassType.ClearRecentFiles:
                            var recentFiles = ClearRecentFiles();
                            cleanedItems.AddRange(recentFiles);
                            itemsCleaned += recentFiles.Count;
                            break;

                        case BypassType.ClearBrowserHistory:
                            var browserHistory = ClearBrowserHistory();
                            cleanedItems.AddRange(browserHistory);
                            itemsCleaned += browserHistory.Count;
                            break;

                        case BypassType.ClearWindowsLogs:
                            var windowsLogs = ClearWindowsLogs();
                            cleanedItems.AddRange(windowsLogs);
                            itemsCleaned += windowsLogs.Count;
                            break;

                        case BypassType.ClearRegistryTraces:
                            if (operation.IncludeRegistry)
                            {
                                var registryTraces = ClearRegistryTraces();
                                cleanedItems.AddRange(registryTraces);
                                itemsCleaned += registryTraces.Count;
                            }
                            break;

                        case BypassType.ClearNetworkTraces:
                            var networkTraces = ClearNetworkTraces();
                            cleanedItems.AddRange(networkTraces);
                            itemsCleaned += networkTraces.Count;
                            break;

                        case BypassType.ClearAllTraces:
                            var allTraces = ClearAllTraces();
                            cleanedItems.AddRange(allTraces);
                            itemsCleaned += allTraces.Count;
                            break;
                    }

                    stopwatch.Stop();

                    return new BypassResponse
                    {
                        Success = true,
                        CleanedItems = cleanedItems,
                        ItemsCleaned = itemsCleaned,
                        ExecutionTime = stopwatch.Elapsed
                    };
                }
                catch (Exception ex)
                {
                    return new BypassResponse
                    {
                        Success = false,
                        ErrorMessage = ex.Message
                    };
                }
            });
        }

        private List<string> ClearEventLogs()
        {
            var cleaned = new List<string>();
            try
            {
                var eventLogs = new string[] { "Application", "System", "Security" };
                foreach (var logName in eventLogs)
                {
                    try
                    {
                        var eventLog = new EventLog(logName);
                        eventLog.Clear();
                        eventLog.Close();
                        cleaned.Add($"EventLog: {logName}");
                    }
                    catch
                    {
                        // Ignorar logs que não podem ser limpos
                    }
                }
            }
            catch (Exception ex)
            {
                cleaned.Add($"Erro ao limpar EventLogs: {ex.Message}");
            }
            return cleaned;
        }

        private List<string> ClearTempFiles()
        {
            var cleaned = new List<string>();
            try
            {
                var tempPaths = new string[]
                {
                    Environment.GetEnvironmentVariable("TEMP") ?? "",
                    Environment.GetEnvironmentVariable("TMP") ?? "",
                    Path.Combine(Environment.GetEnvironmentVariable("WINDIR") ?? "", "Temp"),
                    Path.Combine(Environment.GetEnvironmentVariable("WINDIR") ?? "", "Prefetch")
                };

                foreach (var tempPath in tempPaths)
                {
                    if (Directory.Exists(tempPath))
                    {
                        try
                        {
                            var files = Directory.GetFiles(tempPath, "*", SearchOption.AllDirectories);
                            var dirs = Directory.GetDirectories(tempPath, "*", SearchOption.AllDirectories);

                            foreach (var file in files)
                            {
                                try
                                {
                                    File.Delete(file);
                                    cleaned.Add($"Arquivo: {file}");
                                }
                                catch
                                {
                                    // Ignorar arquivos que não podem ser deletados
                                }
                            }

                            foreach (var dir in dirs.Reverse())
                            {
                                try
                                {
                                    Directory.Delete(dir, true);
                                    cleaned.Add($"Diretório: {dir}");
                                }
                                catch
                                {
                                    // Ignorar diretórios que não podem ser deletados
                                }
                            }
                        }
                        catch
                        {
                            // Ignorar diretórios que não podem ser acessados
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                cleaned.Add($"Erro ao limpar arquivos temporários: {ex.Message}");
            }
            return cleaned;
        }

        private List<string> ClearRecentFiles()
        {
            var cleaned = new List<string>();
            try
            {
                var recentPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Recent));
                if (Directory.Exists(recentPath))
                {
                    var files = Directory.GetFiles(recentPath);
                    foreach (var file in files)
                    {
                        try
                        {
                            File.Delete(file);
                            cleaned.Add($"Arquivo recente: {file}");
                        }
                        catch
                        {
                            // Ignorar arquivos que não podem ser deletados
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                cleaned.Add($"Erro ao limpar arquivos recentes: {ex.Message}");
            }
            return cleaned;
        }

        private List<string> ClearBrowserHistory()
        {
            var cleaned = new List<string>();
            try
            {
                var chromePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Google\\Chrome\\User Data\\Default");
                var edgePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Microsoft\\Edge\\User Data\\Default");

                var browserPaths = new[] { chromePath, edgePath };
                var dataTypes = new[] { "History", "Cookies", "Web Data", "Login Data", "Cache" };

                foreach (var browserPath in browserPaths)
                {
                    if (Directory.Exists(browserPath))
                    {
                        foreach (var dataType in dataTypes)
                        {
                            var filePath = Path.Combine(browserPath, dataType);
                            if (File.Exists(filePath))
                            {
                                try
                                {
                                    File.Delete(filePath);
                                    cleaned.Add($"Browser data: {filePath}");
                                }
                                catch
                                {
                                    // Ignorar arquivos que não podem ser deletados
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                cleaned.Add($"Erro ao limpar histórico do navegador: {ex.Message}");
            }
            return cleaned;
        }

        private List<string> ClearWindowsLogs()
        {
            var cleaned = new List<string>();
            try
            {
                var logPaths = new string[]
                {
                    Path.Combine(Environment.GetEnvironmentVariable("WINDIR") ?? "", "Logs"),
                    Path.Combine(Environment.GetEnvironmentVariable("WINDIR") ?? "", "debug")
                };

                foreach (var logPath in logPaths)
                {
                    if (Directory.Exists(logPath))
                    {
                        try
                        {
                            var files = Directory.GetFiles(logPath, "*.log", SearchOption.AllDirectories);
                            foreach (var file in files)
                            {
                                try
                                {
                                    File.Delete(file);
                                    cleaned.Add($"Log do Windows: {file}");
                                }
                                catch
                                {
                                    // Ignorar arquivos que não podem ser deletados
                                }
                            }
                        }
                        catch
                        {
                            // Ignorar diretórios que não podem ser acessados
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                cleaned.Add($"Erro ao limpar logs do Windows: {ex.Message}");
            }
            return cleaned;
        }

        private List<string> ClearRegistryTraces()
        {
            var cleaned = new List<string>();
            try
            {
                var registryKeys = new string[]
                {
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\ComDlg32\OpenSavePidlMRU",
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\ComDlg32\LastVisitedPidlMRU",
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\RunMRU",
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\TypedPaths"
                };

                foreach (var keyPath in registryKeys)
                {
                    try
                    {
                        using var key = Registry.CurrentUser.OpenSubKey(keyPath, true);
                        if (key != null)
                        {
                            var valueNames = key.GetValueNames();
                            foreach (var valueName in valueNames)
                            {
                                try
                                {
                                    key.DeleteValue(valueName);
                                    cleaned.Add($"Registry: {keyPath}\\{valueName}");
                                }
                                catch
                                {
                                    // Ignorar valores que não podem ser deletados
                                }
                            }
                        }
                    }
                    catch
                    {
                        // Ignorar chaves que não podem ser acessadas
                    }
                }
            }
            catch (Exception ex)
            {
                cleaned.Add($"Erro ao limpar registro: {ex.Message}");
            }
            return cleaned;
        }

        private List<string> ClearNetworkTraces()
        {
            var cleaned = new List<string>();
            try
            {
                // Limpar histórico de DNS
                var dnsCommand = new ProcessStartInfo
                {
                    FileName = "ipconfig",
                    Arguments = "/flushdns",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(dnsCommand);
                if (process != null)
                {
                    process.WaitForExit(5000);
                    cleaned.Add("DNS cache limpo");
                }

                // Limpar histórico de ARP
                var arpCommand = new ProcessStartInfo
                {
                    FileName = "arp",
                    Arguments = "-d *",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var arpProcess = Process.Start(arpCommand);
                if (arpProcess != null)
                {
                    arpProcess.WaitForExit(5000);
                    cleaned.Add("Cache ARP limpo");
                }
            }
            catch (Exception ex)
            {
                cleaned.Add($"Erro ao limpar rastros de rede: {ex.Message}");
            }
            return cleaned;
        }

        private List<string> ClearAllTraces()
        {
            var cleaned = new List<string>();
            
            // Executar todos os tipos de limpeza
            var operations = new[]
            {
                BypassType.ClearEventLogs,
                BypassType.ClearTempFiles,
                BypassType.ClearRecentFiles,
                BypassType.ClearBrowserHistory,
                BypassType.ClearWindowsLogs,
                BypassType.ClearRegistryTraces,
                BypassType.ClearNetworkTraces
            };

            foreach (var operation in operations)
            {
                var bypassOp = new BypassOperation { Type = operation };
                var result = ExecuteBypassAsync(bypassOp).Result;
                if (result.Success)
                {
                    cleaned.AddRange(result.CleanedItems);
                }
            }

            return cleaned;
        }

        public async Task<SystemInfo> GetSystemInfoAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    var computerName = Environment.MachineName;
                    var userName = Environment.UserName;
                    var osVersion = Environment.OSVersion.ToString();
                    var architecture = Environment.Is64BitOperatingSystem ? "64-bit" : "32-bit";
                    var bootTime = DateTime.Now.AddMilliseconds(-Environment.TickCount64);

                    var totalMemory = GC.GetTotalMemory(false);
                    var availableMemory = totalMemory; // Simplificado

                    var networkAdapters = new List<string>();
                    try
                    {
                        var networkInterfaces = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces();
                        foreach (var ni in networkInterfaces)
                        {
                            if (ni.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up)
                            {
                                networkAdapters.Add($"{ni.Name}: {ni.NetworkInterfaceType}");
                            }
                        }
                    }
                    catch
                    {
                        networkAdapters.Add("Não foi possível obter informações de rede");
                    }

                    var runningServices = new List<string>();
                    try
                    {
                        var services = System.ServiceProcess.ServiceController.GetServices();
                        foreach (var service in services.Take(10)) // Limitar a 10 serviços
                        {
                            if (service.Status == System.ServiceProcess.ServiceControllerStatus.Running)
                            {
                                runningServices.Add($"{service.ServiceName}: {service.DisplayName}");
                            }
                        }
                    }
                    catch
                    {
                        runningServices.Add("Não foi possível obter informações de serviços");
                    }

                    return new SystemInfo
                    {
                        ComputerName = computerName,
                        UserName = userName,
                        OSVersion = osVersion,
                        Architecture = architecture,
                        BootTime = bootTime,
                        TotalMemory = totalMemory,
                        AvailableMemory = availableMemory,
                        NetworkAdapters = networkAdapters,
                        RunningServices = runningServices
                    };
                }
                catch (Exception ex)
                {
                    throw new Exception($"Erro ao obter informações do sistema: {ex.Message}");
                }
            });
        }
    }
}
