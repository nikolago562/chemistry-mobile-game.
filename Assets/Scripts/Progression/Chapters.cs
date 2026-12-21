using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>One way to fill an exhibit slot: the MissionStep shape (text, done rule, world target) plus a title.</summary>
    public sealed class Exhibit
    {
        public string ID, Title;
        public Func<string> Step;
        public Func<bool> Done = () => false;
        /// <summary>The lent bench it is made on, or null.</summary>
        public string Bench;
        /// <summary>A friend's mystery waits for two hearts; null for everything open to all.</summary>
        public Func<bool> Locked;
        public bool IsLocked => Locked != null && Locked();
        public Func<Vector3?> Target = () => null;
        /// <summary>Activities started from the lab's notes board (mysteries, quizzes, the top five); null for world activities.</summary>
        public Action Start;
        /// <summary>Runs once when the exhibit is pinned (a reward that lands in the lab).</summary>
        public Action Pinned;
    }

    /// <summary>A chapter's goal is an exhibition: any 3 of its exhibit options, then a rank.</summary>
    public sealed class GoalChapter
    {
        public int Number, Reward;
        /// <summary>The rank its exhibition gives (03 §5: chapter 5 keeps the rank, the fair makes a legend).</summary>
        public int Rank;
        public string Goal;
        /// <summary>Chapter 1 is driven beat by beat by the Opening; later chapters pin finished options themselves.</summary>
        public bool Scripted;
        public Exhibit[] Options = new Exhibit[0];
    }

    /// <summary>
    /// The goal layer over Missions (02 §6, 03 §1–4): exactly one goal (the chapter's exhibition), one step (the nearest
    /// unfinished option) and the exhibits already pinned. Missions.cs stays the engine for steps and flags.
    /// </summary>
    public static class Chapters
    {
        public const int Needed = 3, PinCoins = 15, Last = 6;
        public static GoalChapter[] All = new GoalChapter[0];
        /// <summary>The idea card the player picked ("show me"); the step line follows it until it is done.</summary>
        public static string Focus;
        private static GameSaveData Data => GameSaveManager.Instance.Data;

        public static GoalChapter Current => All.FirstOrDefault(c => c.Number == Data.chapter);
        public static string GoalTitle(int number) => All.FirstOrDefault(c => c.Number == number)?.Goal ?? "";
        public static List<string> Pins(int chapter)
        {
            string prefix = chapter + ":";
            return Data.exhibits.Where(e => e.StartsWith(prefix, StringComparison.Ordinal)).Select(e => e.Substring(prefix.Length)).ToList();
        }
        public static int Count => Data.chapter <= 0 ? 0 : Pins(Data.chapter).Count;
        /// <summary>Exhibits a chapter needs. On the machine route chapter 1 shows the machine and one result the player chooses (next pass, Phase 3); <see cref="Needed"/> stays the cases per chapter.</summary>
        public static int NeededIn(int chapter) => chapter == 1 && Opening.MachineFirst ? 2 : Needed;
        public static bool Ready => Current != null && Count >= NeededIn(Data.chapter);
        public static bool Pinned(string id) => Data.exhibits.Contains(Data.chapter + ":" + id);

        public static void Begin(int chapter)
        {
            Data.chapter = chapter;
            Focus = null;
            GameSaveManager.Instance.Commit();
        }

        /// <summary>Pins an exhibit of the current chapter and pays for it; <paramref name="replace"/> swaps out an earlier pin (no pay).</summary>
        /// <param name="quiet">The balance updates without a coin toast (a payoff that already has its own beat).</param>
        public static void Pin(string id, string replace = null, int bonus = 0, bool quiet = false)
        {
            if (Data.chapter <= 0 || Pinned(id)) return;
            string key = Data.chapter + ":" + id;
            int at = replace != null ? Data.exhibits.IndexOf(Data.chapter + ":" + replace) : -1;
            if (at >= 0) Data.exhibits[at] = key;
            else
            {
                if (Count >= NeededIn(Data.chapter)) return;
                Data.exhibits.Add(key);
                int reward = PinCoins + bonus;
                Data.chemCoins += reward;
                if (!quiet) LabGame.Instance?.HUD?.Coins(reward);
            }
            if (Focus == id) Focus = null;
            GameSaveManager.Instance.Commit();
        }

        /// <summary>The nearest open option, the chosen idea first.</summary>
        public static Exhibit Next => Current?.Options.Where(o => !Pinned(o.ID) && !o.Done()).OrderBy(o => o.IsLocked ? 2 : o.ID == Focus ? 0 : 1).FirstOrDefault();

        /// <summary>Unscripted chapters: pins the first finished option and returns it (once), or null.</summary>
        public static Exhibit Settle()
        {
            var chapter = Current;
            if (chapter == null || chapter.Scripted || Count >= NeededIn(Data.chapter)) return null;
            var done = chapter.Options.FirstOrDefault(o => !Pinned(o.ID) && o.Done());
            if (done != null) Pin(done.ID);
            return done;
        }

        /// <summary>Unfinished options of the current goal, for the Ideas cards (at most 3).</summary>
        public static Exhibit[] Ideas => Current == null || Ready ? new Exhibit[0] : Current.Options.Where(o => !Pinned(o.ID) && !o.Done()).OrderBy(o => o.IsLocked ? 1 : 0).Take(3).ToArray();
    }
}
