using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChemistryGame
{
    /// <summary>
    /// The connected lab (HANDOFF §5): where every launch starts. It has its own save folder, so the school campaign
    /// (the "demo") is never touched.
    /// </summary>
    public static class ConnectedLab
    {
        /// <summary>The developer's test game (<c>DevTests</c>) has a folder of its own; a launch is never in it.</summary>
        public static bool Testing;
        public static string Folder => Testing ? "connected-lab-test" : "connected-lab";
        public static bool Active { get; private set; }
        private static bool launched;
        /// <summary>A game begun since Chapter 9.2: one compact lab with plain tables, and none of the old workshop.</summary>
        public static bool Compact => Active && GameSaveManager.Instance != null && GameSaveManager.Instance.Data.compact;
#if UNITY_EDITOR
        /// <summary>Checks of the school lab's benches only: a launch starts beside them.</summary>
        public static bool StartInLab;
        /// <summary>Checks of the old workshop only: a new game begins there, as it did before Chapter 9.2.</summary>
        public static bool OldStart;
        /// <summary>Checks of the demo only: a launch starts in the campaign.</summary>
        public static bool ForceDemo;
        /// <summary>The checks that start beside those benches also keep the guide that leads through them.</summary>
        public static bool OldGuide => StartInLab;
#else
        private const bool ForceDemo = false, OldStart = false;
        public const bool OldGuide = false;
#endif

        // Static state outlives Play mode when domain reload is off.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => Active = launched = Testing = false;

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
            data.compact = !OldStart;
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

        /// <summary>Starts the player in the bedroom, in place of the campaign's opening.</summary>
        public static void Begin(LabGame game)
        {
            string start = Bedroom.Area;
#if UNITY_EDITOR
            if (StartInLab) start = "classroom";
#endif
            game.Areas.Move(start);
            if (start == Bedroom.Area) game.player.GetComponent<Rigidbody2D>().position = game.Areas.World(start, Bedroom.StartAt);
            JournalHub.Apply();
            game.gameObject.AddComponent<SaltLabRoom>().Initialize(game); // its pointer needs to know where the player is
#if UNITY_EDITOR || CHEMLAB_DEV
            game.StartCoroutine(DevTests.Arrive(game));
#endif
        }

        /// <summary>Asked for in the settings.</summary>
        public static void Restart() => CompletionCard.Show("თავიდან დავიწყოთ?", "ლაბორატორია და შენი ოთახი დაცარიელდება. ამის დაბრუნება შეუძლებელია." + (GameSaveManager.HasDemo ? " ძველი თამაში არ შეიცვლება." : ""),
            "თავიდან", () => GameSaveManager.Instance.StartOver(), "არა", () => { });
    }
}
