using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Hint = ChemistryGame.Workshop.Hint;
using Item = ChemistryGame.Workshop.Item;
using Kind = ChemistryGame.Workshop.Kind;
using Table = ChemistryGame.Workshop.Table;

/// <summary>Phase 7.1: the hub, its third outlet, two flasks, quick slots and the tilt pour.</summary>
public static partial class ConnectedLabChecks
{
    private static Workshop HubShop()
    {
        var shop = new Workshop { rooms = 3, been = 7, walked = 3, taken = 3, found = 127 }; shop.Settle(); shop.Choose(Kind.Dish);
        if (shop.Count(Kind.Mold) == 0) shop.Move(shop.Add(Kind.Mold), 7, 4); if (shop.Count(Kind.Reactor) == 0) shop.Move(shop.Add(Kind.Reactor), 7, 4);
        return shop;
    }
    private static float WaterIn(Workshop shop) => shop.flasks.Sum(f => f.mix.water) + shop.tables.Sum(t => t.top.water + t.mix.water);

    private static void HubRules()
    {
        // Offered after carrying by hand to both rooms; the greenhouse still takes over when the player looks into it.
        var shop = HubShop(); Ensure(shop.HubCalls && shop.Next == Hint.Hub, "The hub leads: " + shop.Next); shop.walked = 1; Ensure(!shop.HubCalls && shop.Next == Hint.Greenhouse && shop.Add(Kind.Hub) == null, "Not before both rooms were served by hand"); shop.walked = 3;
        shop.Ask(); Ensure(shop.Next == Hint.Strips, "The greenhouse can go first"); shop.planter = 0; int coins = 999; Ensure(!shop.Buy(Kind.Hub, ref coins), "Never bought");
        Table source = shop.tables[0], filter = shop.tables[1], dish = shop.tables.Find(t => t.kind == Kind.Dish), mold = shop.tables.Find(t => t.kind == Kind.Mold), reactor = shop.tables.Find(t => t.kind == Kind.Reactor);
        var hub = shop.Add(Kind.Hub); Ensure(hub != null && hub.Exits == 2 && shop.Add(Kind.Hub) == null && shop.Next == Hint.Feed, "One hub, two outlets");
        Ensure(shop.Store(filter) && shop.Move(source, 1, 4) && shop.Move(hub, 6, 4) && shop.Move(dish, 12, 1), "A place for it"); Ensure(shop.Connect(source, hub) && shop.Connect(hub, mold) && shop.Next == Hint.Feed && shop.Connect(hub, dish, 1) && !shop.Connect(hub, reactor, 2) && shop.Next == Hint.Outlet && !shop.split && !shop.shared, "Two lines, and no third yet"); Sound(shop, "at a hub");

        // Two rates at once, a full receiver, a shut line and a short supply. Nothing is made or lost.
        void Fresh() { foreach (var t in shop.tables) shop.Drain(t); hub.flow = new[] { 0.5f, 0.5f, 0.5f }; source.valve = 0; }
        dish.kind = Kind.Seed; Fresh(); hub.mix.water = 120; shop.SetFlow(hub, 0, 0.25f); shop.SetFlow(hub, 1, 0.5f); shop.Step(0.05f); var one = shop.From(hub); var two = shop.From(hub, 1); Ensure(Near(one.strength, 0.25f, 0.01f) && Near(two.strength, 0.5f, 0.01f), "Each line at its own rate: " + one.strength + ", " + two.strength);
        shop.SetFlow(hub, 0, 0.02f); shop.Step(0.05f); Ensure(hub.flow[0] == 0 && !one.flowing && two.flowing, "One is shut, the other goes on"); mold.mix.water = 100; shop.SetFlow(hub, 0, 1); shop.Step(0.05f); Ensure(!one.flowing && two.flowing && Near(two.strength, 0.5f, 0.01f), "A full bench takes nothing from the others");
        Fresh(); shop.Dilute(source); source.mix.water = 200; shop.SetFlow(hub, 0, 1); shop.SetFlow(hub, 1, 0.5f); Run(shop, 3); Ensure(hub.share < 0.6f && Near(one.strength, 2 * two.strength, 0.02f) && Near((one.strength + two.strength) * Workshop.ValveRate, 12, 0.5f), "A short supply is shared by how far each is open: " + one.strength + ", " + two.strength);
        Fresh(); shop.Pour(source); shop.Pour(source); Run(shop, 1.5f); Ensure(shop.Move(hub, 6, 1), "Moved while it runs"); Sound(shop, "after the hub moved"); Ensure(one.path != null && two.path != null, "The lines follow"); Run(shop, 30); Ensure(Near(SaltIn(shop), 60) && Near(SandIn(shop), 40), "Moved with its water: " + SaltIn(shop));
        Ensure(shop.Move(hub, 6, 4), "Back"); Fresh();

        // The third outlet: cast, on the bench, in a slot, fitted. The two old lines are the same lines.
        Ensure(shop.ChangeForm(mold, Workshop.OutletForm), "Its form"); mold.mix.water = 72; for (int i = 0; i < 3; i++) shop.AddPowder(mold); shop.Stir(mold, 4); Ensure(shop.PourForm(mold) && shop.Next == Hint.Release, "Poured"); Run(shop, 16);
        Ensure(shop.Release(mold) == Workshop.Cast.Good && mold.made == 1 && shop.outlets == 0 && shop.Next == Hint.Collect && !shop.Store(mold), "On the worktop, and the bench stays while it lies there"); string saved = JsonUtility.ToJson(shop); var copy = JsonUtility.FromJson<Workshop>(saved); copy.Settle(); Ensure(JsonUtility.ToJson(copy) == saved, "It survives a save there");
        Ensure(!shop.Mount(hub) && shop.PickUp(mold) && !shop.PickUp(mold) && mold.made == 0 && shop.outlets == 1 && shop.slots[2] == Item.Outlet && shop.Next == Hint.Mount && !shop.Mount(hub), "In a slot, but not in hand");
        shop.Select(2); saved = JsonUtility.ToJson(shop); copy = JsonUtility.FromJson<Workshop>(saved); copy.Settle(); Ensure(JsonUtility.ToJson(copy) == saved && copy.Holding == Item.Outlet, "And after pickup");
        string lines = one.from + ">" + one.to + "." + one.side + two.from + ">" + two.to + "." + two.side; Ensure(shop.Mount(hub) && !shop.Mount(hub) && shop.outlets == 0 && shop.InSlot(2) == Item.None && hub.Exits == 3 && mold.shape == 0 && !shop.HasForm(Workshop.OutletForm) && shop.Next == Hint.Third, "Fitted");
        Ensure(lines == one.from + ">" + one.to + "." + one.side + two.from + ">" + two.to + "." + two.side && shop.From(hub) == one && shop.From(hub, 1) == two, "The old lines are untouched"); Ensure(shop.Connect(hub, reactor, 2) && shop.shared && shop.Next == Hint.Greenhouse, "Three destinations: " + shop.Next); Sound(shop, "with three outlets");
        hub.mix.water = 120; Run(shop, 0.5f); Ensure(shop.pipes.Count(p => p.from == hub.id && p.flowing) == 3, "All three run"); saved = JsonUtility.ToJson(shop); copy = JsonUtility.FromJson<Workshop>(saved); copy.Settle(); Ensure(JsonUtility.ToJson(copy) == saved && Places(copy) == Places(shop), "With all lines active it survives a save");
        var plan = shop.Remember(); shop.Drain(hub); Ensure(shop.Store(hub) && shop.Restore(plan) && hub.third && shop.From(hub, 2) != null, "Undo brings it back with its part"); Ensure(shop.Store(hub) && shop.Add(Kind.Hub) is { third: true }, "And so does the store");

        // Two flasks, partial pours, a full bag of things, and a save with one unnamed flask.
        shop = HubShop(); source = shop.tables[0]; mold = shop.tables.Find(t => t.kind == Kind.Mold); shop.Pour(source); Ensure(shop.Fill(source), "Flask A"); float a = shop.Hand.water; shop.Select(1); Ensure(shop.hand == 1 && shop.Hand.Empty && !shop.PourIn(mold), "B is another flask"); shop.tables[1].mix.Add(new SaltMix(60, 5, 0)); Ensure(shop.Fill(shop.tables[1]) && Near(shop.flasks[0].mix.water, a) && shop.flasks[1].from == (int)Kind.Filter, "Each keeps its own");
        float all = WaterIn(shop); Ensure(shop.PourIn(mold, 12) && Near(mold.mix.water, 12) && Near(shop.Hand.water, 48) && Near(WaterIn(shop), all), "Part of it"); Ensure(shop.PourIn(mold) && shop.Hand.Empty && Near(mold.mix.water, 60), "And the rest");
        shop.Select(0); Ensure(shop.PourIn(mold) && Near(mold.mix.water, 100) && !shop.PourIn(mold) && Near(shop.Hand.water, a - 40), "A full bowl leaves the rest in the flask");
        shop.holders = shop.jars = 1; Ensure(shop.Stow(Item.Holder) && shop.Stow(Item.Jar), "Slots filled"); mold.made = 1; Ensure(shop.PickUp(mold) && shop.outlets == 1 && !shop.slots.Contains(Item.Outlet) && shop.Carried(Item.Outlet) == 1, "No slot: it is in the bag"); shop.Select(3); Ensure(shop.Place(Item.Outlet) && shop.Holding == Item.Outlet && shop.jars == 1, "Out of the bag, and the jar into it"); shop.Select(0); Ensure(shop.Place(Item.Outlet) && shop.slots[3] == Item.FlaskA && shop.slots.Distinct().Count() == 4, "Two slots change places");
        var old = JsonUtility.FromJson<Workshop>("{\"rooms\":3,\"walked\":3,\"found\":127,\"taken\":3,\"flaskRoom\":2,\"flask\":{\"water\":70,\"salt\":9,\"sand\":1}}"); old.Settle(); Ensure(Near(old.Hand.water, 70) && old.flasks[0].room == 2 && old.flask.Empty && Near(SaltIn(old), 9), "An older flask keeps what it held"); old.Settle(); Ensure(Near(SaltIn(old), 9), "Once");
    }

    [MenuItem("Chemistry Lab/Check workshop hub")]
    public static void RunWorkshopHub() => Run(folder => Record("workshop-hub", HubRoute(folder), folder));
    private static IEnumerable<float> HubRoute(string folder)
    {
        Start("workshop-hub"); GameSaveManager.TestDirectory = Path.Combine(folder, "workshop-hub"); SaltLabRoom.ClockShift = 0; Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Card().Confirm();
        foreach (var wait in Until("the first choice", () => WorkshopRoom.Inside && LabUI.AnyOpen, 8)) yield return wait; Named(WorkshopRoom.Name(Kind.Dish)).onClick.Invoke(); yield return 0.6f;
        var shop = Lab.workshop; shop.taken = 3; shop.found = 127; shop.been = 7; shop.walked = 3; shop.rooms = 3; yield return 0.8f; shop.Move(shop.Add(Kind.Mold) ?? shop.tables.Find(t => t.kind == Kind.Mold), 7, 4); shop.Move(shop.Add(Kind.Reactor) ?? shop.tables.Find(t => t.kind == Kind.Reactor), 7, 4);
        Ensure(shop.Next == Hint.Hub && LabUI.Root.GetComponentInChildren<QuickSlots>() != null, "The hub is offered and the slots are out: " + shop.Next); foreach (var _ in Phone("hub-offer")) yield return 0.1f;

        // From the plan: placed, fed, and joined to two benches by touch.
        Table source = shop.tables[0], filter = shop.tables[1], dish = shop.tables[2], mold = shop.tables.Find(t => t.kind == Kind.Mold), reactor = shop.tables.Find(t => t.kind == Kind.Reactor);
        WorkshopLayout.Open(0); yield return 0.8f; CardButton("+ მაგიდა").onClick.Invoke(); yield return 0.5f; foreach (var _ in Phone("hub-store")) yield return 0.1f; foreach (var _ in Phone("hub-store-16x9", 1280)) yield return 0.1f; Named(WorkshopRoom.Name(Kind.Hub)).onClick.Invoke(); yield return 0.5f;
        var hub = shop.tables.Find(t => t.kind == Kind.Hub); Ensure(hub != null && shop.Move(filter, 1, 1) && shop.Move(source, 1, 4) && shop.Move(hub, 7, 3) && shop.Move(dish, 13, 6), "It stands"); yield return 0.3f; var plan = WorkshopLayout.Current; var room = WorkshopRoom.Instance; void Tap(Table table, bool side, int at = 0) => WorkshopLayout.Current.Down(room.World(WorkshopRoom.Port(table, side, at)));
        Tap(source, true); yield return 0.2f; Tap(hub, false); yield return 0.2f; Tap(hub, true, 1); yield return 0.2f; Tap(dish, false); yield return 0.2f; Tap(hub, true); yield return 0.3f; CardButton(WorkshopRoom.RoomName(1)).onClick.Invoke(); yield return 0.6f; Tap(mold, false); yield return 0.4f;
        Ensure(shop.pipes.Count == 3 && shop.pipes.All(p => p.path != null) && shop.Next == Hint.Outlet, "Two lines: " + shop.Next); WorkshopLayout.Current.GetComponentInParent<LabWindow>().Close(); yield return 0.8f;
        shop.Pour(source); shop.Dilute(source); foreach (var wait in Until("both lines", () => shop.pipes.Count(p => p.flowing) == 3, 5)) yield return wait; foreach (var _ in Phone("hub-room-two")) yield return 0.1f;
        WorkshopTable.Open(hub); yield return 0.8f; var bench = WorkshopTable.Current; bench.TurnLine(0, 0.15f); bench.TurnLine(1, 0.6f); yield return 0.4f; Ensure(shop.From(hub).strength < shop.From(hub, 1).strength, "Two rates"); foreach (var _ in Phone("hub-two-lines")) yield return 0.1f; foreach (var _ in Phone("hub-two-lines-16x9", 1280)) yield return 0.1f; LabUI.CloseTop(); yield return 0.5f;

        // The part: a tilted flask, too much and back, then cast, picked up and carried over a relaunch.
        shop.Disconnect(shop.From(hub)); shop.Drain(mold); shop.Select(1); shop.Hand = new SaltMix(100, 0, 0); WorkshopTable.Open(mold); yield return 0.8f; bench = WorkshopTable.Current; Ensure(!shop.tilted && bench.Tile("tilt") != null, "Poured by hand first"); bench.Tile("tilt").GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.4f; Ensure(bench.Tilting, "The flask is out");
        bench.Tilt(0.4f); yield return 0.6f; float slow = mold.mix.water; Ensure(slow > 1, "A trickle: " + slow); foreach (var _ in Phone("hub-tilt")) yield return 0.1f; bench.Tilt(0); yield return 0.4f; float stopped = mold.mix.water; yield return 0.4f; Ensure(Near(mold.mix.water, stopped, 0.01f) && Near(stopped + shop.Hand.water, 100), "Upright, it stops"); bench.Tilt(1); foreach (var wait in Until("a strong stream", () => mold.mix.water > 85, 8)) yield return wait; bench.Tilt(0); yield return 0.4f;
        Ensure(shop.tilted && bench.Do("tilt") && bench.Do("take") && Near(shop.Hand.water, 100) && mold.mix.water < 0.1f, "Too much goes back into the flask"); yield return 0.3f; Ensure(bench.Tile("give") != null && bench.Do("give") && Near(mold.mix.water, 100) && shop.Hand.Empty, "And now the quick way too, to the last drop: " + shop.Hand.water);
        mold.mix.water = 72; Ensure(bench.Do("form4") && bench.Do("powder") && bench.Do("powder") && bench.Do("powder"), "Mixed"); shop.Stir(mold, 4); foreach (var _ in Phone("hub-form-16x9", 1280)) yield return 0.1f; Ensure(bench.Do("pour"), "In the form"); mold.hard = 1; yield return 0.2f; Ensure(bench.Do("release") && mold.made == 1, "It is on the bench"); yield return 0.5f; foreach (var _ in Phone("hub-part-ready")) yield return 0.1f;
        Drag(bench.BoardRect, bench.Tile("pick"), bench.PlaceFor("pick")); Ensure(shop.outlets == 1 && shop.slots[2] == Item.Outlet, "In a quick slot"); yield return 0.4f; foreach (var _ in Phone("hub-part-slot")) yield return 0.1f; LabUI.CloseTop(); yield return 0.6f;
        Save.Commit(); string places = Places(shop); Relaunch(); yield return 1.5f; Game.Personal.Move(true); Game.Areas.Move(Workshop.Area); yield return 1.2f; shop = Lab.workshop; room = WorkshopRoom.Instance; Ensure(Places(shop) == places && shop.outlets == 1 && shop.slots[2] == Item.Outlet && shop.Next == Hint.Mount, "Still in its slot after a relaunch: " + shop.Next + ", outlets " + shop.outlets + ", slot " + shop.slots[2] + "\n" + places + "\n" + Places(shop)); hub = shop.tables.Find(t => t.kind == Kind.Hub); mold = shop.tables.Find(t => t.kind == Kind.Mold); reactor = shop.tables.Find(t => t.kind == Kind.Reactor); source = shop.tables[0];
        LabUI.Root.GetComponentInChildren<QuickSlots>().GetComponentsInChildren<UnityEngine.UI.Button>().Last().onClick.Invoke(); yield return 0.5f; foreach (var _ in Phone("hub-bag")) yield return 0.1f; LabUI.CloseTop(); yield return 0.4f; WorkshopTable.Open(hub); yield return 1.2f; bench = WorkshopTable.Current; Ensure(!bench.Do("outlet"), "Not in hand yet"); foreach (var _ in Phone("hub-select")) yield return 0.1f; Object.FindObjectsByType<QuickSlots>(FindObjectsSortMode.None).First(q => q.isActiveAndEnabled).Pick(2); yield return 1; foreach (var _ in Phone("hub-mount")) yield return 0.1f;
        Drag(bench.BoardRect, bench.Tile("outlet"), bench.PlaceFor("outlet")); Ensure(hub.third && shop.outlets == 0, "Fitted"); yield return 0.4f; LabUI.CloseTop(); yield return 0.5f;

        // Three destinations, then a relaunch while they run.
        Ensure(shop.Connect(hub, mold) && shop.Connect(hub, reactor, 2) && shop.shared, "Three lines"); shop.Drain(mold); shop.Drain(reactor); hub.flow = new[] { 0.15f, 0.3f, 0.8f }; source.mix = new SaltMix(300, 40, 0); hub.mix = new SaltMix(120, 16, 0); shop.Lay(); yield return 0.5f; Ensure(shop.pipes.Count(p => p.from == hub.id && p.flowing) == 3, "All of them run"); foreach (var _ in Phone("hub-room-three")) yield return 0.1f; foreach (var _ in Phone("hub-room-three-16x9", 1280)) yield return 0.1f;
        WorkshopTable.Open(hub); yield return 0.6f; foreach (var _ in Phone("hub-three-lines")) yield return 0.1f; LabUI.CloseTop(); yield return 0.4f; Save.Commit(); float salt = SaltIn(shop); Relaunch(); yield return 1.5f; shop = Lab.workshop; hub = shop.tables.Find(t => t.kind == Kind.Hub); Ensure(hub.third && shop.shared && Near(hub.flow[2], 0.8f) && Near(SaltIn(shop), salt, 0.5f) && shop.pipes.Count(p => p.from == hub.id && p.path != null) == 3, "And after a relaunch: " + SaltIn(shop) + " of " + salt); Note("done");
    }
}
