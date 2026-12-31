using UnityEngine;
using Piece = ChemistryGame.GlassTable.Piece;

namespace ChemistryGame
{
    /// <summary>Chapter 9.1's test room: small, warm, and with one plain table. Only the developer's test game leads here.</summary>
    public sealed class GlassRoom : MonoBehaviour
    {
        public const string Area = "plain";
        public static readonly Vector2 At = new Vector2(0, 0.6f), Use = At + new Vector2(0, -0.7f);
        private static GlassTable Table => GameSaveManager.Instance.Data.glass;
        private readonly SpriteRenderer[] vessels = new SpriteRenderer[GlassTable.Places], burners = new SpriteRenderer[GlassTable.Places], filters = new SpriteRenderer[GlassTable.Places];

        public static void Build(Transform room)
        {
            var self = room.gameObject.AddComponent<GlassRoom>(); const float wall = SchoolAreas.BackWall; const float unit = 1f / LabFixtures.PixelsPerUnit;
            LaboratoryArt.Draw(room, "ხალიჩა", At + new Vector2(0, -2.3f), CozyRug, -299);
            LaboratoryArt.Draw(room, "უბრალო მაგიდა", At, GlassArt.Small, -50); AcademyArt.ContactShadow(room, At, 5.8f, -298); SchoolAreas.Solid(room, At + new Vector2(0, 0.6f), new Vector2(5.6f, 1.2f)); DepthOccluders.Add(room.position + (Vector3)At, 3, 0.72f, 2.4f);
            for (int i = 0; i < GlassTable.Places; i++)
            {
                var at = At + new Vector2((i - 2) * 25 * unit, 26 * unit); self.burners[i] = LaboratoryArt.Draw(room, "სანთურა", at, null, -49); self.vessels[i] = LaboratoryArt.Draw(room, "ჭურჭელი", at, null, -48); self.filters[i] = LaboratoryArt.Draw(room, "ფილტრი", at, null, -47);
            }
            WorldInteractable.Create(room, Use, new Vector2(6, 1.5f), 3, () => "[E] ჩემი მაგიდა", GlassBench.Open, null, Glow.Equipment);
            SchoolAreas.Prop(room, "წიგნების თარო", new Vector2(-4.7f, 4), RoomArt.Cabinet(0, books: true), new Vector2(1.9f, 0.6f)); SchoolAreas.Prop(room, "ქილების თარო", new Vector2(4.6f, 4), RoomArt.Cabinet(1), new Vector2(1.9f, 0.6f)); SchoolAreas.Prop(room, "ქოთნის მცენარე", new Vector2(2.7f, 4), RoomArt.Plant(1), new Vector2(0.7f, 0.4f));
            SchoolAreas.Prop(room, "ქოთნის მცენარე", new Vector2(-5.2f, -2.6f), RoomArt.Plant(0), new Vector2(0.7f, 0.4f)); SchoolAreas.Prop(room, "სავარძელი", new Vector2(4.5f, -2.6f), RoomArt.Sofa, new Vector2(2.2f, 0.6f));
            LaboratoryArt.Draw(room, "კნუტის ლოგინი", new Vector2(-4.1f, -0.4f), Kitten.BedSprite(true), -290); LaboratoryArt.Draw(room, "კნუტი", new Vector2(-4.1f, -0.25f), Kitten.Picture(1, 3), -289);
            LabAtmosphere.Instance?.AddWindow(room, new Vector2(-2.6f, wall + 2.3f), new Vector2(1.8f, 1.5f));
            foreach (float x in new[] { -5.3f, 1.6f, 5.3f }) { LaboratoryArt.Draw(room, "ლამპარი", new Vector2(x, wall + 2.4f), RoomArt.Sconce, -287); LabAtmosphere.Instance?.AddGlow(room, new Vector2(x, wall + 1.8f), new Color(1f, 0.78f, 0.46f), 4, false); }
            LabAtmosphere.Instance?.AddGlow(room, At + new Vector2(0, 1.6f), new Color(1f, 0.76f, 0.44f), 8, false); self.Update();
        }

        private void Update()
        {
            if (GlassBench.Current == null) { Table.Step(Mathf.Min(Time.deltaTime, 0.05f)); Table.News.Clear(); }
            for (int i = 0; i < GlassTable.Places; i++)
            {
                var p = Table.places[i]; burners[i].sprite = p.burner ? GlassArt.Mini(Piece.Burner) : null; filters[i].sprite = p.filter ? GlassArt.Mini(Piece.Filter) : null; vessels[i].sprite = p.vessel == Piece.None ? null : GlassArt.Mini(p.vessel);
                vessels[i].transform.localPosition = new Vector3(burners[i].transform.localPosition.x, burners[i].transform.localPosition.y + (p.burner ? 9f / LabFixtures.PixelsPerUnit : 0), 0);
            }
        }

        private static Sprite CozyRug => DecorArt.Paint("glass_rug", 132, 40, p =>
        {
            Color32 red = new Color32(176, 84, 70, 255), gold = new Color32(232, 184, 108, 255), cream = new Color32(246, 222, 178, 255);
            p.Box(3, 0, 128, 39, red, RoomArt.Ink); p.Box(7, 4, 124, 35, red, gold); p.Box(11, 8, 120, 31, new Color32(196, 104, 82, 255), gold);
            for (int x = 20; x < 116; x += 16) for (int d = 0; d < 6; d++) { p.Fill(x - d, 14 + d, x + d, 14 + d, cream); p.Fill(x - d, 25 - d, x + d, 25 - d, cream); }
            for (int y = 2; y < 38; y += 3) { p.Fill(0, y, 2, y, cream); p.Fill(129, y, 131, y, cream); }
        }, LabFixtures.PixelsPerUnit);
    }
}
