using System;
using System.Collections.Generic;
using System.Linq;
using ChemistryGame;
using TMPro;
using UnityEditor;
using UnityEngine;
using Piece = ChemistryGame.GlassTable.Piece;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Stuff = ChemistryGame.GlassTable.Stuff;
using Upgrade = ChemistryGame.GlassLab.Upgrade;

/// <summary>Phase 9.3: ten recipes that use each other, stars, materials and better pieces, the order board and the sale box.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check inks and tower")]
    public static void RunInks() => Run(folder => Record("inks-tower", Inks(folder), folder));
    [MenuItem("Chemistry Lab/Check pigment and crystals")]
    public static void RunPigment() => Run(folder => Record("pigment", Pigment(folder), folder));
    [MenuItem("Chemistry Lab/Check shelf and orders")]
    public static void RunShelf() => Run(folder => Record("shelf", Shelf(folder), folder));
    /// <summary>The rules and a whole simulated life of the lab, without Play mode.</summary>
    public static string ShelfRulesOnly() { trace = new System.Text.StringBuilder(); try { ShelfRules(); Life(); return "PASS\n" + trace; } catch (Exception e) { return "FAIL " + e.Message + "\n" + trace; } }

    private static void ShelfRules()
    {
        var lab = new GlassLab(); lab.Settle(); int coins = 500; Ensure(GlassLab.Price(Piece.Clips) > 0, "The holder is sold");
        Ensure(lab.Knows(Recipe.Gas) && !lab.Knows(Recipe.Fizz) && !lab.Knows(Recipe.Purple) && !lab.Knows(Recipe.Tower), "Three recipes at first");
        lab.Learn(Recipe.PureWater, true); Ensure(lab.Level(Recipe.PureWater) == 0, "A messy one is half a star"); lab.Learn(Recipe.PureWater, true); Ensure(lab.Level(Recipe.PureWater) == 1, "Two make one"); lab.Learn(Recipe.Crystals, false); Ensure(lab.Knows(Recipe.Purple) && !lab.Knows(Recipe.Pink), "The dye opens");
        Ensure(lab.Lacks(Recipe.White).Count == 2 && lab.Short(Recipe.Purple).Single() == Stuff.Cabbage && !lab.CanMake(Recipe.Purple), "What is missing"); int before = coins; Ensure(lab.Buy(Stuff.Cabbage, ref coins) && !lab.Buy(Stuff.Cabbage, ref coins) && coins == before - GlassLab.Price(Stuff.Cabbage), "A sack once");
        foreach (var piece in new[] { Piece.Filter, Piece.Dish }) lab.Buy(piece, ref coins); Ensure(lab.CanMake(Recipe.Purple), "Now it can be made");
        // One thing on the shelf is poured from, and nothing is poured from an empty shelf.
        lab.stock[2] = 1; Ensure(Near(lab.Grams(Stuff.Pure), 40) && Near(lab.Use(Stuff.Pure, 15), 15) && lab.stock[2] == 0 && Near(lab.Grams(Stuff.Pure), 25) && Near(lab.Use(Stuff.Pure, 60), 25) && lab.Use(Stuff.Pure, 5) == 0 && !lab.Has(Stuff.Pure), "An opened glass of water");
        // The box and its night.
        for (int i = 0; i < 7; i++) lab.Keep(Recipe.Gas, false); int put = 0; while (lab.ToBox(Recipe.Gas)) put++; Ensure(put == 5 && lab.stock[3] == 2 && lab.FromBox(Recipe.Gas) && lab.stock[3] == 3 && lab.BoxPay == 4 * lab.Value(Recipe.Gas), "The box holds five"); int pay = lab.BoxPay; Ensure(lab.Sleep() == pay && lab.Boxed == 0 && lab.sold[3] == 4, "It is paid at night"); Ensure(lab.Buy(Upgrade.Box, ref coins) && lab.BoxHolds == 8 && lab.Price(Upgrade.Box) > 50, "A bigger box, and the next costs more");
        // The board asks only for what can be made, and pays more than the box would.
        for (int i = 0; i < 40; i++) { lab.jobWait = 0; lab.Post(0); } var posted = Enumerable.Range(0, GlassLab.Board).Select(lab.Posted).ToArray(); Ensure(posted.All(j => j != null && j.Wants.All(w => lab.CanMake(w.what))) && posted.Distinct().Count() == 3, "Three different orders"); foreach (var job in GlassLab.Jobs) Ensure(job.Pay > job.Wants.Sum(w => GlassLab.Worth(w.what) * w.n) && job.Wants.Length <= 2, job.Who + " pays well");
        Ensure(lab.Fill(0, ref coins) == null, "Nothing is given that is not there"); foreach (var (what, n) in posted[0].Wants) lab.stock[(int)what] = n; before = coins; Ensure(lab.Fill(0, ref coins) == posted[0] && coins == before + posted[0].Pay && lab.Posted(0) == null && !lab.Post(1), "Sent, paid, and the next takes a while");
        // Better pieces change the table.
        var t = lab.stands[0].table; float hold = t.FunnelHolds, calm = t.Calm; lab.grades[0] = 1; lab.grades[1] = 3; Ensure(t.FunnelHolds > hold && t.Calm > 1, "Better pieces work better");
        // An older save of the compact lab keeps what it had.
        var old = JsonUtility.FromJson<GlassLab>("{\"stock\":[0,2,1,3],\"sold\":[0,1,1,0],\"owned\":[0,1,1,1,1,1,1,1]}"); old.Settle(); Ensure(old.stock[3] == 3 && old.stock.Length == GlassTable.Recipes && old.sold[1] == 1 && old.points.Length == GlassTable.Recipes, "A 9.2 save"); Ensure(old.stands[0].table.made.Length == GlassTable.Recipes, "And its table");
        foreach (var order in GlassLab.Orders) Ensure(order.Pay > GlassLab.Worth(order.Want), order.Who + " pays more than the box"); { var boxed = new GlassLab(); boxed.Settle(); boxed.box[3] = 1; Ensure(boxed.Sleep(false) == 0 && boxed.box[3] == 1 && boxed.Sleep() > 0 && boxed.box[3] == 0, "A nap by day sells nothing"); boxed.box[2] = 1; boxed.Visit(0.1f); int purse = 0; Ensure(boxed.CanServe && boxed.Give(ref purse) && purse == 20 && boxed.Boxed == 0, "The visitor gets it out of the box"); } Note("shelf rules done");
    }

    /// <summary>A sensible player from the first coin on: serves people, fills orders, sells the rest at night, buys what is wanted next. Table time is real, from the guide.</summary>
    private static void Life()
    {
        var lab = new GlassLab { luck = 5 }; lab.Settle(); var t = lab.stands[0].table; int coins = 0, idleRich = 0, makes = 0; float clock = 0, evening = 720, rich = 0; var firsts = new List<string>(); var bought = new List<string>();
        void Pass(float s) { clock += s; for (int i = 0; i < 40; i++) { lab.Visit(s / 40); lab.Post(s / 40); } }
        void Deal() { if (lab.CanServe) lab.Give(ref coins); for (int i = 0; i < GlassLab.Board; i++) if (lab.CanFill(i)) lab.Fill(i, ref coins); }
        void Shop()
        {
            for (bool again = true; again;)
            {
                again = false; var piece = lab.Wished(); var sack = lab.WishedStuff(); int p = GlassLab.Price(piece), q = GlassLab.Price(sack);
                if (p > 0 && (q == 0 || p <= q)) { if (lab.Buy(piece, ref coins)) { bought.Add($"{clock / 60:0} {piece}"); again = true; } } else if (q > 0) { if (lab.Buy(sack, ref coins)) { bought.Add($"{clock / 60:0} {sack}"); again = true; } }
                else if (lab.stands.Count < 2) { if (lab.BuyTable(ref coins)) { bought.Add($"{clock / 60:0} table"); again = true; } }
                else if (lab.Wides < 1 && lab.Made(Recipe.Cell) > 0) { if (lab.BuyWide(ref coins)) { bought.Add($"{clock / 60:0} double"); again = true; } }
                else foreach (var up in ((Upgrade[])Enum.GetValues(typeof(Upgrade))).OrderBy(lab.Price)) if (lab.Buy(up, ref coins)) { bought.Add($"{clock / 60:0} {up}{lab.Grade(up)}"); again = true; break; }
            }
        }
        while (clock < 3 * 3600 && makes < 400)
        {
            if (clock > 900 && lab.school.steps[0] < 6) { lab.school.steps[0] = 6; coins += 99; } Shop(); Deal(); var want = lab.Waiting != null && lab.CanMake(lab.Waiting.Want) && !lab.CanServe ? lab.Waiting.Want : Recipe.None;
            for (var one = Recipe.Crystals; one <= GlassTable.Last && want == Recipe.None; one++) if (lab.Made(one) == 0 && lab.CanMake(one)) want = one;
            for (int i = 0; i < GlassLab.Board && want == Recipe.None; i++) if (lab.Posted(i) is GlassLab.Job job) foreach (var (what, n) in job.Wants) if (lab.stock[(int)what] < n) want = what;
            for (int stars = 0; stars < 3 && want == Recipe.None; stars++) for (var one = Recipe.Crystals; one <= GlassTable.Last && want == Recipe.None; one++) if (lab.CanMake(one) && lab.Level(one) == stars) want = one;
            if (want == Recipe.None) want = Recipe.Key; bool first = lab.Made(want) == 0; float took = Obey(t, want, out string last, 900); Ensure(took >= 0, want + " in the lab's life: " + last + " " + Shown(t)); makes++; Pass(took * 1.8f + 14); if (first) firsts.Add($"{clock / 60:0} {want}");
            if (clock > evening) { evening += 720; foreach (var one in new[] { Recipe.Soap, Recipe.Stick, Recipe.Bomb, Recipe.Bubbles, Recipe.HotIce, Recipe.Oxygen, Recipe.Key, Recipe.Tower, Recipe.Cell, Recipe.Hydrogen, Recipe.Metal, Recipe.Vitriol, Recipe.White, Recipe.Pink, Recipe.Blue, Recipe.Purple, Recipe.Fizz, Recipe.Crystals, Recipe.PureWater, Recipe.Gas }) while (lab.stock[(int)one] > 1 && lab.ToBox(one)) { } coins += lab.Sleep(); }
            if (lab.Wished() == Piece.None && lab.WishedStuff() == Stuff.Brine && ((Upgrade[])Enum.GetValues(typeof(Upgrade))).All(u => lab.Price(u) == 0)) { idleRich++; if (idleRich == 1) rich = clock / 60; if (idleRich == 1) Note($"everything is bought after {clock / 60:0} min and {makes} makes"); }
        }
        Note("first made, in minutes: " + string.Join(", ", firsts)); Note("bought, in minutes: " + string.Join(", ", bought)); Note($"after {clock / 60:0} min: {coins} coins, {makes} makes, {lab.jobsDone} board orders, stars " + string.Join("", Enumerable.Range(1, (int)GlassTable.Last).Select(i => lab.Level((Recipe)i))));
        Ensure(firsts.Count == (int)GlassTable.Last, "Every recipe was reached: " + firsts.Count); Ensure(idleRich == 0 || rich > 75, "Coins are wanted for more than an hour of quick play: " + rich);
    }

    // ------------------------------------------------------------ with a finger

    private static IEnumerable<float> Known(string folder, string name)
    {
        foreach (var w in Begin(folder, name)) yield return w; for (int i = 1; i < GlassTable.Pieces; i++) Compact.owned[i] = GlassTable.Stock((Piece)i); for (int i = 0; i < Compact.supplies.Length; i++) Compact.supplies[i] = true; for (int i = 1; i < Compact.points.Length; i++) Compact.points[i] = 2; Compact.wait = 9999; Compact.guest = 0;
        foreach (var kind in new[] { Recipe.PureWater, Recipe.Crystals, Recipe.Gas }) Plain.made[(int)kind] = 1; Plain.seen = true;
    }
    private static float Amount(Piece kind, Func<GlassTable.Place, float> of) { float most = 0; foreach (var p in Plain.places) if (p.vessel == kind) most = Mathf.Max(most, of(p)); return most; }

    private static IEnumerable<float> Inks(string folder)
    {
        foreach (var w in Known(folder, "inks")) yield return w; Compact.stock[2] = 2; Compact.stock[1] = 1; GlassBench.Open(0); yield return 0.6f; Named("წიგნი").onClick.Invoke(); yield return 0.5f; foreach (var _ in Phone("recipes-book")) yield return 0.1f; foreach (var _ in Phone("recipes-book-16x9", 1280)) yield return 0.1f; PickRecipe(GlassGuide.Name(Recipe.Purple)); yield return 0.5f; Ensure(Plain.recipe == Recipe.Purple && Plates.Shown("Cabbage") && !Plates.Shown("Brine"), "The dye's own tray");
        foreach (var w in Play(Recipe.Purple, 0, "purple", () => Amount(Piece.Flask, p => p.mix.dye) > 4)) yield return w; Ensure(Compact.stock[5] >= 2, "The dye is on the shelf"); Compact.stock[5] = 2;
        Plain.recipe = Recipe.Pink; yield return 0.3f; foreach (var w in Play(Recipe.Pink, 0, "pink", () => Amount(Piece.Beaker, p => p.mix.dye) > 3)) yield return w;
        Plain.recipe = Recipe.Blue; yield return 0.3f; foreach (var w in Play(Recipe.Blue, 0, "blue", () => Amount(Piece.Beaker, p => p.mix.dye) > 3)) yield return w; Ensure(Compact.stock[6] == 1 && Compact.stock[7] == 1, "Both inks");
        Plain.recipe = Recipe.Tower; yield return 0.3f; foreach (var w in Play(Recipe.Tower, 0, "tower", () => Amount(Piece.Beaker, p => p.top.Liquid) > 18)) yield return w; Ensure(Compact.stock[10] == 1 && Compact.stock[6] == 0, "The tower used the inks up");
        // Poured without care the layers mix.
        Plain.recipe = Recipe.Tower; Plain.Put(Piece.Beaker, 2); Compact.stock[7] = 1; Plain.places[2].mix = new GlassMix(27, 8, 0, 3) { dye = 5 }; yield return 0.3f; foreach (var w in Carry(Middle(Plates.Tile("Blue")), Plates.Spot(2), () => !Plates.Headline.Contains("აირია"), 8)) yield return w; foreach (var w in Oops("აირია", "mixed", 2)) yield return w; Note("done");
    }

    private static IEnumerable<float> Pigment(string folder)
    {
        foreach (var w in Known(folder, "pigment")) yield return w; Compact.stock[2] = 2; GlassBench.Open(0); yield return 0.6f; if (CompletionCard.IsOpen) LabUI.CloseTop();
        Plain.recipe = Recipe.Fizz; yield return 0.3f; foreach (var w in Play(Recipe.Fizz, 0, "fizz", () => Amount(Piece.Beaker, p => p.mix.fizz) > 1.5f)) yield return w; Tidy();
        Plain.recipe = Recipe.White; yield return 0.3f; foreach (var w in Play(Recipe.White, 0, "white", () => Amount(Piece.Beaker, p => p.mix.white) > 4)) yield return w; Tidy();
        Plain.recipe = Recipe.Vitriol; yield return 0.3f; foreach (var w in Play(Recipe.Vitriol, 0, "vitriol", () => Amount(Piece.Dish, p => p.mix.Solid) > 3)) yield return w; Ensure(Compact.stock[4] == 1 && Compact.stock[8] == 1 && Compact.stock[9] == 1, "All three are kept"); Note("done");
    }

    private static IEnumerable<float> Shelf(string folder)
    {
        foreach (var w in Known(folder, "shelf")) yield return w; Save.Data.chemCoins = 200; for (int i = 1; i < 11; i++) Compact.stock[i] = i % 3; Compact.sold[2] = 2; for (int i = 0; i < 3; i++) { Compact.jobWait = 0; Compact.Post(0); } yield return 0.3f; foreach (var _ in Phone("shelf-room")) yield return 0.1f;
        foreach (var w in PressAt(GlassLab.GoodsUse)) yield return w; foreach (var _ in Phone("shelf-window")) yield return 0.1f; foreach (var _ in Phone("shelf-window-16x9", 1280)) yield return 0.1f; var job = Compact.Posted(0); int coins = Save.Data.chemCoins; foreach (var (what, n) in job.Wants) Compact.stock[(int)what] = n - 1; Named(GlassShelf.FillName(0)).onClick.Invoke(); yield return 0.2f; Ensure(Save.Data.chemCoins == coins && GlassShelf.Said.StartsWith("გაკლია"), "It says what is missing: " + GlassShelf.Said);
        foreach (var (what, n) in job.Wants) Compact.stock[(int)what] = n; LabUI.CloseTop(); yield return 0.5f; Ensure(Pointer.Instance.At == SaltLead.Spot.Goods, "The shelf is pointed at"); foreach (var w in PressAt(GlassLab.GoodsUse)) yield return w; foreach (var _ in Phone("shelf-ready")) yield return 0.1f; Named(GlassShelf.FillName(0)).onClick.Invoke(); yield return 0.4f; Ensure(Save.Data.chemCoins == coins + job.Pay, "The order is paid"); foreach (var _ in Phone("shelf-sent")) yield return 0.1f;
        Compact.stock[2] = 3; Compact.stock[9] = 2; LabUI.CloseTop(); yield return 0.4f; GlassShelf.Open(); yield return 0.4f; for (int i = 0; i < 2; i++) { Named(GlassGuide.Name(Recipe.PureWater)).onClick.Invoke(); yield return 0.3f; } Named(GlassGuide.Name(Recipe.Vitriol)).onClick.Invoke(); yield return 0.3f; Ensure(Compact.Boxed == 3 && Compact.stock[2] == 1, "Three in the box"); Named(GlassShelf.BoxName(0)).onClick.Invoke(); yield return 0.3f; Ensure(Compact.Boxed == 2, "One is taken back"); foreach (var _ in Phone("shelf-box")) yield return 0.1f; LabUI.CloseTop(); yield return 0.5f;
        coins = Save.Data.chemCoins; int pay = Compact.BoxPay; Ensure(pay > 0, "Something to be paid"); SetHour(10); Ensure(!BedWindow.Evening, "By day nobody comes to the box"); SetHour(20); UnityEngine.Object.FindAnyObjectByType<SaltLabRoom>().Bed(); yield return 0.5f; LabUI.Root.GetComponentsInChildren<UnityEngine.UI.Button>().First(b => b.GetComponentInChildren<TMP_Text>()?.text == "ძილი").onClick.Invoke();
        foreach (var w in Until("the night's pay", () => Save.Data.chemCoins == coins + pay, 6)) yield return w; foreach (var w in Arise2()) yield return w; foreach (var _ in Phone("shelf-morning")) yield return 0.1f; LabUI.CloseTop(); yield return 0.5f; Game.Areas.Move(GlassRoom.Area); yield return 1.3f; Ensure(Compact.Boxed == 0 && Enumerable.Range(0, 3).All(i => Compact.Posted(i) != null), "The box is empty and the board is full in the morning");
        // The catalogue's second page.
        for (int i = 0; i < Compact.supplies.Length; i++) Compact.supplies[i] = false; Save.Data.chemCoins = 100; foreach (var w in PressAt(GlassLab.StoreUse)) yield return w; Leaf(GlassStore.Other); yield return 0.4f; foreach (var _ in Phone("shelf-store")) yield return 0.1f; foreach (var _ in Phone("shelf-store-16x9", 1280)) yield return 0.1f; Named(GlassGuide.Name(Stuff.Cabbage)).onClick.Invoke(); yield return 0.4f; Leaf(GlassStore.Upgrades); yield return 0.4f; foreach (var _ in Phone("shelf-upgrades")) yield return 0.1f; Named(GlassStore.Name(Upgrade.Burner)).onClick.Invoke(); yield return 0.4f; Ensure(Compact.Has(Stuff.Cabbage) && Compact.Better(Upgrade.Burner) && Save.Data.chemCoins == 25, "A sack and a better burner"); LabUI.CloseTop(); yield return 0.4f; Save.Commit(); Save.Reload(); yield return 2; Ensure(Compact.Has(Stuff.Cabbage) && Compact.Better(Upgrade.Burner) && Compact.sent && Compact.jobsDone == 1, "All of it is saved"); Note("done");
    }
}
