using SurvivalArena.Constants;

namespace SurvivalArena.Models
{
    /// <summary>
    /// Oyuncu modeli. Tüm oyuncu durumunu ve istatistiklerini tutar.
    /// </summary>
    public class Player
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double MaxHp { get; set; }
        public double CurrentHp { get; set; }
        public double Speed { get; set; }
        public double Damage { get; set; }
        public double FireRate { get; set; }
        public int Level { get; set; }
        public int Xp { get; set; }
        public int XpToNextLevel { get; set; }
        public double Size { get; set; }

        // Dash mekaniği
        public double DashCooldownTimer { get; set; }
        public double DashCooldown { get; set; }
        public double DashTimer { get; set; }
        public bool IsDashing { get; set; }
        public double DashDirX { get; set; }
        public double DashDirY { get; set; }

        // Saldırı
        public int ProjectileCount { get; set; }
        public double CritChance { get; set; }
        public bool HasFreezeShot { get; set; }

        // Dokunulmazlık
        public double InvincibilityTimer { get; set; }
        public bool IsInvincible => InvincibilityTimer > 0;

        // XP mıknatıs alanı
        public double XpMagnetRadius { get; set; }

        public Player()
        {
            Reset();
        }

        /// <summary>
        /// Oyuncuyu başlangıç değerlerine sıfırlar.
        /// </summary>
        public void Reset()
        {
            X = GameConstants.MAP_WIDTH / 2;
            Y = GameConstants.MAP_HEIGHT / 2;
            MaxHp = GameConstants.PLAYER_BASE_HP;
            CurrentHp = MaxHp;
            Speed = GameConstants.PLAYER_BASE_SPEED;
            Damage = GameConstants.PLAYER_BASE_DAMAGE;
            FireRate = GameConstants.PLAYER_BASE_FIRE_RATE;
            Level = 1;
            Xp = 0;
            XpToNextLevel = GameConstants.XP_BASE_TO_LEVEL;
            Size = GameConstants.PLAYER_SIZE;
            DashCooldown = GameConstants.PLAYER_DASH_COOLDOWN;
            DashCooldownTimer = 0;
            DashTimer = 0;
            IsDashing = false;
            ProjectileCount = GameConstants.PLAYER_BASE_PROJECTILE_COUNT;
            CritChance = GameConstants.PLAYER_BASE_CRIT_CHANCE;
            HasFreezeShot = false;
            InvincibilityTimer = 0;
            XpMagnetRadius = GameConstants.XP_MAGNET_RADIUS;
        }

        /// <summary>
        /// Oyuncuya hasar verir. Dokunulmazlık süresinde hasar almaz.
        /// </summary>
        /// <returns>Oyuncu öldü mü</returns>
        public bool TakeDamage(double damage)
        {
            if (IsInvincible) return false;

            CurrentHp -= damage;
            InvincibilityTimer = GameConstants.PLAYER_INVINCIBILITY_TIME;

            if (CurrentHp <= 0)
            {
                CurrentHp = 0;
                return true; // Öldü
            }
            return false;
        }

        /// <summary>
        /// Oyuncuyu iyileştirir.
        /// </summary>
        public void Heal(double amount)
        {
            CurrentHp = System.Math.Min(CurrentHp + amount, MaxHp);
        }

        /// <summary>
        /// XP kazandırır ve seviye atlanıp atlanmadığını döndürür.
        /// </summary>
        public bool GainXp(int amount)
        {
            Xp += amount;
            if (Xp >= XpToNextLevel)
            {
                Xp -= XpToNextLevel;
                Level++;
                XpToNextLevel = (int)(GameConstants.XP_BASE_TO_LEVEL *
                    System.Math.Pow(GameConstants.XP_LEVEL_SCALE, Level - 1));
                return true; // Seviye atladı
            }
            return false;
        }
    }
}
