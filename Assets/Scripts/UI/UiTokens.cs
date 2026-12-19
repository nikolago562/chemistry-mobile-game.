using UnityEngine;

namespace ChemistryGame
{
    /// <summary>Redesign design tokens (05 §3): type sizes, colours and button heights, in 1280×720 reference pixels.</summary>
    public static class UiTokens
    {
        public const float Display = 40, Title = 32, Body = 24, Label = 20, Minimum = 18;
        public const float Primary = 96, Secondary = 72, Icon = 88;

        public static readonly Color Ink = new Color32(0x27, 0x39, 0x2F, 255);
        public static readonly Color Paper = new Color32(0xF7, 0xEF, 0xD7, 255);
        public static readonly Color Sage = new Color32(0x69, 0xC7, 0xA4, 255);
        public static readonly Color Accent = new Color32(0xE8, 0xA1, 0x3A, 255);
        public static readonly Color Coral = new Color32(0xE0, 0x85, 0x66, 255);
        public static readonly Color Gold = new Color32(0xEF, 0xC2, 0x66, 255);
        public static readonly Color Night = new Color32(0x1B, 0x2A, 0x24, 255);
        public static readonly Color Enamel = new Color32(237, 228, 203, 255);
        public static readonly Color Worktop = new Color32(70, 98, 85, 255);
        public static readonly Color Brass = new Color32(217, 180, 109, 255);
        public static readonly Color LightSage = new Color32(201, 219, 194, 255);

        /// <summary>The settings' +0/+2/+4 text size step.</summary>
        public static float Size(float token) => token + 2 * Mathf.Clamp(GameSaveManager.Instance != null ? GameSaveManager.Instance.Data.textSize : 0, 0, 2);
    }
}
