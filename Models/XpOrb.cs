using SurvivalArena.Constants;
using SurvivalArena.Enums;

namespace SurvivalArena.Models
{
    /// <summary>
    /// XP küreciği modeli. Düşman öldüğünde düşer.
    /// Kaynak düşman türüne göre farklı boyut ve görünüme sahiptir.
    /// </summary>
    public class XpOrb
    {
        public double X { get; set; }
        public double Y { get; set; }
        public int Value { get; set; }
        public double Size { get; set; }
        public bool IsActive { get; set; }
        public bool IsBeingMagneted { get; set; }
        public EnemyType SourceType { get; set; }

        public void Initialize(double x, double y, int value, EnemyType sourceType)
        {
            X = x;
            Y = y;
            Value = value;
            SourceType = sourceType;
            Size = sourceType switch
            {
                EnemyType.Fast => GameConstants.XP_ORB_SIZE_FAST,
                EnemyType.Mage => GameConstants.XP_ORB_SIZE_MAGE,
                EnemyType.Tank => GameConstants.XP_ORB_SIZE_TANK,
                EnemyType.Boss => GameConstants.XP_ORB_SIZE_BOSS,
                _ => GameConstants.XP_ORB_SIZE
            };
            IsActive = true;
            IsBeingMagneted = false;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
