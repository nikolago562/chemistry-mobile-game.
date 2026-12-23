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
        public const int ShelfSlots = 12, MezzanineSlots = 24;
        /// <summary>07 §1.1–1.4.</summary>
        public static readonly string[] StageNames = { "მტვრიანი საწყობი", "მოქმედი ლაბორატორია", "მკვლევრის ლაბორატორია", "ლეგენდის ლაბორატორია" };

        private static readonly Vector2 NotesLocal = new Vector2(-4.1f, 1.1f);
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
        public Vector3 ShelfPoint => root.TransformPoint(ShelfLocal + new Vector2(0, -0.6f));
        public Vector3 BoardPoint => game.Personal.PlanStand + new Vector3(0, -0.6f);
        /// <summary>The notes board: classmates' mysteries and challenges of the current goal start here.</summary>
        public Vector3 NotesPoint => root.TransformPoint(NotesLocal + new Vector2(0, -1.1f));
        private SpriteRenderer notes;
        /// <summary>Open board activities of the current goal (mysteries, quizzes, the top five, the big investigation).</summary>
        public static Exhibit[] BoardTasks => Chapters.Current == null ? new Exhibit[0]
            : Chapters.Current.Options.Where(o => o.Start != null && !o.Done() && !Chapters.Pinned(o.ID)).OrderBy(o => o.IsLocked ? 1 : 0).ToArray();

        /// <summary>Lists the board's tasks; each starts with one tap.</summary>
        public void OpenNotes() => CompletionCard.Ideas("ჩანაწერების დაფა", BoardTasks.Take(3).ToArray(), task => task.Start(), null, "დაწყება");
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
            notes = Draw("ჩანაწერების დაფა", NotesLocal, DecorArt.Paint("notes_board", 18, 16, p =>
            {
                p.Box(0, 2, 17, 15, new Color32(196, 150, 100, 255), new Color32(92, 62, 36, 255));
                p.Fill(8, 0, 9, 2, new Color32(92, 62, 36, 255));
                p.Fill(2, 9, 7, 13, new Color32(250, 226, 110, 255)); p.Fill(10, 8, 15, 13, new Color32(170, 220, 240, 255)); p.Fill(4, 4, 12, 7, new Color32(250, 246, 236, 255));
            }), 0);
            Solid(NotesLocal, new Vector2(1.0f, 0.3f), new Vector2(0, 0.15f));
            WorldInteractable.Create(root, NotesLocal + new Vector2(0, -0.6f), new Vector2(1.6f, 1.4f), 2.6f, () => "[E] ჩანაწერების დაფა", OpenNotes,
                () => game.Personal.Inside && BoardTasks.Length > 0, Glow.Reward, () => Missions.IsTarget(NotesPoint));
            slot = Draw("ადგილი A", SlotLocal, Glassware.Get(GlassShape.Round, UiTokens.Gold, 0.4f, 24), 0);
            slot.enabled = false;
            BuildCases();
            Refresh();
        }

        // ------------------------------------------------------------------ stages 2–4 (07 §1.2–1.4)

        private Transform stageRoot;
        private int builtKey = -1;
        /// <summary>Jars on the mezzanine shelf (finds 13–36), for checks.</summary>
        public int MezzanineCount { get; private set; }
        /// <summary>Named stage pieces standing now, for checks.</summary>
        public readonly List<string> StagePieces = new List<string>();

        /// <summary>Rebuilds the stage's own pieces when the stage, the rank (trophies, photos) or the mezzanine's jar count changes.</summary>
        private void BuildStage(List<MixResult> found)
        {
            int stage = game.Personal.Stage;
            int extra = stage >= 3 ? Mathf.Clamp(found.Count - ShelfSlots, 0, MezzanineSlots) : 0;
            int key = stage * 10000 + Data.rank * 100 + extra;
            if (key == builtKey) return;
            builtKey = key;
            if (stageRoot != null) { stageRoot.gameObject.SetActive(false); Destroy(stageRoot.gameObject); }
            stageRoot = new GameObject("საფეხურის ნაწილები").transform;
            stageRoot.SetParent(root, false);
            StagePieces.Clear();
            float wall = game.Personal.BackWallY;
            SpriteRenderer Piece(string name, Vector2 at, Sprite sprite, int order)
            {
                StagePieces.Add(name);
                return LaboratoryArt.Draw(stageRoot, name, at, sprite, order);
            }
            SpriteRenderer Standing(string name, Vector2 at, Sprite sprite, float width, float solid = 0)
            {
                var art = Piece(name, at, sprite, -50 - Mathf.RoundToInt(at.y * 10));
                AcademyArt.ContactShadow(stageRoot, at, width + 0.3f, -298);
                var go = new GameObject("საზღვარი", typeof(BoxCollider2D));
                go.transform.SetParent(stageRoot, false); go.transform.localPosition = at;
                var box = go.GetComponent<BoxCollider2D>(); box.size = new Vector2(solid > 0 ? solid : width, 0.5f); box.offset = new Vector2(0, 0.25f);
                return art;
            }

            if (stage == 1)
            {
                // "Unfinished" cues: dusty boxes, a cobweb and a bare bulb. They go when the lab grows.
                Standing("მტვრიანი ყუთები", new Vector2(4.4f, 4.6f), RoomArt.Crates(1), 2.0f);
                Piece("ობობას ქსელი", new Vector2(-8.9f, wall + 2.6f), DecorArt.Paint("cobweb", 14, 14, px =>
                {
                    var silk = new Color32(236, 236, 240, 170);
                    // Three threads from the corner and two arcs across them.
                    for (int i = 0; i < 14; i++) { px.Dot(i, 13, silk); px.Dot(0, 13 - i, silk); px.Dot(i, 13 - i, silk); }
                    foreach (int r in new[] { 5, 10 })
                        for (int a = 0; a <= 8; a++)
                        {
                            float t = a / 8f * Mathf.PI / 2;
                            px.Dot(Mathf.RoundToInt(Mathf.Sin(t) * r), 13 - Mathf.RoundToInt(Mathf.Cos(t) * r), silk);
                        }
                }), -285);
                Piece("შიშველი ნათურა", new Vector2(-1.9f, wall + 2.4f), DecorArt.Paint("bare_bulb", 4, 20, px =>
                {
                    px.Fill(1, 5, 2, 19, new Color32(40, 36, 34, 255));
                    px.Fill(0, 0, 3, 4, new Color32(255, 236, 170, 255));
                }), -285);
                LabAtmosphere.Instance?.AddGlow(stageRoot, new Vector2(-1.9f, wall + 2.5f), new Color(1f, 0.9f, 0.6f), 1.4f, false);
                return;
            }

            // Stage 2: a second bench for the new hero tool, a reading nook, the periodic wall.
            var bench = Standing("მეორე მაგიდა", new Vector2(12, 1), LabFixtures.Bench(LabWorktop.Models, compact: true), 2.6f, 3.8f);
            LaboratoryArt.Draw(bench.transform, "მოლეკულის მოდელი", new Vector2(0, 1.25f), PixelArt.Globe(), 1);
            WorldInteractable.Create(stageRoot, new Vector2(12, 0.5f), new Vector2(3.1f, 2f), 3.4f, () => "[E] მოლეკულების მაგიდა",
                () => game.Tables.Open(Kits.Molecules), () => game.Personal.Inside, Glow.Equipment);
            var rug = Piece("კითხვის ხალიჩა", new Vector2(13.8f, 5.9f), DecorArt.Rug(), -299);
            rug.color = new Color(0.9f, 0.8f, 0.7f);
            Standing("სავარძელი", new Vector2(13.6f, 6.3f), RoomArt.Sofa, 2.2f);
            Standing("იატაკის ლამპა", new Vector2(15.5f, 6.5f), RoomArt.Lamp, 0.5f);
            Standing("პატარა მაგიდა", new Vector2(11.8f, 6.2f), RoomArt.SideTable, 0.8f);
            LabAtmosphere.Instance?.AddGlow(stageRoot, new Vector2(15.5f, 8.2f), new Color(1f, 0.8f, 0.45f), 2.6f, false);
            Piece("პერიოდული კედელი", new Vector2(16.6f, wall + 1.2f), DecorArt.PeriodicChart(), -286);
            WorldInteractable.Create(stageRoot, new Vector2(16.6f, wall - 1.6f), new Vector2(2.4f, 1.2f), 2.6f, () => "[E] პერიოდული ცხრილი",
                () => game.Periodic.Open(), () => game.Personal.Inside, Glow.Optional);
            if (stage == 2) return;

            // Stage 3: the mezzanine shelf (finds 13–36), the display wall of exhibition photos, a molecule rack, a plant corner.
            var plank = Piece("მეზონინის თარო", new Vector2(16.4f, wall + 3.15f), DecorArt.Paint("mezzanine", 16, 3, px =>
            {
                px.Fill(0, 0, 15, 2, new Color32(120, 84, 50, 255)); px.Fill(0, 2, 15, 2, new Color32(150, 104, 60, 255));
            }), -285);
            plank.transform.localScale = new Vector3(9.6f, 1, 1);
            MezzanineCount = extra;
            for (int i = 0; i < extra; i++)
            {
                var jar = Piece("ქილა", new Vector2(12.05f + i * 0.38f, wall + 3.35f), Glassware.Get(Glassware.ShapeFor(found[ShelfSlots + i].ID), found[ShelfSlots + i].Color, 0.4f, 40), -284);
                StagePieces.RemoveAt(StagePieces.Count - 1);
            }
            for (int i = 0; i < Mathf.Max(1, Data.rank); i++)
            {
                var photo = Piece("გამოფენის ფოტო", new Vector2(21.6f + (i % 3) * 0.95f, wall + 2.9f - (i / 3) * 0.9f), DecorArt.Photo(new Color32(240, 226, 190, 255)), -285);
                photo.transform.localScale = Vector3.one * 1.8f;
                if (i >= Data.rank) photo.color = new Color(1, 1, 1, 0.35f);
            }
            Standing("მოლეკულების თარო", new Vector2(14.4f, 1.1f), AlchemyArt.Rack, 1.2f);
            Standing("მცენარეების კუთხე", new Vector2(24.3f, -4.8f), AcademyArt.BigPlant, 0.9f);
            Standing("ქოთნის მცენარე", new Vector2(23.1f, -5.1f), DecorArt.Plant(0), 0.6f);
            if (stage == 3) return;

            // Stage 4: the golden instrument corner, the crystal display, the trophy alcove and warm string lights.
            var brass = Standing("ოქროს სპექტროსკოპი", new Vector2(24.2f, 3.4f), LaboratoryArt.Device, 1.0f);
            brass.color = new Color(1f, 0.85f, 0.45f);
            var scope = Piece("ტელესკოპი", new Vector2(25.0f, 4.6f), DecorArt.Paint("telescope", 6, 16, px =>
            {
                var gold = new Color32(214, 170, 70, 255);
                px.Fill(2, 6, 3, 15, gold); px.Fill(1, 12, 4, 15, new Color32(170, 128, 50, 255));
                px.Dot(0, 0, gold); px.Dot(5, 0, gold); px.Fill(1, 1, 4, 2, gold); px.Fill(2, 3, 3, 5, gold);
            }), -50 - 46);
            scope.transform.localRotation = Quaternion.Euler(0, 0, -20);
            Standing("კრისტალების ვიტრინა", new Vector2(16f, -1.2f), RoomArt.DisplayCase(2), 1.4f);
            for (int i = 0; i < 3; i++)
            {
                var crystal = Piece("კრისტალი", new Vector2(15.55f + i * 0.45f, 0.25f), AlchemyArt.Specimen(i), -50 + 13);
                LabAtmosphere.Instance?.AddGlow(stageRoot, new Vector2(15.55f + i * 0.45f, 0.4f), new Color(0.6f, 0.85f, 1f), 0.9f, false);
            }
            for (int i = 0; i < 6; i++)
            {
                var trophy = Piece("ჯილდო", new Vector2(21.6f + (i % 3) * 0.95f, wall + 1.3f - (i / 3) * 0.6f), DecorArt.Medal(new Color32(239, 194, 102, 255)), -285);
                trophy.transform.localScale = Vector3.one * 2;
                if (i >= Data.rank) trophy.color = new Color(0.4f, 0.35f, 0.3f, 0.45f); // the alcove fills one trophy per exhibition
            }
            Color[] bulbs = { new Color(1f, 0.85f, 0.5f), new Color(1f, 0.6f, 0.5f), new Color(0.7f, 0.9f, 1f) };
            int n = 0;
            for (float x = -8.4f; x <= game.Personal.RoomMaximum.x - game.Personal.RoomOrigin.x - 5.5f; x += 1.4f, n++)
            {
                var bulb = Piece("ნათურების გირლანდა", new Vector2(x, wall + 3.55f - 0.12f * (n % 2)), DecorArt.Square(), -284);
                bulb.transform.localScale = Vector3.one * 3; bulb.color = bulbs[n % 3];
                StagePieces.RemoveAt(StagePieces.Count - 1);
                if (n % 2 == 0) LabAtmosphere.Instance?.AddGlow(stageRoot, new Vector2(x, wall + 3.5f), bulbs[n % 3], 0.9f, false);
            }
            StagePieces.Add("ნათურების გირლანდა");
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
            var bench = Draw("შერევის მაგიდა", BenchLocal, LabFixtures.Bench(LabWorktop.Storage, compact: true), 0);
            benchArt = bench.transform;
            AcademyArt.ContactShadow(root, BenchLocal, 3.3f, -298);
            // 0.4 wider than the 3-unit sprite on each side: the character's body is much wider than its feet box.
            Solid(BenchLocal, new Vector2(3.8f, 1.3f), new Vector2(0, 0.73f));
            LaboratoryArt.Draw(bench.transform, "კოლბა", new Vector2(-0.55f, 1.3f), LabFixtures.Flask(false, new Color32(105, 180, 191, 255)), 1);
            LaboratoryArt.Draw(bench.transform, "სინჯარები", new Vector2(0.55f, 1.24f), LabFixtures.Tubes, 1);
            WorldInteractable.Create(root, BenchLocal + new Vector2(0, -0.5f), new Vector2(3.1f, 2f), 3.4f, () => Opening.FirstLabDemo && Opening.MachineFirst ? "[E] რეაქციის მანქანა" : "[E] შერევის მაგიდა",
                () =>
                {
                    if (Opening.FirstLabDemo) Opening.Instance.OpenFirstExperiment();
                    else game.Bench.Open();
                }, () => game.Personal.Inside && (Opening.FirstLabDemo || Opening.Beat >= Opening.Beats.Goal && !Opening.FirstShelfVisit), Glow.Equipment,
                () => Missions.IsTarget(BenchPoint));
        }

        private void BuildShelf()
        {
            var shelf = Draw("აღმოჩენების თარო", ShelfLocal, DecorArt.Paint("lab_sample_shelf", 66, 51, p =>
            {
                p.Box(0, 0, 65, 50, new Color32(68, 90, 96, 255), new Color32(41, 58, 66, 255));
                for (int row = 0; row < 3; row++)
                    p.Fill(1, 1 + row * 16, 64, 3 + row * 16, new Color32(185, 169, 148, 255));
                p.Fill(1, 47, 64, 49, new Color32(255, 243, 214, 255));
            }, LabFixtures.PixelsPerUnit), 0);
            AcademyArt.ContactShadow(root, ShelfLocal, 3f, -298);
            Solid(ShelfLocal, new Vector2(2.6f, 0.5f), new Vector2(0, 0.25f));
            for (int i = 0; i < ShelfSlots; i++)
            {
                int column = i % 4, row = i / 4;
                // Slot 1 is top-left, so the foam jar is the first thing on the shelf.
                var at = new Vector2(-0.95f + column * 0.63f, (36 - row * 16) / (float)LabFixtures.PixelsPerUnit);
                jars[i] = LaboratoryArt.Draw(shelf.transform, "ქილა", at, LabFixtures.Sample(GlassShape.Round, Color.white), 1);
                jars[i].enabled = false;
            }
            WorldInteractable.Create(root, ShelfLocal + new Vector2(0, -0.6f), new Vector2(2.6f, 1.4f), 3.2f, () => "[E] აღმოჩენების თარო",
                OpenShelf, () => game.Personal.Inside && Opening.Beat >= Opening.Beats.ToLab, Glow.Optional, () => Missions.IsTarget(ShelfPoint));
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
                OpenDreamBoard, () => game.Personal.Inside && Opening.LabOpen, Glow.Optional);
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
            if (id == Opening.FirstMachine) return new Color32(228, 186, 84, 255); // the bell's brass
            if (id == Opening.NikaLamp) return new Color32(255, 232, 120, 255);
            if (id == Opening.AcidTest) return UiTokens.Sage;
            var mix = Mixing.Results.FirstOrDefault(r => r.ID == id);
            return mix != null ? mix.Color : UiTokens.Gold;
        }

        public void Refresh()
        {
            var found = Shelf();
            BuildStage(found);
            int foam = Missions.Flag("foam_on_right") ? found.FindIndex(result => result.ID == Opening.Foam) : -1;
            const int right = 3;
            for (int i = 0; i < ShelfSlots; i++)
            {
                int index = foam >= 0 && foam < ShelfSlots ? i == foam ? right : i == right ? foam : i : i;
                bool on = index < found.Count;
                jars[i].enabled = on;
                if (on) jars[i].sprite = LabFixtures.Sample(Glassware.ShapeFor(found[index].ID), found[index].Color);
            }
            var pinned = Data.chapter >= 1 ? Chapters.Pins(1) : new List<string>();
            for (int i = 0; i < pins.Length; i++)
            {
                pins[i].enabled = i < pinned.Count || Data.chapter >= 1;
                pins[i].color = i < pinned.Count ? ExhibitColor(pinned[i]) : new Color(1, 1, 1, 0.35f);
            }
            note.enabled = Missions.Flag("ana_note");
            notes.enabled = BoardTasks.Length > 0;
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
            // The chapter 1 shelf picks the second exhibit on either opening route; afterwards it is the collection.
            if (Data.rank >= 1 || !LabProgress.Owns(Opening.Foam) && !Opening.MachineFirst)
            {
                CollectionScreen.Open("reactions", true);
                return;
            }

            var window = BenchScene.Screen("აღმოჩენების თარო", out _);
            if (Opening.FirstShelfVisit)
            {
                var first = LabUI.Column(window.Body, "პირველი აღმოჩენა", 14);
                first.childAlignment = TextAnchor.MiddleCenter;
                LabUI.FlexibleHeight(first.gameObject);
                var sample = LabUI.Object(first.transform, "ქაფის ნიმუში", typeof(Image)).GetComponent<Image>();
                sample.sprite = LabFixtures.Sample(GlassShape.Round, ExhibitColor(Opening.FoamExhibit));
                sample.preserveAspect = true;
                sample.raycastTarget = false;
                LabUI.Size(sample.gameObject, 168, 176, 0);
                Line(first.transform, "შენი პირველი აღმოჩენა თაროზეა", UiTokens.Title, UiTokens.Ink, 48).alignment = TextAlignmentOptions.Center;
                Line(first.transform, ExhibitName(Opening.FoamExhibit), UiTokens.Body, UiTokens.Ink, 44).alignment = TextAlignmentOptions.Center;
                window.Closed += Opening.RecordFirstShelfVisit;
            }
            var row = LabUI.Row(window.Body, "თაროს არჩევანი", 16);
            LabUI.Size(row.gameObject, UiTokens.Secondary);
            if (LabProgress.Owns(Opening.Foam))
            {
                string opposite = Missions.Flag("foam_on_right") ? "ქაფი მარცხნივ დადგი" : "ქაფი მარჯვნივ დადგი";
                var position = LabUI.Secondary(row.transform, opposite, () =>
                {
                    if (!Data.missionFlags.Remove("foam_on_right")) Data.missionFlags.Add("foam_on_right");
                    GameSaveManager.Instance.Commit();
                    PopShelf();
                    window.Close();
                }, UiTokens.Secondary);
                LabUI.Size(position.gameObject, UiTokens.Secondary, -1, 1);
            }
            if (Opening.FirstShelfVisit)
            {
                var back = LabUI.Secondary(row.transform, "კარგი", window.Close, UiTokens.Secondary);
                LabUI.Size(back.gameObject, UiTokens.Secondary, -1, 1);
                return;
            }
            var collection = LabUI.Secondary(row.transform, "აღმოჩენების რვეული", () =>
            {
                window.Close();
                CollectionScreen.Open("reactions", true);
            }, UiTokens.Secondary);
            LabUI.Size(collection.gameObject, UiTokens.Secondary, -1, 1);

            if (Data.chapter != 1 || Chapters.Count >= 2) return;
            var candidates = Opening.ExhibitCandidates.ToArray();
            bool lamp = Opening.LampReady;
            if (candidates.Length == 0 && !lamp) return;
            Line(window.Body, Opening.MachineFirst ? "რას წაიღებ გამოფენაზე მანქანასთან ერთად?" : "აირჩიე მეორე ექსპონატი", UiTokens.Title, UiTokens.Ink, 44);
            var list = LabUI.Scroll(window.Body);
            if (lamp)
            {
                var pickLamp = LabUI.Secondary(list, ExhibitName(Opening.NikaLamp), () => { Chapters.Pin(Opening.NikaLamp, quiet: true); Refresh(); window.Close(); }, UiTokens.Secondary);
                LabUI.Size(pickLamp.gameObject, UiTokens.Secondary);
            }
            foreach (var result in candidates)
            {
                var pick = LabUI.Secondary(list, result.Title + " • " + Mixing.SignName(result.Sign), () =>
                {
                    Chapters.Pin(result.ID);
                    Refresh();
                    window.Close();
                }, UiTokens.Secondary);
                LabUI.Size(pick.gameObject, UiTokens.Secondary);
            }
        }

        /// <summary>The dream board full screen: the exhibition as a chalk sketch, one frame per exhibit (02 beat 3c).</summary>
        private void OpenDreamBoard()
        {
            var pinned = Chapters.Pins(Mathf.Max(1, Data.chapter));
            var window = BenchScene.Screen("ოცნების დაფა", out var bar);
            if (Opening.LabFirst && Opening.Beat >= Opening.Beats.Mixing)
            {
                var idCard = LabUI.Secondary(bar, "ჩემი ბარათი", () =>
                {
                    window.Close();
                    game.Profile.OpenView();
                }, UiTokens.Secondary);
                LabUI.Size(idCard.gameObject, UiTokens.Secondary, 192, 0);
            }
            if (Data.chapter == 0)
            {
                var featured = LabUI.Column(window.Body, "კრისტალის პროექტი", 22);
                featured.childAlignment = TextAnchor.MiddleCenter;
                LabUI.FlexibleHeight(featured.gameObject);
                var crystal = CrystalPreview(featured.transform);
                LabUI.Size(crystal.gameObject, 230, 210, 0);
                Line(featured.transform, "კრისტალის ნათურა", UiTokens.Title, UiTokens.Ink, 52).alignment = TextAlignmentOptions.Center;
                Line(featured.transform, "ერთ დღეს საკუთარ კრისტალს გაზრდი და აქ ნათურად დადგამ.", UiTokens.Body, UiTokens.Ink, 84).alignment = TextAlignmentOptions.Center;
                return;
            }
            var board = LabUI.Panel(window.Body, "დაფა", new Color32(0x2C, 0x45, 0x3B, 255));
            LabUI.FlexibleHeight(board.gameObject);
            var row = LabUI.Row(board.transform, "ჩანახატი", 40);
            row.childAlignment = TextAnchor.MiddleCenter;
            LabUI.Fill((RectTransform)row.transform, 40);
            var chalk = new Color(0.95f, 0.95f, 0.88f, 0.85f);
            for (int i = 0; i < Chapters.NeededIn(Mathf.Max(1, Data.chapter)); i++)
            {
                bool has = i < pinned.Count;
                var frame = LabUI.Panel(row.transform, "ექსპონატი", chalk);
                frame.sprite = LabUI.Ring();
                LabUI.Size(frame.gameObject, 300, -1, 1);
                var glass = LabUI.Object(frame.transform, "ნიმუში", typeof(Image)).GetComponent<Image>();
                glass.sprite = Glassware.Get(GlassShape.Erlenmeyer, has ? ExhibitColor(pinned[i]) : Color.white, 0.5f, 24);
                glass.color = has ? Color.white : new Color(1, 1, 1, 0.25f); glass.preserveAspect = true; glass.raycastTarget = false;
                var g = glass.rectTransform; g.anchorMin = g.anchorMax = new Vector2(0.5f, 0.6f); g.sizeDelta = new Vector2(150, 170);
                var name = LabUI.Text(frame.transform, has ? ExhibitName(pinned[i]) : "?", UiTokens.Body, chalk);
                name.alignment = TextAlignmentOptions.Bottom;
                LabUI.Fill(name.rectTransform, 28);
            }
            ShowCrystalProject(window);
            if (Missions.Flag("ana_note")) Line(window.Body, "ბარათი: „ფერები → ანა“", UiTokens.Body, UiTokens.Ink, 40);
        }

        private static Image CrystalPreview(Transform parent)
        {
            var lamp = LabUI.Object(parent, "კრისტალის ნათურა", typeof(Image)).GetComponent<Image>();
            lamp.sprite = DecorArt.Decor("crystal_lamp");
            lamp.preserveAspect = true;
            lamp.raycastTarget = false;
            return lamp;
        }

        private void ShowCrystalProject(LabWindow window)
        {
            var preview = LabUI.Row(window.Body, "კრისტალის პროექტი", 20);
            preview.childAlignment = TextAnchor.MiddleLeft;
            LabUI.Size(preview.gameObject, 108);
            LabUI.Size(CrystalPreview(preview.transform).gameObject, 96, 88, 0);
            bool placed = Data.labPlacements.Any(p => p.itemID == "crystal_lamp");
            bool owned = Data.ownedLabItems.Contains("crystal_lamp");
            var project = ResearchProjects.State("crystals");
            string detail = placed ? "შენი გაზრდილი კრისტალი ლაბორატორიაში ანათებს."
                : owned ? "კრისტალი მზადაა. ნათურის ადგილი აირჩიე."
                : Data.rank == 0 ? "პირველი გამოფენის შემდეგ შეგიძლია კრისტალის გაზრდა."
                : project == null ? "კრისტალის გასაზრდელად პირველად სათავსოში შაბი მოძებნე."
                : ResearchProjects.Stage(project)?.Text ?? "მასწავლებელს შენი კვლევა ჩააბარე.";
            var text = Line(preview.transform, detail, UiTokens.Body, UiTokens.Ink, 96);
            LabUI.Size(text.gameObject, 96, -1, 1);
            if (Data.rank == 0 || placed) return;
            var action = LabUI.Secondary(preview.transform, owned ? "მოწყობა" : "კრისტალის გაზრდა", () =>
            {
                window.Close();
                if (owned) PlacementMode.Open();
                else game.Research.Open("crystals");
            }, UiTokens.Secondary);
            LabUI.Size(action.gameObject, UiTokens.Secondary, 210, 0);
        }

        public static string ExhibitName(string id)
        {
            if (id == Opening.FoamExhibit) return "სპილოს კბილის პასტა";
            if (id == Opening.FirstMachine) return "ჩემი რეაქციის მანქანა";
            if (id == Opening.NikaLamp) return "ნიკას ანთებული ნათურა";
            if (id == Opening.AcidTest) return "რომელი სითხეა მჟავა?";
            var mix = Mixing.Results.FirstOrDefault(r => r.ID == id);
            if (mix != null) return mix.Title;
            return Chapters.All.SelectMany(c => c.Options).FirstOrDefault(o => o.ID == id)?.Title ?? id;
        }

        /// <summary>The order board (05 §5.7): exactly three tools in the opening; afterwards tabs for tools, decor and the room.</summary>
        public void Catalogue() => Catalogue("tools");

        private void Catalogue(string tab)
        {
            var window = BenchScene.Screen("შეკვეთის დაფა", out var bar);
            window.Card.GetComponent<Image>().color = UiTokens.Enamel;
            bool full = Opening.Beat >= Opening.Beats.Done;
            if (full)
            {
                var arrange = LabUI.Secondary(bar, "მოწყობა", () => { window.Close(); PlacementMode.Open(); }, UiTokens.Secondary);
                LabUI.Size(arrange.gameObject, UiTokens.Secondary, 180, 0);
            }
            UIArt.Chip(bar, LabIcon.Coin, Data.chemCoins + " ქიმქოინი", UiTokens.Brass);
            Transform shelf;
            if (full)
            {
                var tabs = LabUI.Row(window.Body, "ჩანართები", 8);
                LabUI.Size(tabs.gameObject, UiTokens.Secondary);
                foreach (var (id, name) in new[] { ("tools", "ხელსაწყოები"), ("decor", "დეკორი"), ("room", "ოთახი") })
                {
                    var to = id;
                    var button = LabUI.Button(tabs.transform, name, () => { window.Close(); Catalogue(to); }, UiTokens.Secondary);
                    button.GetComponent<Image>().color = id == tab ? UiTokens.Brass : UiTokens.LightSage; LabUI.Pick(button, id == tab);
                    BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label);
                }
                var grid = LabUI.Object(LabUI.Scroll(window.Body), "ბარათები", typeof(GridLayoutGroup)).GetComponent<GridLayoutGroup>();
                grid.cellSize = new Vector2(380, 400); grid.spacing = new Vector2(20, 20);
                grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount = 3; grid.childAlignment = TextAnchor.UpperCenter;
                shelf = grid.transform;
            }
            else
            {
                var row = LabUI.Row(window.Body, "ხელსაწყოები", 28);
                row.childAlignment = TextAnchor.MiddleCenter;
                LabUI.FlexibleHeight(row.gameObject);
                shelf = row.transform;
            }
            void Card(string id, string name, string promise, Sprite picture, Color tint, int price, bool owned, string locked, Func<bool> buy, string ownedLabel = "შენია") =>
                ShopCard(shelf, id, name, promise, picture, tint, price, owned, locked, ownedLabel, () => Confirm(name, price, promise, owned, buy, window, () => Catalogue(tab)));

            var lab = game.Personal;
            if (tab == "tools")
                foreach (var tool in Tools)
                {
                    var t = tool;
                    Card(t.id, t.name, t.promise, t.id == "cabbage" ? Glassware.Get(GlassShape.Erlenmeyer, new Color32(120, 70, 160, 255), 0.55f, 24)
                        : t.id == "magnifier" ? PixelArt.Globe() : LaboratoryArt.Device, Color.white, t.price, Data.tools.Contains(t.id), null, () => Buy(t.id));
                }
            if (full && tab != "room")
                foreach (var item in PersonalLab.Catalog.Where(c => c.Decor == (tab == "decor")).OrderBy(c => Benches.Is(c.ID) ? 0 : 1))
                {
                    var c = item;
                    bool owned = Data.ownedLabItems.Contains(c.ID);
                    if (Benches.Is(c.ID))
                    {
                        // An owned bench's button changes its colour; the picture wears it.
                        ShopCard(shelf, c.ID, c.Name, Benches.All.First(b => b.id == c.ID).promise, BenchArt(c), owned ? Benches.TableTint(c.ID) : Color.white, c.Price, owned, null, "ფერის შეცვლა",
                            () =>
                            {
                                if (!owned) { Confirm(c.Name, c.Price, Benches.All.First(b => b.id == c.ID).promise, false, () => BuyBench(c), window, () => Catalogue(tab)); return; }
                                Benches.NextTrim(c.ID); lab.BuildEquipment(); window.Close(); Catalogue(tab);
                            });
                        continue;
                    }
                    Card(c.ID, c.Name, c.Description, c.Decor ? DecorArt.Decor(c.ID) : LabIcons.Get(LabIcon.Flask), Color.white, c.Price, owned,
                        owned ? null : !string.IsNullOrEmpty(c.Unlock) ? "იხსნება: " + c.Unlock
                            : LabProgress.ReputationLevel < c.ReputationLevel ? "საჭირო წოდება: " + LabProgress.RankTitles[c.ReputationLevel] : null,
                        () =>
                        {
                            if (!lab.Buy(c.ID)) return false;
                            bool placed = lab.PlaceAnywhere(c.ID);
                            CompletionCard.Show("ახალი: " + c.Name, placed ? "უკვე შენს ლაბორატორიაში დგას." : "ადგილი დაკავებულია — დადგი „მოწყობიდან“.", "კარგი", null);
                            return true;
                        });
                }
            if (full && tab == "room")
            {
                int level = lab.Level;
                if (level < PersonalLab.ExpansionPrices.Length)
                    Card("expand", StageNames[level + 1], "ლაბორატორიის შემდეგი საფეხური: მეტი ადგილი და ახალი კუთხეები.", LabIcons.Get(LabIcon.Key), Color.white, PersonalLab.ExpansionPrices[level], false,
                        LabProgress.ReputationLevel < PersonalLab.ExpansionReputation[level] ? "საჭირო წოდება: " + LabProgress.RankTitles[PersonalLab.ExpansionReputation[level]] : null, lab.Expand);
                foreach (var kind in new[] { "floor", "wall", "table" })
                    foreach (var style in CozyLabArt.Styles(kind))
                    {
                        var k = kind; var st = style;
                        bool worn = CozyLabArt.Current(k) == st, owned = st.Price == 0 || Data.labStyles.Contains(k + ":" + st.ID);
                        Card(k + ":" + st.ID, st.Name, k == "floor" ? "იატაკი" : k == "wall" ? "კედლები" : "ცდების მაგიდები", LabUI.Rounded(), st.Base, owned ? 0 : st.Price, worn, null,
                            () => lab.Restyle(k, st), "ახლა ეს გაქვს");
                    }
            }
        }

        internal static void ShopCard(Transform shelf, string id, string name, string promise, Sprite sprite, Color tint, int price, bool owned, string locked, string ownedLabel, Action press)
        {
            var card = LabUI.Card(shelf, id, UiTokens.Paper, 16);
            LabUI.Size(card.gameObject, 400, 320, 0);
            var plate = LabUI.Panel(card.transform, "ნივთის სადგამი", UiTokens.LightSage);
            LabUI.Size(plate.gameObject, 124);
            var picture = LabUI.Object(plate.transform, "სურათი", typeof(Image)).GetComponent<Image>();
            picture.sprite = sprite; picture.color = tint; picture.preserveAspect = true; picture.raycastTarget = false;
            LabUI.Fill(picture.rectTransform, 14);
            var title = LabUI.Text(card.transform, name, UiTokens.Title, UiTokens.Ink); title.fontStyle = FontStyles.Bold; title.alignment = TextAlignmentOptions.Center;
            title.enableAutoSizing = true; title.fontSizeMin = UiTokens.Minimum; title.fontSizeMax = UiTokens.Title;
            LabUI.Size(title.gameObject, 44);
            var why = LabUI.Text(card.transform, promise, UiTokens.Label, UiTokens.Ink); why.alignment = TextAlignmentOptions.Center;
            why.enableAutoSizing = true; why.fontSizeMin = UiTokens.Minimum; why.fontSizeMax = UiTokens.Size(UiTokens.Label); why.overflowMode = TextOverflowModes.Ellipsis;
            LabUI.Size(why.gameObject, 78);
            int missing = price - Data.chemCoins;
            string label = owned ? ownedLabel : locked != null ? "ჯერ დაკეტილია" : missing > 0 ? "კიდევ " + missing + " ქიმქოინი" : price == 0 ? "არჩევა" : price + " ქიმქოინი";
            var buy = LabUI.Button(card.transform, label, press, UiTokens.Primary);
            // Many prices, no single action: affordable ones are Sage, so the screen keeps one accent at most (05 §2).
            buy.GetComponent<Image>().color = owned || missing > 0 || locked != null ? LabUI.Soft : UiTokens.LightSage;
            BenchScene.Ink(buy, UiTokens.Minimum, UiTokens.Label);
            if (owned) LabUI.Mark(buy, LabIcon.Check);
            if (locked != null) LabUI.Lock(buy, true, locked);
            else if (!owned && missing > 0) LabUI.Lock(buy, true, "კიდევ " + missing + " ქიმქოინი" + (ConnectedLab.Active ? "." : " — აღმოაჩინე ახალი რეაქცია!"));
        }

        /// <summary>The purchase confirm (05 §5.8), skipped under 20 coins; "No" goes back to the board.</summary>
        private void Confirm(string name, int price, string promise, bool owned, Func<bool> buy, LabWindow board, Action back)
        {
            if (owned) { game.HUD.Notify(name + " უკვე შენია."); return; }
            board.Close(); // one overlay at a time
            if (price < 20) { if (buy() && !CompletionCard.IsOpen) back(); return; }
            CompletionCard.Sheet("იყიდი?", name + " • " + price + " ქიმქოინი\n" + promise, "ვიყიდი", () => buy(), "არა", back);
        }

        private static Sprite BenchArt(LabEquipment item) => item.ID == "molecule" ? PixelArt.Globe() : item.ID == "spectroscope" ? LaboratoryArt.Device
            : Glassware.Get(Glassware.ShapeFor(item.ID), item.Color, 0.5f, 24);

        /// <summary>A hero bench is a moment: its own card with Ketevan's word, then it flies home to the lab.</summary>
        public bool BuyBench(LabEquipment item)
        {
            if (!game.Personal.Buy(item.ID)) return false;
            bool placed = game.Personal.PlaceAnywhere(item.ID);
            GameSaveManager.Instance.Commit();
            var card = CompletionCard.Show("ახალი ხელსაწყო!", Benches.All.First(b => b.id == item.ID).promise + "\nქეთევანი: „კარგ ხელშია! გაუფრთხილდი და გაერთე.“"
                + (placed ? "" : "\nადგილი დაკავებულია — დადგი „მოწყობიდან“."), "მშვენიერია!", () => StartCoroutine(ExhibitionScene.FlyHome(BenchArt(item), game.HUD.LabKeyButton)),
                null, null, item.Name, null, new Color32(176, 122, 30, 255));
            var art = LabUI.Object(card.Body, "სურათი", typeof(Image)).GetComponent<Image>();
            art.sprite = BenchArt(item); art.preserveAspect = true; art.raycastTarget = false;
            LabUI.Size(art.gameObject, 140);
            art.transform.SetSiblingIndex(1);
            Juice.Confetti(card.Card);
            return true;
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

        private static readonly string[] Letters = { "ა", "ბ", "გ" };
        private static readonly Color Untested = new Color32(214, 230, 236, 255);
        private BenchScene investigation;
        private AcidInvestigation acidInvestigation;
        private RectTransform show;
        private NextGlow next;
        private Action solvedAction;
        /// <summary>The mystery in the frame (the opening's acid test is one too).</summary>
        private Mystery mystery;
        public Mystery CurrentMystery => mystery;
        public bool AcidInvestigationOpen => acidInvestigation != null;
        public bool InvestigationOpen => investigation != null || AcidInvestigationOpen;
        public int Predicted { get; private set; } = -1;
        public bool Tested { get; private set; }
        public bool Varied { get; private set; }
        /// <summary>The Vary step is still to do before concluding (04 §9).</summary>
        public bool NeedsVary => mystery?.Vary != null && !Varied;
        /// <summary>The true statement of what is on the bench now.</summary>
        public int Answer => mystery?.Truth ?? 0;

        /// <summary>A classmate's mystery (03 §3); pays its coins, sets its flag and wins a heart, once.</summary>
        public void Investigate(Mystery m, Action solved = null) => Begin(m, () => { Reward(m); solved?.Invoke(); }, null);

        /// <summary>A solved mystery's coins, flag and thank-you, once, whichever screen solved it.</summary>
        /// <param name="quiet">The balance updates without a coin toast (the thanks is the acknowledgement).</param>
        public void Reward(Mystery m, bool quiet = false)
        {
            if (m.Solved) return;
            Missions.Set(m.Flag); Data.chemCoins += m.Coins; if (!quiet) game.HUD.Coins(m.Coins);
            Opening.Instance.Thank(m);
            GameSaveManager.Instance.Commit();
        }

        /// <summary>The opening's "which liquid is the acid?". No purchase gate.</summary>
        public void Investigation(Action<string, string> solved, Action closed)
        {
            if (InvestigationOpen) return;
            acidInvestigation = new AcidInvestigation(solved, () => { acidInvestigation = null; closed?.Invoke(); });
        }

        private void Begin(Mystery m, Action solved, Action closed)
        {
            if (InvestigationOpen) return;
            Predicted = -1; Tested = Varied = false; mystery = m; solvedAction = solved;
            var scene = investigation = BenchScene.Open(m.Title, null);
            show = (RectTransform)LabUI.Object(scene.Stage, "გამოკვლევა").transform;
            LabUI.Fill(show);
            next = NextGlow.On(scene.Window);
            scene.Window.Closed += () => { if (investigation == scene) { investigation = null; mystery = null; } closed?.Invoke(); };
            Page(0, m.Question, m.Intro);
            Setups(i => m.Setups[i].look, i => Untested, Predict);
        }

        /// <summary>One step on the frame: the strip at the top (05 §5.18), the two lines, and the choices in the tray.</summary>
        private void Page(int step, string headline, string detail, params (string label, Color colour, Action act)[] choices)
        {
            Ui.Clear(show);
            Ui.Clear(investigation.Tray);
            var names = mystery.Vary != null ? new[] { "ვარაუდი", "ცდა", "შეცვლა", "დასკვნა" } : new[] { "ვარაუდი", "ცდა", "დასკვნა" };
            var strip = LabUI.Text(show, string.Join("  →  ", names.Select((n, i) => i == step ? "<color=#" + ColorUtility.ToHtmlStringRGB(UiTokens.Sage) + "><b>" + n + "</b></color>" : n)), UiTokens.Label, new Color(1, 1, 1, 0.6f));
            strip.alignment = TextAlignmentOptions.Center;
            var r = strip.rectTransform; r.anchorMin = new Vector2(0, 1); r.anchorMax = Vector2.one; r.pivot = new Vector2(0.5f, 1); r.offsetMin = new Vector2(0, -42); r.offsetMax = new Vector2(0, -6);
            investigation.Headline.text = headline;
            investigation.Detail.text = detail;
            // A page answered on the setups themselves needs no tray.
            investigation.TrayView.gameObject.SetActive(choices.Length > 0);
            next.Target = choices.Length > 0 ? investigation.TrayView : show;
            float width = (Mathf.Max(1200, investigation.Stage.rect.width) - 20 - 10 * (choices.Length - 1)) / Mathf.Max(1, choices.Length);
            foreach (var (label, colour, act) in choices)
            {
                var button = LabUI.Button(investigation.Tray, label, act, UiTokens.Primary);
                button.GetComponent<Image>().color = colour;
                BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Body);
                LabUI.Size(button.gameObject, UiTokens.Primary, width, 0);
            }
        }

        /// <summary>The three setups side by side on the stage; tappable only when <paramref name="tap"/> is given.</summary>
        private void Setups(Func<int, string> line, Func<int, Color> colour, Action<int> tap)
        {
            var row = LabUI.Row(show, "ბოთლები", 18); row.childForceExpandWidth = row.childForceExpandHeight = true;
            var area = (RectTransform)row.transform; area.anchorMin = Vector2.zero; area.anchorMax = Vector2.one; area.offsetMin = new Vector2(16, 44); area.offsetMax = new Vector2(-16, -46);
            for (int i = 0; i < mystery.Setups.Length; i++)
            {
                int pick = i;
                Bottle(row.transform, mystery.ID, i, line(i), colour(i), tap == null ? (Action)null : () => tap(pick));
            }
        }

        private static void Bottle(Transform row, string mysteryID, int i, string line, Color colour, Action tap)
        {
            var card = tap != null ? (Component)LabUI.Button(row, "", tap, 220) : LabUI.Card(row, "ბოთლი", UiTokens.Paper, 12);
            LabUI.Size(card.gameObject, 220, 300, 1);
            if (card is Button b) b.GetComponent<Image>().color = UiTokens.Paper;
            var glass = LabUI.Object(card.transform, "ბოთლი", typeof(Image)).GetComponent<Image>();
            glass.sprite = ChemistryGame.BenchArt.Investigation(mysteryID, i, colour); glass.preserveAspect = true; glass.raycastTarget = false;
            var g = glass.rectTransform; g.anchorMin = g.anchorMax = new Vector2(0.5f, 1); g.pivot = new Vector2(0.5f, 1); g.anchoredPosition = new Vector2(0, -12); g.sizeDelta = new Vector2(90, 110);
            var text = card is Button ? card.GetComponentInChildren<TMP_Text>() : LabUI.Text(card.transform, "", UiTokens.Body, UiTokens.Ink);
            text.text = "<b>" + Letters[i] + "</b>\n" + line;
            text.color = UiTokens.Ink; text.alignment = TextAlignmentOptions.Bottom;
            text.enableAutoSizing = true; text.fontSizeMin = UiTokens.Minimum; text.fontSizeMax = UiTokens.Body;
            var r = text.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = new Vector2(10, 14); r.offsetMax = new Vector2(-10, -124);
            if (card is Image) card.gameObject.GetComponent<VerticalLayoutGroup>().enabled = false;
        }

        public void Predict(int bottle)
        {
            if (investigation == null) return;
            Predicted = bottle;
            Page(1, mystery.Test, "შენი ვარაუდი: " + Letters[bottle], (mystery.Run, UiTokens.Accent, Test));
            Setups(i => mystery.Setups[i].look, i => Untested, null);
        }

        private static string Result(string look, string result) => look + "\n<b>" + result + "</b>";

        public void Test()
        {
            if (investigation == null) return;
            Tested = true;
            AmbientAudio.Instance?.Sparkle();
            if (mystery.Vary != null) ShowVary(-1); else ShowConclude(null);
        }

        /// <summary>Changes one thing and shows the three setups again.</summary>
        public void Vary(int change)
        {
            if (investigation == null || !Tested || mystery.Vary == null) return;
            Varied = true;
            AmbientAudio.Instance?.Sparkle();
            ShowVary(change);
        }

        private void ShowVary(int change)
        {
            var choices = mystery.Vary.Select((v, i) => (v.change, i == change ? UiTokens.Sage : UiTokens.Paper, (Action)(() => Vary(i)))).ToList();
            if (Varied) choices.Add(("დასკვნა", UiTokens.Accent, () => ShowConclude(null)));
            Page(2, change < 0 ? "ახლა ერთი რამ შეცვალე" : mystery.Vary[change].change, change < 0 ? "რა მოხდება მაშინ?" : "დანარჩენი ყველაფერი იგივეა.", choices.ToArray());
            Setups(i => Result(mystery.Setups[i].look, change < 0 ? mystery.Setups[i].result : mystery.Vary[change].shown[i].result), i => change < 0 ? mystery.Setups[i].colour : mystery.Vary[change].shown[i].colour, null);
        }

        private void ShowConclude(string reply)
        {
            Page(mystery.Vary != null ? 3 : 2, reply ?? "რა გაარკვიე?", reply == null ? "აირჩიე ის, რასაც შედეგები ამტკიცებს." : "სცადე კიდევ ერთხელ.",
                mystery.Statements.Select((s, i) => (s.text, UiTokens.Paper, (Action)(() => Conclude(i)))).ToArray());
            Setups(i => Result(mystery.Setups[i].look, mystery.Setups[i].result), i => mystery.Setups[i].colour, null);
        }

        public void Conclude(int statement)
        {
            if (investigation == null || !Tested || NeedsVary) return;
            if (statement != Answer) { ShowConclude(mystery.Statements[statement].reply); return; }
            Page(mystery.Vary != null ? 3 : 2, mystery.Statements[statement].text, "",
                (mystery.Coins > 0 ? "ექსპონატად! +" + mystery.Coins + " ქიმქოინი" : "ექსპონატად!", UiTokens.Accent, () =>
                {
                    var then = solvedAction; solvedAction = null;
                    then?.Invoke();
                    investigation?.Window.Close();
                }));
            string guess = Predicted == mystery.Answer ? "" : "ვარაუდი შეცდა — ესაა მეცნიერება! ცდამ სიმართლე გვითხრა.\n\n";
            var text = LabUI.Text(show, guess + mystery.Conclusion, UiTokens.Title, UiTokens.Paper);
            text.alignment = TextAlignmentOptions.Center;
            text.enableAutoSizing = true; text.fontSizeMin = UiTokens.Minimum; text.fontSizeMax = UiTokens.Size(UiTokens.Title);
            var r = text.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = new Vector2(80, 50); r.offsetMax = new Vector2(-80, -60);
            Juice.Confetti(show);
        }

        // ------------------------------------------------------------------ the exhibition hall

        /// <summary>The redesign's hall (07 §7): 6 groups of 3 cases, one group per chapter, in three rows beside the central aisle.</summary>
        public static Vector2 CasePoint(int chapter, int i) =>
            new Vector2((chapter % 2 == 1 ? -6.6f : 6.6f) + (i - 1) * 1.6f, new[] { 1.4f, -1.1f, -3.6f }[Mathf.Clamp((chapter - 1) / 2, 0, 2)]);
        private readonly SpriteRenderer[] cases = new SpriteRenderer[6 * Chapters.Needed];
        /// <summary>Cases lit now, for checks.</summary>
        public int LitCases => casesBuilt.Sum(Chapters.NeededIn);

        /// <summary>Three spotlit cases per finished goal; the hall keeps showing them afterwards. Unearned cases stand dark.</summary>
        public void BuildCases()
        {
            var hall = game.Areas.Room("exhibition");
            if (cases[0] == null)
                for (int c = 1; c <= 6; c++)
                    for (int i = 0; i < Chapters.Needed; i++)
                    {
                        var at = CasePoint(c, i);
                        var art = cases[(c - 1) * Chapters.Needed + i] = LaboratoryArt.Draw(hall, "ვიტრინა", at, RoomArt.DisplayCase(1), -50 - Mathf.RoundToInt(at.y * 10));
                        art.color = new Color(0.35f, 0.33f, 0.4f);
                        var box = art.gameObject.AddComponent<BoxCollider2D>(); box.size = new Vector2(1.2f, 0.5f); box.offset = new Vector2(0, 0.25f);
                        AcademyArt.ContactShadow(hall, at, 1.5f);
                    }
            for (int chapter = 1; chapter <= 6; chapter++)
            {
                var pinned = Chapters.Pins(chapter);
                if (pinned.Count < Chapters.NeededIn(chapter) || casesBuilt.Contains(chapter)) continue;
                casesBuilt.Add(chapter);
                for (int i = 0; i < Chapters.NeededIn(chapter); i++)
                {
                    var art = cases[(chapter - 1) * Chapters.Needed + i];
                    art.color = Color.white;
                    // What the player made working stands in its case as itself: the machine, the lit lamp; other finds as a sample.
                    var specimen = pinned[i] == Opening.FirstMachine ? DecorArt.Decor(Opening.FirstMachine) : pinned[i] == Opening.NikaLamp ? OutcomeArt.Lamp(true)
                        : LabFixtures.Sample(Glassware.ShapeFor(pinned[i]), ExhibitColor(pinned[i]));
                    LaboratoryArt.Draw(art.transform, "ნიმუში", new Vector2(0, 0.94f), specimen, art.sortingOrder + 1);
                    if (pinned[i] == Opening.AcidTest)
                        WorldInteractable.Create(hall, CasePoint(chapter, i) + new Vector2(0, -0.65f), new Vector2(1.5f, 1.4f), 2.6f,
                            () => "[E] გამოკვლევის მტკიცებულება", AcidInvestigation.OpenExhibit,
                            () => !game.Personal.Inside && game.Areas.Current == "exhibition", Glow.Optional);
                    LabAtmosphere.Instance?.AddGlow(hall, CasePoint(chapter, i) + new Vector2(0, 1.4f), new Color(1f, 0.92f, 0.7f), 1.6f, false);
                }
                // A banner for each finished exhibition, along the back wall.
                var banner = LaboratoryArt.Draw(hall, "გამოფენის ბანერი", new Vector2(new[] { -9.6f, -8.1f, -3.4f, -1.9f, 9.2f, 10.4f }[chapter - 1], SchoolAreas.BackWall + 2.3f), RoomArt.Banner, -286);
                banner.transform.localScale = new Vector3(0.45f, 0.7f, 1);
            }
            Physics2D.SyncTransforms();
        }

        /// <summary>The old flow's cases (before the redesign): three per finished goal above the old stands.</summary>
        private void OnDestroy() { if (Instance == this) Instance = null; }
    }
}
