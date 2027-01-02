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
    public sealed partial class GlassBench : MonoBehaviour
    {
        public static GlassBench Current { get; private set; }
        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static GlassLab Lab => Data.plain;
        /// <summary>Which of the lab's tables this is.</summary>
        public static int At { get; private set; }
        private static GlassTable Table => Lab.stands[At].table;

        private const float Step = 205, High = GlassArt.High * GlassArt.Scale, Top = -High / 2 + GlassArt.TableTop * GlassArt.Scale, Raised = 26 * GlassArt.Scale, S = GlassArt.Scale;
        private static readonly Vector2 WindowAt = new Vector2(-590, 92), LampAt = new Vector2((GlassArt.LampX - GlassArt.Wide / 2) * S, High / 2 + 6), LensAt = new Vector2(600, 112), CatAt = new Vector2(648, Top - 14), CupAt = new Vector2(540, Top - 8);
        private static readonly Color Clear = new Color32(104, 188, 226, 235), Cloudy = new Color32(166, 118, 62, 245), Milky = new Color32(236, 236, 226, 235);
        private static readonly Piece[] Shelf = { Piece.Flask, Piece.Beaker, Piece.Dish, Piece.Cooler, Piece.Jar, Piece.Burner, Piece.Filter, Piece.Clips, Piece.Battery, Piece.Lamp };
        private static readonly Stuff[] Bottles = (Stuff[])System.Enum.GetValues(typeof(Stuff));
        private static readonly Color Violet = new Color32(136, 84, 176, 240), Rose = new Color32(240, 104, 142, 240), Azure = new Color32(58, 108, 206, 240), Copper = new Color32(52, 142, 232, 240);

        private sealed class View
        {
            /// <summary>The lighter layer behind the liquid, and the flame scale's two upper colours.</summary>
            public Image Upper, Safe, Fierce;
            public Image Glow, Halo, BurnerHalo, FilterHalo, Burner, Flame, Fluid, Art, Stand, FunnelFluid, Stain, Ghost, Sand, Chalk, Mist, Mark;
            public Image[] Cubes, Bubbles, Wisps, Foam, Grains;
            /// <summary>The holder, its two strips, the copper on them, and the lamp's light.</summary>
            public Image Clip, ClipHalo, Bulb, Rays; public Image[] Strips, Crusts; public RectTransform ClipPad;
            public TMP_Text Label;
            public RectTransform Slider, Knob, VesselPad, BurnerPad, FilterPad, StainPad, Spot;
            public Button Take;
        }
        private sealed class Speck { public Image Art; public Vector2 At, Speed; public float Life; public bool Light; }

        private BenchScene scene;
        private RectTransform board, tubes, held, sink;
        private readonly View[] views = new View[Table.places.Length];
        private readonly Button[] joins = new Button[Table.tubes.Length];
        private readonly Image[][] runs = new Image[Table.tubes.Length][];
        private readonly Dictionary<string, RectTransform> tiles = new Dictionary<string, RectTransform>();
        private readonly List<Speck> specks = new List<Speck>();
        private Image back, over, warmth, lamp, lampTwo, mist, stream;
        /// <summary>The hour the corner shows: 0 day, 1 evening, 2 night; it fades from one to the next.</summary>
        public int Phase { get; private set; }
        private float dusk;
        private Image cat, cup, candle, wick, lens;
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
        /// <summary>A shelf tile; a thing whose tile is on another page still goes back anywhere on the tray.</summary>
        public RectTransform Tile(string id) => tiles[id].gameObject.activeSelf ? tiles[id] : scene.TrayView;
        public bool Shown(string id) => tiles[id].gameObject.activeSelf;
        private RectTransform Way(string id) => tiles[id].gameObject.activeSelf ? tiles[id] : tiles["More"];
        /// <summary>0: what the recipe needs now, 1: all glassware, 2: all materials, 3: what was made and can be used again.</summary>
        public int Page => Table.recipe == Recipe.None && page == 0 ? 1 : page;
        private int page; private Recipe active;
        public RectTransform Sink => sink;
        public RectTransform Pad(Piece kind, int at) => kind == Piece.Burner ? views[at].BurnerPad : kind == Piece.Filter ? views[at].FilterPad : kind == Piece.Clips ? views[at].ClipPad : views[at].VesselPad;
        public RectTransform Spot(int at) => views[at].Spot;
        public RectTransform Slider(int at) => views[at].Slider;
        public Button TakeButton(int at) => views[at].Take;
        public Button JoinButton(int gap) => joins[gap];

        public static void Shut() { if (Current != null) Current.scene.Window.Close(); }
        public static void Open(int stand)
        {
            if (Current != null || stand < 0 || stand >= Lab.stands.Count) return; At = stand; GlassBench self = null;
            var scene = BenchScene.Open("ჩემი მაგიდა", () => self.Book());
            DayClock.Make(scene.Tools, 172); self = scene.Window.gameObject.AddComponent<GlassBench>(); self.scene = scene; Current = self;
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
            Phase = Hour; dusk = Phase; var middle = new Vector2(Two ? GlassArt.Second * S / 2 : 0, 0); back = Art("კუთხე", middle, Behind); over = Art("კუთხე სხვა საათზე", middle, Behind); over.color = Color.clear;
            mist = Box("ორთქლი მინაზე", WindowAt + new Vector2(0, 3), new Vector2(150, 144), new Color(0.94f, 0.98f, 1, 0));
            var pane = PadOf("მინის გაწმენდა", new Vector2(190, 190)); pane.anchoredPosition = WindowAt; pane.gameObject.AddComponent<ValveBench.Slide>().Moved = _ => { if (Table.fog <= 0.02f) return; Table.fog = Mathf.Max(0, Table.fog - 0.05f); Squeak(); };
            warmth = Box("ნათება", new Vector2(LampAt.x, 60) + middle, new Vector2(1300 + middle.x * 2, 640), new Color(1, 0.78f, 0.42f, 0.2f), DecorArt.Soft());
            lamp = Box("ნათურა", LampAt, GlassArt.Lamp(false).rect.size * S, Color.white, GlassArt.Lamp(false)); lamp.rectTransform.pivot = new Vector2(0.5f, 1); if (Two) { lampTwo = Box("მეორე ნათურა", LampAt + middle * 2, lamp.rectTransform.sizeDelta, Color.white, lamp.sprite); lampTwo.rectTransform.pivot = new Vector2(0.5f, 1); }
            var CatAt = GlassBench.CatAt + new Vector2(Far, 0); var CupAt = GlassBench.CupAt + new Vector2(Far, 0); cup = Box("ფანქრები", CupAt, GlassArt.Pencils.rect.size * S, Color.white, GlassArt.Pencils); cup.rectTransform.pivot = new Vector2(0.5f, 0);
            var cupPad = PadOf("ფანქრების დაბრუნება", new Vector2(110, 120)); cupPad.anchoredPosition = CupAt + new Vector2(0, 6); GlassHandTap(cupPad, () => { if (cupFall < 0) return; cupFall = -1; cupWait = 50; Clink(0.8f); Juice.Bounce(cup.transform); });
            cat = Box("კატა", CatAt, new Vector2(24, 20) * 4, Color.white, Kitten.Picture(1, 0)); cat.rectTransform.pivot = new Vector2(0.5f, 0); cat.rectTransform.localScale = new Vector3(-1, 1, 1);
            var catPad = PadOf("მოფერება", new Vector2(120, 110)); catPad.anchoredPosition = CatAt + new Vector2(0, 40); GlassHandTap(catPad, () => { Juice.Sparkle(cat.transform, 6); if (Audible) AmbientAudio.Instance?.Drop(1.5f); warmFor = 0; });

            Helpers(); for (int i = 0; i < views.Length; i++) views[i] = Place(i);
            tubes = (RectTransform)LabUI.Object(board, "მილები").transform; tubes.anchorMin = tubes.anchorMax = new Vector2(0.5f, 0.5f); tubes.sizeDelta = Vector2.zero; tubes.anchoredPosition = Vector2.zero;
            for (int i = 0; i < joins.Length; i++)
            {
                int gap = i; runs[i] = Many(4, "მიდის", new Vector2(12, 12), WorkshopTable.Round, Color.white);
                joins[i] = LabUI.Button(board, "+", () => { if (!Table.Tube(gap)) return; Clink(Table.tubes[gap] ? 1.3f : 0.8f); GameSaveManager.Instance.Commit(); }, 64); joins[i].name = "მილი " + i;
                var r = (RectTransform)joins[i].transform; r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f); BenchScene.Ink(joins[i], 26, 40);
            }
            // Pads and buttons lie over everything that is drawn, the filter's over the beaker's.
            foreach (var v in views) { v.StainPad.SetAsLastSibling(); v.VesselPad.SetAsLastSibling(); v.ClipPad.SetAsLastSibling(); v.BurnerPad.SetAsLastSibling(); v.FilterPad.SetAsLastSibling(); }
            foreach (var join in joins) join.transform.SetAsLastSibling(); foreach (var v in views) { v.Slider.SetAsLastSibling(); v.Take.transform.SetAsLastSibling(); }

            lens = Art("ლინზა", LensAt, GlassArt.Lens); bits = new Image[16]; for (int i = 0; i < bits.Length; i++) { bits[i] = Box("ნაწილაკი", Vector2.zero, new Vector2(35, 25), Color.white, null, lens.transform); }
            var strip = Box("ლინზის სიტყვები", new Vector2(0, -112), new Vector2(230, 38), UiTokens.Paper, null, lens.transform); lensWords = SaltBench.Label("", Vector2.zero, 22, strip.rectTransform); lensWords.color = UiTokens.Ink; lensWords.fontStyle = FontStyles.Bold; lensWords.rectTransform.sizeDelta = new Vector2(222, 36); Fit(lensWords);
            var close = PadOf("ლინზის დახურვა", new Vector2(200, 230)); close.anchoredPosition = LensAt; close.SetParent(lens.transform, true); GlassHandTap(close, () => looked = -1);

            stream = Box("ნაკადი", Vector2.zero, new Vector2(10, 10), Color.white); stream.rectTransform.pivot = new Vector2(0.5f, 1); stream.enabled = false;
            candle = Box("სანთელი", Vector2.zero, GlassArt.Candle.rect.size * S, Color.white, GlassArt.Candle); candle.rectTransform.pivot = new Vector2(0.5f, 0); wick = Box("სანთლის ალი", Vector2.zero, new Vector2(32, 40), Color.white, GlassArt.Flame(0)); wick.rectTransform.pivot = new Vector2(0.5f, 0); candle.enabled = wick.enabled = false;
            for (int i = 0; i < 26; i++) specks.Add(new Speck { Art = Box("წინწკალი", Vector2.zero, new Vector2(16, 16), Color.white, WorkshopTable.Round) }); foreach (var one in specks) one.Art.enabled = false;
            foreach (var word in scene.Stage.GetComponentsInChildren<TMP_Text>()) if (word.transform.parent == scene.Stage) { word.transform.SetAsLastSibling(); word.rectTransform.anchoredPosition = new Vector2(16, 2); }
            Sides(); guide = Guide.Under(scene); Tray();
        }
        private static void GlassHandTap(RectTransform pad, System.Action tap) { var b = pad.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None; b.targetGraphic = pad.GetComponent<Image>(); b.onClick.AddListener(() => tap()); }
        private static Vector2 Within(Sprite sprite, float wide, float high) => sprite.rect.size * Mathf.Min(wide / sprite.rect.width, high / sprite.rect.height);
        private static void Fit(TMP_Text text) { text.enableAutoSizing = true; text.fontSizeMin = 15; text.fontSizeMax = 22; }

        private View Place(int at)
        {
            float x = X(at); var v = new View();
            v.Spot = Box("ადგილი", new Vector2(x, Top - 2), new Vector2(120, 14), new Color(0.35f, 0.2f, 0.1f, 0.2f), WorkshopTable.Round).rectTransform;
            v.Glow = Box("ალის შუქი", new Vector2(x, Top + 60), new Vector2(560, 440), Color.clear, DecorArt.Soft());
            v.BurnerHalo = Art("ნაპირი", new Vector2(x, Top + Height(Piece.Burner) / 2), GlassArt.Halo(Piece.Burner)); v.FilterHalo = Art("ნაპირი", new Vector2(x, Top + Height(Piece.Filter) / 2), GlassArt.Halo(Piece.Filter)); v.Halo = Art("ნაპირი", Vector2.zero, GlassArt.Halo(Piece.Beaker));
            v.Burner = Art("სანთურა", new Vector2(x, Top + Height(Piece.Burner) / 2), GlassArt.Sprite(Piece.Burner)); v.Flame = Box("ალი", new Vector2(x, Top + 34), new Vector2(40, 46), Color.white, GlassArt.Flame(0)); v.Flame.rectTransform.pivot = new Vector2(0.5f, 0);
            v.Stand = Art("ფილტრი", new Vector2(x, Top + Height(Piece.Filter) / 2), GlassArt.Sprite(Piece.Filter)); v.FunnelFluid = Filled(Art("ფილტრში", v.Stand.rectTransform.anchoredPosition, GlassArt.Mask(Piece.Filter)));
            v.Grains = Many(9, "ქვიშა ქაღალდზე", new Vector2(9, 6), null, new Color32(150, 104, 58, 255));
            Holder(v, at, x); v.Mist = Filled(Art("აირი", Vector2.zero, GlassArt.Mask(Piece.Jar))); v.Upper = Filled(Art("ზედა ფენა", Vector2.zero, GlassArt.Mask(Piece.Beaker))); v.Fluid = Filled(Art("სითხე", Vector2.zero, GlassArt.Mask(Piece.Beaker)));
            v.Sand = Filled(Art("ფსკერი", Vector2.zero, GlassArt.Mask(Piece.Beaker))); v.Sand.color = new Color32(162, 114, 64, 255); v.Chalk = Filled(Art("ცარცი", Vector2.zero, GlassArt.Mask(Piece.Beaker))); v.Chalk.color = new Color32(250, 246, 238, 255);
            Strips(v, x); v.Cubes = Many(14, "კრისტალი", Vector2.one * 18, GlassArt.Cube, Color.white); v.Bubbles = Many(9, "ბუშტი", Vector2.one * 9, WorkshopTable.Round, new Color(1, 1, 1, 0.8f)); v.Foam = Many(9, "ქაფი", Vector2.one * 24, WorkshopTable.Round, new Color32(252, 250, 244, 255));
            Inside(at); v.Art = Art("ჭურჭელი", Vector2.zero, GlassArt.Sprite(Piece.Beaker)); Shining(v, x); v.Wisps = Many(4, "ორთქლი", new Vector2(27, 33), SaltBench.Wisp, Color.white);
            v.Ghost = Art("აქ დადგი", Vector2.zero, GlassArt.Sprite(Piece.Beaker)); v.Ghost.enabled = false;
            v.Stain = Art("ლაქა", new Vector2(x + 30, Top - 16), GlassArt.Stain(at));
            v.StainPad = PadOf("ლაქის გაწმენდა", new Vector2(170, 44)); v.StainPad.anchoredPosition = new Vector2(x + 30, Top - 16);
            v.StainPad.gameObject.AddComponent<ValveBench.Slide>().Moved = _ => { var p = Table.places[at]; if (p.stain <= 0) return; p.stain = Mathf.Max(0, p.stain - 0.07f); Squeak(); if (p.stain <= 0) { Juice.Sparkle(v.Spot, 5); GameSaveManager.Instance.Commit(); } };
            v.Label = SaltBench.Label("", new Vector2(x, -199), 20, board); v.Label.textWrappingMode = TextWrappingModes.Normal; v.Label.rectTransform.sizeDelta = new Vector2(Step - 8, 48); v.Label.lineSpacing = -14; Fit(v.Label); v.Label.fontSizeMax = 20;

            v.VesselPad = PadOf("ჭურჭლის ხელი", Vector2.one); GlassHand.On(v.VesselPad.gameObject, e => Lift(e, Table.places[at].vessel, null, at), Carry, Drop, () => { Clink(1.4f); if (Table.places[at].vessel is Piece.Battery or Piece.Lamp) { Say(GlassGuide.Name(Table.places[at].vessel), About(at)); return; } looked = looked == at ? -1 : at; });
            v.BurnerPad = PadOf("სანთურის ხელი", new Vector2(130, 76)); v.BurnerPad.anchoredPosition = new Vector2(x, Top + 36); GlassHand.On(v.BurnerPad.gameObject, e => Lift(e, Piece.Burner, null, at), Carry, Drop, () => Heat(at, Table.places[at].flame > 0 ? 0 : 0.55f));
            v.FilterPad = PadOf("ფილტრის ხელი", new Vector2(160, 110)); v.FilterPad.anchoredPosition = new Vector2(x, Top + 176); GlassHand.On(v.FilterPad.gameObject, e => Lift(e, Piece.Filter, null, at), Carry, Drop, null);

            HolderPad(v, at, x); v.Slider = PadOf("ალის სახელური", new Vector2(190, 56)); v.Slider.anchoredPosition = new Vector2(x, -148);
            Box("ჩარჩო", Vector2.zero, new Vector2(176, 26), RoomArt.Ink, null, v.Slider); Box("ზონა", new Vector2(-84 + 168 * 0.21f, 0), new Vector2(168 * 0.42f, 18), new Color32(108, 170, 220, 255), null, v.Slider); v.Fierce = Box("ზონა", Vector2.zero, Vector2.one, new Color32(220, 84, 62, 255), null, v.Slider); v.Safe = Box("ზონა", Vector2.zero, Vector2.one, new Color32(240, 180, 76, 255), null, v.Slider);
            v.Knob = Box("სახელური", Vector2.zero, new Vector2(30, 44), RoomArt.Ink, null, v.Slider).rectTransform; Box("სახელური", Vector2.zero, new Vector2(22, 36), RoomArt.Cream, null, v.Knob); Box("ხაზი", Vector2.zero, new Vector2(4, 22), LabUI.Coral, null, v.Knob);
            v.Slider.gameObject.AddComponent<ValveBench.Slide>().Moved = e => { if (RectTransformUtility.ScreenPointToLocalPointInRectangle(v.Slider, e.position, e.pressEventCamera, out var p)) Heat(at, (p.x + 84) / 168); };
            v.Take = LabUI.Button(board, "აღება", () => Take(at), 60); v.Take.name = "აღება " + at; v.Take.GetComponent<Image>().color = UiTokens.Gold; BenchScene.Ink(v.Take, 20, 26); var t = (RectTransform)v.Take.transform; t.anchorMin = t.anchorMax = t.pivot = new Vector2(0.5f, 0.5f); t.sizeDelta = new Vector2(150, 60);
            return v;
        }

        private void Tray()
        {
            foreach (var one in Bottles) Slot(one.ToString(), GlassGuide.Name(one), GlassArt.Bottle(one), e => { if (Lab.Has(one)) Lift(e, Piece.None, one, -1); }, () => { if (GlassTable.Hangs(one) && Lab.Has(one)) HangQuick(one); else if (Lab.Has(one)) Say(GlassGuide.Name(one), "დაიჭირე, ჭურჭლის თავზე მიიტანე და გააჩერე."); else if (GlassLab.Price(one) > 0) GlassStore.Open(one); else Say(GlassGuide.Name(one), "ჯერ უნდა გააკეთო."); });
            foreach (var one in Shelf) Slot(one.ToString(), GlassGuide.Name(one), GlassArt.Sprite(one), e => { if (Table.Left(one) > 0) Lift(e, one, null, -1); }, () => { if (Lab.Has(one)) Quick(one); else if (one == Piece.Battery) Say(GlassGuide.Name(one), "პირველს თვითონ გააკეთებ: ჭიქის ბატარეა."); else GlassStore.Open(one); });
            Slot("Sink", "ნიჟარა", GlassArt.Sink, null, () => Say("ნიჟარა", "დასაცლელი ჭურჭელი აქ მოიტანე.")); sink = tiles["Sink"];
            Slot("More", "ჭურჭელი", GlassArt.More, null, () => { page = NextPage; Clink(1.2f); Counts(); });
        }
        private int NextPage => Page == 2 && System.Array.Exists(Bottles, b => GlassTable.From(b) != Recipe.None && Lab.Has(b)) ? 3 : Page >= 2 ? Table.recipe == Recipe.None ? 1 : 0 : Page + 1;
        private void Slot(string id, string name, Sprite sprite, System.Action<PointerEventData> lift, System.Action tap)
        {
            var tile = LabUI.Panel(scene.Tray, name, UiTokens.Paper); tile.sprite = LabUI.Frame(); tile.type = Image.Type.Sliced; tile.pixelsPerUnitMultiplier = 1 / LabUI.PixelScale; tile.raycastTarget = true; LabUI.Size(tile.gameObject, 112, 94, 0);
            var art = ReactionWorkbench.Rect(tile.transform, "სურათი", new Vector2(0, 15), Within(sprite, 70, 60), Color.white, sprite);
            var text = LabUI.Text(tile.transform, name, 18, UiTokens.Ink); text.name = "სახელი"; text.fontStyle = FontStyles.Bold; text.alignment = TextAlignmentOptions.Bottom; text.textWrappingMode = name.Contains(" ") ? TextWrappingModes.Normal : TextWrappingModes.NoWrap; text.lineSpacing = -24; text.enableAutoSizing = true; text.fontSizeMin = 11; text.fontSizeMax = 18;
            LabUI.Fill(text.rectTransform); text.rectTransform.offsetMin = new Vector2(3, 7); text.rectTransform.offsetMax = new Vector2(-3, -72);
            GlassHand.On(tile.gameObject, lift ?? (_ => { }), e => { if (carrying) Carry(e); }, e => { if (carrying) Drop(e); }, tap); tiles[id] = tile.rectTransform;
        }

        // ------------------------------------------------------------ the finger

        private Vector2 Board(PointerEventData e) => RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var at) ? at : new Vector2(0, -9999);
        /// <summary>The place under a board point, or -1.</summary>
        private static int Under(Vector2 at) { int i = Mathf.RoundToInt(at.x / Step) + 2; return i >= 0 && i < Table.places.Length && at.y > -High / 2 && at.y < High / 2 + 60 && Mathf.Abs(at.x - X(i)) < Step / 2 ? i : -1; }

        private void Lift(PointerEventData e, Piece what, Stuff? bottle, int place)
        {
            if (carrying || trial >= 0 || what == Piece.None && bottle == null) return;
            carrying = true; above = -1; overFor = 0; going = spilt = warned = false; before = Board(e); scooped = false; piece = what; stuff = bottle; from = place; finger = Board(e); measure = float.MaxValue; idle = 0;
            // One lift pours one finished thing at most, so a second is never wasted by holding on.
            if (bottle is Stuff made && GlassTable.From(made) is var kind && kind != Recipe.None) { float open = Lab.open[(int)kind]; measure = Mathf.Min(Lab.Grams(made), open > 10 ? open : open + GlassTable.Portion(kind)); }
            var sprite = bottle != null ? GlassArt.Bottle(bottle.Value) : GlassArt.Sprite(what); held = Art("ხელში", finger, sprite).rectTransform; Clink(1.1f);
        }
        private void Carry(PointerEventData e) { if (carrying) finger = Board(e); }
        private void Drop(PointerEventData e)
        {
            if (!carrying) return; finger = Board(e); bool poured = Pouring || spilt, nothing = !spilt && !warned; int to = Under(finger), was = from; var what = piece; bool bottle = stuff != null;
            var strip = stuff; LetGo(); if (strip is Stuff metal && GlassTable.Hangs(metal)) { if (to >= 0 && HangOn(metal, to)) GameSaveManager.Instance.Commit(); return; } if (bottle || poured) { if (bottle && nothing && finger.y > -High / 2) Say("არაფერი დაისხა", to >= 0 && Table.places[to].vessel != Piece.None ? "ჭურჭლის თავზე ცოტა ხანს გააჩერე." : "ჯერ ჭურჭელი დადგი, მერე მის თავზე გააჩერე."); GameSaveManager.Instance.Commit(); return; }
            bool inSink = RectTransformUtility.RectangleContainsScreenPoint(sink, e.position, e.pressEventCamera), toTray = finger.y <= -High / 2; bool done = false;
            if (inSink && was >= 0 && what is not (Piece.Burner or Piece.Filter or Piece.Clips or Piece.Battery or Piece.Lamp)) { Table.Empty(was); done = true; if (Audible) AmbientAudio.Instance?.Splash(); Say("დაცლილია", GlassGuide.Name(what) + " ისევ სუფთაა."); }
            else if (to >= 0) { done = was < 0 ? Table.Put(what, to) : Table.Move(what, was, to); if (!done && to != was) Say("აქ არ ერგება", finger.y > 60 && was >= 0 ? "შესანახად ქვემოთ, უჯრაში ჩამოიტანე." : Why(what)); }
            else if (toTray && was >= 0) { done = Table.Store(what, was); if (!done) Say("ჯერ დაცალე", "ჭურჭელი ნიჟარასთან მიიტანე."); }
            if (!done) return; if (Audible) AmbientAudio.Instance?.SetDown(what == Piece.Burner ? 0.8f : 1.1f); looked = -1; GameSaveManager.Instance.Commit();
        }
        private void LetGo() { if (held != null) Destroy(held.gameObject); held = null; carrying = Pouring = false; stuff = null; piece = Piece.None; from = -1; stream.enabled = false; }
        private static string Why(Piece what) => what switch { Piece.Burner => "სანთურა კოლბის ან ჯამის ქვეშ დგება.", Piece.Filter => "ფილტრი ჭიქის თავზე დგება.", Piece.Clips => "დამჭერი ჭიქის თავზე დგება.", _ => "ეს ადგილი დაკავებულია." };

        /// <summary>A tap on a shelf piece puts it where the recipe wants it, or on the first place that takes it.</summary>
        private void Quick(Piece what)
        {
            if (Table.Left(what) <= 0) { if (Table.Find(what) < 0) GlassStore.Open(what); else Say(GlassGuide.Name(what), "უკვე მაგიდაზეა."); return; }
            var tip = GlassGuide.Next(Table); int to = tip.Act == GlassGuide.Act.Put && tip.Piece == what ? tip.To : -1;
            // The condenser stands beside the flask with room for a glass behind it, whatever was put down first.
            if (to < 0 && what == Piece.Cooler && Table.Find(Piece.Flask) is var flask && flask >= 0) foreach (int side in new[] { 1, -1 }) if (to < 0 && flask + 2 * side >= 0 && flask + 2 * side < Table.places.Length && Table.Fits(what, flask + side)) to = flask + side;
            if (to < 0 && what == Piece.Beaker && Table.recipe == Recipe.PureWater && Table.Find(Piece.Flask) is var hot && hot >= 0) foreach (int side in new[] { 2, -2 }) if (to < 0 && Table.Fits(what, hot + side)) to = hot + side; if (to < 0 && what is Piece.Clips or Piece.Filter) for (int i = 0; i < Table.places.Length && to < 0; i++) if (Table.places[i].vessel == Piece.Beaker && Table.Fits(what, i)) to = i; for (int i = 0; i < Table.places.Length && to < 0; i++) if (Table.Fits(what, i)) to = i;
            if (to >= 0 && Table.Put(what, to)) { if (Audible) AmbientAudio.Instance?.SetDown(1.1f); Toward(to); GameSaveManager.Instance.Commit(); } else Say("ადგილი აღარ არის", Why(what));
        }

        private void Heat(int at, float to)
        {
            var p = Table.places[at]; if (!p.burner) return; to = to < 0.05f ? 0 : Mathf.Clamp01(to); if (Mathf.RoundToInt(to * 10) != Mathf.RoundToInt(p.flame * 10) && Audible) AmbientAudio.Instance?.Ratchet(0.85f + to * 0.4f); p.flame = to;
        }

        /// <summary>Grams that this lift can still pour.</summary>
        private float measure;
        private static Color Flow(Stuff one) => one switch
        {
            Stuff.Oil => Oily, Stuff.Soap => Soapy, Stuff.Brine => Cloudy, Stuff.Vinegar => new Color32(236, 204, 110, 255), Stuff.Cabbage => Violet, Stuff.Copper => Copper, Stuff.Purple => Violet, Stuff.Pink => Rose, Stuff.Blue => Azure, Stuff.Yeast => new Color32(206, 170, 118, 255), _ => GlassTable.Powder(one) ? Color.white : Clear,
        };
        private void Pour(float dt)
        {
            Pouring = false; stream.enabled = false; if (!carrying) return;
            int to = Under(finger); bool liquid = from >= 0 && Table.places[from].mix.Liquid > 0.05f && piece is not (Piece.Burner or Piece.Filter or Piece.Clips), can = !(stuff is Stuff metal && GlassTable.Hangs(metal)) && to >= 0 && to != from && Table.Takes(to, stuff is Stuff solid && GlassTable.Powder(solid));
            if (can && stuff is Stuff some && (Table.Heaped(some, to) || measure < 0.05f || Enough(to))) can = false;
            float moved = Vector2.Distance(finger, before); before = finger; if (!can || stuff == null && !liquid) { above = -1; held.localRotation = Quaternion.identity; held.anchoredPosition = finger + new Vector2(0, 46); return; }
            // It pours only where the hand stops: what is carried past a vessel never drips into it.
            if (!going || to != above) { if (to != above || moved > 5 + 160 * dt) overFor = 0; going = false; above = to; overFor += dt; if (overFor < 0.2f) { held.localRotation = Quaternion.identity; held.anchoredPosition = finger + new Vector2(0, 46); return; } }
            var tip = Table.recipe == Recipe.None ? default : GlassGuide.Next(Table); bool asked = Table.recipe == Recipe.None || tip.To == to && (stuff is Stuff same ? tip.Act is GlassGuide.Act.Pour && tip.Stuff == same : tip.Act == GlassGuide.Act.Decant && tip.From == from);
            if (!asked && !going && Harm(to)) { held.localRotation = Quaternion.identity; held.anchoredPosition = finger + new Vector2(0, 46); return; } var had = Table.Ready(to);
            float rate = stuff is Stuff one ? GlassTable.Rate(one) : GlassTable.Rate(Stuff.Brine);
            float grams = Mathf.Min(rate * dt, measure); Pouring = stuff is Stuff bottle ? Table.Pour(bottle, to, grams) : Table.Decant(from, to, grams); if (!Pouring) return; going = spilt = true; measure -= grams;
            if (!asked && had != Recipe.None && Table.Ready(to) == Recipe.None) Say("უი! " + GlassGuide.Name(had) + " აღარ არის!", (stuff is Stuff fell ? GlassGuide.Name(fell) : "სხვა სითხე") + " ჩაერია. ნიჟარაში დაცალე, ან ნახე, რა გამოვა.");
            bool dry = stuff is Stuff powder && GlassTable.Powder(powder);
            float rim = Rim(to), size = Mathf.Max(held.sizeDelta.x, held.sizeDelta.y) / 2; var mouth = new Vector2(X(to), Mathf.Min(rim + 46, 190)); held.localRotation = Quaternion.Euler(0, 0, 68); held.anchoredPosition = mouth + new Vector2(size * 0.92f, size * -0.2f);
            stream.enabled = true; stream.color = stuff is Stuff shown ? Flow(shown) : Tint(Table.places[from].mix);
            stream.rectTransform.anchoredPosition = mouth + new Vector2(-4, 2); stream.rectTransform.sizeDelta = new Vector2(stuff is Stuff.Vinegar or Stuff.Soda or Stuff.Blue or Stuff.Peroxide or Stuff.Yeast or Stuff.Lye or Stuff.Citric or Stuff.Soap ? 6 : 10, Mathf.Max(20, mouth.y - rim + 34));
            if ((nextDrop -= dt) <= 0) { nextDrop = 0.17f; if (Audible) AmbientAudio.Instance?.Drop(dry ? 0.7f : Random.Range(0.95f, 1.15f)); }
        }

        /// <summary>Where the carried thing stands still, for how long, and whether it pours there.</summary>
        private int above = -1; private float overFor; private bool going, spilt, warned; private Vector2 before;
        /// <summary>While a recipe is still being learned nothing finished is spoiled or wasted by a wrong move; later that is the player's own business.</summary>
        private bool Harm(int to)
        {
            if (Lab.Made(Table.recipe) > 0) return false; var there = Table.places[to]; bool clean = there.mix.water > 10 && Table.Pure(to) && there.vessel == Piece.Beaker, done = (clean || Table.Ready(to) != Recipe.None) && stuff != Stuff.Pure, dear = stuff is Stuff made && GlassTable.From(made) != Recipe.None; if (!done && !dear) return false;
            if (!warned && !spilt) Say(done ? "ფრთხილად! აქ უკვე " + (clean ? "სუფთა წყალია." : "მზა ნივთია.") : GlassGuide.Name(stuff.Value) + " აქ არ გვჭირდება.", done ? "სხვა ჭურჭელში ჩაასხი, თორემ გაფუჭდება." : "შევინახოთ: ის თვითონაც ბევრ შრომას ითხოვს."); warned = true; return true;
        }

        private void Take(int at)
        {
            if (Trying(at)) { if (trial < 0) { trial = 0; tested = at; looked = -1; } return; }
            Finish(at);
        }
        /// <summary>The first jar of gas is tried on a candle: that is how it is found out what is in it. Carbon dioxide needs so little for it that the jar is kept: a customer waits for the first one.</summary>
        private static bool Trying(int at) => Table.Ready(at) is var ready && ready is Recipe.Gas or Recipe.Hydrogen or Recipe.Oxygen && Lab.Made(ready) == 0;
        private void Finish(int at)
        {
            bool test = Trying(at), own = Table.Ready(at) == Recipe.Cell && !Lab.Has(Piece.Battery), large = Table.BigOnes(at); int grams = Mathf.RoundToInt(Table.places[at].mix.salt + Table.places[at].mix.copper), count = Table.Count(at); var ready = Table.Ready(at); int stars = Lab.Level(ready); var closed = Closed();
            var what = Table.Take(at, !test || ready == Recipe.Gas); if (what == Recipe.None) return; finished = what == Table.recipe; GameSaveManager.Instance.Commit(); page = 0; var opened = closed.FindAll(Lab.Knows); opened.Remove(what); bool better = Lab.Level(what) > stars;
            Juice.Sparkle(views[at].Spot, 14); if (what == Recipe.Bubbles) Float(new Vector2(X(at), Top + 110), 12); if (Audible) AmbientAudio.Instance?.Sparkle(); int times = Lab.Made(what);
            if (own) Say("შენი პირველი ბატარეა!", "თაროზე რჩება: სხვა ცდებს დენს მისცემს."); else if (test && what == Recipe.Hydrogen) Say("ტკაც! წყალბადი აფეთქდა!", "ის ჰაერის ჟანგბადს შეუერთდა და ისევ წყალი გახდა."); else if (test && what == Recipe.Oxygen) Say("მბჟუტავი სანთელი აინთო!", "ეს ჟანგბადია: ცეცხლი მასში უკეთ იწვის."); else if (test) Say("სანთელი ჩაქრა!", "ალს ცოტა აირიც ეყო. ქილა თაროზეა!"); else Say("+" + count + " " + GlassGuide.Name(what) + (what is Recipe.Crystals or Recipe.Vitriol ? " (" + (large ? "დიდი" : "წვრილი") + ", " + grams + " გ)" : ""), (better && times > 1 ? "ახალი ვარსკვლავი! ახლა უფრო ძვირად იყიდება. " : "") + "თაროზე: " + Lab.stock[(int)what]);
            if (test) { StartCoroutine(Soon(() => Cards(what, large, times, opened))); return; } Cards(what, large, times, opened);
        }
        /// <summary>What was just seen stays in sight for a moment before a card covers it.</summary>
        private System.Collections.IEnumerator Soon(System.Action then) { yield return new WaitForSecondsRealtime(1.8f); then(); }
        private void Cards(Recipe what, bool large, int times, List<Recipe> opened)
        {
            string fresh = opened.Count > 0 ? "წიგნში ახალია: " + string.Join(", ", opened.ConvertAll(GlassGuide.Name)) : null;
            if (times == 1) CompletionCard.Show(GlassGuide.Name(what) + " · " + GlassGuide.Formula(what), GlassGuide.Lesson(what, large) + (fresh != null ? "\n\n<b>" + fresh + "</b>" : ""), "გასაგებია", null);
            else if (fresh != null) CompletionCard.Show("ახალი რეცეპტი!", fresh, "ვნახოთ", Book, "მერე", null);
        }
        private static List<Recipe> Closed() { var closed = new List<Recipe>(); for (var one = Recipe.Crystals; one <= GlassTable.Last; one++) if (!Lab.Knows(one)) closed.Add(one); return closed; }

        // ------------------------------------------------------------ the book

        private static readonly Recipe[][] Pages =
        {
            new[] { Recipe.PureWater, Recipe.Crystals, Recipe.Gas, Recipe.Fizz, Recipe.Purple, Recipe.Pink, Recipe.Blue, Recipe.White, Recipe.Vitriol, Recipe.Tower }, new[] { Recipe.Metal, Recipe.Cell, Recipe.Key, Recipe.Hydrogen, Recipe.Oxygen, Recipe.HotIce },
            new[] { Recipe.Soap, Recipe.Bubbles, Recipe.Bomb, Recipe.Stick },
        };
        public const string Current3 = "სახლისთვის", Current2 = "დენი და სკოლის რეცეპტები", Current1 = "წყალი, ფერი, აირი";
        private static readonly string[] Leaves = { Current1, Current2, Current3 };
        private static bool News(int leaf) => System.Array.Exists(Pages[leaf], r => Lab.Knows(r) && Lab.Made(r) == 0);
        /// <summary>The order somebody waits for first, then the recipe on the table, then something new.</summary>
        private void Book()
        {
            if (Lab.Waiting is GlassLab.Order order && Lab.heard && Lab.stock[(int)order.Want] == 0 && Lab.Knows(order.Want)) { Book(Leaf(order.Want), order.Want); return; }
            if (Table.recipe != Recipe.None && Table.seen && Lab.Knows(Table.recipe)) { Book(Leaf(Table.recipe), Table.recipe); return; } Book(News(0) ? 0 : News(1) ? 1 : News(2) ? 2 : 0, Recipe.None);
        }
        private static int Leaf(Recipe recipe) { for (int k = 1; k < Pages.Length; k++) if (System.Array.IndexOf(Pages[k], recipe) >= 0) return k; return 0; }
        public const string Choose = "გავაკეთოთ!";
        /// <summary>Small pictures on the left, only of what is open and the next one to come; everything that is to be read is about the chosen one, on the right.</summary>
        private void Book(int leaf, Recipe chosen)
        {
            if (carrying) LetGo(); var window = LabUI.Window("რა გავაკეთოთ?" + (Lab.Learning ? "" : "  <size=70%>" + Progress + "</size>"), 1120, 650); var body = window.Body; body.GetComponent<VerticalLayoutGroup>().spacing = 12;
            var open = new List<Recipe>(System.Array.FindAll(Pages[leaf], Lab.Knows)); var coming = System.Array.Find(Pages[leaf], r => !Lab.Knows(r)); if (coming != Recipe.None) open.Add(coming);
            if (!open.Contains(chosen)) { chosen = open.Find(r => Lab.Knows(r) && Lab.Made(r) == 0); if (chosen == Recipe.None) chosen = open[0]; }
            int leaves = 0; for (int k = 0; k < Pages.Length; k++) if (System.Array.Exists(Pages[k], Lab.Knows)) leaves++;
            if (leaves > 1)
            {
                var tabs = LabUI.Row(body, "გვერდები", 10); tabs.childForceExpandWidth = true; LabUI.Size(tabs.gameObject, 72);
                for (int k = 0; k < Pages.Length; k++) { if (!System.Array.Exists(Pages[k], Lab.Knows)) continue; int to = k; var tab = LabUI.Button(tabs.transform, Leaves[k], () => { if (to == leaf) return; window.Close(); Book(to, Recipe.None); }, 50); tab.name = Leaves[k]; LabUI.Size(tab.gameObject, 50, 0, 1); tab.GetComponent<Image>().color = k == leaf ? UiTokens.Sage : News(k) ? UiTokens.Gold : UiTokens.Paper; BenchScene.Ink(tab, 15, 21); }
            }
            var main = LabUI.Row(body, "რეცეპტები", 16); main.childAlignment = TextAnchor.UpperLeft; LabUI.Size(main.gameObject, leaves > 1 ? 392 : 474); var grid = LabUI.Column(main.transform, "სურათები", 10); LabUI.Size(grid.gameObject, 400, 0, 1); var page = LabUI.Panel(main.transform, "არჩეული", UiTokens.Paper); LabUI.Size(page.gameObject, leaves > 1 ? 392 : 474, 400, 0);
            var tiles = new List<(Recipe what, Image back)>(); HorizontalLayoutGroup row = null; const int wide = 4; int cells = Mathf.Max(wide, Mathf.CeilToInt((open.Count + (Lab.Learning ? 0 : 1)) / (float)wide) * wide);
            for (int i = 0; i < cells; i++)
            {
                if (i % wide == 0) { row = LabUI.Row(grid.transform, "რიგი", 10); row.childForceExpandWidth = true; LabUI.Size(row.gameObject, 128); } if (i == open.Count && !Lab.Learning) { var free = LabUI.Secondary(row.transform, GlassGuide.Name(Recipe.None), () => Start(Recipe.None), 128); free.name = GlassGuide.Name(Recipe.None); LabUI.Size(free.gameObject, 128, 0, 1); BenchScene.Ink(free, 15, 21); if (Table.recipe == Recipe.None) free.GetComponent<Image>().color = UiTokens.Sage; continue; } if (i >= open.Count) { LabUI.Size(LabUI.Object(row.transform, "ცარიელი"), 128, 0, 1); continue; }
                var one = open[i]; bool known = Lab.Knows(one); var tile = LabUI.Button(row.transform, "", () => { if (chosen == one && known) { Start(one); return; } chosen = one; Show(); }, 128); tile.name = GlassGuide.Name(one); LabUI.Size(tile.gameObject, 128, 0, 1); var area = (RectTransform)tile.transform; tiles.Add((one, tile.GetComponent<Image>()));
                var name = tile.GetComponentInChildren<TMP_Text>(); SchoolPick.Style(name, 13, 19); name.fontStyle = FontStyles.Bold; name.alignment = TextAlignmentOptions.Bottom; name.lineSpacing = -14; name.rectTransform.offsetMin = new Vector2(4, 9); name.rectTransform.offsetMax = new Vector2(-4, -78); name.text = known ? GlassGuide.Name(one) : "?";
                Pin(area, "ნივთი", new Vector2(0.5f, 1), new Vector2(0, -46), Within(GlassArt.Good(one), 60, 60), GlassArt.Good(one), known ? Lab.CanMake(one) ? 1 : 0.5f : 0.18f);
                if (known && Lab.Made(one) == 0) { var fresh = Pin(area, "ახალი", Vector2.one, new Vector2(-34, -16), new Vector2(64, 24), LabUI.Rounded(), 1); fresh.color = UiTokens.Coral; fresh.type = Image.Type.Sliced; var word = SaltBench.Label("ახალი", Vector2.zero, 16, fresh.rectTransform); word.raycastTarget = false; word.fontStyle = FontStyles.Bold; word.rectTransform.sizeDelta = new Vector2(62, 22); }
                else if (known) for (int k = 0; k < Lab.Level(one); k++) Pin(area, "ვარსკვლავი", Vector2.one, new Vector2(-16, -16 - 20 * k), Vector2.one * 19, GlassArt.Star(true), 1);
            }
            Show();

            void Start(Recipe what) { Table.recipe = what; told = null; quiet = idle = this.page = 0; finished = false; window.Close(); }
            void Show()
            {
                foreach (var (what, back) in tiles) back.color = what == chosen ? UiTokens.Gold : Lab.Knows(what) ? UiTokens.Paper : new Color32(226, 216, 196, 255);
                var area = page.rectTransform; Ui.Clear(area); bool known = Lab.Knows(chosen); float high = leaves > 1 ? 0 : 20; TMP_Text Line(string words, float y, float tall, float most, bool bold) { var text = LabUI.Text(area, words, most, UiTokens.Ink); SchoolPick.Style(text, 15, most); if (bold) text.fontStyle = FontStyles.Bold; text.raycastTarget = false; var r = text.rectTransform; r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.sizeDelta = new Vector2(360, tall); r.anchoredPosition = new Vector2(0, y); return text; }
                Pin(area, "ნივთი", new Vector2(0.5f, 0.5f), new Vector2(0, 138 + high), Within(GlassArt.Good(chosen), 110, 100), GlassArt.Good(chosen), known ? 1 : 0.18f); if (!known) { Line("ჯერ დახურულია", 52, 40, 28, true); Line(Asks(chosen), -20, 90, 24, false); return; }
                Line(GlassGuide.Name(chosen), 62 + high, 38, 29, true); Line(GlassGuide.About(chosen) + " <color=#2C6B4F><b>+" + Lab.Value(chosen) + "</b></color>", 26 + high, 32, 21, false);
                var kinds = System.Array.FindAll(GlassLab.Needs(chosen), k => k != Piece.Burner); var missing = Lab.Lacks(chosen); float step = Mathf.Min(76, 340f / kinds.Length); for (int k = 0; k < kinds.Length; k++) Pin(area, "სურათი", new Vector2(0.5f, 0.5f), new Vector2((k - (kinds.Length - 1) / 2f) * step, -38 + high / 2), Within(GlassArt.Sprite(kinds[k]), step - 8, 66), GlassArt.Sprite(kinds[k]), missing.Contains(kinds[k]) ? 0.3f : 1);
                var lacks = missing.ConvertAll(GlassGuide.Name); lacks.AddRange(Lab.Short(chosen).ConvertAll(GlassGuide.Name)); bool awaited = Lab.Waiting is GlassLab.Order order && order.Want == chosen && Lab.heard; int level = Lab.Level(chosen);
                Line(lacks.Count > 0 ? "აკლია: <b>" + string.Join(", ", lacks) + "</b>" : awaited ? "<b>" + GlassRoom.Who(Lab.Waiting) + " ამას ელოდება!</b>" : level < 3 && Lab.Made(chosen) > 0 ? "ვარსკვლავამდე (ფასი იზრდება): " + Lab.points[(int)chosen] + " / " + GlassLab.Stars[level] : Lab.stock[(int)chosen] > 0 ? "თაროზეა: " + Lab.stock[(int)chosen] : "", -98, 40, 21, false);
                var go = LabUI.Button(area, Choose, () => Start(chosen), 72); go.name = Choose; go.GetComponent<Image>().color = UiTokens.Sage; BenchScene.Ink(go, 20, 28); var at = (RectTransform)go.transform; at.anchorMin = at.anchorMax = at.pivot = new Vector2(0.5f, 0); at.sizeDelta = new Vector2(330, 72); at.anchoredPosition = new Vector2(0, 14);
            }
        }
        /// <summary>The far goal: every recipe found, every star earned.</summary>
        private static string Progress { get { int found = 0, stars = 0, all = (int)GlassTable.Last; for (int i = 1; i <= all; i++) { if (Lab.Made((Recipe)i) > 0) found++; stars += Lab.Level((Recipe)i); } return "ნაპოვნია " + found + "/" + all + ",  ვარსკვლავი " + stars + "/" + all * 3; } }
        /// <summary>What opens a closed recipe, in one line.</summary>
        internal static string Asks(Recipe recipe)
        {
            if (!Lab.Taught(recipe)) return "სკოლაში, ატომების მაგიდასთან: " + SchoolWork.Lines[0][recipe == Recipe.Oxygen ? SchoolWork.OxygenStep : SchoolWork.IceStep].Name;
            foreach (var (what, stars) in GlassLab.Opens(recipe)) if (!Lab.Met(what, stars)) return stars < 2 ? "ჯერ გააკეთე: " + GlassGuide.Name(what) : "ჯერ " + stars + " ვარსკვლავი აიღე: " + GlassGuide.Name(what); return "";
        }
        public static Image Pin(RectTransform parent, string name, Vector2 anchor, Vector2 at, Vector2 size, Sprite sprite, float seen) { var image = ReactionWorkbench.Rect(parent, name, Vector2.zero, size, new Color(1, 1, 1, seen), sprite); image.raycastTarget = false; image.rectTransform.anchorMin = image.rectTransform.anchorMax = anchor; image.rectTransform.anchoredPosition = at; return image; }

        // ------------------------------------------------------------ every frame

        private void Say(string headline, string detail) { scene.Headline.text = headline; scene.Detail.text = detail; quiet = 3.6f; }
        private float squeak; private void Squeak() { if (Time.unscaledTime < squeak) return; squeak = Time.unscaledTime + 0.2f; if (Audible) AmbientAudio.Instance?.Clink(1.8f); }

        /// <summary>All tiles stay within the tray on a narrow screen too.</summary>
        private void Narrow()
        {
            float wide = scene.TrayView.rect.width; if (wide < 100 || Mathf.Abs(wide - trayWide) < 1) return; trayWide = wide;
            var row = scene.Tray.GetComponent<HorizontalLayoutGroup>(); float gap = row != null ? row.spacing : 10, sides = row != null ? row.padding.horizontal : 20;
            int shown = 0; foreach (var tile in tiles.Values) if (tile.gameObject.activeSelf) shown++;
            foreach (var tile in tiles.Values) { var size = tile.GetComponent<LayoutElement>(); size.minWidth = size.preferredWidth = Mathf.Min(94, Mathf.Floor((wide - sides) / shown - gap)); }
        }
        private float trayWide;

        private void Update()
        {
            var area = scene.Stage.rect; float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f), t = Juice.Calm ? 0.3f : Time.unscaledTime; bool still = CompletionCard.IsOpen;
            shake = Mathf.Max(0, shake - dt * 2); float wobble = Juice.Calm || Data.shakeOff ? 0 : shake * 9 * Mathf.Sin(Time.unscaledTime * 50);
            float scale = Mathf.Min(area.height / High, area.width / 1400); Slide(dt, area.width / 2 / Mathf.Max(0.01f, scale)); board.localScale = Vector3.one * scale; board.anchoredPosition = new Vector2(wobble - pan * scale, 0);
            if (!still) { Pour(dt); Table.Step(dt); } foreach (var (what, at) in Table.News) Oops(what, at); Table.News.Clear();
            Shape(); for (int i = 0; i < views.Length; i++) Draw(i, t, dt); Home(t, dt); Runs(t); Look(t); Corner(dt, t); Narrow(); Trial(dt); Fly(dt); Counts(); Advise(dt);
        }

        /// <summary>Everything that changes only when a piece or a tube does.</summary>
        private void Shape()
        {
            string now = ""; for (int i = 0; i < views.Length; i++) { var p = Table.places[i]; now += (int)p.vessel + (p.burner ? "b" : "") + (p.filter ? "f" : "") + (p.clips ? "c" : "") + (i < Table.tubes.Length && Table.tubes[i] ? "-" : " "); } now += (carrying ? from + "" + (int)piece : "") + active; if (now == layout) return; layout = now;
            for (int i = 0; i < views.Length; i++)
            {
                var v = views[i]; var p = Table.places[i]; bool any = p.vessel != Piece.None; float x = X(i);
                bool lifted = carrying && from == i; v.BurnerHalo.enabled = p.burner && !(lifted && piece == Piece.Burner); v.FilterHalo.enabled = p.filter && !(lifted && piece == Piece.Filter); v.Halo.enabled = any && !(lifted && piece == p.vessel); v.Burner.enabled = p.burner; v.Burner.color = lifted && piece == Piece.Burner ? new Color(1, 1, 1, 0.3f) : Color.white; v.BurnerPad.gameObject.SetActive(p.burner); v.Slider.gameObject.SetActive(p.burner);
                v.Stand.enabled = v.FunnelFluid.enabled = p.filter; v.Stand.color = lifted && piece == Piece.Filter ? new Color(1, 1, 1, 0.3f) : Color.white; v.FilterPad.gameObject.SetActive(p.filter); v.VesselPad.gameObject.SetActive(any); v.Art.enabled = v.Upper.enabled = v.Fluid.enabled = v.Sand.enabled = v.Chalk.enabled = v.Mist.enabled = any; if (!any) continue;
                var size = (Vector2)GlassArt.Size(p.vessel) * S; var at = new Vector2(x, Foot(i) + size.y / 2); v.Art.sprite = GlassArt.Sprite(p.vessel); v.Halo.sprite = GlassArt.Halo(p.vessel); v.Halo.rectTransform.anchoredPosition = at; v.Halo.rectTransform.sizeDelta = size + Vector2.one * 4 * S; v.Art.color = lifted && piece == p.vessel ? new Color(1, 1, 1, 0.35f) : Color.white;
                foreach (var image in new[] { v.Art, v.Upper, v.Fluid, v.Sand, v.Chalk, v.Mist }) { image.rectTransform.anchoredPosition = at; image.rectTransform.sizeDelta = size; if (image != v.Art && !GlassTable.Shut(p.vessel)) image.sprite = GlassArt.Mask(p.vessel); if (image != v.Art && GlassTable.Shut(p.vessel)) image.enabled = false; }
                v.VesselPad.anchoredPosition = at; v.VesselPad.sizeDelta = new Vector2(Mathf.Max(size.x, 110), Mathf.Max(size.y, 70));
            }
            Ui.Clear(tubes); Returns(); for (int i = 0; i < joins.Length; i++)
            {
                // A flask beside a beaker is only offered a tube when gas is to go there.
                bool on = Table.tubes[i], fits = Table.Joins(i) && (on || !Cup(i) || Table.recipe == Recipe.None || active is Recipe.Fizz or Recipe.White); joins[i].gameObject.SetActive(fits && !carrying); if (!fits) continue;
                var path = Path(i); joins[i].GetComponentInChildren<TMP_Text>().text = on ? "×" : "+"; joins[i].GetComponent<Image>().color = on ? UiTokens.Paper : UiTokens.Gold;
                var r = (RectTransform)joins[i].transform; r.sizeDelta = Vector2.one * (on ? 48 : 68); r.anchoredPosition = new Vector2((X(i) + X(i + 1)) / 2, Mathf.Max(path[0].y, path[1].y) - (on ? 46 : 30)); bool wire = Table.Wire(i); if (wire) r.anchoredPosition = path[4] + new Vector2(0, on ? 34 : 0);
                foreach (var (width, color) in wire ? new (float, Color)[] { (13f, on ? RoomArt.Ink : new Color32(255, 243, 214, 0)), (7f, new Color32(206, 74, 62, (byte)(on ? 255 : 90))), (2f, new Color32(255, 190, 160, (byte)(on ? 255 : 0))) } : new (float, Color)[] { (27f, new Color32(255, 243, 214, 255)), (18f, RoomArt.Ink), (12f, new Color32(214, 236, 230, (byte)(on ? 255 : 70))), (4f, new Color32(255, 255, 255, (byte)(on ? 255 : 60))) })
                { if (!on && width > 12) continue; for (int k = 1; k < path.Length; k++) SaltBench.Segment(tubes, path[k - 1] + (width < 5 ? new Vector2(-2, 2) : Vector2.zero), path[k] + (width < 5 ? new Vector2(-2, 2) : Vector2.zero), width, color); }
            }
        }

        private static bool Cup(int gap) => (Table.places[gap].vessel == Piece.Beaker || Table.places[gap + 1].vessel == Piece.Beaker) && (Table.places[gap].vessel == Piece.Flask || Table.places[gap + 1].vessel == Piece.Flask);
        /// <summary>A short tube's way, from where the steam, water or gas comes.</summary>
        private static Vector2[] Path(int gap)
        {
            if (Table.Wire(gap)) return Cord(gap); if (Table.places[gap].clips || Table.places[gap + 1].clips) return Siphon(gap);
            int a = gap, b = gap + 1; Piece from = Table.places[a].vessel, to = Table.places[b].vessel; if (to == Piece.Flask || from == Piece.Beaker) { (a, b) = (b, a); (from, to) = (to, from); }
            if (from == Piece.Cooler) { float y = Top + 39 * S; return new[] { new Vector2(X(a), y), new Vector2(X(b), y), new Vector2(X(b), Top + 24 * S) }; }
            float start = Foot(a) + Height(from) - 6, end = to is Piece.Jar or Piece.Beaker ? Top + 12 * S : Top + Height(to) - 8, over = Mathf.Max(start, Top + Height(to)) + 24; return new[] { new Vector2(X(a), start), new Vector2(X(a), over), new Vector2(X(b), over), new Vector2(X(b), end) };
        }
        private static Vector2 Along(Vector2[] path, float k)
        {
            float all = 0; for (int i = 1; i < path.Length; i++) all += Vector2.Distance(path[i - 1], path[i]); float left = k * all;
            for (int i = 1; i < path.Length; i++) { float d = Vector2.Distance(path[i - 1], path[i]); if (left <= d) return Vector2.Lerp(path[i - 1], path[i], left / Mathf.Max(1, d)); left -= d; } return path[^1];
        }
        private void Runs(float t)
        {
            Circle(t);
            for (int i = 0; i < runs.Length; i++)
            {
                float flow = 0; Color color = Color.white; bool on = Table.tubes[i] && Table.Joins(i);
                if (on && Table.Wire(i)) { flow = Table.places[i].flow; color = Spark; } else if (on && Mathf.Max(Splits(i), Splits(i + 1)) is var gases && gases > 0) { flow = gases; color = new Color32(226, 240, 255, 255); }
                else if (on) foreach (int end in new[] { i, i + 1 })
                {
                    var p = Table.places[end]; if (p.vessel == Piece.Flask) { var next = Table.places[i + i + 1 - end].vessel; bool gas = next == Piece.Jar || next == Piece.Beaker && GlassTable.Reaction(p) > 0.02f; flow = gas ? GlassTable.Reaction(p) / 2 : GlassTable.Steam(p) / 2; color = gas ? new Color32(236, 206, 116, 255) : new Color32(255, 255, 255, 255); }
                    else if (p.vessel == Piece.Cooler) { int flask = Table.Next(end, Piece.Flask); if (Table.places[i + i + 1 - end].vessel == Piece.Beaker) { flow = flask < 0 ? 0 : GlassTable.Steam(Table.places[flask]) / 2; color = new Color32(86, 170, 214, 255); } }
                }
                var path = flow > 0.02f ? Path(i) : null; for (int k = 0; k < runs[i].Length; k++) { runs[i][k].enabled = path != null; if (path == null) continue; runs[i][k].color = color; runs[i][k].rectTransform.anchoredPosition = Along(path, Table.Wire(i) && Turn(i) < 0 ? 1 - (t * 0.5f + k / (float)runs[i].Length) % 1 : (t * 0.5f + k / (float)runs[i].Length) % 1); }
            }
        }

        private static Color Tint(GlassMix mix) { var c = Murk(mix); if (mix.Liquid < 0.05f) return c; c = Color.Lerp(c, Copper, Mathf.Clamp01(mix.copper / mix.Liquid * 5)); c = Color.Lerp(c, mix.Sour ? Rose : mix.Basic ? Azure : Violet, Mathf.Clamp01(mix.dye / mix.Liquid * 7)); return Everyday(Color.Lerp(c, new Color32(214, 226, 244, 255), Mathf.Clamp01(mix.white / mix.Liquid * 9)), mix); }
        private static Color Murk(GlassMix mix) { if (mix.Liquid < 0.05f) return Clear; var c = Color.Lerp(Clear, Cloudy, Mathf.Clamp01(mix.sand / mix.Liquid * 9)); if (mix.acid > 0) c = Color.Lerp(c, new Color32(236, 214, 140, 220), Mathf.Clamp01(mix.acid / mix.Liquid * 0.8f)); return Color.Lerp(c, Milky, Mathf.Clamp01(mix.chalk / mix.Liquid * 1.5f)); }

        private void Draw(int i, float t, float dt)
        {
            var v = views[i]; var p = Table.places[i]; float x = X(i), foot = Foot(i); v.Flame.enabled = p.burner && p.flame > 0;
            if (v.Flame.enabled) { v.Flame.sprite = GlassArt.Flame(Juice.Calm ? 0 : (int)(t * 9) % 3); v.Flame.rectTransform.sizeDelta = new Vector2(30 + 32 * p.flame, 22 + 34 * p.flame); }
            if (p.burner) { v.Knob.anchoredPosition = new Vector2(-84 + 168 * p.flame, 0); float calm = Table.Calm; foreach (var (zone, a, b) in new[] { (v.Safe, 0.42f, calm), (v.Fierce, calm, 1f) }) { zone.rectTransform.anchoredPosition = new Vector2(-84 + 84 * (a + b), 0); zone.rectTransform.sizeDelta = new Vector2(168 * (b - a), 18); } }
            v.Stain.color = new Color(1, 1, 1, Mathf.Clamp01(p.stain * 1.4f)); v.Stain.rectTransform.localScale = Vector3.one * (0.5f + 0.5f * p.stain); v.StainPad.gameObject.SetActive(p.stain > 0.02f);
            v.FunnelFluid.color = Tint(p.funnel); var f = GlassArt.Fill(Piece.Filter); v.FunnelFluid.fillAmount = p.funnel.Liquid < 0.05f ? 0 : Mathf.Lerp(f.x, f.y, Mathf.Sqrt(p.funnel.Liquid / Table.FunnelHolds));
            float paper = p.paper + p.funnel.white, held = p.caught + p.funnel.sand + p.funnel.leaf; var dust = paper > held ? new Color32(255, 254, 248, 255) : p.funnel.dye + p.mix.dye > 0.3f ? new Color32(122, 58, 134, 255) : new Color32(150, 104, 58, 255);
            for (int k = 0; k < v.Grains.Length; k++) { v.Grains[k].color = dust; v.Grains[k].enabled = p.filter && Mathf.Max(held, paper * 1.4f) > k * 0.6f + 0.2f; v.Grains[k].rectTransform.anchoredPosition = new Vector2(x - 2 + (k * 13 % 5 - 2) * (4 + k), Top + 142 + k * 4); }
            Metals(i, t); bool any = p.vessel != Piece.None; float level = 0, bottom = foot + 8; var size = (Vector2)GlassArt.Size(any ? p.vessel : Piece.Beaker) * S;
            if (p.Open)
            {
                var fill = GlassArt.Fill(p.vessel); v.Fluid.color = Tint(p.mix); v.Fluid.fillAmount = level = p.mix.Liquid < 0.05f ? 0 : Mathf.Lerp(fill.x, fill.y, p.mix.Liquid / p.Holds);
                v.Upper.color = Tint(p.top); v.Upper.fillAmount = p.top.Empty ? 0 : level = Mathf.Lerp(fill.x, fill.y, (p.mix.Liquid + p.top.Liquid) / p.Holds); float heap = p.mix.chalk + p.mix.soda + p.mix.leaf + p.mix.ore + p.mix.yeast, lump = p.mix.bar + p.mix.scum + p.mix.citric + p.mix.plaster + p.mix.stone; heap += lump; v.Chalk.color = lump > heap / 2 ? Lump(p.mix) : p.mix.yeast > heap / 2 ? new Color32(206, 170, 118, 255) : p.mix.leaf > heap / 2 ? new Color32(122, 58, 134, 255) : p.mix.ore > heap / 2 ? new Color32(74, 138, 226, 255) : new Color32(250, 246, 238, 255);
                v.Sand.fillAmount = p.mix.sand < 0.2f ? 0 : fill.x + Mathf.Min(0.12f, p.mix.sand * 0.008f); v.Chalk.fillAmount = heap < 0.2f ? 0 : fill.x + (p.vessel == Piece.Dish && lump > 0.2f ? Mathf.Min(0.5f, heap * 0.022f) : Mathf.Min(0.2f, heap * 0.01f)); v.Mist.fillAmount = 0;
            }
            else if (any) { v.Upper.fillAmount = v.Fluid.fillAmount = v.Sand.fillAmount = v.Chalk.fillAmount = 0; var fill = GlassArt.Fill(Piece.Jar); bool light = p.light > p.gas; float gas = Mathf.Max(p.gas, p.light, p.oxy) / GlassTable.JarHolds; v.Mist.fillOrigin = light ? 1 : 0; v.Mist.fillAmount = p.vessel == Piece.Jar && gas > 0 ? light ? 0.05f + 0.93f * gas : Mathf.Lerp(fill.x, fill.y, gas) : 0; v.Mist.color = light ? new Color(0.72f, 0.86f, 1, 0.6f + 0.06f * Mathf.Sin(t * 3)) : p.oxy > p.gas ? new Color(1, 0.72f, 0.66f, 0.5f + 0.06f * Mathf.Sin(t * 3)) : new Color(1, 0.93f, 0.7f, 0.5f + 0.06f * Mathf.Sin(t * 3)); }
            // How much is enough: a mark on the glass that collects the clean water.
            if (v.Mark == null) { v.Mark = Box("ზომა", Vector2.zero, new Vector2(64, 5), UiTokens.Coral); v.Mark.raycastTarget = false; v.Mark.transform.SetSiblingIndex(v.Ghost.transform.GetSiblingIndex()); } v.Mark.enabled = p.vessel == Piece.Beaker && !p.filter && active == Recipe.PureWater && Table.Next(i, Piece.Cooler) >= 0 && p.mix.water < GlassTable.PureEnough && !(carrying && from == i);
            if (v.Mark.enabled) { var full = GlassArt.Fill(Piece.Beaker); v.Mark.rectTransform.anchoredPosition = new Vector2(x, foot + Mathf.Lerp(full.x, full.y, GlassTable.PureEnough / p.Holds) * size.y); }
            float surface = foot + level * size.y, wide = p.vessel == Piece.Dish ? 100 : p.vessel == Piece.Flask ? 60 : 62;
            float solid = p.vessel == Piece.Dish ? p.mix.Solid : 0, grain = p.warmth / Mathf.Max(0.01f, p.dried) < 0.42f ? 25 : 15;
            for (int k = 0; k < v.Cubes.Length; k++) { bool on = solid > 0.25f + k * 0.62f; v.Cubes[k].enabled = on; if (!on) continue; int first = grain > 20 ? 4 : 6, row = k < first ? 0 : k < first * 2 + 1 ? 1 : 2, n = first + Mathf.Min(row, 1), c = row == 0 ? k : row == 1 ? k - first : k - first * 2 - 1; v.Cubes[k].rectTransform.sizeDelta = Vector2.one * grain; v.Cubes[k].rectTransform.anchoredPosition = new Vector2(x + (c - (n - 1) / 2f) * grain * 0.86f, bottom + grain / 2 + row * grain * 0.62f); bool blue = p.mix.copper > p.mix.salt; v.Cubes[k].rectTransform.localRotation = Quaternion.Euler(0, 0, blue ? 24 : 0); v.Cubes[k].color = Table.Sandy(i) ? new Color32(206, 164, 110, 255) : blue ? new Color32(70, 146, 250, 255) : Color.white; if (p.mix.ice > p.mix.salt + p.mix.copper) { v.Cubes[k].rectTransform.sizeDelta = new Vector2(9, grain * 1.7f); v.Cubes[k].rectTransform.localRotation = Quaternion.Euler(0, 0, (k * 7 % 5 - 2) * 24); } } // long white needles
            float steam = GlassTable.Steam(p), react = GlassTable.Reaction(p), boil = Mathf.Max(p.mix.Liquid > 1 && p.Open ? Mathf.Clamp01((p.heat - 0.25f) * 1.6f) : 0, Mathf.Clamp01(Mathf.Max(react / 2, p.mix.water > 1 ? p.mix.fizz / p.mix.water * 6 : 0))); boil = Mathf.Max(boil, Mathf.Clamp01(Splits(i) / 2));
            for (int k = 0; k < v.Bubbles.Length; k++) { bool on = !Juice.Calm && boil * v.Bubbles.Length > k + 0.3f && level > 0; v.Bubbles[k].enabled = on; if (!on) continue; float up = (t * (0.7f + 0.5f * boil) + k * 0.37f) % 1; v.Bubbles[k].rectTransform.anchoredPosition = new Vector2(x + Mathf.Sin(k * 2.4f) * wide * 0.5f, Mathf.Lerp(bottom + 4, Mathf.Max(bottom + 6, surface - 5), up)); }
            for (int k = 0; k < v.Foam.Length; k++) { bool on = p.foam > 0.06f && k < 2 + p.foam * 8; v.Foam[k].enabled = on; if (!on) continue; float climb = p.foam * (foot + size.y - surface); v.Foam[k].rectTransform.anchoredPosition = new Vector2(x + Mathf.Sin(k * 1.9f) * (k > 4 ? 12 : wide * 0.36f), surface + climb * k / v.Foam.Length + 2 * Mathf.Sin(t * 6 + k)); }
            bool open = p.vessel == Piece.Dish ? p.heat > 0.12f && p.mix.water > 0.5f : steam > 0.05f && Table.Next(i, Piece.Cooler) < 0;
            for (int k = 0; k < v.Wisps.Length; k++) { v.Wisps[k].enabled = open; if (!open) continue; float up = Juice.Calm ? k * 0.25f : (t * 0.45f + k * 0.25f) % 1; v.Wisps[k].rectTransform.anchoredPosition = new Vector2(x + (p.vessel == Piece.Dish ? (k - 1.5f) * 26 : (k % 2 * 2 - 1) * 5) + 6 * Mathf.Sin(t * 2 + k), foot + size.y + up * 84); v.Wisps[k].color = new Color(1, 1, 1, 0.9f * Mathf.Sin(up * Mathf.PI)); }
            if (any && !Juice.Calm && p.rage > 0.15f && !(carrying && from == i)) v.Art.rectTransform.anchoredPosition = new Vector2(x + Mathf.Sin(t * 60) * 4 * p.rage, foot + size.y / 2); else if (any) v.Art.rectTransform.anchoredPosition = new Vector2(x, foot + size.y / 2);
            v.Label.text = p.vessel == Piece.None ? "" : Named(i); bool ready = Table.Ready(i) != Recipe.None && !carrying && trial < 0; if (v.Take.gameObject.activeSelf != ready) { v.Take.gameObject.SetActive(ready); if (ready) { bool test = Trying(i); v.Take.GetComponentInChildren<TMP_Text>().text = test ? "სანთელზე ცდა" : "აღება"; ((RectTransform)v.Take.transform).sizeDelta = new Vector2(test ? 200 : 150, 60); Juice.Bounce(v.Take.transform); } }
            if (ready) ((RectTransform)v.Take.transform).anchoredPosition = new Vector2(x, Mathf.Min(High / 2 - 36, (p.clips ? Top + 51 * S : p.filter ? Top + Height(Piece.Filter) : foot + size.y) + 44));
        }

        /// <summary>The name and the formula of what a vessel holds, always both.</summary>
        private static string Named(int i)
        {
            var p = Table.places[i]; var m = p.mix; const string water = "H<sub>2</sub>O"; string Line(string name, string formula) => "<b>" + name + "</b>\n<size=88%>" + formula + "</size>";
            if (p.vessel is Piece.Battery or Piece.Lamp) return p.flow > 0.02f ? Line("დენი გადის", "e<sup>−</sup> → e<sup>−</sup>") : ""; if (p.vessel == Piece.Jar && p.light > p.gas) return Line("წყალბადი", "H<sub>2</sub> · " + Mathf.RoundToInt(p.light) + "%");
            if (p.clips && p.coat > 1 && p.minus != GlassTable.Metal.Key && m.copper < 0.3f && m.Liquid > 1) return Line("უფერო ხსნარი", "ZnSO<sub>4</sub> + " + water);
            if (p.vessel == Piece.Jar && p.oxy > p.gas) return Line("ჟანგბადი", "O<sub>2</sub> · " + Mathf.RoundToInt(p.oxy) + "%");
            if (p.vessel == Piece.Jar) return p.gas < 1 ? "" : Line("ნახშირორჟანგი", "CO<sub>2</sub> · " + Mathf.RoundToInt(p.gas) + "%"); if (p.vessel == Piece.Cooler || m.Liquid + m.salt + m.sand + m.chalk + m.leaf + m.soda + m.copper + m.ore + m.white + m.yeast + m.ice + m.Other < 1) return "";
            if (GlassTable.Splitting(p) > 0.02f) return Line("ქაფდება!", "H<sub>2</sub>O<sub>2</sub> → H<sub>2</sub>O + O<sub>2</sub>"); if (GlassTable.Reaction(p) > 0.02f) return Line("შუშხუნებს!", "CO<sub>2</sub>"); if (Called(m) is string daily) return daily; string much = " · " + Mathf.RoundToInt(m.Liquid) + " გ", salts = Mathf.RoundToInt(m.copper) + " გ";
            if (!p.top.Empty) return Line("ორი ფენა", water + " / " + water + " + NaCl"); if (m.Dyed && m.Liquid > 0.05f) return Line((m.salt > 1.5f ? "მარილიანი " : "") + (m.Sour ? "ვარდისფერი" : m.Basic ? "ლურჯი" : "იისფერი"), "ანთოციანი" + much); if (m.leaf > 0.5f) return Line("წითელი კომბოსტო", "ანთოციანი");
            if (m.ore > 0.5f) return Line("ლურჯი ფხვნილი", "CuSO<sub>4</sub>·5" + water); if (m.copper > 0.3f) return m.Liquid < 0.05f ? Line("ლურჯი კრისტალები", "CuSO<sub>4</sub>·5" + water + " · " + salts) : Line("ლურჯი ხსნარი", "CuSO<sub>4</sub> + " + water + much);
            if (m.white > 0.5f) return Line("რძისფერი წყალი", "CaCO<sub>3</sub> + " + water); if (m.lime > 0.1f) return Line("კირიანი წყალი", "Ca(OH)<sub>2</sub> + " + water); if (m.soda > 0.3f) return m.Liquid > 5 ? Line("სოდიანი წყალი", "NaHCO<sub>3</sub> + " + water) : Line("საჭმელი სოდა", "NaHCO<sub>3</sub>"); if (m.chalk > 0.5f) return Line("ცარცი", "CaCO<sub>3</sub>"); if (m.perox > 0.5f) return Line("ზეჟანგი", "H<sub>2</sub>O<sub>2</sub> + " + water); if (m.yeast > 0.5f) return Line(m.Liquid > 0.5f ? "საფუარიანი წყალი" : "საფუარი", m.Liquid > 0.5f ? water + " + საფუარი" : "ცოცხალი უჯრედები"); if (m.ice > 0.5f) return m.Liquid < 0.05f ? Line("თეთრი ნემსები", "CH<sub>3</sub>COONa · " + Mathf.RoundToInt(m.ice) + " გ") : Line("ახალი მარილის ხსნარი", "CH<sub>3</sub>COONa + " + water); if (m.acid > 1) return Line("ძმარი", "CH<sub>3</sub>COOH + " + water);
            if (m.Liquid < 0.05f) return Line(m.sand > 0.3f ? "ქვიშიანი მარილი" : "მარილი", "NaCl · " + Mathf.RoundToInt(m.salt) + " გ"); string grams = " · " + Mathf.RoundToInt(m.Liquid) + " გ";
            if (m.sand > 0.3f) return Line("მღვრიე წყალი", water + " + NaCl + ქვიშა"); if (Table.Pure(i)) return Line("სუფთა წყალი", water + grams); if (m.fizz > 0.02f * m.water) return Line("გაზიანი წყალი", water + " + CO<sub>2</sub>" + grams); if (m.left > 0.5f) return Line("ნარჩენი ხსნარი", water + " + მარილები"); return m.salt > 0.03f * m.water ? Line("მარილწყალი", water + " + NaCl" + grams) : Line("წყალი", water + " + მარილების კვალი");
        }

        /// <summary>The lens: which particles are in the vessel that was tapped.</summary>
        private void Look(float t)
        {
            var p = looked >= 0 ? Table.places[looked] : null; bool on = p != null && p.vessel != Piece.None && !GlassTable.Shut(p.vessel); lens.rectTransform.anchoredPosition = LensAt + new Vector2(pan, 0); if (lens.gameObject.activeSelf != on) { lens.gameObject.SetActive(on); if (on) Juice.Bounce(lens.transform); } if (!on) return;
            var kinds = new List<int>(); var m = p.mix; bool wet = m.Liquid > 0.05f; string words = "ცარიელია";
            if (p.vessel == Piece.Jar) { if (p.light > 3) { for (int i = 0; i < 2 + p.light / 12; i++) kinds.Add(14); words = "H<sub>2</sub> მოლეკულები"; } else if (p.oxy > 3) { for (int i = 0; i < 2 + p.oxy / 12; i++) kinds.Add(15); words = "O<sub>2</sub> მოლეკულები"; } else if (p.gas > 3) { for (int i = 0; i < 2 + p.gas / 12; i++) kinds.Add(4); words = "CO<sub>2</sub> მოლეკულები"; } }
            else if (!m.Empty)
            {
                words = wet ? "H<sub>2</sub>O" : ""; if (wet) for (int i = 0; i < 7; i++) kinds.Add(0);
                if (m.salt > 0.007f * m.water && m.salt > 0.1f) { int pairs = m.salt < 0.03f * m.water ? 1 : 3; for (int i = 0; i < pairs; i++) { kinds.Add(1); kinds.Add(2); } if (!wet) for (int i = 0; i < 5; i++) { kinds.Add(1); kinds.Add(2); } words += (wet ? " + " : "") + "Na<sup>+</sup> Cl<sup>−</sup>"; }
                if (m.sand > 0.3f) { kinds.Add(3); kinds.Add(3); words += " + ქვიშა"; } if (m.acid > 0.5f) { kinds.Add(5); kinds.Add(5); words += " + ძმარმჟავა"; } if (m.chalk + m.white > 0.5f) { kinds.Add(6); kinds.Add(6); if (m.white > 0.5f) words += " + CaCO<sub>3</sub>"; }
                if (m.dye > 0.3f) { int kind = m.Sour ? 8 : m.Basic ? 9 : 7; for (int i = 0; i < 3; i++) kinds.Add(kind); words += " + ანთოციანი"; } if (m.lime > 0.1f) { kinds.Add(10); kinds.Add(10); words += " + Ca<sup>2+</sup>"; } if (m.copper + m.ore > 0.3f) { for (int i = 0; i < (wet ? 3 : 8); i++) kinds.Add(11); words += (wet ? " + " : "") + "Cu<sup>2+</sup>"; } if (m.soda > 0.3f) { kinds.Add(12); kinds.Add(12); words += (wet ? " + " : "") + "სოდა"; } if (m.fizz > 0.02f * m.water && wet) { kinds.Add(4); kinds.Add(4); kinds.Add(4); words += " + CO<sub>2</sub>"; }
                if (m.perox > 0.3f) { for (int i = 0; i < 3; i++) kinds.Add(16); words += " + H<sub>2</sub>O<sub>2</sub>"; } if (m.yeast > 0.5f) { kinds.Add(3); words += (wet ? " + " : "") + "საფუარი"; } if (m.ice > 0.3f) { int pairs = wet ? 2 : 6; for (int i = 0; i < pairs; i++) { kinds.Add(1); kinds.Add(5); } words += (wet ? " + " : "") + "Na<sup>+</sup> CH<sub>3</sub>COO<sup>−</sup>"; }
                if (m.Other > 0.3f) words = Seen(m, kinds, words); if (GlassTable.Splitting(p) > 0.02f) { kinds.Add(15); kinds.Add(15); words = "ახალი: O<sub>2</sub>"; } else if (GlassTable.Reaction(p) > 0.02f) { kinds.Add(4); kinds.Add(4); words = "ახალი: CO<sub>2</sub>"; }
                if (p.clips && p.coat > 0.3f && p.minus != GlassTable.Metal.Key && wet) { kinds.Add(13); kinds.Add(13); words += " + Zn<sup>2+</sup>"; } if (Splits(looked) > 0) { kinds.Add(14); kinds.Add(14); words = m.salt > 1.2f ? "ახალი: H<sub>2</sub> + Cl<sub>2</sub>" : "ახალი: H<sub>2</sub> + O<sub>2</sub>"; }
            }
            lensWords.text = words; bool solid = p.vessel == Piece.Dish && !wet && m.salt > 0.3f; float speed = p.vessel == Piece.Jar ? 1.5f : 0.6f + p.heat * 1.6f;
            for (int i = 0; i < bits.Length; i++)
            {
                bits[i].enabled = i < kinds.Count; if (!bits[i].enabled) continue; bits[i].sprite = GlassArt.Bit(kinds[i]);
                if (solid) { int c = i % 4, r = i / 4; bits[i].sprite = GlassArt.Bit((c + r) % 2 == 0 ? 1 : 2); bits[i].rectTransform.anchoredPosition = new Vector2(-39 + c * 26, -39 + r * 26); bits[i].rectTransform.localRotation = Quaternion.identity; continue; } // in rows: a crystal
                float a = i * 2.4f, r1 = 18 + i * 29 % 44; bits[i].rectTransform.anchoredPosition = new Vector2(Mathf.Cos(a) * r1 + 9 * Mathf.Sin(t * speed * 1.7f + i * 1.3f), Mathf.Sin(a) * r1 + 9 * Mathf.Cos(t * speed * 1.3f + i * 2.1f)); bits[i].rectTransform.localRotation = Quaternion.Euler(0, 0, kinds[i] is 0 or 4 or 5 ? Mathf.Sin(t * speed + i) * 50 : 0);
            }
        }

        /// <summary>The corner at this hour, with the wall and the wood the player chose.</summary>
        private Sprite Behind => GlassArt.Backdrop(Phase, Two, Lab.look.Real(GlassLook.Kind.Wall, GlassRoom.RoomOf(At)), Lab.look.Real(GlassLook.Kind.Wood, At));
        private static int Hour => LabAtmosphere.Night ? 2 : SchoolCalendar.Part == DayPart.Evening ? 1 : 0;
        /// <summary>The corner's hour, the lamp and the light of the flames.</summary>
        private void Hours(float dt)
        {
            if (Hour != Phase && over.color.a <= 0) { Phase = Hour; over.sprite = Behind; over.color = new Color(1, 1, 1, 0.001f); }
            if (over.color.a > 0) { float a = over.color.a + dt / 2; if (a >= 1) { back.sprite = over.sprite; a = 0; } over.color = new Color(1, 1, 1, a); }
            dusk = Mathf.MoveTowards(dusk, Phase, dt); lamp.sprite = GlassArt.Lamp(Phase > 0); if (lampTwo != null) { lampTwo.sprite = lamp.sprite; lampTwo.color = lamp.color; } var things = Color.Lerp(Color.white, new Color(0.7f, 0.66f, 0.82f), dusk / 2); cup.color = things; cat.color = Color.Lerp(Color.white, things, 0.6f);
            warmth.color = new Color(1, 0.8f, 0.48f, 0.2f + 0.09f * dusk); lamp.color = Color.Lerp(Color.white, new Color(0.9f, 0.84f, 0.86f), dusk / 2);
            for (int i = 0; i < views.Length; i++) { var p = Table.places[i]; views[i].Glow.color = new Color(1, 0.62f, 0.26f, p.burner && p.flame > 0 ? (0.25f + p.flame * 0.5f) * (0.35f + 0.4f * dusk) * (Juice.Calm ? 1 : 1 + 0.06f * Mathf.Sin(Time.unscaledTime * 11 + i)) : 0); }
        }

        private void Corner(float dt, float t)
        {
            Hours(dt); var CatAt = GlassBench.CatAt + new Vector2(Far, 0); var CupAt = GlassBench.CupAt + new Vector2(Far, 0); mist.color = new Color(0.94f, 0.98f, 1, Table.fog * 0.85f);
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
            candle.enabled = wick.enabled = trial >= 0; if (trial < 0) return; trial += dt; bool bang = Table.places[tested].light > 1, fresh = Table.places[tested].oxy > 1; float x = X(tested), side = tested == 0 ? 1 : -1; var art = views[tested].Art.rectTransform; candle.rectTransform.anchoredPosition = new Vector2(x + side * 96, Top - 10); candle.transform.SetAsLastSibling(); wick.transform.SetAsLastSibling();
            float lean = Mathf.Clamp01((trial - 0.7f) / 0.5f), left = fresh ? 0.45f + 1.25f * Mathf.Clamp01((trial - 1.3f) / 0.35f) : 1 - Mathf.Clamp01((trial - 1.3f) / 0.6f); art.anchoredPosition = new Vector2(x + side * 14 * lean, Top + Height(Piece.Jar) / 2 + 60 * lean); art.localRotation = Quaternion.Euler(0, 0, -side * 74 * lean); var gas = views[tested].Mist.rectTransform; gas.anchoredPosition = art.anchoredPosition; gas.localRotation = art.localRotation;
            wick.rectTransform.anchoredPosition = candle.rectTransform.anchoredPosition + new Vector2(0, 60); wick.sprite = GlassArt.Flame(Juice.Calm ? 0 : (int)(Time.unscaledTime * 9) % 3); wick.enabled = left > 0; wick.rectTransform.sizeDelta = new Vector2(32, 40) * left;
            views[tested].Mist.fillAmount *= fresh ? 1 - Mathf.Clamp01((trial - 1.3f) / 0.8f) : left; if (fresh) { if (trial > 1.35f && trial - dt <= 1.35f) { Burst(candle.rectTransform.anchoredPosition + new Vector2(0, 90), 10, new Color32(255, 226, 150, 255), 260); Clink(1.6f); if (Audible) AmbientAudio.Instance?.Sparkle(); } } else if (bang && trial > 1.35f && trial - dt <= 1.35f) { Burst(candle.rectTransform.anchoredPosition + new Vector2(0, 90), 20, new Color32(255, 214, 110, 255), 420); shake = 0.7f; jump = 0.7f; Clink(0.45f); if (Audible) AmbientAudio.Instance?.SetDown(0.5f); } else if (!bang && trial > 1.85f && trial - dt <= 1.85f) { Burst(candle.rectTransform.anchoredPosition + new Vector2(0, 70), 6, new Color(0.75f, 0.75f, 0.78f, 0.9f), 60); Clink(0.7f); }
            if (trial < 2.7f) return; trial = -1; art.localRotation = views[tested].Mist.rectTransform.localRotation = Quaternion.identity; layout = null; candle.enabled = wick.enabled = false; Finish(tested);
        }

        private void Oops(Mishap what, int at)
        {
            var (head, why) = what switch
            {
                Mishap.SandThrough => ("ფილტრი გადაივსო!", "ქვიშა კიდეს გადაახტა და ჭიქაში ჩავიდა."), Mishap.BoilOver => ("ბუუმ! კოლბა გადმოვიდა!", "ძალიან ძლიერად დუღდა და მარილიანი ქაფი ამოხტა."), Mishap.Pop => ("პახ! კრისტალები ახტა!", "შიგნით ჩარჩენილი წყალი ორთქლად იქცა. ბოლოს ალი დაუწიე."),
                Mishap.FoamOver => ("ქაფის ვულკანი!", "ბევრი ძმარი ერთად ძალიან სწრაფად შუშხუნებს."), Mishap.Drip => ("წვეთ-წვეთ... მაგიდაზე!", "გამაციებლის მეორე მხარეს ჭიქა დადგი და შეაერთე."),
                Mishap.Mixed => ("უი! ფენები აირია.", "ძალიან სწრაფად დაესხა. შემდეგ ჯერზე ცოტ-ცოტა დაასხი."), Mishap.Vanish => ("სითეთრე გაქრა!", "ზედმეტმა აირმა ცარცი ისევ გახსნა. დროზე გაფილტრე."),
                Mishap.Burnt => ("უი! გასაღები გაშავდა.", "დენი ძალიან ძლიერია. შუაში ნათურა ჩართე: ის შეარბილებს."), Mishap.Backward => ("პირიქით! გასაღები დნება!", "სპილენძი მინუსისკენ მიდის. დამჭერს შეეხე და გადაატრიალე."), Mishap.Pool => ("ფუ, აუზის სუნი!", "მარილიდან ქლორი გამოდის. სოდა უკეთესია."),
                Mishap.Lather => ("საპნის ვულკანი!", "ძალიან გაცხელდა და ქაფი ამოხტა. პატარა ალი ჯობია."), Mishap.Scum => ("უი! ფიფქები გაჩნდა.", "წყალში მარილებია და საპონი მათ ეკვრის. სუფთა წყალი ჯობია."), Mishap.Early => ("ადრე აშუშხუნდა!", "წყალი მოხვდა და მჟავა სოდას შეხვდა. ბურთი მშრალად კეთდება."), _ => ("უი! გადმოიღვარა.", "ზედმეტი მაგიდაზეა. თითით გაწმინდე."),
            };
            if (what == Mishap.Spill && quiet > 0 && scene.Headline.text != head) return; bool again = scene.Headline.text == head && quiet > 0; Say(head, why); if (again) return;
            if (what is Mishap.Spill or Mishap.Drip or Mishap.SandThrough or Mishap.Mixed or Mishap.Vanish or Mishap.Scum) { if (Audible) AmbientAudio.Instance?.Splash(); Burst(new Vector2(X(at), Top + 20), 6, Clear, 150); return; }
            if (what is Mishap.Burnt or Mishap.Backward or Mishap.Pool) { shake = 0.5f; jump = 0.7f; Clink(0.5f); Burst(new Vector2(X(at), Top + 150), what == Mishap.Pool ? 8 : 14, what == Mishap.Pool ? new Color32(206, 226, 120, 230) : what == Mishap.Burnt ? new Color32(70, 62, 70, 255) : Spark, 240); return; }
            shake = 1; jump = 0.7f; warmFor = 0; if (Audible) { AmbientAudio.Instance?.Splash(); AmbientAudio.Instance?.Clink(0.5f); }
            Burst(new Vector2(X(at), Foot(at) + Height(Table.places[at].vessel)), 26, what == Mishap.Pop ? Color.white : new Color32(252, 250, 244, 255), 420, what == Mishap.Pop ? GlassArt.Cube : null);
        }
        private void Burst(Vector2 at, int count, Color color, float power, Sprite sprite = null)
        {
            foreach (var one in specks) { if (count == 0) return; if (one.Life > 0) continue; count--; one.Light = false; one.Life = Random.Range(0.6f, 1.1f); one.At = at; one.Speed = new Vector2(Random.Range(-0.7f, 0.7f), Random.Range(0.4f, 1)) * power; one.Art.sprite = sprite != null ? sprite : WorkshopTable.Round; one.Art.color = color; one.Art.rectTransform.sizeDelta = Vector2.one * Random.Range(12, 26); one.Art.transform.SetAsLastSibling(); }
        }
        private void Fly(float dt)
        {
            foreach (var one in specks) { one.Life -= dt; one.Art.enabled = one.Life > 0 && !Juice.Calm; if (one.Life <= 0) continue; one.Speed += one.Light ? new Vector2(30 * Mathf.Sin(one.Life * 4) * dt, 0) : new Vector2(0, -620 * dt); one.At += one.Speed * dt; if (one.At.y < Top - 20) { one.At.y = Top - 20; one.Speed = Vector2.zero; } one.Art.rectTransform.anchoredPosition = one.At; }
        }

        /// <summary>Pieces that are all on the table are pale on the shelf.</summary>
        private void Counts()
        {
            if (carrying) return; // a tile that is hidden under the finger would drop what it carries
            string now = Page + "" + active; foreach (var one in Shelf) now += Table.Left(one) + (Lab.Has(one) ? "" : "?"); foreach (var one in Bottles) now += Lab.Has(one) ? Many(one) + "," : "?"; foreach (int grade in Lab.grades) now += grade; if (now == offered) return; offered = now; trayWide = 0;
            // By a recipe only what it needs lies on the tray; the rest is one tap away.
            foreach (var one in Bottles)
            {
                var tile = tiles[one.ToString()]; bool has = Lab.Has(one); int price = GlassLab.Price(one); tile.gameObject.SetActive(Page == 0 ? System.Array.IndexOf(GlassLab.Stuffs(active), one) >= 0 : has && Page == (GlassTable.From(one) == Recipe.None ? 2 : 3)); tile.Find("სურათი").GetComponent<Image>().color = has ? Color.white : new Color(1, 1, 1, 0.25f);
                tile.Find("სახელი").GetComponent<TMP_Text>().text = GlassGuide.Name(one) + (has ? Many(one) > 0 ? " ×" + Many(one) : "" : price > 0 ? ": " + price : ""); tile.GetComponent<Image>().color = has ? UiTokens.Paper : UiTokens.LightSage;
            }
            foreach (var one in Shelf) tiles[one.ToString()].gameObject.SetActive(Page == 1 || Page == 0 && System.Array.IndexOf(GlassLab.Needs(active), one) >= 0);
            tiles["More"].Find("სახელი").GetComponent<TMP_Text>().text = Page == 0 ? "ჭურჭელი" : Page == 1 ? "მასალები" : NextPage == 3 ? "ნაკეთები" : Table.recipe == Recipe.None ? "ჭურჭელი" : "რეცეპტი";
            foreach (var one in Shelf) { int left = Table.Left(one); var tile = tiles[one.ToString()]; tile.GetComponentInChildren<CanvasGroup>(); tile.Find("სურათი").GetComponent<Image>().color = left > 0 ? Color.white : new Color(1, 1, 1, 0.25f); tile.Find("სახელი").GetComponent<TMP_Text>().text = Lab.Has(one) ? GlassGuide.Name(one) + new string('+', one == Piece.Filter ? Lab.Grade(GlassLab.Upgrade.Filter) : one == Piece.Burner ? Lab.Grade(GlassLab.Upgrade.Burner) : one == Piece.Cooler ? Lab.Grade(GlassLab.Upgrade.Cooler) : one == Piece.Battery ? Lab.Grade(GlassLab.Upgrade.Battery) : 0) + (left > 1 ? " ×" + left : "") : one == Piece.Battery ? GlassGuide.Name(one) : GlassGuide.Name(one) + ": " + GlassLab.Price(one); tile.GetComponent<Image>().color = Lab.Has(one) ? UiTokens.Paper : UiTokens.LightSage; }
        }

        /// <summary>Finished things of a kind on the shelf, the opened one with them; 0 for what never runs out.</summary>
        private static int Many(Stuff one) { var kind = GlassTable.From(one); return kind == Recipe.None ? 0 : Lab.stock[(int)kind] + (Lab.open[(int)kind] > 0 ? 1 : 0); }
        /// <summary>Seconds nothing new was done. A well-known recipe is left alone for longer before the guide speaks.</summary>
        private float idle, serve, lost; private string stage; private bool finished;
        private static float Patience(Recipe recipe) => Lab.Level(recipe) switch { >= 3 => 15, 2 => 7, _ => 0 };

        /// <summary>The book, the catalogue or a card lies over the table.</summary>
        private bool Covered() { var own = scene.Window.transform; for (int i = own.GetSiblingIndex() + 1; i < own.parent.childCount; i++) if (own.parent.GetChild(i).GetComponent<LabWindow>() != null) return true; return false; }

        private void Advise(float dt)
        {
            quiet -= dt; foreach (var v in views) v.Ghost.enabled = false; if (Covered()) { guide.Say(null); told = null; return; } if (Table.recipe == Recipe.None) { active = Recipe.None; guide.Say(null); if (quiet <= 0 && scene.Headline.text != "თავისუფალი ცდა") { scene.Headline.text = "თავისუფალი ცდა"; scene.Detail.text = "ჭურჭელს შეეხე და ლინზა გაჩვენებს, რა არის შიგნით."; } return; }
            var tip = GlassGuide.Next(Table); active = tip.Of; if (quiet <= 0) { scene.Headline.text = active == Table.recipe ? GlassGuide.Name(active) : GlassGuide.Name(active) + " → " + GlassGuide.Name(Table.recipe); scene.Detail.text = GlassGuide.About(active); }
            idle += dt; if (tip.Words != stage || carrying) { stage = tip.Words; idle = 0; } bool alone = idle < Patience(active) && tip.Act != GlassGuide.Act.Buy; if (carrying) finished = false;
            bool anew = tip.Act is GlassGuide.Act.Put or GlassGuide.Act.Pour or GlassGuide.Act.Buy or GlassGuide.Act.Empty or GlassGuide.Act.Clear or GlassGuide.Act.Flame;
            // Someone waits for what is already on the shelf: that comes before making more, also while the old flame still burns.
            bool busy = false; foreach (var p in Table.places) busy |= p.flame > 0 || p.gas > 1 || p.light > 1 || p.oxy > 1 || p.coat > 0 || p.paper > 0 || !p.funnel.Empty || !p.mix.Empty && p.mix.sand < 1 && p.mix.salt < 20; serve = Lab.CanServe ? serve + dt : 0; scene.Back.GetComponent<Image>().color = Lab.CanServe ? UiTokens.Gold : UiTokens.Paper;
            foreach (var v in views) v.Take.GetComponent<Image>().color = UiTokens.Paper; if (tip.Act == GlassGuide.Act.Take) views[tip.To].Take.GetComponent<Image>().color = UiTokens.Gold; for (int i = 0; i < joins.Length; i++) if (!Table.tubes[i]) joins[i].GetComponent<Image>().color = tip.Act == GlassGuide.Act.Join && tip.To == i ? UiTokens.Gold : UiTokens.Paper;
            if (carrying && tip.Act == GlassGuide.Act.Take) tip = new GlassGuide.Tip("მზადაა! ახლა დადგი.");
            // A bottle on another page of the tray is brought to the front after a while.
            string need = tip.Act == GlassGuide.Act.Put && tip.From < 0 ? tip.Piece.ToString() : tip.Act is GlassGuide.Act.Pour or GlassGuide.Act.Hang ? tip.Stuff.ToString() : null; lost = need != null && page != 0 && !carrying && !tiles[need].gameObject.activeSelf ? lost + dt : 0; if (lost > 4) { page = 0; lost = 0; Counts(); }
            // In the middle of other work the visitor is named for a moment; then the way out stays golden and the recipe goes on.
            if (Lab.CanServe && anew && (finished || !busy || serve < 4 || Lab.Learning)) tip = new GlassGuide.Tip("მზადაა! " + GlassRoom.Who(Lab.Waiting) + " გელოდება. ← დააჭირე და მიუტანე.");
            else if (Lab.Starting && Lab.Served > 0 && anew) tip = new GlassGuide.Tip("წყალი უკვე გავყიდეთ! ← დააჭირე: კატალოგში ქილა გელოდება.");
            // What was made is made: nobody is sent to begin it again before they touch something themselves.
            else if (finished && anew) tip = new GlassGuide.Tip("თაროზეა! კიდევ გააკეთე, წიგნში სხვა აირჩიე, ან ← დააჭირე.");
            else if (alone) { guide.Say(null); told = null; return; }
            if (tip.Act == GlassGuide.Act.Buy && (tip.Piece == Piece.None ? GlassLab.Price(tip.Stuff) : GlassLab.Price(tip.Piece)) is int costs && costs > Data.chemCoins) tip = new GlassGuide.Tip((tip.Piece == Piece.None ? GlassGuide.Name(tip.Stuff) : GlassGuide.Name(tip.Piece)) + " გვჭირდება: კიდევ " + (costs - Data.chemCoins) + " ქიმქოინი. წიგნში სხვა აირჩიე და გაყიდე!");
            if (tip.Act == GlassGuide.Act.Put && !(carrying && piece != tip.Piece))
            {
                var ghost = views[tip.To].Ghost; var size = (Vector2)GlassArt.Size(tip.Piece) * S; ghost.enabled = true; ghost.sprite = GlassArt.Sprite(tip.Piece); ghost.rectTransform.sizeDelta = size; ghost.rectTransform.anchoredPosition = new Vector2(X(tip.To), (tip.Piece is Piece.Burner or Piece.Filter or Piece.Clips ? Top : Foot(tip.To)) + size.y / 2); ghost.color = new Color(1, 1, 1, 0.34f + (Juice.Calm ? 0 : 0.14f * Mathf.Sin(Time.unscaledTime * 4)));
            }
            if (quiet > 0) { guide.Say(null); told = null; return; }
            // A sentence has to hold for a moment, so it does not flicker while something is poured.
            if (tip.Words != wanted) { wanted = tip.Words; wantedFor = 0; } wantedFor += dt; if (told != null && wantedFor < 0.3f) return; if (told != tip.Words && tip.Act != GlassGuide.Act.Buy && !carrying) Show(tip.From, tip.To); told = tip.Words; RectTransform a = null, b = null;
            switch (tip.Act)
            {
                case GlassGuide.Act.Put: a = tip.From >= 0 ? Pad(tip.Piece, tip.From) : Way(tip.Piece.ToString()); b = views[tip.To].Spot; break;
                case GlassGuide.Act.Pour: a = Way(tip.Stuff.ToString()); b = Table.places[tip.To].filter ? views[tip.To].FilterPad : views[tip.To].VesselPad; break;
                case GlassGuide.Act.Hang: a = Way(tip.Stuff.ToString()); b = views[tip.To].ClipPad; break; case GlassGuide.Act.Swap: a = views[tip.To].ClipPad; break;
                case GlassGuide.Act.Decant: a = views[tip.From].VesselPad; b = views[tip.To].VesselPad; break;
                case GlassGuide.Act.Join: a = (RectTransform)joins[tip.To].transform; break; case GlassGuide.Act.Flame: a = views[tip.To].Slider; break;
                case GlassGuide.Act.Take: a = (RectTransform)views[tip.To].Take.transform; break; case GlassGuide.Act.Empty: a = views[tip.To].VesselPad; b = sink; break; case GlassGuide.Act.Clear: a = Pad(tip.Piece, tip.To); b = Tile(tip.Piece.ToString()); break;
                case GlassGuide.Act.Buy: a = Way(tip.Piece == Piece.None ? tip.Stuff.ToString() : tip.Piece.ToString()); break;
            }
            if (a == tiles["More"]) b = null; guide.Say(tip.Words, carrying ? null : a, carrying ? null : b);
        }
    }
}
