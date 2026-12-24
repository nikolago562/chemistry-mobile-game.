using System;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// Chapter 6.1: a greenhouse corner asks for a planter that waters itself. Two strips are compared at the materials table, and the
    /// one that lifts water up to the soil goes into a cast holder. A better cloth or a folded strip both work.
    /// </summary>
    public sealed partial class Workshop
    {
        public const int Cotton = 1, Wool = 2, Microfibre = 3;
        /// <summary>How far above the water the soil starts, in centimetres, and how long a test takes.</summary>
        public const float SoilAt = 10, WickSeconds = 8;
        [Serializable] public sealed class Strip { public int what; public bool folded; }

        public const int Asked = 1, WickReady = 2, Works = 3;
        /// <summary>The planter: 0 not looked at yet, then <see cref="Asked"/>, wick in its holder (<see cref="WickReady"/>), and <see cref="Works"/>.</summary>
        public int planter;
        /// <summary>The strip the player chose for it.</summary>
        public Strip wick = new Strip();

        /// <summary>The greenhouse corner is there once the gas was tried; it leads until the planter works and the first crop is in.</summary>
        public bool Calls => planter > 0 || rooms > 2 && taken > 0 && (found & (Candle | Lime)) != 0;
        public bool PlanterLeads => Calls && (planter < Works || sown == 0 || Ripe && harvests == 0);

        /// <summary>The water's final height. Greasy wool hardly takes it; a second layer gives it more narrow gaps to climb.</summary>
        public static float Climb(Strip strip) => strip.what switch { Cotton => 8, Wool => 2, Microfibre => 11, Loofah => 13, _ => 0 } * (strip.folded ? 1.35f : 1);
        /// <summary>Quick at first, then slower and slower.</summary>
        public static float Height(Table table, int side) => Climb(table.strips[side]) * Mathf.Sqrt(table.wicked);
        public static bool Lifts(Table table, int side) => table.wicked >= 1 && Climb(table.strips[side]) >= SoilAt;
        public static bool Climbing(Table table) => table.wicked > 0 && table.wicked < 1;

        /// <summary>Any change starts again with dry strips; cloth costs nothing.</summary>
        public bool Hang(Table table, int side, int what)
        {
            if (table.kind != Kind.Strips || Climbing(table) || table.strips[side].what == what || Has(what) == 0) return false;
            table.strips[side] = new Strip { what = what }; table.wicked = 0;
            return true;
        }
        public bool Fold(Table table, int side)
        {
            var strip = table.strips[side]; if (table.kind != Kind.Strips || Climbing(table) || strip.what == 0) return false;
            strip.folded = !strip.folded; table.wicked = 0;
            return true;
        }
        public bool Dip(Table table)
        {
            if (table.kind != Kind.Strips || table.wicked > 0 || table.strips[0].what == 0 || table.strips[1].what == 0) return false;
            table.wicked = 0.0001f;
            return true;
        }
        private static void Soak(Table table, float dt) { if (Climbing(table)) table.wicked = Mathf.Min(1, table.wicked + dt / WickSeconds); }

        public bool FitWick(Table table, int side)
        {
            bool better = Better(table, side); if (!better && (planter != Asked || holders == 0 || !Lifts(table, side))) return false;
            if (better) { if (table.strips[side].what == Loofah) loofah--; } else holders--;
            wick = table.strips[side]; table.strips[side] = new Strip(); table.wicked = 0; if (!better) planter = WickReady;
            return true;
        }
        public bool Ask() { if (!Calls || planter != 0) return false; planter = Asked; return true; }
        public bool Install() { if (planter != WickReady) return false; planter = Works; return true; }

        private Hint PlanterHint
        {
            get
            {
                if (planter == Works) return sown == 0 ? Hint.Sow : Hint.Harvest;
                if (planter != Asked) return planter == 0 ? Hint.Greenhouse : Hint.Install;
                var table = tables.Find(t => t.kind == Kind.Strips); if (table == null) return Hint.Strips;
                if (holders > 0 || !Lifts(table, 0) && !Lifts(table, 1)) return Hint.Wick;
                return tables.Exists(t => t.cast) ? Hint.Release : Hint.Cast;
            }
        }
        private void SettlePlanter()
        {
            planter = Mathf.Clamp(planter, 0, Works); wick ??= new Strip();
            foreach (var table in tables)
            {
                if (table.kind == Kind.Strips) planter = Mathf.Max(planter, Asked);
                if (table.strips == null || table.strips.Length != 2) table.strips = new Strip[2];
                for (int i = 0; i < 2; i++) table.strips[i] ??= new Strip();
                table.wicked = Mathf.Clamp01(table.wicked);
            }
        }
    }
}
