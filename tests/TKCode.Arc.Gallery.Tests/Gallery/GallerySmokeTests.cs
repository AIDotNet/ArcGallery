using TKCode.Arc.Gallery.Catalog;
using TKCode.Arc.Gallery.Pages;
using TKCode.Arc.Gallery.Shell;
using System.Collections.ObjectModel;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace TKCode.Arc.Tests.Gallery;

/// <summary>Renders the gallery shell and every implemented page in light and dark (catches theme/template errors).</summary>
public class GallerySmokeTests
{
    [AvaloniaFact]
    public void Catalog_Lists_All_Components()
    {
        GalleryCatalog.Count.ShouldBe(135);
        GalleryCatalog.Categories.Length.ShouldBe(22);
        // PageViewer sits in Arc's Media group but has no Arc original to link to (design/components/pdf/pdf.md, section 1).
        // AvatarUpload sits in the Editors group but is an independent implementation of a Pro-like component, so it does not
        // link to an Arc page (design/decisions/0043, design/components/editors/avatar-upload.md).
        // The seven Pro-like components filed in Arc's groups as on uiarc.dev (design/decisions/0047), ProgressRing, SearchBox and SplashScreen do not link either.
        string[] unlinked = ["PageViewer", "AvatarUpload", "EmojiPicker", "MegaMenuMorph", "TocProgress", "ShareAccess", "ConfirmPopover", "UndoToast", "WindowRange", "LensRange", "ProgressRing", "SearchBox", "SplashScreen", "LazyValueField"];
        GalleryCatalog.Categories.ShouldAllBe(c => c.IsArc && c.Entries.Where(e => !unlinked.Contains(e.ClassName)).All(e => e.IsArc && e.ArcUrl != null));
        GalleryCatalog.Categories.SelectMany(c => c.Entries).Where(e => unlinked.Contains(e.ClassName)).ShouldAllBe(e => !e.IsArc && e.ArcUrl == null);
        GalleryCatalog.AllEntries.First(e => e.ClassName == "PageViewer").ArcUrl.ShouldBeNull();
        GalleryCatalog.AllEntries.First(e => e.ClassName == "AvatarUpload").ArcUrl.ShouldBeNull();
        // Extras (TKCode components with no Arc original) are listed separately and not counted.
        GalleryCatalog.Extras.ShouldAllBe(c => !c.IsArc && c.Entries.All(e => !e.IsArc && e.ArcUrl == null));
        // Slot text is a free Arc component listed under Special › Type, as on uiarc.dev, so it keeps its link.
        GalleryCatalog.Special.ShouldAllBe(c => !c.IsArc && c.Entries.Where(e => e.ClassName != "SlotText").All(e => !e.IsArc && e.ArcUrl == null));
        GalleryCatalog.AllEntries.First(e => e.ClassName == "SlotText").ArcUrl.ShouldBe("https://uiarc.dev/components/slot-text");
        // Blocks and Special components are listed under their own sections and not counted either.
        GalleryCatalog.AllEntries.Count().ShouldBe(GalleryCatalog.Count + GalleryCatalog.Extras.Sum(c => c.Entries.Length) + GalleryCatalog.Docs.Entries.Length
            + GalleryCatalog.Blocks.AllEntries.Count() + GalleryCatalog.Screens.AllEntries.Count() + GalleryCatalog.Special.Sum(c => c.Entries.Length) + GalleryCatalog.Mobile.AllEntries.Count());
        GalleryCatalog.AllEntries.Select(e => e.ClassName).ShouldBeUnique();
        // The sidebar footer counts the whole Components section, extras included.
        GalleryCatalog.ComponentCount.ShouldBe(GalleryCatalog.Count + 44);
        GalleryCatalog.ComponentEntries.Count().ShouldBe(GalleryCatalog.ComponentCount);
    }

    [AvaloniaFact]
    public void Breadcrumb_Demo_Opens_Folders_After_The_Path_Is_Cut_Back_To_Its_Root()
    {
        var window = TestHelpers.Show(new TKCode.Arc.Gallery.Demos.BreadcrumbClientSidePathDemo());
        try
        {
            var buttons = window.GetVisualDescendants().OfType<Button>().ToList();
            var open = buttons.First(b => Equals(b.Content, "Open next folder"));
            var up = buttons.First(b => Equals(b.Content, "Up one level"));
            var path = window.GetVisualDescendants().OfType<Breadcrumb>().Select(b => b.ItemsSource).OfType<ObservableCollection<string>>().First();
            void Press(Button button) => ControlAutomationPeer.CreatePeerForElement(button).GetProvider<IInvokeProvider>()!.Invoke();

            Press(up);
            path.ShouldBe(["Home"]);
            Press(open);
            path.Count.ShouldBe(2);
            Press(open);
            Press(open);
            Press(open);
            Press(open);
            path.Count.ShouldBe(6);
            path.Skip(1).ShouldAllBe(p => p.Length > 0);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task Every_Implemented_Page_Renders_In_Light_And_Dark()
    {
        var window = new GalleryWindow();
        window.Show();
        try
        {
            foreach (var dark in new[] { false, true })
            {
                await TestHelpers.ApplyAsync(dark ? TestHelpers.Dark : null);
                foreach (var entry in GalleryCatalog.AllEntries.Where(e => GalleryPages.IsImplemented(e.ClassName)))
                {
                    var page = GalleryPages.Create(entry);
                    var host = new Avalonia.Controls.Window { Content = page, Width = 1000, Height = 800 };
                    host.Show();
                    Dispatcher.UIThread.RunJobs();
                    page.Bounds.Width.ShouldBeGreaterThan(0, entry.ClassName);
                    host.Close();
                }
            }
        }
        finally
        {
            window.Close();
            await TestHelpers.ApplyAsync(null);
        }
    }
}
