# Changelog

## Unreleased

## v1.57.0

Visible element reactions, shipped as version 1.57.0.

## Improvements

- **Reaction bursts (web and native).** An element reaction now draws a short element-colored burst at the enemy and plays a two-tone chime, so steam, conduction and the other reactions are visible and audible, not just logged.

## v1.56.0

Full screen play on the WebView APK, shipped as version 1.56.0.

## Improvements

- **Immersive mode and screen wake (NocxurWeb.apk).** The WebView shell hides the system bars while playing and keeps the screen on, so the phone experience matches full screen localhost play.

## v1.55.0

The web build as an APK, shipped as version 1.55.0.

## New features

- **NocxurWeb.apk: the exact web build on Android.** A WebView shell hosts the web build from bundled assets over a local https origin, so ES modules, localStorage and WebAudio behave exactly like on localhost. It is built with a plain aapt2, javac, d8, zipalign and apksigner pipeline (`scripts/build-web-apk.ps1`, no Gradle) and ships next to the Unity APK as `NocxurWeb.apk`.

## v1.54.0

A sharper web canvas, shipped as version 1.54.0.

## Improvements

- **Sharp canvas on high density screens (web).** The canvas now renders at the device pixel ratio, capped at 2 and forced to 1 on minimal quality, so text and shapes are crisp on phones and retina screens. The joystick keeps drawing in CSS pixels so touch feedback stays aligned.

## v1.53.0

A soak guard for the simulation, shipped as version 1.53.0.

## Improvements

- **Soak guard in the test suite (web).** The suite now plays every area, character and trial combination for 90 seconds and a full run to the boss in every area, checking that positions stay finite, caps hold, and result rewards stay valid. A deep audit run found no violations, so this locks the current stability in place.

## v1.52.0

Recent runs on native feedback, shipped as version 1.52.0.

## Improvements

- **Recent runs in the native feedback summary.** The last 10 runs (area, character, time, level, cause of death) are saved and listed in the Feedback panel, matching the web summary.

## v1.51.0

Feature parity on native, shipped as version 1.51.0.

## Improvements

- **Parity with web (native).** The native build now shows the paired passive on weapon cards, the tutorial hint on the first card screen, the next goal line in the menu, and a Feedback panel that copies a run summary to the clipboard.
- **Adaptive beat (native).** A percussion layer joins the music after minute 5 and grows while the boss is alive, matching the web mood layers.

## v1.50.0

A daily night reward, shipped as version 1.50.0.

## New features

- **Daily night bonus (web and native).** Runs on the daily seed now pay 50% more coins, and the result screen says so. The daily night finally has a reward beyond a shared seed.

## v1.49.0

A measured micro-optimization, shipped as version 1.49.0.

## Improvements

- **Tutorial hint writes only on change (web).** A CPU profile of 12 seconds of gameplay showed the game using about 2.5 percent CPU on desktop, with the tutorial hint as the only repeated DOM write. The hint text now updates only when the hint changes.

## v1.48.0

Elite readability, shipped as version 1.48.0.

## Improvements

- **Elite auras (web and native).** Elites and the boss get a pulsing aura under them, and elite HP bars are purple on web, so priority targets read at a glance on a crowded screen.

## v1.47.0

Death tips, shipped as version 1.47.0.

## Improvements

- **A tip after every defeat (web and native).** The result screen now suggests one concrete improvement based on how the run ended and the build: armor against hits, stepping out of meteor circles, kiting, or dashing out of a crowd.

## v1.46.0

Boss coverage in the render smoke test, shipped as version 1.46.0.

## Improvements

- **Boss window covered by tests (web).** The render smoke test now fast-forwards to the boss, draws the boss window and its defeat explosion, so boss rendering errors fail the suite instead of shipping.

## v1.45.0

Accessibility and onboarding parity, shipped as version 1.45.0.

## Improvements

- **Colorblind-safe colors on native.** The colorblind setting now applies on native too: all element colors switch to the Okabe-Ito inspired palette.
- **Tutorial hints on native.** The first run shows the move, auto-fire and gem hints in the HUD, matching the web tutorial.

## v1.44.0

A smaller native controller, shipped as version 1.44.0.

## Improvements

- **ArenaController split (native).** The 2500 line controller is now a partial class across five files: core loop, HUD, effects, overlays and world sync, plus the restore snapshot types in their own file. Behaviour is unchanged; every Unity test still passes.

## v1.43.0

Central balance constants and colorblind-safe colors, shipped as version 1.43.0.

## Improvements

- **Balance constants in one place.** Dash timing, the event schedule and meteor damage live in the balance data now (web `TIMING`, native `BalanceFactory`), not inside system code.
- **Colorblind-safe element colors (web).** A settings toggle switches element colors to an Okabe-Ito inspired palette that stays distinguishable with deuteranopia and protanopia.

## v1.42.0

Adaptive music layers, shipped as version 1.42.0.

## Improvements

- **Adaptive music (web).** The music adds a percussion pulse after minute 5 and a low drone with a faster pulse while the boss is alive, all from cheap oscillators.
- **Boss music intensity (native).** Music volume rises slightly while the boss is alive.

## v1.41.0

Impact feedback and cleanup, shipped as version 1.41.0.

## Improvements

- **Hit-stop on big kills (web and native).** Killing an elite or the boss freezes the action for 45 to 60 ms with a stronger shake, so the moment lands.
- **Level-up flash (web).** A short screen flash marks every level-up.
- **Version in settings (web and native).** The settings panel shows the running build version.

## Cleanup

- **Dead code removed (web).** The empty meta-bonus stub and a no-op time assignment are gone; the meta modifiers keep their zero initialization.

## v1.40.0

Difficulty easing and playtest data, shipped as version 1.40.0.

## New features

- **Death log and feedback summary (web).** The last 10 runs are saved, and a Feedback panel copies a summary (version, device, recent runs with cause of death) so players can report bugs or balance issues.

## Improvements

- **Area warm-up.** The first 30 seconds of every area spawn at 60% rate with basic enemies only, so a fresh run is not buried in heavies.
- **Areas 3 and 4 eased.** Mirror Lake no longer sends necromancers in its first band, Ember Crater opens with basic enemies, and area scaling now multiplies enemy damage by the square root of the area multiplier while hp keeps the full value.
- **Measured, not guessed.** A local bot that dodges, dashes and collects gems drives the balance numbers; it is analysis tooling and not shipped.

## v1.39.0

Onboarding and run feedback, shipped as version 1.39.0.

## New features

- **First-run tutorial (web).** The first run shows contextual hints for moving, auto-fire, collecting gems and picking a card, with a 10 second grace period before enemies can hurt you. The grace period also applies on native, which marks the tutorial as done at the first level-up.
- **Death summary (web and native).** The result screen now names what ended the run: the horde, enemy shots, a meteor or poison.
- **Next goal in the menu (web).** The menu shows the next target: the next character to unlock with its cost, or the area to clear.

## v1.38.0

Settings, audio and device polish, shipped as version 1.38.0.

## Improvements

- **Short haptics (native).** Hit vibration is now a 35 ms tick with a 150 ms cooldown instead of Android's fixed long buzz, so crowds no longer rattle the phone.
- **Music and sound volume (web and native).** Separate volume controls for music and effects, saved with the rest of the settings.
- **Landscape hint (web).** A dismissible overlay suggests rotating to landscape in portrait.
- **Evolution pairing hint (web).** Weapon cards show the paired passive that unlocks the evolution.
- **Bounded event log.** The simulation event log keeps at most 400 entries, so long runs cannot grow it without limit.
- **Settings controls apply every change (web).** The settings listener was attached once, so only the first slider move applied. Every change now applies and persists.

## Bug fixes

- **Save writes survive storage failures.** A full or blocked storage no longer throws during persist; the run continues without saving.

## Docs

- `SECURITY.md` supported versions updated to the current release line.
- README disclaimer now matches the bundled asset licenses, and the save checksum is described as corruption detection.

## v1.37.0

Restore fixes and one evolution table, shipped as version 1.37.0.

## Bug fixes

- **Restored runs at the boss can be won again (web and native).** Continuing a run saved at minute 10 kept the boss marked as spawned even though enemies are not saved, so the boss never appeared and the run could never be won. A boss that spawned but was not defeated now spawns again; a defeated boss stays defeated.
- **Evolution card titles (web).** The card showed a raw key like `evo_holyRain` because the key prefix was applied twice. It now shows the real evolution name.
- **Restored xp bar (web).** The xp needed for the next level is recomputed on restore instead of keeping the level 1 value.

## Improvements

- **One evolution table (web).** `EVOLUTIONS` in the balance data is now the only source, complete for all 16 weapons. The duplicate table in the simulation code is gone.
- **Restore lives in the simulation (web).** Applying a restore point is a simulation method now, covered by unit tests.

## v1.36.0

A renderer smoke test, shipped as version 1.36.0.

## Improvements

- **Renderer smoke test (web).** The test suite now draws every area for 12 simulated seconds with a stub canvas, so a runtime error in the view code fails the build instead of shipping a blank arena.

## v1.35.0

Less per-frame garbage, part two, shipped as version 1.35.0.

## Improvements

- **Lower per-frame garbage (web).** Gem trail positions update in place and the cast-tracking sets are reused, instead of allocating a new object per gem and a new set per frame.

## v1.34.0

HUD writes only when values change, shipped as version 1.34.0.

## Improvements

- **Cheaper HUD updates (web and native).** The HP, XP and mana bars, timer, kill and coin counters now update only when their value actually changes, instead of rewriting the DOM or building new strings every frame.

## Bug fixes

- **HP display mismatch (web).** A run started with 110 HP while the stat cap still read 100, showing "110 / 100". Both now use the same base.

## v1.33.0

Escapable enemy speeds, shipped as version 1.33.0.

## Improvements

- **Enemies you can outrun.** Shadow, bat, bomber and wisp move slower, so regular enemies no longer glue themselves to the player. Elites and chargers keep their pressure.
- **Shared player speed constant.** The base player speed lives in one place on each build, so future tuning cannot drift between web and native.

## Balance guards

- Both test suites now check that no regular enemy is faster than 112% of the player base speed.

## v1.32.0

Less per-frame garbage in the web renderer, shipped as version 1.32.0.

## Improvements

- **Lower per-frame garbage (web).** The renderer now reuses its enemy tracking map and scratch set and caches the vignette gradient and shared lookup tables, instead of allocating new objects every frame.

## v1.31.0

Ambient mana drops, shipped as version 1.31.0.

## New features

- **Ambient mana drops (web and native).** Mana orbs now also appear near the player on their own every so often, so mana does not depend only on kills.

## v1.30.0

Ambient xp drops, a friendlier difficulty curve and a calmer ground texture, shipped as version 1.30.0.

## New features

- **Ambient xp drops (web and native).** Gems, and sometimes a mana orb, now appear near the player every few seconds on their own, so leveling no longer depends only on kills.

## Improvements

- **Friendlier difficulty curve.** Enemy damage grows 0.05 per minute instead of 0.08 and enemy hp grows 0.10 instead of 0.12, so late waves hit less brutally.
- **Lighter spawns.** Every area spawns 20% fewer enemies per second, so the screen stays readable.
- **Calmer fast enemies.** Bat, wisp and bomber move slower, making them easier to dodge.
- **Tougher start.** Base player hp rises from 100 to 110.
- **Calmer ground texture (web and native).** Fewer speckles, dots and decorations with lower contrast, so the player and enemies stand out clearly.

## v1.29.0

Cached ground rendering and two web render fixes, shipped as version 1.29.0.

## Improvements

- **Cached ground layer (web).** The procedural ground is now painted once into an offscreen layer and blitted each frame, instead of redrawing every tile, dot and decoration every frame. Repaints only happen when the view leaves the cached region or the area changes.
- **Stable weapon chip HUD (web).** The weapon chip row is only rebuilt when a weapon is added, levels up or evolves, instead of every frame.

## Bug fixes

- **Enemy rendering crash (web).** Drawing an enemy threw `spawnScale is not defined`, which left the arena canvas blank. The spawn pop-in scale is back, so enemies render again.
- **Blocked inline styles (web).** Dynamic colors on weapon chips, choice cards and character rows were set as inline styles, which the page Content Security Policy blocks. They are now applied through the CSSOM, so the colors show and the console stays clean.

## v1.28.0

Decor recycling on native, shipped as version 1.28.0.

## Improvements

- **Recycled scenery (native).** Ground decor tiles now reuse pooled objects and scratch sets while moving, instead of allocating and destroying objects every frame.

## v1.27.0

Area parity guard and cached explosion ring renderers, shipped as version 1.27.0.

## Improvements

- **Area parity guard.** The balance parity test now also covers area scalars and every spawn band. Current data matches on both builds.
- **Cached explosion rings (native).** Explosion ring effects reuse their cached sprite renderers instead of looking them up each frame.

## v1.26.0

Boss spawn screen shake plus a balance parity guard test, shipped as version 1.26.0.

## Improvements

- **Boss arrival shake.** The final boss landing now kicks the screen on both builds, under the banner and alarm.
- **Balance parity guard.** A test now fails if Unity base weapon or enemy numbers drift from the web data. Current numbers match on both sides.

## v1.25.0

Renderer caching completed for mines, hazards, and orbit orbs on native, shipped as version 1.25.0.

## Improvements

- **Cached view renderers completed (native).** Mines, meteor hazards, and orbit weapon orbs now reuse cached sprite renderers too, finishing the per frame lookup cuts.

## v1.24.0

Dash afterimage ghosts, a coin pickup blip, and wider native renderer caching, shipped as version 1.24.0.

## Improvements

- **Dash ghosts.** Dashing now leaves fading afterimage silhouettes of the keeper on both builds.
- **Coin blip.** Picking up run coins plays a short high blip under the sparkle.
- **Cached view renderers (native).** Projectiles, enemy bullets, gems, mana balls, and drops now reuse cached sprite renderers like enemies already did.

## v1.23.0

Faster enemy rendering on native plus runtime guards for weapon orbs and boss ticks, shipped as version 1.23.0.

## Improvements

- **Cached enemy renderers (native).** Enemy and shadow views now reuse cached sprite renderers instead of component lookups every frame, cutting per frame work in crowded waves.

## v1.22.0

Enemy health bars on native, shipped as version 1.22.0.

## Improvements

- **Enemy health bars (native).** Damaged enemies now show a small health bar overhead on Android, matching the web build. Bosses keep their red mini bar under the main boss bar.

## v1.21.0

Boss bar phase ticks, shipped as version 1.21.0.

## Improvements

- **Boss phase ticks.** The boss bar now marks the 60 and 30 percent phase thresholds on both builds, so the phase changes read at a glance.

## v1.20.0

Last hardcoded UI words localized: quality buttons, result time label, mana label, and Journal entries, shipped as version 1.20.0.

## Bug fixes

- **Quality, time, and mana labels localized.** Settings quality buttons, the result screen time row, and the HUD mana label now follow the language setting on both builds.
- **Journal entries localized.** Elite and boss journal entries now show the localized elite names instead of raw entry ids.

## v1.19.0

Localized Book relic heading on both builds, shipped as version 1.19.0.

## Bug fixes

- **Book relic heading localized.** The relics section heading in the Book was a hardcoded English word on both builds. It now follows the language setting.

## v1.18.0

Localized ultimate condition rows in the Book, plus a README relic row correction, shipped as version 1.18.0.

## Bug fixes

- **Book ultimate rows localized.** The per character ultimate conditions in the Book were hardcoded English on both builds. They now follow the language setting.
- **README relic row.** The row claimed relic synergy sets, which do not exist in the game. Both READMEs now describe only sheet reroll and discard.

## v1.17.0

Small cleanups behind the scenes: steadier particle updates and cached orb renderers on native, shipped as version 1.17.0.

## Improvements

- **Steadier particles (web).** Particle updates now compact in place instead of allocating a fresh array every frame.
- **Cached orb renderers (native).** Weapon orbit orbs reuse their cached sprite renderers instead of looking them up each frame.

## v1.16.0

Visible fog during the minute 3 fog event, plus a README passive count fix, shipped as version 1.16.0.

## Improvements

- **Event fog overlay.** The minute 3 fog event now visibly banks fog across the arena on both builds, matching its spawn and shooting slowdown.
- **README passive count.** The passives row said ten. The game ships fifteen passives, and both READMEs now say so.

## v1.15.0

README accuracy fixes and a version tag guard test, shipped as version 1.15.0.

## Improvements

- **README accuracy.** Weapon count and list, the four area unlock chain, and the presentation row now match the shipped game in both languages.
- **Version tag guard.** A test now fails if the web menu version tag drifts from the package version again.

## v1.14.0

Stale web version tag fix and a coin pickup sparkle, shipped as version 1.14.0.

## Bug fixes

- **Web version tag.** The web menu footer still showed v1.7.0. It now shows the current version like the Android build.

## Improvements

- **Coin sparkle.** Picking up coins pops a small gold sparkle at the player on both builds.

## v1.13.0

Damage numbers no longer draw over panels, and chests open with a gold burst, shipped as version 1.13.0.

## Bug fixes

- **Damage numbers stay in the arena.** Floating damage text now hides while level up, chest, merchant, or result panels are open.

## Improvements

- **Chest burst.** Opening a chest pops a gold burst and ring at the player on both builds.

## v1.12.0

Enemy spawn portal sparkles, footstep dust, and gem magnet streaks, shipped as version 1.12.0.

## Improvements

- **Spawn sparkles.** Enemies now pop in with a small violet portal burst instead of appearing silently.
- **Footstep dust.** Running kicks up a small dust puff at the feet, respecting the effect quality setting.
- **Gem streaks.** Gems flying to the player under magnet pull leave a short cyan streak.

## v1.11.0

Negative health display fix, weapon orb trails, and a heal burst sparkle, shipped as version 1.11.0.

## Bug fixes

- **Health never shows negative.** The health text now clamps at zero on the death frame and on the result screen.

## Improvements

- **Weapon orb trails.** Orbiting weapon orbs leave short fading trails so the orbit reads as a ring.
- **Heal burst.** Healing now pops a green sparkle burst at the player.

## v1.10.0

Explosion embers, chain lightning sparkles, boss and elite death shake, and larger weapon orbit orbs, shipped as version 1.10.0.

## Improvements

- **Explosion embers.** Explosions now throw element colored ember particles on top of the ring flash.
- **Chain sparkles.** Chain lightning arcs sparkle at each jump point as they strike.
- **Death shake.** Boss and elite deaths kick the screen on both builds.
- **Bigger orbit orbs.** Weapon orbit orbs are larger and ride a wider orbit so they read at a glance.

## v1.9.0

Element hit sparks, bigger elite and boss death bursts, cast flashes with per element shot sounds, orbiting weapon orbs, ambient motes, and native allocation cuts, shipped as version 1.9.0.

## Improvements

- **Element hit sparks.** Hits on burning, frozen, wet, or shocked enemies now spark in that element color instead of always gold.
- **Big deaths.** Boss and elite deaths now burst larger and add a shockwave ring on both builds.
- **Cast feedback.** Fresh shots flash at the muzzle and play a shot sound pitched per element, matching both builds.
- **Weapon orbit orbs.** One small element orb circles the player per owned weapon, larger and whiter when evolved.
- **Ambient motes.** Slow drifting motes float through the arena air, respecting the effect quality setting.
- **Level up sparkles.** Rising sparkles join the level up ring.
- **Native optimization.** View sync and particles now reuse scratch buffers and cached renderers instead of allocating every frame.

## v1.8.0

Element status tints, projectile trails, Unity effect quality wiring, richer sound effects, and a localization parity guard, shipped as version 1.8.0.

## Improvements

- **Element status tints.** Burning, frozen, and wet enemies now tint toward their element color on both builds.
- **Projectile trails.** Munitions leave fading element-colored trails in the air.
- **Effect quality toggle (Unity).** The existing quality setting now actually scales particle counts and caps, matching the web build.
- **Richer sound effects.** Shots, hits, and hurt now use square and noise waveforms instead of plain sine tones in Unity.
- **Localization parity test.** A new guard test keeps the Unity English and Indonesian dictionaries in lockstep with no duplicate keys.

## v1.7.0

Frost Fan weapon, Necromancer enemy, Greed Orb passive, Glass Cannon relic, music toggle, and Book icons, shipped as version 1.7.0.

## New features

- **Frost Fan weapon.** A fast ice projectile that freezes enemies it pierces.
- **Necromancer enemy.** A ranged summoner that raises shadows while shooting from afar.
- **Greed Orb passive.** Each level raises the chance of finding coins on kills.
- **Glass Cannon relic.** Trade max health for a large damage boost scaled by grade.

## Improvements

- **Music toggle.** Music can now be muted separately from sound effects in settings.
- **Book icons.** Weapon and relic rows in the Book carry their icons.

## v1.6.0

Ember Crater area, Phoenix Feather revive, damage numbers toggle, boss area label, and continue time label, shipped as version 1.6.0.

## New features

- **Ember Crater area.** A fourth night area with dark basalt ground, 1.9 scaling, and a 48 enemy final wave.
- **Unlock chain.** Areas now unlock in sequence: clear Hutan Senja for Reruntuhan Kristal, Reruntuhan for Mirror Lake, and Mirror Lake for Ember Crater.
- **Phoenix Feather relic.** Revive once at half health with brief immunity when a run would otherwise end.

## Improvements

- **Damage numbers toggle.** Floating damage numbers can be turned off in settings on both builds.
- **Boss bar area label.** The boss bar now names the area boss beside its BOSS label.
- **Continue time label.** The continue button shows how far the saved run had survived.

## v1.5.0

Boss and elite banners verified by test, charge telegraphs in Unity, FPS counter, kill milestones, and menu fire glow, shipped as version 1.5.0.

## Improvements

- **Boss and elite banners verified.** A PlayMode test now raises the banner in the arena scene and checks elite names localize instead of showing raw identifiers.
- **Charge telegraphs in Unity.** Charger and boss windups draw a red aim line matching the web build.
- **FPS counter.** A small frame-rate readout sits under the coin counter so performance on the phone is visible at a glance.
- **Kill milestone banners.** Every hundred kills raises a center banner with the milestone count.
- **Menu fire glow.** The campfire in the menu scene breathes with a pulsing warm glow.

## v1.4.0

Boss and elite banners, chest glow, ultimate ready tick, and elite display names, shipped as version 1.4.0.

## Improvements

- **Boss and elite banners.** Boss spawns and elite arrivals now announce themselves with a center banner naming the area boss or the elite.
- **Elite display names.** Elite arrivals now show proper localized names such as Ash Knight and Mist Witch instead of raw identifiers.
- **Ultimate ready tick.** A soft pickup tick sounds the moment the ultimate meter fills.
- **Chest glow pulse.** Chest and treasure drops pulse with a warm glow so they read clearly in the dark.

## v1.3.0

Distinct enemy silhouettes, crystal decor, HUD counter icons, dash ready tick, and panel portraits, shipped as version 1.3.0.

## Improvements

- **Distinct enemy silhouettes.** Winged flyers gain pointed ears, archers gain a hood arc, and bulky horned brutes grow rocky head spikes.
- **Crystal decor.** Cyan crystal clusters join the arena scatter beside rocks, glow flowers, and lantern posts.
- **HUD counter icons.** Kill and coin counters gain small skull and coin icons beside their text.
- **Dash ready tick.** A soft click sounds the moment dash comes off cooldown.
- **Panel portraits.** Pause and result screens show your hero portrait, the result title now tints by victory or defeat, and merchant goods carry icons.
- **Menu trio reposition.** The campfire trio huddles fully clear of the menu card at the lower left.

## v1.2.0

Crispier stickmen, crowned elite variants, lantern posts, boss label, and level up rings, shipped as version 1.2.0.

## Improvements

- **Higher resolution stickmen.** Figure canvases grew from 32 to 48 pixels at matched world size, so limbs and props stay crisp on phones.
- **Clothed figures and capes.** Stickmen gain torso clothing fills, shoulder pads on bulky figures, and a cape for crowned elites and the boss.
- **Crowned elite variants.** Elite charger, summoner, tank, and bat queen now have their own crowned sprites instead of scaled base forms.
- **Lantern post decor.** Warm lamp posts join rocks and glow flowers in the arena scatter on both builds.
- **Boss label and card tints.** The boss bar gains a BOSS label, upgrade cards tint toward their element color, crit damage numbers render larger, and the menu trio huddles fully visible beside the fire.
- **Level up rings.** Leveling up emits an expanding light ring around the player on both builds.

## v1.1.0

Visual and interface polish: richer stickmen, menu and panel icons, HUD weapon icons, and varied ground decor, shipped as version 1.1.0.

## Improvements

- **Richer stickmen.** Clothing fills, shoulder pads on bulky figures, and a cape for crowned figures on both builds.
- **Icon menu buttons.** Main menu actions carry pixel icons, area rows carry landscape thumbnails, and character rows carry stickman portraits.
- **HUD weapon icons.** Owned weapons show element icons beside the summary text, rebuilt only when the loadout changes.
- **Varied ground decor.** Grass tufts are joined by rocks and glow flowers scattered by the same deterministic hash.
- **Relic icons.** Relic choices now carry per relic icons on both builds.
- **Damage text outlines.** Damage numbers gain a dark outline for readability over bright effects.
- **Elite and boss death bursts.** Elite and boss kills now emit a large explosion ring in addition to loot.

## v1.0.0

Splitter enemy, boomerang weapon, crit passive, soul relic, third area, stickman presentation, menu scene, and bug fixes, shipped as version 1.0.0.

## New features

- **Splitter enemy.** A golem that splits into two shadows when killed, queued safely at the end of the frame on both builds.
- **Gale Boomerang.** A wind weapon that flies out, turns back to the player, and hits on both legs of the trip.
- **Crit Charm passive.** Each level adds 0.15 to the critical damage multiplier on top of the base 1.8.
- **Soul Siphon relic.** Every kill restores health scaled by relic grade.
- **Mirror Lake area.** A third night area with teal ground, earlier splitter spawns, and a 42 enemy final wave at 1.55 scaling.
- **Stickman presentation.** Characters, enemies, and the boss are now code drawn genderless stick figures with walk animation, class props, and distinct enemy silhouettes on both builds.
- **Menu scene.** The main menu is now a night campfire scene with layered hills, moon, stars, and the three heroes around the fire.
- **Readable skill effects.** Projectiles take element shapes, chain lightning draws its bolts, explosions show expanding rings, and upgrade cards carry icons.

## Improvements

- **Screen shake toggle.** Camera shake can now be turned off in settings on both builds.
- **Low health heartbeat.** Below 25 percent health a soft double thump pulses about once per second.
- **Deferred spawns.** Summoner summons and the boss final wave now spawn through the end of frame queue instead of mid iteration.

## Bug fixes

- **Mid iteration spawn crash risk (Unity).** Spawning enemies while iterating the enemy list could throw during summoner ticks and boss death; spawns are now queued and processed after the systems update.
- **Chest reopen loop.** Opened chest drops were never removed, so the relic sheet reopened forever and the run could not continue; drops are now consumed on open.
- **Touch dash ignored.** The touch dash flag was cleared every frame before use, and stationary dashes now dash toward facing.
- **Ground scroll stutter.** The ground quad snapped in large steps behind the camera; it now follows continuously with a world locked texture offset.
- **Ultimate button meter.** The ultimate button now shows its percentage and only enables at a full meter on both builds.

## v0.8.0

New enemy and weapon forms, screen shake, hit feedback, auto pause, and save backup, shipped as version 0.8.0.

## New features

- **Wisp enemy.** A fast flyer that weaves through the horde and ignores separation steering.
- **Comet Mortar.** A fire weapon that lobs explosive shells onto target clusters for area damage.
- **Wisdom Orb passive.** Each level adds 8 percent bonus experience from every source.
- **Frost Ward relic.** Contact hits hinder nearby enemies and slow their approach.

## Improvements

- **Screen shake.** Explosions, bomber detonations, and damage taken kick the camera briefly on both builds.
- **Hit sounds.** Damage numbers now trigger a throttled hit tick in the web and Unity builds.
- **Auto pause.** Hiding the tab or backgrounding the app opens the pause screen instead of letting the run continue unattended.
- **Save backup.** Every persist keeps the previous valid save as a fallback if the main file is corrupted.

## v0.7.0

New enemy types, separation steering, daily nights, and mobile comfort settings, shipped as version 0.7.0.

## New features

- **Bomber, brute, and spitter.** A suicide spider joins the roster already shipped, plus an armored brute and a ranged spitter that leaves poison pools on both builds.
- **Daily Night.** A date seeded run mode on the main menu, identical for every player on the same day.
- **Separation steering.** Enemies push each other apart through the spatial grid so hordes stop stacking into one point.

## Improvements

- **Haptics.** Damage triggers a short device vibration when the new vibration setting is on.
- **Text scale that applies.** The text size setting now scales the Unity canvas live instead of only storing the value.
- **Ground texture.** Tileable value noise ground with wrapped speckles replaces the flat composite, removing visible repeat seams.

## Bug fixes

- **Duplicate localization keys.** Daily Night and vibration strings were inserted into the wrong dictionary and crashed startup with a duplicate key error.
- **Ground quad scale.** The ground quad was scaled far too large, so one texture repeat filled a fifth of the screen as coarse blocks.

## v0.6.0

Bomber enemy, boss charge attacks, character ultimates, and presentation pooling, shipped as version 0.6.0.

## New features

- **Bomber enemy.** A fast spider that flashes its fuse near the player and explodes for area damage to both sides.
- **Boss charge.** From phase 2 the boss telegraphs and charges across the arena between bullet patterns.
- **Character ultimates.** Lira heals on ultimate, Brann gains three seconds of immunity plus a small heal, and Sefa refunds part of the meter.

## Improvements

- **View pooling.** Enemy, projectile, gem, and drop views are recycled instead of created and destroyed, cutting runtime allocation churn on mobile.
- **Transitions and hurt feedback.** Scene fade-ins on menu and arena, plus a red vignette flash on damage and a low health pulse.
- **Procedural ground.** The Unity ground is now a generated textured soil patch with night tint instead of flat color tiles.

## Bug fixes

- **Fade null reference.** Scene fade overlays were built from a text component lookup that returned null and aborted screen construction.
- **Bundle flag leak (build tool).** The app bundle flag is now reset on every build run so APK builds cannot come out in bundle layout.

## v0.5.0

Visual overhaul and mobile polish with emulator verified runtime, shipped as version 0.5.0.

## Improvements

- **Readable ground.** Composite CC0 floor texture with night tint replaces the flat single colour ground on both builds.
- **Animated enemies.** CC0 walk cycle sheets for shadow, golem, charger, and the boss captain, chosen by movement direction.
- **Scene grounding.** Blob shadows, hashed grass decor, smooth lantern glow, vignette, and a boss health bar in the HUD.
- **Mobile layout.** Constant-height canvas scaling, larger touch targets, and touch-first control hints on touch devices.
- **Runtime proof.** PlayMode smoke tests load both scenes and click through to the arena, and the APK is installed and screenshotted on an emulator during development.

## Bug fixes

- **Arena texture crash.** Floor textures were not readable for compositing, which aborted arena startup. The importer now marks floors readable and the builder falls back safely.
- **Bundle flag leak.** The Android build tool now resets the app bundle flag on every run, so APK builds can no longer come out in bundle layout.

## v0.4.0

Mobile-first touch repair and polish on both builds, shipped as version 0.4.0.

## Improvements

- **Working touch input.** The Unity UI module now carries a programmatically built action asset for mouse and touchscreen, and the project uses both input systems, so every menu button and touch control responds on device.
- **Mobile layout.** Constant-height canvas scaling, larger menu and touch buttons, and bigger HUD text for landscape phones.
- **Touch-first hints.** Menus describe touch controls on touch devices and only mention keyboard keys when a keyboard is present.
- **Scene grounding.** Blob shadows under characters and enemies, hashed grass decor across the ground, and a boss health bar in the HUD.

## Bug fixes

- **Unclickable menus.** Buttons rendered but never received pointer events because the input handler was set to the legacy system only and the UI module had no actions assigned.
- **Duplicate localization keys.** The touch hint keys were inserted twice into the English dictionary, which made the whole localization table fail to initialize.

## v0.3.0

Content expansion, balance tooling, and runtime smoke tests, shipped as version 0.3.0.

## New features

- **Six new weapons.** Tidal Bolt, Storm Orbit, Stone Chain, Gale Aura, Dawn Chain, and Ember Mine join the arsenal on web and Unity.
- **New passives and relics.** Crit Stone and Blood Chalice passives, plus XP Surge, Armor Plating, Dash Echo, and Soul Lantern relics, all wired into both simulations.
- **Balance CSV pipeline.** Enemies, weapons, and passives import from spreadsheet CSV into the Unity database during setup, guarded by a validator that fails the build on broken references.
- **Runtime smoke tests.** PlayMode tests load the menu and arena scenes and run real frames, catching scene build errors before they reach a device.
- **Stress test.** A headless simulation run exercises the 300 enemy cap for a full minute.

## v0.2.0

Animated CC0 sprite sheets and the completed system pass on web and Unity, shipped as version 0.2.0.

Native Android port of the same game, built with Unity 6.3 and attached to the v0.1.0 release as assets. Completed systems: all relic effects, Kurnia Fajar chest gifts, fusion bookmarks, class path purchases, full hybrid element attacks, weapon modifier cards with bounce, fog and meteor rain events, a spatial grid for enemy queries, synthesized music, URP pipeline with Pixel Perfect Camera in the Unity build.

## New features

- **Android APK.** ARM64 IL2CPP build (package `com.nekonaru.nocxur`, min API 25) from the Unity port under `unity/`.
- **Unity EditMode tests.** Twenty two C# tests mirroring the web simulation suite, all passing.
- **Animated enemies.** Undead Pirate CC0 walk cycles for the shadow, golem, charger, and the boss captain, picked by movement direction.
- **Completed systems.** All relic effects, Kurnia Fajar, fusion bookmarks, class path purchases, full hybrid element attacks, modifier cards, fog and meteor events, spatial grid queries, synthesized music, URP pipeline, and Pixel Perfect Camera.

## v0.1.0

First playable release: a complete ten minute night run with elemental combat, fusions, relics, and permanent research, fully offline in the browser.

## New features

- **Night runs.** Landscape runs of about ten minutes with XP gems, mana balls, level up cards, and a dawn deadline.
- **Elemental weapons.** Six weapons across fire, water, earth, lightning, and light, with passives, evolutions, and eight fusions.
- **Elites and final boss.** Four scheduled elites and a three phase boss guarding the final wave.
- **Areas.** Hutan Senja at launch, Reruntuhan Kristal after the first clear, and infinite mode on cleared areas.
- **Meta progression.** Coins, a 40 node research tree, class points, three characters, trials, relic sheets, Book, and Journal.
- **Offline save.** Versioned local save with checksum and a mid-run restore point.

## Improvements

- **Generated art.** All sprites are drawn by code in this repository, with no binary art assets.
- **Zero dependencies.** The game runs from plain modules with a built-in local server.

## Bug fixes

- **Initial release.** No bug fix history yet.
