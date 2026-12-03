using System;
using TMPro;
using UnityEngine;

namespace ChemistryGame
{
    public sealed class LabBoardUI : MonoBehaviour
    {
        private LabGame game;
        private LabWindow quests;
        public void Initialize(LabGame lab) => game = lab;
        public void OpenQuests()
        {
            if (quests != null) { LabUI.BringToFront(quests); return; }
            quests = LabUI.Window("დღის აღმოჩენები", 940, 610);
            quests.Closed = () => quests = null;
            var save = GameSaveManager.Instance;
            var status = LabUI.Row(quests.Body, "დღის პროგრესი");
            LabUI.Size(LabUI.Text(status.transform, "დღეს ამოხსნილია " + save.Data.dailyQuizzesSolved + " დავალება", 21).gameObject, 34, -1, 1);
            LabUI.Pill(status.transform, "განახლება • 00:00 UTC", LabUI.Mint, 240);
            var content = LabUI.Scroll(quests.Body);
            int[] goals = { 3, 5, 10 }, rewards = { 10, 20, 40 };
            for (int i = 0; i < goals.Length; i++)
            {
                int goal = goals[i], reward = rewards[i];
                var card = LabUI.Card(content, "დღის გამოწვევა", LabUI.Soft, 18);
                var row = LabUI.Row(card.transform, "დავალება");
                var icon = LabUI.Icon(row.transform, LabIcon.Quest, i == 0 ? LabUI.Mint : i == 1 ? LabUI.Green : LabUI.Coral);
                LabUI.Size(icon.gameObject, 48, 48);
                var text = LabUI.Text(row.transform, "ამოხსენი " + goal + " დავალება\n<size=18><color=#6F7796>ჯილდო • " + reward + " ქიმქოინი</color></size>", 22);
                LabUI.Size(text.gameObject, 65, -1, 1);
                bool claimed = save.Data.claimedDailyQuests.Contains(goal.ToString());
                var button = LabUI.Button(row.transform, claimed ? "მიღებულია" : "ჯილდოს მიღება", () =>
                {
                    if (!save.ClaimQuest(goal, reward)) return;
                    AudioManager.Instance?.Coin();
                    quests.Close();
                    OpenQuests();
                });
                LabUI.Size(button.gameObject, 46, 175, 0);
                button.interactable = !claimed && save.Data.dailyQuizzesSolved >= goal;
                LabUI.Progress(card.transform, save.Data.dailyQuizzesSolved / (float)goal, LabUI.Mint);
            }
        }
    }
}
