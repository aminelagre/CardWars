using System.Collections.Generic;
namespace CardWars
{

public sealed class LaneState
{
    public LandscapeType Landscape;
    public Card[] Occupant; // index = side (0 = Player 0, 1 = Player 1)
    public LaneState(LandscapeType landscape)
    {
        Landscape = landscape;
        Occupant = new Card[2];
    }
}

public sealed class GameState
{
    public Rng Rng;
    public int Turn;
    public int ActivePlayer;
    public int Ap;
    public int[] Hp;
    public List<Card>[] Hands;
    public List<Card>[] Decks;
    public LaneState[] Lanes;
    public bool MatchOver;
    public int Winner = -1;

    public GameState()
    {
        Rng = new Rng(1);
        Turn = 1;
        ActivePlayer = 0;
        Ap = 0;
        Hp = new int[2];
        Hands = new List<Card>[2];
        Decks = new List<Card>[2];
        Lanes = new LaneState[Rules.LaneCount];
    }
}
}
