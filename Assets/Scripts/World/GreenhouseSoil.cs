using UnityEngine;

namespace ChemistryGame
{
    /// <summary>Two spots of bare soil in the greenhouse: a light one under the window and a dark one by the rain barrel. The workshop's kit takes a sample of each.</summary>
    public sealed class GreenhouseSoil : MonoBehaviour
    {
        public static readonly Vector2 LightAt = new Vector2(-6.75f, 2.2f), DarkAt = new Vector2(4.2f, 2.6f);
        public static Vector2 At(int soil) => soil == Workshop.Light ? LightAt : DarkAt;
        private static Workshop Shop => GameSaveManager.Instance.Data.saltLab.workshop;
        private LabGame game;
        private readonly SpriteRenderer[] spots = new SpriteRenderer[2];

        public static void Build(LabGame game, Transform room)
        {
            var self = room.gameObject.AddComponent<GreenhouseSoil>(); self.game = game;
            for (int i = 0; i < 2; i++)
            {
                int soil = i + 1; self.spots[i] = LaboratoryArt.Draw(room, "მიწის კვალი", At(soil), null, -292);
                WorldInteractable.Create(room, At(soil) + new Vector2(0, 0.4f), new Vector2(2.7f, 1.6f), 1.9f, () => "[E] " + (Shop.kit && (Shop.dug & soil) == 0 ? "ნიმუშის აღება" : Name(soil)), () => self.Use(soil), () => Shop.Calls, Glow.Optional, () => Shop.kit && (Shop.dug & soil) == 0);
            }
            self.Update();
        }

        private void Use(int soil)
        {
            if (Shop.kit && (Shop.dug & soil) == 0) { SoilProbe.Open(soil); return; }
            game.HUD.Notify((Shop.known & soil) != 0 ? Name(soil) + ": " + Workshop.SoilWater + " გრამი წყლიდან " + Workshop.Keeps(soil) + " გ შეინახა."
                : (Shop.dug & soil) != 0 ? "ამის ნიმუში უკვე გაქვს. სახელოსნოში გამოსცადე!" : "ნიმუშისთვის მიწის ნაკრები გჭირდება. სახელოსნოს კედელზე კიდია.");
        }

        private void Update()
        {
            for (int i = 0; i < 2; i++) { spots[i].enabled = Shop.Calls; if (spots[i].enabled) spots[i].sprite = SpotSprite(i + 1, (Shop.dug & i + 1) != 0); }
        }

        // ------------------------------------------------------------ names and pictures, shared by the kit's two benches

        public static string Name(int soil) => soil == Workshop.Light ? "ღია მიწა" : "მუქი მიწა";
        internal static Color32 Tone(int soil) => soil == Workshop.Light ? new Color32(206, 166, 112, 255) : new Color32(82, 56, 44, 255);
        internal static Color32 Grain(int soil) => soil == Workshop.Light ? new Color32(240, 214, 164, 255) : new Color32(124, 88, 62, 255);

        private static Sprite SpotSprite(int soil, bool dug) => DecorArt.Paint("soil_spot_" + soil + dug, 60, 28, p =>
        {
            p.Box(0, 0, 59, 27, new Color32(136, 96, 62, 255), RoomArt.Ink); p.Box(3, 3, 56, 24, Tone(soil), RoomArt.Ink);
            for (int i = 0; i < 46; i++) p.Dot(5 + i * 17 % 50, 5 + i * 11 % 18, i % 3 == 0 ? Color32.Lerp(Tone(soil), RoomArt.Ink, 0.35f) : Grain(soil));
            if (soil == Workshop.Dark) foreach (var (x, y) in new[] { (9, 19), (47, 8), (50, 20) }) { p.Fill(x, y, x, y + 3, new Color32(96, 150, 84, 255)); p.Dot(x - 1, y + 3, new Color32(132, 184, 104, 255)); p.Dot(x + 1, y + 2, new Color32(132, 184, 104, 255)); }
            if (dug) { p.Disc(30, 13, 4.4f, RoomArt.Ink); p.Disc(30, 13, 3.2f, Color32.Lerp(Tone(soil), RoomArt.Ink, 0.6f)); }
        }, LabFixtures.PixelsPerUnit);
        /// <summary>A stoppered tube with its label, full to the top or empty (0).</summary>
        internal static Sprite TubeSprite(int soil) => DecorArt.Paint("soil_tube_" + soil, 16, 34, p =>
        {
            p.Box(2, 0, 13, 29, new Color32(214, 236, 230, 255), RoomArt.Ink); if (soil != 0) { p.Fill(3, 1, 12, 23, Tone(soil)); for (int i = 0; i < 12; i++) p.Dot(3 + i * 7 % 10, 2 + i * 5 % 21, Grain(soil)); }
            p.Box(0, 27, 15, 33, new Color32(204, 116, 70, 255), RoomArt.Ink); p.Box(3, 8, 12, 16, RoomArt.Cream, RoomArt.Ink); if (soil != 0) p.Fill(5, 11, 10, 13, Tone(soil));
        });
        internal static Sprite KitSprite(int dug) => DecorArt.Paint("soil_kit_" + dug, 34, 32, p =>
        {
            p.Box(9, 20, 24, 31, new Color32(204, 116, 70, 255), RoomArt.Ink); p.Fill(11, 20, 22, 28, default(Color32));
            for (int i = 0; i < 2; i++) { int x = 6 + i * 13; bool full = (dug & i + 1) != 0; p.Box(x, 8, x + 8, 25, new Color32(214, 236, 230, 255), RoomArt.Ink); if (full) p.Fill(x + 1, 9, x + 7, 22, Tone(i + 1)); }
            p.Box(0, 0, 33, 16, new Color32(92, 150, 122, 255), RoomArt.Ink); p.Fill(1, 13, 32, 15, new Color32(140, 192, 154, 255)); p.Box(13, 4, 20, 11, RoomArt.Brass, RoomArt.Ink);
        }, LabFixtures.PixelsPerUnit);
        /// <summary>Two funnels in a wooden rack on the workshop wall.</summary>
        internal static Sprite RackSprite(int racked) => DecorArt.Paint("soil_rack_" + racked, 48, 40, p =>
        {
            Color32 wood = new Color32(150, 104, 60, 255), glass = new Color32(200, 230, 224, 255);
            p.Box(0, 0, 47, 4, wood, RoomArt.Ink); p.Box(0, 0, 4, 39, wood, RoomArt.Ink); p.Box(43, 0, 47, 39, wood, RoomArt.Ink); p.Box(0, 22, 47, 25, wood, RoomArt.Ink);
            for (int i = 0; i < 2; i++)
            {
                int x = 14 + i * 19; bool full = (racked & i + 1) != 0;
                for (int y = 0; y < 11; y++) { int w = 1 + y * 6 / 10; p.Fill(x - w - 1, 25 + y, x + w + 1, 25 + y, RoomArt.Ink); p.Fill(x - w, 25 + y, x + w, 25 + y, full && y < 9 ? Tone(i + 1) : glass); }
                p.Fill(x - 1, 18, x + 1, 25, RoomArt.Ink); p.Box(x - 6, 4, x + 6, 14, glass, RoomArt.Ink); if (full) p.Fill(x - 5, 5, x + 5, i == 0 ? 11 : 7, new Color32(120, 196, 226, 255));
            }
        }, LabFixtures.PixelsPerUnit);
    }
}
