using System;
using UnityEngine;
using Stage = ChemistryGame.SaltValve.Stage;

namespace ChemistryGame
{
    /// <summary>A paper strip with room for two dots of ink. How far the water has climbed says everything else about it.</summary>
    [Serializable]
    public sealed class InkStrip
    {
        public int left = -1, right = -1;
        /// <summary>Share of the paper the water has climbed.</summary>
        public float front;
        public bool wet;

        public bool Dotted => left >= 0;
        public bool Good => Mathf.Abs(front - SaltInk.Mark) <= SaltInk.Tolerance;
        /// <summary>The water passed the mark and the colours have run.</summary>
        public bool Over => front > SaltInk.Mark + SaltInk.Tolerance;

        /// <summary>Dots go on dry paper; a third one replaces the second.</summary>
        public bool Dot(int ink)
        {
            if (wet || front > 0 || left == ink || right == ink) return false;
            if (left < 0) left = ink; else right = ink;
            return true;
        }
        /// <summary>A strip taken out too early can go back in.</summary>
        public bool Dip() { if (wet || !Dotted || front >= SaltInk.Mark - SaltInk.Tolerance) return false; return wet = true; }
        public bool Pull() { if (!wet) return false; wet = false; return true; }

        /// <summary>Water climbs paper ever more slowly: the height grows with the square root of time.</summary>
        /// <param name="seconds">Time to the mark.</param>
        public void Step(float dt, float seconds, bool lift)
        {
            if (!wet) return;
            front = Mathf.Min(1, Mathf.Sqrt(front * front + dt * SaltInk.Mark * SaltInk.Mark / seconds));
            if (lift && front >= SaltInk.Mark) { front = SaltInk.Mark; wet = false; }
        }
    }

    /// <summary>
    /// Ana's inks (HANDOFF, Phase 2.4): look-alike inks separated on paper and compared with a reference. Her first request is
    /// tried at school and earns the bench; the second is done at home, where the strip climbs unattended, and earns the lift.
    /// </summary>
    [Serializable]
    public sealed class SaltInk
    {
        public const float Mark = 0.85f, Tolerance = 0.06f, SchoolSeconds = 6, HomeSeconds = 25;

        /// <summary>Colour and climb of each pigment, relative to the water (simplified). No two climb alike, so a pattern reads without colour.</summary>
        public static readonly (Color32 color, float climb)[] Pigments =
        {
            (new Color32(40, 156, 150, 255), 0.2f), (new Color32(62, 92, 208, 255), 0.35f), (new Color32(146, 70, 180, 255), 0.5f),
            (new Color32(214, 52, 66, 255), 0.64f), (new Color32(238, 134, 44, 255), 0.78f), (new Color32(236, 200, 40, 255), 0.92f),
        };
        private static readonly Color32 Black = new Color32(40, 40, 50, 255), Brown = new Color32(104, 64, 40, 255), Green = new Color32(36, 98, 66, 255), Violet = new Color32(84, 44, 120, 255);
        /// <summary>Inks that look the same in the bottle, the pigments in each, and which one made the reference.</summary>
        private static readonly (Color32 look, int[][] inks, int answer)[] Sets =
        {
            (Black, new[] { new[] { 1, 3, 5 }, new[] { 0, 2, 4 } }, 1),
            (Brown, new[] { new[] { 1, 3, 5 }, new[] { 1, 4, 5 }, new[] { 0, 3, 5 } }, 2),
            (Green, new[] { new[] { 1, 5 }, new[] { 0, 5 }, new[] { 0, 1, 5 } }, 0),
            (Violet, new[] { new[] { 1, 3 }, new[] { 2 }, new[] { 2, 3 } }, 2),
            (Black, new[] { new[] { 0, 2, 4 }, new[] { 0, 3, 4 }, new[] { 1, 2, 4 } }, 1),
            (Brown, new[] { new[] { 0, 3, 4 }, new[] { 0, 3, 5 }, new[] { 1, 4, 5 } }, 2),
        };
        public static Color32 Look(int round) => Sets[round % Sets.Length].look;
        public static int[][] Inks(int round) => Sets[round % Sets.Length].inks;
        /// <summary>The sets come round again with another answer.</summary>
        public static int Answer(int round) => (Sets[round % Sets.Length].answer + round / Sets.Length) % Inks(round).Length;

        /// <summary>The two requests: the bench for a first match at school, the lift for one at home.</summary>
        public Stage bench, help;
        /// <summary>The lift is mounted.</summary>
        public bool lift;
        /// <summary>References matched so far; it is also the set now on the table.</summary>
        public int matched;
        /// <summary>The strip at home.</summary>
        public InkStrip strip = new InkStrip();

        public bool Home => bench == Stage.Claimed;
        /// <summary>The request Ana is on.</summary>
        public ref Stage Now => ref (Home ? ref help : ref bench);
        /// <summary>First her picture hangs and needs its title; the second request waits until the player has used the bench at home.</summary>
        public bool Open(SaltLab lab) => lab.OldLab && lab.school.pictures > 0 && Now != Stage.Claimed && (!Home || matched >= 2);

        public void Offer() { if (Now == Stage.None) Now = Stage.Offered; }
        public bool Accept(SaltLab lab) { if (!Open(lab) || Now > Stage.Offered) return false; Now = Stage.Accepted; return true; }
        public bool Claim() { if (Now != Stage.Complete) return false; Now = Stage.Claimed; return true; }
        public bool Mount() { if (help != Stage.Claimed || lift) return false; return lift = true; }

        /// <summary>Names the ink that made the reference. Only a strip that can be read counts, and a wrong name costs nothing.</summary>
        public bool Match(int ink, InkStrip read)
        {
            if (read.wet || !read.Good || ink != Answer(matched)) return false;
            matched++; strip = new InkStrip();
            if (Now == Stage.Accepted) Now = Stage.Complete;
            return true;
        }
    }
}
