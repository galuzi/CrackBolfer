using CrackBolfer.Shared.Models;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.IO;
using System.Windows.Forms;

namespace CrackBolfer.Client.Services
{
    public class ScreenCaptureService
    {
        [DllImport("user32.dll")]
        private static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern IntPtr ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateCompatibleDC(IntPtr hDC);

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateCompatibleBitmap(IntPtr hDC, int nWidth, int nHeight);

        [DllImport("gdi32.dll")]
        private static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

        [DllImport("gdi32.dll")]
        private static extern bool BitBlt(IntPtr hObject, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hObjectSource, int nXSrc, int nYSrc, uint dwRop);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr hObject);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteDC(IntPtr hDC);

        [DllImport("user32.dll")]
        private static extern bool GetCursorInfo(out CURSORINFO pci);

        [DllImport("user32.dll")]
        private static extern bool DrawIcon(IntPtr hDC, int X, int Y, IntPtr hIcon);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        [StructLayout(LayoutKind.Sequential)]
        private struct CURSORINFO
        {
            public int cbSize;
            public int flags;
            public IntPtr hCursor;
            public POINT ptScreenPos;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int x;
            public int y;
        }

        private const uint SRCCOPY = 0x00CC0020;

        public async Task<ScreenCapture> CaptureScreenAsync(ScreenCaptureRequest request)
        {
            return await Task.Run(() =>
            {
                IntPtr hdcSrc = IntPtr.Zero;
                IntPtr hdcDest = IntPtr.Zero;
                IntPtr hBitmap = IntPtr.Zero;
                IntPtr hOld = IntPtr.Zero;

                try
                {
                    var screenBounds = Screen.PrimaryScreen.Bounds;
                    var width = request.Region?.Width ?? screenBounds.Width;
                    var height = request.Region?.Height ?? screenBounds.Height;
                    var x = request.Region?.X ?? 0;
                    var y = request.Region?.Y ?? 0;

                    // 1. Capturar a tela usando API nativa
                    hdcSrc = GetDC(IntPtr.Zero);
                    hdcDest = CreateCompatibleDC(hdcSrc);
                    hBitmap = CreateCompatibleBitmap(hdcSrc, width, height);
                    hOld = SelectObject(hdcDest, hBitmap);
                    BitBlt(hdcDest, 0, 0, width, height, hdcSrc, x, y, SRCCOPY);

                    // 2. Converter para Bitmap .NET
                    using var bitmap = Image.FromHbitmap(hBitmap);

                    // 3. Adicionar cursor se necessário
                    if (request.IncludeCursor)
                    {
                        using var graphics = Graphics.FromImage(bitmap);
                        DrawCursor(graphics);
                    }

                    // 4. Converter para array de bytes com qualidade configurável
                    using var ms = new MemoryStream();
                    var encoderParams = new EncoderParameters(1);
                    encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, request.Quality);
                    var jpegEncoder = GetEncoder(ImageFormat.Jpeg);

                    bitmap.Save(ms, jpegEncoder, encoderParams);
                    var imageData = ms.ToArray();

                    return new ScreenCapture
                    {
                        ImageData = imageData,
                        Timestamp = DateTime.UtcNow,
                        Width = width,
                        Height = height,
                        Format = "JPEG",
                        Quality = request.Quality
                    };
                }
                catch (Exception ex)
                {
                    throw new Exception($"Erro na captura de tela: {ex.Message}");
                }
                finally
                {
                    // Liberação segura de recursos
                    if (hOld != IntPtr.Zero) SelectObject(hdcDest, hOld);
                    if (hBitmap != IntPtr.Zero) DeleteObject(hBitmap);
                    if (hdcDest != IntPtr.Zero) DeleteDC(hdcDest);
                    if (hdcSrc != IntPtr.Zero) ReleaseDC(IntPtr.Zero, hdcSrc);
                }
            });
        }

        private ImageCodecInfo GetEncoder(ImageFormat format)
        {
            var codecs = ImageCodecInfo.GetImageEncoders();
            foreach (var codec in codecs)
            {
                if (codec.FormatID == format.Guid)
                {
                    return codec;
                }
            }
            return null;
        }

        private void DrawCursor(Graphics graphics)
        {
            try
            {
                var cursorInfo = new CURSORINFO();
                cursorInfo.cbSize = Marshal.SizeOf(cursorInfo);

                if (GetCursorInfo(out cursorInfo))
                {
                    if (cursorInfo.hCursor != IntPtr.Zero)
                    {
                        var cursor = System.Drawing.Icon.FromHandle(cursorInfo.hCursor);
                        graphics.DrawIcon(cursor, cursorInfo.ptScreenPos.x, cursorInfo.ptScreenPos.y);
                        DestroyIcon(cursorInfo.hCursor);
                    }
                }
            }
            catch
            {
                // Ignorar erros de cursor
            }
        }

        public async Task<ScreenCapture> CaptureScreenRegionAsync(Rectangle region, int quality = 80)
        {
            var request = new ScreenCaptureRequest
            {
                Region = region,
                Quality = quality,
                IncludeCursor = true
            };

            return await CaptureScreenAsync(request);
        }

        public async Task<ScreenCapture> CaptureFullScreenAsync(int quality = 80)
        {
            var request = new ScreenCaptureRequest
            {
                Quality = quality,
                IncludeCursor = true
            };

            return await CaptureScreenAsync(request);
        }
    }
}