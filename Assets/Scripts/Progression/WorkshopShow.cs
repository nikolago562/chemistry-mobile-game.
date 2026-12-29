using System;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// Chapter 6.4: the judged exhibition. Any finished workshop project can be shown; the first one brings the medal and one upgrade of the
    /// player's choice. Every upgrade can also be bought for the workshop, so nobody has to go on stage.
    /// </summary>
    public sealed partial class Workshop
    {
        public const int ShowPlanter = 0, ShowGas = 1, ShowJoint = 2, ShowTubes = 3, ShowHub = 4, Shows = 5;
        /// <summary>One piece more from each harvest, two pieces from each cast, and a glass tank for one more experiment with gas.</summary>
        public const int Drip = 1, DoubleForm = 2, Tank = 4, AllPerks = 7;
        public const int PerkPrice = 120, ShowPay = 25, NoAward = -1;
        /// <summary>Soap bubbles were seen floating on the gas, as a bit in <see cref="found"/>.</summary>
        public const int Afloat = 256;

        /// <summary>Projects shown so far and upgrades owned, as bits; the medal: 0 not won, 1 won with its upgrade still to pick, 2 picked.</summary>
        public int showed, perks, medal;
        /// <summary>The player has looked at what can be shown.</summary>
        public bool invited;

        public bool CanShow(int project) => project switch { ShowPlanter => planter == Works, ShowGas => (found & Candle) != 0, ShowJoint => switches > 0, ShowTubes => notes != 0, ShowHub => shared, _ => false };
        public bool Showed(int project) => (showed & 1 << project) != 0;
        public bool AnyShow { get { for (int i = 0; i < Shows; i++) if (CanShow(i)) return true; return false; } }
        public bool NewShow { get { for (int i = 0; i < Shows; i++) if (CanShow(i) && !Showed(i)) return true; return false; } }
        /// <summary>Suggested only while the first crop grows, so it never stands in the way of anything else.</summary>
        public bool Invites => planter == Works && sown == 1 && harvests == 0 && !Ripe && !invited && showed == 0;

        public bool HasPerk(int perk) => (perks & perk) != 0;
        /// <summary>A finished demonstration counts once. Returns the coins that come with it, or <see cref="NoAward"/>.</summary>
        public int Award(Demo demo) => Award(demo.project, demo.done);
        public int Award(HubDemo demo) => Award(ShowHub, demo.done);
        private int Award(int project, bool done)
        {
            if (!done || !CanShow(project) || Showed(project)) return NoAward;
            showed |= 1 << project;
            if (medal != 0) return ShowPay;
            medal = perks == AllPerks ? 2 : 1; // with nothing left to pick, the medal brings what an upgrade costs
            return medal == 2 ? PerkPrice : 0;
        }
        private static bool OnePerk(int perk) => perk is Drip or DoubleForm or Tank;
        public bool Pick(int perk) { if (medal != 1 || !OnePerk(perk) || HasPerk(perk)) return false; perks |= perk; medal = 2; return true; }
        /// <summary>The same upgrades in the workshop. With a free pick waiting nothing is sold.</summary>
        public bool BuyPerk(int perk, ref int coins) { if (medal == 1 || planter != Works || !OnePerk(perk) || HasPerk(perk) || coins < PerkPrice) return false; coins -= PerkPrice; perks |= perk; return true; }

        private void SettleShow() { showed &= (1 << Shows) - 1; perks &= AllPerks; medal = Mathf.Clamp(medal, 0, 2); if (medal == 1 && perks == AllPerks) medal = 2; }

        /// <summary>
        /// One demonstration: hold until the mark and let go. Too much spills, and it can be filled again; a line that does not fit what was
        /// seen plays it once more. Only how it ends counts. Not saved: leaving in the middle starts it afresh.
        /// </summary>
        public sealed class Demo
        {
            public const float Need = 0.6f, Most = 0.85f;
            private const float Rate = 0.35f, RunSeconds = 3.5f;
            public int project;
            /// <summary>How much was poured, and how far what it sets off has come.</summary>
            public float level, run;
            public bool held, spilled, worked, done;
            /// <summary>Lines that did not fit, as bits; line 0 is the one that does.</summary>
            public int wrong;
            public bool Asks => worked && run >= 1 && !done;

            public void Hold(bool on)
            {
                if (worked || spilled) { held = false; return; }
                if (held && !on && level >= Need) worked = true;
                held = on;
            }
            public void Step(float dt)
            {
                if (held) { level += Rate * dt; if (level > Most) { spilled = true; held = false; } }
                if (worked) run = Mathf.Min(1, run + dt / RunSeconds);
            }
            public bool Refill() { if (!spilled) return false; spilled = false; level = 0; return true; }
            public bool Say(int line)
            {
                if (!Asks || (wrong & 1 << line) != 0) return false;
                if (line == 0) return done = true;
                wrong |= 1 << line; run = 0;
                return false;
            }
        }
    }
}
