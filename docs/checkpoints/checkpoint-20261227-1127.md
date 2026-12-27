# Checkpoint — Card Wars MVP
- **Updated:** 2026-12-27 11:27 (Local)
- **Phase:** Unity Scene
- **Backup Dir:** `_backups/20261227-1127/`

## Current State
- **Working & Verified:**
  - Full match (Player 0 vs Local AI) runs to completion deterministically via `MatchSim.PlayTurn`; `FullMatch_RunsToCompletion` and `FullMatch_IsDeterministic` pass.
  - Automated EditMode tests: 12/12 Passed (last run via `unity command "test run" --mode editmode --project-path /d/Unity/CardWarsMVP/CardWarsMVP/CardWars`).
  - Unity script compile clean (`recompile_status`: `failed:false`, `errors:[]` — status `idle`).
  - Data-driven cards/decks load from `Assets/Data/cards.json` + `Assets/Data/decks.json`; deck ScriptableObjects `CardWarsPlayerDeck` / `CardWarsAiDeck` created with `cardIds` set.
  - Scene `Assets/Scenes/CardWars.unity` (Board plane, Lane_0..3, HUD, MainCamera) added to Build Settings.
  - Scene wiring: `CardWars/Assets/Scripts/Scene/CardWarsManager.cs` (+ `.meta`) attached to the HUD GameObject; runtime Canvas `CardWarsCanvas` with child `HUDText`.
  - Player 0 (Human) input wired via keyboard (project uses the Input System): `P` / `Enter` -> Pass, `F` -> Floop (first legal `FloopAction`), `Digit1..Digit4` -> play a card into lane (`DigitN - 1`, first legal `PlayCardAction` for that lane). `PollInput()` records pressed keys; the policy `ChoosePlayerZeroAction` consumes a pending key when it maps to a legal action, otherwise falls back to the deterministic stand-in (first non-Pass legal action, else Pass).
  - Input mapping verified via Editor `eval` (reflection): `MapKeyToAction(P)` -> Pass; `MapKeyToAction(Digit3)` -> `PlayCard(Hand=0,Lane=2)`; with a floop owner on the board, `MapKeyToAction(F)` -> `Floop(TargetLane=0)`; policy with pending `Digit3` / `P` consumed the input; stand-in fallback unchanged.
  - Scene placeholder lane meshes added (static YAML surgery, no Blender needed): each Lane_0..3 GameObject got a MeshFilter + MeshRenderer using the built-in Box mesh (`fileID: 10209, guid: 0000000000000000e000000000000000`) and the Board material; lane Transforms repositioned to x = -3 (Lane_0), -1 (Lane_1), 1 (Lane_2), 3 (Lane_3). New component fileIDs: 7100000001 (Lane_0 MeshFilter), 7100000002 (Lane_0 MeshRenderer), 7100000003/7100000004 (Lane_1), 7100000005/7100000006 (Lane_2), 7100000007/7100000008 (Lane_3). Pre-edit scene copy stored at `_backups/20261227-1123/CardWars/Assets/Scenes/CardWars.unity`.
- **In Progress / Partial:** Full play-mode key simulation (start play mode, `simulate_key --key Digit3 --action press`, inspect Sim state) not captured; the match auto-advances one turn per frame, so state dumps lagged.
- **Broken / Blocked:** none (scene edit was validated statically only; no Unity Editor instance was available to reload the scene)

## Local Environment Facts
- **Project Path:** `D:\Unity\CardWarsMVP\CardWarsMVP` (task root); Unity project at `D:\Unity\CardWarsMVP\CardWarsMVP\CardWars`
- **Unity Version & CLI Check:** 6000.3.22f1; `unity status` → no instance (editor not running); last editmode test run (before this checkpoint) → 12/12 Passed; last `recompile_status` → failed:false, errors:[]
- **Blender Version & Export Path:** 5.3.1 at `C:\Program Files\Blender Foundation\Blender 5.3`; no export (optional placeholder meshes added directly to the scene instead)
- **Key Files:** `CardWars/Assets/Scripts/Scene/CardWarsManager.cs`, `CardWars/Assets/Scenes/CardWars.unity`, `CardWars/Assets/Scripts/Simulation/` (simulation core), `CardWars/Assets/Data/cards.json`, `skills/card-wars-rules/SKILL.md`

## Locked Decisions & Constraints
- Local-only PC workflow (no Git/VCS).
- Simulation decoupled in `Assets/Scripts/Simulation/`.
- Locked ruleset in `skills/card-wars-rules/SKILL.md`.
- Player 0 input uses the Input System (project `activeInputHandler: 1`); keys: `P`/`Enter` = Pass, `F` = Floop, `Digit1..Digit4` = play into lane (`DigitN - 1`). Stand-in policy remains the fallback when no input maps to a legal action.
- Scene placeholder lane meshes use the built-in Box mesh (fileID 10209) rather than a Blender export, to avoid external asset dependencies.

## Exact Next Moves (Max 3, Bite-Sized)
1. **Play mode key-input end-to-end** — Files: `CardWars/Assets/Scripts/Scene/CardWarsManager.cs` — Check: play mode with `unity command "simulate_key --key Digit3 --action press" --mode playmode --project-path /d/Unity/CardWarsMVP/CardWarsMVP/CardWars`, then inspect Sim state via `eval` (lane occupancy reflects the played card).
2. **Scene visual verification in Unity Editor** — Files: `CardWars/Assets/Scenes/CardWars.unity` — Check: open the scene in the Unity Editor and confirm the 4 lane placeholder meshes (Box) render at x=-3,-1,1,3 alongside the Board.

## Resume Prompt
Read `MASTER_PROMPT.md`, `CHECKPOINT.md`, and the relevant file under `skills/`. Confirm the current state in 3 lines, then execute Next Move #1 only.
