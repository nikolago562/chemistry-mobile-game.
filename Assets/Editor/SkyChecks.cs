using System;
using System.Collections.Generic;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Kind = ChemistryGame.GlassLook.Kind;

/// <summary>After the five test players: the far goal (a glass roof and a telescope), decorating the bedroom with a preview, a pause after a finished job, atoms that stay on the table, and Elene's hair.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check the glass roof")]
    public static void RunSky() => Run(folder => Record("sky", SkyRoute(folder), folder));
    [MenuItem("Chemistry Lab/Check decorating the bedroom")]
    public static void RunOwnRoom() => Run(folder => Record("own-room", OwnRoom(folder), folder));
    [MenuItem("Chemistry Lab/Check the pause and what stays")]
    public static void RunKept() => Run(folder => Record("kept", KeptRoute(folder), folder));
    public static string SkyRulesOnly() { trace = new System.Text.StringBuilder(); try { SkyRules(); return "PASS\n" + trace; } catch (Exception e) { return "FAIL " + e.Message + "\n" + trace; } }

    private static void SkyRules()
    {
        // The far goal: dear, bought once, kept, and nobody's way is closed by the telescope wherever the tables stood.
        var lab = new GlassLab(); lab.Settle(); int coins = GlassLab.SkyPrice - 1; Ensure(!lab.BuySky(ref coins) && !lab.look.sky, "Not for less"); coins = GlassLab.SkyPrice + 5; Ensure(lab.BuySky(ref coins) && coins == 5 && lab.look.sky, "Bought"); coins = 9999; Ensure(!lab.BuySky(ref coins) && coins == 9999, "Once");
        lab.look.stars = 5; var again = JsonUtility.FromJson<GlassLab>(JsonUtility.ToJson(lab)); again.Settle(); Ensure(again.look.sky && again.look.stars == 5, "Saved"); var old = JsonUtility.FromJson<GlassLab>("{}"); old.Settle(); Ensure(!old.look.sky && !old.look.skySeen, "A save from before has none");
        int moved = 0, places = 0; for (float x = -4; x <= 4; x += 0.5f) for (float y = -2; y <= 1.5f; y += 0.5f) { var one = new GlassLab(); one.Settle(); if (!one.Free(0, new Vector2(x, y))) continue; places++; one.stands[0].x = x; one.stands[0].y = y; int purse = 5000; one.BuySky(ref purse); var s = one.stands[0]; if (s.x != x || s.y != y) moved++; Ensure(one.Free(0, new Vector2(s.x, s.y)), "The way stays open with a table at " + x + ", " + y); }
        Ensure(moved < places / 3, "Few tables have to move: " + moved + " of " + places); Note("telescope: " + moved + " of " + places + " table places have to change");
        Ensure(SkyBench.Sights.Length <= 30 && SkyBench.Sights.Select(s => s.name).Distinct().Count() == SkyBench.Sights.Length, "Every sight has its name"); for (int i = 0; i < SkyBench.Sights.Length; i++) for (int k = 0; k < i; k++) Ensure((SkyBench.Sights[i].at - SkyBench.Sights[k].at).magnitude > 200, SkyBench.Sights[i].name + " is far enough from " + SkyBench.Sights[k].name);
        // Atoms that are left come back as they were.
        var random = new System.Random(5); for (int game = 0; game < 300; game++)
        {
            var t = new AtomBoard(); int n = random.Next(1, AtomBoard.Most + 1); for (int i = 0; i < n; i++) t.Add((AtomBoard.Atom)random.Next(5), new Vector2(random.Next(-300, 300), random.Next(-200, 200))); for (int i = 0; i < 30; i++) { if (t.Bonds.Count > 0 && random.Next(3) == 0) t.Tap(t.Bonds[random.Next(t.Bonds.Count)]); else t.Join(t.Atoms[random.Next(n)], t.Atoms[random.Next(n)]); }
            var left = JsonUtility.FromJson<AtomBoard.Left>(JsonUtility.ToJson(t.Pack(new Vector2(40, 0)))); var back = AtomBoard.Unpack(left, new Vector2(90, 0)); Ensure(back != null && back.Atoms.Count == n && back.Bonds.Count == t.Bonds.Count && back.Bonds.Sum(b => b.N) == t.Bonds.Sum(b => b.N), "All of it is back"); Ensure(string.Join("|", back.Groups().Select(g => back.Sign(g)).OrderBy(s => s)) == string.Join("|", t.Groups().Select(g => t.Sign(g)).OrderBy(s => s)), "Joined the same way"); Ensure((back.Atoms[0].At - t.Atoms[0].At - new Vector2(50, 0)).magnitude < 0.01f, "Where it lay");
        }
        Ensure(AtomBoard.Unpack(null, Vector2.zero) == null && AtomBoard.Unpack(new AtomBoard.Left(), Vector2.zero) == null && AtomBoard.Unpack(new AtomBoard.Left { kinds = new[] { 77 }, at = new Vector2[1] }, Vector2.zero) == null && AtomBoard.Unpack(new AtomBoard.Left { kinds = new[] { 0, 0 }, at = new Vector2[2], bonds = new[] { 0, 1, 3 } }, Vector2.zero) == null, "A broken save is an empty table");
        Ensure(NpcHair.Style("elene") > 0 && NpcHair.Style("nika") == 0, "Elene's curls"); Note("sky rules done");
    }

    private static void Rich() { for (int i = 0; i < Compact.supplies.Length; i++) Compact.supplies[i] = true; for (int i = 1; i < GlassTable.Recipes; i++) { Plain.made[i] = 1; Compact.points[i] = 9; } for (int i = 0; i < Compact.grades.Length; i++) Compact.grades[i] = GlassLab.Top((GlassLab.Upgrade)i); Compact.sold[2] = 9; Compact.sold[1] = Compact.sold[3] = 3; Compact.bought = Compact.sent = Compact.look.seen = true; Work.seen = true; Work.steps[0] = 7; }

    private static IEnumerable<float> SkyRoute(string folder)
    {
        SkyRules(); foreach (var w in Known(folder, "sky")) yield return w; SetHour(12); Rich(); Save.Data.chemCoins = 1200; yield return 1; Ensure(NextCard.Current.Words.Contains("შუშის სახურავი") && NextCard.Current.Words.Contains("1200/2400"), "The far goal stands on the card: " + NextCard.Current.Words); foreach (var w in Both("sky-goal")) yield return w;
        Named("შემდეგი").onClick.Invoke(); yield return 1.4f; Ensure(NextCard.Current.Words == "", "The card is not in the way"); Ensure(Styler != null && GlassRoom.Instance.Dreaming && GlassRoom.Instance.Roofed && !Compact.look.sky && !Named(GlassStyle.Buy).interactable, "It is seen before it is paid"); foreach (var w in Both("sky-offer")) yield return w; Ensure(Unhidden() == 0, "No words are cut");
        Named(GlassLook.Title(Kind.Wall)).onClick.Invoke(); yield return 0.5f; Ensure(!GlassRoom.Instance.Roofed, "And gone again"); LabUI.CloseTop(); yield return 0.8f; Ensure(!GlassRoom.Instance.Roofed && Styler == null, "Nothing stays unpaid");
        Save.Data.chemCoins = 2600; Ensure(Compact.look.skySeen, "It was looked at"); GlassStyle.Open(); yield return 1; foreach (var w in Both("sky-button")) yield return w; Named(GlassStyle.Roof).onClick.Invoke(); yield return 0.6f; Named(GlassStyle.Buy).onClick.Invoke(); yield return 0.8f; Ensure(Compact.look.sky && Save.Data.chemCoins == 200 && GlassRoom.Instance.Roofed, "The roof is there"); foreach (var w in Both("sky-paid")) yield return w; LabUI.CloseTop(); yield return 1;
        Ensure(!NextCard.Current.Words.Contains("სახურავი"), "The goal is reached");
        // By day it only says when to come; in the evening and at night the sky is there.
        var use = GlassLab.ScopeAt + new Vector2(-0.9f, 0.2f); var body = Game.player.GetComponent<Rigidbody2D>(); body.position = GlassRoom.Instance.World(new Vector2(0, 3)); yield return 1; foreach (var w in Both("sky-day")) yield return w; foreach (var w in PressAt(use)) yield return w; Ensure(SkyBench.Current == null, "No stars at noon"); foreach (var _ in Phone("sky-noon")) yield return 0.05f;
        SetHour(18.4f); body.position = GlassRoom.Instance.World(new Vector2(0, 3)); yield return 1; foreach (var _ in Phone("sky-evening")) yield return 0.05f; SetHour(21.4f); yield return 1; foreach (var w in Both("sky-night")) yield return w; body.position = GlassRoom.Instance.World(use); yield return 1; foreach (var _ in Phone("sky-night-floor")) yield return 0.05f;
        foreach (var w in PressAt(use)) yield return w; yield return 0.5f; var sky = SkyBench.Current; Ensure(sky != null, "The telescope opens"); foreach (var w in Both("sky-start")) yield return w; Ensure(Unhidden() == 0, "No words are cut");
        for (int i = 0; i < SkyBench.Sights.Length; i++)
        {
            for (int k = 0; k < 400 && (SkyBench.Sights[i].at - sky.At).magnitude > 30; k++) { sky.Turn(Vector2.ClampMagnitude(sky.At - SkyBench.Sights[i].at, 60)); yield return 0.01f; }
            int which = i; foreach (var w in Until(SkyBench.Sights[i].name, () => sky.Held == which, 3)) yield return w; yield return 0.3f; Ensure(sky.Words == SkyBench.Sights[i].words && SkyBench.Seen == i + 1, "It says something"); foreach (var _ in Phone("sky-sight-" + i)) yield return 0.05f;
        }
        sky.Turn(new Vector2(-9000, 9000)); yield return 1; Ensure(sky.Held == -1, "An empty corner"); foreach (var w in Both("sky-all-seen")) yield return w; LabUI.CloseTop(); yield return 0.6f; Ensure(SkyBench.Current == null, "And back");
        // With the second room, and after a restart.
        Save.Data.chemCoins = 900; Ensure(Compact.BuyWing(ref Save.Data.chemCoins), "A second room"); yield return 0.8f; body.position = GlassRoom.Instance.World(new Vector2(11, 2.6f)); yield return 1; foreach (var w in Both("sky-wing")) yield return w;
        Save.Commit(); Save.Reload(); yield return 2.5f; Game.Areas.Move(GlassRoom.Area); yield return 1.3f; Ensure(Compact.look.sky && GlassRoom.Instance.Roofed && SkyBench.Seen == SkyBench.Sights.Length, "All of it is saved"); GlassBench.Open(0); yield return 0.8f; foreach (var _ in Phone("sky-bench")) yield return 0.05f; LabUI.CloseTop(); yield return 0.5f; Note("done");
    }

    private static IEnumerable<float> OwnRoom(string folder)
    {
        foreach (var w in Known(folder, "own-room")) yield return w; SetHour(12); Save.Data.chemCoins = 100; Game.Areas.Move(Bedroom.Area); yield return 1.3f; foreach (var w in Use(Bedroom.Area, Bedroom.StandUse)) yield return w; yield return 1.2f; var own = BedroomStyle.Current; Ensure(own != null, "The list is at the side"); foreach (var w in Both("own-room-open")) yield return w;
        int things() => Bedroom.Root.GetComponentsInChildren<PersonalEquipment>().Length; var price = new Func<string, int>(id => PersonalLab.Catalog.First(c => c.ID == id).Price); var dear = LabHome.Decor.First(id => price(id) > 100); int had = things(), coins = Save.Data.chemCoins;
        Named(dear).onClick.Invoke(); yield return 0.4f; Ensure(Game.Personal.Tried != null && things() == had + 1 && !Named(GlassStyle.Buy).interactable && Save.Data.chemCoins == coins && !Save.Data.ownedLabItems.Contains(dear), "Too dear, but seen"); foreach (var w in Both("own-room-dear")) yield return w; Ensure(Unhidden() == 0, "No words are cut");
        LabUI.CloseTop(); yield return 0.8f; Ensure(Game.Personal.Tried == null && things() == had && BedroomStyle.Current == null && Save.Data.labPlacements.Count == had, "What is not paid does not stay");
        Save.Data.chemCoins = 9000; BedroomStyle.Open(); yield return 1; own = BedroomStyle.Current; coins = Save.Data.chemCoins;
        foreach (string id in new[] { "aquarium", "rug", "poster_table", "plasma" }) { Named(id).onClick.Invoke(); yield return 0.2f; var at = Game.Personal.Tried; Ensure(at != null, id + " is tried on"); Named(GlassStyle.Buy).onClick.Invoke(); yield return 0.3f; coins -= price(id); var stands = Save.Data.labPlacements.Find(p => p.itemID == id); Ensure(Save.Data.chemCoins == coins && stands != null && stands.column == at.column && Game.Personal.Tried == null, id + " stays where it was seen"); }
        foreach (var w in Both("own-room-four")) yield return w; var tank = Save.Data.labPlacements.Find(p => p.itemID == "aquarium"); own.Touch(Game.Personal.Spot(tank.column, tank.row) + new Vector2(0, 0.6f)); yield return 0.3f; Ensure(own.Chosen == "aquarium", "A finger on the aquarium picks it: " + own.Chosen); int slot = tank.column;
        Named(BedroomStyle.Move).onClick.Invoke(); yield return 0.3f; Ensure(Save.Data.labPlacements.Find(p => p.itemID == "aquarium").column != slot && Save.Data.chemCoins == coins, "Moved for free"); foreach (var _ in Phone("own-room-moved")) yield return 0.05f; Named(BedroomStyle.Away).onClick.Invoke(); yield return 0.3f; Ensure(!Save.Data.labPlacements.Exists(p => p.itemID == "aquarium") && Save.Data.ownedLabItems.Contains("aquarium"), "Put away"); foreach (var _ in Phone("own-room-away")) yield return 0.05f; Named(BedroomStyle.Put).onClick.Invoke(); yield return 0.3f; Ensure(Save.Data.labPlacements.Exists(p => p.itemID == "aquarium"), "And back");
        // More things than places.
        foreach (string id in LabHome.Decor) if (!Save.Data.ownedLabItems.Contains(id)) { Named(id).onClick.Invoke(); yield return 0.15f; if (Game.Personal.Tried == null) { Ensure(!Named(GlassStyle.Buy).interactable && own.Words.Contains("ადგილი"), "No place: nothing is sold"); Note("no place for " + id); continue; } Named(GlassStyle.Buy).onClick.Invoke(); yield return 0.15f; Ensure(Save.Data.labPlacements.Exists(p => p.itemID == id), id + " stands"); }
        foreach (var w in Both("own-room-full")) yield return w; Ensure(Unhidden() == 0, "No words are cut");
        // Walls and floor.
        foreach (var bare in from x in Enumerable.Range(-12, 25) from y in new[] { 9f, 8f, 7f, 6f } select new Vector2(x * 0.5f, y)) { own.Touch(bare); if (own.At == BedroomStyle.Page.Wall) break; } yield return 0.3f; Ensure(own.At == BedroomStyle.Page.Wall, "Bare wall between the things opens the walls"); string wall = Save.Data.labWall; Named("plum").onClick.Invoke(); yield return 0.3f; Ensure(Save.Data.labWall == wall, "Only tried on"); foreach (var _ in Phone("own-room-wall")) yield return 0.05f; foreach (string one in new[] { "sage", "clay" }) { Named(one).onClick.Invoke(); yield return 0.3f; foreach (var _ in Phone("own-room-wall-" + one)) yield return 0.05f; } own.Turn(BedroomStyle.Page.Floor); yield return 0.2f; coins = Save.Data.chemCoins; Named("mint").onClick.Invoke(); yield return 0.2f; Named(GlassStyle.Buy).onClick.Invoke(); yield return 0.3f; Ensure(Save.Data.labFloor == "mint" && Save.Data.chemCoins == coins - 120, "The floor is paid"); foreach (var w in Both("own-room-floor")) yield return w; Named("cream").onClick.Invoke(); yield return 0.2f; Ensure(Save.Data.labFloor == "cream", "What is owned needs no asking"); LabUI.CloseTop(); yield return 1; foreach (var _ in Phone("own-room-after")) yield return 0.05f; Note("done");
    }

    private static IEnumerable<float> KeptRoute(string folder)
    {
        foreach (var w in Known(folder, "kept")) yield return w; SetHour(12); Rich(); Compact.look.sky = true; Save.Data.chemCoins = 50; Game.Areas.Move(GlassRoom.Area); foreach (var w in Until("the arrow", () => Pointer.Instance.Arrow, 25)) yield return w;
        // A finished job is followed by quiet.
        Compact.guest = 1; Compact.heard = true; yield return 0.5f; Compact.stock[(int)Compact.Waiting.Want] = 1; int purse = 0; Compact.Give(ref purse); foreach (var w in Until("quiet", () => Pointer.Instance.Resting && !Pointer.Instance.Arrow, 2)) yield return w; float from = Time.time; Compact.wait = 9999; while (Time.time - from < 10) { Ensure(!Pointer.Instance.Arrow && string.IsNullOrEmpty(Pointer.Instance.Words), "Nobody sends the player on: " + Pointer.Instance.Words); yield return 0.3f; } foreach (var w in Until("the next thing", () => Pointer.Instance.Arrow, 12)) yield return w; Note("quiet for " + (Time.time - from).ToString("0") + " s");
        // A tap on a wall or outside the room ends at the nearest floor; nobody shuffles about there.
        var legs = Game.player.GetComponent<Rigidbody2D>(); foreach (var far in new[] { new Vector2(-3.3f, 8), new Vector2(-9.5f, -2.2f), new Vector2(9.5f, 1), new Vector2(3, -6) }) { legs.position = GlassRoom.Instance.World(new Vector2(0, 2.6f)); yield return 0.3f; Game.player.WalkTo(GlassRoom.Instance.World(far)); float start = Time.time; while (Game.player.Walking && Time.time - start < 9) yield return 0.05f; Note("to " + far + ": " + (Time.time - start).ToString("0.0") + " s, ended " + (legs.position - GlassRoom.Instance.World(far)).magnitude.ToString("0.0") + " away"); Ensure(Time.time - start < 4, "No shuffling at a wall"); }
        // The top of the board means the board.
        var top = SchoolHouse.Use(SaltLead.Spot.Tasks) + SchoolAreas.Def(SchoolHouse.Area).Origin + new Vector2(-1.3f, 3.9f); Game.Areas.Move(SchoolHouse.Area); yield return 1.2f; Ensure(Focus.At(top) != null && (Focus.At(top).Spot - top).magnitude < 4.5f, "The upper edge of the board");
        // Atoms stay where they were left, with their hands.
        Work.steps[0] = 1; Game.Areas.Move(SchoolHouse.Area); yield return 1.2f; AtomBench.Open(); yield return 0.6f; var table = Atoms.Table; table.Add(AtomBoard.Atom.C, Atoms.Cloth.center); table.Add(AtomBoard.Atom.O, Atoms.Cloth.center + new Vector2(95, 0)); table.Add(AtomBoard.Atom.H, Atoms.Cloth.center + new Vector2(-150, 90)); table.Join(table.Atoms[0], table.Atoms[1]); table.Tap(table.Bonds[0]); yield return 1; foreach (var _ in Phone("kept-before")) yield return 0.05f; var at = table.Atoms[2].At - Atoms.Cloth.center; LabUI.CloseTop(); yield return 0.6f; Ensure(Atoms == null, "Left"); Save.Commit(); Save.Reload(); yield return 2.5f; Game.Areas.Move(SchoolHouse.Area); yield return 1.2f;
        AtomBench.Open(); yield return 0.6f; table = Atoms.Table; Ensure(table.Atoms.Count == 3 && table.Bonds.Count == 1 && table.Bonds[0].N == 2 && (table.Atoms[2].At - Atoms.Cloth.center - at).magnitude < 40, "They still lie there"); foreach (var _ in Phone("kept-after")) yield return 0.05f; LabUI.CloseTop(); yield return 0.5f;
        // Elene looks like her portrait.
        var elene = Game.Classmates.Find(n => n.Def.ID == "elene"); Ensure(elene != null, "Elene is at school"); var art = elene.transform.Find("Sprite").GetComponent<SpriteRenderer>(); Ensure(art.sprite.texture.name == "style-3", "Curls: " + art.sprite.texture.name); Game.player.GetComponent<Rigidbody2D>().position = (Vector2)elene.transform.position + new Vector2(1.2f, -0.6f); yield return 1; foreach (var _ in Phone("kept-elene")) yield return 0.05f; elene.Walk(Vector2.zero); yield return 0.5f; Ensure(art.sprite.texture.name == "style-3", "Also while walking"); Note("done");
    }
}
