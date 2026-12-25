namespace CardWars
{

/// <summary>
/// Combat Phase resolution: lanes processed left-to-right (0 -> 3).
/// Pairs (0,1) and (2,3) are opposing lanes.
/// - If a lane has an attacking creature and the opposing lane has a creature: attacker-first strike; the defender counterattacks if it survives.
/// - If the opposing lane is empty: the attacker's atk is dealt as direct damage to the opponent player's HP.
/// Keywords: Swift = extra strike; Guard = no counter; Thorns = surviving defender deals 1 damage back.
/// </summary>
public static class CombatResolver
{
    public static void ResolveCombat(GameState state)
    {
        bool[] done = new bool[Rules.LaneCount];
        for (int i = 0; i < Rules.LaneCount; i++)
        {
            if (done[i]) continue;
            int j = i ^ 1;
            bool hasI = HasCreatureInLane(state, i);
            bool hasJ = HasCreatureInLane(state, j);
            if (!hasI && !hasJ) continue;
            if (hasI && hasJ) Duel(state, i, j);
            else if (hasI) DirectDamageToOpponentHp(state, i);
            else DirectDamageToOpponentHp(state, j);
            done[i] = true;
            done[j] = true;
        }
    }

    static bool HasCreatureInLane(GameState state, int laneIndex)
    {
        var lane = state.Lanes[laneIndex];
        return lane.Occupant[0] != null || lane.Occupant[1] != null;
    }

    static Card FirstCreature(GameState state, int laneIndex)
    {
        var lane = state.Lanes[laneIndex];
        if (lane.Occupant[0] != null) return lane.Occupant[0];
        if (lane.Occupant[1] != null) return lane.Occupant[1];
        return null;
    }

    static int OwnerOf(GameState state, Card c)
    {
        for (int side = 0; side < 2; side++)
            for (int i = 0; i < state.Lanes.Length; i++)
                if (ReferenceEquals(state.Lanes[i].Occupant[side], c)) return side;
        return 0;
    }

    static bool HasKeyword(Card c, string k)
    {
        if (c == null) return false;
        for (int i = 0; i < c.Keywords.Count; i++) if (c.Keywords[i] == k) return true;
        return false;
    }

    static void Duel(GameState state, int laneA, int laneB)
    {
        Card attacker = FirstCreature(state, laneA);
        Card defender = FirstCreature(state, laneB);
        if (attacker == null || defender == null) return;
        int maxStrikes = HasKeyword(attacker, Keywords.Swift) ? 2 : 1;
        for (int s = 0; s < maxStrikes; s++)
        {
            if (attacker == null || defender == null) break;
            attacker.HasAttackedThisTurn = true;
            defender.HasAttackedThisTurn = true;
            // attacker strikes defender
            defender.Hp -= attacker.Atk;
            if (defender.Hp <= 0)
            {
                DestroyCreature(state, defender);
                break;
            }
            // defender counterattacks if it survives and doesn't have Guard
            if (!HasKeyword(defender, Keywords.Guard))
            {
                attacker.Hp -= defender.Atk;
                if (attacker.Hp <= 0)
                {
                    DestroyCreature(state, attacker);
                    break;
                }
            }
            // Thorns: a surviving defender deals 1 damage back to the attacker
            if (HasKeyword(defender, Keywords.Thorns))
            {
                attacker.Hp -= 1;
                if (attacker.Hp <= 0)
                {
                    DestroyCreature(state, attacker);
                    break;
                }
            }
        }
    }

    static void DirectDamageToOpponentHp(GameState state, int laneIndex)
    {
        Card c = FirstCreature(state, laneIndex);
        if (c == null) return;
        int owner = OwnerOf(state, c);
        int opp = 1 - owner;
        state.Hp[opp] -= c.Atk;
        c.HasAttackedThisTurn = true;
    }

    static void DestroyCreature(GameState state, Card c)
    {
        for (int i = 0; i < state.Lanes.Length; i++)
        {
            for (int side = 0; side < 2; side++)
            {
                if (ReferenceEquals(state.Lanes[i].Occupant[side], c))
                {
                    state.Lanes[i].Occupant[side] = null;
                    return;
                }
            }
        }
    }
}
}
