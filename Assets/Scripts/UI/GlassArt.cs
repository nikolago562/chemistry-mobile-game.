using System;
using UnityEngine;
using Piece = ChemistryGame.GlassTable.Piece;

namespace ChemistryGame
{
    /// <summary>
    /// Chapter 9's look, tried on one table: warm wood, a dark outline round everything, and glass whose inside is a shape of its own,
    /// so what is in it fills it properly. One painted pixel is <see cref="Scale"/> board units.
    /// </summary>
    public static class GlassArt
    {
        public const int Scale = 3, Wide = 640, High = 150, TableTop = 43;
        private static readonly Color32 Ink = new Color32(62, 38, 34, 255), Wall = new Color32(206, 232, 226, 255), Dim = new Color32(146, 190, 190, 255), Faint = new Color32(226, 244, 238, 46),
            Shine = new Color32(255, 255, 255, 210), Copper = new Color32(204, 116, 70, 255), Pale = new Color32(246, 178, 122, 255), Dark = new Color32(134, 70, 48, 255),
            Wood = new Color32(196, 134, 80, 255), WoodLight = new Color32(228, 172, 110, 255), WoodDark = new Color32(142, 88, 54, 255), WoodDeep = new Color32(108, 64, 44, 255),
            Iron = new Color32(92, 84, 92, 255), IronLight = new Color32(140, 132, 138, 255), Cream = new Color32(253, 233, 192, 255);

        public static Vector2Int Size(Piece piece) => piece switch
        {
            Piece.Flask => new Vector2Int(36, 47), Piece.Beaker => new Vector2Int(32, 35), Piece.Dish => new Vector2Int(48, 16), Piece.Jar => new Vector2Int(30, 43),
            Piece.Cooler => new Vector2Int(38, 82), Piece.Burner => new Vector2Int(40, 27), Piece.Filter => new Vector2Int(54, 76), _ => Vector2Int.one,
        };

        /// <summary>The inside of a vessel, glass wall included.</summary>
        private static bool In(Piece piece, int x, int y)
        {
            switch (piece)
            {
                case Piece.Flask: float a = x - 17.5f, b = y - 15.5f; return y >= 2 && a * a + b * b <= 15.4f * 15.4f || x >= 13 && x <= 22 && y >= 26 && y <= 44 || x >= 11 && x <= 24 && y >= 43 && y <= 45;
                case Piece.Beaker: return x >= 3 && x <= 28 && y >= 1 && y <= 33 || x >= 1 && x <= 30 && y >= 32 && y <= 33;
                case Piece.Dish: return y >= 1 && y <= 14 && Mathf.Abs(x - 23.5f) <= 15.5f + y * 0.5f;
                case Piece.Jar: return x >= 2 && x <= 27 && y >= 1 && y <= 33 || x >= 6 && x <= 23 && y >= 33 && y <= 41 || x >= 4 && x <= 25 && y >= 39 && y <= 41;
                case Piece.Filter: return y >= 44 && y <= 70 && Mathf.Abs(x - 26.5f) <= 2.5f + (y - 44) * 0.66f || x >= 25 && x <= 28 && y >= 36 && y <= 45;
                default: return false;
            }
        }
        private static bool Inner(Piece piece, int x, int y) => In(piece, x, y) && In(piece, x - 1, y) && In(piece, x + 1, y) && In(piece, x, y - 1);

        /// <summary>White where liquid can be, for tinting and filling from below.</summary>
        public static Sprite Mask(Piece piece) { var s = Size(piece); return DecorArt.Paint("glass_mask_" + piece, s.x, s.y, p => { for (int x = 0; x < s.x; x++) for (int y = 0; y < s.y; y++) if (Inner(piece, x, y) && (piece != Piece.Filter || y > 45)) p.Dot(x, y, Color.white); }, 16, new Vector2(0.5f, 0.5f)); }
        /// <summary>How high its mask is filled when it is full, and where the filling starts.</summary>
        public static Vector2 Fill(Piece piece) => piece switch { Piece.Flask => new Vector2(0.05f, 0.6f), Piece.Beaker => new Vector2(0.05f, 0.86f), Piece.Dish => new Vector2(0.12f, 0.8f), Piece.Jar => new Vector2(0.05f, 0.8f), _ => new Vector2(0.6f, 0.9f) };

        /// <summary>The piece as it stands on the table; glass is see-through and is drawn over what it holds.</summary>
        public static Sprite Sprite(Piece piece)
        {
            var s = Size(piece);
            return DecorArt.Paint("glass_" + piece, s.x, s.y, p =>
            {
                if (piece == Piece.Burner) { Burner(p); return; }
                if (piece == Piece.Cooler) { Cooler(p); return; }
                if (piece == Piece.Filter) // the iron stand behind the funnel
                {
                    p.Box(30, 0, 53, 4, Iron, Ink); p.Fill(31, 3, 52, 3, IronLight); p.Box(47, 4, 50, 74, Iron, Ink); p.Fill(48, 5, 48, 73, IronLight); p.Box(38, 52, 49, 56, Copper, Ink);
                    for (int x = 0; x < s.x; x++) for (int y = 46; y < 70; y++) if (Inner(piece, x, y) && Inner(piece, x - 2, y) && Inner(piece, x + 2, y) == false) p.Dot(x, y, Cream);
                }
                for (int x = 0; x < s.x; x++)
                    for (int y = 0; y < s.y; y++)
                    {
                        if (!In(piece, x, y)) { if (In(piece, x - 1, y) || In(piece, x + 1, y) || In(piece, x, y - 1) || In(piece, x, y + 1)) p.Dot(x, y, Ink); }
                        else if (!Inner(piece, x, y)) p.Dot(x, y, x > s.x / 2 ? Dim : Wall); else if (piece != Piece.Filter) p.Dot(x, y, Faint);
                    }
                switch (piece)
                {
                    case Piece.Flask: foreach (var (x, y) in new[] { (7, 18), (7, 19), (8, 21), (8, 22), (9, 23), (10, 24), (6, 15), (6, 16), (6, 17) }) p.Dot(x, y, Shine); p.Fill(15, 30, 15, 40, Shine); break;
                    case Piece.Beaker: p.Fill(6, 8, 6, 28, Shine); p.Fill(8, 20, 8, 28, Shine); for (int y = 7; y < 28; y += 5) p.Fill(y % 10 == 7 ? 20 : 23, y, 26, y, Wall); break;
                    case Piece.Dish: p.Fill(9, 9, 9, 12, Shine); p.Fill(10, 6, 10, 9, Shine); break;
                    case Piece.Jar: p.Fill(5, 8, 5, 28, Shine); p.Fill(7, 18, 7, 28, Shine); break;
                    case Piece.Filter: p.Fill(14, 64, 14, 68, Shine); p.Fill(15, 61, 15, 65, Shine); break;
                }
            }, 16, new Vector2(0.5f, 0.5f));
        }

        private static void Burner(Px p)
        {
            foreach (int x in new[] { 1, 36 }) p.Box(x, 0, x + 2, 25, Iron, Ink); p.Box(0, 23, 39, 26, IronLight, Ink);
            p.Box(9, 0, 30, 5, Copper, Ink); p.Fill(10, 4, 29, 4, Pale); p.Box(14, 5, 25, 11, Copper, Ink); p.Fill(15, 6, 16, 10, Pale); p.Fill(23, 6, 24, 10, Dark);
        }

        /// <summary>A glass jacket of cold water round a coil, high enough on its stand to drip into a beaker.</summary>
        private static void Cooler(Px p)
        {
            p.Box(3, 0, 34, 4, Iron, Ink); p.Fill(4, 3, 33, 3, IronLight); foreach (int x in new[] { 4, 31 }) { p.Box(x, 4, x + 2, 50, Iron, Ink); p.Fill(x + 1, 5, x + 1, 49, IronLight); }
            p.Box(5, 44, 32, 74, new Color32(116, 182, 208, 255), Ink); p.Fill(6, 45, 31, 60, new Color32(96, 160, 196, 255));
            for (int y = 46; y < 73; y++) { int x = Mathf.RoundToInt(18.5f + 8 * Mathf.Sin(y * 0.78f)); p.Fill(x - 1, y, x + 2, y, Pale); p.Dot(x - 2, y, Dark); p.Dot(x + 3, y, Dark); }
            p.Fill(8, 48, 8, 70, Shine); p.Fill(10, 62, 10, 70, Shine);
            p.Box(15, 74, 22, 81, Wall, Ink); p.Box(12, 73, 25, 76, Copper, Ink); p.Box(12, 42, 25, 45, Copper, Ink); p.Box(16, 36, 21, 42, Wall, Ink);
        }

        public static Sprite Bottle(GlassTable.Stuff stuff) => DecorArt.Paint("glass_bottle_" + stuff, 24, 34, p =>
        {
            if (stuff == GlassTable.Stuff.Chalk)
            {
                p.Box(2, 0, 21, 14, Wood, Ink); p.Fill(3, 11, 20, 13, WoodLight); p.Fill(9, 4, 14, 8, Cream);
                foreach (var (x, y) in new[] { (5, 14), (9, 17), (13, 15), (16, 14) }) { p.Box(x - 1, y - 1, x + 4, y + 5, new Color32(250, 246, 238, 255), Ink); p.Fill(x + 2, y, x + 3, y + 1, new Color32(214, 208, 204, 255)); }
                return;
            }
            Color32 liquid = stuff switch { GlassTable.Stuff.Brine => new Color32(178, 146, 96, 255), GlassTable.Stuff.Tap => new Color32(128, 198, 222, 255), _ => new Color32(236, 204, 110, 255) };
            p.Box(3, 0, 20, 23, liquid, Ink); p.Fill(4, 19, 19, 22, Wall); p.Fill(4, 1, 19, 2, new Color32((byte)(liquid.r * 0.8f), (byte)(liquid.g * 0.8f), (byte)(liquid.b * 0.8f), 255));
            p.Box(8, 23, 15, 30, Wall, Ink); p.Box(7, 29, 16, 33, Copper, Ink); p.Fill(5, 4, 5, 20, Shine); p.Box(7, 7, 18, 16, Cream, Ink);
            if (stuff == GlassTable.Stuff.Brine) foreach (var (x, y) in new[] { (10, 10), (13, 12), (15, 9), (6, 3), (12, 4), (17, 3) }) p.Fill(x, y, x + 1, y, new Color32(134, 92, 54, 255));
            else if (stuff == GlassTable.Stuff.Tap) { p.Disc(12.5f, 10.5f, 2.6f, new Color32(74, 146, 190, 255)); p.Dot(12, 14, new Color32(74, 146, 190, 255)); p.Dot(13, 14, new Color32(74, 146, 190, 255)); }
            else { p.Disc(12.5f, 11, 3.2f, new Color32(206, 74, 58, 255)); p.Fill(12, 14, 14, 15, new Color32(94, 144, 78, 255)); }
        }, 16, new Vector2(0.5f, 0.5f));

        public static Sprite Sink => DecorArt.Paint("glass_sink", 34, 26, p =>
        {
            p.Box(0, 4, 33, 16, new Color32(236, 232, 220, 255), Ink); p.Fill(3, 9, 30, 13, new Color32(178, 190, 190, 255)); p.Fill(6, 9, 27, 10, new Color32(120, 178, 200, 255)); p.Box(12, 0, 21, 4, IronLight, Ink);
            p.Box(15, 14, 18, 24, Copper, Ink); p.Box(15, 21, 26, 25, Copper, Ink); p.Box(23, 17, 26, 22, Copper, Ink);
        }, 16, new Vector2(0.5f, 0.5f));

        public static Sprite Flame(int frame) => DecorArt.Paint("glass_flame_" + frame, 16, 20, p =>
        {
            for (int y = 0; y < 20; y++)
            {
                float t = y / 19f, half = 7.2f * Mathf.Sqrt(Mathf.Max(0, 1 - t)) * (0.62f + 0.6f * Mathf.Min(1, t * 3)), lean = Mathf.Sin(t * 4 + frame * 2.1f) * t * 2.2f;
                for (int x = 0; x < 16; x++) { float d = Mathf.Abs(x - 7.5f - lean); if (d > half) continue; p.Dot(x, y, y < 4 && d < half * 0.8f ? new Color32(104, 168, 232, 255) : d < half * 0.42f && t < 0.62f ? new Color32(255, 240, 170, 255) : d < half * 0.74f ? new Color32(255, 194, 82, 255) : new Color32(238, 116, 54, 255)); }
            }
        }, 16, new Vector2(0.5f, 0));

        public static Sprite Stain(int kind) => DecorArt.Paint("glass_stain_" + kind, 44, 9, p =>
        {
            for (int x = 0; x < 44; x++) for (int y = 0; y < 9; y++) { float dx = (x - 21.5f) / 21.5f, dy = (y - 4) / 4.4f, r = dx * dx + dy * dy + 0.14f * Mathf.Sin(x * 0.9f + kind); if (r < 1) p.Dot(x, y, y > 5 && r < 0.7f ? new Color32(255, 255, 255, 235) : new Color32(222, 236, 236, 205)); }
        }, 16, new Vector2(0.5f, 0.5f));

        /// <summary>The cup of pencils the cat cannot leave alone.</summary>
        public static Sprite Pencils => DecorArt.Paint("glass_pencils", 14, 22, p =>
        {
            foreach (var (x, h, c) in new[] { (3, 19, new Color32(232, 160, 60, 255)), (6, 21, new Color32(206, 84, 70, 255)), (9, 18, new Color32(94, 156, 120, 255)) }) { p.Box(x - 1, 6, x + 2, h, c, Ink); p.Fill(x, h, x + 1, h, Cream); }
            p.Box(0, 0, 13, 11, new Color32(118, 156, 168, 255), Ink); p.Fill(1, 7, 12, 8, Cream); p.Fill(2, 2, 2, 9, Shine);
        }, 16, new Vector2(0.5f, 0));
        public static Sprite Candle => DecorArt.Paint("glass_candle", 14, 22, p =>
        {
            p.Box(0, 0, 13, 4, Copper, Ink); p.Fill(1, 3, 12, 3, Pale); p.Box(3, 4, 10, 18, Cream, Ink); p.Fill(4, 5, 4, 17, Color.white); p.Fill(9, 12, 9, 17, new Color32(226, 196, 150, 255)); p.Fill(6, 18, 7, 21, Ink);
        }, 16, new Vector2(0.5f, 0));

        public static Sprite Cube => DecorArt.Paint("glass_cube", 9, 9, p => { p.Box(0, 0, 8, 8, new Color32(228, 240, 250, 255), new Color32(134, 158, 186, 255)); p.Fill(1, 5, 5, 7, Color.white); p.Fill(6, 1, 7, 4, new Color32(186, 208, 228, 255)); }, 16, new Vector2(0.5f, 0.5f));
        public static Sprite Lens => DecorArt.Paint("glass_lens", 64, 64, p => { p.Disc(31.5f, 31.5f, 31.6f, Ink); p.Disc(31.5f, 31.5f, 30.4f, Pale); p.Disc(31.5f, 31.5f, 28.6f, Copper); p.Disc(31.5f, 31.5f, 27.4f, Ink); p.Disc(31.5f, 31.5f, 26.4f, new Color32(44, 58, 82, 255)); }, 16, new Vector2(0.5f, 0.5f));
        /// <summary>A seen particle: 0 water, 1 sodium, 2 chlorine, 3 sand, 4 carbon dioxide, 5 acid, 6 chalk.</summary>
        public static Sprite Bit(int kind) => DecorArt.Paint("glass_bit_" + kind, 14, 10, p =>
        {
            Color32 red = new Color32(226, 82, 72, 255), white = new Color32(248, 246, 240, 255), grey = new Color32(96, 96, 108, 255);
            switch (kind)
            {
                case 0: p.Disc(6.5f, 4, 3.3f, red); p.Disc(2.5f, 6.5f, 2, white); p.Disc(10.5f, 6.5f, 2, white); break;
                case 1: p.Disc(6.5f, 4.5f, 3.4f, new Color32(168, 120, 226, 255)); p.Fill(5, 4, 8, 5, white); p.Fill(6, 3, 7, 6, white); break;
                case 2: p.Disc(6.5f, 4.5f, 4.4f, new Color32(110, 196, 104, 255)); p.Fill(5, 4, 8, 5, white); break;
                case 3: p.Box(1, 0, 12, 9, new Color32(196, 146, 82, 255), new Color32(134, 92, 54, 255)); p.Fill(3, 6, 6, 7, new Color32(228, 184, 118, 255)); break;
                case 4: p.Disc(2.6f, 4.5f, 2.6f, red); p.Disc(10.6f, 4.5f, 2.6f, red); p.Disc(6.6f, 4.5f, 2.9f, grey); break;
                case 5: p.Disc(3.6f, 4.5f, 2.8f, grey); p.Disc(7.6f, 4.5f, 2.8f, grey); p.Disc(10.8f, 6.8f, 2.2f, red); p.Disc(10.8f, 2.2f, 2.2f, red); break;
                default: p.Box(1, 1, 12, 8, white, new Color32(176, 172, 176, 255)); break;
            }
        }, 16, new Vector2(0.5f, 0.5f));

        /// <summary>The corner behind the table: plaster and panels, a window, shelves, and the plain table along the front.</summary>
        public static Sprite Backdrop => DecorArt.Paint("glass_backdrop", Wide, High, p =>
        {
            Color32 plaster = new Color32(236, 206, 158, 255), shade = new Color32(222, 188, 140, 255), panel = new Color32(140, 164, 142, 255), panelLight = new Color32(170, 190, 164, 255), panelDark = new Color32(104, 128, 112, 255);
            p.Fill(0, 0, Wide - 1, High - 1, plaster); for (int x = 0; x < Wide; x += 40) p.Fill(x, 84, x + 19, High - 1, shade); // wide paper stripes
            for (int x = 10; x < Wide; x += 20) for (int y = 92; y < High; y += 18) { int at = x + (y / 18 % 2) * 10; p.Fill(at, y, at + 1, y + 1, new Color32(206, 160, 112, 255)); p.Dot(at - 1, y + 2, new Color32(206, 160, 112, 255)); p.Dot(at + 2, y + 2, new Color32(206, 160, 112, 255)); }
            p.Fill(0, 40, Wide - 1, 82, panel); for (int x = 0; x < Wide; x += 28) { p.Fill(x, 40, x, 80, panelDark); p.Fill(x + 1, 40, x + 1, 80, panelLight); } p.Box(0, 80, Wide - 1, 85, Wood, Ink); p.Fill(0, 83, Wide - 1, 83, WoodLight);
            // Two shelves with things of the trade.
            foreach (int from in new[] { 232, 336 }) { p.Box(from, 116, from + 80, 120, Wood, Ink); p.Fill(from + 1, 119, from + 79, 119, WoodLight); foreach (int x in new[] { from + 8, from + 68 }) p.Box(x, 110, x + 4, 116, WoodDark, Ink); }
            Color32[] books = { new Color32(168, 84, 70, 255), new Color32(92, 130, 118, 255), new Color32(214, 160, 84, 255), new Color32(112, 96, 148, 255), new Color32(150, 110, 78, 255) };
            for (int i = 0; i < 7; i++) { int x = 238 + i * 6, h = 134 + i * 5 % 7; p.Box(x, 120, x + 6, h, books[i % 5], Ink); p.Fill(x + 2, h - 5, x + 4, h - 5, Cream); }
            foreach (var (x, c) in new[] { (284, new Color32(120, 178, 150, 255)), (298, new Color32(222, 138, 96, 255)), (344, new Color32(204, 172, 226, 255)), (358, new Color32(236, 200, 104, 255)), (372, new Color32(132, 190, 212, 255)) })
            { p.Box(x, 120, x + 10, 131, c, Ink); p.Fill(x + 1, 128, x + 9, 130, Wall); p.Fill(x + 2, 122, x + 2, 129, Shine); p.Box(x + 1, 131, x + 9, 134, Wood, Ink); }
            p.Box(390, 120, 404, 127, new Color32(196, 104, 76, 255), Ink); foreach (var (x, y) in new[] { (394, 129), (398, 132), (402, 129), (391, 132), (405, 133), (397, 137) }) { p.Disc(x, y, 3.4f, new Color32(70, 112, 74, 255)); p.Disc(x - 0.5f, y + 1, 2, new Color32(112, 158, 98, 255)); }
            for (int x = 225; x < 425; x++) for (int y = 108; y < 142; y++) p.Mix(x, y, plaster, 0.42f);
            // The plain table: a lit top, a rounded edge and a plank front.
            p.Fill(0, 0, Wide - 1, 48, WoodDark); p.Fill(0, 36, Wide - 1, 48, WoodLight); p.Fill(0, 48, Wide - 1, 48, Ink); p.Fill(0, 47, Wide - 1, 47, new Color32(248, 204, 144, 255)); p.Fill(0, 33, Wide - 1, 36, Wood); p.Fill(0, 32, Wide - 1, 32, Ink);
            for (int i = 0; i < 46; i++) { int x = i * 53 % Wide, y = 38 + i * 7 % 8; p.Fill(x, y, x + 9 + i % 9, y, new Color32(212, 152, 92, 255)); }
            for (int y = 10; y < 32; y += 11) p.Fill(0, y, Wide - 1, y, WoodDeep); for (int i = 0; i < 40; i++) { int x = i * 71 % Wide, y = 3 + i * 5 % 27; p.Fill(x, y, x + 12 + i % 7, y, new Color32(126, 76, 48, 255)); }
        }, 16, new Vector2(0.5f, 0.5f));

        /// <summary>The window's frame; the view behind it changes with the hour and mists over.</summary>
        public static Sprite Window => DecorArt.Paint("glass_window", 58, 58, p =>
        {
            p.Box(0, 0, 57, 57, Wood, Ink); p.Fill(1, 55, 56, 56, WoodLight); p.Fill(5, 7, 52, 52, default); p.Box(27, 6, 30, 53, Wood, Ink); p.Box(4, 28, 53, 31, Wood, Ink); p.Box(0, 0, 57, 5, WoodLight, Ink);
            for (int x = 4; x < 54; x++) { p.Dot(x, 6, Ink); p.Dot(x, 53, Ink); } for (int y = 6; y < 54; y++) { p.Dot(4, y, Ink); p.Dot(53, y, Ink); }
        }, 16, new Vector2(0.5f, 0.5f));
        public static Sprite View(bool night) => DecorArt.Paint("glass_view_" + night, 50, 48, p =>
        {
            for (int y = 0; y < 48; y++) { float t = y / 47f; p.Fill(0, y, 49, y, night ? Color32.Lerp(new Color32(92, 78, 130, 255), new Color32(38, 42, 86, 255), t) : Color32.Lerp(new Color32(255, 214, 150, 255), new Color32(146, 200, 216, 255), t)); }
            if (night) { p.Disc(38, 36, 4.5f, Cream); foreach (var (x, y) in new[] { (6, 40), (14, 30), (20, 43), (30, 26), (44, 24), (10, 22) }) p.Dot(x, y, Cream); } else { p.Disc(38, 34, 5.5f, new Color32(255, 244, 196, 255)); p.Fill(5, 36, 16, 38, Color.white); p.Fill(8, 39, 13, 40, Color.white); }
            Color32 hill = night ? new Color32(48, 60, 78, 255) : new Color32(118, 160, 98, 255), near = night ? new Color32(34, 46, 60, 255) : new Color32(86, 132, 84, 255); p.Disc(12, -8, 21, hill); p.Disc(42, -12, 24, near);
        }, 16, new Vector2(0.5f, 0.5f));

        // ------------------------------------------------------------ in the room

        /// <summary>The table as it stands in the room, with what is on it in small.</summary>
        public static Sprite Small => DecorArt.Paint("glass_room_table", 136, 34, p =>
        {
            foreach (int x in new[] { 6, 122 }) { p.Box(x, 0, x + 7, 22, WoodDark, Ink); p.Fill(x + 2, 1, x + 2, 20, Wood); }
            p.Box(12, 12, 123, 20, WoodDark, Ink); for (int x = 20; x < 116; x += 24) { p.Box(x, 13, x + 18, 19, Wood, Ink); p.Fill(x + 8, 15, x + 10, 16, Copper); }
            p.Box(0, 20, 135, 33, WoodLight, Ink); p.Fill(1, 21, 134, 23, Wood); p.Fill(1, 32, 134, 32, new Color32(248, 204, 144, 255)); for (int i = 0; i < 14; i++) p.Fill(6 + i * 37 % 118, 25 + i % 6, 12 + i * 37 % 118, 25 + i % 6, new Color32(212, 152, 92, 255));
        }, LabFixtures.PixelsPerUnit);
        public static Sprite Mini(Piece piece) => DecorArt.Paint("glass_mini_" + piece, 18, 34, p =>
        {
            Color32 blue = new Color32(128, 198, 222, 255);
            switch (piece)
            {
                case Piece.Flask: p.Disc(8.5f, 6, 6.4f, Ink); p.Box(6, 10, 11, 18, Wall, Ink); p.Disc(8.5f, 6, 5.2f, Wall); p.Fill(4, 2, 13, 5, blue); p.Dot(5, 8, Color.white); break;
                case Piece.Beaker: p.Box(3, 0, 14, 12, Wall, Ink); p.Fill(4, 1, 13, 6, blue); p.Fill(5, 7, 5, 10, Color.white); break;
                case Piece.Dish: p.Box(0, 0, 17, 5, Wall, Ink); p.Fill(1, 1, 16, 2, blue); break;
                case Piece.Jar: p.Box(4, 0, 13, 13, Wall, Ink); p.Box(6, 13, 11, 16, Wall, Ink); p.Fill(6, 2, 6, 10, Color.white); break;
                case Piece.Cooler: p.Box(3, 0, 14, 2, Iron, Ink); p.Box(7, 2, 10, 14, Iron, Ink); p.Box(4, 14, 13, 27, blue, Ink); for (int y = 16; y < 26; y += 3) p.Fill(6, y, 11, y, Pale); break;
                case Piece.Burner: p.Box(0, 0, 17, 9, IronLight, Ink); p.Fill(2, 1, 15, 7, new Color32(74, 52, 46, 255)); p.Box(6, 0, 11, 4, Copper, Ink); break;
                case Piece.Filter: p.Box(15, 0, 17, 26, Iron, Ink); for (int y = 14; y < 24; y++) { int h = 1 + (y - 14) * 7 / 10; p.Fill(8 - h, y, 9 + h, y, Cream); p.Dot(7 - h, y, Ink); p.Dot(10 + h, y, Ink); } p.Fill(0, 24, 17, 24, Ink); break;
            }
        }, LabFixtures.PixelsPerUnit);
    }
}
