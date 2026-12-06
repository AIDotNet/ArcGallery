using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace TKCode.Arc.Gallery.Demos;

public partial class InfiniteMoodboardPreviewDemo : UserControl
{
    private const string DefaultStatus = "Drag or flick to roam the endless canvas. Click any study to expand it full frame.";

    public InfiniteMoodboardPreviewDemo()
    {
        InitializeComponent();
        Board.Items = CreateEditorialStudies();
        Board.SelectionChanged += OnSelectionChanged;
    }

    private static List<MoodboardItem> CreateEditorialStudies() =>
    [
        new MoodboardItem
        {
            Id = "kiln-glaze",
            Title = "Kiln glaze No. 4",
            Caption = "Stoneware test tile fired in reduction at 1,280 °C.",
            AccentColor = Color.Parse("#C96A4B"),
            AspectRatio = 0.78
        },
        new MoodboardItem
        {
            Id = "harbour-dusk",
            Title = "Harbour dusk",
            Caption = "Sodium streetlamps reflecting across slack tide.",
            AccentColor = Color.Parse("#2E4A7D"),
            AspectRatio = 1.48
        },
        new MoodboardItem
        {
            Id = "limestone-arcade",
            Title = "Limestone arcade",
            Caption = "Afternoon shadows cutting across a cloister colonnade.",
            AccentColor = Color.Parse("#C9A97E"),
            AspectRatio = 0.72
        },
        new MoodboardItem
        {
            Id = "glasshouse-ferns",
            Title = "Glasshouse ferns",
            Caption = "Condensation on cast-iron ribs after morning misting.",
            AccentColor = Color.Parse("#3D7A68"),
            AspectRatio = 1.32
        },
        new MoodboardItem
        {
            Id = "raw-linen",
            Title = "Raw linen drape",
            Caption = "Unbleached flax weave studied under raking north light.",
            AccentColor = Color.Parse("#B89F8D"),
            AspectRatio = 1.0
        },
        new MoodboardItem
        {
            Id = "exhibition-proof",
            Title = "Exhibition proof",
            Caption = "Two-plate risograph test in vermillion and warm black.",
            AccentColor = Color.Parse("#D94E3B"),
            AspectRatio = 0.75
        },
        new MoodboardItem
        {
            Id = "salt-pan",
            Title = "Salt pan geometry",
            Caption = "Evaporation basins photographed under low winter sun.",
            AccentColor = Color.Parse("#5C8AA6"),
            AspectRatio = 1.56
        },
        new MoodboardItem
        {
            Id = "ochre-courtyard",
            Title = "Ochre courtyard",
            Caption = "Limewash facade weathered by forty coastal summers.",
            AccentColor = Color.Parse("#D49B3E"),
            AspectRatio = 0.82
        },
        new MoodboardItem
        {
            Id = "stage-drapery",
            Title = "Stage drapery",
            Caption = "Heavy wool-velvet folds in an empty rehearsal hall.",
            AccentColor = Color.Parse("#7A4978"),
            AspectRatio = 1.25
        },
        new MoodboardItem
        {
            Id = "basalt-steps",
            Title = "Basalt sea steps",
            Caption = "Wet volcanic stone descending quietly into the cove.",
            AccentColor = Color.Parse("#4A5568"),
            AspectRatio = 0.74
        },
        new MoodboardItem
        {
            Id = "rose-terrazzo",
            Title = "Rose terrazzo",
            Caption = "Crushed Verona marble cast in pale hydraulic cement.",
            AccentColor = Color.Parse("#C97B84"),
            AspectRatio = 1.38
        },
        new MoodboardItem
        {
            Id = "cedar-louvres",
            Title = "Cedar louvres",
            Caption = "Quarter-sawn timber slats filtering steep noon sun.",
            AccentColor = Color.Parse("#9C6341"),
            AspectRatio = 1.0
        }
    ];

    private void OnSelectionChanged(object? sender, InfiniteMoodboardSelectionChangedEventArgs e)
    {
        if (e.NewItem is { } item)
        {
            StatusText.Text = $"Viewing {item.Title} — click, pull down or press Escape to return.";
        }
        else
        {
            StatusText.Text = DefaultStatus;
        }
    }

    private void OnResetView(object? sender, RoutedEventArgs e)
    {
        if (Board.SelectedItem is not null)
        {
            Board.Close();
        }
        Board.ResetView();
    }
}
