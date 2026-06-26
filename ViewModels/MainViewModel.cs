using System;
using System.Windows.Input;
using SurvivalArena.Enums;
using SurvivalArena.Helpers;
using SurvivalArena.Services;

namespace SurvivalArena.ViewModels
{
    /// <summary>
    /// Ana ViewModel. Ekranlar arası navigasyonu yönetir.
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        private readonly AudioService _audioService = new();
        private readonly DatabaseService _databaseService = new();
        private object? _currentView;
        private DifficultyLevel _difficulty = DifficultyLevel.Normal;

        // Oyun toggle'ları
        private bool _dashEnabled = true;
        private bool _autoAimEnabled = true;
        private bool _damagePopupEnabled = true;
        private bool _critPopupEnabled = true;
        private bool _screenShakeEnabled = true;

        // Görüntü ayarları
        private int _selectedResolutionIndex = 2;   // 0=720p, 1=900p, 2=1080p, 3=1440p
        private int _selectedWindowMode = 2;         // 0=Pencere, 1=Sınırsız, 2=Tam Ekran
        private double _brightness = 70.0;

        // Tuş atamaları
        private Dictionary<string, Key> _keyBindings = new()
        {
            { "Up", Key.W }, { "Down", Key.S }, { "Left", Key.A }, { "Right", Key.D },
            { "Dash", Key.LeftShift }, { "Fire", Key.Space }, { "Pause", Key.Escape }
        };

        public object? CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public DifficultyLevel Difficulty
        {
            get => _difficulty;
            set => SetProperty(ref _difficulty, value);
        }

        // === Oyun Toggle Ayarları ===
        public bool DashEnabled
        {
            get => _dashEnabled;
            set => SetProperty(ref _dashEnabled, value);
        }

        public bool AutoAimEnabled
        {
            get => _autoAimEnabled;
            set => SetProperty(ref _autoAimEnabled, value);
        }

        public bool DamagePopupEnabled
        {
            get => _damagePopupEnabled;
            set => SetProperty(ref _damagePopupEnabled, value);
        }

        public bool CritPopupEnabled
        {
            get => _critPopupEnabled;
            set => SetProperty(ref _critPopupEnabled, value);
        }

        public bool ScreenShakeEnabled
        {
            get => _screenShakeEnabled;
            set => SetProperty(ref _screenShakeEnabled, value);
        }

        // === Görüntü Ayarları ===
        public int SelectedResolutionIndex
        {
            get => _selectedResolutionIndex;
            set => SetProperty(ref _selectedResolutionIndex, value);
        }

        public int SelectedWindowMode
        {
            get => _selectedWindowMode;
            set => SetProperty(ref _selectedWindowMode, value);
        }

        public double Brightness
        {
            get => _brightness;
            set => SetProperty(ref _brightness, value);
        }

        // 0=Düşük, 1=Orta, 2=Yüksek
        private int _shadowQuality = 2;
        public int ShadowQuality
        {
            get => _shadowQuality;
            set => SetProperty(ref _shadowQuality, value);
        }

        // 0=Düşük, 1=Orta, 2=Yüksek
        private int _fxQuality = 2;
        public int FxQuality
        {
            get => _fxQuality;
            set => SetProperty(ref _fxQuality, value);
        }

        public Dictionary<string, Key> KeyBindings
        {
            get => _keyBindings;
            set => SetProperty(ref _keyBindings, value);
        }

        public AudioService AudioService => _audioService;
        public DatabaseService DatabaseService => _databaseService;

        // Navigation events (Views bu event'leri dinleyerek geçiş yapar)
        public event Action? NavigateToMainMenu;
        public event Action? NavigateToGame;
        public event Action? NavigateToSettings;
        public event Action? NavigateToLeaderboard;

        public ICommand StartGameCommand { get; }
        public ICommand OpenSettingsCommand { get; }
        public ICommand OpenLeaderboardCommand { get; }
        public ICommand ExitCommand { get; }
        public ICommand GoToMainMenuCommand { get; }

        // Public navigation methods (event'ler sadece sınıf içinden tetiklenebilir)
        public void RequestNavigateToMainMenu() => NavigateToMainMenu?.Invoke();
        public void RequestNavigateToGame() => NavigateToGame?.Invoke();
        public void RequestNavigateToSettings() => NavigateToSettings?.Invoke();
        public void RequestNavigateToLeaderboard() => NavigateToLeaderboard?.Invoke();

        public MainViewModel()
        {
            StartGameCommand = new RelayCommand(() =>
            {
                _audioService.PlayClick();
                NavigateToGame?.Invoke();
            });

            OpenSettingsCommand = new RelayCommand(() =>
            {
                _audioService.PlayClick();
                NavigateToSettings?.Invoke();
            });

            OpenLeaderboardCommand = new RelayCommand(() =>
            {
                _audioService.PlayClick();
                NavigateToLeaderboard?.Invoke();
            });

            ExitCommand = new RelayCommand(() =>
            {
                System.Windows.Application.Current.Shutdown();
            });

            GoToMainMenuCommand = new RelayCommand(() =>
            {
                _audioService.PlayClick();
                NavigateToMainMenu?.Invoke();
            });
        }
    }
}
