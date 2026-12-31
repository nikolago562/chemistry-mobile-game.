using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChemistryGame
{
    [Serializable]
    public sealed class GameSaveData
    {
        /// <summary>Bump with a step in GameSaveManager.Migrate. Saves always serialize this field, so the default only applies to new saves.</summary>
        public const int Current = 4;
        public int version = Current;
        public bool profileCompleted;
        public string playerName = "";
        public int skinTone;
        public int hairColor;
        public int shirtColor;
        public bool labExpanded;
        public List<string> ownedLabItems = new List<string>();
        public List<LabPlacement> labPlacements = new List<LabPlacement>();
        public int chemCoins;
        public int totalQuizzesSolved;
        public List<string> unlockedElements = new List<string>();
        public List<string> unlockedCosmeticIDs = new List<string>();
        public string equippedHatOrGogglesID = "";
        public string equippedLabCoatID = "";
        public string equippedDeskDecorID = "";
        public string researchDay = "";
        public List<string> researchClaims = new List<string>();

        // ---- Long-term life-sim progress (all optional; older saves load with defaults) ----
        public int reputation;
        public List<KeyValue> mastery = new List<KeyValue>();
        public List<KeyValue> stats = new List<KeyValue>();
        public List<KeyValue> materials = new List<KeyValue>();
        public List<ProjectProgress> projects = new List<ProjectProgress>();
        public List<NpcProgress> npcs = new List<NpcProgress>();
        public List<string> collection = new List<string>();
        public List<FairEntry> fairEntries = new List<FairEntry>();
        public List<string> claimedEvents = new List<string>();
        public string timeOfDay = "";
        public string weather = "";
        public string weatherDay = "";
        public int labExpansionLevel;
        public int radioStation;
        public bool radioOn = true;
        public bool lampOn = true;
        public string labPlantsWateredDay = "";
        /// <summary>Bought lab room styles ("floor:mint", "wall:sage") and the ones in use ("" = the original cream floor / navy wall).</summary>
        public List<string> labStyles = new List<string>();
        public string labFloor = "", labWall = "", labTable = "";
        public string greenhouseWateredDay = "";
        public string greenhouseHarvestDay = "";
        public string storagePickupDay = "";
        public string readingDay = "";
        public int pendingSpills;
        public string lastVisitDay = "";

        /// <summary>Story flags (see Missions).</summary>
        public List<string> missionFlags = new List<string>();

        // ---- Redesign (v4): the opening, chapters and exhibitions ----
        public int openingBeat;
        public int chapter;
        /// <summary>Pinned exhibits as "chapter:id", in pin order.</summary>
        public List<string> exhibits = new List<string>();
        // The opening investigation uses stable sample slots and records the accepted evidence with its exhibit.
        public int acidTestedSamples;
        public string acidEvidenceSampleId = "", acidEvidenceReadingId = "";
        public int rank;
        public int labStage;
        /// <summary>Fixed lab slots as "slot:item" (the opening has slot A beside the bench).</summary>
        public List<string> slots = new List<string>();
        /// <summary>Tools bought at the order board ("burner", "cabbage", "magnifier").</summary>
        public List<string> tools = new List<string>();
        /// <summary>ID-card stamps, at most 12.</summary>
        public List<string> stamps = new List<string>();
        /// <summary>Best olympiad score (chapter 6), for the fair judges' lines.</summary>
        public int olympiadScore;
        /// <summary>Unlisted pairs already tried once (they pay a little the first time).</summary>
        public List<string> nothingTried = new List<string>();
        public int hairStyle;
        public bool knowsChemistry;
        public int textSize;
        public bool reduceMotion, leftHanded, musicOff, effectsOff, blipsOff, shakeOff;
        /// <summary>Seconds played; the school calendar runs on this, not the wall clock.</summary>
        public float playSeconds;

        /// <summary>The connected lab's apparatus and contents, with its own version. Unused by the demo.</summary>
        public SaltLab saltLab = new SaltLab();
        /// <summary>Chapter 9: the plain table and its glassware. Only the developer's test game shows it so far.</summary>
        /// <summary>Chapter 9.2: this game has the one compact lab and never the old workshop. Older saves keep theirs.</summary>
        public bool compact;
        public GlassLab plain = new GlassLab();
    }

    [Serializable] public sealed class KeyValue { public string key = ""; public int value; }

    [Serializable]
    public sealed class ProjectProgress
    {
        public string id = "";
        public int stage;
        public int mistakes;
        public string readyDay = "";
        public bool completed;
        public bool submitted;
        public int timesCompleted;
        public string startedDay = "";
        public List<string> notes = new List<string>();
        /// <summary>The chosen hypothesis, 1-based; 0 = none yet.</summary>
        public int prediction;
    }

    [Serializable]
    public sealed class NpcProgress
    {
        public string id = "";
        public int friendship;
        public int story;
        public string lastStoryDay = "";
        public string lastTalkDay = "";
        public string requestID = "";
        public int requestStart;
        public int requestsDone;
        public string lastRequestDay = "";
    }

    [Serializable]
    public sealed class FairEntry
    {
        public string week = "";
        public string projectID = "";
        public int score;
        public int rank;
        public bool settled;
    }

    public sealed class GameSaveManager : MonoBehaviour
    {
        public static GameSaveManager Instance { get; private set; }
        public GameSaveData Data { get; private set; }
        public event Action Changed;
#if UNITY_EDITOR
        /// <summary>
        /// A throwaway save folder for checks and tests. Kept in SessionState, not a static field: a recompile during
        /// Play mode reloads the domain, and a plain static reset to null once let a test write over the real save.
        /// It clears when the Editor restarts.
        /// </summary>
        public static string TestDirectory
        {
            get { string dir = UnityEditor.SessionState.GetString(TestDirectoryKey, ""); return dir.Length > 0 ? dir : null; }
            set => UnityEditor.SessionState.SetString(TestDirectoryKey, value ?? "");
        }
        private const string TestDirectoryKey = "ChemLab.TestDirectory";
        private static string DemoDirectory => TestDirectory ?? Application.persistentDataPath;
#else
        private static string DemoDirectory => Application.persistentDataPath;
#endif
        private const string FileName = "chem-lab.json";
        /// <summary>
        /// Chosen when a profile is loaded or started over, so data is always written back where it came from,
        /// even if TestDirectory or the profile switches before the last save. Serialized to survive a recompile.
        /// </summary>
        [SerializeField, HideInInspector] private string directory;
        private void ChooseDirectory() => directory = ConnectedLab.Active ? Path.Combine(DemoDirectory, ConnectedLab.Folder) : DemoDirectory;
        public string SavePath => Path.Combine(directory, FileName);
        public string Status { get; private set; } = "";
        private DateTime lastCheckedDate;

        /// <summary>
        /// Dev playtest mode (Editor only, off by default so Editor playtests are honest): every Play starts a
        /// brand-new player with PlaytestCoins. Toggle it in "Chemistry Lab/Dev playtest mode".
        /// </summary>
#if UNITY_EDITOR
        public static bool? DevOverride;
        public static bool DevPlaytest => DevOverride ?? UnityEditor.EditorPrefs.GetBool(DevPlaytestKey, false);
#else
        public static bool DevPlaytest => false;
#endif
        public const string DevPlaytestKey = "ChemLab.DevPlaytest";
        public static bool FreshStartEachLaunch => DevPlaytest;
        public const int PlaytestCoins = 10000;
        private static int StartCoins => DevPlaytest ? PlaytestCoins : 0;

        private void Awake()
        {
            Instance = this;
#if UNITY_EDITOR
            bool testing = TestDirectory != null;
#else
            const bool testing = false;
#endif
            bool fresh = FreshStartEachLaunch && !testing;
            // Only a launch chooses the profile and starts dev playtests afresh; later scene loads keep what was chosen.
            bool launch = ConnectedLab.Launch();
            Load(fresh && launch);
            Commit();
        }

        /// <summary>
        /// Developer restart (the HUD button in the Editor and CHEMLAB_DEV builds): erases the save, starts a
        /// brand-new player with PlaytestCoins and reloads the scene, back to the opening.
        /// </summary>
        public void StartOver(GameSaveData start = null)
        {
            ChooseDirectory();
            Data = start ?? new GameSaveData { chemCoins = StartCoins };
            Commit();
            Reload();
        }
        /// <summary>Loads the scene, and with it the chosen profile's save, without writing the one in memory.</summary>
        public void Reload() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        /// <summary>A school-campaign save this version can continue. Anything else on disk is left untouched.</summary>
        public static bool HasDemo => (ReadDemo()?.version ?? 0) >= GameSaveData.Current;
        private static GameSaveData ReadDemo()
        {
            string demo = Path.Combine(DemoDirectory, FileName);
            return Read(demo) ?? Read(demo + ".bak");
        }
        public static bool HasLab => File.Exists(Path.Combine(DemoDirectory, ConnectedLab.Folder, FileName));

        public void Load(bool fresh = false)
        {
            ChooseDirectory();
            Data = fresh ? new GameSaveData { chemCoins = StartCoins } : Read(SavePath) ?? Read(SavePath + ".bak") ?? new GameSaveData();
            // v4 is a fresh start (no migration): an older save is kept aside once and never shown as an error.
            if (!fresh && Data.version < GameSaveData.Current)
            {
                try
                {
                    string backup = Path.Combine(directory, "save_v3_backup.json");
                    if (File.Exists(SavePath) && !File.Exists(backup)) File.Copy(SavePath, backup);
                }
                catch (Exception error) { Debug.LogWarning("Old save backup failed: " + error.Message); }
                Data = new GameSaveData();
            }
            Data.unlockedElements ??= new List<string>();
            Data.unlockedCosmeticIDs ??= new List<string>();
            Data.ownedLabItems ??= new List<string>();
            Data.labPlacements ??= new List<LabPlacement>();
            Data.mastery ??= new List<KeyValue>();
            Data.stats ??= new List<KeyValue>();
            Data.materials ??= new List<KeyValue>();
            Data.projects ??= new List<ProjectProgress>();
            Data.npcs ??= new List<NpcProgress>();
            Data.collection ??= new List<string>();
            Data.fairEntries ??= new List<FairEntry>();
            Data.claimedEvents ??= new List<string>();
            Data.missionFlags ??= new List<string>();
            Data.exhibits ??= new List<string>();
            Data.slots ??= new List<string>();
            Data.tools ??= new List<string>();
            Data.stamps ??= new List<string>();
            Data.nothingTried ??= new List<string>();
            Data.playSeconds = Mathf.Max(0, Data.playSeconds);
            Data.saltLab ??= new SaltLab();
            if (Data.saltLab.version != SaltLab.Current)
            {
                // Another version's lab is kept: missing fields get their defaults and Settle puts the rest right. The file as it was stays beside it.
                try { string aside = Path.Combine(directory, "save_lab" + Data.saltLab.version + "_backup.json"); if (File.Exists(SavePath) && !File.Exists(aside)) File.Copy(SavePath, aside); }
                catch (Exception error) { Debug.LogWarning("Old lab backup failed: " + error.Message); }
                Data.saltLab.version = SaltLab.Current;
            }
            Data.saltLab.wing.Settle(); Data.saltLab.makes.Settle(); Data.saltLab.grow.Settle(); Data.saltLab.workshop.Settle(); (Data.plain ??= new GlassLab()).Settle();
            if (ConnectedLab.Active) ConnectedLab.Prepare(Data, ReadDemo());
            else Opening.Prepare(Data);
            foreach (var project in Data.projects) project.notes ??= new List<string>();
            // Older saves only knew a single one-time expansion.
            if (Data.labExpanded && Data.labExpansionLevel < 1) Data.labExpansionLevel = 1;
            Data.labExpansionLevel = Mathf.Clamp(Data.labExpansionLevel, 0, 3);
            Data.reputation = Mathf.Max(0, Data.reputation);
            Data.researchClaims ??= new List<string>();
            Data.labStyles ??= new List<string>();
            Data.chemCoins = Mathf.Max(0, Data.chemCoins);
            Data.totalQuizzesSolved = Mathf.Max(0, Data.totalQuizzesSolved);
        }

        private static GameSaveData Read(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                string json = File.ReadAllText(path);
                if (!json.TrimStart().StartsWith("{") || !json.TrimEnd().EndsWith("}")) return null;
                return JsonUtility.FromJson<GameSaveData>(json);
            }
            catch (Exception error) when (error is IOException || error is ArgumentException || error is UnauthorizedAccessException)
            {
                Debug.LogWarning("შენახული მონაცემების წაკითხვა ვერ მოხერხდა.");
                return null;
            }
        }

        private void Update()
        {
            Data.playSeconds += Time.unscaledDeltaTime;
            // Compare dates, not strings: formatting the day every frame made garbage.
            var today = Today;
            if (today == lastCheckedDate) return;
            lastCheckedDate = today;
            Commit();
        }

        /// <summary>The game's day: the same clock as SchoolCalendar (play time in the redesign, and its test override).</summary>
        public static DateTime Today => SchoolCalendar.Now.Date;
        public static string Iso(DateTime day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        public static DateTime WeekStart(DateTime day) => day.Date.AddDays(-(((int)day.DayOfWeek + 6) % 7));

        public void UnlockCosmetic(string id)
        {
            if (!Data.unlockedCosmeticIDs.Contains(id)) Data.unlockedCosmeticIDs.Add(id);
        }

        public bool PurchaseAndEquip(CosmeticItemSO item)
        {
            if (item == null) return false;
            if (!Data.unlockedCosmeticIDs.Contains(item.itemID))
            {
                if (item.weeklyExclusive || Data.chemCoins < item.price) return false;
                Data.chemCoins -= item.price;
                UnlockCosmetic(item.itemID);
            }
            switch (item.category)
            {
                case CosmeticCategory.LabCoat: Data.equippedLabCoatID = item.itemID; break;
                case CosmeticCategory.PersonalDeskDecor: Data.equippedDeskDecorID = item.itemID; break;
                default: Data.equippedHatOrGogglesID = item.itemID; break;
            }
            Commit();
            return true;
        }

        public void Commit()
        {
            try
            {
                Directory.CreateDirectory(directory);
                string temporary = SavePath + ".tmp";
                File.WriteAllText(temporary, JsonUtility.ToJson(Data));
                if (File.Exists(SavePath))
                    File.Replace(temporary, SavePath, SavePath + ".bak");
                else File.Move(temporary, SavePath);
            }
            catch (Exception error)
            {
                // Any failure keeps the previous file and its .bak; a save error must never break a reward.
                Status = "შენახვა ვერ მოხერხდა. შეამოწმე დისკზე თავისუფალი ადგილი.";
                Debug.LogWarning(Status + " " + error.Message);
            }
            Changed?.Invoke();
        }

        private void OnApplicationPause(bool paused) { if (paused && Data != null) Commit(); }
        private void OnApplicationQuit() { if (Data != null) Commit(); }
        private void OnDestroy() { if (Instance == this) Instance = null; }
    }
}

