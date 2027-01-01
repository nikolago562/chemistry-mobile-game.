using UnityEngine;
using Kind = ChemistryGame.GlassLook.Kind;

namespace ChemistryGame
{
    /// <summary>Phase 9.7: the walls, floors, table woods, lights, rugs, garlands and things of the player's lab, painted in code.</summary>
    public static class LookArt
    {
        private static Color32 C(byte r, byte g, byte b, byte a = 255) => new Color32(r, g, b, a);
        private static Color32 Shade(Color32 c, int by) => C((byte)Mathf.Clamp(c.r + by, 0, 255), (byte)Mathf.Clamp(c.g + by, 0, 255), (byte)Mathf.Clamp(c.b + by, 0, 255), c.a);
        private static readonly Color32 Ink = RoomArt.Ink, Cream = C(253, 233, 192), Gold = C(240, 196, 104), Oak = C(166, 106, 66), OakLight = C(214, 154, 96), Leaf = C(104, 150, 98), LeafDark = C(66, 108, 76), Clay = C(190, 104, 76), Glass = C(206, 232, 226);
        private static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
        private const float Unit = LabFixtures.PixelsPerUnit;

        // ------------------------------------------------------------ walls

        private static readonly (Color32 paper, Color32 mark, Color32 panel)[] Walls =
        {
            (C(236, 206, 158), C(206, 160, 112), C(158, 104, 70)), (C(244, 230, 196), C(206, 216, 178), C(122, 148, 118)), (C(250, 226, 210), C(222, 126, 128), C(188, 120, 116)), (C(194, 116, 88), C(150, 84, 68), C(122, 78, 62)),
            (C(208, 158, 106), C(160, 108, 70), C(148, 96, 64)), (C(204, 218, 180), C(122, 158, 110), C(92, 124, 98)), (C(216, 232, 232), C(166, 198, 206), C(94, 140, 158)), (C(64, 68, 120), C(244, 214, 130), C(44, 48, 88)),
        };
        public static Color32 PaperColor(int style) => Walls[style].paper;
        /// <summary>The paper over the rail. It repeats every 48 pixels across.</summary>
        public static void Paper(Px p, int style, int x0, int y0, int x1, int y1)
        {
            var (paper, mark, _) = Walls[style]; p.Fill(x0, y0, x1, y1, paper);
            void Spot(int x, int y, Color32 c) { if (x >= x0 && x <= x1 && y >= y0 && y <= y1) p.Dot(x, y, c); }
            for (int x = x0; x <= x1; x++) for (int y = y0; y <= y1; y++)
            {
                int u = (x - x0) % 48, v = y - y0;
                switch (style)
                {
                    case 1: if (u % 16 < 7) p.Dot(x, y, mark); else if (u % 16 == 11) p.Dot(x, y, Shade(paper, -16)); break;
                    case 3: int row = v / 7, side = (u + row % 2 * 8) % 16; p.Dot(x, y, v % 7 == 0 || side == 0 ? mark : Shade(paper, (row * 5 + (u + row % 2 * 8) / 16 * 7) % 17 - 8)); if (v % 7 == 6 && side > 0) p.Dot(x, y, Shade(paper, 12)); break;
                    case 4: int plank = u / 12; p.Dot(x, y, u % 12 == 0 ? mark : Shade(paper, plank * 7 % 11 - 5)); if (u % 12 == 1) p.Dot(x, y, Shade(paper, 14)); if ((v + plank * 13) % 31 < 9 && u % 12 == 4 + plank % 3) p.Dot(x, y, Shade(paper, -14)); break;
                    case 6: p.Dot(x, y, u % 12 == 0 || v % 12 == 0 ? mark : u % 12 == 1 || v % 12 == 11 ? C(238, 248, 246) : paper); break;
                }
            }
            for (int u = x0; u <= x1; u += 24) for (int v = y0 + 6, row = 0; v <= y1; v += 15, row++)
            {
                int x = u + 6 + row % 2 * 12;
                if (style == 2)
                {
                    foreach (var (dx, dy) in new[] { (-2, 0), (2, 0), (0, -2), (0, 2), (-1, 1), (1, 1), (-1, -1), (1, -1), (-2, 1), (2, 1) }) Spot(x + dx, v + dy, mark); Spot(x, v, Gold); Spot(x, v + 1, Gold); foreach (var (dx, dy) in new[] { (0, -4), (1, -5), (2, -5), (-1, -6), (-2, -5) }) Spot(x + dx, v + dy, C(132, 166, 116));
                }
                else if (style == 5)
                {
                    for (int k = -4; k <= 4; k++) Spot(x + k / 2, v + k, Shade(mark, -24)); foreach (int k in new[] { -2, 1, 4 }) { foreach (var (dx, dy) in new[] { (1, 0), (2, 0), (3, 1), (2, 1), (3, 2) }) { Spot(x + k / 2 + dx, v + k + dy, mark); Spot(x + k / 2 - dx, v + k + dy, mark); } }
                }
                else if (style == 7)
                {
                    bool big = (row + (u - x0) / 24) % 3 == 0; Spot(x, v, mark); if (big) foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1), (2, 0), (-2, 0), (0, 2), (0, -2) }) Spot(x + dx, v + dy, dx * dx + dy * dy > 1 ? Shade(mark, -50) : mark); Spot(x + 9, v + 5, C(150, 156, 206)); Spot(x + 4, v - 5, C(110, 116, 172));
                }
            }
        }
        /// <summary>The boards under the rail.</summary>
        public static void Panel(Px p, int style, int x0, int y0, int x1, int y1, int step)
        {
            var panel = Walls[style].panel; p.Fill(x0, y0, x1, y1, panel); for (int x = x0; x <= x1; x += step) { p.Fill(x, y0, x, y1, Shade(panel, -17)); p.Fill(x + 1, y0, x + 1, y1, Shade(panel, 13)); }
        }
        public static Sprite Wall(int style) => style == 0 ? RoomArt.Wall(GlassRoom.Area) : RoomArt.Tiled("look-wall:" + style, 48, 96, p =>
        {
            var (paper, _, panel) = Walls[style]; Paper(p, style, 0, 35, 47, 92); Panel(p, style, 0, 0, 47, 29, 24); p.Fill(0, 0, 47, 2, Ink); p.Fill(0, 3, 47, 4, Shade(panel, 12)); p.Fill(0, 27, 47, 29, Shade(panel, -20));
            p.Fill(0, 29, 47, 34, C(123, 79, 62)); p.Fill(0, 32, 47, 33, C(192, 139, 86)); p.Fill(0, 35, 47, 36, Shade(paper, -14)); p.Fill(0, 92, 47, 95, Shade(paper, -24)); p.Fill(0, 93, 47, 94, C(255, 242, 198));
        }, new Vector2(0.5f, 0));

        // ------------------------------------------------------------ floors

        public static Sprite Floor(int style)
        {
            switch (style)
            {
                case 1: return RoomArt.WoodFloor("look-dark", C(142, 94, 66), C(98, 62, 48));
                case 2: return RoomArt.WoodFloor("look-pale", C(230, 196, 148), C(190, 148, 106));
                case 3: return RoomArt.FloorTiles("look-clay", C(204, 128, 92), C(160, 94, 70), 24);
                case 4: return RoomArt.Tiled("look-floor:check", 48, 48, p => { for (int x = 0; x < 48; x++) for (int y = 0; y < 48; y++) { bool dark = (x / 24 + y / 24) % 2 == 0; var c = dark ? C(122, 146, 134) : C(238, 226, 198); p.Dot(x, y, x % 24 == 0 || y % 24 == 0 ? Shade(c, -20) : y % 24 == 23 || x % 24 == 1 ? Shade(c, 9) : c); } }, Middle);
                case 5: return RoomArt.Tiled("look-floor:stone", 48, 48, p =>
                {
                    p.Fill(0, 0, 47, 47, C(112, 108, 112)); int n = 0;
                    foreach (var (x, y, w, h) in new[] { (1, 1, 17, 13), (20, 1, 12, 13), (34, 1, 12, 20), (1, 16, 10, 14), (13, 16, 19, 14), (34, 23, 12, 10), (1, 32, 20, 14), (23, 32, 9, 14), (34, 35, 12, 11) })
                    { var c = Shade(C(164, 160, 158), n * 7 % 19 - 9); n++; p.Fill(x, y, x + w, y + h, c); p.Fill(x + 1, y + h, x + w - 1, y + h, Shade(c, 16)); p.Fill(x + 1, y, x + w - 1, y, Shade(c, -16)); foreach (var (cx, cy) in new[] { (x, y), (x + w, y), (x, y + h), (x + w, y + h) }) p.Dot(cx, cy, C(112, 108, 112)); }
                }, Middle);
                case 6: return RoomArt.Tiled("look-floor:parquet", 48, 48, p =>
                {
                    for (int x = 0; x < 48; x++) for (int y = 0; y < 48; y++) { bool flat = (x / 24 + y / 24) % 2 == 0; int along = flat ? x % 24 : y % 24, across = flat ? y % 24 : x % 24, strip = across / 6; var c = Shade(C(206, 144, 88), (strip * 5 + (flat ? 0 : 7)) % 15 - 7); p.Dot(x, y, across % 6 == 0 || along == 0 ? C(150, 96, 60) : across % 6 == 5 ? Shade(c, 12) : c); }
                }, Middle);
                default: return RoomArt.Floor(GlassRoom.Area);
            }
        }

        // ------------------------------------------------------------ table wood

        public readonly struct Grain { public readonly Color32 Wood, Light, Dark, Deep, Edge, Line; public Grain(Color32 wood, Color32 light, Color32 dark, Color32 deep, Color32 edge, Color32 line) { Wood = wood; Light = light; Dark = dark; Deep = deep; Edge = edge; Line = line; } }
        public static Grain Wood(int style) => style switch
        {
            1 => new Grain(C(124, 80, 58), C(156, 104, 72), C(90, 56, 46), C(66, 40, 36), C(184, 130, 92), C(138, 90, 62)), 2 => new Grain(C(212, 204, 190), C(242, 236, 222), C(168, 160, 150), C(136, 128, 122), C(255, 252, 242), C(224, 216, 202)),
            3 => new Grain(C(108, 146, 120), C(144, 182, 148), C(76, 108, 92), C(54, 80, 72), C(184, 212, 176), C(128, 166, 134)), 4 => new Grain(C(164, 78, 62), C(200, 108, 82), C(122, 54, 50), C(90, 38, 40), C(232, 148, 112), C(180, 90, 70)),
            5 => new Grain(C(88, 122, 160), C(124, 160, 192), C(62, 88, 126), C(44, 62, 96), C(168, 200, 220), C(108, 144, 178)), _ => new Grain(C(196, 134, 80), C(228, 172, 110), C(142, 88, 54), C(108, 64, 44), C(248, 204, 144), C(212, 152, 92)),
        };

        // ------------------------------------------------------------ lights

        public static Color Glow(int style) => style switch { 1 => new Color(1, 0.7f, 0.36f), 2 => new Color(1, 0.56f, 0.4f), 3 => new Color(0.62f, 1, 0.8f), 4 => new Color(0.74f, 0.82f, 1), _ => new Color(1f, 0.78f, 0.46f) };
        public static Sprite Light(int style) => style == 0 ? RoomArt.Sconce : DecorArt.Paint("look_light_" + style, 18, 26, p =>
        {
            switch (style)
            {
                case 1: p.Box(3, 3, 14, 7, C(112, 100, 96), Ink); p.Box(6, 0, 11, 4, C(112, 100, 96), Ink); foreach (var (x, h) in new[] { (3, 14), (7, 18), (11, 12) }) { p.Box(x, 7, x + 4, h, Cream, Ink); p.Fill(x + 2, h + 1, x + 2, h + 5, C(255, 176, 84)); p.Fill(x + 1, h + 2, x + 3, h + 3, C(255, 220, 130)); } break;
                case 2: p.Fill(8, 21, 9, 25, Ink); p.Disc(8.5f, 12, 9, Ink); p.Disc(8.5f, 12, 8, C(226, 104, 82)); for (int x = 2; x < 17; x += 3) for (int y = 4; y < 21; y++) if ((x - 8.5f) * (x - 8.5f) + (y - 12) * (y - 12) < 58) p.Mix(x, y, C(160, 62, 60), 0.5f); p.Disc(8.5f, 12, 4, C(255, 200, 126)); p.Box(5, 19, 12, 22, Gold, Ink); p.Box(5, 2, 12, 5, Gold, Ink); p.Fill(8, 0, 9, 2, C(226, 104, 82)); break;
                case 3: p.Fill(8, 22, 9, 25, Ink); p.Box(6, 18, 11, 22, C(150, 110, 80), Ink); p.Disc(8.5f, 9, 8.4f, Ink); p.Box(6, 14, 11, 19, Glass, Ink); p.Disc(8.5f, 9, 7.3f, Glass); for (int x = 0; x < 18; x++) for (int y = 1; y < 10; y++) if ((x - 8.5f) * (x - 8.5f) + (y - 9) * (y - 9) < 50) p.Dot(x, y, y == 9 ? C(196, 255, 222) : C(112, 218, 166)); p.Disc(8.5f, 7, 2.4f, C(226, 255, 236)); p.Fill(4, 11, 4, 13, Color.white); break;
                default: p.Fill(8, 21, 9, 25, Ink); p.Disc(8.5f, 12, 9, Ink); p.Disc(8.5f, 12, 8, C(252, 244, 210)); p.Disc(5.5f, 14, 2.2f, C(226, 214, 176)); p.Disc(11, 9, 1.6f, C(226, 214, 176)); p.Disc(10.5f, 16, 1.1f, C(226, 214, 176)); p.Disc(6.5f, 8, 1.1f, C(226, 214, 176)); break;
            }
        }, Unit, Middle);

        // ------------------------------------------------------------ rugs and garlands

        public static Sprite Rug(int style) => DecorArt.Paint("look_rug_" + style, 132, 40, p =>
        {
            if (style == 4)
            {
                for (int x = 0; x < 132; x++) for (int y = 0; y < 40; y++)
                {
                    float dx = (x - 65.5f) / 65.5f, dy = (y - 19.5f) / 19.5f, r = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Atan2(dy, dx); if (r > 1) continue;
                    p.Dot(x, y, r > 0.96f ? Ink : r > 0.88f ? Cream : r < 0.36f ? C(248, 206, 112) : r < 0.42f ? C(206, 138, 70) : r < 0.78f && Mathf.Repeat(a / (Mathf.PI / 6), 1) < 0.95f * (1 - (r - 0.42f) / 0.38f) ? C(244, 186, 92) : C(214, 118, 78));
                }
                return;
            }
            var (ground, second, line) = style switch { 1 => (C(104, 138, 104), C(126, 160, 116), C(222, 230, 178)), 2 => (C(78, 112, 150), C(96, 134, 170), C(206, 230, 236)), 3 => (C(214, 184, 150), C(232, 206, 172), C(150, 102, 78)), _ => (C(176, 84, 70), C(196, 104, 82), C(246, 222, 178)) };
            p.Box(3, 0, 128, 39, ground, Ink); p.Box(7, 4, 124, 35, ground, line); p.Box(10, 7, 121, 32, second, ground); for (int y = 2; y < 38; y += 3) { p.Fill(0, y, 2, y, line); p.Fill(129, y, 131, y, line); }
            if (style == 0) for (int x = 26; x < 116; x += 16) for (int d = 0; d < 6; d++) { p.Fill(x - d, 14 + d, x + d, 14 + d, line); p.Fill(x - d, 25 - d, x + d, 25 - d, line); }
            if (style == 1) for (int x = 22; x < 116; x += 18) { bool up = x / 18 % 2 == 0; for (int k = -7; k <= 7; k++) { int w = (7 - Mathf.Abs(k)) / 2; p.Fill(x - w, 19 + k, x + w, 19 + k, k % 3 == 0 ? Shade(line, -30) : line); } p.Fill(x, up ? 8 : 24, x, up ? 15 : 31, Shade(line, -50)); }
            if (style == 2) for (int x = 11; x < 121; x++) foreach (int y in new[] { 12, 19, 26 }) { int at = y + Mathf.RoundToInt(2.4f * Mathf.Sin((x + y * 3) * 0.36f)); p.Fill(x, at, x, at + 1, line); }
            if (style == 3) for (int i = 0; i < 6; i++) { int x = 22 + i * 18, y = i % 2 == 0 ? 15 : 24; p.Disc(x, y - 1, 3.2f, line); foreach (var (dx, dy) in new[] { (-4, 3), (-1, 5), (2, 5), (5, 3) }) p.Disc(x + dx, y + dy, 1.3f, line); }
        }, Unit);

        /// <summary>Hangs along the top of a wall.</summary>
        public static Sprite Garland(int style, int wide) => DecorArt.Paint("look_garland_" + style + "_" + wide, wide, 30, p =>
        {
            const int swag = 48; Color32[] gay = { C(216, 92, 78), C(240, 196, 104), C(104, 158, 138), C(112, 124, 182), C(232, 142, 108) };
            int Low(int x) { float k = (x % swag - swag / 2f) / (swag / 2f); return 20 + Mathf.RoundToInt(7 * k * k); }
            for (int x = 0; x < wide; x++) if (style == 5) { if (x % 2 == 0) p.Dot(x, Low(x), Ink); } else p.Dot(x, Low(x), Shade(Ink, 24));
            int n = 0; for (int x = 6; x < wide - 4; x += style is 2 or 5 ? 16 : 12, n++)
            {
                int y = Low(x); var c = gay[n % 5];
                switch (style)
                {
                    case 1: for (int k = 0; k < 10; k++) { int w = (9 - k) / 2; p.Fill(x - w - 1, y - k, x + w + 1, y - k, Ink); if (k < 9) p.Fill(x - w, y - k, x + w, y - k, c); } break;
                    case 2: p.Fill(x, y - 6, x, y, C(120, 90, 62)); p.Fill(x - 1, y - 5, x + 1, y - 4, Clay); for (int k = 0; k < 11; k++) { int w = 1 + k / 3; for (int dx = -w; dx <= w; dx++) if ((dx + k) % 2 == 0) p.Dot(x + dx, y - 6 - k, n % 3 == 0 ? C(168, 140, 196) : n % 3 == 1 ? C(146, 164, 106) : C(214, 176, 96)); } break;
                    case 3: p.Fill(x, y - 3, x, y, Shade(Ink, 24)); int s = y - 8; foreach (var (dx, dy) in new[] { (0, 4), (0, 3), (-1, 2), (0, 2), (1, 2), (-4, 1), (-3, 1), (-2, 1), (-1, 1), (0, 1), (1, 1), (2, 1), (3, 1), (4, 1), (-2, 0), (-1, 0), (0, 0), (1, 0), (2, 0), (-2, -1), (-1, -1), (0, -1), (1, -1), (2, -1), (-3, -2), (-2, -2), (2, -2), (3, -2), (-3, -3), (3, -3) }) p.Dot(x + dx, s + dy, n % 2 == 0 ? Gold : Cream); break;
                    case 4: p.Fill(x - 1, y - 2, x + 1, y, Ink); p.Disc(x, y - 5, 3, Ink); p.Disc(x, y - 5, 2.2f, n % 2 == 0 ? C(255, 226, 140) : C(255, 190, 120)); p.Dot(x - 1, y - 4, Color.white); break;
                    default: p.Disc(x, y - 1, 4, Ink); p.Disc(x, y - 1, 3, n % 3 == 0 ? C(226, 92, 78) : n % 3 == 1 ? C(92, 92, 112) : C(112, 138, 214)); foreach (int side in new[] { -1, 1 }) { p.Disc(x + side * 4, y - 5, 2.6f, Ink); p.Disc(x + side * 4, y - 5, 1.7f, C(246, 242, 234)); } p.Dot(x - 1, y, Color.white); break;
                }
            }
        }, Unit, new Vector2(0.5f, 1));

        // ------------------------------------------------------------ on a hook

        /// <param name="hour">What the clock shows.</param>
        public static Sprite Hang(int one, int hour = 10) => DecorArt.Paint("look_hang_" + one + (one == 4 ? "_" + hour % 12 : ""), 26, 34, p =>
        {
            void Frame(int x0, int y0, int x1, int y1, Color32 inside) { p.Fill((x0 + x1) / 2, y1, (x0 + x1) / 2, y1 + 2, Ink); p.Box(x0, y0, x1, y1, Oak, Ink); p.Fill(x0 + 1, y1 - 1, x1 - 1, y1 - 1, OakLight); p.Box(x0 + 2, y0 + 2, x1 - 2, y1 - 2, inside, Ink); }
            switch (one)
            {
                case 1: Frame(0, 6, 25, 27, C(250, 206, 150)); for (int x = 3; x <= 22; x++) { int far = 12 + Mathf.Max(0, 8 - Mathf.Abs(x - 9)), near = 10 + Mathf.Max(0, 6 - Mathf.Abs(x - 18)); p.Fill(x, 9, x, far, C(112, 132, 168)); if (far > 17) p.Fill(x, 18, x, far, Color.white); p.Fill(x, 9, x, near, C(92, 134, 102)); } p.Disc(18, 21, 2, C(255, 240, 180)); break;
                case 2: p.Fill(12, 27, 13, 31, Ink); for (int k = -3; k <= 3; k++) for (int y = 2; y < 27; y++) { int x = 12 + Mathf.RoundToInt(k * (26 - y) / 9f); p.Dot(x, y, y < 14 ? y % 3 == 0 ? C(196, 168, 226) : C(150, 116, 192) : C(112, 146, 98)); if (y < 13) p.Dot(x + 1, y, C(126, 94, 168)); } p.Box(9, 21, 16, 24, C(226, 120, 104), Ink); break;
                case 3: Frame(2, 3, 23, 28, C(170, 206, 190)); p.Disc(12.5f, 12, 6, Ink); p.Disc(12.5f, 12, 5, C(236, 152, 84)); foreach (int side in new[] { -1, 1 }) { p.Fill(12 + side * 4, 17, 13 + side * 4, 19, C(236, 152, 84)); p.Dot(12 + side * 4, 20, C(236, 152, 84)); p.Fill(12 + side * 2, 13, 12 + side * 2, 14, Ink); p.Fill(12 + side * 5, 11, 12 + side * 6, 11, Cream); } p.Dot(12, 11, C(214, 96, 96)); p.Fill(10, 16, 10, 17, C(190, 108, 58)); p.Fill(14, 16, 14, 17, C(190, 108, 58)); break;
                case 4: p.Disc(12.5f, 17, 12.2f, Ink); p.Disc(12.5f, 17, 11, Gold); p.Disc(12.5f, 17, 9, Ink); p.Disc(12.5f, 17, 8.2f, C(252, 244, 220)); for (int k = 0; k < 12; k++) p.Dot(Mathf.RoundToInt(12.5f + 7 * Mathf.Sin(k * Mathf.PI / 6)), Mathf.RoundToInt(17 + 7 * Mathf.Cos(k * Mathf.PI / 6)), C(150, 110, 80)); for (int k = 0; k < 6; k++) p.Dot(12, 17 + k, C(84, 110, 120)); for (int k = 0; k < 5; k++) { p.Dot(Mathf.RoundToInt(12 + k * Mathf.Sin(hour % 12 * Mathf.PI / 6)), Mathf.RoundToInt(17 + k * Mathf.Cos(hour % 12 * Mathf.PI / 6)), C(190, 72, 62)); } break;
                case 5: p.Fill(12, 20, 13, 33, C(150, 120, 92)); for (int k = 0; k < 9; k++) { p.Dot(12 - k, 24 - k, C(150, 120, 92)); p.Dot(13 + k, 24 - k, C(150, 120, 92)); } p.Box(5, 9, 20, 17, Clay, Ink); p.Fill(6, 15, 19, 16, Shade(Clay, 22)); foreach (var (x, y, r) in new[] { (7, 18, 4f), (13, 20, 4.4f), (19, 18, 4f), (4, 12, 3f), (21, 11, 3f), (3, 7, 2.4f), (22, 6, 2.2f) }) { p.Disc(x, y, r, LeafDark); p.Disc(x, y + 0.6f, r - 1, Leaf); } foreach (var (x, y) in new[] { (8, 20), (15, 22), (20, 18), (4, 11) }) { p.Disc(x, y, 1.4f, C(240, 150, 160)); p.Dot(x, y, Gold); } break;
                case 6: foreach (int y in new[] { 4, 18 }) { p.Box(0, y, 25, y + 3, Oak, Ink); p.Fill(1, y + 2, 24, y + 2, OakLight); } foreach (var (x, y, c) in new[] { (2, 7, C(122, 182, 152)), (10, 7, C(226, 140, 98)), (18, 7, C(206, 174, 228)), (2, 21, C(238, 202, 106)), (10, 21, C(134, 192, 214)), (18, 21, C(226, 112, 120)) }) { p.Box(x, y, x + 6, y + 7, c, Ink); p.Fill(x + 1, y + 5, x + 5, y + 6, Glass); p.Box(x + 1, y + 7, x + 5, y + 9, OakLight, Ink); } break;
                case 7: p.Box(0, 4, 25, 30, C(246, 236, 208), Ink); p.Fill(1, 29, 24, 30, Oak); p.Fill(1, 4, 24, 5, Oak); Color32[] kinds = { C(226, 112, 98), C(240, 196, 104), C(120, 176, 140), C(112, 138, 196), C(178, 134, 190) }; for (int row = 0; row < 5; row++) for (int k = 0; k < 7; k++) if (row < 2 ? k is 0 or 6 or 5 || row == 1 && k == 4 : true) p.Fill(2 + k * 3 + (k > 0 ? 1 : 0), 24 - row * 4, 3 + k * 3 + (k > 0 ? 1 : 0), 26 - row * 4, kinds[k == 0 ? 0 : k == 6 ? 4 : row > 2 && k < 4 ? 1 : k > 3 ? 2 : 3]); break;
                case 8: p.Fill(12, 31, 13, 33, Ink); p.Box(11, 15, 14, 31, C(112, 74, 52), Ink); p.Disc(12.5f, 8, 8, Ink); p.Disc(12.5f, 15, 6, Ink); p.Disc(12.5f, 8, 7, C(216, 146, 84)); p.Disc(12.5f, 15, 5, C(216, 146, 84)); p.Disc(12.5f, 12, 2.6f, C(84, 52, 44)); p.Fill(9, 4, 16, 5, C(112, 74, 52)); p.Fill(12, 5, 12, 29, Cream); p.Fill(13, 5, 13, 29, C(226, 206, 170)); foreach (int y in new[] { 27, 29 }) { p.Dot(10, y, Gold); p.Dot(15, y, Gold); } p.Fill(7, 8, 7, 11, C(240, 180, 116)); break;
                case 9: p.Box(1, 3, 24, 30, C(58, 48, 74), Ink); var neon = C(122, 255, 214); foreach (var (x0, y0, x1, y1) in new[] { (10, 26, 15, 26), (11, 18, 11, 25), (14, 18, 14, 25), (6, 8, 19, 8) }) p.Fill(x0, y0, x1, y1, neon); for (int k = 0; k < 9; k++) { p.Dot(11 - k * 5 / 8, 17 - k, neon); p.Dot(14 + k * 5 / 8, 17 - k, neon); } p.Fill(8, 11, 17, 11, C(255, 140, 190)); p.Dot(11, 14, C(255, 140, 190)); p.Dot(13, 16, C(255, 140, 190)); break;
            }
        }, Unit, Middle);

        // ------------------------------------------------------------ in a corner

        public static Sprite Stand(int one) => one == 1 ? RoomArt.Plant(0) : DecorArt.Paint("look_stand_" + one, 30, 44, p =>
        {
            void Pot(Color32 c) { p.Box(8, 0, 21, 10, c, Ink); p.Box(6, 9, 23, 13, Shade(c, 14), Ink); p.Fill(9, 2, 9, 7, Shade(c, 26)); }
            switch (one)
            {
                case 2: Pot(C(112, 140, 160)); foreach (var (x, y) in new[] { (9, 17), (20, 17), (14, 20), (8, 24), (21, 25), (14, 28) }) { p.Disc(x, y, 4.6f, LeafDark); p.Disc(x, y, 3.6f, Leaf); } foreach (var (x, y) in new[] { (8, 21), (20, 20), (14, 25), (9, 29), (20, 30), (15, 33) }) { p.Disc(x, y, 3.4f, Ink); p.Disc(x, y, 2.6f, C(222, 92, 104)); p.Dot(x, y, C(252, 176, 176)); p.Dot(x - 1, y + 1, C(252, 176, 176)); } break;
                case 3: Pot(Clay); p.Box(11, 13, 18, 35, C(112, 158, 108), Ink); p.Box(4, 20, 8, 29, C(112, 158, 108), Ink); p.Box(7, 19, 12, 23, C(112, 158, 108), Ink); p.Box(21, 23, 25, 32, C(112, 158, 108), Ink); p.Box(17, 22, 22, 26, C(112, 158, 108), Ink); for (int y = 15; y < 35; y += 4) { p.Dot(13, y, Cream); p.Dot(16, y + 2, Cream); } p.Disc(14.5f, 37, 3, C(240, 132, 156)); p.Disc(14.5f, 37, 1.2f, Gold); break;
                case 4: int tall = 0; foreach (var (x, w, c) in new[] { (3, 23, C(168, 84, 70)), (5, 20, C(92, 130, 118)), (3, 21, C(214, 160, 84)), (6, 18, C(112, 96, 148)), (5, 19, C(150, 110, 78)) }) { p.Box(x, tall, x + w, tall + 6, c, Ink); p.Fill(x + w - 3, tall + 1, x + w - 1, tall + 5, Cream); p.Fill(x + 3, tall + 2, x + 8, tall + 2, Shade(c, 44)); tall += 6; } p.Box(9, 31, 16, 37, Cream, Ink); p.Box(16, 32, 19, 36, C(0, 0, 0, 0), Ink); p.Fill(10, 35, 15, 36, C(150, 96, 62)); break;
                case 5: p.Box(8, 0, 21, 3, Oak, Ink); p.Box(13, 3, 16, 9, Oak, Ink); p.Disc(14.5f, 22, 13.4f, Ink); p.Disc(14.5f, 22, 12.4f, Gold); p.Disc(14.5f, 22, 11.4f, Ink); p.Disc(14.5f, 22, 10.4f, C(112, 170, 196)); foreach (var (x, y, r) in new[] { (11, 26, 3.6f), (13, 23, 2.4f), (12, 17, 2.8f), (20, 24, 3.2f), (21, 19, 2f) }) p.Disc(x, y, r, C(132, 172, 104)); p.Fill(8, 26, 8, 28, Color.white); p.Box(13, 34, 16, 37, Gold, Ink); break;
                case 6: p.Box(6, 0, 23, 3, C(92, 84, 92), Ink); p.Box(7, 3, 22, 24, C(255, 214, 130), Ink); p.Disc(14.5f, 11, 4.6f, C(255, 240, 190)); p.Box(13, 4, 16, 9, Cream, Ink); p.Fill(14, 10, 15, 13, C(255, 150, 70)); foreach (int x in new[] { 11, 18 }) p.Fill(x, 4, x, 23, C(92, 84, 92)); p.Box(5, 24, 24, 28, C(92, 84, 92), Ink); p.Box(10, 28, 19, 31, C(92, 84, 92), Ink); for (int k = 0; k < 7; k++) { p.Dot(11 - (k > 3 ? 6 - k : k) / 2, 31 + k, Ink); p.Dot(18 + (k > 3 ? 6 - k : k) / 2, 31 + k, Ink); } p.Fill(11, 37, 18, 37, Ink); break;
                case 7: p.Box(1, 0, 28, 14, Oak, Ink); p.Fill(2, 12, 27, 13, OakLight); p.Box(5, 3, 13, 10, C(132, 82, 54), Ink); p.Box(16, 3, 24, 10, C(132, 82, 54), Ink); p.Box(1, 14, 28, 33, C(134, 196, 214), Ink); p.Fill(2, 30, 27, 32, C(222, 240, 240)); p.Fill(2, 15, 27, 17, C(226, 196, 140)); for (int y = 17; y < 27; y++) { p.Dot(6 + y / 2 % 2, y, LeafDark); p.Dot(23 - y / 2 % 2, y - 2, Leaf); p.Dot(22 - y / 2 % 2, y - 3, Leaf); } foreach (var (x, y, c, side) in new[] { (12, 24, C(244, 142, 76), 1), (18, 20, C(250, 208, 96), -1) }) { p.Disc(x, y, 2.3f, c); p.Fill(x - side * 4, y - 1, x - side * 3, y + 1, c); p.Dot(x + side, y + 1, Ink); } p.Fill(3, 20, 3, 28, Color.white); p.Box(0, 33, 29, 36, C(92, 84, 92), Ink); break;
                case 8: for (int k = 0; k < 18; k++) { p.Fill(14 - k * 9 / 17, 18 - k, 15 - k * 9 / 17, 18 - k, Ink); p.Fill(15 + k * 9 / 17, 18 - k, 16 + k * 9 / 17, 18 - k, Ink); p.Fill(15, 18 - k, 15, 18 - k, Oak); } for (int k = 0; k < 22; k++) { int x = 4 + k, y = 16 + k * 3 / 4, r = k > 15 ? 5 : 4; p.Fill(x, y, x, y + r + 4, Ink); p.Fill(x, y + 1, x, y + r + 3, k is > 13 and < 17 or < 3 ? Gold : C(96, 112, 158)); p.Dot(x, y + r + 2, k is > 13 and < 17 or < 3 ? Cream : C(146, 162, 202)); } p.Disc(15, 20, 2.6f, Ink); p.Disc(15, 20, 1.6f, Gold); break;
            }
        }, Unit);

        /// <summary>A style as a small picture on its card.</summary>
        public static Sprite Card(Kind kind, int one)
        {
            switch (kind)
            {
                case Kind.Wall: return Wall(one);
                case Kind.Floor: return Floor(one);
                case Kind.Wood: return GlassArt.Room(false, one);
                case Kind.Light: return Light(one);
                case Kind.Rug: return Rug(one);
                case Kind.Garland: return one == 0 ? null : Garland(one, 96);
                case Kind.Hang: return one == 0 ? null : Hang(one);
                default: return one == 0 ? null : Stand(one);
            }
        }

        // ------------------------------------------------------------ the second room

        /// <summary>A tiled stove; the fire behind its door is painted apart.</summary>
        public static Sprite Stove => DecorArt.Paint("look_stove", 48, 92, p =>
        {
            Color32 tile = C(106, 150, 140), light = C(146, 188, 170), dark = C(74, 110, 108), iron = C(84, 76, 84); p.Box(18, 64, 29, 91, iron, Ink); p.Fill(20, 65, 20, 90, C(132, 124, 130)); p.Box(16, 74, 31, 77, iron, Ink);
            p.Box(2, 0, 45, 5, iron, Ink); p.Box(3, 5, 44, 60, tile, Ink); for (int y = 6; y < 60; y += 11) for (int x = 4; x < 44; x += 10) { p.Fill(x, y, x + 8, y + 9, tile); p.Fill(x, y + 9, x + 8, y + 9, light); p.Fill(x, y, x, y + 9, light); p.Fill(x + 9, y, x + 9, y + 10, dark); p.Fill(x, y + 10, x + 9, y + 10, dark); p.Disc(x + 4, y + 4, 1.6f, light); }
            p.Box(3, 5, 44, 5, Ink, Ink); p.Fill(3, 5, 3, 60, Ink); p.Fill(44, 5, 44, 60, Ink); p.Box(0, 59, 47, 65, light, Ink); p.Fill(1, 63, 46, 64, C(190, 220, 200)); p.Box(12, 12, 35, 33, iron, Ink); p.Box(15, 15, 32, 30, C(54, 34, 38), Ink); p.Box(36, 20, 38, 25, Gold, Ink);
        }, Unit);
        public static Sprite StoveFire(int frame) => DecorArt.Paint("look_fire_" + frame, 16, 14, p =>
        {
            p.Fill(1, 0, 14, 2, C(126, 62, 44)); p.Fill(3, 1, 12, 1, C(255, 150, 70)); foreach (var (x, h) in new[] { (3, 6), (7, 10), (11, 7) }) { int high = h + (x + frame * 2) % 3; for (int y = 2; y < high; y++) { int w = (high - y) / 3; p.Fill(x - w, y, x + w, y, y < high / 2 ? C(255, 218, 120) : C(250, 138, 62)); } }
        }, Unit);
        /// <summary>A cabinet with a place for everything the book has: what was made once stands in it, the rest is a shadow.</summary>
        public static Sprite Cabinet => DecorArt.Paint("look_cabinet", 92, 66, p =>
        {
            p.Box(0, 0, 91, 60, Oak, Ink); p.Box(0, 58, 91, 65, OakLight, Ink); p.Fill(1, 63, 90, 63, C(246, 200, 138)); p.Box(3, 0, 88, 5, C(126, 78, 52), Ink);
            for (int row = 0; row < 3; row++) { int y = 6 + row * 17; p.Box(3, y, 88, y + 16, C(96, 60, 46), Ink); p.Fill(4, y + 1, 87, y + 2, OakLight); for (int k = 1; k < 6; k++) p.Box(3 + k * 14, y, 5 + k * 14, y + 16, Oak, Ink); }
        }, Unit);
        /// <summary>Where the foot of a thing in the cabinet stands.</summary>
        public static Vector2 Cell(int i) => new Vector2((i % 6 * 14 + 11.5f - 46) / Unit, (9 + (2 - i / 6) * 17) / Unit);
        /// <summary>Where the wall ends beside the passage.</summary>
        public static Sprite Post => DecorArt.Paint("look_post", 16, 22, p => { p.Box(0, 0, 15, 21, Oak, Ink); p.Fill(2, 2, 3, 19, OakLight); p.Box(0, 17, 15, 21, OakLight, Ink); p.Box(0, 0, 15, 3, C(126, 78, 52), Ink); }, Unit);
        /// <summary>Marks a hook or a corner while the room is being changed.</summary>
        public static Sprite Mark(bool on) => DecorArt.Paint("look_mark_" + on, 22, 22, p => { p.Disc(10.5f, 10.5f, 10.6f, Ink); p.Disc(10.5f, 10.5f, 9.2f, on ? Gold : Cream); p.Fill(9, 4, 12, 17, Ink); p.Fill(4, 9, 17, 12, Ink); }, Unit, Middle);
    }
}
