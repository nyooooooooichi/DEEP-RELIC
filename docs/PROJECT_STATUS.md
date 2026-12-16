# DEEP RELIC — Project Status

Last updated: 2026-12-17

## Project identity
- Title: DEEP RELIC
- Studio: NOVA studios
- Genre: Offline-capable fantasy mining / action progression RPG
- Target: iOS and Android phones, portrait orientation
- PC: Not a supported game platform
- Engine target: Unity 6.7 LTS (6000.7.0f1)
- Repository: https://github.com/nyooooooooichi/DEEP-RELIC

## Development constraints
- The user is temporarily working from a Chromebook (N5100, 4 GB RAM, 64 GB storage, ChromeOS with Debian/Crostini).
- Do not require Unity Editor on the Chromebook.
- Use GitHub as the shared source of truth for code and documentation.
- Prefer AI-authored code and Unity Editor automation scripts to minimize manual work.
- Unity compilation, runtime behavior, device testing, and store builds remain unverified until the user's Windows PC is available.
- The user's Windows project path and current local project state must be re-checked. A previously attempted D: drive path was invalid on that machine.
- The user supplies music files. Implement replaceable audio configuration and integration; do not create or choose music.

## Workflow
- `main` is the shared stable branch.
- AI agents should use feature branches and pull requests for substantial changes.
- `AGENTS.md` is the shared workflow instruction file.
- `CLAUDE.md` contains Claude-specific entry instructions and points back to `AGENTS.md`.

## Current repository state at initialization
- The repository was newly created and contained only `README.md`.
- Unity project files have not yet been imported into this repository.
- No Unity build or runtime test has been run from this repository.

## Important
This file records verified project setup constraints, not the complete game design specification. Do not invent missing design details. Confirmed gameplay and economy decisions should be maintained in a separate canonical design document as they are consolidated.
