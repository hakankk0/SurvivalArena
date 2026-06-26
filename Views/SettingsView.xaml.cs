using System.Windows;
using System.Windows.Controls;
using SurvivalArena.Enums;
using SurvivalArena.ViewModels;

namespace SurvivalArena.Views
{
    public partial class SettingsView : UserControl
    {
        private readonly MainViewModel _viewModel;
        private DifficultyLevel _selectedDifficulty;

        // Sidebar buton referansları
        private Button[] _sidebarButtons = null!;
        private StackPanel[] _panels = null!;

        public SettingsView(MainViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = viewModel;
            _selectedDifficulty = viewModel.Difficulty;

            _sidebarButtons = new[] { SesTab, OyunTab, GoruntuTab, KontrolTab };
            _panels = new[] { SesPaneli, OyunPaneli, GoruntuPaneli, KontrolPaneli };

            MusicSlider.Value = viewModel.AudioService.MusicVolume * 100;
            SfxSlider.Value = viewModel.AudioService.SfxVolume * 100;
            UpdateDifficultyButtons();
        }

        // === TAB NAVİGASYONU ===
        private void SwitchTab(int index)
        {
            for (int i = 0; i < _panels.Length; i++)
            {
                _panels[i].Visibility = i == index ? Visibility.Visible : Visibility.Collapsed;
                _sidebarButtons[i].Style = FindResource(
                    i == index ? "SettingsSidebarActive" : "SettingsSidebarButton") as Style;
            }
        }

        private void SesTab_Click(object sender, RoutedEventArgs e) => SwitchTab(0);
        private void OyunTab_Click(object sender, RoutedEventArgs e) => SwitchTab(1);
        private void GoruntuTab_Click(object sender, RoutedEventArgs e) => SwitchTab(2);
        private void KontrolTab_Click(object sender, RoutedEventArgs e) => SwitchTab(3);

        // === SES SLIDER'LAR ===
        private void MasterSlider_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (MasterLabel != null) MasterLabel.Text = $"{(int)e.NewValue}%";
        }

        private void MusicSlider_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_viewModel == null) return;
            _viewModel.AudioService.MusicVolume = e.NewValue / 100.0;
            if (MusicLabel != null) MusicLabel.Text = $"{(int)e.NewValue}%";
        }

        private void SfxSlider_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_viewModel == null) return;
            _viewModel.AudioService.SfxVolume = e.NewValue / 100.0;
            if (SfxLabel != null) SfxLabel.Text = $"{(int)e.NewValue}%";
        }

        // === ZORLUK BUTONLARI ===
        private void Easy_Click(object sender, RoutedEventArgs e) { _selectedDifficulty = DifficultyLevel.Easy; UpdateDifficultyButtons(); }
        private void Normal_Click(object sender, RoutedEventArgs e) { _selectedDifficulty = DifficultyLevel.Normal; UpdateDifficultyButtons(); }
        private void Hard_Click(object sender, RoutedEventArgs e) { _selectedDifficulty = DifficultyLevel.Hard; UpdateDifficultyButtons(); }
        private void Hell_Click(object sender, RoutedEventArgs e) { _selectedDifficulty = DifficultyLevel.Hell; UpdateDifficultyButtons(); }

        private void UpdateDifficultyButtons()
        {
            EasyBtn.Style = FindResource(_selectedDifficulty == DifficultyLevel.Easy ? "DifficultyButtonActive" : "DifficultyButton") as Style;
            NormalBtn.Style = FindResource(_selectedDifficulty == DifficultyLevel.Normal ? "DifficultyButtonActive" : "DifficultyButton") as Style;
            HardBtn.Style = FindResource(_selectedDifficulty == DifficultyLevel.Hard ? "DifficultyButtonActive" : "DifficultyButton") as Style;
        }

        // === KAYDET / KAPAT ===
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.Difficulty = _selectedDifficulty;
            _viewModel.AudioService.PlayClick();
            _viewModel.RequestNavigateToMainMenu();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.AudioService.PlayClick();
            _viewModel.RequestNavigateToMainMenu();
        }
    }
}
