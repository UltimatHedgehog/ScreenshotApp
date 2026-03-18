using ScreenshotApp.Capture.Helpers;
using ScreenshotApp.Models;
using System.Collections.Generic;
using System.Drawing;

namespace ScreenshotApp.Capture.Modes;

public static class CombineCaptureService
{
    public static ScreenshotResult Combine(List<ScreenshotResult> screenshots)
    {
        var images = new List<Bitmap>();
        foreach (var s in screenshots)
            images.Add(s.Image);

        Bitmap stitched = ImageStitcher.VerticalStitch(images);

        return new ScreenshotResult
        {
            Image = stitched,
            Bounds = new Rectangle(0, 0, stitched.Width, stitched.Height),
            Source = "Combine"
        };
    }
}