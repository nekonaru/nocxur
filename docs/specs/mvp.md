# Spec: Nocxur playable MVP (v0.1.0)

Source design: `docs/design/nocxur-v2.3.md` (merged Nocxur x Magic Survival design).
Engine note: no Unity Editor exists in the working environment, so the MVP ships as a
zero-dependency HTML5 Canvas game. Module boundaries mirror the design document
(data, simulation, renderer, input, UI, save) so the systems port to Unity later.

## Goal

One landscape night run of about 10 minutes: move with joystick or keyboard, weapons
fire automatically, kills drop XP gems and mana balls, level ups offer 1 of 3 cards,
elites and a final boss gate the win, and results feed permanent progression
(coins, research points, class points) saved locally.

## Done criteria (machine checkable)

1. `node --test tests/` passes. Tests cover: seeded RNG determinism, XP curve growth,
   stat clamps from section 18.10, armor damage formula, time scaling of enemy HP,
   level-up card uniqueness, fusion eligibility, element reaction conduction,
   mana meter fill and ultimate release, boss phase thresholds, save checksum
   tamper detection.
2. `node scripts/verify.mjs` passes (tests plus the no em dash and no en dash rule
   over every tracked text file type).
3. `npm start` serves the game at http://localhost:8080 and the page loads with no
   console errors (verified with curl for the HTML and each JS module).
4. A simulated headless run (tests drive the simulation directly) reaches boss spawn
   at minute 10, applies the win path (boss kill plus final wave cleared), and
   produces result rewards (coins greater than 0, research points greater than 0).
5. Save data round-trips through localStorage-shaped storage and rejects tampered
   payloads.

## Scope in this build

- 3 characters (Lira, Brann, Sefa) with starting weapon, stat bias, and passive.
- 6 weapons (light arrow, flame bolt, earth orbit, chain lightning, dew aura, rune mine),
  weapon levels, passives, evolutions at max weapon level with paired passive,
  8 elemental fusions when an eligible pair is owned.
- 5 enemy types plus elites and a 3 phase final boss, wave table per area,
  caps: 300 enemies, 150 projectiles, 100 enemy bullets, 30 damage texts.
- Mana balls fill the ultimate meter. Merchant at minute 5, treasure box chest
  every 200 kills, relic sheet (grades, reroll, discard) from elite and boss chests.
- Trial (curse) chosen before the run multiplies rewards.
- Areas: Hutan Senja (area 1) playable, Reruntuhan Kristal unlocks after first clear,
  infinite mode after clear.
- Meta: coins, research points with a 40 node research tree, class points for
  character paths, Book and Journal discovery entries, settings (language EN/ID,
  dash toggle, joystick size, sound, 30/60 FPS cap).
- Offline only in this build. No accounts, no ads, no purchases, no network calls
  from game code.

## Out of scope in this build

- Unity or Android package. The web build is the deliverable until an Editor exists.
- Cloud save, leaderboards, ads, and IAP (post-release phases in the design).
- The full 88 skill and 273 upgrade catalog from the design. This build ships the
  system machinery plus a representative, tested subset of content.
