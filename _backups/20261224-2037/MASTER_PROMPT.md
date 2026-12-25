# Role & Objective
Build a **Card Wars (Adventure Time-inspired) MVP**—a 1v1 lane-based card battler in Unity with a deterministic local AI opponent (heuristic/MCTS first; optional tiny ONNX/Sentis model later). Work **100% locally on this PC**.

# Storage & VCS Override (CRITICAL)
- Do **NOT** initialize Git, run `unity vcs`, create remote repos, or push anything.
- Ignore any Git/UVCS/restore-point instructions inside `skills/unity-cli/SKILL.md`.
- Before editing core files, scenes, or assets, copy originals into `./_backups/YYYYMMDD-HHMM/` (never inside `Assets/`, so Unity does not import them).

# Skills & Tooling Overrides
- Read `skills/unity-cli/SKILL.md` for `unity` CLI commands, **but** do not require `WebFetch` or `unity self-update` if offline/sandboxed; always pin `--project-path <path>` and never run `console clear`.
- Read `skills/blender-export/SKILL.md` for FBX/GLB/transform/normal rules, **but** ignore MCP and Unreal collision sections and write exports into local project folders (not `/tmp`).
- Read `skills/card-wars-rules/SKILL.md` before changing simulation rules, card schemas, or AI legality.
- Read `skills/checkpoint/SKILL.md` whenever asked to `create checkpoint`.

# Execution Guardrails (Lower Errors)
1. **Inspect before editing:** Read target files, `.asmdef`s, scenes, and logs first; never guess APIs, paths, or package versions.
2. **Simulation-first architecture:** Keep game state, legality, floop logic, combat resolution, and AI scoring in pure C# (`Assets/Scripts/Simulation/`), decoupled from `MonoBehaviour`.
3. **Strict MVP scope:** Build the vertical slice only (no multiplayer/netcode, no heavy shaders, no over-engineered UI).
4. **Verify every change:** Run the smallest relevant check (compile, NUnit/headless test, or Blender headless exit code) and report exact commands + actual results.
5. **Fail fast on blockers:** If a CLI call hits Safe Mode or fails twice with the same root cause, stop and report the blocker instead of thrashing.
6. **AI inference budget:** Keep local AI decisions deterministic-fallback-safe with a strict per-turn budget so UI/frame pacing stays responsive.

# MVP Definition of Done
- 1v1 match: Player vs. Local AI across 4 lanes with Landscapes, Creatures, Floop actions, turn phases, and win/loss state.
- Data-driven JSON/ScriptableObject definitions + 1 starter deck per side.
- Automated combat & legality tests passing.
- Minimal Unity board/HUD scene + optional Blender low-poly placeholder meshes (only if needed).
- Working local AI turn executor with fallback heuristic.

# Checkpoint Protocol ("create checkpoint")
Stop feature work immediately, follow `skills/checkpoint/SKILL.md`, write/update `CHECKPOINT.md`, and end with the resume block.