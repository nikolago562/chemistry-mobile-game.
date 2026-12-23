using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// The redesign's collection (05 §5.11): a full-screen page with one tab per kind of find, 160 px tiles on the left and the
    /// chosen find on the right. The old book stays as the "album" for photos, samples, awards and materials.
    /// </summary>
    public static class CollectionScreen
    {
        private sealed class Entry
        {
            public string ID, Name, Formula, Why, Hint;
            public Color Color;
            public bool Own, Tried;
            public bool Owned => Tried || LabProgress.Owns(ID);
        }

        private static IEnumerable<Entry> Finds(params Kit[] kits) => kits.SelectMany(k => k.Finds.Select(f => new Entry
            { ID = k.Key(f), Name = f.Title, Formula = f.Formula, Why = f.Why, Color = f.Color, Own = f.Own, Hint = (f.Own ? "საკუთარი მაგიდა სჭირდება: " : "სცადე: ") + k.Title }));

        /// <summary>Tab id, its name, the teacher's topic behind „ახსნა" (null for none) and its finds.</summary>
        private static readonly (string id, string name, string topic, System.Func<IEnumerable<Entry>> all)[] Tabs =
        {
            ("reactions", "რეაქციები", "ქიმიური რეაქცია", () => Mixing.Results.Where(r => r.Sign != MixSign.Nothing).Select(r => new Entry
                { ID = r.ID, Name = r.Title, Formula = r.Equation, Why = r.Why, Color = r.Color, Hint = Mixing.Get(r.A).Name + " + ???" })),
            ("quiet", "წყნარი წყვილები", null, () => Mixing.Results.Where(r => r.Sign == MixSign.Nothing).Select(r => new Entry
                { ID = r.ID, Name = r.Title, Formula = "", Why = r.Why, Color = r.Color, Hint = Mixing.Get(r.A).Name + " + ???" })
                .Concat(GameSaveManager.Instance.Data.nothingTried.Select(Quiet).Where(e => e != null))),
            ("elements", "ელემენტები", "რა არის ატომი?", () => Finds(Kits.Atoms)),
            ("molecules", "მოლეკულები", "მოლეკულა და ფორმულა", () => Finds(Kits.Molecules)),
            ("colours", "ფერები", "მჟავები და ფუძეები", () => Finds(Kits.Potions, LabKits.Paper)),
            ("crystals", "კრისტალები", null, () => Finds(Kits.Solutions)),
            ("flames", "ალები", null, () => Finds(LabKits.Analysis, LabKits.Spectro)),
            ("minerals", "მინერალები", null, () => LabProgress.Items(CollectionKind.Mineral).Select(m => new Entry
                { ID = m.ID, Name = m.Name, Formula = "", Why = m.Description, Color = m.Color, Hint = "ჯერ არ გიპოვია" })),
        };

        /// <summary>A pair the player tried that only stands there; saved as "mix:a+b".</summary>
        private static Entry Quiet(string key)
        {
            var pair = key.Substring(4).Split('+'); Reagent a = Mixing.Get(pair[0]), b = pair.Length == 2 ? Mixing.Get(pair[1]) : null;
            return a == null || b == null ? null : new Entry { ID = key, Name = a.Name + " + " + b.Name, Formula = "", Why = Mixing.NoReaction(a, b), Color = Color.Lerp(a.Color, b.Color, 0.5f), Tried = true };
        }

        /// <summary>The tab a kit's finds live in, or null when it has none (then the bench keeps its own book).</summary>
        public static string TabOf(Kit kit) =>
            kit == Kits.Atoms ? "elements" : kit == Kits.Molecules ? "molecules" : kit == Kits.Potions || kit == LabKits.Paper ? "colours"
            : kit == Kits.Solutions ? "crystals" : kit == LabKits.Analysis || kit == LabKits.Spectro ? "flames" : null;

        /// <param name="start">The tab to open; null for the first with a find.</param>
        /// <param name="mine">Only what the player has found (the lab shelf).</param>
        public static void Open(string start = null, bool mine = false)
        {
            var window = BenchScene.Screen("კოლექცია", out var bar);
            window.Card.GetComponent<Image>().color = UiTokens.Enamel;
            // Photos, samples, badges and materials still live in the old book.
            if (!ConnectedLab.Active)
            {
            var album = LabUI.Secondary(bar, "ალბომი", () => { window.Close(); LabGame.Instance.Collection.Toggle(); }, UiTokens.Secondary);
            LabUI.Size(album.gameObject, UiTokens.Secondary, 160, 0);
            }
            var page = LabUI.Column(window.Body, "გვერდი", 10);
            LabUI.FlexibleHeight(page.gameObject);
            var open = Tabs.Where(t => t.id == start || t.all().Any(e => e.Owned)).ToArray();
            if (open.Length == 0)
            {
                LabUI.Text(page.transform, "ჯერ ცარიელია — აღმოაჩინე პირველი რეაქცია!", UiTokens.Body, UiTokens.Ink).alignment = TextAlignmentOptions.Center;
                return;
            }
            string tab = start ?? open[0].id;
            Entry shown = null;
            Render();

            void Render()
            {
                Ui.Clear(page.transform);
                var tabs = LabUI.Row(page.transform, "ჩანართები", 8);
                LabUI.Size(tabs.gameObject, UiTokens.Secondary);
                foreach (var t in open)
                {
                    var id = t.id;
                    var button = LabUI.Button(tabs.transform, t.name, () => { tab = id; shown = null; Render(); }, UiTokens.Secondary);
                    button.GetComponent<Image>().color = id == tab ? UiTokens.Brass : UiTokens.LightSage; LabUI.Pick(button, id == tab);
                    BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label);
                }
                var current = Tabs.First(t => t.id == tab);
                var entries = current.all().Where(e => !mine || e.Owned).ToList();
                var picked = shown ?? entries.FirstOrDefault(e => e.Owned) ?? entries.FirstOrDefault();
                var split = LabUI.Row(page.transform, "კოლექცია", 16);
                split.childForceExpandHeight = true;
                LabUI.FlexibleHeight(split.gameObject);
                var left = LabUI.Column(split.transform, "ბადე", 0);
                LabUI.Size(left.gameObject, 0, -1, 1);
                var grid = LabUI.Object(LabUI.Scroll(left.transform), "ფილები", typeof(GridLayoutGroup)).GetComponent<GridLayoutGroup>();
                grid.cellSize = new Vector2(160, 160); grid.spacing = new Vector2(10, 10);
                grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount = 4;
                foreach (var entry in entries)
                {
                    var e = entry;
                    var tile = LabUI.Button(grid.transform, e.Owned ? e.Name : "???", () => { shown = e; Render(); }, 160);
                    tile.GetComponent<Image>().color = picked != null && picked.ID == e.ID ? UiTokens.Brass : e.Owned ? UiTokens.Paper : LabUI.Soft;
                    Picture(tile.transform, e, 72).anchoredPosition = new Vector2(0, 30);
                    var label = tile.GetComponentInChildren<TMP_Text>();
                    label.color = UiTokens.Ink; label.alignment = TextAlignmentOptions.Bottom; label.overflowMode = TextOverflowModes.Ellipsis;
                    label.rectTransform.offsetMax = new Vector2(-8, -92);
                }
                var card = LabUI.Card(split.transform, "აღმოჩენა", UiTokens.LightSage, 18);
                LabUI.Size(card.gameObject, 0, 460, 0);
                if (picked != null) Detail(card.transform, picked, current.topic);
            }

            void Detail(Transform card, Entry e, string topic)
            {
                var frame = LabUI.Object(card, "სურათი");
                LabUI.Size(frame, 130);
                Picture(frame.transform, e, 120);
                Line(card, e.Owned ? e.Name : "???", UiTokens.Title, true);
                if (e.Own) Line(card, "<b>საკუთარი</b>", UiTokens.Label, false);
                if (!e.Owned) { Line(card, e.Hint, UiTokens.Body, false); return; }
                if (!string.IsNullOrEmpty(e.Formula)) Line(card, e.Formula, UiTokens.Body, false);
                Line(card, e.Why, UiTokens.Label, false);
                var pages = topic == null ? null : TeacherDialogueUI.TopicPages(topic);
                if (pages != null) Choice(card, "ახსნა", () => CompletionCard.Show(topic, string.Join("\n", pages), "გასაგებია", null));
                if (!string.IsNullOrEmpty(e.Formula) && e.Formula.Contains("→"))
                {
                    var replay = Choice(card, "ხელახლა ნახვა", () => LabGame.Instance.StartCoroutine(ChemFx.Reaction(window.Card, e.Formula, 1.2f)));
                    // Seeing the molecules again is what the magnifier is bought for.
                    LabUI.Lock(replay, !ConnectedLab.Active && !GameSaveManager.Instance.Data.tools.Contains("magnifier"), "გამადიდებელი შუშა გჭირდება — ნახე შეკვეთის დაფა.");
                }
            }
        }

        private static Button Choice(Transform card, string label, System.Action act)
        {
            var button = LabUI.Secondary(card, label, act, UiTokens.Secondary);
            button.GetComponent<Image>().color = UiTokens.Sage;
            BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label);
            return button;
        }

        private static void Line(Transform card, string text, float size, bool bold)
        {
            var label = LabUI.Text(card, text, size, UiTokens.Ink);
            label.alignment = TextAlignmentOptions.Center;
            if (bold) label.fontStyle = FontStyles.Bold;
        }

        /// <summary>The find in glassware; a dark silhouette while unknown.</summary>
        private static RectTransform Picture(Transform parent, Entry e, float size)
        {
            var image = LabUI.Object(parent, "ხატულა", typeof(Image)).GetComponent<Image>();
            image.sprite = e.ID.StartsWith("mineral:", System.StringComparison.Ordinal) ? UIArt.Crystal : Glassware.Get(Glassware.ShapeFor(e.ID), e.Color, 0.55f);
            image.color = !e.Owned ? new Color(0.2f, 0.26f, 0.23f, 0.6f) : image.sprite == UIArt.Crystal ? e.Color : Color.white;
            image.preserveAspect = true; image.raycastTarget = false;
            var r = image.rectTransform; r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.sizeDelta = Vector2.one * size;
            return r;
        }
    }
}
