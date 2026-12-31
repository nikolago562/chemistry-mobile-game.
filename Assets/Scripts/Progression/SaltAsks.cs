using System;
using System.Collections.Generic;
using System.Linq;

namespace ChemistryGame
{
    /// <summary>
    /// Small requests (HANDOFF, Phase 4.4): three a day and one bigger one a week, only for things the player has made before. What was
    /// begun stays until it is finished, and a day without playing costs nothing.
    /// </summary>
    [Serializable]
    public sealed class SaltAsks
    {
        [Serializable]
        public sealed class Ask
        {
            public string who = "", item = "";
            public int count, given, pay;
            public bool done;
            public bool Open => who != "" && !done;
        }
        public const int Daily = 3, Weekly = 3;
        /// <summary>A new date brings new requests only after this many real seconds, so moving the phone's clock does not pay twice.</summary>
        public const int DaySeconds = 4 * 3600;
        private static readonly string[] People = { "nika", "ana", "giorgi", "ketevan", "luka", "mariam" };
        private static readonly (string id, int price)[] Items = { ("bomb", 4), ("jar", 10), ("paper", 4), ("soap", 8), ("chalk", 4), ("cloth", 10), ("charm", 8), ("flake", 6), ("stalactite", 14), ("egg", 30), ("star", 12), ("crystal", 10), ("gas", 8), ("loofah", 10) };

        /// <summary>The day's three, then the week's.</summary>
        public Ask[] list = Enumerable.Range(0, Daily + 1).Select(_ => new Ask()).ToArray();
        public string day = "", week = "";
        public double since;
        public int finished;
        /// <summary>The player has looked at the board.</summary>
        public bool seen;

        public static bool Open(SaltLab lab) => lab.school.visited && (lab.sold > 0 || Items.Any(i => (i.id == "jar" || Workshop.IsGood(i.id)) && Known(lab, i.id)));

        /// <param name="total">Real seconds counted so far.</param>
        public bool Refresh(SaltLab lab, double total, DateTime today)
        {
            string date = GameSaveManager.Iso(today), monday = GameSaveManager.Iso(GameSaveManager.WeekStart(today));
            if (!Open(lab) || date == day || day != "" && total - since < DaySeconds) return false;
            day = date; since = total;
            var random = new Random();
            var known = Items.Where(i => Known(lab, i.id)).ToList();
            if (!list[Weekly].Open && week != monday) { week = monday; list[Weekly] = New(known, true); }
            // The night's crystal is too long for a day.
            var short_ = known.Where(i => i.id != "egg").OrderBy(_ => random.Next()).ToList();
            for (int i = 0; i < Daily; i++) if (!list[i].Open || list[i].given == 0) list[i] = new Ask();
            for (int i = 0; i < Daily; i++) if (!list[i].Open) list[i] = New(new List<(string, int)> { short_[i % short_.Count] }, false);
            return true;

            Ask New(List<(string id, int price)> from, bool big)
            {
                var (id, price) = from[random.Next(from.Count)];
                var free = People.Where(p => !list.Any(a => a.Open && a.who == p)).ToArray();
                int count = big ? price >= 14 ? 2 : price >= 8 ? 3 : 5 : price >= 8 ? 1 : random.Next(1, 3);
                return new Ask { who = free[random.Next(free.Length)], item = id, count = count, pay = big ? count * price * 2 : count * price * 3 / 2 + 4 };
            }
        }

        public Ask Of(string who) => Array.Find(list, a => a.Open && a.who == who);
        public bool CanGive(SaltLab lab, string who) => Of(who) is Ask ask && Stock(lab, ask.item) > 0;
        /// <summary>Hands over what there is; the rest can follow later. Returns the coins, once it is complete.</summary>
        public int Give(SaltLab lab, string who)
        {
            var ask = Of(who);
            int n = ask == null ? 0 : Math.Min(Stock(lab, ask.item), ask.count - ask.given);
            if (n == 0) return 0;
            Remove(lab, ask.item, n); ask.given += n;
            ask.done = ask.given >= ask.count; if (ask.done) { finished++; lab.friends.Add(who, SaltFriends.Liked); }
            return ask.done ? ask.pay : 0;
        }

        // ------------------------------------------------------------ things people ask for

        public static int Make(string id) => id == "paper" ? 1 : id == "soap" ? 2 : id == "chalk" ? 4 : id == "cloth" ? 5 : id == "charm" ? 6 : 0;
        private static int Grown(string id) => id == "flake" ? 0 : id == "stalactite" ? 1 : id == "egg" ? 2 : id == "alum" ? 3 : id == "vitriol" ? 4 : -1;
        internal static bool Known(SaltLab lab, string id) => Workshop.IsGood(id) ? lab.workshop.Knows(id) : id == "bomb" ? lab.products.sold > 0 : id == "jar" ? lab.sold > 0 || !lab.LineStarted && (lab.workshop.found & Workshop.CleanSalt) != 0
            : Grown(id) >= 0 ? lab.grow.taken[Grown(id)] > 0 : lab.makes.Taught((SaltMakes.Kind)Make(id));
        /// <summary>The bench or shelf where it is made.</summary>
        public static bool AtBench(string id) => id == "bomb" || Make(id) > 0;
        public static int Stock(SaltLab lab, string id) => Workshop.IsGood(id) ? lab.workshop.Spare(id) : id == "bomb" ? lab.products.gas > 0 ? lab.products.pieces : 0 : id == "jar" ? lab.SaltJars
            : Grown(id) >= 0 ? lab.grow.stock[Grown(id)] : id == "soap" && !lab.makes.Hard ? 0 : lab.makes.pieces[Make(id)];
        internal static void Remove(SaltLab lab, string id, int n)
        {
            if (Workshop.IsGood(id)) lab.workshop.Give(id, n); else if (id == "bomb") lab.products.pieces -= n; else if (id == "jar") lab.TakeJars(n);
            else if (Grown(id) >= 0) lab.grow.stock[Grown(id)] -= n; else lab.makes.pieces[Make(id)] -= n;
        }
        public static string Name(string id) => id switch
        {
            "bomb" => "შუშხუნა", "jar" => "მარილის ქილა", "paper" => "ფერმცვლელი ქაღალდი", "soap" => "საპონი", "chalk" => "ფერადი ცარცი", "cloth" => "შეღებილი ქსოვილი", "charm" => "სპილენძის სამკაული",
            "flake" => "მარილის ფიფქი", "stalactite" => "სტალაქტიტი", "alum" => "შაბის კრისტალი", "vitriol" => "ლურჯი კრისტალი",
            "star" => "თაბაშირის ვარსკვლავი", "crystal" => "ძაფზე გაზრდილი კრისტალი", "gas" => "გაზის ქილა", "loofah" => "ლუფა", _ => "კრისტალის კვერცხი",
        };
    }
}
