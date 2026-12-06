using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public partial class AuroraHeroCustomQueueDemo : UserControl
{
    public AuroraHeroCustomQueueDemo()
    {
        InitializeComponent();

        Hero.TriageItems =
        [
            new AuroraHeroTriageItem
            {
                Id = "rel-edge-104",
                Key = "EDG-104",
                Title = "Regional DNS health probe flickered during certificate rotation",
                Team = "Infra",
                TeamKey = "EDG",
                Priority = "High",
                Status = "Routed",
                Timestamp = "6m",
                AssigneeInitials = "AL",
                AssigneeName = "Amara Lin",
                IsRouted = true,
                Reasons =
                [
                    "Alert originates in edge/dns-probe/rotator.go",
                    "Infra owns certificate automation across all POPs"
                ]
            },
            new AuroraHeroTriageItem
            {
                Id = "rel-pay-219",
                Key = "PAY-219",
                Title = "Invoice webhook payload missing tax exemption reference",
                Team = "API",
                TeamKey = "PAY",
                Priority = "Medium",
                Status = "Routed",
                Timestamp = "19m",
                AssigneeInitials = "SR",
                AssigneeName = "Soren Patel",
                IsRouted = true,
                Reasons =
                [
                    "Schema diff detected in billing/webhooks/invoice.json",
                    "API billing rotation holds CODEOWNERS approval"
                ]
            },
            new AuroraHeroTriageItem
            {
                Id = "inc-auth-1",
                Title = "SAML assertion clock skew rejects enterprise login in eu-north",
                Team = "API",
                TeamKey = "PAY",
                Priority = "Urgent",
                AssigneeInitials = "NR",
                AssigneeName = "Nadia Rao",
                IsRouted = false,
                Reasons =
                [
                    "Identity trace enters auth/saml/validator.go:88",
                    "Clock skew exceeded 120 s tolerance on 3 tenants"
                ]
            },
            new AuroraHeroTriageItem
            {
                Id = "inc-web-2",
                Title = "Live log tail loses follow mode when switching environment filters",
                Team = "Web",
                TeamKey = "WEB",
                Priority = "Medium",
                AssigneeInitials = "MK",
                AssigneeName = "Maya Kim",
                IsRouted = false,
                Reasons =
                [
                    "Stack points to apps/console/logs/StreamViewport.tsx",
                    "Web owns live telemetry console components"
                ]
            }
        ];

        Hero.TriageItemRouted += (_, e) =>
        {
            Log.Text = $"Routed {e.Item.Key} to {e.Item.Team} ({e.Item.AssigneeName ?? e.Item.AssigneeInitials}) · {e.RoutedCount} today.";
        };

        RouteButton.Click += (_, _) => Hero.RouteNextItem();
        ResetButton.Click += (_, _) =>
        {
            Hero.ResetTriage();
            Log.Text = "Queue reset to initial state.";
        };
    }
}
