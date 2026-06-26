using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Media;
using SurvivalArena.Constants;
using SurvivalArena.Enums;
using SurvivalArena.Helpers;
using SurvivalArena.Models;


namespace SurvivalArena.Services
{
    /// <summary>
    /// Ana oyun motoru. Game loop, spawn, collision ve tüm oyun mantığını yönetir.
    /// DispatcherTimer ile ~60 FPS çalışır.
    /// Object pooling ile optimize edilmiştir.
    /// </summary>
    public class GameEngine
    {
        // === Ayar Toggle'ları (SettingsWindow'dan güncellenir) ===
        public bool DashEnabled { get; set; } = true;
        public bool AutoAimEnabled { get; set; } = true;
        public bool ScreenShakeEnabled { get; set; } = true;
        public bool DamagePopupEnabled { get; set; } = true;
        public bool CritPopupEnabled { get; set; } = true;
        public int ShadowQuality { get; set; } = 2;

        private int _fxQuality = 2;
        public int FxQuality
        {
            get => _fxQuality;
            set
            {
                _fxQuality = value;
                _particleService.FxQuality = value;
            }
        }

        // === Oyun Durumu ===
        private readonly Player _player = new();
        private readonly List<Enemy> _enemies = new();
        private readonly List<Projectile> _projectiles = new();
        private readonly List<XpOrb> _xpOrbs = new();
        private readonly List<EnemyProjectile> _enemyProjectiles = new();
        private readonly List<DamagePopup> _damagePopups = new();
        private readonly ParticleService _particleService = new();
        private readonly UpgradeService _upgradeService = new();
        private readonly AudioService _audioService;
        private readonly InputService _inputService;

        // Object Pools
        private readonly Queue<Enemy> _enemyPool = new();
        private readonly Queue<Projectile> _projectilePool = new();
        private readonly Queue<XpOrb> _xpOrbPool = new();
        private readonly Queue<EnemyProjectile> _enemyProjPool = new();
        private readonly Queue<DamagePopup> _popupPool = new();

        // Spatial partitioning (v6: optimization)
        private readonly SpatialGrid _spatialGrid = new(
            GameConstants.MAP_WIDTH, GameConstants.MAP_HEIGHT,
            GameConstants.SPATIAL_GRID_CELL_SIZE);
        private int _frameCounter;

        // Zamanlayıcılar
        private double _enemySpawnTimer;
        private double _fireTimer;
        private double _difficultyTimer;
        private double _bossTimer;
        private double _gameTime;
        private double _currentSpawnInterval;
        private double _difficultyHpMult = 1.0;
        private double _difficultyDmgMult = 1.0;
        private double _difficultySpeedMult = 1.0;
        private int _difficultyLevel;

        // Dalga sistemi (v2)
        private double _waveBurstTimer;

        // İstatistikler
        private int _killCount;
        private int _score;
        private bool _bossActive;

        // Kamera
        private double _cameraX, _cameraY;
        private double _viewportWidth, _viewportHeight;

        // Durum
        private GameState _state = GameState.MainMenu;
        private DifficultyLevel _difficulty = DifficultyLevel.Normal;
        private bool _gameRunning;
        private readonly Stopwatch _stopwatch = new();
        private long _lastTickMs;

        // Player death animation
        private double _playerDeathTimer;
        private bool _playerDeathParticlesSpawned;

        // Mouse hedef (ekran koordinatları)
        private double _mouseScreenX, _mouseScreenY;

        // === Public Properties ===
        public Player Player => _player;
        public IReadOnlyList<Enemy> Enemies => _enemies;
        public IReadOnlyList<Projectile> Projectiles => _projectiles;
        public IReadOnlyList<XpOrb> XpOrbs => _xpOrbs;
        public IReadOnlyList<EnemyProjectile> EnemyProjectiles => _enemyProjectiles;
        public IReadOnlyList<DamagePopup> DamagePopups => _damagePopups;
        public ParticleService ParticleService => _particleService;
        public double CameraX => _cameraX;
        public double CameraY => _cameraY;
        public double GameTime => _gameTime;
        public int Score => _score;
        public int KillCount => _killCount;
        public bool BossActive => _bossActive;
        public GameState State => _state;
        public double PlayerDeathAlpha => _state == GameState.PlayerDying
            ? Math.Max(0, _playerDeathTimer / GameConstants.PLAYER_DEATH_FADE_DURATION)
            : 1.0;
        public int FrameCounter => _frameCounter;

        // Debug info
        public int ActiveEnemyCount => _enemies.Count;
        public int ActiveProjectileCount => _projectiles.Count;
        public int ActiveParticleCount => _particleService.Particles.Count;

        // === Events ===
        public event Action? OnTick;
        public event Action<List<Upgrade>>? OnLevelUp;
        public event Action? OnGameOver;
        public event Action? OnBossSpawn;
        public event Action<double, double>? OnScreenShake;

        public GameEngine(InputService inputService, AudioService audioService)
        {
            _inputService = inputService;
            _audioService = audioService;
            _currentSpawnInterval = GameConstants.ENEMY_SPAWN_INTERVAL_BASE;

            // Object pool başlangıç
            for (int i = 0; i < 100; i++) _enemyPool.Enqueue(new Enemy());
            for (int i = 0; i < 200; i++) _projectilePool.Enqueue(new Projectile());
            for (int i = 0; i < 100; i++) _xpOrbPool.Enqueue(new XpOrb());
            for (int i = 0; i < 50; i++) _enemyProjPool.Enqueue(new EnemyProjectile());
            for (int i = 0; i < 50; i++) _popupPool.Enqueue(new DamagePopup());
        }

        public void SetViewport(double width, double height)
        {
            _viewportWidth = width;
            _viewportHeight = height;
        }

        public void SetMousePosition(double screenX, double screenY)
        {
            _mouseScreenX = screenX;
            _mouseScreenY = screenY;
        }

        public void SetDifficulty(DifficultyLevel diff) => _difficulty = diff;

        /// <summary>
        /// Yeni oyun başlatır.
        /// </summary>
        public void StartGame()
        {
            _player.Reset();
            _enemies.Clear();
            _projectiles.Clear();
            _xpOrbs.Clear();
            _enemyProjectiles.Clear();
            _damagePopups.Clear();
            _particleService.Clear();
            _enemySpawnTimer = 0;
            _fireTimer = 0;
            _difficultyTimer = 0;
            _bossTimer = 0;
            _waveBurstTimer = GameConstants.WAVE_BURST_INTERVAL;
            _gameTime = 0;
            _killCount = 0;
            _score = 0;
            _bossActive = false;
            _difficultyLevel = 0;
            _difficultyHpMult = 1.0;
            _difficultyDmgMult = 1.0;
            _difficultySpeedMult = 1.0;
            _currentSpawnInterval = GameConstants.ENEMY_SPAWN_INTERVAL_BASE;

            double diffMult = _difficulty switch
            {
                DifficultyLevel.Easy => GameConstants.DIFFICULTY_EASY_MULT,
                DifficultyLevel.Hard => GameConstants.DIFFICULTY_HARD_MULT,
                DifficultyLevel.Hell => GameConstants.DIFFICULTY_HELL_MULT,
                _ => GameConstants.DIFFICULTY_NORMAL_MULT
            };
            _currentSpawnInterval /= diffMult;

            _state = GameState.Playing;
            _stopwatch.Restart();
            _lastTickMs = 0;

            if (!_gameRunning)
            {
                _gameRunning = true;
                CompositionTarget.Rendering += GameLoop;
            }

            _audioService.PlayBackgroundMusic();
        }

        public void PauseGame()
        {
            if (_state != GameState.Playing) return;
            _state = GameState.Paused;
        }

        public void ResumeGame()
        {
            if (_state != GameState.Paused && _state != GameState.LevelUp) return;
            _state = GameState.Playing;
            _stopwatch.Restart();
            _lastTickMs = 0;
        }

        public void StopGame()
        {
            _gameRunning = false;
            CompositionTarget.Rendering -= GameLoop;
            _stopwatch.Stop();
            _audioService.StopMusic();
        }

        /// <summary>
        /// Level up upgrade seçimi.
        /// </summary>
        public void SelectUpgrade(Upgrade upgrade)
        {
            _upgradeService.ApplyUpgrade(_player, upgrade);
            _audioService.PlayLevelUp();
            ResumeGame();
        }

        // === ANA OYUN DÖNGÜSÜ ===
        private void GameLoop(object? sender, EventArgs e)
        {
            long nowMs = _stopwatch.ElapsedMilliseconds;
            long elapsedMs = nowMs - _lastTickMs;
            if (elapsedMs < GameConstants.TICK_INTERVAL_MS) return; // frame limiter
            _lastTickMs = nowMs;

            // Fixed timestep — never use variable dt in game logic
            double dt = GameConstants.DELTA_TIME;
            if (elapsedMs > 50) dt = 0.05; // lag spike cap

            if (_state == GameState.PlayerDying)
            {
                UpdatePlayerDeath(dt);
                _particleService.Update(dt);
                UpdateCamera();
                OnTick?.Invoke();
                return;
            }

            if (_state != GameState.Playing) return;

            _gameTime += dt;
            _frameCounter++;

            UpdatePlayer(dt);
            UpdateAutoFire(dt);
            UpdateProjectiles(dt);
            UpdateEnemySpawning(dt);
            UpdateEnemies(dt);
            UpdateMageAttacks(dt);
            UpdateEnemyProjectiles(dt);
            RebuildSpatialGrid();
            CheckCollisions();
            UpdateXpOrbs(dt);
            UpdateDamagePopups(dt);
            UpdateDyingEnemies(dt);
            _particleService.Update(dt);
            UpdateCamera();
            UpdateDifficulty(dt);
            UpdateScore(dt);

            OnTick?.Invoke();
        }

        // === OYUNCU GÜNCELLEMESİ ===
        private void UpdatePlayer(double dt)
        {
            // Dokunulmazlık zamanlayıcısı
            if (_player.InvincibilityTimer > 0)
                _player.InvincibilityTimer -= dt;

            // Dash cooldown
            if (_player.DashCooldownTimer > 0)
                _player.DashCooldownTimer -= dt;

            // Dash hareketi
            if (_player.IsDashing)
            {
                _player.DashTimer -= dt;
                if (_player.DashTimer <= 0)
                {
                    _player.IsDashing = false;
                }
                else
                {
                    _player.X += _player.DashDirX * GameConstants.PLAYER_DASH_SPEED * dt;
                    _player.Y += _player.DashDirY * GameConstants.PLAYER_DASH_SPEED * dt;
                    ClampPlayerToMap();
                    return;
                }
            }

            // Normal hareket
            double hAxis = _inputService.GetHorizontalAxis();
            double vAxis = _inputService.GetVerticalAxis();

            if (hAxis != 0 || vAxis != 0)
            {
                var (nx, ny) = MathHelper.Normalize(hAxis, vAxis);
                _player.X += nx * _player.Speed * dt;
                _player.Y += ny * _player.Speed * dt;
                ClampPlayerToMap();

                // Dash tetikleme (ayarlardan kapatılabilir)
                if (DashEnabled && _inputService.IsDashPressed() && _player.DashCooldownTimer <= 0)
                {
                    _player.IsDashing = true;
                    _player.DashTimer = GameConstants.PLAYER_DASH_DURATION;
                    _player.DashCooldownTimer = _player.DashCooldown;
                    _player.DashDirX = nx;
                    _player.DashDirY = ny;
                    _audioService.PlayDash();
                }
            }
        }

        private void ClampPlayerToMap()
        {
            _player.X = MathHelper.Clamp(_player.X, 0, GameConstants.MAP_WIDTH - _player.Size);
            _player.Y = MathHelper.Clamp(_player.Y, 0, GameConstants.MAP_HEIGHT - _player.Size);
        }

        // === OTOMATİK ATEŞ ===
        private void UpdateAutoFire(double dt)
        {
            _fireTimer -= dt;
            if (_fireTimer > 0) return;
            _fireTimer = _player.FireRate;

            // Hibrit sistem: Mouse basılıysa mouse yönüne, değilse en yakın düşmana
            double targetX, targetY;
            bool hasTarget = false;

            if (_inputService.IsMouseDown || _inputService.IsFirePressed())
            {
                // Mouse yönüne ateş (ekran -> dünya koordinatı)
                targetX = _mouseScreenX + _cameraX;
                targetY = _mouseScreenY + _cameraY;
                hasTarget = true;
            }
            else if (AutoAimEnabled)
            {
                // En yakın düşmana otomatik ateş (ayarlardan kapatılabilir)
                var nearest = FindNearestEnemy();
                if (nearest != null)
                {
                    targetX = nearest.X + nearest.Size / 2;
                    targetY = nearest.Y + nearest.Size / 2;
                    hasTarget = true;
                }
                else { targetX = 0; targetY = 0; }
            }
            else { targetX = 0; targetY = 0; }

            if (!hasTarget) return;

            double playerCenterX = _player.X + _player.Size / 2;
            double playerCenterY = _player.Y + _player.Size / 2;
            var (dirX, dirY) = MathHelper.Normalize(targetX - playerCenterX, targetY - playerCenterY);
            if (dirX == 0 && dirY == 0) return;

            FireProjectiles(playerCenterX, playerCenterY, dirX, dirY);
            _audioService.PlayShoot();
        }

        private void FireProjectiles(double fromX, double fromY, double dirX, double dirY)
        {
            int count = _player.ProjectileCount;
            double spreadAngle = 0.15; // Mermi yayılma açısı (radyan)

            for (int i = 0; i < count; i++)
            {
                double angle = Math.Atan2(dirY, dirX);
                if (count > 1)
                {
                    double offset = (i - (count - 1) / 2.0) * spreadAngle;
                    angle += offset;
                }

                double dx = Math.Cos(angle);
                double dy = Math.Sin(angle);
                bool isCrit = MathHelper.Chance(_player.CritChance);
                double damage = isCrit ? _player.Damage * GameConstants.PLAYER_CRIT_MULTIPLIER : _player.Damage;

                Projectile proj;
                if (_projectilePool.Count > 0) proj = _projectilePool.Dequeue();
                else proj = new Projectile();

                proj.Initialize(fromX, fromY, dx, dy, damage, _player.HasFreezeShot, isCrit);
                _projectiles.Add(proj);
            }
        }

        private Enemy? FindNearestEnemy()
        {
            Enemy? nearest = null;
            double minDist = double.MaxValue;
            double px = _player.X + _player.Size / 2;
            double py = _player.Y + _player.Size / 2;

            for (int i = 0; i < _enemies.Count; i++)
            {
                var e = _enemies[i];
                if (!e.IsAlive) continue;
                double dist = MathHelper.Distance(px, py, e.X + e.Size / 2, e.Y + e.Size / 2);
                if (dist < minDist)
                {
                    minDist = dist;
                    nearest = e;
                }
            }
            return nearest;
        }

        // === MERMİ GÜNCELLEMESİ ===
        private void UpdateProjectiles(double dt)
        {
            for (int i = _projectiles.Count - 1; i >= 0; i--)
            {
                _projectiles[i].Update(dt);
                if (!_projectiles[i].IsActive)
                {
                    _projectilePool.Enqueue(_projectiles[i]);
                    _projectiles.RemoveAt(i);
                }
            }
        }

        // === DÜŞMAN SPAWN (v2: dalga + kuşatma sistemi) ===
        private void UpdateEnemySpawning(double dt)
        {
            _enemySpawnTimer -= dt;
            _bossTimer += dt;
            _waveBurstTimer -= dt;

            // Boss spawn kontrolü
            if (_bossTimer >= GameConstants.BOSS_SPAWN_INTERVAL && !_bossActive)
            {
                _bossTimer = 0;
                SpawnBoss();
            }

            // Dalga patlaması (v2): Her 15 saniyede toplu spawn
            if (_waveBurstTimer <= 0)
            {
                _waveBurstTimer = GameConstants.WAVE_BURST_INTERVAL;
                int burstCount = MathHelper.RandomInt(
                    GameConstants.WAVE_BURST_MIN_COUNT,
                    GameConstants.WAVE_BURST_MAX_COUNT + _difficultyLevel * 2);
                SpawnWaveBurst(burstCount);
            }

            // Normal spawn
            if (_enemySpawnTimer > 0) return;
            _enemySpawnTimer = _currentSpawnInterval;

            if (_enemies.Count >= GameConstants.ENEMY_MAX_COUNT) return;

            EnemyType type = RollEnemyType();
            SpawnEnemy(type);
        }

        /// <summary>Toplu dalga: Oyuncunun etrafını saran düşmanlar.</summary>
        private void SpawnWaveBurst(int count)
        {
            double px = _player.X + _player.Size / 2;
            double py = _player.Y + _player.Size / 2;
            double radius = GameConstants.ENEMY_SPAWN_DISTANCE;

            for (int i = 0; i < count && _enemies.Count < GameConstants.ENEMY_MAX_COUNT; i++)
            {
                // Oyuncunun etrafında eşit dağılımlı kuşatma spawnu
                double angle = (2 * Math.PI / count) * i + MathHelper.RandomRange(-0.3, 0.3);
                double x = px + Math.Cos(angle) * radius;
                double y = py + Math.Sin(angle) * radius;
                x = MathHelper.Clamp(x, 0, GameConstants.MAP_WIDTH);
                y = MathHelper.Clamp(y, 0, GameConstants.MAP_HEIGHT);

                EnemyType type = RollEnemyType();
                Enemy enemy;
                if (_enemyPool.Count > 0) enemy = _enemyPool.Dequeue();
                else enemy = new Enemy();
                enemy.Initialize(type, x, y, _difficultyHpMult);
                _enemies.Add(enemy);
            }
        }

        private void SpawnEnemy(EnemyType type)
        {
            Enemy enemy;
            if (_enemyPool.Count > 0) enemy = _enemyPool.Dequeue();
            else enemy = new Enemy();

            // Kuşatma spawn: oyuncuya yakın kenarlardan
            double px = _player.X + _player.Size / 2;
            double py = _player.Y + _player.Size / 2;
            double spawnDist = GameConstants.ENEMY_SPAWN_DISTANCE;
            double angle = MathHelper.RandomAngle();
            double x = px + Math.Cos(angle) * spawnDist;
            double y = py + Math.Sin(angle) * spawnDist;
            x = MathHelper.Clamp(x, 0, GameConstants.MAP_WIDTH);
            y = MathHelper.Clamp(y, 0, GameConstants.MAP_HEIGHT);

            enemy.Initialize(type, x, y, _difficultyHpMult);
            _enemies.Add(enemy);
        }

        private void SpawnBoss()
        {
            _bossActive = true;
            SpawnEnemy(EnemyType.Boss);
            OnBossSpawn?.Invoke();
            if (ScreenShakeEnabled)
                OnScreenShake?.Invoke(GameConstants.SHAKE_INTENSITY_BOSS, GameConstants.SHAKE_DURATION * 2);
        }

        /// <summary>Zamana göre düşman türü kilidi açma.</summary>
        private EnemyType RollEnemyType()
        {
            double roll = MathHelper.RandomRange(0, 1);
            bool fastUnlocked = _gameTime >= GameConstants.FAST_ENEMY_UNLOCK_TIME;
            bool tankUnlocked = _gameTime >= GameConstants.TANK_ENEMY_UNLOCK_TIME;
            bool mageUnlocked = _gameTime >= GameConstants.MAGE_ENEMY_UNLOCK_TIME;

            double fastChance = fastUnlocked ? Math.Min(0.15 + _difficultyLevel * 0.04, 0.35) : 0;
            double tankChance = tankUnlocked ? Math.Min(0.08 + _difficultyLevel * 0.03, 0.25) : 0;
            double mageChance = mageUnlocked ? Math.Min(0.10 + _difficultyLevel * 0.02, 0.20) : 0;

            if (roll < tankChance) return EnemyType.Tank;
            if (roll < tankChance + fastChance) return EnemyType.Fast;
            if (roll < tankChance + fastChance + mageChance) return EnemyType.Mage;
            return EnemyType.Normal;
        }

        // === DÜŞMAN HAREKETİ (v6: staggered AI) ===
        private void UpdateEnemies(double dt)
        {
            double px = _player.X + _player.Size / 2;
            double py = _player.Y + _player.Size / 2;
            int stagger = GameConstants.ENEMY_AI_STAGGER_COUNT;
            int frameMod = _frameCounter % stagger;

            for (int i = _enemies.Count - 1; i >= 0; i--)
            {
                var enemy = _enemies[i];
                if (!enemy.IsAlive && !enemy.IsDying)
                {
                    _enemyPool.Enqueue(enemy);
                    _enemies.RemoveAt(i);
                    continue;
                }

                // Dying enemy'ler hareket etmez
                if (enemy.IsDying) continue;

                // Despawn enemies too far from player (v7)
                double dx = (enemy.X + enemy.Size / 2) - px;
                double dy = (enemy.Y + enemy.Size / 2) - py;
                if (dx * dx + dy * dy > GameConstants.ENEMY_DESPAWN_DISTANCE * GameConstants.ENEMY_DESPAWN_DISTANCE)
                {
                    enemy.Deactivate();
                    _enemyPool.Enqueue(enemy);
                    _enemies.RemoveAt(i);
                    continue;
                }

                // Staggered AI: sadece her 6 frame'de 1/6 düşman hareket hesaplar
                // Zamanlayıcılar her frame güncellenir (cooldown doğruluğu için)
                if (enemy.DamageCooldown > 0) enemy.DamageCooldown -= dt;
                if (enemy.FreezeTimer > 0) enemy.FreezeTimer -= dt;
                if (enemy.HitFlashTimer > 0) enemy.HitFlashTimer -= dt;
                if (enemy.SpawnTimer > 0) enemy.SpawnTimer -= dt;

                if (i % stagger == frameMod)
                    enemy.MoveToward(px, py, dt * stagger); // compensate for skipped frames
            }
        }

        /// <summary>Her frame spatial grid'i yeniden oluşturur.</summary>
        private void RebuildSpatialGrid()
        {
            _spatialGrid.Clear();
            for (int i = 0; i < _enemies.Count; i++)
            {
                var e = _enemies[i];
                if (e.IsAlive)
                    _spatialGrid.Insert(i, e.X, e.Y, e.Size);
            }
        }

        // === ÇARPIŞMA KONTROLÜ (v6: spatial grid) ===
        private void CheckCollisions()
        {
            double px = _player.X, py = _player.Y, ps = _player.Size;

            // Mermi ↔ Düşman (spatial grid ile O(P*k))
            for (int i = _projectiles.Count - 1; i >= 0; i--)
            {
                var proj = _projectiles[i];
                if (!proj.IsActive) continue;

                double projX = proj.X - proj.Size / 2;
                double projY = proj.Y - proj.Size / 2;
                var nearby = _spatialGrid.Query(projX, projY, proj.Size);

                bool hit = false;
                for (int n = 0; n < nearby.Count; n++)
                {
                    int j = nearby[n];
                    if (j >= _enemies.Count) continue;
                    var enemy = _enemies[j];
                    if (!enemy.IsAlive) continue;

                    if (CollisionHelper.Intersects(
                        projX, projY, proj.Size, proj.Size,
                        enemy.X, enemy.Y, enemy.Size, enemy.Size))
                    {
                        SpawnDamagePopup(enemy.X + enemy.Size / 2, enemy.Y, proj.Damage, proj.IsCritical);

                        bool killed = enemy.TakeDamage(proj.Damage);
                        if (proj.IsFreezeShot) enemy.ApplyFreeze();

                        var hitColor = proj.IsCritical ? Colors.Yellow : Colors.White;
                        _particleService.SpawnHitParticles(
                            enemy.X + enemy.Size / 2, enemy.Y + enemy.Size / 2, hitColor);
                        _audioService.PlayHit();

                        if (killed)
                            OnEnemyKilled(enemy);

                        proj.Deactivate();
                        _projectilePool.Enqueue(proj);
                        _projectiles.RemoveAt(i);
                        hit = true;
                        break;
                    }
                }
                if (hit) continue;
            }

            // Oyuncu ↔ Düşman (spatial grid)
            var playerNearby = _spatialGrid.Query(px, py, ps);
            for (int n = 0; n < playerNearby.Count; n++)
            {
                int i = playerNearby[n];
                if (i >= _enemies.Count) continue;
                var enemy = _enemies[i];
                if (!enemy.IsAlive || enemy.DamageCooldown > 0) continue;

                if (CollisionHelper.Intersects(px, py, ps, ps,
                    enemy.X, enemy.Y, enemy.Size, enemy.Size))
                {
                    if (!_player.IsDashing)
                    {
                        bool dead = _player.TakeDamage(enemy.Damage * _difficultyDmgMult);
                        enemy.DamageCooldown = GameConstants.ENEMY_DAMAGE_COOLDOWN;
                        _particleService.SpawnHitParticles(px + ps / 2, py + ps / 2, Colors.Red);
                        if (ScreenShakeEnabled)
                            OnScreenShake?.Invoke(GameConstants.SHAKE_INTENSITY_HIT, GameConstants.SHAKE_DURATION);

                        if (dead)
                        {
                            StartPlayerDeath();
                            return;
                        }
                    }
                }
            }
        }

        private void OnEnemyKilled(Enemy enemy)
        {
            _killCount++;

            // Fade-out başlat (hemen silme)
            enemy.StartDying();

            // XP orb düşür
            XpOrb orb;
            if (_xpOrbPool.Count > 0) orb = _xpOrbPool.Dequeue();
            else orb = new XpOrb();
            orb.Initialize(enemy.X + enemy.Size / 2, enemy.Y + enemy.Size / 2, enemy.XpReward, enemy.Type);
            _xpOrbs.Add(orb);

            // Ölüm efekti + Neon particle
            var deathColor = enemy.Type switch
            {
                EnemyType.Fast => Color.FromRgb(0, 255, 100),
                EnemyType.Tank => Color.FromRgb(153, 50, 204),
                EnemyType.Mage => Color.FromRgb(0, 180, 255),
                EnemyType.Boss => Color.FromRgb(255, 0, 0),
                _ => Color.FromRgb(200, 200, 200)
            };
            double cx = enemy.X + enemy.Size / 2;
            double cy = enemy.Y + enemy.Size / 2;
            _particleService.SpawnDeathParticles(cx, cy, deathColor);
            _particleService.SpawnNeonParticles(cx, cy);
            _audioService.PlayExplosion();

            // Boss öldü mü
            if (enemy.Type == EnemyType.Boss)
            {
                _bossActive = false;
                _score += GameConstants.SCORE_PER_BOSS_KILL;
            }
            else
            {
                _score += GameConstants.SCORE_PER_KILL;
            }
        }

        // === XP ORB GÜNCELLEMESİ ===
        private void UpdateXpOrbs(double dt)
        {
            double px = _player.X + _player.Size / 2;
            double py = _player.Y + _player.Size / 2;

            for (int i = _xpOrbs.Count - 1; i >= 0; i--)
            {
                var orb = _xpOrbs[i];
                if (!orb.IsActive)
                {
                    _xpOrbPool.Enqueue(orb);
                    _xpOrbs.RemoveAt(i);
                    continue;
                }

                double dist = MathHelper.Distance(px, py, orb.X, orb.Y);

                // Mıknatıs etkisi
                if (dist < _player.XpMagnetRadius)
                {
                    var (nx, ny) = MathHelper.Normalize(px - orb.X, py - orb.Y);
                    orb.X += nx * GameConstants.XP_MAGNET_SPEED * dt;
                    orb.Y += ny * GameConstants.XP_MAGNET_SPEED * dt;
                    orb.IsBeingMagneted = true;
                }

                // Toplama
                if (dist < GameConstants.XP_COLLECT_RADIUS)
                {
                    bool levelUp = _player.GainXp(orb.Value);
                    _particleService.SpawnXpParticles(orb.X, orb.Y);
                    _audioService.PlayPickup();
                    orb.Deactivate();

                    if (levelUp)
                    {
                        _state = GameState.LevelUp;
                        var upgrades = _upgradeService.GetRandomUpgrades(3);
                        OnLevelUp?.Invoke(upgrades);
                    }
                }
            }
        }

        // === KAMERA ===
        private void UpdateCamera()
        {
            double targetX = _player.X + _player.Size / 2 - _viewportWidth / 2;
            double targetY = _player.Y + _player.Size / 2 - _viewportHeight / 2;
            targetX = MathHelper.Clamp(targetX, 0, GameConstants.MAP_WIDTH - _viewportWidth);
            targetY = MathHelper.Clamp(targetY, 0, GameConstants.MAP_HEIGHT - _viewportHeight);
            _cameraX = MathHelper.Lerp(_cameraX, targetX, GameConstants.CAMERA_SMOOTH);
            _cameraY = MathHelper.Lerp(_cameraY, targetY, GameConstants.CAMERA_SMOOTH);
        }

        // === ZORLUK ARTIŞI ===
        private void UpdateDifficulty(double dt)
        {
            _difficultyTimer += dt;
            if (_difficultyTimer >= GameConstants.DIFFICULTY_INCREASE_INTERVAL)
            {
                _difficultyTimer = 0;
                _difficultyLevel++;
                _currentSpawnInterval = Math.Max(
                    _currentSpawnInterval * GameConstants.DIFFICULTY_SPAWN_RATE_MULT,
                    GameConstants.ENEMY_SPAWN_MIN_INTERVAL);
                _difficultyHpMult *= GameConstants.DIFFICULTY_HP_MULT;
                _difficultyDmgMult *= GameConstants.DIFFICULTY_DAMAGE_MULT;
                _difficultySpeedMult *= GameConstants.DIFFICULTY_SPEED_MULT;
            }
        }

        private void UpdateScore(double dt)
        {
            _score += (int)(GameConstants.SCORE_PER_SECOND * dt);
        }

        // === MAGE ATEŞ SİSTEMİ (v3) ===
        private void UpdateMageAttacks(double dt)
        {
            double px = _player.X + _player.Size / 2;
            double py = _player.Y + _player.Size / 2;

            for (int i = 0; i < _enemies.Count; i++)
            {
                var enemy = _enemies[i];
                if (enemy.Type != EnemyType.Mage || !enemy.IsAlive || enemy.IsDying) continue;

                enemy.MageFireTimer -= dt;
                if (enemy.MageFireTimer > 0) continue;
                enemy.MageFireTimer = GameConstants.MAGE_FIRE_RATE;

                double ex = enemy.X + enemy.Size / 2;
                double ey = enemy.Y + enemy.Size / 2;
                double dist = MathHelper.Distance(ex, ey, px, py);
                if (dist > GameConstants.MAGE_ATTACK_RANGE * 1.5) continue;

                var (dx, dy) = MathHelper.Normalize(px - ex, py - ey);
                EnemyProjectile ep;
                if (_enemyProjPool.Count > 0) ep = _enemyProjPool.Dequeue();
                else ep = new EnemyProjectile();
                ep.Initialize(ex, ey, dx, dy, enemy.Damage);
                _enemyProjectiles.Add(ep);
            }
        }

        // === DÜŞMAN MERMİ GÜNCELLEMESİ (v3) ===
        private void UpdateEnemyProjectiles(double dt)
        {
            double px = _player.X, py = _player.Y, ps = _player.Size;

            for (int i = _enemyProjectiles.Count - 1; i >= 0; i--)
            {
                var ep = _enemyProjectiles[i];
                ep.Update(dt);

                if (!ep.IsActive)
                {
                    _enemyProjPool.Enqueue(ep);
                    _enemyProjectiles.RemoveAt(i);
                    continue;
                }

                // Oyuncu ile çarpışma
                if (!_player.IsDashing && CollisionHelper.Intersects(
                    ep.X - ep.Size / 2, ep.Y - ep.Size / 2, ep.Size, ep.Size,
                    px, py, ps, ps))
                {
                    bool dead = _player.TakeDamage(ep.Damage * _difficultyDmgMult);
                    _particleService.SpawnHitParticles(px + ps / 2, py + ps / 2, Colors.Purple);
                    if (ScreenShakeEnabled)
                        OnScreenShake?.Invoke(GameConstants.SHAKE_INTENSITY_HIT, GameConstants.SHAKE_DURATION);
                    ep.Deactivate();
                    _enemyProjPool.Enqueue(ep);
                    _enemyProjectiles.RemoveAt(i);

                    if (dead)
                    {
                        StartPlayerDeath();
                        return;
                    }
                }
            }
        }

        // === DAMAGE POPUP GÜNCELLEMESİ (v3) ===
        private void UpdateDamagePopups(double dt)
        {
            for (int i = _damagePopups.Count - 1; i >= 0; i--)
            {
                _damagePopups[i].Update(dt);
                if (!_damagePopups[i].IsActive)
                {
                    _popupPool.Enqueue(_damagePopups[i]);
                    _damagePopups.RemoveAt(i);
                }
            }
        }

        private void SpawnDamagePopup(double x, double y, double damage, bool isCritical)
        {
            // Hasar/Kritik göstergesi ayardan kapatılabilir
            if (!DamagePopupEnabled) return;
            if (isCritical && !CritPopupEnabled) return;

            DamagePopup popup;
            if (_popupPool.Count > 0) popup = _popupPool.Dequeue();
            else popup = new DamagePopup();
            popup.Initialize(x + MathHelper.RandomRange(-10, 10), y, damage, isCritical);
            _damagePopups.Add(popup);
        }

        // === FADE-OUT ÖLÜM ANİMASYONU (v3) ===
        private void UpdateDyingEnemies(double dt)
        {
            for (int i = _enemies.Count - 1; i >= 0; i--)
            {
                var enemy = _enemies[i];
                if (!enemy.IsDying) continue;

                enemy.FadeOutTimer -= dt;
                if (enemy.FadeOutTimer <= 0)
                {
                    enemy.Deactivate();
                    _enemyPool.Enqueue(enemy);
                    _enemies.RemoveAt(i);
                }
            }
        }

        // === PLAYER DEATH ANIMATION (v5) ===
        private void StartPlayerDeath()
        {
            _state = GameState.PlayerDying;
            _playerDeathTimer = GameConstants.PLAYER_DEATH_FADE_DURATION;
            _playerDeathParticlesSpawned = false;
            _audioService.PlayExplosion();
            if (ScreenShakeEnabled)
                OnScreenShake?.Invoke(GameConstants.SHAKE_INTENSITY_BOSS, GameConstants.SHAKE_DURATION * 2);
        }

        private void UpdatePlayerDeath(double dt)
        {
            _playerDeathTimer -= dt;

            // Spawn purple death particles once at the start
            if (!_playerDeathParticlesSpawned)
            {
                _playerDeathParticlesSpawned = true;
                double cx = _player.X + _player.Size / 2;
                double cy = _player.Y + _player.Size / 2;
                var deathColor = Color.FromRgb(
                    GameConstants.PLAYER_GLOW_R,
                    GameConstants.PLAYER_GLOW_G,
                    GameConstants.PLAYER_GLOW_B);

                for (int i = 0; i < GameConstants.PLAYER_DEATH_PARTICLE_COUNT; i++)
                {
                    double angle = MathHelper.RandomAngle();
                    double speed = MathHelper.RandomRange(80, GameConstants.PLAYER_DEATH_PARTICLE_SPEED);
                    double size = MathHelper.RandomRange(GameConstants.PARTICLE_SIZE_MIN, GameConstants.PARTICLE_SIZE_MAX + 3);
                    _particleService.SpawnDeathParticles(cx, cy, deathColor);
                }
            }

            if (_playerDeathTimer <= 0)
            {
                _state = GameState.GameOver;
                _audioService.StopMusic();
                OnGameOver?.Invoke();
            }
        }
    }
}
