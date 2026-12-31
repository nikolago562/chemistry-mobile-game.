using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Hint = ChemistryGame.Workshop.Hint;
using Item = ChemistryGame.Workshop.Item;
using Aim = ChemistryGame.Workshop.Aim;

/// <summary>Phase 7.3: a trip with the soil kit while the hub waits, its finding at the sowing, and the note with two projects.</summary>
public static partial class ConnectedLabChecks
{
    private static void SoilRules()
    {
        int light = Workshop.Light, dark = Workshop.Dark;
        // The hub leads, the trip is beside it, and either can be taken up at any time.
        var shop = HubShop(); shop.found |= Workshop.Fitted; Ensure(shop.PlansOpen && shop.Lead == Aim.Hub && shop.Other == Aim.Soil && shop.Next == Hint.Hub && shop.StepOf(Aim.Soil) == Hint.Kit, "Two projects: " + shop.Lead + " " + shop.Other);
        shop.plan = Aim.Soil; Ensure(shop.Next == Hint.Kit && shop.Other == Aim.Hub, "The other way round"); Ensure(!shop.Dig(light) && !shop.Rack(light) && !shop.Water() && shop.TakeKit() && !shop.TakeKit() && shop.Holding == Item.Kit && shop.Next == Hint.Dig, "The kit is in hand");
        Ensure(shop.Dig(dark) && !shop.Dig(dark) && shop.kit && shop.Holding == Item.DarkSoil && shop.Next == Hint.Dig, "One sample");
        // One sample gives a result of its own; the kit still has a tube.
        shop.Select(0); Ensure(!shop.Rack(dark), "Only what is in hand"); shop.Place(Item.DarkSoil); Ensure(shop.Rack(dark) && shop.Carried(Item.DarkSoil) == 0 && shop.Water() && !shop.Water(), "In its funnel"); for (int i = 0; i < 200; i++) shop.StepSoil(0.05f); Ensure(shop.known == dark && shop.Next == Hint.Dig, "Half the answer");
        var again = JsonUtility.FromJson<Workshop>(JsonUtility.ToJson(shop)); again.Settle(); Ensure(again.kit && again.dug == dark && again.known == dark && again.plan == Aim.Soil && again.Next == Hint.Dig, "Kept in the save"); shop = again;
        shop.slots = new[] { Item.FlaskA, Item.FlaskB, Item.Jar, Item.Kit }; shop.jars = 1; Ensure(shop.Dig(light) && !shop.kit && shop.slots[3] == Item.LightSoil && shop.Holding == Item.LightSoil && shop.Next == Hint.Soil, "The second takes the kit's slot"); Ensure(shop.Rack(light) && shop.Water(), "Both"); for (int i = 0; i < 200; i++) shop.StepSoil(0.05f);
        Ensure(shop.known == Workshop.Soils && shop.StepOf(Aim.Soil) == Hint.None && shop.Lead == Aim.Hub && !shop.TakeKit() && !shop.KitOut, "Found out, and the hub leads again"); Ensure(Workshop.Keeps(dark) > 2 * Workshop.Keeps(light), "They differ");
        // With no free slot the sample is in the bag, not lost.
        var full = HubShop(); full.outlets = full.jars = 1; full.slots = new[] { Item.FlaskA, Item.FlaskB, Item.Outlet, Item.Jar }; Ensure(full.TakeKit() && full.Carried(Item.Kit) == 1 && full.Dig(light) && full.Carried(Item.LightSoil) == 1 && full.Place(Item.LightSoil) && full.Rack(light), "Through the bag");
        // Each crop has the soil it does better in; an untested one is not offered.
        var bed = HubShop(); bed.planter = Workshop.Works; bed.wick = new Workshop.Strip { what = Workshop.Microfibre }; Ensure(!bed.Sow(Workshop.Loofah, dark) && bed.crop == 0, "Not tested yet"); bed.dug = bed.racked = bed.known = Workshop.Soils;
        foreach (var (crop, soil, pieces) in new[] { (Workshop.Loofah, dark, 3), (Workshop.Loofah, light, 2), (Workshop.Rubber, light, 3), (Workshop.Rubber, dark, 2), (Workshop.Rubber, 0, 2) }) { bed.loofah = bed.rubber = 0; Ensure(bed.Sow(crop, soil), "Sown"); bed.grown = 1; Ensure(bed.Harvest() && bed.loofah + bed.rubber == pieces, crop + " in " + soil + ": " + (bed.loofah + bed.rubber)); }
        // The greenhouse trip leads the way upstairs only for whoever is on it, and a broken save is put right.
        var lab = new SaltLab { workshop = HubShop() }; lab.workshop.planter = Workshop.Asked; lab.workshop.plan = Aim.Hub; Ensure(lab.workshop.Lead == Aim.Hub && SaltLead.Next(lab, 0, 0, true).at == SaltLead.Spot.Workshop, "The hub was chosen"); lab.workshop.planter = 0; Ensure(SaltLead.Next(lab, 0, 0, true).at == SaltLead.Spot.Workshop, "Not the greenhouse"); lab.workshop.shared = true; Ensure(SaltLead.Next(lab, 0, 0, true).at == SaltLead.Spot.Planter, "With the hub done, the greenhouse again"); lab.workshop.shared = false; lab.workshop.planter = Workshop.Asked; lab.workshop.TakeKit(); Ensure(SaltLead.Next(lab, 0, 0, true).at == SaltLead.Spot.Soil && SaltLead.Area(SaltLead.Spot.Soil) == "greenhouse", "With the kit, to the soil");
        var odd = HubShop(); odd.known = 3; odd.racked = 1; odd.kit = true; odd.dug = 1; odd.plan = (Aim)99; odd.bed = 9; odd.Settle(); Ensure(odd.known == 1 && odd.kit && odd.plan == Aim.None && odd.bed == 0, "Put right");
        Ensure(new Workshop().Lead == Aim.None || !new Workshop().PlansOpen, "Nothing for a beginner");
    }

    [MenuItem("Chemistry Lab/Check soil kit")]
    public static void RunSoilKit() => Run(folder => Record("soil-kit", SoilRoute(folder), folder));
    private static IEnumerable<float> SoilRoute(string folder)
    {
        Start("soil-kit"); ConnectedLab.StartInLab = false; GameSaveManager.TestDirectory = Path.Combine(folder, "soil-kit"); SaltLabRoom.ClockShift = 0; Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Card().Confirm(); Greeted(); Lab.workshop = HubShop(); Lab.workshop.found |= Workshop.Fitted; Lab.workshop.seen = true; Lab.workshop.been = 7; Save.Commit(); Relaunch(); yield return 1.5f;
        LabSchool.GoOut(Game); yield return 0.5f; Game.Areas.Move(Workshop.Area); yield return 1.2f; var shop = Lab.workshop; PlanNote Note_() => LabUI.Root.GetComponentInChildren<PlanNote>(true); var body = Game.player.GetComponent<Rigidbody2D>(); if (LabUI.AnyOpen) LabUI.CloseTop();
        foreach (var wait in Until("the note", () => Note_().gameObject.activeSelf, 4)) yield return wait; yield return 0.4f; Ensure(Note_().Shown(0) == Aim.Hub && Note_().Shown(1) == Aim.Soil, "Hub, or the trip"); foreach (var _ in Phone("soil-note")) yield return 0.1f; foreach (var _ in Phone("soil-note-16x9", 1280)) yield return 0.1f;
        Named("გეგმის დაკეცვა").onClick.Invoke(); yield return 0.4f; Ensure(shop.planShut && Note_().Shown(0) == Aim.None, "Folded"); foreach (var _ in Phone("soil-note-shut")) yield return 0.1f; Named("გეგმის დაკეცვა").onClick.Invoke(); yield return 0.3f; Named("სხვა გეგმა").onClick.Invoke(); yield return 0.4f; Ensure(shop.Next == Hint.Kit && Note_().Shown(1) == Aim.Hub, "The trip first");

        // The kit off the wall, up on foot, and past the greenhouse's two spots.
        foreach (var wait in Walk("the kit", WorkshopRoom.Instance.World(WorkshopRoom.RackUse))) yield return wait; yield return 0.3f; Ensure(TouchControls.Instance.Action != null, "The rack is used"); TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.7f; foreach (var _ in Phone("soil-rack-empty")) yield return 0.1f;
        Tap(SoilRack.Current.Tile("kit")); yield return 0.6f; Ensure(shop.kit && shop.Holding == Item.Kit && !LabUI.AnyOpen, "Taken"); foreach (var _ in Phone("soil-kit-taken")) yield return 0.1f;
        foreach (string to in new[] { Bedroom.Area, "hallway", "greenhouse" }) foreach (var wait in Through(to)) yield return wait; yield return 0.8f; Ensure(Pointer.Instance.At == SaltLead.Spot.Soil, "Upstairs the pointer knows: " + Pointer.Instance.At); foreach (var _ in Phone("soil-greenhouse")) yield return 0.1f; foreach (var _ in Phone("soil-greenhouse-16x9", 1280)) yield return 0.1f;
        foreach (int soil in new[] { Workshop.Light, Workshop.Dark })
        {
            foreach (var wait in Use("greenhouse", GreenhouseSoil.At(soil) + new Vector2(0, 0.2f))) yield return wait; yield return 0.5f; var probe = SoilProbe.Current; Ensure(probe != null, "The tube is out"); probe.Push(0.6f); yield return 0.7f; Ensure(probe.Full < 0.7f && !probe.Done, "Part of the way: " + probe.Full); probe.Push(0); yield return 0.5f; Ensure(!probe.Done, "Half a tube is no sample"); probe.Push(1); if (soil == Workshop.Dark) foreach (var _ in Phone("soil-probe-dark")) yield return 0.1f;
            foreach (var wait in Until("a full tube", () => probe.Full >= 1, 4)) yield return wait; probe.Push(0); foreach (var wait in Until("the sample", () => probe.Done, 3)) yield return wait; yield return 0.3f; foreach (var _ in Phone("soil-sample-" + soil)) yield return 0.1f; LabUI.CloseTop(); yield return 0.4f;
        }
        Ensure(shop.dug == Workshop.Soils && !shop.kit && Pointer.Instance != null, "Both"); Save.Commit(); Relaunch(); yield return 1.5f; shop = Lab.workshop; Ensure(shop.Sample(Workshop.Light) && shop.Sample(Workshop.Dark) && shop.Next == Hint.Soil, "Still there after a relaunch");

        // Down again: both samples, the same water.
        LabSchool.GoOut(Game); yield return 0.5f; Game.Areas.Move(Workshop.Area); yield return 1; if (LabUI.AnyOpen) LabUI.CloseTop(); foreach (var wait in Use(Workshop.Area, WorkshopRoom.RackUse)) yield return wait; yield return 0.6f; var rack = SoilRack.Current;
        Drag(rack.BoardRect, rack.Tile("sample"), SoilRack.FunnelAt(0)); yield return 0.4f; foreach (var _ in Phone("soil-rack-one")) yield return 0.1f; Tap(rack.Tile("sample")); yield return 0.4f; Ensure(shop.racked == Workshop.Soils, "Side by side"); foreach (var _ in Phone("soil-rack-both")) yield return 0.1f; Tap(rack.Tile("water")); yield return 1.4f; foreach (var _ in Phone("soil-rack-runs")) yield return 0.1f;
        foreach (var wait in Until("the result", () => shop.known == Workshop.Soils, 9)) yield return wait; yield return 0.4f; foreach (var _ in Phone("soil-rack-done")) yield return 0.1f; foreach (var _ in Phone("soil-rack-done-16x9", 1280)) yield return 0.1f; LabUI.CloseTop(); yield return 0.6f; Ensure(Note_().Shown(0) == Aim.Hub, "Back to the hub");

        // The finding at the planter, and the uses of a crop before it is sown.
        shop.planter = Workshop.Works; shop.wick = new Workshop.Strip { what = Workshop.Microfibre }; Game.Areas.Move("greenhouse"); yield return 1; foreach (var wait in Use("greenhouse", GreenhousePlanter.At + new Vector2(0, -0.8f))) yield return wait; yield return 0.6f; foreach (var _ in Phone("soil-sow")) yield return 0.1f; Named("ლუფა").onClick.Invoke(); yield return 0.6f; foreach (var _ in Phone("soil-bed")) yield return 0.1f; Named(GreenhouseSoil.Name(Workshop.Dark)).onClick.Invoke(); yield return 0.5f;
        Ensure(shop.crop == Workshop.Loofah && shop.bed == Workshop.Dark && !LabUI.AnyOpen, "Sown in the dark soil"); shop.grown = 1; yield return 0.4f; foreach (var wait in Use("greenhouse", GreenhousePlanter.At + new Vector2(0, -0.8f))) yield return wait; yield return 0.4f; Ensure(shop.loofah == 3, "One more: " + shop.loofah); foreach (var _ in Phone("soil-harvest")) yield return 0.1f; Note("done");
    }
}
