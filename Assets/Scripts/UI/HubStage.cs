using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using HubDemo = ChemistryGame.Workshop.HubDemo;

namespace ChemistryGame
{
    /// <summary>The hub on the exhibition stage: the player's own outlet, seal, wheels and benches, in three short stages with a line to tell after each.</summary>
    public sealed class HubStage : MonoBehaviour
    {
        public static HubStage Current { get; private set; }
        private static Workshop Shop => GameSaveManager.Instance.Data.saltLab.workshop;
        private static bool Audible => !GameSaveManager.Instance.Data.effectsOff;
        private const float ColumnX = -270, ColumnHigh = 318, WheelX = -120, VesselX = 266, LineEnd = 340, LineStep = 112;
        private static readonly Color32 Blue = new Color32(120, 196, 226, 255), Copper = new Color32(204, 116, 70, 255), Glass = new Color32(196, 228, 224, 255);

        private sealed class Words { public string Start, Hint, Run, Ask; public string[] Lines, Looks; public int[] Order; }
        /// <summary>The first line fits what is seen; each of the others has a word on where to look again.</summary>
        private static readonly Words[] All =
        {
            new Words { Start = "შენი გასასვლელი ცარიელ ადგილზე დაამაგრე", Hint = "ზედა ორი ხაზი უკვე მუშაობს. მათაც უყურე!", Run = "უყურე სამივე ხაზს…", Ask = "ლუკა: რა შეიცვალა?",
                Lines = new[] { "მესამე ხაზი გაიხსნა, ძველი ორი კი ისევ მუშაობს", "წყალი ძველი ხაზებიდან ახალში გადავიდა", "სამივე ხაზი გაჩერდა" }, Looks = new[] { "", "ზედა ორ ხაზს უყურე: იქ წვეთები ისევ მიდის.", "დაითვალე, რამდენ ხაზში მიდის წვეთები." }, Order = new[] { 1, 0, 2 } },
            new Words { Start = "ორი ხაზი დატოვე: ერთი სუსტი, ერთი ძლიერი", Hint = "", Run = "უყურე წვეთებს…", Ask = "ნიკა: რას ცვლის თითო ონკანი?",
                Lines = new[] { "თითო ონკანი მხოლოდ თავის ხაზს ცვლის", "ერთი ონკანი ყველა ხაზს კეტავს", "ყველა ხაზში ერთნაირი ნაკადია" }, Looks = new[] { "", "ერთი ხაზი დაკეტილია. დანარჩენ ორში წვეთები მიდის?", "წვეთების ზომა და სიჩქარე შეადარე." }, Order = new[] { 2, 1, 0 } },
            new Words { Start = "ახლა ორი ერთნაირი ჭურჭელი გაავსე", Hint = "ორივე ცარიელია. როგორ ფიქრობ, რომელი აივსება უფრო მალე?", Run = "უყურე ორივე ჭურჭელს…", Ask = "ანა: რატომ აივსო ის უფრო მალე?",
                Lines = new[] { "მისი ონკანი უფრო ღიაა და წყალიც მეტი შედის", "მისი ჭურჭელი უფრო პატარაა", "წყალი მასში უფრო ადრე შევიდა" }, Looks = new[] { "", "ჭურჭლები ერთნაირია. ნახე, როგორ დგას ონკანები.", "წყალი ორივეში ერთდროულად შედის. ნაკადებს უყურე." }, Order = new[] { 1, 2, 0 } },
        };

        private BenchScene scene;
        private RectTransform board, part;
        private HubDemo demo;
        private Action closed;
        private Mood mood;
        private string state;
        private Workshop.Kind[] ends;
        private readonly Image[] faces = new Image[ShowBench.Audience.Length], pips = new Image[HubDemo.Stages];
        private readonly RectTransform[] wheels = new RectTransform[Workshop.MostOutlets];
        private readonly Image[] vessels = new Image[Workshop.MostOutlets], fills = new Image[Workshop.MostOutlets], pads = new Image[Workshop.MostOutlets];
        private readonly TMP_Text[] names = new TMP_Text[Workshop.MostOutlets];
        private readonly int[] notch = { -1, -1, -1 };
        private readonly float[] shift = new float[Workshop.MostOutlets];
        private Image[] drops, puddle;
        private Image mount, seal, leak, third;
        private Button ready;
        private readonly List<GameObject> filling = new List<GameObject>();
        private float trayWide;

        public HubDemo Now => demo;
        public string State => state;
        public string Headline => scene.Headline.text;
        public RectTransform BoardRect => board;
        /// <summary>The cast outlet in the tray, while it waits.</summary>
        public RectTransform Part => part;
        public static Vector2 MountAt => new Vector2(ColumnX + 76, LineY(2));
        private static float LineY(int side) => Workshop.ExitRow(side) * LineStep - 12;

        public static HubStage Open(Action closed)
        {
            if (Current != null || !Shop.CanShow(Workshop.ShowHub)) return Current;
            var scene = BenchScene.Open(ShowBench.NameOf(Workshop.ShowHub), null); var self = scene.Window.gameObject.AddComponent<HubStage>();
            self.scene = scene; self.closed = closed; self.demo = new HubDemo(Shop); self.ends = Shop.ShownLines(); Current = self;
            scene.Window.Closed += () => { if (Current == self) Current = null; closed?.Invoke(); };
            self.Build(); self.Update();
            return self;
        }

        private Image Box(string name, Vector2 at, Vector2 size, Color color, Sprite sprite = null, Transform parent = null) => ReactionWorkbench.Rect(parent == null ? board : parent, name, at, size, color, sprite);

        private void Build()
        {
            board = (RectTransform)LabUI.Object(scene.Stage, "დაფა").transform; board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = new Vector2(1000, 440);
            scene.Stage.gameObject.AddComponent<RectMask2D>(); Color32 ink = RoomArt.Ink;
            for (int i = 0; i < pips.Length; i++) { var at = new Vector2(-440, 90 - 90 * i); Box("ნაწილი", at, Vector2.one * 54, ink, DecorArt.Disc()); pips[i] = Box("ნაწილი", at, Vector2.one * 42, Color.white, DecorArt.Disc()); SaltBench.Label((i + 1).ToString(), at, 28, board).color = ink; }
            void Pipe(float from, float to, float y, Transform parent) { float x = (from + to) / 2, wide = to - from; Box("მილი", new Vector2(x, y), new Vector2(wide, 34), ink, null, parent); Box("მილი", new Vector2(x, y), new Vector2(wide, 24), Copper, null, parent); Box("მილი", new Vector2(x, y), new Vector2(wide, 12), new Color32(52, 74, 92, 255), null, parent); }
            Pipe(-396, ColumnX, LineY(0), null);
            for (int i = 0; i < 2; i++) Pipe(ColumnX + 30, LineEnd, LineY(i), null);
            third = Box("მესამე ხაზი", Vector2.zero, Vector2.zero, Color.clear); Pipe(ColumnX + 30, LineEnd, LineY(2), third.transform);
            mount = Box("ცარიელი ადგილი", MountAt, new Vector2(72, 72), Color.white, WorkshopTable.MountSprite); Box("შენი გასასვლელი", MountAt + new Vector2(10, 0), new Vector2(82, 62), Color.white, WorkshopTable.OutletSprite, third.transform);
            float middle = LineY(0); Box("სვეტი", new Vector2(ColumnX, middle), new Vector2(104, ColumnHigh + 12), ink); Box("სვეტი", new Vector2(ColumnX, middle), new Vector2(92, ColumnHigh), Glass);
            Box("წყალი", new Vector2(ColumnX, middle - ColumnHigh * 0.09f), new Vector2(92, ColumnHigh * 0.82f), Blue); Box("ბზინვა", new Vector2(ColumnX - 32, middle), new Vector2(6, ColumnHigh - 40), new Color(1, 1, 1, 0.6f));
            foreach (int end in new[] { -1, 1 }) { Box("სარტყელი", new Vector2(ColumnX, middle + end * (ColumnHigh / 2 - 6)), new Vector2(124, 32), ink); Box("სარტყელი", new Vector2(ColumnX, middle + end * (ColumnHigh / 2 - 6)), new Vector2(112, 22), RoomArt.Brass); }
            // The seal the player baked is the one on stage; without the springy one it drips here as it does at home.
            var sealAt = new Vector2(ColumnX, middle - ColumnHigh / 2 + 34); seal = Box("შუასადები", sealAt, new Vector2(124, 16), Shop.hubSeal == 0 ? new Color(0.1f, 0.12f, 0.2f, 0.7f) : (Color)RubberOven.Tone(Shop.hubSeal)); leak = Box("ჟონავს", sealAt, new Vector2(15, 19), Color.white, ValveBench.DropSprite);
            drops = new Image[4 * wheels.Length]; for (int i = 0; i < drops.Length; i++) drops[i] = Box("წვეთი", Vector2.zero, new Vector2(24, 19), new Color32(160, 226, 246, 255), WorkshopRoom.DropSprite);
            for (int i = 0; i < wheels.Length; i++)
            {
                int side = i; var at = new Vector2(WheelX, LineY(i)); wheels[i] = Box("ონკანი", at, new Vector2(92, 92), Color.white, WorkshopTable.WheelSprite).rectTransform;
                names[i] = SaltBench.Label("", new Vector2(45, LineY(i) + 38), 24, board); names[i].rectTransform.sizeDelta = new Vector2(236, 34); names[i].color = RoomArt.Cream; names[i].enableAutoSizing = true; names[i].fontSizeMin = 18; names[i].fontSizeMax = 24;
                vessels[i] = Box("ჭურჭელი", new Vector2(VesselX, LineY(i)), new Vector2(150, 98), ink); Box("ჭურჭელი", Vector2.zero, new Vector2(138, 86), Glass, null, vessels[i].transform);
                fills[i] = Box("რამდენია", new Vector2(0, -43), new Vector2(138, 0), Blue, null, vessels[i].transform); fills[i].rectTransform.pivot = new Vector2(0.5f, 0);
                vessels[i].raycastTarget = true; vessels[i].gameObject.name = "ჭურჭელი " + (i + 1); var tap = vessels[i].gameObject.AddComponent<Button>(); tap.transition = Selectable.Transition.None; tap.onClick.AddListener(() => Point(side));
                pads[i] = Box("შეხება", at, new Vector2(136, LineStep), new Color(1, 1, 1, 0.004f)); pads[i].raycastTarget = true;
                pads[i].gameObject.AddComponent<ValveBench.Slide>().Moved = e =>
                {
                    if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var finger)) return;
                    var d = finger - at; float angle = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg; if (d.magnitude > 12 && Mathf.Abs(angle) < 165) Turn(side, (Mathf.Clamp(angle, -135, 135) + 135) / 270);
                };
            }
            puddle = new Image[9]; for (int i = 0; i < puddle.Length; i++) puddle[i] = Box("ნაღვარი", Vector2.zero, Vector2.one * (14 + i % 3 * 5), Blue, WorkshopTable.Round);
            for (int i = 0; i < faces.Length; i++) faces[i] = Box("მაყურებელი", new Vector2(420, 138 - 138 * i), Vector2.one * 124, Color.white, Portraits.Get(ShowBench.Audience[i], Mood.Neutral, false));
            Begin();
        }

        // ------------------------------------------------------------ what the player does

        public void Fit()
        {
            if (!demo.Mount()) return;
            if (Audible) AmbientAudio.Instance?.Seat(); Juice.Bounce(wheels[2]); Juice.Sparkle(mount.rectTransform, 14); Show("run", All[0].Run, "");
        }
        public void Turn(int side, float to)
        {
            if (!demo.Turn(side, to)) return;
            int now = Mathf.RoundToInt(demo.flow[side] * 10); if (now == notch[side]) return;
            notch[side] = now; if (Audible) AmbientAudio.Instance?.Ratchet(0.85f + now * 0.04f);
        }
        public void Wipe() { if (!demo.Wipe()) return; if (Audible) AmbientAudio.Instance?.Drop(0.9f); Begin(); }
        public void Go() { if (!(demo.stage == HubDemo.Set ? demo.Ready() : demo.Open())) return; if (Audible) AmbientAudio.Instance?.Drop(0.9f); Show("run", All[demo.stage].Run, ""); }
        public void Point(int side)
        {
            if (!demo.Points || demo.flow[side] <= 0) return;
            if (demo.Point(side)) { Juice.Bounce(vessels[side].transform); if (Audible) AmbientAudio.Instance?.Clink(1.2f); }
            else Show("again", "მოდი, კიდევ ერთხელ ვნახოთ", "ორივე ერთად იწყებს. ნახე, რომელი ავა ბოლომდე პირველი.");
        }
        public void Tell(int line)
        {
            if (!demo.Asks) return;
            var words = All[demo.stage];
            if (!demo.Say(line)) { Show("again", "მოდი, კიდევ ერთხელ ვნახოთ", words.Looks[line]); return; }
            if (demo.done) { var (head, why) = ShowBench.Claim(scene, Shop.Award(demo)); Show("done", head, why); return; }
            Juice.Sparkle(pips[demo.stage - 1].rectTransform, 10); if (Audible) AmbientAudio.Instance?.Sparkle(); Begin();
        }

        private void Begin() => Show("start", All[demo.stage].Start, demo.stage == HubDemo.Fit && Shop.hubSeal == Workshop.Springy ? "ზედა ორი ხაზი უკვე მუშაობს, შენი შუასადები კი არ ჟონავს." : All[demo.stage].Hint);

        private void Show(string to, string head, string why)
        {
            state = to; scene.Headline.text = head; scene.Detail.text = why; Ui.Clear(scene.Tray); filling.Clear(); trayWide = 0; part = null; ready = null;
            if (to == "start" && demo.stage == HubDemo.Fit) part = SaltBench.Tile(scene, "გასასვლელი", WorkshopTable.OutletSprite, Color.white, Fit, Dropped, _ => { });
            else if (to == "start") ready = Wide(demo.stage == HubDemo.Set ? "მზადაა, აჩვენე!" : "წყლის გაშვება", Go, false);
            else if (to == "spilled") Put("შემშრალება", SaltLineArt.Carried(5, false), Wipe);
            else if (to == "done") { if (Shop.medal == 1) Put("პრიზი", ShowBench.MedalSprite, () => { scene.Window.Close(); ShowBench.Prize(Shop, true, closed); }); else Put("მზადაა", ShowBench.MedalSprite, scene.Window.Close); }
            else if (to == "ask") foreach (int line in All[demo.stage].Order) { int one = line; var button = Wide(All[demo.stage].Lines[one], () => Tell(one), true); button.name = "სიტყვა " + one; button.interactable = (demo.wrong & 1 << one) == 0; }
            void Put(string name, Sprite sprite, Action tap) => SaltBench.Tile(scene, name, sprite, Color.white, tap, _ => tap(), _ => { });
        }
        /// <summary>A button that shares the whole tray with its neighbours.</summary>
        private Button Wide(string text, Action tap, bool line)
        {
            var button = LabUI.Button(scene.Tray, text, tap, 100); filling.Add(button.gameObject); if (line) button.GetComponent<Image>().color = UiTokens.Paper;
            BenchScene.Ink(button, UiTokens.Minimum, line ? UiTokens.Label : UiTokens.Body, line ? (Color?)null : Color.white); button.GetComponentInChildren<TMP_Text>().textWrappingMode = TextWrappingModes.Normal;
            return button;
        }
        private void Dropped(PointerEventData e)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var at)) return;
            if (Vector2.Distance(at, MountAt) < 120) Fit(); else scene.Detail.text = "სვეტის ქვედა მხარეს მრგვალი ადგილია. იქ მიიტანე.";
        }

        // ------------------------------------------------------------ every frame

        private void Update()
        {
            demo.Step(Mathf.Min(Time.unscaledDeltaTime, 0.05f));
            if (demo.splashed >= 0 && state == "start") { if (Audible) AmbientAudio.Instance?.Splash(); Show("spilled", "ძლიერი ჭავლი გადმოიღვარა!", "არა უშავს! მხოლოდ ეს ონკანი დაიწევს, დანარჩენი ისე დარჩება, როგორც დააყენე."); }
            else if (demo.Asks && state != "ask") Show("ask", All[demo.stage].Ask, "უთხარი მაყურებელს, რაც ახლა დაინახეთ.");
            else if (demo.Points && state != "point") Show("point", "რომელი აივსო უფრო მალე?", "შეეხე ჭურჭელს და მაყურებელს აჩვენე.");
            if (state == "start" && demo.stage == HubDemo.Set)
            {
                var look = demo.Look(); ready.interactable = look == HubDemo.Trouble.None;
                string why = look switch { HubDemo.Trouble.Shut => "ორი ხაზი ღია უნდა იყოს. კიდევ ერთი გახსენი.", HubDemo.Trouble.TooMany => "ონკანები მოატრიალე. ჯერ სამივე ღიაა: ერთი ბოლომდე დაკეტე.", HubDemo.Trouble.Alike => "ორივე თითქმის ერთნაირია. ერთს მოუკელი, მეორეს მოუმატე.", _ => "ახლა განსხვავება კარგად ჩანს!" };
                if (scene.Detail.text != why) scene.Detail.text = why;
            }
            if (filling.Count > 0 && trayWide != scene.TrayView.rect.width) { trayWide = scene.TrayView.rect.width; foreach (var one in filling) LabUI.Size(one, 112, (trayWide - 20 - 10 * (filling.Count - 1)) / filling.Count, 0); }
            var area = scene.Stage.rect; board.localScale = Vector3.one * Mathf.Min(area.width / 1000, area.height / 440);
            var now = demo.done ? Mood.Excited : demo.splashed >= 0 ? Mood.Concerned : state is "ask" or "point" ? Mood.Happy : demo.acted && demo.run > 0.45f ? Mood.Surprised : demo.acted ? Mood.Thinking : Mood.Neutral;
            if (now != mood) { mood = now; for (int i = 0; i < faces.Length; i++) faces[i].sprite = Portraits.Get(ShowBench.Audience[i], now, false); }
            Draw(Juice.Calm ? 0.4f : Time.unscaledTime);
        }

        private void Draw(float t)
        {
            bool fill = demo.stage == HubDemo.Fill; third.gameObject.SetActive(demo.Fitted); mount.enabled = !demo.Fitted; mount.rectTransform.localScale = Vector3.one * (Juice.Calm ? 1.1f : 1.1f + 0.08f * Mathf.Sin(t * 5));
            for (int i = 0; i < pips.Length; i++) pips[i].color = i < demo.stage || demo.done ? UiTokens.Gold : i == demo.stage ? (Color)RoomArt.Cream : new Color(0.55f, 0.6f, 0.72f);
            leak.enabled = Shop.hubSeal != Workshop.Springy; if (leak.enabled) { float k = Mathf.Repeat(t * 0.8f, 1); leak.rectTransform.anchoredPosition = seal.rectTransform.anchoredPosition + new Vector2(68, -10 - 46 * k * k); }
            for (int i = 0; i < wheels.Length; i++)
            {
                bool there = i < 2 || demo.Fitted, runs = demo.Runs(i), open = demo.flow[i] > 0; float flow = demo.flow[i];
                wheels[i].gameObject.SetActive(there); wheels[i].localRotation = Quaternion.Euler(0, 0, 135 - 270 * flow); pads[i].gameObject.SetActive(demo.stage == HubDemo.Set && state == "start");
                vessels[i].gameObject.SetActive(fill && open); fills[i].rectTransform.sizeDelta = new Vector2(138, 86 * demo.level[i]);
                if (!Juice.Calm) shift[i] += Time.unscaledDeltaTime * Mathf.Lerp(50, 330, flow);
                float far = (fill ? VesselX - 75 : LineEnd) - WheelX - 60;
                for (int k = 0; k < 4; k++) { var drop = drops[i * 4 + k]; drop.enabled = runs; drop.rectTransform.anchoredPosition = new Vector2(WheelX + 60 + Mathf.Repeat(shift[i] + k * far / 4, far), LineY(i)); drop.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.6f, 1.5f, flow); }
                string text = !there ? "" : demo.stage == HubDemo.Fit ? WorkshopRoom.Name(ends[i]) : !open ? "დაკეტილია" : flow > HubDemo.Splash ? "მეტისმეტად!" : flow > 0.55f ? "ძლიერად" : flow > 0.3f ? "თანაბრად" : "სუსტად"; if (names[i].text != text) names[i].text = text;
            }
            for (int i = 0; i < puddle.Length; i++) { puddle[i].enabled = demo.splashed >= 0; if (demo.splashed >= 0) puddle[i].rectTransform.anchoredPosition = new Vector2(LineEnd - 90 + i * 13, LineY(demo.splashed) - 24 - i * 17 % 34); }
        }
    }
}
