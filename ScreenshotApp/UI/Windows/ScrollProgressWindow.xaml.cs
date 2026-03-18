using System.Windows;

namespace ScreenshotApp.UI.Windows;

public partial class ScrollProgressWindow : Window
{
    public ScrollProgressWindow() => InitializeComponent();
    public void Update(int current, int total)
    {
        ProgressBar.Value = (current * 100) / total;
        StatusText.Text = $"Step {current}/{total}";
    }
}