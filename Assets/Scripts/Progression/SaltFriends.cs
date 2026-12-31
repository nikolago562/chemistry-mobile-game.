using System;
using System.Linq;

namespace ChemistryGame
{
    /// <summary>
    /// Friendship (HANDOFF, Phase 4.6): one gift a person a lab day and every finished request bring hearts, and hearts open three short
    /// moments each. A moment gives a recipe, a decoration, something to wear, or changes the school. Hearts are never lost.
    /// </summary>
    [Serializable]
    public sealed class SaltFriends
    {
        public const int Moments = 3, Liked = 2, Other = 1;
        public static readonly string[] Ids = { "nika", "ana", "giorgi", "ketevan", "luka", "mariam", "elene", "lasha" };
        /// <summary>Hearts each moment needs, in all.</summary>
        private static readonly int[] Need = { 2, 5, 9 };
        private static readonly string[] Gifts = { "charm", "cloth", "vitriol", "alum", "egg", "stalactite", "flake", "soap", "paper", "chalk", "bomb", "star", "gas", "crystal", "loofah" };
        /// <summary>By person: what they like best (for the four with a recipe, the easiest first), and what their moments give.</summary>
        private static readonly string[][] Likes = { new[] { "bomb", "charm", "gas" }, new[] { "paper", "cloth", "star" }, new[] { "soap", "charm", "gas" }, new[] { "bomb", "alum", "crystal" }, new[] { "flake", "vitriol", "egg", "crystal" }, new[] { "soap", "cloth", "loofah" }, new[] { "chalk", "paper", "cloth", "star" }, new[] { "soap", "stalactite", "loofah" } };
        private static readonly string[][] Rewards =
        {
            new[] { "decor:lava_lamp", "lit", "photo" }, new[] { "dye", "decor:lamp", "photo" }, new[] { "charm", "wear:goggles_gold", "photo" }, new[] { "alum", "decor:radio", "photo" },
            new[] { "vitriol", "decor:cradle", "photo" }, new[] { "decor:terrarium", "decor:ficus", "photo" }, new[] { "wear:hat_violet", "decor:poster_colours", "photo" }, new[] { "decor:aquarium", "wear:goggles_clear", "photo" },
        };
        private static readonly string[] Recipes = { "ana", "giorgi", "ketevan", "luka" };

        /// <summary>By person: hearts so far, moments seen, and the lab day of the last gift.</summary>
        public int[] hearts = new int[Ids.Length], seen = new int[Ids.Length], giftDay = new int[Ids.Length];

        private static int Of(string who) => Array.IndexOf(Ids, who);
        public void Add(string who, int count) { int i = Of(who); if (i >= 0) hearts[i] += count; }
        public int Seen(string who) => seen[Of(who)];
        public bool Ready(string who) { int i = Of(who); return seen[i] < Moments && hearts[i] >= Need[seen[i]]; }
        /// <summary>Hearts so far out of what the next moment needs, or null when all are seen.</summary>
        public string Progress(string who) { int i = Of(who); return seen[i] == Moments ? null : hearts[i] + "/" + Need[seen[i]]; }
        public static bool Loves(string who, string item) => Array.IndexOf(Likes[Of(who)], item) >= 0;

        /// <summary>What the player could give today, the best liked first.</summary>
        public string[] Choices(SaltLab lab, string who)
        {
            if (giftDay[Of(who)] == lab.day || seen[Of(who)] == Moments) return Array.Empty<string>();
            return Gifts.Where(g => SaltAsks.Stock(lab, g) > 0).OrderBy(g => Loves(who, g) ? 0 : 1).ToArray();
        }

        public bool Gift(SaltLab lab, string who, string item)
        {
            if (Array.IndexOf(Choices(lab, who), item) < 0) return false;
            SaltAsks.Remove(lab, item, 1); giftDay[Of(who)] = lab.day; Add(who, Loves(who, item) ? Liked : Other);
            return true;
        }

        /// <summary>The next moment has been heard: what it gives. Recipes and lights are in the save at once; the rest is the caller's to hand over.</summary>
        public string See(SaltLab lab, string who)
        {
            if (!Ready(who)) return null;
            string reward = Rewards[Of(who)][seen[Of(who)]++];
            if (reward == "dye") lab.makes.Teach(SaltMakes.Kind.Dye); else if (reward == "charm") lab.makes.Teach(SaltMakes.Kind.Charm);
            else if (reward == "alum") lab.grow.alum = true; else if (reward == "vitriol") lab.grow.vitriol = true; else if (reward == "lit") lab.rooms.lit = true;
            // Without the growing shelf a recipe for it is no gift by itself; it waits there in case the player begins the line.
            return lab.LineStarted ? reward : reward == "alum" ? "decor:plasma" : reward == "vitriol" ? "decor:poster_table" : reward;
        }

        /// <summary>Whom to think of today, and the thing they would like: first those with an untold recipe, then once a lab day whoever is nearest to their next story.</summary>
        public (string who, string item) Want(SaltLab lab)
        {
            foreach (string who in Recipes)
            {
                string item = Likes[Of(who)][0];
                if (seen[Of(who)] == 0 && !Ready(who) && giftDay[Of(who)] != lab.day && SaltAsks.Known(lab, item)) return (who, item);
            }
            if (Array.IndexOf(giftDay, lab.day) >= 0) return default;
            foreach (string who in Ids.Where(w => seen[Of(w)] < Moments && !Ready(w)).OrderBy(w => Need[seen[Of(w)]] - hearts[Of(w)]))
            {
                // Something at hand, else something the bench or the shelf makes soon.
                string item = Likes[Of(who)].Where(g => SaltAsks.Stock(lab, g) > 0 || SaltAsks.Known(lab, g) && (g == "flake" || SaltAsks.AtBench(g))).OrderBy(g => SaltAsks.Stock(lab, g) > 0 ? 0 : 1).FirstOrDefault();
                if (item != null) return (who, item);
            }
            return default;
        }
    }
}
