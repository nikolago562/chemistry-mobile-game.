using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using TMPro;
using UnityEditor;
using UnityEngine;
using Kind = ChemistryGame.GlassLook.Kind;

/// <summary>Phase 9.7: every wall, floor, wood, light, rug, garland and thing, trying on and paying, and the second room that goes dark.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check the lab made one's own")]
    public static void RunStyle() => Run(folder => Record("style", StyleRoute(folder), folder));
    public static string StyleRulesOnly() { trace = new System.Text.StringBuilder(); try { StyleRules(); return "PASS\n" + trace; } catch (Exception e) { return "FAIL " + e.Message + "\n" + trace; } }

    private static void StyleRules()
    {
        var look = new GlassLook(); look.Settle(); int coins = 10000, paid = 0; var names = new HashSet<string>();
        for (var kind = Kind.Wall; kind <= Kind.Stand; kind++) for (int i = 0; i < GlassLook.Count(kind); i++)
        {
            Ensure(names.Add(GlassStyle.CardName(kind, i)), "Two with one name: " + GlassStyle.CardName(kind, i)); int price = GlassLook.Price(kind, i); Ensure(i > 0 || price == 0, "The first is free"); if (price == 0) { Ensure(look.Has(kind, i) && !look.Buy(kind, i, ref coins), "Free needs no buying"); continue; }
            Ensure(!look.Put(kind, 0, i), "Nothing unpaid stays"); look.Try(kind, 0, i); Ensure(look.Shown(kind, 0) == i && look.Real(kind, 0) != i, "Tried on, not there"); look.Forget(); Ensure(look.Shown(kind, 0) != i, "And gone again"); int none = price - 1; Ensure(!look.Buy(kind, i, ref none), "Too few coins"); int before = coins; Ensure(look.Buy(kind, i, ref coins) && coins == before - price && !look.Buy(kind, i, ref coins) && look.Put(kind, 0, i) && look.Real(kind, 0) == i, "Paid once and there"); paid += price;
        }
        Ensure(paid == GlassLook.Everything, "Everything costs " + paid); look.Put(Kind.Hang, 0, 3); look.Put(Kind.Hang, 2, 3); Ensure(look.Real(Kind.Hang, 0) == 0 && look.Real(Kind.Hang, 2) == 3, "One picture hangs in one place"); look.Put(Kind.Stand, 0, 1); look.Put(Kind.Stand, 1, 1); Ensure(look.Real(Kind.Stand, 0) == 1 && look.Real(Kind.Stand, 1) == 1, "Plain plants can be many");
        var again = JsonUtility.FromJson<GlassLook>(JsonUtility.ToJson(look)); again.Settle(); Ensure(again.Real(Kind.Hang, 2) == 3 && again.Bought == look.Bought, "Saved"); var old = JsonUtility.FromJson<GlassLab>("{}"); old.Settle(); Ensure(!old.look.wing && old.look.Real(Kind.Stand, 0) == 1 && old.MaxTables == 2, "A save from before"); var broken = new GlassLook { wall = new[] { 99, -1 }, hung = null, stood = null }; broken.Settle(); Ensure(broken.Real(Kind.Wall, 0) == 0 && broken.hung.Length == GlassLook.Hooks, "A broken save is mended");
        // The second room: the way stays open whatever stands where, and a third table has its place.
        var lab = new GlassLab(); lab.Settle(); coins = 2000; Ensure(lab.BuyTable(ref coins) && !lab.BuyTable(ref coins), "Two in one room"); lab.stands[0].x = 4; lab.stands[0].y = 0; int had = coins; Ensure(lab.BuyWing(ref coins) && coins == had - GlassLab.WingPrice && !lab.BuyWing(ref coins), "The second room"); for (int i = 0; i < 2; i++) Ensure(lab.Free(i, new Vector2(lab.stands[i].x, lab.stands[i].y)), "Nobody's way is closed");
        Ensure(lab.BuyTable(ref coins) && lab.stands.Count == 3 && lab.stands[2].x > GlassRoom.Between && !lab.BuyTable(ref coins), "The third stands in the second room"); int free = 0, all = 0; for (float x = 7.5f; x <= 13; x += 0.5f) for (float y = -2; y <= 1.5f; y += 0.5f) { all++; if (lab.Free(2, new Vector2(x, y))) free++; } Ensure(free >= 12, "It can be moved there: " + free); Ensure(!lab.Free(2, new Vector2(7, 0)), "Not in the wall"); Ensure(lab.BuyWide(ref coins), "A double one still has its place"); var saved = JsonUtility.FromJson<GlassLab>(JsonUtility.ToJson(lab)); saved.Settle(); Ensure(saved.stands.Count == 3 && saved.stands[2].x == lab.stands[2].x, "Three tables are saved");
        Note($"looks cost {paid} together, a third table has {free} of {all} places");
    }

    private static GlassStyle Styler => GlassStyle.Current;
    private static int Unhidden() => LabUI.Root.GetComponentsInChildren<TMP_Text>().Count(t => t.isTextOverflowing && t.overflowMode != TextOverflowModes.Overflow);

    private static IEnumerable<float> StyleRoute(string folder)
    {
        StyleRules(); foreach (var w in Known(folder, "style")) yield return w; SetHour(12); Save.Data.chemCoins = 100; Compact.sold[2] = 5; Compact.grades[0] = 1; Work.seen = true; Work.steps[0] = 7; for (int i = 1; i < GlassTable.Recipes; i++) Plain.made[i] = 1; for (int i = 0; i < Compact.supplies.Length; i++) Compact.supplies[i] = true; yield return 1; Ensure(Pointer.Instance.At == SaltLead.Spot.Store, "The way to the catalogue: " + Pointer.Instance.At + " " + GlassRoom.Lead(100).text);
        foreach (var _ in Phone("style-before")) yield return 0.05f; foreach (var w in PressAt(GlassLab.StoreUse)) yield return w; foreach (var w in Both("style-store")) yield return w; Named(GlassStore.Look).onClick.Invoke(); yield return 1.4f; Ensure(Styler != null && Compact.look.seen, "The room can be changed"); foreach (var w in Both("style-wall")) yield return w;
        // Tried on, left, tried again and paid; what is owned needs no asking.
        int coins = Save.Data.chemCoins; Named(GlassStyle.CardName(Kind.Wall, 7)).onClick.Invoke(); yield return 0.4f; Ensure(Styler.Tried == 7 && !Named(GlassStyle.Buy).interactable && Save.Data.chemCoins == coins, "Too dear, but seen"); foreach (var _ in Phone("style-dear")) yield return 0.05f; Named(GlassStyle.CardName(Kind.Wall, 2)).onClick.Invoke(); yield return 0.4f; Named(GlassStyle.Buy).onClick.Invoke(); yield return 0.5f; Ensure(Save.Data.chemCoins == coins - 60 && Compact.look.Real(Kind.Wall, 0) == 2, "Flowers are paid and stay"); foreach (var _ in Phone("style-paid")) yield return 0.05f;
        Named(GlassStyle.CardName(Kind.Wall, 5)).onClick.Invoke(); yield return 0.3f; LabUI.CloseTop(); yield return 0.8f; Ensure(Compact.look.Shown(Kind.Wall, 0) == 2 && Styler == null, "What is not paid does not stay"); Save.Data.chemCoins = 4000; GlassStyle.Open(); yield return 1.2f;
        // A finger on the room itself.
        foreach (var (at, kind, place) in new[] { (new Vector2(-1, 4.9f), Kind.Floor, 0), (new Vector2(0, -1), Kind.Rug, 0), (GlassRoom.HookAt[1], Kind.Hang, 1), (GlassRoom.CornerAt[0] + Vector2.up, Kind.Stand, 0), (new Vector2(Compact.stands[0].x + 1, Compact.stands[0].y + 0.8f), Kind.Wood, 0), (new Vector2(-4.3f, 8), Kind.Light, 0), (new Vector2(-1.4f, 9.2f), Kind.Garland, 0), (new Vector2(-1.4f, 7), Kind.Wall, 0) }) { Styler.Touch(at); yield return 0.15f; Ensure(Styler.Chosen == kind && Styler.Place == place, at + " is " + kind + ", not " + Styler.Chosen + " " + Styler.Place); }
        // All there is, bought and looked at.
        Save.Data.chemCoins = GlassLook.Everything + 500; for (var kind = Kind.Wall; kind <= Kind.Stand; kind++)
        {
            Named(GlassLook.Title(kind)).onClick.Invoke(); yield return 0.2f; if (kind == Kind.Hang) { Styler.Pick(kind, 0); yield return 0.2f; }
            for (int i = 1; i < GlassLook.Count(kind); i++) { Named(GlassStyle.CardName(kind, i)).onClick.Invoke(); yield return 0.15f; if (Styler.Tried == i) { Named(GlassStyle.Buy).onClick.Invoke(); yield return 0.15f; } Ensure(Compact.look.Real(kind, Styler.Place) == i, kind + " " + i); foreach (var _ in Phone($"style-{kind.ToString().ToLowerInvariant()}-{i}", kind == Kind.Garland ? 1280 : 1560)) yield return 0.05f; }
        }
        Ensure(Unhidden() == 0, "No words are cut");
        // The second room.
        Named(GlassStyle.Wing).onClick.Invoke(); yield return 0.5f; foreach (var w in Both("style-offer")) yield return w; coins = Save.Data.chemCoins; Named(GlassStyle.Buy).onClick.Invoke(); yield return 1.5f; Ensure(Compact.look.wing && Save.Data.chemCoins == coins - GlassLab.WingPrice && Styler.View == 1 && GlassRoom.Instance.Dark(0) > 0.9f, "The second room is there, and the first is dark"); foreach (var w in Both("style-wing")) yield return w;
        Styler.Pick(Kind.Hang, 3); Styler.Choose(9); Styler.Pick(Kind.Stand, 2); Styler.Choose(8); Styler.Pick(Kind.Garland, 1); Styler.Choose(4); Styler.Pick(Kind.Wall, 1); Styler.Choose(7); yield return 0.3f; Ensure(Compact.look.Real(Kind.Hang, 0) == 0 || Compact.look.Real(Kind.Hang, 0) != 9, "The flask left its old hook"); foreach (var _ in Phone("style-wing-own")) yield return 0.05f; Named(GlassStyle.Other).onClick.Invoke(); yield return 1.2f; Ensure(Styler.View == 0 && GlassRoom.Instance.Dark(1) > 0.9f, "And back"); LabUI.CloseTop(); yield return 1;
        Ensure(Compact.stands.Count == 1, "One table still");
        // A third table, and walking between the rooms.
        Save.Data.chemCoins = 500; foreach (var w in PressAt(GlassLab.StoreUse)) yield return w; Named(GlassStore.Table).onClick.Invoke(); yield return 1; Ensure(Compact.stands[1].x < GlassRoom.Between, "The second table stays in the lab"); LabUI.CloseTop(); yield return 0.8f; foreach (var w in PressAt(GlassLab.StoreUse)) yield return w; Named(GlassStore.Third).onClick.Invoke(); yield return 1.3f; Ensure(Compact.stands.Count == 3 && GlassMove.Current != null && GlassRoom.Instance.Dark(0) < 0.1f && GlassRoom.Instance.Dark(1) < 0.1f, "A third table, and light in both rooms while it is moved"); foreach (var w in Both("style-third")) yield return w; LabUI.CloseTop(); yield return 1;
        foreach (var s in Compact.stands) { s.table.Put(GlassTable.Piece.Flask, 1); s.table.Put(GlassTable.Piece.Burner, 1); s.table.places[1].mix = new GlassMix(90, 6); if (s.table.places[1].burner) s.table.places[1].flame = 0.35f; } for (int i = 1; i < 12; i++) Plain.made[i] = 1;
        var body = Game.player.GetComponent<Rigidbody2D>(); body.position = GlassRoom.Instance.World(new Vector2(5.9f, 0)); yield return 0.9f; foreach (var w in Both("style-dark-second")) yield return w; for (int i = 0; i < 60 && GlassRoom.Instance.Local(body.position).x < 8.4f; i++) { Game.player.SetMovement(Vector2.right); body.position += new Vector2(0.06f, 0); yield return 0.03f; } Game.player.StopWalk(); yield return 0.9f; Ensure(GlassRoom.Instance.Dark(0) > 0.95f && GlassRoom.Instance.Dark(1) < 0.05f, "The room that was left is dark"); foreach (var w in Both("style-dark-first")) yield return w;
        SetHour(21.3f); yield return 0.6f; foreach (var _ in Phone("style-night")) yield return 0.05f; foreach (var w in PressAt(GlassLab.Front(new Vector2(Compact.stands[2].x, Compact.stands[2].y)))) yield return w; Ensure(Plates != null && GlassBench.At == 2, "The third table works"); LabUI.CloseTop(); yield return 0.3f; if (Plates == null) GlassBench.Open(2); yield return 0.6f; foreach (var w in Both("style-bench-night")) yield return w; LabUI.CloseTop(); yield return 0.6f; SetHour(12); GlassBench.Open(0); yield return 0.8f; foreach (var _ in Phone("style-bench")) yield return 0.05f; LabUI.CloseTop(); yield return 0.5f;
        Save.Commit(); Save.Reload(); yield return 2.5f; Game.Areas.Move(GlassRoom.Area); yield return 1.3f; Ensure(Compact.look.wing && Compact.stands.Count == 3 && Compact.look.Real(Kind.Wall, 1) == 7 && GlassRoom.Extra > 0, "All of it is saved"); foreach (var _ in Phone("style-after")) yield return 0.05f; Note("done");
    }
}
