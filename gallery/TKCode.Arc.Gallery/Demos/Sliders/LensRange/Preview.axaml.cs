using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace TKCode.Arc.Gallery.Demos;

public partial class LensRangePreviewDemo : UserControl
{
    public LensRangePreviewDemo()
    {
        InitializeComponent();
        Salary.ValueFormatter = FormatEuro;
        Salary.Presets =
        [
            new LensRangePreset(45_000, "Entry"),
            new LensRangePreset(85_000, "Median"),
            new LensRangePreset(135_000, "Top quarter")
        ];
        UpdateStatus(Salary.RangeStart, Salary.RangeEnd, committed: true);
    }

    private static string FormatEuro(double value)
        => string.Create(CultureInfo.InvariantCulture, $"€{value / 1000.0:0.#}k");

    private void OnSalaryChanged(object? sender, LensRangeValueChangedEventArgs e)
    {
        UpdateStatus(e.NewStart, e.NewEnd, committed: false);
    }

    private void OnSalaryCommitted(object? sender, LensRangeValueCommittedEventArgs e)
    {
        UpdateStatus(e.RangeStart, e.RangeEnd, committed: true);
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        Salary.SetRange(55_000, 115_000);
        UpdateStatus(Salary.RangeStart, Salary.RangeEnd, committed: true);
    }

    private void UpdateStatus(double start, double end, bool committed)
    {
        var prefix = committed ? "Committed" : "Adjusting";
        Status.Text = $"{prefix}: {FormatEuro(start)} – {FormatEuro(end)}";
    }
}
