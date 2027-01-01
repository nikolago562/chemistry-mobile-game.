using UnityEngine;
using Upgrade = ChemistryGame.GlassLab.Upgrade;

namespace ChemistryGame
{
    /// <summary>Phase 9.8's pictures: soap, bubbles, a bath bomb and coloured chalk, what they are made of, and the three helpers.</summary>
    public static partial class GlassArt
    {
        private static Color32 Tone(byte r, byte g, byte b) => new Color32(r, g, b, 255);
        private static readonly Color32 Oil = Tone(226, 186, 62), OilLight = Tone(250, 226, 130), Suds = Tone(250, 226, 176), SudsDark = Tone(214, 178, 120);

        private static bool WareHome(Px p, GlassTable.Recipe recipe)
        {
            switch (recipe)
            {
                case GlassTable.Recipe.Soap:
                    p.Box(0, 1, 17, 12, Suds, Ink); p.Fill(1, 1, 16, 3, SudsDark); p.Fill(2, 10, 15, 11, Tone(255, 246, 220)); p.Box(4, 5, 13, 8, SudsDark, SudsDark); p.Fill(5, 6, 12, 7, Suds); foreach (var (x, y, r) in new[] { (3, 14, 2.4f), (13, 15, 2f) }) { p.Disc(x, y, r, Tone(110, 168, 200)); p.Disc(x, y, r - 1, Color.white); } return true;
                case GlassTable.Recipe.Bubbles:
                    p.Box(1, 0, 10, 9, Wall, Ink); p.Fill(2, 1, 9, 6, Water); p.Fill(3, 2, 3, 8, Color.white); foreach (var (x, y, r) in new[] { (12.5f, 12.5f, 4.6f), (5f, 14, 2.9f), (14f, 4, 2.4f) }) { p.Disc(x, y, r, Tone(92, 132, 190)); p.Disc(x, y, r - 1, Tone(206, 236, 250)); p.Fill((int)(x - r / 2), (int)(y + r / 3), (int)(x - r / 2), (int)(y + r / 2), Color.white); p.Dot((int)(x + r / 2), (int)(y - r / 3), Tone(250, 180, 210)); } return true;
                case GlassTable.Recipe.Bomb:
                    p.Disc(8.5f, 8, 8.4f, Ink); p.Disc(8.5f, 8, 7.3f, Tone(226, 150, 176)); p.Disc(8, 9, 6.2f, Tone(246, 180, 200)); foreach (var (x, y) in new[] { (5, 5), (11, 6), (8, 10), (12, 11), (6, 12), (9, 3) }) p.Fill(x, y, x + 1, y, Color.white); p.Fill(4, 9, 4, 11, Tone(255, 224, 234)); p.Dot(15, 15, Azure); p.Dot(16, 16, Azure); return true;
                case GlassTable.Recipe.Stick:
                    for (int k = 0; k < 13; k++) { p.Fill(k, k + 1, k + 5, k + 1, Ink); p.Fill(k + 1, k + 1, k + 4, k + 1, Tone(168, 118, 212)); p.Dot(k + 1, k + 1, Tone(212, 176, 240)); p.Dot(k + 4, k + 1, Violet); } p.Fill(0, 0, 5, 0, Ink); p.Fill(13, 14, 18, 14, Ink); p.Fill(13, 13, 16, 13, Tone(212, 176, 240)); foreach (var (x, y) in new[] { (10, 2), (13, 3), (15, 1), (12, 0) }) p.Dot(x, y, Violet); return true;
                default: return false;
            }
        }
        private static bool BottleHome(Px p, GlassTable.Stuff stuff)
        {
            void Warn() { for (int y = 0; y < 8; y++) { int h = 4 - y / 2; p.Fill(12 - h, 7 + y, 13 + h, 7 + y, y == 0 || h < 1 ? Ink : Tone(250, 196, 70)); p.Dot(12 - h, 7 + y, Ink); p.Dot(13 + h, 7 + y, Ink); } p.Fill(12, 10, 13, 12, Ink); p.Fill(12, 8, 13, 8, Ink); }
            void Bag(Color32 body, Color32 band) { p.Box(2, 0, 21, 27, body, Ink); p.Fill(3, 18, 20, 23, band); p.Box(4, 27, 19, 31, body, Ink); p.Fill(4, 2, 4, 25, Color.white); p.Fill(7, 29, 16, 29, band); }
            switch (stuff)
            {
                case GlassTable.Stuff.Oil: p.Box(5, 0, 18, 20, Oil, Ink); p.Fill(6, 17, 17, 19, Wall); for (int y = 20; y < 26; y++) { int h = 6 - (y - 20); p.Fill(11 - h, y, 12 + h, y, Ink); p.Fill(12 - h, y, 11 + h, y, Wall); } p.Box(9, 25, 14, 31, Wood, Ink); p.Fill(7, 3, 7, 16, OilLight); p.Disc(12, 8, 3.6f, Tone(70, 104, 54)); p.Disc(12, 8, 2.6f, Tone(122, 160, 78)); p.Dot(11, 9, Tone(206, 226, 150)); p.Fill(14, 11, 16, 12, Tone(70, 104, 54)); return true;
                case GlassTable.Stuff.Lye: p.Box(3, 0, 20, 23, Tone(222, 232, 240), Ink); p.Fill(4, 18, 19, 22, Color.white); p.Box(8, 23, 15, 28, Tone(222, 232, 240), Ink); p.Box(7, 28, 16, 33, Red, Ink); p.Fill(8, 31, 15, 31, Tone(246, 140, 126)); p.Fill(5, 2, 5, 20, Color.white); Warn(); return true;
                case GlassTable.Stuff.Citric: Bag(Tone(252, 244, 214), Tone(246, 208, 76)); p.Disc(11.5f, 9, 6, Tone(196, 148, 34)); p.Disc(11.5f, 9, 5, Tone(252, 224, 104)); p.Disc(11.5f, 9, 3.8f, Tone(255, 246, 190)); p.Fill(11, 5, 12, 13, Tone(252, 224, 104)); p.Fill(8, 9, 15, 9, Tone(252, 224, 104)); return true;
                case GlassTable.Stuff.Plaster: Bag(Tone(232, 226, 214), Tone(150, 138, 128)); p.Box(8, 5, 15, 7, Wood, Ink); for (int k = 0; k < 6; k++) p.Fill(9 + k / 2, 8 + k, 14 - k / 2, 8 + k, IronLight); p.Fill(3, 1, 20, 1, Tone(206, 198, 186)); return true;
                case GlassTable.Stuff.Soap: p.Box(1, 0, 22, 7, Tone(150, 186, 176), Ink); p.Box(3, 7, 20, 20, Suds, Ink); p.Fill(4, 8, 19, 10, SudsDark); p.Fill(5, 17, 18, 18, Tone(255, 246, 220)); p.Fill(8, 12, 15, 14, SudsDark); foreach (var (x, y) in new[] { (4, 23), (9, 25), (15, 23), (19, 26) }) { p.Fill(x - 1, y - 1, x + 2, y + 2, Ink); p.Fill(x, y, x + 1, y + 1, Suds); } return true;
                default: return false;
            }
        }
        private static bool BitHome(Px p, int kind)
        {
            if (kind == 17) { p.Disc(2.8f, 4.5f, 2.7f, Tone(226, 82, 72)); p.Disc(2.8f, 4.5f, 1.2f, Color.white); for (int x = 6; x < 14; x++) p.Fill(x, 4 + (x / 2 % 2), x, 5 + (x / 2 % 2), Tone(210, 160, 52)); return true; } // soap: a head that likes water and a tail that likes oil
            if (kind == 18) { for (int k = 0; k < 3; k++) for (int x = 3; x < 14; x++) p.Dot(x, 1 + k * 4 - (x / 2 % 2) * (k == 0 ? 0 : 1), Tone(200, 148, 40)); p.Fill(1, 0, 3, 9, Tone(96, 96, 108)); return true; } // oil: three tails on one back
            if (kind == 19) { p.Disc(5, 4.5f, 3.4f, Tone(226, 82, 72)); p.Disc(10, 5.5f, 2.2f, Tone(248, 246, 240)); p.Fill(4, 4, 6, 4, Color.white); return true; } // OH−
            return false;
        }

        // ------------------------------------------------------------ helpers

        /// <summary>A desk fan; two frames make it turn.</summary>
        public static Sprite Fan(int frame) => DecorArt.Paint("glass_fan_" + frame, 26, 34, p =>
        {
            Color32 mint = Tone(122, 178, 160), pale = Tone(186, 222, 206); p.Box(6, 0, 19, 4, mint, Ink); p.Fill(7, 3, 18, 3, pale); p.Box(11, 4, 14, 11, mint, Ink); p.Disc(12.5f, 21, 12.4f, Ink); p.Disc(12.5f, 21, 11.2f, mint); p.Disc(12.5f, 21, 9.8f, Tone(244, 236, 214));
            for (int k = 0; k < 4; k++) { float a = k * Mathf.PI / 2 + frame * Mathf.PI / 4; for (int r = 2; r < 9; r++) p.Disc(12.5f + Mathf.Cos(a) * r, 21 + Mathf.Sin(a) * r, r > 4 ? 2.1f : 1.3f, Copper); } p.Disc(12.5f, 21, 2.6f, Ink); p.Disc(12.5f, 21, 1.6f, Pale);
        }, 16, new Vector2(0.5f, 0));
        /// <summary>The stirrer's small box with a dial, and a magnet lying on it.</summary>
        public static Sprite Stirrer(bool on) => DecorArt.Paint("glass_stirrer_" + on, 26, 15, p =>
        {
            p.Box(0, 0, 25, 9, Tone(96, 112, 140), Ink); p.Fill(1, 7, 24, 8, Tone(150, 166, 192)); p.Disc(6, 4, 2.6f, Cream); p.Dot(6, 5, Ink); p.Dot(6, 6, Ink); p.Fill(18, 3, 20, 5, on ? Tone(140, 226, 120) : Tone(70, 78, 96)); p.Box(6, 10, 18, 14, Color.white, Ink); p.Fill(7, 11, 9, 13, Red);
        }, 16, new Vector2(0.5f, 0));
        /// <summary>A scoop with lines on it, hung on the wall.</summary>
        public static Sprite Scoop => DecorArt.Paint("glass_scoop", 13, 30, p =>
        {
            p.Disc(6, 27, 2.6f, Ink); p.Disc(6, 27, 1.1f, Color.clear); p.Box(4, 11, 8, 25, Copper, Ink); p.Fill(5, 12, 5, 24, Pale); p.Box(0, 0, 12, 11, IronLight, Ink); p.Fill(1, 9, 11, 10, Color.white); for (int y = 2; y < 9; y += 2) p.Fill(7, y, 10, y, Ink);
        }, 16, new Vector2(0.5f, 0));
        /// <summary>The magnet in the water, seen from the side as it turns.</summary>
        public static Sprite Magnet => DecorArt.Paint("glass_magnet", 10, 4, p => { p.Box(0, 0, 9, 3, Color.white, Ink); p.Fill(1, 1, 3, 2, Red); }, 16, new Vector2(0.5f, 0.5f));
        private static Sprite HelperArt(Upgrade what) => what switch { Upgrade.Fan => Fan(0), Upgrade.Stir => Stirrer(true), _ => Scoop };
    }
}
