#if UNITY_EDITOR || CHEMLAB_DEV
using System;
using System.Collections;
using UnityEngine;
using Kind = ChemistryGame.Workshop.Kind;

namespace ChemistryGame
{
    /// <summary>
    /// Developer-only: starts beside any Chapter 6 feature with what it needs in hand. It plays in a save folder of its own
    /// (<see cref="ConnectedLab.Testing"/>), so the player's own game is never written to; a relaunch is back in that one.
    /// </summary>
    public static class DevTests
    {
        public sealed class Test { public bool Compact; public string Name, Room; public Action<GameSaveData, Workshop> Set; public Func<Vector2> At; }

        public static readonly Test[] All =
        {
            new Test { Compact = true, Name = "შუშის სახურავი: ყიდვა", Room = GlassRoom.Area, At = () => GlassLab.StoreUse, Set = (data, shop) => { Learnt(data); Stocked(data); data.chemCoins = 2600; } },
            new Test { Compact = true, Name = "შუშის სახურავი: საღამო", Room = GlassRoom.Area, At = () => new Vector2(1.6f, -2.5f), Set = (data, shop) => { Learnt(data); Stocked(data); Dressed(data); data.plain.look.sky = true; data.saltLab.dayTime = SaltLab.DaySeconds * 0.94f; } },
            new Test { Compact = true, Name = "9.8: საპონი და ბუშტები", Room = GlassRoom.Area, At = () => GlassRoom.TableUse, Set = (data, shop) => { Learnt(data); data.plain.stock[2] = data.plain.stock[5] = 4; data.plain.stands[0].table.recipe = GlassTable.Recipe.Soap; } },
            new Test { Compact = true, Name = "9.8: დამხმარეები", Room = GlassRoom.Area, At = () => GlassRoom.TableUse, Set = (data, shop) => { Learnt(data); Stocked(data); for (var one = GlassLab.Upgrade.Stir; one <= GlassLab.Upgrade.Fan; one++) data.plain.grades[(int)one] = 1; data.plain.stands[0].table.recipe = GlassTable.Recipe.Bomb; } },
            new Test { Compact = true, Name = "9.7: მორთე შენებურად", Room = GlassRoom.Area, At = () => GlassLab.StoreUse, Set = (data, shop) => { Learnt(data); Stocked(data); data.chemCoins = 3000; } },
            new Test { Compact = true, Name = "9.7: მეორე ოთახი", Room = GlassRoom.Area, At = () => GlassRoom.TableUse, Set = (data, shop) => { Learnt(data); Stocked(data); Dressed(data); } },
            new Test { Compact = true, Name = "9.6: საღამო და ძილი", Room = GlassRoom.Area, At = () => GlassLab.GoodsUse, Set = (data, shop) => { Learnt(data); Stocked(data); data.plain.sold[2] = 3; Dreamy(data); data.saltLab.dayTime = SaltLab.DaySeconds * 0.72f; } },
            new Test { Compact = true, Name = "9.6: ღამე და სიზმარი", Room = Bedroom.Area, At = () => Bedroom.BedUse, Set = (data, shop) => { Learnt(data); Stocked(data); data.plain.sold[2] = 3; Dreamy(data); var lab = data.plain; foreach (int k in new[] { 1, 2, 3, 7 }) lab.ToBox((GlassTable.Recipe)k); data.saltLab.dayTime = SaltLab.DaySeconds * 0.94f; } },
            new Test { Compact = true, Name = "9.6: ყველა სიზმარი", Room = Bedroom.Area, At = () => Bedroom.BedUse, Set = (data, shop) => { Learnt(data); Dreamy(data); for (int i = 1; i < data.plain.dreamt.Length; i++) data.plain.dreamt[i] = true; } },
            new Test { Compact = true, Name = "9.5: სკოლა თავიდან", Room = SchoolHouse.Area, At = () => SchoolHouse.Use(SaltLead.Spot.Tasks), Set = (data, shop) => { Learnt(data); Stocked(data); } },
            new Test { Compact = true, Name = "9.5: ყველა ატომი", Room = SchoolHouse.Area, At = () => SchoolHouse.Use(SaltLead.Spot.Atoms), Set = (data, shop) => { Learnt(data); Stocked(data); var work = data.plain.school; work.seen = true; work.steps[0] = 7; } },
            new Test { Compact = true, Name = "9.5: ვიტრინა და კითხვა", Room = "hallway", At = () => SchoolHouse.Use(SaltLead.Spot.Case), Set = (data, shop) => { Learnt(data); Stocked(data); data.plain.school.seen = true; } },
            new Test { Compact = true, Name = "9.5: ეზო დილით", Room = SchoolAreas.Courtyard, At = () => SchoolHouse.Use(SaltLead.Spot.Bush), Set = (data, shop) => { Learnt(data); Stocked(data); var work = data.plain.school; work.seen = true; work.watered = 3; work.guess = 2; work.bushDay = work.nailDay = data.saltLab.day - 1; } },
            new Test { Compact = true, Name = "9.5: ჟანგბადი და ცხელი ყინული", Room = GlassRoom.Area, At = () => new Vector2(0, -1), Set = (data, shop) => { Learnt(data); Stocked(data); data.plain.school.seen = true; data.plain.school.steps[0] = 6; data.plain.stands[0].table.recipe = GlassTable.Recipe.Oxygen; } },
            new Test { Compact = true, Name = "9.4: დენი და ლითონები", Room = GlassRoom.Area, At = () => new Vector2(0, -1), Set = (data, shop) => { Learnt(data); Stocked(data); data.plain.owned[(int)GlassTable.Piece.Battery] = 0; data.plain.stands[0].table.recipe = GlassTable.Recipe.Metal; } },
            new Test { Compact = true, Name = "9.4: ორმაგი მაგიდა", Room = GlassRoom.Area, At = () => new Vector2(0, -1), Set = (data, shop) => { Learnt(data); Stocked(data); var lab = data.plain; int coins = 1000; lab.BuyWide(ref coins); for (int i = 1; i < lab.owned.Length; i++) lab.owned[i] = lab.Most((GlassTable.Piece)i); lab.stands[0].table.recipe = GlassTable.Recipe.Key; } },
            new Test { Compact = true, Name = "9.3: ათივე რეცეპტი", Room = GlassRoom.Area, At = () => new Vector2(0, -1), Set = (data, shop) => Learnt(data) },
            new Test { Compact = true, Name = "9.3: შეკვეთები და ყუთი", Room = GlassRoom.Area, At = () => GlassLab.GoodsUse, Set = (data, shop) => { Learnt(data); var lab = data.plain; for (int i = 1; i < lab.stock.Length; i++) lab.stock[i] = 2; lab.sold[2] = 3; for (int i = 0; i < GlassLab.Board; i++) { lab.jobWait = 0; lab.Post(0); } } },
            new Test { Compact = true, Name = "9.3: წიგნი იხსნება", Room = GlassRoom.Area, At = () => new Vector2(0, -1), Set = (data, shop) => { Everything(data); var lab = data.plain; lab.Learn(GlassTable.Recipe.PureWater, false); lab.Learn(GlassTable.Recipe.Crystals, false); } },
            new Test { Compact = true, Name = "9.2: ახალი დასაწყისი", Room = GlassRoom.Area, At = () => new Vector2(0, -1), Set = (data, shop) => data.chemCoins = 0 },
            new Test { Compact = true, Name = "9.2: მთელი ჭურჭელი", Room = GlassRoom.Area, At = () => new Vector2(0, -1), Set = (data, shop) => Everything(data) },
            new Test { Compact = true, Name = "9.2: საღამო მაგიდასთან", Room = GlassRoom.Area, At = () => new Vector2(0, -1), Set = (data, shop) => { Everything(data); data.saltLab.dayTime = SaltLab.DaySeconds * 0.69f; } },
            new Test { Compact = true, Name = "9.2: ღამე მაგიდასთან", Room = GlassRoom.Area, At = () => new Vector2(0, -1), Set = (data, shop) => { Everything(data); data.saltLab.dayTime = SaltLab.DaySeconds * 0.94f; } },
            new Test { Name = "ჭკნობადი ნერგები", Room = "greenhouse", At = Planter, Set = (data, shop) => { shop.planter = 0; shop.sown = shop.harvests = 0; shop.wick = new Workshop.Strip(); } },
            new Test { Name = "ზოლების შედარება", Room = Workshop.Area, At = () => Table(Kind.Strips), Set = (data, shop) => { shop.planter = Workshop.Asked; shop.sown = shop.harvests = 0; shop.wick = new Workshop.Strip(); shop.holders = 1; shop.Add(Kind.Strips); } },
            new Test { Name = "მწიფე მოსავალი", Room = "greenhouse", At = Planter, Set = (data, shop) => { shop.harvests = 0; shop.crop = Workshop.Loofah; shop.grown = 1; } },
            new Test { Name = "ჟონვის ცდა", Room = Workshop.Area, At = () => Table(Kind.Reactor), Set = (data, shop) => { shop.rubber = shop.fittings = 2; shop.jars = 2; } },
            new Test { Name = "გადამრთველი", Room = Workshop.Area, At = () => Table(Kind.Switch), Set = (data, shop) => { shop.switches = 1; shop.Add(Kind.Switch); } },
            new Test { Name = "გამანაწილებელი", Room = Workshop.Area, At = () => Table(Kind.Source), Set = (data, shop) => shop.shared = false },
            new Test { Name = "მესამე გასასვლელი", Room = Workshop.Area, At = () => Table(Kind.Hub), Set = (data, shop) => { shop.shared = false; shop.outlets = 1; shop.Stow(Workshop.Item.Outlet); shop.Add(Kind.Hub); } },
            new Test { Name = "მიწის ნაკრები", Room = Workshop.Area, At = () => WorkshopRoom.RackUse, Set = (data, shop) => shop.plan = Workshop.Aim.Soil },
            new Test { Name = "რეზინის ღუმელი", Room = Workshop.Area, At = () => WorkshopRoom.OvenUse, Set = (data, shop) => { shop.plan = Workshop.Aim.Rubber; shop.Add(Kind.Hub); } },
            new Test { Name = "მოლეკულები", Room = Workshop.Chamber, At = () => MoleculeRoom.Use, Set = (data, shop) => { shop.plan = Workshop.Aim.Rubber; shop.bands = 14; shop.Add(Kind.Hub); } },
            new Test { Name = "გამოფენა", Room = "exhibition", At = () => WorkshopFair.StageUse, Set = (data, shop) => shop.switches = 1 },
            new Test { Name = "გამოფენა: გამანაწილებელი", Room = "exhibition", At = () => WorkshopFair.StageUse, Set = (data, shop) => { shop.mounted = true; shop.showed = 1; shop.medal = 2; shop.Add(Kind.Hub); } },
            new Test { Name = "პრიზის არჩევა", Room = "exhibition", At = () => WorkshopFair.StageUse, Set = (data, shop) => { shop.showed = 1; shop.medal = 1; } },
            new Test { Name = "სამივე პრიზი", Room = Workshop.Area, At = () => Table(Kind.Reactor), Set = (data, shop) => { shop.showed = 1; shop.medal = 2; shop.perks = Workshop.AllPerks; shop.jars = 2; } },
            new Test { Name = "ეზოს კუთხე", Room = SchoolAreas.Courtyard, At = Yard, Set = (data, shop) => { shop.rubber = 2; shop.holders = shop.loofah = 2; } },
            new Test { Name = "კნუტის აყვანა", Room = SchoolAreas.Courtyard, At = Yard, Set = (data, shop) => shop.corner = 7 },
            new Test { Name = "ოთახი და კნუტი", Room = Bedroom.Area, At = () => Bedroom.StartAt, Set = (data, shop) => { shop.corner = 7; shop.pet = 1; } },
        };
        private static Vector2 Planter() => GreenhousePlanter.At + new Vector2(0, -0.8f);
        private static Vector2 Yard() => LabCorner.UseAt[Workshop.Bowl] + new Vector2(0, -0.2f);
        /// <summary>One of every piece, as if the catalogue had been bought through, and enough for a second table.</summary>
        private static void Everything(GameSaveData data)
        {
            var lab = data.plain; for (int i = 1; i < lab.owned.Length; i++) lab.owned[i] = GlassTable.Stock((GlassTable.Piece)i); lab.bought = true; data.chemCoins = 200;
        }
        /// <summary>A few things made today, to dream of.</summary>
        /// <summary>A lab that somebody has already made their own, with the second room and a burning flame on every table.</summary>
        public static void Dressed(GameSaveData data)
        {
            var lab = data.plain; var look = lab.look; int coins = 9999; lab.BuyWing(ref coins); while (lab.stands.Count < 3 && lab.BuyTable(ref coins)) { } for (int i = 0; i < look.bought.Length; i++) look.bought[i] = ~0; data.chemCoins = 1500; look.seen = true;
            foreach (var (kind, place, one) in new[] { (GlassLook.Kind.Wall, 0, 5), (GlassLook.Kind.Wall, 1, 7), (GlassLook.Kind.Floor, 0, 6), (GlassLook.Kind.Floor, 1, 1), (GlassLook.Kind.Wood, 0, 2), (GlassLook.Kind.Wood, 1, 3), (GlassLook.Kind.Wood, 2, 5), (GlassLook.Kind.Light, 0, 3), (GlassLook.Kind.Light, 1, 4), (GlassLook.Kind.Rug, 0, 1), (GlassLook.Kind.Rug, 1, 4), (GlassLook.Kind.Garland, 0, 1), (GlassLook.Kind.Garland, 1, 4), (GlassLook.Kind.Hang, 0, 3), (GlassLook.Kind.Hang, 1, 2), (GlassLook.Kind.Hang, 2, 4), (GlassLook.Kind.Hang, 3, 9), (GlassLook.Kind.Hang, 4, 7), (GlassLook.Kind.Stand, 0, 7), (GlassLook.Kind.Stand, 1, 2), (GlassLook.Kind.Stand, 2, 8), (GlassLook.Kind.Stand, 3, 5) }) look.Put(kind, place, one);
            for (int i = 0; i < lab.stands.Count; i++) { var t = lab.stands[i].table; lab.owned[(int)GlassTable.Piece.Flask] = lab.owned[(int)GlassTable.Piece.Burner] = 3; t.Put(GlassTable.Piece.Flask, 1); t.Put(GlassTable.Piece.Burner, 1); t.Put(GlassTable.Piece.Beaker, 3); t.places[1].mix = new GlassMix(90, 6); if (t.places[1].burner) t.places[1].flame = 0.35f; }
        }
        private static void Dreamy(GameSaveData data) { foreach (int k in new[] { 1, 2, 3, 5, 9, 12 }) data.plain.stands[0].table.made[k] = 1; }
        private static void Stocked(GameSaveData data) { for (int i = 1; i < data.plain.stock.Length; i++) data.plain.stock[i] = 2; }
        /// <summary>And every recipe open, with one star.</summary>
        private static void Learnt(GameSaveData data) { Everything(data); var lab = data.plain; lab.Settle(); for (int i = 0; i < lab.supplies.Length; i++) lab.supplies[i] = true; for (int i = 1; i < lab.points.Length; i++) lab.points[i] = i == 1 ? 6 : 2; }
        private static Vector2 Table(Kind kind) => WorkshopRoom.Foot(GameSaveManager.Instance.Data.saltLab.workshop.tables.Find(t => t.kind == kind)) + new Vector2(0, -0.6f);

        private static Test next;

        public static void Open()
        {
            var window = LabUI.Window(ConnectedLab.Testing ? "ტესტი • სატესტო თამაში" : "ტესტი • შენი თამაში არ შეიცვლება", 960, 640);
            var list = LabUI.Scroll(window.Body);
            if (ConnectedLab.Testing) LabUI.Button(list, "← ჩემს თამაშში დაბრუნება", Leave, 72).GetComponent<UnityEngine.UI.Image>().color = LabUI.Coral;
            for (int i = 0; i < All.Length; i += 2)
            {
                var row = LabUI.Row(list, "ტესტები", 12); row.childForceExpandWidth = true; LabUI.Size(row.gameObject, 72);
                for (int n = i; n < Mathf.Min(i + 2, All.Length); n++) { var test = All[n]; LabUI.Size(LabUI.Button(row.transform, test.Name, () => Go(test), 72).gameObject, 72, -1, 1); }
            }
        }

        public static void Go(Test test)
        {
            var save = GameSaveManager.Instance;
            if (!ConnectedLab.Testing) save.Commit(); // the player's own game, for the way back
            var data = new GameSaveData { chemCoins = 1000 };
            ConnectedLab.Prepare(data, save.Data); data.profileCompleted = true;
            var lab = data.saltLab ??= new SaltLab(); lab.sawCrystals = lab.homeSeen = lab.planPinned = lab.tubeBuilt = lab.school.visited = true;
            // Everything up to Chapter 6 is done; each test takes back or adds what it is about.
            var shop = lab.workshop; shop.Settle(); shop.Choose(Kind.Dish);
            shop.seen = shop.built = shop.invited = shop.cornerSeen = true; shop.taken = 3; shop.found = 255; shop.notes = 1; shop.been = 15; shop.walked = 7;
            shop.rooms = Workshop.Rooms; shop.Add(Kind.Mold); shop.Add(Kind.Reactor); shop.shared = true;
            shop.planter = Workshop.Works; shop.wick = new Workshop.Strip { what = Workshop.Microfibre }; shop.sown = shop.harvests = 1;
            data.compact = test.Compact; test.Set(data, shop); if (shop.planter != Workshop.Works) shop.rooms = 3;
            next = test; ConnectedLab.Testing = true; save.StartOver(data);
        }

        public static void Leave() { next = null; ConnectedLab.Testing = false; GameSaveManager.Instance.Reload(); }

        /// <summary>After the scene is built: straight to the feature.</summary>
        public static IEnumerator Arrive(LabGame game)
        {
            var test = next; next = null; if (test == null) yield break;
            yield return null; // every component has started
            if (test.Room != Bedroom.Area) { LabSchool.GoOut(game); game.Areas.Move(test.Room); }
            yield return null;
            game.player.GetComponent<Rigidbody2D>().position = game.Areas.World(test.Room, test.At());
        }
    }
}
#endif
