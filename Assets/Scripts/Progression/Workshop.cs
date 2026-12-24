using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// The alchemist's workshop (HANDOFF Chapter 5, build order 1): tables the player places on a room grid, each with its own
    /// contents, and pipes that find their own way between two ports. A pipe holds nothing itself, so moving a table or taking
    /// a pipe off never loses a gram; a pipe whose way is blocked waits and says so.
    /// </summary>
    [Serializable]
    public sealed class Workshop
    {
        public const string Area = "workshop";
        /// <summary>Only add at the end: the number is in the save.</summary>
        public enum Kind { Source, Filter, Dish }
        /// <summary>The floor in cells of one unit; a table covers 3 by 2, its ports are in the cells beside its front row.</summary>
        public const int Columns = 18, Rows = 9, Wide = 3, Deep = 2, Stock = 2;
        public const float FlaskCapacity = 100;
        private const float PipeRate = 12, FilterRate = 14, DryRate = 5f / 3;

        [Serializable]
        public sealed class Table
        {
            public int id, room, x, y;
            public Kind kind;
            /// <summary>What waits in the funnel (filter only), what the vessel holds, and the sand in the paper.</summary>
            public SaltMix top = new SaltMix(), mix = new SaltMix();
            public float sand;
            public bool HasOutlet => kind != Kind.Dish;
            public bool HasInlet => kind != Kind.Source;
            public bool Empty => top.Empty && mix.Empty && sand < 0.01f;
            /// <summary>Where a pipe or the flask pours in, and how much water still fits there.</summary>
            public SaltMix Inlet => kind == Kind.Filter ? top : mix;
            public float Room => (kind == Kind.Filter ? 100 : Capacity) - Inlet.water;
            public float Capacity => kind == Kind.Source ? 300 : 200;
            public bool Dry => kind == Kind.Dish && mix.water <= 0 && mix.Crystals > 0.01f;
            public Vector2Int Out => new Vector2Int(x + Wide, y);
            public Vector2Int In => new Vector2Int(x - 1, y);
            public bool Covers(Vector2Int cell) => cell.x >= x && cell.x < x + Wide && cell.y >= y && cell.y < y + Deep;
        }

        [Serializable]
        public sealed class Pipe
        {
            public int from, to;
            /// <summary>Its cells from port to port, worked out from the layout; null when there is no way.</summary>
            [NonSerialized] public List<Vector2Int> path;
            [NonSerialized] public bool flowing;
            [NonSerialized] public bool sandy;
        }

        public List<Table> tables = new List<Table>();
        public List<Pipe> pipes = new List<Pipe>();
        /// <summary>The flask in the player's hand.</summary>
        public SaltMix flask = new SaltMix();
        public int lastId;
        public bool seen;
        /// <summary>Counts changes of the layout, for the room that draws it.</summary>
        [NonSerialized] public int Version;

        public Table At(int id) { foreach (var table in tables) if (table.id == id) return table; return null; }
        public int Count(Kind kind) { int n = 0; foreach (var table in tables) if (table.kind == kind) n++; return n; }
        public Pipe From(Table table) => pipes.Find(p => p.from == table.id);
        public Pipe To(Table table) => pipes.Find(p => p.to == table.id);
        public bool Busy
        {
            get
            {
                foreach (var t in tables) if (t.top.water > 0 || t.kind == Kind.Dish && t.mix.water > 0) return true;
                foreach (var p in pipes) if (p.flowing) return true;
                return false;
            }
        }

        /// <summary>A new or older save gets the first three tables. A damaged layout is put right without losing what a table holds.</summary>
        public void Settle()
        {
            if (lastId == 0) foreach (var (kind, x) in new[] { (Kind.Source, 2), (Kind.Filter, 7), (Kind.Dish, 12) }) tables.Add(new Table { id = ++lastId, kind = kind, x = x, y = 4 });
            tables.RemoveAll(t => t == null || !Enum.IsDefined(typeof(Kind), t.kind));
            var kept = new List<Table>(tables); tables.Clear();
            foreach (var table in kept)
            {
                if (At(table.id) != null) table.id = ++lastId;
                lastId = Mathf.Max(lastId, table.id);
                if (!Fits(table, table.x, table.y) && Free(table) is Vector2Int spot) { table.x = spot.x; table.y = spot.y; }
                tables.Add(table);
            }
            var ports = new HashSet<(int, bool)>();
            pipes.RemoveAll(p => p == null || !Joins(At(p.from), At(p.to)) || !ports.Add((p.from, true)) || !ports.Add((p.to, false)));
            Lay();
        }

        // ------------------------------------------------------------ the layout

        /// <summary>Tables keep a lane between them for feet and pipes, and the way in stays free.</summary>
        public bool Fits(Table table, int x, int y)
        {
            if (x < 1 || x + Wide > Columns - 1 || y < 1 || y + Deep > Rows) return false;
            if (y + Deep > 6 && x + Wide > 7 && x <= 12) return false;
            foreach (var other in tables) if (other != table && other.room == table.room && Mathf.Abs(other.x - x) < Wide + 2 && Mathf.Abs(other.y - y) < Deep + 1) return false;
            return true;
        }

        private Vector2Int? Free(Table table)
        {
            for (int y = Rows - Deep; y > 0; y--) for (int x = 1; x < Columns; x++) if (Fits(table, x, y)) return new Vector2Int(x, y);
            return null;
        }

        public Table Add(Kind kind)
        {
            var table = new Table { kind = kind };
            if (Count(kind) >= Stock || Free(table) is not Vector2Int spot) return null;
            table.id = ++lastId; table.x = spot.x; table.y = spot.y;
            tables.Add(table); Lay();
            return table;
        }

        public bool Move(Table table, int x, int y) { if (!Fits(table, x, y)) return false; table.x = x; table.y = y; Lay(); return true; }

        /// <summary>Only an empty table goes back to the store, so nothing disappears with it.</summary>
        public bool Store(Table table)
        {
            if (!table.Empty || !tables.Remove(table)) return false;
            pipes.RemoveAll(p => p.from == table.id || p.to == table.id); Lay();
            return true;
        }

        public static bool Joins(Table from, Table to) => from != null && to != null && from != to && from.HasOutlet && to.HasInlet && from.room == to.room;

        /// <summary>The way a new pipe would take, with whatever it replaces out of the way; null when there is none.</summary>
        public List<Vector2Int> Preview(Table from, Table to)
        {
            if (!Joins(from, to)) return null;
            var taken = new int[Columns * Rows];
            foreach (var pipe in pipes) if (pipe.path != null && At(pipe.from).room == from.room && pipe.from != from.id && pipe.to != to.id) Mark(taken, pipe.path);
            return Route(from, to, taken);
        }

        /// <summary>One pipe a port: a new one takes the old one's place. Without a way nothing changes.</summary>
        public bool Connect(Table from, Table to)
        {
            if (Preview(from, to) == null) return false;
            pipes.RemoveAll(p => p.from == from.id || p.to == to.id);
            pipes.Add(new Pipe { from = from.id, to = to.id }); Lay();
            return true;
        }
        public void Disconnect(Pipe pipe) { pipes.Remove(pipe); Lay(); }

        /// <summary>Finds every pipe's way again, the oldest first.</summary>
        public void Lay()
        {
            var floors = new Dictionary<int, int[]>();
            foreach (var pipe in pipes)
            {
                Table from = At(pipe.from), to = At(pipe.to);
                if (!floors.TryGetValue(from.room, out var taken)) floors[from.room] = taken = new int[Columns * Rows];
                pipe.path = Route(from, to, taken); pipe.flowing = false;
                if (pipe.path != null) Mark(taken, pipe.path);
            }
            Version++;
        }

        // Directions: right, up, left, down. A pipe leaves its table and enters the next one going right.
        private static readonly Vector2Int[] Ways = { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down };
        private const int Across = 1, Along = 2, Full = 3;
        private static int Index(Vector2Int cell) => cell.y * Columns + cell.x;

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
        private List<Vector2Int> Route(Table from, Table to, int[] taken)
        {
            int cells = Columns * Rows;
            var price = new int[cells];
            foreach (var table in tables)
            {
                if (table.room != from.room) continue;
                for (int x = 0; x < Wide; x++) for (int y = 0; y <= Deep; y++) if (table.y + y < Rows) price[Index(new Vector2Int(table.x + x, table.y + y))] = y < Deep ? -1 : 20;
                if (table != from && table.HasOutlet) price[Index(table.Out)] += 30;
                if (table != to && table.HasInlet) price[Index(table.In)] += 30;
            }
            var cost = new int[cells * 4]; var before = new int[cells * 4];
            for (int i = 0; i < cost.Length; i++) { cost[i] = int.MaxValue; before[i] = -1; }
            bool Passes(int cell, int into, int outOf) => taken[cell] == 0 || into == outOf && taken[cell] == (into % 2 == 0 ? Along : Across);
            int start = Index(from.Out), goal = Index(to.In), best = -1;
            var open = new Queue<int>();
            cost[start * 4] = 0; open.Enqueue(start * 4);
            while (open.Count > 0)
            {
                int state = open.Dequeue(), cell = state / 4, into = state % 4;
                if (cell == goal && into != 2 && Passes(cell, into, 0) && (best < 0 || End(state) < End(best))) best = state;
                var here = new Vector2Int(cell % Columns, cell / Columns);
                for (int outOf = 0; outOf < 4; outOf++)
                {
                    if (outOf == (into + 2) % 4 || !Passes(cell, into, outOf)) continue;
                    var next = here + Ways[outOf];
                    if (next.x < 0 || next.y < 0 || next.x >= Columns || next.y >= Rows || price[Index(next)] < 0) continue;
                    int to2 = Index(next) * 4 + outOf, sum = cost[state] + 10 + (into == outOf ? 0 : 3) + price[Index(next)];
                    if (sum >= cost[to2]) continue;
                    cost[to2] = sum; before[to2] = state; open.Enqueue(to2);
                }
            }
            int End(int state) => cost[state] + (state % 4 == 0 ? 0 : 3);
            if (best < 0) return null;
            var path = new List<Vector2Int>();
            for (int s = best; s >= 0; s = before[s]) path.Add(new Vector2Int(s / 4 % Columns, s / 4 / Columns));
            path.Reverse();
            // A way that goes over itself cannot be drawn or followed.
            return new HashSet<Vector2Int>(path).Count == path.Count ? path : null;
        }

        // ------------------------------------------------------------ undo: where things stand, never what they hold

        public sealed class Plan { internal List<(int id, Kind kind, int room, int x, int y)> Tables = new(); internal List<(int from, int to)> Pipes = new(); }
        public Plan Remember()
        {
            var plan = new Plan();
            foreach (var t in tables) plan.Tables.Add((t.id, t.kind, t.room, t.x, t.y));
            foreach (var p in pipes) plan.Pipes.Add((p.from, p.to));
            return plan;
        }
        /// <summary>False when a table that would have to go has something in it.</summary>
        public bool Restore(Plan plan)
        {
            var extra = tables.FindAll(t => !plan.Tables.Exists(p => p.id == t.id));
            if (extra.Exists(t => !t.Empty)) return false;
            tables.RemoveAll(extra.Contains);
            foreach (var (id, kind, room, x, y) in plan.Tables)
            {
                var table = At(id);
                if (table == null) tables.Add(table = new Table { id = id, kind = kind });
                table.room = room; table.x = x; table.y = y;
            }
            pipes.Clear();
            foreach (var (from, to) in plan.Pipes) pipes.Add(new Pipe { from = from, to = to });
            Lay();
            return true;
        }

        // ------------------------------------------------------------ time

        public void Step(float dt)
        {
            if (Version == 0 && pipes.Count > 0) Lay(); // read straight from a file
            foreach (var pipe in pipes)
            {
                pipe.flowing = false;
                if (pipe.path == null) continue;
                Table from = At(pipe.from), to = At(pipe.to);
                float grams = Mathf.Min(PipeRate * dt, from.mix.water, to.Room);
                if (grams <= 0) continue;
                pipe.sandy = from.mix.sand > 0.01f; pipe.flowing = true;
                to.Inlet.Add(from.mix.Take(grams / from.mix.water));
            }
            foreach (var table in tables)
            {
                if (table.kind == Kind.Filter && table.top.water > 0)
                {
                    float grams = Mathf.Min(FilterRate / (1 + table.sand / 40) * dt, table.top.water, table.Capacity - table.mix.water);
                    if (grams <= 0) continue;
                    var part = table.top.Take(grams / table.top.water);
                    table.sand += part.sand; part.sand = 0; table.mix.Add(part);
                }
                else if (table.kind == Kind.Dish) table.mix.water = Mathf.Max(0, table.mix.water - DryRate * dt);
            }
        }

        // ------------------------------------------------------------ by hand; false means nothing moved

        public bool Pour(Table table) { if (table.kind != Kind.Source || table.Room < SaltLab.Portion.water - 0.01f) return false; table.mix.Add(SaltLab.Portion); return true; }
        public bool Fill(Table table) => Shift(table.mix, flask, FlaskCapacity - flask.water);
        public bool PourIn(Table table) => Shift(flask, table.Inlet, table.Room);
        private static bool Shift(SaltMix from, SaltMix to, float room)
        {
            if (from.water <= 0 || room <= 0.01f) return false;
            to.Add(from.Take(room / from.water));
            return true;
        }
        public bool Clean(Table table) { if (table.sand < 0.01f) return false; table.sand = 0; return true; }
        public bool Drain(Table table) { if (table.Empty) return false; table.top.Take(1); table.mix.Take(1); table.sand = 0; return true; }
        /// <summary>Clean dry salt joins the lab's own; with sand in it, it stays until it is thrown out. Returns grams.</summary>
        public float Collect(Table table, SaltLab lab)
        {
            if (!table.Dry || table.mix.sand > 0.01f) return 0;
            float grams = table.mix.Take(1).salt;
            lab.jar += grams; lab.supplied.salt += grams;
            return grams;
        }
    }
}
