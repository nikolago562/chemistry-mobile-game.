using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Line = ChemistryGame.SchoolWork.Line;
using Recipe = ChemistryGame.GlassTable.Recipe;

namespace ChemistryGame
{
    /// <summary>The teacher's task board (Phase 9.5): one card from each of three lines, with what it pays and how far the line is.</summary>
    public static class SchoolBoard
    {
        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static GlassLab Lab => Data.plain;
        private static SchoolWork Work => Lab.school;
        public static string ButtonName(Line line) => "დავალება " + line;
        private static readonly string[] Titles = { "ატომების მაგიდა", "ფერადი ალი", "მოუტანე ქეთევანს" };

        public static void Open(string say = null)
        {
            if (!Work.seen) { Work.seen = true; SchoolHouse.Kept(0); say = "კეთილი იყოს შენი მობრძანება! აირჩიე, რითი დაიწყებ."; }
            var window = LabUI.Window("დავალებები", 1160, 660); var top = LabUI.Text(window.Body, say ?? "დავალება ქიმქოინებს გაძლევს, ზოგი კი ახალ რეცეპტს ხსნის.", 24, UiTokens.Ink); top.name = "დაფის სიტყვა"; top.alignment = TextAlignmentOptions.Center; top.fontStyle = FontStyles.Bold; LabUI.Size(top.gameObject, 36);
            var row = LabUI.Row(window.Body, "დავალებები", 16); row.childForceExpandWidth = true; LabUI.Size(row.gameObject, 470);
            for (int i = 0; i < 3; i++)
            {
                var line = (Line)i; int done = Work.steps[i], all = SchoolWork.Lines[i].Length; var task = Work.Now(line); bool ready = Work.Ready(line, Lab); var card = LabUI.Panel(row.transform, "ბარათი", ready ? new Color32(255, 226, 150, 255) : UiTokens.Paper); LabUI.Size(card.gameObject, 470, 0, 1); var area = card.rectTransform;
                Text(area, "<b>" + Titles[i] + "</b>\n<size=80%>" + done + " / " + all + "</size>", 198, 60, 26); if (task == null) { Text(area, "ყველაფერი გააკეთე!\nყოჩაღ!", 0, 100, 28); continue; }
                var art = Picture(line, task); GlassBench.Pin(area, "სურათი", new Vector2(0.5f, 0.5f), new Vector2(0, 116), SchoolPick.Fit(art, 100), art, 1);
                Text(area, "<b>" + task.Name + "</b>\n<size=84%>" + task.Ask + "</size>", -10, 130, 26);
                Text(area, (Progress(task) is string far ? far + "\n" : "") + (SchoolWork.Opens(line, done) is Recipe opens && opens != Recipe.None ? "<b>ხსნის რეცეპტს: " + GlassGuide.Name(opens) + "</b>\n" : "") + "<b>+" + task.Pay + " ქიმქოინი</b>", -122, 84, 22);
                var button = LabUI.Button(area, ready ? line == Line.Bring ? "მიეცი" : "ჩააბარე" : line == Line.Bring ? "ჯერ არ მაქვს" : "დავიწყოთ", () =>
                {
                    if (!ready) { if (line == Line.Bring) { top.text = "ეს შენს ლაბორატორიაში გააკეთე: " + GlassGuide.Name(task.Want) + "."; return; } window.Close(); if (line == Line.Atoms) AtomBench.Open(); else FlameBench.Open(); return; }
                    if (Work.Finish(line, Lab, ref Data.chemCoins) == null) return; Work.Worked(line, Data.saltLab.day); SchoolHouse.Kept(task.Pay); window.Close(); Open("+" + task.Pay + "!  " + task.Thanks);
                }, 72); button.name = ButtonName(line); button.GetComponent<Image>().color = ready ? UiTokens.Gold : UiTokens.LightSage; BenchScene.Ink(button, 18, 26); var r = (RectTransform)button.transform; r.anchorMin = r.anchorMax = new Vector2(0.5f, 0); r.pivot = new Vector2(0.5f, 0); r.sizeDelta = new Vector2(250, 68); r.anchoredPosition = new Vector2(0, 16);
            }
        }
        private static string Progress(SchoolWork.Task task) => task.Want != Recipe.None ? "გაქვს: " + Mathf.Min(task.Count, Lab.stock[(int)task.Want]) + " / " + task.Count : task.Colours > 0 ? "ნახული: " + Mathf.Min(task.Colours, Work.Burnt(task.Colours >= SchoolWork.Salts.Length)) + " / " + task.Colours : task.Samples > 0 ? "იცანი: " + Work.sampled + " / " + task.Samples : task.Finds > 0 ? "ნაპოვნი: " + Work.Finds + " / " + task.Finds : null;
        private static Sprite Picture(Line line, SchoolWork.Task task) => task.Want != Recipe.None ? GlassArt.Good(task.Want) : line == Line.Flames ? task.Samples > 0 ? SchoolArt.Jar(-1) : SchoolArt.Burner : SchoolArt.Ball(task.Goal == null ? AtomBoard.Atom.N : AtomBoard.Of(task.Goal[0]).Atoms[0].Kind);
        private static void Text(RectTransform area, string words, float y, float high, float most) { var text = LabUI.Text(area, words, most, UiTokens.Ink); SchoolPick.Style(text, 15, most); text.raycastTarget = false; var r = text.rectTransform; r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.sizeDelta = new Vector2(320, high); r.anchoredPosition = new Vector2(0, y); }
    }
}
