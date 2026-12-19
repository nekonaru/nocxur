using System.Collections.Generic;
using UnityEngine;

namespace Nocxur.Presentation
{
    // Tiny synthesized sound effects with a concurrency cap, mirroring the web
    // build. Tones are generated AudioClips, pooled across a few sources.
    public sealed class SoundBank
    {
        public float Volume = 1f;
        private readonly List<AudioSource> sources = new List<AudioSource>();
        private readonly GameObject host;
        private int cursor;
        private readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

        public bool Enabled = true;

        public SoundBank(GameObject hostObject)
        {
            host = hostObject;
            for (int i = 0; i < 8; i++)
            {
                var src = host.AddComponent<AudioSource>();
                src.playOnAwake = false;
                sources.Add(src);
            }
        }

        private AudioClip Tone(float freq, float seconds, float slideTo = 0f, int wave = 0)
        {
            string key = freq + ":" + seconds + ":" + slideTo + ":" + wave;
            if (cache.TryGetValue(key, out var clip)) return clip;
            int rate = 22050;
            int samples = Mathf.Max(1, (int)(rate * seconds));
            clip = AudioClip.Create("tone_" + freq, samples, 1, rate, false);
            var data = new float[samples];
            var waveRng = new System.Random((int)(freq * 10f) + wave * 7919);
            float phase = 0f;
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)samples;
                float f = slideTo > 0f ? Mathf.Lerp(freq, slideTo, t) : freq;
                phase += 2f * Mathf.PI * f / rate;
                float env = 1f - t;
                if (wave == 1) data[i] = (Mathf.Sin(phase) >= 0f ? 1f : -1f) * env * 0.38f;
                else if (wave == 2) data[i] = (float)(waveRng.NextDouble() * 2.0 - 1.0) * env * 0.5f;
                else data[i] = Mathf.Sin(phase) * env * 0.6f;
            }
            clip.SetData(data, 0);
            cache[key] = clip;
            return clip;
        }

        public void Play(float freq, float seconds = 0.08f, float volume = 0.25f, float slideTo = 0f, int wave = 0)
        {
            if (!Enabled || sources.Count == 0) return;
            var src = sources[cursor % sources.Count];
            cursor++;
            src.clip = Tone(freq, seconds, slideTo, wave);
            src.volume = volume * Volume;
            src.Play();
        }

        public void Shoot() => Play(720f, 0.05f, 0.06f, 0f, 1);
        public void ShootPitch(float freq) => Play(freq, 0.05f, 0.06f, 0f, 1);
        public void Hit() => Play(220f, 0.05f, 0.10f, 0f, 2);
        public void Pickup() => Play(880f, 0.07f, 0.15f);
        public void LevelUp() { Play(523f, 0.12f, 0.2f); Play(659f, 0.12f, 0.2f); Play(784f, 0.16f, 0.2f); }
        public void DashSound() => Play(340f, 0.1f, 0.12f, 680f);
        public void UltimateSound() { Play(196f, 0.18f, 0.25f); Play(392f, 0.18f, 0.25f); Play(784f, 0.22f, 0.25f); }
        public void Hurt() => Play(140f, 0.12f, 0.18f, 90f, 1);
        public void Heartbeat() => Play(72f, 0.13f, 0.3f);
        public void BossAlarm() { Play(98f, 0.22f, 0.25f); Play(147f, 0.22f, 0.25f); }
        public void Click() => Play(440f, 0.04f, 0.1f);
    }
}
