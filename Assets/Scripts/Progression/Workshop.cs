using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// The alchemist's workshop (HANDOFF Chapter 5): tables the player places on the grid of one open floor, each with its own
    /// contents, and pipes that find their own way between two ports. A pipe holds nothing itself, so moving a table or taking
    /// a pipe off never loses a gram; a pipe whose way is blocked waits and says so.
    /// </summary>
    [Serializable]
    public sealed partial class Workshop
    {
        public const string Area = "workshop";
        /// <summary>Only add at the end: the number is in the save.</summary>
        public enum Kind { Source, Filter, Dish, Heater, Cooler, Seed, Mold, Reactor, Stand, Strips, Switch, Hub }
        /// <summary>The floor in cells of one unit, Columns of them in its first work area; a table covers 3 by 2, its ports are in the cells beside its front row.</summary>
        public const int Columns = 18, Rows = 9, Wide = 3, Deep = 2, Stock = 2;
        private const float PipeRate = 12, FilterRate = 14, DryRate = 2.5f, SeedDryRate = 5f / 3, BoilRate = 8;
        /// <summary>What a wide open valve lets through a second, and the most a filter or a growing crystal takes calmly.</summary>
        public const float ValveRate = 24, Gentle = 18;
        /// <summary>A growing crystal: the water that has to cover it, how fast it grows and dissolves, its full size, and what is worth keeping.</summary>
        public const float Cover = 25, BiggestCrystal = 60, SmallestCrystal = 1;
        private const float GrowRate = 0.5f, DissolveRate = 0.25f;
        public const int ValveParts = 2;
        /// <summary>What the player has seen come out so far, as bits in <see cref="found"/>.</summary>
        public const int CleanSalt = 1, MixedSalt = 2, PureWater = 4, BigCrystal = 8, Fitted = 16, Gas = 32, Candle = 64, Lime = 128, Sponge = 512, Star = 1024;

        [Serializable]
        public sealed partial class Table
        {
            /// <summary>x counts along the whole floor; the work area it stands in follows from that (<see cref="Lay"/>).</summary>
            public int id, room, x, y;
            public Kind kind;
            /// <summary>What waits in the funnel (filter only), what the vessel holds, and the sand in the paper.</summary>
            public SaltMix top = new SaltMix(), mix = new SaltMix();
            public float sand;
            /// <summary>The valve on the way out: how many of its parts are fitted and how far it is open. Until it is whole the pipe runs evenly.</summary>
            public int valve;
            public float open = 0.5f;
            /// <summary>The burner's flame (heater), the cooling coil (cooler) and the crystal on its thread (seed), cloudy if it grew in sandy water.</summary>
            public float heat;
            public bool coil;
            public float crystal;
            public bool cloudy;
            /// <summary>The cast bottle holder on a sample tank.</summary>
            public bool holder;
            /// <summary>Dry plaster in the bowl (mold) or chalk in the flask (reactor), in grams.</summary>
            public float powder;
            /// <summary>The mold: how well the bowl is stirred, the form's shape, and the cast in it with its water for each gram of plaster, its pace and how hard it is.</summary>
            public float stirred, wet, pace, hard;
            public int shape;
            public bool cast, lumpy;
            /// <summary>The reactor: vinegar in the funnel, millilitres of gas in the jar, and how high the foam stands.</summary>
            public float acid, gas, foam;
            [NonSerialized] public bool fizzing;
            /// <summary>What is in the stand's two tubes; their water and salt are in top (left) and mix (right).</summary>
            public Tube left = new Tube(), right = new Tube();
            /// <summary>The materials table: two strips, and how far the water is on its way up them (0 hangs dry, 1 done).</summary>
            public Strip[] strips = { new Strip(), new Strip() };
            public float wicked;
            /// <summary>What comes in now is too strong a jet; the crystal grows (1), dissolves (-1) or waits.</summary>
            [NonSerialized] public bool rough;
            [NonSerialized] public int growing;
            public bool HasOutlet => kind != Kind.Dish && kind != Kind.Seed && kind != Kind.Mold && kind != Kind.Reactor && kind != Kind.Stand && kind != Kind.Strips;
            /// <summary>Never on the heater: steam must always have a way out.</summary>
            public bool TakesValve => HasOutlet && kind != Kind.Heater && kind != Kind.Switch && kind != Kind.Hub;
            public bool Valved => TakesValve && valve >= ValveParts;
            public bool HasInlet => kind != Kind.Source && kind != Kind.Stand && kind != Kind.Strips;
            public bool Empty => top.Empty && mix.Empty && sand < 0.01f && crystal < 0.01f && powder < 0.01f && !cast && acid < 0.01f && gas < 0.01f && left.what == 0 && right.what == 0 && strips[0].what == 0 && strips[1].what == 0 && made == 0;
            /// <summary>Where a pipe or the flask pours in, and how much water still fits there.</summary>
            public SaltMix Inlet => kind == Kind.Filter ? top : mix;
            public float Room => Mathf.Max(0, (kind == Kind.Filter ? 100 : Capacity) - Inlet.water);
            public float Capacity => kind == Kind.Source ? holder ? 500 : 300 : kind == Kind.Seed || kind == Kind.Mold ? 100 : kind == Kind.Switch ? 60 : kind == Kind.Hub ? 120 : 200;
            public bool Dry => (kind == Kind.Dish || kind == Kind.Heater || kind == Kind.Seed) && mix.water <= 0 && mix.Crystals > 0.01f;
            public Vector2Int Corner => new Vector2Int(x, y);
            public Vector2Int Out => Exit(0);
            /// <summary>A switch has a second way out, in the row behind the first; a hub has two, and a third once it is fitted.</summary>
            public int Exits => !HasOutlet ? 0 : kind == Kind.Switch ? 2 : kind == Kind.Hub ? third ? MostOutlets : 2 : 1;
            public Vector2Int Exit(int side) => Corner + new Vector2Int(Wide, ExitRow(side));
            public Vector2Int In => Corner + Vector2Int.left;
            public bool Covers(Vector2Int cell) => cell.x >= Corner.x && cell.x < Corner.x + Wide && cell.y >= y && cell.y < y + Deep;
        }

        [Serializable]
        public sealed class Pipe
        {
            public int from, to;
            /// <summary>Which way out of a switch or a hub it is on; 0 everywhere else.</summary>
            public int side;
            /// <summary>Its cells from port to port, worked out from the layout; null when there is no way.</summary>
            [NonSerialized] public List<Vector2Int> path;
            [NonSerialized] public bool flowing;
            [NonSerialized] public bool sandy;
            /// <summary>What really runs through it now, as a part of a wide open valve.</summary>
            [NonSerialized] public float strength;
        }

        public List<Table> tables = new List<Table>();
        public List<Pipe> pipes = new List<Pipe>();
        [Serializable] public sealed class Crystal { public float grams; public bool cloudy; }
        /// <summary>Crystals the player chose to keep, the newest last.</summary>
        public List<Crystal> kept = new List<Crystal>();
        public int found;
        /// <summary>How many results were taken by hand; the first one ends the teacher's lead.</summary>
        public int taken;
        /// <summary>The one flask of saves before Chapter 7; <see cref="flasks"/> took its contents over.</summary>
        public SaltMix flask = new SaltMix();
        public int lastId;
        public bool seen;
        /// <summary>Counts changes of the layout, for the room that draws it.</summary>
        [NonSerialized] public int Version;

        public Table At(int id) { foreach (var table in tables) if (table.id == id) return table; return null; }
        public int Count(Kind kind) { int n = 0; foreach (var table in tables) if (table.kind == kind) n++; return n; }
        public Pipe From(Table table, int side = 0) => pipes.Find(p => p.from == table.id && p.side == side);
        public Pipe To(Table table) => pipes.Find(p => p.to == table.id);
        public bool Busy
        {
            get
            {
                foreach (var t in tables) if (t.kind == Kind.Filter && t.top.water > 0 || (t.kind == Kind.Dish || t.kind == Kind.Seed || t.kind == Kind.Heater && t.heat > 0) && t.mix.water > 0 || t.cast && t.hard < 1 || t.Reacts || Climbing(t)) return true;
                if (Pressing) return true;
                foreach (var p in pipes) if (p.flowing) return true;
                return false;
            }
        }

        /// <summary>A new or older save gets the sample tank and the filter; the third table is the player's choice. A damaged layout is put right without losing what a table holds.</summary>
        public void Settle()
        {
            if (lastId == 0) foreach (var (kind, x) in new[] { (Kind.Source, 2), (Kind.Filter, 7) }) tables.Add(new Table { id = ++lastId, kind = kind, x = x, y = 4 }); // a new game
            tables.RemoveAll(t => t == null || !Enum.IsDefined(typeof(Kind), t.kind));
            bool older = !joined && lastId > 0 && tables.Exists(t => t.room > 0);
            SettleRooms(); if (older) Join(); joined = true;
            // Out of the old rooms, what stood in the first keeps its place, then come the benches that belong to one area.
            var all = new List<Table>(tables); tables.Clear();
            foreach (var table in older ? all.OrderBy(t => t.room == 0 ? 0 : Home(t.kind) > 0 ? 1 : 2).ToList() : all)
            {
                if (At(table.id) != null) table.id = ++lastId;
                lastId = Mathf.Max(lastId, table.id);
                table.valve = Mathf.Clamp(table.valve, 0, ValveParts); table.open = Mathf.Clamp01(table.open); table.heat = Mathf.Clamp01(table.heat); table.crystal = Mathf.Max(0, table.crystal);
                if (!Fits(table, table.x, table.y) && Near(table) is Vector2Int spot) { table.x = spot.x; table.y = spot.y; }
                tables.Add(table);
            }
            tables = all; if (tables.Exists(t => !Fits(t, t.x, t.y))) Repack();
            var ports = new HashSet<(int, int)>();
            pipes.RemoveAll(p => p == null || !Joins(At(p.from), At(p.to)) || p.side < 0 || p.side >= At(p.from).Exits || !ports.Add((p.from, p.side)) || !ports.Add((p.to, -1)));
            Lay();
        }

        // ------------------------------------------------------------ the layout

        /// <summary>Tables keep a lane between them for feet and pipes, and the way in stays free.</summary>
        public bool Fits(Table table, int x, int y)
        {
            if (x < 1 || x + Wide > Width - 1 || y < 1 || y + Deep > Rows || !Belongs(table.kind, x)) return false;
            if (y + Deep > 6 && x + Wide > 7 && x <= 12) return false;
            foreach (var other in tables) if (other != table && Mathf.Abs(other.x - x) < Wide + 2 && Mathf.Abs(other.y - y) < Deep + 1) return false;
            return true;
        }

        /// <summary>The first free place in a work area.</summary>
        private Vector2Int? Free(Table table, int area)
        {
            for (int y = Rows - Deep; y > 0; y--) for (int x = Starts[area]; x < Starts[area + 1]; x++) if (AreaOf(x + 1) == area && Fits(table, x, y)) return new Vector2Int(x, y);
            return null;
        }
        /// <summary>The free place nearest to where it is.</summary>
        private Vector2Int? Near(Table table)
        {
            Vector2Int? best = null; int least = int.MaxValue;
            for (int y = 1; y < Rows; y++) for (int x = 1; x < Width; x++)
            {
                int far = (x - table.x) * (x - table.x) + (y - table.y) * (y - table.y);
                if (far < least && Fits(table, x, y)) { least = far; best = new Vector2Int(x, y); }
            }
            return best;
        }

        public Table Add(Kind kind, int room = 0)
        {
            var table = new Table { kind = kind, room = Stands(kind, room) ? room : Home(kind) };
            if (table.kind == Kind.Reactor) table.open = 0; // its tap starts shut
            table.third = kind == Kind.Hub && mounted;
            if (Count(kind) >= Owned(kind) || !Stands(kind, table.room)) return null;
            Vector2Int? free = Free(table, table.room);
            for (int area = 0; area < rooms && free == null; area++) free = Free(table, area);
            if (free is not Vector2Int spot) return null;
            table.id = ++lastId; table.x = spot.x; table.y = spot.y;
            tables.Add(table); Lay();
            return table;
        }

        /// <summary>The player has not picked a third table yet.</summary>
        public bool Undecided => tables.TrueForAll(t => t.kind == Kind.Source || t.kind == Kind.Filter);
        /// <summary>The first table after the filter, in line with it; heating comes with the cooling that catches its steam.</summary>
        public void Choose(Kind kind)
        {
            var first = Add(kind); if (first == null) return;
            Move(first, 12, 4);
            if (kind == Kind.Heater && Count(Kind.Cooler) == 0 && Add(Kind.Cooler) is Table cooler) Move(cooler, 13, 7);
        }

        public bool Move(Table table, int x, int y) { if (!Fits(table, x, y)) return false; table.x = x; table.y = y; Lay(); return true; }

        /// <summary>Only an empty table goes back to the store, so nothing disappears with it.</summary>
        public bool Store(Table table)
        {
            if (!table.Empty || !tables.Remove(table)) return false;
            if (table.holder) { table.holder = false; holders++; }
            pipes.RemoveAll(p => p.from == table.id || p.to == table.id); Lay();
            return true;
        }

        public bool Joins(Table from, Table to) => from != null && to != null && from != to && from.HasOutlet && to.HasInlet && from.kind == Kind.Heater == (to.kind == Kind.Cooler); // only steam goes to the cooler

        /// <summary>The way a new pipe would take, with whatever it replaces out of the way; null when there is none.</summary>
        public List<Vector2Int> Preview(Table from, Table to, int side = 0)
        {
            if (!Joins(from, to) || side >= from.Exits) return null;
            var taken = new int[Floor * Rows];
            foreach (var pipe in pipes) if (pipe.path != null && (pipe.from != from.id || pipe.side != side) && pipe.to != to.id) Mark(taken, pipe.path);
            return Route(from, to, taken, side);
        }

        /// <summary>One pipe a port: a new one takes the old one's place. Without a way nothing changes.</summary>
        public bool Connect(Table from, Table to, int side = 0)
        {
            if (Preview(from, to, side) == null) return false;
            pipes.RemoveAll(p => p.from == from.id && p.side == side || p.to == to.id);
            pipes.Add(new Pipe { from = from.id, to = to.id, side = side }); split |= from.kind == Kind.Switch && From(from, 1 - side) != null; shared |= from.kind == Kind.Hub && From(from) != null && From(from, 1) != null && From(from, 2) != null; piped |= from.room != to.room; Reach(from.room, to.room); Lay();
            return true;
        }
        public void Disconnect(Pipe pipe) { pipes.Remove(pipe); Lay(); }

        /// <summary>Finds every pipe's way again, the oldest first.</summary>
        public void Lay()
        {
            foreach (var table in tables) table.room = AreaOf(table.x + 1);
            var taken = new int[Floor * Rows];
            foreach (var pipe in pipes)
            {
                Table from = At(pipe.from), to = At(pipe.to);
                pipe.path = Route(from, to, taken, pipe.side); pipe.flowing = false;
                if (pipe.path != null) Mark(taken, pipe.path);
            }
            Version++;
        }

        // Directions: right, up, left, down. A pipe leaves its table and enters the next one going right.
        private static readonly Vector2Int[] Ways = { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down };
        private const int Across = 1, Along = 2, Full = 3;
        private static int Index(Vector2Int cell) => cell.y * Floor + cell.x;

        private static int WayOf(Vector2Int step) => Array.IndexOf(Ways, step);
        /// <summary>How a pipe goes into and out of one of its cells, as indices into the four directions.</summary>
        public static (int into, int outOf) Turn(List<Vector2Int> path, int i) =>
            (i == 0 ? 0 : WayOf(path[i] - path[i - 1]), i == path.Count - 1 ? 0 : WayOf(path[i + 1] - path[i]));

        private static void Mark(int[] taken, List<Vector2Int> path)
        {
            for (int i = 0; i < path.Count; i++)
            {
                var (into, outOf) = Turn(path, i); int at = Index(path[i]);
                taken[at] = taken[at] != 0 || into != outOf ? Full : into % 2 == 0 ? Across : Along;
            }
        }

        /// <summary>
        /// The shortest way with few bends. Two pipes may cross at a right angle and never share a lane. It keeps off other
        /// tables' ports and out from behind tables when it can.
        /// </summary>
        private List<Vector2Int> Route(Table from, Table to, int[] taken, int side)
        {
            const int across = Floor, cells = across * Rows;
            var price = new int[cells];
            foreach (var table in tables)
            {
                for (int x = 0; x < Wide; x++) for (int y = 0; y <= Deep; y++) if (table.y + y < Rows) price[Index(table.Corner + new Vector2Int(x, y))] = y < Deep ? -1 : 20;
                for (int i = 0; i < table.Exits; i++) if (table != from || i != side) price[Index(table.Exit(i))] += 30;
                if (table != to && table.HasInlet) price[Index(table.In)] += 30;
            }
            var cost = new int[cells * 4]; var before = new int[cells * 4];
            for (int i = 0; i < cost.Length; i++) { cost[i] = int.MaxValue; before[i] = -1; }
            bool Passes(int cell, int into, int outOf) => taken[cell] == 0 || into == outOf && taken[cell] == (into % 2 == 0 ? Along : Across);
            int start = Index(from.Exit(side)), goal = Index(to.In), best = -1;
            var open = new Queue<int>();
            cost[start * 4] = 0; open.Enqueue(start * 4);
            while (open.Count > 0)
            {
                int state = open.Dequeue(), cell = state / 4, into = state % 4;
                if (cell == goal && into != 2 && Passes(cell, into, 0) && (best < 0 || End(state) < End(best))) best = state;
                var here = new Vector2Int(cell % across, cell / across);
                for (int outOf = 0; outOf < 4; outOf++)
                {
                    if (outOf == (into + 2) % 4 || !Passes(cell, into, outOf)) continue;
                    var next = here + Ways[outOf];
                    if (next.x < 0 || next.y < 0 || next.x >= Width || next.y >= Rows || price[Index(next)] < 0) continue;
                    int to2 = Index(next) * 4 + outOf, sum = cost[state] + 10 + (into == outOf ? 0 : 3) + price[Index(next)];
                    if (sum >= cost[to2]) continue;
                    cost[to2] = sum; before[to2] = state; open.Enqueue(to2);
                }
            }
            int End(int state) => cost[state] + (state % 4 == 0 ? 0 : 3);
            if (best < 0) return null;
            var path = new List<Vector2Int>();
            for (int s = best; s >= 0; s = before[s]) path.Add(new Vector2Int(s / 4 % across, s / 4 / across));
            path.Reverse();
            // A way that goes over itself cannot be drawn or followed.
            return new HashSet<Vector2Int>(path).Count == path.Count ? path : null;
        }

        // ------------------------------------------------------------ undo: where things stand, never what they hold

        public sealed class Plan { internal List<(Table table, int room, int x, int y)> Tables = new(); internal List<(int from, int to, int side)> Pipes = new(); }
        public Plan Remember()
        {
            var plan = new Plan();
            foreach (var t in tables) plan.Tables.Add((t, t.room, t.x, t.y));
            foreach (var p in pipes) plan.Pipes.Add((p.from, p.to, p.side));
            return plan;
        }
        /// <summary>False when a table that would have to go has something in it.</summary>
        public bool Restore(Plan plan)
        {
            var extra = tables.FindAll(t => !plan.Tables.Exists(p => p.table == t));
            if (extra.Exists(t => !t.Empty)) return false;
            tables.RemoveAll(extra.Contains);
            foreach (var (table, room, x, y) in plan.Tables)
            {
                if (!tables.Contains(table)) tables.Add(table); // back from the store, empty as it went
                table.room = room; table.x = x; table.y = y;
            }
            pipes.Clear();
            foreach (var (from, to, side) in plan.Pipes) pipes.Add(new Pipe { from = from, to = to, side = side });
            Lay();
            return true;
        }

        // ------------------------------------------------------------ time

        public void Step(float dt)
        {
            if (Version == 0 && pipes.Count > 0) Lay(); // read straight from a file
            foreach (var table in tables) table.rough = false;
            StepSeal(dt); StepOven(dt);
            foreach (var table in tables) if (table.kind == Kind.Hub) Share(table, dt);
            foreach (var pipe in pipes)
            {
                pipe.flowing = false; pipe.strength = 0;
                Table from = At(pipe.from), to = At(pipe.to);
                if (pipe.path == null || from.kind == Kind.Heater || from.kind == Kind.Switch && from.shape != pipe.side) continue;
                bool passes = from.kind is Kind.Switch or Kind.Hub; // these only pass on how strong it came
                float rate = from.kind == Kind.Hub ? LineRate(from.flow[pipe.side]) : from.kind == Kind.Switch ? ValveRate : from.Valved ? ValveRate * from.open : PipeRate;
                float grams = Mathf.Min(Mathf.Min(rate * dt, to.Room) * (from.kind == Kind.Hub ? from.share : 1), from.mix.water);
                if (grams <= 0) continue;
                pipe.sandy = from.mix.sand > 0.01f; pipe.flowing = true; pipe.strength = grams / dt / ValveRate; to.rough = rate > Gentle && grams > (passes ? Gentle * 1.01f : rate * 0.5f) * dt;
                to.Inlet.Add(from.mix.Take(grams / from.mix.water));
            }
            foreach (var table in tables)
            {
                if (table.kind == Kind.Filter && table.top.water > 0)
                {
                    float grams = Mathf.Min(FilterRate / (1 + table.sand / 40) * dt, table.top.water, table.Capacity - table.mix.water);
                    if (grams <= 0) continue;
                    var part = table.top.Take(grams / table.top.water);
                    float caught = table.rough ? part.sand / 2 : part.sand; // a strong jet throws sand over the paper's edge
                    table.sand += caught; part.sand -= caught; table.mix.Add(part);
                }
                else if (table.kind == Kind.Dish) Evaporate(table, DryRate * dt);
                else if (table.kind == Kind.Heater) Boil(table, dt);
                else if (table.kind == Kind.Seed) Grow(table, dt);
                else if (table.kind == Kind.Mold) Harden(table, dt);
                else if (table.kind == Kind.Reactor) React(table, dt);
                else if (table.kind == Kind.Strips) Soak(table, dt);
                else if (table.kind == Kind.Stand && Finding(table) is int finding && finding >= 0) noticed |= 1 << finding;
                if (table.Dry) found |= table.mix.sand > 0.01f ? MixedSalt : CleanSalt;
            }
            Open();
        }

        private static void Evaporate(Table table, float grams) => table.mix.water = Mathf.Max(0, table.mix.water - grams);

        /// <summary>Only the water leaves. Its steam is caught if a pipe leads to a cooler with its coil on; otherwise it goes into the air.</summary>
        private void Boil(Table table, float dt)
        {
            if (table.mix.water <= 0) { table.heat = 0; return; }
            float grams = Mathf.Min(BoilRate * (table.room == 1 ? 2 : 1) * table.heat * dt, table.mix.water);
            if (grams <= 0) return;
            table.mix.water -= grams;
            if (From(table) is not Pipe pipe || pipe.path == null) return;
            var cooler = At(pipe.to); pipe.flowing = true; pipe.strength = 0.5f; pipe.sandy = false;
            if (!cooler.coil) return;
            cooler.mix.water += Mathf.Min(grams, cooler.Room);
            if (cooler.mix.water > 5) found |= PureWater;
        }

        /// <summary>Salt the water cannot hold settles on the crystal, at its own pace; water that could hold more takes some back. A strong jet or bare air stops it.</summary>
        private void Grow(Table table, float dt)
        {
            Evaporate(table, SeedDryRate * dt); table.growing = 0;
            var mix = table.mix;
            if (mix.water < Cover || table.rough) return;
            float spare = mix.salt - SaltMix.Solubility * mix.water;
            float grams = spare > 0 ? Mathf.Min(spare, GrowRate * dt, BiggestCrystal - table.crystal) : -Mathf.Min(-spare, DissolveRate * dt, table.crystal);
            table.crystal += grams; mix.salt -= grams;
            table.growing = grams > 0 ? 1 : grams < 0 ? -1 : 0;
            if (grams > 0 && mix.sand > 0.5f) table.cloudy = true;
            if (table.crystal < 0.01f) table.cloudy = false;
            if (table.crystal >= 3) found |= BigCrystal;
        }

        // ------------------------------------------------------------ by hand; false means nothing moved

        public bool Pour(Table table) { if (table.kind != Kind.Source || table.Room < SaltLab.Portion.water - 0.01f) return false; table.mix.Add(SaltLab.Portion); return true; }
        public bool Dilute(Table table) { if (table.kind != Kind.Source || table.Room < 50) return false; table.mix.water += 50; return true; }
        public bool Fill(Table table)
        {
            bool fresh = Hand.water <= 0;
            if (!Shift(table.mix, Hand, FlaskCapacity - Hand.water)) return false;
            flasks[hand].room = table.room; if (fresh) flasks[hand].from = (int)table.kind;
            if (table.kind == Kind.Cooler) taken++;
            return true;
        }
        /// <param name="most">Grams at once, for a flask that is tilted; otherwise all that fits.</param>
        public bool PourIn(Table table, float most = float.MaxValue)
        {
            if (table.kind == Kind.Stand || table.kind == Kind.Strips || !Shift(Hand, table.Inlet, Mathf.Min(most, table.Room))) return false;
            Reach(flasks[hand].room, table.room);
            return true;
        }
        private static bool Shift(SaltMix from, SaltMix to, float room)
        {
            if (from.water <= 0 || room <= 0.0001f) return false;
            to.Add(from.Take(from.water - room < 0.01f ? 1 : room / from.water)); // no crumb of rounding stays behind
            return true;
        }
        public bool Clean(Table table) { if (table.sand < 0.01f) return false; table.sand = 0; return true; }
        /// <summary>A crystal on its thread stays; it is only ever taken off to be kept.</summary>
        public bool Drain(Table table) { if (table.top.Empty && table.mix.Empty && table.sand < 0.01f && table.powder < 0.01f && !table.cast && table.acid < 0.01f && table.gas < 0.01f && table.left.what == 0 && table.right.what == 0 && table.strips[0].what == 0 && table.strips[1].what == 0) return false; table.strips = new[] { new Strip(), new Strip() }; table.wicked = 0; table.left = new Tube(); table.right = new Tube(); table.powder = table.acid = table.gas = table.foam = table.stirred = table.hard = 0; table.cast = false; table.top.Take(1); table.mix.Take(1); table.sand = table.heat = 0; return true; }
        /// <summary>Clean dry salt joins the lab's own; with sand in it, it stays until it is thrown out. Returns grams.</summary>
        public float Collect(Table table, SaltLab lab)
        {
            if (!table.Dry || table.mix.sand > 0.01f) return 0;
            float grams = table.mix.Take(1).salt;
            lab.jar += grams; lab.supplied.salt += grams; taken++;
            return grams;
        }
        public bool FitValve(Table table) { if (!table.TakesValve || table.valve >= ValveParts) return false; table.valve++; return true; }
        public bool FitCoil(Table table) { if (table.kind != Kind.Cooler || table.coil) return false; return table.coil = true; }
        public bool Keep(Table table)
        {
            if (table.crystal < SmallestCrystal) return false;
            kept.Add(new Crystal { grams = table.crystal, cloudy = table.cloudy }); table.crystal = 0; table.cloudy = false; taken++;
            return true;
        }

        // ------------------------------------------------------------ the first result, and a second way

        public enum Hint { None, Choose, Join, Pour, Heat, Coil, Wait, Take, Another, Door, Cast, Release, Fit, React, Test, Through, Valve, Build, Compare, Plate, Greenhouse, Strips, Wick, Install, Sow, Harvest, Part, Seal, Switch, Branch, Hub, Feed, Outlet, Collect, Mount, Third, Kit, Dig, Soil, Bake, Chamber, Gasket, Refit }
        /// <summary>The next useful thing until the first result is in hand, then one word about another way. Read off the tables, never stored.</summary>
        public Hint Next
        {
            get
            {
                if (taken > 0) return taken == 1 && (found & (found - 1)) == 0 && found != 0 && tables.FindAll(t => t.kind != Kind.Source && t.kind != Kind.Filter && t.kind != Kind.Cooler).Count < 2 ? Hint.Another : Project;
                if (Undecided) return Hint.Choose;
                if (tables.Exists(t => t.Dry && t.mix.sand < 0.01f || t.crystal >= 3 || t.kind == Kind.Cooler && t.mix.water > 20)) return Hint.Take;
                if (tables.Exists(t => t.kind == Kind.Heater && t.mix.water > 0 && t.heat <= 0)) return tables.Exists(t => t.kind == Kind.Cooler && To(t) != null && !t.coil) ? Hint.Coil : Hint.Heat;
                if (tables.Exists(t => t.kind != Kind.Source && !t.Empty) || !Hand.Empty) return tables.Exists(t => t.Valved) ? Hint.Wait : Hint.Valve; // something to build while it runs
                if (!tables.Exists(t => t.kind == Kind.Source && Ends(t))) return Hint.Join;
                return !tables.Exists(t => t.mix.water > 0) ? Hint.Pour : tables.Exists(t => t.Valved) ? Hint.Wait : Hint.Valve;
            }
        }
        /// <summary>The pipes from here lead somewhere a result is made.</summary>
        private bool Ends(Table table)
        {
            for (int i = 0; table != null && i <= tables.Count; i++) { if (table.kind != Kind.Source && table.kind != Kind.Filter && table.kind != Kind.Cooler) return true; table = From(table) is Pipe pipe ? At(pipe.to) : null; }
            return false;
        }
    }
}
