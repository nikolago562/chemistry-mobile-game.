using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;

/// <summary>HANDOFF Rework 3: Nika's lights with empty hands, the model tables and their links from the lab, the next day and a relaunch.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check school day")]
    public static void RunSchoolDay() => Run(folder => Record("school-day", SchoolDay(folder), folder));

    private static IEnumerable<float> SchoolDay(string folder)
    {
        var lab = new SaltLab(); var trial = lab.school;
        for (int i = 0; i < 200; i++)
        {
            var cups = trial.Cups(); var want = trial.Wanted;
            Ensure(cups.Distinct().Count() == 4 && cups.Select(SaltSchool.Suits).Distinct().Count() == 3 && cups.SequenceEqual(trial.Cups()), "Four different cups of all three kinds, the same after leaving");
            Ensure(!trial.Fill(cups.First(c => SaltSchool.Suits(c) != want), lab, out int none) && none == 0 && trial.lights == i, "A wrong liquid changes nothing");
            Ensure(trial.Fill(cups.First(c => SaltSchool.Suits(c) == want), lab, out int pay) && pay == (i % 4 == 0 ? SaltSchool.FirstLightPay : 0), "The first light of a day pays once");
            if (i % 4 == 3) lab.day++;
        }

        GameSaveManager.TestDirectory = Path.Combine(folder, "school-day"); Relaunch(); yield return 1.5f; Greeted(); yield return 0.3f;
        Lab.packed = Lab.supplied.salt = 30; Lab.shelf = 0; Lab.walked = Lab.paper = true; Lab.wing.kept = 0;
        Start("a school day with empty hands");
        foreach (var wait in Walk("lab door", Game.Personal.ExitPosition)) yield return wait;
        yield return 0.4f; yield return 1.2f;
        foreach (var _ in Phone("day-hall-dark")) yield return 0.3f;
        foreach (var wait in Walk("Nika's test table", Game.Areas.World("hallway", LabSchool.TestAt + new Vector2(0, -1)))) yield return wait;
        yield return 0.4f; Ensure(TouchControls.Instance.Action != null, "The test table can be used at once");
        TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); inputs++; yield return 0.6f;
        var bench = SampleBench.Current; Ensure(bench != null, "The test table opens");
        foreach (var _ in Phone("day-cups")) yield return 0.3f;
        int Cup(Func<int, bool> pick) => Array.FindIndex(bench.Samples, s => pick(s));
        // Real drags: the probe into every cup, a wrong cup into the light, then the right one.
        for (int i = 0; i < 4; i++) { Drag(bench.BoardRect, bench.ProbeTile, SampleBench.CupAt(i)); inputs++; yield return 0.4f; if (SaltSchool.Suits(bench.Samples[i]) == SaltSchool.Wish.Bright) { Ensure(bench.Headline == "კაშკაშებს!", "The bulb answers: " + bench.Headline); foreach (var _ in Phone("day-bright")) yield return 0.3f; } }
        bench.Pour(Cup(s => SaltSchool.Suits(s) != Lab.school.Wanted)); yield return 0.3f;
        Ensure(Lab.school.lights == 0 && Save.Data.chemCoins == 0, "A wrong pour only shows itself"); foreach (var _ in Phone("day-wrong")) yield return 0.3f;
        bench.Pour(Cup(s => SaltSchool.Suits(s) == Lab.school.Wanted)); yield return 0.6f; Note("FIRST LIGHT");
        Ensure(Lab.school.lights == 1 && Save.Data.chemCoins == SaltSchool.FirstLightPay, "The first light is up and paid"); foreach (var _ in Phone("day-made")) yield return 0.3f;
        for (int i = 0; i < 3; i++)
        {
            bench.Close(); yield return 0.4f; TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.5f; bench = SampleBench.Current;
            if (i < 2) foreach (var _ in Phone("day-wish-" + i)) yield return 0.3f;
            bench.Probe(0); yield return 0.2f;
            bench.Pour(Cup(s => SaltSchool.Suits(s) == Lab.school.Wanted)); yield return 0.3f;
        }
        Ensure(Lab.school.lights == 4 && Save.Data.chemCoins == SaltSchool.FirstLightPay, "More lights the same day, no more pay");
        bench.Close(); yield return 0.6f; foreach (var _ in Phone("day-hall-glass")) yield return 0.3f;

        // The side room: Nika's question and Ana's.
        Game.Areas.Move("classroom"); yield return 1.1f; foreach (var _ in Phone("day-reading")) yield return 0.3f;
        foreach (var wait in Use(PersonalLab.Area, PersonalLab.NookAt + LabSchool.AtomsAt + new Vector2(0, -0.6f))) yield return wait;
        Ensure(Game.Tables.Current == Kits.Atoms && Game.Tables.Count(2) == 11, "The atom table starts from sodium"); yield return 0.4f;
        foreach (var _ in Phone("day-atom")) yield return 0.3f;
        Game.Tables.Add(2, -1); Game.Tables.Build(); yield return 0.4f;
        Ensure(Lab.school.ionModel && Save.Data.chemCoins == SaltSchool.FirstLightPay, "The ion answers Nika and is not income: " + Game.Tables.Feedback); foreach (var _ in Phone("day-ion")) yield return 0.3f;
        LabUI.CloseTop(); yield return 0.4f;
        foreach (var wait in Use(PersonalLab.Area, PersonalLab.NookAt + LabSchool.MoleculesAt + new Vector2(0, -0.6f))) yield return wait;
        Game.Tables.Add(3, 1); Game.Tables.Add(0, 1); Game.Tables.Add(0, 1); yield return 0.4f; Game.Tables.JoinAt(0, 1); yield return 0.2f; foreach (var _ in Phone("day-molecule")) yield return 0.3f; Game.Tables.JoinAt(0, 2); yield return 0.5f;
        Ensure(Lab.school.waterModel && Save.Data.chemCoins == SaltSchool.FirstLightPay, "Water answers Ana: " + Game.Tables.Feedback);
        for (int i = 0; i < 40 && !CompletionCard.IsOpen; i++) yield return 0.2f;
        foreach (var _ in Phone("day-water")) yield return 0.3f;
        for (int i = 0; i < 5 && LabUI.AnyOpen; i++) { LabUI.CloseTop(); yield return 0.4f; }
        foreach (var _ in Phone("day-reading-after")) yield return 0.3f;

        // Home, a night, a relaunch, and the hall the next day.
        Lab.day++; Save.Commit(); Relaunch(); yield return 1.5f;
        Ensure(Lab.school.lights == 4 && Lab.school.Painted(Lab) == 4 && Lab.school.ionModel && Lab.school.waterModel, "The school's work survives a relaunch");
        // The links: only after the player has seen the thing itself.
        var lamp = LampBench.Open(); yield return 0.3f; Ensure(!Tool("მოდელი"), "No model before the lamp has worked"); lamp.Close(); yield return 0.4f;
        Lab.battery.worked = true; lamp = LampBench.Open(); yield return 0.5f; CardButton("მოდელი").onClick.Invoke(); yield return 0.5f;
        Ensure(Game.Tables.Current == Kits.Atoms, "The lamp leads to the atom model"); LabUI.CloseTop(); yield return 0.4f; Ensure(LampBench.Current == lamp && !Game.Tables.IsOpen, "And back to the lamp"); foreach (var _ in Phone("day-lamp-link")) yield return 0.3f; lamp.Close(); yield return 0.4f;
        Lab.sawCrystals = true; var dishes = SaltBench.Open(false); yield return 0.5f; CardButton("მოდელი").onClick.Invoke(); yield return 0.5f;
        Ensure(Game.Tables.Current == Kits.Molecules, "The dishes lead to the molecule model"); LabUI.CloseTop(); yield return 0.4f; dishes.Close(); yield return 0.4f;
        float ran = Lab.dayTime; Lab.battery.worked = false; // else Nika asks for the lamp first
        LabSchool.GoOut(Game); yield return 1.2f; foreach (var _ in Phone("day-hall-painted")) yield return 0.3f;
        Ensure(Lab.dayTime > ran, "The lab runs on while the player is at school");
        foreach (var wait in Talk("nika", "გამოვცადოთ", "day-nika")) yield return wait;
        Ensure(SampleBench.Current != null, "Nika opens the table too"); SampleBench.Current.Close(); yield return 0.4f;
    }

    private static bool Tool(string label) => UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None).Any(b => b.GetComponentInChildren<TMPro.TMP_Text>()?.text == label);
}
