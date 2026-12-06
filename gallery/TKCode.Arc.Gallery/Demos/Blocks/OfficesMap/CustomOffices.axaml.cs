using System;
using Avalonia.Collections;
using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public partial class OfficesMapCustomOfficesDemo : UserControl
{
    public OfficesMapCustomOfficesDemo()
    {
        InitializeComponent();

        // Pin a Wednesday 14:30 UTC instant so daytime and evening studios stay consistent in the preview.
        Map.ReferenceTimeUtc = new DateTimeOffset(2026, 6, 17, 14, 30, 0, TimeSpan.Zero);
        Map.Offices =
        [
            new OfficeLocation
            {
                Id = "montreal",
                City = "Montreal",
                Country = "Canada",
                Address = "400 Rue Saint-Paul Ouest",
                Latitude = 45.5017,
                Longitude = -73.5673,
                TimeZoneId = "America/Toronto",
                UtcOffset = TimeSpan.FromHours(-4),
                Headcount = 26,
                IsHeadquarters = true,
                LabelSide = OfficeLabelSide.Left,
                Note = "Headquarters — core runtime, design systems & documentation",
                ActionLabel = "View Montreal studio",
                Members = new AvaloniaList<OfficeTeamMember>
                {
                    new("Camille Bouchard", "Principal Designer"),
                    new("Noah Tremblay", "Staff Engineer"),
                    new("Farah Haddad", "Product Lead")
                }
            },
            new OfficeLocation
            {
                Id = "lisbon",
                City = "Lisbon",
                Country = "Portugal",
                Address = "Rua da Prata 80, Baixa",
                Latitude = 38.7223,
                Longitude = -9.1393,
                TimeZoneId = "Europe/Lisbon",
                UtcOffset = TimeSpan.FromHours(1),
                Headcount = 19,
                LabelSide = OfficeLabelSide.Left,
                Note = "European customer engineering & brand studio",
                ActionLabel = "View Lisbon studio",
                Members = new AvaloniaList<OfficeTeamMember>
                {
                    new("Ines Ferreira", "Brand Director"),
                    new("Mateo Silva", "Solutions Engineer")
                }
            },
            new OfficeLocation
            {
                Id = "zurich",
                City = "Zurich",
                Country = "Switzerland",
                Address = "Talstrasse 62, Kreis 1",
                Latitude = 47.3769,
                Longitude = 8.5417,
                TimeZoneId = "Europe/Zurich",
                UtcOffset = TimeSpan.FromHours(2),
                Headcount = 15,
                LabelSide = OfficeLabelSide.Right,
                Note = "Distributed storage, security & cryptography",
                ActionLabel = "View Zurich studio",
                Members = new AvaloniaList<OfficeTeamMember>
                {
                    new("Lukas Meier", "Security Architect"),
                    new("Anja Keller", "Systems Engineer")
                }
            },
            new OfficeLocation
            {
                Id = "singapore",
                City = "Singapore",
                Country = "Singapore",
                Address = "18 Robinson Road, Level 14",
                Latitude = 1.3521,
                Longitude = 103.8198,
                TimeZoneId = "Asia/Singapore",
                UtcOffset = TimeSpan.FromHours(8),
                Headcount = 14,
                LabelSide = OfficeLabelSide.Right,
                Note = "APAC reliability, partner engineering & support",
                ActionLabel = "View Singapore studio",
                Members = new AvaloniaList<OfficeTeamMember>
                {
                    new("Wei Ling Tan", "Reliability Lead"),
                    new("Rohan Nair", "Partner Engineer")
                }
            }
        ];

        Map.SelectionChanged += (_, e) =>
        {
            if (e.NewOffice is { } office)
            {
                Status.Text = $"Selected {office.City}, {office.Country} ({office.Headcount} people).";
            }
            else
            {
                Status.Text = "Detail card closed. Pick any beacon to open it again.";
            }
        };

        Map.OfficeInvoked += (_, e) =>
        {
            Status.Text = $"Invoked action for {e.Office.City}: \"{e.Office.ActionLabel ?? "Explore office"}\".";
        };
    }
}
