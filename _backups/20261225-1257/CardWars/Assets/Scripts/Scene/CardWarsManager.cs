using System;
using UnityEngine;
using UnityEngine.UI;

namespace CardWars
{
    /// <summary>
    /// Scene wiring: loads data-driven decks, drives the match via MatchSim.PlayTurn,
    /// and shows player HP/AP in the HUD Text.
    /// </summary>
    public class CardWarsManager : MonoBehaviour
    {
        public MatchSim Sim;   // created in code if null
        public Text HudText;  // HUD Text to update (auto-found in the scene if null)

        void Start()
        {
            try
            {
                LoadData();
                if (Sim == null)
                {
                    Sim = new MatchSim();
                    Sim.StartNewMatch();
                }
                if (HudText == null) HudText = FindHudText();
                UpdateHud();
            }
            catch (Exception e)
            {
                Debug.LogError("CardWarsManager Start failed: " + e);
            }
        }

        void Update()
        {
            if (Sim == null || Sim.IsMatchOver()) return;
            // Advance the match through MatchSim (one turn per frame).
            Sim.PlayTurn();
            UpdateHud();
        }

        static void LoadData()
        {
            string cardsPath = CardDatabase.FindFile("Assets/Data/cards.json");
            if (cardsPath == null) throw new Exception("cards.json not found");
            CardDatabase.Load(cardsPath, System.IO.Path.Combine(System.IO.Path.GetDirectoryName(cardsPath), "decks.json"));
        }

        static Text FindHudText()
        {
            GameObject go = GameObject.Find("HUDText");
            if (go != null)
            {
                Text t = go.GetComponentInChildren<Text>();
                if (t != null) return t;
            }
            return FindFirstObjectByType<Text>();
        }

        void UpdateHud()
        {
            if (Sim == null || Sim.State == null || HudText == null) return;
            GameState s = Sim.State;
            string who = s.ActivePlayer == 0 ? "P0" : "P1";
            HudText.text = "Turn " + s.Turn + " | P0 HP: " + s.Hp[0] + " | P1 HP: " + s.Hp[1] + " | AP(" + who + "): " + s.Ap;
        }
    }
}
