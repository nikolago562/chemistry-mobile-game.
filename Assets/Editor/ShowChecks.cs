using System.Collections.Generic;
using System.IO;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Stage = ChemistryGame.SaltValve.Stage;

/// <summary>
/// HANDOFF Phase 2.5: Ana's exhibition out of a picture, a strip and a light, closed and reopened on the way; then the returning
/// player's lab with everything Chapter 2 added to it.
/// </summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check Ana's exhibition")]
    public static void RunShow() => Run(folder => Record("show", ShowRoute(folder), folder));

    private static SaltShow Exhibition => Lab.school.show;
    private static void MakeLight(SaltLab lab) { foreach (int cup in lab.school.Cups()) if (lab.school.Fill(cup, lab, out _)) return; }
    private static void MakeStrip(SaltLab lab) => Ensure(lab.school.ink.Match(SaltInk.Answer(lab.school.ink.matched), new InkStrip { left = 0, front = SaltInk.Mark }), "A strip is matched");

    private static void ShowRules()
    {
        var lab = new SaltLab { sawCrystals = true, fanPinned = true, day = 4, jars = 9 }; var school = lab.school; var show = school.show; school.visited = true; school.flowers = 6;
        Ensure(!show.Open(lab) && !show.Accept(lab), "The ink requests come first"); school.ink.bench = school.ink.help = Stage.Claimed; school.ink.lift = true;
        school.Paint(lab); MakeLight(lab); show.Offer();
        var plan = new SaltPlan(); Ensure(SaltPlan.Offers(lab).Exists(p => p.kind == SaltPlan.Kind.Show), "It can be the plan"); plan.Pin(SaltPlan.Kind.Show, lab);
        Ensure(show.Accept(lab) && !show.Accept(lab) && show.Picture(school) && show.Light(school) && !show.Strip(school) && !show.Hangs, "Today's picture and light count");
        Ensure(!plan.Next(lab).school && show.Begin(lab) == 0, "The strip is made at home"); MakeStrip(lab);
        Ensure(plan.Next(lab).school && !plan.Done(lab, "") && show.Begin(lab) == SaltShow.FirstPay && show.Begin(lab) == 0 && show.Hangs && plan.Done(lab, ""), "Opened and paid once");
        Ensure(!show.Open(lab) && !show.Accept(lab), "The next one is for another day"); lab.Sleep(); plan.Pin(SaltPlan.Kind.Show, lab);
        Ensure(show.Open(lab) && show.Accept(lab) && !show.Picture(school) && !show.Light(school) && !show.Strip(school), "Nothing counts twice");
        // While the strip climbs the plan leads out; back to it once the rest is made.
        school.ink.strip.Dot(0); school.ink.strip.Dip(); string light = plan.Next(lab).text; Ensure(plan.Next(lab).school, "Time for a light"); MakeLight(lab); Ensure(plan.Next(lab).text != light, "Then the picture");
        school.Paint(lab); Ensure(!plan.Next(lab).school, "Then the strip"); MakeStrip(lab); Ensure(show.Begin(lab) == SaltShow.Pay, "A later one pays less");
    }

    /// <summary>What a day out can bring, against the first prices.</summary>
    private static void Prices() =>
        Note("coins: jar " + SaltLab.JarPrice + "; a day at school at most " + (SaltSchool.PicturePay + SaltSchool.FirstLightPay) + " (picture, light), " + (SaltSchool.PicturePay + SaltSchool.FirstLightPay + SaltShow.Pay) + " with an exhibition; prices: second part " + SaltLab.SecondPrice + ", tank " + SaltLab.TankPrice + ", lamp bench " + SaltLab.LampPrice + ", filter " + SaltSchool.Price(SaltSchool.Ware.Pleated) + ", warm plate " + SaltSchool.Price(SaltSchool.Ware.Warm) + ", rooms " + SaltWing.RoomPrice(0) + " and " + SaltWing.RoomPrice(1));

    private static IEnumerable<float> ShowRoute(string folder)
    {
        GameSaveManager.TestDirectory = Path.Combine(folder, "show"); Relaunch(); yield return 1.5f; Greeted(); yield return 0.3f;
        Start("Ana's exhibition"); ShowRules(); Prices();
        Lab.walked = Lab.sawCrystals = Lab.fanPinned = Lab.battery.worked = true; Lab.PlaceFan(); Lab.shelf = 2; Lab.jars = 1; Lab.packed = 30; Lab.supplied.salt = 60; Lab.jar = 30;
        Lab.school.visited = true; Lab.school.met = 63; Lab.school.pictures = 1; Ink.bench = Ink.help = Stage.Claimed; Ink.lift = true; Ink.matched = 3; Lab.school.flowers = 1; Lab.tankPinned = Lab.tankBuilt = true;

        foreach (var wait in ToAna()) yield return wait; Ensure(CompletionCard.IsOpen, "The invitation"); foreach (var _ in Phone("show-offer")) yield return 0.3f;
        CardButton("გავაკეთოთ").onClick.Invoke(); yield return 0.4f; Ensure(Exhibition.stage == Stage.Accepted && Lab.plan.kind == SaltPlan.Kind.Show, "Taken on, and pinned"); foreach (var _ in Phone("show-empty")) yield return 0.3f;
        // The strip goes in at home, the other two are made while it climbs.
        Relaunch(); yield return 1.5f; Ensure(!PlanNote.Out, "First the strip, at home: " + PlanText);
        var home = (Vector2)Game.Personal.RoomOrigin + InkTable.At + new Vector2(0, -0.8f);
        foreach (var wait in OpenInk(home)) yield return wait; var bench = InkBench.Current; bench.Dot(0); bench.Dot(1); bench.Dip(); bench.Close(); yield return 0.4f; Ensure(PlanNote.Out, "Then out while it climbs: " + PlanText);
        LabSchool.GoOut(Game); yield return 1f; foreach (var wait in Use("hallway", LabSchool.TestAt + new Vector2(0, -1))) yield return wait;
        yield return 0.4f; var cups = SampleBench.Current; for (int i = 0; i < 4; i++) cups.Probe(i);
        cups.Pour(System.Array.FindIndex(cups.Samples, s => SaltSchool.Suits(s) == Lab.school.Wanted)); yield return 0.5f; cups.Close(); yield return 0.4f; Ensure(Exhibition.Light(Lab.school), "A light for the wall");
        Game.Areas.Move("reading"); yield return 1f; foreach (var wait in Talk("ana", "ნახატი")) yield return wait;
        for (int i = 0; i < 6 && Game.Dialogue.IsOpen && Game.Dialogue.Choices.Count == 0; i++) { Game.Dialogue.Advance(); yield return 0.1f; }
        yield return 0.3f; foreach (var choice in Game.Dialogue.Choices) if (choice.GetComponentInChildren<TMPro.TMP_Text>().text.StartsWith("დავხატოთ")) { choice.onClick.Invoke(); break; }
        yield return 0.4f; Ensure(Exhibition.Picture(Lab.school) && !Exhibition.Ready(Lab.school), "The picture hangs");
        foreach (var wait in Talk("ana", "გამოფენა")) yield return wait; foreach (var _ in Phone("show-left")) yield return 0.3f; CardButton("გასაგებია").onClick.Invoke(); yield return 0.3f;
        // Closed in the middle.
        Save.Commit(); Relaunch(); yield return 1.5f; Ensure(Exhibition.Light(Lab.school) && Exhibition.Picture(Lab.school) && !PlanNote.Out, "Two parts wait, and the plan asks for the third: " + PlanText);
        Wait("the strip", () => !Ink.strip.wet, 60); yield return 0.3f; Ensure(PlanText.Contains("მზადაა"), "The note says the strip is ready: " + PlanText);
        foreach (var wait in OpenInk(home)) yield return wait; InkBench.Current.Choose(SaltInk.Answer(3)); yield return 0.2f; InkBench.Current.Close(); yield return 0.3f; int before = Save.Data.chemCoins;
        foreach (var wait in ToAna()) yield return wait; foreach (var _ in Phone("show-ready")) yield return 0.3f; CardButton("გავხსნათ").onClick.Invoke(); yield return 0.5f;
        Ensure(Exhibition.opened == 1 && Save.Data.chemCoins == before + SaltShow.FirstPay, "Opened"); yield return 3f; foreach (var _ in Phone("show-open")) yield return 0.3f;
        Relaunch(); yield return 1.5f; Ensure(Exhibition.Hangs && Lab.plan.kind == SaltPlan.Kind.None && Lab.Imbalance() < 0.05f, "It stays open after a relaunch"); foreach (var _ in Phone("show-lab-16x9", 1280)) yield return 0.3f;

        // The returning player's lab, exactly as before, then with the new table among their furniture.
        foreach (var wait in Returning(folder)) yield return wait;
        Lab.school.pictures = 1; Ink.bench = Stage.Claimed; yield return 0.5f;
        foreach (var wait in OpenInk((Vector2)Game.Personal.RoomOrigin + InkTable.At + new Vector2(0, -0.8f))) yield return wait; InkBench.Current.Close(); yield return 0.4f;
        foreach (var _ in Phone("show-returning")) yield return 0.3f; foreach (var _ in Phone("show-returning-16x9", 1280)) yield return 0.3f; Note("ink table reached among the furniture");
    }
}
