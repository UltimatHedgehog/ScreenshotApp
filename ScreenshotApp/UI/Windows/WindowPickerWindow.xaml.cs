using ScreenshotApp.Capture.Engine;
using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;  // for Brushes, SolidColorBrush, Color

// Do NOT add "using System.Windows.Forms;" or "using System.Drawing;" here
// We qualify everything that conflicts

namespace ScreenshotApp.UI.Windows;

public partial class WindowPickerWindow : Window
{
    public IntPtr SelectedHwnd { get; private set; } = IntPtr.Zero;
    public System.Drawing.Rectangle SelectedBounds { get; private set; }

    public WindowPickerWindow()
    {
        InitializeComponent();
        WindowState = WindowState.Maximized;

        // WPF Cursor (crosshair for selection)
        Cursor = System.Windows.Input.Cursors.Cross;

        // WPF Brush with semi-transparent green tint
        Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, 0, 255, 0));

        MouseDown += OnMouseDown;
        KeyDown += (_, e) => { if (e.Key == Key.Escape) Close(); };
    }

    private void OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        var screenPoint = PointToScreen(e.GetPosition(this));
        NativeInterop.POINT pt = new() { X = (int)screenPoint.X, Y = (int)screenPoint.Y };

        SelectedHwnd = NativeInterop.WindowFromPoint(pt);

        if (SelectedHwnd != IntPtr.Zero)
        {
            NativeInterop.GetWindowRect(SelectedHwnd, out var r);
            SelectedBounds = new System.Drawing.Rectangle(r.Left, r.Top, r.Right - r.Left, r.Bottom - r.Top);
        }

        Close();
    }
}