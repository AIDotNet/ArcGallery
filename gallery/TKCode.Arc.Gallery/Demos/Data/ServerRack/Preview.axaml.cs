using Avalonia.Controls;
using Avalonia.Interactivity;

namespace TKCode.Arc.Gallery.Demos;

public partial class ServerRackPreviewDemo : UserControl
{
    private readonly IReadOnlyList<ServerRackUnit> _units;

    public ServerRackPreviewDemo()
    {
        InitializeComponent();
        _units = ServerRack.CreateDefaultUnits();
        Rack.ItemsSource = _units;
        UpdateButtonState();
    }

    private void OnSimulateFault(object? sender, RoutedEventArgs e)
    {
        var healthy = _units.Where(u => u.Status == ServerRackUnitStatus.Healthy).ToList();
        if (healthy.Count == 0)
        {
            return;
        }
        var picked = healthy[Random.Shared.Next(healthy.Count)];
        picked.Status = ServerRackUnitStatus.Error;
        UpdateButtonState();
    }

    private void OnUnitStatusChanged(object? sender, ServerRackUnitStatusChangedEventArgs e) => UpdateButtonState();

    private void UpdateButtonState()
    {
        SimulateFaultButton.IsEnabled = _units.Any(u => u.Status == ServerRackUnitStatus.Healthy);
    }
}
