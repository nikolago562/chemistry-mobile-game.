using System;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// Chapter 7.4: the same rubber baked with no, a little or a lot of sulfur. Long chains slide past each other; sulfur ties them together
    /// (vulcanization), so a little makes rubber spring back and a lot makes it hard, as in ebonite. The molecular room shows it on real bands
    /// and on a model, and the player then bakes the hub's seal: only one that springs back stays tight at full flow.
    /// </summary>
    public sealed partial class Workshop
    {
        public const string Chamber = "molecules";
        /// <summary>What came out of the oven; the spoons of sulfur are one less. The number is in the save.</summary>
        public const int Raw = 1, Springy = 2, Ebonite = 3;
        public const float BakeSeconds = 6, HoldSeconds = 1;
        /// <summary>Places for a sulfur bridge in the model, and how many still let the chains stretch.</summary>
        public const int BridgeSpots = 6, FewBridges = 3;

        /// <summary>Sample bands made, and those once stretched and let go, as bits (1 &lt;&lt; what).</summary>
        public int bands, pulled;
        /// <summary>The bands in the chamber's two clamps, 0 for an empty one.</summary>
        public int[] clamps = new int[2];
        /// <summary>In the oven: what, whether it is a seal, and how far.</summary>
        public int baking;
        public bool sealing;
        public float baked;
        /// <summary>The seal the player carries, and the one in the hub.</summary>
        public int gasket, hubSeal;
        /// <summary>The model was stretched with bridges that brought its chains back.</summary>
        public bool modelled, chamberSeen;
        /// <summary>Science animations that have played once, as bits; from then on they are replayed only on request.</summary>
        public int clips;

        /// <summary>The room opens once the hub has fed three lines.</summary>
        public bool ChamberCalls => shared;
        private static bool Baked(int what) => what is Raw or Springy or Ebonite;
        public bool Band(int what) => Baked(what) && (bands & 1 << what) != 0 && Array.IndexOf(clamps, what) < 0;
        public bool Pulled(int what) => (pulled & 1 << what) != 0;
        /// <summary>Two different bands were compared, and the model was tried: now the player can choose a seal.</summary>
        public bool Compared => modelled && (pulled & pulled - 1) != 0;

        public static Item BandOf(int what) => Item.RawBand + what - Raw;
        public static bool IsBand(Item item) => item is Item.RawBand or Item.SpringyBand or Item.HardBand;
        public static int WhatBand(Item item) => IsBand(item) ? item - Item.RawBand + Raw : 0;

        public bool CanBake(int what, bool seal) => ChamberCalls && baking == 0 && Baked(what) && (seal ? Compared && gasket == 0 && hubSeal != what : (bands & 1 << what) == 0);
        public bool Bake(int what, bool seal) { if (!CanBake(what, seal)) return false; baking = what; sealing = seal; baked = 0; return true; }
        public bool Ready => baking != 0 && baked >= 1;
        private void StepOven(float dt) { if (baking != 0) baked = Mathf.Min(1, baked + dt / BakeSeconds); }
        public bool TakeOut()
        {
            if (!Ready) return false;
            var item = sealing ? Item.Gasket : BandOf(baking);
            if (sealing) gasket = baking; else bands |= 1 << baking;
            baking = 0; baked = 0; sealing = false; Hold(item);
            return true;
        }

        /// <summary>The band in hand goes into an empty clamp, or takes the place of the one pulled already.</summary>
        public bool Clamp()
        {
            int what = WhatBand(Holding); if (what == 0) return false;
            int at = Array.IndexOf(clamps, 0); if (at < 0) at = Pulled(clamps[1]) || !Pulled(clamps[0]) ? 1 : 0;
            int back = clamps[at]; clamps[at] = what; if (back != 0) Hold(BandOf(back));
            return true;
        }
        /// <summary>Stretched, held for a moment and let go: each band shows what it is.</summary>
        public bool LetGo() { int was = pulled; foreach (int what in clamps) if (what != 0) pulled |= 1 << what; return pulled != was; }
        public static int LikeModel(int bridges) => bridges <= 0 ? Raw : bridges <= FewBridges ? Springy : Ebonite;
        /// <summary>How much longer a band is while pulled, and how much of that stays after it was held.</summary>
        public static float Stretch(int what, float pull) => pull * (what == Ebonite ? 0.06f : 1.1f);
        public static float Stays(int what) => what == Raw ? 0.6f : 0;

        public bool FitSeal() { if (gasket == 0 || Holding != Item.Gasket) return false; hubSeal = gasket; gasket = 0; return true; }
        /// <summary>A hub line's grams a second. With a seal that springs back the last quarter of the wheel opens further; a gentle setting stays as it was.</summary>
        public float LineRate(float flow) => ValveRate * (hubSeal == Springy && flow > 0.75f ? flow + (flow - 0.75f) * 2 : flow);

        public bool FirstClip(int clip) { if ((clips & 1 << clip) != 0) return false; clips |= 1 << clip; return true; }
        public bool HasClip(int clip) => (clips & 1 << clip) != 0;

        private Hint RubberHint
        {
            get
            {
                if (!ChamberCalls || hubSeal == Springy) return Hint.None;
                if (gasket != 0) return Count(Kind.Hub) == 0 ? Hint.Hub : Hint.Refit;
                if (Compared) return Hint.Gasket;
                return baking != 0 || (bands & bands - 1) == 0 ? Hint.Bake : Hint.Chamber;
            }
        }

        private void SettleRubber()
        {
            const int all = 1 << Raw | 1 << Springy | 1 << Ebonite;
            bands &= all; if (clamps == null || clamps.Length != 2) clamps = new int[2];
            for (int i = 0; i < 2; i++) if (!Baked(clamps[i]) || (bands & 1 << clamps[i]) == 0 || i == 1 && clamps[0] == clamps[1]) clamps[i] = 0;
            pulled &= bands; baking = Baked(baking) ? baking : 0; baked = baking == 0 ? 0 : Mathf.Clamp01(baked); sealing &= baking != 0;
            gasket = Baked(gasket) ? gasket : 0; hubSeal = Baked(hubSeal) ? hubSeal : 0;
        }
    }
}
