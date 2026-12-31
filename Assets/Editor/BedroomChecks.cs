using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Kind = ChemistryGame.Workshop.Kind;

/// <summary>The bedroom, and the shared lab: one walk with an older save that has work going on.</summary>
public static partial class ConnectedLabChecks
{
    /// <summary>On foot through a door of the room the player is in.</summary>
    private static IEnumerable<float> Through(string to)
    {
        string from = Game.Areas.Current; var door = Game.Areas.Room(from).GetComponentsInChildren<AreaDoor>().First(d => d.To == to);
        foreach (var wait in Walk(from + " to " + to, door.transform.position)) yield return wait;
        yield return 1; Ensure(Game.Areas.Current == to, from + " leads to " + to + ", not " + Game.Areas.Current);
    }

    [MenuItem("Chemistry Lab/Check bedroom and school lab")]
    public static void RunBedroom() => Run(folder => Record("bedroom", BedroomRoute(folder), folder));
    private static IEnumerable<float> BedroomRoute(string folder)
    {
        Start("an older save"); GameSaveManager.TestDirectory = Path.Combine(folder, "bedroom"); Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Greeted(); yield return 0.3f;
        Lab.packed = Lab.supplied.salt = 30; Lab.jars = Lab.shelf = Lab.sold = 1; Lab.walked = Lab.paper = Lab.sawCrystals = Lab.planPinned = Lab.tube = Lab.tubeBuilt = true; Lab.products.tried = 1; Lab.asks = new SaltAsks { day = "-", seen = true, since = Lab.grow.total };
        Lab.PlaceDish(Lab.narrow, 0); Lab.PourSample(); Lab.makes.charms[0] = 2; Lab.friends.seen[0] = SaltFriends.Moments; Save.Data.labWall = "sage";
        Save.Data.ownedLabItems.AddRange(new[] { "aquarium", "ficus", "rug" }); Save.Data.labPlacements.Clear(); LabHome.Use("aquarium"); LabHome.Use("ficus"); LabHome.Use("rug"); Save.Data.labPlacements.Find(p => p.itemID == "ficus").column = 4;
        var shop = Lab.workshop; shop.Choose(Kind.Dish); shop.taken = 3; shop.found = 127; shop.been = 7; yield return 0.5f; var heater = shop.Add(Kind.Heater, 1); if (heater.room != 1) shop.Send(heater, 1); var corner = Enumerable.Range(0, shop.Width * Workshop.Rows).Select(i => new Vector2Int(i % shop.Width, i / shop.Width)).Where(at => shop.Fits(heater, at.x, at.y)).OrderByDescending(at => at.x + at.y).First(); Ensure(shop.Move(heater, corner.x, corner.y), "A table in the corner"); heater.mix.Add(new SaltMix(50, 10, 0));
        Save.Commit(); ConnectedLab.StartInLab = false; string places = Places(shop); float wet = Lab.beaker.water + Lab.narrow.mix.water + Lab.portions; int stood = Save.Data.labPlacements.Count;
        Relaunch(); yield return 1.5f; shop = Lab.workshop; heater = shop.tables.Find(t => t.kind == Kind.Heater);
        Ensure(Bedroom.Inside && !Game.Personal.Inside && !LabUI.AnyOpen, "The day starts in the bedroom");
        Ensure(Places(shop) == places && heater.mix.salt > 9 && Lab.jars == 1 && Lab.portions == 1 && wet > 0 && Lab.tube && Save.Data.labPlacements.Count == stood, "Tables, pipes, jars and the batch are where they were");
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
        Game.HUD.GoHome(); foreach (var wait in Until("the way home", () => Bedroom.Inside, 25)) yield return wait; yield return 1; Note("done");
    }
}
