using System.Collections.Generic;
using UnityEngine;

namespace ChemistryGame
{
    public enum Mood { Neutral, Happy, Excited, Surprised, Thinking, Concerned }

    /// <summary>
    /// Dialogue portraits (64 x 64 px): head and shoulders from PortraitBust, in the walking sprite's own clothes, hair and
    /// colours, with a face painted on top in six expressions and an open-mouth talking frame.
    /// </summary>
    public static class Portraits
    {
        private const int Size = 64, From = 18; // the sprite row at the portrait's lower edge
        private static Color32 C(byte r, byte g, byte b) => new Color32(r, g, b, 255);
        private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        private static Color32 Back(string id) => id switch
        {
            "nika" => C(240, 196, 118), "mariam" => C(150, 200, 226), "giorgi" => C(160, 206, 146), "ana" => C(224, 176, 222),
            "luka" => C(144, 168, 226), "ketevan" => C(186, 166, 214), "levani" => C(214, 184, 132), "elene" => C(236, 178, 150), "lasha" => C(150, 212, 214), _ => C(128, 188, 166),
        };

        /// <summary>A guess at the speaker's expression from the line itself (Georgian cue words and punctuation).</summary>
        public static Mood Guess(string text)
        {
            if (string.IsNullOrEmpty(text)) return Mood.Neutral;
            string t = text.ToLowerInvariant();
            if (Has(t, "ვაი", "უი", "ოო,", "რა?!", "მართლა?")) return Mood.Surprised;
            if (Has(t, "ვაუ", "ოჰო", "საოცარ", "გენიალურ", "წარმოუდგენ", "!!", "ჰურა")) return Mood.Excited;
            if (Has(t, "ფრთხილ", "ბოდიში", "სამწუხარ", "ეშინ", "საშიშ", "ვერ ", "არ გამო", "ცუდი", "ჯერ არა")) return Mood.Concerned;
            if (Has(t, "ჰმმ", "მაინტერესებს", "ვფიქრობ", "იქნებ")) return Mood.Thinking;
            if (t.TrimEnd().EndsWith("?")) return Mood.Thinking;
            if (t.Contains("!")) return Mood.Happy;
            return Mood.Neutral;
        }
        private static bool Has(string t, params string[] cues) { foreach (var c in cues) if (t.Contains(c)) return true; return false; }

        /// <summary>The portrait of a speaker ("teacher" or a classmate id) with an expression; <paramref name="talking"/> opens the mouth.</summary>
        public static Sprite Get(string id, Mood mood, bool talking)
        {
            string key = id + ":" + mood + ":" + talking;
            if (cache.TryGetValue(key, out var s) && s != null) return s;
            var p = new Px(Size, Size); var look = CharacterLook.For(id);
            Backdrop(p, Back(id)); Bust(p, look); Face(p, look, mood, talking);
            return cache[key] = p.Build("portrait:" + key, new Vector2(0.5f, 0.5f), 16);
        }

        private static void Backdrop(Px p, Color32 back)
        {
            var ramp = CharacterArt.Ramp(back);
            for (int y = 0; y < Size; y++) for (int x = 0; x < Size; x++)
            {   // light falls from the upper left, in steps joined by a checkered row
                float d = (x - 20) * (x - 20) + (y - 44) * (y - 44); int weave = (x + y) % 2 == 0 ? 90 : -90;
                p.Dot(x, y, d + weave < 500 ? ramp[3] : d + weave < 2000 ? ramp[2] : ramp[1]);
            }
        }

        private static void Bust(Px p, CharacterLook k)
        {
            var from = PortraitBust.Paint(k); var hair = CharacterArt.Ramp(k.Hair);
            bool Same(Color32 a, Color32 b) => a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a;
            Color32 At(int x, int y) => x < 0 || y < 0 || x >= PortraitBust.W || y >= PortraitBust.H ? default : from[y * PortraitBust.W + x];
            for (int y = 0; y < Size / 2; y++) for (int x = 0; x < PortraitBust.W; x++)
            {
                int sy = y + From; Color32 c = At(x, sy), up = At(x, sy + 1), down = At(x, sy - 1), left = At(x - 1, sy), right = At(x + 1, sy);
                for (int half = 0; half < 4; half++)
                {   // scale2x: corners round off along the neighbours that agree
                    bool east = half % 2 == 1, north = half > 1; Color32 side = east ? right : left, other = east ? left : right, near = north ? up : down, far = north ? down : up;
                    var dot = Same(side, near) && !Same(side, far) && !Same(near, other) ? near : c;
                    if (dot.a == 0) continue;
                    int px = x * 2 + (east ? 1 : 0), py = y * 2 + (north ? 1 : 0);
                    if (Same(dot, hair[2]) && (px * 3 + py / 4) % 7 == 0) dot = hair[1]; // single hairs
                    else if (Same(dot, hair[3]) && (px * 3 + py / 4) % 5 == 0) dot = hair[4];
                    p.Dot(px, py, dot);
                }
            }
        }

        private static void Face(Px p, CharacterLook k, Mood mood, bool talking)
        {
            var hair = CharacterArt.Ramp(k.Hair); var skin = CharacterArt.Ramp(k.Skin); var iris = CharacterArt.Ramp(k.Eyes);
            Color32 lash = hair[0], brow = Color32.Lerp(hair[0], hair[1], 0.5f), white = C(252, 252, 255), shade = C(206, 214, 232);
            bool wide = mood == Mood.Surprised || mood == Mood.Excited, blush = mood == Mood.Happy || mood == Mood.Excited;
            for (int side = 0; side < 2; side++)
            {
                // Everything is written for the left eye; m mirrors it.
                int M(int x) => side == 0 ? x : Size - 1 - x;
                void Fill(int x0, int y0, int x1, int y1, Color32 c) { for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) p.Dot(M(x), y, c); }
                if (mood == Mood.Happy && !talking)
                {   // smiling shut
                    Fill(20, 22, 21, 23, lash); Fill(21, 24, 22, 24, lash); Fill(22, 25, 25, 25, lash); Fill(23, 26, 24, 26, lash); Fill(25, 24, 26, 24, lash); Fill(26, 22, 27, 23, lash);
                }
                else
                {
                    int top = wide ? 28 : 26, look = mood == Mood.Thinking ? (side == 0 ? 1 : -1) : 0;
                    Fill(20, 20, 27, top, white); Fill(20, top - 1, 27, top, shade); Fill(19, 22, 19, top - 1, white);
                    int at = 23 + look; Fill(at, 20, at + 3, top, iris[2]); Fill(at, 20, at + 3, 21, iris[3]); Fill(at + 1, 22, at + 2, 25, iris[0]); Fill(at, top - 1, at + 3, top, iris[1]);
                    p.Dot(side == 0 ? at : M(at + 3), 25, white); p.Dot(side == 0 ? at : M(at + 3), 24, white); p.Dot(side == 0 ? at + 1 : M(at + 2), 25, white); // both highlights face the window
                    Fill(19, top + 1, 27, top + 1, lash); Fill(20, top + 2, 26, top + 2, lash); Fill(18, top - 1, 18, top + 1, lash); Fill(19, 20, 19, 21, skin[1]); Fill(21, 19, 26, 19, skin[1]);
                }
                int inner = 0, outer = 0, height = wide ? 33 : 31;
                if (mood == Mood.Concerned) { inner = 2; outer = -1; } else if (mood == Mood.Thinking) { if (side == 0) inner = -2; else height = 33; }
                Fill(19, height + outer, 21, height + 1 + outer, brow); Fill(22, height, 24, height + 1, brow); Fill(25, height + inner, 27, height + 1 + inner, brow);
                if (blush) { Fill(18, 15, 22, 17, Color32.Lerp(k.Skin, C(236, 80, 92), 0.42f)); p.Dot(M(19), 17, skin[3]); p.Dot(M(21), 17, skin[3]); }
            }
            Mouth(p, mood, talking, CharacterArt.Ramp(Color32.Lerp(k.Skin, C(150, 40, 60), 0.62f)));
            if (k.OnEyes) Lenses(p, k);
        }

        private static void Mouth(Px p, Mood mood, bool talking, Color32[] lip)
        {
            Color32 line = lip[0], inside = C(112, 34, 52), tongue = C(232, 112, 120);
            if (talking || mood == Mood.Excited)
            {
                int w = mood == Mood.Excited ? 5 : mood == Mood.Surprised ? 2 : 4;
                p.Fill(32 - w, 11, 31 + w, 15, line); p.Fill(33 - w, 11, 30 + w, 15, inside); p.Fill(34 - w, 10, 29 + w, 10, line); p.Fill(34 - w, 11, 29 + w, 12, tongue);
                if (mood != Mood.Surprised) p.Fill(33 - w, 15, 30 + w, 15, Color.white);
                p.Fill(32 - w, 16, 31 + w, 16, line);
                return;
            }
            switch (mood)
            {
                case Mood.Happy: p.Fill(28, 13, 35, 13, line); p.Fill(26, 14, 27, 15, line); p.Fill(36, 14, 37, 15, line); p.Fill(29, 12, 34, 12, lip[2]); break;
                case Mood.Surprised: p.Fill(30, 11, 33, 15, line); p.Fill(31, 12, 32, 14, inside); break;
                case Mood.Thinking: p.Fill(30, 13, 36, 13, line); p.Fill(37, 14, 37, 14, line); break;
                case Mood.Concerned: p.Fill(29, 14, 34, 14, line); p.Fill(27, 13, 28, 13, line); p.Fill(35, 13, 36, 13, line); break;
                default: p.Fill(29, 13, 34, 13, line); p.Fill(28, 14, 28, 14, line); p.Fill(35, 14, 35, 14, line); p.Fill(30, 12, 33, 12, lip[2]); break;
            }
        }

        private static void Lenses(Px p, CharacterLook k)
        {
            var rim = CharacterArt.Ramp(k.WearColor);
            foreach (int x in new[] { 17, 35 })
            {
                int top = k.Wear == Wear.HalfMoon ? 21 : 29, right = x + 11;
                p.Fill(x + 1, 17, right - 1, 17, rim[1]); p.Fill(x, 18, x, top, rim[2]); p.Fill(right, 18, right, top, rim[1]);
                if (k.Wear == Wear.HalfMoon) continue;
                p.Fill(x + 1, 30, right - 1, 30, rim[3]); p.Dot(x + 2, 28, Color.white); p.Dot(x + 2, 27, Color.white); p.Dot(x + 3, 28, Color.white);
            }
            int bridge = k.Wear == Wear.HalfMoon ? 20 : 25; p.Fill(29, bridge, 34, bridge, rim[2]);
        }
    }
}
