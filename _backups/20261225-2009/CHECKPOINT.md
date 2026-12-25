# Checkpoint — Card Wars MVP
- **Updated:** 2026-12-25 20:00 (Local)
- **Phase:** Unity Scene
- **Backup Dir:** `_backups/20261225-1923/`

## Current State
- **Working & Verified:**
  - Full match (Player 0 vs Local AI) runs to completion deterministically via `MatchSim.PlayTurn`; `FullMatch_RunsToCompletion` and `FullMatch_IsDeterministic` pass.
  - Automated EditMode tests: 12/12 Passed (`unity command "test run" --mode editmode --project-path /d/Unity/CardWarsMVP/CardWarsMVP/CardWars`).
  - Unity script compile clean (`recompile_status`: `completed`, `failed:false`, `errors:[]`).
  - Data-driven cards/decks load from `Assets/Data/cards.json` + `Assets/Data/decks.json`; deck ScriptableObjects `CardWarsPlayerDeck` / `CardWarsAiDeck` created with `cardIds` set.
  - Scene `Assets/Scenes/CardWars.unity` (Board plane, Lane_0..3, HUD, MainCamera) added to Build Settings.
  - Scene wiring: `CardWars/Assets/Scripts/Scene/CardWarsManager.cs` (+ `.meta`) attached to the HUD GameObject; runtime Canvas `CardWarsCanvas` with child `HUDText`.
  - Player 0 (Human) input wired via keyboard (project uses the Input System): `P` / `Enter` -> Pass, `F` -> Floop (first legal `FloopAction`), `Digit1..Digit4` -> play a card into lane (`DigitN - 1`, first legal `PlayCardAction` for that lane). `PollInput()` records pressed keys; the policy `ChoosePlayerZeroAction` consumes a pending key when it maps to a legal action, otherwise falls back to the deterministic stand-in (first non-Pass legal action, else Pass).
  - Input mapping verified via Editor `eval` (reflection): `MapKeyToAction(P)` -> Pass; `MapKeyToAction(Digit3)` -> `PlayCard(Hand=0,Lane=2)`; with a floop owner on the board, `MapKeyToAction(F)` -> `Floop(TargetLane=0)`; policy with pending `Digit3` / `P` consumed the input; stand-in fallback unchanged.
- **Recently modified files:** `CardWars/Assets/Scripts/Scene/CardWarsManager.cs`, `CHECKPOINT.md`, `_backups/20261225-1923/`, `docs/checkpoints/checkpoint-20261225-1923.md`.
- **In Progress / Partial:** Full play-mode key simulation (start play mode, `simulate_key --key Digit3 --action press`, inspect Sim state) not captured in this session; the match auto-advances one turn per frame, so state dumps lagged.
- **Broken / Blocked:** none

## Local Environment Facts
- **Project Path:** `D:\Unity\CardWarsMVP\CardWarsMVP` (task root); Unity project at `D:\Unity\CardWarsMVP\CardWarsMVP\CardWars`
- **Unity Version & CLI Check:** 6000.3.22f1; `unity status` -> instance ready, project `D:\Unity\CardWarsMVP\CardWarsMVP\CardWars`, version 6000.3.22f1; last editmode test run -> 12/12 Passed; last `recompile_status` -> completed, failed:false, errors:[]
- **Blender Version & Export Path:** 5.3 at `C:\Program Files\Blender Foundation\Blender 5.3`; no export performed (optional per MVP)
- **Key Files:** `CardWars/Assets/Scripts/Scene/CardWarsManager.cs`, `CardWars/Assets/Scenes/CardWars.unity`, `CardWars/Assets/Scripts/Simulation/` (simulation core), `CardWars/Assets/Data/cards.json`, `skills/card-wars-rules/SKILL.md`

## Locked Decisions & Constraints
- Local-only PC workflow (no Git/VCS).
- Simulation decoupled in `Assets/Scripts/Simulation/`.
- Locked ruleset in `skills/card-wars-rules/SKILL.md`.
- Player 0 input uses the Input System (project `activeInputHandler: 1`); keys: `P`/`Enter` = Pass, `F` = Floop, `Digit1..Digit4` = play into lane (`DigitN - 1`). Stand-in policy remains the fallback when no input maps to a legal action.

## Exact Next Moves (Max 3, Bite-Sized)
1. **Optional Blender low-poly placeholder meshes** — Files: none yet — Check: Blender 5.3 headless export only if needed (per MVP, optional).
2. **Play mode key-input end-to-end** — Files: `CardWars/Assets/Scripts/Scene/CardWarsManager.cs` — Check: play mode with `simulate_key --key Digit3 --action press`, then inspect Sim state via `eval` (lane occupancy reflects the played card).

## Resume Prompt
Read `MASTER_PROMPT.md`, `CHECKPOINT.md`, and the relevant file under `skills/`. Confirm the current state in 3 lines, then execute Next Move #1 only.
