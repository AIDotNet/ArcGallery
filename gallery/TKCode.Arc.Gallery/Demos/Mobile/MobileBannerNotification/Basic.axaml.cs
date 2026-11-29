using Avalonia.Controls;
using TKCode.Arc.Mobile;

namespace TKCode.Arc.Gallery.Demos;

public partial class MobileBannerNotificationBasicDemo : UserControl
{
    public MobileBannerNotificationBasicDemo()
    {
        InitializeComponent();
        InfoButton.Click += (_, _) =>
        {
            Banner.ActionText = null;
            Banner.Show("New message", "Alex shared the Q4 roadmap with you.", BannerTone.Info);
        };
        SuccessButton.Click += (_, _) =>
        {
            Banner.ActionText = null;
            Banner.Show("Changes saved", "Synced across all devices.", BannerTone.Success);
        };
        WarningButton.Click += (_, _) =>
        {
            Banner.ActionText = null;
            Banner.Show("Low storage", "Only 1.2 GB remaining on this device.", BannerTone.Warning);
        };
        DangerButton.Click += (_, _) =>
        {
            Banner.ActionText = "Retry";
            Banner.Show("Upload failed", "Check your connection and try again.", BannerTone.Danger);
        };
        Banner.ActionInvoked += (_, _) => StatusLabel.Text = "Retrying upload…";
    }
}
