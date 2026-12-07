using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace TKCode.Arc.Gallery.Demos;

public partial class FolderStackPreviewDemo : UserControl
{
    private const string DefaultStatus = "Hover or click the folder to fan its photos. Click any card to preview.";

    public FolderStackPreviewDemo()
    {
        InitializeComponent();
        Folder.ItemsSource = CreateMoodboardFiles();
        Folder.OpenChanged += OnOpenChanged;
        Folder.SelectionChanged += OnSelectionChanged;
    }

    private static IReadOnlyList<FolderStackItem> CreateMoodboardFiles()
    {
        var specs = new (string Id, string Title, string Alt, int Scene, string Accent)[]
        {
            ("lounge-chair", "lounge-chair.jpg", "Oak lounge chair", 0, "#C96A4B"),
            ("ceramic-lamp", "ceramic-lamp.jpg", "Ceramic lamp", 1, "#2E4A7D"),
            ("terracotta-waves", "terracotta-waves.jpg", "Terracotta waves", 8, "#D49B3E"),
            ("linen-throw", "linen-throw.jpg", "Linen throws", 3, "#B89F8D"),
            ("stoneware-cups", "stoneware-cups.jpg", "Stoneware cups", 5, "#3D7A68"),
            ("bedroom", "bedroom.jpg", "Oak headboard bedroom", 6, "#5C8AA6"),
            ("sunroom", "sunroom.jpg", "Sunroom dining table", 7, "#7A4978")
        };

        var items = new FolderStackItem[specs.Length];
        for (var i = 0; i < specs.Length; i++)
        {
            var s = specs[i];
            items[i] = new FolderStackItem
            {
                Id = s.Id,
                Title = s.Title,
                Alt = s.Alt,
                ImageSource = ImageSource.FromBitmap(PhotosDemoArt.Scene(s.Scene, 400, 500)),
                AccentColor = Color.Parse(s.Accent)
            };
        }
        return items;
    }

    private void OnOpenChanged(object? sender, FolderStackOpenChangedEventArgs e)
    {
        ToggleButton.Content = e.IsOpen ? "Close folder" : "Open folder";
        if (!e.IsOpen)
        {
            StatusText.Text = DefaultStatus;
        }
    }

    private void OnSelectionChanged(object? sender, FolderStackSelectionChangedEventArgs e)
    {
        if (e.NewItem is { } item)
        {
            StatusText.Text = $"Previewing {item.Title} — click outside or press Escape to return.";
        }
        else if (Folder.IsOpen)
        {
            StatusText.Text = "Click any fanned card to preview, or use Left/Right arrows.";
        }
        else
        {
            StatusText.Text = DefaultStatus;
        }
    }

    private void OnToggleFolder(object? sender, RoutedEventArgs e)
    {
        Folder.Toggle();
    }
}
