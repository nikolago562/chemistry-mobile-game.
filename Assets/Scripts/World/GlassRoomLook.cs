using UnityEngine;
using Kind = ChemistryGame.GlassLook.Kind;
using Recipe = ChemistryGame.GlassTable.Recipe;

namespace ChemistryGame
{
    /// <summary>Phase 9.7: what the player chose for the lab, and the second room behind the side wall. The room that was left goes dark; flames, glass and the stove still glow there.</summary>
    public sealed partial class GlassRoom
    {
        /// <summary>The wall between the rooms, and how far the second one reaches.</summary>
        public const float Between = 7.25f, Right = 15.5f;
        private const float Centre = 11.5f, Top = SchoolAreas.BackWall, PassTop = 1.9f, PassLow = -1.7f;
        public static float Extra => Look.wing ? Right - GlassLab.HalfWidth : 0;
        public static GlassLook Look => Lab.look;
        /// <summary>Where things hang, and where they stand, in the room.</summary>
        public static readonly Vector2[] HookAt = { new Vector2(-5.65f, Top + 2.45f), new Vector2(2.6f, Top + 2.3f), new Vector2(5.85f, Top + 2.3f), new Vector2(8.85f, Top + 2.35f), new Vector2(10.15f, Top + 2.35f) };
        public static readonly Vector2[] CornerAt = { new Vector2(-6.4f, -2.8f), new Vector2(3.2f, 4.2f), new Vector2(8.4f, -2.8f), new Vector2(14.9f, -2.8f) };
        private static readonly Vector2 CabinetAt = new Vector2(9.7f, 4.1f), StoveAt = new Vector2(14.3f, 4);
        private static readonly float[][] LightX = { new[] { -4.3f, 1.45f, 6.62f }, new[] { 7.9f, 11.2f } };

        /// <summary>The room that is lit whatever the player does, while it is being changed: 0 or 1; 2 lights both, -1 neither.</summary>
        public int Lit = -1;
        private readonly SpriteRenderer[] walls = new SpriteRenderer[2], floors = new SpriteRenderer[2], rugs = new SpriteRenderer[2], garlands = new SpriteRenderer[2], shade = new SpriteRenderer[2], sparks = new SpriteRenderer[2];
        private readonly SpriteRenderer[][] lights = new SpriteRenderer[2][], glows = new SpriteRenderer[2][];
        private readonly SpriteRenderer[] hooks = new SpriteRenderer[GlassLook.Hooks], neon = new SpriteRenderer[GlassLook.Hooks], corners = new SpriteRenderer[GlassLook.Corners], marks = new SpriteRenderer[GlassLook.Hooks + GlassLook.Corners];
        private readonly Collider2D[] feet = new Collider2D[GlassLook.Corners]; private readonly SpriteRenderer[] made = new SpriteRenderer[GlassTable.Recipes];
        private SpriteRenderer fire, fireGlow; private GameObject side; private int seenLook = -1, clockHour = -1; private bool winged; private readonly float[] dark = new float[2];
        public static float[] Lamps(int at) => LightX[at];
        /// <summary>How dark each room is, 0 to 1; for checks.</summary>
        public float Dark(int at) => dark[at];
        public static int RoomAt(float x) => Look.wing && x > Between ? 1 : 0;
        public static int RoomOf(int table) => RoomAt(Lab.stands[table].x);

        private SpriteRenderer Paint(string name, Vector2 at, int order, Sprite sprite = null) => LaboratoryArt.Draw(room, name, at, sprite, order);

        private void BuildLook()
        {
            walls[0] = room.Find("კედელი").GetComponent<SpriteRenderer>(); floors[0] = room.Find("იატაკი").GetComponent<SpriteRenderer>(); Shared(0, 0, GlassLab.HalfWidth * 2); Side(); if (Look.wing) Wing(); Show(); BuildSky();
        }

        /// <summary>What both rooms have.</summary>
        private void Shared(int at, float middle, float wide)
        {
            rugs[at] = Paint("ხალიჩა", new Vector2(middle, -1.7f), -298); garlands[at] = Paint("გირლანდა", new Vector2(middle, Top + 3.95f), -289); sparks[at] = Paint("გირლანდის შუქი", new Vector2(middle, Top + 3.95f), 12);
            lights[at] = new SpriteRenderer[LightX[at].Length]; glows[at] = new SpriteRenderer[LightX[at].Length];
            for (int i = 0; i < LightX[at].Length; i++) { var p = new Vector2(LightX[at][i], Top + 2.4f); lights[at][i] = Paint("ლამპარი", p, -287); glows[at][i] = LabAtmosphere.Instance?.AddGlowRenderer(room, p + new Vector2(0, -0.6f), Color.white, 4, false); }
            for (int i = 0; i < HookAt.Length; i++) if (GlassLook.RoomOf(Kind.Hang, i) == at) { hooks[i] = Paint("კედელზე", HookAt[i], -286); neon[i] = Paint("კედელზე ანათებს", HookAt[i], 12); marks[i] = Paint("აქ დაკიდე", HookAt[i], 13); }
            for (int i = 0; i < CornerAt.Length; i++) if (GlassLook.RoomOf(Kind.Stand, i) == at)
            {
                var p = CornerAt[i]; corners[i] = Paint("კუთხეში", p, Order(p.y)); marks[GlassLook.Hooks + i] = Paint("აქ დადგი", p + new Vector2(0, 0.7f), 13);
                var foot = new GameObject("კუთხის საზღვარი", typeof(BoxCollider2D)); foot.transform.SetParent(room, false); foot.transform.localPosition = p + new Vector2(0, 0.2f); var box = foot.GetComponent<BoxCollider2D>(); box.size = new Vector2(0.7f, 0.4f); feet[i] = box;
            }
            shade[at] = Paint("სიბნელე", new Vector2(at == 0 ? (Between - GlassLab.HalfWidth - 0.5f) / 2 : (Between + Right + 0.5f) / 2, 3), 11, DecorArt.Square()); shade[at].transform.localScale = new Vector3((at == 0 ? Between + GlassLab.HalfWidth + 0.5f : Right + 0.5f - Between) * 16, 13.4f * 16, 1); shade[at].color = Color.clear;
        }

        /// <summary>The side wall: whole, or with a passage in it.</summary>
        private void Side()
        {
            if (side != null) Destroy(side); side = new GameObject("გვერდითი კედელი"); side.transform.SetParent(room, false); winged = Look.wing; const float front = -3.4f, high = Top + 4;
            void Part(float low, float up) { SchoolAreas.Solid(side.transform, new Vector2(Between, (low + up) / 2), new Vector2(0.5f, up - low)); RoomArt.Edge(side.transform, new Vector2(0.5f, up - low), new Vector2(Between, (low + up) / 2)); }
            if (!winged) { Part(front, high); return; } Part(PassTop, high); Part(front, PassLow);
            LaboratoryArt.Draw(side.transform, "ბოძი", new Vector2(Between, PassTop), LookArt.Post, Order(PassTop)); LaboratoryArt.Draw(side.transform, "ბოძი", new Vector2(Between, PassLow - 0.9f), LookArt.Post, Order(PassLow - 0.9f));
        }

        private void Wing()
        {
            const float front = -3.4f; float low = front + 0.25f, up = Top + 0.5f;
            floors[1] = Paint("მეორე იატაკი", new Vector2((7 + Right) / 2, (low + up) / 2), -300); floors[1].drawMode = SpriteDrawMode.Tiled; floors[1].sprite = LookArt.Floor(0); floors[1].size = new Vector2(Right - 7, up - low);
            var foot = Paint("კედლის ჩრდილი", new Vector2(Centre, Top - 0.35f), -299, AcademyArt.Shadow); foot.transform.localScale = new Vector3(4, 1.4f, 1);
            walls[1] = Paint("მეორე კედელი", new Vector2(Centre, Top), -290); walls[1].drawMode = SpriteDrawMode.Tiled; walls[1].sprite = LookArt.Wall(0); walls[1].size = new Vector2(8, 4);
            SchoolAreas.Solid(room, new Vector2(Centre, Top + 0.15f), new Vector2(9, 0.3f)); SchoolAreas.Solid(room, new Vector2(Centre, front), new Vector2(9, 0.5f)); SchoolAreas.Solid(room, new Vector2(Right + 0.25f, 0), new Vector2(0.5f, 14));
            RoomArt.Edge(room, new Vector2(9, 0.5f), new Vector2(Centre, front)); RoomArt.Edge(room, new Vector2(0.5f, Top + 4 - front), new Vector2(Right + 0.25f, (Top + 4 + front) / 2));
            Shared(1, Centre, 8); LabAtmosphere.Instance?.AddWindow(room, new Vector2(12.45f, Top + 2.4f), new Vector2(1.5f, 1.5f));
            Stand("კოლექცია", CabinetAt, LookArt.Cabinet, new Vector2(3.7f, 0.6f)); for (int i = 1; i < made.Length; i++) { made[i] = Paint("რაც გაკეთდა", CabinetAt + LookArt.Cell(i - 1), Order(CabinetAt.y) + 1, GlassArt.Good((Recipe)i)); made[i].transform.localScale = Vector3.one * 0.56f; }
            Stand("ღუმელი", StoveAt, LookArt.Stove, new Vector2(1.9f, 0.7f)); fire = Paint("ღუმელის ცეცხლი", StoveAt + new Vector2(0, 16f / LabFixtures.PixelsPerUnit), 12, LookArt.StoveFire(0)); fireGlow = Paint("ღუმელის შუქი", StoveAt + new Vector2(0, 0.8f), 12, DecorArt.Soft()); fireGlow.transform.localScale = new Vector3(3.4f, 2.6f, 1);
        }

        /// <summary>After the second room is bought.</summary>
        public void Open()
        {
            Side(); if (walls[1] == null) Wing(); seenLook = -1; Show(); for (int i = 0; i < views.Count; i++) Place(i, new Vector2(Lab.stands[i].x, Lab.stands[i].y), true); StepOut(); Physics2D.SyncTransforms(); if (Inside) game.Areas.Limit(Area);
        }

        /// <summary>Draws everything as it is chosen or tried on.</summary>
        private void Show()
        {
            var look = Look; seenLook = look.Version;
            for (int at = 0; at < 2; at++)
            {
                if (walls[at] == null) continue; walls[at].sprite = LookArt.Wall(look.Shown(Kind.Wall, at)); floors[at].sprite = LookArt.Floor(look.Shown(Kind.Floor, at)); rugs[at].sprite = LookArt.Rug(look.Shown(Kind.Rug, at));
                int hung = look.Shown(Kind.Garland, at), light = look.Shown(Kind.Light, at); garlands[at].sprite = hung == 0 ? null : LookArt.Garland(hung, at == 0 ? 336 : 192); sparks[at].sprite = hung == 4 ? garlands[at].sprite : null;
                var glow = LookArt.Glow(light); foreach (var one in lights[at]) one.sprite = LookArt.Light(light); foreach (var one in glows[at]) if (one != null) one.color = new Color(glow.r, glow.g, glow.b, one.color.a);
            }
            for (int i = 0; i < hooks.Length; i++) if (hooks[i] != null) { int one = look.Shown(Kind.Hang, i); hooks[i].sprite = one == 0 ? null : LookArt.Hang(one, clockHour < 0 ? 10 : clockHour); neon[i].sprite = one == 9 ? hooks[i].sprite : null; }
            for (int i = 0; i < corners.Length; i++) if (corners[i] != null) { int one = look.Shown(Kind.Stand, i); corners[i].sprite = one == 0 ? null : LookArt.Stand(one); feet[i].enabled = one > 0; }
            for (int i = 0; i < views.Count && i < Lab.stands.Count; i++) views[i].Wood.sprite = GlassArt.Room(views[i].Vessels.Length > GlassTable.Places, look.Shown(Kind.Wood, i));
        }

        /// <summary>Shows where things can be put; null: nowhere.</summary>
        public void Mark(Kind? kind, int chosen)
        {
            for (int i = 0; i < marks.Length; i++) if (marks[i] != null)
            {
                // Beside what is already there, so that it does not cover it.
                bool hang = i < GlassLook.Hooks; int at = hang ? i : i - GlassLook.Hooks; var of = hang ? Kind.Hang : Kind.Stand; bool taken = Look.Shown(of, at) > 0;
                marks[i].sprite = kind == of ? LookArt.Mark(chosen == at) : null; marks[i].transform.localScale = Vector3.one * (taken ? 0.62f : 1); marks[i].transform.localPosition = (hang ? HookAt[at] : CornerAt[at] + new Vector2(0, 0.7f)) + (taken ? new Vector2(0.45f, hang ? -0.5f : -0.6f) : Vector2.zero);
            }
        }

        private void Looks(float dt)
        {
            int now = Mathf.FloorToInt(Data.saltLab.Hour) % 12; if (now != clockHour) { clockHour = now; seenLook = -1; } if (winged != Look.wing) Open(); else if (seenLook != Look.Version) Show();
            int here = Lit >= 0 ? Lit : GlassMove.Current != null ? 2 : RoomAt(Local(game.player.transform.position).x); float calm = Juice.Calm ? 0 : Mathf.Sin(Time.time * 9) * 0.06f;
            for (int at = 0; at < 2; at++) { if (shade[at] == null) continue; dark[at] = Mathf.MoveTowards(dark[at], Look.wing && here < 2 && here != at ? 1 : 0, Inside ? dt * 2.2f : 1); shade[at].color = new Color(0.05f, 0.04f, 0.13f, dark[at] * 0.74f); sparks[at].color = new Color(1, 1, 1, dark[at] * 0.7f); }
            for (int i = 0; i < neon.Length; i++) if (neon[i] != null) neon[i].color = new Color(1, 1, 1, dark[GlassLook.RoomOf(Kind.Hang, i)] * 0.8f);
            for (int i = 0; i < views.Count && i < Lab.stands.Count; i++) Shine(views[i], dark[RoomOf(i)]);
            Skies(); if (fire == null) return; fire.sprite = LookArt.StoveFire(Juice.Calm ? 0 : (int)(Time.time * 6) % 3); fireGlow.color = new Color(1, 0.6f, 0.28f, 0.2f + 0.16f * LabAtmosphere.Evening + 0.12f * dark[1] + calm * 0.5f);
            for (int i = 1; i < made.Length; i++) made[i].color = Lab.Made((Recipe)i) > 0 ? Color.white : new Color(0.1f, 0.05f, 0.08f, 0.42f);
        }
        /// <summary>What is seen of a table in the dark: its flames, and a faint shine on the glass.</summary>
        private static void Shine(View v, float dark)
        {
            v.Glow.sortingOrder = dark > 0.01f ? 12 : 10;
            for (int p = 0; p < v.Vessels.Length; p++) { var ghost = v.Ghosts[p]; ghost.enabled = dark > 0.01f && v.Vessels[p].sprite != null; if (ghost.enabled) { ghost.sprite = v.Vessels[p].sprite; ghost.transform.localPosition = v.Vessels[p].transform.localPosition; ghost.color = new Color(0.62f, 0.9f, 1, dark * 0.42f); } var spark = v.Sparks[p]; spark.enabled = dark > 0.01f && v.Flames[p].enabled; if (spark.enabled) { spark.sprite = v.Flames[p].sprite; spark.transform.localPosition = v.Flames[p].transform.localPosition; spark.color = new Color(1, 1, 1, dark); } }
        }
    }
}
