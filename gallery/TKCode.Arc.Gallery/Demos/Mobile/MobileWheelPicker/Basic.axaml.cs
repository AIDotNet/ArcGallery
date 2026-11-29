using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public partial class MobileWheelPickerBasicDemo : UserControl
{
    public MobileWheelPickerBasicDemo()
    {
        InitializeComponent();
        for (var h = 0; h < 24; h++)
        {
            HourWheel.Items.Add(h.ToString("00"));
        }
        for (var m = 0; m < 60; m += 5)
        {
            MinuteWheel.Items.Add(m.ToString("00"));
        }
        HourWheel.SelectedIndex = 9;
        MinuteWheel.SelectedIndex = 6;
        HourWheel.SelectionChanged += (_, _) => UpdateLabel();
        MinuteWheel.SelectionChanged += (_, _) => UpdateLabel();
        UpdateLabel();
    }

    private void UpdateLabel()
    {
        SelectedLabel.Text = $"Selected: {HourWheel.SelectedItem ?? "00"}:{MinuteWheel.SelectedItem ?? "00"}";
    }
}
