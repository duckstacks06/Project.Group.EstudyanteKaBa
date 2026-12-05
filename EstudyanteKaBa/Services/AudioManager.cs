using EstudyanteKaBa.Properties;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Services
{
    // The ONLY place that plays sound. Forms call PlaySfx / PlayMusic and nothing else.
    // Sound effects: System.Media.SoundPlayer (WAV only, one effect at a time).
    // Music: NAudio (MP3, loops, plays alongside effects).
    public static class AudioManager
    {   
        public static bool Muted { get; private set; }

        // ---------------- Sound effects ----------------
        private static readonly Dictionary<string, SoundPlayer> _sfx = new();

        public static void PlaySfx(string name)
        {
            if (Muted) return;

            try
            {
                if (!_sfx.TryGetValue(name, out SoundPlayer? player))
                {
                    Stream? stream = OpenResourceStream(name);
                    if (stream == null) return;

                    player = new SoundPlayer(stream);
                    player.Load();   // throws if the file is not a PCM WAV
                    _sfx[name] = player;
                }

                player.Play();   // async: does not freeze the UI
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AudioManager] Could not play sfx '{name}': {ex.Message}");
            }
        }

        // ---------------- Music ----------------
        private const float MusicVolume = 0.5f;
        private static WaveOutEvent? _musicOutput;
        private static LoopStream? _musicStream;
        private static string? _currentMusic;

        public static void PlayMusic(string name)
        {
            if (_currentMusic == name && _musicOutput != null) return;   // already playing it

            StopMusic();

            Stream? stream = OpenResourceStream(name);
            if (stream == null) return;

            try
            {
                var reader = new Mp3FileReader(stream);
                _musicStream = new LoopStream(reader);
                _musicOutput = new WaveOutEvent { Volume = Muted ? 0f : MusicVolume };
                _musicOutput.Init(_musicStream);
                _musicOutput.Play();
                _currentMusic = name;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AudioManager] Could not play music '{name}': {ex.Message}");
                StopMusic();
            }
        }

        public static void StopMusic()
        {
            _musicOutput?.Stop();
            _musicOutput?.Dispose();
            _musicStream?.Dispose();

            _musicOutput = null;
            _musicStream = null;
            _currentMusic = null;
        }

        public static void SetMuted(bool muted)
        {
            Muted = muted;
            if (_musicOutput != null)
                _musicOutput.Volume = muted ? 0f : MusicVolume;
        }

        // ---------------- Helper ----------------
        // Audio added under the "Audio" tab and under the "Files" tab come out as
        // different types, so this accepts both.
        private static Stream? OpenResourceStream(string name)
        {
            try
            {
                object? obj = Resources.ResourceManager.GetObject(name);

                if (obj is byte[] bytes) return new MemoryStream(bytes);
                if (obj is Stream stream) return stream;

                return Resources.ResourceManager.GetStream(name);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AudioManager] Missing audio resource '{name}': {ex.Message}");
                return null;
            }
        }
    }
}
