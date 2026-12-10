using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// Full-screen question rounds (03 §3.4 Luka's challenge, §3.6 the olympiad) and the fair's "top five" picker.
    /// No fail state: every round finishes; the score only changes the closing line (three tiers of praise).
    /// </summary>
    public static class QuizScreen
    {
        public sealed class Question { public string Prompt, Why; public string[] Choices; public int Correct; }

        private static LabWindow window;
        private static List<Question> round;
        private static int index, score;
        private static Action<int> finished;
        public static bool IsOpen => window != null;
        /// <summary>The top-five picker is on screen (not a question round).</summary>
        public static bool PickingTopFive { get; private set; }
        /// <summary>The question on screen now and its shuffled choices, for checks.</summary>
        public static Question Current => window != null && index < round.Count ? round[index] : null;
        public static int Score => score;

        public static readonly Question[] Luka =
        {
            new Question { Prompt = "ძმარი + სოდა: რა აირი გამოიყოფა?", Choices = new[] { "ნახშირორჟანგი CO2", "ჟანგბადი O2", "წყალბადი H2" }, Correct = 0, Why = "მჟავა სოდას შლის და CO2-ს გამოყოფს — ამიტომ შიშინებს." },
            new Question { Prompt = "მჟავა + ფუძე → ?", Choices = new[] { "მარილი და წყალი", "მხოლოდ აირი", "ახალი ელემენტი" }, Correct = 0, Why = "ეს ნეიტრალიზაციაა: H⁺ და OH⁻ წყლად ერთდება." },
            new Question { Prompt = "რომელი იშლება მჟავაში უფრო სწრაფად?", Choices = new[] { "ცარცის ფხვნილი", "ცარცის ნატეხი", "ორივე ერთნაირად" }, Correct = 0, Why = "ფხვნილს მეტი ზედაპირი აქვს — მეტი ნაწილაკი ხვდება მჟავას ერთად." },
        };

        /// <summary>The olympiad's ten questions: the advanced bank (ChemistryChallenges.General), correct answer always first there.</summary>
        /// <summary>The random quiz desk opens at a milestone, the Reaction Festival (chapter 4): experiments come first.</summary>
        public const int DeskChapter = 4;
        public static bool DeskOpen => GameSaveManager.Instance != null && GameSaveManager.Instance.Data.chapter >= DeskChapter;
        public static Question[] Olympiad => ChemistryChallenges.General.Take(10)
            .Select(q => new Question { Prompt = q.Prompt, Choices = q.Choices, Correct = q.Correct, Why = q.Explanation }).ToArray();

        public static void Open(string title, IEnumerable<Question> questions, Action<int> done)
        {
            if (window != null) return;
            // Shuffle each question's choices once (the bank lists the right one first).
            var random = new System.Random(title.GetHashCode());
            round = questions.Select(q =>
            {
                var order = Enumerable.Range(0, q.Choices.Length).OrderBy(_ => random.Next()).ToArray();
                return new Question { Prompt = q.Prompt, Why = q.Why, Choices = order.Select(i => q.Choices[i]).ToArray(), Correct = Array.IndexOf(order, q.Correct) };
            }).ToList();
            index = 0; score = 0; finished = done;
            window = BenchScene.Screen(title, out _);
            window.Closed += () => window = null;
            Show();
        }

        private static TMP_Text Line(string text, float size, float height)
        {
            var line = LabUI.Text(window.Body, text, size, UiTokens.Ink);
            line.alignment = TextAlignmentOptions.Center; line.enableAutoSizing = true; line.fontSizeMin = UiTokens.Minimum; line.fontSizeMax = size;
            LabUI.Size(line.gameObject, height);
            return line;
        }

        private static void Show()
        {
            Ui.Clear(window.Body);
            if (index >= round.Count) { End(); return; }
            var q = round[index];
            Line((index + 1) + " / " + round.Count, UiTokens.Label, 32).color = LabUI.Muted;
            Line(q.Prompt, UiTokens.Title, 110);
            for (int i = 0; i < q.Choices.Length; i++)
            {
                int pick = i;
                var b = LabUI.Button(window.Body, q.Choices[i], () => Answer(pick), UiTokens.Secondary);
                b.GetComponent<Image>().color = UiTokens.Paper;
                var t = b.GetComponentInChildren<TMP_Text>(); t.color = UiTokens.Ink; t.fontSizeMin = UiTokens.Minimum; t.fontSizeMax = UiTokens.Body;
            }
        }

        /// <summary>Answers the question on screen; shows why, then moves on.</summary>
        public static void Answer(int choice)
        {
            if (window == null || index >= round.Count) return;
            var q = round[index];
            bool right = choice == q.Correct;
            if (right) { score++; GameSaveManager.Instance.Data.totalQuizzesSolved++; } // classmates ask for solved questions
            Ui.Clear(window.Body);
            Line(right ? "სწორია!" : "არა — სწორია: " + q.Choices[q.Correct], UiTokens.Title, 60).color = right ? new Color32(45, 105, 82, 255) : UiTokens.Ink; // a miss is a lesson, not an error
            Line(q.Why, UiTokens.Body, 110);
            index++;
            var next = LabUI.Button(window.Body, index < round.Count ? "შემდეგი" : "დასრულება", Show, UiTokens.Primary);
            next.GetComponent<Image>().color = UiTokens.Accent;
        }

        private static void End()
        {
            float share = round.Count == 0 ? 1 : score / (float)round.Count;
            Line(score + " / " + round.Count, UiTokens.Display, 70);
            Line(share >= 0.8f ? "ბრწყინვალეა! ნამდვილი ოლიმპიელი ხარ." : share >= 0.5f ? "კარგი შედეგია — ბევრი რამ უკვე იცი." : "კარგი დასაწყისია! ყოველი შეცდომა ახალს გასწავლის.", UiTokens.Body, 60);
            var done = finished; finished = null;
            var close = LabUI.Button(window.Body, "კარგი", () => { window?.Close(); done?.Invoke(score); }, UiTokens.Primary);
            close.GetComponent<Image>().color = UiTokens.Accent;
        }

        public static void Finish() { if (window != null && index >= round.Count) { var done = finished; finished = null; window.Close(); done?.Invoke(score); } }

        // ---------------------------------------------------------------- the fair's top five

        public const int TopFiveCount = 5;
        /// <summary>The player's five favourite discoveries for the fair stand (03 §3.6), saved as flags "top5:&lt;id&gt;".</summary>
        public static void TopFive(Action done)
        {
            if (window != null) return;
            var data = GameSaveManager.Instance.Data;
            var finds = Mixing.Results.Where(r => r.Sign != MixSign.Nothing && data.collection.Contains(r.ID)).ToList();
            var picked = new HashSet<string>();
            window = BenchScene.Screen("საუკეთესო ხუთეული", out _);
            PickingTopFive = true;
            window.Closed += () => { window = null; PickingTopFive = false; };
            void Render()
            {
                Ui.Clear(window.Body);
                Line("აირჩიე ხუთი საყვარელი აღმოჩენა ბაზრობის სტენდისთვის: " + picked.Count + " / " + TopFiveCount, UiTokens.Body, 44);
                var scroll = LabUI.Scroll(window.Body);
                foreach (var r in finds)
                {
                    var id = r.ID;
                    var b = LabUI.Button(scroll, r.Title, () =>
                    {
                        if (!picked.Remove(id) && picked.Count < TopFiveCount) picked.Add(id);
                        Render();
                    }, UiTokens.Secondary);
                    b.GetComponent<Image>().color = picked.Contains(id) ? UiTokens.Gold : UiTokens.Paper;
                    LabUI.Mark(b, picked.Contains(id) ? LabIcon.Star : (LabIcon?)null);
                    var t = b.GetComponentInChildren<TMP_Text>(); t.color = UiTokens.Ink; t.fontSizeMin = UiTokens.Minimum;
                }
                if (picked.Count == Mathf.Min(TopFiveCount, finds.Count) && picked.Count > 0)
                {
                    var ok = LabUI.Button(window.Body, "სტენდზე!", () =>
                    {
                        foreach (var id in picked) Missions.Set("top5:" + id);
                        Missions.Set("top_five");
                        GameSaveManager.Instance.Commit();
                        window.Close(); done?.Invoke();
                    }, UiTokens.Primary);
                    ok.GetComponent<Image>().color = UiTokens.Accent;
                }
            }
            Render();
        }
    }
}
