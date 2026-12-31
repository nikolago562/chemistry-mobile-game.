using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// Soap bubbles: hold to blow, let go before the film gets too thin. A thinning film loses its colours and trembles first, as a real one
    /// does before it bursts; sugar holds the water in it, so sweet bubbles grow bigger. A burst costs only the breath.
    /// </summary>
    public sealed class BubbleBench : MonoBehaviour
    {
        public static BubbleBench Current { get; private set; }
        private const float Speed = 0.34f, Least = 0.12f;
        private static readonly Vector2 WandAt = new Vector2(0, -170);
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        private static SaltRooms Rooms => Lab.rooms;

        private BenchScene scene;
        private RectTransform board;
        private Image bubble, dish;
        private Action<int> freed;
        private float size, limit;
        private bool blowing, sweet;
        private int coins;
        /// <summary>How big it is now and when it will burst, 0 to about 1.3.</summary>
        public float Size => size;
        public float Limit => limit;
        public static int Centimetres(float size) => Mathf.RoundToInt(4 + 26 * size);

        public static BubbleBench Open(Action<int> freed)
        {
            if (Current != null) return Current;
            var scene = BenchScene.Open("საპნის ბუშტები", null);
            var self = scene.Window.gameObject.AddComponent<BubbleBench>();
            self.scene = scene; self.freed = freed; Current = self;
            scene.Window.Closed += () => { if (Current == self) Current = null; freed?.Invoke(self.coins); };
            self.Build();
            return self;
        }
        public void Close() => scene.Window.Close();

        private void Build()
        {
            board = (RectTransform)LabUI.Object(scene.Stage, "დაფა").transform;
            board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = new Vector2(1000, 440);
            scene.Stage.gameObject.AddComponent<RectMask2D>();
            dish = ReactionWorkbench.Rect(board, "ჯამი", new Vector2(-250, -165), new Vector2(190, 86), Color.white, DishSprite(false));
            ReactionWorkbench.Rect(board, "რგოლი", WandAt + new Vector2(0, -20), new Vector2(66, 120), Color.white, WandSprite).preserveAspect = true;
            bubble = ReactionWorkbench.Rect(board, "ბუშტი", WandAt, Vector2.zero, Color.white, BubbleSprite);
            // Anywhere on the stage blows, so a thumb never covers the bubble.
            var pad = ReactionWorkbench.Rect(board, "შეხება", Vector2.zero, new Vector2(1600, 440), new Color(1, 1, 1, 0.004f));
            pad.raycastTarget = true; pad.gameObject.AddComponent<Press>().Bench = this;
            Tray(); Hint();
        }
        private void Hint()
        {
            if (Rooms.breaths > 0) Say("დააჭირე და ბერე!", "აუშვი, სანამ გასკდება.");
            else Say(Rooms.CanUse(Lab, SaltRooms.Room.Wash) ? "საპონი წყალში ჩააგდე!" : "საპონი გათავდა", Rooms.CanUse(Lab, SaltRooms.Room.Wash) ? "" : Lab.makes.Taught(SaltMakes.Kind.Soap) ? "კიდევ ერთი ნაჭერი გააკეთე და მოიტანე." : "ლაშას ერთი ლუფა მოუტანე, საპონს ის მოგცემს.");
        }

        private void Tray()
        {
            Ui.Clear(scene.Tray); dish.sprite = DishSprite(Rooms.breaths > 0);
            if (Rooms.breaths == 0 && Rooms.CanUse(Lab, SaltRooms.Room.Wash)) Put("საპონი", ProductBench.PieceSprite(SaltMakes.Kind.Soap, 0), Lather);
            if (Rooms.breaths > 0 && !sweet) Put("შაქარი", SugarSprite, Sweeten);
            Put("მზადაა", BubbleSprite, Close);
            void Put(string name, Sprite sprite, Action tap) => SaltBench.Tile(scene, name, sprite, Color.white, tap, _ => tap(), _ => { });
        }

        public void Lather()
        {
            if (!Rooms.Lather(Lab)) return;
            Save(); if (Audible) AmbientAudio.Instance?.Splash();
            Tray(); Hint();
        }
        public void Sweeten()
        {
            if (sweet || Rooms.breaths == 0) return;
            sweet = true; Tray(); Say("შაქარი წყალს აკავებს!", "ახლა ბუშტი უფრო დიდი გაიზრდება.");
        }

        public void Blow()
        {
            if (blowing) return;
            if (!Rooms.Blow()) { Hint(); return; }
            blowing = true; size = Least; limit = UnityEngine.Random.Range(0.55f, 1f) + (sweet ? 0.3f : 0);
            Say("იზრდება…", "");
        }

        public void Release()
        {
            if (!blowing) return;
            blowing = false;
            int wide = Centimetres(size), before = Rooms.record;
            coins += Rooms.Free(Lab, wide); Save();
            Float(bubble.rectTransform.anchoredPosition, bubble.rectTransform.sizeDelta.x);
            if (Audible) AmbientAudio.Instance?.Drop(1.6f - 0.6f * size);
            Say(wide + " სმ!", wide > before ? before > 0 ? "ახალი რეკორდი!" : "" : "რეკორდი: " + before + " სმ"); // the first one has nothing to beat
            size = 0; if (Rooms.breaths == 0) Tray();
        }

        private void Burst()
        {
            blowing = false; Save();
            UIFx.Burst(board, bubble.rectTransform.anchoredPosition, new Color32(190, 230, 242, 255), 16);
            if (Audible) AmbientAudio.Instance?.Drop(0.6f);
            Say("გასკდა!", "როცა ფერი ქრება და კანკალებს, მაშინვე აუშვი.");
            size = 0; if (Rooms.breaths == 0) Tray();
        }

        private void Float(Vector2 at, float wide)
        {
            UIFx.Bubble(board, at, wide, Color.white, new Vector2(UnityEngine.Random.Range(-40, 40), 120), 3);
            board.GetChild(board.childCount - 1).GetComponent<Image>().sprite = BubbleSprite;
        }

        private void Update()
        {
            var area = scene.Stage.rect; board.localScale = Vector3.one * Mathf.Min(area.width / 1000, area.height / 440);
            if (blowing) { size += Speed * Mathf.Min(Time.unscaledDeltaTime, 0.05f); if (size >= limit) Burst(); }
            bubble.enabled = blowing; if (!blowing) return;
            float thin = Mathf.InverseLerp(0.7f, 1, size / limit), wide = 40 + 240 * size, shake = Juice.Calm ? 0 : thin * 5 * Mathf.Sin(Time.unscaledTime * 38);
            bubble.rectTransform.sizeDelta = new Vector2(wide + shake, wide - shake);
            bubble.rectTransform.anchoredPosition = WandAt + new Vector2(0, 34 + wide / 2);
            bubble.color = Color.Lerp(Color.white, new Color(0.45f, 0.5f, 0.56f, 0.75f), thin);
        }

        private static bool Audible => !GameSaveManager.Instance.Data.effectsOff;
        private static void Save() => GameSaveManager.Instance.Commit();
        private void Say(string head, string why) { scene.Headline.text = head; scene.Detail.text = why; }

        internal static Sprite BubbleSprite => DecorArt.Paint("soap_bubble", 40, 40, p =>
        {
            for (int y = 0; y < 40; y++) for (int x = 0; x < 40; x++)
            {
                float dx = x - 19.5f, dy = y - 19.5f, d = Mathf.Sqrt(dx * dx + dy * dy); if (d > 19.6f) continue;
                float turn = Mathf.Repeat(Mathf.Atan2(dy, dx) / (2 * Mathf.PI) * 3, 1);
                Color32 film = turn < 0.33f ? new Color32(248, 170, 208, 235) : turn < 0.66f ? new Color32(150, 208, 250, 235) : new Color32(190, 240, 206, 235);
                if (d > 18.4f) film = new Color32(236, 250, 255, 255); else if (d < 15.5f) film.a = (byte)(d < 13 ? 46 : 110);
                p.Dot(x, y, film);
            }
            p.Fill(9, 27, 11, 30, Color.white); p.Fill(12, 30, 14, 31, Color.white); p.Fill(28, 9, 29, 10, Color.white);
        }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));
        private static Sprite WandSprite => DecorArt.Paint("bubble_wand", 22, 40, p =>
        {
            Color32 red = new Color32(222, 92, 84, 255); p.Fill(9, 0, 12, 22, RoomArt.Ink); p.Fill(10, 1, 11, 22, red);
            for (int y = 20; y < 40; y++) for (int x = 0; x < 22; x++) { float d = Vector2.Distance(new Vector2(x, y), new Vector2(10.5f, 29.5f)); if (d < 10.2f && d > 6) p.Dot(x, y, d > 9 || d < 7 ? RoomArt.Ink : red); }
        });
        internal static Sprite DishSprite(bool soapy) => DecorArt.Paint("bubble_dish" + soapy, 48, 22, p =>
        {
            p.Box(3, 0, 44, 12, new Color32(240, 246, 246, 255), RoomArt.Ink); p.Fill(4, 1, 43, 3, new Color32(196, 214, 218, 255)); p.Box(0, 11, 47, 14, new Color32(150, 200, 214, 255), RoomArt.Ink);
            if (soapy) foreach (var (x, y, r) in new[] { (9f, 15f, 3f), (16f, 16f, 4f), (25f, 15f, 3f), (32f, 16f, 4f), (39f, 15f, 3f) }) { p.Disc(x, y, r, RoomArt.Ink); p.Disc(x, y, r - 1, Color.white); }
        }, LabFixtures.PixelsPerUnit);
        private static Sprite SugarSprite => DecorArt.Paint("sugar_spoon", 24, 14, p =>
        {
            p.Fill(10, 3, 23, 5, RoomArt.Ink); p.Fill(10, 4, 22, 4, RoomArt.Steel); p.Disc(6, 4, 5, RoomArt.Ink); p.Disc(6, 4, 4, RoomArt.Steel); p.Disc(6, 7, 4, Color.white); p.Fill(4, 9, 5, 11, Color.white);
        });

        private sealed class Press : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
        {
            public BubbleBench Bench;
            public void OnPointerDown(PointerEventData e) => Bench.Blow();
            public void OnPointerUp(PointerEventData e) => Bench.Release();
        }
    }
}
