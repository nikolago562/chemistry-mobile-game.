using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>Taking a soil sample: the glass tube is pushed down with a finger until it is full, then pulled out. Loose soil gives way quickly, sticky soil slowly.</summary>
    public sealed class SoilProbe : MonoBehaviour
    {
        public static SoilProbe Current { get; private set; }
        private const float Ground = 0, Free = 12, Travel = 172, Tall = 180, Wide = 74;
        private static Workshop Shop => GameSaveManager.Instance.Data.saltLab.workshop;
        private static bool Audible => !GameSaveManager.Instance.Data.effectsOff;

        private BenchScene scene;
        private RectTransform board, tube;
        private Image core, tag;
        private Guide guide;
        private int soil, notch;
        private float depth, wants, full;
        private bool done;
        public float Full => full;
        public bool Done => done;

        public static void Open(int soil)
        {
            if (Current != null) return;
            var scene = BenchScene.Open(GreenhouseSoil.Name(soil), null);
            var self = scene.Window.gameObject.AddComponent<SoilProbe>(); self.scene = scene; self.soil = soil; Current = self;
            scene.Window.Closed += () => { if (Current == self) Current = null; };
            self.Build(); self.Update();
        }

        private Image Box(string name, Vector2 at, Vector2 size, Color color, Sprite sprite = null, Transform parent = null) => ReactionWorkbench.Rect(parent == null ? board : parent, name, at, size, color, sprite);

        private void Build()
        {
            board = (RectTransform)LabUI.Object(scene.Stage, "დაფა").transform; board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = new Vector2(1000, 440);
            scene.Stage.gameObject.AddComponent<RectMask2D>(); scene.Stage.GetComponent<Image>().color = new Color32(74, 112, 96, 255);
            Color tone = GreenhouseSoil.Tone(soil), grain = GreenhouseSoil.Grain(soil); bool dark = soil == Workshop.Dark;
            Box("მიწა", new Vector2(0, Ground - 130), new Vector2(2600, 260), tone); Box("ზედაპირი", new Vector2(0, Ground - 5), new Vector2(2600, 14), dark ? new Color32(96, 132, 72, 255) : new Color32(236, 206, 154, 255));
            for (int i = 0; i < 90; i++) { float s = dark ? 10 + i * 7 % 16 : 5 + i * 3 % 4; Box("მარცვალი", new Vector2(-560 + i * 131 % 1120, Ground - 24 - i * 59 % 180), new Vector2(s, dark ? s * 0.7f : s), Color.Lerp(tone, grain, 0.35f + i % 4 * 0.2f)); }
            if (dark) // roots and somebody who lives here
            {
                foreach (int x in new[] { -330, -170, 210, 390 }) { SaltBench.Segment(board, new Vector2(x, Ground - 8), new Vector2(x + 26, Ground - 70), 5, new Color32(178, 142, 100, 255)); SaltBench.Segment(board, new Vector2(x + 12, Ground - 38), new Vector2(x - 20, Ground - 84), 4, new Color32(178, 142, 100, 255)); }
                for (int i = 0; i < 5; i++) Box("ჭია", new Vector2(262 + i * 17, Ground - 128 + (i % 2 == 0 ? 0 : 7)), new Vector2(19, 13), new Color32(214, 132, 122, 255));
            }
            tube = (RectTransform)LabUI.Object(board, "მილი").transform; tube.anchorMin = tube.anchorMax = new Vector2(0.5f, 0.5f); tube.pivot = new Vector2(0.5f, 0); tube.sizeDelta = new Vector2(Wide, Tall);
            Box("მინა", Vector2.zero, new Vector2(Wide, Tall), RoomArt.Ink, null, tube); Box("მინა", Vector2.zero, new Vector2(Wide - 10, Tall - 6), new Color32(206, 232, 226, 255), null, tube);
            core = Box("ნიმუში", new Vector2(0, -Tall / 2 + 3), new Vector2(Wide - 14, 0), Color.Lerp(tone, grain, 0.3f), null, tube); core.rectTransform.pivot = new Vector2(0.5f, 0);
            Box("ბზინვა", new Vector2(-24, 6), new Vector2(6, Tall - 50), new Color(1, 1, 1, 0.6f), null, tube);
            Box("სახელური", new Vector2(0, Tall / 2 + 6), new Vector2(Wide + 60, 26), RoomArt.Ink, null, tube); Box("სახელური", new Vector2(0, Tall / 2 + 6), new Vector2(Wide + 50, 16), new Color32(204, 116, 70, 255), null, tube);
            tag = Box("იარლიყი", new Vector2(0, 8), new Vector2(Wide + 38, 40), RoomArt.Cream, null, tube); SaltBench.Label(soil == Workshop.Light ? "ღია" : "მუქი", Vector2.zero, 24, tag.rectTransform).color = RoomArt.Ink; tag.gameObject.SetActive(false);
            var pad = Box("შეხება", Vector2.zero, new Vector2(2600, 440), new Color(1, 1, 1, 0.004f)); pad.raycastTarget = true;
            pad.gameObject.AddComponent<ValveBench.Slide>().Moved = e => { if (RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var at)) Push(Mathf.InverseLerp(Ground + Free + Tall, Ground + Free + Tall - Travel, at.y)); };
            QuickSlots.Beside(scene.Stage); guide = Guide.Under(scene);
            Tray();
        }

        private void Tray()
        {
            Ui.Clear(scene.Tray);
            if (done) Put("მზადაა", GreenhouseSoil.TubeSprite(soil), scene.Window.Close);
            else if (full >= 1) Put("ამოღება", GreenhouseSoil.TubeSprite(soil), () => Push(0));
            else Put("ჩაჭერა", GreenhouseSoil.TubeSprite(0), () => Push(1));
            void Put(string name, Sprite sprite, System.Action tap) => SaltBench.Tile(scene, name, sprite, Color.white, tap, _ => tap(), _ => { });
        }

        /// <summary>Where the finger wants the tube: 0 out of the ground, 1 all the way in.</summary>
        public void Push(float to) { if (!done) wants = Mathf.Clamp01(to); }

        private void Update()
        {
            var area = scene.Stage.rect; board.localScale = Vector3.one * Mathf.Min(area.width / 1000, area.height / 440);
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f), speed = wants < depth ? 2.2f : soil == Workshop.Light ? 1.5f : 0.7f; depth = Mathf.MoveTowards(depth, wants, dt * speed);
            float was = full; full = Mathf.Max(full, depth); if (full >= 1 && was < 1) { Tray(); Juice.Bounce(tube); if (Audible) AmbientAudio.Instance?.Seat(); }
            int now = Mathf.FloorToInt(full * 8); if (now != notch) { notch = now; if (Audible) AmbientAudio.Instance?.SetDown(soil == Workshop.Light ? 1.5f : 0.7f); }
            tube.anchoredPosition = new Vector2(0, Ground + Free - Travel * depth + (done && !Juice.Calm ? 5 * Mathf.Sin(Time.unscaledTime * 3) : 0));
            core.rectTransform.sizeDelta = new Vector2(Wide - 14, (Travel - Free) * full);
            if (!done && full >= 1 && depth <= 0.01f)
            {
                done = Shop.Dig(soil); if (!done) { scene.Window.Close(); return; }
                GameSaveManager.Instance.Commit(); tag.gameObject.SetActive(true); Juice.Sparkle(tube, 10); if (Audible) AmbientAudio.Instance?.Sparkle(); Tray();
            }
            guide.Say(done ? null : full < 1 ? "მილი მიწაში ღრმად ჩაუშვი!" : "სავსეა! ახლა ამოიღე.");
            scene.Headline.text = done ? soil == Workshop.Light ? "ფხვიერია და თითებში იფშვნება" : "ნოტიოა და გუნდად იკვრება" : "";
            scene.Detail.text = !done ? "" : Shop.dug == Workshop.Soils ? "ორივე ნიმუში გაქვს. სახელოსნოში ერთნაირი წყალი დაასხი და შეადარე!" : "შესადარებლად მეორე ადგილიდანაც აიღე, " + (soil == Workshop.Light ? "კასრთან." : "ფანჯარასთან.");
        }
    }
}
