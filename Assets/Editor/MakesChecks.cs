using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Kind = ChemistryGame.SaltMakes.Kind;
using Todo = ChemistryGame.SaltMakes.Step;

/// <summary>Phase 4.3: the four new products by the teacher's hand alone, their ingredients at school, and free mixing with its book.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check more to make")]
    public static void RunMakes() => Run(folder => Record("makes", MakesRoute(folder), folder));

    private static void MakesRules()
    {
        var old = JsonUtility.FromJson<SaltLab>("{\"version\":1,\"sold\":27}"); Ensure(old.makes != null && old.makes.sets.Length == SaltMakes.Kinds, "An older save gets an empty bench");
        var lab = new SaltLab(); var m = lab.makes; int coins = 5;
        Ensure(!m.Add(Kind.Paper, "cabbage") && m.Next(Kind.Paper) == Todo.None && !m.Buy(Kind.Soap, ref coins) && coins == 5, "Nothing without ingredients or coins");
        Ensure(m.Cabbage(lab) && !m.Cabbage(lab) && m.Crate(lab) && !m.Crate(lab), "Gathering is once a day");
        coins = 20; Ensure(m.Buy(Kind.Soap, ref coins) && coins == 14 && !m.Add(Kind.Soap, "lye") && !m.Add(Kind.Foam, "peroxide"), "No lye without goggles, no fountain without soap");
        Ensure(m.Add(Kind.Soap, "goggles") && m.Add(Kind.Soap, "lye") && m.Add(Kind.Soap, "oil") && m.Finish(Kind.Soap, out _) && !m.Use(Kind.Soap) && !m.Bar && m.Sell(Kind.Soap) == 0, "Soap first hardens");
        lab.Step(SaltMakes.SoapSeconds + 1); Ensure(m.Use(Kind.Soap) && m.Sell(Kind.Soap) == 8 && m.Bar && m.sets[(int)Kind.Soap] == 0, "Then it is used and sold, and a set is spent once");
        Ensure(m.Add(Kind.Foam, "bar") && !m.Bar && m.Add(Kind.Foam, "peroxide") && m.Finish(Kind.Foam, out int tip) && tip == SaltMakes.FoamFirst && m.Next(Kind.Foam) == Todo.None, "The last bar makes the fountain");
        var again = JsonUtility.FromJson<SaltLab>(JsonUtility.ToJson(lab)); Ensure(again.makes.goggles && again.makes.used[(int)Kind.Foam] == 1, "It is saved");
        foreach (var a in Mixing.Reagents) foreach (var b in Mixing.Reagents) Ensure(!string.IsNullOrEmpty(Mixing.Find(a.ID, b.ID)?.Why ?? Mixing.NoReaction(a, b)), "Every pair says something: " + a.ID + " + " + b.ID);
    }

    private static void Tap(ProductBench bench, string id) { Ensure(bench.Tile(id) != null, "There is a tile: " + id); bench.Tile(id).GetComponent<Button>().onClick.Invoke(); }

    /// <summary>Only what the teacher asks for, read off the bench's own step, with a relaunch half way.</summary>
    private static IEnumerable<float> Guided(Kind kind)
    {
        var bench = ProductBench.Open(); yield return 0.5f; Ensure(Lab.makes.Now == kind, "The bench is set to the new thing: " + Lab.makes.Now);
        string name = kind.ToString().ToLowerInvariant(); bool killed = false;
        for (int i = 0; i < 20 && !Lab.makes.Taught(kind); i++)
        {
            var next = Lab.makes.Next(kind); string part = Lab.makes.Missing(kind); Ensure(bench.Advice != "", kind + ": she says what to do at " + next);
            if (next == Todo.Dry) { foreach (var _ in Phone("makes-" + name + "-dry")) yield return 0.2f; Lab.Step(SaltMakes.SoapSeconds); yield return 0.3f; continue; }
            if (next == Todo.Finish || next == Todo.Sell || i == 0) foreach (var _ in Phone("makes-" + name + "-" + next)) yield return 0.2f;
            if (next == Todo.Finish && !killed) { killed = true; Save.Commit(); Relaunch(); yield return 1.2f; bench = ProductBench.Open(); yield return 0.5f; Ensure(Lab.makes.Now == kind && Lab.makes.Next(kind) == next, "Reopened at the same step"); }
            Tap(bench, next switch { Todo.Part => part == "colour" ? "colour1" : part, Todo.Finish => "finish", Todo.Use => kind == Kind.Paper && Lab.makes.used[(int)kind] > 0 ? "use1" : "use0", _ => "sell" });
            if (next is Todo.Finish or Todo.Use) { yield return next == Todo.Finish && kind == Kind.Foam ? 2.6f : 1.4f; foreach (var _ in Phone("makes-" + name + "-" + next + "-" + Lab.makes.used[(int)kind])) yield return 0.2f; }
            foreach (var wait in Until("the bench to rest", () => !bench.Busy, 8)) yield return wait; yield return 0.35f;
        }
        Ensure(Lab.makes.Taught(kind), kind + " is made, used and sold"); Note(kind + " done, coins " + Save.Data.chemCoins); bench.Close(); yield return 0.4f;
    }

    private static IEnumerable<float> MakesRoute(string folder)
    {
        Start("more to make"); MakesRules();
        GameSaveManager.TestDirectory = Path.Combine(folder, "makes"); Relaunch(); yield return 1.5f; Greeted(); yield return 0.5f;
        Lab.walked = Lab.sawCrystals = Lab.planPinned = true; Lab.portions = Lab.pours = 1; Lab.products.sold = Lab.products.tried = 1; Lab.products.saltedMade = 1; Lab.products.saltOffered = true; Lab.wide.spot = 1; Lab.sold = 1; Lab.shelf = 1; Lab.school.visited = true; Save.Data.chemCoins = 30;
        Save.Commit(); Relaunch(); yield return 1.5f;
        // The ingredients, by the same zones and talk the player uses.
        LabSchool.GoOut(Game); yield return 1; Game.Areas.Move("greenhouse"); yield return 1.4f; Ensure(Lead == SaltLead.Spot.Flowers && Glows() > 0, "The greenhouse has the cabbage: " + Lead);
        Game.player.transform.position = Pointer.Instance.Target + new Vector2(0, -0.6f); yield return 0.4f; TouchControls.Instance.Action.GetComponent<Button>().onClick.Invoke(); yield return 0.3f; Ensure(Lab.makes.sets[1] == 2 && LabProgress.Has("cabbage") == 1, "Picked"); foreach (var _ in Phone("makes-greenhouse")) yield return 0.2f;
        Game.Personal.Move(false); yield return 1.4f; Ensure(Lab.makes.Lead(Lab, 0) == (SaltLead.Spot.Product, Kind.Paper), "Then the bench (after the tube that waits in its drawer)"); foreach (var wait in Guided(Kind.Paper)) yield return wait;
        LabSchool.GoOut(Game); yield return 1; Game.Areas.Move("storage"); yield return 1.4f; Ensure(Lead == SaltLead.Spot.Ketevan && Game.Classmates.Find(n => n.Def.ID == "ketevan").Wish != null, "Ketevan has the soap set: " + Lead); foreach (var _ in Phone("makes-storeroom")) yield return 0.2f;
        Game.GetComponent<LabSchool>().Talk(Game.Classmates.Find(n => n.Def.ID == "ketevan")); yield return 0.6f; foreach (var wait in Choose("საპნის ნაკრები: 6")) yield return wait; LabUI.CloseTop(); yield return 0.4f; Ensure(Lab.makes.sets[2] == 1, "Bought");
        Game.player.transform.position = SchoolAreas.Def("storage").Origin + LabSchool.CratesAt + new Vector2(0, -0.6f); yield return 0.4f; TouchControls.Instance.Action.GetComponent<Button>().onClick.Invoke(); yield return 0.3f; Ensure(Lab.makes.sets[3] == 1 && Lab.school.rocks == 3, "The crates give both");
        Game.Personal.Move(false); yield return 1.4f; foreach (var wait in Guided(Kind.Soap)) yield return wait; foreach (var wait in Guided(Kind.Foam)) yield return wait;
        Ensure(Lab.makes.Lead(Lab, Save.Data.chemCoins) == (SaltLead.Spot.Ketevan, Kind.Chalk), "Then the chalk set"); Ensure(Lab.makes.Buy(Kind.Chalk, ref Save.Data.chemCoins), "Bought"); foreach (var wait in Guided(Kind.Chalk)) yield return wait;
        Note("done");
    }

    [MenuItem("Chemistry Lab/Check free mixing")]
    public static void RunMixing() => Run(folder => Record("mixing", MixingRoute(folder), folder));

    private static IEnumerable<float> MixingRoute(string folder)
    {
        Start("free mixing"); GameSaveManager.TestDirectory = Path.Combine(folder, "mixing"); Relaunch(); yield return 1.5f; Greeted(); yield return 0.5f;
        Lab.walked = Lab.sawCrystals = Lab.planPinned = true; Lab.portions = Lab.pours = 1; Lab.products.sold = Lab.products.tried = 1; Lab.products.saltedMade = 1; Lab.products.saltOffered = true; Lab.wide.spot = 1; Lab.sold = 1; Lab.shelf = 1; Lab.school.visited = true; Save.Data.chemCoins = 30;
        for (int i = 1; i < SaltMakes.Kinds; i++) Lab.makes.used[i] = Lab.makes.sold[i] = 1;
        Save.Commit(); Relaunch(); yield return 1.5f;
        // The choice, a reaction, a quiet pair, and both in the book.
        var bench = ProductBench.Open(); yield return 0.5f; foreach (var _ in Phone("makes-choose")) yield return 0.2f; Ensure(bench.Tile("mix") != null, "The bench offers a choice"); int before = Save.Data.chemCoins;
        Tap(bench, "mix"); yield return 0.6f; Ensure(Game.Bench.IsOpen && ProductBench.Current == null && Mixing.Stock("vinegar") >= 3, "The mixing bench with its first jars"); foreach (var _ in Phone("makes-mix")) yield return 0.2f;
        Game.Bench.Pick("vinegar"); yield return 1; Game.Bench.Pick("soda"); yield return 1.6f; foreach (var _ in Phone("makes-mix-fizz")) yield return 0.2f; Ensure(LabProgress.Owns("mix:vinegar+soda") || LabProgress.Owns("mix:soda+vinegar"), "It is found"); Ensure(Save.Data.chemCoins == before + 3, "Three coins for a find");
        foreach (var wait in Until("the find's card", () => Object.FindObjectsByType<LabWindow>(FindObjectsSortMode.None).Length > 1, 16)) yield return wait; yield return 0.6f; foreach (var _ in Phone("makes-found")) yield return 0.2f; LabUI.CloseTop(); yield return 0.5f;
        Game.Bench.Pick("salt"); yield return 1; Game.Bench.Pick("sugar"); yield return 3.4f; Ensure(Save.Data.nothingTried.Count == 1 && Save.Data.chemCoins == before + 3, "A quiet pair is kept"); foreach (var _ in Phone("makes-quiet")) yield return 0.2f;
        CollectionScreen.Open("quiet"); yield return 0.6f; foreach (var _ in Phone("makes-book-quiet")) yield return 0.2f; LabUI.CloseTop(); CollectionScreen.Open("reactions"); yield return 0.6f; foreach (var _ in Phone("makes-book")) yield return 0.2f; LabUI.CloseTop(); yield return 0.3f; Game.Bench.Close(); yield return 0.5f;
        LabSchool.GoOut(Game); yield return 1; Game.Areas.Move("storage"); yield return 1.4f; Save.Data.materials.Clear(); Game.GetComponent<LabSchool>().Talk(Game.Classmates.Find(n => n.Def.ID == "ketevan")); yield return 0.8f; for (int i = 0; i < 12 && Game.Dialogue.Choices.Count == 0; i++) { Game.Dialogue.Advance(); yield return 0.05f; } yield return 0.4f; foreach (var _ in Phone("makes-shop")) yield return 0.2f; foreach (var wait in Choose("კიდევ")) yield return wait; foreach (var wait in Choose("ქილების შევსება: 8")) yield return wait; yield return 0.3f; Ensure(Mixing.Stock("vinegar") == 3 && Mixing.Stock("cabbage") == 3, "The jars are full again"); LabUI.CloseTop();
        Note("done");
    }
}
