using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Room = ChemistryGame.SaltRooms.Room;

/// <summary>Phase 4.5: rooms upstairs stay shut until their product is made, each activity pays and spends once, and what was made stays on the walls.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check second floor")]
    public static void RunUpstairs() => Run(folder => Record("upstairs", UpstairsRoute(folder), folder));

    private static void RoomRules()
    {
        var old = JsonUtility.FromJson<SaltLab>("{\"version\":1,\"sold\":27}"); Ensure(old.rooms.used.Length == 3 && old.rooms.pictures.Length == 3, "An older save has the rooms");
        string full = new string('2', SaltRooms.Wide * SaltRooms.High);
        foreach (Room room in new[] { Room.Art, Room.Lessons })
        {
            var lab = new SaltLab(); var rooms = lab.rooms; int kind = (int)SaltRooms.Key(room);
            Ensure(!rooms.CanUse(lab, room) && !rooms.Keep(lab, room, full, out _), room + " waits for its product"); lab.makes.sold[kind] = 1;
            Ensure(!rooms.Keep(lab, room, new string('0', full.Length), out _) && !rooms.Keep(lab, room, "2", out _) && rooms.used[(int)room] == 0, "A bare sheet is not kept");
            Ensure(rooms.Keep(lab, room, full, out int coins) && coins == SaltRooms.FirstPay && lab.makes.pieces[kind] == 0, "The first is a gift"); Ensure(!rooms.Keep(lab, room, full, out _), "The next needs the product");
            lab.makes.pieces[kind] = 3; Ensure(rooms.Keep(lab, room, full, out coins) && coins == 0 && lab.makes.pieces[kind] == 2, "Paid once a day, spent once"); lab.day++;
            Ensure(rooms.Waits(lab, room) && rooms.Keep(lab, room, full, out coins) && coins == SaltRooms.Pay && !rooms.Waits(lab, room), "And the next day again");
        }
        var wash = new SaltLab(); wash.makes.sold[2] = 1; Ensure(!wash.rooms.Blow() && wash.rooms.Lather(wash) && !wash.rooms.Lather(wash) && wash.rooms.breaths == SaltRooms.Breaths, "Soap goes in once");
        for (int i = 0; i < SaltRooms.Breaths; i++) Ensure(wash.rooms.Blow(), "A breath"); Ensure(!wash.rooms.Blow() && wash.rooms.used[1] == 0 && wash.rooms.Lather(wash), "Bursting them all is not the end");
        Ensure(wash.rooms.Blow() && wash.rooms.Free(wash, 20) == SaltRooms.FirstPay && wash.rooms.Free(wash, 9) == 0 && wash.rooms.record == 20, "The record stays"); wash.rooms.breaths = 0;
        wash.makes.pieces[2] = 1; wash.makes.drying = 5; Ensure(!wash.rooms.Lather(wash), "Soft soap is not ready"); wash.makes.drying = 0; Ensure(wash.rooms.Lather(wash) && wash.makes.pieces[2] == 0, "A bar is spent");
        // Every room is reached from every other by its own doors.
        var all = new[] { "hallway", "storage", "greenhouse", SchoolAreas.Courtyard, "exhibition", SaltRooms.Upstairs, SaltRooms.Lessons, SaltRooms.Art, SaltRooms.Wash, Bedroom.Area, Workshop.Area };
        foreach (string from in all) foreach (string to in all.Append("classroom"))
        {
            string at = from; int steps = 0;
            for (; at != to; steps++) { string next = SchoolLayout.Toward(at, to); Ensure(steps < 5 && (at == "hallway" && next == SchoolAreas.Courtyard || SchoolLayout.Doors(at).Any(d => d.to == next)), from + " to " + to + " is lost at " + at); at = next; }
        }
    }

    private static IEnumerable<float> UpstairsRoute(string folder)
    {
        Start("second floor"); GameSaveManager.TestDirectory = Path.Combine(folder, "upstairs"); Relaunch(); yield return 1.5f; RoomRules(); Note("rules hold"); foreach (var wait in Until("the character card", () => Save.Data.profileCompleted || UnityEngine.Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Greeted(); yield return 0.3f;
        Lab.packed = Lab.supplied.salt = 30; Lab.jars = Lab.shelf = Lab.sold = 1; Lab.walked = Lab.paper = Lab.sawCrystals = Lab.planPinned = Lab.tube = Lab.tubeBuilt = true; Lab.products.sold = Lab.products.tried = 1;
        Lab.asks = new SaltAsks { day = "-", seen = true, since = Lab.grow.total }; // random requests have their own check
        LabSchool.GoOut(Game); yield return 1.2f; Lab.jars = 0; foreach (var _ in Phone("up-hall")) yield return 0.1f;
        Game.Areas.Move(SaltRooms.Upstairs); yield return 1.2f; foreach (var _ in Phone("up-locked")) yield return 0.1f; foreach (var _ in Phone("up-locked-16x9", 1280)) yield return 0.1f;
        foreach (var wait in Walk("a shut door", Game.Areas.World(SaltRooms.Upstairs, new Vector2(SchoolLayout.DoorX(SaltRooms.Upstairs, SaltRooms.Art), SchoolAreas.BackWall - 0.6f)))) yield return wait;
        yield return 0.6f; Ensure(Game.Areas.Current == SaltRooms.Upstairs, "It stays shut"); foreach (var _ in Phone("up-shut")) yield return 0.1f;

        foreach (var (room, kind) in new[] { (Room.Art, 1), (Room.Wash, 2), (Room.Lessons, 4) })
        {
            string id = SaltRooms.Id(room); Lab.makes.sold[kind] = Lab.makes.used[kind] = 1; Lab.makes.pieces[kind] = 1; Lab.asks.seen = true; yield return 0.6f;
            Ensure(SaltLead.Area(Lead) == id, "The new room leads: " + Lead);
            Game.Areas.Move(id); yield return 1.4f; Ensure(Glows() > 0, id + " glows"); Tidy(id); foreach (var _ in Phone("up-" + id)) yield return 0.1f; foreach (var _ in Phone("up-" + id + "-16x9", 1280)) yield return 0.1f;
            if (room == Room.Wash) { foreach (var wait in Talk("lasha", "კი", "up-lasha")) yield return wait; } else if (room == Room.Art) { foreach (var wait in Talk("elene", "კი", "up-elene")) yield return wait; } else foreach (var wait in Use(id, LabUpstairs.UseAt((int)room))) yield return wait;
            yield return 0.6f; int coins = Save.Data.chemCoins;
            if (room == Room.Wash)
            {
                var bench = BubbleBench.Current; bench.Lather(); yield return 0.2f; bench.Blow(); while (bench.Size < 0.5f) yield return 0.02f; foreach (var _ in Phone("up-bubble")) yield return 0.02f; bench.Release();
                yield return 0.4f; Ensure(Lab.rooms.record > 10, "A bubble is let go: " + Lab.rooms.record); foreach (var _ in Phone("up-bubble-free")) yield return 0.1f;
                bench.Blow(); for (float end = Time.unscaledTime + 5; bench.Size > 0; ) { Ensure(Time.unscaledTime < end, "It bursts in the end"); yield return 0.05f; } Ensure(Lab.rooms.breaths == SaltRooms.Breaths - 2, "It cost a breath"); bench.Close();
            }
            else
            {
                var bench = DrawBoard.Current; float w = SaltRooms.Wide, h = SaltRooms.High;
                for (int i = 0; i < 12; i++) { float a = i * Mathf.PI / 6, b = a + Mathf.PI / 6; bench.Pick(1); bench.Stroke(new Vector2(w / 2 + 5 * Mathf.Cos(a), h / 2 + 5 * Mathf.Sin(a)), new Vector2(w / 2 + 5 * Mathf.Cos(b), h / 2 + 5 * Mathf.Sin(b))); }
                bench.Pick(2); bench.Stroke(new Vector2(8, 8.5f), new Vector2(8, 9.5f)); bench.Stroke(new Vector2(12, 8.5f), new Vector2(12, 9.5f)); bench.Pick(3); bench.Stroke(new Vector2(7.5f, 5), new Vector2(12.5f, 5)); bench.Stroke(new Vector2(1, 1), new Vector2(5, 1));
                yield return 0.9f; foreach (var _ in Phone("up-draw-" + id)) yield return 0.1f; bench.Keep();
            }
            yield return 0.8f; Ensure(Save.Data.chemCoins == coins + SaltRooms.FirstPay && Lab.makes.pieces[kind] == 1 && Lab.rooms.used[(int)room] == 1, "Paid once and the gift costs nothing: " + (Save.Data.chemCoins - coins)); foreach (var _ in Phone("up-" + id + "-after")) yield return 0.1f;
        }
        string kept = JsonUtility.ToJson(Lab.rooms); Relaunch(); yield return 1.5f; Ensure(kept == JsonUtility.ToJson(Lab.rooms) && Lab.rooms.pictures[0].Length > 9, "Everything stays after a relaunch");
        LabSchool.GoOut(Game); yield return 1; Game.Areas.Move(SaltRooms.Upstairs); yield return 1.2f; foreach (var _ in Phone("up-open")) yield return 0.1f;
        Note("done");
    }
}
