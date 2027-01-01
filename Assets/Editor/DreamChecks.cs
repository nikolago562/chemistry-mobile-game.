using System;
using System.Collections.Generic;
using System.Linq;
using ChemistryGame;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using Recipe = ChemistryGame.GlassTable.Recipe;

/// <summary>Phase 9.6: the day's light and clock, going to bed, the night's sale, and the sixteen dreams.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check day, night and morning")]
    public static void RunNight() => Run(folder => Record("night", NightRoute(folder), folder));
    [MenuItem("Chemistry Lab/Check all dreams")]
    public static void RunDreams() => Run(folder => Record("dreams", DreamRoute(folder), folder));
    public static string DreamRulesOnly() { trace = new System.Text.StringBuilder(); try { DreamRules(); return "PASS\n" + trace; } catch (Exception e) { return "FAIL " + e.Message + "\n" + trace; } }

    private static (string, int) Sum(Dream d) { string atoms = ""; int charge = 0; foreach (var m in d.Motes) { var (a, c) = Dream.Made(m.Kind); atoms += a; charge += c; } return (string.Concat(atoms.OrderBy(c => c)), charge); }

    private static void DreamRules()
    {
        for (var one = Recipe.Crystals; one <= GlassTable.Last; one++)
        {
            Ensure(Dream.Words(one) != "" && Dream.Buyer(one) != "", one + " has its words");
            for (int seed = 0; seed < 12; seed++) foreach (bool touched in new[] { false, true })
            {
                var d = new Dream(one, seed); var random = new System.Random(seed); var before = Sum(d); Ensure(d.Pieces.Count >= 6 && d.Part == 0, one + " begins asleep"); float last = 0;
                foreach (var m in d.Motes) Ensure(Mathf.Abs(m.At.x) < Dream.Half.x + 60 && Mathf.Abs(m.At.y) < Dream.Half.y + 40, one + ": " + m.Kind + " starts inside: " + m.At);
                for (float t = 0; !d.Done; t += 0.03f) { d.Step(0.03f); Ensure(d.Age < Dream.Longest, one + " ends by itself: " + d.Part); Ensure(d.Part >= last, "It only goes on"); last = d.Part; if (touched && random.Next(8) == 0) { var sleeper = d.Pieces.Find(p => !p.Gone); if (sleeper != null) Ensure(d.Touch(sleeper.Motes[0].At) != null, "A sleeper can be touched"); } Ensure(Sum(d) == before, $"{one}: nothing appears or is lost: {before} {Sum(d)}"); }
                foreach (var p in d.Pieces) foreach (var m in p.Motes) Ensure(Mathf.Abs(m.At.x) < Dream.Half.x + 20 && Mathf.Abs(m.At.y) < Dream.Half.y + 20, one + ": " + m.Kind + " ends inside: " + m.At);
                if (seed == 0) Note($"{one}: {d.Pieces.Count} sleepers, {(touched ? "touched" : "alone")} {d.Age:0.0} s");
            }
        }
        // What lies under the pillow, and what the first dream gives.
        var lab = new GlassLab(); lab.Settle(); Ensure(lab.Pillow == Recipe.None && !lab.AnyToday, "Nothing made, nothing to dream of"); var made = lab.stands[0].table.made; made[2] = made[3] = 1; Ensure(lab.AnyToday && lab.Pillow == Recipe.PureWater || lab.Pillow == Recipe.Gas, "Something of today"); var first = lab.Pillow; int points = lab.points[(int)first];
        Ensure(lab.Dreamed(first) && !lab.Dreamed(first) && lab.points[(int)first] == points + 1 && lab.Dreams == 1 && lab.Pillow != first, "The first dream teaches once, then another is new"); Ensure(!lab.Dreamed(Recipe.None), "No dream, no lesson"); lab.stock[3] = 2; lab.ToBox(Recipe.Gas); int pay = lab.BoxPay; Ensure(lab.Sleep() == pay && !lab.AnyToday && lab.Pillow == Recipe.None, "A new day begins empty"); made[3]++; Ensure(lab.Today(Recipe.Gas) == 1 && lab.Pillow == Recipe.Gas, "And fills again");
        var again = JsonUtility.FromJson<GlassLab>(JsonUtility.ToJson(lab)); again.Settle(); Ensure(again.Dreams == 1 && again.Today(Recipe.Gas) == 1, "Saved"); var old = JsonUtility.FromJson<GlassLab>("{}"); old.dawn = null; old.dreamt = null; old.Settle(); Ensure(old.Dreams == 0 && old.Pillow == Recipe.None, "A save without dreams");
    }

    private static DreamScreen Dreamer => DreamScreen.Current;
    private static void Poke(Vector2 at) { var e = new PointerEventData(EventSystem.current) { position = RectTransformUtility.WorldToScreenPoint(null, Dreamer.Board.TransformPoint(at)) }; var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(e, hits); Ensure(hits.Count > 0, "The dream can be touched"); e.pointerPressRaycast = hits[0]; ExecuteEvents.ExecuteHierarchy(hits[0].gameObject, e, ExecuteEvents.pointerDownHandler); }
    private static IEnumerable<float> Arise() { foreach (var w in Until("the morning's card", () => !ScreenFade.Busy && LabUI.AnyOpen && Dreamer == null, 8)) yield return w; yield return 0.3f; }

    /// <summary>Whatever is dreamt is left at once; ends at the morning's card.</summary>
    private static IEnumerable<float> Arise2() { foreach (var w in Until("a dream or the morning", () => Dreamer != null || !ScreenFade.Busy && LabUI.AnyOpen, 8)) yield return w; if (Dreamer != null) { foreach (var w in Until("it is seen", () => !ScreenFade.Busy, 4)) yield return w; Dreamer.Leave.onClick.Invoke(); } foreach (var w in Arise()) yield return w; }

    private static IEnumerable<float> NightRoute(string folder)
    {
        DreamRules(); foreach (var w in Known(folder, "night")) yield return w; Ensure(DayClock.Current != null, "A clock on the screen"); yield return 0.4f; SetHour(8.2f); Compact.dawn = new int[GlassTable.Recipes]; Compact.sold[2] = 3; Compact.wait = 9999;
        foreach (var (hour, name) in new[] { (8.5f, "morning"), (13f, "noon"), (17.5f, "golden"), (19f, "dusk"), (20.3f, "late"), (21.3f, "night") }) { SetHour(hour); yield return 0.4f; Ensure(DayClock.Current.Words.Contains(Mathf.FloorToInt(hour) + ":"), "The clock says " + hour + ": " + DayClock.Current.Words); foreach (var _ in Phone("day-" + name)) yield return 0.05f; }
        foreach (var _ in Phone("day-night-16x9", 1280)) yield return 0.05f; float evening = LabAtmosphere.Evening; SetHour(18); Ensure(LabAtmosphere.Evening > 0.2f && LabAtmosphere.Evening < evening, "The evening comes slowly");
        // No one new after dark, and the way leads to the box, then to bed.
        SetHour(21.3f); Compact.wait = 0; Compact.guest = 0; Compact.jobWait = 0; Array.Clear(Compact.jobs, 0, 3); if (GlassRoom.Instance.Guest != null) UnityEngine.Object.Destroy(GlassRoom.Instance.Guest.gameObject); yield return 1.2f; Ensure(Compact.guest == 0 && GlassRoom.Instance.Guest == null && Compact.jobs.All(j => j == 0), "Nobody comes at night"); for (int i = 1; i < 8; i++) Compact.stock[i] = 2; yield return 1; Ensure(Pointer.Instance.At == SaltLead.Spot.Goods, "First the box: " + Pointer.Instance.At); Compact.ToBox(Recipe.PureWater); Compact.ToBox(Recipe.PureWater); Compact.ToBox(Recipe.Blue); yield return 1; Ensure(Pointer.Instance.At == SaltLead.Spot.Sofa, "Then to bed: " + Pointer.Instance.At);
        // A dish set up for the night, and asleep at the table: by the bench's own clock.
        Tidy(); Plain.recipe = Recipe.None; Plain.Put(GlassTable.Piece.Dish, 2); Plain.places[2].mix = new GlassMix(40, 9); GlassBench.Open(0); yield return 0.8f; foreach (var w in Both("night-bench")) yield return w; Tap((RectTransform)Plates.GetComponentInChildren<DayClock>().transform); yield return 0.5f; Ensure(BedWindow.Chosen != Recipe.None, "Something lies under the pillow"); foreach (var w in Both("night-pillow")) yield return w;
        Named(GlassGuide.Name(Recipe.PureWater)).onClick.Invoke(); yield return 0.4f; Ensure(BedWindow.Chosen == Recipe.PureWater, "Chosen"); int coins = Save.Data.chemCoins, pay = Compact.BoxPay, day = Lab.day, points = Compact.points[2]; PressText("ძილი"); foreach (var w in Until("a dream", () => Dreamer != null && !ScreenFade.Busy, 6)) yield return w;
        Ensure(Save.Data.chemCoins == coins + pay && Lab.day == day + 1 && Compact.dreamt[2] && Compact.points[2] == points + 1 && Plates == null && Bedroom.Inside, "The night is in the save before the dream"); yield return 1.2f; foreach (var w in Both("dream-hint")) yield return w;
        int woken = Dreamer.Dream.Woken; for (int i = 0; i < 20 && Dreamer != null && !Dreamer.Dream.Done; i++) { var next = Dreamer.Dream.Pieces.Find(p => !p.Gone); if (next != null) Poke(next.Motes[0].At); yield return 0.25f; } Ensure(Dreamer.Dream.Touched >= 6, "Fingers wake them: " + Dreamer.Dream.Touched); foreach (var w in Until("its end", () => Dreamer.Dream.Done, 6)) yield return w; yield return 0.5f; Ensure(Dreamer.Words == Dream.Words(Recipe.PureWater), "Its line"); foreach (var _ in Phone("dream-end")) yield return 0.05f;
        foreach (var w in Arise()) yield return w; Ensure(BedWindow.Last.Ready == 1 && BedWindow.Last.First, "The dish is ready"); foreach (var w in Both("night-morning")) yield return w; PressText("ავდგეთ!"); yield return 0.6f; Ensure(!LabUI.AnyOpen && !LabAtmosphere.Night, "Up"); foreach (var _ in Phone("night-bedroom-day")) yield return 0.05f;
        // A quiet night, and a dream left early; then one seen again.
        SetHour(21.3f); yield return 0.5f; foreach (var w in Both("night-bedroom")) yield return w; DayClock.Current.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.5f; foreach (var _ in Phone("night-pillow-empty")) yield return 0.05f; PressText("ძილი"); foreach (var w in Until("a memory", () => Dreamer != null && !ScreenFade.Busy, 6)) yield return w; yield return 0.5f; Dreamer.Leave.onClick.Invoke(); foreach (var w in Arise()) yield return w; Ensure(Lab.day == day + 2 && BedWindow.Last.Coins == 0, "A quiet night"); foreach (var _ in Phone("night-morning-quiet")) yield return 0.05f; LabUI.CloseTop(); yield return 0.5f;
        Plain.made[3]++; UnityEngine.Object.FindAnyObjectByType<SaltLabRoom>().Bed(); yield return 0.5f; PressText("ძილი"); foreach (var w in Until("the second dream", () => Dreamer != null && !ScreenFade.Busy, 6)) yield return w; yield return 0.5f; Dreamer.Leave.onClick.Invoke(); foreach (var w in Arise()) yield return w; LabUI.CloseTop(); yield return 0.5f; Ensure(Compact.Dreams == 2, "Left early still counts"); DayClock.Current.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.5f; day = Lab.day; Named(BedWindow.SeenName(Recipe.PureWater)).onClick.Invoke(); foreach (var w in Until("it again", () => Dreamer != null && !ScreenFade.Busy, 6)) yield return w; LabUI.CloseTop(); foreach (var w in Until("back", () => Dreamer == null, 6)) yield return w; yield return 0.6f; foreach (var w in Until("light again", () => !ScreenFade.Busy, 4)) yield return w; yield return 0.3f; Ensure(Lab.day == day && !LabUI.AnyOpen, "No night passed");
        Save.Commit(); Save.Reload(); yield return 2.5f; Ensure(Compact.Dreams == 2 && Lab.day == day && DayClock.Current != null, "All of it is saved"); Game.StartCoroutine(ScreenFade.To(1)); yield return 0.2f; Ensure(ScreenFade.Busy, "Getting dark"); Save.Reload(); yield return 2.5f; Ensure(!ScreenFade.Busy, "A reload in the middle of a fade leaves nobody waiting"); Note("done");
    }

    private static IEnumerable<float> DreamRoute(string folder)
    {
        foreach (var w in Known(folder, "dreams")) yield return w; Time.timeScale = 1;
        for (var one = Recipe.Crystals; one <= GlassTable.Last; one++)
        {
            string name = one.ToString().ToLowerInvariant(); var screen = DreamScreen.Open(one, 3); yield return 0.6f; foreach (var _ in Phone("dream-" + name + "-1")) yield return 0.05f; foreach (var w in Until(name + " is half over", () => Dreamer.Dream.Part > 0.45f, 14)) { var next = Dreamer.Dream.Pieces.Find(p => !p.Gone); if (next != null) Dreamer.Dream.Touch(next.Motes[0].At); yield return w; }
            foreach (var _ in Phone("dream-" + name + "-2")) yield return 0.05f; foreach (var w in Until(name + " ends", () => Dreamer.Dream.Done, 14)) { var next = Dreamer.Dream.Pieces.Find(p => !p.Gone); if (next != null) Dreamer.Dream.Touch(next.Motes[0].At); yield return w; } yield return 0.5f; foreach (var _ in Phone("dream-" + name + "-3", one == Recipe.Crystals ? 1280 : 1560)) yield return 0.05f; screen.Window.Close(); yield return 0.3f;
        }
        Note("done");
    }
}
