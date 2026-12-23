using System.Collections.Generic;
using System.IO;
using ChemistryGame;
using UnityEditor;
using UnityEngine;

/// <summary>
/// HANDOFF Phase 3.2: the redrawn line in the live lab. A newcomer's filter, a carried beaker, then the returning player's line
/// while a batch rides to the packer; nothing hangs over a wall, and every machine can still be reached.
/// </summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check the salt line's art: first benches")]
    public static void RunLine() => Run(folder => Record("line", LineRoute(folder), folder));
    [MenuItem("Chemistry Lab/Check the salt line's art: packer")]
    public static void RunPacking() => Run(folder => Record("packing", PackingRoute(folder), folder));

    /// <summary>What is drawn on the benches stays inside the room and under its ceiling.</summary>
    private static void InsideWalls(string when)
    {
        Vector2 low = Game.Personal.RoomMinimum + new Vector2(0.75f, 0.75f), high = Game.Personal.RoomMaximum - new Vector2(0.75f, 0);
        int seen = 0;
        foreach (var art in GameObject.Find("ორი მაგიდა").GetComponentsInChildren<SpriteRenderer>())
        {
            if (!art.enabled || art.sprite == null || !art.sprite.name.StartsWith("line_")) continue;
            var b = art.bounds; seen++;
            Ensure(b.min.x >= low.x - 0.01f && b.max.x <= high.x + 0.01f && b.min.y >= low.y - 0.01f && b.max.y <= high.y + 0.01f, art.name + " crosses a wall " + when + ": " + b);
        }
        Ensure(seen > 0, "The line is drawn " + when); Note(seen + " pieces of the line inside the walls " + when);
    }

    private static IEnumerable<float> LineRoute(string folder)
    {
        GameSaveManager.TestDirectory = Path.Combine(folder, "line"); Relaunch(); yield return 1.5f; Greeted(); yield return 0.3f;
        Start("the first bench, and a beaker in the hand");
        Lab.walked = Lab.sawCrystals = true; Lab.PlacePaper(); Lab.PlaceBeaker(); Lab.PourSample(); Lab.PlaceDish(Lab.narrow, 0); Lab.PlaceDish(Lab.wide, 1); Lab.shelf = 2; Lab.jars = 4;
        yield return 2f; foreach (var _ in Phone("line-filter")) yield return 0.3f;
        Run(Lab, 30); Lab.TakeBeaker(); Ensure(Lab.beakerPlace == SaltLab.Place.Hand && !Lab.beaker.Empty, "The beaker is in the hand");
        foreach (var wait in Walk("the dishes", InLab(AtDishes))) yield return wait;
        Note("one room pixel on a 720-line screen: " + (720 / (Camera.main.orthographicSize * 2 * LabFixtures.PixelsPerUnit)).ToString("0.000") + " screen pixels");
        foreach (var _ in Phone("line-carry")) yield return 0.3f; InsideWalls("with the first benches");
    }

    private static IEnumerable<float> PackingRoute(string folder)
    {
        string profile = Path.Combine(folder, "packing"); Directory.CreateDirectory(Path.Combine(profile, ConnectedLab.Folder));
        File.Copy(Fixture, Path.Combine(profile, ConnectedLab.Folder, "chem-lab.json"), true); // the returning player's lab; RunShow walks it
        GameSaveManager.TestDirectory = profile; Relaunch(); yield return 1.5f;
        Start("a batch is packed"); Ensure(Lab.narrow.Ready, "A dry dish waits");
        foreach (var at in new[] { AtFilter, AtDishes, LabWing.PackerAt + new Vector2(0, -1), SaltLabRoom.ShelfSpots[1] + new Vector2(0, -0.9f) })
        { foreach (var wait in Press(at)) yield return wait; Ensure(LabUI.AnyOpen, "A window opens at " + at); LabUI.CloseTop(); yield return 0.5f; }
        Game.player.GetComponent<Rigidbody2D>().position = (Vector2)Game.Personal.RoomOrigin + new Vector2(0, 0.6f); yield return 1f;
        InsideWalls("with the whole line");
        var wing = Object.FindAnyObjectByType<LabWing>(); int boxed = Lab.wing.boxed;
        Lab.supplied.salt += 30; Lab.jar += 30; Lab.wing.stopped = false; // enough loose salt that this dish fills a jar
        yield return 0.7f; Ensure(wing.OnBelt > 0, "The waiting dry dish rides to the packer"); Lab.FillTank(); foreach (var _ in Phone("line-chute")) yield return 0.1f;
        yield return 0.9f; foreach (var _ in Phone("line-packing")) yield return 0.1f;
        yield return 0.3f; foreach (var _ in Phone("line-packing-16x9", 1280)) yield return 0.1f;
        Run(Lab, 500); yield return 2f; Ensure(Lab.wing.boxed > boxed && Lab.Imbalance() < 0.05f, "Jars are packed: " + boxed + " to " + Lab.wing.boxed);
        foreach (var _ in Phone("line-done")) yield return 0.3f;
    }
}
