using System;

namespace ChemistryGame
{
    /// <summary>
    /// The growing shelf (HANDOFF, Phase 4.4): glasses where crystals grow in real time, also while the app is closed. A finished one
    /// waits forever. What is left is counted down, never compared with a date, so a phone clock turned back takes nothing away.
    /// Real ones take from a night to several days; the slower they grow, the bigger they are.
    /// </summary>
    [Serializable]
    public sealed class SaltGrow
    {
        /// <summary>A wire snowflake covered in salt, a washing soda stalactite between two glasses, salt crystals inside an egg shell,
        /// and one big crystal of alum (a clear octahedron) or of copper sulfate (blue and slanted), each on a thread.</summary>
        public enum Kind { Flake, Stalactite, Egg, Alum, Vitriol }
        public enum Alert { Unasked, Yes, No }
        public const int Kinds = 5;
        private static readonly int[] Seconds = { 5 * 60, 3 * 3600, 8 * 3600, 12 * 3600, 20 * 3600 }, Grams = { 10, 0, 20, 0, 0 }, Prices = { 6, 14, 30, 36, 50 };

        public bool[] growing = new bool[Kinds];
        public float[] left = new float[Kinds];
        /// <summary>Taken out and kept, and how many were ever taken.</summary>
        public int[] stock = new int[Kinds], taken = new int[Kinds];
        /// <summary>The two big ones, once a friend has shown how.</summary>
        public bool alum, vitriol;
        /// <summary>UTC seconds when the lab last looked at the clock, and all real seconds counted so far.</summary>
        public long seen;
        public double total;
        /// <summary>The phone alert: the player's answer, when the next one is set to ring, and when the last one rang.</summary>
        public Alert alert;
        public long alertAt, rung;

        /// <summary>The shelf comes once the player has salt of their own to spare.</summary>
        public static bool Open(SaltLab lab) => lab.sawCrystals && !lab.FirstChoice && lab.sold > 0;
        /// <summary>Something has been grown here, or is growing.</summary>
        public bool AnyGrown => Array.IndexOf(growing, true) >= 0 || Array.Exists(taken, n => n > 0) || Array.Exists(stock, n => n > 0);
        public static int Salt(Kind k) => Grams[(int)k];
        public static int Price(Kind k) => Prices[(int)k];
        public static int Time(Kind k) => Seconds[(int)k];
        public static bool Big(Kind k) => k >= Kind.Alum;
        /// <summary>A save from before the big crystals has shorter lists.</summary>
        public void Settle() { Array.Resize(ref growing, Kinds); Array.Resize(ref left, Kinds); Array.Resize(ref stock, Kinds); Array.Resize(ref taken, Kinds); }
        /// <summary>Each glass follows the one before it; the big ones need a friend's recipe.</summary>
        public bool Unlocked(Kind k) => k switch { Kind.Flake => true, Kind.Alum => alum, Kind.Vitriol => vitriol, _ => taken[(int)k - 1] > 0 };
        public bool Ready(Kind k) => growing[(int)k] && left[(int)k] <= 0;
        public bool AnyReady => Array.Exists(All, Ready);
        public static readonly Kind[] All = { Kind.Flake, Kind.Stalactite, Kind.Egg, Kind.Alum, Kind.Vitriol };
        /// <summary>0 for an empty glass, up to 1 when it is done.</summary>
        public float Grown(Kind k) => growing[(int)k] ? 1 - left[(int)k] / Seconds[(int)k] : 0;

        public bool CanStart(SaltLab lab, Kind k) => Unlocked(k) && !growing[(int)k] && lab.jar >= Salt(k);
        /// <summary>The salt leaves the jar for good, as packed salt does in the lab's books.</summary>
        public bool Start(SaltLab lab, Kind k)
        {
            if (!CanStart(lab, k)) return false;
            lab.jar -= Salt(k); lab.packed += Salt(k); left[(int)k] = Seconds[(int)k];
            return growing[(int)k] = true;
        }
        /// <summary>The first big one of each stays in the lab as a decoration.</summary>
        public bool Take(Kind k) { if (!Ready(k)) return false; growing[(int)k] = false; if (taken[(int)k]++ > 0 || !Big(k)) stock[(int)k]++; return true; }
        public int Sell(Kind k) { if (stock[(int)k] == 0) return 0; stock[(int)k]--; return Price(k); }

        public void Pass(float seconds) { for (int i = 0; i < Kinds; i++) left[i] = Math.Max(0, left[i] - seconds); }

        /// <summary>Counts the real time since the last look and returns it. A clock turned back counts as no time at all.</summary>
        public float Look(long now)
        {
            long passed = seen == 0 ? 0 : Math.Max(0, now - seen);
            seen = now; total += passed; Pass(passed);
            return passed;
        }

        /// <summary>The player is back: an alert whose time has come has rung, any other is off.</summary>
        public void Back(long now) { if (alertAt > 0 && alertAt <= now) rung = alertAt; alertAt = 0; }

        /// <summary>When the phone should ring (UTC seconds), or 0: for the first glass still growing, at most once a day and never at night.</summary>
        /// <param name="offset">Local time minus UTC, in seconds.</param>
        public long Ring(long now, int offset)
        {
            float soonest = float.MaxValue;
            for (int i = 0; i < Kinds; i++) if (growing[i] && left[i] > 0) soonest = Math.Min(soonest, left[i]);
            if (alert != Alert.Yes || soonest == float.MaxValue) return 0;
            const int day = 86400, morning = 9 * 3600, evening = 21 * 3600;
            long at = now + (long)Math.Ceiling(soonest);
            if (rung > 0 && rung <= now) at = Math.Max(at, rung + day);
            long clock = (at + offset) % day;
            return clock < morning ? at + morning - clock : clock >= evening ? at + day + morning - clock : at;
        }
    }
}
