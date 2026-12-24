using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// The close-up side view of the connected lab's two benches: the funnel stand and the crystallizing dishes. It only
    /// shows and changes <see cref="SaltLab"/>; time runs in <see cref="SaltLabRoom"/>, so closing the view stops nothing.
    /// Parts are dragged to their place, or tapped for the same result.
    /// </summary>
    public sealed class SaltBench : MonoBehaviour
    {
        public static SaltBench Current { get; private set; }
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;

        // Board space: 1000 × 440, origin in the middle; the board scales to fit the stage.
        private static readonly Vector2 Board = new Vector2(1000, 440);
        private const float Table = -185, SnapDistance = 130;
        public static readonly Vector2 FunnelAt = new Vector2(-120, 100), StandAt = new Vector2(-120, -105);
        private static readonly Vector2 StemTip = new Vector2(-120, 8), JarAt = new Vector2(380, Table);
        public static readonly Vector2[] Spots = { new Vector2(-250, Table + 50), new Vector2(70, Table + 50) };
        private static readonly Vector2 FanAt = new Vector2(243, Table + 75);
        public static readonly Vector2 TankAt = new Vector2(-305, 192);
        private const float DishHeight = 110, LevelHeight = 100;
        private static readonly Vector2[] TubePath = { StemTip + new Vector2(0, 12), new Vector2(-100, -30), new Vector2(-20, -62), new Vector2(180, -90), new Vector2(330, -112) };
        private static readonly Color32 Wall = new Color32(205, 230, 226, 255), Grain = new Color32(122, 82, 40, 255);

        internal static readonly Color Clear = new Color32(150, 206, 222, 215), Cloudy = new Color32(190, 164, 116, 235), Sand = new Color32(214, 178, 112, 255),
            Paper = new Color32(248, 240, 220, 255), Salt = new Color32(250, 252, 255, 255), Hint = new Color(1, 1, 1, 0.3f);

        private BenchScene scene;
        private RectTransform board;
        private bool filter;

        // Funnel stand.
        private Image paper, funnelLiquid, funnelSand, beakerLiquid, beakerSand, drop, ripple;
        private readonly Image[] tubeDrops = new Image[3], funnelGrains = new Image[9];
        private float landed = 9;
        private RectTransform sheet;
        private RectTransform beaker, tube, endDish;
        private Image endLiquid, tankLiquid, tankSlot, tankStream;
        private RectTransform tank;
        private TMP_Text tankHint;
        private TMP_Text jarLabel;
        private float shownTank;
        private Graphic paperSlot, beakerSlot;
        // Dishes.
        private sealed class DishView { public SaltDish Dish; public RectTransform Root; public Image Liquid, Sand, Mark; public readonly Image[] Vapour = new Image[5]; public readonly List<Image> Cubes = new List<Image>(); public TMP_Text Note; public float Level; }
        private readonly DishView[] dishes = new DishView[2];
        private readonly Image[] spotSlots = new Image[2];
        private Image jarSalt, fanSlot;
        private RectTransform fan, blades;
        private readonly Image[] air = new Image[4];
        private RectTransform jar;
        // Shared.
        private RectTransform puddle;
        private Image pourGlass, stream;
        private RectTransform target; // where the guided step goes
        private float saidAt = -9;
        private Guide guide;
        private float pourT = 1, shownFunnel, shownBeaker, dropT, idle, takeArmedUntil;
        private Vector2 pourAt;
        private bool wasDripping, wasSpilling;
        private float sparkled = -1;
        private string hinted = "", lifted;
        private readonly Image[] halos = new Image[2];
        private Image warning, done, arrow;
        private readonly Image[] ready = new Image[2];
        private readonly Dictionary<string, RectTransform> tiles = new Dictionary<string, RectTransform>();

        public bool FilterView => filter;
        public RectTransform BoardRect => board;
        public string Headline => scene.Headline.text;
        public string Instruction => guide.Words != "" ? guide.Words : scene.Detail.text;
        public RectTransform Tile(string id) => tiles.TryGetValue(id, out var tile) ? tile : null;
        public RectTransform BeakerRect => beaker;

        public static SaltBench Open(bool filterBench)
        {
            if (Current != null) return Current;
            var scene = BenchScene.Open(filterBench ? "საფილტრავი მაგიდა" : "კრისტალების მაგიდა", null);
            var bench = scene.Window.gameObject.AddComponent<SaltBench>();
            bench.scene = scene; bench.filter = filterBench;
            if (!filterBench) Lab.nightSalt = 0; // last night's result has been looked at
            Current = bench;
            scene.Window.Closed += () => { if (Current == bench) Current = null; GameSaveManager.Instance.Commit(); };
            bench.Build();
            bench.board.localScale = Vector3.zero; // laid out on its first Update
            return bench;
        }
        public void Close() => scene.Window.Close();

        // ------------------------------------------------------------ layout

        private void Build()
        {
            board = (RectTransform)LabUI.Object(scene.Stage, "დაფა").transform;
            board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = Board;
            Box("მაგიდის წინა მხარე", new Vector2(0, Table - 45), new Vector2(2600, 90), new Color32(150, 112, 74, 255));
            Box("მაგიდა", new Vector2(0, Table - 7), new Vector2(2600, 14), new Color32(214, 166, 108, 255));
            Box("მაგიდის კიდე", new Vector2(0, Table - 2), new Vector2(2600, 4), UiTokens.Paper);
            Box("მაგიდის ჩრდილი", new Vector2(0, Table - 17), new Vector2(2600, 6), new Color32(108, 68, 51, 255));
            for (int i = 0; i < 2; i++) halos[i] = Box("სად დაიდოს", Vector2.zero, Vector2.one * 270, Color.clear, DecorArt.Soft());
            // The tabletop runs where the stage's caption normally sits: the caption goes to the top corner.
            var caption = scene.Stage.GetComponentInChildren<TMP_Text>().rectTransform;
            caption.anchorMin = caption.anchorMax = caption.pivot = new Vector2(0, 1); caption.anchoredPosition = new Vector2(16, -10);
            scene.Stage.gameObject.AddComponent<RectMask2D>(); // the tabletop runs past both edges
            scene.Tool("მინიშნება", Help, false);
            if (!filter && Lab.sawCrystals && Lab.school.visited) scene.Tool("მოდელი", () => LabSchool.Model(Kits.Molecules), false);
            if (filter) BuildFunnel(); else BuildDishes();

            puddle = Box("დაღვრილი", new Vector2(filter ? 40 : -90, Table + 4), new Vector2(120, 20), Clear, ReactionWorkbench.Disc).rectTransform;
            Tap(puddle, () => { if (Lab.Wipe()) Done("მაგიდა სუფთაა", ""); }, new Vector2(60, 110));
            warning = Badge(board, false); done = Badge(board, true); // a spill, and water worth carrying

            arrow = Box("აქ", Vector2.zero, new Vector2(45, 48), Color.white, FirstProject.ArrowSprite);
            guide = ChemistryGame.Guide.Under(scene);
            stream = Box("ნაკადი", Vector2.zero, new Vector2(10, 90), Clear);
            pourGlass = Box("გადასხმა", Vector2.zero, new Vector2(80, 96), Color.white, BenchArt.Beaker);
            stream.enabled = pourGlass.enabled = false;
            for (int i = 0; i < 2 && !filter; i++) ready[i] = Badge(dishes[i].Root, true);
            shownFunnel = Lab.funnel.water; shownBeaker = Lab.beaker.water; shownTank = Lab.held.water;
            foreach (var view in dishes) if (view != null) view.Level = view.Dish.mix.water;
            wasDripping = Lab.Dripping;
            Tray(); Paint();
        }

        private void BuildFunnel()
        {
            Color steel = RoomArt.Steel, ink = RoomArt.Ink;
            Box("შტატივი", new Vector2(-250, -30), new Vector2(12, 310), steel);
            Box("შტატივის ფეხი", new Vector2(-235, Table + 7), new Vector2(110, 14), ink);
            Box("სამაგრი", new Vector2(-215, 112), new Vector2(80, 10), steel);

            paperSlot = Box("ფილტრის ადგილი", FunnelAt, new Vector2(150, 100), Hint, Cone);
            paper = Box("ფილტრი", FunnelAt, new Vector2(158, 106), Paper, Cone);
            if (Lab.school.pleated) for (int i = -2; i <= 2; i++) Segment(paper.rectTransform, new Vector2(i * 25, 46), new Vector2(i * 6, -30), 3, new Color32(176, 158, 124, 255));
            funnelLiquid = Cup("სითხე ძაბრში", Clear);
            funnelSand = Cup("ქვიშა ფილტრზე", Sand);
            for (int i = 0; i < funnelGrains.Length; i++) funnelGrains[i] = Box("ქვიშის მარცვალი", FunnelAt, Vector2.one * 6, Grain);
            Box("ძაბრი", FunnelAt + new Vector2(0, -20), new Vector2(190, 156), Color.white, FunnelGlass);
            Tap(paper.rectTransform, () => { bool sand = Lab.paperSand > 0.5f; if (Lab.TakePaper()) Done(sand ? "ქვიშა გადაიყარა" : "", sand ? "სუფთა ფილტრი ისევ სწრაფად ატარებს." : ""); });

            beakerSlot = Box("ჭიქის ადგილი", StandAt, new Vector2(118, 145), Hint, BenchArt.Beaker);
            beaker = (RectTransform)LabUI.Object(board, "ჭიქა").transform;
            beaker.anchorMin = beaker.anchorMax = new Vector2(0.5f, 0.5f); beaker.anchoredPosition = StandAt; beaker.sizeDelta = new Vector2(125, 150);
            beakerLiquid = Level(beaker, new Vector2(0, -67), 109, Clear);
            beakerSand = Level(beaker, new Vector2(0, -67), 109, Sand);
            Glass(beaker, 125, 150, true);
            Tap(beaker, TakeBeaker);
            BenchDrag.On(beaker.gameObject, BenchArt.Beaker, Color.white, (RectTransform)LabUI.Root, e => Drop("beaker", At(e))).Lift(up => lifted = up ? "beaker" : null);

            // The header tank: above the funnel's rim, so it empties by itself.
            tankSlot = Box("ავზის ადგილი", TankAt, new Vector2(230, 50), Hint);
            tankHint = Label("ავზის ადგილი: ერთი\nშევსება, სამი ულუფა", TankAt, 18, board); tankHint.color = UiTokens.Ink; tankHint.rectTransform.sizeDelta = new Vector2(226, 50);
            tank = (RectTransform)LabUI.Object(board, "ავზი").transform;
            tank.anchorMin = tank.anchorMax = new Vector2(0.5f, 0.5f); tank.anchoredPosition = TankAt; tank.sizeDelta = new Vector2(230, 50);
            ReactionWorkbench.Rect(tank, "საყრდენი", new Vector2(55, -47), new Vector2(12, 44), steel);
            Segment(tank, new Vector2(112, -16), new Vector2(178, -16), 14, Wall); Segment(tank, new Vector2(178, -14), new Vector2(178, -26), 14, Wall);
            ReactionWorkbench.Rect(tank, "ონკანი", new Vector2(142, -4), new Vector2(26, 8), RoomArt.Brass); ReactionWorkbench.Rect(tank, "ონკანი", new Vector2(142, -14), new Vector2(10, 18), RoomArt.Brass);
            tankLiquid = Level(tank, new Vector2(0, -22), 218, Cloudy);
            Glass(tank, 230, 50, false);
            Tap(tank, () =>
            {
                if (Lab.TakeTank()) Done("ავზი უჯრაშია", "");
                else Say("ავზში " + Mathf.CeilToInt(Lab.held.water / SaltLab.Portion.water - 0.01f) + " ულუფაა", "შემდეგი მაშინ ჩამოვა, როცა ქვემოთ ადგილი იქნება.");
            }, new Vector2(0, 30));
            tankStream = Box("ნაკადი ავზიდან", new Vector2(TankAt.x + 178, 130), new Vector2(9, 66), Cloudy);

            // The gravity tube: down from the stem to the lower dish on the other bench.
            tube = (RectTransform)LabUI.Object(board, "მილი").transform;
            tube.anchorMin = tube.anchorMax = new Vector2(0.5f, 0.5f);
            for (int i = 0; i + 1 < TubePath.Length; i++) Segment(tube, TubePath[i], TubePath[i + 1], 20, Wall);
            for (int i = 0; i + 1 < TubePath.Length; i++) Segment(tube, TubePath[i], TubePath[i + 1], 12, new Color32(44, 78, 82, 255)); // hollow: the drops show inside
            for (int i = 0; i < tubeDrops.Length; i++) tubeDrops[i] = ReactionWorkbench.Rect(tube, "წვეთი მილში", TubePath[0], new Vector2(16, 12), Clear, ReactionWorkbench.Disc);
            endDish = (RectTransform)LabUI.Object(tube, "ჯამი მილის ბოლოში").transform; endDish.anchoredPosition = new Vector2(350, Table + 25);
            endLiquid = Level(endDish, new Vector2(0, -22), 100, Clear);
            Glass(endDish, 108, 50, false);
            Tap(tube, () => { if (Lab.TakeTube()) Done("მილი მოხსნილია", ""); });
            var grip = ReactionWorkbench.Rect(tube, "მილის სახელური", new Vector2(80, -70), new Vector2(260, 70), new Color(1, 1, 1, 0.004f)); grip.raycastTarget = true;

            drop = Box("წვეთი", StemTip, new Vector2(14, 20), Clear, ReactionWorkbench.Disc);
            ripple = Box("ტალღა", StandAt, new Vector2(20, 4), Color.white, ReactionWorkbench.Disc);
            Sheet(new Vector2(310, 78), new Vector2(300, 250));
        }

        private void BuildDishes()
        {
            if (Lab.school.warm) Box("თბილი ფირფიტა", (Spots[0] + Spots[1]) / 2 + new Vector2(0, -52), new Vector2(560, 14), new Color32(224, 133, 102, 255));
            for (int i = 0; i < 2; i++)
            {
                spotSlots[i] = Box("ჯამის ადგილი", Spots[i] + new Vector2(0, -44), new Vector2(170, 10), Hint);
                var view = dishes[i] = new DishView { Dish = i == 0 ? Lab.narrow : Lab.wide };
                var dish = view.Dish;
                float width = dish.wide ? 198 : 140; // twice the area is 1.41 times the width
                view.Root = (RectTransform)LabUI.Object(board, dish.wide ? "განიერი ჯამი" : "ვიწრო ჯამი").transform;
                view.Root.anchorMin = view.Root.anchorMax = new Vector2(0.5f, 0.5f); view.Root.sizeDelta = new Vector2(width, DishHeight);
                view.Liquid = Level(view.Root, new Vector2(0, 6 - DishHeight / 2), width - 12, Clear);
                view.Sand = Level(view.Root, new Vector2(0, 6 - DishHeight / 2), width - 12, Sand);
                var random = new System.Random(dish.wide ? 5 : 3);
                view.Mark = ReactionWorkbench.Rect(view.Root, "სად იყო წყალი", Vector2.zero, new Vector2(26, 4), UiTokens.Gold);
                for (int n = 0; n < view.Vapour.Length; n++) view.Vapour[n] = ReactionWorkbench.Rect(view.Root, "ორთქლი", Vector2.zero, new Vector2(22, 26), Color.clear, Wisp);
                for (int n = 0; n < 26; n++)
                {
                    int row = n / (dish.wide ? 10 : 7);
                    float x = (float)(random.NextDouble() - 0.5) * (width - 34 - row * 14);
                    var cube = ReactionWorkbench.Rect(view.Root, "კრისტალი", new Vector2(x, 16 - DishHeight / 2 + row * 13), Vector2.one * (16 + n * 5 % 3 * 5), Color.white, Cube);
                    view.Cubes.Add(cube);
                }
                Glass(view.Root, width, DishHeight, false);
                view.Note = Label("", new Vector2(0, DishHeight / 2 + 34), 24, view.Root);
                Tap(view.Root, () => TapDish(dish));
            }
            fanSlot = Box("ვენტილატორის ადგილი", new Vector2(FanAt.x, Table + 6), new Vector2(80, 10), Hint);
            for (int i = 0; i < air.Length; i++) air[i] = Box("ჰაერი", Vector2.zero, new Vector2(46, 4), Color.clear);
            fan = (RectTransform)LabUI.Object(board, "ვენტილატორი").transform;
            fan.anchorMin = fan.anchorMax = new Vector2(0.5f, 0.5f); fan.anchoredPosition = FanAt; fan.sizeDelta = new Vector2(84, 150);
            ReactionWorkbench.Rect(fan, "ფეხი", new Vector2(0, -36), new Vector2(10, 76), RoomArt.Steel);
            ReactionWorkbench.Rect(fan, "ძირი", new Vector2(0, -70), new Vector2(64, 10), RoomArt.Brass);
            ReactionWorkbench.Rect(fan, "ბადე", new Vector2(0, 30), Vector2.one * 84, RoomArt.Brass, ReactionWorkbench.Disc);
            ReactionWorkbench.Rect(fan, "ბადე", new Vector2(0, 30), Vector2.one * 70, new Color32(48, 78, 80, 255), ReactionWorkbench.Disc);
            blades = (RectTransform)LabUI.Object(fan, "ფრთები").transform; blades.anchoredPosition = new Vector2(0, 30);
            for (int i = 0; i < 3; i++)
            {
                float a = i * Mathf.PI * 2 / 3;
                Segment(blades, Vector2.zero, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 27, 15, RoomArt.PaleSteel);
            }
            ReactionWorkbench.Rect(fan, "ღერძი", new Vector2(0, 30), Vector2.one * 14, RoomArt.Brass, ReactionWorkbench.Disc);
            Tap(fan, () => { if (Lab.TakeFan()) Done("ვენტილატორი უჯრაშია", ""); });
            jar = (RectTransform)LabUI.Object(board, "მარილის ქილა").transform;
            jar.anchorMin = jar.anchorMax = new Vector2(0.5f, 0.5f); jar.anchoredPosition = JarAt + new Vector2(0, 75);
            jarSalt = Level(jar, new Vector2(0, -68), 109, Salt);
            Glass(jar, 125, 150, false);
            jarLabel = Label("", new Vector2(0, 96), 24, jar);
            Tap(jar, Pack);
            Sheet(new Vector2(-90, 126), new Vector2(330, 160));
            var chip = scene.Chip("დრო აჩქარებულია", "ნამდვილ ლაბორატორიაში წყალი ოთახის ტემპერატურაზე დღეების განმავლობაში ორთქლდება. აქ იგივე წამებში ხდება.");
            chip.GetComponent<Image>().color = UiTokens.Worktop;
        }

        /// <summary>What lies in the tray: only the parts that are not already standing on the bench.</summary>
        private void Tray()
        {
            Ui.Clear(scene.Tray); tiles.Clear(); lifted = null;
            Ui.Clear(sheet);
            if (filter) Drawing(sheet, Lab.planPinned, 0.62f, true); else DishDrawing(sheet);
            if (filter)
            {
                if (!Lab.paper) Tile("paper", Lab.school.pleated ? "ნაოჭიანი ფილტრი" : "ფილტრი", Cone, Paper, () => Drop("paper", FunnelAt));
                if (Lab.beakerPlace != SaltLab.Place.Stand)
                    Tile("beaker", Lab.beaker.Empty ? "ჭიქა" : "სავსე ჭიქა", BenchArt.Beaker, Color.white, () => { if (Lab.tube || !Lab.beaker.Empty && Lab.beakerPlace == SaltLab.Place.Tray) TakeBeaker(); else Drop("beaker", StandAt); });
                Tile("sample", Lab.school.rocks > 0 ? "ქვამარილი ×" + Lab.school.rocks : "ნიმუში", LabFixtures.Flask(true, Cloudy), Color.white, () => Drop("sample", Lab.tank ? TankAt : FunnelAt));
                if (Lab.tankPinned && !Lab.tank) Tile("tank", "ავზი", TankIcon, Color.white, () => Drop("tank", TankAt));
                if (Lab.planPinned && !Lab.tube) Tile("tube", "მილი", TubeCoil, Color.white, () => Drop("tube", StandAt));
            }
            else
            {
                foreach (var dish in new[] { Lab.narrow, Lab.wide })
                {
                    var pick = dish;
                    if (dish.spot < 0) Tile(dish.wide ? "wide" : "narrow", dish.wide ? "განიერი ჯამი" : "ვიწრო ჯამი", dish.wide ? WideIcon : NarrowIcon, Color.white,
                        () => Drop(pick.wide ? "wide" : "narrow", Spots[Lab.At(0) == null ? 0 : 1]));
                }
                if (Lab.beakerPlace == SaltLab.Place.Hand)
                    Tile("beaker", Lab.beaker.Empty ? "ცარიელი ჭიქა" : "სავსე ჭიქა", BenchArt.Beaker, Lab.beaker.Empty ? Color.white : Color.Lerp(Color.white, LiquidColor(Lab.beaker), 0.6f), PourAnywhere);
                if (Lab.fanPinned && !Lab.fan) Tile("fan", "ვენტილატორი", FanIcon, Color.white, () => Drop("fan", FanAt));
            }
        }

        private void Tile(string id, string name, Sprite sprite, Color color, Action tap) =>
            tiles[id] = Tile(scene, name, sprite, color, tap, e => Drop(id, At(e)), up => lifted = up ? id : null);

        /// <summary>One part in a bench's tray: drag it to its place, or tap it for the same result.</summary>
        internal static RectTransform Tile(BenchScene scene, string name, Sprite sprite, Color color, Action tap, Action<PointerEventData> drop, Action<bool> lift)
        {
            var tile = LabUI.Button(scene.Tray, "", tap, 100);
            LabUI.Size(tile.gameObject, 112, 178, 0);
            tile.GetComponent<Image>().color = LabUI.Paper;
            var art = ReactionWorkbench.Rect(tile.transform, "სურათი", new Vector2(0, 20), new Vector2(62, 58), color == Paper ? new Color32(214, 200, 168, 255) : color, sprite);
            art.preserveAspect = true;
            var text = tile.GetComponentInChildren<TMP_Text>();
            text.text = name; text.color = LabUI.Ink; text.fontStyle = FontStyles.Bold; text.textWrappingMode = TextWrappingModes.NoWrap;
            text.enableAutoSizing = true; text.fontSizeMin = UiTokens.Minimum; text.fontSizeMax = UiTokens.Label;
            text.overflowMode = TextOverflowModes.Ellipsis;
            text.alignment = TextAlignmentOptions.Bottom; text.rectTransform.offsetMin = new Vector2(4, 9); text.rectTransform.offsetMax = new Vector2(-4, -70);
            BenchDrag.On(tile.gameObject, sprite, color, (RectTransform)LabUI.Root, drop).Lift(lift);
            return (RectTransform)tile.transform;
        }

        // ------------------------------------------------------------ actions

        private Vector2 At(PointerEventData e) =>
            RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var local) ? local : Vector2.one * 9999;

        /// <summary>A part let go at a board point: it snaps to the place it fits, or goes back with a word when it missed.</summary>
        public void Drop(string part, Vector2 at)
        {
            idle = 0;
            bool funnel = filter && Vector2.Distance(at, FunnelAt) < SnapDistance, stand = filter && Vector2.Distance(at, StandAt) < SnapDistance;
            bool top = filter && Vector2.Distance(at, TankAt) < SnapDistance;
            // The two places are close together: the nearer one wins.
            if (funnel && stand) { if (Vector2.Distance(at, FunnelAt) <= Vector2.Distance(at, StandAt)) stand = false; else funnel = false; }
            switch (part)
            {
                case "paper" when funnel: if (Lab.PlacePaper()) Seated(paper.transform, 0.7f); return;
                case "beaker" when stand && Lab.beakerPlace != SaltLab.Place.Stand:
                    if (Lab.PlaceBeaker()) Seated(beaker, 1);
                    else Say("აქ უკვე მილია", "ჭიქის დასადგმელად მილი მოხსენი.");
                    return;
                case "beaker" when funnel:
                    if (Lab.beaker.Empty) return;
                    var back = LiquidColor(Lab.beaker);
                    if (Lab.PourBack()) { Pour(FunnelAt, back); Done("", ""); } else Say("ძაბრი ჯერ სავსეა", "დაელოდე, სანამ ჩაიწვეთება.");
                    return;
                case "beaker" when filter && Lab.beakerPlace == SaltLab.Place.Stand:
                    if (!stand) TakeBeaker(); // pulled off its place
                    return;
                case "tank" when top || funnel:
                    if (Lab.PlaceTank()) { Seated(tank, 0.6f); Say("ავზი დადგა", "ერთხელ შეავსე: ულუფებს თვითონ გაუშვებს, როცა ქვემოთ ადგილია."); }
                    return;
                case "sample" when Lab.tank && (top || funnel):
                    if (Lab.FillTank()) { Pour(TankAt, Cloudy); Done("", ""); } else Say("ავზი სავსეა", "ჯერ დაელოდე, სანამ ულუფა ჩამოვა.");
                    return;
                case "sample" when funnel:
                    if (Lab.PourSample()) { Pour(FunnelAt, Cloudy); Done("", ""); } else Say("ძაბრი ჯერ სავსეა", "დაელოდე, სანამ ჩაიწვეთება.");
                    return;
                case "tube" when stand || funnel:
                    if (Lab.PlaceTube()) Done("მილი დადგა", Lab.At(0) != null ? "წყალი თვითონ ჩავა ქვემოთ, კრისტალების ჯამში." : "მილის ბოლოში ჯერ ჯამი არ დგას.");
                    return;
                case "fan" when !filter && Vector2.Distance(at, FanAt) < SnapDistance:
                    if (Lab.PlaceFan()) { Seated(fan, 0.6f); Say("ჰაერი მოძრაობს", "ნოტიო ჰაერი ჯამებს სცილდება და წყალი უფრო სწრაფად ორთქლდება."); }
                    return;
                case "wide":
                case "narrow":
                    int spot = Nearest(at);
                    if (spot < 0) break;
                    if (Lab.PlaceDish(part == "wide" ? Lab.wide : Lab.narrow, spot)) Seated(dishes[part == "wide" ? 1 : 0].Root, part == "wide" ? 0.8f : 1.15f);
                    else Say("აქ უკვე ჯამი დგას", "მეორე ადგილი სცადე.");
                    return;
                case "beaker" when !filter:
                    int under = Nearest(at);
                    if (under < 0 || Lab.At(under) == null) break;
                    PourInto(Lab.At(under));
                    return;
            }
            // A missed placement is not a result: nothing moved.
            AudioManager.Instance?.Hover();
            Say("ცოტა ახლოს მიიტანე", "");
        }

        private static int Nearest(Vector2 at)
        {
            int best = Vector2.Distance(at, Spots[0]) <= Vector2.Distance(at, Spots[1]) ? 0 : 1;
            return Vector2.Distance(at, Spots[best]) < SnapDistance + 30 ? best : -1;
        }

        /// <summary>The beaker leaves for the player's hands; a full one closes the view, so the next move is to carry it.</summary>
        public void TakeBeaker()
        {
            idle = 0;
            bool standing = Lab.beakerPlace == SaltLab.Place.Stand;
            if (standing && Lab.Dripping && !Lab.tube && Time.unscaledTime > takeArmedUntil)
            {
                takeArmedUntil = Time.unscaledTime + 3;
                Say("ჯერ კიდევ წვეთავს", "თუ ახლავე აიღებ, დანარჩენი მაგიდაზე დაიღვრება.");
                return;
            }
            if (!Lab.TakeBeaker()) return;
            Done("", "");
            if (!Lab.beaker.Empty) Close();
        }

        private void PourAnywhere()
        {
            SaltDish best = null;
            foreach (var dish in new[] { Lab.At(0), Lab.At(1) })
                if (dish != null && (best == null || dish.mix.water / dish.Area < best.mix.water / best.Area)) best = dish;
            if (best == null) { Say("ჯერ ჯამი დადგი", ""); return; }
            PourInto(best);
        }

        private void PourInto(SaltDish dish)
        {
            idle = 0;
            if (Lab.beaker.Empty) { Say("ჭიქა ცარიელია", "საფილტრავ მაგიდასთან შეავსე."); return; }
            var color = LiquidColor(Lab.beaker);
            if (!Lab.PourInto(dish)) { Say("ჯამი სავსეა", "დაელოდე, სანამ წყალი აორთქლდება."); return; }
            Pour(Spots[dish.spot] + new Vector2(0, 30), color);
            Done("", Lab.beaker.Empty ? "" : "მეტი აღარ ჩაეტია: დანარჩენი ჭიქაში დარჩა.");
        }

        /// <summary>Loose salt goes into jars for the shelf; the first jar asks for the shelf's place.</summary>
        public void Pack()
        {
            idle = 0;
            bool full = Lab.jars >= SaltLab.ShelfJars;
            int count = Lab.Pack();
            if (count < 1) { Say(full ? "თარო სავსეა" : "ჯერ ცოტაა", full ? "ჯერ თაროდან რამე გაყიდე." : "ერთ ქილას " + SaltLab.JarGrams + " გრამი მარილი სჭირდება."); return; }
            if (Audible) AmbientAudio.Instance?.Clink(1.2f);
            Done("+" + count + " ქილა", Lab.shelf == 0 ? "გადი ოთახში და თაროს ადგილი აირჩიე." : "ქილები თაროზე დგას.");
            Juice.Bounce(jar);
        }

        public void TapDish(SaltDish dish)
        {
            idle = 0;
            if (dish.mix.Empty) { if (Lab.TakeDish(dish)) Done("", ""); return; }
            if (!dish.Ready) { Say(dish.mix.Crystals > 0.05f ? "კრისტალები იზრდება" : "წყალი ორთქლდება", "როცა ჯამი გაშრება, მარილს აიღებ."); return; }
            bool sandy = dish.mix.sand > 0.01f;
            Lab.Collect(dish);
            if (!sandy) Juice.Fly(dishes[dish.wide ? 1 : 0].Root, jar, Salt);
            Done(sandy ? "მარილში ქვიშაა" : "", sandy ? "ნიმუშის ქილაში დაბრუნდა. ამჯერად ფილტრით სცადე." : Lab.FirstChoice ? "ნახაზების დაფაზე ორი ახალი იდეაა." : "");
        }

        /// <summary>After anything that moved: sound, tray, words and a save.</summary>
        private void Done(string head, string why)
        {
            idle = 0; hinted = "";
            AudioManager.Instance?.Click();
            Say(head, why);
            Tray(); Paint();
            GameSaveManager.Instance.Commit();
        }

        /// <summary>A part that settled in its place: glass on wood and a small bounce.</summary>
        private void Seated(Transform part, float pitch)
        {
            Done("", "");
            if (Audible) AmbientAudio.Instance?.Clink(pitch);
            Juice.Bounce(part);
        }

        private void Pour(Vector2 at, Color color)
        {
            pourAt = at + new Vector2(0, 40); pourT = 0; stream.color = color;
            if (Audible) AmbientAudio.Instance?.Splash();
        }

        // ------------------------------------------------------------ every frame

        private void Update()
        {
            var area = scene.Stage.rect;
            board.localScale = Vector3.one * Mathf.Min(area.width / Board.x, area.height / Board.y);
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            float ease = 1 - Mathf.Exp(-6 * dt);
            shownFunnel = Mathf.Lerp(shownFunnel, Lab.funnel.water, ease);
            shownBeaker = Mathf.Lerp(shownBeaker, Lab.beaker.water, ease);
            shownTank = Mathf.Lerp(shownTank, Lab.held.water, ease);
            foreach (var view in dishes) if (view != null) view.Level = Mathf.Lerp(view.Level, view.Dish.mix.water, ease);
            Pouring(dt);
            Paint();
            if (filter) Drip(dt);
            Events();
            idle += dt;
            Lead();
            Halos();
        }

        /// <summary>While a part is held, the places it fits light up.</summary>
        private void Halos()
        {
            Vector2? a = null, b = null;
            switch (lifted)
            {
                case "paper": a = FunnelAt; break;
                case "sample": a = Lab.tank ? TankAt : FunnelAt; break;
                case "tank": a = TankAt; break;
                case "tube": a = StandAt; break;
                case "beaker" when filter:
                    if (!Lab.tube) a = StandAt;
                    if (!Lab.beaker.Empty && Lab.funnel.Empty) b = FunnelAt;
                    break;
                case "beaker": if (Lab.At(0) != null) a = Spots[0]; if (Lab.At(1) != null) b = Spots[1]; break;
                case "fan": a = FanAt; break;
                case "narrow": case "wide": if (Lab.At(0) == null) a = Spots[0]; if (Lab.At(1) == null) b = Spots[1]; break;
            }
            bool here = lifted == null && target != null && target.parent == board;
            if (here) a = target.anchoredPosition;
            arrow.enabled = here && pourT >= 1;
            if (here) arrow.rectTransform.anchoredPosition = target.anchoredPosition + new Vector2(0, target.sizeDelta.y / 2 + 34 + (Juice.Calm ? 0 : 6 * Mathf.Sin(Time.unscaledTime * 5)));
            float glow = Juice.Calm ? 0.6f : 0.55f + 0.2f * Mathf.Sin(Time.unscaledTime * 6);
            for (int i = 0; i < 2; i++)
            {
                var at = i == 0 ? a : b;
                halos[i].enabled = at != null;
                if (at == null) continue;
                halos[i].rectTransform.anchoredPosition = at.Value;
                halos[i].color = new Color(UiTokens.Gold.r, UiTokens.Gold.g, UiTokens.Gold.b, glow);
            }
        }

        private void Pouring(float dt)
        {
            pourT = Mathf.Min(1, pourT + dt / 0.9f);
            bool on = pourT < 1;
            if (pourGlass.enabled != on) { pourGlass.enabled = stream.enabled = on; pourGlass.transform.SetAsLastSibling(); }
            if (!on) return;
            pourGlass.rectTransform.anchoredPosition = pourAt + new Vector2(62, 50);
            pourGlass.rectTransform.localRotation = Quaternion.Euler(0, 0, Juice.Calm ? 70 : Mathf.Lerp(0, 75, pourT * 4));
            stream.enabled = pourT > 0.2f;
            stream.rectTransform.anchoredPosition = pourAt + new Vector2(6, -10);
        }

        private void Drip(float dt)
        {
            bool on = Lab.Dripping && !Lab.tube;
            drop.enabled = on;
            landed += dt;
            ripple.enabled = landed < 0.35f && !Juice.Calm;
            ripple.rectTransform.sizeDelta = new Vector2(20 + landed * 200, 5);
            ripple.color = new Color(1, 1, 1, 0.8f * (1 - landed / 0.35f));
            for (int i = 0; i < tubeDrops.Length; i++)
            {
                tubeDrops[i].enabled = Lab.Dripping && Lab.tube;
                tubeDrops[i].color = Lab.paper ? Clear : Cloudy;
                tubeDrops[i].rectTransform.anchoredPosition = Along(Mathf.Repeat(Time.unscaledTime * 0.55f + i / 3f, 1));
            }
            if (!Lab.Dripping) return;
            dropT += dt / (Lab.paper ? 0.42f * (1 + Lab.paperSand / 40) : 0.16f);
            bool caught = Lab.beakerPlace == SaltLab.Place.Stand;
            float floor = caught && !Lab.tube ? StandAt.y - 67 + BeakerHeight(Lab.beaker.water) : Table;
            if (dropT >= 1)
            {
                dropT = 0;
                float full = Lab.tube ? (Lab.At(0)?.mix.water ?? 0) / SaltLab.DishDepth : Lab.beaker.water / SaltLab.BeakerCapacity;
                bool lost = SaltLabRoom.Spilling;
                var at = new Vector2(Lab.tube ? TubePath[TubePath.Length - 1].x : StemTip.x, Lab.tube ? Lab.At(0) != null && !lost ? Table + 12 : Table : lost && caught ? StandAt.y + 62 : floor);
                // Caught water rings and ripples; lost water slaps the wood and scatters.
                if (Audible) { if (lost) AmbientAudio.Instance?.Clink(0.35f); else AmbientAudio.Instance?.Drop(0.9f + 0.8f * full); } // the note rises as the glass fills
                if (!lost) { landed = 0; ripple.rectTransform.anchoredPosition = at; ripple.transform.SetAsLastSibling(); }
                else if (!Juice.Calm) UIFx.Burst(board, at, Lab.paper ? Clear : Cloudy, 4);
            }
            drop.color = Lab.paper ? Clear : Cloudy;
            drop.rectTransform.anchoredPosition = new Vector2(StemTip.x, Mathf.Lerp(StemTip.y, floor, dropT * dropT));
        }

        /// <summary>Words for what just happened, after it happened.</summary>
        private void Events()
        {
            bool dripping = Lab.Dripping, spilling = SaltLabRoom.Spilling;
            if (filter && spilling && wasSpilling) saidAt = Time.unscaledTime; // the teacher waits until the spill is over
            if (filter && spilling && !wasSpilling)
                Warn("დაიღვრა", Lab.tube ? "მილის ბოლოში ჯამი არ დგას ან სავსეა." : Lab.beakerPlace == SaltLab.Place.Stand ? "ჭიქა სავსეა. შეეხე გუბეს, რომ მოწმინდო." : "ძაბრის ქვეშ ჭიქა არ დგას. შეეხე გუბეს, რომ მოწმინდო.");
            else if (filter && wasDripping && !dripping)
            {
                bool caught = Lab.tube ? Lab.At(0) != null : Lab.beakerPlace == SaltLab.Place.Stand; // otherwise "spilled" stays on screen
                if (!Lab.paper && caught) Warn("ქვიშაც ჩავიდა", "ფილტრი ჩადე და წყალი თავიდან გადაასხი.");
                else if (caught && Lab.paper && (Lab.tube ? Lab.At(0).mix.sand < 0.01f && !wasSpilling : Lab.BeakerClear))
                {
                    Say("წყალი სუფთაა", "ქვიშა ფილტრზე დარჩა. მარილი წყალშია გახსნილი.");
                    if (!Lab.tube) { Juice.Bounce(beaker); Juice.Sparkle(beaker); }
                }
            }
            if (!filter && SaltLabRoom.CrystalsAt > Time.unscaledTime - 0.1f && sparkled != SaltLabRoom.CrystalsAt)
            {
                sparkled = SaltLabRoom.CrystalsAt;
                Say("კრისტალები გაჩნდა!", "წყალი შემცირდა და ამდენ მარილს ვეღარ ინარჩუნებს.");
                foreach (var view in dishes) if (view.Dish.firstCrystals >= 0 && view.Dish.age - view.Dish.firstCrystals < 0.3f) { Juice.Bounce(view.Root); Juice.Sparkle(view.Root); }
            }
            wasDripping = dripping; wasSpilling = spilling;
        }

        private void Paint()
        {
            var lab = Lab;
            puddle.gameObject.SetActive(lab.spill.Total > 0.5f && filter != lab.tube);
            puddle.sizeDelta = new Vector2(Mathf.Clamp(60 + lab.spill.Total * 1.2f, 60, 260), 20);
            puddle.GetComponent<Image>().color = LiquidColor(lab.spill);
            Show(warning, puddle.gameObject.activeSelf, puddle.anchoredPosition + new Vector2(0, 46));
            Show(done, filter && !lab.tube && !lab.Dripping && lab.beakerPlace == SaltLab.Place.Stand && lab.BeakerClear, StandAt + new Vector2(100, 40));
            float pulse = Juice.Calm ? 0.3f : 0.24f + 0.12f * Mathf.Sin(Time.unscaledTime * 3);
            var slot = new Color(1, 1, 1, pulse);
            if (filter)
            {
                paper.gameObject.SetActive(lab.paper);
                paperSlot.enabled = !lab.paper; paperSlot.color = slot;
                funnelLiquid.color = LiquidColor(lab.funnel); funnelLiquid.fillAmount = ConeFill(shownFunnel / 100);
                funnelSand.fillAmount = ConeFill(lab.paperSand / 160);
                float muddy = Muddy(lab.funnel);
                for (int i = 0; i < funnelGrains.Length; i++)
                {
                    float v = 0.15f + i * 0.09f, side = Mathf.Sin(i * 2.4f + Sway(i)) * 0.7f;
                    funnelGrains[i].enabled = muddy > 0.05f && v < 1;
                    funnelGrains[i].rectTransform.anchoredPosition = FunnelAt + new Vector2(side * 70 * v * funnelLiquid.fillAmount, -50 + 100 * v * funnelLiquid.fillAmount);
                }
                tank.gameObject.SetActive(lab.tank);
                // Refilled by hand twice: the empty place says what would save the work.
                bool wanted = lab.portions >= 2 && lab.CanPin(SaltLab.Idea.Tank);
                tankSlot.enabled = wanted || lab.tankPinned && !lab.tank; tankSlot.color = slot; tankHint.enabled = wanted;
                Set(tankLiquid, 40 * Mathf.Clamp01(shownTank / (SaltLab.TankPortions * SaltLab.Portion.water))); Tint(tankLiquid, lab.held);
                tankStream.enabled = lab.tank && lab.funnel.water - shownFunnel > 8;
                bool standing = lab.beakerPlace == SaltLab.Place.Stand;
                beaker.gameObject.SetActive(standing);
                beakerSlot.enabled = !standing && !lab.tube; beakerSlot.color = slot;
                Set(beakerLiquid, BeakerHeight(shownBeaker)); Tint(beakerLiquid, lab.beaker);
                Set(beakerSand, lab.beaker.sand * 0.6f);
                tube.gameObject.SetActive(lab.tube);
                var end = lab.At(0);
                endDish.gameObject.SetActive(end != null);
                if (end != null) { Set(endLiquid, 42 * Mathf.Clamp01(end.mix.water / end.Capacity)); Tint(endLiquid, end.mix); }
                return;
            }
            foreach (var view in dishes)
            {
                var dish = view.Dish;
                view.Root.gameObject.SetActive(dish.spot >= 0);
                if (dish.spot < 0) continue;
                view.Root.anchoredPosition = Spots[dish.spot] + new Vector2(0, DishHeight / 2 - 50);
                Set(view.Liquid, LevelHeight * view.Level / dish.Capacity); Tint(view.Liquid, dish.mix);
                float top = 6 - DishHeight / 2 + LevelHeight * view.Level / dish.Capacity;
                view.Mark.enabled = dish.filled > 1 && !dish.mix.Empty;
                view.Mark.rectTransform.anchoredPosition = new Vector2(23 - view.Root.sizeDelta.x / 2, 6 - DishHeight / 2 + LevelHeight * dish.filled / dish.Capacity);
                Vapour(view, top);
                Show(ready[dish.wide ? 1 : 0], dish.Ready, new Vector2(0, 0));
                Set(view.Sand, dish.mix.sand / dish.Area * 0.4f);
                float grown = dish.mix.Crystals / 2; // one cube is about 2 g
                for (int i = 0; i < view.Cubes.Count; i++)
                {
                    float k = Mathf.Clamp01(grown - i);
                    view.Cubes[i].enabled = k > 0.05f;
                    view.Cubes[i].rectTransform.localScale = Vector3.one * k;
                }
                string note = dish.firstCrystals >= 0 ? "პირველი კრისტალი: " + Mathf.RoundToInt(dish.firstCrystals) + " წმ" : dish.mix.water > 0 ? Mathf.FloorToInt(dish.age) + " წმ" : "";
                if (view.Note.text != note) view.Note.text = note;
            }
            fan.gameObject.SetActive(lab.fan);
            fanSlot.enabled = lab.fanPinned && !lab.fan; fanSlot.color = slot;
            if (lab.fan && !Juice.Calm) blades.localRotation = Quaternion.Euler(0, 0, Time.unscaledTime * 520);
            for (int i = 0; i < air.Length; i++)
            {
                float k = Mathf.Repeat(Time.unscaledTime * 0.7f + i * 0.29f, 1);
                air[i].enabled = lab.fan && !Juice.Calm;
                air[i].rectTransform.anchoredPosition = new Vector2(FanAt.x - 60 - k * 440, FanAt.y + 10 + i * 13);
                air[i].color = new Color(1, 1, 1, 0.4f * Mathf.Sin(k * Mathf.PI));
            }
            for (int i = 0; i < 2; i++) { spotSlots[i].enabled = lab.At(i) == null; spotSlots[i].color = slot; }
            Set(jarSalt, 128 * (1 - Mathf.Exp(-lab.jar / 150))); // always room for more
            string amount = "შენი მარილი" + (lab.jar >= 1 ? ": " + Mathf.RoundToInt(lab.jar) + " გ" : "");
            if (jarLabel.text != amount) jarLabel.text = amount;
        }

        // ------------------------------------------------------------ guidance

        /// <summary>
        /// One hint at a time, and only after a pause: the hand shows the very first placement, later steps wait longer for
        /// the player to try, and once a portion has been carried over only a quiet line is left.
        /// </summary>
        private void Lead()
        {
            target = null;
            var (key, text, from, to) = NextHint();
            if (Lab.Guided || Lab.Learning) { Coach(text, from, to); return; }
            guide.Say(null);
            bool ghost = LabUI.Root.GetComponentInChildren<GhostHand>() != null;
            if (ghost || Lab.solo && !Lab.sawCrystals) return; // alone by choice: only when asked
            if (key == null || hinted == key) return;
            bool learned = Lab.pours > 0;
            float wait = learned ? 15 : key == "paper" ? 1.2f : key == "take" || key == "pour" ? 3.5f : 6;
            if (idle < wait) return;
            hinted = key;
            if (!learned && from != null) GhostHand.Drag(from, to);
            if (key != "paper" || learned) Say("", text);
        }

        /// <summary>
        /// The first project, and the first use of every improvement: the teacher says the one next step until it is really done.
        /// What just happened is left readable first.
        /// </summary>
        private void Coach(string text, RectTransform from, RectTransform to)
        {
            bool told = scene.Headline.text != "" || scene.Detail.text != "";
            if (told && Time.unscaledTime - saidAt < 4) { guide.Say(null); return; }
            if (told) Say("", "");
            target = to != null ? to : from;
            // Nothing to do here but wait: after the first crystals the way out is shown.
            if (text == null && !filter && Lab.sawCrystals) from = scene.Back;
            guide.Say(text ?? Waiting, from, to);
        }

        private string Waiting => filter ? !Lab.Dripping ? "ავზი იცდის: ქვემოთ ჯერ ადგილი არ არის."
                : !Lab.paper ? "ფილტრის გარეშე ქვიშაც ჩადის." : Lab.tube && Lab.Learning ? "უყურე: წყალი მილით თვითონ მიდის კრისტალების ჯამში!"
                : Lab.Guided ? "უყურე: ფილტრი ქვიშას იჭერს, მარილიანი წყალი კი გადის." : "წყალი ფილტრში გადის. დაელოდე ან გაისეირნე."
            : Lab.narrow.mix.water > 0 || Lab.wide.mix.water > 0 ? Lab.Guided ? "უყურე ჯამს: წყალი იკლებს და მალე რაღაც გამოჩნდება." : "წყალი ორთქლდება. ამასობაში სხვა საქმე ნახე!"
                : Lab.tube ? "ახლა ფილტრთან ახალი ნიმუში ჩაასხი." : "საფილტრავ მაგიდასთან სუფთა მარილწყალი მოამზადე.";

        /// <summary>The help button: the next step at once, however often it was shown before.</summary>
        public void Help()
        {
            var shown = LabUI.Root.GetComponentInChildren<GhostHand>();
            if (shown != null) Destroy(shown.gameObject);
            var (key, text, from, to) = NextHint();
            idle = 0; hinted = key ?? "";
            if (key != null && from != null) GhostHand.Drag(from, to);
            Say("", text ?? Waiting);
        }

        private (string, string, RectTransform, RectTransform) NextHint()
        {
            if (filter)
            {
                if (Lab.Dripping) return default; // let the result happen
                if (!Lab.paper) return ("paper", "ფილტრი ძაბრში ჩადე.", Tile("paper"), paperSlot.rectTransform);
                bool full = !Lab.beaker.Empty, sandy = full && !Lab.BeakerClear;
                if (!Lab.tube && Lab.beakerPlace == SaltLab.Place.Hand && full && !sandy) return ("carry", Lab.wing.Has(SaltWing.Craft.Crystal) && Lab.wing.vat.Empty ? "სუფთა წყალი ხელში გაქვს: დიდი კრისტალის ოთახში წაიღე." : "სუფთა წყალი ხელში გაქვს: კრისტალების მაგიდასთან წაიღე.", scene.Back, null);
                if (!Lab.tube && Lab.beakerPlace == SaltLab.Place.Stand && sandy) return ("back", "წყალში ქვიშაა: ჭიქიდან ისევ ძაბრში ჩაასხი.", beaker, paper.rectTransform);
                bool brine = SaltLead.Brine(Lab);
                if (Lab.planPinned && !Lab.tube && !full && !brine && (!Lab.Built(SaltLab.Idea.Tube) || Lab.wing.packer)) return ("tube", "მილი უჯრაშია: ძაბრს ქვემოდან მიუერთე.", Tile("tube"), beakerSlot.rectTransform);
                if (!Lab.tube && Lab.beakerPlace != SaltLab.Place.Stand && (!full || sandy)) return ("beaker", "ჭიქა ძაბრის ქვეშ დადგი.", Tile("beaker"), beakerSlot.rectTransform);
                if (!Lab.tube && Lab.beakerPlace == SaltLab.Place.Stand && !Lab.beaker.Empty) return ("take", "შეეხე ჭიქას და წაიღე.", beaker, null);
                if (Lab.tankPinned && !Lab.Built(SaltLab.Idea.Tank)) return ("tank", "ავზი უჯრაშია: ძაბრის ზემოთ დადგი.", Tile("tank"), tankSlot.rectTransform);
                if (Lab.tube)
                {
                    if (brine) return ("untube", "დიდ კრისტალს მარილწყალი ჭიქით სჭირდება. შეეხე მილს და მოხსენი.", tube, null);
                    var below = Lab.At(0);
                    if (below == null) return ("go", "მილის ბოლოში ჯამი არ დგას. კრისტალების მაგიდასთან დადგი!", scene.Back, null);
                    if (below.piped && !below.mix.Empty && !Lab.Knows(SaltLab.Lesson.Tube)) return ("go", "წყალი თვითონ ჩავიდა! კრისტალების მაგიდასთან ნახე.", scene.Back, null);
                    if (!Lab.PortionFits && Lab.held.Empty) return ("go", below.Ready ? "ჯამი გაშრა! კრისტალების მაგიდასთან მარილი აიღე." : "ჯამი სავსეა. სანამ შრება, სხვა საქმე ნახე!", scene.Back, null);
                }
                if (Lab.tank) return Lab.held.Empty ? ("sample", "ნიმუშით ავზი შეავსე.", Tile("sample"), tank) : default;
                return ("sample", "ნიმუში ძაბრში ჩაასხი.", Tile("sample"), paper.rectTransform);
            }
            bool hand = Lab.beakerPlace == SaltLab.Place.Hand && !Lab.beaker.Empty;
            if (hand && !Lab.sawCrystals && !Lab.BeakerClear) return ("sandy", "წყალში ქვიშაა: ჯერ საფილტრავ მაგიდასთან გაატარე.", scene.Back, null);
            // The tube ends over the left place.
            if (Lab.tube && Lab.At(0) == null) return ("dish", "მილის ბოლოში ჯამი დადგი!", Tile(Lab.wide.spot < 0 ? "wide" : "narrow"), spotSlots[0].rectTransform);
            // The first project suggests the wide dish: its crystals show while the player is still watching.
            if (!Lab.sawCrystals && Lab.At(0) == null && Lab.At(1) == null) return ("dish", "ჯამი მაგიდაზე დადგი. განიერში წყალი უფრო სწრაფად ორთქლდება.", Tile("wide"), spotSlots[0].rectTransform);
            if (Lab.At(0) == null && Lab.At(1) == null) return ("dish", "ერთ-ერთი ჯამი მაგიდაზე დადგი.", Tile("narrow"), spotSlots[0].rectTransform);
            if (hand) return ("pour", "ჭიქიდან ჯამში გადაასხი.", Tile("beaker"), (Lab.At(0) ?? Lab.At(1)) == Lab.narrow ? dishes[0].Root : dishes[1].Root);
            foreach (var view in dishes) if (view.Dish.Ready) return ("collect", "ჯამი გაშრა: შეეხე და მარილი აიღე.", view.Root, null);
            if (Lab.fanPinned && !Lab.Built(SaltLab.Idea.Fan)) return ("fan", "ვენტილატორი უჯრაშია: ჯამების გვერდით დადგი.", Tile("fan"), fanSlot.rectTransform);
            if (!Lab.FirstChoice && Lab.Packable > 0) return ("pack", "შეეხე მარილის ქილას: თაროსთვის ქილებში ჩაიყრება.", jar, null);
            if (Lab.Learning && Lab.narrow.mix.Empty && Lab.wide.mix.Empty) return ("go", Waiting, scene.Back, null);
            return default;
        }

        // ------------------------------------------------------------ the drawing

        private static readonly Color Blue = new Color32(38, 74, 112, 255), Line = new Color32(206, 228, 240, 255);

        /// <summary>The blueprint: the filter stand, or the same stand with a tube falling to a lower dish.</summary>
        /// <param name="live">At the bench: the next part to place is gold and has the arrow; what already stands is pale.</param>
        private static void Drawing(RectTransform sheet, bool withTube, float scale, bool live = false)
        {
            Grid(sheet);
            bool receiver = withTube ? Lab.tube : Lab.beakerPlace == SaltLab.Place.Stand;
            Color paper = live && !Lab.paper ? UiTokens.Gold : Line, below = live && Lab.paper && !receiver ? UiTokens.Gold : Line;
            var root = (RectTransform)LabUI.Object(sheet, "ხაზები").transform;
            root.localScale = Vector3.one * scale; root.anchoredPosition = new Vector2(0, -12 * scale);
            void L(float x0, float y0, float x1, float y1, float w = 5, Color? c = null) => Segment(root, new Vector2(x0, y0), new Vector2(x1, y1), w, c ?? Line);
            float x = withTube ? -130 : -20;
            L(x - 70, 130, x - 8, 50); L(x + 70, 130, x + 8, 50); L(x - 70, 130, x + 70, 130); // funnel
            float bold = paper == Line ? 3 : 6;
            L(x - 45, 118, x, 62, bold, paper); L(x + 45, 118, x, 62, bold, paper);             // paper
            L(x - 8, 50, x - 8, 20); L(x + 8, 50, x + 8, 20);
            // Paper and sample both go in from above; a missing receiver is pointed at from the side.
            if (!live || below == Line) Arrow(root, new Vector2(x, 176), new Vector2(x, 144), UiTokens.Gold);
            else Arrow(root, new Vector2(x + 130, -60), new Vector2(x + 65, -60), UiTokens.Gold);
            L(-210, -150, 210, -150, 3);
            if (!withTube) { L(x - 45, -20, x - 45, -145, 5, below); L(x + 45, -20, x + 45, -145, 5, below); L(x - 45, -145, x + 45, -145, 5, below); L(x - 43, -90, x + 43, -90, 3); return; }
            L(x, 20, x + 20, -20, 9, below); L(x + 20, -20, 60, -60, 9, below); L(60, -60, 130, -92, 9, below);
            L(80, -100, 80, -145); L(190, -100, 190, -145); L(80, -145, 190, -145); L(83, -122, 187, -122, 3);
            // The height difference is what makes it run.
            if (!live) Arrow(root, new Vector2(165, 50), new Vector2(165, -82), UiTokens.Gold);
        }

        /// <summary>The second bench's drawing: the beaker empties into a dish, the water leaves upwards and crystals stay.</summary>
        private static void DishDrawing(RectTransform sheet)
        {
            Grid(sheet);
            bool dish = Lab.At(0) != null || Lab.At(1) != null, full = Lab.beakerPlace == SaltLab.Place.Hand && !Lab.beaker.Empty;
            bool wet = !Lab.narrow.mix.Empty || !Lab.wide.mix.Empty;
            Color d = dish ? Line : UiTokens.Gold, pour = dish && full ? UiTokens.Gold : Line;
            void L(float x0, float y0, float x1, float y1, float w, Color c) => Segment(sheet, new Vector2(x0, y0), new Vector2(x1, y1), w, c);
            L(-150, -58, 150, -58, 2, Line);
            // The tipped beaker and its stream.
            L(-135, 14, -100, 50, 3, pour); L(-135, 14, -108, -12, 3, pour); L(-108, -12, -73, 24, 3, pour);
            Arrow(sheet, new Vector2(-62, 14), new Vector2(-62, -26), pour);
            foreach (float x in new[] { -80f, 45f })
            {
                L(x, -20, x, -55, 3, d); L(x + 85, -20, x + 85, -55, 3, d); L(x, -55, x + 85, -55, 3, d);
            }
            L(-78, -36, 3, -36, 2, Line);
            Arrow(sheet, new Vector2(16, -38), new Vector2(38, -38), Line);
            foreach (float x in new[] { 66f, 88f, 110f }) // vapour up, crystals down
            {
                if (x != 88) Arrow(sheet, new Vector2(x, -8), new Vector2(x, 34), wet ? UiTokens.Gold : Line);
                ReactionWorkbench.Rect(sheet, "კრისტალი", new Vector2(x, -46), Vector2.one * 12, Line, Cube);
            }
        }

        /// <summary>The other idea: moving air over the same dish.</summary>
        private static void FanDrawing(RectTransform sheet, float scale)
        {
            sheet = Scaled(sheet, scale);
            void L(float x0, float y0, float x1, float y1, float w, Color c) => Segment(sheet, new Vector2(x0, y0), new Vector2(x1, y1), w, c);
            L(-180, -90, 180, -90, 3, Line);
            L(-150, -20, -150, -86, 5, Line); L(-10, -20, -10, -86, 5, Line); L(-150, -86, -10, -86, 5, Line); L(-146, -55, -14, -55, 3, Line);
            L(120, -86, 120, -10, 6, Line); L(90, -86, 150, -86, 6, Line);
            for (int i = 0; i < 12; i++)
            {
                float a = i * Mathf.PI / 6, b = a + Mathf.PI / 6;
                L(120 + 48 * Mathf.Cos(a), 38 + 48 * Mathf.Sin(a), 120 + 48 * Mathf.Cos(b), 38 + 48 * Mathf.Sin(b), 4, Line);
                if (i % 4 == 1) L(120, 38, 120 + 36 * Mathf.Cos(a), 38 + 36 * Mathf.Sin(a), 9, Line);
            }
            for (int i = 0; i < 3; i++) Arrow(sheet, new Vector2(55, 58 - i * 24), new Vector2(-20 - i * 12, 58 - i * 24), UiTokens.Gold);
            for (int i = 0; i < 3; i++) Arrow(sheet, new Vector2(-55 - i * 35, -5), new Vector2(-95 - i * 35, 62), Line);
        }

        /// <summary>A tank above the funnel: each portion waits for room below.</summary>
        private static void TankDrawing(RectTransform sheet, float scale)
        {
            sheet = Scaled(sheet, scale);
            void L(float x0, float y0, float x1, float y1, float w, Color c) => Segment(sheet, new Vector2(x0, y0), new Vector2(x1, y1), w, c);
            L(-180, 150, -180, 85, 5, Line); L(0, 150, 0, 85, 5, Line); L(-180, 85, 0, 85, 5, Line);
            foreach (float y in new[] { 105f, 121f, 137f }) L(-176, y, -4, y, 3, Line); // three portions
            L(0, 92, 80, 92, 7, UiTokens.Gold); L(80, 92, 80, 74, 7, UiTokens.Gold); L(40, 92, 40, 112, 5, UiTokens.Gold); L(26, 112, 54, 112, 5, UiTokens.Gold);
            Arrow(sheet, new Vector2(80, 66), new Vector2(80, 30), UiTokens.Gold);
            L(20, 40, 72, -20, 5, Line); L(140, 40, 88, -20, 5, Line); L(72, -20, 72, -45, 5, Line); L(88, -20, 88, -45, 5, Line);
            L(35, -65, 35, -145, 5, Line); L(125, -65, 125, -145, 5, Line); L(35, -145, 125, -145, 5, Line); L(38, -122, 122, -122, 3, Line);
            Arrow(sheet, new Vector2(155, -118), new Vector2(155, -72), Line); Arrow(sheet, new Vector2(155, -72), new Vector2(155, -118), Line); // the room left
            L(-190, -150, 190, -150, 3, Line);
        }

        internal static RectTransform Scaled(RectTransform sheet, float scale)
        {
            Grid(sheet);
            var root = (RectTransform)LabUI.Object(sheet, "ხაზები").transform;
            root.localScale = Vector3.one * scale;
            return root;
        }

        private static void Grid(RectTransform sheet)
        {
            var faint = new Color(1, 1, 1, 0.07f);
            var area = sheet.rect.width > 150 ? sheet.rect.size : new Vector2(Lab.sawCrystals && !Lab.FirstChoice ? 350 : 430, 270); // the plan window is not laid out yet
            for (float x = -Mathf.Floor(area.x / 60) * 30; x < area.x / 2; x += 30) if (x > 6 - area.x / 2) ReactionWorkbench.Rect(sheet, "ბადე", new Vector2(x, 0), new Vector2(2, area.y - 12), faint);
            for (float y = -Mathf.Floor(area.y / 60) * 30; y < area.y / 2; y += 30) if (y > 6 - area.y / 2) ReactionWorkbench.Rect(sheet, "ბადე", new Vector2(0, y), new Vector2(area.x - 12, 2), faint);
        }

        internal static void Arrow(RectTransform parent, Vector2 from, Vector2 to, Color color)
        {
            Vector2 back = (from - to).normalized * 14, side = new Vector2(-back.y, back.x) * 0.8f;
            Segment(parent, from, to, 4, color); Segment(parent, to + back + side, to, 4, color); Segment(parent, to + back - side, to, 4, color);
        }

        private void Sheet(Vector2 at, Vector2 size)
        {
            sheet = LabUI.Panel(board, "ნახაზი", Blue).rectTransform;
            sheet.anchorMin = sheet.anchorMax = new Vector2(0.5f, 0.5f); sheet.anchoredPosition = at; sheet.sizeDelta = size;
            sheet.GetComponent<Image>().raycastTarget = false;
        }

        /// <summary>The planning board: drawings that each answer something the player has just done by hand. Pinning one puts its part in a bench's tray.</summary>
        public static void OpenPlan()
        {
            if (!Lab.sawCrystals) { FirstPlan(); return; }
            var ideas = Lab.Board(); // the first choice is between two
            var window = LabUI.Window("რას გავაუმჯობესებ?", ideas.Count > 2 ? 1230 : 1040, 650);
            window.Card.GetComponent<Image>().color = UiTokens.Enamel;
            var row = LabUI.Row(window.Body, "იდეები", 20);
            row.childForceExpandHeight = row.childForceExpandWidth = true;
            LabUI.FlexibleHeight(row.gameObject);
            foreach (var idea in ideas)
                Plan(window, row.transform, idea, idea == SaltLab.Idea.Tube ? "მილი: წყალი თვითონ ჩავა დაბლა მდგომ ჯამში."
                    : idea == SaltLab.Idea.Fan ? "ვენტილატორი: წყალი უფრო სწრაფად აორთქლდება."
                    : idea == SaltLab.Idea.Tank ? "ავზი: სამ ულუფას იტევს და თვითონ უშვებს." + (LabSchool.Open && Lab.school.valve.Open(Lab) && Lab.school.valve.stage < SaltValve.Stage.Complete ? " ან სკოლის ეზოში მარიამს დაეხმარე." : "") : "ახალი მაგიდა: მარილწყალი და ლითონები ნათურას აანთებს.");
        }

        /// <summary>Until the first crystals the board holds one small drawing: what is being made now, and one connection it can grow into.</summary>
        private static void FirstPlan()
        {
            var window = LabUI.Window("პირველი პროექტი: მარილის კრისტალები", 940, 640);
            window.Card.GetComponent<Image>().color = UiTokens.Enamel;
            var sheet = LabUI.Panel(window.Body, "ნახაზი", Blue).rectTransform;
            LabUI.FlexibleHeight(sheet.gameObject);
            var begin = LabUI.Button(window.Body, "გასაგებია", window.Close, UiTokens.Primary);
            begin.GetComponent<Image>().color = UiTokens.Brass;
            BenchScene.Ink(begin, UiTokens.Minimum, UiTokens.Label);
            LayoutRebuilder.ForceRebuildLayoutImmediate(window.Card);
            Grid(sheet);
            void L(float x0, float y0, float x1, float y1, float w = 5, Color? c = null) => Segment(sheet, new Vector2(x0, y0), new Vector2(x1, y1), w, c ?? Line);
            void Word(string text, float x, float y, Color c, float size = 26) { var label = Label(text, new Vector2(x, y), size, sheet); label.color = c; }
            const float left = -250, right = 250, table = -110;
            L(-380, table, 380, table, 3);
            L(left - 70, 150, left - 8, 70); L(left + 70, 150, left + 8, 70); L(left - 70, 150, left + 70, 150); // funnel, paper and beaker
            L(left - 45, 138, left, 82, 3); L(left + 45, 138, left, 82, 3); L(left - 8, 70, left - 8, 42); L(left + 8, 70, left + 8, 42);
            L(left - 45, 5, left - 45, table + 5); L(left + 45, 5, left + 45, table + 5); L(left - 45, table + 5, left + 45, table + 5); L(left - 42, -55, left + 42, -55, 3);
            Arrow(sheet, new Vector2(left + 75, -60), new Vector2(right - 105, -60), UiTokens.Gold); // carried by hand
            L(right - 75, -45, right - 75, table + 5); L(right + 75, -45, right + 75, table + 5); L(right - 75, table + 5, right + 75, table + 5);
            foreach (float x in new[] { -45f, -15f, 15f, 45f }) ReactionWorkbench.Rect(sheet, "კრისტალი", new Vector2(right + x, table + 17), Vector2.one * 16, Color.white, Cube);
            foreach (float x in new[] { -30f, 30f }) Arrow(sheet, new Vector2(right + x, -25), new Vector2(right + x, 20), Line);
            // The one later connection: dashed and pale, over the same two benches.
            var later = new Color(Line.r, Line.g, Line.b, 0.45f);
            for (int i = 0; i < 9; i++)
            {
                Vector2 a = Vector2.Lerp(new Vector2(left + 14, 38), new Vector2(right - 60, -30), i / 9f), b = Vector2.Lerp(new Vector2(left + 14, 38), new Vector2(right - 60, -30), (i + 0.55f) / 9f);
                L(a.x, a.y, b.x, b.y, 7, later);
            }
            Word("მერე: მილი", 20, 45, later, 24);
            Word("1. გაფილტრე", left, table - 26, Line); Word("2. წაიღე", 0, table - 26, UiTokens.Gold); Word("3. დაელოდე", right, table - 26, Line);
        }

        private static void Plan(LabWindow window, Transform row, SaltLab.Idea idea, string text)
        {
            var column = LabUI.Column(row, idea.ToString(), 12);
            LabUI.Size(column.gameObject, 0, 0, 1); LabUI.FlexibleHeight(column.gameObject);
            var sheet = LabUI.Panel(column.transform, "ნახაზი", Blue);
            LabUI.FlexibleHeight(sheet.gameObject);
            float scale = Lab.sawCrystals && !Lab.FirstChoice ? 0.72f : 0.8f; // three sheets are narrower than two
            if (idea == SaltLab.Idea.Tube) Drawing(sheet.rectTransform, true, scale); else if (idea == SaltLab.Idea.Fan) FanDrawing(sheet.rectTransform, scale + 0.2f); else if (idea == SaltLab.Idea.Tank) TankDrawing(sheet.rectTransform, scale); else LampBench.Drawing(sheet.rectTransform, scale + 0.05f);
            var note = LabUI.Text(column.transform, text, UiTokens.Body, UiTokens.Ink);
            note.alignment = TextAlignmentOptions.Center; LabUI.Size(note.gameObject, 64);
            note.enableAutoSizing = true; note.fontSizeMin = UiTokens.Minimum; note.fontSizeMax = UiTokens.Body;
            int price = Lab.Price(idea), missing = price - GameSaveManager.Instance.Data.chemCoins;
            bool open = Lab.CanPin(idea), pin = open && missing <= 0, working = idea == SaltLab.Idea.Tube ? Lab.tube : idea == SaltLab.Idea.Fan ? Lab.fan : idea == SaltLab.Idea.Tank ? Lab.tank : Lab.battery.worked;
            var button = LabUI.Button(column.transform, pin ? price > 0 ? "ვიყიდი: " + price + " ქიმქოინი" : "დავამაგრებ" : open ? price + " ქიმქოინი (გაკლია " + missing + ")" : working ? "უკვე მუშაობს" : Lab.Pinned(idea) ? idea == SaltLab.Idea.Lamp ? "მაგიდა უკვე დგას" : "უჯრაში გელოდება" : "ჯერ ორივე მაგიდა სცადე", () =>
            {
                if (pin && Lab.Pin(idea, ref GameSaveManager.Instance.Data.chemCoins)) { GameSaveManager.Instance.Commit(); if (price > 0) AudioManager.Instance?.Coin(); if (Audible) AmbientAudio.Instance?.Sparkle(); }
                window.Close();
            }, UiTokens.Primary);
            button.interactable = pin;
            button.GetComponent<Image>().color = pin ? UiTokens.Brass : UiTokens.LightSage;
            BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label);
        }

        /// <summary>The shelf: what is stored, who wants it, and moving the shelf. Selling is never required.</summary>
        public static void OpenShelf()
        {
            var window = LabUI.Window("თარო", 860, 560);
            window.Card.GetComponent<Image>().color = UiTokens.Enamel;
            var view = LabUI.Object(window.Body, "ქილები");
            LabUI.FlexibleHeight(view);
            var art = ReactionWorkbench.Rect(view.transform, "თარო", Vector2.zero, new Vector2(260, 220), Color.white, SaltLineArt.Shelf(Lab.jars));
            art.preserveAspect = true;
            var note = LabUI.Text(window.Body, Lab.jars == 0 ? "თარო ცარიელია. მარილი კრისტალების მაგიდასთან ქილებში ჩაყარე."
                : "სამხატვრო წრე მარილს სველ აკვარელს აყრის და ფიფქისებრი ლაქები რჩება. ერთ ქილაში " + SaltLab.JarPrice + " ქიმქოინს იხდის." + (Lab.school.visited ? "" : " სკოლაში სხვებსაც გამოადგებათ."), UiTokens.Body, UiTokens.Ink);
            note.alignment = TextAlignmentOptions.Center; LabUI.Size(note.gameObject, 72);
            note.enableAutoSizing = true; note.fontSizeMin = UiTokens.Minimum; note.fontSizeMax = UiTokens.Body;
            var row = LabUI.Row(window.Body, "არჩევანი", 14);
            row.childForceExpandWidth = true;
            LabUI.Size(row.gameObject, UiTokens.Primary);
            void Choice(string label, Color color, Action act)
            {
                var button = LabUI.Button(row.transform, label, () => { window.Close(); act(); }, UiTokens.Primary);
                button.GetComponent<Image>().color = color;
                BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label);
            }
            void Sell(int count)
            {
                int coins = Lab.Sell(count);
                if (coins == 0) return;
                GameSaveManager.Instance.Data.chemCoins += coins; GameSaveManager.Instance.Commit();
                AudioManager.Instance?.Coin(); // the counter in the corner shows the gain
            }
            int jars = Lab.jars;
            if (jars > 0) Choice("გავყიდი " + (jars > 1 ? "ყველას" : "ქილას") + ": +" + jars * SaltLab.JarPrice, UiTokens.Brass, () => Sell(jars));
            if (jars > 1) Choice("გავყიდი ერთს: +" + SaltLab.JarPrice, UiTokens.Paper, () => Sell(1));
            Choice("თაროს გადადგმა", UiTokens.Paper, () => SaltLabRoom.MovingShelf = true);
        }

        // ------------------------------------------------------------ helpers

        private static bool Audible => !GameSaveManager.Instance.Data.effectsOff;
        private void Say(string head, string why) { saidAt = Time.unscaledTime; scene.Headline.color = LabUI.Green; scene.Headline.text = head; scene.Detail.text = why; }
        private void Warn(string head, string why) { Say(head, why); scene.Headline.color = new Color32(150, 58, 36, 255); }
        public static Color LiquidColor(SaltMix mix) => Color.Lerp(Clear, Cloudy, mix.Total < 0.01f ? 0 : Mathf.Clamp01(mix.sand / mix.Total * 8));
        private static float BeakerHeight(float water) => 128 * Mathf.Clamp01(water / SaltLab.BeakerCapacity);
        private static float ConeFill(float volume) => volume <= 0.001f ? 0 : Mathf.Pow(Mathf.Clamp01(volume), 0.45f) * 0.95f;

        private Image Box(string name, Vector2 at, Vector2 size, Color color, Sprite sprite = null) => ReactionWorkbench.Rect(board, name, at, size, color, sprite);
        private Image Cup(string name, Color color)
        {
            var image = Box(name, FunnelAt, new Vector2(150, 100), color, Cone);
            image.type = Image.Type.Filled; image.fillMethod = Image.FillMethod.Vertical; image.fillOrigin = 0; image.fillAmount = 0;
            return image;
        }
        internal static Image Level(RectTransform parent, Vector2 bottom, float width, Color color)
        {
            var image = ReactionWorkbench.Rect(parent, "დონე", bottom, new Vector2(width, 0), color);
            image.rectTransform.pivot = new Vector2(0.5f, 0); image.rectTransform.anchoredPosition = bottom;
            var surface = ReactionWorkbench.Rect(image.transform, "ზედაპირი", Vector2.zero, new Vector2(0, 4), new Color(1, 1, 1, 0.55f)).rectTransform;
            surface.anchorMin = new Vector2(0, 1); surface.anchorMax = Vector2.one; surface.pivot = new Vector2(0.5f, 1); surface.anchoredPosition = Vector2.zero;
            surface.GetComponent<Image>().enabled = false;
            for (int i = 0; i < 9; i++) ReactionWorkbench.Rect(image.transform, "ქვიშის მარცვალი", Vector2.zero, Vector2.one * 6, Grain).enabled = false;
            return image;
        }
        private static float Sway(int i) => Juice.Calm ? 0 : Mathf.Sin(Time.unscaledTime * 1.3f + i) * 0.5f;
        private static float Muddy(SaltMix mix) => mix.water > 1 ? Mathf.Clamp01(mix.sand / mix.Total * 8) : 0;

        /// <summary>Colours a level by what is in it; sandy water also shows drifting grains, so it never depends on colour alone.</summary>
        internal static void Tint(Image level, SaltMix mix)
        {
            level.color = LiquidColor(mix);
            bool muddy = Muddy(mix) > 0.05f;
            for (int i = 1; i < level.transform.childCount; i++)
            {
                var grain = (RectTransform)level.transform.GetChild(i);
                grain.GetComponent<Image>().enabled = muddy;
                if (muddy) grain.anchorMin = grain.anchorMax = new Vector2(0.08f + (i * 37 % 100) * 0.0085f + Sway(i) * 0.04f, 0.1f + (i * 61 % 100) * 0.008f);
            }
            level.transform.GetChild(0).GetComponent<Image>().enabled = level.rectTransform.sizeDelta.y > 5; // the surface line
        }

        /// <summary>Wisps leave the surface faster from a wide dish; that is the water going.</summary>
        private static void Vapour(DishView view, float surface)
        {
            int count = view.Dish.mix.water <= 0 || Juice.Calm ? 0 : view.Dish.wide ? 5 : 2;
            float width = view.Root.sizeDelta.x - 50;
            for (int i = 0; i < view.Vapour.Length; i++)
            {
                view.Vapour[i].enabled = i < count;
                if (i >= count) continue;
                float k = Mathf.Repeat(Time.unscaledTime * 0.4f + i * 0.37f, 1);
                view.Vapour[i].rectTransform.anchoredPosition = new Vector2(((i + 0.5f) / count - 0.5f) * width + Mathf.Sin(k * 6 + i) * 5 - (Lab.fan ? k * k * 60 : 0), surface + 12 + k * 74);
                view.Vapour[i].color = new Color(1, 1, 1, 0.75f * Mathf.Sin(k * Mathf.PI));
            }
        }

        private static Vector2 Along(float k)
        {
            float length = 0;
            for (int i = 0; i + 1 < TubePath.Length; i++) length += Vector2.Distance(TubePath[i], TubePath[i + 1]);
            float left = k * length;
            for (int i = 0; i + 1 < TubePath.Length; i++)
            {
                float part = Vector2.Distance(TubePath[i], TubePath[i + 1]);
                if (left <= part) return Vector2.Lerp(TubePath[i], TubePath[i + 1], left / part);
                left -= part;
            }
            return TubePath[TubePath.Length - 1];
        }

        private static Image Badge(RectTransform parent, bool good) => ReactionWorkbench.Rect(parent, good ? "მზადაა" : "დაღვრილია", Vector2.zero, Vector2.one * 44, Color.white, BadgeSprite(good));
        private static void Show(Image badge, bool on, Vector2 at)
        {
            badge.enabled = on;
            if (on) badge.rectTransform.anchoredPosition = at + (Juice.Calm ? Vector2.zero : new Vector2(0, 4 * Mathf.Sin(Time.unscaledTime * 4)));
        }
        /// <summary>One sign for "ready to take" and one for "spilled", at the bench and across the room; the shape says it, not only the colour.</summary>
        public static Sprite BadgeSprite(bool good) => DecorArt.Paint("salt_badge_" + good, 15, 15, p =>
        {
            Color32 ink = RoomArt.Ink, paper = RoomArt.Cream;
            if (good)
            {
                p.Disc(7, 7, 7.3f, ink); p.Disc(7, 7, 6.2f, new Color32(74, 150, 112, 255));
                for (int i = 0; i < 3; i++) p.Fill(3 + i, 7 - i, 4 + i, 7 - i, paper);
                for (int i = 0; i < 6; i++) p.Fill(5 + i, 4 + i, 6 + i, 5 + i, paper);
                return;
            }
            for (int y = 0; y < 15; y++) { int half = (14 - y) / 2; p.Fill(7 - half, y, 7 + half, y, ink); if (y > 0 && half > 1) p.Fill(8 - half, y, 6 + half, y, new Color32(232, 161, 58, 255)); }
            p.Fill(7, 5, 7, 9, ink); p.Fill(7, 2, 7, 3, ink);
        }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));

        internal static void Set(Image level, float height) => level.rectTransform.sizeDelta = new Vector2(level.rectTransform.sizeDelta.x, height);
        /// <summary>A vessel's glass, drawn over its contents: light walls, a lip, a shine and, on the beaker, a scale.</summary>
        internal static void Glass(RectTransform parent, float width, float height, bool scale)
        {
            int w = Mathf.RoundToInt(width / 2.5f), h = Mathf.RoundToInt(height / 2.5f);
            var sprite = DecorArt.Paint($"salt_glass_{w}_{h}_{scale}", w, h, p =>
            {
                Color32 wall = Wall, dim = new Color32(132, 172, 172, 255);
                p.Fill(3, 3, w - 4, h - 1, new Color32(214, 238, 232, 26));
                p.Fill(1, 1, 2, h - 1, wall); p.Fill(w - 3, 1, w - 2, h - 1, wall); p.Fill(2, 0, w - 3, 1, wall); p.Fill(3, 2, w - 4, 2, dim);
                p.Fill(0, h - 2, 3, h - 1, wall); p.Fill(w - 4, h - 2, w - 1, h - 1, wall);
                p.Fill(5, h / 4, 5, h - 6, new Color32(255, 255, 255, 170)); p.Fill(7, h / 2, 7, h - 6, new Color32(255, 255, 255, 80));
                if (scale) for (int y = 11; y < h - 8; y += 5) p.Fill(w - (y % 10 == 1 ? 11 : 8), y, w - 4, y, wall);
            });
            ReactionWorkbench.Rect(parent, "მინა", Vector2.zero, new Vector2(width, height), Color.white, sprite);
        }
        internal static void Segment(RectTransform parent, Vector2 from, Vector2 to, float width, Color color)
        {
            var d = to - from;
            ReactionWorkbench.Rect(parent, "ხაზი", (from + to) / 2, new Vector2(d.magnitude + width * 0.5f, width), color).rectTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
        }
        internal static TMP_Text Label(string text, Vector2 at, float size, RectTransform parent)
        {
            var label = LabUI.Text(parent, text, size, RoomArt.Cream);
            label.alignment = TextAlignmentOptions.Center; label.textWrappingMode = TextWrappingModes.NoWrap;
            var r = label.rectTransform; r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.anchoredPosition = at; r.sizeDelta = new Vector2(300, 34);
            return label;
        }
        /// <summary>Makes a part tappable, with an invisible area a thumb can hit.</summary>
        internal static void Tap(RectTransform part, Action act, Vector2 extra = default)
        {
            var pad = ReactionWorkbench.Rect(part, "შეხება", Vector2.zero, part.sizeDelta + extra, new Color(1, 1, 1, 0.004f));
            pad.raycastTarget = true;
            var button = part.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None; button.targetGraphic = pad;
            button.onClick.AddListener(() => act());
        }

        private static Sprite cone, funnelGlass, cube, coil, wisp, fanIcon, tankIcon, narrowIcon, wideIcon;
        internal static Sprite Cone => cone ??= PixelArt.Make(38, 25, (x, y) => Mathf.Abs(x - 18.5f) <= 1 + y * 0.74f ? Color.white : Color.clear);
        internal static Sprite FunnelGlass => funnelGlass ??= PixelArt.Make(48, 39, (x, y) =>
        {
            float d = Mathf.Abs(x - 23.5f), half = y < 12 ? 2.5f : 3 + (y - 12) * 0.78f;
            if (y == 38) return d <= 23.5f ? RoomArt.Glass : Color.clear;
            return d <= half + 0.5f && d > half - 1.2f ? (Color)RoomArt.Glass : d <= half ? new Color(0.84f, 0.93f, 0.88f, 0.14f) : Color.clear;
        });
        internal static Sprite Cube => cube ??= PixelArt.Make(8, 8, (x, y) => x == 0 || y == 0 || x == 7 || y == 7 ? new Color32(150, 178, 200, 255) : x < 3 && y > 4 ? Color.white : new Color32(226, 238, 248, 255));
        internal static Sprite Wisp => wisp ??= PixelArt.Make(9, 11, (x, y) => Mathf.Abs(x - 4 - 2.2f * Mathf.Sin(y * 0.65f)) < 1.2f ? Color.white : Color.clear);
        private static Sprite FanIcon => fanIcon ??= PixelArt.Make(20, 26, (x, y) =>
        {
            float d = Vector2.Distance(new Vector2(x, y), new Vector2(9.5f, 16));
            if (d < 9.6f) return d > 7.6f || d < 1.8f ? (Color)RoomArt.Brass : Mathf.Repeat(Mathf.Atan2(y - 16, x - 9.5f) / (Mathf.PI * 2) * 3, 1) < 0.45f ? (Color)RoomArt.Steel : new Color(0.75f, 0.86f, 0.82f);
            return y < 2 && x > 3 && x < 16 || y < 8 && x > 8 && x < 11 ? (Color)RoomArt.Ink : Color.clear;
        });
        internal static Sprite TankIcon => tankIcon ??= PixelArt.Make(32, 22, (x, y) =>
            x < 26 && y > 7 ? x == 0 || x == 25 || y == 8 ? (Color)RoomArt.Ink : y < 17 ? (Color)new Color32(190, 164, 116, 255) : new Color(0.7f, 0.85f, 0.85f, 0.6f)
            : x > 25 && y > 8 && y < 12 || x > 28 && y > 2 && y < 12 ? (Color)RoomArt.Brass : Color.clear);
        internal static Sprite TubeCoil => coil ??= PixelArt.Make(24, 24, (x, y) => { float d = Vector2.Distance(new Vector2(x, y), new Vector2(11.5f, 11.5f)); return d < 11.5f && d > 8.5f || d < 6.5f && d > 4 ? new Color32(96, 160, 150, 255) : Color.clear; });
        private static Sprite NarrowIcon => narrowIcon ??= DishIcon(20);
        private static Sprite WideIcon => wideIcon ??= DishIcon(30);
        private static Sprite DishIcon(int width) => PixelArt.Make(32, 18, (x, y) => { float d = Mathf.Abs(x - 15.5f) * 2; return d > width || y > 15 ? Color.clear : d > width - 4 || y < 2 ? RoomArt.Ink : new Color(0.7f, 0.85f, 0.85f, 0.6f); });
    }
}
