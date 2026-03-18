using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ScreenshotApp.Capture.Helpers;

public static class ImageStitcher
{
    public static Bitmap VerticalStitch(List<Bitmap> images, int overlapPixels = 10)
    {
        if (images.Count == 0) throw new ArgumentException("No images");
        if (images.Count == 1) return (Bitmap)images[0].Clone();

        int totalHeight = images[0].Height * images.Count - overlapPixels * (images.Count - 1);
        int width = images[0].Width;

        Bitmap result = new Bitmap(width, totalHeight, PixelFormat.Format32bppArgb);
        using Graphics g = Graphics.FromImage(result);

        int y = 0;
        for (int i = 0; i < images.Count; i++)
        {
            g.DrawImage(images[i], 0, y);
            y += images[i].Height - overlapPixels;
        }
        return result;
    }

    public static Bitmap HorizontalStitch(List<Bitmap> images) => throw new NotImplementedException("Add later if needed");
}