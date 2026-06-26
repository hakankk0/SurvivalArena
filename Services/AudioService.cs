using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Media;

namespace SurvivalArena.Services
{
    /// <summary>
    /// Ses sistemi. MediaPlayer havuzu ile volume destekli SFX çalma.
    /// Her ses türü için önceden yüklenmiş MediaPlayer pool kullanır.
    /// </summary>
    public class AudioService
    {
        // SFX havuzu: MediaPlayer ile volume kontrolü destekli
        private readonly Dictionary<string, MediaPlayer[]> _sfxPool = new();
        private readonly Dictionary<string, int> _sfxIndex = new();

        // Ses çalma hız sınırı: aynı sesin çok sık çalmasını engelle
        private readonly Dictionary<string, DateTime> _lastPlayTime = new();

        // SFX dosya yolları (pool'daki player'lar bu URI'leri kullanır)
        private readonly Dictionary<string, Uri> _sfxUris = new();

        // Müzik
        private MediaPlayer? _musicPlayer;
        private double _masterVolume = 0.8;
        private double _musicVolume = 0.7;
        private double _sfxVolume = 0.8;
        private bool _isMuted;

        // Ses dosyaları sabit isimleri
        private const string SFX_SHOOT = "shoot.wav";
        private const string SFX_HIT = "hit.wav";
        private const string SFX_EXPLOSION = "explosion.wav";
        private const string SFX_LEVELUP = "levelup.wav";
        private const string SFX_CLICK = "click.wav";
        private const string SFX_DASH = "dash.wav";
        private const string SFX_PICKUP = "pickup.wav";

        // Minimum çalma aralıkları (ms)
        private const int SHOOT_COOLDOWN_MS = 150;
        private const int HIT_COOLDOWN_MS = 100;
        private const int EXPLOSION_COOLDOWN_MS = 150;
        private const int PICKUP_COOLDOWN_MS = 80;
        private const int DEFAULT_COOLDOWN_MS = 150;

        public double MasterVolume
        {
            get => _masterVolume;
            set { _masterVolume = Math.Clamp(value, 0, 1); UpdateMusicVolume(); }
        }

        public double MusicVolume
        {
            get => _musicVolume;
            set { _musicVolume = Math.Clamp(value, 0, 1); UpdateMusicVolume(); }
        }

        public double SfxVolume
        {
            get => _sfxVolume;
            set => _sfxVolume = Math.Clamp(value, 0, 1);
        }

        public bool IsMuted
        {
            get => _isMuted;
            set { _isMuted = value; UpdateMusicVolume(); }
        }

        public AudioService()
        {
            PreloadSounds();
        }

        /// <summary>Tüm ses dosyalarını önceden yükler.</summary>
        private void PreloadSounds()
        {
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Sounds");
            if (!Directory.Exists(dir)) return;

            LoadSfxPool(dir, SFX_SHOOT, 2);
            LoadSfxPool(dir, SFX_HIT, 2);
            LoadSfxPool(dir, SFX_EXPLOSION, 2);
            LoadSfxPool(dir, SFX_LEVELUP, 1);
            LoadSfxPool(dir, SFX_CLICK, 1);
            LoadSfxPool(dir, SFX_DASH, 1);
            LoadSfxPool(dir, SFX_PICKUP, 2);
        }

        private void LoadSfxPool(string dir, string filename, int poolSize)
        {
            string path = Path.Combine(dir, filename);
            if (!File.Exists(path)) return;

            try
            {
                var uri = new Uri(path);
                _sfxUris[filename] = uri;

                var players = new MediaPlayer[poolSize];
                for (int i = 0; i < poolSize; i++)
                {
                    players[i] = new MediaPlayer();
                    players[i].Open(uri);
                    players[i].Volume = _masterVolume * _sfxVolume;
                }
                _sfxPool[filename] = players;
                _sfxIndex[filename] = 0;
                _lastPlayTime[filename] = DateTime.MinValue;
            }
            catch { /* Yüklenemezse sessiz devam */ }
        }

        // === PUBLIC SES ÇALMA ===
        public void PlayShoot() => PlaySfx(SFX_SHOOT, SHOOT_COOLDOWN_MS);
        public void PlayHit() => PlaySfx(SFX_HIT, HIT_COOLDOWN_MS);
        public void PlayExplosion() => PlaySfx(SFX_EXPLOSION, EXPLOSION_COOLDOWN_MS);
        public void PlayLevelUp() => PlaySfx(SFX_LEVELUP, DEFAULT_COOLDOWN_MS);
        public void PlayClick() => PlaySfx(SFX_CLICK, DEFAULT_COOLDOWN_MS);
        public void PlayDash() => PlaySfx(SFX_DASH, DEFAULT_COOLDOWN_MS);
        public void PlayPickup() => PlaySfx(SFX_PICKUP, PICKUP_COOLDOWN_MS);

        private void PlaySfx(string filename, int cooldownMs)
        {
            if (_isMuted) return;
            double effectiveVolume = _masterVolume * _sfxVolume;
            if (effectiveVolume < 0.01) return;

            if (!_sfxPool.TryGetValue(filename, out var players)) return;

            // Hız sınırı
            var now = DateTime.UtcNow;
            if (_lastPlayTime.TryGetValue(filename, out var lastTime))
            {
                if ((now - lastTime).TotalMilliseconds < cooldownMs) return;
            }
            _lastPlayTime[filename] = now;

            // Round-robin
            int idx = _sfxIndex[filename];
            _sfxIndex[filename] = (idx + 1) % players.Length;

            try
            {
                var player = players[idx];
                player.Volume = effectiveVolume;
                player.Position = TimeSpan.Zero;
                player.Play();
            }
            catch { /* Sessiz devam */ }
        }

        // === MÜZİK ===
        public void PlayBackgroundMusic()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Sounds", "bgm.wav");
                if (!File.Exists(path)) return;

                _musicPlayer?.Stop();
                _musicPlayer = new MediaPlayer();
                _musicPlayer.Open(new Uri(path));
                _musicPlayer.MediaEnded += (s, e) =>
                {
                    _musicPlayer.Position = TimeSpan.Zero;
                    _musicPlayer.Play();
                };
                UpdateMusicVolume();
                _musicPlayer.Play();
            }
            catch { }
        }

        public void StopMusic()
        {
            try { _musicPlayer?.Stop(); } catch { }
        }

        private void UpdateMusicVolume()
        {
            try
            {
                if (_musicPlayer != null)
                    _musicPlayer.Volume = _isMuted ? 0 : _masterVolume * _musicVolume;
            }
            catch { }
        }
    }
}
