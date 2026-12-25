using System.Collections.Generic;
namespace CardWars
{

public enum CardType { Creature, Spell }
public enum LandscapeType { BluePlains, Cornfields, SandyLands, UselessSwamp }

public static class Keywords
{
    public const string Swift = "Swift";
    public const string Guard = "Guard";
    public const string Thorns = "Thorns";
}

/// <summary>Base class for all cards. Pure C# (no UnityEngine references).</summary>
public abstract class Card
{
    public string Id = "";
    public int Cost;
    public CardType Type;
    public int Atk;
    public int Hp;
    public LandscapeType? Landscape; // required matching lane landscape (null = any)
    public string FloopId = ""; // empty if none
    public List<string> Keywords = new List<string>();
    public bool HasAttackedThisTurn;
    public bool HasFloopedThisTurn;
    public bool FloopUsed;
}

public sealed class CreatureCard : Card
{
    public CreatureCard(string id, int cost, int atk, int hp, LandscapeType? landscape, string floopId, List<string> keywords)
    {
        Id = id;
        Cost = cost;
        Type = CardType.Creature;
        Atk = atk;
        Hp = hp;
        Landscape = landscape;
        FloopId = floopId ?? "";
        Keywords = keywords;
    }
}

public sealed class SpellCard : Card
{
    public string EffectId = "";
    public SpellCard(string id, int cost, string effectId)
    {
        Id = id;
        Cost = cost;
        Type = CardType.Spell;
        EffectId = effectId;
    }
}

/// <summary>A Floop ability definition (loaded from code registry / JSON).</summary>
public sealed class FloopDef
{
    public string Id;
    public int Cost;
    public int Damage;
    public FloopDef(string id, int cost, int damage)
    {
        Id = id;
        Cost = cost;
        Damage = damage;
    }
}

public static class FloopRegistry
{
    private static readonly Dictionary<string, FloopDef> defs = new Dictionary<string, FloopDef>
    {
        { "floopStrike", new FloopDef("floopStrike", 1, Rules.FloopDamage) },
    };

    public static FloopDef Get(string id)
    {
        FloopDef d;
        return defs.TryGetValue(id, out d) ? d : null;
    }
}
}
