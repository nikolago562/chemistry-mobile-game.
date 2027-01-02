using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Piece = ChemistryGame.GlassTable.Piece;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Spot = ChemistryGame.SaltLead.Spot;

namespace ChemistryGame
{
    /// <summary>
    /// The compact lab of a new game (Chapter 9.2): plain tables that can be moved, a catalogue, a shelf with what is made, and one customer
    /// at a time. The rules are in <see cref="GlassLab"/>.
    /// </summary>
    public sealed partial class GlassRoom : MonoBehaviour
    {
        public const string Area = "plain";
        public static GlassRoom Instance { get; private set; }
        public static bool Inside => Instance != null && LabGame.Instance != null && LabGame.Instance.Areas != null && LabGame.Instance.Areas.Current == Area;
        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static GlassLab Lab => Data.plain;
        private const float Unit = 1f / LabFixtures.PixelsPerUnit;
        private static readonly Vector2 StoreAt = new Vector2(-2.9f, 4.1f), GoodsAt = new Vector2(4.75f, 4);
        private static readonly Vector2 DoorAt = new Vector2(0, 3.4f);

        /// <summary>One table as it stands in the room, with what is on it in small.</summary>
        private sealed class View
        {
            public Transform Root; public SortingGroup Group; public SpriteRenderer Wood, Glow;
            public readonly SpriteRenderer[] Vessels, Burners, Filters, Flames, Ghosts, Sparks;
            public View(int places) { Ghosts = new SpriteRenderer[places]; Sparks = new SpriteRenderer[places]; Vessels = new SpriteRenderer[places]; Burners = new SpriteRenderer[places]; Filters = new SpriteRenderer[places]; Flames = new SpriteRenderer[places]; }
        }
        private LabGame game;
        private Transform room;
        private readonly List<View> views = new List<View>();
        private readonly SpriteRenderer[] goods = new SpriteRenderer[9];
        private SpriteRenderer board, cat; private int hour = -1;
        /// <summary>Nobody new comes after dark; only the very first customer is never kept away.</summary>
        private static bool Calm => LabAtmosphere.Night && Lab.Served > 0;
        private static readonly Vector2 BoxAt = new Vector2(6.3f, 3.6f);
        private SchoolNPC guest; private bool leaving, walking;
        /// <summary>The customer in the room, or null; for checks.</summary>
        public SchoolNPC Guest => leaving ? null : guest;

        /// <summary>Where the first table is used from, in the room.</summary>
        public static Vector2 TableUse { get { var s = Lab.stands[Lead(Data.chemCoins).at == Spot.Workshop ? Useful() : 0]; return GlassLab.Front(new Vector2(s.x, s.y)); } }
        private static int Useful() { for (int i = 0; i < Lab.stands.Count; i++) { var t = Lab.stands[i].table; for (int p = 0; p < t.places.Length; p++) if (t.Ready(p) != Recipe.None) return i; } if (Lab.Waiting is GlassLab.Order order) for (int i = 0; i < Lab.stands.Count; i++) if (Lab.stands[i].table.recipe == order.Want) return i; return 0; }

        public static string Who(GlassLab.Order order) => Classmates.Get(order.Who).Name;

        /// <summary>What is useful now, for the arrow and the teacher: always one short thing.</summary>
        public static (Spot at, string text) Lead(int coins)
        {
            var order = Lab.Waiting; var wish = Lab.Wished();
            if (order != null && !Lab.heard && !Lab.CanServe) return (Spot.Guest, Who(order) + " გელოდება. ჰკითხე, რა უნდა!");
            if (Lab.CanServe) return (Spot.Guest, "მზადაა! " + Who(order) + " გელოდება. მიუტანე!");
            if (order == null && Lab.Served > 0 && Lab.Starting) return (Spot.Store, "კატალოგში ქილა იყიდე: ახალ რეცეპტს გახსნის!");
            if (Lab.AnyFilled) return (Spot.Goods, "დაფის შეკვეთა მზადაა! თაროსთან მიდი და გააგზავნე.");
            if (LabAtmosphere.Night && Lab.Served > 0) return Lab.Boxed == 0 && Spare() ? (Spot.Goods, "ძილის წინ ზედმეტი ნივთები ყუთში ჩადე: ღამით გაიყიდება!") : (Spot.Sofa, Lab.AnyToday && !Lab.dreamt[(int)Lab.Pillow] ? "დაღამდა. დაიძინე: ახალი სიზმარი გელოდება!" : "დაღამდა. დაისვენე, ხვალ ახალი დღეა!");
            if (Lab.WishPrice > 0 && Lab.Served > 0 && coins >= Lab.WishPrice) return (Spot.Store, !Lab.bought ? "შენი პირველი ქიმქოინებია! კატალოგში ახალი ჭურჭელი აირჩიე." : wish != Piece.None && GlassLab.Price(wish) == Lab.WishPrice ? "კატალოგში ახალ ჭურჭელზე უკვე გეყოფა!" : "კატალოგში „" + GlassStore.PageName(Lab.WishedStuff()) + "“ ნახე: " + GlassGuide.Name(Lab.WishedStuff()) + " უკვე შეგიძლია იყიდო!");
            if (Lab.WishPrice == 0 && System.Array.TrueForAll(Lab.grades, g => g == 0) && coins >= 60) return (Spot.Store, "კატალოგში უკეთესი ჭურჭელიც არის. ნახე!");
            if (!Lab.sent && Lab.Served > 2 && Spare()) return (Spot.Goods, "ზედმეტი ნივთი გაქვს. თაროსთან ყუთში ჩადე: ღამით გაიყიდება!");
            if (order == null) for (var one = Recipe.Crystals; one <= GlassTable.Last; one++) if (Lab.Made(one) == 0 && Lab.Served > 0 && Lab.CanMake(one)) return (Spot.Workshop, "ახალი რეცეპტი მაგიდასთან გელოდება: " + GlassGuide.Name(one) + "!");
            if (!Lab.look.seen && Urge(coins)) return (Spot.Store, "ლაბორატორია შენებურად მორთე! კატალოგში „მორთვა“ აირჩიე.");
            if (!Lab.look.sky && !Lab.look.skySeen && order == null && coins >= GlassLab.SkyPrice) return (Spot.Store, "შორეულ მიზანზეც გეყოფა! კატალოგში „მორთვა“ აირჩიე და შუშის სახურავი ნახე.");
            return (Spot.Workshop, order == null ? "მაგიდასთან მიდი და რამე გააკეთე!" : "მაგიდასთან მიდი: " + GlassGuide.Name(order.Want) + " გავაკეთოთ!");
        }

        /// <summary>Time to hear that the lab can be changed: some customers came, and there is money nothing else waits for.</summary>
        public static bool Urge(int coins) => Lab.Served >= 5 && coins >= 80 && Lab.Waiting == null;
        private static bool Spare() { for (int i = 1; i < Lab.stock.Length; i++) if (Lab.stock[i] > 1) return true; return false; }

        public static void Build(LabGame game, Transform room)
        {
            var self = room.gameObject.AddComponent<GlassRoom>(); self.game = game; self.room = room; Instance = self; const float wall = SchoolAreas.BackWall;
            self.Stand("წიგნების თარო", new Vector2(-5.7f, 4), RoomArt.Cabinet(0, books: true), new Vector2(1.9f, 0.6f)); self.Stand("სავარძელი", new Vector2(5.3f, -2.8f), RoomArt.Sofa, new Vector2(2.2f, 0.6f));
            self.Stand("კატალოგი", StoreAt, CatalogueSprite, new Vector2(1.3f, 0.4f));
            WorldInteractable.Create(room, GlassLab.StoreUse, new Vector2(2, 1.3f), 2.9f, () => "[E] კატალოგი", () => GlassStore.Open(), null, Glow.Equipment, () => Lead(Data.chemCoins).at == Spot.Store);
            self.Stand("მზა ნივთები", GoodsAt, GoodsSprite, new Vector2(2.3f, 0.5f));
            self.board = LaboratoryArt.Draw(room, "შეკვეთების დაფა", new Vector2(GoodsAt.x - 0.35f, wall + 1.75f), GlassArt.Notes(0), -288); self.Stand("გასაყიდი ყუთი", BoxAt, GlassArt.SaleBox, new Vector2(1, 0.35f));
            WorldInteractable.Create(room, GlassLab.GoodsUse, new Vector2(3, 1.3f), 2.9f, () => "[E] თარო და შეკვეთები", GlassShelf.Open, null, Glow.Equipment, () => Lead(Data.chemCoins).at == Spot.Goods);
            for (int i = 0; i < self.goods.Length; i++) { self.goods[i] = LaboratoryArt.Draw(room, "მზა ნივთი", GoodsAt + (i < 5 ? new Vector2(-0.94f + i * 0.47f, 1.06f) : new Vector2((i < 7 ? -0.56f : 0.52f) + (i % 2 == 1 ? -0.24f : 0.24f), 0.17f)), null, Order(GoodsAt.y) + 1); if (i >= 5) self.goods[i].transform.localScale = Vector3.one * 0.72f; }
            LaboratoryArt.Draw(room, "კნუტის ლოგინი", new Vector2(-5.05f, -2.75f), Kitten.BedSprite(true), -290); self.cat = LaboratoryArt.Draw(room, "კნუტი", new Vector2(-5.05f, -2.6f), Kitten.Picture(1, 3), -289); var purr = self.cat.transform; WorldInteractable.Create(room, new Vector2(-5.05f, -2.7f), new Vector2(2.2f, 1.5f), 1.5f, () => "[E] მოფერება", () => { Emotes.Show(purr, EmoteKind.Heart, 0, 1.1f); Juice.Sparkle(purr, 6); if (!Data.effectsOff) AmbientAudio.Instance?.Drop(1.5f); }, () => self.cat.enabled, Glow.Optional);
            LabAtmosphere.Instance?.AddWindow(room, new Vector2(-2.9f, wall + 2.4f), new Vector2(1.8f, 1.5f));
            self.Tables(); self.BuildLook(); self.Update();
        }
        private void OnDestroy() { if (Instance == this) Instance = null; }

        /// <summary>Everything here sorts by where its feet are, like the player.</summary>
        private static int Order(float y) => -50 - Mathf.RoundToInt(y * 10);
        private void Stand(string name, Vector2 at, Sprite sprite, Vector2 foot) { LaboratoryArt.Draw(room, name, at, sprite, Order(at.y)); AcademyArt.ContactShadow(room, at, foot.x + 0.3f, -298); SchoolAreas.Solid(room, at + new Vector2(0, foot.y / 2), foot); }

        // ------------------------------------------------------------ tables

        /// <summary>Builds the tables that are missing and puts all where the save says.</summary>
        public void Tables()
        {
            for (int i = 0; i < Lab.stands.Count; i++)
            {
                int index = i, size = Lab.stands[i].table.places.Length; float wide = Lab.Span(i); if (i < views.Count) { if (views[i].Vessels.Length == size) continue; Destroy(views[i].Root.gameObject); }
                var v = new View(size) { Root = new GameObject("უბრალო მაგიდა").transform }; v.Root.SetParent(room, false); if (i < views.Count) views[i] = v; else views.Add(v);
                AcademyArt.ContactShadow(v.Root, Vector2.zero, wide + 0.2f, -298); SchoolAreas.Solid(v.Root, new Vector2(0, GlassLab.Deep / 2), new Vector2(wide, GlassLab.Deep));
                var top = new GameObject("მაგიდა").transform; top.SetParent(v.Root, false); v.Group = top.gameObject.AddComponent<SortingGroup>(); v.Wood = LaboratoryArt.Draw(top, "ხე", Vector2.zero, GlassArt.Room(size > GlassTable.Places, Look.Shown(GlassLook.Kind.Wood, i)), 0);
                for (int p = 0; p < size; p++)
                {
                    var at = new Vector2((p - (size - 1) / 2f) * 25 * Unit, 26 * Unit); v.Burners[p] = LaboratoryArt.Draw(top, "სანთურა", at, null, 1); v.Vessels[p] = LaboratoryArt.Draw(top, "ჭურჭელი", at, null, 3); v.Filters[p] = LaboratoryArt.Draw(top, "ფილტრი", at, null, 4);
                    v.Flames[p] = LaboratoryArt.Draw(top, "ალი", at + new Vector2(0, 3 * Unit), GlassArt.Flame(0), 2); v.Flames[p].transform.localScale = Vector3.one * 0.22f; v.Flames[p].enabled = false;
                    v.Ghosts[p] = LaboratoryArt.Draw(v.Root, "მინა სიბნელეში", at, null, 12); v.Sparks[p] = LaboratoryArt.Draw(v.Root, "ალი სიბნელეში", at, null, 13); v.Sparks[p].transform.localScale = Vector3.one * 0.22f; v.Ghosts[p].enabled = v.Sparks[p].enabled = false;
                }
                v.Glow = LaboratoryArt.Draw(v.Root, "ალის შუქი", new Vector2(0, 1.6f), DecorArt.Soft(), 10); v.Glow.transform.localScale = new Vector3(wide * 0.75f, 2.4f, 1);
                WorldInteractable.Create(v.Root, new Vector2(0, -0.6f), new Vector2(wide - 0.2f, 1.3f), wide / 2 + 0.2f, () => "[E] ჩემი მაგიდა", () => GlassBench.Open(index), null, Glow.Equipment, () => Lead(Data.chemCoins).at == Spot.Workshop && Useful() == index);
            }
            for (int i = 0; i < views.Count; i++) Place(i, new Vector2(Lab.stands[i].x, Lab.stands[i].y), true);
        }
        /// <summary>Shows a table somewhere, red where it cannot stay.</summary>
        public void Place(int i, Vector2 at, bool good) { views[i].Root.localPosition = at; views[i].Group.sortingOrder = Order(at.y); views[i].Wood.color = good ? Color.white : new Color(1, 0.5f, 0.46f); }
        public Vector2 World(Vector2 local) => (Vector2)room.position + local;
        public Vector2 Local(Vector2 world) => world - (Vector2)room.position;
        /// <summary>Nobody ends up inside a table that was put on them.</summary>
        public void StepOut()
        {
            var body = game.player.GetComponent<Rigidbody2D>();
            for (int i = 0; i < Lab.stands.Count; i++) { var s = Lab.stands[i]; var feet = Local(body.position) - new Vector2(s.x, s.y); if (Mathf.Abs(feet.x) < Lab.Span(i) / 2 + 0.45f && feet.y > -0.4f && feet.y < GlassLab.Deep + 0.35f) { body.position = World(GlassLab.Front(new Vector2(s.x, s.y))); return; } }
        }

        // ------------------------------------------------------------ every frame

        private void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f); bool night = LabAtmosphere.Night;
            for (int i = 0; i < Lab.stands.Count && i < views.Count; i++) // for a moment another save may be loaded already
            {
                var table = Lab.stands[i].table; if (GlassBench.Current == null || GlassBench.At != i) { table.Step(dt); table.News.Clear(); }
                var v = views[i]; float fire = 0;
                for (int p = 0; p < v.Vessels.Length; p++)
                {
                    var one = table.places[p]; v.Burners[p].sprite = one.burner ? GlassArt.Mini(Piece.Burner) : null; v.Filters[p].sprite = one.filter ? GlassArt.Mini(Piece.Filter) : one.clips ? GlassArt.Mini(Piece.Clips) : null; fire = Mathf.Max(fire, table.Shine(p) * 0.8f); v.Vessels[p].color = one.vessel == Piece.Lamp && one.flow > 0.02f ? new Color(1, 0.9f, 0.45f) : Color.white; v.Vessels[p].sprite = one.vessel == Piece.None ? null : GlassArt.Mini(one.vessel);
                    v.Vessels[p].transform.localPosition = v.Burners[p].transform.localPosition + new Vector3(0, one.burner ? 9 * Unit : 0); bool lit = one.burner && one.flame > 0; v.Flames[p].enabled = lit; if (lit) { fire = Mathf.Max(fire, one.flame); v.Flames[p].sprite = GlassArt.Flame(Juice.Calm ? 0 : (int)(Time.time * 9) % 3); }
                }
                v.Glow.color = new Color(1, 0.66f, 0.3f, fire * (night ? 0.5f : 0.2f));
            }
            // One of every kind and nothing twice, the newest kinds on top: the window tells how many there are.
            int shown = 0; for (int k = Lab.stock.Length - 1; k > 0 && shown < goods.Length; k--) if (Lab.stock[k] > 0) goods[shown++].sprite = GlassArt.Good((Recipe)k); for (; shown < goods.Length; shown++) goods[shown].sprite = null;
            Looks(dt); cat.enabled = !night; if (Data.profileCompleted) Evening();
            if (Data.profileCompleted && !Calm && Lab.Post(dt)) { GameSaveManager.Instance.Commit(); if (Inside && !Data.effectsOff) AmbientAudio.Instance?.SetDown(1.4f); } int notes = 0; for (int i = 0; i < GlassLab.Board; i++) if (Lab.Posted(i) != null) notes++; board.sprite = GlassArt.Notes(notes);
            if (game != null && Data.profileCompleted) Guests();
        }

        /// <summary>A word when the evening and when the night begins, on the first days only.</summary>
        private void Evening()
        {
            int now = Mathf.FloorToInt(Data.saltLab.Hour), before = hour; hour = now; if (before < 0 || now == before || now < before || Data.saltLab.day > 2) return;
            if (before < 18 && now >= 18) game.HUD.Notify("მოსაღამოვდა. ყუთში ჩადებული ღამით გაიყიდება."); else if (before < 21 && now >= 21) game.HUD.Notify("დაღამდა. საათსაც შეგიძლია შეეხო და დაიძინო.");
        }

        private void Guests()
        {
            bool came = Inside && !leaving && !ScreenFade.Busy && !Calm && Lab.Visit(Time.deltaTime);
            if (Lab.guest > 0 && guest == null)
            {
                var order = Lab.Waiting; guest = SchoolNPC.Spawn(game, LabSchool.Customer(order.Who, Area, GlassLab.GuestAt)); guest.Talked = Talk; guest.Wanted = () => leaving || guest.Talking ? null : GlassArt.Good(order.Want);
                guest.transform.SetParent(room, true); // away with the room
                if (came) { guest.transform.position = World(DoorAt); if (!Data.effectsOff) AmbientAudio.Instance?.Door(); GameSaveManager.Instance.Commit(); }
            }
            if (guest == null) return; if (guest.TryGetComponent<SortingGroup>(out var group)) group.sortingOrder = Order(guest.transform.position.y - room.position.y);
            if (leaving && !game.Dialogue.IsOpen && !walking) { walking = true; Emotes.Show(guest.transform, EmoteKind.Heart); guest.Walk(DoorAt); } // also when the talk was closed early
            if (walking && guest.Arrived) { Destroy(guest.gameObject); guest = null; leaving = walking = false; }
        }

        private void Talk(SchoolNPC npc)
        {
            if (leaving || Lab.Waiting == null) return; var order = Lab.Waiting; var dialogue = game.Dialogue;
            dialogue.Converse(npc, npc.Def.Name, () =>
            {
                bool heard = Lab.heard; if (!heard) { Lab.heard = true; Lab.Suit(order.Want); GameSaveManager.Instance.Commit(); }
                string back = Lab.Helped(order) ? GlassLab.After(order) : null; // whoever was helped before tells what came of it
                var words = heard ? new[] { order.Ask } : back != null ? new[] { back, order.Ask } : new[] { order.Ask, order.Why };
                if (!Lab.CanServe) { dialogue.Line(dialogue.End, words); return; }
                void Ready() => dialogue.Offer(GlassGuide.Name(order.Want) + ": მომცემ?", ("მივცეთ (+" + Lab.Pay + ")", () => Give(order)), ("მერე", dialogue.End));
                if (heard) Ready(); else dialogue.Line(Ready, words);
            });
        }
        private void Give(GlassLab.Order order)
        {
            if (!Lab.Give(ref Data.chemCoins)) { game.Dialogue.End(); return; } GameSaveManager.Instance.Commit(); AudioManager.Instance?.Coin(); if (!Data.effectsOff) AmbientAudio.Instance?.Sparkle(); game.HUD.Refresh(); leaving = true;
            game.Dialogue.Line(game.Dialogue.End, order.Thanks);
        }

        // ------------------------------------------------------------ art


        /// <summary>A wooden stand with the open catalogue on it: a flask on one page, a dish on the other.</summary>
        private static Sprite CatalogueSprite => DecorArt.Paint("glass_catalogue", 34, 42, p =>
        {
            Color32 wood = new Color32(150, 96, 60, 255), light = new Color32(204, 148, 92, 255), page = new Color32(250, 238, 208, 255), blue = new Color32(98, 164, 196, 255), line = new Color32(196, 172, 136, 255);
            p.Box(14, 0, 19, 22, wood, RoomArt.Ink); p.Box(7, 0, 26, 4, wood, RoomArt.Ink); p.Fill(8, 3, 25, 3, light);
            p.Box(0, 20, 33, 41, wood, RoomArt.Ink); p.Fill(1, 39, 32, 40, light); p.Box(2, 22, 17, 38, page, RoomArt.Ink); p.Box(16, 22, 31, 38, page, RoomArt.Ink);
            p.Disc(9, 28, 3.2f, blue); p.Fill(8, 31, 10, 35, blue); p.Fill(20, 28, 28, 30, blue); p.Fill(21, 27, 27, 27, blue); for (int y = 32; y < 37; y += 2) p.Fill(20, y, 28, y, line); p.Fill(5, 24, 13, 24, line);
        }, LabFixtures.PixelsPerUnit);
        /// <summary>A low shelf for what is made and waits for someone.</summary>
        private static Sprite GoodsSprite => DecorArt.Paint("glass_goods", 58, 28, p =>
        {
            Color32 wood = new Color32(166, 106, 66, 255), light = new Color32(228, 172, 110, 255), deep = new Color32(108, 64, 44, 255);
            p.Box(0, 0, 57, 23, wood, RoomArt.Ink); p.Box(4, 3, 27, 18, deep, RoomArt.Ink); p.Box(30, 3, 53, 18, deep, RoomArt.Ink); p.Box(0, 21, 57, 27, light, RoomArt.Ink); p.Fill(1, 26, 56, 26, new Color32(248, 204, 144, 255));
        }, LabFixtures.PixelsPerUnit);
    }
}
