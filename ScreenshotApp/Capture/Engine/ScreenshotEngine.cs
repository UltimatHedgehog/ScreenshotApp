using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Forms;

namespace ScreenshotApp.Capture.Engine
{
    public static class ScreenshotEngine
    {
        public static Bitmap CaptureRectangle(Rectangle rect, bool captureCursor = true)
        {
            if (rect.Width <= 0 || rect.Height <= 0)
                throw new ArgumentException("Invalid rectangle size");

            Bitmap bmp = new Bitmap(rect.Width, rect.Height, PixelFormat.Format32bppArgb);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                IntPtr hdcDest = g.GetHdc();
                try
                {
                    IntPtr hdcSrc = NativeMethods.GetWindowDC(NativeMethods.GetDesktopWindow());
                    IntPtr hdcMem = NativeMethods.CreateCompatibleDC(hdcSrc);
                    IntPtr hBitmap = NativeMethods.CreateCompatibleBitmap(hdcSrc, rect.Width, rect.Height);
                    IntPtr hOld = NativeMethods.SelectObject(hdcMem, hBitmap);

                    const int SRCCOPY = 0x00CC0020;
                    const int CAPTUREBLT = 0x40000000;

                    NativeMethods.BitBlt(hdcMem, 0, 0, rect.Width, rect.Height, hdcSrc, rect.X, rect.Y, SRCCOPY | CAPTUREBLT);
                    NativeMethods.BitBlt(hdcDest, 0, 0, rect.Width, rect.Height, hdcMem, 0, 0, SRCCOPY);

                    // Cleanup GDI objects BEFORE drawing cursor
                    NativeMethods.SelectObject(hdcMem, hOld);
                    NativeMethods.DeleteObject(hBitmap);
                    NativeMethods.DeleteDC(hdcMem);
                    NativeMethods.ReleaseDC(NativeMethods.GetDesktopWindow(), hdcSrc);
                }
                finally
                {
                    g.ReleaseHdc(hdcDest);
                }

                // ←←← CURSOR IS DRAWN HERE, AFTER HDC IS FULLY RELEASED ←←←
                if (captureCursor)
                    DrawCursor(g, rect);
            }

            return bmp;
        }

        public static Bitmap CaptureFullscreen(bool captureCursor = true)
        {
            Rectangle bounds = new Rectangle(
                (int)SystemParameters.VirtualScreenLeft,
                (int)SystemParameters.VirtualScreenTop,
                (int)SystemParameters.VirtualScreenWidth,
                (int)SystemParameters.VirtualScreenHeight);

            return CaptureRectangle(bounds, captureCursor);
        }

        private static void DrawCursor(Graphics g, Rectangle captureRect)
        {
            try
            {
                NativeMethods.CURSORINFO ci = new NativeMethods.CURSORINFO { cbSize = Marshal.SizeOf<NativeMethods.CURSORINFO>() };

                if (!NativeMethods.GetCursorInfo(ref ci) || ci.flags != NativeMethods.CURSOR_SHOWING)
                    return;

                int x = ci.ptScreenPos.X - captureRect.X;
                int y = ci.ptScreenPos.Y - captureRect.Y;

                // Safe managed fallback (most reliable in WPF context)
                using (var cursor = System.Windows.Forms.Cursor.Current ?? System.Windows.Forms.Cursors.Default)
                {
                    cursor.Draw(g, new Rectangle(x - 8, y - 8, cursor.Size.Width, cursor.Size.Height));
                }

                // Optional: you can keep the native DrawIconEx if you really want it, but managed is safer here
            }
            catch
            {
                // Never let cursor drawing crash the screenshot
            }
        }

        // ==================== Native Methods (unchanged) ====================
        private static class NativeMethods
        {
            [DllImport("user32.dll")] public static extern IntPtr GetDesktopWindow();
            [DllImport("user32.dll")] public static extern IntPtr GetWindowDC(IntPtr hWnd);
            [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
            [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleDC(IntPtr hdc);
            [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleBitmap(IntPtr hdc, int nWidth, int nHeight);
            [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr hdc, IntPtr hgdiobj);
            [DllImport("gdi32.dll")] public static extern bool BitBlt(IntPtr hdcDest, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hdcSrc, int nXSrc, int nYSrc, int dwRop);
            [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr hdc);
            [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr hObject);

            [DllImport("user32.dll")] public static extern bool GetCursorInfo(ref CURSORINFO pci);

            [StructLayout(LayoutKind.Sequential)]
            public struct CURSORINFO
            {
                public int cbSize;
                public int flags;
                public IntPtr hCursor;
                public POINT ptScreenPos;
            }

            [StructLayout(LayoutKind.Sequential)]
            public struct POINT { public int X; public int Y; }

            public const int CURSOR_SHOWING = 0x00000001;
        }
    }
}