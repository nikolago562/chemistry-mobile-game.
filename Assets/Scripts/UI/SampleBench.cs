using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Wish = ChemistryGame.SaltSchool.Wish;

namespace ChemistryGame
{
    /// <summary>
    /// Nika's test table (HANDOFF, Rework 3): four unnamed cups, a tester whose bulb shows how well each conducts, and a
    /// light waiting for the right one. Everything is the school's own, so the player can come with empty hands.
    /// </summary>
    public sealed class SampleBench : MonoBehaviour
    {
        public static SampleBench Current { get; private set; }
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        private static SaltSchool School => Lab.school;

        // Board space, as in SaltBench: 1000 × 440, origin in the middle.
        private static readonly Vector2 Board = new Vector2(1000, 440);
        private const float Table = -185, SnapDistance = 130;
        public static readonly Vector2 LightAt = new Vector2(375, Table + 150);
        public static Vector2 CupAt(int cup) => new Vector2(-385 + cup * 165, Table + 65);

        private BenchScene scene;
        private RectTransform board, probe;
        private readonly RectTransform[] cups = new RectTransform[4];
        private readonly Image[] marks = new Image[4];
        private readonly TMP_Text[] names = new TMP_Text[4];
        private readonly Image[] halos = new Image[5];
        private Image probeBulb, probeGlow, product, productGlow;
        private RectTransform probeTile;
        private int[] samples;
        private int at = -1, tested;
        private Wish wish;
        private float shownProbe, shownProduct, product01;
        private bool made;
        private string lifted;
        private Action<int> finished;

        public RectTransform BoardRect => board;
        public RectTransform ProbeTile => probeTile;
        public string Headline => scene.Headline.text;
        public int[] Samples => samples;

        /// <param name="done">Told the pay whenever a light is finished.</param>
        public static SampleBench Open(Action<int> done)
        {
            if (Current != null) return Current;
            var scene = BenchScene.Open("ნიკას სანათები", null, "ზონდში პატარა ბატარეაა", "ნათურის სიკაშკაშე გვიჩვენებს, რამდენად კარგად ატარებს სითხე დენს. მოდელი გამარტივებულია. შტეფსელთან და კედლის დენთან ასეთ ცდას ნუ ჩაატარებ!");
            var bench = scene.Window.gameObject.AddComponent<SampleBench>();
            bench.scene = scene; bench.finished = done; Current = bench;
            scene.Window.Closed += () => { if (Current == bench) Current = null; };
            bench.Build();
            bench.Next();
            bench.board.localScale = Vector3.zero; // laid out on its first Update
            return bench;
        }
        public void Close() => scene.Window.Close();

        private Image Box(string name, Vector2 where, Vector2 size, Color color, Sprite sprite = null) => ReactionWorkbench.Rect(board, name, where, size, color, sprite);

        private void Build()
        {
            board = (RectTransform)LabUI.Object(scene.Stage, "დაფა").transform;
            board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = Board;
            Box("მაგიდის წინა მხარე", new Vector2(0, Table - 45), new Vector2(2600, 90), new Color32(150, 112, 74, 255));
            Box("მაგიდა", new Vector2(0, Table - 7), new Vector2(2600, 14), new Color32(214, 180, 132, 255));
            var caption = scene.Stage.GetComponentInChildren<TMP_Text>().rectTransform;
            caption.anchorMin = caption.anchorMax = caption.pivot = new Vector2(0, 1); caption.anchoredPosition = new Vector2(16, -10);
            scene.Stage.gameObject.AddComponent<RectMask2D>();
            for (int i = 0; i < 5; i++) halos[i] = Box("სად", i < 4 ? CupAt(i) : LightAt, Vector2.one * 250, Color.clear, DecorArt.Soft());
            for (int i = 0; i < 4; i++)
            {
                int cup = i;
                var root = cups[i] = (RectTransform)LabUI.Object(board, "სინჯი").transform;
                root.anchorMin = root.anchorMax = new Vector2(0.5f, 0.5f); root.anchoredPosition = CupAt(i); root.sizeDelta = new Vector2(120, 130);
                SaltBench.Set(SaltBench.Level(root, new Vector2(0, -59), 108, new Color32(178, 218, 230, 215)), 88);
                SaltBench.Glass(root, 120, 130, false);
                names[i] = SaltBench.Label("", new Vector2(0, -16), 22, root); names[i].color = UiTokens.Ink; names[i].rectTransform.sizeDelta = new Vector2(112, 70); names[i].textWrappingMode = TextWrappingModes.NoWrap; names[i].enableAutoSizing = true; names[i].fontSizeMin = 14; names[i].fontSizeMax = 22;
                marks[i] = Box("შედეგი", CupAt(i) + new Vector2(0, 218), Vector2.one * 40, Color.clear, ReactionWorkbench.Disc);
                SaltBench.Tap(root, () => Probe(cup), new Vector2(20, 30));
                BenchDrag.On(root.gameObject, BenchArt.Beaker, Color.white, (RectTransform)LabUI.Root, e => { if (Vector2.Distance(At(e), LightAt) < SnapDistance) Pour(cup); }).Lift(up => lifted = up ? "cup" : null);
            }
            probe = (RectTransform)LabUI.Object(board, "ზონდი").transform;
            probe.anchorMin = probe.anchorMax = new Vector2(0.5f, 0.5f);
            foreach (float x in new[] { -17f, 17f }) ReactionWorkbench.Rect(probe, "ელექტროდი", new Vector2(x, -30), new Vector2(8, 130), RoomArt.Steel);
            ReactionWorkbench.Rect(probe, "სახელური", new Vector2(0, 52), new Vector2(74, 44), RoomArt.Ink);
            ReactionWorkbench.Rect(probe, "სახელური", new Vector2(0, 52), new Vector2(62, 32), RoomArt.Brass);
            probeGlow = ReactionWorkbench.Rect(probe, "შუქი", new Vector2(0, 98), Vector2.one * 230, Color.clear, DecorArt.Soft());
            ReactionWorkbench.Rect(probe, "ნათურა", new Vector2(0, 98), Vector2.one * 52, RoomArt.Ink, ReactionWorkbench.Disc);
            probeBulb = ReactionWorkbench.Rect(probe, "ნათურა", new Vector2(0, 98), Vector2.one * 42, Color.white, ReactionWorkbench.Disc);

            Box("სანათის სადგამი", new Vector2(LightAt.x, Table + 8), new Vector2(130, 16), RoomArt.Ink);
            productGlow = Box("შუქი", LightAt, Vector2.one * 430, Color.clear, DecorArt.Soft());
            product = Box("სანათი", LightAt, new Vector2(195, 260), Color.white);
            product.preserveAspect = true;
        }

        /// <summary>Another light with four other cups.</summary>
        private void Next()
        {
            samples = School.Cups(); wish = School.Wanted; made = false; at = -1; tested = 0; product01 = 0;
            for (int i = 0; i < 4; i++) { names[i].text = ""; marks[i].color = Color.clear; }
            product.sprite = LabSchool.LightSprite(wish, 0, 0);
            Say(wish == Wish.Bright ? "ეს ფანარი კაშკაშა უნდა იყოს" : wish == Wish.Dim ? "ეს ღამის სანათი ოდნავ უნდა ბჟუტავდეს" : "ამ ბურთის სითხემ დენი არ უნდა გაატაროს",
                "ჩადე ზონდი ჭიქებში და შეადარე.");
            Tray();
        }

        private void Tray()
        {
            Ui.Clear(scene.Tray); probeTile = null; lifted = null;
            if (made)
            {
                SaltBench.Tile(scene, "კიდევ ერთი", LabSchool.LightSprite(School.Wanted, 0, 0), Color.white, Next, _ => { }, _ => { });
                SaltBench.Tile(scene, "კედლის ნახვა", LabSchool.LightSprite(wish, 1, 0), Color.white, Close, _ => { }, _ => { });
                return;
            }
            probeTile = SaltBench.Tile(scene, "ზონდი", ProbeIcon, Color.white, () => Probe((at + 1) % 4), e => DropProbe(At(e)), up => lifted = up ? "probe" : null);
            if (at >= 0) SaltBench.Tile(scene, "სანათში ჩასხმა", BenchArt.Beaker, Color.white, () => Pour(at), e => { if (Vector2.Distance(At(e), LightAt) < SnapDistance) Pour(at); }, up => lifted = up ? "cup" : null);
        }

        private Vector2 At(PointerEventData e) =>
            RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var local) ? local : Vector2.one * 9999;

        public void DropProbe(Vector2 where)
        {
            int best = 0;
            for (int i = 1; i < 4; i++) if (Vector2.Distance(where, CupAt(i)) < Vector2.Distance(where, CupAt(best))) best = i;
            if (Vector2.Distance(where, CupAt(best)) > SnapDistance) { AudioManager.Instance?.Hover(); Say("ცოტა ახლოს მიიტანე", ""); return; }
            Probe(best);
        }

        /// <summary>The tester stands in this cup and its bulb answers; the mark above the cup remembers.</summary>
        public void Probe(int cup)
        {
            if (made) return;
            bool first = at < 0;
            at = cup; tested |= 1 << cup;
            var kind = SaltSchool.Suits(samples[cup]);
            marks[cup].color = Bulb(Shown(cup));
            if (Audible) { AmbientAudio.Instance?.Drop(1.1f); if (kind != Wish.Sealed) AmbientAudio.Instance?.Clink(kind == Wish.Bright ? 1.6f : 1f); }
            Say(kind == Wish.Bright ? "კაშკაშებს!" : kind == Wish.Dim ? "ოდნავ ბჟუტავს" : "არ ანათებს",
                tested == 15 ? "ყველა შედარებულია. შესაფერისი ჭიქა სანათთან მიიტანე." : "სხვა ჭიქაც სცადე, ან ეს ჩაასხი სანათში.");
            if (first) Tray();
        }

        /// <summary>The chosen liquid goes into the light, and the light shows whether it suits.</summary>
        public void Pour(int cup)
        {
            if (made) return;
            var (name, flow, why) = SaltSchool.Samples[samples[cup]];
            names[cup].text = name.Replace(' ', '\n');
            product01 = wish == Wish.Sealed ? Mathf.Max(0, 1 - flow * 1.6f) : flow; // a conducting liquid drains the ball's own battery
            if (Audible) AmbientAudio.Instance?.Splash();
            made = School.Fill(samples[cup], Lab, out int pay);
            product.sprite = LabSchool.LightSprite(wish, product01 > 0.2f ? 1 : 0, 0);
            if (!made)
            {
                Say(wish == Wish.Sealed ? "დენი სითხეში გაიპარა" : flow == 0 ? "ბნელა" : wish == Wish.Bright ? "ძლივს ბჟუტავს" : "თვალს ჭრის!", name + ": " + why + " სხვა სცადე.");
                Juice.Bounce(product.rectTransform);
                return;
            }
            Say(wish == Wish.Bright ? "ფანარი კაშკაშებს!" : wish == Wish.Dim ? "ზუსტად ისე ბჟუტავს!" : "ბურთი ბრწყინავს!", name + ": " + why + (pay > 0 ? "  +" + pay : ""));
            Juice.Bounce(product.rectTransform); Juice.Sparkle(product.rectTransform, 12);
            if (Audible) AmbientAudio.Instance?.Sparkle();
            Tray();
            finished?.Invoke(pay);
        }

        private float Shown(int cup) => SaltSchool.Samples[samples[cup]].flow;
        private static Color Bulb(float level) => Color.Lerp(new Color32(96, 104, 104, 255), new Color32(255, 226, 110, 255), level <= 0 ? 0 : 0.3f + 0.7f * level);
        private static bool Audible => !GameSaveManager.Instance.Data.effectsOff;
        private void Say(string head, string why) { scene.Headline.color = LabUI.Green; scene.Headline.text = head; scene.Detail.text = why; }

        private void Update()
        {
            var area = scene.Stage.rect;
            board.localScale = Vector3.one * Mathf.Min(area.width / Board.x, area.height / Board.y);
            float ease = 1 - Mathf.Exp(-8 * Mathf.Min(Time.unscaledDeltaTime, 0.05f));
            shownProbe = Mathf.Lerp(shownProbe, at >= 0 ? Shown(at) : 0, ease);
            shownProduct = Mathf.Lerp(shownProduct, product01, ease);
            probe.gameObject.SetActive(at >= 0);
            if (at >= 0) probe.anchoredPosition = Vector2.Lerp(probe.anchoredPosition, CupAt(at) + new Vector2(0, 40), ease * 2);
            probeBulb.color = Bulb(shownProbe); probeGlow.color = new Color(1f, 0.86f, 0.45f, 0.9f * shownProbe);
            product.color = Color.Lerp(product01 > 0.2f ? new Color(0.5f, 0.52f, 0.5f) : Color.white, Color.white, shownProduct * (wish == Wish.Dim ? 2 : 1)); // a weak current barely lights it
            productGlow.color = new Color(1f, 0.86f, 0.5f, 0.75f * shownProduct);
            float glow = Juice.Calm ? 0.5f : 0.45f + 0.2f * Mathf.Sin(Time.unscaledTime * 6);
            for (int i = 0; i < 5; i++)
                halos[i].color = new Color(UiTokens.Gold.r, UiTokens.Gold.g, UiTokens.Gold.b, !made && (i == 4 ? lifted == "cup" || lifted == null && tested == 15 : lifted == "probe" || lifted == null && tested == 0) ? glow : 0);
        }

        private static Sprite ProbeIcon => DecorArt.Paint("sample_probe", 16, 26, p =>
        {
            p.Fill(4, 0, 5, 12, RoomArt.Steel); p.Fill(10, 0, 11, 12, RoomArt.Steel); p.Box(2, 11, 13, 17, RoomArt.Brass, RoomArt.Ink);
            p.Disc(7.5f, 21, 4.4f, RoomArt.Ink); p.Disc(7.5f, 21, 3.4f, new Color32(255, 226, 110, 255));
        }, LabFixtures.PixelsPerUnit);
    }
}
