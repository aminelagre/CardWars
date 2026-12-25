using CardWars;
using NUnit.Framework;

[TestFixture]
public class SimulationMatchTests
{
    [Test]
    public void FullMatch_RunsToCompletion()
    {
        TestSupport.LoadData();
        var sim = new MatchSim();
        sim.StartNewMatch();
        int guard = 0;
        while (!sim.IsMatchOver() && guard < sim.MaxTurns)
        {
            sim.PlayTurn();
            guard++;
        }
        Assert.IsTrue(sim.IsMatchOver(), "match did not finish in " + guard + " turns");
        Assert.IsTrue(sim.State.Winner == 0 || sim.State.Winner == 1);
    }

    [Test]
    public void FullMatch_IsDeterministic()
    {
        int winner1 = RunMatchWinner();
        int winner2 = RunMatchWinner();
        Assert.AreEqual(winner1, winner2);
    }

    static int RunMatchWinner()
    {
        TestSupport.LoadData();
        var sim = new MatchSim();
        sim.StartNewMatch();
        int guard = 0;
        while (!sim.IsMatchOver() && guard < sim.MaxTurns)
        {
            sim.PlayTurn();
            guard++;
        }
        return sim.State.Winner;
    }

    [Test]
    public void AiBrain_Choose_ReturnsAnActionFromLegalActions()
    {
        var s = TestSupport.NewState();
        var actions = RulesEngine.GetLegalActions(s);
        var a = AiBrain.Choose(s, actions);
        Assert.IsTrue(actions.Contains(a));
    }
}
