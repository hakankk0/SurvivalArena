using System;
using System.Collections.Generic;
using IOPath = System.IO.Path;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using SurvivalArena.Constants;
using SurvivalArena.Enums;

namespace SurvivalArena.Helpers
{
    /// <summary>
    /// WPF Path/Geometry ile vektörel karakter çizimleri + Sprite cache sistemi.
    /// v3: PNG sprite cache ve ImageBrush sistemi eklendi.
    /// </summary>
    public static class EntityRenderer
    {
        // Sprite cache: her düşman türü için BitmapImage
        private static readonly Dictionary<EnemyType, BitmapImage> _spriteCache = new();
        private static readonly Dictionary<EnemyType, ImageBrush> _spriteBrushCache = new();
        private static bool _spritesLoaded;

        // Player sprite cache
        private static ImageBrush? _playerSpriteBrush;

        /// <summary>Tüm sprite'ları uygulama başında yükler ve cache'ler.</summary>
        public static void LoadSprites()
        {
            if (_spritesLoaded) return;

            LoadSprite(EnemyType.Normal, GameConstants.SPRITE_SKELETON);
            LoadSprite(EnemyType.Fast, GameConstants.SPRITE_SLIME);
            LoadSprite(EnemyType.Tank, GameConstants.SPRITE_DEMON);
            LoadSprite(EnemyType.Mage, GameConstants.SPRITE_MAGE);
            LoadSprite(EnemyType.Boss, GameConstants.SPRITE_BOSS);

            _spritesLoaded = true;
        }

        private static void LoadSprite(EnemyType type, string relativePath)
        {
            try
            {
                string fullPath = IOPath.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath.Replace('/', '\\'));
                if (!System.IO.File.Exists(fullPath)) return;

                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();

                _spriteCache[type] = bitmap;

                var brush = new ImageBrush(bitmap)
                {
                    Stretch = Stretch.Uniform
                };
                brush.Freeze();
                _spriteBrushCache[type] = brush;
            }
            catch
            {
                // Sprite yüklenemezse vektörel fallback kullanılır
            }
        }

        /// <summary>Oyuncu sprite'ını pack URI'den yükler.</summary>
        public static ImageBrush? LoadPlayerSprite()
        {
            if (_playerSpriteBrush != null) return _playerSpriteBrush;
            try
            {
                var bitmap = new BitmapImage(
                    new Uri($"pack://application:,,,/{GameConstants.SPRITE_PLAYER}", UriKind.Absolute));
                bitmap.Freeze();
                _playerSpriteBrush = new ImageBrush(bitmap) { Stretch = Stretch.Uniform };
                _playerSpriteBrush.Freeze();
                return _playerSpriteBrush;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Cached player sprite brush'ı döndürür.</summary>
        public static ImageBrush? GetPlayerSpriteBrush() => _playerSpriteBrush;

        /// <summary>Düşman türüne göre ImageBrush döndürür. Sprite yoksa null.</summary>
        public static ImageBrush? GetSpriteBrush(EnemyType type)
        {
            if (_spriteBrushCache.TryGetValue(type, out var brush))
                return brush;
            return null;
        }

        /// <summary>Sprite yüklü mü kontrol eder.</summary>
        public static bool HasSprite(EnemyType type) => _spriteCache.ContainsKey(type);

        /// <summary>Düşman türüne göre glow rengi döndürür.</summary>
        public static Color GetGlowColor(EnemyType type)
        {
            return type switch
            {
                EnemyType.Fast => Color.FromRgb(0, 255, 100),
                EnemyType.Tank => Color.FromRgb(160, 60, 220),
                EnemyType.Mage => Color.FromRgb(0, 180, 255),
                EnemyType.Boss => Color.FromRgb(255, 30, 30),
                _ => Color.FromRgb(200, 200, 200)
            };
        }

        /// <summary>Düşman türüne göre glow yarıçapı döndürür.</summary>
        public static double GetGlowRadius(EnemyType type)
        {
            return type switch
            {
                EnemyType.Fast => 8.0,
                EnemyType.Tank => 10.0,
                EnemyType.Mage => 10.0,
                EnemyType.Boss => 18.0,
                _ => 6.0
            };
        }

        // === OYUNCU: Zırhlı savaşçı silüeti ===
        public static Canvas CreatePlayer(double size)
        {
            var canvas = new Canvas { Width = size, Height = size };
            double s = size;

            // Gövde (zırh)
            var body = new Path
            {
                Data = Geometry.Parse($"M {s*0.5},{s*0.1} L {s*0.8},{s*0.35} L {s*0.75},{s*0.7} L {s*0.6},{s*0.9} L {s*0.4},{s*0.9} L {s*0.25},{s*0.7} L {s*0.2},{s*0.35} Z"),
                Fill = new SolidColorBrush(Color.FromRgb(0, 140, 220)),
                Stroke = new SolidColorBrush(Color.FromRgb(0, 212, 255)),
                StrokeThickness = 1.5
            };

            // Vizör (gözler)
            var visor = new Path
            {
                Data = Geometry.Parse($"M {s*0.3},{s*0.3} L {s*0.7},{s*0.3} L {s*0.65},{s*0.42} L {s*0.35},{s*0.42} Z"),
                Fill = new SolidColorBrush(Color.FromRgb(0, 255, 255)),
            };

            // Omuz parçaları
            var shoulderL = new Rectangle { Width = s*0.12, Height = s*0.15, Fill = new SolidColorBrush(Color.FromRgb(0, 100, 180)), RadiusX = 2, RadiusY = 2 };
            Canvas.SetLeft(shoulderL, s*0.1); Canvas.SetTop(shoulderL, s*0.3);

            var shoulderR = new Rectangle { Width = s*0.12, Height = s*0.15, Fill = new SolidColorBrush(Color.FromRgb(0, 100, 180)), RadiusX = 2, RadiusY = 2 };
            Canvas.SetLeft(shoulderR, s*0.78); Canvas.SetTop(shoulderR, s*0.3);

            // Enerji çekirdek
            var core = new Ellipse { Width = s*0.15, Height = s*0.15, Fill = new SolidColorBrush(Color.FromRgb(100, 220, 255)) };
            Canvas.SetLeft(core, s*0.425); Canvas.SetTop(core, s*0.5);

            canvas.Children.Add(body);
            canvas.Children.Add(visor);
            canvas.Children.Add(shoulderL);
            canvas.Children.Add(shoulderR);
            canvas.Children.Add(core);

            return canvas;
        }

        // === NORMAL DÜŞMAN: İskelet/undead silüeti ===
        public static Canvas CreateNormalEnemy(double size)
        {
            var canvas = new Canvas { Width = size, Height = size };
            double s = size;

            // Gövde
            var body = new Path
            {
                Data = Geometry.Parse($"M {s*0.5},{s*0.05} L {s*0.85},{s*0.3} L {s*0.8},{s*0.75} L {s*0.65},{s*0.95} L {s*0.35},{s*0.95} L {s*0.2},{s*0.75} L {s*0.15},{s*0.3} Z"),
                Fill = new SolidColorBrush(Color.FromRgb(0, 150, 60)),
                Stroke = new SolidColorBrush(Color.FromRgb(0, 220, 80)),
                StrokeThickness = 1
            };

            // Gözler (korkutucu)
            var eyeL = new Ellipse { Width = s*0.15, Height = s*0.18, Fill = new SolidColorBrush(Color.FromRgb(255, 50, 50)) };
            Canvas.SetLeft(eyeL, s*0.22); Canvas.SetTop(eyeL, s*0.25);

            var eyeR = new Ellipse { Width = s*0.15, Height = s*0.18, Fill = new SolidColorBrush(Color.FromRgb(255, 50, 50)) };
            Canvas.SetLeft(eyeR, s*0.63); Canvas.SetTop(eyeR, s*0.25);

            // Ağız
            var mouth = new Path
            {
                Data = Geometry.Parse($"M {s*0.3},{s*0.55} L {s*0.4},{s*0.65} L {s*0.5},{s*0.55} L {s*0.6},{s*0.65} L {s*0.7},{s*0.55}"),
                Stroke = new SolidColorBrush(Color.FromRgb(0, 100, 40)),
                StrokeThickness = 1.5,
                Fill = Brushes.Transparent
            };

            canvas.Children.Add(body);
            canvas.Children.Add(eyeL);
            canvas.Children.Add(eyeR);
            canvas.Children.Add(mouth);
            return canvas;
        }

        // === FAST DÜŞMAN: Yarasa/böcek ===
        public static Canvas CreateFastEnemy(double size)
        {
            var canvas = new Canvas { Width = size, Height = size };
            double s = size;

            // Kanat sol
            var wingL = new Path
            {
                Data = Geometry.Parse($"M {s*0.5},{s*0.3} L {s*0.05},{s*0.15} L {s*0.1},{s*0.5} L {s*0.3},{s*0.6} Z"),
                Fill = new SolidColorBrush(Color.FromRgb(200, 100, 0)),
                Stroke = new SolidColorBrush(Color.FromRgb(255, 160, 0)),
                StrokeThickness = 1
            };

            // Kanat sağ
            var wingR = new Path
            {
                Data = Geometry.Parse($"M {s*0.5},{s*0.3} L {s*0.95},{s*0.15} L {s*0.9},{s*0.5} L {s*0.7},{s*0.6} Z"),
                Fill = new SolidColorBrush(Color.FromRgb(200, 100, 0)),
                Stroke = new SolidColorBrush(Color.FromRgb(255, 160, 0)),
                StrokeThickness = 1
            };

            // Gövde
            var body = new Ellipse
            {
                Width = s * 0.35, Height = s * 0.5,
                Fill = new SolidColorBrush(Color.FromRgb(180, 80, 0))
            };
            Canvas.SetLeft(body, s*0.325); Canvas.SetTop(body, s*0.25);

            // Gözler
            var eyeL = new Ellipse { Width = s*0.12, Height = s*0.12, Fill = new SolidColorBrush(Color.FromRgb(255, 255, 0)) };
            Canvas.SetLeft(eyeL, s*0.33); Canvas.SetTop(eyeL, s*0.32);

            var eyeR = new Ellipse { Width = s*0.12, Height = s*0.12, Fill = new SolidColorBrush(Color.FromRgb(255, 255, 0)) };
            Canvas.SetLeft(eyeR, s*0.55); Canvas.SetTop(eyeR, s*0.32);

            canvas.Children.Add(wingL);
            canvas.Children.Add(wingR);
            canvas.Children.Add(body);
            canvas.Children.Add(eyeL);
            canvas.Children.Add(eyeR);
            return canvas;
        }

        // === TANK DÜŞMAN: Büyük golem ===
        public static Canvas CreateTankEnemy(double size)
        {
            var canvas = new Canvas { Width = size, Height = size };
            double s = size;

            // Gövde (büyük kare-si golem)
            var body = new Path
            {
                Data = Geometry.Parse($"M {s*0.2},{s*0.1} L {s*0.8},{s*0.1} L {s*0.9},{s*0.4} L {s*0.85},{s*0.85} L {s*0.65},{s*0.95} L {s*0.35},{s*0.95} L {s*0.15},{s*0.85} L {s*0.1},{s*0.4} Z"),
                Fill = new SolidColorBrush(Color.FromRgb(100, 30, 160)),
                Stroke = new SolidColorBrush(Color.FromRgb(160, 60, 220)),
                StrokeThickness = 2
            };

            // Gözler (tek büyük göz)
            var eye = new Ellipse
            {
                Width = s * 0.3, Height = s * 0.2,
                Fill = new SolidColorBrush(Color.FromRgb(220, 50, 255))
            };
            Canvas.SetLeft(eye, s*0.35); Canvas.SetTop(eye, s*0.25);

            // Göz bebeği
            var pupil = new Ellipse { Width = s*0.12, Height = s*0.12, Fill = new SolidColorBrush(Color.FromRgb(60, 0, 80)) };
            Canvas.SetLeft(pupil, s*0.44); Canvas.SetTop(pupil, s*0.29);

            // Çatlaklar
            var crack = new Path
            {
                Data = Geometry.Parse($"M {s*0.3},{s*0.5} L {s*0.4},{s*0.6} L {s*0.35},{s*0.75} M {s*0.6},{s*0.55} L {s*0.7},{s*0.7}"),
                Stroke = new SolidColorBrush(Color.FromRgb(180, 80, 255)),
                StrokeThickness = 1
            };

            canvas.Children.Add(body);
            canvas.Children.Add(eye);
            canvas.Children.Add(pupil);
            canvas.Children.Add(crack);
            return canvas;
        }

        // === BOSS: Büyük şeytan ===
        public static Canvas CreateBoss(double size)
        {
            var canvas = new Canvas { Width = size, Height = size };
            double s = size;

            // Boynuzlar
            var hornL = new Path
            {
                Data = Geometry.Parse($"M {s*0.25},{s*0.25} L {s*0.1},{s*0.02} L {s*0.2},{s*0.18}"),
                Fill = new SolidColorBrush(Color.FromRgb(180, 0, 0)),
                Stroke = new SolidColorBrush(Color.FromRgb(255, 50, 50)),
                StrokeThickness = 1
            };
            var hornR = new Path
            {
                Data = Geometry.Parse($"M {s*0.75},{s*0.25} L {s*0.9},{s*0.02} L {s*0.8},{s*0.18}"),
                Fill = new SolidColorBrush(Color.FromRgb(180, 0, 0)),
                Stroke = new SolidColorBrush(Color.FromRgb(255, 50, 50)),
                StrokeThickness = 1
            };

            // Gövde
            var body = new Path
            {
                Data = Geometry.Parse($"M {s*0.5},{s*0.15} L {s*0.85},{s*0.35} L {s*0.9},{s*0.65} L {s*0.75},{s*0.9} L {s*0.6},{s*0.97} L {s*0.4},{s*0.97} L {s*0.25},{s*0.9} L {s*0.1},{s*0.65} L {s*0.15},{s*0.35} Z"),
                Fill = new SolidColorBrush(Color.FromRgb(160, 10, 10)),
                Stroke = new SolidColorBrush(Color.FromRgb(255, 30, 30)),
                StrokeThickness = 2
            };

            // Gözler (parlak)
            var eyeL = new Ellipse { Width = s*0.16, Height = s*0.14, Fill = new SolidColorBrush(Color.FromRgb(255, 200, 0)) };
            Canvas.SetLeft(eyeL, s*0.22); Canvas.SetTop(eyeL, s*0.3);

            var eyeR = new Ellipse { Width = s*0.16, Height = s*0.14, Fill = new SolidColorBrush(Color.FromRgb(255, 200, 0)) };
            Canvas.SetLeft(eyeR, s*0.62); Canvas.SetTop(eyeR, s*0.3);

            // Ağız
            var mouth = new Path
            {
                Data = Geometry.Parse($"M {s*0.25},{s*0.55} L {s*0.35},{s*0.7} L {s*0.45},{s*0.6} L {s*0.55},{s*0.7} L {s*0.65},{s*0.6} L {s*0.75},{s*0.7}"),
                Stroke = new SolidColorBrush(Color.FromRgb(255, 100, 0)),
                StrokeThickness = 2,
                Fill = Brushes.Transparent
            };

            // Enerji aura
            var aura = new Ellipse
            {
                Width = s * 0.5, Height = s * 0.2,
                Fill = new SolidColorBrush(Color.FromArgb(60, 255, 0, 0))
            };
            Canvas.SetLeft(aura, s * 0.25); Canvas.SetTop(aura, s * 0.75);

            canvas.Children.Add(hornL);
            canvas.Children.Add(hornR);
            canvas.Children.Add(body);
            canvas.Children.Add(eyeL);
            canvas.Children.Add(eyeR);
            canvas.Children.Add(mouth);
            canvas.Children.Add(aura);
            return canvas;
        }

        /// <summary>Düşman türüne göre uygun Canvas oluşturur (vektörel fallback).</summary>
        public static Canvas CreateEnemy(EnemyType type, double size)
        {
            return type switch
            {
                EnemyType.Fast => CreateFastEnemy(size),
                EnemyType.Tank => CreateTankEnemy(size),
                EnemyType.Mage => CreateNormalEnemy(size), // Mage fallback
                EnemyType.Boss => CreateBoss(size),
                _ => CreateNormalEnemy(size)
            };
        }

        /// <summary>Neon glow efekti uygular.</summary>
        public static void ApplyGlow(UIElement element, Color color, double radius = 12)
        {
            element.Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
                Color = color,
                BlurRadius = radius,
                ShadowDepth = 0,
                Opacity = 0.7
            };
        }
    }
}
