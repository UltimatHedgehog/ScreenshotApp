namespace ScreenshotApp.Models;

public class CaptureOptions
{
    public bool CaptureCursor { get; set; } = true;
    public int DelayMs { get; set; } = 300;           // delay before each capture
    public bool AutoHideTaskbar { get; set; } = false;
    public string SaveFormat { get; set; } = "png";   // png / jpg
    public int JpegQuality { get; set; } = 90;
}