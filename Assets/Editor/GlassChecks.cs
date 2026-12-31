using System;
using System.Collections.Generic;
using System.IO;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using Mishap = ChemistryGame.GlassTable.Mishap;
using Piece = ChemistryGame.GlassTable.Piece;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Stuff = ChemistryGame.GlassTable.Stuff;

/// <summary>Phase 9.1: the plain table. Its rules, that its guide leads out of any mess, and all three recipes and their failures played with a finger.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check glass table")]
    public static void RunGlass() => Run(folder => Record("glass", GlassRoute(folder), folder));
    /// <summary>Only the rules, without Play mode.</summary>
    public static string GlassRulesOnly() { trace = new System.Text.StringBuilder(); try { GlassRules(); return "PASS\n" + trace; } catch (Exception e) { return "FAIL " + e.Message + "\n" + trace; } }

    // ------------------------------------------------------------ rules

    private static void Pass(GlassTable t, float seconds) { for (float s = 0; s < seconds; s += 0.05f) t.Step(0.05f); }
    private static bool Heard(GlassTable t, Mishap what) { bool heard = t.News.Exists(n => n.what == what); t.News.Clear(); return heard; }

    /// <summary>Does what the guide says, as a careful player would, until the recipe is taken. Returns the seconds of the table's own time.</summary>
    private static float Obey(GlassTable t, Recipe recipe, out string last, float limit = 400)
    {
        t.recipe = recipe; int before = t.made[(int)recipe]; float time = 0; last = "";
        while (time < limit)
        {
            var tip = GlassGuide.Next(t); last = tip.Words;
            switch (tip.Act)
            {
                case GlassGuide.Act.Put: if (!(tip.From >= 0 ? t.Move(tip.Piece, tip.From, tip.To) : t.Put(tip.Piece, tip.To))) return -1; break;
                case GlassGuide.Act.Pour: if (!t.Pour(tip.Stuff, tip.To, GlassTable.Rate(tip.Stuff) * 0.05f)) return -1; break;
                case GlassGuide.Act.Decant: if (!t.Decant(tip.From, tip.To, 0.7f)) return -1; break;
                case GlassGuide.Act.Join: if (!t.Tube(tip.To)) return -1; break;
                case GlassGuide.Act.Flame: t.places[tip.To].flame = t.places[tip.To].flame > 0.5f && recipe == Recipe.Crystals ? 0.3f : 0.55f; break;
                case GlassGuide.Act.Take: t.Take(tip.To); break;
                case GlassGuide.Act.Empty: t.Empty(tip.To); break;
                case GlassGuide.Act.Clear: if (!t.Store(tip.Piece, tip.To)) return -1; break;
            }
            if (t.made[(int)recipe] > before) return time; t.Step(0.05f); time += 0.05f;
        }
        return -1;
    }

    private static void GlassRules()
    {
        foreach (var recipe in new[] { Recipe.PureWater, Recipe.Crystals, Recipe.Gas })
        {
            var t = new GlassTable(); float time = Obey(t, recipe, out string last); Note($"rules: {recipe} by the guide in {time:0} s of table time, mishaps {t.News.Count}");
            Ensure(time > 0 && time < 90, recipe + " by the guide: " + time + " at " + last); Ensure(t.News.Count == 0, recipe + " by the guide has no mishap: " + (t.News.Count > 0 ? t.News[0].what.ToString() : ""));
        }
        // Slow drying makes big crystals, fast drying small ones.
        GlassTable Pan(float flame, float water = 50, float salt = 9) { var pan = new GlassTable(); pan.Put(Piece.Dish, 2); pan.Put(Piece.Burner, 2); pan.places[2].mix = new GlassMix(water, salt); pan.places[2].flame = flame; return pan; }
        var slow = Pan(0.3f); Pass(slow, 90); Ensure(slow.Ready(2) == Recipe.Crystals && slow.BigOnes(2), "Slow drying: big crystals"); var fast = Pan(0.55f); Pass(fast, 60); Ensure(fast.Ready(2) == Recipe.Crystals && !fast.BigOnes(2) && !Heard(fast, Mishap.Pop), "Faster: small crystals");
        var hot = Pan(1); Pass(hot, 40); Ensure(Heard(hot, Mishap.Pop) && hot.places[2].mix.salt < 9 && hot.places[2].mix.salt > 1, "Too hot at the end: they jump, some stay");
        // The funnel: too fast and the sand goes over; slowly it stays on the paper.
        var funnel = new GlassTable(); funnel.Put(Piece.Beaker, 1); funnel.Put(Piece.Filter, 1); for (int i = 0; i < 100; i++) { funnel.Pour(Stuff.Brine, 1, 0.7f); funnel.Step(0.05f); } Pass(funnel, 10); Ensure(Heard(funnel, Mishap.SandThrough) && funnel.Sandy(1), "Poured without a stop, sand gets through");
        var calm = new GlassTable(); calm.Put(Piece.Beaker, 1); calm.Put(Piece.Filter, 1); for (int i = 0; i < 2; i++) { calm.Pour(Stuff.Brine, 1, 25); Pass(calm, 6); } Ensure(calm.News.Count == 0 && !calm.Sandy(1) && calm.places[1].caught > 5.5f && Mathf.Abs(calm.places[1].mix.salt - 10) < 0.1f, "In portions: the sand stays, the salt goes through");
        // Distilling: without a cooler the window mists, without a cup it drips, too hot it boils over.
        GlassTable Still(float flame, bool cooler, bool cup) { var s = new GlassTable(); s.Put(Piece.Flask, 1); s.Put(Piece.Burner, 1); s.places[1].mix = new GlassMix(80, 16, 9); s.places[1].flame = flame; if (cooler) { s.Put(Piece.Cooler, 2); s.Tube(1); } if (cup) { s.Put(Piece.Beaker, 3); s.Tube(2); } return s; }
        var open = Still(0.6f, false, false); Pass(open, 20); Ensure(open.fog > 0.2f, "Steam on the window"); var drip = Still(0.6f, true, false); Pass(drip, 20); Ensure(Heard(drip, Mishap.Drip) && drip.places[2].stain > 0, "It drips on the table");
        var wild = Still(1, true, true); Pass(wild, 20); Ensure(Heard(wild, Mishap.BoilOver) && !wild.Pure(3) && wild.places[1].flame == 0, "It boils over into the cup"); var still = Still(0.6f, true, true); Pass(still, 60); Ensure(still.Ready(3) == Recipe.PureWater && still.places[1].mix.salt == 16 && still.places[3].mix.salt == 0, "Pure water; all the salt stays behind");
        // Gas: a stream of vinegar foams over, portions do not, and without a tube the jar stays empty.
        GlassTable Fizz(float seconds, bool tube) { var f = new GlassTable(); f.Put(Piece.Flask, 1); f.Put(Piece.Jar, 2); if (tube) f.Tube(1); f.Pour(Stuff.Chalk, 1, 20); for (float s = 0; s < seconds; s += 0.05f) { f.Pour(Stuff.Vinegar, 1, 0.25f); f.Step(0.05f); } return f; }
        Ensure(Heard(Fizz(8, true), Mishap.FoamOver), "Too much vinegar: foam"); var part = Fizz(1, true); Pass(part, 10); Ensure(part.News.Count == 0 && part.places[2].gas > 15, "A portion: gas in the jar"); var loose = Fizz(1, false); Pass(loose, 10); Ensure(loose.places[2].gas == 0, "No tube, no gas in the jar");
        // Water is never lost on the way, and a vessel with something in it is not put away.
        var move = new GlassTable(); move.Put(Piece.Beaker, 0); move.Pour(Stuff.Tap, 0, 30); Ensure(!move.Store(Piece.Beaker, 0) && move.Move(Piece.Beaker, 0, 4) && move.places[4].mix.water == 30 && move.places[0].Bare, "A full beaker moves, and is not stored"); Ensure(!move.Fits(Piece.Burner, 4) && move.Fits(Piece.Filter, 4), "A filter fits over a beaker, a burner under it does not");
        // From any mess the guide leads to every recipe.
        int longest = 0; var random = new System.Random(91);
        for (int seed = 0; seed < 300; seed++)
        {
            var t = new GlassTable();
            for (int k = 0; k < 24; k++)
            {
                int a = random.Next(5), b = random.Next(5); var piece = (Piece)random.Next(1, 8);
                switch (random.Next(6)) { case 0: case 1: t.Put(piece, a); break; case 2: t.Pour((Stuff)random.Next(4), a, random.Next(5, 60)); break; case 3: t.Decant(a, b, 40); break; case 4: t.Tube(random.Next(4)); break; default: if (t.places[a].burner) t.places[a].flame = (float)random.NextDouble(); Pass(t, 4); break; }
            }
            foreach (var recipe in new[] { Recipe.PureWater, Recipe.Crystals, Recipe.Gas })
            {
                string mess = ""; foreach (var p in t.places) mess += p.vessel + (p.burner ? "+burner" : "") + (p.filter ? "+filter" : "") + $"({p.mix.water:0},{p.mix.salt:0},{p.mix.sand:0},{p.mix.acid:0},{p.mix.chalk:0}) ";
                float time = Obey(t, recipe, out string last); Ensure(time >= 0, $"Mess {seed}, {recipe}: stuck at '{last}' with {mess}"); longest = Mathf.Max(longest, (int)time);
            }
        }
        Note("rules: 300 messes led to all three recipes, at most " + longest + " s");
    }

    // ------------------------------------------------------------ with a finger

    private static GlassBench Plates => GlassBench.Current;
    private static GlassTable Plain => Save.Data.glass;
    private static Vector2 Middle(RectTransform part) => part.TransformPoint(part.rect.center);

    /// <summary>Picks up whatever is really on top there, carries it over a part, holds it while asked, and lets go.</summary>
    private static IEnumerable<float> Carry(Vector2 from, RectTransform to, Func<bool> hold = null, float limit = 12)
    {
        var pointer = new PointerEventData(EventSystem.current) { position = from, pressPosition = from }; var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(pointer, hits); Ensure(hits.Count > 0, "Something to pick up");
        var hand = ExecuteEvents.GetEventHandler<IBeginDragHandler>(hits[0].gameObject); Ensure(hand != null && hand.GetComponent<GlassHand>() != null, "A hand can take " + hits[0].gameObject.name); pointer.pointerPressRaycast = hits[0];
        ExecuteEvents.Execute(hand, pointer, ExecuteEvents.beginDragHandler); yield return 0.05f; pointer.position = Middle(to); ExecuteEvents.Execute(hand, pointer, ExecuteEvents.dragHandler); yield return 0.05f;
        float start = Time.time; while (hold != null && hold() && Time.time - start < limit) yield return 0.02f; ExecuteEvents.Execute(hand, pointer, ExecuteEvents.endDragHandler); yield return 0.05f;
    }
    /// <summary>A slider just put on the table can be touched once it has been drawn; two seconds is plenty.</summary>
    private static IEnumerable<float> Drawn(int at)
    {
        int looks = 0; float from = Time.time; while (Time.time - from < 2) { var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = Middle(Plates.Slider(at)) }, hits); if (hits.Count > 0 && hits[0].gameObject == Plates.Slider(at).gameObject) break; looks++; yield return 0.02f; }
        if (looks > 0) Note("  slider " + at + " could be touched after " + looks + " more looks");
    }
    private static void Flame(int at, float to)
    {
        var slider = Plates.Slider(at); var pointer = new PointerEventData(EventSystem.current) { position = slider.TransformPoint(new Vector3(-84 + 168 * to, 0)) }; var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(pointer, hits);
        Ensure(hits.Count > 0 && hits[0].gameObject == slider.gameObject, "The flame's slider is on top, not " + (hits.Count > 0 ? hits[0].gameObject.name + " in " + hits[0].gameObject.transform.parent.name : "nothing") + " at " + pointer.position + " of " + Screen.width + "x" + Screen.height + ", tile " + at + " burner " + Plain.places[at].burner + " card " + CompletionCard.IsOpen); pointer.pointerPressRaycast = hits[0]; ExecuteEvents.Execute(slider.gameObject, pointer, ExecuteEvents.pointerDownHandler); Ensure(Mathf.Abs(Plain.places[at].flame - to) < 0.03f, "The flame is set");
    }

    /// <summary>Plays the chosen recipe by the guide through the real screen. A picture is taken the first time each asked-for moment comes.</summary>
    private static IEnumerable<float> Play(Recipe recipe, float flame, string name, Func<bool> moment)
    {
        int before = Plain.made[(int)recipe]; float from = Time.time; bool shot = false; int moves = 0; string said = "";
        while (Plain.made[(int)recipe] == before)
        {
            Ensure(Time.time - from < 150, $"{recipe} is done in time: {GlassGuide.Next(Plain).Words}");
            if (!shot && moment()) { shot = true; foreach (var _ in Phone("glass-" + name)) yield return 0.05f; bool fits = false; foreach (var _ in Phone("glass-" + name + "-16x9", 1280)) { fits = SinkShown(); yield return 0.05f; } Ensure(fits, "The sink is within the tray at 16:9"); }
            var tip = GlassGuide.Next(Plain); if (tip.Words != said) { said = tip.Words; Note("  " + said); } if (tip.Act != GlassGuide.Act.Wait) moves++;
            switch (tip.Act)
            {
                case GlassGuide.Act.Put: foreach (var w in Carry(Middle(tip.From >= 0 ? Plates.Pad(tip.Piece, tip.From) : Plates.Tile(tip.Piece.ToString())), Plates.Spot(tip.To))) yield return w; break;
                case GlassGuide.Act.Pour: foreach (var w in Carry(Middle(Plates.Tile(tip.Stuff.ToString())), Plates.Spot(tip.To), () => GlassGuide.Next(Plain) is var now && now.Act == GlassGuide.Act.Pour && now.Stuff == tip.Stuff)) yield return w; break;
                case GlassGuide.Act.Decant: foreach (var w in Carry(Middle(Plates.Pad(Plain.places[tip.From].vessel, tip.From)), Plates.Spot(tip.To), () => GlassGuide.Next(Plain).Act == GlassGuide.Act.Decant)) yield return w; break;
                case GlassGuide.Act.Join: Tap((RectTransform)Plates.JoinButton(tip.To).transform); break;
                case GlassGuide.Act.Flame: foreach (var w in Drawn(tip.To)) yield return w; Flame(tip.To, recipe == Recipe.Crystals && Plain.places[tip.To].flame > 0.5f ? 0.3f : flame); break;
                case GlassGuide.Act.Take: yield return 0.3f; Tap((RectTransform)Plates.TakeButton(tip.To).transform); if (recipe == Recipe.Gas) { yield return 1.5f; foreach (var _ in Phone("glass-candle")) yield return 0.05f; foreach (var w in Until("the candle test", () => Plain.made[(int)recipe] > before, 6)) yield return w; } break;
                case GlassGuide.Act.Empty: foreach (var w in Carry(Middle(Plates.Pad(Plain.places[tip.To].vessel, tip.To)), Plates.Sink)) yield return w; break;
                case GlassGuide.Act.Clear: foreach (var w in Carry(Middle(Plates.Pad(tip.Piece, tip.To)), Plates.Tile(tip.Piece.ToString()))) yield return w; break;
            }
            yield return 0.1f;
        }
        Ensure(shot, "The moment of " + name + " came"); yield return 0.6f; Ensure(CompletionCard.IsOpen == (before == 0), "The first one is explained once"); if (before == 0) { foreach (var _ in Phone("glass-done-" + name)) yield return 0.05f; CardButton("გასაგებია").onClick.Invoke(); yield return 0.4f; }
        Note($"{recipe}: {Time.time - from:0} s, {moves} moves");
    }
    private static bool SinkShown() { var a = new Vector3[4]; var b = new Vector3[4]; Plates.Sink.GetWorldCorners(a); ((RectTransform)Plates.Sink.parent.parent).GetWorldCorners(b); return a[2].x <= b[2].x + 0.001f; }
    private static void Tidy() { Save.Data.glass = new GlassTable { seen = true, made = Plain.made, recipe = Plain.recipe }; }
    private static IEnumerable<float> Oops(string words, string name, float limit)
    {
        foreach (var w in Until(words, () => Plates.Headline.Contains(words), limit)) yield return w; yield return 0.2f; foreach (var _ in Phone("glass-" + name)) yield return 0.05f; Note("failure: " + Plates.Headline);
    }

    private static IEnumerable<float> GlassRoute(string folder)
    {
        ConnectedLab.StartInLab = false; Start("glass table"); GlassRules();
        GameSaveManager.TestDirectory = Path.Combine(folder, "glass"); SaltLabRoom.ClockShift = 0; Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => UnityEngine.Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Card().Confirm();
        foreach (var wait in Until("the first choice", () => WorkshopRoom.Inside && LabUI.AnyOpen, 8)) yield return wait; Named(WorkshopRoom.Name(Workshop.Kind.Dish)).onClick.Invoke(); yield return 0.6f;
        DevTests.Open(); yield return 0.4f; Named(DevTests.All[0].Name).onClick.Invoke(); yield return 2.2f; Ensure(ConnectedLab.Testing && Game.Areas.Current == GlassRoom.Area && !LabUI.AnyOpen, "The test room"); foreach (var _ in Phone("glass-room")) yield return 0.1f;

        TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.6f; Ensure(Plates != null, "The table opens"); foreach (var _ in Phone("glass-book")) yield return 0.1f; Named(GlassGuide.Name(Recipe.PureWater)).onClick.Invoke(); yield return 0.5f; foreach (var _ in Phone("glass-empty")) yield return 0.1f;
        foreach (var w in Play(Recipe.PureWater, 0.6f, "water", () => Plain.Find(Piece.Beaker) >= 0 && Plain.places[Plain.Find(Piece.Beaker)].mix.water > 12)) yield return w;
        // The lens on what stayed in the flask.
        int flask = Plain.Find(Piece.Flask); Flame(flask, 0); Tap(Plates.Pad(Piece.Flask, flask)); yield return 0.4f; foreach (var _ in Phone("glass-lens")) yield return 0.05f; Tidy();
        Plain.recipe = Recipe.Crystals; yield return 0.5f; foreach (var w in Play(Recipe.Crystals, 0.55f, "crystals", () => Plain.Find(Piece.Dish) >= 0 && Plain.places[Plain.Find(Piece.Dish)].mix.Solid > 3)) yield return w; Tidy();
        Plain.recipe = Recipe.Gas; yield return 0.5f; foreach (var w in Play(Recipe.Gas, 0, "gas", () => Plain.Find(Piece.Jar) >= 0 && Plain.places[Plain.Find(Piece.Jar)].gas > 30)) yield return w; Tidy(); yield return 0.3f;

        // One funny failure each, made by hand.
        Plain.Put(Piece.Flask, 1); Plain.Put(Piece.Burner, 1); Plain.Put(Piece.Cooler, 2); Plain.Put(Piece.Beaker, 3); Plain.Tube(1); Plain.Tube(2); Plain.Pour(Stuff.Brine, 1, 80); yield return 0.2f; foreach (var w in Drawn(1)) yield return w; Flame(1, 1); foreach (var w in Oops("კოლბა გადმოვიდა", "boilover", 15)) yield return w;
        // The stain is wiped away with a finger.
        yield return 1; var stain = new PointerEventData(EventSystem.current); var pad = Array.Find(Plates.GetComponentsInChildren<RectTransform>(), r => r.name == "ლაქის გაწმენდა"); Ensure(pad != null && Plain.places[1].stain > 0.5f, "A stain to wipe"); for (int i = 0; i < 20; i++) ExecuteEvents.Execute(pad.gameObject, stain, ExecuteEvents.dragHandler); Ensure(Plain.places[1].stain == 0, "It is wiped"); Tidy(); yield return 0.3f;
        Plain.Put(Piece.Dish, 2); Plain.Put(Piece.Burner, 2); Plain.places[2].mix = new GlassMix(14, 9); yield return 0.2f; foreach (var w in Drawn(2)) yield return w; Flame(2, 1); foreach (var w in Oops("კრისტალები ახტა", "pop", 15)) yield return w; Tidy(); yield return 0.3f;
        Plain.Put(Piece.Beaker, 1); Plain.Put(Piece.Filter, 1); yield return 0.2f; foreach (var w in Carry(Middle(Plates.Tile("Brine")), Plates.Spot(1), () => !Plates.Headline.Contains("გადაივსო"), 8)) yield return w; foreach (var w in Oops("ფილტრი გადაივსო", "sand", 3)) yield return w; Tidy(); yield return 0.3f;
        Plain.Put(Piece.Flask, 1); Plain.Put(Piece.Jar, 2); Plain.Tube(1); Plain.Pour(Stuff.Chalk, 1, 25); yield return 0.2f; foreach (var w in Carry(Middle(Plates.Tile("Vinegar")), Plates.Spot(1), () => !Plates.Headline.Contains("ვულკანი"), 10)) yield return w; foreach (var w in Oops("ვულკანი", "foam", 3)) yield return w;
        LabUI.CloseTop(); yield return 0.5f; Ensure(Plates == null, "The table closes"); foreach (var _ in Phone("glass-room-after")) yield return 0.1f;
        // What stands on the table is still there after a relaunch.
        Save.Commit(); Save.Reload(); yield return 2; Ensure(Plain.places[1].vessel == Piece.Flask && Plain.places[2].vessel == Piece.Jar && Plain.tubes[1] && Plain.made[1] == 1 && Plain.made[2] == 1 && Plain.made[3] == 1, "The table is saved"); DevTests.Leave(); yield return 1.5f; Note("done");
    }
}
