using UnityEngine;

namespace ChemistryGame
{
    /// <summary>Chapter 7.4: the specialist room behind the gas area, a small dark room around one instrument. The rules are in <see cref="Workshop"/>, the instrument in <see cref="MoleculeBench"/>.</summary>
    public sealed class MoleculeRoom : MonoBehaviour
    {
        public static bool Inside => LabGame.Instance != null && LabGame.Instance.Areas != null && LabGame.Instance.Areas.Current == Workshop.Chamber;
        public static readonly Vector2 At = new Vector2(2.9f, 0.9f), Use = At + new Vector2(0, -0.7f);
        /// <summary>The model tables of a new game, left of the way in.</summary>
        public static readonly Vector2 AtomsAt = new Vector2(-5.2f, 0.4f), MoleculesAt = new Vector2(-2.6f, 0.4f);
        private static Workshop Shop => GameSaveManager.Instance.Data.saltLab.workshop;
        private readonly SpriteRenderer[] bands = new SpriteRenderer[2];

        public static void Build(Transform room)
        {
            var self = room.gameObject.AddComponent<MoleculeRoom>(); const float wall = SchoolAreas.BackWall;
            LaboratoryArt.Draw(room, "მოლეკულების კამერა", At, ChamberSprite, -50);
            AcademyArt.ContactShadow(room, At, 4.2f, -298); SchoolAreas.Solid(room, At + new Vector2(0, 0.6f), new Vector2(4, 1.2f)); DepthOccluders.Add(room.position + (Vector3)At, 2.35f, 0.72f, 4);
            SchoolAreas.Prop(room, "წიგნების თარო", new Vector2(-6.2f, 4), RoomArt.Cabinet(1, books: true), new Vector2(1.9f, 0.6f)); SchoolAreas.Prop(room, "ქოთნის მცენარე", new Vector2(-7.2f, -2.4f), RoomArt.Plant(0), new Vector2(0.7f, 0.4f));
            for (int i = 0; i < 2; i++) self.bands[i] = LaboratoryArt.Draw(room, "ზოლი კამერაში", At + new Vector2(-0.45f + 0.9f * i, 1.85f), null, -49);
            WorldInteractable.Create(room, Use, new Vector2(4.2f, 1.5f), 4.6f, () => "[E] მოლეკულების კამერა", MoleculeBench.Open, null, Glow.Equipment, () => Shop.StepOf(Workshop.Aim.Rubber) == Workshop.Hint.Chamber);
            LabAtmosphere.Instance?.AddGlow(room, At + new Vector2(0, 2), new Color(0.6f, 0.86f, 1f), 7, false);
            LaboratoryArt.Draw(room, "ძაფების სურათი", new Vector2(-4, wall + 1.7f), ChainPicture(false), -287); LaboratoryArt.Draw(room, "ძაფების სურათი", new Vector2(4, wall + 1.7f), ChainPicture(true), -287);
            foreach (float x in new[] { -1.9f, 1.9f, 6.2f }) { LaboratoryArt.Draw(room, "ლამპარი", new Vector2(x, wall + 2.4f), RoomArt.Sconce, -287); LabAtmosphere.Instance?.AddGlow(room, new Vector2(x, wall + 1.8f), WorkshopLook.Now.Lamp, 3.4f, false); }
            self.Update();
        }

        private void Update()
        {
            for (int i = 0; i < 2; i++) { int what = Shop.clamps[i]; bands[i].enabled = what != 0; if (what == 0) continue; bands[i].sprite = RubberOven.BandSprite(what); bands[i].transform.localScale = new Vector3(0.45f, 0.45f, 1); }
        }

        private static readonly Color32 Glass = new Color32(150, 200, 224, 255), Deep = new Color32(40, 52, 96, 255), Copper = new Color32(204, 116, 70, 255), Pale = new Color32(246, 178, 122, 255);
        /// <summary>A glass dome on a brass stand, with a clamp bar inside and the pulling handle at its side.</summary>
        private static Sprite ChamberSprite => DecorArt.Paint("molecule_chamber", 100, 100, p =>
        {
            p.Box(8, 0, 91, 22, new Color32(86, 78, 128, 255), RoomArt.Ink); p.Fill(9, 19, 90, 21, new Color32(130, 120, 178, 255)); foreach (int x in new[] { 18, 40, 62 }) { p.Box(x, 5, x + 15, 15, new Color32(62, 56, 98, 255), RoomArt.Ink); p.Fill(x + 6, 9, x + 9, 11, RoomArt.Brass); }
            p.Box(14, 22, 85, 29, RoomArt.Brass, RoomArt.Ink); p.Fill(15, 27, 84, 28, Pale);
            p.Disc(49.5f, 58, 33, RoomArt.Ink); p.Fill(17, 30, 82, 58, RoomArt.Ink); p.Disc(49.5f, 58, 31.5f, Glass); p.Fill(18, 30, 81, 58, Glass); p.Disc(49.5f, 57, 28, Deep); p.Fill(22, 30, 77, 57, Deep);
            p.Box(28, 66, 71, 70, RoomArt.Brass, RoomArt.Ink); p.Fill(27, 40, 27, 62, Color.white); p.Fill(28, 58, 28, 66, Color.white);
            p.Box(42, 88, 57, 97, Copper, RoomArt.Ink); p.Fill(43, 95, 56, 96, Pale);
            p.Box(88, 26, 92, 66, new Color32(120, 128, 160, 255), RoomArt.Ink); p.Box(84, 58, 96, 66, new Color32(214, 92, 72, 255), RoomArt.Ink);
        }, LabFixtures.PixelsPerUnit);
        /// <summary>Two framed drawings: loose chains, and the same ones tied together.</summary>
        private static Sprite ChainPicture(bool tied) => DecorArt.Paint("molecule_chains_" + tied, 60, 40, p =>
        {
            p.Box(0, 0, 59, 39, RoomArt.Brass, RoomArt.Ink); p.Box(3, 3, 56, 36, Deep, RoomArt.Ink);
            if (tied) foreach (var (x, y) in new[] { (15, 9), (39, 9), (27, 19) }) p.Fill(x, y, x + 2, y + 11, new Color32(242, 212, 72, 255));
            for (int row = 0; row < 3; row++) for (int i = 0; i < 8; i++) { int x = 8 + i * 6 + (tied ? 0 : (row - 1) * 2); p.Disc(x, 9 + row * 11 + i % 2 * 3, 2.4f, new Color32(226, 196, 134, 255)); }
        }, LabFixtures.PixelsPerUnit);
    }
}
