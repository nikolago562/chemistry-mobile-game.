using System;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>One topic's recent answers ('1' right, '0' wrong; the last <see cref="TopicMastery.Window"/>) and the day it was last practised.</summary>
    [Serializable] public sealed class TopicRecord { public string id = ""; public string recent = ""; public string lastDay = ""; }

    /// <summary>How much help the player gets. Chosen at character creation, changeable on the progress page.</summary>
    public enum Difficulty { Guided, Standard, Challenge }

    /// <summary>
    /// Per-topic mastery: a student can master atoms without being treated as advanced in stoichiometry.
    /// Each topic keeps its last ten answers; the level (0–4) comes from how many were seen and how many were right.
    /// A practised topic left alone for a week is marked for review (shown, never lost). Lessons, the advanced floor,
    /// element discovery, kit finds and mixing predictions all record here.
    /// </summary>
    public static class TopicMastery
    {
        public const int Window = 10, ReviewAfterDays = 7;
        public static readonly (string ID, string Name)[] Topics =
        {
            ("matter", "მატერია და ნარევები"), ("atoms", "ატომის აგებულება"), ("elements", "ელემენტები და ცხრილი"),
            ("bonds", "ფორმულები და ბმები"), ("reactions", "რეაქციები"), ("equations", "განტოლებები"),
            ("acids", "მჟავები და ფუძეები"), ("solutions", "ხსნარები"), ("stoich", "მოლი და სტექიომეტრია"), ("redox", "ჟანგვა-აღდგენა"),
        };
        public static readonly string[] DifficultyNames = { "მარტივი", "სტანდარტული", "რთული" };
        public static readonly string[] DifficultyNotes =
        {
            "7–8 კლასი: ნაკლები პასუხი, მინიშნება შეცდომისთანავე",
            "9–10 კლასი: ჩვეულებრივი გამოწვევები",
            "11–12 კლასი: რთული გამოთვლები, სისწრაფის ბონუსი",
        };

        private static GameSaveData Data => GameSaveManager.Instance.Data;
        public static Difficulty Difficulty => (Difficulty)Mathf.Clamp(Data.difficulty, 0, 2);
        public static string Name(string id) => Topics.FirstOrDefault(t => t.ID == id).Name ?? id;
        public static TopicRecord Get(string id) => Data.topics.FirstOrDefault(t => t.id == id);

        public static void Record(string id, bool right)
        {
            if (string.IsNullOrEmpty(id)) return;
            var record = Get(id);
            if (record == null) { record = new TopicRecord { id = id }; Data.topics.Add(record); }
            record.recent += right ? "1" : "0";
            if (record.recent.Length > Window) record.recent = record.recent.Substring(record.recent.Length - Window);
            record.lastDay = GameSaveManager.Iso(GameSaveManager.Today);
        }

        public static int Level(string id) => LevelOf(Get(id)?.recent ?? "");
        /// <summary>0 new (under 3 answers), 1 started, 2 at 60% over 6, 3 at 75% over 10, 4 at 90% over 10.</summary>
        public static int LevelOf(string recent)
        {
            int seen = recent.Length;
            if (seen < 3) return 0;
            float accuracy = recent.Count(c => c == '1') / (float)seen;
            return seen >= Window && accuracy >= 0.9f ? 4 : seen >= Window && accuracy >= 0.75f ? 3 : seen >= 6 && accuracy >= 0.6f ? 2 : 1;
        }

        public static bool NeedsReview(string id)
        {
            var record = Get(id);
            return record != null && LevelOf(record.recent) >= 1 &&
                DateTime.TryParseExact(record.lastDay, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) &&
                (GameSaveManager.Today - day).TotalDays >= ReviewAfterDays;
        }

        /// <summary>Selection weight: weak and stale topics come up more often.</summary>
        public static float Need(string id) => 1 + (4 - Level(id)) + (NeedsReview(id) ? 2 : 0);

        /// <summary>The topic each curriculum chapter teaches (chapters 4 and 5 are both molecules and bonds).</summary>
        public static string ForChapter(int chapter) => chapter switch
        {
            1 => "matter", 2 => "atoms", 3 => "elements", 4 => "bonds", 5 => "bonds", 6 => "reactions", 7 => "solutions", 8 => "acids", _ => null,
        };

        /// <summary>The topic a hands-on table practises.</summary>
        public static string ForKit(string kit) => kit switch
        {
            "atom" => "atoms", "molecule" => "bonds", "ph" => "acids", "solution" => "solutions", "membrane" => "solutions",
            "balance" => "equations", "gas" => "stoich", "particles" => "redox", "compare" => "reactions", "valve" => "reactions",
            "analysis" => "elements", "thermo" => "matter", "chromatography" => "matter", _ => null,
        };
    }
}
