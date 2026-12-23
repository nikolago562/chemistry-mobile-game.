using System;

namespace ChemistryGame
{
    /// <summary>
    /// Mariam's barrel (HANDOFF, Phase 2.3): a float valve set to stop the water at a mark. It earns the same feed tank the
    /// board sells. Buying the tank first withdraws the request, so there is never a second one.
    /// </summary>
    [Serializable]
    public sealed class SaltValve
    {
        public enum Stage { None, Offered, Accepted, Complete, Claimed }
        /// <summary>The mark, how deep the float sinks before it shuts the valve, and how close to the mark is good enough. Shares of the barrel's height.</summary>
        public const float Mark = 0.7f, Draft = 0.1f, Tolerance = 0.05f, Lowest = 0.15f, Highest = 0.95f;

        public Stage stage;
        /// <summary>Where the float hangs on its rod. It starts too high, so the barrel overflows.</summary>
        public float arm = Highest;

        /// <summary>The player has refilled the funnel by hand and does not have the tank yet.</summary>
        public bool Open(SaltLab lab) => stage != Stage.Claimed && lab.portions >= 2 && lab.CanPin(SaltLab.Idea.Tank);
        /// <summary>Where the water stops; over 1 it runs over first.</summary>
        public float Stop => arm + Draft;
        public bool Good => Math.Abs(Stop - Mark) <= Tolerance;

        public void Offer() { if (stage == Stage.None) stage = Stage.Offered; }
        public bool Accept(SaltLab lab) { if (!Open(lab) || stage > Stage.Offered) return false; stage = Stage.Accepted; return true; }
        public bool Finish(SaltLab lab) { if (!Open(lab) || stage != Stage.Accepted || !Good) return false; stage = Stage.Complete; return true; }
        /// <summary>The kit goes to the filter bench. The board gives it free too while it waits, and that is the same claim (SaltLab.Pin).</summary>
        public bool Claim(SaltLab lab) { int free = 0; return stage == Stage.Complete && lab.Pin(SaltLab.Idea.Tank, ref free); }
    }
}
