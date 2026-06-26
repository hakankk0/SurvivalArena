using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using SurvivalArena.Helpers;
using SurvivalArena.ViewModels;

namespace SurvivalArena.Views
{
    /// <summary>
    /// Dark gothic fantasy ana menü — parçacık sistemi, staggered buton animasyonları
    /// ve başlık pulse glow efekti içerir.
    /// </summary>
    public partial class MainMenu : UserControl
    {
        // ── Parçacık Sistemi Sabitleri ──
        private const int MaxParticleCount = 20;
        private const double MinParticleSize = 2.0;
        private const double MaxParticleSize = 4.0;
        private const double MinParticleSpeed = 0.4;
        private const double MaxParticleSpeed = 1.2;
        private const double MinDrift = -0.3;
        private const double MaxDrift = 0.3;
        private const double ParticleInitialOpacity = 0.9;
        private const double ParticleFadeRate = 0.004;

        // ── Animasyon Sabitleri ──
        private const int ButtonFadeDelayMs = 150;
        private const int ButtonFadeDurationMs = 400;
        private const double ButtonSlideDistance = 20.0;
        private const int TitlePulseDurationMs = 2500;
        private const double TitlePulseMinOpacity = 0.7;
        private const double TitlePulseMaxOpacity = 1.0;

        // ── Parçacık Renk Aralığı ──
        private static readonly Color ParticleColorStart = (Color)ColorConverter.ConvertFromString("#FF4400");
        private static readonly Color ParticleColorEnd = (Color)ColorConverter.ConvertFromString("#FF8800");

        private readonly List<ParticleData> _particles = new();
        private bool _isRendering;

        public MainMenu(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            Unloaded += OnUnloaded;
        }

        // ═══════════════════════════════════════════════════
        //  YAŞAM DÖNGÜSÜ
        // ═══════════════════════════════════════════════════

        private void MainMenu_Loaded(object sender, RoutedEventArgs e)
        {
            // Klavye olaylarını yakalamak için focus al
            Focus();

            // Staggered buton fade-in animasyonları
            AnimateButtonEntrance();

            // Başlık pulse glow animasyonu
            AnimateTitlePulse();

            // Parçacık sistemini başlat
            StartParticleSystem();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            StopParticleSystem();
        }

        // ═══════════════════════════════════════════════════
        //  KLAVYE & PENCERE SÜRÜKLEME
        // ═══════════════════════════════════════════════════

        private void MainMenu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                var result = MessageBox.Show(
                    "Oyundan çıkmak istediğinize emin misiniz?",
                    "Çıkış Onayı",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    Application.Current.Shutdown();
                }

                e.Handled = true;
            }
        }

        // ═══════════════════════════════════════════════════
        //  BUTON STAGGERED FADE-IN ANİMASYONU
        // ═══════════════════════════════════════════════════

        private void AnimateButtonEntrance()
        {
            var buttons = new[] { BtnStart, BtnSettings, BtnLeaderboard, BtnExit };

            for (int i = 0; i < buttons.Length; i++)
            {
                var button = buttons[i];
                var delay = TimeSpan.FromMilliseconds(i * ButtonFadeDelayMs);

                // Opacity: 0 → 1
                var fadeIn = new DoubleAnimation
                {
                    From = 0,
                    To = 1,
                    Duration = TimeSpan.FromMilliseconds(ButtonFadeDurationMs),
                    BeginTime = delay,
                    EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
                };

                // TranslateTransform Y: 20 → 0 (aşağıdan yukarı kayma)
                var slideUp = new DoubleAnimation
                {
                    From = ButtonSlideDistance,
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(ButtonFadeDurationMs),
                    BeginTime = delay,
                    EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
                };

                button.BeginAnimation(OpacityProperty, fadeIn);

                if (button.RenderTransform is TranslateTransform translate)
                {
                    translate.BeginAnimation(TranslateTransform.YProperty, slideUp);
                }
            }
        }

        // ═══════════════════════════════════════════════════
        //  BAŞLIK PULSE GLOW ANİMASYONU
        // ═══════════════════════════════════════════════════

        private void AnimateTitlePulse()
        {
            var pulseAnimation = new DoubleAnimation
            {
                From = TitlePulseMinOpacity,
                To = TitlePulseMaxOpacity,
                Duration = TimeSpan.FromMilliseconds(TitlePulseDurationMs),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
            };

            TitleSurvival.BeginAnimation(OpacityProperty, pulseAnimation);
        }

        // ═══════════════════════════════════════════════════
        //  PARÇACIK SİSTEMİ (CompositionTarget.Rendering)
        // ═══════════════════════════════════════════════════

        private void StartParticleSystem()
        {
            if (_isRendering) return;
            _isRendering = true;
            CompositionTarget.Rendering += OnRendering;
        }

        private void StopParticleSystem()
        {
            _isRendering = false;
            CompositionTarget.Rendering -= OnRendering;
            _particles.Clear();
            ParticleCanvas.Children.Clear();
        }

        private void OnRendering(object? sender, EventArgs e)
        {
            double canvasWidth = ParticleCanvas.ActualWidth;
            double canvasHeight = ParticleCanvas.ActualHeight;
            if (canvasWidth <= 0 || canvasHeight <= 0) return;

            // Eksik parçacıkları yeniden oluştur
            while (_particles.Count < MaxParticleCount)
            {
                SpawnParticle(canvasWidth, canvasHeight, spawnAtBottom: true);
            }

            // Parçacıkları güncelle (tersten döngü — silme güvenliği)
            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                var p = _particles[i];

                // Yukarı hareket + yatay sapma
                p.Y -= p.Speed;
                p.X += p.Drift;
                p.Opacity -= ParticleFadeRate;

                // Sınır kontrolü veya tamamen soldu mu
                if (p.Opacity <= 0 || p.Y < -10)
                {
                    ParticleCanvas.Children.Remove(p.Shape);
                    _particles.RemoveAt(i);
                    continue;
                }

                // Görsel güncelleme
                Canvas.SetLeft(p.Shape, p.X);
                Canvas.SetTop(p.Shape, p.Y);
                p.Shape.Opacity = p.Opacity;
            }
        }

        private void SpawnParticle(double canvasWidth, double canvasHeight, bool spawnAtBottom)
        {
            double size = MathHelper.RandomRange(MinParticleSize, MaxParticleSize);

            // Renk interpolasyonu: #FF4400 — #FF8800 arası
            double t = MathHelper.RandomRange(0, 1);
            byte r = (byte)(ParticleColorStart.R + (ParticleColorEnd.R - ParticleColorStart.R) * t);
            byte g = (byte)(ParticleColorStart.G + (ParticleColorEnd.G - ParticleColorStart.G) * t);
            byte b = (byte)(ParticleColorStart.B + (ParticleColorEnd.B - ParticleColorStart.B) * t);

            var ellipse = new Ellipse
            {
                Width = size,
                Height = size,
                Fill = new SolidColorBrush(Color.FromRgb(r, g, b)),
                Opacity = ParticleInitialOpacity,
                IsHitTestVisible = false
            };

            double x = MathHelper.RandomRange(0, canvasWidth);
            double y = spawnAtBottom
                ? MathHelper.RandomRange(canvasHeight * 0.85, canvasHeight)
                : MathHelper.RandomRange(0, canvasHeight);

            Canvas.SetLeft(ellipse, x);
            Canvas.SetTop(ellipse, y);
            ParticleCanvas.Children.Add(ellipse);

            _particles.Add(new ParticleData
            {
                Shape = ellipse,
                X = x,
                Y = y,
                Speed = MathHelper.RandomRange(MinParticleSpeed, MaxParticleSpeed),
                Drift = MathHelper.RandomRange(MinDrift, MaxDrift),
                Opacity = ParticleInitialOpacity
            });
        }

        // ═══════════════════════════════════════════════════
        //  PARÇACIK VERİ MODELİ
        // ═══════════════════════════════════════════════════

        /// <summary>
        /// Tek bir ateş parçacığının konum, hız ve görünürlük verisini tutar.
        /// </summary>
        private sealed class ParticleData
        {
            public Ellipse Shape { get; init; } = null!;
            public double X { get; set; }
            public double Y { get; set; }
            public double Speed { get; init; }
            public double Drift { get; init; }
            public double Opacity { get; set; }
        }
    }
}
