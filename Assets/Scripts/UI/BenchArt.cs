using UnityEngine;

namespace ChemistryGame
{
    /// <summary>Shared, low-detail pixel art for the close-up workstations.</summary>
    public static class BenchArt
    {
        private static readonly Color32 Ink = new Color32(41, 58, 66, 255);
        private static readonly Color32 Steel = new Color32(158, 178, 164, 255);
        private static readonly Color32 Shade = new Color32(68, 90, 96, 255);
        private static readonly Color32 Cream = new Color32(255, 243, 214, 255);
        private static readonly Color32 Glass = new Color32(199, 228, 219, 120);
        private static readonly Color32 Shine = new Color32(230, 247, 231, 200);

        public static Sprite Backdrop => DecorArt.Paint("bench_backdrop", 192, 72, p =>
        {
            var plaster = new Color32(214, 187, 142, 255);
            var panel = new Color32(121, 144, 113, 255);
            var walnut = new Color32(116, 81, 60, 255);
            var oak = new Color32(188, 135, 87, 255);
            p.Fill(0, 0, 191, 71, plaster);
            p.Fill(0, 0, 191, 35, panel);
            for (int x = 7; x < 191; x += 16)
            {
                p.Fill(x, 2, x, 33, new Color32(96, 115, 96, 255));
                p.Fill(x + 1, 3, x + 1, 33, new Color32(132, 153, 117, 255));
            }
            p.Fill(0, 35, 191, 39, walnut);
            p.Fill(0, 38, 191, 38, oak);
            p.Fill(0, 40, 191, 41, new Color32(187, 159, 117, 255));
            for (int y = 42; y < 72; y++)
            for (int x = 0; x < 192; x++)
                if ((x * 31 + y * 7) % 109 == 0) p.Dot(x, y, new Color32(203, 176, 133, 255));

            // Small shelves frame the bench without competing with the apparatus.
            foreach (int x in new[] { 5, 156 })
            {
                p.Fill(x + 2, 46, x + 30, 51, new Color32(176, 148, 106, 255));
                p.Box(x, 50, x + 30, 54, oak, walnut);
                p.Fill(x + 1, 53, x + 29, 53, RoomArt.Brass);
                for (int i = 0; i < 3; i++)
                {
                    int left = x + 4 + i * 8, top = 59 + i % 2 * 3;
                    var glass = i == 1 ? new Color32(170, 124, 100, 255) : RoomArt.Steel;
                    p.Box(left, 54, left + 5, top, glass, walnut);
                    p.Fill(left + 1, top + 1, left + 4, top + 2, oak);
                    p.Fill(left + 1, 56, left + 1, top - 1, RoomArt.Cream);
                }
            }
        });

        public static Sprite Tube => DecorArt.Paint("bench_tube", 30, 72, p =>
        {
            for (int y = 2; y < 67; y++)
            {
                int left = y < 9 ? 10 - y / 2 : 4;
                p.Fill(left, y, 29 - left, y, Ink);
                if (y > 4) p.Fill(left + 2, y, 27 - left, y, Glass);
            }
            p.Fill(2, 66, 27, 71, Ink);
            p.Fill(3, 68, 26, 70, Shine);
            p.Fill(7, 14, 8, 63, Shine);
        });

        public static Sprite Rack => DecorArt.Paint("bench_rack", 96, 12, p =>
        {
            p.Fill(2, 0, 8, 10, Ink); p.Fill(87, 0, 93, 10, Ink);
            p.Box(0, 4, 95, 11, Steel, Ink);
            p.Fill(1, 10, 94, 10, Cream);
            for (int i = 0; i < 6; i++) p.Fill(5 + i * 16, 7, 10 + i * 16, 8, Shade);
        });

        public static Sprite Dropper => DecorArt.Paint("bench_dropper", 22, 58, p =>
        {
            p.Box(10, 0, 12, 8, Shine, Ink);
            p.Box(7, 7, 15, 40, Glass, Ink);
            p.Fill(8, 12, 9, 38, Shine);
            p.Box(4, 39, 18, 45, Steel, Ink);
            p.Box(6, 46, 16, 56, Shade, Ink);
            p.Fill(8, 51, 9, 55, Steel);
        });

        // Wide vessels use one outline with graduation marks and a pour spout.
        public static Sprite Beaker => DecorArt.Paint("bench_beaker", 60, 72, p =>
        {
            p.Fill(7, 0, 53, 3, Ink);
            p.Fill(5, 3, 55, 68, Glass);
            p.Fill(5, 3, 7, 68, Shade);
            p.Fill(53, 3, 55, 68, Shade);
            p.Fill(8, 5, 51, 5, Shine);
            p.Fill(9, 11, 10, 62, Shine);
            p.Fill(1, 69, 57, 71, Shine);
            for (int y = 12; y <= 59; y += 8) p.Fill(y % 16 == 12 ? 43 : 47, y, 52, y, Shade);
        });

        public static Sprite Burner => DecorArt.Paint("bench_burner", 42, 36, p =>
        {
            p.Box(2, 0, 39, 7, Steel, Ink);
            p.Box(15, 7, 26, 32, Shade, Ink);
            p.Fill(17, 8, 18, 29, Steel);
            p.Box(13, 29, 28, 35, Steel, Ink);
            p.Fill(14, 31, 27, 31, Cream);
            p.Box(13, 9, 28, 14, Steel, Ink);
            p.Fill(29, 4, 41, 5, Shade);
        });

        public static Sprite Flame => DecorArt.Paint("bench_flame", 24, 40, p =>
        {
            for (int y = 0; y < 40; y++)
            {
                float height = y / 39f;
                int half = Mathf.Max(1, Mathf.RoundToInt(Mathf.Sin(height * Mathf.PI) * 8 * (1.3f - height)));
                int center = 11 + Mathf.RoundToInt(height * height * 4);
                p.Fill(center - half, y, center + half, y, Color.white);
            }
        });

        public static Sprite Display => DecorArt.Paint("bench_display", 90, 30, p =>
        {
            p.Box(0, 0, 89, 29, Steel, Ink);
            p.Box(4, 4, 85, 25, new Color32(25, 43, 48, 255), Shade);
            p.Fill(5, 24, 84, 24, Shade);
            p.Fill(79, 1, 84, 2, Cream);
        });

        public static Sprite Investigation(string id, int sample, Color32 colour)
        {
            switch (id)
            {
                case "mariam_mineral":
                case "levani_expedition":
                    return DecorArt.Paint($"bench_mineral_{sample}_{colour}", 52, 44, p =>
                    {
                        p.Box(2, 4, 49, 11, Steel, Ink);
                        p.Fill(3, 10, 48, 10, Cream);
                        int height = 13 + sample * 4;
                        for (int y = 11; y <= 11 + height; y++)
                        {
                            int offset = (y - 11) * (sample + 1) / 5;
                            int left = 8 + offset, right = 43 - offset / 2;
                            if (right <= left) break;
                            p.Fill(left, y, right, y, Ink);
                            p.Fill(left + 1, y, right - 1, y, colour);
                            p.Fill(left + 2, y, left + 3, y, Color.Lerp(colour, Color.white, 0.45f));
                        }
                    });
                case "nika_battery":
                    return DecorArt.Paint($"bench_battery_{sample}_{colour}", 52, 52, p =>
                    {
                        p.Disc(25.5f, 14, 14, Ink);
                        p.Disc(25.5f, 15, 12, new Color32(224, 176, 77, 255));
                        p.Fill(15, 21, 19, 34, sample == 2 ? Steel : new Color32(192, 120, 78, 255));
                        p.Fill(32, 21, 36, 34, sample == 1 ? new Color32(192, 120, 78, 255) : Steel);
                        p.Fill(17, 35, 34, 37, Ink);
                        p.Fill(23, 35, 28, 41, Shade);
                        p.Disc(25.5f, 43, 6, Ink);
                        p.Disc(25.5f, 44, 4, colour);
                    });
                case "yellow_basil":
                    return DecorArt.Paint($"bench_soil_{sample}_{colour}", 52, 52, p =>
                    {
                        p.Box(10, 4, 41, 23, new Color32(170, 109, 78, 255), Ink);
                        p.Box(8, 21, 43, 27, colour, Ink);
                        p.Fill(24, 27, 26, 46, Shade);
                        p.Disc(18, 36, 5, sample == 2 ? new Color32(194, 180, 77, 255) : Steel);
                        p.Disc(31, 40, 5, sample == 2 ? new Color32(194, 180, 77, 255) : Steel);
                    });
                case "nika_breath":
                    return DecorArt.Paint($"bench_limewater_{sample}_{colour}", 52, 52, p =>
                    {
                        p.Box(6, 3, 45, 34, Glass, Ink);
                        p.Fill(8, 5, 43, 20, colour);
                        p.Fill(8, 20, 43, 20, Shine);
                        p.Fill(8, 21, 9, 32, Shine);
                        p.Fill(4, 34, 47, 35, Shine);
                        p.Fill(29, 17, 31, 45, Shade);
                        p.Fill(30, 45, 42, 47, Steel);
                    });
                default:
                    return LabFixtures.Flask(true, colour);
            }
        }
    }
}
