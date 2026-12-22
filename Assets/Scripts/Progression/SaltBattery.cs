using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChemistryGame
{
    public enum Metal { None, Magnesium, Zinc, Iron, Copper }

    /// <summary>One cup of the battery: two strips hanging in a liquid, and how much of each strip is left (1: new).</summary>
    [Serializable]
    public sealed class SaltCup
    {
        public const float Capacity = 34; // one filtered portion fills all three
        public Metal left, right;
        public float leftLife = 1, rightLife = 1;
        public SaltMix mix = new SaltMix();
        /// <summary>A cup with nothing in it is not part of the circuit: the wire runs past it.</summary>
        public bool Used => left != Metal.None || right != Metal.None || mix.water > 0.5f;
        public bool Worn => left != Metal.None && leftLife <= 0 || right != Metal.None && rightLife <= 0;
        /// <summary>Salt dissolved in the cup's water. Sand does not matter.</summary>
        public float Strength => mix.water > 0.5f ? Mathf.Min(mix.salt / mix.water, SaltMix.Solubility) : 0;
        public float Volts => SaltBattery.Potential(right) - SaltBattery.Potential(left);
    }

    /// <summary>A lamp circuit the player named and kept: two letters per cup, left strip then right.</summary>
    [Serializable]
    public sealed class SaltDesign { public string name, metals; public float volts; }

    /// <summary>
    /// The lamp bench. Nothing here knows a right answer: every arrangement follows from three rules. A cup's voltage is the
    /// difference between its two metals in salt water, cups in a row add up (or cancel when turned around), and the salt
    /// decides how easily the current passes. Reviewed in HANDOFF, Phase 6.
    /// </summary>
    [Serializable]
    public sealed class SaltBattery
    {
        public enum State { Nothing, NoStrip, NoWater, Worn, SwitchedOff, SameMetals, Reversed, Weak, NoSalt, Lit }
        /// <summary>A red light-emitting diode starts at about this many volts.</summary>
        public const float LampVolts = 1.7f, MaxVolts = 4;
        /// <summary>Seconds of full light one strip gives, and how long magnesium lasts in salt water even with the lamp off.</summary>
        private const float Life = 1500, MagnesiumLife = 900, MagnesiumIdle = 1800;
        public const int MaxDesigns = 3;

        public SaltCup[] cups = { new SaltCup(), new SaltCup(), new SaltCup() };
        public bool closed = true, worked;
        public List<SaltDesign> designs = new List<SaltDesign>();

        /// <summary>Rounded rest potentials in sea water against a calomel electrode: the galvanic series.</summary>
        public static float Potential(Metal metal) => metal switch { Metal.Magnesium => -1.6f, Metal.Zinc => -1.0f, Metal.Iron => -0.6f, Metal.Copper => -0.3f, _ => 0 };

        /// <summary>What the voltmeter shows: 0 while the row is broken.</summary>
        public float Volts { get { float sum = 0; foreach (var cup in cups) { if (!cup.Used) continue; if (Gap(cup) != State.Lit) return 0; sum += cup.Volts; } return sum; } }

        private static State Gap(SaltCup cup) => cup.left == Metal.None || cup.right == Metal.None ? State.NoStrip : cup.mix.water <= 0.5f ? State.NoWater : cup.Worn ? State.Worn : State.Lit;

        /// <summary>0 dark to 1 full light.</summary>
        public float Brightness
        {
            get
            {
                float volts = Volts, resistance = 0.3f; // the lamp's own
                if (!closed || volts <= LampVolts) return 0; // a diode: nothing backwards, nothing below its start
                foreach (var cup in cups)
                {
                    if (!cup.Used) continue;
                    if (cup.Strength < 0.005f) return 0; // tap water: far too little current to see
                    resistance += 0.02f / cup.Strength;
                }
                return Mathf.Clamp01((volts - LampVolts) / resistance);
            }
        }
        public bool Lit => Brightness > 0.03f;

        /// <summary>The first thing that keeps the lamp dark, and the cup it is about (-1: the whole row).</summary>
        public State Look(out int cup)
        {
            cup = -1;
            bool any = false;
            for (int i = 0; i < cups.Length; i++)
            {
                if (!cups[i].Used) continue;
                any = true;
                var gap = Gap(cups[i]);
                if (gap != State.Lit) { cup = i; return gap; }
            }
            if (!any) return State.Nothing;
            if (!closed) return State.SwitchedOff;
            float volts = Volts;
            if (volts < -0.05f) return State.Reversed;
            for (int i = 0; i < cups.Length; i++) if (cups[i].Used && cups[i].left == cups[i].right) { cup = i; if (volts <= LampVolts) return State.SameMetals; }
            cup = -1;
            if (volts <= LampVolts) return State.Weak;
            for (int i = 0; i < cups.Length; i++) if (cups[i].Used && cups[i].Strength < 0.005f) { cup = i; return State.NoSalt; }
            return Lit ? State.Lit : State.Weak;
        }

        public void Step(float dt)
        {
            float light = Brightness;
            if (light > 0.03f) worked = true;
            foreach (var cup in cups)
            {
                if (cup.mix.water <= 0.5f) continue;
                // The more active metal of the pair is the one that dissolves.
                // shortcut: a cup turned against the others wears the same strip, upgrade if reversed cups become a puzzle.
                if (light > 0 && cup.left != cup.right)
                {
                    if (Potential(cup.left) < Potential(cup.right)) cup.leftLife -= Use(cup.left, light, dt); else cup.rightLife -= Use(cup.right, light, dt);
                }
                if (cup.Strength > 0.005f)
                {
                    if (cup.left == Metal.Magnesium) cup.leftLife -= dt / MagnesiumIdle;
                    if (cup.right == Metal.Magnesium) cup.rightLife -= dt / MagnesiumIdle;
                }
                cup.leftLife = Mathf.Max(0, cup.leftLife); cup.rightLife = Mathf.Max(0, cup.rightLife);
            }
        }
        private static float Use(Metal metal, float light, float dt) => light * dt / (metal == Metal.Magnesium ? MagnesiumLife : Life);

        /// <summary>A new strip replaces whatever hangs there.</summary>
        public bool Put(int cup, bool right, Metal metal)
        {
            var c = cups[cup];
            if ((right ? c.right : c.left) == metal && (right ? c.rightLife : c.leftLife) > 0.99f) return false;
            if (right) { c.right = metal; c.rightLife = 1; } else { c.left = metal; c.leftLife = 1; }
            return true;
        }
        public bool TakeStrip(int cup, bool right) => (right ? cups[cup].right : cups[cup].left) != Metal.None && Put(cup, right, Metal.None);

        // ------------------------------------------------------------ saved designs

        private const string Letters = "-MZFC";
        public string Metals { get { string s = ""; foreach (var cup in cups) s += Letters[(int)cup.left] + "" + Letters[(int)cup.right]; return s; } }
        public static Metal Read(string metals, int i) => (Metal)Mathf.Max(0, i < metals.Length ? Letters.IndexOf(metals[i]) : 0);
        /// <summary>Only a circuit that lights the lamp is worth keeping, and only once.</summary>
        public bool CanKeep => Lit && designs.Count < MaxDesigns && !designs.Exists(d => d.metals == Metals);
        public bool Keep(string name)
        {
            if (!CanKeep) return false;
            name = (name ?? "").Trim();
            designs.Add(new SaltDesign { name = name == "" ? "სქემა " + (designs.Count + 1) : name, metals = Metals, volts = Volts });
            return true;
        }
    }
}
