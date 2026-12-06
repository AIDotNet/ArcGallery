using Avalonia.Controls;
using Avalonia.Interactivity;

namespace TKCode.Arc.Gallery.Demos;

public partial class WaveTextPreviewDemo : UserControl
{
    private bool _ready;

    public WaveTextPreviewDemo()
    {
        InitializeComponent();
        VariantPicker.SelectedValue = "Wave";
        _ready = true;
    }

    private void OnVariantChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (!_ready || VariantPicker.SelectedValue is not string key)
        {
            return;
        }
        Headline.Variant = key switch
        {
            "Bounce" => WaveTextVariant.Bounce,
            "Scatter" => WaveTextVariant.Scatter,
            _ => WaveTextVariant.Wave
        };
        Headline.Play();
    }

    private void OnReplayClick(object? sender, RoutedEventArgs e)
    {
        Headline.Play();
    }
}
