using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Kind = ChemistryGame.Workshop.Kind;
using Stage = ChemistryGame.SaltValve.Stage;

/// <summary>Docs/GAME.md, Phase 8.3: a new game has one lab, the workshop; whoever has used the old line keeps all of it.</summary>
public static partial class ConnectedLabChecks
{
    /// <summary>What a new player must never be offered.</summary>
    private static readonly string[] OldPrompts = { "საფილტრავი", "კრისტალების", "ნახაზი", "ნათურის მაგიდა", "მელნების", "მელნები", "თარო", "დავდგამ", "საამქრო", "მოვაწყობთ", "კასრი", "მარილის ქილა", "თვითმოქმედი ხაზი", "ბატარეა" };

    private static void OneLabRules()
    {
        bool start = ConnectedLab.StartInLab;
        try
        {
            ConnectedLab.StartInLab = false;
            // Nothing a workshop player does brings the old line back.
            var lab = new SaltLab(); Ensure(!lab.OldLab, "A new game has no old line");
            lab.school.visited = lab.school.lampLit = lab.school.iceGone = true; lab.school.pictures = 3; lab.school.lights = 6; lab.school.shown[0] = true; lab.school.valve.stage = Stage.Offered; lab.school.ink.bench = Stage.Offered; lab.products.sold = lab.products.made = 4; lab.jar = lab.supplied.salt = 400; lab.friends.Add("ketevan", 9); lab.friends.Add("luka", 9); lab.friends.See(lab, "ketevan"); lab.friends.See(lab, "luka");
            Ensure(!lab.OldLab && !lab.school.ink.Open(lab) && !lab.school.show.Open(lab) && !lab.school.valve.Open(lab) && !SaltGrow.Open(lab), "The school, its gifts and the product table do not either");
            // Each thing of the old line, once used, keeps it.
            var used = new (string what, Action<SaltLab> with)[]
            {
                ("filter", l => l.paper = true), ("portion", l => l.portions = 1), ("crystals", l => l.sawCrystals = true), ("sale", l => l.sold = 1), ("jar", l => l.jars = 1), ("lamp", l => l.lampPinned = true), ("battery", l => l.battery.worked = true), ("packer", l => l.wing.packer = true),
                ("inks", l => l.school.ink.bench = Stage.Accepted), ("ink pairs", l => l.school.ink.matched = 1), ("barrel", l => l.school.valve.stage = Stage.Accepted), ("exhibition", l => l.school.show.opened = 1), ("glass", l => l.grow.growing[0] = true), ("grown", l => l.grow.taken[1] = 1), ("kept crystal", l => l.grow.stock[2] = 1),
            };
            foreach (var (what, with) in used) { var old = new SaltLab(); with(old); Ensure(JsonUtility.FromJson<SaltLab>(JsonUtility.ToJson(old)).OldLab, "An older save keeps its lab: " + what); }
        }
        finally { ConnectedLab.StartInLab = start; }
    }

    private static string[] Prompts() => UnityEngine.Object.FindObjectsByType<WorldInteractable>(FindObjectsSortMode.None).Where(w => w.Available == null || w.Available()).Select(w => w.PromptText()).ToArray();

    [MenuItem("Chemistry Lab/Check one lab")]
    public static void RunOneLab() => Run(folder => Record("one-lab", OneLabRoute(folder), folder));
    private static IEnumerable<float> OneLabRoute(string folder)
    {
        ConnectedLab.StartInLab = false; Start("one-lab"); GameSaveManager.TestDirectory = Path.Combine(folder, "one-lab"); SaltLabRoom.ClockShift = 0; Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => UnityEngine.Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Card().Confirm();
        foreach (var wait in Until("the first choice", () => WorkshopRoom.Inside && LabUI.AnyOpen, 8)) yield return wait; Named(WorkshopRoom.Name(Kind.Dish)).onClick.Invoke(); yield return 0.6f;
        // Far into the workshop, with everything at school seen, painted and lit.
        var shop = Lab.workshop; shop.taken = 3; shop.found = 255; shop.been = 15; shop.walked = 7; shop.built = shop.invited = shop.cornerSeen = shop.shared = shop.chamberSeen = true; shop.notes = shop.noticed = 1; shop.sown = shop.harvests = 1; shop.corner = 7;
        Lab.school.visited = true; Lab.school.pictures = 1; Lab.school.lights = 1; Lab.school.lightsDay = Lab.day; Save.Commit(); Relaunch(); yield return 1.5f; foreach (var wait in Until("the room", () => !ScreenFade.Busy, 6)) yield return wait; Ensure(!Lab.OldLab, "Still a new game");

        LabSchool.GoOut(Game); yield return 1.2f;
        foreach (string area in new[] { "hallway", "classroom", "storage", "exhibition", SchoolAreas.Courtyard, SaltRooms.Upstairs, "greenhouse" })
        {
            Game.Areas.Move(area); yield return 1.3f; var said = Prompts(); string old = said.FirstOrDefault(p => OldPrompts.Any(p.Contains));
            Ensure(old == null, "Nothing of the old line in " + area + ": " + old); Note(area + ": " + string.Join(" | ", said)); foreach (var _ in Phone("one-" + area)) yield return 0.1f;
            if (area == "classroom")
            {
                foreach (var _ in Phone("one-classroom-16x9", 1280)) yield return 0.1f;
                foreach (var spot in new[] { SaltLabRoom.FilterBench + new Vector2(0, -0.6f), SaltLabRoom.LampAt }) foreach (var wait in Walk("where a bench stood", (Vector2)Game.Personal.RoomOrigin + spot + new Vector2(0, 0.4f))) yield return wait;
                Ensure(!said.Any(p => p.Contains("მოდელი")), "The models are not here"); foreach (var wait in Use(PersonalLab.Area, ProductTable.At + new Vector2(0, -0.6f))) yield return wait; Ensure(LabUI.AnyOpen, "The product table is a free break"); LabUI.CloseTop(); yield return 0.5f;
            }
            if (area == "storage") { foreach (var wait in Use("storage", LabSchool.CratesAt)) yield return wait; Ensure(Lab.school.rocks == 0 && Lab.makes.crateDay == Lab.day, "The crates give kits, not rock salt for a filter that is not there"); }
        }
        foreach (string who in new[] { "ana", "mariam", "luka" }) Ensure(LabSchool.Marker(who) != "?" , who + " wants nothing for the old line");

        // The models, beside the instrument that shows real molecules.
        Game.Areas.Move(Workshop.Chamber); yield return 1.3f; foreach (var _ in Phone("one-chamber")) yield return 0.1f; foreach (var _ in Phone("one-chamber-16x9", 1280)) yield return 0.1f;
        foreach (var (at, kit) in new[] { (MoleculeRoom.AtomsAt, Kits.Atoms), (MoleculeRoom.MoleculesAt, Kits.Molecules) })
        {
            foreach (var wait in Walk("a model table", Game.Areas.World(Workshop.Chamber, at + new Vector2(0, -0.7f)))) yield return wait;
            foreach (var wait in Use(Workshop.Chamber, at + new Vector2(0, -0.6f))) yield return wait; yield return 0.3f; Ensure(Game.Tables.Current == kit, "The model opens"); LabUI.CloseTop(); yield return 0.5f;
        }
        foreach (var wait in Use(Workshop.Chamber, MoleculeRoom.Use)) yield return wait; Ensure(LabUI.AnyOpen, "The chamber still opens"); LabUI.CloseTop(); yield return 0.5f; foreach (var wait in Through(Workshop.Area)) yield return wait; Note("a new game");

        // The same save, had it used the line: every bench is back with what it held.
        Lab.sawCrystals = Lab.paper = Lab.tube = Lab.tubeBuilt = Lab.planPinned = Lab.walked = true; Lab.portions = 3; Lab.sold = Lab.jars = Lab.shelf = 1; Lab.packed += 30; Lab.supplied.salt += 30; Lab.PlaceDish(Lab.narrow, 0); Lab.school.ink.bench = Stage.Claimed; Lab.school.shown[0] = true; Save.Commit(); Relaunch(); yield return 1.5f; foreach (var wait in Until("the room again", () => !ScreenFade.Busy, 6)) yield return wait;
        Ensure(Lab.OldLab && Lab.jars == 1 && Lab.Imbalance() < 0.1f, "Nothing is lost"); LabSchool.GoOut(Game); yield return 1.2f; Game.Areas.Move("classroom"); yield return 1.3f; var kept = Prompts(); foreach (var _ in Phone("one-kept")) yield return 0.1f;
        foreach (string bench in new[] { "საფილტრავი", "კრისტალების მაგიდა", "ნახაზი", "მელნების მაგიდა", "ატომების მოდელი", "მოლეკულების მოდელი" }) Ensure(kept.Any(p => p.Contains(bench)), "An older save keeps " + bench + ": " + string.Join(" | ", kept));
        Game.Areas.Move("exhibition"); yield return 1.2f; Ensure(Prompts().Any(p => p.Contains("თვითმოქმედი ხაზი")), "And Luka's tables"); Note("done");
    }
}
