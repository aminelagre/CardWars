# Checkpoint — Card Wars MVP
- **Updated:** 2026-12-25 12:04 (Local)
- **Phase:** Unity Scene
- **Backup Dir:** `_backups/20261225-1204/`

## Current State
- **Working & Verified:**
  - Full match (Player 0 vs Local AI) runs to completion deterministically via `MatchSim.PlayTurn`; `FullMatch_RunsToCompletion` and `FullMatch_IsDeterministic` pass.
  - Automated EditMode tests: 12/12 Passed (`unity command "test run" --mode editmode --project-path /d/Unity/CardWarsMVP/CardWarsMVP/CardWars`).
  - Unity script compile clean (`recompile_status`: `up_to_date`, `failed:false`, `errors:[]`).
  - Data-driven cards/decks load from `Assets/Data/cards.json` + `Assets/Data/decks.json`; deck ScriptableObjects `CardWarsPlayerDeck` / `CardWarsAiDeck` created with `cardIds` set.
  - Scene `Assets/Scenes/CardWars.unity` (Board plane, Lane_0..3, HUD, MainCamera) added to Build Settings.
  - Scene wiring added: new `CardWars/Assets/Scripts/Scene/CardWarsManager.cs` (+ `.meta`, folder `Assets/Scripts/Scene.meta`) attached to the HUD GameObject; runtime Canvas `CardWarsCanvas` with child `HUDText` (RectTransform + Text) under it; in play mode the match advanced via `MatchSim.PlayTurn` (observed turn=7, matchOver=True, HP 0:-2 / 1:25) and the HUD text showed `Turn 7 | P0 HP: -2 | P1 HP: 25 | AP(P0): 1` (live turn + player HP/AP).
- **Recently modified files:** `CardWars/Assets/Scenes/CardWars.unity`, `CardWars/Assets/Scripts/Scene.meta`, `CardWars/Assets/Scripts/Scene/CardWarsManager.cs`, `CardWars/Assets/Scripts/Scene/CardWarsManager.cs.meta`, `ProjectSettings/EditorBuildSettings.asset`, `ProjectSettings/ShaderGraphSettings.asset`, `_backups/20261225-0729/`, `_backups/20261225-1204/`.
- **In Progress / Partial:** Player input (PlayerPolicy for Player 0) is not wired in the scene manager; the match auto-advances one turn per frame via `Sim.PlayTurn()`.
- **Broken / Blocked:** none

## Local Environment Facts
- **Project Path:** `D:\Unity\CardWarsMVP\CardWarsMVP` (task root); Unity project at `D:\Unity\CardWarsMVP\CardWarsMVP\CardWars`
- **Unity Version & CLI Check:** 6000.3.22f1; `unity status` → instance ready, project `D:\Unity\CardWarsMVP\CardWarsMVP\CardWars`, version 6000.3.22f1; last editmode test run → 12/12 Passed; last `recompile_status` → up_to_date, failed:false, errors:[]
- **Blender Version & Export Path:** 5.3 at `C:\Program Files\Blender Foundation\Blender 5.3`; no export performed (optional per MVP)
- **Key Files:** `CardWars/Assets/Scripts/Scene/CardWarsManager.cs`, `CardWars/Assets/Scenes/CardWars.unity`, `CardWars/Assets/Scripts/Simulation/` (simulation core), `CardWars/Assets/Data/cards.json`, `skills/card-wars-rules/SKILL.md`

## Locked Decisions & Constraints
- Local-only PC workflow (no Git/VCS).
- Simulation decoupled in `Assets/Scripts/Simulation/` (asmdef `CardWarsSimulation`).
- Locked ruleset in `skills/card-wars-rules/SKILL.md`.

## Exact Next Moves (Max 3, Bite-Sized)
1. **Wire player input (PlayerPolicy for Player 0)** — Files: `CardWars/Assets/Scripts/Scene/CardWarsManager.cs` — Check: play mode; Player 0 actions (play/floop/pass) affect the match.
2. **Re-run full verification** — Files: `CardWars/Assets/Tests/SimulationTests/` — Check: `unity command "test run" --mode editmode --project-path /d/Unity/CardWarsMVP/CardWarsMVP/CardWars` → 12/12 Passed.
3. **Optional Blender low-poly placeholder meshes** — Files: none yet — Check: Blender 5.3 headless export only if needed (per MVP, optional).

## Resume Prompt
Read `MASTER_PROMPT.md`, `CHECKPOINT.md`, and the relevant file under `skills/`. Confirm the current state in 3 lines, then execute Next Move #1 only.
