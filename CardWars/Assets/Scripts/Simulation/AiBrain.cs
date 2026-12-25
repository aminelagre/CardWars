using System.Collections.Generic;
namespace CardWars
{

/// <summary>
/// Deterministic local AI. Picks from GetLegalActions(state) only.
/// Uses a strict per-turn simulation budget; falls back to the heuristic scorer.
/// </summary>
public static class AiBrain
{
    public const int MaxSimulationsPerTurn = 32;

    public static Action Choose(GameState state, List<Action> legalActions)
    {
        if (legalActions == null || legalActions.Count == 0) return new PassAction();
        Action fallback = PickByHeuristic(state, legalActions);
        if (legalActions.Count > MaxSimulationsPerTurn) return fallback;
        Action best = null;
        double bestScore = double.NegativeInfinity;
        int used = 0;
        foreach (var a in legalActions)
        {
            if (used >= MaxSimulationsPerTurn) break;
            used++;
            GameState clone = CloneState(state);
            bool ok = RulesEngine.Apply(clone, a, ref clone.Rng);
            if (!ok) continue;
            double score = Score(clone);
            if (score > bestScore)
            {
                bestScore = score;
                best = a;
            }
        }
        if (best != null) return best;
        return fallback;
    }

    static Action PickByHeuristic(GameState state, List<Action> actions)
    {
        Action best = null;
        double bestScore = double.NegativeInfinity;
        foreach (var a in actions)
        {
            double score = HeuristicScore(state, a);
            if (score > bestScore)
            {
                bestScore = score;
                best = a;
            }
        }
        return best ?? new PassAction();
    }

    static double HeuristicScore(GameState s, Action a)
    {
        switch (a)
        {
            case PassAction:
                return 0.0;
            case PlayCardAction pc:
                {
                    Card c = s.Hands[s.ActivePlayer][pc.HandIndex];
                    double v = (c.Atk + c.Hp) * 1.0 - c.Cost * 2.0;
                    if (c.Landscape.HasValue)
                    {
                        var lane = s.Lanes[pc.LaneIndex];
                        if (lane.Landscape == c.Landscape.Value) v += 1.0;
                    }
                    return v;
                }
            case FloopAction:
                return 1.0;
            default:
                return 0.0;
        }
    }

    static double Score(GameState s)
    {
        int p = s.ActivePlayer;
        double own = 0.0, opp = 0.0;
        for (int i = 0; i < s.Lanes.Length; i++)
        {
            var c = s.Lanes[i].Occupant[p];
            if (c is CreatureCard cc) own += cc.Atk * 2.0 + cc.Hp * 1.5;
            var d = s.Lanes[i].Occupant[1 - p];
            if (d is CreatureCard dc) opp += dc.Atk * 2.0 + dc.Hp * 1.5;
        }
        return (own - opp) + (s.Hp[p] - s.Hp[1 - p]) * 10.0;
    }

    static GameState CloneState(GameState s)
    {
        var ns = new GameState();
        ns.Rng = s.Rng;
        ns.Turn = s.Turn;
        ns.ActivePlayer = s.ActivePlayer;
        ns.Ap = s.Ap;
        ns.Hp = (int[])s.Hp.Clone();
        ns.Hands = new List<Card>[2];
        for (int i = 0; i < 2; i++)
        {
            ns.Hands[i] = new List<Card>();
            if (s.Hands[i] != null)
                for (int j = 0; j < s.Hands[i].Count; j++) ns.Hands[i].Add(CloneCard(s.Hands[i][j]));
        }
        ns.Lanes = new LaneState[s.Lanes.Length];
        for (int i = 0; i < s.Lanes.Length; i++)
        {
            var l = new LaneState(s.Lanes[i].Landscape);
            for (int side = 0; side < 2; side++)
                if (s.Lanes[i].Occupant[side] != null) l.Occupant[side] = CloneCard(s.Lanes[i].Occupant[side]);
            ns.Lanes[i] = l;
        }
        return ns;
    }

    static Card CloneCard(Card c)
    {
        if (c is CreatureCard cc)
            return new CreatureCard(cc.Id, cc.Cost, cc.Atk, cc.Hp, cc.Landscape, cc.FloopId, new List<string>(cc.Keywords));
        if (c is SpellCard sc)
            return new SpellCard(sc.Id, sc.Cost, sc.EffectId);
        return null;
    }
}
}
