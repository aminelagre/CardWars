using System.Collections.Generic;
namespace CardWars
{

/// <summary>
/// RulesEngine: every action must go through GetLegalActions/Apply.
/// Apply signature follows the spec: Apply(state, action, ref rng).
/// </summary>
public static class RulesEngine
{
    public static List<Action> GetLegalActions(GameState state)
    {
        var acts = new List<Action>();
        acts.Add(new PassAction());
        int p = state.ActivePlayer;
        for (int lane = 0; lane < Rules.LaneCount; lane++)
        {
            if (state.Lanes[lane].Occupant[p] != null) continue;
            for (int i = 0; i < state.Hands[p].Count; i++)
            {
                Card c = state.Hands[p][i];
                if (c.Type == CardType.Creature && state.Ap >= c.Cost)
                    acts.Add(new PlayCardAction { HandIndex = i, LaneIndex = lane });
            }
        }
        var floopOwner = FindFloopOwner(state, p);
        if (floopOwner != null)
        {
            FloopDef fd = FloopRegistry.Get(floopOwner.FloopId);
            if (fd != null && state.Ap >= fd.Cost)
            {
                for (int t = 0; t < Rules.LaneCount; t++)
                    acts.Add(new FloopAction { TargetLaneIndex = t });
            }
        }
        return acts;
    }

    static Card FindFloopOwner(GameState state, int side)
    {
        foreach (var lane in state.Lanes)
        {
            Card c = lane.Occupant[side];
            if (c is CreatureCard cc && !string.IsNullOrEmpty(cc.FloopId) && !cc.FloopUsed)
                return cc;
        }
        return null;
    }

    static bool IsLegal(GameState state, Action action)
    {
        if (action == null) return false;
        switch (action)
        {
            case PassAction:
                return true;
            case PlayCardAction pc:
                if (pc.HandIndex < 0 || pc.HandIndex >= state.Hands[state.ActivePlayer].Count) return false;
                if (pc.LaneIndex < 0 || pc.LaneIndex >= Rules.LaneCount) return false;
                var lane = state.Lanes[pc.LaneIndex];
                if (lane.Occupant[state.ActivePlayer] != null) return false;
                var card = state.Hands[state.ActivePlayer][pc.HandIndex];
                if (card.Type != CardType.Creature || state.Ap < card.Cost) return false;
                return true;
            case FloopAction f:
                if (f.TargetLaneIndex < 0 || f.TargetLaneIndex >= Rules.LaneCount) return false;
                var owner0 = FindFloopOwner(state, state.ActivePlayer);
                if (owner0 == null) return false;
                var fd0 = FloopRegistry.Get(owner0.FloopId);
                if (fd0 == null || state.Ap < fd0.Cost) return false;
                return true;
            default:
                return false;
        }
    }

    public static bool Apply(GameState state, Action action, ref Rng rng)
    {
        if (!IsLegal(state, action)) return false;
        switch (action)
        {
            case PassAction:
                return true;
            case PlayCardAction pc:
                {
                    int p = state.ActivePlayer;
                    Card card = state.Hands[p][pc.HandIndex];
                    state.Hands[p].RemoveAt(pc.HandIndex);
                    var lane = state.Lanes[pc.LaneIndex];
                    lane.Occupant[p] = card;
                    state.Ap -= card.Cost;
                    // Landscape matching bonus: +1 ATK when the lane matches the card's required landscape.
                    if (card.Landscape.HasValue && lane.Landscape == card.Landscape.Value) card.Atk += 1;
                    return true;
                }
            case FloopAction f:
                {
                    int p = state.ActivePlayer;
                    var owner = FindFloopOwner(state, p);
                    if (owner == null) return false;
                    FloopDef fd = FloopRegistry.Get(owner.FloopId);
                    if (fd == null) return false;
                    state.Ap -= fd.Cost;
                    owner.FloopUsed = true;
                    owner.HasFloopedThisTurn = true;
                    int target = f.TargetLaneIndex;
                    int opp = 1 - p;
                    var targetLane = state.Lanes[target];
                    Card targetCreature = targetLane.Occupant[opp];
                    if (targetCreature != null)
                    {
                        targetCreature.Hp -= fd.Damage;
                        if (targetCreature.Hp <= 0) targetLane.Occupant[opp] = null;
                    }
                    else
                    {
                        state.Hp[opp] -= fd.Damage;
                    }
                    return true;
                }
            default:
                return false;
        }
    }
}
}
