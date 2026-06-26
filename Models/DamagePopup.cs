using System.Windows.Media;
using SurvivalArena.Constants;

namespace SurvivalArena.Models
{
    /// <summary>
    /// Hasar popup text modeli. Düşmana hasar verildiğinde yukarı süzülen text efekti.
    /// </summary>
    public class DamagePopup
    {
        public double X { get; set; }
        public double Y { get; set; }
        public string Text { get; set; } = string.Empty;
        public Color Color { get; set; }
        public double Lifetime { get; set; }
        public double MaxLifetime { get; set; }
        public bool IsActive { get; set; }
        public bool IsCritical { get; set; }

        /// <summary>
        /// Mevcut opaklık (kalan ömre göre azalır).
        /// </summary>
        public double Alpha => IsActive ? (Lifetime / MaxLifetime) : 0;

        public void Initialize(double x, double y, double damage, bool isCritical)
        {
            X = x;
            Y = y;
            Text = isCritical ? $"💥{(int)damage}" : $"{(int)damage}";
            Color = isCritical ? Color.FromRgb(255, 200, 50) : Color.FromRgb(255, 255, 255);
            IsCritical = isCritical;
            Lifetime = GameConstants.DAMAGE_POPUP_DURATION;
            MaxLifetime = GameConstants.DAMAGE_POPUP_DURATION;
            IsActive = true;
        }

        public void Update(double deltaTime)
        {
            Y -= GameConstants.DAMAGE_POPUP_RISE_SPEED * deltaTime;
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
