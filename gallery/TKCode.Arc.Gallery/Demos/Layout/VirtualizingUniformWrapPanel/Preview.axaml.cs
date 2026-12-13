using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public sealed record VirtualizingUniformWrapPanelSampleItem(string Label, string Value);

public partial class VirtualizingUniformWrapPanelPreviewDemo : UserControl
{
    public VirtualizingUniformWrapPanelPreviewDemo()
    {
        InitializeComponent();
        var items = new VirtualizingUniformWrapPanelSampleItem[240];
        for (var i = 0; i < items.Length; i++)
        {
            items[i] = new VirtualizingUniformWrapPanelSampleItem($"CH-{i + 1:D3}", $"{20.0 + (i % 40) * 0.5:F1} °C");
        }
        GridItems.ItemsSource = items;
        StatusText.Text = $"{items.Length} parameter cards virtualized into responsive columns";
    }
}
