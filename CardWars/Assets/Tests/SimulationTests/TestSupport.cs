using CardWars;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;

public static class TestSupport
{
    public static void LoadData()
    {
        string cardsPath = CardDatabase.FindFile("Assets/Data/cards.json");
        Assert.IsNotNull(cardsPath, "cards.json not found");
        CardDatabase.Load(cardsPath, Path.Combine(Path.GetDirectoryName(cardsPath), "decks.json"));
    }

    public static GameState NewState()
    {
        LoadData();
        var deck0 = CardDatabase.GetDeck("player");
        var deck1 = CardDatabase.GetDeck("ai");
        var cards0 = new List<Card>();
        var cards1 = new List<Card>();
        foreach (var id in deck0)
        {
            Card c = CardDatabase.GetCard(id);
            if (c != null) cards0.Add(c);
        }
        foreach (var id in deck1)
        {
            Card c = CardDatabase.GetCard(id);
            if (c != null) cards1.Add(c);
        }
        return MatchSim.CreateInitialState(cards0, cards1, new Rng(42));
    }

    public static bool HasPass(List<Action> actions)
    {
        foreach (var a in actions) if (a is PassAction) return true;
        return false;
    }

    public static bool HasFloopAction(List<Action> actions)
    {
        foreach (var a in actions) if (a is FloopAction) return true;
        return false;
    }

    public static bool HasPlayAction(List<Action> actions)
    {
        foreach (var a in actions) if (a is PlayCardAction) return true;
        return false;
    }

    public static PlayCardAction GetFirstPlayAction(List<Action> actions)
    {
        foreach (var a in actions) if (a is PlayCardAction pc) return pc;
        return null;
    }
}
