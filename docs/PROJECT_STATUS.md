# DEEP RELIC — Project Status

Updated 2026-12-27

## Project identity

- NOVA studios / DEEP RELIC. Offline-capable fantasy mining and action RPG for portrait iOS and Android phones.
- Unity 6.7 LTS (6000.7.0f1), C#. PC is for development only.
- Repository https://github.com/nyooooooooichi/DEEP-RELIC

## Playtest

The Unity project is present. The configured build scene is `Assets/Scenes/MainGame.unity`. The new runtime entry point assembles the UI and game on Play without editing the imported scenes. See [the Japanese playtest guide](PLAYTEST.md) for controls, tuning assumptions and verification boundaries.

Home uses the original art with a five-floor selector, a dedicated start button and a shared tab bar. The clock and the energy counter open the manual idle-reward screen. Tall screens extend the tab layout around the original playfield without changing combat coordinates. The first two daily quick claims cost 15 energy each. The next two require one full in-game promo each. See the playtest guide for provisional timings and local-only validation.

Menus confirm on release and allow drag-out cancellation. The armory shows equipped slots and a filtered inventory. Weapon changes require confirmation after a stat preview. Combat gestures remain immediate.

The home chest and the bottom-right shop both open the equipment draw. A single pull spends one key. The five-pull option requires confirmation and spends five keys. The preview pool gives each of seven weapons and five armor pieces an equal chance at N rarity. The shop still sells keys for playtest diamonds and buys ordinary ores. The settings menu lists exploration records under profile settings. A local portrait choice is saved with the journal.

The armory uses five columns of compact cards in a vertically scrolling list. The loadout, filters and bottom navigation stay fixed. Dragging cancels the pending item tap. A flick coasts, a touch stops it and the right rail jumps to a distant row. Returning from details or the rarity guide preserves the scroll position. The list materializes only visible rows, including partial rows. Browser and Unity use the same clipping bounds and touch zones. Slot groups stay in body order, with descending rarity within each group. The player can inspect the rarity ladder and independently upgrade or equip duplicate weapons. Old weapon material counts appear as individual N weapons.

All five main tabs share the bottom navigation. The workshop links to the ore catalog from its header. Backdrop taps dismiss purchase, idle reward and retreat confirmations without activating underlying controls. The upper backdrop also closes armory details and the rarity guide.

Skill cards preview cast intervals or bonuses and show the corresponding evolution partner. There are 18 active techniques with six slots, six support abilities and five skill combinations. The twelve additional attacks have original full-color icons in SkillIcons.png. The cards, evolution partners, pickup animation, combat slots, pause screen and damage report use the same art in both renderers. Skill eligibility follows expedition skills and open slots. All weapons use the same pool. Support abilities have six dedicated icons. Weapon awakening at level six remains automatic.

The workshop makes books and rings only. The ring workshop displays all nine recipes with costs and ingredient locations. Three distinct rings can be active. Players can swap a stored ring with an equipped one, with both effects visible. Old saves keep their attack bonuses through automatic migration to the corresponding three rings. Treasury.png supplies original icons, navigation controls and two banners. Ores.png distinguishes the 15 ores and five guardian materials. The new images share the existing render path. The recipes, bonuses, number of slots and key economy are playtest tuning.

The shop draw is the only source of new equipment and copies after the initial loadout. First clears and guardian repeat clears award one key per floor in Normal and two in Hard. Clearing the entire rush gives one. Regular idle claims give one key per six hours, up to four. The results screen shows total keys and player XP progress.

Combat uses a scrolling mine, nearby collision queries and timed waves. Enemy XP comes from collectible crystals. In Normal and Hard a crystal pays 1, 4, 12 or 35 XP on arrival. Magnets attract crystals for three seconds. Floor transitions, cave doors and guardian defeats sweep up remaining XP. Mining grants XP on breaking a vein. A pair of blades now reaches 102 units instead of 90. Floor advancement requires breaking 16, 20, 24, 28 and 32 veins in the opening five floors, then two more per five-floor block up to twelve extra. Green, purple and red seams provide mining speed, extra XP and stronger blasts. The home screen shows permanent power and a recommendation for the selected floor. Linked deposits detonate in sequence. Every fifth floor requires defeating its guardian before the fall. Practice retains XP pickups. Only captains and guardians telegraph in red. Only owned weapons can be equipped. The shop draw can unlock four more weapons with their own copies, levels and ranks. All seven awaken at expedition level six. The original images and music remain in place. The effects bank contains 135 takes for 70 events. The web and Unity mixers reduce low-priority collisions during prominent cues.

The story, home start, retries and four challenges use a 2.64-second lift ride with the equipped weapon and destination objective. A tap after 0.55 seconds skips to braking. The ride suspends combat and timers. Mining challenge entry loads the seven deposits directly to avoid playing two entrances. Ordinary floor collapses show the next floor, area and guardian route within the existing fall. The three new effects use the shared effects bank. No dependencies were added. The journal expands old equipment arrays from eight to twelve slots on load and clears the old form override without granting or removing inventory.

A cave visit has seven single-use deposits, including the one dedicated material in a guardian vault. Finishing all seven, leaving voluntarily or reaching the time limit closes the visit. Side caves restore the position on the same floor. Every fifth successful floor in Normal or Hard settles its rewards, shows them for 5.2 seconds and returns home with the next floor selected. The home start button begins a new expedition. Defeats, practice, mining challenges and boss rush keep their normal results controls.

Combat uses 24 original transparent sprites in CombatArt.png for seven weapons, eighteen attacks, six support pickups and enemy attacks. Weapon motion uses a shared hand anchor. Enemy projectiles draw above player effects. Crowded damage numbers are filtered separately from hit calculation and the damage report. The journal stays on version 1 with additive fields for unlocked and equipped rings.

The twelve guardians now have separate attacks with movement-based counters. Guardians.png contains two forms and one ability sprite per guardian. They change form at 50% HP and enrage at 20%. The shared armor mechanic is gone. Only the golden scarab can be lured into a gold outcrop, which interrupts it and multiplies damage by 1.5 for three seconds. Random rockfalls pause during guardian combat. GuardianMoves.cs handles attack timing and collisions. GuardianArt.cs draws the matching telegraphs, forms and hints in Unity and the browser.

The .NET 8 harness passed 991 checks over 7,718 simulated draws of the screen. Inventory checks cover contact cancellation, inertial scrolling, short filters, restored positions, a million-copy stack and clipped rows at maximum height. A 390×844 mobile Chromium test exercised a touch drag, touch cancellation, wheel scrolling, opening the last slot, returning from details and the rarity guide, dragging the scroll control and changing filters. Tests include ring migration, all recipes in nonsequential order, swaps, a five-pull cancellation and payment, repeated clears, an enemy killed at bow range without immediate XP, identical first choices for the seven starting weapon scenarios with a fixed seed, guardian behavior and attack visuals. In scripted Web runs following veins and choosing the first card, 26 of 28 runs across seven weapons and four random seeds reached the fifth-floor vault. The runs did not measure continuous progression through floor 60. With the same twelve seeds, increasing the reach of twin blades from 90 to 102 moved vault arrivals from nine to twelve. These are automated scenarios, not player win rates.

A mobile Chromium simulation loaded a legacy save, inspected recipe ingredients, crafted and swapped rings, canceled a five-pull, drew five items then one, opened gear details and checked the saved inventory after a reload. Other browser checks covered skill selection, pause, lift, a cave, the fifth-floor payout, starting floor six from home and all 70 effect events. Unity Editor compilation, device runs and store builds have not been verified. No production backend, payments or monetized balances are connected. The player data here belongs to the playtest.

## Workflow and constraints

- Use feature branches and pull requests into `main`. Read `AGENTS.md` and `CLAUDE.md`.
- Keep source assets and Unity metadata together. Automate setup and avoid manual editor changes.
- Do not presume local drive names. Lightweight browser-based work can continue when the Windows development PC is unavailable.
- Eight owner-supplied music tracks are routed by Score.cs. The web player attempts autoplay at launch and resumes on ordinary game input if the browser requires a gesture. Music and effects can be muted independently. Preserve the owner's originals and keep replacement filenames stable.
- Keep approved design decisions separate from test tuning. The consolidated design draft is tracked in [PR #1](https://github.com/nyooooooooichi/DEEP-RELIC/pull/1).
