using System;
using Kind = ChemistryGame.SaltMakes.Kind;

namespace ChemistryGame
{
    /// <summary>
    /// The three rooms upstairs (HANDOFF, Phase 4.5). Each opens when its product has been made, used and sold, or its thing from the workshop made, and its activity spends
    /// that product; the first time is a gift, so an open room always has something to do. Nothing is spent until something is finished.
    /// </summary>
    [Serializable]
    public sealed class SaltRooms
    {
        public const string Upstairs = "upstairs", Art = "artroom", Wash = "washroom", Lessons = "chemroom";
        public enum Room { Art, Wash, Lessons }
        private static readonly string[] Ids = { Art, Wash, Lessons };
        private static readonly Kind[] Keys = { Kind.Paper, Kind.Soap, Kind.Chalk };
        public const int Wide = 20, High = 14, Pictures = 3, Breaths = 12, FirstPay = 20, Pay = 10, LeastMarks = 12;

        /// <summary>By room: times used and the lab day it last paid.</summary>
        public int[] used = new int[3], day = new int[3];
        /// <summary>Drawings are <see cref="Wide"/> × <see cref="High"/> digits from the lower left: 0 bare, 1 to 3 the paint.</summary>
        public string[] pictures = { "", "", "" };
        public string board = "";
        public int hung, breaths;
        /// <summary>The biggest bubble set free, in centimetres.</summary>
        public int record;
        /// <summary>What the products and friends change outside the three rooms: banners upstairs and in the yard (dye + 1), the drawing on the
        /// yard's wall, and the lights upstairs.</summary>
        public int[] banners = new int[2];
        public int chalks, chalkColour;
        public bool lit;
        public const int Places = 3;
        private static readonly string[] PlaceItems = { "cloth", "cloth", "chalk" };
        /// <summary>By place: the two banners, then the yard's drawing.</summary>
        public static string PlaceItem(int place) => PlaceItems[place];
        public bool Bare(SaltLab lab, int place) => lab.makes.Taught((Kind)SaltAsks.Make(PlaceItems[place])) && (place < 2 ? banners[place] == 0 : chalks == 0);
        /// <summary>Hangs the cloth or draws with the chalk the player has. The first time at each place pays.</summary>
        public bool Adorn(SaltLab lab, int place, out int coins)
        {
            var kind = (Kind)SaltAsks.Make(PlaceItems[place]); coins = 0;
            if (!lab.makes.Taught(kind) || lab.makes.pieces[(int)kind] == 0) return false;
            coins = Bare(lab, place) ? FirstPay : 0; lab.makes.pieces[(int)kind]--;
            if (place < 2) banners[place] = lab.makes.look[(int)kind] + 1; else { chalks++; chalkColour = lab.makes.look[(int)kind]; }
            return true;
        }

        public static Room? Of(string id) { int i = Array.IndexOf(Ids, id); return i < 0 ? null : (Room)i; }
        public static string Id(Room room) => Ids[(int)room];
        /// <summary>The product that opens the room and is used in it.</summary>
        public static Kind Key(Room room) => Keys[(int)room];
        /// <summary>What the workshop makes that opens it and is used there just as well: a star to draw, loofah for the mirrors, and gas that turns limewater to chalk.</summary>
        public static string Good(Room room) => room == Room.Art ? "star" : room == Room.Wash ? "loofah" : "gas";
        private static bool Made(SaltLab lab, Room room) => room == Room.Lessons ? (lab.workshop.found & Workshop.Lime) != 0 : lab.workshop.Knows(Good(room));
        public static bool Open(SaltLab lab, Room room) => lab.makes.Taught(Key(room)) || Made(lab, room);

        private static bool Piece(SaltLab lab, Room room) => lab.makes.pieces[(int)Key(room)] > 0 && (room != Room.Wash || lab.makes.Hard);
        private static bool Stock(SaltLab lab, Room room) => Piece(lab, room) || lab.workshop.Spare(Good(room)) > 0;
        public bool CanUse(SaltLab lab, Room room) => Open(lab, room) && (used[(int)room] == 0 || room == Room.Wash && breaths > 0 || Stock(lab, room));
        /// <summary>Worth a visit: never tried, or not yet today.</summary>
        public bool Waits(SaltLab lab, Room room) => CanUse(lab, room) && (used[(int)room] == 0 || day[(int)room] != lab.day);

        public static bool Drawn(string cells)
        {
            if (cells == null || cells.Length != Wide * High) return false;
            int marks = 0; foreach (char c in cells) { if (c < '0' || c > '3') return false; if (c != '0') marks++; }
            return marks >= LeastMarks;
        }

        /// <summary>Hangs the picture or leaves the drawing on the blackboard. An unfinished one costs and changes nothing.</summary>
        public bool Keep(SaltLab lab, Room room, string cells, out int coins)
        {
            coins = 0;
            if (room == Room.Wash || !CanUse(lab, room) || !Drawn(cells)) return false;
            Spend(lab, room);
            if (room == Room.Art) pictures[hung++ % Pictures] = cells; else board = cells;
            coins = Done(lab, room);
            return true;
        }

        /// <summary>A bar goes into the water: enough for <see cref="Breaths"/> bubbles.</summary>
        public bool Lather(SaltLab lab)
        {
            if (breaths > 0 || !CanUse(lab, Room.Wash)) return false;
            Spend(lab, Room.Wash); breaths = Breaths;
            return true;
        }
        /// <summary>One bubble is begun; it counts only when it is let go in time.</summary>
        public bool Blow() { if (breaths == 0) return false; breaths--; return true; }
        public int Free(SaltLab lab, int size) { record = Math.Max(record, size); return Done(lab, Room.Wash); }

        private void Spend(SaltLab lab, Room room) { if (used[(int)room] == 0) return; if (Piece(lab, room)) lab.makes.pieces[(int)Key(room)]--; else lab.workshop.Give(Good(room), 1); }
        private int Done(SaltLab lab, Room room)
        {
            int i = (int)room, coins = used[i]++ == 0 ? FirstPay : day[i] != lab.day ? Pay : 0;
            day[i] = lab.day;
            return coins;
        }
    }
}
