using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Hint = ChemistryGame.Workshop.Hint;
using Kind = ChemistryGame.Workshop.Kind;
using Table = ChemistryGame.Workshop.Table;

/// <summary>Phase 5.4: the testing stand's comparisons, and the six sessions run by a scripted player to find where nothing is left to do.</summary>
public static partial class ConnectedLabChecks
{
    private static void StandRules()
    {
        var shop = new Workshop { rooms = 3, been = 7, taken = 3, found = Workshop.Fitted | Workshop.Gas, planter = Workshop.Works, sown = 1, harvests = 1, split = true }; shop.Settle(); shop.Choose(Kind.Dish); shop.jars = 1; shop.holders = 1;
        Ensure(shop.Next == Hint.Test && !shop.CanBuild && !shop.Build(), "Not before the gas was tried"); shop.found |= Workshop.Candle; shop.jars = 0; Ensure(shop.Next == Hint.Build && !shop.Build(), "Not without a jar"); shop.jars = 1; int coins = 999;
        Ensure(shop.Add(Kind.Stand) == null && shop.Build() && !shop.Build() && shop.holders == 0 && shop.jars == 0 && shop.doses == 3 && !shop.Buy(Kind.Stand, ref coins), "Made once, of a holder and a jar");
        var stand = shop.Add(Kind.Stand); Ensure(stand != null && shop.Add(Kind.Stand) == null && shop.Next == Hint.Compare && !shop.PourIn(stand), "It stands");
        // liquid, gas and flask of each side, with or without the juice; what they show together
        int Try(int left, int gasLeft, int right, int gasRight, bool dye, float saltLeft = 0, float saltRight = 0)
        {
            shop.Drain(stand); shop.doses = 9;
            void Fill(int side, int what, float salt) { if (salt > 0) { shop.Hand = new SaltMix(30, salt, 0); Ensure(shop.FillTube(stand, side, what, true) && shop.Hand.water < 0.01f, "From the flask"); } else Ensure(shop.FillTube(stand, side, what) && !shop.FillTube(stand, side, what), "Filled once"); }
            Fill(0, left, saltLeft); Fill(1, right, saltRight); if (dye) Ensure(shop.Dye(stand) && !shop.Dye(stand), "Dyed once");
            for (int i = 0; i < gasLeft; i++) Ensure(shop.Bubble(stand, 0), "Gas left"); for (int i = 0; i < gasRight; i++) Ensure(shop.Bubble(stand, 1), "Gas right");
            return Workshop.Finding(stand);
        }
        const int W = Workshop.Liquid, L = Workshop.Limewater, V = Workshop.Vinegar;
        Ensure(Try(L, 1, W, 1, false) == 0 && Try(W, 1, L, 1, true) == 0 && Try(L, 0, V, 0, true) == 1 && Try(W, 1, W, 0, true) == 2 && Try(L, 2, L, 1, false) == 3 && Try(W, 1, W, 1, true, 0, 9) == 4 && Try(W, 1, W, 1, true, 9, 0) == 4, "Every finding, either way round");
        Ensure(Try(W, 1, W, 1, true) == -1 && Try(L, 1, W, 0, true) == -1 && Try(L, 0, V, 0, false) == -1 && Try(W, 0, W, 1, true, 0, 9) == -1 && Workshop.Differences(stand) == 2 && Try(W, 0, W, 1, false) == -1, "Nothing from the same, from two changes at once, or without the juice");
        shop.Hand = new SaltMix(50, 10, 5); shop.Drain(stand); Ensure(!shop.FillTube(stand, 0, W, true), "Only clear water from the flask"); shop.Hand = new SaltMix();
        Try(L, 1, W, 1, false); shop.Step(0.1f); Ensure(shop.noticed == 1 && shop.Next == Hint.Plate && !shop.Note(stand), "Seen, and a plate is wanted"); shop.plates = 1; Ensure(shop.Note(stand) && !shop.Note(stand) && shop.notes == 1 && shop.plates == 0 && shop.Next == Hint.Kit, "On the wall once");
        var mold = new Table { kind = Kind.Mold, shape = 1 }; Ensure(shop.ChangeForm(mold, 2) && !shop.ChangeForm(mold, 2) && !shop.ChangeForm(mold, 4) && mold.shape == 2, "The third form"); mold.cast = true; mold.wet = 0.6f; mold.hard = 1; Ensure(shop.Release(mold) == Workshop.Cast.Good && shop.plates == 2, "Two plates at once");
        string saved = JsonUtility.ToJson(shop); var copy = JsonUtility.FromJson<Workshop>(saved); copy.Settle(); Ensure(JsonUtility.ToJson(copy) == saved && copy.built && copy.notes == 1, "The stand survives a save"); shop.Drain(stand); Ensure(shop.Store(stand) && shop.Add(Kind.Stand) != null, "Put away, it comes back free");
    }

    /// <summary>A player who knows what to do: the clock counts hands, feet and empty waiting apart. Real players take longer; the shares and the longest wait are what it is for.</summary>
    private sealed class Pace
    {
        public readonly Workshop Shop = new Workshop(); public readonly SaltLab Lab = new SaltLab();
        public float Time, Hands, Feet, Wait, Longest, First; public string LongestAt = ""; private Vector2 at = new Vector2(9, 6); public readonly List<float> Marks = new List<float>();
        private void Pass(float seconds) { for (float t = 0; t < seconds; t += 0.05f) Shop.Step(0.05f); Time += seconds; }
        private const float Speed = 4.9f, Opens = 1, Move = 2.5f;
        public void Go(Table table) { var to = table.Corner + new Vector2(1.5f, -0.6f); float d = Vector2.Distance(at, to) * 1.15f / Speed; at = to; Pass(d + Opens); Feet += d; Hands += Opens; }
        public void Do(bool ok, string what, float seconds = Move) { Ensure(ok, "The scripted player can " + what); Pass(seconds); Hands += seconds; }
        public void Plan(System.Func<bool> act, string what) => Do(act(), what, 6);
        public void Until(System.Func<bool> done, string what, float limit = 240) { float from = Time; while (!done()) { Ensure(Time - from < limit, "The wait for " + what + " ends"); Pass(0.1f); } float took = Time - from; Wait += took; if (took > Longest) { Longest = took; LongestAt = what; } }
        public Table One(Kind kind) => Shop.tables.Find(t => t.kind == kind);
        public void Mark() => Marks.Add(Time);
    }

    /// <summary>One starter result by hand, from a joined line.</summary>
    private static void MakeOne(Pace p, Kind kind)
    {
        var shop = p.Shop; Table source = p.One(Kind.Source), filter = p.One(Kind.Filter), end = p.One(kind);
        p.Plan(() => shop.Connect(filter, end), "join " + kind); if (kind == Kind.Heater) { var cooler = p.One(Kind.Cooler); p.Plan(() => shop.Connect(end, cooler), "join the cooler"); }
        p.Go(source); p.Do(shop.Pour(source), "pour"); if (!source.Valved) { p.Do(shop.FitValve(source), "fit the valve"); p.Do(shop.FitValve(source), "fit the handle"); p.Do(true, "turn it"); }
        if (kind == Kind.Heater)
        {
            var cooler = p.One(Kind.Cooler); if (!cooler.coil) { p.Go(cooler); p.Do(shop.FitCoil(cooler), "fit the coil"); }
            p.Go(end); p.Until(() => end.mix.water > 10, "brine at the heater"); end.heat = 0.8f; p.Do(true, "light it"); p.Until(() => cooler.mix.water > 60, "drops"); p.Go(cooler); p.Do(shop.Fill(cooler), "take the water"); p.Do(true, "dry a drop", 4); shop.Hand.Take(1);
        }
        else if (kind == Kind.Dish) { p.Go(end); p.Until(() => end.Dry, "dry salt"); p.Do(shop.Collect(end, p.Lab) > 0, "collect"); }
        else { p.Go(end); p.Until(() => end.crystal >= 3, "a crystal"); p.Do(shop.Keep(end), "keep it"); }
        if (p.First == 0) p.First = p.Time;
    }
    /// <summary>A flask of clear brine from the filter.</summary>
    private static void Brine(Pace p)
    {
        var shop = p.Shop; Table source = p.One(Kind.Source), filter = p.One(Kind.Filter); if (shop.From(filter) != null) p.Plan(() => { shop.Disconnect(shop.From(filter)); return true; }, "take the pipe off");
        if (filter.sand > 45) { p.Go(filter); p.Do(shop.Clean(filter), "change the paper"); }
        p.Go(source); p.Do(shop.Pour(source), "pour"); p.Go(filter); p.Until(() => filter.mix.water > 95, "clear brine"); p.Do(shop.Fill(filter), "fill the flask");
    }
    private static void CastOne(Pace p, int shape)
    {
        var shop = p.Shop; var mold = p.One(Kind.Mold); p.Go(mold); if (mold.shape != shape) p.Do(shop.ChangeForm(mold, shape), "change the form", 1.5f);
        if (shop.To(mold) != null) p.Until(() => mold.mix.water >= 85, "water through the pipe"); else if (mold.mix.water < 95) p.Do(shop.PourIn(mold), "pour water in"); for (int i = 0; i < 4; i++) p.Do(shop.AddPowder(mold), "add plaster", 1.5f);
        shop.Stir(mold, 4); p.Do(true, "stir", 4); p.Do(shop.PourForm(mold), "fill the form"); p.Until(() => mold.hard >= 1, "hard plaster"); p.Do(shop.Release(mold) == Workshop.Cast.Good, "open it");
    }
    private static void Jar(Pace p)
    {
        var shop = p.Shop; var reactor = p.One(Kind.Reactor); p.Go(reactor); if (reactor.mix.water < Workshop.Bath) p.Do(shop.PourIn(reactor), "fill the bath");
        if (reactor.powder < 1.2f) p.Do(shop.AddPowder(reactor), "add chalk"); if (reactor.acid <= Workshop.AcidPour) p.Do(shop.AddAcid(reactor), "add vinegar"); reactor.open = 0.55f; p.Do(true, "open the tap"); p.Until(() => reactor.gas >= Workshop.JarSize, "a jar of gas"); reactor.open = 0; p.Do(shop.TakeJar(reactor), "take the jar");
    }

    private static Pace Sessions(Kind first, int layout)
    {
        var p = new Pace(); var shop = p.Shop; shop.planter = Workshop.Works; shop.sown = shop.harvests = 1; shop.split = shop.shared = true; shop.Settle(); p.Do(true, "choose", 6); shop.Choose(first); Table source = p.One(Kind.Source), filter = p.One(Kind.Filter);
        if (layout == 1) { shop.Move(filter, 7, 1); shop.Move(source, 1, 1); } else if (layout == 2) { shop.Move(source, 1, 7); shop.Move(filter, 13, 1); }
        p.Plan(() => shop.Connect(source, filter), "lay the first pipe"); MakeOne(p, first);
        // 1: a second result from the same water opens the hot room.
        var second = first == Kind.Seed ? Kind.Dish : Kind.Seed; p.Plan(() => { bool ok = shop.Add(second) != null; return ok; }, "add a table"); MakeOne(p, second); p.Mark(); Ensure(shop.rooms == 2, "Two results open the hot room"); shop.been |= 2;
        // 2 and 3: water carried over, and the holder.
        Brine(p); CastOne(p, 0); p.Go(source); p.Do(shop.FitHolder(source), "fit the holder"); p.Mark(); Ensure(shop.rooms >= 3, "The holder opens the gas room"); shop.been |= 4;
        // 4: the reaction.
        Brine(p); Jar(p); p.Do(shop.Try(Workshop.Candle), "try the candle", 5); p.Mark();
        // 5: a pipe takes over the trip to the hot room.
        var mold = p.One(Kind.Mold); p.Plan(() => shop.Connect(filter, mold), "lay a pipe through the wall"); p.Go(source); p.Do(shop.Pour(source), "pour"); p.Mark();
        // 6: the stand, its first comparison, and all five on the wall.
        CastOne(p, 0); Jar(p); p.Do(shop.Build(), "build the stand", 6); if (shop.Count(Kind.Reactor) > 0) { var stand = shop.Add(Kind.Stand, 2); Ensure(stand != null, "Room for the stand"); }
        var tubes = p.One(Kind.Stand); p.Go(tubes); Compare(p, tubes, 2, 1, 1, 1, false, 0); p.Mark(); int left = 5;
        void Plates() { if (shop.plates > 0) return; p.Go(source); p.Do(shop.Pour(source), "pour"); CastOne(p, 2); }
        void Gas(int need) { if (shop.doses >= need) return; if (shop.jars == 0) Jar(p); p.Go(tubes); shop.doses = 0; p.Do(shop.LoadJar(), "load the jar"); }
        Plates(); p.Go(tubes); p.Do(shop.Note(tubes), "note it"); left--;
        foreach (var (a, ga, b, gb, dye, find) in new[] { (2, 0, 3, 0, true, 1), (1, 1, 1, 0, true, 2), (2, 1, 2, 2, false, 3), (1, 1, 1, 1, true, 4) })
        {
            if (find == 4) { Plates(); p.Plan(() => { shop.Disconnect(shop.From(filter)); return true; }, "take the pipe off"); Brine(p); }
            Plates(); Gas(ga + gb); p.Go(tubes); p.Do(shop.Drain(tubes), "rinse"); Compare(p, tubes, a, ga, b, gb, dye, find); p.Do(shop.Note(tubes), "note " + find); left--;
        }
        p.Mark(); Ensure(left == 0 && shop.notes == 31 && shop.Next == Hint.Kit, "All five are on the wall"); return p;
    }
    private static void Compare(Pace p, Table tubes, int a, int gasA, int b, int gasB, bool dye, int find)
    {
        var shop = p.Shop; p.Do(shop.FillTube(tubes, 0, a), "fill the left"); p.Do(shop.FillTube(tubes, 1, b, find == 4), "fill the right"); if (dye) p.Do(shop.Dye(tubes), "drip the juice");
        for (int i = 0; i < gasA; i++) p.Do(shop.Bubble(tubes, 0), "gas on the left"); for (int i = 0; i < gasB; i++) p.Do(shop.Bubble(tubes, 1), "gas on the right"); Ensure(Workshop.Finding(tubes) == find, "Finding " + find + ": " + Workshop.Finding(tubes));
    }

    /// <summary>
    /// Chapter 6 from the planter to the finished corner: active seconds in the workshop and outside, the walks between and what is left to wait for.
    /// Doors and walks are the Play routes' own (about 2.5 s a room); time spent watching the kittens or on the school's errands is not in it.
    /// </summary>
    private static string LoopPacing()
    {
        var p = Sessions(Kind.Dish, 0); var shop = p.Shop; shop.planter = Workshop.Asked; shop.sown = shop.harvests = 0; shop.split = false; shop.rooms = 4; float hands = p.Hands, feet = p.Feet, start = p.Time, waited = p.Wait, outside = 0, transit = 0; int trips = 0;
        void Pass(float seconds) { shop.Ripen(seconds); p.Do(true, "pass", seconds); p.Hands -= seconds; }
        void Trip(params float[] stops) { trips++; Pass(20); transit += 20; foreach (float stop in stops) { Pass(stop); outside += stop; } } // four rooms there, four back
        void Water() { if (shop.From(p.One(Kind.Filter)) == null) p.Plan(() => shop.Connect(p.One(Kind.Source), p.One(Kind.Filter)), "lay the pipe again"); Brine(p); }
        void Grown() { float from = p.Time; while (!shop.Ripe) { shop.Ripen(0.1f); p.Do(true, "wait", 0.1f); p.Hands -= 0.1f; } p.Wait += p.Time - from; }
        // The wick, its holder, and the planter in place with something in it.
        var strips = shop.Add(Kind.Strips, 3); Ensure(strips != null, "Room for the materials table"); p.Go(strips); p.Do(shop.Hang(strips, 0, Workshop.Wool), "hang"); p.Do(shop.Hang(strips, 1, Workshop.Microfibre), "hang"); p.Do(shop.Dip(strips), "dip", 9); Water(); CastOne(p, 0); p.Go(strips); p.Do(shop.FitWick(strips, 1), "fit the wick");
        Trip(6); Ensure(shop.Install() && shop.Sow(Workshop.Loofah), "Planted"); shop.Ripen(3); float before = p.Time;
        // While it grows: the pipe part, a jar, the stage.
        Water(); CastOne(p, 3); Jar(p); shop.Ripen(p.Time - before); Trip(35); before = p.Time; Water(); CastOne(p, 0); shop.Ripen(p.Time - before); Grown();
        Trip(4, 12); Ensure(shop.Harvest() && shop.Sow(Workshop.Rubber) && shop.Mend(Workshop.Cushion), "The cushion"); before = p.Time;
        p.Go(p.One(Kind.Reactor)); p.Do(shop.SetSeal(Workshop.Wool), "a wool seal"); p.Do(shop.Press(), "press", 5); Water(); CastOne(p, 0); shop.Ripen(p.Time - before); Ensure(shop.holders >= 2, "Two holders");
        Trip(12); Ensure(shop.Mend(Workshop.Canopy), "The canopy"); Grown(); Trip(4); Ensure(shop.Harvest(), "Rubber");
        p.Go(p.One(Kind.Reactor)); p.Do(shop.SetSeal(Workshop.Rubber) && shop.Tighten(1) && shop.Tighten(1), "a rubber seal"); p.Do(shop.Press(), "press", 5); p.Do(shop.Assemble(), "the switch"); p.Plan(() => shop.Add(Kind.Switch) != null, "place it");
        Trip(12, 10); Ensure(shop.Mend(Workshop.Bowl) && shop.Adopt(1), "The bowl and a kitten");
        float inside = p.Hands - hands + p.Feet - feet, share = outside / (outside + inside); Ensure(share > 0.1f && share < 0.45f, "Outside share " + share);
        return $"Chapter 6 loop: {p.Time - start:0} s; workshop {inside:0}, outside {outside:0} ({share:P0} of active time), between them {transit:0} in {trips} trips, waiting {p.Wait - waited:0}";
    }

    /// <summary>Three first choices in three layouts, without Play mode. The table goes to Logs/workshop-pacing.txt.</summary>
    [MenuItem("Chemistry Lab/Check workshop pacing")]
    public static void RunWorkshopPacing()
    {
        var text = new StringBuilder("start, layout: first result | end of session 1, 3, 4, 5, first comparison, all five | hands feet waiting | longest wait\n"); float worst = 0, slowest = 0, feet = 0, wait = 0;
        foreach (var first in new[] { Kind.Dish, Kind.Heater, Kind.Seed }) for (int layout = 0; layout < 3; layout++)
        {
            var p = Sessions(first, layout); worst = Mathf.Max(worst, p.Longest); slowest = Mathf.Max(slowest, p.First); feet = Mathf.Max(feet, p.Feet / p.Time); wait = Mathf.Max(wait, p.Wait / p.Time);
            text.AppendLine($"{first}, {layout}: {p.First:0} | {string.Join(" ", p.Marks.Select(m => m.ToString("0")))} | {p.Hands / p.Time:P0} {p.Feet / p.Time:P0} {p.Wait / p.Time:P0} | {p.Longest:0} s, {p.LongestAt}");
        }
        text.AppendLine(LoopPacing());
        File.WriteAllText("Logs/workshop-pacing.txt", text.ToString());
        Ensure(slowest < 90 && worst <= 40 && feet < 0.25f && wait < 0.35f, "Pacing: first result " + slowest + ", longest wait " + worst + ", feet " + feet + ", waiting " + wait);
        Debug.Log("WORKSHOP_PACING_PASSED\n" + text);
    }

    /// <summary>The stand as it is played: made from the plan, a first comparison by hand, a plate, and the wall after a relaunch.</summary>
    [MenuItem("Chemistry Lab/Check workshop stand")]
    public static void RunWorkshopStand() => Run(folder => Record("workshop-stand", StandRoute(folder), folder));
    private static IEnumerable<float> StandRoute(string folder)
    {
        Start("workshop-stand"); GameSaveManager.TestDirectory = Path.Combine(folder, "workshop-stand"); Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Card().Confirm();
        foreach (var wait in Until("the first choice", () => WorkshopRoom.Inside && LabUI.AnyOpen, 8)) yield return wait; Named(WorkshopRoom.Name(Kind.Dish)).onClick.Invoke(); yield return 0.6f;
        var shop = Lab.workshop; var room = WorkshopRoom.Instance; shop.Pour(shop.tables[0]); shop.Connect(shop.tables[0], shop.tables[1]); yield return 0.4f; Ensure(shop.Next == Hint.Valve, "The valve is offered while it runs"); foreach (var _ in Phone("stand-valve-hint")) yield return 0.1f; WorkshopTable.Open(shop.tables[0]); yield return 1.2f; foreach (var _ in Phone("stand-valve-lead")) yield return 0.1f; LabUI.CloseTop(); yield return 0.4f;
        shop.planter = Workshop.Works; shop.sown = shop.harvests = 1; shop.split = true; shop.taken = 3; shop.found = 255 - Workshop.Lime; shop.been = 7; yield return 0.8f; Ensure(shop.rooms == 4, "All rooms"); shop.holders = 1; yield return 0.3f; foreach (var _ in Phone("stand-hint")) yield return 0.1f;
        Game.player.GetComponent<Rigidbody2D>().position = room.World(new Vector2(WorkshopRoom.Middle(2) + 2, 4)); yield return 0.6f; WorkshopLayout.Open(2); yield return 0.8f; CardButton("+ მაგიდა").onClick.Invoke(); yield return 0.5f; Ensure(!Named(WorkshopRoom.Name(Kind.Stand)).interactable, "Not without the gas"); LabUI.CloseTop(); yield return 0.4f;
        shop.jars = 1; CardButton("+ მაგიდა").onClick.Invoke(); yield return 0.5f; foreach (var _ in Phone("stand-store")) yield return 0.1f; foreach (var _ in Phone("stand-store-16x9", 1280)) yield return 0.1f; Named(WorkshopRoom.Name(Kind.Stand)).onClick.Invoke(); yield return 0.5f;
        var stand = shop.tables.Find(t => t.kind == Kind.Stand); Ensure(stand != null && stand.room == 2 && shop.holders == 0 && shop.jars == 0, "Put together"); WorkshopLayout.Current.GetComponentInParent<LabWindow>().Close(); yield return 0.8f; foreach (var _ in Phone("stand-room")) yield return 0.1f;

        foreach (var wait in Use(Workshop.Area, WorkshopRoom.Foot(stand) + new Vector2(0, -0.6f))) yield return wait; yield return 0.8f; var bench = WorkshopTable.Current; Ensure(bench != null, "It opens"); foreach (var _ in Phone("stand-empty")) yield return 0.1f;
        Drag(bench.BoardRect, bench.Tile("limewater"), new Vector2(-170, -40)); Ensure(stand.left.what == Workshop.Limewater && stand.right.what == 0, "Into the left one"); yield return 0.3f; Drag(bench.BoardRect, bench.Tile("plain"), new Vector2(50, -40)); Ensure(stand.right.what == Workshop.Liquid, "And the right one"); yield return 0.3f;
        Drag(bench.BoardRect, bench.Tile("bubble"), new Vector2(400, 150)); Ensure(shop.doses == 3, "A miss wastes no gas"); Drag(bench.BoardRect, bench.Tile("bubble"), new Vector2(-170, -40)); yield return 0.4f; Ensure(bench.Do("bubble") && stand.left.gas == 1 && stand.right.gas == 1, "A tap takes the one without gas"); yield return 0.6f; foreach (var _ in Phone("stand-bubbles")) yield return 0.1f; yield return 2.5f;
        Ensure(shop.noticed == 1 && bench.Headline.Contains("ორი პასუხი"), "The first finding: " + bench.Headline); foreach (var _ in Phone("stand-first")) yield return 0.1f; shop.plates = 1; yield return 0.3f; int coins = Save.Data.chemCoins; Drag(bench.BoardRect, bench.Tile("note"), bench.PlaceFor("note")); Ensure(shop.notes == 1 && Save.Data.chemCoins == coins + Workshop.NotePay, "On a plate"); yield return 0.6f; foreach (var _ in Phone("stand-note")) yield return 0.1f;
        Ensure(bench.Do("drain"), "Rinsed"); shop.jars = 1; shop.doses = 0; yield return 0.3f; Ensure(bench.Do("load") && bench.Do("limewater", 0) && bench.Do("sour", 1) && bench.Do("dye"), "The next one"); yield return 4; foreach (var _ in Phone("stand-colours-16x9", 1280)) yield return 0.1f; Ensure(bench.Headline.Contains("ორი ფერი"), "Two colours: " + bench.Headline); LabUI.CloseTop(); yield return 0.5f;
        shop.notes = 31; yield return 0.3f; foreach (var _ in Phone("stand-wall")) yield return 0.1f; shop.notes = 1; Save.Commit(); Relaunch(); yield return 1.5f; Ensure(Lab.workshop.built && Lab.workshop.notes == 1 && Lab.workshop.tables.Exists(t => t.kind == Kind.Stand && t.right.dye), "The stand and its tubes are still there");
        var mold = Lab.workshop.tables.Find(t => t.kind == Kind.Mold); Game.Personal.Move(true); Game.Areas.Move(Workshop.Area); yield return 1; Lab.workshop.notes = 0; WorkshopTable.Open(mold); yield return 1.2f; foreach (var _ in Phone("stand-forms-lead")) yield return 0.1f;
        Lab.workshop.tilted = true; Lab.workshop.notes = 1; mold.mix = new SaltMix(100, 0, 0); mold.powder = 160; Lab.workshop.Hand = new SaltMix(50, 0, 0); mold.mix.water = 90; yield return 0.5f; bench = WorkshopTable.Current;
        foreach (int shape in new[] { 1, 0, 2 }) { bench.Tile("form" + shape).GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.4f; Ensure(mold.shape == shape, "Its own button picks form " + shape); }
        foreach (var _ in Phone("stand-forms")) yield return 0.1f; foreach (var _ in Phone("stand-forms-16x9", 1280)) yield return 0.1f; Ensure(bench.Tile("pour") != null && bench.Tile("give") != null && bench.Tile("powder") != null, "All six fit"); Ensure(bench.Do("form1") && mold.shape == 1 && !bench.Do("form1"), "Back to the star"); LabUI.CloseTop(); yield return 0.3f; Note("done");
    }
}
