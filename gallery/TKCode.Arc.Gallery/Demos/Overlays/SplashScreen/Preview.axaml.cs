using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public partial class SplashScreenPreviewDemo : UserControl
{
    public SplashScreenPreviewDemo()
    {
        InitializeComponent();
        ReplayButton.Click += (_, _) => Splash.Show();
    }
}
