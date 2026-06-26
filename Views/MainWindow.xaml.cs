using System.Windows;
using SurvivalArena.ViewModels;

namespace SurvivalArena.Views
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel = new();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = _viewModel;

            _viewModel.NavigateToMainMenu += ShowMainMenu;
            _viewModel.NavigateToGame += ShowGame;
            _viewModel.NavigateToSettings += ShowSettings;
            _viewModel.NavigateToLeaderboard += ShowLeaderboard;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ShowMainMenu();
        }

        private void ShowMainMenu()
        {
            MainContent.Children.Clear();
            MainContent.Children.Add(new MainMenu(_viewModel));
        }

        private void ShowGame()
        {
            MainContent.Children.Clear();
            var gameView = new GameView(_viewModel);
            MainContent.Children.Add(gameView);
        }

        private void ShowSettings()
        {
            var settingsWindow = new SettingsWindow(_viewModel);
            settingsWindow.Owner = this;
            settingsWindow.ShowDialog();
        }

        private void ShowLeaderboard()
        {
            MainContent.Children.Clear();
            MainContent.Children.Add(new LeaderboardView(_viewModel));
        }
    }
}
