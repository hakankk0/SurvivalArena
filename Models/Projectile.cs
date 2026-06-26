using SurvivalArena.Constants;

namespace SurvivalArena.Models
{
    /// <summary>
    /// Mermi modeli. Oyuncunun ateşlediği projectile'ları temsil eder.
    /// </summary>
    public class Projectile
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double VelocityX { get; set; }
        public double VelocityY { get; set; }
        public double Damage { get; set; }
        public double Size { get; set; }
        public double Lifetime { get; set; }
        public bool IsActive { get; set; }
        public bool IsFreezeShot { get; set; }
        public bool IsCritical { get; set; }

        /// <summary>
        /// Mermiyi başlatır.
        /// </summary>
        public void Initialize(double x, double y, double dirX, double dirY,
            double damage, bool freezeShot, bool critical)
        {
            X = x;
            Y = y;
            VelocityX = dirX * GameConstants.PROJECTILE_SPEED;
            VelocityY = dirY * GameConstants.PROJECTILE_SPEED;
            Damage = damage;
            Size = GameConstants.PROJECTILE_SIZE;
            Lifetime = GameConstants.PROJECTILE_LIFETIME;
            IsActive = true;
            IsFreezeShot = freezeShot;
            IsCritical = critical;
        }

        /// <summary>
        /// Mermiyi hareket ettirir ve ömrünü azaltır.
        /// </summary>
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
