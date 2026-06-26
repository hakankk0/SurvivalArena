using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using SurvivalArena.Constants;
using SurvivalArena.Enums;
using SurvivalArena.Helpers;
using SurvivalArena.Models;
using SurvivalArena.Services;
using SurvivalArena.ViewModels;

namespace SurvivalArena.Views
{
    /// <summary>
    /// Oyun ekranı code-behind. Canvas üzerine oyun durumunu render eder.
    /// </summary>
    public partial class GameView : UserControl
    {
        private readonly MainViewModel _mainVm;
        private readonly GameViewModel _gameVm;
        private readonly InputService _inputService = new();
        private readonly GameEngine _engine;

        // Render shape havuzları (performans optimize)
        private readonly List<Rectangle> _enemyShapes = new();

        // Background system
        private Rectangle? _backgroundRect;
        private ImageBrush? _backgroundBrush;
        private Rectangle? _vignetteRect;
        private readonly List<Rectangle> _mapBorderLines = new();
        private readonly List<EnemyType> _enemyShapeTypes = new();
        private readonly List<Ellipse> _shadowShapes = new();
        private readonly List<Ellipse> _projShapes = new();
        private readonly List<Ellipse> _enemyProjShapes = new();
        private readonly List<Ellipse> _xpShapes = new();
        private readonly List<Ellipse> _particleShapes = new();
        private readonly List<TextBlock> _popupTexts = new();
        private Image? _playerImage;
        private Canvas? _playerCanvas;
        private RotateTransform? _playerRotation;
        private readonly List<Border> _bossHpBars = new();
        private bool _floorCreated;
        private int _minimapFrame;
        private bool _poolsCreated;

        // Screen shake
        private double _shakeOffsetX, _shakeOffsetY;
        private double _shakeTimer;
        private double _shakeIntensity;

        // Boss warning timer
        private double _bossWarningTimer;

        // Low health warning vignette (v10)
        private bool _lowHealthActive;
        private const double LOW_HEALTH_THRESHOLD = 0.25;

        // HUD dirty flags (v6: skip redundant updates)
        private double _lastHp = -1;
        private int _lastScore = -1;
        private int _lastKills = -1;
        private double _lastXp = -1;

        // Debug overlay
        private bool _debugVisible;
        private int _fpsFrameCount;
        private double _fpsTimer;
        private double _currentFps;

        // Minimap pooling (v6)
        private Ellipse? _minimapPlayerDot;
        private readonly List<Ellipse> _minimapEnemyDots = new();
        private Rectangle? _minimapCamRect;

        // Brush cache (performans için yeniden oluşturmayı önler)
        private static readonly SolidColorBrush PlayerFill = new(Color.FromRgb(
            GameConstants.MINIMAP_PLAYER_R,
            GameConstants.MINIMAP_PLAYER_G,
            GameConstants.MINIMAP_PLAYER_B));
        private static readonly SolidColorBrush PlayerStroke = new(Color.FromRgb(0, 212, 255));
        private static readonly SolidColorBrush NormalEnemyFill = new(Color.FromRgb(0, 200, 80));
        private static readonly SolidColorBrush FastEnemyFill = new(Color.FromRgb(255, 140, 0));
        private static readonly SolidColorBrush TankEnemyFill = new(Color.FromRgb(140, 40, 200));
        private static readonly SolidColorBrush BossEnemyFill = new(Color.FromRgb(255, 30, 30));
        private static readonly SolidColorBrush FrozenStroke = new(Color.FromRgb(100, 200, 255));
        private static readonly SolidColorBrush ProjFill = new(Color.FromRgb(
            GameConstants.PROJ_MAGE_R, GameConstants.PROJ_MAGE_G, GameConstants.PROJ_MAGE_B));
        private static readonly SolidColorBrush CritProjFill = new(Color.FromRgb(255, 80, 80));
        private static readonly SolidColorBrush FreezeProjFill = new(Color.FromRgb(100, 200, 255));
        private static readonly SolidColorBrush ProjCoreFill = new(Color.FromRgb(
            GameConstants.PROJ_CORE_R, GameConstants.PROJ_CORE_G, GameConstants.PROJ_CORE_B));
        private static readonly SolidColorBrush XpOrbFill = new(Color.FromRgb(0, 255, 100));

        // XP orb type-specific sprite brushes (v11: düşmana göre farklı görsel)
        private static readonly Dictionary<EnemyType, ImageBrush> _xpOrbBrushCache = new();
        private static bool _xpOrbSpritesLoaded;

        // Fallback gradient brushes (sprite yüklenemezse)
        private static readonly RadialGradientBrush XpOrbNormalFallback = new(
            Color.FromRgb(220, 220, 230), Color.FromRgb(140, 140, 160));
        private static readonly RadialGradientBrush XpOrbFastFallback = new(
            Color.FromRgb(100, 255, 80), Color.FromRgb(0, 180, 40));
        private static readonly RadialGradientBrush XpOrbMageFallback = new(
            Color.FromRgb(120, 220, 255), Color.FromRgb(0, 100, 200));
        private static readonly RadialGradientBrush XpOrbTankFallback = new(
            Color.FromRgb(200, 100, 255), Color.FromRgb(100, 0, 170));
        private static readonly RadialGradientBrush XpOrbBossFallback = new(
            Color.FromRgb(255, 230, 100), Color.FromRgb(255, 140, 0));

        // Dash cooldown label brushes (v11)
        private static readonly SolidColorBrush DashReadyBrush = new(Color.FromRgb(0xFF, 0xD7, 0x00));
        private static readonly SolidColorBrush DashCooldownBrush = new(Color.FromRgb(0xE8, 0xC0, 0x90));
        private static readonly SolidColorBrush MapBorderBrush = new(Color.FromRgb(
            GameConstants.MAP_BORDER_RED,
            GameConstants.MAP_BORDER_GREEN,
            GameConstants.MAP_BORDER_BLUE));
        private static readonly SolidColorBrush HealthFillBrush = new(Color.FromRgb(255, 50, 80));
        private static readonly SolidColorBrush HealthBgBrush = new(Color.FromArgb(80, 0, 0, 0));

        // Mage projectile brush
        private static readonly SolidColorBrush MageProjFill = new(Color.FromRgb(150, 50, 255));
        private static readonly SolidColorBrush ShadowBrush = new(Color.FromArgb(50, 0, 0, 0));

        // Cached mage orb gradient (v6: avoid per-frame allocation)
        private static readonly RadialGradientBrush MageOrbGradient = new(
            Color.FromRgb(GameConstants.PROJ_CORE_R, GameConstants.PROJ_CORE_G, GameConstants.PROJ_CORE_B),
            Color.FromRgb(GameConstants.PROJ_MAGE_R, GameConstants.PROJ_MAGE_G, GameConstants.PROJ_MAGE_B));
        private static readonly SolidColorBrush DmgPopupWhite = new(Color.FromRgb(255, 255, 255));
        private static readonly SolidColorBrush DmgPopupYellow = new(Color.FromRgb(255, 220, 50));
        private static readonly SolidColorBrush MinimapCamStroke = new(Color.FromArgb(80, 255, 255, 255));

        // Sprite tabanlı brush cache
        private static bool _spritesInitialized;

        static GameView()
        {
            PlayerFill.Freeze(); PlayerStroke.Freeze();
            NormalEnemyFill.Freeze(); FastEnemyFill.Freeze();
            TankEnemyFill.Freeze(); BossEnemyFill.Freeze();
            FrozenStroke.Freeze(); ProjFill.Freeze();
            CritProjFill.Freeze(); FreezeProjFill.Freeze();
            ProjCoreFill.Freeze();
            XpOrbFill.Freeze();
            XpOrbNormalFallback.Freeze(); XpOrbFastFallback.Freeze();
            XpOrbMageFallback.Freeze(); XpOrbTankFallback.Freeze(); XpOrbBossFallback.Freeze();
            DashReadyBrush.Freeze(); DashCooldownBrush.Freeze();
            MapBorderBrush.Freeze();
            HealthFillBrush.Freeze(); HealthBgBrush.Freeze();
            MageProjFill.Freeze(); ShadowBrush.Freeze();
            MageOrbGradient.Freeze();
            DmgPopupWhite.Freeze(); DmgPopupYellow.Freeze();
            MinimapCamStroke.Freeze();
        }

        /// <summary>Sprite'ları yükler (ilk kullanımda).</summary>
        private static void EnsureSpritesLoaded()
        {
            if (_spritesInitialized) return;
            EntityRenderer.LoadSprites();
            _spritesInitialized = true;
        }

        /// <summary>XP orb sprite'larını yükler ve cache'ler (ilk kullanımda).</summary>
        private static void EnsureXpOrbSpritesLoaded()
        {
            if (_xpOrbSpritesLoaded) return;
            _xpOrbSpritesLoaded = true;

            LoadXpOrbSprite(EnemyType.Normal, GameConstants.SPRITE_XP_ORB_NORMAL);
            LoadXpOrbSprite(EnemyType.Fast, GameConstants.SPRITE_XP_ORB_FAST);
            LoadXpOrbSprite(EnemyType.Mage, GameConstants.SPRITE_XP_ORB_MAGE);
            LoadXpOrbSprite(EnemyType.Tank, GameConstants.SPRITE_XP_ORB_TANK);
            LoadXpOrbSprite(EnemyType.Boss, GameConstants.SPRITE_XP_ORB_BOSS);
        }

        private static void LoadXpOrbSprite(EnemyType type, string path)
        {
            try
            {
                var bitmap = new BitmapImage(
                    new Uri($"pack://application:,,,/{path}", UriKind.Absolute));
                bitmap.Freeze();
                var brush = new ImageBrush(bitmap) { Stretch = Stretch.Uniform };
                brush.Freeze();
                _xpOrbBrushCache[type] = brush;
            }
            catch
            {
                // Sprite yüklenemezse fallback brush kullanılır
            }
        }

        /// <summary>XP orb türüne göre brush döndürür (sprite varsa ImageBrush, yoksa fallback).</summary>
        private static Brush GetXpOrbBrush(EnemyType sourceType)
        {
            if (_xpOrbBrushCache.TryGetValue(sourceType, out var spriteBrush))
                return spriteBrush;

            return sourceType switch
            {
                EnemyType.Fast => XpOrbFastFallback,
                EnemyType.Mage => XpOrbMageFallback,
                EnemyType.Tank => XpOrbTankFallback,
                EnemyType.Boss => XpOrbBossFallback,
                _ => XpOrbNormalFallback
            };
        }

        public GameView(MainViewModel mainVm)
        {
            InitializeComponent();
            _mainVm = mainVm;
            _gameVm = new GameViewModel(_inputService, mainVm.AudioService);
            DataContext = _gameVm;
            _engine = _gameVm.Engine;

            _engine.OnTick += Render;
            _engine.OnLevelUp += ShowLevelUp;
            _engine.OnGameOver += ShowGameOver;
            _engine.OnBossSpawn += ShowBossWarning;
            _engine.OnScreenShake += TriggerShake;
        }

        private void GameView_Loaded(object sender, RoutedEventArgs e)
        {
            Focus();
            Keyboard.Focus(this);

            var window = Window.GetWindow(this);
            if (window != null)
            {
                window.KeyDown += OnKeyDown;
                window.KeyUp += OnKeyUp;
            }

            _engine.SetViewport(GameCanvas.ActualWidth, GameCanvas.ActualHeight);
            _engine.SetDifficulty(_mainVm.Difficulty);

            // Ayar toggle'larını motora aktar
            _engine.DashEnabled = _mainVm.DashEnabled;
            _engine.AutoAimEnabled = _mainVm.AutoAimEnabled;
            _engine.ScreenShakeEnabled = _mainVm.ScreenShakeEnabled;
            _engine.DamagePopupEnabled = _mainVm.DamagePopupEnabled;
            _engine.CritPopupEnabled = _mainVm.CritPopupEnabled;
            _engine.ShadowQuality = _mainVm.ShadowQuality;
            _engine.FxQuality = _mainVm.FxQuality;

            // Tuş atamalarını InputService'e aktar
            _inputService.Bindings = new Dictionary<string, Key>(_mainVm.KeyBindings);

            // Parlaklığı uygula
            ApplyBrightness();

            _floorCreated = false;
            _poolsCreated = false;
            _gameVm.StartGame();
        }

        private void GameView_Unloaded(object sender, RoutedEventArgs e)
        {
            _gameVm.StopGame();
            var window = Window.GetWindow(this);
            if (window != null)
            {
                window.KeyDown -= OnKeyDown;
                window.KeyUp -= OnKeyUp;
            }
        }

        // === INPUT ===
        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                TogglePause();
                return;
            }
            if (e.Key == Key.F3)
            {
                _debugVisible = !_debugVisible;
                DebugOverlay.Visibility = _debugVisible ? Visibility.Visible : Visibility.Collapsed;
                return;
            }
            _inputService.KeyDown(e.Key);
        }

        private void OnKeyUp(object sender, KeyEventArgs e) => _inputService.KeyUp(e.Key);

        private void GameCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            var pos = e.GetPosition(GameCanvas);
            _engine.SetMousePosition(pos.X, pos.Y);
            _inputService.MousePosition = pos;
        }

        private void GameCanvas_MouseDown(object sender, MouseButtonEventArgs e) => _inputService.IsMouseDown = true;
        private void GameCanvas_MouseUp(object sender, MouseButtonEventArgs e) => _inputService.IsMouseDown = false;

        // === RENDER ===
        private void Render()
        {
            double camX = _engine.CameraX;
            double camY = _engine.CameraY;
            double vw = GameCanvas.ActualWidth;
            double vh = GameCanvas.ActualHeight;

            UpdateShake();
            double shakeX = _shakeOffsetX;
            double shakeY = _shakeOffsetY;

            if (_bossWarningTimer > 0)
            {
                _bossWarningTimer -= GameConstants.DELTA_TIME;
                BossWarning.Visibility = Visibility.Visible;
                if (_bossWarningTimer <= 0) BossWarning.Visibility = Visibility.Collapsed;
            }

            RenderFloor(camX, camY, shakeX, shakeY, vw, vh);
            if (!_poolsCreated) { PreCreatePools(); _poolsCreated = true; }
            RenderPlayer(camX, camY, shakeX, shakeY);
            RenderEnemies(camX, camY, shakeX, shakeY, vw, vh);
            RenderProjectiles(camX, camY, shakeX, shakeY, vw, vh);
            RenderEnemyProjectiles(camX, camY, shakeX, shakeY, vw, vh);
            RenderXpOrbs(camX, camY, shakeX, shakeY, vw, vh);
            RenderParticles(camX, camY, shakeX, shakeY, vw, vh);
            RenderDamagePopups(camX, camY, shakeX, shakeY, vw, vh);
            UpdateHudDirty();

            _minimapFrame++;
            if (_minimapFrame % GameConstants.MINIMAP_UPDATE_FRAMES == 0) RenderMiniMap();

            // FPS counter
            _fpsFrameCount++;
            _fpsTimer += GameConstants.DELTA_TIME;
            if (_fpsTimer >= 1.0)
            {
                _currentFps = _fpsFrameCount / _fpsTimer;
                _fpsFrameCount = 0;
                _fpsTimer = 0;
            }
            if (_debugVisible && _minimapFrame % GameConstants.DEBUG_UPDATE_FRAMES == 0)
                UpdateDebugOverlay();
        }

        private void RenderPlayer(double camX, double camY, double sx, double sy)
        {
            var p = _engine.Player;
            double displaySize = GameConstants.PLAYER_SPRITE_DISPLAY_SIZE;

            if (_playerCanvas == null)
            {
                // Create sprite-based player
                _playerCanvas = new Canvas
                {
                    Width = displaySize,
                    Height = displaySize,
                    IsHitTestVisible = false
                };

                var spriteBrush = EntityRenderer.LoadPlayerSprite();
                _playerImage = new Image
                {
                    Width = displaySize,
                    Height = displaySize,
                    Stretch = Stretch.Uniform,
                    IsHitTestVisible = false
                };

                if (spriteBrush?.ImageSource != null)
                {
                    _playerImage.Source = (BitmapImage)spriteBrush.ImageSource;
                }

                _playerCanvas.Children.Add(_playerImage);

                // Rotation with center origin
                _playerRotation = new RotateTransform(0, displaySize / 2, displaySize / 2);
                _playerCanvas.RenderTransform = _playerRotation;

                if (_mainVm.ShadowQuality > 0)
                {
                    _playerCanvas.Effect = new DropShadowEffect
                    {
                        Color = Color.FromRgb(
                            GameConstants.PLAYER_GLOW_R,
                            GameConstants.PLAYER_GLOW_G,
                            GameConstants.PLAYER_GLOW_B),
                        BlurRadius = _mainVm.ShadowQuality == 1 ? GameConstants.PLAYER_GLOW_BLUR_RADIUS / 2 : GameConstants.PLAYER_GLOW_BLUR_RADIUS,
                        ShadowDepth = 0,
                        Opacity = GameConstants.PLAYER_GLOW_OPACITY
                    };
                }
                else
                {
                    _playerCanvas.Effect = null;
                }
                _playerCanvas.CacheMode = new BitmapCache(1.0);

                GameCanvas.Children.Add(_playerCanvas);
            }

            // Rotate toward mouse cursor
            double playerCenterScreenX = p.X - camX + sx + p.Size / 2;
            double playerCenterScreenY = p.Y - camY + sy + p.Size / 2;
            double mouseX = _inputService.MousePosition.X;
            double mouseY = _inputService.MousePosition.Y;
            double angle = Math.Atan2(mouseY - playerCenterScreenY, mouseX - playerCenterScreenX);
            double degrees = angle * (180.0 / Math.PI) + 90; // +90 because sprite faces up
            if (_playerRotation != null)
                _playerRotation.Angle = degrees;

            // Death fade-out or invincibility flash
            if (_engine.State == GameState.PlayerDying)
                _playerCanvas.Opacity = _engine.PlayerDeathAlpha;
            else
                _playerCanvas.Opacity = p.IsInvincible ? 0.5 : 1.0;

            // Position (offset by half display size for centering the larger sprite on the collision box)
            double offset = (displaySize - p.Size) / 2;
            Canvas.SetLeft(_playerCanvas, (int)(p.X - camX + sx - offset));
            Canvas.SetTop(_playerCanvas, (int)(p.Y - camY + sy - offset));
        }

        /// <summary>Pre-create all pooled shapes at game start to avoid Children.Add during gameplay.</summary>
        private void PreCreatePools()
        {
            // Enemies
            for (int i = 0; i < GameConstants.PRE_POOL_ENEMIES; i++)
            {
                var rect = new Rectangle
                {
                    IsHitTestVisible = false,
                    Visibility = Visibility.Hidden,
                    CacheMode = new BitmapCache(1.0)
                };
                _enemyShapes.Add(rect);
                _enemyShapeTypes.Add((EnemyType)(-1));
                GameCanvas.Children.Add(rect);
            }

            // Player projectiles
            for (int i = 0; i < GameConstants.PRE_POOL_PROJECTILES; i++)
            {
                var ell = new Ellipse { IsHitTestVisible = false, Visibility = Visibility.Hidden };
                _projShapes.Add(ell);
                GameCanvas.Children.Add(ell);
            }

            // XP orbs
            for (int i = 0; i < GameConstants.PRE_POOL_XP_ORBS; i++)
            {
                var ell = new Ellipse { Fill = XpOrbFill, Visibility = Visibility.Hidden };
                _xpShapes.Add(ell);
                GameCanvas.Children.Add(ell);
            }

            // Particles
            for (int i = 0; i < GameConstants.PRE_POOL_PARTICLES; i++)
            {
                var ell = new Ellipse { Fill = Brushes.White, Visibility = Visibility.Hidden };
                _particleShapes.Add(ell);
                GameCanvas.Children.Add(ell);
            }

            // Enemy projectiles
            for (int i = 0; i < GameConstants.PRE_POOL_ENEMY_PROJS; i++)
            {
                var ell = new Ellipse { Fill = MageProjFill, IsHitTestVisible = false, Visibility = Visibility.Hidden };
                _enemyProjShapes.Add(ell);
                GameCanvas.Children.Add(ell);
            }

            // Damage popups
            for (int i = 0; i < GameConstants.PRE_POOL_POPUPS; i++)
            {
                var tb = new TextBlock
                {
                    FontFamily = new FontFamily("Consolas"),
                    FontWeight = FontWeights.Bold,
                    IsHitTestVisible = false,
                    Visibility = Visibility.Hidden
                };
                _popupTexts.Add(tb);
                GameCanvas.Children.Add(tb);
            }
        }

        private void RenderEnemies(double camX, double camY, double sx, double sy, double vw, double vh)
        {
            EnsureSpritesLoaded();
            var enemies = _engine.Enemies;
            int needed = enemies.Count;
            bool bossRendered = false;

            // Shape pool grows only if needed (pre-pool covers most cases)
            while (_enemyShapes.Count < needed)
            {
                var rect = new Rectangle { IsHitTestVisible = false, CacheMode = new BitmapCache(1.0) };
                _enemyShapes.Add(rect);
                _enemyShapeTypes.Add((EnemyType)(-1));
                GameCanvas.Children.Add(rect);
            }

            for (int i = 0; i < _enemyShapes.Count; i++)
            {
                if (i < needed)
                {
                    var e = enemies[i];
                    double screenX = e.X - camX + sx;
                    double screenY = e.Y - camY + sy;

                    if (screenX < -140 || screenX > vw + 140 || screenY < -140 || screenY > vh + 140)
                    {
                        _enemyShapes[i].Visibility = Visibility.Hidden;
                        continue;
                    }

                    var shape = _enemyShapes[i];
                    shape.Visibility = Visibility.Visible;

                    // Spawn scale animasyonu
                    double scale = e.SpawnScale;
                    double displaySize = e.DisplaySize;
                    double renderSize = displaySize * scale;
                    shape.Width = renderSize;
                    shape.Height = renderSize;
                    // Sprite'ı hitbox merkezi üzerine hizala
                    double offsetX = (e.Size - renderSize) / 2;
                    double offsetY = (e.Size - renderSize) / 2;

                    // Tür değiştiyse sprite/brush güncelle
                    if (_enemyShapeTypes[i] != e.Type)
                    {
                        _enemyShapeTypes[i] = e.Type;
                        var spriteBrush = EntityRenderer.GetSpriteBrush(e.Type);
                        if (spriteBrush != null)
                        {
                            shape.Fill = spriteBrush;
                        }
                        else
                        {
                            shape.Fill = e.Type switch
                            {
                                EnemyType.Fast => FastEnemyFill,
                                EnemyType.Tank => TankEnemyFill,
                                EnemyType.Boss => BossEnemyFill,
                                _ => NormalEnemyFill
                            };
                        }
                        shape.Stroke = null;
                        // No DropShadowEffect on enemies (v7: perf)
                        shape.Effect = null;
                    }

                    // Fade-out + Hit flash + Frozen
                    if (e.IsDying)
                        shape.Opacity = e.FadeOutAlpha;
                    else if (e.IsHitFlashing)
                        shape.Opacity = 0.4;
                    else
                        shape.Opacity = e.IsFrozen ? 0.5 : 1.0;

                    Canvas.SetLeft(shape, (int)(screenX + offsetX));
                    Canvas.SetTop(shape, (int)(screenY + offsetY));

                    // Boss HP bar
                    if (e.Type == EnemyType.Boss && e.IsAlive)
                    {
                        RenderBossHpBar(e, screenX, screenY);
                        bossRendered = true;
                    }
                }
                else
                {
                    _enemyShapes[i].Visibility = Visibility.Hidden;
                }
            }

            if (!bossRendered)
                HideBossHpBar();
        }

        private void RenderBossHpBar(Models.Enemy boss, double screenX, double screenY)
        {
            double barWidth = boss.DisplaySize * 1.5;
            double hpPercent = boss.CurrentHp / boss.MaxHp;

            Border hpBar;
            if (_bossHpBars.Count == 0)
            {
                hpBar = new Border
                {
                    Height = 6,
                    Background = HealthFillBrush,
                    CornerRadius = new CornerRadius(2)
                };
                _bossHpBars.Add(hpBar);
                GameCanvas.Children.Add(hpBar);
            }
            else
            {
                hpBar = _bossHpBars[0];
            }

            hpBar.Visibility = Visibility.Visible;
            hpBar.Width = Math.Max(0, barWidth * hpPercent);
            Canvas.SetLeft(hpBar, screenX + (boss.Size - barWidth) / 2);
            Canvas.SetTop(hpBar, screenY - 10);
        }

        private void HideBossHpBar()
        {
            for (int i = 0; i < _bossHpBars.Count; i++)
                _bossHpBars[i].Visibility = Visibility.Hidden;
        }

        private void RenderProjectiles(double camX, double camY, double sx, double sy, double vw, double vh)
        {
            var projs = _engine.Projectiles;
            int needed = projs.Count;

            while (_projShapes.Count < needed)
            {
                var ell = new Ellipse { IsHitTestVisible = false };
                _projShapes.Add(ell);
                GameCanvas.Children.Add(ell);
            }

            for (int i = 0; i < _projShapes.Count; i++)
            {
                if (i < needed)
                {
                    var proj = projs[i];
                    double screenX = proj.X - proj.Size / 2 - camX + sx;
                    double screenY = proj.Y - proj.Size / 2 - camY + sy;

                    if (screenX < -50 || screenX > vw + 50 || screenY < -50 || screenY > vh + 50)
                    {
                        _projShapes[i].Visibility = Visibility.Hidden;
                        continue;
                    }

                    var shape = _projShapes[i];
                    shape.Visibility = Visibility.Visible;
                    shape.Width = proj.Size;
                    shape.Height = proj.Size;
                    shape.Fill = proj.IsFreezeShot ? FreezeProjFill
                        : proj.IsCritical ? CritProjFill
                        : MageOrbGradient;
                    Canvas.SetLeft(shape, (int)screenX);
                    Canvas.SetTop(shape, (int)screenY);
                }
                else
                {
                    _projShapes[i].Visibility = Visibility.Hidden;
                }
            }
        }

        private void RenderXpOrbs(double camX, double camY, double sx, double sy, double vw, double vh)
        {
            EnsureXpOrbSpritesLoaded();
            var orbs = _engine.XpOrbs;
            int needed = orbs.Count;

            while (_xpShapes.Count < needed)
            {
                var ell = new Ellipse { Fill = XpOrbFill };
                _xpShapes.Add(ell);
                GameCanvas.Children.Add(ell);
            }

            for (int i = 0; i < _xpShapes.Count; i++)
            {
                if (i < needed)
                {
                    var orb = orbs[i];
                    double screenX = orb.X - orb.Size / 2 - camX + sx;
                    double screenY = orb.Y - orb.Size / 2 - camY + sy;

                    if (screenX < -50 || screenX > vw + 50 || screenY < -50 || screenY > vh + 50)
                    {
                        _xpShapes[i].Visibility = Visibility.Hidden;
                        continue;
                    }

                    var shape = _xpShapes[i];
                    shape.Visibility = Visibility.Visible;
                    shape.Width = orb.Size;
                    shape.Height = orb.Size;

                    // Düşman türüne göre orb sprite'ı (v11)
                    shape.Fill = GetXpOrbBrush(orb.SourceType);

                    Canvas.SetLeft(shape, (int)screenX);
                    Canvas.SetTop(shape, (int)screenY);
                }
                else
                {
                    _xpShapes[i].Visibility = Visibility.Hidden;
                }
            }
        }

        private void RenderParticles(double camX, double camY, double sx, double sy, double vw, double vh)
        {
            var particles = _engine.ParticleService.Particles;
            int needed = particles.Count;

            while (_particleShapes.Count < needed)
            {
                var ell = new Ellipse();
                _particleShapes.Add(ell);
                GameCanvas.Children.Add(ell);
            }

            for (int i = 0; i < _particleShapes.Count; i++)
            {
                if (i < needed)
                {
                    var part = particles[i];
                    double screenX = part.X - part.Size / 2 - camX + sx;
                    double screenY = part.Y - part.Size / 2 - camY + sy;

                    if (screenX < -20 || screenX > vw + 20 || screenY < -20 || screenY > vh + 20)
                    {
                        _particleShapes[i].Visibility = Visibility.Hidden;
                        continue;
                    }

                    _particleShapes[i].Visibility = Visibility.Visible;
                    _particleShapes[i].Width = part.Size;
                    _particleShapes[i].Height = part.Size;
                    // Reuse cached brush from particle pool (avoid per-frame alloc)
                    _particleShapes[i].Opacity = part.Alpha;
                    Canvas.SetLeft(_particleShapes[i], (int)screenX);
                    Canvas.SetTop(_particleShapes[i], (int)screenY);
                }
                else
                {
                    _particleShapes[i].Visibility = Visibility.Hidden;
                }
            }
        }

        // === DÜŞMAN MERMİLERİ RENDER (v3) ===
        private void RenderEnemyProjectiles(double camX, double camY, double sx, double sy, double vw, double vh)
        {
            var eProjs = _engine.EnemyProjectiles;
            int needed = eProjs.Count;

            while (_enemyProjShapes.Count < needed)
            {
                var ell = new Ellipse { Fill = MageProjFill, IsHitTestVisible = false };
                _enemyProjShapes.Add(ell);
                GameCanvas.Children.Add(ell);
            }

            for (int i = 0; i < _enemyProjShapes.Count; i++)
            {
                if (i < needed)
                {
                    var ep = eProjs[i];
                    double screenX = ep.X - ep.Size / 2 - camX + sx;
                    double screenY = ep.Y - ep.Size / 2 - camY + sy;
                    if (screenX < -50 || screenX > vw + 50 || screenY < -50 || screenY > vh + 50)
                    { _enemyProjShapes[i].Visibility = Visibility.Hidden; continue; }

                    _enemyProjShapes[i].Visibility = Visibility.Visible;
                    _enemyProjShapes[i].Width = ep.Size * 2;
                    _enemyProjShapes[i].Height = ep.Size * 2;
                    Canvas.SetLeft(_enemyProjShapes[i], (int)screenX);
                    Canvas.SetTop(_enemyProjShapes[i], (int)screenY);
                }
                else
                {
                    _enemyProjShapes[i].Visibility = Visibility.Hidden;
                }
            }
        }

        // === DAMAGE POPUP RENDER (v3) ===
        private void RenderDamagePopups(double camX, double camY, double sx, double sy, double vw, double vh)
        {
            var popups = _engine.DamagePopups;
            int needed = popups.Count;

            while (_popupTexts.Count < needed)
            {
                var tb = new TextBlock
                {
                    FontFamily = new FontFamily("Consolas"),
                    FontWeight = FontWeights.Bold,
                    IsHitTestVisible = false
                };
                _popupTexts.Add(tb);
                GameCanvas.Children.Add(tb);
            }

            for (int i = 0; i < _popupTexts.Count; i++)
            {
                if (i < needed)
                {
                    var pop = popups[i];
                    double screenX = pop.X - camX + sx;
                    double screenY = pop.Y - camY + sy;
                    if (screenX < -100 || screenX > vw + 100 || screenY < -100 || screenY > vh + 100)
                    { _popupTexts[i].Visibility = Visibility.Hidden; continue; }

                    _popupTexts[i].Visibility = Visibility.Visible;
                    _popupTexts[i].Text = pop.Text;
                    _popupTexts[i].FontSize = pop.IsCritical ? 18 : 13;
                    _popupTexts[i].Foreground = pop.IsCritical ? DmgPopupYellow : DmgPopupWhite;
                    _popupTexts[i].Opacity = pop.Alpha;
                    Canvas.SetLeft(_popupTexts[i], (int)(screenX - 15));
                    Canvas.SetTop(_popupTexts[i], (int)screenY);
                }
                else
                {
                    _popupTexts[i].Visibility = Visibility.Hidden;
                }
            }
        }

        // === ZEMİN RENDER (v5: tiled lava texture + vignette + glowing border) ===
        private void RenderFloor(double camX, double camY, double sx, double sy, double vw, double vh)
        {
            if (!_floorCreated)
            {
                CreateBackgroundElements(vw, vh);
                _floorCreated = true;
            }

            int tile = GameConstants.BACKGROUND_TILE_SIZE;

            // Only update viewport when camera actually moves (v7)
            if (_backgroundBrush != null)
            {
                double newVpX = -(camX % tile) + sx;
                double newVpY = -(camY % tile) + sy;
                var oldVp = _backgroundBrush.Viewport;
                if (Math.Abs(oldVp.X - newVpX) > GameConstants.BG_UPDATE_THRESHOLD ||
                    Math.Abs(oldVp.Y - newVpY) > GameConstants.BG_UPDATE_THRESHOLD)
                {
                    _backgroundBrush.Viewport = new Rect(newVpX, newVpY, tile, tile);
                }
            }

            // Keep background & vignette filling the viewport
            if (_backgroundRect != null)
            {
                _backgroundRect.Width = vw;
                _backgroundRect.Height = vh;
            }
            if (_vignetteRect != null)
            {
                _vignetteRect.Width = vw;
                _vignetteRect.Height = vh;
            }

            // Map border
            RenderMapBorder(camX, camY, sx, sy, vw, vh);
        }

        /// <summary>Tiled lava texture arka planı, vignette ve border oluşturur. Sadece bir kez çağrılır.</summary>
        private void CreateBackgroundElements(double vw, double vh)
        {
            // --- Tiled map texture ---
            var mapImage = new BitmapImage(
                new Uri($"pack://application:,,,/{GameConstants.SPRITE_MAP_BACKGROUND}", UriKind.Absolute));
            mapImage.Freeze();

            int tile = GameConstants.BACKGROUND_TILE_SIZE;
            _backgroundBrush = new ImageBrush(mapImage)
            {
                TileMode = TileMode.Tile,
                ViewportUnits = BrushMappingMode.Absolute,
                Viewport = new Rect(0, 0, tile, tile),
                Stretch = Stretch.Fill
            };

            _backgroundRect = new Rectangle
            {
                Width = vw,
                Height = vh,
                Fill = _backgroundBrush,
                IsHitTestVisible = false
            };
            GameCanvas.Children.Insert(0, _backgroundRect);

            // --- Dark vignette overlay ---
            var vignetteBrush = new RadialGradientBrush
            {
                GradientOrigin = new Point(0.5, 0.5),
                Center = new Point(0.5, 0.5),
                RadiusX = 0.6,
                RadiusY = 0.6
            };
            vignetteBrush.GradientStops.Add(new GradientStop(Colors.Transparent, 0.0));
            vignetteBrush.GradientStops.Add(new GradientStop(Colors.Transparent, 0.45));
            vignetteBrush.GradientStops.Add(
                new GradientStop(Color.FromArgb(GameConstants.VIGNETTE_EDGE_ALPHA, 0, 0, 0), 1.0));
            vignetteBrush.Freeze();

            _vignetteRect = new Rectangle
            {
                Width = vw,
                Height = vh,
                Fill = vignetteBrush,
                IsHitTestVisible = false
            };
            // Vignette sits above background but below game elements.
            // Index 1 = right after the background rect we just inserted at 0.
            GameCanvas.Children.Insert(1, _vignetteRect);

            // --- Map border (4 lines: top, bottom, left, right) ---
            var borderColor = Color.FromRgb(
                GameConstants.MAP_BORDER_RED,
                GameConstants.MAP_BORDER_GREEN,
                GameConstants.MAP_BORDER_BLUE);
            // No DropShadowEffect on borders (v8: perf — these are 3000px wide)

            for (int i = 0; i < 4; i++)
            {
                var line = new Rectangle
                {
                    Fill = MapBorderBrush,
                    IsHitTestVisible = false
                };
                _mapBorderLines.Add(line);
                GameCanvas.Children.Insert(2, line);
            }
        }

        /// <summary>Glowing red map border — 4 edges positioned in world space.</summary>
        private void RenderMapBorder(double camX, double camY, double sx, double sy, double vw, double vh)
        {
            if (_mapBorderLines.Count < 4) return;

            double t = GameConstants.MAP_BORDER_THICKNESS;
            double mw = GameConstants.MAP_WIDTH;
            double mh = GameConstants.MAP_HEIGHT;

            // Top border
            _mapBorderLines[0].Width = mw + t * 2;
            _mapBorderLines[0].Height = t;
            Canvas.SetLeft(_mapBorderLines[0], -camX + sx - t);
            Canvas.SetTop(_mapBorderLines[0], -camY + sy - t);
            _mapBorderLines[0].Visibility =
                (-camY + sy - t + t) > 0 || (-camY + sy) > -t ? Visibility.Visible : Visibility.Hidden;

            // Bottom border
            _mapBorderLines[1].Width = mw + t * 2;
            _mapBorderLines[1].Height = t;
            Canvas.SetLeft(_mapBorderLines[1], -camX + sx - t);
            Canvas.SetTop(_mapBorderLines[1], mh - camY + sy);

            // Left border
            _mapBorderLines[2].Width = t;
            _mapBorderLines[2].Height = mh + t * 2;
            Canvas.SetLeft(_mapBorderLines[2], -camX + sx - t);
            Canvas.SetTop(_mapBorderLines[2], -camY + sy - t);

            // Right border
            _mapBorderLines[3].Width = t;
            _mapBorderLines[3].Height = mh + t * 2;
            Canvas.SetLeft(_mapBorderLines[3], mw - camX + sx);
            Canvas.SetTop(_mapBorderLines[3], -camY + sy - t);

            // Show/hide based on viewport visibility
            for (int i = 0; i < 4; i++)
                _mapBorderLines[i].Visibility = Visibility.Visible;
        }

        // === HUD Güncelleme (v10: gothic redesign) ===
        private void UpdateHudDirty()
        {
            var p = _gameVm;

            // Health bar
            double hp = p.HealthPercent;
            if (Math.Abs(hp - _lastHp) > 0.001)
            {
                _lastHp = hp;
                healthBarFill.Width = Math.Max(0, hp * 220);
                txtHealth.Text = $"{p.CurrentHp:F0} / {p.MaxHp:F0}";

                // Low health warning vignette
                if (hp < LOW_HEALTH_THRESHOLD && hp > 0)
                {
                    if (!_lowHealthActive)
                    {
                        _lowHealthActive = true;
                        LowHealthVignette.Visibility = Visibility.Visible;
                        var pulse = new System.Windows.Media.Animation.DoubleAnimation
                        {
                            From = 0.0,
                            To = 0.6,
                            Duration = TimeSpan.FromMilliseconds(500),
                            AutoReverse = true,
                            RepeatBehavior = System.Windows.Media.Animation.RepeatBehavior.Forever
                        };
                        LowHealthVignette.BeginAnimation(UIElement.OpacityProperty, pulse);
                    }
                }
                else if (_lowHealthActive)
                {
                    _lowHealthActive = false;
                    LowHealthVignette.BeginAnimation(UIElement.OpacityProperty, null);
                    LowHealthVignette.Opacity = 0;
                    LowHealthVignette.Visibility = Visibility.Collapsed;
                }
            }

            // XP bar
            double xp = p.XpPercent;
            if (Math.Abs(xp - _lastXp) > 0.001)
            {
                _lastXp = xp;
                xpBarFill.Width = Math.Max(0, xp * 220);
                runLevel.Text = p.Level.ToString();
                runXP.Text = $"{p.Xp} / {p.XpToNext}";
            }

            // Score
            int score = p.Score;
            if (score != _lastScore)
            {
                _lastScore = score;
                txtScore.Text = $"SKOR: {score:N0}";
            }

            // Kill count
            int kills = p.KillCount;
            if (kills != _lastKills)
            {
                _lastKills = kills;
                KillLabel.Text = $"{kills}";
            }

            // Timer: update every N frames
            if (_minimapFrame % GameConstants.HUD_TIMER_UPDATE_FRAMES == 0)
                txtTimer.Text = p.TimerText;

            // Dash cooldown (v11)
            var player = _engine.Player;
            double dashPct = player.DashCooldown > 0
                ? Math.Clamp(1.0 - (player.DashCooldownTimer / player.DashCooldown), 0, 1)
                : 1.0;
            dashCooldownFill.Width = dashPct * 220;
            if (player.DashCooldownTimer <= 0)
            {
                txtDashLabel.Text = "HAZIR";
                txtDashLabel.Foreground = DashReadyBrush;
            }
            else
            {
                txtDashLabel.Text = $"{player.DashCooldownTimer:F1}s";
                txtDashLabel.Foreground = DashCooldownBrush;
            }
        }

        private void UpdateDebugOverlay()
        {
            long memMb = System.GC.GetTotalMemory(false) / (1024 * 1024);
            DebugOverlay.Text = $"FPS: {_currentFps:F0}\n" +
                $"Enemies: {_engine.ActiveEnemyCount}\n" +
                $"Projectiles: {_engine.ActiveProjectileCount}\n" +
                $"Particles: {_engine.ActiveParticleCount}\n" +
                $"Memory: {memMb} MB";
        }

        // === MINI MAP (v6: pooled shapes) ===
        private void RenderMiniMap()
        {
            double scale = 160.0 / GameConstants.MAP_WIDTH;

            // Player dot (create once)
            if (_minimapPlayerDot == null)
            {
                _minimapPlayerDot = new Ellipse { Width = 4, Height = 4, Fill = PlayerFill };
                MiniMapCanvas.Children.Add(_minimapPlayerDot);
            }
            Canvas.SetLeft(_minimapPlayerDot, _engine.Player.X * scale - 2);
            Canvas.SetTop(_minimapPlayerDot, _engine.Player.Y * scale - 2);

            // Enemy dots (pool and reuse)
            int dotIdx = 0;
            for (int i = 0; i < _engine.Enemies.Count; i += 3)
            {
                var e = _engine.Enemies[i];
                if (dotIdx >= _minimapEnemyDots.Count)
                {
                    var dot = new Ellipse { IsHitTestVisible = false };
                    _minimapEnemyDots.Add(dot);
                    MiniMapCanvas.Children.Add(dot);
                }
                var d = _minimapEnemyDots[dotIdx];
                d.Visibility = Visibility.Visible;
                d.Fill = e.Type == EnemyType.Boss ? BossEnemyFill : NormalEnemyFill;
                double dotSize = e.Type == EnemyType.Boss ? 4 : 2;
                d.Width = dotSize;
                d.Height = dotSize;
                Canvas.SetLeft(d, e.X * scale - dotSize / 2);
                Canvas.SetTop(d, e.Y * scale - dotSize / 2);
                dotIdx++;
            }
            for (int i = dotIdx; i < _minimapEnemyDots.Count; i++)
                _minimapEnemyDots[i].Visibility = Visibility.Hidden;

            // Camera viewport rect (create once)
            if (_minimapCamRect == null)
            {
                _minimapCamRect = new Rectangle
                {
                    Stroke = MinimapCamStroke,
                    StrokeThickness = 1,
                    Fill = Brushes.Transparent
                };
                MiniMapCanvas.Children.Add(_minimapCamRect);
            }
            _minimapCamRect.Width = GameCanvas.ActualWidth * scale;
            _minimapCamRect.Height = GameCanvas.ActualHeight * scale;
            Canvas.SetLeft(_minimapCamRect, _engine.CameraX * scale);
            Canvas.SetTop(_minimapCamRect, _engine.CameraY * scale);
        }

        // === SCREEN SHAKE ===
        private void TriggerShake(double intensity, double duration)
        {
            _shakeIntensity = intensity;
            _shakeTimer = duration;
        }

        private void UpdateShake()
        {
            if (_shakeTimer > 0)
            {
                _shakeTimer -= GameConstants.DELTA_TIME;
                _shakeOffsetX = MathHelper.RandomRange(-_shakeIntensity, _shakeIntensity);
                _shakeOffsetY = MathHelper.RandomRange(-_shakeIntensity, _shakeIntensity);
            }
            else
            {
                _shakeOffsetX = 0;
                _shakeOffsetY = 0;
            }
        }

        // === LEVEL UP OVERLAY (v9: dark gothic hellfire redesign) ===

        /// <summary>
        /// Türkçe yetenek adları (UpgradeType → Türkçe ad).
        /// </summary>
        private static readonly Dictionary<UpgradeType, string> SkillDisplayNames = new()
        {
            { UpgradeType.DamageUp, "HASAR ARTIŞI" },
            { UpgradeType.FireRateUp, "ATEŞ HIZI" },
            { UpgradeType.SpeedUp, "HAREKET HIZI" },
            { UpgradeType.MaxHpUp, "MAKSİMUM CAN" },
            { UpgradeType.MultiShot, "ÇOKLU MERMİ" },
            { UpgradeType.FreezeShot, "DONDURMA" },
            { UpgradeType.CriticalHit, "KRİTİK VURUŞ" },
            { UpgradeType.DashCooldown, "DASH HIZI" },
            { UpgradeType.XpMagnet, "XP MIKNATISI" },
            { UpgradeType.Heal, "CAN YENİLEME" }
        };

        /// <summary>
        /// Türkçe yetenek açıklamaları (UpgradeType → açıklama).
        /// </summary>
        private static readonly Dictionary<UpgradeType, string> SkillDescriptions = new()
        {
            { UpgradeType.DamageUp, "+15% daha fazla hasar" },
            { UpgradeType.FireRateUp, "+20% daha hızlı ateş" },
            { UpgradeType.SpeedUp, "+10% hareket hızı" },
            { UpgradeType.MaxHpUp, "+25 maksimum can" },
            { UpgradeType.MultiShot, "Ekstra mermi atar" },
            { UpgradeType.FreezeShot, "Düşmanları dondurur" },
            { UpgradeType.CriticalHit, "%15 kritik şans" },
            { UpgradeType.DashCooldown, "Dash bekleme -25%" },
            { UpgradeType.XpMagnet, "XP çekme menzili +50%" },
            { UpgradeType.Heal, "Anında +30 can" }
        };

        /// <summary>
        /// Rarity → kart arka plan rengi.
        /// </summary>
        private static Color GetCardBgColor(UpgradeRarity rarity) => rarity switch
        {
            UpgradeRarity.Common => Color.FromRgb(0x0D, 0x0D, 0x0D),
            UpgradeRarity.Rare => Color.FromRgb(0x00, 0x0A, 0x1A),
            UpgradeRarity.Epic => Color.FromRgb(0x0A, 0x00, 0x1A),
            UpgradeRarity.Legendary => Color.FromRgb(0x1A, 0x08, 0x00),
            _ => Color.FromRgb(0x0D, 0x0D, 0x0D)
        };

        /// <summary>
        /// Rarity → kart kenar rengi (glow rengi de bununla aynı).
        /// </summary>
        private static Color GetCardBorderColor(UpgradeRarity rarity) => rarity switch
        {
            UpgradeRarity.Common => Color.FromRgb(0x60, 0x60, 0x60),
            UpgradeRarity.Rare => Color.FromRgb(0x00, 0x66, 0xFF),
            UpgradeRarity.Epic => Color.FromRgb(0x8B, 0x00, 0xCC),
            UpgradeRarity.Legendary => Color.FromRgb(0xFF, 0x88, 0x00),
            _ => Color.FromRgb(0x60, 0x60, 0x60)
        };

        /// <summary>
        /// Rarity → banner arkaplan rengi. Aynı zamanda SEÇ butonu arkaplan rengi.
        /// </summary>
        private static Color GetBannerColor(UpgradeRarity rarity) => rarity switch
        {
            UpgradeRarity.Common => Color.FromRgb(0x40, 0x40, 0x40),
            UpgradeRarity.Rare => Color.FromRgb(0x00, 0x33, 0x99),
            UpgradeRarity.Epic => Color.FromRgb(0x55, 0x00, 0xAA),
            UpgradeRarity.Legendary => Color.FromRgb(0xCC, 0x55, 0x00),
            _ => Color.FromRgb(0x40, 0x40, 0x40)
        };

        /// <summary>
        /// Rarity → Türkçe rarity adı.
        /// </summary>
        private static string GetRarityDisplayName(UpgradeRarity rarity) => rarity switch
        {
            UpgradeRarity.Common => "COMMON",
            UpgradeRarity.Rare => "RARE",
            UpgradeRarity.Epic => "EPİK",
            UpgradeRarity.Legendary => "EFSANE",
            _ => "COMMON"
        };

        /// <summary>
        /// Cinzel FontFamily (önbellekli).
        /// </summary>
        private static readonly FontFamily CinzelFont = new(GameConstants.FONT_CINZEL);
        private static readonly FontFamily CinzelDecorativeFont = new(GameConstants.FONT_CINZEL_DECORATIVE);

        /// <summary>
        /// Background image for level up (lazily loaded).
        /// </summary>
        private BitmapImage? _levelUpBgBitmap;

        private void ShowLevelUp(List<Upgrade> upgrades)
        {
            // Load background image once
            if (_levelUpBgBitmap == null)
            {
                _levelUpBgBitmap = new BitmapImage(
                    new Uri($"pack://application:,,,/{GameConstants.SPRITE_LEVEL_UP_BG}", UriKind.Absolute));
                _levelUpBgBitmap.Freeze();
            }
            LevelUpBgImage.Source = _levelUpBgBitmap;

            // Set level text
            LevelUpLevelText.Text = $"SEVİYE {_gameVm.Level}";

            LevelUpOverlay.Visibility = Visibility.Visible;
            UpgradeCardsPanel.Children.Clear();

            // Title scale animation: 0.5 → 1.0 over 300ms
            var titleScaleAnim = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = 0.5,
                To = 1.0,
                Duration = TimeSpan.FromMilliseconds(GameConstants.LEVELUP_ANIM_DURATION_MS),
                EasingFunction = new System.Windows.Media.Animation.CubicEase
                {
                    EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut
                }
            };
            TitleScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleXProperty, titleScaleAnim);
            TitleScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, titleScaleAnim);

            // Build cards with staggered animation
            for (int i = 0; i < upgrades.Count; i++)
            {
                var card = CreateUpgradeCard(upgrades[i], i);
                UpgradeCardsPanel.Children.Add(card);
            }
        }

        /// <summary>
        /// Premium dark gothic upgrade card oluşturur.
        /// </summary>
        private Border CreateUpgradeCard(Upgrade upgrade, int cardIndex)
        {
            var borderColor = GetCardBorderColor(upgrade.Rarity);
            var glowColor = borderColor; // Glow rengi = border rengi
            var bgColor = GetCardBgColor(upgrade.Rarity);
            var bannerColor = GetBannerColor(upgrade.Rarity);

            // Skill icon path
            string iconPath = $"pack://application:,,,/{GameConstants.SPRITE_SKILL_ICON_PREFIX}{upgrade.Type}.png";

            // Skill display name & description
            string displayName = SkillDisplayNames.TryGetValue(upgrade.Type, out var name) ? name : upgrade.Name;
            string description = SkillDescriptions.TryGetValue(upgrade.Type, out var desc) ? desc : upgrade.Description;
            string rarityName = GetRarityDisplayName(upgrade.Rarity);

            // === OUTER CARD BORDER ===
            var card = new Border
            {
                Width = GameConstants.LEVELUP_CARD_WIDTH,
                Height = GameConstants.LEVELUP_CARD_HEIGHT,
                Margin = new Thickness(GameConstants.LEVELUP_CARD_SPACING / 2),
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(2),
                BorderBrush = new SolidColorBrush(borderColor),
                Background = new SolidColorBrush(bgColor),
                Cursor = Cursors.Hand,
                ClipToBounds = true,
                Effect = new DropShadowEffect
                {
                    Color = borderColor,
                    BlurRadius = 20,
                    ShadowDepth = 0,
                    Opacity = 0.85
                },
                RenderTransformOrigin = new Point(0.5, 0.5),
                Opacity = 0 // start invisible for animation
            };

            // Card content container
            var outerStack = new Grid();
            outerStack.RowDefinitions.Add(new RowDefinition { Height = new GridLength(GameConstants.LEVELUP_RARITY_BANNER_HEIGHT) });
            outerStack.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            outerStack.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // === 1. RARITY BANNER ===
            var banner = new Border
            {
                Background = new SolidColorBrush(bannerColor),
                Height = GameConstants.LEVELUP_RARITY_BANNER_HEIGHT
            };
            var bannerText = new TextBlock
            {
                Text = rarityName,
                FontSize = 11,
                FontFamily = CinzelFont,
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            banner.Child = bannerText;
            Grid.SetRow(banner, 0);
            outerStack.Children.Add(banner);

            // === 2. CENTER CONTENT (icon + name + description) ===
            var centerStack = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(10, 10, 10, 5)
            };

            // Skill icon (96x96)
            var iconImage = new Image
            {
                Width = GameConstants.LEVELUP_ICON_SIZE,
                Height = GameConstants.LEVELUP_ICON_SIZE,
                Stretch = Stretch.Uniform,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 8, 0, 0)
            };
            try
            {
                var iconBitmap = new BitmapImage(new Uri(iconPath, UriKind.Absolute));
                iconBitmap.Freeze();
                iconImage.Source = iconBitmap;
            }
            catch
            {
                // Icon yüklenemediyse emoji fallback
            }
            // Icon glow effect matching rarity
            iconImage.Effect = new DropShadowEffect
            {
                Color = glowColor,
                BlurRadius = 15,
                ShadowDepth = 0,
                Opacity = 0.7
            };
            centerStack.Children.Add(iconImage);

            // Skill name
            centerStack.Children.Add(new TextBlock
            {
                Text = displayName,
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                FontFamily = CinzelFont,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 12, 0, 0)
            });

            // Skill description
            centerStack.Children.Add(new TextBlock
            {
                Text = description,
                FontSize = 11,
                FontFamily = CinzelFont,
                Foreground = new SolidColorBrush(Color.FromRgb(0xC0, 0xA0, 0xD0)),
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(5, 8, 5, 0)
            });

            Grid.SetRow(centerStack, 1);
            outerStack.Children.Add(centerStack);

            // === 3. SELECT BUTTON (bg = banner/rarity color) ===
            var selectBtn = new Border
            {
                Width = GameConstants.LEVELUP_SELECT_BTN_WIDTH,
                Height = GameConstants.LEVELUP_SELECT_BTN_HEIGHT,
                Background = new SolidColorBrush(bannerColor),
                CornerRadius = new CornerRadius(6),
                Margin = new Thickness(0, 0, 0, 15),
                HorizontalAlignment = HorizontalAlignment.Center,
                Cursor = Cursors.Hand,
                BorderBrush = new SolidColorBrush(
                    Color.FromArgb(0xFF,
                        (byte)Math.Min(255, bannerColor.R + 40),
                        (byte)Math.Min(255, bannerColor.G + 40),
                        (byte)Math.Min(255, bannerColor.B + 40))),
                BorderThickness = new Thickness(1),
                RenderTransformOrigin = new Point(0.5, 0.5)
            };
            var btnText = new TextBlock
            {
                Text = "SEÇ",
                FontSize = 14,
                FontFamily = CinzelFont,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            selectBtn.Child = btnText;
            Grid.SetRow(selectBtn, 2);
            outerStack.Children.Add(selectBtn);

            card.Child = outerStack;

            // === INITIAL TRANSFORM FOR ANIMATION ===
            var translateTransform = new TranslateTransform(0, 30);
            card.RenderTransform = translateTransform;

            // === STAGGERED ENTRY ANIMATION ===
            var delayMs = cardIndex * GameConstants.LEVELUP_CARD_STAGGER_MS;
            var animDuration = TimeSpan.FromMilliseconds(GameConstants.LEVELUP_ANIM_DURATION_MS);
            var easeOut = new System.Windows.Media.Animation.CubicEase
            {
                EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut
            };

            // Fade in
            var fadeIn = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = 0, To = 1, Duration = animDuration, EasingFunction = easeOut,
                BeginTime = TimeSpan.FromMilliseconds(delayMs)
            };
            card.BeginAnimation(UIElement.OpacityProperty, fadeIn);

            // Slide up
            var slideUp = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = 30, To = 0, Duration = animDuration, EasingFunction = easeOut,
                BeginTime = TimeSpan.FromMilliseconds(delayMs)
            };
            translateTransform.BeginAnimation(TranslateTransform.YProperty, slideUp);

            // === HOVER EFFECTS ===
            card.MouseEnter += (s, e) =>
            {
                // Lift up + intensify glow
                var hoverTranslate = new TranslateTransform(0, -GameConstants.LEVELUP_CARD_HOVER_LIFT);
                card.RenderTransform = hoverTranslate;
                card.BorderThickness = new Thickness(3);
                card.Effect = new DropShadowEffect
                {
                    Color = borderColor,
                    BlurRadius = 30,
                    ShadowDepth = 0,
                    Opacity = 1.0
                };
            };

            card.MouseLeave += (s, e) =>
            {
                card.RenderTransform = new TranslateTransform(0, 0);
                card.BorderThickness = new Thickness(2);
                card.Effect = new DropShadowEffect
                {
                    Color = borderColor,
                    BlurRadius = 20,
                    ShadowDepth = 0,
                    Opacity = 0.85
                };
            };

            // === SELECT BUTTON HOVER ===
            selectBtn.MouseEnter += (s, e) =>
            {
                selectBtn.RenderTransform = new ScaleTransform(1.05, 1.05);
                selectBtn.Effect = new DropShadowEffect
                {
                    Color = bannerColor,
                    BlurRadius = 15,
                    ShadowDepth = 0,
                    Opacity = 0.9
                };
            };
            selectBtn.MouseLeave += (s, e) =>
            {
                selectBtn.RenderTransform = null;
                selectBtn.Effect = null;
            };

            // === CLICK: select upgrade ===
            var clickHandler = new Action(() =>
            {
                // Selected card scale animation
                var selectedScale = new System.Windows.Media.Animation.DoubleAnimation
                {
                    To = 1.1,
                    Duration = TimeSpan.FromMilliseconds(150),
                    EasingFunction = easeOut
                };

                // Fade other cards
                foreach (UIElement child in UpgradeCardsPanel.Children)
                {
                    if (child != card)
                    {
                        var fadeOut = new System.Windows.Media.Animation.DoubleAnimation
                        {
                            To = 0.3,
                            Duration = TimeSpan.FromMilliseconds(150)
                        };
                        child.BeginAnimation(UIElement.OpacityProperty, fadeOut);
                    }
                }

                // Brief delay then close + apply
                var timer = new System.Windows.Threading.DispatcherTimer
                {
                    Interval = TimeSpan.FromMilliseconds(250)
                };
                timer.Tick += (ts, te) =>
                {
                    timer.Stop();
                    LevelUpOverlay.Visibility = Visibility.Collapsed;
                    _engine.SelectUpgrade(upgrade);
                    _gameVm.IsLevelingUp = false;
                };
                timer.Start();
            });

            card.MouseLeftButtonDown += (s, e) => clickHandler();
            selectBtn.MouseLeftButtonDown += (s, e) =>
            {
                e.Handled = true; // prevent double-fire from card handler
                clickHandler();
            };

            return card;
        }

        // === GAME OVER ===
        private void ShowGameOver()
        {
            GameOverOverlay.Visibility = Visibility.Visible;
            var ts = TimeSpan.FromSeconds(_gameVm.FinalSurvivalTime);
            GoTime.Text = $"{(int)ts.TotalMinutes:D2}:{ts.Seconds:D2}";
            GoScore.Text = _gameVm.FinalScore.ToString("N0");
            GoLevel.Text = _gameVm.FinalLevel.ToString();
            GoKills.Text = _gameVm.FinalKillCount.ToString();

            // Skoru kaydet
            try
            {
                _mainVm.DatabaseService.SaveScore(new Models.ScoreEntry
                {
                    PlayerName = "Player",
                    Score = _gameVm.FinalScore,
                    KillCount = _gameVm.FinalKillCount,
                    Level = _gameVm.FinalLevel,
                    SurvivalTime = _gameVm.FinalSurvivalTime,
                    Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
                });
            }
            catch { /* DB hatası sessizce geç */ }
        }

        private void ShowBossWarning()
        {
            _bossWarningTimer = 3.0;
        }

        // === BUTON EVENT'LERİ ===
        private void TogglePause()
        {
            if (_engine.State == GameState.LevelUp || _engine.State == GameState.GameOver
                || _engine.State == GameState.PlayerDying) return;

            if (_engine.State == GameState.Paused)
            {
                // Pause ekranından dönünce güncellenmiş ayarları motora ve view'e aktar
                _engine.DashEnabled = _mainVm.DashEnabled;
                _engine.AutoAimEnabled = _mainVm.AutoAimEnabled;
                _engine.ScreenShakeEnabled = _mainVm.ScreenShakeEnabled;
                _engine.DamagePopupEnabled = _mainVm.DamagePopupEnabled;
                _engine.CritPopupEnabled = _mainVm.CritPopupEnabled;
                _engine.ShadowQuality = _mainVm.ShadowQuality;
                _engine.FxQuality = _mainVm.FxQuality;

                _inputService.Bindings = new Dictionary<string, Key>(_mainVm.KeyBindings);
                ApplyBrightness();

                _engine.ResumeGame();
                PauseOverlay.Visibility = Visibility.Collapsed;
                _gameVm.IsPaused = false;
            }
            else
            {
                _inputService.ClearKeys();
                _engine.PauseGame();
                PauseOverlay.Visibility = Visibility.Visible;
                _gameVm.IsPaused = true;
            }
        }

        private void PauseBtn_Click(object sender, RoutedEventArgs e) => TogglePause();

        private void Resume_Click(object sender, RoutedEventArgs e)
        {
            if (_engine.State == GameState.Paused)
            {
                TogglePause();
            }
        }

        private void ApplyBrightness()
        {
            double b = _mainVm.Brightness; // 0 to 100, default 70
            if (b < 50)
            {
                BrightnessOverlay.Fill = new SolidColorBrush(Colors.Black);
                BrightnessOverlay.Opacity = (50 - b) / 50.0 * 0.85; // Max 85% black
            }
            else
            {
                BrightnessOverlay.Fill = new SolidColorBrush(Colors.White);
                BrightnessOverlay.Opacity = (b - 50) / 50.0 * 0.25; // Max 25% white
            }
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            _mainVm.RequestNavigateToSettings();
        }

        private void Restart_Click(object sender, RoutedEventArgs e)
        {
            GameOverOverlay.Visibility = Visibility.Collapsed;
            GameCanvas.Children.Clear();
            MiniMapCanvas.Children.Clear();
            _enemyShapes.Clear();
            _enemyShapeTypes.Clear();
            _shadowShapes.Clear();
            _projShapes.Clear();
            _enemyProjShapes.Clear();
            _xpShapes.Clear();
            _particleShapes.Clear();
            _popupTexts.Clear();
            _bossHpBars.Clear();
            _mapBorderLines.Clear();
            _backgroundRect = null;
            _backgroundBrush = null;
            _vignetteRect = null;
            _playerCanvas = null;
            _playerImage = null;
            _playerRotation = null;
            _minimapPlayerDot = null;
            _minimapEnemyDots.Clear();
            _minimapCamRect = null;
            _lastHp = -1;
            _lastScore = -1;
            _lastKills = -1;
            _lastXp = -1;
            _lowHealthActive = false;
            LowHealthVignette.BeginAnimation(UIElement.OpacityProperty, null);
            LowHealthVignette.Opacity = 0;
            LowHealthVignette.Visibility = Visibility.Collapsed;
            _floorCreated = false;
            _poolsCreated = false;
            _engine.SetViewport(GameCanvas.ActualWidth, GameCanvas.ActualHeight);
            _gameVm.StartGame();
        }

        private void MainMenu_Click(object sender, RoutedEventArgs e)
        {
            _gameVm.StopGame();
            _mainVm.RequestNavigateToMainMenu();
        }
    }
}
