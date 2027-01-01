using UnityEngine;
using Kind = ChemistryGame.Dream.Kind;

namespace ChemistryGame
{
    /// <summary>Everything of Phase 9.6 that is painted: sleepy molecules, dream skies, the floating bed, the clock and the bedroom's night things.</summary>
    public static class DreamArt
    {
        private const float Unit = LabFixtures.PixelsPerUnit;
        private static Color32 C(byte r, byte g, byte b, byte a = 255) => new Color32(r, g, b, a);
        private static readonly Color32 Ink = RoomArt.Ink, Wood = C(166, 106, 66), WoodLight = C(222, 164, 104), WoodDeep = C(112, 68, 46), Cream = C(250, 238, 210), Gold = C(244, 200, 104);
        private static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
        private static readonly Color32 H = C(246, 242, 232), O = C(228, 88, 76), Coal = C(92, 92, 110);

        // ------------------------------------------------------------ molecules

        private static void Ball(Px p, float x, float y, float r, Color32 c)
        {
            p.Disc(x, y, r + 1.3f, Ink); p.Disc(x, y, r, Color32.Lerp(c, C(60, 34, 80), 0.28f)); p.Disc(x - 0.5f, y + 0.8f, r - 1.3f, c); if (r > 4) p.Disc(x - r * 0.38f, y + r * 0.45f, r * 0.2f, Color32.Lerp(c, Color.white, 0.7f));
        }
        /// <summary>Closed eyes while it sleeps, open ones and pink cheeks when it is where it belongs.</summary>
        private static void Face(Px p, int x, int y, bool awake, bool light = false)
        {
            Color32 line = light ? C(255, 246, 230) : C(58, 38, 54); if (awake) { foreach (int s in new[] { -4, 3 }) { p.Fill(x + s, y, x + s + 1, y + 2, line); p.Dot(x + s * 2 - (s > 0 ? 0 : -1), y - 2, C(255, 150, 150)); } p.Fill(x - 1, y - 3, x + 1, y - 3, line); p.Dot(x - 2, y - 2, line); p.Dot(x + 2, y - 2, line); }
            else { foreach (int s in new[] { -5, 3 }) { p.Fill(x + s, y, x + s + 2, y, line); p.Dot(x + s, y + 1, line); } p.Fill(x, y - 3, x, y - 3, line); }
        }
        public static Sprite Molecule(Kind kind, bool awake) => DecorArt.Paint("dream_" + kind + awake, 48, 40, p =>
        {
            const float x = 23.5f, y = 19.5f;
            switch (kind)
            {
                case Kind.Water: Ball(p, 10, 12, 5.5f, H); Ball(p, 37, 12, 5.5f, H); Ball(p, x, 22, 10.5f, O); Face(p, 23, 22, awake); break;
                case Kind.Sodium: Ball(p, x, y, 9.5f, C(184, 146, 232)); Face(p, 23, 19, awake); break;
                case Kind.Chloride: Ball(p, x, y, 12.5f, C(118, 200, 112)); Face(p, 23, 19, awake); break;
                case Kind.Carbon: Ball(p, 8, y, 7, O); Ball(p, 39, y, 7, O); Ball(p, x, y, 10, Coal); Face(p, 23, 19, awake, true); break;
                case Kind.Carbonate: Ball(p, 9, 11, 6.5f, O); Ball(p, 38, 11, 6.5f, O); Ball(p, x, 32, 6.5f, O); Ball(p, x, 18, 9.5f, Coal); Face(p, 23, 17, awake, true); break;
                case Kind.Acid: Ball(p, x, y, 6, H); p.Dot(21, 19, Ink); p.Dot(26, 19, Ink); p.Dot(23, 17, Ink); p.Dot(24, 17, Ink); break;
                case Kind.Base: Ball(p, 36, 23, 5.5f, H); Ball(p, 22, y, 10, O); Face(p, 21, 19, awake); break;
                case Kind.Calcium: Ball(p, x, y, 12, C(240, 206, 130)); Face(p, 23, 19, awake); break;
                case Kind.Chalk: Ball(p, 37, 9, 5, O); Ball(p, 42, 21, 5, O); Ball(p, 33, 29, 5, O); Ball(p, 34, 19, 7.5f, Coal); Ball(p, 15, 19, 12, C(240, 206, 130)); Face(p, 15, 19, awake); break;
                case Kind.Purple: case Kind.Pink: case Kind.Blue:
                    var dye = kind == Kind.Purple ? C(158, 108, 206) : kind == Kind.Pink ? C(242, 130, 170) : C(98, 142, 232); for (int k = 0; k < 6; k++) Ball(p, x + Mathf.Cos(k * 1.047f) * 11, y + Mathf.Sin(k * 1.047f) * 10.5f, 6, Color32.Lerp(dye, Color.white, 0.2f)); p.Disc(x, y, 10, dye); Face(p, 23, 19, awake); break;
                case Kind.CopperIon: Ball(p, x, y, 9.5f, C(84, 150, 236)); Face(p, 23, 19, awake); break;
                case Kind.Copper: Ball(p, x, y, 12.5f, C(232, 136, 82)); Face(p, 23, 19, awake); break;
                case Kind.Sulfate: foreach (var (dx, dy) in new[] { (-11, -8), (11, -8), (-9, 11), (9, 11) }) Ball(p, x + dx, y + dy, 6, O); Ball(p, x, y, 9.5f, C(248, 216, 96)); Face(p, 23, 19, awake); break;
                case Kind.Zinc: Ball(p, x, y, 12.5f, C(166, 180, 200)); Face(p, 23, 19, awake); break;
                case Kind.ZincIon: Ball(p, x, y, 9, C(204, 214, 226)); Face(p, 23, 19, awake); break;
                case Kind.Electron: foreach (var (dx, dy, n) in new[] { (0, 1, 7), (1, 0, 7) }) for (int k = -n; k <= n; k++) { int w = (n - Mathf.Abs(k)) / 3; for (int q = -w; q <= w; q++) p.Dot(23 + k * dx + q * dy, 19 + k * dy + q * dx, C(255, 226, 110)); } p.Disc(23, 19, 3.4f, C(255, 250, 206)); p.Dot(22, 19, Ink); p.Dot(25, 19, Ink); break;
                case Kind.Hydrogen: Ball(p, 17, y, 7.5f, H); Ball(p, 30, y, 7.5f, H); Face(p, 23, 19, awake); break;
                case Kind.Oxygen: Ball(p, 14, y, 10, O); Ball(p, 33, y, 10, O); Face(p, 23, 19, awake); break;
                case Kind.Peroxide: Ball(p, 6, 27, 4.5f, H); Ball(p, 41, 12, 4.5f, H); Ball(p, 15, 20, 9, O); Ball(p, 32, 20, 9, O); Face(p, 23, 19, awake); break;
                case Kind.Fat: Ball(p, 9, y, 8, C(120, 160, 120)); for (int k = 0; k < 3; k++) for (int i = 0; i < 8; i++) Ball(p, 18 + i * 3.6f, 7 + k * 12.5f + (i % 2) * 2, 2.6f, C(238, 196, 88)); Face(p, 9, 19, awake); break;
                case Kind.Tail: for (int i = 0; i < 8; i++) Ball(p, 46 - i * 3.5f, 18 + (i % 2) * 3, 3, C(238, 196, 88)); Ball(p, 11, 29, 5, O); Ball(p, 11, y, 9.5f, O); Face(p, 11, 19, awake); break;
                case Kind.Glycerol: foreach (int dx in new[] { -12, 0, 12 }) Ball(p, x + dx, 28, 4.5f, H); Ball(p, x, 17, 11, C(120, 160, 120)); Face(p, 23, 16, awake); break;
                case Kind.Soda: Ball(p, 9, 11, 6.5f, O); Ball(p, 38, 11, 6.5f, O); Ball(p, x, 32, 6.5f, O); Ball(p, 34, 34, 4, H); Ball(p, x, 18, 9.5f, Coal); Face(p, 23, 17, awake, true); break;
                default: Ball(p, 6, 27, 4, H); Ball(p, 5, 14, 4, H); Ball(p, 14, 30, 4, H); Ball(p, 14, 20, 8, Coal); Ball(p, 39, 29, 6, O); Ball(p, 39, 11, 6, O); Ball(p, 29, 20, 8.5f, Coal); Face(p, 21, 19, awake, true); break;
            }
        }, 16, Middle);

        // ------------------------------------------------------------ the dream's world

        public const int SkyWide = 320, SkyHigh = 144;
        /// <summary>A night sky in two colours with stars and a bank of clouds along the bottom.</summary>
        public static Sprite Sky(Color32 top, Color32 low) => DecorArt.Paint("dream_sky_" + top.r + "_" + top.g + "_" + top.b + "_" + low.r + "_" + low.g, SkyWide, SkyHigh, p =>
        {
            for (int y = 0; y < SkyHigh; y++) for (int x = 0; x < SkyWide; x++) { float t = y / (SkyHigh - 1f) * 9 + ((x + y) % 2 == 0 ? 0.25f : -0.25f); p.Dot(x, y, Color32.Lerp(low, top, Mathf.Round(t) / 9)); }
            var random = new System.Random(top.r * 7 + low.g); for (int i = 0; i < 70; i++) { int x = random.Next(SkyWide), y = random.Next(40, SkyHigh); p.Mix(x, y, Color.white, 0.35f + (float)random.NextDouble() * 0.5f); if (i % 9 != 0) continue; foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) p.Mix(x + dx, y + dy, Color.white, 0.45f); p.Dot(x, y, Color.white); }
            for (int layer = 0; layer < 3; layer++) { var c = Color32.Lerp(low, C(255, 244, 236), 0.16f + layer * 0.17f); for (int i = 0; i < 11; i++) p.Disc(i * 34 - 8 + layer * 13, 2 - layer * 6 + (i * 7 + layer * 5) % 9, 21 - layer * 2, c); }
        }, 16, Middle);
        /// <summary>Water to dream in: a soft body with a wavy, lighter top; white, to be tinted.</summary>
        public static Sprite Pool => DecorArt.Paint("dream_pool", 120, 60, p =>
        {
            for (int x = 0; x < 120; x++) { int top = 54 + Mathf.RoundToInt(Mathf.Sin(x * Mathf.PI * 2 / 30) * 2), edge = x < 4 ? 4 - x : x > 115 ? x - 115 : 0; for (int y = edge; y <= top - edge; y++) p.Dot(x, y, new Color(1, 1, 1, y > top - 3 ? 1 : y > top - 5 ? 0.7f : 0.5f)); }
        }, 16, Middle);
        public static Sprite Bubble => DecorArt.Paint("dream_bubble", 64, 64, p => { p.Disc(31.5f, 31.5f, 31.5f, C(255, 255, 255, 210)); p.Disc(31.5f, 31.5f, 30, C(220, 244, 255, 46)); p.Disc(20, 45, 5, C(255, 255, 255, 190)); p.Disc(26, 50, 2, C(255, 255, 255, 190)); }, 16, Middle);
        public static Sprite Leaf => DecorArt.Paint("dream_leaf", 92, 112, p =>
        {
            Color32 deep = C(104, 52, 128), mid = C(148, 84, 172), rim = C(196, 140, 208), vein = C(232, 204, 232); foreach (var (x, y, r) in new[] { (46, 62, 34), (26, 48, 22), (66, 48, 22), (24, 76, 20), (68, 76, 20), (46, 90, 20) }) p.Disc(x, y, r + 1.5f, Ink);
            foreach (var (x, y, r) in new[] { (46, 62, 34), (26, 48, 22), (66, 48, 22), (24, 76, 20), (68, 76, 20), (46, 90, 20) }) p.Disc(x, y, r, rim); foreach (var (x, y, r) in new[] { (46, 62, 32), (26, 48, 19), (66, 48, 19), (24, 76, 17), (68, 76, 17), (46, 90, 17) }) p.Disc(x, y, r, mid); p.Disc(46, 60, 24, deep);
            p.Fill(44, 2, 47, 98, vein); for (int k = 0; k < 4; k++) for (int i = 0; i < 22; i++) { p.Fill(44 - i, 30 + k * 16 + i / 2, 44 - i, 31 + k * 16 + i / 2, vein); p.Fill(47 + i, 30 + k * 16 + i / 2, 47 + i, 31 + k * 16 + i / 2, vein); }
        }, 16, Middle);
        /// <summary>A slab of metal to sit on; white, to be tinted.</summary>
        public static Sprite Plate => DecorArt.Paint("dream_plate", 40, 96, p => { p.Box(0, 0, 39, 95, C(214, 214, 222), Ink); p.Fill(1, 1, 3, 94, Color.white); p.Fill(35, 1, 38, 94, C(168, 168, 184)); for (int y = 8; y < 90; y += 13) p.Fill(8, y, 30, y, C(190, 190, 202)); }, 16, Middle);
        public static Sprite Key => DecorArt.Paint("dream_key", 190, 90, p =>
        {
            Color32 iron = C(132, 128, 142), light = C(178, 174, 188); p.Disc(42, 50, 41, Ink); p.Box(70, 34, 186, 66, iron, Ink); p.Box(126, 4, 184, 40, iron, Ink); p.Disc(42, 50, 39.5f, iron); p.Disc(42, 50, 14, Ink); p.Disc(42, 50, 12.5f, Color.clear); p.Fill(127, 34, 183, 40, iron); p.Fill(78, 62, 184, 64, light); p.Fill(148, 5, 152, 24, Ink); p.Fill(149, 4, 151, 23, Color.clear);
        }, 16, Middle);
        /// <summary>The player asleep in a bed that floats, with a cat at the feet.</summary>
        public static Sprite FloatingBed(int skin, int hair)
        {
            skin = Mathf.Clamp(skin, 0, PlayerAppearance.Skin.Length - 1); hair = Mathf.Clamp(hair, 0, PlayerAppearance.Hair.Length - 1);
            return DecorArt.Paint("dream_bed_" + skin + "_" + hair, 78, 50, p =>
            {
                Color32 face = PlayerAppearance.Skin[skin], locks = PlayerAppearance.Hair[hair], cover = C(74, 132, 138), deep = C(52, 100, 108), fur = C(232, 150, 82);
                foreach (var (x, y, r) in new[] { (12, 6, 7), (26, 4, 8), (42, 5, 8), (57, 4, 8), (68, 7, 6) }) p.Disc(x, y, r, C(238, 232, 250)); foreach (var (x, y, r) in new[] { (14, 9, 5), (30, 8, 6), (50, 8, 6) }) p.Disc(x, y, r, Color.white);
                p.Box(2, 10, 7, 42, Wood, Ink); p.Fill(3, 40, 6, 41, WoodLight); p.Box(70, 10, 75, 31, Wood, Ink); p.Box(6, 13, 71, 19, WoodDeep, Ink); p.Box(7, 18, 70, 25, Cream, Ink); p.Box(8, 24, 25, 32, Color.white, Ink); // bed, mattress, pillow
                p.Disc(20, 33, 8.6f, Ink); p.Disc(20, 33, 7.6f, locks); p.Disc(22, 32, 6, face); p.Fill(14, 36, 22, 39, locks); p.Fill(20, 32, 22, 32, Ink); p.Fill(25, 32, 26, 32, Ink); p.Fill(23, 29, 24, 29, Ink); p.Dot(19, 30, C(240, 140, 130)); p.Dot(27, 30, C(240, 140, 130));
                p.Box(28, 19, 71, 31, cover, Ink); p.Fill(29, 29, 70, 30, Cream); for (int x = 33; x < 70; x += 7) for (int y = 21; y < 28; y += 5) p.Fill(x, y, x + 1, y + 1, Gold); p.Fill(29, 20, 70, 20, deep);
                p.Disc(58, 35, 6.6f, Ink); p.Disc(58, 35, 5.5f, fur); p.Disc(50, 35, 4.9f, Ink); p.Disc(50, 35, 3.9f, fur); p.Fill(47, 38, 48, 40, Ink); p.Fill(52, 38, 53, 40, Ink); p.Fill(48, 35, 49, 35, Ink); p.Fill(52, 35, 53, 35, Ink); p.Fill(57, 39, 58, 40, C(196, 108, 56)); p.Fill(61, 38, 62, 39, C(196, 108, 56));
            }, 16, Middle);
        }

        // ------------------------------------------------------------ the clock

        /// <summary>A round window on the sky: the sun climbs and sinks, then the moon stands in it. Half an hour a picture.</summary>
        public static Sprite Dial(int half) => DecorArt.Paint("dream_dial_" + half, 34, 34, p =>
        {
            float hour = half / 2f, day = Mathf.InverseLerp(7.5f, 19.5f, hour); bool night = hour >= 19.75f; Color32 top = Sky(hour), low = Color32.Lerp(top, hour > 16.5f && hour < 20 ? C(255, 196, 120) : C(255, 246, 222), night ? 0.12f : 0.5f);
            p.Disc(16.5f, 16.5f, 16.9f, Ink); p.Disc(16.5f, 16.5f, 15.7f, Gold); p.Disc(16.5f, 16.5f, 13.4f, Ink);
            void In(int x, int y, Color32 c) { if ((x - 16.5f) * (x - 16.5f) + (y - 16.5f) * (y - 16.5f) <= 12.4f * 12.4f) p.Dot(x, y, c); }
            void Round(float cx, float cy, float r, Color32 c) { for (int y = 0; y < 34; y++) for (int x = 0; x < 34; x++) if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r) In(x, y, c); }
            for (int y = 0; y < 34; y++) for (int x = 0; x < 34; x++) In(x, y, Color32.Lerp(low, top, (y - 8) / 18f));
            if (night) { Round(17, 20, 5.4f, C(255, 246, 206)); Round(19.6f, 21.4f, 4.6f, top); foreach (var (x, y) in new[] { (9, 22), (11, 15), (24, 14), (25, 24) }) In(x, y, Color.white); }
            else { float turn = Mathf.PI * (1 - day); float sx = 16.5f + Mathf.Cos(turn) * 9, sy = 12 + Mathf.Sin(turn) * 11; Round(sx, sy, 4.6f, C(255, 214, 110)); Round(sx, sy, 3.2f, C(255, 240, 170)); }
            Round(10, 3, 8, night ? C(46, 74, 78) : C(112, 158, 98)); Round(23, 2, 8, night ? C(36, 58, 66) : C(84, 130, 84));
        }, 16, Middle);
        private static Color32 Sky(float hour) => hour < 10 ? C(150, 204, 232) : hour < 16.5f ? C(112, 184, 232) : hour < 18 ? C(168, 170, 206) : hour < 19.75f ? C(150, 104, 150) : C(38, 42, 92);

        // ------------------------------------------------------------ the rooms

        /// <summary>Light from a window on the floor, leaning the way the sun makes it: -3 to 3.</summary>
        public static Sprite SunPatch(int lean) => DecorArt.Paint("dream_sun_" + lean, 84, 44, p =>
        {
            for (int y = 0; y < 44; y++) { float shift = lean * (43 - y) * 0.22f, wide = 15 + (43 - y) * 0.1f, fade = Mathf.Clamp01((43 - y) / 4f) * (1 - (43 - y) / 58f); foreach (int side in new[] { -1, 1 }) { float from = 42 + shift + (side < 0 ? -wide - 1 : 2), to = from + wide - 1; for (int x = Mathf.RoundToInt(from); x <= to; x++) p.Dot(x, y, new Color(1, 1, 1, fade * ((x == Mathf.RoundToInt(from) || x + 1 > to) ? 0.5f : 1))); } }
        }, Unit, new Vector2(0.5f, 1));
        /// <summary>A string over the bed with one star for every recipe; those dreamt of shine.</summary>
        public static Sprite Garland(int lit) => DecorArt.Paint("dream_garland_" + lit, 118, 34, p =>
        {
            int Rope(int x) => 30 - Mathf.RoundToInt(9 * (1 - Mathf.Pow((x - 58.5f) / 58.5f, 2))); for (int x = 0; x < 118; x++) p.Dot(x, Rope(x), C(128, 88, 62)); p.Box(0, 28, 2, 31, Gold, Ink); p.Box(115, 28, 117, 31, Gold, Ink);
            const int all = (int)GlassTable.Last; for (int i = 0; i < all; i++)
            {
                bool on = (lit >> i & 1) != 0; int x = 6 + i * 105 / (all - 1), drop = i % 2 == 0 ? 5 : 11, y = Rope(x) - drop; p.Fill(x, y + 2, x, Rope(x) - 1, C(128, 88, 62)); Color32 c = !on ? C(150, 140, 136) : new[] { C(255, 220, 110), C(140, 214, 236), C(246, 164, 190), C(168, 226, 150) }[i % 4];
                p.Fill(x - 3, y - 1, x + 3, y + 1, Ink); p.Fill(x - 1, y - 3, x + 1, y + 3, Ink); p.Fill(x - 2, y, x + 2, y, c); p.Fill(x, y - 2, x, y + 2, c); p.Fill(x - 1, y - 1, x + 1, y + 1, c); if (on) p.Dot(x, y, Color.white);
            }
        }, Unit, Middle);
        /// <summary>A little table with a moon for a lamp.</summary>
        public static Sprite Bedside => DecorArt.Paint("dream_bedside", 26, 44, p =>
        {
            p.Box(3, 0, 6, 8, Wood, Ink); p.Box(19, 0, 22, 8, Wood, Ink); p.Box(1, 6, 24, 20, Wood, Ink); p.Box(4, 9, 21, 16, WoodDeep, Ink); p.Fill(11, 12, 14, 13, Gold); p.Box(0, 19, 25, 23, WoodLight, Ink); p.Box(9, 23, 16, 26, WoodDeep, Ink);
            p.Disc(12.5f, 34, 9, Ink); p.Disc(12.5f, 34, 7.8f, C(255, 240, 190)); p.Disc(10, 36, 2, C(240, 214, 150)); p.Disc(15, 31, 1.5f, C(240, 214, 150)); p.Disc(15, 37, 1, C(240, 214, 150));
        }, Unit);
        public static Sprite Rug => DecorArt.Paint("dream_rug", 150, 62, p =>
        {
            void Oval(float k, Color32 c) { for (int y = 0; y < 62; y++) for (int x = 0; x < 150; x++) { float dx = (x - 74.5f) / 74.5f, dy = (y - 30.5f) / 30.5f; if (dx * dx + dy * dy <= k * k) p.Dot(x, y, c); } }
            Oval(1, Ink); Oval(0.97f, C(92, 96, 150)); Oval(0.86f, Gold); Oval(0.82f, C(72, 76, 128)); foreach (var (x, y) in new[] { (34, 30), (52, 42), (54, 18), (96, 44), (114, 32), (98, 17) }) { p.Fill(x - 2, y, x + 2, y, Cream); p.Fill(x, y - 2, x, y + 2, Cream); } p.Disc(75, 31, 9, C(255, 240, 190)); p.Disc(79, 33, 7.6f, C(72, 76, 128));
        }, Unit, Middle);
    }
}
