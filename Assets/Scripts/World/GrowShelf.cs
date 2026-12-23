using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Kind = ChemistryGame.SaltGrow.Kind;

namespace ChemistryGame
{
    /// <summary>The growing shelf by the back wall: what grows is seen from the door, and its window starts, takes and sells it.</summary>
    public sealed class GrowShelf : MonoBehaviour
    {
        public static readonly Vector2 At = new Vector2(8.95f, 3.2f);
        private const int Stages = 4;
        private static readonly string[] Names = { "მარილის ფიფქი", "სტალაქტიტი", "კრისტალის კვერცხი", "შაბის კრისტალი", "ლურჯი კრისტალი" };
        /// <summary>By kind, where its glass stands: three on top, the big ones on the board below.</summary>
        private static readonly Vector2[] Spots = { new Vector2(-0.6f, 1.42f), new Vector2(0, 1.42f), new Vector2(0.6f, 1.42f), new Vector2(-0.45f, 0.36f), new Vector2(0.45f, 0.36f) };
        private SaltLabRoom room;
        private Transform root;
        private GameObject stand;
        private readonly SpriteRenderer[] glasses = new SpriteRenderer[SaltGrow.Kinds], badges = new SpriteRenderer[SaltGrow.Kinds];
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        private static SaltGrow Grow => Lab.grow;

        public void Initialize(SaltLabRoom lab, Transform parent) { room = lab; root = parent; Update(); }

        private void Build()
        {
            var art = room.Draw("საზრდელი თარო", At, Vector2.zero, 0); art.sprite = StandSprite; stand = art.gameObject;
            AcademyArt.ContactShadow(root, At, 2, -298);
            room.Solid(At, new Vector2(1.9f, 0.4f), new Vector2(0, 0.2f));
            for (int i = 0; i < glasses.Length; i++)
            {
                var up = Spots[i];
                glasses[i] = room.Draw("საზრდელი ჭიქა", At, up, 1);
                badges[i] = LaboratoryArt.Draw(root, "გაიზარდა", At, SaltBench.BadgeSprite(true), 9);
            }
            WorldInteractable.Create(root, At + new Vector2(0, -0.6f), new Vector2(2f, 1.4f), 2.9f, () => "[E] კრისტალების თარო", () => Open(), null, Glow.Optional);
        }

        private void Update()
        {
            if (stand == null) { if (!SaltGrow.Open(Lab)) return; Build(); }
            foreach (var kind in SaltGrow.All)
            {
                int i = (int)kind; var sprite = Glass(kind);
                if (glasses[i].sprite != sprite) glasses[i].sprite = sprite;
                glasses[i].enabled = Grow.Unlocked(kind);
                badges[i].enabled = Grow.Ready(kind);
                badges[i].transform.localPosition = At + Spots[i] + new Vector2(0, (SaltGrow.Big(kind) ? 0.55f : 1.15f) + (Juice.Calm ? 0 : 0.05f * Mathf.Sin(Time.time * 4 + i)));
            }
        }

        // ------------------------------------------------------------ the window

        public static LabWindow Open()
        {
            var window = LabUI.Window("კრისტალების თარო", Grow.alum || Grow.vitriol ? 1200 : 1080, 640);
            window.Card.GetComponent<Image>().color = UiTokens.Enamel;
            var row = LabUI.Row(window.Body, "ჭიქები", 16); row.childForceExpandWidth = true; LabUI.FlexibleHeight(row.gameObject);
            window.gameObject.AddComponent<Page>().Build(window, row.transform);
            return window;
        }

        /// <summary>Three glasses side by side; each has one button for what can be done with it now.</summary>
        public sealed class Page : MonoBehaviour
        {
            private readonly Image[] arts = new Image[SaltGrow.Kinds];
            private readonly TMP_Text[] notes = new TMP_Text[SaltGrow.Kinds];
            private readonly Button[] acts = new Button[SaltGrow.Kinds], sells = new Button[SaltGrow.Kinds];
            private Guide guide;
            public string Words => guide.Words;
            public Button Act(Kind kind) => acts[(int)kind];
            public Button Sale(Kind kind) => sells[(int)kind];

            internal void Build(LabWindow window, Transform row)
            {
                foreach (var kind in SaltGrow.All)
                {
                    int i = (int)kind; if (SaltGrow.Big(kind) && !Grow.Unlocked(kind)) continue;
                    var card = LabUI.Card(row, Names[i], UiTokens.Paper, 14); LabUI.Size(card.gameObject, -1, 100, 1); LabUI.FlexibleHeight(card.gameObject);
                    var name = LabUI.Text(card.transform, Names[i], UiTokens.Body, UiTokens.Ink); name.alignment = TextAlignmentOptions.Center; name.fontStyle = FontStyles.Bold; LabUI.Size(name.gameObject, 40); name.enableAutoSizing = true; name.fontSizeMin = UiTokens.Minimum; name.fontSizeMax = UiTokens.Size(UiTokens.Body); name.textWrappingMode = TextWrappingModes.NoWrap;
                    var slot = LabUI.Object(card.transform, "ჭიქა", typeof(Image)); arts[i] = slot.GetComponent<Image>(); arts[i].preserveAspect = true; arts[i].raycastTarget = false; LabUI.Size(slot, 170); LabUI.FlexibleHeight(slot);
                    notes[i] = LabUI.Text(card.transform, "", UiTokens.Body, UiTokens.Ink); notes[i].alignment = TextAlignmentOptions.Center; LabUI.Size(notes[i].gameObject, 40);
                    acts[i] = Button(card.transform, UiTokens.Brass, () => Press(kind));
                    sells[i] = Button(card.transform, UiTokens.LightSage, () => Sell(kind));
                }
                guide = Guide.On(window.Card, Vector2.one, new Vector2(-18, -6)); // beside the title
                guide.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
                window.Closed = () => { if (Grow.alert == SaltGrow.Alert.Unasked && System.Array.Exists(SaltGrow.All, k => Grow.growing[(int)k] && !Grow.Ready(k))) AskAlert(); };
                Update();
            }

            private static Button Button(Transform parent, Color color, System.Action act)
            {
                var button = LabUI.Button(parent, "", act, UiTokens.Secondary); button.GetComponent<Image>().color = color;
                BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label);
                return button;
            }

            private void Press(Kind kind)
            {
                bool took = Grow.Take(kind);
                if (!took && !Grow.Start(Lab, kind)) return;
                if (took && SaltGrow.Big(kind) && Grow.taken[(int)kind] == 1) LabGame.Instance.Personal.Award("crystal_" + kind.ToString().ToLowerInvariant());
                GameSaveManager.Instance.Commit(); Juice.Bounce(arts[(int)kind].transform);
                if (!GameSaveManager.Instance.Data.effectsOff) { if (took) AmbientAudio.Instance?.Sparkle(); else AmbientAudio.Instance?.Splash(); }
            }

            private void Sell(Kind kind)
            {
                int coins = Grow.Sell(kind); if (coins == 0) return;
                GameSaveManager.Instance.Data.chemCoins += coins; GameSaveManager.Instance.Commit();
                AudioManager.Instance?.Coin(); LabGame.Instance.HUD.Refresh();
            }

            private void Update()
            {
                RectTransform hand = null; string words = null;
                foreach (var kind in SaltGrow.All)
                {
                    int i = (int)kind; if (arts[i] == null) continue; bool open = Grow.Unlocked(kind), ready = Grow.Ready(kind), growing = Grow.growing[i] && !ready, start = Grow.CanStart(Lab, kind); int stock = Grow.stock[i];
                    arts[i].sprite = stock > 0 && !Grow.growing[i] ? Crystal(kind) : Large(kind, Stage(kind)); arts[i].color = open ? Color.white : new Color(0.2f, 0.25f, 0.25f, 0.35f);
                    notes[i].text = !open ? "ჯერ წინა გაზარდე" : ready ? "გაიზარდა!" : growing ? "კიდევ " + Left(Grow.left[i]) : SaltGrow.Salt(kind) > Lab.jar ? "უნდა " + SaltGrow.Salt(kind) + " გ მარილი" : Left(SaltGrow.Time(kind));
                    acts[i].gameObject.SetActive(open && !growing); acts[i].interactable = ready || start;
                    Label(acts[i], ready ? "ავიღე" : "გავზარდოთ");
                    sells[i].gameObject.SetActive(stock > 0); Label(sells[i], "გაყიდვა: +" + SaltGrow.Price(kind) + (stock > 1 ? "  (" + stock + ")" : ""));
                    if (Grow.taken[i] > 0 || !open || words != null) continue;
                    // The first one of each kind is made with the teacher.
                    if (ready || start) hand = (RectTransform)acts[i].transform;
                    words = ready ? "ნახე, რა გაიზარდა! აიღე." : growing ? "იზრდება. შეგიძლია წახვიდე, დაგელოდება!" : !start ? null
                        : kind == Kind.Flake ? "მავთულის ფიფქი მარილწყალში ჩავკიდოთ!" : kind == Kind.Stalactite ? "ახლა სოდა. ის უფრო ნელა იზრდება!" : kind == Kind.Egg ? "ყველაზე ნელი ყველაზე დიდია. ღამე დასჭირდება!"
                        : kind == Kind.Alum ? "ძაფზე პატარა კრისტალი ჩავკიდოთ. პირველი ლაბორატორიას დაამშვენებს!" : "შაბიამანი შხამიანია: სათვალე, ხელთათმანი და პირთან ახლოს არასდროს!";
                }
                guide.Say(words, hand);
            }
            private static void Label(Button button, string text) { var label = button.GetComponentInChildren<TMP_Text>(); if (label.text != text) label.text = text; }
        }

        /// <summary>Asked once, after the first thing is left to grow; the settings page has it too.</summary>
        private static void AskAlert()
        {
            void Answer(SaltGrow.Alert answer) { Grow.alert = answer; GameSaveManager.Instance.Commit(); }
            CompletionCard.Show("დაგიძახო, როცა გაიზრდება?", "ტელეფონზე შეტყობინება მოგივა, დღეში მხოლოდ ერთი.", "კი, დამიძახე", () => { Answer(SaltGrow.Alert.Yes); PhoneAlert.Ask(); }, "არა", () => Answer(SaltGrow.Alert.No));
        }

        public static string Left(float seconds)
        {
            int all = Mathf.CeilToInt(seconds), minutes = Mathf.CeilToInt(seconds / 60);
            return all < 60 ? all + " წმ" : minutes < 60 ? minutes + " წთ" : minutes / 60 + " სთ" + (minutes % 60 > 0 ? " " + minutes % 60 + " წთ" : "");
        }

        // ------------------------------------------------------------ pictures

        private static Sprite Glass(Kind kind) => Glass(kind, Stage(kind));
        private static int Stage(Kind kind) => !Grow.growing[(int)kind] ? 0 : Grow.Ready(kind) ? Stages : 1 + Mathf.Min(Stages - 2, Mathf.FloorToInt(Grow.Grown(kind) * (Stages - 1)));

        private static readonly Color32 Ink = RoomArt.Ink, Air = new Color32(214, 238, 225, 255), Water = new Color32(150, 206, 222, 255), White = new Color32(250, 252, 255, 255), Ice = new Color32(214, 232, 246, 255),
            Shell = new Color32(244, 226, 200, 255), Pink = new Color32(236, 128, 176, 255), Rose = new Color32(252, 196, 220, 255), Thread = new Color32(196, 92, 72, 255), Wood = new Color32(176, 122, 72, 255), Top = new Color32(214, 162, 98, 255), Blue = new Color32(126, 190, 236, 255);

        /// <summary>A glass in the room at a stage: 0 empty, <see cref="Stages"/> done.</summary>
        internal static Sprite Glass(Kind kind, int stage) => Paint("glass" + kind + stage, 14, 20, p =>
        {
            if (kind == Kind.Stalactite)
            {
                // Two small glasses, a string between them, and what grows down from its middle.
                foreach (int x in new[] { 0, 9 }) { p.Box(x, 0, x + 4, 10, Air, Ink); if (stage > 0) p.Fill(x + 1, 1, x + 3, 7, Water); }
                if (stage == 0) return;
                p.Fill(2, 11, 3, 11, Thread); p.Fill(4, 10, 5, 10, Thread); p.Fill(6, 9, 7, 9, Thread); p.Fill(8, 10, 9, 10, Thread); p.Fill(10, 11, 11, 11, Thread);
                Spike(p, 6, 9, stage * 2);
                return;
            }
            p.Box(0, 0, 13, 14, Air, Ink); p.Fill(1, 14, 12, 14, Air);
            if (stage > 0) p.Fill(1, 1, 12, 11, kind == Kind.Vitriol ? Blue : Water);
            if (SaltGrow.Big(kind)) { p.Fill(0, 16, 13, 16, Wood); if (stage == 0) return; p.Fill(6, 7, 6, 15, Thread); Gem(p, kind, 6.5f, 6, 1.4f + stage * 0.9f); }
            else if (kind == Kind.Flake) { p.Fill(0, 16, 13, 16, Wood); if (stage == 0) return; p.Fill(6, 11, 6, 15, Thread); Flake(p, 6, 6, stage + 1); }
            else Egg(p, stage);
        });

        /// <summary>The thing by itself, once it is out of its glass.</summary>
        internal static Sprite Crystal(Kind kind) => Large(kind, Stages, false);

        /// <summary>The same up close, for the window and the hall's board.</summary>
        private static Sprite Large(Kind kind, int stage, bool glass = true) => Paint("large" + kind + stage + glass, 30, 38, p =>
        {
            Color32 edge = new Color32(92, 148, 190, 255), shine = new Color32(240, 250, 248, 255), deep = new Color32(104, 172, 200, 255), hollow = new Color32(120, 70, 116, 255);
            void Cup(int x0, int x1, int top, int water)
            {
                p.Box(x0, 1, x1, top, Air, Ink); p.Dot(x0, 1, new Color32(0, 0, 0, 0)); p.Dot(x1, 1, new Color32(0, 0, 0, 0));
                if (stage > 0) { p.Fill(x0 + 1, 2, x1 - 1, water, Water); p.Fill(x0 + 1, water, x1 - 1, water, deep); }
                p.Fill(x0 + 2, 5, x0 + 2, top - 4, shine);
            }
            // White on a pale card or in water: a blue edge first, then the crystal.
            void Solid(System.Collections.Generic.List<Vector2Int> dots)
            {
                foreach (var d in dots) p.Fill(d.x - 1, d.y - 1, d.x + 1, d.y + 1, edge);
                foreach (var d in dots) p.Dot(d.x, d.y, (d.x + d.y) % 5 == 0 ? Ice : White);
            }
            var body = new System.Collections.Generic.List<Vector2Int>();
            void Dot(int x, int y) => body.Add(new Vector2Int(x, y));
            if (kind == Kind.Flake)
            {
                int y = glass ? 13 : 16, r = stage * 2 + 1;
                if (glass) { Cup(2, 27, 29, 24); p.Box(0, 32, 29, 35, Wood, Ink); }
                if (stage == 0) return;
                p.Fill(14, y, 14, glass ? 32 : 37, Thread);
                // Salt grows in cubes: the shape is the wire it covers.
                for (int i = 0; i <= Stages * 2 + 1; i++) foreach (int s in new[] { -1, 1 }) { p.Dot(14, y + s * i, Thread); p.Dot(14 + s * i, y + i / 2, Thread); p.Dot(14 + s * i, y - i / 2, Thread); }
                for (int i = 0; i <= r; i++)
                {
                    // Six arms, each with a pair of twigs.
                    Dot(14, y + i); Dot(14, y - i);
                    foreach (int s in new[] { -1, 1 }) { Dot(14 + s * i, y + i / 2); Dot(14 + s * i, y - i / 2); }
                }
                if (r > 4) foreach (int s in new[] { -1, 1 }) for (int t = 1; t < r / 3 + 1; t++) { Dot(14 + s * t, y + r - 3 + t); Dot(14 + s * t, y - r + 3 - t); Dot(14 + s * (r - 3), y + r / 2 - 1 + t); Dot(14 + s * (r - 3), y - r / 2 + 1 - t); }
                Solid(body);
            }
            else if (SaltGrow.Big(kind))
            {
                float y = glass ? 13 : 17;
                if (glass) { Cup(2, 27, 29, 24); if (stage > 0 && kind == Kind.Vitriol) { p.Fill(3, 2, 26, 24, Blue); p.Fill(4, 5, 4, 25, shine); } p.Box(0, 32, 29, 35, Wood, Ink); }
                if (stage == 0) return;
                p.Fill(14, (int)y, 14, glass ? 32 : 37, Thread);
                Gem(p, kind, 14.5f, y, glass ? 2 + stage * 1.9f : 13);
            }
            else if (kind == Kind.Stalactite)
            {
                int top = glass ? 23 : 32;
                if (glass) { Cup(0, 9, 26, 20); Cup(20, 29, 26, 20); p.Box(10, 0, 19, 2, Shell, Ink); }
                if (stage == 0) return;
                if (glass) { p.Fill(4, 12, 5, 28, Thread); p.Fill(24, 12, 25, 28, Thread); }
                for (int i = 0; i < 20; i++) p.Fill(5 + i, top + Mathf.Abs(i - 10) / 2 - (glass ? 0 : 2), 5 + i, top + 1 + Mathf.Abs(i - 10) / 2 - (glass ? 0 : 2), Thread);
                int length = stage * (glass ? 4 : 6);
                for (int i = 0; i < length; i++) { int half = Mathf.RoundToInt(3.4f * (1 - (float)i / length)); for (int x = -half; x <= half; x++) Dot(15 + x, top - 1 - i); }
                Solid(body);
                if (stage < Stages) p.Fill(15, 5, 15, 6, deep); // the next drop
            }
            else
            {
                void Oval(float rx, float ry, Color32 c) { for (int y = 0; y < 38; y++) for (int x = 0; x < 30; x++) { float dx = (x - 14.5f) / rx, dy = (y - 17f) / (ry + (y > 17 ? 2 : 0)); if (dx * dx + dy * dy <= 1) p.Dot(x, y, c); } }
                Oval(13.6f, 15.6f, Ink); Oval(12.6f, 14.6f, Shell); Oval(10, 12, new Color32(206, 178, 146, 255)); Oval(9, 11, stage == 0 ? Air : hollow);
                if (stage == 0) return;
                for (int k = 0; k < 16; k++)
                {
                    float angle = k * Mathf.PI / 8, length = stage * 1.7f + k % 3; Vector2 way = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)), side = new Vector2(-way.y, way.x), foot = new Vector2(14.5f + way.x * 9, 17 + way.y * (way.y > 0 ? 13 : 11));
                    for (float t = 0; t < length; t += 0.5f) for (float w = -1.6f * (1 - t / length); w <= 1.6f * (1 - t / length); w += 0.5f) { var d = foot - way * t + side * w; p.Dot(Mathf.RoundToInt(d.x), Mathf.RoundToInt(d.y), t > length - 1.6f ? White : w < 0 ? Rose : Pink); }
                }
            }
        });

        /// <summary>Alum is a clear octahedron, copper sulfate a blue slanted block; each face has its own shade.</summary>
        private static void Gem(Px p, Kind kind, float cx, float cy, float r)
        {
            bool blue = kind == Kind.Vitriol; Color32 edge = blue ? new Color32(24, 66, 130, 255) : new Color32(92, 148, 190, 255);
            for (int y = 0; y < p.H; y++) for (int x = 0; x < p.W; x++)
            {
                float dx = (x - cx) / r, dy = (y - cy) / r;
                if (blue)
                {
                    float u = dx - dy * 0.35f, v = dy; float far = Mathf.Max(Mathf.Abs(u) / 0.72f, Mathf.Abs(v) / 0.86f); // a parallelogram
                    if (far > 1) continue;
                    p.Dot(x, y, far > 1 - 1.1f / r ? edge : v > 0.42f ? new Color32(120, 190, 246, 255) : u > 0.3f ? new Color32(30, 92, 176, 255) : new Color32(52, 130, 220, 255));
                }
                else
                {
                    float far = Mathf.Abs(dx) + Mathf.Abs(dy); if (far > 1) continue;
                    float ridge = dx * 0.35f; // the edge of the square between the two pyramids, seen from a little above
                    p.Dot(x, y, far > 1 - 1.3f / r ? edge : Mathf.Abs(dy - ridge * 0.5f) < 0.5f / r ? edge : dy > ridge * 0.5f ? dx < 0.15f - dy * 0.15f ? White : Ice : dx < 0.15f + dy * 0.15f ? Ice : new Color32(176, 208, 232, 255));
                }
            }
        }
        private static void Flake(Px p, int x, int y, int r)
        {
            for (int i = -r; i <= r; i++) { p.Dot(x + i, y, White); p.Dot(x, y + i, White); if (Mathf.Abs(i) < r) { p.Dot(x + i, y + i, Ice); p.Dot(x + i, y - i, Ice); } }
            if (r < 4) return;
            foreach (int s in new[] { -1, 1 }) { p.Dot(x + s * (r - 1), y + 1, White); p.Dot(x + s * (r - 1), y - 1, White); p.Dot(x + 1, y + s * (r - 1), White); p.Dot(x - 1, y + s * (r - 1), White); }
        }
        private static void Spike(Px p, int x, int top, int length)
        {
            for (int i = 0; i < length; i++) { int half = i < length / 3 ? 1 : 0; p.Fill(x - half, top - i, x + 1 + half, top - i, i % 3 == 0 ? Ice : White); }
        }
        private static void Egg(Px p, int stage)
        {
            // Half a shell, open towards us.
            p.Disc(6.5f, 6, 5.4f, Ink); p.Disc(6.5f, 6, 4.6f, Shell); p.Disc(6.5f, 6.4f, 3.6f, stage == 0 ? Air : Water);
            for (int i = 0; i < stage * 3; i++) { int x = 4 + i * 5 % 6, y = 4 + i * 7 % 5; p.Fill(x, y, x, y + 1, i % 2 == 0 ? Pink : Rose); if (stage == Stages) p.Dot(x, y + 2, White); }
        }

        private static Sprite StandSprite => Paint("stand", 46, 35, p =>
        {
            p.Fill(3, 0, 6, 30, Ink); p.Fill(39, 0, 42, 30, Ink); p.Fill(4, 1, 5, 30, Wood); p.Fill(40, 1, 41, 30, Wood);
            p.Box(3, 5, 42, 9, Wood, Ink); p.Box(0, 29, 45, 34, Top, Ink); p.Fill(1, 30, 44, 30, Wood);
        });

        private static Sprite Paint(string key, int w, int h, System.Action<Px> draw) => DecorArt.Paint("grow_" + key, w, h, draw, LabFixtures.PixelsPerUnit);
    }
}
