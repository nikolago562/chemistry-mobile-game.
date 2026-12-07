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

        /// <summary>The ID card's six hair styles (05 §5.13). Style 0 is the sheet's own short hair; the rest are tinted overlays.</summary>
        public static readonly string[] HairStyles = { "მოკლე", "კუდი", "ორი კოჭი", "ხუჭუჭა", "გრძელი", "ზღარბა" };
        private static readonly Sprite[] hairSprites = new Sprite[HairStyles.Length];

        /// <summary>
        /// A 16×12 overlay at the sheet's pixel scale (8 px per unit), covering frame columns 8–23 and rows 6–17,
        /// pivot top-centre. White pixels take the hair colour through the renderer tint; the outline stays dark.
        /// shortcut: one sprite for every facing; per-direction hair comes with the Phase 3 character art.
        /// </summary>
        public static Sprite HairSprite(int style)
        {
            if (style <= 0 || style >= HairStyles.Length) return null;
            if (hairSprites[style] != null) return hairSprites[style];
            bool Hair(int x, int y)
            {
                float Round(float cx, float cy, float r) => (x - cx) * (x - cx) + (y - cy) * (y - cy);
                switch (style)
                {
                    case 1: return x >= 13 && x <= 14 && y >= 6 && y <= 11 || Round(13.5f, 6, 0) <= 1.6f; // a tail at the back
                    case 2: return Round(3.5f, 3.5f, 0) <= 4.2f || Round(12, 3.5f, 0) <= 4.2f;             // two buns
                    case 3: return y >= 2 && y <= 5 && x >= 3 && x <= 12 && !(y == 2 && x % 2 == 0);       // curls on top
                    case 4: return y >= 4 && y <= 11 && (x == 2 || x == 3 || x == 12 || x == 13);           // long at the sides
                    default: return y >= 1 && y <= 4 && Mathf.Abs((x - 3) % 3 - 1) <= 4 - y && x >= 3 && x <= 12; // spikes
                }
            }
            hairSprites[style] = PixelArt.Make(16, 12, (x, py) =>
            {
                int y = 11 - py; // draw top-down like the sheet
                if (Hair(x, y)) return y >= 8 ? new Color(0.82f, 0.82f, 0.82f) : Color.white;
                bool edge = Hair(x - 1, y) || Hair(x + 1, y) || Hair(x, y - 1) || Hair(x, y + 1);
                return edge ? new Color32(4, 4, 4, 255) : Color.clear;
            }, new Vector2(0.5f, 1), 8);
            return hairSprites[style];
        }

        public static void Apply(Material material, int skin, int hair, int shirt)
        {
            material.SetColor("_SkinColor", Skin[Mathf.Clamp(skin, 0, Skin.Length - 1)]);
            material.SetColor("_HairColor", Hair[Mathf.Clamp(hair, 0, Hair.Length - 1)]);
            material.SetColor("_ShirtColor", Shirt[Mathf.Clamp(shirt, 0, Shirt.Length - 1)]);
        }
    }
}
