using System;
using System.Drawing;

namespace ScreenshotApp.Models;

public class ScreenshotResult
{
    public Bitmap Image { get; set; } = null!;
    public Rectangle Bounds { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string Source { get; set; } = string.Empty; // "Single", "Scrolling", "MultiSection", etc.
}