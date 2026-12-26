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

Skill cards preview cast intervals or bonuses and show the corresponding evolution partner. There are 18 active techniques with six slots, six support abilities and five skill combinations. The twelve additional attacks have original full-color icons in SkillIcons.png. The cards, evolution partners, pickup animation, combat slots, pause screen and damage report use the same art in both renderers. Home links to the equipped weapon. The workshop makes books, armor materials and rings. Its five selectors cover only armor. Idle rewards no longer duplicate the equipped weapon. Each full six hours in a regular claim earns a chest key. Opening a preview never equips or consumes a duplicate. The results screen shows the item and player XP progress.

Combat uses a scrolling mine, nearby collision queries and timed waves. Normal and Hard award XP for kills and mining. Floor advancement requires breaking 16, 20, 24, 28 and 32 veins in the opening five floors, then two more per five-floor block up to twelve extra. Green, purple and red seams provide mining speed, extra XP and stronger blasts. The home screen shows permanent power and a recommendation for the selected floor. Linked deposits detonate in sequence. Every fifth floor requires defeating its guardian before the fall. Practice retains XP pickups. Only captains and guardians telegraph in red. Only owned weapons can be equipped. Chests and victory rewards can unlock four more weapons, with their own copies, levels and ranks. All seven awaken at expedition level six. The original images and music remain in place. The effects bank contains 135 takes for 70 events. The web and Unity mixers reduce low-priority collisions during prominent cues.

The story, home start, retries and four challenges use a 2.64-second lift ride with the equipped weapon and destination objective. A tap after 0.55 seconds skips to braking. The ride suspends combat and timers. Mining challenge entry loads the seven deposits directly to avoid playing two entrances. Ordinary floor collapses show the next floor, area and guardian route within the existing fall. The three new effects use the shared effects bank. No dependencies were added. The journal expands old equipment arrays from eight to twelve slots on load and clears the old form override without granting or removing inventory.

A cave visit has seven single-use deposits, including the one dedicated material in a guardian vault. Finishing all seven, leaving voluntarily or reaching the time limit closes the visit. Side caves restore the position on the same floor. Every fifth successful floor in Normal or Hard settles its rewards, shows them for 5.2 seconds and returns home with the next floor selected. The home start button begins a new expedition. Defeats, practice, mining challenges and boss rush keep their normal results controls.

Combat uses 24 original transparent sprites in CombatArt.png for seven weapons, eighteen attacks, six support pickups and enemy attacks. Weapon motion uses a shared hand anchor. Enemy projectiles draw above player effects. Crowded damage numbers are filtered separately from hit calculation and the damage report. The save format is unchanged.

The twelve guardians now have separate attacks with movement-based counters. Guardians.png contains two forms and one ability sprite per guardian. They change form at 50% HP and enrage at 20%. The shared armor mechanic is gone. Only the golden scarab can be lured into a gold outcrop, which interrupts it and multiplies damage by 1.5 for three seconds. Random rockfalls pause during guardian combat. GuardianMoves.cs handles attack timing and collisions. GuardianArt.cs draws the matching telegraphs, forms and hints in Unity and the browser.

The .NET 8 harness passed 871 checks across 7,664 draws, including ownership, legacy saves, power, loot, kill XP, special strata and twelve skill icons in five contexts. The tests exercise each weapon before and after awakening, all active skills, support pickups, projectile art, pause behavior and render-time random state. Seeded Web runs with all seven weapons reached the fifth-floor vault. Separate browser checks set up each of the twelve encounters and adjusted HP to exercise both phase transitions. These checks do not measure uninterrupted progression through floor 60. The mobile Chromium test also checked the colored icons, evolution partner and skill pickup at portrait resolution. A browser test loaded an eight-slot save, obtained a new weapon from a seeded chest, equipped and upgraded it, then verified both weapons after reload. A mobile Chromium simulation exercised lift entry, cave entry and exit, fifth-floor payout and returning to the sixth floor from home. All 70 effects passed the Web Audio playback check. Unity Editor compilation, device runs and store builds have not been verified. No production backend, payments or monetized balances are connected. The player data here belongs to the playtest.

## Workflow and constraints

- Use feature branches and pull requests into `main`. Read `AGENTS.md` and `CLAUDE.md`.
- Keep source assets and Unity metadata together. Automate setup and avoid manual editor changes.
- Do not presume local drive names. Lightweight browser-based work can continue when the Windows development PC is unavailable.
- Eight owner-supplied music tracks are routed by Score.cs. The web player attempts autoplay at launch and resumes on ordinary game input if the browser requires a gesture. Music and effects can be muted independently. Preserve the owner's originals and keep replacement filenames stable.
- Keep approved design decisions separate from test tuning. The consolidated design draft is tracked in [PR #1](https://github.com/nyooooooooichi/DEEP-RELIC/pull/1).
