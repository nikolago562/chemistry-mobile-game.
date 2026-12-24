using System.Collections.Generic;
using System.IO;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Made = ChemistryGame.SaltProducts;

/// <summary>Phase 4.1: a new game from the character card to the first sale, closed and reopened at every step, then an existing save.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check first product")]
    public static void RunProduct() => Run(folder => Record("product", ProductRoute(folder), folder));

    private static void ProductRules()
    {
        var lab = new SaltLab { jar = 50 }; lab.supplied.salt = 50; var p = lab.products;
        Ensure(lab.Making && p.Next == Made.Step.Soda && !p.Press() && !p.Paint(0) && !p.Salt(lab), "An empty bowl makes nothing");
        p.Soda(); p.Soda(); Ensure(p.Next == Made.Step.Acid && !p.Wet(lab) && p.soda == 2, "Soda alone only gets wet"); p.Acid(); Ensure(Near(p.Gas, 1), "Two to one uses everything up");
        p.Salt(lab); Ensure(lab.jar == 30 && lab.Imbalance() < 0.01f, "Bath salt stays in the books");
        Ensure(p.Wet(lab) && !p.Powder && lab.jar == 50 && lab.Imbalance() < 0.01f, "A wet mix fizzes early and gives the salt back");
        p.Acid(); p.Press(); Ensure(p.gas == 0 && p.Next == Made.Step.Drop && p.Drop() && p.Sell() == 0 && p.Next == Made.Step.Drop, "A bomb with one powder is only for the water");
        p.Drop(); Ensure(p.Next == Made.Step.Soda, "And the bench starts again");
        p.Soda(); p.Soda(); p.Acid(); p.Salt(lab); p.Press(); Ensure(p.CanSell && p.Sell() == Made.FirstPrice && p.Sell() == Made.SaltedPrice && p.Sell() == 0 && !lab.Making, "The first sale, then the salted price, once each");
        var old = JsonUtility.FromJson<SaltLab>("{\"version\":1,\"sold\":27}"); Ensure(old.products != null && old.products.colour == -1 && old.sold == 27, "An older save gets an empty bench");
    }

    private static IEnumerable<float> AtBench(Made.Step step)
    {
        // Killed and reopened: the same step, said again.
        Save.Commit(); Relaunch(); yield return 1.2f;
        Ensure(Lab.products.Next == step && Lab.Imbalance() < 0.05f, "After a relaunch the step is " + step + ", not " + Lab.products.Next);
        var bench = ProductBench.Open(); yield return 0.7f;
        Ensure(bench.Advice != "", "The guide speaks at " + step);
    }

    private static IEnumerable<float> ProductRoute(string folder)
    {
        ProductRules();
        GameSaveManager.TestDirectory = Path.Combine(folder, "product"); Relaunch(); yield return 1.5f;
        Start("first product"); var card = Card();
        foreach (var _ in Phone("product-card")) yield return 0.2f;
        Lab.workshop.seen = true; /* the workshop below comes first otherwise */ card.SelectAppearance(1, 2, 3); card.NameInput.text = "ნინო"; Ensure(card.Confirm(), "The card prints"); Start("after the card"); yield return 1.4f;
        Ensure(Save.Data.playerName == "ნინო" && Save.Data.shirtColor == 3 && Lab.Making, "The look is saved"); foreach (var _ in Phone("product-room")) yield return 0.2f;
        yield return 1.5f; Ensure(!LabUI.AnyOpen && !Game.Dialogue.IsOpen, "Nothing to read stands in the way");
        foreach (var wait in Walk("the product bench", InLab(ProductTable.At + new Vector2(0, 1.7f)))) yield return wait;
        yield return 0.3f; Ensure(TouchControls.Instance.Action != null, "The bench offers a button");
        TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); inputs++; yield return 0.6f;
        var bench = ProductBench.Current; Ensure(bench != null, "The bench opens"); Note("BENCH OPEN");
        foreach (var wait in Until("the hand's move", () => Object.FindAnyObjectByType<GhostHand>() != null, 4)) yield return wait; Note("HAND"); foreach (var _ in Phone("product-soda")) yield return 0.2f;
        void Put(string id, Vector2 at) { Drag(bench.BoardRect, bench.Tile(id), at); inputs++; }
        Put("soda", ProductBench.TubAt); Ensure(Lab.products.soda == 0, "A miss moves nothing");
        Put("soda", ProductBench.BowlAt); Note("FIRST INPUT"); yield return 0.3f; Put("soda", ProductBench.BowlAt); yield return 0.2f;
        foreach (var wait in AtBench(Made.Step.Acid)) yield return wait; bench = ProductBench.Current; Put("acid", ProductBench.BowlAt); yield return 0.3f;
        Put("water", ProductBench.BowlAt); yield return 0.5f; foreach (var _ in Phone("product-early")) yield return 0.2f;
        Ensure(Lab.products.Next == Made.Step.Soda, "An early fizz only starts the bowl again");
        Put("soda", ProductBench.BowlAt); yield return 0.2f; Put("soda", ProductBench.BowlAt); yield return 0.2f; Put("acid", ProductBench.BowlAt); yield return 0.2f;
        foreach (var wait in AtBench(Made.Step.Colour)) yield return wait; bench = ProductBench.Current; foreach (var _ in Phone("product-colour")) yield return 0.2f; Put("colour0", ProductBench.BowlAt); yield return 0.2f;
        foreach (var wait in AtBench(Made.Step.Press)) yield return wait; bench = ProductBench.Current; Put("press", ProductBench.BowlAt); yield return 1.2f;
        foreach (var wait in AtBench(Made.Step.Drop)) yield return wait; bench = ProductBench.Current; foreach (var _ in Phone("product-pressed")) yield return 0.2f;
        Put("bath", ProductBench.TubAt); Note("FIZZING"); yield return 2; foreach (var _ in Phone("product-fizz")) yield return 0.2f;
        foreach (var wait in Until("the fizz to end", () => !bench.Busy, 9)) yield return wait; Ensure(bench.Headline.StartsWith("ძლიერად"), "The result is said: " + bench.Headline);
        foreach (var wait in AtBench(Made.Step.Sell)) yield return wait; bench = ProductBench.Current; foreach (var _ in Phone("product-sell")) yield return 0.2f;
        Put("sell", ProductBench.BoxAt); yield return 0.3f; Ensure(Save.Data.chemCoins == Made.FirstPrice && Lab.products.sold == 1, "Ten coins, once"); Note("FIRST SALE, " + inputs + " inputs");
        foreach (var _ in Phone("product-sold")) yield return 0.2f; bench.Close(); yield return 0.5f;
        // The salt is introduced, also after a kill in the middle of her words.
        foreach (var wait in Until("the salt's introduction", () => Game.Dialogue.IsOpen, 5)) yield return wait;
        Relaunch(); yield return 1.2f; foreach (var wait in Until("her words again", () => Game.Dialogue.IsOpen, 5)) yield return wait; yield return 1; foreach (var _ in Phone("product-salt")) yield return 0.2f;
        foreach (var wait in Choose("მაჩვენე")) yield return wait; LabUI.CloseTop(); yield return 0.4f; Ensure(Lab.products.saltOffered && Lab.Guided && Lab.Next == SaltLab.Goal.Filter, "And the salt begins");
        // The mirror.
        foreach (var wait in Walk("the mirror", InLab(ProductTable.MirrorAt + new Vector2(0, -0.9f)))) yield return wait; yield return 0.3f;
        TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.5f; foreach (var _ in Phone("product-mirror")) yield return 0.2f;
        card = Card(); Ensure(card.NameInput.text == "ნინო", "The mirror knows the name"); LabUI.CloseTop(); yield return 0.4f; Ensure(!card.IsOpen, "And can be left");
        // The player's own crystals go into the next one.
        Lab.jar = 30; Lab.supplied.salt += 30; bench = ProductBench.Open(); yield return 0.4f; bench.Add("soda"); bench.Add("soda"); bench.Add("acid"); yield return 0.4f;
        Ensure(bench.Tile("salt") != null && bench.Advice != "", "The crystals are offered"); bench.Add("salt"); bench.Add("press"); yield return 1.2f; Ensure(Lab.products.salted && Lab.jar == 10 && Lab.Imbalance() < 0.05f, "Salted, and the books hold");
        foreach (var _ in Phone("product-salted")) yield return 0.2f; bench.Close(); yield return 0.3f;

        // A long save from before this phase.
        string kept = Path.Combine(folder, "kept", ConnectedLab.Folder), source = "Logs/save-backup-2026-12-23/chem-lab.json";
        if (!File.Exists(source)) { Note("no old save to check"); yield break; }
        Directory.CreateDirectory(kept); File.Copy(source, Path.Combine(kept, "chem-lab.json"), true);
        GameSaveManager.TestDirectory = Path.Combine(folder, "kept"); Relaunch(); yield return 1.5f;
        Ensure(Lab.sold == 27 && Save.Data.chemCoins == 172 && Lab.shelf == 2 && !LabUI.AnyOpen && !Game.Dialogue.IsOpen && !Lab.Making, "The old save opens as it was: sold " + Lab.sold + ", coins " + Save.Data.chemCoins);
        foreach (var _ in Phone("product-old-save")) yield return 0.2f;
    }
}
