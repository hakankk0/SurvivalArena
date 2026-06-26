using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using SurvivalArena.Enums;
using SurvivalArena.ViewModels;

namespace SurvivalArena.Views
{
    /// <summary>
    /// Dark gothic fantasy ayarlar overlay penceresi.
    /// Modal olarak açılır, ana menü üstünde görünür.
    /// </summary>
    public partial class SettingsWindow : Window
    {
        private readonly MainViewModel _viewModel;

        // ── Animasyon Sabitleri ──
        private const int OverlayFadeDurationMs = 150;
        private const int PanelScaleDurationMs = 200;
        private const int TabFadeDurationMs = 150;
        private const double PanelScaleFrom = 0.8;
        private const double PanelScaleTo = 1.0;

        // ── Tab Durumu ──
        private const int TabSesIndex = 0;
        private const int TabOyunIndex = 1;
        private const int TabGoruntuIndex = 2;
        private const int TabKontrolIndex = 3;
        private int _activeTab = TabSesIndex;

        // ── Segment Seçimleri ──
        private DifficultyLevel _selectedDifficulty;
        private int _selectedWindowMode = 2;   // 0=Pencere, 1=Sınırsız, 2=Tam Ekran
        private int _selectedShadowQuality = 2; // 0=Düşük, 1=Orta, 2=Yüksek
        private int _selectedFxQuality = 2;

        // ── Çözünürlük Sabitleri ──
        private static readonly int[][] Resolutions = new[]
        {
            new[] { 1280, 720 },
            new[] { 1600, 900 },
            new[] { 1920, 1080 },
            new[] { 2560, 1440 }
        };

        // ── Tuş Atamaları ──
        private Button? _waitingKeyButton;
        private readonly Dictionary<string, Key> _keyBindings = new()
        {
            { "Up", Key.W }, { "Down", Key.S }, { "Left", Key.A }, { "Right", Key.D },
            { "Dash", Key.LeftShift }, { "Fire", Key.Space }, { "Pause", Key.Escape }
        };
        private static readonly Dictionary<string, Key> DefaultKeyBindings = new()
        {
            { "Up", Key.W }, { "Down", Key.S }, { "Left", Key.A }, { "Right", Key.D },
            { "Dash", Key.LeftShift }, { "Fire", Key.Space }, { "Pause", Key.Escape }
        };

        // ── Varsayılan Slider Değerleri ──
        private const double DefaultMasterVolume = 80;
        private const double DefaultMusicVolume = 60;
        private const double DefaultSfxVolume = 90;
        private const double DefaultBrightness = 70;

        public SettingsWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _selectedDifficulty = viewModel.Difficulty;

            // Mevcut ses ayarlarını yükle
            SliderMaster.Value = viewModel.AudioService.MasterVolume * 100;
            SliderMusic.Value = viewModel.AudioService.MusicVolume * 100;
            SliderSfx.Value = viewModel.AudioService.SfxVolume * 100;
            ToggleSound.IsChecked = !viewModel.AudioService.IsMuted;

            // Oyun toggle'larını yükle
            ToggleAutoAim.IsChecked = viewModel.AutoAimEnabled;
            ToggleDash.IsChecked = viewModel.DashEnabled;
            ToggleDmg.IsChecked = viewModel.DamagePopupEnabled;
            ToggleCrit.IsChecked = viewModel.CritPopupEnabled;
            ToggleShake.IsChecked = viewModel.ScreenShakeEnabled;

            // Görüntü ayarlarını yükle
            CmbResolution.SelectedIndex = viewModel.SelectedResolutionIndex;
            _selectedWindowMode = viewModel.SelectedWindowMode;
            SliderBrightness.Value = viewModel.Brightness;
            _selectedShadowQuality = viewModel.ShadowQuality;
            _selectedFxQuality = viewModel.FxQuality;

            // Tuş atamalarını yükle ve butonları güncelle
            foreach (var kvp in viewModel.KeyBindings)
            {
                _keyBindings[kvp.Key] = kvp.Value;
                var btn = FindKeyButton(kvp.Key);
                if (btn != null) btn.Content = KeyToDisplayName(kvp.Value);
            }

            UpdateDifficultyButtons();
            UpdateWindowModeButtons();
            UpdateShadowButtons();
            UpdateFxButtons();
        }

        // ═══════════════════════════════════════════
        //  YAŞAM DÖNGÜSÜ & ANİMASYON
        // ═══════════════════════════════════════════

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Overlay fade in
            var overlayFade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(OverlayFadeDurationMs));
            OverlayBg.BeginAnimation(OpacityProperty, overlayFade);

            // Panel scale in
            var scaleX = new DoubleAnimation(PanelScaleFrom, PanelScaleTo,
                TimeSpan.FromMilliseconds(PanelScaleDurationMs))
            { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } };
            var scaleY = new DoubleAnimation(PanelScaleFrom, PanelScaleTo,
                TimeSpan.FromMilliseconds(PanelScaleDurationMs))
            { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } };

            PanelScale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleX);
            PanelScale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleY);

            // Panel fade in
            MainPanel.Opacity = 0;
            var panelFade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(PanelScaleDurationMs));
            MainPanel.BeginAnimation(OpacityProperty, panelFade);
        }

        // ═══════════════════════════════════════════
        //  KLAVYE
        // ═══════════════════════════════════════════

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            // Tuş atama modunda mı?
            if (_waitingKeyButton != null)
            {
                var tag = _waitingKeyButton.Tag?.ToString();
                if (tag != null && _keyBindings.ContainsKey(tag))
                {
                    _keyBindings[tag] = e.Key;
                    _waitingKeyButton.Content = KeyToDisplayName(e.Key);
                    _waitingKeyButton.BorderBrush = FindResource("SettingsKeyBorderBrush") as Brush;
                }
                _waitingKeyButton = null;
                e.Handled = true;
                return;
            }

            if (e.Key == Key.Escape)
            {
                CloseWithoutSaving();
                e.Handled = true;
            }
        }

        // ═══════════════════════════════════════════
        //  TAB NAVİGASYONU
        // ═══════════════════════════════════════════

        private void SwitchTab(int index)
        {
            if (_activeTab == index) return;
            _activeTab = index;

            var tabs = new[] { TabSes, TabOyun, TabGoruntu, TabKontrol };
            var panels = new UIElement[] { PanelSes, PanelOyun, PanelGoruntu, PanelKontrol };
            var activeStyle = FindResource("SettingsTabActive") as Style;
            var inactiveStyle = FindResource("SettingsTabInactive") as Style;

            for (int i = 0; i < tabs.Length; i++)
            {
                tabs[i].Style = i == index ? activeStyle : inactiveStyle;

                if (i == index)
                {
                    panels[i].Visibility = Visibility.Visible;
                    panels[i].Opacity = 0;
                    var fade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(TabFadeDurationMs));
                    panels[i].BeginAnimation(OpacityProperty, fade);
                }
                else
                {
                    panels[i].Visibility = Visibility.Collapsed;
                }
            }
        }

        private void TabSes_Click(object sender, RoutedEventArgs e) => SwitchTab(TabSesIndex);
        private void TabOyun_Click(object sender, RoutedEventArgs e) => SwitchTab(TabOyunIndex);
        private void TabGoruntu_Click(object sender, RoutedEventArgs e) => SwitchTab(TabGoruntuIndex);
        private void TabKontrol_Click(object sender, RoutedEventArgs e) => SwitchTab(TabKontrolIndex);

        // ═══════════════════════════════════════════
        //  SLIDER'LAR
        // ═══════════════════════════════════════════

        private void SliderMaster_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (LblMaster != null) LblMaster.Text = $"{(int)e.NewValue}%";
        }

        private void SliderMusic_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (LblMusic != null) LblMusic.Text = $"{(int)e.NewValue}%";
        }

        private void SliderSfx_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (LblSfx != null) LblSfx.Text = $"{(int)e.NewValue}%";
        }

        private void SliderBrightness_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (LblBrightness != null) LblBrightness.Text = $"{(int)e.NewValue}%";
        }

        // ═══════════════════════════════════════════
        //  ZORLUK SEÇİMİ
        // ═══════════════════════════════════════════

        private void DiffEasy_Click(object sender, RoutedEventArgs e) { _selectedDifficulty = DifficultyLevel.Easy; UpdateDifficultyButtons(); }
        private void DiffNormal_Click(object sender, RoutedEventArgs e) { _selectedDifficulty = DifficultyLevel.Normal; UpdateDifficultyButtons(); }
        private void DiffHard_Click(object sender, RoutedEventArgs e) { _selectedDifficulty = DifficultyLevel.Hard; UpdateDifficultyButtons(); }
        private void DiffHell_Click(object sender, RoutedEventArgs e) { _selectedDifficulty = DifficultyLevel.Hell; UpdateDifficultyButtons(); }

        private void UpdateDifficultyButtons()
        {
            var active = FindResource("SettingsSegmentActive") as Style;
            var inactive = FindResource("SettingsSegmentInactive") as Style;
            DiffEasy.Style = _selectedDifficulty == DifficultyLevel.Easy ? active : inactive;
            DiffNormal.Style = _selectedDifficulty == DifficultyLevel.Normal ? active : inactive;
            DiffHard.Style = _selectedDifficulty == DifficultyLevel.Hard ? active : inactive;
            DiffHell.Style = _selectedDifficulty == DifficultyLevel.Hell ? active : inactive;
        }

        // ═══════════════════════════════════════════
        //  PENCERE MODU SEÇİMİ
        // ═══════════════════════════════════════════

        private void WndWindowed_Click(object sender, RoutedEventArgs e) { _selectedWindowMode = 0; UpdateWindowModeButtons(); }
        private void WndBorderless_Click(object sender, RoutedEventArgs e) { _selectedWindowMode = 1; UpdateWindowModeButtons(); }
        private void WndFullscreen_Click(object sender, RoutedEventArgs e) { _selectedWindowMode = 2; UpdateWindowModeButtons(); }

        private void UpdateWindowModeButtons()
        {
            var active = FindResource("SettingsSegmentActive") as Style;
            var inactive = FindResource("SettingsSegmentInactive") as Style;
            WndWindowed.Style = _selectedWindowMode == 0 ? active : inactive;
            WndBorderless.Style = _selectedWindowMode == 1 ? active : inactive;
            WndFullscreen.Style = _selectedWindowMode == 2 ? active : inactive;
        }

        // ═══════════════════════════════════════════
        //  GÖLGE / EFEKT KALİTESİ
        // ═══════════════════════════════════════════

        private void ShadowLow_Click(object sender, RoutedEventArgs e) { _selectedShadowQuality = 0; UpdateShadowButtons(); }
        private void ShadowMed_Click(object sender, RoutedEventArgs e) { _selectedShadowQuality = 1; UpdateShadowButtons(); }
        private void ShadowHigh_Click(object sender, RoutedEventArgs e) { _selectedShadowQuality = 2; UpdateShadowButtons(); }

        private void UpdateShadowButtons()
        {
            var active = FindResource("SettingsSegmentActive") as Style;
            var inactive = FindResource("SettingsSegmentInactive") as Style;
            ShadowLow.Style = _selectedShadowQuality == 0 ? active : inactive;
            ShadowMed.Style = _selectedShadowQuality == 1 ? active : inactive;
            ShadowHigh.Style = _selectedShadowQuality == 2 ? active : inactive;
        }

        private void FxLow_Click(object sender, RoutedEventArgs e) { _selectedFxQuality = 0; UpdateFxButtons(); }
        private void FxMed_Click(object sender, RoutedEventArgs e) { _selectedFxQuality = 1; UpdateFxButtons(); }
        private void FxHigh_Click(object sender, RoutedEventArgs e) { _selectedFxQuality = 2; UpdateFxButtons(); }

        private void UpdateFxButtons()
        {
            var active = FindResource("SettingsSegmentActive") as Style;
            var inactive = FindResource("SettingsSegmentInactive") as Style;
            FxLow.Style = _selectedFxQuality == 0 ? active : inactive;
            FxMed.Style = _selectedFxQuality == 1 ? active : inactive;
            FxHigh.Style = _selectedFxQuality == 2 ? active : inactive;
        }

        // ═══════════════════════════════════════════
        //  TUŞ ATAMA (KEY BINDING)
        // ═══════════════════════════════════════════

        private void KeyBind_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                _waitingKeyButton = btn;
                btn.Content = "...";
                btn.BorderBrush = new SolidColorBrush((Color)FindResource("SettingsRedAccent"));
            }
        }

        private void KeyReset_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string tag)
            {
                if (DefaultKeyBindings.TryGetValue(tag, out var defaultKey))
                {
                    _keyBindings[tag] = defaultKey;
                    var keyButton = FindKeyButton(tag);
                    if (keyButton != null) keyButton.Content = KeyToDisplayName(defaultKey);
                }
            }
        }

        private Button? FindKeyButton(string tag) => tag switch
        {
            "Up" => BtnKeyUp, "Down" => BtnKeyDown, "Left" => KeyLeft, "Right" => KeyRight,
            "Dash" => KeyDash, "Fire" => KeyFire, "Pause" => KeyPause, _ => null
        };

        private static string KeyToDisplayName(Key key) => key switch
        {
            Key.LeftShift or Key.RightShift => "SHIFT",
            Key.Space => "SPACE",
            Key.Escape => "ESC",
            Key.LeftCtrl or Key.RightCtrl => "CTRL",
            Key.LeftAlt or Key.RightAlt => "ALT",
            Key.Tab => "TAB",
            Key.Enter or Key.Return => "ENTER",
            _ => key.ToString().ToUpperInvariant()
        };

        // ═══════════════════════════════════════════
        //  KAYDET / VARSAYILANLAR / KAPAT
        // ═══════════════════════════════════════════

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // === Ses ayarları ===
            _viewModel.AudioService.MasterVolume = SliderMaster.Value / 100.0;
            _viewModel.AudioService.MusicVolume = SliderMusic.Value / 100.0;
            _viewModel.AudioService.SfxVolume = SliderSfx.Value / 100.0;
            _viewModel.AudioService.IsMuted = ToggleSound.IsChecked != true;

            // === Zorluk ===
            _viewModel.Difficulty = _selectedDifficulty;

            // === Oyun toggle'ları ===
            _viewModel.AutoAimEnabled = ToggleAutoAim.IsChecked == true;
            _viewModel.DashEnabled = ToggleDash.IsChecked == true;
            _viewModel.DamagePopupEnabled = ToggleDmg.IsChecked == true;
            _viewModel.CritPopupEnabled = ToggleCrit.IsChecked == true;
            _viewModel.ScreenShakeEnabled = ToggleShake.IsChecked == true;

            // === Görüntü ayarları ===
            _viewModel.SelectedResolutionIndex = CmbResolution.SelectedIndex;
            _viewModel.SelectedWindowMode = _selectedWindowMode;
            _viewModel.Brightness = SliderBrightness.Value;
            _viewModel.ShadowQuality = _selectedShadowQuality;
            _viewModel.FxQuality = _selectedFxQuality;

            // === Tuş atamaları ===
            _viewModel.KeyBindings = new Dictionary<string, Key>(_keyBindings);

            // Çözünürlük ve pencere modunu uygula
            ApplyDisplaySettings();

            _viewModel.AudioService.PlayClick();
            DialogResult = true;
            Close();
        }

        /// <summary>
        /// Çözünürlük ve pencere modunu ana pencereye uygular.
        /// </summary>
        private void ApplyDisplaySettings()
        {
            var mainWindow = Owner;
            if (mainWindow == null) return;

            int resIndex = CmbResolution.SelectedIndex;
            if (resIndex < 0 || resIndex >= Resolutions.Length) resIndex = 2;
            int width = Resolutions[resIndex][0];
            int height = Resolutions[resIndex][1];

            switch (_selectedWindowMode)
            {
                case 0: // Pencere
                    mainWindow.WindowState = WindowState.Normal;
                    mainWindow.WindowStyle = WindowStyle.SingleBorderWindow;
                    mainWindow.ResizeMode = ResizeMode.CanResize;
                    mainWindow.Width = width;
                    mainWindow.Height = height;
                    CenterWindow(mainWindow);
                    break;

                case 1: // Sınırsız (Borderless)
                    mainWindow.WindowStyle = WindowStyle.None;
                    mainWindow.ResizeMode = ResizeMode.NoResize;
                    mainWindow.Width = width;
                    mainWindow.Height = height;
                    mainWindow.WindowState = WindowState.Normal;
                    CenterWindow(mainWindow);
                    break;

                case 2: // Tam Ekran
                    mainWindow.WindowStyle = WindowStyle.None;
                    mainWindow.ResizeMode = ResizeMode.NoResize;
                    mainWindow.WindowState = WindowState.Maximized;
                    break;
            }
        }

        private static void CenterWindow(Window window)
        {
            var screen = SystemParameters.WorkArea;
            window.Left = (screen.Width - window.Width) / 2;
            window.Top = (screen.Height - window.Height) / 2;
        }

        private void Defaults_Click(object sender, RoutedEventArgs e)
        {
            // Slider'ları varsayılana döndür
            SliderMaster.Value = DefaultMasterVolume;
            SliderMusic.Value = DefaultMusicVolume;
            SliderSfx.Value = DefaultSfxVolume;
            SliderBrightness.Value = DefaultBrightness;

            // Toggle'ları aç
            ToggleSound.IsChecked = true;
            ToggleMusic.IsChecked = true;
            ToggleAutoAim.IsChecked = true;
            ToggleDash.IsChecked = true;
            ToggleDmg.IsChecked = true;
            ToggleCrit.IsChecked = true;
            ToggleShake.IsChecked = true;
            ToggleVsync.IsChecked = true;

            // Zorluk → Normal
            _selectedDifficulty = DifficultyLevel.Normal;
            UpdateDifficultyButtons();

            // Pencere modu → Tam Ekran
            _selectedWindowMode = 2;
            UpdateWindowModeButtons();

            // Kalite → Yüksek
            _selectedShadowQuality = 2;
            UpdateShadowButtons();
            _selectedFxQuality = 2;
            UpdateFxButtons();

            // Çözünürlük → 1920x1080
            CmbResolution.SelectedIndex = 2;

            // Tuş atamaları → varsayılan
            foreach (var kvp in DefaultKeyBindings)
            {
                _keyBindings[kvp.Key] = kvp.Value;
                var btn = FindKeyButton(kvp.Key);
                if (btn != null) btn.Content = KeyToDisplayName(kvp.Value);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e) => CloseWithoutSaving();

        private void Overlay_Click(object sender, MouseButtonEventArgs e)
        {
            // Panel dışına tıklayınca kapat
            if (e.OriginalSource == OverlayBg || e.OriginalSource == OverlayRoot)
                CloseWithoutSaving();
        }

        private void CloseWithoutSaving()
        {
            DialogResult = false;
            Close();
        }
    }
}
