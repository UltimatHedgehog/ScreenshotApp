// MainWindow.xaml.cs
using ScreenshotApp.Capture.Modes;
using ScreenshotApp.Models;
using ScreenshotApp.ViewModels;
using ScreenshotApp.UI.Windows;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace ScreenshotApp
{
    public partial class MainWindow : Window
    {
        private readonly ScreenshotViewModel _vm = new();
        private readonly List<Rectangle> _multiRegions = new();
        private readonly List<ScreenshotResult> _combineList = new();
        private string _lastSavedPath = string.Empty;

        public MainWindow()
        {
            InitializeComponent();
            txtGlobalStatus.Text = "Ready – GDI engine loaded";
        }

        private async void SingleCapture_Click(object sender, RoutedEventArgs e)
        {
            _vm.Options.CaptureCursor = chkCursorSingle.IsChecked == true;
            txtGlobalStatus.Text = "Capturing...";

            var result = await _vm.CaptureSingleAsync();
            string path = await SaveAndShowResultAsync(result, "Single");
            txtSingleStatus.Text = $"Saved: {Path.GetFileName(path)}";
            imgSinglePreview.Source = ConvertBitmapToSource(result.Image);
        }

        private void ScrollingCapture_Click(object sender, RoutedEventArgs e)
        {
            _vm.Options.CaptureCursor = chkCursorScroll.IsChecked == true;

            txtGlobalStatus.Text = "🖱️ Click anywhere on the long page/window you want to scroll...";

            // Show picker
            var picker = new WindowPickerWindow();
            picker.ShowDialog();

            if (picker.SelectedHwnd == IntPtr.Zero)
            {
                txtGlobalStatus.Text = "❌ Selection cancelled";
                return;
            }

            txtGlobalStatus.Text = "✅ Window selected! Floating ↓ overlay is now active";

            // Immediately show the overlay (no ViewModel/lambda delay)
            ScrollingCaptureService.StartInteractive(picker.SelectedHwnd, _vm.Options, result =>
            {
                Dispatcher.Invoke(async () =>
                {
                    string path = await SaveAndShowResultAsync(result, "Scrolling");
                    txtScrollStatus.Text = $"✅ Saved {Path.GetFileName(path)} ({result.Source})";
                    imgScrollPreview.Source = ConvertBitmapToSource(result.Image);
                    txtGlobalStatus.Text = "🎉 Stitched & saved to Desktop!";
                });
            });
        }

        private void AddRegion_Click(object sender, RoutedEventArgs e)
        {
            var regionWin = new RegionCaptureWindow();
            regionWin.ShowDialog();

            if (regionWin.SelectedRegion.Width > 10 && regionWin.SelectedRegion.Height > 10)
            {
                _multiRegions.Add(regionWin.SelectedRegion);
                lbRegions.Items.Add($"Region {_multiRegions.Count}: {regionWin.SelectedRegion}");
                txtGlobalStatus.Text = $"Added region {_multiRegions.Count}";
            }
        }

        private async void MultiSectionCapture_Click(object sender, RoutedEventArgs e)
        {
            if (_multiRegions.Count == 0)
            {
                System.Windows.MessageBox.Show("Add at least one region first!", "Info");
                return;
            }

            _vm.Options.CaptureCursor = true;
            txtGlobalStatus.Text = "Capturing multi-section...";

            var result = await _vm.CaptureMultiSectionAsync(_multiRegions);
            string path = await SaveAndShowResultAsync(result, "MultiSection");
            txtMultiStatus.Text = $"Stitched { _multiRegions.Count} regions → {Path.GetFileName(path)}";
            imgMultiPreview.Visibility = Visibility.Visible;
            imgMultiPreview.Source = ConvertBitmapToSource(result.Image);
        }

        private void ClearRegions_Click(object sender, RoutedEventArgs e)
        {
            _multiRegions.Clear();
            lbRegions.Items.Clear();
        }

        private void AddToCombine_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_lastSavedPath)) 
            {
                System.Windows.MessageBox.Show("Capture something first!", "Info");
                return;
            }

            // Reload last result for demo (in real app you'd keep the object)
            var lastResult = new ScreenshotResult { Source = "Previous" }; // placeholder
            _combineList.Add(lastResult);
            lbCombineList.Items.Add($"Capture {_combineList.Count} ({_lastSavedPath})");
            txtGlobalStatus.Text = "Added to combine list";
        }

        private async void CombineCapture_Click(object sender, RoutedEventArgs e)
        {
            if (_combineList.Count < 2)
            {
                System.Windows.MessageBox.Show("Add at least 2 captures first!", "Info");
                return;
            }

            txtGlobalStatus.Text = "Combining...";
            var result = _vm.CombineScreenshots(_combineList);
            string path = await SaveAndShowResultAsync(result, "Combine");
            txtCombineStatus.Text = $"Combined {_combineList.Count} shots → {Path.GetFileName(path)}";
            imgCombinePreview.Source = ConvertBitmapToSource(result.Image);
        }

        private void ClearCombine_Click(object sender, RoutedEventArgs e)
        {
            _combineList.Clear();
            lbCombineList.Items.Clear();
        }

        // ====================== HELPERS ======================
        private async Task<string> SaveAndShowResultAsync(ScreenshotResult result, string mode)
        {
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string path = Path.Combine(desktop, $"Screenshot_{mode}_{DateTime.Now:HHmmss}.png");

            await Task.Run(() => result.Image.Save(path, ImageFormat.Png));
            _lastSavedPath = path;

            txtGlobalStatus.Text = $"✓ Saved to Desktop: {Path.GetFileName(path)}";
            return path;
        }

        private BitmapImage ConvertBitmapToSource(Bitmap bmp)
        {
            using var ms = new MemoryStream();
            bmp.Save(ms, ImageFormat.Png);
            ms.Position = 0;

            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.StreamSource = ms;
            image.EndInit();
            return image;
        }
    }
}