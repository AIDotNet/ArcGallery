using System.Diagnostics;
using System.Numerics;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using TKCode.Arc.Gallery.Localization;
using TKCode.Arc.Gallery.Shell;
using TKCode.Arc.Graphics3D;
using TKCode.Arc.Graphics3D.Rhi;
using TKCode.Arc.Motion;

namespace TKCode.Arc.Gallery.Contributors;

/// <summary>3D layout modes for the interactive contributors deck (aligned with <c>octoterm.si</c>).</summary>
public enum DeckLayoutMode
{
    /// <summary>Rolodex card-holder stack viewed from 3/4 oblique perspective (default).</summary>
    Wheel,

    /// <summary>Opposing flat stacks that flip 180° in a parabolic arch ("book / 翻阅").</summary>
    Stack,

    /// <summary>Velvet-table horizontal ribbon spread with focused card lifting toward the camera ("spread / 铺开").</summary>
    Fan,

    /// <summary>Golden-angle Fibonacci spiral galaxy ("sky / 星河").</summary>
    Constellation,
}

/// <summary>
/// Full 3D PBR metallic card deck and single-card hero stage powered by <see cref="Viewport3D"/> and
/// <see cref="TKCode.Arc.Graphics3D"/>. Features exact <c>octoterm.si</c> 4-mode choreography, 3-state interaction
/// (browse → hold → 240Hz aerodynamic deal with chasing camera, shockwave rings, sweeping light, air motes and 360° orbit),
/// idle-zero on-demand rendering, adaptive Retina WASM scaling, and lazy two-tier texture streaming.
/// </summary>
public sealed class ContributorsDeckStage : Grid
{
    private const float CardWidth = 1.0f;
    private const float CardHeight = 0.631f;
    private const float CardThickness = 0.010f;
    private const float FixedDt = 1f / 240f;

    // 240Hz aerodynamic deal physics constants (matching octoterm.si deck-engine.ts)
    private const float DealGain = 5.0f;
    private const float DealFast = 46f;
    private const float DealGrav = 1.5f;
    private const float DealK1 = 0.11f;
    private const float DealK2 = 0.025f;
    private const float DealCurl = 0.02f;
    private const float DealMinUp = 3.2f;
    private const float DealGrip = 0.7f;
    private const float DealGripK = 1.4f;
    private const float DealStop = 0.06f;
    private const float DealW0 = 12f;
    private const float DealW1 = 16f;
    private const float DealKs = 0.7f;
    private const float DealLag = 0.1f;
    private const float DealLagD = 0.5f;
    private const float DealRound = 0.9f;
    private const float DealSide = 0.3f;
    private const float DealLean = 0.1f;
    private const float DealTurn = 0.28f;
    private const float DealSwing = 0.5f;
    private const float DealLow = 0.12f;
    private const float DealTip = 0.07f;
    private const float DealSw = 0.9f;
    private const float DealWait = 0.3f;
    private const float DealOrbit = 4.6f;
    private const float DealHold = 1.2f;

    private static readonly Vector3 Up = Vector3.UnitY;
    private static readonly Vector3 AxisX = Vector3.UnitX;
    private static readonly Vector3 AxisZ = Vector3.UnitZ;

    // Shared static procedural studio softbox environment (built once across all navigations).
    private static readonly Lazy<CubeTexture> s_sharedStudioEnv = new(() => StudioEnvironment.Create(GalleryHost.IsWeb ? 32 : 64));

    private readonly bool _singleCardMode;
    private readonly int _maxDeckSlots;
    private readonly int _moteCount;
    private readonly Viewport3D _viewport;
    private readonly Image _fallbackImage;
    private readonly Border _fallbackHost;
    private readonly Scene _scene;
    private readonly Fog? _fog;
    private readonly PerspectiveCamera _camera;
    private readonly Object3D _deckGroup = new() { Name = "deckGroup" };
    private readonly RoundedCardGeometry _cardGeometry;
    private readonly List<CardSlot> _slots = [];
    private readonly Raycaster _raycaster = new() { FirstHitOnly = true };

    private readonly PointLight _sweepLight;
    private readonly Mesh _ringA;
    private readonly Mesh _ringB;
    private readonly BasicMaterial _ringMatA;
    private readonly BasicMaterial _ringMatB;
    private readonly BufferGeometry _moteGeo;
    private readonly VertexAttribute _motePosAttr;
    private readonly float[] _motePos;
    private readonly PointsMaterial _moteMat;
    private readonly TKCode.Arc.Graphics3D.Points _motes;

    private IReadOnlyList<ContributorCard> _cards = [];
    private string _languageTag = "en-US";
    private DeckLayoutMode _mode = DeckLayoutMode.Wheel;
    private int _activeIndex;
    private int _heldIndex = -1;
    private bool _heldFlipped;
    private float _focal;
    private float _focalTarget;
    private float _clock;
    private float _handTiltX;
    private float _handTiltY;
    private float _handSpinOffset;
    private float _singleFlipAngle;

    // Smooth camera state
    private Vector3 _camPos = new(1.22f, 0.72f, 2.48f);
    private Vector3 _camAt = new(0.05f, 0.18f, 0f);
    private float _camFov = 34f;

    // Post-deal smooth return camera state
    private bool _backReturnActive;
    private float _backReturnT0;
    private Vector3 _backReturnPos;
    private Vector3 _backReturnAt;
    private float _backReturnFov = 36f;

    // 240Hz pre-integrated deal trajectory state
    private readonly DealState _deal = new();

    // Pointer / drag / flick tracking
    private bool _isDragging;
    private bool _dragMoved;
    private Point _dragStart;
    private Point _dragLast;
    private long _lastMoveTicks;
    private float _velX;
    private float _velY;

    // Adaptive WASM pixel budgets: keep motion crisp (>= 1.0x CSS pixels, constant 2x MSAA)
    // while keeping glReadPixels + Avalonia Skia upload transfer under ~6 MB/frame during interaction.
    private const double WebMotionPixelBudget = 1_450_000.0;
    private const double WebRestPixelBudget = 3_200_000.0;
    private const int WebSettleDelayMs = 220;
    private const int IdlePrewarmDelayMs = 110;

    // Adaptive WASM Retina settle & frame-time guard tracking
    private double _webMotionScale = 1.25;
    private double _webRestScale = 1.75;
    private double _webPerfScaleBias;
    private double _avgWebFrameMs = 16.7;
    private int _slowWebFrameStreak;
    private bool _webInteractiveScale;
    private bool _backgroundDeckSettled;
    private DispatcherTimer? _webSettleTimer;
    private DispatcherTimer? _idlePrewarmTimer;
    private int _lastFocusedRounded = -1;
    private RenderTargetBitmap? _fallbackBitmap;

    // Per-stage bounded GPU Texture LRU cache, 1x1 metallic tier placeholders, and 3 shared tier RimMaterials
    // (sharing RimMaterials allows Renderer.DrawList to auto-instance all same-tier rims into 1-3 draw calls!)
    private readonly Dictionary<TextureCacheKey, LinkedListNode<TextureCacheEntry>> _gpuTextureCache = [];
    private readonly LinkedList<TextureCacheEntry> _gpuTextureLru = new();
    private readonly Dictionary<string, Texture> _tierPlaceholders = new(StringComparer.Ordinal);
    private readonly Dictionary<string, StandardMaterial> _sharedRimMaterials = new(StringComparer.Ordinal);
    private readonly int _gpuTextureCacheCapacity;

    public ContributorsDeckStage(bool singleCardMode = false)
    {
        _singleCardMode = singleCardMode;
        _maxDeckSlots = GalleryHost.IsWeb ? 14 : 24;
        _gpuTextureCacheCapacity = GalleryHost.IsWeb ? 36 : 72;
        _moteCount = GalleryHost.IsWeb ? 360 : 900;
        ClipToBounds = true;
        Focusable = true;
        Background = singleCardMode ? Brushes.Transparent : new SolidColorBrush(Color.Parse("#09090b"));

        _cardGeometry = new RoundedCardGeometry(
            width: CardWidth,
            height: CardHeight,
            thickness: CardThickness,
            cornerRadius: 0.038f,
            cornerSegments: GalleryHost.IsWeb ? 6 : 10,
            bevelSize: 0.0024f,
            bevelSegments: GalleryHost.IsWeb ? 1 : 2);
        // Card StandardMaterials have no NormalMap; dropping Tangent saves 16B/vertex GPU buffer + VAO + vertex shader work.
        _cardGeometry.RemoveAttribute(BufferGeometry.Tangent);

        _scene = new Scene
        {
            Background = singleCardMode ? null : ColorF.FromHex(0x09090b),
            Environment = s_sharedStudioEnv.Value,
            EnvironmentIntensity = 1.0f,
        };
        if (!singleCardMode)
        {
            _fog = new Fog(ColorF.FromHex(0x09090b), 2.4f, 5.5f);
            _scene.Fog = _fog;
        }

        // Exact octoterm.si 3-point studio lighting + sweeping specular deal key light
        var hemi = new HemisphereLight(ColorF.FromHex(0xfff5e8), ColorF.FromHex(0x1b1b24), 1.15f);
        var keyLight = new DirectionalLight(ColorF.FromHex(0xfff2e4), 2.6f) { Position = new Vector3(2.4f, 3.8f, 3.2f) };
        var fillLight = new DirectionalLight(ColorF.FromHex(0xcfd8ff), 0.85f) { Position = new Vector3(-2.8f, 1.4f, 2.4f) };
        var rimLight = new DirectionalLight(ColorF.FromHex(0xff9b4a), 1.25f) { Position = new Vector3(-2.6f, 1.8f, -2.4f) };
        _sweepLight = new PointLight(ColorF.FromHex(0xffd2a6), 0f, distance: 6f, decay: 1.5f);

        _scene.Add(_deckGroup, hemi, keyLight, fillLight, rimLight, _sweepLight);

        // Dual additive shockwave rings emitted behind the locked card on deal stop
        var ringGeo = new TorusGeometry(radius: 0.98f, tube: 0.018f, radialSegments: 8, tubularSegments: 64);
        _ringMatA = new BasicMaterial
        {
            Color = ColorF.FromHex(0xff8c3a),
            Transparent = true,
            Opacity = 0f,
            Blending = BlendMode.Additive,
            DepthWrite = false,
            ToneMapped = false,
            Fog = false,
        };
        _ringMatB = new BasicMaterial
        {
            Color = ColorF.White,
            Transparent = true,
            Opacity = 0f,
            Blending = BlendMode.Additive,
            DepthWrite = false,
            ToneMapped = false,
            Fog = false,
        };
        _ringA = new Mesh(ringGeo, _ringMatA) { Visible = false };
        _ringB = new Mesh(ringGeo, _ringMatB) { Visible = false };
        _scene.Add(_ringA, _ringB);

        // Floating air motes — strictly hidden when browsing; revealed ONLY during aerodynamic deal & 360° orbit
        _motePos = new float[_moteCount * 3];
        _motePosAttr = VertexAttribute.Float(_motePos, 3);
        _motePosAttr.Dynamic = true;
        _moteGeo = new BufferGeometry { Name = "dealMotes" };
        _moteGeo.SetAttribute(BufferGeometry.Position, _motePosAttr);
        _moteMat = new PointsMaterial
        {
            Color = ColorF.FromHex(0xffdfc2),
            Size = 0.042f,
            SizeAttenuation = true,
            Round = true,
            Transparent = true,
            Opacity = 0f,
            Blending = BlendMode.Additive,
            DepthWrite = false,
            ToneMapped = false,
            Fog = false,
        };
        _motes = new TKCode.Arc.Graphics3D.Points(_moteGeo, _moteMat) { Visible = false, FrustumCulled = false };
        _scene.Add(_motes);

        _camera = new PerspectiveCamera(singleCardMode ? 32f : 34f, 16f / 9f, 0.05f, 80f)
        {
            Position = singleCardMode ? new Vector3(0f, 0f, 1.56f) : new Vector3(1.22f, 0.72f, 2.48f),
        };
        _camera.LookAt(singleCardMode ? Vector3.Zero : new Vector3(0.05f, 0.18f, 0f));

        (_webMotionScale, _webRestScale) = ComputeWebRenderScales(1280.0, singleCardMode ? 480.0 : 800.0, singleCardMode);

        _viewport = new Viewport3D
        {
            Scene = _scene,
            Camera = _camera,
            StageBrush = singleCardMode ? Brushes.Transparent : new SolidColorBrush(Color.Parse("#09090b")),
            ToneMapping = ToneMapping.AcesFilmic,
            Exposure = 1.15,
            Shadows = false,
            Samples = GalleryHost.IsWeb ? 2 : 4,
            MaxRenderScale = GalleryHost.IsWeb ? _webRestScale : 2.0,
            RenderMode = Viewport3DRenderMode.OnDemand,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch,
        };
        // On Web, MediumQuality uses hardware 4-tap bilinear instead of Skia's 16-tap Mitchell bicubic filter,
        // cutting full-screen compositor cost 4x while staying sharp at >= 1.0x render scaling.
        RenderOptions.SetBitmapInterpolationMode(
            _viewport,
            GalleryHost.IsWeb ? BitmapInterpolationMode.MediumQuality : BitmapInterpolationMode.HighQuality);

        _fallbackImage = new Image
        {
            Stretch = Stretch.Uniform,
            MaxWidth = 560,
            MaxHeight = 360,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Cursor = new Cursor(StandardCursorType.Hand),
        };
        _fallbackImage.PointerPressed += (_, _) =>
        {
            ToggleFlip();
            RefreshFallbackBitmap();
        };
        _fallbackHost = new Border
        {
            IsVisible = false,
            Padding = new Thickness(24),
            Child = _fallbackImage,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch,
        };

        _viewport.FrameRendering += OnFrameRendering;
        _viewport.RendererReady += (_, _) =>
        {
            _fallbackHost.IsVisible = false;
            _viewport.RequestRender();
        };
        _viewport.PropertyChanged += (_, e) =>
        {
            if (e.Property == Viewport3D.RendererErrorProperty && _viewport.RendererError is not null)
            {
                ShowFallbackCard();
            }
            else if (e.Property == Viewport3D.PresentationProperty && GalleryHost.IsWeb)
            {
                UpdateWebScaleBudgets();
            }
        };

        Children.Add(_viewport);
        Children.Add(_fallbackHost);

        GalleryText.Track(this, () =>
        {
            var lang = GalleryText.CurrentLanguage;
            if (!string.Equals(lang, _languageTag, StringComparison.Ordinal))
            {
                _languageTag = lang;
                InvalidateAllSlotTextures();
                RefreshFallbackBitmap();
                WakeRender();
            }
        });

        AttachedToVisualTree += OnAttached;
        DetachedFromVisualTree += OnDetached;
        SizeChanged += OnStageSizeChanged;
    }

    public DeckLayoutMode LayoutMode
    {
        get => _mode;
        set
        {
            if (_mode == value)
            {
                return;
            }

            if (_deal.Active)
            {
                EndDeal();
            }

            _mode = value;
            if (_heldIndex >= 0 && !_singleCardMode)
            {
                _heldIndex = -1;
                _heldFlipped = false;
                HoldStateChanged?.Invoke(false);
                FlipStateChanged?.Invoke(false);
            }

            LayoutModeChanged?.Invoke(value);
            SyncSlotAssignments();
            WakeRender(interactive: true);
        }
    }

    public bool IsHeld => _singleCardMode || _heldIndex >= 0;

    public bool IsDealt => _deal.Active;

    public bool IsFlipped => _heldFlipped;

    public int ActiveIndex => _activeIndex;

    public ContributorCard? ActiveCard => _cards.Count > 0 ? _cards[Math.Clamp(_activeIndex, 0, _cards.Count - 1)] : null;

    public Viewport3D Viewport => _viewport;

    public event Action<ContributorCard>? ActiveCardChanged;
    public event Action<bool>? HoldStateChanged;
    public event Action<bool>? DealStateChanged;
    public event Action<bool>? FlipStateChanged;
    public event Action<DeckLayoutMode>? LayoutModeChanged;

    /// <summary>Loads cards into the 3D stage and immediately places them into their initial layout pose.</summary>
    public void SetCards(IReadOnlyList<ContributorCard> cards, int initialIndex = 0)
    {
        _cards = cards;
        _activeIndex = cards.Count == 0 ? 0 : Math.Clamp(initialIndex, 0, cards.Count - 1);
        _focal = _activeIndex;
        _focalTarget = _activeIndex;
        _heldIndex = _singleCardMode && cards.Count > 0 ? _activeIndex : -1;
        _heldFlipped = false;
        _singleFlipAngle = 0f;
        _handTiltX = 0f;
        _handTiltY = 0f;
        _handSpinOffset = 0f;
        _deal.Active = false;
        _backReturnActive = false;
        _lastFocusedRounded = -1;

        RebuildSlots();
        SnapInitialCameraAndSlots();
        RefreshFallbackBitmap();
        if (ActiveCard is { } current)
        {
            ActiveCardChanged?.Invoke(current);
        }

        WakeRender();
    }

    /// <summary>Focuses a specific contributor card by index.</summary>
    public void SelectIndex(int index)
    {
        if (_cards.Count == 0)
        {
            return;
        }

        if (_deal.Active)
        {
            EndDeal();
        }

        var clamped = Math.Clamp(index, 0, _cards.Count - 1);
        _focalTarget = clamped;
        _activeIndex = clamped;
        if (_heldIndex >= 0 && !_singleCardMode)
        {
            _heldIndex = -1;
            _heldFlipped = false;
            HoldStateChanged?.Invoke(false);
            FlipStateChanged?.Invoke(false);
        }

        SyncSlotAssignments();
        RefreshFallbackBitmap();
        ActiveCardChanged?.Invoke(_cards[clamped]);
        WakeRender(interactive: true);
    }

    /// <summary>Steps forward or backward through the deck.</summary>
    public void Step(int delta)
    {
        if (_cards.Count == 0)
        {
            return;
        }

        SelectIndex((_activeIndex + delta + _cards.Count) % _cards.Count);
    }

    /// <summary>Brings the currently focused card smoothly into the held inspection pose in front of the camera.</summary>
    public void HoldFocused()
    {
        if (_cards.Count == 0 || _singleCardMode)
        {
            return;
        }

        if (_deal.Active)
        {
            EndDeal();
        }

        var idx = Math.Clamp((int)MathF.Round(_focalTarget), 0, _cards.Count - 1);
        _activeIndex = idx;
        _focalTarget = idx;
        _heldIndex = idx;
        _heldFlipped = false;
        SyncSlotAssignments();
        HoldStateChanged?.Invoke(true);
        FlipStateChanged?.Invoke(false);
        ActiveCardChanged?.Invoke(_cards[idx]);
        WakeRender(interactive: true);
    }

    /// <summary>Triggers the full 240Hz aerodynamic deal-out flight, chasing camera, shockwave rings, sweeping light, and 360° orbit.</summary>
    public void DealOut() => StartDeal(vx: 0.34f, vy: -1.40f);

    /// <summary>Ends an active deal or returns a held card smoothly back into the deck.</summary>
    public void ReturnToDeck()
    {
        if (_deal.Active)
        {
            EndDeal();
        }

        if (!_singleCardMode && _heldIndex >= 0)
        {
            _heldIndex = -1;
            _heldFlipped = false;
            _handTiltX = 0f;
            _handTiltY = 0f;
            _handSpinOffset = 0f;
            _backgroundDeckSettled = false;
            SyncBackMaterialVisibility();
            HoldStateChanged?.Invoke(false);
            FlipStateChanged?.Invoke(false);
        }

        RefreshFallbackBitmap();
        WakeRender(interactive: true);
    }

    /// <summary>Flips the held/hero card 180° to reveal its official highlights, Author's Note, and QR code.</summary>
    public void ToggleFlip()
    {
        if (_cards.Count == 0)
        {
            return;
        }

        if (_deal.Active)
        {
            EndDeal();
        }

        if (!_singleCardMode && _heldIndex < 0)
        {
            HoldFocused();
        }

        _heldFlipped = !_heldFlipped;
        SyncBackMaterialVisibility();
        FlipStateChanged?.Invoke(_heldFlipped);
        RefreshFallbackBitmap();
        WakeRender(interactive: true);
    }

    private async void OnAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        _languageTag = GalleryText.CurrentLanguage;
        UpdateWebScaleBudgets();
        if (GalleryHost.IsWeb)
        {
            await GalleryModules.EnsureGraphics3DBackendAsync();
        }

        if (_viewport.RendererError is not null)
        {
            ShowFallbackCard();
        }
        else
        {
            WakeRender();
        }
    }

    private void OnDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        StopWebSettleTimer();
        StopIdlePrewarmTimer();
        _fallbackBitmap?.Dispose();
        _fallbackBitmap = null;
        if (_fallbackImage.Source is not null)
        {
            _fallbackImage.Source = null;
        }
    }

    private void OnStageSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        _backgroundDeckSettled = false;
        if (GalleryHost.IsWeb)
        {
            _webPerfScaleBias = 0.0;
            _slowWebFrameStreak = 0;
            UpdateWebScaleBudgets();
        }
    }

    /// <summary>Computes pixel-area-budgeted WASM render scales that never dip below 1.0x CSS clarity while keeping
    /// WebGL2 <c>glReadPixels</c> frame cost bounded across mobile, laptop Retina, and 4K displays.</summary>
    internal static (double MotionScale, double RestScale) ComputeWebRenderScales(double width, double height, bool singleCardMode)
    {
        var w = width > 1.0 ? width : 1280.0;
        var h = height > 1.0 ? height : (singleCardMode ? 480.0 : 800.0);
        var cssArea = Math.Max(1.0, w * h);
        var minMotion = singleCardMode ? 1.25 : 1.0;
        var maxMotion = singleCardMode ? 1.75 : 1.5;
        var motion = Math.Clamp(Math.Sqrt(WebMotionPixelBudget / cssArea), minMotion, maxMotion);
        var rest = Math.Clamp(Math.Sqrt(WebRestPixelBudget / cssArea), motion, 2.0);
        motion = Math.Round(motion * 20.0) / 20.0;
        rest = Math.Round(rest * 20.0) / 20.0;
        return (motion, Math.Max(motion, rest));
    }

    private bool IsWebDirectGpu =>
        GalleryHost.IsWeb
        && (_viewport.Presentation == Viewport3DPresentation.SharedContext
            || _viewport.Presentation == Viewport3DPresentation.SharedSurface);

    private double EffectiveWebMotionScale()
    {
        var minScale = _singleCardMode ? 1.25 : 1.0;
        return Math.Max(minScale, Math.Round((_webMotionScale - _webPerfScaleBias) * 20.0) / 20.0);
    }

    private void UpdateWebScaleBudgets()
    {
        if (!GalleryHost.IsWeb)
        {
            return;
        }

        if (IsWebDirectGpu)
        {
            // Zero-readback direct WebGL 2 presentation: keep full native Retina 2.0x at all times, even while moving!
            StopWebSettleTimer();
            _webInteractiveScale = false;
            _webMotionScale = 2.0;
            _webRestScale = 2.0;
            if (Math.Abs(_viewport.MaxRenderScale - 2.0) > 0.01)
            {
                _viewport.MaxRenderScale = 2.0;
            }

            return;
        }

        (_webMotionScale, _webRestScale) = ComputeWebRenderScales(Bounds.Width, Bounds.Height, _singleCardMode);
        var motion = EffectiveWebMotionScale();
        var target = _webInteractiveScale && ShouldUseSeparateWebMotionScale() ? motion : _webRestScale;
        if (Math.Abs(_viewport.MaxRenderScale - target) > 0.01)
        {
            _viewport.MaxRenderScale = target;
        }
    }

    private bool ShouldUseSeparateWebMotionScale()
    {
        if (IsWebDirectGpu)
        {
            return false;
        }

        var deviceScale = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1.0;
        var effMotion = Math.Min(deviceScale, EffectiveWebMotionScale());
        var effRest = Math.Min(deviceScale, _webRestScale);
        return (effRest - effMotion) >= 0.20;
    }

    private void WakeRender(bool interactive = false)
    {
        StopIdlePrewarmTimer();
        if (GalleryHost.IsWeb)
        {
            if (interactive)
            {
                SetWebScale(interactive: true);
            }
            else if (!_webInteractiveScale && Math.Abs(_viewport.MaxRenderScale - _webRestScale) > 0.01)
            {
                _viewport.MaxRenderScale = _webRestScale;
            }
        }

        _viewport.RequestRender();
    }

    private void SetWebScale(bool interactive)
    {
        if (!GalleryHost.IsWeb)
        {
            return;
        }

        if (interactive)
        {
            StopWebSettleTimer();
            if (!ShouldUseSeparateWebMotionScale())
            {
                // On 1x / 1.25x screens or compact hero stages, keep scale fixed so FBO/WriteableBitmap never reallocate.
                if (_webInteractiveScale || Math.Abs(_viewport.MaxRenderScale - _webRestScale) > 0.01)
                {
                    _webInteractiveScale = false;
                    _viewport.MaxRenderScale = _webRestScale;
                }

                return;
            }

            var motion = EffectiveWebMotionScale();
            if (!_webInteractiveScale || Math.Abs(_viewport.MaxRenderScale - motion) > 0.01)
            {
                _webInteractiveScale = true;
                _viewport.MaxRenderScale = motion;
            }
        }
        else if (_webInteractiveScale)
        {
            StopWebSettleTimer();
            _webInteractiveScale = false;
            _viewport.MaxRenderScale = _webRestScale;
        }
    }

    private void ObserveWebMotionFrameTime(TimeSpan elapsed)
    {
        if (!GalleryHost.IsWeb || IsWebDirectGpu || elapsed <= TimeSpan.Zero || elapsed.TotalMilliseconds > 250.0)
        {
            return;
        }

        var ms = elapsed.TotalMilliseconds;
        _avgWebFrameMs = (_avgWebFrameMs * 0.8) + (ms * 0.2);

        // If a constrained GPU consistently runs < 42 FPS during motion, gently nudge motion scale down toward 1.0x
        // (never below 1.0x CSS clarity, so text stays sharp while locking in smooth responsiveness).
        var minScale = _singleCardMode ? 1.25 : 1.0;
        if (_avgWebFrameMs > 24.0 && EffectiveWebMotionScale() > minScale)
        {
            _slowWebFrameStreak++;
            if (_slowWebFrameStreak >= 5)
            {
                _slowWebFrameStreak = 0;
                _webPerfScaleBias = Math.Min(_webMotionScale - minScale, _webPerfScaleBias + 0.15);
                var nextMotion = EffectiveWebMotionScale();
                if (_webInteractiveScale && Math.Abs(_viewport.MaxRenderScale - nextMotion) > 0.01)
                {
                    _viewport.MaxRenderScale = nextMotion;
                }
            }
        }
        else if (_avgWebFrameMs < 20.0)
        {
            _slowWebFrameStreak = 0;
        }
    }

    private void ScheduleIdlePrewarm()
    {
        if (_singleCardMode || _cards.Count <= 1 || _isDragging || _deal.Active)
        {
            return;
        }

        if (_idlePrewarmTimer is null)
        {
            _idlePrewarmTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(IdlePrewarmDelayMs) };
            _idlePrewarmTimer.Tick += OnIdlePrewarmTick;
        }

        if (!_idlePrewarmTimer.IsEnabled)
        {
            _idlePrewarmTimer.Start();
        }
    }

    private void StopIdlePrewarmTimer()
    {
        _idlePrewarmTimer?.Stop();
    }

    private void OnIdlePrewarmTick(object? sender, EventArgs e)
    {
        if (!IsEffectivelyVisible || _isDragging || _deal.Active || _singleCardMode || _cards.Count <= 1)
        {
            StopIdlePrewarmTimer();
            return;
        }

        // Rasterize 1 upcoming neighbor's hi-res TextureImage into CPU cache without triggering a WebGL render/readback!
        var maxDist = GalleryHost.IsWeb ? 3 : 5;
        var wantBack = _mode == DeckLayoutMode.Stack;
        for (var d = 1; d <= maxDist; d++)
        {
            if (TryPrewarmCard(_activeIndex + d, front: true)
                || TryPrewarmCard(_activeIndex - d, front: true)
                || (wantBack && (TryPrewarmCard(_activeIndex + d, front: false) || TryPrewarmCard(_activeIndex - d, front: false))))
            {
                return;
            }
        }

        // All nearby neighbor textures are pre-warmed -> return to 0% idle CPU.
        StopIdlePrewarmTimer();
    }

    private bool TryPrewarmCard(int cardIndex, bool front)
    {
        if ((uint)cardIndex >= (uint)_cards.Count)
        {
            return false;
        }

        var card = _cards[cardIndex];
        if (ContributorCardArt.TryGetCachedCardTextureImage(card, front, _languageTag, hiRes: true, flipY: true, out _))
        {
            return false;
        }

        _ = ContributorCardArt.GetCardTextureImage(card, front, _languageTag, hiRes: true, flipY: true);
        return true;
    }

    private void ScheduleWebSettle()
    {
        if (!GalleryHost.IsWeb || !_webInteractiveScale)
        {
            return;
        }

        if (_webSettleTimer is null)
        {
            _webSettleTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(WebSettleDelayMs) };
            _webSettleTimer.Tick += OnWebSettleTick;
        }

        _webSettleTimer.Stop();
        _webSettleTimer.Start();
    }

    private void StopWebSettleTimer()
    {
        _webSettleTimer?.Stop();
    }

    private void OnWebSettleTick(object? sender, EventArgs e)
    {
        StopWebSettleTimer();
        if (_isDragging || _deal.Active)
        {
            return;
        }

        if (_webInteractiveScale)
        {
            SetWebScale(interactive: false);
            _viewport.RequestRender();
        }
    }

    // ---- Pointer & Keyboard Interaction (Zero PointerMoved Raycasting!) ----

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        Focus(NavigationMethod.Pointer);

        if (_deal.Active)
        {
            EndDeal();
            e.Handled = true;
            return;
        }

        var pt = e.GetPosition(this);
        _isDragging = true;
        _dragMoved = false;
        _dragStart = pt;
        _dragLast = pt;
        _lastMoveTicks = Stopwatch.GetTimestamp();
        _velX = 0f;
        _velY = 0f;
        e.Pointer.Capture(this);
        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        var pt = e.GetPosition(this);
        var now = Stopwatch.GetTimestamp();
        var dtMs = MathF.Max(1f, (float)Stopwatch.GetElapsedTime(_lastMoveTicks, now).TotalMilliseconds);

        if (!_isDragging)
        {
            // Gentle tilt ONLY when holding a card or in single-card hero mode (NO raycasting on hover!)
            if ((_heldIndex >= 0 || _singleCardMode) && !_deal.Active && Bounds.Width > 1 && Bounds.Height > 1)
            {
                var px = (float)(((pt.X / Bounds.Width) * 2.0) - 1.0);
                var py = (float)(((pt.Y / Bounds.Height) * 2.0) - 1.0);
                var nextY = px * (_singleCardMode ? 0.24f : 0.20f);
                var nextX = py * (_singleCardMode ? 0.16f : 0.14f);
                if (MathF.Abs(nextY - _handTiltY) > 0.004f || MathF.Abs(nextX - _handTiltX) > 0.004f)
                {
                    _handTiltY = nextY;
                    _handTiltX = nextX;
                    // Gentle hover tilt keeps crisp resting scale (no FBO/bitmap thrash on mouse hover)
                    WakeRender(interactive: false);
                }
            }

            return;
        }

        var dx = (float)(pt.X - _dragLast.X);
        var dy = (float)(pt.Y - _dragLast.Y);
        var totalDx = pt.X - _dragStart.X;
        var totalDy = pt.Y - _dragStart.Y;
        if ((totalDx * totalDx) + (totalDy * totalDy) > 36.0)
        {
            _dragMoved = true;
        }

        _velX = Lerp(_velX, dx / dtMs, 0.45f);
        _velY = Lerp(_velY, dy / dtMs, 0.45f);
        _dragLast = pt;
        _lastMoveTicks = now;

        if (_heldIndex >= 0 || _singleCardMode)
        {
            _handSpinOffset = Math.Clamp(_handSpinOffset + (dx * 0.007f), -0.85f, 0.85f);
            _handTiltX = Math.Clamp(_handTiltX + (dy * 0.0045f), -0.45f, 0.45f);
        }
        else if (_cards.Count > 1)
        {
            var narrow = Bounds.Width > 1 && Bounds.Width < 680;
            var stride = _mode == DeckLayoutMode.Constellation ? 0.008f : 0.0055f;
            var move = narrow && _mode == DeckLayoutMode.Stack ? -dy : -dx;
            _focalTarget = Math.Clamp(_focalTarget + (move * stride), 0f, _cards.Count - 1);
            SyncActiveFromFocal();
        }

        WakeRender(interactive: true);
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        if (!_isDragging && (_heldIndex >= 0 || _singleCardMode) && (MathF.Abs(_handTiltX) > 0.001f || MathF.Abs(_handTiltY) > 0.001f))
        {
            _handTiltX = 0f;
            _handTiltY = 0f;
            WakeRender(interactive: false);
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (!_isDragging)
        {
            return;
        }

        _isDragging = false;
        e.Pointer.Capture(null);
        var pt = e.GetPosition(this);
        var totalDy = (float)(pt.Y - _dragStart.Y);

        // Flick upward while holding a card -> launch 240Hz aerodynamic deal!
        if ((_heldIndex >= 0 || _singleCardMode) && _dragMoved && _velY < -0.42f && totalDy < -32f)
        {
            _handSpinOffset = 0f;
            _handTiltX = 0f;
            _handTiltY = 0f;
            StartDeal(_velX, _velY);
            return;
        }

        if (!_dragMoved)
        {
            HandleTap((float)pt.X, (float)pt.Y);
        }
        else
        {
            WakeRender(interactive: true);
        }
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (_deal.Active || _cards.Count <= 1)
        {
            return;
        }

        if (_singleCardMode)
        {
            return;
        }

        if (_heldIndex >= 0)
        {
            if (Math.Abs(e.Delta.Y) > 0.25)
            {
                ReturnToDeck();
                e.Handled = true;
            }

            return;
        }

        var raw = Math.Abs(e.Delta.X) > Math.Abs(e.Delta.Y) ? -e.Delta.X : -e.Delta.Y;
        if (Math.Abs(raw) > 0.01)
        {
            _focalTarget = Math.Clamp(_focalTarget + ((float)raw * 0.36f), 0f, _cards.Count - 1);
            SyncActiveFromFocal();
            e.Handled = true;
            WakeRender(interactive: true);
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled)
        {
            return;
        }

        switch (e.Key)
        {
            case Key.Up when !_deal.Active:
                DealOut();
                e.Handled = true;
                break;
            case Key.Space when _deal.Active:
                EndDeal();
                e.Handled = true;
                break;
            case Key.Escape:
                if (_deal.Active)
                {
                    EndDeal();
                }
                else if (_heldIndex >= 0 && !_singleCardMode)
                {
                    ReturnToDeck();
                }

                e.Handled = true;
                break;
            case Key.Right or Key.Down when !_singleCardMode && !_deal.Active:
                Step(1);
                e.Handled = true;
                break;
            case Key.Left when !_singleCardMode && !_deal.Active:
                Step(-1);
                e.Handled = true;
                break;
            case Key.F when (_heldIndex >= 0 || _singleCardMode) && !_deal.Active:
                ToggleFlip();
                e.Handled = true;
                break;
        }
    }

    private void HandleTap(float x, float y)
    {
        if (_singleCardMode)
        {
            ToggleFlip();
            return;
        }

        var hitSlot = PickCardSlot(x, y);
        var hitCardIndex = hitSlot >= 0 ? _slots[hitSlot].CardIndex : -1;

        if (_heldIndex >= 0)
        {
            if (hitCardIndex == _heldIndex)
            {
                ToggleFlip();
            }
            else
            {
                ReturnToDeck();
            }

            return;
        }

        if (hitCardIndex >= 0)
        {
            _focalTarget = hitCardIndex;
            _activeIndex = hitCardIndex;
            _heldIndex = hitCardIndex;
            _heldFlipped = false;
            SyncSlotAssignments();
            HoldStateChanged?.Invoke(true);
            FlipStateChanged?.Invoke(false);
            ActiveCardChanged?.Invoke(_cards[hitCardIndex]);
            WakeRender(interactive: true);
        }
    }

    private int PickCardSlot(float x, float y)
    {
        if (Bounds.Width <= 1 || Bounds.Height <= 1 || _slots.Count == 0)
        {
            return -1;
        }

        _raycaster.SetFromCamera(x, y, (float)Bounds.Width, (float)Bounds.Height, _camera);
        if (!_raycaster.IntersectFirst(_deckGroup, out var hit))
        {
            return -1;
        }

        return hit.Object.Tag is int slotIndex ? slotIndex : -1;
    }

    private void SyncActiveFromFocal()
    {
        if (_cards.Count == 0)
        {
            return;
        }

        var rounded = Math.Clamp((int)MathF.Round(_focalTarget), 0, _cards.Count - 1);
        if (rounded != _activeIndex)
        {
            _activeIndex = rounded;
            SyncSlotAssignments();
            ActiveCardChanged?.Invoke(_cards[rounded]);
        }
    }

    // ---- Main On-Demand Frame Loop (Idle = 0 FPS, 0% CPU!) ----

    private void OnFrameRendering(object? sender, Viewport3DFrameEventArgs e)
    {
        if (_cards.Count == 0)
        {
            return;
        }

        var dt = (float)Math.Clamp(e.Elapsed.TotalSeconds, 0.0, 0.05);
        if (dt <= 0f)
        {
            dt = 1f / 60f;
        }

        _clock += dt;
        var reducedMotion = ArcMotion.GetLevel(this) != ArcMotionLevel.Full;
        var narrow = Bounds.Width > 1 && Bounds.Width < 680;
        var animating = false;
        var isFastMoving = _isDragging || _deal.Active || MathF.Abs(_focalTarget - _focal) > 0.35f;

        // 1. Progressive texture upload: strict 1-slot cap during fast WASM motion, time-budgeted, GPU-cached
        var maxUploads = GalleryHost.IsWeb ? (isFastMoving ? 1 : 2) : 3;
        var uploadedMore = UploadPendingTextures(maxPerFrame: maxUploads, deferUpgrades: GalleryHost.IsWeb && isFastMoving);
        if (uploadedMore)
        {
            animating = true;
        }

        // 2. Smooth focal index spring
        _focal = Lerp(_focal, _focalTarget, 1f - MathF.Exp(-(reducedMotion ? 26f : 10f) * dt));
        if (MathF.Abs(_focal - _focalTarget) > 0.0015f)
        {
            animating = true;
        }
        else
        {
            _focal = _focalTarget;
        }

        var roundedF = Math.Clamp((int)MathF.Round(_focal), 0, _cards.Count - 1);
        if (roundedF != _lastFocusedRounded)
        {
            _lastFocusedRounded = roundedF;
            // Only re-center the sliding window along the flight without clobbering _activeIndex or thrashing HUD layout
            SyncSlotAssignments();
        }

        // 3. Gentle hand spin decay & single-card flip spring
        if (!_isDragging && MathF.Abs(_handSpinOffset) > 0.001f)
        {
            _handSpinOffset *= MathF.Exp(-8f * dt);
            animating = true;
        }
        else if (!_isDragging)
        {
            _handSpinOffset = 0f;
        }

        var targetFlip = _heldFlipped ? MathF.PI : 0f;
        var flipDiff = targetFlip - _singleFlipAngle;
        if (MathF.Abs(flipDiff) > 0.002f)
        {
            _singleFlipAngle += flipDiff * (1f - MathF.Exp(-(reducedMotion ? 28f : 11f) * dt));
            animating = true;
        }
        else
        {
            _singleFlipAngle = targetFlip;
        }

        // 4. Camera choreography (Deal Chase/Orbit vs BackReturn vs Mode Layout)
        if (_deal.Active)
        {
            var dtDeal = _clock - _deal.T0;
            if (dtDeal >= _deal.End)
            {
                EndDeal();
                animating = true;
            }
            else
            {
                UpdateDealCamera(dtDeal);
                animating = true;
            }
        }
        else if (_backReturnActive)
        {
            var u = Math.Clamp((_clock - _backReturnT0) / 0.65f, 0f, 1f);
            var ease = EaseInOutQuart(u);
            var targetCamPos = _singleCardMode ? new Vector3(0f, 0f, 1.56f) : _camPos;
            var targetCamAt = _singleCardMode ? Vector3.Zero : _camAt;
            var targetCamFov = _singleCardMode ? 32f : _camFov;

            _camera.Position = Vector3.Lerp(_backReturnPos, targetCamPos, ease);
            _camera.LookAt(Vector3.Lerp(_backReturnAt, targetCamAt, ease));
            _camera.Fov = Lerp(_backReturnFov, targetCamFov, ease);
            if (u >= 1f)
            {
                _backReturnActive = false;
            }
            else
            {
                animating = true;
            }
        }
        else if (_singleCardMode)
        {
            _camera.Position = new Vector3(0f, 0f, 1.56f);
            _camera.LookAt(Vector3.Zero);
            _camera.Fov = 32f;
        }
        else
        {
            ComputeLayoutCamera(_mode, narrow, out var targetCp, out var targetCa, out var targetFov, out var fogNear, out var fogFar);
            var kCam = 1f - MathF.Exp(-(reducedMotion ? 24f : 6.5f) * dt);
            var camDist = Vector3.DistanceSquared(_camPos, targetCp) + Vector3.DistanceSquared(_camAt, targetCa) + MathF.Abs(_camFov - targetFov);
            if (camDist > 1e-4f)
            {
                _camPos = Vector3.Lerp(_camPos, targetCp, kCam);
                _camAt = Vector3.Lerp(_camAt, targetCa, kCam);
                _camFov = Lerp(_camFov, targetFov, kCam);
                if (_fog is not null)
                {
                    _fog.Near = Lerp(_fog.Near, fogNear, kCam);
                    _fog.Far = Lerp(_fog.Far, fogFar, kCam);
                }

                animating = true;
            }
            else
            {
                _camPos = targetCp;
                _camAt = targetCa;
                _camFov = targetFov;
                if (_fog is not null)
                {
                    _fog.Near = fogNear;
                    _fog.Far = fogFar;
                }
            }

            _camera.Position = _camPos;
            _camera.LookAt(_camAt);
            _camera.Fov = _camFov;
        }

        // 5. Card poses (span iteration avoids List<T> enumerator & bounds overhead in hot frame loop)
        var kCard = 1f - MathF.Exp(-(reducedMotion ? 26f : 11f) * dt);
        var kHeld = 1f - MathF.Exp(-(reducedMotion ? 26f : 13f) * dt);
        var skyRotation = _mode == DeckLayoutMode.Constellation && !_deal.Active && !_singleCardMode && !reducedMotion;
        var canSkipBackgroundDeck = _backgroundDeckSettled
            && _heldIndex >= 0
            && !_singleCardMode
            && !_deal.Active
            && !_backReturnActive
            && _focal == _focalTarget
            && (!skyRotation || GalleryHost.IsWeb);
        var backgroundMoved = false;

        foreach (var slot in CollectionsMarshal.AsSpan(_slots))
        {
            var isHeldSlot = _singleCardMode || slot.CardIndex == _heldIndex;
            slot.BackMaterial.Visible = IsBackFacePotentiallyVisible(slot.CardIndex);

            if (canSkipBackgroundDeck && !isHeldSlot)
            {
                continue;
            }

            Vector3 targetPos;
            Quaternion targetRot;
            float targetScale;

            if (_deal.Active && slot.CardIndex == _heldIndex)
            {
                EvaluateDealCardPose(_clock - _deal.T0, out slot.CurrentPos, out slot.CurrentRot);
                slot.CurrentScale = _deal.Scale;
            }
            else if (_singleCardMode)
            {
                var lift = MathF.Sin(_singleFlipAngle) * 0.14f;
                targetPos = new Vector3(0f, 0f, lift);
                targetRot = EulerXyz(_handTiltX, _singleFlipAngle + _handTiltY + _handSpinOffset, 0f);
                targetScale = ComputeSingleCardScale();
                if (MoveTowardsPose(slot, targetPos, targetRot, targetScale, kHeld))
                {
                    animating = true;
                }
            }
            else if (slot.CardIndex == _heldIndex)
            {
                ComputeHeldPose(out targetPos, out targetRot, out targetScale);
                if (MoveTowardsPose(slot, targetPos, targetRot, targetScale, kHeld))
                {
                    animating = true;
                }
            }
            else
            {
                ComputeDeckPose(slot, narrow, out targetPos, out targetRot, out targetScale);
                if (MoveTowardsPose(slot, targetPos, targetRot, targetScale, kCard))
                {
                    animating = true;
                    backgroundMoved = true;
                }
            }

            slot.Mesh.Visible = slot.CurrentScale > 0.002f;
            if (slot.Mesh.Visible)
            {
                slot.Mesh.Position = slot.CurrentPos;
                slot.Mesh.Rotation = slot.CurrentRot;
                slot.Mesh.Scale = new Vector3(slot.CurrentScale);
            }
        }

        if (!canSkipBackgroundDeck)
        {
            _backgroundDeckSettled = !backgroundMoved && _focal == _focalTarget && !_deal.Active && !_backReturnActive;
        }

        // Keep Constellation slowly drifting on Desktop; on WASM keep it calm once settled so CPU stays at 0%
        if (skyRotation && !GalleryHost.IsWeb)
        {
            animating = true;
        }

        // 6. Debounced Retina settle + adaptive WASM frame-time guard + zero-render-cost idle pre-warming
        if (animating || _isDragging)
        {
            ObserveWebMotionFrameTime(e.Elapsed);
            e.RequestNextFrame = true;
        }
        else
        {
            if (GalleryHost.IsWeb && _webInteractiveScale)
            {
                ScheduleWebSettle();
            }

            ScheduleIdlePrewarm();
        }
    }

    private static bool MoveTowardsPose(CardSlot slot, Vector3 targetPos, Quaternion targetRot, float targetScale, float k)
    {
        var posSq = Vector3.DistanceSquared(slot.CurrentPos, targetPos);
        var rotDot = MathF.Abs(Quaternion.Dot(slot.CurrentRot, targetRot));
        var scaleDiff = MathF.Abs(slot.CurrentScale - targetScale);

        if (posSq > 4e-6f || rotDot < 0.99992f || scaleDiff > 1e-3f)
        {
            slot.CurrentPos = Vector3.Lerp(slot.CurrentPos, targetPos, k);
            slot.CurrentRot = Quaternion.Slerp(slot.CurrentRot, targetRot, k);
            slot.CurrentScale = Lerp(slot.CurrentScale, targetScale, k);
            return true;
        }

        slot.CurrentPos = targetPos;
        slot.CurrentRot = targetRot;
        slot.CurrentScale = targetScale;
        return false;
    }

    // ---- Exact 4 Layouts & Cameras (1:1 Port of octoterm.si deck-engine.ts) ----

    private static void ComputeLayoutCamera(
        DeckLayoutMode mode,
        bool narrow,
        out Vector3 pos,
        out Vector3 lookAt,
        out float fov,
        out float fogNear,
        out float fogFar)
    {
        switch (mode)
        {
            case DeckLayoutMode.Stack:
                if (narrow)
                {
                    pos = new Vector3(0f, 2.35f, 1.25f);
                    lookAt = new Vector3(0f, 0f, 0.08f);
                    fov = 40f;
                    fogNear = 2.6f;
                    fogFar = 6.5f;
                }
                else
                {
                    pos = new Vector3(0f, 1.62f, 0.92f);
                    lookAt = new Vector3(0f, 0f, 0.04f);
                    fov = 38f;
                    fogNear = 2.4f;
                    fogFar = 5.5f;
                }

                break;

            case DeckLayoutMode.Wheel:
                if (narrow)
                {
                    pos = new Vector3(0.48f, 0.88f, 3.25f);
                    lookAt = new Vector3(0f, 0.18f, 0f);
                    fov = 36f;
                    fogNear = 2.8f;
                    fogFar = 6.5f;
                }
                else
                {
                    pos = new Vector3(1.22f, 0.72f, 2.48f);
                    lookAt = new Vector3(0.05f, 0.18f, 0f);
                    fov = 34f;
                    fogNear = 2.4f;
                    fogFar = 5.5f;
                }

                break;

            case DeckLayoutMode.Fan:
                if (narrow)
                {
                    pos = new Vector3(0f, 2.25f, 2.65f);
                    lookAt = new Vector3(0f, 0f, 0.14f);
                    fov = 40f;
                    fogNear = 2.8f;
                    fogFar = 7.0f;
                }
                else
                {
                    pos = new Vector3(0f, 1.55f, 2.20f);
                    lookAt = new Vector3(0f, 0f, 0.12f);
                    fov = 34f;
                    fogNear = 2.4f;
                    fogFar = 6.5f;
                }

                break;

            default: // Constellation (sky)
                if (narrow)
                {
                    pos = new Vector3(0f, 6.8f, 6.0f);
                    lookAt = new Vector3(0f, 0f, 0.2f);
                    fov = 44f;
                    fogNear = 6.0f;
                    fogFar = 16.0f;
                }
                else
                {
                    pos = new Vector3(0f, 4.0f, 3.8f);
                    lookAt = new Vector3(0f, -0.15f, 0.25f);
                    fov = 40f;
                    fogNear = 4.5f;
                    fogFar = 12.0f;
                }

                break;
        }
    }

    private void ComputeDeckPose(CardSlot slot, bool narrow, out Vector3 pos, out Quaternion rot, out float scale)
    {
        var i = slot.CardIndex;
        var jit = slot.Jitter;

        switch (_mode)
        {
            case DeckLayoutMode.Stack: // Book (翻阅)
            {
                var g = narrow ? 0.36f : 0.56f;
                const float kMax = 32f;
                const float lay = 0.005f;
                var u = Math.Clamp(_focal - i, 0f, 1f);
                var dd = u >= 1f ? _focal - 1f - i : i - _focal;
                var top = 1f - Math.Clamp(dd, 0f, 1f);
                var y = ((kMax - Math.Clamp(dd, 0f, kMax)) * lay) + (((CardThickness - lay) * 0.5f) * top);
                var a = u * MathF.PI;
                var sway = (1f - MathF.Sin(a)) * Math.Clamp(dd - 3f, 0f, 9f) / 9f;
                var flat = EulerXyz(-MathF.PI * 0.5f, 0f, jit.Z * 0.035f * sway);
                var up = MathF.Min(1f, MathF.Min(u * 8f, (1f - u) * 8f));
                var lift = MathF.Max(y, kMax * lay * up) + (g * MathF.Sin(a));

                if (narrow)
                {
                    var ext = (0.5f * MathF.Abs(MathF.Sin(a))) + ((CardHeight * 0.5f) * MathF.Abs(MathF.Cos(a)));
                    var r = g + ext - (CardHeight * 0.5f);
                    pos = new Vector3(jit.X * 0.008f * sway, lift + ((r - g) * MathF.Sin(a)), r * MathF.Cos(a));
                    rot = Quaternion.CreateFromAxisAngle(AxisX, -a) * flat;
                    if (u > 0f)
                    {
                        rot *= Quaternion.CreateFromAxisAngle(AxisZ, u * MathF.PI);
                    }
                }
                else
                {
                    pos = new Vector3((g * MathF.Cos(a)) + (jit.X * 0.008f * sway), lift, jit.Y * 0.008f * sway);
                    rot = Quaternion.CreateFromAxisAngle(AxisZ, a) * flat;
                }

                scale = Math.Clamp(kMax + 1f - dd, 0.0001f, 1f);
                return;
            }

            case DeckLayoutMode.Wheel: // Card holder (卡夹)
            {
                var d = i - _focal;
                var a = d >= 0f
                    ? -Math.Clamp((MathF.Min(d, 1f) * 0.16f) + (MathF.Max(d - 1f, 0f) * 0.10f), 0f, 1.8f)
                    : Math.Clamp((MathF.Min(-d, 1f) * 0.95f) + (MathF.Max(-d - 1f, 0f) * 0.06f), 0f, 1.75f);
                var rr = 0.12f + (CardHeight * 0.5f);
                pos = new Vector3(0f, (MathF.Cos(a) * rr) - 0.22f, MathF.Sin(a) * rr);
                rot = EulerXyz(a, 0f, 0f);
                scale = MathF.Abs(d) > 18f ? 0.0001f : 1f;
                return;
            }

            case DeckLayoutMode.Fan: // Ribbon spread (铺开)
            {
                var d = i - _focal;
                var ad = MathF.Abs(d);
                var gap = narrow ? 0.095f : 0.125f;
                var x = MathF.Sign(d) * ((MathF.Min(ad, 1f) * 0.44f) + (MathF.Max(ad - 1f, 0f) * gap));
                var lift = MathF.Max(0f, 1f - ad);
                var tilt = lift * 0.62f;
                var up = MathF.Max(lift * 0.16f, ((CardHeight * 0.5f) * MathF.Sin(tilt)) + (CardThickness * 1.3f * MathF.Min(1f, lift * 6f)));
                pos = new Vector3(x, (-0.0006f * d) + up, (-x * x * 0.08f) + (lift * 0.3f));
                rot = EulerXyz((-MathF.PI * 0.5f) + tilt, 0f, -x * 0.16f);
                scale = ad > 60f ? 0.0001f : 1f;
                return;
            }

            default: // Constellation (星河 / golden-angle Fibonacci spiral)
            {
                const float skyR = 2.65f;
                var count = Math.Max(_cards.Count, 8);
                var skyS = Math.Clamp(0.36f * MathF.Sqrt(180f / count), 0.18f, 0.48f);
                var r = skyR * MathF.Sqrt((i + 0.6f) / Math.Max(_cards.Count, 6)) * (narrow ? 0.88f : 1f);
                var drift = GalleryHost.IsWeb ? 0f : _clock * 0.035f;
                var a = (i * 2.39996323f) + drift + (_focal * 0.04f);
                var bob = GalleryHost.IsWeb ? MathF.Sin(i * 0.7f) * 0.03f : MathF.Sin((i * 0.7f) + (_clock * 0.6f)) * 0.035f;
                pos = new Vector3(MathF.Cos(a) * r, bob, MathF.Sin(a) * r);
                rot = EulerXyz(-0.92f, 0f, jit.Z * 0.16f);
                scale = skyS;
                return;
            }
        }
    }

    private void ComputeHeldPose(out Vector3 pos, out Quaternion rot, out float scale)
    {
        const float dist = 1.52f;
        var fwd = Vector3.Normalize(_camAt - _camPos);
        pos = _camPos + (fwd * dist);

        // Card front (+Z) points directly toward the camera (_camPos - pos = -fwd)
        var baseRot = QuaternionFacing(-fwd, Up);
        var flip = _singleFlipAngle + _handSpinOffset;
        rot = baseRot * EulerXyz(_handTiltX, flip + _handTiltY, 0f);

        var aspect = Bounds.Height > 1 ? (float)(Bounds.Width / Bounds.Height) : 16f / 9f;
        var vh = 2f * dist * MathF.Tan(_camera.Fov * MathF.PI / 360f);
        var vw = vh * aspect;
        scale = MathF.Min(0.95f, MathF.Min((vw * 0.82f) / CardWidth, (vh * 0.54f) / CardHeight));
    }

    private float ComputeSingleCardScale()
    {
        var aspect = Bounds.Height > 1 ? (float)(Bounds.Width / Bounds.Height) : 16f / 9f;
        var vh = 2f * 1.56f * MathF.Tan(32f * MathF.PI / 360f);
        var vw = vh * aspect;
        return MathF.Min(0.98f, MathF.Min((vw * 0.78f) / CardWidth, (vh * 0.72f) / CardHeight));
    }

    // ---- Exact 240Hz Aerodynamic Deal Physics + Chase/Orbit Camera ----

    private void StartDeal(float vx, float vy)
    {
        if (_cards.Count == 0 || _deal.Active)
        {
            return;
        }

        if (_heldIndex < 0)
        {
            var idx = Math.Clamp((int)MathF.Round(_focalTarget), 0, _cards.Count - 1);
            _activeIndex = idx;
            _heldIndex = idx;
            _heldFlipped = false;
            SyncSlotAssignments();
            HoldStateChanged?.Invoke(true);
            FlipStateChanged?.Invoke(false);
        }

        var slot = FindSlotForCard(_heldIndex);
        if (slot is null)
        {
            return;
        }

        // Ensure held card starts at held pose if clicked straight from browsing
        if (!_singleCardMode && Vector3.DistanceSquared(slot.CurrentPos, _camPos) > 4f)
        {
            ComputeHeldPose(out slot.CurrentPos, out slot.CurrentRot, out slot.CurrentScale);
        }

        var camPosNow = _camera.Position;
        var lookTarget = _singleCardMode ? Vector3.Zero : _camAt;
        var fwd = Vector3.Normalize(lookTarget - camPosNow);
        var right = Vector3.Normalize(Vector3.Cross(fwd, Up));
        var fh = new Vector3(fwd.X, 0f, fwd.Z);
        if (fh.LengthSquared() < 1e-4f)
        {
            fh = new Vector3(0f, 0f, -1f);
        }

        fh = Vector3.Normalize(fh);
        var rh = Vector3.Normalize(Vector3.Cross(fh, Up));

        _deal.Active = true;
        _deal.T0 = _clock;
        _deal.Side = vx >= 0f ? 1f : -1f;
        _deal.Scale = MathF.Max(0.8f, slot.CurrentScale);
        _deal.A0 = lookTarget;
        _deal.P0 = slot.CurrentPos;
        _deal.Q0 = slot.CurrentRot;
        _deal.Right = right;
        _deal.Off = camPosNow - slot.CurrentPos;
        _deal.Fh = fh;

        var hPx = (float)Math.Max(200.0, Bounds.Height);
        var aspect = Bounds.Height > 1 ? (float)(Bounds.Width / Bounds.Height) : 16f / 9f;
        var ppu = hPx / MathF.Max(0.1f, 2f * _deal.Off.Length() * MathF.Tan(_camera.Fov * MathF.PI / 360f));
        var sx = (vx * 1000f / ppu) * DealGain;
        var sy = (-vy * 1000f / ppu) * DealGain;
        var sp0 = MathF.Sqrt((sx * sx) + (sy * sy));
        var cap = MathF.Min(1f, DealFast / MathF.Max(sp0, 1f));
        sx *= cap;
        sy *= cap;
        var sp = sp0 * cap;

        var v = (rh * sx) + (Up * MathF.Max(DealMinUp, sy * 0.8f)) + (fh * (MathF.Max(sy, 0f) * 0.9f));
        var p = _deal.P0;
        var curl = DealCurl * -_deal.Side * (4f + MathF.Min(sp, 8f));
        var maxSteps = (int)MathF.Ceiling(12f / FixedDt);
        if (_deal.X.Length < maxSteps)
        {
            _deal.X = new float[maxSteps];
            _deal.Y = new float[maxSteps];
            _deal.Z = new float[maxSteps];
            _deal.R = new double[maxSteps];
        }

        var k = 0;
        var brake = -1f;
        var omega = Math.Clamp(10f + (sp * 0.25f), DealW0, DealW1);
        var theta = 0.0;

        for (; k < maxSteps - 1; k++)
        {
            _deal.X[k] = p.X;
            _deal.Y[k] = p.Y;
            _deal.Z[k] = p.Z;
            _deal.R[k] = theta;

            if (brake < 0f && v.Y < 0f)
            {
                brake = 0f;
            }

            var w = brake < 0f ? 0f : EaseOutCubic(Math.Clamp(brake / DealGrip, 0f, 1f));
            var sv = v.Length();
            if (w >= 1f && sv < DealStop)
            {
                break;
            }

            var accel = new Vector3(0f, -DealGrav * (1f - w), 0f)
                - (v * (DealK1 + (DealK2 * sv) + (DealGripK * w)))
                + (Vector3.Cross(Up, v) * (curl * (1f - w)));
            v += accel * FixedDt;
            p += v * FixedDt;
            omega -= DealKs * (DealK1 + (DealK2 * sv) + (DealGripK * w)) * omega * FixedDt;
            theta += omega * FixedDt;
            if (brake >= 0f)
            {
                brake += FixedDt;
            }
        }

        _deal.X[k] = p.X;
        _deal.Y[k] = p.Y;
        _deal.Z[k] = p.Z;
        _deal.R[k] = theta;
        _deal.Count = k + 1;
        _deal.Land = k * FixedDt;
        _deal.StopPos = p;

        var landLen = Math.Max(_deal.Land, 1f);
        for (var j = 0; j <= k; j++)
        {
            var tj = j * FixedDt;
            _deal.R[j] -= omega * tj * tj / (2.0 * landLen);
        }

        var totalR = _deal.R[k];
        var turns = Math.Clamp((int)Math.Round(totalR), 4, 120);
        var invR = Math.Abs(totalR) > 1e-6 ? 1.0 / totalR : 1.0;
        for (var j = 0; j <= k; j++)
        {
            _deal.R[j] *= invR;
        }

        _deal.Spin = -_deal.Side * turns * 2f * MathF.PI;
        _deal.Lean = MathF.Min(1f, sp / 3f);

        var nz = RotateAroundY(-fh, -_deal.Side * (DealSwing - DealTurn));
        _deal.Qb = QuaternionFacing(nz, Up);
        _deal.Fov0 = _camera.Fov;
        _deal.Fov1 = _camera.Fov * 0.78f;
        var tn = MathF.Tan(_deal.Fov1 * MathF.PI / 360f);
        var fw = aspect < 1f ? 0.86f : 0.78f;
        var fht = aspect < 1f ? 0.80f : 0.60f;
        _deal.Dist = MathF.Max((CardWidth * _deal.Scale) / (fw * 2f * tn * aspect), (CardHeight * _deal.Scale) / (fht * 2f * tn));

        var dirFlat = RotateAroundY(-fh, -_deal.Side * DealSwing);
        _deal.Dir = (dirFlat * MathF.Cos(DealLow)) - (Up * MathF.Sin(DealLow));
        _deal.End = _deal.Land + DealWait + DealOrbit + DealHold;

        StrewDealMotes();
        SyncBackMaterialVisibility();
        DealStateChanged?.Invoke(true);
        WakeRender(interactive: true);
    }

    private void EndDeal()
    {
        if (!_deal.Active)
        {
            return;
        }

        _deal.Active = false;
        _backReturnActive = true;
        _backReturnT0 = _clock;
        _backReturnPos = _camera.Position;
        _backReturnAt = _deal.At;
        _backReturnFov = _camera.Fov;

        _motes.Visible = false;
        _ringA.Visible = false;
        _ringB.Visible = false;
        _sweepLight.Intensity = 0f;
        SyncBackMaterialVisibility();

        DealStateChanged?.Invoke(false);
        WakeRender(interactive: true);
    }

    private Vector3 SampleFlight(float t)
    {
        var u = Math.Clamp(t, 0f, _deal.Land) / FixedDt;
        var k = Math.Min((int)MathF.Floor(u), Math.Max(0, _deal.Count - 2));
        var f = u - k;
        return new Vector3(
            Lerp(_deal.X[k], _deal.X[k + 1], f),
            Lerp(_deal.Y[k], _deal.Y[k + 1], f),
            Lerp(_deal.Z[k], _deal.Z[k + 1], f));
    }

    private float SampleSpun(float t)
    {
        var u = Math.Clamp(t, 0f, _deal.Land) / FixedDt;
        var k = Math.Min((int)MathF.Floor(u), Math.Max(0, _deal.Count - 2));
        return (float)(_deal.R[k] + ((_deal.R[k + 1] - _deal.R[k]) * (u - k)));
    }

    private Quaternion DealRestRotation() =>
        _deal.Qb * Quaternion.CreateFromAxisAngle(AxisX, -DealLean) * Quaternion.CreateFromAxisAngle(AxisZ, _deal.Side * DealTip);

    private void EvaluateDealCardPose(float t, out Vector3 pos, out Quaternion rot)
    {
        if (t < _deal.Land)
        {
            pos = SampleFlight(t);
            var u = Math.Clamp(t / MathF.Max(_deal.Land, 1e-4f), 0f, 1f);
            var eR = EaseInOutQuart(Math.Clamp((u - 0.4f) / 0.6f, 0f, 1f));
            var tilt = 0.8f * _deal.Lean * EaseOutCubic(Math.Clamp(t / 0.2f, 0f, 1f)) * (1f - eR);
            rot = Quaternion.Slerp(_deal.Q0, DealRestRotation(), eR) * EulerXyz(tilt, 0f, _deal.Spin * SampleSpun(t));
            return;
        }

        var tau = t - _deal.Land;
        pos = _deal.StopPos;
        var wobble = _deal.Side * 0.06f * MathF.Exp(-5f * tau) * MathF.Max(0f, 1f - tau) * MathF.Sin(16f * tau);
        rot = Quaternion.CreateFromAxisAngle(Up, wobble) * DealRestRotation();
    }

    private float FlightAgo(float t, float dist, float maxSec)
    {
        var k = SampleFlight(t);
        var p = SampleFlight(t - 0.02f);
        return MathF.Min(maxSec, 0.02f * dist / MathF.Max(1e-3f, Vector3.Distance(k, p)));
    }

    private Vector3 ComputeChaseCamPos(float t)
    {
        var lag = FlightAgo(t, DealLagD, DealLag);
        var target = SampleFlight(t - lag);
        var heading = SampleFlight(t - lag + 0.1f) - target;
        heading.Y = 0f;
        heading = heading.LengthSquared() < 1e-8f ? _deal.Fh : Vector3.Normalize(heading);

        var hl = MathF.Sqrt((_deal.Off.X * _deal.Off.X) + (_deal.Off.Z * _deal.Off.Z));
        var e = EaseInOutQuart(Math.Clamp(t / DealRound, 0f, 1f));
        var offsetTarget = (-heading) + (Vector3.Cross(heading, Up) * (_deal.Side * DealSide));
        offsetTarget = NormalizeOrFallback(offsetTarget, -_deal.Fh) * hl;
        var offFlat = new Vector3(_deal.Off.X, 0f, _deal.Off.Z);
        var blended = NormalizeOrFallback(Vector3.Lerp(offsetTarget, offFlat, 1f - e), -_deal.Fh) * hl;
        return target + blended + (Up * _deal.Off.Y);
    }

    private void UpdateDealCamera(float t)
    {
        var l = _deal.Land;
        var t1 = l - MathF.Min(DealSw, 0.45f * l);
        var tau = t - l;
        var e2 = EaseInOutQuart(Math.Clamp((t - t1) / MathF.Max(1e-4f, l + 0.05f - t1), 0f, 1f));
        var orbitProgress = Math.Clamp((t - l - DealWait) / DealOrbit, 0f, 1f);
        var e3 = (1f - MathF.Cos(MathF.PI * orbitProgress)) * 0.5f;

        var a = ComputeChaseCamPos(t);
        var orbitDir = RotateAroundY(_deal.Dir, _deal.Side * 2f * MathF.PI * e3);
        var sinO = MathF.Sin(MathF.PI * orbitProgress);
        var b = _deal.StopPos + (orbitDir * _deal.Dist) + (Up * (0.28f * _deal.Dist * sinO * sinO));
        var ctrl = ((a + b) * 0.5f) + (_deal.Right * (-_deal.Side * 0.45f * _deal.Dist));
        var camPos = QuadBezier(a, ctrl, b, e2);

        EvaluateDealCardPose(t - (FlightAgo(t, 0.15f, 0.04f) * (1f - e2)), out var cardP, out var cardQ);
        _deal.At = Vector3.Lerp(_deal.A0, cardP, EaseOutCubic(Math.Clamp(t / 0.18f, 0f, 1f)));

        var kick = tau > 0f ? (1f - MathF.Exp(-tau / 0.025f)) * MathF.Exp(-tau / 0.22f) : 0f;
        if (tau > 0f && tau < 0.8f)
        {
            var shake = new Vector3(MathF.Sin(tau * 75f), 0.7f * MathF.Sin((tau * 94f) + 1.3f), 0f)
                * (0.012f * _deal.Dist * MathF.Exp(-7f * tau));
            shake = Vector3.Transform(shake, _camera.Rotation);
            camPos += shake;
            _deal.At += shake;
        }

        _camera.Position = camPos;
        _camera.LookAt(_deal.At);
        _camera.Fov = Lerp(_deal.Fov0, _deal.Fov1, e2) * (1f - (0.06f * kick));

        // Dual additive shockwave rings behind the locked card
        UpdateRing(_ringA, _ringMatA, tau, delay: 0f);
        UpdateRing(_ringB, _ringMatB, tau, delay: 0.06f);

        // Sweeping specular key light gliding across the metallic card face after lock-in
        var lx = Lerp(1.4f, -1.4f, Math.Clamp((tau + 0.1f) / 2.2f, 0f, 1f));
        var rightVec = Vector3.Transform(AxisX, cardQ);
        var normalVec = Vector3.Transform(AxisZ, cardQ);
        _sweepLight.Position = _deal.StopPos + (rightVec * lx) + (normalVec * 0.9f);
        _sweepLight.Intensity = tau > -0.1f && tau < 3.6f
            ? MathF.Sin(Math.Clamp((tau + 0.1f) / 3.7f, 0f, 1f) * MathF.PI) * 3.8f
            : 0f;

        // Air motes gently fade in during flight and fade out before camera return
        var fadeIn = Math.Clamp(t / 0.35f, 0f, 1f);
        var fadeOut = Math.Clamp((_deal.End - t) / 0.8f, 0f, 1f);
        _moteMat.Opacity = 0.55f * fadeIn * fadeOut;
    }

    private void UpdateRing(Mesh mesh, BasicMaterial mat, float tau, float delay)
    {
        var rt = tau - delay;
        if (rt > 0f && rt < 1.15f)
        {
            var u = rt / 1.15f;
            mesh.Visible = true;
            mesh.Position = _deal.StopPos;
            mesh.Rotation = DealRestRotation();
            var sc = Lerp(0.42f, 2.35f, EaseOutCubic(u)) * _deal.Scale;
            mesh.Scale = new Vector3(sc);
            mat.Opacity = (1f - u) * (1f - u) * 0.58f;
        }
        else
        {
            mesh.Visible = false;
        }
    }

    private void StrewDealMotes()
    {
        var len = MathF.Max(Vector3.Distance(_deal.StopPos, _deal.P0), 4f);
        var rng = Random.Shared;
        for (var i = 0; i < _moteCount; i++)
        {
            var f = rng.NextSingle();
            _motePos[i * 3] = Lerp(_deal.P0.X, _deal.StopPos.X, f) + ((rng.NextSingle() - 0.5f) * len * 0.85f);
            _motePos[(i * 3) + 1] = Lerp(_deal.P0.Y, _deal.StopPos.Y, f) + ((rng.NextSingle() - 0.5f) * len * 0.55f);
            _motePos[(i * 3) + 2] = Lerp(_deal.P0.Z, _deal.StopPos.Z, f) + ((rng.NextSingle() - 0.5f) * len * 0.85f);
        }

        _motePosAttr.NeedsUpdate();
        _motes.Visible = true;
    }

    // ---- Slot Management, Stable Pool Recycling & Bounded GPU Texture LRU Cache ----

    internal int[] GetSlotCardIndices()
    {
        var result = new int[_slots.Count];
        for (var i = 0; i < _slots.Count; i++)
        {
            result[i] = _slots[i].CardIndex;
        }

        return result;
    }

    internal int GetDistinctRimMaterialCount()
    {
        var set = new HashSet<Material>(ReferenceEqualityComparer.Instance);
        foreach (var slot in _slots)
        {
            if (slot.Mesh.Materials.Length > 2)
            {
                set.Add(slot.Mesh.Materials[2]);
            }
        }

        return set.Count;
    }

    internal int GetVisibleBackMaterialCount()
    {
        var count = 0;
        foreach (var slot in _slots)
        {
            if (slot.BackMaterial.Visible)
            {
                count++;
            }
        }

        return count;
    }

    internal bool HasTangentAttribute => _cardGeometry.HasAttribute(BufferGeometry.Tangent);

    private void SyncBackMaterialVisibility()
    {
        foreach (var slot in CollectionsMarshal.AsSpan(_slots))
        {
            slot.BackMaterial.Visible = IsBackFacePotentiallyVisible(slot.CardIndex);
        }
    }

    private bool IsBackFacePotentiallyVisible(int cardIndex)
    {
        if (_mode == DeckLayoutMode.Stack)
        {
            return true;
        }

        if (_deal.Active && (_singleCardMode || cardIndex == _heldIndex))
        {
            return true;
        }

        if (_singleCardMode || cardIndex == _heldIndex)
        {
            return _heldFlipped || _singleFlipAngle > 0.01f || MathF.Abs(_handSpinOffset) > 0.35f;
        }

        return false;
    }

    private StandardMaterial GetSharedRimMaterial(string tier)
    {
        if (_sharedRimMaterials.TryGetValue(tier, out var existing))
        {
            return existing;
        }

        var palette = ContributorCardArt.PaletteFor(tier);
        var mat = new StandardMaterial
        {
            Color = palette.RimColor3D,
            Metalness = 0.88f,
            Roughness = 0.22f,
            EnvMapIntensity = 1.35f,
        };
        _sharedRimMaterials[tier] = mat;
        return mat;
    }

    private void RebuildSlots()
    {
        foreach (var s in _slots)
        {
            s.Dispose();
        }

        _slots.Clear();
        _deckGroup.Clear();
        ClearGpuTextureCache();
        _backgroundDeckSettled = false;

        if (_cards.Count == 0)
        {
            return;
        }

        var slotCount = _singleCardMode ? 1 : Math.Min(_cards.Count, _maxDeckSlots);
        _slots.EnsureCapacity(slotCount);
        var defaultPlaceholder = GetPlaceholderTexture(ContributorTier.Obsidian);
        var defaultRim = GetSharedRimMaterial(ContributorTier.Obsidian);
        for (var i = 0; i < slotCount; i++)
        {
            // Fast StandardMaterial pre-bound to a 1x1 placeholder texture so first real map bind never invalidates shaders.
            // RimMaterial is shared per tier (max 3 instances) so Renderer.DrawList auto-instances all card rims!
            var frontMat = new StandardMaterial { Color = ColorF.White, Map = defaultPlaceholder };
            var backMat = new StandardMaterial { Color = ColorF.White, Map = defaultPlaceholder, Visible = _mode == DeckLayoutMode.Stack };
            var mesh = new Mesh(_cardGeometry, frontMat)
            {
                Materials = [frontMat, backMat, defaultRim],
                Tag = i,
            };
            _deckGroup.Add(mesh);
            _slots.Add(new CardSlot(i, mesh, frontMat, backMat, defaultRim));
        }

        SyncSlotAssignments(snapRecycled: false);
    }

    private void SnapInitialCameraAndSlots()
    {
        var narrow = Bounds.Width > 1 && Bounds.Width < 680;
        if (_singleCardMode)
        {
            _camera.Position = new Vector3(0f, 0f, 1.56f);
            _camera.LookAt(Vector3.Zero);
            _camera.Fov = 32f;
        }
        else
        {
            ComputeLayoutCamera(_mode, narrow, out _camPos, out _camAt, out _camFov, out var fn, out var ff);
            _camera.Position = _camPos;
            _camera.LookAt(_camAt);
            _camera.Fov = _camFov;
            if (_fog is not null)
            {
                _fog.Near = fn;
                _fog.Far = ff;
            }
        }

        foreach (var slot in _slots)
        {
            if (_singleCardMode)
            {
                slot.CurrentPos = Vector3.Zero;
                slot.CurrentRot = Quaternion.Identity;
                slot.CurrentScale = ComputeSingleCardScale();
            }
            else
            {
                ComputeDeckPose(slot, narrow, out slot.CurrentPos, out slot.CurrentRot, out slot.CurrentScale);
            }

            slot.Mesh.Visible = slot.CurrentScale > 0.002f;
            slot.Mesh.Position = slot.CurrentPos;
            slot.Mesh.Rotation = slot.CurrentRot;
            slot.Mesh.Scale = new Vector3(slot.CurrentScale);
        }
    }

    private void SyncSlotAssignments(bool snapRecycled = true)
    {
        _backgroundDeckSettled = false;
        if (_cards.Count == 0 || _slots.Count == 0)
        {
            return;
        }

        if (_singleCardMode)
        {
            AssignSlot(_slots[0], _activeIndex, snapPose: false);
            return;
        }

        var window = _slots.Count;
        // Bias window forward so the default Wheel stack shows many cascading cards behind card 0!
        var backBias = Math.Min(3, window / 4);
        var start = Math.Clamp(_activeIndex - backBias, 0, Math.Max(0, _cards.Count - window));

        // Stable slot pool: preserve every slot whose CardIndex is STILL inside [start, start + window) so scrolling
        // by 1 card recycles ONLY 1 slot instead of shifting all 14/24 slots and re-uploading every texture!
        Span<bool> covered = window <= 32 ? stackalloc bool[window] : new bool[window];
        Span<int> freeSlots = window <= 32 ? stackalloc int[window] : new int[window];
        var freeCount = 0;

        for (var i = 0; i < window; i++)
        {
            var slot = _slots[i];
            var rel = slot.CardIndex - start;
            if (rel >= 0 && rel < window && !covered[rel])
            {
                covered[rel] = true;
                AssignSlot(slot, slot.CardIndex, snapPose: false);
            }
            else
            {
                freeSlots[freeCount++] = i;
            }
        }

        var f = 0;
        for (var rel = 0; rel < window && f < freeCount; rel++)
        {
            if (!covered[rel])
            {
                AssignSlot(_slots[freeSlots[f++]], start + rel, snapPose: snapRecycled);
            }
        }
    }

    private int TargetActiveIndex =>
        _cards.Count == 0 ? 0 : Math.Clamp((int)MathF.Round(_focalTarget), 0, _cards.Count - 1);

    private bool WantsHiRes(int cardIndex) =>
        _singleCardMode
        || cardIndex == _heldIndex
        || Math.Abs(cardIndex - TargetActiveIndex) <= (GalleryHost.IsWeb ? 1 : 2);

    private void AssignSlot(CardSlot slot, int cardIndex, bool snapPose)
    {
        var card = _cards[cardIndex];
        var wantHiRes = WantsHiRes(cardIndex);
        var wantBack = _singleCardMode || cardIndex == _heldIndex || _mode == DeckLayoutMode.Stack;

        var identityChanged = slot.CardIndex != cardIndex || !string.Equals(slot.RenderedLang, _languageTag, StringComparison.Ordinal);
        if (identityChanged)
        {
            slot.CardIndex = cardIndex;
            slot.Jitter = ComputeJitter(card.PatternSeed);

            var palette = ContributorCardArt.PaletteFor(card.Tier);
            slot.FrontMaterial.Color = ColorF.White;
            slot.FrontMaterial.Metalness = palette.Metalness;
            slot.FrontMaterial.Roughness = palette.Roughness;
            slot.FrontMaterial.EnvMapIntensity = palette.EnvMapIntensity;

            slot.BackMaterial.Color = ColorF.White;
            slot.BackMaterial.Metalness = palette.Metalness * 0.95f;
            slot.BackMaterial.Roughness = palette.Roughness + 0.02f;
            slot.BackMaterial.EnvMapIntensity = palette.EnvMapIntensity * 0.95f;
            slot.BackMaterial.Visible = IsBackFacePotentiallyVisible(cardIndex);

            var sharedRim = GetSharedRimMaterial(card.Tier);
            if (!ReferenceEquals(slot.RimMaterial, sharedRim))
            {
                slot.RimMaterial = sharedRim;
                slot.Mesh.Materials = [slot.FrontMaterial, slot.BackMaterial, sharedRim];
            }

            BindCachedOrPlaceholderTexture(slot, card, front: true, wantHiRes: wantHiRes, needed: true);
            BindCachedOrPlaceholderTexture(slot, card, front: false, wantHiRes: wantHiRes, needed: wantBack);
            slot.RenderedLang = _languageTag;

            if (snapPose && !_singleCardMode && cardIndex != _heldIndex)
            {
                var narrow = Bounds.Width > 1 && Bounds.Width < 680;
                ComputeDeckPose(slot, narrow, out slot.CurrentPos, out slot.CurrentRot, out slot.CurrentScale);
                slot.Mesh.Visible = slot.CurrentScale > 0.002f;
                if (slot.Mesh.Visible)
                {
                    slot.Mesh.Position = slot.CurrentPos;
                    slot.Mesh.Rotation = slot.CurrentRot;
                    slot.Mesh.Scale = new Vector3(slot.CurrentScale);
                }
            }
        }
        else
        {
            slot.BackMaterial.Visible = IsBackFacePotentiallyVisible(cardIndex);
            if (wantHiRes && !slot.FrontHiRes)
            {
                if (TryGetGpuTexture(new TextureCacheKey(cardIndex, Front: true, HiRes: true), out var hiTex))
                {
                    slot.FrontMaterial.Map = hiTex;
                    slot.HasFrontTexture = true;
                    slot.FrontHiRes = true;
                    slot.NeedsFrontUpload = false;
                }
                else
                {
                    slot.NeedsFrontUpload = true;
                }
            }

            if (wantBack && (!slot.HasBackTexture || (wantHiRes && !slot.BackHiRes)))
            {
                if (TryGetGpuTexture(new TextureCacheKey(cardIndex, Front: false, HiRes: true), out var hiBack))
                {
                    slot.BackMaterial.Map = hiBack;
                    slot.HasBackTexture = true;
                    slot.BackHiRes = true;
                    slot.NeedsBackUpload = false;
                }
                else if (!wantHiRes && !slot.HasBackTexture && TryGetGpuTexture(new TextureCacheKey(cardIndex, Front: false, HiRes: false), out var loBack))
                {
                    slot.BackMaterial.Map = loBack;
                    slot.HasBackTexture = true;
                    slot.BackHiRes = false;
                    slot.NeedsBackUpload = false;
                }
                else
                {
                    slot.NeedsBackUpload = true;
                }
            }
        }
    }

    private void BindCachedOrPlaceholderTexture(CardSlot slot, ContributorCard card, bool front, bool wantHiRes, bool needed)
    {
        var material = front ? slot.FrontMaterial : slot.BackMaterial;
        var cardIndex = slot.CardIndex;

        // 1. Always prefer an already-uploaded GPU hi-res texture (0ms pointer swap, zero GPU upload!)
        if (TryGetGpuTexture(new TextureCacheKey(cardIndex, front, HiRes: true), out var hiTex))
        {
            material.Map = hiTex;
            if (front)
            {
                slot.HasFrontTexture = true;
                slot.FrontHiRes = true;
                slot.NeedsFrontUpload = false;
            }
            else
            {
                slot.HasBackTexture = true;
                slot.BackHiRes = true;
                slot.NeedsBackUpload = false;
            }

            return;
        }

        // 2. Otherwise check an already-uploaded GPU lite texture (shows immediately, queues upgrade if wantHiRes)
        if (TryGetGpuTexture(new TextureCacheKey(cardIndex, front, HiRes: false), out var loTex))
        {
            material.Map = loTex;
            if (front)
            {
                slot.HasFrontTexture = true;
                slot.FrontHiRes = false;
                slot.NeedsFrontUpload = needed && wantHiRes;
            }
            else
            {
                slot.HasBackTexture = true;
                slot.BackHiRes = false;
                slot.NeedsBackUpload = needed && wantHiRes;
            }

            return;
        }

        // 3. No GPU texture yet -> bind matching 1x1 metallic tier placeholder (never null -> zero shader invalidation)
        material.Map = GetPlaceholderTexture(card.Tier);
        if (front)
        {
            slot.HasFrontTexture = false;
            slot.FrontHiRes = false;
            slot.NeedsFrontUpload = needed;
        }
        else
        {
            slot.HasBackTexture = false;
            slot.BackHiRes = false;
            slot.NeedsBackUpload = needed;
        }
    }

    private bool UploadPendingTextures(int maxPerFrame, bool deferUpgrades)
    {
        var uploaded = 0;
        var startTicks = Stopwatch.GetTimestamp();
        var budgetMs = GalleryHost.IsWeb ? (deferUpgrades ? 2.0 : 4.0) : 8.0;

        while (uploaded < maxPerFrame && FindClosestPendingSlot(deferUpgrades, out var slot, out var uploadFront))
        {
            var card = _cards[slot.CardIndex];
            var wantHiRes = WantsHiRes(slot.CardIndex);
            var hasExisting = uploadFront ? slot.HasFrontTexture : slot.HasBackTexture;

            // During fast WASM drags, if a newly entering card isn't CPU-cached at hiRes yet, upload a quick lite
            // preview first and let it upgrade to crisp hiRes the moment scrolling slows down.
            var uploadHiRes = wantHiRes;
            if (deferUpgrades && uploadHiRes && !hasExisting && !ContributorCardArt.TryGetCachedCardTextureImage(card, uploadFront, _languageTag, hiRes: true, flipY: true, out _))
            {
                uploadHiRes = false;
            }

            var key = new TextureCacheKey(slot.CardIndex, uploadFront, uploadHiRes);
            if (!TryGetGpuTexture(key, out var tex))
            {
                var img = ContributorCardArt.GetCardTextureImage(card, uploadFront, _languageTag, hiRes: uploadHiRes, flipY: true);
                tex = new Texture(img, TextureColorSpace.Srgb)
                {
                    FlipY = false, // Already extracted bottom-up -> skips Renderer's 2.5MB ArrayPool row-flip copy!
                    Anisotropy = GalleryHost.IsWeb ? (uploadHiRes ? 4f : 2f) : 8f,
                    WrapU = TextureWrap.ClampToEdge,
                    WrapV = TextureWrap.ClampToEdge,
                };
                StoreGpuTexture(key, tex);
            }

            if (uploadFront)
            {
                slot.FrontMaterial.Map = tex;
                slot.HasFrontTexture = true;
                slot.FrontHiRes = uploadHiRes;
                slot.NeedsFrontUpload = wantHiRes && !uploadHiRes;
            }
            else
            {
                slot.BackMaterial.Map = tex;
                slot.HasBackTexture = true;
                slot.BackHiRes = uploadHiRes;
                slot.NeedsBackUpload = wantHiRes && !uploadHiRes;
            }

            slot.RenderedLang = _languageTag;
            uploaded++;

            if (Stopwatch.GetElapsedTime(startTicks).TotalMilliseconds >= budgetMs)
            {
                break;
            }
        }

        // Report pending work even if upgrades were deferred this frame so they run right after motion slows down
        return FindClosestPendingSlot(deferUpgrades: false, out _, out _);
    }

    private bool FindClosestPendingSlot(bool deferUpgrades, out CardSlot best, out bool uploadFront)
    {
        best = null!;
        uploadFront = true;
        var bestScore = int.MaxValue;

        foreach (var slot in CollectionsMarshal.AsSpan(_slots))
        {
            var dist = Math.Abs(slot.CardIndex - _activeIndex);
            if (slot.CardIndex == _heldIndex)
            {
                dist = -10;
            }

            if (slot.NeedsFrontUpload && (!deferUpgrades || !slot.HasFrontTexture))
            {
                // Missing textures always jump ahead of lite->hiRes upgrades so no placeholder stays visible
                var score = (slot.HasFrontTexture ? 100 : 0) + (dist * 2);
                if (score < bestScore)
                {
                    bestScore = score;
                    best = slot;
                    uploadFront = true;
                }
            }

            if (slot.NeedsBackUpload && (!deferUpgrades || !slot.HasBackTexture))
            {
                // Front textures take priority over back textures unless the card is currently flipped
                var score = (slot.HasBackTexture ? 100 : 0) + (dist * 2) + (_heldFlipped && slot.CardIndex == _heldIndex ? -1 : 1);
                if (score < bestScore)
                {
                    bestScore = score;
                    best = slot;
                    uploadFront = false;
                }
            }
        }

        return best is not null;
    }

    private Texture GetPlaceholderTexture(string tier)
    {
        if (_tierPlaceholders.TryGetValue(tier, out var existing))
        {
            return existing;
        }

        var p = ContributorCardArt.PaletteFor(tier);
        var tex = new Texture(TextureImage.Solid(p.BgMid.R, p.BgMid.G, p.BgMid.B, 255), TextureColorSpace.Srgb)
        {
            GenerateMipmaps = false,
            MipFilter = MipFilter.None,
            WrapU = TextureWrap.ClampToEdge,
            WrapV = TextureWrap.ClampToEdge,
        };
        _tierPlaceholders[tier] = tex;
        return tex;
    }

    private bool TryGetGpuTexture(TextureCacheKey key, out Texture texture)
    {
        if (_gpuTextureCache.TryGetValue(key, out var node))
        {
            if (!ReferenceEquals(node, _gpuTextureLru.First))
            {
                _gpuTextureLru.Remove(node);
                _gpuTextureLru.AddFirst(node);
            }

            texture = node.Value.Texture;
            return true;
        }

        texture = null!;
        return false;
    }

    private void StoreGpuTexture(TextureCacheKey key, Texture texture)
    {
        if (_gpuTextureCache.TryGetValue(key, out var existing))
        {
            if (!ReferenceEquals(existing.Value.Texture, texture) && !IsTextureBoundToAnySlot(existing.Value.Texture))
            {
                existing.Value.Texture.Dispose();
            }

            existing.Value = new TextureCacheEntry(key, texture);
            if (!ReferenceEquals(existing, _gpuTextureLru.First))
            {
                _gpuTextureLru.Remove(existing);
                _gpuTextureLru.AddFirst(existing);
            }

            return;
        }

        var node = _gpuTextureLru.AddFirst(new TextureCacheEntry(key, texture));
        _gpuTextureCache[key] = node;

        // Evict least-recently-used textures not currently bound to any active slot
        var checkedCount = 0;
        while (_gpuTextureCache.Count > _gpuTextureCacheCapacity && _gpuTextureLru.Last is { } tail && checkedCount < _gpuTextureLru.Count)
        {
            checkedCount++;
            if (IsTextureBoundToAnySlot(tail.Value.Texture))
            {
                _gpuTextureLru.RemoveLast();
                _gpuTextureLru.AddFirst(tail);
                continue;
            }

            _gpuTextureCache.Remove(tail.Value.Key);
            _gpuTextureLru.RemoveLast();
            tail.Value.Texture.Dispose();
        }
    }

    private bool IsTextureBoundToAnySlot(Texture texture)
    {
        foreach (var slot in CollectionsMarshal.AsSpan(_slots))
        {
            if (ReferenceEquals(slot.FrontMaterial.Map, texture) || ReferenceEquals(slot.BackMaterial.Map, texture))
            {
                return true;
            }
        }

        return false;
    }

    private void ClearGpuTextureCache()
    {
        foreach (var entry in _gpuTextureLru)
        {
            entry.Texture.Dispose();
        }

        _gpuTextureLru.Clear();
        _gpuTextureCache.Clear();
    }

    private void InvalidateAllSlotTextures()
    {
        foreach (var slot in _slots)
        {
            var tier = slot.CardIndex >= 0 && slot.CardIndex < _cards.Count
                ? _cards[slot.CardIndex].Tier
                : ContributorTier.Obsidian;
            var placeholder = GetPlaceholderTexture(tier);
            slot.FrontMaterial.Map = placeholder;
            slot.BackMaterial.Map = placeholder;
            slot.HasFrontTexture = false;
            slot.HasBackTexture = false;
            slot.NeedsFrontUpload = true;
            slot.FrontHiRes = false;
            slot.NeedsBackUpload = _singleCardMode || slot.CardIndex == _heldIndex || _mode == DeckLayoutMode.Stack;
            slot.BackHiRes = false;
            slot.RenderedLang = string.Empty;
        }

        ClearGpuTextureCache();
    }

    private CardSlot? FindSlotForCard(int cardIndex)
    {
        foreach (var slot in _slots)
        {
            if (slot.CardIndex == cardIndex)
            {
                return slot;
            }
        }

        return null;
    }

    private void ShowFallbackCard()
    {
        _fallbackHost.IsVisible = true;
        RefreshFallbackBitmap();
    }

    private void RefreshFallbackBitmap()
    {
        if (!_fallbackHost.IsVisible || ActiveCard is not { } card)
        {
            return;
        }

        _fallbackBitmap?.Dispose();
        _fallbackBitmap = _heldFlipped
            ? ContributorCardArt.RenderBackBitmap(card, _languageTag)
            : ContributorCardArt.RenderFrontBitmap(card, _languageTag);
        _fallbackImage.Source = _fallbackBitmap;
    }

    // ---- Math Helpers ----

    private static float Lerp(float a, float b, float t) => a + ((b - a) * t);

    private static float EaseOutCubic(float u)
    {
        var inv = 1f - u;
        return 1f - (inv * inv * inv);
    }

    private static float EaseInOutQuart(float u)
    {
        if (u < 0.5f)
        {
            return 8f * u * u * u * u;
        }

        var t = (-2f * u) + 2f;
        return 1f - (t * t * t * t * 0.5f);
    }

    private static Vector3 QuadBezier(Vector3 a, Vector3 b, Vector3 c, float u)
    {
        var inv = 1f - u;
        return (a * (inv * inv)) + (b * (2f * u * inv)) + (c * (u * u));
    }

    private static Vector3 RotateAroundY(Vector3 v, float angle)
    {
        var (s, c) = MathF.SinCos(angle);
        return new Vector3((v.X * c) + (v.Z * s), v.Y, (-v.X * s) + (v.Z * c));
    }

    private static Vector3 NormalizeOrFallback(Vector3 v, Vector3 fallback)
    {
        var lenSq = v.LengthSquared();
        return lenSq > 1e-8f ? v / MathF.Sqrt(lenSq) : fallback;
    }

    private static Quaternion EulerXyz(float rx, float ry, float rz) =>
        Quaternion.CreateFromAxisAngle(AxisX, rx)
        * Quaternion.CreateFromAxisAngle(Up, ry)
        * Quaternion.CreateFromAxisAngle(AxisZ, rz);

    /// <summary>Builds a right-handed quaternion whose local <c>+Z</c> points along <paramref name="forwardZ"/>
    /// and local <c>+Y</c> aligns as closely as possible with <paramref name="worldUp"/>.</summary>
    private static Quaternion QuaternionFacing(Vector3 forwardZ, Vector3 worldUp)
    {
        var nz = NormalizeOrFallback(forwardZ, AxisZ);
        var rx = Vector3.Cross(worldUp, nz);
        if (rx.LengthSquared() < 1e-6f)
        {
            rx = AxisX;
        }
        else
        {
            rx = Vector3.Normalize(rx);
        }

        var ry = Vector3.Cross(nz, rx);
        var m = new Matrix4x4(
            rx.X, rx.Y, rx.Z, 0f,
            ry.X, ry.Y, ry.Z, 0f,
            nz.X, nz.Y, nz.Z, 0f,
            0f, 0f, 0f, 1f);
        return Quaternion.Normalize(Quaternion.CreateFromRotationMatrix(m));
    }

    private static Vector3 ComputeJitter(string seed)
    {
        var h = 2166136261u;
        foreach (var ch in seed)
        {
            h ^= ch;
            h *= 16777619u;
        }

        float Next()
        {
            h ^= h >> 16;
            h *= 2246822507u;
            h ^= h >> 13;
            h *= 3266489909u;
            h ^= h >> 16;
            return ((h / 4294967296f) * 2f) - 1f;
        }

        return new Vector3(Next(), Next(), Next());
    }

    private sealed class DealState
    {
        public bool Active;
        public float T0;
        public float Side = 1f;
        public float Scale = 1f;
        public float Fov0 = 34f;
        public float Fov1 = 27f;
        public float Dist = 1.5f;
        public int Count;
        public float[] X = new float[1];
        public float[] Y = new float[1];
        public float[] Z = new float[1];
        public double[] R = new double[1];
        public float Spin;
        public float Lean = 0.5f;
        public float Land = 1.2f;
        public float End = 7.3f;
        public Vector3 Off;
        public Vector3 Right;
        public Vector3 P0;
        public Quaternion Q0 = Quaternion.Identity;
        public Vector3 A0;
        public Quaternion Qb = Quaternion.Identity;
        public Vector3 StopPos;
        public Vector3 Dir;
        public Vector3 At;
        public Vector3 Fh;
    }

    private readonly record struct TextureCacheKey(int CardIndex, bool Front, bool HiRes);

    private readonly record struct TextureCacheEntry(TextureCacheKey Key, Texture Texture);

    private sealed class CardSlot(int slotIndex, Mesh mesh, StandardMaterial frontMaterial, StandardMaterial backMaterial, StandardMaterial rimMaterial) : IDisposable
    {
        public int SlotIndex { get; } = slotIndex;
        public int CardIndex { get; set; } = -1;
        public string RenderedLang { get; set; } = string.Empty;
        public Mesh Mesh { get; } = mesh;
        public StandardMaterial FrontMaterial { get; } = frontMaterial;
        public StandardMaterial BackMaterial { get; } = backMaterial;
        public StandardMaterial RimMaterial { get; set; } = rimMaterial;
        public bool NeedsFrontUpload { get; set; } = true;
        public bool NeedsBackUpload { get; set; }
        public bool HasFrontTexture { get; set; }
        public bool HasBackTexture { get; set; }
        public bool FrontHiRes { get; set; }
        public bool BackHiRes { get; set; }
        public Vector3 Jitter;
        public Vector3 CurrentPos;
        public Quaternion CurrentRot = Quaternion.Identity;
        public float CurrentScale = 1f;

        public void Dispose()
        {
            FrontMaterial.Dispose();
            BackMaterial.Dispose();
        }
    }
}
