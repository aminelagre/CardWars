using CardWars;
using NUnit.Framework;

[TestFixture]
public class SimulationCombatTests
{
    [Test]
    public void Duel_AttackerFirstCounterattack()
    {
        var s = TestSupport.NewState();
        s.Lanes[0].Occupant[0] = CardDatabase.GetCard("c_frog"); // atk 1, hp 2
        s.Lanes[1].Occupant[1] = CardDatabase.GetCard("c_slime"); // atk 1, hp 4
        CombatResolver.ResolveCombat(s);
        // frog strikes slime: slime hp 4-1=3; slime counter: frog hp 2-1=1 (both survive)
        Assert.AreEqual(1, s.Lanes[0].Occupant[0].Hp);
        Assert.AreEqual(3, s.Lanes[1].Occupant[1].Hp);
    }

    [Test]
    public void Duel_DefenderDies_NoCounter()
    {
        var s = TestSupport.NewState();
        s.Lanes[0].Occupant[0] = CardDatabase.GetCard("c_imp"); // atk 2, hp 2
        s.Lanes[1].Occupant[1] = CardDatabase.GetCard("c_frog"); // atk 1, hp 2
        CombatResolver.ResolveCombat(s);
        // imp strikes frog: frog hp 2-2=0 -> destroyed, no counter
        Assert.IsNull(s.Lanes[1].Occupant[1]);
        Assert.AreEqual(2, s.Lanes[0].Occupant[0].Hp);
    }

    [Test]
    public void DirectDamage_WhenOpposingLaneEmpty()
    {
        var s = TestSupport.NewState();
        s.Lanes[0].Occupant[0] = CardDatabase.GetCard("c_imp"); // atk 2 (lane 0 is BluePlains, c_imp wants Cornfields -> no bonus)
        CombatResolver.ResolveCombat(s);
        Assert.AreEqual(23, s.Hp[1]); // 25 - 2
    }

    [Test]
    public void Swift_GivesExtraStrike()
    {
        var s = TestSupport.NewState();
        // runner: atk 1, hp 1, Swift. golem: atk 2, hp 3, Guard (no counter).
        s.Lanes[0].Occupant[0] = CardDatabase.GetCard("c_runner");
        s.Lanes[1].Occupant[1] = CardDatabase.GetCard("c_golem");
        CombatResolver.ResolveCombat(s);
        // runner strikes twice (Swift): golem hp 3-1-1=1; golem has Guard so no counter; runner hp unchanged (1)
        Assert.AreEqual(1, s.Lanes[0].Occupant[0].Hp);
        Assert.AreEqual(1, s.Lanes[1].Occupant[1].Hp);
    }
}
