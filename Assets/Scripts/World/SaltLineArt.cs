using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// The salt line as one set, at the student's scale: filter, dishes, chute, packer and shelf share the benches' warm outline,
    /// oak bases, brass fittings and green casing. What moves (drops, heaps, the servicing arm) is drawn on its own.
    /// </summary>
    public static class SaltLineArt
    {
        private static readonly Color32 Ink = RoomArt.Ink, Green = RoomArt.Steel, PaleGreen = RoomArt.PaleSteel, Brass = new Color32(214, 160, 84, 255), DarkBrass = RoomArt.Brass,
            Oak = new Color32(185, 125, 77, 255), PaleOak = new Color32(222, 170, 110, 255), DarkOak = new Color32(112, 72, 53, 255), Dark = new Color32(60, 70, 66, 255),
            Glass = new Color32(214, 238, 225, 255), DeepGlass = new Color32(158, 194, 196, 255), Water = new Color32(120, 190, 214, 255), Pale = new Color32(206, 228, 240, 255),
            Murky = new Color32(190, 164, 116, 255), Sand = new Color32(214, 178, 112, 255), Paper = new Color32(248, 240, 220, 255), Fold = new Color32(222, 208, 180, 255), Salt = new Color32(252, 254, 255, 255);
        /// <summary>Above the bench top: the bottom of the beaker on the stand, where the funnel's stem ends, and what a full beaker adds.</summary>
        public const float BeakerFloor = 4 / 24f, StemEnd = 18 / 24f, BeakerDepth = 11 / 24f;
        private const int Density = LabFixtures.PixelsPerUnit;

        private static void Base(Px p, int from, int to) { p.Box(from, 0, to, 3, Oak, Ink); p.Fill(from + 1, 2, to - 1, 2, PaleOak); }

        /// <summary>The one beaker of the lab, 13 by 15: on the stand and in the hand.</summary>
        private static void Beaker(Px p, int x, int y, int fill, bool murky)
        {
            p.Fill(x, y, x + 12, y + 13, Ink); p.Fill(x + 1, y + 1, x + 11, y + 13, Glass);
            p.Fill(x, y + 14, x + 1, y + 14, Ink); p.Fill(x + 11, y + 14, x + 12, y + 14, Ink); // an open rim
            if (fill > 0) { p.Fill(x + 1, y + 1, x + 11, y + fill, murky ? Murky : Water); p.Fill(x + 1, y + fill, x + 11, y + fill, murky ? Sand : Pale); }
            if (murky) for (int i = 0; i < fill; i++) p.Dot(x + 2 + i * 5 % 9, y + 1 + i * 3 % fill, DarkOak);
            p.Fill(x + 2, y + 4, x + 2, y + 11, Color.white);
            for (int mark = 4; mark <= 10; mark += 3) p.Fill(x + 9, y + mark, x + 10, y + mark, DeepGlass);
        }

        /// <summary>A jar of salt with its brass lid, the same on the shelf, at the dishes and in the crate.</summary>
        private static void Jar(Px p, int x, int y, int w, int h, int fill)
        {
            p.Fill(x, y, x + w - 1, y + h - 3, Ink); p.Fill(x + 1, y + 1, x + w - 2, y + h - 4, Glass);
            if (fill > 0) p.Fill(x + 1, y + 1, x + w - 2, y + fill, Salt);
            p.Fill(x + w - 2, y + 1, x + w - 2, y + h - 4, DeepGlass);
            p.Fill(x + 1, y + h - 3, x + w - 2, y + h - 1, Ink); p.Fill(x + 2, y + h - 2, x + w - 3, y + h - 2, Brass);
        }

        public static Sprite Stand(bool paper, int funnel, int sand, bool beaker, int level, bool murkyFunnel, bool murkyBeaker) =>
            DecorArt.Paint($"line_stand_{paper}_{funnel}_{sand}_{beaker}_{level}_{murkyFunnel}_{murkyBeaker}", 32, 38, p =>
            {
                Base(p, 1, 29);
                p.Fill(4, 4, 7, 35, Ink); p.Fill(5, 4, 5, 34, Brass); p.Fill(6, 4, 6, 34, DarkBrass);
                p.Fill(3, 26, 13, 29, Ink); p.Fill(4, 27, 12, 28, Brass); // the clamp that holds the funnel
                if (beaker) Beaker(p, 12, 3, level * 11 / 6, murkyBeaker);
                for (int y = 0; y < 13; y++)
                {
                    int half = 2 + y * 9 / 12;
                    p.Fill(18 - half, 22 + y, 18 + half, 22 + y, Ink);
                    bool wet = funnel > 0 && y < 3 + funnel * 2;
                    var inside = y > 0 && y <= sand ? Sand : wet ? murkyFunnel ? Murky : Water : paper ? Paper : Glass;
                    p.Fill(18 - half + 1, 22 + y, 18 + half - 1, 22 + y, inside);
                    if (paper && !wet && y > sand && y > 4) { p.Dot(18 - half / 2, 22 + y, Fold); p.Dot(18 + half / 2, 22 + y, Fold); }
                    if (!paper && !wet && y > 3) p.Dot(18 - half + 2, 22 + y, Color.white);
                }
                p.Fill(6, 35, 30, 35, Ink); p.Fill(8, 36, 28, 36, paper ? Paper : Pale); p.Fill(7, 36, 7, 36, Ink); p.Fill(29, 36, 29, 36, Ink); // the rim
                p.Fill(17, 18, 19, 21, Ink); p.Fill(18, 18, 18, 21, Glass);
            }, Density);

        public static Sprite Dish(bool wide, int level, int crystals, bool sandy) =>
            DecorArt.Paint($"line_dish_{wide}_{level}_{crystals}_{sandy}", wide ? 26 : 18, 14, p =>
            {
                int w = p.W;
                p.Fill(3, 0, w - 4, 1, Ink); p.Fill(1, 1, w - 2, 11, Ink); p.Fill(0, 10, w - 1, 12, Ink); // a foot, a bowl and a lip
                p.Fill(2, 2, w - 3, 11, DeepGlass); p.Fill(1, 11, w - 2, 11, Glass);
                if (level > 0) { p.Fill(2, 2, w - 3, 1 + level, sandy ? Murky : Water); p.Fill(2, 1 + level, w - 3, 1 + level, sandy ? Sand : Pale); }
                for (int i = 0; i < crystals * (wide ? 4 : 3); i++)
                {
                    int x = 3 + i * 7 % (w - 7), y = 2 + i / ((w - 6) / 3) * 2;
                    p.Fill(x, y, x + 1, y + 1, sandy && i % 3 == 0 ? Sand : Salt);
                }
                p.Fill(3, 6, 3, 9, Color.white);
            }, Density);

        /// <summary>The beaker as it is carried.</summary>
        public static Sprite Carried(int level, bool murky) => DecorArt.Paint($"line_beaker_{level}_{murky}", 13, 15, p => Beaker(p, 0, 0, level * 11 / 8, murky), Density);
        public static Sprite SaltJar(int level) => DecorArt.Paint("line_jar_" + level, 15, 18, p => Jar(p, 0, 0, 15, 18, level * 13 / 8), Density);

        public static Sprite Tank(int level) => DecorArt.Paint("line_tank_" + level, 34, 17, p =>
        {
            p.Fill(14, 0, 17, 5, Ink); p.Fill(15, 0, 15, 5, Brass); p.Fill(16, 0, 16, 5, DarkBrass); // stands on the funnel's post
            p.Fill(0, 4, 24, 14, Ink); p.Fill(1, 5, 23, 13, Glass);
            if (level > 0) { p.Fill(1, 5, 23, 5 + level, Murky); p.Fill(1, 5 + level, 23, 5 + level, Sand); }
            p.Fill(4, 4, 5, 14, DarkBrass); p.Fill(19, 4, 20, 14, DarkBrass); p.Fill(2, 8, 2, 12, Color.white);
            p.Box(0, 14, 24, 16, Oak, Ink);
            p.Fill(24, 5, 30, 8, Ink); p.Fill(27, 2, 30, 8, Ink); p.Fill(24, 6, 29, 7, Brass); p.Fill(28, 3, 29, 7, Brass); p.Fill(25, 9, 28, 10, Ink); p.Fill(26, 9, 27, 9, Brass);
        }, Density);

        /// <summary>How high the tube runs, in pixels, from the stem (0) to over the left dish (1).</summary>
        public static float TubeY(float t) => Mathf.Lerp(10, 5, t) - 4 * Mathf.Sin(t * Mathf.PI);
        /// <summary>From the funnel's stem on one bench to over the left dish on the other, where it turns down.</summary>
        public static Sprite Tube(int length) => DecorArt.Paint("line_tube_" + length, length + 3, 15, p =>
        {
            p.Fill(length - 2, 0, length + 2, 8, Ink); p.Fill(length - 1, 0, length + 1, 7, DeepGlass);
            for (int x = 0; x <= length; x++)
            {
                int y = Mathf.RoundToInt(TubeY(x / (float)length));
                p.Fill(x, y, x, y + 4, Ink);
            }
            for (int x = 0; x <= length; x++)
            {
                int y = Mathf.RoundToInt(TubeY(x / (float)length));
                p.Fill(x, y + 1, x, y + 2, DeepGlass); p.Dot(x, y + 3, Glass);
            }
            p.Fill(0, 9, 2, 14, Ink); p.Fill(0, 10, 1, 13, Brass); // brass where it leaves the funnel
        }, Density, Vector2.zero);

        /// <summary>The storage shelf with its jars, three to a board.</summary>
        public static Sprite Shelf(int jars) => DecorArt.Paint("line_shelf_" + jars, 42, 42, p =>
        {
            p.Fill(2, 0, 6, 3, Ink); p.Fill(35, 0, 39, 3, Ink); p.Fill(3, 1, 5, 3, DarkOak); p.Fill(36, 1, 38, 3, DarkOak);
            p.Box(0, 3, 41, 38, DarkOak, Ink); p.Fill(1, 4, 2, 37, Oak); p.Fill(39, 4, 40, 37, Oak); p.Fill(3, 4, 3, 37, Ink); p.Fill(38, 4, 38, 37, Ink);
            foreach (int y in new[] { 4, 20 }) { p.Fill(1, y - 1, 40, y - 1, Ink); p.Fill(1, y, 40, y + 1, Oak); p.Fill(1, y + 2, 40, y + 2, PaleOak); }
            p.Box(0, 36, 41, 40, Oak, Ink); p.Fill(1, 38, 40, 39, RoomArt.Cream); p.Fill(2, 41, 39, 41, Ink);
            for (int i = 0; i < jars; i++) Jar(p, 5 + i % 3 * 11, i < 3 ? 23 : 7, 10, 12, 6);
        }, Density);

        /// <summary>A green cabinet with its works behind glass: salt goes in at the hopper, jars come down the chute into the crate.</summary>
        /// <param name="turn">0 at rest, then 1 to 3 while it packs.</param>
        public static Sprite Packer(int jars, int turn) => DecorArt.Paint($"line_packer_{jars}_{turn}", 64, 42, p =>
        {
            int press = turn == 2 ? 0 : turn == 0 ? 1 : 3; // the plunger on top goes down on a jar
            p.Fill(19, 31, 22, 36 + press, Ink); p.Fill(20, 31, 21, 35 + press, Brass); p.Fill(16, 35 + press, 25, 38 + press, Ink); p.Fill(17, 36 + press, 24, 37 + press, Brass);
            for (int y = 0; y < 8; y++) { int left = 7 - y; p.Fill(left, 10 + y, 14, 10 + y, Ink); p.Fill(left + 1, 10 + y, 13, 10 + y, y > 5 ? Salt : y > 4 ? PaleGreen : Green); }
            p.Fill(0, 17, 14, 18, Ink); p.Fill(1, 18, 13, 18, Brass); // the hopper's rim, where the chute ends
            p.Box(10, 0, 32, 28, Green, Ink); p.Fill(11, 26, 31, 27, PaleGreen); p.Fill(11, 1, 31, 3, DarkOak); p.Fill(31, 4, 31, 25, Dark);
            p.Box(8, 28, 34, 31, Oak, Ink); p.Fill(9, 30, 33, 30, PaleOak);
            p.Box(13, 8, 29, 24, Dark, Ink);
            Gear(p, 18.5f, 18.5f, 4.2f, turn / 3f); Gear(p, 24.5f, 13, 3.2f, 0.5f - turn / 3f);
            foreach (int x in new[] { 12, 30 }) { p.Dot(x, 5, Brass); p.Dot(x, 25, Brass); }
            for (int x = 0; x < 6; x++) { int y = 13 - x; p.Fill(31 + x, y, 31 + x, y + 2, Ink); p.Dot(31 + x, y + 2, Brass); }
            p.Box(35, 0, 63, 18, Oak, Ink); p.Fill(36, 1, 62, 15, DarkOak);
            for (int i = 0; i < jars; i++)
            {
                int x = 37 + i % 6 * 4 + (i % 6 > 2 ? 1 : 0), y = i < 6 ? 2 : 9;
                p.Fill(x, y, x + 3, y + 5, Ink); p.Fill(x + 1, y + 1, x + 2, y + 3, Salt); p.Fill(x + 1, y + 5, x + 2, y + 5, Brass);
            }
            p.Fill(35, 7, 63, 7, Ink); p.Fill(36, 8, 62, 8, PaleOak); p.Fill(36, 0, 62, 0, Ink); p.Fill(36, 1, 62, 1, PaleOak); p.Fill(36, 16, 62, 17, Oak); p.Fill(36, 17, 62, 17, PaleOak);
            if (turn == 1 || turn == 3) Jar(p, turn == 1 ? 32 : 37, turn == 1 ? 15 : 19, 8, 10, 4);
        }, Density);
        private static void Gear(Px p, float x, float y, float r, float turn)
        {
            for (int tooth = 0; tooth < 6; tooth++)
            {
                float a = (tooth + turn) * Mathf.PI / 3;
                int tx = Mathf.RoundToInt(x + r * Mathf.Cos(a) - 0.5f), ty = Mathf.RoundToInt(y + r * Mathf.Sin(a) - 0.5f);
                p.Fill(tx, ty, tx + 1, ty + 1, DarkBrass);
            }
            p.Disc(x, y, r - 0.6f, Brass); p.Disc(x, y, 1.1f, Ink);
        }

        /// <summary>The green chute from under the dishes, along the bench top and up to the hopper's rim.</summary>
        /// <param name="flat">Room units it runs level before it climbs.</param>
        public static Sprite Chute(float flat, float slope) => DecorArt.Paint("line_chute", 89, 21, p =>
        {
            for (int x = 0; x < 89; x++)
            {
                int y = Mathf.RoundToInt(Mathf.Max(0, x / 24f - flat) * slope * 24);
                p.Fill(x, y, x, y + 5, Ink); p.Fill(x, y + 1, x, y + 2, Green); p.Fill(x, y + 3, x, y + 4, PaleGreen);
                if (x % 22 < 2) p.Fill(x, y + 1, x, y + 4, Brass);
            }
        }, Density, Vector2.zero);
        public static Sprite Heap => DecorArt.Paint("line_heap", 12, 8, p => { p.Fill(0, 0, 11, 3, Ink); p.Fill(2, 3, 9, 5, Ink); p.Fill(4, 5, 7, 7, Ink); p.Fill(1, 1, 10, 2, Salt); p.Fill(3, 3, 8, 4, Salt); p.Fill(5, 5, 6, 6, Salt); p.Fill(7, 1, 10, 1, Pale); }, Density);

        /// <summary>Narrower than the door, so it stays clear of the wall beside it.</summary>
        public static Sprite Doormat => DecorArt.Paint("line_doormat", 42, 15, p =>
        {
            for (int y = 0; y < 15; y += 2) { p.Dot(0, y, PaleOak); p.Dot(41, y, PaleOak); }
            p.Box(1, 0, 40, 14, Oak, DarkOak); p.Box(4, 3, 37, 11, PaleOak, DarkOak);
            for (int x = 6; x < 36; x++) for (int y = 5; y < 10; y++) if ((x + y) % 4 == 0) p.Dot(x, y, Oak);
        }, Density, new Vector2(0.5f, 0.5f));

        /// <summary>A small arm at the filter: it lifts the paper, shakes the sand out and refills the tank.</summary>
        public static Sprite Servicer(int swing) => DecorArt.Paint("line_servicer_" + swing, 24, 30, p =>
        {
            p.Box(2, 0, 12, 6, Green, Ink); p.Fill(3, 5, 11, 5, PaleGreen);
            p.Fill(5, 6, 8, 23, Ink); p.Fill(6, 6, 6, 23, Brass); p.Fill(7, 6, 7, 23, DarkBrass);
            int hand = 14 + swing * 3;
            p.Fill(7, 22, hand, 25, Ink); p.Fill(8, 23, hand - 1, 24, Brass); p.Fill(hand - 1, 18, hand + 1, 23, Ink); p.Fill(hand, 19, hand, 22, DarkBrass);
            p.Disc(6.5f, 23.5f, 3.3f, Ink); p.Disc(6.5f, 23.5f, 2, Brass);
        }, Density);
    }
}
