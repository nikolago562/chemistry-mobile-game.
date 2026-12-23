using System.Collections.Generic;
using System.IO;
using ChemistryGame;
using UnityEditor;
using UnityEngine;

/// <summary>
/// HANDOFF Rework 2: the first project as a new player meets it, with the ways it can go wrong: a pour with nothing below,
/// a pour without paper, the app killed while it drips and while the beaker is carried, and leaving before the crystals.
/// </summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check first project")]
    public static void RunFirstProject() => Run(folder => Record("first-project", FirstProjectRoute(folder), folder));

    private static GameObject Shown(string name) => GameObject.Find(name);
    private static void Step(SaltLab.Goal goal, string when) => Ensure(Lab.Next == goal, "Next is " + goal + " " + when + ", not " + Lab.Next);

    private static IEnumerable<float> Choose(string answer)
    {
        for (int i = 0; i < 12 && Game.Dialogue.Choices.Count == 0; i++) { Game.Dialogue.Advance(); yield return 0.05f; }
        yield return 0.25f;
        foreach (var choice in Game.Dialogue.Choices) if (choice.GetComponentInChildren<TMPro.TMP_Text>().text.StartsWith(answer)) { choice.onClick.Invoke(); yield return 0.6f; yield break; }
        // With something to give, a gift is offered before the talk itself.
        foreach (var choice in Game.Dialogue.Choices) if (choice.GetComponentInChildren<TMPro.TMP_Text>().text == "საუბარი") { choice.onClick.Invoke(); yield return 0.6f; foreach (var wait in Choose(answer)) yield return wait; yield break; }
        throw new System.Exception("The teacher offers no " + answer);
    }

    /// <summary>The instruction arrives by itself within the time a message is left to read (4 s), counted in game time.</summary>
    private static IEnumerable<float> Told(SaltBench bench, string start, string when)
    {
        float from = Time.unscaledTime, real = Time.realtimeSinceStartup;
        while (!bench.Instruction.StartsWith(start) && Time.unscaledTime - from < 6) yield return 0.1f;
        Ensure(bench.Instruction.StartsWith(start), when + ": " + bench.Instruction);
        Note(when + ": " + (Time.unscaledTime - from).ToString("0.0") + " s game, " + (Time.realtimeSinceStartup - real).ToString("0.0") + " s real");
    }

    private static IEnumerable<float> FirstProjectRoute(string folder)
    {
        GameSaveManager.TestDirectory = Path.Combine(folder, "first-project"); Relaunch(); yield return 1.5f; foreach (var wait in Introduced()) yield return wait;
        Start("the first project");
        Ensure(Game.Dialogue.IsOpen && Vector2.Distance(Feet, FirstProject.StartAt) < 0.2f, "A new player wakes up beside the teacher");
        yield return 2.5f; foreach (var _ in Phone("project-greeting")) yield return 0.2f;
        Ensure(Game.Dialogue.IsOpen && Object.FindAnyObjectByType<GhostHand>() == null, "Nothing hurries the reader");
        foreach (var wait in Choose("მაჩვენე")) yield return wait;
        Ensure(LabUI.AnyOpen && !Game.Dialogue.IsOpen, "She unfolds the drawing"); foreach (var _ in Phone("project-plan")) yield return 0.2f;
        LabUI.CloseTop(); yield return 0.4f; Step(SaltLab.Goal.Filter, "at the start");
        foreach (var _ in Phone("project-room")) yield return 0.2f;

        // The bench: the instruction and the demonstration, then a pour with nothing under the funnel.
        var bench = SaltBench.Open(true); foreach (var wait in Until("the first demonstration", () => bench.Instruction != "" && Object.FindAnyObjectByType<GhostHand>() != null, 6)) yield return wait;
        Ensure(bench.Instruction.StartsWith("ფილტრი ძაბრში") && Object.FindAnyObjectByType<GhostHand>() != null, "The first placement is told and shown: " + bench.Instruction);
        foreach (var _ in Phone("project-paper")) yield return 0.2f;
        bench.Drop("sample", SaltBench.FunnelAt); yield return 1f;
        Ensure(bench.Headline == "დაიღვრა", "The spill is named"); Run(Lab, 8); yield return 0.2f;
        foreach (var wait in Told(bench, "ფილტრი ძაბრში", "The next useful step comes back")) yield return wait;
        Step(SaltLab.Goal.Filter, "after a spill");
        Lab.Wipe();
        // Sandy water: no paper under the second pour.
        bench.Drop("beaker", SaltBench.StandAt); bench.Drop("sample", SaltBench.FunnelAt); Run(Lab, 8); yield return 0.2f;
        Step(SaltLab.Goal.Refilter, "with sandy water"); bench.Drop("paper", SaltBench.FunnelAt);
        foreach (var wait in Told(bench, "წყალში ქვიშაა", "Sandy water goes back")) yield return wait; foreach (var _ in Phone("project-sandy")) yield return 0.2f;
        bench.Drop("beaker", SaltBench.FunnelAt); yield return 0.3f; Step(SaltLab.Goal.Watch, "while it filters");
        // Killed while it drips.
        Relaunch(); yield return 1.5f;
        Ensure(!Game.Dialogue.IsOpen && Lab.paper && Lab.Imbalance() < 0.05f, "No second greeting after a relaunch"); Step(SaltLab.Goal.Watch, "after a relaunch");
        bench = SaltBench.Open(true); yield return 0.3f;
        for (int i = 0; i < 600 && Lab.Dripping; i++) Lab.Step(0.05f);
        yield return 0.3f; Ensure(bench.Headline == "წყალი სუფთაა", "The result is seen first: " + bench.Headline); Step(SaltLab.Goal.Take, "when it is clear");
        foreach (var wait in Told(bench, "შეეხე ჭიქას", "Then the carry cue")) yield return wait;
        Tap(bench.BeakerRect); yield return 0.5f; Step(SaltLab.Goal.Carry, "with the beaker in hand");
        // Killed while carrying.
        Relaunch(); yield return 1.5f; Step(SaltLab.Goal.Carry, "after a relaunch"); foreach (var _ in Phone("project-carry")) yield return 0.2f;
        bench = SaltBench.Open(true); yield return 0.3f; Ensure(bench.Instruction.StartsWith("სუფთა წყალი ხელში"), "The wrong bench points to the right one: " + bench.Instruction); bench.Close(); yield return 0.4f;
        bench = SaltBench.Open(false); yield return 0.4f; Ensure(bench.Instruction.StartsWith("ჯამი მაგიდაზე"), "A dish first: " + bench.Instruction);
        foreach (var _ in Phone("project-dish")) yield return 0.2f;
        bench.Tile("wide").GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.4f; Ensure(bench.Instruction.StartsWith("ჭიქიდან ჯამში"), "Then the pour: " + bench.Instruction);
        bench.Drop("beaker", SaltBench.Spots[0]); yield return 0.4f; Step(SaltLab.Goal.Grow, "after the transfer"); Ensure(Lab.pours == 1, "The transfer counts once");
        // Out before the crystals: they are not missed.
        bench.Close(); yield return 0.4f; for (int i = 0; i < 600 && !Lab.sawCrystals; i++) Lab.Step(0.05f);
        yield return 0.3f; Step(SaltLab.Goal.Choose, "after the first crystals"); foreach (var _ in Phone("project-crystals")) yield return 0.2f;
        SaltBench.OpenPlan(); yield return 0.4f; CardButton("დავამაგრებ").onClick.Invoke(); yield return 0.4f;
        Step(SaltLab.Goal.None, "after the choice"); Ensure(Lab.planPinned || Lab.fanPinned, "The next build is the player's pick");
        Save.Commit(); Relaunch(); yield return 1.5f; Ensure(Shown("მასწავლებელი (სტუმარი)") == null && !LabUI.AnyOpen, "The lab is the player's own afterwards");

        // Someone who would rather try alone, and changes their mind.
        GameSaveManager.TestDirectory = Path.Combine(folder, "first-project-alone"); Relaunch(); yield return 1.5f; foreach (var wait in Introduced()) yield return wait;
        foreach (var wait in Choose("თვითონ")) yield return wait;
        Ensure(Lab.solo && !Lab.Guided && !LabUI.AnyOpen, "The player is left alone");
        bench = SaltBench.Open(true); yield return 2f; Ensure(bench.Instruction == "" && Object.FindAnyObjectByType<GhostHand>() == null, "The bench stays silent: " + bench.Instruction);
        bench.Help(); yield return 0.1f; Ensure(bench.Instruction != "", "Help still answers"); bench.Close(); yield return 0.4f;
        foreach (var wait in Press(FirstProject.TeacherAt + new Vector2(-0.5f, -0.3f))) yield return wait;
        Ensure(Game.Dialogue.IsOpen, "The teacher can be asked"); foreach (var wait in Choose("ნახაზი")) yield return wait;
        Ensure(Lab.Guided && LabUI.AnyOpen, "Asking her brings the guidance back"); LabUI.CloseTop();
        Note("first project: all steps and interruptions");
    }
}
