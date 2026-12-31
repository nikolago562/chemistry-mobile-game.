using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// Chapter 6.2: the working planter grows materials in real time, and what they are good at decides where they go. Loofah drinks water
    /// and makes a better wick; rubber lets nothing through and seals a cast pipe part. Together they make a switch with two ways out.
    /// </summary>
    public sealed partial class Workshop
    {
        public const string MaterialFloor = "workshop_materials";
        /// <summary>Crops, numbered on from the starter cloths, since each can hang at the materials table too.</summary>
        public const int Loofah = 4, Rubber = 5;
        public const int Pieces = 2, Snug = 2, MostTurns = 3;
        /// <summary>Real seconds over a wick that only just reaches the soil; a better one is quicker.</summary>
        private const float FirstGrow = 180, GrowTime = 300, SealSeconds = 4;

        /// <summary>What grows in the planter (0 nothing), how far it is (1 ripe), and how often something was sown and brought in.</summary>
        public int crop, sown, harvests;
        public float grown;
        /// <summary>Pieces in store.</summary>
        public int loofah, rubber;

        public bool Ripe => crop != 0 && grown >= 1;
        /// <summary>How much of a material there is; the starter cloths never run out.</summary>
        public int Has(int what) => what == Loofah ? loofah : what == Rubber ? rubber : 1;
        public float GrowSeconds => (sown <= 1 ? FirstGrow : GrowTime) * SoilAt / Mathf.Max(SoilAt, Climb(wick));

        /// <param name="soil">The pot's own (0), or one the player has tested.</param>
        public bool Sow(int what, int soil = 0)
        {
            if (planter != Works || crop != 0 || what != Loofah && what != Rubber || soil != 0 && (soil & known) == 0) return false;
            crop = what; bed = soil; grown = 0; sown++;
            return true;
        }
        /// <summary>Real time, also while the game is closed.</summary>
        public void Ripen(float seconds) { if (crop != 0) grown = Mathf.Min(1, grown + seconds / GrowSeconds); }
        public int PerHarvest => Pieces + (HasPerk(Drip) ? 1 : 0) + (Suits(crop, bed) ? 1 : 0);
        public bool Harvest()
        {
            if (!Ripe) return false;
            int pieces = PerHarvest; if (crop == Loofah) { loofah += pieces; found |= Sponge; } else rubber += pieces;
            crop = 0; grown = 0; harvests++;
            return true;
        }

        /// <summary>A strip that climbs higher than the one in the planter can take its place there.</summary>
        public bool Better(Table table, int side) => planter == Works && Lifts(table, side) && Has(table.strips[side].what) > 0 && Climb(table.strips[side]) > Climb(wick) + 0.1f;

        // ------------------------------------------------------------ the seal: a cast part under water, and bubbles where it leaks

        /// <summary>Cast pipe parts, and switches put together so far.</summary>
        public int fittings, switches;
        /// <summary>The seal in the joint, how tight it is, and the seals tested so far, as bits.</summary>
        public int seal, turns, tested;
        /// <summary>The test: 0 not begun, 1 done. One jar of gas is enough for a whole switch, however many tries it takes.</summary>
        public float pressing;
        public bool charged;
        /// <summary>A switch has had a pipe on both its ways out.</summary>
        public bool split;

        public bool Seals => planter == Works && switches < Stock;
        public bool Pressing => pressing > 0 && pressing < 1;
        /// <summary>Where the gas gets out, in bubbles: between fibres always, past rubber when it is loose or squeezed out of its place.</summary>
        public static int Leak(int what, int turns) => what == Rubber ? turns == Snug ? 0 : turns == 0 ? 4 : 2 : what == Wool ? 6 - turns : 6;
        public bool Tight => seal != 0 && pressing >= 1 && Leak(seal, turns) == 0;

        public bool SetSeal(int what)
        {
            if (!Seals || Pressing || fittings == 0 || seal == what || what != Wool && what != Loofah && what != Rubber || Has(what) == 0) return false;
            seal = what; turns = 0; pressing = 0;
            return true;
        }
        public bool Tighten(int by)
        {
            if (seal == 0 || Pressing || turns + by < 0 || turns + by > MostTurns) return false;
            turns += by; pressing = 0;
            return true;
        }
        public bool Press()
        {
            if (seal == 0 || fittings == 0 || pressing > 0 || !charged && jars == 0) return false;
            if (!charged) { jars--; charged = true; }
            pressing = 0.0001f;
            return true;
        }
        private void StepSeal(float dt) { if (!Pressing) return; pressing = Mathf.Min(1, pressing + dt / SealSeconds); if (pressing >= 1) tested |= 1 << seal; }
        public bool Assemble()
        {
            if (!Seals || !Tight || fittings == 0 || rubber == 0) return false;
            fittings--; rubber--; switches++; seal = turns = 0; pressing = 0; charged = false;
            return true;
        }

        /// <summary>The switch sends what comes in to one of its two ways out; <see cref="Table.shape"/> says which.</summary>
        public bool Flip(Table table) { if (table.kind != Kind.Switch) return false; table.shape = 1 - table.shape; return true; }

        // ------------------------------------------------------------ the next project

        private Hint SwitchHint
        {
            get
            {
                if (planter < Works || split) return Hint.None;
                if (switches > 0) return Count(Kind.Switch) == 0 ? Hint.Switch : Hint.Branch;
                if (Ripe) return Hint.Harvest;
                if (fittings == 0) return tables.Exists(t => t.cast) ? Hint.Release : Hint.Part;
                if (!charged && jars == 0) return Hint.React;
                if (rubber == 0 && (tested & 1 << Wool) != 0) return crop == 0 ? Hint.Sow : Hint.None; // it grows meanwhile
                return Hint.Seal;
            }
        }
        private void SettleCrops()
        {
            crop = crop is Loofah or Rubber ? crop : 0; grown = Mathf.Clamp01(grown); if (crop != 0) sown = Mathf.Max(1, sown);
            loofah = Mathf.Max(0, loofah); rubber = Mathf.Max(0, rubber); fittings = Mathf.Max(0, fittings); switches = Mathf.Clamp(switches, Count(Kind.Switch), Stock);
            if (loofah > 0 || Mended(Cushion) || wick.what == Loofah) found |= Sponge; // grown before it was noted
            seal = seal is Wool or Loofah or Rubber ? seal : 0; turns = Mathf.Clamp(turns, 0, MostTurns); pressing = seal == 0 ? 0 : Mathf.Clamp01(pressing);
            foreach (var table in tables) if (table.kind == Kind.Switch) table.shape = Mathf.Clamp(table.shape, 0, 1);
        }
    }
}
