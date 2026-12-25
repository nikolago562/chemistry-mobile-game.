using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Hint = ChemistryGame.Workshop.Hint;
using Kind = ChemistryGame.Workshop.Kind;
using Table = ChemistryGame.Workshop.Table;
using Way = ChemistryGame.SaltLead.Spot;

/// <summary>Phase 6.2: two crops, the materials room, the leak test and the switch.</summary>
public static partial class ConnectedLabChecks
{
    private static void CropRules()
    {
        const int L = Workshop.Loofah, R = Workshop.Rubber, W = Workshop.Wool;
        var lab = new SaltLab(); var shop = lab.workshop = new Workshop { rooms = 3, been = 7, walked = 3, shared = true, taken = 3, found = 127, built = true, notes = 1, planter = Workshop.Works, wick = new Workshop.Strip { what = Workshop.Microfibre } };
        shop.Settle(); shop.Choose(Kind.Dish); Run(shop, 0.1f); Ensure(shop.rooms == 4 && shop.Next == Hint.Sow && SaltLead.Next(lab, 0, 0, true).at == Way.Planter, "A working planter opens the materials room and asks for a crop");

        // Real time, a second crop, and a wick that makes it quicker.
        Ensure(!shop.Sow(W) && !shop.Harvest() && shop.Sow(L) && !shop.Sow(R) && !shop.PlanterLeads && shop.Next == Hint.Part, "Sown, and there is something to do meanwhile: " + shop.Next);
        float first = shop.GrowSeconds; shop.Ripen(first / 2); Ensure(!shop.Ripe && !shop.Harvest() && first > 120 && first < 240, "The first takes a few minutes: " + first);
        shop.Ripen(9999); Ensure(shop.Ripe && shop.PlanterLeads && shop.Next == Hint.Harvest && shop.Harvest() && shop.loofah == Workshop.Pieces && shop.crop == 0 && !shop.PlanterLeads, "Brought in");
        shop.Sow(R); float slow = shop.GrowSeconds; var strips = shop.Add(Kind.Strips, 3); Ensure(strips != null && strips.room == 3, "The table stands in its own room");
        Ensure(!shop.Hang(strips, 0, R) && shop.Hang(strips, 0, L) && shop.Fold(strips, 0) && shop.Hang(strips, 1, W) && shop.Dip(strips), "Loofah hangs, rubber is not there yet"); Run(shop, 9); int holders = shop.holders;
        Ensure(shop.Better(strips, 0) && !shop.Better(strips, 1) && shop.FitWick(strips, 0) && shop.planter == Workshop.Works && shop.holders == holders && shop.loofah == Workshop.Pieces - 1 && shop.GrowSeconds < slow * 0.8f, "A better wick needs no new holder and grows faster");
        shop.Ripen(9999); shop.Harvest(); Ensure(shop.rubber == Workshop.Pieces, "Rubber too"); shop.Drain(strips); shop.Hang(strips, 0, R); shop.Hang(strips, 1, W); shop.Dip(strips); Run(shop, 9); Ensure(Workshop.Height(strips, 0) == 0, "Useless as a wick"); shop.Drain(strips);

        // The seal: every material leaks but rubber, and that only when it sits right. One jar lasts for all the tries.
        Ensure(shop.Next == Hint.Part && !shop.SetSeal(R), "A cast part first"); var mold = shop.Add(Kind.Mold) ?? shop.tables.Find(t => t.kind == Kind.Mold); Ensure(shop.ChangeForm(mold, 3), "Its form");
        mold.mix.water = 60; for (int i = 0; i < 3; i++) shop.AddPowder(mold); mold.mix.water = 72; shop.Stir(mold, 4); Ensure(shop.PourForm(mold), "Poured"); Run(shop, 16); Ensure(shop.Next == Hint.Release && shop.Release(mold) == Workshop.Cast.Good && shop.fittings == 1 && shop.Next == Hint.React, "Cast, and it wants gas: " + shop.Next);
        shop.jars = 1; Ensure(shop.Next == Hint.Seal && !shop.Press() && shop.SetSeal(W), "Wool first");
        bool Holds(int what, int turns) { shop.SetSeal(what); while (shop.turns < turns) shop.Tighten(1); while (shop.turns > turns) shop.Tighten(-1); if (shop.pressing <= 0) { Ensure(shop.Press() && !shop.SetSeal(L) && !shop.Tighten(1) && !shop.Assemble(), "Left alone under pressure"); Run(shop, 4.2f); } return shop.Tight; }
        for (int turns = 0; turns <= Workshop.MostTurns; turns++) Ensure(!Holds(W, turns) && !Holds(L, turns) && Holds(R, turns) == (turns == Workshop.Snug), "Only snug rubber holds: " + turns);
        Ensure(shop.jars == 0 && !shop.Assemble() && Holds(R, Workshop.Snug), "One jar for all of it");
        string saved = JsonUtility.ToJson(shop); var copy = JsonUtility.FromJson<Workshop>(saved); copy.Settle(); Ensure(JsonUtility.ToJson(copy) == saved, "It survives a save");
        Ensure(shop.Add(Kind.Switch) == null && shop.Assemble() && !shop.Assemble() && shop.fittings == 0 && shop.rubber == Workshop.Pieces - 1 && shop.Next == Hint.Switch, "Put together");
        int coins = 999; Ensure(!shop.Buy(Kind.Switch, ref coins), "Never bought");

        // In the line: filter, switch, and two tables fed in turn.
        shop = new Workshop { rooms = 3, been = 7, walked = 3, shared = true, taken = 3, found = 127, built = true, notes = 1, planter = Workshop.Works, sown = 1, harvests = 1, switches = 1 }; shop.Settle();
        Table source = shop.tables[0], filter = shop.tables[1], way = shop.Add(Kind.Switch), dish = shop.Add(Kind.Dish), seed = shop.Add(Kind.Seed); Ensure(way != null && dish != null && seed != null && shop.Next == Hint.Branch, "Room for all");
        Ensure(shop.Send(dish, 1) && shop.Send(seed, 1) && shop.Move(source, 1, 1) && shop.Move(filter, 6, 1) && shop.Move(way, 11, 4), "One line"); Ensure(!shop.Connect(filter, dish, 1) && shop.Connect(source, filter) && shop.Connect(filter, way) && shop.Connect(way, dish) && !shop.split && shop.Connect(way, seed, 1) && shop.split && shop.pipes.Count == 4, "Two ways out"); Sound(shop, "at a switch");
        shop.Pour(source); Run(shop, 8); Ensure(dish.mix.water > 5 && seed.mix.water == 0, "The first way: " + dish.mix.water); Ensure(shop.Flip(way) && !shop.Flip(filter), "Turned over"); float was = dish.mix.salt; Run(shop, 25); Ensure(shop.pipes.All(p => p.path != null) && seed.mix.salt + seed.crystal > 3 && Near(dish.mix.salt, was), "Then the other: " + (seed.mix.salt + seed.crystal) + ", the first " + was + " and " + dish.mix.salt); Run(shop, 90); Ensure(Near(SaltIn(shop), 30) && way.Empty, "Nothing is lost, nothing stays in it");
        var plan = shop.Remember(); shop.Disconnect(shop.From(way, 1)); Ensure(shop.pipes.Count == 3 && shop.Restore(plan) && shop.From(way, 1) != null, "Undo knows the second way"); Ensure(shop.Next == Hint.Kit, "And that is the project: " + shop.Next);
        saved = JsonUtility.ToJson(shop); copy = JsonUtility.FromJson<Workshop>(saved); copy.Settle(); Ensure(JsonUtility.ToJson(copy) == saved && Places(copy) == Places(shop), "It survives a save too");
    }

    [MenuItem("Chemistry Lab/Check workshop crops")]
    public static void RunWorkshopCrops() => Run(folder => Record("workshop-crops", CropRoute(folder), folder));
    private static IEnumerable<float> CropRoute(string folder)
    {
        Start("workshop-crops"); GameSaveManager.TestDirectory = Path.Combine(folder, "workshop-crops"); SaltLabRoom.ClockShift = 0; Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Card().Confirm();
        foreach (var wait in Until("the first choice", () => WorkshopRoom.Inside && LabUI.AnyOpen, 8)) yield return wait; Named(WorkshopRoom.Name(Kind.Dish)).onClick.Invoke(); yield return 0.6f;
        var shop = Lab.workshop; shop.taken = 3; shop.found = 127; shop.been = 7; shop.walked = 7; shop.shared = true; shop.built = true; shop.notes = 1; shop.planter = Workshop.Works; shop.wick = new Workshop.Strip { what = Workshop.Microfibre }; yield return 1; Ensure(shop.rooms == 4, "The materials room is open");

        bool inSight = false;
        // A crop, a relaunch while it grows, and the harvest.
        LabSchool.GoOut(Game); yield return 1; Game.Areas.Move("greenhouse"); yield return 1.2f; Ensure(Lead == Way.Planter, "The planter leads"); foreach (var wait in Use("greenhouse", GreenhousePlanter.At + new Vector2(0, -0.8f))) yield return wait; yield return 0.6f; foreach (var _ in Phone("crops-choice")) yield return 0.1f; foreach (var _ in Phone("crops-choice-16x9", 1280)) yield return 0.1f;
        Named("რეზინის ბაბუაწვერა").onClick.Invoke(); yield return 0.5f; Ensure(shop.crop == Workshop.Rubber && Lead != Way.Planter, "Sown"); SaltLabRoom.ClockShift += 80; yield return 0.6f; Ensure(shop.grown > 0.4f && !shop.Ripe, "It grows by the clock: " + shop.grown); foreach (var _ in Phone("crops-growing")) yield return 0.1f;
        Save.Commit(); float half = shop.grown; SaltLabRoom.ClockShift += 600; Relaunch(); yield return 1.5f; shop = Lab.workshop; Ensure(half < 1 && shop.Ripe && Lead == Way.Planter, "And while the game is closed"); LabSchool.GoOut(Game); yield return 1; Game.Areas.Move("greenhouse"); yield return 1.2f; foreach (var _ in Phone("crops-ripe")) yield return 0.1f;
        foreach (var wait in Use("greenhouse", GreenhousePlanter.At + new Vector2(0, -0.8f))) yield return wait; yield return 0.5f; Ensure(shop.rubber == Workshop.Pieces && shop.harvests == 1, "Brought in"); foreach (var _ in Phone("crops-harvest")) yield return 0.1f;

        // The room, then the leak test on the gas bench.
        shop.loofah = 2; shop.fittings = 1; Game.Areas.Move("classroom"); yield return 1; Game.Personal.Move(true); Game.Areas.Move(Workshop.Area); yield return 1; Ensure(shop.Add(Kind.Strips, 3) != null, "Its table"); Game.player.GetComponent<Rigidbody2D>().position = WorkshopRoom.Instance.World(new Vector2(WorkshopRoom.Middle(3) - 1, -1)); yield return 1; Ensure((shop.been & 8) != 0, "In the fourth room"); foreach (var _ in Phone("crops-room")) yield return 0.1f;
        shop.jars = 1; var reactor = shop.tables.Find(t => t.kind == Kind.Reactor); WorkshopTable.Open(reactor); yield return 1.2f; foreach (var _ in Phone("crops-gas-bench")) yield return 0.1f; CardButton("ჟონვის ცდა").onClick.Invoke(); yield return 1; var bench = WorkshopTable.Current; Ensure(bench != null && bench.Tile("seal2") != null, "The test opens");
        Drag(bench.BoardRect, bench.Tile("seal2"), bench.PlaceFor("seal2")); yield return 0.3f; Ensure(shop.seal == Workshop.Wool, "Wool in the joint"); Drag(bench.BoardRect, bench.Tile("press"), bench.PlaceFor("press")); yield return 1.5f; foreach (var _ in Phone("crops-leak-wool")) yield return 0.1f; foreach (var wait in Until("the test", () => !shop.Pressing, 6)) yield return wait; yield return 0.3f; Ensure(!shop.Tight && bench.Headline.Contains("ბოჭკოებს"), "It leaks: " + bench.Headline);
        Ensure(bench.Do("seal5") && bench.Do("tight") && bench.Do("tight") && bench.Do("press"), "Rubber, two turns"); foreach (var wait in Until("the second test", () => !shop.Pressing, 6)) yield return wait; yield return 0.4f; Ensure(shop.Tight, "Not one bubble"); foreach (var _ in Phone("crops-leak-tight")) yield return 0.1f; foreach (var _ in Phone("crops-leak-tight-16x9", 1280)) yield return 0.1f;
        Drag(bench.BoardRect, bench.Tile("join"), bench.PlaceFor("join")); yield return 0.4f; Ensure(shop.switches == 1 && shop.Next == Hint.Switch, "A switch"); LabUI.CloseTop(); yield return 0.6f;

        // The mold's fullest tray on the narrowest screen: the pipe part's form stays in sight.
        var mold = shop.tables.Find(t => t.kind == Kind.Mold); mold.mix.water = 70; shop.AddPowder(mold); shop.AddPowder(mold); shop.AddPowder(mold); shop.Hand.water = 50; WorkshopTable.Open(mold); yield return 0.8f; bench = WorkshopTable.Current; Ensure(bench.Do("form3") && mold.shape == 3, "The fourth form");
        foreach (var _ in Phone("crops-forms-16x9", 1280)) { var tile = bench.Tile("form3"); var view = (RectTransform)tile.GetComponentInParent<UnityEngine.UI.ScrollRect>().transform; var side = view.InverseTransformPoint(tile.TransformPoint(new Vector2(tile.rect.xMax, 0))); inSight = side.x <= view.rect.xMax + 1; yield return 0.1f; }
        Ensure(inSight, "All forms in sight"); shop.Drain(mold); shop.Hand.Take(1); LabUI.CloseTop(); yield return 0.6f;

        // Placed from the plan and piped by touch, both ways.
        Table filter = shop.tables[1], dish = shop.tables[2]; Game.player.GetComponent<Rigidbody2D>().position = WorkshopRoom.Instance.World(new Vector2(0, -3)); yield return 0.5f; WorkshopLayout.Open(0); yield return 0.8f; CardButton("+ მაგიდა").onClick.Invoke(); yield return 0.5f; foreach (var _ in Phone("crops-store")) yield return 0.1f; foreach (var _ in Phone("crops-store-16x9", 1280)) yield return 0.1f; Named(WorkshopRoom.Name(Kind.Switch)).onClick.Invoke(); yield return 0.5f;
        var way = shop.tables.Find(t => t.kind == Kind.Switch); Ensure(way != null, "It stands"); var seed = shop.Add(Kind.Seed); Ensure(seed != null && shop.Move(shop.tables[0], 1, 1) && shop.Move(filter, 6, 1) && shop.Move(way, 6, 4) && shop.Move(dish, 12, 1) && shop.Move(seed, 12, 4), "A line for two"); yield return 0.3f;
        var plan = WorkshopLayout.Current; var room = WorkshopRoom.Instance; void Tap(Table table, bool side, int at = 0) => plan.Down(room.World(WorkshopRoom.Port(table, side, at)));
        Tap(shop.tables[0], true); yield return 0.2f; Tap(filter, false); yield return 0.2f; Tap(filter, true); yield return 0.2f; Tap(way, false); yield return 0.2f; Tap(way, true); yield return 0.2f; Tap(dish, false); yield return 0.2f; Tap(way, true, 1); yield return 0.3f; foreach (var _ in Phone("crops-plan-port")) yield return 0.1f; Tap(seed, false); yield return 0.4f;
        Ensure(shop.From(way) != null && shop.At(shop.From(way).to) == dish && shop.From(way, 1) != null && shop.At(shop.From(way, 1).to) == seed && shop.split, "Both ways are piped"); foreach (var _ in Phone("crops-plan")) yield return 0.1f; plan.GetComponentInParent<LabWindow>().Close(); yield return 0.8f;
        shop.Pour(shop.tables[0]); foreach (var wait in Until("the first way", () => dish.mix.water > 6, 20)) yield return wait; WorkshopTable.Open(way); yield return 0.8f; foreach (var _ in Phone("crops-switch")) yield return 0.1f; Ensure(WorkshopTable.Current.Do("flip"), "Turned over"); foreach (var wait in Until("the other way", () => seed.mix.water > 6, 20)) yield return wait; foreach (var _ in Phone("crops-switch-over")) yield return 0.1f; LabUI.CloseTop(); yield return 0.6f; foreach (var _ in Phone("crops-line")) yield return 0.1f;
        string places = Places(shop); Save.Commit(); Relaunch(); yield return 1.5f; shop = Lab.workshop; Ensure(Places(shop) == places && shop.switches == 1 && shop.tables.Exists(t => t.kind == Kind.Switch && t.shape == 1) && shop.rooms == 4, "All of it is still there"); SaltLabRoom.ClockShift = 0; Note("done");
    }
}
