using Avalonia.Controls;
using TKCode.Arc.Mobile;

namespace TKCode.Arc.Gallery.Demos;

public partial class MobileSwipeableRowBasicDemo : UserControl
{
    private static readonly (string Title, string Subtitle)[] s_initial =
    [
        ("Design review", "Updated the mobile safe-area tokens"),
        ("Release 1.4.0", "Checklist ready for sign-off"),
        ("Invoice #2048", "Paid via card ending 4242"),
        ("Weekly digest", "12 new pull requests merged"),
    ];

    public MobileSwipeableRowBasicDemo()
    {
        InitializeComponent();
        ResetButton.Click += (_, _) => Populate();
        Populate();
    }

    private void Populate()
    {
        InboxGroup.Items.Clear();
        foreach (var (title, subtitle) in s_initial)
        {
            InboxGroup.Items.Add(CreateRow(title, subtitle));
        }
        Status.Text = "Swipe a row right to pin or left to archive or delete.";
    }

    private SwipeableRow CreateRow(string title, string subtitle)
    {
        var item = new ListItem { Content = title, Subtitle = subtitle, ShowChevron = true };
        var row = new SwipeableRow { Content = item };

        var pin = new SwipeRowAction { Label = "Pin", Icon = ArcIcons.Pin, Role = SwipeRowActionRole.Primary };
        var archive = new SwipeRowAction { Label = "Archive", Icon = ArcIcons.Archive };
        var delete = new SwipeRowAction { Label = "Delete", Icon = ArcIcons.Trash2, Role = SwipeRowActionRole.Destructive };

        row.LeadingActions.Add(pin);
        row.TrailingActions.Add(archive);
        row.TrailingActions.Add(delete);

        row.ActionInvoked += (_, e) =>
        {
            if (ReferenceEquals(e.Action, delete))
            {
                InboxGroup.Items.Remove(row);
                Status.Text = $"Deleted “{title}”. Tap Reset to restore.";
            }
            else if (ReferenceEquals(e.Action, archive))
            {
                InboxGroup.Items.Remove(row);
                Status.Text = $"Archived “{title}”. Tap Reset to restore.";
            }
            else if (ReferenceEquals(e.Action, pin))
            {
                Status.Text = $"Pinned “{title}”.";
            }
        };

        return row;
    }
}
