using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;

/// <summary>HANDOFF Rework 4: the courtyard's channels, a walked visit while a dish dries, growth the next day, a relaunch and the way home.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check courtyard garden")]
    public static void RunGarden() => Run(folder => Record("garden", GardenVisit(folder), folder));

    /// <summary>Quarter turns that water a bed with the fewest open ends and taps, found by turning everything.</summary>
    private static int[] Solve(SaltGarden garden, int bed)
    {
        var keep = (int[])garden.turns.Clone(); int[] best = null; int least = int.MaxValue;
        for (int n = 0; n < 4096; n++)
        {
            int taps = 0;
            for (int i = 0; i < 6; i++) { int t = n >> i * 2 & 3; garden.turns[i] = (keep[i] + t) & 3; taps += t; }
            if ((garden.Trace() & 1 << bed) != 0 && garden.leakCount * 100 + taps < least) { least = garden.leakCount * 100 + taps; best = Enumerable.Range(0, 6).Select(i => n >> i * 2 & 3).ToArray(); }
        }
        keep.CopyTo(garden.turns, 0);
        Ensure(best != null && least < 100, "Arrangement " + garden.plan + " waters bed " + bed + " without a leak");
        return best;
    }

    private static IEnumerable<float> GardenVisit(string folder)
    {
        var school = new SaltSchool(); var trial = school.garden; trial.Morning(1);
        for (int day = 1; day < 9; day++)
        {
            Ensure(trial.Trace() == 0 && trial.full == 0, "An arrangement starts with every bed dry");
            for (int bed = 0; bed < 3; bed++)
            {
                var taps = Solve(trial, bed); if (trial.Full(bed)) continue; for (int i = 0; i < 6; i++) for (int t = 0; t < taps[i]; t++) trial.Turn(i);
                trial.open = true; for (int i = 0; i < 400 && !trial.Full(bed); i++) trial.Step(0.02f);
                Ensure(trial.Full(bed) && trial.Wet(bed), "Bed " + bed + " fills");
            }
            Ensure(trial.Done && !trial.open, "The gate closes when every bed is full");
            int plan = trial.plan, grown = trial.stage[0]; trial.Rearrange(); Ensure(trial.plan != plan && trial.wet == 7 && trial.full == 0, "Another arrangement keeps the day's watering");
            Ensure(trial.Morning(day + 1) == (grown < SaltGarden.Bloom) && !trial.Morning(day + 1) && trial.wet == 0, "Watered beds grow once a night");
            if (trial.stage[0] == SaltGarden.Bloom && school.flowers < SaltSchool.MaxFlowers) Ensure(trial.Pick(0, school) && trial.stage[0] == 0 && !trial.Pick(0, school), "A bed in flower is cut once");
        }

        GameSaveManager.TestDirectory = Path.Combine(folder, "garden"); Relaunch(); yield return 1.5f; Greeted(); yield return 0.3f;
        Lab.packed = Lab.supplied.salt = 30; Lab.shelf = 0; Lab.walked = Lab.paper = true; Lab.wing.kept = 0;
        Lab.PlaceDish(Lab.wide, 1); Lab.wide.mix = new SaltMix { water = 100, salt = 30 }; Lab.supplied.salt += 30; Lab.supplied.water += 100;
        Start("a visit to the garden");
        LabSchool.GoOut(Game); yield return 1.2f;
        float water = Lab.wide.mix.water;
        foreach (var wait in Walk("the courtyard doorway", Game.Areas.World("hallway", new Vector2(0, SchoolLayout.HallFront + 0.45f)))) yield return wait;
        yield return 1.2f; Ensure(Game.Areas.Current == SchoolAreas.Courtyard, "The front doorway leads to the courtyard");
        foreach (var _ in Phone("garden-dry")) yield return 0.3f;
        var garden = Lab.school.garden;
        for (int i = 0; i < 6; i++) { var hit = Focus.At(Yard(LabGarden.CellAt(i))); Ensure(hit != null && Vector2.Distance(hit.Spot, Yard(LabGarden.CellAt(i))) < 0.1f, "A tap on tile " + i + " means that tile"); }
        foreach (var wait in UseYard("the gate", LabGarden.GateAt)) yield return wait;
        Ensure(garden.open, "The gate opens"); yield return 2f; Ensure(garden.full == 0 && garden.leakCount > 0, "The water misses at first");
        foreach (var _ in Phone("garden-miss")) yield return 0.3f;
        foreach (var wait in UseYard("tile 2", LabGarden.CellAt(2))) yield return wait;
        for (float t = 0; t < 12 && !garden.Full(0); t += 0.2f) yield return 0.2f;
        Ensure(garden.Full(0), "One turn waters the first bed with the gate open"); Note("FIRST BED"); foreach (var _ in Phone("garden-first")) yield return 0.3f;
        for (int bed = 1; bed < 3; bed++)
        {
            var taps = Solve(garden, bed);
            for (int i = 0; i < 6; i++) for (int t = 0; t < taps[i]; t++) foreach (var wait in UseYard("tile " + i, LabGarden.CellAt(i))) yield return wait;
            for (float t = 0; t < 12 && !garden.Full(bed); t += 0.2f) yield return 0.2f;
            Ensure(garden.Full(bed), "Bed " + bed + " is watered");
        }
        Note("ALL BEDS"); foreach (var _ in Phone("garden-done")) yield return 0.3f;
        foreach (var wait in UseYard("the board", LabGarden.BoardAt + new Vector2(0, -0.6f))) yield return wait;
        Ensure(garden.plan == 1 && garden.full == 0 && garden.wet == 7, "The board lays another arrangement"); yield return 0.5f; foreach (var _ in Phone("garden-other")) yield return 0.3f;
        foreach (var wait in Talk("mariam", null)) yield return wait;
        Ensure(Lab.wide.mix.water < water, "The dish in the lab dries during the visit");
        string turned = string.Join(",", garden.turns);
        Relaunch(); yield return 1.5f; garden = Lab.school.garden;
        Ensure(garden.plan == 1 && garden.wet == 7 && string.Join(",", garden.turns) == turned, "The arrangement and the watered beds survive a relaunch");

        // Two nights on: leaves, then flowers for paint.
        Lab.day++; LabSchool.GoOut(Game); yield return 1.2f; Game.Areas.Move(SchoolAreas.Courtyard); yield return 1.2f;
        Ensure(garden.stage.All(s => s == 1) && garden.wet == 0, "The beds have grown and are dry again"); foreach (var _ in Phone("garden-day2")) yield return 0.3f;
        garden.wet = 7; Lab.day++; yield return 2.5f; Ensure(garden.stage.All(s => s == SaltGarden.Bloom), "The beds flower"); foreach (var _ in Phone("garden-bloom")) yield return 0.3f;
        foreach (var wait in Talk("mariam", null)) yield return wait;
        foreach (var wait in Use(SchoolAreas.Courtyard, LabGarden.BedsAt[1] + new Vector2(1.9f, 0))) yield return wait;
        Ensure(garden.stage[1] == 0 && Lab.school.flowers == SaltGarden.FlowersPerBed, "Cut flowers are ready for paint");
        foreach (var wait in Walk("back to the hall", Yard(new Vector2(0, SchoolAreas.BackWall - 0.6f)))) yield return wait;
        yield return 1.2f; Ensure(Game.Areas.Current == "hallway", "The door leads to the hall");
        foreach (var wait in Walk("home", Game.Areas.World("hallway", new Vector2(0, SchoolAreas.BackWall - 0.6f)))) yield return wait;
        yield return 0.5f; Ensure(Game.Personal.Inside, "And home to the lab");
    }

    private static Vector2 Yard(Vector2 at) => Game.Areas.World(SchoolAreas.Courtyard, at);
    private static IEnumerable<float> UseYard(string what, Vector2 at)
    {
        foreach (var wait in Walk(what, Yard(at))) yield return wait;
        yield return 0.3f; Ensure(TouchControls.Instance.Action != null, "A button is offered at " + what);
        TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); inputs++; yield return 0.25f;
    }
}
