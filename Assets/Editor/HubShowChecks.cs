using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using HubDemo = ChemistryGame.Workshop.HubDemo;
using Kind = ChemistryGame.Workshop.Kind;

/// <summary>Phase 7.5: the hub's three stages at the exhibition, with every mistake made once, the prize over a relaunch and a second visit.</summary>
public static partial class ConnectedLabChecks
{
    private static void HubShowRules()
    {
        void Seen(HubDemo d) { for (int i = 0; i < 200 && !d.Asks && !d.Points; i++) d.Step(0.05f); }
        var shop = HubShop(); Ensure(!shop.CanShow(Workshop.ShowHub) && shop.ShownLines().Distinct().Count() == 3, "Not before the hub has fed three lines"); shop.shared = shop.mounted = true; Ensure(shop.CanShow(Workshop.ShowHub) && shop.NewShow, "Then it can be shown");
        // What stands in the lab is what stands on stage.
        var hub = shop.Add(Kind.Hub); Table_(shop, hub); hub.flow = new[] { 0.2f, 0.7f, 0 }; var ends = shop.ShownLines(); var flow = shop.ShownFlow(); Ensure(ends[0] == Kind.Mold && ends[1] == Kind.Dish && ends[2] == Kind.Reactor && Near(flow[0], 0.2f) && Near(flow[1], 0.7f) && Near(flow[2], 0.5f), "The player's own lines and wheels");

        var demo = new HubDemo(shop); Ensure(!demo.Say(0) && !demo.Turn(0, 1) && !demo.Runs(2) && demo.Runs(0) && demo.Mount() && !demo.Mount() && demo.Runs(2) && !demo.Asks, "Fitted: the third line runs too");
        Seen(demo); Ensure(!demo.Say(1) && !demo.Asks && demo.stage == HubDemo.Fit && demo.Fitted, "A wrong line: look again, and the part stays on"); Seen(demo); Ensure(!demo.Say(1) && demo.Say(0) && demo.stage == HubDemo.Set && demo.wrong == 0, "Told");
        Ensure(demo.Look() == HubDemo.Trouble.TooMany && !demo.Ready() && demo.Turn(2, 0.01f) && demo.flow[2] == 0 && demo.Look() == HubDemo.Trouble.None, "Three are too many"); demo.Turn(1, 0.3f); Ensure(demo.Look() == HubDemo.Trouble.Alike && !demo.Ready(), "Too alike"); demo.Turn(0, 0); Ensure(demo.Look() == HubDemo.Trouble.Shut, "One is no comparison"); demo.Turn(0, 0.2f);
        demo.Turn(1, 1); demo.Step(0.3f); demo.Turn(1, 0.7f); demo.Step(0.5f); Ensure(demo.splashed < 0, "Turning past it is no harm"); demo.Turn(1, 1); for (int i = 0; i < 20; i++) demo.Step(0.05f); Ensure(demo.splashed == 1 && !demo.Runs(1) && !demo.Turn(0, 0.5f) && !demo.Ready() && demo.Wipe() && !demo.Wipe() && Near(demo.flow[0], 0.2f) && Near(demo.flow[1], 0.5f) && demo.stage == HubDemo.Set, "A splash costs only its own wheel");
        demo.Turn(1, 0.8f); Ensure(demo.Ready() && !demo.Turn(1, 0.1f), "Set"); Seen(demo); Ensure(demo.Say(0) && demo.stage == HubDemo.Fill && !demo.Runs(0), "The supply waits"); Ensure(!demo.Point(1) && demo.Open(), "Open"); Seen(demo);
        Ensure(demo.Points && !demo.Asks && Near(demo.level[1], 1) && demo.level[0] < 0.4f && demo.level[2] == 0, "Filled as far as the wheels are open: " + demo.level[0]); Ensure(!demo.Point(0) && demo.level[1] == 0 && !demo.Points, "The wrong vessel is looked at again"); Seen(demo); Ensure(demo.Point(1) && demo.Asks && !demo.Say(2), "The right one, and a wrong reason"); Seen(demo);
        Ensure(shop.Award(demo) == Workshop.NoAward && demo.Asks && demo.Say(0) && demo.done, "Finished"); Ensure(shop.Award(demo) == 0 && shop.medal == 1 && shop.Award(demo) == Workshop.NoAward, "The medal, once");
        var back = JsonUtility.FromJson<Workshop>(JsonUtility.ToJson(shop)); back.Settle(); Ensure(back.Showed(Workshop.ShowHub) && back.medal == 1 && back.Award(demo) == Workshop.NoAward && back.Pick(Workshop.Drip), "Kept in the save");
    }

    [MenuItem("Chemistry Lab/Check hub exhibition")]
    public static void RunHubShow() => Run(folder => Record("hub-show", HubShowRoute(folder), folder));
    private static IEnumerable<float> HubShowRoute(string folder)
    {
        Start("hub-show"); ConnectedLab.StartInLab = false; GameSaveManager.TestDirectory = Path.Combine(folder, "hub-show"); SaltLabRoom.ClockShift = 0; Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Card().Confirm(); Greeted();
        Lab.workshop = HubShop(); var shop = Lab.workshop; shop.found |= Workshop.Fitted; shop.seen = shop.chamberSeen = true; shop.mounted = shop.shared = true; shop.hubSeal = Workshop.Springy; var hub = shop.Add(Kind.Hub); Table_(shop, hub); hub.flow = new[] { 0.2f, 0.7f, 0.5f }; Save.Commit(); Relaunch(); yield return 1.5f; shop = Lab.workshop;

        IEnumerable<float> Stage() { foreach (var wait in Use("exhibition", WorkshopFair.StageUse + new Vector2(0, -0.6f))) yield return wait; yield return 0.6f; }
        IEnumerable<float> State(string state) { var on = HubStage.Current; foreach (var wait in Until("the stage reaches " + state, () => on.State == state, 9)) yield return wait; yield return 0.3f; }
        void Say(int line) => Tap((RectTransform)Named("სიტყვა " + line).transform);
        LabSchool.GoOut(Game); yield return 1; Game.Areas.Move("exhibition"); yield return 1.2f;

        // First visit: every mistake once, all by touch.
        foreach (var wait in Stage()) yield return wait; foreach (var _ in Phone("hubshow-choice")) yield return 0.1f; Named(ShowBench.NameOf(Workshop.ShowHub)).onClick.Invoke(); yield return 1; var bench = HubStage.Current; Ensure(bench != null && bench.GetComponentsInChildren<TMPro.TMP_Text>().Any(x => x.text == WorkshopRoom.Name(Kind.Mold)), "On stage, with the names of the player's own benches"); foreach (var _ in Phone("hubshow-fit")) yield return 0.1f; foreach (var _ in Phone("hubshow-fit-16x9", 1280)) yield return 0.1f;
        Drag(bench.BoardRect, bench.Part, new Vector2(200, 100)); Ensure(!bench.Now.acted, "A miss goes back to the tray"); Drag(bench.BoardRect, bench.Part, HubStage.MountAt); Ensure(bench.Now.acted, "Fitted"); yield return 0.6f; foreach (var _ in Phone("hubshow-fitted")) yield return 0.1f;
        foreach (var wait in State("ask")) yield return wait; foreach (var _ in Phone("hubshow-ask-1")) yield return 0.1f; foreach (var _ in Phone("hubshow-ask-1-16x9", 1280)) yield return 0.1f; Say(1); yield return 0.2f; Ensure(bench.State == "again", "Look again"); foreach (var wait in State("ask")) yield return wait; Ensure(!Named("სიტყვა 1").interactable, "That line is out"); Say(0); yield return 0.4f;
        Ensure(bench.Now.stage == HubDemo.Set, "The second stage"); foreach (var _ in Phone("hubshow-set")) yield return 0.1f; bench.Turn(2, 0); bench.Turn(1, 1); foreach (var wait in State("spilled")) yield return wait; foreach (var _ in Phone("hubshow-splash")) yield return 0.1f; bench.Wipe(); yield return 0.2f; Ensure(bench.State == "start" && bench.Now.flow[2] == 0 && Near(bench.Now.flow[0], 0.2f), "Only that wheel went down");
        bench.Turn(1, 0.75f); yield return 0.2f; foreach (string word in new[] { "სუსტად", "ძლიერად", "დაკეტილია" }) Ensure(bench.GetComponentsInChildren<TMPro.TMP_Text>().Any(x => x.text == word), "A line says " + word); foreach (var _ in Phone("hubshow-two")) yield return 0.1f; bench.Go(); foreach (var wait in State("ask")) yield return wait; foreach (var _ in Phone("hubshow-ask-2-16x9", 1280)) yield return 0.1f; Say(0); yield return 0.4f;
        Ensure(bench.Now.stage == HubDemo.Fill, "The third"); foreach (var _ in Phone("hubshow-vessels")) yield return 0.1f; bench.Go(); yield return 2; foreach (var _ in Phone("hubshow-filling")) yield return 0.1f; foreach (var wait in State("point")) yield return wait; foreach (var _ in Phone("hubshow-point")) yield return 0.1f;
        Tap((RectTransform)Named("ჭურჭელი 1").transform); yield return 0.2f; Ensure(bench.State == "again", "Not that one"); foreach (var wait in State("point")) yield return wait; Tap((RectTransform)Named("ჭურჭელი 2").transform); foreach (var wait in State("ask")) yield return wait; foreach (var _ in Phone("hubshow-ask-3")) yield return 0.1f; foreach (var _ in Phone("hubshow-ask-3-16x9", 1280)) yield return 0.1f;
        Say(0); yield return 0.5f; Ensure(shop.medal == 1 && shop.Showed(Workshop.ShowHub), "The medal"); foreach (var _ in Phone("hubshow-medal")) yield return 0.1f;

        // Closed before picking: the prize waits, once. The lab's hub was only shown, never changed.
        LabUI.CloseTop(); yield return 0.5f; Relaunch(); yield return 1.5f; shop = Lab.workshop; hub = shop.tables.Find(t => t.kind == Kind.Hub); Ensure(shop.medal == 1 && shop.perks == 0 && Near(hub.flow[1], 0.7f) && Near(hub.flow[2], 0.5f), "The prize waits, and the lab is as it was");
        LabSchool.GoOut(Game); yield return 1; Game.Areas.Move("exhibition"); yield return 1.2f; foreach (var wait in Stage()) yield return wait; Named(ShowBench.Perks[0].name).onClick.Invoke(); yield return 0.5f; Ensure(shop.medal == 2 && shop.HasPerk(Workshop.Drip), "Picked"); foreach (var _ in Phone("hubshow-hall")) yield return 0.1f;

        // Again, straight through: how long it takes, and nothing is paid twice. Left half way first.
        int coins = Save.Data.chemCoins; foreach (var wait in Stage()) yield return wait; Named(ShowBench.NameOf(Workshop.ShowHub)).onClick.Invoke(); yield return 0.8f; HubStage.Current.Fit(); yield return 0.3f; LabUI.CloseTop(); yield return 0.5f; Ensure(HubStage.Current == null, "Left in the middle"); shop.showed = 31;
        foreach (var wait in Stage()) yield return wait; float from = Time.unscaledTime; Named(ShowBench.NameOf(Workshop.ShowHub)).onClick.Invoke(); yield return 0.8f; bench = HubStage.Current; Ensure(bench.Now.stage == 0 && !bench.Now.acted, "From the start"); bench.Fit(); foreach (var wait in State("ask")) yield return wait; Say(0); bench.Turn(2, 0); bench.Go(); foreach (var wait in State("ask")) yield return wait; Say(0); bench.Go(); foreach (var wait in State("point")) yield return wait; bench.Point(1); foreach (var wait in State("ask")) yield return wait; Say(0); yield return 0.2f;
        Ensure(bench.State == "done" && Save.Data.chemCoins == coins, "Applause, and no second pay"); Note("without mistakes or reading: " + (Time.unscaledTime - from).ToString("0.0") + " s"); LabUI.CloseTop(); yield return 0.6f; Ensure(Object.FindAnyObjectByType<WorkshopFair>().Standing == 5, "Five fit on the counter"); foreach (var _ in Phone("hubshow-hall-full")) yield return 0.1f; Note("done");
    }
}
