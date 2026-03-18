using ScreenshotApp.Capture.Engine;
using ScreenshotApp.Capture.Helpers;
using ScreenshotApp.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;

namespace ScreenshotApp.Capture.Modes;

public static class ScrollingCaptureService
{
    public static async Task<ScreenshotResult> CaptureAsync(CaptureOptions options, int scrollSteps = 5, int scrollDelayMs = 400)
    {
        var windowRect = CaptureHelpers.GetActiveWindowBounds();
        var results = new List<Bitmap>();

        for (int i = 0; i < scrollSteps; i++)
        {
            Bitmap shot = ScreenshotEngine.CaptureRectangle(windowRect, options.CaptureCursor);
            results.Add(shot);

            // Simple scroll simulation (you can replace with real SendMessage later)
            await Task.Delay(scrollDelayMs);
            // Scroll down by ~80% of window height
            windowRect.Y += (int)(windowRect.Height * 0.8);
        }

        Bitmap stitched = ImageStitcher.VerticalStitch(results);

        return new ScreenshotResult
        {
            Image = stitched,
            Bounds = new Rectangle(0, 0, stitched.Width, stitched.Height),
            Source = "Scrolling"
        };
    }
}