using Avalonia.Controls;
using Avalonia.Threading;
using TKCode.Arc.Mobile;

namespace TKCode.Arc.Gallery.Demos;

public partial class MobileInfiniteScrollBasicDemo : UserControl
{
    private const int MaxItems = 36;
    private int _count;

    public MobileInfiniteScrollBasicDemo()
    {
        InitializeComponent();
        AppendBatch(12);
        FeedScroll.LoadMoreRequested += OnLoadMoreRequested;
        SimulateErrorButton.Click += (_, _) =>
        {
            FeedScroll.IsLoading = false;
            FeedScroll.HasMore = true;
            FeedScroll.HasError = true;
        };
    }

    private void OnLoadMoreRequested(object? sender, LoadMoreRequestedEventArgs e)
    {
        var deferral = e.GetDeferral();
        DispatcherTimer.RunOnce(() =>
        {
            AppendBatch(12);
            if (_count >= MaxItems)
            {
                FeedScroll.HasMore = false;
            }
            deferral.Dispose();
        }, TimeSpan.FromMilliseconds(450));
    }

    private void AppendBatch(int amount)
    {
        for (var i = 0; i < amount && _count < MaxItems; i++)
        {
            _count++;
            FeedGroup.Items.Add(new ListItem
            {
                Content = $"Activity item #{_count}",
                Subtitle = $"Loaded in batch {(_count - 1) / 12 + 1}",
                ShowChevron = true,
            });
        }
    }
}
