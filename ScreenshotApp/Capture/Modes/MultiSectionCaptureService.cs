using ScreenshotApp.Capture.Engine;
using ScreenshotApp.Capture.Helpers;
using ScreenshotApp.Models;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;

namespace ScreenshotApp.Capture.Modes;

public static class MultiSectionCaptureService
{
    // Called from UI after user selects several regions via RegionCaptureWindow
    public static ScreenshotResult Capture(List<Rectangle> regions, CaptureOptions options)
    {
        var bitmaps = new List<Bitmap>();
        foreach (var rect in regions)
        {
            Bitmap bmp = ScreenshotEngine.CaptureRectangle(rect, options.CaptureCursor);
            bitmaps.Add(bmp);
        }

        Bitmap stitched = ImageStitcher.VerticalStitch(bitmaps);

        return new ScreenshotResult
        {
            Image = stitched,
            Bounds = new Rectangle(0, 0, stitched.Width, stitched.Height),
            Source = "MultiSection"
        };
    }
}