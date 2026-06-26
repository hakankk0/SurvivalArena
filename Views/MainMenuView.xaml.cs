using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using SurvivalArena.Helpers;
using SurvivalArena.ViewModels;

namespace SurvivalArena.Views
{
    public partial class MainMenuView : UserControl
    {
        private readonly DispatcherTimer _bgTimer;

        public MainMenuView(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;

            // Neon mor/mavi parçacık animasyonu
            _bgTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(180) };
            _bgTimer.Tick += SpawnBgParticle;
            _bgTimer.Start();

            Unloaded += (_, _) => _bgTimer.Stop();
        }

        private void SpawnBgParticle(object? sender, EventArgs e)
        {
            if (BgCanvas.ActualWidth <= 0) return;

            // Neon renk paleti: mor, mavi, cyan
            byte r = (byte)MathHelper.RandomInt(80, 180);
            byte g = (byte)MathHelper.RandomInt(20, 120);
            byte b = (byte)MathHelper.RandomInt(180, 255);

            var dot = new Ellipse
            {
                Width = MathHelper.RandomRange(2, 5),
                Height = MathHelper.RandomRange(2, 5),
                Fill = new SolidColorBrush(Color.FromArgb(
                    (byte)MathHelper.RandomInt(25, 70), r, g, b))
            };

            Canvas.SetLeft(dot, MathHelper.RandomRange(0, BgCanvas.ActualWidth));
            Canvas.SetTop(dot, MathHelper.RandomRange(0, BgCanvas.ActualHeight));
            BgCanvas.Children.Add(dot);

            if (BgCanvas.Children.Count > 80)
                BgCanvas.Children.RemoveAt(0);
        }
    }
}
