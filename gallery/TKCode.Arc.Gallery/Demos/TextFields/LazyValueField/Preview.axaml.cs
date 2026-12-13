using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public partial class LazyValueFieldPreviewDemo : UserControl
{
    public LazyValueFieldPreviewDemo()
    {
        InitializeComponent();
        CommitButton.Click += (_, _) =>
        {
            SetpointField.Commit();
            PressureField.Commit();
        };
        RevertButton.Click += (_, _) =>
        {
            SetpointField.Revert();
            PressureField.Revert();
        };
    }
}
