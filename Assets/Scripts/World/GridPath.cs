using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// Grid A* for tap-to-walk and the footprint trail (07 §8). The grid is built on demand around the start and the goal
    /// (half-unit cells) and a cell is tested only when the search reaches it, so a tap costs a few hundred overlap tests.
    /// </summary>
    public static class GridPath
    {
        public const float Cell = 0.5f;
        private const float Margin = 6;
        private const int MaxSide = 160;
        private static readonly Collider2D[] overlaps = new Collider2D[8];
        private static readonly ContactFilter2D Solid = new ContactFilter2D { useTriggers = false };

        /// <summary>True when a box of <paramref name="size"/> at <paramref name="point"/> touches a solid collider other than <paramref name="self"/>'s body.</summary>
        public static Func<Vector2, bool> Physics(Vector2 size, Rigidbody2D self) => point =>
        {
            int count = Physics2D.OverlapBox(point, size, 0, Solid, overlaps);
            for (int i = 0; i < count; i++)
                if (self == null || overlaps[i].attachedRigidbody != self) return true;
            return false;
        };

        /// <summary>
        /// Waypoints from <paramref name="start"/> to <paramref name="goal"/> (start excluded, corners only), or null when no way exists.
        /// A blocked goal is replaced by the nearest open cell within two units, so "walk to the table" ends in front of it.
        /// </summary>
        public static List<Vector2> Find(Vector2 start, Vector2 goal, Func<Vector2, bool> blocked)
        {
            var min = Vector2.Min(start, goal) - Vector2.one * Margin;
            int width = Mathf.Min(MaxSide, Mathf.CeilToInt((Mathf.Abs(goal.x - start.x) + 2 * Margin) / Cell) + 1);
            int height = Mathf.Min(MaxSide, Mathf.CeilToInt((Mathf.Abs(goal.y - start.y) + 2 * Margin) / Cell) + 1);
            // 0 unknown, 1 open, 2 blocked
            var state = new byte[width * height];
            Vector2 Point(int i) => min + new Vector2(i % width, i / width) * Cell;
            int Index(Vector2 p)
            {
                int x = Mathf.Clamp(Mathf.RoundToInt((p.x - min.x) / Cell), 0, width - 1), y = Mathf.Clamp(Mathf.RoundToInt((p.y - min.y) / Cell), 0, height - 1);
                return y * width + x;
            }
            bool Open(int i)
            {
                if (state[i] == 0) state[i] = blocked(Point(i)) ? (byte)2 : (byte)1;
                return state[i] == 1;
            }
            int from = Index(start), to = Index(goal);
            state[from] = 1; // the player may graze a wall where it stands
            if (!Open(to))
            {
                int best = -1; float bestDistance = float.MaxValue;
                int reach = Mathf.CeilToInt(2 / Cell), gx = to % width, gy = to / width;
                for (int y = Mathf.Max(0, gy - reach); y <= Mathf.Min(height - 1, gy + reach); y++)
                    for (int x = Mathf.Max(0, gx - reach); x <= Mathf.Min(width - 1, gx + reach); x++)
                    {
                        int i = y * width + x;
                        float d = (Point(i) - goal).sqrMagnitude + 0.25f * (Point(i) - start).sqrMagnitude / 100;
                        if (d < bestDistance && Open(i)) { bestDistance = d; best = i; }
                    }
                if (best < 0) return null;
                to = best;
            }
            if (from == to) return new List<Vector2> { goal };

            var cost = new float[width * height];
            var parent = new int[width * height];
            for (int i = 0; i < cost.Length; i++) { cost[i] = float.MaxValue; parent[i] = -1; }
            var open = new SortedSet<(float f, int i)>();
            cost[from] = 0;
            open.Add((Heuristic(from, to, width), from));
            bool found = false;
            while (open.Count > 0)
            {
                var current = open.Min; open.Remove(current);
                int c = current.i;
                if (c == to) { found = true; break; }
                int cx = c % width, cy = c / width;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dy == 0) continue;
                        int nx = cx + dx, ny = cy + dy;
                        if (nx < 0 || ny < 0 || nx >= width || ny >= height) continue;
                        int n = ny * width + nx;
                        if (!Open(n)) continue;
                        // No corner cutting: a diagonal needs both sides open.
                        if (dx != 0 && dy != 0 && (!Open(cy * width + nx) || !Open(ny * width + cx))) continue;
                        float step = cost[c] + (dx != 0 && dy != 0 ? 1.4142f : 1f);
                        if (step >= cost[n]) continue;
                        if (cost[n] < float.MaxValue) open.Remove((cost[n] + Heuristic(n, to, width), n));
                        cost[n] = step; parent[n] = c;
                        open.Add((step + Heuristic(n, to, width), n));
                    }
            }
            if (!found) return null;

            var cells = new List<int>();
            for (int i = to; i != -1; i = parent[i]) cells.Add(i);
            cells.Reverse();
            // String-pull: keep a corner only when the straight line past it is not clear.
            var path = new List<Vector2>();
            Vector2 anchor = start;
            for (int k = 1; k < cells.Count; k++)
            {
                bool last = k == cells.Count - 1;
                if (!last && Clear(anchor, Point(cells[k + 1]), Open, Index)) continue;
                var p = last ? (state[Index(goal)] == 1 ? goal : Point(cells[k])) : Point(cells[k]);
                path.Add(p); anchor = p;
            }
            return path;
        }

        private static float Heuristic(int a, int b, int width)
        {
            int dx = Mathf.Abs(a % width - b % width), dy = Mathf.Abs(a / width - b / width);
            return Mathf.Max(dx, dy) + 0.4142f * Mathf.Min(dx, dy);
        }

        private static bool Clear(Vector2 a, Vector2 b, Func<int, bool> open, Func<Vector2, int> index)
        {
            float length = Vector2.Distance(a, b);
            int steps = Mathf.CeilToInt(length / (Cell * 0.5f));
            for (int s = 1; s <= steps; s++)
            {
                var p = Vector2.Lerp(a, b, s / (float)steps);
                if (!open(index(p))) return false; // the body's width is already in each cell's own test
            }
            return true;
        }

        /// <summary>Self-check on a wall with one gap: the path goes through the gap, and a closed wall gives null.</summary>
        public static void SelfTest()
        {
            bool Wall(Vector2 p, bool gap) => Mathf.Abs(p.x) < 0.6f && p.y > -10 && p.y < 10 && !(gap && p.y > 3.6f && p.y < 5.4f);
            var path = Find(new Vector2(-4, 0), new Vector2(4, 0), p => Wall(p, true));
            Debug.Assert(path != null && path.Count >= 2, "GridPath: way through the gap");
            Debug.Assert(path != null && path.Exists(p => Mathf.Abs(p.x) <= 1.2f && p.y > 3 && p.y < 6), "GridPath: the path uses the gap");
            Debug.Assert(path != null && path[path.Count - 1] == new Vector2(4, 0), "GridPath: ends at the goal");
            Debug.Assert(Find(new Vector2(-4, 0), new Vector2(4, 0), p => Wall(p, false)) == null, "GridPath: a closed wall has no way");
            var straight = Find(new Vector2(-4, 0), new Vector2(4, 0), p => false);
            Debug.Assert(straight != null && straight.Count == 1, "GridPath: open floor is one straight leg");
            if (path == null || straight == null || straight.Count != 1) throw new Exception("GridPath self-test failed");
        }
    }
}
