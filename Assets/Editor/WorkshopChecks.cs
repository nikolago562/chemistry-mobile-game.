using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Kind = ChemistryGame.Workshop.Kind;
using Table = ChemistryGame.Workshop.Table;

/// <summary>Phase 5.1: tables that move and pipes that find their way. No layout, interruption or damaged save may lose a gram.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check workshop")]
    public static void RunWorkshop() => Run(folder => Record("workshop", WorkshopRoute(folder), folder));
    /// <summary>The rules alone, without Play mode.</summary>
    [MenuItem("Chemistry Lab/Check workshop rules")]
    public static void RunWorkshopRules() { WorkshopRules(); Debug.Log("WORKSHOP_RULES_PASSED"); }

    private static float SaltIn(Workshop shop) => shop.flask.salt + shop.tables.Sum(t => t.top.salt + t.mix.salt);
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
        Ensure(old.sold == 27 && old.jar == 12 && old.workshop.tables.Count == 3 && old.workshop.pipes.Count == 0, "An older save keeps its lab and gets the first tables");
        var shop = old.workshop; Table source = shop.tables[0], filter = shop.tables[1], dish = shop.tables[2];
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
                    case 4: if (any.Pour(table)) poured += 30; break;
                    default: if (dice.Next(4) == 0 && any.pipes.Count > 0) any.Disconnect(any.pipes[0]); else if (any.Fill(table)) any.PourIn(other); break;
                }
                for (int i = 0; i < 20; i++) any.Step(0.1f);
                Sound(any, "in layout " + game); laid += any.pipes.Count(p => p.path != null); stuck += any.pipes.Count(p => p.path == null);
                Ensure(Near(SaltIn(any), poured, 0.05f) && any.tables.All(t => t.top.water >= 0 && t.mix.water >= 0 && any.Fits(t, t.x, t.y)), "Nothing is lost in layout " + game + ": " + SaltIn(any) + " of " + poured);
            }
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
        Start("workshop"); WorkshopRules(); Note("rules hold");
        GameSaveManager.TestDirectory = Path.Combine(folder, "workshop"); Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Greeted(); yield return 0.3f; // the first load can be slow
        Lab.packed = Lab.supplied.salt = 30; Lab.jars = Lab.shelf = Lab.sold = 1; Lab.walked = Lab.paper = Lab.sawCrystals = Lab.planPinned = Lab.tube = Lab.tubeBuilt = true; Lab.products.tried = 1; yield return 0.5f;
        foreach (var _ in Phone("shop-hatch")) yield return 0.1f;
        foreach (var wait in Press(SaltLabRoom.HatchAt + new Vector2(0, 0.2f))) yield return wait;
        yield return 1.1f; Ensure(WorkshopRoom.Inside && Lab.workshop.seen, "The hatch leads down"); foreach (var _ in Phone("shop-room")) yield return 0.1f;
        var shop = Lab.workshop; Table source = shop.tables[0], filter = shop.tables[1], dish = shop.tables[2]; var room = WorkshopRoom.Instance;
        Vector2 Port(Table t, bool o) => room.World(WorkshopRoom.Port(t, o)); Vector2 Body(Table t) => room.World(WorkshopRoom.Foot(t)) + new Vector2(0, 1.2f);

        foreach (var wait in Use(Workshop.Area, WorkshopRoom.BoardAt + new Vector2(0, -1))) yield return wait;
        yield return 1.2f; var plan = WorkshopLayout.Current; Ensure(plan != null, "The board opens the plan"); foreach (var _ in Phone("shop-plan")) yield return 0.1f; foreach (var _ in Phone("shop-plan-16x9", 1280)) yield return 0.1f;
        void Tap(Vector2 at) { plan.Down(at); } void Slide(Table t, int x, int y) { var from = Body(t); plan.Down(from); plan.Drag(from + new Vector2(x - t.x, y - t.y)); }
        Tap(Port(source, true)); yield return 0.2f; foreach (var _ in Phone("shop-preview")) yield return 0.1f; Tap(Port(filter, false)); Ensure(shop.pipes.Count == 1, "Two taps lay a pipe");
        Tap(Port(filter, true)); Tap(Port(dish, false)); Ensure(shop.pipes.Count == 2, "And the next");
        shop.Pour(source); yield return 2; Ensure(shop.pipes[0].flowing, "It runs while the plan is open");
        Slide(filter, 5, 3); Ensure(!shop.Fits(filter, filter.x, filter.y), "Too close"); yield return 0.3f; foreach (var _ in Phone("shop-red")) yield return 0.1f; plan.Drop(true); Ensure(filter.x == 7 && filter.y == 4, "A red place gives it back");
        Slide(filter, 7, 1); plan.Drop(true); Slide(dish, 13, 7); plan.Drop(true); yield return 1; Ensure(filter.y == 1 && dish.y == 7 && shop.pipes.All(p => p.path != null), "Both moved, pipes and all"); foreach (var _ in Phone("shop-moved")) yield return 0.1f;
        CardButton("უკან დაბრუნება").onClick.Invoke(); Ensure(dish.y == 4 && filter.y == 1, "One step back");
        CardButton("+ " + WorkshopRoom.Name(Kind.Source)).onClick.Invoke(); yield return 0.2f; Ensure(shop.Count(Kind.Source) == 2, "A second tank");
        plan.GetComponentInParent<LabWindow>().Close(); yield return 0.8f; Ensure(!LabUI.AnyOpen, "Back in the room"); foreach (var _ in Phone("shop-running")) yield return 0.1f;

        // Closed in the middle of a batch: the layout and the grams are where they were, and the line goes on.
        float salt = SaltIn(shop); string places = Places(shop); Save.Commit(); Relaunch(); yield return 1.5f; shop = Lab.workshop;
        Ensure(Places(shop) == places && Near(SaltIn(shop), salt), "Everything is where it was after a relaunch");
        foreach (var wait in Press(SaltLabRoom.HatchAt + new Vector2(0, 0.2f))) yield return wait; yield return 1.1f; room = WorkshopRoom.Instance; dish = shop.tables[2];
        Time.timeScale = 6; foreach (var wait in Until("dry salt", () => dish.Dry, 40)) yield return wait; Time.timeScale = 1; foreach (var _ in Phone("shop-dry")) yield return 0.1f;
        foreach (var wait in Use(Workshop.Area, WorkshopRoom.Foot(dish) + new Vector2(0, -0.6f))) yield return wait;
        yield return 0.5f; foreach (var _ in Phone("shop-table")) yield return 0.1f; float jar = Lab.jar; CardButton("მარილის აღება").onClick.Invoke(); Ensure(Near(Lab.jar - jar, 30, 0.2f) && Lab.Imbalance() < 0.05f, "The salt is the lab's own: " + (Lab.jar - jar)); LabUI.CloseTop(); yield return 0.4f;
        foreach (var wait in Walk("the stairs", Game.Areas.World(Workshop.Area, new Vector2(0, SchoolAreas.BackWall - 0.6f)))) yield return wait;
        yield return 0.8f; Ensure(Game.Personal.Inside, "The stairs lead up"); foreach (var _ in Phone("shop-up")) yield return 0.1f; LabSchool.GoOut(Game); yield return 1;
        Game.Personal.Move(true); Game.Areas.Move(Workshop.Area); yield return 0.6f; Ensure(WorkshopRoom.Instance.GetComponentsInChildren<Transform>().Length > 0 && Object.FindObjectsByType<WorldInteractable>(FindObjectsSortMode.None).Length >= 5, "The school leaves the workshop alone");
        Note("done");
    }
}
