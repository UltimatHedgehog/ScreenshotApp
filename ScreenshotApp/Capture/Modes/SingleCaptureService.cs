using ScreenshotApp.Capture.Engine;
using ScreenshotApp.Capture.Helpers;
using ScreenshotApp.Models;
using System.Drawing;

namespace ScreenshotApp.Capture.Modes;

public static class SingleCaptureService
{
    public static ScreenshotResult Capture(CaptureOptions options)
    {
        Rectangle bounds = CaptureHelpers.GetVirtualScreenBounds();
        Bitmap bmp = ScreenshotEngine.CaptureFullscreen(options.CaptureCursor);

        return new ScreenshotResult
        {
            Image = bmp,
            Bounds = bounds,
            Source = "Single"
        };
    }
}