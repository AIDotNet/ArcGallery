using Avalonia.Controls;
using TKCode.Arc.Mobile;

namespace TKCode.Arc.Gallery.Demos;

public partial class MobileModalPageBasicDemo : UserControl
{
    public MobileModalPageBasicDemo()
    {
        InitializeComponent();
        OpenSheetButton.Click += (_, _) =>
        {
            ComposeModal.Presentation = ModalPagePresentation.Sheet;
            ComposeModal.IsOpen = true;
        };
        OpenFullButton.Click += (_, _) =>
        {
            ComposeModal.Presentation = ModalPagePresentation.FullScreen;
            ComposeModal.IsOpen = true;
        };
        CancelButton.Click += (_, _) => ComposeModal.IsOpen = false;
        SaveButton.Click += (_, _) =>
        {
            var title = string.IsNullOrWhiteSpace(TitleField.Text) ? "Untitled note" : TitleField.Text.Trim();
            Status.Text = $"Saved “{title}”.";
            TitleField.Clear();
            BodyArea.Clear();
            ComposeModal.IsOpen = false;
        };
    }
}
