using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// The connected lab (HANDOFF §5): where every launch starts. It has its own save folder, so the school campaign
    /// (the "demo") is never touched.
    /// </summary>
    public static class ConnectedLab
    {
        public const string Folder = "connected-lab";
        private const string Title = "ჩემი ლაბორატორია";
        public static bool Active { get; private set; }
        private static bool launched;
#if UNITY_EDITOR
        /// <summary>Checks of the demo only: a launch starts in the campaign.</summary>
        public static bool ForceDemo;
#else
        private const bool ForceDemo = false;
#endif

        // Static state outlives Play mode when domain reload is off.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => Active = launched = false;

        /// <summary>Every launch opens the lab; the old campaign is one door away. False on later scene loads, which keep the chosen profile.</summary>
        public static bool Launch()
        {
            if (launched) return false;
            launched = true;
            Active = !ForceDemo;
            return true;
        }

        public static void Enter() => Switch(true);
        public static void Leave() => Switch(false);

        private static void Switch(bool trial)
        {
            if (Active == trial) return;
            GameSaveManager.Instance.Commit();
            Active = trial;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        /// <summary>A fresh lab profile keeps the player's look and comfort settings from the demo, and nothing else. The character card, which opens the game, completes it.</summary>
        public static void Prepare(GameSaveData data, GameSaveData demo)
        {
            if (data.profileCompleted) return;
            if (demo == null)
            {
                // Something to start from on the card. The white coat waits in the wardrobe, so the coat colour chosen there is the one worn.
                if (!data.unlockedCosmeticIDs.Contains("coat_white")) data.unlockedCosmeticIDs.Add("coat_white");
                data.skinTone = UnityEngine.Random.Range(0, 4); data.hairColor = UnityEngine.Random.Range(0, 4); data.shirtColor = UnityEngine.Random.Range(0, 4);
                return;
            }
            data.skinTone = demo.skinTone; data.hairColor = demo.hairColor; data.hairStyle = demo.hairStyle; data.shirtColor = demo.shirtColor;
            data.equippedHatOrGogglesID = demo.equippedHatOrGogglesID; data.equippedLabCoatID = demo.equippedLabCoatID;
            data.textSize = demo.textSize; data.reduceMotion = demo.reduceMotion; data.leftHanded = demo.leftHanded; data.shakeOff = demo.shakeOff;
            data.musicOff = demo.musicOff; data.effectsOff = demo.effectsOff; data.blipsOff = demo.blipsOff;
        }

        /// <summary>Starts the player in the lab, in place of the campaign's opening.</summary>
        public static void Begin(LabGame game)
        {
            game.Personal.Move(false);
            JournalHub.Apply();
            game.gameObject.AddComponent<SaltLabRoom>().Initialize(game);
        }

        /// <summary>The lab's door: the school once there is something to take there, stay, start again, or go back to the school campaign when there is one.</summary>
        public static void Door()
        {
            bool school = LabSchool.Open;
            var window = school ? CompletionCard.Show(Title, "სანამ სკოლაში ხარ, მაგიდები მუშაობას აგრძელებს.", "სკოლაში", () => LabSchool.GoOut(LabGame.Instance), "დარჩენა", () => { })
                : CompletionCard.Show(Title, "ყველაფერი ავტომატურად ინახება. დაბრუნებისას აქაურობა ისეთივე დაგხვდება.", "დარჩენა", null);
            if (school) window.Card.sizeDelta = new Vector2(1060, window.Card.sizeDelta.y); // up to four choices
            var row = window.Body.Find("არჩევანი");
            void Side(string label, System.Action act)
            {
                var button = LabUI.Secondary(row, label, () => { window.Close(); act(); }, UiTokens.Secondary);
                button.GetComponent<Image>().color = UiTokens.Paper;
                BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label);
                LabUI.Size(button.gameObject, UiTokens.Secondary, 165, 0);
            }
            bool demo = GameSaveManager.HasDemo;
            if (demo) Side("ძველი თამაში", Leave);
            Side("თავიდან", () => CompletionCard.Show("თავიდან დავიწყოთ?", "ლაბორატორია დაცარიელდება. ამის დაბრუნება შეუძლებელია." + (demo ? " ძველი თამაში არ შეიცვლება." : ""),
                "თავიდან", () => GameSaveManager.Instance.StartOver(), "არა", () => { }));
        }
    }
}
