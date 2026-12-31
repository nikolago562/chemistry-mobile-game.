using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// The work areas of the main floor, side by side with no walls between them (Phase 7.2): water, hot work, gas, materials. Each after the
    /// first is opened by an experiment and has a bench of its own: the hot one shapes plaster, the gas one feeds vinegar to chalk. The testing stand is made from what both give.
    /// </summary>
    public sealed partial class Workshop
    {
        public const int Rooms = 4;
        public const string HotFloor = "workshop_hot", GasFloor = "workshop_gas";
        /// <summary>The first column of each work area, and the end of the floor.</summary>
        public static readonly int[] Starts = { 0, Columns, 30, 42, Floor };
        public const int Floor = 50;
        /// <summary>Areas open so far, those the player has been in, and the borders water was brought over, as bits.</summary>
        public int rooms = 1, been, walked, flaskRoom;
        /// <summary>The columns open now.</summary>
        public int Width => Starts[rooms];
        public static int AreaOf(int column) { int at = 0; while (at < Rooms - 1 && column >= Starts[at + 1]) at++; return at; }
        /// <summary>Saves from before the open floor count x inside a room each. The player is told once that things have moved.</summary>
        public bool joined, moved;
        /// <summary>A pipe has gone from one area to another.</summary>
        public bool piped;
        /// <summary>Kinds with a second table bought, as bits. The first of each is free.</summary>
        public int spares;
        public bool bigFlask;
        /// <summary>Cast holders not yet on a tank, and jars of gas on the shelf.</summary>
        public int holders, jars;
        /// <summary>Cast stars not yet sold or given away.</summary>
        public int stars;

        public const int FlaskPrice = 60, StarPay = 12, MostJars = 4;
        public const float Scoop = 40, MostPlaster = 240, ChalkScoop = 2, MostChalk = 6, AcidPour = 50, MostAcid = 100, FormGrams = 100;
        /// <summary>Water for each gram of plaster: under Thick it does not reach the corners, over Thin it stays weak.</summary>
        public const float Thick = 0.48f, Thin = 0.78f;
        /// <summary>A jar of gas in millilitres, the water it has to stand in, and the tap from which the foam climbs.</summary>
        public const float JarSize = 250, Bath = 40, Foams = 0.6f;
        private const float HardenSeconds = 15, AcidRate = 3, GasOfAcid = 10, GasOfChalk = 240;

        public float FlaskCapacity => bigFlask ? 200 : 100;

        public sealed partial class Table
        {
            public bool Reacts => kind == Kind.Reactor && open > 0 && acid > 0 && powder > 0;
        }

        // ------------------------------------------------------------ rooms

        private static int Home(Kind kind) => kind == Kind.Mold ? 1 : kind == Kind.Reactor ? 2 : 0;
        /// <summary>The furnace is what the mold needs and the hood what the gas needs, so these two stay with them; everything else goes anywhere.</summary>
        public bool Stands(Kind kind, int room) => room >= 0 && room < rooms && (Home(kind) == 0 || Home(kind) == room);
        public static bool Belongs(Kind kind, int x) => Home(kind) == 0 || AreaOf(x + 1) == Home(kind);
        private void Reach(int from, int to) { for (int border = Mathf.Min(from, to); border < Mathf.Max(from, to); border++) walked |= 1 << border; }

        /// <summary>To another area with all it holds; its pipes find their way after it.</summary>
        public bool Send(Table table, int room)
        {
            if (room == table.room || !Stands(table.kind, room) || Free(table, room) is not Vector2Int spot) return false;
            table.x = spot.x; table.y = spot.y; Lay();
            return true;
        }

        /// <summary>The separate rooms become one floor: a table goes to the same place in its area, drawn in to the area's width.</summary>
        private void Join()
        {
            moved = true;
            foreach (var table in tables)
            {
                if (table.room <= 0) continue;
                int area = Mathf.Min(table.room, Rooms - 1), wide = Starts[area + 1] - Starts[area];
                table.x = Starts[area] + Mathf.RoundToInt((Mathf.Clamp(table.x, 1, 14) - 1) / 13f * (wide - Wide));
            }
        }
        /// <summary>Too much for where it stood: everything in close rows, which hold two of every kind.</summary>
        private void Repack()
        {
            var all = tables; tables = new List<Table>();
            foreach (var table in all.OrderBy(t => Home(t.kind) > 0 ? 0 : 1).ThenBy(t => t.x))
            {
                bool placed = false;
                foreach (int y in new[] { 4, 7, 1 }) for (int x = 1; x < Width && !placed; x += Wide + 2) if (Fits(table, x, y)) { table.x = x; table.y = y; placed = true; }
                tables.Add(table);
            }
            tables = all;
        }

        /// <summary>Two different good results in hand open the hot room; the first holder on a tank opens the gas room.</summary>
        private void Open()
        {
            int good = (found & CleanSalt) / CleanSalt + (found & PureWater) / PureWater + (found & BigCrystal) / BigCrystal;
            if (rooms == 1 && taken >= 2 && good >= 2) { rooms = 2; Furnish(Kind.Mold); }
            else if (rooms == 2 && (found & Fitted) != 0) { rooms = 3; Furnish(Kind.Reactor); }
            else if (rooms == 3 && planter == Works) { rooms = 4; Version++; } // room for the materials; nothing in it is needed
        }
        private void Furnish(Kind kind) { if (Count(kind) == 0 && Add(kind) is Table table) Move(table, Starts[Home(kind)] + 4, 4); Version++; }

        /// <summary>Saves from before the rooms have one; a second table from then stays the player's.</summary>
        private void SettleRooms()
        {
            rooms = Mathf.Clamp(rooms, 1, Rooms); SettleHub(); holders = Mathf.Max(0, holders); jars = Mathf.Clamp(jars, 0, MostJars);
            SettlePlanter(); SettleCrops(); SettleShow(); SettleCorner(); SettleCase(); SettleSoil(); SettleRubber(); stars = Mathf.Max(0, stars); if (stars > 0) found |= Star; plates = Mathf.Max(0, plates); doses = Mathf.Max(0, doses);
            foreach (var table in tables)
            {
                table.left ??= new Tube(); table.right ??= new Tube(); if (table.kind == Kind.Stand) built = true;
                if (Home(table.kind) >= rooms) rooms = Home(table.kind) + 1;
                table.powder = Mathf.Max(0, table.powder); table.acid = Mathf.Max(0, table.acid); table.gas = Mathf.Clamp(table.gas, 0, JarSize); table.foam = Mathf.Clamp01(table.foam); table.stirred = Mathf.Clamp01(table.stirred);
                if (Count(table.kind) > 1) spares |= 1 << (int)table.kind;
            }
        }

        // ------------------------------------------------------------ the player's case on the wall

        public const int ShownPlaces = 3, ShownKinds = 8;
        /// <summary>What stands in the case, by number; 0 is an empty place.</summary>
        public int[] shownThings = new int[ShownPlaces];
        /// <summary>Only what the player has made or grown: salt, water, crystal, holder, gas, loofah, outlet, plate.</summary>
        public bool CanExhibit(int thing) => thing switch
        {
            1 => (found & CleanSalt) != 0, 2 => (found & PureWater) != 0, 3 => (found & BigCrystal) != 0, 4 => (found & Fitted) != 0, 5 => (found & Gas) != 0,
            6 => harvests > 0, 7 => mounted || outlets > 0, 8 => notes != 0, _ => thing == 0,
        };
        /// <summary>Each thing stands in one place at a time.</summary>
        public bool Exhibit(int place, int thing)
        {
            if (place < 0 || place >= ShownPlaces || !CanExhibit(thing)) return false;
            for (int i = 0; i < ShownPlaces; i++) if (shownThings[i] == thing) shownThings[i] = 0;
            shownThings[place] = thing;
            return true;
        }
        private void SettleCase()
        {
            shownThings ??= new int[ShownPlaces]; if (shownThings.Length != ShownPlaces) Array.Resize(ref shownThings, ShownPlaces);
            for (int i = 0; i < ShownPlaces; i++) if (!CanExhibit(shownThings[i])) shownThings[i] = 0;
        }

        // ------------------------------------------------------------ things for other people (Docs/GAME.md, Phase 8.2)

        /// <summary>What others ask for and are glad of. Salt goes by the jar and is counted by <see cref="SaltLab.SaltJars"/>.</summary>
        public static bool IsGood(string id) => id is "star" or "crystal" or "gas" or "loofah";
        /// <summary>The player has made it at least once.</summary>
        public bool Knows(string id) => id switch { "star" => (found & Star) != 0, "crystal" => kept.Count > 0 || (found & BigCrystal) != 0, "gas" => (found & (Candle | Lime)) != 0, "loofah" => (found & Sponge) != 0, _ => false };
        /// <summary>What can be given away: the testing stand's first jar and the loofah for the cushion and the planter are left alone.</summary>
        public int Spare(string id) => id switch
        {
            "star" => stars, "crystal" => kept.Count, "gas" => Knows(id) ? Mathf.Max(0, jars - (built ? 0 : 1)) : 0,
            "loofah" => Mathf.Max(0, loofah - (Mended(Cushion) ? 0 : CornerNeeds(Cushion)) - (wick.what == Loofah ? 0 : 1)), _ => 0,
        };
        /// <summary>The smallest crystals go first.</summary>
        public void Give(string id, int n)
        {
            n = Mathf.Min(n, Spare(id));
            if (id == "star") stars -= n; else if (id == "gas") jars -= n; else if (id == "loofah") loofah -= n;
            else if (id == "crystal") for (int i = 0; i < n; i++) kept.Remove(kept.OrderBy(c => c.grams).First());
        }

        // ------------------------------------------------------------ coins

        public static int Price(Kind kind) => kind switch { Kind.Source => 30, Kind.Dish => 30, Kind.Filter => 40, Kind.Seed => 50, Kind.Heater => 60, Kind.Cooler => 60, Kind.Mold => 80, _ => 100 };
        public int Owned(Kind kind) => kind == Kind.Hub ? HubCalls ? 1 : 0 : kind == Kind.Switch ? switches : kind == Kind.Strips ? planter > 0 ? 1 : 0 : kind == Kind.Stand ? built ? 1 : 0 : (spares & 1 << (int)kind) != 0 ? Stock : 1;
        /// <summary>Tables that are made or given, never bought.</summary>
        public static bool Made(Kind kind) => kind is Kind.Stand or Kind.Strips or Kind.Switch or Kind.Hub;
        /// <summary>A second table of a kind already standing. It stays the player's when it is put away.</summary>
        public bool Buy(Kind kind, ref int coins)
        {
            if (Made(kind) || Owned(kind) >= Stock || Count(kind) == 0 || coins < Price(kind)) return false;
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
        public int PerCast => HasPerk(DoubleForm) ? 2 : 1;
        /// <summary>Opens the form. A bad cast says why; plaster costs nothing, so the next try is free.</summary>
        public Cast Release(Table table)
        {
            if (!table.cast) return Cast.None;
            var result = table.hard < 1 ? Cast.Early : table.wet > Thin ? Cast.Thin : table.wet < Thick ? Cast.Thick : table.lumpy ? Cast.Lumpy : Cast.Good;
            table.cast = false; table.hard = 0;
            if (result == Cast.Good && table.shape == 0) holders += PerCast;
            if (result == Cast.Good && table.shape == 1) { stars += PerCast; found |= Star; }
            if (result == Cast.Good && table.shape == 2) plates += PlatesInForm * PerCast;
            if (result == Cast.Good && table.shape == 3) fittings += PerCast;
            if (result == Cast.Good && table.shape == OutletForm) table.made++;
            return result;
        }
        /// <summary>Sells one star. Returns the coins it brings.</summary>
        public int SellStar() { if (stars == 0) return 0; stars--; return StarPay; }
        /// <summary>Forms to choose from: a star to sell or give once the holder is in use, plates for notes once the stand is built, a pipe part once the planter works, and the hub's third outlet until it is fitted.</summary>
        public const int Forms = 5;
        public bool HasForm(int shape) => shape switch { 0 => true, 1 => (found & Fitted) != 0, 2 => built, 3 => planter == Works, OutletForm => HubCalls && !mounted, _ => false };
        public bool ChangeForm(Table table, int shape) { if (table.kind != Kind.Mold || table.cast || shape == table.shape || !HasForm(shape)) return false; table.shape = shape; return true; }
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
                return StepOf(Lead);
            }
        }

        // ------------------------------------------------------------ the testing stand: two tubes, one difference

        public const int Liquid = 1, Limewater = 2, Vinegar = 3, Findings = 5, DosesInJar = 3, PlatesInForm = 2, NotePay = 15;
        public const float TubeGrams = 30;
        [Serializable] public sealed class Tube { public int what, gas; public bool dye; }

        /// <summary>The stand has been put together once; from then on it is the player's.</summary>
        public bool built;
        /// <summary>Doses left in the jar on the stand, blank plates, and the findings seen and hung on the wall, as bits.</summary>
        public int doses, plates, noticed, notes;

        /// <summary>It takes a cast holder and a jar of gas, which stands ready beside the tubes.</summary>
        public bool CanBuild => !built && holders > 0 && jars > 0 && (found & (Candle | Lime)) != 0;
        public bool Build() { if (!CanBuild) return false; holders--; jars--; doses = DosesInJar; return built = true; }
        public bool LoadJar() { if (jars == 0 || doses > 0) return false; jars--; doses = DosesInJar; return true; }

        private static (Tube tube, SaltMix mix) Side(Table table, int side) => side == 0 ? (table.left, table.top) : (table.right, table.mix);
        /// <summary>Plain water from the jug, limewater or vinegar; or, from the flask, whatever the player made, if it is clear.</summary>
        public bool FillTube(Table table, int side, int what, bool fromFlask = false)
        {
            var (tube, mix) = Side(table, side);
            if (table.kind != Kind.Stand || tube.what != 0 || fromFlask && (Hand.water < TubeGrams - 0.01f || Hand.sand > 0.01f)) return false;
            tube.what = what;
            if (fromFlask) mix.Add(Hand.Take(TubeGrams / Hand.water)); else if (what == Liquid) mix.water += TubeGrams;
            return true;
        }
        /// <summary>A few drops of red cabbage juice into every full tube.</summary>
        public bool Dye(Table table)
        {
            bool any = false;
            foreach (var tube in new[] { table.left, table.right }) if (tube.what != 0 && !tube.dye) any = tube.dye = true;
            return any;
        }
        public bool Bubble(Table table, int side) { var tube = Side(table, side).tube; if (doses == 0 || tube.what == 0 || tube.gas > 1) return false; doses--; tube.gas++; return true; }

        /// <summary>Salt water, as against plain; what is in between shows nothing clear.</summary>
        public static bool Salty(SaltMix mix) => mix.water > 0 && mix.salt / mix.water > 0.1f;
        private static bool Plain(SaltMix mix) => mix.water > 0 && mix.salt / mix.water < 0.02f;
        /// <summary>How many things the two tubes differ in: only one makes a fair comparison.</summary>
        public static int Differences(Table table) => (table.left.what != table.right.what || table.left.what == Liquid && Salty(table.top) != Salty(table.mix) ? 1 : 0) + (table.left.gas != table.right.gas ? 1 : 0) + (table.left.dye != table.right.dye ? 1 : 0);

        /// <summary>What the two tubes show together, or -1: 0 one gas, two answers; 1 sour and alkaline; 2 gas makes water sour; 3 the white goes again; 4 salt water holds less gas.</summary>
        public static int Finding(Table table)
        {
            Tube a = table.left, b = table.right; if (a.what == 0 || b.what == 0 || Differences(table) != 1) return -1;
            SaltMix one = table.top, two = table.mix; if (a.what > b.what || a.what == b.what && a.gas > b.gas) { (a, b) = (b, a); (one, two) = (two, one); }
            if (a.what == Liquid && b.what == Limewater) return a.gas == 1 ? 0 : -1;
            if (a.what == Limewater && b.what == Vinegar) return a.dye && a.gas == 0 ? 1 : -1;
            if (a.what == Limewater && b.what == Limewater) return a.gas == 1 && b.gas == 2 ? 3 : -1;
            if (a.what != Liquid || b.what != Liquid || !a.dye) return -1;
            if (a.gas == 0 && b.gas > 0) return Plain(one) && Plain(two) ? 2 : -1;
            return a.gas == 1 && b.gas == 1 && (Plain(one) && Salty(two) || Plain(two) && Salty(one)) ? 4 : -1;
        }
        /// <summary>A finding pressed into a plaster plate, once each.</summary>
        public bool Note(Table table)
        {
            int finding = Finding(table); if (finding < 0 || plates == 0 || (notes & 1 << finding) != 0) return false;
            plates--; notes |= 1 << finding; return true;
        }
    }
}
