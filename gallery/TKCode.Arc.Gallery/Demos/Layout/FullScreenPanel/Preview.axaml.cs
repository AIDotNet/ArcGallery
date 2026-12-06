using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public partial class FullScreenPanelPreviewDemo : UserControl
{
    public FullScreenPanelPreviewDemo()
    {
        InitializeComponent();
        ToggleButton.Click += (_, _) => Panel.ToggleFullScreen();
        Panel.FullScreenChanged += (_, _) =>
        {
            ToggleButton.Content = Panel.IsFullScreen ? "Restore" : "Expand";
        };
    }
}
