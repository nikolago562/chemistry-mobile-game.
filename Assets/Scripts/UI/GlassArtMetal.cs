using UnityEngine;
using Hung = ChemistryGame.GlassTable.Metal;
using Piece = ChemistryGame.GlassTable.Piece;

namespace ChemistryGame
{
    /// <summary>Phase 9.4's pictures: the holder and its strips, the battery, the lamp, and what is made with them.</summary>
    public static partial class GlassArt
    {
        private static readonly Color32 Zinc = new Color32(176, 188, 202, 255), ZincLight = new Color32(224, 232, 240, 255), ZincDark = new Color32(120, 132, 152, 255), Red = new Color32(214, 78, 66, 255), Blue = new Color32(74, 122, 196, 255), Rust = new Color32(156, 98, 66, 255), Glint = new Color32(255, 222, 176, 255);
        /// <summary>Where a wire is fixed on a piece, in its pixels from the middle and from the table.</summary>
        public static Vector2 Terminal(Piece piece) => piece switch { Piece.Clips => new Vector2(7, 48), Piece.Battery => new Vector2(11, 32), _ => new Vector2(11, 8) };

        private static void Electric(Px p, Piece piece)
        {
            void Sign(int x, int y, bool plus, Color32 c) { p.Fill(x - 1, y, x + 2, y, c); p.Fill(x - 1, y + 1, x + 2, y + 1, c); if (plus) { p.Fill(x, y - 1, x + 1, y + 2, c); } }
            switch (piece)
            {
                case Piece.Clips:
                    foreach (int x in new[] { 0, 40 }) { p.Box(x, 0, x + 3, 42, WoodDark, Ink); p.Fill(x + 1, 1, x + 1, 40, Wood); } p.Box(0, 39, 43, 46, WoodLight, Ink); p.Fill(1, 45, 42, 45, new Color32(248, 204, 144, 255)); p.Fill(1, 40, 42, 40, Wood);
                    foreach (int x in new[] { 15, 29 }) { p.Box(x - 3, 36, x + 2, 42, Copper, Ink); p.Fill(x - 2, 40, x + 1, 41, Pale); p.Box(x - 2, 46, x + 1, 50, x < 20 ? Blue : Red, Ink); }
                    Sign(6, 42, false, Blue); Sign(36, 42, true, Red); break;
                case Piece.Battery:
                    p.Box(0, 0, 39, 25, Wood, Ink); p.Fill(1, 22, 38, 24, WoodLight); p.Fill(1, 1, 38, 2, WoodDark); p.Box(5, 5, 34, 19, Cream, Ink);
                    for (int y = 0; y < 5; y++) { p.Fill(19 + y / 2, 13 + y, 21 + y / 2, 13 + y, new Color32(244, 178, 52, 255)); p.Fill(18 + y / 2, 7 + y, 19 + y / 2, 7 + y, new Color32(244, 178, 52, 255)); } p.Fill(17, 12, 23, 12, new Color32(244, 178, 52, 255)); p.Fill(17, 13, 20, 13, new Color32(244, 178, 52, 255)); p.Fill(20, 11, 22, 11, new Color32(244, 178, 52, 255));
                    // Its minus is on the right: so its electrons reach the minus clip of a holder on either side.
                    Sign(9, 11, true, Red); Sign(29, 11, false, Blue); p.Box(6, 25, 11, 31, Copper, Ink); p.Fill(7, 26, 7, 30, Pale); p.Box(28, 25, 33, 31, Zinc, Ink); p.Fill(29, 26, 29, 30, ZincLight); break;
                case Piece.Lamp:
                    p.Box(2, 0, 27, 8, Wood, Ink); p.Fill(3, 6, 26, 7, WoodLight); p.Box(0, 5, 4, 10, Blue, Ink); p.Box(25, 5, 29, 10, Red, Ink); p.Box(10, 8, 19, 16, Copper, Ink); p.Fill(11, 10, 18, 10, Dark); p.Fill(11, 13, 18, 13, Dark); p.Fill(11, 14, 12, 15, Pale);
                    p.Disc(14.5f, 27, 11.4f, Ink); p.Box(10, 15, 19, 19, Wall, Ink); p.Disc(14.5f, 27, 10.2f, Dim); p.Disc(14.5f, 27, 9.2f, new Color32(214, 232, 226, 255)); p.Fill(11, 16, 18, 19, new Color32(214, 232, 226, 255));
                    p.Fill(12, 17, 12, 25, Iron); p.Fill(17, 17, 17, 25, Iron); foreach (var (x, y) in new[] { (12, 26), (13, 28), (14, 26), (15, 28), (16, 26), (17, 26), (13, 27), (14, 27), (15, 27), (16, 27) }) p.Dot(x, y, Dark); p.Fill(8, 29, 8, 32, Shine); p.Fill(9, 33, 10, 33, Shine); break;
            }
        }
        /// <summary>The burning bulb, laid over the dark one.</summary>
        public static Sprite Bulb => DecorArt.Paint("glass_bulb", 30, 40, p =>
        {
            p.Disc(14.5f, 27, 9.8f, new Color32(255, 206, 92, 255)); p.Fill(11, 16, 18, 19, new Color32(255, 206, 92, 255)); p.Disc(14.5f, 27, 7.4f, new Color32(255, 232, 142, 255)); p.Disc(14.5f, 27, 4, new Color32(255, 252, 226, 255)); p.Fill(12, 25, 17, 28, Color.white);
        }, 16, new Vector2(0.5f, 0.5f));

        private static void Bar(Px p, Color32 body, Color32 light, Color32 dark) { p.Box(1, 0, 7, 33, body, Ink); p.Fill(2, 1, 2, 32, light); p.Fill(6, 1, 6, 32, dark); }
        private static void KeyOf(Px p, int x, int y, Color32 body, Color32 light)
        {
            p.Disc(x + 4, y + 28, 4.6f, Ink); p.Disc(x + 4, y + 28, 3.5f, body); p.Disc(x + 4, y + 28, 1.4f, Ink); p.Box(x + 3, y, x + 6, y + 24, body, Ink); p.Fill(x + 4, y + 1, x + 4, y + 23, light); foreach (int d in new[] { 2, 7 }) { p.Box(x, y + d, x + 3, y + d + 3, body, Ink); p.Fill(x + 1, y + d + 1, x + 3, y + d + 2, body); } p.Dot(x + 2, y + 30, light);
        }
        /// <summary>What hangs in a clip; nothing means the carbon rod.</summary>
        public static Sprite Strip(Hung metal) => DecorArt.Paint("glass_strip_" + metal, 9, 34, p =>
        {
            switch (metal)
            {
                case Hung.Zinc: Bar(p, Zinc, ZincLight, ZincDark); break; case Hung.Copper: Bar(p, Copper, Pale, Dark); break;
                case Hung.Key: KeyOf(p, 0, 0, Rust, new Color32(196, 138, 98, 255)); p.Dot(4, 9, Dark); p.Dot(5, 16, Dark); p.Dot(2, 26, Dark); break;
                default: p.Box(3, 4, 6, 33, new Color32(74, 70, 80, 255), Ink); p.Fill(4, 5, 4, 32, new Color32(118, 114, 126, 255)); break;
            }
        }, 16, new Vector2(0.5f, 0.5f));
        /// <summary>Copper that has grown there: a mossy crust on zinc, a smooth skin on the key.</summary>
        public static Sprite Crust(bool key) => DecorArt.Paint("glass_crust_" + key, 13, 34, p =>
        {
            if (key) { KeyOf(p, 2, 0, new Color32(226, 130, 74, 255), Glint); return; }
            for (int y = 1; y < 27; y++) { int left = 2 - (y * 7 % 5 > 2 ? 1 : 0) - (y * 3 % 7 > 4 ? 1 : 0), right = 10 + (y * 5 % 6 > 3 ? 1 : 0) + (y * 11 % 7 > 4 ? 1 : 0); for (int x = left; x <= right; x++) p.Dot(x, y, x == left || x == right ? Dark : (x * 3 + y * 5) % 7 < 2 ? Pale : (x + y * 2) % 5 == 0 ? Dark : new Color32(212, 116, 66, 255)); }
        }, 16, new Vector2(0.5f, 0.5f));

        private static bool WareMetal(Px p, GlassTable.Recipe recipe)
        {
            switch (recipe)
            {
                case GlassTable.Recipe.Metal: foreach (var (x, y, w, h) in new[] { (0, 0, 9, 6), (8, 0, 9, 7), (4, 6, 9, 7) }) { p.Box(x, y, x + w, y + h, new Color32(216, 122, 70, 255), Ink); p.Fill(x + 1, y + h - 1, x + w - 2, y + h - 1, Glint); p.Fill(x + 2, y + 2, x + 3, y + 2, Dark); } return true;
                case GlassTable.Recipe.Cell: p.Box(2, 0, 15, 11, Wall, Ink); p.Fill(3, 1, 14, 7, Water); p.Box(4, 2, 7, 16, Zinc, Ink); p.Box(10, 2, 13, 16, Copper, Ink); p.Fill(5, 14, 6, 15, ZincLight); p.Fill(11, 14, 12, 15, Pale); return true;
                case GlassTable.Recipe.Key: p.Disc(4, 12.5f, 4.6f, Ink); p.Disc(4, 12.5f, 3.6f, new Color32(226, 130, 74, 255)); p.Disc(4, 12.5f, 1.5f, Ink); for (int k = 0; k < 11; k++) { p.Fill(6 + k, 10 - k, 9 + k, 10 - k, Ink); p.Fill(7 + k, 10 - k, 8 + k, 10 - k, k % 3 == 0 ? Glint : new Color32(226, 130, 74, 255)); } p.Box(9, 1, 12, 4, new Color32(226, 130, 74, 255), Ink); return true;
                case GlassTable.Recipe.Hydrogen: p.Box(3, 0, 14, 13, Wall, Ink); p.Fill(4, 1, 13, 11, new Color32(206, 228, 250, 255)); p.Box(5, 13, 12, 16, Copper, Ink); p.Fill(5, 2, 5, 10, Color.white); p.Disc(7.5f, 8, 1.6f, Color.white); p.Disc(10, 9.5f, 1.6f, Color.white); return true;
                default: return false;
            }
        }
        private static bool BottleMetal(Px p, GlassTable.Stuff stuff)
        {
            void At(Hung metal, int x) { var art = Strip(metal).texture.GetPixels32(); for (int i = 0; i < 9; i++) for (int j = 0; j < 34; j++) if (art[j * 9 + i].a > 0) p.Dot(x + i, j, art[j * 9 + i]); }
            switch (stuff)
            {
                case GlassTable.Stuff.Zinc: At(Hung.Zinc, 3); At(Hung.Zinc, 11); return true; case GlassTable.Stuff.Plate: At(Hung.Copper, 3); At(Hung.Copper, 11); return true; case GlassTable.Stuff.Key: At(Hung.Key, 7); return true;
                case GlassTable.Stuff.Gem: p.Box(1, 0, 22, 8, new Color32(150, 186, 176, 255), Ink); Crystals(p, 8); return true; default: return false;
            }
        }
        private static bool MiniMetal(Px p, Piece piece)
        {
            switch (piece)
            {
                case Piece.Clips: p.Box(0, 0, 1, 15, WoodDark, Ink); p.Box(16, 0, 17, 15, WoodDark, Ink); p.Box(0, 14, 17, 17, WoodLight, Ink); p.Fill(6, 4, 7, 14, Zinc); p.Fill(10, 4, 11, 14, Copper); return true;
                case Piece.Battery: p.Box(1, 0, 16, 10, Wood, Ink); p.Box(4, 3, 13, 7, Cream, Ink); p.Fill(4, 11, 5, 13, Zinc); p.Fill(12, 11, 13, 13, Copper); return true;
                case Piece.Lamp: p.Box(3, 0, 14, 3, Wood, Ink); p.Box(7, 3, 10, 6, Copper, Ink); p.Disc(8.5f, 11, 5.2f, Ink); p.Disc(8.5f, 11, 4, Wall); p.Dot(7, 13, Color.white); return true; default: return false;
            }
        }
    }
}
