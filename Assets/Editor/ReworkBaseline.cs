using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ChemistryGame;
using UnityEditor;
using UnityEngine;

/// <summary>
/// HANDOFF Rework 0: replays the same opening from an empty profile and measures it, then loads the returning player's
/// fixture and checks that it comes back exactly. Walks use the game's own tap-to-walk; bench gestures are instant, so the
/// trace separates walking and waiting from the number of inputs and does not claim a player's own pace.
/// Three parts that need nothing from each other, each under about a minute. Run them again after a rework phase and compare
/// Logs/rework-trace-*.txt with Docs/connected-lab/rework-0.
/// </summary>
public static partial class ConnectedLabChecks
{
    private const string Fixture = "Docs/connected-lab/rework-0/returning-player.json";
    private static StringBuilder trace;
    private static float traceFrom, walked, waited;
    private static int inputs;

    [MenuItem("Chemistry Lab/Record rework route: first batch")]
    public static void RunFirstBatch() => Run(folder => Record("first-batch", FirstBatch(folder), folder));
    [MenuItem("Chemistry Lab/Record rework route: school")]
    public static void RunSchoolRoute() => Run(folder => Record("school", SchoolRoute(folder), folder));
    [MenuItem("Chemistry Lab/Record rework route: returning player")]
    public static void RunReturning() => Run(folder => Record("returning", Returning(folder), folder));

    private static IEnumerator Record(string name, IEnumerable<float> part, string folder)
    {
        ConnectedLab.ForceDemo = false;
        trace = new StringBuilder();
        try
        {
            foreach (var wait in part) yield return wait;
        }
        finally { File.WriteAllText("Logs/rework-trace-" + name + ".txt", trace.ToString()); GameSaveManager.TestDirectory = folder; }
    }

    private static void Note(string line) => trace.AppendLine((Time.time - traceFrom).ToString("0.0").PadLeft(6) + "s  " + line);
    private static void Start(string title) { trace.AppendLine().AppendLine("== " + title); traceFrom = Time.time; walked = waited = 0; inputs = 0; }

    /// <summary>Walks to a world point as a tap on the floor does. A door or a window ends the walk early.</summary>
    private static IEnumerable<float> Walk(string to, Vector2 goal)
    {
        var body = Game.player.GetComponent<Rigidbody2D>();
        while (Game.Areas.Settling) yield return 0.05f; // a door ignores feet that are already on it
        yield return 0.15f;
        string area = Game.Areas.Current; bool inside = Game.Personal.Inside;
        Vector2 last = body.position; float length = 0, from = Time.time;
        Game.player.WalkTo(goal); inputs++;
        while (Game.player.Walking && !LabUI.AnyOpen && area == Game.Areas.Current && inside == Game.Personal.Inside)
        {
            Ensure(Time.time - from < 15, "The way to " + to + " is open (stuck at " + body.position + ")");
            yield return 0.02f;
            float step = Vector2.Distance(body.position, last); last = body.position;
            if (step < 3) length += step; // not the jump through a door
        }
        bool door = LabUI.AnyOpen || area != Game.Areas.Current || inside != Game.Personal.Inside;
        Ensure(door || Vector2.Distance(body.position, goal) < 2.1f, "The walk to " + to + " arrives (at " + body.position + ")");
        walked += Time.time - from;
        Note("walk   " + to + ": " + length.ToString("0.0") + " units, " + (Time.time - from).ToString("0.0") + " s");
    }
    private static Vector2 InLab(Vector2 at) => Game.Personal.RoomOrigin + at;

    /// <summary>Walks to a thing in the lab and uses it with its own button.</summary>
    private static IEnumerable<float> WalkAndUse(string what, Vector2 at)
    {
        foreach (var wait in Walk(what, InLab(at))) yield return wait;
        yield return 0.4f;
        Ensure(TouchControls.Instance.Action != null, "A button is offered at " + what + " (feet " + Feet + ", window " + LabUI.AnyOpen + ", bench " + (SaltBench.Current != null) + ", beaker " + Lab.beakerPlace + ")");
        TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); inputs++;
        yield return 0.5f;
    }

    /// <summary>A wait for the apparatus, stepped at once: the same seconds the player would wait, counted on the trace's clock.</summary>
    private static void Wait(string what, Func<bool> until, float limit)
    {
        float seconds = 0;
        for (; !until(); seconds += 0.02f) { Ensure(seconds < limit, what + " ends"); Lab.Step(0.02f); }
        waited += seconds; traceFrom -= seconds;
        Note("wait   " + what + ": " + seconds.ToString("0.0") + " s");
    }
    private static void Put(SaltBench bench, string tile, Vector2 at, string what) { Drag(bench, bench.Tile(tile), at); inputs++; Note("input  " + what); }

    private static readonly Vector2 AtFilter = SaltLabRoom.FilterBench + new Vector2(0, -1), AtDishes = SaltLabRoom.DishBench + new Vector2(0, -1);

    /// <summary>From nothing: first bench, first transfer, first crystals, a jar on the shelf.</summary>
    private static IEnumerable<float> FirstBatch(string folder)
    {
        GameSaveManager.TestDirectory = Path.Combine(folder, "baseline-fresh"); Relaunch(); yield return 1.5f; Greeted(); yield return 0.3f;
        Ensure(ConnectedLab.Active && Lab.portions == 0 && Save.Data.chemCoins == 0, "The baseline starts from an empty profile without dev coins");
        Start("fresh profile: the first batch");
        foreach (var _ in Phone("rework-start")) yield return 0.3f;
        foreach (var wait in WalkAndUse("filter bench", AtFilter)) yield return wait;
        var bench = SaltBench.Current;
        Put(bench, "paper", SaltBench.FunnelAt, "filter paper"); yield return 0.3f;
        Put(bench, "beaker", SaltBench.StandAt, "beaker"); yield return 0.3f;
        Put(bench, "sample", SaltBench.FunnelAt, "pour the sample"); yield return 0.2f;
        Wait("filtering", () => Lab.funnel.Empty, 40); yield return 0.3f;
        Ensure(Near(Lab.beaker.salt, 30), "The first batch is filtered");
        Tap(bench.BeakerRect); inputs++; Note("input  take the beaker"); yield return 0.5f;
        foreach (var wait in WalkAndUse("crystal bench, carrying", AtDishes)) yield return wait;
        bench = SaltBench.Current;
        Put(bench, "wide", SaltBench.Spots[1], "wide dish"); yield return 0.3f;
        Put(bench, "beaker", SaltBench.Spots[1], "pour into the dish"); yield return 0.2f;
        Ensure(Near(Lab.wide.mix.salt, 30), "The first transfer lands"); Note("FIRST TRANSFER");
        Wait("first crystals", () => Lab.sawCrystals, 60); yield return 0.3f;
        Note("FIRST CRYSTALS");
        Wait("the dish drying", () => Lab.wide.Ready, 90); yield return 0.3f;
        bench.TapDish(Lab.wide); inputs++; yield return 0.3f; bench.Pack(); inputs++; yield return 0.3f;
        Ensure(Lab.jars == 1, "The first batch fills one jar"); Note("FIRST JAR");
        bench.Close(); yield return 0.5f;
        foreach (var wait in WalkAndUse("nearest shelf place", SaltLabRoom.ShelfSpots[1] + new Vector2(0, -0.9f))) yield return wait;
        Ensure(Lab.shelf == 2 && Lab.Imbalance() < 0.05f, "The shelf stands with its jar");
        foreach (var _ in Phone("rework-first-jar")) yield return 0.3f;
        Note("total  walking " + walked.ToString("0.0") + " s, waiting " + waited.ToString("0.0") + " s, " + inputs + " inputs");
        Footprints("starting lab");
    }

    /// <summary>Out of the lab, into every room by the middle of the hall, and home.</summary>
    private static IEnumerable<float> SchoolRoute(string folder)
    {
        GameSaveManager.TestDirectory = Path.Combine(folder, "baseline-school"); Relaunch(); yield return 1.5f; Greeted(); yield return 0.3f;
        Lab.packed = Lab.supplied.salt = 30; Lab.jars = Lab.shelf = 1; Lab.walked = Lab.paper = true; // the first jar opens the school
        Start("school round trip");
        foreach (var wait in Walk("lab door", Game.Personal.ExitPosition)) yield return wait;
        yield return 0.4f; CardButton("სკოლაში").onClick.Invoke(); inputs++; yield return 1.2f;
        Ensure(Game.Areas.Current == "hallway", "The door leads to the hall");
        foreach (var _ in Phone("rework-hall")) yield return 0.3f;
        Vector2 InHall(string room) => Game.Areas.World("hallway", new Vector2(Array.Find(SchoolLayout.HallDoors, d => d.to == room).x, SchoolAreas.BackWall - 0.6f));
        // The short loop: out of the front doorway, through the greenhouse and back in.
        foreach (var wait in Walk("the courtyard doorway", Game.Areas.World("hallway", new Vector2(0, SchoolLayout.HallFront + 0.45f)))) yield return wait;
        yield return 0.3f; Ensure(Game.Areas.Current == SchoolAreas.Courtyard, "The front doorway leads to the courtyard");
        foreach (var _ in Phone("rework-courtyard")) yield return 0.3f;
        foreach (var wait in Walk("back to the hall", Game.Areas.World(SchoolAreas.Courtyard, new Vector2(0, SchoolAreas.BackWall - 0.6f)))) yield return wait;
        yield return 0.3f; Ensure(Game.Areas.Current == "hallway", "The courtyard door leads to the hall");
        foreach (var wait in Walk("the lab door", InHall("classroom"))) yield return wait;
        yield return 0.5f; Ensure(Game.Personal.Inside, "The lab is straight ahead");
        Note("total  lab - hall - courtyard - lab: walking " + walked.ToString("0.0") + " s");
        foreach (var wait in Walk("lab door", Game.Personal.ExitPosition)) yield return wait;
        yield return 0.4f; if (LabUI.AnyOpen) { CardButton("სკოლაში").onClick.Invoke(); inputs++; } yield return 1.2f;
        // Straight at each door: a walk that only crosses another door's threshold does not go in.
        foreach (var (room, at) in new[] { ("greenhouse", LabSchool.BedsAt), ("storage", LabSchool.CratesAt), ("reading", new Vector2(-3, 2.9f)) })
        {
            foreach (var wait in Walk("the " + room + " door", InHall(room))) yield return wait;
            yield return 0.3f; Ensure(Game.Areas.Current == room, "The door leads to " + room + ", not " + Game.Areas.Current);
            foreach (var wait in Walk("what is there to use", Game.Areas.World(room, at))) yield return wait;
            if (room == "greenhouse")
            {
                foreach (var _ in Phone("rework-greenhouse")) yield return 0.3f;
                foreach (var wait in Walk("the courtyard", Game.Areas.World(room, new Vector2(SchoolLayout.GreenhouseYardDoor, SchoolAreas.BackWall - 0.6f)))) yield return wait;
                yield return 0.3f; Ensure(Game.Areas.Current == SchoolAreas.Courtyard, "The greenhouse opens to the courtyard");
                foreach (var wait in Walk("the greenhouse", Game.Areas.World(SchoolAreas.Courtyard, new Vector2(SchoolLayout.YardGreenhouseDoor, SchoolAreas.BackWall - 0.6f)))) yield return wait;
                yield return 0.3f; Ensure(Game.Areas.Current == room, "And back");
            }
            foreach (var wait in Walk("back to the hall", Game.Areas.World(room, new Vector2(0, SchoolAreas.BackWall - 0.6f)))) yield return wait;
            yield return 0.3f; Ensure(Game.Areas.Current == "hallway", "Back in the hall from " + room);
            Note("total  so far: walking " + walked.ToString("0.0") + " s");
        }
        foreach (var wait in Walk("the lab door", InHall("classroom"))) yield return wait;
        yield return 0.5f; Ensure(Game.Personal.Inside, "The middle door leads home");
        Note("total  walking " + walked.ToString("0.0") + " s");
    }

    /// <summary>The apparatus as text, without the clock, which runs whatever the player does.</summary>
    /// <summary>All of the lab but its clocks, the day's requests and the play times, which move by themselves.</summary>
    private static string Apparatus(SaltLab lab) { var copy = JsonUtility.FromJson<SaltLab>(JsonUtility.ToJson(lab)); copy.dayTime = copy.news = 0; copy.pace = new SaltPace(); copy.grow.seen = 0; copy.grow.total = 0; copy.asks = new SaltAsks(); return JsonUtility.ToJson(copy); }

    /// <summary>
    /// A lab with everything a rework could lose: tube, tank, works with a part-filled box, both extensions, a shelf,
    /// furniture and a design. Nothing in it is wet or running, so loading it must change nothing.
    /// </summary>
    private static void MakeFixture()
    {
        var data = new GameSaveData { profileCompleted = true, chemCoins = 137, equippedLabCoatID = "coat_white", labExpanded = true, labExpansionLevel = 2, labWall = "sage" };
        data.unlockedCosmeticIDs.Add("coat_white"); data.labStyles.Add("wall:sage");
        foreach (var (id, slot) in new[] { ("aquarium", 1), ("ficus", 3), ("plasma", 0), ("poster_table", 1) })
        {
            data.ownedLabItems.Add(id);
            data.labPlacements.Add(new LabPlacement { itemID = id, column = slot, row = (int)PersonalLab.ZoneOf(Array.Find(PersonalLab.Catalog, c => c.ID == id)) });
        }
        var lab = data.saltLab; int coins = 1000;
        lab.PlacePaper(); lab.PlaceDish(lab.narrow, 0); lab.PlaceDish(lab.wide, 1);
        lab.sawCrystals = lab.walked = true; lab.pours = 2;
        lab.Pin(SaltLab.Idea.Tube, ref coins); lab.PlaceTube(); lab.Pin(SaltLab.Idea.Fan, ref coins); lab.PlaceFan();
        lab.Pin(SaltLab.Idea.Tank, ref coins); lab.PlaceTank(); lab.Pin(SaltLab.Idea.Lamp, ref coins);
        lab.shelf = 2; lab.day = 6;
        lab.wing.Choose(0, SaltWing.Craft.Works); lab.wing.Choose(1, SaltWing.Craft.Crystal);
        // Ten filtered portions through the works, then a hand-made jar run and one dry dish left waiting.
        while (lab.wing.boxed < 7) lab.Step(0.05f);
        lab.wing.stopped = true; Run(lab, 600);
        foreach (var dish in new[] { lab.narrow, lab.wide }) lab.Collect(dish);
        lab.Pack(); lab.sold = 4;
        lab.PourSample(); Run(lab, 200);
        lab.wing.vat.Add(new SaltMix(0, 50, 0)); lab.supplied.salt += 50; lab.wing.calm = 40;
        lab.battery.worked = true; lab.battery.designs.Add(new SaltDesign { name = "სქემა 1", metals = "ZCZCZC", volts = 2.1f });
        lab.school.visited = lab.school.lampLit = lab.school.pleated = true; lab.school.rocks = 2;
        Ensure(lab.wing.boxed >= 7 && lab.wing.boxed < SaltWing.BoxJars && lab.jars > 0 && lab.narrow.Ready && lab.tube && lab.tank && lab.fan && lab.lampPinned && lab.Imbalance() < 0.05f,
            "The fixture is a lab a player could have (box " + lab.wing.boxed + ", jars " + lab.jars + ", missing " + lab.Imbalance() + ")");
        Directory.CreateDirectory(Path.GetDirectoryName(Fixture));
        File.WriteAllText(Fixture, JsonUtility.ToJson(data, true));
    }

    /// <summary>The fixture is made once, by the build before the rework, and never written again.</summary>
    private static IEnumerable<float> Returning(string folder)
    {
        if (!File.Exists(Fixture)) MakeFixture();
        string profile = Path.Combine(folder, "baseline-returning");
        Directory.CreateDirectory(Path.Combine(profile, ConnectedLab.Folder));
        File.Copy(Fixture, Path.Combine(profile, ConnectedLab.Folder, "chem-lab.json"), true);
        var saved = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(Fixture));
        saved.saltLab.wing.Settle(); // the works of the old build is the packer now; everything else must be equal to the letter
        string before = Apparatus(saved.saltLab);
        void Same(string when)
        {
            string now = Apparatus(Lab);
            int at = 0; while (at < now.Length && at < before.Length && now[at] == before[at]) at++;
            string Near(string s) => s.Substring(Mathf.Max(0, at - 60), Mathf.Min(120, s.Length - Mathf.Max(0, at - 60)));
            Ensure(now == before, "The workshop is unchanged " + when + ": was " + Near(before) + " NOW " + Near(now));
            Ensure(Save.Data.chemCoins == saved.chemCoins && Game.Personal.Level == saved.labExpansionLevel && Save.Data.labWall == saved.labWall, "Coins, rooms and colours are unchanged " + when);
            foreach (var item in saved.labPlacements)
                Ensure(Save.Data.labPlacements.Exists(p => p.itemID == item.itemID && p.column == item.column && p.row == item.row), item.itemID + " stays in its place " + when);
        }
        GameSaveManager.TestDirectory = profile; Relaunch(); yield return 1.5f;
        Same("after loading");
        Start("returning player: one batch, filter to crystals to packer");
        foreach (var wait in Walk("filter bench", InLab(AtFilter))) yield return wait;
        foreach (var _ in Phone("rework-returning")) yield return 0.3f;
        foreach (var wait in Walk("filter to crystals", InLab(AtDishes))) yield return wait;
        foreach (var wait in Walk("crystals to the packer", InLab(LabWing.PackerAt + new Vector2(0, -1)))) yield return wait;
        foreach (var _ in Phone("rework-packer")) yield return 0.3f;
        foreach (var wait in Walk("packer to the shelf", InLab(SaltLabRoom.ShelfSpots[1] + new Vector2(0, -0.9f)))) yield return wait;
        foreach (var wait in Walk("shelf to the lamp bench", InLab(SaltLabRoom.LampAt + new Vector2(0, -1)))) yield return wait;
        foreach (var wait in Walk("lamp bench to the door", Game.Personal.ExitPosition)) yield return wait;
        LabUI.CloseTop(); yield return 0.5f;
        Note("total  walking " + walked.ToString("0.0") + " s");
        Footprints("expanded lab");
        Same("after a walk");
        Save.Commit(); Relaunch(); yield return 1.5f; Same("after a second launch");
        Game.Personal.PhotoMode(); yield return 0.8f; foreach (var _ in Phone("rework-returning-whole")) yield return 0.3f; Game.Personal.LeavePhotoMode();
        Note("fixture returned exactly, twice");
    }

    /// <summary>Everything solid in the lab, in room units, for drawing the layout to scale.</summary>
    private static void Footprints(string title)
    {
        trace.AppendLine().AppendLine("== footprints, " + title + " (x from..to, y from..to; back wall y " + Game.Personal.BackWallY + ")");
        var feet = Game.player.GetComponent<BoxCollider2D>();
        trace.AppendLine("player feet " + feet.size + " at " + feet.offset + "; camera limits " + (Game.Personal.RoomMinimum - Game.Personal.RoomOrigin) + " to " + (Game.Personal.RoomMaximum - Game.Personal.RoomOrigin));
        foreach (var box in UnityEngine.Object.FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None))
        {
            if (box.isTrigger || box == feet || Vector2.Distance(box.bounds.center, Game.Personal.RoomOrigin) > 60) continue;
            Vector2 min = (Vector2)box.bounds.min - Game.Personal.RoomOrigin, max = (Vector2)box.bounds.max - Game.Personal.RoomOrigin;
            trace.AppendLine($"{min.x,6:0.0} ..{max.x,6:0.0}  {min.y,6:0.0} ..{max.y,6:0.0}  {box.name}");
        }
    }
}
