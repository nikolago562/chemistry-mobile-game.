using System;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// The product bench's rules: a fizzing bath bomb. Baking soda and dry citric acid keep still together until water lets them meet:
    /// 3 NaHCO3 + C6H8O7 → Na3C6H5O7 + 3 H2O + 3 CO2. Every mix gives something; none is lost for good.
    /// </summary>
    [Serializable]
    public sealed class SaltProducts
    {
        public enum Step { None, Soda, Acid, Colour, Press, Drop, Sell }
        /// <summary>Scoops of each powder the bowl takes, bombs in one pressing, grams of bath salt in one, and coins.</summary>
        public const int Scoops = 3, Batch = 2, SaltGrams = 20, FirstPrice = 10, PlainPrice = 3, SaltedPrice = 7;
        public static readonly Color32[] Colours = { new Color32(240, 128, 164, 255), new Color32(96, 172, 232, 255), new Color32(246, 204, 84, 255) };

        // In the bowl.
        public int soda, acid, colour = -1;
        public bool salt;
        // Pressed and waiting on the plate.
        public int pieces, look = -1;
        public bool salted;
        public float gas;
        // What has been done so far.
        public int made, tried, sold, saltedMade;
        /// <summary>The teacher has said why the next bomb wants salt.</summary>
        public bool saltOffered;

        public bool Powder => soda + acid > 0;
        /// <summary>How strongly it fizzes, 0 to 1: two scoops of soda use up one of acid, and what is left over only dilutes it.</summary>
        public float Gas => Powder ? Mathf.Min(soda, 2 * acid) * 1.5f / (soda + acid) : 0;

        /// <summary>The first bomb's next step, read off the bench and never stored, so a mistake or a relaunch comes back to what is useful now.</summary>
        public Step Next
        {
            get
            {
                if (sold > 0) return Step.None;
                if (pieces > 0) return tried > 0 && gas > 0 ? Step.Sell : Step.Drop;
                if (soda < (acid > 0 ? 1 : 2)) return Step.Soda;
                return acid == 0 ? Step.Acid : colour < 0 ? Step.Colour : Step.Press;
            }
        }

        public bool Soda() { if (pieces > 0 || soda >= Scoops) return false; soda++; return true; }
        public bool Acid() { if (pieces > 0 || acid >= Scoops) return false; acid++; return true; }
        public bool Paint(int index) { if (pieces > 0 || !Powder || colour == index) return false; colour = index; return true; }

        public bool CanSalt(SaltLab lab) => pieces == 0 && Powder && !salt && lab.jar >= SaltGrams;
        /// <summary>The player's own crystals leave the salt jar for good, as packed salt does in the lab's books.</summary>
        public bool Salt(SaltLab lab)
        {
            if (!CanSalt(lab)) return false;
            lab.jar -= SaltGrams; lab.packed += SaltGrams; return salt = true;
        }

        /// <summary>Water in the bowl: with both powders it all fizzes away now (true). The salt takes no part and goes back to its jar.</summary>
        public bool Wet(SaltLab lab)
        {
            if (pieces > 0 || Gas <= 0) return false;
            if (salt) { lab.jar += SaltGrams; lab.packed -= SaltGrams; }
            Clear();
            return true;
        }

        public bool Press()
        {
            if (pieces > 0 || !Powder) return false;
            gas = Gas; look = colour; salted = salt; pieces = Batch; made += Batch; if (salt) saltedMade += Batch;
            Clear();
            return true;
        }
        private void Clear() { soda = acid = 0; colour = -1; salt = false; }

        public bool Drop() { if (pieces < 1) return false; pieces--; tried++; return true; }
        /// <summary>Only what fizzes sells, and only once one has been seen in water.</summary>
        public bool CanSell => pieces > 0 && gas > 0 && tried > 0;
        public int Price => sold == 0 ? FirstPrice : salted ? SaltedPrice : PlainPrice;
        public int Sell() { if (!CanSell) return 0; int coins = Price; pieces--; sold++; return coins; }
    }
}
