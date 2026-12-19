// Nocxur simulation core. Pure logic with no DOM access, so node tests drive it
// directly and the renderer stays a thin view over this state.

import {
  AREAS, BLESSINGS, CAPS, CHARACTERS, ELEMENT_STATUS, ELITE_SCHEDULE, ENEMIES, EVOLUTIONS, FUSIONS, MERCHANT_ITEMS,
  PASSIVES, PLAYER_BASE_SPEED, RELIC_GRADES, RELIC_GRADE_MUL, RELICS, STAT_LIMITS, TRIALS, WEAPONS,
  damageAfterArmor, fusionKey, resolveStat, scaledEnemyStats, spawnBandFor,
  weaponLevelStats, xpForLevel,
} from './data.js';

export function makeRng(seed) {
  let state = (seed >>> 0) || 1;
  return {
    next() {
      state = (state + 0x6d2b79f5) >>> 0;
      let t = state;
      t = Math.imul(t ^ (t >>> 15), t | 1);
      t ^= t + Math.imul(t ^ (t >>> 7), t | 61);
      return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
    },
    range(min, max) { return min + this.next() * (max - min); },
    pick(list) { return list[Math.floor(this.next() * list.length) % list.length]; },
    chance(p) { return this.next() < p; },
  };
}

export function bossPhase(enemy) {
  if (!enemy || enemy.type !== 'boss') return 0;
  const ratio = enemy.hp / enemy.maxHp;
  if (ratio > 0.6) return 1;
  if (ratio > 0.3) return 2;
  return 3;
}

export class Sim {
  constructor({ characterId = 'lira', areaId = 'hutanSenja', trialId = 'none', seed = 1, meta = null } = {}) {
    this.rng = makeRng(seed);
    this.seed = seed;
    this.character = CHARACTERS[characterId] || CHARACTERS.lira;
    this.area = AREAS[areaId] || AREAS.hutanSenja;
    this.trial = TRIALS.find((t) => t.id === trialId) || TRIALS[0];
    this.meta = meta; // save-shaped permanent progression, may be null
    this.state = 'running'; // running | levelup | chest | merchant | blessing | paused | won | lost
    this.time = 0;
    this.kills = 0;
    this.runCoins = 0;
    this.mana = 0;
    this.level = 1;
    this.xp = 0;
    this.xpNext = xpForLevel(1);
    this.won = false;
    this.lost = false;
    this.deathCause = null;
    this.lastDamageBy = null;
    this.finalWaveSpawned = false;
    this.bossSpawned = false;
    this.bossDefeated = false;
    this.infinite = false;
    this.elitesSpawned = new Set();
    this.nextEvent = { merchant: false, blessing: false, fog: false, meteorRain: false };
    this.bookmarks = new Set((meta && meta.bookmarksFusion) || []);
    this.classPathTier = (meta && meta.classPaths && meta.classPaths[characterId]) || 0;
    this.fogTimer = 0;
    this.meteorTimer = 0;
    this.meteorSpawnTimer = 0;
    this.dawnUsed = false;
    this.pendingKurnia = [];
    this.grid = null;
    this.chestKillsMark = 0;
    this.pendingChoices = [];
    this.pendingRelics = [];
    this.log = [];

    const mods = this.character.mods;
    this.player = {
      x: 0, y: 0, vx: 0, vy: 0, radius: 16,
      maxHp: 110 + (mods.maxHp || 0),
      hp: 110 + (mods.maxHp || 0),
      baseSpeed: PLAYER_BASE_SPEED * (this.trial.playerHpMul ? 1 : 1) * (mods.speed || 1),
      armorBase: mods.armor || 0,
      dashCdMul: (mods.dashCdMul || 1) * (characterId === 'sefa' ? Math.pow(0.9, this.classPathTier) : 1),
      dashTimer: 0, dashCd: 0, invuln: 0, hitInvulnTimer: 0,
      facedAngle: 0,
    };
    if (this.trial.playerHpMul) {
      this.player.maxHp = Math.round(this.player.maxHp * this.trial.playerHpMul);
      this.player.hp = this.player.maxHp;
    }

    this.weapons = [{ id: this.character.weapon, level: 1, timer: 0.2, evolved: false }];
    this.passives = {}; // id -> level
    this.relics = []; // {id, grade}
    this.buffs = { speed: 0, damage: 0, regen: 0 }; // blessing timers in seconds
    this.rerollLeft = 1;
    this.skipLeft = 1;

    this.enemies = [];
    this.projectiles = [];
    this.enemyBullets = [];
    this.gems = [];
    this.manaBalls = [];
    this.drops = []; // meat, magnet, bomb, coin, chest, merchant
    this.chainFx = [];
    this.explosions = [];
    this.mines = [];
    this.zones = []; // aura and dash trail visuals kept in sim for logic ticks
    this.texts = [];
    this.hazards = []; // boss meteor telegraph zones
    this.spawnTimer = 0;
    this.xpSpawnTimer = 20;
    this.manaSpawnTimer = 30;
    this.statusTick = 0;
    this.idSeq = 1;
    this.bookSeen = new Set(['lightArrow']);
    this.journal = new Set();
    this.conditions = { manaBallsTotal: 0, hasLightWeapon: false, hasOrbitWeapon: false, hasChainWeapon: false };
    this.applyMetaBonuses();
    this.syncConditions();
  }

  applyMetaBonuses() {
    this.metaMods = { maxHp: 0, damageMul: 0, magnetMul: 0, luck: 0, speedMul: 0, armor: 0, regen: 0, durationMul: 0 };
    if (!this.meta || !this.meta.researchOwned) return;
    for (const [nodeId, tier] of Object.entries(this.meta.researchOwned)) {
      // node shape is resolved by the caller through data RESEARCH_NODES keys
      const stat = nodeId.split('_')[0];
      void stat; void tier;
    }
  }

  applyResearchEffects(effects) {
    // effects: {stat: totalAdd} computed by the save layer from owned nodes.
    if (!effects) return;
    for (const [stat, value] of Object.entries(effects)) {
      if (stat in this.metaMods) this.metaMods[stat] += value;
    }
    this.player.maxHp += this.metaMods.maxHp || 0;
    this.player.hp = this.player.maxHp;
  }

  syncConditions() {
    this.conditions.hasLightWeapon = this.weapons.some((w) => WEAPONS[w.id].element === 'light');
    this.conditions.hasOrbitWeapon = this.weapons.some((w) => WEAPONS[w.id].form === 'orbit');
    this.conditions.hasChainWeapon = this.weapons.some((w) => WEAPONS[w.id].form === 'chain');
  }

  nextId() { return this.idSeq++; }

  minute() { return this.time / 60; }

  playerStats() {
    const p = this.player;
    let maxHpAdd = 0, speedMul = 1, magnetMul = 1, damageMul = 1, cooldownAdd = 0;
    let armor = p.armorBase, regen = 0, areaMul = 1, durationMul = 1, projectileAdd = 0;
    let passiveCrit = 0, passiveLifesteal = 0, passiveXpMul = 0, passiveCritDmg = 0, passiveCoin = 0;
    for (const [id, lv] of Object.entries(this.passives)) {
      const per = PASSIVES[id].perLevel;
      maxHpAdd += (per.maxHp || 0) * lv;
      speedMul += (per.speedMul || 0) * lv;
      magnetMul += (per.magnetMul || 0) * lv;
      damageMul += (per.damageMul || 0) * lv;
      cooldownAdd += (per.cooldownAdd || 0) * lv;
      armor += (per.armor || 0) * lv;
      regen += (per.regen || 0) * lv;
      areaMul += (per.areaMul || 0) * lv;
      durationMul += (per.durationMul || 0) * lv;
      projectileAdd += (per.projectileAdd || 0) * lv;
      passiveCrit += (per.critChance || 0) * lv;
      passiveLifesteal += (per.lifesteal || 0) * lv;
      passiveXpMul += (per.xpMul || 0) * lv;
      passiveCritDmg += (per.critDamage || 0) * lv;
      passiveCoin += (per.coinMul || 0) * lv;
    }
    const meta = { ...this.metaMods };
    maxHpAdd += meta.maxHp || 0;
    damageMul += meta.damageMul || 0;
    magnetMul += meta.magnetMul || 0;
    speedMul += meta.speedMul || 0;
    armor += meta.armor || 0;
    regen += meta.regen || 0;
    durationMul += meta.durationMul || 0;

    if (this.character.mods.passiveAreaPer5Levels) {
      areaMul += this.character.mods.passiveAreaPer5Levels * Math.floor(this.level / 5);
    }
    if (this.classPathTier > 0) {
      if (this.character.id === 'lira') areaMul += 0.1 * this.classPathTier;
      if (this.character.id === 'brann') armor += this.classPathTier;
      if (this.character.id === 'sefa') speedMul += 0.03 * this.classPathTier;
    }
    if (this.hasRelic('armorPlating')) armor += RELIC_GRADE_MUL[this.relics.find((r) => r.id === 'armorPlating').grade];
    if (this.hasRelic('glassCannon')) damageMul *= 1 + 0.25 * RELIC_GRADE_MUL[this.relics.find((r) => r.id === 'glassCannon').grade];
    if (this.hasRelic('soulLantern')) regen += 0.3 * RELIC_GRADE_MUL[this.relics.find((r) => r.id === 'soulLantern').grade];
    const buffDamage = this.buffs.damage > 0 ? 1.3 : 1;
    const buffSpeed = this.buffs.speed > 0 ? 1.25 : 1;
    const buffRegen = this.buffs.regen > 0 ? 1.5 : 0;
    return {
      maxHp: Math.round((110 + (this.character.mods.maxHp || 0) + maxHpAdd) * (this.trial.playerHpMul || 1) * (this.hasRelic('glassCannon') ? Math.max(0.4, 1 - 0.1 * RELIC_GRADE_MUL[this.relics.find((r) => r.id === 'glassCannon').grade]) : 1)),
      speed: p.baseSpeed * speedMul * buffSpeed,
      magnet: 72 * magnetMul,
      damageMul: damageMul * buffDamage,
      cooldownMul: resolveStat('cooldownMul', 1, cooldownAdd, 1),
      armor: resolveStat('armor', armor, 0, 1),
      regen: regen + buffRegen,
      areaMul: resolveStat('areaMul', areaMul, 0, 1),
      durationMul: durationMul,
      projectileAdd,
      critChance: resolveStat('critChance', 0.05 + (meta.luck || 0) + passiveCrit, 0, 1),
      critDamage: 1.8 + passiveCritDmg,
      coinMul: 1 + passiveCoin,
      luck: 1 + (meta.luck || 0),
      lifesteal: resolveStat('lifesteal', passiveLifesteal, 0, 1),
      xpMul: 1 + passiveXpMul,
    };
  }

  addText(x, y, value, color = '#ffffff') {
    this.texts.push({ id: this.nextId(), x, y, value: String(Math.round(value)), color, life: 0.7 });
    if (this.texts.length > CAPS.damageTexts) this.texts.splice(0, this.texts.length - CAPS.damageTexts);
  }

  spawnPos() {
    const angle = this.rng.next() * Math.PI * 2;
    const dist = this.rng.range(620, 780);
    return { x: this.player.x + Math.cos(angle) * dist, y: this.player.y + Math.sin(angle) * dist };
  }

  spawnEnemy(typeId, opts = {}) {
    const stats = scaledEnemyStats(
      typeId, this.minute(),
      this.area.scalingMul * (this.trial.enemyHpMul || 1) * (opts.mul || 1),
    );
    const pos = opts.pos || this.spawnPos();
    const enemy = {
      id: this.nextId(), type: typeId, ...stats,
      maxHp: stats.hp, x: pos.x, y: pos.y, vx: 0, vy: 0,
      shootTimer: this.rng.range(1, 2.5), summonTimer: 5, chargeState: 'chase', chargeTimer: 0, fuseTimer: 0, bossChargeCd: 4,
      hitFlash: 0, orbitHitCd: 0, auraHitCd: 0, reactionCd: 0, phase: 0, seedPhase: this.rng.next() * 10,
      statuses: { burn: 0, wet: 0, hindered: 0, shocked: 0, dazzled: 0, frozen: 0, confused: 0 },
      burnDps: 0, slowMul: 1, stun: 0, dead: false,
    };
    if (this.trial.enemySpeedMul) enemy.speed *= this.trial.enemySpeedMul;
    if (this.enemies.length >= CAPS.enemies) {
      let far = null, farDist = -1;
      for (const e of this.enemies) {
        const d = (e.x - this.player.x) ** 2 + (e.y - this.player.y) ** 2;
        if (d > farDist) { farDist = d; far = e; }
      }
      if (far) { far.x = pos.x; far.y = pos.y; far.type = typeId; return far; }
      return enemy;
    }
    this.enemies.push(enemy);
    return enemy;
  }

  update(dt, input = {}) {
    // Keep the event log bounded; long runs would otherwise grow it without limit.
    if (this.log.length > 400) this.log.splice(0, this.log.length - 200);
    if (this.state !== 'running') return;
    dt = Math.min(dt, 0.05);
    this.time += dt;
    if (this.infinite) this.time = this.time; // night continues past 600 in infinite mode
    const stats = this.playerStats();
    const p = this.player;

    // Timed events
    for (const ev of ELITE_SCHEDULE) {
      if (this.time >= ev.at && !this.elitesSpawned.has(ev.type)) {
        this.elitesSpawned.add(ev.type);
        const e = this.spawnEnemy(ev.type, { pos: this.spawnPos() });
        e.nameKey = ev.nameKey;
        this.journal.add(`elite_${ev.type}`);
        this.log.push(`elite:${ev.type}`);
      }
    }
    if (this.time >= 180 && !this.nextEvent.fog) {
      this.nextEvent.fog = true;
      this.fogTimer = 45;
      this.log.push('fog:start');
    }
    if (this.time >= 360 && !this.nextEvent.meteorRain) {
      this.nextEvent.meteorRain = true;
      this.meteorTimer = 20;
      this.log.push('meteorRain:start');
    }
    this.fogTimer = Math.max(0, this.fogTimer - dt);
    this.meteorTimer = Math.max(0, this.meteorTimer - dt);
    if (this.meteorTimer > 0) {
      this.meteorSpawnTimer -= dt;
      if (this.meteorSpawnTimer <= 0) {
        this.meteorSpawnTimer = 0.8;
        this.hazards.push({ id: this.nextId(), x: p.x + this.rng.range(-320, 320), y: p.y + this.rng.range(-320, 320), radius: 70, timer: 0.9, damage: 18 + this.minute() * 2 });
      }
    }
    if (this.time >= 480 && !this.dawnUsed && this.hasRelic('runeOfDawn')) {
      this.dawnUsed = true;
      const stNow = this.playerStats();
      p.hp = Math.min(stNow.maxHp, p.hp + stNow.maxHp * 0.3);
      p.invuln = Math.max(p.invuln, 2);
      this.log.push('runeDawn');
    }
    if (this.time >= 300 && !this.nextEvent.merchant) {
      this.nextEvent.merchant = true;
      this.drops.push({ id: this.nextId(), kind: 'merchant', x: p.x + 260, y: p.y - 120, radius: 26, life: 9999 });
      this.log.push('merchant:spawn');
    }
    if (this.time >= 420 && !this.nextEvent.blessing && !this.infinite) {
      this.nextEvent.blessing = true;
      this.pendingChoices = BLESSINGS.map((b) => ({ kind: 'blessing', id: b.id }));
      this.state = 'blessing';
      return;
    }
    if (this.time >= this.area.nightLength && !this.bossSpawned && !this.infinite) {
      this.bossSpawned = true;
      this.spawnEnemy('boss', { pos: { x: p.x + 420, y: p.y - 260 } });
      this.log.push('boss:spawn');
    }

    // Spawner (paused in the short final window so the boss reads clearly, still active otherwise)
    const band = spawnBandFor(this.area.id, Math.min(this.time, this.area.nightLength - 1));
    this.spawnTimer -= dt;
    if (this.spawnTimer <= 0 && this.enemies.length < CAPS.enemies) {
      const warmup = this.time < 30;
      const rate = band.rate * (warmup ? 0.6 : 1) * (this.trial.spawnMul || 1) * (this.fogTimer > 0 ? 0.85 : 1);
      this.spawnTimer = 1 / Math.max(0.1, rate);
      let pick = this.rng.pick(band.pool);
      if (warmup && pick !== 'shadow' && pick !== 'bat') pick = this.rng.chance(0.7) ? 'shadow' : 'bat';
      this.spawnEnemy(pick);
    }

    // Ambient xp drops so leveling does not depend only on kills
    this.xpSpawnTimer -= dt;
    if (this.xpSpawnTimer <= 0) {
      this.xpSpawnTimer = this.rng.range(14, 22);
      const ang = this.rng.range(0, Math.PI * 2);
      const dist = this.rng.range(180, 360);
      this.gems.push({ id: this.nextId(), x: p.x + Math.cos(ang) * dist, y: p.y + Math.sin(ang) * dist, value: 5, radius: 10, life: 120 });
    }

    // Ambient mana drops so mana does not depend only on kills
    this.manaSpawnTimer -= dt;
    if (this.manaSpawnTimer <= 0) {
      this.manaSpawnTimer = this.rng.range(24, 40);
      const mang = this.rng.range(0, Math.PI * 2);
      const mdist = this.rng.range(160, 340);
      this.manaBalls.push({ id: this.nextId(), x: p.x + Math.cos(mang) * mdist, y: p.y + Math.sin(mang) * mdist, value: 5, radius: 14, life: 120 });
    }

    // Player movement
    let mx = input.moveX || 0, my = input.moveY || 0;
    const len = Math.hypot(mx, my);
    if (len > 1) { mx /= len; my /= len; }
    p.dashCd = Math.max(0, p.dashCd - dt);
    p.invuln = Math.max(0, p.invuln - dt);
    p.hitInvulnTimer = Math.max(0, p.hitInvulnTimer - dt);
    const wantsDash = input.dash && p.dashCd <= 0 && this.dashAllowed();
    if (wantsDash) {
      p.dashTimer = 0.18;
      if (len > 0.1) { p.dashDirX = mx / len; p.dashDirY = my / len; }
      else { p.dashDirX = Math.cos(p.facedAngle || 0); p.dashDirY = Math.sin(p.facedAngle || 0); }
      if (this.hasRelic('runeOfTides')) this.mana = Math.min(100, this.mana + 4 * RELIC_GRADE_MUL[this.relics.find((r) => r.id === 'runeOfTides').grade]);
      p.dashCd = 6 * p.dashCdMul * (this.hasRelic('dashEcho') ? 1 / (1 + 0.08 * RELIC_GRADE_MUL[this.relics.find((r) => r.id === 'dashEcho').grade]) : 1);
      p.invuln = Math.max(p.invuln, 0.2);
      if (this.hasRelic('dashTrail')) {
        this.zones.push({ id: this.nextId(), kind: 'dashTrail', x: p.x, y: p.y, radius: 54, life: 2.5, tick: 0 });
      }
      this.log.push('dash');
    }
    p.dashTimer = Math.max(0, p.dashTimer - dt);
    const speed = stats.speed * (p.dashTimer > 0 ? 3 : 1);
    if (p.dashTimer > 0 && (p.dashDirX || p.dashDirY)) {
      p.vx = p.dashDirX * speed; p.vy = p.dashDirY * speed;
    } else {
      p.vx = mx * speed; p.vy = my * speed;
    }
    p.x += p.vx * dt; p.y += p.vy * dt;
    if (len > 0.1) p.facedAngle = Math.atan2(my, mx);

    if (stats.regen > 0) p.hp = Math.min(stats.maxHp, p.hp + stats.regen * dt);
    for (const key of ['speed', 'damage', 'regen']) this.buffs[key] = Math.max(0, this.buffs[key] - dt);

    if (input.ultimate && this.mana >= 100) this.releaseUltimate();

    this.rebuildGrid();
    this.updateWeapons(dt, stats);
    this.updateEnemies(dt, stats);
    this.separateEnemies();
    this.processPendingSpawns();
    this.updateProjectiles(dt);
    this.updatePickups(dt, stats);
    this.updateZones(dt, stats);
    this.statusTick += dt;
    if (this.statusTick >= 0.1) {
      this.applyStatusTicks(0.1);
      this.statusTick = 0;
    }
    for (const t of this.texts) t.life -= dt;
    this.texts = this.texts.filter((t) => t.life > 0);

    if (p.hp <= 0 && !this.lost) {
      if (this.hasRelic('phoenixFeather') && !this.phoenixUsed) {
        this.phoenixUsed = true;
        p.hp = stats.maxHp * 0.5;
        p.invuln = 2;
        this.log.push('phoenix');
      } else {
        this.lost = true;
        this.deathCause = this.lastDamageBy || 'unknown';
        this.state = 'lost';
        this.log.push('lost');
      }
    }
  }

  dashAllowed() {
    return !(this.meta && this.meta.settings && this.meta.settings.dashEnabled === false);
  }

  hasRelic(id) { return this.relics.some((r) => r.id === id); }

  rebuildGrid() {
    this.grid = new Map();
    const cell = 100;
    for (const e of this.enemies) {
      if (e.dead) continue;
      const key = `${Math.floor(e.x / cell)},${Math.floor(e.y / cell)}`;
      if (!this.grid.has(key)) this.grid.set(key, []);
      this.grid.get(key).push(e);
    }
  }

  gridCellsIn(x, y, radius) {
    const cell = 100;
    const out = [];
    const x0 = Math.floor((x - radius) / cell), x1 = Math.floor((x + radius) / cell);
    const y0 = Math.floor((y - radius) / cell), y1 = Math.floor((y + radius) / cell);
    for (let cx = x0; cx <= x1; cx++) {
      for (let cy = y0; cy <= y1; cy++) {
        const bucket = this.grid.get(`${cx},${cy}`);
        if (bucket) out.push(...bucket);
      }
    }
    return out;
  }

  nearestEnemy(x, y, maxDist = Infinity) {
    if (this.grid && Number.isFinite(maxDist)) {
      let best = null;
      let bestDist = maxDist * maxDist;
      for (const e of this.gridCellsIn(x, y, maxDist)) {
        if (e.dead) continue;
        const d = (e.x - x) ** 2 + (e.y - y) ** 2;
        if (d < bestDist) { bestDist = d; best = e; }
      }
      return best;
    }
    let best = null, bestDist = maxDist * maxDist;
    for (const e of this.enemies) {
      if (e.dead) continue;
      const d = (e.x - x) ** 2 + (e.y - y) ** 2;
      if (d < bestDist) { bestDist = d; best = e; }
    }
    return best;
  }

  enemiesWithin(x, y, radius) {
    const out = [];
    const r2 = radius * radius;
    const source = this.grid ? this.gridCellsIn(x, y, radius) : this.enemies;
    for (const e of source) {
      if (e.dead) continue;
      if ((e.x - x) ** 2 + (e.y - y) ** 2 <= r2) out.push(e);
    }
    return out;
  }

  weaponStats(owned, stats) {
    const base = weaponLevelStats(owned.id, owned.level);
    const mods = owned.mods || {};
    let damage = base.damage * stats.damageMul * (1 + 0.15 * (mods.damage || 0));
    let count = base.count + (mods.extra || 0);
    let cooldown = base.cooldown * stats.cooldownMul * Math.max(0.4, 1 - 0.1 * (mods.rapid || 0));
    let area = base.area * stats.areaMul * (1 + 0.12 * (mods.area || 0));
    let radius = (base.radius || 0) * stats.areaMul * (1 + 0.12 * (mods.area || 0));
    const pierce = base.pierce === 99 ? 99 : base.pierce + (mods.pierce || 0);
    if (base.form === 'projectile') {
      count = resolveStat('projectileCount', count + stats.projectileAdd, 0, 1);
    }
    if (owned.evolved) {
      const evo = EVOLUTIONS[owned.id] || {};
      damage *= evo.damageMul || 1;
      cooldown *= evo.cooldownMul || 1;
      area *= evo.areaMul || 1;
      count += evo.countAdd || 0;
      radius *= evo.areaMul || 1;
    }
    const element = owned.fusedElement || base.element;
    return { ...base, element, damage, count: Math.round(count), cooldown, area, radius, pierce, bounce: mods.bounce || 0 };
  }

  updateWeapons(dt, stats) {
    const p = this.player;
    for (const owned of this.weapons) {
      const w = this.weaponStats(owned, stats);
      owned.timer -= dt;
      if (w.form === 'projectile') {
        if (owned.timer <= 0) {
          owned.timer = w.cooldown;
          const target = this.nearestEnemy(p.x, p.y, 900);
          if (target && this.projectiles.length < CAPS.projectiles) {
            const baseAngle = Math.atan2(target.y - p.y, target.x - p.x);
            for (let i = 0; i < w.count; i++) {
              const spread = (i - (w.count - 1) / 2) * 0.14;
              const angle = baseAngle + spread;
              this.projectiles.push({
                id: this.nextId(), kind: 'bolt', x: p.x, y: p.y,
                vx: Math.cos(angle) * w.speed, vy: Math.sin(angle) * w.speed,
                damage: w.damage, pierce: w.pierce, element: w.element,
                life: w.life * stats.durationMul, radius: 7 * w.area, hitIds: new Set(), bounce: w.bounce || 0,
                weaponLevel: owned.level,
              });
            }
          }
        }
      } else if (w.form === 'orbit') {
        owned.orbitAngle = (owned.orbitAngle || 0) + (w.orbitSpeed || 2.4) * dt * stats.durationMul;
        for (let i = 0; i < w.count; i++) {
          const a = owned.orbitAngle + (i * Math.PI * 2) / w.count;
          const ox = p.x + Math.cos(a) * w.orbitRadius * stats.areaMul;
          const oy = p.y + Math.sin(a) * w.orbitRadius * stats.areaMul;
          for (const e of this.enemiesWithin(ox, oy, 26 * w.area)) {
            if (e.orbitHitCd > 0) continue;
            e.orbitHitCd = 0.45;
            this.damageEnemy(e, w.damage, w.element, stats);
          }
        }
        owned.orbPoints = Array.from({ length: w.count }, (_, i) => {
          const a = owned.orbitAngle + (i * Math.PI * 2) / w.count;
          return { x: p.x + Math.cos(a) * w.orbitRadius * stats.areaMul, y: p.y + Math.sin(a) * w.orbitRadius * stats.areaMul };
        });
      } else if (w.form === 'chain') {
        if (owned.timer <= 0) {
          owned.timer = w.cooldown;
          let current = this.nearestEnemy(p.x, p.y, w.range * stats.areaMul);
          const jumps = resolveStat('chainJumps', w.jumps, 0, 1);
          const hit = new Set();
          const chainPoints = [{ x: p.x, y: p.y }];
          let dmg = w.damage;
          while (current && hit.size <= jumps) {
            hit.add(current.id);
            this.damageEnemy(current, dmg, w.element, stats);
            chainPoints.push({ x: current.x, y: current.y });
            dmg *= 0.75;
            const from = current;
            current = this.enemies
              .filter((e) => !e.dead && !hit.has(e.id))
              .map((e) => ({ e, d: (e.x - from.x) ** 2 + (e.y - from.y) ** 2 }))
              .sort((a, b) => a.d - b.d)
              .find((c) => c.d < 240 * 240)?.e || null;
          }
          if (chainPoints.length > 1) this.chainFx.push({ points: chainPoints, life: 0.18, element: w.element });
        }
      } else if (w.form === 'aura') {
        if (owned.timer <= 0) {
          owned.timer = w.cooldown;
          const radius = w.radius * stats.areaMul;
          for (const e of this.enemiesWithin(p.x, p.y, radius)) {
            this.damageEnemy(e, w.damage, w.element, stats);
          }
          if (owned.evolved && EVOLUTIONS[owned.id]?.healOnTick) {
            p.hp = Math.min(stats.maxHp, p.hp + w.damage * EVOLUTIONS[owned.id].healOnTick);
          }
          this.zones.push({ id: this.nextId(), kind: 'aura', x: p.x, y: p.y, radius, life: w.cooldown, tick: 0, element: w.element });
        }
      } else if (w.form === 'mine') {
        if (owned.timer <= 0) {
          owned.timer = w.cooldown;
          this.mines.push({
            id: this.nextId(), x: p.x, y: p.y, damage: w.damage, element: w.element,
            radius: w.radius * stats.areaMul, trigger: w.trigger * stats.areaMul,
            life: w.life * stats.durationMul, evolved: owned.evolved,
          });
          if (this.mines.length > CAPS.mines) this.mines.shift();
        }
      } else if (w.form === 'mortar') {
        if (owned.timer <= 0) {
          owned.timer = w.cooldown;
          const target = this.nearestEnemy(p.x, p.y, 900);
          if (target && this.projectiles.length < CAPS.projectiles) {
            const dist = Math.hypot(target.x - p.x, target.y - p.y) || 1;
            const baseAngle = Math.atan2(target.y - p.y, target.x - p.x);
            for (let i = 0; i < w.count; i++) {
              const angle = baseAngle + (i - (w.count - 1) / 2) * 0.12;
              const travel = Math.min(Math.max(dist / w.speed, 0.3), w.life * stats.durationMul);
              this.projectiles.push({
                id: this.nextId(), kind: 'mortar', x: p.x, y: p.y,
                vx: Math.cos(angle) * w.speed, vy: Math.sin(angle) * w.speed,
                damage: w.damage, pierce: 0, element: w.element,
                life: travel, radius: 10, hitIds: new Set(), bounce: 0,
                explodeRadius: w.radius, weaponLevel: owned.level,
              });
            }
          }
        }
      } else if (w.form === 'boomerang') {
        if (owned.timer <= 0) {
          owned.timer = w.cooldown;
          const target = this.nearestEnemy(p.x, p.y, 900);
          if (target && this.projectiles.length < CAPS.projectiles) {
            const baseAngle = Math.atan2(target.y - p.y, target.x - p.x);
            for (let i = 0; i < w.count; i++) {
              const angle = baseAngle + (i - (w.count - 1) / 2) * 0.16;
              const spd = w.speed;
              this.projectiles.push({
                id: this.nextId(), kind: 'boomerang', x: p.x, y: p.y,
                vx: Math.cos(angle) * spd, vy: Math.sin(angle) * spd,
                damage: w.damage, pierce: 99, element: w.element,
                life: w.life * stats.durationMul, maxLife: w.life * stats.durationMul,
                radius: 9 * w.area, hitIds: new Set(), bounce: 0,
                weaponLevel: owned.level,
              });
            }
          }
        }
      }
    }
    // Mine triggers
    for (const mine of [...this.mines]) {
      mine.life -= dt;
      const hits = this.enemiesWithin(mine.x, mine.y, mine.trigger);
      if (hits.length > 0 || mine.life <= 0) {
        this.mines = this.mines.filter((m) => m !== mine);
        if (hits.length > 0) {
          this.explosions.push({ x: mine.x, y: mine.y, radius: mine.radius, life: 0.3, maxLife: 0.3, element: mine.element });
          this.log.push('explode');
          for (const e of this.enemiesWithin(mine.x, mine.y, mine.radius)) {
            this.damageEnemy(e, mine.damage, mine.element, stats);
          }
          if (mine.evolved && EVOLUTIONS.runeMine.chainExplode) {
            for (const other of [...this.mines]) {
              if (Math.hypot(other.x - mine.x, other.y - mine.y) < 190) {
                this.mines = this.mines.filter((m) => m !== other);
                for (const e of this.enemiesWithin(other.x, other.y, other.radius)) {
                  this.damageEnemy(e, other.damage, other.element, stats);
                }
              }
            }
          }
        }
      }
    }
  }

  updateEnemies(dt, stats) {
    const p = this.player;
    for (const e of this.enemies) {
      if (e.dead) continue;
      e.hitFlash = Math.max(0, e.hitFlash - dt * 6);
      e.orbitHitCd = Math.max(0, e.orbitHitCd - dt);
      e.reactionCd = Math.max(0, e.reactionCd - dt);
      const locked = e.statuses.shocked > 0 || e.statuses.frozen > 0 || e.statuses.confused > 0;
      const dx = p.x - e.x, dy = p.y - e.y;
      const dist = Math.hypot(dx, dy) || 1;
      const ux = dx / dist, uy = dy / dist;
      let speedMul = 1;
      if (e.statuses.hindered > 0) speedMul *= 0.65;
      if (e.statuses.dazzled > 0) speedMul *= 0.8;
      if (e.statuses.wet > 0) speedMul *= 0.9;
      if (!locked) {
        if (e.behavior === 'weave') {
          const perp = Math.sin(this.time * 5 + e.seedPhase) * 1.5;
          const surge = 1 + Math.sin(this.time * 2.2 + e.seedPhase) * 0.25;
          e.x += (ux - uy * perp) * e.speed * surge * speedMul * dt;
          e.y += (uy + ux * perp) * e.speed * surge * speedMul * dt;
        } else if (e.behavior === 'zigzag') {
          const perp = Math.sin(this.time * 3 + e.seedPhase) * 0.8;
          e.x += (ux - uy * perp) * e.speed * speedMul * dt;
          e.y += (uy + ux * perp) * e.speed * speedMul * dt;
        } else if (e.behavior === 'ranged') {
          const want = e.range || 300;
          if (dist > want + 30) { e.x += ux * e.speed * speedMul * dt; e.y += uy * e.speed * speedMul * dt; }
          else if (dist < want - 60) { e.x -= ux * e.speed * 0.7 * dt; e.y -= uy * e.speed * 0.7 * dt; }
          e.shootTimer -= dt;
          if (e.shootTimer <= 0 && dist < 560 && this.enemyBullets.length < CAPS.enemyBullets) {
            e.shootTimer = (e.shootCd || 3) * (e.statuses.dazzled > 0 ? 1.6 : 1) * (this.fogTimer > 0 ? 0.8 : 1);
            this.enemyBullets.push({
              id: this.nextId(), x: e.x, y: e.y, vx: ux * 190, vy: uy * 190,
              damage: e.damage, radius: 8, life: 4, poison: e.type === 'spitter',
            });
          }
          if (e.summonEvery) {
            e.summonTimer -= dt;
            if (e.summonTimer <= 0 && this.enemies.length < CAPS.enemies) {
              e.summonTimer = e.summonEvery;
              this.spawnEnemy('shadow', { pos: { x: e.x + this.rng.range(-70, 70), y: e.y + this.rng.range(-70, 70) } });
            }
          }
        } else if (e.behavior === 'charger') {
          e.chargeTimer -= dt;
          if (e.chargeState === 'chase') {
            e.x += ux * e.speed * speedMul * dt; e.y += uy * e.speed * speedMul * dt;
            if (dist < 320 && e.chargeTimer <= 0) { e.chargeState = 'windup'; e.chargeTimer = 0.7; }
          } else if (e.chargeState === 'windup') {
            e.chargeDir = { x: ux, y: uy };
            if (e.chargeTimer <= 0) { e.chargeState = 'charging'; e.chargeTimer = 0.65; }
          } else if (e.chargeState === 'charging') {
            e.x += e.chargeDir.x * e.speed * 3.4 * dt;
            e.y += e.chargeDir.y * e.speed * 3.4 * dt;
            if (e.chargeTimer <= 0) { e.chargeState = 'rest'; e.chargeTimer = 2.2; }
          } else if (e.chargeTimer <= 0) { e.chargeState = 'chase'; }
        } else if (e.behavior === 'boss') {
          const phase = bossPhase(e);
          e.phase = phase;
          if (phase >= 2) {
            e.bossChargeCd -= dt;
            e.chargeTimer -= dt;
            if (e.chargeState === 'chase') {
              e.x += ux * e.speed * speedMul * dt;
              e.y += uy * e.speed * speedMul * dt;
              if (e.bossChargeCd <= 0 && dist < 520) { e.chargeState = 'windup'; e.chargeTimer = 0.8; }
            } else if (e.chargeState === 'windup') {
              e.chargeDir = { x: ux, y: uy };
              if (e.chargeTimer <= 0) { e.chargeState = 'charging'; e.chargeTimer = 0.55; }
            } else if (e.chargeState === 'charging') {
              e.x += e.chargeDir.x * e.speed * 5 * dt;
              e.y += e.chargeDir.y * e.speed * 5 * dt;
              if (e.chargeTimer <= 0) { e.chargeState = 'rest'; e.chargeTimer = 1.2; e.bossChargeCd = 5; }
            } else if (e.chargeTimer <= 0) {
              e.chargeState = 'chase';
            }
          } else {
            e.x += ux * e.speed * speedMul * dt;
            e.y += uy * e.speed * speedMul * dt;
          }
          e.bossTimer = (e.bossTimer || 2) - dt;
          if (e.bossTimer <= 0) {
            e.bossTimer = phase === 3 ? 2.2 : 3.2;
            const n = phase === 1 ? 10 : 14;
            for (let i = 0; i < n && this.enemyBullets.length < CAPS.enemyBullets; i++) {
              const a = (i / n) * Math.PI * 2 + this.time;
              this.enemyBullets.push({
                id: this.nextId(), x: e.x, y: e.y,
                vx: Math.cos(a) * 150, vy: Math.sin(a) * 150,
                damage: e.damage * 0.6, radius: 9, life: 5,
              });
            }
            if (phase >= 2) {
              for (let i = 0; i < 3; i++) {
                this.hazards.push({
                  id: this.nextId(), x: p.x + this.rng.range(-220, 220), y: p.y + this.rng.range(-220, 220),
                  radius: 70, timer: 0.9, damage: e.damage,
                });
              }
            }
            if (phase === 1 && this.enemies.length < CAPS.enemies - 10) {
              this.spawnEnemy('shadow', { pos: { x: e.x + 90, y: e.y } });
              this.spawnEnemy('shadow', { pos: { x: e.x - 90, y: e.y } });
            }
          }
        } else if (e.type === 'bomber') {
          if (dist < 85) {
            e.fuseTimer += dt;
            e.x += ux * e.speed * 0.15 * dt;
            e.y += uy * e.speed * 0.15 * dt;
            if (e.fuseTimer >= 0.7 && !e.dead) {
              const boomRadius = 130;
              if (p.invuln <= 0 && dist < boomRadius + p.radius) {
                const dmg = damageAfterArmor(e.damage, stats.armor);
                this.lastDamageBy = 'enemy';
                p.hp -= dmg;
                this.addText(p.x, p.y - 26, dmg, '#ff7a7a');
              }
              for (const other of this.enemiesWithin(e.x, e.y, boomRadius)) {
                if (other.id !== e.id) this.damageEnemy(other, 45, 'fire', stats, true);
              }
              this.explosions.push({ x: e.x, y: e.y, radius: boomRadius, life: 0.3, maxLife: 0.3, element: 'fire' });
              this.log.push('bomber:explode');
              this.killEnemy(e, stats);
            }
          } else {
            e.fuseTimer = Math.max(0, e.fuseTimer - dt * 2);
            e.x += ux * e.speed * speedMul * dt;
            e.y += uy * e.speed * speedMul * dt;
          }
        } else {
          e.x += ux * e.speed * speedMul * dt;
          e.y += uy * e.speed * speedMul * dt;
        }
      }
      // Contact damage with i-frames
      if (!e.dead && dist < e.radius + p.radius && p.invuln <= 0 && p.hitInvulnTimer <= 0) {
        const dmg = damageAfterArmor(e.damage, stats.armor);
        this.lastDamageBy = 'enemy';
        p.hp -= dmg;
        this.addText(p.x, p.y - 26, dmg, '#ff7a7a');
        p.hitInvulnTimer = this.character.mods.hitInvuln || 0.35;
        if (this.hasRelic('thornWard')) {
          const gradeMul = RELIC_GRADE_MUL[this.relics.find((r) => r.id === 'thornWard').grade];
          this.damageEnemy(e, 20 * gradeMul, 'light', stats, true);
        }
        if (this.hasRelic('frostWard')) {
          const frostMul = RELIC_GRADE_MUL[this.relics.find((r) => r.id === 'frostWard').grade];
          for (const near of this.enemiesWithin(p.x, p.y, 220)) {
            near.statuses.hindered = Math.max(near.statuses.hindered, 1.5 * frostMul);
          }
        }
        if (this.hasRelic('secondWind') && p.hp <= stats.maxHp * 0.25 && !this.secondWindUsed) {
          this.secondWindUsed = true;
          p.hp = Math.min(stats.maxHp, p.hp + stats.maxHp * 0.3);
          p.invuln = 1.2;
          this.log.push('secondWind');
        }
      }
    }
    this.enemies = this.enemies.filter((e) => !e.dead);

    // Enemy bullets
    for (const b of this.enemyBullets) {
      b.x += b.vx * dt; b.y += b.vy * dt; b.life -= dt;
      if (p.invuln <= 0 && Math.hypot(b.x - p.x, b.y - p.y) < b.radius + p.radius) {
        b.life = 0;
        this.lastDamageBy = 'bullet';
        p.hp -= damageAfterArmor(b.damage, stats.armor);
        this.addText(p.x, p.y - 26, b.damage, '#ff7a7a');
      }
    }
    for (const b of this.enemyBullets) {
      if (b.life <= 0 && b.poison) {
        this.zones.push({ id: this.nextId(), kind: 'poison', x: b.x, y: b.y, radius: 46, life: 3, tick: 0 });
      }
    }
    this.enemyBullets = this.enemyBullets.filter((b) => b.life > 0);

    // Boss meteor hazards
    for (const hz of this.hazards) {
      hz.timer -= dt;
      if (hz.timer <= 0 && !hz.done) {
        hz.done = true;
        if (p.invuln <= 0 && Math.hypot(hz.x - p.x, hz.y - p.y) < hz.radius) {
          this.lastDamageBy = 'meteor';
          p.hp -= damageAfterArmor(hz.damage, stats.armor);
        }
        for (const e of this.enemiesWithin(hz.x, hz.y, hz.radius)) {
          if (e.type !== 'boss') this.damageEnemy(e, hz.damage * 2, 'fire', stats, true);
        }
      }
    }
    this.hazards = this.hazards.filter((hz) => hz.timer > -0.4);
  }

  applyStatusTicks(dt) {
    const stats = this.playerStats();
    for (const e of this.enemies) {
      if (e.dead) continue;
      for (const key of Object.keys(e.statuses)) {
        e.statuses[key] = Math.max(0, e.statuses[key] - dt);
      }
      if (e.statuses.burn > 0) {
        e.hp -= e.burnDps * dt;
        if (e.hp <= 0) this.killEnemy(e, stats);
      }
    }
    this.enemies = this.enemies.filter((e) => !e.dead);
  }

  damageEnemy(enemy, amount, element, stats, fromReaction = false) {
    if (!enemy || enemy.dead) return 0;
    const st = stats || this.playerStats();
    let dmg = amount;
    const isCrit = this.rng.chance(st.critChance);
    if (isCrit) dmg *= (st.critDamage || 1.8);
    if (element === 'lightning' && enemy.statuses.dazzled > 0) dmg *= 1.5;
    if (enemy.armor) dmg = Math.max(1, dmg - enemy.armor);
    enemy.hp -= dmg;
    enemy.hitFlash = 1;
    this.addText(enemy.x, enemy.y - enemy.radius - 6, dmg, isCrit ? '#ffd84d' : '#ffffff');
    if (st.lifesteal > 0) {
      this.player.hp = Math.min(st.maxHp, this.player.hp + dmg * st.lifesteal);
    }
    if (!fromReaction && enemy.reactionCd <= 0) {
      this.tryReaction(enemy, element, dmg, st);
    }
    this.applyElementStatus(enemy, element, amount);
    if (enemy.hp <= 0) this.killEnemy(enemy, st);
    return dmg;
  }

  applyElementStatus(enemy, element) {
    const status = ELEMENT_STATUS[element];
    if (!status) return;
    const active = Object.entries(enemy.statuses).filter(([, v]) => v > 0).map(([k]) => k);
    if (active.length >= 3 && enemy.statuses[status] <= 0) {
      const oldest = active.sort((a, b) => enemy.statuses[a] - enemy.statuses[b])[0];
      enemy.statuses[oldest] = 0;
    }
    const durations = { burn: 3, wet: 4, hindered: 2, knocked: 0.2, shocked: 0.5, dazzled: 3, frozen: 1.6, confused: 1 };
    enemy.statuses[status] = Math.max(enemy.statuses[status] || 0, durations[status] || 2);
    if (status === 'burn') enemy.burnDps = Math.max(enemy.burnDps, 4 + this.level * 0.6);
    if (status === 'knocked') {
      const a = Math.atan2(enemy.y - this.player.y, enemy.x - this.player.x);
      enemy.x += Math.cos(a) * 14;
      enemy.y += Math.sin(a) * 14;
    }
  }

  tryReaction(enemy, element, dmg, stats) {
    const s = enemy.statuses;
    const fire = (dmg2, el, target) => this.damageEnemy(target, dmg2, el, stats, true);
    let reacted = false;
    if (element === 'lightning' && s.wet > 0) {
      const near = this.enemiesWithin(enemy.x, enemy.y, 240).filter((e) => !e.dead && e.statuses.wet > 0).slice(0, 3);
      for (const t of near) fire(dmg * 0.5, 'storm', t);
      reacted = true;
    } else if (element === 'earth' && s.frozen > 0) {
      s.frozen = 0;
      fire(dmg * 2.2, 'earth', enemy);
      reacted = true;
    } else if (element === 'fire' && s.wet > 0) {
      s.confused = 1;
      reacted = true;
    } else if (element === 'wind' && s.burn > 0) {
      const near = this.enemiesWithin(enemy.x, enemy.y, 200).filter((e) => !e.dead && e.id !== enemy.id).slice(0, 2);
      for (const t of near) { t.statuses.burn = 3; t.burnDps = enemy.burnDps; }
      reacted = true;
    } else if (element === 'lightning' && s.dazzled > 0) {
      reacted = true; // damage bonus already applied in damageEnemy
    } else if (element === 'light' && s.hindered > 0) {
      s.shocked = 0.5; // crystalize: brief stop
      reacted = true;
    }
    if (reacted) {
      enemy.reactionCd = 0.5;
      this.log.push(`reaction:${element}`);
    }
  }

  killEnemy(enemy, stats) {
    if (enemy.dead) return;
    enemy.dead = true;
    this.kills++;
    const st = stats || this.playerStats();
    void st;
    const xpValue = enemy.xp || 0;
    if (xpValue > 0) this.dropGems(enemy.x, enemy.y, xpValue);
    const greedMul = this.hasRelic('greedSigil') ? RELIC_GRADE_MUL[this.relics.find((r) => r.id === 'greedSigil').grade] : 0;
    if (this.rng.chance(0.08 * (1 + 0.5 * greedMul) * (st.coinMul || 1))) this.runCoins += 1;
    if (this.hasRelic('manaHarvest') && this.rng.chance(0.1 * RELIC_GRADE_MUL[this.relics.find((r) => r.id === 'manaHarvest').grade])) {
      this.mana = Math.min(100, this.mana + 2);
    }
    if (this.hasRelic('soulSiphon') && this.player.hp > 0) {
      const siphonMul = RELIC_GRADE_MUL[this.relics.find((r) => r.id === 'soulSiphon').grade];
      this.player.hp = Math.min(st.maxHp, this.player.hp + 1 * siphonMul);
    }
    if (enemy.type === 'splitter') {
      if (!this.pendingSpawns) this.pendingSpawns = [];
      this.pendingSpawns.push({ type: 'shadow', x: enemy.x - 24, y: enemy.y, mul: 0.6 });
      this.pendingSpawns.push({ type: 'shadow', x: enemy.x + 24, y: enemy.y, mul: 0.6 });
    }
    if (this.rng.chance(0.02)) {
      this.drops.push({ id: this.nextId(), kind: 'meat', x: enemy.x, y: enemy.y, radius: 18, life: 30 });
    }
    if (this.rng.chance(0.008)) {
      this.drops.push({ id: this.nextId(), kind: this.rng.chance(0.5) ? 'magnet' : 'bomb', x: enemy.x, y: enemy.y, radius: 18, life: 30 });
    }
    if (this.hasRelic('killExplode') && this.rng.chance(0.08)) {
      const mul = RELIC_GRADE_MUL[this.relics.find((r) => r.id === 'killExplode').grade];
      for (const e of this.enemiesWithin(enemy.x, enemy.y, 90)) {
        if (!e.dead && e.id !== enemy.id) this.damageEnemy(e, 25 * mul, 'fire', this.playerStats(), true);
      }
    }
    if (this.hasRelic('runeOfEmbers') && this.kills % 25 === 0) {
      const mul = RELIC_GRADE_MUL[this.relics.find((r) => r.id === 'runeOfEmbers').grade];
      for (const e of this.enemiesWithin(this.player.x, this.player.y, 220)) {
        this.damageEnemy(e, 40 * mul, 'fire', this.playerStats(), true);
      }
      this.log.push('runeEmbers');
    }
    if (enemy.elite) {
      this.explosions.push({ x: enemy.x, y: enemy.y, radius: 90, life: 0.35, maxLife: 0.35, element: 'fire' });
      this.manaBalls.push({ id: this.nextId(), x: enemy.x, y: enemy.y, value: 25, radius: 16, life: 60 });
      this.drops.push({ id: this.nextId(), kind: 'chest', x: enemy.x, y: enemy.y, radius: 26, life: 9999 });
      this.journal.add(`elite_${enemy.type}_kill`);
    }
    if (enemy.type === 'boss') {
      this.explosions.push({ x: enemy.x, y: enemy.y, radius: 170, life: 0.5, maxLife: 0.5, element: 'fire' });
      this.bossDefeated = true;
      this.manaBalls.push({ id: this.nextId(), x: enemy.x, y: enemy.y, value: 50, radius: 18, life: 9999 });
      this.drops.push({ id: this.nextId(), kind: 'chest', bossChest: true, x: enemy.x + 40, y: enemy.y, radius: 28, life: 9999 });
      this.journal.add('boss_kill');
      if (!this.infinite && !this.finalWaveSpawned) {
        this.finalWaveSpawned = true;
        for (let i = 0; i < this.area.finalWaveCount; i++) {
          this.spawnEnemy(this.rng.pick(['shadow', 'bat', 'golem', 'charger']), { mul: 1.2 });
        }
        this.log.push('finalWave:spawn');
      }
    }
    if (this.kills % 100 === 0) {
      this.manaBalls.push({ id: this.nextId(), x: enemy.x, y: enemy.y, value: 5, radius: 14, life: 45 });
    }
    if (this.kills - this.chestKillsMark >= this.area.chestKillEvery) {
      this.chestKillsMark = this.kills;
      this.drops.push({ id: this.nextId(), kind: 'treasure', x: enemy.x + this.rng.range(-60, 60), y: enemy.y + this.rng.range(-60, 60), radius: 24, life: 9999 });
      this.log.push('treasure:spawn');
    }
    // Win check: boss down and final wave cleared
    if (this.bossDefeated && this.finalWaveSpawned && this.enemies.filter((e) => !e.dead).length === 0 && !this.infinite && !this.won) {
      this.won = true;
      this.state = 'won';
      this.log.push('won');
    }
  }

  dropGems(x, y, total) {
    let rest = total;
    const sizes = [25, 5, 1];
    for (const size of sizes) {
      while (rest >= size) {
        this.gems.push({ id: this.nextId(), x: x + this.rng.range(-14, 14), y: y + this.rng.range(-14, 14), value: size, radius: 10, life: 90 });
        rest -= size;
      }
    }
  }

  separateEnemies() {
    if (!this.grid) return;
    for (const bucket of this.grid.values()) {
      for (let i = 0; i < bucket.length; i++) {
        for (let j = i + 1; j < bucket.length; j++) {
          const a = bucket[i];
          const b = bucket[j];
          if (a.dead || b.dead || a.behavior === 'weave' || b.behavior === 'weave') continue;
          const dx = b.x - a.x;
          const dy = b.y - a.y;
          const minDist = a.radius + b.radius;
          const d2 = dx * dx + dy * dy;
          if (d2 > 0.01 && d2 < minDist * minDist) {
            const d = Math.sqrt(d2);
            const push = (minDist - d) * 0.25;
            const ux = dx / d;
            const uy = dy / d;
            a.x -= ux * push;
            a.y -= uy * push;
            b.x += ux * push;
            b.y += uy * push;
          }
        }
      }
    }
  }

  processPendingSpawns() {
    if (!this.pendingSpawns || this.pendingSpawns.length === 0) return;
    const pending = this.pendingSpawns;
    this.pendingSpawns = [];
    for (const p of pending) {
      if (this.enemies.length >= CAPS.enemies) break;
      this.spawnEnemy(p.type, { pos: { x: p.x, y: p.y }, mul: p.mul });
    }
  }

  updateProjectiles(dt) {
    const stats = this.playerStats();
    for (const f of this.chainFx) f.life -= dt;
    this.chainFx = this.chainFx.filter((f) => f.life > 0);
    for (const f of this.explosions) f.life -= dt;
    this.explosions = this.explosions.filter((f) => f.life > 0);
    for (const pr of this.projectiles) {
      pr.x += pr.vx * dt; pr.y += pr.vy * dt; pr.life -= dt;
      if (pr.kind === 'boomerang' && pr.life <= (pr.maxLife || pr.life) * 0.5) {
        const dxB = this.player.x - pr.x;
        const dyB = this.player.y - pr.y;
        const dB = Math.hypot(dxB, dyB) || 1;
        const spdB = Math.hypot(pr.vx, pr.vy) || 520;
        pr.vx = (dxB / dB) * spdB;
        pr.vy = (dyB / dB) * spdB;
        if (dB < 26) pr.life = 0;
      }
      if (pr.kind === 'mortar') {
        if (pr.life <= 0) {
          for (const e of this.enemiesWithin(pr.x, pr.y, pr.explodeRadius || 80)) {
            this.damageEnemy(e, pr.damage, pr.element, stats);
          }
          this.addText(pr.x, pr.y - 20, pr.damage, '#ffb35e');
          this.explosions.push({ x: pr.x, y: pr.y, radius: pr.explodeRadius || 80, life: 0.3, maxLife: 0.3, element: pr.element });
          this.log.push('explode');
        }
        continue;
      }
      for (const e of this.enemies) {
        if (e.dead || pr.hitIds.has(e.id)) continue;
        if (Math.hypot(e.x - pr.x, e.y - pr.y) < e.radius + pr.radius) {
          pr.hitIds.add(e.id);
          this.damageEnemy(e, pr.damage, pr.element, stats);
          if (pr.hitIds.size > pr.pierce) {
            if (pr.bounce > 0) {
              let target = null;
              let best = 320 * 320;
              for (const cand of this.enemies) {
                if (cand.dead || pr.hitIds.has(cand.id)) continue;
                const dd = (cand.x - pr.x) ** 2 + (cand.y - pr.y) ** 2;
                if (dd < best) { best = dd; target = cand; }
              }
              if (target) {
                const ang = Math.atan2(target.y - pr.y, target.x - pr.x);
                const spd = Math.hypot(pr.vx, pr.vy);
                pr.vx = Math.cos(ang) * spd;
                pr.vy = Math.sin(ang) * spd;
                pr.bounce -= 1;
                pr.pierce = pr.hitIds.size;
                pr.life = Math.max(pr.life, 0.6);
              } else {
                pr.life = 0;
              }
            } else {
              pr.life = 0;
            }
          }
          break;
        }
      }
    }
    this.projectiles = this.projectiles.filter((pr) => pr.life > 0).slice(-CAPS.projectiles);
    this.enemies = this.enemies.filter((e) => !e.dead);
  }

  updateZones(dt, stats) {
    for (const z of this.zones) {
      z.life -= dt;
      z.tick = (z.tick || 0) - dt;
      if (z.kind === 'poison' && z.tick <= 0) {
        z.tick = 0.5;
        const pNow = this.player;
        if (pNow.invuln <= 0 && Math.hypot(pNow.x - z.x, pNow.y - z.y) < z.radius + pNow.radius) {
          const dmgTick = damageAfterArmor(6, stats.armor);
          pNow.hp -= dmgTick;
          this.addText(pNow.x, pNow.y - 26, dmgTick, '#9fe388');
        }
      }
      if (z.kind === 'dashTrail' && z.tick <= 0) {
        z.tick = 0.5;
        for (const e of this.enemiesWithin(z.x, z.y, z.radius)) {
          this.damageEnemy(e, 18, 'fire', stats, true);
        }
      }
    }
    this.zones = this.zones.filter((z) => z.life > 0);
  }

  updatePickups(dt, stats) {
    const p = this.player;
    // gems with merging and magnet
    for (const g of this.gems) {
      g.life -= dt;
      const dx = p.x - g.x, dy = p.y - g.y;
      const dist = Math.hypot(dx, dy);
      if (dist < stats.magnet) {
        const pull = 420 * dt;
        g.x += (dx / (dist || 1)) * pull;
        g.y += (dy / (dist || 1)) * pull;
      }
      if (dist < p.radius + g.radius + 6) {
        g.life = 0;
        this.gainXp(g.value);
        if (this.state !== 'running') return;
      }
    }
    this.gems = this.gems.filter((g) => g.life > 0);
    this.mergeGems();

    for (const m of this.manaBalls) {
      m.life -= dt;
      const dist = Math.hypot(m.x - p.x, m.y - p.y);
      if (dist < p.radius + m.radius + 10) {
        m.life = 0;
        this.mana = Math.min(100, this.mana + m.value);
        this.conditions.manaBallsTotal += m.value;
        this.syncConditions();
      }
    }
    this.manaBalls = this.manaBalls.filter((m) => m.life > 0);

    for (const d of this.drops) {
      if (d.kind === 'merchant') continue;
      const dist = Math.hypot(d.x - p.x, d.y - p.y);
      if (dist > p.radius + d.radius) continue;
      if (d.kind === 'meat') {
        d.life = 0;
        p.hp = Math.min(stats.maxHp, p.hp + 25);
      } else if (d.kind === 'coin') {
        d.life = 0; this.runCoins += 3;
      } else if (d.kind === 'magnet') {
        d.life = 0;
        for (const g of this.gems) { g.x = p.x + this.rng.range(-30, 30); g.y = p.y + this.rng.range(-30, 30); }
      } else if (d.kind === 'bomb') {
        d.life = 0;
        for (const e of [...this.enemies]) this.damageEnemy(e, 150, 'light', stats, true);
      } else if (d.kind === 'chest' || d.kind === 'treasure') {
        d.life = 0;
        this.drops = this.drops.filter((x) => x.life > 0);
        this.openRelicSheet(d);
        return;
      }
    }
    this.drops = this.drops.filter((d) => d.life > 0);
  }

  mergeGems() {
    // Merge nearby small gems into bigger ones to bound object count.
    if (this.gems.length < 40) return;
    const sorted = [...this.gems].sort((a, b) => a.value - b.value);
    const kept = [];
    let pool = 0;
    for (const g of sorted) {
      if (g.value < 25 && pool < 25) { pool += g.value; continue; }
      kept.push(g);
    }
    if (pool > 0) {
      kept.push({ id: this.nextId(), x: this.player.x + 30, y: this.player.y, value: Math.min(25, pool), radius: 12, life: 90 });
      const rest = pool - 25;
      if (rest > 0) kept.push({ id: this.nextId(), x: this.player.x + 50, y: this.player.y, value: rest, radius: 10, life: 90 });
    }
    this.gems = kept;
  }

  gainXp(amount) {
    if (this.hasRelic('xpSurge')) amount = Math.round(amount * (1 + 0.1 * RELIC_GRADE_MUL[this.relics.find((r) => r.id === 'xpSurge').grade]));
    amount = Math.round(amount * (this.playerStats().xpMul || 1));
    this.xp += amount;
    while (this.xp >= this.xpNext) {
      this.xp -= this.xpNext;
      this.level++;
      this.xpNext = xpForLevel(this.level);
      this.pendingChoices = this.buildChoices();
      this.state = 'levelup';
      this.explosions.push({ x: this.player.x, y: this.player.y, radius: 90, life: 0.4, maxLife: 0.4, element: 'light' });
      this.log.push('levelup');
      break;
    }
  }

  fusionCandidate() {
    for (let i = 0; i < this.weapons.length; i++) {
      for (let j = i + 1; j < this.weapons.length; j++) {
        const a = this.weapons[i], b = this.weapons[j];
        if (a.level < 3 || b.level < 3) continue;
        const key = fusionKey(WEAPONS[a.id].element, WEAPONS[b.id].element);
        if (FUSIONS[key]) return { aId: a.id, bId: b.id, fusion: FUSIONS[key] };
      }
    }
    return null;
  }

  evolutionCandidate() {
    for (const w of this.weapons) {
      if (w.evolved || w.level < 8) continue;
      const paired = WEAPONS[w.id].pairedPassive;
      if ((this.passives[paired] || 0) >= 2) return w;
    }
    return null;
  }

  buildChoices() {
    const pool = [];
    const ownedElements = new Set(this.weapons.map((w) => WEAPONS[w.id].element));
    const affinity = (element) => (ownedElements.has(element) ? 1.6 : 1);
    const evo = this.evolutionCandidate();
    if (evo) pool.push({ kind: 'evolution', weapon: evo.id, weight: 3 });
    const fus = this.fusionCandidate();
    if (fus) {
      const pairKey = [fus.aId, fus.bId].sort().join('|');
      pool.push({ kind: 'fusion', aId: fus.aId, bId: fus.bId, fusion: fus.fusion, weight: this.bookmarks.has(pairKey) ? 4.2 : 2.6 });
    }
    if (this.weapons.length < 5) {
      for (const id of Object.keys(WEAPONS)) {
        if (!this.weapons.some((w) => w.id === id)) {
          pool.push({ kind: 'weaponNew', weapon: id, weight: 1.4 * affinity(WEAPONS[id].element) });
        }
      }
    }
    for (const w of this.weapons) {
      if (w.level < 8 && !w.evolved) pool.push({ kind: 'weaponUp', weapon: w.id, weight: 2 * affinity(WEAPONS[w.id].element) });
    }
    const passiveKinds = Object.keys(this.passives).length;
    if (passiveKinds < 5 || Object.values(this.passives).some((lv) => lv < 5)) {
      for (const id of Object.keys(PASSIVES)) {
        if ((this.passives[id] || 0) < 5 && (this.passives[id] > 0 || passiveKinds < 5)) {
          pool.push({ kind: 'passive', passive: id, weight: 1.2 });
        }
      }
    }
    for (const owned of this.weapons) {
      for (const modId of ['pierce', 'extra', 'damage', 'area', 'rapid', 'bounce']) {
        const cur = (owned.mods && owned.mods[modId]) || 0;
        const cap = modId === 'pierce' ? 2 : 3;
        if (cur < cap) pool.push({ kind: 'modifier', weapon: owned.id, modifier: modId, weight: 0.85 });
      }
    }
    pool.push({ kind: 'heal', weight: 0.5 });

    const chosen = [];
    const used = new Set();
    let guard = 0;
    while (chosen.length < 3 && pool.length > 0 && guard++ < 200) {
      const total = pool.reduce((s, c) => s + c.weight, 0);
      let roll = this.rng.next() * total;
      let pickIndex = 0;
      for (let i = 0; i < pool.length; i++) {
        roll -= pool[i].weight;
        if (roll <= 0) { pickIndex = i; break; }
      }
      const card = pool.splice(pickIndex, 1)[0];
      const key = `${card.kind}:${card.weapon || card.passive || card.aId || ''}`;
      if (used.has(key)) continue;
      used.add(key);
      chosen.push(card);
    }
    return chosen;
  }

  applyChoice(card) {
    if (!card) return;
    if (card.kind === 'weaponNew') {
      this.weapons.push({ id: card.weapon, level: 1, timer: 0.3, evolved: false });
      this.bookSeen.add(card.weapon);
    } else if (card.kind === 'weaponUp') {
      const w = this.weapons.find((x) => x.id === card.weapon);
      if (w) w.level = Math.min(8, w.level + 1);
    } else if (card.kind === 'modifier') {
      const w = this.weapons.find((x) => x.id === card.weapon);
      if (w) {
        w.mods = w.mods || {};
        w.mods[card.modifier] = (w.mods[card.modifier] || 0) + 1;
      }
    } else if (card.kind === 'kurniaCharge') {
      this.mana = 100;
      const st = this.playerStats();
      this.player.hp = Math.min(st.maxHp, this.player.hp + st.maxHp * 0.2);
    } else if (card.kind === 'passive') {
      this.passives[card.passive] = Math.min(5, (this.passives[card.passive] || 0) + 1);
    } else if (card.kind === 'heal') {
      const st = this.playerStats();
      this.player.hp = Math.min(st.maxHp, this.player.hp + st.maxHp * 0.4);
    } else if (card.kind === 'evolution') {
      const w = this.weapons.find((x) => x.id === card.weapon);
      if (w) w.evolved = true;
      this.log.push(`evolution:${card.weapon}`);
    } else if (card.kind === 'fusion') {
      this.weapons = this.weapons.filter((w) => w.id !== card.aId && w.id !== card.bId);
      // Fusion keeps the first weapon form under the hybrid element name.
      this.weapons.push({ id: card.aId === 'lightArrow' || card.aId === 'flameBolt' ? card.aId : card.bId, level: 6, timer: 0.3, evolved: true, fusedElement: card.fusion.element });
      this.log.push(`fusion:${card.fusion.element}`);
    } else if (card.kind === 'blessing') {
      if (card.id === 'blessSpeed') this.buffs.speed = 60;
      if (card.id === 'blessDamage') this.buffs.damage = 60;
      if (card.id === 'blessRegen') this.buffs.regen = 60;
    }
    this.syncConditions();
    if (this.state === 'levelup' || this.state === 'blessing' || this.state === 'kurnia') this.state = 'running';
  }

  rerollChoices() {
    if (this.rerollLeft <= 0) return false;
    this.rerollLeft--;
    this.pendingChoices = this.buildChoices();
    return true;
  }

  skipChoices() {
    if (this.skipLeft <= 0) return false;
    this.skipLeft--;
    this.runCoins += 10;
    this.state = 'running';
    return true;
  }

  releaseUltimate() {
    if (this.mana < 100) return false;
    this.mana = 0;
    const stats = this.playerStats();
    const dmg = 180 + this.level * 14;
    for (const e of [...this.enemies]) this.damageEnemy(e, dmg, this.character.weapon === 'chainLightning' ? 'lightning' : 'light', stats, true);
    if (this.character.id === 'lira') {
      this.player.hp = Math.min(stats.maxHp, this.player.hp + stats.maxHp * 0.25);
    } else if (this.character.id === 'brann') {
      this.player.hp = Math.min(stats.maxHp, this.player.hp + stats.maxHp * 0.1);
      this.player.invuln = Math.max(this.player.invuln, 3);
    } else if (this.character.id === 'sefa') {
      this.mana = 30;
    }
    this.log.push('ultimate');
    return true;
  }

  rollRelic(gradeBonus = 0) {
    const pool = RELICS.filter((r) => !this.hasRelic(r.id));
    if (pool.length === 0) return null;
    const relic = this.rng.pick(pool);
    let roll = this.rng.next();
    let grade = 0;
    const weights = relic.gradeWeights.map((w, i) => (i === 0 ? w : w));
    void gradeBonus;
    const total = weights.reduce((s, w) => s + w, 0);
    roll *= total;
    for (let i = 0; i < weights.length; i++) {
      roll -= weights[i];
      if (roll <= 0) { grade = i; break; }
    }
    if (gradeBonus > 0 && this.rng.chance(gradeBonus)) grade = Math.min(3, grade + 1);
    return { id: relic.id, grade, gradeName: RELIC_GRADES[grade] };
  }

  buildKurniaChoices() {
    const cards = [];
    const fus = this.fusionCandidate();
    if (fus) cards.push({ kind: 'fusion', aId: fus.aId, bId: fus.bId, fusion: fus.fusion });
    const notOwned = Object.keys(WEAPONS).filter((id) => !this.weapons.some((w) => w.id === id));
    if (notOwned.length) cards.push({ kind: 'weaponNew', weapon: this.rng.pick(notOwned) });
    const upgradable = this.weapons.filter((w) => w.level < 8);
    if (upgradable.length) cards.push({ kind: 'weaponUp', weapon: this.rng.pick(upgradable).id });
    cards.push({ kind: 'kurniaCharge' });
    return cards.sort(() => this.rng.next() - 0.5).slice(0, 3);
  }

  openKurnia() {
    this.pendingKurnia = this.buildKurniaChoices();
    this.state = 'kurnia';
    this.log.push('kurnia');
  }

  openRelicSheet(drop = null) {
    const isBossChest = !!(drop && drop.bossChest);
    const kurniaChance = isBossChest ? 0.5 : drop && drop.kind === 'chest' ? 0.2 : 0;
    if (this.rng.chance(kurniaChance)) {
      this.openKurnia();
      return;
    }
    const bonus = this.hasRelic('eliteSense') ? 0.35 : 0;
    this.pendingRelics = [this.rollRelic(bonus), this.rollRelic(bonus), this.rollRelic(bonus)].filter(Boolean);
    if (this.pendingRelics.length === 0) {
      this.runCoins += 30;
      this.state = 'running';
      return;
    }
    this.state = 'chest';
  }

  chooseRelic(index) {
    const relic = this.pendingRelics[index];
    if (!relic) return false;
    if (this.relics.length >= 2) {
      this.runCoins += 50;
    } else {
      this.relics.push(relic);
    }
    this.pendingRelics = [];
    this.state = 'running';
    return true;
  }

  rerollRelics() {
    if (this.runCoins < 20) return false;
    this.runCoins -= 20;
    this.pendingRelics = [this.rollRelic(), this.rollRelic(), this.rollRelic()].filter(Boolean);
    return this.pendingRelics.length > 0;
  }

  discardRelic(relicId) {
    const before = this.relics.length;
    this.relics = this.relics.filter((r) => r.id !== relicId);
    return this.relics.length < before;
  }

  buyMerchant(itemId) {
    const item = MERCHANT_ITEMS.find((i) => i.id === itemId);
    if (!item || this.runCoins < item.price) return false;
    this.runCoins -= item.price;
    const stats = this.playerStats();
    if (itemId === 'healFull') this.player.hp = stats.maxHp;
    else if (itemId === 'magnetAll') for (const g of this.gems) { g.x = this.player.x + this.rng.range(-30, 30); g.y = this.player.y + this.rng.range(-30, 30); }
    else if (itemId === 'bombClear') for (const e of [...this.enemies]) this.damageEnemy(e, 200, 'light', stats, true);
    else if (itemId === 'relicRandom') {
      const relic = this.rollRelic(0.3);
      if (relic && this.relics.length < 2) this.relics.push(relic);
      else this.runCoins += 60;
    }
    return true;
  }

  pause() { if (this.state === 'running') this.state = 'paused'; }
  resume() { if (this.state === 'paused') this.state = 'running'; }

  continueInfinite() {
    if (!this.won) return false;
    this.infinite = true;
    this.won = false;
    this.state = 'running';
    return true;
  }

  results() {
    const trialMul = this.trial.rewardMul || 1;
    const clearBonus = this.bossDefeated ? 50 : 0;
    return {
      won: this.won,
      lost: this.lost,
      timeSurvived: Math.floor(this.time),
      kills: this.kills,
      level: this.level,
      coins: Math.round((this.runCoins + Math.floor(this.kills / 5) + clearBonus) * trialMul * (this.hasRelic('greedSigil') ? 1 + 0.15 * RELIC_GRADE_MUL[this.relics.find((r) => r.id === 'greedSigil').grade] : 1)),
      researchPoints: Math.round((Math.floor(this.level / 2) + this.elitesSpawned.size + clearBonus / 5) * trialMul),
      classPoints: this.bossDefeated ? 3 : (this.time >= 300 ? 1 : 0),
      seed: this.seed,
      deathCause: this.deathCause,
      character: this.character.id,
      area: this.area.id,
      trial: this.trial.id,
      journal: [...this.journal],
      bookSeen: [...this.bookSeen],
      relicCount: this.relics.length,
    };
  }

  // Applies a saved restore point. Enemies are not saved, so a boss that was
  // spawned but not defeated must be allowed to spawn again, otherwise the
  // run can never be won after restoring at the boss.
  applyRestore(snap) {
    this.time = snap.time || 0;
    this.level = snap.level || 1;
    this.xp = snap.xp || 0;
    this.xpNext = xpForLevel(this.level);
    this.kills = snap.kills || 0;
    this.mana = snap.mana || 0;
    this.runCoins = snap.runCoins || 0;
    this.player.hp = Math.min(this.playerStats().maxHp, snap.hp || this.player.hp);
    this.player.x = snap.x || 0;
    this.player.y = snap.y || 0;
    if (Array.isArray(snap.weapons) && snap.weapons.length > 0) {
      this.weapons = snap.weapons
        .filter((w) => WEAPONS[w.id])
        .map((w) => ({ id: w.id, level: w.level || 1, timer: 0.3, evolved: !!w.evolved }));
    }
    this.passives = snap.passives || {};
    this.relics = Array.isArray(snap.relics) ? snap.relics : [];
    this.elitesSpawned = new Set(snap.elitesSpawned || []);
    this.bossDefeated = !!snap.bossDefeated;
    this.finalWaveSpawned = !!snap.finalWaveSpawned;
    this.bossSpawned = !!snap.bossSpawned && this.bossDefeated;
    this.nextEvent.merchant = this.time >= 300;
    this.nextEvent.blessing = this.time >= 420;
    this.chestKillsMark = Math.floor(this.kills / this.area.chestKillEvery) * this.area.chestKillEvery;
  }
}
