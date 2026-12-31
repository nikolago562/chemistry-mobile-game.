using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Hint = ChemistryGame.Workshop.Hint;
using Kind = ChemistryGame.Workshop.Kind;
using Table = ChemistryGame.Workshop.Table;

namespace ChemistryGame
{
    /// <summary>
    /// One workshop table up close, worked by hand: parts are dragged from the tray (or tapped), the valve and the flame are turned,
    /// and a drop can be dried on a glass slide to see what is in it. The whole room goes on running meanwhile.
    /// </summary>
    public sealed partial class WorkshopTable : MonoBehaviour
    {
        public static WorkshopTable Current { get; private set; }
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        private static Workshop Shop => Lab.workshop;

        // Board space, as in SaltBench: 1000 × 440, origin in the middle.
        private static readonly Vector2 Board = new Vector2(1000, 440), LensAt = new Vector2(-385, 42), SlideAt = new Vector2(385, 34);
        private const float Floor = -185, PipeY = 178, OutY = -150, Reach = 190, DropSeconds = 2.4f;
        private static readonly Color32 Ink = RoomArt.Ink, Copper = new Color32(204, 116, 70, 255), PaleCopper = new Color32(246, 178, 122, 255), DarkCopper = new Color32(134, 70, 48, 255),
            Water = new Color32(120, 196, 226, 255), Salt = new Color32(250, 250, 255, 255), Sand = new Color32(196, 146, 82, 255);

        private float Middle => table.kind == Kind.Reactor ? 70 : -60;
        /// <summary>The tube a part was let go over; -1 for a tap, which takes the one that needs it.</summary>
        private int aim = -1;

        private Table table;
        private BenchScene scene;
        private RectTransform board, vessel, crystal, dial, valve, slide;
        private Image level, cone, stream, coil, flame, drip, bead, lens;
        private Image[] arrows, steam, bubbles, heap, sands, ticks, dots, ring;
        private GameObject inlet, outlet;
        private TMP_Text force, lensWords;
        private Guide guide;
        private readonly Dictionary<string, RectTransform> tiles = new Dictionary<string, RectTransform>();
        private QuickSlots slots;
        private string offered, said;
        private float hold, nextDrop, wetFor = -1;
        private SaltMix tried;
        private int notch = -1;

        public string Headline => scene.Headline.text;
        public RectTransform BoardRect => board;
        public RectTransform Tile(string id) => tiles[id];
        public Vector2 PlaceFor(string id) => PlaceOf(id);

        /// <param name="leak">The gas bench's leak test in place of the bench.</param>
        public static void Open(Table table, bool leak = false)
        {
            if (Current != null) return;
            var scene = BenchScene.Open(leak ? "გაჟონვის ცდა" : WorkshopRoom.Name(table.kind), null);
            var self = scene.Window.gameObject.AddComponent<WorkshopTable>();
            self.table = table; self.leak = leak; self.scene = scene; Current = self;
            scene.Window.Closed += () => { if (Current == self) Current = null; GameSaveManager.Instance.Commit(); };
            self.Build(); self.Update();
        }

        // ------------------------------------------------------------ the picture

        private Image Box(string name, Vector2 at, Vector2 size, Color color, Sprite sprite = null, Transform parent = null) => ReactionWorkbench.Rect(parent == null ? board : parent, name, at, size, color, sprite);
        private Image[] Boxes(int count, string name, Vector2 size, Color color, Sprite sprite = null, Transform parent = null)
        {
            var all = new Image[count]; for (int i = 0; i < count; i++) { all[i] = Box(name, Vector2.zero, size, color, sprite, parent); all[i].enabled = false; }
            return all;
        }
        private GameObject Group(string name)
        {
            var group = (RectTransform)LabUI.Object(board, name).transform; group.anchorMin = group.anchorMax = new Vector2(0.5f, 0.5f); group.sizeDelta = Vector2.zero; group.anchoredPosition = Vector2.zero;
            return group.gameObject;
        }
        /// <summary>A copper-jointed pipe lying flat.</summary>
        private void Tube(Transform group, float from, float to, float y)
        {
            Vector2 at = new Vector2((from + to) / 2, y); float width = to - from;
            Box("მილი", at, new Vector2(width, 34), Ink, null, group); Box("მილი", at, new Vector2(width, 26), new Color32(70, 108, 116, 255), null, group); Box("ბზინვა", at + new Vector2(0, 8), new Vector2(width, 4), new Color32(150, 190, 192, 255), null, group);
            foreach (float x in new[] { from + 10, to - 10 }) { Box("რგოლი", new Vector2(x, y), new Vector2(20, 44), Ink, null, group); Box("რგოლი", new Vector2(x, y), new Vector2(12, 36), Copper, null, group); }
        }

        private Vector2 Size => table.kind switch { Kind.Source => new Vector2(280, 240), Kind.Filter => new Vector2(180, 130), Kind.Dish => new Vector2(380, 100), Kind.Heater => new Vector2(220, 160), Kind.Cooler => new Vector2(200, 130), Kind.Mold => new Vector2(220, 110), Kind.Reactor => new Vector2(200, 110), _ => new Vector2(270, 250) };
        private float Bottom => table.kind == Kind.Heater ? -92 : Floor + 8;
        private float SpoutX => table.kind == Kind.Filter || table.kind == Kind.Cooler ? Middle : Middle - Size.x / 2 + 50;

        private void Build()
        {
            board = (RectTransform)LabUI.Object(scene.Stage, "დაფა").transform;
            board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = Board;
            scene.Stage.gameObject.AddComponent<RectMask2D>();
            scene.Stage.GetComponent<Image>().color = WorkshopLook.Now.Stage;
            Box("სინათლე", new Vector2(Middle, 60), new Vector2(900, 620), new Color(1, 0.7f, 0.34f, 0.16f), DecorArt.Soft());
            Box("მაგიდა", new Vector2(0, Floor - 45), new Vector2(2600, 106), new Color32(134, 88, 54, 255)); Box("მაგიდის კიდე", new Vector2(0, Floor + 5), new Vector2(2600, 6), new Color32(214, 156, 96, 255));

            inlet = Group("შემომავალი მილი"); Tube(inlet.transform, -900, SpoutX + 22, PipeY); Box("ცხვირი", new Vector2(SpoutX, PipeY - 26), new Vector2(34, 26), Ink, null, inlet.transform); Box("ცხვირი", new Vector2(SpoutX, PipeY - 26), new Vector2(24, 22), Copper, null, inlet.transform);
            stream = Box("ნაკადი", new Vector2(SpoutX, PipeY - 38), new Vector2(12, 10), Water); stream.rectTransform.pivot = new Vector2(0.5f, 1);
            outlet = Group("გამავალი მილი");
            if (table.HasOutlet)
            {
                if (table.kind == Kind.Heater) { Box("ყელი", new Vector2(Middle, 118), new Vector2(44, 100), Ink, null, outlet.transform); Box("ყელი", new Vector2(Middle, 118), new Vector2(32, 96), new Color32(70, 108, 116, 255), null, outlet.transform); Tube(outlet.transform, Middle - 22, 900, PipeY - 10); }
                else Tube(outlet.transform, Middle + Size.x / 2 - 4, 900, OutY);
            }

            if (table.kind == Kind.Heater)
            {
                foreach (int side in new[] { -1, 1 }) SaltBench.Segment(board, new Vector2(Middle + side * 96, -92), new Vector2(Middle + side * 120, Floor + 4), 10, Ink);
                Box("ბადე", new Vector2(Middle, -97), new Vector2(230, 10), Ink); Box("სანთურა", new Vector2(Middle, -168), new Vector2(64, 30), Ink); Box("სანთურა", new Vector2(Middle, -168), new Vector2(54, 22), Copper);
                flame = Box("ალი", new Vector2(Middle, -154), new Vector2(60, 60), Color.white, FlameSprite); flame.rectTransform.pivot = new Vector2(0.5f, 0);
            }
            vessel = (RectTransform)LabUI.Object(board, "ჭურჭელი").transform; vessel.anchorMin = vessel.anchorMax = new Vector2(0.5f, 0.5f);
            vessel.anchoredPosition = new Vector2(Middle, Bottom + Size.y / 2); vessel.sizeDelta = Size;
            level = SaltBench.Level(vessel, new Vector2(0, -Size.y / 2), Size.x - 12, Color.white);
            bubbles = Boxes(8, "ბუშტი", Vector2.one * 11, new Color(1, 1, 1, 0.75f), Round, vessel);
            heap = Boxes(26, "მარილი", Vector2.one * 17, Color.white, SaltBench.Cube, vessel);
            sands = Boxes(14, "ქვიშა", new Vector2(13, 9), Sand, null, vessel);
            if (table.kind == Kind.Seed)
            {
                Box("ჯოხი", new Vector2(0, Size.y / 2 + 4), new Vector2(Size.x + 40, 12), new Color32(160, 110, 66, 255), null, vessel);
                var thread = Box("ძაფი", new Vector2(0, Size.y / 2), new Vector2(3, 150), RoomArt.Cream, null, vessel); thread.rectTransform.pivot = new Vector2(0.5f, 1);
                crystal = Box("კრისტალი", new Vector2(0, -36), Vector2.one * 20, Color.white, null, vessel).rectTransform;
            }
            if (!Bare) SaltBench.Glass(vessel, Size.x, Size.y, table.kind != Kind.Dish);
            if (table.kind == Kind.Filter)
            {
                var stem = Box("ღერო", new Vector2(Middle, 24), new Vector2(12, 60), new Color32(196, 228, 224, 120)); stem.transform.SetSiblingIndex(vessel.GetSiblingIndex());
                Box("ქაღალდი", new Vector2(Middle, 88), new Vector2(190, 120), new Color32(250, 244, 226, 255), SaltBench.Cone);
                cone = Box("ძაბრის წყალი", new Vector2(Middle, 84), new Vector2(172, 108), Color.white, SaltBench.Cone); cone.type = Image.Type.Filled; cone.fillMethod = Image.FillMethod.Vertical; cone.fillOrigin = 0;
                foreach (var grain in sands) grain.transform.SetParent(board, false);
                Box("ძაბრი", new Vector2(Middle, 70), new Vector2(222, 176), Color.white, SaltBench.FunnelGlass);
            }
            if (table.kind == Kind.Cooler) coil = Box("კოჭა", new Vector2(Middle, 78), new Vector2(150, 150), Color.white, CoilSprite);
            drip = Box("წვეთი", Vector2.zero, new Vector2(16, 20), Color.white, ValveBench.DropSprite); drip.enabled = false;
            steam = Boxes(6, "ორთქლი", new Vector2(24, 30), Color.white, SaltBench.Wisp);
            arrows = Boxes(5, "საით", new Vector2(24, 19), Color.white, WorkshopRoom.DropSprite);

            if (Craft) BuildCraft();
            if (table.TakesValve || table.kind == Kind.Heater || Craft && !Bare)
            {
                var at = Craft ? DialAt : table.kind == Kind.Heater ? new Vector2(190, -118) : new Vector2(230, OutY + 26);
                valve = Box("ონკანის ტანი", at, new Vector2(92, 92), Color.white, ValveBody).rectTransform;
                dial = Box("სახელური", at, new Vector2(104, 104), Color.white, table.kind == Kind.Heater || table.kind == Kind.Mold ? KnobSprite : WheelSprite).rectTransform;
                ticks = Boxes(11, "დანაყოფი", new Vector2(10, 10), Color.white, Round);
                for (int i = 0; i < ticks.Length; i++) { float a = Mathf.Lerp(-135, 135, i / 10f) * Mathf.Deg2Rad; ticks[i].rectTransform.anchoredPosition = at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * 72; }
                force = SaltBench.Label("", at + (table.kind == Kind.Reactor ? new Vector2(128, 0) : new Vector2(0, 94)), 24, board);
                var pad = Box("შეხება", at, new Vector2(Craft ? 160 : 210, 190), new Color(1, 1, 1, 0.004f)); pad.raycastTarget = true;
                pad.gameObject.AddComponent<ValveBench.Slide>().Moved = e =>
                {
                    if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var finger)) return;
                    var d = finger - at; float angle = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
                    if (table.kind == Kind.Mold) { if (d.magnitude > 12) StirTo(angle); return; }
                    if (d.magnitude > 12 && Mathf.Abs(angle) < 165) Turn((Mathf.Clamp(angle, -135, 135) + 135) / 270); // the gap at the bottom never flips it over
                };
            }

            lens = Box("ლინზა", LensAt, new Vector2(196, 196), Color.white, LensSprite);
            dots = Boxes(20, "ნაწილაკი", Vector2.one * 15, Color.white, Round, lens.transform);
            lensWords = SaltBench.Label("", LensAt + new Vector2(0, -116), 22, board);
            if (!Craft)
            {
            slide = Box("მინა", SlideAt, new Vector2(170, 16), new Color32(196, 228, 224, 255)).rectTransform; Box("თარო", SlideAt + new Vector2(0, -15), new Vector2(200, 14), new Color32(134, 88, 54, 255));
            bead = Box("წვეთი მინაზე", SlideAt + new Vector2(0, 20), new Vector2(80, 26), Water, Round); bead.enabled = false;
            ring = Boxes(9, "კვალი", Vector2.one * 11, Salt, SaltBench.Cube); for (int i = 0; i < ring.Length; i++) ring[i].rectTransform.anchoredPosition = SlideAt + new Vector2(-40 + i * 10, 13 + i % 2 * 4);
            }

            if (table.kind == Kind.Reactor && !leak && Shop.Seals) leakTool = (RectTransform)scene.Tool("ჟონვის ცდა", () => { var bench = table; scene.Window.Close(); Open(bench, true); }, false).transform;
            if (!leak) scene.Tool("დაცლა", () => Do("drain"), false);
            foreach (var word in scene.Stage.GetComponentsInChildren<TMP_Text>()) if (word.transform.parent == scene.Stage) { word.transform.SetAsLastSibling(); word.rectTransform.anchoredPosition = new Vector2(16, 2); } // "virtual experiment", on the table
            BuildPour(); if (Shop.HubCalls) slots = QuickSlots.Beside(scene.Stage);
            guide = Guide.Under(scene);
            board.localScale = Vector3.zero; // laid out on its first Update
        }

        // ------------------------------------------------------------ what the hands do

        /// <summary>Turns the valve, or the flame on the heater: 0 shut, 1 wide open.</summary>
        public void Turn(float to)
        {
            if (table.kind == Kind.Heater) table.heat = table.mix.water > 0 ? to : 0;
            else if (table.Valved || table.kind == Kind.Reactor) table.open = to < 0.04f ? 0 : to;
            else return;
            int now = Mathf.RoundToInt(to * 10); if (now == notch) return;
            notch = now; if (Audible) AmbientAudio.Instance?.Ratchet(0.85f + now * 0.04f);
        }

        /// <summary>One move with one thing from the tray; false when nothing happened.</summary>
        public bool Do(string what)
        {
            bool done;
            switch (what)
            {
                case "sample": done = Shop.Pour(table); if (done) { Say("ნიმუში ავზშია", "მღვრიეა: წყალში ქვიშაც არის და გახსნილი მარილიც."); Splash(); } break;
                case "water": done = Shop.Dilute(table); if (done) { Say("წყალი დაემატა", "მარილი იმდენივეა, წყალი მეტი. ასეთ წყალს კრისტალი გვიან გაუჩნდება."); Splash(); } break;
                case "take": done = Shop.Fill(table); if (done) { Splash(); Say("კოლბა " + QuickSlots.Letter(Shop.hand) + ": " + Mathf.RoundToInt(Shop.Hand.water) + " გ", "ახლა სხვა მაგიდასთან წაიღე."); } break;
                case "tilt": return HoldFlask(!tilting);
                case "give": done = Shop.PourIn(table); if (done) Splash(); break;
                case "paper": done = Shop.Clean(table); if (done) { Say("ახალი ქაღალდი დევს", "ქვიშა ძველ ქაღალდთან ერთად წავიდა."); Seat(0.8f); } break;
                case "coil": done = Shop.FitCoil(table); if (done) { Say("ცივი კოჭა დგას", "ორთქლი აქ გაცივდება და წვეთებად ჩამოვა."); Seat(1); Juice.Bounce(coil.transform); } break;
                case "valve":
                    done = Shop.FitValve(table); if (!done) break;
                    Seat(table.Valved ? 1.3f : 0.9f); Juice.Bounce(valve);
                    if (table.Valved) { Juice.Sparkle(dial, 10); Say("ონკანი შენი აწყობილია!", "ატრიალე და ნაკადს უყურე."); } else Say("ტანი დგას", "ახლა სახელური დაამატე.");
                    break;
                case "scrape":
                    float grams = Shop.Collect(table, Lab); done = grams > 0; if (!done) break;
                    Say("+" + Mathf.Max(1, Mathf.RoundToInt(grams)) + " გ სუფთა მარილი", "შენს ქილაშია."); Win(); break;
                case "crystal": done = Shop.Keep(table); if (done) { Say("ეს კრისტალი შენია!", "კედელზე, შენს თაროზე დევს. ძაფზე ახალი მარცვალია."); Win(); } break;
                case "drop": done = table.mix.water > 0.5f && wetFor < 0; if (done) { wetFor = 0; tried = new SaltMix(table.mix.water, table.mix.salt, table.mix.sand); if (Audible) AmbientAudio.Instance?.Drop(1.2f); Say("ერთი წვეთი მინაზე", "დროს ვაჩქარებთ, რომ გაშრეს."); } break;
                case "drain": done = Shop.Drain(table); if (done) { Say("დაცლილია", "თავიდან შეგიძლია დაიწყო."); Splash(); } break;
                default: done = DoCraft(what); break;
            }
            if (done) GameSaveManager.Instance.Commit();
            return done;
        }

        private static bool Audible => !GameSaveManager.Instance.Data.effectsOff;
        private static void Splash() { if (Audible) AmbientAudio.Instance?.Splash(); }
        private static void Seat(float pitch) { if (Audible) AmbientAudio.Instance?.Clink(pitch); }
        private void Win() { Juice.Sparkle(vessel, 12); if (Audible) AmbientAudio.Instance?.Sparkle(); }

        private Vector2 PlaceOf(string id) => id switch { "valve" => valve.anchoredPosition, "coil" => new Vector2(Middle, 78), "paper" => new Vector2(Middle, 88), "drop" => SlideAt, "pour" or "release" or "form0" or "form1" or "form2" or "form4" => FormAt, "pick" => FormAt + new Vector2(0, 130), "outlet" => new Vector2(ColumnX + 76, LineY(2)), "gasket" => SealAt, "chalk" => ChalkAt, "vinegar" => FunnelAt, "candle" or "lime" or "float" => CellAt, "load" => JarAt, "form3" => FormAt, "flip" => new Vector2(Middle, 0), "seal2" or "seal4" or "seal5" or "tight" or "loose" or "press" or "join" => JointAt, "note" => new Vector2(TubeX(0) / 2 + TubeX(1) / 2, -40), _ => new Vector2(Middle, Bottom + Size.y / 2) };
        private void Put(string id, string name, Sprite sprite, Color color) => tiles[id] = SaltBench.Tile(scene, name, sprite, color, () => Do(id), e =>
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var at) && (Sided && id != "load" && id != "note" && id != "dip" ? OverTubes(at) : Vector2.Distance(at, PlaceOf(id)) < Reach)) Do(id);
            aim = -1;
        }, _ => { });

        /// <summary>On a narrow screen the tiles give way, so none is left out of sight past the edge.</summary>
        private void FitTray()
        {
            float width = scene.TrayView.rect.width; if (width == fitted || width <= 0 || tiles.Count == 0) return;
            fitted = width; float each = Mathf.Min(178, (width - 24) / tiles.Count - 12);
            foreach (var tile in tiles.Values) LabUI.Size(tile.gameObject, 112, each, 0);
        }
        private float fitted;
        private GameObject why;

        /// <summary>The tray changes only with what is possible, so a finger never loses a part.</summary>
        private void Tray()
        {
            var mix = table.mix; bool full = Shop.Hand.water >= Shop.FlaskCapacity - 0.5f;
            var now = new List<string>();
            if (table.kind == Kind.Source && table.Room >= SaltLab.Portion.water - 0.01f) now.Add("sample");
            if (table.Dry && mix.sand < 0.01f) now.Add("scrape");
            if (table.crystal >= Workshop.SmallestCrystal) now.Add("crystal");
            if (table.kind == Kind.Cooler && !table.coil) now.Add("coil");
            if (table.sand > 0.01f) now.Add("paper");
            if (table.TakesValve && !table.Valved) now.Add("valve");
            if (!Bare && (tilting || Shop.Hand.water > 0 && table.Room > 0.5f)) { now.Add("tilt"); if (Shop.tilted && !tilting) now.Add("give"); }
            if (mix.water > 0.5f && !full && (!Craft || table.kind == Kind.Mold && table.powder <= 0)) now.Add("take"); // too much can go back
            if (mix.water > 0.5f && !Craft) now.Add("drop");
            TrayCraft(now);
            if (table.kind == Kind.Source && !table.mix.Empty && table.Room >= 50) now.Add("water");
            string key = string.Join(",", now) + table.valve + table.shape + "/" + Shop.stars + "/" + Shop.doses + Shop.hand + tilting; if (key == offered) return;
            offered = key; tiles.Clear(); Ui.Clear(scene.Tray);
            foreach (string id in now)
                switch (id)
                {
                    case "sample": Put(id, "ნიმუში", SaltLineArt.Carried(8, true), Color.white); break;
                    case "scrape": Put(id, "შპატელი", ScraperSprite, Color.white); break;
                    case "crystal": Put(id, "კრისტალის აღება", CrystalSprite(3, table.cloudy), Color.white); break;
                    case "coil": Put(id, "ცივი კოჭა", CoilSprite, Color.white); break;
                    case "paper": Put(id, "ახალი ქაღალდი", SaltBench.Cone, new Color32(214, 200, 168, 255)); break;
                    case "valve": Put(id, table.valve == 0 ? "ონკანის ტანი" : "სახელური", table.valve == 0 ? ValveBody : WheelSprite, Color.white); break;
                    case "tilt": Put(id, tilting ? "კოლბის დადება" : "ხელით ჩასხმა", SaltLineArt.Carried(6, Shop.Hand.sand > 0.01f), Color.white); if (tilting) tiles[id].GetComponent<Image>().color = UiTokens.Sage; break;
                    case "give": Put(id, "ერთბაშად", SaltLineArt.Carried(6, Shop.Hand.sand > 0.01f), Color.white); break;
                    case "take": Put(id, Shop.HubCalls ? "კოლბაში: " + QuickSlots.Letter(Shop.hand) : "კოლბაში აღება", SaltLineArt.Carried(0, false), Color.white); break;
                    case "drop": Put(id, "წვეთის ცდა", ValveBench.DropSprite, Color.white); break;
                    case "water": Put(id, "+ წყალი", SaltLineArt.Carried(5, false), Color.white); break;
                    default: PutCraft(id); break;
                }
            fitted = 0;
        }

        // ------------------------------------------------------------ every frame

        private void Update()
        {
            var area = scene.Stage.rect; board.localScale = Vector3.one * Mathf.Min(area.width / Board.x, area.height / Board.y);
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f), t = Juice.Calm ? 0.3f : Time.unscaledTime;
            if (table.kind == Kind.Filter)
            {
                if (table.sand > 5 && (table.mix.water > 12 || Shop.From(table) != null) && table.mix.sand < 0.01f) ScienceClip.First(scene, ScienceClip.Filter); // the sand is on the paper and the water below is clear; a pipe carries that water off at once
                if (why == null) why = ScienceClip.Button(scene, ScienceClip.Filter); else if (!why.activeSelf && Shop.HasClip(ScienceClip.Filter)) why.SetActive(true);
            }
            var to = Shop.To(table); var from = Shop.From(table); var mix = table.mix;
            bool runsIn = to != null && to.flowing, runsOut = from != null && from.flowing;
            float height = Mathf.Clamp01(mix.water / table.Capacity) * (Size.y - 14), surface = Bottom + height;

            inlet.SetActive(to != null); outlet.SetActive(table.kind != Kind.Heater ? table.HasOutlet : from != null);
            SaltBench.Set(level, height); SaltBench.Tint(level, mix);
            float strength = to?.strength ?? 0;
            stream.enabled = runsIn && table.kind != Kind.Cooler;
            if (stream.enabled)
            {
                float end = table.kind == Kind.Filter ? 60 + 70 * Mathf.Clamp01(table.top.water / 100) : surface;
                stream.rectTransform.sizeDelta = new Vector2(Mathf.Lerp(4, 30, strength), PipeY - 38 - end); stream.color = to.sandy ? new Color32(190, 164, 116, 255) : Water;
            }
            if (cone != null) { cone.fillAmount = table.top.water <= 0 ? 0 : Mathf.Pow(Mathf.Clamp01(table.top.water / 100), 0.45f) * 0.95f; cone.color = SaltBench.LiquidColor(table.top); }
            Solids(mix, t);

            for (int i = 0; i < arrows.Length; i++)
            {   // the way out: shape and movement tell where it goes
                arrows[i].enabled = runsOut; if (!runsOut) continue;
                float speed = table.Valved ? 40 + 260 * table.open : 170, start = Middle + (table.kind == Kind.Heater ? 40 : Size.x / 2 + 10);
                arrows[i].rectTransform.anchoredPosition = new Vector2(start + Mathf.Repeat(t * speed + i * 110, 550), table.kind == Kind.Heater ? PipeY - 10 : OutY); arrows[i].color = table.kind == Kind.Heater ? Color.white : from.sandy ? new Color32(226, 178, 96, 255) : new Color32(160, 226, 246, 255);
            }
            bool boils = table.kind == Kind.Heater && table.heat > 0 && mix.water > 0, lost = boils && from?.path == null || table.kind == Kind.Cooler && runsIn && !table.coil;
            for (int i = 0; i < steam.Length; i++)
            {
                bool slow = (table.kind == Kind.Dish || table.kind == Kind.Seed) && mix.water > 0 && i < 3; steam[i].enabled = lost || slow; if (!steam[i].enabled) continue;
                float k = Mathf.Repeat(t * (lost ? 0.7f : 0.35f) + i * 0.37f, 1); steam[i].color = new Color(1, 1, 1, 0.8f * Mathf.Sin(k * Mathf.PI));
                steam[i].rectTransform.anchoredPosition = new Vector2(Middle + (i % 3 - 1) * 60 + Mathf.Sin(k * 6 + i) * 6, (table.kind == Kind.Cooler ? 120 : lost ? 70 : surface + 10) + k * 90);
            }
            for (int i = 0; i < bubbles.Length; i++)
            {
                bubbles[i].enabled = boils && height > 24 && i < 2 + table.heat * 6; if (!bubbles[i].enabled) continue;
                bubbles[i].rectTransform.anchoredPosition = new Vector2((i * 37 % 100 / 100f - 0.5f) * (Size.x - 50), -Size.y / 2 + 8 + Mathf.Repeat(t * (0.5f + table.heat) + i * 0.29f, 1) * (height - 16));
            }
            if (flame != null) { flame.enabled = table.heat > 0; flame.rectTransform.sizeDelta = new Vector2(34 + 34 * table.heat, 20 + 50 * table.heat + (Juice.Calm ? 0 : 4 * Mathf.Sin(t * 17))); }
            if (coil != null) coil.color = table.coil ? Color.white : new Color(1, 1, 1, 0.2f);
            bool drips = table.kind == Kind.Cooler && runsIn && table.coil || table.kind == Kind.Filter && table.top.water > 0 && table.mix.water < table.Capacity;
            drip.enabled = drips; if (drips) { float k = Mathf.Repeat(t * 1.8f, 1), top = table.kind == Kind.Cooler ? 0 : -8; drip.rectTransform.anchoredPosition = new Vector2(Middle, Mathf.Lerp(top, surface + 8, k * k)); drip.color = table.kind == Kind.Filter && table.rough && table.top.sand > 0.01f ? new Color32(214, 168, 100, 255) : Color.white; }
            if (crystal != null)
            {
                int size = CrystalSize(table.crystal); crystal.GetComponent<Image>().sprite = CrystalSprite(size, table.cloudy); crystal.sizeDelta = Vector2.one * (22 + 108 * Mathf.Pow(table.crystal / Workshop.BiggestCrystal, 1 / 3f));
                crystal.anchoredPosition = new Vector2(table.rough && !Juice.Calm ? Mathf.Sin(t * 30) * 5 : 0, -36);
            }
            if (Craft) DrawCraft(t);
            DrawPour(dt, surface); Dial(); Lens(boils, t); Slide(dt); Sounds(runsIn || drips, runsOut, strength); Tray(); FitTray(); Words(boils, lost, runsIn); Lead();
        }

        private void Solids(SaltMix mix, float t)
        {
            int salt = mix.Crystals <= 0.05f ? 0 : Mathf.Clamp(Mathf.CeilToInt(mix.Crystals / 40 * heap.Length), 1, heap.Length), wide = Mathf.Max(5, Mathf.FloorToInt((Size.x - 40) / 18));
            for (int i = 0; i < heap.Length; i++) { heap[i].enabled = i < salt; if (i < salt) heap[i].rectTransform.anchoredPosition = new Vector2((i % wide - (Mathf.Min(wide, salt) - 1) / 2f) * 18 + i / wide % 2 * 6, -Size.y / 2 + 14 + i / wide * 13); }
            float held = table.kind == Kind.Filter ? table.sand : mix.sand; int grains = held <= 0.05f ? 0 : Mathf.Clamp(Mathf.CeilToInt(held / 40 * sands.Length), 1, sands.Length);
            for (int i = 0; i < sands.Length; i++)
            {
                sands[i].enabled = i < grains && (table.kind == Kind.Filter || mix.water < 1); if (!sands[i].enabled) continue;
                int row = i < 3 ? 0 : i < 8 ? 1 : 2; int first = row == 0 ? 0 : row == 1 ? 3 : 8, count = row == 0 ? 3 : row == 1 ? 5 : 6;
                sands[i].rectTransform.anchoredPosition = table.kind == Kind.Filter ? new Vector2(Middle + (i - first - (count - 1) / 2f) * 16, 46 + row * 11) : new Vector2((i - (grains - 1) / 2f) * 20, -Size.y / 2 + 20 + i % 2 * 8);
            }
        }

        private void Dial()
        {
            if (dial == null) return;
            bool heater = table.kind == Kind.Heater, mold = table.kind == Kind.Mold, whole = heater || table.Valved || Craft && (!mold || table.powder > 0 && table.mix.water > 0); float value = heater ? table.heat : mold ? table.stirred : table.open;
            valve.GetComponent<Image>().enabled = !heater && !Craft && table.valve > 0; dial.GetComponent<Image>().enabled = whole; dial.localRotation = mold ? Quaternion.Euler(0, 0, -spoon) : Quaternion.Euler(0, 0, 135 - 270 * value);
            for (int i = 0; i < ticks.Length; i++) { ticks[i].enabled = whole; ticks[i].color = value > 0 && i <= Mathf.RoundToInt(value * 10) ? heater ? new Color32(246, 150, 70, 255) : Water : new Color32(20, 44, 50, 255); }
            string text = !whole ? "" : mold ? value < 1 ? "მოურიე" : "გლუვია!" : value <= 0 ? heater ? "ჩამქრალია" : "დაკეტილია" : value < 0.2f ? "სუსტად" : value * (heater ? 0.75f : Craft ? 1.25f : 1) * Workshop.ValveRate <= Workshop.Gentle ? "თანაბრად" : "ძლიერად"; if (force.text != text) force.text = text;
        }

        /// <summary>What the smallest parts do, only while something happens: water leaves and salt stays, the paper holds the sand, salt joins the crystal.</summary>
        private void Lens(bool boils, float t)
        {
            int mode = leak ? 0 : boils ? 1 : table.kind == Kind.Filter && table.top.water > 0 ? 2 : table.growing > 0 ? 3 : table.growing < 0 ? 4 : table.fizzing ? 5 : table.cast && table.hard < 1 ? 6 : Workshop.Climbing(table) ? 7 : 0;
            lens.gameObject.SetActive(mode > 0); string text = mode switch { 1 => "წყალი მიდის, მარილი რჩება", 2 => "ქვიშა ვერ ეტევა, მარილი გადის", 3 => "მარილი კრისტალს უერთდება", 4 => "მარილი წყალში ბრუნდება", 5 => "ძმარი ცარცს შლის", 6 => "წყალი თაბაშირს უერთდება", 7 => "ბოჭკოებს შორის", _ => "" };
            if (lensWords.text != text) lensWords.text = text;
            if (mode == 0) return;
            for (int i = 0; i < dots.Length; i++)
            {
                float k = Mathf.Repeat(t * 0.35f + i * 0.37f, 1), shake = Mathf.Sin(t * 3 + i * 2); var dot = dots[i]; dot.enabled = true; Vector2 at; Color color = Water; float size = 13;
                if (mode == 1) { bool salt = i % 3 == 0; color = salt ? Salt : Water; size = salt ? 17 : 13; at = salt ? new Vector2((i / 3 - 3) * 19 + shake * 2, -46 + i % 2 * 14) : new Vector2((i * 41 % 100 / 100f - 0.5f) * 96 + shake * 4, -52 + k * 116); if (!salt) color.a = 1 - k * 0.7f; }
                else if (mode == 2)
                {
                    if (i < 5) { color = Sand; size = 27; at = new Vector2((i - 2) * 29, 17 + shake * 3); }
                    else if (i < 12) { color = new Color32(250, 244, 226, 255); size = 9; at = new Vector2((i - 8) * 22, -3); }
                    else { color = i % 2 == 0 ? Salt : Water; size = 11; at = new Vector2((i - 15.5f) * 22, 62 - k * 124); }
                }
                else if (mode == 5)
                {
                    if (i < 7) { color = RoomArt.Cream; size = 21; at = new Vector2((i - 3) * 20, -50 + i % 2 * 8); }
                    else if (i < 13) { color = new Color32(232, 200, 96, 255); at = new Vector2((i - 9.5f) * 24, 60 - k * 90); }
                    else { color = new Color(1, 1, 1, 1 - k * 0.5f); size = 18; at = new Vector2((i - 16) * 22 + shake * 5, -36 + k * 104); }
                }
                else if (mode == 7)
                {   // two fibres, and water that holds on to them
                    if (i < 12) { color = RoomArt.Cream; size = 19; at = new Vector2(i % 2 == 0 ? -28 : 28, (i / 2 - 2.5f) * 18); }
                    else { size = 14; at = new Vector2((i % 3 - 1) * 14, -62 + k * 112); color.a = 1 - k * 0.4f; }
                }
                else if (i < 9) { color = Salt; size = 17; at = new Vector2(i % 3 - 1, i / 3 - 1) * 17; }
                else if (i < 14) { color = Salt; size = 17; float a = i * 1.26f; at = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Mathf.Lerp(74, 32, mode == 4 ? 1 - k : k); }
                else { float a = i * 1.05f + t * 0.2f; at = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (58 + shake * 6); }
                dot.rectTransform.anchoredPosition = at; dot.rectTransform.sizeDelta = Vector2.one * size; dot.color = color;
            }
        }

        /// <summary>One drop dried on glass: pure water leaves nothing, clear brine leaves salt.</summary>
        private void Slide(float dt)
        {
            if (wetFor < 0) return;
            bool wet = wetFor < DropSeconds; wetFor += dt; float k = Mathf.Clamp01(wetFor / DropSeconds);
            bead.enabled = k < 1; bead.rectTransform.sizeDelta = new Vector2(84 - 24 * k, 28 * (1 - k)); bead.color = SaltBench.LiquidColor(tried);
            for (int i = 0; i < ring.Length; i++) { bool sand = tried.sand > 0.01f && i % 2 == 0; ring[i].enabled = k > 0.6f && (sand || tried.salt > 0.05f); ring[i].color = sand ? Sand : Salt; }
            if (!wet || k < 1) return;
            if (tried.sand > 0.01f) Say("მარილიც დარჩა და ქვიშაც", "ეს წყალი ჯერ გასაფილტრია."); else if (tried.salt > 0.05f) Say("თეთრი კვალი დარჩა", "წყალი გამჭვირვალე იყო, მარილი კი მასში იმალებოდა."); else Say("არაფერი დარჩა!", "ეს სუფთა წყალია: მარილი ორთქლს არ გაჰყვა.");
            if (Audible) AmbientAudio.Instance?.Sparkle();
            wetFor = -1;
        }

        /// <summary>Drops get quicker with the flow and higher as the vessel fills.</summary>
        private void Sounds(bool comes, bool goes, float strength)
        {
            if (!Audible || !comes && !goes || Time.unscaledTime < nextDrop) return;
            float flow = comes ? strength : table.Valved ? table.open : 0.5f;
            nextDrop = Time.unscaledTime + Mathf.Lerp(1.1f, 0.16f, flow); AmbientAudio.Instance?.Drop(0.75f + 0.6f * Mathf.Clamp01(table.mix.water / table.Capacity) + UnityEngine.Random.value * 0.08f);
        }

        // ------------------------------------------------------------ words

        private void Say(string head, string why) { hold = Time.unscaledTime + 3.5f; Show(head, why, false); }
        private void Show(string head, string why, bool warn)
        {
            if (said == head + why) return;
            said = head + why; scene.Headline.text = head; scene.Detail.text = why; scene.Headline.color = warn ? new Color32(150, 58, 36, 255) : (Color)LabUI.Green;
        }
        private static string Grams(float grams) => (grams < 10 ? grams.ToString("0.0") : Mathf.RoundToInt(grams).ToString()) + " გ";

        private void Words(bool boils, bool lost, bool runsIn)
        {
            if (tilting && !Craft) { Show("კოლბაში დარჩა " + Grams(Shop.Hand.water), "მეტად გადახრი, უფრო ძლიერად წამოვა. აუშვი და გაჩერდება.", false); return; }
            if (Time.unscaledTime < hold) return;
            if (Craft) { WordsCraft(); return; }
            var mix = table.mix; bool sandy = mix.sand > 0.01f; float left = mix.water > 0 ? mix.salt / mix.water / SaltMix.Solubility : 0;
            string liquid = (sandy ? "მღვრიე მარილწყალი: " : mix.salt < 0.05f ? "სუფთა წყალი: " : "გამჭვირვალე მარილწყალი: ") + Grams(mix.Total);
            if (table.Empty && !(table.kind == Kind.Cooler && lost)) { Show("ჯერ ცარიელია", table.kind == Kind.Source ? "ნიმუში აქ ჩაასხი." : table.kind == Kind.Cooler ? "აქ ორთქლი უნდა მოვიდეს." : table.kind == Kind.Seed ? "ძაფზე პატარა მარცვალი ჰკიდია. მარილწყალი სჭირდება." : "მილით ან კოლბით შეავსე.", false); return; }
            if (table.Dry && (table.kind != Kind.Seed || table.crystal < Workshop.SmallestCrystal)) { if (sandy) Show("მარილი ქვიშაშია არეული", "დაცალე და სხვა გზა სცადე: ჯერ ფილტრი.", true); else Show("სუფთა მარილი: " + Grams(mix.salt), "შპატელით აიღე.", false); return; }
            switch (table.kind)
            {
                case Kind.Filter when table.rough: Show("ჭავლი ძალიან ძლიერია!", "ქვიშა ქაღალდს კიდეზე გადადის. წინა მაგიდის ონკანი შეასუსტე.", true); break;
                case Kind.Filter when sandy: Show("კოლბაში ქვიშა მოხვდა", "ონკანი შეასუსტე და ეს წყალი კოლბით ისევ ძაბრში გაატარე.", true); break;
                case Kind.Filter: Show(table.top.water > 0 ? "იფილტრება: ძაბრში " + Grams(table.top.Total) : mix.water > 0 ? liquid : "ქაღალდზე ქვიშაა", table.sand > 45 ? "ქაღალდი გაიჭედა და ნელა უშვებს. გამოცვალე." : "ქვიშა ქაღალდზე რჩება. მარილი წყალთან ერთად გადის.", table.sand > 45); break;
                case Kind.Heater: if (boils) Show("დუღს: დარჩა " + Grams(mix.water) + " წყალი", lost ? "ორთქლი ჰაერში მიდის. გამაცივებლით დაიჭერ." : "ორთქლი მილით გამაცივებელში მიდის.", false); else Show(liquid, "ცეცხლი აანთე: სახელური მოატრიალე.", false); break;
                case Kind.Cooler: if (lost) Show("ორთქლი იკარგება!", "ცივი კოჭა დადგი.", true); else Show(runsIn ? "წვეთავს: " + Grams(mix.water) : liquid, "ორთქლი გაცივდა და ისევ წყალი გახდა. წვეთი სცადე!", false); break;
                case Kind.Seed: Feeding(mix, left); break;
                case Kind.Dish: Show(liquid, mix.Crystals > 0.05f ? "კრისტალები უკვე ჩნდება!" : "წყალი ნელა ორთქლდება.", false); break;
                default: Show(liquid, left < 0.6f ? "ძალიან განზავებულია. კიდევ ერთი ნიმუში გაამაგრებს, ან სითბო ააორთქლებს." : table.Valved ? "ონკანით ნაკადს შენ მართავ." : "", left < 0.6f); break;
            }
        }

        private void Feeding(SaltMix mix, float strength)
        {
            string size = "კრისტალი: " + Grams(table.crystal);
            if (table.rough) Show("ჭავლი კრისტალს აქანებს!", "ასე ვერ იზრდება. წინა მაგიდის ონკანი შეასუსტე.", true);
            else if (table.crystal >= Workshop.BiggestCrystal) Show("უზარმაზარი კრისტალი!", "მეტად აქ ვეღარ გაიზრდება. აიღე!", false);
            else if (mix.water < Workshop.Cover) Show(size, "წყალი კრისტალს ვეღარ სწვდება. კიდევ მარილწყალი სჭირდება.", true);
            else if (table.growing > 0) Show(size + ", იზრდება", table.cloudy ? "ქვიშიან წყალში მღვრიე გამოდის." : "აიღე, ან დატოვე: უშენოდაც გაიზრდება.", false);
            else if (table.growing < 0) Show(size + ", პატარავდება", "წყალი ზედმეტად ბევრია და მარილს უკან იღებს. მოუცადე, ან ცოტა კოლბით ამოიღე და გააძლიერე.", true);
            else Show(strength < 0.98f ? "ჯერ განზავებულია: " + Mathf.RoundToInt(strength * 100) + "%" : size, "როცა 100% გახდება, კრისტალი ზრდას დაიწყებს.", false);
        }

        /// <summary>The teacher's hand until the first result is taken: only for the move this table needs next.</summary>
        private void Lead()
        {
            string id = null, words = null; RectTransform source = null, target = vessel;
            if (tilting) { guide.Say(Shop.tilted || touched ? null : "კოლბას დააჭირე და მარცხნივ გადახარე. აუშვი, და გაჩერდება.", held.rectTransform, vessel); return; }
            if ((Shop.taken == 0 || Shop.Next > Hint.Another) && wetFor < 0)
                switch (Shop.Next)
                {
                    case Hint.Pour when table.kind == Kind.Source: id = "sample"; words = "მღვრიე ნიმუში ავზში ჩაასხი."; break;
                    case Hint.Fit when table.kind == Kind.Source: id = "holder"; words = "შენი სადგამი ავზზე დადგი."; break;
                    case Hint.Cast or Hint.Release or Hint.React or Hint.Test or Hint.Compare or Hint.Plate or Hint.Wick or Hint.Part or Hint.Seal or Hint.Outlet or Hint.Collect or Hint.Mount or Hint.Refit when Craft: (id, words, source, target) = LeadCraft(); break;
                    case Hint.Valve when table.kind == Kind.Source && !table.Valved: id = "valve"; words = table.valve == 0 ? "ონკანის ტანი გასასვლელზე დადე." : "ახლა სახელური დაამატე."; target = valve; break;
                    case Hint.Coil when table.kind == Kind.Cooler: id = "coil"; words = "ცივი კოჭა ადგილზე დადე."; target = coil.rectTransform; break;
                    case Hint.Heat when table.kind == Kind.Heater: source = dial; target = null; words = "სახელური მოატრიალე და ცეცხლი აანთე."; break;
                    case Hint.Take when table.crystal >= 3: id = "crystal"; words = "აიღე ახლავე, ან დატოვე და გაიზარდოს."; break;
                    case Hint.Take when table.Dry && table.mix.sand < 0.01f: id = "scrape"; words = "ეს მარილი შენია! აიღე."; break;
                    case Hint.Take when table.kind == Kind.Cooler && table.mix.water > 20: id = "drop"; words = "ერთი წვეთი გააშრე. რა დარჩება?"; target = slide; break;
                }
            if (id != null) { if (tiles.TryGetValue(id, out var tile) && tile != null) source = tile; else words = null; }
            guide.Say(words, source, target);
        }

        // ------------------------------------------------------------ pictures

        public static int CrystalSize(float grams) => grams < 1 ? 0 : grams < 6 ? 1 : grams < 15 ? 2 : grams < 35 ? 3 : 4;
        internal static Sprite Round => DecorArt.Paint("shop_dot", 12, 12, p => p.Disc(5.5f, 5.5f, 5.8f, Color.white), LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));
        private static Sprite LensSprite => DecorArt.Paint("shop_lens", 72, 72, p => { p.Disc(35.5f, 35.5f, 36, Ink); p.Disc(35.5f, 35.5f, 34.5f, Copper); p.Disc(35.5f, 35.5f, 32, Ink); p.Disc(35.5f, 35.5f, 31, new Color32(26, 54, 62, 255)); });
        /// <summary>Salt grows as cubes, small ones on a big one.</summary>
        public static Sprite CrystalSprite(int size, bool cloudy) => DecorArt.Paint($"shop_crystal_{size}_{cloudy}", 26, 26, p =>
        {
            Color32 face = cloudy ? new Color32(214, 188, 142, 255) : new Color32(214, 236, 248, 255), side = cloudy ? new Color32(172, 142, 98, 255) : new Color32(150, 192, 220, 255), top = cloudy ? new Color32(236, 216, 176, 255) : Color.white;
            void Block(int x, int y, int s)
            {
                int d = Mathf.Max(2, s / 4); p.Fill(x - 1, y - 1, x + s, y + s, Ink); for (int i = 0; i <= d; i++) { p.Fill(x + i - 1, y + s + i, x + s + i, y + s + i, i == d ? Ink : top); p.Fill(x + s + i, y - 1 + i, x + s + i, y + s + i, i == d ? Ink : side); }
                p.Fill(x, y, x + s - 1, y + s - 1, face); p.Fill(x + 1, y + s - 3, x + 2, y + s - 2, Color.white);
            }
            if (size == 0) { Block(9, 9, 6); return; }
            Block(6, 7, 6 + size * 2); if (size > 1) Block(2, 3, 4 + size); if (size > 2) Block(14, 2, 3 + size); if (size > 3) Block(3, 15, 5);
        }, LabFixtures.PixelsPerUnit);
        internal static Sprite FlameSprite => DecorArt.Paint("shop_flame", 20, 26, p =>
        {
            for (int y = 0; y < 26; y++) { float k = y / 25f, half = 9 * Mathf.Sin(Mathf.PI * Mathf.Pow(1 - k, 0.7f) * 0.62f) * (k < 0.15f ? 0.7f + k * 2 : 1); for (int x = 0; x < 20; x++) { float d = Mathf.Abs(x - 9.5f); if (d < half) p.Dot(x, y, d < half * 0.45f && k < 0.6f ? new Color32(150, 214, 246, 255) : d < half * 0.75f ? new Color32(255, 214, 110, 255) : new Color32(240, 134, 62, 255)); } }
        });
        internal static Sprite WheelSprite => DecorArt.Paint("shop_wheel", 40, 40, p =>
        {
            p.Disc(19.5f, 19.5f, 17, Ink); p.Disc(19.5f, 19.5f, 15.6f, new Color32(214, 92, 72, 255)); p.Disc(19.5f, 19.5f, 11.4f, Ink); p.Disc(19.5f, 19.5f, 10.4f, new Color32(38, 72, 78, 255));
            for (int i = 6; i < 34; i++) { p.Fill(i, 18, i, 21, new Color32(214, 92, 72, 255)); p.Fill(18, i, 21, i, new Color32(214, 92, 72, 255)); }
            p.Disc(19.5f, 19.5f, 5, Ink); p.Disc(19.5f, 19.5f, 3.8f, PaleCopper); p.Fill(17, 32, 22, 39, Ink); p.Fill(18, 32, 21, 38, RoomArt.Cream); // the pointer
        }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));
        private static Sprite KnobSprite => DecorArt.Paint("shop_knob", 40, 40, p => { p.Disc(19.5f, 19.5f, 17, Ink); p.Disc(19.5f, 19.5f, 15.6f, Copper); p.Disc(18, 21, 11, PaleCopper); p.Disc(19.5f, 19.5f, 10, Copper); p.Fill(17, 20, 22, 39, Ink); p.Fill(18, 21, 21, 38, RoomArt.Cream); }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));
        private static Sprite ValveBody => DecorArt.Paint("shop_valve", 38, 38, p => { p.Box(2, 2, 35, 14, Copper, Ink); p.Fill(3, 12, 34, 13, PaleCopper); p.Box(0, 0, 6, 16, DarkCopper, Ink); p.Box(31, 0, 37, 16, DarkCopper, Ink); p.Box(13, 14, 24, 28, Copper, Ink); p.Fill(14, 15, 15, 27, PaleCopper); p.Box(10, 27, 27, 31, DarkCopper, Ink); });
        private static Sprite CoilSprite => DecorArt.Paint("shop_coil", 48, 48, p =>
        {
            p.Box(6, 4, 41, 44, new Color32(176, 220, 234, 110), Ink);
            for (int i = 0; i < 5; i++) { int y = 9 + i * 7; p.Fill(10, y, 37, y + 3, Ink); p.Fill(10, y + 1, 37, y + 2, Copper); p.Fill(i % 2 == 0 ? 36 : 9, y + 1, i % 2 == 0 ? 38 : 11, y + 9, i < 4 ? Copper : new Color32(0, 0, 0, 0)); }
            p.Fill(22, 0, 25, 9, Ink); p.Fill(23, 0, 24, 9, Copper); p.Fill(22, 38, 25, 47, Ink); p.Fill(23, 38, 24, 47, Copper);
            foreach (var (x, y) in new[] { (14, 14), (31, 21), (17, 28), (33, 35) }) { p.Box(x, y, x + 4, y + 4, new Color32(226, 246, 252, 255), new Color32(130, 188, 214, 255)); } // ice
        });
        private static Sprite ScraperSprite => DecorArt.Paint("shop_scraper", 30, 30, p => { for (int i = 0; i < 16; i++) { p.Fill(12 + i, 11 + i, 15 + i, 14 + i, Ink); if (i < 15) p.Fill(13 + i, 12 + i, 14 + i, 13 + i, new Color32(160, 110, 66, 255)); } for (int i = 0; i < 11; i++) p.Fill(1 + i / 2, 2 + i, 7 + i, 2 + i, i == 0 ? Ink : RoomArt.PaleSteel); });
    }
}
