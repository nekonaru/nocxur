// Canvas renderer. All sprites are generated in code from tiny pixel maps,
// so the repository needs no binary art assets and draws at any size.

import { WEAPONS } from '../data.js';

const ELEMENT_COLORS = {
  fire: '#ff7a3c', water: '#4db2ff', earth: '#c98f4e', wind: '#8fe388',
  lightning: '#ffe45e', light: '#fff3b0', steam: '#cfd8dc', lava: '#ff5a2a',
  solar: '#ffb84d', emberStorm: '#ff9a5e', ice: '#a5ecff', storm: '#7ad7ff',
  crystal: '#e8b4ff', tempest: '#b6ff9e',
};

// Okabe-Ito inspired palette, distinguishable with deuteranopia and protanopia.
const ELEMENT_COLORS_SAFE = {
  fire: '#D55E00', water: '#0072B2', earth: '#8C510A', wind: '#009E73',
  lightning: '#E69F00', light: '#F0E442', steam: '#BBBBBB', lava: '#A63603',
  solar: '#F5A623', emberStorm: '#CC4C02', ice: '#56B4E9', storm: '#00A3D9',
  crystal: '#CC79A7', tempest: '#4DAF4A',
};

let colorblindSafe = false;

export function setColorblindSafe(on) {
  colorblindSafe = !!on;
}

export function elementColor(element) {
  const map = colorblindSafe ? ELEMENT_COLORS_SAFE : ELEMENT_COLORS;
  return map[element] || '#ffffff';
}

function makeSprite(rows, palette, scale = 3) {
  const h = rows.length;
  const w = rows[0].length;
  const canvas = document.createElement('canvas');
  canvas.width = w * scale;
  canvas.height = h * scale;
  const ctx = canvas.getContext('2d');
  for (let y = 0; y < h; y++) {
    for (let x = 0; x < w; x++) {
      const ch = rows[y][x];
      if (ch === '.' || ch === ' ') continue;
      ctx.fillStyle = palette[ch] || '#f0f';
      ctx.fillRect(x * scale, y * scale, scale, scale);
    }
  }
  return canvas;
}

const PLAYER_MAP = [
  '....KKKK....',
  '...KCCCCK...',
  '..KCCCCCCK..',
  '..CFFFFFCC..',
  '..CFeFFeFC..',
  '...CCCCCC...',
  '..KBBBBBBK..',
  '.KBBBBBBBBK.',
  '.KBBKBBKBBK.',
  '...B.BB.B...',
  '...B.BB.B...',
  '..DD.DD.DD..',
];

const SHADOW_MAP = [
  '...KKKKKK...',
  '..KDDDDDDK..',
  '.KDDDDDDDDK.',
  '.KDeDDDD eDK.',
  '.KDDDDDDDDK.',
  '.KDDDwwDDDK.',
  '..KDDDDDDK..',
  '..KD.DD.DK..',
  '...D.DD.D...',
  '...D....D...',
];

const BAT_MAP = [
  'K..........K',
  'KK..KKKK..KK',
  '.KKKBBBBKKK.',
  '..KBBeBBeBK..',
  '...KBBBBBK...',
  '....K.B.K....',
  '...K.K.K.K...',
];

const GOLEM_MAP = [
  '..KKKKKKKK..',
  '.KDDDDDDDDK.',
  '.KDeDDDD eDK.',
  'KDDDDDDDDDDK',
  'KDDKDDDDKDDK',
  'KDDDwwwwDDDK',
  '.KDDDDDDDDK.',
  '..KDDKKDDK..',
  '..KD.KK.DK..',
  '..D..KK..D..',
];

const ARCHER_MAP = [
  '....KKK.....',
  '...KHHHK....',
  '..KHFeHFHK..',
  '..KHeFFeHK..',
  '...KHHHHK...',
  '..KBBBBBBK.Y',
  '.KBBBBBBBK.Y',
  '.KBKBBBKBBK.',
  '...B.BB.B.Y.',
  '...B.BB.B...',
];

const CHARGER_MAP = [
  '.K........K.',
  '..K.KKKK.K..',
  '..KDDDDDDK..',
  '.KDeDDDD eDK.',
  '.KDDDDDDDDK.',
  '..KDDwwDDK..',
  '.KDDDDDDDDK.',
  'KDDDKDDKDDDK',
  '...D.DD.D...',
  '..D..DD..D..',
];

const BOSS_MAP = [
  'K....KKKKKK....K',
  '.K..KDDDDDDK..K.',
  '..KKDDDDDDDDKK..',
  '.KDDDeDDDD eDDDK.',
  '.KDDDDDDDDDDDDDK.',
  'KDDDDDwwwwwDDDDDK',
  'KDDKDDDDDDDDKD DK',
  '.KDDDDDDDDDDDDDK.',
  '.KDDDKDDDDKDDDK..',
  '..KDD.DDDD.DDK...',
  '..KD..D..D..DK...',
  '.KD..D.DD.D..K...',
];

const LANTERN_MAP = [
  '....KKKK....',
  '...K....K...',
  '..KKKKKKKK..',
  '..KGGGGGGK..',
  '..KGFFFGCK..',
  '..KGFFFGCK..',
  '..KFFFFFK...',
  '..KGGGGGK...',
  '...KKKKKK...',
  '....K..K....',
];

function hash2(x, y) {
  let h = (x * 374761393 + y * 668265263) >>> 0;
  h = (h ^ (h >> 13)) >>> 0;
  return h;
}

const STICK_FIG = {
  shadow: ['#b8a6ff', 1, ''], bat: ['#9a7bff', 1, 'wings'], wisp: ['#7ad7ff', 1, 'wings'],
  golem: ['#c9a06a', 2, 'horns'], splitter: ['#8fe08f', 2, 'horns'], brute: ['#d8b06a', 2, 'horns'],
  archer: ['#8fd8a6', 1, 'bow'], charger: ['#ff9a7a', 1, 'horns'], bomber: ['#ffb35e', 1, 'belly'],
  spitter: ['#a6e08f', 1, 'longneck'], necromancer: ['#b78cff', 1, 'orb'], eliteCharger: ['#ff9a7a', 1, 'horns'], eliteSummoner: ['#8fd8a6', 1, 'orb'],
  eliteTank: ['#c9a06a', 3, 'horns'], eliteBatQueen: ['#e08fff', 1, 'wings'], boss: ['#ffd84d', 3, 'horns'],
};
const AREA_NAMES = { hutanSenja: 'Hutan Senja', reruntuhanKristal: 'Reruntuhan Kristal', danauCermin: 'Danau Cermin', kawahBara: 'Kawah Bara' };
const CHAR_GHOST_COLORS = { lira: ['#7ae6e6', '#ffd84d', 'staff'], brann: ['#ffd84d', '#8fb8ff', 'shield'], sefa: ['#c99aff', '#e6d9ff', 'daggers'] };

export class Renderer {
  constructor() {
    this.sprites = {};
    this.buildSprites();
    this.cc0 = {};
    this.cc0Tinted = {};
    this.sheets = {};
    this.loadSheets();
    this.particles = [];
    this.prevEnemies = new Map();
    this.enemyScratch = new Set();
    this.gemScratch = new Set();
    this.castScratch = new Set();
    this.vignetteGrad = null;
    this.seenAt = new Map();
    this.lastSpark = new Map();
    this.castSeen = new Set();
    this.fxSeen = new Set();
    this.ambientAt = 0;
    this.orbTrailAt = 0;
    this.stepAt = 0;
    this.ghostAt = 0;
    this.prevGemPos = new Map();
    this.prevStateStr = 'running';
    this.lastLevel = 1;
    this.hurtFlash = 0;
    this.prevHpRender = 100;
    this.lastDrawT = 0;
    this.groundCache = null;
    this.loadCc0();
  }

  loadCc0() {
    const names = ['player_lira', 'player_brann', 'player_sefa', 'enemy_shadow', 'enemy_bat', 'enemy_golem', 'enemy_archer', 'enemy_charger', 'enemy_boss', 'merchant', 'chest', 'potion', 'floor_hutan', 'floor_hutan2', 'floor_ruin', 'floor_ruin2'];
    for (const name of names) {
      const img = new Image();
      img.onload = () => {
        const tinted = document.createElement('canvas');
        tinted.width = img.width;
        tinted.height = img.height;
        const cctx = tinted.getContext('2d');
        cctx.drawImage(img, 0, 0);
        const isFloor = name.startsWith('floor');
        cctx.globalCompositeOperation = 'source-atop';
        cctx.fillStyle = isFloor ? 'rgba(16,10,40,0.28)' : 'rgba(20,12,44,0.20)';
        cctx.fillRect(0, 0, tinted.width, tinted.height);
        this.cc0Tinted[name] = tinted;
      };
      img.src = `assets/cc0/${name}.png`;
      this.cc0[name] = img;
    }
  }

  loadSheets() {
    for (const name of ['zombie', 'blue_zombie', 'skeleton_hat', 'goldbeard']) {
      const img = new Image();
      img.onload = () => {
        const tinted = document.createElement('canvas');
        tinted.width = img.width;
        tinted.height = img.height;
        const cctx = tinted.getContext('2d');
        cctx.drawImage(img, 0, 0);
        cctx.globalCompositeOperation = 'source-atop';
        cctx.fillStyle = name === 'goldbeard' ? 'rgba(20,12,44,0.08)' : 'rgba(20,12,44,0.18)';
        cctx.fillRect(0, 0, tinted.width, tinted.height);
        this.sheets[name] = tinted;
      };
      img.src = `assets/cc0/sheets/${name}.png`;
    }
  }

  sheetFor(type) {
    const conf = {
      shadow: ['zombie', 16, 32, 64, 4],
      golem: ['blue_zombie', 16, 32, 64, 4],
      eliteTank: ['blue_zombie', 16, 32, 64, 4],
      charger: ['skeleton_hat', 16, 16, 32, 4],
      eliteCharger: ['skeleton_hat', 16, 16, 32, 4],
      boss: ['goldbeard', 32, 32, 64, 4],
    }[type];
    if (!conf) return null;
    const img = this.sheets[conf[0]];
    if (!img) return null;
    return { img, fw: conf[1], sideY: conf[2], frontY: conf[3], frames: conf[4] };
  }

  cc0Sprite(name) {
    return this.cc0Tinted[name] || null;
  }

  spawnBurst(x, y, color, count = 10, speed = 130) {
    for (let i = 0; i < count; i++) {
      const a = Math.random() * Math.PI * 2;
      const v = speed * (0.35 + Math.random() * 0.65);
      this.particles.push({
        kind: 'dot', x, y,
        vx: Math.cos(a) * v, vy: Math.sin(a) * v - 30,
        life: 0.45, maxLife: 0.45, color, size: 3 + Math.random() * 3,
      });
    }
    if (this.particles.length > 150) this.particles.splice(0, this.particles.length - 150);
  }

  spawnRing(x, y, color) {
    this.particles.push({ kind: 'ring', x, y, vx: 0, vy: 0, life: 0.5, maxLife: 0.5, color, size: 10 });
  }

  updateParticles(dt, sim) {
    // Spawn scale-in and death bursts are view-only juice keyed by enemy id.
    const current = this.enemyScratch;
    current.clear();
    for (const e of sim.enemies) {
      current.add(e.id);
      if (!this.seenAt.has(e.id)) {
        this.seenAt.set(e.id, sim.time);
        this.spawnBurst(e.x, e.y, '#b78cff', 4, 70);
      }
      if (e.hitFlash > 0.55) {
        const last = this.lastSpark.get(e.id) || -1;
        if (sim.time - last > 0.18) {
          this.lastSpark.set(e.id, sim.time);
          const st = e.statuses || {};
          const sparkColor = st.frozen > 0 ? '#a5ecff' : st.burn > 0 ? '#ff7a3c' : st.wet > 0 ? '#4db2ff' : st.shocked > 0 ? '#ffe45e' : '#ffd84d';
          this.spawnBurst(e.x, e.y, sparkColor, 3, 90);
        }
      }
    }
    for (const [id, prev] of this.prevEnemies) {
      if (!current.has(id)) {
        if (prev.type === 'boss') {
          this.spawnBurst(prev.x, prev.y, '#ffd84d', 26, 210);
          this.spawnRing(prev.x, prev.y, '#ffd84d');
          this.shake = Math.max(this.shake || 0, 0.6);
        } else if (prev.elite) {
          this.spawnBurst(prev.x, prev.y, '#c99aff', 18, 180);
          this.spawnRing(prev.x, prev.y, '#c99aff');
          this.shake = Math.max(this.shake || 0, 0.45);
        } else {
          this.spawnBurst(prev.x, prev.y, '#b78cff', 12, 150);
        }
        this.seenAt.delete(id);
        this.lastSpark.delete(id);
        this.prevEnemies.delete(id);
      }
    }
    for (const e of sim.enemies) {
      const prev = this.prevEnemies.get(e.id);
      if (prev) { prev.x = e.x; prev.y = e.y; prev.type = e.type; prev.elite = !!e.elite; }
      else this.prevEnemies.set(e.id, { x: e.x, y: e.y, type: e.type, elite: !!e.elite });
    }
    if (sim.level !== this.lastLevel) {
      this.lastLevel = sim.level;
      this.spawnRing(sim.player.x, sim.player.y, '#5ee6e6');
      for (let i = 0; i < 10; i++) {
        this.particles.push({
          kind: 'dot', x: sim.player.x + (Math.random() - 0.5) * 36, y: sim.player.y + 14,
          vx: (Math.random() - 0.5) * 30, vy: -90 - Math.random() * 80,
          life: 0.7, maxLife: 0.7, color: '#5ee6e6', size: 3, grav: 30,
        });
      }
    }
    if (sim.state !== this.prevStateStr) {
      if (sim.state === 'chest') {
        this.spawnBurst(sim.player.x, sim.player.y, '#ffd84d', 16, 180);
        this.spawnRing(sim.player.x, sim.player.y, '#ffd84d');
      }
      this.prevStateStr = sim.state;
    }
    if (sim.player.dashTimer > 0) {
      this.particles.push({
        kind: 'dot', x: sim.player.x + (Math.random() - 0.5) * 16, y: sim.player.y + (Math.random() - 0.5) * 16,
        vx: -sim.player.vx * 0.2, vy: -sim.player.vy * 0.2,
        life: 0.3, maxLife: 0.3, color: '#5ee6e6', size: 4,
      });
      if (sim.time - this.ghostAt > 0.05 && this.particles.length < 150) {
        this.ghostAt = sim.time;
        const pcc = CHAR_GHOST_COLORS[sim.character.id] || CHAR_GHOST_COLORS.lira;
        this.particles.push({
          kind: 'ghost', x: sim.player.x, y: sim.player.y + 18, h: 74,
          color: pcc[0], accent: pcc[1], phase: sim.time * 11, bulk: sim.character.id === 'brann' ? 2 : 1, prop: pcc[2],
          vx: 0, vy: 0, life: 0.25, maxLife: 0.25, grav: 0,
        });
      }
    }
    if (sim.time - this.ambientAt > 0.5) {
      this.ambientAt = sim.time;
      if (this.particles.length < 140) {
        const a = Math.random() * Math.PI * 2;
        const r = 120 + Math.random() * 260;
        this.particles.push({
          kind: 'dot', x: sim.player.x + Math.cos(a) * r, y: sim.player.y + Math.sin(a) * r * 0.6,
          vx: (Math.random() - 0.5) * 14, vy: (Math.random() - 0.5) * 10,
          life: 1.6, maxLife: 1.6, color: '#ffe9b0', size: 2, grav: 0,
        });
      }
    }
    const movingNow = Math.hypot(sim.player.vx, sim.player.vy) > 5;
    if (movingNow && sim.time - this.stepAt > 0.12 && this.particles.length < 150) {
      this.stepAt = sim.time;
      this.particles.push({
        kind: 'dot', x: sim.player.x + (Math.random() - 0.5) * 10, y: sim.player.y + 16,
        vx: (Math.random() - 0.5) * 20, vy: -18 - Math.random() * 14,
        life: 0.35, maxLife: 0.35, color: '#cbb590', size: 2.5, grav: 60,
      });
    }
    for (const g of sim.gems) {
      const prev = this.prevGemPos.get(g);
      if (prev) {
        const dx = g.x - prev.x;
        const dy = g.y - prev.y;
        if (dx * dx + dy * dy > 9 && this.particles.length < 150) {
          this.particles.push({ kind: 'dot', x: g.x, y: g.y, vx: -dx * 1.5, vy: -dy * 1.5, life: 0.25, maxLife: 0.25, color: '#bffcff', size: 2.5, grav: 0 });
        }
        prev.x = g.x;
        prev.y = g.y;
      } else {
        this.prevGemPos.set(g, { x: g.x, y: g.y });
      }
    }
    if (this.prevGemPos.size > sim.gems.length + 64) {
      const alive = this.gemScratch;
      alive.clear();
      for (const g of sim.gems) alive.add(g);
      for (const key of this.prevGemPos.keys()) if (!alive.has(key)) this.prevGemPos.delete(key);
    }
    if (sim.time - this.orbTrailAt > 0.07) {
      this.orbTrailAt = sim.time;
      const orbCount = sim.weapons.length;
      for (let i = 0; i < orbCount && this.particles.length < 150; i++) {
        const w = sim.weapons[i];
        const wdef = WEAPONS[w.id];
        const oa = sim.time * 1.7 + (i * Math.PI * 2) / orbCount;
        this.particles.push({
          kind: 'dot', x: sim.player.x + Math.cos(oa) * 36, y: sim.player.y + Math.sin(oa) * 26 - 8,
          vx: 0, vy: 0, life: 0.3, maxLife: 0.3, color: elementColor(w.fusedElement || (wdef && wdef.element)), size: 2.5, grav: 0,
        });
      }
    }
    const prevCast = this.castSeen;
    const nowCastIds = this.castScratch;
    nowCastIds.clear();
    for (const pr of sim.projectiles) {
      nowCastIds.add(pr.id);
      if (!prevCast.has(pr.id)) this.spawnBurst(pr.x, pr.y, elementColor(pr.element), 2, 60);
      if (Math.random() < 0.4 && this.particles.length < 150) {
        this.particles.push({
          kind: 'dot', x: pr.x, y: pr.y,
          vx: -pr.vx * 0.08, vy: -pr.vy * 0.08,
          life: 0.25, maxLife: 0.25, color: elementColor(pr.element), size: 3,
        });
      }
    }
    this.castSeen = nowCastIds;
    this.castScratch = prevCast;
    for (const fx of sim.explosions || []) {
      if (!this.fxSeen.has(fx)) {
        this.fxSeen.add(fx);
        this.spawnBurst(fx.x, fx.y, elementColor(fx.element || 'fire'), fx.radius > 120 ? 12 : 7, 150);
      }
    }
    for (const fx of sim.chainFx || []) {
      if (!this.fxSeen.has(fx)) {
        this.fxSeen.add(fx);
        const pts = fx.points || [];
        const step = Math.max(1, Math.floor(pts.length / 6));
        for (let i = 0; i < pts.length; i += step) this.spawnBurst(pts[i].x, pts[i].y, elementColor(fx.element || 'lightning'), 1, 60);
      }
    }
    if (this.fxSeen.size > 256) this.fxSeen.clear();
    for (let i = this.particles.length - 1; i >= 0; i--) {
      const pt = this.particles[i];
      pt.life -= dt;
      if (pt.life <= 0) {
        this.particles.splice(i, 1);
        continue;
      }
      pt.x += pt.vx * dt;
      pt.y += pt.vy * dt;
      if (pt.kind === 'dot') pt.vy += (pt.grav === undefined ? 260 : pt.grav) * dt;
      if (pt.kind === 'ring') pt.size += 260 * dt;
    }
  }

  drawParticles(ctx) {
    for (const pt of this.particles) {
      const alpha = Math.max(0, pt.life / pt.maxLife);
      ctx.globalAlpha = alpha;
      if (pt.kind === 'ring') {
        ctx.strokeStyle = pt.color;
        ctx.lineWidth = 3;
        ctx.beginPath();
        ctx.arc(pt.x, pt.y, pt.size, 0, Math.PI * 2);
        ctx.stroke();
      } else if (pt.kind === 'ghost') {
        ctx.globalAlpha = alpha * 0.45;
        this.stickFigure(ctx, pt.x, pt.y, pt.h, pt.color, pt.accent, pt.phase, pt.bulk, pt.prop, false);
      } else {
        ctx.fillStyle = pt.color;
        ctx.fillRect(pt.x - pt.size / 2, pt.y - pt.size / 2, pt.size, pt.size);
      }
    }
    ctx.globalAlpha = 1;
  }

  buildSprites() {
    const person = (main, dark) => ({
      K: '#14101f', C: main, F: '#f2c9a0', e: '#14101f', B: dark, D: '#241a33',
    });
    this.sprites.lira = makeSprite(PLAYER_MAP, person('#5ee6e6', '#2b4a73'));
    this.sprites.brann = makeSprite(PLAYER_MAP, person('#f6c453', '#6e4a1f'));
    this.sprites.sefa = makeSprite(PLAYER_MAP, person('#b78cff', '#4a2b73'));
    const enemyPalette = { K: '#0d0a18', D: '#3b2d57', e: '#ff5a6e', w: '#8f7bb8' };
    this.sprites.shadow = makeSprite(SHADOW_MAP, enemyPalette);
    this.sprites.bat = makeSprite(BAT_MAP, { ...enemyPalette, B: '#5a4390' });
    this.sprites.golem = makeSprite(GOLEM_MAP, { ...enemyPalette, D: '#6e5a44', w: '#a8895e' });
    this.sprites.archer = makeSprite(ARCHER_MAP, { ...enemyPalette, H: '#2e5a3d', B: '#3d2b1f', F: '#f2c9a0', Y: '#d8c690' });
    this.sprites.charger = makeSprite(CHARGER_MAP, enemyPalette);
    this.sprites.boss = makeSprite(BOSS_MAP, enemyPalette, 4);
    this.sprites.merchant = makeSprite(LANTERN_MAP, { K: '#14101f', G: '#5ee6e6', F: '#ffd678', C: '#5ee6e6' });
  }

  spriteFor(enemy) {
    const cc0Names = {
      shadow: 'enemy_shadow', bat: 'enemy_bat', eliteBatQueen: 'enemy_bat',
      golem: 'enemy_golem', eliteTank: 'enemy_golem',
      archer: 'enemy_archer', eliteSummoner: 'enemy_archer',
      charger: 'enemy_charger', eliteCharger: 'enemy_charger',
      brute: 'enemy_golem', spitter: 'enemy_archer', wisp: 'enemy_bat', splitter: 'enemy_golem',
      boss: 'enemy_boss',
    };
    const cc0 = this.cc0Sprite(cc0Names[enemy.type] || 'enemy_shadow');
    if (cc0) return cc0;
    if (enemy.type === 'boss') return this.sprites.boss;
    if (enemy.type === 'bat' || enemy.type === 'wisp' || enemy.type === 'eliteBatQueen') return this.sprites.bat;
    if (enemy.type === 'golem' || enemy.type === 'splitter' || enemy.type === 'eliteTank') return this.sprites.golem;
    if (enemy.type === 'archer' || enemy.type === 'eliteSummoner') return this.sprites.archer;
    if (enemy.type === 'charger' || enemy.type === 'eliteCharger') return this.sprites.charger;
    return this.sprites.shadow;
  }

  draw(ctx, sim, viewW, viewH, opts = {}) {
    const scale = viewH / 540;
    if (opts.shake) this.shake = Math.max(this.shake || 0, opts.shake);
    this.shake = Math.max(0, (this.shake || 0) - 0.045);
    const shakeX = this.shake > 0.01 ? (Math.random() - 0.5) * this.shake * 34 : 0;
    const shakeY = this.shake > 0.01 ? (Math.random() - 0.5) * this.shake * 34 : 0;
    const camX = Math.round(sim.player.x - viewW / (2 * scale)) + shakeX;
    const camY = Math.round(sim.player.y - viewH / (2 * scale)) + shakeY;
    ctx.save();
    ctx.scale(scale, scale);
    ctx.translate(-camX, -camY);
    const view = { w: viewW / scale, h: viewH / scale, x: camX, y: camY };

    const frameDt = Math.min(0.05, Math.max(0, sim.time - this.lastDrawT));
    this.lastDrawT = sim.time;
    this.updateParticles(frameDt, sim);
    this.drawGround(ctx, sim, view);
    this.drawParticles(ctx);
    // zones under entities
    for (const z of sim.zones) {
      ctx.globalAlpha = z.kind === 'dashTrail' ? 0.5 : 0.18;
      ctx.fillStyle = z.kind === 'dashTrail' ? '#ff7a3c' : z.kind === 'poison' ? '#7ee787' : elementColor(z.element || 'water');
      ctx.beginPath(); ctx.arc(z.x, z.y, z.radius, 0, Math.PI * 2); ctx.fill();
      ctx.globalAlpha = 1;
    }
    for (const hz of sim.hazards) {
      ctx.strokeStyle = hz.done ? '#ff5a2a' : '#ffd84d';
      ctx.lineWidth = 3;
      ctx.globalAlpha = hz.done ? 0.35 : 0.6 + Math.sin(sim.time * 20) * 0.3;
      ctx.fillStyle = hz.done ? '#ff5a2a' : 'rgba(255,216,77,0.12)';
      ctx.beginPath(); ctx.arc(hz.x, hz.y, hz.radius, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
      ctx.globalAlpha = 1;
    }
    for (const mine of sim.mines) {
      ctx.fillStyle = '#c98f4e';
      ctx.fillRect(mine.x - 8, mine.y - 8, 16, 16);
      ctx.fillStyle = '#ffe45e';
      ctx.fillRect(mine.x - 3, mine.y - 3, 6, 6);
    }
    // pickups
    for (const g of sim.gems) {
      ctx.fillStyle = g.value >= 25 ? '#ff5ad2' : g.value >= 5 ? '#7ad7ff' : '#4db2ff';
      const s = g.value >= 25 ? 14 : g.value >= 5 ? 11 : 8;
      ctx.fillRect(g.x - s / 2, g.y - s / 2, s, s);
    }
    for (const m of sim.manaBalls) {
      ctx.fillStyle = '#5ee6e6';
      ctx.beginPath(); ctx.arc(m.x, m.y, 10, 0, Math.PI * 2); ctx.fill();
      ctx.fillStyle = '#d9ffff';
      ctx.beginPath(); ctx.arc(m.x - 3, m.y - 3, 4, 0, Math.PI * 2); ctx.fill();
    }
    for (const d of sim.drops) this.drawDrop(ctx, sim, d);

    // projectiles
    for (const pr of sim.projectiles) {
      if (pr.kind === 'boomerang') {
        ctx.fillStyle = elementColor(pr.element);
        ctx.beginPath(); ctx.arc(pr.x, pr.y, 9, 0, Math.PI * 2); ctx.fill();
        continue;
      }
      if (pr.kind === 'mortar') {
        ctx.fillStyle = '#ffb35e';
        ctx.beginPath(); ctx.arc(pr.x, pr.y, 9, 0, Math.PI * 2); ctx.fill();
        ctx.fillStyle = '#ffe9c9';
        ctx.beginPath(); ctx.arc(pr.x - 2, pr.y - 2, 4, 0, Math.PI * 2); ctx.fill();
        continue;
      }
      ctx.save();
      ctx.translate(pr.x, pr.y);
      ctx.rotate(Math.atan2(pr.vy, pr.vx));
      ctx.fillStyle = elementColor(pr.element);
      ctx.strokeStyle = elementColor(pr.element);
      if (pr.element === 'fire' || pr.element === 'lava' || pr.element === 'emberStorm') {
        ctx.beginPath(); ctx.moveTo(10, 0); ctx.lineTo(-6, -6); ctx.lineTo(-3, 0); ctx.lineTo(-6, 6); ctx.closePath(); ctx.fill();
      } else if (pr.element === 'water' || pr.element === 'ice' || pr.element === 'steam') {
        ctx.beginPath(); ctx.moveTo(9, 0); ctx.lineTo(0, -6); ctx.lineTo(-7, -4); ctx.lineTo(-7, 4); ctx.lineTo(0, 6); ctx.closePath(); ctx.fill();
      } else if (pr.element === 'lightning' || pr.element === 'storm' || pr.element === 'tempest') {
        ctx.lineWidth = 3; ctx.beginPath(); ctx.moveTo(10, 0); ctx.lineTo(2, -2); ctx.lineTo(4, 1); ctx.lineTo(-8, 0); ctx.stroke();
      } else if (pr.element === 'earth' || pr.element === 'crystal') {
        ctx.fillRect(-6, -6, 12, 12);
      } else if (pr.element === 'wind') {
        ctx.lineWidth = 3; ctx.beginPath(); ctx.arc(0, 0, 7, 0.4, 4.4); ctx.stroke();
      } else {
        ctx.beginPath(); ctx.moveTo(11, 0); ctx.lineTo(-8, -5); ctx.lineTo(-5, 0); ctx.lineTo(-8, 5); ctx.closePath(); ctx.fill();
      }
      ctx.restore();
    }
    for (const fx of sim.chainFx || []) {
      if (!fx.points || fx.points.length < 2) continue;
      ctx.save();
      ctx.globalAlpha = Math.max(0, fx.life / 0.18);
      ctx.strokeStyle = elementColor(fx.element || 'lightning');
      ctx.lineWidth = 7;
      ctx.lineJoin = 'round';
      ctx.beginPath(); ctx.moveTo(fx.points[0].x, fx.points[0].y);
      for (let i = 1; i < fx.points.length; i++) ctx.lineTo(fx.points[i].x, fx.points[i].y);
      ctx.stroke();
      ctx.strokeStyle = '#ffffff'; ctx.lineWidth = 2; ctx.stroke();
      ctx.restore();
    }
    for (const fx of sim.explosions || []) {
      const t = 1 - Math.max(0, fx.life / (fx.maxLife || 0.3));
      const r = (fx.radius || 80) * (0.45 + 0.75 * t);
      ctx.save();
      ctx.globalAlpha = (1 - t) * 0.85;
      ctx.strokeStyle = elementColor(fx.element || 'fire');
      ctx.lineWidth = 5;
      ctx.beginPath(); ctx.arc(fx.x, fx.y, r, 0, Math.PI * 2); ctx.stroke();
      ctx.globalAlpha = (1 - t) * 0.26;
      ctx.fillStyle = elementColor(fx.element || 'fire');
      ctx.beginPath(); ctx.arc(fx.x, fx.y, r, 0, Math.PI * 2); ctx.fill();
      ctx.restore();
    }
    for (const b of sim.enemyBullets) {
      ctx.fillStyle = '#ff5a3c';
      ctx.beginPath(); ctx.arc(b.x, b.y, b.radius, 0, Math.PI * 2); ctx.fill();
      ctx.fillStyle = '#ffd0b0';
      ctx.beginPath(); ctx.arc(b.x - 2, b.y - 2, 3, 0, Math.PI * 2); ctx.fill();
    }

    // enemies sorted by y for slight depth
    const sorted = [...sim.enemies].sort((a, b) => a.y - b.y);
    for (const e of sorted) this.drawEnemy(ctx, sim, e);

    // orbit orbs
    for (const w of sim.weapons) {
      if (w.orbPoints) {
        for (const o of w.orbPoints) {
          ctx.fillStyle = '#c98f4e';
          ctx.beginPath(); ctx.arc(o.x, o.y, 13, 0, Math.PI * 2); ctx.fill();
          ctx.fillStyle = '#ffe9b0';
          ctx.beginPath(); ctx.arc(o.x - 4, o.y - 4, 5, 0, Math.PI * 2); ctx.fill();
        }
      }
    }

    this.drawPlayer(ctx, sim);

    if (sim.state === 'running' && !opts.minimalTexts && opts.showDamage !== false) {
      ctx.font = 'bold 15px monospace';
      ctx.textAlign = 'center';
      for (const t of sim.texts) {
        ctx.globalAlpha = Math.min(1, t.life * 2);
        ctx.fillStyle = t.color;
        ctx.fillText(t.value, t.x, t.y - (0.7 - t.life) * 30);
      }
      ctx.globalAlpha = 1;
    }
    ctx.restore();
    ctx.imageSmoothingEnabled = false;
    if (sim.fogTimer > 0) {
      ctx.fillStyle = 'rgba(175,188,200,0.12)';
      ctx.fillRect(0, 0, viewW, viewH);
      for (let i = 0; i < 4; i++) {
        const fx = viewW * (0.5 + 0.45 * Math.sin(sim.time * 0.11 + i * 1.7));
        const fy = viewH * (0.25 + 0.18 * i) + Math.cos(sim.time * 0.13 + i * 2.3) * 30;
        const fr = viewW * 0.24;
        const fg = ctx.createRadialGradient(fx, fy, 10, fx, fy, fr);
        fg.addColorStop(0, 'rgba(190,202,214,0.20)');
        fg.addColorStop(1, 'rgba(190,202,214,0)');
        ctx.fillStyle = fg;
        ctx.fillRect(fx - fr, fy - fr, fr * 2, fr * 2);
      }
    }
    if (sim.player.hp < this.prevHpRender - 0.5) this.hurtFlash = Math.min(1, this.hurtFlash + 0.55);
    else if (sim.player.hp > this.prevHpRender + 4) this.spawnBurst(sim.player.x, sim.player.y, '#7ee787', 10, 120);
    this.prevHpRender = sim.player.hp;
    if (sim.runCoins > (this.lastCoinsRender || 0)) this.spawnBurst(sim.player.x, sim.player.y, '#ffd84d', 4, 80);
    this.lastCoinsRender = sim.runCoins;
    this.hurtFlash = Math.max(0, this.hurtFlash - 0.016 * 1.6);
    const lowHpPulse = sim.player.hp < 30 ? 0.16 + 0.1 * Math.sin(sim.time * 6) : 0;
    const hurtAlpha = Math.min(0.75, this.hurtFlash * 0.55 + lowHpPulse);
    if (hurtAlpha > 0.01) {
      const vg = ctx.createRadialGradient(viewW / 2, viewH / 2, Math.min(viewW, viewH) * 0.32, viewW / 2, viewH / 2, Math.max(viewW, viewH) * 0.62);
      vg.addColorStop(0, 'rgba(180,20,20,0)');
      vg.addColorStop(1, `rgba(180,20,20,${hurtAlpha})`);
      ctx.fillStyle = vg;
      ctx.fillRect(0, 0, viewW, viewH);
    }
    const boss = sim.enemies.find((en) => en.type === 'boss');
    if (boss) {
      const barW = Math.min(520, viewW * 0.5);
      const barX = (viewW - barW) / 2;
      const barY = 34;
      ctx.fillStyle = 'rgba(0,0,0,0.6)';
      ctx.fillRect(barX - 2, barY - 2, barW + 4, 16);
      ctx.fillStyle = '#c62f4d';
      ctx.fillRect(barX, barY, barW * Math.max(0, boss.hp / boss.maxHp), 12);
      ctx.fillStyle = 'rgba(255,255,255,0.85)';
      ctx.fillRect(barX + barW * 0.6 - 1, barY, 2, 12);
      ctx.fillRect(barX + barW * 0.3 - 1, barY, 2, 12);
      ctx.fillStyle = '#f6c453';
      ctx.font = 'bold 13px monospace';
      ctx.textAlign = 'center';
      ctx.fillText(`BOSS · ${AREA_NAMES[sim.area.id] || sim.area.id}`, viewW / 2, barY - 8);
    }
    return view;
  }

  drawGround(ctx, sim, view) {
    const scale = ctx.getTransform().a || 1;
    const cw = ctx.canvas.width;
    const ch = ctx.canvas.height;
    const margin = 192;
    let cache = this.groundCache;
    const covered = cache && cache.areaId === sim.area.id && cache.scale === scale && cache.cw === cw && cache.ch === ch &&
      view.x >= cache.x0 && view.y >= cache.y0 && view.x + view.w <= cache.x1 && view.y + view.h <= cache.y1;
    if (!covered) {
      if (!cache || cache.cw !== cw || cache.ch !== ch) {
        cache = this.groundCache = { canvas: document.createElement('canvas') };
        cache.canvas.width = cw + margin * 2;
        cache.canvas.height = ch + margin * 2;
        cache.ctx = cache.canvas.getContext('2d');
      }
      cache.areaId = sim.area.id;
      cache.scale = scale;
      cache.cw = cw;
      cache.ch = ch;
      cache.x0 = view.x - margin / scale;
      cache.y0 = view.y - margin / scale;
      cache.x1 = cache.x0 + cw / scale + (margin * 2) / scale;
      cache.y1 = cache.y0 + ch / scale + (margin * 2) / scale;
      const cctx = cache.ctx;
      cctx.setTransform(1, 0, 0, 1, 0, 0);
      cctx.clearRect(0, 0, cache.canvas.width, cache.canvas.height);
      cctx.setTransform(scale, 0, 0, scale, -cache.x0 * scale, -cache.y0 * scale);
      this.paintGround(cctx, sim, { x: cache.x0, y: cache.y0, w: cache.x1 - cache.x0, h: cache.y1 - cache.y0 });
    }
    ctx.save();
    ctx.setTransform(1, 0, 0, 1, 0, 0);
    ctx.drawImage(cache.canvas, Math.round((cache.x0 - view.x) * scale), Math.round((cache.y0 - view.y) * scale));
    ctx.restore();
    // darkness vignette at world edge of view: night fog ring far from player
    if (!this.vignetteGrad) {
      const grad = ctx.createRadialGradient(0, 0, 260, 0, 0, 620);
      grad.addColorStop(0, 'rgba(5,4,16,0)');
      grad.addColorStop(1, 'rgba(5,4,16,0.55)');
      this.vignetteGrad = grad;
    }
    ctx.save();
    ctx.translate(sim.player.x, sim.player.y);
    ctx.fillStyle = this.vignetteGrad;
    ctx.fillRect(view.x - sim.player.x, view.y - sim.player.y, view.w, view.h);
    ctx.restore();
  }

  paintGround(ctx, sim, view) {
    const tile = 64;
    const x0 = Math.floor(view.x / tile) * tile;
    const y0 = Math.floor(view.y / tile) * tile;
    for (let x = x0; x < view.x + view.w + tile; x += tile) {
      for (let y = y0; y < view.y + view.h + tile; y += tile) {
        const h = hash2(x / tile, y / tile);
        ctx.fillStyle = h % 3 === 0 ? sim.area.groundB : sim.area.groundA;
        ctx.fillRect(x, y, tile, tile);
        if (h % 6 === 1) { ctx.fillStyle = 'rgba(0,0,0,0.08)'; ctx.fillRect(x, y, tile, tile); }
        else if (h % 13 === 0) { ctx.fillStyle = 'rgba(255,230,180,0.04)'; ctx.fillRect(x, y, tile, tile); }
        for (let dot = 0; dot < 2; dot++) {
          const dx = x + ((h >> (dot * 3)) % 52) + 6;
          const dy = y + ((h >> (dot * 5 + 1)) % 52) + 6;
          ctx.fillStyle = dot % 2 === 0 ? 'rgba(0,0,0,0.10)' : 'rgba(255,235,190,0.07)';
          ctx.fillRect(dx, dy, 3, 3);
        }
        if (h % 19 === 0) {
          ctx.fillStyle = 'rgba(94,230,230,0.15)';
          ctx.fillRect(x + 18, y + 22, 5, 5);
        }
        if (h % 11 === 0) {
          ctx.fillStyle = 'rgba(246,196,83,0.12)';
          ctx.fillRect(x + 40, y + 44, 4, 4);
        }
        if (h % 8 === 0 && sim.area.id !== 'kawahBara') {
          ctx.fillStyle = 'rgba(74,140,84,0.55)';
          const gx = x + 14 + (h % 29);
          const gy = y + 30 + (h % 23);
          for (let blade = -1; blade <= 1; blade++) {
            ctx.beginPath();
            ctx.moveTo(gx + blade * 5 - 2, gy);
            ctx.lineTo(gx + blade * 5, gy - 9);
            ctx.lineTo(gx + blade * 5 + 2, gy);
            ctx.fill();
          }
        }
        if (h % 10 === 2) {
          const rx = x + 12 + (h % 30);
          const ry = y + 36 + (h % 18);
          ctx.fillStyle = '#8a8fa3';
          ctx.fillRect(rx, ry, 16, 9);
          ctx.fillRect(rx + 3, ry - 4, 9, 4);
          ctx.fillStyle = 'rgba(255,255,255,0.35)';
          ctx.fillRect(rx + 3, ry - 4, 9, 2);
        }
        if (h % 14 === 3) {
          const fx3 = x + 16 + (h % 26);
          const fy3 = y + 34 + (h % 16);
          ctx.strokeStyle = '#3d7a44'; ctx.lineWidth = 2;
          ctx.beginPath(); ctx.moveTo(fx3, fy3); ctx.lineTo(fx3, fy3 - 10); ctx.stroke();
          ctx.fillStyle = '#ff9ad5';
          ctx.fillRect(fx3 - 5, fy3 - 14, 4, 4); ctx.fillRect(fx3 + 1, fy3 - 14, 4, 4);
          ctx.fillRect(fx3 - 5, fy3 - 8, 4, 4); ctx.fillRect(fx3 + 1, fy3 - 8, 4, 4);
          ctx.fillStyle = '#ffd84d';
          ctx.fillRect(fx3 - 1, fy3 - 11, 3, 3);
        }
        if (h % 16 === 4) {
          const lx = x + 20 + (h % 24);
          const ly = y + 40 + (h % 14);
          ctx.fillStyle = 'rgba(255,190,80,0.16)';
          ctx.beginPath(); ctx.arc(lx, ly - 22, 17, 0, Math.PI * 2); ctx.fill();
          ctx.fillStyle = '#6e4a1f';
          ctx.fillRect(lx - 2, ly - 22, 4, 22);
          ctx.fillRect(lx - 6, ly - 28, 12, 5);
          ctx.fillStyle = '#ffd84d';
          ctx.fillRect(lx - 4, ly - 27, 8, 4);
        }
        if (h % 13 === 5) {
          const cx3 = x + 18 + (h % 26);
          const cy3 = y + 38 + (h % 16);
          ctx.fillStyle = '#5ee6e6';
          ctx.beginPath();
          ctx.moveTo(cx3, cy3 - 16);
          ctx.lineTo(cx3 + 6, cy3 - 4);
          ctx.lineTo(cx3 + 4, cy3 + 6);
          ctx.lineTo(cx3 - 4, cy3 + 6);
          ctx.lineTo(cx3 - 6, cy3 - 4);
          ctx.closePath();
          ctx.fill();
          ctx.fillStyle = 'rgba(255,255,255,0.5)';
          ctx.fillRect(cx3 - 1, cy3 - 13, 2, 8);
        }
      }
    }
  }

  drawDrop(ctx, sim, d) {
    if (d.kind === 'merchant') {
      const cc0Merchant = this.cc0Sprite('merchant');
      if (cc0Merchant) {
        ctx.drawImage(cc0Merchant, d.x - 30, d.y - 44, 60, 60);
        ctx.fillStyle = '#ffd84d';
        ctx.font = 'bold 16px monospace';
        ctx.textAlign = 'center';
        ctx.fillText('MERCHANT', d.x, d.y - 56);
        return;
      }
      const spr = this.sprites.merchant;
      ctx.drawImage(spr, d.x - 36, d.y - 52, 72, 90);
      ctx.fillStyle = '#ffd84d';
      ctx.font = 'bold 16px monospace';
      ctx.textAlign = 'center';
      ctx.fillText('MERCHANT', d.x, d.y - 62);
      return;
    }
    if (d.kind === 'chest' || d.kind === 'treasure') {
      const pulse = 0.5 + 0.5 * Math.sin(sim.time * 4);
      ctx.fillStyle = `rgba(246,196,83,${0.10 + pulse * 0.10})`;
      ctx.beginPath(); ctx.arc(d.x, d.y, 34 + pulse * 6, 0, Math.PI * 2); ctx.fill();
      const cc0Chest = this.cc0Sprite('chest');
      if (cc0Chest) {
        ctx.drawImage(cc0Chest, d.x - 26, d.y - 26, 52, 52);
        return;
      }
      ctx.fillStyle = '#8a5a24';
      ctx.fillRect(d.x - 20, d.y - 14, 40, 28);
      ctx.fillStyle = '#f6c453';
      ctx.fillRect(d.x - 20, d.y - 14, 40, 8);
      ctx.fillRect(d.x - 4, d.y - 6, 8, 12);
      return;
    }
    if (d.kind === 'meat') {
      const cc0Potion = this.cc0Sprite('potion');
      if (cc0Potion) {
        ctx.drawImage(cc0Potion, d.x - 16, d.y - 16, 32, 32);
        return;
      }
      ctx.fillStyle = '#e86a6a';
      ctx.fillRect(d.x - 9, d.y - 7, 16, 14);
      ctx.fillStyle = '#f2e3c8';
      ctx.fillRect(d.x + 4, d.y - 2, 12, 5);
      return;
    }
    if (d.kind === 'magnet') {
      ctx.fillStyle = '#ff4d6d';
      ctx.fillRect(d.x - 10, d.y - 12, 8, 20);
      ctx.fillStyle = '#e8ecff';
      ctx.fillRect(d.x + 2, d.y - 12, 8, 20);
      return;
    }
    if (d.kind === 'bomb') {
      ctx.fillStyle = '#2b2438';
      ctx.beginPath(); ctx.arc(d.x, d.y, 13, 0, Math.PI * 2); ctx.fill();
      ctx.fillStyle = '#ffd84d';
      ctx.fillRect(d.x - 3, d.y - 18, 6, 8);
    }
  }

  drawEnemy(ctx, sim, e) {
    if (e.fuseTimer > 0) {
      const pulse = 0.5 + 0.5 * Math.sin(sim.time * 30);
      ctx.fillStyle = `rgba(255,60,40,${0.35 + pulse * 0.35})`;
      ctx.beginPath();
      ctx.arc(e.x, e.y, e.radius + 10 + pulse * 5, 0, Math.PI * 2);
      ctx.fill();
    }
    const spec = STICK_FIG[e.type] || STICK_FIG.shadow;
    const seenT = this.seenAt.get(e.id) ?? sim.time;
    const spawnScale = Math.min(1, Math.max(0.05, (sim.time - seenT) * 4));
    const figH = Math.max(26, Math.min(160, (e.type === 'boss' ? 150 : 52 * (e.radius / 13)) * spawnScale * (e.elite ? 1.35 : 1)));
    ctx.fillStyle = 'rgba(0,0,0,0.32)';
    ctx.beginPath();
    ctx.ellipse(e.x, e.y + e.radius * 0.75, e.radius * 1.15, e.radius * 0.42, 0, 0, Math.PI * 2);
    ctx.fill();
    if (e.elite || e.type === 'boss') {
      const pulse = 0.6 + 0.4 * Math.sin(sim.time * 5 + e.id);
      ctx.strokeStyle = e.type === 'boss' ? `rgba(255,216,77,${0.35 + pulse * 0.3})` : `rgba(201,154,255,${0.3 + pulse * 0.25})`;
      ctx.lineWidth = 2;
      ctx.beginPath();
      ctx.ellipse(e.x, e.y + e.radius * 0.75, e.radius * 1.4, e.radius * 0.55, 0, 0, Math.PI * 2);
      ctx.stroke();
    }
    const statusColor = e.statuses.frozen > 0 ? '#a5ecff' : e.statuses.burn > 0 ? '#ff9a5e' : e.statuses.wet > 0 ? '#7ad7ff' : spec[0];
    this.stickFigure(ctx, e.x, e.y + e.radius * 0.82, figH, e.hitFlash > 0.4 ? '#ffffff' : statusColor, '#eef2ff', sim.time * 9 + e.id * 1.7, spec[1], spec[2], e.elite || e.type === 'boss');
    if (e.chargeState === 'windup') {
      ctx.strokeStyle = '#ff5a3c';
      ctx.lineWidth = 3;
      ctx.beginPath();
      ctx.moveTo(e.x, e.y);
      ctx.lineTo(e.x + (e.chargeDir?.x || 0) * 120, e.y + (e.chargeDir?.y || 0) * 120);
      ctx.stroke();
    }
    const hpRatio = Math.max(0, e.hp / e.maxHp);
    if (hpRatio < 1) {
      const bw = Math.max(34, e.radius * 2.2);
      ctx.fillStyle = 'rgba(0,0,0,0.55)';
      ctx.fillRect(e.x - bw / 2, e.y - e.radius - 18, bw, 6);
      ctx.fillStyle = e.type === 'boss' ? '#ff5a6e' : e.elite ? '#c99aff' : '#7ee787';
      ctx.fillRect(e.x - bw / 2, e.y - e.radius - 18, bw * hpRatio, 6);
    }
    if (e.statuses.burn > 0) { ctx.fillStyle = '#ff7a3c'; ctx.fillRect(e.x - 14, e.y - e.radius - 26, 7, 7); }
    if (e.statuses.wet > 0) { ctx.fillStyle = '#4db2ff'; ctx.fillRect(e.x - 4, e.y - e.radius - 26, 7, 7); }
    if (e.statuses.frozen > 0) { ctx.fillStyle = '#a5ecff'; ctx.fillRect(e.x + 6, e.y - e.radius - 26, 7, 7); }
  }

  stickFigure(ctx, x, y, h, color, accent, phase, bulk, prop, crown) {
    const hipY = y - h * 0.42;
    const shY = y - h * 0.62;
    const headR = h * 0.13 * (1 + bulk * 0.12);
    let headX = x;
    if (prop === 'lean') headX += h * 0.05;
    let headY = y - h * 0.82;
    if (prop === 'longneck') headY -= h * 0.09;
    const neckY = headY + headR;
    ctx.strokeStyle = color;
    ctx.fillStyle = color;
    ctx.lineWidth = Math.max(2, h * (0.045 + bulk * 0.02));
    ctx.lineCap = 'round';
    ctx.lineJoin = 'round';
    const seg = (x0, y0, x1, y1, col, lw) => {
      ctx.strokeStyle = col || color;
      if (lw) ctx.lineWidth = lw;
      ctx.beginPath(); ctx.moveTo(x0, y0); ctx.lineTo(x1, y1); ctx.stroke();
      ctx.lineWidth = Math.max(2, h * (0.045 + bulk * 0.02));
    };
    const swing = Math.sin(phase) * h * 0.16;
    const liftL = Math.max(0, Math.sin(phase)) * h * 0.07;
    const liftR = Math.max(0, -Math.sin(phase)) * h * 0.07;
    if (crown) {
      ctx.fillStyle = 'rgba(122,31,61,0.9)';
      ctx.beginPath();
      ctx.moveTo(x - h * 0.16, shY);
      ctx.lineTo(x + h * 0.16, shY);
      ctx.lineTo(x + h * 0.28, y);
      ctx.lineTo(x - h * 0.28, y);
      ctx.closePath();
      ctx.fill();
    }
    seg(x, hipY, x - h * 0.10 + swing * 0.4, y - h * 0.03 - liftL);
    seg(x, hipY, x + h * 0.10 - swing * 0.4, y - h * 0.03 - liftR);
    seg(x, hipY, x, neckY);
    if (bulk >= 2) {
      seg(x - h * 0.045, hipY, x - h * 0.045, neckY);
      seg(x + h * 0.045, hipY, x + h * 0.045, neckY);
    }
    ctx.save();
    ctx.globalAlpha = 0.38;
    ctx.fillStyle = color;
    const torsoW = h * (0.10 + bulk * 0.03);
    ctx.fillRect(x - torsoW / 2, shY, torsoW, hipY - shY);
    ctx.restore();
    if (bulk >= 2) {
      ctx.fillStyle = color;
      ctx.fillRect(x - h * 0.17, shY - h * 0.02, h * 0.11, h * 0.06);
      ctx.fillRect(x + h * 0.06, shY - h * 0.02, h * 0.11, h * 0.06);
    }
    if (prop === 'longneck') seg(x, shY, headX, neckY + h * 0.06);
    const handL = { x: x - h * 0.20, y: hipY + h * 0.05 - swing * 0.45 };
    const handR = { x: x + h * 0.20, y: hipY + h * 0.05 + swing * 0.45 };
    seg(x, shY, handL.x, handL.y);
    seg(x, shY, handR.x, handR.y);
    // scarf in accent color
    seg(headX - headR * 1.15, neckY + h * 0.015, headX + headR * 0.55, neckY, accent, Math.max(2, h * 0.05));
    seg(headX - headR * 1.15, neckY + h * 0.015, headX - headR * 1.45, neckY + h * 0.09, accent, Math.max(2, h * 0.04));
    // head
    ctx.strokeStyle = color;
    ctx.beginPath(); ctx.arc(headX, headY, headR, 0, Math.PI * 2); ctx.stroke();
    ctx.fillStyle = '#14101f';
    const eyeS = Math.max(2, h * 0.028);
    ctx.fillRect(headX + headR * 0.18 - eyeS / 2, headY - eyeS / 2, eyeS, eyeS);
    ctx.fillRect(headX + headR * 0.62 - eyeS / 2, headY - eyeS / 2, eyeS, eyeS);
    if (crown) {
      ctx.fillStyle = '#ffd84d';
      const cw = headR * 1.5;
      const topY = headY - headR * 0.95;
      ctx.fillRect(headX - cw / 2, topY, cw, h * 0.045);
      for (let i = -1; i <= 1; i++) ctx.fillRect(headX + i * cw / 3 - h * 0.02, topY - h * 0.055, h * 0.04, h * 0.055);
    }
    if (bulk >= 3 && prop === 'horns') {
      ctx.fillStyle = color;
      for (let i = -1; i <= 1; i++) {
        const sxp = headX + i * headR * 0.55;
        ctx.beginPath();
        ctx.moveTo(sxp - h * 0.035, headY - headR * 0.75);
        ctx.lineTo(sxp, headY - headR * 1.45);
        ctx.lineTo(sxp + h * 0.035, headY - headR * 0.75);
        ctx.closePath();
        ctx.fill();
      }
    }
    if (prop === 'staff') {
      const topX = handR.x + h * 0.06;
      const topY = headY - headR * 1.5;
      seg(handR.x, handR.y, topX, topY, accent);
      ctx.fillStyle = accent;
      ctx.fillRect(topX - 2, topY - h * 0.07, 4, h * 0.14);
      ctx.fillRect(topX - h * 0.07, topY - 2, h * 0.14, 4);
    } else if (prop === 'shield') {
      const sw = h * 0.26;
      const sh = h * 0.34;
      ctx.fillStyle = accent;
      ctx.fillRect(handL.x - sw / 2, handL.y - sh * 0.55, sw, sh);
      ctx.strokeStyle = color; ctx.lineWidth = 2;
      ctx.strokeRect(handL.x - sw / 2, handL.y - sh * 0.55, sw, sh);
    } else if (prop === 'daggers') {
      seg(handL.x, handL.y, handL.x - h * 0.10, handL.y + h * 0.04, accent);
      seg(handR.x, handR.y, handR.x + h * 0.10, handR.y + h * 0.04, accent);
    } else if (prop === 'bow') {
      ctx.strokeStyle = color; ctx.lineWidth = Math.max(2, h * 0.05);
      ctx.beginPath(); ctx.arc(headX, headY, headR * 1.3, Math.PI * 0.95, Math.PI * 2.05); ctx.stroke();
      ctx.strokeStyle = accent; ctx.lineWidth = Math.max(2, h * 0.035);
      ctx.beginPath(); ctx.arc(handR.x + h * 0.05, handR.y, h * 0.16, -1.1, 1.1); ctx.stroke();
      seg(handR.x + h * 0.05, handR.y - h * 0.14, handR.x + h * 0.05, handR.y + h * 0.14, color, Math.max(1.5, h * 0.02));
    } else if (prop === 'wings') {
      ctx.fillStyle = color;
      for (const side of [-1, 1]) {
        const earX = headX + side * headR * 0.55;
        ctx.beginPath();
        ctx.moveTo(earX - h * 0.035, headY - headR * 0.75);
        ctx.lineTo(earX, headY - headR * 1.55);
        ctx.lineTo(earX + h * 0.035, headY - headR * 0.75);
        ctx.closePath();
        ctx.fill();
      }
      const flap = Math.sin(phase * 2) * h * 0.07;
      seg(x, shY, x - h * 0.34, shY - h * 0.16 - flap);
      seg(x - h * 0.34, shY - h * 0.16 - flap, x - h * 0.29, shY + h * 0.09 - flap * 0.4);
      seg(x, shY, x + h * 0.34, shY - h * 0.16 - flap);
      seg(x + h * 0.34, shY - h * 0.16 - flap, x + h * 0.29, shY + h * 0.09 - flap * 0.4);
    } else if (prop === 'horns') {
      seg(headX - headR * 0.7, headY - headR * 0.6, headX - headR * 1.5, headY - headR * 1.6);
      seg(headX + headR * 0.7, headY - headR * 0.6, headX + headR * 1.5, headY - headR * 1.6);
    } else if (prop === 'belly') {
      ctx.strokeStyle = accent;
      ctx.beginPath(); ctx.arc(x, hipY + h * 0.13, h * 0.10, 0, Math.PI * 2); ctx.stroke();
      seg(headX, headY - headR * 0.9, headX + h * 0.05, headY - headR * 1.4, accent);
      ctx.fillStyle = '#ffb35e';
      ctx.fillRect(headX + h * 0.05 - 2, headY - headR * 1.45 - 2, 4, 4);
    } else if (prop === 'orb') {
      const topX = handR.x + h * 0.04;
      const topY = headY - headR * 1.4;
      seg(handR.x, handR.y, topX, topY);
      ctx.strokeStyle = accent;
      ctx.beginPath(); ctx.arc(topX, topY, h * 0.06, 0, Math.PI * 2); ctx.stroke();
    }
  }

  drawMenuScene(ctx, w, h, t) {
    const sky = ctx.createLinearGradient(0, 0, 0, h);
    sky.addColorStop(0, '#070b1e');
    sky.addColorStop(0.62, '#1d2b4a');
    sky.addColorStop(1, '#0b1220');
    ctx.fillStyle = sky;
    ctx.fillRect(0, 0, w, h);
    ctx.fillStyle = '#ffffff';
    for (let i = 0; i < 110; i++) {
      const sx = ((((i * 127.1) % 1) + 1) % 1) * w * 7 % w;
      const sy = (((i * 0.3117) % 1) + 1) % 1 * h * 0.55;
      ctx.globalAlpha = (0.3 + 0.7 * Math.abs(Math.sin(t * 1.3 + i))) * 0.8;
      const s = i % 7 === 0 ? 3 : 2;
      ctx.fillRect(sx, sy, s, s);
    }
    ctx.globalAlpha = 1;
    ctx.fillStyle = '#f6c453';
    ctx.beginPath(); ctx.arc(w * 0.86, h * 0.18, h * 0.07, 0, Math.PI * 2); ctx.fill();
    ctx.fillStyle = '#111a36';
    ctx.beginPath(); ctx.arc(w * 0.885, h * 0.165, h * 0.062, 0, Math.PI * 2); ctx.fill();
    const hill = (base, amp, color, phase) => {
      ctx.fillStyle = color;
      ctx.beginPath();
      ctx.moveTo(0, h);
      for (let x = 0; x <= w; x += 24) ctx.lineTo(x, base + Math.sin(x * 0.004 + phase) * amp + Math.sin(x * 0.011 + phase * 2) * amp * 0.4);
      ctx.lineTo(w, h);
      ctx.closePath();
      ctx.fill();
    };
    hill(h * 0.66, h * 0.045, '#16233f', 1.3);
    hill(h * 0.78, h * 0.035, '#101a30', 4.1);
    ctx.fillStyle = '#0b1220';
    ctx.fillRect(0, h * 0.86, w, h * 0.14);
    const pineBase = h * 0.86;
    const pine = (px, ph) => {
      ctx.fillStyle = '#0a1428';
      ctx.fillRect(px - ph * 0.03, pineBase - ph * 0.18, ph * 0.06, ph * 0.18);
      for (let tier = 0; tier < 3; tier++) {
        const tierBase = pineBase - ph * 0.14 - tier * ph * 0.22;
        const tierW = ph * (0.34 - tier * 0.08);
        const tierTop = tierBase - ph * 0.30;
        ctx.beginPath();
        ctx.moveTo(px - tierW / 2, tierBase);
        ctx.lineTo(px + tierW / 2, tierBase);
        ctx.lineTo(px, tierTop);
        ctx.closePath();
        ctx.fill();
      }
    };
    pine(w * 0.045, h * 0.30);
    pine(w * 0.085, h * 0.22);
    pine(w * 0.905, h * 0.26);
    pine(w * 0.95, h * 0.34);
    const fx0 = w * 0.16;
    const fy0 = h * 0.90;
    const glow = ctx.createRadialGradient(fx0, fy0, 4, fx0, fy0, h * 0.16);
    glow.addColorStop(0, 'rgba(255,170,60,0.30)');
    glow.addColorStop(1, 'rgba(255,170,60,0)');
    ctx.fillStyle = glow;
    ctx.beginPath(); ctx.arc(fx0, fy0, h * 0.16, 0, Math.PI * 2); ctx.fill();
    ctx.strokeStyle = '#6e4a1f';
    ctx.lineWidth = Math.max(3, h * 0.008);
    ctx.beginPath(); ctx.moveTo(fx0 - h * 0.045, fy0); ctx.lineTo(fx0 + h * 0.045, fy0 - h * 0.012); ctx.stroke();
    ctx.beginPath(); ctx.moveTo(fx0 - h * 0.045, fy0 - h * 0.012); ctx.lineTo(fx0 + h * 0.045, fy0); ctx.stroke();
    const flick = Math.sin(t * 13) * h * 0.006;
    ctx.fillStyle = '#ff8a3c';
    ctx.beginPath(); ctx.moveTo(fx0 - h * 0.028, fy0); ctx.lineTo(fx0 + flick, fy0 - h * 0.075); ctx.lineTo(fx0 + h * 0.028, fy0); ctx.closePath(); ctx.fill();
    ctx.fillStyle = '#ffd84d';
    ctx.beginPath(); ctx.moveTo(fx0 - h * 0.014, fy0); ctx.lineTo(fx0 - flick, fy0 - h * 0.04); ctx.lineTo(fx0 + h * 0.014, fy0); ctx.closePath(); ctx.fill();
    const th = h * 0.24;
    this.stickFigure(ctx, fx0 - h * 0.13, fy0 + h * 0.012, th, '#7ae6e6', '#ffd84d', Math.sin(t * 2) * 0.4, 1, 'staff', false);
    this.stickFigure(ctx, fx0, fy0 - h * 0.012, th * 0.94, '#ffd84d', '#8fb8ff', Math.sin(t * 2 + 2) * 0.4, 2, 'shield', false);
    this.stickFigure(ctx, fx0 + h * 0.13, fy0 + h * 0.012, th, '#c99aff', '#e6d9ff', Math.sin(t * 2 + 4) * 0.4, 1, 'daggers', false);
  }

  drawPlayer(ctx, sim) {
    const p = sim.player;
    const pcc = CHAR_GHOST_COLORS[sim.character.id] || CHAR_GHOST_COLORS.lira;
    const moving = Math.hypot(p.vx, p.vy) > 5;
    const bob = Math.sin(sim.time * 11) * (moving ? 2.5 : 0.8);
    const tilt = Math.max(-0.14, Math.min(0.14, p.vx * 0.0007));
    const squashX = p.dashTimer > 0 ? 1.12 : 1;
    const squashY = p.dashTimer > 0 ? 0.9 : 1;
    ctx.fillStyle = 'rgba(0,0,0,0.35)';
    ctx.beginPath();
    ctx.ellipse(p.x, p.y + 16, 20, 8, 0, 0, Math.PI * 2);
    ctx.fill();
    this.stickFigure(ctx, p.x, p.y + 18, 74 * squashY, p.invuln > 0 && Math.floor(sim.time * 12) % 2 === 0 ? '#ffffff' : pcc[0], pcc[1], moving ? sim.time * 11 : Math.sin(sim.time * 2) * 0.35, sim.character.id === 'brann' ? 2 : 1, pcc[2], false);
    // weapon orbit orbs: one small element orb per owned weapon
    const orbCount = sim.weapons.length;
    for (let i = 0; i < orbCount; i++) {
      const w = sim.weapons[i];
      const wdef = WEAPONS[w.id];
      const oElement = w.fusedElement || (wdef && wdef.element);
      const oa = sim.time * 1.7 + (i * Math.PI * 2) / orbCount;
      const ox = p.x + Math.cos(oa) * 36;
      const oy = p.y + Math.sin(oa) * 26 - 8;
      const orad = w.evolved ? 7 : 5.5;
      ctx.fillStyle = elementColor(oElement);
      ctx.beginPath();
      ctx.arc(ox, oy, orad, 0, Math.PI * 2);
      ctx.fill();
      if (w.evolved) {
        ctx.fillStyle = '#ffffff';
        ctx.beginPath();
        ctx.arc(ox, oy, orad * 0.45, 0, Math.PI * 2);
        ctx.fill();
      }
    }
    if (p.invuln > 0) {
      ctx.strokeStyle = 'rgba(94,230,230,0.8)';
      ctx.lineWidth = 2;
      ctx.beginPath(); ctx.arc(p.x, p.y, 26, 0, Math.PI * 2); ctx.stroke();
    }
    // lantern glow
    const grad = ctx.createRadialGradient(p.x, p.y, 10, p.x, p.y, 130);
    grad.addColorStop(0, 'rgba(246,196,83,0.20)');
    grad.addColorStop(1, 'rgba(246,196,83,0)');
    ctx.fillStyle = grad;
    ctx.beginPath(); ctx.arc(p.x, p.y, 130, 0, Math.PI * 2); ctx.fill();
    // facing lamp direction tick
    ctx.fillStyle = '#ffd84d';
    ctx.fillRect(p.x + Math.cos(p.facedAngle) * 24 - 3, p.y + Math.sin(p.facedAngle) * 24 - 3, 6, 6);
  }
}
