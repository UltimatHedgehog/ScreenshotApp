using System;
using System.Drawing;
using System.Windows;

namespace ScreenshotApp.Capture.Helpers;

public static class CaptureHelpers
{
    public static Rectangle GetVirtualScreenBounds()
    {
        return new Rectangle(
            (int)SystemParameters.VirtualScreenLeft,
            (int)SystemParameters.VirtualScreenTop,
            (int)SystemParameters.VirtualScreenWidth,
            (int)SystemParameters.VirtualScreenHeight);
    }

    public static Rectangle GetActiveWindowBounds()
    {
        IntPtr hwnd = NativeMethods.GetForegroundWindow();
        NativeMethods.RECT rect = new();
        NativeMethods.GetWindowRect(hwnd, ref rect);
        return new Rectangle(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
    }

    private static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, ref RECT lpRect);

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        public struct RECT { public int Left, Top, Right, Bottom; }
    }
}