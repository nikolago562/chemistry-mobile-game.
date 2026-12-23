using System.Collections.Generic;
using System.IO;
using ChemistryGame;
using UnityEditor;
using UnityEngine;

/// <summary>
/// HANDOFF Phase 2.3: Mariam's float valve from "Later" to the tank at the filter, closing the game at every saved stage, and
/// the ways to end up with two tanks or none.
/// </summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check Mariam's request")]
    public static void RunRequest() => Run(folder => Record("request", MariamsRequest(folder), folder));

    private static SaltValve Valve => Lab.school.valve;

    private static void RequestRules()
    {
        SaltLab Fresh() => new SaltLab { sawCrystals = true, fanPinned = true, portions = 2 };
        int coins = 0; var lab = Fresh(); var valve = lab.school.valve;
        Ensure(!new SaltValve().Open(new SaltLab()) && valve.Open(lab), "The request waits for two portions and the first choice");
        Ensure(!valve.Finish(lab) && !valve.Claim(lab) && valve.Accept(lab) && !valve.Accept(lab), "Nothing is skipped");
        Ensure(!valve.Finish(lab), "The barrel starts badly set"); valve.arm = SaltValve.Mark; Ensure(!valve.Good, "The float at the mark stops the water above it");
        valve.arm = SaltValve.Mark - SaltValve.Draft; Ensure(valve.Good && valve.Finish(lab) && valve.Claim(lab) && !valve.Claim(lab) && lab.tankPinned && !lab.tankBuilt, "One tank, once");
        coins = 500; Ensure(!lab.Pin(SaltLab.Idea.Tank, ref coins) && coins == 500 && lab.PlaceTank(), "The board does not sell a second one");
        lab = Fresh(); valve = lab.school.valve; valve.Accept(lab); valve.arm = 0.6f;
        Ensure(lab.Pin(SaltLab.Idea.Tank, ref coins) && coins == 450 && !valve.Open(lab) && !valve.Finish(lab) && !valve.Claim(lab), "Buying the tank withdraws the request");
        lab = Fresh(); valve = lab.school.valve; valve.Accept(lab); valve.arm = 0.6f; valve.Finish(lab); coins = 0;
        Ensure(lab.Price(SaltLab.Idea.Tank) == 0 && lab.Pin(SaltLab.Idea.Tank, ref coins) && valve.stage == SaltValve.Stage.Claimed && !valve.Claim(lab), "Earned but not collected: the board hands over the same tank free");
        Ensure(JsonUtility.FromJson<SaltLab>("{\"tankPinned\":true,\"tankBuilt\":true,\"sawCrystals\":true,\"fanPinned\":true,\"portions\":9}").school.valve.Open(lab) == false, "Earlier owners keep their tank and see no request");
    }

    /// <summary>The valve bench runs in real time, unlike the salt (Wait).</summary>
    private static IEnumerable<float> Until(string what, System.Func<bool> done, float limit)
    {
        for (float from = Time.unscaledTime; !done();) { Ensure(Time.unscaledTime - from < limit, what + " happens"); yield return 0.1f; }
    }

    private static IEnumerable<float> ToYard()
    {
        LabSchool.GoOut(Game); yield return 0.8f; Game.Areas.Move(SchoolAreas.Courtyard); yield return 0.9f;
    }
    private static IEnumerable<float> AskMariam(string topic)
    {
        foreach (var wait in Talk("mariam", topic)) yield return wait;
        for (int i = 0; i < 8 && Game.Dialogue.IsOpen; i++) { Game.Dialogue.Advance(); yield return 0.15f; }
        yield return 0.4f; Ensure(CompletionCard.IsOpen, "The card follows the words");
    }

    private static IEnumerable<float> MariamsRequest(string folder)
    {
        GameSaveManager.TestDirectory = Path.Combine(folder, "request"); Relaunch(); yield return 1.5f; Greeted(); yield return 0.3f;
        Start("Mariam's request"); RequestRules();
        Lab.walked = Lab.sawCrystals = Lab.fanPinned = Lab.battery.worked = true; Lab.PlaceFan(); Lab.packed = 0; Lab.portions = 2; Lab.shelf = 2;
        // One real jar opens the school.
        Lab.PlaceDish(Lab.wide, 1); Portion(); Lab.PourInto(Lab.wide); for (int i = 0; i < 200 && !Lab.wide.Ready; i++) Run(Lab, 1); Lab.Collect(Lab.wide); Ensure(Lab.Pack() == 1, "A jar");
        yield return 0.4f; foreach (var _ in Phone("request-room")) yield return 0.3f;
        var bench = SaltBench.Open(true); yield return 0.6f; foreach (var _ in Phone("request-slot")) yield return 0.3f; bench.Close(); yield return 0.3f;
        SaltBench.OpenPlan(); yield return 0.4f; foreach (var _ in Phone("request-board")) yield return 0.3f; LabUI.CloseTop(); yield return 0.3f;

        foreach (var wait in ToYard()) yield return wait;
        Ensure(LabSchool.Marker("mariam") == "!", "Mariam has something to ask"); foreach (var _ in Phone("request-yard")) yield return 0.3f;
        foreach (var wait in AskMariam(null)) yield return wait;
        foreach (var _ in Phone("request-offer")) yield return 0.3f;
        CardButton("მერე").onClick.Invoke(); yield return 0.4f; Ensure(Valve.stage == SaltValve.Stage.Offered && Lab.plan.kind == SaltPlan.Kind.None, "Later is fine");
        Save.Commit(); Relaunch(); yield return 1.5f; Ensure(Valve.stage == SaltValve.Stage.Offered, "The offer waits");
        foreach (var wait in ToYard()) yield return wait;
        foreach (var wait in AskMariam("კასრი")) yield return wait;
        CardButton("დავეხმარები").onClick.Invoke(); yield return 0.4f; Ensure(Valve.stage == SaltValve.Stage.Accepted && Lab.plan.kind == SaltPlan.Kind.Valve, "Taken on, and pinned");
        Relaunch(); yield return 1.5f; Ensure(Valve.stage == SaltValve.Stage.Accepted && PlanText.Contains("ტივტივა") && PlanNote.Out, "The task comes back with its place: " + PlanText);

        foreach (var wait in ToYard()) yield return wait;
        foreach (var wait in UseYard("the barrel", LabGarden.BarrelAt + new Vector2(0, -0.6f))) yield return wait;
        var valve = ValveBench.Current; Ensure(valve != null, "The barrel opens"); yield return 0.4f; foreach (var _ in Phone("valve-start")) yield return 0.3f;
        valve.Run(); foreach (var wait in Until("overflow", () => valve.Headline == "გადმოვიდა!", 8)) yield return wait; foreach (var _ in Phone("valve-over")) yield return 0.3f;
        valve.Set(SaltValve.Mark); yield return 1f; valve.Run(); foreach (var wait in Until("above the mark", () => valve.Headline == "ნიშნულს ასცდა", 12)) yield return wait; Note("float at the mark: water stops above it");
        valve.Set(0.6f); yield return 0.8f; valve.Run(); foreach (var wait in Until("the bucket and the refill", () => Valve.stage == SaltValve.Stage.Complete, 20)) yield return wait; yield return 0.3f; foreach (var _ in Phone("valve-done")) yield return 0.3f;
        // Closed before the reward is taken.
        Relaunch(); yield return 1.5f; Ensure(Valve.stage == SaltValve.Stage.Complete && !Lab.tankPinned && PlanNote.Out, "The reward waits at the barrel");
        foreach (var wait in ToYard()) yield return wait; Ensure(LabSchool.Marker("mariam") == "?", "Mariam has it");
        foreach (var wait in AskMariam(null)) yield return wait; foreach (var _ in Phone("request-reward")) yield return 0.3f;
        CardButton("ავიღებ").onClick.Invoke(); yield return 0.5f; Ensure(Valve.stage == SaltValve.Stage.Claimed && Lab.tankPinned && Save.Data.chemCoins == 0, "The tank is the player's, for no coins"); foreach (var _ in Phone("request-mended")) yield return 0.3f;
        Relaunch(); yield return 1.5f; Ensure(Lab.tankPinned && !Lab.tankBuilt && !PlanNote.Out && PlanText.Contains("ფილტრის"), "The plan now leads to the filter: " + PlanText);
        bench = SaltBench.Open(true); yield return 0.4f; bench.Drop("tank", SaltBench.TankAt); yield return 0.4f; Ensure(Lab.tank, "The tank stands"); bench.Close(); yield return 0.6f;
        Ensure(Lab.plan.kind == SaltPlan.Kind.None, "And the plan is done"); Ensure(Lab.FillTank() && Lab.Imbalance() < 0.05f, "It fills");
        Note("done");
    }
}
