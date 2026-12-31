using System;
using System.Collections.Generic;
using Craft = ChemistryGame.SaltWing.Craft;
using Idea = ChemistryGame.SaltLab.Idea;
using Stage = ChemistryGame.SaltValve.Stage;

namespace ChemistryGame
{
    /// <summary>
    /// Where the player is useful now (HANDOFF, Phase 4.2). Read off the lab and never stored, so it is right after any detour,
    /// night or relaunch, and there is always an answer. The workshop leads; whoever has begun the school lab's salt line keeps its guide too.
    /// </summary>
    public static class SaltLead
    {
        public enum Spot { None, Product, Filter, Crystals, Board, Shelf, Lamp, Ink, Packer, Room0, Room1, Rooms, Sofa, Grow, Workshop, Guest, Store, Goods, Home, Nika, Lights, Giorgi, Ana, Inks, Flowers, Planter, Mariam, Barrel, Gate, Beds, Ketevan, Crates, Luka, Notices, Paint, Bubbles, Slate, Elene, Lasha, Banners, Flags, Wall, Stage, Corner, Soil, Tasks, Atoms, Flames, Case, Quiz, Balloon, Bush, Nails }
        /// <summary>From Nika on, the places are around the school; the ones before are the lab's benches and the bedroom.</summary>
        public static bool AtSchool(Spot spot) => spot >= Spot.Nika;

        /// <summary>The room a place is in; the school's lab is "classroom".</summary>
        public static string Area(Spot at) => at >= Spot.Tasks ? SchoolWork.Room(at) : at switch
        {
            Spot.Sofa or Spot.Home => Bedroom.Area, Spot.Workshop or Spot.Guest or Spot.Store or Spot.Goods => ConnectedLab.Compact ? GlassRoom.Area : Workshop.Area, > Spot.None and < Spot.Nika or Spot.Ana or Spot.Inks => "classroom",
            Spot.Giorgi or Spot.Ketevan or Spot.Crates => "storage", Spot.Flowers or Spot.Planter or Spot.Soil => "greenhouse", Spot.Luka or Spot.Stage => "exhibition",
            Spot.Paint or Spot.Bubbles or Spot.Slate => SaltRooms.Id((SaltRooms.Room)(at - Spot.Paint)),
            Spot.Elene => SaltRooms.Art, Spot.Lasha => SaltRooms.Wash, Spot.Banners => SaltRooms.Upstairs,
            Spot.Flags or Spot.Wall or Spot.Mariam or Spot.Barrel or Spot.Gate or Spot.Beds or Spot.Corner => SchoolAreas.Courtyard, _ => "hallway",
        };

        /// <summary>The first useful place from the lab, the bedroom or the workshop; around the school, first what is there, so nobody is sent back and forth; else the first anywhere.</summary>
        /// <param name="rooms">Extra rooms the player owns.</param>
        public static (Spot at, string text) Next(SaltLab lab, int coins, int rooms, bool inside, string room = null)
        {
            if (ConnectedLab.Compact) return SchoolHouse.Lead(coins, inside, room);
            (Spot at, string text) first = default, near = default;
            foreach (var way in Ways(lab, coins, rooms))
            {
                if (inside) return way;
                if (first.at == Spot.None) first = way;
                if (!AtSchool(way.Item1)) continue;
                if (room == null || Area(way.Item1) == room) return way;
                if (near.at == Spot.None) near = way;
            }
            return near.at != Spot.None ? near : first;
        }

        private static IEnumerable<(Spot, string)> Ways(SaltLab lab, int coins, int rooms)
        {

            var school = lab.school; var wing = lab.wing; var ink = school.ink; var show = school.show; var garden = school.garden;
            bool hand = lab.beakerPlace == SaltLab.Place.Hand && !lab.beaker.Empty, today = school.pictureDay == lab.day;
            // The workshop's own project, also for a player who has done nothing up here yet.
            var shop = lab.workshop;
            // Whoever has the kit along, or chose it, is on that trip.
            if (shop.KitOut || shop.Lead == Workshop.Aim.Soil && shop.plan == Workshop.Aim.Soil)
            {
                var step = shop.StepOf(Workshop.Aim.Soil);
                if (step == Workshop.Hint.Dig) yield return (Spot.Soil, shop.dug == 0 ? "ნაკრები თან გაქვს. სათბურში მიწის ორი ნიმუში აიღე!" : "მეორე ნიმუშიც აიღე. შედარებას ორი სჭირდება!");
                else if (step != Workshop.Hint.None) yield return (Spot.Workshop, step == Workshop.Hint.Kit ? "ქვემოთ, სახელოსნოს კედელზე, მიწის ნაკრები კიდია." : "ნიმუშები სახელოსნოში გამოსცადე!");
            }
            bool rubber = shop.plan == Workshop.Aim.Rubber && shop.StepOf(shop.plan) != Workshop.Hint.None;
            if (rubber) yield return (Spot.Workshop, shop.StepOf(shop.plan) == Workshop.Hint.Chamber ? "რეზინის ზოლები მოლეკულების ოთახში გამოსცადე!" : "ქვემოთ, სახელოსნოში, რეზინის ცდა გელოდება.");
            if (shop.PlanterLeads && !rubber && !(shop.plan == Workshop.Aim.Hub && shop.Lead == Workshop.Aim.Hub)) yield return shop.planter == 0 ? (Spot.Planter, "სათბურში ნერგები ჭკნება. ნახე, რა სჭირდებათ!") : shop.planter == Workshop.Asked ? (Spot.Workshop, "ქვემოთ, სახელოსნოში, ზოლები შეადარე.") : (Spot.Planter, shop.planter == Workshop.WickReady ? "ქოთანი მზადაა. სათბურში დადგი!" : shop.sown == 0 ? "ქოთანი მუშაობს! აირჩიე, რა დათესო." : "სათბურში მოსავალი მწიფეა. აიღე!");
            if (shop.Invites) yield return (Spot.Stage, "სანამ მოსავალი იზრდება, ქოთანი გამოფენაზე აჩვენე, თუ გინდა!");
            if (shop.CornerCalls) yield return (Spot.Corner, "ეზოს კუთხეში გაბზარული ჯამი დევს. ნახე, რას გააკეთებ!");
            if (!lab.LineStarted) { foreach (var way in Shop(lab, coins)) yield return way; yield break; }
            if (lab.Making) { yield return (Spot.Product, "შუშხუნების მაგიდასთან მოდი."); yield break; }
            if (!lab.sawCrystals)
            {
                bool dishes = lab.Next == SaltLab.Goal.Carry || lab.Next == SaltLab.Goal.Grow;
                yield return dishes ? (Spot.Crystals, "კრისტალების მაგიდასთან მოდი.") : (Spot.Filter, "ფილტრის მაგიდასთან მოდი.");
                yield break;
            }
            if (lab.FirstChoice) { yield return (Spot.Board, "დაფაზე ორი ახალი იდეაა. აირჩიე!"); yield break; }

            // In the player's hands.
            bool lampOpen = !lab.battery.worked && (lab.Lent || lab.lampPinned);
            int vat = Array.IndexOf(wing.crafts, Craft.Crystal);
            if (vat >= rooms) vat = -1;
            if (hand)
            {
                if (!lab.BeakerClear) yield return (Spot.Filter, "წყალში ქვიშაა. ფილტრში ისევ გაატარე.");
                else if (vat >= 0 && wing.vat.Empty && wing.CanGrow(lab)) yield return (Room(vat), "მარილწყალი დიდი კრისტალის ჭურჭელში ჩაასხი.");
                else if (lampOpen) yield return (Spot.Lamp, "მარილწყალი ნათურასთან სცადე!");
                else if (Takes(lab.narrow) || Takes(lab.wide)) yield return (Spot.Crystals, "მარილწყალი კრისტალების ჯამში ჩაასხი.");
            }
            // In a drawer, or half built.
            if (lab.planPinned && !lab.Built(Idea.Tube)) yield return (Spot.Filter, "მილი უჯრაშია. ფილტრს მიუერთე!");
            if (lab.fanPinned && !lab.Built(Idea.Fan)) yield return (Spot.Crystals, "ვენტილატორი უჯრაშია. ჯამებთან დადგი!");
            if (lab.tankPinned && !lab.tankBuilt) yield return (Spot.Filter, "ავზი უჯრაშია. ფილტრის ზემოთ დადგი!");
            if (ink.help == Stage.Claimed && !ink.lift) yield return (Spot.Ink, "ამწე უჯრაშია. მელნების მაგიდაზე დაამაგრე!");
            if (lab.tube && lab.At(0) == null) yield return (Spot.Crystals, "მილის ბოლოში ჯამი არ დგას. დადგი!");
            bool packs = wing.packer && !wing.stopped && wing.boxed < SaltWing.BoxJars;
            if (packs && lab.tank && (!lab.paper || !lab.tube && lab.planPinned && !Brine(lab))) yield return (Spot.Filter, lab.paper ? "საამქროს მილი აკლია. ფილტრს მიუერთე!" : "საამქროს ფილტრი აკლია. ძაბრში ჩადე!");

            // Ready results.
            foreach (var dish in new[] { lab.narrow, lab.wide }) if (dish.Ready && !(packs && dish.mix.sand < 0.01f)) { yield return (Spot.Crystals, "მარილი გაშრა! აიღე."); break; }
            if (lampOpen && LampReady(lab)) yield return (Spot.Lamp, lab.Lent ? "ნიკას ნათურა შენი მარილით სცადე!" : "ნათურის მაგიდასთან ნათურა აანთე!");
            if (lab.products.saltedMade == 0 && lab.products.pieces == 0 && lab.jar >= SaltProducts.SaltGrams) yield return (Spot.Product, "ახლა მარილიანი შუშხუნა გავაკეთოთ!");
            if (lab.shelf == 0 && lab.jars > 0) yield return (Spot.Shelf, "ქილა მზადაა! თაროს ადგილი აირჩიე.");
            if (lab.sold == 0 && lab.jars > 0) yield return (Spot.Shelf, "ქილა თაროდან გაყიდე!");
            // Before packing, which would take the salt a first crystal needs.
            if (SaltGrow.Open(lab))
            {
                if (lab.grow.AnyReady) yield return (Spot.Grow, "თაროზე კრისტალი გაიზარდა! აიღე.");
                foreach (var glass in SaltGrow.All) if (lab.grow.taken[(int)glass] == 0 && lab.grow.CanStart(lab, glass)) { yield return (Spot.Grow, glass == SaltGrow.Kind.Flake ? "ახალი თარო გვაქვს! კრისტალი გავზარდოთ." : "თაროზე ახალი კრისტალი სცადე!"); break; }
            }
            if (lab.Packable > 0 && !packs) yield return (Spot.Crystals, "მარილი ქილაში ჩაყარე.");
            // The packer takes every jar, but Giorgi's ice needs two on the shelf.
            if (school.visited && !school.iceGone && lab.shelf > 0 && lab.jars < SaltSchool.IceJars && lab.jars + wing.boxed >= SaltSchool.IceJars) yield return (Spot.Packer, "გიორგის ორი ქილა უნდა. ყუთიდან თაროზე გადაიტანე!");
            if (wing.packer && (wing.boxed >= SaltWing.BoxJars || wing.boxed > 0 && !lab.Knows(SaltLab.Lesson.Packer))) yield return (Spot.Packer, "საამქროს ყუთში ქილებია. გაყიდე!");
            for (int i = 0; i < Math.Min(rooms, wing.crafts.Length); i++) if (wing.crafts[i] == Craft.None) yield return (Room(i), "ახალი ოთახი ცარიელია. რა დავდგათ?");
            if (vat >= 0 && wing.vat.water <= 0 && wing.CanCut) yield return (Room(vat), "დიდი კრისტალი მზადაა!");
            bool stripIdle = !ink.strip.wet || ink.strip.Good || ink.strip.Over;
            bool stripWanted = ink.help == Stage.Accepted || ink.Home && ink.matched < 2 || show.stage == Stage.Accepted && !show.Strip(school);
            if (stripWanted && stripIdle || ink.Home && (ink.strip.Good || ink.strip.Over)) yield return (Spot.Ink, ink.strip.Good || ink.strip.Over ? "ზოლი მზადაა! ნახე." : "მელნების მაგიდასთან ნიმუშის წყვილი იპოვე.");

            // School: what is owed to the player, what someone asked for, then what they can already be given.
            if (school.visited)
            {
                if (school.valve.stage == Stage.Complete && school.valve.Open(lab)) yield return (Spot.Barrel, "მარიამს შენთვის ავზი აქვს! ეზოშია.");
                if (ink.Open(lab) && ink.Now == Stage.Complete) yield return (Spot.Ana, "ანას შენთვის რაღაც აქვს!");
                if (show.Ready(school)) yield return (Spot.Ana, "სამივე მზადაა! ანასთან გახსენი.");
            }
            // The first shopping is worth a glow of its own; the rest of the coins wait for a wish.
            if (lab.CanAfford(coins)) yield return (Spot.Board, "ახალ ნახაზზე უკვე გეყოფა. დაფა ნახე!");
            if (lab.sold > 0 && (!wing.packer && coins >= SaltWing.PackerPrice || rooms < SaltWing.MaxRooms && coins >= SaltWing.RoomPrice(rooms))) yield return (Spot.Rooms, "ლაბორატორიის გაზრდა უკვე შეგიძლია!");
            if (lab.sold > 0 && !lab.homeSeen && wing.packer && rooms >= SaltWing.MaxRooms && coins >= 60) yield return (Spot.Home, "შენი ოთახი გაალამაზე! ქიმქოინები გაქვს.");
            if (lab.sold > 0 && !school.visited) { yield return (Spot.Nika, "დერეფანში ნიკა გელოდება. გავიდეთ!"); }
            if (school.visited)
            {
                if (shop.cornerSeen && shop.CornerReady) yield return (Spot.Corner, "ეზოს კუთხისთვის მასალა უკვე გაქვს!");
                if (school.CanLight(lab)) yield return (Spot.Nika, "ნიკას შენი ნათურა უნდა!");
                if (school.CanPaint(lab)) yield return (Spot.Ana, "ქილა და ყვავილი ანას წაუღე!");
                if (school.CanMelt(lab)) yield return (Spot.Giorgi, "გიორგის ორი ქილა მარილი სჭირდება!");
                foreach (var ask in lab.asks.list) if (ask.Open && lab.asks.CanGive(lab, ask.who)) yield return (Who(ask.who), Classmates.Get(ask.who).Name + " ამას ელოდება: " + SaltAsks.Name(ask.item) + ". წაუღე!");
                foreach (string who in SaltFriends.Ids) if (lab.friends.Ready(who)) yield return (Who(who), Classmates.Get(who).Name + " შენთან საუბარს ელოდება!");
                if (!lab.asks.seen && lab.asks.day != "") yield return (Spot.Notices, "დერეფანში ახალი დაფაა. ნახე, ვის რა უნდა!");
                for (int i = 0; i < 3; i++) if (lab.rooms.used[i] == 0 && lab.rooms.Waits(lab, (SaltRooms.Room)i)) yield return (Spot.Paint + i, i == 0 ? "მეორე სართულზე სამხატვრო გაიღო!" : i == 1 ? "მეორე სართულზე აბაზანა გაიღო!" : "მეორე სართულზე ქიმიის კლასი გაიღო!");
                var (where, what) = lab.makes.Lead(lab, coins);
                if (where != Spot.None) yield return (where, Making(where, what, lab.makes));
                else if (!lab.makes.jars && lab.makes.Taught(SaltMakes.Kind.Paper)) yield return (Spot.Product, "ახლა რაც გინდა, ის შევურიოთ!");
                foreach (var way in Treats(lab, coins, true)) yield return way;
                if (school.valve.Open(lab) && school.valve.stage == Stage.Accepted) yield return (Spot.Barrel, "ეზოში მარიამის კასრი გაასწორე.");
                if (!ink.Home && ink.Now == Stage.Accepted) yield return (Spot.Inks, "ანასთან მელნები შეადარე.");
                if (school.valve.Open(lab) && school.valve.stage == Stage.None) yield return (Spot.Mariam, "მარიამს დახმარება უნდა. ეზოშია!");
                if (ink.Open(lab) && ink.Now == Stage.None) yield return (Spot.Ana, "ანას დახმარება უნდა!");
                if (show.Open(lab) && show.stage == Stage.None) yield return (Spot.Ana, "ანას დიდი იდეა აქვს!");
            }

            // Salt: sell what blocks the shelf or buys the next thing, then start the next portion.
            int wish = Wish(lab, rooms);
            if (lab.jars > 0 && (lab.jars == SaltLab.ShelfJars || wish > coins && wish <= coins + lab.jars * SaltLab.JarPrice)) yield return (Spot.Shelf, "ქილები გაყიდე!");
            // More water on the very first salt would only keep it from drying.
            bool fits = lab.tube ? lab.PortionFits && (lab.sold > 0 || lab.At(0).mix.Empty) : lab.beaker.Empty && (lab.narrow.mix.Empty || lab.wide.mix.Empty);
            if (!lab.tube && lab.beakerPlace == SaltLab.Place.Stand && !lab.beaker.Empty && !lab.Dripping) yield return (Spot.Filter, lab.BeakerClear ? "სუფთა წყალი მზადაა! წაიღე." : "წყალში ქვიშაა. ფილტრში ისევ გაატარე.");
            else if (Brine(lab) && !lab.Dripping) yield return (Spot.Filter, "დიდ კრისტალს მარილწყალი უნდა. ფილტრთან მოამზადე!");
            else if (lab.funnel.Empty && lab.held.Empty && !hand && fits && !(packs && SaltWing.LineReady(lab))) yield return (Spot.Filter, lab.tank ? "ავზი ცარიელია. შეავსე!" : "ახალი ნიმუში გავფილტროთ!");

            // Once a day.
            if (school.visited)
            {
                bool blooms = Array.IndexOf(garden.stage, SaltGarden.Bloom) >= 0;
                if (school.lightsDay != lab.day || show.stage == Stage.Accepted && !show.Light(school)) yield return (Spot.Lights, "ნიკასთან ახალი სანათი აანთე!");
                for (int i = 0; i < 3; i++) if (lab.rooms.used[i] > 0 && lab.rooms.Waits(lab, (SaltRooms.Room)i)) yield return (Spot.Paint + i, i == 0 ? "სამხატვროში ახალი ნახატი დავხატოთ!" : i == 1 ? "ლაშასთან დიდი ბუშტი გავბეროთ!" : "კლასის დაფაზე ახალი რამე დავხატოთ!");
                if (garden.day != lab.day && garden.wet != 0) yield return (Spot.Beds, "ეზოში ყვავილები გაიზარდა!");
                if (blooms && school.flowers < SaltSchool.MaxFlowers) yield return (Spot.Beds, "ეზოში ყვავილები დაკრიფე!");
                if (!blooms && garden.wet == 0) yield return (Spot.Gate, "ეზოში კვალი მორწყე!");
                if (school.flowers == 0 && !today && school.flowersDay != lab.day) yield return (Spot.Flowers, "სათბურში ყვავილები დაკრიფე!");
                if (school.valve.Open(lab) && school.valve.stage == Stage.Offered) yield return (Spot.Mariam, "მარიამის კასრი ისევ გადმოდის.");
                if (ink.Open(lab) && ink.Now == Stage.Offered || show.Open(lab) && show.stage == Stage.Offered) yield return (Spot.Ana, "ანა ისევ გელოდება!");
            }
            int lantern = Array.IndexOf(wing.crafts, Craft.Lantern);
            if (lantern >= 0 && lantern < rooms && wing.lanternDay != lab.day)
            {
                if (wing.CanDeliver(lab)) yield return (Room(lantern), "ნათურა ფარანში ჩადგი!");
                else if (lab.lampPinned && LampReady(lab)) yield return (Spot.Lamp, "დღევანდელი ფარნისთვის ნათურა ააწყვე.");
            }
            if (SaltGrow.Open(lab)) foreach (var glass in SaltGrow.All) if (lab.grow.CanStart(lab, glass)) { yield return (Spot.Grow, "თაროზე ცარიელი ჭიქაა. ახალი კრისტალი გავზარდოთ!"); break; }
            if (lab.dayTime >= SaltLab.DaySeconds) yield return (Spot.Sofa, "დაღამდა. დილით ყველაფერი გაშრება!");
            foreach (var ask in lab.asks.list)
            {
                if (!ask.Open || !SaltAsks.AtBench(ask.item) || SaltAsks.Stock(lab, ask.item) > 0) continue;
                var kind = (SaltMakes.Kind)SaltAsks.Make(ask.item); var source = lab.makes.Source(lab, coins, kind);
                if (source != Spot.None) yield return (source, source != Spot.Product ? Making(source, kind, lab.makes) : Classmates.Get(ask.who).Name + " ამას ელოდება: " + SaltAsks.Name(ask.item) + ". გავაკეთოთ!");
            }
            if (school.visited) foreach (var way in Treats(lab, coins, false)) yield return way;
            yield return (Spot.Product, "სანამ მარილი შრება, რამე გავაკეთოთ!");
        }

        /// <summary>
        /// The workshop's own guide: its next step, and what is ready for someone. The school's free breaks are suggested only while the
        /// workshop has nothing to do but wait. The benches of the school lab are never named.
        /// </summary>
        private static IEnumerable<(Spot, string)> Shop(SaltLab lab, int coins)
        {
            var shop = lab.workshop; var school = lab.school; var garden = school.garden; var step = shop.Next;
            if (step is Workshop.Hint.Greenhouse or Workshop.Hint.Install or Workshop.Hint.Sow) yield return (Spot.Planter, "სათბურში ქოთანი გელოდება!");
            else if (step == Workshop.Hint.Harvest) yield return (Spot.Planter, "სათბურში მოსავალი მწიფეა. აიღე!");
            else if (step == Workshop.Hint.Door) yield return (Spot.Workshop, "სახელოსნო გაიზარდა. ჩადი და ნახე!");
            else if (step != Workshop.Hint.None) yield return (Spot.Workshop, "ქვემოთ, სახელოსნოში, შენი საქმე გელოდება!");
            // On an errand to the greenhouse nothing else glows on the way there.
            if (step is Workshop.Hint.Greenhouse or Workshop.Hint.Install or Workshop.Hint.Sow or Workshop.Hint.Harvest || shop.KitOut && shop.StepOf(Workshop.Aim.Soil) == Workshop.Hint.Dig) yield break;
            if (shop.cornerSeen && shop.CornerReady) yield return (Spot.Corner, "ეზოს კუთხისთვის მასალა უკვე გაქვს!");
            if (school.visited)
            {
                if (school.CanLight(lab)) yield return (Spot.Nika, "ნიკას ნათურისთვის ერთი ქილა მარილი სჭირდება!");
                if (school.CanMelt(lab)) yield return (Spot.Giorgi, "გიორგის ორი ქილა მარილი სჭირდება!");
                if (school.CanPaint(lab)) yield return (Spot.Ana, "ქილა და ყვავილი ანას წაუღე!");
                foreach (var ask in lab.asks.list) if (ask.Open && lab.asks.CanGive(lab, ask.who)) yield return (Who(ask.who), Classmates.Get(ask.who).Name + " ამას ელოდება: " + SaltAsks.Name(ask.item) + ". წაუღე!");
                foreach (string who in SaltFriends.Ids) if (lab.friends.Ready(who)) yield return (Who(who), Classmates.Get(who).Name + " შენთან საუბარს ელოდება!");
                if (!lab.asks.seen && lab.asks.day != "") yield return (Spot.Notices, "დერეფანში ახალი დაფაა. ნახე, ვის რა უნდა!");
                for (int i = 0; i < 3; i++) if (lab.rooms.used[i] == 0 && lab.rooms.Waits(lab, (SaltRooms.Room)i)) yield return (Spot.Paint + i, i == 0 ? "მეორე სართულზე სამხატვრო გაიღო!" : i == 1 ? "მეორე სართულზე აბაზანა გაიღო!" : "მეორე სართულზე ქიმიის კლასი გაიღო!");
            }
            else if (step == Workshop.Hint.None && SaltSchool.Calls(lab)) yield return (Spot.Nika, "დერეფანში ნიკა გელოდება. გავიდეთ!");
            if (step == Workshop.Hint.None && school.visited)
            {
                var (friend, gift) = lab.friends.Want(lab);
                if (friend != null && SaltAsks.Stock(lab, gift) > 0) yield return (Who(friend), "საჩუქარი " + Classmates.Get(friend).Genitive + "თვის: " + SaltAsks.Name(gift) + ". მიუტანე!");
                foreach (var ask in lab.asks.list) if (ask.Open && ask.item is "jar" or "star" or "crystal" or "gas" && SaltAsks.Stock(lab, ask.item) == 0) { yield return (Spot.Workshop, Classmates.Get(ask.who).Name + " ამას ელოდება: " + SaltAsks.Name(ask.item) + ". სახელოსნოში გააკეთე!"); break; }
                if (school.lightsDay != lab.day) yield return (Spot.Lights, "ნიკასთან ახალი სანათი აანთე!");
                if (garden.day != lab.day && garden.wet != 0) yield return (Spot.Beds, "ეზოში ყვავილები გაიზარდა!");
                if (garden.wet == 0 && Array.IndexOf(garden.stage, SaltGarden.Bloom) < 0) yield return (Spot.Gate, "ეზოში კვალი მორწყე!");
            }
            if (step == Workshop.Hint.None && !lab.homeSeen && coins >= 60) yield return (Spot.Home, "შენი ოთახი გაალამაზე! ქიმქოინები გაქვს.");
            if (step == Workshop.Hint.None && lab.dayTime >= SaltLab.DaySeconds) yield return (Spot.Sofa, "დაღამდა. დაისვენე, ხვალ ახალი დღეა!");
            yield return (Spot.Workshop, "სახელოსნოში სხვა გზაც სცადე: მილები სხვანაირად შეაერთე!");
        }

        /// <summary>A gift for whoever knows the next recipe, and bare places at school: where to take the thing, or where to get it.</summary>
        private static IEnumerable<(Spot, string)> Treats(SaltLab lab, int coins, bool have)
        {
            Spot From(string item) => item == "flake" ? lab.grow.CanStart(lab, SaltGrow.Kind.Flake) ? Spot.Grow : Spot.None : lab.makes.Source(lab, coins, (SaltMakes.Kind)SaltAsks.Make(item));
            var (who, gift) = lab.friends.Want(lab);
            if (who != null && SaltAsks.Stock(lab, gift) > 0 == have)
            {
                var at = have ? Who(who) : From(gift);
                if (at != Spot.None) yield return (at, "საჩუქარი " + Classmates.Get(who).Genitive + "თვის: " + SaltAsks.Name(gift) + (have ? ". მიუტანე!" : ". მოვამზადოთ!"));
            }
            for (int i = 0; i < SaltRooms.Places; i++)
            {
                string item = SaltRooms.PlaceItem(i);
                if (!lab.rooms.Bare(lab, i) || SaltAsks.Stock(lab, item) > 0 != have) continue;
                var at = have ? Spot.Banners + i : From(item);
                if (at != Spot.None) yield return (at, (i == 0 ? "მეორე სართულს ფერადი დროშები მოუხდება" : i == 1 ? "ეზოს ფერადი დროშები მოუხდება" : "ეზოს კედელზე ცარცით დავხატოთ") + (have ? "!" : ". " + SaltAsks.Name(item) + " გვჭირდება!"));
            }
        }

        private static string Making(Spot at, SaltMakes.Kind kind, SaltMakes makes) => at switch
        {
            Spot.Flowers => "სათბურში წითელი კომბოსტო მოწიფდა. მოკრიფე!",
            Spot.Crates => "სათავსოს ყუთში ზეჟანგი და საფუარია. აიღე!",
            Spot.Ketevan => kind == SaltMakes.Kind.Soap ? "ქეთევანს საპნის ნაკრები აქვს!" : kind == SaltMakes.Kind.Chalk ? "ქეთევანს ცარცის ნაკრები აქვს!" : kind == SaltMakes.Kind.Dye ? "ქეთევანს საღებავის ნაკრები აქვს!" : "ქეთევანს სამკაულის ნაკრები აქვს!",
            _ => makes.pieces[(int)kind] > 0 ? "მაგიდაზე ახალი ნივთი მზადაა! სცადე." : kind == SaltMakes.Kind.Paper ? "ფერმცვლელი ქაღალდი გავაკეთოთ!" : kind == SaltMakes.Kind.Soap ? "საპონი გავაკეთოთ!"
                : kind == SaltMakes.Kind.Foam ? "ქაფის შადრევანი გავაკეთოთ!" : kind == SaltMakes.Kind.Chalk ? "ფერადი ცარცი გავაკეთოთ!" : kind == SaltMakes.Kind.Dye ? "ქსოვილი შევღებოთ!" : "სპილენძის სამკაული გავაკეთოთ!",
        };

        private static Spot Who(string id) => id switch { "nika" => Spot.Nika, "ana" => Spot.Ana, "giorgi" => Spot.Giorgi, "ketevan" => Spot.Ketevan, "luka" => Spot.Luka, "elene" => Spot.Elene, "lasha" => Spot.Lasha, _ => Spot.Mariam };
        private static Spot Room(int i) => Spot.Room0 + i;
        private static bool Takes(SaltDish dish) => dish.Capacity - dish.mix.water > 1;

        /// <summary>The next thing worth saving for, or 0.</summary>
        private static int Wish(SaltLab lab, int rooms)
        {
            int least = 0;
            void Add(int price) { if (price > 0 && (least == 0 || price < least)) least = price; }
            foreach (var idea in new[] { Idea.Tube, Idea.Fan, Idea.Tank, Idea.Lamp }) if (lab.CanPin(idea)) Add(lab.Price(idea));
            if (!lab.wing.packer) Add(SaltWing.PackerPrice);
            if (rooms < SaltWing.MaxRooms) Add(SaltWing.RoomPrice(rooms));
            return least;
        }

        /// <summary>The first big crystal needs a beaker of clear salt water, which a connected tube never leaves.</summary>
        public static bool Brine(SaltLab lab) => lab.wing.Has(Craft.Crystal) && !lab.Knows(SaltLab.Lesson.Crystal) && lab.wing.vat.Empty && !(lab.beakerPlace == SaltLab.Place.Hand && !lab.beaker.Empty);

        /// <summary>The lamp can get further with what is at hand; without salt it only waits.</summary>
        private static bool LampReady(SaltLab lab)
        {
            if (lab.beakerPlace == SaltLab.Place.Hand && lab.BeakerClear || lab.jar >= SaltLab.Spoon) return true;
            var state = lab.battery.Look(out _);
            return state != SaltBattery.State.Nothing && state != SaltBattery.State.NoWater && state != SaltBattery.State.NoSalt;
        }
    }
}
