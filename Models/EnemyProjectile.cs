using SurvivalArena.Constants;

namespace SurvivalArena.Models
{
    /// <summary>
    /// Düşman mermisi (Mage). Oyuncuya doğru ateş edilir.
    /// </summary>
    public class EnemyProjectile
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double VelocityX { get; set; }
        public double VelocityY { get; set; }
        public double Damage { get; set; }
        public double Size { get; set; }
        public double Lifetime { get; set; }
        public bool IsActive { get; set; }

        public void Initialize(double x, double y, double dirX, double dirY, double damage)
        {
            X = x;
            Y = y;
            VelocityX = dirX * GameConstants.MAGE_PROJECTILE_SPEED;
            VelocityY = dirY * GameConstants.MAGE_PROJECTILE_SPEED;
            Damage = damage;
            Size = GameConstants.MAGE_PROJECTILE_SIZE;
            Lifetime = GameConstants.MAGE_PROJECTILE_LIFETIME;
            IsActive = true;
        }

        public void Update(double deltaTime)
        {
            X += VelocityX * deltaTime;
            Y += VelocityY * deltaTime;
            Lifetime -= deltaTime;
            if (Lifetime <= 0) IsActive = false;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
