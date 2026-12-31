using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Mishap = ChemistryGame.GlassTable.Mishap;
using Piece = ChemistryGame.GlassTable.Piece;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Stuff = ChemistryGame.GlassTable.Stuff;

namespace ChemistryGame
{
    /// <summary>
    /// The plain table up close (Chapter 9.1). Glassware is carried from the tray to one of five places, neighbours are joined with short tubes,
    /// a bottle or vessel pours for as long as it is held over another, and each burner has a flame to set. The rules are in <see cref="GlassTable"/>.
    /// </summary>
    public sealed class GlassBench : MonoBehaviour
    {
        public static GlassBench Current { get; private set; }
        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static GlassTable Table => Data.glass;

        private const float Step = 205, High = GlassArt.High * GlassArt.Scale, Top = -High / 2 + GlassArt.TableTop * GlassArt.Scale, Raised = 26 * GlassArt.Scale, S = GlassArt.Scale;
        private static readonly Vector2 WindowAt = new Vector2(-590, 92), LensAt = new Vector2(600, 112), CatAt = new Vector2(648, Top - 14), CupAt = new Vector2(540, Top - 8);
        private static readonly Color Clear = new Color32(104, 188, 226, 235), Cloudy = new Color32(166, 118, 62, 245), Milky = new Color32(236, 236, 226, 235);
        private static readonly Piece[] Shelf = { Piece.Flask, Piece.Beaker, Piece.Dish, Piece.Cooler, Piece.Jar, Piece.Burner, Piece.Filter };
        private static readonly Stuff[] Bottles = { Stuff.Brine, Stuff.Tap, Stuff.Vinegar, Stuff.Chalk };

        private sealed class View
        {
            public Image Burner, Flame, Fluid, Art, Stand, FunnelFluid, Stain, Ghost, Sand, Chalk, Mist;
            public Image[] Cubes, Bubbles, Wisps, Foam, Grains;
            public TMP_Text Label;
            public RectTransform Slider, Knob, VesselPad, BurnerPad, FilterPad, StainPad, Spot;
            public Button Take;
        }
        private sealed class Speck { public Image Art; public Vector2 At, Speed; public float Life; }

        private BenchScene scene;
        private RectTransform board, tubes, held, sink;
        private readonly View[] views = new View[GlassTable.Places];
        private readonly Button[] joins = new Button[GlassTable.Places - 1];
        private readonly Image[][] runs = new Image[GlassTable.Places - 1][];
        private readonly Dictionary<string, RectTransform> tiles = new Dictionary<string, RectTransform>();
        private readonly List<Speck> specks = new List<Speck>();
        private Image view, mist, stream, cat, cup, candle, wick, lens;
        private Image[] bits;
        private TMP_Text lensWords;
        private Guide guide;
        private string layout, offered, told, wanted;
        private float wantedFor, quiet, nextDrop, jump, warmFor, cupWait = 40, cupFall = -1, trial = -1, shake;
        private int looked = -1, tested = -1;

        // What the finger carries.
        private bool carrying; private Piece piece; private Stuff? stuff; private int from = -1; private Vector2 finger;
        public bool Pouring { get; private set; }
        public string Headline => scene.Headline.text;
        public string Hint => guide.Words;
        public RectTransform Tile(string id) => tiles[id];
        public RectTransform Sink => sink;
        public RectTransform Pad(Piece kind, int at) => kind == Piece.Burner ? views[at].BurnerPad : kind == Piece.Filter ? views[at].FilterPad : views[at].VesselPad;
        public RectTransform Spot(int at) => views[at].Spot;
        public RectTransform Slider(int at) => views[at].Slider;
        public Button TakeButton(int at) => views[at].Take;
        public Button JoinButton(int gap) => joins[gap];

        public static void Open()
        {
            if (Current != null) return; GlassBench self = null;
            var scene = BenchScene.Open("ჩემი მაგიდა", () => self.Book());
            self = scene.Window.gameObject.AddComponent<GlassBench>(); self.scene = scene; Current = self;
            scene.Window.Closed += () => { if (Current == self) Current = null; GameSaveManager.Instance.Commit(); };
            self.Build(); self.Update(); if (!Table.seen) { Table.seen = true; self.Book(); }
        }

        private static bool Audible => !Data.effectsOff;
        private static void Clink(float pitch) { if (Audible) AmbientAudio.Instance?.Clink(pitch); }
        private static float X(int at) => (at - 2) * Step;
        private static float Foot(int at) => Table.places[at].burner ? Top + Raised : Top;
        private static float Height(Piece kind) => GlassArt.Size(kind).y * S;
        /// <summary>The rim that is poured into.</summary>
        private static float Rim(int at) => Table.places[at].filter ? Top + 70 * S : Foot(at) + Height(Table.places[at].vessel);

        // ------------------------------------------------------------ building

        private Image Box(string name, Vector2 at, Vector2 size, Color color, Sprite sprite = null, Transform parent = null) => ReactionWorkbench.Rect(parent == null ? board : parent, name, at, size, color, sprite);
        private Image Art(string name, Vector2 at, Sprite sprite, Transform parent = null) => Box(name, at, sprite.rect.size * S, Color.white, sprite, parent);
        private Image[] Many(int count, string name, Vector2 size, Sprite sprite, Color color) { var all = new Image[count]; for (int i = 0; i < count; i++) { all[i] = Box(name, Vector2.zero, size, color, sprite); all[i].enabled = false; } return all; }
        private RectTransform PadOf(string name, Vector2 size) { var pad = Box(name, Vector2.zero, size, new Color(1, 1, 1, 0.004f)); pad.raycastTarget = true; return pad.rectTransform; }
        private static Image Filled(Image image) { image.type = Image.Type.Filled; image.fillMethod = Image.FillMethod.Vertical; image.fillOrigin = 0; image.fillAmount = 0; return image; }

        private void Build()
        {
            scene.Stage.gameObject.AddComponent<RectMask2D>(); scene.Stage.GetComponent<Image>().color = new Color32(142, 88, 54, 255);
            board = (RectTransform)LabUI.Object(scene.Stage, "დაფა").transform; board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = new Vector2(1000, High);
            Art("კუთხე", Vector2.zero, GlassArt.Backdrop);
            view = Art("ხედი", WindowAt + new Vector2(0, 3), GlassArt.View(LabAtmosphere.Night)); mist = Box("ორთქლი მინაზე", WindowAt + new Vector2(0, 3), new Vector2(150, 144), new Color(0.94f, 0.98f, 1, 0)); Art("ფანჯარა", WindowAt, GlassArt.Window);
            var pane = PadOf("მინის გაწმენდა", new Vector2(190, 190)); pane.anchoredPosition = WindowAt; pane.gameObject.AddComponent<ValveBench.Slide>().Moved = _ => { if (Table.fog <= 0.02f) return; Table.fog = Mathf.Max(0, Table.fog - 0.05f); Squeak(); };
            Box("ნათება", new Vector2(0, 60), new Vector2(1500, 700), new Color(1, 0.78f, 0.42f, 0.2f), DecorArt.Soft());
            cup = Box("ფანქრები", CupAt, GlassArt.Pencils.rect.size * S, Color.white, GlassArt.Pencils); cup.rectTransform.pivot = new Vector2(0.5f, 0);
            var cupPad = PadOf("ფანქრების დაბრუნება", new Vector2(110, 120)); cupPad.anchoredPosition = CupAt + new Vector2(0, 6); GlassHandTap(cupPad, () => { if (cupFall < 0) return; cupFall = -1; cupWait = 50; Clink(0.8f); Juice.Bounce(cup.transform); });
            cat = Box("კატა", CatAt, new Vector2(24, 20) * 4, Color.white, Kitten.Picture(1, 0)); cat.rectTransform.pivot = new Vector2(0.5f, 0); cat.rectTransform.localScale = new Vector3(-1, 1, 1);
            var catPad = PadOf("მოფერება", new Vector2(120, 110)); catPad.anchoredPosition = CatAt + new Vector2(0, 40); GlassHandTap(catPad, () => { Juice.Sparkle(cat.transform, 6); if (Audible) AmbientAudio.Instance?.Drop(1.5f); warmFor = 0; });

            for (int i = 0; i < views.Length; i++) views[i] = Place(i);
            tubes = (RectTransform)LabUI.Object(board, "მილები").transform; tubes.anchorMin = tubes.anchorMax = new Vector2(0.5f, 0.5f); tubes.sizeDelta = Vector2.zero; tubes.anchoredPosition = Vector2.zero;
            for (int i = 0; i < joins.Length; i++)
            {
                int gap = i; runs[i] = Many(4, "მიდის", new Vector2(12, 12), WorkshopTable.Round, Color.white);
                joins[i] = LabUI.Button(board, "+", () => { if (!Table.Tube(gap)) return; Clink(Table.tubes[gap] ? 1.3f : 0.8f); GameSaveManager.Instance.Commit(); }, 64); joins[i].name = "მილი " + i;
                var r = (RectTransform)joins[i].transform; r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f); BenchScene.Ink(joins[i], 26, 40);
            }
            // Pads and buttons lie over everything that is drawn, the filter's over the beaker's.
            foreach (var v in views) { v.StainPad.SetAsLastSibling(); v.VesselPad.SetAsLastSibling(); v.BurnerPad.SetAsLastSibling(); v.FilterPad.SetAsLastSibling(); }
            foreach (var join in joins) join.transform.SetAsLastSibling(); foreach (var v in views) { v.Slider.SetAsLastSibling(); v.Take.transform.SetAsLastSibling(); }

            lens = Art("ლინზა", LensAt, GlassArt.Lens); bits = new Image[16]; for (int i = 0; i < bits.Length; i++) { bits[i] = Box("ნაწილაკი", Vector2.zero, new Vector2(35, 25), Color.white, null, lens.transform); }
            var strip = Box("ლინზის სიტყვები", new Vector2(0, -112), new Vector2(230, 38), UiTokens.Paper, null, lens.transform); lensWords = SaltBench.Label("", Vector2.zero, 22, strip.rectTransform); lensWords.color = UiTokens.Ink; lensWords.fontStyle = FontStyles.Bold; lensWords.rectTransform.sizeDelta = new Vector2(222, 36); Fit(lensWords);
            var close = PadOf("ლინზის დახურვა", new Vector2(200, 230)); close.anchoredPosition = LensAt; close.SetParent(lens.transform, true); GlassHandTap(close, () => looked = -1);

            stream = Box("ნაკადი", Vector2.zero, new Vector2(10, 10), Color.white); stream.rectTransform.pivot = new Vector2(0.5f, 1); stream.enabled = false;
            candle = Box("სანთელი", Vector2.zero, GlassArt.Candle.rect.size * S, Color.white, GlassArt.Candle); candle.rectTransform.pivot = new Vector2(0.5f, 0); wick = Box("სანთლის ალი", Vector2.zero, new Vector2(32, 40), Color.white, GlassArt.Flame(0)); wick.rectTransform.pivot = new Vector2(0.5f, 0); candle.enabled = wick.enabled = false;
            for (int i = 0; i < 26; i++) specks.Add(new Speck { Art = Box("წინწკალი", Vector2.zero, new Vector2(16, 16), Color.white, WorkshopTable.Round) }); foreach (var one in specks) one.Art.enabled = false;
            foreach (var word in scene.Stage.GetComponentsInChildren<TMP_Text>()) if (word.transform.parent == scene.Stage) { word.transform.SetAsLastSibling(); word.rectTransform.anchoredPosition = new Vector2(16, 2); }
            guide = Guide.Under(scene); Tray();
        }
        private static void GlassHandTap(RectTransform pad, System.Action tap) { var b = pad.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None; b.targetGraphic = pad.GetComponent<Image>(); b.onClick.AddListener(() => tap()); }
        private static Vector2 Within(Sprite sprite, float wide, float high) => sprite.rect.size * Mathf.Min(wide / sprite.rect.width, high / sprite.rect.height);
        private static void Fit(TMP_Text text) { text.enableAutoSizing = true; text.fontSizeMin = 15; text.fontSizeMax = 22; }

        private View Place(int at)
        {
            float x = X(at); var v = new View();
            v.Spot = Box("ადგილი", new Vector2(x, Top - 2), new Vector2(120, 14), new Color(0.35f, 0.2f, 0.1f, 0.2f), WorkshopTable.Round).rectTransform;
            v.Burner = Art("სანთურა", new Vector2(x, Top + Height(Piece.Burner) / 2), GlassArt.Sprite(Piece.Burner)); v.Flame = Box("ალი", new Vector2(x, Top + 34), new Vector2(40, 46), Color.white, GlassArt.Flame(0)); v.Flame.rectTransform.pivot = new Vector2(0.5f, 0);
            v.Stand = Art("ფილტრი", new Vector2(x, Top + Height(Piece.Filter) / 2), GlassArt.Sprite(Piece.Filter)); v.FunnelFluid = Filled(Art("ფილტრში", v.Stand.rectTransform.anchoredPosition, GlassArt.Mask(Piece.Filter)));
            v.Grains = Many(9, "ქვიშა ქაღალდზე", new Vector2(9, 6), null, new Color32(150, 104, 58, 255));
            v.Mist = Filled(Art("აირი", Vector2.zero, GlassArt.Mask(Piece.Jar))); v.Fluid = Filled(Art("სითხე", Vector2.zero, GlassArt.Mask(Piece.Beaker)));
            v.Sand = Filled(Art("ფსკერი", Vector2.zero, GlassArt.Mask(Piece.Beaker))); v.Sand.color = new Color32(162, 114, 64, 255); v.Chalk = Filled(Art("ცარცი", Vector2.zero, GlassArt.Mask(Piece.Beaker))); v.Chalk.color = new Color32(250, 246, 238, 255);
            v.Cubes = Many(14, "კრისტალი", Vector2.one * 18, GlassArt.Cube, Color.white); v.Bubbles = Many(9, "ბუშტი", Vector2.one * 9, WorkshopTable.Round, new Color(1, 1, 1, 0.8f)); v.Foam = Many(9, "ქაფი", Vector2.one * 24, WorkshopTable.Round, new Color32(252, 250, 244, 255));
            v.Art = Art("ჭურჭელი", Vector2.zero, GlassArt.Sprite(Piece.Beaker)); v.Wisps = Many(4, "ორთქლი", new Vector2(27, 33), SaltBench.Wisp, Color.white);
            v.Ghost = Art("აქ დადგი", Vector2.zero, GlassArt.Sprite(Piece.Beaker)); v.Ghost.enabled = false;
            v.Stain = Art("ლაქა", new Vector2(x + 30, Top - 16), GlassArt.Stain(at));
            v.StainPad = PadOf("ლაქის გაწმენდა", new Vector2(170, 44)); v.StainPad.anchoredPosition = new Vector2(x + 30, Top - 16);
            v.StainPad.gameObject.AddComponent<ValveBench.Slide>().Moved = _ => { var p = Table.places[at]; if (p.stain <= 0) return; p.stain = Mathf.Max(0, p.stain - 0.07f); Squeak(); if (p.stain <= 0) { Juice.Sparkle(v.Spot, 5); GameSaveManager.Instance.Commit(); } };
            v.Label = SaltBench.Label("", new Vector2(x, -199), 20, board); v.Label.textWrappingMode = TextWrappingModes.Normal; v.Label.rectTransform.sizeDelta = new Vector2(Step - 8, 48); v.Label.lineSpacing = -14; Fit(v.Label); v.Label.fontSizeMax = 20;

            v.VesselPad = PadOf("ჭურჭლის ხელი", Vector2.one); GlassHand.On(v.VesselPad.gameObject, e => Lift(e, Table.places[at].vessel, null, at), Carry, Drop, () => { looked = looked == at ? -1 : at; Clink(1.4f); });
            v.BurnerPad = PadOf("სანთურის ხელი", new Vector2(130, 76)); v.BurnerPad.anchoredPosition = new Vector2(x, Top + 36); GlassHand.On(v.BurnerPad.gameObject, e => Lift(e, Piece.Burner, null, at), Carry, Drop, () => Heat(at, Table.places[at].flame > 0 ? 0 : 0.55f));
            v.FilterPad = PadOf("ფილტრის ხელი", new Vector2(160, 110)); v.FilterPad.anchoredPosition = new Vector2(x, Top + 176); GlassHand.On(v.FilterPad.gameObject, e => Lift(e, Piece.Filter, null, at), Carry, Drop, null);

            v.Slider = PadOf("ალის სახელური", new Vector2(190, 56)); v.Slider.anchoredPosition = new Vector2(x, -148);
            Box("ჩარჩო", Vector2.zero, new Vector2(176, 26), RoomArt.Ink, null, v.Slider); foreach (var (a, b, c) in new[] { (0f, 0.42f, new Color32(108, 170, 220, 255)), (0.42f, GlassTable.Calm, new Color32(240, 180, 76, 255)), (GlassTable.Calm, 1f, new Color32(220, 84, 62, 255)) }) Box("ზონა", new Vector2(-84 + 168 * (a + b) / 2, 0), new Vector2(168 * (b - a), 18), c, null, v.Slider);
            v.Knob = Box("სახელური", Vector2.zero, new Vector2(30, 44), RoomArt.Ink, null, v.Slider).rectTransform; Box("სახელური", Vector2.zero, new Vector2(22, 36), RoomArt.Cream, null, v.Knob); Box("ხაზი", Vector2.zero, new Vector2(4, 22), LabUI.Coral, null, v.Knob);
            v.Slider.gameObject.AddComponent<ValveBench.Slide>().Moved = e => { if (RectTransformUtility.ScreenPointToLocalPointInRectangle(v.Slider, e.position, e.pressEventCamera, out var p)) Heat(at, (p.x + 84) / 168); };
            v.Take = LabUI.Button(board, "აღება", () => Take(at), 60); v.Take.name = "აღება " + at; v.Take.GetComponent<Image>().color = UiTokens.Gold; BenchScene.Ink(v.Take, 20, 26); var t = (RectTransform)v.Take.transform; t.anchorMin = t.anchorMax = t.pivot = new Vector2(0.5f, 0.5f); t.sizeDelta = new Vector2(150, 60);
            return v;
        }

        private void Tray()
        {
            foreach (var one in Bottles) Slot(one.ToString(), GlassGuide.Name(one), GlassArt.Bottle(one), e => Lift(e, Piece.None, one, -1), () => Say(GlassGuide.Name(one), "დაიჭირე, ჭურჭლის თავზე მიიტანე და გააჩერე."));
            foreach (var one in Shelf) Slot(one.ToString(), GlassGuide.Name(one), GlassArt.Sprite(one), e => { if (Table.Left(one) > 0) Lift(e, one, null, -1); }, () => Quick(one));
            Slot("Sink", "ნიჟარა", GlassArt.Sink, null, () => Say("ნიჟარა", "დასაცლელი ჭურჭელი აქ მოიტანე.")); sink = tiles["Sink"];
        }
        private void Slot(string id, string name, Sprite sprite, System.Action<PointerEventData> lift, System.Action tap)
        {
            var tile = LabUI.Panel(scene.Tray, name, UiTokens.Paper); tile.sprite = LabUI.Frame(); tile.type = Image.Type.Sliced; tile.pixelsPerUnitMultiplier = 1 / LabUI.PixelScale; tile.raycastTarget = true; LabUI.Size(tile.gameObject, 112, 94, 0);
            var art = ReactionWorkbench.Rect(tile.transform, "სურათი", new Vector2(0, 15), Within(sprite, 70, 60), Color.white, sprite);
            var text = LabUI.Text(tile.transform, name, 18, UiTokens.Ink); text.name = "სახელი"; text.fontStyle = FontStyles.Bold; text.alignment = TextAlignmentOptions.Bottom; text.textWrappingMode = name.Contains(" ") ? TextWrappingModes.Normal : TextWrappingModes.NoWrap; text.lineSpacing = -24; text.enableAutoSizing = true; text.fontSizeMin = 11; text.fontSizeMax = 18;
            LabUI.Fill(text.rectTransform); text.rectTransform.offsetMin = new Vector2(3, 7); text.rectTransform.offsetMax = new Vector2(-3, -72);
            GlassHand.On(tile.gameObject, lift ?? (_ => { }), e => { if (carrying) Carry(e); }, e => { if (carrying) Drop(e); }, tap); tiles[id] = tile.rectTransform;
        }

        // ------------------------------------------------------------ the finger

        private Vector2 At(PointerEventData e) => RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var at) ? at : new Vector2(0, -9999);
        /// <summary>The place under a board point, or -1.</summary>
        private static int Under(Vector2 at) { int i = Mathf.RoundToInt(at.x / Step) + 2; return i >= 0 && i < GlassTable.Places && at.y > -High / 2 && at.y < High / 2 + 60 && Mathf.Abs(at.x - X(i)) < Step / 2 ? i : -1; }

        private void Lift(PointerEventData e, Piece what, Stuff? bottle, int place)
        {
            if (carrying || trial >= 0 || what == Piece.None && bottle == null) return;
            carrying = true; piece = what; stuff = bottle; from = place; finger = At(e);
            var sprite = bottle != null ? GlassArt.Bottle(bottle.Value) : GlassArt.Sprite(what); held = Art("ხელში", finger, sprite).rectTransform; Clink(1.1f);
        }
        private void Carry(PointerEventData e) { if (carrying) finger = At(e); }
        private void Drop(PointerEventData e)
        {
            if (!carrying) return; finger = At(e); bool poured = Pouring; int to = Under(finger), was = from; var what = piece; bool bottle = stuff != null;
            LetGo(); if (bottle || poured) { GameSaveManager.Instance.Commit(); return; }
            bool inSink = RectTransformUtility.RectangleContainsScreenPoint(sink, e.position, e.pressEventCamera), toTray = finger.y <= -High / 2; bool done = false;
            if (inSink && was >= 0 && what is not (Piece.Burner or Piece.Filter)) { Table.Empty(was); done = true; if (Audible) AmbientAudio.Instance?.Splash(); Say("დაცლილია", GlassGuide.Name(what) + " ისევ სუფთაა."); }
            else if (to >= 0) { done = was < 0 ? Table.Put(what, to) : Table.Move(what, was, to); if (!done && to != was) Say("აქ არ ერგება", Why(what)); }
            else if (toTray && was >= 0) { done = Table.Store(what, was); if (!done) Say("ჯერ დაცალე", "ჭურჭელი ნიჟარასთან მიიტანე."); }
            if (!done) return; if (Audible) AmbientAudio.Instance?.SetDown(what == Piece.Burner ? 0.8f : 1.1f); looked = -1; GameSaveManager.Instance.Commit();
        }
        private void LetGo() { if (held != null) Destroy(held.gameObject); held = null; carrying = Pouring = false; stuff = null; piece = Piece.None; from = -1; stream.enabled = false; }
        private static string Why(Piece what) => what switch { Piece.Burner => "სანთურა კოლბის ან ჯამის ქვეშ დგება.", Piece.Filter => "ფილტრი ჭიქის თავზე დგება.", _ => "ეს ადგილი დაკავებულია." };

        /// <summary>A tap on a shelf piece puts it where the recipe wants it, or on the first place that takes it.</summary>
        private void Quick(Piece what)
        {
            if (Table.Left(what) <= 0) { Say(GlassGuide.Name(what), "უკვე მაგიდაზეა."); return; }
            var tip = GlassGuide.Next(Table); int to = tip.Act == GlassGuide.Act.Put && tip.Piece == what ? tip.To : -1; for (int i = 0; i < GlassTable.Places && to < 0; i++) if (Table.Fits(what, i)) to = i;
            if (to >= 0 && Table.Put(what, to)) { if (Audible) AmbientAudio.Instance?.SetDown(1.1f); GameSaveManager.Instance.Commit(); } else Say("ადგილი აღარ არის", Why(what));
        }

        private void Heat(int at, float to)
        {
            var p = Table.places[at]; if (!p.burner) return; to = to < 0.05f ? 0 : Mathf.Clamp01(to); if (Mathf.RoundToInt(to * 10) != Mathf.RoundToInt(p.flame * 10) && Audible) AmbientAudio.Instance?.Ratchet(0.85f + to * 0.4f); p.flame = to;
        }

        private void Pour(float dt)
        {
            Pouring = false; stream.enabled = false; if (!carrying) return;
            int to = Under(finger); bool liquid = from >= 0 && Table.places[from].mix.Liquid > 0.05f && piece is not (Piece.Burner or Piece.Filter), can = to >= 0 && to != from && Table.Takes(to, stuff == Stuff.Chalk);
            if (stuff == Stuff.Chalk && can && Table.places[to].mix.chalk > 39) can = false;
            if (!can || stuff == null && !liquid) { held.localRotation = Quaternion.identity; held.anchoredPosition = finger + new Vector2(0, 46); return; }
            float rate = stuff is Stuff one ? GlassTable.Rate(one) : GlassTable.Rate(Stuff.Brine);
            Pouring = stuff is Stuff bottle ? Table.Pour(bottle, to, rate * dt) : Table.Decant(from, to, rate * dt); if (!Pouring) return;
            float rim = Rim(to), size = Mathf.Max(held.sizeDelta.x, held.sizeDelta.y) / 2; var mouth = new Vector2(X(to), Mathf.Min(rim + 46, 190)); held.localRotation = Quaternion.Euler(0, 0, 68); held.anchoredPosition = mouth + new Vector2(size * 0.92f, size * -0.2f);
            stream.enabled = true; stream.color = stuff == Stuff.Chalk ? Color.white : stuff == Stuff.Vinegar ? new Color32(236, 204, 110, 255) : stuff == Stuff.Brine ? Cloudy : from >= 0 ? Tint(Table.places[from].mix) : Clear;
            stream.rectTransform.anchoredPosition = mouth + new Vector2(-4, 2); stream.rectTransform.sizeDelta = new Vector2(stuff == Stuff.Vinegar ? 6 : 10, Mathf.Max(20, mouth.y - rim + 34));
            if ((nextDrop -= dt) <= 0) { nextDrop = 0.17f; if (Audible) AmbientAudio.Instance?.Drop(stuff == Stuff.Chalk ? 0.7f : Random.Range(0.95f, 1.15f)); }
        }

        private void Take(int at)
        {
            if (Table.Ready(at) == Recipe.Gas) { if (trial < 0) { trial = 0; tested = at; looked = -1; } return; }
            Finish(at);
        }
        private void Finish(int at)
        {
            bool large = Table.BigOnes(at); int grams = Mathf.RoundToInt(Table.places[at].mix.salt); var what = Table.Take(at); if (what == Recipe.None) return; GameSaveManager.Instance.Commit();
            Juice.Sparkle(views[at].Spot, 14); if (Audible) AmbientAudio.Instance?.Sparkle(); int times = Table.made[(int)what];
            Say("+1 " + GlassGuide.Name(what) + (what == Recipe.Crystals ? " (" + (large ? "დიდი" : "წვრილი") + ", " + grams + " გ)" : ""), "სულ გაკეთებული: " + times);
            if (times == 1) CompletionCard.Show(GlassGuide.Name(what) + " · " + GlassGuide.Formula(what), GlassGuide.Lesson(what, large), "გასაგებია", null);
        }

        // ------------------------------------------------------------ the book

        private void Book()
        {
            if (carrying) LetGo(); var window = LabUI.Window("რა გავაკეთოთ?", 940, 660); var body = window.Body;
            foreach (var one in new[] { Recipe.PureWater, Recipe.Crystals, Recipe.Gas, Recipe.None })
            {
                var pick = one; var button = LabUI.Button(body, "", () => { Table.recipe = pick; told = null; quiet = 0; window.Close(); }, one == Recipe.None ? 72 : 112); button.name = GlassGuide.Name(one); LabUI.Size(button.gameObject, one == Recipe.None ? 72 : 112); button.GetComponent<Image>().color = Table.recipe == one ? UiTokens.Sage : UiTokens.Paper;
                var text = button.GetComponentInChildren<TMP_Text>(); text.color = UiTokens.Ink; text.alignment = TextAlignmentOptions.MidlineLeft; text.fontSize = 26; text.richText = true; text.rectTransform.offsetMin = new Vector2(one == Recipe.None ? 30 : 300, 6);
                text.text = one == Recipe.None ? "<b>თავისუფალი ცდა</b>  <size=80%>ააწყვე, რაც გინდა</size>" : "<b>" + GlassGuide.Name(one) + "</b> · " + GlassGuide.Formula(one) + "\n<size=78%>" + (one == Recipe.PureWater ? "ორთქლი დაიჭირე და ისევ წყლად აქციე." : one == Recipe.Crystals ? "ქვიშა მოაცილე, მერე წყალი ააორთქლე." : "ორი ნივთიერება აირს გააჩენს.") + (Table.made[(int)one] > 0 ? "  გაკეთებული: " + Table.made[(int)one] : "") + "</size>";
                if (one == Recipe.None) continue; float x = -400; // the setup as a picture
                foreach (var kind in one == Recipe.PureWater ? new[] { Piece.Flask, Piece.Cooler, Piece.Beaker } : one == Recipe.Crystals ? new[] { Piece.Filter, Piece.Dish } : new[] { Piece.Flask, Piece.Jar })
                { ReactionWorkbench.Rect(button.transform, "სურათი", new Vector2(x, 0), Within(GlassArt.Sprite(kind), 78, 88), Color.white, GlassArt.Sprite(kind)); x += 86; }
            }
        }

        // ------------------------------------------------------------ every frame

        private void Say(string headline, string detail) { scene.Headline.text = headline; scene.Detail.text = detail; quiet = 3.6f; }
        private float squeak; private void Squeak() { if (Time.unscaledTime < squeak) return; squeak = Time.unscaledTime + 0.2f; if (Audible) AmbientAudio.Instance?.Clink(1.8f); }

        /// <summary>All tiles stay within the tray on a narrow screen too.</summary>
        private void Narrow()
        {
            float wide = scene.TrayView.rect.width; if (wide < 100 || Mathf.Abs(wide - trayWide) < 1) return; trayWide = wide;
            var row = scene.Tray.GetComponent<HorizontalLayoutGroup>(); float gap = row != null ? row.spacing : 10, sides = row != null ? row.padding.horizontal : 20;
            foreach (var tile in tiles.Values) { var size = tile.GetComponent<LayoutElement>(); size.minWidth = size.preferredWidth = Mathf.Min(94, Mathf.Floor((wide - sides) / tiles.Count - gap)); }
        }
        private float trayWide;

        private void Update()
        {
            var area = scene.Stage.rect; float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f), t = Juice.Calm ? 0.3f : Time.unscaledTime; bool still = CompletionCard.IsOpen;
            shake = Mathf.Max(0, shake - dt * 2); float wobble = Juice.Calm || Data.shakeOff ? 0 : shake * 9 * Mathf.Sin(Time.unscaledTime * 50);
            board.localScale = Vector3.one * Mathf.Min(area.height / High, area.width / 1400); board.anchoredPosition = new Vector2(wobble, 0);
            if (!still) { Pour(dt); Table.Step(dt); } foreach (var (what, at) in Table.News) Oops(what, at); Table.News.Clear();
            Shape(); for (int i = 0; i < views.Length; i++) Draw(i, t, dt); Runs(t); Look(t); Corner(dt, t); Narrow(); Trial(dt); Fly(dt); Counts(); Advise(dt);
        }

        /// <summary>Everything that changes only when a piece or a tube does.</summary>
        private void Shape()
        {
            string now = ""; for (int i = 0; i < GlassTable.Places; i++) { var p = Table.places[i]; now += (int)p.vessel + (p.burner ? "b" : "") + (p.filter ? "f" : "") + (i < Table.tubes.Length && Table.tubes[i] ? "-" : " "); } now += carrying ? from + "" + (int)piece : ""; if (now == layout) return; layout = now;
            for (int i = 0; i < views.Length; i++)
            {
                var v = views[i]; var p = Table.places[i]; bool any = p.vessel != Piece.None; float x = X(i);
                bool lifted = carrying && from == i; v.Burner.enabled = p.burner; v.Burner.color = lifted && piece == Piece.Burner ? new Color(1, 1, 1, 0.3f) : Color.white; v.BurnerPad.gameObject.SetActive(p.burner); v.Slider.gameObject.SetActive(p.burner);
                v.Stand.enabled = v.FunnelFluid.enabled = p.filter; v.Stand.color = lifted && piece == Piece.Filter ? new Color(1, 1, 1, 0.3f) : Color.white; v.FilterPad.gameObject.SetActive(p.filter); v.VesselPad.gameObject.SetActive(any); v.Art.enabled = v.Fluid.enabled = v.Sand.enabled = v.Chalk.enabled = v.Mist.enabled = any; if (!any) continue;
                var size = (Vector2)GlassArt.Size(p.vessel) * S; var at = new Vector2(x, Foot(i) + size.y / 2); v.Art.sprite = GlassArt.Sprite(p.vessel); v.Art.color = lifted && piece == p.vessel ? new Color(1, 1, 1, 0.35f) : Color.white;
                foreach (var image in new[] { v.Art, v.Fluid, v.Sand, v.Chalk, v.Mist }) { image.rectTransform.anchoredPosition = at; image.rectTransform.sizeDelta = size; if (image != v.Art && p.vessel != Piece.Cooler) image.sprite = GlassArt.Mask(p.vessel); if (image != v.Art && p.vessel == Piece.Cooler) image.enabled = false; }
                v.VesselPad.anchoredPosition = at; v.VesselPad.sizeDelta = new Vector2(Mathf.Max(size.x, 110), Mathf.Max(size.y, 70));
            }
            Ui.Clear(tubes); for (int i = 0; i < joins.Length; i++)
            {
                bool fits = Table.Joins(i), on = Table.tubes[i]; joins[i].gameObject.SetActive(fits && !carrying); if (!fits) continue;
                var path = Path(i); joins[i].GetComponentInChildren<TMP_Text>().text = on ? "×" : "+"; joins[i].GetComponent<Image>().color = on ? UiTokens.Paper : UiTokens.Gold;
                var r = (RectTransform)joins[i].transform; r.sizeDelta = Vector2.one * (on ? 48 : 68); r.anchoredPosition = new Vector2((X(i) + X(i + 1)) / 2, Mathf.Max(path[0].y, path[1].y) - (on ? 46 : 30));
                foreach (var (width, color) in new (float, Color)[] { (18f, RoomArt.Ink), (12f, new Color32(214, 236, 230, (byte)(on ? 255 : 70))), (4f, new Color32(255, 255, 255, (byte)(on ? 255 : 60))) })
                { if (!on && width > 12) continue; for (int k = 1; k < path.Length; k++) SaltBench.Segment(tubes, path[k - 1] + (width < 5 ? new Vector2(-2, 2) : Vector2.zero), path[k] + (width < 5 ? new Vector2(-2, 2) : Vector2.zero), width, color); }
            }
        }

        /// <summary>A short tube's way, from where the steam, water or gas comes.</summary>
        private static Vector2[] Path(int gap)
        {
            int a = gap, b = gap + 1; Piece from = Table.places[a].vessel, to = Table.places[b].vessel; if (to == Piece.Flask || from == Piece.Beaker) { (a, b) = (b, a); (from, to) = (to, from); }
            if (from == Piece.Cooler) { float y = Top + 39 * S; return new[] { new Vector2(X(a), y), new Vector2(X(b), y), new Vector2(X(b), Top + 24 * S) }; }
            float start = Foot(a) + Height(from) - 6, end = to == Piece.Jar ? Top + 12 * S : Top + Height(to) - 8, over = Mathf.Max(start, Top + Height(to)) + 24; return new[] { new Vector2(X(a), start), new Vector2(X(a), over), new Vector2(X(b), over), new Vector2(X(b), end) };
        }
        private static Vector2 Along(Vector2[] path, float k)
        {
            float all = 0; for (int i = 1; i < path.Length; i++) all += Vector2.Distance(path[i - 1], path[i]); float left = k * all;
            for (int i = 1; i < path.Length; i++) { float d = Vector2.Distance(path[i - 1], path[i]); if (left <= d) return Vector2.Lerp(path[i - 1], path[i], left / Mathf.Max(1, d)); left -= d; } return path[^1];
        }
        private void Runs(float t)
        {
            for (int i = 0; i < runs.Length; i++)
            {
                float flow = 0; Color color = Color.white; bool on = Table.tubes[i] && Table.Joins(i);
                if (on) foreach (int end in new[] { i, i + 1 })
                {
                    var p = Table.places[end]; if (p.vessel == Piece.Flask) { bool gas = Table.places[i + i + 1 - end].vessel == Piece.Jar; flow = gas ? GlassTable.Reaction(p) / 2 : GlassTable.Steam(p) / 2; color = gas ? new Color32(236, 206, 116, 255) : new Color32(255, 255, 255, 255); }
                    else if (p.vessel == Piece.Cooler) { int flask = Table.Next(end, Piece.Flask); if (Table.places[i + i + 1 - end].vessel == Piece.Beaker) { flow = flask < 0 ? 0 : GlassTable.Steam(Table.places[flask]) / 2; color = new Color32(86, 170, 214, 255); } }
                }
                var path = flow > 0.02f ? Path(i) : null; for (int k = 0; k < runs[i].Length; k++) { runs[i][k].enabled = path != null; if (path == null) continue; runs[i][k].color = color; runs[i][k].rectTransform.anchoredPosition = Along(path, (t * 0.5f + k / (float)runs[i].Length) % 1); }
            }
        }

        private static Color Tint(GlassMix mix) { if (mix.Liquid < 0.05f) return Clear; var c = Color.Lerp(Clear, Cloudy, Mathf.Clamp01(mix.sand / mix.Liquid * 9)); if (mix.acid > 0) c = Color.Lerp(c, new Color32(236, 214, 140, 220), Mathf.Clamp01(mix.acid / mix.Liquid * 0.8f)); return Color.Lerp(c, Milky, Mathf.Clamp01(mix.chalk / mix.Liquid * 1.5f)); }

        private void Draw(int i, float t, float dt)
        {
            var v = views[i]; var p = Table.places[i]; float x = X(i), foot = Foot(i); v.Flame.enabled = p.burner && p.flame > 0;
            if (v.Flame.enabled) { v.Flame.sprite = GlassArt.Flame(Juice.Calm ? 0 : (int)(t * 9) % 3); v.Flame.rectTransform.sizeDelta = new Vector2(30 + 32 * p.flame, 22 + 34 * p.flame); }
            if (p.burner) v.Knob.anchoredPosition = new Vector2(-84 + 168 * p.flame, 0);
            v.Stain.color = new Color(1, 1, 1, Mathf.Clamp01(p.stain * 1.4f)); v.Stain.rectTransform.localScale = Vector3.one * (0.5f + 0.5f * p.stain); v.StainPad.gameObject.SetActive(p.stain > 0.02f);
            v.FunnelFluid.color = Tint(p.funnel); var f = GlassArt.Fill(Piece.Filter); v.FunnelFluid.fillAmount = p.funnel.Liquid < 0.05f ? 0 : Mathf.Lerp(f.x, f.y, Mathf.Sqrt(p.funnel.Liquid / GlassTable.FunnelHolds));
            for (int k = 0; k < v.Grains.Length; k++) { v.Grains[k].enabled = p.filter && p.caught + p.funnel.sand > k * 0.6f + 0.2f; v.Grains[k].rectTransform.anchoredPosition = new Vector2(x - 2 + (k * 13 % 5 - 2) * (4 + k), Top + 142 + k * 4); }
            bool any = p.vessel != Piece.None; float level = 0, bottom = foot + 8; var size = (Vector2)GlassArt.Size(any ? p.vessel : Piece.Beaker) * S;
            if (p.Open)
            {
                var fill = GlassArt.Fill(p.vessel); v.Fluid.color = Tint(p.mix); v.Fluid.fillAmount = level = p.mix.Liquid < 0.05f ? 0 : Mathf.Lerp(fill.x, fill.y, p.mix.Liquid / p.Holds);
                v.Sand.fillAmount = p.mix.sand < 0.2f ? 0 : fill.x + Mathf.Min(0.12f, p.mix.sand * 0.008f); v.Chalk.fillAmount = p.mix.chalk < 0.2f ? 0 : fill.x + Mathf.Min(0.2f, p.mix.chalk * 0.008f); v.Mist.fillAmount = 0;
            }
            else if (any) { v.Fluid.fillAmount = v.Sand.fillAmount = v.Chalk.fillAmount = 0; var fill = GlassArt.Fill(Piece.Jar); v.Mist.fillAmount = p.vessel == Piece.Jar && p.gas > 0 ? Mathf.Lerp(fill.x, fill.y, p.gas / GlassTable.JarHolds) : 0; v.Mist.color = new Color(1, 0.93f, 0.7f, 0.5f + 0.06f * Mathf.Sin(t * 3)); }
            float surface = foot + level * size.y, wide = p.vessel == Piece.Dish ? 100 : p.vessel == Piece.Flask ? 60 : 62;
            float solid = p.vessel == Piece.Dish ? p.mix.Solid : 0, grain = p.warmth / Mathf.Max(0.01f, p.dried) < 0.42f ? 25 : 15;
            for (int k = 0; k < v.Cubes.Length; k++) { bool on = solid > 0.25f + k * 0.62f; v.Cubes[k].enabled = on; if (!on) continue; int first = grain > 20 ? 4 : 6, row = k < first ? 0 : k < first * 2 + 1 ? 1 : 2, n = first + Mathf.Min(row, 1), c = row == 0 ? k : row == 1 ? k - first : k - first * 2 - 1; v.Cubes[k].rectTransform.sizeDelta = Vector2.one * grain; v.Cubes[k].rectTransform.anchoredPosition = new Vector2(x + (c - (n - 1) / 2f) * grain * 0.86f, bottom + grain / 2 + row * grain * 0.62f); v.Cubes[k].color = Table.Sandy(i) ? new Color32(206, 164, 110, 255) : Color.white; }
            float steam = GlassTable.Steam(p), react = GlassTable.Reaction(p), boil = Mathf.Max(p.mix.Liquid > 1 && p.Open ? Mathf.Clamp01((p.heat - 0.25f) * 1.6f) : 0, Mathf.Clamp01(react / 2));
            for (int k = 0; k < v.Bubbles.Length; k++) { bool on = !Juice.Calm && boil * v.Bubbles.Length > k + 0.3f && level > 0; v.Bubbles[k].enabled = on; if (!on) continue; float up = (t * (0.7f + 0.5f * boil) + k * 0.37f) % 1; v.Bubbles[k].rectTransform.anchoredPosition = new Vector2(x + Mathf.Sin(k * 2.4f) * wide * 0.5f, Mathf.Lerp(bottom + 4, Mathf.Max(bottom + 6, surface - 5), up)); }
            for (int k = 0; k < v.Foam.Length; k++) { bool on = p.foam > 0.06f && k < 2 + p.foam * 8; v.Foam[k].enabled = on; if (!on) continue; float climb = p.foam * (foot + size.y - surface); v.Foam[k].rectTransform.anchoredPosition = new Vector2(x + Mathf.Sin(k * 1.9f) * (k > 4 ? 12 : wide * 0.36f), surface + climb * k / v.Foam.Length + 2 * Mathf.Sin(t * 6 + k)); }
            bool open = p.vessel == Piece.Dish ? p.heat > 0.12f && p.mix.water > 0.5f : steam > 0.05f && Table.Next(i, Piece.Cooler) < 0;
            for (int k = 0; k < v.Wisps.Length; k++) { v.Wisps[k].enabled = open; if (!open) continue; float up = Juice.Calm ? k * 0.25f : (t * 0.45f + k * 0.25f) % 1; v.Wisps[k].rectTransform.anchoredPosition = new Vector2(x + (p.vessel == Piece.Dish ? (k - 1.5f) * 26 : (k % 2 * 2 - 1) * 5) + 6 * Mathf.Sin(t * 2 + k), foot + size.y + up * 84); v.Wisps[k].color = new Color(1, 1, 1, 0.9f * Mathf.Sin(up * Mathf.PI)); }
            if (any && !Juice.Calm && p.rage > 0.15f && !(carrying && from == i)) v.Art.rectTransform.anchoredPosition = new Vector2(x + Mathf.Sin(t * 60) * 4 * p.rage, foot + size.y / 2); else if (any) v.Art.rectTransform.anchoredPosition = new Vector2(x, foot + size.y / 2);
            v.Label.text = p.vessel == Piece.None ? "" : Named(i); bool ready = Table.Ready(i) != Recipe.None && !carrying && trial < 0; if (v.Take.gameObject.activeSelf != ready) { v.Take.gameObject.SetActive(ready); if (ready) { v.Take.GetComponentInChildren<TMP_Text>().text = p.vessel == Piece.Jar ? "სანთელზე ცდა" : "აღება"; ((RectTransform)v.Take.transform).sizeDelta = new Vector2(p.vessel == Piece.Jar ? 200 : 150, 60); Juice.Bounce(v.Take.transform); } }
            if (ready) ((RectTransform)v.Take.transform).anchoredPosition = new Vector2(x, Mathf.Min(High / 2 - 36, foot + size.y + 44));
        }

        /// <summary>The name and the formula of what a vessel holds, always both.</summary>
        private static string Named(int i)
        {
            var p = Table.places[i]; var m = p.mix; const string water = "H<sub>2</sub>O"; string Line(string name, string formula) => "<b>" + name + "</b>\n<size=88%>" + formula + "</size>";
            if (p.vessel == Piece.Jar) return p.gas < 1 ? "" : Line("ნახშირორჟანგი", "CO<sub>2</sub> · " + Mathf.RoundToInt(p.gas) + "%"); if (p.vessel == Piece.Cooler || m.Empty) return "";
            if (GlassTable.Reaction(p) > 0.02f) return Line("შუშხუნებს!", "CO<sub>2</sub>"); if (m.chalk > 0.5f) return Line("ცარცი", "CaCO<sub>3</sub>"); if (m.acid > 1) return Line("ძმარი", "CH<sub>3</sub>COOH + " + water);
            if (m.Liquid < 0.05f) return Line(m.sand > 0.3f ? "ქვიშიანი მარილი" : "მარილი", "NaCl · " + Mathf.RoundToInt(m.salt) + " გ"); string grams = " · " + Mathf.RoundToInt(m.Liquid) + " გ";
            if (m.sand > 0.3f) return Line("მღვრიე წყალი", water + " + NaCl + ქვიშა"); if (Table.Pure(i)) return Line("სუფთა წყალი", water + grams); return m.salt > 0.03f * m.water ? Line("მარილწყალი", water + " + NaCl" + grams) : Line("წყალი", water + " + მარილების კვალი");
        }

        /// <summary>The lens: which particles are in the vessel that was tapped.</summary>
        private void Look(float t)
        {
            var p = looked >= 0 ? Table.places[looked] : null; bool on = p != null && p.vessel is not (Piece.None or Piece.Cooler); if (lens.gameObject.activeSelf != on) { lens.gameObject.SetActive(on); if (on) Juice.Bounce(lens.transform); } if (!on) return;
            var kinds = new List<int>(); var m = p.mix; bool wet = m.Liquid > 0.05f; string words = "ცარიელია";
            if (p.vessel == Piece.Jar) { if (p.gas > 3) { for (int i = 0; i < 2 + p.gas / 12; i++) kinds.Add(4); words = "CO<sub>2</sub> მოლეკულები"; } }
            else if (!m.Empty)
            {
                words = wet ? "H<sub>2</sub>O" : ""; if (wet) for (int i = 0; i < 7; i++) kinds.Add(0);
                if (m.salt > 0.007f * m.water && m.salt > 0.1f) { int pairs = m.salt < 0.03f * m.water ? 1 : 3; for (int i = 0; i < pairs; i++) { kinds.Add(1); kinds.Add(2); } if (!wet) for (int i = 0; i < 5; i++) { kinds.Add(1); kinds.Add(2); } words += (wet ? " + " : "") + "Na<sup>+</sup> Cl<sup>−</sup>"; }
                if (m.sand > 0.3f) { kinds.Add(3); kinds.Add(3); words += " + ქვიშა"; } if (m.acid > 0.5f) { kinds.Add(5); kinds.Add(5); words += " + ძმარმჟავა"; } if (m.chalk > 0.5f) { kinds.Add(6); kinds.Add(6); } if (GlassTable.Reaction(p) > 0.02f) { kinds.Add(4); kinds.Add(4); words = "ახალი: CO<sub>2</sub>"; }
            }
            lensWords.text = words; bool solid = p.vessel == Piece.Dish && !wet; float speed = p.vessel == Piece.Jar ? 1.5f : 0.6f + p.heat * 1.6f;
            for (int i = 0; i < bits.Length; i++)
            {
                bits[i].enabled = i < kinds.Count; if (!bits[i].enabled) continue; bits[i].sprite = GlassArt.Bit(kinds[i]);
                if (solid) { int c = i % 4, r = i / 4; bits[i].sprite = GlassArt.Bit((c + r) % 2 == 0 ? 1 : 2); bits[i].rectTransform.anchoredPosition = new Vector2(-39 + c * 26, -39 + r * 26); bits[i].rectTransform.localRotation = Quaternion.identity; continue; } // in rows: a crystal
                float a = i * 2.4f, r1 = 18 + i * 29 % 44; bits[i].rectTransform.anchoredPosition = new Vector2(Mathf.Cos(a) * r1 + 9 * Mathf.Sin(t * speed * 1.7f + i * 1.3f), Mathf.Sin(a) * r1 + 9 * Mathf.Cos(t * speed * 1.3f + i * 2.1f)); bits[i].rectTransform.localRotation = Quaternion.Euler(0, 0, kinds[i] is 0 or 4 or 5 ? Mathf.Sin(t * speed + i) * 50 : 0);
            }
        }

        private void Corner(float dt, float t)
        {
            view.sprite = GlassArt.View(LabAtmosphere.Night); mist.color = new Color(0.94f, 0.98f, 1, Table.fog * 0.85f);
            bool warm = false; foreach (var p in Table.places) warm |= p.burner && p.flame > 0; warmFor = warm ? warmFor + dt : Mathf.Max(0, warmFor - dt); jump = Mathf.Max(0, jump - dt);
            // Pencils near a bored cat do not stand for long.
            if (cupFall < 0 && !carrying && !Juice.Calm && jump <= 0 && warmFor < 6 && (cupWait -= dt) < 0) { cupFall = 0; Clink(0.6f); } else if (cupFall >= 0) cupFall += dt;
            bool pushing = cupFall >= 0 && cupFall < 0.5f; cat.sprite = Kitten.Picture(1, jump > 0 || pushing ? 1 + (int)(t * 8) % 2 : warmFor > 6 ? 3 : 0); cat.rectTransform.anchoredPosition = CatAt + new Vector2(pushing ? -44 * Mathf.Sin(cupFall * 2 * Mathf.PI) : 0, jump > 0 ? 70 * Mathf.Sin(Mathf.Clamp01(jump / 0.7f) * Mathf.PI) : 0);
            float fall = Mathf.Clamp01(cupFall / 0.45f); cup.rectTransform.localRotation = Quaternion.Euler(0, 0, cupFall < 0 ? 0 : 90 * fall); cup.rectTransform.anchoredPosition = CupAt + new Vector2(cupFall < 0 ? 0 : 16 * fall, cupFall < 0 ? 0 : 20 * fall);
        }

        /// <summary>Gas that is heavier than air, poured over a candle.</summary>
        private void Trial(float dt)
        {
            bool trying = trial >= 0; if (tubes.gameObject.activeSelf == trying) { tubes.gameObject.SetActive(!trying); layout = null; } if (trying) { foreach (var join in joins) join.gameObject.SetActive(false); foreach (var run in runs) foreach (var dot in run) dot.enabled = false; }
            candle.enabled = wick.enabled = trial >= 0; if (trial < 0) return; trial += dt; float x = X(tested), side = tested == 0 ? 1 : -1; var art = views[tested].Art.rectTransform; candle.rectTransform.anchoredPosition = new Vector2(x + side * 96, Top - 10); candle.transform.SetAsLastSibling(); wick.transform.SetAsLastSibling();
            float lean = Mathf.Clamp01((trial - 0.7f) / 0.5f), left = 1 - Mathf.Clamp01((trial - 1.3f) / 0.6f); art.anchoredPosition = new Vector2(x + side * 14 * lean, Top + Height(Piece.Jar) / 2 + 60 * lean); art.localRotation = Quaternion.Euler(0, 0, -side * 74 * lean); var gas = views[tested].Mist.rectTransform; gas.anchoredPosition = art.anchoredPosition; gas.localRotation = art.localRotation;
            wick.rectTransform.anchoredPosition = candle.rectTransform.anchoredPosition + new Vector2(0, 60); wick.sprite = GlassArt.Flame(Juice.Calm ? 0 : (int)(Time.unscaledTime * 9) % 3); wick.enabled = left > 0; wick.rectTransform.sizeDelta = new Vector2(32, 40) * left;
            views[tested].Mist.fillAmount *= left; if (trial > 1.85f && trial - dt <= 1.85f) { Burst(candle.rectTransform.anchoredPosition + new Vector2(0, 70), 6, new Color(0.75f, 0.75f, 0.78f, 0.9f), 60); Clink(0.7f); }
            if (trial < 2.7f) return; trial = -1; art.localRotation = views[tested].Mist.rectTransform.localRotation = Quaternion.identity; layout = null; candle.enabled = wick.enabled = false; Finish(tested);
        }

        private void Oops(Mishap what, int at)
        {
            var (head, why) = what switch
            {
                Mishap.SandThrough => ("ფილტრი გადაივსო!", "ქვიშა კიდეს გადაახტა და ჭიქაში ჩავიდა."), Mishap.BoilOver => ("ბუუმ! კოლბა გადმოვიდა!", "ძალიან ძლიერად დუღდა და მარილიანი ქაფი ამოხტა."), Mishap.Pop => ("პახ! კრისტალები ახტა!", "შიგნით ჩარჩენილი წყალი ორთქლად იქცა. ბოლოს ალი დაუწიე."),
                Mishap.FoamOver => ("ქაფის ვულკანი!", "ბევრი ძმარი ერთად ძალიან სწრაფად შუშხუნებს."), Mishap.Drip => ("წვეთ-წვეთ... მაგიდაზე!", "გამაციებლის მეორე მხარეს ჭიქა დადგი და შეაერთე."), _ => ("უი! გადმოიღვარა.", "ზედმეტი მაგიდაზეა. თითით გაწმინდე."),
            };
            if (what == Mishap.Spill && quiet > 0 && scene.Headline.text != head) return; bool again = scene.Headline.text == head && quiet > 0; Say(head, why); if (again) return;
            if (what is Mishap.Spill or Mishap.Drip or Mishap.SandThrough) { if (Audible) AmbientAudio.Instance?.Splash(); Burst(new Vector2(X(at), Top + 20), 6, Clear, 150); return; }
            shake = 1; jump = 0.7f; warmFor = 0; if (Audible) { AmbientAudio.Instance?.Splash(); AmbientAudio.Instance?.Clink(0.5f); }
            Burst(new Vector2(X(at), Foot(at) + Height(Table.places[at].vessel)), 26, what == Mishap.Pop ? Color.white : new Color32(252, 250, 244, 255), 420, what == Mishap.Pop ? GlassArt.Cube : null);
        }
        private void Burst(Vector2 at, int count, Color color, float power, Sprite sprite = null)
        {
            foreach (var one in specks) { if (count == 0) return; if (one.Life > 0) continue; count--; one.Life = Random.Range(0.6f, 1.1f); one.At = at; one.Speed = new Vector2(Random.Range(-0.7f, 0.7f), Random.Range(0.4f, 1)) * power; one.Art.sprite = sprite != null ? sprite : WorkshopTable.Round; one.Art.color = color; one.Art.rectTransform.sizeDelta = Vector2.one * Random.Range(12, 26); one.Art.transform.SetAsLastSibling(); }
        }
        private void Fly(float dt)
        {
            foreach (var one in specks) { one.Life -= dt; one.Art.enabled = one.Life > 0 && !Juice.Calm; if (one.Life <= 0) continue; one.Speed += new Vector2(0, -620 * dt); one.At += one.Speed * dt; if (one.At.y < Top - 20) { one.At.y = Top - 20; one.Speed = Vector2.zero; } one.Art.rectTransform.anchoredPosition = one.At; }
        }

        /// <summary>Pieces that are all on the table are pale on the shelf.</summary>
        private void Counts()
        {
            string now = ""; foreach (var one in Shelf) now += Table.Left(one); if (now == offered) return; offered = now;
            foreach (var one in Shelf) { int left = Table.Left(one); var tile = tiles[one.ToString()]; tile.GetComponentInChildren<CanvasGroup>(); tile.Find("სურათი").GetComponent<Image>().color = left > 0 ? Color.white : new Color(1, 1, 1, 0.25f); tile.Find("სახელი").GetComponent<TMP_Text>().text = GlassGuide.Name(one) + (left > 1 ? " ×" + left : ""); }
        }

        private void Advise(float dt)
        {
            quiet -= dt; foreach (var v in views) v.Ghost.enabled = false; if (Table.recipe == Recipe.None) { guide.Say(null); if (quiet <= 0 && scene.Headline.text != "თავისუფალი ცდა") { scene.Headline.text = "თავისუფალი ცდა"; scene.Detail.text = "ჭურჭელს შეეხე და ლინზა გაჩვენებს, რა არის შიგნით."; } return; }
            var tip = GlassGuide.Next(Table); if (tip.Act == GlassGuide.Act.Put && !(carrying && piece != tip.Piece))
            {
                var ghost = views[tip.To].Ghost; var size = (Vector2)GlassArt.Size(tip.Piece) * S; ghost.enabled = true; ghost.sprite = GlassArt.Sprite(tip.Piece); ghost.rectTransform.sizeDelta = size; ghost.rectTransform.anchoredPosition = new Vector2(X(tip.To), (tip.Piece is Piece.Burner or Piece.Filter ? Top : Foot(tip.To)) + size.y / 2); ghost.color = new Color(1, 1, 1, 0.34f + (Juice.Calm ? 0 : 0.14f * Mathf.Sin(Time.unscaledTime * 4)));
            }
            if (quiet > 0) { guide.Say(null); told = null; return; }
            // A sentence has to hold for a moment, so it does not flicker while something is poured.
            if (tip.Words != wanted) { wanted = tip.Words; wantedFor = 0; } wantedFor += dt; if (told != null && wantedFor < 0.3f) return; told = tip.Words; RectTransform a = null, b = null;
            switch (tip.Act)
            {
                case GlassGuide.Act.Put: a = tip.From >= 0 ? Pad(tip.Piece, tip.From) : tiles[tip.Piece.ToString()]; b = views[tip.To].Spot; break;
                case GlassGuide.Act.Pour: a = tiles[tip.Stuff.ToString()]; b = Table.places[tip.To].filter ? views[tip.To].FilterPad : views[tip.To].VesselPad; break;
                case GlassGuide.Act.Decant: a = views[tip.From].VesselPad; b = views[tip.To].VesselPad; break;
                case GlassGuide.Act.Join: a = (RectTransform)joins[tip.To].transform; break; case GlassGuide.Act.Flame: a = views[tip.To].Slider; break;
                case GlassGuide.Act.Take: a = (RectTransform)views[tip.To].Take.transform; break; case GlassGuide.Act.Empty: a = views[tip.To].VesselPad; b = sink; break; case GlassGuide.Act.Clear: a = Pad(tip.Piece, tip.To); b = tiles[tip.Piece.ToString()]; break;
            }
            guide.Say(tip.Words, carrying ? null : a, carrying ? null : b);
        }
    }
}
