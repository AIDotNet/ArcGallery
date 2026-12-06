using Avalonia.Controls;

namespace TKCode.Arc.Gallery.Demos;

public partial class FooterMarqueeCustomBrandDemo : UserControl
{
    public FooterMarqueeCustomBrandDemo()
    {
        InitializeComponent();

        Footer.Columns =
        [
            new FooterMarqueeColumn(
                "Platform",
                new FooterMarqueeLink("Components", "/components"),
                new FooterMarqueeLink("Tokens", "/tokens", badge: "New"),
                new FooterMarqueeLink("Motion", "/motion"),
                new FooterMarqueeLink("Changelog", "/changelog")),
            new FooterMarqueeColumn(
                "Developers",
                new FooterMarqueeLink("Documentation", "/docs"),
                new FooterMarqueeLink("API reference", "/api"),
                new FooterMarqueeLink("Status", "https://status.solstice.example", isExternal: true)),
            new FooterMarqueeColumn(
                "Studio",
                new FooterMarqueeLink("About", "/about"),
                new FooterMarqueeLink("Careers", "/careers", badge: "Hiring"),
                new FooterMarqueeLink("Contact", "mailto:hello@solstice.example"))
        ];

        Footer.LegalLinks =
        [
            new FooterMarqueeLink("Privacy", "/privacy"),
            new FooterMarqueeLink("Terms", "/terms"),
            new FooterMarqueeLink("Security", "/security")
        ];

        Footer.LinkInvoked += (_, e) =>
        {
            e.Handled = true;
            var group = e.Column is not null ? e.Column.Title : e.Kind.ToString();
            Log.Text = $"Invoked \"{e.Link.Label}\" in {group} ({e.Link.Href ?? "action"}).";
        };
    }
}
