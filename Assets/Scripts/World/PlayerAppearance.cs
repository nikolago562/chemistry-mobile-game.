using UnityEngine;

namespace ChemistryGame
{
    public static class PlayerAppearance
    {
        public static readonly Color[] Skin = { new Color32(255, 193, 121, 255), new Color32(220, 158, 105, 255),
            new Color32(164, 106, 73, 255), new Color32(106, 67, 53, 255),
            new Color32(255, 218, 178, 255), new Color32(190, 128, 88, 255) }; // appended: saves store the index
        public static readonly Color[] Hair = { new Color32(74, 49, 47, 255), new Color32(139, 78, 48, 255),
            new Color32(222, 180, 91, 255), new Color32(95, 65, 143, 255),
            new Color32(32, 30, 36, 255), new Color32(184, 72, 46, 255), new Color32(64, 130, 170, 255), new Color32(200, 200, 204, 255) };
        public static readonly Color[] Shirt = { new Color32(88, 120, 163, 255), new Color32(67, 157, 139, 255),
            new Color32(191, 97, 107, 255), new Color32(130, 95, 183, 255),
            new Color32(230, 160, 70, 255), new Color32(90, 150, 80, 255) };

        public static readonly string[] HairStyles = { "მოკლე", "კუდი", "ორი კოჭი", "ხუჭუჭა", "გრძელი", "ზღარბა" };
        private static readonly Texture2D[] sheets = new Texture2D[HairStyles.Length];
        private static readonly System.Collections.Generic.Dictionary<(Texture2D Sheet, Rect Crop, Vector2 Pivot, float Density), Sprite> frames = new();

        private static Texture2D Sheet(Texture2D original, int style)
        {
            if (style <= 0 || style >= sheets.Length) return original;
            return (sheets[style] ??= Resources.Load<Texture2D>("PlayerHair/style-" + style)) ?? original;
        }

        internal static Sprite StyleFrame(Sprite original, int style)
        {
            var sheet = Sheet(original.texture, style);
            if (sheet == original.texture) return original;
            var crop = original.rect;
            var pivot = new Vector2(original.pivot.x / crop.width, original.pivot.y / crop.height);
            return Frame(sheet, crop, pivot, original.pixelsPerUnit);
        }

        internal static Sprite Portrait(Texture2D original, int style, int direction, bool headOnly = false)
        {
            var sheet = Sheet(original, style);
            float bottom = sheet.height - direction * 32;
            var crop = headOnly ? new Rect(8, bottom - 17, 16, 13) : new Rect(7, bottom - 24, 18, 18);
            return Frame(sheet, crop, Vector2.one * 0.5f, 8);
        }

        private static Sprite Frame(Texture2D sheet, Rect crop, Vector2 pivot, float density)
        {
            var key = (sheet, crop, pivot, density);
            if (!frames.TryGetValue(key, out var frame) || frame == null)
                frames[key] = frame = PixelArt.Keep(sheet, crop, pivot, density, mesh: SpriteMeshType.FullRect);
            return frame;
        }

        public static void Apply(Material material, int skin, int hair, int shirt)
        {
            material.SetColor("_SkinColor", Skin[Mathf.Clamp(skin, 0, Skin.Length - 1)]);
            material.SetColor("_HairColor", Hair[Mathf.Clamp(hair, 0, Hair.Length - 1)]);
            material.SetColor("_ShirtColor", Shirt[Mathf.Clamp(shirt, 0, Shirt.Length - 1)]);
        }
    }
}
