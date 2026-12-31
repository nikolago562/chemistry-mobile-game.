using UnityEngine;
using Atom = ChemistryGame.AtomBoard.Atom;

namespace ChemistryGame
{
    /// <summary>Everything of Phase 9.5 that is painted: the school's furniture and the parts of its two benches.</summary>
    public static class SchoolArt
    {
        private const float Unit = LabFixtures.PixelsPerUnit;
        private static Color32 C(byte r, byte g, byte b, byte a = 255) => new Color32(r, g, b, a);
        private static readonly Color32 Ink = RoomArt.Ink, Wood = C(166, 106, 66), WoodLight = C(222, 164, 104), WoodDeep = C(112, 68, 46), Brass = C(232, 186, 96), BrassLight = C(255, 226, 150), BrassDark = C(176, 124, 56), Cream = C(250, 238, 210), Glass = C(206, 232, 236), Chalk = C(52, 88, 76);
        private static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

        // ------------------------------------------------------------ atoms

        public static Color32 Colour(Atom kind) => kind switch { Atom.H => C(246, 242, 232), Atom.O => C(228, 88, 76), Atom.C => C(92, 92, 110), Atom.N => C(92, 134, 222), _ => C(110, 190, 106) };
        public static Color32 Letter(Atom kind) => kind == Atom.H ? C(74, 58, 66) : C(255, 252, 242);
        /// <summary>A round thing with a face: a wooden ball of a model.</summary>
        public static Sprite Ball(Atom kind) => DecorArt.Paint("school_atom_" + kind, 32, 32, p =>
        {
            Color32 c = Colour(kind), dark = Color32.Lerp(c, C(60, 34, 60), 0.32f), light = Color32.Lerp(c, Color.white, 0.55f);
            p.Disc(15.5f, 15.5f, 15.6f, Ink); p.Disc(15.5f, 15.5f, 14.2f, dark); p.Disc(15, 16.6f, 12.8f, c); p.Disc(10.5f, 21.5f, 3.6f, light); p.Fill(9, 22, 11, 23, Color.white);
        }, 16, Middle);
        public static Sprite Hand(Atom kind) => DecorArt.Paint("school_hand_" + kind, 12, 12, p => { var c = Color32.Lerp(Colour(kind), C(255, 220, 180), 0.35f); p.Disc(5.5f, 5.5f, 5.6f, Ink); p.Disc(5.5f, 5.5f, 4.3f, c); p.Disc(4.4f, 6.8f, 1.5f, Color.white); }, 16, Middle);
        private static void Model(Px p, int x, int y, float size, Color32 c) { p.Disc(x, y, size + 1.2f, Ink); p.Disc(x, y, size, c); p.Disc(x - size * 0.35f, y + size * 0.35f, size * 0.3f, Color.white); }
        private static void Stick(Px p, int x0, int y0, int x1, int y1) { int n = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)); for (int i = 0; i <= n; i++) { int x = Mathf.RoundToInt(Mathf.Lerp(x0, x1, i / (float)n)), y = Mathf.RoundToInt(Mathf.Lerp(y0, y1, i / (float)n)); p.Fill(x - 1, y - 1, x + 1, y + 1, Ink); p.Dot(x, y, BrassLight); } }

        private static void Table(Px p, int w, int high)
        {
            foreach (int x in new[] { 3, w - 10 }) { p.Box(x, 0, x + 6, high, Wood, Ink); p.Fill(x + 1, 1, x + 1, high - 1, WoodLight); }
            p.Box(9, high - 9, w - 10, high - 2, WoodDeep, Ink); p.Box(0, high - 2, w - 1, high + 11, WoodLight, Ink); p.Fill(1, high - 1, w - 2, high + 1, Wood); p.Fill(1, high + 10, w - 2, high + 10, C(250, 206, 146)); for (int x = 12; x < w - 8; x += 22) p.Fill(x, high + 5, x + 12, high + 5, C(204, 146, 90));
        }
        /// <summary>The atom table: a big model of water, one of methane, and boxes of wooden atoms.</summary>
        public static Sprite AtomTable => DecorArt.Paint("school_atom_table", 96, 66, p =>
        {
            Table(p, 96, 14); foreach (var (x, k) in new[] { (5, Atom.H), (23, Atom.O), (41, Atom.C) }) { p.Box(x, 18, x + 15, 27, Wood, Ink); p.Fill(x + 1, 25, x + 14, 26, WoodDeep); foreach (int dx in new[] { 3, 8, 12 }) { p.Disc(x + dx, 27, 2.8f, Ink); p.Disc(x + dx, 27, 2, Colour(k)); } p.Fill(x + 4, 20, x + 11, 22, Cream); }
            p.Box(66, 20, 87, 23, WoodDeep, Ink); Stick(p, 76, 24, 76, 36); Stick(p, 76, 44, 64, 54); Stick(p, 76, 44, 88, 54); Model(p, 76, 42, 8, Colour(Atom.O)); Model(p, 63, 55, 5, Colour(Atom.H)); Model(p, 89, 55, 5, Colour(Atom.H));
            Stick(p, 30, 42, 20, 50); Stick(p, 30, 42, 41, 50); Stick(p, 30, 42, 30, 32); Stick(p, 30, 42, 31, 56); Model(p, 30, 43, 5, Colour(Atom.C)); foreach (var (x, y) in new[] { (19, 51), (42, 51), (30, 32), (31, 57) }) Model(p, x, y, 3, Colour(Atom.H));
        }, Unit);
        /// <summary>The instrument too big to buy: a burner, a brass tube with a prism in it and a screen with coloured lines.</summary>
        public static Sprite FlameTable => DecorArt.Paint("school_flame_table", 104, 70, p =>
        {
            Table(p, 104, 14); p.Box(8, 19, 24, 23, BrassDark, Ink); p.Box(13, 23, 19, 34, Brass, Ink); p.Fill(14, 24, 14, 33, BrassLight);
            p.Box(34, 20, 58, 23, WoodDeep, Ink); p.Box(43, 23, 49, 36, BrassDark, Ink); p.Box(28, 35, 62, 46, Brass, Ink); p.Fill(29, 43, 61, 44, BrassLight); p.Fill(29, 36, 61, 37, BrassDark); p.Box(25, 33, 30, 48, BrassDark, Ink); p.Box(40, 46, 52, 58, Glass, Ink); for (int k = 0; k < 6; k++) p.Fill(41 + k, 47 + k, 51 - k, 47 + k, k % 2 == 0 ? C(170, 206, 232) : Color.white);
            p.Box(68, 19, 100, 23, WoodDeep, Ink); p.Box(66, 23, 101, 61, Wood, Ink); p.Box(69, 27, 98, 58, C(34, 34, 52), Ink); foreach (var (x, c) in new[] { (72, C(150, 90, 230)), (77, C(80, 120, 240)), (82, C(90, 210, 120)), (87, C(255, 214, 80)), (91, C(255, 150, 60)), (95, C(236, 70, 70)) }) p.Fill(x, 30, x + 1, 55, c);
        }, Unit);
        /// <summary>A living flame over the burner, in the colour of what is in it.</summary>
        public static Sprite Flame(int frame) => DecorArt.Paint("school_flame_" + frame, 30, 52, p =>
        {
            for (int y = 0; y < 52; y++)
            {
                float t = y / 51f, half = 12.5f * Mathf.Sqrt(Mathf.Max(0, 1 - t)) * (0.6f + 0.7f * Mathf.Min(1, t * 3)), lean = Mathf.Sin(t * 4 + frame * 2.1f) * t * 4;
                for (int x = 0; x < 30; x++) { float d = Mathf.Abs(x - 14.5f - lean); if (d > half) continue; float a = d < half * 0.4f && t < 0.6f ? 1 : d < half * 0.74f ? 0.86f : 0.66f; p.Dot(x, y, new Color(a, a, a, d > half * 0.8f ? 0.8f : 1)); }
            }
        }, 16, new Vector2(0.5f, 0));
        public static Sprite Burner => DecorArt.Paint("school_burner", 40, 44, p =>
        {
            p.Box(2, 0, 37, 7, BrassDark, Ink); p.Fill(3, 5, 36, 6, Brass); p.Box(13, 7, 26, 43, Brass, Ink); p.Fill(14, 8, 16, 42, BrassLight); p.Fill(23, 8, 25, 42, BrassDark); p.Box(11, 14, 28, 21, BrassDark, Ink); p.Disc(19.5f, 17.5f, 2.6f, Ink); p.Box(11, 38, 28, 43, Brass, Ink); p.Box(28, 9, 39, 12, C(196, 92, 74), Ink);
        }, 16, new Vector2(0.5f, 0));
        /// <summary>A little open jar of salt; -1 is today's unknown one.</summary>
        public static Sprite Jar(int salt) => DecorArt.Paint("school_jar_" + salt, 26, 34, p =>
        {
            Color32 heap = salt switch { 2 => C(74, 138, 226), 3 => C(250, 246, 238), 4 => C(250, 238, 240), 5 => C(246, 240, 226), 6 => C(238, 236, 250), -1 => C(222, 212, 230), _ => C(252, 252, 250) };
            p.Box(2, 0, 23, 26, Glass, Ink); p.Fill(3, 1, 22, 15, heap); for (int k = 0; k < 4; k++) p.Fill(6 + k * 2, 16 + k, 19 - k * 2, 16 + k, heap); p.Fill(3, 1, 22, 2, Color32.Lerp(heap, C(120, 110, 140), 0.3f)); p.Box(1, 26, 24, 30, Brass, Ink); p.Fill(2, 29, 23, 29, BrassLight); p.Fill(4, 4, 4, 23, Color.white);
            if (salt < 0) { p.Box(7, 4, 18, 17, C(142, 104, 178), Ink); p.Fill(11, 13, 14, 14, Color.white); p.Fill(14, 11, 15, 13, Color.white); p.Fill(12, 9, 13, 11, Color.white); p.Fill(12, 6, 13, 7, Color.white); }
        }, 16, new Vector2(0.5f, 0));
        public static Sprite Wash => DecorArt.Paint("school_wash", 34, 36, p =>
        {
            p.Box(2, 0, 31, 33, Glass, Ink); p.Fill(3, 1, 30, 21, C(128, 198, 222)); p.Fill(3, 20, 30, 21, C(206, 238, 246)); p.Fill(5, 3, 5, 30, Color.white); p.Box(0, 32, 33, 35, Glass, Ink); foreach (var (x, y) in new[] { (12, 8), (20, 13), (25, 6) }) { p.Disc(x, y, 1.8f, C(226, 246, 250)); }
        }, 16, new Vector2(0.5f, 0));
        /// <summary>The wire loop, held by its wooden handle; the ring is at the bottom.</summary>
        /// <summary>A glass prism on a small brass foot.</summary>
        public static Sprite Prism => DecorArt.Paint("school_prism", 38, 33, p =>
        {
            for (int y = 5; y < 32; y++) { int half = (32 - y) * 17 / 27; for (int x = 19 - half; x <= 19 + half; x++) p.Dot(x, y, y == 5 || x <= 19 - half + 1 || x >= 19 + half - 1 ? new Color32(48, 36, 50, 255) : x < 19 - half + 5 ? new Color32(236, 250, 255, 255) : (x + y) % 9 == 0 ? new Color32(200, 232, 242, 255) : new Color32(158, 206, 226, 255)); }
            for (int y = 0; y < 5; y++) for (int x = 5; x < 33; x++) p.Dot(x, y, y == 0 || x == 5 || x == 32 ? new Color32(48, 36, 50, 255) : y == 3 ? new Color32(240, 190, 96, 255) : new Color32(176, 124, 58, 255));
        });
        public static Sprite Loop => DecorArt.Paint("school_loop", 14, 60, p =>
        {
            p.Disc(6.5f, 5.5f, 5.4f, Ink); p.Disc(6.5f, 5.5f, 4.2f, C(206, 214, 222)); p.Disc(6.5f, 5.5f, 2.6f, Color.clear); p.Fill(6, 10, 7, 34, C(170, 180, 190)); p.Fill(8, 10, 8, 34, Ink); p.Fill(5, 10, 5, 34, Ink); p.Box(3, 33, 10, 59, C(196, 92, 74), Ink); p.Fill(4, 34, 4, 58, C(240, 150, 126)); p.Box(3, 33, 10, 36, Brass, Ink);
        }, 16, new Vector2(0.5f, 0.1f));

        // ------------------------------------------------------------ rooms

        /// <summary>The teacher's task board: a green board in a wooden frame with three cards.</summary>
        public static Sprite TaskBoard(int ready) => DecorArt.Paint("school_tasks_" + ready, 92, 52, p =>
        {
            p.Box(0, 2, 91, 51, Wood, Ink); p.Fill(1, 49, 90, 50, WoodLight); p.Box(4, 7, 87, 47, Chalk, WoodDeep); p.Box(2, 0, 89, 5, WoodLight, Ink); p.Fill(16, 6, 22, 7, Color.white); p.Fill(60, 6, 64, 7, C(250, 206, 120));
            for (int k = 0; k < 3; k++)
            {
                int x = 9 + k * 26; bool on = (ready & 1 << k) != 0; p.Box(x, 13, x + 21, 42, on ? C(255, 214, 104) : Cream, Ink); p.Disc(x + 10.5f, 42, 2, C(214, 78, 66)); p.Fill(x + 3, 18, x + 18, 18, C(170, 146, 120)); p.Fill(x + 3, 15, x + 14, 15, C(170, 146, 120));
                if (k == 0) { Stick(p, x + 7, 30, x + 14, 30); Model(p, x + 6, 30, 4, Colour(Atom.O)); Model(p, x + 15, 30, 3, Colour(Atom.H)); } else if (k == 1) { p.Disc(x + 10.5f, 28, 5, C(255, 150, 60)); p.Disc(x + 10.5f, 31, 3.4f, C(255, 150, 60)); p.Fill(x + 10, 33, x + 11, 37, C(255, 150, 60)); p.Disc(x + 10.5f, 27, 2.6f, C(255, 232, 142)); } else { p.Box(x + 5, 23, x + 16, 33, WoodLight, Ink); p.Fill(x + 10, 24, x + 11, 32, C(196, 92, 74)); p.Fill(x + 6, 28, x + 15, 28, C(196, 92, 74)); }
            }
        }, Unit);
        /// <summary>A glass showcase with three lit places.</summary>
        public static Sprite Case => DecorArt.Paint("school_case", 84, 56, p =>
        {
            foreach (int x in new[] { 3, 75 }) p.Box(x, 0, x + 5, 12, WoodDeep, Ink); p.Box(0, 9, 83, 20, Wood, Ink); p.Fill(1, 18, 82, 19, WoodLight); p.Box(28, 11, 55, 16, Brass, Ink); p.Fill(31, 13, 52, 14, BrassLight);
            p.Box(0, 20, 83, 55, WoodLight, Ink); for (int k = 0; k < 3; k++) { int x = 4 + k * 26; p.Box(x, 23, x + 23, 51, C(74, 92, 110), Ink); p.Fill(x + 1, 24, x + 22, 27, C(168, 72, 74)); p.Fill(x + 1, 27, x + 22, 27, C(214, 112, 102)); for (int y = 0; y < 12; y++) p.Mix(x + 5 + y / 2, 38 + y, Color.white, 0.4f); p.Fill(x + 8, 49, x + 15, 50, BrassLight); }
        }, Unit);
        /// <summary>The question of the day on an easel.</summary>
        public static Sprite Easel(bool open) => DecorArt.Paint("school_easel_" + open, 46, 62, p =>
        {
            Stick(p, 10, 2, 16, 20); Stick(p, 35, 2, 29, 20); p.Box(2, 18, 43, 57, Wood, Ink); p.Fill(3, 55, 42, 56, WoodLight); p.Box(5, 21, 40, 54, Chalk, WoodDeep); p.Box(0, 16, 45, 19, WoodLight, Ink);
            if (open) { Color32 c = C(255, 224, 120); p.Fill(18, 47, 27, 49, c); p.Fill(16, 44, 19, 47, c); p.Fill(26, 40, 29, 47, c); p.Fill(22, 37, 27, 40, c); p.Fill(21, 32, 24, 37, c); p.Fill(21, 26, 24, 29, c); } else for (int k = 0; k < 9; k++) { p.Fill(14 + k, 36 - k / 2, 15 + k, 37 - k / 2, k < 5 ? C(190, 226, 190) : Color.clear); }
            if (!open) for (int k = 0; k < 6; k++) p.Fill(15 + k, 36 - k, 17 + k, 37 - k, C(190, 236, 180)); if (!open) for (int k = 0; k < 12; k++) p.Fill(20 + k, 31 + k, 22 + k, 32 + k, C(190, 236, 180));
        }, Unit);
        public static Sprite Balloon(int kind) => DecorArt.Paint("school_balloon_" + kind, 26, 40, p =>
        {
            Color32 c = kind == 1 ? C(98, 160, 226) : kind == -1 ? C(236, 176, 82) : C(232, 108, 104), light = Color32.Lerp(c, Color.white, 0.6f); p.Disc(12.5f, 26, 12.6f, Ink); p.Disc(12.5f, 26, 11.4f, Color32.Lerp(c, C(70, 30, 70), 0.24f)); p.Disc(12, 27, 10, c); p.Disc(8.6f, 31, 2.8f, light); p.Fill(11, 12, 14, 14, Ink); p.Fill(12, 12, 13, 13, c); for (int y = 0; y < 12; y++) p.Dot(12 + (y / 3 % 2), y, C(246, 240, 226));
        }, Unit, new Vector2(0.5f, 0));
        /// <summary>The launching place: a small table, a net of balloons and a wooden arrow for each way.</summary>
        public static Sprite Launch => DecorArt.Paint("school_launch", 60, 44, p =>
        {
            foreach (int x in new[] { 4, 50 }) p.Box(x, 0, x + 4, 14, Wood, Ink); p.Box(0, 12, 59, 20, WoodLight, Ink); p.Fill(1, 18, 58, 19, C(250, 206, 146)); p.Box(6, 20, 26, 31, C(196, 92, 74), Ink); p.Fill(7, 28, 25, 30, C(240, 150, 126)); foreach (var (x, y, c) in new[] { (10, 33, C(98, 160, 226)), (16, 35, C(236, 176, 82)), (22, 33, C(120, 190, 120)) }) { p.Disc(x, y, 4.4f, Ink); p.Disc(x, y, 3.3f, c); }
            p.Box(42, 20, 45, 40, WoodDeep, Ink); p.Box(34, 32, 54, 41, Cream, Ink); p.Fill(38, 34, 39, 38, C(74, 138, 92)); p.Fill(37, 37, 40, 37, C(74, 138, 92)); p.Fill(48, 35, 49, 39, C(206, 84, 70)); p.Fill(47, 36, 50, 36, C(206, 84, 70));
        }, Unit);
        /// <summary>A hydrangea: 0 only buds, then blue, purple and pink.</summary>
        public static Sprite Bush(int bloom, bool wet) => DecorArt.Paint("school_bush_" + bloom + wet, 72, 58, p =>
        {
            Color32 leaf = C(84, 140, 86), leafLight = C(132, 182, 108), leafDark = C(54, 102, 72), petal = bloom == 1 ? C(98, 132, 232) : bloom == 2 ? C(164, 112, 210) : C(240, 130, 172);
            p.Disc(35.5f, 5, 5, wet ? C(96, 62, 50) : C(150, 104, 70)); p.Fill(8, 0, 63, 7, wet ? C(96, 62, 50) : C(150, 104, 70)); p.Fill(6, 1, 65, 4, wet ? C(96, 62, 50) : C(150, 104, 70));
            foreach (var (x, y, r) in new[] { (18, 20, 14), (54, 20, 14), (36, 26, 18), (26, 36, 13), (47, 36, 13) }) p.Disc(x, y, r + 1.3f, Ink); foreach (var (x, y, r) in new[] { (18, 20, 14), (54, 20, 14), (36, 26, 18), (26, 36, 13), (47, 36, 13) }) p.Disc(x, y, r, leaf);
            for (int k = 0; k < 40; k++) { int x = 8 + k * 37 % 56, y = 10 + k * 23 % 34; p.Fill(x, y, x + 2, y + 1, k % 3 == 0 ? leafDark : leafLight); }
            foreach (var (x, y) in new[] { (16, 26), (34, 42), (52, 40), (56, 22), (36, 24), (22, 40) }) { if (bloom == 0) { p.Disc(x, y, 3, C(176, 206, 132)); p.Disc(x, y, 1.6f, C(214, 232, 170)); continue; } p.Disc(x, y, 7.4f, Color32.Lerp(petal, C(60, 30, 80), 0.4f)); p.Disc(x, y, 6.4f, petal); for (int k = 0; k < 6; k++) { int px = x + Mathf.RoundToInt(4 * Mathf.Cos(k * 1.05f)), py = y + Mathf.RoundToInt(4 * Mathf.Sin(k * 1.05f)); p.Fill(px, py, px + 1, py + 1, Color32.Lerp(petal, Color.white, 0.6f)); } p.Fill(x, y, x, y, Color.white); }
        }, Unit);
        public static Sprite Nail(int rust) => DecorArt.Paint("school_nail_" + rust, 10, 30, p =>
        {
            Color32 c = rust == 0 ? C(176, 184, 194) : rust == 1 ? C(184, 134, 98) : C(168, 84, 48), light = rust == 0 ? Color.white : rust == 1 ? C(222, 178, 136) : C(222, 126, 70); p.Box(1, 25, 8, 29, c, Ink); p.Fill(2, 28, 7, 28, light); for (int y = 2; y < 26; y++) { int w = y < 6 ? 0 : 1; p.Fill(3 - w + 1, y, 6 + w - 1, y, Ink); p.Fill(4, y, 5, y, c); p.Dot(4, y, light); } p.Dot(4, 1, Ink); p.Dot(5, 1, Ink);
            if (rust > 1) foreach (var (x, y) in new[] { (3, 9), (6, 13), (2, 18), (7, 21), (3, 26), (7, 6) }) { p.Fill(x, y, x + 1, y + 1, C(206, 104, 52)); } else if (rust > 0) foreach (var (x, y) in new[] { (3, 12), (6, 19) }) p.Fill(x, y, x, y + 1, C(190, 100, 56));
        }, 16, Middle);
        /// <summary>The rack with three glasses; what is in them and the nails.</summary>
        public static Sprite Rack(int trial, int a, int b, int c) => DecorArt.Paint("school_rack_" + trial + a + b + c, 74, 46, p =>
        {
            foreach (int x in new[] { 3, 66 }) p.Box(x, 0, x + 4, 14, Wood, Ink); p.Box(0, 11, 73, 18, WoodLight, Ink); p.Fill(1, 16, 72, 17, C(250, 206, 146));
            for (int k = 0; k < 3; k++) { int x = 5 + k * 23; p.Box(x, 18, x + 18, 40, Glass, Ink); if (trial > 0 || k > 0) { p.Fill(x + 1, 19, x + 17, 32, trial == 2 || trial == 0 && k == 2 ? C(150, 206, 206) : C(128, 198, 222)); p.Fill(x + 1, 32, x + 17, 32, C(214, 240, 246)); } int rust = k == 0 ? a : k == 1 ? b : c; if (rust < 0) continue; var art = Nail(rust).texture.GetPixels32(); for (int i = 0; i < 10; i++) for (int j = 0; j < 30; j++) if (art[j * 10 + i].a > 0) p.Dot(x + 4 + i, 19 + j * 5 / 6, art[j * 10 + i]); p.Fill(x + 2, 21, x + 2, 37, Color.white); }
        }, Unit);
        public static Sprite Can(int kind) => DecorArt.Paint("school_can_" + kind, 34, 28, p =>
        {
            Color32 c = kind == 1 ? C(236, 204, 110) : kind == 2 ? C(110, 184, 214) : C(236, 236, 240); p.Box(8, 0, 24, 18, C(120, 158, 150), Ink); p.Fill(9, 15, 23, 17, C(170, 204, 190)); p.Box(11, 4, 21, 12, c, Ink); for (int k = 0; k < 8; k++) { p.Fill(24 + k, 6 + k, 26 + k, 8 + k, Ink); p.Fill(25 + k, 7 + k, 25 + k, 7 + k, C(170, 204, 190)); } p.Box(10, 19, 22, 24, Color.clear, Ink); for (int k = 0; k < 6; k++) p.Fill(2 + k, 14 - k / 2 + 2, 3 + k, 15 - k / 2 + 2, Ink);
        }, 16, Middle);
        /// <summary>The table of elements as a poster: coloured squares only.</summary>
        public static Sprite Poster => DecorArt.Paint("school_poster", 66, 42, p =>
        {
            p.Box(0, 0, 65, 41, Cream, Ink); p.Fill(1, 38, 64, 40, C(206, 84, 70)); for (int y = 0; y < 6; y++) for (int x = 0; x < 18; x++) { bool gap = y == 0 && x > 0 && x < 17 || y is 1 or 2 && x > 1 && x < 12; if (gap) continue; var c = x < 1 ? C(232, 120, 100) : x < 2 ? C(240, 176, 96) : x < 12 ? C(238, 212, 130) : x < 16 ? C(140, 190, 140) : x < 17 ? C(110, 170, 206) : C(170, 136, 204); p.Fill(5 + x * 3, 33 - y * 5, 6 + x * 3, 36 - y * 5, c); }
        }, Unit);
        public static Sprite Runner(Color32 body, int w = 120, int h = 34) => DecorArt.Paint("school_rug_" + body.r + w, w, h, p =>
        {
            Color32 gold = C(236, 200, 132); p.Box(2, 0, w - 3, h - 1, body, Ink); p.Box(5, 3, w - 6, h - 4, body, gold); for (int x = 14; x < w - 12; x += 14) for (int d = 0; d < 5; d++) p.Fill(x - d, h / 2 - 5 + d, x + d, h / 2 - 5 + d, d == 4 ? gold : Color32.Lerp(body, Color.white, 0.25f)); for (int y = 2; y < h - 1; y += 3) { p.Fill(0, y, 1, y, gold); p.Fill(w - 2, y, w - 1, y, gold); }
        }, Unit);
    }
}
