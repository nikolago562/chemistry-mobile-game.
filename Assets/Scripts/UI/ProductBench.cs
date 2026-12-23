using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Make = ChemistryGame.SaltMakes.Kind;
using Step = ChemistryGame.SaltProducts.Step;

namespace ChemistryGame
{
    /// <summary>The product bench up close: powders into the bowl, a press, then into the water or the sale box. The rules are in SaltProducts.</summary>
    public sealed partial class ProductBench : MonoBehaviour
    {
        public static ProductBench Current { get; private set; }
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        private static SaltProducts Made => Lab.products;

        // Board space, as in SaltBench: 1000 × 440, origin in the middle.
        private static readonly Vector2 Board = new Vector2(1000, 440);
        private const float Table = -185, Water = 92, TubWidth = 250;
        public static readonly Vector2 BowlAt = new Vector2(-330, -98), PlateAt = new Vector2(-95, -150), TubAt = new Vector2(150, -105), BoxAt = new Vector2(395, -135);
        private static readonly Color Clean = new Color32(120, 190, 240, 150);

        private BenchScene scene;
        private RectTransform board, bowlSpot, tubSpot, boxSpot, sinking;
        private Image bowl, water, foam, spill;
        private readonly Image[] bombs = new Image[SaltProducts.Batch];
        private readonly Dictionary<string, RectTransform> tiles = new Dictionary<string, RectTransform>();
        private Guide guide;
        private string tray;
        private float fizz, fizzLength, fizzGas, nextBubble, froth, over;
        private Color bath = Clean, dye = Clean;
        private bool pressing;

        public string Headline => scene.Headline.text;
        public string Advice => guide.Words;
        public RectTransform BoardRect => board;
        public RectTransform Tile(string id) => tiles.TryGetValue(id, out var tile) ? tile : null;
        /// <summary>Something is still moving, so nothing new is asked for.</summary>
        public bool Busy => fizz > 0 || pressing;

        public static ProductBench Open()
        {
            if (Current != null) return Current;
            var scene = BenchScene.Open(Lab.Making ? "შუშხუნების მაგიდა" : "ნივთების მაგიდა", null);
            var bench = scene.Window.gameObject.AddComponent<ProductBench>();
            bench.scene = scene; Current = bench;
            scene.Window.Closed += () => { if (Current == bench) Current = null; GameSaveManager.Instance.Commit(); };
            bench.Suggest();
            bench.Build();
            bench.board.localScale = Vector3.zero; // laid out on its first Update
            return bench;
        }
        public void Close() => scene.Window.Close();

        private Image Box(string name, Vector2 at, Vector2 size, Color color, Sprite sprite = null) => ReactionWorkbench.Rect(board, name, at, size, color, sprite);

        private void Build()
        {
            board = (RectTransform)LabUI.Object(scene.Stage, "დაფა").transform;
            board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = Board;
            var caption = scene.Stage.GetComponentInChildren<TMP_Text>();
            var c = caption.rectTransform; c.anchorMin = c.anchorMax = c.pivot = Vector2.one; c.anchoredPosition = new Vector2(-16, -10); caption.alignment = TextAlignmentOptions.TopRight;
            scene.Stage.gameObject.AddComponent<RectMask2D>();
            Box("მაგიდის წინა მხარე", new Vector2(0, Table - 45), new Vector2(2600, 90), new Color32(150, 112, 74, 255));
            Box("მაგიდა", new Vector2(0, Table - 7), new Vector2(2600, 14), new Color32(214, 180, 132, 255));

            spill = Box("ქაფი ჯამზე", BowlAt + new Vector2(0, 8), Vector2.zero, Color.white, FoamSprite); spill.rectTransform.pivot = new Vector2(0.5f, 0);
            bowl = Box("ჯამი", BowlAt, new Vector2(230, 160), Color.white); bowl.preserveAspect = true; bowlSpot = bowl.rectTransform;
            Box("თეფში", PlateAt + new Vector2(0, -28), new Vector2(190, 14), new Color32(236, 226, 206, 255)); Box("თეფშის ძირი", PlateAt + new Vector2(0, -35), new Vector2(110, 6), new Color32(196, 180, 154, 255));
            for (int i = 0; i < bombs.Length; i++)
            {
                var bomb = bombs[i] = Box("შუშხუნა", PlateAt + new Vector2(-44 + 88 * i, 16), new Vector2(76, 76), Color.white); bomb.raycastTarget = true;
                BenchDrag.On(bomb.gameObject, BombSprite(Made.look, Made.salted), Color.white, (RectTransform)LabUI.Root, e => Bomb(At(e)));
            }
            var tub = (RectTransform)LabUI.Object(board, "აბაზანა").transform;
            tub.anchorMin = tub.anchorMax = new Vector2(0.5f, 0.5f); tub.anchoredPosition = TubAt; tub.sizeDelta = new Vector2(TubWidth, 156); tubSpot = tub;
            water = SaltBench.Level(tub, new Vector2(0, -74), TubWidth - 12, Clean); SaltBench.Set(water, Water);
            foam = ReactionWorkbench.Rect(tub, "ქაფი", new Vector2(0, -74 + Water), new Vector2(TubWidth - 14, 0), new Color(1, 1, 1, 0.92f), FoamSprite); foam.rectTransform.pivot = new Vector2(0.5f, 0);
            SaltBench.Glass(tub, TubWidth, 156, false);
            boxSpot = Box("გასაყიდი ყუთი", BoxAt, new Vector2(130, 100), Color.white, CrateSprite).rectTransform;
            var price = SaltBench.Label("", new Vector2(0, 74), 24, boxSpot); price.name = "ფასი";
            BuildMakes();
            guide = Guide.On(scene.Stage, new Vector2(0, 1), new Vector2(14, -10));
        }

        // ------------------------------------------------------------ what the player does

        private Vector2 At(PointerEventData e) => RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var local) ? local : Vector2.one * 9999;
        private static bool Over(Vector2 at, Vector2 place, float reach = 150) => Mathf.Abs(at.x - place.x) < reach;

        public void Add(string what)
        {
            if (Busy) return;
            if (Kind != Make.Bomb) { AddPart(what); return; }
            bool both = Made.Gas > 0;
            switch (what)
            {
                case "soda": if (Made.Soda()) Powder(Color.white, "სოდა", ""); else Say("სოდა საკმარისია", ""); break;
                case "acid": if (Made.Acid()) Powder(new Color32(255, 250, 214, 255), "ლიმონმჟავა", both ? "" : "მშრალად ერთმანეთს არ ეხებიან."); else Say("მჟავა საკმარისია", ""); break;
                case "salt": if (Made.Salt(Lab)) Powder(Color.white, "შენი კრისტალები!", "აბაზანის მარილიანი შუშხუნა უფრო ძვირი ღირს."); break;
                case "water": Wet(); break;
                case "press": if (Made.Powder) StartCoroutine(Press()); break;
                default: int colour = what[^1] - '0'; if (Made.Paint(colour)) Powder(SaltProducts.Colours[colour], "ლამაზია!", ""); break;
            }
            Save();
        }

        private void Powder(Color color, string head, string why)
        {
            UIFx.Burst(board, BowlAt + new Vector2(0, 60), color, 10); Juice.Bounce(bowl.transform);
            if (Audible) AmbientAudio.Instance?.Drop(1.4f);
            Say(head, why);
        }

        private void Wet()
        {
            if (Made.Gas <= 0) { Say(Made.Powder ? "უბრალოდ დასველდა" : "ჯამი ცარიელია", Made.Powder ? "ერთ ფხვნილს მეორე აკლია." : ""); if (Audible) AmbientAudio.Instance?.Drop(0.8f); return; }
            Color color = Made.colour < 0 ? Color.white : Color.Lerp(SaltProducts.Colours[Made.colour], Color.white, 0.4f);
            Made.Wet(Lab); over = 1; spill.color = color;
            for (int i = 0; i < 60; i++) UIFx.Bubble(board, BowlAt + new Vector2(UnityEngine.Random.Range(-80, 80), UnityEngine.Random.Range(0, 50)), UnityEngine.Random.Range(16, 44), color, new Vector2(UnityEngine.Random.Range(-90, 90), UnityEngine.Random.Range(60, 260)), UnityEngine.Random.Range(0.8f, 2f));
            if (Audible) AmbientAudio.Instance?.Splash();
            Juice.Bounce(bowl.transform);
            Say("ვაა, ჯამშივე აშუშხუნდა!", "წყალმა ფხვნილები შეახვედრა. ბურთულისთვის ჯამი მშრალი უნდა იყოს.");
        }

        private IEnumerator Press()
        {
            pressing = true;
            var mould = Box("ყალიბი", BowlAt + new Vector2(0, 190), new Vector2(150, 110), Color.white, MouldSprite).rectTransform;
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 0.35f) { mould.anchoredPosition = BowlAt + new Vector2(0, Mathf.Lerp(190, 50, t * t)); yield return null; }
            if (Audible) AmbientAudio.Instance?.Clink(0.7f);
            Made.Press(); Save(); // a kill before this leaves the powder in the bowl
            Juice.Bounce(bowl.transform); UIFx.Burst(board, BowlAt + new Vector2(0, 50), Color.white, 14);
            yield return new WaitForSecondsRealtime(0.25f);
            Destroy(mould.gameObject);
            pressing = false;
            foreach (var bomb in bombs) Juice.Bounce(bomb.transform);
            Say("ორი შუშხუნა!", "");
        }

        /// <summary>A bomb let go on the board: into the water or into the box.</summary>
        private void Bomb(Vector2 at) { if (Over(at, TubAt)) Bathe(); else if (Over(at, BoxAt, 100)) Sell(); }

        public void Bathe()
        {
            if (Busy || !Made.Drop()) return;
            Save();
            fizzGas = Made.gas; fizz = fizzLength = 2.5f + 3 * fizzGas; nextBubble = 0;
            dye = Made.look < 0 ? Clean : (Color)SaltProducts.Colours[Made.look]; dye.a = 0.62f;
            sinking = ReactionWorkbench.Rect(tubSpot, "ბურთულა წყალში", Vector2.zero, Vector2.one * 76, Color.white, BombSprite(Made.look, Made.salted)).rectTransform;
            sinking.SetSiblingIndex(foam.transform.GetSiblingIndex());
            if (Audible) AmbientAudio.Instance?.Splash();
            Say("", "");
        }

        public void Sell()
        {
            if (Kind != Make.Bomb) { SellMade(); return; }
            if (Busy || Made.pieces == 0) return;
            if (!Made.CanSell) { Say(Made.gas > 0 ? "ჯერ ერთი წყალში ვცადოთ" : "ეს არ შუშხუნებს", Made.gas > 0 ? "" : "წყალში ჩააგდე და ნახე, რა აკლია."); return; }
            bool first = Made.sold == 0;
            int coins = Made.Sell();
            GameSaveManager.Instance.Data.chemCoins += coins; Save();
            LabGame.Instance.HUD.Coins(coins); LabGame.Instance.HUD.Refresh();
            AudioManager.Instance?.Coin(); Juice.Bounce(boxSpot); Juice.Sparkle(boxSpot, 10);
            Say("+" + coins + " ქიმქოინი!", first ? "მარიამმა შენი პირველი შუშხუნა იყიდა!" : "");
        }

        private static void Save() => GameSaveManager.Instance.Commit();

        // ------------------------------------------------------------ the tray and the picture

        /// <summary>The tray holds only what makes sense now; it is laid out again when that changes.</summary>
        private void Tray()
        {
            string now = (Made.pieces > 0) + "" + Made.CanSell + Made.Powder + Made.CanSalt(Lab) + Lab.Making + choosing + Kind + State;
            if (now == tray) return;
            tray = now;
            Ui.Clear(scene.Tray); tiles.Clear();
            void Put(string id, string name, Sprite art, Color color, Action act, Vector2 place) => tiles[id] = SaltBench.Tile(scene, name, art, color, act, e => { if (Over(At(e), place)) act(); }, _ => { });
            if (choosing) { ChooseTray(Put); return; }
            if (!Lab.Making) Put("more", "სხვა ნივთი", MoreSprite, Color.white, Choose, Vector2.one * 9999);
            if (Kind != Make.Bomb) { MakeTray(Put); return; }
            if (Made.pieces > 0)
            {
                var bomb = BombSprite(Made.look, Made.salted);
                Put("bath", "წყალში", bomb, Color.white, Bathe, TubAt);
                if (Made.CanSell) Put("sell", "გაყიდვა", CrateSprite, Color.white, Sell, BoxAt);
                return;
            }
            Put("soda", "სოდა", JarSprite(0), Color.white, () => Add("soda"), BowlAt);
            Put("acid", "ლიმონმჟავა", JarSprite(1), Color.white, () => Add("acid"), BowlAt);
            if (!Made.Powder) return;
            string[] names = { "ვარდისფერი", "ლურჯი", "ყვითელი" };
            for (int i = 0; i < names.Length; i++) { string id = "colour" + i; Put(id, names[i], DecorArt.Disc(), SaltProducts.Colours[i], () => Add(id), BowlAt); }
            if (Made.CanSalt(Lab)) Put("salt", "შენი მარილი", SaltLineArt.SaltJar(6), Color.white, () => Add("salt"), BowlAt);
            Put("water", "წყალი", JugSprite, Color.white, () => Add("water"), BowlAt);
            Put("press", "ყალიბი", MouldSprite, Color.white, () => Add("press"), BowlAt);
        }

        private void Advise()
        {
            if (Busy) { guide.Say(null); return; }
            if (choosing || Kind != Make.Bomb) { AdviseMakes(); return; }
            switch (Made.Next)
            {
                case Step.Soda: guide.Say(Made.soda == 0 ? Made.tried > 0 ? "კიდევ გავაკეთოთ! სოდა ჯამში ჩაყარე." : "ჯერ სოდა. ჯამში ჩაყარე!" : "კიდევ ერთხელ სოდა.", Tile("soda"), bowlSpot); break;
                case Step.Acid: guide.Say("ახლა ლიმონმჟავა. ჯამი მშრალი უნდა დარჩეს!", Tile("acid"), bowlSpot); break;
                case Step.Colour: guide.Say("რა ფერი იყოს? აირჩიე!", Tile("colour0"), bowlSpot); break;
                case Step.Press: guide.Say("ახლა ყალიბით დაწნიხე.", Tile("press"), bowlSpot); break;
                case Step.Drop: guide.Say("ერთი წყალში ჩააგდე და ნახე!", Tile("bath"), tubSpot); break;
                case Step.Sell: guide.Say("მეორე მარიამს უნდა. ყუთში ჩადე!", Tile("sell"), boxSpot); break;
                default: // the second bench gives the next idea
                    bool wants = Made.saltedMade == 0 && Made.CanSalt(Lab);
                    guide.Say(wants ? "შენი კრისტალებიც ჩაყარე!" : null, wants ? Tile("salt") : null, bowlSpot); break;
            }
        }

        private void Update()
        {
            var area = scene.Stage.rect;
            board.localScale = Vector3.one * Mathf.Min(area.width / Board.x, area.height / Board.y);
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            Tray(); Fizz(dt); Advise();
            bowl.sprite = BowlSprite(Mathf.Min(3, Made.soda + Made.acid), Made.colour);
            for (int i = 0; i < bombs.Length; i++) { bombs[i].enabled = i < Made.pieces && !pressing; bombs[i].sprite = BombSprite(Made.look, Made.salted); }
            boxSpot.GetComponentInChildren<TMP_Text>().text = Made.CanSell ? "+" + Made.Price : "";
            ShowMakes();
        }

        private void Fizz(float dt)
        {
            over = Mathf.MoveTowards(over, 0, dt / 2.5f); // foam over the bowl's rim after an early fizz
            spill.rectTransform.sizeDelta = new Vector2(over > 0 ? 250 : 0, 130 * Mathf.Sin(Mathf.PI * Mathf.Sqrt(over)));
            bath = Color.Lerp(bath, fizz > 0 ? dye : bath, dt * 1.2f); water.color = bath;
            froth = Mathf.MoveTowards(froth, fizz > 0 ? fizzGas * 46 : lather, dt * (fizz > 0 || lather > 0 ? 40 : 14)); foam.rectTransform.sizeDelta = new Vector2(TubWidth - 14, froth);
            if (fizz <= 0) return;
            fizz -= dt;
            float left = Mathf.Clamp01(fizz / fizzLength), rock = Juice.Calm ? 0 : Mathf.Sin(Time.unscaledTime * 9) * 6 * fizzGas;
            sinking.anchoredPosition = new Vector2(rock, Mathf.Lerp(-74 + Water, -38, Mathf.Clamp01((1 - left) * 5))); sinking.localScale = Vector3.one * Mathf.Sqrt(left);
            if (fizzGas > 0 && (nextBubble -= dt) <= 0)
            {
                nextBubble = 0.03f / fizzGas;
                UIFx.Bubble(tubSpot, sinking.anchoredPosition + new Vector2(UnityEngine.Random.Range(-34, 34), UnityEngine.Random.Range(-10, 30)), UnityEngine.Random.Range(8, 24), Color.Lerp(dye, Color.white, 0.7f), new Vector2(UnityEngine.Random.Range(-40, 40), UnityEngine.Random.Range(70, 170)), 0.8f);
                if (Audible && UnityEngine.Random.value < 0.25f) AmbientAudio.Instance?.Drop(UnityEngine.Random.Range(1.5f, 2.2f));
            }
            if (fizz > 0) return;
            Destroy(sinking.gameObject);
            if (fizzGas <= 0) Say("ჩუმად გაიხსნა", "სოდა და მჟავა ერთად შუშხუნებს. ცალ-ცალკე არც ერთი.");
            else if (fizzGas < 0.9f) Say("იშუშხუნა!", "უფრო ძლიერად გინდა? ორი სოდა და ერთი ლიმონმჟავა სცადე.");
            else { Say("ძლიერად იშუშხუნა!", "წყალში სოდა და მჟავა შეხვდნენ და გაზის ბუშტები გააჩინეს."); Juice.Sparkle(tubSpot, 10); if (Audible) AmbientAudio.Instance?.Sparkle(); }
        }

        private static bool Audible => !GameSaveManager.Instance.Data.effectsOff;
        private void Say(string head, string why) { scene.Headline.text = head; scene.Detail.text = why; }

        // ------------------------------------------------------------ pictures, shared with the room

        private static Color32 Shade(int colour) => colour < 0 ? new Color32(246, 242, 232, 255) : SaltProducts.Colours[colour];
        private static Color32 Dark(Color32 c) => Color32.Lerp(c, new Color32(70, 50, 80, 255), 0.25f);

        internal static Sprite BowlSprite(int heap, int colour) => DecorArt.Paint("product_bowl_" + heap + "_" + colour, 24, 17, p =>
        {
            Color32 powder = Shade(colour), glaze = new Color32(98, 158, 164, 255), light = new Color32(146, 198, 198, 255);
            for (int y = 0; y < heap * 2; y++) { int half = 9 - y - (y > 3 ? 1 : 0); p.Fill(11 - half, 10 + y, 12 + half, 10 + y, RoomArt.Ink); p.Fill(12 - half, 10 + y, 11 + half, 10 + y, y == heap * 2 - 1 ? RoomArt.Ink : powder); }
            if (heap > 0) p.Fill(5, 10, 9, 10, Dark(powder));
            for (int y = 1; y < 10; y++) { int half = y < 3 ? 5 + y : y < 6 ? 7 + (y - 2) / 2 : 9 + (y - 5) / 3; p.Fill(11 - half, y, 12 + half, y, RoomArt.Ink); p.Fill(12 - half, y, 11 + half, y, y > 7 ? light : glaze); p.Fill(9 + half, y, 11 + half, y, Dark(glaze)); }
            p.Fill(7, 0, 16, 0, RoomArt.Ink); p.Fill(0, 9, 23, 9, RoomArt.Ink); p.Fill(1, 8, 22, 8, light);
        }, LabFixtures.PixelsPerUnit);

        internal static Sprite BombSprite(int colour, bool salted, bool small = false) => DecorArt.Paint("product_bomb_" + colour + salted + small, small ? 9 : 19, small ? 9 : 19, p =>
        {
            Color32 body = Shade(colour); float mid = small ? 4 : 9;
            p.Disc(mid, mid, mid + 0.4f, RoomArt.Ink); p.Disc(mid, mid, mid - 0.7f, Dark(body)); p.Disc(mid - (small ? 0.5f : 1), mid + (small ? 0.5f : 1), mid - (small ? 1.4f : 2), body);
            if (small) return;
            p.Fill(5, 13, 7, 14, Color.white); p.Dot(5, 12, Color.white);
            for (int x = 1; x < 18; x++) p.Dot(x, 9, Dark(body)); // the mould's seam
            if (salted) foreach (var (x, y) in new[] { (4, 6), (8, 12), (12, 5), (14, 11), (9, 7), (6, 10), (12, 14) }) p.Fill(x, y, x + 1, y + 1, Color.white);
        }, LabFixtures.PixelsPerUnit);

        /// <summary>0: soda, blue label. 1: citric acid, a lemon on it.</summary>
        internal static Sprite JarSprite(int kind) => DecorArt.Paint("product_jar_" + kind, 11, 15, p =>
        {
            p.Box(0, 0, 10, 11, new Color32(246, 242, 232, 255), RoomArt.Ink); p.Box(1, 11, 9, 14, kind == 0 ? new Color32(74, 122, 178, 255) : new Color32(110, 160, 88, 255), RoomArt.Ink);
            p.Fill(1, 3, 9, 8, kind == 0 ? new Color32(98, 152, 208, 255) : new Color32(246, 212, 84, 255));
            if (kind == 0) p.Fill(3, 5, 7, 6, Color.white); else { p.Disc(5, 5.5f, 2.2f, new Color32(255, 240, 150, 255)); p.Dot(5, 8, new Color32(110, 160, 88, 255)); }
        }, LabFixtures.PixelsPerUnit);

        private static Sprite JugSprite => DecorArt.Paint("product_jug", 16, 16, p =>
        {
            p.Box(1, 0, 11, 15, new Color32(214, 238, 232, 255), RoomArt.Ink); p.Fill(2, 1, 10, 10, new Color32(110, 184, 234, 255)); p.Fill(2, 10, 10, 10, new Color32(190, 226, 246, 255));
            p.Fill(12, 11, 14, 12, RoomArt.Ink); p.Fill(14, 5, 15, 12, RoomArt.Ink); p.Fill(12, 4, 14, 5, RoomArt.Ink); p.Fill(0, 14, 1, 15, RoomArt.Ink);
        }, LabFixtures.PixelsPerUnit);

        private static Sprite MouldSprite => DecorArt.Paint("product_mould", 24, 17, p =>
        {
            p.Box(9, 10, 14, 16, RoomArt.Brass, RoomArt.Ink);
            for (int side = 0; side < 2; side++) { float x = 5.5f + side * 12.5f; p.Disc(x, 5.5f, 5.8f, RoomArt.Ink); p.Disc(x, 5.5f, 4.7f, RoomArt.PaleSteel); p.Disc(x + 0.5f, 4, 3, RoomArt.Steel); }
            p.Box(3, 8, 20, 11, RoomArt.PaleSteel, RoomArt.Ink);
        }, LabFixtures.PixelsPerUnit);

        private static Sprite CrateSprite => DecorArt.Paint("product_crate", 26, 20, p =>
        {
            Color32 wood = new Color32(190, 140, 88, 255), dark = new Color32(150, 104, 60, 255);
            p.Box(0, 0, 25, 16, wood, RoomArt.Ink); p.Fill(1, 5, 24, 5, dark); p.Fill(1, 11, 24, 11, dark); p.Fill(2, 17, 23, 19, RoomArt.Ink); p.Fill(3, 17, 22, 18, dark);
            p.Disc(12.5f, 8, 4.6f, RoomArt.Ink); p.Disc(12.5f, 8, 3.6f, new Color32(239, 194, 102, 255)); p.Fill(12, 6, 13, 10, dark);
        }, LabFixtures.PixelsPerUnit);

        private static Sprite FoamSprite => DecorArt.Paint("product_foam", 60, 12, p =>
        {
            p.Fill(0, 0, 59, 5, Color.white);
            for (int i = 0; i < 9; i++) p.Disc(3 + i * 6.7f, 5 + i * 5 % 4 * 0.6f, 4, i % 2 == 0 ? Color.white : (Color)new Color32(232, 240, 246, 255));
        }, LabFixtures.PixelsPerUnit);
    }
}
