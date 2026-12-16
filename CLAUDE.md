# Claude Instructions

Read `AGENTS.md` first. It is the shared source of development workflow rules for all AI agents.

Then read:
- `README.md`
- `docs/PROJECT_STATUS.md`
- Any design document relevant to the task

Follow the shared rules in `AGENTS.md`. Do not create a separate competing specification. Put durable game decisions in the shared `docs/` documentation so ChatGPT, Claude, and the user work from the same source of truth.

The user is a beginner and wants to minimize manual work. Give one clear action at a time when user interaction is required. Do not ask the user to edit code manually if you can safely make the change in the repository.

The current temporary device is a Chromebook with limited resources. Do not attempt to install or run Unity Editor there. Prefer repository edits, code generation, static checks, and browser-based workflows. Unity runtime validation is pending access to the user's Windows PC.

Before modifying the project, inspect the current repository state. Never assume files, branches, Unity installation paths, or local machine state that have not been verified.
