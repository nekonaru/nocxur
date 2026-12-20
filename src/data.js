// Balance data for Nocxur: every number that tunes gameplay lives here,
// never inside system code.

export const CAPS = {
  enemies: 300,
  projectiles: 150,
  enemyBullets: 100,
  damageTexts: 30,
  summons: 6,
  mines: 24,
};

export const STAT_LIMITS = {
  cooldownMul: [0.4, 2.5],
  projectileCount: [1, 12],
  pierce: [0, 10],
  areaMul: [0.5, 2.5],
  lifesteal: [0, 0.05],
  critChance: [0, 0.6],
  summons: [0, 6],
  chainJumps: [1, 8],
  armor: [0, 15],
};

// Base player movement speed before character and passive modifiers.
export const PLAYER_BASE_SPEED = 168;

// Shared run timing and event thresholds, kept out of system code.
export const TIMING = {
  dashCooldown: 6,
  dashDuration: 0.18,
  fogAt: 180,
  merchantAt: 300,
  meteorAt: 360,
  blessingAt: 420,
  dawnAt: 480,
  meteorDamageBase: 18,
  meteorDamagePerMinute: 2,
  classPointAt: 300,
};

export function resolveStat(id, base, add, mul) {
  const lim = STAT_LIMITS[id];
  const value = (base + add) * mul;
  if (!lim) return value;
  return Math.min(lim[1], Math.max(lim[0], value));
}

export function xpForLevel(level) {
  return Math.floor(5 + 4 * level + 0.35 * level * level);
}

export function damageAfterArmor(rawDamage, armor) {
  return Math.max(1, rawDamage - armor);
}

export const MAX_WEAPON_LEVEL = 8;
export const MAX_PASSIVE_LEVEL = 5;
export const WEAPON_SLOTS = 5;
export const PASSIVE_SLOTS = 5;
export const RELIC_SLOTS = 2;

export const CHARACTERS = {
  lira: {
    id: 'lira',
    name: 'Lira',
    titleKey: 'char_lira_title',
    weapon: 'lightArrow',
    passiveKey: 'char_lira_passive',
    mods: { maxHp: 0, speed: 1.0, dashCdMul: 1.0, passiveAreaPer5Levels: 0.1 },
    color: '#5ee6e6',
  },
  brann: {
    id: 'brann',
    name: 'Brann',
    titleKey: 'char_brann_title',
    weapon: 'earthOrbit',
    passiveKey: 'char_brann_passive',
    mods: { maxHp: 40, speed: 0.95, dashCdMul: 1.0, armor: 1, hitInvuln: 0.5 },
    color: '#f6c453',
  },
  sefa: {
    id: 'sefa',
    name: 'Sefa',
    titleKey: 'char_sefa_title',
    weapon: 'chainLightning',
    passiveKey: 'char_sefa_passive',
    mods: { maxHp: -20, speed: 1.15, dashCdMul: 0.7 },
    color: '#b78cff',
  },
};

export const ENEMIES = {
  shadow: { id: 'shadow', hp: 10, speed: 145, damage: 5, xp: 1, radius: 13, behavior: 'chase' },
  bat: { id: 'bat', hp: 6, speed: 185, damage: 4, xp: 1, radius: 11, behavior: 'zigzag' },
  golem: { id: 'golem', hp: 60, speed: 90, damage: 12, xp: 4, radius: 22, behavior: 'chase' },
  archer: { id: 'archer', hp: 14, speed: 120, damage: 6, xp: 3, radius: 13, behavior: 'ranged', range: 300, shootCd: 3 },
  charger: { id: 'charger', hp: 18, speed: 140, damage: 15, xp: 3, radius: 15, behavior: 'charger' },
  bomber: { id: 'bomber', hp: 14, speed: 165, damage: 18, xp: 2, radius: 14, behavior: 'chase' },
  brute: { id: 'brute', hp: 220, speed: 70, damage: 20, xp: 6, radius: 26, behavior: 'chase', armor: 3 },
  spitter: { id: 'spitter', hp: 20, speed: 110, damage: 10, xp: 3, radius: 13, behavior: 'ranged', range: 340, shootCd: 3.4 },
  wisp: { id: 'wisp', hp: 10, speed: 170, damage: 8, xp: 3, radius: 11, behavior: 'weave' },
  splitter: { id: 'splitter', hp: 34, speed: 105, damage: 10, xp: 2, radius: 18, behavior: 'chase' },
  necromancer: { id: 'necromancer', hp: 30, speed: 95, damage: 9, xp: 5, radius: 15, behavior: 'ranged', range: 320, shootCd: 3.2, summonEvery: 7 },
  eliteCharger: { id: 'eliteCharger', hp: 400, speed: 140, damage: 20, xp: 0, radius: 30, behavior: 'charger', elite: true },
  eliteSummoner: { id: 'eliteSummoner', hp: 380, speed: 110, damage: 16, xp: 0, radius: 28, behavior: 'ranged', range: 340, shootCd: 2.4, elite: true, summonEvery: 6 },
  eliteTank: { id: 'eliteTank', hp: 520, speed: 90, damage: 22, xp: 0, radius: 34, behavior: 'chase', elite: true },
  eliteBatQueen: { id: 'eliteBatQueen', hp: 360, speed: 200, damage: 14, xp: 0, radius: 26, behavior: 'zigzag', elite: true },
  boss: { id: 'boss', hp: 4000, speed: 100, damage: 25, xp: 0, radius: 46, behavior: 'boss' },
};

export function scaledEnemyStats(typeId, minute, areaMul = 1) {
  const base = ENEMIES[typeId];
  return {
    ...base,
    hp: base.hp * (1 + 0.10 * minute) * areaMul,
    damage: base.damage * (1 + 0.05 * minute) * Math.sqrt(areaMul),
  };
}

export const WEAPONS = {
  lightArrow: {
    id: 'lightArrow', element: 'light', form: 'projectile',
    damage: 12, cooldown: 0.8, count: 1, pierce: 0, area: 1, speed: 520, life: 1.2, bounce: 0,
    pairedPassive: 'twinEcho',
  },
  flameBolt: {
    id: 'flameBolt', element: 'fire', form: 'projectile',
    damage: 18, cooldown: 1.4, count: 1, pierce: 0, area: 1.1, speed: 440, life: 1.4, bounce: 0,
    pairedPassive: 'fireGauntlet',
  },
  earthOrbit: {
    id: 'earthOrbit', element: 'earth', form: 'orbit',
    damage: 9, cooldown: 0.5, count: 2, pierce: 99, area: 1.5, orbitRadius: 66, orbitSpeed: 2.4,
    pairedPassive: 'runeMirror',
  },
  chainLightning: {
    id: 'chainLightning', element: 'lightning', form: 'chain',
    damage: 14, cooldown: 1.6, count: 3, pierce: 0, area: 1, range: 340, jumps: 3,
    pairedPassive: 'hourglass',
  },
  dewAura: {
    id: 'dewAura', element: 'water', form: 'aura',
    damage: 5, cooldown: 0.8, count: 1, pierce: 99, area: 1.6, radius: 88,
    pairedPassive: 'dawnLeaf',
  },
  runeMine: {
    id: 'runeMine', element: 'earth', form: 'mine',
    damage: 24, cooldown: 2.2, count: 1, pierce: 0, area: 1.3, radius: 62, trigger: 44, life: 14,
    pairedPassive: 'oldCrystal',
  },
  zephyrBlade: {
    id: 'zephyrBlade', element: 'wind', form: 'projectile',
    damage: 9, cooldown: 0.5, count: 1, pierce: 1, area: 1, speed: 640, life: 0.9, bounce: 0,
    pairedPassive: 'windBoots',
  },
  tidalBolt: {
    id: 'tidalBolt', element: 'water', form: 'projectile',
    damage: 10, cooldown: 0.9, count: 1, pierce: 0, area: 1, speed: 480, life: 1.1, bounce: 0,
    pairedPassive: 'magnetStone',
  },
  stormOrbit: {
    id: 'stormOrbit', element: 'lightning', form: 'orbit',
    damage: 7, cooldown: 0.5, count: 2, pierce: 99, area: 1.4, orbitRadius: 72, orbitSpeed: 2.6,
    pairedPassive: 'hourglass',
  },
  stoneChain: {
    id: 'stoneChain', element: 'earth', form: 'chain',
    damage: 16, cooldown: 1.8, count: 3, pierce: 0, area: 1, range: 330, jumps: 3,
    pairedPassive: 'moonArmor',
  },
  galeAura: {
    id: 'galeAura', element: 'wind', form: 'aura',
    damage: 6, cooldown: 0.7, count: 1, pierce: 99, area: 1.5, radius: 95,
    pairedPassive: 'windBoots',
  },
  dawnChain: {
    id: 'dawnChain', element: 'light', form: 'chain',
    damage: 11, cooldown: 1.5, count: 4, pierce: 0, area: 1, range: 360, jumps: 4,
    pairedPassive: 'dawnLeaf',
  },
  emberMine: {
    id: 'emberMine', element: 'fire', form: 'mine',
    damage: 26, cooldown: 2.4, count: 1, pierce: 0, area: 1.4, radius: 66, trigger: 46, life: 14,
    pairedPassive: 'oldCrystal',
  },
  cometMortar: {
    id: 'cometMortar', element: 'fire', form: 'mortar', damage: 30, cooldown: 2.6, count: 1, pierce: 0, area: 1.2, speed: 430, life: 1.6, radius: 80, pairedPassive: 'fireGauntlet',
  },
  galeBoomer: {
    id: 'galeBoomer', element: 'wind', form: 'boomerang', damage: 15, cooldown: 1.15, count: 1, pierce: 99, area: 1.1, speed: 560, life: 1.5, pairedPassive: 'windBoots',
  },
  frostFan: {
    id: 'frostFan', element: 'ice', form: 'projectile', damage: 8, cooldown: 0.45, count: 1, pierce: 1, area: 1, speed: 600, life: 0.9, pairedPassive: 'critStone',
  },
};

export function weaponLevelStats(weaponId, level) {
  const w = WEAPONS[weaponId];
  const lv = Math.max(1, Math.min(MAX_WEAPON_LEVEL, level));
  const bonusProjectiles = [3, 5, 7].filter((t) => lv >= t).length;
  return {
    ...w,
    level: lv,
    damage: w.damage * (1 + 0.24 * (lv - 1)),
    cooldown: w.cooldown * Math.max(0.55, 1 - 0.05 * (lv - 1)),
    count: w.form === 'projectile' ? w.count + bonusProjectiles : w.count + Math.floor((lv - 1) / 2),
    jumps: w.jumps ? w.jumps + Math.floor((lv - 1) / 3) : 0,
    pierce: w.pierce === 99 ? 99 : w.pierce + (lv >= 6 ? 1 : 0),
    area: w.area * (1 + 0.06 * (lv - 1)),
    radius: (w.radius || 0) * (1 + 0.06 * (lv - 1)),
  };
}

export const PASSIVES = {
  ironHeart: { id: 'ironHeart', perLevel: { maxHp: 20 } },
  windBoots: { id: 'windBoots', perLevel: { speedMul: 0.08 } },
  magnetStone: { id: 'magnetStone', perLevel: { magnetMul: 0.3 } },
  fireGauntlet: { id: 'fireGauntlet', perLevel: { damageMul: 0.10 } },
  hourglass: { id: 'hourglass', perLevel: { cooldownAdd: -0.08 } },
  moonArmor: { id: 'moonArmor', perLevel: { armor: 1 } },
  dawnLeaf: { id: 'dawnLeaf', perLevel: { regen: 0.4 } },
  runeMirror: { id: 'runeMirror', perLevel: { areaMul: 0.12 } },
  oldCrystal: { id: 'oldCrystal', perLevel: { durationMul: 0.15 } },
  twinEcho: { id: 'twinEcho', perLevel: { projectileAdd: 1 } },
  critStone: { id: 'critStone', perLevel: { critChance: 0.05 } },
  bloodChalice: { id: 'bloodChalice', perLevel: { lifesteal: 0.01 } },
  wisdomOrb: { id: 'wisdomOrb', perLevel: { xpMul: 0.08 } },
  critCharm: { id: 'critCharm', perLevel: { critDamage: 0.15 } },
  greedOrb: { id: 'greedOrb', perLevel: { coinMul: 0.12 } },
};

export const EVOLUTIONS = {
  lightArrow: { nameKey: 'evo_holyRain', damageMul: 2.0, countAdd: 2, descKey: 'evo_holyRain_desc' },
  flameBolt: { nameKey: 'evo_rainOfLight', damageMul: 2.0, countAdd: 2, descKey: 'evo_rainOfLight_desc' },
  earthOrbit: { nameKey: 'evo_eclipseRing', damageMul: 1.8, areaMul: 1.5, descKey: 'evo_eclipseRing_desc' },
  chainLightning: { nameKey: 'evo_endlessStorm', damageMul: 1.7, cooldownMul: 0.6, descKey: 'evo_endlessStorm_desc' },
  dewAura: { nameKey: 'evo_smallSun', damageMul: 2.2, healOnTick: 0.03, descKey: 'evo_smallSun_desc' },
  runeMine: { nameKey: 'evo_runeField', damageMul: 1.8, chainExplode: true, descKey: 'evo_runeField_desc' },
  zephyrBlade: { nameKey: 'evo_tempestFan', damageMul: 1.9, countAdd: 1, descKey: 'evo_tempestFan_desc' },
  tidalBolt: { nameKey: 'evo_tidalLance', damageMul: 2.0, countAdd: 1, descKey: 'evo_tidalLance_desc' },
  stormOrbit: { nameKey: 'evo_tempestCrown', damageMul: 1.9, areaMul: 1.4, descKey: 'evo_tempestCrown_desc' },
  stoneChain: { nameKey: 'evo_mountainChain', damageMul: 1.8, cooldownMul: 0.7, descKey: 'evo_mountainChain_desc' },
  galeAura: { nameKey: 'evo_skyCyclone', damageMul: 2.1, areaMul: 1.5, descKey: 'evo_skyCyclone_desc' },
  dawnChain: { nameKey: 'evo_dawnVerdict', damageMul: 1.8, cooldownMul: 0.65, descKey: 'evo_dawnVerdict_desc' },
  emberMine: { nameKey: 'evo_hellforgeField', damageMul: 1.9, descKey: 'evo_hellforgeField_desc' },
  cometMortar: { nameKey: 'evo_cometFall', damageMul: 1.9, areaMul: 1.3, descKey: 'evo_cometFall_desc' },
  galeBoomer: { nameKey: 'evo_returningGale', damageMul: 1.9, countAdd: 1, descKey: 'evo_returningGale_desc' },
  frostFan: { nameKey: 'evo_frostTempest', damageMul: 1.9, countAdd: 1, descKey: 'evo_frostTempest_desc' },
};

export const FUSIONS = {
  'fire|water': { element: 'steam', nameKey: 'fusion_steam' },
  'earth|fire': { element: 'lava', nameKey: 'fusion_lava' },
  'fire|light': { element: 'solar', nameKey: 'fusion_solar' },
  'fire|wind': { element: 'emberStorm', nameKey: 'fusion_emberStorm' },
  'water|wind': { element: 'ice', nameKey: 'fusion_ice' },
  'lightning|water': { element: 'storm', nameKey: 'fusion_storm' },
  'earth|light': { element: 'crystal', nameKey: 'fusion_crystal' },
  'lightning|wind': { element: 'tempest', nameKey: 'fusion_tempest' },
};

export function fusionKey(a, b) {
  return [a, b].sort().join('|');
}

export const ELEMENT_STATUS = {
  fire: 'burn',
  water: 'wet',
  earth: 'hindered',
  wind: 'knocked',
  lightning: 'shocked',
  light: 'dazzled',
  ice: 'frozen',
  lava: 'burn',
  steam: 'confused',
  solar: 'burn',
  emberStorm: 'burn',
  storm: 'shocked',
  crystal: 'hindered',
  tempest: 'knocked',
};

export const TRIALS = [
  { id: 'none', rewardMul: 1, enemySpeedMul: 1, enemyHpMul: 1 },
  { id: 'swiftNight', rewardMul: 1.5, enemySpeedMul: 1.15, enemyHpMul: 1 },
  { id: 'thickHides', rewardMul: 1.5, enemySpeedMul: 1, enemyHpMul: 1.25 },
  { id: 'hungryDark', rewardMul: 1.8, enemySpeedMul: 1.1, enemyHpMul: 1.15 },
  { id: 'glassLantern', rewardMul: 1.8, enemySpeedMul: 1, enemyHpMul: 1, playerHpMul: 0.75 },
  { id: 'endlessHorde', rewardMul: 2.0, enemySpeedMul: 1, enemyHpMul: 1, spawnMul: 1.3 },
];

export const AREAS = {
  hutanSenja: {
    id: 'hutanSenja',
    nameKey: 'area_hutanSenja',
    nightLength: 600,
    chestKillEvery: 200,
    finalWaveCount: 30,
    scalingMul: 1,
    groundA: '#16202e',
    groundB: '#101826',
    spawnBands: [
      { from: 0, to: 60, rate: 1.6, pool: ['shadow'] },
      { from: 60, to: 180, rate: 3.6, pool: ['shadow', 'bat'] },
      { from: 180, to: 300, rate: 6, pool: ['shadow', 'bat', 'golem', 'archer'] },
      { from: 300, to: 480, rate: 8.8, pool: ['shadow', 'bat', 'golem', 'archer', 'charger', 'bomber', 'brute', 'spitter', 'wisp', 'splitter', 'necromancer'] },
      { from: 480, to: 600, rate: 12.8, pool: ['shadow', 'bat', 'golem', 'archer', 'charger', 'bomber', 'brute', 'spitter', 'wisp', 'splitter', 'necromancer'] },
    ],
  },
  reruntuhanKristal: {
    id: 'reruntuhanKristal',
    nameKey: 'area_reruntuhan',
    nightLength: 600,
    chestKillEvery: 180,
    finalWaveCount: 36,
    scalingMul: 1.3,
    groundA: '#241a33',
    groundB: '#1a1226',
    spawnBands: [
      { from: 0, to: 120, rate: 3.2, pool: ['shadow', 'bat', 'charger'] },
      { from: 120, to: 300, rate: 6.4, pool: ['shadow', 'bat', 'golem', 'archer', 'charger', 'bomber', 'brute', 'spitter', 'wisp', 'splitter', 'necromancer'] },
      { from: 300, to: 480, rate: 9.6, pool: ['shadow', 'bat', 'golem', 'archer', 'charger', 'bomber', 'brute', 'spitter', 'wisp', 'splitter', 'necromancer'] },
      { from: 480, to: 600, rate: 14.4, pool: ['shadow', 'bat', 'golem', 'archer', 'charger', 'bomber', 'brute', 'spitter', 'wisp', 'splitter', 'necromancer'] },
    ],
  },
  danauCermin: {
    id: 'danauCermin',
    nameKey: 'area_danauCermin',
    nightLength: 600,
    chestKillEvery: 160,
    finalWaveCount: 42,
    scalingMul: 1.55,
    groundA: '#12242c',
    groundB: '#0d1a20',
    spawnBands: [
      { from: 0, to: 120, rate: 4, pool: ['shadow', 'bat', 'splitter'] },
      { from: 120, to: 300, rate: 7.2, pool: ['shadow', 'bat', 'splitter', 'golem', 'archer', 'charger'] },
      { from: 300, to: 480, rate: 10.4, pool: ['shadow', 'bat', 'splitter', 'golem', 'archer', 'charger', 'bomber', 'brute', 'spitter', 'wisp'] },
      { from: 480, to: 600, rate: 15.2, pool: ['shadow', 'bat', 'splitter', 'golem', 'archer', 'charger', 'bomber', 'brute', 'spitter', 'wisp'] },
    ],
  },
  kawahBara: {
    id: 'kawahBara',
    nameKey: 'area_kawahBara',
    nightLength: 600,
    chestKillEvery: 140,
    finalWaveCount: 48,
    scalingMul: 1.6,
    groundA: '#2b1610',
    groundB: '#1d0f0b',
    spawnBands: [
      { from: 0, to: 120, rate: 4.8, pool: ['shadow', 'bat'] },
      { from: 120, to: 300, rate: 8, pool: ['shadow', 'golem', 'charger', 'bomber', 'splitter', 'necromancer'] },
      { from: 300, to: 480, rate: 11.2, pool: ['shadow', 'golem', 'archer', 'charger', 'bomber', 'brute', 'spitter', 'wisp', 'splitter', 'necromancer'] },
      { from: 480, to: 600, rate: 16.8, pool: ['shadow', 'bat', 'golem', 'archer', 'charger', 'bomber', 'brute', 'spitter', 'wisp', 'splitter', 'necromancer'] },
    ],
  },
};

export function dailySeed(date = new Date()) {
  return date.getFullYear() * 10000 + (date.getMonth() + 1) * 100 + date.getDate();
}

export function spawnBandFor(area, t) {
  const bands = AREAS[area].spawnBands;
  for (const band of bands) {
    if (t >= band.from && t < band.to) return band;
  }
  return bands[bands.length - 1];
}

export const ELITE_SCHEDULE = [
  { at: 120, type: 'eliteCharger', nameKey: 'elite_ashKnight' },
  { at: 240, type: 'eliteSummoner', nameKey: 'elite_mistWitch' },
  { at: 360, type: 'eliteTank', nameKey: 'elite_crackedGolem' },
  { at: 480, type: 'eliteBatQueen', nameKey: 'elite_batQueen' },
];

const RESEARCH_BRANCHES = [
  { branch: 'vitality', stat: 'maxHp', perTier: 5, baseCost: 30 },
  { branch: 'power', stat: 'damageMul', perTier: 0.03, baseCost: 40 },
  { branch: 'magnet', stat: 'magnetMul', perTier: 0.08, baseCost: 25 },
  { branch: 'luck', stat: 'luck', perTier: 0.05, baseCost: 45 },
  { branch: 'speed', stat: 'speedMul', perTier: 0.02, baseCost: 30 },
  { branch: 'armor', stat: 'armor', perTier: 1, baseCost: 50 },
  { branch: 'regen', stat: 'regen', perTier: 0.1, baseCost: 35 },
  { branch: 'duration', stat: 'durationMul', perTier: 0.05, baseCost: 30 },
];

export const RESEARCH_NODES = RESEARCH_BRANCHES.flatMap((b) =>
  [1, 2, 3, 4, 5].map((tier) => ({
    id: `${b.branch}_${tier}`,
    branch: b.branch,
    tier,
    stat: b.stat,
    perTier: b.perTier,
    cost: Math.round(b.baseCost * Math.pow(1.5, tier - 1)),
  })),
);

export const RELICS = [
  { id: 'dashTrail', gradeWeights: [50, 30, 15, 5] },
  { id: 'killExplode', gradeWeights: [55, 28, 12, 5] },
  { id: 'manaHarvest', gradeWeights: [50, 32, 13, 5] },
  { id: 'thornWard', gradeWeights: [60, 25, 11, 4] },
  { id: 'eliteSense', gradeWeights: [60, 25, 10, 5] },
  { id: 'greedSigil', gradeWeights: [45, 35, 15, 5] },
  { id: 'secondWind', gradeWeights: [70, 20, 8, 2] },
  { id: 'runeOfEmbers', gradeWeights: [55, 30, 11, 4], rune: true },
  { id: 'runeOfTides', gradeWeights: [55, 30, 11, 4], rune: true },
  { id: 'runeOfDawn', gradeWeights: [65, 24, 9, 2], rune: true },
  { id: 'xpSurge', gradeWeights: [55, 30, 11, 4] },
  { id: 'armorPlating', gradeWeights: [55, 30, 11, 4] },
  { id: 'dashEcho', gradeWeights: [60, 26, 10, 4], rune: true },
  { id: 'soulLantern', gradeWeights: [55, 30, 11, 4], rune: true },
  { id: 'frostWard', gradeWeights: [60, 25, 11, 4] },
  { id: 'soulSiphon', gradeWeights: [55, 30, 11, 4] },
  { id: 'phoenixFeather', gradeWeights: [70, 20, 8, 2] },
  { id: 'glassCannon', gradeWeights: [55, 30, 11, 4] },
];

export const RELIC_GRADES = ['common', 'rare', 'epic', 'legendary'];
export const RELIC_GRADE_MUL = [1, 1.4, 1.9, 2.6];

export const MERCHANT_ITEMS = [
  { id: 'healFull', price: 40 },
  { id: 'magnetAll', price: 35 },
  { id: 'bombClear', price: 60 },
  { id: 'relicRandom', price: 120 },
];

export const BLESSINGS = [
  { id: 'blessSpeed', duration: 60 },
  { id: 'blessDamage', duration: 60 },
  { id: 'blessRegen', duration: 60 },
];

export const ULTIMATES = {
  lira: { nameKey: 'ult_lira', conditions: ['hasLightWeapon', 'manaBalls50', 'clearHutan'] },
  brann: { nameKey: 'ult_brann', conditions: ['hasOrbitWeapon', 'kills500', 'clearHutan'] },
  sefa: { nameKey: 'ult_sefa', conditions: ['hasChainWeapon', 'manaBalls50', 'clearHutan'] },
};
