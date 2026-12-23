// Nocxur browser client: screens, HUD, card overlays, loop, and save wiring.
// The simulation module owns all gameplay rules; this file only translates
// input into sim calls and sim state into DOM and canvas.

import {
  AREAS, CHARACTERS, EVOLUTIONS, FUSIONS, MERCHANT_ITEMS, PASSIVES, RELICS, RESEARCH_NODES, TRIALS, WEAPONS, dailySeed,
} from '../data.js';
import { Sim } from '../sim.js';
import { browserStorage, loadSave, persistSave } from '../save.js';
import { t } from './strings.js';
import { Renderer, elementColor, setColorblindSafe } from './render.js';
import { InputState } from './input.js';
import { SoundBank } from './audio.js';

const $ = (id) => document.getElementById(id);
const canvas = $('game');
const ctx = canvas.getContext('2d');
ctx.imageSmoothingEnabled = false;

const storage = browserStorage();
let save = loadSave(storage);
const persist = () => persistSave(storage, save);
const lang = () => save.settings.lang || 'id';
const T = (key) => t(lang(), key);

const renderer = new Renderer();
const input = new InputState(canvas);
const sound = new SoundBank();
sound.enabled = save.settings.sound !== false;
sound.setVolumes(save.settings.musicVol ?? 0.7, save.settings.sfxVol ?? 0.8);
setColorblindSafe(save.settings.colorblind === true);
input.stickSize = save.settings.joystickSize || 1;
input.onPause = () => togglePause();

let sim = null;
let selectedCharacter = 'lira';
let selectedArea = 'hutanSenja';
let selectedTrial = 'none';
let shownCardsFor = null;
let shownRelicsFor = null;
let merchantOpen = false;
let appliedResults = null;
let lastLogIndex = 0;
let lastHp = 100;
let shakeImpulse = 0;
let lastTextIdSeen = 0;
let lastHitSoundAt = 0;
let lastBeatAt = 0;
let lastCastSoundAt = 0;
let lastCastIds = new Set();
let lastCoinsSound = 0;
let dashWasReady = true;
let ultWasReady = false;
let fpsFrames = 0;
let fpsAccum = 0;
let lastKillHundred = 0;
let lastTextSim = null;
let snapshotMark = 0;
let resultShown = false;
let hitStopUntil = 0;
let dailyRun = false;

const RESTORE_KEY = 'nocxur_restore_v1';
let rotateDismissed = false;

let viewW = 0, viewH = 0, renderDpr = 1;
function resize() {
  renderDpr = save.settings.effectQuality === 'minimal' ? 1 : Math.min(window.devicePixelRatio || 1, 2);
  viewW = window.innerWidth;
  viewH = window.innerHeight;
  canvas.width = Math.round(viewW * renderDpr);
  canvas.height = Math.round(viewH * renderDpr);
  canvas.style.width = `${viewW}px`;
  canvas.style.height = `${viewH}px`;
  ctx.imageSmoothingEnabled = false;
  updateRotateHint();
}
window.addEventListener('resize', resize);
resize();

function updateRotateHint() {
  const el = $('rotateHint');
  if (!el) return;
  el.hidden = rotateDismissed || window.innerWidth >= window.innerHeight;
}
$('rotateContinue').addEventListener('click', () => { rotateDismissed = true; updateRotateHint(); });

function applyTextScale() {
  document.documentElement.style.setProperty('--textscale', String(save.settings.textScale || 1));
}
applyTextScale();

function researchEffects() {
  const effects = {};
  for (const node of RESEARCH_NODES) {
    const tier = save.researchOwned[node.id] || 0;
    if (tier > 0) effects[node.stat] = (effects[node.stat] || 0) + node.perTier * tier;
  }
  return effects;
}

function readRestore() {
  try {
    const raw = storage.getItem(RESTORE_KEY);
    if (!raw) return null;
    const snap = JSON.parse(raw);
    if (!snap || snap.version !== 1) return null;
    return snap;
  } catch {
    return null;
  }
}

function writeRestorePoint() {
  if (!sim || sim.state === 'won' || sim.state === 'lost') return;
  const snap = {
    version: 1,
    character: sim.character.id,
    area: sim.area.id,
    trial: sim.trial.id,
    seed: sim.seed,
    time: Math.floor(sim.time),
    level: sim.level,
    xp: sim.xp,
    kills: sim.kills,
    mana: Math.round(sim.mana),
    runCoins: sim.runCoins,
    hp: Math.round(sim.player.hp),
    x: Math.round(sim.player.x),
    y: Math.round(sim.player.y),
    weapons: sim.weapons.map((w) => ({ id: w.id, level: w.level, evolved: w.evolved })),
    passives: { ...sim.passives },
    relics: sim.relics.map((r) => ({ ...r })),
    elitesSpawned: [...sim.elitesSpawned],
    bossSpawned: sim.bossSpawned,
    bossDefeated: sim.bossDefeated,
    finalWaveSpawned: sim.finalWaveSpawned,
  };
  try { storage.setItem(RESTORE_KEY, JSON.stringify(snap)); } catch { /* storage full or blocked */ }
}

function clearRestore() {
  try { storage.removeItem(RESTORE_KEY); } catch { /* ignore */ }
}

function newSim(seed, characterId, areaId, trialId) {
  const s = new Sim({ characterId, areaId, trialId, seed, meta: save });
  s.applyResearchEffects(researchEffects());
  // class path bonus: simple permanent stat bump per character path owned
  const path = save.classPaths[characterId] || 0;
  if (path > 0) {
    s.player.maxHp += path * 5;
    s.player.hp = s.player.maxHp;
  }
  return s;
}

function startRun(restoreSnap = null, seedOverride = null) {
  sound.ensure();
  if (save.settings.music !== false) sound.startMusic();
  if (restoreSnap) {
    sim = newSim(restoreSnap.seed, restoreSnap.character, restoreSnap.area, restoreSnap.trial);
    sim.applyRestore(restoreSnap);
  } else {
    const seed = seedOverride || ((Date.now() % 100000000) + 1);
    sim = newSim(seed, selectedCharacter, selectedArea, selectedTrial);
    if (!save.tutorialDone) sim.player.invuln = 10;
  }
  dailyRun = sim.seed === dailySeed();
  appliedResults = null;
  resultShown = false;
  shownCardsFor = null;
  shownRelicsFor = null;
  merchantOpen = false;
  lastLogIndex = 0;
  lastHp = sim.player.hp;
  snapshotMark = Math.floor(sim.time / 60);
  hideAllOverlays();
  $('menu').hidden = true;
  $('panel').hidden = true;
  $('hud').hidden = false;
  $('touchBtns').hidden = false;
  $('touchBtns').style.display = save.settings.dashEnabled === false ? 'none' : '';
  updateMenuWallet();
}

function hideAllOverlays() {
  $('cards').hidden = true;
  $('result').hidden = true;
  $('pauseOv').hidden = true;
  merchantOpen = false;
}

function showMenu() {
  sound.stopMusic();
  sim = null;
  hideAllOverlays();
  $('hud').hidden = true;
  $('touchBtns').hidden = true;
  $('menu').hidden = false;
  $('panel').hidden = true;
  const snap = readRestore();
  $('continueBtn').hidden = !snap;
  if (snap) {
    const lbl = $('continueBtn').querySelector('[data-label]');
    if (lbl) lbl.textContent = `${T('continueRun')} · ${fmtTime(Math.floor(snap.time || 0))}`;
  }
  updateMenuWallet();
  renderMenuInfo();
}

function updateMenuWallet() {
  $('wallet').textContent = `${T('coins')}: ${save.coins} · ${T('points') === 'poin' ? 'Poin Research' : 'Research points'}: ${save.researchPoints} · ${T('classPoints')}: ${save.classPoints}`;
}

function nextGoalText() {
  for (const c of Object.values(CHARACTERS)) {
    if (save.unlockedCharacters.includes(c.id)) continue;
    const cost = characterCost(c.id);
    if (cost) return `${T('nextGoal')}: ${c.name} (${cost.coins} ${T('coins')} + ${cost.classPoints} ${T('classPoints')})`;
  }
  for (const a of Object.values(AREAS)) {
    if (areaUnlocked(a.id)) continue;
    return `${T('nextGoal')}: ${T(a.nameKey)} (${T('clearPrev')})`;
  }
  return '';
}

function renderMenuInfo() {
  const goal = nextGoalText();
  $('menuSelection').textContent =
    `${T('area')}: ${T(AREAS[selectedArea].nameKey)} · ${T('character')}: ${CHARACTERS[selectedCharacter].name}${goal ? ` · ${goal}` : ''}`;
}

function showPanel(html) {
  const panel = $('panel');
  panel.innerHTML = html;
  panel.hidden = false;
}

function hidePanel() {
  $('panel').hidden = true;
  $('panel').innerHTML = '';
}

function panelShell(title, body) {
  return `<div class="panelCard"><div class="panelHead"><h2>${title}</h2><button class="btn small" data-action="closePanel">${T('close')}</button></div>${body}</div>`;
}

function areaUnlocked(areaId) {
  if (areaId === 'hutanSenja') return true;
  if (areaId === 'reruntuhanKristal') return save.areasCleared.includes('hutanSenja');
  if (areaId === 'danauCermin') return save.areasCleared.includes('reruntuhanKristal');
  if (areaId === 'kawahBara') return save.areasCleared.includes('danauCermin');
  return save.areasCleared.includes('hutanSenja');
}

function openAreaPanel() {
  const rows = Object.values(AREAS).map((area) => {
    const unlocked = areaUnlocked(area.id);
    const cleared = save.areasCleared.includes(area.id);
    const best = save.areaBest[area.id];
    const bestText = best ? `${T('best')}: ${fmtTime(best)}` : '';
    const status = !unlocked ? T('locked') : cleared ? `${T('cleared')} · ${T('infinite')}` : '';
    const sel = selectedArea === area.id ? ' selected' : '';
    return `<div class="rowItem${sel}"><div><b>${T(area.nameKey)}</b><div class="sub">${status} ${bestText}</div></div>
      <button class="btn small" data-action="selectArea" data-id="${area.id}" ${unlocked ? '' : 'disabled'}>${T('area')}</button></div>`;
  }).join('');
  showPanel(panelShell(T('area'), rows));
}

function characterCost(charId) {
  if (charId === 'brann') return { coins: 300, classPoints: 1 };
  if (charId === 'sefa') return { coins: 600, classPoints: 3 };
  return null;
}

function openCharacterPanel() {
  const rows = Object.values(CHARACTERS).map((c) => {
    const owned = save.unlockedCharacters.includes(c.id);
    const cost = characterCost(c.id);
    const costText = owned ? T('owned') : cost ? `${cost.coins} ${T('coins')} + ${cost.classPoints} ${T('classPoints')}` : '';
    const canAfford = !owned && cost && save.coins >= cost.coins && save.classPoints >= cost.classPoints;
    const sel = selectedCharacter === c.id ? ' selected' : '';
    const pathTier = (save.classPaths && save.classPaths[c.id]) || 0;
    const pathCost = [1, 2, 3][pathTier];
    const pathButton = owned && pathTier < 3
      ? `<button class="btn small" data-action="buyClassPath" data-id="${c.id}" ${save.classPoints >= pathCost ? '' : 'disabled'}>${T('classPathBuy')} ${pathTier}/3 · ${pathCost}</button>`
      : '';
    const button = owned
      ? `<button class="btn small" data-action="selectCharacter" data-id="${c.id}">${T('character')}</button>`
      : `<button class="btn small" data-action="unlockCharacter" data-id="${c.id}" ${canAfford ? '' : 'disabled'}>${T('unlock')}</button>`;
    return `<div class="rowItem${sel}"><div><b data-color="${c.color}">${c.name}</b> <span class="sub">${T(c.titleKey)}</span>
      <div class="sub">${T('w_' + c.weapon)} · ${T(c.passiveKey)}</div><div class="sub">${costText}</div></div><div>${button} ${pathButton}</div></div>`;
  }).join('');
  showPanel(panelShell(T('character'), rows));
  $('panel').querySelectorAll('b[data-color]').forEach((el) => { el.style.color = el.dataset.color; });
}

function openResearchPanel() {
  const branches = {};
  for (const node of RESEARCH_NODES) {
    (branches[node.branch] = branches[node.branch] || []).push(node);
  }
  const body = Object.entries(branches).map(([branch, nodes]) => {
    const buttons = nodes.map((node) => {
      const tier = save.researchOwned[node.id] || 0;
      const maxed = tier >= 5;
      const prevOwned = tier === 0 ? (node.tier === 1 || (save.researchOwned[`${branch}_${node.tier - 1}`] || 0) > 0) : true;
      const afford = save.researchPoints >= node.cost;
      const label = maxed ? `${branch} ${tier}/5 ${T('maxTier')}` : `${branch} ${tier}/5 · ${node.cost} ${T('points')}`;
      const disabled = maxed || !prevOwned || !afford ? 'disabled' : '';
      return `<button class="btn small nodeBtn" data-action="buyResearch" data-id="${node.id}" ${disabled}>${label}</button>`;
    }).join('');
    return `<div class="branch"><b>${branch}</b><div class="nodeRow">${buttons}</div></div>`;
  }).join('');
  showPanel(panelShell(`${T('research')} · ${save.researchPoints} ${T('points')}`, body));
}

function openTrialPanel() {
  const rows = TRIALS.map((trial) => {
    const sel = selectedTrial === trial.id ? ' selected' : '';
    return `<div class="rowItem${sel}"><div>${T('trial_' + trial.id)}</div>
      <button class="btn small" data-action="selectTrial" data-id="${trial.id}">${T('trial')}</button></div>`;
  }).join('');
  showPanel(panelShell(T('trial'), rows));
}

function feedbackSummary() {
  const version = (document.querySelector('.versionTag') || {}).textContent || '';
  const lines = [`Nocxur ${version}`, navigator.userAgent, `${T('feedbackRuns')}: ${save.stats.runs}`];
  for (const d of save.deaths) {
    lines.push(`- ${d.area} / ${d.character} / ${fmtTime(d.time)} / ${T('level')} ${d.level} / ${T('deadBy_' + d.cause)}`);
  }
  if (!save.deaths.length) lines.push(T('feedbackEmpty'));
  return lines.join('\n');
}

function openFeedbackPanel() {
  const text = feedbackSummary();
  const safe = text.replace(/&/g, '&amp;').replace(/</g, '&lt;');
  showPanel(panelShell(T('feedbackTitle'), `<p class="sub">${T('feedbackHint')}</p>
    <textarea class="feedbackText" readonly rows="10">${safe}</textarea>
    <button class="btn" id="copyFeedback">${T('feedbackCopy')}</button>`));
  const btn = $('copyFeedback');
  btn.addEventListener('click', async () => {
    try {
      await navigator.clipboard.writeText(text);
      btn.textContent = T('copied');
    } catch {
      $('panel').querySelector('textarea').select();
      btn.textContent = T('feedbackSelect');
    }
  });
}

function openSettingsPanel() {
  const s = save.settings;
  const body = `
    <div class="setRow"><span>${T('settingsLang')}</span>
      <button class="btn small" data-action="setLang" data-id="en" ${s.lang === 'en' ? 'disabled' : ''}>English</button>
      <button class="btn small" data-action="setLang" data-id="id" ${s.lang === 'id' ? 'disabled' : ''}>Bahasa Indonesia</button></div>
    <div class="setRow"><span>${T('settingsSound')}</span>
      <button class="btn small" data-action="setSound">${s.sound ? T('on') : T('off')}</button></div>
    <div class="setRow"><span>${T('settingsVibration')}</span>
      <button class="btn small" data-action="setVibration">${s.vibration === false ? T('off') : T('on')}</button></div>
    <div class="setRow"><span>${T('settingsShake')}</span>
      <button class="btn small" data-action="setShake">${s.shake === false ? T('off') : T('on')}</button></div>
    <div class="setRow"><span>${T('settingsDamage')}</span>
      <button class="btn small" data-action="setDamage">${s.showDamage === false ? T('off') : T('on')}</button></div>
    <div class="setRow"><span>${T('settingsColorblind')}</span>
      <button class="btn small" data-action="setColorblind">${s.colorblind ? T('on') : T('off')}</button></div>
    <div class="setRow"><span>${T('settingsMusic')}</span>
      <button class="btn small" data-action="setMusic">${s.music === false ? T('off') : T('on')}</button></div>
    <div class="setRow"><span>${T('settingsMusicVol')}</span>
      <input type="range" min="0" max="1" step="0.1" value="${s.musicVol ?? 0.7}" data-setting="musicVol"></div>
    <div class="setRow"><span>${T('settingsSfxVol')}</span>
      <input type="range" min="0" max="1" step="0.1" value="${s.sfxVol ?? 0.8}" data-setting="sfxVol"></div>
    <div class="setRow"><span>${T('settingsDash')}</span>
      <button class="btn small" data-action="setDash">${s.dashEnabled === false ? T('off') : T('on')}</button></div>
    <div class="setRow"><span>${T('settingsJoystick')}</span>
      <input type="range" min="0.7" max="1.5" step="0.1" value="${s.joystickSize || 1}" data-setting="joystickSize"></div>
    <div class="setRow"><span>${T('settingsText')}</span>
      <input type="range" min="0.9" max="1.4" step="0.1" value="${s.textScale || 1}" data-setting="textScale"></div>
    <div class="setRow"><span>${T('settingsFps')}</span>
      <button class="btn small" data-action="setFps" data-id="30" ${s.fpsCap === 30 ? 'disabled' : ''}>30</button>
      <button class="btn small" data-action="setFps" data-id="60" ${s.fpsCap === 60 ? 'disabled' : ''}>60</button></div>
    <div class="setRow"><span>${T('settingsQuality')}</span>
      <button class="btn small" data-action="setQuality" data-id="full" ${s.effectQuality === 'full' ? 'disabled' : ''}>${T('qualityFull')}</button>
      <button class="btn small" data-action="setQuality" data-id="minimal" ${s.effectQuality === 'minimal' ? 'disabled' : ''}>${T('qualityMinimal')}</button></div>
    <div class="setRow"><span>${T('version')}</span><span class="sub">${(document.querySelector('.versionTag') || {}).textContent || ''}</span></div>`;
  showPanel(panelShell(T('settings'), body));
  $('panel').querySelector('.panelCard').addEventListener('input', (e) => {
    const key = e.target.dataset && e.target.dataset.setting;
    if (!key) return;
    save.settings[key] = Number(e.target.value);
    if (key === 'joystickSize') input.stickSize = save.settings.joystickSize;
    if (key === 'textScale') applyTextScale();
    if (key === 'musicVol' || key === 'sfxVol') sound.setVolumes(save.settings.musicVol ?? 0.7, save.settings.sfxVol ?? 0.8);
    persist();
  });
}

const PASSIVE_DESC = {
  en: {
    ironHeart: '+20 max HP per level', windBoots: '+8 percent speed per level',
    magnetStone: '+30 percent magnet per level', fireGauntlet: '+10 percent damage per level',
    hourglass: '-8 percent cooldown per level', moonArmor: '+1 armor per level',
    dawnLeaf: '+0.4 HP regen per level', runeMirror: '+12 percent area per level',
    oldCrystal: '+15 percent duration per level', twinEcho: '+1 projectile per level', critStone: '+5 percent crit chance per level', bloodChalice: '+1 percent lifesteal per level', wisdomOrb: '+8 percent XP per level', critCharm: '+0.15 crit damage per level', greedOrb: '+12 percent coin finds per level',
  },
  id: {
    ironHeart: '+20 HP maksimum per level', windBoots: '+8 persen kecepatan per level',
    magnetStone: '+30 persen magnet per level', fireGauntlet: '+10 persen damage per level',
    hourglass: '-8 persen cooldown per level', moonArmor: '+1 armor per level',
    dawnLeaf: '+0,4 regen HP per level', runeMirror: '+12 persen area per level',
    oldCrystal: '+15 persen durasi per level', twinEcho: '+1 proyektil per level', critStone: '+5 persen peluang kritis per level', bloodChalice: '+1 persen lifesteal per level', wisdomOrb: '+8 persen XP per level', critCharm: '+0.15 damage kritis per level', greedOrb: '+12 persen temuan koin per level',
  },
};

const RELIC_DESC = {
  en: {
    dashTrail: 'Dash leaves a fire trail', killExplode: 'Kills can explode',
    manaHarvest: 'Kills feed the ultimate meter', thornWard: 'Being hit bites back',
    eliteSense: 'Elites drop richer chests', greedSigil: 'More coins from everything',
    secondWind: 'Survive once at low HP', runeOfEmbers: 'Every 25 kills: ember burst',
    runeOfTides: 'Dash refills a little mana', runeOfDawn: 'At dawn threshold, heal burst', xpSurge: 'More XP from gems', armorPlating: 'Permanent armor while held', dashEcho: 'Dash recharges faster', soulLantern: 'Slow HP regeneration', frostWard: 'Hits hinder nearby enemies', soulSiphon: 'Kills restore a little HP', phoenixFeather: 'Revive once at half health', glassCannon: '+damage, less max health',
  },
  id: {
    dashTrail: 'Dash meninggalkan jejak api', killExplode: 'Kill bisa meledak',
    manaHarvest: 'Kill mengisi meter ultimate', thornWard: 'Terkena hit membalas',
    eliteSense: 'Elit menjatuhkan peti lebih kaya', greedSigil: 'Koin lebih banyak dari segalanya',
    secondWind: 'Selamat sekali saat HP rendah', runeOfEmbers: 'Tiap 25 kill: ledakan bara',
    runeOfTides: 'Dash mengisi mana sedikit', runeOfDawn: 'Di ambang fajar, sembur pulih', xpSurge: 'XP lebih banyak dari permata', armorPlating: 'Armor permanen saat dibawa', dashEcho: 'Dash terisi lebih cepat', soulLantern: 'Regenerasi HP pelan', frostWard: 'Hit memperlambat musuh dekat', soulSiphon: 'Kill memulihkan sedikit HP', phoenixFeather: 'Hidup kembali sekali dengan separuh HP', glassCannon: '+damage, HP maksimum berkurang',
  },
};

const BLESS_TXT = {
  en: { blessSpeed: 'Dawn Step', blessDamage: 'Dawn Flame', blessRegen: 'Dawn Bloom', desc: ' for 60 seconds' },
  id: { blessSpeed: 'Langkah Fajar', blessDamage: 'Api Fajar', blessRegen: 'Bunga Fajar', desc: ' selama 60 detik' },
};

function humanize(id) {
  return String(id).replace(/_/g, ' ').replace(/^\w/, (c) => c.toUpperCase());
}

function journalLabel(id) {
  const eliteNames = { eliteCharger: 'elite_ashKnight', eliteSummoner: 'elite_mistWitch', eliteTank: 'elite_crackedGolem', eliteBatQueen: 'elite_batQueen' };
  if (id === 'boss_kill') return T('bossDefeated');
  if (String(id).startsWith('elite_')) {
    const killed = id.endsWith('_kill');
    const type = killed ? id.slice(6, -5) : id.slice(6);
    if (eliteNames[type]) return killed ? `${T(eliteNames[type])} ${T('journalDefeated')}` : T(eliteNames[type]);
  }
  return humanize(id);
}

function openBookPanel() {
  const seen = new Set([...(save.bookSeen || []), ...(sim ? [...sim.bookSeen] : [])]);
  const weaponRows = Object.keys(WEAPONS).map((id) => {
    const discovered = seen.has(id);
    const w = WEAPONS[id];
    return `<div class="rowItem">${discovered ? `<span class="wIcon">${cardIconSvg({ kind: 'weaponNew', weapon: id })}</span>` : '<span>■</span>'}<div><b>${discovered ? T('w_' + id) : '???'}</b>
      <div class="sub">${discovered ? `${T('el_' + w.element)} · ${w.form}` : T('lockedEntry')}</div></div></div>`;
  }).join('');
  const relicRows = RELICS.map((r) => `<div class="rowItem"><span class="wIcon">${relicIconSvg(r.id)}</span><div><b>${T('relic_' + r.id)}</b><div class="sub">${(RELIC_DESC[lang()] || RELIC_DESC.en)[r.id] || ''}</div></div></div>`).join('');
  const ultRows = Object.entries({
    lira: 'ultCondLira', brann: 'ultCondBrann', sefa: 'ultCondSefa',
  }).map(([charId, key]) => `<div class="rowItem"><div><b>${CHARACTERS[charId].name}</b><div class="sub">${T(key)}</div></div></div>`).join('');
  const fusionRows = Object.entries(FUSIONS).map(([key, fusion]) => {
    const ids = key.split('|').map((el) => {
      const found = Object.values(WEAPONS).find((w) => w.element === el);
      return found ? found.id : null;
    }).filter(Boolean);
    const pairKey = [...ids].sort().join('|');
    const marked = (save.bookmarksFusion || []).includes(pairKey);
    return `<div class="rowItem"><div><b>${T(fusion.nameKey)}</b><div class="sub">${key}</div></div><button class="btn small" data-action="toggleBookmark" data-id="${pairKey}">${T('fusionBookmark')}: ${marked ? T('on') : T('off')}</button></div>`;
  }).join('');
  showPanel(panelShell(T('book'), `<h3>${T('weaponNew')}</h3>${weaponRows}<h3>${T('fusion')}</h3>${fusionRows}<h3>${T('relics')}</h3>${relicRows}<h3>${T('ultimate')}</h3>${ultRows}`));
}

function openJournalPanel() {
  const entries = [...new Set([...(save.journal || []), ...(sim ? [...sim.journal] : [])])];
  const rows = entries.length
    ? entries.map((id) => `<div class="rowItem"><div>${journalLabel(id)}</div><span class="sub">${T('cleared')}</span></div>`).join('')
    : `<div class="rowItem"><div>${T('lockedEntry')}</div></div>`;
  showPanel(panelShell(T('journal'), rows));
}

function fmtTime(sec) {
  const m = Math.floor(sec / 60);
  const s = Math.floor(sec % 60);
  return `${String(m).padStart(2, '0')}:${String(s).padStart(2, '0')}`;
}

function cardTitle(card) {
  if (card.kind === 'weaponNew') return `${T('weaponNew')}: ${T('w_' + card.weapon)}`;
  if (card.kind === 'weaponUp') return `${T('weaponUp')}: ${T('w_' + card.weapon)}`;
  if (card.kind === 'passive') return `${T('passive')}: ${T('p_' + card.passive)}`;
  if (card.kind === 'evolution') return `${T('evolution')}: ${T(EVOLUTIONS[card.weapon].nameKey)}`;
  if (card.kind === 'fusion') return `${T('fusion')}: ${T(card.fusion.nameKey)}`;
  if (card.kind === 'heal') return T('healCard');
  if (card.kind === 'blessing') return BLESS_TXT[lang()][card.id] || card.id;
  if (card.kind === 'modifier') return `${T('mod_' + card.modifier)}: ${T('w_' + card.weapon)}`;
  if (card.kind === 'kurniaCharge') return T('kurniaCharge');
  return card.kind;
}

function cardDesc(card) {
  const lv = sim ? (sim.weapons.find((w) => w.id === card.weapon)?.level || 1) : 1;
  if (card.kind === 'weaponNew' || card.kind === 'weaponUp') {
    const w = WEAPONS[card.weapon];
    const nextLv = card.kind === 'weaponUp' ? Math.min(8, lv + 1) : 1;
    const pair = w.pairedPassive ? ` · ${T('pairHint')}: ${T('p_' + w.pairedPassive)}` : '';
    return `${T('el_' + w.element)} · Lv ${lv} -> ${nextLv} · DMG ${Math.round(w.damage * (1 + 0.24 * (nextLv - 1)))} · CD ${w.cooldown.toFixed(1)}s${pair}`;
  }
  if (card.kind === 'passive') return (PASSIVE_DESC[lang()] || PASSIVE_DESC.en)[card.passive] || '';
  if (card.kind === 'heal') return T('healCardDesc');
  if (card.kind === 'evolution') return `${T('w_' + card.weapon)} -> ${T(EVOLUTIONS[card.weapon].nameKey)}`;
  if (card.kind === 'fusion') return `${T('w_' + card.aId)} + ${T('w_' + card.bId)} -> <b>${T(card.fusion.nameKey)}</b> (${T('el_' + card.fusion.element)})`;
  if (card.kind === 'blessing') return BLESS_TXT[lang()].desc.trim();
  if (card.kind === 'kurniaCharge') return T('kurniaChargeDesc');
  if (card.kind === 'modifier') {
    const desc = {
      pierce: '+1 pierce',
      extra: '+1 projectile',
      damage: '+15 percent weapon damage',
      area: '+12 percent weapon area',
      rapid: 'Faster weapon cooldown',
      bounce: '+1 bounce to the next target',
    };
    return desc[card.modifier] || '';
  }
  return '';
}

function cardIconSvg(card) {
  const paint = (inner) => `<svg viewBox="0 0 24 24">${inner}</svg>`;
  if (card.kind === 'passive') {
    switch (card.passive) {
      case 'ironHeart': return paint('<path d="M12 20s-7-4.6-9-9c-1.2-2.7.8-6 3.8-6C9 5 10.6 6.4 12 8c1.4-1.6 3-3 5.2-3 3 0 5 3.3 3.8 6-2 4.4-9 9-9 9z" fill="#ff7a7a"/>');
      case 'windBoots': return paint('<path d="M4 4v9l5 0 8 3v3H4z" fill="#7ae6e6"/>');
      case 'magnetStone': return paint('<path d="M6 4v7a6 6 0 0 0 12 0V4" stroke="#ff5ad2" stroke-width="4" fill="none"/><path d="M6 4h4v5H6zM14 4h4v5h-4z" fill="#d9d9e6"/>');
      case 'fireGauntlet': return paint('<path d="M12 3c1 3-2 4-2 7a4 4 0 0 0 8 0c0-1-.5-2-.5-2s2 1.5 2 4a7 7 0 0 1-14 0C5.5 8 9 7 12 3z" fill="#ff8a3c"/>');
      case 'hourglass': return paint('<path d="M6 3h12M6 21h12M7 3c0 5 5 6 5 9 0 3 5 4 5 9M7 21c0-5 5-6 5-9 0-3 5-4 5-9" stroke="#ffd84d" stroke-width="2" fill="none"/>');
      case 'moonArmor': return paint('<path d="M12 3l7 3v6c0 4-3 7-7 9-4-2-7-5-7-9V6z" fill="#8fb8ff"/>');
      case 'dawnLeaf': return paint('<path d="M5 19C5 10 11 4 20 4c0 9-6 15-15 15z" fill="#7ee787"/><path d="M5 19C9 14 13 10 18 6" stroke="#1d5c2e" stroke-width="2"/>');
      case 'runeMirror': return paint('<circle cx="12" cy="10" r="6" fill="#bfe9ff"/><path d="M12 16v5M8 21h8" stroke="#8fb8ff" stroke-width="3"/>');
      case 'oldCrystal': return paint('<path d="M12 3l5 6-5 12L7 9z" fill="#5ee6e6"/><path d="M7 9h10M12 3v6" stroke="#0f6f7a" stroke-width="1.6"/>');
      case 'twinEcho': return paint('<circle cx="9" cy="12" r="5" fill="none" stroke="#c99aff" stroke-width="2.4"/><circle cx="15" cy="12" r="5" fill="none" stroke="#7ae6e6" stroke-width="2.4"/>');
      case 'critStone': case 'critCharm': return paint('<path d="M12 3l2.2 5.6L20 9.3l-4.4 3.8 1.3 5.7L12 15.7l-4.9 3.1L8.4 13 4 9.3l5.8-.7z" fill="#ffd84d"/>');
      case 'bloodChalice': return paint('<path d="M5 4h14c0 5-3 8-7 8S5 9 5 4z" fill="#c99aff"/><path d="M12 12v6M8 21h8" stroke="#c99aff" stroke-width="3"/>');
      case 'wisdomOrb': return paint('<circle cx="12" cy="12" r="8" fill="#3b2d57" stroke="#b78cff" stroke-width="2"/><circle cx="12" cy="12" r="3" fill="#e6d9ff"/>');
      default: return paint('<path d="M12 3l2 6 6 1-5 4 1.5 6L12 16.5 7.5 20 9 14 4 10l6-1z" fill="#ffd84d"/>');
    }
  }
  if (card.kind === 'heal') return paint('<path d="M12 20s-7-4.6-9-9c-1.2-2.7.8-6 3.8-6C9 5 10.6 6.4 12 8c1.4-1.6 3-3 5.2-3 3 0 5 3.3 3.8 6-2 4.4-9 9-9 9z" fill="#7ee787"/>');
  if (card.kind === 'modifier') return paint('<path d="M4 12h13M13 6l6 6-6 6" stroke="#ffd84d" stroke-width="3" fill="none"/>');
  let el = (card.weapon && WEAPONS[card.weapon] && WEAPONS[card.weapon].element) || 'light';
  if (card.kind === 'fusion' && card.fusionElement) el = String(card.fusionElement).toLowerCase();
  switch (el) {
    case 'fire': case 'lava': case 'emberstorm': return paint('<path d="M13 2c1 4-3 5-3 9a5 5 0 0 0 10 0c0-2-1-3-1-3s3 2 3 5a8 8 0 0 1-16 0C6 8 10 6 13 2z" fill="#ff8a3c"/>');
    case 'water': case 'ice': case 'steam': return paint('<path d="M12 3s6 7 6 11a6 6 0 0 1-12 0c0-4 6-11 6-11z" fill="#4db2ff"/>');
    case 'lightning': case 'storm': case 'tempest': return paint('<path d="M13 2L5 13h5l-2 9 9-12h-5l2-8z" fill="#ffe45e"/>');
    case 'earth': case 'crystal': return paint('<path d="M12 3l7 6-3 12H8L5 9z" fill="#c9a06a"/>');
    case 'wind': return paint('<path d="M4 9h10a3 3 0 1 0-3-3M3 13h13a3 3 0 1 1-3 3M5 17h6" stroke="#7ae6c9" stroke-width="2.4" fill="none"/>');
    default: return paint('<path d="M3 12h13M12 5l7 7-7 7" stroke="#ffd84d" stroke-width="3" fill="none"/><path d="M3 12l4-3M3 12l4 3" stroke="#ffd84d" stroke-width="2.4"/>');
  }
}

function showCards(title, cards, footerHtml) {
  const wrap = $('cards');
  const cardHtml = cards.map((card, i) => {
    const elCol = card.weapon && WEAPONS[card.weapon] ? elementColor(WEAPONS[card.weapon].element) : '';
    return `
    <button class="choiceCard" data-card="${i}"${elCol ? ` data-elcol="${elCol}"` : ''}>
      <div class="cardKind">${card.kind}</div>
      <div class="cardIcon">${cardIconSvg(card)}</div>
      <div class="cardTitle">${cardTitle(card)}</div>
      <div class="cardDesc">${cardDesc(card)}</div>
    </button>`;
  }).join('');
  wrap.innerHTML = `<div class="cardsBox"><h2 class="cardsTitle">${title}</h2>${save.tutorialDone ? '' : `<p class="sub">${T('tutCard')}</p>`}<div class="cardsRow">${cardHtml}</div>${footerHtml || ''}</div>`;
  wrap.hidden = false;
  wrap.querySelectorAll('[data-card]').forEach((el) => {
    if (el.dataset.elcol) el.style.borderColor = el.dataset.elcol;
    el.addEventListener('click', () => {
      sound.click();
      sim.applyChoice(cards[Number(el.dataset.card)]);
      wrap.hidden = true;
      shownCardsFor = null;
    });
  });
}

function showLevelUp() {
  if (!sim || shownCardsFor === sim.pendingChoices) return;
  shownCardsFor = sim.pendingChoices;
  const footer = `<div class="cardsFoot">
    <button class="btn small" id="rerollBtn">${T('reroll')} (${sim.rerollLeft})</button>
    <button class="btn small" id="skipBtn">${T('skip')} (${sim.skipLeft})</button></div>`;
  showCards(T('chooseUpgrade'), sim.pendingChoices, footer);
  const rerollBtn = $('rerollBtn');
  if (rerollBtn) rerollBtn.addEventListener('click', () => {
    if (sim.rerollChoices()) { shownCardsFor = null; showLevelUp(); }
  });
  const skipBtn = $('skipBtn');
  if (skipBtn) skipBtn.addEventListener('click', () => {
    if (sim.skipChoices()) { $('cards').hidden = true; shownCardsFor = null; }
  });
  sound.levelup();
}

function relicIconSvg(id) {
  const paint = (inner) => `<svg viewBox="0 0 24 24">${inner}</svg>`;
  switch (id) {
    case 'dashTrail': return paint('<path d="M4 15c4 1 12 1 16-6-1 6-5 10-11 11-3 0-5-2-5-5z" fill="#ff8a3c"/>');
    case 'killExplode': return paint('<circle cx="11" cy="14" r="7" fill="#3b2d57"/><path d="M14 8c1-3 3-4 5-4" stroke="#ffd84d" stroke-width="2" fill="none"/><path d="M19 2l1 3 3 1-3 1-1 3-1-3-3-1 3-1z" fill="#ffd84d"/>');
    case 'manaHarvest': return paint('<circle cx="12" cy="12" r="8" fill="#3b2d57" stroke="#b78cff" stroke-width="2"/><circle cx="12" cy="12" r="3" fill="#e6d9ff"/>');
    case 'thornWard': return paint('<path d="M12 3l7 3v6c0 4-3 7-7 9-4-2-7-5-7-9V6z" fill="#ff9a7a"/>');
    case 'eliteSense': return paint('<path d="M2 12s4-6 10-6 10 6 10 6-4 6-10 6-10-6-10-6z" fill="none" stroke="#7ae6e6" stroke-width="2"/><circle cx="12" cy="12" r="3" fill="#7ae6e6"/>');
    case 'greedSigil': return paint('<circle cx="12" cy="12" r="9" fill="#f6c453"/><circle cx="12" cy="12" r="5.5" fill="none" stroke="#8a5a24" stroke-width="2"/>');
    case 'secondWind': return paint('<path d="M12 20s-7-4.6-9-9c-1.2-2.7.8-6 3.8-6C9 5 10.6 6.4 12 8c1.4-1.6 3-3 5.2-3 3 0 5 3.3 3.8 6-2 4.4-9 9-9 9z" fill="#ff7a7a"/><path d="M12 10v5M9.5 12.5h5" stroke="#ffffff" stroke-width="2"/>');
    case 'runeOfEmbers': return paint('<path d="M13 2c1 4-3 5-3 9a5 5 0 0 0 10 0c0-2-1-3-1-3s3 2 3 5a8 8 0 0 1-16 0C6 8 10 6 13 2z" fill="#ff8a3c"/>');
    case 'runeOfTides': return paint('<path d="M3 10c3-3 6-3 9 0s6 3 9 0M3 16c3-3 6-3 9 0s6 3 9 0" stroke="#4db2ff" stroke-width="2.4" fill="none"/>');
    case 'runeOfDawn': return paint('<circle cx="12" cy="12" r="5" fill="#ffd84d"/><path d="M12 2v4M12 18v4M2 12h4M18 12h4M4.5 4.5l3 3M16.5 16.5l3 3M19.5 4.5l-3 3M7.5 16.5l-3 3" stroke="#ffd84d" stroke-width="2"/>');
    case 'xpSurge': return paint('<path d="M12 3l5 6-5 12L7 9z" fill="#5ee6e6"/><path d="M7 9h10M12 3v6" stroke="#0f6f7a" stroke-width="1.6"/>');
    case 'armorPlating': return paint('<path d="M12 3l7 3v6c0 4-3 7-7 9-4-2-7-5-7-9V6z" fill="#8fb8ff"/><path d="M12 7l3.5 1.5V12c0 2-1.5 3.5-3.5 4.5-2-1-3.5-2.5-3.5-4.5V8.5z" fill="#d9e6ff"/>');
    case 'dashEcho': return paint('<path d="M4 9h10a3 3 0 1 0-3-3M3 13h13a3 3 0 1 1-3 3M5 17h6" stroke="#7ae6c9" stroke-width="2.4" fill="none"/>');
    case 'soulLantern': return paint('<path d="M9 3h6M9 21h6" stroke="#ffd84d" stroke-width="2.4"/><rect x="7" y="6" width="10" height="12" rx="2" fill="none" stroke="#ffd84d" stroke-width="2"/><circle cx="12" cy="12" r="3" fill="#ffd84d"/>');
    case 'frostWard': return paint('<path d="M12 3v18M4.5 7.5l15 9M19.5 7.5l-15 9" stroke="#a5ecff" stroke-width="2.2"/>');
    case 'soulSiphon': return paint('<path d="M12 3s6 6.5 6 11a6 6 0 0 1-12 0c0-4.5 6-11 6-11z" fill="none" stroke="#c99aff" stroke-width="2.2"/><circle cx="12" cy="14" r="2" fill="#c99aff"/>');
    default: return paint('<path d="M12 3l2 6 6 1-5 4 1.5 6L12 16.5 7.5 20 9 14 4 10l6-1z" fill="#ffd84d"/>');
  }
}

function showRelicSheet() {
  if (!sim || shownRelicsFor === sim.pendingRelics) return;
  shownRelicsFor = sim.pendingRelics;
  const wrap = $('cards');
  const cardHtml = sim.pendingRelics.map((relic, i) => `
    <button class="choiceCard grade-${relic.grade}" data-relic="${i}">
      <div class="cardKind">${T('grade_' + relic.grade)}</div>
      <div class="cardIcon">${relicIconSvg(relic.id)}</div>
      <div class="cardTitle">${T('relic_' + relic.id)}</div>
      <div class="cardDesc">${(RELIC_DESC[lang()] || RELIC_DESC.en)[relic.id] || ''}</div>
    </button>`).join('');
  wrap.innerHTML = `<div class="cardsBox"><h2 class="cardsTitle">${T('chooseRelic')}</h2>
    <div class="cardsRow">${cardHtml}</div>
    <div class="cardsFoot">
      <button class="btn small" id="relicReroll">${T('rerollRelic')} (${sim.runCoins})</button>
      <button class="btn small" id="relicCoins">${T('takeCoins')}</button>
    </div></div>`;
  wrap.hidden = false;
  wrap.querySelectorAll('[data-relic]').forEach((el) => {
    el.addEventListener('click', () => {
      sim.chooseRelic(Number(el.dataset.relic));
      wrap.hidden = true;
      shownRelicsFor = null;
    });
  });
  $('relicReroll').addEventListener('click', () => {
    if (sim.rerollRelics()) { shownRelicsFor = null; showRelicSheet(); }
  });
  $('relicCoins').addEventListener('click', () => {
    sim.runCoins += 50;
    sim.pendingRelics = [];
    sim.state = 'running';
    wrap.hidden = true;
    shownRelicsFor = null;
  });
}

function showKurnia() {
  if (!sim || shownCardsFor === sim.pendingKurnia) return;
  shownCardsFor = sim.pendingKurnia;
  showCards(T('kurniaTitle'), sim.pendingKurnia, '');
  sound.levelup();
}

function showBlessing() {
  if (!sim || shownCardsFor === sim.pendingChoices) return;
  shownCardsFor = sim.pendingChoices;
  showCards(T('blessingTitle'), sim.pendingChoices, '');
}

function showMerchant() {
  if (!sim || merchantOpen) return;
  merchantOpen = true;
  sim.pause();
  const items = MERCHANT_ITEMS.map((item) => {
    const afford = sim.runCoins >= item.price;
    const labelKey = item.id === 'healFull' ? 'heartsFull' : item.id === 'magnetAll' ? 'magnetAll' : item.id === 'bombClear' ? 'bombClear' : 'relicRandom';
    return `<div class="rowItem"><div>${T(labelKey)}</div>
      <button class="btn small" data-buy="${item.id}" ${afford ? '' : 'disabled'}>${T('buy')} · ${item.price}</button></div>`;
  }).join('');
  showPanel(`<div class="panelCard"><div class="panelHead"><h2>${T('merchantTitle')} (${sim.runCoins})</h2>
    <button class="btn small" id="merchantLeave">${T('merchantLeave')}</button></div>${items}</div>`);
  $('panel').querySelectorAll('[data-buy]').forEach((el) => {
    el.addEventListener('click', () => {
      if (sim.buyMerchant(el.dataset.buy)) { sound.pickup(); showMerchantRefresh(); }
    });
  });
  $('merchantLeave').addEventListener('click', closeMerchant);
}

function showMerchantRefresh() {
  merchantOpen = false;
  showMerchant();
}

function closeMerchant() {
  merchantOpen = false;
  hidePanel();
  if (sim && sim.state === 'paused') sim.resume();
}

function togglePause() {
  if (!sim) return;
  if (sim.state === 'running') {
    sim.pause();
    $('pauseOv').innerHTML = `<div class="cardsBox"><h2 class="cardsTitle">${T('pause')}</h2>
      <div class="cardsFoot"><button class="btn" id="resumeBtn">${T('resume')}</button>
      <button class="btn danger" id="quitBtn">${T('quitToMenu')}</button></div></div>`;
    $('pauseOv').hidden = false;
    $('resumeBtn').addEventListener('click', () => { sim.resume(); $('pauseOv').hidden = true; });
    $('quitBtn').addEventListener('click', () => {
      $('pauseOv').hidden = true;
      finishRunToMenu();
    });
  } else if (sim.state === 'paused' && !merchantOpen) {
    sim.resume();
    $('pauseOv').hidden = true;
  }
}

function applyResultsDelta(results) {
  if (!appliedResults) appliedResults = { coins: 0, researchPoints: 0, classPoints: 0 };
  const dCoins = Math.max(0, results.coins - appliedResults.coins);
  const dResearch = Math.max(0, results.researchPoints - appliedResults.researchPoints);
  const dClass = Math.max(0, results.classPoints - appliedResults.classPoints);
  save.coins += dCoins;
  save.researchPoints += dResearch;
  save.classPoints += dClass;
  appliedResults = { coins: results.coins, researchPoints: results.researchPoints, classPoints: results.classPoints };
  save.stats.kills += Math.max(0, results.kills - (appliedResults.kills || 0));
  appliedResults.kills = results.kills;
  for (const j of results.journal || []) if (!save.journal.includes(j)) save.journal.push(j);
  for (const b of results.bookSeen || []) if (!save.bookSeen.includes(b)) save.bookSeen.push(b);
  if (results.won) {
    if (!save.areasCleared.includes(results.area)) save.areasCleared.push(results.area);
    save.stats.wins += 1;
  }
  const best = save.areaBest[results.area] || 0;
  if (results.timeSurvived > best) save.areaBest[results.area] = results.timeSurvived;
  persist();
}

function deathSuggestion(r) {
  if (r.won) return '';
  const cause = r.deathCause || 'unknown';
  const hasArmor = sim && (sim.passives.moonArmor || 0) > 0;
  if ((cause === 'enemy' || cause === 'bullet') && !hasArmor) return T('suggestArmor');
  if (cause === 'meteor') return T('suggestMeteor');
  if (cause === 'enemy') return T('suggestKite');
  return T('suggestDash');
}

function runResults() {
  const r = sim.results();
  if (dailyRun) r.coins = Math.round(r.coins * 1.5);
  return r;
}

function showResult() {
  sound.stopMusic();
  if (!sim || resultShown) return;
  resultShown = true;
  applyResultsDelta(runResults());
  save.stats.runs += 1;
  const lastResult = runResults();
  save.deaths.unshift({ area: lastResult.area, character: lastResult.character, time: lastResult.timeSurvived, level: lastResult.level, cause: lastResult.deathCause || 'unknown' });
  if (save.deaths.length > 10) save.deaths.length = 10;
  persist();
  clearRestore();
  const r = runResults();
  $('result').innerHTML = `<div class="cardsBox resultBox">
    <h2 class="cardsTitle">${r.won ? T('victory') : T('defeat')}</h2>
    ${dailyRun ? `<p class="sub">${T('dailyBonus')}</p>` : ''}
    ${r.won ? '' : `<p class="sub resultCause">${T('deadBy_' + (r.deathCause || 'unknown'))}</p><p class="sub">${deathSuggestion(r)}</p>`}
    <div class="resultGrid">
      <span>${T('level')}</span><b>${r.level}</b>
      <span>${T('kills')}</span><b>${r.kills}</b>
      <span>${T('resultCoins')}</span><b>${r.coins}</b>
      <span>${T('resultResearch')}</span><b>${r.researchPoints}</b>
      <span>${T('resultClass')}</span><b>${r.classPoints}</b>
      <span>${T('time')}</span><b>${fmtTime(r.timeSurvived)}</b>
      <span>${T('seedLabel')}</span><b>${r.seed}</b>
    </div>
    <div class="cardsFoot">
      ${r.won ? `<button class="btn" id="infiniteBtn">${T('continueInfinite')}</button>` : ''}
      <button class="btn" id="resultMenuBtn">${T('toMenu')}</button>
    </div></div>`;
  $('result').hidden = false;
  const inf = $('infiniteBtn');
  if (inf) inf.addEventListener('click', () => {
    if (sim.continueInfinite()) {
      $('result').hidden = true;
      resultShown = false;
      if (save.settings.music !== false) sound.startMusic();
    }
  });
  $('resultMenuBtn').addEventListener('click', finishRunToMenu);
}

function finishRunToMenu() {
  if (sim && (sim.state === 'won' || sim.state === 'lost' || sim.state === 'paused' || sim.state === 'running')) {
    applyResultsDelta(runResults());
  }
  clearRestore();
  showMenu();
}

const hudCache = {};

let tutorialDoneMarked = false;
let tutorialShownKey = null;
function updateTutorial() {
  const el = $('tutorialHint');
  if (!el) return;
  if (!sim || save.tutorialDone || sim.state === 'won' || sim.state === 'lost') { el.hidden = true; return; }
  const t = sim.time;
  const step = t < 4 ? 'tutMove' : t < 8 ? 'tutAuto' : t < 12 ? 'tutGem' : null;
  if (step) {
    if (tutorialShownKey !== step) {
      tutorialShownKey = step;
      el.textContent = T(step);
    }
    el.hidden = false;
  } else {
    tutorialShownKey = null;
    el.hidden = true;
  }
  if (!tutorialDoneMarked && sim.level > 1) {
    tutorialDoneMarked = true;
    save.tutorialDone = true;
    persist();
  }
}

function hudText(id, value) {
  const el = $(id);
  if (!el || hudCache[id] === value) return;
  hudCache[id] = value;
  el.textContent = value;
}

function hudHtml(id, value) {
  const el = $(id);
  if (!el || hudCache[id] === value) return;
  hudCache[id] = value;
  el.innerHTML = value;
}

function hudWidth(id, pct) {
  const value = Math.round(Math.max(0, pct) * 10) / 10;
  if (hudCache[id] === value) return;
  hudCache[id] = value;
  $(id).style.width = value + '%';
}

function updateHUD() {
  if (!sim) return;
  if (hudCache.lang !== lang()) {
    for (const key of Object.keys(hudCache)) delete hudCache[key];
    hudCache.lang = lang();
  }
  const stats = sim.playerStats();
  const hpRatio = Math.max(0, Math.min(1, sim.player.hp / stats.maxHp));
  hudWidth('hpBar', hpRatio * 100);
  hudText('hpText', `${Math.max(0, Math.ceil(sim.player.hp))} / ${stats.maxHp}`);
  hudWidth('xpBar', Math.min(100, (sim.xp / sim.xpNext) * 100));
  hudText('levelText', `${T('level')} ${sim.level}`);
  const remain = sim.infinite ? sim.time : Math.max(0, sim.area.nightLength - sim.time);
  const eventSuffix = sim.fogTimer > 0 ? ` · ${T('eventFog')}` : sim.meteorTimer > 0 ? ` · ${T('eventMeteor')}` : '';
  hudText('timerText', (sim.infinite ? fmtTime(sim.time) : fmtTime(remain)) + eventSuffix);
  hudHtml('killText', `<svg class="hudIconSvg" viewBox="0 0 24 24"><path d="M12 3a7 7 0 0 1 7 7c0 3-2 4-2 6H7c0-2-2-3-2-6a7 7 0 0 1 7-7z" fill="#e8ecff"/><rect x="8" y="15" width="8" height="4" fill="#e8ecff"/><circle cx="9.5" cy="10" r="1.6" fill="#14101f"/><circle cx="14.5" cy="10" r="1.6" fill="#14101f"/></svg>${T('kills')}: ${sim.kills}`);
  hudHtml('coinText', `<svg class="hudIconSvg" viewBox="0 0 24 24"><circle cx="12" cy="12" r="9" fill="#f6c453"/><circle cx="12" cy="12" r="5.5" fill="none" stroke="#8a5a24" stroke-width="2"/></svg>${T('runCoins')}: ${sim.runCoins}`);
  const hundreds = Math.floor(sim.kills / 100);
  if (hundreds > lastKillHundred) { lastKillHundred = hundreds; showBossBanner(`${hundreds * 100} ${T('kills')}`, false); }
  hudWidth('manaBar', sim.mana);
  hudText('manaText', sim.mana >= 100 ? T('ultimateReady') : `${T('mana')} ${Math.floor(sim.mana)}%`);
  const dashBtn = $('dashBtn');
  if (dashBtn) {
    const dashDisabled = sim.player.dashCd > 0 || save.settings.dashEnabled === false;
    if (dashBtn.disabled !== dashDisabled) dashBtn.disabled = dashDisabled;
    hudText('dashBtn', sim.player.dashCd > 0 ? `${T('dash')} ${sim.player.dashCd.toFixed(1)}` : T('dash'));
    const readyNow = sim.player.dashCd <= 0 && save.settings.dashEnabled !== false;
    if (readyNow && !dashWasReady) sound.click();
    dashWasReady = readyNow;
  }
  const ultBtn = $('ultBtn');
  if (ultBtn) {
    const ultReadyNow = sim.mana >= 100;
    if (ultBtn.disabled !== !ultReadyNow) ultBtn.disabled = !ultReadyNow;
    if (hudCache.ultReady !== ultReadyNow) { hudCache.ultReady = ultReadyNow; ultBtn.classList.toggle('ready', ultReadyNow); }
    hudText('ultBtn', ultReadyNow ? T('ultimate') : `${T('ultimate')} ${Math.floor(sim.mana)}%`);
    if (ultReadyNow && !ultWasReady) sound.pickup();
    ultWasReady = ultReadyNow;
  }
  const icons = $('weaponIcons');
  if (icons) {
    const sig = lang() + '|' + sim.weapons.map((w) => w.id + ':' + w.level + (w.evolved ? '+' : '')).join(',');
    if (icons.dataset.sig !== sig) {
      icons.dataset.sig = sig;
      icons.innerHTML = sim.weapons.map((w) => {
        const col = elementColor((WEAPONS[w.id] && WEAPONS[w.id].element) || 'light');
        return `<span class="wChip" data-elcol="${col}"><span class="wIcon">${cardIconSvg({ kind: 'weaponNew', weapon: w.id })}</span>${T('w_' + w.id)} Lv${w.level}${w.evolved ? ' +' : ''}</span>`;
      }).join('');
      icons.querySelectorAll('.wChip[data-elcol]').forEach((el) => { el.style.borderColor = el.dataset.elcol; });
    }
  }
}

let bossBannerTimer = null;
function flashScreen() {
  const el = $('flash');
  if (!el) return;
  el.classList.remove('flashOn');
  void el.offsetWidth;
  el.classList.add('flashOn');
}
function showBossBanner(text, elite) {
  const el = $('bossBanner');
  if (!el) return;
  el.innerHTML = text.replace('\n', '<br>');
  el.classList.toggle('elite', !!elite);
  el.hidden = false;
  if (bossBannerTimer) clearTimeout(bossBannerTimer);
  bossBannerTimer = setTimeout(() => { el.hidden = true; }, 2500);
}

function handleLogSounds() {
  if (!sim) return;
  if (lastTextSim !== sim) {
    lastTextSim = sim;
    lastTextIdSeen = 0;
    lastHitSoundAt = 0;
    lastCastSoundAt = 0;
    lastCastIds = new Set();
    lastCoinsSound = 0;
    shakeImpulse = 0;
  }
  const fresh = sim.log.slice(lastLogIndex);
  lastLogIndex = sim.log.length;
  for (const entry of fresh) {
    if (entry === 'dash') sound.dash();
    else if (entry === 'ultimate') sound.ultimate();
    else if (entry === 'levelup') { sound.levelup(); flashScreen(); }
    else if (entry === 'bossDown') { hitStopUntil = performance.now() + 60; shakeImpulse = Math.max(shakeImpulse, 0.7); }
    else if (entry === 'eliteDown') { hitStopUntil = performance.now() + 45; shakeImpulse = Math.max(shakeImpulse, 0.45); }
    else if (entry.startsWith('reaction:')) { sound.reaction(); }
    else if (entry === 'boss:spawn') { sound.boss(); showBossBanner('BOSS\n' + T(sim.area.nameKey || sim.area.id), false); shakeImpulse = Math.max(shakeImpulse, 0.6); }
    else if (entry.startsWith('elite:')) { sound.boss(); const eliteNames = { eliteCharger: 'elite_ashKnight', eliteSummoner: 'elite_mistWitch', eliteTank: 'elite_crackedGolem', eliteBatQueen: 'elite_batQueen' }; showBossBanner(T(eliteNames[entry.slice(6)] || entry.slice(6)), true); }
    else if (entry === 'finalWave:spawn') sound.boss();
    else if (entry === 'meteorRain:start') sound.boss();
    else if (entry === 'kurnia') sound.levelup();
    else if (entry === 'explode' || entry === 'bomber:explode') shakeImpulse = Math.max(shakeImpulse, 0.35);
  }
  if (sim.player.hp < lastHp - 1) {
    sound.hurt();
    shakeImpulse = Math.max(shakeImpulse, 0.5);
    if (save.settings.vibration !== false && navigator.vibrate) navigator.vibrate(35);
  }
  lastHp = sim.player.hp;
  const newestText = sim.texts[sim.texts.length - 1];
  if (newestText && newestText.id > lastTextIdSeen) {
    lastTextIdSeen = newestText.id;
    const now = performance.now();
    if (now - lastHitSoundAt > 110) {
      lastHitSoundAt = now;
      sound.hit();
    }
  }
  const beatNow = performance.now();
  if (sim.state === 'running' && sim.player.hp > 0 && beatNow - lastBeatAt > 950) {
    if (sim.player.hp < sim.playerStats().maxHp * 0.25) {
      lastBeatAt = beatNow;
      sound.heartbeat();
    }
  }
  if (sim.state === 'running') {
    const nowIds = new Set();
    for (const pr of sim.projectiles) {
      nowIds.add(pr.id);
      if (!lastCastIds.has(pr.id) && beatNow - lastCastSoundAt > 120) {
        lastCastSoundAt = beatNow;
        sound.shoot(pr.element);
      }
    }
    lastCastIds = nowIds;
    if (sim.runCoins > lastCoinsSound) { lastCoinsSound = sim.runCoins; sound.coin(); }
    else if (sim.runCoins < lastCoinsSound) lastCoinsSound = sim.runCoins;
  }
}

document.addEventListener('visibilitychange', () => {
  if (document.hidden && sim && sim.state === 'running') togglePause();
});

let lastTs = 0;
let acc = 0;
function loop(ts) {
  requestAnimationFrame(loop);
  const dtReal = Math.min(0.1, (ts - lastTs) / 1000 || 0);
  lastTs = ts;
  fpsFrames++; fpsAccum += dtReal;
  if (fpsAccum >= 0.5) {
    const fpsEl = $('fpsText');
    if (fpsEl) fpsEl.textContent = `${Math.round(fpsFrames / fpsAccum)} FPS`;
    fpsFrames = 0; fpsAccum = 0;
  }
  if (!sim) {
    ctx.setTransform(renderDpr, 0, 0, renderDpr, 0, 0);
    renderer.drawMenuScene(ctx, viewW, viewH, ts / 1000);
    return;
  }
  const step = save.settings.fpsCap === 30 ? 1 / 30 : 1 / 60;
  acc += dtReal;
  let guard = 0;
  while (acc >= step && guard++ < 4) {
    if (performance.now() < hitStopUntil) { acc = 0; break; }
    acc -= step;
    if (sim.state === 'running') {
      sim.update(step, input.poll());
      handleLogSounds();
      const wholeMinute = Math.floor(sim.time / 60);
      if (wholeMinute !== snapshotMark) {
        snapshotMark = wholeMinute;
        writeRestorePoint();
      }
      // merchant proximity opens the shop panel
      if (!merchantOpen && sim.state === 'running') {
        const merch = sim.drops.find((d) => d.kind === 'merchant');
        if (merch && Math.hypot(merch.x - sim.player.x, merch.y - sim.player.y) < 80) showMerchant();
      }
    }
  }
  ctx.setTransform(renderDpr, 0, 0, renderDpr, 0, 0);
  renderer.draw(ctx, sim, viewW, viewH, { minimalTexts: save.settings.effectQuality === 'minimal', shake: save.settings.shake === false ? 0 : shakeImpulse, showDamage: save.settings.showDamage !== false });
  shakeImpulse = 0;
  input.drawStick(ctx);
  updateHUD();
  updateTutorial();
  if (save.settings.music !== false) sound.setMood(sim.bossSpawned && !sim.bossDefeated ? 'boss' : sim.time >= 300 ? 'drive' : 'calm');
  if (sim.state === 'levelup') showLevelUp();
  else if (sim.state === 'chest') showRelicSheet();
  else if (sim.state === 'kurnia') showKurnia();
  else if (sim.state === 'blessing') showBlessing();
  else if (sim.state === 'won' || sim.state === 'lost') showResult();
}

document.querySelectorAll('[data-menu]').forEach((btn) => {
  btn.addEventListener('click', () => {
    sound.click();
    const action = btn.dataset.menu;
    if (action === 'start') startRun(null);
    else if (action === 'daily') startRun(null, dailySeed());
    else if (action === 'continue') startRun(readRestore());
    else if (action === 'area') openAreaPanel();
    else if (action === 'character') openCharacterPanel();
    else if (action === 'research') openResearchPanel();
    else if (action === 'trial') openTrialPanel();
    else if (action === 'book') openBookPanel();
    else if (action === 'journal') openJournalPanel();
    else if (action === 'feedback') openFeedbackPanel();
    else if (action === 'settings') openSettingsPanel();
  });
});

$('panel').addEventListener('click', (e) => {
  const el = e.target.closest('[data-action]');
  if (!el) return;
  const action = el.dataset.action;
  const id = el.dataset.id;
  sound.click();
  if (action === 'closePanel') hidePanel();
  else if (action === 'selectArea') { selectedArea = id; renderMenuInfo(); hidePanel(); }
  else if (action === 'selectCharacter') { selectedCharacter = id; renderMenuInfo(); hidePanel(); }
  else if (action === 'buyClassPath') {
    const tier = (save.classPaths && save.classPaths[id]) || 0;
    const cost = [1, 2, 3][tier];
    if (cost && save.classPoints >= cost && tier < 3) {
      save.classPoints -= cost;
      save.classPaths = save.classPaths || {};
      save.classPaths[id] = tier + 1;
      persist();
      openCharacterPanel();
      updateMenuWallet();
    }
  }
  else if (action === 'toggleBookmark') {
    save.bookmarksFusion = save.bookmarksFusion || [];
    const at = save.bookmarksFusion.indexOf(id);
    if (at >= 0) save.bookmarksFusion.splice(at, 1);
    else save.bookmarksFusion.push(id);
    persist();
    openBookPanel();
  }
  else if (action === 'selectTrial') { selectedTrial = id; hidePanel(); }
  else if (action === 'unlockCharacter') {
    const cost = id === 'brann' ? { coins: 300, classPoints: 1 } : { coins: 600, classPoints: 3 };
    if (save.coins >= cost.coins && save.classPoints >= cost.classPoints) {
      save.coins -= cost.coins;
      save.classPoints -= cost.classPoints;
      save.unlockedCharacters.push(id);
      selectedCharacter = id;
      persist();
      openCharacterPanel();
      updateMenuWallet();
    }
  } else if (action === 'buyResearch') {
    const node = RESEARCH_NODES.find((n) => n.id === id);
    if (node && save.researchPoints >= node.cost) {
      save.researchPoints -= node.cost;
      save.researchOwned[id] = (save.researchOwned[id] || 0) + 1;
      persist();
      openResearchPanel();
      updateMenuWallet();
    }
  } else if (action === 'setLang') {
    save.settings.lang = id;
    persist();
    refreshStaticTexts();
    openSettingsPanel();
  } else if (action === 'setVibration') {
    save.settings.vibration = save.settings.vibration === false ? true : false;
    persist();
    openSettingsPanel();
  } else if (action === 'setShake') {
    save.settings.shake = save.settings.shake === false ? true : false;
    persist();
    openSettingsPanel();
  } else if (action === 'setDamage') {
    save.settings.showDamage = save.settings.showDamage === false ? true : false;
    persist();
    openSettingsPanel();
  } else if (action === 'setColorblind') {
    save.settings.colorblind = !save.settings.colorblind;
    setColorblindSafe(save.settings.colorblind);
    persist();
    openSettingsPanel();
  } else if (action === 'setMusic') {
    save.settings.music = save.settings.music === false ? true : false;
    persist();
    if (save.settings.music === false) sound.stopMusic(); else sound.startMusic();
    openSettingsPanel();
  } else if (action === 'setSound') {
    save.settings.sound = !save.settings.sound;
    sound.enabled = save.settings.sound;
    persist();
    openSettingsPanel();
  } else if (action === 'setDash') {
    save.settings.dashEnabled = save.settings.dashEnabled === false ? true : false;
    persist();
    openSettingsPanel();
  } else if (action === 'setFps') {
    save.settings.fpsCap = Number(id);
    persist();
    openSettingsPanel();
  } else if (action === 'setQuality') {
    save.settings.effectQuality = id;
    persist();
    resize();
    openSettingsPanel();
  }
});

function refreshStaticTexts() {
  document.querySelectorAll('[data-menu]').forEach((btn) => {
    const action = btn.dataset.menu;
    const label = btn.querySelector('[data-label]');
    if (label) label.textContent = T(action === 'continue' ? 'continueRun' : action);
  });
  $('tagline').textContent = T('tagline');
  updateMenuWallet();
  renderMenuInfo();
  $('pauseBtn').textContent = T('pause');
  $('dashBtn').textContent = T('dash');
  $('ultBtn').textContent = T('ultimate');
  if ($('rotateText')) $('rotateText').textContent = T('rotateHint');
  if ($('rotateContinue')) $('rotateContinue').textContent = T('rotateContinue');
  const touchHint = window.matchMedia && window.matchMedia('(pointer: coarse)').matches;
  $('controlsHint').textContent = touchHint ? T('menuHintTouch') : `${T('menuHintTouch')} ${T('menuHintKeys')}`;
  if (save.settings.dashEnabled === false && $('touchBtns')) $('touchBtns').style.display = '';
}

$('pauseBtn').addEventListener('click', togglePause);
$('dashBtn').addEventListener('pointerdown', (e) => { e.preventDefault(); input.dash = true; });
$('dashBtn').addEventListener('pointerup', () => { input.dash = false; });
$('dashBtn').addEventListener('pointerleave', () => { input.dash = false; });
$('ultBtn').addEventListener('pointerdown', (e) => {
  e.preventDefault();
  if (sim && sim.mana >= 100) sim.releaseUltimate();
});

refreshStaticTexts();
showMenu();
requestAnimationFrame(loop);
