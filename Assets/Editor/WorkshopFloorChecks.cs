using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Kind = ChemistryGame.Workshop.Kind;
using Table = ChemistryGame.Workshop.Table;

/// <summary>Phase 7.2: one open floor, older rooms brought onto it, Ana's corner of the school lab and the three colour studies.</summary>
public static partial class ConnectedLabChecks
{
    /// <summary>A Chapter 6 workshop as its save has it: x counted inside each room, batches and pipes in it.</summary>
    private static Workshop OldRooms(bool crowded)
    {
        var old = new Workshop { rooms = 4, been = 15, walked = 7, piped = true, taken = 3, found = 255, built = true, notes = 1, planter = Workshop.Works, sown = 1, harvests = 1, switches = 1, seen = true, perks = 0, spares = crowded ? 255 : 0, lastId = 0 };
        void Stand(Kind kind, int room, int x, int y) { var t = new Table { id = ++old.lastId, kind = kind, room = room, x = x, y = y }; if (kind != Kind.Stand && kind != Kind.Strips) t.mix.Add(new SaltMix(20 + old.lastId, 4, 0)); old.tables.Add(t); }
        Stand(Kind.Source, 0, 2, 4); Stand(Kind.Filter, 0, 7, 4); Stand(Kind.Dish, 0, 14, 7); Stand(Kind.Mold, 1, 14, 6); Stand(Kind.Heater, 1, 1, 7); Stand(Kind.Cooler, 1, 7, 1); Stand(Kind.Reactor, 2, 1, 4); Stand(Kind.Seed, 2, 14, 7); Stand(Kind.Strips, 3, 1, 7); Stand(Kind.Stand, 3, 14, 1); Stand(Kind.Switch, 0, 13, 1);
        if (crowded) { Stand(Kind.Source, 1, 1, 1); Stand(Kind.Filter, 1, 1, 4); Stand(Kind.Dish, 1, 7, 7); Stand(Kind.Heater, 2, 1, 7); Stand(Kind.Cooler, 2, 7, 7); Stand(Kind.Seed, 2, 7, 1); Stand(Kind.Mold, 1, 7, 4); Stand(Kind.Reactor, 2, 14, 1); }
        int Id(Kind kind) => old.tables.Find(t => t.kind == kind).id;
        foreach (var (a, b, side) in new[] { (Kind.Source, Kind.Filter, 0), (Kind.Filter, Kind.Switch, 0), (Kind.Switch, Kind.Mold, 0), (Kind.Switch, Kind.Seed, 1), (Kind.Heater, Kind.Cooler, 0), (Kind.Cooler, Kind.Reactor, 0) }) old.pipes.Add(new Workshop.Pipe { from = Id(a), to = Id(b), side = side });
        return old;
    }

    private static void FloorRules()
    {
        foreach (bool crowded in new[] { false, true })
        {
            var old = OldRooms(crowded); string json = JsonUtility.ToJson(old).Replace("\"joined\":false,", ""); Ensure(!json.Contains("joined"), "As an older version wrote it");
            var shop = JsonUtility.FromJson<Workshop>(json); shop.Settle(); string when = crowded ? "a full Chapter 6 save" : "a Chapter 6 save"; Sound(shop, when);
            Ensure(shop.moved && shop.tables.Count == old.tables.Count && shop.tables.All(t => shop.Fits(t, t.x, t.y)), "Every table has a place in " + when + ": " + Places(shop));
            Ensure(shop.tables.All(t => { var was = old.At(t.id); return was.kind == t.kind && Near(was.mix.water, t.mix.water) && Near(was.mix.salt, t.mix.salt); }), "And what it held");
            Ensure(shop.pipes.Count == old.pipes.Count && shop.pipes.All(p => old.pipes.Exists(o => o.from == p.from && o.to == p.to && o.side == p.side)), "The pipes are the same pipes in " + when); Ensure(shop.pipes.Count(p => p.path == null) <= (crowded ? 2 : 0), "They find their way in " + when + ": " + Places(shop));
            Ensure(shop.tables.Where(t => t.kind == Kind.Mold).All(t => t.room == 1) && shop.tables.Where(t => t.kind == Kind.Reactor).All(t => t.room == 2), "The benches stand by their furnace and hood");
            if (!crowded) Ensure(old.tables.Where(t => t.room == 0).All(t => { var now = shop.At(t.id); return now.x == t.x && now.y == t.y; }) && shop.tables.Count(t => t.room == old.At(t.id).room) >= 9, "The first room is as it was, and the rest is in its own area: " + Places(shop));
            string saved = JsonUtility.ToJson(shop); var copy = JsonUtility.FromJson<Workshop>(saved); copy.Settle(); Ensure(JsonUtility.ToJson(copy) == saved && Places(copy) == Places(shop), "Moved once");
        }

        // A new game has nothing to be told, and its floor grows with the experiments.
        var fresh = new Workshop(); fresh.Settle(); Ensure(fresh.joined && !fresh.moved && fresh.Width == 18, "A new floor"); fresh.Choose(Kind.Dish); fresh.taken = 3; fresh.found = 127; Run(fresh, 1); Ensure(fresh.rooms == 3 && fresh.Width == 42 && fresh.moved == false, "Grown: " + fresh.rooms);
        Table source = fresh.tables[0], filter = fresh.tables[1], dish = fresh.tables[2], mold = fresh.tables.Find(t => t.kind == Kind.Mold), reactor = fresh.tables.Find(t => t.kind == Kind.Reactor);
        Ensure(mold.room == 1 && reactor.room == 2 && !fresh.Move(mold, 4, 1) && !fresh.Move(reactor, 20, 1) && fresh.Move(mold, 20, 1), "Moved within its area"); Ensure(fresh.Move(dish, 17, 7) && dish.room == 1 && !fresh.Move(dish, 39, 7), "Anything else stands across a border, and nothing past the end");
        Ensure(fresh.walked == 0 && fresh.Connect(filter, mold) && fresh.walked == 1 && fresh.piped && fresh.Send(filter, 2) && filter.room == 2 && fresh.From(filter)?.path != null, "A pipe needs no walk first, and follows its table"); Sound(fresh, "on the open floor");

        // The case: only what was made, one place each, nothing used up.
        fresh.jars = 1; Ensure(fresh.Exhibit(0, 1) && fresh.Exhibit(1, 5) && fresh.jars == 1 && !fresh.Exhibit(2, 6) && fresh.Exhibit(2, 1) && fresh.shownThings.SequenceEqual(new[] { 0, 5, 1 }) && fresh.Exhibit(1, 0) && !fresh.Exhibit(3, 1), "The case");
        var again = JsonUtility.FromJson<Workshop>(JsonUtility.ToJson(fresh)); again.Settle(); Ensure(again.shownThings.SequenceEqual(new[] { 0, 0, 1 }), "Kept in the save");
    }

    [MenuItem("Chemistry Lab/Check workshop floor")]
    public static void RunWorkshopFloor() => Run(folder => Record("workshop-floor", FloorRoute(folder), folder));
    private static IEnumerable<float> FloorRoute(string folder)
    {
        Start("workshop-floor"); ConnectedLab.StartInLab = false; GameSaveManager.TestDirectory = Path.Combine(folder, "workshop-floor"); SaltLabRoom.ClockShift = 0; Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Card().Confirm(); yield return 0.6f;
        if (!WorkshopRoom.Inside) { Game.Areas.Move(Workshop.Area); yield return 1; }
        foreach (var wait in Until("the first choice", () => WorkshopRoom.Inside && LabUI.AnyOpen, 8)) yield return wait; Named(WorkshopRoom.Name(Kind.Dish)).onClick.Invoke(); yield return 0.6f;
        var shop = Lab.workshop; var room = WorkshopRoom.Instance; Vector2 At(int area, float x, float y) => room.World(new Vector2(WorkshopRoom.Middle(area) + x, y)); var body = Game.player.GetComponent<Rigidbody2D>();
        foreach (var _ in Phone("floor-first")) yield return 0.1f;

        // It grows to the right three times; each time the player walks on, with no door on the way.
        body.position = At(0, 7.5f, -3); shop.taken = 2; shop.found = Workshop.CleanSalt | Workshop.PureWater; yield return 0.5f; Ensure(shop.rooms == 2, "The hot area"); foreach (var wait in Walk("the hot area", At(1, 0, -3))) yield return wait; Ensure((shop.been & 2) != 0, "Walked in"); yield return 0.5f; foreach (var _ in Phone("floor-hot")) yield return 0.1f;
        shop.found |= Workshop.Fitted | Workshop.Gas | Workshop.Candle; yield return 0.5f; Ensure(shop.rooms == 3, "The gas area"); foreach (var wait in Walk("the gas area", At(2, 0, -3))) yield return wait; Ensure((shop.been & 4) != 0, "And on"); yield return 0.5f; foreach (var _ in Phone("floor-gas")) yield return 0.1f;
        shop.planter = Workshop.Works; shop.sown = shop.harvests = 1; shop.taken = 3; shop.loofah = 2; shop.rubber = 1; shop.jars = 2; yield return 0.5f; Ensure(shop.rooms == 4, "The materials"); foreach (var wait in Walk("the materials", At(3, 0, -3))) yield return wait; Ensure((shop.been & 8) != 0, "To the end"); yield return 0.5f; foreach (var _ in Phone("floor-materials")) yield return 0.1f; Note("walked the floor");

        // The plan: a bench out of its area is taken back, one over a border stays, and a pipe goes across by two taps.
        Table source = shop.tables[0], filter = shop.tables[1], mold = shop.tables.Find(t => t.kind == Kind.Mold); WorkshopLayout.Open(1); yield return 0.8f; var plan = WorkshopLayout.Current;
        void Carry(Table table, int x, int y) { Vector2 grip = room.World(WorkshopRoom.Foot(table)) + new Vector2(0, 1.2f); plan.Down(grip); plan.Drag(grip + new Vector2(x - table.x, y - table.y)); plan.Drop(true); }
        var stood = (mold.x, mold.y); Carry(mold, 12, 1); Ensure((mold.x, mold.y) == stood, "The mold stays by the furnace"); yield return 0.2f; foreach (var _ in Phone("floor-plan-back")) yield return 0.1f; Carry(mold, 25, 4); Ensure(mold.x == 25, "And moves there"); yield return 0.2f;
        plan.Down(room.World(WorkshopRoom.Port(filter, true))); yield return 0.2f; plan.Down(room.World(WorkshopRoom.Port(mold, false))); yield return 0.3f; Ensure(shop.From(filter)?.path != null && shop.piped, "Across the border"); foreach (var _ in Phone("floor-plan")) yield return 0.1f; foreach (var _ in Phone("floor-plan-16x9", 1280)) yield return 0.1f;
        plan.GetComponentInParent<LabWindow>().Close(); yield return 0.6f; shop.Connect(source, filter); shop.Pour(source); shop.Pour(source); Time.timeScale = 4; foreach (var wait in Until("water in the hot area", () => mold.mix.water > 5, 12)) yield return wait; Time.timeScale = 1;

        // The case on the wall.
        foreach (var wait in Use(Workshop.Area, WorkshopRoom.CaseUse)) yield return wait; yield return 0.4f; Named("მარილი").onClick.Invoke(); yield return 0.2f; Named("გაზის ქილა").onClick.Invoke(); yield return 0.2f; Named("ლუფა").onClick.Invoke(); yield return 0.3f; Ensure(shop.shownThings.SequenceEqual(new[] { 1, 5, 6 }), "Three things in the case"); foreach (var _ in Phone("floor-case")) yield return 0.1f; LabUI.CloseTop(); yield return 0.4f;

        // The three studies: the same hub in the room, close up, and the bag over it.
        shop.walked |= 3; shop.Store(shop.tables.Find(t => t.kind == Kind.Dish)); var hub = shop.Add(Kind.Hub); Ensure(hub != null && shop.Move(hub, 13, 4), "A hub"); Ensure(shop.Connect(source, filter) && shop.Connect(filter, hub) && shop.Connect(hub, mold) && shop.Connect(hub, shop.tables.Find(t => t.kind == Kind.Reactor), 1), "Joined");
        hub.mix = new SaltMix(80, 10, 0); source.mix = new SaltMix(250, 40, 20); shop.Hand = new SaltMix(70, 8, 0); body.position = At(0, 6, -2.4f); yield return 1;
        for (int i = 0; i < WorkshopLook.All.Length; i++)
        {
            string name = new[] { "glow", "enamel", "bright" }[i]; WorkshopLook.Try(i); yield return 0.4f; foreach (var _ in Phone("look-" + name + "-room")) yield return 0.1f; foreach (var _ in Phone("look-" + name + "-room-16x9", 1280)) yield return 0.1f;
            WorkshopTable.Open(hub); yield return 0.7f; foreach (var _ in Phone("look-" + name + "-bench")) yield return 0.1f; LabUI.CloseTop(); yield return 0.4f;
            LabUI.Root.GetComponentInChildren<QuickSlots>().GetComponentsInChildren<UnityEngine.UI.Button>().Last().onClick.Invoke(); yield return 0.4f; foreach (var _ in Phone("look-" + name + "-bag")) yield return 0.1f; LabUI.CloseTop(); yield return 0.3f;
        }
        WorkshopLook.Try(0); Note("done");
    }

    [MenuItem("Chemistry Lab/Check older rooms and Ana's corner")]
    public static void RunWorkshopFloorOld() => Run(folder => Record("workshop-floor-old", OldFloorRoute(folder), folder));
    private static IEnumerable<float> OldFloorRoute(string folder)
    {
        Start("workshop-floor-old"); ConnectedLab.StartInLab = false; GameSaveManager.TestDirectory = Path.Combine(folder, "workshop-floor-old"); SaltLabRoom.ClockShift = 0; Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait;

        // A Chapter 6 save with four rooms: everything is on the floor, the player is told once, and the way back from the greenhouse still leads here.
        Greeted(); Lab.workshop = OldRooms(false); Lab.packed = Lab.supplied.salt = 30; Lab.jars = Lab.sold = 1; Save.Commit(); float salt = SaltIn(Lab.workshop); Relaunch(); yield return 1.5f; var shop = Lab.workshop; var room = WorkshopRoom.Instance; Vector2 At(int area, float x, float y) => room.World(new Vector2(WorkshopRoom.Middle(area) + x, y)); Ensure(shop.joined && shop.moved && Near(SaltIn(shop), salt, 0.5f) && shop.pipes.All(p => p.path != null), "The old rooms are one floor: " + Places(shop));
        LabSchool.GoOut(Game); yield return 0.8f; Game.Areas.Move("greenhouse"); yield return 1.1f; foreach (string to in new[] { "hallway", Bedroom.Area, Workshop.Area }) foreach (var wait in Through(to)) yield return wait;
        foreach (var wait in Until("what has changed", () => CompletionCard.IsOpen, 5)) yield return wait; foreach (var _ in Phone("floor-moved")) yield return 0.1f; CardButton("ვნახოთ").onClick.Invoke(); yield return 0.5f; Ensure(!shop.moved && !LabUI.AnyOpen, "Told once"); var body = Game.player.GetComponent<Rigidbody2D>();
        foreach (int area in new[] { 1, 2, 3 }) { body.position = At(area, 0, -4); yield return 0.9f; foreach (var _ in Phone("floor-old-" + area)) yield return 0.1f; }
        Note("an older save");

        // Ana's things in the school's lab: the way in, the clue, her work and the models.
        Lab.packed = 30; Lab.jars = 2; Lab.school.visited = true; Lab.school.flowers = 2; Lab.school.pictures = 1; Lab.school.ink.matched = 1; Game.Areas.Move("hallway"); yield return 1; foreach (var _ in Phone("floor-hall")) yield return 0.1f;
        foreach (var wait in Walk("the school lab", Game.Areas.Room("hallway").GetComponentsInChildren<AreaDoor>().First(d => d.To == "classroom").transform.position)) yield return wait; yield return 1.2f; Ensure(Game.Personal.Inside, "Into the lab"); foreach (var _ in Phone("floor-lab")) yield return 0.1f;
        Vector2 Nook(Vector2 at) => PersonalLab.NookAt + at; foreach (var wait in Use(PersonalLab.Area, Nook(LabSchool.AtomsAt + new Vector2(0, -0.6f)))) yield return wait; yield return 0.3f; Ensure(Game.Tables.Current == Kits.Atoms, "The atoms"); LabUI.CloseTop(); yield return 0.5f; foreach (var _ in Phone("floor-ana")) yield return 0.1f; foreach (var _ in Phone("floor-ana-16x9", 1280)) yield return 0.1f;
        foreach (var wait in Use(PersonalLab.Area, Nook(LabSchool.MoleculesAt + new Vector2(0, -0.6f)))) yield return wait; yield return 0.3f; Ensure(Game.Tables.Current == Kits.Molecules, "The molecules"); LabUI.CloseTop(); yield return 0.4f;
        foreach (var wait in Walk("her inks", Game.Areas.World(PersonalLab.Area, Nook(LabInks.TableAt + new Vector2(0, -0.6f))))) yield return wait; yield return 0.3f; Ensure(TouchControls.Instance.Action != null, "Her desk is used"); foreach (var wait in Talk("ana", null)) yield return wait; yield return 0.3f; Game.Dialogue.End(); if (LabUI.AnyOpen) LabUI.CloseTop();
        Ensure(SaltLead.Area(SaltLead.Spot.Ana) == "classroom" && SchoolLayout.Toward(SaltRooms.Upstairs, "classroom") == "hallway", "Clues lead to her"); Note("done");
    }
}
