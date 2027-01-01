using System;
using System.Collections;
using System.IO;
using ChemistryGame;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// The connected-lab trial against a throwaway demo profile: who starts where, isolation, resume, restart and return,
/// then the two benches: the material model's books and one session through the close-ups.
/// Takes about a minute and a half. Call Run outside Play mode; the result is in Logs/connected-lab-checks-result.txt.
/// </summary>
public static partial class ConnectedLabChecks
{
    private const string Result = "Logs/connected-lab-checks-result.txt";
    private static EnterPlayModeOptions previousOptions;
    private static string previousDirectory, error;
    private static IEnumerator steps;
    private static double next;

    private static GameSaveManager Save => GameSaveManager.Instance;
    private static LabGame Game => LabGame.Instance;

    /// <summary>The parts need nothing from each other, so each can be rerun alone while working on it.</summary>
    [MenuItem("Chemistry Lab/Check connected lab trial")]
    public static void Run() => Run(true, true, true);
    [MenuItem("Chemistry Lab/Check connected lab trial: lab half")]
    public static void RunLab() => Run(true, false, false);
    [MenuItem("Chemistry Lab/Check connected lab trial: school half")]
    public static void RunSchool() => Run(false, true, false);
    [MenuItem("Chemistry Lab/Check connected lab trial: rooms part")]
    public static void RunRooms() => Run(false, false, true);

    private static void Run(bool lab, bool school, bool rooms) => Run(folder => Parts(folder, lab, school, rooms));
    private static void Run(Func<string, IEnumerator> parts)
    {
        if (EditorApplication.isPlaying) throw new Exception("Stop Play mode first.");
        File.Delete(Result);
        previousOptions = EditorSettings.enterPlayModeOptions;
        Leftover(); previousDirectory = GameSaveManager.TestDirectory; running = true;
        EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;
        string folder = Path.GetFullPath("Logs/connected-lab-qa");
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        Directory.CreateDirectory(folder);
        // A finished demo profile with things the trial must not touch, and a setting it should keep.
        var demo = new GameSaveData { profileCompleted = true, openingBeat = Opening.Beats.Done, chapter = Chapters.Last + 1, chemCoins = 123, reduceMotion = true, hairColor = 2 };
        File.WriteAllText(Path.Combine(folder, "chem-lab.json"), JsonUtility.ToJson(demo));
        GameSaveManager.TestDirectory = folder;
        GameSaveManager.DevOverride = false;
        JournalHub.SkipContinue = true;
        ConnectedLab.StartInLab = ConnectedLab.OldStart = true; // most checks are about the lab's benches and the old workshop
        ConnectedLab.ForceDemo = true; // the first scene is the demo, to compare against; later launches are real
        error = null;
        steps = parts(folder);
        next = EditorApplication.timeSinceStartup + 1.5;
        EditorSceneManager.OpenScene("Assets/Scenes/MainLab.unity");
        Application.logMessageReceived += Observe;
        EditorApplication.update += Tick;
        EditorApplication.isPlaying = true;
    }

    private static void Ensure(bool ok, string message) { if (!ok) throw new Exception(message); }

    private static SaltLab Lab => Save.Data.saltLab;
    private static void Run(SaltLab lab, float seconds) { for (float t = 0; t < seconds; t += 0.05f) lab.Step(0.05f); }
    private static bool Near(float a, float b, float by = 0.1f) => Mathf.Abs(a - b) < by;

    /// <summary>The material model alone: HANDOFF's observable result, the unexpected results and the books.</summary>
    private static void Model()
    {
        var lab = new SaltLab();
        void Books(string when) => Ensure(lab.Imbalance() < 0.05f, "Grams go missing " + when + ": " + lab.Imbalance());
        Ensure(lab.PlacePaper() && lab.PlaceBeaker() && lab.PourSample() && !lab.PourSample(), "The stand takes one portion at a time");
        Run(lab, 20);
        Ensure(lab.funnel.Empty && Near(lab.paperSand, 20) && Near(lab.beaker.water, 100) && Near(lab.beaker.salt, 30) && lab.BeakerClear, "Filtering keeps the sand and passes the salt water");
        Ensure(!lab.PourInto(lab.narrow), "Nothing pours into a dish that is not there");
        lab.PlaceDish(lab.narrow, 0); lab.PlaceDish(lab.wide, 1); lab.TakeBeaker();
        Ensure(!lab.PlaceDish(lab.narrow, 1), "Two dishes never share a place");
        Ensure(lab.PourInto(lab.narrow) && lab.beaker.Empty && !lab.PourInto(lab.wide), "A transfer empties its source once");
        lab.PlaceBeaker(); lab.PourSample(); Run(lab, 20); lab.TakeBeaker(); lab.PourInto(lab.wide);
        Run(lab, 200); Books("in two batches");
        Ensure(Near(lab.narrow.firstCrystals / lab.wide.firstCrystals, 2, 0.05f) && Near(lab.narrow.mix.Crystals, 30) && Near(lab.wide.mix.Crystals, 30),
            "Twice the area: half the time, the same salt (" + lab.narrow.firstCrystals + " s, " + lab.wide.firstCrystals + " s)");
        Ensure(lab.Collect(lab.narrow) && lab.Collect(lab.wide) && !lab.Collect(lab.wide) && Near(lab.jar, 60), "Dry salt is collected once");
        // Overflow, a missing beaker, no filter, and the way back.
        lab.PlaceBeaker(); lab.PourSample(); Run(lab, 20); lab.PourSample(); Run(lab, 20);
        Ensure(Near(lab.beaker.water, SaltLab.BeakerCapacity) && Near(lab.spill.water, 70), "A full beaker overflows");
        lab.Wipe(); lab.TakeBeaker(); lab.TakePaper(); lab.PourSample(); Run(lab, 5);
        Ensure(Near(lab.spill.sand, 20), "Without a beaker it spills");
        lab.Wipe(); lab.PourInto(lab.wide); lab.PlaceBeaker(); lab.PourSample(); Run(lab, 5);
        Ensure(Near(lab.beaker.sand, 20) && lab.PlacePaper() && lab.PourBack(), "Sandy water can go back through the funnel");
        Run(lab, 20); Ensure(lab.BeakerClear && Near(lab.paperSand, 20), "A second pass clears it"); Books("after mistakes");
        // The tube: straight to the left dish, and visibly wasted without one.
        int coins = 0;
        Ensure(!lab.CanPin(SaltLab.Idea.Tank) && lab.Pin(SaltLab.Idea.Fan, ref coins) && lab.Pin(SaltLab.Idea.Tube, ref coins) && !lab.fanPinned && !lab.PlaceFan(), "An unbuilt plan gives way to the new one");
        Ensure(!lab.Pin(SaltLab.Idea.Tube, ref coins) && lab.PlaceTube() && !lab.PlaceBeaker(), "The tube takes the beaker's place");
        float before = lab.narrow.mix.salt; lab.PourSample(); Run(lab, 20);
        Ensure(Near(lab.narrow.mix.salt - before, 30), "The tube feeds the lower dish");
        Run(lab, 200); lab.Collect(lab.narrow); lab.TakeDish(lab.narrow); lab.PourSample(); Run(lab, 20);
        Ensure(Near(lab.spill.salt, 30), "A tube to nowhere spills"); Books("with the tube");
        // The fan: a second improvement beside the first. Same salt, half the time.
        Ensure(!lab.Pin(SaltLab.Idea.Fan, ref coins), "The second improvement costs coins");
        coins = 90;
        Ensure(lab.Pin(SaltLab.Idea.Fan, ref coins) && coins == 60 && lab.planPinned && lab.PlaceFan(), "A built improvement stays when the next is bought");
        lab.TakeTube(); lab.TakeDish(lab.narrow); lab.TakeDish(lab.wide); lab.PlaceDish(lab.narrow, 0);
        lab.TakeBeaker(); lab.PourInto(lab.narrow); Run(lab, 200); lab.Collect(lab.narrow);
        lab.PlacePaper(); lab.PlaceBeaker(); lab.PourSample(); Run(lab, 60); lab.TakeBeaker(); lab.PourInto(lab.narrow); Run(lab, 100);
        Ensure(Near(lab.narrow.firstCrystals, 10, 0.5f) && Near(lab.narrow.mix.Crystals, 30), "The fan halves the wait: " + lab.narrow.firstCrystals); Books("with the fan");
        // Jars and coins: whole jars only, each sold once.
        float loose = lab.jar; int filled = lab.Pack();
        Ensure(filled == Mathf.Min(SaltLab.ShelfJars, Mathf.FloorToInt((loose + 0.5f) / 30)) && lab.jars == filled && lab.Sell(99) == filled * 10 && lab.Sell(1) == 0, "Jars are packed and sold once"); Books("on the shelf");
        // The tank: three portions from one pour, and never more than the vessel below can take.
        Ensure(lab.Pin(SaltLab.Idea.Tank, ref coins) && coins == 10 && !lab.FillTank() && lab.PlaceTank() && lab.FillTank() && !lab.FillTank() && !lab.TakeTank(), "The tank is bought, stands and fills once");
        lab.Wipe(); lab.TakePaper(); lab.PlacePaper(); lab.PlaceBeaker(); Run(lab, 60);
        Ensure(lab.spill.Empty && Near(lab.beaker.water, 100) && Near(lab.held.water, 200), "The tank waits while the beaker is full");
        lab.TakeBeaker(); Run(lab, 5);
        Ensure(lab.spill.Empty && Near(lab.held.water, 200), "The tank waits while nothing stands below");
        lab.PourInto(lab.narrow); lab.PlaceTube(); Run(lab, 400);
        Ensure(lab.held.Empty && lab.spill.Empty && Near(lab.narrow.mix.Crystals, 120, 0.5f) && lab.TakeTank(), "Tank and tube run by themselves: " + lab.narrow.mix.Crystals); Books("with the tank");
        // A night: what was prepared, only as much as fits, and nothing twice.
        lab.PlaceTank(); lab.PlaceTube(); lab.Collect(lab.narrow); lab.FillTank(); lab.dayTime = SaltLab.DaySeconds;
        Ensure(Near(lab.Hour, 22) && Near(lab.Sleep(), 90, 0.5f) && lab.day == 2 && lab.dayTime == 0 && lab.held.Empty && lab.spill.Empty && lab.tank && lab.tube && lab.fan, "The night finishes what was prepared and keeps the setup");
        Ensure(Near(lab.Sleep(), 0) && Near(lab.narrow.mix.Crystals, 90, 0.5f) && lab.day == 3, "An idle night makes nothing"); Books("overnight");
        Battery(lab); Books("in the battery");
        School();
        Wing();
        var copy = JsonUtility.FromJson<SaltLab>(JsonUtility.ToJson(lab));
        Ensure(System.Math.Abs(copy.evaporated - lab.evaporated) < 1e-6, "The evaporated total survives a save");
        copy.evaporated = lab.evaporated; // JSON keeps 15 digits of a double: equal in value, not in text
        Ensure(JsonUtility.ToJson(copy) == JsonUtility.ToJson(lab) && copy.Imbalance() < 0.05f, "The apparatus survives a save");
    }

    /// <summary>What the school asks and gives, and that a player who never exhibits can still buy everything.</summary>
    private static void School()
    {
        var lab = new SaltLab(); var school = lab.school; int coins = 0;
        Ensure(school.Paint(lab) == 0 && school.Melt(lab) == 0 && school.Light(lab) == 0 && school.Show(SaltSchool.Piece.Salt, lab) == 0 && lab.jars == 0, "Nothing is given for nothing");
        Ensure(school.Dig(lab) && !school.Dig(lab) && school.Pick(lab) && !school.Pick(lab) && school.rocks == 3 && school.flowers == 2, "Gathering is once a day");
        lab.PlacePaper(); lab.PlaceBeaker(); lab.PourSample(); float plain = lab.FlowRate; Run(lab, 20);
        Ensure(Near(lab.beaker.salt, 36) && lab.beaker.Crystals < 0.01f && school.rocks == 2 && lab.Imbalance() < 0.05f, "Rock salt fills the water with salt, never past what it holds");
        lab.jars = 6; lab.sold = 0;
        Ensure(school.Melt(lab) == 45 && school.Melt(lab) == 0 && lab.jars == 4 && school.Paint(lab) == 40 && school.Paint(lab) == 0 && lab.jars == 3 && school.flowers == 1, "Each problem is solved and paid once");
        lab.day++; Ensure(school.Paint(lab) == 20 && lab.jars == 2 && school.Pick(lab) && school.Dig(lab), "Tomorrow there is a new picture and new things to gather");
        lab.battery.worked = true; Ensure(school.Light(lab) == 0, "A lent lamp is not given away"); lab.lampPinned = true; Ensure(school.Light(lab) == 50 && school.Light(lab) == 0, "A lamp that worked in the lab works in the hallway");
        // Only sold jars pay: no request, no exhibition.
        lab = new SaltLab { sawCrystals = true }; school = lab.school;
        void Earn(int price) { while (coins < price) { lab.jars = 1; coins += lab.Sell(1); } }
        Ensure(lab.Pin(SaltLab.Idea.Tube, ref coins) && lab.PlaceTube(), "The first idea is free");
        foreach (var idea in new[] { SaltLab.Idea.Fan, SaltLab.Idea.Tank, SaltLab.Idea.Lamp }) { Earn(lab.Price(idea)); Ensure(lab.Pin(idea, ref coins), "Jars alone buy " + idea); }
        foreach (SaltSchool.Ware ware in Enum.GetValues(typeof(SaltSchool.Ware))) { Earn(SaltSchool.Price(ware)); Ensure(school.Buy(ware, ref coins) && !school.Buy(ware, ref coins), "Jars alone buy " + ware); }
        Ensure(school.Shown == 0 && !school.lampLit && coins < 10, "Nobody had to exhibit");
        lab.PlacePaper(); Ensure(Near(lab.FlowRate, plain * 2, 0.01f), "A pleated filter runs twice as fast");
    }

    /// <summary>The bought rooms' workshops: each lives off an older bench, none loses a gram, and the works stop by themselves.</summary>
    private static void Wing()
    {
        var lab = new SaltLab(); var wing = lab.wing;
        void Books(string when) => Ensure(lab.Imbalance() < 0.05f, "Grams go missing " + when + ": " + lab.Imbalance());
        int coins = SaltWing.PackerPrice * 2;
        Ensure(wing.BuyPacker(ref coins) && !wing.BuyPacker(ref coins) && coins == SaltWing.PackerPrice, "The packer is bought once");
        Ensure(!wing.Choose(0, SaltWing.Craft.Works) && wing.Choose(1, SaltWing.Craft.Crystal) && !wing.Choose(0, SaltWing.Craft.Crystal), "A room holds one workshop, and the packer is not one");
        var old = new SaltWing { boxed = 7 }; old.crafts[0] = SaltWing.Craft.Works; old.crafts[1] = SaltWing.Craft.Crystal; old.Settle(); old.Settle();
        Ensure(old.packer && old.boxed == 7 && old.crafts[0] == SaltWing.Craft.None && old.crafts[1] == SaltWing.Craft.Crystal, "An older save's works becomes the packer with its box");
        // The works: idle without the line, then one endless line that stops at a full box.
        Run(lab, 5); Ensure(lab.portions == 0, "The works need the salt line"); Ensure(wing.State(lab) == SaltWing.Packing.NoLine, "It says that the line is missing");
        lab.PlacePaper(); lab.PlaceDish(lab.wide, 0); lab.tube = lab.tank = lab.fan = true;
        // Every packed jar and every taken dish is announced exactly once: the room's picture hangs on these.
        int told = 0, taken = 0;
        for (float t = 0; t < 1200; t += 0.05f)
        {
            lab.Step(0.05f); told += wing.PackedNow; if (wing.CollectedNow != 0) taken++;
            if (t % 7 < 0.05f) { bool was = wing.stopped; wing.stopped = true; lab.Step(0); Ensure(wing.PackedNow == 0 && wing.CollectedNow == 0, "A stopped packer takes nothing"); wing.stopped = was; }
        }
        Ensure(told == wing.boxed && taken > 0, "Told jars " + told + ", boxed " + wing.boxed); Ensure(wing.State(lab) == SaltWing.Packing.BoxFull, "It says that the box is full");
        Ensure(wing.boxed == SaltWing.BoxJars && lab.spill.Empty, "The works fill one box: " + wing.boxed);
        int portions = lab.portions; Run(lab, 600); Ensure(lab.portions == portions && lab.jar >= SaltWing.Reserve - 0.1f, "A full box stops the line and spoons are left over"); Books("in the works");
        Ensure(wing.Stock(lab) == 6 && lab.jars == 6 && wing.Ship() == 6 * SaltWing.BoxPrice && wing.Ship() == 0, "The box pays once");
        wing.stopped = true; lab.FillTank(); Run(lab, 300);
        // One crystal under the lid, one without it.
        void Brine() { lab.beakerPlace = SaltLab.Place.Hand; lab.beaker.Add(new SaltMix(100, 30, 0)); lab.supplied.Add(new SaltMix(100, 30, 0)); }
        Brine(); lab.beaker.sand = 1; Ensure(!wing.Grow(lab), "Sandy water is refused"); lab.beaker.sand = 0;
        Ensure(wing.Grow(lab) && !wing.Grow(lab), "The vat takes a carried beaker"); Run(lab, 410);
        Ensure(Near(wing.vat.Crystals, 30) && wing.Clarity > 0.99f && wing.CanCut, "Slow water makes a clear crystal");
        Brine(); wing.Grow(lab); Ensure(Near(wing.vat.Crystals, 24, 0.3f), "Thin brine takes some of it back: " + wing.vat.Crystals);
        wing.open = true; Run(lab, 90); Ensure(Near(wing.vat.Crystals, 60, 0.3f) && Near(wing.Clarity, 0.4f, 0.02f), "Haste shows: " + wing.Clarity); Books("in the vat");
        Ensure(SaltWing.Worth(60, 1) > SaltWing.Worth(60, wing.Clarity) && SaltWing.Worth(60, 1) > 2 * SaltWing.Worth(30, 1) && SaltWing.Worth(30, 0) == SaltLab.JarPrice, "Clear and large is worth more");
        Ensure(wing.Cut(lab, true) == 0 && Near(wing.kept, 60, 0.3f) && !wing.CanCut && wing.vat.Empty, "A kept crystal leaves the vat"); Books("on show");
        // Lanterns: four orders, each with its own answer, once a day.
        Ensure(wing.Choose(1, SaltWing.Craft.Lantern), "An empty vat can make way");
        void Build(string metals) { lab.Rebuild(new SaltDesign { metals = metals }); for (int i = 0; i < 3; i++) if (metals[i * 2] != '-') { lab.EmptyCup(i); lab.battery.cups[i].mix.Add(new SaltMix(34, 9, 0)); lab.supplied.Add(new SaltMix(34, 9, 0)); } }
        foreach (var (day, wrong, right) in new[] { (4, "ZCZCZC", "MCMCMC"), (5, "MCMC--", "ZCZCZC"), (6, "ZCZCZC", "MCMC--"), (7, "ZCZCZC", "MFMF--") })
        {
            lab.day = day; Build(wrong); Ensure(lab.battery.Lit && wing.Deliver(lab) == 0, SaltWing.Order(day) + " refuses " + wrong);
            Build(right); Ensure(wing.Deliver(lab) == SaltWing.LanternPay && !lab.battery.Lit, SaltWing.Order(day) + " takes " + right);
            Build(right); Ensure(wing.Deliver(lab) == 0, "One lantern a day");
        }
        Ensure(wing.lanterns == 4, "Four lanterns hang"); Books("in the lanterns");
        // Overnight: the works run in the dark too.
        wing.stopped = false; Ensure(lab.Sleep() > 200 && wing.boxed > 5, "A night fills the box: " + wing.boxed);
    }

    /// <summary>The lamp bench's rules: many arrangements reach the same lamp, and none of them is listed anywhere in the game.</summary>
    private static void Battery(SaltLab lab)
    {
        const Metal M = Metal.Magnesium, Z = Metal.Zinc, F = Metal.Iron, C = Metal.Copper, O = Metal.None;
        var b = lab.battery;
        SaltBattery.State Hang(params Metal[] metals)
        {
            for (int i = 0; i < 6; i++) b.Put(i / 2, i % 2 == 1, O);
            for (int i = 0; i < 6; i++) if (metals[i] != O) b.Put(i / 2, i % 2 == 1, metals[i]);
            for (int i = 0; i < 3; i++) { lab.EmptyCup(i); if (metals[i * 2] != O || metals[i * 2 + 1] != O) { lab.WaterCup(i); lab.jar += 9; lab.supplied.salt += 9; for (int n = 0; n < 3; n++) Ensure(lab.SpoonCup(i), "Salt dissolves"); } }
            return b.Look(out _);
        }
        const SaltBattery.State Lit = SaltBattery.State.Lit, Weak = SaltBattery.State.Weak;
        Ensure(b.Look(out _) == SaltBattery.State.Nothing && b.Volts == 0, "An empty bench is quiet");
        Ensure(Hang(Z, C, O, O, O, O) == Weak && Near(b.Volts, 0.7f, 0.01f) && Hang(Z, C, Z, C, O, O) == Weak, "One or two zinc cups are too weak");
        Ensure(Hang(Z, C, Z, C, Z, C) == Lit && Near(b.Volts, 2.1f, 0.01f), "Three zinc cups light the lamp");
        float three = b.Brightness;
        Ensure(Hang(M, C, O, O, M, C) == Lit && b.Brightness > three, "Two magnesium cups do too, with a gap the wire bridges");
        Ensure(Hang(M, C, Z, C, O, O) == Lit && Hang(M, F, M, Z, Z, C) == Lit && Hang(M, F, F, C, F, C) == Weak, "Mixed cups follow the same rules");
        Ensure(Hang(C, Z, C, Z, C, Z) == SaltBattery.State.Reversed && Hang(M, C, C, M, M, C) == Weak && Hang(Z, Z, Z, C, Z, C) == SaltBattery.State.SameMetals, "Turned cups cancel, a turned row stays dark");
        // Salt: none, a little, more. Sandy water works as well.
        Hang(Z, C, Z, C, Z, C); for (int i = 0; i < 3; i++) { lab.EmptyCup(i); lab.WaterCup(i); }
        Ensure(b.Look(out _) == SaltBattery.State.NoSalt && b.Volts > 2, "Tap water gives a reading but no light");
        lab.jar += 9; lab.supplied.salt += 9; for (int i = 0; i < 3; i++) lab.SpoonCup(i);
        float weak = b.Brightness;
        Ensure(weak > 0.1f && weak < three && b.Lit, "One spoon each: dimmer");
        lab.EmptyCup(0); lab.TakeTube(); lab.PlaceBeaker(); lab.TakeBeaker(); lab.beaker.Add(new SaltMix(50, 15, 10)); lab.supplied.Add(new SaltMix(50, 15, 10));
        Ensure(lab.PourCup(0) && Near(b.cups[0].mix.water, SaltCup.Capacity) && Near(lab.beaker.water, 16) && !lab.PourCup(0) && b.Lit, "Water from the filter bench works, sand and all, up to the brim");
        b.closed = false; Ensure(!b.Lit && b.Look(out _) == SaltBattery.State.SwitchedOff, "The switch"); b.closed = true;
        // Designs: only lit ones, once each; rebuilding gives new strips and keeps the water.
        Ensure(b.Keep(" ") && !b.Keep("again") && b.designs[0].name == "სქემა 1", "A lit circuit is kept once");
        lab.Step(1); Ensure(b.worked, "The first light is remembered");
        // Strips run out: zinc after a long time of light, magnesium sooner and even in the dark; copper never.
        Run(lab, 3500);
        Ensure(!b.Lit && b.cups[0].leftLife == 0 && b.cups[0].rightLife == 1 && b.Look(out _) == SaltBattery.State.Worn, "Zinc dissolves, copper stays");
        float water = b.cups[1].mix.water; lab.Rebuild(b.designs[0]);
        Ensure(b.Lit && b.cups[1].mix.water == water, "Rebuilding brings the light back");
        Hang(M, C, Z, C, O, O); b.closed = false; Run(lab, 600);
        Ensure(b.cups[0].leftLife < 0.7f && b.cups[1].leftLife == 1, "Magnesium wastes away with the lamp off, zinc waits");
        b.closed = true;
    }

    /// <summary>A finger's drag from a tile to a board point, through the same events a touch sends.</summary>
    private static void Drag(SaltBench bench, RectTransform tile, Vector2 to) => Drag(bench.BoardRect, tile, to);
    private static void Drag(RectTransform board, RectTransform tile, Vector2 to)
    {
        Vector2 from = tile.TransformPoint(tile.rect.center), end = board.TransformPoint(to); // overlay canvas: world is screen
        var pointer = new PointerEventData(EventSystem.current) { pressPosition = from, position = from + Vector2.up * 20 };
        ExecuteEvents.Execute(tile.gameObject, pointer, ExecuteEvents.beginDragHandler);
        pointer.position = end;
        ExecuteEvents.Execute(tile.gameObject, pointer, ExecuteEvents.dragHandler);
        ExecuteEvents.Execute(tile.gameObject, pointer, ExecuteEvents.endDragHandler);
    }

    /// <summary>A tap where the part is drawn: whatever is really on top there gets it.</summary>
    private static void Tap(RectTransform part)
    {
        var pointer = new PointerEventData(EventSystem.current) { position = part.TransformPoint(part.rect.center) };
        var hits = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, hits);
        Ensure(hits.Count > 0, $"Something can be tapped at '{part.name}', {pointer.position} of {Screen.width}x{Screen.height}");
        ExecuteEvents.ExecuteHierarchy(hits[0].gameObject, pointer, ExecuteEvents.pointerClickHandler);
    }

    private static void Shot(string name) => ScreenCapture.CaptureScreenshot("Logs/connected-lab-" + name + ".png");

    /// <summary>Parts that are about the salt start after the character card and the first bomb.</summary>
    private static void Greeted()
    {
        if (!Save.Data.profileCompleted) Card().Confirm();
        Lab.products.sold = 1; Lab.products.saltOffered = true;
    }
    /// <summary>The same, up to the teacher's words about the salt.</summary>
    private static System.Collections.Generic.IEnumerable<float> Introduced()
    {
        Greeted(); Lab.products.saltOffered = false;
        foreach (var wait in Until("the teacher's offer", () => Game.Dialogue.IsOpen, 5)) yield return wait;
    }
    private static CharacterCreationUI Card()
    {
        var card = UnityEngine.Object.FindAnyObjectByType<CharacterCreationUI>(); Ensure(card.IsOpen, "A new game opens the character card");
        return card;
    }

    /// <summary>The next launch, without leaving Play mode.</summary>
    private static void Relaunch()
    {
        typeof(ConnectedLab).GetMethod("Reset", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic).Invoke(null, null);
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    private static UnityEngine.UI.Button CardButton(string label)
    {
        foreach (var button in UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None))
            if (button.GetComponentInChildren<TMPro.TMP_Text>()?.text == label && button.GetComponentInParent<LabWindow>() != null) return button;
        throw new Exception("No button " + label);
    }

    /// <summary>Who starts where: demo players keep their game, new players walk to the first bench on their own.</summary>
    private static System.Collections.Generic.IEnumerable<float> FreshStarts(string folder, string demoFile)
    {
        Save.Commit(); Relaunch(); yield return 1.5f;
        Ensure(ConnectedLab.Active, "A launch opens the lab");
        ConnectedLab.Leave(); yield return 1.5f;
        Relaunch(); yield return 1.5f;
        Ensure(ConnectedLab.Active, "A launch opens the lab even when the demo was played last");
        ConnectedLab.Leave(); yield return 1.5f;
        Ensure(!ConnectedLab.Active && Save.Data.chemCoins == 123, "The demo keeps its progress");
        string demoSaved = File.ReadAllText(demoFile);
        JournalHub.SkipContinue = false; JournalHub.Continue(); JournalHub.SkipContinue = true; yield return 0.5f;
        CardButton("ლაბორატორია").onClick.Invoke(); yield return 0.5f;
        CardButton("გადავიდეთ").onClick.Invoke(); yield return 1.5f;
        Ensure(ConnectedLab.Active && Mathf.Abs(JsonUtility.FromJson<GameSaveData>(File.ReadAllText(demoFile)).chemCoins - 123) < 1, "A new game keeps the demo save");

        // A brand-new player: no save of any kind.
        string fresh = Path.Combine(folder, "new-player");
        GameSaveManager.TestDirectory = fresh; Relaunch(); yield return 1.5f;
        Ensure(ConnectedLab.Active && Opening.Instance == null && Game.Personal.Inside && Card().IsOpen, "A new player starts in the lab with the character card");
        Ensure(!File.Exists(Path.Combine(fresh, "chem-lab.json")) && !GameSaveManager.HasDemo, "A new player gets no demo save");
        // The spawn itself is not walking, even when a frame runs before the first physics step.
        var simulation = Physics2D.simulationMode; Physics2D.simulationMode = SimulationMode2D.Script;
        try
        {
            Relaunch(); yield return 1.5f; Greeted();
            float apart = Vector2.Distance(Game.player.transform.position, Game.player.GetComponent<Rigidbody2D>().position);
            Physics2D.Simulate(0.02f); yield return 0.2f;
            Ensure(!Lab.walked, "Spawning does not count as walking (the transform was " + apart + " behind)");
            Debug.Log("CONNECTED_LAB spawn: transform was " + apart + " behind the body");
        }
        finally { Physics2D.simulationMode = simulation; }
        // The hint counts 2 s from the end of the scene load, whose length varies.
        for (float limit = Time.unscaledTime + 5; UnityEngine.Object.FindAnyObjectByType<GhostHand>() == null && Time.unscaledTime < limit;) yield return 0.1f;
        Ensure(UnityEngine.Object.FindAnyObjectByType<GhostHand>() != null, "The joystick is shown to a player who has not moved (walked=" + Lab.walked + ", window=" + LabUI.AnyOpen + ", controls=" + (TouchControls.Instance != null) + ")");
        foreach (var _ in Phone("first-start")) yield return 0.5f;
        // On foot, with the joystick: past the benches to the first one, then its button.
        foreach (var stop in new[] { SaltLabRoom.FilterBench + new Vector2(0, -1) })
        {
            float until = Time.unscaledTime + 8;
            while (Vector2.Distance(Feet, stop) > 0.35f)
            {
                Ensure(Time.unscaledTime < until, "The way to the first bench is open (stuck at " + Feet + ")");
                Stick(stop - Feet); yield return 0.02f;
            }
            Stick(Vector2.zero);
        }
        yield return 0.6f;
        Ensure(Lab.walked && UnityEngine.Object.FindAnyObjectByType<GhostHand>() == null, "The joystick hint leaves once the player walks");
        Ensure(TouchControls.Instance.Action != null, "The first bench offers its button");
        TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.6f;
        var bench = SaltBench.Current;
        Ensure(bench != null && bench.FilterView, "The button opens the first bench");
        Drag(bench, bench.Tile("paper"), SaltBench.FunnelAt); Drag(bench, bench.Tile("beaker"), SaltBench.StandAt); yield return 0.3f;
        bench.Help(); yield return 0.3f;
        Ensure(UnityEngine.Object.FindAnyObjectByType<GhostHand>() != null, "Help shows the next step at once");
        Drag(bench, bench.Tile("sample"), SaltBench.FunnelAt); yield return 0.5f;
        Relaunch(); yield return 1.5f; // the app was killed: nothing was closed or saved by hand
        Ensure(ConnectedLab.Active && Lab.paper && Lab.portions == 1 && Lab.walked && Lab.Imbalance() < 0.05f, "A killed first session resumes where it was");
        // The first choice of improvement, from the board.
        Lab.sawCrystals = true; SaltBench.OpenPlan(); yield return 0.5f;
        foreach (var _ in Phone("ideas")) yield return 0.5f;
        foreach (var button in UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None))
            if (button.GetComponentInParent<LabWindow>() != null && button.transform.parent.name == nameof(SaltLab.Idea.Fan)) button.onClick.Invoke();
        yield return 0.5f;
        Ensure(Lab.fanPinned && !Lab.planPinned && !Lab.FirstChoice, "The player's pick is pinned");
        Lab.PlaceDish(Lab.wide, 1); Lab.wide.mix.Add(new SaltMix(100, 30, 0)); Lab.supplied.Add(new SaltMix(100, 30, 0));
        bench = SaltBench.Open(false); yield return 0.5f;
        Drag(bench, bench.Tile("fan"), new Vector2(243, -110)); yield return 0.5f;
        Ensure(Lab.fan, "The fan stands on the second bench");
        foreach (var _ in Phone("fan")) yield return 0.5f;
        // First jar, shelf, first sale, then the tank; every step through what the player touches.
        Lab.jar = 65; Lab.supplied.salt += 65;
        yield return 0.2f; bench.Pack(); yield return 0.3f;
        Ensure(Lab.jars == 2 && Near(Lab.jar, 5) && !Opening.ShowCoins, "Loose salt fills whole jars");
        bench.Close(); yield return 0.5f; foreach (var _ in Phone("shelf-places")) yield return 0.5f;
        Spot(0).Use(); yield return 0.3f;
        Ensure(Lab.shelf == 1 && !Spot(1).Available(), "The shelf stands where the player put it");
        Spot(0).Use(); yield return 0.4f; foreach (var _ in Phone("shelf")) yield return 0.4f;
        CardButton("თაროს გადადგმა").onClick.Invoke(); yield return 0.4f;
        Spot(1).Use(); yield return 0.3f; Ensure(Lab.shelf == 2 && Lab.jars == 2, "The shelf moves with its jars");
        Spot(1).Use(); yield return 0.4f; CardButton("გავყიდი ყველას: +20").onClick.Invoke(); yield return 0.4f;
        Ensure(Save.Data.chemCoins == 20 && Lab.jars == 0 && Opening.ShowCoins, "The first sale pays once");
        SaltBench.OpenPlan(); yield return 0.4f; foreach (var _ in Phone("board-prices")) yield return 0.4f;
        LabUI.CloseTop(); yield return 0.3f;
        Save.Data.chemCoins = 80; SaltBench.OpenPlan(); yield return 0.4f; CardButton("ვიყიდი: 50 ქიმქოინი").onClick.Invoke(); yield return 0.4f;
        SaltBench.OpenPlan(); yield return 0.4f; CardButton("ვიყიდი: 30 ქიმქოინი").onClick.Invoke(); yield return 0.4f;
        Ensure(Save.Data.chemCoins == 0 && Lab.tankPinned && Lab.planPinned && Lab.fanPinned, "Coins buy the tank and the other idea");
        bench = SaltBench.Open(true); yield return 0.5f;
        Run(Lab, 20); Lab.TakeBeaker(); Lab.PourInto(Lab.wide); Lab.TakeDish(Lab.wide); yield return 0.2f;
        Drag(bench, bench.Tile("tank"), SaltBench.TankAt); yield return 0.2f; Drag(bench, bench.Tile("tube"), SaltBench.StandAt); yield return 0.2f;
        Lab.PlaceDish(Lab.narrow, 0);
        Drag(bench, bench.Tile("sample"), SaltBench.TankAt); yield return 0.6f;
        Ensure(Lab.tank && Lab.tube && Lab.held.water > 150 && Lab.Dripping, "One pour fills the tank and starts the line");
        foreach (var _ in Phone("tank")) yield return 0.4f;
        bench.Close(); yield return 0.4f;
        Relaunch(); yield return 1.5f;
        Ensure(Lab.tank && Lab.tube && Lab.fan && Lab.shelf == 2 && Lab.sold == 2 && Lab.held.water > 150 && Lab.Imbalance() < 0.05f, "The bought line survives a relaunch mid-run: " + Lab.Imbalance());
        foreach (var _ in Phone("room-tank")) yield return 0.4f;
        // Late evening, then sleep, with the line still running.
        Lab.dayTime = SaltLab.DaySeconds; SchoolCalendar.Refresh(); LabAtmosphere.Instance.Apply(true); yield return 0.3f;
        Ensure(LabAtmosphere.Night && Near(Lab.Hour, 22), "The clock waits at night");
        Game.Areas.Move(Bedroom.Area); var body = Game.player.GetComponent<Rigidbody2D>(); body.position = Game.Areas.World(Bedroom.Area, Bedroom.BedUse); yield return 0.6f;
        foreach (var _ in Phone("night")) yield return 0.4f;
        Ensure(TouchControls.Instance.Action != null, "The bed offers its button");
        TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.5f;
        CardButton("ჯერ არა").onClick.Invoke(); yield return 0.4f; Ensure(Lab.day == 1, "Staying up is fine");
        TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.5f;
        CardButton("ძილი").onClick.Invoke(); yield return 1.3f;
        foreach (var _ in Phone("asleep")) yield return 0.3f;
        yield return 1.7f;
        Ensure(Lab.day == 2 && Lab.dayTime < 5 && !LabAtmosphere.Night && !ScreenFade.Busy, "Morning comes after sleep");
        foreach (var _ in Phone("morning")) yield return 0.4f;
        float slept = Lab.narrow.mix.Crystals; Relaunch(); yield return 1.5f;
        Ensure(Lab.day == 2 && Near(Lab.narrow.mix.Crystals, slept), "The morning is saved once");
        Ensure(Lab.held.Empty && Lab.spill.Empty && Lab.narrow.mix.Crystals > 89 && Lab.narrow.Ready, "The line finishes on its own without spilling: " + Lab.narrow.mix.Crystals);
        foreach (var wait in LampSession()) yield return wait;
        GameSaveManager.TestDirectory = folder;
    }

    /// <summary>The bought lamp bench through what the player touches: too weak, no salt, lit, kept, and still lit after a relaunch.</summary>
    private static System.Collections.Generic.IEnumerable<float> LampSession()
    {
        Lab.Collect(Lab.narrow); Save.Data.chemCoins = 60;
        SaltBench.OpenPlan(); yield return 0.4f; foreach (var _ in Phone("board-lamp")) yield return 0.4f;
        CardButton("ვიყიდი: 60 ქიმქოინი").onClick.Invoke(); yield return 0.5f;
        Ensure(Lab.lampPinned && Save.Data.chemCoins == 0, "Coins buy the lamp bench");
        var body = Game.player.GetComponent<Rigidbody2D>(); body.position = Game.Personal.RoomOrigin + SaltLabRoom.LampAt + new Vector2(0, -1); yield return 0.6f;
        TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.5f;
        var bench = LampBench.Current; Ensure(bench != null, "The new bench opens from the room");
        bench.Help(); yield return 0.3f; foreach (var _ in Phone("lamp-empty")) yield return 0.3f;
        foreach (var ghost in UnityEngine.Object.FindObjectsByType<GhostHand>(FindObjectsSortMode.None)) UnityEngine.Object.Destroy(ghost.gameObject);
        for (int i = 0; i < 2; i++) { Drag(bench.BoardRect, bench.Tile("Zinc"), LampBench.Slot(i, false)); Drag(bench.BoardRect, bench.Tile("Copper"), LampBench.Slot(i, true)); Drag(bench.BoardRect, bench.Tile("water"), LampBench.CupAt(i)); }
        yield return 0.7f; Ensure(Near(Lab.battery.Volts, 1.4f, 0.01f) && bench.Headline == "1.4 ვოლტი", "Two cups move the needle: " + bench.Headline);
        foreach (var _ in Phone("lamp-weak")) yield return 0.3f;
        foreach (var id in new[] { "Zinc", "Copper", "water" }) bench.Tile(id).GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        Ensure(Lab.battery.Look(out _) == SaltBattery.State.NoSalt, "Taps finish the third cup");
        for (int i = 0; i < 6; i++) bench.Tile("salt").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        yield return 0.9f;
        Ensure(Lab.battery.Lit && Lab.battery.cups[0].mix.salt == 6 && Lab.battery.cups[2].mix.salt == 6 && Lab.Imbalance() < 0.05f, "The player's own salt lights the lamp");
        foreach (var _ in Phone("lamp-lit")) yield return 0.3f;
        bench.Designs(); yield return 0.5f; CardButton("შევინახავ").onClick.Invoke(); yield return 0.4f;
        // Another way to the same light, then back to the kept one.
        for (int i = 0; i < 3; i++) { Lab.battery.TakeStrip(i, false); Lab.battery.TakeStrip(i, true); }
        Lab.EmptyCup(2); bench.Drop("Magnesium", LampBench.Slot(0, false)); bench.Drop("Copper", LampBench.Slot(0, true)); bench.Drop("Magnesium", LampBench.Slot(1, false)); bench.Drop("Copper", LampBench.Slot(1, true));
        yield return 0.9f; Ensure(Lab.battery.Lit, "Two magnesium cups light it as well");
        foreach (var _ in Phone("lamp-other")) yield return 0.3f;
        bench.Designs(); yield return 0.5f; foreach (var _ in Phone("lamp-designs")) yield return 0.3f;
        CardButton("შევინახავ").onClick.Invoke(); yield return 0.4f; Ensure(Lab.battery.designs.Count == 2, "Two designs are kept");
        bench.Close(); yield return 0.4f;
        Lab.dayTime = SaltLab.DaySeconds; Save.Commit(); Relaunch(); yield return 1.5f;
        Ensure(Lab.battery.Lit && Lab.battery.designs.Count == 2 && Lab.battery.worked && Lab.Imbalance() < 0.05f, "The lamp and the designs survive a relaunch");
        body = Game.player.GetComponent<Rigidbody2D>(); body.position = Game.Personal.RoomOrigin + SaltLabRoom.LampAt + new Vector2(3, -0.6f); yield return 0.8f;
        foreach (var _ in Phone("room-lamp")) yield return 0.3f;
    }

    /// <summary>Talks to someone by their own button; taps through to the answers and gives one (null: hears it out).</summary>
    private static System.Collections.Generic.IEnumerable<float> Talk(string id, string answer, string shot = null)
    {
        Lab.asks = new SaltAsks { day = "-", since = Lab.grow.total }; // the day's random requests have their own check
        var npc = Game.Classmates.Find(n => n.Def.ID == id);
        Game.player.GetComponent<Rigidbody2D>().position = (Vector2)npc.transform.position + new Vector2(1, -0.6f); yield return 0.5f;
        Game.Interact(npc.GetComponentInChildren<InteractableStation>()); yield return 0.6f;
        Ensure(Game.Dialogue.IsOpen, id + " talks");
        for (int i = 0; i < 12 && Game.Dialogue.IsOpen && Game.Dialogue.Choices.Count == 0; i++) { Game.Dialogue.Advance(); yield return 0.05f; }
        // With something to give, a gift is offered first.
        if (System.Linq.Enumerable.FirstOrDefault(Game.Dialogue.Choices, c => c.GetComponentInChildren<TMPro.TMP_Text>().text == "საუბარი") is UnityEngine.UI.Button chat && answer != "საჩუქარი")
        {
            yield return 0.25f; chat.onClick.Invoke(); yield return 0.3f;
            for (int i = 0; i < 12 && Game.Dialogue.IsOpen && Game.Dialogue.Choices.Count == 0; i++) { Game.Dialogue.Advance(); yield return 0.05f; }
        }
        if (answer == null) { Ensure(!Game.Dialogue.IsOpen, id + " asks for nothing the lab cannot give"); yield break; }
        yield return 0.25f; // answers ignore a tap in their first moment
        if (shot != null) foreach (var _ in Phone(shot)) yield return 0.3f;
        foreach (var choice in Game.Dialogue.Choices) if (choice.GetComponentInChildren<TMPro.TMP_Text>().text.StartsWith(answer)) { choice.onClick.Invoke(); yield return 0.6f; yield break; }
        throw new Exception(id + " offers no " + answer);
    }

    /// <summary>Uses the prop at a point of a school room, standing there.</summary>
    private static System.Collections.Generic.IEnumerable<float> Use(string room, Vector2 at)
    {
        Game.player.GetComponent<Rigidbody2D>().position = Game.Areas.World(room, at); yield return 0.5f;
        Ensure(TouchControls.Instance.Action != null, "Something can be used at " + room + " " + at);
        TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.3f;
    }

    /// <summary>Out of the lab's door and back: gathering, three problems solved, the shop, an exhibit, and all of it after a relaunch.</summary>
    private static System.Collections.Generic.IEnumerable<float> SchoolSession()
    {
        Lab.jars = 5; Lab.packed = Lab.supplied.salt = 150; Save.Data.chemCoins = 0; yield return 1.1f;
        Ensure(Game.Personal.Travel(true), "The door needs no question"); yield return 1.2f;
        Ensure(!Game.Personal.Inside && Game.Areas.Current == "hallway" && Lab.school.visited && Game.Classmates.Count == 8 && !LabUI.AnyOpen, "The door leads to the hallway");
        foreach (var _ in Phone("hall-dark")) yield return 0.3f;
        foreach (var wait in Talk("nika", "ავაწყოთ", "nika")) yield return wait;
        Ensure(Lab.school.lampLit && Save.Data.chemCoins == 50, "The lab's battery lights the hallway"); yield return 0.6f;
        foreach (var _ in Phone("hall-lit")) yield return 0.3f;
        Ensure(Game.Areas.Travel("storage"), "Every room is open"); yield return 1.1f;
        foreach (var _ in Phone("storage")) yield return 0.3f;
        foreach (var wait in Use("storage", LabSchool.CratesAt)) yield return wait;
        Ensure(Lab.school.rocks == 3, "The crates hold rock salt");
        foreach (var wait in Talk("giorgi", "მოვაყრი")) yield return wait;
        Ensure(Lab.school.iceGone && Lab.jars == 3 && Save.Data.chemCoins == 95, "Salt melts the ice"); yield return 2.6f;
        foreach (var wait in Talk("ketevan", "ნაოჭიანი", "shop")) yield return wait;
        Ensure(Lab.school.pleated && Save.Data.chemCoins == 55, "Coins buy a filter"); Game.Dialogue.End(); yield return 0.5f;
        foreach (var _ in Phone("storage-dry")) yield return 0.3f;
        Game.Areas.Move("classroom"); yield return 0.3f;
        foreach (var wait in Talk("ana", null)) yield return wait;
        Game.Areas.Move("greenhouse"); yield return 0.3f;
        foreach (var wait in Use("greenhouse", LabSchool.BedsAt)) yield return wait;
        Ensure(Lab.school.flowers == 2, "Flowers are picked"); foreach (var _ in Phone("greenhouse")) yield return 0.3f;
        Game.Areas.Move("classroom"); yield return 0.3f;
        foreach (var wait in Talk("ana", "დავხატოთ")) yield return wait;
        Ensure(Lab.school.pictures == 1 && Lab.jars == 2 && Save.Data.chemCoins == 95, "Salt and flowers make a picture"); yield return 0.6f;
        foreach (var _ in Phone("picture")) yield return 0.3f;
        Game.Areas.Move("exhibition"); yield return 0.3f;
        foreach (var wait in Talk("luka", null)) yield return wait;
        for (int i = 0; i < 3; i++) foreach (var wait in Use("exhibition", LabSchool.Stands[i] + new Vector2(0, -0.6f))) yield return wait;
        Ensure(Lab.school.Shown == 3 && Lab.jars == 1 && Save.Data.chemCoins == 215 && Save.Data.rank == 3, "Three exhibits, each paid once: " + Lab.school.Shown);
        foreach (var _ in Phone("exhibition")) yield return 0.3f;
        float ran = Lab.dayTime; yield return 0.3f; Ensure(Lab.dayTime >= ran && Lab.Imbalance() < 0.05f, "The lab carries on meanwhile");
        Game.Areas.Travel("hallway"); yield return 1.1f; Ensure(Game.Areas.Travel("classroom"), "The first door leads home"); yield return 1.2f;
        Ensure(Game.Personal.Inside && !Game.Areas.InArea && !LabUI.AnyOpen, "The lab is where the player left it");
        foreach (var _ in Phone("home")) yield return 0.3f;
        var bench = SaltBench.Open(true); yield return 0.5f; foreach (var _ in Phone("rock-salt")) yield return 0.3f; bench.Close();
        Lab.school.warm = true; bench = SaltBench.Open(false); yield return 0.5f; foreach (var _ in Phone("warm")) yield return 0.3f; bench.Close();
        Save.Commit(); Relaunch(); yield return 1.5f;
        Ensure(Game.Personal.Inside && Lab.school.lampLit && Lab.school.iceGone && Lab.school.pictures == 1 && Lab.school.Shown == 3 && Lab.school.rocks == 3, "The school remembers");
        LabSchool.GoOut(Game); yield return 1f; foreach (var _ in Phone("hall-again")) yield return 0.3f;
    }

    /// <summary>What the player can use at one of the shelf's places.</summary>
    private static WorldInteractable Spot(int i)
    {
        foreach (var item in UnityEngine.Object.FindObjectsByType<WorldInteractable>(FindObjectsSortMode.None))
            if (Vector2.Distance((Vector2)item.transform.position - Game.Personal.RoomOrigin, SaltLabRoom.ShelfSpots[i] + new Vector2(0, -0.6f)) < 0.1f) return item;
        throw new Exception("No shelf place " + i);
    }

    private static Vector2 Feet => (Vector2)Game.player.transform.position - Game.Personal.RoomOrigin;
    private static readonly System.Reflection.PropertyInfo StickMove = typeof(TouchControls).GetProperty("Move");
    private static void Stick(Vector2 to) => StickMove.SetValue(StickMove.GetGetMethod().IsStatic ? null : TouchControls.Instance, TouchControls.Snap(to.magnitude > 1 ? to.normalized : to * 3));

    /// <summary>How many signs of this name are showing, in the close-up or the room.</summary>
    private static int Seen(string name)
    {
        int seen = 0;
        foreach (var image in UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Image>(FindObjectsSortMode.None)) if (image.name == name && image.enabled) seen++;
        foreach (var sprite in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None)) if (sprite.name == name && sprite.enabled) seen++;
        return seen;
    }

    /// <summary>The screen as a 19.5:9 phone with a notch shows it, one step after switching to that shape.</summary>
    private static System.Collections.Generic.IEnumerable<int> Phone(string name, int w = 1560)
    {
        const int h = 720;
        var camera = Camera.main; var canvas = LabUI.Root.GetComponent<Canvas>(); var scaler = canvas.GetComponent<UnityEngine.UI.CanvasScaler>();
        var handle = typeof(UnityEngine.UI.CanvasScaler).GetMethod("Handle", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        var target = new RenderTexture(w, h, 24);
        SafeInset.Simulated = new Rect(96, 20, w - 136, h - 20); SafeInset.SimulatedScreen = new Vector2(w, h);
        canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 0.5f;
        camera.targetTexture = target; camera.aspect = (float)w / h;
        handle.Invoke(scaler, null);
        try
        {
            yield return 0; yield return 0; yield return 0; // screens that fit themselves to the width need a moment
            camera.Render();
            var previous = RenderTexture.active; RenderTexture.active = target;
            var pixels = new Texture2D(w, h, TextureFormat.RGB24, false);
            pixels.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            RenderTexture.active = previous;
            File.WriteAllBytes("Logs/connected-lab-" + name + ".png", pixels.EncodeToPNG());
            UnityEngine.Object.Destroy(pixels);
        }
        finally
        {
            SafeInset.Simulated = null; camera.targetTexture = null; camera.ResetAspect();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; handle.Invoke(scaler, null);
            UnityEngine.Object.Destroy(target);
        }
    }

    private static IEnumerator Parts(string folder, bool labPart, bool school, bool rooms)
    {
        ConnectedLab.ForceDemo = false;
        Model();
        if (labPart) for (var lab = Steps(folder); lab.MoveNext();) yield return lab.Current;
        if (!school && !rooms) yield break;
        // A lab whose line and lamp have been built, in its own profile.
        GameSaveManager.TestDirectory = Path.Combine(folder, "school"); Relaunch(); yield return 1.5f; Greeted();
        Ensure(ConnectedLab.Active && !LabSchool.Open && !Lab.school.visited, "The school waits for the first jar");
        Lab.sawCrystals = Lab.walked = Lab.planPinned = Lab.tubeBuilt = Lab.tankPinned = Lab.tankBuilt = Lab.tank = Lab.tube = Lab.lampPinned = Lab.battery.worked = true;
        Lab.portions = 3; Lab.shelf = 1; Lab.sold = 1; Lab.PlacePaper(); Lab.PlaceDish(Lab.narrow, 0); Lab.PlaceDish(Lab.wide, 1);
        Lab.battery.designs.Add(new SaltDesign { name = "სქემა 1", metals = "ZCZCZC", volts = 2.1f });
        if (school) foreach (var wait in SchoolSession()) yield return wait;
        if (rooms) foreach (var wait in WingSession()) yield return wait;
        GameSaveManager.TestDirectory = folder;
    }

    private static UnityEngine.UI.Button Under(string parent)
    {
        foreach (var button in UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None))
            if (button.transform.parent.name == parent && button.GetComponentInParent<LabWindow>() != null) return button;
        throw new Exception("No button under " + parent);
    }

    /// <summary>Walks up to a point of the lab and presses the action button there.</summary>
    private static System.Collections.Generic.IEnumerable<float> Press(Vector2 at)
    {
        Game.player.GetComponent<Rigidbody2D>().position = Game.Personal.RoomOrigin + at; yield return 0.6f;
        Ensure(TouchControls.Instance.Action != null, "A button is offered at " + at + " (feet " + Feet + ", inside " + Game.Personal.Inside + ", window " + LabUI.AnyOpen + ", dialogue " + Game.Dialogue.IsOpen + ", focus " + (Focus.Current == null ? "none" : Focus.Current.transform.parent?.name) + ", time " + Time.timeScale + ", sold " + Lab.sold + ")");
        TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.5f;
    }

    /// <summary>Two rooms, their workshops and decoration, through what the player touches, and all of it after a relaunch.</summary>
    private static System.Collections.Generic.IEnumerable<float> WingSession()
    {
        Save.Commit(); Relaunch(); yield return 1.5f; // from the lab, wherever the part before ended
        Save.Data.chemCoins = 2000;
        Vector2 Stand() => (Vector2)Game.Personal.PlanStand - Game.Personal.RoomOrigin + new Vector2(0, -0.9f);
        foreach (var wait in Press(Stand())) yield return wait;
        foreach (var _ in Phone("rooms")) yield return 0.4f;
        Under("room0").onClick.Invoke(); yield return 0.6f;
        Ensure(Game.Personal.Level == 1 && Save.Data.chemCoins == 1880, "The second room is bought once");
        foreach (var _ in Phone("packer-place")) yield return 0.4f;
        foreach (var wait in Press(LabWing.PackerAt + new Vector2(0, -1))) yield return wait;
        Under("packer").onClick.Invoke(); yield return 0.6f;
        Ensure(Lab.wing.packer && Save.Data.chemCoins == 1760, "The packer is bought at its own place");
        // A dish dries behind a stopped packer; started, it takes the salt once and the heap rides over.
        Lab.jars = 0; Lab.fan = true; Lab.wing.stopped = true; var watched = UnityEngine.Object.FindAnyObjectByType<LabWing>();
        for (int i = 0; i < 6000 && !Lab.narrow.Ready && !Lab.wide.Ready; i++) Lab.Step(0.05f);
        int dry = (Lab.narrow.Ready ? 1 : 0) + (Lab.wide.Ready ? 1 : 0); yield return 0.3f;
        Ensure(dry > 0 && watched.OnBelt == 0, "A stopped packer leaves the dry salt in its dish");
        Lab.wing.stopped = false; yield return 0.7f;
        Ensure(watched.OnBelt == dry && !Lab.narrow.Ready && !Lab.wide.Ready, "Each dry dish rides to the packer once: " + watched.OnBelt + " of " + dry);
        foreach (var _ in Phone("packer-belt")) yield return 0.2f;
        Run(Lab, 500); yield return 0.3f;
        foreach (var _ in Phone("packer-running")) yield return 0.2f;
        foreach (var wait in Press(LabWing.PackerAt + new Vector2(0, -1))) yield return wait;
        Ensure(Lab.wing.boxed > 3 && Lab.spill.Empty, "The works pack jars"); foreach (var _ in Phone("works")) yield return 0.4f;
        int coins = Save.Data.chemCoins, box = Lab.wing.boxed; CardButton("გავყიდი ყუთს: +" + box * SaltWing.BoxPrice).onClick.Invoke(); yield return 0.3f;
        Ensure(Save.Data.chemCoins == coins + box * SaltWing.BoxPrice && Lab.wing.boxed == 0, "The box is sold");
        LabUI.CloseTop(); yield return 0.4f;
        LabHome.Open("rooms"); yield return 0.5f; Under("room1").onClick.Invoke(); yield return 0.6f;
        Ensure(Game.Personal.Level == 2, "The third room follows");
        foreach (var wait in Press(LabWing.Benches[1] + new Vector2(0, -0.8f))) yield return wait;
        foreach (var _ in Phone("workshops")) yield return 0.4f;
        Under("Crystal").onClick.Invoke(); yield return 0.5f;
        Lab.beakerPlace = SaltLab.Place.Hand; Lab.beaker = new SaltMix(100, 90, 0); Lab.supplied.Add(Lab.beaker);
        foreach (var wait in Press(LabWing.Benches[1] + new Vector2(0, -0.8f))) yield return wait;
        CardButton("ჩავასხამ").onClick.Invoke(); yield return 0.3f; Lab.wing.calm = Lab.wing.vat.Crystals; Run(Lab, 200); yield return 0.4f;
        foreach (var _ in Phone("crystal")) yield return 0.4f;
        CardButton("გამოვფენ").onClick.Invoke(); yield return 0.3f; Ensure(Lab.wing.kept > 50, "The crystal goes on show");
        LabUI.CloseTop(); yield return 0.4f; foreach (var _ in Phone("room-wing")) yield return 0.4f;
        // Decoration: bought once, moved, and the walls repainted with everything still standing.
        LabHome.Open("decor"); yield return 0.5f; foreach (var _ in Phone("decor")) yield return 0.4f;
        int price = System.Linq.Enumerable.First(PersonalLab.Catalog, c => c.ID == "aquarium").Price; coins = Save.Data.chemCoins; Under("aquarium").onClick.Invoke(); yield return 0.5f;
        var tank = Save.Data.labPlacements.Find(p => p.itemID == "aquarium");
        Ensure(Save.Data.chemCoins == coins - price && tank != null, "The aquarium is bought and stands"); int slot = tank.column;
        Under("aquarium").onClick.Invoke(); yield return 0.5f;
        Ensure(Save.Data.chemCoins == coins - price && Save.Data.labPlacements.Find(p => p.itemID == "aquarium").column != slot, "A second press moves it for free");
        foreach (string id in new[] { "ficus", "lamp", "rug", "plasma", "poster_table" }) { LabHome.Use(id); yield return 0.1f; }
        LabUI.CloseTop(); yield return 0.4f; LabHome.Open("colours"); yield return 0.5f; Under("wall:sage").onClick.Invoke(); yield return 0.5f; LabUI.CloseTop(); yield return 0.5f;
        Ensure(Save.Data.labWall == "sage" && Save.Data.labPlacements.Count >= 6 && LabHome.Offered, "The walls are repainted");
        Game.Personal.PhotoMode(); yield return 0.6f; foreach (var _ in Phone("whole-lab")) yield return 0.4f; Game.Personal.LeavePhotoMode();
        // The third workshop: today's order met by whatever circuit fits it.
        Lab.wing.Cut(Lab, false); Lab.discarded.Add(Lab.wing.vat.Take(1)); Lab.wing.calm = 0;
        foreach (var wait in Press(LabWing.Benches[1] + new Vector2(0, -0.8f))) yield return wait;
        CardButton("შეცვლა").onClick.Invoke(); yield return 0.5f; Under("Lantern").onClick.Invoke(); yield return 0.5f;
        Lab.lampPinned = true; Lab.wing.lanterns = 2; Lab.day = 5; Lab.wing.lanternDay = 0;
        Lab.Rebuild(new SaltDesign { metals = "ZCZCZC" }); foreach (var cup in Lab.battery.cups) { Lab.supplied.Add(new SaltMix(34 - cup.mix.water, 9, 0)); cup.mix.water = 34; cup.mix.salt += 9; }
        foreach (var wait in Press(LabWing.Benches[1] + new Vector2(0, -0.8f))) yield return wait;
        foreach (var _ in Phone("lantern")) yield return 0.4f;
        coins = Save.Data.chemCoins; CardButton("ფარანში ჩავდგამ: +" + SaltWing.LanternPay).onClick.Invoke(); yield return 0.3f;
        Ensure(Save.Data.chemCoins == coins + SaltWing.LanternPay && Lab.wing.lanterns == 3, "The lantern is sold"); LabUI.CloseTop(); yield return 0.4f;
        foreach (var _ in Phone("room-lanterns")) yield return 0.4f;
        coins = Save.Data.chemCoins; Lab.wing.boxed = 12;
        Game.Areas.Move(Bedroom.Area); foreach (var wait in Use(Bedroom.Area, Bedroom.BedUse)) yield return wait; yield return 0.3f;
        CardButton("ძილი").onClick.Invoke(); yield return 3.5f;
        Ensure(Save.Data.chemCoins == coins + 12 * SaltWing.BoxPrice, "The morning's box pays once: " + (Save.Data.chemCoins - coins));
        Ensure(Lab.Imbalance() < 0.05f, "The books hold in the new rooms: " + Lab.Imbalance());
        Relaunch(); yield return 1.5f;
        Ensure(Game.Personal.Level == 2 && Lab.wing.packer && Lab.wing.crafts[1] == SaltWing.Craft.Lantern && Lab.wing.kept > 50 && Save.Data.labPlacements.Count >= 6 && Save.Data.labWall == "sage", "The lab is still the player's after a relaunch");
    }

    private static IEnumerator Steps(string folder)
    {
        string demoFile = Path.Combine(folder, "chem-lab.json"), trialFile = Path.Combine(folder, ConnectedLab.Folder, "chem-lab.json");
        Ensure(!ConnectedLab.Active && Opening.Instance != null && Save.Data.chemCoins == 123, "Play starts in the demo profile");
        Ensure(Path.GetFullPath(Save.SavePath) == demoFile, "The demo keeps its own save path");

        ConnectedLab.Enter(); yield return 1.5f; Greeted();
        string demoSaved = File.ReadAllText(demoFile);
        Ensure(ConnectedLab.Active && Opening.Instance == null && Game.Personal.Inside, "The trial opens in the lab without the campaign");
        Ensure(Path.GetFullPath(Save.SavePath) == trialFile && Save.Data.chemCoins == 0, "The trial has its own fresh save");
        Ensure(Save.Data.reduceMotion && Save.Data.hairColor == 2, "Comfort settings and looks carry over");
        Ensure(!Opening.ShowBanner && !Opening.ShowCoins && !Opening.ShowJournal && !Lab.school.visited, "No goal, economy or errands");
        Game.OpenMenu(2);
        Ensure(!LabUI.AnyOpen, "Demo menus stay shut");

        Save.Data.chemCoins = 7; Save.Commit();
        ConnectedLab.Restart(); Ensure(CompletionCard.IsOpen, "The settings offer a fresh start, and ask first");
        ScreenCapture.CaptureScreenshot("Logs/connected-lab-door.png"); yield return null;
        LabUI.CloseTop(); yield return null;
        Ensure(ConnectedLab.Active && !CompletionCard.IsOpen, "Backing out of the card stays in the trial");
        Ensure(File.ReadAllText(demoFile) == demoSaved, "Playing the trial never writes the demo save");

        ConnectedLab.Leave(); yield return 1.5f;
        Ensure(!ConnectedLab.Active && Opening.Instance != null && Save.Data.chemCoins == 123 && Save.Data.openingBeat == Opening.Beats.Done, "The demo continues where it was");
        ConnectedLab.Enter(); yield return 1.5f;
        Greeted(); Ensure(Save.Data.chemCoins == 7, "The trial resumes");

        demoSaved = File.ReadAllText(demoFile);
        Save.StartOver(); yield return 1.5f; Greeted();
        Ensure(ConnectedLab.Active && Save.Data.chemCoins == 0 && Save.Data.reduceMotion, "Restart empties only the trial");
        Ensure(File.ReadAllText(demoFile) == demoSaved, "Restart leaves the demo save alone");

        Save.Data.reduceMotion = false; // the motion must run too
        // One session through the close-ups: miss, build, filter, carry, crystallize, pin the tube, use it.
        Shot("room"); yield return null;
        var bench = SaltBench.Open(true); yield return null;
        bench.Drop("paper", new Vector2(450, -150));
        Ensure(!Lab.paper && bench.Headline != "", "A missed placement says so and moves nothing");
        Drag(bench, bench.Tile("paper"), SaltBench.FunnelAt + new Vector2(40, 20)); Drag(bench, bench.Tile("beaker"), SaltBench.StandAt); yield return null;
        Drag(bench, bench.Tile("sample"), SaltBench.FunnelAt);
        Ensure(Lab.paper && Lab.beakerPlace == SaltLab.Place.Stand && Lab.portions == 1, "Parts snap to their places");
        yield return null; yield return null; foreach (var _ in Phone("filter")) yield return null;
        // Leaving mid-process: the room carries on, and a reload keeps every gram.
        bench.Close(); yield return null;
        Save.Commit(); Save.Load();
        Ensure(Lab.portions == 1 && Lab.beaker.water > 5 && Lab.Imbalance() < 0.05f, "A reload mid-drip keeps the apparatus");
        Run(Lab, 20);
        bench = SaltBench.Open(true); yield return null;
        Tap(bench.BeakerRect);
        Ensure(SaltBench.Current == null && Lab.beakerPlace == SaltLab.Place.Hand && Near(Lab.beaker.salt, 30), "A full beaker leaves in the player's hands");
        yield return null; Shot("carry"); yield return null;
        bench = SaltBench.Open(false); yield return null;
        bench.Drop("narrow", SaltBench.Spots[0]); bench.Drop("wide", SaltBench.Spots[1]); bench.Drop("beaker", SaltBench.Spots[1]);
        Ensure(Near(Lab.wide.mix.salt, 30, 0.2f) && Lab.beaker.Empty, "The filtrate lands in the chosen dish");
        Run(Lab, 25); yield return null; foreach (var _ in Phone("crystals")) yield return null;
        Ensure(Near(Lab.wide.filled, 100, 1), "The dish remembers how full it was");
        bench.Close(); Run(Lab, 60); yield return null;
        Ensure(Seen("მზადაა") == 0 && Seen("ნიშანი") == 1, "Across the room the dry dish is marked ready");
        foreach (var _ in Phone("room-ready")) yield return null;
        SaltBench.OpenPlan(); yield return null; foreach (var _ in Phone("plan")) yield return null;
        LabUI.CloseTop(); Lab.Pin(SaltLab.Idea.Tube, ref Save.Data.chemCoins); yield return null;
        bench = SaltBench.Open(true); yield return null;
        bench.Drop("tube", SaltBench.StandAt); bench.Drop("sample", SaltBench.FunnelAt);
        Ensure(Lab.tube, "The pinned drawing gives a tube");
        yield return null; yield return null; foreach (var _ in Phone("tube")) yield return null;
        bench.Close(); Run(Lab, 20); yield return null; yield return null; Shot("room-tube"); yield return null;
        Ensure(Lab.narrow.mix.salt > 29 && Lab.Imbalance() < 0.05f, "The tube filled the lower dish");
        // A spill must not look like a result: its own sign and colour, here and across the room.
        Lab.TakeTube(); Lab.TakePaper(); Lab.TakeBeaker();
        bench = SaltBench.Open(true); yield return null;
        bench.Drop("sample", SaltBench.FunnelAt); yield return 1.5f;
        Ensure(Lab.spill.sand > 5 && Seen("დაღვრილია") == 1 && Seen("მზადაა") == 0, "A spill shows the warning, never the ready sign");
        yield return 1.5f; yield return 1.5f;
        Ensure(bench.Headline == "დაიღვრა", "The spill stays named after the funnel is empty: " + bench.Headline);
        foreach (var _ in Phone("spill")) yield return null;
        bench.Close(); yield return null; foreach (var _ in Phone("room-spill")) yield return null;
        Ensure(Lab.Wipe() && Lab.Imbalance() < 0.05f, "The spill wipes up");
        Save.StartOver(); yield return 1.5f;
        Ensure(!Lab.paper && Lab.portions == 0 && Lab.supplied.Empty, "Restart clears the apparatus");

        foreach (var wait in FreshStarts(folder, demoFile)) yield return wait;

        // Data goes back where it was loaded from, even if the folder switches before the last save.
        GameSaveManager.TestDirectory = Path.Combine(folder, "elsewhere");
        Save.Commit();
        Ensure(!Directory.Exists(GameSaveManager.TestDirectory), "A late save stays in its own folder");
        GameSaveManager.TestDirectory = folder;
    }

    private static void Observe(string message, string stack, LogType type)
    {
        if (type == LogType.Exception || type == LogType.Error) error ??= message + "\n" + stack;
    }

    private static void Tick()
    {
        double now = EditorApplication.timeSinceStartup;
        if (!EditorApplication.isPlaying || now < next) return;
        next = double.MaxValue;
        try
        {
            Ensure(error == null, "Runtime error: " + error);
            if (!steps.MoveNext()) Finish("PASS");
            next = now + (steps.Current is float wait ? wait : 0.5); // by default long enough for a window's fade; scene reloads ask for more
        }
        catch (Exception e) { Note("exception: " + e); Finish("FAIL " + e.Message); }
    }

    private static bool running;
    /// <summary>A check that was stopped halfway once left its folder behind, and the owner then played in it instead of in the real save.</summary>
    private static void Leftover() { if (GameSaveManager.TestDirectory is string dir && Path.GetFullPath(dir).StartsWith(Path.GetFullPath("Logs/connected-lab-qa"))) GameSaveManager.TestDirectory = null; }
    [InitializeOnLoadMethod]
    private static void Guard() => EditorApplication.playModeStateChanged += change => { if (change == PlayModeStateChange.ExitingEditMode && !running) Leftover(); if (change == PlayModeStateChange.EnteredEditMode && running) Finish("FAIL stopped by hand"); };

    private static void Finish(string result)
    {
        running = false;
        Application.logMessageReceived -= Observe;
        EditorApplication.update -= Tick;
        File.WriteAllText(Result, result);
        if (result == "PASS") Debug.Log("CONNECTED_LAB_CHECKS_PASSED"); else Debug.LogError(result);
        EditorSettings.enterPlayModeOptions = previousOptions;
        GameSaveManager.TestDirectory = previousDirectory;
        GameSaveManager.DevOverride = null;
        ConnectedLab.ForceDemo = ConnectedLab.StartInLab = ConnectedLab.OldStart = false;
        JournalHub.SkipContinue = false;
        EditorApplication.isPlaying = false;
    }
}
