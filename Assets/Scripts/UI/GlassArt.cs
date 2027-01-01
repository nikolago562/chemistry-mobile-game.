using System;
using UnityEngine;
using Piece = ChemistryGame.GlassTable.Piece;

namespace ChemistryGame
{
    /// <summary>
    /// Chapter 9's look, tried on one table: warm wood, a dark outline round everything, and glass whose inside is a shape of its own,
    /// so what is in it fills it properly. One painted pixel is <see cref="Scale"/> board units.
    /// </summary>
    public static partial class GlassArt
    {
        public const int Scale = 3, Wide = 640, High = 150, TableTop = 43;
        private static readonly Color32 Ink = new Color32(62, 38, 34, 255), Wall = new Color32(206, 232, 226, 255), Dim = new Color32(146, 190, 190, 255), Faint = new Color32(226, 244, 238, 46),
            Shine = new Color32(255, 255, 255, 210), Copper = new Color32(204, 116, 70, 255), Pale = new Color32(246, 178, 122, 255), Dark = new Color32(134, 70, 48, 255),
            Wood = new Color32(196, 134, 80, 255), WoodLight = new Color32(228, 172, 110, 255), WoodDark = new Color32(142, 88, 54, 255), WoodDeep = new Color32(108, 64, 44, 255),
            Iron = new Color32(92, 84, 92, 255), IronLight = new Color32(140, 132, 138, 255), Cream = new Color32(253, 233, 192, 255);

        public static Vector2Int Size(Piece piece) => piece switch
        {
            Piece.Flask => new Vector2Int(36, 47), Piece.Beaker => new Vector2Int(32, 35), Piece.Dish => new Vector2Int(48, 16), Piece.Jar => new Vector2Int(30, 43),
            Piece.Cooler => new Vector2Int(38, 82), Piece.Burner => new Vector2Int(40, 27), Piece.Filter => new Vector2Int(54, 76), Piece.Clips => new Vector2Int(44, 51), Piece.Battery => new Vector2Int(40, 32), Piece.Lamp => new Vector2Int(30, 40), _ => Vector2Int.one,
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
                if (piece is Piece.Clips or Piece.Battery or Piece.Lamp) { Electric(p, piece); return; }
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

        /// <summary>A soft pale rim to lie behind a piece, so glass reads at a glance over anything; two pixels wider on every side.</summary>
        public static Sprite Halo(Piece piece)
        {
            var s = Size(piece); return DecorArt.Paint("glass_halo_" + piece, s.x + 4, s.y + 4, p =>
            {
                var art = Sprite(piece).texture.GetPixels32();
                for (int x = 0; x < p.W; x++) for (int y = 0; y < p.H; y++)
                {
                    int near = 99; for (int i = -2; i <= 2; i++) for (int j = -2; j <= 2; j++) { int u = x - 2 + i, v = y - 2 + j; if (u >= 0 && v >= 0 && u < s.x && v < s.y && art[v * s.x + u].a > 200) near = Mathf.Min(near, i * i + j * j); }
                    if (near <= 1) p.Dot(x, y, new Color32(255, 246, 222, 235)); else if (near <= 5) p.Dot(x, y, new Color32(255, 240, 206, 120));
                }
            }, 16, new Vector2(0.5f, 0.5f));
        }
        /// <summary>The lamp over the table, lit from the evening on.</summary>
        public static Sprite Lamp(bool lit) => DecorArt.Paint("glass_lamp_" + lit, 46, 26, p =>
        {
            p.Box(21, 17, 24, 25, Iron, Ink); for (int y = 5; y < 18; y++) { int h = 5 + (17 - y) * 15 / 12; p.Fill(22 - h, y, 23 + h, y, Ink); p.Fill(23 - h, y, 22 + h, y, new Color32(92, 138, 122, 255)); p.Fill(24 - h, y, 26 - h, y, new Color32(140, 184, 160, 255)); }
            p.Box(2, 3, 43, 6, Copper, Ink); p.Fill(3, 5, 42, 5, Pale); p.Disc(22.5f, 2.5f, 4.4f, Ink); p.Disc(22.5f, 2.5f, 3.4f, lit ? new Color32(255, 240, 176, 255) : new Color32(214, 208, 190, 255));
        }, 16, new Vector2(0.5f, 1));
        /// <summary>What is made, in small, for a wish and for the shelf.</summary>
        public static Sprite Good(GlassTable.Recipe recipe) => recipe != GlassTable.Recipe.Crystals ? DecorArt.Paint("glass_good_" + recipe, 18, 18, p => Ware(p, recipe), LabFixtures.PixelsPerUnit) : DecorArt.Paint("glass_good_salt", 18, 14, p =>
        {
            foreach (var (x, y, w) in new[] { (0, 0, 7), (6, 0, 6), (11, 0, 6), (3, 5, 6), (9, 5, 5) }) { p.Box(x, y, x + w, y + w, new Color32(228, 240, 250, 255), new Color32(96, 118, 150, 255)); p.Fill(x + 1, y + w - 2, x + w - 2, y + w - 1, Color.white); }
        }, LabFixtures.PixelsPerUnit);

        private static readonly Color32 Violet = new Color32(136, 84, 176, 255), Rose = new Color32(238, 112, 146, 255), Azure = new Color32(66, 118, 206, 255), Water = new Color32(128, 198, 222, 255), Gem = new Color32(58, 132, 230, 255), Snow = new Color32(252, 250, 244, 255);
        private static void Ware(Px p, GlassTable.Recipe recipe)
        {
            void Beaker(Color32 low, Color32 high) { p.Box(2, 0, 15, 15, Wall, Ink); p.Fill(3, 1, 14, 5, low); p.Fill(3, 6, 14, 10, high); p.Fill(4, 7, 4, 13, Color.white); }
            if (WareMetal(p, recipe) || WareHome(p, recipe)) return;
            void InkPot(Color32 c) { p.Box(2, 0, 15, 11, c, Ink); p.Fill(3, 9, 14, 10, Wall); p.Box(6, 11, 11, 16, Copper, Ink); p.Fill(7, 14, 10, 15, Pale); p.Fill(4, 2, 4, 8, Color.white); p.Box(7, 3, 13, 7, Cream, Ink); }
            switch (recipe)
            {
                case GlassTable.Recipe.PureWater: Beaker(Water, Water); break;
                case GlassTable.Recipe.Gas: p.Box(3, 0, 14, 13, Wall, Ink); p.Fill(4, 1, 13, 11, new Color32(250, 236, 186, 255)); p.Box(5, 13, 12, 16, Copper, Ink); p.Fill(5, 2, 5, 10, Color.white); break;
                case GlassTable.Recipe.Fizz: Beaker(Water, Water); foreach (var (x, y) in new[] { (6, 2), (9, 5), (12, 3), (7, 8), (11, 9), (10, 12), (7, 12) }) p.Fill(x, y, x + 1, y + 1, Color.white); break;
                case GlassTable.Recipe.Purple: InkPot(Violet); break;
                case GlassTable.Recipe.Pink: InkPot(Rose); break;
                case GlassTable.Recipe.Blue: InkPot(Azure); break;
                case GlassTable.Recipe.White: p.Box(1, 0, 16, 6, new Color32(150, 186, 176, 255), Ink); for (int y = 6; y < 14; y++) { int h = 7 - (y - 6) * 7 / 8; p.Fill(8 - h, y, 9 + h, y, Snow); p.Dot(7 - h, y, Ink); p.Dot(10 + h, y, Ink); } p.Fill(8, 14, 9, 14, Ink); p.Fill(9, 7, 13, 8, new Color32(222, 218, 214, 255)); break;
                case GlassTable.Recipe.Vitriol: Crystals(p, 0); break;
                case GlassTable.Recipe.Oxygen: p.Box(3, 0, 14, 13, Wall, Ink); p.Fill(4, 1, 13, 11, new Color32(250, 196, 186, 255)); p.Box(5, 13, 12, 16, Copper, Ink); p.Fill(5, 2, 5, 10, Color.white); p.Disc(8, 6, 1.6f, new Color32(226, 82, 72, 255)); p.Disc(10.6f, 6, 1.6f, new Color32(226, 82, 72, 255)); break;
                case GlassTable.Recipe.HotIce: p.Box(0, 0, 17, 5, new Color32(150, 186, 176, 255), Ink); foreach (var (x, tilt, h) in new[] { (4, -2, 9), (8, 0, 12), (13, 2, 9), (6, -1, 7), (11, 1, 8) }) for (int y = 0; y < h; y++) { int at = x + tilt * y / 6; p.Dot(at - 1, 5 + y, new Color32(126, 158, 196, 255)); p.Dot(at, 5 + y, Color.white); p.Dot(at + 1, 5 + y, y == h - 1 ? new Color32(126, 158, 196, 255) : new Color32(206, 224, 242, 255)); } break;
                case GlassTable.Recipe.Tower: Beaker(Rose, Azure); p.Fill(3, 5, 14, 5, Violet); break;
            }
        }
        /// <summary>Blue crystals: slanting ones, not cubes.</summary>
        private static void Crystals(Px p, int up)
        {
            foreach (var (x, y, w, h) in new[] { (0, 0, 7, 8), (9, 0, 6, 7), (4, 4, 7, 11) })
                for (int j = 0; j <= h; j++) for (int i = 0; i <= w; i++) { int at = x + i + j / 4; if (at > 17) continue; p.Dot(at, up + y + j, i == 0 || i == w || j == 0 || j == h ? new Color32(28, 52, 116, 255) : i < 3 && j > h / 3 ? new Color32(156, 208, 255, 255) : Gem); }
        }
        /// <summary>A small star for how well a recipe is known.</summary>
        public static Sprite Star(bool got) => DecorArt.Paint("glass_star_" + got, 11, 11, p =>
        {
            Color32 c = got ? new Color32(250, 196, 70, 255) : new Color32(214, 204, 184, 255), edge = got ? new Color32(150, 92, 32, 255) : new Color32(170, 158, 140, 255); string[] rows = { ".....#.....", "....#o#....", "....#o#....", "#####o#####", "#ooooooooo#", ".#ooooooo#.", "..#ooooo#..", "..#ooooo#..", ".#ooo#ooo#.", ".#o##.##o#.", ".##.....##." };
            for (int y = 0; y < 11; y++) for (int x = 0; x < 11; x++) if (rows[10 - y][x] != '.') p.Dot(x, y, rows[10 - y][x] == '#' ? edge : c);
        }, 16, new Vector2(0.5f, 0.5f));
        /// <summary>More on the next page of the tray.</summary>
        public static Sprite More => DecorArt.Paint("glass_more", 26, 22, p => { for (int k = 0; k < 3; k++) { p.Box(2 + k * 3, 1 + k * 4, 17 + k * 3, 9 + k * 4, k == 2 ? WoodLight : Wood, Ink); } p.Fill(12, 13, 19, 13, Ink); p.Fill(17, 11, 17, 15, Ink); p.Fill(18, 12, 18, 14, Ink); }, 16, new Vector2(0.5f, 0.5f));
        /// <summary>The better pieces' and the bigger box's pictures: the piece with a gold star on it.</summary>
        public static Sprite Better(GlassLab.Upgrade what)
        {
            if (what == GlassLab.Upgrade.Box) return SaleBox; if (GlassLab.Helper(what)) return HelperArt(what); var art = Sprite(what == GlassLab.Upgrade.Filter ? Piece.Filter : what == GlassLab.Upgrade.Burner ? Piece.Burner : what == GlassLab.Upgrade.Battery ? Piece.Battery : Piece.Cooler); int w = (int)art.rect.width, h = (int)art.rect.height;
            return DecorArt.Paint("glass_better_" + what, w, h, p => { var from = art.texture.GetPixels32(); for (int x = 0; x < w; x++) for (int y = 0; y < h; y++) if (from[y * w + x].a > 0) p.Dot(x, y, from[y * w + x]); var star = Star(true).texture.GetPixels32(); for (int x = 0; x < 11; x++) for (int y = 0; y < 11; y++) if (star[y * 11 + x].a > 0) p.Dot(x + 1, y + h - 12, star[y * 11 + x]); }, 16, new Vector2(0.5f, 0.5f));
        }
        /// <summary>The box by the shelf whose things are sold at night, with a coin on its front.</summary>
        public static Sprite SaleBox => DecorArt.Paint("glass_sale_box", 30, 22, p =>
        {
            p.Box(0, 0, 29, 17, Wood, Ink); p.Fill(1, 11, 28, 11, WoodDeep); p.Fill(1, 5, 28, 5, WoodDeep); p.Fill(1, 14, 28, 16, WoodLight); p.Box(2, 17, 27, 21, WoodDeep, Ink); p.Disc(14.5f, 8, 5.4f, Ink); p.Disc(14.5f, 8, 4.4f, new Color32(250, 196, 70, 255)); p.Fill(14, 6, 15, 10, new Color32(176, 112, 36, 255));
        }, LabFixtures.PixelsPerUnit);
        /// <summary>The order board on the wall with as many notes as there are orders.</summary>
        public static Sprite Notes(int count) => DecorArt.Paint("glass_board_" + count, 46, 28, p =>
        {
            p.Box(0, 0, 45, 27, Wood, Ink); p.Box(3, 3, 42, 24, new Color32(204, 158, 104, 255), WoodDeep);
            for (int k = 0; k < count; k++) { int x = 5 + k * 13, y = 6 + k % 2 * 2; p.Box(x, y, x + 10, y + 13, new Color32(255, 246, 222, 255), Ink); p.Fill(x + 2, y + 8, x + 8, y + 8, new Color32(170, 146, 120, 255)); p.Fill(x + 2, y + 5, x + 6, y + 5, new Color32(170, 146, 120, 255)); p.Disc(x + 5, y + 12, 1.6f, new Color32(214, 78, 66, 255)); }
        }, LabFixtures.PixelsPerUnit);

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
            if (BottleMetal(p, stuff) || BottleHome(p, stuff)) return;
            if (stuff == GlassTable.Stuff.Chalk)
            {
                p.Box(2, 0, 21, 14, Wood, Ink); p.Fill(3, 11, 20, 13, WoodLight); p.Fill(9, 4, 14, 8, Cream);
                foreach (var (x, y) in new[] { (5, 14), (9, 17), (13, 15), (16, 14) }) { p.Box(x - 1, y - 1, x + 4, y + 5, new Color32(250, 246, 238, 255), Ink); p.Fill(x + 2, y, x + 3, y + 1, new Color32(214, 208, 204, 255)); }
                return;
            }
            void Care() { for (int y = 0; y < 8; y++) { int h = 4 - y / 2; p.Fill(12 - h, 8 + y, 13 + h, 8 + y, y == 0 || h < 1 ? Ink : new Color32(250, 196, 70, 255)); p.Dot(12 - h, 8 + y, Ink); p.Dot(13 + h, 8 + y, Ink); } p.Fill(12, 11, 13, 13, Ink); p.Fill(12, 9, 13, 9, Ink); }
            if (stuff == GlassTable.Stuff.Cabbage)
            {
                p.Disc(11.5f, 12, 11.6f, Ink); p.Disc(11.5f, 12, 10.4f, new Color32(122, 58, 134, 255)); p.Disc(11.5f, 11, 8.4f, new Color32(172, 96, 176, 255)); p.Box(9, 0, 14, 5, Cream, Ink);
                p.Fill(11, 4, 12, 18, new Color32(240, 220, 236, 255)); for (int k = 0; k < 6; k++) { p.Dot(10 - k, 8 + k, new Color32(240, 220, 236, 255)); p.Dot(13 + k, 8 + k, new Color32(240, 220, 236, 255)); if (k < 5) { p.Dot(10 - k, 13 + k, new Color32(240, 220, 236, 255)); p.Dot(13 + k, 13 + k, new Color32(240, 220, 236, 255)); } } return;
            }
            if (stuff == GlassTable.Stuff.Peroxide) { Color32 brown = new Color32(136, 82, 52, 255); p.Box(3, 0, 20, 23, brown, Ink); p.Fill(4, 20, 19, 22, new Color32(178, 118, 78, 255)); p.Box(8, 23, 15, 28, brown, Ink); p.Box(7, 28, 16, 33, Cream, Ink); p.Fill(5, 2, 5, 19, new Color32(206, 150, 104, 255)); Care(); return; }
            if (stuff == GlassTable.Stuff.Yeast) { Color32 pack = new Color32(238, 196, 104, 255); p.Box(2, 0, 21, 25, pack, Ink); p.Box(2, 25, 21, 30, new Color32(206, 84, 70, 255), Ink); p.Fill(4, 27, 19, 28, new Color32(240, 150, 126, 255)); p.Disc(11.5f, 12, 7, Cream); foreach (var (x, y) in new[] { (9, 11), (13, 13), (12, 8), (10, 15) }) { p.Disc(x, y, 2.4f, new Color32(188, 142, 90, 255)); p.Disc(x, y, 1.4f, new Color32(226, 188, 136, 255)); } p.Fill(4, 2, 4, 23, new Color32(255, 230, 168, 255)); return; }
            if (stuff == GlassTable.Stuff.Soda) { p.Box(2, 0, 21, 28, new Color32(236, 240, 244, 255), Ink); p.Fill(3, 18, 20, 27, new Color32(92, 146, 196, 255)); p.Box(5, 28, 18, 32, new Color32(236, 240, 244, 255), Ink); p.Fill(5, 22, 18, 24, Color.white); for (int k = 0; k < 4; k++) p.Fill(9 - k, 5 + k, 14 + k, 5 + k, new Color32(204, 210, 216, 255)); p.Fill(4, 2, 4, 26, Color.white); return; }
            if (stuff == GlassTable.Stuff.Copper) { p.Box(3, 0, 20, 23, Gem, Ink); p.Fill(4, 17, 19, 22, Wall); p.Fill(4, 15, 14, 17, new Color32(120, 182, 250, 255)); p.Box(5, 23, 18, 29, Iron, Ink); p.Fill(6, 27, 17, 28, IronLight); Care(); p.Fill(5, 4, 5, 20, Shine); return; }
            if (stuff == GlassTable.Stuff.Salt) { p.Box(1, 0, 22, 8, new Color32(150, 186, 176, 255), Ink); foreach (var (x, y, w) in new[] { (3, 8, 8), (11, 8, 8), (7, 15, 8) }) { p.Box(x, y, x + w, y + w, new Color32(228, 240, 250, 255), new Color32(96, 118, 150, 255)); p.Fill(x + 1, y + w - 3, x + w - 3, y + w - 1, Color.white); } return; }
            Color32 liquid = stuff switch { GlassTable.Stuff.Brine => new Color32(178, 146, 96, 255), GlassTable.Stuff.Tap => new Color32(128, 198, 222, 255), GlassTable.Stuff.Lime => new Color32(214, 232, 232, 255), GlassTable.Stuff.Pure => new Color32(150, 216, 240, 255), GlassTable.Stuff.Purple => Violet, GlassTable.Stuff.Pink => Rose, GlassTable.Stuff.Blue => Azure, _ => new Color32(236, 204, 110, 255) };
            p.Box(3, 0, 20, 23, liquid, Ink); p.Fill(4, 19, 19, 22, Wall); p.Fill(4, 1, 19, 2, new Color32((byte)(liquid.r * 0.8f), (byte)(liquid.g * 0.8f), (byte)(liquid.b * 0.8f), 255));
            p.Box(8, 23, 15, 30, Wall, Ink); p.Box(7, 29, 16, 33, Copper, Ink); p.Fill(5, 4, 5, 20, Shine); if (stuff == GlassTable.Stuff.Lime) { Care(); return; } p.Box(7, 7, 18, 16, Cream, Ink); if (stuff is GlassTable.Stuff.Purple or GlassTable.Stuff.Pink or GlassTable.Stuff.Blue) { p.Disc(12.5f, 11, 3, liquid); return; }
            if (stuff == GlassTable.Stuff.Pure) { p.Disc(12.5f, 10.5f, 2.6f, Azure); p.Fill(12, 13, 13, 14, Azure); p.Dot(12, 11, Color.white); p.Fill(9, 14, 9, 14, new Color32(250, 196, 70, 255)); p.Fill(16, 14, 16, 14, new Color32(250, 196, 70, 255)); return; }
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
        /// <summary>A seen particle: 0 water, 1 sodium, 2 chlorine, 3 sand, 4 carbon dioxide, 5 acid, 6 chalk, 7 to 9 the cabbage colour in purple, pink and blue, 10 calcium, 11 copper, 12 soda, 13 zinc, 14 hydrogen, 15 oxygen, 16 peroxide.</summary>
        public static Sprite Bit(int kind) => DecorArt.Paint("glass_bit_" + kind, 14, 10, p =>
        {
            Color32 red = new Color32(226, 82, 72, 255), white = new Color32(248, 246, 240, 255), grey = new Color32(96, 96, 108, 255); if (BitHome(p, kind)) return;
            switch (kind)
            {
                case 0: p.Disc(6.5f, 4, 3.3f, red); p.Disc(2.5f, 6.5f, 2, white); p.Disc(10.5f, 6.5f, 2, white); break;
                case 1: p.Disc(6.5f, 4.5f, 3.4f, new Color32(168, 120, 226, 255)); p.Fill(5, 4, 8, 5, white); p.Fill(6, 3, 7, 6, white); break;
                case 2: p.Disc(6.5f, 4.5f, 4.4f, new Color32(110, 196, 104, 255)); p.Fill(5, 4, 8, 5, white); break;
                case 3: p.Box(1, 0, 12, 9, new Color32(196, 146, 82, 255), new Color32(134, 92, 54, 255)); p.Fill(3, 6, 6, 7, new Color32(228, 184, 118, 255)); break;
                case 4: p.Disc(2.6f, 4.5f, 2.6f, red); p.Disc(10.6f, 4.5f, 2.6f, red); p.Disc(6.6f, 4.5f, 2.9f, grey); break;
                case 5: p.Disc(3.6f, 4.5f, 2.8f, grey); p.Disc(7.6f, 4.5f, 2.8f, grey); p.Disc(10.8f, 6.8f, 2.2f, red); p.Disc(10.8f, 2.2f, 2.2f, red); break;
                case 7: case 8: case 9: var c = kind == 7 ? Violet : kind == 8 ? Rose : Azure; p.Disc(3.4f, 4.5f, 3.3f, c); p.Disc(8, 4.5f, 3.3f, c); p.Disc(11.4f, 7, 1.8f, c); p.Disc(3.4f, 4.5f, 1.4f, white); p.Disc(8, 4.5f, 1.4f, white); break;
                case 10: p.Disc(6.5f, 4.5f, 4.4f, new Color32(232, 176, 92, 255)); p.Fill(5, 4, 8, 5, white); p.Fill(6, 3, 7, 6, white); break;
                case 11: p.Disc(6.5f, 4.5f, 4, Gem); p.Fill(5, 4, 8, 5, white); p.Fill(6, 3, 7, 6, white); break;
                case 12: p.Disc(3, 4.5f, 2.6f, red); p.Disc(7, 4.5f, 2.8f, grey); p.Disc(10.6f, 6.6f, 2.2f, red); p.Disc(10.6f, 2.4f, 2.2f, red); p.Disc(1.6f, 7.6f, 1.6f, white); break;
                case 13: p.Disc(6.5f, 4.5f, 4, ZincDark); p.Fill(5, 4, 8, 5, white); p.Fill(6, 3, 7, 6, white); break;
                case 14: p.Disc(4.4f, 4.5f, 2.6f, white); p.Disc(8.6f, 4.5f, 2.6f, white); break;
                case 15: p.Disc(4, 4.5f, 3.2f, red); p.Disc(9, 4.5f, 3.2f, red); break;
                case 16: p.Disc(4.4f, 4, 2.9f, red); p.Disc(8.8f, 5, 2.9f, red); p.Disc(1.8f, 6.8f, 1.8f, white); p.Disc(11.4f, 2.2f, 1.8f, white); break;
                default: p.Box(1, 1, 12, 8, white, new Color32(176, 172, 176, 255)); break;
            }
        }, 16, new Vector2(0.5f, 0.5f));

        /// <summary>The middle of the window in the painted corner.</summary>
        private const int PaneX = 123, PaneY = 106;
        /// <summary>
        /// The corner behind the table: plaster and panels, a window, shelves, and the plain table along the front. The wall is out of focus and
        /// faded, the table is sharp. <paramref name="phase"/>: 0 day, 1 evening, 2 night, when only the lamp's circle is light.
        /// </summary>
        public static Sprite Backdrop(int phase, bool two = false, int walls = 0, int table = 0) => DecorArt.Paint("glass_backdrop_" + phase + two + walls + "_" + table, two ? Wide + Second : Wide, High, p =>
        {
            int w = p.W; var halves = two ? new[] { 0, Second } : new[] { 0 };
            const int edge = 49; // the table's back edge
            Color32 plaster = new Color32(236, 206, 158, 255), shade = new Color32(222, 188, 140, 255), panel = new Color32(140, 164, 142, 255), panelLight = new Color32(170, 190, 164, 255), panelDark = new Color32(104, 128, 112, 255);
            p.Fill(0, 0, w - 1, High - 1, plaster); for (int x = 0; x < w; x += 40) p.Fill(x, 84, x + 19, High - 1, shade); // wide paper stripes
            for (int x = 10; x < w; x += 20) for (int y = 92; y < High; y += 18) { int at = x + (y / 18 % 2) * 10; p.Fill(at, y, at + 1, y + 1, new Color32(206, 160, 112, 255)); p.Dot(at - 1, y + 2, new Color32(206, 160, 112, 255)); p.Dot(at + 2, y + 2, new Color32(206, 160, 112, 255)); }
            p.Fill(0, 40, w - 1, 82, panel); for (int x = 0; x < w; x += 28) { p.Fill(x, 40, x, 80, panelDark); p.Fill(x + 1, 40, x + 1, 80, panelLight); } if (walls > 0) { LookArt.Paper(p, walls, 0, 84, w - 1, High - 1); LookArt.Panel(p, walls, 0, 40, w - 1, 82, 28); plaster = LookArt.PaperColor(walls); } p.Box(0, 80, w - 1, 85, Wood, Ink); p.Fill(0, 83, w - 1, 83, WoodLight);
            // Two shelves with things of the trade.
            foreach (int half in halves) foreach (int from in new[] { 232 + half, 336 + half }) { p.Box(from, 116, from + 80, 120, Wood, Ink); p.Fill(from + 1, 119, from + 79, 119, WoodLight); foreach (int x in new[] { from + 8, from + 68 }) p.Box(x, 110, x + 4, 116, WoodDark, Ink); }
            Color32[] books = { new Color32(168, 84, 70, 255), new Color32(92, 130, 118, 255), new Color32(214, 160, 84, 255), new Color32(112, 96, 148, 255), new Color32(150, 110, 78, 255) };
            foreach (int half in halves) for (int i = 0; i < 7; i++) { int x = 238 + half + i * 6, h = 134 + (i + half) * 5 % 7; p.Box(x, 120, x + 6, h, books[i % 5], Ink); p.Fill(x + 2, h - 5, x + 4, h - 5, Cream); }
            foreach (var (x, c) in new[] { (284, new Color32(120, 178, 150, 255)), (298, new Color32(222, 138, 96, 255)), (344, new Color32(204, 172, 226, 255)), (358, new Color32(236, 200, 104, 255)), (372, new Color32(132, 190, 212, 255)) })
            { p.Box(x, 120, x + 10, 131, c, Ink); p.Fill(x + 1, 128, x + 9, 130, Wall); p.Fill(x + 2, 122, x + 2, 129, Shine); p.Box(x + 1, 131, x + 9, 134, Wood, Ink); }
            p.Box(390, 120, 404, 127, new Color32(196, 104, 76, 255), Ink); foreach (var (x, y) in new[] { (394, 129), (398, 132), (402, 129), (391, 132), (405, 133), (397, 137) }) { p.Disc(x, y, 3.4f, new Color32(70, 112, 74, 255)); p.Disc(x - 0.5f, y + 1, 2, new Color32(112, 158, 98, 255)); }
            if (two) foreach (var (x, c) in new[] { (630, new Color32(222, 138, 96, 255)), (644, new Color32(120, 178, 150, 255)), (690, new Color32(236, 200, 104, 255)), (704, new Color32(132, 190, 212, 255)), (718, new Color32(204, 172, 226, 255)), (736, new Color32(222, 138, 96, 255)) }) { p.Box(x, 120, x + 10, 131, c, Ink); p.Fill(x + 1, 128, x + 9, 130, Wall); p.Box(x + 1, 131, x + 9, 134, Wood, Ink); }
            foreach (int half in halves) for (int x = 225 + half; x < 425 + half; x++) for (int y = 108; y < 142; y++) p.Mix(x, y, plaster, 0.25f);
            foreach (int half in halves) Pane(p, phase, PaneX + half); p.Blur(edge, 2); p.Blur(edge, 1);
            // The plain table: a lit top, a rounded edge and a plank front.
            var wood = LookArt.Wood(table); var plank = table == 0 ? new Color32(126, 76, 48, 255) : Color32.Lerp(wood.Dark, wood.Deep, 0.45f);
            p.Fill(0, 0, w - 1, 48, wood.Dark); p.Fill(0, 36, w - 1, 48, wood.Light); p.Fill(0, 48, w - 1, 48, Ink); p.Fill(0, 47, w - 1, 47, wood.Edge); p.Fill(0, 33, w - 1, 36, wood.Wood); p.Fill(0, 32, w - 1, 32, Ink);
            for (int i = 0; i < 46 * w / Wide; i++) { int x = i * 53 % w, y = 38 + i * 7 % 8; p.Fill(x, y, x + 9 + i % 9, y, wood.Line); }
            for (int y = 10; y < 32; y += 11) p.Fill(0, y, w - 1, y, wood.Deep); for (int i = 0; i < 40 * w / Wide; i++) { int x = i * 71 % w, y = 3 + i * 5 % 27; p.Fill(x, y, x + 12 + i % 7, y, plank); }
            // The wall steps back, and the hour colours everything but the light under the lamp. The sky keeps its own colours.
            for (int x = 0; x < w; x++) for (int y = 0; y < High; y++)
            {
                bool wall = y >= edge, sky = (Mathf.Abs(x - PaneX) < 24 || two && Mathf.Abs(x - PaneX - Second) < 24) && Mathf.Abs(y - PaneY) < 23; float dx = (two ? Mathf.Min(Mathf.Abs(x - LampX), Mathf.Abs(x - LampX - Second)) : x - LampX) / 190f, dy = (y - 62) / 74f, lit = Mathf.Exp(-(dx * dx + dy * dy));
                if (phase == 0) { if (wall && !sky) p.Mix(x, y, new Color32(238, 220, 186, 255), 0.34f); }
                else if (phase == 1) { if (!sky) p.Mix(x, y, new Color32(176, 104, 84, 255), (wall ? 0.5f : 0.3f) * (1 - 0.5f * lit)); }
                else if (!sky) p.Mix(x, y, new Color32(38, 32, 66, 255), (wall ? 0.8f : 0.62f) * (1 - 0.52f * lit));
            }
        }, 16, new Vector2(0.5f, 0.5f));
        /// <summary>Where the lamp hangs, in the corner's pixels.</summary>
        public const int LampX = 354;
        /// <summary>How far a double table's second half lies, in the corner's pixels.</summary>
        public const int Second = 342;

        /// <summary>The window with the sky of the hour.</summary>
        private static void Pane(Px p, int phase, int middle)
        {
            const int low = PaneY - 29, y0 = low + 6; int left = middle - 29, x0 = left + 4; p.Box(left, low, left + 57, low + 57, Wood, Ink);
            Color32 down = phase == 0 ? new Color32(255, 214, 150, 255) : phase == 1 ? new Color32(255, 158, 92, 255) : new Color32(74, 66, 120, 255), up = phase == 0 ? new Color32(146, 200, 216, 255) : phase == 1 ? new Color32(150, 104, 158, 255) : new Color32(24, 28, 66, 255);
            Color32 hill = phase == 0 ? new Color32(118, 160, 98, 255) : phase == 1 ? new Color32(126, 100, 94, 255) : new Color32(34, 44, 64, 255), near = phase == 0 ? new Color32(86, 132, 84, 255) : phase == 1 ? new Color32(92, 74, 82, 255) : new Color32(22, 30, 46, 255);
            for (int x = 0; x < 50; x++) for (int y = 0; y < 48; y++)
            {
                Color32 c = Color32.Lerp(down, up, y / 47f); float sx = x - 38, sy = y - (phase == 1 ? 17 : 36); if (sx * sx + sy * sy < 30) c = phase == 1 ? new Color32(255, 226, 150, 255) : new Color32(255, 246, 206, 255);
                if (phase == 0 && (x is > 4 and < 17 && y is > 35 and < 39 || x is > 7 and < 14 && y is > 38 and < 41)) c = Color.white;
                if ((x - 12) * (x - 12) + (y + 8) * (y + 8) < 441) c = hill; if ((x - 42) * (x - 42) + (y + 12) * (y + 12) < 576) c = near; p.Dot(x0 + x, y0 + y, c);
            }
            if (phase == 2) foreach (var (x, y) in new[] { (6, 40), (14, 30), (20, 43), (30, 26), (44, 24), (10, 22) }) p.Fill(x0 + x, y0 + y, x0 + x + 1, y0 + y + 1, new Color32(255, 250, 226, 255));
            p.Box(middle - 2, low + 6, middle + 1, low + 53, Wood, Ink); p.Box(left + 4, PaneY - 1, left + 53, PaneY + 2, Wood, Ink); p.Box(left, low, left + 57, low + 5, WoodLight, Ink);
        }

        // ------------------------------------------------------------ in the room

        /// <summary>The table as it stands in the room, with what is on it in small.</summary>
        public static Sprite Small => Room(false);
        public static Sprite Room(bool two, int style = 0) => DecorArt.Paint("glass_room_table" + two + style, two ? 260 : 136, 34, p =>
        {
            var grain = LookArt.Wood(style); Color32 Wood = grain.Wood, WoodLight = grain.Light, WoodDark = grain.Dark; int w = p.W; foreach (int x in two ? new[] { 6, 126, 246 } : new[] { 6, 122 }) { p.Box(x, 0, x + 7, 22, WoodDark, Ink); p.Fill(x + 2, 1, x + 2, 20, Wood); }
            p.Box(12, 12, w - 13, 20, WoodDark, Ink); for (int x = 20; x < w - 20; x += 24) { p.Box(x, 13, x + 18, 19, Wood, Ink); p.Fill(x + 8, 15, x + 10, 16, Copper); }
            p.Box(0, 20, w - 1, 33, WoodLight, Ink); p.Fill(1, 21, w - 2, 23, Wood); p.Fill(1, 32, w - 2, 32, grain.Edge); for (int i = 0; i < w / 10; i++) p.Fill(6 + i * 37 % (w - 18), 25 + i % 6, 12 + i * 37 % (w - 18), 25 + i % 6, grain.Line); if (two) p.Fill(129, 21, 129, 32, WoodDark);
        }, LabFixtures.PixelsPerUnit);
        public static Sprite Mini(Piece piece) => DecorArt.Paint("glass_mini_" + piece, 18, 34, p =>
        {
            Color32 blue = new Color32(128, 198, 222, 255); if (MiniMetal(p, piece)) return;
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
