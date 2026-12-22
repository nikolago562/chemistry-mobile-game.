using System;

namespace ChemistryGame
{
    /// <summary>
    /// What the connected lab and the school give each other (HANDOFF §5, Phase 7): materials gathered outside, problems the
    /// lab's products solve, equipment for sale, and exhibits. Nothing here is required: every price can be paid with sold jars.
    /// </summary>
    [Serializable]
    public sealed class SaltSchool
    {
        public enum Ware { Pleated, Warm }
        public enum Piece { Salt, Line, Lamp }
        public const int IceJars = 2, IcePay = 45, LampPay = 50, FirstPicturePay = 40, PicturePay = 20, WiresOff = 15, MaxRocks = 9, MaxFlowers = 6;

        public bool visited, iceGone, lampLit, wires, pleated, warm;
        /// <summary>One bit per person the player has already heard out.</summary>
        public int met;
        /// <summary>Portions the gathered rock salt still enriches, flowers for paint, and the lab days they were last gathered on (0: never).</summary>
        public int rocks, rocksDay, flowers, flowersDay, pictures, pictureDay;
        public bool[] shown = new bool[3];

        public static int Price(Ware ware) => ware == Ware.Pleated ? 40 : 60;
        public static int Prize(Piece exhibit) => exhibit == Piece.Salt ? 20 : exhibit == Piece.Line ? 40 : 60;
        public int Shown { get { int n = 0; foreach (bool s in shown) if (s) n++; return n; } }
        public bool Has(Ware ware) => ware == Ware.Pleated ? pleated : warm;

        // ------------------------------------------------------------ gathering, once a lab day

        public bool Dig(SaltLab lab) { if (rocksDay == lab.day || rocks >= MaxRocks) return false; rocksDay = lab.day; rocks = Math.Min(MaxRocks, rocks + 3); return true; }
        public bool Pick(SaltLab lab) { if (flowersDay == lab.day || flowers >= MaxFlowers) return false; flowersDay = lab.day; flowers = Math.Min(MaxFlowers, flowers + 2); return true; }

        // ------------------------------------------------------------ people; each returns the coins it pays, 0 when nothing happened

        public bool CanPaint(SaltLab lab) => lab.jars > 0 && flowers > 0 && pictureDay != lab.day;
        public int Paint(SaltLab lab)
        {
            if (!CanPaint(lab)) return 0;
            lab.jars--; flowers--; pictureDay = lab.day;
            return ++pictures == 1 ? FirstPicturePay : PicturePay;
        }
        public bool CanMelt(SaltLab lab) => !iceGone && lab.jars >= IceJars;
        public int Melt(SaltLab lab) { if (!CanMelt(lab)) return 0; lab.jars -= IceJars; iceGone = true; return IcePay; }
        public bool CanLight(SaltLab lab) => !lampLit && lab.battery.worked;
        public int Light(SaltLab lab) { if (!CanLight(lab)) return 0; lampLit = true; return LampPay; }

        // ------------------------------------------------------------ shop and hall

        public bool Buy(Ware ware, ref int coins)
        {
            if (Has(ware) || coins < Price(ware)) return false;
            coins -= Price(ware);
            if (ware == Ware.Pleated) pleated = true; else warm = true;
            return true;
        }
        public bool CanShow(Piece exhibit, SaltLab lab) => !shown[(int)exhibit] &&
            (exhibit == Piece.Salt ? lab.jars > 0 : exhibit == Piece.Line ? lab.tubeBuilt && lab.tankBuilt : lab.battery.designs.Count > 0);
        public int Show(Piece exhibit, SaltLab lab)
        {
            if (!CanShow(exhibit, lab)) return 0;
            if (exhibit == Piece.Salt) lab.jars--;
            shown[(int)exhibit] = true;
            return Prize(exhibit);
        }
    }
}
