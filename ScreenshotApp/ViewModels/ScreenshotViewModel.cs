using ScreenshotApp.Capture.Modes;
using ScreenshotApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ScreenshotApp.ViewModels;

public class ScreenshotViewModel
{
    public CaptureOptions Options { get; } = new();

    public async Task<ScreenshotResult> CaptureSingleAsync()
        => await Task.Run(() => SingleCaptureService.Capture(Options));

    public async Task<ScreenshotResult> CaptureScrollingAsync(int steps = 5)
        => await ScrollingCaptureService.CaptureAsync(Options, steps);

    public async Task<ScreenshotResult> CaptureMultiSectionAsync(List<System.Drawing.Rectangle> regions)
        => await Task.Run(() => MultiSectionCaptureService.Capture(regions, Options));

    public ScreenshotResult CombineScreenshots(List<ScreenshotResult> screenshots)
        => CombineCaptureService.Combine(screenshots);
}