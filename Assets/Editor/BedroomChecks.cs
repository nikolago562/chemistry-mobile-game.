using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Kind = ChemistryGame.Workshop.Kind;

/// <summary>The bedroom, the shared lab and the size of the rooms: rules, and one walk with an older save that has work going on.</summary>
public static partial class ConnectedLabChecks
{
    private static void SpaceRules()
    {
        // A save from before: what was open stays full, and what opens next starts compact.
        var old = JsonUtility.FromJson<Workshop>("{\"rooms\":2,\"lastId\":1,\"tables\":[{\"id\":1,\"x\":14,\"y\":6,\"kind\":8,\"room\":1}]}"); old.Settle();
        Ensure(old.Closed(1).width == 0 && old.tables[0].x == 14 && old.tables[0].room == 1, "An open room keeps its size and its tables");
        var shop = new Workshop(); shop.Settle(); shop.Choose(Kind.Dish); shop.taken = 3; shop.found = 127; shop.been = 7; Run(shop, 1);
        Ensure(shop.rooms == 3 && shop.Closed(0).width == 0 && shop.Closed(1).width == 5 && shop.Closed(2).height == 3, "New rooms open compact");
        foreach (int room in new[] { 1, 2 })
        {
            var shut = shop.Closed(room); Ensure(shop.tables.Where(t => t.room == room).All(t => !shut.Overlaps(new RectInt(t.x, t.y, Workshop.Wide, Workshop.Deep))), "Its bench stands outside the shut part");
            var one = shop.Add(Kind.Heater, room) ?? shop.tables.Find(t => t.kind == Kind.Heater); if (one.room != room) Ensure(shop.Send(one, room), "Sent over");
            int x = shut.xMax - Workshop.Wide - 1, y = room == 1 ? 6 : 1; Ensure(!shop.Fits(one, x, y), "Nothing stands in the shut part"); int coins = Workshop.SpacePrice(room) - 1;
            Ensure(!shop.Widen(room, ref coins) && coins == Workshop.SpacePrice(room) - 1, "Not without the coins"); coins++;
            Ensure(shop.pipes.Where(p => p.path != null).All(p => p.path.All(c => !shut.Contains(c - new Vector2Int(room * Workshop.Columns, 0)))), "Pipes keep out");
            Ensure(shop.Widen(room, ref coins) && coins == 0 && !shop.Widen(room, ref coins) && shop.Fits(one, x, y), "Paid once, and it is all floor");
        }
        var back = JsonUtility.FromJson<Workshop>(JsonUtility.ToJson(shop)); Ensure(back.full == shop.full && back.Closed(1).width == 0 && back.Closed(2).width == 0, "Kept in the save");
    }

    /// <summary>On foot through a door of the room the player is in.</summary>
    private static IEnumerable<float> Through(string to)
    {
        string from = Game.Areas.Current; var door = Game.Areas.Room(from).GetComponentsInChildren<AreaDoor>().First(d => d.To == to);
        foreach (var wait in Walk(from + " to " + to, door.transform.position)) yield return wait;
        yield return 1; Ensure(Game.Areas.Current == to, from + " leads to " + to + ", not " + Game.Areas.Current);
    }

    [MenuItem("Chemistry Lab/Check bedroom, school lab and room sizes")]
    public static void RunBedroom() => Run(folder => Record("bedroom", BedroomRoute(folder), folder));
    private static IEnumerable<float> BedroomRoute(string folder)
    {
        Start("an older save"); SpaceRules(); GameSaveManager.TestDirectory = Path.Combine(folder, "bedroom"); Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Greeted(); yield return 0.3f;
        Lab.packed = Lab.supplied.salt = 30; Lab.jars = Lab.shelf = Lab.sold = 1; Lab.walked = Lab.paper = Lab.sawCrystals = Lab.planPinned = Lab.tube = Lab.tubeBuilt = true; Lab.products.tried = 1; Lab.asks = new SaltAsks { day = "-", seen = true, since = Lab.grow.total };
        Lab.PlaceDish(Lab.narrow, 0); Lab.PourSample(); Lab.makes.charms[0] = 2; Lab.friends.seen[0] = SaltFriends.Moments; Save.Data.labWall = "sage";
        Save.Data.ownedLabItems.AddRange(new[] { "aquarium", "ficus", "rug" }); Save.Data.labPlacements.Clear(); LabHome.Use("aquarium"); LabHome.Use("ficus"); LabHome.Use("rug"); Save.Data.labPlacements.Find(p => p.itemID == "ficus").column = 4;
        var shop = Lab.workshop; shop.Choose(Kind.Dish); shop.taken = 3; shop.found = 127; shop.been = 7; yield return 0.5f; shop.full = -1; var heater = shop.Add(Kind.Heater, 1); if (heater.room != 1) shop.Send(heater, 1); Ensure(shop.Move(heater, 14, 6), "A table in the corner"); heater.mix.Add(new SaltMix(50, 10, 0));
        Save.Commit(); ConnectedLab.StartInLab = false; string places = Places(shop); float wet = Lab.beaker.water + Lab.narrow.mix.water + Lab.portions; int stood = Save.Data.labPlacements.Count;
        string json = File.ReadAllText(Save.SavePath), plain = System.Text.RegularExpressions.Regex.Replace(json, "\"full\":\\s*-1,?", ""); Ensure(plain != json, "As an older version wrote it"); File.WriteAllText(Save.SavePath, plain);
        Relaunch(); yield return 1.5f; shop = Lab.workshop; heater = shop.tables.Find(t => t.kind == Kind.Heater);
        Ensure(Bedroom.Inside && !Game.Personal.Inside && !LabUI.AnyOpen, "The day starts in the bedroom");
        Ensure(Places(shop) == places && heater.mix.salt > 9 && shop.Closed(1).width == 0 && Lab.jars == 1 && Lab.portions == 1 && wet > 0 && Lab.tube && Save.Data.labPlacements.Count == stood, "Tables, pipes, jars and the batch are where they were");
        Ensure(Game.Areas.Room(Bedroom.Area).GetComponentsInChildren<PersonalEquipment>().Length == stood, "The furniture has moved in"); Tidy(Bedroom.Area);
        foreach (var _ in Phone("bed-room")) yield return 0.1f; foreach (var _ in Phone("bed-room-16x9", 1280)) yield return 0.1f;

        // What stands there, and sleep.
        foreach (var wait in Use(Bedroom.Area, Bedroom.StandUse)) yield return wait; yield return 0.4f; Ensure(CardButton("ფერები") != null, "Furniture and colours"); foreach (var _ in Phone("bed-decor")) yield return 0.1f; Under("aquarium"); LabUI.CloseTop(); yield return 0.4f;
        foreach (var wait in Use(Bedroom.Area, Bedroom.MirrorUse)) yield return wait; yield return 0.4f; Ensure(Card().IsOpen, "The mirror"); LabUI.CloseTop(); yield return 0.4f;
        int day = Lab.day; Lab.dayTime = SaltLab.DaySeconds; SchoolCalendar.Refresh(); LabAtmosphere.Instance.Apply(true); yield return 0.3f; foreach (var _ in Phone("bed-night")) yield return 0.1f;
        foreach (var wait in Use(Bedroom.Area, Bedroom.BedUse)) yield return wait; yield return 0.3f; CardButton("ძილი").onClick.Invoke(); yield return 3.5f; Ensure(Lab.day == day + 1 && Bedroom.Inside, "A night in the new bed"); Note("slept");

        // Down, up, through the hall to the school's lab and home, all on foot.
        foreach (var wait in Through(Workshop.Area)) yield return wait; Ensure(!LabUI.AnyOpen, "Nothing to choose again"); foreach (var wait in Through(Bedroom.Area)) yield return wait;
        foreach (var wait in Through("hallway")) yield return wait; Ensure(Lab.school.visited, "With a jar the errands start"); Tidy("hallway"); foreach (var _ in Phone("bed-hall")) yield return 0.1f;
        foreach (int side in new[] { -1, 1 }) { Game.player.GetComponent<Rigidbody2D>().position = Game.Areas.World("hallway", new Vector2(side * 7, 0)); yield return 0.9f; foreach (var _ in Phone(side < 0 ? "bed-hall-left" : "bed-hall-right")) yield return 0.1f; }
        foreach (var wait in Walk("the school lab", Game.Areas.Room("hallway").GetComponentsInChildren<AreaDoor>().First(d => d.To == "classroom").transform.position)) yield return wait;
        yield return 1; Ensure(Game.Personal.Inside, "The benches are in the school's lab"); foreach (var _ in Phone("bed-lab")) yield return 0.1f; foreach (var _ in Phone("bed-lab-16x9", 1280)) yield return 0.1f;
        var bench = SaltBench.Open(false); yield return 0.4f; Ensure(bench != null, "And work"); bench.Close(); yield return 0.4f;
        Game.HUD.GoHome(); foreach (var wait in Until("the way home", () => Bedroom.Inside, 25)) yield return wait; yield return 1; Note("walked home");

        // A compact room, the same one after it grows, and both after a relaunch.
        Ensure(shop.Move(heater, 2, 1), "Out of the corner"); shop.full = -1 ^ 2 ^ 4; Game.Areas.Move(Workshop.Area); yield return 1; var room = WorkshopRoom.Instance; var body = Game.player.GetComponent<Rigidbody2D>();
        foreach (int hall in new[] { 1, 2 })
        {
            Vector2 near = room.World(hall == 1 ? new Vector2(WorkshopRoom.Step + 6.5f, -0.6f) : new Vector2(2 * WorkshopRoom.Step + 4.5f, -1.5f));
            Vector2 Way() => Object.FindObjectsByType<WorldInteractable>(FindObjectsSortMode.None).Select(w => (Vector2)w.transform.position).OrderBy(at => Vector2.Distance(at, near)).First();
            body.position = room.World(new Vector2(hall * WorkshopRoom.Step, -0.9f)); yield return 1; foreach (var _ in Phone("bed-compact" + hall)) yield return 0.1f; foreach (var _ in Phone("bed-compact" + hall + "-16x9", 1280)) yield return 0.1f;
            var shut = shop.Closed(hall); Save.Data.chemCoins = Workshop.SpacePrice(hall); foreach (var wait in Walk("the shut part", Way())) yield return wait; yield return 0.5f;
            Ensure(TouchControls.Instance.Action != null, "It can be opened up"); TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.5f; foreach (var _ in Phone("bed-widen" + hall)) yield return 0.1f; CardButton("კი • " + Workshop.SpacePrice(hall)).onClick.Invoke(); yield return 0.6f;
            Ensure(shop.Closed(hall).width == 0 && Save.Data.chemCoins == 0, "Bigger, and paid"); if (heater.room != hall) Ensure(shop.Send(heater, hall), "Sent over"); Ensure(shop.Move(heater, 14, hall == 1 ? 6 : 1), "A table fits there now");
            foreach (var wait in Walk("the new floor", room.World(new Vector2(hall * WorkshopRoom.Step + 3, hall == 1 ? 2 : -3.6f)))) yield return wait; body.position = room.World(new Vector2(hall * WorkshopRoom.Step, -0.9f)); yield return 0.8f; foreach (var _ in Phone("bed-full" + hall)) yield return 0.1f;
        }
        places = Places(shop); Save.Commit(); Relaunch(); yield return 1.5f; Ensure(Bedroom.Inside && Lab.workshop.Closed(1).width == 0 && Lab.workshop.Closed(2).width == 0 && Places(Lab.workshop) == places, "And so it stays"); Note("done");
    }
}
