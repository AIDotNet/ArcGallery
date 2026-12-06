using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace TKCode.Arc.Gallery.Demos;

public partial class GooeyMenuPreviewDemo : UserControl
{
    public GooeyMenuPreviewDemo()
    {
        InitializeComponent();

        Menu.ItemInvoked += (_, e) =>
        {
            if (e.Item.Glyph is not null)
            {
                LastGlyph.Data = e.Item.Glyph;
            }
            var shortcut = string.IsNullOrWhiteSpace(e.Item.Shortcut) ? string.Empty : $" ({e.Item.Shortcut})";
            LastActionText.Text = $"Invoked: {e.Item.Label}{shortcut}";
        };

        Menu.IsOpenChanged += (_, e) =>
        {
            ToggleMenuButton.Content = e.IsOpen ? "Close menu" : "Open menu";
        };

        DirectionPicker.SelectionChanged += (_, _) => ApplyDirection();
        ToggleMenuButton.Click += (_, _) => Menu.Toggle();
    }

    private void ApplyDirection()
    {
        switch (DirectionPicker.SelectedValue as string)
        {
            case "down":
                Menu.Direction = GooeyMenuDirection.Down;
                Menu.LabelSide = GooeyMenuLabelSide.Start;
                Menu.HorizontalAlignment = HorizontalAlignment.Right;
                Menu.VerticalAlignment = VerticalAlignment.Top;
                Menu.Margin = new Thickness(0, 24, 36, 0);
                break;
            case "left":
                Menu.Direction = GooeyMenuDirection.Left;
                Menu.HorizontalAlignment = HorizontalAlignment.Right;
                Menu.VerticalAlignment = VerticalAlignment.Center;
                Menu.Margin = new Thickness(0, 0, 36, 0);
                break;
            case "right":
                Menu.Direction = GooeyMenuDirection.Right;
                Menu.HorizontalAlignment = HorizontalAlignment.Left;
                Menu.VerticalAlignment = VerticalAlignment.Center;
                Menu.Margin = new Thickness(36, 0, 0, 0);
                break;
            default:
                Menu.Direction = GooeyMenuDirection.Up;
                Menu.LabelSide = GooeyMenuLabelSide.Start;
                Menu.HorizontalAlignment = HorizontalAlignment.Right;
                Menu.VerticalAlignment = VerticalAlignment.Bottom;
                Menu.Margin = new Thickness(0, 0, 36, 24);
                break;
        }
    }
}
