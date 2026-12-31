using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Glass = ChemistryGame.SaltGrow.Kind;

/// <summary>Phase 4.4: absences of ten minutes, four hours and three days and a clock turned back lose nothing and pay nothing twice.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check reasons to return")]
    public static void RunReturn() => Run(folder => Record("return", ReturnRoute(folder), folder));

    private const int Minute = 60, Hour = 3600, Day = 86400;

    private static SaltLab Running(bool packer)
    {
        var lab = new SaltLab { sawCrystals = true, paper = true, tube = true, tubeBuilt = true, planPinned = true, tankPinned = true, sold = 1 }; lab.products.sold = 1; lab.school.visited = true; lab.wing.packer = packer;
        Ensure(lab.PlaceDish(lab.narrow, 0) && lab.PlaceTank() && lab.FillTank(), "The line is set up"); return lab;
    }

    private static void ReturnRules()
    {
        var old = JsonUtility.FromJson<SaltLab>("{\"version\":1,\"sold\":27}"); Ensure(old.grow.left.Length == SaltGrow.Kinds && old.asks.list.Length == 4 && old.grow.Look(1000) == 0, "An older save starts now, not in 1970");

        // The salt line, for each absence, against staying.
        foreach (int absence in new[] { 10 * Minute, 4 * Hour, 3 * Day }) foreach (bool packer in new[] { false, true })
        {
            var lab = Running(packer); lab.makes.pieces[2] = 3; lab.makes.drying = 90; lab.battery.Put(0, false, Metal.Zinc); lab.battery.Put(0, true, Metal.Copper); lab.WaterCup(0); lab.battery.cups[0].mix.salt = 9; lab.supplied.salt += 9; lab.battery.closed = true;
            lab.school.ink.strip = new InkStrip { left = 0, right = 1, wet = true }; string waits = JsonUtility.ToJson(lab.battery) + JsonUtility.ToJson(lab.school.ink.strip);
            var stayed = JsonUtility.FromJson<SaltLab>(JsonUtility.ToJson(lab)); for (float t = 0; t < Mathf.Min(absence, Hour); t += 0.1f) stayed.Step(0.1f);
            var watch = System.Diagnostics.Stopwatch.StartNew(); lab.Away(absence); long ms = watch.ElapsedMilliseconds;
            float Made(SaltLab l) => l.jar + l.packed + (l.narrow.Ready ? l.narrow.mix.salt : 0);
            Ensure(Near(Made(lab), Made(stayed), 1) && lab.Imbalance() < 0.1f, absence + " s away makes what staying makes: " + Made(lab) + " / " + Made(stayed) + ", books " + lab.Imbalance());
            Ensure(lab.NightNews && lab.away && lab.nightSalt == Mathf.RoundToInt(Made(lab)) && lab.makes.Hard, "The lab says so, and the soap is hard"); Ensure(waits == JsonUtility.ToJson(lab.battery) + JsonUtility.ToJson(lab.school.ink.strip), "Nothing wears out");
            Ensure(packer ? lab.wing.boxed <= SaltWing.BoxJars : Made(lab) < SaltLab.TankPortions * SaltLab.Portion.salt + 0.1f, "No more than fits"); Note("away " + absence + " s, packer " + packer + ": " + lab.nightSalt + " g, boxed " + lab.wing.boxed + ", " + ms + " ms");
            float before = Made(lab); lab.Away(absence); if (!packer) Ensure(Near(before, Made(lab)), "A second absence adds nothing without a new filling");
        }

        // The glasses.
        var home = Running(false); home.jar = 100; home.supplied.salt += 100; var grow = home.grow; long now = 1_800_000_000; grow.Look(now);
        Ensure(!grow.Start(home, Glass.Egg) && grow.Start(home, Glass.Flake) && !grow.Start(home, Glass.Flake) && home.jar == 90, "One at a time, and salt is spent once");
        grow.Look(now += 100); Ensure(grow.left[0] == 200, "It counts"); grow.Look(now -= Day); Ensure(grow.left[0] == 200 && grow.growing[0], "The clock turned back takes nothing"); grow.Look(now += 200); Ensure(grow.Ready(Glass.Flake), "And it goes on from there");
        grow.Look(now += 3 * Day); Ensure(grow.Ready(Glass.Flake) && grow.Take(Glass.Flake) && !grow.Take(Glass.Flake) && grow.stock[0] == 1 && grow.Sell(Glass.Flake) == 6 && grow.Sell(Glass.Flake) == 0, "It waits, and is taken and sold once");
        grow.Start(home, Glass.Stalactite); grow.Look(now += 10 * Minute); Ensure(!grow.Ready(Glass.Stalactite), "Ten minutes are not enough"); grow.Look(now += 4 * Hour); Ensure(grow.Take(Glass.Stalactite), "Four hours are"); Ensure(grow.Start(home, Glass.Egg) && home.Imbalance() < 0.1f, "Then the egg");

        // The alert.
        int noon = 12 * Hour; long today = 20_000L * Day; grow.left[2] = 2 * Hour; Ensure(grow.Ring(today + noon, 0) == 0, "Silent until asked for"); grow.alert = SaltGrow.Alert.Yes;
        Ensure(grow.Ring(today + noon, 0) == today + 14 * Hour, "When it is ready"); Ensure(grow.Ring(today + 20 * Hour, 0) == today + Day + 9 * Hour, "Not at night"); Ensure(grow.Ring(today + noon, 8 * Hour) == today + Day + Hour, "Night is the player's own");
        grow.alertAt = today + 11 * Hour; grow.Back(today + noon); Ensure(grow.rung > 0 && grow.Ring(today + noon, 0) == today + Day + 11 * Hour, "One a day"); grow.alertAt = today + 15 * Hour; long rang = grow.rung; grow.Back(today + noon); Ensure(grow.rung == rang, "One that never rang does not count");

        // The requests.
        for (int round = 0; round < 40; round++)
        {
            var lab = Running(false); var asks = lab.asks; double total = 0; var date = new DateTime(2026, 12, 24); if (round % 2 == 1) { lab.makes.sold[2] = lab.makes.sold[4] = lab.makes.used[1] = lab.makes.sold[1] = 1; lab.grow.taken = new[] { 1, 1, 1, 0, 0 }; }
            Ensure(asks.Refresh(lab, total, date) && asks.list.All(a => a.Open) && asks.list.Select(a => a.who).Distinct().Count() == 4, "Four people want something");
            Ensure(round % 2 == 1 || asks.list.All(a => a.item is "bomb" or "jar"), "Only what has been made before"); Ensure(asks.list.Take(3).All(a => a.item != "egg"), "The night's crystal is never asked for by today");
            void Fill() { lab.products.gas = 1; lab.products.pieces = 2; lab.jars = 6; for (int i = 1; i < 5; i++) lab.makes.pieces[i] = 3; lab.grow.stock = new[] { 2, 2, 2, 0, 0 }; }
            int coins = 0; var first = asks.list[0]; Fill(); while (first.Open) { Fill(); coins += asks.Give(lab, first.who); } Ensure(coins == first.pay && asks.Give(lab, first.who) == 0, "Paid once");
            string kept = JsonUtility.ToJson(asks); Ensure(!asks.Refresh(lab, total + 60, date.AddDays(-1)) && !asks.Refresh(lab, total + 120, date) && kept == JsonUtility.ToJson(asks), "The clock turned back and forward brings nothing twice");
            asks.list[1].given = 1; asks.list[1].count = 2; var begun = asks.list[1]; var week = asks.list[SaltAsks.Weekly]; Ensure(asks.Refresh(lab, total += 3 * Day, date = date.AddDays(3)) && asks.list[1] == begun && asks.list[SaltAsks.Weekly] == week && asks.list[0].Open, "Three days later: new ones, and what was begun stays");
            Ensure(asks.Refresh(lab, total += 9 * Day, date = date.AddDays(9)) && asks.list[SaltAsks.Weekly] == week, "The big one waits past its week"); week.done = true; Ensure(asks.Refresh(lab, total += 7 * Day, date = date.AddDays(7)) && asks.list[SaltAsks.Weekly].Open && asks.list.Select(a => a.who).Distinct().Count() == 4, "Then a new one comes");
        }
    }

    /// <summary>The app is closed, the clock moves, and the app is opened.</summary>
    private static void Return(long seconds) { Save.Commit(); SaltLabRoom.ClockShift += seconds; Relaunch(); }

    private static IEnumerable<float> ReturnRoute(string folder)
    {
        Start("reasons to return"); ReturnRules(); Note("rules hold");
        SaltLabRoom.ClockShift = (long)(DateTime.Today.AddHours(21) - DateTime.Now).TotalSeconds; GameSaveManager.TestDirectory = Path.Combine(folder, "return"); Relaunch(); yield return 1.5f; foreach (var wait in Until("the character card", () => Save.Data.profileCompleted || UnityEngine.Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Greeted(); yield return 0.5f;
        var set = Running(false); set.walked = set.fanPinned = set.fanBuilt = set.fan = true; set.portions = 3; set.pours = 1; set.products.tried = 1; set.products.saltedMade = 1; set.products.saltOffered = true; set.shelf = 1; set.jar = 29; set.supplied.salt += 29; set.known = 7; set.wide.spot = 1;
        for (int i = 1; i < SaltMakes.Kinds; i++) set.makes.used[i] = set.makes.sold[i] = 1; set.makes.jars = set.lampPinned = set.battery.worked = set.school.lampLit = true; Save.Data.saltLab = set; Return(0); yield return 1.6f;

        // The first crystal, by the teacher's hand.
        Ensure(Lead == SaltLead.Spot.Grow && Glows() > 0, "The new shelf glows: " + Lead + " " + Pointer.Instance.Text); foreach (var _ in Phone("return-room")) yield return 0.2f;
        var window = GrowShelf.Open(); yield return 0.5f; var page = window.GetComponent<GrowShelf.Page>(); Ensure(page.Words != "", "She explains"); foreach (var _ in Phone("return-start")) yield return 0.2f;
        page.Act(Glass.Flake).onClick.Invoke(); yield return 0.6f; Ensure(Lab.grow.growing[0] && Lab.jar == 19, "It grows"); foreach (var _ in Phone("return-growing")) yield return 0.2f;
        window.Close(); yield return 0.7f; foreach (var _ in Phone("return-alert")) yield return 0.2f; CardButton("კი, დამიძახე").onClick.Invoke(); yield return 0.5f; Ensure(Lab.grow.alert == SaltGrow.Alert.Yes, "She may call");

        // Ten minutes.
        Return(10 * Minute); yield return 1.8f; Ensure(Lab.grow.Ready(Glass.Flake) && Lab.NightNews && Lab.away, "Ten minutes: the snowflake is ready and the salt has dried"); Ensure(Lab.Imbalance() < 0.1f, "The books balance"); foreach (var _ in Phone("return-10min")) yield return 0.2f; int grams = Lab.nightSalt;
        Return(0); yield return 1.5f; Ensure(Lab.nightSalt == grams, "Opened again at once, nothing is made twice"); window = GrowShelf.Open(); yield return 0.5f; page = window.GetComponent<GrowShelf.Page>(); page.Act(Glass.Flake).onClick.Invoke(); yield return 0.4f; page.Act(Glass.Stalactite).onClick.Invoke(); yield return 0.5f; Ensure(Lab.grow.stock[0] == 1 && Lab.grow.growing[1], "Taken, and the next one started"); foreach (var _ in Phone("return-second")) yield return 0.2f; window.Close(); yield return 0.4f;

        // Four hours, and the egg for the night.
        Lab.jar += 10; Lab.supplied.salt += 10; Lab.FillTank(); Return(4 * Hour); yield return 1.8f; Ensure(Lab.grow.Ready(Glass.Stalactite), "Four hours: the stalactite"); window = GrowShelf.Open(); yield return 0.5f; page = window.GetComponent<GrowShelf.Page>(); page.Act(Glass.Stalactite).onClick.Invoke(); yield return 0.4f; page.Act(Glass.Egg).onClick.Invoke(); yield return 0.4f; Ensure(Lab.grow.growing[2], "The egg grows"); foreach (var _ in Phone("return-egg")) yield return 0.2f; window.Close(); yield return 0.3f;
        // A clock turned back a day.
        float left = Lab.grow.left[2]; string asked = JsonUtility.ToJson(Lab.asks); int coins = Save.Data.chemCoins; Return(-Day); yield return 1.8f; Ensure(Mathf.Abs(Lab.grow.left[2] - left) < 10 && Lab.grow.stock[0] == 1 && Lab.grow.stock[1] == 1 && Save.Data.chemCoins == coins, "The clock turned back takes and pays nothing: " + left + " / " + Lab.grow.left[2]); Ensure(asked == JsonUtility.ToJson(Lab.asks), "The clock turned back brings no new requests: " + asked + " / " + JsonUtility.ToJson(Lab.asks));
        // Three days.
        Return(3 * Day); yield return 1.8f; Ensure(Lab.grow.Ready(Glass.Egg) && Lab.Imbalance() < 0.1f && Lab.asks.list.All(a => a.who != ""), "Three days: the egg waits, with new requests"); foreach (var _ in Phone("return-3days")) yield return 0.2f; Lab.grow.Take(Glass.Egg);

        // The hall: the board, then something handed over.
        Lab.asks.list = new[] { new SaltAsks.Ask { who = "giorgi", item = "flake", count = 1, pay = 13 }, new SaltAsks.Ask { who = "luka", item = "soap", count = 1, pay = 16 }, new SaltAsks.Ask { who = "ketevan", item = "bomb", count = 2, given = 1, pay = 16 }, new SaltAsks.Ask { who = "nika", item = "egg", count = 2, pay = 120 } };
        LabSchool.GoOut(Game); yield return 1.8f; foreach (var _ in Phone("return-hall")) yield return 0.2f; AskBoard.Open(); yield return 0.6f; Ensure(Lab.asks.seen, "The board is read"); foreach (var _ in Phone("return-board")) yield return 0.2f; LabUI.CloseTop(); yield return 0.4f;
        Game.Areas.Move("exhibition"); yield return 1.6f; Ensure(Game.Classmates.Find(n => n.Def.ID == "luka").Wish != null, "Luka's wish is over the head"); foreach (var _ in Phone("return-wish")) yield return 0.2f;
        Game.Areas.Move("hallway"); yield return 1.4f; coins = Save.Data.chemCoins; var school = Game.GetComponent<LabSchool>(); var nika = Game.Classmates.Find(n => n.Def.ID == "nika"); school.Talk(nika); yield return 0.6f; foreach (var _ in Phone("return-give")) yield return 0.2f; foreach (var wait in Choose("აიღე")) yield return wait; yield return 0.6f; Ensure(Lab.asks.Of("nika").given == 1 && Lab.grow.stock[2] == 0 && Save.Data.chemCoins == coins, "One of two is handed over"); for (int i = 0; i < 6 && Game.Dialogue.IsOpen; i++) { Game.Dialogue.End(); yield return 0.4f; }
        Lab.grow.stock[2] = 1; school.Talk(nika); yield return 0.6f; foreach (var wait in Choose("აიღე (+120)")) yield return wait; yield return 0.6f; Ensure(Save.Data.chemCoins == coins + 120 && Lab.asks.Of("nika") == null, "Then it is paid"); Return(0); yield return 1.5f; Ensure(Save.Data.chemCoins == coins + 120 && Lab.asks.Of("nika") == null, "And stays paid once");
        JournalHub.Settings(); yield return 0.6f; foreach (var _ in Phone("return-settings")) yield return 0.2f; LabUI.CloseTop(); yield return 0.3f;
        SaltLabRoom.ClockShift = 0; Note("done");
    }
}
