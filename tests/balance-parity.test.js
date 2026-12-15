import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { WEAPONS, ENEMIES } from '../src/data.js';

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
