using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Hung = ChemistryGame.GlassTable.Metal;
using Piece = ChemistryGame.GlassTable.Piece;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Stuff = ChemistryGame.GlassTable.Stuff;

namespace ChemistryGame
{
    /// <summary>Phase 9.4 on the table's screen: the holder and its strips, wires with electrons in them, the lamp's light, and the double table that slides.</summary>
    public sealed partial class GlassBench
    {
        private static readonly Color Spark = new Color32(126, 226, 255, 255);
        private static bool Two => Table.wide;
        /// <summary>How far the view has slid along a double table, and where it goes.</summary>
        private float pan, goal; private Button left, right; private int half;
        private static float Far => Two ? GlassTable.Places * Step : 0;
        public bool Sliding => Mathf.Abs(pan - goal) > 2;

        // ------------------------------------------------------------ building

        private void Holder(View v, int at, float x)
        {
            var mid = new Vector2(x, Top + Height(Piece.Clips) / 2); v.ClipHalo = Art("ნაპირი", mid, GlassArt.Halo(Piece.Clips)); v.Clip = Art("დამჭერი", mid, GlassArt.Sprite(Piece.Clips));
        }
        private void Strips(View v, float x)
        {
            v.Strips = new Image[2]; v.Crusts = new Image[2]; for (int k = 0; k < 2; k++) { var mid = new Vector2(x + (k * 2 - 1) * 7 * S, Top + 23 * S); v.Strips[k] = Art("ფირფიტა", mid, GlassArt.Strip(Hung.Zinc)); v.Crusts[k] = Filled(Art("ახალი სპილენძი", mid, GlassArt.Crust(false))); }
        }
        private void Shining(View v, float x)
        {
            v.Rays = Box("ნათურის შუქი", new Vector2(x, Top + 27 * S), new Vector2(520, 420), Color.clear, DecorArt.Soft()); v.Bulb = Art("ანთებული ნათურა", new Vector2(x, Top + Height(Piece.Lamp) / 2), GlassArt.Bulb); v.Rays.enabled = v.Bulb.enabled = false;
        }
        private void HolderPad(View v, int at, float x)
        {
            v.ClipPad = PadOf("დამჭერის ხელი", new Vector2(140, 60)); v.ClipPad.anchoredPosition = new Vector2(x, Top + 45 * S);
            GlassHand.On(v.ClipPad.gameObject, e => Lift(e, Piece.Clips, null, at), Carry, Drop, () => { if (Table.Swap(at)) { Clink(1.3f); Juice.Bounce(v.Clip.transform); Say("გადატრიალდა", "მინუსი და პლუსი გაცვალე."); } else Say("დამჭერი", "თაროდან ფირფიტა აიღე და აქ ჩამოკიდე."); });
        }
        private void Sides()
        {
            if (!Two) return; Button Arrow(string sign, float edge, float to) { var b = LabUI.Button(scene.Stage, sign, () => { goal = to; Clink(1.2f); }, 76); b.name = edge < 0.5f ? "მარცხნივ" : "მარჯვნივ"; b.GetComponent<Image>().color = UiTokens.Gold; BenchScene.Ink(b, 30, 44); var r = (RectTransform)b.transform; r.anchorMin = r.anchorMax = r.pivot = new Vector2(edge, 1); r.sizeDelta = new Vector2(96, 64); r.anchoredPosition = new Vector2(edge < 0.5f ? 10 : -10, -8); return b; } // in the corners above, clear of the glassware
            foreach (var word in scene.Stage.GetComponentsInChildren<TMP_Text>()) if (word.transform.parent == scene.Stage) { var w = word.rectTransform; w.anchorMin = w.anchorMax = w.pivot = new Vector2(0, 1); w.anchoredPosition = new Vector2(118, -24); word.color = new Color32(96, 66, 50, 255); }
            left = Arrow("←", 0, 0); right = Arrow("→", 1, Far);
        }

        // ------------------------------------------------------------ every frame

        /// <summary>The view slides: by the arrows, when something is carried to its edge, and to where the guide points.</summary>
        private void Slide(float dt, float seen)
        {
            if (!Two) return; float was = pan;
            if (carrying && finger.y > -High / 2) { float side = finger.x - pan, edge = seen - 130; if (Mathf.Abs(side) > edge) goal = Mathf.Clamp(goal + Mathf.Sign(side) * 900 * dt, 0, Far); }
            pan = Juice.Calm ? goal : Mathf.MoveTowards(pan, goal, Mathf.Max(60, Mathf.Abs(goal - pan) * 7) * dt); if (carrying) finger.x += pan - was;
            if (left.gameObject.activeSelf != goal > 5) left.gameObject.SetActive(goal > 5); if (right.gameObject.activeSelf != goal < Far - 5) right.gameObject.SetActive(goal < Far - 5);
        }
        private void Toward(int at) { if (!Two || at < 0) return; float x = X(at); if (x - goal > 1.6f * Step) goal = Mathf.Min(Far, x - Step); else if (x - goal < -1.6f * Step) goal = Mathf.Max(0, x + Step); }
        /// <summary>Slides so that both ends of a move are seen, clear of the arrows.</summary>
        public void Show(int from, int to)
        {
            if (!Two || to < 0) return; if (from < 0) { Toward(to); return; } bool Out(int at) => Mathf.Abs(X(at) - goal) > 2.2f * Step; if (Out(from) || Out(to)) goal = Mathf.Clamp((X(from) + X(to)) / 2, 0, Far);
        }

        private void Metals(int i, float t)
        {
            var v = views[i]; var p = Table.places[i]; bool lifted = carrying && from == i && piece == Piece.Clips; v.Clip.enabled = p.clips; v.ClipHalo.enabled = p.clips && !lifted; v.Clip.color = lifted ? new Color(1, 1, 1, 0.3f) : Color.white; if (v.ClipPad.gameObject.activeSelf != p.clips) v.ClipPad.gameObject.SetActive(p.clips);
            for (int k = 0; k < 2; k++)
            {
                var one = k == 0 ? p.minus : p.plus; v.Strips[k].enabled = p.clips; bool grows = p.clips && p.coat > 0.05f && (one == Hung.Zinc || one == Hung.Key && k == 0); v.Crusts[k].enabled = grows; if (!p.clips) continue;
                v.Strips[k].sprite = GlassArt.Strip(one); float soot = one == Hung.Key ? p.rough * 0.6f : 0; v.Strips[k].color = new Color(1 - soot, 1 - soot, 1 - soot, lifted ? 0.3f : 1); if (!grows) continue;
                float part = Mathf.Clamp01(p.coat / (one == Hung.Key ? GlassTable.KeyEnough : GlassTable.CoatEnough)); v.Crusts[k].sprite = GlassArt.Crust(one == Hung.Key); v.Crusts[k].fillAmount = 0.25f + 0.75f * part; v.Crusts[k].color = new Color(1 - soot, 1 - soot, 1 - soot, lifted ? 0.2f : Mathf.Clamp01(0.3f + part));
            }
            float shine = Table.Shine(i); v.Bulb.enabled = v.Rays.enabled = p.vessel == Piece.Lamp && shine > 0.02f; if (!v.Bulb.enabled) return; float flicker = Juice.Calm ? 1 : 1 + 0.03f * Mathf.Sin(t * 13 + i); v.Bulb.color = new Color(1, 1, 1, Mathf.Clamp01(0.25f + shine * 0.9f)); v.Rays.color = new Color(1, 0.84f, 0.42f, (0.2f + 0.55f * shine) * (0.7f + 0.3f * dusk) * flicker);
        }
        /// <summary>Gas is coming off the rods of this beaker.</summary>
        private static float Splits(int i) { var p = Table.places[i]; return p.clips && p.vessel == Piece.Beaker && p.flow > 0.02f && p.mix.copper <= 0.3f && Table.Holds(i, Piece.Battery) ? p.flow : 0; }

        private static Vector2 Fixed(int at, int side) { var p = Table.places[at]; var f = GlassArt.Terminal(p.clips ? Piece.Clips : p.vessel) * S; return new Vector2(X(at) + side * f.x, Top + f.y); }
        private static Vector2[] Cord(int gap)
        {
            Vector2 a = Fixed(gap, 1), b = Fixed(gap + 1, -1); var way = new Vector2[9]; for (int k = 0; k < way.Length; k++) { float at = k / 8f; way[k] = Vector2.Lerp(a, b, at) + new Vector2(0, -22 * Mathf.Sin(at * Mathf.PI)); } return way;
        }
        /// <summary>The way back along the table: without it there is no circle. From the last piece to the first.</summary>
        private static Vector2[] Return(int a, int b)
        {
            Vector2 from = Fixed(b, 1), to = Fixed(a, -1); float low = Top - 16, right = X(b) + 24 * S, left = X(a) - 24 * S; return new[] { from, new Vector2(right - 10, from.y - 6), new Vector2(right, from.y - 18), new Vector2(right, low + 12), new Vector2(right - 12, low), new Vector2(left + 12, low), new Vector2(left, low + 12), new Vector2(left, to.y - 18), new Vector2(left + 10, to.y - 6), to };
        }
        private readonly System.Collections.Generic.List<Image> homes = new System.Collections.Generic.List<Image>();
        private void Returns()
        {
            for (int a = 0; a < Table.places.Length; a++)
            {
                int b = Table.Loop(a).to; if (b == a) continue; var way = Return(a, b); a = b;
                foreach (var (width, color) in new (float, Color)[] { (13f, RoomArt.Ink), (7f, new Color32(66, 112, 190, 255)), (2f, new Color32(164, 200, 246, 255)) }) for (int k = 1; k < way.Length; k++) SaltBench.Segment(tubes, way[k - 1], way[k], width, color);
            }
        }
        /// <summary>Electrons go from minus to plus: 1 is to the right through the wires above, -1 to the left.</summary>
        private static int Turn(int at) { if (Table.Holds(at, Piece.Battery)) return 1; var (a, b) = Table.Loop(at); for (int i = a; i <= b; i++) if (GlassTable.Push(Table.places[i]) > 0) return Table.places[i].minus is Hung.Zinc || Table.places[i].minus == Hung.Key && Table.places[i].plus != Hung.Zinc ? -1 : 1; return 1; }
        private void Circle(float t)
        {
            int used = 0; for (int a = 0; a < Table.places.Length; a++)
            {
                int b = Table.Loop(a).to; if (b == a) continue; if (Table.places[a].flow > 0.02f && tubes.gameObject.activeSelf)
                {
                    var way = Return(a, b); int turn = Turn(a), n = 6 * (b - a) + 2; for (int k = 0; k < n; k++) { if (used >= homes.Count) { var dot = Box("ელექტრონი", Vector2.zero, new Vector2(12, 12), Spark, WorkshopTable.Round); dot.transform.SetSiblingIndex(tubes.GetSiblingIndex() + 1); homes.Add(dot); } var one = homes[used++]; one.enabled = true; float at = Mathf.Repeat(t * 0.16f / (b - a) + k / (float)n, 1); one.rectTransform.anchoredPosition = Along(way, turn > 0 ? at : 1 - at); }
                }
                a = b;
            }
            for (; used < homes.Count; used++) homes[used].enabled = false;
        }
        private static Vector2[] Siphon(int gap)
        {
            bool from = Table.places[gap].clips; int a = from ? gap : gap + 1, b = from ? gap + 1 : gap; float x = X(a) + (from ? 12 : -12) * S, over = Top + 56 * S; return new[] { new Vector2(x, Top + 30 * S), new Vector2(x, over), new Vector2(X(b), over), new Vector2(X(b), Top + 30 * S) };
        }

        // ------------------------------------------------------------ the finger

        private bool HangOn(Stuff what, int at)
        {
            if (Table.Hang(what, at)) { Clink(0.9f); looked = -1; Juice.Bounce(views[at].Clip.transform); return true; }
            Say(GlassGuide.Name(what), Table.Find(Piece.Clips) < 0 ? "ჯერ ჭიქაზე დამჭერი დადგი." : "დამჭერზე ადგილი აღარ არის. აიღე და ისევ დადგი."); return false;
        }
        private void HangQuick(Stuff what)
        {
            if (!Lab.Has(what)) return; var tip = GlassGuide.Next(Table); int at = tip.Act == GlassGuide.Act.Hang && tip.Stuff == what ? tip.To : -1; for (int i = 0; i < Table.places.Length && at < 0; i++) if (Table.places[i].clips && (Table.places[i].minus == Hung.None || Table.places[i].plus == Hung.None)) at = i;
            if (HangOn(what, at)) GameSaveManager.Instance.Commit();
        }
        private static string About(int at) => Table.places[at].vessel == Piece.Battery ? Table.places[at].flow > 0.02f ? "ელექტრონებს წრეზე ატარებს." : "სადენით შეაერთე და დენს მისცემს." : Table.Shine(at) > 0.02f ? "დენი გადის. ელექტრონები სადენში გარბიან." : Table.Loop(at).from == Table.Loop(at).to ? "სადენით შეაერთე: დააჭირე +." : "ბნელა: სადღაც წრე გაწყვეტილია.";
    }
}
