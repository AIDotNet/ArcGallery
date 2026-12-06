using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace TKCode.Arc.Gallery.Demos;

public partial class LensRangeFusedBubblesDemo : UserControl
{
    public LensRangeFusedBubblesDemo()
    {
        InitializeComponent();
        Band.ValueFormatter = value => string.Create(CultureInfo.InvariantCulture, $"€{value / 1000.0:0.#}k");
    }

    private void OnTightClick(object? sender, RoutedEventArgs e)
    {
        Band.SetRange(78_000, 86_000);
    }

    private void OnWideClick(object? sender, RoutedEventArgs e)
    {
        Band.SetRange(54_000, 128_000);
    }
}
