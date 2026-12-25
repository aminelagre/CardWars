---
name: checkpoint
description: Writes local CHECKPOINT.md handoff files on "create checkpoint" so new sessions resume without re-doing work or losing state.
---

# Checkpoint Procedure ("create checkpoint")

1. Do **not** start new features or edit unrelated code.
2. Scan the project tree and list recently modified files + latest Unity/Blender/test log outcomes (do not paste huge stack traces).
3. Create a backup copy of `CHECKPOINT.md` in `./_backups/YYYYMMDD-HHMM/` if one already exists.
4. Write **`CHECKPOINT.md`** at the project root using the exact template below.
5. Optionally archive a timestamped copy at `docs/checkpoints/checkpoint-YYYYMMDD-HHMM.md`.
6. Reply with a short confirmation and the **Resume Prompt** only.

## CHECKPOINT.md Template

```markdown
# Checkpoint — Card Wars MVP
- **Updated:** YYYY-MM-DD HH:MM (Local)
- **Phase:** [Setup | Simulation | AI | Unity Scene | Polish]
- **Backup Dir:** `_backups/YYYYMMDD-HHMM/` (or `none`)

## Current State
- **Working & Verified:** <bulleted items with exact verification command/result>
- **In Progress / Partial:** <bulleted items>
- **Broken / Blocked:** <exact error code or blocker, or `none`>

## Local Environment Facts
- **Project Path:** <path>
- **Unity Version & CLI Check:** <version + last `unity status` / test command>
- **Blender Version & Export Path:** <version + output folder>
- **Key Files:** <3–6 core paths>

## Locked Decisions & Constraints
- Local-only PC workflow (no Git/VCS).
- Simulation decoupled in `Assets/Scripts/Simulation/`.
- Locked ruleset in `skills/card-wars-rules/SKILL.md`.

## Exact Next Moves (Max 3, Bite-Sized)
1. **<Task name>** — Files: `<1-3 paths>` — Check: `<exact command/assertion>`
2. **<Task name>** — Files: `<1-3 paths>` — Check: `<exact command/assertion>`
3. **<Task name>** — Files: `<1-3 paths>` — Check: `<exact command/assertion>`

## Resume Prompt
Read `MASTER_PROMPT.md`, `CHECKPOINT.md`, and the relevant file under `skills/`. Confirm the current state in 3 lines, then execute Next Move #1 only.