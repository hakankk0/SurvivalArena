using SurvivalArena.Constants;
using SurvivalArena.Enums;
using SurvivalArena.Helpers;

namespace SurvivalArena.Models
{
    /// <summary>
    /// Düşman modeli. Normal(Skeleton), Fast(Slime), Tank(Demon), Mage ve Boss türlerini destekler.
    /// v3: Sprite path, fade-out, hit flash, spawn animasyonu ve mage ateş sistemi eklendi.
    /// </summary>
    public class Enemy
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double MaxHp { get; set; }
        public double CurrentHp { get; set; }
        public double Speed { get; set; }
        public double BaseSpeed { get; set; }
        public double Damage { get; set; }
        public double Size { get; set; }
        public int XpReward { get; set; }
        public EnemyType Type { get; set; }
        public bool IsAlive { get; set; }
        public bool IsActive { get; set; } // Object pool için

        // Sprite path (v3)
        public string SpritePath { get; set; } = string.Empty;

        // Hasar cooldown (sürekli hasar vermesini önler)
        public double DamageCooldown { get; set; }

        // Freeze (yavaşlatma) efekti
        public double FreezeTimer { get; set; }
        public bool IsFrozen => FreezeTimer > 0;

        // Boss özellikleri
        public int BossPhase { get; set; }

        // Fade-out ölüm animasyonu (v3)
        public bool IsDying { get; set; }
        public double FadeOutTimer { get; set; }
        public double FadeOutAlpha => IsDying
            ? MathHelper.Clamp(FadeOutTimer / GameConstants.FADE_OUT_DURATION, 0, 1)
            : 1.0;

        // Hit flash efekti (v3)
        public double HitFlashTimer { get; set; }
        public bool IsHitFlashing => HitFlashTimer > 0;

        // Spawn animasyonu (v3)
        public double SpawnTimer { get; set; }
        public bool IsSpawning => SpawnTimer > 0;
        public double SpawnScale => IsSpawning
            ? MathHelper.Clamp(1.0 - (SpawnTimer / GameConstants.SPAWN_ANIM_DURATION), 0.1, 1.0)
            : 1.0;

        // Mage ateş sistemi (v3)
        public double MageFireTimer { get; set; }

        /// <summary>
        /// Görsel render boyutu — hitbox (Size) ile bağımsız.
        /// Sprite bu boyutta çizilir, çarpışma Size üzerinden hesaplanır.
        /// </summary>
        public double DisplaySize => Type switch
        {
            EnemyType.Fast => GameConstants.FAST_ENEMY_DISPLAY_SIZE,
            EnemyType.Tank => GameConstants.TANK_ENEMY_DISPLAY_SIZE,
            EnemyType.Mage => GameConstants.MAGE_ENEMY_DISPLAY_SIZE,
            EnemyType.Boss => GameConstants.BOSS_DISPLAY_SIZE,
            _ => GameConstants.ENEMY_DISPLAY_SIZE
        };

        /// <summary>
        /// Düşmanı belirtilen türde başlatır.
        /// </summary>
        public void Initialize(EnemyType type, double x, double y, double difficultyMult)
        {
            X = x;
            Y = y;
            Type = type;
            IsAlive = true;
            IsActive = true;
            IsDying = false;
            FadeOutTimer = 0;
            HitFlashTimer = 0;
            SpawnTimer = GameConstants.SPAWN_ANIM_DURATION;
            DamageCooldown = 0;
            FreezeTimer = 0;
            BossPhase = 0;
            MageFireTimer = 0;

            switch (type)
            {
                case EnemyType.Normal:
                    MaxHp = GameConstants.ENEMY_BASE_HP * difficultyMult;
                    BaseSpeed = GameConstants.ENEMY_BASE_SPEED;
                    Damage = GameConstants.ENEMY_BASE_DAMAGE * difficultyMult;
                    Size = GameConstants.ENEMY_SIZE;
                    XpReward = GameConstants.XP_REWARD_NORMAL;
                    SpritePath = GameConstants.SPRITE_SKELETON;
                    break;

                case EnemyType.Fast:
                    MaxHp = GameConstants.ENEMY_BASE_HP * GameConstants.FAST_ENEMY_HP_MULT * difficultyMult;
                    BaseSpeed = GameConstants.ENEMY_BASE_SPEED * GameConstants.FAST_ENEMY_SPEED_MULT;
                    Damage = GameConstants.ENEMY_BASE_DAMAGE * difficultyMult;
                    Size = GameConstants.FAST_ENEMY_SIZE;
                    XpReward = GameConstants.XP_REWARD_FAST;
                    SpritePath = GameConstants.SPRITE_SLIME;
                    break;

                case EnemyType.Tank:
                    MaxHp = GameConstants.ENEMY_BASE_HP * GameConstants.TANK_ENEMY_HP_MULT * difficultyMult;
                    BaseSpeed = GameConstants.ENEMY_BASE_SPEED * GameConstants.TANK_ENEMY_SPEED_MULT;
                    Damage = GameConstants.ENEMY_BASE_DAMAGE * GameConstants.TANK_ENEMY_DAMAGE_MULT * difficultyMult;
                    Size = GameConstants.TANK_ENEMY_SIZE;
                    XpReward = GameConstants.XP_REWARD_TANK;
                    SpritePath = GameConstants.SPRITE_DEMON;
                    break;

                case EnemyType.Mage:
                    MaxHp = GameConstants.ENEMY_BASE_HP * GameConstants.MAGE_ENEMY_HP_MULT * difficultyMult;
                    BaseSpeed = GameConstants.ENEMY_BASE_SPEED * GameConstants.MAGE_ENEMY_SPEED_MULT;
                    Damage = GameConstants.MAGE_PROJECTILE_DAMAGE * difficultyMult;
                    Size = GameConstants.MAGE_ENEMY_SIZE;
                    XpReward = GameConstants.XP_REWARD_MAGE;
                    SpritePath = GameConstants.SPRITE_MAGE;
                    MageFireTimer = GameConstants.MAGE_FIRE_RATE;
                    break;

                case EnemyType.Boss:
                    MaxHp = GameConstants.ENEMY_BASE_HP * GameConstants.BOSS_HP_MULT * difficultyMult;
                    BaseSpeed = GameConstants.ENEMY_BASE_SPEED * GameConstants.BOSS_SPEED_MULT;
                    Damage = GameConstants.ENEMY_BASE_DAMAGE * GameConstants.BOSS_DAMAGE_MULT * difficultyMult;
                    Size = GameConstants.BOSS_SIZE;
                    XpReward = GameConstants.XP_REWARD_BOSS;
                    SpritePath = GameConstants.SPRITE_BOSS;
                    break;
            }

            Speed = BaseSpeed;
            CurrentHp = MaxHp;
        }

        /// <summary>
        /// Hedef noktaya doğru hareket eder.
        /// Mage düşmanlar belirli mesafede dururlar.
        /// </summary>
        public void MoveToward(double targetX, double targetY, double deltaTime)
        {
            double effectiveSpeed = IsFrozen ? Speed * GameConstants.FREEZE_SLOW_MULT : Speed;

            // Mage: saldırı menzilinde ise yaklaşmayı durdur
            if (Type == EnemyType.Mage)
            {
                double dist = MathHelper.Distance(X + Size / 2, Y + Size / 2, targetX, targetY);
                if (dist <= GameConstants.MAGE_ATTACK_RANGE)
                    return;
            }

            var (nx, ny) = MathHelper.Normalize(targetX - X, targetY - Y);
            X += nx * effectiveSpeed * deltaTime;
            Y += ny * effectiveSpeed * deltaTime;
        }

        /// <summary>
        /// Düşmana hasar verir.
        /// </summary>
        /// <returns>Düşman öldü mü</returns>
        public bool TakeDamage(double damage)
        {
            HitFlashTimer = GameConstants.HIT_FLASH_DURATION;
            CurrentHp -= damage;
            if (CurrentHp <= 0)
            {
                CurrentHp = 0;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Fade-out ölüm animasyonunu başlatır.
        /// </summary>
        public void StartDying()
        {
            IsDying = true;
            FadeOutTimer = GameConstants.FADE_OUT_DURATION;
            IsAlive = false;
        }

        /// <summary>
        /// Freeze efekti uygular.
        /// </summary>
        public void ApplyFreeze()
        {
            FreezeTimer = GameConstants.FREEZE_DURATION;
        }

        /// <summary>
        /// Düşmanı deaktif eder (object pool'a geri döndürür).
        /// </summary>
        public void Deactivate()
        {
            IsActive = false;
            IsAlive = false;
            IsDying = false;
        }
    }
}
