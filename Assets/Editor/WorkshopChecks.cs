using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Kind = ChemistryGame.Workshop.Kind;
using Table = ChemistryGame.Workshop.Table;

/// <summary>Phases 5.1 and 5.2: tables that move, pipes that find their way, and the starter room's routes. No layout, interruption or damaged save may lose a gram.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check workshop")]
    public static void RunWorkshop() => Run(folder => Record("workshop", WorkshopRoute(folder), folder));
    /// <summary>A new game from the card to a second setup. Apart from the check above, so neither is long.</summary>
    [MenuItem("Chemistry Lab/Check workshop opening")]
    public static void RunWorkshopOpening() => Run(folder => Record("workshop-opening", NewGame(folder), folder));
    /// <summary>The rules alone, without Play mode.</summary>
    [MenuItem("Chemistry Lab/Check workshop rules")]
    public static void RunWorkshopRules() { WorkshopRules(); StarterRules(); Debug.Log("WORKSHOP_RULES_PASSED"); }

    private static float SaltIn(Workshop shop) => shop.flask.salt + shop.kept.Sum(c => c.grams) + shop.tables.Sum(t => t.top.salt + t.mix.salt + t.crystal);
    private static float SandIn(Workshop shop) => shop.flask.sand + shop.tables.Sum(t => t.top.sand + t.mix.sand + t.sand);
    private static void Run(Workshop shop, float seconds) { for (float t = 0; t < seconds; t += 0.05f) shop.Step(0.05f); }

    /// <summary>Every laid pipe is one unbroken line on free floor, and two pipes only ever cross.</summary>
    private static void Sound(Workshop shop, string when)
    {
        var used = new Dictionary<Vector2Int, bool>();
        foreach (var pipe in shop.pipes.Where(p => p.path != null))
        {
            Ensure(pipe.path[0] == shop.At(pipe.from).Out && pipe.path[^1] == shop.At(pipe.to).In, "A pipe joins its ports " + when);
            for (int i = 0; i < pipe.path.Count; i++)
            {
                var cell = pipe.path[i]; var (into, outOf) = Workshop.Turn(pipe.path, i);
                Ensure(i == 0 || (cell - pipe.path[i - 1]).sqrMagnitude == 1, "A pipe is unbroken " + when);
                Ensure(!shop.tables.Any(t => t.Covers(cell)), "A pipe keeps off the tables " + when);
                if (used.TryGetValue(cell, out bool across)) Ensure(into == outOf && into % 2 == 0 != across, "Pipes only cross at right angles " + when);
                else used[cell] = into % 2 == 0 && into == outOf;
            }
        }
    }

    private static void WorkshopRules()
    {
        var old = JsonUtility.FromJson<SaltLab>("{\"version\":1,\"sold\":27,\"jar\":12}"); old.workshop.Settle();
        Ensure(old.sold == 27 && old.jar == 12 && old.workshop.tables.Count == 2 && old.workshop.Undecided && old.workshop.pipes.Count == 0, "An older save keeps its lab and gets the first tables");
        var shop = old.workshop; shop.Choose(Kind.Dish); Table source = shop.tables[0], filter = shop.tables[1], dish = shop.tables[2];
        Ensure(!shop.Connect(dish, filter) && !shop.Connect(filter, source) && !shop.Connect(filter, filter), "Only a way out fits a way in");

        // The route decides what is made: through the filter clean salt, straight across salt with sand in it.
        Ensure(shop.Connect(source, filter) && shop.Connect(filter, dish) && shop.Pour(source), "The first line"); Sound(shop, "in the first line");
        Run(shop, 5); Ensure(source.mix.water > 0 && filter.top.water + filter.mix.water + dish.mix.water > 0, "It is on its way");
        // Interrupted, moved and joined again, with everything still in it.
        shop.Disconnect(shop.From(filter)); Ensure(shop.Move(filter, 7, 1) && shop.Move(dish, 13, 7), "Tables move with what they hold"); Sound(shop, "after a move");
        Run(shop, 30); Ensure(Near(filter.mix.salt + dish.mix.salt, 30) && Near(filter.sand, 20), "The part before the gap goes on, the rest waits in the flask");
        Ensure(shop.Connect(filter, dish), "Joined again"); Run(shop, 90);
        Ensure(dish.Dry && Near(dish.mix.salt, 30) && dish.mix.sand < 0.01f && Near(SandIn(shop), 20), "Clean crystals: " + dish.mix.salt);
        Ensure(Near(shop.Collect(dish, old), 30) && Near(old.jar, 42) && shop.Collect(dish, old) == 0, "Collected once");
        Ensure(!shop.Store(filter) && shop.Clean(filter) && Near(SandIn(shop), 0), "A table with sand on it stays");
        Ensure(shop.Connect(source, dish) && shop.pipes.Count == 1, "A new pipe takes the old ones' ports"); shop.Pour(source); Run(shop, 90);
        Ensure(dish.Dry && Near(dish.mix.sand, 20) && shop.Collect(dish, old) == 0, "Without the filter the salt is sandy"); shop.Drain(dish);

        // By hand, and a vessel that is full.
        shop.Disconnect(shop.pipes[0]); shop.Pour(source); shop.Pour(source); shop.Pour(source); Ensure(!shop.Pour(source), "The tank holds three");
        Ensure(shop.Fill(source) && !shop.Fill(source) && shop.PourIn(filter) && !shop.PourIn(filter), "One flask at a time"); shop.Connect(source, filter); Run(shop, 200);
        Ensure(Near(filter.mix.water, 200) && Near(SaltIn(shop), 90) && Near(SandIn(shop), 60), "A full flask holds the line up and nothing runs over");
        Ensure(shop.Fill(filter) && shop.PourIn(dish), "The flask goes where no pipe does"); Run(shop, 300); Ensure(Near(SaltIn(shop), 90), "Nothing is lost by hand");
        foreach (var table in shop.tables) shop.Drain(table);

        // A second set, a crossing, a blocked way and undo.
        shop.Move(source, 1, 7); shop.Move(filter, 13, 1); shop.Connect(source, filter); shop.Move(dish, 13, 7);
        var second = shop.Add(Kind.Source); Ensure(second != null && shop.Add(Kind.Source) == null, "Two of a kind"); Ensure(shop.Move(second, 1, 1) && shop.Connect(second, dish), "Pipes may cross"); Sound(shop, "at a crossing");
        Ensure(shop.pipes[0].path.Intersect(shop.pipes[1].path).Count() == 1, "They cross once");
        var plan = shop.Remember(); string there = Places(shop); shop.Pour(second); Run(shop, 3);
        Ensure(shop.Move(second, 7, 4), "Moved"); shop.Disconnect(shop.pipes[0]); Ensure(shop.Restore(plan) && Places(shop) == there && Near(SaltIn(shop), 30), "Undo puts the tables back and leaves what they hold");
        var third = shop.Add(Kind.Filter); Ensure(third != null, "A second filter"); third.top.Add(new SaltMix(10, 3, 0)); Ensure(!shop.Restore(plan) && shop.tables.Contains(third), "Undo never takes a table with something on it"); third.top.Take(1); Ensure(shop.Restore(plan) && !shop.tables.Contains(third), "An empty one goes");

        // Hemmed in: the pipe waits, says so, and runs again when there is room. The walls are only in this check.
        var shut = new Workshop { lastId = 9 }; var a = new Table { id = 1, x = 1, y = 4 }; var b = new Table { id = 2, kind = Kind.Dish, x = 13, y = 4 }; shut.tables.Add(a); shut.tables.Add(b);
        Ensure(shut.Connect(a, b), "An open floor"); shut.Pour(a); Run(shut, 2); float held = b.mix.salt; Ensure(held > 0, "It runs");
        for (int y = 0; y < Workshop.Rows; y += Workshop.Deep) shut.tables.Add(new Table { id = 20 + y, x = 7, y = y - (y == 8 ? 1 : 0) }); shut.Lay();
        Ensure(shut.pipes.Count == 1 && shut.pipes[0].path == null && shut.Preview(a, b) == null, "A blocked pipe stays, without a way"); Run(shut, 5);
        Ensure(Near(b.mix.salt, held, 0.01f) && Near(SaltIn(shut), 30), "And holds nothing back"); shut.tables.RemoveAll(t => t.id >= 20); shut.Lay(); Run(shut, 20); Ensure(Near(b.mix.salt, 30), "It runs again by itself");

        // Many layouts: whatever is moved, joined or parted, the books hold.
        var dice = new System.Random(5); int laid = 0, stuck = 0;
        for (int game = 0; game < 40; game++)
        {
            var any = new Workshop(); any.Settle(); foreach (Kind kind in System.Enum.GetValues(typeof(Kind))) any.Add(kind); float poured = 0;
            for (int turn = 0; turn < 40; turn++)
            {
                var table = any.tables[dice.Next(any.tables.Count)]; var other = any.tables[dice.Next(any.tables.Count)];
                switch (dice.Next(6))
                {
                    case 0: case 1: any.Move(table, dice.Next(Workshop.Columns), dice.Next(Workshop.Rows)); break;
                    case 2: case 3: any.Connect(table, other); break;
                    case 4: if (any.Pour(table)) poured += 30; any.Dilute(table); any.FitValve(table); any.FitCoil(table); table.open = 0.25f * dice.Next(5); table.heat = 0.25f * dice.Next(5); any.Keep(table); break;
                    default: if (dice.Next(4) == 0 && any.pipes.Count > 0) any.Disconnect(any.pipes[0]); else if (any.Fill(table)) any.PourIn(other); break;
                }
                for (int i = 0; i < 20; i++) any.Step(0.1f);
                Sound(any, "in layout " + game); laid += any.pipes.Count(p => p.path != null); stuck += any.pipes.Count(p => p.path == null);
                Ensure(Near(SaltIn(any), poured, 0.05f) && any.tables.All(t => t.top.water >= 0 && t.mix.water >= 0 && any.Fits(t, t.x, t.y)), "Nothing is lost in layout " + game + ": " + SaltIn(any) + " of " + poured);
            }
            foreach (var t in any.tables) { t.valve = dice.Next(3); t.open = 0.25f * dice.Next(5); t.heat = 0.5f; }
            string saved = JsonUtility.ToJson(any); var copy = JsonUtility.FromJson<Workshop>(saved); copy.Settle(); Ensure(JsonUtility.ToJson(copy) == saved && Places(copy) == Places(any), "A layout survives a save");
        }
        Ensure(laid > 500, "Pipes were laid: " + laid); Debug.Log("Workshop layouts: " + laid + " laid, " + stuck + " without a way");

        // A damaged save: two tables in one place, a pipe to nowhere, the same id twice.
        var bad = new Workshop { lastId = 2 }; for (int i = 0; i < 3; i++) bad.tables.Add(new Table { id = i == 2 ? 1 : i + 1, kind = (Kind)i, x = 4, y = 4, mix = new SaltMix(10, 3, 0) });
        bad.pipes.Add(new Workshop.Pipe { from = 1, to = 77 }); bad.pipes.Add(new Workshop.Pipe { from = 1, to = 2 }); bad.pipes.Add(new Workshop.Pipe { from = 1, to = 2 }); bad.Settle();
        Ensure(bad.tables.Count == 3 && bad.tables.All(t => bad.Fits(t, t.x, t.y)) && bad.tables.Select(t => t.id).Distinct().Count() == 3 && bad.pipes.Count == 1 && Near(SaltIn(bad), 9), "It is put right and keeps what it held");
    }
    private static string Places(Workshop shop) => string.Join(";", shop.tables.OrderBy(t => t.id).Select(t => t.id + ":" + t.x + "," + t.y)) + "|" + string.Join(";", shop.pipes.Select(p => p.from + ">" + p.to + "=" + (p.path == null ? "-" : string.Join("", p.path))));

    private static IEnumerable<float> WorkshopRoute(string folder)
    {
        Start("workshop"); WorkshopRules(); StarterRules(); Note("rules hold");
        GameSaveManager.TestDirectory = Path.Combine(folder, "workshop"); Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Greeted(); yield return 0.3f; // the first load can be slow
        Lab.packed = Lab.supplied.salt = 30; Lab.jars = Lab.shelf = Lab.sold = 1; Lab.walked = Lab.paper = Lab.sawCrystals = Lab.planPinned = Lab.tube = Lab.tubeBuilt = true; Lab.products.tried = 1; yield return 0.5f;
        foreach (var _ in Phone("shop-hatch")) yield return 0.1f;
        foreach (var wait in Press(SaltLabRoom.HatchAt + new Vector2(0, 0.2f))) yield return wait;
        yield return 1.1f; Ensure(WorkshopRoom.Inside && Lab.workshop.seen, "The hatch leads down"); Named(WorkshopRoom.Name(Kind.Dish)).onClick.Invoke(); yield return 0.4f;
        var shop = Lab.workshop; Table source = shop.tables[0], filter = shop.tables[1], dish = shop.tables[2]; var room = WorkshopRoom.Instance;
        Vector2 Port(Table t, bool o) => room.World(WorkshopRoom.Port(t, o)); Vector2 Body(Table t) => room.World(WorkshopRoom.Foot(t)) + new Vector2(0, 1.2f);

        foreach (var wait in Use(Workshop.Area, WorkshopRoom.BoardAt + new Vector2(0, -1))) yield return wait;
        yield return 1.2f; var plan = WorkshopLayout.Current; Ensure(plan != null, "The board opens the plan"); 
        void Tap(Vector2 at) { plan.Down(at); } void Slide(Table t, int x, int y) { var from = Body(t); plan.Down(from); plan.Drag(from + new Vector2(x - t.x, y - t.y)); }
        Tap(Port(source, true)); yield return 0.2f; foreach (var _ in Phone("shop-preview")) yield return 0.1f; Tap(Port(filter, false)); Ensure(shop.pipes.Count == 1, "Two taps lay a pipe");
        Tap(Port(filter, true)); Tap(Port(dish, false)); Ensure(shop.pipes.Count == 2, "And the next");
        shop.Pour(source); yield return 2; Ensure(shop.pipes[0].flowing, "It runs while the plan is open");
        Slide(filter, 5, 3); Ensure(!shop.Fits(filter, filter.x, filter.y), "Too close"); yield return 0.3f; foreach (var _ in Phone("shop-red")) yield return 0.1f; plan.Drop(true); Ensure(filter.x == 7 && filter.y == 4, "A red place gives it back");
        Slide(filter, 7, 1); plan.Drop(true); Slide(dish, 13, 7); plan.Drop(true); yield return 1; Ensure(filter.y == 1 && dish.y == 7 && shop.pipes.All(p => p.path != null), "Both moved, pipes and all"); foreach (var _ in Phone("shop-moved")) yield return 0.1f;
        CardButton("უკან დაბრუნება").onClick.Invoke(); Ensure(dish.y == 4 && filter.y == 1, "One step back");
        CardButton("+ მაგიდა").onClick.Invoke(); yield return 0.4f; foreach (var _ in Phone("shop-store")) yield return 0.1f; Named(WorkshopRoom.Name(Kind.Source)).onClick.Invoke(); yield return 0.3f; Ensure(shop.Count(Kind.Source) == 2, "A second tank");
        plan.GetComponentInParent<LabWindow>().Close(); yield return 0.8f; Ensure(!LabUI.AnyOpen, "Back in the room"); foreach (var _ in Phone("shop-running")) yield return 0.1f;

        // Closed in the middle of a batch: the layout and the grams are where they were, and the line goes on.
        float salt = SaltIn(shop); string places = Places(shop); Save.Commit(); Relaunch(); yield return 1.5f; shop = Lab.workshop;
        Ensure(Places(shop) == places && Near(SaltIn(shop), salt), "Everything is where it was after a relaunch");
        foreach (var wait in Press(SaltLabRoom.HatchAt + new Vector2(0, 0.2f))) yield return wait; yield return 1.1f; room = WorkshopRoom.Instance; dish = shop.tables[2];
        Time.timeScale = 6; foreach (var wait in Until("dry salt", () => dish.Dry, 40)) yield return wait; Time.timeScale = 1; foreach (var _ in Phone("shop-dry")) yield return 0.1f;
        foreach (var wait in Use(Workshop.Area, WorkshopRoom.Foot(dish) + new Vector2(0, -0.6f))) yield return wait;
        yield return 0.5f; foreach (var _ in Phone("shop-table")) yield return 0.1f; float jar = Lab.jar; Ensure(WorkshopTable.Current.Do("scrape"), "The scraper takes it"); Ensure(Near(Lab.jar - jar, 30, 0.2f) && Lab.Imbalance() < 0.05f, "The salt is the lab's own: " + (Lab.jar - jar)); LabUI.CloseTop(); yield return 0.4f;
        foreach (var wait in Walk("the stairs", Game.Areas.World(Workshop.Area, new Vector2(0, SchoolAreas.BackWall - 0.6f)))) yield return wait;
        yield return 0.8f; Ensure(Game.Personal.Inside, "The stairs lead up"); foreach (var _ in Phone("shop-up")) yield return 0.1f; LabSchool.GoOut(Game); yield return 1;
        Game.Personal.Move(true); Game.Areas.Move(Workshop.Area); yield return 0.6f; Ensure(WorkshopRoom.Instance.GetComponentsInChildren<Transform>().Length > 0 && Object.FindObjectsByType<WorldInteractable>(FindObjectsSortMode.None).Length >= 5, "The school leaves the workshop alone");
        Note("done");
    }

    /// <summary>A tank, a filter and the chosen table, joined, with one sample poured.</summary>
    private static (Workshop shop, Table source, Table filter, Table end) Starter(Kind kind)
    {
        var shop = new Workshop(); shop.Settle(); shop.Choose(kind);
        Table source = shop.tables[0], filter = shop.tables[1], end = shop.tables[2];
        Ensure(shop.Next == Workshop.Hint.Join && shop.Connect(source, filter) && shop.Connect(filter, end), "The starter line for " + kind); Sound(shop, "in the starter line for " + kind);
        Ensure(shop.Next == Workshop.Hint.Pour && shop.Pour(source) && shop.Next == Workshop.Hint.Wait, "The lead follows " + kind);
        return (shop, source, filter, end);
    }

    /// <summary>Phase 5.2: every first choice reaches a result, and too much or too little can always be put right.</summary>
    private static void StarterRules()
    {
        var lab = new SaltLab();
        var (shop, source, filter, dish) = Starter(Kind.Dish); Run(shop, 90); Ensure(shop.Next == Workshop.Hint.Take && shop.found == Workshop.CleanSalt && Near(shop.Collect(dish, lab), 30) && shop.Next == Workshop.Hint.Another, "Salt from the dish, then a word about another way");

        // Heating: only water leaves, the coil catches it, and the salt stays behind.
        Table heater, seed; (shop, source, filter, heater) = Starter(Kind.Heater); var cooler = shop.tables[3];
        Ensure(!shop.Connect(filter, cooler) && !shop.Connect(heater, filter) && shop.Connect(heater, cooler), "Only steam goes to the cooler"); Sound(shop, "with the steam pipe");
        Ensure(!heater.TakesValve && !shop.FitValve(heater), "Steam can never be shut in"); Run(shop, 30); Ensure(shop.Next == Workshop.Hint.Coil, "The coil is missing: " + shop.Next);
        heater.heat = 1; Run(shop, 2); float before = heater.mix.water; Ensure(cooler.mix.Empty && before < 100, "Without the coil the steam is gone"); Ensure(shop.FitCoil(cooler) && !shop.FitCoil(cooler), "The coil fits once");
        Run(shop, 40); Ensure(Near(cooler.mix.water, before, 0.3f) && cooler.mix.salt == 0 && heater.Dry && Near(heater.mix.salt, 30) && heater.heat == 0, "Water one side, salt the other: " + cooler.mix.water);
        Ensure(shop.Next == Workshop.Hint.Take && shop.Fill(cooler) && shop.PourIn(filter) && Near(shop.Collect(heater, lab), 30), "Both can be taken");

        // The crystal: an early one, weak water that shrinks it, and the way back.
        (shop, source, filter, seed) = Starter(Kind.Seed); Run(shop, 60); float early = seed.crystal; Ensure(early >= 3 && shop.Next == Workshop.Hint.Take && !seed.cloudy, "A crystal within a minute: " + early);
        shop.Disconnect(shop.From(filter)); shop.Fill(seed); Run(shop, 1); var weak = new SaltMix(80, 4, 0); seed.mix.Add(weak); Run(shop, 5); Ensure(seed.growing < 0 && seed.crystal < early, "Weak water takes some back"); float low = seed.crystal;
        shop.PourIn(seed); Run(shop, 120); Ensure(seed.crystal > low, "And it grows again as the water goes: " + low + " to " + seed.crystal); Ensure(seed.mix.water > 0 || seed.growing == 0, "Dry, it only waits");
        float all = SaltIn(shop); Ensure(shop.Keep(seed) && !shop.Keep(seed) && shop.kept.Count == 1 && Near(SaltIn(shop), all), "Kept once, gram for gram");
        // Left alone for an hour with a full tank, it is bigger, and never too big.
        (shop, source, filter, seed) = Starter(Kind.Seed); shop.Pour(source); shop.Pour(source); lab = new SaltLab { workshop = shop }; lab.Away(3600); Ensure(seed.crystal > 20 && seed.crystal <= Workshop.BiggestCrystal && Near(SaltIn(shop), 90, 0.3f), "It grows while the game is closed: " + seed.crystal);

        // The valve: shut, gentle, and so strong that sand gets past the paper; run through again it is clear.
        (shop, source, filter, dish) = Starter(Kind.Dish); shop.Disconnect(shop.From(filter)); Ensure(shop.FitValve(source) && !source.Valved && shop.FitValve(source) && source.Valved && !shop.FitValve(source), "The valve has two parts");
        source.open = 0; Run(shop, 5); Ensure(filter.Empty && !shop.pipes[0].flowing, "Shut"); source.open = 0.1f; Run(shop, 5); Ensure(filter.top.water + filter.mix.water < 15, "A thin stream");
        source.open = 1; Run(shop, 20); float past = filter.mix.sand; Ensure(past > 2, "A strong jet carries sand past: " + past); source.open = 0.5f; Ensure(shop.Fill(filter) && shop.PourIn(filter), "Back through the paper"); Run(shop, 60); Ensure(filter.mix.sand < past * 0.2f || filter.mix.sand < 0.01f, "Clear again: " + filter.mix.sand);
        // Too much water in the tank only makes it slower: the same salt comes out.
        (shop, source, filter, dish) = Starter(Kind.Dish); Ensure(shop.Dilute(source) && shop.Dilute(source), "Two jugs of water"); Run(shop, 200); Ensure(dish.Dry && Near(dish.mix.salt, 30), "Over-diluted, and still 30 g");
        // The valve moves with its table and through undo.
        source.valve = Workshop.ValveParts; source.open = 0.3f; var plan = shop.Remember(); Ensure(shop.Store(source) && shop.Restore(plan) && shop.At(source.id).Valved && Near(shop.At(source.id).open, 0.3f), "Undo brings the valve back");
        var before52 = JsonUtility.FromJson<Workshop>("{\"lastId\":3,\"seen\":true,\"tables\":[{\"id\":1,\"x\":2,\"y\":4,\"kind\":0},{\"id\":2,\"x\":7,\"y\":4,\"kind\":1},{\"id\":3,\"x\":12,\"y\":4,\"kind\":2,\"mix\":{\"water\":10,\"salt\":5,\"sand\":0}}],\"pipes\":[{\"from\":1,\"to\":2}]}"); before52.Settle();
        Ensure(before52.tables.Count == 3 && !before52.Undecided && Near(SaltIn(before52), 5) && before52.pipes.Count == 1 && before52.kept.Count == 0 && !before52.tables[0].Valved, "A 5.1 save goes on as it was");
    }

    private static UnityEngine.UI.Button Named(string name) { var all = LabUI.Root.GetComponentsInChildren<UnityEngine.UI.Button>(); var button = all.LastOrDefault(b => b.name == name); Ensure(button != null, "A button called " + name); return button; }

    /// <summary>The opening: after the card the workshop, a first choice, a first line, and a second setup beside it.</summary>
    private static IEnumerable<float> NewGame(string folder)
    {
        Start("new game"); GameSaveManager.TestDirectory = Path.Combine(folder, "workshop-new"); Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait;
        Ensure(Card().Confirm(), "The card prints"); foreach (var wait in Until("the first choice", () => WorkshopRoom.Inside && LabUI.AnyOpen, 8)) yield return wait; yield return 0.5f; Note("CHOICE"); foreach (var _ in Phone("start-choice")) yield return 0.1f;
        var shop = Lab.workshop; Named(WorkshopRoom.Name(Kind.Seed)).onClick.Invoke(); yield return 1; Ensure(shop.tables.Count == 3 && !LabUI.AnyOpen, "The third table stands"); foreach (var _ in Phone("start-room")) yield return 0.1f; foreach (var _ in Phone("start-room-16x9", 1280)) yield return 0.1f;
        Table source = shop.tables[0], filter = shop.tables[1], seed = shop.tables[2]; shop.Connect(source, filter); shop.Connect(filter, seed);

        WorkshopTable.Open(source); yield return 1.4f; var bench = WorkshopTable.Current; foreach (var _ in Phone("bench-source")) yield return 0.1f;
        Drag(bench.BoardRect, bench.Tile("sample"), new Vector2(-450, 0)); Ensure(source.mix.Empty, "A miss pours nothing"); Drag(bench.BoardRect, bench.Tile("sample"), bench.PlaceFor("sample")); Ensure(Near(source.mix.salt, 30), "Dragged in"); yield return 0.2f; Drag(bench.BoardRect, bench.Tile("valve"), bench.PlaceFor("valve")); Ensure(source.valve == 1, "The body is on"); yield return 0.3f; foreach (var _ in Phone("bench-valve-half")) yield return 0.1f; Ensure(bench.Do("valve") && source.Valved, "The valve is whole"); bench.Turn(0.4f); yield return 1; foreach (var _ in Phone("bench-valve")) yield return 0.1f; foreach (var _ in Phone("bench-valve-16x9", 1280)) yield return 0.1f;
        LabUI.CloseTop(); yield return 0.4f; WorkshopTable.Open(filter); bench = WorkshopTable.Current; source.open = 1; yield return 1; foreach (var _ in Phone("bench-filter-strong")) yield return 0.1f; source.open = 0.4f; yield return 2; foreach (var _ in Phone("bench-filter")) yield return 0.1f; LabUI.CloseTop(); yield return 0.4f;
        shop.Pour(source); WorkshopTable.Open(seed); bench = WorkshopTable.Current; Time.timeScale = 6; foreach (var wait in Until("a crystal", () => seed.crystal >= 3, 30)) yield return wait; Time.timeScale = 1; yield return 1.6f; Note("CRYSTAL"); foreach (var _ in Phone("bench-seed")) yield return 0.1f;
        Ensure(bench.Do("crystal") && shop.kept.Count == 1, "Kept"); yield return 0.5f; LabUI.CloseTop(); yield return 0.6f; foreach (var _ in Phone("start-another")) yield return 0.1f; Ensure(shop.Next == Workshop.Hint.Another, "Another way is offered");

        // The second setup beside the first.
        foreach (var t in shop.tables) shop.Drain(t); shop.Keep(seed); shop.Move(seed, 1, 7); shop.Choose(Kind.Heater); var heater = shop.tables[3]; var cooler = shop.tables[4]; Ensure(shop.Connect(filter, heater) && shop.Connect(heater, cooler), "The line turns to heating");
        shop.Pour(source); source.open = 0.5f; Time.timeScale = 4; yield return 5; Time.timeScale = 1; WorkshopTable.Open(cooler); bench = WorkshopTable.Current; yield return 0.5f; Ensure(bench.Do("coil"), "The coil is on"); LabUI.CloseTop(); yield return 0.4f;
        WorkshopTable.Open(heater); bench = WorkshopTable.Current; bench.Turn(0.8f); yield return 1.6f; Ensure(heater.heat > 0.7f && cooler.mix.water > 1, "It boils over into the cooler"); foreach (var _ in Phone("bench-heater")) yield return 0.1f; LabUI.CloseTop(); yield return 0.4f; foreach (var _ in Phone("start-running")) yield return 0.1f;
        WorkshopTable.Open(cooler); bench = WorkshopTable.Current; yield return 0.5f; foreach (var _ in Phone("bench-cooler")) yield return 0.1f; Ensure(bench.Do("drop"), "One drop"); yield return 2.8f; Ensure(bench.Headline.Contains("არაფერი"), "Pure water leaves nothing: " + bench.Headline); foreach (var _ in Phone("bench-drop")) yield return 0.1f; LabUI.CloseTop(); yield return 0.4f;

        // Up the stairs the lab goes on as it always has, and the hatch leads back.
        Game.Areas.Move("classroom"); yield return 1.2f; Ensure(Game.Personal.Inside && Lab.Making && !LabUI.AnyOpen, "Upstairs the first bench waits"); foreach (var _ in Phone("start-upstairs")) yield return 0.1f;
        foreach (var wait in Press(SaltLabRoom.HatchAt + new Vector2(0, 0.2f))) yield return wait; yield return 1.1f; Ensure(WorkshopRoom.Inside && !LabUI.AnyOpen, "And down again"); Note("OPENING DONE");
    }
}
