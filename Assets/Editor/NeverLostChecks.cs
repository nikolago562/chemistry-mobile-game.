using System.Collections.Generic;
using System.IO;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Craft = ChemistryGame.SaltWing.Craft;
using Idea = ChemistryGame.SaltLab.Idea;
using Metal = ChemistryGame.Metal;
using Way = ChemistryGame.SaltLead.Spot;

/// <summary>
/// HANDOFF Phase 4.2: something useful glows at every stage. A player who only ever does what glows must get everything the game
/// has; then the tube is connected with the teacher's help, and the arrow comes after a pause.
/// </summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check never lost")]
    public static void RunLead() => Run(folder => Record("lead", LeadRoute(folder), folder));

    /// <summary>One run of each start, without Play mode.</summary>
    [MenuItem("Chemistry Lab/Check never lost: rules")]
    public static void RunLeadRules()
    {
        trace = new System.Text.StringBuilder(); string outcome = "PASS";
        ConnectedLab.StartInLab = true; // the salt line's guide, which older games keep
        try { Start("never lost, rules"); FollowRules(Idea.Tube); FollowRules(Idea.Fan); } catch (System.Exception e) { outcome = "FAIL: " + e.Message; } finally { ConnectedLab.StartInLab = false; }
        File.WriteAllText("Logs/rework-trace-lead-rules.txt", trace + outcome); if (outcome != "PASS") Debug.LogError("LEAD RULES " + outcome);
    }

    /// <summary>What glows now, for the other checks.</summary>
    private static Way Lead => Pointer.Instance.At;
    private static bool LeadsOut => SaltLead.AtSchool(Lead);

    private static void FollowRules(Idea first)
    {
        var lab = new SaltLab(); int coins = 0, rooms = 0, same = 0, turns = 0; bool inside = true;
        float books = 0; int given = 0; var clock = new System.DateTime(2026, 9, 1); var last = Way.None; var seen = new HashSet<Way>(); var order = new List<string>();
        bool Everything() => lab.tube && lab.fanBuilt && lab.tank && lab.battery.worked && lab.lampPinned && lab.wing.packer && rooms == SaltWing.MaxRooms && lab.Knows(SaltLab.Lesson.Tube) && lab.Knows(SaltLab.Lesson.Fan)
            && lab.Knows(SaltLab.Lesson.Tank) && lab.Knows(SaltLab.Lesson.Packer) && lab.Knows(SaltLab.Lesson.Crystal) && lab.wing.lanterns > 0 && lab.school.ink.lift && lab.school.show.opened > 0 && lab.school.iceGone && lab.school.lampLit && lab.products.saltedMade > 0
            && System.Array.TrueForAll(lab.grow.taken, n => n > 0) && lab.asks.seen && given > 2 && System.Array.TrueForAll(lab.rooms.used, n => n > 0) && lab.makes.jars && System.Array.TrueForAll(new[] { SaltMakes.Kind.Paper, SaltMakes.Kind.Soap, SaltMakes.Kind.Foam, SaltMakes.Kind.Chalk, SaltMakes.Kind.Dye, SaltMakes.Kind.Charm }, lab.makes.Taught)
            && System.Array.TrueForAll(lab.rooms.banners, n => n > 0) && lab.rooms.chalks > 0;
        for (; turns < 2500 && !Everything(); turns++)
        {
            var (at, text) = SaltLead.Next(lab, coins, rooms, inside);
            Ensure(at != Way.None && !string.IsNullOrEmpty(text) && SaltLead.Next(lab, coins, rooms, !inside).at != Way.None, "Turn " + turns + ": something is useful");
            if (seen.Add(at)) order.Add(at.ToString());
            same = at == last ? same + 1 : 0; last = at;
            // Making another bomb is the wait itself; anything else asked this often in a row is not getting done.
            Ensure(same < 12 || at == Way.Product, first + ", turn " + turns + ": " + at + " (" + text + ") leads nowhere: " + JsonUtility.ToJson(lab));
            if (SaltLead.AtSchool(at) == inside) inside = !inside; // through the door first
            if (!inside) lab.school.visited = true;
            Do(at, text, lab, ref coins, ref rooms, ref given, first);
            clock = clock.AddSeconds(100); lab.grow.Pass(100); lab.grow.total += 100; lab.asks.Refresh(lab, lab.grow.total, clock);
            for (float t = 0; t < 12; t += 0.1f) lab.Step(0.1f);
            // Rounding adds up over hundreds of turns; a loss would show in one.
            Ensure(Mathf.Abs(lab.Imbalance() - books) < 0.02f && lab.Imbalance() < 0.5f, "The books balance after " + at + ", turn " + turns + ": " + books + " -> " + lab.Imbalance()); books = lab.Imbalance();
        }
        Note(first + " first: everything after " + turns + " glowing things, books off by " + books + " g of " + lab.supplied.water + ", day " + lab.day + "; new places in order: " + string.Join(", ", order));
        Ensure(Everything(), first + " first: the glow alone leads to everything: " + JsonUtility.ToJson(lab));
    }

    /// <summary>One visit to what glows: a request, a story, a gift or a banner if that is what it says, else the place's plain use.</summary>
    private static void Do(Way at, string text, SaltLab lab, ref int coins, ref int rooms, ref int given, Idea first)
    {
        if (SaltLead.AtSchool(at)) foreach (var ask in lab.asks.list) if (ask.Open && text.Contains(Classmates.Get(ask.who).Name + " ამას")) { coins += lab.asks.Give(lab, ask.who); given++; break; }
        if (text.EndsWith("საუბარს ელოდება!")) { string friend = System.Array.Find(SaltFriends.Ids, id => text.StartsWith(Classmates.Get(id).Name)); Ensure(lab.friends.See(lab, friend) != null, friend + " has something to say"); }
        else if (text.StartsWith("საჩუქარი") && SaltLead.AtSchool(at) && text.EndsWith("მიუტანე!")) { var (friend, gift) = lab.friends.Want(lab); Ensure(lab.friends.Gift(lab, friend, gift), friend + " takes " + gift); }
        else if (at >= Way.Banners) { Ensure(lab.rooms.Adorn(lab, at - Way.Banners, out int first_), at + " is dressed"); coins += first_; }
        else Act(at, lab, ref coins, ref rooms, first);
    }

    /// <summary>The plain use of a place, as a player who only does the obvious there.</summary>
    private static void Act(Way at, SaltLab lab, ref int coins, ref int rooms, Idea first)
    {
        var school = lab.school; var wing = lab.wing; var ink = school.ink; var made = lab.products;
        switch (at)
        {
            case Way.Product:
                var (where, kind) = lab.makes.Lead(lab, coins); if (where == Way.Product) { MakeOne(lab.makes, kind, ref coins, lab.makes.Taught(kind)); break; } // a known one is made again as a part of another
                if (lab.makes.Taught(SaltMakes.Kind.Paper)) lab.makes.jars = true;
                foreach (var ask in lab.asks.list)
                {
                    var asked = (SaltMakes.Kind)SaltAsks.Make(ask.item);
                    if (ask.Open && asked != SaltMakes.Kind.Bomb && lab.makes.pieces[(int)asked] == 0 && lab.makes.CanMake(asked)) { MakeOne(lab.makes, asked, ref coins, true); return; }
                }
                foreach (string item in Wanted(lab))
                {
                    var wanted = (SaltMakes.Kind)SaltAsks.Make(item);
                    if (item != "flake" && wanted != SaltMakes.Kind.Bomb && lab.makes.pieces[(int)wanted] == 0 && lab.makes.CanMake(wanted)) { MakeOne(lab.makes, wanted, ref coins, true); return; }
                }
                made.Soda(); made.Soda(); made.Acid(); made.Salt(lab); made.Paint(0); made.Press(); if (made.tried == 0) made.Drop();
                // What someone waits for is kept for them.
                while (made.CanSell && !System.Array.Exists(lab.asks.list, a => a.Open && a.item == "bomb") && !(lab.school.visited && lab.products.pieces == 1 && lab.friends.Want(lab).item == "bomb")) coins += made.Sell(); break;
            case Way.Filter:
                lab.PlacePaper(); lab.PlaceTank();
                if (SaltLead.Brine(lab)) lab.TakeTube(); else if (!lab.Built(Idea.Tube) || wing.packer || lab.beaker.Empty) lab.PlaceTube();
                if (lab.tube) { if (lab.tank) lab.FillTank(); else if (lab.PortionFits) lab.PourSample(); break; }
                if (!lab.beaker.Empty && !lab.BeakerClear) lab.PourBack(); else if (lab.beaker.Empty) lab.PourSample();
                lab.PlaceBeaker(); Run(lab, 40); lab.TakeBeaker(); break;
            case Way.Crystals:
                lab.PlaceFan();
                foreach (var dish in new[] { lab.wide, lab.narrow }) lab.Collect(dish);
                if (lab.narrow.spot < 0 && lab.wide.spot < 0) lab.PlaceDish(lab.wide, 0); if (lab.At(0) == null) lab.PlaceDish(lab.narrow, 0);
                if (!lab.PourInto(lab.wide)) lab.PourInto(lab.narrow);
                lab.Pack(); break;
            case Way.Board:
                if (lab.FirstChoice) lab.Pin(first, ref coins);
                else foreach (var idea in new[] { Idea.Tube, Idea.Fan, Idea.Lamp, Idea.Tank }) if (lab.Pin(idea, ref coins)) break;
                break;
            case Way.Shelf: if (lab.shelf == 0) lab.shelf = 1; else coins += lab.Sell(lab.jars); break;
            case Way.Lamp:
                var order = SaltWing.Order(lab.day); bool strong = lab.lampPinned && lab.battery.worked;
                for (int i = 0; i < 3; i++)
                {
                    bool two = strong && order == SaltWing.Brief.Small && i == 2;
                    lab.battery.Put(i, false, two ? Metal.None : strong && order != SaltWing.Brief.Lasting ? Metal.Magnesium : Metal.Zinc);
                    lab.battery.Put(i, true, two ? Metal.None : strong && order > SaltWing.Brief.Small ? Metal.Iron : Metal.Copper);
                    if (two) { lab.EmptyCup(i); continue; }
                    if (!lab.PourCup(i)) lab.WaterCup(i); lab.SpoonCup(i);
                }
                lab.battery.closed = true; break;
            case Way.Ink: if (!ink.Mount()) Match(ink); break;
            case Way.Packer: if (!school.iceGone && lab.jars < SaltSchool.IceJars && lab.jars + wing.boxed >= SaltSchool.IceJars) { wing.Stock(lab); break; } lab.Learn(SaltLab.Lesson.Packer); coins += wing.Ship(); break;
            case Way.Home: lab.homeSeen = true; break;
            case Way.Rooms: if (!wing.BuyPacker(ref coins) && rooms < SaltWing.MaxRooms && coins >= SaltWing.RoomPrice(rooms)) coins -= SaltWing.RoomPrice(rooms++); break;
            case Way.Room0: case Way.Room1:
                int room = at - Way.Room0;
                if (wing.crafts[room] == Craft.None) { if (!wing.Choose(room, Craft.Crystal)) wing.Choose(room, Craft.Lantern); }
                else if (wing.crafts[room] == Craft.Lantern) coins += wing.Deliver(lab);
                else if (wing.vat.Empty) wing.Grow(lab); else if (wing.vat.water <= 0) coins += wing.Cut(lab, false);
                break;
            case Way.Sofa: lab.Sleep(); break;
            case Way.Grow: bool ready = lab.grow.AnyReady; foreach (var glass in SaltGrow.All) { if (!ready) lab.grow.Start(lab, glass); else if (lab.grow.Take(glass) && !(glass == SaltGrow.Kind.Flake && lab.friends.Seen("luka") == 0)) coins += lab.grow.Sell(glass); } break;
            case Way.Paint: case Way.Slate: Ensure(lab.rooms.Keep(lab, (SaltRooms.Room)(at - Way.Paint), new string('1', SaltRooms.Wide * SaltRooms.High), out int drawn), at + " keeps a drawing"); coins += drawn; break;
            case Way.Bubbles: lab.rooms.Lather(lab); Ensure(lab.rooms.Blow(), "A bubble"); coins += lab.rooms.Free(lab, 12); break;
            case Way.Notices: lab.asks.seen = true; break;
            case Way.Nika: coins += school.Light(lab); break;
            case Way.Lights: foreach (int cup in school.Cups()) if (school.Fill(cup, lab, out int pay)) { coins += pay; break; } break;
            case Way.Giorgi: coins += school.Melt(lab); break;
            case Way.Ana:
                if (ink.Open(lab) && ink.Claim() || ink.Open(lab) && ink.Accept(lab)) break;
                int prize = school.show.Begin(lab); coins += prize;
                if (prize == 0 && !(school.show.Open(lab) && school.show.Accept(lab))) coins += school.Paint(lab);
                break;
            case Way.Inks: Match(ink); break;
            case Way.Flowers: school.Pick(lab); lab.makes.Cabbage(lab); break;
            case Way.Crates: school.Dig(lab); lab.makes.Crate(lab); break;
            case Way.Ketevan:
                if (lab.makes.Buy(lab.makes.Lead(lab, coins).kind, ref coins)) break;
                foreach (var ask in lab.asks.list) { var asked = (SaltMakes.Kind)SaltAsks.Make(ask.item); if (ask.Open && lab.makes.Source(lab, coins, asked) == Way.Ketevan) { lab.makes.Buy(asked, ref coins); return; } }
                foreach (string item in Wanted(lab)) { var wanted = (SaltMakes.Kind)SaltAsks.Make(item); if (item != "flake" && lab.makes.Source(lab, coins, wanted) == Way.Ketevan) { lab.makes.Buy(wanted, ref coins); break; } }
                break;
            case Way.Mariam: if (!school.valve.Claim(lab)) school.valve.Accept(lab); break;
            case Way.Barrel: if (school.valve.Claim(lab)) break; school.valve.arm = 0.6f; school.valve.Finish(lab); break;
            case Way.Gate: school.garden.Morning(lab.day); school.garden.wet = 7; break;
            case Way.Beds: school.garden.Morning(lab.day); for (int bed = 0; bed < SaltGarden.Beds; bed++) school.garden.Pick(bed, school); break;
        }
    }
    /// <summary>What a friend with a recipe would like and what the bare places need.</summary>
    private static IEnumerable<string> Wanted(SaltLab lab)
    {
        if (lab.friends.Want(lab).item is string gift) yield return gift;
        for (int i = 0; i < SaltRooms.Places; i++) if (lab.rooms.Bare(lab, i)) yield return SaltRooms.PlaceItem(i);
    }
    /// <summary>What the bench asks for, until it is sold or only time helps.</summary>
    private static void MakeOne(SaltMakes makes, SaltMakes.Kind kind, ref int coins, bool keep = false)
    {
        for (int i = 0; i < 20 && (keep ? makes.pieces[(int)kind] == 0 : !makes.Taught(kind)); i++)
            switch (makes.Next(kind))
            {
                case SaltMakes.Step.Part: string part = makes.Missing(kind); Ensure(part == "colour" ? makes.Paint(kind, 1) : makes.Add(kind, part), kind + " takes " + part); break;
                case SaltMakes.Step.Finish: Ensure(makes.Finish(kind, out int tip), kind + " is finished"); coins += tip; break;
                case SaltMakes.Step.Use: Ensure(makes.Use(kind), kind + " is tried"); break;
                case SaltMakes.Step.Sell: coins += makes.Sell(kind); break;
                default: return;
            }
    }
    private static void Match(SaltInk ink) { ink.strip = new InkStrip { left = 0, right = 1, front = SaltInk.Mark }; ink.Match(SaltInk.Answer(ink.matched), ink.strip); ink.strip = new InkStrip(); }

    private static IEnumerable<float> LeadRoute(string folder)
    {
        Start("never lost"); for (int i = 0; i < 4; i++) { FollowRules(Idea.Tube); FollowRules(Idea.Fan); } // the requests are random
        yield return 0.5f; // that was one long frame, which would use up the wait below
       
        GameSaveManager.TestDirectory = Path.Combine(folder, "lead"); Relaunch(); yield return 1.5f; Greeted(); yield return 0.5f;
        // Straight after the first crystals, with the tube chosen: where the owner was lost.
        Lab.walked = Lab.sawCrystals = Lab.planPinned = true; Lab.portions = Lab.pours = 1; Lab.products.sold = Lab.products.tried = 1; Lab.wide.spot = 1;
        Save.Commit(); Relaunch(); yield return 1.5f;
        Ensure(Lead == Way.Filter && !Pointer.Instance.Arrow && Pointer.Instance.Words == "", "The tube leads to the filter: " + Lead);
        foreach (var wait in Until("the pause", () => Pointer.Instance.Arrow && Pointer.Instance.Words != "", 11)) yield return wait; foreach (var _ in Phone("lead-arrow")) yield return 0.3f;
        var bench = SaltBench.Open(true); yield return 0.5f; Ensure(!Pointer.Instance.Arrow, "It leaves when a bench opens");
        Lab.PlacePaper(); foreach (var wait in Until("the tube's words", () => bench.Instruction.Contains("მილი"), 6)) yield return wait; yield return 1f; foreach (var _ in Phone("lead-tube")) yield return 0.3f;
        bench.Drop("tube", SaltBench.StandAt); foreach (var wait in Until("the way to the dish", () => bench.Instruction.Contains("კრისტალების მაგიდასთან დადგი"), 8)) yield return wait; yield return 1f; foreach (var _ in Phone("lead-away")) yield return 0.3f;
        bench.Close(); yield return 0.6f; Ensure(Lead == Way.Crystals, "And the crystals glow: " + Lead);
        bench = SaltBench.Open(false); foreach (var wait in Until("the dish's words", () => bench.Instruction.Contains("მილის ბოლოში"), 6)) yield return wait; yield return 0.8f; foreach (var _ in Phone("lead-dish")) yield return 0.3f;
        Ensure(Lab.PlaceDish(Lab.narrow, 0), "A dish under the tube"); foreach (var wait in Until("back to the filter", () => bench.Instruction.Contains("ახალი ნიმუში"), 8)) yield return wait; bench.Close(); yield return 0.6f; Ensure(Lead == Way.Filter, "Then a sample: " + Lead);
        bench = SaltBench.Open(true); yield return 0.4f; Ensure(Lab.PourSample(), "It is poured"); foreach (var wait in Until("watching the tube", () => bench.Instruction.Contains("მილით"), 8)) yield return wait; yield return 0.6f; foreach (var _ in Phone("lead-flow")) yield return 0.3f;
        Wait("the tube", () => Lab.funnel.Empty, 40); Ensure(!Lab.Dripping || Lab.funnel.Total < 0.01f, "Nearly dry"); yield return 0.3f; Ensure(!Lab.Dripping, "The last trace drains too"); for (float end = Time.unscaledTime + 10; !bench.Instruction.Contains("თვითონ ჩავიდა"); ) { Ensure(Time.unscaledTime < end, "Go and see, not: " + bench.Instruction + " / " + bench.Headline + " " + JsonUtility.ToJson(Lab.narrow)); yield return 0.2f; } bench.Close(); yield return 0.4f;
        Wait("the dish", () => Lab.narrow.Ready, 200); yield return 0.5f; Ensure(Lead == Way.Crystals && Lab.Collect(Lab.narrow) && Lab.Knows(SaltLab.Lesson.Tube) && !Lab.Learning, "Used once, the tube needs no more help");

        // Out at school, the people show what they want and every room leads on to the next.
        Lab.battery.worked = Lab.lampPinned = Lab.fanPinned = true; Lab.PlaceFan(); Lab.Learn(SaltLab.Lesson.Fan); Lab.jars = 3; Lab.sold = 1; Lab.shelf = 1; Lab.portions = 3; Lab.school.visited = true; Lab.school.flowers = 2; Lab.products.saltedMade = 3; Lab.packed = 0;
        foreach (string room in new[] { "hallway", "storage", "greenhouse", SchoolAreas.Courtyard, "exhibition", SaltRooms.Upstairs, SaltRooms.Art, SaltRooms.Wash, SaltRooms.Lessons })
        {
            if (Game.Personal.Inside) { LabSchool.GoOut(Game); yield return 1f; }
            Game.Areas.Move(room); yield return 1.6f; Ensure(Glows() > 0, room + ": something glows for " + Lead + " at " + Pointer.Instance.Target);
            if (room is "hallway" or "storage" or SchoolAreas.Courtyard) { string who = room == "hallway" ? "nika" : room == "storage" ? "giorgi" : "mariam"; Ensure(Game.Classmates.Find(n => n.Def.ID == who).Wish != null, who + " shows a wish"); Ensure(SaltLead.Area(Lead) == room && LeadsOut, "What waits in this room comes first: " + Lead); }
            foreach (var _ in Phone("lead-" + room)) yield return 0.3f;
        }
        Note("done");
    }

    /// <summary>How many things in this room are lit as the next thing to do.</summary>
    private static int Glows()
    {
        int count = 0;
        foreach (var focus in Object.FindObjectsByType<Focus>(FindObjectsSortMode.None))
            if (focus.isActiveAndEnabled && focus.IsObjective && focus.ShownKind != Glow.Hidden && Vector2.Distance(focus.Spot, Game.player.transform.position) < 25) count++;
        foreach (var npc in Game.Classmates) if (npc.Present && Missions.IsTarget(npc.transform.position)) count++;
        return count;
    }
}
