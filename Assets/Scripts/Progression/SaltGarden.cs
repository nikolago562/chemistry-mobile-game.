using System;

namespace ChemistryGame
{
    /// <summary>
    /// The courtyard garden: a rain tank with one gate, six turning channel tiles in two rows, and three beds. Water runs
    /// wherever the tiles let it. An open end only wets the grass and takes its share of the flow, so nothing can be lost.
    /// </summary>
    [Serializable]
    public sealed class SaltGarden
    {
        public const int Columns = 3, Cells = 6, Beds = 3, Bloom = 2, FlowersPerBed = 2;
        private const int N = 1, E = 2, S = 4, W = 8;
        /// <summary>S straight, B bend, T three-way, X a boulder. Every bed can be reached in each of them (GardenChecks turns every tile).</summary>
        public static readonly string[] Plans = { "STSBTS", "SSTXBB", "BBTBTB", "STTXSB" };

        public int plan, day;
        /// <summary>Quarter turns of each tile. The first arrangement needs one turn for its first bed.</summary>
        public int[] turns = { 0, 0, 1, 0, 0, 1 };
        public bool open;
        /// <summary>One bit per bed: its basin is full in this arrangement; it was watered today and grows tonight.</summary>
        public int full, wet;
        /// <summary>0 seedlings, 1 leaves, 2 flowers.</summary>
        public int[] stage = new int[Beds];

        /// <summary>How far water has come, 0 to 1. Not saved: it runs again in a moment.</summary>
        [NonSerialized] public readonly float[] water = new float[Cells], basin = new float[Beds];
        /// <summary>Open ends the water escapes from: the tile and its side (0 up, 1 right, 2 down, 3 left).</summary>
        [NonSerialized] public readonly (int cell, int side)[] leaks = new (int, int)[Cells * 3 + 1];
        [NonSerialized] public int leakCount;
        [NonSerialized] private readonly int[] from = new int[Cells], queue = new int[Cells];
        [NonSerialized] private readonly int[] reach = new int[Beds];

        public char Kind(int cell) => Plans[plan % Plans.Length][cell];
        public int Mask(int cell)
        {
            char kind = Kind(cell);
            int mask = kind == 'S' ? E | W : kind == 'B' ? E | S : kind == 'T' ? E | S | W : 0, turn = turns[cell] & 3;
            return (mask << turn | mask >> (4 - turn)) & 15;
        }
        public bool Full(int bed) => (full & 1 << bed) != 0;
        public bool Wet(int bed) => (wet & 1 << bed) != 0;
        public bool Done => full == (1 << Beds) - 1;

        private static int BedAt(int cell, int side) => side == 1 && cell == 2 ? 0 : side == 1 && cell == 5 ? 1 : side == 2 && cell == 4 ? 2 : -1;
        private static int Next(int cell, int side) => side == 0 ? cell - Columns : side == 1 ? (cell % Columns < Columns - 1 ? cell + 1 : -1)
            : side == 2 ? (cell + Columns < Cells ? cell + Columns : -1) : cell % Columns > 0 ? cell - 1 : -1;

        /// <summary>Follows the channels from the gate: where each tile gets its water, the beds in reach (one bit each) and the open ends.</summary>
        public int Trace()
        {
            leakCount = 0;
            for (int i = 0; i < Cells; i++) from[i] = -2;
            for (int b = 0; b < Beds; b++) reach[b] = -1;
            if ((Mask(0) & W) == 0) { leaks[leakCount++] = (0, 3); return 0; }
            int beds = 0, count = 1; queue[0] = 0; from[0] = -1;
            for (int q = 0; q < count; q++)
                for (int cell = queue[q], side = 0; side < 4; side++)
                {
                    if ((Mask(cell) & 1 << side) == 0 || cell == 0 && side == 3) continue;
                    int bed = BedAt(cell, side), next = Next(cell, side);
                    if (bed >= 0) { beds |= 1 << bed; reach[bed] = cell; }
                    else if (next < 0 || (Mask(next) & 1 << (side + 2) % 4) == 0) leaks[leakCount++] = (cell, side);
                    else if (from[next] == -2) { from[next] = cell; queue[count++] = next; }
                }
            return beds;
        }

        /// <summary>Runs the water. Returns the bed whose basin has just filled, or -1.</summary>
        public int Step(float dt)
        {
            Trace();
            int ends = leakCount, filled = -1;
            for (int i = 0; i < Cells; i++)
            {
                bool fed = open && from[i] != -2 && (from[i] == -1 || water[from[i]] >= 1);
                water[i] = Math.Max(0, Math.Min(1, water[i] + (fed ? 4 : -5) * dt));
            }
            for (int b = 0; b < Beds; b++) if (reach[b] >= 0 && !Full(b)) ends++;
            for (int b = 0; b < Beds; b++)
            {
                if (Full(b)) { basin[b] = 1; continue; }
                if (open && reach[b] >= 0 && water[reach[b]] >= 1) basin[b] += 0.7f / ends * dt;
                else basin[b] = Math.Max(0, basin[b] - 0.15f * dt);
                if (basin[b] < 1 || filled >= 0) continue;
                filled = b; full |= 1 << b; wet |= 1 << b;
            }
            if (Done) open = false;
            return filled;
        }

        public bool Turn(int cell) { if (Kind(cell) == 'X') return false; turns[cell] = (turns[cell] + 1) & 3; return true; }

        /// <summary>The same tiles laid another way, turned so that no bed gets water yet. What was watered today still grows.</summary>
        public void Rearrange()
        {
            plan = (plan + 1) % Plans.Length; full = 0; open = false;
            Array.Clear(basin, 0, Beds); Array.Clear(water, 0, Cells);
            var random = new Random(plan * 17 + day);
            do for (int i = 0; i < Cells; i++) turns[i] = random.Next(4); while (Trace() != 0);
        }

        /// <summary>The first look on a new lab day: watered beds have grown, all are dry again, and a finished arrangement has changed. True if something grew.</summary>
        public bool Morning(int today)
        {
            if (day == today) return false;
            bool grew = false;
            for (int b = 0; b < Beds; b++) if (Wet(b) && stage[b] < Bloom) { stage[b]++; grew = true; }
            bool done = Done;
            day = today; wet = full = 0; open = false; Array.Clear(basin, 0, Beds);
            if (done) Rearrange();
            return grew;
        }

        /// <summary>Cuts a bed in flower for paint; it starts again from seedlings.</summary>
        public bool Pick(int bed, SaltSchool school)
        {
            if (stage[bed] < Bloom || school.flowers >= SaltSchool.MaxFlowers) return false;
            stage[bed] = 0; school.flowers = Math.Min(SaltSchool.MaxFlowers, school.flowers + FlowersPerBed);
            return true;
        }
    }
}
