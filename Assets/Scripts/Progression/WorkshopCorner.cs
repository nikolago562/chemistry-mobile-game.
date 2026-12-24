using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// Chapter 6.5: three small things for one corner of the courtyard, each made of what the workshop casts or grows, in any order. Water in
    /// the mended bowl brings three kittens, and one of them may move into the player's room.
    /// </summary>
    public sealed partial class Workshop
    {
        public const int Bowl = 0, Canopy = 1, Cushion = 2, Corners = 3, Kittens = 3;

        /// <summary>What was made for the corner, as bits.</summary>
        public int corner;
        /// <summary>The player has looked at the corner.</summary>
        public bool cornerSeen;
        /// <summary>The kitten that lives with the player (1 to <see cref="Kittens"/>), or 0, and whether it is out with them.</summary>
        public int pet;
        public bool petOut;
        /// <summary>The lab day of its last find.</summary>
        public int petDay = -1;

        public bool CornerOpen => planter == Works;
        public bool Mended(int thing) => (corner & 1 << thing) != 0;
        /// <summary>Rubber lets no water through, two holders carry the canopy's poles, and loofah is springy.</summary>
        public static int CornerNeeds(int thing) => thing == Bowl ? 1 : 2;
        public int CornerHas(int thing) => thing == Bowl ? rubber : thing == Canopy ? holders : loofah;
        public bool CanMend(int thing) => CornerOpen && !Mended(thing) && CornerHas(thing) >= CornerNeeds(thing);
        public bool Mend(int thing)
        {
            if (!CanMend(thing)) return false;
            int n = CornerNeeds(thing); if (thing == Bowl) rubber -= n; else if (thing == Canopy) holders -= n; else loofah -= n;
            corner |= 1 << thing; return true;
        }
        /// <summary>Suggested once, after the first harvest gave something to bring.</summary>
        public bool CornerCalls => CornerOpen && harvests > 0 && !cornerSeen && corner == 0;
        /// <summary>Something for the corner is in hand. The first rubber is left for the switch.</summary>
        public bool CornerReady => CanMend(Canopy) || CanMend(Cushion) || CanMend(Bowl) && (switches > 0 || rubber > CornerNeeds(Bowl));

        public bool Adopt(int kitten) { if (pet != 0 || !Mended(Bowl) || kitten < 1 || kitten > Kittens) return false; pet = kitten; return petOut = true; }
        /// <summary>Once a day in the corner the player's kitten finds a piece of whichever material is scarcer. Returns it, or 0.</summary>
        public int PetFind(int day)
        {
            if (pet == 0 || !petOut || petDay == day) return 0;
            petDay = day; if (loofah <= rubber) { loofah++; return Loofah; }
            rubber++; return Rubber;
        }

        private void SettleCorner() { corner &= (1 << Corners) - 1; pet = Mathf.Clamp(pet, 0, Kittens); petOut &= pet != 0; }
    }
}
