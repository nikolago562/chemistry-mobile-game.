using System;
using System.Collections.Generic;
using System.IO;
using ChemistryGame;
using UnityEditor;
using UnityEngine;

/// <summary>
/// HANDOFF Phases 2.1 and 2.2: closes the game at four natural stops and records what it says when it opens again. The state,
/// what glows and the morning's result must come back, and what is done must not. What a player remembers needs a player.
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

    private static bool NewsShown => GameObject.Find("ღამის შედეგი") != null;

    private static void Portion() { Lab.PlacePaper(); Lab.PlaceBeaker(); Ensure(Lab.PourSample(), "A portion is poured"); Run(Lab, 25); Lab.TakeBeaker(); Ensure(Lab.BeakerClear, "The water is clear"); }

    private static IEnumerable<float> StopAndResume(string folder)
    {
        GameSaveManager.TestDirectory = Path.Combine(folder, "resume"); Relaunch(); yield return 1.5f; Greeted(); yield return 0.5f;
        Start("stop and resume"); Lab.walked = true;
        // 1. The first pour is drying.
        Portion(); Lab.PlaceDish(Lab.wide, 1); Ensure(Lab.PourInto(Lab.wide), "The first transfer"); yield return 0.5f;
        foreach (var wait in Stop("poured")) yield return wait;
        Ensure(Lead == SaltLead.Spot.Crystals, "The drying dish glows: " + Lead);

        // 2. A first plan is chosen, Nika's lamp has arrived and salt water for it is in the player's hands.
        for (int i = 0; i < 60 && !Lab.sawCrystals; i++) Run(Lab, 1);
        Ensure(Lab.Pin(SaltLab.Idea.Fan, ref Save.Data.chemCoins), "The fan is chosen"); Portion(); yield return 1f;
        Ensure(Lab.Lent, "Nika's lamp is lent");
        foreach (var wait in Stop("lamp")) yield return wait;
        Ensure(Lead == SaltLead.Spot.Lamp, "The lamp glows again: " + Lead);
        Lab.battery.worked = true; Save.Commit(); Relaunch(); yield return 1.5f; Ensure(Lead != SaltLead.Spot.Lamp, "What is done does not come back");

        // 3. At school with a light made and the first bed watered, while the salt water waits at home.
        for (int i = 0; i < 120 && !Lab.wide.Ready; i++) Run(Lab, 1);
        Ensure(Lab.Collect(Lab.wide) && Lab.Pack() == 1, "The first jar"); Lab.shelf = 2;
        LabSchool.GoOut(Game); yield return 1f;
        foreach (int cup in Lab.school.Cups()) if (Lab.school.Fill(cup, Lab, out int pay)) { Save.Data.chemCoins += pay; break; }
        Game.Areas.Move(SchoolAreas.Courtyard); yield return 1.2f;
        foreach (var wait in UseYard("the gate", LabGarden.GateAt)) yield return wait; foreach (var wait in UseYard("tile 2", LabGarden.CellAt(2))) yield return wait;
        for (float t = 0; t < 12 && !Lab.school.garden.Full(0); t += 0.2f) yield return 0.2f;
        Ensure(Lab.school.garden.Full(0) && Lab.school.lights == 1, "A light and a watered bed");
        foreach (var wait in Stop("school")) yield return wait;
        Note("reopened in " + (Game.Personal.Inside ? "the lab" : Game.Areas.Current));

        // 4. A night with a dish filled before bed, then closed in the morning.
        Ensure(Lab.PourInto(Lab.wide), "The dish is filled for the night"); Lab.dayTime = SaltLab.DaySeconds;
        Game.Areas.Move(Bedroom.Area); Game.player.GetComponent<Rigidbody2D>().position = Game.Areas.World(Bedroom.Area, Bedroom.BedUse); yield return 0.6f;
        TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.5f;
        CardButton("ძილი").onClick.Invoke(); yield return 1.3f; Cues("asleep"); yield return 2f;
        Ensure(Lab.day == 2 && Lab.wide.Ready, "The night dried the dish"); SaltBench bench;
        Ensure(NewsShown && Lead == SaltLead.Spot.Crystals, "Morning: the night's salt glows: " + Lead);
        foreach (var wait in Stop("morning")) yield return wait;
        Ensure(NewsShown && Lab.nightSalt == 30, "The morning's result survives a relaunch");
        bench = SaltBench.Open(false); yield return 0.4f; bench.Close(); yield return 0.4f; Ensure(!NewsShown, "Looking at the dishes puts the result away");
    }
}
