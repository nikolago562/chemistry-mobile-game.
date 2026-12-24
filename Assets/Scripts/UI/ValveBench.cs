using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// Mariam's barrel up close: slide the float along its rod, let the water in and see where it stops. When it stops at the
    /// mark, a bucket takes some out and the valve refills it alone, which is what the tank will do at the filter.
    /// </summary>
    public sealed class ValveBench : MonoBehaviour
    {
        public static ValveBench Current { get; private set; }
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        private static SaltValve Valve => Lab.school.valve;

        private enum Phase { Still, Filling, Over, Stopped, Bucket, Refill }
        // Board space, as in SaltBench: 1000 × 440, origin in the middle.
        private static readonly Vector2 Board = new Vector2(1000, 440);
        private const float Table = -185, Bottom = Table + 8, Height = 300, Width = 300, Low = 0.12f, RodX = 70;

        private BenchScene scene;
        private RectTransform board, ball;
        private Image water, stream, shutter, splash, halo, bucket;
        private Phase phase;
        private float level = Low, since;
        private bool moved;

        public RectTransform BallRect => ball;
        public float Level => level;
        public string Headline => scene.Headline.text;

        public static ValveBench Open(System.Action closed)
        {
            if (Current != null) return Current;
            var scene = BenchScene.Open("მარიამის კასრი", null, "ტივტივა ონკანს კეტავს", "წყალი ტივტივას მაღლა სწევს, ტივტივა კი ონკანს კეტავს. წყალი რომ დაიკლებს, ონკანი თვითონ იღება. ასეა უნიტაზის ავზშიც.");
            var bench = scene.Window.gameObject.AddComponent<ValveBench>();
            bench.scene = scene; Current = bench;
            scene.Window.Closed += () => { if (Current == bench) Current = null; GameSaveManager.Instance.Commit(); closed?.Invoke(); };
            bench.Build();
            bench.board.localScale = Vector3.zero; // laid out on its first Update
            return bench;
        }
        public void Close() => scene.Window.Close();

        private static float Y(float share) => Bottom + share * Height;
        private Image Box(string name, Vector2 where, Vector2 size, Color color, Sprite sprite = null) => ReactionWorkbench.Rect(board, name, where, size, color, sprite);

        private void Build()
        {
            board = (RectTransform)LabUI.Object(scene.Stage, "დაფა").transform;
            board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = Board;
            var caption = scene.Stage.GetComponentInChildren<TMP_Text>().rectTransform;
            caption.anchorMin = caption.anchorMax = caption.pivot = new Vector2(0, 1); caption.anchoredPosition = new Vector2(16, -10);
            scene.Stage.gameObject.AddComponent<RectMask2D>();
            Box("მაგიდა", new Vector2(0, Table - 40), new Vector2(2600, 96), new Color32(118, 146, 92, 255)); // grass
            Color steel = RoomArt.Steel, ink = RoomArt.Ink;
            // The pipe from the left, its valve and the stream.
            Box("მილი", new Vector2(-300, 168), new Vector2(480, 26), ink); Box("მილი", new Vector2(-300, 168), new Vector2(480, 16), steel);
            Box("ონკანი", new Vector2(-55, 160), new Vector2(50, 56), ink); Box("ონკანი", new Vector2(-55, 160), new Vector2(40, 46), RoomArt.Brass);
            shutter = Box("საკეტი", new Vector2(-55, 160), new Vector2(40, 12), new Color32(206, 96, 74, 255));
            stream = Box("ნაკადი", Vector2.zero, new Vector2(12, 10), new Color32(92, 172, 212, 255)); stream.rectTransform.pivot = new Vector2(0.5f, 1); stream.rectTransform.anchoredPosition = new Vector2(-55, 132);
            var barrel = (RectTransform)LabUI.Object(board, "კასრი").transform;
            barrel.anchorMin = barrel.anchorMax = new Vector2(0.5f, 0.5f); barrel.anchoredPosition = new Vector2(0, Bottom + Height / 2); barrel.sizeDelta = new Vector2(Width, Height);
            water = SaltBench.Level(barrel, new Vector2(0, -Height / 2), Width - 12, new Color32(92, 172, 212, 205));
            SaltBench.Glass(barrel, Width, Height, false);
            // The mark, outside the water on both sides so it always reads.
            float mark = Y(SaltValve.Mark);
            for (int x = -140; x <= 140; x += 40) Box("ნიშნული", new Vector2(x, mark), new Vector2(22, 5), UiTokens.Coral);
            var word = SaltBench.Label("ნიშნული", new Vector2(275, mark), 24, board);
            SaltBench.Arrow(board, new Vector2(205, mark), new Vector2(162, mark), RoomArt.Cream);
            splash = Box("გუბე", new Vector2(0, Table + 4), new Vector2(560, 16), new Color32(92, 172, 212, 255)); splash.enabled = false;
            // The rod with its float.
            Box("ღერო", new Vector2(RodX, Bottom + Height / 2 + 14), new Vector2(8, Height + 10), ink);
            Box("ბერკეტი", new Vector2((RodX - 55) / 2, 174), new Vector2(RodX + 63, 10), ink);
            halo = Box("სად", Vector2.zero, Vector2.one * 170, Color.clear, DecorArt.Soft());
            ball = Box("ტივტივა", Vector2.zero, new Vector2(84, 56), Color.white, FloatSprite).rectTransform;
            bucket = Box("ვედრო", new Vector2(-300, -40), new Vector2(110, 100), Color.white, BucketSprite); bucket.enabled = false;
            // Anywhere on the barrel moves the float, so a thumb does not have to hit it.
            var pad = Box("შეხება", new Vector2(0, Bottom + Height / 2), new Vector2(Width + 40, Height + 30), new Color(1, 1, 1, 0.004f));
            pad.raycastTarget = true; pad.gameObject.AddComponent<Slide>().Moved = e =>
            {
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var at)) Set((at.y - Bottom) / Height);
            };
            Say("სად გაჩერდება წყალი?", "ტივტივა ღეროზე ასწიე ან ჩამოსწიე, მერე წყალი გაუშვი.");
            Tray();
        }

        private void Tray()
        {
            Ui.Clear(scene.Tray);
            if (Valve.stage == SaltValve.Stage.Accepted) SaltBench.Tile(scene, "წყლის გაშვება", DropSprite, Color.white, Run, _ => { }, _ => { });
            else SaltBench.Tile(scene, "მზადაა", FloatSprite, Color.white, Close, _ => { }, _ => { });
        }

        /// <summary>Moves the float; the barrel drains and waits for the next try.</summary>
        public void Set(float arm)
        {
            if (Valve.stage != SaltValve.Stage.Accepted || phase == Phase.Bucket || phase == Phase.Refill || phase == Phase.Stopped && Valve.Good) return;
            Valve.arm = Mathf.Clamp(arm, SaltValve.Lowest, SaltValve.Highest);
            moved = true; phase = Phase.Still;
        }

        public void Run()
        {
            if (Valve.stage != SaltValve.Stage.Accepted || phase != Phase.Still && phase != Phase.Stopped && phase != Phase.Over || phase == Phase.Stopped && Valve.Good) return;
            level = Low; Go(Phase.Filling);
            if (Audible) AmbientAudio.Instance?.Splash();
            Say("წყალი მოდის", "უყურე ტივტივას.");
        }

        private void Go(Phase next) { phase = next; since = 0; }

        private float Lift => Mathf.Clamp01((level - Valve.arm) / SaltValve.Draft);
        private void Update()
        {
            var area = scene.Stage.rect;
            board.localScale = Vector3.one * Mathf.Min(area.width / Board.x, area.height / Board.y);
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f); since += dt;
            bool runs = phase == Phase.Filling || phase == Phase.Refill || phase == Phase.Over;
            switch (phase)
            {
                case Phase.Still: level = Mathf.MoveTowards(level, Low, dt * 1.5f); break;
                case Phase.Filling: case Phase.Refill:
                    level = Mathf.Min(level + dt * 0.35f * (1 - 0.8f * Lift), Mathf.Min(1, Valve.Stop));
                    if (level >= Valve.Stop - 0.0001f) Stopped();
                    else if (level >= 1)
                    {
                        Go(Phase.Over); if (Audible) AmbientAudio.Instance?.Splash();
                        Warn("გადმოვიდა!", "წყალმა ტივტივა ვერ ასწია, ონკანი ღია დარჩა. ტივტივა დაბლა ჩამოსწიე.");
                    }
                    break;
                case Phase.Over: if (since > 2.5f) Go(Phase.Still); break;
                case Phase.Stopped: if (Valve.Good && since > 1.6f) { Go(Phase.Bucket); Say("ახლა ვედრო ავავსოთ", "ონკანს ხელს არ ვახლებთ."); if (Audible) AmbientAudio.Instance?.Splash(); } break;
                case Phase.Bucket: level = Mathf.MoveTowards(level, Valve.Stop - 0.35f, dt * 0.5f); if (since > 1.2f) Go(Phase.Refill); break;
            }
            SaltBench.Set(water, level * Height);
            ball.anchoredPosition = new Vector2(RodX, Y(Valve.arm) + 14 * Lift);
            halo.rectTransform.anchoredPosition = ball.anchoredPosition;
            float glow = Juice.Calm ? 0.5f : 0.45f + 0.2f * Mathf.Sin(Time.unscaledTime * 6);
            halo.color = new Color(UiTokens.Gold.r, UiTokens.Gold.g, UiTokens.Gold.b, moved || Valve.stage != SaltValve.Stage.Accepted ? 0 : glow);
            shutter.rectTransform.anchoredPosition = new Vector2(-55, Mathf.Lerp(178, 142, Lift)); // the float pushes it shut
            stream.enabled = runs && Lift < 1; stream.rectTransform.sizeDelta = new Vector2(Mathf.Lerp(14, 4, Lift), 132 - Y(level));
            splash.enabled = phase == Phase.Over;
            bucket.enabled = phase == Phase.Bucket || phase == Phase.Refill || Valve.stage >= SaltValve.Stage.Complete;
        }

        private void Stopped()
        {
            bool again = phase == Phase.Refill;
            Go(Phase.Stopped);
            if (Audible) AmbientAudio.Instance?.Clink(1.4f);
            if (again)
            {
                if (!Valve.Finish(Lab)) return;
                GameSaveManager.Instance.Commit();
                Say("თვითონ აივსო და თვითონ დაიკეტა!", "შენს ფილტრთანაც ასე იმუშავებს.");
                Juice.Sparkle(ball, 12); if (Audible) AmbientAudio.Instance?.Sparkle();
                Tray();
            }
            else if (Valve.Good) Say("ზუსტად ნიშნულთან გაჩერდა!", "ტივტივამ ონკანი დაკეტა.");
            else if (Valve.Stop > SaltValve.Mark) Warn("ნიშნულს ასცდა", "ტივტივა ცოტა დაბლა ჩამოსწიე და ისევ სცადე.");
            else Warn("ნიშნულამდე ვერ მივიდა", "ტივტივა ცოტა მაღლა ასწიე და ისევ სცადე.");
        }

        private static bool Audible => !GameSaveManager.Instance.Data.effectsOff;
        private void Say(string head, string why) { scene.Headline.color = LabUI.Green; scene.Headline.text = head; scene.Detail.text = why; }
        private void Warn(string head, string why) { Say(head, why); scene.Headline.color = new Color32(150, 58, 36, 255); }

        internal static Sprite FloatSprite => DecorArt.Paint("valve_float", 24, 16, p =>
        {
            for (int y = 0; y < 16; y++) for (int x = 0; x < 24; x++)
            {
                float d = Mathf.Pow((x - 11.5f) / 12, 2) + Mathf.Pow((y - 7.5f) / 8, 2);
                if (d < 1) p.Dot(x, y, d > 0.72f ? RoomArt.Ink : y > 7 ? new Color32(224, 104, 84, 255) : RoomArt.Cream);
            }
        }, LabFixtures.PixelsPerUnit);
        internal static Sprite DropSprite => DecorArt.Paint("valve_drop", 16, 20, p =>
        {
            p.Disc(7.5f, 7, 7, RoomArt.Ink); p.Fill(6, 13, 9, 17, RoomArt.Ink); p.Fill(7, 17, 8, 19, RoomArt.Ink);
            p.Disc(7.5f, 7, 6, new Color32(92, 172, 212, 255)); p.Fill(7, 12, 8, 16, new Color32(92, 172, 212, 255)); p.Fill(4, 6, 5, 9, Color.white);
        }, LabFixtures.PixelsPerUnit);
        private static Sprite BucketSprite => DecorArt.Paint("valve_bucket", 22, 20, p =>
        {
            p.Box(2, 0, 19, 14, RoomArt.Steel, RoomArt.Ink); p.Fill(4, 11, 17, 13, new Color32(92, 172, 212, 255)); p.Fill(4, 2, 6, 10, RoomArt.PaleSteel);
            p.Fill(2, 15, 3, 18, RoomArt.Ink); p.Fill(18, 15, 19, 18, RoomArt.Ink); p.Fill(3, 18, 18, 19, RoomArt.Ink);
        }, LabFixtures.PixelsPerUnit);

        /// <summary>A press or a drag on the barrel, whichever the thumb does.</summary>
        internal sealed class Slide : MonoBehaviour, IPointerDownHandler, IDragHandler
        {
            public System.Action<PointerEventData> Moved;
            public void OnPointerDown(PointerEventData e) => Moved(e);
            public void OnDrag(PointerEventData e) => Moved(e);
        }
    }
}
