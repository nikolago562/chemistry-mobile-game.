using System;
using System.Collections.Generic;
using System.IO;
using ChemistryGame;
using UnityEditor;
using UnityEngine;

/// <summary>
/// HANDOFF Rework 5: one continuous first session on a fresh profile, timed: first crystals, the first choice, Nika's lent
/// lamp while the dish dries, the first jar, a school and courtyard visit, and the first purchase. A script knows where to
/// go, so its times are the shortest possible, never a newcomer's.
/// </summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check first session")]
    public static void RunFirstSession() => Run(folder => Record("first-session", FirstSession(folder), folder));

    /// <summary>What a lamp bench costs in salt: jars sold when the player stays home, and jars used when they help at school.</summary>
    private static void FirstPurchase()
    {
        var home = new SaltLab { sawCrystals = true }; int coins = 0, jars = 0;
        home.Pin(SaltLab.Idea.Fan, ref coins); home.PlaceFan();
        while (!home.Pin(SaltLab.Idea.Lamp, ref coins)) { home.jars = 1; coins += home.Sell(1); jars++; }
        var out_ = new SaltLab { sawCrystals = true, jars = 1 }; int paid = 0;
        out_.Pin(SaltLab.Idea.Fan, ref paid); out_.PlaceFan(); out_.school.wires = true;
        foreach (int cup in out_.school.Cups()) if (out_.school.Fill(cup, out_, out int pay)) { paid += pay; break; }
        out_.school.Pick(out_); paid += out_.school.Paint(out_);
        Ensure(out_.Pin(SaltLab.Idea.Lamp, ref paid) && out_.jars == 0, "One jar and a day at school buy the lamp bench");
        // Flowers from two places do not make more pictures.
        out_.jars = 5; out_.school.flowers = 6; Ensure(out_.school.Paint(out_) == 0, "Ana paints once a day, however many flowers");
        Note("lamp bench: " + jars + " jars sold at home, or 1 jar and a school visit (" + paid + " coins left)");
        Ensure(new SaltLab { sawCrystals = true }.Lent == false && home.Lent == false, "The lent set comes after the first choice and leaves with the bought bench");
    }

    private static IEnumerable<float> FirstSession(string folder)
    {
        GameSaveManager.TestDirectory = Path.Combine(folder, "first-session"); Relaunch(); yield return 1.5f; foreach (var wait in Introduced()) yield return wait;
        Start("first session"); FirstPurchase();
        foreach (var wait in Choose("მაჩვენე")) yield return wait;
        LabUI.CloseTop(); yield return 0.4f;
        foreach (var wait in WalkAndUse("filter bench", AtFilter)) yield return wait;
        var bench = SaltBench.Current;
        Put(bench, "paper", SaltBench.FunnelAt, "FIRST INPUT: filter paper"); yield return 0.3f; Put(bench, "beaker", SaltBench.StandAt, "beaker"); yield return 0.3f;
        Put(bench, "sample", SaltBench.FunnelAt, "pour the sample"); yield return 0.2f;
        Wait("filtering", () => Lab.funnel.Empty, 40); yield return 0.3f;
        Tap(bench.BeakerRect); inputs++; yield return 0.5f; if (SaltBench.Current != null) { SaltBench.Current.Close(); yield return 0.4f; }
        foreach (var wait in WalkAndUse("crystal bench", AtDishes)) yield return wait;
        bench = SaltBench.Current; Put(bench, "wide", SaltBench.Spots[1], "wide dish"); yield return 0.3f; Put(bench, "beaker", SaltBench.Spots[1], "FIRST TRANSFER"); yield return 0.3f;
        Wait("first crystals", () => Lab.sawCrystals, 60); Note("FIRST CRYSTALS"); bench.Close(); yield return 0.5f;
        Ensure(!Lab.Lent && GameObject.Find("ნიკას იარლიყი") == null, "The crystals have their moment before anything new arrives");
        foreach (var wait in WalkAndUse("the board", SaltLabRoom.PlanBoard + new Vector2(0, -0.8f))) yield return wait;
        CardButton("დავამაგრებ").onClick.Invoke(); inputs++; yield return 0.6f; Note("FIRST CHOICE");
        Ensure(Lab.Lent && !Lab.wide.Ready, "Nika's lamp arrives while the first dish still dries"); foreach (var _ in Phone("session-lent")) yield return 0.3f;

        // The wait is for the lamp now: another portion, three cups, zinc and copper.
        foreach (var wait in WalkAndUse("filter bench again", AtFilter)) yield return wait;
        bench = SaltBench.Current; Put(bench, "beaker", SaltBench.StandAt, "beaker"); yield return 0.3f; Put(bench, "sample", SaltBench.FunnelAt, "second portion"); yield return 0.2f;
        Wait("filtering", () => Lab.funnel.Empty, 60); yield return 0.3f; Tap(bench.BeakerRect); inputs++; yield return 0.5f;
        if (SaltBench.Current != null) { SaltBench.Current.Close(); yield return 0.4f; }
        foreach (var _ in Phone("session-brine")) yield return 0.3f;
        foreach (var wait in WalkAndUse("Nika's lamp", SaltLabRoom.LampAt + new Vector2(0, -1))) yield return wait;
        var lamp = LampBench.Current; Ensure(lamp != null && lamp.Tile("Magnesium") == null && lamp.Tile("Zinc") != null && !Tool("სქემები"), "The lent set has zinc and copper and keeps no designs");
        for (int i = 0; i < 3; i++)
        {
            foreach (var (tile, at) in new[] { ("Zinc", LampBench.Slot(i, false)), ("Copper", LampBench.Slot(i, true)), ("beaker", LampBench.CupAt(i)) }) { Drag(lamp.BoardRect, lamp.Tile(tile), at); inputs++; yield return 0.25f; }
            if (i == 1) { Ensure(!Lab.battery.Lit, "Two cups are not enough"); foreach (var _ in Phone("session-weak")) yield return 0.3f; }
        }
        Ensure(Lab.battery.Lit, "The player's own salt water lights the lamp: " + Lab.battery.Volts); Note("LAMP LIT, dish " + (Lab.wide.Ready ? "dry" : "still drying")); yield return 0.6f;
        foreach (var _ in Phone("session-lit")) yield return 0.3f; lamp.Close(); yield return 0.5f;
        Wait("the dish drying", () => Lab.wide.Ready, 90);
        foreach (var wait in WalkAndUse("crystal bench", AtDishes)) yield return wait;
        bench = SaltBench.Current; bench.TapDish(Lab.wide); inputs++; yield return 0.3f; bench.Pack(); inputs++; yield return 0.3f; Ensure(Lab.jars == 1, "The first jar"); Note("FIRST JAR"); bench.Close(); yield return 0.5f;
        foreach (var wait in WalkAndUse("shelf place", SaltLabRoom.ShelfSpots[1] + new Vector2(0, -0.9f))) yield return wait;
        Note("lab part: walking " + walked.ToString("0.0") + " s, waiting " + waited.ToString("0.0") + " s, " + inputs + " inputs");
        Save.Commit(); Relaunch(); yield return 1.5f;
        Ensure(Lab.Lent && Lab.battery.worked && !Lab.Built(SaltLab.Idea.Lamp) && !Lab.school.CanLight(Lab), "The lent lamp survives a relaunch and is not the player's yet");
        foreach (var _ in Phone("session-home")) yield return 0.3f;

        // Out with one jar: a light with Nika, water in the garden, flowers, Ana's picture.
        foreach (var wait in Walk("lab door", Game.Personal.ExitPosition)) yield return wait;
        yield return 0.4f; CardButton("სკოლაში").onClick.Invoke(); inputs++; yield return 1.2f;
        foreach (var wait in Talk("nika", "დიდი ნათურა")) yield return wait;
        for (int i = 0; i < 6 && Game.Dialogue.IsOpen; i++) { Game.Dialogue.Advance(); yield return 0.2f; }
        Ensure(Lab.school.wires, "Nika's wires make the bench cheaper");
        foreach (var wait in Use("hallway", LabSchool.TestAt + new Vector2(0, -1))) yield return wait;
        yield return 0.4f; var cups = SampleBench.Current; for (int i = 0; i < 4; i++) { cups.Probe(i); yield return 0.2f; }
        cups.Pour(Array.FindIndex(cups.Samples, s => SaltSchool.Suits(s) == Lab.school.Wanted)); yield return 0.6f; cups.Close(); yield return 0.5f;
        Game.Areas.Move(SchoolAreas.Courtyard); yield return 1.2f;
        foreach (var wait in UseYard("the gate", LabGarden.GateAt)) yield return wait; foreach (var wait in UseYard("tile 2", LabGarden.CellAt(2))) yield return wait;
        for (float t = 0; t < 12 && !Lab.school.garden.Full(0); t += 0.2f) yield return 0.2f; Ensure(Lab.school.garden.Full(0), "A bed is watered on the way"); Note("GARDEN BED");
        Game.Areas.Move("greenhouse"); yield return 1.2f; foreach (var wait in Use("greenhouse", LabSchool.BedsAt)) yield return wait;
        Game.Areas.Move("reading"); yield return 1.2f; foreach (var wait in Talk("ana", "დავხატოთ")) yield return wait;
        Ensure(Save.Data.chemCoins == SaltSchool.FirstLightPay + SaltSchool.FirstPicturePay, "One jar and a light: " + Save.Data.chemCoins); Note("COINS " + Save.Data.chemCoins);
        Game.Dialogue.End(); yield return 0.4f; Game.Areas.Move("classroom"); yield return 1f;
        // The board sells the lamp bench once the first improvement works.
        Ensure(Lab.fanPinned ? Lab.PlaceFan() : Lab.PlaceTube(), "The free part is built"); SaltBench.OpenPlan(); yield return 0.5f; foreach (var _ in Phone("session-board")) yield return 0.3f;
        CardButton("ვიყიდი: 45 ქიმქოინი").onClick.Invoke(); inputs++; yield return 0.6f; Note("FIRST PURCHASE");
        Ensure(Lab.lampPinned && !Lab.Lent && Lab.battery.Lit && Lab.school.CanLight(Lab) && Lab.Imbalance() < 0.05f, "The bench is bought, the lamp stays lit, and Nika can have one too");
        foreach (var _ in Phone("session-bought")) yield return 0.3f;
        lamp = LampBench.Open(); yield return 0.4f; Ensure(lamp.Tile("Magnesium") != null && Tool("სქემები"), "The bought bench brings more metals and designs"); lamp.Close(); yield return 0.4f;
        Ensure(Lab.pace.things.Count > 3, "The play times are written down: " + string.Join(", ", Lab.pace.things));
        LabUI.Root.Find("dev-times").GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.4f; foreach (var _ in Phone("session-times")) yield return 0.3f; LabUI.CloseTop(); yield return 0.3f;
        Note("total  waiting " + waited.ToString("0.0") + " s, " + inputs + " inputs");
    }
}
