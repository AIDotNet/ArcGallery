using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public partial class MobileCarouselPagerBasicDemo : UserControl
{
    public MobileCarouselPagerBasicDemo()
    {
        InitializeComponent();
        PrevButton.Click += (_, _) => Pager.Previous();
        NextButton.Click += (_, _) => Pager.Next();
        Pager.SelectionChanged += (_, e) => PageLabel.Text = $"Slide {e.NewIndex + 1} of {Pager.PageCount}";
    }
}
