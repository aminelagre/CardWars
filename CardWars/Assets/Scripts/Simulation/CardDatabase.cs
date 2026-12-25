using System.Collections.Generic;
namespace CardWars
{

/// <summary>Loads card definitions (cards.json) and starter decks (decks.json).</summary>
public static class CardDatabase
{
    private static readonly Dictionary<string, Card> _cards = new Dictionary<string, Card>();
    private static readonly Dictionary<string, List<string>> _decks = new Dictionary<string, List<string>>();

    public static void Load(string cardsJsonPath, string decksJsonPath)
    {
        var root = (List<object>)Json.Parse(System.IO.File.ReadAllText(cardsJsonPath));
        foreach (var item in root)
        {
            var d = (Dictionary<string, object>)item;
            string id = (string)d["id"];
            string type = (string)d["type"];
            int cost = (int)d["cost"];
            if (type == "Creature")
            {
                int atk = (int)d["atk"];
                int hp = (int)d["hp"];
                LandscapeType? landscape = null;
                if (d.ContainsKey("landscape") && d["landscape"] != null)
                    landscape = (LandscapeType)System.Enum.Parse(typeof(LandscapeType), (string)d["landscape"]);
                string floopId = (string)(d.ContainsKey("floopId") && d["floopId"] != null ? d["floopId"] : null) ?? "";
                var keywords = new List<string>();
                if (d.ContainsKey("keywords") && d["keywords"] is List<object> kw)
                    foreach (var k in kw) keywords.Add((string)k);
                _cards[id] = new CreatureCard(id, cost, atk, hp, landscape, floopId, keywords);
            }
            else
            {
                _cards[id] = new SpellCard(id, cost, (string)d["effectId"]);
            }
        }
        var deckRoot = (Dictionary<string, object>)Json.Parse(System.IO.File.ReadAllText(decksJsonPath));
        foreach (var kv in deckRoot)
        {
            var ids = new List<string>();
            if (kv.Value is List<object> list)
                foreach (var s in list) ids.Add((string)s);
            _decks[(string)kv.Key] = ids;
        }
    }

    public static Card GetCard(string id)
    {
        Card c;
        return _cards.TryGetValue(id, out c) ? c : null;
    }

    public static List<string> GetDeck(string deckId)
    {
        List<string> l;
        return _decks.TryGetValue(deckId, out l) ? l : null;
    }

    public static void LoadDefault()
    {
        string cardsPath = FindFile("Assets/Data/cards.json");
        if (cardsPath == null) throw new System.Exception("cards.json not found");
        Load(cardsPath, System.IO.Path.Combine(System.IO.Path.GetDirectoryName(cardsPath), "decks.json"));
    }

    public static string FindFile(string rel)
    {
        if (System.IO.File.Exists(rel)) return rel;
        var dir = new System.IO.DirectoryInfo(System.IO.Directory.GetCurrentDirectory());
        while (dir != null)
        {
            string p = System.IO.Path.Combine(dir.FullName, rel);
            if (System.IO.File.Exists(p)) return p;
            dir = dir.Parent;
        }
        return null;
    }
}
}
