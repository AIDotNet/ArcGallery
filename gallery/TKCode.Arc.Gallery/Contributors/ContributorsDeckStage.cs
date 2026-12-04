using System.Numerics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using TKCode.Arc.Graphics3D;
using TKCode.Arc.Graphics3D.Rhi;
using TKCode.Arc.Gallery.Localization;
using TKCode.Arc.Gallery.Shell;
using TKCode.Arc.Motion;

namespace TKCode.Arc.Gallery.Contributors;

/// <summary>3D layout modes of the metallic contributor card deck.</summary>
public enum DeckLayoutMode
{
    /// <summary>Tight fanned metallic card-holder (default).</summary>
    Wheel,

    /// <summary>Layered flip-through stack.</summary>
    Stack,

    /// <summary>Wide symmetric arc fan.</summary>
    Fan,

    /// <summary>Orbiting 3D spiral galaxy.</summary>
    Constellation,
}

/// <summary>
/// Interactive 3D PBR metallic contributor card stage powered by <see cref="Viewport3D"/> (<see cref="TKCode.Arc.Graphics3D"/>).
/// Supports both the full multi-card deck (<see cref="DeckLayoutMode"/>, aerodynamic 240Hz dealing physics, shockwave rings,
/// additive particle burst, BVH raycast picking) and single-card hero inspection (free 360° orbit, lifted 180° flip, deal replay).
/// Falls back seamlessly to a crisp 2D metallic card view when OpenGL/WebGL is unavailable (e.g. headless tests).
/// </summary>
public sealed class ContributorsDeckStage : Panel, IDisposable
{
    private const int MaxDeckSlots = 15;
    private const int ParticleCount = 640;
    private const float FixedStep = 1f / 240f;

    private readonly bool _singleCardMode;
    private readonly Viewport3D _viewport;
    private readonly Border _fallbackHost;
    private readonly Image _fallbackImage;
    private readonly Scene _scene;
    private readonly PerspectiveCamera _camera;
    private readonly Raycaster _raycaster = new() { FirstHitOnly = true };
    private readonly RoundedCardGeometry _cardGeometry;
    private readonly CubeTexture _studioEnv;
    private readonly PointLight _accentLight;
    private readonly DirectionalLight _keyLight;
    private readonly List<CardSlot> _slots = [];
    private readonly Group _deckGroup = new();

    // Shockwave rings + particle field
    private readonly Mesh _ringA;
    private readonly Mesh _ringB;
    private readonly BasicMaterial _ringMatA;
    private readonly BasicMaterial _ringMatB;
    private readonly BufferGeometry _particleGeo;
    private readonly VertexAttribute _particlePosAttr;
    private readonly VertexAttribute _particleColorAttr;
    private readonly float[] _particlePos;
    private readonly float[] _particleCol;
    private readonly ParticleState[] _particles;
    private readonly PointsMaterial _particleMat;

    private IReadOnlyList<ContributorCard> _cards = [];
    private string _languageTag = "en-US";
    private DeckLayoutMode _mode = DeckLayoutMode.Wheel;
    private int _activeIndex;
    private float _scrollPos;
    private float _scrollVel;
    private bool _isDealt;
    private bool _isFlipped;
    private float _flipAngle;
    private float _flipTarget;
    private float _dealTime;
    private bool _dealImpactFired;
    private float _shakeIntensity;
    private float _ringProgress = 2f;
    private float _clock;
    private float _physicsRemainder;
    private float _orbitYaw;
    private float _orbitPitch;
    private float _orbitYawVel;
    private float _orbitPitchVel;
    private Vector2 _pointerNorm;
    private bool _isDragging;
    private bool _dragMoved;
    private Point _dragStart;
    private Point _dragLast;
    private int _hoveredSlot = -1;
    private float _constellationAngle;
    private bool _disposed;
    private RenderTargetBitmap? _fallbackBitmap;

    public ContributorsDeckStage(bool singleCardMode = false)
    {
        _singleCardMode = singleCardMode;
        ClipToBounds = true;
        Focusable = true;
        Background = new SolidColorBrush(Color.Parse("#07080c"));

        _cardGeometry = new RoundedCardGeometry(width: 3.4f, height: 2.14f, thickness: 0.052f, cornerRadius: 0.16f, cornerSegments: 10, bevelSize: 0.02f, bevelSegments: 3);
        _studioEnv = StudioEnvironment.Create(64);

        _scene = new Scene
        {
            Background = ColorF.FromHex(0x07080c),
            Environment = _studioEnv,
            EnvironmentIntensity = 1.65f,
        };

        _keyLight = new DirectionalLight(ColorF.FromHex(0xfff1dc), 2.5f) { Position = new Vector3(2.8f, 4.2f, 5.2f) };
        var rimLight = new DirectionalLight(ColorF.FromHex(0x9bc4ff), 1.45f) { Position = new Vector3(-4.2f, 2.0f, -3.0f) };
        var warmBack = new DirectionalLight(ColorF.FromHex(0xffc985), 1.15f) { Position = new Vector3(3.0f, -1.6f, -3.6f) };
        _accentLight = new PointLight(ColorF.FromHex(0xf3c677), 1.9f, distance: 16f, decay: 1.5f) { Position = new Vector3(1.6f, 1.8f, 4.4f) };

        _scene.Add(
            _deckGroup,
            _keyLight,
            rimLight,
            warmBack,
            _accentLight,
            new AmbientLight(ColorF.FromHex(0xd8deeb), 0.35f),
            new HemisphereLight(ColorF.FromHex(0xd6e2ff), ColorF.FromHex(0x1f1914), 0.55f));

        // Dual additive shockwave rings for aerodynamic deal impact
        var ringGeo = new TorusGeometry(radius: 1.0f, tube: 0.022f, radialSegments: 10, tubularSegments: 64);
        _ringMatA = new BasicMaterial
        {
            Color = ColorF.FromHex(0xf6cf88),
            Transparent = true,
            Opacity = 0f,
            Blending = BlendMode.Additive,
            DepthWrite = false,
            ToneMapped = false,
        };
        _ringMatB = new BasicMaterial
        {
            Color = ColorF.FromHex(0x92c5ff),
            Transparent = true,
            Opacity = 0f,
            Blending = BlendMode.Additive,
            DepthWrite = false,
            ToneMapped = false,
        };
        _ringA = new Mesh(ringGeo, _ringMatA) { Visible = false };
        _ringB = new Mesh(ringGeo, _ringMatB) { Visible = false };
        _scene.Add(_ringA, _ringB);

        // Ambient starfield + aerodynamic dealing particle burst
        _particlePos = new float[ParticleCount * 3];
        _particleCol = new float[ParticleCount * 3];
        _particles = new ParticleState[ParticleCount];
        InitParticles();
        _particlePosAttr = VertexAttribute.Float(_particlePos, 3);
        _particlePosAttr.Dynamic = true;
        _particleColorAttr = VertexAttribute.Float(_particleCol, 3);
        _particleColorAttr.Dynamic = true;
        _particleGeo = new BufferGeometry { Name = "deckParticles" };
        _particleGeo.SetAttribute(BufferGeometry.Position, _particlePosAttr);
        _particleGeo.SetAttribute(BufferGeometry.Color, _particleColorAttr);
        _particleMat = new PointsMaterial
        {
            Color = ColorF.White,
            Size = 0.030f,
            SizeAttenuation = true,
            Round = true,
            VertexColors = true,
            Transparent = true,
            Opacity = 0.58f,
            Blending = BlendMode.Additive,
            DepthWrite = false,
            ToneMapped = false,
        };
        var points = new TKCode.Arc.Graphics3D.Points(_particleGeo, _particleMat) { FrustumCulled = false };
        _scene.Add(points);

        _camera = new PerspectiveCamera(38f, 16f / 9f, 0.1f, 80f) { Position = new Vector3(0f, 0.15f, singleCardMode ? 4.55f : 5.75f) };
        _camera.LookAt(Vector3.Zero);

        _viewport = new Viewport3D
        {
            Scene = _scene,
            Camera = _camera,
            ToneMapping = ToneMapping.AcesFilmic,
            Exposure = 1.08,
            Shadows = false,
            Samples = GalleryHost.IsWeb ? 2 : 4,
            MaxRenderScale = GalleryHost.IsWeb ? 1.25 : 2.0,
            RenderMode = Viewport3DRenderMode.OnDemand,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch,
        };
        if (!GalleryHost.IsWeb)
        {
            _viewport.PostProcessing.Bloom.Enabled = true;
            _viewport.PostProcessing.Bloom.Threshold = 0.94f;
            _viewport.PostProcessing.Bloom.Strength = 0.24f;
            _viewport.PostProcessing.Bloom.Radius = 0.55f;
        }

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
                _viewport.RequestRender();
            }
        });

        AttachedToVisualTree += OnAttached;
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

            _mode = value;
            if (_isDealt && !_singleCardMode)
            {
                ReturnToDeck();
            }

            LayoutModeChanged?.Invoke(value);
            _viewport.RequestRender();
        }
    }

    public bool IsDealt => _isDealt;

    public bool IsFlipped => _isFlipped;

    public int ActiveIndex => _activeIndex;

    public ContributorCard? ActiveCard => _cards.Count > 0 ? _cards[Math.Clamp(_activeIndex, 0, _cards.Count - 1)] : null;

    public Viewport3D Viewport => _viewport;

    public event Action<ContributorCard>? ActiveCardChanged;
    public event Action<bool>? DealStateChanged;
    public event Action<bool>? FlipStateChanged;
    public event Action<DeckLayoutMode>? LayoutModeChanged;

    /// <summary>Loads cards into the 3D stage and prepares slot meshes.</summary>
    public void SetCards(IReadOnlyList<ContributorCard> cards, int initialIndex = 0)
    {
        _cards = cards;
        _activeIndex = cards.Count == 0 ? 0 : Math.Clamp(initialIndex, 0, cards.Count - 1);
        _scrollPos = _activeIndex;
        _scrollVel = 0f;
        _isDealt = _singleCardMode;
        _isFlipped = false;
        _flipAngle = 0f;
        _flipTarget = 0f;
        _orbitYaw = _singleCardMode ? 0.16f : 0f;
        _orbitPitch = _singleCardMode ? -0.06f : 0f;

        RebuildSlots();
        UpdateAccentLight();
        RefreshFallbackBitmap();
        if (ActiveCard is { } current)
        {
            ActiveCardChanged?.Invoke(current);
        }

        _viewport.RequestRender();
    }

    /// <summary>Selects a specific contributor card by index.</summary>
    public void SelectIndex(int index)
    {
        if (_cards.Count == 0)
        {
            return;
        }

        var clamped = Math.Clamp(index, 0, _cards.Count - 1);
        if (clamped == _activeIndex)
        {
            return;
        }

        _activeIndex = clamped;
        if (_isDealt && !_singleCardMode)
        {
            _isFlipped = false;
            _flipTarget = 0f;
            _orbitYaw = 0f;
            _orbitPitch = 0f;
        }

        SyncSlotAssignments();
        UpdateAccentLight();
        RefreshFallbackBitmap();
        if (ActiveCard is { } current)
        {
            ActiveCardChanged?.Invoke(current);
        }

        _viewport.RequestRender();
    }

    /// <summary>Moves selection forward or backward by <paramref name="delta"/> cards.</summary>
    public void Step(int delta)
    {
        if (_cards.Count == 0)
        {
            return;
        }

        var next = (_activeIndex + delta) % _cards.Count;
        if (next < 0)
        {
            next += _cards.Count;
        }

        SelectIndex(next);
    }

    /// <summary>Launches the aerodynamic card-dealing animation (<c>发牌</c>).</summary>
    public void DealOut()
    {
        if (_cards.Count == 0)
        {
            return;
        }

        _isDealt = true;
        _isFlipped = false;
        _flipTarget = 0f;
        _flipAngle = 0f;
        _dealTime = 0f;
        _dealImpactFired = false;
        _orbitYaw = 0f;
        _orbitPitch = 0f;
        _orbitYawVel = 0f;
        _orbitPitchVel = 0f;
        _ringProgress = 2f;

        var activeSlot = FindSlotForCard(_activeIndex);
        if (activeSlot is not null)
        {
            activeSlot.DealStartPos = _singleCardMode ? new Vector3(-2.6f, -1.5f, -3.4f) : activeSlot.CurrentPos;
            activeSlot.DealStartRot = _singleCardMode ? new Vector3(0.45f, -1.2f, 0.35f) : activeSlot.CurrentRot;
        }

        DealStateChanged?.Invoke(true);
        FlipStateChanged?.Invoke(false);
        RefreshFallbackBitmap();
        _viewport.RequestRender();
    }

    /// <summary>Returns a dealt card back into the deck.</summary>
    public void ReturnToDeck()
    {
        if (_singleCardMode || !_isDealt)
        {
            return;
        }

        _isDealt = false;
        _isFlipped = false;
        _flipTarget = 0f;
        _orbitYaw = 0f;
        _orbitPitch = 0f;
        DealStateChanged?.Invoke(false);
        FlipStateChanged?.Invoke(false);
        RefreshFallbackBitmap();
        _viewport.RequestRender();
    }

    /// <summary>Toggles between front and back faces with a lifted 180° 3D flip.</summary>
    public void ToggleFlip()
    {
        if (!_isDealt && !_singleCardMode)
        {
            DealOut();
        }

        _isFlipped = !_isFlipped;
        _flipTarget = _isFlipped ? MathF.PI : 0f;
        FlipStateChanged?.Invoke(_isFlipped);
        RefreshFallbackBitmap();
        _viewport.RequestRender();
    }

    private async void OnAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        _languageTag = GalleryText.CurrentLanguage;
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
            _viewport.RequestRender();
        }
    }

    // ---- Pointer & Keyboard Interaction ----

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        Focus(NavigationMethod.Pointer);
        var pt = e.GetPosition(this);
        _isDragging = true;
        _dragMoved = false;
        _dragStart = pt;
        _dragLast = pt;
        e.Pointer.Capture(this);
        e.Handled = true;
        _viewport.RequestRender();
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        var pt = e.GetPosition(this);
        if (Bounds.Width > 1 && Bounds.Height > 1)
        {
            _pointerNorm = new Vector2(
                (float)(((pt.X / Bounds.Width) * 2.0) - 1.0),
                (float)(1.0 - ((pt.Y / Bounds.Height) * 2.0)));
        }

        if (_isDragging)
        {
            var dx = (float)(pt.X - _dragLast.X);
            var dy = (float)(pt.Y - _dragLast.Y);
            _dragLast = pt;
            if (Math.Abs(pt.X - _dragStart.X) > 6 || Math.Abs(pt.Y - _dragStart.Y) > 6)
            {
                _dragMoved = true;
            }

            if (_isDealt || _singleCardMode)
            {
                _orbitYawVel += dx * 0.011f;
                _orbitPitchVel += dy * 0.008f;
            }
            else if (_mode == DeckLayoutMode.Constellation)
            {
                _constellationAngle += dx * 0.007f;
            }
            else
            {
                _scrollVel -= dx * 0.0045f;
            }

            _viewport.RequestRender();
        }
        else if (!_isDealt && !_singleCardMode && Bounds.Width > 1 && Bounds.Height > 1)
        {
            var hit = PickCardSlot((float)pt.X, (float)pt.Y);
            if (hit != _hoveredSlot)
            {
                _hoveredSlot = hit;
                Cursor = hit >= 0 ? new Cursor(StandardCursorType.Hand) : Cursor.Default;
                _viewport.RequestRender();
            }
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

        if (!_dragMoved)
        {
            HandleTap((float)pt.X, (float)pt.Y);
        }

        _viewport.RequestRender();
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (_singleCardMode || _cards.Count <= 1)
        {
            return;
        }

        if (_isDealt)
        {
            return;
        }

        var delta = (float)(Math.Abs(e.Delta.Y) >= Math.Abs(e.Delta.X) ? -e.Delta.Y : -e.Delta.X);
        if (MathF.Abs(delta) > 0.01f)
        {
            _scrollVel += delta * 0.42f;
            e.Handled = true;
            _viewport.RequestRender();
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
            case Key.Left or Key.Up when !_singleCardMode:
                Step(-1);
                e.Handled = true;
                break;
            case Key.Right or Key.Down when !_singleCardMode:
                Step(1);
                e.Handled = true;
                break;
            case Key.Space or Key.Enter:
                if (_isDealt)
                {
                    ToggleFlip();
                }
                else
                {
                    DealOut();
                }

                e.Handled = true;
                break;
            case Key.F:
                ToggleFlip();
                e.Handled = true;
                break;
            case Key.Escape when _isDealt && !_singleCardMode:
                ReturnToDeck();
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
        if (_isDealt)
        {
            if (hitSlot >= 0 && _slots[hitSlot].CardIndex == _activeIndex)
            {
                ToggleFlip();
            }
            else if (hitSlot < 0)
            {
                ReturnToDeck();
            }

            return;
        }

        if (hitSlot >= 0)
        {
            var cardIndex = _slots[hitSlot].CardIndex;
            if (cardIndex == _activeIndex)
            {
                DealOut();
            }
            else
            {
                SelectIndex(cardIndex);
            }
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

    // ---- 3D Physics & Frame Update ----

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

        // Progressively upload up to 2 high-res card textures per frame so first paint is instant
        var uploadedMore = UploadPendingTextures(maxPerFrame: 2);

        // Fixed 240Hz aerodynamic sub-stepped simulation
        var reducedMotion = ArcMotion.GetLevel(this) != ArcMotionLevel.Full;
        _physicsRemainder += dt;
        var steps = 0;
        while (_physicsRemainder >= FixedStep && steps < 8)
        {
            StepPhysics(FixedStep, reducedMotion);
            _physicsRemainder -= FixedStep;
            steps++;
        }

        // Update card transforms, particles, shockwave rings and dynamic studio lighting
        var stillMoving = ApplyTransforms(dt, reducedMotion);
        UpdateParticlesAndRings(dt, reducedMotion);
        UpdateCameraAndLights(dt, reducedMotion);

        if (uploadedMore || stillMoving || _isDealt || _mode == DeckLayoutMode.Constellation || _ringProgress < 1.3f || _isDragging || !reducedMotion)
        {
            e.RequestNextFrame = true;
        }
    }

    private void StepPhysics(float h, bool reducedMotion)
    {
        if (!_singleCardMode && !_isDealt && _cards.Count > 1)
        {
            // Scroll spring toward active index when idle, or coast with velocity when flicked
            if (MathF.Abs(_scrollVel) > 0.002f)
            {
                _scrollPos += _scrollVel * h * 60f * 0.14f;
                _scrollVel *= MathF.Exp(-6.8f * h);

                var max = _cards.Count - 1;
                if (_scrollPos < 0f)
                {
                    _scrollPos = 0f;
                    _scrollVel = 0f;
                }
                else if (_scrollPos > max)
                {
                    _scrollPos = max;
                    _scrollVel = 0f;
                }

                var nearest = Math.Clamp((int)MathF.Round(_scrollPos), 0, max);
                if (nearest != _activeIndex)
                {
                    _activeIndex = nearest;
                    SyncSlotAssignments();
                    UpdateAccentLight();
                    if (ActiveCard is { } current)
                    {
                        ActiveCardChanged?.Invoke(current);
                    }
                }
            }
            else
            {
                var diff = _activeIndex - _scrollPos;
                _scrollPos += diff * MathF.Min(1f, h * 14f);
            }
        }

        if (_mode == DeckLayoutMode.Constellation && !_isDealt && !_isDragging && !reducedMotion)
        {
            _constellationAngle += h * 0.14f;
        }

        // Hero orbit inertia
        if (_isDealt || _singleCardMode)
        {
            _orbitYaw += _orbitYawVel * h * 60f;
            _orbitPitch = Math.Clamp(_orbitPitch + (_orbitPitchVel * h * 60f), -0.82f, 0.82f);
            _orbitYawVel *= MathF.Exp(-7.5f * h);
            _orbitPitchVel *= MathF.Exp(-8.5f * h);
        }

        // Lifted 180° flip spring
        var flipDiff = _flipTarget - _flipAngle;
        _flipAngle += flipDiff * MathF.Min(1f, h * (reducedMotion ? 26f : 11.5f));

        // Aerodynamic deal timeline
        if (_isDealt)
        {
            _dealTime += h;
            if (!_dealImpactFired && _dealTime >= (reducedMotion ? 0.08f : 0.44f))
            {
                _dealImpactFired = true;
                if (!reducedMotion)
                {
                    _shakeIntensity = 0.065f;
                    _ringProgress = 0f;
                    TriggerParticleBurst();
                }
            }
        }

        if (_shakeIntensity > 0.0005f)
        {
            _shakeIntensity *= MathF.Exp(-11f * h);
        }
        else
        {
            _shakeIntensity = 0f;
        }
    }

    private bool ApplyTransforms(float dt, bool reducedMotion)
    {
        var moving = false;
        var lerpK = 1f - MathF.Exp(-(reducedMotion ? 24f : 10.5f) * dt);

        foreach (var slot in _slots)
        {
            var isHero = (_isDealt || _singleCardMode) && slot.CardIndex == _activeIndex;
            Vector3 targetPos;
            Vector3 targetRot;
            float targetScale;

            if (isHero)
            {
                var dealDuration = reducedMotion ? 0.18f : 0.72f;
                var u = Math.Clamp(_dealTime / dealDuration, 0f, 1f);
                var hoverLift = MathF.Sin(_flipAngle) * 0.55f;
                var floatY = reducedMotion ? 0f : MathF.Sin(_clock * 1.8f) * 0.045f;
                var tiltY = _isDragging ? 0f : _pointerNorm.X * 0.14f;
                var tiltX = _isDragging ? 0f : -_pointerNorm.Y * 0.10f;

                var endPos = new Vector3(0f, floatY + (MathF.Abs(MathF.Sin(_flipAngle)) * 0.08f), (_singleCardMode ? 0.2f : 1.05f) + hoverLift);
                var endRot = new Vector3(_orbitPitch + tiltX, _orbitYaw + _flipAngle + tiltY, 0f);

                if (u < 1f)
                {
                    // Aerodynamic cubic Bézier swoop with 360° celebratory twist & bank
                    var e = EaseOutQuint(u);
                    var p0 = slot.DealStartPos;
                    var p1 = new Vector3(p0.X - 0.8f, p0.Y + 1.55f, p0.Z + 1.35f);
                    var p2 = new Vector3(0.42f, 0.45f, endPos.Z + 0.95f);
                    targetPos = CubicBezier(p0, p1, p2, endPos, e);
                    var spinY = (1f - e) * MathF.PI * 2f;
                    var bankZ = MathF.Sin(u * MathF.PI) * -0.28f;
                    var pitchX = MathF.Sin(u * MathF.PI) * 0.24f;
                    targetRot = Vector3.Lerp(slot.DealStartRot, endRot, e) + new Vector3(pitchX, spinY, bankZ);
                    targetScale = 0.96f + (0.12f * e);
                    slot.CurrentPos = targetPos;
                    slot.CurrentRot = targetRot;
                    slot.CurrentScale = targetScale;
                    moving = true;
                }
                else
                {
                    targetPos = endPos;
                    targetRot = endRot;
                    targetScale = _singleCardMode ? 1.04f : 1.08f;
                    slot.CurrentPos = Vector3.Lerp(slot.CurrentPos, targetPos, lerpK);
                    slot.CurrentRot = Vector3.Lerp(slot.CurrentRot, targetRot, lerpK);
                    slot.CurrentScale = float.Lerp(slot.CurrentScale, targetScale, lerpK);
                }
            }
            else
            {
                ComputeDeckPose(slot, out targetPos, out targetRot, out targetScale);
                if (_isDealt && !_singleCardMode)
                {
                    // Softly push non-dealt cards back into the shadow of the studio
                    targetPos += new Vector3(0f, -0.35f, -2.2f);
                    targetScale *= 0.88f;
                }

                if (Vector3.DistanceSquared(slot.CurrentPos, targetPos) > 1e-5f || Vector3.DistanceSquared(slot.CurrentRot, targetRot) > 1e-5f)
                {
                    moving = true;
                }

                slot.CurrentPos = Vector3.Lerp(slot.CurrentPos, targetPos, lerpK);
                slot.CurrentRot = Vector3.Lerp(slot.CurrentRot, targetRot, lerpK);
                slot.CurrentScale = float.Lerp(slot.CurrentScale, targetScale, lerpK);
            }

            slot.Mesh.Position = slot.CurrentPos;
            slot.Mesh.EulerAngles = slot.CurrentRot;
            slot.Mesh.Scale = new Vector3(slot.CurrentScale);
        }

        return moving;
    }

    private void ComputeDeckPose(CardSlot slot, out Vector3 pos, out Vector3 rot, out float scale)
    {
        var rel = slot.CardIndex - _scrollPos;
        var hovered = !_isDealt && slot.SlotIndex == _hoveredSlot;
        var hoverLift = hovered ? 0.16f : 0f;
        var breath = MathF.Sin((_clock * 1.4f) + (slot.CardIndex * 0.45f)) * 0.015f;

        switch (_mode)
        {
            case DeckLayoutMode.Wheel:
            {
                // Sleek tight card-holder ("卡夹"): active card sits prominently up front, behind cards cascade along a tight metallic fan
                var depth = MathF.Max(0f, rel);
                var past = MathF.Min(0f, rel);
                if (rel < -0.5f)
                {
                    // Cards already flipped past slide softly to the left-back
                    pos = new Vector3(-2.6f + (past * 0.45f), 0.05f + (past * 0.08f), -1.6f + (past * 0.35f));
                    rot = new Vector3(0.05f, 0.58f, 0.08f);
                    scale = 0.84f;
                }
                else
                {
                    var x = (depth * 0.13f) + (_pointerNorm.X * 0.04f);
                    var y = (-depth * 0.032f) + breath + hoverLift;
                    var z = (-depth * 0.13f) + (hovered ? 0.12f : 0f);
                    var yaw = -0.22f - (depth * 0.048f) + (_pointerNorm.X * 0.08f);
                    var pitch = 0.05f - (_pointerNorm.Y * 0.05f);
                    var roll = -depth * 0.032f;
                    pos = new Vector3(x, y, z);
                    rot = new Vector3(pitch, yaw, roll);
                    scale = MathF.Max(0.84f, 1.0f - (depth * 0.016f));
                }

                break;
            }

            case DeckLayoutMode.Stack:
            {
                if (rel < -0.35f)
                {
                    pos = new Vector3(-3.4f + (rel * 0.4f), -0.2f, -1.8f + (rel * 0.3f));
                    rot = new Vector3(0.12f, 0.85f, 0.12f);
                    scale = 0.86f;
                }
                else
                {
                    var d = MathF.Max(0f, rel);
                    pos = new Vector3(0f, (-d * 0.085f) + breath + hoverLift, (-d * 0.24f) + (hovered ? 0.12f : 0f));
                    rot = new Vector3(-0.04f - (_pointerNorm.Y * 0.06f), (_pointerNorm.X * 0.10f) - (d * 0.02f), 0f);
                    scale = MathF.Max(0.80f, 1.0f - (d * 0.028f));
                }

                break;
            }

            case DeckLayoutMode.Fan:
            {
                var clamped = Math.Clamp(rel, -5.5f, 5.5f);
                var angle = clamped * 0.18f;
                var radius = 5.4f;
                var x = MathF.Sin(angle) * radius * 0.72f;
                var y = ((MathF.Cos(angle) - 1f) * radius * 0.34f) + hoverLift + breath;
                var z = (-MathF.Abs(clamped) * 0.26f) + (hovered ? 0.28f : 0f);
                pos = new Vector3(x, y, z);
                rot = new Vector3(-0.03f - (_pointerNorm.Y * 0.05f), (-angle * 0.55f) + (_pointerNorm.X * 0.06f), -angle * 0.45f);
                scale = MathF.Max(0.76f, 0.96f - (MathF.Abs(clamped) * 0.03f));
                break;
            }

            default:
            {
                // Constellation ("星河"): 3D spiral galaxy orbiting smoothly in space
                var count = Math.Max(1, _slots.Count);
                var theta = _constellationAngle + (slot.SlotIndex * (MathF.PI * 2f / count));
                var radius = 3.55f + (MathF.Sin(slot.SlotIndex * 1.7f) * 0.65f);
                var y = (MathF.Sin((slot.SlotIndex * 1.15f) + (_clock * 0.7f)) * 1.05f) + hoverLift;
                var x = MathF.Sin(theta) * radius;
                var z = (MathF.Cos(theta) * radius) - 2.6f;
                pos = new Vector3(x, y, z);
                rot = new Vector3(MathF.Sin(theta) * 0.12f, theta * 0.65f, MathF.Cos(theta) * 0.08f);
                scale = slot.CardIndex == _activeIndex ? 0.92f : 0.74f;
                break;
            }
        }
    }

    private void UpdateCameraAndLights(float dt, bool reducedMotion)
    {
        var targetZ = _singleCardMode
            ? 4.45f
            : _isDealt
                ? 4.65f
                : _mode switch
                {
                    DeckLayoutMode.Fan => 6.7f,
                    DeckLayoutMode.Constellation => 7.4f,
                    _ => 5.55f,
                };

        var shakeX = _shakeIntensity > 0f ? MathF.Sin(_clock * 68f) * _shakeIntensity : 0f;
        var shakeY = _shakeIntensity > 0f ? MathF.Cos(_clock * 54f) * _shakeIntensity * 0.7f : 0f;
        var desiredCam = new Vector3((_pointerNorm.X * 0.16f) + shakeX, 0.10f + (_pointerNorm.Y * 0.10f) + shakeY, targetZ);
        var k = 1f - MathF.Exp(-7.5f * dt);
        _camera.Position = Vector3.Lerp(_camera.Position, desiredCam, k);
        _camera.LookAt(Vector3.Zero);

        // Moving studio accent light catches metallic micro-grain as pointer moves
        _accentLight.Position = new Vector3((_pointerNorm.X * 2.8f) + 1.4f + (MathF.Sin(_clock * 0.7f) * 0.5f), (_pointerNorm.Y * 1.6f) + 1.7f, 4.4f);
        var pulse = _ringProgress < 1f ? 2.6f * (1f - _ringProgress) : 0f;
        _accentLight.Intensity = 1.9f + pulse;

        if (!reducedMotion)
        {
            _scene.EnvironmentRotation = (_pointerNorm.X * 0.18f) + (MathF.Sin(_clock * 0.35f) * 0.06f);
        }
    }

    private void UpdateParticlesAndRings(float dt, bool reducedMotion)
    {
        // Shockwave rings
        if (_ringProgress < 1.35f)
        {
            _ringProgress += dt * 1.65f;
            var a = Math.Clamp(_ringProgress, 0f, 1f);
            var b = Math.Clamp((_ringProgress - 0.14f) / 0.95f, 0f, 1f);

            _ringA.Visible = a < 1f;
            _ringA.Position = new Vector3(0f, 0f, _singleCardMode ? -0.15f : 0.7f);
            _ringA.Scale = new Vector3(0.45f + (EaseOutCubic(a) * 3.4f));
            _ringMatA.Opacity = (1f - a) * (1f - a) * 0.75f;

            _ringB.Visible = b > 0f && b < 1f;
            _ringB.Position = new Vector3(0f, 0f, _singleCardMode ? -0.25f : 0.55f);
            _ringB.Scale = new Vector3(0.35f + (EaseOutCubic(b) * 4.3f));
            _ringMatB.Opacity = (1f - b) * (1f - b) * 0.50f;
        }
        else if (_ringA.Visible || _ringB.Visible)
        {
            _ringA.Visible = false;
            _ringB.Visible = false;
        }

        if (reducedMotion)
        {
            return;
        }

        for (var i = 0; i < ParticleCount; i++)
        {
            ref var p = ref _particles[i];
            if (p.BurstLife > 0f)
            {
                p.BurstLife = MathF.Max(0f, p.BurstLife - dt);
                p.Position += p.Velocity * dt;
                p.Velocity *= MathF.Exp(-2.4f * dt);
                p.Velocity.Y -= 0.18f * dt;
                var fade = Math.Clamp(p.BurstLife / 1.4f, 0f, 1f);
                _particleCol[i * 3] = p.Color.X * fade;
                _particleCol[(i * 3) + 1] = p.Color.Y * fade;
                _particleCol[(i * 3) + 2] = p.Color.Z * fade;
            }
            else
            {
                // Whisper-subtle deep-vault micro-stardust strictly behind the cards
                p.Phase += dt * p.DriftSpeed;
                p.Position.X = p.Home.X + (MathF.Sin(p.Phase) * 0.22f);
                p.Position.Y = p.Home.Y + (MathF.Cos(p.Phase * 0.8f) * 0.18f);
                p.Position.Z = p.Home.Z + (MathF.Sin(p.Phase * 0.6f) * 0.16f);
                var baseGlow = _singleCardMode ? 0.10f : 0.14f;
                var shimmer = baseGlow + (0.11f * MathF.Sin((p.Phase * 1.9f) + i));
                _particleCol[i * 3] = p.Color.X * shimmer;
                _particleCol[(i * 3) + 1] = p.Color.Y * shimmer;
                _particleCol[(i * 3) + 2] = p.Color.Z * shimmer;
            }

            _particlePos[i * 3] = p.Position.X;
            _particlePos[(i * 3) + 1] = p.Position.Y;
            _particlePos[(i * 3) + 2] = p.Position.Z;
        }

        _particlePosAttr.NeedsUpdate();
        _particleColorAttr.NeedsUpdate();
    }

    private void InitParticles()
    {
        var rng = new Random(20261204);
        for (var i = 0; i < ParticleCount; i++)
        {
            var angle = (float)(rng.NextDouble() * Math.PI * 2.0);
            var radius = 2.6f + ((float)rng.NextDouble() * 6.8f);
            var home = new Vector3(
                MathF.Cos(angle) * radius,
                ((float)rng.NextDouble() - 0.5f) * 6.2f,
                -3.6f - ((float)rng.NextDouble() * 7.8f));
            var warm = rng.NextDouble() > 0.35;
            var color = warm ? new Vector3(0.96f, 0.78f, 0.48f) : new Vector3(0.58f, 0.78f, 1.0f);
            _particles[i] = new ParticleState
            {
                Home = home,
                Position = home,
                Color = color,
                Phase = (float)(rng.NextDouble() * Math.PI * 2.0),
                DriftSpeed = 0.35f + ((float)rng.NextDouble() * 0.55f),
            };
            _particlePos[i * 3] = home.X;
            _particlePos[(i * 3) + 1] = home.Y;
            _particlePos[(i * 3) + 2] = home.Z;
            _particleCol[i * 3] = color.X * 0.14f;
            _particleCol[(i * 3) + 1] = color.Y * 0.14f;
            _particleCol[(i * 3) + 2] = color.Z * 0.14f;
        }
    }

    private void TriggerParticleBurst()
    {
        var palette = ActiveCard is { } c ? ContributorCardArt.PaletteFor(c.Tier) : ContributorCardArt.PaletteFor(ContributorTier.Obsidian);
        var burstColor = palette.RimColor3D.ToVector3();
        var rng = new Random(unchecked(Environment.TickCount ^ _activeIndex));
        var count = Math.Min(360, ParticleCount);
        var origin = new Vector3(0f, 0f, _singleCardMode ? 0.1f : 0.9f);

        for (var i = 0; i < count; i++)
        {
            var theta = (float)(rng.NextDouble() * Math.PI * 2.0);
            var speed = 1.6f + ((float)rng.NextDouble() * 4.4f);
            var lift = ((float)rng.NextDouble() - 0.42f) * 2.6f;
            var zKick = ((float)rng.NextDouble() - 0.5f) * 2.4f;
            ref var p = ref _particles[i];
            p.Position = origin + new Vector3(MathF.Cos(theta) * 0.45f, MathF.Sin(theta) * 0.3f, 0f);
            p.Velocity = new Vector3(MathF.Cos(theta) * speed, (MathF.Sin(theta) * speed * 0.65f) + lift, zKick);
            p.Color = Vector3.Lerp(burstColor, new Vector3(1f, 0.94f, 0.82f), (float)rng.NextDouble() * 0.45f);
            p.BurstLife = 0.85f + ((float)rng.NextDouble() * 0.75f);
        }
    }

    // ---- Slot Management & Lazy Texture Streaming ----

    private void RebuildSlots()
    {
        foreach (var s in _slots)
        {
            s.Dispose();
        }

        _slots.Clear();
        _deckGroup.Clear();

        if (_cards.Count == 0)
        {
            return;
        }

        var slotCount = _singleCardMode ? 1 : Math.Min(_cards.Count, MaxDeckSlots);
        for (var i = 0; i < slotCount; i++)
        {
            var frontMat = new PhysicalMaterial { Clearcoat = 0.48f, ClearcoatRoughness = 0.16f, Anisotropy = 0.52f, IridescenceIor = 1.38f, IridescenceThicknessRange = new Vector2(180f, 440f), EnvMapIntensity = 1.55f };
            var backMat = new PhysicalMaterial { Clearcoat = 0.34f, ClearcoatRoughness = 0.22f, Anisotropy = 0.42f, IridescenceIor = 1.34f, IridescenceThicknessRange = new Vector2(160f, 360f), EnvMapIntensity = 1.35f };
            var rimMat = new PhysicalMaterial { Metalness = 0.94f, Roughness = 0.16f, Clearcoat = 0.65f, EnvMapIntensity = 1.85f };
            var mesh = new Mesh(_cardGeometry, frontMat)
            {
                Materials = [frontMat, backMat, rimMat],
                Tag = i,
            };
            _deckGroup.Add(mesh);
            _slots.Add(new CardSlot(i, mesh, frontMat, backMat, rimMat));
        }

        SyncSlotAssignments();

        // Snap initial positions immediately so there is no awkward fly-in from origin on page open.
        foreach (var slot in _slots)
        {
            if (_singleCardMode)
            {
                slot.CurrentPos = new Vector3(0f, 0f, 0.2f);
                slot.CurrentRot = new Vector3(_orbitPitch, _orbitYaw, 0f);
                slot.CurrentScale = 1.04f;
            }
            else
            {
                ComputeDeckPose(slot, out slot.CurrentPos, out slot.CurrentRot, out slot.CurrentScale);
            }

            slot.Mesh.Position = slot.CurrentPos;
            slot.Mesh.EulerAngles = slot.CurrentRot;
            slot.Mesh.Scale = new Vector3(slot.CurrentScale);
        }
    }

    private void SyncSlotAssignments()
    {
        if (_cards.Count == 0 || _slots.Count == 0)
        {
            return;
        }

        if (_singleCardMode)
        {
            AssignSlot(_slots[0], _activeIndex);
            return;
        }

        var window = _slots.Count;
        var half = window / 2;
        var start = Math.Clamp(_activeIndex - half, 0, Math.Max(0, _cards.Count - window));

        for (var i = 0; i < _slots.Count; i++)
        {
            AssignSlot(_slots[i], start + i);
        }
    }

    private void AssignSlot(CardSlot slot, int cardIndex)
    {
        var card = _cards[cardIndex];
        var changed = slot.CardIndex != cardIndex || !string.Equals(slot.RenderedLang, _languageTag, StringComparison.Ordinal);
        slot.CardIndex = cardIndex;
        if (!changed)
        {
            return;
        }

        var palette = ContributorCardArt.PaletteFor(card.Tier);
        slot.FrontMaterial.Color = ColorF.White;
        slot.FrontMaterial.Metalness = palette.Metalness;
        slot.FrontMaterial.Roughness = palette.Roughness;
        slot.FrontMaterial.Iridescence = palette.Iridescence;

        slot.BackMaterial.Color = ColorF.White;
        slot.BackMaterial.Metalness = palette.Metalness * 0.9f;
        slot.BackMaterial.Roughness = palette.Roughness + 0.04f;
        slot.BackMaterial.Iridescence = palette.Iridescence * 0.55f;

        slot.RimMaterial.Color = palette.RimColor3D;
        slot.NeedsTextureUpload = true;
    }

    private bool UploadPendingTextures(int maxPerFrame)
    {
        var uploaded = 0;
        // Prioritize the active card and its immediate neighbors first.
        CardSlot? next;
        while (uploaded < maxPerFrame && (next = FindClosestPendingSlot()) is not null)
        {
            var card = _cards[next.CardIndex];
            var frontImg = ContributorCardArt.GetCardTextureImage(card, front: true, _languageTag);
            var backImg = ContributorCardArt.GetCardTextureImage(card, front: false, _languageTag);

            if (next.FrontTexture is null)
            {
                next.FrontTexture = new Texture(frontImg, TextureColorSpace.Srgb) { Anisotropy = 4f, WrapU = TextureWrap.ClampToEdge, WrapV = TextureWrap.ClampToEdge };
                next.FrontMaterial.Map = next.FrontTexture;
            }
            else
            {
                next.FrontTexture.Image = frontImg;
            }

            if (next.BackTexture is null)
            {
                next.BackTexture = new Texture(backImg, TextureColorSpace.Srgb) { Anisotropy = 4f, WrapU = TextureWrap.ClampToEdge, WrapV = TextureWrap.ClampToEdge };
                next.BackMaterial.Map = next.BackTexture;
            }
            else
            {
                next.BackTexture.Image = backImg;
            }

            next.RenderedLang = _languageTag;
            next.NeedsTextureUpload = false;
            uploaded++;
        }

        return FindClosestPendingSlot() is not null;
    }

    private CardSlot? FindClosestPendingSlot()
    {
        CardSlot? best = null;
        var bestDist = int.MaxValue;
        foreach (var slot in _slots)
        {
            if (!slot.NeedsTextureUpload)
            {
                continue;
            }

            var d = Math.Abs(slot.CardIndex - _activeIndex);
            if (d < bestDist)
            {
                bestDist = d;
                best = slot;
            }
        }

        return best;
    }

    private void InvalidateAllSlotTextures()
    {
        foreach (var slot in _slots)
        {
            slot.NeedsTextureUpload = true;
        }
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

    private void UpdateAccentLight()
    {
        if (ActiveCard is { } card)
        {
            var p = ContributorCardArt.PaletteFor(card.Tier);
            _accentLight.Color = p.RimColor3D;
            _ringMatA.Color = p.RimColor3D;
        }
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

        try
        {
            var next = _isFlipped
                ? ContributorCardArt.RenderBackBitmap(card, _languageTag)
                : ContributorCardArt.RenderFrontBitmap(card, _languageTag);
            _fallbackImage.Source = next;
            _fallbackBitmap?.Dispose();
            _fallbackBitmap = next;
        }
        catch (Exception)
        {
            // Headless environments without Skia drawing may skip bitmap allocation cleanly.
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        foreach (var s in _slots)
        {
            s.Dispose();
        }

        _slots.Clear();
        _cardGeometry.Dispose();
        _studioEnv.Dispose();
        _ringA.Geometry.Dispose();
        _ringMatA.Dispose();
        _ringMatB.Dispose();
        _particleGeo.Dispose();
        _particleMat.Dispose();
        _fallbackBitmap?.Dispose();
        _fallbackBitmap = null;
    }

    private static float EaseOutQuint(float t)
    {
        var inv = 1f - t;
        return 1f - (inv * inv * inv * inv * inv);
    }

    private static float EaseOutCubic(float t)
    {
        var inv = 1f - t;
        return 1f - (inv * inv * inv);
    }

    private static Vector3 CubicBezier(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        var u = 1f - t;
        var uu = u * u;
        var tt = t * t;
        return (p0 * (uu * u)) + (p1 * (3f * uu * t)) + (p2 * (3f * u * tt)) + (p3 * (tt * t));
    }

    private struct ParticleState
    {
        public Vector3 Home;
        public Vector3 Position;
        public Vector3 Velocity;
        public Vector3 Color;
        public float Phase;
        public float DriftSpeed;
        public float BurstLife;
    }

    private sealed class CardSlot(int slotIndex, Mesh mesh, PhysicalMaterial front, PhysicalMaterial back, PhysicalMaterial rim) : IDisposable
    {
        public int SlotIndex { get; } = slotIndex;
        public int CardIndex { get; set; } = -1;
        public Mesh Mesh { get; } = mesh;
        public PhysicalMaterial FrontMaterial { get; } = front;
        public PhysicalMaterial BackMaterial { get; } = back;
        public PhysicalMaterial RimMaterial { get; } = rim;
        public Texture? FrontTexture { get; set; }
        public Texture? BackTexture { get; set; }
        public string RenderedLang { get; set; } = string.Empty;
        public bool NeedsTextureUpload { get; set; } = true;
        public Vector3 CurrentPos;
        public Vector3 CurrentRot;
        public float CurrentScale = 1f;
        public Vector3 DealStartPos;
        public Vector3 DealStartRot;

        public void Dispose()
        {
            FrontTexture?.Dispose();
            BackTexture?.Dispose();
            FrontMaterial.Dispose();
            BackMaterial.Dispose();
            RimMaterial.Dispose();
        }
    }
}
