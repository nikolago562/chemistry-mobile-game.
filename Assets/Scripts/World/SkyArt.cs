using UnityEngine;

namespace ChemistryGame
{
    /// <summary>The far goal's pictures: the glass roof and its light, the big telescope, and what is seen through it.</summary>
    public static class SkyArt
    {
        private static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);
        private static readonly Color32 Ink = RoomArt.Ink, Brass = C(226, 174, 84), BrassLight = C(255, 224, 150), BrassDark = C(158, 108, 52), Iron = C(74, 104, 108), IronLight = C(124, 160, 158);
        private static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
        private const float Unit = LabFixtures.PixelsPerUnit;
        private const int High = (int)(GlassRoom.RoofHigh * LabFixtures.PixelsPerUnit);
        private static float Dice(ref uint seed) { seed = seed * 1664525 + 1013904223; return (seed >> 8) / 16777216f; }
        private static void Star(Px p, int x, int y, float light) { p.Dot(x, y, C(255, 250, 226, (int)(255 * light))); if (light < 0.9f) return; foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) p.Dot(x + dx, y + dy, C(214, 226, 255, 120)); }

        // ------------------------------------------------------------ the roof

        /// <summary>The night over the glass: small stars, a pale band, and over the first room the moon.</summary>
        public static Sprite Heaven(int wide, bool moon) => DecorArt.Paint("sky_heaven_" + wide + moon, wide, High, p =>
        {
            uint seed = (uint)wide; for (int x = 0; x < wide; x++) { float band = High * 0.5f + 16 * Mathf.Sin(x * 0.012f); for (int y = 0; y < High; y++) { float near = 1 - Mathf.Abs(y - band) / 15; if (near > 0 && Dice(ref seed) < near * 0.5f) p.Dot(x, y, C(170, 180, 240, 34)); } }
            for (int i = 0; i < wide / 4; i++) Star(p, (int)(Dice(ref seed) * wide), (int)(Dice(ref seed) * High), 0.35f + 0.65f * Dice(ref seed));
            if (!moon) return; float mx = wide * 0.7f, my = High * 0.56f; p.Disc(mx, my, 12, C(255, 244, 204, 40)); p.Disc(mx, my, 8.5f, C(255, 246, 214)); p.Disc(mx - 2, my + 2, 2, C(226, 212, 176)); p.Disc(mx + 3, my - 3, 1.6f, C(226, 212, 176)); p.Disc(mx + 3, my + 4, 1.1f, C(226, 212, 176));
        }, Unit, Middle);

        /// <summary>Iron ribs that spread towards the viewer, with glass between them.</summary>
        public static Sprite Frame(int wide) => DecorArt.Paint("sky_frame_" + wide, wide, High, p =>
        {
            int panes = Mathf.Max(2, Mathf.RoundToInt(wide / 58f)); float middle = (wide - 1) / 2f;
            for (int y = 0; y < High; y++)
            {
                float spread = 0.88f + 0.12f * y / (High - 1);
                for (int i = 0; i <= panes; i++)
                {
                    float foot = (i / (float)panes - 0.5f) * (wide - 3) / 0.88f; int x = Mathf.RoundToInt(middle + foot * spread); if (i == 0) x = 1; else if (i == panes) x = wide - 3;
                    p.Dot(x - 1, y, Ink); p.Dot(x, y, IronLight); p.Dot(x + 1, y, Iron); p.Dot(x + 2, y, Ink);
                    if (i < panes && y > 4 && y < High - 6) { int shine = x + 9 + y / 3; for (int k = 0; k < 4; k++) p.Dot(shine + k, y, C(255, 255, 255, 26)); p.Dot(shine + 8, y, C(255, 255, 255, 20)); }
                }
            }
            foreach (var (y, h) in new[] { (0, 4), (High * 5 / 9, 2), (High - 4, 3) }) { p.Fill(0, y, wide - 1, y + h, Ink); p.Fill(0, y + 1, wide - 1, y + h - 1, Iron); p.Fill(0, y + h - 1, wide - 1, y + h - 1, IronLight); }
        }, Unit, Middle);

        /// <summary>What falls through the panes onto the floor.</summary>
        public static Sprite Rays => DecorArt.Paint("sky_rays", 240, 130, p =>
        {
            for (int i = 0; i < 5; i++) for (int y = 0; y < 130; y++) { if (y is > 60 and < 66) continue; int x = 8 + i * 42 + (130 - y) / 6; float edge = Mathf.Min(1, Mathf.Min(y, 129 - y) / 14f); p.Fill(x, y, x + 29, y, C(255, 255, 255, (int)(255 * edge))); }
        }, Unit, Middle);

        /// <summary>Brass, on three legs, and as tall as the player.</summary>
        public static Sprite Telescope => DecorArt.Paint("sky_telescope", 44, 56, p =>
        {
            void Leg(int x0, int x1) { for (int y = 0; y <= 24; y++) { int x = Mathf.RoundToInt(Mathf.Lerp(x0, x1, y / 24f)); p.Fill(x - 1, y, x + 2, y, Ink); } for (int y = 1; y <= 24; y++) { int x = Mathf.RoundToInt(Mathf.Lerp(x0, x1, y / 24f)); p.Fill(x, y, x + 1, y, C(166, 106, 66)); } }
            Leg(8, 19); Leg(33, 21); Leg(20, 20); p.Box(16, 22, 26, 28, BrassDark, Ink); p.Fill(17, 27, 25, 27, Brass);
            for (int k = 0; k < 38; k++)
            {
                int x = 3 + k, y = 24 + k * 5 / 8, r = k < 6 ? 3 : k < 26 ? 5 : k < 35 ? 6 : 7; bool ring = k is 6 or 7 or 25 or 26 or > 34; p.Fill(x, y - r - 1, x, y + r + 1, Ink); p.Fill(x, y - r, x, y + r, ring ? BrassDark : Brass); p.Fill(x, y + r - 2, x, y + r - 1, ring ? Brass : BrassLight); if (!ring) p.Fill(x, y - r, x, y - r + 1, BrassDark);
            }
            p.Fill(2, 21, 2, 27, Ink); p.Fill(41, 39, 41, 54, Ink); p.Disc(21, 26, 3, Ink); p.Disc(21, 26, 2, BrassLight);
        }, Unit);

        // ------------------------------------------------------------ through the telescope

        public static Sprite Lens => DecorArt.Paint("sky_lens", 148, 148, p => p.Disc(73.5f, 73.5f, 74, Color.white), 16, Middle);
        public const int Wide = 750, Tall = 330;
        /// <summary>All the sky there is, four screen pixels to one of these.</summary>
        public static Sprite Sky => DecorArt.Paint("sky_all", Wide, Tall, p =>
        {
            for (int y = 0; y < Tall; y++) { float up = y / (float)Tall; for (int x = 0; x < Wide; x++) { float way = Mathf.Abs(y - (Tall * 0.3f + x * 0.22f)) / 62; var c = Color.Lerp(new Color(0.07f, 0.08f, 0.2f), new Color(0.03f, 0.03f, 0.1f), up); if (way < 1) c = Color.Lerp(c, new Color(0.17f, 0.16f, 0.34f), (1 - way) * (0.55f + 0.25f * Mathf.PerlinNoise(x * 0.05f, y * 0.05f))); p.Dot(x, y, new Color(Mathf.Round(c.r * 64) / 64, Mathf.Round(c.g * 64) / 64, Mathf.Round(c.b * 64) / 64)); } }
            uint seed = 77; for (int i = 0; i < 1500; i++) { int x = (int)(Dice(ref seed) * Wide), y = (int)(Dice(ref seed) * Tall); float light = Dice(ref seed); light *= light; var tint = Dice(ref seed) switch { < 0.14f => new Color(1, 0.78f, 0.6f), < 0.4f => new Color(0.74f, 0.84f, 1), _ => new Color(1, 0.98f, 0.9f) }; p.Mix(x, y, tint, 0.25f + 0.75f * light); if (light > 0.86f) foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) p.Mix(x + dx, y + dy, tint, 0.35f); }
        }, 16, Middle);

        /// <summary>By <see cref="SkyBench.Sights"/>.</summary>
        public static Sprite Sight(int which)
        {
            switch (which)
            {
                case 0: return DecorArt.Paint("sky_moon", 46, 46, p => { p.Disc(22.5f, 22.5f, 21, C(236, 230, 208)); for (int y = 0; y < 46; y++) for (int x = 0; x < 46; x++) { float d = Vector2.Distance(new Vector2(x, y), new Vector2(22.5f, 22.5f)), s = Vector2.Distance(new Vector2(x, y), new Vector2(30, 27)); if (d <= 21 && s > 23) p.Mix(x, y, C(120, 118, 136), Mathf.Min(0.8f, (s - 23) / 9)); } foreach (var (x, y, r) in new[] { (28, 30, 5.5f), (20, 33, 4f), (33, 21, 4.2f), (24, 22, 3.4f) }) p.Disc(x, y, r, C(190, 184, 168)); foreach (var (x, y, r) in new[] { (26, 9, 2.6f), (17, 15, 1.8f), (35, 32, 1.4f), (32, 12, 1.6f) }) { p.Disc(x, y, r, C(250, 246, 230)); p.Disc(x, y - 0.5f, r - 1, C(176, 170, 156)); } }, 16, Middle);
                case 1: return DecorArt.Paint("sky_jupiter", 54, 24, p => { var bands = new[] { C(190, 150, 112), C(238, 214, 176), C(200, 146, 104), C(246, 228, 196), C(226, 190, 148), C(184, 126, 90), C(240, 218, 182), C(206, 166, 126) }; for (int y = 1; y < 23; y++) for (int x = 16; x < 38; x++) if ((x - 26.5f) * (x - 26.5f) + (y - 11.5f) * (y - 11.5f) <= 110) p.Dot(x, y, bands[y / 3 % 8]); p.Fill(29, 7, 32, 8, C(206, 92, 66)); foreach (var (x, y) in new[] { (3, 10), (11, 11), (43, 12), (51, 13) }) { p.Dot(x, y, Color.white); p.Dot(x + 1, y, C(214, 220, 255, 150)); } }, 16, Middle);
                case 2: return DecorArt.Paint("sky_saturn", 48, 26, p => { void Ring(bool front) { for (int i = 0; i < 720; i++) { float a = i * Mathf.Deg2Rad / 2; bool low = Mathf.Sin(a) < 0; if (low != front) continue; foreach (var (r, c) in new[] { (22f, C(206, 180, 132)), (20.6f, C(240, 218, 168)), (19.2f, C(226, 200, 150)), (16.8f, C(190, 162, 118)) }) { float x = Mathf.Cos(a) * r, y = Mathf.Sin(a) * r * 0.26f; p.Dot(Mathf.RoundToInt(23.5f + x), Mathf.RoundToInt(12.5f + y + x * 0.18f), c); } } } Ring(false); for (int y = 2; y < 24; y++) for (int x = 12; x < 36; x++) if ((x - 23.5f) * (x - 23.5f) + (y - 12.5f) * (y - 12.5f) <= 90) p.Dot(x, y, (y / 3 % 3) switch { 0 => C(236, 206, 146), 1 => C(222, 186, 124), _ => C(246, 222, 170) }); Ring(true); }, 16, Middle);
                case 3: return DecorArt.Paint("sky_mars", 20, 20, p => { p.Disc(9.5f, 9.5f, 8.6f, C(212, 104, 62)); p.Disc(7, 8, 3, C(166, 74, 50)); p.Disc(12, 11, 2.2f, C(178, 82, 54)); p.Fill(7, 17, 12, 17, C(250, 240, 230)); p.Fill(8, 16, 11, 16, C(244, 214, 196)); }, 16, Middle);
                case 4: return DecorArt.Paint("sky_red", 24, 24, p => { p.Disc(11.5f, 11.5f, 10, C(255, 120, 70, 36)); p.Disc(11.5f, 11.5f, 7, C(255, 120, 70, 90)); p.Disc(11.5f, 11.5f, 4.4f, C(255, 140, 84)); p.Disc(11.5f, 11.5f, 2.4f, C(255, 220, 170)); for (int k = 5; k < 12; k++) { foreach (var (x, y) in new[] { (11 + k, 11), (12 - k, 12), (12, 12 + k), (11, 11 - k) }) p.Dot(x, y, C(255, 150, 100, 200 - k * 14)); } }, 16, Middle);
                case 5: return DecorArt.Paint("sky_nebula", 60, 46, p => { for (int y = 0; y < 46; y++) for (int x = 0; x < 60; x++) { float d = new Vector2((x - 30) / 28f, (y - 22) / 21f).magnitude, n = Mathf.PerlinNoise(x * 0.11f + 3, y * 0.13f + 8), glow = Mathf.Clamp01(1.15f - d) * (0.35f + n); if (glow < 0.12f) continue; glow = Mathf.Min(1, Mathf.Floor(glow * 7) / 6); var c = Color.Lerp(new Color(0.62f, 0.22f, 0.5f), new Color(1, 0.62f, 0.74f), glow); if (n > 0.62f) c = Color.Lerp(c, new Color(0.5f, 0.7f, 1), 0.45f); c.a = glow * 0.9f; p.Dot(x, y, c); } foreach (var (x, y) in new[] { (29, 22), (32, 23), (30, 25), (33, 20) }) { p.Dot(x, y, Color.white); p.Dot(x + 1, y, C(255, 240, 250, 180)); } }, 16, Middle);
                default: return DecorArt.Paint("sky_galaxy", 76, 34, p => { for (int y = 0; y < 34; y++) for (int x = 0; x < 76; x++) { float u = x - 37.5f, v = y - 16.5f, a = (u * 0.95f + v * 0.3f) / 36, b = (v * 0.95f - u * 0.3f) / 8.5f, d = Mathf.Sqrt(a * a + b * b); if (d > 1) continue; float glow = Mathf.Pow(1 - d, 1.3f); if (d is > 0.52f and < 0.6f) glow *= 0.45f; glow = Mathf.Ceil(glow * 8) / 8; var c = Color.Lerp(new Color(0.5f, 0.58f, 0.95f), new Color(1, 0.94f, 0.8f), glow); c.a = Mathf.Clamp01(glow * 1.25f); p.Dot(x, y, c); } }, 16, Middle);
            }
        }
    }
}
