using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// Phase 9.4: electricity on the plain table. A holder hangs two strips in a beaker; short wires join it to a lamp or a battery on the next
    /// place. Everything joined is one loop. Strengths and speeds are changed for play.
    /// </summary>
    public sealed partial class GlassTable
    {
        /// <summary>What hangs in a clip; an empty clip is the holder's own carbon rod.</summary>
        public enum Metal { None, Zinc, Copper, Key }
        public const float CoatEnough = 2.2f, KeyEnough = 3, LitEnough = 0.3f, Rough = 2.6f;

        public static Metal MetalOf(Stuff stuff) => stuff switch { Stuff.Zinc => Metal.Zinc, Stuff.Plate => Metal.Copper, Stuff.Key => Metal.Key, _ => Metal.None };
        public static bool Hangs(Stuff stuff) => MetalOf(stuff) != Metal.None;
        /// <summary>Nothing can be poured into these.</summary>
        public static bool Shut(Piece piece) => piece is Piece.Cooler or Piece.Battery or Piece.Lamp;

        // ------------------------------------------------------------ strips

        public bool Hang(Stuff stuff, int at)
        {
            if (at < 0 || at >= places.Length || !Hangs(stuff) || !places[at].clips) return false; var p = places[at]; if (p.minus != Metal.None && p.plus != Metal.None) return false;
            if (lab != null && From(stuff) != Recipe.None && lab.Use(stuff, 1) < 1) return false;
            if (p.minus == Metal.None) p.minus = MetalOf(stuff); else p.plus = MetalOf(stuff); p.coat = p.rough = 0; return true;
        }
        /// <summary>The two strips change places.</summary>
        public bool Swap(int at) { var p = places[at]; if (!p.clips || p.minus == p.plus) return false; (p.minus, p.plus) = (p.plus, p.minus); p.rough = 0; return true; }
        /// <summary>The strips come off. Copper that was not used up goes back to the shelf.</summary>
        private void Unhang(int at, bool used = false)
        {
            var p = places[at]; if (!used && lab != null) foreach (var one in new[] { p.minus, p.plus }) if (one == Metal.Copper) lab.Keep(Recipe.Metal, false);
            p.minus = p.plus = Metal.None; p.coat = p.rough = p.lit = 0;
        }

        // ------------------------------------------------------------ the loop

        public bool Electric(int at) => at >= 0 && at < places.Length && (places[at].vessel is Piece.Battery or Piece.Lamp || places[at].vessel == Piece.Beaker && places[at].clips);
        /// <summary>A wire, not a tube, belongs between these two.</summary>
        public bool Wire(int gap) => Electric(gap) && Electric(gap + 1);
        /// <summary>The first and the last place of the loop that a place belongs to.</summary>
        public (int from, int to) Loop(int at)
        {
            int a = at, b = at; if (!Electric(at)) return (at, at); while (a > 0 && tubes[a - 1] && Wire(a - 1)) a--; while (b < tubes.Length && tubes[b] && Wire(b)) b++; return (a, b);
        }
        public bool Holds(int at, Piece piece) { var (a, b) = Loop(at); for (int i = a; i <= b; i++) if (places[i].vessel == piece) return true; return false; }
        /// <summary>How well a liquid carries current, 0 to 1: pure water hardly does, dissolved salts do.</summary>
        public static float Carries(GlassMix m) => m.Liquid < 8 ? 0 : Mathf.Clamp01((Mathf.Min(m.salt, 0.36f * m.water) + 0.8f * m.soda + 0.7f * m.copper + 0.3f * m.acid + 0.5f * m.left + m.lime) / m.Liquid / 0.1f);
        /// <summary>Two different metals push; the same ones do not.</summary>
        public static float Push(Place p) => p.minus == p.plus ? 0 : p.minus == Metal.Zinc || p.plus == Metal.Zinc ? 1 : p.minus == Metal.Key || p.plus == Metal.Key ? 0.4f : 0;
        private float Current(int a, int b)
        {
            if (a == b) return 0; float volts = 0, own = 0, against = 0; bool battery = false;
            for (int i = a; i <= b; i++)
            {
                var p = places[i]; if (p.vessel == Piece.Battery) { volts += 3; against += 0.2f; battery = true; continue; } if (p.vessel == Piece.Lamp) { against += 1; continue; }
                float carries = Carries(p.mix); if (carries < 0.02f) return 0; against += 0.25f + 0.25f / carries; own += Push(p);
            }
            return (battery ? volts : own) / against;
        }
        /// <summary>How brightly a lamp burns, 0 to 1.</summary>
        public float Shine(int at) => places[at].vessel == Piece.Lamp ? Mathf.Clamp01(places[at].flow / 1.2f) : 0;
        /// <summary>A stronger battery works faster; it does not push harder, so nothing spoils sooner.</summary>
        public float Power => 1 + 0.4f * Grade(GlassLab.Upgrade.Battery);

        private void Electricity(float dt)
        {
            for (int a = 0; a < places.Length; a++)
            {
                places[a].flow = 0; if (!Electric(a)) continue; int b = Loop(a).to; float flow = Current(a, b); bool battery = Holds(a, Piece.Battery), lamp = Holds(a, Piece.Lamp);
                for (int i = a; i <= b; i++)
                {
                    var p = places[i]; p.flow = flow; if (p.vessel != Piece.Beaker) continue;
                    p.lit = !battery && lamp && flow / 1.2f >= LitEnough && Push(p) >= 1 && p.mix.copper < 0.3f ? Mathf.Min(3, p.lit + dt) : 0; if (battery && flow > 0) Driven(p, i, flow, dt);
                }
                a = b;
            }
            // Zinc needs no battery: copper leaves the water for it.
            foreach (var p in places)
            {
                if (!p.clips || p.vessel != Piece.Beaker || p.minus != Metal.Zinc && p.plus != Metal.Zinc || p.mix.copper < 0.02f || p.mix.water < 5) continue;
                float gone = Mathf.Min(p.mix.copper, (0.25f + 0.1f * p.mix.copper) * dt); p.mix.copper -= gone; p.mix.left += gone * 0.6f; p.coat += gone / 4;
            }
        }

        /// <summary>What a battery's current does in a beaker: copper goes to the minus side; without copper, water is split.</summary>
        private void Driven(Place p, int at, float flow, float dt)
        {
            if (p.mix.copper > 0.3f)
            {
                bool wrong = p.plus == Metal.Key && p.minus != Metal.Key, hard = p.minus == Metal.Key && flow > Rough;
                p.rough = wrong || hard ? p.rough + dt / 2.5f : Mathf.Max(0, p.rough - dt);
                if (p.rough >= 1) { p.rough = 0; if (hard) p.coat = 0; Cut(at); Tell(wrong ? Mishap.Backward : Mishap.Burnt, at); return; }
                if (p.minus == Metal.Key && !hard) p.coat += 0.15f * flow * Power * dt; if (p.plus != Metal.Copper) { float gone = Mathf.Min(p.mix.copper, 0.3f * flow * dt); p.mix.copper -= gone; p.mix.left += gone; } return;
            }
            float gas = 2 * flow * Power * dt; p.mix.water = Mathf.Max(0, p.mix.water - gas * 0.01f);
            foreach (int side in new[] { at - 1, at }) if (side >= 0 && side < tubes.Length && tubes[side] && !Wire(side)) { var jar = places[side == at ? at + 1 : at - 1]; if (jar.vessel == Piece.Jar) jar.light = Mathf.Min(JarHolds, jar.light + gas); }
            if (p.mix.salt > 1.2f && p.plus == Metal.None && (p.fume += flow * dt) > 8) { p.fume = -60; Tell(Mishap.Pool, at); }
        }
        /// <summary>A wire jumps off.</summary>
        private void Cut(int at) { if (at > 0 && tubes[at - 1] && Wire(at - 1)) tubes[at - 1] = false; else if (at < tubes.Length && Wire(at)) tubes[at] = false; }

        /// <summary>What a beaker under the holder has become.</summary>
        private Recipe Made(int at)
        {
            var p = places[at]; var m = p.mix; if (p.vessel != Piece.Beaker) return Recipe.None;
            if (p.lit >= 2) return Recipe.Cell; if (p.minus == Metal.Key && p.coat >= KeyEnough) return Recipe.Key;
            return (p.minus == Metal.Zinc || p.plus == Metal.Zinc) && p.coat >= CoatEnough ? Recipe.Metal : Recipe.None;
        }
        /// <summary>Beakers of one loop that together are the battery.</summary>
        private int Cells(int at) { int n = 0; var (a, b) = Loop(at); for (int i = a; i <= b; i++) if (places[i].lit >= 2) n++; return Mathf.Max(1, n); }

        // ------------------------------------------------------------ the double table

        /// <summary>A second table is set against the first: ten places in one row.</summary>
        public void Widen() { wide = true; Fit(); }
        private void Fit()
        {
            int size = wide ? 2 * Places : Places; places ??= new Place[0]; tubes ??= new bool[0]; System.Array.Resize(ref places, size); System.Array.Resize(ref tubes, size - 1); for (int i = 0; i < size; i++) places[i] ??= new Place();
        }
    }
}
