using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public partial class SpoilerDustPreviewDemo : UserControl
{
    private readonly SpoilerDust[] _spoilers;

    public SpoilerDustPreviewDemo()
    {
        InitializeComponent();
        StillPhoto.Source = PhotosDemoArt.Scene(9, 760, 400);
        _spoilers = [PinSpoiler, WifiSpoiler, PlotSpoiler, MediaSpoiler];

        foreach (var spoiler in _spoilers)
        {
            spoiler.RevealedChanged += (_, _) => UpdateSummary();
        }

        RevealAllButton.Click += (_, _) =>
        {
            foreach (var spoiler in _spoilers)
            {
                spoiler.Reveal();
            }
        };

        HideAllButton.Click += (_, _) =>
        {
            foreach (var spoiler in _spoilers)
            {
                spoiler.Hide();
            }
        };

        UpdateSummary();
    }

    private void UpdateSummary()
    {
        var revealed = 0;
        foreach (var spoiler in _spoilers)
        {
            if (spoiler.IsRevealed)
            {
                revealed++;
            }
        }
        StatusText.Text = $"{revealed} of {_spoilers.Length} spoilers revealed";
        RevealAllButton.IsEnabled = revealed < _spoilers.Length;
        HideAllButton.IsEnabled = revealed > 0;
    }
}
