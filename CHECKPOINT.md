# Checkpoint — Card Wars MVP
- **Updated:** 2026-12-27 17:21 (Local)
- **Phase:** Unity Scene
- **Backup Dir:** `_backups/20261227-1721/`

## Current State
- **Working & Verified:**
  - Full match (Player 0 vs Local AI) runs to completion deterministically via `MatchSim.PlayTurn`; `FullMatch_RunsToCompletion` and `FullMatch_IsDeterministic` pass.
  - Automated EditMode tests: 12/12 Passed (last run via `unity command "test run" --mode editmode --project-path /d/Unity/CardWarsMVP/CardWarsMVP/CardWars`).
  - Unity script compile clean (`recompile_status`: `failed:false`, `errors:[]` — status `idle`).
  - Data-driven cards/decks load from `Assets/Data/cards.json` + `Assets/Data/decks.json`; deck ScriptableObjects `CardWarsPlayerDeck` / `CardWarsAiDeck` created with `cardIds` set.
  - Scene `Assets/Scenes/CardWars.unity` (Board plane, Lane_0..3, HUD, MainCamera) added to Build Settings.
  - Scene wiring: `CardWars/Assets/Scripts/Scene/CardWarsManager.cs` (+ `.meta`) attached to the HUD GameObject; runtime Canvas `CardWarsCanvas` with child `HUDText`.
  - Player 0 (Human) input wired via keyboard (project uses the Input System): `P` / `Enter` = Pass, `F` = Floop, `Digit1..Digit4` = play into lane (`DigitN - 1`). Stand-in policy remains the fallback when no input maps to a legal action.
  - Input mapping verified via Editor `eval` (reflection): `MapKeyToAction(P)` -> Pass; `MapKeyToAction(Digit3)` -> `PlayCard(Hand=0,Lane=2)`; with a floop owner on the board, `MapKeyToAction(F)` -> `Floop(TargetLane=0)`; policy with pending `Digit3` / `P` consumed the input; stand-in fallback unchanged.
  - Scene placeholder lane meshes added (static YAML surgery, no Blender needed): each Lane_0..3 GameObject got a MeshFilter + MeshRenderer using the built-in Box mesh (`fileID: 10209, guid: 0000000000000000e000000000000000`) and the Board material; lane Transforms repositioned to x = -3 (Lane_0), -1 (Lane_1), 1 (Lane_2), 3 (Lane_3). New component fileIDs: 7100000001 (Lane_0 MeshFilter), 7100000002 (Lane_0 MeshRenderer), 7100000003/7100000004 (Lane_1), 7100000005/7100000006 (Lane_2), 7100000007/7100000008 (Lane_3). Pre-edit scene copy stored at `_backups/20261227-1123/CardWars/Assets/Scenes/CardWars.unity`.
  - Scene validated in a live Editor (CLI `get_hierarchy` on the open scene): Board (Transform/MeshFilter/MeshCollider/MeshRenderer), Lane_0..3 (Transform/MeshFilter/MeshRenderer), HUD (Transform/CardWarsManager), CardWarsCanvas/HUDText. Console clean (0 errors/warnings, no compile failure).
  - Next move (play mode key-input end-to-end) verified: play mode started, `simulate_key --key Digit3 --action press` succeeded; since the `eval` CLI command hangs in this Editor, the Sim state was inspected via a temporary `script run` C# probe. Deterministic check of the Digit3 mapping: 3 legal lane-2 `PlayCardAction`s at the initial state; with the Digit3 input consumed by the policy, after the turn `Lane2: p0=c_imp p1=-` (lane 2 shows a card played by player 0) — i.e., lane occupancy reflects the played card.
- **In Progress / Partial:** none (all known MVP items complete).
- **Broken / Blocked:** none.

## Local Environment Facts
- **Project Path:** `D:\Unity\CardWarsMVP\CardWarsMVP` (task root); Unity project at `D:\Unity\CardWarsMVP\CardWarsMVP\CardWars`
- **Unity Version & CLI Check:** 6000.3.22f1; Unity CLI upgraded to 1.4.0 (was 1.0.0-beta.5) to access newer pipeline commands; project `com.unity.pipeline` 1.2.0 (latest in registry).
- **Blender Version & Export Path:** 5.3 at `C:\Program Files\Blender Foundation\Blender 5.3`; not needed for the current placeholders (built-in Box used).
- **Key Files:** `CardWars/Assets/Scripts/Scene/CardWarsManager.cs`, `CardWars/Assets/Scenes/CardWars.unity`, `CardWars/Assets/Scripts/Simulation/` (simulation core), `CardWars/Assets/Data/cards.json`, `skills/card-wars-rules/SKILL.md`

## Locked Decisions & Constraints
- Local-only PC workflow (no Git/VCS).
- Simulation decoupled in `Assets/Scripts/Simulation/`.
- Locked ruleset in `skills/card-wars-rules/SKILL.md`.
- Player 0 input uses the Input System (project `activeInputHandler: 1`); keys: `P`/`Enter` = Pass, `F` = Floop, `Digit1..Digit4` = play into lane (`DigitN - 1`). Stand-in policy remains the fallback when no input maps to a legal action.
- Scene placeholder lane meshes use the built-in Box mesh (fileID 10209) rather than a Blender export, to avoid external asset dependencies.

## Exact Next Moves (Max 3, Bite-Sized)
1. **Create map / character placeholder meshes** — Files: `CardWars/Assets/Scenes/CardWars.unity` (built-in primitives or Blender 5.3 export) — Check: add a ground plane (map) and a simple character object to the scene; existing Board + Lane boxes remain.

## Resume Prompt
Read `MASTER_PROMPT.md`, `CHECKPOINT.md`, and the relevant file under `skills/`. Confirm the current state in 3 lines, then execute Next Move #1 only.
