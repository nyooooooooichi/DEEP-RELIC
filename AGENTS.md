# DEEP RELIC — AI Development Instructions

These instructions apply to every AI coding agent working in this repository.

## Project rules
- Read `README.md`, `docs/PROJECT_STATUS.md`, and the relevant design documents before changing code.
- Treat confirmed decisions in project documents as requirements. Do not silently redesign, remove, or contradict them.
- If a requirement is missing or ambiguous, inspect the existing project and ask before making an irreversible architectural decision.
- Prefer complete, maintainable implementations over temporary hacks. Do not claim something is implemented or tested unless it actually is.
- Keep changes small and reviewable. Explain changed files, behavior, and tests.
- Never commit credentials, API keys, signing keys, personal data, or local machine paths.
- Do not add paid services or dependencies without explaining the cost and obtaining approval.
- Preserve user-provided music assets and make audio assets replaceable. Do not create or select music.

## Platform and technical direction
- Game: DEEP RELIC, an offline-capable fantasy mining/action RPG.
- Target platforms: iOS and Android phones, portrait orientation. PC is not a supported game platform.
- Engine: Unity 6.7 LTS, C#.
- Chromebook is currently the user's temporary device; do not require Unity Editor or heavy local builds there.
- Generate Unity scenes, prefabs, UI, and configuration through editor scripts where practical, so the user performs as little manual editor work as possible.
- Actual Unity compilation, device testing, and store builds must be verified later on the user's Windows PC.

## Git workflow
- Use feature branches for substantial changes and open pull requests into `main`.
- Do not force-push, rewrite history, or delete user work.
- Keep Unity metadata files (`.meta`) alongside their assets.
- Commit source assets and project settings; do not commit Unity-generated caches or local IDE state.
- Use Git LFS for large binary assets only after checking availability and agreeing on the setup.

## Required completion report
For each task, report:
1. What changed.
2. Files changed.
3. Tests actually run and their results.
4. Known limitations or unverified behavior.
5. Any user action required (keep this minimal).
