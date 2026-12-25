using System;
using System.Collections.Generic;
namespace CardWars
{

/// <summary>
/// Turn orchestration: Start Phase (AP refresh + draw), Main Phase (play/floop/pass via RulesEngine),
/// Combat Phase (CombatResolver), End Phase (clear per-turn flags, win check, swap player).
/// </summary>
public sealed class MatchSim
{
    public GameState State;
    public Rng Rng;
    public int MaxTurns = 500;
    public Func<List<Action>, Action> PlayerPolicy;

    public MatchSim()
    {
        Rng = new Rng(1);
        State = null;
    }

    public void StartNewMatch()
    {
        List<string> deck0 = CardDatabase.GetDeck("player");
        List<string> deck1 = CardDatabase.GetDeck("ai");
        if (deck0 == null || deck1 == null)
            throw new System.Exception("Decks not loaded (player/ai)");
        var cards0 = new List<Card>();
        var cards1 = new List<Card>();
        foreach (var id in deck0) { Card c = CardDatabase.GetCard(id); if (c != null) cards0.Add(c); }
        foreach (var id in deck1) { Card c = CardDatabase.GetCard(id); if (c != null) cards1.Add(c); }
        State = CreateInitialState(cards0, cards1, Rng);
    }

    public static GameState CreateInitialState(List<Card> deck0, List<Card> deck1, Rng rng)
    {
        var s = new GameState();
        s.Rng = rng;
        s.Turn = 1;
        s.ActivePlayer = 0;
        s.Hp = new int[2] { Rules.StartingLife, Rules.StartingLife };
        s.Hands = new List<Card>[2];
        s.Decks = new List<Card>[2];
        s.Hands[0] = new List<Card>();
        s.Hands[1] = new List<Card>();
        s.Decks[0] = new List<Card>(deck0);
        s.Decks[1] = new List<Card>(deck1);
        for (int i = 0; i < Rules.StartingHandSize && i < s.Decks[0].Count; i++) s.Hands[0].Add(s.Decks[0][i]);
        for (int i = 0; i < Rules.StartingHandSize && i < s.Decks[1].Count; i++) s.Hands[1].Add(s.Decks[1][i]);
        s.Ap = s.ActivePlayer == 0 ? Rules.InitialApFirstPlayer : Rules.InitialApSecondPlayer;
        var layout = DefaultLaneLayouts();
        s.Lanes = new LaneState[Rules.LaneCount];
        for (int i = 0; i < Rules.LaneCount; i++) s.Lanes[i] = new LaneState(layout[i]);
        return s;
    }

    static LandscapeType[] DefaultLaneLayouts()
    {
        return new LandscapeType[]
        {
            LandscapeType.BluePlains,
            LandscapeType.Cornfields,
            LandscapeType.SandyLands,
            LandscapeType.UselessSwamp
        };
    }

    public bool PlayTurn()
    {
        if (State == null) return false;
        // Start Phase
        if (State.Turn > 1 || State.ActivePlayer == 1) DrawCard();
        if (State.Turn == 1)
            State.Ap = State.ActivePlayer == 0 ? Rules.InitialApFirstPlayer : Rules.InitialApSecondPlayer;
        else
            State.Ap = System.Math.Min(Rules.MaxApPerTurn, State.Ap + 1);
        // Main Phase: loop until Pass or no legal actions
        while (true)
        {
            List<Action> actions = RulesEngine.GetLegalActions(State);
            if (actions.Count == 0) break;
            Action action;
            if (State.ActivePlayer == 1) action = AiBrain.Choose(State, actions);
            else if (PlayerPolicy != null) action = PlayerPolicy(actions);
            else action = actions[0];
            if (!RulesEngine.Apply(State, action, ref Rng)) break;
            if (action is PassAction) break;
        }
        // Combat Phase
        CombatResolver.ResolveCombat(State);
        // End Phase: clear per-turn flags
        foreach (var lane in State.Lanes)
            foreach (var c in lane.Occupant)
                if (c != null)
                {
                    c.HasAttackedThisTurn = false;
                    c.HasFloopedThisTurn = false;
                    c.FloopUsed = false;
                }
        // Win check
        if (State.Hp[0] <= 0 || State.Hp[1] <= 0)
        {
            State.MatchOver = true;
            State.Winner = State.Hp[0] <= 0 ? 1 : 0;
            return false;
        }
        State.ActivePlayer = 1 - State.ActivePlayer;
        State.Turn++;
        return true;
    }

    public bool IsMatchOver()
    {
        return State != null && State.MatchOver;
    }

    public void DrawCard()
    {
        int p = State.ActivePlayer;
        if (State.Decks[p].Count == 0) return; // fizzle
        Card c = State.Decks[p][0];
        State.Decks[p].RemoveAt(0);
        if (State.Hands[p].Count >= Rules.MaxHandSize) return; // overdraw fizzles deterministically
        State.Hands[p].Add(c);
    }
}
}
