# DEEP RELIC — Project Status

Updated 2026-12-26

## Project identity

- NOVA studios / DEEP RELIC. Offline-capable fantasy mining and action RPG for portrait iOS and Android phones.
- Unity 6.7 LTS (6000.7.0f1), C#. PC is for development only.
- Repository https://github.com/nyooooooooichi/DEEP-RELIC

## Playtest

The Unity project is present. The configured build scene is `Assets/Scenes/MainGame.unity`. The new runtime entry point assembles the UI and game on Play without editing the imported scenes. See [the Japanese playtest guide](PLAYTEST.md) for controls, tuning assumptions and verification boundaries.

Home uses the original art with a five-floor selector, a dedicated start button and a shared tab bar. The clock and the energy counter open the manual idle-reward screen. Tall screens extend the tab layout around the original playfield without changing combat coordinates. The first two daily quick claims cost 15 energy each. The next two require one full in-game promo each. See the playtest guide for provisional timings and local-only validation.

Menus confirm on release and allow drag-out cancellation. The armory shows equipped slots and a filtered inventory. Weapon changes require confirmation after a stat preview. Combat gestures remain immediate.

The bottom-right shop uses playtest diamonds for normal keys and the existing ore sale rates. The settings menu lists exploration records under profile settings. A local portrait choice is saved with the journal.

The armory lists slot groups in body order, with descending rarity within each group. The player can inspect the rarity ladder and independently upgrade or equip duplicate weapons. Old weapon material counts appear as individual N weapons.

All five main tabs share the bottom navigation. The workshop links to the ore catalog from its header. Backdrop taps dismiss purchase, idle reward and retreat confirmations without activating underlying controls. The upper backdrop also closes armory details and the rarity guide.

Skill cards preview cast intervals or bonuses and show the corresponding evolution partner. There are 18 active techniques with six slots, six support abilities and five skill combinations. Home links to the equipped weapon. The workshop offers eight direct item selectors and links its reward preview to the matching equipment type. Opening a preview never equips or consumes a duplicate. The results screen shows the item and player XP progress.

Combat uses a scrolling mine, nearby collision queries and timed waves. In Normal and Hard, break mineral veins to gain expedition levels and collapse the floor. Linked deposits detonate in sequence. Every fifth floor requires defeating its guardian before the fall. Practice retains XP pickups. Only captains and guardians telegraph in red. Four alternate weapon forms share the equipped item's stats and all seven weapons awaken at expedition level six. The original images and music remain in place. The effects bank contains 135 takes for 70 events. The web and Unity mixers reduce low-priority collisions during prominent cues.

The story, home start, retries and four challenges use a 2.64-second lift ride with the equipped weapon and destination objective. A tap after 0.55 seconds skips to braking. The ride suspends combat and timers. Mining challenge entry loads the seven deposits directly to avoid playing two entrances. Ordinary floor collapses show the next floor, area and guardian route within the existing fall. The three new effects use the shared effects bank. No new dependency or save format change is required.

A cave visit has seven single-use deposits, including the one dedicated material in a guardian vault. Finishing all seven, leaving voluntarily or reaching the time limit closes the visit. Side caves restore the position on the same floor. Every fifth successful floor in Normal or Hard settles its rewards, shows them for 5.2 seconds and returns home with the next floor selected. The home start button begins a new expedition. Defeats, practice, mining challenges and boss rush keep their normal results controls.

The .NET 8 harness passed 530 checks across 3,554 draws. A mobile Chromium simulation exercised lift entry, cave entry and exit, fifth-floor payout and returning to the sixth floor from home. All 70 effects passed the Web Audio playback check. Unity Editor compilation, device runs and store builds have not been verified. No production backend, payments or monetized balances are connected. The player data here belongs to the playtest.

## Workflow and constraints

- Use feature branches and pull requests into `main`. Read `AGENTS.md` and `CLAUDE.md`.
- Keep source assets and Unity metadata together. Automate setup and avoid manual editor changes.
- Do not presume local drive names. Lightweight browser-based work can continue when the Windows development PC is unavailable.
- Eight owner-supplied music tracks are routed by Score.cs. The web player attempts autoplay at launch and resumes on ordinary game input if the browser requires a gesture. Music and effects can be muted independently. Preserve the owner's originals and keep replacement filenames stable.
- Keep approved design decisions separate from test tuning. The consolidated design draft is tracked in [PR #1](https://github.com/nyooooooooichi/DEEP-RELIC/pull/1).
