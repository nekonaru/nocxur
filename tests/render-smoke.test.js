// Renderer smoke test: draws every area with a stub canvas so a runtime
// error in the view code (like the old undefined spawnScale) fails the suite.

import { test } from 'node:test';
import assert from 'node:assert/strict';
import { AREAS } from '../src/data.js';
import { Sim } from '../src/sim.js';
import { Renderer } from '../src/client/render.js';

function makeCtx(width = 800, height = 600) {
  const base = {
    canvas: { width, height },
    getTransform: () => ({ a: 2, d: 2, e: 0, f: 0 }),
    createRadialGradient: () => ({ addColorStop() {} }),
    createLinearGradient: () => ({ addColorStop() {} }),
    measureText: () => ({ width: 10 }),
    getImageData: () => ({ data: new Uint8ClampedArray(4) }),
  };
  return new Proxy(base, {
    get(t, p) {
      if (p in t) return t[p];
      return () => {};
    },
    set(t, p, v) { t[p] = v; return true; },
  });
}

const ctx = makeCtx();
globalThis.document = { createElement: () => ({ width: 0, height: 0, getContext: () => ctx }) };
globalThis.Image = class { set src(v) {} };

const renderer = new Renderer();

test('renderer smoke: every area draws for 12 simulated seconds', () => {
  for (const areaId of Object.keys(AREAS)) {
    const sim = new Sim({ areaId, seed: 11 });
    sim.player.hp = 1e9;
    sim.player.maxHp = 1e9;
    for (let i = 0; i < 60 * 12; i++) {
      sim.update(1 / 60, { moveX: Math.sin(i / 30), moveY: Math.cos(i / 40) });
      if (sim.state === 'levelup' || sim.state === 'blessing') sim.applyChoice(sim.pendingChoices[0]);
      else if (sim.state === 'chest') sim.chooseRelic(0);
      renderer.draw(ctx, sim, 800, 600, { shake: 0.2 });
    }
    assert.ok(sim.time > 5);
  }
});

test('renderer smoke: menu scene draws', () => {
  renderer.drawMenuScene(ctx, 800, 600, 3.2);
});

test('renderer smoke: boss window and its explosion draw', () => {
  const sim = new Sim({ areaId: 'hutanSenja', seed: 21 });
  sim.time = 599;
  sim.nextEvent.blessing = true;
  let sawBoss = false;
  for (let i = 0; i < 40; i++) {
    sim.update(0.05, { moveX: 0.2, moveY: 0.1 });
    if (sim.state === 'levelup' || sim.state === 'blessing') sim.applyChoice(sim.pendingChoices[0]);
    else if (sim.state === 'chest') sim.chooseRelic(0);
    if (sim.enemies.some((e) => e.type === 'boss')) sawBoss = true;
    renderer.draw(ctx, sim, 800, 600, { shake: 0.4 });
  }
  assert.ok(sawBoss, 'boss must appear after night length');
  const boss = sim.enemies.find((e) => e.type === 'boss');
  sim.damageEnemy(boss, 999999, 'fire');
  for (let i = 0; i < 24; i++) {
    sim.update(0.05, {});
    renderer.draw(ctx, sim, 800, 600, {});
  }
  assert.ok(sim.bossDefeated);
});
