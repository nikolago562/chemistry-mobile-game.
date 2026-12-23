using System;

namespace ChemistryGame
{
    /// <summary>
    /// The product bench's other things: colour paper, soap, the foam fountain, chalk, dyed cloth and copper charms. Each is a few parts in any order, one last move,
    /// then a use and a sale. Ingredients come as sets from around the school, and one is spent only when the thing is made.
    /// Chemistry: cabbage anthocyanins change colour with pH; oil + NaOH → soap + glycerol; 2 H2O2 → 2 H2O + O2 on yeast's catalase;
    /// CaCl2 + Na2CO3 → CaCO3 + 2 NaCl; alum holds madder red and marigold yellow on the cloth; Fe + CuSO4 → FeSO4 + Cu. Real soap cures for weeks; here it is <see cref="SoapSeconds"/> of lab time.
    /// </summary>
    [Serializable]
    public sealed class SaltMakes
    {
        public enum Kind { Bomb, Paper, Soap, Foam, Chalk, Dye, Charm }
        public enum Step { None, Part, Finish, Dry, Use, Sell }
        public const int Kinds = 7, MaxSets = 4, SoapPrice = 6, ChalkPrice = 4, JarsPrice = 8, FoamFirst = 15, FoamAgain = 5;
        public const float SoapSeconds = 90;
        /// <summary>What goes in before the last move. Goggles stay on once they are on.</summary>
        private static readonly string[][] Recipes = { new string[0], new[] { "cabbage", "hot" }, new[] { "goggles", "oil", "lye" }, new[] { "goggles", "bar", "peroxide" }, new[] { "goggles", "calcium", "washsoda", "colour" }, new[] { "alum", "hot", "colour" }, new[] { "goggles", "vitriol", "colour" } };
        private static readonly int[] Batch = { 0, 4, 3, 0, 3, 3, 3 }, Prices = { 0, 4, 8, 0, 4, 10, 8 }, SetPrices = { 0, 0, SoapPrice, 0, ChalkPrice, 8, 6 };
        /// <summary>Madder, marigold, and both together. For a charm the "colour" is its shape instead.</summary>
        public static readonly UnityEngine.Color32[] Dyes = { new UnityEngine.Color32(198, 76, 66, 255), new UnityEngine.Color32(238, 190, 66, 255), new UnityEngine.Color32(228, 128, 58, 255) };

        /// <summary>The thing the bench is set to.</summary>
        public int kind;
        public bool goggles;
        /// <summary>By kind: the parts in the glass (a bit each), colour chosen + 1, things on the plate and their colour, sets of ingredients, and what has been done.</summary>
        public int[] bowl = new int[Kinds], colour = new int[Kinds], pieces = new int[Kinds], look = new int[Kinds], sets = new int[Kinds], used = new int[Kinds], sold = new int[Kinds];
        /// <summary>The colour of the drawing on the blackboard.</summary>
        public int drawn = -1;
        /// <summary>Lab seconds until the soap is hard.</summary>
        public float drying;
        /// <summary>Lab days of the last visit to the crates and the greenhouse, and whether the free-mixing jars were handed over.</summary>
        public int crateDay, cabbageDay;
        public bool jars;
        /// <summary>Recipes that friends give away.</summary>
        public bool dye, charm;
        /// <summary>What the save calls the coat the player dyed.</summary>
        public const string Coat = "coat_dye";
        /// <summary>The player's coat (its dye + 1), and the charms in the lab's window (shape + 1).</summary>
        public int coat;
        public int[] charms = new int[3];

        /// <summary>A save from before a thing was added has shorter lists.</summary>
        public void Settle()
        {
            Array.Resize(ref bowl, Kinds); Array.Resize(ref colour, Kinds); Array.Resize(ref pieces, Kinds); Array.Resize(ref look, Kinds);
            Array.Resize(ref sets, Kinds); Array.Resize(ref used, Kinds); Array.Resize(ref sold, Kinds);
        }
        public bool Known(Kind k) => k == Kind.Dye ? dye : k != Kind.Charm || charm;
        /// <summary>A friend tells how it is made and gives the first set.</summary>
        public void Teach(Kind k) { if (Known(k)) return; if (k == Kind.Dye) dye = true; else charm = true; Gain(k, 1); }
        public static bool Goggles(Kind k) => Array.IndexOf(Recipes[(int)k], "goggles") >= 0;

        public Kind Now => (Kind)kind;
        public static string[] Parts(Kind k) => Recipes[(int)k];
        public bool Has(Kind k, string part) => part == "goggles" ? goggles : part == "colour" ? colour[(int)k] > 0 : (bowl[(int)k] & 1 << Array.IndexOf(Recipes[(int)k], part)) != 0;
        public string Missing(Kind k) { foreach (string part in Recipes[(int)k]) if (!Has(k, part)) return part; return null; }
        /// <summary>One has been made, used and sold, so the teacher leaves it to the player.</summary>
        public bool Taught(Kind k) => k == Kind.Foam ? used[(int)k] > 0 : sold[(int)k] > 0;
        public bool Hard => drying <= 0;
        public bool Bar => pieces[(int)Kind.Soap] > 0 && Hard;
        public bool CanMake(Kind k) => k == Kind.Bomb || sets[(int)k] > 0 && (k != Kind.Foam || Has(k, "bar") || Bar);

        public Step Next(Kind k)
        {
            int i = (int)k;
            if (k == Kind.Bomb) return Step.None;
            if (pieces[i] > 0) return k == Kind.Soap && !Hard ? Step.Dry : used[i] < (k == Kind.Paper ? 2 : 1) && sold[i] == 0 ? Step.Use : Step.Sell;
            return !CanMake(k) ? Step.None : Missing(k) != null ? Step.Part : Step.Finish;
        }

        public bool Add(Kind k, string part)
        {
            int i = (int)k;
            if (pieces[i] > 0 || !CanMake(k) || Has(k, part) || Array.IndexOf(Recipes[i], part) < 0) return false;
            if (part == "goggles") return goggles = true;
            if (Goggles(k) && !goggles) return false;
            if (part == "bar") pieces[(int)Kind.Soap]--;
            bowl[i] |= 1 << Array.IndexOf(Recipes[i], part);
            return true;
        }
        public bool Paint(Kind k, int c) { int i = (int)k; if (k == Kind.Paper || pieces[i] > 0 || bowl[i] == 0 || colour[i] == c + 1) return false; colour[i] = c + 1; return true; }

        /// <summary>The last move: the paper goes in, the mould is filled, the yeast starts the fountain. Returns the coins a watched fountain earns.</summary>
        public bool Finish(Kind k, out int coins)
        {
            int i = (int)k; coins = 0;
            if (Next(k) != Step.Finish) return false;
            sets[i]--; look[i] = colour[i] - 1; bowl[i] = colour[i] = 0; pieces[i] = Batch[i];
            if (k == Kind.Soap) drying = SoapSeconds;
            if (k == Kind.Foam) coins = used[i]++ == 0 ? FoamFirst : FoamAgain;
            return true;
        }
        public bool Use(Kind k) { int i = (int)k; if (pieces[i] == 0 || k == Kind.Soap && !Hard) return false; pieces[i]--; if (k == Kind.Dye) coat = look[i] + 1; if (k == Kind.Charm) charms[used[i] % charms.Length] = look[i] + 1; used[i]++; return true; }
        /// <summary>Like the bomb, it sells once one has been tried.</summary>
        public bool CanSell(Kind k) => pieces[(int)k] > 0 && used[(int)k] > 0 && (k != Kind.Soap || Hard);
        public static int Price(Kind k) => Prices[(int)k];
        public int Sell(Kind k) { if (!CanSell(k)) return 0; pieces[(int)k]--; sold[(int)k]++; return Price(k); }

        public void Pass(float dt) { if (drying > 0) drying = Math.Max(0, drying - dt); }

        // ------------------------------------------------------------ ingredients

        private void Gain(Kind k, int count) => sets[(int)k] = Math.Min(MaxSets, sets[(int)k] + count);
        /// <summary>The greenhouse's cabbage and the storeroom's crates, once a lab day each.</summary>
        public bool Cabbage(SaltLab lab) { if (cabbageDay == lab.day) return false; cabbageDay = lab.day; Gain(Kind.Paper, 2); return true; }
        public bool Crate(SaltLab lab) { if (crateDay == lab.day) return false; crateDay = lab.day; Gain(Kind.Foam, 1); return true; }
        public static int SetPrice(Kind k) => SetPrices[(int)k];
        public bool Buy(Kind k, ref int coins)
        {
            int price = SetPrice(k);
            if (price == 0 || !Known(k) || coins < price || sets[(int)k] >= MaxSets) return false;
            coins -= price; Gain(k, 1); return true;
        }

        // ------------------------------------------------------------ what is worth making

        /// <summary>The first new thing that can be moved on, and where to go for it: the bench when it can be made, else its ingredients. None when all are known or only time helps.</summary>
        public (SaltLead.Spot at, Kind kind) Lead(SaltLab lab, int coins)
        {
            for (int i = 1; i < Kinds; i++)
            {
                var k = (Kind)i;
                if (Taught(k) || !Known(k)) continue;
                if (k == Kind.Foam && !Has(k, "bar") && !Bar) { k = Kind.Soap; if (pieces[(int)k] > 0) continue; } // the fountain needs a bar
                var next = Next(k);
                if (next == Step.Dry) continue;
                if (next != Step.None) return (SaltLead.Spot.Product, k);
                if (k == Kind.Paper && cabbageDay != lab.day) return (SaltLead.Spot.Flowers, k);
                if (k == Kind.Foam && crateDay != lab.day) return (SaltLead.Spot.Crates, k);
                if (SetPrice(k) > 0 && coins >= SetPrice(k)) return (SaltLead.Spot.Ketevan, k);
                if (SetPrice(k) == 0) continue; // tomorrow
                break;
            }
            return default;
        }

        /// <summary>Where to go for something asked for: the bench, or its missing ingredients. None when only time or coins help.</summary>
        public SaltLead.Spot Source(SaltLab lab, int coins, Kind k) => pieces[(int)k] > 0 ? SaltLead.Spot.None : CanMake(k) ? SaltLead.Spot.Product
            : k == Kind.Paper ? cabbageDay != lab.day ? SaltLead.Spot.Flowers : SaltLead.Spot.None
            : Known(k) && SetPrice(k) > 0 && coins >= SetPrice(k) ? SaltLead.Spot.Ketevan : SaltLead.Spot.None;
    }
}
