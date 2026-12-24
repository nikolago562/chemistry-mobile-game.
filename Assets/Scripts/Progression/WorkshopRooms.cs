using System;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// Build order 3: two more rooms in a row with the first, each opened by an experiment and with a bench of its own. The hot
    /// room shapes plaster; the gas room feeds vinegar to chalk. A pipe goes through a wall once something was carried past it.
    /// </summary>
    public sealed partial class Workshop
    {
        public const int Rooms = 3;
        public const string HotFloor = "workshop_hot", GasFloor = "workshop_gas";
        /// <summary>Rooms open so far, those the player has been in, and the walls something was carried past, as bits.</summary>
        public int rooms = 1, been, walked, flaskRoom;
        /// <summary>A pipe has gone through a wall.</summary>
        public bool piped;
        /// <summary>Kinds with a second table bought, as bits. The first of each is free.</summary>
        public int spares;
        public bool bigFlask;
        /// <summary>Cast holders not yet on a tank, and jars of gas on the shelf.</summary>
        public int holders, jars;

        public const int FlaskPrice = 60, StarPay = 8, MostJars = 4;
        public const float Scoop = 40, MostPlaster = 240, ChalkScoop = 2, MostChalk = 6, AcidPour = 50, MostAcid = 100, FormGrams = 100;
        /// <summary>Water for each gram of plaster: under Thick it does not reach the corners, over Thin it stays weak.</summary>
        public const float Thick = 0.48f, Thin = 0.78f;
        /// <summary>A jar of gas in millilitres, the water it has to stand in, and the tap from which the foam climbs.</summary>
        public const float JarSize = 250, Bath = 40, Foams = 0.6f;
        private const float HardenSeconds = 20, AcidRate = 3, GasOfAcid = 10, GasOfChalk = 240;

        public float FlaskCapacity => bigFlask ? 200 : 100;

        public sealed partial class Table
        {
            public bool Reacts => kind == Kind.Reactor && open > 0 && acid > 0 && powder > 0;
        }

        // ------------------------------------------------------------ rooms

        private static int Home(Kind kind) => kind == Kind.Mold ? 1 : kind == Kind.Reactor ? 2 : 0;
        /// <summary>The two new benches belong to their rooms; everything else goes anywhere.</summary>
        public bool Stands(Kind kind, int room) => room >= 0 && room < rooms && (Home(kind) == 0 || Home(kind) == room);
        /// <summary>Whether a pipe may go from one room to the other: every wall between them was walked past with a full flask.</summary>
        public bool Reaches(int from, int to)
        {
            for (int wall = Mathf.Min(from, to); wall < Mathf.Max(from, to); wall++) if ((walked & 1 << wall) == 0) return false;
            return true;
        }

        /// <summary>To another room with all it holds; its pipes go along when they can, the others come off.</summary>
        public bool Send(Table table, int room)
        {
            if (room == table.room || !Stands(table.kind, room)) return false;
            int was = table.room; table.room = room;
            if (Free(table) is not Vector2Int spot) { table.room = was; return false; }
            table.x = spot.x; table.y = spot.y;
            pipes.RemoveAll(p => !Joins(At(p.from), At(p.to))); Lay();
            return true;
        }

        /// <summary>Two different good results in hand open the hot room; the first holder on a tank opens the gas room.</summary>
        private void Open()
        {
            int good = (found & CleanSalt) / CleanSalt + (found & PureWater) / PureWater + (found & BigCrystal) / BigCrystal;
            if (rooms == 1 && taken >= 2 && good >= 2) { rooms = 2; Furnish(Kind.Mold); }
            else if (rooms == 2 && (found & Fitted) != 0) { rooms = 3; Furnish(Kind.Reactor); }
        }
        private void Furnish(Kind kind) { if (Count(kind) == 0 && Add(kind) is Table table) Move(table, 7, 4); Version++; }

        /// <summary>Saves from before the rooms have one; a second table from then stays the player's.</summary>
        private void SettleRooms()
        {
            rooms = Mathf.Clamp(rooms, 1, Rooms); flaskRoom = Mathf.Clamp(flaskRoom, 0, rooms - 1); holders = Mathf.Max(0, holders); jars = Mathf.Clamp(jars, 0, MostJars);
            foreach (var table in tables)
            {
                if (Home(table.kind) >= rooms) rooms = Home(table.kind) + 1;
                table.powder = Mathf.Max(0, table.powder); table.acid = Mathf.Max(0, table.acid); table.gas = Mathf.Clamp(table.gas, 0, JarSize); table.foam = Mathf.Clamp01(table.foam); table.stirred = Mathf.Clamp01(table.stirred);
                if (Count(table.kind) > 1) spares |= 1 << (int)table.kind;
            }
        }

        // ------------------------------------------------------------ coins

        public static int Price(Kind kind) => kind switch { Kind.Source => 30, Kind.Dish => 30, Kind.Filter => 40, Kind.Seed => 50, Kind.Heater => 60, Kind.Cooler => 60, Kind.Mold => 80, _ => 100 };
        public int Owned(Kind kind) => (spares & 1 << (int)kind) != 0 ? Stock : 1;
        /// <summary>A second table of a kind already standing. It stays the player's when it is put away.</summary>
        public bool Buy(Kind kind, ref int coins)
        {
            if (Owned(kind) >= Stock || Count(kind) == 0 || coins < Price(kind)) return false;
            coins -= Price(kind); spares |= 1 << (int)kind;
            return true;
        }
        public bool BuyFlask(ref int coins) { if (bigFlask || coins < FlaskPrice) return false; coins -= FlaskPrice; return bigFlask = true; }

        // ------------------------------------------------------------ shaping

        /// <summary>A scoop of plaster into the bowl, or of chalk into the flask.</summary>
        public bool AddPowder(Table table)
        {
            bool mold = table.kind == Kind.Mold; float scoop = mold ? Scoop : ChalkScoop;
            if (!mold && table.kind != Kind.Reactor || table.powder + scoop > (mold ? MostPlaster : MostChalk) + 0.01f) return false;
            table.powder += scoop; if (mold) table.stirred = 0;
            return true;
        }
        /// <summary>Four turns of the spoon make it smooth.</summary>
        public void Stir(Table table, float turns) { if (table.powder > 0 && table.mix.water > 0) table.stirred = Mathf.Min(1, table.stirred + turns / 4); }
        public static bool Enough(Table table) => table.powder > 0 && table.mix.water > 0 && table.powder + table.mix.water >= FormGrams;
        public bool PourForm(Table table)
        {
            if (table.kind != Kind.Mold || table.cast || !Enough(table)) return false;
            table.wet = table.mix.water / table.powder; table.lumpy = table.stirred < 0.99f;
            table.pace = 1 + Mathf.Clamp01(table.mix.salt / table.mix.water / 0.1f); // a little salt makes plaster set faster
            table.cast = true; table.hard = table.powder = table.stirred = 0; table.mix.Take(1);
            return true;
        }
        private static void Harden(Table table, float dt) { if (table.cast) table.hard = Mathf.Min(1, table.hard + dt / HardenSeconds * table.pace); }

        public enum Cast { None, Early, Thin, Thick, Lumpy, Good }
        /// <summary>Opens the form. A bad cast says why; plaster costs nothing, so the next try is free.</summary>
        public Cast Release(Table table)
        {
            if (!table.cast) return Cast.None;
            var result = table.hard < 1 ? Cast.Early : table.wet > Thin ? Cast.Thin : table.wet < Thick ? Cast.Thick : table.lumpy ? Cast.Lumpy : Cast.Good;
            table.cast = false; table.hard = 0;
            if (result == Cast.Good && table.shape == 0) holders++;
            return result;
        }
        /// <summary>The other form, a star to sell, comes once the holder is in use.</summary>
        public bool ChangeForm(Table table) { if (table.kind != Kind.Mold || table.cast || (found & Fitted) == 0) return false; table.shape = 1 - table.shape; return true; }
        /// <summary>The holder carries two more bottles over a tank.</summary>
        public bool FitHolder(Table table) { if (table.kind != Kind.Source || table.holder || holders == 0) return false; holders--; found |= Fitted; return table.holder = true; }

        // ------------------------------------------------------------ the reaction

        public bool AddAcid(Table table) { if (table.kind != Kind.Reactor || table.acid + AcidPour > MostAcid + 0.01f) return false; table.acid += AcidPour; return true; }

        /// <summary>Vinegar on chalk gives carbon dioxide: 10 ml for each gram of vinegar, 240 ml for each gram of chalk. Too quick, and it foams over.</summary>
        private static void React(Table table, float dt)
        {
            table.fizzing = table.Reacts;
            table.foam = Mathf.Clamp01(table.foam + (table.fizzing && table.open > Foams ? 0.4f : -0.3f) * dt);
            if (!table.fizzing) return;
            float ml = Mathf.Min(AcidRate * table.open * dt, table.acid) * GasOfAcid; ml = Mathf.Min(ml, table.powder * GasOfChalk);
            table.acid = Mathf.Max(0, table.acid - ml / GasOfAcid); table.powder = Mathf.Max(0, table.powder - ml / GasOfChalk);
            if (table.powder < 0.001f) table.powder = 0;
            if (table.foam >= 1 || table.mix.water < Bath) return;
            // Water takes some of the gas; salty water takes much less.
            float lost = Mathf.Lerp(0.3f, 0.05f, table.mix.salt / table.mix.water / SaltMix.Solubility);
            table.gas = Mathf.Min(JarSize, table.gas + ml * (1 - lost));
        }
        public bool TakeJar(Table table)
        {
            if (table.gas < JarSize - 0.5f || jars >= MostJars) return false;
            table.gas = 0; jars++; found |= Gas;
            return true;
        }
        /// <summary>One jar over a candle or into limewater.</summary>
        public bool Try(int test) { if (jars == 0) return false; jars--; found |= test; return true; }

        // ------------------------------------------------------------ the next project

        private Hint Project
        {
            get
            {
                if (rooms == 1) return Hint.None;
                if ((been & 2) == 0) return Hint.Door;
                if ((found & Fitted) == 0) return holders > 0 ? Hint.Fit : tables.Exists(t => t.cast) ? Hint.Release : Hint.Cast;
                if (rooms > 2 && (been & 4) == 0) return Hint.Door;
                if ((found & (Candle | Lime)) == 0) return jars > 0 ? Hint.Test : Hint.React;
                return walked != 0 && !piped ? Hint.Through : Hint.None;
            }
        }
    }
}
