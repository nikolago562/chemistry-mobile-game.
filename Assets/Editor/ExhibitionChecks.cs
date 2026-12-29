using System.Collections.Generic;
using System.IO;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Demo = ChemistryGame.Workshop.Demo;
using Kind = ChemistryGame.Workshop.Kind;
using Way = ChemistryGame.SaltLead.Spot;

/// <summary>The judged exhibition: its rules, and one visit with the suggested project, a freely chosen one, two mistakes and two relaunches.</summary>
public static partial class ConnectedLabChecks
{
    private static void FairRules()
    {
        Demo Perform(int project) { var one = new Demo { project = project }; one.Hold(true); while (one.level < 0.7f) one.Step(0.05f); one.Hold(false); while (!one.Asks) one.Step(0.05f); one.Say(0); return one; }
        var shop = new Workshop(); shop.Settle(); Ensure(!shop.AnyShow && !shop.Invites, "Nothing to show yet");
        shop.rooms = 3; shop.taken = 3; shop.found = 127; Ensure(shop.CanShow(Workshop.ShowGas) && !shop.CanShow(Workshop.ShowPlanter), "Gas can be shown without the planter or the ink story");
        shop.planter = Workshop.Works; shop.sown = 1; shop.crop = Workshop.Loofah; Ensure(shop.Invites, "The planter is suggested"); shop.grown = 1; Ensure(!shop.Invites, "But a ripe crop comes first");

        // Too much spills and is filled again; a wrong line plays it once more; neither costs anything.
        var demo = new Demo(); Ensure(shop.Award(demo) == Workshop.NoAward && !demo.Say(0), "No award without a demonstration");
        demo.Hold(true); demo.Step(0.5f); demo.Hold(false); Ensure(!demo.worked && !demo.spilled, "Too little: go on"); demo.Hold(true); for (int i = 0; i < 60; i++) demo.Step(0.05f); Ensure(demo.spilled && !demo.held, "Too much spills"); demo.Hold(true); Ensure(!demo.held && demo.Refill() && !demo.Refill() && demo.level == 0, "Filled again");
        demo.Hold(true); while (demo.level < 0.7f) demo.Step(0.05f); demo.Hold(false); Ensure(demo.worked && !demo.Say(0), "It works, and is seen first"); while (!demo.Asks) demo.Step(0.05f);
        Ensure(!demo.Say(1) && !demo.Asks && demo.run == 0 && !demo.done, "A wrong line: look again"); while (!demo.Asks) demo.Step(0.05f); Ensure(!demo.Say(1) && demo.Asks && demo.Say(0) && demo.done, "And corrected");

        int coins = 1000; Ensure(shop.Award(demo) == 0 && shop.medal == 1 && shop.Award(demo) == Workshop.NoAward && shop.Award(Perform(0)) == Workshop.NoAward && shop.medal == 1, "One medal, once");
        Ensure(!shop.BuyPerk(Workshop.Tank, ref coins) && !shop.Pick(3) && !shop.Pick(0) && shop.Pick(Workshop.Drip) && !shop.Pick(Workshop.Tank) && shop.medal == 2 && shop.PerHarvest == 3, "One upgrade");
        Ensure(shop.Award(Perform(Workshop.ShowGas)) == Workshop.ShowPay && shop.Award(Perform(Workshop.ShowGas)) == Workshop.NoAward && shop.Award(Perform(Workshop.ShowJoint)) == Workshop.NoAward && shop.medal == 2, "Another project pays once; an unfinished one never");
        var back = JsonUtility.FromJson<Workshop>(JsonUtility.ToJson(shop)); back.Settle(); Ensure(back.medal == 2 && back.showed == 3 && back.HasPerk(Workshop.Drip) && !back.Pick(Workshop.Tank) && back.Award(Perform(0)) == Workshop.NoAward, "Kept in the save");

        // The workshop's own way to all three.
        Ensure(shop.BuyPerk(Workshop.DoubleForm, ref coins) && !shop.BuyPerk(Workshop.DoubleForm, ref coins) && coins == 1000 - Workshop.PerkPrice && shop.BuyPerk(Workshop.Tank, ref coins), "For coins too"); coins = Workshop.PerkPrice - 1;
        var mold = new Workshop.Table { kind = Kind.Mold, cast = true, wet = 0.6f, hard = 1 }; int holders = shop.holders; Ensure(shop.Release(mold) == Workshop.Cast.Good && shop.holders == holders + 2, "Two from one cast");
        var home = new Workshop { planter = Workshop.Works, perks = Workshop.Drip | Workshop.DoubleForm }; Ensure(!home.BuyPerk(Workshop.Tank, ref coins) && coins == Workshop.PerkPrice - 1, "Not without the coins"); home.perks = Workshop.AllPerks; Ensure(home.Award(Perform(0)) == Workshop.PerkPrice && home.medal == 2, "With nothing left to pick the medal pays");
    }

    [MenuItem("Chemistry Lab/Check workshop exhibition")]
    public static void RunExhibition() => Run(folder => Record("exhibition", ExhibitionRoute(folder), folder));
    private static IEnumerable<float> ExhibitionRoute(string folder)
    {
        Start("exhibition"); GameSaveManager.TestDirectory = Path.Combine(folder, "exhibition"); SaltLabRoom.ClockShift = 0; Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Card().Confirm();
        foreach (var wait in Until("the first choice", () => WorkshopRoom.Inside && LabUI.AnyOpen, 8)) yield return wait; Named(WorkshopRoom.Name(Kind.Dish)).onClick.Invoke(); yield return 0.6f;
        var shop = Lab.workshop; shop.taken = 3; shop.found = 127; shop.been = 7; shop.walked = 7; shop.built = true; shop.notes = 1; shop.planter = Workshop.Works; shop.wick = new Workshop.Strip { what = Workshop.Microfibre }; shop.switches = 1; shop.shared = shop.chamberSeen = true; shop.Sow(Workshop.Loofah); yield return 1;

        IEnumerable<float> Visit() { LabSchool.GoOut(Game); yield return 1; Game.Areas.Move("exhibition"); yield return 1.2f; }
        IEnumerable<float> Stage() { foreach (var wait in Use("exhibition", WorkshopFair.StageUse + new Vector2(0, -0.6f))) yield return wait; yield return 0.6f; }
        IEnumerable<float> Pour(float until) { var on = ShowBench.Current; on.Hold(true); foreach (var wait in Until("the mark", () => on.Now.level >= until || on.Now.spilled, 6)) yield return wait; on.Hold(false); yield return 0.2f; }
        IEnumerable<float> Asked() { var on = ShowBench.Current; foreach (var wait in Until("the question", () => on.Now.Asks, 8)) yield return wait; yield return 0.3f; }
        void Say(int line) => Named("სიტყვა " + line).onClick.Invoke();

        // The suggested project, with a spill and a wrong line on the way.
        foreach (var wait in Visit()) yield return wait; Ensure(Lead == Way.Stage, "The stage is suggested: " + Lead); foreach (var _ in Phone("show-hall")) yield return 0.1f;
        foreach (var wait in Stage()) yield return wait; Ensure(shop.invited && Lead != Way.Stage, "Suggested once"); foreach (var _ in Phone("show-choice")) yield return 0.1f; foreach (var _ in Phone("show-choice-16x9", 1280)) yield return 0.1f;
        Named(ShowBench.NameOf(0)).onClick.Invoke(); yield return 1; var bench = ShowBench.Current; Ensure(bench != null, "On stage"); foreach (var _ in Phone("show-planter")) yield return 0.1f;
        foreach (var wait in Pour(2)) yield return wait; Ensure(bench.Now.spilled && bench.Headline.Contains("გადმოიღვარა"), "It spills: " + bench.Headline); foreach (var _ in Phone("show-planter-spill")) yield return 0.1f; bench.Refill(); yield return 0.3f;
        foreach (var wait in Pour(0.68f)) yield return wait; Ensure(bench.Now.worked, "Let go in the green"); foreach (var wait in Asked()) yield return wait; foreach (var _ in Phone("show-planter-lines")) yield return 0.1f; foreach (var _ in Phone("show-planter-lines-16x9", 1280)) yield return 0.1f;
        Say(1); yield return 0.3f; Ensure(!bench.Now.Asks && shop.medal == 0, "Look again"); foreach (var wait in Asked()) yield return wait; Ensure(!Named("სიტყვა 1").interactable, "That line is out"); Say(0); yield return 0.5f; Ensure(shop.medal == 1 && shop.Showed(0), "The medal"); foreach (var _ in Phone("show-medal")) yield return 0.1f;

        // Closed before picking, and the game too: the prize waits, once.
        LabUI.CloseTop(); yield return 0.5f; Relaunch(); yield return 1.5f; shop = Lab.workshop; Ensure(shop.medal == 1 && shop.perks == 0, "The prize waits");
        foreach (var wait in Visit()) yield return wait; foreach (var wait in Stage()) yield return wait; foreach (var _ in Phone("show-prize")) yield return 0.1f; foreach (var _ in Phone("show-prize-16x9", 1280)) yield return 0.1f; Named(ShowBench.Perks[2].name).onClick.Invoke(); yield return 0.5f; Ensure(shop.perks == Workshop.Tank && shop.medal == 2, "The tank");

        // A project of the player's own choice, and a second time for fun. The others are looked at too.
        int coins = Save.Data.chemCoins;
        for (int again = 0; again < 2; again++)
        {
            foreach (var wait in Stage()) yield return wait; Named(ShowBench.NameOf(1)).onClick.Invoke(); yield return 0.9f; bench = ShowBench.Current; bench.Hold(true); foreach (var wait in Until("tilting", () => bench.Now.level > 0.68f, 6)) yield return wait; if (again == 0) foreach (var _ in Phone("show-gas")) yield return 0.02f; if (bench.Now.spilled) { bench.Refill(); foreach (var wait in Pour(0.68f)) yield return wait; } bench.Hold(false);
            foreach (var wait in Asked()) yield return wait; if (again == 0) foreach (var _ in Phone("show-gas-lines")) yield return 0.1f; Say(0); yield return 0.4f; Ensure(Save.Data.chemCoins == coins + Workshop.ShowPay, "Paid once: " + (Save.Data.chemCoins - coins)); LabUI.CloseTop(); yield return 0.6f;
        }
        foreach (int project in new[] { Workshop.ShowJoint, Workshop.ShowTubes })
        {
            foreach (var wait in Stage()) yield return wait; Named(ShowBench.NameOf(project)).onClick.Invoke(); yield return 0.9f; foreach (var wait in Pour(0.68f)) yield return wait; foreach (var wait in Asked()) yield return wait; foreach (var _ in Phone("show-project-" + project)) yield return 0.1f; foreach (var _ in Phone("show-project-" + project + "-16x9", 1280)) yield return 0.1f; Say(0); yield return 0.4f; LabUI.CloseTop(); yield return 0.6f;
        }
        Ensure(Object.FindAnyObjectByType<WorkshopFair>().Standing == 4, "All four stay in the hall"); foreach (var _ in Phone("show-hall-full")) yield return 0.1f;

        // After another launch the prize opens its experiment, and the rest can be bought.
        Relaunch(); yield return 1.5f; shop = Lab.workshop; Ensure(shop.HasPerk(Workshop.Tank) && shop.medal == 2 && shop.showed == 15, "All kept"); Game.Areas.Move(Workshop.Area); yield return 1; shop.jars = 2;
        WorkshopTable.Open(shop.tables.Find(t => t.kind == Kind.Reactor)); yield return 1; var gas = WorkshopTable.Current; Drag(gas.BoardRect, gas.Tile("float"), gas.PlaceFor("float")); yield return 2.4f; Ensure(shop.jars == 1 && (shop.found & Workshop.Afloat) != 0, "Bubbles float on the gas"); foreach (var _ in Phone("show-float")) yield return 0.1f; LabUI.CloseTop(); yield return 0.6f;
        Save.Data.chemCoins = 500; WorkshopLayout.Open(0); yield return 0.8f; CardButton("+ მაგიდა").onClick.Invoke(); yield return 0.5f; foreach (var _ in Phone("show-store")) yield return 0.1f; foreach (var _ in Phone("show-store-16x9", 1280)) yield return 0.1f; Named("ხელსაწყოები").onClick.Invoke(); yield return 0.5f; foreach (var _ in Phone("show-tools")) yield return 0.1f;
        Ensure(!Named(ShowBench.Perks[2].name).interactable, "Not twice"); Named(ShowBench.Perks[1].name).onClick.Invoke(); yield return 0.4f; Ensure(shop.HasPerk(Workshop.DoubleForm) && Save.Data.chemCoins == 500 - Workshop.PerkPrice, "Bought in the workshop"); Note("done");
    }
}
