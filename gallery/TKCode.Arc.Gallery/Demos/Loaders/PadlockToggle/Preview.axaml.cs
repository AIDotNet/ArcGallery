using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public partial class PadlockTogglePreviewDemo : UserControl
{
    public PadlockTogglePreviewDemo()
    {
        InitializeComponent();
        Padlock.LockedChanged += (_, e) => UpdateStatus(e.IsLocked);
        Padlock.Snapped += (_, e) =>
        {
            SnapNote.Text = e.IsLocked
                ? "Shackle snapped into the body — link restricted."
                : "Shackle popped open — link is public again.";
        };
        ToggleButton.Click += (_, _) => Padlock.Toggle();
        UpdateStatus(Padlock.IsLocked);
    }

    private void UpdateStatus(bool isLocked)
    {
        StatusPill.Classes.Set("locked", isLocked);
        StatusGlyph.Data = isLocked ? ArcIcons.Lock : ArcIcons.LockOpen;
        StatusText.Text = isLocked ? "Invite only" : "Public link";
        ToggleButton.Content = isLocked ? "Unlock" : "Lock";
    }
}
