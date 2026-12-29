using System;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// Chapter 7.3: a soil kit goes up to the greenhouse, two spots give a labelled sample each, and the same water through both shows which
    /// one keeps it. Neither is better: thirsty loofah and a dandelion's root want different ones, so the finding is used at every sowing.
    /// </summary>
    public sealed partial class Workshop
    {
        /// <summary>The two soils, also as bits: light by the window, dark by the rain barrel.</summary>
        public const int Light = 1, Dark = 2, Soils = Light | Dark;
        /// <summary>Grams of water poured on each sample, and how long a test takes.</summary>
        public const float SoilWater = 50, SoilSeconds = 7;

        /// <summary>The kit is with the player. It is used up when both its tubes are full.</summary>
        public bool kit;
        /// <summary>Spots sampled, samples in the funnels and soils tested, as bits; and what the crop was sown in, 0 for the pot's own soil.</summary>
        public int dug, racked, known, bed;
        /// <summary>The test that is running: 0 not begun, 1 done.</summary>
        [NonSerialized] public float soaking;

        public bool Sample(int soil) => (dug & ~racked & soil) != 0;
        /// <summary>Something of the kit is with the player.</summary>
        public bool KitOut => kit || Sample(Soils);
        public static Item TubeOf(int soil) => soil == Light ? Item.LightSoil : Item.DarkSoil;

        public bool TakeKit() { if (!Calls || kit || dug == Soils) return false; kit = true; Hold(Item.Kit); return true; }
        public bool Dig(int soil)
        {
            if (!kit || soil != Light && soil != Dark || (dug & soil) != 0) return false;
            dug |= soil; if (dug == Soils) kit = false; // its slot is free for the sample
            Hold(TubeOf(soil));
            return true;
        }
        private void Hold(Item item) { if (Stow(item)) Select(Array.IndexOf(slots, item)); }

        /// <summary>Only the sample in hand goes into its funnel.</summary>
        public bool Rack(int soil)
        {
            if (!Sample(soil) || Holding != TubeOf(soil)) return false;
            racked |= soil; soaking = 0;
            return true;
        }
        public bool Soaking => soaking > 0 && soaking < 1;
        public bool Water() { if (racked == 0 || Soaking) return false; soaking = 0.0001f; return true; }
        /// <summary>True in the moment the test ends.</summary>
        public bool StepSoil(float dt) { if (!Soaking) return false; soaking = Mathf.Min(1, soaking + dt / SoilSeconds); if (soaking < 1) return false; known |= racked; return true; }
        /// <summary>What has run through: water falls quickly between coarse grains, and dark, crumbly soil holds most of it.</summary>
        public static float Drained(int soil, float time) => soil == Light ? 42 * Mathf.SmoothStep(0, 1, time / 0.35f) : 18 * Mathf.SmoothStep(0, 1, time);
        public static int Keeps(int soil) => Mathf.RoundToInt(SoilWater - Drained(soil, 1));

        public static bool Suits(int crop, int soil) => crop == Loofah && soil == Dark || crop == Rubber && soil == Light;

        private Hint SoilHint => !Calls || known == Soils ? Hint.None : dug == Soils ? Hint.Soil : kit ? Hint.Dig : Hint.Kit;

        private void SettleSoil()
        {
            dug &= Soils; racked &= dug; known &= racked; kit &= dug != Soils; bed = bed is Light or Dark ? bed : 0;
            if (!Enum.IsDefined(typeof(Aim), plan)) plan = Aim.None;
        }

        // ------------------------------------------------------------ the main project and one other

        /// <summary>Only add at the end: the number is in the save.</summary>
        public enum Aim { None, Hub, Planter, Stand, Switch, Soil, Rubber }
        /// <summary>What the player chose to do first; while it has nothing to do, the usual order holds.</summary>
        public Aim plan;
        /// <summary>The note is folded away, and the teacher is quiet about projects.</summary>
        public bool planShut;
        /// <summary>Several projects are open from the first gas on.</summary>
        public bool PlansOpen => Calls && Lead != Aim.None && (found & Fitted) != 0 && taken > 0;

        /// <summary>The next step of a project, or none when it is done, not there yet or only waits.</summary>
        public Hint StepOf(Aim which) => which switch
        {
            Aim.Hub => HubCalls && !shared ? HubHint : Hint.None,
            Aim.Planter => PlanterLeads ? PlanterHint : Hint.None,
            Aim.Stand => !built ? walked != 0 && !piped && holders == 0 && jars == 0 ? Hint.Through : Hint.Build : notes != 0 ? Hint.None : noticed == 0 ? Hint.Compare : Hint.Plate,
            Aim.Switch => built && notes != 0 ? SwitchHint : Hint.None,
            Aim.Soil => SoilHint,
            Aim.Rubber => RubberHint,
            _ => Hint.None,
        };
        public Aim Lead
        {
            get
            {
                if (StepOf(plan) != Hint.None) return plan;
                if (HubLeads) return Aim.Hub;
                for (var at = Aim.Planter; at <= Aim.Rubber; at++) if (StepOf(at) != Hint.None) return at;
                return Aim.None;
            }
        }
        /// <summary>One other project with something to do now. The newest room comes first, then the trip outside, and one that only waits comes last.</summary>
        public Aim Other
        {
            get
            {
                Aim lead = Lead, waits = Aim.None;
                foreach (var at in new[] { Aim.Rubber, Aim.Soil, Aim.Hub, Aim.Planter, Aim.Stand, Aim.Switch })
                {
                    var step = StepOf(at); if (at == lead || step == Hint.None) continue;
                    if (step != Hint.Release) return at;
                    if (waits == Aim.None) waits = at;
                }
                return waits;
            }
        }
    }
}
