using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// The three colour studies of Phase 7.2 for the workshop's floor, walls, light and close-ups. <see cref="Now"/> is the one the game uses.
    /// shortcut: the other two stay for comparing in the Editor; delete them once the owner has settled on one.
    /// </summary>
    public sealed class WorkshopLook
    {
        public string Name;
        /// <summary>One for each work area: floor and its joints, wall and its panels.</summary>
        public Color32[] Floor, Joint, Wall, Panel;
        /// <summary>The wall lamps, the backdrop of a close-up, and the border between two areas.</summary>
        public Color32 Lamp, Stage, Border;

        private static Color32 C(int hex) => new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);
        private static Color32[] Four(int a, int b, int c, int d) => new[] { C(a), C(b), C(c), C(d) };
        public static readonly WorkshopLook[] All =
        {
            new WorkshopLook { Name = "After-school glow", Floor = Four(0x5A6088, 0x855A5C, 0x6C6896, 0x7C6C5C), Joint = Four(0x484D72, 0x6A444A, 0x56527C, 0x5E4E46), Wall = Four(0x4C5488, 0x80505E, 0x5E5890, 0x4E6C70), Panel = Four(0x30365E, 0x553240, 0x3E3A66, 0x324A50), Lamp = C(0xFFC070), Stage = C(0x2A2F58), Border = C(0xD8A24C) },
            new WorkshopLook { Name = "Warm enamel", Floor = Four(0xB89468, 0xAE6E50, 0x9AA294, 0xB8905C), Joint = Four(0x967450, 0x88523C, 0x7E867A, 0x926E46), Wall = Four(0xE4D2AC, 0xDCAE88, 0xD0D8C0, 0xD8D0A4), Panel = Four(0x96543E, 0x8A4232, 0x5E807A, 0x6E7C4C), Lamp = C(0xFFB868), Stage = C(0x5E3A32), Border = C(0x8C4A38) },
            new WorkshopLook { Name = "Bright school lab", Floor = Four(0xCAD4D2, 0xD8BEA8, 0xC6CADC, 0xCCD2B6), Joint = Four(0xAAB8B8, 0xB89C88, 0xA6ACC4, 0xAAB494), Wall = Four(0xE0EAEA, 0xF0D8C6, 0xD8DCF0, 0xDEE8D0), Panel = Four(0x6EA0AE, 0xCC805E, 0x7880B4, 0x769C68), Lamp = C(0xFFF0D0), Stage = C(0xBCD4DA), Border = C(0x4C7A88) },
        };
        public static int Index { get; private set; }
        public static WorkshopLook Now => All[Index];
        /// <summary>For comparing the studies; the game itself never changes it.</summary>
        public static void Try(int study) { Index = study; WorkshopRoom.Instance?.Repaint(); }
        public static int AreaOf(string floor) => floor switch { Workshop.HotFloor => 1, Workshop.GasFloor => 2, Workshop.MaterialFloor => 3, _ => 0 };
    }
}
