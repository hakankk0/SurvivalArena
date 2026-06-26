namespace SurvivalArena.Helpers
{
    /// <summary>
    /// Çarpışma algılama yardımcıları.
    /// AABB (Axis-Aligned Bounding Box) collision kullanır.
    /// </summary>
    public static class CollisionHelper
    {
        /// <summary>
        /// İki dikdörtgenin kesişip kesişmediğini kontrol eder (AABB).
        /// x, y: sol üst köşe koordinatları
        /// </summary>
        public static bool Intersects(
            double x1, double y1, double w1, double h1,
            double x2, double y2, double w2, double h2)
        {
            return x1 < x2 + w2 &&
                   x1 + w1 > x2 &&
                   y1 < y2 + h2 &&
                   y1 + h1 > y2;
        }

        /// <summary>
        /// İki daire arasında çarpışma kontrolü yapar.
        /// x, y: merkez koordinatları
        /// </summary>
        public static bool CircleIntersects(
            double x1, double y1, double r1,
            double x2, double y2, double r2)
        {
            double dx = x2 - x1;
            double dy = y2 - y1;
            double distSq = dx * dx + dy * dy;
            double radiusSum = r1 + r2;
            return distSq <= radiusSum * radiusSum;
        }
    }
}
