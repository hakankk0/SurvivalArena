using System;
using System.Collections.Generic;
using System.Windows.Media;
using SurvivalArena.Constants;
using SurvivalArena.Helpers;
using SurvivalArena.Models;

namespace SurvivalArena.Services
{
    /// <summary>
    /// Particle efekt yönetim servisi. Object pooling kullanır.
    /// v3: Neon particle, spawn efekti ve boss aura particle eklendi.
    /// </summary>
    public class ParticleService
    {
        private const int POOL_SIZE = 500;
        private readonly List<Particle> _particles = new();
        private readonly Queue<Particle> _pool = new();

        public IReadOnlyList<Particle> Particles => _particles;

        // Neon renk paleti
        private static readonly Color[] NeonColors = new[]
        {
            Color.FromRgb(0, 255, 200),   // Cyan-green
            Color.FromRgb(120, 0, 255),    // Purple
            Color.FromRgb(0, 180, 255),    // Blue
            Color.FromRgb(255, 0, 200),    // Magenta
            Color.FromRgb(0, 255, 100),    // Green
        };

        // 0=Düşük, 1=Orta, 2=Yüksek
        public int FxQuality { get; set; } = 2;

        public ParticleService()
        {
            for (int i = 0; i < POOL_SIZE; i++)
                _pool.Enqueue(new Particle());
        }

        private int GetScaledCount(int baseCount)
        {
            if (FxQuality == 0) return 0;
            if (FxQuality == 1) return baseCount / 2;
            return baseCount;
        }

        /// <summary>
        /// Düşman ölümünde patlama efekti.
        /// </summary>
        public void SpawnDeathParticles(double x, double y, Color color)
        {
            int count = GetScaledCount(GameConstants.DEATH_PARTICLE_COUNT);
            for (int i = 0; i < count; i++)
            {
                double angle = MathHelper.RandomAngle();
                double speed = MathHelper.RandomRange(50, GameConstants.PARTICLE_SPEED);
                double size = MathHelper.RandomRange(GameConstants.PARTICLE_SIZE_MIN, GameConstants.PARTICLE_SIZE_MAX);
                SpawnParticle(x, y, Math.Cos(angle) * speed, Math.Sin(angle) * speed,
                    GameConstants.PARTICLE_LIFETIME, size, color);
            }
        }

        /// <summary>
        /// Hasar alma efekti.
        /// </summary>
        public void SpawnHitParticles(double x, double y, Color color)
        {
            int count = GetScaledCount(GameConstants.HIT_PARTICLE_COUNT);
            for (int i = 0; i < count; i++)
            {
                double angle = MathHelper.RandomAngle();
                double speed = MathHelper.RandomRange(30, 100);
                SpawnParticle(x, y, Math.Cos(angle) * speed, Math.Sin(angle) * speed,
                    GameConstants.PARTICLE_LIFETIME * 0.5, 3, color);
            }
        }

        /// <summary>
        /// XP toplama efekti.
        /// </summary>
        public void SpawnXpParticles(double x, double y)
        {
            var color = Color.FromRgb(0, 255, 100);
            int count = GetScaledCount(GameConstants.XP_PARTICLE_COUNT);
            for (int i = 0; i < count; i++)
            {
                double angle = MathHelper.RandomAngle();
                double speed = MathHelper.RandomRange(20, 80);
                SpawnParticle(x, y, Math.Cos(angle) * speed, Math.Sin(angle) * speed - 50,
                    GameConstants.PARTICLE_LIFETIME * 0.8, 4, color);
            }
        }

        /// <summary>
        /// Neon particle efekti (v3). Düşman ölümünde parlak neon renk patlaması.
        /// </summary>
        public void SpawnNeonParticles(double x, double y)
        {
            int count = GetScaledCount(GameConstants.NEON_PARTICLE_COUNT);
            for (int i = 0; i < count; i++)
            {
                double angle = MathHelper.RandomAngle();
                double speed = MathHelper.RandomRange(60, 180);
                double size = MathHelper.RandomRange(3, 7);
                var color = NeonColors[MathHelper.RandomInt(0, NeonColors.Length)];
                SpawnParticle(x, y, Math.Cos(angle) * speed, Math.Sin(angle) * speed,
                    GameConstants.PARTICLE_LIFETIME * 1.2, size, color);
            }
        }

        /// <summary>
        /// Spawn efekti (v3). Düşman doğduğunda parlama.
        /// </summary>
        public void SpawnSpawnEffect(double x, double y, Color color)
        {
            int count = GetScaledCount(GameConstants.SPAWN_PARTICLE_COUNT);
            for (int i = 0; i < count; i++)
            {
                double angle = MathHelper.RandomAngle();
                double speed = MathHelper.RandomRange(40, 120);
                double size = MathHelper.RandomRange(2, 5);
                SpawnParticle(x, y, Math.Cos(angle) * speed, Math.Sin(angle) * speed,
                    GameConstants.SPAWN_ANIM_DURATION, size, color);
            }
        }

        /// <summary>
        /// Mage projectile trail efekti (v3).
        /// </summary>
        public void SpawnMageTrail(double x, double y)
        {
            if (FxQuality == 0) return;
            var color = Color.FromRgb(100, 0, 255);
            double angle = MathHelper.RandomAngle();
            double speed = MathHelper.RandomRange(5, 20);
            SpawnParticle(x, y, Math.Cos(angle) * speed, Math.Sin(angle) * speed,
                0.3, 3, color);
        }

        public void Update(double deltaTime)
        {
            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                _particles[i].Update(deltaTime);
                if (!_particles[i].IsActive)
                {
                    _pool.Enqueue(_particles[i]);
                    _particles.RemoveAt(i);
                }
            }
        }

        public void Clear()
        {
            foreach (var p in _particles) _pool.Enqueue(p);
            _particles.Clear();
        }

        private void SpawnParticle(double x, double y, double vx, double vy,
            double lifetime, double size, Color color)
        {
            // Particle cap — recycle oldest if over limit (swap to end for O(1) removal)
            while (_particles.Count >= GameConstants.PARTICLE_MAX_ACTIVE)
            {
                var oldest = _particles[0];
                _pool.Enqueue(oldest);
                int last = _particles.Count - 1;
                _particles[0] = _particles[last];
                _particles.RemoveAt(last);
            }

            Particle p;
            if (_pool.Count > 0) p = _pool.Dequeue();
            else p = new Particle();

            p.Initialize(x, y, vx, vy, lifetime, size, color);
            _particles.Add(p);
        }
    }
}
