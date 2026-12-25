using CardWars;
using NUnit.Framework;

[TestFixture]
public class SimulationRulesTests
{
    [Test]
    public void InitialState_OffersPassAndAffordablePlays()
    {
        var s = TestSupport.NewState();
        // Turn 1, player 0, AP = 1
        var actions = RulesEngine.GetLegalActions(s);
        Assert.IsTrue(TestSupport.HasPass(actions));
        Assert.IsTrue(TestSupport.HasPlayAction(actions)); // affordable creature cards (cost <= 1)
        Assert.IsFalse(TestSupport.HasFloopAction(actions)); // no creature on board yet
    }

    [Test]
    public void ApplyPlayCard_MovesCardToLaneAndDecreasesAp()
    {
        var s = TestSupport.NewState();
        var actions = RulesEngine.GetLegalActions(s);
        var pc = TestSupport.GetFirstPlayAction(actions);
        Assert.IsNotNull(pc);
        Card card = s.Hands[0][pc.HandIndex];
        int apBefore = s.Ap;
        Rng rng = s.Rng;
        bool ok = RulesEngine.Apply(s, pc, ref rng);
        Assert.IsTrue(ok);
        Assert.AreEqual(apBefore - card.Cost, s.Ap);
        Assert.AreEqual(s.Hands[0].Count, 4); // one card played
        Assert.IsNotNull(s.Lanes[pc.LaneIndex].Occupant[0]);
        Assert.AreSame(card, s.Lanes[pc.LaneIndex].Occupant[0]);
    }

    [Test]
    public void PlayCard_OnOccupiedLane_IsIllegal()
    {
        var s = TestSupport.NewState();
        // occupy lane 0 for player 0
        s.Lanes[0].Occupant[0] = CardDatabase.GetCard("c_imp");
        var actions = RulesEngine.GetLegalActions(s);
        foreach (var a in actions)
        {
            if (a is PlayCardAction pc) Assert.AreNotEqual(0, pc.LaneIndex);
        }
    }

    [Test]
    public void FloopAction_IsLegalAndAppliesDamage()
    {
        var s = TestSupport.NewState();
        Card bat = CardDatabase.GetCard("c_bat");
        Assert.IsNotNull(bat);
        s.Lanes[0].Occupant[0] = bat;
        s.Ap = 1;
        var actions = RulesEngine.GetLegalActions(s);
        Assert.IsTrue(TestSupport.HasFloopAction(actions));
        FloopAction fa = null;
        foreach (var a in actions) if (a is FloopAction f) { fa = f; break; }
        Assert.IsNotNull(fa);
        Rng rng = s.Rng;
        bool ok = RulesEngine.Apply(s, fa, ref rng);
        Assert.IsTrue(ok);
        // target lane has no player-1 creature -> opponent HP -1
        Assert.AreEqual(24, s.Hp[1]);
        // floop is now exhausted
        var actions2 = RulesEngine.GetLegalActions(s);
        Assert.IsFalse(TestSupport.HasFloopAction(actions2));
    }

    [Test]
    public void Floop_OnTargetLaneCreature_DamagesThatCreature()
    {
        var s = TestSupport.NewState();
        Card bat = CardDatabase.GetCard("c_bat");
        s.Lanes[0].Occupant[0] = bat;
        s.Lanes[1].Occupant[1] = CardDatabase.GetCard("c_frog");
        s.Ap = 1;
        var actions = RulesEngine.GetLegalActions(s);
        FloopAction fa = null;
        foreach (var a in actions) if (a is FloopAction f && f.TargetLaneIndex == 1) { fa = f; break; }
        Assert.IsNotNull(fa);
        Rng rng = s.Rng;
        bool ok = RulesEngine.Apply(s, fa, ref rng);
        Assert.IsTrue(ok);
        Assert.AreEqual(1, s.Lanes[1].Occupant[1].Hp);
    }
}
