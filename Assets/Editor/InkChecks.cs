using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Stage = ChemistryGame.SaltValve.Stage;

/// <summary>
/// HANDOFF Phase 2.4: Ana's inks from the school trial to the bench and the lift at home, the strip taken out too early, on time
/// and too late, and closing the game with a strip in the water.
/// </summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check the ink bench")]
    public static void RunInk() => Run(folder => Record("ink", InkRoute(folder), folder));

    private static SaltInk Ink => Lab.school.ink;

    private static void InkRules()
    {
        for (int round = 0; round < 24; round++)
        {
            var inks = SaltInk.Inks(round);
            Ensure(inks.Select(i => string.Join(",", i)).Distinct().Count() == inks.Length && SaltInk.Answer(round) < inks.Length, "Every ink of set " + round + " has its own pattern");
        }
        var strip = new InkStrip();
        Ensure(!strip.Dip() && strip.Dot(0) && !strip.Dot(0) && strip.Dot(1) && strip.Dot(2) && strip.right == 2 && strip.Dip() && !strip.Dot(1), "Dots go on dry paper");
        strip.Step(3, 6, false); strip.Pull(); Ensure(!strip.Good && !strip.Over && strip.Dip(), "Too early: back in the water");
        for (int i = 0; i < 300; i++) strip.Step(0.01f, 6, false); Ensure(Mathf.Abs(strip.front - SaltInk.Mark) < 0.01f, "The mark at six seconds, in one go or two: " + strip.front);
        strip.Step(60, 6, false); strip.Pull(); Ensure(strip.Over && strip.front == 1 && !strip.Dip(), "Too late: the colours have run");
        var lab = new SaltLab(); var ink = lab.school.ink; lab.school.pictures = 1;
        var good = new InkStrip { left = 0, right = 1, front = SaltInk.Mark };
        Ensure(ink.Open(lab) && !ink.Claim() && ink.Accept(lab) && !ink.Accept(lab) && !ink.Match(0, good) && !ink.Match(1, strip) && ink.Match(1, good) && ink.Now == Stage.Complete && !ink.Open(new SaltLab()), "The right ink on a readable strip");
        Ensure(ink.Claim() && ink.Home && !ink.Claim() && !ink.Open(lab) && !ink.Mount(), "One bench; the second request waits until it has been used");
        ink.Match(SaltInk.Answer(1), good); Ensure(ink.Open(lab) && ink.help == Stage.None && ink.Accept(lab) && ink.Match(SaltInk.Answer(2), good) && ink.Claim() && !ink.Claim() && ink.Mount() && !ink.Mount() && !ink.Open(lab), "One lift");
        ink.strip.Dot(0); ink.strip.Dip(); lab.Sleep(); Ensure(ink.strip.Good && !ink.strip.wet, "The lift works through the night");
        ink.lift = false; ink.strip = new InkStrip(); ink.strip.Dot(0); ink.strip.Dip(); lab.Sleep(); Ensure(ink.strip.Over, "Without it the strip runs over");
        var old = JsonUtility.FromJson<SaltLab>("{\"school\":{\"visited\":true,\"pictures\":3}}"); Ensure(old.school.ink.strip.left == -1 && old.school.ink.Now == Stage.None && old.school.ink.Open(old), "An older save simply hears the request");
    }

    private static IEnumerable<float> ToAna(string topic = null)
    {
        LabSchool.GoOut(Game); yield return 0.8f; Game.Areas.Move("reading"); yield return 0.9f;
        foreach (var wait in Talk("ana", topic)) yield return wait;
        yield return 0.3f;
    }
    private static IEnumerable<float> OpenInk(Vector2 at)
    {
        foreach (var wait in Walk("the inks", at)) yield return wait;
        yield return 0.3f; Ensure(TouchControls.Instance.Action != null, "The ink table offers a button");
        TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); inputs++; yield return 0.4f;
        Ensure(InkBench.Current != null, "The ink bench opens");
    }

    private static IEnumerable<float> InkRoute(string folder)
    {
        GameSaveManager.TestDirectory = Path.Combine(folder, "ink"); Relaunch(); yield return 1.5f; Greeted(); yield return 0.3f;
        Start("Ana's inks"); InkRules();
        Lab.walked = Lab.sawCrystals = Lab.fanPinned = Lab.battery.worked = true; Lab.PlaceFan(); Lab.portions = 2; Lab.shelf = 2; Lab.packed = 30; Lab.supplied.salt = 30;
        Lab.school.visited = true; Lab.school.pictures = 1; Lab.school.pictureDay = Lab.day; Lab.school.met = 63;

        foreach (var wait in ToAna()) yield return wait;
        Ensure(CompletionCard.IsOpen, "The card follows the words"); foreach (var _ in Phone("ink-offer")) yield return 0.3f;
        CardButton("მერე").onClick.Invoke(); yield return 0.4f; Relaunch(); yield return 1.5f; Ensure(Ink.bench == Stage.Offered, "The offer waits");
        foreach (var wait in ToAna("მელანი")) yield return wait;
        CardButton("დავეხმარები").onClick.Invoke(); yield return 0.4f; Ensure(Ink.bench == Stage.Accepted && Lab.plan.kind == SaltPlan.Kind.Ink, "Taken on, and pinned");
        foreach (var _ in Phone("ink-school")) yield return 0.3f;

        var trial = Game.Areas.World("reading", LabInks.TableAt + new Vector2(0, -0.8f));
        foreach (var wait in OpenInk(trial)) yield return wait;
        var bench = InkBench.Current; bench.Dot(0); bench.Dot(1); yield return 0.3f; foreach (var _ in Phone("ink-dots")) yield return 0.3f;
        bench.Dip(); yield return 1.5f; bench.Pull(); Ensure(bench.Headline == "ჯერ ადრეა", "Too early is said"); bench.Dip();
        foreach (var wait in Until("the mark", () => bench.Strip.front >= SaltInk.Mark - 0.02f, 9)) yield return wait;
        bench.Pull(); yield return 0.5f; Ensure(bench.Strip.Good, "Taken out on time"); foreach (var _ in Phone("ink-compare")) yield return 0.3f;
        bench.Choose(0); Ensure(Ink.matched == 0 && bench.Headline == "ეს არ ჰგავს", "The other ink is refused"); bench.Choose(1); yield return 0.4f; Ensure(Ink.bench == Stage.Complete, "The twin is found");
        bench.Close(); yield return 0.5f; Ensure(CompletionCard.IsOpen, "The reward card"); foreach (var _ in Phone("ink-reward")) yield return 0.3f;
        // Closed before the reward is taken.
        Relaunch(); yield return 1.5f; Ensure(Ink.bench == Stage.Complete && PlanNote.Out, "The reward waits at school");
        foreach (var wait in ToAna()) yield return wait; CardButton("ავიღებ").onClick.Invoke(); yield return 0.4f; Ensure(Ink.Home && Lab.plan.kind == SaltPlan.Kind.None, "The bench is the player's and the plan is done");
        yield return 0.3f; foreach (var _ in Phone("ink-display")) yield return 0.3f;

        // At home: the first strip is forgotten, the second taken out in time.
        Relaunch(); yield return 1.5f; foreach (var _ in Phone("ink-home")) yield return 0.3f;
        var home = (Vector2)Game.Personal.RoomOrigin + InkTable.At + new Vector2(0, -0.8f);
        foreach (var wait in OpenInk(home)) yield return wait;
        bench = InkBench.Current; bench.Dot(0); bench.Dot(2); bench.Dip(); yield return 0.2f; bench.Close(); yield return 0.2f;
        float front = Ink.strip.front; Save.Commit(); Relaunch(); yield return 1.5f; Ensure(Ink.strip.wet && Ink.strip.left == 0 && Ink.strip.right == 2 && Ink.strip.front >= front, "The strip is still in the water after a relaunch");
        Wait("forgotten strip", () => Ink.strip.Over, 60); yield return 0.3f; foreach (var _ in Phone("ink-late")) yield return 0.3f;
        foreach (var wait in OpenInk(home)) yield return wait; bench = InkBench.Current; Ensure(!Ink.lift, "No lift yet"); bench.Pull(); yield return 0.4f; foreach (var _ in Phone("ink-smeared")) yield return 0.3f;
        bench.Fresh(); bench.Dot(1); bench.Dot(2); bench.Dip(); Wait("strip to the mark", () => Ink.strip.front >= SaltInk.Mark - 0.01f, 60); bench.Pull(); yield return 0.4f;
        bench.Choose(SaltInk.Answer(1)); yield return 0.3f; Ensure(Ink.matched == 2, "Matched at home"); foreach (var _ in Phone("ink-found")) yield return 0.3f; bench.Close(); yield return 0.3f;

        // The second request: matched at home, rewarded at school, mounted at home.
        foreach (var wait in ToAna()) yield return wait; Ensure(CompletionCard.IsOpen, "The follow-up"); foreach (var _ in Phone("ink-second")) yield return 0.3f;
        CardButton("დავეხმარები").onClick.Invoke(); yield return 0.4f; Relaunch(); yield return 1.5f; Ensure(Ink.help == Stage.Accepted && Lab.plan.kind == SaltPlan.Kind.Ink && !PlanNote.Out, "Now it is work for home: " + PlanText);
        foreach (var wait in OpenInk(home)) yield return wait; bench = InkBench.Current; bench.Dot(0); bench.Dot(1); bench.Dip(); Wait("the second request's strip", () => Ink.strip.front >= SaltInk.Mark - 0.01f, 60); bench.Pull(); yield return 0.2f;
        bench.Choose(SaltInk.Answer(2)); Ensure(Ink.help == Stage.Complete, "Done"); bench.Close(); yield return 0.3f;
        foreach (var wait in ToAna()) yield return wait; CardButton("ავიღებ").onClick.Invoke(); yield return 0.4f; Relaunch(); yield return 1.5f; Ensure(Ink.help == Stage.Claimed && !Ink.lift, "The lift waits at the bench: " + PlanText);
        foreach (var wait in OpenInk(home)) yield return wait; bench = InkBench.Current; bench.Mount(); bench.Dot(0); bench.Dot(1); bench.Dip(); yield return 0.3f;
        Wait("the lift", () => !Ink.strip.wet, 60); yield return 0.5f; Ensure(Ink.strip.Good && bench.Headline.StartsWith("ფერები დაშორდა"), "The lift stops at the mark and the bench says so"); foreach (var _ in Phone("ink-lift")) yield return 0.3f;
        bench.Close(); yield return 0.6f; Ensure(Lab.plan.kind == SaltPlan.Kind.None, "The plan is done"); foreach (var _ in Phone("ink-room")) yield return 0.3f;
        // The most plans there can be at once still fit their window.
        Ink.lift = false; Lab.school.valve.stage = Stage.Offered; yield return 0.4f; GameObject.Find("ჩემი გეგმა").GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.4f; foreach (var _ in Phone("ink-plans")) yield return 0.3f;
        Ensure(Lab.Imbalance() < 0.05f, "The books balance"); Note("done");
    }
}
