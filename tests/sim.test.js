import { test } from 'node:test';
import assert from 'node:assert/strict';
import {
  CAPS, ENEMIES, EVOLUTIONS, PLAYER_BASE_SPEED, STAT_LIMITS, WEAPONS, damageAfterArmor, resolveStat, scaledEnemyStats, xpForLevel,
} from '../src/data.js';
import { Sim, bossPhase, makeRng } from '../src/sim.js';
import { t } from '../src/client/strings.js';

test('seeded rng is deterministic', () => {
  const a = makeRng(42);
  const b = makeRng(42);
  const seqA = [a.next(), a.next(), a.next(), a.next(), a.next()];
  const seqB = [b.next(), b.next(), b.next(), b.next(), b.next()];
  assert.deepEqual(seqA, seqB);
});

test('xp curve grows with level', () => {
  assert.ok(xpForLevel(10) > xpForLevel(5));
  assert.ok(xpForLevel(5) > xpForLevel(1));
  assert.equal(xpForLevel(1), 9);
});

test('stat clamps hold at safe limits', () => {
  assert.equal(resolveStat('cooldownMul', 1, -10, 1), STAT_LIMITS.cooldownMul[0]);
  assert.equal(resolveStat('projectileCount', 99, 0, 1), STAT_LIMITS.projectileCount[1]);
  assert.equal(resolveStat('areaMul', 1, 0, 10), STAT_LIMITS.areaMul[1]);
  assert.equal(resolveStat('critChance', 0.05, 0, 1), 0.05);
  assert.equal(resolveStat('armor', 99, 0, 1), STAT_LIMITS.armor[1]);
});

test('armor damage formula floors at 1', () => {
  assert.equal(damageAfterArmor(10, 3), 7);
  assert.equal(damageAfterArmor(2, 15), 1);
});

test('enemy stats scale with time', () => {
  const at0 = scaledEnemyStats('shadow', 0, 1);
  const at5 = scaledEnemyStats('shadow', 5, 1);
  assert.ok(Math.abs(at5.hp - at0.hp * 1.5) < 0.001);
  assert.ok(Math.abs(at5.damage - at0.damage * 1.25) < 0.001);
});

test('regular enemies cannot drastically outrun the player', () => {
  for (const [id, e] of Object.entries(ENEMIES)) {
    if (e.elite || e.behavior === 'boss' || e.behavior === 'charger') continue;
    assert.ok(e.speed <= PLAYER_BASE_SPEED * 1.12, `${id} speed ${e.speed} exceeds the escapable cap`);
  }
});

test('ambient xp gems spawn over time without kills', () => {
  const sim = new Sim({ seed: 3 });
  sim.enemies.length = 0;
  for (const w of sim.weapons) w.timer = 999;
  sim.xpSpawnTimer = 0.01;
  const before = sim.gems.length;
  sim.update(1 / 60, {});
  assert.equal(sim.gems.length, before + 1);
  assert.equal(sim.gems[sim.gems.length - 1].value, 5);
  assert.ok(sim.xpSpawnTimer > 10);
});

test('ambient mana balls spawn over time without kills', () => {
  const sim = new Sim({ seed: 5 });
  sim.enemies.length = 0;
  for (const w of sim.weapons) w.timer = 999;
  sim.manaSpawnTimer = 0.01;
  const before = sim.manaBalls.length;
  sim.update(1 / 60, {});
  assert.equal(sim.manaBalls.length, before + 1);
  assert.equal(sim.manaBalls[sim.manaBalls.length - 1].value, 5);
  assert.ok(sim.manaSpawnTimer > 20);
});

test('restore at boss time can still win', () => {
  const sim = new Sim({ seed: 9 });
  sim.applyRestore({ time: 600, level: 5, hp: 100, bossSpawned: true });
  assert.equal(sim.xpNext, xpForLevel(5));
  assert.equal(sim.bossSpawned, false);
  sim.update(1 / 60, {});
  assert.ok(sim.enemies.some((e) => e.type === 'boss'));
});

test('restore keeps a defeated boss from respawning', () => {
  const sim = new Sim({ seed: 9 });
  sim.applyRestore({ time: 700, level: 9, hp: 100, bossSpawned: true, bossDefeated: true, finalWaveSpawned: true });
  assert.equal(sim.bossSpawned, true);
  sim.update(1 / 60, {});
  assert.ok(!sim.enemies.some((e) => e.type === 'boss'));
});

test('death cause is recorded when the player falls', () => {
  const sim = new Sim({ seed: 13 });
  sim.player.hp = 1;
  sim.spawnEnemy('shadow', { pos: { x: sim.player.x, y: sim.player.y } });
  for (let i = 0; i < 240 && sim.state !== 'lost'; i++) sim.update(1 / 60, {});
  assert.equal(sim.state, 'lost');
  assert.equal(sim.deathCause, 'enemy');
});

test('event log stays bounded', () => {
  const sim = new Sim({ seed: 1 });
  for (let i = 0; i < 500; i++) sim.log.push('entry:' + i);
  sim.update(1 / 60, {});
  assert.ok(sim.log.length <= 400);
});

test('every weapon has an evolution with dictionary entries', () => {
  for (const wid of Object.keys(WEAPONS)) assert.ok(EVOLUTIONS[wid], `missing evolution for ${wid}`);
  for (const [wid, evo] of Object.entries(EVOLUTIONS)) {
    assert.ok(WEAPONS[wid], `evolution for unknown weapon ${wid}`);
    for (const lang of ['en', 'id']) {
      assert.notEqual(t(lang, evo.nameKey), evo.nameKey, `${lang} dictionary missing ${evo.nameKey}`);
    }
  }
});

test('simulation spawns enemies and respects the enemy cap', () => {
  const sim = new Sim({ seed: 7 });
  sim.player.hp = 999999; // stationary dummy: measure spawning, not player death
  sim.player.maxHp = 999999;
  for (let i = 0; i < 60 * 30; i++) {
    sim.update(1 / 60, {});
    if (sim.state === 'levelup' || sim.state === 'blessing') sim.applyChoice(sim.pendingChoices[0]);
    else if (sim.state === 'chest') sim.chooseRelic(0);
  }
  assert.ok(sim.enemies.length > 0);
  assert.ok(sim.enemies.length <= CAPS.enemies);
  assert.ok(sim.time > 25);
});

test('kills drop xp and level up pauses with 3 unique cards', () => {
  const sim = new Sim({ seed: 11 });
  const enemy = sim.spawnEnemy('shadow', { pos: { x: sim.player.x + 30, y: sim.player.y } });
  sim.damageEnemy(enemy, 9999, 'fire');
  assert.equal(sim.kills, 1);
  assert.ok(sim.gems.length > 0);
  sim.gainXp(500);
  assert.equal(sim.state, 'levelup');
  assert.equal(sim.pendingChoices.length, 3);
  const keys = sim.pendingChoices.map((c) => `${c.kind}:${c.weapon || c.passive || c.aId || c.id || ''}`);
  assert.equal(new Set(keys).size, 3);
  const before = sim.level;
  sim.applyChoice(sim.pendingChoices[0]);
  assert.equal(sim.state, 'running');
  assert.ok(before > 1);
});

test('fusion candidate appears for an eligible pair', () => {
  const sim = new Sim({ seed: 3 });
  sim.weapons = [
    { id: 'flameBolt', level: 4, timer: 0, evolved: false },
    { id: 'dewAura', level: 4, timer: 0, evolved: false },
  ];
  const fusion = sim.fusionCandidate();
  assert.ok(fusion);
  assert.equal(fusion.fusion.element, 'steam');
});

test('element reaction conduction chains from wet enemies', () => {
  const sim = new Sim({ seed: 5 });
  const a = sim.spawnEnemy('shadow', { pos: { x: 0, y: 0 } });
  const b = sim.spawnEnemy('shadow', { pos: { x: 60, y: 0 } });
  const c = sim.spawnEnemy('shadow', { pos: { x: 120, y: 0 } });
  a.statuses.wet = 4; b.statuses.wet = 4; c.statuses.wet = 4;
  const hpBefore = b.hp;
  sim.damageEnemy(a, 5, 'lightning');
  assert.ok(b.hp < hpBefore, 'conduction should damage the wet neighbor');
  assert.ok(sim.log.some((l) => l.startsWith('reaction:')));
  assert.ok(sim.explosions.some((fx) => fx.element === 'lightning'), 'reaction should add a visual burst');
});

test('mana balls fill the ultimate meter and release resets it', () => {
  const sim = new Sim({ seed: 9 });
  sim.spawnEnemy('shadow', { pos: { x: sim.player.x + 40, y: sim.player.y } });
  sim.manaBalls.push({ id: 9999, x: sim.player.x, y: sim.player.y, value: 100, radius: 14, life: 60 });
  sim.update(1 / 60, {});
  assert.equal(sim.mana, 100);
  assert.equal(sim.releaseUltimate(), true);
  assert.equal(sim.mana, 0);
});

test('boss phases follow hp thresholds', () => {
  const sim = new Sim({ seed: 13 });
  const boss = sim.spawnEnemy('boss', { pos: { x: 0, y: 0 } });
  boss.hp = boss.maxHp * 0.8;
  assert.equal(bossPhase(boss), 1);
  boss.hp = boss.maxHp * 0.5;
  assert.equal(bossPhase(boss), 2);
  boss.hp = boss.maxHp * 0.2;
  assert.equal(bossPhase(boss), 3);
});

test('headless fast run reaches boss spawn and win path rewards', () => {
  const sim = new Sim({ seed: 21 });
  sim.time = 599;
  sim.nextEvent.blessing = true; // blessing already resolved before the boss window
  for (let i = 0; i < 30; i++) sim.update(0.05, {});
  assert.ok(sim.bossSpawned);
  const boss = sim.enemies.find((e) => e.type === 'boss');
  assert.ok(boss, 'boss must exist after night length');
  sim.damageEnemy(boss, 999999, 'fire');
  assert.ok(sim.bossDefeated);
  assert.ok(sim.finalWaveSpawned);
  for (const e of [...sim.enemies]) sim.damageEnemy(e, 999999, 'fire');
  assert.equal(sim.won, true);
  const results = sim.results();
  assert.ok(results.coins > 0);
  assert.ok(results.researchPoints > 0);
  assert.equal(results.won, true);
});

test('merchant appears at minute 5 and sells when affordable', () => {
  const sim = new Sim({ seed: 17 });
  sim.time = 299;
  for (let i = 0; i < 30; i++) sim.update(0.05, {});
  assert.ok(sim.drops.some((d) => d.kind === 'merchant'));
  sim.runCoins = 500;
  assert.equal(sim.buyMerchant('healFull'), true);
  assert.equal(sim.player.hp, sim.playerStats().maxHp);
});

test('reroll and skip are limited resources', () => {
  const sim = new Sim({ seed: 19 });
  sim.gainXp(500);
  assert.equal(sim.state, 'levelup');
  assert.equal(sim.rerollChoices(), true);
  assert.equal(sim.rerollChoices(), false);
  assert.equal(sim.skipChoices(), true);
  assert.equal(sim.skipChoices(), false);
});

test('trial multiplies result rewards', () => {
  const plain = new Sim({ seed: 23, trialId: 'none' });
  const cursed = new Sim({ seed: 23, trialId: 'hungryDark' });
  plain.kills = 100; cursed.kills = 100;
  plain.level = 6; cursed.level = 6;
  assert.ok(cursed.results().coins > plain.results().coins);
});


test('fused weapon uses the hybrid element for its attacks', () => {
  const sim = new Sim({ seed: 31 });
  sim.weapons = [
    { id: 'flameBolt', level: 4, timer: 0, evolved: false },
    { id: 'dewAura', level: 4, timer: 0, evolved: false },
  ];
  sim.applyChoice({ kind: 'fusion', aId: 'flameBolt', bId: 'dewAura', fusion: { element: 'steam' } });
  const kept = sim.weapons.find((w) => w.fusedElement === 'steam');
  assert.ok(kept);
  assert.equal(sim.weaponStats(kept, sim.playerStats()).element, 'steam');
});

test('modifier card raises pierce', () => {
  const sim = new Sim({ seed: 33 });
  sim.applyChoice({ kind: 'modifier', weapon: 'lightArrow', modifier: 'pierce' });
  const w = sim.weapons.find((x) => x.id === 'lightArrow');
  assert.equal(sim.weaponStats(w, sim.playerStats()).pierce, 1);
});

test('fog event activates at minute 3', () => {
  const sim = new Sim({ seed: 37 });
  sim.nextEvent.blessing = true;
  sim.time = 179;
  for (let i = 0; i < 30; i++) sim.update(0.05, {});
  assert.ok(sim.fogTimer > 0);
});

test('rune of dawn heals once at minute 8', () => {
  const sim = new Sim({ seed: 39 });
  sim.nextEvent.blessing = true;
  sim.relics.push({ id: 'runeOfDawn', grade: 0 });
  sim.player.hp = 10;
  sim.time = 479;
  for (let i = 0; i < 30; i++) sim.update(0.05, {});
  assert.ok(sim.player.hp > 10);
  assert.equal(sim.dawnUsed, true);
});

test('class path tier raises lira area', () => {
  const plain = new Sim({ seed: 41 });
  const pathed = new Sim({ seed: 41, meta: { classPaths: { lira: 2 } } });
  assert.ok(pathed.playerStats().areaMul > plain.playerStats().areaMul);
});

test('greed sigil raises result coins', () => {
  const plain = new Sim({ seed: 43 });
  const greedy = new Sim({ seed: 43 });
  greedy.relics.push({ id: 'greedSigil', grade: 3 });
  plain.kills = 100; greedy.kills = 100;
  plain.level = 6; greedy.level = 6;
  assert.ok(greedy.results().coins > plain.results().coins);
});

test('kurnia choices are three unique cards', () => {
  const sim = new Sim({ seed: 47 });
  const cards = sim.buildKurniaChoices();
  assert.equal(cards.length, 3);
  const kinds = new Set(cards.map((c) => c.kind + ':' + (c.weapon || c.aId || c.modifier || '')));
  assert.equal(kinds.size, 3);
});


test('new weapons exist and crit passive raises crit chance', () => {
  const sim = new Sim({ seed: 53 });
  sim.passives.critStone = 2;
  assert.ok(sim.playerStats().critChance > 0.14);
  sim.applyChoice({ kind: 'weaponNew', weapon: 'tidalBolt' });
  assert.ok(sim.weapons.some((w) => w.id === 'tidalBolt'));
});

test('armor plating relic raises armor stat', () => {
  const plain = new Sim({ seed: 59 });
  const plated = new Sim({ seed: 59 });
  plated.relics.push({ id: 'armorPlating', grade: 0 });
  assert.ok(plated.playerStats().armor > plain.playerStats().armor);
});


test('bomber explodes near the player and damages neighbors', () => {
  const sim = new Sim({ seed: 67 });
  sim.player.hp = 1000;
  const bomber = sim.spawnEnemy('bomber', { pos: { x: sim.player.x + 40, y: sim.player.y } });
  const bystander = sim.spawnEnemy('golem', { pos: { x: sim.player.x + 90, y: sim.player.y } });
  const hpBefore = bystander.hp;
  for (let i = 0; i < 120 && !bomber.dead; i++) sim.update(0.05, {});
  assert.equal(bomber.dead, true);
  assert.ok(bystander.hp < hpBefore);
});

test('boss charges in phase 2', () => {
  const sim = new Sim({ seed: 71 });
  const boss = sim.spawnEnemy('boss', { pos: { x: sim.player.x + 300, y: sim.player.y } });
  boss.hp = boss.maxHp * 0.5;
  let sawWindup = false;
  for (let i = 0; i < 600; i++) {
    sim.update(0.05, {});
    if (sim.state === 'levelup' || sim.state === 'blessing') sim.applyChoice(sim.pendingChoices[0]);
    else if (sim.state === 'chest') sim.chooseRelic(0);
    else if (sim.state === 'kurnia') sim.applyChoice(sim.pendingKurnia[0]);
    if (boss.chargeState === 'windup' || boss.chargeState === 'charging') { sawWindup = true; break; }
    if (boss.dead) break;
  }
  assert.ok(sawWindup, 'boss never entered windup or charging');
});

test('lira ultimate heals the player', () => {
  const sim = new Sim({ seed: 73, characterId: 'lira' });
  sim.player.hp = 20;
  sim.mana = 100;
  assert.equal(sim.releaseUltimate(), true);
  assert.ok(sim.player.hp > 20);
});


test('brute armor reduces incoming damage flat', () => {
  const sim = new Sim({ seed: 79 });
  const brute = sim.spawnEnemy('brute', { pos: { x: sim.player.x + 60, y: sim.player.y } });
  const hpBefore = brute.hp;
  sim.damageEnemy(brute, 10, 'fire');
  assert.ok(Math.abs((hpBefore - brute.hp) - 7) < 0.001);
});

test('spitter poison bullet leaves a poison zone', () => {
  const sim = new Sim({ seed: 83 });
  sim.enemyBullets.push({ id: 4242, x: sim.player.x + 200, y: sim.player.y, vx: 0, vy: 0, damage: 10, radius: 8, life: 0.01, poison: true });
  sim.update(0.05, {});
  assert.ok(sim.zones.some((z) => z.kind === 'poison'));
});

test('separation pushes overlapping enemies apart', () => {
  const sim = new Sim({ seed: 89 });
  const a = sim.spawnEnemy('shadow', { pos: { x: 100, y: 100 } });
  const b = sim.spawnEnemy('shadow', { pos: { x: 104, y: 100 } });
  sim.rebuildGrid();
  sim.separateEnemies();
  const dist = Math.hypot(b.x - a.x, b.y - a.y);
  assert.ok(dist > 4);
});

test('daily seed is deterministic per date', async () => {
  const { dailySeed } = await import('../src/data.js');
  assert.equal(dailySeed(new Date(2026, 11, 13)), dailySeed(new Date(2026, 11, 13)));
  assert.notEqual(dailySeed(new Date(2026, 11, 13)), dailySeed(new Date(2026, 11, 14)));
});


test('wisp weaves toward the player', async () => {
  const { ENEMIES } = await import('../src/data.js');
  assert.equal(ENEMIES.wisp.behavior, 'weave');
  const sim = new Sim({ seed: 97 });
  const wisp = sim.spawnEnemy('wisp', { pos: { x: sim.player.x + 300, y: sim.player.y } });
  const before = Math.hypot(wisp.x - sim.player.x, wisp.y - sim.player.y);
  sim.update(0.5, {});
  const after = Math.hypot(wisp.x - sim.player.x, wisp.y - sim.player.y);
  assert.ok(after < before);
});

test('mortar shell explodes for area damage', () => {
  const sim = new Sim({ seed: 101 });
  const target = sim.spawnEnemy('shadow', { pos: { x: sim.player.x + 120, y: sim.player.y } });
  const hpBefore = target.hp;
  sim.projectiles.push({
    id: 9876, kind: 'mortar', x: target.x, y: target.y, vx: 0, vy: 0,
    damage: 30, pierce: 0, element: 'fire', life: 0.01, radius: 10,
    hitIds: new Set(), bounce: 0, explodeRadius: 80, weaponLevel: 1,
  });
  sim.update(0.05, {});
  assert.ok(target.hp < hpBefore);
});

test('wisdom orb multiplies gained xp', () => {
  const sim = new Sim({ seed: 103 });
  sim.passives.wisdomOrb = 5;
  sim.gainXp(5);
  assert.equal(sim.xp, 7);
});

test('frost ward hinders enemies on contact', () => {
  const sim = new Sim({ seed: 107 });
  sim.relics.push({ id: 'frostWard', grade: 0 });
  const foe = sim.spawnEnemy('shadow', { pos: { x: sim.player.x + 10, y: sim.player.y } });
  sim.update(0.05, {});
  assert.ok(foe.statuses.hindered > 0);
});

test('save falls back to backup when main is corrupted', async () => {
  const { MemoryStorage, defaultSave, persistSave, loadSave, SAVE_KEY } = await import('../src/save.js');
  const storage = new MemoryStorage();
  const first = defaultSave();
  first.coins = 10;
  const second = defaultSave();
  second.coins = 20;
  persistSave(storage, first);
  persistSave(storage, second);
  storage.setItem(SAVE_KEY, 'corrupted-payload');
  const loaded = loadSave(storage);
  assert.equal(loaded.coins, 10);
});

test('english and indonesian string keys are in parity', async () => {
  const { STRINGS } = await import('../src/client/strings.js');
  const en = Object.keys(STRINGS.en).sort();
  const id = Object.keys(STRINGS.id).sort();
  assert.deepEqual(id, en);
});


test('splitter splits into two shadows on death', () => {
  const sim = new Sim({ seed: 109 });
  const sp = sim.spawnEnemy('splitter', { pos: { x: sim.player.x + 100, y: sim.player.y } });
  sim.damageEnemy(sp, 9999, 'fire', sim.playerStats(), true);
  sim.update(0.05, {});
  const children = sim.enemies.filter((e) => !e.dead && Math.hypot(e.x - sp.x, e.y - sp.y) < 40);
  assert.ok(children.length >= 2);
});

test('boomerang steers back toward the player', () => {
  const sim = new Sim({ seed: 113 });
  sim.projectiles.push({
    id: 5555, kind: 'boomerang', x: sim.player.x + 200, y: sim.player.y,
    vx: 560, vy: 0, damage: 15, pierce: 99, element: 'wind',
    life: 1.5, maxLife: 1.5, radius: 9, hitIds: new Set(), bounce: 0, weaponLevel: 1,
  });
  for (let i = 0; i < 20; i++) sim.update(0.05, {});
  const pr = sim.projectiles.find((p) => p.id === 5555);
  assert.ok(pr);
  assert.ok(pr.vx < 0);
});

test('crit charm raises critical damage', () => {
  let critDrop = 0;
  for (let seed = 1; seed <= 300 && critDrop === 0; seed++) {
    const sim = new Sim({ seed });
    sim.passives.critStone = 20;
    sim.passives.critCharm = 4;
    assert.equal(sim.playerStats().critDamage, 2.4);
    const foe = sim.spawnEnemy('golem', { pos: { x: sim.player.x + 80, y: sim.player.y } });
    const hpBefore = foe.hp;
    sim.damageEnemy(foe, 10, 'fire', sim.playerStats(), true);
    const drop = hpBefore - foe.hp;
    if (Math.abs(drop - 24) < 0.01) critDrop = drop;
  }
  assert.equal(critDrop, 24);
});

test('soul siphon heals on kill', () => {
  const sim = new Sim({ seed: 131 });
  sim.relics.push({ id: 'soulSiphon', grade: 0 });
  sim.player.hp = 50;
  const foe = sim.spawnEnemy('shadow', { pos: { x: sim.player.x + 60, y: sim.player.y } });
  sim.damageEnemy(foe, 9999, 'fire', sim.playerStats(), true);
  assert.equal(sim.player.hp, 51);
});

test('mirror lake area exists with splitter bands', async () => {
  const { AREAS } = await import('../src/data.js');
  const area = AREAS.danauCermin;
  assert.ok(area);
  assert.equal(area.scalingMul, 1.55);
  assert.ok(area.spawnBands[0].pool.includes('splitter'));
});

test('shake setting defaults to on', async () => {
  const { defaultSave } = await import('../src/save.js');
  assert.equal(defaultSave().settings.shake, true);
});


test('chest drop is consumed and does not reopen', () => {
  let passed = false;
  for (let seed = 1; seed <= 60 && !passed; seed++) {
    const sim = new Sim({ seed });
    sim.drops.push({ id: 777001, kind: 'chest', x: sim.player.x, y: sim.player.y, radius: 26, life: 9999 });
    sim.update(0.05, {});
    assert.equal(sim.drops.some((d) => d.id === 777001), false);
    if (sim.state === 'chest') {
      assert.ok(sim.pendingRelics.length > 0);
      sim.chooseRelic(0);
      assert.equal(sim.state, 'running');
      for (let i = 0; i < 5; i++) sim.update(0.05, {});
      assert.equal(sim.state, 'running');
      passed = true;
    } else if (sim.state === 'kurnia') {
      sim.applyChoice(sim.pendingKurnia[0]);
      for (let i = 0; i < 3; i++) sim.update(0.05, {});
      assert.notEqual(sim.state, 'chest');
      passed = true;
    }
  }
  assert.ok(passed);
});

test('dash works while standing still using facing direction', () => {
  const sim = new Sim({ seed: 139 });
  const xBefore = sim.player.x;
  sim.update(0.05, { moveX: 0, moveY: 0, dash: true });
  for (let i = 0; i < 4; i++) sim.update(0.05, { moveX: 0, moveY: 0 });
  assert.ok(sim.player.x > xBefore + 15);
});


test('elite death emits an explosion effect', () => {
  const sim = new Sim({ seed: 149 });
  const elite = sim.spawnEnemy('eliteTank', { pos: { x: sim.player.x + 80, y: sim.player.y } });
  sim.damageEnemy(elite, 99999, 'fire', sim.playerStats(), true);
  assert.ok(sim.explosions.length > 0);
  assert.ok(sim.explosions.some((f) => f.radius >= 90));
});


test('level up emits a ring explosion at the player', () => {
  const sim = new Sim({ seed: 151 });
  sim.gainXp(999);
  assert.equal(sim.state, 'levelup');
  assert.ok(sim.explosions.some((f) => f.radius >= 90));
});


test('phoenix feather revives once at half health', () => {
  const sim = new Sim({ seed: 157 });
  sim.relics.push({ id: 'phoenixFeather', grade: 0 });
  sim.player.hp = 1;
  sim.spawnEnemy('shadow', { pos: { x: sim.player.x, y: sim.player.y } });
  sim.update(0.05, {});
  assert.equal(sim.state, 'running');
  assert.ok(sim.player.hp > 40);
  sim.player.hp = 1;
  sim.player.invuln = 0;
  sim.player.hitInvulnTimer = 0;
  sim.spawnEnemy('shadow', { pos: { x: sim.player.x, y: sim.player.y } });
  sim.update(0.05, {});
  assert.equal(sim.state, 'lost');
});

test('ember crater area exists with eased early bands', async () => {
  const { AREAS } = await import('../src/data.js');
  const area = AREAS.kawahBara;
  assert.ok(area);
  assert.equal(area.scalingMul, 1.6);
  assert.deepEqual(area.spawnBands[0].pool, ['shadow', 'bat']);
});


test('frost fan is an ice projectile weapon', async () => {
  const { WEAPONS } = await import('../src/data.js');
  assert.equal(WEAPONS.frostFan.element, 'ice');
  assert.equal(WEAPONS.frostFan.form, 'projectile');
});

test('greed orb and glass cannon adjust stats', () => {
  const sim = new Sim({ seed: 163 });
  const base = sim.playerStats();
  sim.passives.greedOrb = 5;
  assert.ok(Math.abs(sim.playerStats().coinMul - 1.6) < 0.001);
  sim.relics.push({ id: 'glassCannon', grade: 0 });
  const glassed = sim.playerStats();
  assert.ok(glassed.damageMul > base.damageMul);
  assert.ok(glassed.maxHp < base.maxHp);
});


test('unity localization dictionaries are in parity without duplicates', async () => {
  const { readFileSync } = await import('node:fs');
  const text = readFileSync(new URL('../unity/Assets/_Game/Scripts/UI/Localization.cs', import.meta.url), 'utf8');
  const enStart = text.indexOf('Dictionary<string, string> En');
  const idStart = text.indexOf('Dictionary<string, string> Id');
  const enBlock = text.slice(enStart, idStart);
  const idBlock = text.slice(idStart, text.indexOf('public static string CurrentLang'));
  const keysOf = (block) => [...block.matchAll(/\{\s*"([A-Za-z0-9_]+)"\s*,/g)].map((m) => m[1]);
  const enKeys = keysOf(enBlock);
  const idKeys = keysOf(idBlock);
  assert.equal(new Set(enKeys).size, enKeys.length);
  assert.equal(new Set(idKeys).size, idKeys.length);
  assert.deepEqual([...idKeys].sort(), [...enKeys].sort());
});
