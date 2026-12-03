using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// Stage 1 of the player's lab (02 beats 3–9, placeholder art): the mixing bench, the discovery shelf with 12 slots,
    /// the dream board with three exhibit pins, fixed slot A for the first tool, the 3-item order-board catalogue and
    /// the "which liquid is the acid?" investigation. Also the exhibition hall's spotlit cases. Lives in its own root
    /// so rebuilding the lab room (styles, expansions) never removes it.
    /// </summary>
    public sealed class LabStage : MonoBehaviour
    {
        public static LabStage Instance { get; private set; }

        public static readonly (string id, string name, int price, string promise)[] Tools =
        {
            ("burner", "სანთურა", 40, "გაათბე და ნახე, რა შეიცვლება"),
            ("cabbage", "კომბოსტოს ინდიკატორი", 40, "სითხეები ფერს იცვლიან"),
            ("magnifier", "გამადიდებელი შუშა", 30, "ყველა რეაქციას მოლეკულებად დაინახავ"),
        };
        public const int ShelfSlots = 12;

        // Row 1 of the room's grid is reserved for these (PersonalLab.IsReserved).
        private static readonly Vector2 BenchLocal = new Vector2(-2, 1), SlotLocal = new Vector2(0.7f, 1.1f),
            ShelfLocal = new Vector2(6, 1.2f), DreamLocal = new Vector2(-6, 1.3f);

        private LabGame game;
        private Transform root;
        private readonly SpriteRenderer[] jars = new SpriteRenderer[ShelfSlots];
        private readonly SpriteRenderer[] pins = new SpriteRenderer[Chapters.Needed];
        private SpriteRenderer slot, note, dream;
        private float popUntil, glowUntil, wiggleUntil, nextRefresh;
        private Transform benchArt;
        private readonly HashSet<int> casesBuilt = new HashSet<int>();
        private static GameSaveData Data => GameSaveManager.Instance.Data;

        public Vector3 BenchPoint => root.TransformPoint(BenchLocal + new Vector2(0, -1.2f));
        public Vector3 BoardPoint => game.Personal.PlanStand + new Vector3(0, -0.6f);
        /// <summary>Jars on the shelf now, for checks.</summary>
        public int ShelfCount => jars.Count(j => j.enabled);
        public int PinCount => pins.Count(p => p.enabled);

        public void Initialize(LabGame lab)
        {
            game = lab;
            Instance = this;
            root = new GameObject("ლაბორატორიის საფეხური 1").transform;
            root.position = game.Personal.RoomOrigin;
            BuildBench();
            BuildShelf();
            BuildDreamBoard();
            slot = Draw("ადგილი A", SlotLocal, Glassware.Get(GlassShape.Round, UiTokens.Gold, 0.4f, 24), 0);
            slot.enabled = false;
            BuildCases();
            Refresh();
        }

        /// <summary>A text line that may shrink to fit, but never below the 18 px minimum.</summary>
        private static TMP_Text Line(Transform parent, string text, float size, Color color, float height)
        {
            var label = Ui.Line(parent, text, size, color, height);
            label.fontSizeMin = Mathf.Min(size, UiTokens.Minimum);
            return label;
        }

        private SpriteRenderer Draw(string name, Vector2 local, Sprite sprite, int lift) =>
            LaboratoryArt.Draw(root, name, local, sprite, -50 - Mathf.RoundToInt(local.y * 10) + lift);

        private void Solid(Vector2 local, Vector2 size, Vector2 offset)
        {
            var go = new GameObject("საზღვარი", typeof(BoxCollider2D));
            go.transform.SetParent(root, false); go.transform.localPosition = local;
            var box = go.GetComponent<BoxCollider2D>(); box.size = size; box.offset = offset;
        }

        private void BuildBench()
        {
            var bench = Draw("შერევის მაგიდა", BenchLocal, CozyLabArt.Table, 0);
            benchArt = bench.transform;
            AcademyArt.ContactShadow(root, BenchLocal, 3.3f, -298);
            Solid(BenchLocal, new Vector2(2.6f, 1.3f), new Vector2(0, 0.73f));
            LaboratoryArt.Draw(bench.transform, "კოლბა", new Vector2(-0.4f, 1.3f), Glassware.Get(GlassShape.Erlenmeyer, new Color32(150, 210, 230, 255), 0.4f, 24), 1);
            LaboratoryArt.Draw(bench.transform, "სინჯარა", new Vector2(0.45f, 1.25f), Glassware.Get(GlassShape.Tube, new Color32(240, 200, 120, 255), 0.5f, 24), 1);
            WorldInteractable.Create(root, BenchLocal + new Vector2(0, -0.5f), new Vector2(3.1f, 2f), 3.4f, () => "[E] შერევის მაგიდა",
                () => game.Lessons.Bench.Open(), () => game.Personal.Inside && Opening.Beat >= Opening.Beats.Goal, Glow.Equipment,
                () => Missions.IsTarget(BenchPoint));
        }

        private void BuildShelf()
        {
            var wood = new Color32(150, 104, 60, 255); var dark = new Color32(92, 62, 36, 255);
            var shelf = Draw("აღმოჩენების თარო", ShelfLocal, DecorArt.Paint("lab_shelf", 44, 34, p =>
            {
                p.Box(0, 0, 43, 33, new Color32(120, 84, 50, 255), dark);
                for (int row = 0; row < 3; row++) p.Fill(1, 1 + row * 11, 42, 2 + row * 11, wood);
                p.Fill(1, 31, 42, 32, wood);
            }), 0);
            AcademyArt.ContactShadow(root, ShelfLocal, 3f, -298);
            Solid(ShelfLocal, new Vector2(2.6f, 0.5f), new Vector2(0, 0.25f));
            for (int i = 0; i < ShelfSlots; i++)
            {
                int column = i % 4, row = i / 4;
                // Slot 1 is top-left, so the foam jar is the first thing on the shelf.
                var at = new Vector2(-0.95f + column * 0.63f, 1.68f - row * 0.69f);
                jars[i] = LaboratoryArt.Draw(shelf.transform, "ქილა", at, Glassware.Get(GlassShape.Round, Color.white, 0.5f, 32), 1);
                jars[i].enabled = false;
            }
            WorldInteractable.Create(root, ShelfLocal + new Vector2(0, -0.6f), new Vector2(2.6f, 1.4f), 3.2f, () => "[E] აღმოჩენების თარო",
                OpenShelf, () => game.Personal.Inside && Opening.Beat >= Opening.Beats.ToLab, Glow.Optional);
        }

        private void BuildDreamBoard()
        {
            dream = Draw("ოცნების დაფა", DreamLocal, DecorArt.Paint("dream_board", 38, 28, p =>
            {
                p.Box(0, 0, 37, 27, new Color32(196, 150, 100, 255), new Color32(92, 62, 36, 255));
                // The chalk sketch of the finished lab: a shelf, a bench and a star.
                var chalk = new Color32(250, 246, 236, 255);
                p.Fill(4, 20, 14, 20, chalk); p.Fill(4, 16, 14, 16, chalk); p.Fill(4, 16, 4, 24, chalk); p.Fill(14, 16, 14, 24, chalk);
                p.Fill(20, 18, 32, 18, chalk); p.Fill(21, 14, 21, 18, chalk); p.Fill(31, 14, 31, 18, chalk);
                p.Dot(26, 23, chalk); p.Dot(25, 22, chalk); p.Dot(27, 22, chalk); p.Dot(26, 21, chalk);
            }), 0);
            AcademyArt.ContactShadow(root, DreamLocal, 2.6f, -298);
            Solid(DreamLocal, new Vector2(2.2f, 0.4f), new Vector2(0, 0.2f));
            for (int i = 0; i < pins.Length; i++)
            {
                pins[i] = LaboratoryArt.Draw(dream.transform, "ექსპონატი " + (i + 1), new Vector2(-0.75f + i * 0.75f, 0.45f), DecorArt.Square(), 1);
                pins[i].transform.localScale = new Vector3(9, 7, 1);
            }
            note = LaboratoryArt.Draw(dream.transform, "ანას ბარათი", new Vector2(0.95f, 1.35f), DecorArt.Square(), 2);
            note.transform.localScale = new Vector3(6, 6, 1);
            note.color = new Color32(250, 226, 110, 255);
            WorldInteractable.Create(root, DreamLocal + new Vector2(0, -0.6f), new Vector2(2.4f, 1.4f), 3.2f, () => "[E] ოცნების დაფა",
                OpenDreamBoard, () => game.Personal.Inside && Opening.Beat >= Opening.Beats.ToLab, Glow.Optional);
        }

        public void PopShelf() { popUntil = Time.unscaledTime + 1; Refresh(); AmbientAudio.Instance?.Sparkle(); }
        public void GlowBoard() => glowUntil = Time.unscaledTime + 4;
        /// <summary>The bench rocks for a moment: "try me" without an arrow (02 beat 6 hint).</summary>
        public void Wiggle() => wiggleUntil = Time.unscaledTime + 3;

        private static List<MixResult> Shelf() => Data.collection
            .Select(id => Mixing.Results.FirstOrDefault(r => r.ID == id)).Where(r => r != null && r.Sign != MixSign.Nothing).ToList();

        public static Color ExhibitColor(string id)
        {
            if (id == Opening.FoamExhibit) return Mixing.Results.First(r => r.ID == Opening.Foam).Color;
            if (id == Opening.AcidTest) return UiTokens.Sage;
            var mix = Mixing.Results.FirstOrDefault(r => r.ID == id);
            return mix != null ? mix.Color : UiTokens.Gold;
        }

        public void Refresh()
        {
            var found = Shelf();
            for (int i = 0; i < ShelfSlots; i++)
            {
                bool on = i < found.Count;
                jars[i].enabled = on;
                if (on) jars[i].sprite = Glassware.Get(Glassware.ShapeFor(found[i].ID), found[i].Color, 0.5f, 32);
            }
            var pinned = Data.chapter >= 1 ? Chapters.Pins(1) : new List<string>();
            for (int i = 0; i < pins.Length; i++)
            {
                pins[i].enabled = i < pinned.Count || Data.chapter >= 1;
                pins[i].color = i < pinned.Count ? ExhibitColor(pinned[i]) : new Color(1, 1, 1, 0.35f);
            }
            note.enabled = Missions.Flag("ana_note");
            string tool = Data.tools.LastOrDefault();
            slot.enabled = tool != null;
            if (tool != null) slot.sprite = tool == "cabbage" ? Glassware.Get(GlassShape.Erlenmeyer, new Color32(120, 70, 160, 255), 0.55f, 24)
                : tool == "magnifier" ? PixelArt.Globe() : LaboratoryArt.Device;
        }

        private void Update()
        {
            bool inside = game.Personal.Inside;
            if (root.gameObject.activeSelf != inside) root.gameObject.SetActive(inside);
            if (!inside) return;
            float t = Time.unscaledTime;
            if (jars[0].enabled) jars[0].transform.localScale = Vector3.one * (t < popUntil ? 1 + 0.4f * Mathf.Sin((popUntil - t) * Mathf.PI) : 1);
            benchArt.localRotation = Quaternion.Euler(0, 0, t < wiggleUntil ? 3 * Mathf.Sin(t * 18) * Mathf.Clamp01(wiggleUntil - t) : 0);
            dream.color = t < glowUntil ? Color.Lerp(Color.white, UiTokens.Gold, 0.5f + 0.5f * Mathf.Sin(t * 6)) : Color.white;
            if (t < nextRefresh) return;
            nextRefresh = t + 0.5f;
            Refresh();
        }

        // ------------------------------------------------------------------ windows

        private void OpenShelf()
        {
            var window = LabUI.Window("აღმოჩენების თარო", 900, 600);
            bool lens = Data.tools.Contains("magnifier");
            var found = Shelf();
            Line(window.Body, found.Count + " აღმოჩენა" + (lens ? " • ▶ აჩვენებს მოლეკულებს" : " • გამადიდებელი შუშით მოლეკულებსაც დაინახავ (შეკვეთის დაფა)"), UiTokens.Minimum, LabUI.Muted, 30);
            var scroll = LabUI.Scroll(window.Body);
            foreach (var r in found)
            {
                var row = LabUI.Row(scroll, r.ID, 12); LabUI.Size(row.gameObject, 60);
                var swatch = LabUI.Panel(row.transform, "ფერი", r.Color); LabUI.Size(swatch.gameObject, 52, 52, 0);
                var text = LabUI.Text(row.transform, "<b>" + r.Title + "</b>  •  " + Mixing.SignName(r.Sign), UiTokens.Label, LabUI.Ink);
                LabUI.Size(text.gameObject, 52, -1, 1);
                if (lens && r.Equation.Contains("→"))
                {
                    var result = r;
                    var play = LabUI.Secondary(row.transform, "▶", () => StartCoroutine(ChemFx.Reaction(window.Card, result.Equation)), 52);
                    LabUI.Size(play.gameObject, 52, 64, 0);
                }
            }
        }

        private void OpenDreamBoard()
        {
            var pinned = Chapters.Pins(Mathf.Max(1, Data.chapter));
            var lines = new List<string>();
            for (int i = 0; i < Chapters.Needed; i++)
                lines.Add((i + 1) + ". " + (i < pinned.Count ? ExhibitName(pinned[i]) : "…"));
            if (Missions.Flag("ana_note")) lines.Add("ბარათი: „ფერები → ანა“");
            CompletionCard.Show(Data.chapter >= 1 ? Chapters.GoalTitle(Data.chapter) : "ოცნების დაფა", string.Join("\n", lines), "კარგი", null);
        }

        public static string ExhibitName(string id)
        {
            if (id == Opening.FoamExhibit) return "სპილოს კბილის პასტა";
            if (id == Opening.AcidTest) return "რომელი სითხეა მჟავა?";
            var mix = Mixing.Results.FirstOrDefault(r => r.ID == id);
            if (mix != null) return mix.Title;
            return Chapters.All.SelectMany(c => c.Options).FirstOrDefault(o => o.ID == id)?.Title ?? id;
        }

        /// <summary>The order board (05 §5.7): exactly three tools in the opening, each with a one-line promise.</summary>
        public void Catalogue()
        {
            // Full screen (05 §5.7): the coins top-right, three 320×400 cards, the price on a Primary button.
            var window = BenchScene.Screen("შეკვეთის დაფა", out var bar);
            var coins = LabUI.Text(bar, Data.chemCoins + " ქიმქოინი", UiTokens.Title, UiTokens.Ink);
            coins.fontStyle = FontStyles.Bold; coins.alignment = TextAlignmentOptions.Right;
            LabUI.Size(coins.gameObject, UiTokens.Icon, 320, 0);
            var row = LabUI.Row(window.Body, "ხელსაწყოები", 28);
            row.childAlignment = TextAnchor.MiddleCenter;
            row.childForceExpandWidth = false;
            LabUI.FlexibleHeight(row.gameObject);
            foreach (var tool in Tools)
            {
                var card = LabUI.Card(row.transform, tool.id, UiTokens.Paper, 16);
                LabUI.Size(card.gameObject, 400, 320, 0);
                var picture = LabUI.Object(card.transform, "სურათი", typeof(Image)).GetComponent<Image>();
                picture.sprite = tool.id == "cabbage" ? Glassware.Get(GlassShape.Erlenmeyer, new Color32(120, 70, 160, 255), 0.55f, 24)
                    : tool.id == "magnifier" ? PixelArt.Globe() : LaboratoryArt.Device;
                picture.preserveAspect = true; picture.raycastTarget = false;
                LabUI.Size(picture.gameObject, 150);
                var name = LabUI.Text(card.transform, tool.name, UiTokens.Title, UiTokens.Ink); name.fontStyle = FontStyles.Bold; name.alignment = TextAlignmentOptions.Center;
                name.enableAutoSizing = true; name.fontSizeMin = UiTokens.Label; name.fontSizeMax = UiTokens.Title;
                LabUI.Size(name.gameObject, 44);
                var promise = LabUI.Text(card.transform, tool.promise, UiTokens.Label, UiTokens.Ink); promise.alignment = TextAlignmentOptions.Center;
                LabUI.Size(promise.gameObject, 56);
                bool owned = Data.tools.Contains(tool.id);
                int missing = tool.price - Data.chemCoins;
                string label = owned ? "შენია ✓" : missing > 0 ? "კიდევ " + missing + " ქიმქოინი" : tool.price + " ქიმქოინი";
                var pick = tool;
                var buy = LabUI.Button(card.transform, label, () => Confirm(pick, window), UiTokens.Primary);
                buy.GetComponent<Image>().color = owned ? LabUI.Soft : missing > 0 ? new Color32(214, 206, 186, 255) : UiTokens.Accent;
                var text = buy.GetComponentInChildren<TMP_Text>(); text.color = UiTokens.Ink; text.fontSizeMin = UiTokens.Minimum; text.fontSizeMax = UiTokens.Label;
            }
            if (Opening.Beat >= Opening.Beats.Done)
                LabUI.Secondary(window.Body, "დეკორი და ოთახის მოწყობა", () => { window.Close(); game.Personal.Workshop.Open(); }, UiTokens.Secondary);
        }

        /// <summary>The purchase confirm (05 §5.8): only when the tool is affordable and costs 20 or more; "No" goes back to the board.</summary>
        private void Confirm((string id, string name, int price, string promise) tool, LabWindow board)
        {
            if (Data.tools.Contains(tool.id) || Data.chemCoins < tool.price || tool.price < 20) { if (Buy(tool.id)) board.Close(); return; }
            board.Close(); // one overlay at a time
            CompletionCard.Show("იყიდი?", tool.name + " • " + tool.price + " ქიმქოინი\n" + tool.promise, "ვიყიდი", () => Buy(tool.id), "არა", Catalogue);
        }

        public bool Buy(string id)
        {
            var tool = Tools.FirstOrDefault(t => t.id == id);
            if (tool.id == null) return false;
            if (Data.tools.Contains(id)) { game.HUD.Notify(tool.name + " უკვე შენია."); return false; }
            if (Data.chemCoins < tool.price) { game.HUD.Notify("კიდევ " + (tool.price - Data.chemCoins) + " ქიმქოინი — აღმოაჩინე ახალი რეაქცია!"); return false; }
            Data.chemCoins -= tool.price;
            Data.tools.Add(id);
            Data.slots.RemoveAll(s => s.StartsWith("A:", StringComparison.Ordinal));
            Data.slots.Add("A:" + id);
            if (id == "cabbage") LabProgress.Give("cabbage", 6);
            GameSaveManager.Instance.Commit();
            AudioManager.Instance?.Coin();
            Refresh();
            string line = id == "cabbage" ? "მაგიდაზე ახალი ქილა გამოჩნდა: სცადე ძმარზე ან სოდაზე!"
                : id == "magnifier" ? "შეეხე აღმოჩენების თაროს და რეაქციას მოლეკულებად დაინახავ."
                : "მაგიდაზე „გაცხელება“ გამოჩნდა: აანთე სანთურა და ნახე, რა შეიცვლება.";
            CompletionCard.Show("ახალი: " + tool.name, line, "კარგი", null);
            return true;
        }

        // ------------------------------------------------------------------ the investigation

        private static readonly (string letter, string look, string indicator, Color colour, string soda)[] Bottles =
        {
            ("ა", "სუნი არ აქვს", "ნეიტრალური", new Color32(120, 70, 160, 255), "არაფერი"),
            ("ბ", "ცოტა მჟავე სუნი", "მჟავა", new Color32(214, 70, 110, 255), "შიშინებს!"),
            ("გ", "ოდნავ მოლიპულია", "ფუძე", new Color32(70, 150, 170, 255), "არაფერი"),
        };
        public const int AcidBottle = 1;
        public int Predicted { get; private set; } = -1;
        public bool Tested { get; private set; }
        private LabWindow investigation;
        private Action solvedAction;
        public bool InvestigationOpen => investigation != null;

        /// <summary>Predict → test (indicator if owned, otherwise a pinch of the teacher's soda) → see → conclude. No purchase gate.</summary>
        public void Investigation(Action solved, Action closed)
        {
            Predicted = -1; Tested = false; solvedAction = solved;
            investigation = LabUI.Window("რომელი სითხეა მჟავა?", 1040, 600);
            investigation.Closed += () => { investigation = null; closed?.Invoke(); };
            ShowPredict();
        }

        private void Stages(int current)
        {
            Ui.Clear(investigation.Body);
            string[] names = { "ვარაუდი", "ცდა", "დასკვნა" };
            var strip = string.Join("  →  ", names.Select((n, i) => i == current ? "<color=#2D6952><b>" + n + "</b></color>" : n));
            var text = LabUI.Text(investigation.Body, strip, UiTokens.Label, LabUI.Muted);
            text.alignment = TextAlignmentOptions.Center;
            LabUI.Size(text.gameObject, 32);
            var chip = LabUI.Text(investigation.Body, "ვირტუალური ცდა", UiTokens.Minimum, LabUI.Muted);
            chip.alignment = TextAlignmentOptions.Right;
            LabUI.Size(chip.gameObject, 24);
        }

        private Transform Bottle(Transform row, int i, string line, Color colour, Action tap)
        {
            var card = tap != null ? (Component)LabUI.Button(row, "", tap, 220) : LabUI.Card(row, "ბოთლი", UiTokens.Paper, 12);
            LabUI.Size(card.gameObject, 220, 300, 1);
            if (card is Button b) b.GetComponent<Image>().color = UiTokens.Paper;
            var glass = LabUI.Object(card.transform, "ბოთლი", typeof(Image)).GetComponent<Image>();
            glass.sprite = Glassware.Get(GlassShape.Erlenmeyer, colour, 0.55f, 24); glass.preserveAspect = true; glass.raycastTarget = false;
            var g = glass.rectTransform; g.anchorMin = g.anchorMax = new Vector2(0.5f, 1); g.pivot = new Vector2(0.5f, 1); g.anchoredPosition = new Vector2(0, -12); g.sizeDelta = new Vector2(90, 110);
            var text = card is Button ? card.GetComponentInChildren<TMP_Text>() : LabUI.Text(card.transform, "", UiTokens.Body, UiTokens.Ink);
            text.text = "<size=40><b>" + Bottles[i].letter + "</b></size>\n" + line;
            text.color = UiTokens.Ink; text.alignment = TextAlignmentOptions.Bottom;
            text.fontSizeMin = UiTokens.Minimum; text.fontSizeMax = UiTokens.Body;
            var r = text.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = new Vector2(10, 14); r.offsetMax = new Vector2(-10, -124);
            if (card is Image) card.gameObject.GetComponent<VerticalLayoutGroup>().enabled = false;
            return card.transform;
        }

        private void ShowPredict()
        {
            Stages(0);
            Line(investigation.Body, "სამი უცნობი სითხე. ერთ-ერთი მჟავაა. შენი ვარაუდი — რომელი?", UiTokens.Body, UiTokens.Ink, 40);
            var row = LabUI.Row(investigation.Body, "ბოთლები", 18); row.childForceExpandWidth = true; LabUI.FlexibleHeight(row.gameObject);
            for (int i = 0; i < Bottles.Length; i++)
            {
                int pick = i;
                Bottle(row.transform, i, Bottles[i].look, new Color32(214, 230, 236, 255), () => { Predicted = pick; ShowTest(); });
            }
        }

        public void Predict(int bottle) { if (investigation != null) { Predicted = bottle; ShowTest(); } }

        private void ShowTest()
        {
            Stages(1);
            bool indicator = Data.tools.Contains("cabbage");
            Line(investigation.Body, indicator ? "თითოეულ ბოთლს კომბოსტოს ინდიკატორის წვეთი დაამატე." : "მასწავლებელი პაწაწინა სოდას გასესხებს: მჟავა სოდასთან შიშინებს.", UiTokens.Body, UiTokens.Ink, 40);
            var row = LabUI.Row(investigation.Body, "ბოთლები", 18); row.childForceExpandWidth = true; LabUI.FlexibleHeight(row.gameObject);
            for (int i = 0; i < Bottles.Length; i++) Bottle(row.transform, i, Bottles[i].look, new Color32(214, 230, 236, 255), null);
            var run = LabUI.Button(investigation.Body, indicator ? "ინდიკატორის წვეთი" : "სოდის პაწაწინა", Test, 88);
            Primary(run);
        }

        private static void Primary(Button button)
        {
            button.GetComponent<Image>().color = UiTokens.Accent;
            var text = button.GetComponentInChildren<TMP_Text>();
            text.color = UiTokens.Ink; text.fontSizeMin = UiTokens.Minimum; text.fontSizeMax = UiTokens.Body;
        }

        public void Test()
        {
            if (investigation == null) return;
            Tested = true;
            AmbientAudio.Instance?.Sparkle();
            bool indicator = Data.tools.Contains("cabbage");
            Stages(2);
            Line(investigation.Body, "შედეგები გვერდიგვერდ. რომელია მჟავა?", UiTokens.Body, UiTokens.Ink, 40);
            var row = LabUI.Row(investigation.Body, "შედეგები", 18); row.childForceExpandWidth = true; LabUI.FlexibleHeight(row.gameObject);
            for (int i = 0; i < Bottles.Length; i++)
            {
                int pick = i;
                // Colour never carries the answer alone: every tube also says acid / neutral / base (02 §7).
                Bottle(row.transform, i, indicator ? Bottles[i].indicator : Bottles[i].soda, indicator ? Bottles[i].colour : new Color32(214, 230, 236, 255), () => Conclude(pick));
            }
        }

        public void Conclude(int bottle)
        {
            if (investigation == null || !Tested) return;
            if (bottle != AcidBottle)
            {
                Line(investigation.Body, "კიდევ დახედე შედეგებს — რომელმა შეიცვალა ფერი ან იშიშინა?", UiTokens.Label, LabUI.Coral, 32);
                return;
            }
            Ui.Clear(investigation.Body);
            Stages(2);
            string guess = Predicted == AcidBottle ? "" : "ვარაუდი შეცდა — ესაა მეცნიერება! ცდამ სიმართლე გვითხრა.\n";
            Line(investigation.Body, "მჟავაა — ბ", UiTokens.Display, UiTokens.Ink, 60);
            Line(investigation.Body, guess + "ზუსტად. მჟავები სოდასთან შიშინებენ და ინდიკატორს აწითლებენ.", UiTokens.Body, UiTokens.Ink, 96);
            var done = LabUI.Button(investigation.Body, "ექსპონატად!", () => { var then = solvedAction; solvedAction = null; then?.Invoke(); investigation?.Close(); }, 88);
            Primary(done);
        }

        // ------------------------------------------------------------------ the exhibition hall

        /// <summary>Three spotlit cases per finished goal; the hall keeps showing them afterwards.</summary>
        public void BuildCases()
        {
            var hall = game.Areas.Room("exhibition");
            for (int chapter = 1; chapter <= 2; chapter++)
            {
                var pinned = Chapters.Pins(chapter);
                if (pinned.Count < Chapters.Needed || casesBuilt.Contains(chapter)) continue;
                casesBuilt.Add(chapter);
                for (int i = 0; i < Chapters.Needed; i++)
                {
                    var at = new Vector2((chapter == 1 ? -3 : 5.5f) + i * (chapter == 1 ? 3 : 2), 2.9f); // above the old stands (y 0.6), below the back wall
                    var display = LaboratoryArt.Draw(hall, "ექსპონატი", at, RoomArt.DisplayCase(1), 6);
                    LaboratoryArt.Draw(display.transform, "ნიმუში", new Vector2(0, 1.25f), Glassware.Get(GlassShape.Round, ExhibitColor(pinned[i]), 0.6f, 24), 7);
                    LabAtmosphere.Instance?.AddGlow(hall, at + new Vector2(0, 1.4f), new Color(1f, 0.92f, 0.7f), 1.6f, false);
                }
            }
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }
    }
}
