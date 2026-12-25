# Checkpoint — Card Wars MVP
- **Updated:** 2026-12-24 23:05 (Local)
- **Phase:** Polish
- **Backup Dir:** `_backups/20261224-2037/`

## Current State
- **Working & Verified:**
  - Full match (Player 0 vs Local AI) runs to completion deterministically via `MatchSim.PlayTurn`; `FullMatch_RunsToCompletion` and `FullMatch_IsDeterministic` pass.
  - Automated EditMode tests: 12/12 Passed (`unity command "test run" --mode editmode --project-path /d/Unity/CardWarsMVP/CardWarsMVP/CardWars`).
  - Unity script compile clean (`recompile_status`: `failed:false`, `errors:[]`).
  - Data-driven cards/decks load from `Assets/Data/cards.json` + `Assets/Data/decks.json`; deck ScriptableObjects `CardWarsPlayerDeck` / `CardWarsAiDeck` created with `cardIds` set.
  - Minimal scene `Assets/Scenes/CardWars.unity` (Board plane, Lane_0..3, HUD, MainCamera) added to Build Settings.
- **Recently modified files:** `Assets/Data/cards.json`, `Assets/Data/decks.json`, `Assets/Decks/CardWarsPlayerDeck.asset`, `Assets/Decks/CardWarsAiDeck.asset`, `Assets/Scenes/CardWars.unity`, `Assets/Scripts/Simulation/*` (incl. `Simulation.asmdef`), `Assets/Scripts/SimData/CardDataSO.cs`, `Assets/Tests/SimulationTests/*` (incl. `SimulationTests.asmdef`), `ProjectSettings/EditorBuildSettings.asset`, `Assembly-CSharp.csproj`, `Assembly-CSharp-Editor.csproj`, `CardWarsSimulation.csproj`, `SimulationTests.csproj`.
- **In Progress / Partial:** none
- **Broken / Blocked:** none

## Local Environment Facts
- **Project Path:** `D:\Unity\CardWarsMVP\CardWarsMVP` (task root); Unity project at `D:\Unity\CardWarsMVP\CardWarsMVP\CardWars`
- **Unity Version & CLI Check:** 6000.3.22f1; `unity status` → instance ready, project `D:\Unity\CardWarsMVP\CardWarsMVP\CardWars`, version 6000.3.22f1
- **Blender Version & Export Path:** 5.3 at `C:\Program Files\Blender Foundation\Blender 5.3`; no export performed (optional per MVP)
- **Key Files:** `CardWars/Assets/Scripts/Simulation/` (simulation core), `CardWars/Assets/Data/cards.json`, `CardWars/Assets/Tests/SimulationTests/`, `CardWars/Assets/Scenes/CardWars.unity`, `CardWars/Assets/Decks/`

## Locked Decisions & Constraints
- Local-only PC workflow (no Git/VCS).
- Simulation decoupled in `Assets/Scripts/Simulation/` (asmdef `CardWarsSimulation`).
- Locked ruleset in `skills/card-wars-rules/SKILL.md`.

## Exact Next Moves (Max 3, Bite-Sized)
1. **Add scene↔simulation wiring (HUD/turn sync)** — Files: new `CardWars/Assets/Scripts/Scene/CardWarsManager.cs` (+ wire into `CardWars/Assets/Scenes/CardWars.unity`) — Check: open `CardWars/Assets/Scenes/CardWars.unity`; HUD shows player HP/AP and match advances via `MatchSim`.
2. **Re-run full verification** — Files: `CardWars/Assets/Tests/SimulationTests/` — Check: `unity command "test run" --mode editmode --project-path /d/Unity/CardWarsMVP/CardWarsMVP/CardWars` → 12/12 Passed.
3. **Optional Blender low-poly placeholder meshes** — Files: none yet — Check: Blender 5.3 headless export only if needed (per MVP, optional).

## Resume Prompt
Read `MASTER_PROMPT.md`, `CHECKPOINT.md`, and the relevant file under `skills/`. Confirm the current state in 3 lines, then execute Next Move #1 only.
