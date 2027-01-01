using System;
using System.Collections.Generic;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Piece = ChemistryGame.GlassTable.Piece;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Stuff = ChemistryGame.GlassTable.Stuff;
using Mishap = ChemistryGame.GlassTable.Mishap;
using Upgrade = ChemistryGame.GlassLab.Upgrade;

/// <summary>Phase 9.8: soap, bubbles, a bath bomb, coloured chalk, and the three helpers.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check everyday things and helpers")]
    public static void RunHome() => Run(folder => Record("home", HomeRoute(folder), folder));
    public static string HomeRulesOnly() { trace = new System.Text.StringBuilder(); try { HomeRules(); return "PASS\n" + trace; } catch (Exception e) { return "FAIL " + e.Message + "\n" + trace; } }

    private static GlassTable With(Piece piece, GlassMix mix, float flame = 0) { var t = new GlassTable(); t.Put(piece, 2); if (flame > 0) { t.Put(Piece.Burner, 2); t.places[2].flame = flame; } t.places[2].mix = mix; return t; }

    private static void HomeRules()
    {
        // Soap: what goes in comes out, too much lye is mended with oil, and too hot it climbs out.
        var pot = With(Piece.Flask, new GlassMix(10) { oil = 24, lye = 3.1f }, 0.45f); float all = 24 + 3.1f; Pass(pot, 25); var m = pot.places[2].mix; Ensure(Near(m.oil + m.lye + m.soap, all) && m.soap > 24 && pot.News.Count == 0 && m.water > 9.9f, "Nothing is lost in the soap: " + m.soap + " " + m.oil + " " + m.lye);
        var sharp = With(Piece.Flask, new GlassMix(12) { oil = 20, lye = 4 }, 0.45f); sharp.recipe = Recipe.Soap; Pass(sharp, 25); var tip = GlassGuide.Next(sharp); Ensure(sharp.places[2].mix.lye > 0.5f && tip.Act == GlassGuide.Act.Pour && tip.Stuff == Stuff.Oil, "Too sharp: the guide gives oil: " + tip.Words); Ensure(Obey(sharp, Recipe.Soap, out string last) > 0, "And it becomes soap: " + last);
        var cold = With(Piece.Flask, new GlassMix(10) { oil = 24, lye = 3 }); Pass(cold, 10); Ensure(cold.places[2].mix.soap == 0, "Cold oil waits"); var wild = With(Piece.Flask, new GlassMix(10) { oil = 24, lye = 3 }, 1); Pass(wild, 12); Ensure(Heard(wild, Mishap.Lather) && wild.places[2].flame == 0 && wild.places[2].mix.soap > 8, "Too hot: it climbs out, and some stays");
        // Bubbles: in tap water the soap turns to flakes.
        var tap = With(Piece.Beaker, new GlassMix(30, 0.36f)); tap.Pour(Stuff.Soap, 2, 6); Pass(tap, 10); Ensure(Heard(tap, Mishap.Scum) && tap.Ready(2) == Recipe.None && tap.places[2].mix.scum > 4, "Flakes in tap water"); var pure = With(Piece.Beaker, new GlassMix(30)); pure.Pour(Stuff.Soap, 2, 5); Pass(pure, 8); Ensure(pure.News.Count == 0 && pure.Ready(2) == Recipe.Bubbles, "Bubbles in pure water");
        // A bomb waits for water for ever, and water does not wait.
        var dry = With(Piece.Dish, new GlassMix { citric = 5, soda = 9, oil = 2 }); Pass(dry, 60); Ensure(dry.Ready(2) == Recipe.Bomb && dry.places[2].mix.citric == 5, "Dry it keeps"); dry.Pour(Stuff.Pure, 2, 6); Pass(dry, 6); Ensure(dry.News.Count(n => n.what == Mishap.Early) == 1 && dry.Ready(2) != Recipe.Bomb, "Water sets it off"); var jar = new GlassTable(); jar.Put(Piece.Flask, 1); jar.Put(Piece.Jar, 2); jar.Tube(1); jar.places[1].mix = new GlassMix(30) { citric = 5, soda = 8 }; Pass(jar, 20); Ensure(jar.places[2].gas > 20, "In a flask its gas can be caught: " + jar.places[2].gas);
        // Plaster: too thin it waits, right it sets and warms.
        var cast = With(Piece.Dish, new GlassMix(12) { plaster = 18, dye = 2.4f }); Pass(cast, 4); float warm = cast.places[2].heat; Pass(cast, 20); Ensure(warm > 0.15f && cast.Ready(2) == Recipe.Stick && Near(cast.places[2].mix.stone, 18), "It warms and sets"); var thin = With(Piece.Dish, new GlassMix(40) { plaster = 18, dye = 6 }); Pass(thin, 4); Ensure(thin.places[2].mix.stone == 0, "Too thin"); Pass(thin, 90); Ensure(thin.Ready(2) == Recipe.Stick, "In the end it sets too");
        // Helpers are bought once and save some time; none of them makes anything.
        var lab = new GlassLab(); lab.Settle(); int coins = 2000; foreach (var what in new[] { Upgrade.Stir, Upgrade.Scoop, Upgrade.Fan }) { int price = lab.Price(what); Ensure(price > 100 && lab.Buy(what, ref coins) && !lab.Buy(what, ref coins) && lab.Price(what) == 0, "A helper is bought once: " + what); }
        foreach (var recipe in new[] { Recipe.Soap, Recipe.Bubbles, Recipe.Stick, Recipe.Crystals, Recipe.Purple, Recipe.Vitriol }) { float plain = Time(recipe, false), helped = Time(recipe, true); Note($"{recipe}: {plain:0} s alone, {helped:0} s with helpers"); Ensure(helped <= plain + 0.2f && helped > plain * 0.5f, recipe + ": a little faster, not by itself: " + plain + " " + helped); }
        float Time(Recipe recipe, bool helped) { var own = new GlassLab(); own.Settle(); for (int i = 1; i < own.owned.Length; i++) own.owned[i] = GlassTable.Stock((Piece)i); for (int i = 0; i < own.supplies.Length; i++) own.supplies[i] = true; for (int i = 1; i < own.stock.Length; i++) own.stock[i] = 4; if (helped) for (var u = Upgrade.Stir; u <= Upgrade.Fan; u++) own.grades[(int)u] = 1; float time = Obey(own.stands[0].table, recipe, out string end); Ensure(time > 0, recipe + ": " + end); return time; }
        // A save from before has room for the new things.
        var old = JsonUtility.FromJson<GlassLab>("{\"stock\":[0,2,1,3,0,0,0,0,0,1,0,0,0,0,0,0,0],\"grades\":[1,0,0,0,2],\"supplies\":[true,true,true,true,true,false,false,false,false,false,false,false,false,false,false,false,false,false,false]}"); old.Settle(); Ensure(old.stock.Length == GlassTable.Recipes && old.grades.Length == GlassLab.Upgrades && old.grades[4] == 2 && old.supplies.Length == GlassTable.Stuffs && !old.stands[0].table.Helped(Upgrade.Fan), "A 9.7 save");
    }

    private static IEnumerable<float> HomeRoute(string folder)
    {
        HomeRules(); foreach (var w in Known(folder, "home")) yield return w; SetHour(11); for (int i = 1; i < 17; i++) Plain.made[i] = 1; Compact.stock[2] = 3; Compact.stock[5] = 2; Save.Data.chemCoins = 1000; foreach (var what in new[] { Stuff.Oil, Stuff.Lye, Stuff.Citric, Stuff.Plaster }) Compact.supplies[(int)what] = false;
        // Bought in the catalogue, helpers last.
        foreach (var w in PressAt(GlassLab.StoreUse)) yield return w; Named(GlassStore.Other).onClick.Invoke(); yield return 0.4f; foreach (var w in Both("home-store")) yield return w; foreach (var what in new[] { Stuff.Oil, Stuff.Lye, Stuff.Citric, Stuff.Plaster }) { Named(GlassGuide.Name(what)).onClick.Invoke(); yield return 0.3f; Ensure(Compact.Has(what), what + " is bought"); } Named(GlassStore.Upgrades).onClick.Invoke(); yield return 0.4f; foreach (var w in Both("home-helpers")) yield return w; Ensure(Unhidden() == 0, "No words are cut"); LabUI.CloseTop(); yield return 0.5f;
        GlassBench.Open(0); yield return 0.6f; Named("წიგნი").onClick.Invoke(); yield return 0.5f; if (LabUI.Root.GetComponentsInChildren<UnityEngine.UI.Button>().Any(b => b.name == GlassBench.Current3)) { Named(GlassBench.Current3).onClick.Invoke(); yield return 0.5f; } foreach (var w in Both("home-book")) yield return w; Named(GlassGuide.Name(Recipe.Soap)).onClick.Invoke(); yield return 0.5f;
        foreach (var w in Play(Recipe.Soap, 0, "soap", () => Amount(Piece.Flask, p => p.mix.soap) > 10)) yield return w; Ensure(Compact.stock[(int)Recipe.Soap] == 1, "Soap is kept"); Compact.stock[(int)Recipe.Soap] = 3; Tidy();
        Plain.recipe = Recipe.Bubbles; yield return 0.3f; foreach (var w in Play(Recipe.Bubbles, 0, "bubbles", () => Amount(Piece.Beaker, p => p.mix.soap) > 2)) yield return w; Ensure(Compact.stock[(int)Recipe.Bubbles] == 1, "Bubbles are kept"); Tidy();
        Plain.recipe = Recipe.Bomb; yield return 0.3f; foreach (var w in Play(Recipe.Bomb, 0, "bomb", () => Amount(Piece.Dish, p => p.mix.citric) > 2)) yield return w; Tidy();
        Plain.recipe = Recipe.Stick; yield return 0.3f; foreach (var w in Play(Recipe.Stick, 0, "stick", () => Amount(Piece.Dish, p => p.mix.stone) > 6)) yield return w; Tidy();
        // Three ways to go wrong, and two looks through the lens.
        Plain.recipe = Recipe.None; Plain.Put(Piece.Beaker, 2); Plain.places[2].mix = new GlassMix(34, 0.4f) { bar = 6 }; foreach (var w in Oops("ფიფქები", "scum", 12)) yield return w; Tap(Plates.Pad(Piece.Beaker, 2)); yield return 0.5f; foreach (var _ in Phone("home-lens-scum")) yield return 0.05f; Tidy(); yield return 0.3f;
        Plain.Put(Piece.Dish, 2); Plain.places[2].mix = new GlassMix(4) { citric = 6, soda = 9, oil = 2 }; foreach (var w in Oops("ადრე", "early", 4)) yield return w; Tidy(); yield return 3.8f;
        Plain.Put(Piece.Flask, 1); Plain.Put(Piece.Burner, 1); Plain.places[1].mix = new GlassMix(10) { oil = 24, lye = 3 }; Plain.places[1].flame = 1; foreach (var w in Oops("საპნის ვულკანი", "lather", 15)) yield return w; Tidy(); yield return 0.3f;
        // Helpers: bought, seen on the table, and the scoop stops by itself.
        LabUI.CloseTop(); yield return 0.6f; foreach (var w in PressAt(GlassLab.StoreUse)) yield return w; Named(GlassStore.Upgrades).onClick.Invoke(); yield return 0.4f; foreach (var what in new[] { Upgrade.Stir, Upgrade.Scoop, Upgrade.Fan }) { Named(GlassStore.Name(what)).onClick.Invoke(); yield return 0.4f; Ensure(Compact.Grade(what) == 1, what + " is bought"); } foreach (var w in Both("home-helpers-owned")) yield return w; LabUI.CloseTop(); yield return 0.5f;
        Plain.recipe = Recipe.Stick; Plain.Put(Piece.Dish, 2); GlassBench.Open(0); yield return 0.7f; float from = Time.time; foreach (var w in Carry(Middle(Plates.Tile("Plaster")), Plates.Spot(2), () => Time.time - from < 5)) yield return w; Ensure(Plain.places[2].mix.plaster is >= 18 and < 19.5f, "The scoop stops at what is needed: " + Plain.places[2].mix.plaster);
        foreach (var w in Play(Recipe.Stick, 0, "helped-stick", () => Amount(Piece.Dish, p => p.mix.stone) > 4)) yield return w; Tidy(); Plain.recipe = Recipe.Soap; yield return 0.3f; foreach (var w in Play(Recipe.Soap, 0, "helped-soap", () => Amount(Piece.Flask, p => p.mix.soap) > 8)) yield return w; LabUI.CloseTop(); yield return 0.6f;
        // Everywhere else the twenty are shown: the shelf, the bed, the cabinet.
        for (int i = 1; i < Compact.stock.Length; i++) { Compact.stock[i] = 2; Plain.made[i] = 2; Compact.dreamt[i] = true; } foreach (var w in PressAt(GlassLab.GoodsUse)) yield return w; foreach (var w in Both("home-shelf")) yield return w; Ensure(Unhidden() == 0, "No words are cut on the shelf"); LabUI.CloseTop(); yield return 0.5f;
        DayClock.Current.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.5f; foreach (var w in Both("home-bed")) yield return w; LabUI.CloseTop(); yield return 0.5f; DevTests.Dressed(Save.Data); Save.Commit(); Save.Reload(); yield return 2.5f; Game.Areas.Move(GlassRoom.Area); yield return 1.3f; Ensure(Compact.Grade(Upgrade.Fan) == 1 && Compact.stock[(int)Recipe.Stick] == 2, "All of it is saved");
        Game.player.GetComponent<Rigidbody2D>().position = GlassRoom.Instance.World(new Vector2(10, 3)); yield return 1.2f; foreach (var w in Both("home-cabinet")) yield return w; Note("done");
    }
}
