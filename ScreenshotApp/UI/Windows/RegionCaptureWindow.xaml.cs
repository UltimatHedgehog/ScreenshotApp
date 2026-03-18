using System;
using System.Drawing;                    // Drawing.Rectangle only
using System.Windows;
using System.Windows.Controls;           // Canvas
using System.Windows.Input;              // for Key, but we qualify Mouse* below

namespace ScreenshotApp.UI.Windows;

public partial class RegionCaptureWindow : Window
{
    private System.Windows.Point _startPoint;                    // WPF Point
    private bool _isDragging;

    public System.Drawing.Rectangle SelectedRegion { get; private set; }  // Drawing

    public RegionCaptureWindow()
    {
        InitializeComponent();
        WindowState = WindowState.Maximized;
        AllowsTransparency = true;
        Background = System.Windows.Media.Brushes.Transparent;

        MouseDown += OnMouseDown;
        MouseMove += OnMouseMove;      // WPF MouseMove
        MouseUp += OnMouseUp;
        KeyDown += (s, e) => { if (e.Key == Key.Escape) Close(); };
    }

    private void OnMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        _startPoint = e.GetPosition(SelectionCanvas);
        _isDragging = true;
        SelectionRect.Visibility = Visibility.Visible;
    }

    private void OnMouseMove(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (!_isDragging) return;

        var pos = e.GetPosition(SelectionCanvas);

        double x = Math.Min(_startPoint.X, pos.X);
        double y = Math.Min(_startPoint.Y, pos.Y);
        double w = Math.Abs(_startPoint.X - pos.X);
        double h = Math.Abs(_startPoint.Y - pos.Y);

        Canvas.SetLeft(SelectionRect, x);
        Canvas.SetTop(SelectionRect, y);
        SelectionRect.Width = w;
        SelectionRect.Height = h;
    }

    private void OnMouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        _isDragging = false;
        var pos = e.GetPosition(SelectionCanvas);

        SelectedRegion = new System.Drawing.Rectangle(
            (int)Math.Min(_startPoint.X, pos.X),
            (int)Math.Min(_startPoint.Y, pos.Y),
            (int)Math.Abs(_startPoint.X - pos.X),
            (int)Math.Abs(_startPoint.Y - pos.Y));

        Close();
    }
}