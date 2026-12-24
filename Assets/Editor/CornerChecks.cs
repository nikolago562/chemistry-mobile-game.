using System.Collections.Generic;
using System.IO;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Kind = ChemistryGame.Workshop.Kind;
using Way = ChemistryGame.SaltLead.Spot;

/// <summary>The courtyard's corner and the player's kitten: their rules, and one walk from the bedroom to the yard and back with two relaunches.</summary>
public static partial class ConnectedLabChecks
{
    private static void CornerRules()
    {
        var shop = new Workshop(); shop.Settle(); shop.rubber = shop.loofah = shop.holders = 3; Ensure(!shop.CanMend(Workshop.Bowl) && !shop.Adopt(1), "The corner opens with the planter");
        shop.planter = Workshop.Works; Ensure(!shop.CornerCalls, "Not before a harvest"); shop.harvests = 1; Ensure(shop.CornerCalls && shop.CornerReady, "Suggested"); shop.cornerSeen = true; Ensure(!shop.CornerCalls, "Once");
        Ensure(!shop.Adopt(1) && shop.Mend(Workshop.Bowl) && !shop.Mend(Workshop.Bowl) && shop.rubber == 2, "The bowl takes one rubber, once");
        Ensure(shop.Mend(Workshop.Canopy) && shop.holders == 1 && shop.Mend(Workshop.Cushion) && shop.loofah == 1 && shop.corner == 7 && !shop.CornerReady, "In any order");
        var short_ = new Workshop { planter = Workshop.Works, holders = 1, loofah = 1, rubber = 1, cornerSeen = true }; Ensure(!short_.Mend(Workshop.Canopy) && !short_.Mend(Workshop.Cushion) && short_.holders == 1 && short_.loofah == 1 && !short_.CornerReady && short_.CanMend(Workshop.Bowl), "Too little takes nothing; the switch's rubber is not asked for");
        Ensure(!shop.Adopt(0) && !shop.Adopt(4) && shop.Adopt(2) && !shop.Adopt(1) && shop.pet == 2 && shop.petOut, "One kitten");
        Ensure(shop.PetFind(4) == Workshop.Loofah && shop.PetFind(4) == 0 && shop.loofah == 2 && shop.PetFind(5) == Workshop.Loofah && shop.PetFind(6) == Workshop.Rubber, "One find a day, of the scarcer"); shop.petOut = false; Ensure(shop.PetFind(7) == 0, "None at home");
        var back = JsonUtility.FromJson<Workshop>(JsonUtility.ToJson(shop)); back.Settle(); Ensure(back.corner == 7 && back.pet == 2 && !back.petOut && back.petDay == 6, "Kept in the save");
        var old = JsonUtility.FromJson<Workshop>("{\"pet\":9,\"corner\":99}"); old.Settle(); Ensure(old.pet == 3 && old.corner == 3 && old.petDay == -1, "A damaged save is put right");
    }

    [MenuItem("Chemistry Lab/Check courtyard corner")]
    public static void RunCorner() => Run(folder => Record("corner", CornerRoute(folder), folder));
    private static IEnumerable<float> CornerRoute(string folder)
    {
        ConnectedLab.StartInLab = false; Start("corner"); GameSaveManager.TestDirectory = Path.Combine(folder, "corner"); SaltLabRoom.ClockShift = 0; Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Card().Confirm();
        foreach (var wait in Until("the first choice", () => WorkshopRoom.Inside && LabUI.AnyOpen, 8)) yield return wait; Named(WorkshopRoom.Name(Kind.Dish)).onClick.Invoke(); yield return 0.6f;
        var shop = Lab.workshop; shop.taken = 3; shop.found = 127; shop.been = 7; shop.walked = 7; shop.built = true; shop.notes = 1; shop.planter = Workshop.Works; shop.wick = new Workshop.Strip { what = Workshop.Microfibre }; shop.sown = shop.harvests = 1; shop.switches = 1; shop.invited = true; yield return 1;

        IEnumerable<float> Yard() { LabSchool.GoOut(Game); yield return 1; Game.Areas.Move(SchoolAreas.Courtyard); yield return 1.3f; }
        IEnumerable<float> At(int thing) { foreach (var wait in Use(SchoolAreas.Courtyard, LabCorner.UseAt[thing] + new Vector2(0, -0.2f))) yield return wait; yield return 0.5f; }
        IEnumerable<float> Shots(string name) { foreach (var _ in Phone(name)) yield return 0.1f; foreach (var _ in Phone(name + "-16x9", 1280)) yield return 0.1f; }
        string Place(string id) { var one = Game.Classmates.Find(n => n.Def.ID == id); return Vector2.Distance(one.transform.position, Game.Areas.World(SchoolAreas.Courtyard, Vector2.zero)) < 12 ? "yard" : "away"; }

        // Seen with empty hands first: a card says what is needed, and nothing is taken.
        foreach (var wait in Yard()) yield return wait; Ensure(Lead == Way.Corner, "The corner is suggested: " + Lead); foreach (var wait in Shots("corner-bare")) yield return wait;
        foreach (var wait in At(Workshop.Bowl)) yield return wait; Ensure(shop.cornerSeen && CompletionCard.IsOpen, "The bowl's card"); foreach (var wait in Shots("corner-bowl-card")) yield return wait; Named("გასაგებია").onClick.Invoke(); yield return 0.5f; Ensure(shop.corner == 0 && Lead != Way.Corner, "Said once");

        // Each thing, and who comes for it.
        shop.rubber = 1; shop.holders = 2; shop.loofah = 2; yield return 0.5f; Ensure(Lead == Way.Corner || !Lab.sawCrystals, "Something to bring: " + Lead);
        foreach (var wait in At(Workshop.Bowl)) yield return wait; Named("შევაკეთოთ").onClick.Invoke(); yield return 0.6f; Ensure(shop.Mended(Workshop.Bowl) && shop.rubber == 0 && LabCorner.Instance.Stray(0) != null, "Kittens come"); yield return 3.2f; foreach (var _ in Phone("corner-drink")) yield return 0.1f;
        foreach (var wait in At(Workshop.Canopy)) yield return wait; foreach (var _ in Phone("corner-canopy-card")) yield return 0.1f; Named("დავდგათ").onClick.Invoke(); yield return 1; Ensure(shop.holders == 0 && Place("ana") == "yard" && Place("luka") == "away", "Ana reads in the shade");
        foreach (var wait in At(Workshop.Cushion)) yield return wait; Named("დავდგათ").onClick.Invoke(); yield return 1; Ensure(shop.corner == 7 && Place("luka") == "yard", "Luka watches the kittens");
        Game.player.GetComponent<Rigidbody2D>().position = Game.Areas.World(SchoolAreas.Courtyard, new Vector2(-1.6f, 2.4f)); foreach (var wait in Until("a nap", () => { for (int i = 0; i < 3; i++) if (LabCorner.Instance.Stray(i).Asleep) return true; return false; }, 40)) yield return wait; foreach (var wait in Shots("corner-done")) yield return wait;
        Game.Areas.Move("hallway"); yield return 1.2f; Ensure(Place("ana") == "away" && Place("luka") == "away", "Friends are in their own rooms again");

        // A kitten of the player's own, from the yard to the bedroom.
        Relaunch(); yield return 1.5f; shop = Lab.workshop; Ensure(shop.corner == 7 && shop.pet == 0, "The corner stays"); foreach (var wait in Yard()) yield return wait; Ensure(Place("ana") == "yard" && Place("luka") == "yard", "And its visitors");
        var stray = LabCorner.Instance.Stray(1); stray.Place(Game.Areas.World(SchoolAreas.Courtyard, new Vector2(-2, 1.9f))); Game.player.GetComponent<Rigidbody2D>().position = stray.At + new Vector2(0.4f, 0); yield return 0.5f; TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.5f; Ensure(CompletionCard.IsOpen, "It would come along"); foreach (var wait in Shots("corner-adopt")) yield return wait;
        Named("წამოვიყვანოთ").onClick.Invoke(); yield return 0.5f; Ensure(shop.pet > 0 && shop.petOut && LabCorner.Instance.Stray(shop.pet - 1) == null, "One is the player's"); var pet = Companion.Instance; int threads = shop.loofah + shop.rubber; foreach (var wait in Until("a find", () => shop.petDay == Lab.day, 15)) yield return wait; Ensure(shop.loofah + shop.rubber == threads + 1, "One piece found"); foreach (var _ in Phone("corner-find")) yield return 0.1f;

        // Home on foot, in the player's steps. The walk's seconds go to the trace.
        foreach (var wait in Walk("the hallway", Game.Areas.World(SchoolAreas.Courtyard, new Vector2(0, SchoolAreas.BackWall - 0.6f)))) yield return wait; yield return 1.3f; Ensure(Game.Areas.Current == "hallway" && Vector2.Distance(pet.Cat.At, Game.player.transform.position) < 2.5f, "It comes along"); foreach (var _ in Phone("corner-hall")) yield return 0.1f;
        foreach (var wait in Walk("the bedroom", Game.Areas.World("hallway", new Vector2(SchoolLayout.DoorX("hallway", Bedroom.Area), SchoolAreas.BackWall - 0.6f)))) yield return wait; yield return 1.3f; Ensure(Bedroom.Inside, "Home: " + Game.Areas.Current);
        foreach (var wait in Walk("the basket", Game.Areas.World(Bedroom.Area, Companion.BasketUse + new Vector2(-0.8f, -0.4f)))) yield return wait; yield return 0.8f; Ensure(Vector2.Distance(pet.Cat.At, Game.player.transform.position) < 2, "At the player's heels: " + pet.Cat.At); foreach (var _ in Phone("corner-home")) yield return 0.1f;
        foreach (var wait in Use(Bedroom.Area, Companion.BasketUse)) yield return wait; Ensure(!shop.petOut, "It stays in its basket"); Game.player.GetComponent<Rigidbody2D>().position = Game.Areas.World(Bedroom.Area, new Vector2(-1, -1.6f)); foreach (var wait in Until("a nap at home", () => pet.Cat.Asleep, 60)) yield return wait; foreach (var wait in Shots("corner-basket")) yield return wait;

        // Another launch: the same kitten at home, taken to the yard again, without a second find that day.
        int coat = shop.pet; Relaunch(); yield return 1.5f; shop = Lab.workshop; pet = Companion.Instance; Ensure(shop.pet == coat && !shop.petOut && Bedroom.Inside && pet.Cat.gameObject.activeSelf, "It waited at home: " + shop.pet + "/" + coat + " " + shop.petOut + " " + Game.Areas.Current + " " + Game.Personal.Inside + " " + pet.Cat.gameObject.activeSelf);
        Game.Areas.Move("hallway"); yield return 1; Ensure(!pet.Cat.gameObject.activeSelf, "Left at home it stays there"); Game.Areas.Move(Bedroom.Area); yield return 1; foreach (var wait in Use(Bedroom.Area, Companion.BasketUse)) yield return wait; Ensure(shop.petOut, "Out again"); Game.player.GetComponent<Rigidbody2D>().position = Game.Areas.World(Bedroom.Area, Bedroom.MirrorUse); yield return 0.6f; Ensure(TouchControls.Instance.Action != null, "After school the bedroom still works"); threads = shop.loofah + shop.rubber;
        foreach (var wait in Yard()) yield return wait; yield return 7; Ensure(pet.Playing && shop.loofah + shop.rubber == threads && pet.Cat.At.x < Game.Areas.World(SchoolAreas.Courtyard, Vector2.zero).x - 1.5f, "It plays with the others"); foreach (var wait in Shots("corner-together")) yield return wait;
        Game.Areas.Move("greenhouse"); yield return 1; Ensure(!pet.Playing && Vector2.Distance(pet.Cat.At, Game.player.transform.position) < 2, "And leaves with the player"); Note("done");
    }
}
