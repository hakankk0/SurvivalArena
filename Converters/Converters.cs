using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using SurvivalArena.Enums;

namespace SurvivalArena.Converters
{
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type t, object parameter, CultureInfo c)
        {
            bool val = value is bool b && b;
            bool invert = parameter?.ToString() == "Invert";
            if (invert) val = !val;
            return val ? Visibility.Visible : Visibility.Collapsed;
        }
        public object ConvertBack(object value, Type t, object parameter, CultureInfo c) => throw new NotImplementedException();
    }

    public class PercentToWidthConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type t, object parameter, CultureInfo c)
        {
            if (values.Length >= 2 && values[0] is double percent && values[1] is double maxWidth)
                return Math.Max(0, percent * maxWidth);
            return 0.0;
        }
        public object[] ConvertBack(object value, Type[] t, object parameter, CultureInfo c) => throw new NotImplementedException();
    }

    public class RarityToBorderBrushConverter : IValueConverter
    {
        public object Convert(object value, Type t, object parameter, CultureInfo c)
        {
            if (value is UpgradeRarity rarity)
            {
                return rarity switch
                {
                    UpgradeRarity.Common => new SolidColorBrush(Color.FromRgb(0x60, 0x60, 0x60)),
                    UpgradeRarity.Rare => new SolidColorBrush(Color.FromRgb(0x00, 0x66, 0xFF)),
                    UpgradeRarity.Epic => new SolidColorBrush(Color.FromRgb(0x8B, 0x00, 0xCC)),
                    UpgradeRarity.Legendary => new SolidColorBrush(Color.FromRgb(0xFF, 0x88, 0x00)),
                    _ => new SolidColorBrush(Color.FromRgb(0x60, 0x60, 0x60))
                };
            }
            return new SolidColorBrush(Color.FromRgb(0x60, 0x60, 0x60));
        }
        public object ConvertBack(object value, Type t, object parameter, CultureInfo c) => throw new NotImplementedException();
    }

    public class RarityToBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type t, object parameter, CultureInfo c)
        {
            if (value is UpgradeRarity rarity)
            {
                return rarity switch
                {
                    UpgradeRarity.Common => new SolidColorBrush(Color.FromArgb(60, 150, 150, 150)),
                    UpgradeRarity.Rare => new SolidColorBrush(Color.FromArgb(60, 30, 144, 255)),
                    UpgradeRarity.Epic => new SolidColorBrush(Color.FromArgb(60, 163, 53, 238)),
                    UpgradeRarity.Legendary => new SolidColorBrush(Color.FromArgb(60, 255, 165, 0)),
                    _ => new SolidColorBrush(Color.FromArgb(60, 100, 100, 100))
                };
            }
            return new SolidColorBrush(Color.FromArgb(60, 100, 100, 100));
        }
        public object ConvertBack(object value, Type t, object parameter, CultureInfo c) => throw new NotImplementedException();
    }

    public class StarCountConverter : IValueConverter
    {
        public object Convert(object value, Type t, object parameter, CultureInfo c)
        {
            if (value is int count)
                return new string('⭐', count);
            return "⭐";
        }
        public object ConvertBack(object value, Type t, object parameter, CultureInfo c) => throw new NotImplementedException();
    }

    /// <summary>
    /// Rarity'ye göre glow rengi döndürür — border rengiyle aynı.
    /// </summary>
    public class RarityToGlowColorConverter : IValueConverter
    {
        public object Convert(object value, Type t, object parameter, CultureInfo c)
        {
            if (value is UpgradeRarity rarity)
            {
                return rarity switch
                {
                    UpgradeRarity.Common => Color.FromRgb(0x60, 0x60, 0x60),
                    UpgradeRarity.Rare => Color.FromRgb(0x00, 0x66, 0xFF),
                    UpgradeRarity.Epic => Color.FromRgb(0x8B, 0x00, 0xCC),
                    UpgradeRarity.Legendary => Color.FromRgb(0xFF, 0x88, 0x00),
                    _ => Color.FromRgb(0x60, 0x60, 0x60)
                };
            }
            return Color.FromRgb(0x60, 0x60, 0x60);
        }
        public object ConvertBack(object value, Type t, object parameter, CultureInfo c) => throw new NotImplementedException();
    }

    /// <summary>
    /// Rarity banner arkaplan brush'ı.
    /// </summary>
    public class RarityToBannerBrushConverter : IValueConverter
    {
        public object Convert(object value, Type t, object parameter, CultureInfo c)
        {
            if (value is UpgradeRarity rarity)
            {
                return rarity switch
                {
                    UpgradeRarity.Common => new SolidColorBrush(Color.FromRgb(0x40, 0x40, 0x40)),
                    UpgradeRarity.Rare => new SolidColorBrush(Color.FromRgb(0x00, 0x33, 0x99)),
                    UpgradeRarity.Epic => new SolidColorBrush(Color.FromRgb(0x55, 0x00, 0xAA)),
                    UpgradeRarity.Legendary => new SolidColorBrush(Color.FromRgb(0xCC, 0x55, 0x00)),
                    _ => new SolidColorBrush(Color.FromRgb(0x40, 0x40, 0x40))
                };
            }
            return new SolidColorBrush(Color.FromRgb(0x40, 0x40, 0x40));
        }
        public object ConvertBack(object value, Type t, object parameter, CultureInfo c) => throw new NotImplementedException();
    }

    /// <summary>
    /// Rarity'ye göre "SEÇ" butonunun arkaplan brush'ı.
    /// </summary>
    public class RarityToButtonBrushConverter : IValueConverter
    {
        public object Convert(object value, Type t, object parameter, CultureInfo c)
        {
            if (value is UpgradeRarity rarity)
            {
                return rarity switch
                {
                    UpgradeRarity.Common => new SolidColorBrush(Color.FromRgb(0x80, 0x80, 0x80)),
                    UpgradeRarity.Rare => new SolidColorBrush(Color.FromRgb(0x00, 0x66, 0xFF)),
                    UpgradeRarity.Epic => new SolidColorBrush(Color.FromRgb(0x8B, 0x00, 0xCC)),
                    UpgradeRarity.Legendary => new SolidColorBrush(Color.FromRgb(0xFF, 0x88, 0x00)),
                    _ => new SolidColorBrush(Color.FromRgb(0x80, 0x80, 0x80))
                };
            }
            return new SolidColorBrush(Color.FromRgb(0x80, 0x80, 0x80));
        }
        public object ConvertBack(object value, Type t, object parameter, CultureInfo c) => throw new NotImplementedException();
    }

    /// <summary>
    /// Rarity'ye göre Türkçe rarity adı döndürür.
    /// </summary>
    public class RarityToDisplayNameConverter : IValueConverter
    {
        public object Convert(object value, Type t, object parameter, CultureInfo c)
        {
            if (value is UpgradeRarity rarity)
            {
                return rarity switch
                {
                    UpgradeRarity.Common => "COMMON",
                    UpgradeRarity.Rare => "RARE",
                    UpgradeRarity.Epic => "EPİK",
                    UpgradeRarity.Legendary => "EFSANE",
                    _ => "COMMON"
                };
            }
            return "COMMON";
        }
        public object ConvertBack(object value, Type t, object parameter, CultureInfo c) => throw new NotImplementedException();
    }
}
