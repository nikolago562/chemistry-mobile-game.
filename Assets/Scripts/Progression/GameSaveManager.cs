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
        public int currentDailyStreak;
        public string lastPlayedDate = "";
        public int weeklyQuizzesSolved;
        public string weekStartDate = "";
        public int totalQuizzesSolved;
        public List<string> unlockedElements = new List<string>();
        public List<string> unlockedCosmeticIDs = new List<string>();
        public string equippedHatOrGogglesID = "";
        public string equippedLabCoatID = "";
        public string equippedDeskDecorID = "";
        public bool tutorialCompleted;
        public bool starterCoatCollected;
        public int dailyQuizzesSolved;
        public string dailyCounterDate = "";
        /// <summary>Duolingo-style experience: today's amount fills the goal ring, the total never resets.</summary>
        public int dailyXP, totalXP, xpGoal = 20;
        public List<string> claimedDailyQuests = new List<string>();
        public int bestCombo;
        public string lastWeeklyReward = "";
        public string researchDay = "";
        public List<string> researchClaims = new List<string>();
        public string teacherQuestID = "";
        public int teacherQuestStart;
        public int teacherQuestBest;
        public int teacherQuestsCompleted;
        public string teacherQuestDay = "";
        public string examRewardDay = "";
        /// <summary>Questions already answered right on the first try; repeats pay RepeatCoin up to RepeatCoinCap a day.</summary>
        public List<string> answeredQuestions = new List<string>();
        public int dailyRepeatCoins;
        public bool teacherMet;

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
        public List<string> guideLessons = new List<string>();

        // ---- Beginner curriculum (optional; older saves start at the first lesson) ----
        public List<LessonRecord> lessons = new List<LessonRecord>();
        public List<string> lessonMistakes = new List<string>();
        public List<string> notebookPages = new List<string>();
        /// <summary>Mission progress: finished missions and the world flags their steps check.</summary>
        public List<string> missionsDone = new List<string>();
        public List<string> missionFlags = new List<string>();

        // ---- Redesign (v4): the opening, chapters and exhibitions ----
        public int openingBeat;
        public int chapter;
        /// <summary>Pinned exhibits as "chapter:id", in pin order.</summary>
        public List<string> exhibits = new List<string>();
        public int rank;
        public int labStage;
        /// <summary>Fixed lab slots as "slot:item" (the opening has slot A beside the bench).</summary>
        public List<string> slots = new List<string>();
        /// <summary>Tools bought at the order board ("burner", "cabbage", "magnifier").</summary>
        public List<string> tools = new List<string>();
        /// <summary>ID-card stamps, at most 12.</summary>
        public List<string> stamps = new List<string>();
        /// <summary>Unlisted pairs already tried once (they pay a little the first time).</summary>
        public List<string> nothingTried = new List<string>();
        public int hairStyle;
        public bool knowsChemistry;
        public int textSize;
        public bool reduceMotion, leftHanded, musicOff, effectsOff, blipsOff;
        /// <summary>Seconds played; the school calendar runs on this, not the wall clock.</summary>
        public float playSeconds;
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
        public int Combo { get; private set; }
        // A small bonus, not a ladder: a long streak used to triple every payout.
        public float ComboMultiplier => Combo >= 3 ? 1.5f : 1f;
        public const int RepeatCoin = 1, RepeatCoinCap = 30;
        public event Action Changed;
#if UNITY_EDITOR
        public static string TestDirectory;
        private string StorageDirectory => TestDirectory ?? Application.persistentDataPath;
#else
        private string StorageDirectory => Application.persistentDataPath;
#endif
        public string SavePath => Path.Combine(StorageDirectory, "chem-lab.json");
        public string Status { get; private set; } = "";
        private string lastCheckedDay;
        private DateTime lastCheckedDate;

        /// <summary>
        /// Dev playtest mode (Editor only, off by default so Editor playtests are honest): every Play starts a
        /// brand-new player with PlaytestCoins and the F1–F9 keys work. Toggle it in "Chemistry Lab/Dev playtest mode".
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
            Load(FreshStartEachLaunch && !testing);
            RefreshCalendar(Today);
            Commit();
        }

        /// <summary>
        /// Developer restart (the HUD button in the Editor and CHEMLAB_DEV builds): erases the save, starts a
        /// brand-new player with PlaytestCoins and reloads the scene, so it begins at character creation.
        /// </summary>
        public void StartOver()
        {
            Data = new GameSaveData { chemCoins = StartCoins };
            Combo = 0;
            Commit();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void Load(bool fresh = false)
        {
            Data = fresh ? new GameSaveData { chemCoins = StartCoins } : Read(SavePath) ?? Read(SavePath + ".bak") ?? new GameSaveData();
            // v4 is a fresh start (no migration): an older save is kept aside once and never shown as an error.
            if (!fresh && Data.version < GameSaveData.Current)
            {
                try
                {
                    string backup = Path.Combine(StorageDirectory, "save_v3_backup.json");
                    if (File.Exists(SavePath) && !File.Exists(backup)) File.Copy(SavePath, backup);
                }
                catch (Exception error) { Debug.LogWarning("Old save backup failed: " + error.Message); }
                Data = new GameSaveData();
            }
            Data.unlockedElements ??= new List<string>();
            Data.unlockedCosmeticIDs ??= new List<string>();
            Data.claimedDailyQuests ??= new List<string>();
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
            Data.guideLessons ??= new List<string>();
            Data.lessons ??= new List<LessonRecord>();
            Data.lessons.RemoveAll(r => r == null);
            Data.lessonMistakes ??= new List<string>();
            Data.notebookPages ??= new List<string>();
            Data.missionsDone ??= new List<string>();
            Data.missionFlags ??= new List<string>();
            Data.answeredQuestions ??= new List<string>();
            Data.exhibits ??= new List<string>();
            Data.slots ??= new List<string>();
            Data.tools ??= new List<string>();
            Data.stamps ??= new List<string>();
            Data.nothingTried ??= new List<string>();
            Data.playSeconds = Mathf.Max(0, Data.playSeconds);
            Opening.Prepare(Data);
            foreach (var project in Data.projects) project.notes ??= new List<string>();
            // Older saves only knew a single one-time expansion.
            if (Data.labExpanded && Data.labExpansionLevel < 1) Data.labExpansionLevel = 1;
            Data.labExpansionLevel = Mathf.Clamp(Data.labExpansionLevel, 0, 3);
            Data.reputation = Mathf.Max(0, Data.reputation);
            Data.researchClaims ??= new List<string>();
            Data.labStyles ??= new List<string>();
            Data.chemCoins = Mathf.Max(0, Data.chemCoins);
            Data.totalQuizzesSolved = Mathf.Max(0, Data.totalQuizzesSolved);
            Data.currentDailyStreak = Mathf.Max(0, Data.currentDailyStreak);
            if (Array.IndexOf(XpGoals, Data.xpGoal) < 0) Data.xpGoal = 20;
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
            if (lastCheckedDay == Iso(today)) return;
            RefreshCalendar(today);
            Commit();
        }

        /// <summary>The game's day: the same clock as SchoolCalendar (play time in the redesign, and its test override).</summary>
        public static DateTime Today => SchoolCalendar.Now.Date;
        public static string Iso(DateTime day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        private static bool Parse(string text, out DateTime day) =>
            DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out day);
        public static DateTime WeekStart(DateTime day) => day.Date.AddDays(-(((int)day.DayOfWeek + 6) % 7));

        public void RefreshCalendar(DateTime today)
        {
            lastCheckedDay = Iso(today);
            if (Data.dailyCounterDate != lastCheckedDay)
            {
                Data.dailyCounterDate = lastCheckedDay;
                Data.dailyQuizzesSolved = 0;
                Data.dailyXP = 0;
                Data.dailyRepeatCoins = 0;
                Data.claimedDailyQuests.Clear();
            }

            var week = WeekStart(today);
            if (!Parse(Data.weekStartDate, out var previous))
            {
                Data.weekStartDate = Iso(week);
            }
            else if (week > previous)
            {
                if (Data.weeklyQuizzesSolved > WeeklyLeaderboardManager.TopRivalScore &&
                    Data.lastWeeklyReward != Data.weekStartDate)
                {
                    UnlockCosmetic("weekly_crown");
                    Data.lastWeeklyReward = Data.weekStartDate;
                    Status = "გასული კვირის პირველი ადგილი! ოქროს გვირგვინი შენია.";
                }
                Data.weeklyQuizzesSolved = 0;
                Data.weekStartDate = Iso(week);
            }
        }

        /// <summary>
        /// Pays a correct answer. The first right answer to a question pays its reward (with the combo bonus);
        /// repeats pay RepeatCoin, at most RepeatCoinCap a day. A right answer after a mistake (<paramref name="firstTry"/> false)
        /// pays nothing and keeps the full reward for a later first-try answer; it still counts for goals, streak and mastery.
        /// </summary>
        public int RecordCorrect(ChemistryQuestionSO question, DateTime today, bool firstTry = true)
        {
            RefreshCalendar(today.Date);
            Combo++;
            Data.bestCombo = Mathf.Max(Data.bestCombo, Combo);
            string id = question.questionID;
            int reward = 0;
            if (!firstTry) reward = 0;
            else if (string.IsNullOrEmpty(id) || !Data.answeredQuestions.Contains(id))
            {
                reward = Mathf.RoundToInt(question.coinReward * ComboMultiplier);
                if (!string.IsNullOrEmpty(id)) Data.answeredQuestions.Add(id);
            }
            else if (Data.dailyRepeatCoins < RepeatCoinCap) { reward = RepeatCoin; Data.dailyRepeatCoins += reward; }
            Data.chemCoins += reward;
            Data.totalQuizzesSolved++;
            Data.dailyQuizzesSolved++;
            Data.weeklyQuizzesSolved++;
            Data.dailyXP += QuizXP; Data.totalXP += QuizXP;
            foreach (string symbol in question.involvedElements)
                if (!Data.unlockedElements.Contains(symbol)) Data.unlockedElements.Add(symbol);
            LabProgress.OnReactionSolved(question);
            TouchStreak(today);
            Commit();
            return reward;
        }

        /// <summary>Beginner lessons pay small rewards and count toward the daily goal and streak, but not toward combos or rankings.</summary>
        public void RecordLesson(int coins, int xp = 0)
        {
            var today = Today;
            RefreshCalendar(today);
            Data.chemCoins += Mathf.Max(0, coins);
            Data.dailyXP += xp; Data.totalXP += xp;
            Data.dailyQuizzesSolved++;
            TouchStreak(today);
            Commit();
        }

        public static readonly int[] XpGoals = { 10, 20, 50 };
        public const int QuizXP = 2;
        /// <summary>XP from anything outside lessons and quizzes (practice, discoveries); also keeps the streak.</summary>
        public void AddXP(int xp)
        {
            var today = Today;
            RefreshCalendar(today);
            Data.dailyXP += xp; Data.totalXP += xp;
            TouchStreak(today);
            Commit();
        }

        private void TouchStreak(DateTime today)
        {
            string date = Iso(today);
            if (Data.lastPlayedDate == date) return;
            Data.currentDailyStreak = Parse(Data.lastPlayedDate, out var previous) && previous.Date.AddDays(1) == today.Date
                ? Data.currentDailyStreak + 1 : 1;
            Data.lastPlayedDate = date;
        }

        public void RecordWrong()
        {
            Combo = 0;
            Emotes.Player(EmoteKind.Sweat);
            Changed?.Invoke();
        }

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

        public bool ClaimQuest(int goal, int reward)
        {
            RefreshCalendar(Today);
            string id = goal.ToString(CultureInfo.InvariantCulture);
            if (Data.dailyQuizzesSolved < goal || Data.claimedDailyQuests.Contains(id)) return false;
            Data.claimedDailyQuests.Add(id);
            Data.chemCoins += reward;
            Commit();
            return true;
        }

        public void Commit()
        {
            try
            {
                Directory.CreateDirectory(StorageDirectory);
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

