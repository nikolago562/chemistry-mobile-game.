using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;

/// <summary>HANDOFF Phase 3.5: through every door on foot, both ends of every room at phone and desktop shapes, one pixel size and nothing through a wall.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check travel: returning player")]
    public static void RunTravel() => Run(folder => Record("travel", TravelRoute(folder), folder));

    /// <summary>What stands in a room: drawn at the room's pixel size and between its side walls.</summary>
    private static void Tidy(string id)
    {
        var def = SchoolAreas.Def(id); var room = Game.Areas.Room(id); var sizes = new HashSet<string>(); var outside = new HashSet<string>();
        foreach (var art in room.GetComponentsInChildren<SpriteRenderer>())
        {
            if (!art.enabled || art.sprite == null || art.color.a < 0.05f || art.GetComponentInParent<Animator>() != null) continue;
            float pixel = art.sprite.pixelsPerUnit / Mathf.Abs(art.transform.lossyScale.x), up = art.sprite.pixelsPerUnit / Mathf.Abs(art.transform.lossyScale.y);
            bool plain = art.sprite.rect.width <= 4 && art.sprite.rect.height <= 4; // a stretched flat colour has no pixels to compare
            if (!plain && art.sprite.texture.filterMode == FilterMode.Point && (Mathf.Abs(pixel - 24) > 0.1f || Mathf.Abs(up - 24) > 0.1f)) sizes.Add(art.name + " " + pixel.ToString("0") + "x" + up.ToString("0"));
            if (art.sortingOrder > -290 && (art.bounds.min.x < def.Origin.x - def.HalfWidth - 0.5f || art.bounds.max.x > def.Origin.x + def.HalfWidth + 0.5f)) outside.Add(art.name + " " + (art.bounds.min.x - def.Origin.x).ToString("0.0") + ".." + (art.bounds.max.x - def.Origin.x).ToString("0.0"));
        }
        foreach (var door in room.GetComponentsInChildren<AreaDoor>())
            foreach (var art in room.GetComponentsInChildren<SpriteRenderer>())
                Ensure(art.sortingOrder != 6 || !art.enabled || art.bounds.max.y < def.Origin.y + SchoolAreas.BackWall + 0.3f || Mathf.Abs(art.bounds.center.x - door.transform.position.x) > art.bounds.extents.x + 0.55f || art.GetComponentInParent<Animator>() != null || Mathf.Abs(door.transform.position.y - def.Origin.y - SchoolAreas.BackWall) > 1, art.name + " covers a door in " + id);
        Ensure(outside.Count == 0, id + " past the walls: " + string.Join(", ", outside)); Ensure(!sizes.Any(s => s.StartsWith("კარის")), id + ": signs at the room's pixel size: " + string.Join(", ", sizes));
        Note(id + " other pixel sizes: " + string.Join(", ", sizes));
    }

    private static IEnumerable<float> BothEnds(string id)
    {
        var def = SchoolAreas.Def(id); var body = Game.player.GetComponent<Rigidbody2D>(); Vector2 at = body.position; Tidy(id);
        foreach (var _ in Phone("travel-" + id + "-door")) yield return 0.05f;
        foreach (int side in new[] { -1, 1 })
        {
            body.position = def.Origin + new Vector2(side * (def.HalfWidth - 1.2f), -0.9f); yield return 0.9f;
            foreach (var _ in Phone("travel-" + id + (side < 0 ? "-left" : "-right"))) yield return 0.05f;
            if (side > 0) foreach (var _ in Phone("travel-" + id + "-16x9", 1280)) yield return 0.05f;
        }
        body.position = at; yield return 0.3f;
    }

    [MenuItem("Chemistry Lab/Check travel: every door on foot")]
    public static void RunDoors() => Run(folder => Record("doors", DoorsRoute(folder), folder));

    private static IEnumerable<float> DoorsRoute(string folder)
    {
        string profile = Path.Combine(folder, "doors"); Directory.CreateDirectory(Path.Combine(profile, ConnectedLab.Folder));
        File.Copy(Fixture, Path.Combine(profile, ConnectedLab.Folder, "chem-lab.json"), true);
        GameSaveManager.TestDirectory = profile; Relaunch(); yield return 1.5f; Start("every door");
        LabSchool.GoOut(Game); yield return 0.9f; Lab.makes.sold = new[] { 1, 1, 1, 1, 1, 0, 0 };
        const string up = SaltRooms.Upstairs;
        foreach (string to in new[] { "storage", "hallway", "reading", "hallway", up, SaltRooms.Lessons, up, SaltRooms.Art, up, "exhibition", up, SaltRooms.Wash, up, "hallway", "greenhouse", SchoolAreas.Courtyard, "greenhouse", "hallway", SchoolAreas.Courtyard, "hallway", Bedroom.Area, "hallway", "classroom" })
        {
            string from = Game.Areas.Current;
            var door = Game.Areas.Room(from).GetComponentsInChildren<AreaDoor>().First(d => d.To == to);
            foreach (var wait in Walk(from + " to " + to, door.transform.position)) yield return wait;
            yield return 0.3f; if (to == "classroom") { Ensure(Game.Personal.Inside, "Home again"); break; }
            Ensure(Game.Areas.Current == to, "The door leads from " + from + " to " + to + ", not " + Game.Areas.Current);
            var feet = Game.player.GetComponent<Rigidbody2D>().position; var def = SchoolAreas.Def(to);
            Ensure(Mathf.Abs(feet.x - def.Origin.x) < def.HalfWidth && feet.y > def.Origin.y + def.Front && feet.y < def.Origin.y + SchoolAreas.BackWall, "Arrives inside " + to);
            yield return 1f; Ensure(Game.Areas.Current == to && !Physics2D.OverlapPointAll(feet).Any(c => !c.isTrigger && c.attachedRigidbody != Game.player.GetComponent<Rigidbody2D>()), "Stands free in " + to);
            if (to != "greenhouse" || from != "hallway") continue;
            Lab.school.flowers = 0; Lab.school.flowersDay = -1;
            foreach (var wait in Walk("the last bed", def.Origin + new Vector2(6, -1.4f))) yield return wait;
            yield return 0.4f; Ensure(TouchControls.Instance.Action != null, "The last bed offers a button");
            TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.3f; Ensure(Lab.school.flowers == 2, "Flowers are picked at any bed");
        }
        foreach (var _ in Phone("doors-home")) yield return 0.1f; Note("done");
    }

    private static IEnumerable<float> TravelRoute(string folder)
    {
        string profile = Path.Combine(folder, "travel"); Directory.CreateDirectory(Path.Combine(profile, ConnectedLab.Folder));
        File.Copy(Fixture, Path.Combine(profile, ConnectedLab.Folder, "chem-lab.json"), true);
        GameSaveManager.TestDirectory = profile; Relaunch(); yield return 1.5f;
        Start("the expanded lab"); foreach (var _ in Phone("travel-lab")) yield return 0.05f; foreach (var _ in Phone("travel-lab-16x9", 1280)) yield return 0.05f;
        LabSchool.GoOut(Game); yield return 0.9f;
        foreach (string id in new[] { "hallway", Bedroom.Area, "storage", "reading", "exhibition", "greenhouse", SchoolAreas.Courtyard, SaltRooms.Upstairs, SaltRooms.Lessons, SaltRooms.Art, SaltRooms.Wash })
        {
            if (Game.Areas.Current != id) { Game.Areas.Move(id); yield return 0.9f; }
            Start(id); foreach (var wait in BothEnds(id)) yield return wait;
        }
        Note("done");
    }
}
