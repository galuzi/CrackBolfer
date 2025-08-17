using System.Drawing;

namespace CrackBolfer.Shared.Models
{
    public class ScreenCapture
    {
        public byte[] ImageData { get; set; } = Array.Empty<byte>();
        public DateTime Timestamp { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public string Format { get; set; } = "JPEG";
        public int Quality { get; set; } = 80;
    }

    public class ScreenCaptureRequest
    {
        public int Quality { get; set; } = 80;
        public bool IncludeCursor { get; set; } = true;
        public Rectangle? Region { get; set; }
    }

    public class ScreenCaptureResponse
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public ScreenCapture? Capture { get; set; }
    }
}
