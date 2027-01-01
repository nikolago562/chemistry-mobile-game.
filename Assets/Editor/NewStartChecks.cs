using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using Piece = ChemistryGame.GlassTable.Piece;
using Recipe = ChemistryGame.GlassTable.Recipe;

/// <summary>Phase 9.2: a new game from the card to the second recipe in the one compact lab, moving a table, the evening and the night at it, and a school with nothing of the old workshop.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check new start")]
    public static void RunNewStart() => Run(folder => Record("new-start", NewStart(folder), folder));
    public static void RunNewTables() => Run(folder => Record("new-tables", NewTables(folder), folder));
    public static void RunNewSchool() => Run(folder => Record("new-school", NewSchool(folder), folder));

    /// <summary>A recipe in the table's book: its picture, and then the button that starts it.</summary>
    private static void PickRecipe(string recipe) { Named(recipe).onClick.Invoke(); var go = LabUI.Root.GetComponentsInChildren<UnityEngine.UI.Button>().LastOrDefault(b => b.name == GlassBench.Choose); if (go != null) go.onClick.Invoke(); }
    /// <summary>A page or a card of the catalogue; it opens where the next wish is, so that may be another page or this one already.</summary>
    private static void Leaf(string name)
    {
        UnityEngine.UI.Button Find(string what) => LabUI.Root.GetComponentsInChildren<UnityEngine.UI.Button>().LastOrDefault(b => b.name == what); var button = Find(name);
        if (button == null && Find(GlassStore.First) != null && name is GlassStore.Table or GlassStore.Third) { Find(GlassStore.First).onClick.Invoke(); button = Find(name); } if (button != null) button.onClick.Invoke(); else Ensure(name is GlassStore.Other or GlassStore.Metals or GlassStore.Upgrades or GlassStore.First, "A card called " + name);
    }

    /// <summary>Stands somewhere and presses the button the game offers there.</summary>
    private static IEnumerable<float> PressAt(Vector2 local)
    {
        Game.player.GetComponent<Rigidbody2D>().position = GlassRoom.Instance.World(local); yield return 0.5f; Ensure(TouchControls.Instance.Action != null, "A button at " + local); TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.8f;
    }
    private static IEnumerable<float> ChatWith(string answer)
    {
        foreach (var w in Until("a talk", () => Game.Dialogue.IsOpen, 3)) yield return w; yield return 0.4f;
        for (int i = 0; i < 20 && Game.Dialogue.IsOpen && Game.Dialogue.Choices.Count == 0; i++) { Game.Dialogue.Advance(); yield return 0.05f; }
        if (answer == null) { Ensure(!Game.Dialogue.IsOpen, "The talk ends"); yield break; }
        var choice = Game.Dialogue.Choices.FirstOrDefault(c => c.GetComponentInChildren<TMP_Text>().text.StartsWith(answer)); Ensure(choice != null, "The answer " + answer); foreach (var _ in Phone("start-give")) yield return 0.05f; choice.onClick.Invoke(); yield return 0.3f;
        for (int i = 0; i < 20 && Game.Dialogue.IsOpen; i++) { Game.Dialogue.Advance(); yield return 0.05f; } yield return 0.5f;
    }
    /// <summary>No word of the old workshop anywhere that can be read now.</summary>
    private static void NoOldWords(string where) { foreach (var text in UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None)) Ensure(!text.text.Contains("სახელოსნო"), where + " speaks of the old workshop: " + text.text); Ensure(WorkshopRoom.Instance == null, "There is no old workshop"); }
    private static void SetHour(float hour) { Lab.dayTime = SaltLab.DaySeconds * (hour - SaltLab.Morning) / (SaltLab.Bedtime - SaltLab.Morning); SchoolCalendar.Refresh(); LabAtmosphere.Instance.Apply(true); }

    /// <summary>A new game up to the moment its lab is seen; each of the three checks begins with its own.</summary>
    private static IEnumerable<float> Begin(string folder, string name)
    {
        ConnectedLab.StartInLab = ConnectedLab.OldStart = false; Start("new " + name); GameSaveManager.TestDirectory = Path.Combine(folder, "new-" + name); SaltLabRoom.ClockShift = 0; Relaunch(); yield return 1.5f;
        foreach (var w in Until("the character card", () => UnityEngine.Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return w; Card().Confirm();
        foreach (var w in Until("the compact lab", () => GlassRoom.Inside, 8)) yield return w;
    }

    private static IEnumerable<float> NewStart(string folder)
    {
        foreach (var w in Begin(folder, "start")) yield return w; float began = Time.time; Ensure(Save.Data.compact && Save.Data.chemCoins == 0, "A new game is a compact one and begins with nothing");
        foreach (var w in Until("the first customer", () => GlassRoom.Instance.Guest != null && GlassRoom.Instance.Guest.Arrived, 8)) yield return w; yield return 2.5f; Ensure(Pointer.Instance.At == SaltLead.Spot.Guest, "She is pointed at"); foreach (var _ in Phone("start-room")) yield return 0.1f; NoOldWords("The lab");
        foreach (var w in PressAt(GlassLab.GuestAt + new Vector2(0, -0.8f))) yield return w; Ensure(Game.Dialogue.IsOpen, "She talks"); yield return 1.2f; foreach (var _ in Phone("start-wish")) yield return 0.1f; foreach (var w in ChatWith(null)) yield return w; Ensure(Compact.heard && Pointer.Instance != null, "Her wish is heard");
        yield return 0.5f; Ensure(Pointer.Instance.At == SaltLead.Spot.Workshop, "Then the table"); foreach (var w in PressAt(GlassLab.Front(GlassLab.First))) yield return w; Ensure(Plates != null && LabUI.Root.GetComponentsInChildren<LabWindow>().Length == 1, "The table opens without a question"); foreach (var _ in Phone("start-table")) yield return 0.1f; foreach (var _ in Phone("start-table-16x9", 1280)) yield return 0.1f;
        Ensure(!Plates.Shown("Vinegar") && !Plates.Shown("Jar") && Plates.Shown("Flask") && Plates.Shown("Brine"), "Only what the recipe needs lies on the tray"); Tap(Plates.Tile("More")); yield return 0.2f; Ensure(Plates.Shown("Jar") && !Plates.Shown("Brine"), "All glassware"); foreach (var _ in Phone("start-tray-all")) yield return 0.1f; yield return 0.3f; Note($"  tray of {Screen.width}x{Screen.height}: last tile at {Middle(Plates.Tile("More")).x:0}"); Tap(Plates.Tile("More")); yield return 0.2f; Ensure(!Plates.Shown("Vinegar") && Plates.Shown("Tap"), "Materials that are there"); Tap(Plates.Tile("More")); yield return 0.2f; Ensure(Plates.Shown("Flask") && Plates.Shown("Brine"), "And back");
        foreach (var w in Play(Recipe.PureWater, 0.6f, "start-water", () => Plain.Find(Piece.Beaker) >= 0 && Plain.places[Plain.Find(Piece.Beaker)].mix.water > 12)) yield return w; Ensure(Compact.CanServe, "Someone waits for it");
        int hot = Plain.Find(Piece.Flask); Flame(hot, 0); foreach (var w in Until("the word to go", () => Plates.Hint != null && Plates.Hint.Contains("გელოდება"), 8)) yield return w; foreach (var _ in Phone("start-ready")) yield return 0.1f; LabUI.CloseTop(); yield return 0.6f;
        foreach (var w in PressAt(GlassLab.GuestAt + new Vector2(0, -0.8f))) yield return w; foreach (var w in ChatWith("მივცეთ")) yield return w; Ensure(Save.Data.chemCoins == 20 && Compact.guest == 0, "The first sale"); Note($"first sale {Time.time - began:0} s after the card"); yield return 0.4f; Ensure(Pointer.Instance.At == SaltLead.Spot.Store, "Then the catalogue"); yield return 12; Ensure(Compact.guest == 0 && Pointer.Instance.At == SaltLead.Spot.Store && Pointer.Instance.Words == Pointer.Instance.Text, "Nobody comes in between, and the teacher still says it: " + Pointer.Instance.Words); foreach (var _ in Phone("start-buy")) yield return 0.1f;
        foreach (var w in PressAt(GlassLab.StoreUse)) yield return w; foreach (var _ in Phone("start-store")) yield return 0.1f; foreach (var _ in Phone("start-store-16x9", 1280)) yield return 0.1f; Named(GlassGuide.Name(Piece.Burner)).onClick.Invoke(); yield return 0.2f; Ensure(Compact.owned[(int)Piece.Burner] == 1, "Too dear"); Save.Data.chemCoins = 60; Leaf(GlassStore.Table); yield return 0.2f; Ensure(Compact.stands.Count == 1 && Save.Data.chemCoins == 60, "Only the jar is worth it now"); Save.Data.chemCoins = 20; Named(GlassGuide.Name(Piece.Jar)).onClick.Invoke(); yield return 0.5f; Ensure(Compact.Has(Piece.Jar) && Save.Data.chemCoins == 5, "The jar is bought"); LabUI.CloseTop(); yield return 0.6f;
        foreach (var w in Until("the second customer", () => GlassRoom.Instance.Guest != null && Compact.Waiting != null, 15)) yield return w; Ensure(Compact.Waiting.Want == Recipe.Gas, "Someone who wants the new thing: " + Compact.Waiting.Who);
        foreach (var w in PressAt(GlassLab.Front(GlassLab.First))) yield return w; yield return 0.3f; Ensure(Plain.recipe == Recipe.Gas, "The table is already set to it"); foreach (var w in Play(Recipe.Gas, 0, "start-gas", () => Plain.Find(Piece.Jar) >= 0 && Plain.places[Plain.Find(Piece.Jar)].gas > 30)) yield return w; Ensure(Compact.stock[3] == 1, "The first jar is tried on the candle and kept"); foreach (var _ in Phone("start-gas-done")) yield return 0.1f; while (LabUI.AnyOpen) { LabUI.CloseTop(); yield return 0.6f; }
        foreach (var w in PressAt(GlassLab.GuestAt + new Vector2(0, -0.8f))) yield return w; foreach (var w in ChatWith("მივცეთ")) yield return w; Ensure(Compact.sold[3] == 1 && Save.Data.chemCoins >= 25, "The second sale"); yield return 1; Note("then: " + Pointer.Instance.At + " " + Pointer.Instance.Text); foreach (var _ in Phone("start-after")) yield return 0.1f; Note($"second recipe {Time.time - began:0} s after the card");
    }

    private static IEnumerable<float> NewTables(string folder)
    {
        foreach (var w in Begin(folder, "tables")) yield return w; for (int i = 1; i < GlassTable.Pieces; i++) Compact.owned[i] = 1;
        // A second table, and moving both with a finger.
        Save.Data.chemCoins = 100; foreach (var w in PressAt(GlassLab.StoreUse)) yield return w; Leaf(GlassStore.Table); yield return 1.2f; Ensure(GlassMove.Current != null && Compact.stands.Count == 2, "A new table is set down at once"); foreach (var _ in Phone("start-move")) yield return 0.1f;
        var move = GlassMove.Current; var e = new PointerEventData(EventSystem.current); Vector2 Seen(Vector2 local) => Camera.main.WorldToScreenPoint(GlassRoom.Instance.World(local));
        var old = new Vector2(Compact.stands[1].x, Compact.stands[1].y); e.position = Seen(old + new Vector2(0, 0.6f)); move.OnPointerDown(e); e.position = Seen(GlassLab.First + new Vector2(0.5f, 0.6f)); move.OnDrag(e); yield return 0.1f; foreach (var _ in Phone("start-move-red")) yield return 0.1f; Ensure(move.Words.Contains("ვერ"), "It says that it cannot stand there"); move.OnPointerUp(e); Ensure(old == new Vector2(Compact.stands[1].x, Compact.stands[1].y), "It goes back");
        var to = new Vector2(-3.5f, -1.5f); if (!Compact.Free(1, to)) to = new Vector2(-2.5f, -1.5f); Ensure(Compact.Free(1, to), "A place on the left"); e.position = Seen(old + new Vector2(0, 0.6f)); move.OnPointerDown(e); e.position = Seen(to + new Vector2(0, 0.6f)); move.OnDrag(e); move.OnPointerUp(e); Ensure(to == new Vector2(Compact.stands[1].x, Compact.stands[1].y), "It is moved"); LabUI.CloseTop(); yield return 1; foreach (var _ in Phone("start-two-tables")) yield return 0.1f;
        foreach (var w in PressAt(GlassLab.Front(to))) yield return w; Ensure(Plates != null && GlassBench.At == 1, "The second table opens"); Ensure(LabUI.Root.GetComponentsInChildren<LabWindow>().Length == 2, "It asks what to make"); foreach (var _ in Phone("start-book")) yield return 0.1f; LabUI.CloseTop(); yield return 0.4f; LabUI.CloseTop(); yield return 0.6f;

        // The same setup by day, in the evening and at night.
        for (int i = 1; i < GlassTable.Pieces; i++) Compact.owned[i] = 2; Tidy(); var t = Plain; t.recipe = Recipe.None; t.Put(Piece.Flask, 0); t.Put(Piece.Burner, 0); t.Put(Piece.Cooler, 1); t.Put(Piece.Beaker, 2); t.Tube(0); t.Tube(1); t.Put(Piece.Beaker, 3); t.Put(Piece.Filter, 3); t.Put(Piece.Dish, 4); t.Put(Piece.Burner, 4);
        t.places[0].mix = new GlassMix(80, 16, 9); t.places[2].mix = new GlassMix(20); t.places[3].mix = new GlassMix(35, 7); t.places[3].funnel = new GlassMix(20, 4, 3); t.places[4].mix = new GlassMix(20, 14); t.places[0].flame = 0.55f; t.places[4].flame = 0.3f; GlassBench.Open(0);
        foreach (var (hour, phase, name) in new[] { (12f, 0, "day"), (18.5f, 1, "evening"), (21.3f, 2, "night") })
        {
            SetHour(hour); foreach (var w in Until("the " + name, () => Plates.Phase == phase, 5)) yield return w; yield return 2.6f; t.places[3].funnel = new GlassMix(20, 4, 3); t.places[4].mix = new GlassMix(20, 14); foreach (var _ in Phone("start-" + name)) yield return 0.1f; foreach (var _ in Phone("start-" + name + "-16x9", 1280)) yield return 0.1f;
        }
        LabUI.CloseTop(); yield return 0.8f; foreach (var _ in Phone("start-room-night")) yield return 0.1f;
    }

    private static IEnumerable<float> NewSchool(string folder)
    {
        foreach (var w in Begin(folder, "school")) yield return w; Save.Data.chemCoins = 60; Ensure(Compact.BuyTable(ref Save.Data.chemCoins), "A second table"); GlassRoom.Instance.Tables(); var to = new Vector2(Compact.stands[1].x, Compact.stands[1].y); foreach (var w in Until("a customer", () => GlassRoom.Instance.Guest != null, 8)) yield return w;
        // Out through the bedroom to the school: nothing of the old workshop, and nobody asks for its things.
        foreach (string area in new[] { Bedroom.Area, "hallway", SchoolHouse.Area, SchoolAreas.Courtyard }) { Game.Areas.Move(area); yield return 1.3f; NoOldWords(area); foreach (var _ in Phone("start-" + area)) yield return 0.05f; }
        Ensure(!SchoolAreas.Unlocked("classroom") && !SchoolAreas.Unlocked("exhibition") && SchoolAreas.Unlocked(SchoolHouse.Area) && SchoolLayout.Toward(SchoolHouse.Area, GlassRoom.Area) == "hallway" && SchoolLayout.Toward("hallway", GlassRoom.Area) == Bedroom.Area && SchoolLayout.Toward(Bedroom.Area, GlassRoom.Area) == GlassRoom.Area, "The way home");
        foreach (var npc in Game.Classmates.ToArray()) { if (npc.Away) continue; npc.Talk(); foreach (var w in Until(npc.Def.ID + " talks", () => Game.Dialogue.IsOpen, 3)) yield return w; for (int i = 0; i < 20 && Game.Dialogue.IsOpen && Game.Dialogue.Choices.Count == 0; i++) { NoOldWords(npc.Def.ID); Game.Dialogue.Advance(); yield return 0.05f; } Game.Dialogue.End(); yield return 0.5f; }
        Save.Commit(); Save.Reload(); yield return 2.5f; Ensure(Save.Data.compact && Compact.stands.Count == 2 && to == new Vector2(Compact.stands[1].x, Compact.stands[1].y) && Compact.guest > 0, "All of it is saved"); Game.Areas.Move(GlassRoom.Area); yield return 1.5f; Ensure(GlassRoom.Instance.Guest != null, "Whoever waited still waits"); Note("done");
    }
}
