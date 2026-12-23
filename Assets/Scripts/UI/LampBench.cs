using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// The close-up of the lamp bench: three cups in a row, a switch, a lamp and a voltmeter. It only shows and changes
    /// <see cref="SaltBattery"/>; any strips may hang anywhere, and what happens follows from the metals and the liquid.
    /// </summary>
    public sealed class LampBench : MonoBehaviour
    {
        public static LampBench Current { get; private set; }
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        private static SaltBattery Battery => Lab.battery;

        // Board space, as in SaltBench: 1000 × 440, origin in the middle.
        private static readonly Vector2 Board = new Vector2(1000, 440);
        private const float Table = -185, Clips = Table + 172, Side = 34, CupHeight = 130, SnapDistance = 120;
        private static readonly float[] CupX = { -345, -155, 35 };
        private static readonly Vector2 SwitchAt = new Vector2(165, Clips), LampAt = new Vector2(285, Table + 170), MeterAt = new Vector2(425, Table + 84);
        public static Vector2 Slot(int cup, bool right) => new Vector2(CupX[cup] + (right ? Side : -Side), Table + 95);
        public static Vector2 CupAt(int cup) => new Vector2(CupX[cup], Table + CupHeight / 2);

        private sealed class CupView { public Image Liquid, LeftStrip, RightStrip, Bridge; public readonly Image[] Bubbles = new Image[4]; }
        private readonly CupView[] cups = new CupView[3];
        private readonly Image[] halos = new Image[6], flow = new Image[10];
        private readonly Dictionary<string, RectTransform> tiles = new Dictionary<string, RectTransform>();
        private BenchScene scene;
        private RectTransform board, needle, lever, knob, sheet;
        private Image bulb, shine;
        private TMP_Text volts, light;
        private string lifted, hinted = "";
        private Guide guide;
        private float shownVolts, shownLight, idle, saidAt = -9;
        private SaltBattery.State last;

        public RectTransform BoardRect => board;
        public string Headline => scene.Headline.text;
        public string Advice => guide.Words;
        public RectTransform Tile(string id) => tiles.TryGetValue(id, out var tile) ? tile : null;

        public static LampBench Open()
        {
            if (Current != null) return Current;
            var scene = BenchScene.Open(Lab.Lent ? "ნიკას ნათურა" : "ნათურის მაგიდა", null);
            var bench = scene.Window.gameObject.AddComponent<LampBench>();
            bench.scene = scene; Current = bench;
            scene.Window.Closed += () => { if (Current == bench) Current = null; GameSaveManager.Instance.Commit(); };
            bench.Build();
            bench.board.localScale = Vector3.zero; // laid out on its first Update
            return bench;
        }
        public void Close() => scene.Window.Close();

        public static Color32 Shade(Metal metal) => metal switch
        {
            Metal.Magnesium => new Color32(232, 236, 240, 255), Metal.Zinc => new Color32(142, 158, 178, 255),
            Metal.Iron => new Color32(92, 88, 92, 255), _ => new Color32(206, 116, 66, 255)
        };
        private static string Name(Metal metal) => metal switch { Metal.Magnesium => "მაგნიუმი", Metal.Zinc => "თუთია", Metal.Iron => "რკინა", _ => "სპილენძი" };
        private static string Number(float value) => value.ToString("0.0", CultureInfo.InvariantCulture);

        // ------------------------------------------------------------ layout

        private void Build()
        {
            board = (RectTransform)LabUI.Object(scene.Stage, "დაფა").transform;
            board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = Board;
            Box("მაგიდის წინა მხარე", new Vector2(0, Table - 45), new Vector2(2600, 90), new Color32(150, 112, 74, 255));
            Box("მაგიდა", new Vector2(0, Table - 7), new Vector2(2600, 14), new Color32(214, 180, 132, 255));
            var caption = scene.Stage.GetComponentInChildren<TMP_Text>().rectTransform;
            caption.anchorMin = caption.anchorMax = caption.pivot = new Vector2(0, 1); caption.anchoredPosition = new Vector2(16, -10);
            scene.Stage.gameObject.AddComponent<RectMask2D>();
            if (!Lab.Lent) scene.Tool("სქემები", Designs, false);
            scene.Tool("მინიშნება", Help, false);
            if (Battery.worked && Lab.school.visited) scene.Tool("მოდელი", () => LabSchool.Model(Kits.Atoms), false);
            for (int i = 0; i < halos.Length; i++) halos[i] = Box("სად ჩაიდოს", Slot(i / 2, i % 2 == 1), new Vector2(110, 230), Color.clear, DecorArt.Soft());

            // One loop: back along the table's edge to the lamp's minus side, and along the clips to its plus side.
            foreach (var path in new[] { ToLamp, FromLamp }) for (int i = 0; i + 1 < path.Length; i++) Wire(path[i], path[i + 1]);
            for (int i = 0; i < 2; i++) Wire(new Vector2(CupX[i] + Side, Clips), new Vector2(CupX[i + 1] - Side, Clips));

            for (int i = 0; i < 3; i++)
            {
                int cup = i;
                var view = cups[i] = new CupView();
                view.Bridge = Box("გადამყვანი", new Vector2(CupX[i], Clips), new Vector2(Side * 2 + 8, 8), RoomArt.Brass);
                view.LeftStrip = Box("მარცხენა ფირფიტა", Slot(i, false), Vector2.zero, Color.white); view.RightStrip = Box("მარჯვენა ფირფიტა", Slot(i, true), Vector2.zero, Color.white);
                foreach (bool right in new[] { false, true }) Box("მომჭერი", new Vector2(Slot(i, right).x, Clips), new Vector2(18, 18), RoomArt.Brass);
                var root = (RectTransform)LabUI.Object(board, "ჭიქა").transform;
                root.anchorMin = root.anchorMax = new Vector2(0.5f, 0.5f); root.anchoredPosition = CupAt(i); root.sizeDelta = new Vector2(150, CupHeight);
                view.Liquid = SaltBench.Level(root, new Vector2(0, 6 - CupHeight / 2), 138, SaltBench.Clear);
                for (int n = 0; n < view.Bubbles.Length; n++) view.Bubbles[n] = ReactionWorkbench.Rect(root, "ბუშტი", Vector2.zero, Vector2.one * 7, new Color(1, 1, 1, 0.8f), ReactionWorkbench.Disc);
                SaltBench.Glass(root, 150, CupHeight, false);
                SaltBench.Tap(root, () => { if (Lab.EmptyCup(cup)) { if (Audible) AmbientAudio.Instance?.Splash(); Done(); Say("ჭიქა დაიცალა", ""); } });
                foreach (bool side in new[] { false, true })
                {
                    bool right = side;
                    var grip = Box("ფირფიტის სახელური", new Vector2(Slot(i, right).x, Clips - 12), new Vector2(66, 74), Color.clear).rectTransform;
                    SaltBench.Tap(grip, () => { if (Battery.TakeStrip(cup, right)) Done(); });
                }
            }

            knob = Box("ჩამრთველი", SwitchAt, new Vector2(74, 26), RoomArt.Ink).rectTransform;
            lever = ReactionWorkbench.Rect(knob, "ბერკეტი", new Vector2(-28, 8), new Vector2(58, 9), RoomArt.Brass).rectTransform; lever.pivot = new Vector2(0, 0.5f);
            SaltBench.Tap(knob, () => { Battery.closed = !Battery.closed; Done(); if (Audible) AmbientAudio.Instance?.Clink(Battery.closed ? 1.4f : 0.9f); }, new Vector2(14, 60));

            shine = Box("შუქი", LampAt, Vector2.one * 420, Color.clear, DecorArt.Soft());
            Box("ნათურის ფეხი", new Vector2(LampAt.x, Table + 62), new Vector2(14, 124), RoomArt.Steel); Box("ნათურის ძირი", new Vector2(LampAt.x, Table + 7), new Vector2(92, 14), RoomArt.Ink);
            Box("ვაზნა", LampAt + new Vector2(0, -44), new Vector2(50, 26), RoomArt.Ink);
            Box("ნათურა", LampAt, Vector2.one * 84, RoomArt.Ink, ReactionWorkbench.Disc); bulb = Box("ნათურა", LampAt, Vector2.one * 72, Color.white, ReactionWorkbench.Disc);
            Box("ათინათი", LampAt + new Vector2(-15, 16), new Vector2(16, 12), new Color(1, 1, 1, 0.55f), ReactionWorkbench.Disc);
            SaltBench.Label("+", LampAt + new Vector2(-46, -48), 30, board); SaltBench.Label("−", LampAt + new Vector2(46, -48), 30, board);
            light = SaltBench.Label("", LampAt + new Vector2(0, 66), 24, board);

            Box("ვოლტმეტრი", MeterAt, new Vector2(128, 140), RoomArt.Ink); Box("ვოლტმეტრი", MeterAt + new Vector2(0, 18), new Vector2(112, 92), RoomArt.Cream);
            for (int i = -4; i <= 4; i++) Tick(i, i % 2 == 0 ? 14 : 8, 3, RoomArt.Ink);
            Tick(SaltBattery.LampVolts, 22, 6, new Color32(206, 84, 60, 255)); // where the lamp starts
            needle = Box("ისარი", MeterAt + new Vector2(0, -20), new Vector2(4, 58), RoomArt.Ink).rectTransform; needle.pivot = new Vector2(0.5f, 0);
            volts = SaltBench.Label("", MeterAt + new Vector2(0, -50), 26, board);
            for (int i = 0; i < flow.Length; i++) flow[i] = Box("დენი", Vector2.zero, Vector2.one * 11, UiTokens.Gold, ReactionWorkbench.Disc);

            sheet = LabUI.Panel(board, "ნახაზი", new Color32(38, 74, 112, 255)).rectTransform;
            sheet.anchorMin = sheet.anchorMax = new Vector2(0.5f, 0.5f); sheet.anchoredPosition = new Vector2(-155, 118); sheet.sizeDelta = new Vector2(360, 170);
            sheet.GetComponent<Image>().raycastTarget = false;
            Drawing(sheet, 0.62f);
            var chip = scene.Chip("მარტივი მოდელი", "ძაბვები დამრგვალებულია. ნამდვილ ბატარეაში დენი დროთა განმავლობაში სუსტდება, ამიტომ ნათურა შეიძლება უფრო მკრთალად ენთოს.");
            chip.GetComponent<Image>().color = UiTokens.Worktop;
            shownVolts = Battery.Volts; shownLight = Battery.Brightness; last = Battery.Look(out _);
            guide = Guide.Under(scene);
            Tray(); Paint(0);
        }

        private Image Box(string name, Vector2 at, Vector2 size, Color color, Sprite sprite = null) => ReactionWorkbench.Rect(board, name, at, size, color, sprite);
        private void Wire(Vector2 from, Vector2 to) => SaltBench.Segment(board, from, to, 8, new Color32(168, 84, 66, 255));
        private void Tick(float at, float length, float width, Color color)
        {
            float a = at / SaltBattery.MaxVolts * 60 * Mathf.Deg2Rad;
            var up = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            SaltBench.Segment(board, MeterAt + new Vector2(0, -20) + up * (76 - length), MeterAt + new Vector2(0, -20) + up * 74, width, color);
        }

        /// <summary>The way electrons take outside the cups: from the row's left end to the lamp's minus side, and from its plus side to the row's right end.</summary>
        private static readonly Vector2[] ToLamp =
        {
            new Vector2(CupX[0] - Side, Clips), new Vector2(CupX[0] - 90, Clips), new Vector2(CupX[0] - 90, Table - 24),
            new Vector2(LampAt.x + 66, Table - 24), new Vector2(LampAt.x + 66, LampAt.y - 48), LampAt + new Vector2(25, -48)
        }, FromLamp = { LampAt + new Vector2(-25, -48), SwitchAt, new Vector2(CupX[2] + Side, Clips) };

        private void Tray()
        {
            Ui.Clear(scene.Tray); tiles.Clear(); lifted = null;
            foreach (var metal in new[] { Metal.Zinc, Metal.Copper, Metal.Magnesium, Metal.Iron })
            {
                if (Lab.Lent && metal != Metal.Zinc && metal != Metal.Copper) continue;
                var pick = metal;
                Add(metal.ToString(), Name(metal), Strip, Shade(metal), () => Hang(pick));
            }
            if (Lab.beakerPlace == SaltLab.Place.Hand && !Lab.beaker.Empty) Add("beaker", "სავსე ჭიქა", BenchArt.Beaker, Color.Lerp(Color.white, SaltBench.LiquidColor(Lab.beaker), 0.6f), () => Serve("beaker"));
            Add("water", "წყალი", BenchArt.Beaker, new Color32(186, 224, 236, 255), () => Serve("water"));
            Add("salt", "მარილი: " + Mathf.FloorToInt(Lab.jar) + " გ", Spoon, Color.white, () => Serve("salt"));
        }
        private void Add(string id, string name, Sprite sprite, Color color, System.Action tap) =>
            tiles[id] = SaltBench.Tile(scene, name, sprite, color, tap, e => Drop(id, At(e)), up => lifted = up ? id : null);

        // ------------------------------------------------------------ actions

        private Vector2 At(PointerEventData e) =>
            RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var local) ? local : Vector2.one * 9999;

        /// <summary>A strip goes to the nearer side of the nearest cup, a liquid or salt into the nearest cup.</summary>
        public void Drop(string part, Vector2 at)
        {
            idle = 0;
            bool strip = System.Enum.TryParse(part, out Metal metal);
            int best = 0;
            for (int i = 1; i < 6; i++) if (Away(i) < Away(best)) best = i;
            float Away(int i) => Vector2.Distance(at, Slot(i / 2, i % 2 == 1));
            if (Away(best) > SnapDistance) { AudioManager.Instance?.Hover(); Say("ცოტა ახლოს მიიტანე", ""); return; }
            if (!strip) { Into(part, best / 2); return; }
            if (Battery.Put(best / 2, best % 2 == 1, metal)) Hung(best);
        }

        /// <summary>A tapped strip takes the first free side, so tapping zinc, copper, zinc, copper builds the drawing.</summary>
        private void Hang(Metal metal)
        {
            idle = 0;
            for (int i = 0; i < 6; i++)
            {
                var cup = Battery.cups[i / 2];
                bool right = i % 2 == 1;
                if ((right ? cup.right : cup.left) != Metal.None && (right ? cup.rightLife : cup.leftLife) > 0) continue;
                Battery.Put(i / 2, right, metal); Hung(i);
                return;
            }
            Say("ყველა ადგილი დაკავებულია", "შეეხე ფირფიტის თავს, რომ ამოიღო.");
        }
        private void Hung(int slot)
        {
            Done();
            if (Audible) AmbientAudio.Instance?.Clink(1.1f);
            Juice.Bounce((slot % 2 == 1 ? cups[slot / 2].RightStrip : cups[slot / 2].LeftStrip).transform);
        }

        /// <summary>A tapped liquid goes to the first cup it suits: with strips and no water, or without salt.</summary>
        private void Serve(string part)
        {
            int pick = -1;
            for (int i = 2; i >= 0; i--)
            {
                var cup = Battery.cups[i];
                if (part == "salt" ? cup.mix.water > 0.5f && cup.Strength < 0.2f : cup.mix.water < SaltCup.Capacity - 0.5f && (cup.left != Metal.None || cup.right != Metal.None)) pick = i;
            }
            if (part == "salt") for (int i = 0; i < 3; i++) if (Battery.cups[i].mix.water > 0.5f && (pick < 0 || Battery.cups[i].Strength < Battery.cups[pick].Strength - 0.01f)) pick = i; // the weakest first
            if (pick < 0) { idle = 0; Say(part == "salt" ? "ჯერ წყალი ჩაასხი" : "ჯერ ფირფიტები ჩაკიდე", ""); return; }
            Into(part, pick);
        }

        private void Into(string part, int cup)
        {
            idle = 0;
            bool moved = part == "beaker" ? Lab.PourCup(cup) : part == "water" ? Lab.WaterCup(cup) : Lab.SpoonCup(cup);
            if (moved) { if (Audible) { if (part == "salt") AmbientAudio.Instance?.Drop(1.4f); else AmbientAudio.Instance?.Splash(); } Done(); return; }
            var mix = Battery.cups[cup].mix;
            if (part != "salt") Say("ეს ჭიქა სავსეა", "შეეხე ჭიქას, რომ დაცალო.");
            else if (Lab.jar < SaltLab.Spoon) Say("მარილი აღარ გაქვს", "კრისტალების მაგიდასთან აიღე, ან გაფილტრული მარილწყალი მოიტანე.");
            else Say(mix.water <= 0.5f ? "ჯერ წყალი ჩაასხი" : "მეტი მარილი აღარ გაიხსნება", "");
        }

        /// <summary>After anything that moved: sound, tray, what the lamp says about it, and a save.</summary>
        private void Done()
        {
            idle = 0; hinted = "";
            AudioManager.Instance?.Click();
            Tray(); Report();
            GameSaveManager.Instance.Commit();
        }

        /// <summary>What the row does now. An unfinished row is not a mistake, so it stays quiet; a finished one that is dark says why.</summary>
        private void Report()
        {
            var state = Battery.Look(out _);
            switch (state)
            {
                case SaltBattery.State.Lit: Say(Battery.Brightness > 0.7f ? "ნათურა კაშკაშებს!" : "ნათურა აინთო!", Lab.Lent ? "შენი მარილწყალი დენს ატარებს! საკუთარ მაგიდაზე სხვა ლითონებსაც სცდი და სქემებსაც შეინახავ." : Battery.CanKeep ? "სქემას სახელი დაარქვი და შეინახე, ან სხვანაირად სცადე." : ""); break;
                case SaltBattery.State.Weak: Say(Number(Battery.Volts) + " ვოლტი", Lab.Lent && System.Array.Exists(Battery.cups, c => !c.Used) ? "ცოტა აკლია: კიდევ ერთი ჭიქა ააწყვე." : "ნათურა წითელ ხაზს ზემოთ ინთება."); break;
                case SaltBattery.State.Reversed: Say("ისარი უკან გადაიხარა", "ნათურა დენს მხოლოდ ერთი მიმართულებით ატარებს."); break;
                case SaltBattery.State.SameMetals: Say("ორი ერთნაირი ლითონი", "მათ შორის ძაბვა არ ჩნდება."); break;
                case SaltBattery.State.NoSalt: Say("ძაბვა არის, შუქი კი არა", "უმარილო წყალი დენს თითქმის არ ატარებს."); break;
                case SaltBattery.State.Worn: Say("ფირფიტა გაილია", "ლითონი წყალში გაიხსნა. ახალი ჩაკიდე."); break;
                default: Say("", ""); break;
            }
            if (state == SaltBattery.State.Lit && last != SaltBattery.State.Lit) { Juice.Bounce(bulb.transform); Juice.Sparkle(bulb.rectTransform); }
            last = state;
        }

        // ------------------------------------------------------------ every frame

        private void Update()
        {
            var area = scene.Stage.rect;
            board.localScale = Vector3.one * Mathf.Min(area.width / Board.x, area.height / Board.y);
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (Battery.Look(out _) != last) { Tray(); Report(); } // a strip ran out while watching
            Paint(dt);
            idle += dt;
            if (!Battery.worked) { Teach(); return; }
            guide.Say(null);
            if (idle < 20 || LabUI.Root.GetComponentInChildren<GhostHand>() != null) return;
            var (text, from, to) = NextHint();
            if (text == null || hinted == text) return;
            hinted = text;
            Say(scene.Headline.text, text);
        }

        /// <summary>Until the lamp has worked once, the teacher says every next step; what just happened is read first.</summary>
        private void Teach()
        {
            bool told = scene.Headline.text != "" || scene.Detail.text != "";
            if (told && Time.unscaledTime - saidAt < 3) { guide.Say(null); return; }
            if (told) Say("", "");
            var (text, from, to) = NextHint();
            guide.Say(text, from, to);
        }

        private void Paint(float dt)
        {
            float ease = 1 - Mathf.Exp(-7 * dt), current = Battery.Brightness;
            shownVolts = Mathf.Lerp(shownVolts, Battery.Volts, ease); shownLight = Mathf.Lerp(shownLight, current, ease);
            for (int i = 0; i < 3; i++)
            {
                var cup = Battery.cups[i]; var view = cups[i];
                view.Bridge.enabled = !cup.Used;
                Hanging(view.LeftStrip, cup.left, cup.leftLife); Hanging(view.RightStrip, cup.right, cup.rightLife);
                SaltBench.Set(view.Liquid, 100 * Mathf.Clamp01(cup.mix.water / SaltCup.Capacity)); SaltBench.Tint(view.Liquid, cup.mix);
                // Magnesium fizzes in salt water by itself: that is why it runs out sooner.
                bool fizz = cup.Strength > 0.005f && !Juice.Calm;
                for (int n = 0; n < view.Bubbles.Length; n++)
                {
                    bool right = n % 2 == 1;
                    view.Bubbles[n].enabled = fizz && (right ? cup.right == Metal.Magnesium && cup.rightLife > 0 : cup.left == Metal.Magnesium && cup.leftLife > 0);
                    float k = Mathf.Repeat(Time.unscaledTime * 0.5f + n * 0.31f, 1);
                    view.Bubbles[n].rectTransform.anchoredPosition = new Vector2((right ? Side : -Side) + (n < 2 ? 17 : -17), 16 - CupHeight / 2 + k * 82);
                }
            }
            lever.localRotation = Quaternion.Euler(0, 0, Battery.closed ? 0 : 32);
            bulb.color = Color.Lerp(new Color32(128, 66, 62, 255), new Color32(255, 150, 110, 255), shownLight > 0.02f ? 0.35f + shownLight * 0.65f : 0);
            shine.color = new Color(1, 0.55f, 0.4f, shownLight * 0.85f);
            needle.localRotation = Quaternion.Euler(0, 0, -Mathf.Clamp(shownVolts, -SaltBattery.MaxVolts, SaltBattery.MaxVolts) / SaltBattery.MaxVolts * 60);
            Set(volts, Number(Battery.Volts) + " ვ"); Set(light, Battery.Lit ? "შუქი " + Mathf.RoundToInt(current * 100) + "%" : "");
            for (int i = 0; i < flow.Length; i++)
            {
                flow[i].enabled = Battery.Lit && !Juice.Calm;
                if (!flow[i].enabled) continue;
                bool to = i < 7; // the longer wire carries more of the dots, at the same pace
                var path = to ? ToLamp : FromLamp;
                flow[i].rectTransform.anchoredPosition = Along(path, Mathf.Repeat(Time.unscaledTime * (40 + 90 * current) / Length(path) + (to ? i / 7f : i / 3f), 1));
            }
            float pulse = Juice.Calm ? 0.45f : 0.4f + 0.15f * Mathf.Sin(Time.unscaledTime * 5);
            bool strip = System.Enum.TryParse(lifted, out Metal _);
            for (int i = 0; i < halos.Length; i++)
            {
                bool on = lifted != null && (strip || lifted != "salt" || Battery.cups[i / 2].mix.water > 0.5f);
                halos[i].color = on ? new Color(1, 0.86f, 0.5f, pulse) : Color.clear;
            }
        }
        private static void Set(TMP_Text label, string text) { if (label.text != text) label.text = text; }

        private static void Hanging(Image image, Metal metal, float life)
        {
            image.enabled = metal != Metal.None;
            if (metal == Metal.None) return;
            image.color = Shade(metal);
            // It gets thinner as it dissolves; a used-up strip ends above the water.
            image.rectTransform.pivot = new Vector2(0.5f, 1); image.rectTransform.anchoredPosition = new Vector2(image.rectTransform.anchoredPosition.x, Clips + 6);
            image.rectTransform.sizeDelta = new Vector2(12 + 18 * life, life > 0 ? 160 : 58);
        }

        /// <summary>The point a share of the way (0 to 1) along a wire.</summary>
        private static Vector2 Along(Vector2[] path, float share)
        {
            float left = share * Length(path);
            for (int n = 0; n + 1 < path.Length; n++)
            {
                float part = Vector2.Distance(path[n], path[n + 1]);
                if (left <= part) return Vector2.Lerp(path[n], path[n + 1], left / part);
                left -= part;
            }
            return path[path.Length - 1];
        }
        private static float Length(Vector2[] path) { float sum = 0; for (int n = 0; n + 1 < path.Length; n++) sum += Vector2.Distance(path[n], path[n + 1]); return sum; }

        // ------------------------------------------------------------ guidance

        public void Help()
        {
            var shown = LabUI.Root.GetComponentInChildren<GhostHand>();
            if (shown != null) Destroy(shown.gameObject);
            var (text, from, to) = NextHint();
            idle = 0; hinted = text ?? "";
            if (from != null) GhostHand.Drag(from, to);
            Say("", text ?? "სხვა ლითონებით ან ნაკლები ჭიქით სცადე. რომელი უფრო დიდხანს ანათებს?");
        }

        /// <summary>Where salt comes from when none is at hand: the tube leaves no beaker to carry.</summary>
        private static string Fetch => Lab.tube ? "მარილი კრისტალების მაგიდიდან აიღე, როცა ჯამი გაშრება." : "ფილტრთან კიდევ ერთი ულუფა გაატარე და სავსე ჭიქა აქ მოიტანე.";

        private (string, RectTransform, RectTransform) NextHint()
        {
            var state = Battery.Look(out int cup);
            RectTransform Hole(int i, bool right) => halos[i * 2 + (right ? 1 : 0)].rectTransform;
            switch (state)
            {
                case SaltBattery.State.Nothing: return ("ჭიქაში ორი სხვადასხვა ლითონი ჩაკიდე.", Tile("Zinc"), Hole(0, false));
                case SaltBattery.State.NoStrip:
                    bool right = Battery.cups[cup].right == Metal.None;
                    return ("ამ ჭიქას მეორე ლითონიც სჭირდება.", Tile(right ? "Copper" : "Zinc"), Hole(cup, right));
                case SaltBattery.State.NoWater: 
                    if (Tile("beaker") == null && Lab.jar < SaltLab.Spoon) return (Fetch, scene.Back, null);
                    return (Tile("beaker") != null ? "ჭიქაში მარილწყალი ჩაასხი." : "ჭიქაში წყალი ჩაასხი და მარილი ჩაყარე.", Tile("beaker") ?? Tile("water"), Hole(cup, false));
                case SaltBattery.State.NoSalt: return Lab.jar >= SaltLab.Spoon ? ("წყალში მარილი ჩაყარე.", Tile("salt"), Hole(cup, false)) : (Fetch, scene.Back, null);
                case SaltBattery.State.Worn: return ("გალეული ფირფიტა ახლით შეცვალე.", Tile(Battery.cups[cup].leftLife <= 0 ? "Zinc" : "Copper"), Hole(cup, Battery.cups[cup].leftLife > 0));
                case SaltBattery.State.SwitchedOff: return ("ჩამრთველს შეეხე.", knob, null);
                case SaltBattery.State.Reversed: return ("ფირფიტებს ადგილები გაუცვალე.", null, null);
                case SaltBattery.State.SameMetals: return ("ერთ-ერთი ფირფიტა სხვა ლითონით შეცვალე.", null, null);
                case SaltBattery.State.Weak:
                    foreach (var c in Battery.cups) if (!c.Used) return ("კიდევ ერთი ჭიქა ააწყვე: მათი ძაბვა იკრიბება.", Tile("Zinc"), Hole(System.Array.IndexOf(Battery.cups, c), false));
                    return ("ლითონების სხვა წყვილი სცადე: ზოგი მეტ ძაბვას იძლევა.", null, null);
                default: return default;
            }
        }

        private static bool Audible => !GameSaveManager.Instance.Data.effectsOff;
        private void Say(string head, string why) { saidAt = Time.unscaledTime; scene.Headline.color = LabUI.Green; scene.Headline.text = head; scene.Detail.text = why; }

        // ------------------------------------------------------------ the player's own designs

        /// <summary>Name and keep the circuit that is lit now, or hang the strips of one kept earlier.</summary>
        public void Designs()
        {
            idle = 0;
            var window = LabUI.Window("ჩემი სქემები", 900, 600);
            window.Card.GetComponent<Image>().color = UiTokens.Enamel;
            if (Battery.CanKeep)
            {
                var row = Row(window);
                var name = LabUI.Input(row, "დაარქვი სახელი"); name.characterLimit = 20; name.textComponent.richText = false;
                Choice(row, "შევინახავ", UiTokens.Brass, 220, () => { if (Battery.Keep(name.text)) { GameSaveManager.Instance.Commit(); if (Audible) AmbientAudio.Instance?.Sparkle(); } window.Close(); });
            }
            foreach (var kept in Battery.designs)
            {
                var design = kept;
                var row = Row(window);
                var picture = LabUI.Panel(row, "სქემა", new Color32(38, 74, 112, 255));
                LabUI.Size(picture.gameObject, 84, 190, 0);
                for (int i = 0; i < 6; i++)
                {
                    var metal = SaltBattery.Read(design.metals, i);
                    float x = (i / 2 - 1) * 58 + (i % 2 == 0 ? -11 : 11);
                    if (i % 2 == 0) ReactionWorkbench.Rect(picture.transform, "ჭიქა", new Vector2(x + 11, -14), new Vector2(44, 40), new Color(1, 1, 1, 0.18f));
                    if (metal != Metal.None) ReactionWorkbench.Rect(picture.transform, "ფირფიტა", new Vector2(x, 0), new Vector2(9, 58), Shade(metal));
                }
                var text = LabUI.Text(row, design.name + "\n" + Number(design.volts) + " ვოლტი", UiTokens.Body, UiTokens.Ink);
                text.richText = false; text.alignment = TextAlignmentOptions.Left; text.enableAutoSizing = true; text.fontSizeMin = UiTokens.Minimum; text.fontSizeMax = UiTokens.Body;
                LabUI.Size(text.gameObject, 84, 0, 1);
                Choice(row, "ავაწყობ", UiTokens.Brass, 190, () => { Lab.Rebuild(design); window.Close(); Done(); });
                Choice(row, "წაშლა", UiTokens.Paper, 150, () => { Battery.designs.Remove(design); GameSaveManager.Instance.Commit(); window.Close(); });
            }
            string note = Battery.CanKeep ? "" : Battery.designs.Count >= SaltBattery.MaxDesigns ? "სამი სქემა უკვე შენახულია. ახლისთვის ერთი წაშალე." : Battery.Lit ? "ეს სქემა უკვე შენახულია." : "აანთე ნათურა, დაარქვი შენს სქემას სახელი და შეინახე.";
            if (note == "") return;
            var words = LabUI.Text(window.Body, note, UiTokens.Body, UiTokens.Ink);
            words.alignment = TextAlignmentOptions.Center; LabUI.Size(words.gameObject, 72);
        }
        private static Transform Row(LabWindow window)
        {
            var row = LabUI.Row(window.Body, "სქემა", 14);
            LabUI.Size(row.gameObject, 96);
            return row.transform;
        }
        private static void Choice(Transform row, string label, Color color, float width, System.Action act)
        {
            var button = LabUI.Button(row, label, act, UiTokens.Primary);
            button.GetComponent<Image>().color = color; LabUI.Size(button.gameObject, UiTokens.Primary, width, 0);
            BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label);
        }

        /// <summary>The blueprint: two cups in a row and a lamp. How many cups and which metals is left to the player.</summary>
        internal static void Drawing(RectTransform sheet, float scale)
        {
            Color line = new Color32(206, 228, 240, 255), gold = UiTokens.Gold;
            sheet = SaltBench.Scaled(sheet, scale); sheet.anchoredPosition = new Vector2(20, 14) * scale; // centred on the paper
            void L(float x0, float y0, float x1, float y1, float w, Color c) => SaltBench.Segment(sheet, new Vector2(x0, y0), new Vector2(x1, y1), w, c);
            foreach (float x in new[] { -155f, -20f })
            {
                L(x - 45, 0, x - 45, -85, 5, line); L(x + 45, 0, x + 45, -85, 5, line); L(x - 45, -85, x + 45, -85, 5, line); L(x - 41, -22, x + 41, -22, 3, line);
                L(x - 20, 45, x - 20, -70, 10, line); L(x + 20, 45, x + 20, -70, 10, new Color32(224, 133, 102, 255)); // two different metals
            }
            L(-135, 55, -40, 55, 4, gold); L(0, 55, 90, 55, 4, gold); L(90, 55, 90, 15, 4, gold);
            L(-175, 55, -210, 55, 4, gold); L(-210, 55, -210, -108, 4, gold); L(-210, -108, 150, -108, 4, gold); L(150, -108, 150, 15, 4, gold); L(90, 15, 150, 15, 4, gold);
            for (int i = 0; i < 12; i++)
            {
                float a = i * Mathf.PI / 6, b = a + Mathf.PI / 6;
                L(120 + 26 * Mathf.Cos(a), 48 + 26 * Mathf.Sin(a), 120 + 26 * Mathf.Cos(b), 48 + 26 * Mathf.Sin(b), 5, line);
                if (i < 7) L(120 + 38 * Mathf.Cos(a), 48 + 38 * Mathf.Sin(a), 120 + 52 * Mathf.Cos(a), 48 + 52 * Mathf.Sin(a), 4, gold);
            }
        }

        private static Sprite strip, spoon;
        private static Sprite Strip => strip ??= PixelArt.Make(14, 26, (x, y) => x < 3 || x > 10 ? Color.clear : x == 3 || x == 10 || y == 0 || y == 25 ? (Color)RoomArt.Ink : y > 21 && x > 5 && x < 8 ? (Color)RoomArt.Ink : x == 5 ? Color.white : new Color(0.88f, 0.88f, 0.88f));
        private static Sprite Spoon => spoon ??= PixelArt.Make(28, 16, (x, y) =>
        {
            float d = Vector2.Distance(new Vector2(x, y * 1.4f), new Vector2(7.5f, 9));
            if (y > 5 && y < 13 && Mathf.Abs(x - 7.5f) < 13 - y) return y == 12 || Mathf.Abs(x - 7.5f) > 11.5f - y ? new Color32(170, 190, 204, 255) : Color.white; // the heap
            return d < 8 && y < 7 ? (Color)RoomArt.Ink : x > 13 && y > 4 && y < 8 ? (Color)RoomArt.Steel : Color.clear;
        });
    }
}
