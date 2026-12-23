using UnityEngine;

namespace ChemistryGame
{
    /// <summary>Head and shoulders for the dialogue portraits, finer than the walking sprites and in the same clothes, hair and colours.</summary>
    internal static class PortraitBust
    {
        public const int W = 32, H = 52;

        /// <summary>Everything but the eyes, the mouth and what is worn over them.</summary>
        internal static Color32[] Paint(CharacterLook k)
        {
            var e = new Easel(); Color32[] Ramp(Color32 c) => CharacterArt.Ramp(c);
            var skin = CharacterArt.Ramp(k.Skin); var hair = CharacterArt.Ramp(k.Hair);
            if (k.Shape == HairShape.Long) for (int x = 8; x <= 23; x++) e.Box(x, 18 + x % 3, x, 30, hair, 1);
            if (k.Shape == HairShape.Bob) e.Box(8, 24, 23, 30, hair, 1);
            if (k.Shape == HairShape.Bun) Ball(e, 15.5f, 46, 3.2f, hair);
            FrontBody(e, k, CharacterArt.Ramp(k.Top), CharacterArt.Ramp(k.Under), CharacterArt.Ramp(k.Legs), skin); FrontHead(e, k, skin, hair); Hair(e, k, hair); Worn(e, k); e.Outline();
            return e.Colors;
        }

        private sealed class Easel
        {
            public readonly Color32[] Colors = new Color32[W * H];
            private readonly Color32[] edges = new Color32[W * H];
            public void P(int x, int y, Color32[] ramp, int shade)
            {
                if (x < 0 || y < 0 || x >= W || y >= H) return;
                Colors[y * W + x] = ramp[Mathf.Clamp(shade, 0, 4)]; edges[y * W + x] = ramp[0];
            }
            public void Box(int x0, int y0, int x1, int y1, Color32[] ramp, int shade) { for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) P(x, y, ramp, shade); }
            /// <summary>A rounded piece of cloth: light on the left, dark on the right.</summary>
            public void Cloth(int x0, int y0, int x1, int y1, Color32[] ramp)
            {
                for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
                    P(x, y, ramp, x == x0 || x == x0 + 1 && y > (y0 + y1) / 2 ? 3 : x >= x1 - (x1 - x0 > 6 ? 1 : 0) ? 1 : 2);
            }
            /// <summary>One row of a rounded limb or body: lit on the left, shaded on the right.</summary>
            public void Row(int y, int x0, int x1, Color32[] ramp, int shade = 2)
            {
                for (int x = x0; x <= x1; x++) P(x, y, ramp, x == x0 ? shade + 1 : x == x1 || x == x1 - 1 && x1 - x0 > 7 ? shade - 1 : shade);
            }
            public void Outline()
            {
                var drawn = (Color32[])Colors.Clone();
                for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
                {
                    if (drawn[y * W + x].a != 0) continue;
                    foreach (var (dx, dy) in Around)
                    {
                        int i = (y + dy) * W + x + dx;
                        if (x + dx < 0 || x + dx >= W || y + dy < 0 || y + dy >= H || drawn[i].a == 0) continue;
                        Colors[y * W + x] = edges[i]; break;
                    }
                }
            }
            private static readonly (int, int)[] Around = { (0, -1), (1, 0), (-1, 0), (0, 1) };
        }

        /// <summary>The outer edge of a hanging arm from shoulder (y = 22) to fingertips (y = 10), as the left arm's x.</summary>
        private static readonly int[] ArmOuter = { 10, 8, 7, 7, 6, 6, 6, 6, 6, 6, 7, 7, 8 }, ArmInner = { 11, 10, 10, 9, 9, 9, 9, 9, 9, 9, 10, 10, 10 };

        private static void FrontBody(Easel e, CharacterLook k, Color32[] top, Color32[] under, Color32[] legs, Color32[] skin)
        {
            var sleeve = k.Outfit is Outfit.Overalls or Outfit.Vest or Outfit.Smock ? under : top; var shirt = k.Outfit == Outfit.Overalls ? under : top;
            e.Box(14, 23, 17, 25, skin, 1); // neck
            for (int y = 12; y <= 22; y++) e.Row(y, 10, 21, shirt);
            e.Row(23, 11, 20, shirt);
            Clothes(e, k, top, under, legs);
            // Shoulders slope into the sleeves; a fold, not an outline, parts the arm from the chest, and the hands rest on the hips.
            for (int side = 0; side < 2; side++)
            {
                int M(int x) => side == 0 ? x : 31 - x;
                int light = side == 0 ? 3 : 1, middle = 2;
                for (int i = 0; i < ArmOuter.Length; i++)
                {
                    int y = 22 - i, outer = ArmOuter[i], inner = ArmInner[i]; bool hand = i > 8;
                    var ramp = hand ? skin : sleeve;
                    for (int x = outer; x <= inner; x++) e.P(M(x), y, ramp, i == 8 ? 1 : x == outer && !hand ? light : hand ? i == 12 ? 1 : x == outer + 1 ? 3 : 2 : middle);
                    if (i > 2 && !hand) e.P(M(inner + 1), y, shirt, i > 5 ? 0 : 1);
                    if (hand) e.P(M(inner + 1), y, skin, 0);
                    if (k.Outfit == Outfit.Track && i is > 0 and < 8) e.P(M(outer + 1), y, White, side == 0 ? 3 : 1);
                }
            }
        }

        private static readonly Color32[] Brass = CharacterArt.Ramp(new Color32(232, 176, 72, 255)), White = CharacterArt.Ramp(new Color32(240, 240, 244, 255)), Leather = CharacterArt.Ramp(new Color32(112, 66, 48, 255)), Red = CharacterArt.Ramp(new Color32(206, 56, 60, 255));

        private static void Clothes(Easel e, CharacterLook k, Color32[] top, Color32[] under, Color32[] legs)
        {
            void Belt() { e.Box(11, 12, 20, 12, Leather, 2); e.Box(15, 12, 16, 12, Brass, 3); }
            switch (k.Outfit)
            {
                case Outfit.Jacket:
                    for (int y = 13; y <= 23; y++) { int half = y > 20 ? 2 : 1; e.Box(15 - half, y, 16 + half, y, under, 2); e.P(16 + half, y, under, 1); e.P(14 - half, y, top, 0); e.P(17 + half, y, top, 0); }
                    e.Box(12, 21, 12, 22, top, 4); e.Box(19, 21, 19, 22, top, 3); e.Box(11, 15, 12, 15, top, 1); e.Box(19, 15, 20, 15, top, 0); // collar and pockets
                    e.P(13, 17, Brass, 3); e.P(13, 14, Brass, 3); Belt(); break;
                case Outfit.Overalls:
                    e.Cloth(11, 11, 20, 18, legs); e.Box(11, 17, 12, 23, legs, 3); e.Box(19, 17, 20, 23, legs, 1);
                    e.P(12, 18, Brass, 4); e.P(19, 18, Brass, 3); e.Box(13, 14, 18, 16, legs, 1); e.Box(13, 16, 18, 16, legs, 0); e.P(17, 17, Brass, 4); e.P(17, 18, Red, 2); // a screwdriver in the pocket
                    break;
                case Outfit.Skirt:
                    for (int y = 5; y <= 12; y++) { int out_ = (13 - y) / 3; for (int x = 10 - out_; x <= 21 + out_; x++) e.P(x, y, legs, y == 5 ? 1 : (x + (y > 8 ? 0 : 1)) % 4 == 0 ? 1 : x < 13 ? 3 : 2); }
                    e.Box(11, 13, 20, 13, top, 1);
                    e.Box(12, 22, 14, 23, White, 2); e.Box(17, 22, 19, 23, White, 1); e.Box(15, 21, 16, 21, k.Wear == Wear.Bow ? CharacterArt.Ramp(k.WearColor) : Red, 2); e.P(13, 17, top, 4); e.P(13, 18, top, 4); break;
                case Outfit.Vest:
                    Belt();
                    for (int y = 16; y <= 23; y++) { int half = (y - 15) / 3; e.Box(15 - half, y, 16 + half, y, under, 2); }
                    e.Box(12, 22, 14, 23, under, 4); e.Box(17, 22, 19, 23, under, 2); e.Box(15, 17, 16, 22, Red, 2); e.P(16, 17, Red, 1); e.P(15, 22, Red, 3);
                    e.P(16, 14, Brass, 3); e.Box(11, 16, 13, 16, top, 0); break;
                case Outfit.Smock:
                    for (int y = 7; y <= 13; y++) { int out_ = (13 - y) / 4; e.Cloth(10 - out_, y, 21 + out_, y, top); }
                    e.Box(9, 7, 22, 7, top, 1);
                    e.Box(12, 23, 19, 24, under, 3); e.Box(17, 21, 18, 23, under, 2); // a scarf
                    e.Box(11, 9, 14, 12, top, 1); e.Box(11, 12, 14, 12, top, 0); e.P(17, 11, Brass, 4); e.P(18, 15, CharacterArt.Ramp(new Color32(70, 170, 220, 255)), 3); e.P(12, 18, Red, 3); e.P(19, 9, White, 3); break;
                case Outfit.Track:
                    e.Box(11, 12, 20, 13, top, 1);
                    e.Box(15, 13, 15, 22, White, 3); e.Box(12, 22, 14, 23, top, 4); e.Box(17, 22, 19, 23, top, 3); e.Box(15, 22, 16, 23, White, 2); e.Box(17, 18, 19, 19, Red, 2); break;
                case Outfit.Coat:
                case Outfit.Tweed:
                    int hem = k.Outfit == Outfit.Coat ? 6 : 9;
                    for (int y = hem; y <= 12; y++) e.Row(y, y > 9 ? 9 : 8, y > 9 ? 22 : 23, top, y == hem ? 1 : 2);
                    if (k.Outfit == Outfit.Tweed) Weave(e, top, hem);
                    for (int y = hem; y <= 23; y++)
                    {
                        int half = y >= 17 ? (y - 14) / 3 : y < 11 ? 1 : 0;
                        if (y < 11) e.Box(15 - half, y, 16 + half, y, legs, 1); else e.Box(15 - half, y, 16 + half, y, under, y == 12 ? 1 : 2);
                        e.P(14 - half, y, top, 0); e.P(17 + half, y, top, 0);
                    }
                    e.Box(11, 20, 11, 22, top, 4); e.P(12, 19, top, 4); e.Box(20, 20, 20, 22, top, 3); // lapels
                    e.Box(10, 11, 12, 11, top, 0); e.Box(19, 11, 21, 11, top, 0);
                    if (k.Outfit == Outfit.Tweed) { e.Box(14, 22, 17, 23, Red, 2); e.Box(15, 22, 16, 22, Red, 1); }
                    else { e.P(19, 17, CharacterArt.Ramp(new Color32(60, 130, 210, 255)), 2); e.P(19, 18, CharacterArt.Ramp(new Color32(60, 130, 210, 255)), 3); e.Box(18, 16, 20, 16, top, 0); }
                    break;
            }
        }
        private static void Weave(Easel e, Color32[] top, int hem) { for (int y = hem + 1; y < 22; y += 2) for (int x = 11 + y / 2 % 2; x < 21; x += 3) e.P(x, y, top, 1); }

        private static void Skull(Easel e, int x0, int x1, Color32[] skin)
        {
            for (int y = 24; y <= 40; y++)
            {
                int inset = y == 24 ? 3 : y == 25 ? 1 : y >= 40 ? 4 : y == 39 ? 2 : y == 38 ? 1 : 0;
                for (int x = x0 + inset; x <= x1 - inset; x++) e.P(x, y, skin, y == 24 || x >= x1 - 1 ? 1 : x <= x0 + 1 && y > 27 || y > 37 && x < 15 ? 3 : 2);
            }
        }

        private static void FrontHead(Easel e, CharacterLook k, Color32[] skin, Color32[] hair)
        {
            Skull(e, 9, 22, skin);
            e.Box(7, 28, 8, 30, skin, 2); e.P(8, 29, skin, 1); e.Box(23, 28, 24, 30, skin, 1); // ears
            e.Box(15, 27, 16, 28, skin, 3); e.Box(15, 27, 16, 27, skin, 1);
            var blush = CharacterArt.Ramp(Color32.Lerp(k.Skin, new Color32(232, 86, 86, 255), 0.35f)); e.Box(10, 26, 11, 26, blush, 2); e.Box(20, 26, 21, 26, blush, 2);
            if (k.Beard) { for (int y = 23; y <= 27; y++) for (int x = 10 + (y < 25 ? 26 - y : 0); x <= 21 - (y < 25 ? 26 - y : 0); x++) e.P(x, y, hair, (x + y) % 3 == 0 ? 1 : x < 14 ? 3 : 2); e.Box(15, 27, 16, 28, skin, 1); }
        }

        // For each column from x = 4 to 27: how low and how high the hair reaches.
        private static (string low, string high) Spans(HairShape shape) => shape switch
        {
            HairShape.Short => ("0 0 0 31 28 30 34 33 32 34 35 36 35 34 32 33 34 33 30 28 31 0 0 0", "0 0 0 35 39 41 42 43 42 44 45 45 43 44 44 42 43 42 40 38 35 0 0 0"),
            HairShape.Curly => ("0 0 27 24 23 25 32 34 33 32 34 35 34 32 33 34 33 32 25 23 24 27 0 0", "0 0 35 39 41 42 44 43 44 45 45 44 45 45 44 45 44 43 43 41 39 35 0 0"),
            HairShape.Long => ("0 0 22 19 18 20 34 35 36 36 35 33 33 35 36 36 35 34 20 18 19 22 0 0", "0 0 31 37 40 41 42 43 43 44 44 43 43 44 44 43 43 42 41 40 37 31 0 0"),
            HairShape.Spiky => ("0 0 34 31 29 32 35 33 35 33 36 34 35 33 36 33 35 34 31 29 32 34 0 0", "0 0 36 40 42 40 43 45 43 45 47 48 45 44 46 47 44 42 44 43 40 37 0 0"),
            HairShape.SidePart => ("0 0 0 31 29 31 34 33 33 32 32 33 34 36 37 37 36 35 32 29 31 0 0 0", "0 0 0 34 38 40 42 43 44 44 44 43 42 43 43 42 42 41 39 38 34 0 0 0"),
            HairShape.Bob => ("0 0 26 23 23 24 33 33 34 33 33 34 33 33 34 33 33 33 24 23 23 26 0 0", "0 0 33 38 40 41 42 43 43 43 44 44 44 44 43 43 43 42 41 40 38 33 0 0"),
            HairShape.Bald => ("0 0 27 27 28 30 0 0 0 0 0 0 0 0 0 0 0 0 30 28 27 27 0 0", "0 0 31 34 35 35 0 0 0 0 0 0 0 0 0 0 0 0 35 35 34 31 0 0"),
            _ => ("0 0 0 32 29 32 35 36 37 36 35 34 34 34 35 36 36 35 32 29 32 0 0 0", "0 0 0 34 38 40 41 42 42 43 43 43 43 43 43 42 42 41 40 38 34 0 0 0"),
        };

        private static void Lock(Easel e, int x, int low, int high, Color32[] hair, bool curls = false)
        {
            for (int y = low; y <= high; y++)
            {
                int shade = 2, strand = (x * 2 + y / 4) % 5;
                if (curls)
                {   // rows of small rings, each lit on its upper left
                    int cx = (x + y / 4 % 2 * 2) % 5, cy = y % 4; strand = cy == 0 && cx > 1 || cx == 4 && cy < 3 ? 0 : cx < 2 && cy > 1 ? 3 : 1;
                }
                if (strand == 0) shade = 1; else if (strand == 3) shade = 3;
                int shine = 40 - Mathf.Abs(x - 13) / 3;
                if (y >= shine - 1 && y <= shine && x < 21) shade = strand == 0 ? 3 : 4; // a band of light across the crown
                if (x >= 21 || y - low < 2 && high - low > 4) shade--;
                e.P(x, y, hair, Mathf.Max(1, shade));
            }
        }
        private static void Ball(Easel e, float cx, float cy, float r, Color32[] hair)
        {
            for (int y = (int)(cy - r); y <= cy + r; y++) for (int x = (int)(cx - r); x <= cx + r; x++)
            {
                float d = (x - cx) * (x - cx) + (y - cy) * (y - cy); if (d > r * r) continue;
                e.P(x, y, hair, x - cx - (y - cy) < -r * 0.7f ? 4 : x - cx - (y - cy) > r * 0.8f ? 1 : (x + y) % 3 == 0 ? 1 : 2);
            }
        }

        private static void Hair(Easel e, CharacterLook k, Color32[] hair)
        {
            var (low, high) = Spans(k.Shape); var from = low.Split(' '); var to = high.Split(' ');
            for (int i = 0; i < from.Length; i++) { int y = int.Parse(from[i]), top = int.Parse(to[i]); if (y > 0) Lock(e, i + 4, y, top, hair, k.Shape == HairShape.Curly); }
            if (k.Shape == HairShape.Bun) { e.Box(13, 43, 18, 43, hair, 0); e.Box(13, 44, 18, 44, CharacterArt.Ramp(k.Under), 2); }
        }

        private static void Worn(Easel e, CharacterLook k)
        {
            var c = CharacterArt.Ramp(k.WearColor);
            switch (k.Wear)
            {
                case Wear.Cap:
                    for (int y = 38; y <= 45; y++) { int inset = y == 45 ? 3 : y == 44 ? 1 : 0; for (int x = 8 + inset; x <= 23 - inset; x++) e.P(x, y, c, x + 37 - y < 5 && x > 9 && y < 45 ? 4 : x + 37 - y < 8 ? 3 : x > 20 || y == 38 ? 1 : 2); }
                    e.Box(15, 46, 16, 46, c, 3); e.Box(9, 36, 22, 37, c, 1); e.Box(10, 37, 21, 37, c, 3); e.Box(16, 42, 17, 43, Brass, 4); e.Box(14, 41, 17, 41, Brass, 4); e.Box(14, 39, 15, 40, Brass, 3); break;
                case Wear.Beret:
                    for (int y = 39; y <= 46; y++) { int half = y == 39 ? 8 : y < 44 ? 10 : y == 44 ? 9 : y == 45 ? 7 : 4; for (int x = 15 - half; x < 15 + half; x++) e.P(x, y, c, y == 39 || x > 20 ? 1 : y > 42 && x + 46 - y < 12 && y < 46 ? 4 : x + 46 - y < 14 ? 3 : 2); }
                    e.Box(14, 47, 15, 48, c, 1); break;
                case Wear.Bow: e.Box(19, 40, 21, 44, c, 3); e.Box(23, 40, 25, 44, c, 2); e.Box(22, 41, 22, 43, c, 0); e.P(19, 42, c, 1); e.P(25, 42, c, 1); e.P(20, 43, c, 4); break;
                case Wear.Headband: e.Box(8, 36, 23, 37, c, 2); e.Box(9, 37, 15, 37, c, 4); break;
                case Wear.GogglesUp:
                    e.Box(8, 36, 23, 37, Leather, 1);
                    foreach (int x in new[] { 9, 17 }) { e.Box(x, 34, x + 5, 39, Leather, 0); e.Box(x + 1, 35, x + 4, 38, c, 2); e.Box(x + 1, 37, x + 2, 38, c, 4); }
                    break;
            }
        }
    }
}
