using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;

namespace TKCode.Arc.Gallery.Demos;

public partial class GradientMeshBackgroundModeDemo : UserControl
{
    private int _moodIndex;

    public GradientMeshBackgroundModeDemo()
    {
        InitializeComponent();
        ActualThemeVariantChanged += OnThemeVariantChanged;
        ApplyMood(0);
    }

    private void OnDawnClick(object? sender, RoutedEventArgs e) => ApplyMood(0);

    private void OnAuroraClick(object? sender, RoutedEventArgs e) => ApplyMood(1);

    private void OnBotanicalClick(object? sender, RoutedEventArgs e) => ApplyMood(2);

    private void OnThemeVariantChanged(object? sender, EventArgs e) => ApplyMood(_moodIndex);

    private void ApplyMood(int index)
    {
        _moodIndex = index;
        var dark = ActualThemeVariant == ThemeVariant.Dark;
        var (baseColor, grain, points) = CreateMood(index, dark);
        Backdrop.BaseColor = baseColor;
        Backdrop.Grain = grain;
        Backdrop.Points = points;

        DawnButton.Variant = index == 0 ? ButtonVariant.Primary : ButtonVariant.Secondary;
        AuroraButton.Variant = index == 1 ? ButtonVariant.Primary : ButtonVariant.Secondary;
        BotanicalButton.Variant = index == 2 ? ButtonVariant.Primary : ButtonVariant.Secondary;
    }

    private static (Color BaseColor, double Grain, IReadOnlyList<GradientMeshPoint> Points) CreateMood(int index, bool dark)
    {
        if (dark)
        {
            if (index == 1)
            {
                return (
                    Color.Parse("#0B1026"),
                    0.28,
                    [
                        new GradientMeshPoint(Color.Parse("#1D4ED8"), 0.14, 0.20, 0.72, "Cobalt"),
                        new GradientMeshPoint(Color.Parse("#0F766E"), 0.86, 0.18, 0.66, "Teal"),
                        new GradientMeshPoint(Color.Parse("#6D28D9"), 0.82, 0.84, 0.62, "Violet"),
                        new GradientMeshPoint(Color.Parse("#0369A1"), 0.18, 0.84, 0.62, "Ocean")
                    ]);
            }
            if (index == 2)
            {
                return (
                    Color.Parse("#0B1C1A"),
                    0.24,
                    [
                        new GradientMeshPoint(Color.Parse("#047857"), 0.16, 0.22, 0.70, "Emerald"),
                        new GradientMeshPoint(Color.Parse("#0F766E"), 0.86, 0.20, 0.64, "Pine"),
                        new GradientMeshPoint(Color.Parse("#1E3A8A"), 0.82, 0.84, 0.60, "Indigo"),
                        new GradientMeshPoint(Color.Parse("#166534"), 0.18, 0.82, 0.62, "Moss")
                    ]);
            }
            return (
                Color.Parse("#1A1124"),
                0.30,
                [
                    new GradientMeshPoint(Color.Parse("#6D28D9"), 0.14, 0.18, 0.68, "Plum"),
                    new GradientMeshPoint(Color.Parse("#C2410C"), 0.86, 0.22, 0.60, "Ember"),
                    new GradientMeshPoint(Color.Parse("#BE185D"), 0.82, 0.86, 0.58, "Rose"),
                    new GradientMeshPoint(Color.Parse("#3730A3"), 0.16, 0.84, 0.62, "Indigo")
                ]);
        }

        if (index == 1)
        {
            return (
                Color.Parse("#EFF5FC"),
                0.22,
                [
                    new GradientMeshPoint(Color.Parse("#8CD3FF"), 0.14, 0.20, 0.64, "Sky"),
                    new GradientMeshPoint(Color.Parse("#A8B2FF"), 0.86, 0.18, 0.60, "Iris"),
                    new GradientMeshPoint(Color.Parse("#86E6C6"), 0.82, 0.84, 0.58, "Mint"),
                    new GradientMeshPoint(Color.Parse("#CBB2FF"), 0.18, 0.84, 0.56, "Lilac")
                ]);
        }
        if (index == 2)
        {
            return (
                Color.Parse("#F2F8F4"),
                0.20,
                [
                    new GradientMeshPoint(Color.Parse("#8CE0B8"), 0.16, 0.22, 0.64, "Sage"),
                    new GradientMeshPoint(Color.Parse("#7AD9D0"), 0.86, 0.20, 0.58, "Seafoam"),
                    new GradientMeshPoint(Color.Parse("#F7CE8B"), 0.82, 0.84, 0.56, "Sand"),
                    new GradientMeshPoint(Color.Parse("#9EC5E8"), 0.18, 0.82, 0.58, "Mist")
                ]);
        }
        return (
            Color.Parse("#FAF3E8"),
            0.24,
            [
                new GradientMeshPoint(Color.Parse("#FFB978"), 0.14, 0.18, 0.62, "Apricot"),
                new GradientMeshPoint(Color.Parse("#F7A1C4"), 0.86, 0.22, 0.58, "Rose"),
                new GradientMeshPoint(Color.Parse("#FF8E6E"), 0.82, 0.86, 0.56, "Coral"),
                new GradientMeshPoint(Color.Parse("#B4BCFF"), 0.16, 0.84, 0.58, "Periwinkle")
            ]);
    }
}
