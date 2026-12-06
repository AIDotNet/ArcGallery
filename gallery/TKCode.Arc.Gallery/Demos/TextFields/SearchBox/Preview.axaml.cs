using System.Collections.ObjectModel;
using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public partial class SearchBoxPreviewDemo : UserControl
{
    private static readonly string[] AllItems =
    [
        "Design tokens overview",
        "Release notes 1.3.3",
        "Workspace settings",
        "Keyboard shortcuts",
        "Team permissions"
    ];

    private readonly ObservableCollection<string> _visible = new(AllItems);

    public SearchBoxPreviewDemo()
    {
        InitializeComponent();
        Results.ItemsSource = _visible;
        Box.TextChanged += (_, _) => Filter(Box.Text);
    }

    private void Filter(string? query)
    {
        var q = query?.Trim() ?? string.Empty;
        Heading.Text = q.Length == 0 ? "Recent items" : $"Matches for \"{q}\"";
        _visible.Clear();
        foreach (var item in AllItems)
        {
            if (q.Length == 0 || item.Contains(q, StringComparison.OrdinalIgnoreCase))
            {
                _visible.Add(item);
            }
        }
        if (_visible.Count == 0)
        {
            _visible.Add("No matching items.");
        }
    }
}
