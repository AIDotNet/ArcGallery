using System.Security.Cryptography;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TKCode.Arc.Gallery.Contributors;
using TKCode.Arc.Gallery.Shell;
using TKCode.Arc.Graphics3D;
using TKCode.Arc.Motion;

namespace TKCode.Arc.Tests.Gallery;

/// <summary>Contributors leaderboard, ES256 pure-C# verification, PNG iTXt proof codec, scoring, and shell views.</summary>
public class GalleryContributorsTests
{
    [Fact]
    public void Pure_CSharp_Es256_Verifier_Validates_Real_Ecdsa_And_Rejects_Tampering()
    {
        using var ecdsa = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        using var other = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var jwk = ContributorCrypto.ExportPublicJwk(ecdsa, "test-key-01");
        var wrongJwk = ContributorCrypto.ExportPublicJwk(other, "test-key-01");

        var stats = new ContributorStats(12, 45, 5, 3, 2100, 420, 310);
        var payload = ContributorCrypto.BuildCanonicalPayload(
            1, "https://docs.tkcode.si", "AIDotNet/TKCode.Arc",
            cardNo: 1, githubUserId: 61819790, login: "239573049",
            tier: ContributorTier.Obsidian, stats: stats,
            firstVersion: "v1.0.0", firstContributionAt: "2026-10",
            authorNote: "Hello Arc!", issuedAt: "2026-12-04T08:00:00Z", keyId: "test-key-01");

        var sig = ContributorCrypto.SignEs256(ecdsa, payload);
        ContributorCrypto.VerifyEs256(jwk, payload, sig).ShouldBeTrue();
        ContributorCrypto.VerifyEs256(jwk, payload.Replace("310", "999", StringComparison.Ordinal), sig).ShouldBeFalse();
        ContributorCrypto.VerifyEs256(wrongJwk, payload, sig).ShouldBeFalse();
        ContributorCrypto.VerifyEs256(jwk, payload, "AAAA").ShouldBeFalse();
    }

    [Fact]
    public void Crockford_Normalize_Preserves_Arc_Prefix_And_Normalizes_Body()
    {
        ContributorCrypto.NormalizeVerifyCode("arc 000o i2l4o6").ShouldBe("ARC-0000-121406");
        ContributorCrypto.NormalizeVerifyCode("ARC-0001-7K9P2Q").ShouldBe("ARC-0001-7K9P2Q");
    }

    [Fact]
    public void Png_Proof_Embed_Extract_And_Tamper_Detection_Work_End_To_End()
    {
        var dataset = ContributorDataStore.Dataset;
        var jwks = ContributorDataStore.Jwks;
        dataset.Contributors.ShouldNotBeEmpty();
        var card = dataset.Contributors[0];

        var rawPng = Png.Encode(4, 4, new byte[4 * 4 * 4]);
        var proof = ContributorCrypto.BuildProofEnvelope(card, jwks.Issuer, jwks.Repository);
        var signedPng = ContributorCrypto.EmbedPngProof(rawPng, proof);

        var ok = ContributorCrypto.VerifyPng(signedPng, jwks, dataset);
        ok.IsAuthentic.ShouldBeTrue(ok.Detail);
        ok.MatchedCard!.GithubUserId.ShouldBe(card.GithubUserId);

        // Tamper envelope score while keeping original signature -> must be rejected.
        var tamperedProof = proof with { Score = proof.Score + 1000 };
        var tamperedPng = ContributorCrypto.EmbedPngProof(rawPng, tamperedProof);
        var fail = ContributorCrypto.VerifyPng(tamperedPng, jwks, dataset);
        fail.IsAuthentic.ShouldBeFalse();
        fail.Status.ShouldBe(CardVerificationStatus.TamperedSignature);

        // Plain PNG without proof chunk -> MissingProof.
        var plain = ContributorCrypto.VerifyPng(rawPng, jwks, dataset);
        plain.Status.ShouldBe(CardVerificationStatus.MissingProof);
    }

    [Fact]
    public void Every_Bundled_Contributor_Card_Passes_Es256_Verification()
    {
        var dataset = ContributorDataStore.Dataset;
        var jwks = ContributorDataStore.Jwks;
        dataset.Repository.ShouldBe("AIDotNet/TKCode.Arc");
        dataset.Contributors.Count.ShouldBeGreaterThan(0);
        jwks.Keys.Count.ShouldBeGreaterThan(0);

        foreach (var card in dataset.Contributors)
        {
            var result = ContributorCrypto.VerifyCard(card, jwks);
            result.IsAuthentic.ShouldBeTrue($"Card #{card.CardNo} @{card.Login} failed: {result.Detail}");
            ContributorDataStore.VerifyByCodeOrQuery(card.VerifyCode).IsAuthentic.ShouldBeTrue();
        }
    }

    [Fact]
    public void Scoring_And_Note_Sanitization_Enforce_Rules()
    {
        ContributorTier.FromScore(100).ShouldBe(ContributorTier.Obsidian);
        ContributorTier.FromScore(25).ShouldBe(ContributorTier.Titanium);
        ContributorTier.FromScore(10).ShouldBe(ContributorTier.Amber);

        // Non-code issue cap stops farming.
        var capped = ContributorScoring.ComputeWeightedScore(0, 0, 0, 50);
        capped.ShouldBe(ContributorScoring.MaxNonCodeBonusPoints);

        // Author note strips control characters and clamps to 60 chars.
        var note = ContributorScoring.SanitizeAuthorNote("  hello\n\tworld  " + new string('x', 80));
        note!.Length.ShouldBe(ContributorScoring.MaxAuthorNoteLength);
        note.ShouldNotContain("\n");
    }

    [Fact]
    public void Contributor_Routes_Parse_And_Format_Correctly()
    {
        GalleryRoute.Contributors.Path.ShouldBe("/contributors");
        GalleryRoute.Parse("/contributors")!.ShouldBe(GalleryRoute.Contributors);
        GalleryRoute.Parse("/Contributors/")!.ShouldBe(GalleryRoute.Contributors);

        GalleryRoute.ContributorsVerify.Path.ShouldBe("/contributors/verify");
        GalleryRoute.Parse("/contributors/verify")!.ShouldBe(GalleryRoute.ContributorsVerify);

        var card = ContributorDataStore.Dataset.Contributors[0];
        var route = GalleryRoute.ContributorCard(card.Login);
        route.Path.ShouldBe($"/c/{card.Login}");
        GalleryRoute.Parse($"/c/{card.Login}")!.ShouldBe(route);
        GalleryRoute.Parse("/c/").ShouldBeNull();
        GalleryRoute.Parse("/contributors/unknown").ShouldBeNull();
    }

    [AvaloniaFact]
    public void Shell_Opens_Contributors_Deck_Default_Wheel_Card_Detail_And_Verify_View()
    {
        var shell = new GalleryShell(GalleryRoute.Contributors);
        var window = TestHelpers.Show(shell);
        ArcMotion.SetLevel(window, ArcMotionLevel.Off);
        window.Width = 1280;
        window.Height = 860;
        try
        {
            Dispatcher.UIThread.RunJobs();
            var view = window.GetVisualDescendants().OfType<GalleryContributorsView>().Single();
            view.DeckStage.LayoutMode.ShouldBe(DeckLayoutMode.Wheel);
            view.IsShowingWall.ShouldBeFalse();
            shell.TopBar.MarkedNavIndex.ShouldBe(4);

            view.ShowWall(true);
            Dispatcher.UIThread.RunJobs();
            view.IsShowingWall.ShouldBeTrue();

            var first = ContributorDataStore.Dataset.Contributors[0];
            shell.Navigate(GalleryRoute.ContributorCard(first.Login));
            Dispatcher.UIThread.RunJobs();
            var detail = window.GetVisualDescendants().OfType<GalleryContributorCardView>().Single();
            detail.Card!.Login.ShouldBe(first.Login);

            shell.Navigate(GalleryRoute.ContributorsVerify);
            Dispatcher.UIThread.RunJobs();
            var verify = window.GetVisualDescendants().OfType<GalleryContributorVerifyView>().Single();
            verify.RunCodeVerification(first.VerifyCode);
            Dispatcher.UIThread.RunJobs();
        }
        finally
        {
            window.Close();
        }
    }

    [Fact]
    public void Web_Render_Scales_Stay_Crisp_And_Pixel_Budgeted()
    {
        var (heroMotion, heroRest) = ContributorsDeckStage.ComputeWebRenderScales(960, 480, singleCardMode: true);
        heroMotion.ShouldBeGreaterThanOrEqualTo(1.25);
        heroRest.ShouldBeGreaterThanOrEqualTo(heroMotion);
        heroRest.ShouldBeLessThanOrEqualTo(2.0);

        var (laptopMotion, laptopRest) = ContributorsDeckStage.ComputeWebRenderScales(1280, 800, singleCardMode: false);
        laptopMotion.ShouldBeGreaterThanOrEqualTo(1.15);
        laptopRest.ShouldBeGreaterThanOrEqualTo(laptopMotion);
        (1280 * 800 * laptopMotion * laptopMotion).ShouldBeLessThanOrEqualTo(1_650_000);
        (1280 * 800 * laptopRest * laptopRest).ShouldBeLessThanOrEqualTo(3_600_000);

        var (fullHdMotion, fullHdRest) = ContributorsDeckStage.ComputeWebRenderScales(1920, 1080, singleCardMode: false);
        fullHdMotion.ShouldBeGreaterThanOrEqualTo(1.0);
        fullHdRest.ShouldBeGreaterThanOrEqualTo(fullHdMotion);
        fullHdRest.ShouldBeLessThan(1.5);

        var (mobileMotion, mobileRest) = ContributorsDeckStage.ComputeWebRenderScales(390, 700, singleCardMode: false);
        mobileMotion.ShouldBe(1.5);
        mobileRest.ShouldBe(2.0);
    }

    [AvaloniaFact]
    public void Deck_Slot_Pool_Preserves_Existing_Slots_And_Web_Clarity_When_Stepping()
    {
        var previousHost = GalleryHost.Kind;
        GalleryHost.Kind = GalleryHostKind.Web;
        try
        {
            var stage = new ContributorsDeckStage(singleCardMode: false);
            var cards = ContributorDataStore.Dataset.Contributors;
            cards.Count.ShouldBeGreaterThan(20);
            stage.SetCards(cards, initialIndex: 3);

            var before = stage.GetSlotCardIndices();
            before.Length.ShouldBe(14);
            stage.Viewport.Samples.ShouldBe(2);
            stage.Viewport.MaxRenderScale.ShouldBeGreaterThanOrEqualTo(1.0);

            // Step past backBias so the sliding window shifts by 1 card: 13/14 slots must stay untouched!
            stage.SelectIndex(4);
            var after = stage.GetSlotCardIndices();
            after.Length.ShouldBe(14);

            var unchanged = 0;
            for (var i = 0; i < before.Length; i++)
            {
                if (before[i] == after[i])
                {
                    unchanged++;
                }
            }

            unchanged.ShouldBe(13);
            after.ShouldContain(14);
            after.ShouldNotContain(0);

            // Motion keeps Samples = 2 and never drops MaxRenderScale below 1.0x CSS clarity.
            stage.Viewport.Samples.ShouldBe(2);
            stage.Viewport.MaxRenderScale.ShouldBeGreaterThanOrEqualTo(1.0);
        }
        finally
        {
            GalleryHost.Kind = previousHost;
        }
    }

    [AvaloniaFact]
    public void Card_Texture_Image_Supports_Direct_FlipY_And_Cache_Hit()
    {
        var card = ContributorDataStore.Dataset.Contributors[0];
        var img = ContributorCardArt.GetCardTextureImage(card, front: true, "en-US", hiRes: true, flipY: true);
        img.Width.ShouldBeGreaterThan(0);
        img.Height.ShouldBeGreaterThan(0);
        img.AsBytes().Length.ShouldBe(img.Width * img.Height * 4);

        ContributorCardArt.TryGetCachedCardTextureImage(card, front: true, "en-US", hiRes: true, flipY: true, out var cached).ShouldBeTrue();
        ReferenceEquals(img, cached).ShouldBeTrue();
    }

    [AvaloniaFact]
    public void Deck_Shares_Tier_Rim_Materials_Culls_Hidden_Backs_And_Strips_Unused_Tangents()
    {
        var previousHost = GalleryHost.Kind;
        GalleryHost.Kind = GalleryHostKind.Web;
        try
        {
            var stage = new ContributorsDeckStage(singleCardMode: false);
            stage.HasTangentAttribute.ShouldBeFalse();

            var cards = ContributorDataStore.Dataset.Contributors;
            stage.SetCards(cards, initialIndex: 0);

            // 14 card slots share at most 3 tier rim materials so Renderer.DrawList auto-instances rims.
            stage.GetDistinctRimMaterialCount().ShouldBeGreaterThan(0);
            stage.GetDistinctRimMaterialCount().ShouldBeLessThanOrEqualTo(3);

            // Default Wheel mode faces forward: all 14 back materials are culled (0 back draw calls).
            stage.GetVisibleBackMaterialCount().ShouldBe(0);

            // Stack (book flip) reveals backs for all slots.
            stage.LayoutMode = DeckLayoutMode.Stack;
            stage.GetVisibleBackMaterialCount().ShouldBe(14);

            // Returning to Wheel hides backs again; flipping reveals only the 1 held card's back.
            stage.LayoutMode = DeckLayoutMode.Wheel;
            stage.GetVisibleBackMaterialCount().ShouldBe(0);

            stage.ToggleFlip();
            stage.GetVisibleBackMaterialCount().ShouldBe(1);

            stage.ReturnToDeck();
            stage.GetVisibleBackMaterialCount().ShouldBe(0);
        }
        finally
        {
            GalleryHost.Kind = previousHost;
        }
    }
}
