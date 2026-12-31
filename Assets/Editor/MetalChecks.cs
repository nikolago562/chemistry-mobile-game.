using System;
using System.Collections.Generic;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Hung = ChemistryGame.GlassTable.Metal;
using Mishap = ChemistryGame.GlassTable.Mishap;
using Piece = ChemistryGame.GlassTable.Piece;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Stuff = ChemistryGame.GlassTable.Stuff;

/// <summary>Phase 9.4: what carries current, the battery, plating, splitting water, and the double table.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check electricity")]
    public static void RunCurrent() => Run(folder => Record("current", Electricity(folder), folder));
    [MenuItem("Chemistry Lab/Check double table")]
    public static void RunDouble() => Run(folder => Record("double", DoubleTable(folder), folder));
    public static string MetalRulesOnly() { trace = new System.Text.StringBuilder(); try { MetalRules(); return "PASS\n" + trace; } catch (Exception e) { return "FAIL " + e.Message + "\n" + trace; } }

    private static void MetalRules()
    {
        // A battery, a beaker and a lamp in one loop show what carries current.
        float Lit(GlassMix mix) { var t = new GlassTable(); t.Put(Piece.Battery, 0); t.Put(Piece.Lamp, 1); t.Put(Piece.Beaker, 2); t.Put(Piece.Clips, 2); t.places[2].mix = mix; Ensure(t.Tube(0) && t.Tube(1), "Wires"); t.Step(0.05f); return t.Shine(1); }
        float pure = Lit(new GlassMix(40)), salt = Lit(new GlassMix(40, 4)), little = Lit(new GlassMix(40, 0.5f)), sour = Lit(new GlassMix(20, 0, 0, 20)), blue = Lit(new GlassMix(40) { copper = 6 }); Note($"lamp: pure {pure:0.00}, a little salt {little:0.00}, vinegar {sour:0.00}, salt {salt:0.00}, blue {blue:0.00}");
        Ensure(pure == 0 && little > 0.02f && little < salt && sour > 0.1f && salt > 0.5f && blue > 0.5f, "Ions carry current, pure water does not");
        // Two different metals make current, the same two do not; more cells are brighter.
        float Cells(int n, Hung a, Hung b) { var t = new GlassTable(); for (int i = 0; i < n; i++) { t.Put(Piece.Beaker, i); t.Put(Piece.Clips, i); t.places[i].mix = new GlassMix(40, 5); t.places[i].minus = a; t.places[i].plus = b; if (i > 0) t.Tube(i - 1); } t.Put(Piece.Lamp, n); t.Tube(n - 1); t.Step(0.05f); return t.Shine(n); }
        float one = Cells(1, Hung.Zinc, Hung.Copper), two = Cells(2, Hung.Zinc, Hung.Copper); Note($"battery: one cell {one:0.00}, two {two:0.00}"); Ensure(one >= GlassTable.LitEnough && two > one && Cells(1, Hung.Copper, Hung.Copper) == 0 && Cells(1, Hung.None, Hung.None) == 0, "Two metals make a battery");
        // Two cells in one loop are taken as two batteries, and the first of all stays as a piece.
        var lab = new GlassLab(); lab.Settle(); for (int i = 1; i < lab.owned.Length; i++) lab.owned[i] = 2; lab.owned[(int)Piece.Battery] = 0; for (int i = 0; i < lab.supplies.Length; i++) lab.supplies[i] = true; lab.stock[(int)Recipe.Metal] = 2; var pair = lab.stands[0].table;
        for (int i = 0; i < 2; i++) { pair.Put(Piece.Beaker, i); pair.Put(Piece.Clips, i); Ensure(pair.Hang(Stuff.Zinc, i) && pair.Hang(Stuff.Plate, i), "Both strips hang"); pair.places[i].mix = new GlassMix(40, 5); } Ensure(!pair.Hang(Stuff.Plate, 0) && lab.stock[(int)Recipe.Metal] == 0, "The copper is used"); pair.Put(Piece.Lamp, 2); pair.Tube(0); pair.Tube(1); Pass(pair, 3);
        Ensure(pair.Ready(0) == Recipe.Cell && pair.Count(0) == 2, "Two cells"); pair.Take(0); Ensure(lab.owned[(int)Piece.Battery] == 1 && lab.stock[(int)Recipe.Cell] == 1 && pair.places[1].mix.Empty && pair.places[1].minus == Hung.None, "One stays as a piece, one goes to the shelf");
        // Copper on zinc by itself; the water loses its blue.
        GlassTable Vat(Hung a, Hung b, bool battery, bool lamp, float copper = 6) { var t = new GlassTable(); t.Put(Piece.Beaker, 2); t.Put(Piece.Clips, 2); t.places[2].mix = new GlassMix(40) { copper = copper }; t.places[2].minus = a; t.places[2].plus = b; if (lamp) { t.Put(Piece.Lamp, 1); t.Tube(1); if (battery) { t.Put(Piece.Battery, 0); t.Tube(0); } } else if (battery) { t.Put(Piece.Battery, 1); t.Tube(1); } return t; }
        var grown = Vat(Hung.Zinc, Hung.None, false, false, 10); Pass(grown, 30); Ensure(grown.Ready(2) == Recipe.Metal && grown.places[2].mix.copper < 0.1f && grown.News.Count == 0, "Copper grows on zinc"); var still = Vat(Hung.Copper, Hung.None, false, false); Pass(still, 30); Ensure(still.places[2].coat == 0, "Not on copper");
        // The key: gently with the lamp between, burnt without it, eaten away the wrong way round. It is never lost.
        var plated = Vat(Hung.Key, Hung.Copper, true, true); Pass(plated, 40); Ensure(plated.Ready(2) == Recipe.Key && plated.News.Count == 0 && plated.places[2].mix.copper > 5.9f, "A smooth coat, and the blue stays"); var burnt = Vat(Hung.Key, Hung.Copper, true, false); Pass(burnt, 6); Ensure(Heard(burnt, Mishap.Burnt) && burnt.places[2].minus == Hung.Key && !burnt.tubes[1], "Too strong: burnt, the wire jumps off, the key stays");
        var wrong = Vat(Hung.Copper, Hung.Key, true, true); Pass(wrong, 6); Ensure(Heard(wrong, Mishap.Backward) && wrong.Swap(2) && wrong.places[2].minus == Hung.Key, "The wrong way round, and turned");
        // Splitting: soda gives gas for the jar, salt smells of a swimming pool.
        GlassTable Split(GlassMix mix) { var t = new GlassTable(); t.Put(Piece.Battery, 1); t.Put(Piece.Beaker, 2); t.Put(Piece.Clips, 2); t.Put(Piece.Jar, 3); t.places[2].mix = mix; Ensure(t.Tube(1) && t.Tube(2), "Wire and tube"); return t; }
        var gas = Split(new GlassMix(40) { soda = 4 }); Pass(gas, 30); Ensure(gas.Ready(3) == Recipe.Hydrogen && gas.News.Count == 0, "Hydrogen"); var pool = Split(new GlassMix(40, 5)); Pass(pool, 8); Ensure(Heard(pool, Mishap.Pool), "Chlorine's smell"); var none = Split(new GlassMix(40)); Pass(none, 20); Ensure(none.places[3].light == 0, "Pure water does not split");
        // The double table.
        lab = new GlassLab(); lab.Settle(); int coins = 500; Ensure(lab.BuyTable(ref coins) && lab.BuyWide(ref coins) && coins == 500 - GlassLab.TablePrice - GlassLab.WidePrice, "A double one beside a plain one"); var big = lab.stands[0].table; Ensure(big.places.Length == 10 && big.tubes.Length == 9 && lab.Rows == 3 && lab.Most(Piece.Beaker) == 4 && lab.Free(0, new Vector2(lab.stands[0].x, lab.stands[0].y)) && lab.Free(1, new Vector2(lab.stands[1].x, lab.stands[1].y)), "Ten places, and both stand well");
        int spots = 0; for (float x = -4; x <= 4; x += 0.5f) for (float y = -2; y <= 1.5f; y += 0.5f) if (lab.Free(0, new Vector2(x, y))) spots++; Note($"double table at {lab.stands[0].x}, {lab.stands[0].y}, the plain one at {lab.stands[1].x}, {lab.stands[1].y}; {spots} places for it"); Ensure(spots > 3, "It can be moved: " + spots);
        big.Put(Piece.Flask, 9); big.recipe = Recipe.PureWater; var again = JsonUtility.FromJson<GlassLab>(JsonUtility.ToJson(lab)); again.Settle(); Ensure(again.stands[0].table.places.Length == 10 && again.stands[0].table.places[9].vessel == Piece.Flask && again.stands[1].table.places.Length == 5, "It is saved");
        var old = JsonUtility.FromJson<GlassLab>("{\"stock\":[0,2,1,3,0,0,0,0,0,1,0],\"owned\":[0,1,1,1,1,1,1,1],\"supplies\":[true,true,true,true,true,false,false,false,false,false,false,false,false],\"grades\":[1,0,0,0]}"); old.Settle(); Ensure(old.stock[9] == 1 && old.owned.Length == GlassTable.Pieces && old.supplies[4] && old.grades[0] == 1 && old.CanMake(Recipe.PureWater), "A 9.3 save"); Note("metal rules done");
    }

    private static IEnumerable<float> Electricity(string folder)
    {
        MetalRules(); foreach (var w in Known(folder, "current")) yield return w; Compact.owned[(int)Piece.Battery] = 0; for (int i = 1; i < 11; i++) { Compact.stock[i] = 6; Plain.made[i] = 1; } GlassBench.Open(0); yield return 0.6f;
        Named("წიგნი").onClick.Invoke(); yield return 0.5f; if (LabUI.Root.GetComponentsInChildren<UnityEngine.UI.Button>().Any(b => b.name == GlassBench.Current2)) { foreach (var _ in Phone("metal-book-1")) yield return 0.1f; Named(GlassBench.Current2).onClick.Invoke(); yield return 0.5f; } foreach (var _ in Phone("metal-book")) yield return 0.1f; foreach (var _ in Phone("metal-book-16x9", 1280)) yield return 0.1f; Named(GlassGuide.Name(Recipe.Metal)).onClick.Invoke(); yield return 0.5f; Ensure(Plain.recipe == Recipe.Metal && Plates.Shown("Zinc") && Plates.Shown("Clips"), "Its own tray");
        foreach (var w in Play(Recipe.Metal, 0, "metal", () => Plain.places.Any(p => p.coat > 1.3f))) yield return w; Ensure(Compact.stock[(int)Recipe.Metal] == 1, "Copper on the shelf"); Compact.stock[(int)Recipe.Metal] = 2; Tidy();
        Plain.recipe = Recipe.Cell; yield return 0.4f; foreach (var w in Play(Recipe.Cell, 0, "cell", () => Plain.places.Any(p => p.lit > 0.4f))) yield return w; Ensure(Compact.Has(Piece.Battery) && Compact.stock[(int)Recipe.Cell] == 0 && Compact.stock[(int)Recipe.Metal] == 1, "The first battery is a piece now"); Tidy();
        Plain.recipe = Recipe.Key; yield return 0.4f; foreach (var w in Play(Recipe.Key, 0, "key", () => Plain.places.Any(p => p.minus == Hung.Key && p.coat > 1.4f))) yield return w; Ensure(Compact.stock[(int)Recipe.Key] == 1 && Compact.stock[(int)Recipe.Metal] == 0, "The key is kept, the copper strip has gone onto it"); Tidy();
        Plain.recipe = Recipe.Hydrogen; yield return 0.4f; foreach (var w in Play(Recipe.Hydrogen, 0, "hydrogen", () => Plain.places.Any(p => p.light > 45))) yield return w; Ensure(Compact.stock[(int)Recipe.Hydrogen] == 0, "The first jar goes to the candle"); Tidy();
        // Two failures by hand: no lamp between, and the wrong way round.
        Plain.recipe = Recipe.Key; Plain.Put(Piece.Beaker, 2); Plain.Put(Piece.Clips, 2); Plain.places[2].mix = new GlassMix(40) { copper = 6 }; Plain.places[2].minus = Hung.Key; Plain.places[2].plus = Hung.Copper; Plain.Put(Piece.Battery, 1); yield return 0.3f; Tap((RectTransform)Plates.JoinButton(1).transform); foreach (var w in Oops("გაშავდა", "burnt", 6)) yield return w; Tidy(); yield return 0.3f;
        Plain.recipe = Recipe.None; Plain.Put(Piece.Battery, 1); Plain.Put(Piece.Beaker, 2); Plain.Put(Piece.Clips, 2); Plain.Put(Piece.Lamp, 3); Plain.places[2].mix = new GlassMix(40); yield return 0.3f; Tap((RectTransform)Plates.JoinButton(1).transform); yield return 0.2f; Tap((RectTransform)Plates.JoinButton(2).transform); yield return 0.4f; Tap(Plates.Pad(Piece.Beaker, 2)); yield return 0.4f; Ensure(Plain.Shine(3) == 0, "Pure water: dark"); foreach (var _ in Phone("glass-dark")) yield return 0.05f; Plain.places[2].mix.salt = 5; yield return 0.4f; Ensure(Plain.Shine(3) > 0.5f, "Salt water: light"); foreach (var _ in Phone("glass-light")) yield return 0.05f; Note("done");
    }

    private static IEnumerable<float> DoubleTable(string folder)
    {
        foreach (var w in Known(folder, "double")) yield return w; for (int i = 1; i < 11; i++) { Compact.stock[i] = 3; Plain.made[i] = 1; } for (int i = 11; i < GlassTable.Recipes; i++) { Compact.stock[i] = 2; Plain.made[i] = 1; } Compact.owned[(int)Piece.Lamp] = 0; Save.Data.chemCoins = 400;
        foreach (var w in PressAt(GlassLab.GoodsUse)) yield return w; foreach (var _ in Phone("metal-shelf")) yield return 0.1f; foreach (var _ in Phone("metal-shelf-16x9", 1280)) yield return 0.1f; LabUI.CloseTop(); yield return 0.5f;
        foreach (var w in PressAt(GlassLab.StoreUse)) yield return w; Named(GlassStore.Metals).onClick.Invoke(); yield return 0.4f; foreach (var _ in Phone("metal-store")) yield return 0.1f; foreach (var _ in Phone("metal-store-16x9", 1280)) yield return 0.1f; Named(GlassGuide.Name(Piece.Lamp)).onClick.Invoke(); yield return 0.4f; Ensure(Compact.Has(Piece.Lamp) && Save.Data.chemCoins == 380, "A lamp"); Named(GlassStore.Double).onClick.Invoke(); yield return 1.2f; Ensure(Plain.wide && GlassMove.Current != null && Save.Data.chemCoins == 200, "A double table is set down"); foreach (var _ in Phone("metal-move")) yield return 0.1f; LabUI.CloseTop(); yield return 1;
        for (int i = 1; i < Compact.owned.Length; i++) Compact.owned[i] = Compact.Most((Piece)i); yield return 0.2f; foreach (var _ in Phone("metal-room")) yield return 0.1f;
        // A long set-up over both halves: pure water on the left, the key on the right.
        var t = Plain; t.seen = true; t.recipe = Recipe.None; t.Put(Piece.Flask, 0); t.Put(Piece.Burner, 0); t.Put(Piece.Cooler, 1); t.Put(Piece.Beaker, 2); t.Tube(0); t.Tube(1); t.places[0].mix = new GlassMix(80, 16, 9); t.places[0].flame = 0.5f;
        for (int i = 4; i < 7; i++) { t.Put(Piece.Beaker, i); t.Put(Piece.Clips, i); t.places[i].mix = new GlassMix(40, 5); t.places[i].minus = Hung.Zinc; t.places[i].plus = Hung.Copper; } t.Put(Piece.Lamp, 7); t.Tube(4); t.Tube(5); t.Tube(6);
        foreach (var w in PressAt(GlassLab.Front(new Vector2(Compact.stands[0].x, Compact.stands[0].y)))) yield return w; Ensure(Plates != null, "The double table opens"); foreach (var _ in Phone("double-left")) yield return 0.1f; Named("მარჯვნივ").onClick.Invoke(); yield return 1.4f; Ensure(!Plates.Sliding, "It slides"); foreach (var _ in Phone("double-right")) yield return 0.1f; foreach (var _ in Phone("double-right-16x9", 1280)) yield return 0.1f;
        Ensure(Plain.Ready(4) == Recipe.Cell && Plain.Count(4) == 3, "Three cells in a row"); int cells = Compact.stock[(int)Recipe.Cell]; Tap((RectTransform)Plates.TakeButton(5).transform); yield return 0.6f; Ensure(Compact.stock[(int)Recipe.Cell] == cells + 3, "Three batteries at once"); if (CompletionCard.IsOpen) { CompletionCardClose(); yield return 0.4f; }
        SetHour(21.3f); foreach (var w in Until("the night", () => Plates.Phase == 2, 5)) yield return w; yield return 2.4f; foreach (var _ in Phone("double-night")) yield return 0.1f; SetHour(12);
        foreach (var made in new[] { Recipe.Key, Recipe.Hydrogen, Recipe.Crystals }) { Plain.recipe = made; yield return 0.5f; foreach (var w in Play(made, 0.5f, "double-" + made, () => true)) yield return w; }
        LabUI.CloseTop(); yield return 0.6f; foreach (var _ in Phone("metal-room-after")) yield return 0.1f; Save.Commit(); Save.Reload(); yield return 2; Ensure(Plain.wide && Plain.places.Length == 10, "It is saved"); Note("done");
    }
    private static void CompletionCardClose() { UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None).First(b => b.GetComponentInChildren<TMPro.TMP_Text>()?.text is "გასაგებია" or "მერე").onClick.Invoke(); }
}
