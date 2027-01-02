using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// The school's atom table (Phase 9.5): atoms with a number of "hands", bonds of one to three hands, and molecules that are recognised by
    /// how they are joined, not only by what is in them. The rules only; <see cref="AtomBench"/> draws them. There are no rings.
    /// </summary>
    public sealed class AtomBoard
    {
        /// <summary>Only add at the end: the numbers are in the save.</summary>
        public enum Atom { H, O, C, N, Cl }
        public enum Mol { None, Hydrogen, Oxygen, Water, Peroxide, CarbonDioxide, Methane, Nitrogen, Ammonia, HydrogenChloride, Chlorine, Carbonic, Vinegar, Alcohol, Ethylene, Acetylene }
        public const int Kinds = 16, Most = 14;
        public static int Hands(Atom kind) => kind switch { Atom.O => 2, Atom.C => 4, Atom.N => 3, _ => 1 };
        public static float Radius(Atom kind) => kind switch { Atom.H => 27, Atom.Cl => 42, Atom.C => 38, _ => 36 };
        public static string Name(Atom kind) => kind switch { Atom.H => "წყალბადი", Atom.O => "ჟანგბადი", Atom.C => "ნახშირბადი", Atom.N => "აზოტი", _ => "ქლორი" };

        public sealed class One { public Atom Kind; public Vector2 At; public bool Held; }
        public sealed class Bond { public One A, B; public int N; public bool Has(One one) => A == one || B == one; public One Other(One one) => A == one ? B : A; }
        public readonly List<One> Atoms = new List<One>();
        public readonly List<Bond> Bonds = new List<Bond>();

        // ------------------------------------------------------------ joining

        public One Add(Atom kind, Vector2 at) { var one = new One { Kind = kind, At = at }; Atoms.Add(one); return one; }
        public void Remove(One one) { Bonds.RemoveAll(b => b.Has(one)); Atoms.Remove(one); }
        public int Free(One one) { int free = Hands(one.Kind); foreach (var b in Bonds) if (b.Has(one)) free -= b.N; return free; }
        public Bond Between(One a, One b) => Bonds.Find(x => x.Has(a) && x.Has(b) && a != b);
        public bool CanJoin(One a, One b) => a != b && Free(a) > 0 && Free(b) > 0 && !Group(a).Contains(b);
        public bool Join(One a, One b) { if (!CanJoin(a, b)) return false; Bonds.Add(new Bond { A = a, B = b, N = 1 }); return true; }
        /// <summary>A tap: one more hand each while both have one free, and otherwise they let go.</summary>
        public bool Tap(Bond bond) { if (Free(bond.A) > 0 && Free(bond.B) > 0) { bond.N++; return true; } Bonds.Remove(bond); return false; }
        public List<One> Group(One one)
        {
            var group = new List<One> { one }; for (int i = 0; i < group.Count; i++) foreach (var b in Bonds) if (b.Has(group[i]) && !group.Contains(b.Other(group[i]))) group.Add(b.Other(group[i])); return group;
        }
        public List<List<One>> Groups() { var all = new List<List<One>>(); foreach (var one in Atoms) if (!all.Exists(g => g.Contains(one))) all.Add(Group(one)); return all; }
        public bool Full(List<One> group) => group.Count > 1 && group.TrueForAll(a => Free(a) == 0);

        // ------------------------------------------------------------ recognising

        /// <summary>The same word for the same molecule, wherever one starts reading it.</summary>
        private string Sign(One one, One from) => one.Kind + "(" + string.Join(",", Bonds.Where(b => b.Has(one) && b.Other(one) != from).Select(b => b.N + Sign(b.Other(one), one)).OrderBy(s => s, StringComparer.Ordinal)) + ")";
        public string Sign(List<One> group) => group.Select(a => Sign(a, null)).OrderBy(s => s, StringComparer.Ordinal).First();

        /// <summary>How each is joined: atoms in order, then pairs with the number of hands.</summary>
        private static string Plan(Mol mol) => mol switch
        {
            Mol.Hydrogen => "H H|011", Mol.Oxygen => "O O|012", Mol.Water => "O H H|011 021", Mol.Peroxide => "O O H H|011 021 131", Mol.CarbonDioxide => "C O O|012 022", Mol.Methane => "C H H H H|011 021 031 041",
            Mol.Nitrogen => "N N|013", Mol.Ammonia => "N H H H|011 021 031", Mol.HydrogenChloride => "H Cl|011", Mol.Chlorine => "Cl Cl|011", Mol.Carbonic => "C O O O H H|012 021 031 241 351",
            Mol.Vinegar => "C C O O H H H H|011 122 131 041 051 061 371", Mol.Alcohol => "C C O H H H H H H|011 121 031 041 051 161 171 281", Mol.Ethylene => "C C H H H H|012 021 031 141 151", Mol.Acetylene => "C C H H|013 021 131", _ => "",
        };
        public static AtomBoard Of(params Mol[] mols)
        {
            var board = new AtomBoard(); float x = 0; foreach (var mol in mols)
            {
                var parts = Plan(mol).Split('|'); var kinds = parts[0].Split(' '); int first = board.Atoms.Count; for (int i = 0; i < kinds.Length; i++) board.Add((Atom)Enum.Parse(typeof(Atom), kinds[i]), new Vector2(x + 40 * Mathf.Cos(i * 2.4f) * (i > 0 ? 1 : 0), 30 * Mathf.Sin(i * 2.4f)));
                foreach (var pair in parts[1].Split(' ')) board.Bonds.Add(new Bond { A = board.Atoms[first + pair[0] - '0'], B = board.Atoms[first + pair[1] - '0'], N = pair[2] - '0' }); x += 190;
            }
            return board;
        }
        /// <summary>What lay on the table when the player left it, in the save: at which task, each atom with its place from the middle, and who holds whom with how many hands.</summary>
        [Serializable]
        public sealed class Left { public int step; public bool free; public int[] kinds = Array.Empty<int>(), bonds = Array.Empty<int>(); public Vector2[] at = Array.Empty<Vector2>(); }
        public Left Pack(Vector2 middle) => new Left { kinds = Atoms.Select(a => (int)a.Kind).ToArray(), at = Atoms.Select(a => a.At - middle).ToArray(), bonds = Bonds.SelectMany(b => new[] { Atoms.IndexOf(b.A), Atoms.IndexOf(b.B), b.N }).ToArray() };
        /// <summary>The same board again; null when nothing lay there or the save makes no sense.</summary>
        public static AtomBoard Unpack(Left left, Vector2 middle)
        {
            if (left?.kinds == null || left.at == null || left.bonds == null || left.kinds.Length == 0 || left.kinds.Length != left.at.Length || left.bonds.Length % 3 != 0) return null;
            var board = new AtomBoard(); for (int i = 0; i < left.kinds.Length; i++) { if (!Enum.IsDefined(typeof(Atom), left.kinds[i])) return null; board.Add((Atom)left.kinds[i], middle + left.at[i]); }
            for (int i = 0; i < left.bonds.Length; i += 3)
            {
                int a = left.bonds[i], b = left.bonds[i + 1], n = left.bonds[i + 2]; if (a < 0 || b < 0 || a >= board.Atoms.Count || b >= board.Atoms.Count || n < 1 || !board.Join(board.Atoms[a], board.Atoms[b])) return null;
                for (int k = 1; k < n; k++) if (!board.Tap(board.Bonds[^1])) return null;
            }
            return board;
        }
        private static Dictionary<string, Mol> signs;
        public Mol Known(List<One> group)
        {
            if (!Full(group)) return Mol.None; if (signs == null) { signs = new Dictionary<string, Mol>(); for (int i = 1; i < Kinds; i++) { var one = Of((Mol)i); signs[one.Sign(one.Atoms)] = (Mol)i; } }
            return signs.TryGetValue(Sign(group), out var mol) ? mol : Mol.None;
        }
        /// <summary>How many of a molecule lie on the table.</summary>
        public int Count(Mol mol) => Groups().Count(g => Known(g) == mol);

        // ------------------------------------------------------------ the next move

        public enum Act { Done, Take, Join, More, Cut, Away }
        public struct Move { public Act Act; public Atom Kind; public One A, B; public Bond Bond; }

        /// <summary>The next move towards a goal, from whatever lies here: what is there already is used as far as it fits.</summary>
        public Move Next(params Mol[] goal)
        {
            var aim = Of(goal); var map = Fit(aim, null, null);
            if (map == null)
            {
                foreach (var b in Bonds) if (Fit(aim, b, null) != null) return new Move { Act = Act.Cut, Bond = b }; // Only an atom the goal has no place for is carried away; the others are let go of one by one.
                One spare = null; foreach (var one in Atoms) if (Atoms.Count(a => a.Kind == one.Kind) > aim.Atoms.Count(a => a.Kind == one.Kind)) { spare = one; if (Fit(aim, null, one) != null) break; }
                return spare != null ? new Move { Act = Act.Away, A = spare } : new Move { Act = Act.Cut, Bond = Bonds[Bonds.Count - 1] };
            }
            foreach (var b in aim.Bonds)
            {
                One a = Mine(b.A), c = Mine(b.B); if (a == null || c == null) continue; var have = Between(a, c);
                if (have == null) return new Move { Act = Act.Join, A = a, B = c }; if (have.N < b.N) return new Move { Act = Act.More, Bond = have };
            }
            foreach (var one in aim.Atoms) if (Mine(one) == null) return new Move { Act = Act.Take, Kind = one.Kind }; return default;
            One Mine(One of) { foreach (var pair in map) if (pair.Value == of) return pair.Key; return null; }
        }

        /// <summary>Every atom here gets a place in the goal so that no bond has to be undone; null when there is no such way.</summary>
        private Dictionary<One, One> Fit(AtomBoard aim, Bond without, One less)
        {
            // Neighbours one after another, so a wrong start is noticed early.
            var order = new List<One>(); foreach (var group in Groups().OrderByDescending(g => g.Count)) order.AddRange(group); order.Remove(less); if (order.Count > aim.Atoms.Count) return null;
            var map = new Dictionary<One, One>(); var used = new HashSet<One>(); int tries = 0; return Place(0) ? map : null;
            bool Place(int i)
            {
                if (i == order.Count) return true; if (++tries > 20000) return false; var one = order[i];
                foreach (var spot in aim.Atoms)
                {
                    if (used.Contains(spot) || spot.Kind != one.Kind) continue; bool good = true;
                    foreach (var b in Bonds) if (b != without && b.Has(one) && map.TryGetValue(b.Other(one), out var there)) { var want = aim.Between(spot, there); if (want == null || want.N < b.N) { good = false; break; } }
                    if (!good) continue; map[one] = spot; used.Add(spot); if (Place(i + 1)) return true; map.Remove(one); used.Remove(spot);
                }
                return false;
            }
        }

        // ------------------------------------------------------------ where they lie

        public static float Length(Bond b) => Radius(b.A.Kind) + Radius(b.B.Kind) + (b.N == 1 ? 34 : b.N == 2 ? 28 : 24);
        /// <summary>Pulls everything towards its place: bonds have a length, neighbours an angle, and strangers keep apart.</summary>
        public void Step(Rect room, float give = 0.35f)
        {
            for (int round = 0; round < 4; round++)
            {
                foreach (var b in Bonds) Hold(b.A, b.B, Length(b), give, 0);
                foreach (var one in Atoms)
                {
                    var near = Bonds.Where(b => b.Has(one)).ToList(); if (near.Count is < 2 or > 3) continue;
                    float angle = near.Count == 3 ? 120 : one.Kind == Atom.O ? 106 : one.Kind == Atom.C ? 180 : 118;
                    for (int i = 0; i < near.Count; i++) for (int k = 0; k < i; k++) { float p = Length(near[i]), q = Length(near[k]); Hold(near[i].Other(one), near[k].Other(one), Mathf.Sqrt(p * p + q * q - 2 * p * q * Mathf.Cos(angle * Mathf.Deg2Rad)), give * 0.7f, 0); }
                }
                for (int i = 0; i < Atoms.Count; i++) for (int k = 0; k < i; k++)
                {
                    One a = Atoms[i], b = Atoms[k]; if (Between(a, b) != null) continue; bool kin = Bonds.Exists(x => x.Has(a) && Between(x.Other(a), b) != null), same = kin || Group(a).Contains(b); if (!same && (a.Held || b.Held)) continue;
                    Hold(a, b, Radius(a.Kind) + Radius(b.Kind) + (kin ? 12 : same ? 26 : 46), give * 0.6f, 1);
                }
                foreach (var one in Atoms) if (!one.Held) { float r = Radius(one.Kind) + 6; one.At = new Vector2(Mathf.Clamp(one.At.x, room.xMin + r, room.xMax - r), Mathf.Clamp(one.At.y, room.yMin + r, room.yMax - r)); }
            }
        }
        /// <param name="only">1: only pushes apart.</param>
        private static void Hold(One a, One b, float want, float give, int only)
        {
            var way = b.At - a.At; float far = way.magnitude; if (far < 0.01f) { way = new Vector2(0.3f, 1); far = 1; } if (only == 1 && far >= want) return; var push = way / far * (far - want) * give;
            if (a.Held && b.Held) return; if (a.Held) b.At -= push; else if (b.Held) a.At += push; else { a.At += push / 2; b.At -= push / 2; }
        }
    }
}
