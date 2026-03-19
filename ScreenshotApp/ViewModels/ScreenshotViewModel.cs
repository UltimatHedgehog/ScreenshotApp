using ScreenshotApp.Capture.Modes;
using ScreenshotApp.Models;
using ScreenshotApp.UI.Windows;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;

namespace ScreenshotApp.ViewModels;

public class ScreenshotViewModel
{
    public CaptureOptions Options { get; } = new();

    public async Task<ScreenshotResult> CaptureSingleAsync()
        => await Task.Run(() => SingleCaptureService.Capture(Options));

    // ================ UPDATED SCROLLING (now interactive with picker) ================
    public async Task<ScreenshotResult> CaptureScrollingAsync()
    {
        var tcs = new TaskCompletionSource<ScreenshotResult>();

        // Show picker first
        var picker = new WindowPickerWindow();
        picker.ShowDialog();

        if (picker.SelectedHwnd == IntPtr.Zero)
        {
            throw new Exception("Window selection cancelled");
        }

        ScrollingCaptureService.StartInteractive(
            picker.SelectedHwnd,
            Options,
            result => tcs.SetResult(result)   // ← now matches the 3-argument signature
        );

        return await tcs.Task;
    }

    public async Task<ScreenshotResult> CaptureMultiSectionAsync(List<Rectangle> regions)
        => await Task.Run(() => MultiSectionCaptureService.Capture(regions, Options));

    public ScreenshotResult CombineScreenshots(List<ScreenshotResult> screenshots)
        => CombineCaptureService.Combine(screenshots);
}