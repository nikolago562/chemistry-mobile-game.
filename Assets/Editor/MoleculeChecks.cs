using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Aim = ChemistryGame.Workshop.Aim;
using Hint = ChemistryGame.Workshop.Hint;
using Item = ChemistryGame.Workshop.Item;
using Kind = ChemistryGame.Workshop.Kind;

/// <summary>Phase 7.4: two rubber bands from the oven to the molecular room, the model, the seal that follows from them, and the two science clips.</summary>
public static partial class ConnectedLabChecks
{
    private static void RubberRules()
    {
        int raw = Workshop.Raw, springy = Workshop.Springy, hard = Workshop.Ebonite;
        void Cook(Workshop s) { for (int i = 0; i < 80; i++) s.Step(0.1f); }
        // Shut until the hub has fed three lines; the bands are for comparing, and nobody bakes a seal by guessing.
        var shop = HubShop(); Ensure(!shop.ChamberCalls && !shop.Bake(raw, false) && shop.StepOf(Aim.Rubber) == Hint.None, "Shut before the hub"); shop.found |= Workshop.Fitted; shop.Add(Kind.Hub); shop.shared = true;
        Ensure(shop.StepOf(Aim.Rubber) == Hint.Bake && shop.Other == Aim.Rubber && !shop.Bake(springy, true), "Open, beside another project: " + shop.Lead + " " + shop.Other); shop.plan = Aim.Rubber; Ensure(shop.Next == Hint.Bake, "And it can lead");
        Ensure(shop.Bake(raw, false) && !shop.Bake(springy, false) && !shop.TakeOut(), "One at a time"); shop.Step(3); Ensure(!shop.Ready, "Not yet");
        var again = JsonUtility.FromJson<Workshop>(JsonUtility.ToJson(shop)); again.Settle(); Ensure(again.baking == raw && Near(again.baked, shop.baked), "Goes on after a relaunch"); shop = again; Cook(shop); Ensure(shop.Ready && shop.TakeOut() && shop.Holding == Item.RawBand && !shop.CanBake(raw, false) && shop.Next == Hint.Bake, "The first band is in hand");
        Ensure(shop.Bake(springy, false), "The second"); Cook(shop); Ensure(shop.TakeOut() && shop.Next == Hint.Chamber && shop.Carried(Item.RawBand) == 1 && shop.Carried(Item.SpringyBand) == 1, "Two bands, for the room");
        // Real bands, then the model: either alone is not yet an answer.
        Ensure(shop.Clamp() && shop.clamps[0] == springy && shop.Carried(Item.SpringyBand) == 0 && !shop.Clamp() && shop.Place(Item.RawBand) && shop.Clamp() && shop.LetGo() && !shop.LetGo() && !shop.Compared && shop.Next == Hint.Chamber, "Both were pulled"); shop.modelled = true; Ensure(shop.Compared && shop.Next == Hint.Gasket, "With the model it is an answer");
        Ensure(Workshop.LikeModel(0) == raw && Workshop.LikeModel(1) == springy && Workshop.LikeModel(3) == springy && Workshop.LikeModel(4) == hard && Workshop.Stays(raw) > 0.3f && Workshop.Stays(springy) == 0 && Workshop.Stretch(springy, 1) > 0.8f && Workshop.Stretch(hard, 1) < 0.1f, "Loose, tied, and tied too often");
        // A wrong seal costs nothing but the try; the right one opens the last part of the wheel and leaves gentle settings alone.
        float before = shop.LineRate(1); Ensure(shop.Bake(hard, true), "A seal of the player's choice"); Cook(shop); Ensure(shop.TakeOut() && shop.gasket == hard && shop.Holding == Item.Gasket && shop.Next == Hint.Refit && !shop.Bake(springy, true), "One seal in hand"); shop.Select(0); Ensure(!shop.FitSeal(), "Only what is in hand"); shop.Place(Item.Gasket); Ensure(shop.FitSeal() && Near(shop.LineRate(1), before) && shop.Next == Hint.Gasket && !shop.CanBake(hard, true), "Too hard, and the hub is as before");
        Ensure(shop.Bake(springy, true), "Another try"); Cook(shop); Ensure(shop.TakeOut() && shop.FitSeal() && Near(shop.LineRate(1), before * 1.5f) && Near(shop.LineRate(0.75f), Workshop.ValveRate * 0.75f) && Near(shop.LineRate(0.3f), Workshop.ValveRate * 0.3f) && shop.StepOf(Aim.Rubber) == Hint.None, "Springs back, and stronger at full: " + shop.LineRate(1));
        // A third band swaps with one already pulled, and comes back to the player.
        Ensure(shop.Bake(hard, false), "The third band"); Cook(shop); Ensure(shop.TakeOut() && shop.Clamp() && shop.clamps[1] == hard && shop.Carried(Item.RawBand) == 1, "Swapped");
        Ensure(shop.FirstClip(ScienceClip.Bridges) && !shop.FirstClip(ScienceClip.Bridges) && shop.HasClip(ScienceClip.Bridges) && !shop.HasClip(ScienceClip.Filter), "Plays by itself once");
        // The hub shares a short supply by the stronger rates too, and loses nothing.
        var flow = HubShop(); flow.shared = true; flow.hubSeal = springy; var hub = flow.Add(Kind.Hub); Table_(flow, hub); hub.mix.water = 60; hub.flow[0] = hub.flow[1] = 1; var bowl = flow.tables.Find(x => x.kind == Kind.Mold); flow.Step(0.5f); float half = Workshop.ValveRate * 1.5f * 0.5f; Ensure(Near(hub.mix.water, 60 - 2 * half) && Near(bowl.mix.water, half), "Both lines at the stronger rate, and what left arrived: " + hub.mix.water + " " + bowl.mix.water);
        hub.mix.water = 10; float was = bowl.mix.water; flow.Step(0.5f); Ensure(Near(hub.mix.water, 0) && Near(bowl.mix.water, was + 5), "A short supply is shared evenly: " + hub.mix.water + " " + bowl.mix.water);
        var odd = new Workshop { bands = 255, clamps = null, baking = 9, baked = 3, gasket = 7, hubSeal = -1, pulled = 255 }; odd.Settle(); Ensure(odd.bands == 14 && odd.clamps.Length == 2 && odd.baking == 0 && odd.gasket == 0 && odd.hubSeal == 0 && odd.pulled == 14, "Put right");
    }
    /// <summary>A hub with a line to the mold and one to the dish.</summary>
    private static void Table_(Workshop shop, Workshop.Table hub)
    {
        Workshop.Table source = shop.tables[0], filter = shop.tables[1], dish = shop.tables.Find(t => t.kind == Kind.Dish), mold = shop.tables.Find(t => t.kind == Kind.Mold);
        Ensure(shop.Store(filter) && shop.Move(source, 1, 4) && shop.Move(hub, 6, 4) && shop.Move(dish, 12, 1) && shop.Connect(source, hub) && shop.Connect(hub, mold) && shop.Connect(hub, dish, 1), "A working hub");
    }

    [MenuItem("Chemistry Lab/Check molecular room")]
    public static void RunMolecules() => Run(folder => Record("molecules", MoleculeRoute(folder), folder));
    private static IEnumerable<float> MoleculeRoute(string folder)
    {
        Start("molecules"); ConnectedLab.StartInLab = false; GameSaveManager.TestDirectory = Path.Combine(folder, "molecules"); SaltLabRoom.ClockShift = 0; Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Card().Confirm(); Greeted(); Lab.workshop = HubShop(); var shop = Lab.workshop; shop.found |= Workshop.Fitted; shop.seen = true; shop.mounted = shop.shared = true;
        Table_(shop, shop.Add(Kind.Hub)); var filter = shop.Add(Kind.Filter); filter.sand = 20; filter.mix = new SaltMix(40, 4, 0); filter.top = new SaltMix(20, 2, 2); shop.plan = Aim.Rubber; Save.Commit(); Relaunch(); yield return 1.5f;
        LabSchool.GoOut(Game); yield return 0.5f; Game.Areas.Move(Workshop.Area); yield return 1.2f; shop = Lab.workshop; if (LabUI.AnyOpen) LabUI.CloseTop(); foreach (var wait in Until("the news", () => shop.chamberSeen, 4)) yield return wait; foreach (var _ in Phone("mol-news")) yield return 0.1f;

        // An older result gets its short explanation once, then on request.
        filter = shop.tables.Find(t => t.kind == Kind.Filter); WorkshopTable.Open(filter); yield return 0.8f; Ensure(ScienceClip.Current != null && shop.HasClip(ScienceClip.Filter), "Plays with the result"); yield return 2.4f; foreach (var _ in Phone("mol-clip-filter")) yield return 0.1f; Named("ახსნა").onClick.Invoke(); yield return 0.3f; Ensure(ScienceClip.Current == null, "Put away"); LabUI.CloseTop(); yield return 0.4f;
        WorkshopTable.Open(filter); yield return 0.6f; Ensure(ScienceClip.Current == null, "Not by itself again"); Named("ახსნა ისევ").onClick.Invoke(); yield return 0.3f; Ensure(ScienceClip.Current != null, "But on request"); LabUI.CloseTop(); yield return 0.4f;

        // Two bands from the furnace.
        foreach (var wait in Use(Workshop.Area, WorkshopRoom.OvenUse)) yield return wait; yield return 0.6f; var oven = RubberOven.Current; Ensure(oven != null, "The furnace"); foreach (var _ in Phone("mol-oven")) yield return 0.1f;
        Tap(oven.Tile("band")); yield return 1.5f; foreach (var _ in Phone("mol-oven-bakes")) yield return 0.1f; foreach (var wait in Until("a baked band", () => shop.Ready, 8)) yield return wait; yield return 0.2f; Tap(oven.Tile("take")); yield return 0.3f; Drag(oven.BoardRect, oven.Tile("pinch"), RubberOven.DishAt); yield return 0.3f; foreach (var _ in Phone("mol-oven-sulfur")) yield return 0.1f;
        Tap(oven.Tile("band")); yield return 0.3f; shop.baked = 0.98f; yield return 0.6f; Tap(oven.Tile("take")); yield return 0.3f; Ensure(shop.bands == 6 && shop.Next == Hint.Chamber, "Two bands"); LabUI.CloseTop(); yield return 0.5f; Save.Commit();

        // Down on foot, both bands together, and let go.
        foreach (var wait in Through(Workshop.Chamber)) yield return wait; yield return 0.5f; foreach (var _ in Phone("mol-room")) yield return 0.1f; foreach (var _ in Phone("mol-room-16x9", 1280)) yield return 0.1f;
        foreach (var wait in Use(Workshop.Chamber, MoleculeRoom.Use)) yield return wait; yield return 0.6f; var bench = MoleculeBench.Current; Ensure(bench != null, "The chamber"); Drag(bench.BoardRect, bench.Tile("band"), MoleculeBench.ClampAt(0) + new Vector2(0, -60)); yield return 0.4f; Tap(bench.Tile("band")); yield return 0.4f; Ensure(shop.clamps[0] != 0 && shop.clamps[1] != 0, "Both are in"); foreach (var _ in Phone("mol-bands")) yield return 0.1f;
        bench.PullTo(1); foreach (var wait in Until("a long pull", () => bench.Held, 4)) yield return wait; foreach (var _ in Phone("mol-bands-pulled")) yield return 0.1f; bench.PullTo(0); foreach (var wait in Until("both let go", () => shop.pulled == 6, 3)) yield return wait; yield return 3.4f; Ensure(ScienceClip.Current != null, "Its own explanation"); foreach (var _ in Phone("mol-clip-bridges")) yield return 0.1f; Named("ახსნა").onClick.Invoke(); yield return 0.3f; foreach (var _ in Phone("mol-bands-after")) yield return 0.1f;

        // The model: loose, then tied.
        bench.PullTo(1); foreach (var wait in Until("the loose model", () => bench.Held, 4)) yield return wait; bench.PullTo(0); yield return 0.8f; Ensure(!shop.modelled, "Without bridges it is no answer"); foreach (var _ in Phone("mol-model-loose")) yield return 0.1f;
        foreach (int spot in new[] { 1, 4, 5 }) { Named("ხიდი " + spot).onClick.Invoke(); yield return 0.15f; } bench.PullTo(1); foreach (var wait in Until("the tied model", () => bench.Held, 4)) yield return wait; foreach (var _ in Phone("mol-model-pulled")) yield return 0.1f; bench.PullTo(0); foreach (var wait in Until("the finding", () => shop.modelled, 3)) yield return wait; yield return 0.3f; foreach (var _ in Phone("mol-model-done")) yield return 0.1f; foreach (var _ in Phone("mol-model-done-16x9", 1280)) yield return 0.1f; bench.GetComponentsInChildren<Button>().First(x => x.GetComponentInChildren<TMPro.TMP_Text>()?.text == "რა მოდელია?").onClick.Invoke(); yield return 0.6f; foreach (var _ in Phone("mol-model-note")) yield return 0.1f; LabUI.CloseTop(); yield return 0.4f; LabUI.CloseTop(); yield return 0.4f;

        // Back up through the same doorway, and still known after a relaunch.
        foreach (var wait in Through(Workshop.Area)) yield return wait; Ensure(Vector2.Distance(Game.player.transform.position, WorkshopRoom.Instance.World(new Vector2(WorkshopRoom.ChamberDoor, -4.5f))) < 2, "Beside the doorway"); foreach (var _ in Phone("mol-doorway")) yield return 0.1f; Save.Commit(); Relaunch(); yield return 1.5f; shop = Lab.workshop; Ensure(shop.Compared && shop.Next == Hint.Gasket && shop.HasClip(ScienceClip.Bridges), "Kept");
        LabSchool.GoOut(Game); yield return 0.4f; Game.Areas.Move(Workshop.Area); yield return 1; foreach (var wait in Use(Workshop.Area, WorkshopRoom.OvenUse)) yield return wait; yield return 0.5f; oven = RubberOven.Current; Tap(oven.Tile("pinch")); yield return 0.2f; Tap(oven.Tile("seal")); yield return 0.3f; foreach (var _ in Phone("mol-seal-bakes")) yield return 0.1f; shop.baked = 0.98f; yield return 0.6f; Tap(oven.Tile("take")); yield return 0.3f; LabUI.CloseTop(); yield return 0.4f; Ensure(shop.Next == Hint.Refit && shop.Holding == Item.Gasket, "The seal is in hand");
        var hub = shop.tables.Find(t => t.kind == Kind.Hub); hub.mix.water = 100; WorkshopTable.Open(hub); yield return 0.6f; foreach (var _ in Phone("mol-hub-leaks")) yield return 0.1f; Tap(WorkshopTable.Current.Tile("gasket")); yield return 0.3f; WorkshopTable.Current.TurnLine(0, 1); yield return 0.3f; Ensure(shop.hubSeal == Workshop.Springy && shop.pipes.Exists(p => p.strength > 1.3f), "A stronger line"); foreach (var _ in Phone("mol-hub-sealed")) yield return 0.1f; Note("done");
    }
}
