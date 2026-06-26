using System.Windows.Media;

namespace SurvivalArena.Models
{
    /// <summary>
    /// Particle efekti modeli. Görsel efektler için kullanılır.
    /// </summary>
    public class Particle
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double VelocityX { get; set; }
        public double VelocityY { get; set; }
        public double Lifetime { get; set; }
        public double MaxLifetime { get; set; }
        public double Size { get; set; }
        public Color Color { get; set; }
        public bool IsActive { get; set; }

        /// <summary>
        /// Mevcut opaklık (kalan ömre göre azalır).
        /// </summary>
        public double Alpha => IsActive ? (Lifetime / MaxLifetime) : 0;

        public void Initialize(double x, double y, double vx, double vy,
            double lifetime, double size, Color color)
        {
            X = x;
            Y = y;
            VelocityX = vx;
            VelocityY = vy;
            Lifetime = lifetime;
            MaxLifetime = lifetime;
            Size = size;
            Color = color;
            IsActive = true;
        }

        public void Update(double deltaTime)
        {
            X += VelocityX * deltaTime;
            Y += VelocityY * deltaTime;
            Lifetime -= deltaTime;

            if (Lifetime <= 0)
            {
                IsActive = false;
            }
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
