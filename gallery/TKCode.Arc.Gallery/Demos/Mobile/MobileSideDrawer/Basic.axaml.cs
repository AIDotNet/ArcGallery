using Avalonia.Controls;
using TKCode.Arc.Mobile;

namespace TKCode.Arc.Gallery.Demos;

public partial class MobileSideDrawerBasicDemo : UserControl
{
    public MobileSideDrawerBasicDemo()
    {
        InitializeComponent();
        LeftMenuButton.Click += (_, _) => OpenSide(SideDrawerSide.Left, "Navigation");
        OpenLeftButton.Click += (_, _) => OpenSide(SideDrawerSide.Left, "Navigation");
        RightFilterButton.Click += (_, _) => OpenSide(SideDrawerSide.Right, "Filters");
        OpenRightButton.Click += (_, _) => OpenSide(SideDrawerSide.Right, "Filters");
        CloseDrawerButton.Click += (_, _) => Drawer.IsOpen = false;
        InboxItem.Click += (_, _) => SelectView("Inbox");
        StarredItem.Click += (_, _) => SelectView("Starred");
        ArchiveItem.Click += (_, _) => SelectView("Archive");
    }

    private void OpenSide(SideDrawerSide side, string title)
    {
        Drawer.Side = side;
        DrawerHeader.Title = title;
        Drawer.IsOpen = true;
    }

    private void SelectView(string name)
    {
        SelectionLabel.Text = $"Active view: {name}";
        Drawer.IsOpen = false;
    }
}
