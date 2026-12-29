using System;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// Chapter 7.1: a freestanding hub feeds several benches at once, each line with a flow of its own. Its third outlet is a part the
    /// player casts, picks up, carries in a quick slot and fits. Quick slots and bag only point at things: every count stays where it always was.
    /// </summary>
    public sealed partial class Workshop
    {
        public const int MostOutlets = 3, Slots = 4, OutletForm = 4;

        public sealed partial class Table
        {
            /// <summary>The hub: whether its third outlet is fitted, and how far each outlet is open. An outlet keeps its number for good.</summary>
            public bool third;
            public float[] flow = { 0.5f, 0.5f, 0.5f };
            /// <summary>Under a short supply every open line gets the same part of what it asks for.</summary>
            [NonSerialized] public float share;
            /// <summary>Cast outlets lying on the mold's worktop until they are picked up.</summary>
            public int made;
        }

        /// <summary>The row of an outlet beside its table: the third one is in front, so the first two stay where they were.</summary>
        public static int ExitRow(int side) => side == 2 ? -1 : side;

        /// <summary>A hub had a pipe on all three outlets; that ends its project.</summary>
        public bool shared;
        /// <summary>The third outlet was fitted once; a hub back from the store still has it.</summary>
        public bool mounted;
        /// <summary>Outlets picked up and not fitted.</summary>
        public int outlets;

        /// <summary>Offered once water was carried by hand to both the hot and the gas room, and the gas was tried.</summary>
        public bool HubCalls => rooms > 2 && (walked & 3) == 3 && (found & (Candle | Lime)) != 0 || Count(Kind.Hub) > 0;
        /// <summary>First of all, until the player looks into the greenhouse; then the two projects take turns.</summary>
        public bool HubLeads => HubCalls && !shared && (planter == 0 || !PlanterLeads);

        private Hint HubHint
        {
            get
            {
                var hub = tables.Find(t => t.kind == Kind.Hub); if (hub == null) return Hint.Hub;
                if (hub.third) return Hint.Third;
                if (outlets > 0) return Hint.Mount;
                if (tables.Exists(t => t.made > 0)) return Hint.Collect;
                if (To(hub) == null || From(hub) == null || From(hub, 1) == null) return Hint.Feed;
                return tables.Exists(t => t.cast) ? Hint.Release : Hint.Outlet;
            }
        }

        public bool PickUp(Table table) { if (table.made <= 0) return false; table.made--; outlets++; Stow(Item.Outlet); return true; }
        /// <summary>Only the part in hand goes on.</summary>
        public bool Mount(Table table)
        {
            if (table.kind != Kind.Hub || table.third || Holding != Item.Outlet) return false;
            outlets--; table.third = mounted = true; foreach (var mold in tables) if (mold.shape == OutletForm && !mold.cast) mold.shape = 0; // its form is done with
            Lay();
            return true;
        }
        public bool SetFlow(Table table, int side, float to) { if (side < 0 || side >= table.Exits || table.kind != Kind.Hub) return false; table.flow[side] = to < 0.04f ? 0 : Mathf.Clamp01(to); return true; }

        private void Share(Table hub, float dt)
        {
            float wanted = 0;
            foreach (var pipe in pipes) if (pipe.from == hub.id && pipe.path != null) wanted += Mathf.Min(LineRate(hub.flow[pipe.side]) * dt, At(pipe.to).Room);
            hub.share = wanted <= 0 ? 0 : Mathf.Min(1, hub.mix.water / wanted);
        }

        // ------------------------------------------------------------ flasks, quick slots and the bag

        [Serializable]
        public sealed class Flask
        {
            public SaltMix mix = new SaltMix();
            /// <summary>Where it was last filled: the room, and the kind of table its contents first came from (-1 unknown).</summary>
            public int room, from = -1;
        }
        /// <summary>Two flasks, each with its letter; the second is the player's once the hub is offered.</summary>
        public Flask[] flasks = { new Flask(), new Flask() };
        /// <summary>The flask the benches pour from and into: the one selected last.</summary>
        public int hand;
        public SaltMix Hand { get => flasks[hand].mix; set => flasks[hand].mix = value; }
        /// <summary>A flask was once poured by tilting it; from then on the quick transfer is there too.</summary>
        public bool tilted;

        /// <summary>Only add at the end: the number is in the save.</summary>
        public enum Item { None, FlaskA, FlaskB, Outlet, Holder, Part, Jar, Plate, Loofah, Rubber, Kit, LightSoil, DarkSoil, RawBand, SpringyBand, HardBand, Gasket }
        public Item[] slots = { Item.FlaskA, Item.FlaskB, Item.None, Item.None };
        public int slot;

        public int Carried(Item item) => item switch
        {
            Item.FlaskA => 1, Item.FlaskB => HubCalls || !flasks[1].mix.Empty ? 1 : 0, Item.Outlet => outlets, Item.Holder => holders, Item.Part => fittings,
            Item.Jar => jars, Item.Plate => plates, Item.Loofah => loofah, Item.Rubber => rubber,
            Item.Kit => kit ? 1 : 0, Item.LightSoil => Sample(Light) ? 1 : 0, Item.DarkSoil => Sample(Dark) ? 1 : 0, Item.Gasket => gasket != 0 ? 1 : 0, _ => Band(WhatBand(item)) ? 1 : 0,
        };
        public Item InSlot(int at) => Carried(slots[at]) > 0 ? slots[at] : Item.None;
        public Item Holding => InSlot(slot);
        public void Select(int at) { slot = Mathf.Clamp(at, 0, Slots - 1); if (Holding is Item.FlaskA or Item.FlaskB) hand = Holding - Item.FlaskA; }
        /// <summary>Into a free slot; with none free it is in the bag, and false says so.</summary>
        public bool Stow(Item item)
        {
            if (Array.IndexOf(slots, item) >= 0) return true;
            for (int i = 0; i < Slots; i++) if (InSlot(i) == Item.None) { slots[i] = item; return true; }
            return false;
        }
        /// <summary>From the bag into the selected slot; what was there goes to the bag, or to the slot the item comes from.</summary>
        public bool Place(Item item)
        {
            if (Carried(item) == 0) return false;
            int was = Array.IndexOf(slots, item); if (was >= 0) slots[was] = slots[slot];
            slots[slot] = item; Select(slot);
            return true;
        }

        private void SettleHub()
        {
            if (flasks == null || flasks.Length != 2) flasks = new Flask[2];
            for (int i = 0; i < 2; i++) { flasks[i] ??= new Flask(); flasks[i].mix ??= new SaltMix(); flasks[i].room = Mathf.Clamp(flasks[i].room, 0, rooms - 1); }
            if (flask != null && !flask.Empty) { flasks[0].mix.Add(flask); flasks[0].room = flaskRoom; } // a save with one unnamed flask
            flask = new SaltMix(); flaskRoom = 0;
            hand = Mathf.Clamp(hand, 0, 1); slot = Mathf.Clamp(slot, 0, Slots - 1); outlets = Mathf.Max(0, outlets);
            if (slots == null || slots.Length != Slots) slots = new[] { Item.FlaskA, Item.FlaskB, Item.None, Item.None };
            for (int i = 0; i < Slots; i++) if (!Enum.IsDefined(typeof(Item), slots[i]) || Array.IndexOf(slots, slots[i]) < i) slots[i] = Item.None;
            foreach (var table in tables)
            {
                if (table.flow == null || table.flow.Length != MostOutlets) table.flow = new[] { 0.5f, 0.5f, 0.5f };
                for (int i = 0; i < MostOutlets; i++) table.flow[i] = Mathf.Clamp01(table.flow[i]);
                table.made = Mathf.Max(0, table.made); mounted |= table.third;
            }
        }
    }
}
