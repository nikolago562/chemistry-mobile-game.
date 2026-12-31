using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Glass = ChemistryGame.SaltGrow.Kind;
using Kind = ChemistryGame.SaltMakes.Kind;

/// <summary>Phase 4.6: gifts open moments, moments give recipes and changes, and dye, charms and big crystals show in the lab, on the player and at school.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check rewards")]
    public static void RunRewards() => Run(folder => Record("rewards", RewardsRoute(folder), folder));

    private static void RewardRules()
    {
        // A save from 4.5 has shorter lists.
        var old = JsonUtility.FromJson<SaltLab>("{\"version\":1,\"makes\":{\"sets\":[0,1,2,0,0],\"bowl\":[0,0,0,0,0],\"sold\":[0,1,0,0,0]},\"grow\":{\"taken\":[2,1,0],\"left\":[0,9,0],\"growing\":[false,true,false],\"stock\":[1,0,0]}}");
        old.makes.Settle(); old.grow.Settle();
        Ensure(old.makes.sets.Length == SaltMakes.Kinds && old.makes.sets[2] == 2 && old.makes.charms.Length == 3 && old.grow.taken.Length == SaltGrow.Kinds && old.grow.taken[0] == 2 && old.grow.growing[1] && !old.grow.Unlocked(Glass.Alum) && old.friends.hearts.Length == SaltFriends.Ids.Length, "An older save keeps what it had");
        var lab = new SaltLab(); var f = lab.friends; var m = lab.makes; int coins = 50;
        Ensure(!m.Buy(Kind.Dye, ref coins) && coins == 50 && !f.Gift(lab, "ana", "paper") && !f.Ready("ana"), "No recipe, nothing to give"); m.pieces[1] = 3; m.sold[1] = 1;
        Ensure(f.Want(lab) == ("ana", "paper") && f.Gift(lab, "ana", "paper") && !f.Gift(lab, "ana", "paper") && m.pieces[1] == 2, "One gift a person a day"); Ensure(f.Ready("ana") && f.See(lab, "ana") == "dye" && f.See(lab, "ana") == null && m.dye && m.sets[5] == 1, "The recipe comes with a set, once");
        Ensure(f.Gift(lab, "mariam", "paper") && !f.Ready("mariam"), "Anything else is worth less"); lab.day++; Ensure(f.Gift(lab, "ana", "paper") && !f.Ready("ana"), "And the next day again");
        foreach (var kind in new[] { Kind.Dye, Kind.Charm })
        {
            m.Teach(kind); int sets = m.sets[(int)kind]; m.Teach(kind); Ensure(m.sets[(int)kind] == sets, "Told twice, given once"); m.goggles = false; MakeOne(m, kind, ref coins); Ensure(m.Taught(kind) && m.pieces[(int)kind] == 1, kind + ": one tried, one sold, one left");
        }
        Ensure(m.coat == 2 && m.charms[0] == 2 && lab.rooms.Adorn(lab, 0, out int pay) && pay == SaltRooms.FirstPay && !lab.rooms.Adorn(lab, 1, out _) && lab.rooms.banners[0] == 2, "The cloth hangs once"); m.pieces[5] = 1; Ensure(lab.rooms.Adorn(lab, 0, out pay) && pay == 0, "New colours pay nothing");
        lab.grow.alum = true; Ensure(lab.grow.Start(lab, Glass.Alum) && !lab.grow.Start(lab, Glass.Vitriol)); lab.grow.Pass(SaltGrow.Time(Glass.Alum)); Ensure(lab.grow.Take(Glass.Alum) && lab.grow.stock[3] == 0 && lab.grow.Start(lab, Glass.Alum), "The first big one stays"); lab.grow.Pass(1e6f); Ensure(lab.grow.Take(Glass.Alum) && lab.grow.Sell(Glass.Alum) == 36, "The next can be sold");
        foreach (string id in SaltFriends.Ids) { f.Add(id, 99); while (f.Ready(id)) f.See(lab, id); Ensure(f.Seen(id) == SaltFriends.Moments && f.Choices(lab, id).Length == 0 && f.Progress(id) == null, id + " has told everything"); }
        Ensure(lab.rooms.lit && lab.grow.vitriol && m.charm, "Everything is given");
    }
    private static void Ensure(bool ok) => Ensure(ok, "A step of the rules");

    /// <summary>Reads the moment to its card and closes it.</summary>
    private static IEnumerable<float> Told(string id, string shot)
    {
        int before = Lab.friends.Seen(id);
        for (int i = 0; i < 12 && Game.Dialogue.IsOpen; i++) { Game.Dialogue.Advance(); yield return 0.05f; }
        yield return 0.7f; Ensure(Lab.friends.Seen(id) == before + 1 && CompletionCard.IsOpen, id + " gives something"); foreach (var _ in Phone(shot)) yield return 0.1f; LabUI.CloseTop(); yield return 0.4f;
    }

    private static IEnumerable<float> RewardsRoute(string folder)
    {
        Start("rewards"); RewardRules(); Note("rules hold"); GameSaveManager.TestDirectory = Path.Combine(folder, "rewards"); Relaunch(); yield return 1.5f; foreach (var wait in Until("the character card", () => Save.Data.profileCompleted || UnityEngine.Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Greeted(); yield return 0.3f;
        Lab.packed = Lab.supplied.salt = 60; Lab.jars = Lab.shelf = Lab.sold = 1; Lab.walked = Lab.paper = Lab.sawCrystals = Lab.planPinned = Lab.tube = Lab.tubeBuilt = true; Lab.products.sold = Lab.products.tried = Lab.products.saltedMade = 1;
        for (int i = 1; i < 5; i++) Lab.makes.used[i] = Lab.makes.sold[i] = 1; Lab.makes.jars = true; Lab.makes.pieces[1] = Lab.makes.pieces[4] = 2; Lab.makes.look[4] = 2; for (int i = 0; i < 3; i++) { Lab.rooms.used[i] = 1; Lab.rooms.day[i] = Lab.day; Lab.grow.taken[i] = 1; }
        Ensure(Lab.At(0) != null || Lab.PlaceDish(Lab.narrow, 0), "A bowl under the tube"); Lab.asks = new SaltAsks { day = "-", seen = true, since = Lab.grow.total }; Lab.jars = 0; LabSchool.GoOut(Game); yield return 1.2f;
        // A gift, the moment it opens, and the recipe.
        Game.Areas.Move("classroom"); yield return 1.2f; Ensure(Lead == SaltLead.Spot.Ana, "Ana would like something: " + Lead + " " + Pointer.Instance.Text); foreach (var wait in Talk("ana", "საჩუქარი", "gift-ask")) yield return wait;
        yield return 0.3f; foreach (var _ in Phone("gift-choose")) yield return 0.1f; foreach (var wait in Choose("ფერმცვლელი")) yield return wait; foreach (var _ in Phone("gift-thanks")) yield return 0.1f; foreach (var wait in Told("ana", "gift-recipe")) yield return wait; Ensure(Lab.makes.sets[5] == 1 && Lab.makes.pieces[1] == 1, "The first set");
        Lab.friends.Add("giorgi", 2); Game.Areas.Move("storage"); yield return 1.2f; Lab.school.iceGone = true; Game.GetComponent<LabSchool>().Talk(Game.Classmates.Find(n => n.Def.ID == "giorgi")); yield return 0.5f; foreach (var wait in Told("giorgi", "gift-charm")) yield return wait;
        // Both recipes by the teacher's hand, then on the player and in the window.
        Game.Personal.Move(false); yield return 1.4f; foreach (var wait in Guided(Kind.Dye)) yield return wait; foreach (var wait in Guided(Kind.Charm)) yield return wait;
        Ensure(Save.Data.equippedLabCoatID == SaltMakes.Coat && Lab.makes.charms[0] == 2, "The coat is worn and the charm hangs"); var body = Game.player.GetComponent<Rigidbody2D>(); body.position = (Vector2)Game.Personal.RoomOrigin + new Vector2(2, 0.4f); yield return 0.8f; foreach (var _ in Phone("reward-coat")) yield return 0.1f;
        // The big crystals: ten hours do not finish them, twenty do.
        Lab.friends.Add("ketevan", 2); Lab.friends.Add("luka", 2); Lab.friends.See(Lab, "ketevan"); Lab.friends.See(Lab, "luka"); yield return 0.3f; var window = GrowShelf.Open(); var page = window.GetComponent<GrowShelf.Page>(); yield return 0.5f; foreach (var _ in Phone("big-start")) yield return 0.1f; foreach (var _ in Phone("big-start-16x9", 1280)) yield return 0.1f;
        page.Act(Glass.Alum).onClick.Invoke(); page.Act(Glass.Vitriol).onClick.Invoke(); Lab.grow.Pass(10 * 3600); yield return 0.4f; Ensure(!Lab.grow.AnyReady, "They are slow"); foreach (var _ in Phone("big-growing")) yield return 0.1f; Lab.grow.alert = SaltGrow.Alert.No; window.Close(); yield return 0.5f; foreach (var _ in Phone("big-room")) yield return 0.1f;
        Lab.grow.Pass(10 * 3600); window = GrowShelf.Open(); page = window.GetComponent<GrowShelf.Page>(); yield return 0.4f; page.Act(Glass.Alum).onClick.Invoke(); page.Act(Glass.Vitriol).onClick.Invoke(); yield return 0.4f; foreach (var _ in Phone("big-taken")) yield return 0.1f; window.Close(); yield return 0.5f;
        Ensure(new[] { "crystal_alum", "crystal_vitriol" }.All(id => Save.Data.labPlacements.Any(p => p.itemID == id)), "Both stand in the lab"); foreach (var _ in Phone("big-stands")) yield return 0.1f; Note("made and grown");
        // School: banners, chalk and lights.
        LabSchool.GoOut(Game); yield return 1; Game.Areas.Move(SaltRooms.Upstairs); yield return 1.2f; Ensure(Lead == SaltLead.Spot.Banners && Glows() > 0, "The bare corridor leads: " + Lead); foreach (var _ in Phone("school-dark")) yield return 0.1f;
        int coins = Save.Data.chemCoins; foreach (var wait in Use(SaltRooms.Upstairs, LabRewards.Places[0])) yield return wait; Ensure(Lab.rooms.banners[0] > 0 && Save.Data.chemCoins == coins + SaltRooms.FirstPay, "Hung and paid"); Lab.makes.pieces[5] = 1; Lab.makes.look[5] = 0;
        Game.Areas.Move("hallway"); yield return 1.2f; Lab.friends.Add("nika", 5); Lab.friends.See(Lab, "nika"); Game.GetComponent<LabSchool>().Talk(Game.Classmates.Find(n => n.Def.ID == "nika")); yield return 0.5f; foreach (var wait in Told("nika", "gift-lights")) yield return wait;
        Game.Areas.Move(SaltRooms.Upstairs); yield return 1.2f; foreach (var _ in Phone("school-lit")) yield return 0.1f; foreach (var _ in Phone("school-lit-16x9", 1280)) yield return 0.1f;
        Game.Areas.Move(SchoolAreas.Courtyard); yield return 1.2f; foreach (int place in new[] { 1, 2 }) foreach (var wait in Use(SchoolAreas.Courtyard, LabRewards.Places[place])) yield return wait; Ensure(Lab.rooms.banners[1] == 1 && Lab.rooms.chalks == 1, "The yard is dressed"); Tidy(SchoolAreas.Courtyard); yield return 0.4f; foreach (var _ in Phone("school-yard")) yield return 0.1f; foreach (var _ in Phone("school-yard-16x9", 1280)) yield return 0.1f;
        Save.Data.ownedLabItems.Add("lamp"); int had = Save.Data.chemCoins, worth = PersonalLab.Catalog.First(c => c.ID == "lamp").Price;
        string paid = ""; var sets = LabProgress.FurnitureSets.Where(set => !Save.Data.collection.Contains("set:" + set.id)).ToArray();
        // Every other moment, one talk each, and what it all looks like at home.
        foreach (string id in SaltFriends.Ids)
        {
            var npc = Game.Classmates.Find(n => n.Def.ID == id); Lab.friends.Add(id, 9);
            while (Lab.friends.Ready(id)) { Game.Dialogue.Converse(npc, npc.Def.Name, () => Game.GetComponent<LabRewards>().Moment(npc)); int purse = Save.Data.chemCoins; yield return 0.3f; foreach (var wait in Told(id, "gift-last")) yield return wait; if (Save.Data.chemCoins != purse) paid += " " + id + " " + Lab.friends.Seen(id) + ": +" + (Save.Data.chemCoins - purse); }
        }
        worth += sets.Where(set => Save.Data.collection.Contains("set:" + set.id)).Sum(set => set.coins); // their gifts can complete a furniture set, which pays once
        Ensure(Save.Data.chemCoins == had + worth, "A lamp already bought is worth its price: " + (Save.Data.chemCoins - had) + " of" + paid);
        Game.Personal.Move(false); yield return 1.4f; Ensure(Save.Data.unlockedCosmeticIDs.Contains("hat_violet"), "Something to wear"); body.position = (Vector2)Game.Personal.RoomOrigin + new Vector2(2, 0.4f); yield return 0.6f; foreach (var _ in Phone("reward-home")) yield return 0.1f; foreach (var _ in Phone("reward-home-16x9", 1280)) yield return 0.1f;
        Game.Profile.OpenIdCard(null); yield return 0.6f; foreach (var _ in Phone("reward-mirror")) yield return 0.1f; foreach (var _ in Phone("reward-mirror-16x9", 1280)) yield return 0.1f; Ensure(Game.Profile.Dyed, "The coat shows in the mirror"); Game.Profile.Worn = "hat_violet"; Game.Profile.Confirm(); yield return 1.6f; Ensure(Save.Data.equippedHatOrGogglesID == "hat_violet" && Save.Data.equippedLabCoatID == SaltMakes.Coat, "Both stay on"); foreach (var _ in Phone("reward-hat")) yield return 0.1f;
        Game.Profile.OpenIdCard(null); yield return 0.4f; Game.Profile.Dyed = false; Game.Profile.Worn = ""; Game.Profile.Confirm(); yield return 1.4f; Ensure(Save.Data.equippedLabCoatID == "" && Save.Data.equippedHatOrGogglesID == "", "And both come off");
        LabHome.Open("decor"); yield return 0.6f; foreach (var _ in Phone("reward-decor")) yield return 0.1f; LabUI.CloseTop(); yield return 0.3f;
        string kept = JsonUtility.ToJson(Lab.friends) + JsonUtility.ToJson(Lab.rooms); Save.Commit(); Relaunch(); yield return 1.5f; Ensure(kept == JsonUtility.ToJson(Lab.friends) + JsonUtility.ToJson(Lab.rooms), "Everything stays after a relaunch");
        Note("done");
    }
}
