import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { WEAPONS, ENEMIES, AREAS } from '../src/data.js';

// Guard: Unity BalanceFactory base numbers must mirror src/data.js so the
// native build plays the same balance as the web build.
const cs = readFileSync(new URL('../unity/Assets/_Game/Scripts/Data/BalanceFactory.cs', import.meta.url), 'utf8');

test('unity weapon base stats mirror web data', () => {
  const csWeapons = {};
  const varToId = {};
  const wRe = /var (\w+) = W\("(\w+)", ElementId\.(\w+), WeaponForm\.(\w+), ([\d.]+)f, ([\d.]+)f, (\d+), (\d+), ([\d.]+)f, "(\w+)"\)/g;
  let m;
  while ((m = wRe.exec(cs)) !== null) {
    const [, varName, wid, , , dmg, cd, cnt, pierce, area, paired] = m;
    varToId[varName] = wid;
    csWeapons[wid] = {
      damage: parseFloat(dmg), cooldown: parseFloat(cd), count: parseInt(cnt, 10),
      pierce: parseInt(pierce, 10), area: parseFloat(area), pairedPassive: paired, speed: 0, life: 0,
    };
  }
  const assignRe = /(\w+)\.(speed|life) = ([\d.]+)f;/g;
  while ((m = assignRe.exec(cs)) !== null) {
    const [, varName, field, val] = m;
    if (varToId[varName]) csWeapons[varToId[varName]][field] = parseFloat(val);
  }
  assert.equal(Object.keys(csWeapons).length, Object.keys(WEAPONS).length, 'weapon roster sizes differ');
  for (const [wid, w] of Object.entries(WEAPONS)) {
    const c = csWeapons[wid];
    assert.ok(c, `weapon ${wid} missing in Unity BalanceFactory`);
    for (const f of ['damage', 'cooldown', 'count', 'pierce', 'area', 'pairedPassive']) {
      assert.equal(c[f], w[f], `weapon ${wid} ${f}: web=${w[f]} unity=${c[f]}`);
    }
    for (const f of ['speed', 'life']) {
      if (w[f] !== undefined) assert.equal(c[f], w[f], `weapon ${wid} ${f}: web=${w[f]} unity=${c[f]}`);
    }
  }
});

test('unity enemy base stats mirror web data', () => {
  const csEnemies = {};
  const eRe = /E\("(\w+)", ([\d.]+), ([\d.]+)f, ([\d.]+)f, (\d+), ([\d.]+)f,/g;
  let m;
  while ((m = eRe.exec(cs)) !== null) {
    const [, eid, hp, speed, dmg, xp, radius] = m;
    csEnemies[eid] = { hp: parseFloat(hp), speed: parseFloat(speed), damage: parseFloat(dmg), xp: parseInt(xp, 10), radius: parseFloat(radius) };
  }
  const webEnemies = Array.isArray(ENEMIES) ? ENEMIES : Object.values(ENEMIES);
  assert.equal(Object.keys(csEnemies).length, webEnemies.length, 'enemy roster sizes differ');
  for (const e of webEnemies) {
    const c = csEnemies[e.id];
    assert.ok(c, `enemy ${e.id} missing in Unity BalanceFactory`);
    for (const f of ['hp', 'speed', 'damage', 'xp', 'radius']) {
      assert.equal(c[f], e[f], `enemy ${e.id} ${f}: web=${e[f]} unity=${c[f]}`);
    }
  }
});

test('unity area scalars and spawn bands mirror web data', () => {
  const region = cs.slice(cs.indexOf('public static AreaData[] Areas()'), cs.indexOf('public static TrialData[]'));
  const blocks = region.split(/new AreaData\s*\{/).slice(1);
  const csAreas = {};
  for (const block of blocks) {
    const idm = block.match(/id = "(\w+)"/);
    if (!idm) continue;
    const aid = idm[1];
    const num = (re) => parseFloat(block.match(re)[1]);
    const bands = [];
    const bandRe = /Band\(([\d.]+)f, ([\d.]+)f, ([\d.]+)f,([^)]*)\)/g;
    let bm;
    while ((bm = bandRe.exec(block)) !== null) {
      bands.push({
        from: parseFloat(bm[1]), to: parseFloat(bm[2]), rate: parseFloat(bm[3]),
        pool: [...bm[4].matchAll(/"(\w+)"/g)].map((x) => x[1]),
      });
    }
    csAreas[aid] = {
      nightLength: num(/nightLength = ([\d.]+)f/),
      chestKillEvery: parseInt(block.match(/chestKillEvery = (\d+)/)[1], 10),
      finalWaveCount: parseInt(block.match(/finalWaveCount = (\d+)/)[1], 10),
      scalingMul: num(/scalingMul = ([\d.]+)f/),
      bands,
    };
  }
  const webAreas = Array.isArray(AREAS) ? AREAS : Object.values(AREAS);
  assert.equal(Object.keys(csAreas).length, webAreas.length, 'area roster sizes differ');
  for (const a of webAreas) {
    const c = csAreas[a.id];
    assert.ok(c, `area ${a.id} missing in Unity BalanceFactory`);
    for (const f of ['nightLength', 'chestKillEvery', 'finalWaveCount', 'scalingMul']) {
      assert.equal(c[f], a[f], `area ${a.id} ${f}: web=${a[f]} unity=${c[f]}`);
    }
    const wb = a.spawnBands || a.bands || [];
    assert.equal(c.bands.length, wb.length, `area ${a.id} band count differs`);
    wb.forEach((w1, j) => {
      const c1 = c.bands[j];
      for (const f of ['from', 'to', 'rate']) {
        assert.equal(c1[f], w1[f], `area ${a.id} band${j} ${f}: web=${w1[f]} unity=${c1[f]}`);
      }
      assert.deepEqual(c1.pool, w1.pool, `area ${a.id} band${j} pool differs`);
    });
  }
});
