using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace TKCode.Arc.Gallery.Demos;

public partial class ChordDiagramPreviewDemo : UserControl
{
    private static readonly IReadOnlyList<IReadOnlyList<double>> Q1Handoffs =
    [
        [0, 42, 18, 22, 8, 12],
        [26, 0, 58, 10, 4, 6],
        [12, 34, 0, 38, 14, 10],
        [14, 6, 44, 0, 48, 16],
        [4, 2, 16, 36, 0, 8],
        [20, 8, 10, 14, 6, 0]
    ];

    private static readonly IReadOnlyList<IReadOnlyList<double>> Q2Handoffs =
    [
        [0, 24, 30, 28, 12, 34],
        [18, 0, 32, 12, 6, 14],
        [16, 18, 0, 52, 20, 22],
        [18, 8, 56, 0, 34, 30],
        [8, 4, 18, 26, 0, 18],
        [46, 16, 20, 38, 14, 0]
    ];

    private bool _ready;

    public ChordDiagramPreviewDemo()
    {
        InitializeComponent();
        Chart.ValueFormatter = value => string.Create(CultureInfo.InvariantCulture, $"{value:N0} handoffs");
        Chart.Categories =
        [
            new ChordCategory("product", "Product"),
            new ChordCategory("engineering", "Engineering"),
            new ChordCategory("customer", "Customer")
        ];
        Chart.Groups =
        [
            new ChordGroup("product", "Product", "product"),
            new ChordGroup("design", "Design", "product"),
            new ChordGroup("frontend", "Frontend", "engineering"),
            new ChordGroup("backend", "Backend", "engineering"),
            new ChordGroup("platform", "Platform", "engineering"),
            new ChordGroup("support", "Support", "customer")
        ];
        Chart.Matrix = Q1Handoffs;
        PeriodPicker.SelectedValue = "q1";
        _ready = true;
    }

    private void OnPeriodChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (!_ready || PeriodPicker.SelectedValue is not string period)
        {
            return;
        }
        Chart.Matrix = period == "q2" ? Q2Handoffs : Q1Handoffs;
    }

    private void OnClearClick(object? sender, RoutedEventArgs e)
    {
        Chart.ActiveGroupId = null;
    }

    private void OnActiveGroupChanged(object? sender, ChordActiveGroupChangedEventArgs e)
    {
        ClearButton.IsEnabled = e.GroupId is not null;
        if (e.Group is { } group)
        {
            Status.Text = $"Isolated {group.Label} (via {e.ChangeSource}). Click again or press Escape to show all flows.";
        }
        else
        {
            Status.Text = "Switch quarters to morph handoffs, or click an arc, ribbon, or legend row to isolate a team.";
        }
    }
}
