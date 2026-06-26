using System;

namespace SurvivalArena.Helpers
{
    /// <summary>
    /// Matematik hesaplama yardımcıları.
    /// </summary>
    public static class MathHelper
    {
        private static readonly Random _random = new();

        /// <summary>
        /// İki nokta arasındaki mesafeyi hesaplar.
        /// </summary>
        public static double Distance(double x1, double y1, double x2, double y2)
        {
            double dx = x2 - x1;
            double dy = y2 - y1;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        /// <summary>
        /// Bir vektörü normalize eder (birim vektör yapar).
        /// </summary>
        public static (double nx, double ny) Normalize(double x, double y)
        {
            double length = Math.Sqrt(x * x + y * y);
            if (length < 0.0001) return (0, 0);
            return (x / length, y / length);
        }

        /// <summary>
        /// Bir değeri min-max arasında sınırlar.
        /// </summary>
        public static double Clamp(double value, double min, double max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        /// <summary>
        /// Belirtilen aralıkta rastgele double değer döndürür.
        /// </summary>
        public static double RandomRange(double min, double max)
        {
            return min + _random.NextDouble() * (max - min);
        }

        /// <summary>
        /// Belirtilen aralıkta rastgele int değer döndürür.
        /// </summary>
        public static int RandomInt(int min, int maxExclusive)
        {
            return _random.Next(min, maxExclusive);
        }

        /// <summary>
        /// Lineer interpolasyon (Lerp).
        /// </summary>
        public static double Lerp(double a, double b, double t)
        {
            return a + (b - a) * Clamp(t, 0, 1);
        }

        /// <summary>
        /// Rastgele açı (radyan) döndürür.
        /// </summary>
        public static double RandomAngle()
        {
            return _random.NextDouble() * Math.PI * 2;
        }

        /// <summary>
        /// Belirtilen olasılıkla true döndürür (0.0 - 1.0).
        /// </summary>
        public static bool Chance(double probability)
        {
            return _random.NextDouble() < probability;
        }
    }
}
