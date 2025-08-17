namespace CrackBolfer.Shared.Models
{
    public class BypassOperation
    {
        public BypassType Type { get; set; }
        public string? Target { get; set; }
        public bool DeepClean { get; set; } = false;
        public bool IncludeRegistry { get; set; } = true;
        public bool IncludeEventLogs { get; set; } = true;
        public bool IncludeTempFiles { get; set; } = true;
    }

    public enum BypassType
    {
        ClearEventLogs,
        ClearTempFiles,
        ClearRecentFiles,
        ClearBrowserHistory,
        ClearWindowsLogs,
        ClearRegistryTraces,
        ClearNetworkTraces,
        ClearAllTraces
    }

    public class BypassResponse
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public List<string> CleanedItems { get; set; } = new();
        public int ItemsCleaned { get; set; }
        public TimeSpan ExecutionTime { get; set; }
    }

    public class SystemInfo
    {
        public string ComputerName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string OSVersion { get; set; } = string.Empty;
        public string Architecture { get; set; } = string.Empty;
        public DateTime BootTime { get; set; }
        public long TotalMemory { get; set; }
        public long AvailableMemory { get; set; }
        public List<string> NetworkAdapters { get; set; } = new();
        public List<string> RunningServices { get; set; } = new();
    }

    public class SystemInfoResponse
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public SystemInfo? SystemInfo { get; set; }
    }
}
