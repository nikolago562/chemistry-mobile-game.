using System;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// Chapter 7.5: the hub on the exhibition stage, in three short stages: fit the cast outlet, set two lines apart, point at what the
    /// vessels did. Each ends with a line about what was just seen. A mistake repeats only its own stage.
    /// </summary>
    public sealed partial class Workshop
    {
        /// <summary>The player's own lines, as they are piped now; where one is missing, a bench the hub usually serves.</summary>
        public Kind[] ShownLines()
        {
            var hub = tables.Find(t => t.kind == Kind.Hub); var all = new Kind[MostOutlets]; var usual = new[] { Kind.Mold, Kind.Dish, Kind.Reactor }; var known = new bool[MostOutlets];
            for (int i = 0; i < MostOutlets; i++) if (hub != null && From(hub, i) is Pipe pipe && At(pipe.to) is Table to) { all[i] = to.kind; known[i] = true; }
            for (int i = 0; i < MostOutlets; i++)
            {
                if (known[i]) continue;
                foreach (var kind in usual) { bool used = false; for (int k = 0; k < MostOutlets; k++) used |= known[k] && all[k] == kind; if (!used) { all[i] = kind; known[i] = true; break; } }
            }
            return all;
        }
        /// <summary>The wheels as the player left them in the lab, but never shut or in the splashing part, so the stage starts with three calm lines.</summary>
        public float[] ShownFlow()
        {
            var hub = tables.Find(t => t.kind == Kind.Hub); var all = new float[MostOutlets];
            for (int i = 0; i < MostOutlets; i++) all[i] = hub == null || hub.flow[i] <= 0 ? 0.5f : Mathf.Clamp(hub.flow[i], 0.15f, 0.75f);
            return all;
        }

        /// <summary>Not saved, like <see cref="Demo"/>: leaving in the middle starts it afresh, and nothing is lost or paid.</summary>
        public sealed class HubDemo
        {
            public const int Fit = 0, Set = 1, Fill = 2, Stages = 3;
            /// <summary>A wheel further open than this splashes over its vessel; two lines have to be this far apart to be told apart.</summary>
            public const float Splash = 0.85f, Apart = 0.25f;
            private const float SplashSeconds = 0.6f;
            public enum Trouble { None, Shut, TooMany, Alike }

            public int stage;
            /// <summary>Wheels and vessels of the three lines, and how far what the last action set off has come.</summary>
            public readonly float[] flow, level = new float[MostOutlets];
            public float run;
            /// <summary>The stage's action is made; the full vessel was pointed at; everything is told.</summary>
            public bool acted, pointed, done;
            /// <summary>The line that splashed, or -1.</summary>
            public int splashed = -1;
            /// <summary>This stage's lines that did not fit, as bits; line 0 is the one that does.</summary>
            public int wrong;
            private readonly Func<float, float> rate;
            private float over;

            public HubDemo(Workshop shop) { flow = shop.ShownFlow(); rate = shop.LineRate; }

            private float RunSeconds => stage == Fill ? 4 : 2.2f;
            private bool Seen => acted && run >= 1 && !done;
            public bool Points => Seen && stage == Fill && !pointed;
            public bool Asks => Seen && (stage != Fill || pointed);
            public bool Fitted => stage > Fit || acted;
            /// <summary>Water moves here: always on the first two lines, on the third once its outlet is on, and in the last stage only while the supply is open.</summary>
            public bool Runs(int side) => flow[side] > 0 && splashed != side && (side < 2 || Fitted) && (stage < Fill || acted && run < 1);
            /// <summary>The line with the most water.</summary>
            public int Strong { get { int best = 0; for (int i = 1; i < flow.Length; i++) if (flow[i] > flow[best]) best = i; return best; } }

            public bool Mount() { if (stage != Fit || acted) return false; return acted = true; }
            public bool Turn(int side, float to) { if (stage != Set || acted || splashed >= 0) return false; flow[side] = to < 0.04f ? 0 : Mathf.Clamp01(to); return true; }
            /// <summary>Only the line that splashed is turned down; the others stay as the player set them.</summary>
            public bool Wipe() { if (splashed < 0) return false; flow[splashed] = 0.5f; splashed = -1; over = 0; return true; }
            /// <summary>What keeps the two lines from being a comparison.</summary>
            public Trouble Look()
            {
                int open = 0; float most = 0, least = 1; foreach (float one in flow) if (one > 0) { open++; most = Mathf.Max(most, one); least = Mathf.Min(least, one); }
                return open < 2 ? Trouble.Shut : open > 2 ? Trouble.TooMany : most - least < Apart ? Trouble.Alike : Trouble.None;
            }
            public bool Ready() { if (stage != Set || acted || splashed >= 0 || Look() != Trouble.None) return false; return acted = true; }
            public bool Open() { if (stage != Fill || acted) return false; return acted = true; }
            /// <summary>The vessel that filled first; a wrong one is looked at again from the start.</summary>
            public bool Point(int side) { if (!Points) return false; if (side == Strong) return pointed = true; Again(); return false; }

            public void Step(float dt)
            {
                if (stage == Set && !acted && splashed < 0)
                {
                    int side = Strong; over = flow[side] > Splash ? over + dt : 0; if (over > SplashSeconds) splashed = side; // turning past it on the way is no harm
                }
                if (!acted) return;
                run = Mathf.Min(1, run + dt / RunSeconds);
                if (stage == Fill) { float most = rate(flow[Strong]); for (int i = 0; i < level.Length; i++) level[i] = most <= 0 ? 0 : run * rate(flow[i]) / most; }
            }
            public bool Say(int line)
            {
                if (!Asks || (wrong & 1 << line) != 0) return false;
                if (line != 0) { wrong |= 1 << line; Again(); return false; }
                if (stage == Fill) return done = true;
                stage++; acted = false; run = 0; wrong = 0;
                return true;
            }
            private void Again() { run = 0; Array.Clear(level, 0, level.Length); }
        }
    }
}
