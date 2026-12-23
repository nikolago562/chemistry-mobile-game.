using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Stage = ChemistryGame.SaltValve.Stage;

namespace ChemistryGame
{
    /// <summary>
    /// The ink comparison up close: dot two inks on a strip, stand it in water, take it out at the mark and find the reference's
    /// twin. The school's strip lives only while the window is open; the one at home is the lab's, and climbs without the player.
    /// </summary>
    public sealed class InkBench : MonoBehaviour
    {
        public static InkBench Current { get; private set; }
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        private static SaltInk Ink => Lab.school.ink;

        // Board space, as in SaltBench: 1000 × 440, origin in the middle.
        private static readonly Vector2 Board = new Vector2(1000, 440);
        private const float Table = -185, StripX = -190, ReferenceX = 60, Low = -100, Span = 270, Wet = -28;
        public static readonly Vector2 StripAt = new Vector2(StripX, 15), ReferenceAt = new Vector2(ReferenceX, 15);

        private BenchScene scene;
        private RectTransform board, paper, sample;
        private Guide guide;
        private float saidAt = -9;
        private readonly System.Collections.Generic.Dictionary<string, RectTransform> tiles = new System.Collections.Generic.Dictionary<string, RectTransform>();
        private Image damp, haloStrip, haloReference;
        private readonly Image[] dots = new Image[2];
        private readonly Image[,] bands = new Image[2, 3];
        private readonly Image[] reference = new Image[3], guides = new Image[3];
        private readonly TMP_Text[] numbers = new TMP_Text[2];
        private GameObject arm;
        private InkStrip strip;
        private bool home, found;
        private int round;
        private string tray;

        public InkStrip Strip => strip;
        public string Headline => scene.Headline.text;
        public string Advice => guide.Words;

        public static InkBench Open(bool atHome, System.Action closed = null)
        {
            if (Current != null) return Current;
            var scene = BenchScene.Open("მელნების მაგიდა", null, "ფერები ქაღალდზე იყოფა", "წყალი ქაღალდზე ადის და საღებავებს მიათრევს: ზოგი შორს მიჰყვება, ზოგი ქაღალდს ეკვრის. ერთნაირი სურათი ნიშნავს, რომ ამ ნაკრებში მელნები ერთნაირად იქცევა.");
            var bench = scene.Window.gameObject.AddComponent<InkBench>();
            bench.scene = scene; bench.home = atHome; Current = bench;
            scene.Window.Closed += () => { if (Current == bench) Current = null; GameSaveManager.Instance.Commit(); closed?.Invoke(); };
            bench.Build(); bench.guide = Guide.Under(scene); bench.Next();
            bench.board.localScale = Vector3.zero; // laid out on its first Update
            return bench;
        }
        public void Close() => scene.Window.Close();

        private Image Box(string name, Vector2 where, Vector2 size, Color color, Sprite sprite = null) => ReactionWorkbench.Rect(board, name, where, size, color, sprite);
        private static float Y(float share) => Low + share * Span;

        private void Build()
        {
            board = (RectTransform)LabUI.Object(scene.Stage, "დაფა").transform;
            board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = Board;
            var caption = scene.Stage.GetComponentInChildren<TMP_Text>().rectTransform;
            caption.anchorMin = caption.anchorMax = caption.pivot = new Vector2(0, 1); caption.anchoredPosition = new Vector2(16, -10);
            scene.Stage.gameObject.AddComponent<RectMask2D>();
            Box("მაგიდის წინა მხარე", new Vector2(0, Table - 45), new Vector2(2600, 90), new Color32(150, 112, 74, 255));
            Box("მაგიდა", new Vector2(0, Table - 7), new Vector2(2600, 14), new Color32(214, 180, 132, 255));
            haloStrip = Box("სად", StripAt, new Vector2(330, 480), Color.clear, DecorArt.Soft());
            haloReference = Box("სად", ReferenceAt, new Vector2(270, 480), Color.clear, DecorArt.Soft());

            var liftArm = LabUI.Object(board, "ამწე"); arm = liftArm;
            var lift = (RectTransform)liftArm.transform; lift.anchorMin = lift.anchorMax = new Vector2(0.5f, 0.5f); lift.anchoredPosition = Vector2.zero;
            ReactionWorkbench.Rect(lift, "ბოძი", new Vector2(StripX - 130, 5), new Vector2(16, 380), RoomArt.Ink); ReactionWorkbench.Rect(lift, "ბოძი", new Vector2(StripX - 130, 5), new Vector2(8, 374), RoomArt.Brass);
            ReactionWorkbench.Rect(lift, "ძირი", new Vector2(StripX - 130, Table + 6), new Vector2(70, 12), RoomArt.Ink);
            ReactionWorkbench.Rect(lift, "მკლავი", new Vector2(StripX - 65, 188), new Vector2(150, 14), RoomArt.Ink); ReactionWorkbench.Rect(lift, "მკლავი", new Vector2(StripX - 65, 188), new Vector2(142, 6), RoomArt.Brass);

            paper = Sheet("ზოლი", StripX, 140);
            damp = ReactionWorkbench.Rect(paper, "სისველე", Vector2.zero, new Vector2(134, 0), new Color(0.45f, 0.7f, 0.95f, 0.28f)); damp.rectTransform.pivot = new Vector2(0.5f, 0); damp.rectTransform.anchoredPosition = new Vector2(0, -165);
            for (int i = 0; i < 2; i++)
            {
                float x = i == 0 ? -33 : 33;
                for (int b = 0; b < 3; b++) bands[i, b] = ReactionWorkbench.Rect(paper, "ფერი", new Vector2(x, 0), new Vector2(46, 16), Color.clear, ReactionWorkbench.Disc);
                dots[i] = ReactionWorkbench.Rect(paper, "წერტილი", new Vector2(x, Low - 15), Vector2.one * 26, Color.clear, ReactionWorkbench.Disc);
                numbers[i] = SaltBench.Label("", new Vector2(x, 146), 24, paper); numbers[i].color = UiTokens.Ink; numbers[i].rectTransform.sizeDelta = new Vector2(60, 34);
            }
            SaltBench.Tap(paper, () => { if (strip.wet) Pull(); });

            var beaker = (RectTransform)LabUI.Object(board, "ჭიქა").transform;
            beaker.anchorMin = beaker.anchorMax = new Vector2(0.5f, 0.5f); beaker.anchoredPosition = new Vector2(StripX, Table + 48); beaker.sizeDelta = new Vector2(210, 96);
            SaltBench.Set(SaltBench.Level(beaker, new Vector2(0, -44), 198, new Color32(120, 190, 240, 130)), 24);
            SaltBench.Glass(beaker, 210, 96, false);

            sample = Sheet("ნიმუში", ReferenceX, 100);
            var title = SaltBench.Label("ნიმუში", new Vector2(0, 146), 24, sample); title.color = UiTokens.Ink; title.rectTransform.sizeDelta = new Vector2(100, 34);
            for (int b = 0; b < 3; b++)
            {
                guides[b] = Box("შედარება", Vector2.zero, new Vector2(ReferenceX - StripX - 20, 3), Color.clear);
                reference[b] = ReactionWorkbench.Rect(sample, "ფერი", Vector2.zero, new Vector2(54, 16), Color.clear, ReactionWorkbench.Disc);
            }
            var word = SaltBench.Label("ხაზი", new Vector2(-58, Y(SaltInk.Mark) + 24), 24, board); word.rectTransform.sizeDelta = new Vector2(80, 34);
            SaltBench.Arrow(board, new Vector2(-30, Y(SaltInk.Mark)), new Vector2(StripX + 78, Y(SaltInk.Mark)), RoomArt.Cream);
        }

        /// <summary>A white strip with the pencil line the dots stand on and the mark the water should reach.</summary>
        private RectTransform Sheet(string name, float x, float width)
        {
            Box(name, new Vector2(x, 15), new Vector2(width + 6, 336), RoomArt.Ink).transform.SetAsLastSibling();
            var sheet = Box(name, new Vector2(x, 15), new Vector2(width, 330), new Color32(252, 250, 242, 255)).rectTransform;
            var edge = sheet.parent.GetChild(sheet.GetSiblingIndex() - 1); edge.SetParent(sheet, true);
            // The outline is a child, so it moves with the paper; the white covers it.
            ReactionWorkbench.Rect(sheet, "ქაღალდი", Vector2.zero, new Vector2(width, 330), new Color32(252, 250, 242, 255));
            ReactionWorkbench.Rect(sheet, "დასაწყისი", new Vector2(0, Low - 15), new Vector2(width - 12, 2), new Color32(150, 150, 150, 255));
            for (float at = -width / 2 + 14; at < width / 2 - 6; at += 22) ReactionWorkbench.Rect(sheet, "ხაზი", new Vector2(at, Y(SaltInk.Mark) - 15), new Vector2(13, 4), UiTokens.Coral);
            return sheet;
        }

        /// <summary>The set now on the table, with whatever is already on its strip.</summary>
        private void Next()
        {
            round = Ink.matched; found = false; strip = home ? Ink.strip : new InkStrip(); tray = null;
            var made = SaltInk.Inks(round)[SaltInk.Answer(round)];
            for (int b = 0; b < 3; b++) Band(reference[b], made, b, SaltInk.Mark, 0, 0);
            if (!strip.Dotted) Say("რომელი მელნით არის ეს ნიმუში?", SaltInk.Inks(round).Length > 2 ? "მელნები ერთნაირად გამოიყურება. ზოლზე ორი ეტევა: აირჩიე." : "ორივე მელანი ერთნაირად გამოიყურება. ზოლზე დააწვეთე.");
            else if (strip.wet) Say("წყალი ადის", "ხაზთან რომ მივა, ზოლი ამოიღე.");
            else Read();
        }

        private static void Band(Image image, int[] ink, int b, float front, float x, float smear)
        {
            image.enabled = b < ink.Length && front > 0;
            if (!image.enabled) return;
            var (color, climb) = SaltInk.Pigments[ink[b]];
            image.color = new Color(color.r / 255f, color.g / 255f, color.b / 255f, Mathf.Clamp01(front * 5) * (1 - 0.55f * smear));
            image.rectTransform.anchoredPosition = new Vector2(x, Y(climb * front) - 15);
            image.rectTransform.sizeDelta = new Vector2(46, 18 + 46 * smear);
        }

        // ------------------------------------------------------------ what the player does

        public void Dot(int ink)
        {
            if (!strip.Dot(ink)) { if (strip.front == 0) Say("ეს მელანი უკვე ზოლზეა", "სხვა აირჩიე ან ზოლი წყალში ჩადგი."); return; }
            if (Audible) AmbientAudio.Instance?.Drop(1);
            Juice.Bounce(paper);
            Say(strip.right < 0 ? "ერთი წერტილი დევს" : "ორივე წერტილი მზადაა", strip.right < 0 ? "მეორეც დააწვეთე, რომ შეადარო." : "ახლა ზოლი წყალში ჩადგი.");
        }

        public void Dip()
        {
            if (!strip.Dip()) return;
            if (Audible) AmbientAudio.Instance?.Splash();
            Say("წყალი ადის", !home ? "ხაზთან რომ მივა, ზოლი ამოიღე." : Ink.lift ? "ამწე ზოლს ხაზთან თვითონ ამოიღებს. შეგიძლია სხვა საქმე აკეთო." : "ხაზამდე ცოტა დრო სჭირდება. შეგიძლია სხვა საქმე აკეთო, ოღონდ დროზე მობრუნდი.");
        }

        public void Pull() { if (!strip.Pull()) return; if (Audible) AmbientAudio.Instance?.Drop(0.8f); Read(); }

        /// <summary>What the strip that is out of the water says.</summary>
        private void Read()
        {
            if (strip.front <= 0) Say("ზოლი მზადაა", "ახლა წყალში ჩადგი.");
            else if (strip.Good) Say("ფერები დაშორდა! რომელი ჰგავს ნიმუშს?", strip.right < 0 || SaltInk.Inks(round).Length > 2 ? "შეადარე ზოლების სიმაღლე. თუ არც ერთი ჰგავს, დარჩენილი მელანიც გამოსცადე." : "შეადარე ფერები და მათი სიმაღლე.");
            else if (strip.Over) Warn("ფერები გადღაბნილია", "წყალი ხაზს გასცდა. ახალი ზოლი აიღე.");
            else Warn("ჯერ ადრეა", "ფერები ერთად დგას. ზოლი ისევ ჩადგი და ხაზს დაელოდე.");
        }

        public void Fresh()
        {
            strip = new InkStrip(); if (home) Ink.strip = strip;
            Say("ახალი ზოლი", "დააწვეთე მელნები, რომელთა შედარებაც გინდა.");
        }

        public void Choose(int ink)
        {
            if (found || strip.wet || !strip.Good) return;
            if (!Ink.Match(ink, strip))
            {
                bool seen = ink == strip.left || ink == strip.right;
                Say("ეს არ ჰგავს", seen ? (ink + 1) + "-ის ფერები სხვა სიმაღლეზეა." : "ეს მელანი ნიმუშს არ ემთხვევა. ზოლზე დააწვეთე და ნახავ."); return;
            }
            found = true; tray = null;
            GameSaveManager.Instance.Commit();
            Say("იპოვე: მელანი " + (ink + 1) + "!", Ink.Now == Stage.Complete ? home ? "ანას სკოლაში რაღაც აქვს შენთვის." : "ანა წარწერას დაასრულებს." : "ეს ზოლი ანას გამოფენაზე ჩამოკიდებს.");
            Juice.Sparkle(paper, 12); if (Audible) AmbientAudio.Instance?.Sparkle();
        }

        public void Mount()
        {
            if (!Ink.Mount()) return;
            GameSaveManager.Instance.Commit();
            Say("ამწე დგას!", "ხაზთან ზოლს თვითონ ამოიღებს."); Juice.Bounce(arm.transform);
            if (Audible) AmbientAudio.Instance?.Clink(1.2f);
        }

        /// <summary>The tray holds only what makes sense now; it is laid out again when that changes.</summary>
        private void Tray()
        {
            bool mount = home && Ink.help == Stage.Claimed && !Ink.lift;
            string now = found + "" + strip.wet + strip.Good + strip.Over + strip.left + strip.right + (strip.front > 0) + mount;
            if (now == tray) return;
            tray = now;
            Ui.Clear(scene.Tray); tiles.Clear();
            void Tile(string name, Sprite art, System.Action tap, Vector2 place) => tiles[name] = SaltBench.Tile(scene, name, art, Color.white, tap, e => { if (Mathf.Abs(At(e).x - place.x) < 140) tap(); }, _ => { });
            if (found)
            {
                if (home) Tile("კიდევ ერთი", BottleSprite(SaltInk.Look(Ink.matched)), Next, StripAt);
                Tile("მზადაა", LabInks.StripSprite(round, SaltInk.Answer(round), -1, SaltInk.Mark), Close, ReferenceAt);
                return;
            }
            var bottle = BottleSprite(SaltInk.Look(round)); int count = SaltInk.Inks(round).Length;
            if (strip.wet) Tile("ამოღება", LabInks.StripSprite(round, strip.left, strip.right, 0.5f), Pull, StripAt);
            else if (strip.Good)
            {
                for (int i = 0; i < count; i++) { int ink = i; Tile("ჰგავს " + (i + 1) + "-ს", bottle, () => Choose(ink), ReferenceAt); }
                Tile("ახალი ზოლი", LabInks.StripSprite(round, -1, -1, 0), Fresh, StripAt);
            }
            else if (strip.Over) Tile("ახალი ზოლი", LabInks.StripSprite(round, -1, -1, 0), Fresh, StripAt);
            else
            {
                if (strip.front <= 0) for (int i = 0; i < count; i++) { int ink = i; Tile("მელანი " + (i + 1), bottle, () => Dot(ink), StripAt); }
                if (strip.Dotted) Tile("წყალში ჩადგმა", LabInks.BeakerSprite, Dip, StripAt);
            }
            if (mount) Tile("ამწე", LabInks.LiftSprite, Mount, StripAt);
        }

        private Vector2 At(PointerEventData e) =>
            RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var local) ? local : Vector2.one * 9999;

        private void Update()
        {
            var area = scene.Stage.rect;
            board.localScale = Vector3.one * Mathf.Min(area.width / Board.x, area.height / Board.y);
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (!home) strip.Step(dt, SaltInk.SchoolSeconds, false); // at home the lab's own time moves it
            else if (arm.activeSelf && strip.Good && tray != null && tray.StartsWith("FalseTrue") && !strip.wet) { if (Audible) AmbientAudio.Instance?.Clink(1.4f); Read(); } // the lift has just taken it out
            Tray(); Teach();

            float ease = 1 - Mathf.Exp(-8 * dt), smear = Mathf.InverseLerp(SaltInk.Mark + SaltInk.Tolerance, 1, strip.front);
            paper.anchoredPosition = Vector2.Lerp(paper.anchoredPosition, new Vector2(StripX, 15 + (strip.wet ? Wet : 0)), ease);
            damp.rectTransform.sizeDelta = new Vector2(134, strip.front > 0 ? Y(strip.front) - 15 + 165 : 0);
            var inks = SaltInk.Inks(round);
            for (int i = 0; i < 2; i++)
            {
                int ink = i == 0 ? strip.left : strip.right;
                numbers[i].text = ink < 0 ? "" : (ink + 1).ToString();
                Color look = SaltInk.Look(round); look.a = ink < 0 ? 0 : 1 - 0.85f * Mathf.Clamp01(strip.front * 3); dots[i].color = look;
                for (int b = 0; b < 3; b++) if (ink < 0) bands[i, b].enabled = false; else Band(bands[i, b], inks[ink], b, strip.front, i == 0 ? -33 : 33, smear);
            }
            var made = inks[SaltInk.Answer(round)];
            for (int b = 0; b < 3; b++)
            {
                bool on = b < made.Length && !strip.wet && strip.Good;
                guides[b].color = on ? new Color(1, 0.93f, 0.8f, 0.45f) : Color.clear;
                if (on) guides[b].rectTransform.anchoredPosition = new Vector2((StripX + ReferenceX) / 2, Y(SaltInk.Pigments[made[b]].climb * SaltInk.Mark));
            }
            arm.SetActive(home && Ink.lift);
            float glow = Juice.Calm ? 0.5f : 0.45f + 0.2f * Mathf.Sin(Time.unscaledTime * 6);
            Color Glow(bool on) => new Color(UiTokens.Gold.r, UiTokens.Gold.g, UiTokens.Gold.b, on ? glow : 0);
            haloStrip.color = Glow(!found && (strip.wet ? strip.Good : !strip.Good));
            haloReference.color = Glow(!found && !strip.wet && strip.Good);
        }

        /// <summary>
        /// The first strip at school, the first at home and the lift: the teacher says every next step. Which ink it is stays the player's to see.
        /// </summary>
        private void Teach()
        {
            bool mount = home && Ink.help == Stage.Claimed && !Ink.lift, first = home ? Ink.matched < 2 || mount : Ink.matched == 0;
            // The moment to take the strip out cannot wait for the last result to be read.
            bool now = strip.wet && strip.Good;
            if (!first || found || !now && Time.unscaledTime - saidAt < 3) { guide.Say(null); return; }
            RectTransform Of(string name) => tiles.TryGetValue(name, out var tile) ? tile : null;
            if (now) guide.Say("ახლა! ზოლი ამოიღე!", paper);
            else if (strip.wet) guide.Say("უყურე, ფერები როგორ იყოფა. ხაზთან ამოიღებ.");
            else if (mount) guide.Say("ამწე ზოლთან დაამაგრე: ხაზთან თვითონ ამოიღებს.", Of("ამწე"), paper);
            else if (strip.Over) guide.Say("წყალი ხაზს გასცდა. ახალი ზოლი აიღე!", Of("ახალი ზოლი"), paper);
            else if (strip.Good) guide.Say("შეადარე: რომლის ფერები დგას ნიმუშის სიმაღლეზე?");
            else if (strip.front <= 0 && strip.left < 0) guide.Say("პირველი მელანი ზოლზე დააწვეთე.", Of("მელანი 1"), paper);
            else if (strip.front <= 0 && strip.right < 0) guide.Say("მეორე მელანიც დააწვეთე!", Of("მელანი " + (strip.left == 0 ? 2 : 1)), paper);
            else guide.Say("ახლა ზოლი წყალში ჩადგი!", Of("წყალში ჩადგმა"), paper);
        }

        private static bool Audible => !GameSaveManager.Instance.Data.effectsOff;
        private void Say(string head, string why) { saidAt = Time.unscaledTime; scene.Headline.color = LabUI.Green; scene.Headline.text = head; scene.Detail.text = why; }
        private void Warn(string head, string why) { Say(head, why); scene.Headline.color = new Color32(150, 58, 36, 255); }

        internal static Sprite BottleSprite(Color32 look) => DecorArt.Paint("ink_bottle_" + look.r, 18, 22, p =>
        {
            p.Box(1, 0, 16, 14, look, RoomArt.Ink); p.Fill(4, 3, 13, 9, RoomArt.Cream); p.Fill(3, 12, 14, 12, new Color32(255, 255, 255, 90));
            p.Box(5, 14, 12, 17, RoomArt.PaleSteel, RoomArt.Ink); p.Box(4, 17, 13, 21, RoomArt.Brass, RoomArt.Ink);
        }, LabFixtures.PixelsPerUnit);
    }
}
