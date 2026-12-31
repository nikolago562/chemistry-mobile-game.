using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Kind = ChemistryGame.Workshop.Kind;
using Room = ChemistryGame.SaltRooms.Room;
using Way = ChemistryGame.SaltLead.Spot;

/// <summary>Docs/GAME.md, Phase 8.2: a player who only uses the workshop can fill requests, help everyone and hear every friend's story.</summary>
public static partial class ConnectedLabChecks
{
    private static readonly string[] Goods = { "star", "crystal", "gas", "loofah" };

    private static void PeopleRules()
    {
        // The school begins with a second result, and asks only for what was made.
        var lab = new SaltLab(); var shop = lab.workshop; var today = new DateTime(2026, 12, 31); double total = 0; shop.Settle(); shop.Choose(Kind.Dish);
        shop.found = Workshop.CleanSalt; shop.taken = 1; Ensure(!SaltSchool.Calls(lab), "One result is not enough"); shop.found |= Workshop.BigCrystal; shop.rooms = 2; Ensure(SaltSchool.Calls(lab) && !SaltAsks.Open(lab), "Two are, once the player goes there");
        lab.school.visited = true; Ensure(SaltAsks.Open(lab) && lab.asks.Refresh(lab, total, today) && lab.asks.list.All(a => a.Open && a.item is "jar" or "crystal"), "Only what was made: " + string.Join(", ", lab.asks.list.Select(a => a.item)));

        // Salt is one store: whole jars of it, gram for gram.
        lab.jar = lab.supplied.salt = 95; Ensure(lab.SaltJars == 3 && lab.school.CanMelt(lab) && lab.school.Melt(lab) == SaltSchool.IcePay && Near(lab.jar, 35) && lab.jars == 0 && lab.Imbalance() < 0.1f, "Two jars for the ice");
        lab.school.flowers = 1; Ensure(lab.school.CanLight(lab) && lab.school.CanPaint(lab) && lab.school.Light(lab) == SaltSchool.LampPay && Near(lab.jar, 5) && !lab.school.CanPaint(lab) && lab.school.Light(lab) == 0 && lab.Imbalance() < 0.1f, "One for the lamp, and none is left"); lab.TakeJars(4); Ensure(Near(lab.jar, 5) && lab.jars == 0, "Never below nothing");
        var line = new SaltLab { portions = 1, jar = 90, supplied = new SaltMix(0, 120, 0), packed = 30, jars = 1 }; Ensure(line.SaltJars == 1 && !line.school.CanMelt(line) && !line.school.CanLight(line) && SaltAsks.Stock(line, "jar") == 1, "With the line begun only packed jars count, and the lamp needs its bench");

        // What the player still needs is not given away.
        shop.found |= Workshop.Candle | Workshop.Sponge; shop.jars = 1; shop.loofah = 3; Ensure(shop.Spare("gas") == 0 && shop.Spare("loofah") == 0, "The stand's jar and the cushion's loofah stay"); shop.built = true; shop.corner = 1 << Workshop.Cushion; Ensure(shop.Spare("gas") == 1 && shop.Spare("loofah") == 2, "After that they are free");
        shop.kept.Clear(); foreach (float grams in new[] { 20f, 4f, 50f }) shop.kept.Add(new Workshop.Crystal { grams = grams }); shop.Give("crystal", 1); Ensure(shop.kept.Count == 2 && shop.kept.All(c => c.grams >= 20), "The smallest crystal goes first");
        // A star waits until it is sold or given.
        var mold = new Workshop.Table { kind = Kind.Mold, shape = 1, cast = true, wet = 0.6f, hard = 1 }; Ensure(!shop.Knows("star") && shop.Release(mold) == Workshop.Cast.Good && shop.stars == 1 && shop.Knows("star") && shop.SellStar() == Workshop.StarPay && shop.SellStar() == 0 && shop.Knows("star"), "A star is kept, then sold once");
        shop.stars = 2; var copy = JsonUtility.FromJson<Workshop>(JsonUtility.ToJson(shop)); copy.Settle(); Ensure(copy.stars == 2 && copy.kept.Count == 2, "Kept in the save"); var old = JsonUtility.FromJson<Workshop>("{\"rooms\":3,\"loofah\":2}"); old.Settle(); Ensure(old.Knows("loofah") && old.stars == 0, "A save from before knows its loofah");

        // Every request is filled and paid once.
        shop.found |= Workshop.Lime; int asked = 0; var items = new HashSet<string>();
        for (int day = 1; day <= 60; day++)
        {
            Ensure(lab.asks.Refresh(lab, total += SaltAsks.DaySeconds + 1, today = today.AddDays(1)), "New ones every day");
            foreach (var ask in lab.asks.list.Where(a => a.Open).ToArray())
            {
                items.Add(ask.item); Fill(); int paid = 0; for (int i = 0; i < 9 && ask.Open; i++) { Fill(); paid += lab.asks.Give(lab, ask.who); }
                Ensure(ask.done && paid == ask.pay && paid > 0, ask.who + " gets " + ask.item + ": " + paid); asked++;
            }
        }
        Ensure(items.SetEquals(Goods.Append("jar")), "Every kind is asked for: " + string.Join(", ", items) + " in " + asked);
        void Fill() { shop.stars = shop.jars = 4; shop.loofah = 9; while (shop.kept.Count < 4) shop.kept.Add(new Workshop.Crystal { grams = 9 }); lab.jar += 120; lab.supplied.salt += 120; }

        // Every story, with gifts from the workshop alone.
        var home = new SaltLab(); home.school.visited = true; shop = home.workshop; shop.Settle(); shop.Choose(Kind.Dish); shop.found = 255 | Workshop.Sponge | Workshop.Star; shop.built = true; shop.corner = 7; var given = new List<string>(); int days = 0;
        for (; days < 30 && home.friends.seen.Any(n => n < SaltFriends.Moments); days++, home.day++)
            foreach (string who in SaltFriends.Ids)
            {
                shop.stars = 1; shop.jars = 1; shop.loofah = 2; shop.kept.Clear(); shop.kept.Add(new Workshop.Crystal { grams = 9 });
                var choices = home.friends.Choices(home, who); if (choices.Length == 0) continue;
                Ensure(SaltFriends.Loves(who, choices[0]) && home.friends.Gift(home, who, choices[0]) && SaltAsks.Stock(home, choices[0]) == 0, who + " is glad of " + choices[0]);
                while (home.friends.Ready(who)) given.Add(home.friends.See(home, who));
            }
        Ensure(days <= 5 && given.Count == SaltFriends.Ids.Length * SaltFriends.Moments && given.Contains("decor:plasma") && given.Contains("decor:poster_table") && !given.Contains("alum") && !given.Contains("vitriol") && home.grow.alum && home.grow.vitriol, "All stories in " + days + " days, with nothing for a shelf that is not there");

        // The rooms where Elene and Lasha are.
        foreach (Room room in Enum.GetValues(typeof(Room)))
        {
            var visit = new SaltLab(); Ensure(!SaltRooms.Open(visit, room), room + " is shut at first"); visit.workshop.found = Workshop.Star | Workshop.Sponge | Workshop.Lime; visit.workshop.built = true; visit.workshop.corner = 7;
            Ensure(SaltRooms.Open(visit, room) && visit.rooms.CanUse(visit, room), "Its thing opens " + room); Once(); Ensure(!visit.rooms.CanUse(visit, room), "The first time is free, then it wants one more");
            visit.workshop.stars = visit.workshop.jars = 1; visit.workshop.loofah = 2; Once(); Ensure(visit.workshop.Spare(SaltRooms.Good(room)) == 0, "And uses it up");
            void Once() { if (room == Room.Wash) { Ensure(visit.rooms.Lather(visit), "Lather"); visit.rooms.breaths = 0; visit.rooms.Free(visit, 10); } else Ensure(visit.rooms.Keep(visit, room, new string('1', SaltRooms.Wide * SaltRooms.High), out _), "Drawn"); }
        }

        // The guide names what is in hand, but never on the way to the greenhouse.
        var led = new SaltLab(); led.school.visited = true; led.workshop = new Workshop { rooms = 3, been = 7, taken = 3, found = Workshop.Fitted | Workshop.Gas | Workshop.CleanSalt | Workshop.Star, stars = 1 }; led.workshop.Settle(); led.workshop.Choose(Kind.Dish);
        led.asks.day = "-"; led.asks.list[0] = new SaltAsks.Ask { who = "mariam", item = "star", count = 1, pay = 22 }; Ensure(SaltLead.Next(led, 0, 0, true).at == Way.Workshop && SaltLead.Next(led, 0, 0, false, "hallway").at == Way.Notices && SaltLead.Next(led, 0, 0, false, SchoolAreas.Courtyard).at == Way.Mariam, "Work first at home, people first at school");
        led.workshop.found |= Workshop.Candle; Ensure(SaltLead.Next(led, 0, 0, false, "hallway").at == Way.Planter, "An errand is not interrupted");
    }

    [MenuItem("Chemistry Lab/Check people and the workshop")]
    public static void RunPeople() => Run(folder => Record("people", PeopleRoute(folder), folder));
    private static IEnumerable<float> PeopleRoute(string folder)
    {
        ConnectedLab.StartInLab = false; Start("people"); GameSaveManager.TestDirectory = Path.Combine(folder, "people"); SaltLabRoom.ClockShift = 0; Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => UnityEngine.Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Card().Confirm();
        foreach (var wait in Until("the first choice", () => WorkshopRoom.Inside && LabUI.AnyOpen, 8)) yield return wait; Named(WorkshopRoom.Name(Kind.Dish)).onClick.Invoke(); yield return 0.6f;
        var shop = Lab.workshop; shop.taken = 3; shop.found = 255; shop.been = 15; shop.walked = 7; shop.built = shop.invited = shop.cornerSeen = true; shop.notes = shop.noticed = 1; shop.planter = Workshop.Works; shop.wick = new Workshop.Strip { what = Workshop.Microfibre }; shop.sown = shop.harvests = 1; shop.switches = 1; shop.corner = 7; yield return 0.8f;
        foreach (string id in new[] { "art", "wash", "chem" }) Ensure(id == "chem" == SchoolAreas.Unlocked(id + "room"), "Only the chalk of the limewater opens a door yet: " + id);

        Game.Areas.Move(SaltRooms.Upstairs); yield return 1.4f; foreach (var _ in Phone("people-locked")) yield return 0.1f; Game.Areas.Move(Workshop.Area); yield return 1.2f;

        // A star is cast, kept, and one of two sold at the bench.
        var mold = shop.tables.Find(t => t.kind == Kind.Mold); shop.ChangeForm(mold, 1); WorkshopTable.Open(mold); yield return 1; var bench = WorkshopTable.Current; int coins = Save.Data.chemCoins;
        mold.cast = true; mold.wet = 0.6f; mold.hard = 1; yield return 0.3f; Ensure(bench.Do("release") && shop.stars == 1 && Save.Data.chemCoins == coins, "Kept, not sold"); yield return 0.5f; foreach (var _ in Phone("people-star")) yield return 0.1f;
        shop.stars = 3; mold.mix = new SaltMix(90, 0, 0); mold.powder = 160; shop.Hand = new SaltMix(50, 0, 0); shop.tilted = true; yield return 0.5f; foreach (var _ in Phone("people-star-full")) yield return 0.1f; foreach (var _ in Phone("people-star-16x9", 1280)) yield return 0.1f;
        bench.Tile("star").GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.4f; Ensure(shop.stars == 2 && Save.Data.chemCoins == coins + Workshop.StarPay, "One is sold"); LabUI.CloseTop(); yield return 0.4f; Ensure(SchoolAreas.Unlocked(SaltRooms.Art), "The star opens the art room");

        // The hall: Nika's lamp with salt from the workshop, and the board.
        Lab.jar += 95; Lab.supplied.salt += 95; shop.jars = 3; shop.loofah = 4; shop.found |= Workshop.Sponge; shop.kept.Add(new Workshop.Crystal { grams = 12 });
        LabSchool.GoOut(Game); yield return 1.6f; Ensure(Lab.asks.list.All(a => a.who != "" && (a.item == "jar" || Workshop.IsGood(a.item))), "The board asks for the workshop's things"); foreach (var _ in Phone("people-hall")) yield return 0.1f;
        Lab.asks.list = new[] { new SaltAsks.Ask { who = "giorgi", item = "gas", count = 1, pay = 16 }, new SaltAsks.Ask { who = "luka", item = "crystal", count = 1, pay = 19 }, new SaltAsks.Ask { who = "ana", item = "star", count = 1, pay = 22 }, new SaltAsks.Ask { who = "mariam", item = "loofah", count = 3, pay = 60 } };
        AskBoard.Open(); yield return 0.6f; foreach (var _ in Phone("people-board")) yield return 0.1f; foreach (var _ in Phone("people-board-16x9", 1280)) yield return 0.1f; LabUI.CloseTop(); yield return 0.4f;
        coins = Save.Data.chemCoins; Speak("nika"); yield return 0.6f; foreach (var _ in Phone("people-nika")) yield return 0.1f; foreach (var wait in Choose("აიღე ერთი ქილა")) yield return wait; yield return 0.6f; Ensure(Lab.school.lampLit && Lab.SaltJars == 2 && Save.Data.chemCoins == coins + SaltSchool.LampPay, "The big lamp is lit"); foreach (var _ in Phone("people-lamp")) yield return 0.1f;

        // The storeroom: the ice, then a request, then a gift and the story it opens.
        Game.Areas.Move("storage"); yield return 1.4f; Speak("giorgi"); yield return 0.6f; foreach (var wait in Choose("მოვაყრი")) yield return wait; yield return 3; Ensure(Lab.school.iceGone && Lab.SaltJars == 0, "The ice melts");
        Speak("giorgi"); yield return 0.6f; foreach (var _ in Phone("people-give")) yield return 0.1f; foreach (var wait in Choose("აიღე")) yield return wait; yield return 0.6f; Ensure(shop.jars == 2 && Lab.asks.Of("giorgi") == null && Lab.friends.Ready("giorgi"), "A jar of gas for Giorgi");
        Speak("ketevan"); yield return 0.6f; foreach (var wait in Choose("საჩუქარი")) yield return wait; yield return 0.3f; foreach (var _ in Phone("people-gift")) yield return 0.1f; foreach (var wait in Choose("ძაფზე")) yield return wait; Ensure(shop.kept.Count == 0, "The crystal is given"); foreach (var wait in Told("ketevan", "people-story")) yield return wait; Ensure(Save.Data.ownedLabItems.Contains("plasma"), "A thing for the room, not for the shelf");

        // Upstairs: what the last door wants, and Elene's room.
        Game.Areas.Move(SaltRooms.Upstairs); yield return 1.4f; foreach (var _ in Phone("people-upstairs")) yield return 0.1f; Game.Areas.Move(SaltRooms.Art); yield return 1.4f; Speak("elene"); yield return 0.6f; foreach (var wait in Choose("საუბარი")) yield return wait; foreach (var _ in Phone("people-elene")) yield return 0.1f; foreach (var wait in Choose("კი!")) yield return wait; yield return 0.8f; Ensure(LabUI.AnyOpen, "The drawing opens"); LabUI.CloseTop(); yield return 0.4f;
        Save.Commit(); Relaunch(); yield return 1.5f; Ensure(Lab.workshop.stars == 2 && Lab.school.lampLit && Lab.school.iceGone && Lab.friends.Seen("ketevan") == 1 && !Lab.LineStarted && Lab.Imbalance() < 0.1f, "All kept, and the salt line was never touched"); Note("done");
        void Speak(string id) => Game.GetComponent<LabSchool>().Talk(Game.Classmates.Find(n => n.Def.ID == id));
    }
}
