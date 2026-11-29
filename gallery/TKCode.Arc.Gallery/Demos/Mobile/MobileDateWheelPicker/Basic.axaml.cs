using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public partial class MobileDateWheelPickerBasicDemo : UserControl
{
    public MobileDateWheelPickerBasicDemo()
    {
        InitializeComponent();
        DateRow.SelectedDateTime = new DateTime(2026, 11, 26);
        TimeRow.SelectedDateTime = new DateTime(2026, 11, 26, 9, 30, 0);
        DateRow.ValueChanged += (_, _) => UpdateSummary();
        TimeRow.ValueChanged += (_, _) => UpdateSummary();
        DateTimeRow.ValueChanged += (_, _) => UpdateSummary();
    }

    private void UpdateSummary()
    {
        var date = DateRow.DisplayText ?? "Not set";
        var time = TimeRow.DisplayText ?? "Not set";
        var starts = DateTimeRow.DisplayText ?? "Not set";
        SummaryLabel.Text = $"Date: {date} · Time: {time} · Starts: {starts}";
    }
}
