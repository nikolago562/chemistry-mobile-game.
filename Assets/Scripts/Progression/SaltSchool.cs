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
        public const int IceJars = 2, IcePay = 45, LampPay = 50, FirstPicturePay = 40, PicturePay = 20, WiresOff = 15, LampJars = 1, MaxRocks = 9, MaxFlowers = 6;

        /// <summary>There is something to bring to school: a jar, the greenhouse's call, or a second result from the workshop.</summary>
        public static bool Calls(SaltLab lab) => lab.packed > 0 || lab.workshop.Calls || !lab.LineStarted && lab.workshop.rooms > 1;
        public bool visited, iceGone, lampLit, wires, pleated, warm;
        /// <summary>One bit per person the player has already heard out.</summary>
        public int met;
        /// <summary>Portions the gathered rock salt still enriches, flowers for paint, and the lab days they were last gathered on (0: never).</summary>
        public int rocks, rocksDay, flowers, flowersDay, pictures, pictureDay;
        public bool[] shown = new bool[3];
        public SaltGarden garden = new SaltGarden();
        public SaltValve valve = new SaltValve();
        public SaltInk ink = new SaltInk();
        public SaltShow show = new SaltShow();

        // ------------------------------------------------------------ Nika's lights: any number a day, nothing to bring

        /// <summary>What the next light needs of the liquid in it: a strong current, a weak one, or none.</summary>
        public enum Wish { Bright, Dim, Sealed }
        public const int FirstLightPay = 10, LightSlots = 6;
        /// <summary>Lights made so far, the lab day of the last one, and how many were already up when that day began.</summary>
        public int lights, lightsDay, lightsBefore;
        /// <summary>Models made for someone's question at the model table. They are knowledge, never materials.</summary>
        public bool ionModel, waterModel;
        public Wish Wanted => (Wish)(lights % 3);
        /// <summary>Nika paints a light the night after it was made.</summary>
        public int Painted(SaltLab lab) => lightsDay == lab.day ? lightsBefore : lights;

        /// <summary>Colourless liquids and how well each conducts in the tester (0 to 1, simplified).</summary>
        public static readonly (string name, float flow, string why)[] Samples =
        {
            ("გამოხდილი წყალი", 0, "მასში თითქმის არაფერია გახსნილი, ამიტომ დენი ვერ გადის."),
            ("შაქრიანი წყალი", 0, "შაქარი იხსნება, მაგრამ მის მოლეკულებს მუხტი არ აქვს."),
            ("სპირტი", 0, "სპირტის მოლეკულებს მუხტი არ აქვს."),
            ("წყაროს წყალი", 0.3f, "ცოტა გახსნილი მინერალი დენს სუსტად ატარებს."),
            ("ძმარი", 0.4f, "მჟავის მხოლოდ მცირე ნაწილი იშლება იონებად."),
            ("მარილწყალი", 1, "მარილი იონებად იშლება, იონები კი დენს ატარებს."),
            ("სოდიანი წყალი", 0.85f, "სოდაც იონებად იხსნება, იონები კი დენს ატარებს."),
        };
        public static Wish Suits(int sample) => Samples[sample].flow > 0.6f ? Wish.Bright : Samples[sample].flow > 0 ? Wish.Dim : Wish.Sealed;

        /// <summary>The four unnamed cups of the next light: all three kinds are there. They follow from the count, so leaving changes nothing.</summary>
        public int[] Cups()
        {
            var random = new Random(lights * 31 + 5);
            int[] cups = { random.Next(0, 3), random.Next(3, 5), random.Next(5, 7), 0 };
            do cups[3] = random.Next(Samples.Length); while (Array.IndexOf(cups, cups[3]) < 3);
            for (int i = 3; i > 0; i--) { int j = random.Next(i + 1); (cups[i], cups[j]) = (cups[j], cups[i]); }
            return cups;
        }

        /// <summary>Fills the next light. A wrong liquid costs nothing; the first good one of a lab day pays.</summary>
        public bool Fill(int sample, SaltLab lab, out int pay)
        {
            pay = 0;
            if (Suits(sample) != Wanted) return false;
            if (lightsDay != lab.day) { lightsDay = lab.day; lightsBefore = lights; pay = FirstLightPay; }
            lights++;
            return true;
        }

        public static int Price(Ware ware) => ware == Ware.Pleated ? 40 : 60;
        public static int Prize(Piece exhibit) => exhibit == Piece.Salt ? 20 : exhibit == Piece.Line ? 40 : 60;
        public int Shown { get { int n = 0; foreach (bool s in shown) if (s) n++; return n; } }
        public bool Has(Ware ware) => ware == Ware.Pleated ? pleated : warm;

        // ------------------------------------------------------------ gathering, once a lab day

        public bool Dig(SaltLab lab) { if (rocksDay == lab.day || rocks >= MaxRocks) return false; rocksDay = lab.day; rocks = Math.Min(MaxRocks, rocks + 3); return true; }
        public bool Pick(SaltLab lab) { if (flowersDay == lab.day || flowers >= MaxFlowers) return false; flowersDay = lab.day; flowers = Math.Min(MaxFlowers, flowers + 2); return true; }

        // ------------------------------------------------------------ people; each returns the coins it pays, 0 when nothing happened

        public bool CanPaint(SaltLab lab) => lab.SaltJars > 0 && flowers > 0 && pictureDay != lab.day;
        public int Paint(SaltLab lab)
        {
            if (!CanPaint(lab)) return 0;
            lab.TakeJars(1); flowers--; pictureDay = lab.day;
            return ++pictures == 1 ? FirstPicturePay : PicturePay;
        }
        public bool CanMelt(SaltLab lab) => !iceGone && lab.SaltJars >= IceJars;
        public int Melt(SaltLab lab) { if (!CanMelt(lab)) return 0; lab.TakeJars(IceJars); iceGone = true; return IcePay; }
        /// <summary>With the lamp bench's own battery (the lent set goes back, so it cannot stay in the hall), or with salt for the one Nika has built.</summary>
        public bool CanLight(SaltLab lab) => !lampLit && (lab.LineStarted ? lab.lampPinned && lab.battery.worked : lab.SaltJars >= LampJars);
        public int Light(SaltLab lab) { if (!CanLight(lab)) return 0; if (!lab.LineStarted) lab.TakeJars(LampJars); lampLit = true; return LampPay; }

        // ------------------------------------------------------------ shop and hall

        public bool Buy(Ware ware, ref int coins)
        {
            if (Has(ware) || coins < Price(ware)) return false;
            coins -= Price(ware);
            if (ware == Ware.Pleated) pleated = true; else warm = true;
            return true;
        }
        public bool CanShow(Piece exhibit, SaltLab lab) => !shown[(int)exhibit] &&
            (exhibit == Piece.Salt ? lab.SaltJars > 0 : exhibit == Piece.Line ? lab.tubeBuilt && lab.tankBuilt : lab.battery.designs.Count > 0);
        public int Show(Piece exhibit, SaltLab lab)
        {
            if (!CanShow(exhibit, lab)) return 0;
            if (exhibit == Piece.Salt) lab.TakeJars(1);
            shown[(int)exhibit] = true;
            return Prize(exhibit);
        }
    }
}
