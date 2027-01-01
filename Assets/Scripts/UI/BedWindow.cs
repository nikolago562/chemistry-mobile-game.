using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Recipe = ChemistryGame.GlassTable.Recipe;

namespace ChemistryGame
{
    /// <summary>
    /// Phase 9.6: going to bed in the compact game. One thing made today goes under the pillow and becomes the dream; the sale box is paid
    /// overnight, and the morning says by whom. Nobody is ever sent to bed.
    /// </summary>
    public static class BedWindow
    {
        /// <summary>What the night brought, for the morning's card.</summary>
        public sealed class Report { public int[] Sold; public int Coins, Ready, Orders; public Recipe Dreamt; public bool First; public int Day; }
        public static Report Last { get; private set; }
        /// <summary>What lies under the pillow in the open window.</summary>
        public static Recipe Chosen { get; private set; }
        public static string SeenName(Recipe recipe) => "სიზმარი: " + GlassGuide.Name(recipe);
        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static GlassLab Lab => Data.plain;
        private static SaltLabRoom Room => Object.FindAnyObjectByType<SaltLabRoom>();

        /// <summary>The sale box is emptied by evening people: whoever goes to bed at noon finds it as it was.</summary>
        public static bool Evening => LabAtmosphere.Night || SchoolCalendar.Part == DayPart.Evening;
        public static void Open() { Chosen = Lab.Pillow; Show(); }

        private static void Show()
        {
            var window = LabUI.Window("ძილის წინ • დღე " + Data.saltLab.day, 1100, 632); var body = window.Body; body.GetComponent<VerticalLayoutGroup>().spacing = 10;
            string box = Lab.BoxPay > 0 && !Evening ? "ჯერ დღეა: ყუთთან მყიდველები მხოლოდ საღამოს მოდიან." : Lab.BoxPay > 0 ? "ყუთში " + Lab.Boxed + " ნივთია. ღამით: <b>+" + Lab.BoxPay + "</b>" : "გასაყიდი ყუთი ცარიელია."; if (Lab.Drying) box += "   ჯამში წყალი ნელა შრება: დილით დიდი კრისტალი დაგხვდება!";
            Words(body, box, 34, 22, false);
            Words(body, Lab.AnyToday ? "რა დავდოთ ბალიშის ქვეშ? ის დაგესიზმრება!" : Lab.Memory(0) != Recipe.None ? "დღეს სხვა საქმეები გქონდა. ძველი ცდა დაგესიზმრება!" : "ეს ღამე მშვიდი იქნება.", 36, 27, true);
            var row = LabUI.Row(body, "ბალიშის ქვეშ", 12); row.childForceExpandWidth = false; row.childAlignment = TextAnchor.MiddleCenter; LabUI.Size(row.gameObject, 150);
            var today = new List<Recipe>(); for (var one = Recipe.Crystals; one <= GlassTable.Last; one++) if (Lab.Today(one) > 0) today.Add(one); today.Sort((a, b) => Lab.dreamt[(int)a] != Lab.dreamt[(int)b] ? Lab.dreamt[(int)a] ? 1 : -1 : GlassLab.Worth(b) - GlassLab.Worth(a)); if (today.Count > 7) today.RemoveRange(7, today.Count - 7);
            if (today.Count == 0) Art(row.transform, DreamArt.FloatingBed(Data.skinTone, Data.hairColor), 230, 148);
            foreach (var what in today)
            {
                var one = what; bool on = one == Chosen, fresh = !Lab.dreamt[(int)one]; var cell = LabUI.Button(row.transform, "", () => { Chosen = one; if (!Data.effectsOff) AmbientAudio.Instance?.Drop(1.2f); window.Close(); Show(); }, 150); cell.name = GlassGuide.Name(one); LabUI.Size(cell.gameObject, 150, 134, 0); cell.GetComponent<Image>().color = on ? UiTokens.Gold : UiTokens.Paper;
                var text = cell.GetComponentInChildren<TMP_Text>(); SchoolPick.Style(text, 15, 20); text.alignment = TextAlignmentOptions.Bottom; text.rectTransform.offsetMin = new Vector2(6, 10); text.rectTransform.offsetMax = new Vector2(-6, -84); text.text = GlassGuide.Name(one); var area = (RectTransform)cell.transform; GlassBench.Pin(area, "ნივთი", new Vector2(0.5f, 1), new Vector2(0, -52), SchoolPick.Fit(GlassArt.Good(one), 64), GlassArt.Good(one), 1);
                if (fresh) GlassBench.Pin(area, "ახალი", Vector2.one, new Vector2(-22, -22), new Vector2(33, 33), GlassArt.Star(true), 1);
            }
            Words(body, "ნანახი სიზმრები: " + Lab.Dreams + " / " + (int)GlassTable.Last + (Lab.Dreams > 0 ? "   შეეხე და ისევ ნახე" : ""), 30, 20, false);
            var seen = LabUI.Row(body, "ნანახი", 5); seen.childForceExpandWidth = true; LabUI.Size(seen.gameObject, 88);
            for (var one = Recipe.Crystals; one <= GlassTable.Last; one++)
            {
                var what = one; bool had = Lab.dreamt[(int)one]; var cell = LabUI.Button(seen.transform, "", () => { window.Close(); Room.StartCoroutine(Again(what)); }, 88); cell.name = SeenName(one); LabUI.Size(cell.gameObject, 88, 0, 1); cell.interactable = had; cell.GetComponent<Image>().color = had ? new Color32(92, 88, 150, 255) : new Color32(214, 204, 186, 255); cell.GetComponentInChildren<TMP_Text>().text = "";
                if (had) GlassBench.Pin((RectTransform)cell.transform, "ნივთი", new Vector2(0.5f, 0.5f), Vector2.zero, SchoolPick.Fit(GlassArt.Good(one), 44), GlassArt.Good(one), 1);
            }
            var end = LabUI.Row(body, "ღილაკები", 16); end.childForceExpandWidth = true; LabUI.Size(end.gameObject, 84);
            var no = LabUI.Button(end.transform, "ჯერ არა", window.Close, 84); LabUI.Size(no.gameObject, 84, 0, 1); no.GetComponent<Image>().color = UiTokens.LightSage; BenchScene.Ink(no, 20, 28);
            var yes = LabUI.Button(end.transform, "ძილი", () => Room.Sleep(Chosen), 84); LabUI.Size(yes.gameObject, 84, 0, 2); yes.GetComponent<Image>().color = new Color32(92, 88, 150, 255); BenchScene.Ink(yes, 22, 30, Color.white);
        }

        private static void Words(RectTransform body, string words, float high, float size, bool bold) { var text = LabUI.Text(body, words, size, UiTokens.Ink); text.name = "სიტყვები"; text.richText = true; text.alignment = TextAlignmentOptions.Center; if (bold) text.fontStyle = FontStyles.Bold; text.enableAutoSizing = true; text.fontSizeMin = 16; text.fontSizeMax = size; LabUI.Size(text.gameObject, high); }
        private static Image Art(Transform parent, Sprite sprite, float wide, float high) { var image = LabUI.Panel(parent, "სურათი", Color.white); image.sprite = sprite; image.type = Image.Type.Simple; image.preserveAspect = true; image.raycastTarget = false; LabUI.Size(image.gameObject, high, wide, 0); return image; }

        // ------------------------------------------------------------ the night

        /// <summary>One dream and back, without a night.</summary>
        private static IEnumerator Again(Recipe recipe) { yield return ScreenFade.To(1); yield return Watch(recipe, Random.Range(0, 999)); yield return ScreenFade.To(0); }

        /// <summary>From the dark into a dream and back into the dark.</summary>
        private static IEnumerator Watch(Recipe recipe, int seed)
        {
            var dream = DreamScreen.Open(recipe, seed); yield return ScreenFade.To(0); while (dream != null && !dream.Finished) yield return null; yield return ScreenFade.To(1); if (dream != null) dream.Window.Close();
        }

        /// <summary>The whole night is in the save before the dream begins, so leaving the game in a dream loses nothing.</summary>
        public static IEnumerator Night(LabGame game, Recipe pillow)
        {
            yield return ScreenFade.To(1); for (int i = 0; i < 6 && LabUI.AnyOpen; i++) LabUI.CloseTop();
            bool evening = Evening; var report = new Report { Sold = evening ? (int[])Lab.box.Clone() : new int[Lab.box.Length], Dreamt = Lab.Today(pillow) > 0 ? pillow : Lab.AnyToday ? Recipe.None : Lab.Memory(Data.saltLab.day) }; bool rested = !Lab.AnyToday; int ready = Lab.Ready; Data.saltLab.Sleep(); Data.saltLab.wing.Ship(); report.Coins = Lab.Sleep(evening); Data.chemCoins += report.Coins; report.First = !rested && Lab.Dreamed(report.Dreamt); report.Ready = Lab.Ready - ready; report.Day = Data.saltLab.day;
            for (int i = 0; i < GlassLab.Board; i++) if (Lab.Posted(i) != null) report.Orders++; Last = report;
            // Wherever the player fell asleep, the morning begins in bed.
            if (!Bedroom.Inside) game.Areas.Move(Bedroom.Area); var body = game.player.GetComponent<Rigidbody2D>(); body.linearVelocity = Vector2.zero; body.position = Bedroom.Root.TransformPoint(Bedroom.BedUse + new Vector2(0, -0.5f)); game.player.StopWalk();
            GameSaveManager.Instance.Commit(); SchoolCalendar.Refresh(); LabAtmosphere.Instance?.Apply(true);
            if (report.Dreamt != Recipe.None) yield return Watch(report.Dreamt, report.Day); else yield return new WaitForSecondsRealtime(0.5f);
            game.HUD.Refresh(); Morning(report); yield return ScreenFade.To(0);
        }

        // ------------------------------------------------------------ the morning

        public static LabWindow Morning(Report report)
        {
            var kinds = new List<Recipe>(); for (int i = 1; i < report.Sold.Length; i++) if (report.Sold[i] > 0) kinds.Add((Recipe)i); kinds.Sort((a, b) => GlassLab.Worth(b) - GlassLab.Worth(a)); int buyers = Mathf.Min(3, kinds.Count);
            var thanks = Lab.lately.Count > 0 ? GlassLab.Orders[Lab.lately[report.Day % Lab.lately.Count] - 1] : null;
            bool dream = report.Dreamt != Recipe.None; if (buyers > 2 && dream) thanks = null; float high = 88 + 48 + 96 + 36 + (buyers > 0 ? 62 + buyers * 62 + 20 : 0) + (dream ? 112 : 0) + (thanks != null ? 78 : 0) + 4; var window = LabUI.Window("დილა მშვიდობისა! დღე " + report.Day, 900, Mathf.Clamp(high, 272, 690)); var body = window.Body; body.GetComponent<VerticalLayoutGroup>().spacing = high > 690 ? 4 : 10;
            void Strip(Sprite art, string words, Color color, float tall, string end = null)
            {
                var card = LabUI.Panel(body, "ამბავი", color); LabUI.Size(card.gameObject, tall); var area = card.rectTransform; GlassBench.Pin(area, "სურათი", new Vector2(0, 0.5f), new Vector2(54, 0), SchoolPick.Fit(art, tall - 14), art, 1); var text = LabUI.Text(area, words, 23, UiTokens.Ink); SchoolPick.Style(text, 16, 23); text.alignment = TextAlignmentOptions.MidlineLeft; LabUI.Fill(text.rectTransform); text.rectTransform.offsetMin = new Vector2(112, 4); text.rectTransform.offsetMax = new Vector2(end != null ? -120 : -18, -4);
                if (end == null) return; var sum = LabUI.Text(area, end, 27, UiTokens.Ink); SchoolPick.Style(sum, 18, 27); sum.fontStyle = FontStyles.Bold; sum.alignment = TextAlignmentOptions.MidlineRight; LabUI.Fill(sum.rectTransform); sum.rectTransform.offsetMax = new Vector2(-20, 0);
            }
            if (buyers > 0)
            {
                Words(body, "ღამით ყუთთან სტუმრები იყვნენ:", 30, 23, true);
                for (int i = 0; i < buyers; i++) { int n = report.Sold[(int)kinds[i]]; Strip(GlassArt.Good(kinds[i]), Dream.Buyer(kinds[i]), new Color32(250, 240, 214, 255), 56, "×" + n + "  +" + n * Lab.Value(kinds[i])); }
                Words(body, "<b>სულ: +" + report.Coins + " ქიმქოინი</b>" + (kinds.Count > buyers ? " (კიდევ " + (kinds.Count - buyers) + " სახის ნივთი გაიყიდა)" : ""), 34, 25, false); AudioManager.Instance?.Coin();
            }
            if (dream) Strip(GlassArt.Good(report.Dreamt), (report.First ? "<b>ახალი სიზმარი!</b> " + Lab.Dreams + " / " + (int)GlassTable.Last + "\nახლა უკეთ იცი: " + GlassGuide.Name(report.Dreamt) + ". ვარსკვლავიც აენთო საწოლის თავზე." : "<b>ნაცნობი სიზმარი.</b>\n" + Dream.Words(report.Dreamt)), new Color32(206, 200, 234, 255), 92);
            if (thanks != null) Strip(GlassArt.Good(thanks.Want), "<b>" + Classmates.Get(thanks.Who).Name + ":</b> " + GlassLab.After(thanks), UiTokens.LightSage, 68);
            var more = new List<string>(); if (report.Ready > 0) more.Add("ჯამში რაღაც გაიზარდა: მაგიდასთან ნახე!"); if (report.Orders > 0) more.Add("დაფაზე " + report.Orders + " შეკვეთაა."); if (more.Count == 0) more.Add("ახალი დღე, ახალი ცდები!"); Words(body, string.Join("   ", more), 32, 22, false);
            var go = LabUI.Button(body, "ავდგეთ!", window.Close, 84); BenchScene.Ink(go, 22, 30); go.GetComponent<Image>().color = UiTokens.Gold; LabUI.Size(go.gameObject, 84); window.StartCoroutine(Awake(go)); return window;
        }
        /// <summary>A tap that was still meant for the dream does not close the morning unread.</summary>
        private static IEnumerator Awake(Button go) { go.interactable = false; yield return new WaitForSecondsRealtime(1); if (go != null) go.interactable = true; }
    }
}
