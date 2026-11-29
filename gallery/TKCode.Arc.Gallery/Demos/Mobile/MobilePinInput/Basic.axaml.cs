using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public partial class MobilePinInputBasicDemo : UserControl
{
    public MobilePinInputBasicDemo()
    {
        InitializeComponent();
        OtpInput.CodeChanged += (_, e) =>
        {
            if (OtpInput.HasError)
            {
                OtpInput.HasError = false;
            }
            OtpStatus.Text = string.IsNullOrEmpty(e.Code)
                ? "Tap the boxes and type or paste a 6-digit code."
                : $"Entered: {e.Code}";
        };
        OtpInput.Completed += (_, e) => OtpStatus.Text = $"Verified code: {e.Code}";
        FillButton.Click += (_, _) => OtpInput.Code = "482-916";
        ErrorButton.Click += (_, _) => OtpInput.HasError = !OtpInput.HasError;
        ClearButton.Click += (_, _) => OtpInput.Clear();
    }
}
