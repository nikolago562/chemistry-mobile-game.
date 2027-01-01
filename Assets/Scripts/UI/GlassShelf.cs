using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Recipe = ChemistryGame.GlassTable.Recipe;

namespace ChemistryGame
{
    /// <summary>
    /// The shelf of made things (Chapter 9.3), all in one window: three bigger orders above, everything on the shelf in the middle,
    /// and the sale box below, which is paid at night. A tap moves one thing from the shelf to the box and back.
    /// </summary>
    public static class GlassShelf
    {
        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static GlassLab Lab => Data.plain;
        public static string FillName(int slot) => "შეკვეთა " + slot;
        public static string BoxName(int place) => "ყუთი " + place;
        /// <summary>The line above, for checks.</summary>
        public static string Said { get; private set; } = "";

        public static void Open() => Open(null);
        private static void Open(string say)
        {
            var window = LabUI.Window("თარო და შეკვეთები", 1180, 700); var body = window.Body; Said = say ?? (Lab.AnyFilled ? "შეკვეთა მზადაა: გააგზავნე!" : "შეეხე ნივთს და ყუთში ჩადე: ღამით გაიყიდება.");
            var top = LabUI.Text(body, Said, 24, UiTokens.Ink); top.alignment = TextAlignmentOptions.Center; top.fontStyle = FontStyles.Bold; LabUI.Size(top.gameObject, 30);
            void Again(string words) { GameSaveManager.Instance.Commit(); window.Close(); Open(words); }

            var orders = Line(body, "შეკვეთები", 174);
            for (int i = 0; i < GlassLab.Board; i++)
            {
                int slot = i; var job = Lab.Posted(i); bool ready = Lab.CanFill(i); var card = LabUI.Button(orders, "", () => Send(slot), 174); card.name = FillName(i); LabUI.Size(card.gameObject, 174, 0, 1); card.GetComponent<Image>().color = job == null ? UiTokens.LightSage : ready ? UiTokens.Gold : UiTokens.Paper; card.interactable = job != null;
                var text = Words(card, 17, 21); if (job == null) { text.text = Lab.Served < 2 ? "აქ შეკვეთები გაჩნდება,\nროცა ხალხი გაგიცნობს." : "მალე ახალი\nშეკვეთა მოვა."; continue; }
                text.alignment = TextAlignmentOptions.Top; text.rectTransform.offsetMin = new Vector2(12, 84); text.rectTransform.offsetMax = new Vector2(-12, -10); text.text = "<b>" + Classmates.Get(job.Who).Name + ":</b> " + job.Ask;
                var area = (RectTransform)card.transform; for (int k = 0; k < job.Wants.Length; k++)
                {
                    var (what, n) = job.Wants[k]; int has = Mathf.Min(n, Lab.stock[(int)what]); var at = new Vector2(44 + k * 112, 48); GlassBench.Pin(area, "ნივთი", Vector2.zero, at, Fit(GlassArt.Good(what), 48), GlassArt.Good(what), has >= n ? 1 : 0.6f);
                    var count = Label(area, has + "/" + n, new Vector2(at.x + 50, 48), 60, 22); count.color = has >= n ? new Color32(52, 116, 74, 255) : UiTokens.Ink;
                }
                var pay = Label(area, (ready ? "გაგზავნა\n" : "") + "+" + job.Pay, Vector2.zero, 120, ready ? 21 : 26); pay.rectTransform.anchorMin = pay.rectTransform.anchorMax = new Vector2(1, 0); pay.rectTransform.anchoredPosition = new Vector2(-62, 48);
            }

            for (int row = 0; row < 2; row++)
            {
                var line = Line(body, "ნივთები", 100); for (int k = 1; k <= Order.Length / 2; k++)
                {
                    var what = Order[row * Order.Length / 2 + k - 1]; int has = Lab.stock[(int)what]; bool known = Lab.Knows(what); var cell = LabUI.Button(line, "", () => Put(what), 100); cell.name = GlassGuide.Name(what); LabUI.Size(cell.gameObject, 100, 0, 1); cell.GetComponent<Image>().color = has > 0 ? UiTokens.Paper : new Color32(226, 216, 196, 255);
                    var text = Words(cell, 14, 19); text.alignment = TextAlignmentOptions.Bottom; text.rectTransform.offsetMin = new Vector2(6, 8); text.rectTransform.offsetMax = new Vector2(-6, -60); text.text = known ? GlassGuide.Name(what) : "?"; var area = (RectTransform)cell.transform; if (!known) continue;
                    GlassBench.Pin(area, "ნივთი", new Vector2(0.5f, 1), new Vector2(-30, -34), Fit(GlassArt.Good(what), 44), GlassArt.Good(what), has > 0 ? 1 : 0.4f); var count = Label(area, "×" + has + "\n<size=80%>+" + Lab.Value(what) + "</size>", Vector2.zero, 72, 22); count.rectTransform.anchorMin = count.rectTransform.anchorMax = new Vector2(0.5f, 1); count.rectTransform.anchoredPosition = new Vector2(28, -34);
                }
            }

            var chest = LabUI.Panel(body, "ყუთი", new Color32(196, 144, 92, 255)); LabUI.Size(chest.gameObject, 76); var crate = chest.rectTransform; GlassBench.Pin(crate, "ყუთი", new Vector2(0, 0.5f), new Vector2(54, 0), Fit(GlassArt.SaleBox, 76), GlassArt.SaleBox, 1);
            int place = 0; float step = Mathf.Min(86, 780f / Lab.BoxHolds), wide = Mathf.Min(66, step - 6);
            void Slot(Recipe what)
            {
                var one = LabUI.Button(crate, "", () => Back(what), 66); one.name = BoxName(place); one.interactable = what != Recipe.None; one.GetComponent<Image>().color = what == Recipe.None ? new Color32(164, 112, 70, 255) : UiTokens.Paper; var r = (RectTransform)one.transform; r.anchorMin = r.anchorMax = new Vector2(0, 0.5f); r.pivot = new Vector2(0.5f, 0.5f); r.sizeDelta = new Vector2(wide, 66); r.anchoredPosition = new Vector2(146 + place++ * step, 0);
                if (what != Recipe.None) GlassBench.Pin(r, "ნივთი", new Vector2(0.5f, 0.5f), Vector2.zero, Fit(GlassArt.Good(what), 46), GlassArt.Good(what), 1);
            }
            for (int k = 1; k < Lab.box.Length; k++) for (int n = 0; n < Lab.box[k]; n++) Slot((Recipe)k); while (place < Lab.BoxHolds) Slot(Recipe.None);
            var sum = Label(crate, Lab.BoxPay > 0 ? "ღამით: +" + Lab.BoxPay : "ყუთი ცარიელია", Vector2.zero, 210, 24); sum.rectTransform.anchorMin = sum.rectTransform.anchorMax = new Vector2(1, 0.5f); sum.rectTransform.anchoredPosition = new Vector2(-116, 0);

            void Send(int slot)
            {
                if (!Lab.CanFill(slot)) { var job = Lab.Posted(slot); foreach (var (what, n) in job.Wants) if (Lab.stock[(int)what] < n) { Say("გაკლია: " + GlassGuide.Name(what) + " ×" + (n - Lab.stock[(int)what])); return; } return; }
                var done = Lab.Fill(slot, ref Data.chemCoins); AudioManager.Instance?.Coin(); if (!Data.effectsOff) AmbientAudio.Instance?.Sparkle(); LabGame.Instance.HUD?.Refresh(); Again("+" + done.Pay + "!  " + Classmates.Get(done.Who).Name + ": " + done.Thanks);
            }
            void Put(Recipe what)
            {
                if (Lab.stock[(int)what] <= 0) { Say(Lab.Knows(what) ? GlassGuide.Name(what) + " თაროზე არ არის." : "ეს რეცეპტი ჯერ არ იცი."); return; } if (!Lab.ToBox(what)) { Say(Lab.Price(GlassLab.Upgrade.Box) == 0 ? "ყუთი სავსეა. ღამით დაიცლება." : "ყუთი სავსეა. კატალოგში უფრო დიდია!"); return; }
                Sound(1.1f); Again(GlassGuide.Name(what) + " ყუთშია. ღამით გაიყიდება: +" + Lab.Value(what) + ".");
            }
            void Back(Recipe what) { if (!Lab.FromBox(what)) return; Sound(0.9f); Again(GlassGuide.Name(what) + " ისევ თაროზეა."); }
            void Say(string words) => top.text = Said = words;
        }

        private static readonly Recipe[] Order = { Recipe.PureWater, Recipe.Crystals, Recipe.Gas, Recipe.Fizz, Recipe.Purple, Recipe.Pink, Recipe.Blue, Recipe.White, Recipe.Vitriol, Recipe.Tower, Recipe.Metal, Recipe.Cell, Recipe.Key, Recipe.Hydrogen, Recipe.Oxygen, Recipe.HotIce, Recipe.Soap, Recipe.Bubbles, Recipe.Bomb, Recipe.Stick };
        private static void Sound(float pitch) { if (!Data.effectsOff) AmbientAudio.Instance?.SetDown(pitch); }
        private static Transform Line(RectTransform body, string name, float high) { var row = LabUI.Row(body, name, 10); row.childForceExpandWidth = true; LabUI.Size(row.gameObject, high); return row.transform; }
        private static Vector2 Fit(Sprite sprite, float most) => sprite.rect.size * (most / Mathf.Max(sprite.rect.width, sprite.rect.height));
        private static TMP_Text Words(Button button, float least, float most) { var text = button.GetComponentInChildren<TMP_Text>(); text.color = UiTokens.Ink; text.richText = true; text.alignment = TextAlignmentOptions.Center; text.textWrappingMode = TextWrappingModes.Normal; text.enableAutoSizing = true; text.fontSizeMin = least; text.fontSizeMax = most; text.lineSpacing = -10; return text; }
        private static TMP_Text Label(RectTransform area, string words, Vector2 at, float wide, float size) { var text = SaltBench.Label(words, Vector2.zero, size, area); text.color = UiTokens.Ink; text.fontStyle = FontStyles.Bold; text.richText = true; text.raycastTarget = false; text.rectTransform.sizeDelta = new Vector2(wide, 60); text.rectTransform.anchorMin = text.rectTransform.anchorMax = Vector2.zero; text.rectTransform.anchoredPosition = at; return text; }
    }
}
