using Avalonia.Controls;
using TKCode.Arc.Mobile;

namespace TKCode.Arc.Gallery.Demos;

public partial class MobileTouchSliderBasicDemo : UserControl
{
    public MobileTouchSliderBasicDemo()
    {
        InitializeComponent();
        BrightnessSlider.ValueChanged += (_, e) => BrightnessLabel.Text = $"{e.NewValue:0}%";
        TextSizeSlider.ValueChanged += (_, e) => TextSizeLabel.Text = $"{e.NewValue:0} pt";
    }
}
