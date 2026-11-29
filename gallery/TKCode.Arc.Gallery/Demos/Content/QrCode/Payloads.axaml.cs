using Avalonia.Controls;
using TKCode.Arc.Qr;

namespace TKCode.Arc.Gallery.Demos;

public partial class QrCodePayloadsDemo : UserControl
{
    public QrCodePayloadsDemo()
    {
        InitializeComponent();
        ApplyPreset("wifi");

        KindPicker.SelectionChanged += (_, _) =>
        {
            if (KindPicker.SelectedValue is string key)
            {
                ApplyPreset(key);
            }
        };
    }

    private void ApplyPreset(string key)
    {
        string payload = key switch
        {
            "totp" => QrPayload.Totp("TKCode", "alex@acme.dev", "JBSWY3DPEHPK3PXP"),
            "vcard" => QrPayload.VCard("Alex Rivera", phone: "+1-555-0148", email: "alex@acme.dev", organization: "Acme Labs"),
            "geo" => QrPayload.Geo(31.230416, 121.473701),
            _ => QrPayload.WiFi("Studio-5G", "arc-2026-guest")
        };

        PayloadQr.Value = payload;
        PayloadText.Text = payload;
    }
}
