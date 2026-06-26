using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SurvivalArena.ViewModels;

namespace SurvivalArena.Views
{
    public partial class LeaderboardView : UserControl
    {
        private readonly MainViewModel _viewModel;

        public LeaderboardView(MainViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = viewModel;
            LoadScores();
        }

        private void LoadScores()
        {
            ScoresList.Children.Clear();
            try
            {
                var scores = _viewModel.DatabaseService.GetTopScores();
                if (scores.Count == 0)
                {
                    EmptyLabel.Visibility = Visibility.Visible;
                    RankLabel.Text = "";
                    ScoreLabel.Text = "";
                    return;
                }

                EmptyLabel.Visibility = Visibility.Collapsed;
                for (int i = 0; i < scores.Count; i++)
                {
                    var entry = scores[i];
                    var ts = TimeSpan.FromSeconds(entry.SurvivalTime);
                    var rowColor = i switch
                    {
                        0 => Color.FromRgb(255, 215, 0),   // Altın
                        1 => Color.FromRgb(192, 192, 192), // Gümüş
                        2 => Color.FromRgb(197, 128, 255), // Mor (bronz yerine neon)
                        _ => Color.FromRgb(150, 150, 150)
                    };

                    var border = new Border
                    {
                        Background = new SolidColorBrush(Color.FromArgb((byte)(i % 2 == 0 ? 8 : 16), 155, 48, 255)),
                        Padding = new Thickness(15, 8, 15, 8),
                        BorderBrush = new SolidColorBrush(Color.FromArgb(12, 155, 48, 255)),
                        BorderThickness = new Thickness(1, 0, 1, 1)
                    };

                    var grid = new Grid();
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(35) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(55) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(75) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(60) });

                    AddText(grid, $"{i + 1}", 0, rowColor, i < 3);
                    AddText(grid, entry.PlayerName, 1, rowColor, false);
                    AddText(grid, entry.Level.ToString(), 2, Colors.White, false);
                    AddText(grid, entry.Score.ToString("N0"), 3, rowColor, true);
                    AddText(grid, $"{(int)ts.TotalMinutes:D2}:{ts.Seconds:D2}", 4, Colors.White, false);

                    border.Child = grid;
                    ScoresList.Children.Add(border);
                }

                // Alt bilgi
                RankLabel.Text = $"KENDİ SIRALAMAN: 1";
                ScoreLabel.Text = $"SKORUN: {scores[0].Score:N0}";
            }
            catch { EmptyLabel.Visibility = Visibility.Visible; }
        }

        private void AddText(Grid grid, string text, int col, Color color, bool bold)
        {
            var tb = new TextBlock
            {
                Text = text,
                Foreground = new SolidColorBrush(color),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 13,
                FontWeight = bold ? FontWeights.Bold : FontWeights.Normal,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(tb, col);
            grid.Children.Add(tb);
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.AudioService.PlayClick();
            LoadScores();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.AudioService.PlayClick();
            _viewModel.RequestNavigateToMainMenu();
        }
    }
}
