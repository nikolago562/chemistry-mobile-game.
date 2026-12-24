using System.Collections;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// The product bench in the room, where a new game's life upstairs begins. The player's own look comes first, then the alchemist's workshop
    /// below; back up here the teacher leads to this bench until the first bomb is sold. Also the mirror that opens the look again.
    /// </summary>
    public sealed class ProductTable : MonoBehaviour
    {
        public static readonly Vector2 At = new Vector2(-1, -2), MirrorAt = new Vector2(9.1f, -1);
        private const float Top = 1.12f;
        private LabGame game;
        private SpriteRenderer bowl;
        private readonly SpriteRenderer[] bombs = new SpriteRenderer[SaltProducts.Batch];
        private Guide guide;
        private readonly SpriteRenderer[] charms = new SpriteRenderer[3];
        private SpriteRenderer photos;
        private int friends = -1;
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        private static SaltProducts Made => Lab.products;

        public void Initialize(SaltLabRoom room, LabGame lab, Transform root)
        {
            game = lab;
            room.Draw("შუშხუნების მაგიდა", At, Vector2.zero, 0).sprite = LabFixtures.Bench(LabWorktop.Island, compact: true);
            AcademyArt.ContactShadow(root, At, 3.3f, -298);
            room.Solid(At, new Vector2(3, 1.3f), new Vector2(0, 0.73f));
            // It stands in the middle of the floor, so it is used from either side.
            WorldInteractable.Create(root, At + new Vector2(0, 0.5f), new Vector2(3.1f, 3.4f), 3.4f, () => Lab.Making ? "[E] შუშხუნების მაგიდა" : "[E] ნივთების მაგიდა", () => ProductBench.Open());
            room.Draw("სოდა", At, new Vector2(-1.05f, Top), 1).sprite = ProductBench.JarSprite(0);
            room.Draw("ლიმონმჟავა", At, new Vector2(-0.6f, Top), 1).sprite = ProductBench.JarSprite(1);
            bowl = room.Draw("ჯამი", At, new Vector2(0.1f, Top), 1);
            for (int i = 0; i < bombs.Length; i++) bombs[i] = room.Draw("შუშხუნა", At, new Vector2(0.8f + 0.4f * i, Top), 1);
            room.Draw("სარკე", MirrorAt, Vector2.zero, 0).sprite = MirrorSprite;
            AcademyArt.ContactShadow(root, MirrorAt, 1.2f, -298);
            room.Solid(MirrorAt, new Vector2(0.9f, 0.4f), new Vector2(0, 0.2f));
            WorldInteractable.Create(root, MirrorAt + new Vector2(0, -0.6f), new Vector2(1.7f, 1.4f), 2.9f, () => "[E] სარკე", () => game.Profile.OpenIdCard(null), null, Glow.Optional);
            for (int i = 0; i < charms.Length; i++) charms[i] = LaboratoryArt.Draw(root, "სამკაული", new Vector2(-0.7f + 0.5f * i, lab.Personal.BackWallY + 2.35f + i % 2 * 0.2f), null, -284);
            photos = LaboratoryArt.Draw(root, "მეგობრების ფოტოები", new Vector2(-2.6f, lab.Personal.BackWallY + 2.2f), null, -286);
            guide = Guide.On((RectTransform)LabUI.Root, new Vector2(0.5f, 1), new Vector2(0, -14));
            guide.transform.SetAsFirstSibling(); // windows open over her
            Show();
            if (Lab.Making || !GameSaveManager.Instance.Data.profileCompleted) StartCoroutine(Begin(root));
        }

        private IEnumerator Begin(Transform root)
        {
            yield return null;
            while (ScreenFade.Busy) yield return null;
            if (!GameSaveManager.Instance.Data.profileCompleted)
            {
                bool printed = false; game.Profile.OpenIdCard(() => printed = true);
                while (!printed) yield return null;
                if (Lab.Making && !Lab.workshop.seen) { game.Personal.Move(true); game.Areas.Move(Workshop.Area); yield break; }
            }
            if (!Lab.Making) yield break;
            var look = new GameObject("საით").transform; look.SetParent(root, false); look.localPosition = At;
            var camera = Camera.main.GetComponent<ClassroomCamera>();
            camera.Focus(look, new Vector2(0, 0.8f), 4.8f);
            for (float t = 0; t < 2.2f && !LabUI.AnyOpen; t += Time.unscaledDeltaTime) yield return null;
            camera.Release(); Destroy(look.gameObject);
        }

        private void Update()
        {
            Show();
            bool lead = Lab.Making && !Lab.workshop.PlanterLeads && game.Personal.Inside && !LabUI.AnyOpen && GameSaveManager.Instance.Data.profileCompleted && !game.Dialogue.IsOpen;
            guide.Say(!lead ? null : Made.made > 0 || Made.Powder ? "შუშხუნა მაგიდაზე გელოდება!" : Lab.walked ? "აი ამ მაგიდასთან მოდი." : "გამარჯობა! მოდი, რაღაც შუშხუნა გავაკეთოთ.");
        }

        private void Show()
        {
            for (int i = 0; i < charms.Length; i++) { int shape = Lab.makes.charms[i]; charms[i].sprite = shape == 0 ? null : HungCharm(shape - 1); }
            int all = 0; for (int i = 0; i < SaltFriends.Ids.Length; i++) if (Lab.friends.seen[i] == SaltFriends.Moments) all |= 1 << i;
            if (all != friends) { friends = all; photos.sprite = all == 0 ? null : PhotosSprite(all); }
            var heap = ProductBench.BowlSprite(Mathf.Min(3, Made.soda + Made.acid), Made.colour);
            if (bowl.sprite != heap) bowl.sprite = heap;
            for (int i = 0; i < bombs.Length; i++)
            {
                var kind = Lab.makes.Now; bool bomb = kind == SaltMakes.Kind.Bomb;
                bombs[i].enabled = i < (bomb ? Made.pieces : Lab.makes.pieces[(int)kind]);
                if (bombs[i].enabled) bombs[i].sprite = bomb ? ProductBench.BombSprite(Made.look, Made.salted, small: true) : ProductBench.PieceSprite(kind, Lab.makes.look[(int)kind], small: true);
            }
        }

        private static Sprite HungCharm(int shape) => DecorArt.Paint("lab_charm" + shape, 9, 24, p =>
        {
            var art = ProductBench.PieceSprite(SaltMakes.Kind.Charm, shape, small: true); p.Fill(4, 9, 4, 23, new Color32(110, 90, 90, 255));
            for (int y = 0; y < 10; y++) for (int x = 0; x < 9; x++) { Color32 c = art.texture.GetPixel((int)art.rect.x + x, (int)art.rect.y + y); if (c.a > 0) p.Dot(x, y, c); }
        }, LabFixtures.PixelsPerUnit);
        /// <summary>One small photo for each friend whose last moment was seen, always in the same place on the board.</summary>
        internal static Sprite PhotosSprite(int all) => DecorArt.Paint("lab_photos" + all, 50, 34, p =>
        {
            p.Box(0, 0, 49, 33, new Color32(206, 160, 104, 255), RoomArt.Ink);
            for (int i = 0; i < SaltFriends.Ids.Length; i++)
            {
                if ((all & 1 << i) == 0) continue;
                var who = Classmates.Get(SaltFriends.Ids[i]); int x = 2 + i % 4 * 12, y = 18 - i / 4 * 16;
                p.Box(x, y, x + 9, y + 12, RoomArt.Cream, RoomArt.Ink); p.Fill(x + 1, y + 3, x + 8, y + 11, new Color32(150, 200, 214, 255));
                p.Fill(x + 2, y + 3, x + 7, y + 4, who.Shirt); p.Fill(x + 3, y + 5, x + 6, y + 8, who.Skin); p.Fill(x + 3, y + 8, x + 6, y + 9, who.Hair); p.Dot(x + 2, y + 8, who.Hair); p.Dot(x + 7, y + 8, who.Hair); p.Dot(x + 3, y + 6, RoomArt.Ink); p.Dot(x + 6, y + 6, RoomArt.Ink);
            }
        }, LabFixtures.PixelsPerUnit);

        private static Sprite MirrorSprite => DecorArt.Paint("lab_mirror", 24, 46, p =>
        {
            Color32 ink = RoomArt.Ink, wood = new Color32(150, 104, 60, 255), glass = new Color32(176, 214, 222, 255), shine = new Color32(226, 242, 244, 255);
            p.Fill(2, 0, 4, 8, ink); p.Fill(19, 0, 21, 8, ink);
            p.Box(1, 5, 22, 45, wood, ink); p.Fill(2, 43, 21, 44, RoomArt.Brass);
            p.Box(4, 8, 19, 42, glass, ink);
            for (int i = 0; i < 12; i++) { p.Fill(6 + i, 22 + i, 7 + i, 22 + i, shine); if (i < 8) p.Dot(6 + i, 16 + i, shine); }
        }, LabFixtures.PixelsPerUnit);
    }
}
