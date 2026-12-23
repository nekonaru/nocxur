// Soak guard: plays many configurations and checks invariants that would
// signal a corrupted simulation (NaN positions, broken caps, bad results).

import { test } from 'node:test';
import assert from 'node:assert/strict';
import { AREAS, CHARACTERS, TRIALS } from '../src/data.js';
import { Sim } from '../src/sim.js';

function assertSane(sim, label, allowHighHp = false) {
  const p = sim.player;
  assert.ok(Number.isFinite(p.x) && Number.isFinite(p.y), label + ' position not finite');
  assert.ok(Number.isFinite(p.hp), label + ' hp not finite');
  if (!allowHighHp) assert.ok(p.hp <= sim.playerStats().maxHp + 0.001, label + ' hp above max');
  assert.ok(sim.enemies.length <= 300, label + ' enemy cap exceeded');
  assert.ok(Number.isFinite(sim.time), label + ' time not finite');
}

test('soak: every area, character and trial stays sane', () => {
  let n = 0;
  for (const areaId of Object.keys(AREAS)) {
    for (const charId of Object.keys(CHARACTERS)) {
      for (const trialId of Object.keys(TRIALS)) {
        const seed = 1 + (n++ % 4);
        const sim = new Sim({ areaId, characterId: charId, trialId, seed });
        for (let step = 0; step < 90 * 60; step++) {
          sim.update(1 / 60, { moveX: Math.sin(step / 37 + seed), moveY: Math.cos(step / 53 + seed) });
          if (sim.state === 'levelup' || sim.state === 'blessing' || sim.state === 'kurnia') sim.applyChoice(sim.pendingChoices[0]);
          else if (sim.state === 'chest') sim.chooseRelic(0);
          else if (sim.state === 'merchant') { sim.state = 'running'; sim.drops = sim.drops.filter((d) => d.kind !== 'merchant'); }
          if (sim.state === 'won' || sim.state === 'lost') break;
        }
        assertSane(sim, `${areaId}/${charId}/${trialId}`);
        const r = sim.results();
        assert.ok(Number.isFinite(r.coins) && r.coins >= 0, 'bad coins');
        assert.ok(Number.isFinite(r.researchPoints) && r.researchPoints >= 0, 'bad research points');
      }
    }
  }
});

test('soak: late game reaches the boss in every area', () => {
  for (const areaId of Object.keys(AREAS)) {
    const sim = new Sim({ areaId, seed: 7 });
    sim.nextEvent.blessing = true;
    for (let step = 0; step < 620 * 60; step++) {
      sim.player.hp = 1e9;
      sim.update(1 / 60, { moveX: Math.sin(step / 40), moveY: Math.cos(step / 70) });
      if (sim.state === 'levelup' || sim.state === 'blessing' || sim.state === 'kurnia') sim.applyChoice(sim.pendingChoices[0]);
      else if (sim.state === 'chest') sim.chooseRelic(0);
      else if (sim.state === 'merchant') { sim.state = 'running'; sim.drops = sim.drops.filter((d) => d.kind !== 'merchant'); }
      if (step % 1200 === 0) assertSane(sim, areaId + '/late', true);
      if (sim.state === 'won') break;
    }
    assert.ok(sim.bossSpawned, areaId + ': boss never spawned');
  }
});
