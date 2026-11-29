using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public partial class QrCodeStatusOverlaysDemo : UserControl
{
    private int _session = 1;

    public QrCodeStatusOverlaysDemo()
    {
        InitializeComponent();

        StatusPicker.SelectionChanged += (_, _) =>
        {
            if (StatusPicker.SelectedValue is string name && Enum.TryParse<QrCodeStatus>(name, out var status))
            {
                SessionQr.Status = status;
            }
        };

        SessionQr.Refreshed += (_, _) =>
        {
            _session++;
            SessionQr.Value = $"https://acme.dev/login/session-{_session:D2}";
            SessionQr.Status = QrCodeStatus.Active;
            StatusPicker.SelectedValue = nameof(QrCodeStatus.Active);
            EventLog.Text = $"Issued session-{_session:D2} and returned to Active.";
        };
    }
}
