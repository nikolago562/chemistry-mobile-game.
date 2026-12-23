using System;
using UnityEngine;
using UnityEngine.UI;
using Room = ChemistryGame.SaltRooms.Room;

namespace ChemistryGame
{
    /// <summary>
    /// A finger drawing. In the art room clear liquids change the colour of cabbage paper: lemon turns it pink, baking soda blue and
    /// washing soda green. On the blackboard chalk draws both halves at once, and vinegar fizzes it away (CaCO3 + acid → CO2).
    /// </summary>
    public sealed class DrawBoard : MonoBehaviour
    {
        public static DrawBoard Current { get; private set; }
        private const int W = SaltRooms.Wide, H = SaltRooms.High;
        private const float Cell = 27;
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        private static readonly Color32[] Papers = { new Color32(146, 104, 178, 255), new Color32(240, 104, 140, 255), new Color32(86, 128, 214, 255), new Color32(74, 172, 128, 255) };
        private static readonly Color32 Slate = new Color32(52, 92, 78, 255);
        private static Color32 Ink(bool chalk, int paint) => !chalk ? Papers[paint] : paint == 0 ? Slate : SaltProducts.Colours[paint - 1];

        private BenchScene scene;
        private RectTransform board, sheet;
        private Texture2D canvas;
        private readonly Color[] shown = new Color[W * H];
        private readonly char[] cells = new char[W * H];
        private Room room;
        private Action<int> kept;
        private int paint = 1, tried;
        private bool Chalk => room == Room.Lessons;
        public string Cells => new string(cells);

        public static DrawBoard Open(Room room, Action<int> kept)
        {
            if (Current != null) return Current;
            var scene = BenchScene.Open(room == Room.Lessons ? "კლასის დაფა" : "ფერმცვლელი ნახატი", null);
            var self = scene.Window.gameObject.AddComponent<DrawBoard>();
            self.scene = scene; self.room = room; self.kept = kept; Current = self;
            scene.Window.Closed += () => { if (Current == self) Current = null; };
            self.Build();
            return self;
        }
        public void Close() => scene.Window.Close();
        private void OnDestroy() => Destroy(canvas); // the window still draws while it closes

        private void Build()
        {
            board = (RectTransform)LabUI.Object(scene.Stage, "დაფა").transform;
            board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = new Vector2(1000, 440);
            var size = new Vector2(W, H) * Cell;
            ReactionWorkbench.Rect(board, "ჩარჩო", Vector2.zero, size + Vector2.one * 36, RoomArt.Ink); ReactionWorkbench.Rect(board, "ჩარჩო", Vector2.zero, size + Vector2.one * 26, new Color32(150, 104, 60, 255));
            canvas = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            var art = LabUI.Object(board, "ფურცელი", typeof(RawImage), typeof(ValveBench.Slide));
            sheet = (RectTransform)art.transform; sheet.anchorMin = sheet.anchorMax = new Vector2(0.5f, 0.5f); sheet.sizeDelta = size;
            art.GetComponent<RawImage>().texture = canvas;
            art.GetComponent<ValveBench.Slide>().Moved = e =>
            {
                if (Find(e.position - e.delta, e.pressEventCamera, out var from) && Find(e.position, e.pressEventCamera, out var to)) Stroke(from, to);
            };
            bool old = Chalk && SaltRooms.Drawn(Lab.rooms.board);
            for (int i = 0; i < cells.Length; i++) { cells[i] = old ? Lab.rooms.board[i] : '0'; shown[i] = Ink(Chalk, cells[i] - '0'); }
            Say(Chalk ? "ერთ მხარეს დახატე!" : "ფურცელს თითი გაუსვი!", Chalk ? "მეორე მხარე თვითონ გაჩნდება." : "სამივე გამჭვირვალე სითხე სცადე.");
            Tray();
        }

        private bool Find(Vector2 screen, Camera camera, out Vector2 cell)
        {
            bool ok = RectTransformUtility.ScreenPointToLocalPointInRectangle(sheet, screen, camera, out var at);
            cell = new Vector2(at.x / Cell + W / 2f, at.y / Cell + H / 2f);
            return ok;
        }

        private void Tray()
        {
            Ui.Clear(scene.Tray);
            string[] names = Chalk ? new[] { "ვარდისფერი", "ცისფერი", "ყვითელი" } : new[] { "ლიმონი", "სოდა", "სარეცხი სოდა" };
            for (int i = 1; i <= 3; i++)
            {
                int pick = i;
                Put(names[i - 1], Chalk ? ProductBench.PieceSprite(SaltMakes.Kind.Chalk, i - 1) : Glassware.Get(GlassShape.Erlenmeyer, new Color32(206, 230, 240, 255), 0.5f), () => Pick(pick), paint == i);
            }
            Put(Chalk ? "ძმარი" : "ახალი ფურცელი", Chalk ? Glassware.Get(GlassShape.Round, new Color32(238, 214, 160, 255), 0.5f) : PaperSprite, Wipe, false);
            if (SaltRooms.Drawn(Cells)) Put(Chalk ? "მზადაა" : "ჩამოვკიდოთ", LabSchool.PictureSprite(1), Keep, true);

            void Put(string name, Sprite sprite, Action tap, bool on)
            {
                var tile = SaltBench.Tile(scene, name, sprite, Color.white, tap, _ => tap(), _ => { });
                if (on) tile.GetComponent<Image>().color = UiTokens.LightSage;
            }
        }
        private static Sprite PaperSprite => DecorArt.Paint("draw_paper", 20, 16, p => p.Box(0, 0, 19, 15, Papers[0], RoomArt.Ink), LabFixtures.PixelsPerUnit);

        public void Pick(int colour) { paint = colour; Tray(); }

        /// <summary>From one point to another, in cells from the lower left.</summary>
        public void Stroke(Vector2 from, Vector2 to)
        {
            bool ready = SaltRooms.Drawn(Cells), changed = false;
            int steps = Mathf.CeilToInt(Vector2.Distance(from, to) * 2);
            for (int s = 0; s <= steps; s++)
            {
                var at = steps == 0 ? to : Vector2.Lerp(from, to, (float)s / steps);
                changed |= Dab(Mathf.FloorToInt(at.x), Mathf.FloorToInt(at.y));
            }
            if (!changed) return;
            if (Audible) { if (Chalk) AmbientAudio.Instance?.Clink(1.5f); else AmbientAudio.Instance?.Drop(0.9f + 0.15f * paint); }
            if (!Chalk && (tried & 1 << paint) == 0)
            {
                tried |= 1 << paint;
                if (paint == 1) Say("ვარდისფერი!", "ლიმონი მჟავეა."); else if (paint == 2) Say("ლურჯი!", "სოდა მჟავას საპირისპიროა."); else Say("მწვანე!", "სარეცხი სოდა უფრო ძლიერია.");
            }
            if (ready != SaltRooms.Drawn(Cells)) Tray();
        }
        private bool Dab(int x, int y)
        {
            if (x < 0 || y < 0 || x >= W || y >= H) return false;
            char mark = (char)('0' + paint); int i = y * W + x, twin = y * W + W - 1 - x;
            bool changed = cells[i] != mark;
            cells[i] = mark; if (Chalk) cells[twin] = mark;
            return changed;
        }

        public void Wipe()
        {
            if (Chalk) for (int i = 0; i < cells.Length; i += 3) if (cells[i] != '0')
                UIFx.Bubble(board, new Vector2(i % W - W / 2f, i / W - H / 2f) * Cell, 12, new Color(1, 1, 1, 0.8f), new Vector2(0, 60 + i % 5 * 12), 0.8f);
            if (Chalk && SaltRooms.Drawn(Cells)) { Say("ცარცი შიშინებს და ქრება!", "ძმარი ცარცს აირად აქცევს."); if (Audible) AmbientAudio.Instance?.Splash(); }
            for (int i = 0; i < cells.Length; i++) cells[i] = '0';
            Tray();
        }

        public void Keep()
        {
            if (!Lab.rooms.Keep(Lab, room, Cells, out int coins)) return;
            Close(); kept?.Invoke(coins);
        }

        private static bool Audible => !GameSaveManager.Instance.Data.effectsOff;
        private void Say(string head, string why) { scene.Headline.text = head; scene.Detail.text = why; }

        private void Update()
        {
            var area = scene.Stage.rect; board.localScale = Vector3.one * Mathf.Min(area.width / 1000, area.height / 440);
            // The paper takes a moment to change; chalk is there at once.
            float ease = Chalk ? 1 : 1 - Mathf.Exp(-7 * Time.unscaledDeltaTime);
            for (int i = 0; i < shown.Length; i++) shown[i] = Color.Lerp(shown[i], Ink(Chalk, cells[i] - '0'), ease);
            canvas.SetPixels(shown); canvas.Apply(false);
        }

        /// <summary>A kept drawing in its frame, for the wall.</summary>
        public static Sprite Framed(string cells, bool chalk, int scale)
        {
            bool drawn = SaltRooms.Drawn(cells);
            return DecorArt.Paint("drawing_" + chalk + scale + (drawn ? cells : ""), W * scale + 6, H * scale + 6, p =>
            {
                p.Box(0, 0, p.W - 1, p.H - 1, new Color32(150, 104, 60, 255), RoomArt.Ink);
                p.Fill(3, 3, p.W - 4, p.H - 4, chalk ? Slate : RoomArt.Cream);
                if (!drawn) return;
                for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) p.Fill(3 + x * scale, 3 + y * scale, 2 + (x + 1) * scale, 2 + (y + 1) * scale, Ink(chalk, cells[y * W + x] - '0'));
            }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));
        }
    }
}
