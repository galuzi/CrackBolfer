namespace CrackBolfer.Shared.Models
{
    public class SystemCommand
    {
        public string Command { get; set; } = string.Empty;
        public string? Arguments { get; set; }
        public string? WorkingDirectory { get; set; }
        public bool RunAsAdmin { get; set; } = false;
        public bool Hidden { get; set; } = true;
        public int Timeout { get; set; } = 30000; // 30 segundos
    }

    public class SystemCommandResponse
    {
        public bool Success { get; set; }
        public string? Output { get; set; }
        public string? Error { get; set; }
        public int ExitCode { get; set; }
        public string? ErrorMessage { get; set; }
        public TimeSpan ExecutionTime { get; set; }
    }

    public class ProcessInfo
    {
        public int ProcessId { get; set; }
        public string ProcessName { get; set; } = string.Empty;
        public string? WindowTitle { get; set; }
        public bool IsVisible { get; set; }
        public DateTime StartTime { get; set; }
        public long MemoryUsage { get; set; }
        public double CpuUsage { get; set; }
    }

    public class ProcessListResponse
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public List<ProcessInfo> Processes { get; set; } = new();
    }
}
