// Local save with version, checksum, and tamper detection. No network, no accounts.

export const SAVE_KEY = 'nocxur_save_v1';
export const SAVE_KEY_BACKUP = 'nocxur_save_v1_backup';

export function defaultSave() {
  return {
    version: 1,
    coins: 0,
    researchPoints: 0,
    researchOwned: {},
    classPoints: 0,
    classPaths: {},
    unlockedCharacters: ['lira'],
    areasCleared: [],
    areaBest: {},
    journal: [],
    bookSeen: ['lightArrow'],
    bookmarksFusion: [],
    settings: {
      lang: 'id',
      sound: true,
      dashEnabled: true,
      vibration: true,
      musicVol: 0.7,
      sfxVol: 0.8,
      shake: true,
      showDamage: true,
      colorblind: false,
      music: true,
      joystickSize: 1,
      textScale: 1,
      fpsCap: 60,
      effectQuality: 'full',
    },
    stats: { runs: 0, kills: 0, wins: 0 },
    deaths: [],
    tutorialDone: false,
  };
}

export function checksum(text) {
  let hash = 0x811c9dc5;
  for (let i = 0; i < text.length; i++) {
    hash ^= text.charCodeAt(i);
    hash = Math.imul(hash, 0x01000193) >>> 0;
  }
  return hash.toString(16).padStart(8, '0');
}

export function serializeSave(save) {
  const payload = JSON.stringify(save);
  return JSON.stringify({ payload, checksum: checksum(payload) });
}

export function deserializeSave(raw) {
  try {
    const wrapped = JSON.parse(raw);
    if (!wrapped || typeof wrapped.payload !== 'string') return null;
    if (checksum(wrapped.payload) !== wrapped.checksum) return null;
    const save = JSON.parse(wrapped.payload);
    if (!save || save.version !== 1) return null;
    return { ...defaultSave(), ...save, settings: { ...defaultSave().settings, ...(save.settings || {}) } };
  } catch {
    return null;
  }
}

export class MemoryStorage {
  constructor() { this.map = new Map(); }
  getItem(key) { return this.map.has(key) ? this.map.get(key) : null; }
  setItem(key, value) { this.map.set(key, String(value)); }
  removeItem(key) { this.map.delete(key); }
}

export function browserStorage() {
  try {
    if (typeof localStorage !== 'undefined') return localStorage;
  } catch {
    // storage may be blocked (private mode); fall back to memory
  }
  return new MemoryStorage();
}

export function loadSave(storage) {
  const raw = storage.getItem(SAVE_KEY);
  if (raw) {
    const save = deserializeSave(raw);
    if (save) return save;
    const backupRaw = storage.getItem(SAVE_KEY_BACKUP);
    const backup = backupRaw ? deserializeSave(backupRaw) : null;
    if (backup) return backup;
  }
  return defaultSave();
}

export function persistSave(storage, save) {
  try {
    const current = storage.getItem(SAVE_KEY);
    if (current && deserializeSave(current)) storage.setItem(SAVE_KEY_BACKUP, current);
    storage.setItem(SAVE_KEY, serializeSave(save));
  } catch {
    // storage full or blocked: the run continues without persisting
  }
}
