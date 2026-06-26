using SurvivalArena.Enums;

namespace SurvivalArena.Models
{
    /// <summary>
    /// Yükseltme modeli. Level atlandığında sunulan seçenekleri tanımlar.
    /// </summary>
    public class Upgrade
    {
        public UpgradeType Type { get; set; }
        public UpgradeRarity Rarity { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public double Value { get; set; }

        /// <summary>
        /// Rarity'ye göre yıldız sayısı.
        /// </summary>
        public int StarCount => Rarity switch
        {
            UpgradeRarity.Common => 1,
            UpgradeRarity.Rare => 2,
            UpgradeRarity.Epic => 3,
            UpgradeRarity.Legendary => 4,
            
            _ => 1
        };
    }
}
