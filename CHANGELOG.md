# Changelog

## Unreleased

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
