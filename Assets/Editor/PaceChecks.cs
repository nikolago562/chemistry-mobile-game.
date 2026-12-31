using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Idea = ChemistryGame.SaltLab.Idea;
using Way = ChemistryGame.SaltLead.Spot;

/// <summary>
/// HANDOFF Phase 4.7: how the days feel when a player only does what glows. The rules are the game's; the seconds a person needs
/// (<see cref="Hands"/>, the walk, the first look) are guesses, so this compares prices and orders. Only a watched player gives real times.
/// </summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check pacing")]
    public static void RunPace()
    {
        trace = new System.Text.StringBuilder(); string outcome = "PASS";
        ConnectedLab.StartInLab = true; // the salt line's guide, which older games keep
        try { Start("pacing"); foreach (var first in new[] { Idea.Tube, Idea.Fan }) Week(first); } catch (System.Exception e) { outcome = "FAIL: " + e.Message; } finally { ConnectedLab.StartInLab = false; }
        File.WriteAllText("Logs/rework-trace-pace.txt", trace + outcome);
    }

    /// <summary>Seconds of handling in one visit, once it is known.</summary>
    private static float Hands(Way at, SaltLab lab) => at switch
    {
        Way.Product => 35, Way.Filter => lab.tube ? 12 : 30, Way.Crystals => 15, Way.Board or Way.Rooms => 12, Way.Shelf or Way.Packer or Way.Notices => 8, Way.Lamp => 45,
        Way.Ink or Way.Inks => 40, Way.Room0 or Way.Room1 => 15, Way.Sofa => 6, Way.Grow => 12, Way.Lights => 30, Way.Gate => 30, Way.Barrel => 25, Way.Paint or Way.Slate => 50, Way.Bubbles => 25,
        Way.Banners or Way.Flags or Way.Wall or Way.Flowers or Way.Crates or Way.Beds => 5, _ => 15, // the rest is talking
    };

    private static void Week(Idea first)
    {
        var lab = new SaltLab(); int coins = 0, rooms = 0, given = 0; bool inside = true; string room = null; var last = Way.None; var known = new HashSet<Way>();
        var income = new Dictionary<string, int>(); var clock = new System.DateTime(2026, 9, 7, 16, 0, 0); float played = 0, idle = 0;
        var shop = PersonalLab.Catalog.Where(c => LabHome.Decor.Contains(c.ID)).Select(c => c.Price).Concat(CozyLabArt.Styles("floor").Concat(CozyLabArt.Styles("wall")).Select(s => s.Price)).Where(p => p > 0).OrderBy(p => p).ToList();
        // The first day half an hour, then a quarter of an hour in the afternoon and in the evening for a week.
        for (int session = 0; session < 14; session++)
        {
            float start = played, end = played + (session == 0 ? 1800 : 900), filler = 0, gap = 0, news = played; var path = new List<string>(); int from = lab.pace.things.Count, purse = coins, turns = 0;
            for (; played < end; turns++)
            {
                var (at, text) = SaltLead.Next(lab, coins, rooms, inside, room); bool same = at == last; last = at;
                float cost = same ? 2 : SaltLead.AtSchool(at) == inside ? 12 : SaltLead.AtSchool(at) && SaltLead.Area(at) != room ? 8 : 4;
                cost += Hands(at, lab) + (known.Add(at) ? 20 : 0);
                inside = !SaltLead.AtSchool(at); room = inside ? null : SaltLead.Area(at); if (!inside) lab.school.visited = true;
                int had = coins; Do(at, text, lab, ref coins, ref rooms, ref given, first);
                if (coins > had) { string from_ = at.ToString(); income[from_] = income.GetValueOrDefault(from_) + coins - had; }
                path.Add(Clock((int)played) + " " + at + ": " + text); bool spare = text.StartsWith("სანამ მარილი");
                if (spare) filler += cost;
                for (float t = 0; t < cost; t += 0.1f) lab.Step(0.1f);
                played += cost; clock = clock.AddSeconds(cost); lab.dayTime = Mathf.Min(lab.dayTime + cost, SaltLab.DaySeconds);
                lab.grow.Pass(cost); lab.grow.total += cost; lab.asks.Refresh(lab, lab.grow.total, clock);
                if (lab.pace.Look(lab, rooms, played)) { gap = Mathf.Max(gap, played - news); news = played; }
            }
            while (lab.homeSeen && shop.Count > 0 && coins >= shop[0]) { coins -= shop[0]; shop.RemoveAt(0); }
            gap = Mathf.Max(gap, played - news); idle = Mathf.Max(idle, filler);
            if (session == 0) Note("  the start: " + string.Join(" | ", path.Take(24)));
            string what = string.Join(", ", lab.pace.things.Skip(from).Select((id, i) => id + " " + Clock(lab.pace.at[from + i] - (int)start)));
            Note(first + " session " + (session + 1) + ": " + turns + " visits, coins " + purse + " -> " + coins + ", still for sale " + shop.Count + ", spare bombs " + Clock((int)filler) + ", longest without news " + Clock((int)gap) + ", new " + (lab.pace.things.Count - from) + ": " + what);
            Note("  income: " + string.Join(", ", income.OrderByDescending(p => p.Value).Select(p => p.Key + " " + p.Value))); income.Clear();
            // The first session has news about every five minutes; for the first days coins are worth something.
            if (session == 0) Ensure(gap < 330 && lab.pace.things.Count >= 18, first + ": something new about every five minutes at first: " + Clock((int)gap) + ", " + lab.pace.things.Count + " things");
            if (session == 2) Ensure(lab.pace.things.Count >= 40, first + ": the first three sessions bring news: " + lab.pace.things.Count);
            if (session < 7) Ensure(coins < 400, first + " session " + (session + 1) + ": coins find a use: " + coins);
            // Home again tomorrow afternoon, or later the same day.
            bool evening = session % 2 == 0; float away = evening ? 4.5f * 3600 : 19 * 3600;
            clock = clock.AddSeconds(away); lab.Away(away); lab.grow.Pass(away); lab.grow.total += away; lab.asks.Refresh(lab, lab.grow.total, clock);
        }
    }
    private static string Clock(int seconds) => seconds / 60 + ":" + (seconds % 60).ToString("00");
}
