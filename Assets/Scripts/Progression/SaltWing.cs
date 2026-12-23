using System;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// What grows out of the benches (HANDOFF §5, Phase 8, and Rework 1). The packer stands at the crystal bench and runs the
    /// salt line; each bought room holds one workshop, the crystal vat off the filter or the lanterns off the lamp bench.
    /// </summary>
    [Serializable]
    public sealed class SaltWing
    {
        /// <summary>Works is the packer. It once took a room, so saves may still hold it there (see Settle).</summary>
        public enum Craft { None, Works, Crystal, Lantern }
        /// <summary>What the packer is doing, for its sign.</summary>
        public enum Packing { Stopped, BoxFull, NoLine, Waiting }
        public enum Brief { Bright, Lasting, Small, NoCopper }
        public const int BoxJars = 12, BoxPrice = 3, LanternPay = 30, MaxRooms = 2, PackerPrice = 120;
        /// <summary>Loose grams the packing arm leaves for the lamp bench: three spoons.</summary>
        public const float Reserve = 30, VatCapacity = 130, MaxCrystal = 120;
        /// <summary>Grams of water a second from the vat: under its lid and without it.</summary>
        private const float CoveredRate = 0.25f, OpenRate = 1.25f;
        private const float BrightVolts = 3;

        public Craft[] crafts = new Craft[MaxRooms];
        public bool packer;
        public bool stopped;
        public int boxed;
        public SaltMix vat = new SaltMix();
        /// <summary>Grams of the crystal that grew slowly, under the lid.</summary>
        public float calm;
        public bool open;
        /// <summary>The crystal on show: grams and clarity.</summary>
        public float kept, keptClarity;
        public int lanternDay, lanterns;

        /// <summary>What the last step did, for the room to show; never saved. Collected: one bit per place a dish stands.</summary>
        [NonSerialized] public int CollectedNow, PackedNow;
        [NonSerialized] public bool ServicedNow;

        public static int RoomPrice(int level) => level == 0 ? 120 : 240;
        public bool Has(Craft craft) => craft == Craft.Works ? packer : Array.IndexOf(crafts, craft) >= 0;

        /// <summary>Saves from before Rework 1: a room that was the works keeps its machine, now at the crystal bench, and is free again.</summary>
        public void Settle()
        {
            for (int i = 0; i < crafts.Length; i++) if (crafts[i] == Craft.Works) { packer = true; crafts[i] = Craft.None; }
        }
        public bool BuyPacker(ref int coins) { if (packer || coins < PackerPrice) return false; coins -= PackerPrice; return packer = true; }

        /// <summary>Changing a workshop is free, but nothing in the old one may be lost.</summary>
        public bool CanChoose(int room, Craft craft) => craft != Craft.None && craft != Craft.Works && !Has(craft) && !(crafts[room] == Craft.Crystal && !vat.Empty);
        public bool Choose(int room, Craft craft) { if (!CanChoose(room, craft)) return false; crafts[room] = craft; return true; }

        // ------------------------------------------------------------ the packer: collects, packs, and at the filter refills the tank and shakes the paper out

        public static bool LineReady(SaltLab lab) => lab.tank && lab.tube && lab.paper && lab.At(0) != null;
        private void Work(SaltLab lab)
        {
            CollectedNow = PackedNow = 0; ServicedNow = false;
            // A full box blocks the outlet, so the salt stays in the dishes where it can be seen.
            if (stopped || !packer || boxed >= BoxJars) return;
            foreach (var dish in new[] { lab.narrow, lab.wide }) if (dish.Ready && dish.mix.sand < 0.01f) { CollectedNow |= 1 << dish.spot; lab.Collect(dish); }
            while (boxed < BoxJars && lab.jar >= SaltLab.JarGrams + Reserve) { lab.jar -= SaltLab.JarGrams; lab.packed += SaltLab.JarGrams; boxed++; PackedNow++; }
            if (boxed >= BoxJars || !LineReady(lab) || !lab.funnel.Empty || !lab.held.Empty || !lab.At(0).mix.Empty) return;
            ServicedNow = true;
            if (lab.paperSand > 0) { lab.TakePaper(); lab.PlacePaper(); }
            lab.FillTank();
        }
        /// <summary>Why nothing moves, most pressing first. Salt already on its way counts as waiting, whatever the line lacks.</summary>
        public Packing State(SaltLab lab) => stopped ? Packing.Stopped : boxed >= BoxJars ? Packing.BoxFull
            : LineReady(lab) || !lab.funnel.Empty || lab.narrow.mix.water > 0 || lab.wide.mix.water > 0 ? Packing.Waiting : Packing.NoLine;
        /// <summary>The box goes to the wholesaler, on request or every morning; returns the coins.</summary>
        public int Ship() { int coins = boxed * BoxPrice; boxed = 0; return coins; }
        /// <summary>Jars from the box to the shelf, where each sells for more or goes to school.</summary>
        public int Stock(SaltLab lab) { int count = Mathf.Min(boxed, SaltLab.ShelfJars - lab.jars); boxed -= count; lab.jars += count; return count; }

        // ------------------------------------------------------------ the crystal: slow water makes one clear crystal, fast water many small ones

        public float Clarity => vat.Crystals > 0.01f ? Mathf.Clamp01(calm / vat.Crystals) : 0;
        public bool CanGrow(SaltLab lab) => lab.beakerPlace == SaltLab.Place.Hand && lab.BeakerClear && vat.salt + lab.beaker.salt <= MaxCrystal + 0.5f && vat.water + lab.beaker.water <= VatCapacity + 0.5f;
        /// <summary>Water that is not full of salt takes some of the crystal back.</summary>
        public bool Grow(SaltLab lab)
        {
            if (!CanGrow(lab)) return false;
            float before = vat.Crystals;
            vat.Add(lab.beaker.Take(1));
            if (before > 0) calm *= Mathf.Min(1, vat.Crystals / before);
            return true;
        }
        public static int Worth(float grams, float clarity) => Mathf.RoundToInt(Mathf.Lerp(grams / 3, grams / 2 + grams * grams / 90, clarity));
        public bool CanCut => vat.Crystals >= 5;
        /// <summary>Takes the crystal out, to sell (returns coins) or to keep on show (returns 0). The brine stays.</summary>
        public int Cut(SaltLab lab, bool keep)
        {
            if (!CanCut) return 0;
            float grams = vat.Crystals, clarity = Clarity;
            vat.salt -= grams; lab.packed += grams; calm = 0; lab.Learn(SaltLab.Lesson.Crystal);
            if (!keep) return Worth(grams, clarity);
            kept = grams; keptClarity = clarity;
            return 0;
        }

        // ------------------------------------------------------------ lanterns: one order a day, met by any circuit that fits it

        public static Brief Order(int day) => (Brief)(day % 4);
        public bool Fits(SaltLab lab)
        {
            var battery = lab.battery;
            if (!battery.Lit) return false;
            int used = 0; bool magnesium = false, copper = false;
            foreach (var cup in battery.cups)
            {
                if (cup.Used) used++;
                magnesium |= cup.left == Metal.Magnesium || cup.right == Metal.Magnesium;
                copper |= cup.left == Metal.Copper || cup.right == Metal.Copper;
            }
            return Order(lab.day) switch { Brief.Bright => battery.Volts >= BrightVolts - 0.01f, Brief.Lasting => !magnesium, Brief.Small => used <= 2, _ => !copper };
        }
        public bool CanDeliver(SaltLab lab) => Has(Craft.Lantern) && lanternDay != lab.day && Fits(lab);
        /// <summary>The circuit leaves in the lantern, strips and water; returns the coins.</summary>
        public int Deliver(SaltLab lab)
        {
            if (!CanDeliver(lab)) return 0;
            for (int i = 0; i < lab.battery.cups.Length; i++) { lab.EmptyCup(i); lab.battery.TakeStrip(i, false); lab.battery.TakeStrip(i, true); }
            lanternDay = lab.day; lanterns++;
            return LanternPay;
        }

        public void Step(SaltLab lab, float dt)
        {
            Work(lab);
            if (vat.water <= 0) return;
            float before = vat.Crystals, lost = Mathf.Min((open ? OpenRate : CoveredRate) * dt, vat.water);
            vat.water -= lost; lab.evaporated += lost;
            if (!open) calm += vat.Crystals - before;
        }
    }
}
