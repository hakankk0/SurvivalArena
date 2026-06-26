using System;
using System.Collections.Generic;
using System.Windows.Input;
using SurvivalArena.Helpers;
using SurvivalArena.Models;
using SurvivalArena.Services;

namespace SurvivalArena.ViewModels
{
    /// <summary>
    /// Oyun ekranı ViewModel'i. HUD verileri ve oyun durumu köprüsü.
    /// </summary>
    public class GameViewModel : BaseViewModel
    {
        private readonly GameEngine _engine;
        private double _healthPercent;
        private double _xpPercent;
        private int _level;
        private int _score;
        private string _timerText = "00:00";
        private int _killCount;
        private bool _isPaused;
        private bool _isLevelingUp;
        private bool _isGameOver;
        private double _currentHp;
        private double _maxHp;
        private int _xp;
        private int _xpToNext;
        private List<Upgrade>? _upgradeOptions;
        private bool _bossActive;

        public GameEngine Engine => _engine;

        // HUD Bindings
        public double HealthPercent { get => _healthPercent; set => SetProperty(ref _healthPercent, value); }
        public double XpPercent { get => _xpPercent; set => SetProperty(ref _xpPercent, value); }
        public int Level { get => _level; set => SetProperty(ref _level, value); }
        public int Score { get => _score; set => SetProperty(ref _score, value); }
        public string TimerText { get => _timerText; set => SetProperty(ref _timerText, value); }
        public int KillCount { get => _killCount; set => SetProperty(ref _killCount, value); }
        public bool IsPaused { get => _isPaused; set => SetProperty(ref _isPaused, value); }
        public bool IsLevelingUp { get => _isLevelingUp; set => SetProperty(ref _isLevelingUp, value); }
        public bool IsGameOver { get => _isGameOver; set => SetProperty(ref _isGameOver, value); }
        public double CurrentHp { get => _currentHp; set => SetProperty(ref _currentHp, value); }
        public double MaxHp { get => _maxHp; set => SetProperty(ref _maxHp, value); }
        public int Xp { get => _xp; set => SetProperty(ref _xp, value); }
        public int XpToNext { get => _xpToNext; set => SetProperty(ref _xpToNext, value); }
        public List<Upgrade>? UpgradeOptions { get => _upgradeOptions; set => SetProperty(ref _upgradeOptions, value); }
        public bool BossActive { get => _bossActive; set => SetProperty(ref _bossActive, value); }

        // Game Over verileri
        public double FinalSurvivalTime { get; private set; }
        public int FinalKillCount { get; private set; }
        public int FinalLevel { get; private set; }
        public int FinalScore { get; private set; }

        public ICommand PauseCommand { get; }
        public ICommand ResumeCommand { get; }
        public ICommand SelectUpgradeCommand { get; }

        public event Action? GameOverTriggered;

        public GameViewModel(InputService inputService, AudioService audioService)
        {
            _engine = new GameEngine(inputService, audioService);

            _engine.OnTick += UpdateHud;
            _engine.OnLevelUp += OnLevelUp;
            _engine.OnGameOver += OnGameOver;

            PauseCommand = new RelayCommand(() =>
            {
                if (IsPaused) { _engine.ResumeGame(); IsPaused = false; }
                else { _engine.PauseGame(); IsPaused = true; }
            });

            ResumeCommand = new RelayCommand(() =>
            {
                _engine.ResumeGame();
                IsPaused = false;
            });

            SelectUpgradeCommand = new RelayCommand(param =>
            {
                if (param is Upgrade upgrade)
                {
                    _engine.SelectUpgrade(upgrade);
                    IsLevelingUp = false;
                }
            });
        }

        public void StartGame()
        {
            IsGameOver = false;
            IsPaused = false;
            IsLevelingUp = false;
            _engine.StartGame();
        }

        public void StopGame()
        {
            _engine.StopGame();
        }

        private int _lastTimerSecond = -1;

        private void UpdateHud()
        {
            var p = _engine.Player;

            // Only fire PropertyChanged when values actually differ (v8: perf)
            double hp = p.CurrentHp;
            if (Math.Abs(hp - _currentHp) > 0.01) CurrentHp = hp;

            double maxHp = p.MaxHp;
            if (Math.Abs(maxHp - _maxHp) > 0.01) MaxHp = maxHp;

            double hpPct = maxHp > 0 ? hp / maxHp : 0;
            if (Math.Abs(hpPct - _healthPercent) > 0.001) HealthPercent = hpPct;

            double xpPct = p.XpToNextLevel > 0 ? (double)p.Xp / p.XpToNextLevel : 0;
            if (Math.Abs(xpPct - _xpPercent) > 0.001) XpPercent = xpPct;

            if (p.Xp != _xp) Xp = p.Xp;
            if (p.XpToNextLevel != _xpToNext) XpToNext = p.XpToNextLevel;
            if (p.Level != _level) Level = p.Level;
            if (_engine.Score != _score) Score = _engine.Score;
            if (_engine.KillCount != _killCount) KillCount = _engine.KillCount;
            if (_engine.BossActive != _bossActive) BossActive = _engine.BossActive;

            // Timer: only update string when the second changes
            int currentSecond = (int)_engine.GameTime;
            if (currentSecond != _lastTimerSecond)
            {
                _lastTimerSecond = currentSecond;
                int mins = currentSecond / 60;
                int secs = currentSecond % 60;
                TimerText = $"{mins:D2}:{secs:D2}";
            }
        }

        private void OnLevelUp(List<Upgrade> upgrades)
        {
            UpgradeOptions = upgrades;
            IsLevelingUp = true;
        }

        private void OnGameOver()
        {
            FinalSurvivalTime = _engine.GameTime;
            FinalKillCount = _engine.KillCount;
            FinalLevel = _engine.Player.Level;
            FinalScore = _engine.Score;
            IsGameOver = true;
            GameOverTriggered?.Invoke();
        }
    }
}
