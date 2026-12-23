// Tiny WebAudio synth for UI and combat blips. Style: short square and triangle tones.
// A hard concurrent cap limits simultaneous sounds.

export class SoundBank {
  constructor() {
    this.ctx = null;
    this.enabled = true;
    this.active = 0;
    this.maxConcurrent = 8;
    this.musicVol = 0.7;
    this.sfxVol = 0.8;
  }

  setVolumes(musicVol, sfxVol) {
    if (typeof musicVol === 'number') this.musicVol = Math.max(0, Math.min(1, musicVol));
    if (typeof sfxVol === 'number') this.sfxVol = Math.max(0, Math.min(1, sfxVol));
    if (this.music) this.music.gain.gain.value = 0.05 * this.musicVol;
  }

  ensure() {
    if (!this.ctx) {
      const AC = window.AudioContext || window.webkitAudioContext;
      if (!AC) return null;
      this.ctx = new AC();
    }
    if (this.ctx.state === 'suspended') this.ctx.resume();
    return this.ctx;
  }

  play(freq, dur = 0.08, type = 'square', gain = 0.05) {
    if (!this.enabled) return;
    const ctx = this.ensure();
    if (!ctx || this.active >= this.maxConcurrent) return;
    this.active++;
    const osc = ctx.createOscillator();
    const g = ctx.createGain();
    osc.type = type;
    osc.frequency.value = freq;
    g.gain.setValueAtTime(gain * this.sfxVol, ctx.currentTime);
    g.gain.exponentialRampToValueAtTime(0.0001, ctx.currentTime + dur);
    osc.connect(g).connect(ctx.destination);
    osc.start();
    osc.stop(ctx.currentTime + dur);
    osc.onended = () => { this.active = Math.max(0, this.active - 1); };
  }

  shoot(element) {
    const freqs = { fire: 520, water: 700, earth: 290, wind: 920, lightning: 1260, light: 980, ice: 1080, steam: 640, lava: 460, solar: 880, emberStorm: 580, storm: 1180, crystal: 1020, tempest: 840 };
    this.play(freqs[element] || 720, 0.05, 'square', 0.02);
  }
  coin() { this.play(1320, 0.06, 'sine', 0.04); }
  hit() { this.play(220, 0.05, 'triangle', 0.03); }
  pickup() { this.play(880, 0.07, 'sine', 0.04); }
  levelup() { [523, 659, 784].forEach((f, i) => setTimeout(() => this.play(f, 0.12, 'triangle', 0.06), i * 70)); }
  dash() { this.play(340, 0.1, 'sawtooth', 0.03); }
  ultimate() { [196, 262, 392, 784].forEach((f, i) => setTimeout(() => this.play(f, 0.18, 'triangle', 0.07), i * 60)); }
  hurt() { this.play(140, 0.12, 'sawtooth', 0.06); }
  heartbeat() { this.play(72, 0.13, 'sine', 0.07); setTimeout(() => this.play(65, 0.11, 'sine', 0.05), 160); }
  boss() { [98, 98, 147].forEach((f, i) => setTimeout(() => this.play(f, 0.22, 'sawtooth', 0.07), i * 140)); }
  click() { this.play(440, 0.04, 'sine', 0.03); }
  reaction() { this.play(660, 0.05, 'triangle', 0.035); setTimeout(() => this.play(990, 0.06, 'triangle', 0.03), 50); }

  startMusic() {
    if (!this.enabled) return;
    const ctx = this.ensure();
    if (!ctx || this.music) return;
    const gain = ctx.createGain();
    gain.gain.value = 0.05 * this.musicVol;
    gain.connect(ctx.destination);
    const chords = [
      [220.0, 261.6, 329.6],
      [174.6, 220.0, 261.6],
      [196.0, 261.6, 329.6],
      [196.0, 246.9, 293.7],
    ];
    const oscs = chords[0].map((freq) => {
      const osc = ctx.createOscillator();
      osc.type = 'triangle';
      osc.frequency.value = freq;
      osc.connect(gain);
      osc.start();
      return osc;
    });
    let step = 0;
    const timer = setInterval(() => {
      step = (step + 1) % chords.length;
      oscs.forEach((osc, i) => osc.frequency.exponentialRampToValueAtTime(chords[step][i], ctx.currentTime + 1.2));
    }, 4000);
    this.music = { gain, oscs, timer, beatTimer: null, drone: null };
    this.mood = null;
    this.setMood('calm');
  }

  // Layers percussion and a boss drone over the chord bed. Cheap oscillators only.
  setMood(mood) {
    if (this.mood === mood) return;
    this.mood = mood;
    if (!this.music) return;
    const ctx = this.ctx;
    if (this.music.beatTimer) { clearInterval(this.music.beatTimer); this.music.beatTimer = null; }
    if (this.music.drone) {
      try { this.music.drone.osc.stop(); } catch { /* already stopped */ }
      this.music.drone = null;
    }
    if (mood === 'calm') {
      this.music.gain.gain.value = 0.05 * this.musicVol;
    } else if (mood === 'drive') {
      this.music.gain.gain.value = 0.06 * this.musicVol;
      this.music.beatTimer = setInterval(() => this.play(110, 0.05, 'sine', 0.02), 1000);
    } else if (mood === 'boss') {
      this.music.gain.gain.value = 0.06 * this.musicVol;
      const osc = ctx.createOscillator();
      osc.type = 'sawtooth';
      osc.frequency.value = 98;
      const g = ctx.createGain();
      g.gain.value = 0.018;
      osc.connect(g).connect(ctx.destination);
      osc.start();
      this.music.drone = { osc };
      this.music.beatTimer = setInterval(() => this.play(110, 0.05, 'sine', 0.02), 700);
    }
  }

  stopMusic() {
    if (!this.music) return;
    clearInterval(this.music.timer);
    if (this.music.beatTimer) clearInterval(this.music.beatTimer);
    if (this.music.drone) { try { this.music.drone.osc.stop(); } catch { /* already stopped */ } }
    for (const osc of this.music.oscs) { try { osc.stop(); } catch { /* already stopped */ } }
    this.music = null;
    this.mood = null;
  }
}
