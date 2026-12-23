using System;
using System.Collections.Generic;
using System.IO;
using ChemistryGame;
using UnityEditor;
using UnityEngine;

/// <summary>
/// HANDOFF Phases 2.1 and 2.2: closes the game at four natural stops and records what it says when it opens again. The state,
/// the pinned plan and the morning's result must come back, and a finished plan must not. What a player remembers needs a player.
/// </summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Record stop and resume")]
    public static void RunResume() => Run(folder => Record("resume", StopAndResume(folder), folder));

    /// <summary>Every text on screen or in the camera's view, and everything that glows as the next thing to do.</summary>
    private static void Cues(string when)
    {
        var seen = new List<string>(); var glows = new List<string>();
        foreach (var text in UnityEngine.Object.FindObjectsByType<TMPro.TMP_Text>(FindObjectsSortMode.None))
        {
            var canvas = text.canvas; float alpha = text.alpha;
            foreach (var group in text.GetComponentsInParent<CanvasGroup>()) alpha *= group.alpha;
            if (!text.isActiveAndEnabled || string.IsNullOrWhiteSpace(text.text) || alpha < 0.1f || canvas == null || !canvas.enabled) continue;
            var at = Camera.main.WorldToViewportPoint(text.transform.position);
            if (canvas.renderMode == RenderMode.WorldSpace && (at.x < 0 || at.x > 1 || at.y < 0 || at.y > 1)) continue;
            seen.Add(text.text.Replace("\n", " / "));
        }
        foreach (var focus in UnityEngine.Object.FindObjectsByType<Focus>(FindObjectsSortMode.None))
            if (focus.isActiveAndEnabled && focus.IsObjective && focus.ShownKind != Glow.Hidden && Game.Personal.Inside)
            {
                var station = focus.GetComponentInParent<WorldInteractable>();
                Vector2 at = focus.Spot - (Vector2)Game.Personal.RoomOrigin;
                if (at.magnitude < 20) glows.Add((station != null ? station.PromptText() : focus.name) + " " + at.ToString("0.0"));
            }
        seen.Sort(StringComparer.Ordinal); glows.Sort(StringComparer.Ordinal);
        Note(when + ": next step " + Lab.Next + "\n         texts: " + string.Join(" | ", seen) + "\n         glows: " + (glows.Count > 0 ? string.Join(" | ", glows) : "nothing"));
    }

    /// <summary>Leaves as the phone does (a save on pause), opens again and compares the same project.</summary>
    private static IEnumerable<float> Stop(string name)
    {
        Cues(name + ", leaving"); Save.Commit();
        int day = Lab.day, jars = Lab.jars, lights = Lab.school.lights, coins = Save.Data.chemCoins; float time = Lab.dayTime;
        string bed = JsonUtility.ToJson(Lab.school.garden), carried = JsonUtility.ToJson(Lab.beaker); var place = Lab.beakerPlace; bool lit = Lab.battery.Lit;
        Relaunch(); yield return 2.5f;
        Ensure(Lab.day == day && Lab.jars == jars && Lab.school.lights == lights && Save.Data.chemCoins == coins && Lab.dayTime >= time && Lab.dayTime < time + 10
            && JsonUtility.ToJson(Lab.school.garden) == bed && JsonUtility.ToJson(Lab.beaker) == carried && Lab.beakerPlace == place && Lab.battery.Lit == lit && Lab.Imbalance() < 0.05f, "The project comes back as it was left: " + name);
        Cues(name + ", back"); foreach (var _ in Phone("resume-" + name)) yield return 0.3f;
    }

    private static string PlanText => GameObject.Find("ჩემი გეგმა")?.GetComponentInChildren<TMPro.TMP_Text>().text ?? "";
    private static bool NewsShown => GameObject.Find("ღამის შედეგი") != null;

    /// <summary>Through the note itself: open it, press the plan.</summary>
    private static IEnumerable<float> PinPlan(SaltPlan.Kind kind)
    {
        yield return 0.3f; GameObject.Find("ჩემი გეგმა").GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.5f;
        foreach (var _ in Phone("plan-" + kind)) yield return 0.3f;
        GameObject.Find("გეგმა " + kind).GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.5f;
        Ensure(Lab.plan.kind == kind && PlanText.Contains(Lab.plan.Next(Lab).text), "The note shows the plan's next step: " + PlanText);
    }

    /// <summary>The rules alone: every plan leads through its steps, follows the lab and ends.</summary>
    private static void PlanRules()
    {
        Ensure(JsonUtility.FromJson<SaltLab>("{}").plan.kind == SaltPlan.Kind.None && SaltPlan.Offers(new SaltLab()).Count == 0, "Old saves and beginners have no plan");
        var lab = new SaltLab { sawCrystals = true, fanPinned = true, day = 3 }; var school = lab.school; int coins = 0;
        Ensure(SaltPlan.Offers(lab).Count == 1, "Before school only the lamp is offered"); school.visited = true; Ensure(SaltPlan.Offers(lab).Count == 4, "Then the school's three as well");
        var light = new SaltPlan(); light.Pin(SaltPlan.Kind.Light, lab); Ensure(light.Next(lab).school, "The next light is at school");
        foreach (int cup in school.Cups()) if (school.Fill(cup, lab, out coins)) break;
        Ensure(!light.Next(lab).school && !light.Done(lab, "hallway"), "Paint needs a night");
        var late = new SaltPlan(); late.Pin(SaltPlan.Kind.Light, lab); lab.Sleep();
        Ensure(light.Next(lab).school && !light.Done(lab, "") && light.Done(lab, "hallway") && late.Done(lab, "hallway"), "Seeing the painted light ends the plan, even one pinned after making it");
        late.Pin(SaltPlan.Kind.Light, lab); Ensure(!late.Done(lab, "hallway") && late.Next(lab).school, "The next plan is one more light");
        var picture = new SaltPlan(); picture.Pin(SaltPlan.Kind.Picture, lab); Ensure(!picture.Next(lab).school, "A picture starts with a jar");
        lab.jars = 1; string flowers = picture.Next(lab).text; school.Pick(lab); Ensure(picture.Next(lab).school && picture.Next(lab).text != flowers, "Then flowers, then Ana");
        school.Paint(lab); Ensure(picture.Done(lab, ""), "The picture ends it"); picture.Pin(SaltPlan.Kind.Picture, lab); Ensure(!picture.Done(lab, "") && !picture.Next(lab).school, "The next one waits for tomorrow");
        var garden = new SaltPlan(); garden.Pin(SaltPlan.Kind.Garden, lab); school.garden.day = lab.day; Ensure(garden.Next(lab).school, "Water first");
        for (int night = 0; night < 2; night++) { school.garden.wet = 1; Ensure(!garden.Next(lab).school, "Then a night"); lab.Sleep(); Ensure(garden.Next(lab).school && !garden.Done(lab, ""), "Then a look"); school.garden.Morning(lab.day); }
        Ensure(garden.Done(lab, "") && !SaltPlan.Offers(lab).Exists(p => p.kind == SaltPlan.Kind.Garden), "Flowers end it");
    }

    private static void Portion() { Lab.PlacePaper(); Lab.PlaceBeaker(); Ensure(Lab.PourSample(), "A portion is poured"); Run(Lab, 25); Lab.TakeBeaker(); Ensure(Lab.BeakerClear, "The water is clear"); }

    private static IEnumerable<float> StopAndResume(string folder)
    {
        GameSaveManager.TestDirectory = Path.Combine(folder, "resume"); Relaunch(); yield return 1.5f; Greeted(); yield return 0.5f;
        Start("stop and resume"); PlanRules(); Lab.walked = true;
        // 1. The first pour is drying.
        Portion(); Lab.PlaceDish(Lab.wide, 1); Ensure(Lab.PourInto(Lab.wide), "The first transfer"); yield return 0.5f;
        foreach (var wait in Stop("poured")) yield return wait;
        Ensure(PlanText == "", "No plan is asked of a player the teacher still leads");

        // 2. A first plan is chosen, Nika's lamp has arrived and salt water for it is in the player's hands.
        for (int i = 0; i < 60 && !Lab.sawCrystals; i++) Run(Lab, 1);
        Ensure(Lab.Pin(SaltLab.Idea.Fan, ref Save.Data.chemCoins), "The fan is chosen"); Portion(); yield return 1f;
        Ensure(Lab.Lent, "Nika's lamp is lent");
        foreach (var wait in PinPlan(SaltPlan.Kind.Lamp)) yield return wait; string left = PlanText;
        foreach (var wait in Stop("lamp")) yield return wait;
        Ensure(left != "" && PlanText == left, "The lamp plan comes back in the same words: " + PlanText);
        Lab.battery.worked = true; Save.Commit(); Relaunch(); yield return 1.5f; Ensure(Lab.plan.kind == SaltPlan.Kind.None, "A plan that is done does not come back");

        // 3. At school with a light made and the first bed watered, while the salt water waits at home.
        for (int i = 0; i < 120 && !Lab.wide.Ready; i++) Run(Lab, 1);
        Ensure(Lab.Collect(Lab.wide) && Lab.Pack() == 1, "The first jar"); Lab.shelf = 2;
        LabSchool.GoOut(Game); yield return 1f;
        foreach (int cup in Lab.school.Cups()) if (Lab.school.Fill(cup, Lab, out int pay)) { Save.Data.chemCoins += pay; break; }
        Game.Areas.Move(SchoolAreas.Courtyard); yield return 1.2f;
        foreach (var wait in UseYard("the gate", LabGarden.GateAt)) yield return wait; foreach (var wait in UseYard("tile 2", LabGarden.CellAt(2))) yield return wait;
        for (float t = 0; t < 12 && !Lab.school.garden.Full(0); t += 0.2f) yield return 0.2f;
        Ensure(Lab.school.garden.Full(0) && Lab.school.lights == 1, "A light and a watered bed");
        foreach (var wait in PinPlan(SaltPlan.Kind.Garden)) yield return wait; left = PlanText;
        foreach (var wait in Stop("school")) yield return wait;
        Ensure(PlanText == left && !PlanNote.Out, "The garden plan comes home with the player");
        Note("reopened in " + (Game.Personal.Inside ? "the lab" : Game.Areas.Current));

        // 4. A night with a dish filled before bed, then closed in the morning.
        Ensure(Lab.PourInto(Lab.wide), "The dish is filled for the night"); Lab.dayTime = SaltLab.DaySeconds;
        Game.player.GetComponent<Rigidbody2D>().position = Game.Personal.RoomOrigin + SaltLabRoom.SofaAt + new Vector2(0, -0.9f); yield return 0.6f;
        TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.5f;
        CardButton("ძილი").onClick.Invoke(); yield return 1.3f; Cues("asleep"); yield return 2f;
        Ensure(Lab.day == 2 && Lab.wide.Ready, "The night dried the dish"); SaltBench bench;
        Ensure(NewsShown && PlanNote.Out && PlanText != left, "Morning: the night's salt, and the garden has grown");
        foreach (var wait in Stop("morning")) yield return wait;
        Ensure(NewsShown && PlanNote.Out && Lab.nightSalt == 30, "The morning's result survives a relaunch");
        bench = SaltBench.Open(false); yield return 0.4f; bench.Close(); yield return 0.4f; Ensure(!NewsShown, "Looking at the dishes puts the result away");
    }
}
