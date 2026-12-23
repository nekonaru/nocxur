<div align="center">
  <img src="assets/nocxur-mark.png" alt="Nocxur logo" width="120" />
  <h1>Nocxur: Survive the Night</h1>
  <p><b>Survive a ten minute night of escalating waves, fuse elemental skills,<br/>
  and grow permanent power between runs.</b></p>

  <a href="https://github.com/nekonaru/nocxur/releases"><img src="https://img.shields.io/github/v/release/nekonaru/nocxur?style=flat-square&color=blue" alt="Release" /></a>
  <a href="https://github.com/nekonaru/nocxur/actions/workflows/ci.yml"><img src="https://github.com/nekonaru/nocxur/actions/workflows/ci.yml/badge.svg" alt="CI" /></a>
  <img src="https://img.shields.io/badge/JavaScript-ES2022-F7DF1E?style=flat-square&logo=javascript&logoColor=black" alt="JavaScript" />
  <img src="https://img.shields.io/badge/Platform-Web%20Browser-5EE6E6?style=flat-square" alt="Platform" />
  <img src="https://img.shields.io/badge/License-MIT-green?style=flat-square" alt="License" />
  <img src="https://img.shields.io/badge/Status-Active-brightgreen?style=flat-square" alt="Status" />
</div>

<br />

**English** | [Bahasa Indonesia](README.id.md)

> [!NOTE]
> Nocxur runs fully offline in the browser. Progress is stored only in your browser local storage on this device. No account, no ads, and no network calls are made by the game.

---

## Table of Contents

- [About](#about)
- [Features](#features)
- [Requirements](#requirements)
- [Installation](#installation)
- [Usage](#usage)
- [Display Language](#display-language)
- [Project Structure](#project-structure)
- [Development](#development)
- [Testing](#testing)
- [Security](#security)
- [Continuous Integration](#continuous-integration)
- [FAQ](#faq)
- [Author](#author)
- [Disclaimer](#disclaimer)
- [License](#license)

---

## About

**Nocxur** is a landscape roguelike survival game for the browser. You are the last Lantern Keeper holding one arena through a ten minute night: weapons fire on their own, you steer, dodge, and dash. Kills drop XP gems and mana balls, level ups offer 1 of 3 cards, and the night ends at dawn with a final boss and a final wave. Between runs, coins, research points, and class points unlock permanent growth, new characters, and new areas.

> _"Survive the night. Fuse the elements. Welcome the dawn."_

---

## Features

### Core Loop

| Feature | Description |
|---------|-------------|
| **Ten minute night runs** | Survive to dawn, beat the final boss, and hold the final wave to clear the area |
| **Automatic weapons** | Weapons fire on their own so you focus on moving, dodging, and dashing |
| **Level up cards** | Pick 1 of 3 cards on level up, with a limited reroll and skip per run |
| **Areas** | Unlock in sequence: clear Hutan Senja for Reruntuhan Kristal, clear Reruntuhan Kristal for Danau Cermin, and clear Danau Cermin for Kawah Bara, then replay cleared areas in infinite mode |
| **In-run events** | A Merchant around minute 5, treasure boxes from kill milestones, boss and elite chests |

### Combat and Elements

| Feature | Description |
|---------|-------------|
| **Sixteen weapons** | Light Arrow, Flame Bolt, Earth Orbit, Chain Lightning, Dew Aura, Rune Mine, Zephyr Blade, Tidal Bolt, Storm Orbit, Stone Chain, Gale Aura, Dawn Chain, Ember Mine, Comet Mortar, Gale Boomerang, and Frost Fan, each with 8 levels |
| **Passives and evolutions** | Fifteen passives feed paired evolutions when a maxed weapon meets its partner passive |
| **Element fusions** | Eight hybrid fusions (Steam, Lava, Solar, Ember Storm, Ice, Storm, Crystal, Tempest) free a weapon slot |
| **Element reactions** | Conduction, shatter, steam, fire spread, judgment, and crystallization, each capped at one reaction level |
| **Elites and boss** | Four scheduled elites and a three phase final boss with telegraphed attacks |
| **Ultimate meter** | Mana balls from elites and milestones fill the meter for one screen clearing ultimate |
| **Weapon modifiers** | Piercing, extra shots, power, area, rapid fire, and bounce cards that attach to one weapon |
| **Kurnia Fajar and events** | Rare chest gifts with a free fusion or full ultimate, fog at minute 3, and meteor rain at minute 6 |

### Meta Progression

| Feature | Description |
|---------|-------------|
| **Research tree** | 40 permanent nodes across 8 branches, bought with research points |
| **Coins and class points** | Coins unlock characters and basics, class points open character paths |
| **Three characters** | Lira the Lantern Keeper, Brann the Old Shield, and Sefa the Storm Witch |
| **Trials** | An optional pre-run curse with harder enemies and multiplied rewards |
| **Relics** | Grade based relics from chests, with sheet reroll and discard |
| **Book and Journal** | Discovery entries for weapons, relics, ultimates, elites, and area lore |

### Presentation and Data

| Feature | Description |
|---------|-------------|
| **Code drawn sprites and particles** | Stickman characters and enemies drawn in code with walk cycles and class props, generated element sprites and icons, spawn and death bursts, trails, hit sparks, and damage numbers |
| **Offline save** | Versioned local save with checksum, plus a mid-run restore point |
| **Synthesized music** | A generated pad loop, no audio files needed |
| **English and Indonesian UI** | Switchable in Settings, remembered between sessions |

---

## Requirements

| Dependency | Minimum Version | Notes |
|------------|-----------------|-------|
| **Node.js** | 20 | Only to serve the game locally, no dependencies to install |
| **Modern browser** | Current Chrome, Edge, Firefox, or Safari | Required to play, touch or keyboard supported |

> [!TIP]
> If you only want to play, open the live build at https://nekonaru.github.io/nocxur/ in your browser, or clone the repository and run `npm start`. There is no build step and nothing to install.

### Never used a terminal? Start here

<details>
<summary><b>How to open a terminal on Windows</b></summary>

1. Press the **Windows** key, type `PowerShell`, then press **Enter**
2. A blue window opens. That is where you type commands
3. Every `npm ...` or `git ...` command in this guide is typed in that window, followed by **Enter**

</details>

---

## Installation

### Play online (fastest)

Open https://nekonaru.github.io/nocxur/ in a modern browser. It is the same web build as running `npm start` locally, always updated from the latest release.

### Option A: Run the game (easiest)

1. Get the code with Option B step 1 below, or download the ZIP from the repository page
2. Open a terminal in the project folder
3. Run `npm start`
4. Open http://localhost:8080 in your browser

> [!IMPORTANT]
> Keep the terminal window open while you play. Close it or press `Ctrl+C` in it to stop the local server. Progress is saved in the browser, so use the same browser and the same localhost address to keep your save.

### Android build

Two Android downloads are available:

- `Nocxur.apk`: the Unity port
- `NocxurWeb.apk`: the exact web build hosted in a WebView

1. Download either APK from the [Releases](https://github.com/nekonaru/nocxur/releases) page
2. Install it on Android 7.1 (API 25) or newer and open Nocxur
3. Both APKs are debug signed test builds, meant for sideload testing. A Play Store release needs your own upload keystore

To build the Unity APK yourself, install Unity 6.3.30f1 with the Android module from Unity Hub, then run the setup, test, and build scripts from Option B step 2 in order: `scripts/unity-setup.ps1`, `scripts/unity-test.ps1`, `scripts/unity-build.ps1`. The result is `Builds/Nocxur.apk`.

To build the WebView APK, set `ANDROID_SDK_ROOT` and `JAVA_HOME`, then run `scripts/build-web-apk.ps1`. The result is `Builds/NocxurWeb.apk`.

### Option B: Build from source (for development / to read or change the code)

#### 1. Get the project code

<details>
<summary><b>I have Git installed</b></summary>

```bash
git clone https://github.com/nekonaru/nocxur.git
cd nocxur
```

</details>

<details>
<summary><b>I don't have Git</b></summary>

1. Open the repository page on GitHub
2. Click the green **`Code`** button, choose **`Download ZIP`**
3. Extract the ZIP to a folder of your choice
4. In the terminal, go into the extracted folder, for example:

```bash
cd Downloads/nocxur-main
```

</details>

#### 2. Install dependencies and verify

There are no dependencies to install. Verify the project:

```bash
npm run verify
```

> [!IMPORTANT]
> `npm run verify` must pass with all tests green. A red verify means do not start a run, fix the failure first.

#### 3. Run the game

```bash
npm start
```

Open http://localhost:8080 in your browser. There is no build output because the game ships as plain modules.

---

## Usage

### First launch

1. Pick **Start Night** on the main menu (Lira and Hutan Senja are selected by default)
2. Move with **WASD**, the arrow keys, or the floating touch joystick on the left half of the screen
3. Press **Space** or **Shift**, or the DASH button, to dash with brief immunity
4. Press **F** or the ULTIMATE button when the mana meter is full

> [!NOTE]
> Weapons fire automatically. Your only jobs are positioning, dash timing, and picking cards well when you level up.

### Everyday use

- Spend coins and research points between runs on the Research screen, character unlocks, and class paths
- Open **Area** to replay cleared areas in infinite mode or take on the next locked area in the unlock chain
- Open **Trial** before a run to trade a curse for multiplied rewards
- Open **Book** and **Journal** to see what you have discovered and what is still hidden
- Press **Esc** or the pause button to pause, resume, or quit a run from the pause menu

---

## Display Language

The game UI is available in **English** (source) and **Bahasa Indonesia**.

1. Open **Settings** on the main menu
2. Under **Language**, pick **English** or **Bahasa Indonesia**
3. Menu labels switch immediately and the choice is remembered between sessions

---

## Project Structure

```
nocxur/
├── index.html                    # page shell and screen containers
├── style.css                     # landscape HUD, menus, cards, and panels
├── assets/
│   ├── cc0/                      # CC0 sprite art, sheets, and license texts
│   ├── icon.png                  # app icon (pixel lantern and moon)
│   ├── nocxur-mark.png           # logo used in this README header
│   └── ASSET_LICENSES.md          # third party asset credits
├── android-web/                  # WebView shell hosting the exact web build
│   └── src/com/nekonaru/nocxurweb/MainActivity.java  # serves assets over a local https origin
├── src/
│   ├── data.js                   # all balance data: weapons, enemies, areas, research
│   ├── sim.js                    # simulation core: combat, spawns, reactions, results
│   ├── save.js                   # local save with version and checksum
│   └── client/
│       ├── main.js               # screens, HUD, cards, loop, and save wiring
│       ├── render.js             # canvas renderer and generated pixel sprites
│       ├── input.js              # keyboard and touch joystick input
│       ├── audio.js              # tiny WebAudio sound effects with a concurrency cap
│       └── strings.js            # English (source) and Indonesian UI strings
├── docs/
│   └── specs/
│       └── mvp.md                # playable MVP spec with machine checkable criteria
├── scripts/
│   ├── serve.mjs                 # zero dependency local server (npm start)
│   ├── verify.mjs                # tests plus punctuation rule gate
│   ├── unity-setup.ps1           # Unity batchmode project setup
│   ├── unity-test.ps1            # Unity EditMode tests in batchmode
│   ├── unity-build.ps1           # Unity Android APK build in batchmode
│   └── build-web-apk.ps1         # WebView APK build (aapt2, javac, d8, apksigner)
├── tests/
│   ├── sim.test.js               # simulation rules and balance tests
│   ├── save.test.js              # save round trip and tamper tests
│   ├── version-tag.test.js       # web menu version tag matches package version
│   ├── balance-parity.test.js    # web balance data matches the Unity database
│   ├── render-smoke.test.js      # renderer draws every area and the boss without errors
│   ├── soak.test.js              # long runs across configurations stay sane
│   └── assets.test.js            # referenced art assets exist
├── unity/                        # Unity 6.3 project (native Android port, ARM64 IL2CPP)
│   └── Assets/_Game/             # C# scripts, scenes, and the generated database asset
├── .github/
│   └── workflows/
│       ├── ci.yml                # syntax check, tests, and punctuation gate on every push
│       └── pages.yml             # deploys the web build to GitHub Pages
├── package.json
├── LICENSE
├── README.md                     # main documentation (English)
└── README.id.md                  # documentation (Bahasa Indonesia)
```

---

## Development

### Adding or tuning balance content

1. Edit only `src/data.js` (enemy stats, weapon numbers, area bands, research nodes)
2. Run `npm run verify` and fix any failing balance test instead of weakening it
3. Play one full night from `npm start` and check the run length and difficulty feel

### Adding a new user facing string

1. Add the key to both dictionaries in `src/client/strings.js` (English first, then Indonesian)
2. Use it through the `t()` helper in `src/client/main.js`
3. Run `npm run verify` so the punctuation rule covers the new text

> [!WARNING]
> Balance numbers belong in `src/data.js`. Do not hardcode damage, HP, or costs inside `src/sim.js`, or tests and tuning will drift apart.

---

## Testing

Verification before every push, both must be clean:

```bash
npm run verify
```

| Check | Requirement |
|-------|-------------|
| `node --test` | Must pass the full suite (simulation rules, balance clamps, save integrity) |
| Punctuation gate | Zero em dash (U+2014) and zero en dash (U+2013) characters in tracked text files |

CI also syntax checks every JavaScript file with `node --check` before running the same verify gate.

---

## Security

Nocxur has no accounts, no backend, and makes no network calls from game code. Its dependency list is empty, so there is nothing to audit beyond the standard library. Saves live only in your browser local storage with a checksum that detects corrupted saves, and CI runs the test suite and the punctuation gate on every push.

> [!NOTE]
> Found a security issue? Please report it privately through GitHub Security Advisories as described in [`SECURITY.md`](SECURITY.md). Do not open a public issue with exploit details.

---

## Continuous Integration

| Workflow | Purpose |
|----------|---------|
| `ci.yml` | Syntax check, unit tests, and punctuation gate on every push, pull request, and version tag |
| `pages.yml` | Deploys the web build to GitHub Pages on every push to main |

The workflow runs on Node 24 and fails the push if any check turns red.

---

## FAQ

<details>
<summary><b>No sound on the first click?</b></summary>

Browsers block audio until the first interaction. Clicking Start Night unlocks sound for the session. Check Settings if you muted effects.

</details>

<details>
<summary><b>My progress disappeared?</b></summary>

Progress is stored per browser and per site address (for example http://localhost:8080 or https://nekonaru.github.io/nocxur/). Switching browser, clearing site data, or opening a different address starts a fresh save. Use the same browser and address to keep your progress.

</details>

<details>
<summary><b>Can I play with one thumb?</b></summary>

Yes. Turn Dash off in Settings. Weapons fire automatically, so movement and card choice are the whole game.

</details>

<details>
<summary><b>How do I win a night?</b></summary>

Survive to minute 10, defeat the final boss (Penjaga Kegelapan), then clear the final wave. Clearing an area unlocks its infinite mode and the next area in the chain (Hutan Senja to Reruntuhan Kristal to Danau Cermin to Kawah Bara).

</details>

---

## Author

<div align="center">

| [![Nicolas Dwi Dharma](https://github.com/nekonaru.png?size=100)](https://github.com/nekonaru) |
|:---:|
| **Nicolas Dwi Dharma** |
| [github.com/nekonaru](https://github.com/nekonaru) |

</div>

---

## Disclaimer

Nocxur is an independent original project. All code, text, names, and numbers in this repository were created for Nocxur. Bundled third party CC0 sprite art is credited in [`assets/ASSET_LICENSES.md`](assets/ASSET_LICENSES.md).

---

## License

Distributed under the **MIT License**. See [`LICENSE`](LICENSE) for more information.
