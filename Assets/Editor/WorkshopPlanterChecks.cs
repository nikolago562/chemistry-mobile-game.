using System.Collections.Generic;
using System.IO;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Hint = ChemistryGame.Workshop.Hint;
using Kind = ChemistryGame.Workshop.Kind;
using Way = ChemistryGame.SaltLead.Spot;

/// <summary>Phase 6.1: the greenhouse planter, from the gas room to water climbing by itself.</summary>
public static partial class ConnectedLabChecks
{
    private static void PlanterRules()
    {
        const int C = Workshop.Cotton, W = Workshop.Wool, M = Workshop.Microfibre;
        var lab = new SaltLab(); var shop = lab.workshop = new Workshop { rooms = 3, been = 7, taken = 3, found = Workshop.Fitted | Workshop.Gas }; shop.Settle(); shop.Choose(Kind.Dish);
        Ensure(!shop.Calls && !shop.Ask() && shop.Add(Kind.Strips) == null && SaltLead.Next(lab, 0, 0, true).at == Way.Workshop, "Not before the gas was tried");
        shop.found |= Workshop.Candle; Ensure(shop.Next == Hint.Greenhouse && SaltLead.Next(lab, 0, 0, true).at == Way.Planter, "Then the greenhouse calls, also from a lab where nothing was made");
        Ensure(shop.Ask() && !shop.Ask() && shop.Next == Hint.Strips && SaltLead.Next(lab, 0, 0, true).at == Way.Workshop, "And sends the player back down");
        int coins = 999; var table = shop.Add(Kind.Strips); Ensure(table != null && shop.Add(Kind.Strips) == null && !shop.Buy(Kind.Strips, ref coins) && !shop.PourIn(table) && shop.Next == Hint.Wick, "One table, free");
        bool Works(int what, bool folded)
        {
            shop.Drain(table); Ensure(!shop.Dip(table) && !shop.Fold(table, 0) && shop.Hang(table, 0, what) && !shop.Hang(table, 0, what) && !shop.Dip(table) && shop.Hang(table, 1, W), "Two strips"); if (folded) Ensure(shop.Fold(table, 0), "Folded");
            Ensure(shop.Dip(table) && !shop.Dip(table), "Into the water"); Run(shop, 2); Ensure(Workshop.Climbing(table) && !shop.Hang(table, 0, W) && !shop.Fold(table, 0) && !Workshop.Lifts(table, 0) && !shop.Store(table), "Left alone while it climbs"); Run(shop, 7);
            return Workshop.Lifts(table, 0);
        }
        shop.holders = 1; Ensure(!Works(C, false) && !shop.FitWick(table, 0) && !Works(W, true), "Cotton falls short, and wool even folded"); Ensure(Works(C, true) && Works(M, false), "Folding it helps, and so does another cloth");
        shop.holders = 0; Ensure(shop.Next == Hint.Cast && !shop.FitWick(table, 0), "It wants a holder"); shop.holders = 1; Ensure(shop.Next == Hint.Wick && !shop.FitWick(table, 1) && !shop.Install() && shop.FitWick(table, 0) && shop.holders == 0 && shop.Next == Hint.Install && SaltLead.Next(lab, 0, 0, true).at == Way.Planter, "The one that works goes in");
        string saved = JsonUtility.ToJson(shop); var copy = JsonUtility.FromJson<Workshop>(saved); copy.Settle(); Ensure(JsonUtility.ToJson(copy) == saved && copy.wick.what == M, "It survives a save");
        Ensure(shop.Install() && !shop.Install() && shop.Next == Hint.Sow && SaltLead.Next(lab, 0, 0, true).at == Way.Planter && shop.Sow(Workshop.Rubber) && shop.Next == Hint.Build && SaltLead.Next(lab, 0, 0, true).at == Way.Stage && (shop.invited = true) && SaltLead.Next(lab, 0, 0, true).at == Way.Workshop, "At work, a first crop, and the stand is next"); shop.Drain(table); Ensure(shop.Store(table) && shop.Add(Kind.Strips) != null, "The table comes back free");
        var old = JsonUtility.FromJson<Workshop>("{\"rooms\":3,\"lastId\":1,\"taken\":2,\"found\":127,\"built\":true,\"notes\":31,\"tables\":[{\"id\":1,\"kind\":0,\"x\":2,\"y\":4}]}"); old.Settle(); Ensure(old.tables[0].strips.Length == 2 && old.planter == 0 && old.Next is Hint.Greenhouse or Hint.Door, "A finished Chapter 5 save gets the project");
    }

    [MenuItem("Chemistry Lab/Check workshop planter")]
    public static void RunWorkshopPlanter() => Run(folder => Record("workshop-planter", PlanterRoute(folder), folder));
    private static IEnumerable<float> PlanterRoute(string folder)
    {
        Start("workshop-planter"); GameSaveManager.TestDirectory = Path.Combine(folder, "workshop-planter"); Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Card().Confirm();
        foreach (var wait in Until("the first choice", () => WorkshopRoom.Inside && LabUI.AnyOpen, 8)) yield return wait; Named(WorkshopRoom.Name(Kind.Dish)).onClick.Invoke(); yield return 0.6f;
        var shop = Lab.workshop; shop.taken = 3; shop.found = 127; shop.been = 7; yield return 0.8f; Ensure(shop.rooms == 3 && shop.Next == Hint.Greenhouse && Lab.packed == 0, "The gas was tried, nothing made upstairs"); foreach (var _ in Phone("planter-hint")) yield return 0.1f;

        // Up through the lab, and on foot through the hall: the way the arrow points.
        Game.Areas.Move("classroom"); yield return 1.2f; Ensure(Game.Personal.Inside && Lab.Making && Lead == Way.Planter && LabSchool.Open, "In the lab the greenhouse leads: " + Lead); yield return 8.5f; Ensure(Pointer.Instance.Arrow && Pointer.Instance.Words != "", "And the teacher says so"); foreach (var _ in Phone("planter-upstairs")) yield return 0.1f;
        LabSchool.GoOut(Game); yield return 1.4f; foreach (var wait in Walk("the greenhouse", Pointer.Instance.Target)) yield return wait; yield return 1.2f; Ensure(Game.Areas.Current == "greenhouse", "Through the door the glow is at: " + Game.Areas.Current);
        foreach (var wait in Walk("the seedlings", Pointer.Instance.Target)) yield return wait; yield return 0.4f; foreach (var _ in Phone("planter-dry")) yield return 0.1f; Ensure(TouchControls.Instance.Action != null, "They can be looked at");
        TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.6f; foreach (var _ in Phone("planter-ask")) yield return 0.1f; CardButton("გავაკეთებ!").onClick.Invoke(); yield return 0.6f; Ensure(shop.planter == Workshop.Asked && Lead == Way.Workshop, "Taken on, and back down: " + Lead);

        // The table from the plan, a comparison that fails, a change, and the wick.
        Game.Areas.Move("classroom"); yield return 1.2f; Ensure(Lead == Way.Workshop, "The workshop leads"); Game.Personal.Move(true); Game.Areas.Move(Workshop.Area); yield return 1.2f; WorkshopLayout.Open(0); yield return 0.8f; CardButton("+ მაგიდა").onClick.Invoke(); yield return 0.5f; foreach (var _ in Phone("planter-store")) yield return 0.1f;
        Named(WorkshopRoom.Name(Kind.Strips)).onClick.Invoke(); yield return 0.5f; var table = shop.tables.Find(t => t.kind == Kind.Strips); Ensure(table != null, "It stands"); WorkshopLayout.Current.GetComponentInParent<LabWindow>().Close(); yield return 0.8f;
        foreach (var wait in Use(Workshop.Area, WorkshopRoom.Foot(table) + new Vector2(0, -0.6f))) yield return wait; yield return 1.2f; var bench = WorkshopTable.Current; Ensure(bench != null, "It opens"); foreach (var _ in Phone("planter-empty")) yield return 0.1f;
        Drag(bench.BoardRect, bench.Tile("cotton"), new Vector2(-170, 0)); yield return 0.3f; Drag(bench.BoardRect, bench.Tile("wool"), new Vector2(50, 0)); yield return 0.3f; Ensure(table.strips[0].what == Workshop.Cotton && table.strips[1].what == Workshop.Wool, "Each where it was let go"); foreach (var _ in Phone("planter-hung")) yield return 0.1f;
        Drag(bench.BoardRect, bench.Tile("dip"), bench.PlaceFor("dip")); yield return 3; Ensure(Workshop.Climbing(table), "It climbs"); foreach (var _ in Phone("planter-climbing")) yield return 0.1f; foreach (var wait in Until("the end of the climb", () => table.wicked >= 1, 12)) yield return wait; yield return 0.4f;
        Ensure(bench.Headline.Contains("ვერცერთმა") && shop.Next == Hint.Wick, "Both fall short: " + bench.Headline); foreach (var _ in Phone("planter-short")) yield return 0.1f;
        Drag(bench.BoardRect, bench.Tile("fold"), new Vector2(-170, 0)); yield return 0.3f; Ensure(table.strips[0].folded && bench.Do("fibre") && table.strips[1].what == Workshop.Microfibre, "One folded, the worse one swapped"); yield return 0.3f; Ensure(bench.Do("dip"), "Again"); yield return 1;
        Save.Commit(); Relaunch(); yield return 1.5f; shop = Lab.workshop; table = shop.tables.Find(t => t.kind == Kind.Strips); Ensure(shop.planter == Workshop.Asked && table.strips[0].folded && table.wicked > 0, "A test goes on after a relaunch"); Game.Personal.Move(true); Game.Areas.Move(Workshop.Area); yield return 1;
        foreach (var wait in Until("both up", () => Workshop.Lifts(table, 0) && Workshop.Lifts(table, 1), 12)) yield return wait; Ensure(shop.Next == Hint.Cast, "Now the holder: " + shop.Next); yield return 0.3f; foreach (var _ in Phone("planter-room")) yield return 0.1f;
        shop.holders = 1; WorkshopTable.Open(table); yield return 1.4f; bench = WorkshopTable.Current; foreach (var _ in Phone("planter-lifts")) yield return 0.1f; foreach (var _ in Phone("planter-lifts-16x9", 1280)) yield return 0.1f;
        Drag(bench.BoardRect, bench.Tile("wick"), new Vector2(-170, 0)); yield return 0.6f; Ensure(shop.planter == Workshop.WickReady && shop.wick.what == Workshop.Cotton && shop.wick.folded && shop.holders == 0, "The folded cotton is in"); foreach (var _ in Phone("planter-fitted")) yield return 0.1f; LabUI.CloseTop(); yield return 0.5f;

        // Up again: water climbs, the seedlings stand, and still do after a relaunch.
        LabSchool.GoOut(Game); yield return 1; Game.Areas.Move("greenhouse"); yield return 1.2f; Ensure(Lead == Way.Planter, "The greenhouse leads again"); foreach (var wait in Use("greenhouse", GreenhousePlanter.At + new Vector2(0, -0.8f))) yield return wait; Ensure(shop.planter == Workshop.Works, "It is in place"); yield return 1.2f; foreach (var _ in Phone("planter-filling")) yield return 0.1f; Ensure(Game.player.transform.position.x > Game.Areas.World("greenhouse", GreenhousePlanter.At).x + 1.8f, "The player steps aside to see it"); yield return 2.6f; foreach (var _ in Phone("planter-works")) yield return 0.1f; foreach (var _ in Phone("planter-works-16x9", 1280)) yield return 0.1f;
        Save.Commit(); Relaunch(); yield return 1.5f; Ensure(Lab.workshop.planter == Workshop.Works && Lab.workshop.Next == Hint.Sow && Lead == Way.Planter, "Still at work, and asks what to grow"); Note("done");
    }
}
