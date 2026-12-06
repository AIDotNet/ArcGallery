using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public partial class ZoomIntoUiCustomScreenDemo : UserControl
{
    public ZoomIntoUiCustomScreenDemo()
    {
        InitializeComponent();

        Tour.Stops =
        [
            new ZoomIntoUiStop
            {
                Id = "overview",
                Eyebrow = "01 · Pipeline",
                Badge = "1.0×",
                Title = "Full release overview",
                Description = "See cluster health, canary latency and automated verification together before diving into detail.",
                Zoom = 1.0,
                FocusX = 0.50,
                FocusY = 0.50
            },
            new ZoomIntoUiStop
            {
                Id = "canary",
                Eyebrow = "02 · Latency",
                Badge = "2.2×",
                Title = "Inspect canary performance",
                Description = "Fly into the lower-left telemetry card to highlight edge p95 impact after the rollout.",
                Zoom = 2.2,
                FocusX = 0.24,
                FocusY = 0.64,
                CalloutLabel = "Edge p95",
                CalloutValue = "14 ms"
            },
            new ZoomIntoUiStop
            {
                Id = "checks",
                Eyebrow = "03 · Verification",
                Badge = "2.0×",
                Title = "Confirm zero schema drift",
                Description = "Pan across to the verification summary showing every regional replica passed before promotion.",
                Zoom = 2.0,
                FocusX = 0.68,
                FocusY = 0.64,
                CalloutLabel = "Suites",
                CalloutValue = "412 / 412"
            }
        ];
    }
}
