using Avalonia.Controls;
using TKCode.Arc.Primitives;

namespace TKCode.Arc.Gallery.Demos;

public partial class QrCodePreviewDemo : UserControl
{
    public QrCodePreviewDemo()
    {
        InitializeComponent();
        UpdateMeta();

        ValueInput.TextChanged += (_, _) =>
        {
            PreviewQr.Value = ValueInput.Text;
            UpdateMeta();
        };

        CopySvgButton.Click += async (_, _) =>
        {
            var svg = PreviewQr.ToSvg();
            if (!string.IsNullOrEmpty(svg))
            {
                await ArcClipboard.CopyTextAsync(this, svg);
                CopySvgButton.Content = "Copied SVG";
            }
        };
    }

    private void UpdateMeta()
    {
        if (PreviewQr.Matrix is { } m)
        {
            MetaText.Text = $"V{m.Version} · {m.Size}×{m.Size} · ECC {m.ErrorCorrectionLevel}";
        }
        else
        {
            MetaText.Text = PreviewQr.EncodeError.ToString();
        }
    }
}
