using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace TKCode.Arc.Gallery.Demos;

public partial class DotMatrixLoaderPreviewDemo : UserControl
{
    private Button? _chosenTile;
    private bool _syncing;

    public DotMatrixLoaderPreviewDemo()
    {
        InitializeComponent();
        _chosenTile = PatternTiles.Children.OfType<Button>().First();
        foreach (var tile in PatternTiles.Children.OfType<Button>())
        {
            if (tile.Tag is DotMatrixLoaderVariant variant)
            {
                AutomationProperties.SetName(tile, variant.ToString());
            }
        }

        ProgressSlider.ValueFormatter = static v => $"{Math.Round(v):0}%";
        StatusPicker.SelectionChanged += (_, _) => OnStatusSelected();
        DeterminateSwitch.IsCheckedChanged += (_, _) => OnDeterminateToggled();
        ProgressSlider.ValueChanged += (_, _) => OnProgressChanged();
        Loader.Settled += (_, e) =>
        {
            Readout.Text = $"{Loader.Variant} · {e.Status} (settled)";
        };
        UpdateReadout();
    }

    private void OnPatternClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: DotMatrixLoaderVariant variant } tile)
        {
            return;
        }
        _chosenTile?.Classes.Remove("chosen");
        _chosenTile = tile;
        tile.Classes.Add("chosen");
        Loader.Variant = variant;
        UpdateReadout();
    }

    private void OnStatusSelected()
    {
        if (_syncing)
        {
            return;
        }
        Loader.Status = StatusPicker.SelectedValue switch
        {
            "success" => DotMatrixLoaderStatus.Success,
            "error" => DotMatrixLoaderStatus.Error,
            "idle" => DotMatrixLoaderStatus.Idle,
            _ => DotMatrixLoaderStatus.Loading
        };
        UpdateReadout();
    }

    private void OnDeterminateToggled()
    {
        if (_syncing)
        {
            return;
        }
        if (DeterminateSwitch.IsChecked == true)
        {
            Loader.Progress = ProgressSlider.Value / 100.0;
            EnsureLoadingStatus();
        }
        else
        {
            Loader.Progress = null;
        }
        UpdateReadout();
    }

    private void OnProgressChanged()
    {
        if (_syncing)
        {
            return;
        }
        _syncing = true;
        try
        {
            if (DeterminateSwitch.IsChecked != true)
            {
                DeterminateSwitch.IsChecked = true;
            }
            if (Loader.Status != DotMatrixLoaderStatus.Loading)
            {
                Loader.Status = DotMatrixLoaderStatus.Loading;
                StatusPicker.SelectedValue = "loading";
            }
        }
        finally
        {
            _syncing = false;
        }
        Loader.Progress = ProgressSlider.Value / 100.0;
        UpdateReadout();
    }

    private void EnsureLoadingStatus()
    {
        if (Loader.Status == DotMatrixLoaderStatus.Loading)
        {
            return;
        }
        _syncing = true;
        try
        {
            Loader.Status = DotMatrixLoaderStatus.Loading;
            StatusPicker.SelectedValue = "loading";
        }
        finally
        {
            _syncing = false;
        }
    }

    private void UpdateReadout()
    {
        if (Loader.Status == DotMatrixLoaderStatus.Loading)
        {
            Readout.Text = Loader.Progress is double p
                ? $"{Loader.Variant} · {Math.Round(p * 100):0}%"
                : $"{Loader.Variant} · Indeterminate";
        }
        else
        {
            Readout.Text = $"{Loader.Variant} · {Loader.Status}";
        }
    }
}
