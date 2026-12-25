---
name: card-wars-rules
description: Locked MVP simulation ruleset for the 1v1 Card Wars lane battler. Load before editing Simulation C#, card JSON/SO schemas, legality checks, or AI scoring.
---

# Card Wars MVP Ruleset (Locked)

## Board & Lanes
- **Format:** 1v1 match (Player 0 = Human, Player 1 = Local AI).
- **Lanes:** 4 lanes (`0..3`), each with a `LandscapeType` (`BluePlains`, `Cornfields`, `SandyLands`, `UselessSwamp` — start with 2–3 in vertical slice if needed).
- **Slots per lane per side:** Up to 1 `Creature` + optional `Building`/modifier flag (keep Buildings post-MVP unless trivial).
- **Starting Life:** `25` HP per player.
- **Starting Hand:** `5` cards (max hand size `7`; overdraw discards or fizzles deterministically).

## Resources & Cards
- **Action Points (AP):** Starts at `2` on Turn 1 (or `1` for going first, `2` for second), refills/increments up to a cap (e.g., `3`–`4` AP per turn for fast MVP pacing).
- **Card Types:**
  - `Creature`: `cost`, `atk`, `hp`, `landscape`, `floopId?`, `keywords` (`Swift`, `Guard`, `Thorns` — optional).
  - `Spell` (MVP optional): `cost`, `effectId`, target lane/creature.
- **Landscape Matching:** Playing a creature on its matching landscape grants a clear MVP bonus (e.g., `+1 ATK` or reduced floop cost—pick one and document it in code).

## Turn Structure
1. **Start Phase:** Gain AP, tick temporary statuses, draw 1 card (skip draw on Turn 1 going-first if balancing).
2. **Main Phase (Alternating or Single-Turn MVP):**
   - `PlayCreature(handIndex, laneIndex)` if lane is empty and AP >= cost.
   - `Floop(laneIndex)` if creature has a Floop ability, isn't exhausted, and AP >= floopCost.
   - `Pass` to enter Combat.
3. **Combat Phase (Left-to-Right, Lanes 0 → 3):**
   - If lane has an attacking creature:
     - If opposing lane has a creature: simultaneous or attacker-first strike; deal `atk` damage; counterattack if defender survives.
     - If opposing lane is empty: deal `atk` direct damage to opponent HP.
4. **End Phase:** Clear `hasAttacked` / `hasFlooped` flags, check HP <= 0 win/loss condition, swap active player.

## Simulation & AI Constraints
- Every action must go through `RulesEngine.GetLegalActions(state)` and `RulesEngine.Apply(state, action, ref rng)`.
- No Unity `Random` inside `Simulation/`; use a seedable RNG struct for reproducible replays.
- AI must pick from `GetLegalActions(state)` only; if model/search exceeds budget or errors, fall back to heuristic scoring.