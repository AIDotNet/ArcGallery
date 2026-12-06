using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public partial class TreeViewSelectedColorsDemo : UserControl
{
    public TreeViewSelectedColorsDemo()
    {
        InitializeComponent();
        Tree.SelectedItem = DefaultSelected;
    }
}
