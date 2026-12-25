using System;
using System.Collections.Generic;
using System.IO;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>HANDOFF Phase 3.3: the whole cast on one sheet, and the same people walking, carrying and talking in the live game.</summary>
public static partial class ConnectedLabChecks
{
    private static readonly string[] Cast = { "teacher", "nika", "mariam", "giorgi", "ana", "luka", "ketevan", "levani", "elene", "lasha" };

    /// <summary>Drawn without Play mode: everyone's portraits.</summary>
    [MenuItem("Chemistry Lab/Draw the cast portraits")]
    public static void Faces()
    {
        var moods = (Mood[])System.Enum.GetValues(typeof(Mood)); const int k = 3, size = 40 * k;
        var sheet = new Texture2D(Cast.Length * size, (moods.Length + 1) * size, TextureFormat.RGB24, false);
        for (int c = 0; c < Cast.Length; c++) for (int r = 0; r <= moods.Length; r++)
        {
            var from = Portraits.Get(Cast[c], r < moods.Length ? moods[r] : Mood.Neutral, r == moods.Length).texture.GetPixels32();
            var to = new Color32[size * size]; for (int i = 0; i < to.Length; i++) to[i] = from[i / size / k * 40 + i % size / k];
            sheet.SetPixels32(c * size, (moods.Length - r) * size, size, size, to);
        }
        File.WriteAllBytes("Logs/cast-faces.png", sheet.EncodeToPNG()); Object.DestroyImmediate(sheet);
    }

    [MenuItem("Chemistry Lab/Check the cast in the game")]
    public static void RunCast() => Run(folder => Record("cast", CastRoute(folder), folder));

    /// <summary>Everyone on screen is the student sheet in their own colours, in its standing and walking columns: the rest hold weapons.</summary>
    private static int Dressed(string when)
    {
        int seen = 0;
        foreach (var art in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
        {
            if (art.name != "Sprite" || !art.enabled || art.sprite == null || art.sharedMaterial.shader.name != "Chemistry/PixelCharacter") continue;
            Ensure(art.sprite.rect.x < 4 * 32, art.transform.parent.name + " holds no weapon " + when); seen++;
        }
        return seen;
    }

    private static IEnumerable<float> CastRoute(string folder)
    {
        // The demo is on screen first: its teacher at the desk and everyone with a timetable.
        yield return 1f; int demo = Dressed("in the demo"); Ensure(demo >= 3, "The demo's people are drawn: " + demo);
        Game.Areas.Move("classroom"); yield return 1f; Game.player.GetComponent<Rigidbody2D>().position = (Vector2)Game.Dialogue.Teacher.transform.position + new Vector2(1.6f, -1.6f); yield return 0.5f; foreach (var _ in Phone("cast-demo")) yield return 0.1f;
        GameSaveManager.TestDirectory = Path.Combine(folder, "cast"); Relaunch(); yield return 1.5f; foreach (var wait in Introduced()) yield return wait;
        Start("dialogue and the ID card"); foreach (var _ in Phone("cast-dialogue")) yield return 0.3f; Game.Dialogue.End(); Lab.products.saltOffered = true; yield return 0.3f;
        var card = Object.FindAnyObjectByType<CharacterCreationUI>(); card.OpenIdCard(() => { }); yield return 0.5f; card.SelectAppearance(1, 5, 2); yield return 0.2f;
        foreach (var _ in Phone("cast-card")) yield return 0.3f; card.NameInput.text = "ნინო"; card.Confirm(); yield return 2.5f; Ensure(!LabUI.AnyOpen, "The card is printed");

        Start("walking and carrying");
        Lab.walked = Lab.sawCrystals = true; Lab.PlacePaper(); Lab.PlaceBeaker(); Lab.PourSample(); Run(Lab, 30); Lab.TakeBeaker(); yield return 0.3f;
        var frames = new HashSet<string>(); var sides = new HashSet<string>();
        var origin = (Vector2)Game.Personal.RoomOrigin; var body = Game.player.GetComponent<Rigidbody2D>(); var art = Game.player.transform.Find("Sprite").GetComponent<SpriteRenderer>();
        body.position = origin + new Vector2(0, 0.5f); yield return 0.3f;
        int n = 0;
        foreach (var way in new[] { new Vector2(-2.4f, 0), new Vector2(2.4f, 0), new Vector2(0, -1.6f), new Vector2(0, 1.6f) })
        {
            Game.player.WalkTo(body.position + way); bool shot = false;
            for (float t = 0; t < 1.2f && Game.player.Walking; t += 0.02f)
            {
                yield return 0.02f; frames.Add(art.sprite.rect.ToString()); if (body.linearVelocity.sqrMagnitude > 1) sides.Add("row " + (int)art.sprite.rect.y / 32); Ensure(art.sprite.rect.x < 4 * 32, "No weapon while walking");
                Ensure(Game.player.transform.Find("ჭიქა ხელში").GetComponent<SpriteRenderer>().enabled, "The beaker is carried");
                Ensure(art.transform.localPosition == Vector3.zero, "The figure stays on its feet");
                if (t > 0.3f && !shot) { shot = true; foreach (var _ in Phone("cast-carry-" + n)) yield return 0.02f; }
            }
            Game.player.StopWalk(); n++; yield return 0.2f;
        }
        Note(frames.Count + " frames, facing " + string.Join(", ", sides)); Ensure(sides.Count >= 4 && frames.Count >= 8, "All four ways are walked: " + string.Join(", ", sides) + "; " + frames.Count + " frames"); Dressed("in the lab");

        Start("the school"); Lab.PlaceBeaker(); Lab.packed = Lab.supplied.salt = 30; Lab.jars = Lab.shelf = 1; Lab.paper = true;
        Save.Data.equippedLabCoatID = "coat_white"; Save.Data.equippedHatOrGogglesID = "goggles_clear"; Save.Commit(); yield return 0.2f;
        LabSchool.GoOut(Game); yield return 1.2f; int met = 0;
        foreach (string area in new[] { "hallway", "classroom", "storage", "exhibition", SchoolAreas.Courtyard })
        {
            if (area != "hallway") { Game.Areas.Move(area); yield return 1.2f; }
            if (area == "classroom") { Save.Data.equippedHatOrGogglesID = "hat_violet"; Save.Commit(); }
            if (area == "storage") { Save.Data.equippedHatOrGogglesID = "weekly_crown"; Save.Data.equippedLabCoatID = "coat_yellow"; Save.Commit(); }
            var here = Game.Classmates.FindAll(who => who.Def.Schedule[0].area == area); met += here.Count; Dressed("in " + area); Ensure(here.Count > 0, "Someone is in " + area);
            body.position = (Vector2)here[0].transform.position + new Vector2(1.4f, 0); yield return 0.4f; foreach (var _ in Phone("cast-at-" + area)) yield return 0.05f;
            if (area != "hallway") continue;
            here[0].Talk(); yield return 0.8f; foreach (var _ in Phone("cast-classmate")) yield return 0.1f; Game.Dialogue.End(); yield return 0.3f;
        }
        Ensure(met == 6, "All six classmates are met, not " + met); Note(met + " classmates met");
    }
}
