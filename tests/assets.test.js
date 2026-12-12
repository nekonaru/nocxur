import { test } from 'node:test';
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';

const REQUIRED = [
  'assets/cc0/player_lira.png',
  'assets/cc0/player_brann.png',
  'assets/cc0/player_sefa.png',
  'assets/cc0/enemy_shadow.png',
  'assets/cc0/enemy_bat.png',
  'assets/cc0/enemy_golem.png',
  'assets/cc0/enemy_archer.png',
  'assets/cc0/enemy_charger.png',
  'assets/cc0/enemy_boss.png',
  'assets/cc0/merchant.png',
  'assets/cc0/chest.png',
  'assets/cc0/potion.png',
  'assets/cc0/floor_hutan.png',
  'assets/cc0/floor_hutan2.png',
  'assets/cc0/floor_ruin.png',
  'assets/cc0/floor_ruin2.png',
  'assets/cc0/LICENSE-kenney-tiny-dungeon.txt',
  'assets/ASSET_LICENSES.md',
  'unity/Assets/_Game/Resources/CC0/player_lira.png',
  'assets/cc0/sheets/zombie.png',
  'assets/cc0/sheets/blue_zombie.png',
  'assets/cc0/sheets/skeleton_hat.png',
  'assets/cc0/sheets/goldbeard.png',
  'assets/cc0/sheets/LICENSE-undead-pirate.txt',
  'unity/Assets/_Game/Resources/CC0/sheets/goldbeard.png',
];

test('cc0 sprite files ship with the game and the Unity port', () => {
  for (const rel of REQUIRED) {
    assert.ok(existsSync(rel), `missing ${rel}`);
    assert.ok(readFileSync(rel).length > 0, `empty ${rel}`);
  }
});

test('cc0 license file names the CC0 terms', () => {
  const text = readFileSync('assets/cc0/LICENSE-kenney-tiny-dungeon.txt', 'utf8');
  assert.match(text, /CC0|Creative Commons/);
});
