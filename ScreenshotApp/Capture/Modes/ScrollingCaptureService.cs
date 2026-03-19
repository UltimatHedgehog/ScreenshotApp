using ScreenshotApp.Capture.Engine;
using ScreenshotApp.Models;
using ScreenshotApp.UI.Windows;
using System;

namespace ScreenshotApp.Capture.Modes;

public static class ScrollingCaptureService
{
    public static void StartInteractive(IntPtr targetHwnd, CaptureOptions options, Action<ScreenshotResult> onFinished)
    {
        NativeInterop.SetForegroundWindow(targetHwnd);

        var overlay = new ScrollingOverlayWindow(targetHwnd, options);
        overlay.Finished += onFinished;
        overlay.Show();
    }
}