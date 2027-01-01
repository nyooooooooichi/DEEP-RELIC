# DEEP RELIC — Game Specification

> Status: Consolidated draft from decisions already approved in prior design conversations.
> Version: 0.1 (2026-12-17)
> Updated 2027-01-02
> This document records confirmed decisions only. Items explicitly marked TBD are not approved and must not be invented by an implementation agent.

## 1. Product identity

- Title: DEEP RELIC
- Studio: NOVA studios
- Genre: portrait mobile fantasy mining + action RPG with roguelite/idle progression elements.
- Platforms: iOS and Android only. PC is not supported.
- Orientation and controls: portrait orientation; touch controls and virtual joystick.
- Offline play is a core requirement.
- Unity 6.7 LTS (6000.7.0f1), C#.
- The user supplies all BGM/music files. Do not compose, generate, select, or substitute music. Implement music playback so supplied files can be swapped/configured.
- Visual direction references include Survivor/Archero/Mushroom Legend; home screen direction references Survivor-like hub presentation. These are references, not permission to copy protected assets.

## 2. Core gameplay loop

1. Explore and fight through an effectively endless sequence of underground floors.
2. Clear a floor (starting at Underground B1) to progress to the next.
3. A normal stage can randomly trigger a cave event.
4. Caves are the only mining locations.
5. Mining takes place under a timer while enemies remain a threat; caves have fewer enemies than ordinary fields and include an exit.
6. Mining slows the player. If the player moves beyond the allowed distance threshold, mining stops.
7. While mining, active defense is reduced by 20%.
8. Every stage contains iron ore and common ores, plus stage-specific rarer ores.
9. Accessory crafting materials are obtained only in boss caves.

## 3. Stage and mode structure

- Endless floor progression.
- Main progression covers B1–B30 as the initial defined range; after B30, endless progression mode unlocks.
- A boss appears every 5 floors; a special boss appears every 10 floors.
- In ordinary stage flow, a boss encounter is expected about every 2 minutes, excluding the boss fight itself.
- Cave types and time limits:
  - Regular cave: 2 minutes.
  - Boss cave: 3 minutes.
  - Mining-specialist cave: 5 minutes, no combat.
- Additional modes approved:
  - Boss Rush.
  - Mining-specialist mode.
  - High-difficulty mode.
  - Daily challenge and weekly challenge.
  - Training area.
- Daily challenge changes daily; weekly challenge resets on Monday (JST).
- Daily tasks: 8 tasks; milestone rewards at 15 / 45 / 60 / 100 points.
- Weekly tasks: 10 tasks; milestone rewards at 50 / 100 / 200 / 300 points.
- Five event types are planned/approved; their detailed definitions and reward tables remain TBD.

### Unlocking new side activities

Introduce future side activities, such as home decoration, in stages as players progress through the main adventure. Give players time to learn exploration, combat and mining before the first of these activities unlocks. Choose the unlock milestone separately for each activity. This applies to future additions and leaves access to the existing My Home feature unchanged.

## 4. Combat and progression

- Combat should feel satisfying, but effects should not be excessively flashy.
- Six approved technique skills:
  1. Meteor Impact
  2. Blade Storm
  3. Lightning Chain
  4. Crystal Burst
  5. Tempest
  6. Eternal Burst
- Technique skill maximum normal level: Lv4.
- If a technique is Lv4 and the player obtains its matching stat-up skill, the next skill choice is guaranteed to offer that technique's red Lv5 final form.
- A normal skill-up choice presents 3 random options; the player chooses 1.
- Skill slots and stat-skill slots have capacity limits. Exact capacities are TBD.
- Enemy direction: cute in silhouette/readability, but clearly hostile and monster-like.
- Initial enemy content target: 12 regular enemies, 6 elite enemies, 6 bosses. Detailed enemy stats/behaviors are TBD.
- Initial Lv1 base status:
  - HP 1,000
  - ATK 100
  - DEF 20
  - Move speed 100
  - Critical rate 5%
  - Critical damage 150%
  - Recovery 0
  - Mining power 100
  - Mining speed 100
  - Rare ore chance 0%
- Core damage, defense, scaling, and progression formulas were approved in prior discussion, but their exact formula text must be recovered before implementation. Do not invent replacements.

## 5. Equipment and crafting

### Equipment slots and stats
- Equipment slots: weapon, head, body, belt, hands, feet. Pants slot was removed.
- Weapon, belt, and hands contribute ATK.
- Head, body, and feet contribute HP.
- Equipment rarity progression includes N, R, SR, SSR, and higher numbered tiers; Z is a tier designation, not a rank.
- Z weapons come from the advanced chest.
- Z gear belongs to matching series; the first selected Z set is 青の魔術師装備 and has a special set effect.
- Approved Z series: Armor, Holy, Samurai, Blue Magician. Each series has 5 pieces and a corresponding weapon.

### Enhancement and merging
- Equipment enhancement Gold cost: 100 + 50 × (pre-enhancement level − 1).
- Enhancement books are tiered 1–5 according to level bands; exact band boundaries are TBD.
- There is no separate enhancement screen; enhancement is integrated into the equipment flow.
- Merge rules: N + N = R; R + R = SR; SR + SR = SSR; SSR and above continue through numbered tiers.
- LR/red and SSR are not obtainable from the normal gacha.

### Accessories
- R/SR/SSR accessories are crafted, not strengthened.
- 9 accessories are defined.
- Crafting uses 15 ore types, quality multipliers ×1 / ×1.5 / ×2.5 / ×5 / ×10, and 5 crafting-only materials.
- Accessory recipes and exact ingredient quantities must be recovered from the prior detailed design discussion before implementation.
- Future expansion concept: combine ore and boss materials to create powerful equipment; ore should not be limited to being sold.

## 6. Ores and economy

- 15 ore types across five quality bands: Normal, Upper, Rare, Superior, Mystical.
- Currencies: Gold, diamonds, and カギ (key). Use the Japanese spelling カギ in UI/spec references.
- Normal key price: 80 diamonds.
- Gold key price: 300 diamonds.
- Advanced/gold gacha 10-pull: 2,700 diamonds.
- Ore sell prices were raised during balancing; どうこうせき has a baseline value of 1,000 Gold.
- Floor Gold multiplier schedule was discussed as B1–B5 ×1 through B26–B30 ×300. Intermediate bands and exact progression table must be recovered before implementation.
- Free-to-play currency pace target: standard/balanced (not unusually generous).
- Monthly shop sells permanent-use appearance-only items such as titles and frames. It must not sell upgrade materials.
- No forced ads, banners, or home-screen ad button.
- Ads are optional and appear only in reward-screen contexts.
- A no-ads + 2x speed + VIP unlock product was set at ¥980.

## 7. Energy and social systems

- Energy gifting: up to 20 friends; 1 energy per 2 hours.
- Optional ad refill: 10 energy, maximum 3 times per day.
- Diamond refill options:
  - 80 diamonds for 5 energy, maximum 5 times per day.
  - 200 diamonds for 20 energy, maximum 3 times per day.
- Friends, rankings, cosmetic profile elements, and notifications are planned.
- Profile basic information defaults to friends-only visibility.
- Explorer rank is not used.

## 8. Battle Pass and monetization

- Single paid Battle Pass price: ¥980.
- Paid pass grants 2,700 diamonds.
- Paid-only skins are included.
- Players may buy pass levels using diamonds.
- Late-season catch-up points increase to help players catch up.
- Some rewards may return in future reruns.
- Season preparation period: 1–2 days.
- First-purchase bonus resets annually.
- Refund handling: subtract refunded diamonds; if balance becomes negative, diamond spending is blocked.
- Currency history is retained for 90 days for Gold, diamonds, keys, and energy; no export feature.

## 9. Offline play and persistence

- Exploration, combat, and mining must be playable offline.
- Offline mining + combat rewards are capped at 24 hours.
- Offline reward contents may include materials, small amounts of diamonds, and equipment up to SR maximum; reward quality improves with stage progression.
- SSR, LR, and Z equipment are excluded from offline rewards.
- Store unsynced local progress (SQLite or equivalent) and synchronize automatically when connectivity returns.
- Currency, gacha, purchases, and rankings require online/server validation.
- Server is authoritative for premium currency, gacha, purchases, ranking aggregation, and offline reward validation.
- Proposed backend architecture: HTTPS API, ASP.NET Core, PostgreSQL as authoritative database, SQLite for local unsynced data. Treat backend implementation details as architecture decisions to validate, not as an existing deployed service.

## 10. Account, notices, and operations

- Account system name: NOVA ACCOUNT.
- Email/password account flow with email verification.
- Two-factor authentication default was set to OFF.
- Login persists until the user manually logs out; the previous 90-day hold was changed to indefinite manual logout.
- Initial support scope: inquiry form only; detailed support system postponed.
- Event presentation style: main + sub event (style C).
- Compensation is issued to all players, with a slightly increased amount compared with the earlier proposal.
- Notices have categories, popups, and notice history.
- Global reset/notification timezone: JST.
- Developer X account display name: NOVA studios (company account, not a game-only account).

## 11. Languages and release scope

- Launch languages: Japanese, English, Korean, Simplified Chinese, Traditional Chinese.
- Global reset schedule uses JST.
- iOS and Android are the only supported platforms.
- iOS release requires a macOS/Xcode build path; Windows alone is insufficient for a native iOS release.

## 12. Project and collaboration rules

- GitHub repository: https://github.com/nyooooooooichi/DEEP-RELIC
- Shared specifications in docs are the single source of truth.
- Read AGENTS.md and CLAUDE.md before making changes.
- Preserve approved decisions. Do not silently redesign, rebalance, or invent missing values.
- Work on feature branches and submit pull requests; do not push directly to main unless explicitly authorized.
- Prefer C# Editor automation for generating scenes, prefabs, UI, and project structure over manual scene editing.
- Keep Unity .meta files and project settings consistent; do not commit Library, Temp, Obj, Logs, UserSettings, or local secrets.
- User is temporarily using a Chromebook (N5100 / 4 GB RAM); Unity Editor is unavailable there. Windows PC will be used later for Unity Editor, compile, device testing, and builds. Do not assume a Windows project path until verified.
- Target Unity version: 6.7 LTS (6000.7.0f1), subject to confirming the installed editor version on the Windows machine.

## 13. Explicitly unresolved / do not invent

The following details are not fully present in the consolidated record and must be recovered from prior approved design material or decided with the user before implementation:
- Exact full damage/defense/stat formulas and level-up curves.
- Exact names, parameters, cooldowns, damage, visuals, and upgrade trees for all six skills.
- Exact skill-slot and stat-skill-slot capacities.
- Exact 15 ore names, spawn/drop rates, stage distributions, and complete sale-price table.
- Exact five crafting-only material names and all nine accessory recipes/quantities.
- Exact equipment enhancement book level bands and higher-tier merge sequence details.
- Full Gold multiplier table for all B1–B30 bands and all reward quantities.
- Gacha pool contents, individual rates, pity thresholds, duplicate conversion, and complete banner behavior.
- Exact five event definitions and their reward schedules.
- Detailed enemy/boss names, stats, attack patterns, and floor-specific spawn tables.
- Exact offline reward formulas and server reconciliation/anti-cheat rules.
- Exact database schema, API contracts, authentication security requirements, privacy policy, and store purchase implementation.
- Full UI screen list, layout specifications, accessibility, and localization text.
- Exact ad network/provider and platform compliance details.

## 14. Implementation rule

Before implementing a system, check whether its complete values and behavior are specified here or in another approved document. If not, report the missing decisions and implement only the parts that are fully specified. Never fill gaps with assumptions and present them as approved design.
