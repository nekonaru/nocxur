import { test } from 'node:test';
import assert from 'node:assert/strict';
import {
  MemoryStorage, defaultSave, deserializeSave, loadSave, persistSave, serializeSave,
} from '../src/save.js';

test('save round trips through storage', () => {
  const storage = new MemoryStorage();
  const save = defaultSave();
  save.coins = 1234;
  save.settings.lang = 'en';
  persistSave(storage, save);
  const loaded = loadSave(storage);
  assert.equal(loaded.coins, 1234);
  assert.equal(loaded.settings.lang, 'en');
});

test('tampered save payload is rejected', () => {
  const save = defaultSave();
  save.coins = 10;
  const raw = serializeSave(save);
  const tampered = raw.replace('coins\\":10', 'coins\\":99999');
  assert.notEqual(tampered, raw);
  assert.equal(deserializeSave(tampered), null);
});

test('garbage input yields null, missing key yields defaults', () => {
  assert.equal(deserializeSave('not json at all'), null);
  const loaded = loadSave(new MemoryStorage());
  assert.equal(loaded.version, 1);
  assert.equal(loaded.coins, 0);
});

test('persist save tolerates storage failures', () => {
  const storage = { getItem: () => null, setItem: () => { throw new Error('quota'); } };
  assert.doesNotThrow(() => persistSave(storage, defaultSave()));
});
