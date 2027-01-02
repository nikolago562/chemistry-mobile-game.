using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// The player's own room, where every launch starts: over the workshop and one door from the school. The bed, the mirror and
    /// everything collected or bought stand here; the middle of the floor is kept free for a <see cref="Companion"/>.
    /// </summary>
    public sealed class Bedroom : MonoBehaviour
    {
        public const string Area = "bedroom";
        public static bool Inside => LabGame.Instance != null && LabGame.Instance.Areas != null && LabGame.Instance.Areas.Current == Area;
        /// <summary>Null until the room is built.</summary>
        public static Transform Root { get; private set; }
        public static readonly Vector2 BedAt = new Vector2(-2.8f, 2.5f), MirrorAt = new Vector2(1.3f, 4.2f), StandAt = new Vector2(2.9f, 4.1f), StartAt = new Vector2(-0.8f, 1.6f);
        /// <summary>Where each is used from.</summary>
        public static readonly Vector2 BedUse = BedAt + new Vector2(0, -0.6f), MirrorUse = MirrorAt + new Vector2(0, -0.6f), StandUse = StandAt + new Vector2(0, -0.6f);
        private const float Wall = SchoolAreas.BackWall;
        private LabGame game;
        private SpriteRenderer floor, wall, photos;
        private readonly SpriteRenderer[] charms = new SpriteRenderer[3];
        private int friends = -1;
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;

        public void Initialize(LabGame lab, Transform room)
        {
            game = lab; Root = room;
            floor = room.Find("იატაკი").GetComponent<SpriteRenderer>(); wall = room.Find("კედელი").GetComponent<SpriteRenderer>(); Paint();
            Stand("საწოლი", BedAt, BedSprite, new Vector2(2.1f, 2.2f));
            WorldInteractable.Create(room, BedUse, new Vector2(3.6f, 2.4f), 3.4f, () => "[E] ძილი", () => game.GetComponent<SaltLabRoom>().Bed(), null, Glow.Optional, () => LabAtmosphere.Night);
            Stand("სარკე", MirrorAt, ProductTable.MirrorSprite, new Vector2(0.9f, 0.4f));
            WorldInteractable.Create(room, MirrorUse, new Vector2(1.5f, 1.4f), 2.9f, () => "[E] სარკე", () => game.Profile.OpenIdCard(null), null, Glow.Optional);
            Stand("ოთახის გეგმა", StandAt, DecorArt.PlanStand(), new Vector2(1, 0.4f));
            WorldInteractable.Create(room, StandUse, new Vector2(1.5f, 1.4f), 2.6f, () => "[E] მორთვა", BedroomStyle.Open, null, Glow.Optional);
            LabAtmosphere.Instance?.AddWindow(room, new Vector2(BedAt.x, Wall + 2.3f), new Vector2(1.8f, 1.5f));
            LabAtmosphere.Instance?.AddGlow(room, BedAt + new Vector2(0, 1.4f), new Color(1f, 0.76f, 0.44f), 6, true);
            foreach (float x in new[] { -5, 5.05f })
            {
                LaboratoryArt.Draw(room, "ლამპარი", new Vector2(x, Wall + 3), RoomArt.Sconce, -288);
                LabAtmosphere.Instance?.AddGlow(room, new Vector2(x, Wall + 2.6f), new Color(1f, 0.8f, 0.5f), 3, false);
            }
            if (ConnectedLab.Compact) Cozy();
            photos = LaboratoryArt.Draw(room, "მეგობრების ფოტოები", new Vector2(1, Wall + 2.4f), null, -286);
            for (int i = 0; i < charms.Length; i++) charms[i] = LaboratoryArt.Draw(room, "სამკაული", new Vector2(BedAt.x - 0.5f + 0.5f * i, Wall + 2.75f + i % 2 * 0.2f), null, -284); // in the window
            game.Personal.BuildEquipment();
            gameObject.AddComponent<Companion>().Initialize(game, room);
            Update();
        }
        private void OnDestroy() { if (Root != null && game != null && Root == game.Areas?.Room(Area)) Root = null; }

        private SpriteRenderer garland, cat; private int lit = -1;
        /// <summary>Phase 9.6: a rug, a moon for a lamp, a star over the bed for every dream, and the cat that comes up at night.</summary>
        private void Cozy()
        {
            LaboratoryArt.Draw(Root, "ხალიჩა", new Vector2(0.6f, -0.6f), DreamArt.Rug, -299); Stand("ტუმბო", BedAt + new Vector2(1.55f, 0.9f), DreamArt.Bedside, new Vector2(0.9f, 0.4f)); LabAtmosphere.Instance?.AddGlow(Root, BedAt + new Vector2(1.55f, 2.3f), new Color(1f, 0.9f, 0.6f), 4, true);
            garland = LaboratoryArt.Draw(Root, "სიზმრების ვარსკვლავები", new Vector2(1.55f, Wall + 2.5f), null, -286); cat = LaboratoryArt.Draw(Root, "კნუტი საწოლზე", BedAt + new Vector2(0.35f, 0.55f), Kitten.Picture(1, 3), -49 - Mathf.RoundToInt(BedAt.y * 10));
        }

        /// <summary>The floor and walls the player chose, or the ones that are tried on.</summary>
        public void Paint(CozyLabArt.RoomStyle triedFloor = null, CozyLabArt.RoomStyle triedWall = null) { floor.sprite = RoomArt.PersonalFloor(triedFloor ?? CozyLabArt.FloorStyle); wall.sprite = RoomArt.PersonalWall(triedWall ?? CozyLabArt.WallStyle); }

        private void Stand(string name, Vector2 at, Sprite sprite, Vector2 foot)
        {
            LaboratoryArt.Draw(Root, name, at, sprite, -50 - Mathf.RoundToInt(at.y * 10));
            AcademyArt.ContactShadow(Root, at, foot.x + 0.3f, -298);
            SchoolAreas.Solid(Root, at + new Vector2(0, foot.y / 2), foot);
        }

        private void Update()
        {
            if (Root == null || !Root.gameObject.activeSelf && friends >= 0) return;
            for (int i = 0; i < charms.Length; i++) { int shape = Lab.makes.charms[i]; charms[i].sprite = shape == 0 ? null : ProductTable.HungCharm(shape - 1); }
            if (garland != null) { var seen = GameSaveManager.Instance.Data.plain.dreamt; int now = 0; for (int i = 1; i < seen.Length; i++) if (seen[i]) now |= 1 << i - 1; if (now != lit) { lit = now; garland.sprite = DreamArt.Garland(now); } cat.enabled = LabAtmosphere.Night; }
            int all = 0; for (int i = 0; i < SaltFriends.Ids.Length; i++) if (Lab.friends.seen[i] == SaltFriends.Moments) all |= 1 << i;
            if (all != friends) { friends = all; photos.sprite = all == 0 ? null : ProductTable.PhotosSprite(all); }
        }

        /// <summary>Seen from its foot: the headboard, a pillow, and a blanket turned down.</summary>
        private static Sprite BedSprite => DecorArt.Paint("bedroom_bed", 50, 66, p =>
        {
            Color32 ink = RoomArt.Ink, wood = new Color32(150, 104, 60, 255), light = new Color32(188, 138, 84, 255), sheet = new Color32(248, 240, 220, 255), shade = new Color32(214, 204, 186, 255),
                cover = new Color32(74, 132, 138, 255), deep = new Color32(52, 100, 108, 255), gold = new Color32(239, 194, 102, 255);
            p.Box(1, 40, 48, 65, wood, ink); p.Fill(3, 62, 46, 63, light); p.Fill(8, 44, 41, 44, light);          // headboard
            p.Box(3, 8, 46, 54, sheet, ink); p.Box(9, 43, 40, 52, Color.white, shade); p.Fill(11, 44, 38, 45, shade); // mattress and pillow
            p.Box(3, 8, 46, 38, cover, ink); p.Fill(4, 34, 45, 37, sheet); p.Fill(4, 33, 45, 33, deep);              // blanket, turned down
            for (int y = 14; y < 32; y += 6) p.Fill(4, y, 45, y, deep);
            for (int x = 8; x < 44; x += 8) for (int y = 11; y < 32; y += 6) p.Fill(x, y, x + 1, y + 1, gold);
            p.Box(1, 0, 48, 11, wood, ink); p.Fill(3, 9, 46, 9, light); p.Fill(1, 0, 4, 1, ink); p.Fill(45, 0, 48, 1, ink); // footboard
        }, LabFixtures.PixelsPerUnit);
    }
}
