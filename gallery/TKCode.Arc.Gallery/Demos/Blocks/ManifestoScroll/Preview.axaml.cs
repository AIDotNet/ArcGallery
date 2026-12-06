using System;
using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public partial class ManifestoScrollPreviewDemo : UserControl
{
    private bool _syncing;

    public ManifestoScrollPreviewDemo()
    {
        InitializeComponent();

        // Keep the preview slider and ManifestoScroll.Progress synced in both directions
        // so dragging the rail, scrolling the wheel, or scrubbing the slider all work together.
        Scrub.ValueChanged += (_, _) =>
        {
            if (_syncing)
            {
                return;
            }
            _syncing = true;
            try
            {
                Manifesto.Progress = Scrub.Value / 100.0;
            }
            finally
            {
                _syncing = false;
            }
            UpdateStatus();
        };

        Manifesto.PropertyChanged += (_, e) =>
        {
            if (e.Property != ManifestoScroll.ProgressProperty || _syncing)
            {
                return;
            }
            _syncing = true;
            try
            {
                Scrub.Value = Math.Round(Manifesto.Progress * 100.0, 1);
            }
            finally
            {
                _syncing = false;
            }
            UpdateStatus();
        };

        Manifesto.ActiveSentenceChanged += (_, _) => UpdateStatus();
        Manifesto.SignatureCompleted += (_, _) => UpdateStatus();

        ReplayButton.Click += (_, _) =>
        {
            Manifesto.Replay();
            UpdateStatus();
        };

        UpdateStatus();
    }

    private void UpdateStatus()
    {
        var total = Manifesto.EffectiveSentences.Count;
        var percent = (int)Math.Round(Manifesto.Progress * 100.0);
        if (Manifesto.IsSignatureComplete)
        {
            Status.Text = $"100% · All {total} sentences locked · Signed by {Manifesto.AuthorName}";
        }
        else
        {
            var active = Math.Max(1, Manifesto.ActiveSentenceIndex + 1);
            Status.Text = $"{percent}% · Sentence {active} of {total} · Drag the slider, use the wheel, or click the trailing rail.";
        }
    }
}
