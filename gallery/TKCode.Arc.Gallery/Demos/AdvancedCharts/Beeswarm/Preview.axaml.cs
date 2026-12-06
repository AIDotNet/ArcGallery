using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace TKCode.Arc.Gallery.Demos;

public partial class BeeswarmPreviewDemo : UserControl
{
    private const string DefaultStatus =
        "Drag horizontally across the plot to brush a range, click a dot to inspect, or toggle categories below.";

    private static readonly string[] AccountNames =
    [
        "Alder Systems", "Boreal Cloud", "Cairn Analytics", "Driftwood Labs",
        "Elmstreet Bio", "Fieldwork AI", "Grove Logistics", "Harborline Health",
        "Ironwood Pay", "Juniper Robotics", "Kestrel Energy", "Linden Security",
        "Mariner Freight", "Northstar Data", "Oakhaven Retail", "Pinecone Studio",
        "Quarry Finance", "Redwood Media", "Sequoia Compute", "Timberline Ops",
        "Upland Networks", "Verdant Grid", "Wayfarer Travel", "Yarrow Commerce",
        "Acorn Payments", "Birchleaf Audio", "Cedarworks CAD", "Dune Telemetry",
        "Estuary Legal", "Fjord Storage", "Glacier Search", "Heathland Care",
        "Inlet Robotics", "Jasper Billing", "Kelp Shipping", "Larkspur HR",
        "Meadowbrook Food", "Nautilus Bio", "Orchard Print", "Prairie Solar",
        "Quartz Support", "Ridgeline Maps", "Sandstone Dev", "Tidepool Video",
        "Umber Design", "Valley Transit", "Willow Voice", "Zephyr Cargo",
        "Amber Metrics", "Basalt Core", "Clover Mail", "Delta Foundry",
        "Echo Ledger", "Flint Imaging", "Granite Rail", "Haven Fleet",
        "Ivory Docs", "Kodiak Sensors", "Lagoon Craft", "Monarch Supply"
    ];

    private bool _ready;

    public BeeswarmPreviewDemo()
    {
        InitializeComponent();
        Chart.Categories =
        [
            new BeeswarmCategory("enterprise", "Enterprise"),
            new BeeswarmCategory("growth", "Growth"),
            new BeeswarmCategory("starter", "Starter"),
            new BeeswarmCategory("trial", "Trial")
        ];
        Chart.Metrics =
        [
            new BeeswarmMetric(
                "mrr",
                "Monthly recurring revenue",
                BeeswarmScale.Log,
                FormatCurrency,
                FormatCompactCurrency),
            new BeeswarmMetric(
                "seats",
                "Active seats",
                BeeswarmScale.Linear,
                v => string.Create(CultureInfo.InvariantCulture, $"{v:N0} seats"),
                v => string.Create(CultureInfo.InvariantCulture, $"{v:N0}")),
            new BeeswarmMetric(
                "health",
                "Account health",
                BeeswarmScale.Linear,
                v => string.Create(CultureInfo.InvariantCulture, $"{v:0}%"),
                v => string.Create(CultureInfo.InvariantCulture, $"{v:0}%"))
        ];
        Chart.GroupOrder = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["region"] = ["North America", "Europe", "APAC"],
            ["billing"] = ["Annual", "Monthly"]
        };
        Chart.Items = BuildAccounts();
        Chart.Metric = "mrr";

        MetricPicker.SelectedValue = "mrr";
        GroupPicker.SelectedValue = "none";
        _ready = true;
    }

    private static List<BeeswarmItem> BuildAccounts()
    {
        var random = new Random(19);
        string[] regions = ["North America", "Europe", "APAC"];
        var items = new List<BeeswarmItem>(AccountNames.Length);

        for (var i = 0; i < AccountNames.Length; i++)
        {
            string category;
            double mrr;
            double seats;
            double health;
            string billing;

            if (i < 12)
            {
                category = "enterprise";
                mrr = Math.Round(12_000 + random.NextDouble() * 34_000, 0);
                seats = Math.Round(95 + random.NextDouble() * 260, 0);
                health = Math.Round(72 + random.NextDouble() * 26, 0);
                billing = random.NextDouble() < 0.85 ? "Annual" : "Monthly";
            }
            else if (i < 30)
            {
                category = "growth";
                mrr = Math.Round(2_200 + random.NextDouble() * 9_400, 0);
                seats = Math.Round(24 + random.NextDouble() * 88, 0);
                health = Math.Round(58 + random.NextDouble() * 38, 0);
                billing = random.NextDouble() < 0.65 ? "Annual" : "Monthly";
            }
            else if (i < 48)
            {
                category = "starter";
                mrr = Math.Round(420 + random.NextDouble() * 1_650, 0);
                seats = Math.Round(5 + random.NextDouble() * 24, 0);
                health = Math.Round(46 + random.NextDouble() * 44, 0);
                billing = random.NextDouble() < 0.35 ? "Annual" : "Monthly";
            }
            else
            {
                category = "trial";
                mrr = Math.Round(140 + random.NextDouble() * 320, 0);
                seats = Math.Round(2 + random.NextDouble() * 10, 0);
                health = Math.Round(34 + random.NextDouble() * 48, 0);
                billing = "Monthly";
            }

            var region = regions[i % regions.Length];
            var values = new KeyValuePair<string, double>[]
            {
                new("mrr", mrr),
                new("seats", seats),
                new("health", health)
            };
            var groups = new KeyValuePair<string, string>[]
            {
                new("region", region),
                new("billing", billing)
            };

            items.Add(new BeeswarmItem($"acct-{i + 1:00}", AccountNames[i], category, values, groups));
        }

        return items;
    }

    private static string FormatCurrency(double value)
        => string.Create(CultureInfo.InvariantCulture, $"${value:N0}");

    private static string FormatCompactCurrency(double value)
    {
        if (value >= 1000)
        {
            return string.Create(CultureInfo.InvariantCulture, $"${value / 1000.0:0.#}k");
        }
        return string.Create(CultureInfo.InvariantCulture, $"${value:N0}");
    }

    private void OnMetricChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (!_ready || MetricPicker.SelectedValue is not string key)
        {
            return;
        }
        Chart.Metric = key;
    }

    private void OnGroupChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (!_ready || GroupPicker.SelectedValue is not string key)
        {
            return;
        }
        Chart.GroupBy = key == "none" ? null : key;
    }

    private void OnClearBrushClick(object? sender, RoutedEventArgs e)
    {
        Chart.ClearBrush();
    }

    private void OnBrushChanged(object? sender, BeeswarmBrushChangedEventArgs e)
    {
        ClearBrushButton.IsEnabled = e.Range is not null;
        if (e.Range is null)
        {
            Status.Text = DefaultStatus;
            return;
        }
        var totalMrr = 0.0;
        for (var i = 0; i < e.SelectedItems.Count; i++)
        {
            totalMrr += e.SelectedItems[i].ValueOf("mrr");
        }
        var noun = e.SelectedItems.Count == 1 ? "account" : "accounts";
        Status.Text = $"Brushed {e.SelectedItems.Count} {noun} · Combined MRR {FormatCurrency(totalMrr)}";
    }

    private void OnItemInvoked(object? sender, BeeswarmItemEventArgs e)
    {
        if (e.Item is not { } item)
        {
            return;
        }
        var rowSuffix = string.IsNullOrEmpty(e.Row) ? string.Empty : $" · {e.Row}";
        var mrr = FormatCurrency(item.ValueOf("mrr"));
        var seats = string.Create(CultureInfo.InvariantCulture, $"{item.ValueOf("seats"):N0} seats");
        var health = string.Create(CultureInfo.InvariantCulture, $"{item.ValueOf("health"):0}% health");
        Status.Text = $"Selected {item.Label} ({e.Category}{rowSuffix}) · {mrr} · {seats} · {health}";
    }
}
