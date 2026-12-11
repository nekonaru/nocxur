import { test } from 'node:test';
import assert from 'node:assert/strict';
import {
  CAPS, STAT_LIMITS, damageAfterArmor, resolveStat, scaledEnemyStats, xpForLevel,
} from '../src/data.js';
import { Sim, bossPhase, makeRng } from '../src/sim.js';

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

test('stat clamps from design section 18.10 hold', () => {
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
  assert.ok(Math.abs(at5.hp - at0.hp * 1.6) < 0.001);
  assert.ok(Math.abs(at5.damage - at0.damage * 1.4) < 0.001);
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
