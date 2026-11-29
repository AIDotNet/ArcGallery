using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public partial class MobileNumberStepperBasicDemo : UserControl
{
    public MobileNumberStepperBasicDemo()
    {
        InitializeComponent();
        AdultsStepper.ValueChanged += (_, _) => UpdateSummary();
        ChildrenStepper.ValueChanged += (_, _) => UpdateSummary();
        UpdateSummary();
    }

    private void UpdateSummary()
    {
        var total = (int)(AdultsStepper.Value + ChildrenStepper.Value);
        Summary.Text = $"{total} guest{(total == 1 ? string.Empty : "s")} selected. Hold + or − to repeat.";
    }
}
