using UnityEngine;

namespace ChemistryGame
{
    public enum LabWorktop { Island, Storage, Models, Sink }

    /// <summary>Porcelain and painted-steel fixtures shared by the opening room and personal lab.</summary>
    public static class LabFixtures
    {
        public const int PixelsPerUnit = 24;
        private static readonly Color32 Ink = RoomArt.Ink;
        private static readonly Color32 Steel = RoomArt.Steel;
        private static readonly Color32 Shade = new Color32(112, 72, 53, 255);
        private static readonly Color32 Porcelain = RoomArt.Cream;
        private static readonly Color32 Edge = new Color32(185, 125, 77, 255);
        private static readonly Color32 Glint = RoomArt.Glint;
        private static readonly Color32 Glazed = new Color32(214, 238, 225, 255);
        private static readonly Vector2 Feet = new Vector2(0.5f, 0);

        public static Sprite Floor(int variant) => DecorArt.Paint($"lab_ceramic_{variant}", 24, 24, p =>
        {
            var grout = new Color32(163, 122, 88, 255);
            p.Fill(0, 0, 23, 23, grout);
            p.Fill(1, 1, 23, 23, new Color32((byte)(207 + variant * 3), (byte)(169 + variant * 3), (byte)(118 + variant * 3), 255));
            p.Fill(1, 22, 23, 22, new Color32(226, 189, 136, 255));
            p.Fill(5 + variant, 7, 12 + variant, 7, new Color32(206, 165, 114, 255));
            p.Dot(16, 14 + variant, new Color32(186, 146, 104, 255));
        }, PixelsPerUnit, new Vector2(0.5f, 0.5f));

        public static Sprite Bench(LabWorktop kind, bool compact = false)
        {
            int w = compact ? 72 : 96, h = compact ? 36 : 48;
            int face = h - 18;
            return DecorArt.Paint($"new_bench_{kind}_{w}", w, h, p =>
            {
                p.Fill(5, 0, 14, face, Ink);
                p.Fill(w - 15, 0, w - 6, face, Ink);
                p.Fill(8, 3, 12, face - 1, Shade);
                p.Fill(w - 13, 3, w - 9, face - 1, Shade);
                p.Fill(12, 13, w - 13, face, Ink);
                p.Fill(14, 15, w - 15, face, Shade);

                if (kind == LabWorktop.Storage || kind == LabWorktop.Sink)
                {
                    Door(p, 7, w / 2 - 2, face);
                    Door(p, w / 2 + 1, w - 8, face);
                }
                if (kind == LabWorktop.Models)
                    Door(p, w / 2 + 4, w - 8, face);

                p.Fill(0, face - 1, w - 1, face + 4, Ink);
                p.Fill(1, face, w - 2, face + 2, Edge);
                p.Fill(1, face + 3, w - 2, face + 4, Glint);
                for (int y = face + 5; y < h; y++)
                {
                    int inset = (y - face - 5) / 2;
                    p.Fill(inset, y, w - inset - 1, y, Ink);
                    if (y < h - 1) p.Fill(inset + 1, y, w - inset - 2, y, y < face + 8 ? Edge : Porcelain);
                }
                p.Fill(12, h - 5, w - 13, h - 5, Glint);
                p.Fill(8, face + 2, w - 9, face + 2, new Color32(212, 153, 93, 255));
                if (kind != LabWorktop.Sink) return;
                p.Fill(w - 38, face + 6, w - 11, h - 4, Edge);
                p.Fill(w - 36, face + 7, w - 13, h - 5, Shade);
                p.Fill(w - 34, face + 8, w - 15, h - 7, Glazed);
                p.Fill(w - 23, h - 7, w - 21, h - 1, Ink);
                p.Fill(w - 28, h - 4, w - 22, h - 2, Shade);
                p.Fill(w - 27, h - 2, w - 22, h - 2, Glint);
            }, PixelsPerUnit, Feet);
        }

        private static void Door(Px p, int left, int right, int top)
        {
            p.Box(left, 7, right, top, Steel, Ink);
            p.Box(left + 3, 10, right - 3, top - 3, Steel, Shade);
            p.Fill(left + 4, top - 4, right - 4, top - 4, RoomArt.PaleSteel);
            p.Fill((left + right) / 2 - 2, top - 7, (left + right) / 2 + 2, top - 6, RoomArt.Brass);
        }

        public static Sprite Cabinet => DecorArt.Paint("lab_sample_cabinet", 44, 56, p =>
        {
            p.Box(0, 0, 43, 55, Shade, Ink);
            p.Fill(1, 51, 42, 54, Porcelain);
            p.Fill(4, 21, 39, 48, Ink);
            for (int row = 0; row < 2; row++)
            {
                int y = 22 + row * 13;
                p.Fill(5, y, 38, y + 1, Edge);
                for (int i = 0; i < 5; i++)
                {
                    int x = 6 + i * 6;
                    p.Fill(x, y + 2, x + 3, y + 6 + i % 3, i % 2 == 0 ? Glazed : Steel);
                    p.Fill(x, y + 7 + i % 3, x + 3, y + 7 + i % 3, Porcelain);
                }
            }
            p.Fill(21, 21, 22, 48, Edge);
            Door(p, 3, 21, 19);
            Door(p, 22, 40, 19);
        }, PixelsPerUnit, Feet);

        public static Sprite Tubes => DecorArt.Paint("lab_tube_rack", 35, 18, p =>
        {
            p.Fill(0, 0, 34, 6, Ink);
            p.Fill(1, 1, 33, 2, Edge);
            for (int i = 0; i < 5; i++)
            {
                int x = 3 + i * 6;
                p.Box(x, 4, x + 4, 17, Glazed, Ink);
                p.Fill(x + 1, 7, x + 3, 9 + i, i % 2 == 0 ? Steel : Edge);
            }
            p.Fill(1, 5, 33, 6, Porcelain);
        }, PixelsPerUnit, Feet);

        public static Sprite Sample(GlassShape shape, Color32 fill) =>
            DecorArt.Paint($"lab_sample_{shape}_{fill}", 14, 12, p =>
            {
                int baseInset = shape == GlassShape.Tube ? 4 : 1;
                p.Fill(baseInset, 0, 13 - baseInset, 6, Ink);
                p.Fill(baseInset + 1, 1, 12 - baseInset, 3, fill);
                p.Fill(baseInset + 1, 4, 12 - baseInset, 5, Glazed);
                p.Fill(4, 6, 9, 10, Ink);
                p.Fill(5, 6, 8, 10, Glazed);
                p.Fill(3, 10, 10, 11, Ink);
                p.Fill(4, 11, 9, 11, Glint);
            }, PixelsPerUnit, Feet);

        public static Sprite Flask(bool closeUp, Color32 fill)
        {
            int pixels = closeUp ? 54 : 18;
            return DecorArt.Paint($"lab_flask_{pixels}_{fill}", pixels, pixels, p =>
            {
                int scale = pixels / 18;
                for (int y = 0; y < pixels; y++)
                {
                    int left = y < 2 * scale ? 3 * scale - y : y < 10 * scale
                        ? 2 * scale + (y - 2 * scale) / 2 : 6 * scale;
                    if (y >= 16 * scale) left = 5 * scale;
                    int right = pixels - left - 1;
                    p.Fill(left, y, right, y, Ink);
                    if (y < scale || y >= 17 * scale) continue;
                    p.Fill(left + scale, y, right - scale, y, y < 7 * scale ? fill : Glazed);
                    if (y >= 2 * scale && y < 15 * scale)
                        p.Fill(left + scale, y, left + 2 * scale - 1, y, Glint);
                }
                p.Fill(6 * scale, 17 * scale, 12 * scale - 1, 17 * scale, Glint);
            }, PixelsPerUnit, Feet);
        }
    }
}
