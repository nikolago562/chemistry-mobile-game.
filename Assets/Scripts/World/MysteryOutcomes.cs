using System;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// A solved mystery changes the school (Investigations Phase 4): the prop shows its "before" state as a teaser,
    /// then its "after" state once the mystery is solved, and its prompt names what changed and something to try next.
    /// </summary>
    public sealed class MysteryOutcome : MonoBehaviour
    {
        private Mystery mystery;
        private SpriteRenderer art;
        private Sprite before, after;
        private GameObject halo;
        private float next;
        /// <summary>For checks: the prop currently shows its solved state.</summary>
        public bool ShowsSolved { get; private set; }
        public string MysteryID => mystery.ID;

        /// <param name="art">The prop already drawn in its room, showing the "before" sprite.</param>
        /// <param name="reach">Where the use zone sits from the prop's foot: below by default, positive for props against the front wall.</param>
        /// <param name="useSolved">Runs after the solved line, e.g. opening the related research project; may be null.</param>
        public static MysteryOutcome Place(SpriteRenderer art, string mysteryID, string prompt, Sprite after,
            string beforeLine, string afterLine, Action useSolved = null, Sprite halo = null, float reach = -0.75f)
        {
            var room = art.transform.parent;
            Vector2 at = art.transform.localPosition;
            Sprite before = art.sprite;
            int order = art.sortingOrder;
            var outcome = art.gameObject.AddComponent<MysteryOutcome>();
            outcome.mystery = Mysteries.Get(mysteryID);
            outcome.art = art; outcome.before = before; outcome.after = after;
            if (halo != null)
            {
                var glow = LaboratoryArt.Draw(art.transform, "სინათლე", Vector2.zero, halo, order - 1);
                outcome.halo = glow.gameObject;
            }
            outcome.Apply();
            var m = outcome.mystery;
            // A wall piece (order below the floor props) is used from the floor in front of it.
            Vector2 zone = order < 0 ? at + new Vector2(0, -2.6f) : new Vector2(at.x, at.y + reach);
            WorldInteractable.Create(room, zone, new Vector2(1.6f, 1.3f), order < 0 ? 2.6f : 2.2f, () => "[E] " + prompt, () =>
            {
                LabGame.Instance.HUD.Notify(m.Solved ? afterLine : beforeLine);
                if (m.Solved) useSolved?.Invoke();
            }, null, Glow.Optional);
            return outcome;
        }

        private void Update()
        {
            // Solving is rare; checking once a second is plenty.
            if (Time.unscaledTime < next || GameSaveManager.Instance?.Data == null) return; // no save while Play mode tears down
            next = Time.unscaledTime + 1;
            if (mystery.Solved != ShowsSolved) Apply();
        }

        private void Apply()
        {
            ShowsSolved = mystery.Solved;
            art.sprite = ShowsSolved ? after : before;
            if (halo != null) halo.SetActive(ShowsSolved);
        }
    }

    /// <summary>The before and after sprites, at the world's 24 PPU with ground pivots.</summary>
    public static class OutcomeArt
    {
        private static Color32 C(byte r, byte g, byte b, byte a = 255) => new Color32(r, g, b, a);
        private static readonly Color32 Ink = RoomArt.Ink, Clay = C(183, 126, 103), ClayDark = C(150, 98, 80);
        private static readonly Vector2 Ground = new Vector2(0.5f, 0);
        private static Sprite Paint(string key, int w, int h, Action<Px> draw, Vector2? pivot = null) =>
            DecorArt.Paint("outcome:" + key, w, h, draw, LabFixtures.PixelsPerUnit, pivot ?? Ground);

        private static void Pot(Px p)
        {
            p.Box(4, 0, 15, 9, Clay, Ink);
            p.Fill(3, 9, 16, 11, ClayDark);
            p.Fill(3, 11, 16, 11, Ink);
        }

        /// <summary>Ana's basil: yellow and drooping, or green and upright.</summary>
        public static Sprite Basil(bool healthy) => Paint("basil:" + healthy, 20, 28, p =>
        {
            Pot(p);
            var leaf = healthy ? C(96, 160, 98) : C(196, 176, 98);
            var light = healthy ? C(140, 196, 120) : C(140, 100, 64); // sick leaves get brown spots, not a highlight
            p.Fill(9, 12, 10, healthy ? 24 : 19, Ink);
            var leaves = healthy
                ? new[] { (5f, 17f, 3.2f), (14f, 18f, 3.2f), (7f, 23f, 3f), (13f, 24f, 3f), (10f, 26f, 2f) }
                : new[] { (4f, 14f, 3f), (15f, 14f, 3f), (6f, 18f, 2.8f), (13f, 19f, 2.8f), (10f, 20f, 2f) };
            foreach (var (x, y, r) in leaves) { p.Disc(x, y, r, Ink); p.Disc(x, y, r - 1, leaf); p.Dot((int)x - 1, (int)y + 1, light); }
        });

        /// <summary>Nika's lemon battery and desk lamp; the bulb is dark or lit.</summary>
        public static Sprite Lamp(bool lit) => Paint("lamp:" + lit, 26, 30, p =>
        {
            p.Fill(0, 0, 25, 2, Ink);                                  // tray
            foreach (int x in new[] { 3, 10 }) { p.Disc(x + 2, 6, 3.4f, Ink); p.Disc(x + 2, 6, 2.5f, C(240, 210, 70)); p.Fill(x + 1, 9, x + 1, 11, C(150, 150, 160)); p.Fill(x + 3, 9, x + 3, 11, C(196, 120, 70)); }
            p.Fill(4, 12, 21, 12, Ink);                                // wire to the lamp
            p.Fill(17, 3, 23, 4, Ink); p.Fill(20, 5, 20, 20, Ink);     // lamp foot and arm
            p.Box(15, 20, 25, 25, C(117, 144, 140), Ink);              // shade
            p.Disc(20, 18, 2.2f, lit ? C(255, 236, 120) : C(130, 130, 120));
            if (lit) { p.Dot(19, 19, C(255, 255, 230)); }
        });

        /// <summary>A soft warm pool of light behind the lit lamp.</summary>
        public static Sprite Halo => Paint("halo", 40, 40, p =>
        {
            for (int y = 0; y < 40; y++) for (int x = 0; x < 40; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(19.5f, 19.5f)) / 19.5f;
                if (d < 1) p.Dot(x, y, C(255, 226, 140, (byte)(90 * (1 - d) * (1 - d))));
            }
        }, new Vector2(0.325f, 0.05f)); // centred on the lamp's bulb

        /// <summary>Mariam's display stand: three unsorted stones, or the quartz point on top with its label.</summary>
        public static Sprite Quartz(bool found) => Paint("quartz:" + found, 18, 30, p =>
        {
            p.Box(3, 0, 14, 12, C(158, 178, 164), Ink);                // plinth
            p.Fill(2, 12, 15, 13, Ink);
            p.Fill(5, 4, 12, 7, RoomArt.Cream); p.Fill(6, 5, 11, 6, RoomArt.Brass); // label plate
            if (!found)
            {
                p.Disc(5, 15.5f, 1.8f, C(236, 236, 228)); p.Disc(9, 15.5f, 1.8f, C(150, 210, 170)); p.Disc(13, 15.5f, 1.8f, C(220, 230, 245));
                return;
            }
            for (int y = 14; y < 29; y++)
            {
                int half = y < 24 ? 3 : 3 - (y - 24) * 3 / 5;
                for (int x = 9 - half; x <= 9 + half; x++)
                    p.Dot(x, y, x == 9 - half || x == 9 + half ? Ink : (x + y) % 4 == 0 ? RoomArt.Glint : C(205, 222, 240));
            }
            p.Dot(8, 26, Color.white); p.Dot(7, 20, Color.white);
        });

        /// <summary>Levani's map on the wall: mountains and a question mark, or the cave pinned in red.</summary>
        public static Sprite Map(bool pinned) => Paint("map:" + pinned, 34, 24, p =>
        {
            p.Box(0, 0, 33, 23, C(236, 220, 178), Ink);
            foreach (int x in new[] { 6, 15, 24 })
                for (int k = 0; k < 6; k++) p.Fill(x - k, 6 + 6 - k, x + k, 6 + 6 - k, k == 0 ? RoomArt.Cream : C(150, 140, 120));
            p.Fill(3, 4, 30, 4, C(120, 170, 200));                     // river
            if (!pinned)
            {
                p.Fill(26, 16, 29, 16, Ink); p.Fill(29, 17, 29, 18, Ink); p.Fill(27, 19, 29, 19, Ink); p.Dot(27, 14, Ink); // "?"
                return;
            }
            p.Disc(15, 8, 2.4f, Ink);                                  // the cave mouth under the middle peak
            p.Fill(15, 14, 15, 20, Ink); p.Disc(15, 20, 2.2f, C(220, 70, 70)); p.Dot(14, 21, Color.white); // red pin
        });
    }
}
