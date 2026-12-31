using System.Collections.Generic;
using ChemistryGame;
using UnityEngine;
using Aim = ChemistryGame.Workshop.Aim;
using Hint = ChemistryGame.Workshop.Hint;
using Way = ChemistryGame.SaltLead.Spot;

/// <summary>Docs/GAME.md, Phase 8.1: one guide. A new player is never led to the salt line or the product table; whoever began the line keeps its guide.</summary>
public static partial class ConnectedLabChecks
{
    private static void GuideRules()
    {
        // Every place the guide may name to a player who has not begun the salt line.
        var allowed = new HashSet<Way> { Way.Workshop, Way.Planter, Way.Soil, Way.Stage, Way.Corner, Way.Lights, Way.Beds, Way.Gate, Way.Nika, Way.Ana, Way.Giorgi, Way.Ketevan, Way.Luka, Way.Mariam, Way.Elene, Way.Lasha, Way.Notices, Way.Paint, Way.Bubbles, Way.Slate, Way.Home, Way.Sofa };
        var rooms = new[] { null, Bedroom.Area, "hallway", "classroom", "storage", "greenhouse", SchoolAreas.Courtyard, SaltRooms.Upstairs, "exhibition" };
        var random = new System.Random(8); var named = new HashSet<Way>(); int states = 0;
        for (int i = 0; i < 4000; i++)
        {
            // Any mix of progress, with money and goods from the product table that used to wake the old guide.
            var lab = new SaltLab { jar = random.Next(200), day = random.Next(1, 5), dayTime = random.Next(2) * SaltLab.DaySeconds }; lab.products.sold = random.Next(3); lab.school.visited = random.Next(2) > 0;
            lab.school.lightsDay = random.Next(5); lab.school.garden.wet = random.Next(2); lab.school.garden.day = random.Next(5); if (random.Next(4) == 0) lab.friends.Add(SaltFriends.Ids[random.Next(SaltFriends.Ids.Length)], 2);
            var shop = lab.workshop = new Workshop { rooms = random.Next(1, 4), been = random.Next(8), walked = random.Next(4), taken = random.Next(4), found = random.Next(256), built = random.Next(2) > 0, notes = random.Next(4), planter = random.Next(Workshop.Works + 1), shared = random.Next(2) > 0,
                plan = (Aim)random.Next(7), loofah = random.Next(3), rubber = random.Next(3), holders = random.Next(3), jars = random.Next(3), sown = random.Next(3), harvests = random.Next(3), invited = random.Next(2) > 0, cornerSeen = random.Next(2) > 0, kit = random.Next(4) == 0 };
            shop.wick.what = Workshop.Microfibre; shop.Settle(); if (random.Next(2) > 0) shop.Choose(Workshop.Kind.Dish);
            Ensure(!lab.LineStarted, "A new player");
            foreach (string room in rooms) foreach (bool inside in new[] { true, false })
            {
                var (at, text) = SaltLead.Next(lab, random.Next(400), random.Next(3), inside, room); named.Add(at); states++;
                Ensure(allowed.Contains(at) && !string.IsNullOrEmpty(text), "Led to " + at + " (" + text + ") from " + room + ": " + JsonUtility.ToJson(lab));
            }
        }
        foreach (var way in new[] { Way.Workshop, Way.Planter, Way.Soil, Way.Corner, Way.Lights, Way.Gate, Way.Beds }) Ensure(named.Contains(way), way + " was never named in " + states + " states");

        // The breaks wait for the workshop: with a step to do, the way is down; with nothing to do, the school offers something.
        var idle = new SaltLab(); idle.school.visited = true; idle.workshop = new Workshop { rooms = 4, been = 15, walked = 3, shared = true, hubSeal = Workshop.Springy, taken = 3, found = 127, built = true, notes = 1, planter = Workshop.Works, sown = 2, harvests = 1, crop = Workshop.Loofah, split = true, known = Workshop.Soils, racked = Workshop.Soils, dug = Workshop.Soils, invited = true, cornerSeen = true, corner = 7 };
        idle.workshop.Settle(); idle.workshop.Choose(Workshop.Kind.Dish); idle.workshop.noticed = 1; idle.workshop.notes = 1;
        Ensure(SaltLead.Next(idle, 0, 0, true).at == Way.Bubbles, "The loofah opened a room upstairs"); idle.rooms.used = new[] { 1, 1, 1 };
        Ensure(idle.workshop.Next == Hint.None && SaltLead.Next(idle, 0, 0, true).at == Way.Lights && SaltLead.Next(idle, 0, 0, false, "hallway").at == Way.Lights, "Nothing to do below: " + idle.workshop.Next + ", " + SaltLead.Next(idle, 0, 0, true).at);
        idle.workshop.shared = false; Ensure(idle.workshop.Next != Hint.None && SaltLead.Next(idle, 0, 0, true).at == Way.Workshop && SaltLead.Next(idle, 0, 0, false, "hallway").at == Way.Workshop, "The hub calls, also from school");
        idle.workshop.shared = true; idle.school.lightsDay = idle.day; idle.school.garden.wet = 1; idle.school.garden.day = idle.day; Ensure(SaltLead.Next(idle, 0, 0, false, "hallway").at == Way.Workshop, "Breaks taken, and home");

        // An older game with the line begun, in any of its three signs, keeps the old guide.
        foreach (var older in new[] { new SaltLab { portions = 1 }, new SaltLab { paper = true }, new SaltLab { sawCrystals = true, planPinned = true } }) Ensure(older.LineStarted && SaltLead.Next(older, 0, 0, true).at is Way.Filter or Way.Crystals or Way.Board, "The line's guide stays: " + SaltLead.Next(older, 0, 0, true).at);
    }
}
