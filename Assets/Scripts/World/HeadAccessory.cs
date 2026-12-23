using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// What a classmate or the player wears on their head. The student sheet has a facing in each row, and in its second column the
    /// head is a pixel higher, so hats follow the head and glasses are drawn on the very pixels of the eyes.
    /// </summary>
    public sealed class HeadAccessory : MonoBehaviour
    {
        private const int Cell = 32, Density = 8;
        private SpriteRenderer body, art;
        private Vector2 offset;
        private Color32 rim;
        private bool face;

        public static void Attach(Transform root, SpriteRenderer body, string id)
        {
            bool face = id == "giorgi" || id == "levani"; var offset = Vector2.zero;
            var sprite = face ? null : Hat(id, out offset);
            if (!face && sprite == null) return;
            var art = LaboratoryArt.Draw(root, "აქსესუარი", offset, sprite, 1);
            var self = art.gameObject.AddComponent<HeadAccessory>();
            self.body = body; self.art = art; self.offset = offset; self.face = face;
            self.rim = id == "giorgi" ? new Color32(50, 44, 52, 255) : new Color32(200, 160, 70, 255);
        }

        private void LateUpdate()
        {
            if (body.sprite == null) return;
            if (face) Glasses(art, body.sprite, rim, false); else art.transform.localPosition = offset + Lift(body.sprite);
        }

        /// <summary>How far this frame's head is above its usual place.</summary>
        public static Vector2 Lift(Sprite frame) => new Vector2(0, (int)frame.rect.x / Cell == 1 ? 1f / Density : 0);

        /// <summary>Puts glasses, or goggles with a strap, on the eyes of this frame; from behind there is nothing to see.</summary>
        public static void Glasses(SpriteRenderer art, Sprite frame, Color32 rim, bool strap)
        {
            int row = (int)(frame.texture.height - frame.rect.yMax) / Cell; // from the front, turning to their left, clockwise
            art.enabled = row <= 2 || row >= 6; if (!art.enabled) return;
            art.flipX = row >= 6; art.transform.localPosition = Lift(frame); art.transform.localScale = Vector3.one;
            int turn = row >= 6 ? 8 - row : row; // 0 front, 1 half turned, 2 side
            art.sprite = DecorArt.Paint("glasses:" + turn + strap + rim, Cell, Cell, p =>
            {
                // Rows are counted from the top in the sheet and from the bottom here: the eyes are 15 and 16 there.
                void Fill(int x0, int x1, int y, Color32 c) { for (int x = x0; x <= x1; x++) p.Dot(x, Cell - 1 - y, c); }
                var lens = new Color32(150, 214, 234, 255);
                if (turn == 2)
                {
                    Fill(17, 17, 15, lens); Fill(17, 17, 16, lens); Fill(17, 18, 14, rim); Fill(strap ? 12 : 14, 16, 15, rim); if (strap) Fill(17, 18, 17, rim);
                    return;
                }
                foreach (int eye in new[] { 13 + turn, 17 + turn })
                {
                    int white = eye == 13 + turn ? eye : eye + 1; Fill(white, white, 15, lens); Fill(white, white, 16, lens);
                    Fill(eye, eye + 1, 14, rim); if (strap) Fill(eye, eye + 1, 17, rim);
                }
                Fill(15 + turn, 16 + turn, 15, rim); Fill(12, 12 + turn, 15, rim); if (turn == 0) Fill(19, 19, 15, rim);
            }, Density, new Vector2(frame.pivot.x / Cell, frame.pivot.y / Cell));
        }

        private static readonly Color32 Ink = new Color32(38, 26, 32, 255);
        private static Color32 C(byte r, byte g, byte b) => new Color32(r, g, b, 255);
        /// <summary>A small hat so classmates read apart in the world; null when they have none.</summary>
        private static Sprite Hat(string id, out Vector2 offset)
        {
            offset = Vector2.zero;
            switch (id)
            {
                case "nika": offset = new Vector2(0, 1.74f); return DecorArt.Paint("acc:cap", 18, 7, p => { p.Fill(1, 0, 13, 6, Ink); p.Fill(2, 1, 12, 5, C(210, 80, 70)); p.Fill(2, 5, 12, 5, C(236, 120, 100)); p.Fill(11, 0, 17, 2, Ink); p.Fill(12, 1, 16, 1, C(180, 60, 56)); }, 16, new Vector2(0.45f, 0.5f));
                case "mariam": offset = new Vector2(0.38f, 1.78f); return DecorArt.Paint("acc:bow", 9, 6, p => { p.Fill(0, 0, 8, 5, Ink); p.Fill(1, 1, 3, 4, C(240, 120, 140)); p.Fill(5, 1, 7, 4, C(240, 120, 140)); p.Fill(4, 2, 4, 3, C(200, 80, 100)); }, 16, new Vector2(0.5f, 0.5f));
                case "ana": offset = new Vector2(-0.05f, 1.86f); return DecorArt.Paint("acc:beret", 16, 6, p => { p.Fill(1, 0, 14, 4, Ink); p.Fill(2, 1, 13, 3, C(150, 110, 200)); p.Fill(0, 1, 2, 2, Ink); p.Fill(7, 5, 8, 5, Ink); }, 16, new Vector2(0.5f, 0.5f));
                case "luka": offset = new Vector2(0, 1.5f); return DecorArt.Paint("acc:band", 16, 3, p => { p.Fill(0, 0, 15, 2, Ink); p.Fill(1, 1, 14, 1, C(220, 70, 70)); }, 16, new Vector2(0.5f, 0.5f));
                case "ketevan": offset = new Vector2(0, 1.56f); return DecorArt.Paint("acc:goggles", 16, 5, p => { p.Fill(0, 1, 15, 3, Ink); p.Fill(1, 0, 6, 4, Ink); p.Fill(9, 0, 14, 4, Ink); p.Fill(2, 1, 5, 3, C(130, 210, 230)); p.Fill(10, 1, 13, 3, C(130, 210, 230)); }, 16, new Vector2(0.5f, 0.5f));
                default: return null;
            }
        }
    }
}
