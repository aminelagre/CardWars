using System.Collections.Generic;
using UnityEngine;

namespace CardWars
{

[CreateAssetMenu(fileName = "CardData", menuName = "Card Wars/Card Data")]
public class CardDataSO : ScriptableObject
{
    public string id = "";
    public int cost;
    public int atk;
    public int hp;
    public string landscape = "";
    public string floopId = "";
    public bool isCreature;
}

[CreateAssetMenu(fileName = "DeckData", menuName = "Card Wars/Deck Data")]
public class DeckDataSO : ScriptableObject
{
    public List<string> cardIds = new List<string>();
}
}
