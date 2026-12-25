namespace CardWars
{

public abstract class Action
{
    public abstract override string ToString();
}

public sealed class PassAction : Action
{
    public override string ToString() => "Pass";
}

public sealed class PlayCardAction : Action
{
    public int HandIndex;
    public int LaneIndex;
    public override string ToString() => "PlayCard(Hand=" + HandIndex + ",Lane=" + LaneIndex + ")";
}

public sealed class FloopAction : Action
{
    public int TargetLaneIndex;
    public override string ToString() => "Floop(TargetLane=" + TargetLaneIndex + ")";
}
}
