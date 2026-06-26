namespace SurvivalArena.Constants
{
    /// <summary>
    /// Oyun genelinde kullanılan tüm sabit değerler.
    /// Magic number kullanımını önlemek için tüm önemli değerler burada tanımlanır.
    /// v3: Mage düşman, sprite sistemi ve görsel efekt sabitleri eklendi.
    /// </summary>
    public static class GameConstants
    {
        // === Game Loop ===
        public const int TICK_INTERVAL_MS = 16;
        public const double DELTA_TIME = 0.016;

        // === Performance / Optimization ===
        public const int SPATIAL_GRID_CELL_SIZE = 200;
        public const int ENEMY_AI_STAGGER_COUNT = 6;
        public const int MINIMAP_UPDATE_FRAMES = 6;
        public const int DEBUG_UPDATE_FRAMES = 15;
        public const int PARTICLE_MAX_ACTIVE = 50;
        public const int HUD_TIMER_UPDATE_FRAMES = 6;
        public const double ENEMY_DESPAWN_DISTANCE = 1500;
        public const int PRE_POOL_ENEMIES = 30;
        public const int PRE_POOL_PROJECTILES = 30;
        public const int PRE_POOL_PARTICLES = 50;
        public const int PRE_POOL_XP_ORBS = 30;
        public const int PRE_POOL_ENEMY_PROJS = 20;
        public const int PRE_POOL_POPUPS = 20;
        public const int BG_UPDATE_THRESHOLD = 2;

        // === Harita ===
        public const double MAP_WIDTH = 3000;
        public const double MAP_HEIGHT = 3000;
        public const double TILE_SIZE = 64;

        // === Oyuncu ===
        public const double PLAYER_BASE_SPEED = 170;
        public const double PLAYER_BASE_HP = 120;
        public const double PLAYER_BASE_DAMAGE = 12;
        public const double PLAYER_BASE_FIRE_RATE = 0.4;
        public const double PLAYER_SIZE = 36;
        public const double PLAYER_SPRITE_DISPLAY_SIZE = 96;
        public const double PLAYER_DASH_SPEED = 500;
        public const double PLAYER_DASH_DURATION = 0.15;
        public const double PLAYER_DASH_COOLDOWN = 2.0;
        public const double PLAYER_BASE_CRIT_CHANCE = 0.05;
        public const double PLAYER_CRIT_MULTIPLIER = 2.0;
        public const int PLAYER_BASE_PROJECTILE_COUNT = 1;
        public const double PLAYER_INVINCIBILITY_TIME = 0.5;

        // === Düşmanlar ===
        public const double ENEMY_BASE_SPEED = 80;
        public const double ENEMY_BASE_HP = 25;
        public const double ENEMY_BASE_DAMAGE = 8;
        public const double ENEMY_SIZE = 30;
        public const double ENEMY_DAMAGE_COOLDOWN = 0.8;
        public const double ENEMY_SPAWN_DISTANCE = 550;
        public const double ENEMY_SPAWN_INTERVAL_BASE = 1.8;
        public const double ENEMY_SPAWN_MIN_INTERVAL = 0.25;
        public const int ENEMY_MAX_COUNT = 30;

        // === Fast Enemy (v2: oyuncudan hızlı!) ===
        public const double FAST_ENEMY_SPEED_MULT = 2.0;
        public const double FAST_ENEMY_HP_MULT = 0.5;
        public const double FAST_ENEMY_SIZE = 24;

        // === Tank Enemy ===
        public const double TANK_ENEMY_SPEED_MULT = 0.5;
        public const double TANK_ENEMY_HP_MULT = 3.5;
        public const double TANK_ENEMY_DAMAGE_MULT = 1.8;
        public const double TANK_ENEMY_SIZE = 42;

        // === Mage Enemy (v3) ===
        public const double MAGE_ENEMY_SPEED_MULT = 0.6;
        public const double MAGE_ENEMY_HP_MULT = 1.2;
        public const double MAGE_ENEMY_SIZE = 28;
        public const double MAGE_FIRE_RATE = 2.5;
        public const double MAGE_PROJECTILE_SPEED = 200;
        public const double MAGE_PROJECTILE_DAMAGE = 10;
        public const double MAGE_PROJECTILE_SIZE = 6;
        public const double MAGE_PROJECTILE_LIFETIME = 3.0;
        public const double MAGE_ATTACK_RANGE = 300;
        public const double MAGE_ENEMY_UNLOCK_TIME = 45;
        public const int MAGE_XP_REWARD = 12;

        // === Boss ===
        public const double BOSS_HP_MULT = 25.0;
        public const double BOSS_DAMAGE_MULT = 2.5;
        public const double BOSS_SPEED_MULT = 0.7;
        public const double BOSS_SIZE = 68;
        public const double BOSS_SPAWN_INTERVAL = 90;
        public const int BOSS_XP_REWARD = 75;

        // === Mermiler ===
        public const double PROJECTILE_SPEED = 450;
        public const double PROJECTILE_SIZE = 8;
        public const double PROJECTILE_LIFETIME = 1.8;

        // === Düşman Görsel Boyutları (hitbox'tan bağımsız sprite render boyutu) ===
        public const double ENEMY_DISPLAY_SIZE = 60;
        public const double FAST_ENEMY_DISPLAY_SIZE = 48;
        public const double TANK_ENEMY_DISPLAY_SIZE = 84;
        public const double MAGE_ENEMY_DISPLAY_SIZE = 56;
        public const double BOSS_DISPLAY_SIZE = 128;
        public const double FREEZE_SLOW_MULT = 0.3;
        public const double FREEZE_DURATION = 2.0;

        // === XP Sistemi ===
        public const double XP_ORB_SIZE = 12;           // Normal
        public const double XP_ORB_SIZE_FAST = 10;      // Fast (küçük, hızlı)
        public const double XP_ORB_SIZE_MAGE = 13;      // Mage
        public const double XP_ORB_SIZE_TANK = 15;      // Tank (büyük, değerli)
        public const double XP_ORB_SIZE_BOSS = 20;      // Boss (epik)
        public const double XP_COLLECT_RADIUS = 50;
        public const double XP_MAGNET_RADIUS = 100;
        public const double XP_MAGNET_SPEED = 300;
        public const int XP_REWARD_NORMAL = 5;
        public const int XP_REWARD_FAST = 8;
        public const int XP_REWARD_MAGE = 12;
        public const int XP_REWARD_TANK = 18;
        public const int XP_REWARD_BOSS = 75;
        public const int XP_BASE_TO_LEVEL = 25;
        public const double XP_LEVEL_SCALE = 1.35;

        // === Zorluk Artışı ===
        public const double DIFFICULTY_INCREASE_INTERVAL = 30;
        public const double DIFFICULTY_SPAWN_RATE_MULT = 0.82;
        public const double DIFFICULTY_HP_MULT = 1.12;
        public const double DIFFICULTY_DAMAGE_MULT = 1.08;
        public const double DIFFICULTY_SPEED_MULT = 1.04;

        // === Dalga Sistemi ===
        public const double WAVE_BURST_INTERVAL = 25;
        public const int WAVE_BURST_MIN_COUNT = 3;
        public const int WAVE_BURST_MAX_COUNT = 5;
        public const double FAST_ENEMY_UNLOCK_TIME = 30;
        public const double TANK_ENEMY_UNLOCK_TIME = 60;

        // === Particle ===
        public const int DEATH_PARTICLE_COUNT = 4;
        public const int HIT_PARTICLE_COUNT = 2;
        public const int XP_PARTICLE_COUNT = 3;
        public const double PARTICLE_LIFETIME = 0.5;
        public const double PARTICLE_SPEED = 150;
        public const double PARTICLE_SIZE_MIN = 2;
        public const double PARTICLE_SIZE_MAX = 6;
        public const int NEON_PARTICLE_COUNT = 3;
        public const int SPAWN_PARTICLE_COUNT = 4;

        // === Kamera ===
        public const double CAMERA_SMOOTH = 0.1;

        // === Screen Shake ===
        public const double SHAKE_INTENSITY_HIT = 4;
        public const double SHAKE_INTENSITY_BOSS = 10;
        public const double SHAKE_DURATION = 0.25;

        // === Mini Map ===
        public const double MINIMAP_SIZE = 150;
        public const double MINIMAP_MARGIN = 10;
        public const double MINIMAP_SCALE = 0.05;

        // === Skor ===
        public const int SCORE_PER_KILL = 10;
        public const int SCORE_PER_SECOND = 1;
        public const int SCORE_PER_BOSS_KILL = 100;
        public const int LEADERBOARD_MAX_ENTRIES = 10;

        // === UI ===
        public const double HEALTH_BAR_WIDTH = 200;
        public const double HEALTH_BAR_HEIGHT = 20;
        public const double XP_BAR_WIDTH = 200;
        public const double XP_BAR_HEIGHT = 12;

        // === Zorluk Çarpanları ===
        public const double DIFFICULTY_EASY_MULT = 0.7;
        public const double DIFFICULTY_NORMAL_MULT = 1.0;
        public const double DIFFICULTY_HARD_MULT = 1.4;
        public const double DIFFICULTY_HELL_MULT = 2.0;

        // === Görsel Efekt Süreleri (v3) ===
        public const double FADE_OUT_DURATION = 0.4;
        public const double HIT_FLASH_DURATION = 0.12;
        public const double SPAWN_ANIM_DURATION = 0.3;
        public const double DAMAGE_POPUP_DURATION = 0.8;
        public const double DAMAGE_POPUP_RISE_SPEED = 60;
        public const double BOSS_AURA_PULSE_SPEED = 3.0;
        public const double SHADOW_OPACITY = 0.25;
        public const double SHADOW_SCALE_X = 0.7;
        public const double SHADOW_SCALE_Y = 0.25;

        // === Player Sprite & Mage Theme (v5) ===
        public const string SPRITE_PLAYER = "Assets/Characters/mainch.png";
        public const byte PLAYER_GLOW_R = 0x8B;
        public const byte PLAYER_GLOW_G = 0x00;
        public const byte PLAYER_GLOW_B = 0xCC;
        public const double PLAYER_GLOW_BLUR_RADIUS = 20;
        public const double PLAYER_GLOW_OPACITY = 0.8;

        // Mage projectile colors
        public const byte PROJ_MAGE_R = 0x9B;
        public const byte PROJ_MAGE_G = 0x00;
        public const byte PROJ_MAGE_B = 0xFF;
        public const byte PROJ_CORE_R = 0xFF;
        public const byte PROJ_CORE_G = 0x66;
        public const byte PROJ_CORE_B = 0x00;
        public const double PROJ_MAGE_GLOW_RADIUS = 10;

        // Player death animation
        public const double PLAYER_DEATH_FADE_DURATION = 0.5;
        public const int PLAYER_DEATH_PARTICLE_COUNT = 20;
        public const double PLAYER_DEATH_PARTICLE_SPEED = 200;

        // === Background / Map Texture (v4) ===
        public const int BACKGROUND_TILE_SIZE = 1024;
        public const string SPRITE_MAP_BACKGROUND = "Assets/Backgrounds/map.png";
        public const byte VIGNETTE_EDGE_ALPHA = 0xAA;
        public const double MAP_BORDER_THICKNESS = 4;
        public const double MAP_BORDER_GLOW_RADIUS = 20;
        public const byte MAP_BORDER_RED = 0xCC;
        public const byte MAP_BORDER_GREEN = 0x22;
        public const byte MAP_BORDER_BLUE = 0x00;

        // === Sprite Paths (v3) ===
        public const string SPRITE_SKELETON = "Assets/Enemies/skeleton.png";
        public const string SPRITE_SLIME = "Assets/Enemies/slime.png";
        public const string SPRITE_DEMON = "Assets/Enemies/demon.png";
        public const string SPRITE_MAGE = "Assets/Enemies/mage.png";
        public const string SPRITE_BOSS = "Assets/Enemies/boss.png";

        // Minimap player dot brush identifier (purple mage)
        public const byte MINIMAP_PLAYER_R = 0x9B;
        public const byte MINIMAP_PLAYER_G = 0x00;
        public const byte MINIMAP_PLAYER_B = 0xFF;

        // === Level Up Screen (v9: dark gothic hellfire redesign) ===
        public const double LEVELUP_CARD_WIDTH = 220;
        public const double LEVELUP_CARD_HEIGHT = 320;
        public const double LEVELUP_CARD_SPACING = 30;
        public const double LEVELUP_ICON_SIZE = 96;
        public const double LEVELUP_CARD_STAGGER_MS = 100;
        public const double LEVELUP_ANIM_DURATION_MS = 300;
        public const double LEVELUP_CARD_HOVER_LIFT = 5;
        public const double LEVELUP_RARITY_BANNER_HEIGHT = 28;
        public const double LEVELUP_SELECT_BTN_WIDTH = 140;
        public const double LEVELUP_SELECT_BTN_HEIGHT = 36;

        // Cinzel font family reference for WPF embedded resource fonts
        public const string FONT_CINZEL = "/Assets/Fonts/#Cinzel";
        public const string FONT_CINZEL_DECORATIVE = "/Assets/Fonts/#Cinzel Decorative";

        // Sprite paths for level-up assets
        public const string SPRITE_LEVEL_UP_BG = "Assets/Backgrounds/level_up_bg.png";
        public const string SPRITE_HEART_ICON = "Assets/Icons/heart.png";
        public const string SPRITE_SKILL_ICON_PREFIX = "Assets/Icons/Skills/";

        // XP Orb sprite paths (v11: düşmana göre farklı görsel)
        public const string SPRITE_XP_ORB_NORMAL = "Assets/Icons/XpOrbs/normal.png";
        public const string SPRITE_XP_ORB_FAST = "Assets/Icons/XpOrbs/fast.png";
        public const string SPRITE_XP_ORB_MAGE = "Assets/Icons/XpOrbs/mage.png";
        public const string SPRITE_XP_ORB_TANK = "Assets/Icons/XpOrbs/tank.png";
        public const string SPRITE_XP_ORB_BOSS = "Assets/Icons/XpOrbs/boss.png";
    }
}
