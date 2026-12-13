// Canvas renderer. All sprites are generated in code from tiny pixel maps,
// so the repository needs no binary art assets and draws at any size.

const ELEMENT_COLORS = {
  fire: '#ff7a3c', water: '#4db2ff', earth: '#c98f4e', wind: '#8fe388',
  lightning: '#ffe45e', light: '#fff3b0', steam: '#cfd8dc', lava: '#ff5a2a',
  solar: '#ffb84d', emberStorm: '#ff9a5e', ice: '#a5ecff', storm: '#7ad7ff',
  crystal: '#e8b4ff', tempest: '#b6ff9e',
};

export function elementColor(element) {
  return ELEMENT_COLORS[element] || '#ffffff';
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
    this.seenAt = new Map();
    this.lastSpark = new Map();
    this.lastLevel = 1;
    this.hurtFlash = 0;
    this.prevHpRender = 100;
    this.lastDrawT = 0;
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
    const current = new Set();
    for (const e of sim.enemies) {
      current.add(e.id);
      if (!this.seenAt.has(e.id)) this.seenAt.set(e.id, sim.time);
      if (e.hitFlash > 0.55) {
        const last = this.lastSpark.get(e.id) || -1;
        if (sim.time - last > 0.18) {
          this.lastSpark.set(e.id, sim.time);
          this.spawnBurst(e.x, e.y, '#ffd84d', 3, 90);
        }
      }
    }
    for (const [id, prev] of this.prevEnemies) {
      if (!current.has(id)) {
        this.spawnBurst(prev.x, prev.y, '#b78cff', 12, 150);
        this.seenAt.delete(id);
        this.lastSpark.delete(id);
      }
    }
    this.prevEnemies = new Map(sim.enemies.map((e) => [e.id, { x: e.x, y: e.y }]));
    if (sim.level !== this.lastLevel) {
      this.lastLevel = sim.level;
      this.spawnRing(sim.player.x, sim.player.y, '#5ee6e6');
    }
    if (sim.player.dashTimer > 0) {
      this.particles.push({
        kind: 'dot', x: sim.player.x + (Math.random() - 0.5) * 16, y: sim.player.y + (Math.random() - 0.5) * 16,
        vx: -sim.player.vx * 0.2, vy: -sim.player.vy * 0.2,
        life: 0.3, maxLife: 0.3, color: '#5ee6e6', size: 4,
      });
    }
    for (const pt of this.particles) {
      pt.life -= dt;
      pt.x += pt.vx * dt;
      pt.y += pt.vy * dt;
      if (pt.kind === 'dot') pt.vy += 260 * dt;
      if (pt.kind === 'ring') pt.size += 260 * dt;
    }
    this.particles = this.particles.filter((pt) => pt.life > 0);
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
      ctx.strokeStyle = elementColor(pr.element);
      ctx.lineWidth = 4;
      ctx.beginPath();
      ctx.moveTo(pr.x - pr.vx * 0.03, pr.y - pr.vy * 0.03);
      ctx.lineTo(pr.x, pr.y);
      ctx.stroke();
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

    if (!opts.minimalTexts) {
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
    if (sim.player.hp < this.prevHpRender - 0.5) this.hurtFlash = Math.min(1, this.hurtFlash + 0.55);
    this.prevHpRender = sim.player.hp;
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
    }
    return view;
  }

  drawGround(ctx, sim, view) {
    const tile = 64;
    const x0 = Math.floor(view.x / tile) * tile;
    const y0 = Math.floor(view.y / tile) * tile;
    for (let x = x0; x < view.x + view.w + tile; x += tile) {
      for (let y = y0; y < view.y + view.h + tile; y += tile) {
        const h = hash2(x / tile, y / tile);
        const floorA = this.cc0Sprite(sim.area.id === 'reruntuhanKristal' ? 'floor_ruin' : 'floor_hutan');
        const floorB = this.cc0Sprite(sim.area.id === 'reruntuhanKristal' ? 'floor_ruin2' : 'floor_hutan2');
        const floorImg = h % 4 === 0 ? floorB : floorA;
        if (floorImg) {
          ctx.drawImage(floorImg, x, y, tile, tile);
          if (h % 4 === 1) { ctx.fillStyle = 'rgba(0,0,0,0.13)'; ctx.fillRect(x, y, tile, tile); }
          else if (h % 9 === 0) { ctx.fillStyle = 'rgba(255,230,180,0.07)'; ctx.fillRect(x, y, tile, tile); }
          for (let dot = 0; dot < 4; dot++) {
            const dx = x + ((h >> (dot * 3)) % 52) + 6;
            const dy = y + ((h >> (dot * 5 + 1)) % 52) + 6;
            ctx.fillStyle = dot % 2 === 0 ? 'rgba(0,0,0,0.20)' : 'rgba(255,235,190,0.13)';
            ctx.fillRect(dx, dy, 3, 3);
          }
        } else {
          ctx.fillStyle = h % 3 === 0 ? sim.area.groundB : sim.area.groundA;
          ctx.fillRect(x, y, tile, tile);
        }
        if (h % 11 === 0) {
          ctx.fillStyle = 'rgba(94,230,230,0.25)';
          ctx.fillRect(x + 18, y + 22, 5, 5);
        }
        if (h % 7 === 0) {
          ctx.fillStyle = 'rgba(246,196,83,0.20)';
          ctx.fillRect(x + 40, y + 44, 4, 4);
        }
        if (h % 5 === 0) {
          ctx.fillStyle = 'rgba(74,140,84,0.8)';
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
      }
    }
    // darkness vignette at world edge of view: night fog ring far from player
    const grad = ctx.createRadialGradient(sim.player.x, sim.player.y, 260, sim.player.x, sim.player.y, 620);
    grad.addColorStop(0, 'rgba(5,4,16,0)');
    grad.addColorStop(1, 'rgba(5,4,16,0.55)');
    ctx.fillStyle = grad;
    ctx.fillRect(view.x, view.y, view.w, view.h);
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
    const spr = this.spriteFor(e);
    const seenT = this.seenAt.get(e.id) ?? sim.time;
    const spawnScale = Math.min(1, Math.max(0.05, (sim.time - seenT) * 4));
    const bobY = Math.sin(sim.time * 7 + e.id * 1.37) * 2.5;
    const tilt = Math.sin(sim.time * 5 + e.id) * 0.07;
    const sheet = this.sheetFor(e.type);
    let w;
    let h;
    if (sheet) {
      const displayBase = e.type === 'boss' ? 132 : e.elite ? 76 : 52;
      w = displayBase * spawnScale;
      h = displayBase * spawnScale;
    } else {
      const baseW = spr.width * (e.elite ? 1.6 : 1) * (e.type === 'boss' ? 2.2 : 1);
      const baseH = spr.height * (e.elite ? 1.6 : 1) * (e.type === 'boss' ? 2.2 : 1);
      w = baseW * spawnScale;
      h = baseH * spawnScale;
    }
    ctx.fillStyle = 'rgba(0,0,0,0.32)';
    ctx.beginPath();
    ctx.ellipse(e.x, e.y + e.radius * 0.75, e.radius * 1.15, e.radius * 0.42, 0, 0, Math.PI * 2);
    ctx.fill();
    ctx.save();
    ctx.translate(e.x, e.y + bobY);
    ctx.rotate(tilt);
    if (sheet) {
      const dx = sim.player.x - e.x;
      const dy = sim.player.y - e.y;
      const side = Math.abs(dx) >= Math.abs(dy);
      const frame = Math.floor(sim.time * 8 + e.id * 0.7) % sheet.frames;
      const sy = side ? sheet.sideY : sheet.frontY;
      const sx = frame * sheet.fw;
      if (side && dx < 0) ctx.scale(-1, 1);
      ctx.drawImage(sheet.img, sx, sy, sheet.fw, sheet.fw, -w / 2, -h / 2, w, h);
      if (e.hitFlash > 0.4) {
        ctx.globalAlpha = (e.hitFlash - 0.4) * 1.2;
        ctx.globalCompositeOperation = 'lighter';
        ctx.drawImage(sheet.img, sx, sy, sheet.fw, sheet.fw, -w / 2, -h / 2, w, h);
        ctx.globalCompositeOperation = 'source-over';
        ctx.globalAlpha = 1;
      }
    } else {
      ctx.drawImage(spr, -w / 2, -h / 2, w, h);
      if (e.hitFlash > 0.4) {
        ctx.globalAlpha = (e.hitFlash - 0.4) * 1.2;
        ctx.globalCompositeOperation = 'lighter';
        ctx.drawImage(spr, -w / 2, -h / 2, w, h);
        ctx.globalCompositeOperation = 'source-over';
        ctx.globalAlpha = 1;
      }
    }
    ctx.restore();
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
      ctx.fillStyle = e.type === 'boss' ? '#ff5a6e' : '#7ee787';
      ctx.fillRect(e.x - bw / 2, e.y - e.radius - 18, bw * hpRatio, 6);
    }
    if (e.statuses.burn > 0) { ctx.fillStyle = '#ff7a3c'; ctx.fillRect(e.x - 14, e.y - e.radius - 26, 7, 7); }
    if (e.statuses.wet > 0) { ctx.fillStyle = '#4db2ff'; ctx.fillRect(e.x - 4, e.y - e.radius - 26, 7, 7); }
    if (e.statuses.frozen > 0) { ctx.fillStyle = '#a5ecff'; ctx.fillRect(e.x + 6, e.y - e.radius - 26, 7, 7); }
  }

  drawPlayer(ctx, sim) {
    const p = sim.player;
    const spr = this.cc0Sprite('player_' + sim.character.id) || this.sprites[sim.character.id] || this.sprites.lira;
    const moving = Math.hypot(p.vx, p.vy) > 5;
    const bob = Math.sin(sim.time * 11) * (moving ? 2.5 : 0.8);
    const tilt = Math.max(-0.14, Math.min(0.14, p.vx * 0.0007));
    const squashX = p.dashTimer > 0 ? 1.12 : 1;
    const squashY = p.dashTimer > 0 ? 0.9 : 1;
    ctx.fillStyle = 'rgba(0,0,0,0.35)';
    ctx.beginPath();
    ctx.ellipse(p.x, p.y + 16, 20, 8, 0, 0, Math.PI * 2);
    ctx.fill();
    ctx.save();
    ctx.translate(p.x, p.y + bob);
    ctx.rotate(tilt);
    ctx.scale(squashX, squashY);
    ctx.drawImage(spr, -29, -36, 58, 72);
    ctx.restore();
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
