using ScreenshotApp.Capture.Engine;
using ScreenshotApp.Capture.Helpers;
using ScreenshotApp.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows;
using System.Windows.Interop;

namespace ScreenshotApp.UI.Windows;

public partial class ScrollingOverlayWindow : Window
{
    private IntPtr _targetHwnd;
    private readonly List<Bitmap> _slices = new();
    private readonly CaptureOptions _options;

    public event Action<ScreenshotResult>? Finished;

    public ScrollingOverlayWindow(IntPtr targetHwnd, CaptureOptions options)
    {
        InitializeComponent();
        _targetHwnd = targetHwnd;
        _options = options;

        // Force visible position
        Left = SystemParameters.WorkArea.Width - Width - 40;
        Top = SystemParameters.WorkArea.Height - Height - 100;

        Owner = System.Windows.Application.Current.MainWindow;     // ← Important
        ShowActivated = false;                      // ← Critical
        Topmost = true;
        ShowInTaskbar = false;

        // Non-activating + owned window
        var helper = new WindowInteropHelper(this);
        helper.EnsureHandle();
        IntPtr hwnd = helper.Handle;
        int exStyle = NativeInterop.GetWindowLong(hwnd, NativeInterop.GWL_EXSTYLE);
        NativeInterop.SetWindowLong(hwnd, NativeInterop.GWL_EXSTYLE, exStyle | NativeInterop.WS_EX_NOACTIVATE | NativeInterop.WS_EX_TOOLWINDOW);

        btnScroll.Focus();
    }

    private void BtnScroll_Click(object sender, RoutedEventArgs e)
    {
        // === FORCE TARGET WINDOW TO BE FOREGROUND BEFORE CAPTURE ===
        NativeInterop.SetForegroundWindow(_targetHwnd);

        // Refresh rect from the real target
        NativeInterop.GetWindowRect(_targetHwnd, out var rect);
        var bounds = new Rectangle(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);

        if (bounds.Width <= 5 || bounds.Height <= 5)
        {
            System.Windows.MessageBox.Show("Target window too small. Please maximize the page.", "Info");
            return;
        }

        Bitmap slice = ScreenshotEngine.CaptureRectangle(bounds, _options.CaptureCursor);
        _slices.Add(slice);

        ScrollDown(_targetHwnd);

        btnScroll.Content = $"↓ CAPTURED + SCROLLED ({_slices.Count})";
    }

    private void BtnStop_Click(object sender, RoutedEventArgs e)
    {
        if (_slices.Count == 0) { Close(); return; }

        var stitched = ImageStitcher.VerticalStitch(_slices, 40);
        foreach (var bmp in _slices) bmp.Dispose();

        var result = new ScreenshotResult
        {
            Image = stitched,
            Source = $"Scrolling Interactive ({_slices.Count} slices)"
        };

        Finished?.Invoke(result);
        Close();
    }

    private static void ScrollDown(IntPtr hwnd)
    {
        NativeInterop.PostMessage(hwnd, NativeInterop.WM_MOUSEWHEEL, (IntPtr)(-120 * 12), IntPtr.Zero);
        NativeInterop.PostMessage(hwnd, NativeInterop.WM_KEYDOWN, (IntPtr)NativeInterop.VK_NEXT, IntPtr.Zero);
        NativeInterop.PostMessage(hwnd, NativeInterop.WM_KEYUP, (IntPtr)NativeInterop.VK_NEXT, IntPtr.Zero);
    }
}