// Tiny WebAudio synth for UI and combat blips. Style: short square and triangle tones.
// A hard concurrent cap mirrors the design rule for simultaneous sounds.

export class SoundBank {
  constructor() {
    this.ctx = null;
    this.enabled = true;
    this.active = 0;
    this.maxConcurrent = 8;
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
    g.gain.setValueAtTime(gain, ctx.currentTime);
    g.gain.exponentialRampToValueAtTime(0.0001, ctx.currentTime + dur);
    osc.connect(g).connect(ctx.destination);
    osc.start();
    osc.stop(ctx.currentTime + dur);
    osc.onended = () => { this.active = Math.max(0, this.active - 1); };
  }

  shoot() { this.play(720, 0.05, 'square', 0.02); }
  hit() { this.play(220, 0.05, 'triangle', 0.03); }
  pickup() { this.play(880, 0.07, 'sine', 0.04); }
  levelup() { [523, 659, 784].forEach((f, i) => setTimeout(() => this.play(f, 0.12, 'triangle', 0.06), i * 70)); }
  dash() { this.play(340, 0.1, 'sawtooth', 0.03); }
  ultimate() { [196, 262, 392, 784].forEach((f, i) => setTimeout(() => this.play(f, 0.18, 'triangle', 0.07), i * 60)); }
  hurt() { this.play(140, 0.12, 'sawtooth', 0.06); }
  boss() { [98, 98, 147].forEach((f, i) => setTimeout(() => this.play(f, 0.22, 'sawtooth', 0.07), i * 140)); }
  click() { this.play(440, 0.04, 'sine', 0.03); }
}
