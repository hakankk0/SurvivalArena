using System;
using System.Collections.Generic;
using System.Linq;
using SurvivalArena.Enums;
using SurvivalArena.Helpers;
using SurvivalArena.Models;

namespace SurvivalArena.Services
{
    /// <summary>
    /// Upgrade havuzu ve seçim servisi. Rarity bazlı rastgele upgrade sunar.
    /// </summary>
    public class UpgradeService
    {
        // Rarity olasılıkları
        private const double COMMON_CHANCE = 0.55;
        private const double RARE_CHANCE = 0.28;
        private const double EPIC_CHANCE = 0.13;
        // Legendary = kalan (0.04)

        private static readonly List<Upgrade> _upgradePool = new()
        {
            // Common
            new Upgrade { Type = UpgradeType.DamageUp, Rarity = UpgradeRarity.Common, Name = "Güç Artışı", Description = "Hasar %15 artar.", Icon = "⚔️", Value = 0.15 },
            new Upgrade { Type = UpgradeType.SpeedUp, Rarity = UpgradeRarity.Common, Name = "Hız Artışı", Description = "Hareket hızı %10 artar.", Icon = "👟", Value = 0.10 },
            new Upgrade { Type = UpgradeType.MaxHpUp, Rarity = UpgradeRarity.Common, Name = "Can Artışı", Description = "Maksimum can %15 artar.", Icon = "❤️", Value = 0.15 },
            new Upgrade { Type = UpgradeType.Heal, Rarity = UpgradeRarity.Common, Name = "İyileşme", Description = "Canın %30 iyileşir.", Icon = "💚", Value = 0.30 },

            // Rare
            new Upgrade { Type = UpgradeType.DamageUp, Rarity = UpgradeRarity.Rare, Name = "Ateş Topu", Description = "Hasar %30 artar.", Icon = "🔥", Value = 0.30 },
            new Upgrade { Type = UpgradeType.FireRateUp, Rarity = UpgradeRarity.Rare, Name = "Hızlı Ateş", Description = "Ateş hızı %20 artar.", Icon = "💨", Value = 0.20 },
            new Upgrade { Type = UpgradeType.SpeedUp, Rarity = UpgradeRarity.Rare, Name = "Rüzgar Yürüyüşü", Description = "Hareket hızı %20 artar.", Icon = "🌪️", Value = 0.20 },
            new Upgrade { Type = UpgradeType.XpMagnet, Rarity = UpgradeRarity.Rare, Name = "XP Mıknatısı", Description = "XP toplama alanı %40 artar.", Icon = "🧲", Value = 0.40 },
            new Upgrade { Type = UpgradeType.DashCooldown, Rarity = UpgradeRarity.Rare, Name = "Hızlı Dash", Description = "Dash bekleme süresi %25 azalır.", Icon = "⚡", Value = 0.25 },

            // Epic
            new Upgrade { Type = UpgradeType.MultiShot, Rarity = UpgradeRarity.Epic, Name = "Çoklu Atış", Description = "+1 ek mermi ateşler.", Icon = "🎯", Value = 1 },
            new Upgrade { Type = UpgradeType.CriticalHit, Rarity = UpgradeRarity.Epic, Name = "Kritik Vuruş", Description = "Kritik şans %10 artar.", Icon = "💥", Value = 0.10 },
            new Upgrade { Type = UpgradeType.MaxHpUp, Rarity = UpgradeRarity.Epic, Name = "Demir Kalkan", Description = "Maksimum can %40 artar.", Icon = "🛡️", Value = 0.40 },

            // Legendary
            new Upgrade { Type = UpgradeType.FreezeShot, Rarity = UpgradeRarity.Legendary, Name = "Buz Mızrağı", Description = "Mermiler düşmanları yavaşlatır.", Icon = "❄️", Value = 1 },
            new Upgrade { Type = UpgradeType.MultiShot, Rarity = UpgradeRarity.Legendary, Name = "Mermi Yağmuru", Description = "+2 ek mermi ateşler.", Icon = "☄️", Value = 2 },
            new Upgrade { Type = UpgradeType.DamageUp, Rarity = UpgradeRarity.Legendary, Name = "Ölüm Dokunuşu", Description = "Hasar %60 artar.", Icon = "💀", Value = 0.60 },
        };

        /// <summary>
        /// Rastgele 3 upgrade seçer. Rarity bazlı olasılık kullanır.
        /// </summary>
        public List<Upgrade> GetRandomUpgrades(int count = 3)
        {
            var selected = new List<Upgrade>();
            var usedTypes = new HashSet<string>();

            for (int i = 0; i < count; i++)
            {
                var rarity = RollRarity();
                var candidates = _upgradePool
                    .Where(u => u.Rarity == rarity && !usedTypes.Contains($"{u.Type}_{u.Rarity}"))
                    .ToList();

                if (candidates.Count == 0)
                    candidates = _upgradePool.Where(u => !usedTypes.Contains($"{u.Type}_{u.Rarity}")).ToList();

                if (candidates.Count == 0) break;

                var pick = candidates[MathHelper.RandomInt(0, candidates.Count)];
                selected.Add(pick);
                usedTypes.Add($"{pick.Type}_{pick.Rarity}");
            }

            return selected;
        }

        /// <summary>
        /// Upgrade'ı oyuncuya uygular.
        /// </summary>
        public void ApplyUpgrade(Player player, Upgrade upgrade)
        {
            switch (upgrade.Type)
            {
                case UpgradeType.DamageUp:
                    player.Damage *= (1 + upgrade.Value);
                    break;
                case UpgradeType.FireRateUp:
                    player.FireRate *= (1 - upgrade.Value);
                    break;
                case UpgradeType.SpeedUp:
                    player.Speed *= (1 + upgrade.Value);
                    break;
                case UpgradeType.MaxHpUp:
                    double hpIncrease = player.MaxHp * upgrade.Value;
                    player.MaxHp += hpIncrease;
                    player.CurrentHp += hpIncrease;
                    break;
                case UpgradeType.MultiShot:
                    player.ProjectileCount += (int)upgrade.Value;
                    break;
                case UpgradeType.FreezeShot:
                    player.HasFreezeShot = true;
                    break;
                case UpgradeType.CriticalHit:
                    player.CritChance += upgrade.Value;
                    break;
                case UpgradeType.DashCooldown:
                    player.DashCooldown *= (1 - upgrade.Value);
                    break;
                case UpgradeType.XpMagnet:
                    player.XpMagnetRadius *= (1 + upgrade.Value);
                    break;
                case UpgradeType.Heal:
                    player.Heal(player.MaxHp * upgrade.Value);
                    break;
            }
        }

        private static UpgradeRarity RollRarity()
        {
            double roll = MathHelper.RandomRange(0, 1);
            if (roll < COMMON_CHANCE) return UpgradeRarity.Common;
            if (roll < COMMON_CHANCE + RARE_CHANCE) return UpgradeRarity.Rare;
            if (roll < COMMON_CHANCE + RARE_CHANCE + EPIC_CHANCE) return UpgradeRarity.Epic;
            return UpgradeRarity.Legendary;
        }
    }
}
