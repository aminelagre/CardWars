using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

namespace CardWars
{
    /// <summary>
    /// Scene wiring: loads data-driven decks, drives the match via MatchSim.PlayTurn,
    /// shows player HP/AP in the HUD Text, and wires real Player 0 (human) input
    /// (play/floop/pass) via keyboard keys.
    /// </summary>
    public class CardWarsManager : MonoBehaviour
    {
        public MatchSim Sim;   // created in code if null
        public Text HudText;  // HUD Text to update (auto-found in the scene if null)

        // Player 0 (human) input keys pressed since the last policy call.
        private readonly List<Key> pendingInput = new List<Key>();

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
                Sim.PlayerPolicy = ChoosePlayerZeroAction;
                if (HudText == null) HudText = FindHudText();
                PollInput();
                UpdateHud();
            }
            catch (Exception e)
            {
                Debug.LogError("CardWarsManager Start failed: " + e);
            }
        }

        void Update()
        {
            PollInput();
            if (Sim == null || Sim.IsMatchOver()) return;
            // Advance the match through MatchSim (one turn per frame).
            Sim.PlayTurn();
            UpdateHud();
        }

        // Poll the Input System keyboard for key presses (this also sees the
        // simulated key events, e.g. via the Unity CLI simulate_key command).
        void PollInput()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;
            foreach (KeyControl kc in kb.allKeys)
            {
                if (kc.wasPressedThisFrame)
                    pendingInput.Add(kc.keyCode);
            }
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

        // Player 0 (Human) policy: real input first (see PollInput), then the
        // deterministic stand-in: from the legal actions for the active player,
        // prefer the first action that is not Pass (play/floop), so Player 0's
        // choices affect the match; fall back to Pass when only Pass is legal.
        Action ChoosePlayerZeroAction(List<Action> actions)
        {
            if (actions == null || actions.Count == 0) return null;
            if (pendingInput.Count > 0)
            {
                Key k = pendingInput[0];
                Action a = MapKeyToAction(k, actions);
                if (a != null)
                {
                    pendingInput.RemoveAt(0);
                    return a;
                }
                // The pressed key does not match a legal action for the
                // current state; keep it pending and fall back to the stand-in.
            }
            foreach (Action a in actions)
                if (!(a is PassAction)) return a;
            return actions[0];
        }

        // Map a Player 0 input key to an action from the legal list, if any:
        //   Key.P / Key.Enter -> PassAction;
        //   Key.F -> first FloopAction;
        //   Key.Digit1..Digit4 -> first PlayCardAction for lane (DigitN - 1),
        //     i.e. Digit1->lane0, Digit2->lane1, Digit3->lane2, Digit4->lane3.
        static Action MapKeyToAction(Key key, List<Action> actions)
        {
            if (key == Key.P || key == Key.Enter)
            {
                foreach (Action a in actions) if (a is PassAction) return a;
                return null;
            }
            if (key == Key.F)
            {
                foreach (Action a in actions) if (a is FloopAction) return a;
                return null;
            }
            int lane = KeyToLane(key);
            if (lane >= 0)
            {
                foreach (Action a in actions)
                    if (a is PlayCardAction pc && pc.LaneIndex == lane) return a;
            }
            return null;
        }

        static int KeyToLane(Key key)
        {
            switch (key)
            {
                // Digit1..Digit4 select lanes 0..3 (the first four lanes).
                case Key.Digit1: return 0;
                case Key.Digit2: return 1;
                case Key.Digit3: return 2;
                case Key.Digit4: return 3;
                default: return -1;
            }
        }
    }
}
