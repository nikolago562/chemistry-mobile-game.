using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Recipe = ChemistryGame.GlassTable.Recipe;

namespace ChemistryGame
{
    /// <summary>Only the circle inside a part can be touched, not its corners.</summary>
    public sealed class RoundTouch : MonoBehaviour, ICanvasRaycastFilter
    {
        public bool IsRaycastLocationValid(Vector2 at, Camera eye) { var r = (RectTransform)transform; return RectTransformUtility.ScreenPointToLocalPointInRectangle(r, at, eye, out var local) && (local - r.rect.center).sqrMagnitude <= r.rect.width * r.rect.width / 4; }
    }

    /// <summary>A question with two or three big pictures or words to choose from, and the showcase's window (Phase 9.5).</summary>
    public static class SchoolPick
    {
        public sealed class One { public string Name, Note; public Sprite Art; public Action Act; }
        public static string PlaceName(int place) => "ადგილი " + place;

        public static LabWindow Open(string title, string words, params One[] choices)
        {
            var window = LabUI.Window(title, 900, choices[0].Art != null ? 480 : 420); Words(window.Body, words, 80, 26);
            var row = LabUI.Row(window.Body, "არჩევანი", 16); row.childForceExpandWidth = true; float high = choices[0].Art != null ? 220 : 140; LabUI.Size(row.gameObject, high);
            foreach (var choice in choices)
            {
                var one = choice; var card = LabUI.Button(row.transform, "", () => { window.Close(); one.Act(); }, high); card.name = one.Name; LabUI.Size(card.gameObject, high, 0, 1); card.GetComponent<Image>().color = UiTokens.Paper; var text = card.GetComponentInChildren<TMP_Text>(); Style(text, 18, 28); text.text = "<b>" + one.Name + "</b>" + (one.Note != null ? "\n<size=80%>" + one.Note + "</size>" : "");
                if (one.Art == null) continue; text.alignment = TextAlignmentOptions.Bottom; text.rectTransform.offsetMin = new Vector2(8, 14); text.rectTransform.offsetMax = new Vector2(-8, -128); GlassBench.Pin((RectTransform)card.transform, "სურათი", new Vector2(0.5f, 1), new Vector2(0, -74), Fit(one.Art, 108), one.Art, 1);
            }
            return window;
        }

        /// <param name="act">A place and what goes there; none takes back what stands there.</param>
        public static void Case(SchoolWork work, GlassLab lab, string say, Action<int, Recipe> act)
        {
            var window = LabUI.Window("ჩემი ვიტრინა", 1080, 640); Words(window.Body, say ?? (work.Tips > 0 ? "ყოველ დილით მნახველები " + work.Tips + " ქიმქოინს ტოვებენ. სხვადასხვა ნივთი უფრო მოსწონთ!" : "აირჩიე ნივთი: ის აქ დადგება და ყოველ დილით ქიმქოინებს მოგიტანს."), 60, 24);
            var row = LabUI.Row(window.Body, "ვიტრინა", 16); row.childForceExpandWidth = true; LabUI.Size(row.gameObject, 190);
            for (int i = 0; i < SchoolWork.Places; i++)
            {
                int place = i; var what = (Recipe)work.shown[i]; var card = LabUI.Button(row.transform, "", () => { if (what == Recipe.None) return; window.Close(); act(place, Recipe.None); }, 190); card.name = PlaceName(i); LabUI.Size(card.gameObject, 190, 0, 1); card.GetComponent<Image>().color = what == Recipe.None ? new Color32(168, 178, 174, 255) : UiTokens.Paper;
                var text = card.GetComponentInChildren<TMP_Text>(); Style(text, 16, 24); if (what == Recipe.None) { text.text = "თავისუფალია"; continue; }
                text.alignment = TextAlignmentOptions.Bottom; text.rectTransform.offsetMin = new Vector2(8, 12); text.rectTransform.offsetMax = new Vector2(-8, -116); text.text = "<b>" + GlassGuide.Name(what) + "</b>\n<size=80%>დაბრუნება</size>"; GlassBench.Pin((RectTransform)card.transform, "ნივთი", new Vector2(0.5f, 1), new Vector2(0, -66), Fit(GlassArt.Good(what), 92), GlassArt.Good(what), 1);
            }
            int free = Array.IndexOf(work.shown, 0), n = 0; HorizontalLayoutGroup line = null; for (int k = 1; k < lab.stock.Length; k++)
            {
                if (lab.stock[k] <= 0) continue; if (n++ % 8 == 0) { line = LabUI.Row(window.Body, "თარო", 10); line.childForceExpandWidth = false; LabUI.Size(line.gameObject, 104); } var what = (Recipe)k; var cell = LabUI.Button(line.transform, "", () => { if (free < 0) return; window.Close(); act(free, what); }, 104); cell.name = GlassGuide.Name(what); LabUI.Size(cell.gameObject, 104, 116, 0); cell.interactable = free >= 0; cell.GetComponent<Image>().color = Array.IndexOf(work.shown, k) >= 0 ? new Color32(226, 216, 196, 255) : UiTokens.Paper;
                var text = cell.GetComponentInChildren<TMP_Text>(); Style(text, 13, 18); text.alignment = TextAlignmentOptions.Bottom; text.rectTransform.offsetMin = new Vector2(4, 6); text.rectTransform.offsetMax = new Vector2(-4, -58); text.text = GlassGuide.Name(what) + " ×" + lab.stock[k]; GlassBench.Pin((RectTransform)cell.transform, "ნივთი", new Vector2(0.5f, 1), new Vector2(0, -33), Fit(GlassArt.Good(what), 48), GlassArt.Good(what), 1);
            }
            if (n == 0) Words(window.Body, "თაროზე ჯერ არაფერია. შენს ლაბორატორიაში რამე გააკეთე!", 60, 24);
        }

        private static void Words(RectTransform body, string words, float high, float size) { var text = LabUI.Text(body, words, size, UiTokens.Ink); text.name = "სიტყვები"; text.alignment = TextAlignmentOptions.Center; text.fontStyle = FontStyles.Bold; text.richText = true; text.enableAutoSizing = true; text.fontSizeMin = 18; text.fontSizeMax = size; LabUI.Size(text.gameObject, high); }
        internal static void Style(TMP_Text text, float least, float most) { text.color = UiTokens.Ink; text.richText = true; text.alignment = TextAlignmentOptions.Center; text.textWrappingMode = TextWrappingModes.Normal; text.enableAutoSizing = true; text.fontSizeMin = least; text.fontSizeMax = most; text.lineSpacing = -8; }
        internal static Vector2 Fit(Sprite sprite, float most) => sprite.rect.size * (most / Mathf.Max(sprite.rect.width, sprite.rect.height));
    }
}
