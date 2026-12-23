using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// The heart of the game, at the reaction table, laid out for thumbs: a grid of jars, a big
    /// beaker, big guess tiles and one big "mix" button. Mixing uses up ingredients, new results
    /// pop a "NEW!" card and fill the discovery book, and a mix with the sign a classmate ordered
    /// fills that order.
    /// </summary>
    public sealed class MixBenchUI : MonoBehaviour
    {
        /// <summary>When set (the opening's hero demo), the tray holds only these jars.</summary>
        public static string[] Allowed;
        public static bool LastGuessRight { get; private set; }
        /// <summary>Orders are an optional coin source from the first rank on (03 §6).</summary>
        private static bool OrdersOpen => !ConnectedLab.Active && LabProgress.ReputationLevel >= 1;
        public void Close() { if (window != null) window.Close(); }

        /// <summary>
        /// Redesign income (03 §7.1): a first discovery 10 (+2 for a right guess), the opening foam 25, a first
        /// "nothing happens" 2, any repeat 1. <paramref name="note"/> says "you already know this", never an error.
        /// </summary>
        public static int OpeningPay(MixResult result, bool fresh, bool right, string a, string b, out string note)
        {
            note = "";
            var data = GameSaveManager.Instance.Data;
            if (ConnectedLab.Active)
            {
                if (result == null && !data.nothingTried.Contains(Mixing.Key(a, b))) { data.nothingTried.Add(Mixing.Key(a, b)); return 0; }
                if (!fresh) note = " ეს უკვე იცი.";
                return fresh && result.Sign != MixSign.Nothing ? FindPay : 0;
            }
            if (result == null)
            {
                string key = Mixing.Key(a, b);
                if (!data.nothingTried.Contains(key)) { data.nothingTried.Add(key); return 2; }
                note = " ეს უკვე იცი.";
                return 1;
            }
            if (!fresh) { note = " ეს უკვე იცი."; return 1; }
            if (result.ID == Opening.Foam && Opening.Beat <= Opening.Beats.Demo) return 25;
            if (result.Sign == MixSign.Nothing) return 2;
            return 10 + (right ? 2 : 0);
        }

        /// <summary>Jars on the shelf with nothing left in them, which Ketevan refills in the connected lab.</summary>
        public static IEnumerable<Reagent> Empty => Mixing.Reagents.Where(r => !r.Product && Mixing.Known(r) && Mixing.Stock(r.ID) == 0);
        /// <summary>Discoveries that bring the burner in the connected lab, where there is no order board to buy it from.</summary>
        private const int BurnerAfter = 12, FindPay = 3;

        private LabWindow window;
        private Transform shelf, guesses;
        private RectTransform stage, shelfView;
        private TMP_Text headline, detail, pairText;
        private Button book;
        private NextGlow next;
        private Image beakerLiquid;
        private RectTransform flaskInterior;
        private RectTransform pourTarget;
        private bool demoPouring;
        private static readonly Vector2 FlaskCenter = new Vector2(0, -36);
        private static readonly Vector2 FlaskSize = Vector2.one * 204;
        private const float FlaskMouth = 64;
        private readonly List<string> picked = new List<string>();
        private readonly Dictionary<string, RectTransform> spots = new Dictionary<string, RectTransform>();
        private MixSign? guess;
        private Coroutine show;
        /// <summary>The full-screen bench (04 §3); null while closed.</summary>
        private BenchScene scene;
        private Button heatButton;
        /// <summary>The burner is lit: heat-only results can happen (02 beat 7).</summary>
        public bool Heat { get; private set; }
        private string last = "";

        public bool IsOpen => window != null;
        /// <summary>The redesign's full-screen bench is the scene itself, not an overlay (04 §2).</summary>
        public bool FullScreen => scene != null;
        public bool DemoEffectPlaying => demoPouring || show != null;
        /// <summary>Everything the last action said, headline and explanation together.</summary>
        public string Feedback => last;
        public IReadOnlyList<string> Picked => picked;
        public MixSign? Guessed => guess;
        /// <summary>Where a jar ("vinegar"…), the guess tiles ("guess") or the mix button ("mix") is, for the tutorial pointer.</summary>
        public RectTransform Spot(string key) => window != null && spots.TryGetValue(key, out var rect) && rect != null ? rect : null;

        public void Open()
        {
            if (window != null) { LabUI.BringToFront(window); return; }
            picked.Clear(); guess = null; last = ""; pending = false;
            OpenScene();
        }

        private void OpenScene()
        {
            scene = BenchScene.Open("შერევის მაგიდა", Opening.FirstLabDemo ? null : () => CollectionScreen.Open("reactions"));
            window = scene.Window;
            window.Closed = () => { StopAllCoroutines(); window = null; show = null; demoPouring = false; scene = null; heatButton = null; chip = null; spots.Clear(); };
            next = NextGlow.On(window);
            next.Nudge = () => Say(Allowed != null ? "შეეხე ბოთლს" : picked.Count == 1 ? "ახლა მეორე ქილა" : "შეეხე ქილას", "ან გადაიტანე კოლბაში.");
            book = scene.Book;
            shelf = scene.Tray; shelfView = scene.TrayView;
            guesses = scene.Guesses; spots["guess"] = scene.Guesses;
            // The drawing has its own box, so clearing it never takes the stage's labels with it.
            var box = LabUI.Panel(scene.Stage, "სცენა", Color.clear); box.sprite = null;
            stage = box.rectTransform;
            Place(stage, new Vector2(0.5f, 0.5f), Vector2.zero, MixBox);
            pourTarget = (RectTransform)LabUI.Object(stage, "კოლბის პირი").transform;
            Place(pourTarget, new Vector2(0.5f, 0.5f), new Vector2(0, FlaskMouth), Vector2.zero);
            chip = scene.Chip("ფორმულა ამარტივებს: ხსნარში იონებია", "მარილები წყალში იონებად იშლება — დამუხტულ ნაწილაკებად. ფორმულა მათ ერთად წერს, რომ წაკითხვა ადვილი იყოს.");
            chip.gameObject.SetActive(false);
            headline = scene.Headline; detail = scene.Detail;
            // A reaction can report the result, reward and newly unlocked ingredients together.
            LabUI.Size(detail.transform.parent.gameObject, 98);
            LabUI.Size(detail.gameObject, 64);
            if (GameSaveManager.Instance.Data.tools.Contains("burner")) AddHeat();
            // Folded kits (04 §1): balance it, the balloon valve and speed, as modes from chapter 4.
            if (GameSaveManager.Instance.Data.chapter >= KitBenchUI.FoldChapter)
                foreach (var mode in new[] { LabKits.Balance, LabKits.Valve, LabKits.Speed })
                { var m = mode; scene.Tool(m.Title, () => { window.Close(); LabGame.Instance.Tables.Open(m); }, false); }
            pairText = LabUI.Text(scene.Stage, "", UiTokens.Title, LabUI.Gold); pairText.alignment = TextAlignmentOptions.Center; pairText.fontStyle = FontStyles.Bold;
            pairText.enableAutoSizing = true; pairText.fontSizeMin = UiTokens.Minimum; pairText.fontSizeMax = UiTokens.Title;
            Place(pairText.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(520, 44)); // clear of the model chip
            if (Opening.FirstLabDemo) Say("ჯერ ზეჟანგი ჩაასხი.", "შეეხე ქილას ან გადაიტანე კოლბაში.");
            else Say("ჩაასხი ორი ქილა კოლბაში!", Heat ? "სანთურა ანთია." : "შეეხე ქილას ან გადაიტანე.");
            Refresh();
            Beaker(null, null);
        }

        private void AddHeat() => heatButton = scene.Tool("გაცხელება", () => { Heat = !Heat; AudioManager.Instance?.Click(); Refresh(); Beaker(null, null); }, Heat);

        private static readonly Vector2 MixBox = new Vector2(420, 380);
        private Button chip;

        private void Update()
        {
            if (scene == null || stage == null) return;
            // Between the two pours the flask steps up above the optional guess row; it grows back for the reaction.
            bool asking = CanGuess;
            if (scene.GuessesShown != asking) scene.ShowGuesses(asking);
            if (HintJar != null && picked.Count == 0 && show == null && Time.unscaledTime > nextWiggle)
            {
                nextWiggle = Time.unscaledTime + 2.5f;
                Juice.Bounce(Spot(HintJar));
            }
            float lowerBand = asking ? UiTokens.Primary + 12 : 22;
            const float titleBand = 52;
            float room = Mathf.Max(0, scene.Stage.rect.height - lowerBand - titleBand);
            stage.localScale = Vector3.one * Mathf.Min(room / MixBox.y, scene.Stage.rect.width / MixBox.x);
            bool shaking = Time.unscaledTime < shakeUntil;
            stage.anchoredPosition = new Vector2(shaking ? Random.Range(-7f, 7f) : 0,
                (lowerBand - titleBand) / 2 + (shaking ? Random.Range(-5f, 5f) : 0));
        }
        private float shakeUntil, nextWiggle;
        /// <summary>The jar that wiggles for a stuck player (02 beat 6); picking it clears it.</summary>
        public static string HintJar;
        public void Hint(string line) { if (window != null) Say(line, ""); }

        /// <summary>A jar in stock that makes something new, best with one the player has already used; null when nothing is left.</summary>
        public static string JarToTry()
        {
            bool Ready(string id) => Mixing.Known(Mixing.Get(id)) && Mixing.Stock(id) > 0;
            bool Used(string id) => Mixing.Results.Any(r => (r.A == id || r.B == id) && LabProgress.Owns(r.ID));
            var open = Mixing.Results.Where(r => !r.Heated && r.Sign != MixSign.Nothing && !LabProgress.Owns(r.ID) && Ready(r.A) && Ready(r.B)).ToArray();
            var best = open.FirstOrDefault(r => Used(r.A) || Used(r.B)) ?? open.FirstOrDefault();
            return best == null ? null : Used(best.A) ? best.B : best.A;
        }
        private static bool Shakes => !Juice.Calm && !GameSaveManager.Instance.Data.shakeOff;

        private bool CanGuess => !Opening.FirstLabDemo && picked.Count == 1 && !pending && !demoPouring && show == null;

        public void Pick(string id) => Pick(id, null);

        private void Pick(string id, Vector2? releasedAt)
        {
            var reagent = Mixing.Get(id);
            if (window == null || reagent == null || !Mixing.Known(reagent) || pending || demoPouring) return;
            if (Opening.Beat == Opening.Beats.Demo && show != null) return;
            if (picked.Count == 1 && picked.Remove(id)) { guess = null; Refresh(); Preview(); return; }
            if (Allowed != null && !Allowed.Contains(id)) return;
            if (Allowed != null && id == "yeast" && !picked.Contains("peroxide")) { Say("ჯერ ზეჟანგი!", "საფუარს მის მერე ჩავყრით."); return; }
            if (Mixing.Stock(id) == 0 && !Buy(id)) return;
            if (picked.Count == 2) { picked.Clear(); guess = null; } // after a reaction, a new pour starts a new pair
            picked.Add(id);
            pending = picked.Count == 2;
            if (HintJar == id) HintJar = null;
            AudioManager.Instance?.Click();
            // The pour itself is the experiment: the jar tips, the stream lands, and the second landing starts the reaction.
            Vector2 from = releasedAt ?? (Vector2)stage.InverseTransformPoint(spots[id].position);
            StartCoroutine(Pour(reagent, from));
            Refresh();
            if (!Demo) Juice.Bounce(spots[id]);
        }

        private static bool Demo => Allowed != null && Opening.Beat == Opening.Beats.Demo;

        private IEnumerator Pour(Reagent reagent, Vector2 from)
        {
            demoPouring = true;
            bool first = picked.Count == 1, demo = Demo;
            if (first && !demo) Beaker(null, null); // a new pair starts in a clean flask
            float side = from.x > 0 ? 1 : -1;
            Vector2 raised = new Vector2(side * 64, FlaskMouth + 49);
            var jar = Shape("ჩამოსასხმელი ქილა", from, new Vector2(72, 86), Color.white);
            jar.sprite = Glassware.Get(Glassware.ShapeFor(reagent.ID), reagent.Color, 0.5f);
            jar.preserveAspect = true;
            Color streamColor = first && demo ? new Color32(132, 185, 210, 255) : reagent.Color;
            var stream = Shape("ნაკადი", Vector2.zero, Vector2.zero, streamColor);
            stream.sprite = null;
            var insideStream = Shape("ნაკადი კოლბაში", Vector2.zero, Vector2.zero, streamColor, inside: true);
            insideStream.sprite = null;
            jar.transform.SetAsLastSibling();
            var liquid = beakerLiquid.rectTransform;
            const float lift = 0.2f, rim = 0.3f, contact = 0.39f, end = 0.57f, floor = -143;
            float initial = first ? 0 : liquid.sizeDelta.y;
            bool landed = false;
            if (first) beakerLiquid.color = reagent.Color;
            Color before = beakerLiquid.color, blend = Color.Lerp(before, reagent.Color, 0.5f);
            Say("", "");

            for (float t = 0; t < end; t += Time.unscaledDeltaTime)
            {
                float tilt = Mathf.SmoothStep(0, 1, t / lift);
                jar.rectTransform.anchoredPosition = Juice.Calm ? raised : Vector2.Lerp(from, raised, tilt);
                jar.rectTransform.localRotation = Quaternion.Euler(0, 0, side * Mathf.Lerp(0, 104, Juice.Calm ? 1 : tilt));
                var lip = raised + (Vector2)(jar.rectTransform.localRotation * (Vector3.up * 34));
                float fill = Mathf.InverseLerp(contact, end, t);
                float depth = Mathf.Lerp(initial, first ? 44 : 60, fill);
                float surface = floor + depth;
                liquid.sizeDelta = new Vector2(200, depth);
                liquid.anchoredPosition = new Vector2(0, floor + depth / 2) - FlaskCenter;
                if (!first && !demo) beakerLiquid.color = Color.Lerp(before, blend, fill);

                // Draw the stream above the rim and clip the part inside the glass to the opening.
                float reach = Mathf.InverseLerp(lift, rim, t);
                Vector2 mouth = new Vector2(0, FlaskMouth);
                Vector2 streamEnd = Vector2.Lerp(lip, mouth, reach);
                var segment = streamEnd - lip;
                float width = 5 * (1 - fill * 0.8f);
                stream.rectTransform.anchoredPosition = (lip + streamEnd) / 2;
                stream.rectTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(-segment.x, segment.y) * Mathf.Rad2Deg);
                stream.rectTransform.sizeDelta = new Vector2(width, segment.magnitude);
                float liquidEnd = Mathf.Lerp(FlaskMouth, surface, Mathf.InverseLerp(rim, contact, t));
                insideStream.rectTransform.anchoredPosition = new Vector2(0, (FlaskMouth + liquidEnd) / 2) - FlaskCenter;
                insideStream.rectTransform.sizeDelta = new Vector2(width, FlaskMouth - liquidEnd);
                if (t >= contact && !landed)
                {
                    landed = true;
                    if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Drop(first ? 0.86f : 1.14f);
                    if (!Juice.Calm) UIFx.Burst(flaskInterior, new Vector2(0, surface) - FlaskCenter, streamColor, 5);
                }
                yield return null;
            }

            Destroy(stream.gameObject);
            Destroy(insideStream.gameObject);
            Destroy(jar.gameObject);
            demoPouring = false;
            if (first)
            {
                liquid.sizeDelta = new Vector2(200, 44);
                liquid.anchoredPosition = new Vector2(0, floor + 22) - FlaskCenter;
                if (!demo) Say("ახლა მეორე ქილა!", "ბონუსი: მანამდე ქვემოთ გამოიცანი, რა მოხდება.");
                else
                {
                    beakerLiquid.color = new Color32(244, 150, 190, 255);
                    if (Opening.FirstLabDemo) Say("ახლა დაამატე საფუარი.", "დააკვირდი, რა მოხდება კოლბაში.");
                    else Say("შენი ჯერია: ჩაყარე საფუარი!", "თუ გინდა, ჯერ გამოიცანი, რა მოხდება.");
                }
            }
            else Mix();
        }

        /// <summary>The opening's demo: the teacher pours this jar herself, and the player is handed the rest.</summary>
        public void PourForPlayer(string id)
        {
            if (window == null || picked.Contains(id)) return;
            Pick(id);
            if (Allowed != null) Allowed = Allowed.Where(a => a != id).ToArray();
            Refresh();
        }

        /// <summary>The second jar is flying into the flask: its landing starts the reaction.</summary>
        private bool pending;

        /// <summary>An empty jar buys one more from the storage shop on tap; greenhouse plants are picked there.</summary>
        private bool Buy(string id)
        {
            var material = LabProgress.Material(id);
            var data = GameSaveManager.Instance.Data;
            string name = Mixing.Get(id).Name;
            if (Mixing.Get(id).Product) { var again = Mixing.Recipe(id); Say(name + " გამოგელია.", "ისევ გააკეთე: " + Mixing.Get(again.A).Name + " + " + Mixing.Get(again.B).Name + "."); return false; }
            if (ConnectedLab.Active) { Say(name + " გამოგელია.", id is "cabbage" or "lemon" ? "სათბურში მოკრიფე ან ქეთევანს შეავსებინე." : "ქეთევანი ქილებს შეგივსებს, სათავსოში."); return false; }
            if (material == null || material.Price == 0) { Say(name + " გამოგელია.", "ის სათბურში იზრდება — მოკრიფე იქ."); return false; }
            if (data.chemCoins < material.Price) { Say("ქიმქოინები არ გყოფნის.", name + " " + material.Price + " ღირს. შეასრულე შეკვეთა!"); return false; }
            data.chemCoins -= material.Price;
            LabProgress.Give(id, 1);
            GameSaveManager.Instance.Commit();
            AudioManager.Instance?.Coin();
            Say("იყიდე: " + name, "−" + material.Price + " ქიმქოინი");
            return true;
        }

        public void Guess(MixSign sign)
        {
            if (window == null) return;
            if (!CanGuess) return; // a prediction is an optional bonus, made between the two pours
            guess = sign; AudioManager.Instance?.Click();
            Refresh();
            Say("ვარაუდი: " + Mixing.SignName(sign), "ახლა ჩაასხი მეორე ქილა და ნახე!");
        }

        /// <summary>The beaker shows what is in it before mixing: one jar's colour, or the two blended.</summary>
        private void Preview()
        {
            if (window == null) return;
            Beaker(null, null);
            if (picked.Count == 0 || beakerLiquid == null) return;
            var a = Mixing.Get(picked[0]).Color;
            beakerLiquid.color = picked.Count == 1 ? a : Color.Lerp(a, Mixing.Get(picked[1]).Color, 0.5f);
        }

        public void Mix()
        {
            if (window == null) return;
            if (picked.Count < 2) { Say("შეეხე ორ ქილას.", "ორი ნივთიერება გვჭირდება."); return; }
            if (!pending || demoPouring) return; // this pair already reacted or is still pouring
            pending = false;
            if (picked.Any(p => Mixing.Stock(p) == 0)) { Say("ინგრედიენტი გამოგელია.", "შეეხე ქილას, რომ იყიდო."); picked.RemoveAt(1); Refresh(); return; }
            foreach (string p in picked) if (!Mixing.Free(p)) LabProgress.Take(p, 1);
            var a = Mixing.Get(picked[0]); var b = Mixing.Get(picked[1]);
            var result = Mixing.Find(a.ID, b.ID, Heat);
            var sign = result?.Sign ?? MixSign.Nothing;
            bool openingFoam = result?.ID == Opening.Foam && Opening.Beat == Opening.Beats.Demo;
            var made = result?.Makes != null ? Mixing.Get(result.Makes) : null;
            bool newJar = made != null && made.Product && !Mixing.Known(made); // before the result is collected
            bool right = guess == sign, fresh = result != null && LabProgress.Collect(result.ID);
            LabProgress.CountStat("mix");
            LastGuessRight = right;
            int paid = OpeningPay(result, fresh, right, a.ID, b.ID, out string known);
            GameSaveManager.Instance.Data.chemCoins += paid;
            if (!openingFoam) LabGame.Instance?.HUD?.Coins(paid);
            // What the mix made goes on the shelf as a jar you can mix again.
            if (made != null) LabProgress.Give(made.ID, 1);
            bool flame = false;
            if (ConnectedLab.Active && fresh)
            {
                foreach (var jar in Mixing.UnlockedAt(Mixing.Discovered)) LabProgress.Give(jar.ID, 2);
                flame = Mixing.Discovered >= BurnerAfter && !GameSaveManager.Instance.Data.tools.Contains("burner");
                if (flame) { GameSaveManager.Instance.Data.tools.Add("burner"); AddHeat(); }
            }
            var order = OrdersOpen ? Orders.Deliver(sign) : null;
            GameSaveManager.Instance.Commit();

            // What happened, big; whether the guess was right and why, small.
            string head = Mixing.SignName(sign) + "!" + (right ? "  სწორად გამოიცანი!" : "");
            string why = (right || guess == null ? "" : "შენ ფიქრობდი: „" + Mixing.SignName(guess) + "“, სინამდვილეში — „" + Mixing.SignName(sign) + "“. ")
                + (result != null ? result.Why : Mixing.NoReaction(a, b))
                + (Faster(result) ? "  სანთურა ანთია: ცხელ ხსნარში ნაწილაკები უფრო სწრაფად მოძრაობენ, ამიტომ რეაქციაც უფრო სწრაფია." : "")
                + (flame ? "  ახალი: სანთურა! ზემოთ ჩართე." : "") + known + (paid > 0 ? "  +" + paid + " ქიმქოინი" : "")
                + (made != null ? "  თაროზე: +1 " + made.Name + (newJar ? " — ახალი ქილა!" : "") : "")
                + (fresh && Mixing.UnlockedAt(Mixing.Discovered).Length > 0 ? "  ახალი ქილები თაროზე: " + string.Join(", ", Mixing.UnlockedAt(Mixing.Discovered).Select(r => r.Name)) + "!" : "")
                + (order != null ? "  " + order.Name + ": შეკვეთა შესრულდა! +" + Orders.Pay + " ქიმქოინი" : "");
            if (!openingFoam)
            {
                Say(head, why, right ? LabUI.Green : LabUI.Ink);
                if (fresh || order != null) AmbientAudio.Instance?.Sparkle(); else if (right) AudioManager.Instance?.Correct();
            }
            guess = null;
            Refresh();
            Beaker(a, b, result);
            if (!openingFoam)
            {
                Juice.Bounce(stage);
                UIFx.Burst(stage, Vector2.zero, result?.Color ?? a.Color, 16);
                if (fresh) StartCoroutine(Discovered(result, paid, newJar ? made : Mixing.UnlockedAt(Mixing.Discovered).FirstOrDefault()));
            }
            if (order != null) LabGame.Instance?.HUD.Refresh();
        }

        private void Say(string head, string why, Color? color = null)
        {
            last = head + "\n" + why;
            if (headline == null) return;
            headline.text = head; headline.color = color ?? LabUI.Green;
            detail.text = why;
        }

        // ------------------------------------------------------------ layout

        private void Refresh()
        {
            Ui.Clear(shelf);
            foreach (var r in Mixing.Reagents) if (Mixing.Known(r) && (Allowed == null || Allowed.Contains(r.ID))) Jar(r);
            Ui.Clear(guesses);
            for (int i = 0; i < Mixing.SignNames.Length; i++) GuessTile((MixSign)i);
            int found = Mixing.Results.Count(r => LabProgress.Owns(r.ID));
            if (book != null) NextGlow.Progress(book, "წიგნი " + found + "/" + Mixing.Results.Length, found, Mixing.Results.Length);
            // The beaker's two slots: "? + ?" fills in as jars are picked.
            pairText.text = (picked.Count > 0 ? Mixing.Get(picked[0]).Name : "?") + "  +  " + (picked.Count > 1 ? Mixing.Get(picked[1]).Name : "?");
            // The gold ring says what comes next: always a jar. The guess row is a bonus, never the next step.
            string jar = Allowed?.FirstOrDefault(id => !picked.Contains(id)) ?? HintJar;
            next.Drop = stage;
            next.Target = jar != null && Spot(jar) != null ? Spot(jar) : shelfView;
            scene.ShowGuesses(CanGuess);
            if (heatButton != null) heatButton.GetComponent<Image>().color = Heat ? UiTokens.Sage : UiTokens.Paper; // "on" is a state (Sage), not the screen's action
            if (Heat) pairText.text = "გაცხელებული: " + pairText.text;
        }

        /// <summary>One jar on the shelf: its colour in a glass, the name and how many are left (or the price).</summary>
        private void Jar(Reagent r)
        {
            string id = r.ID;
            bool selected = picked.Contains(id);
            var tile = LabUI.Button(shelf, "", () => Pick(id), 100);
            LabUI.Size(tile.gameObject, 112, 150, 0); // thumb-sized jars in the sideways tray
            BenchDrag.On(tile.gameObject, Glassware.Get(Glassware.ShapeFor(id), r.Color, 0.5f), Color.white, scene.Stage, e =>
            {
                if (picked.Contains(id)) return;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(stage, e.position, e.pressEventCamera, out var releasedAt);
                Pick(id, releasedAt);
            });
            tile.GetComponent<Image>().color = selected ? LabUI.Mint : LabUI.Paper;
            spots[id] = (RectTransform)tile.transform;
            // Pastel pixel glassware: each jar keeps its own shape (flask, round flask or tube).
            var glass = LabUI.Object(tile.transform, "მინა", typeof(Image)).GetComponent<Image>();
            glass.sprite = Glassware.Get(Glassware.ShapeFor(id), r.Color, Mixing.Stock(id) > 0 ? 0.5f : 0.08f); glass.raycastTarget = false;
            glass.preserveAspect = true;
            Place(glass.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(40, 50));
            var label = tile.GetComponentInChildren<TMP_Text>();
            label.text = r.Name; label.color = LabUI.Ink; label.fontStyle = FontStyles.Bold;
            label.fontSizeMin = UiTokens.Minimum; label.fontSizeMax = UiTokens.Label; label.alignment = TextAlignmentOptions.Bottom;
            label.rectTransform.offsetMin = new Vector2(4, 11); label.rectTransform.offsetMax = new Vector2(-4, -54);
            int stock = Mixing.Stock(id);
            var material = LabProgress.Material(id);
            string badgeText = Mixing.Free(id) ? "∞" : stock > 0 ? "×" + stock : r.Product || ConnectedLab.Active ? "×0" : material != null && material.Price > 0 ? material.Price.ToString() : "სათბ.";
            var badge = LabUI.Panel(tile.transform, "რაოდენობა", stock > 0 ? LabUI.Navy : new Color32(150, 156, 140, 255));
            var count = LabUI.Text(badge.transform, badgeText, 12, Color.white); count.alignment = TextAlignmentOptions.Center; count.fontStyle = FontStyles.Bold;
            count.enableAutoSizing = true; count.fontSizeMin = UiTokens.Minimum; count.fontSizeMax = UiTokens.Minimum;
            Place(badge.rectTransform, Vector2.one, new Vector2(-28, -18), new Vector2(54, 30));
            LabUI.Fill(count.rectTransform, 2);
        }

        private void GuessTile(MixSign sign)
        {
            var tile = LabUI.Button(guesses, "", () => Guess(sign), UiTokens.Primary);
            tile.GetComponent<Image>().color = guess == sign ? LabUI.Green : LabUI.Paper;
            var icon = LabUI.Object(tile.transform, "ნიშანი", typeof(Image)).GetComponent<Image>();
            icon.sprite = SignSprite(sign); icon.preserveAspect = true; icon.raycastTarget = false;
            Place(icon.rectTransform, new Vector2(0, 0.5f), new Vector2(36, 4), new Vector2(46, 46));
            var label = tile.GetComponentInChildren<TMP_Text>();
            label.text = Mixing.SignNames[(int)sign]; label.color = guess == sign ? Color.white : LabUI.Ink;
            label.alignment = TextAlignmentOptions.Left; label.fontSizeMin = UiTokens.Minimum; label.fontSizeMax = UiTokens.Label;
            label.rectTransform.offsetMin = new Vector2(68, 12);
        }

        private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = anchor; rect.anchoredPosition = position; rect.sizeDelta = size;
        }

        // ------------------------------------------------------------ discovery

        /// <summary>A first discovery: watch the atoms regroup, then the gold card.</summary>
        private IEnumerator Discovered(MixResult result, int paid, Reagent jar)
        {
            // On the full-screen bench the strip fills the stage (up to 2×) and never covers the tray.
            if (window != null)
            {
                // See the reaction itself first, with room to play out (a first find gets a longer look), then its molecules.
                for (float t = 0; t < ShowSeconds + FirstLook && window != null; t += Time.unscaledDeltaTime) yield return null;
                if (window == null) yield break;
                yield return ChemFx.Reaction(scene.Stage, result.Equation, scene.StripScale);
            }
            if (window == null) yield break;
            // The full-screen bench: the strip played above the stage; now the shared discovery card (05 §5.5).
            bool seen = false;
            CompletionCard.Discovery(result.Title, ChemFx.Pretty(result.Equation), result.Why + (jar != null ? "\nახალი ქილა თაროზე: " + jar.Name + "!" : ""),
                paid, () => seen = true, result.Color);
            yield return new WaitUntil(() => seen || window == null);
        }

        // ------------------------------------------------------------ the beaker

        private void Beaker(Reagent a, Reagent b, MixResult result = null)
        {
            if (show != null) StopCoroutine(show);
            if (signature != null) StopCoroutine(signature);
            show = signature = null;
            if (chip != null) chip.gameObject.SetActive(result != null && result.Ionic);
            foreach (Transform child in stage)
                if (child != pourTarget) { child.gameObject.SetActive(false); Destroy(child.gameObject); }
            Shape("დახლი", new Vector2(0, -149), new Vector2(360, 18), new Color32(185, 169, 148, 255));
            Shape("დახლის კიდე", new Vector2(0, -140), new Vector2(360, 5), new Color32(255, 243, 214, 255));
            var tubes = Shape("სინჯარები", new Vector2(-122, -114), new Vector2(88, 46), Color.white);
            tubes.type = Image.Type.Simple;
            tubes.sprite = LabFixtures.Tubes;
            var start = a == null ? Color.clear : Color.Lerp(a.Color, b.Color, 0.5f);
            var outline = Shape("კოლბა", FlaskCenter, FlaskSize, Color.white);
            outline.type = Image.Type.Simple;
            outline.sprite = LabFixtures.Flask(true, new Color32(214, 238, 225, 255));
            var interior = Shape("კოლბის შიგნით", FlaskCenter, FlaskSize, Color.white);
            interior.type = Image.Type.Simple;
            interior.sprite = FlaskInteriorSprite;
            interior.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            flaskInterior = interior.rectTransform;
            var liquid = Shape("სითხე", new Vector2(0, -115), new Vector2(200, 56), start, inside: true);
            beakerLiquid = liquid;
            if (a == null) return;
            if (result?.ID == Opening.Foam && Opening.Beat == Opening.Beats.Demo)
            {
                pairText.gameObject.SetActive(false);
                show = StartCoroutine(DemoFoam(liquid));
                return;
            }
            var label = LabUI.Text(stage, "", 28, Color.white); // the stage is drawn at ~0.75×: still ≥ 18 px on screen
            label.alignment = TextAlignmentOptions.Center; label.fontStyle = FontStyles.Bold;
            Place(label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -168), new Vector2(340, 44));
            show = StartCoroutine(Animate(liquid, label, start, result));
        }

        private IEnumerator DemoFoam(Image liquid)
        {
            var blush = new Color32(244, 156, 185, 255);
            var cream = new Color32(255, 234, 226, 255);
            liquid.color = blush;
            var foam = Shape("ქაფი კოლბაში", new Vector2(0, -88), Vector2.zero, Color.Lerp(blush, cream, 0.35f), inside: true);
            foam.sprite = null;
            var surface = Shape("ქაფის ზედაპირი", new Vector2(0, -88), new Vector2(175, 17), cream, true, inside: true);
            var bubbles = new Image[12];
            for (int i = 0; i < bubbles.Length; i++)
            {
                bubbles[i] = Shape("ბუშტუკი", Vector2.zero, Vector2.one * (5 + 2 * (i % 4)), cream, true, inside: true);
                bubbles[i].enabled = false;
            }
            var spill = new Image[14];
            for (int i = 0; i < spill.Length; i++)
            {
                spill[i] = Shape("ქაფი კოლბის პირიდან", Vector2.zero, Vector2.zero, i % 3 == 0 ? cream : blush, true);
                spill[i].enabled = false;
            }

            const float baseY = -92, overflow = 1.0f;
            bool brokeSurface = false;
            for (float t = 0; t < 2.25f; t += Time.unscaledDeltaTime)
            {
                float height = Mathf.SmoothStep(baseY, FlaskMouth, Mathf.InverseLerp(0.18f, overflow, t));
                foam.rectTransform.sizeDelta = new Vector2(200, height - baseY + 4);
                foam.rectTransform.anchoredPosition = new Vector2(0, (height + baseY) / 2) - FlaskCenter;
                surface.rectTransform.anchoredPosition = new Vector2(0, height) - FlaskCenter;
                for (int i = 0; i < bubbles.Length; i++)
                {
                    float age = t - i * 0.05f;
                    float rise = Mathf.Repeat(age * 145, 140);
                    bubbles[i].enabled = age >= 0 && baseY + rise < height + 10;
                    bubbles[i].rectTransform.anchoredPosition = new Vector2(-45 + i * 37 % 90, baseY + rise) - FlaskCenter;
                }

                if (t >= overflow && !brokeSurface)
                {
                    brokeSurface = true;
                    if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Splash();
                    last = "ქაფი ამოვიდა!";
                }
                for (int i = 0; i < spill.Length; i++)
                {
                    float grow = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(overflow + i * 0.053f, overflow + i * 0.053f + 0.22f, t));
                    float reach = i / (spill.Length - 1f);
                    float side = i % 2 == 0 ? -1 : 1;
                    float spread = reach * reach;
                    spill[i].enabled = grow > 0;
                    spill[i].rectTransform.anchoredPosition = new Vector2(52 * spread + side * (5 + 8 * reach), FlaskMouth + reach * (101 - 53 * spread));
                    spill[i].rectTransform.sizeDelta = new Vector2(22 + 18 * reach, 23 + 12 * reach) * grow;
                }
                yield return null;
            }
            show = null;
        }

        private IEnumerator Animate(Image liquid, TMP_Text label, Color start, MixResult result)
        {
            var sign = result?.Sign ?? MixSign.Nothing;
            var end = result?.Color ?? start;
            var bits = new List<(Image image, Vector2 from, float delay)>();
            // Every sign has its own motion: gas bubbles rise and pop, solids settle, crystals dissolve,
            // a new colour swirls in from the middle, and heat shimmers up out of the beaker.
            if (sign != MixSign.Nothing)
                for (int i = 0; i < 18; i++)
                {
                    var from = sign == MixSign.Gas ? new Vector2(Random.Range(-84f, 84f), -165) : sign == MixSign.Colour ? new Vector2(0, -100)
                        : sign == MixSign.Heat ? new Vector2(Random.Range(-60f, 60f), -60) : new Vector2(Random.Range(-84f, 84f), sign == MixSign.Solid ? -40 : -70);
                    var color = sign == MixSign.Gas ? new Color(1, 1, 1, 0.85f) : sign == MixSign.Solid ? Color.Lerp(end, Color.white, 0.3f)
                        : sign == MixSign.Colour ? Color.Lerp(end, Color.white, 0.15f) : sign == MixSign.Heat ? new Color(1, 0.62f, 0.3f, 0.8f) : Color.white;
                    float size = sign == MixSign.Gas ? Random.Range(9f, 18f) : sign == MixSign.Heat ? 8f : 11f;
                    bits.Add((Shape("ნაწილაკი", from, Vector2.one * size, color, true, inside: true), from, Random.Range(0f, 1.2f)));
                }
            // The one variable worth reasoning about: the lit burner speeds up a reaction that also happens cold.
            float speed = Faster(result) ? 1.6f : 1;
            signature = StartCoroutine(Signature(sign, end, result, speed));
            float[] cues = Cues(sign);
            int cue = 0;
            for (float t = 0; t < ShowSeconds; t += Time.unscaledDeltaTime * speed)
            {
                if (liquid == null) yield break;
                // Each sign has its own sound too: fizzing pops, a rising swirl, low settling taps.
                if (cue < cues.Length && t >= cues[cue])
                {
                    if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Drop(cues[cue + 1]);
                    cue += 2;
                }
                liquid.color = Color.Lerp(start, end, Mathf.Clamp01(t / 1.4f));
                if (sign == MixSign.Heat) liquid.color = Color.Lerp(liquid.color, LabUI.Coral, 0.35f * Mathf.Abs(Mathf.Sin(t * 4)));
                foreach (var (image, from, delay) in bits)
                {
                    float s = Mathf.Clamp01((t - delay) / 1.1f);
                    var tint = image.color;
                    if (sign == MixSign.Gas)
                    {
                        image.rectTransform.anchoredPosition = from + new Vector2(Mathf.Sin(t * 6 + delay * 9) * 6, s * 150);
                        // At the surface each bubble pops: a quick swell and fade.
                        float pop = Mathf.Clamp01((s - 0.85f) / 0.15f);
                        image.rectTransform.localScale = Vector3.one * (1 + pop * 0.8f);
                        tint.a = 0.85f * (1 - pop);
                    }
                    else if (sign == MixSign.Solid) image.rectTransform.anchoredPosition = from + new Vector2(0, -s * 120);
                    else if (sign == MixSign.Colour)
                    {
                        float angle = delay * 20 + t * 5, radius = 70 * (1 - s);
                        image.rectTransform.anchoredPosition = from + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) * 0.5f) * radius;
                        tint.a = 1 - s * s;
                    }
                    else if (sign == MixSign.Heat)
                    {
                        image.rectTransform.anchoredPosition = from + new Vector2(Mathf.Sin(t * 5 + delay * 7) * 8, s * 140);
                        tint.a = 0.8f * (1 - s);
                    }
                    else
                    {
                        image.rectTransform.anchoredPosition = from;
                        image.rectTransform.localScale = Vector3.one * (1 - s);
                    }
                    image.rectTransform.anchoredPosition -= FlaskCenter;
                    tint.a *= sign == MixSign.Dissolves ? 1 - s : 1;
                    image.color = tint;
                }
                yield return null;
            }
            if (label != null)
            {
                // The observation reads without colour: its guess-tile symbol beside the words.
                label.text = Mixing.SignName(sign);
                var icon = Shape("დაკვირვების ნიშანი", label.rectTransform.anchoredPosition + new Vector2(-label.preferredWidth / 2 - 26, 0), Vector2.one * 36, Color.white);
                icon.sprite = SignSprite(sign); icon.preserveAspect = true;
            }
            show = null;
        }

        private bool Faster(MixResult result) => Heat && result != null && !result.Heated && result.Sign != MixSign.Nothing && result.Sign != MixSign.Heat;

        /// <summary>(time, pitch) pairs for a sign's sound over the reaction.</summary>
        private static float[] Cues(MixSign sign) => sign switch
        {
            MixSign.Gas => new[] { 0.45f, 1.9f, 0.6f, 2.2f, 0.8f, 1.7f, 0.95f, 2.3f, 1.15f, 2f, 1.4f, 2.4f },
            MixSign.Colour => new[] { 0.2f, 0.9f, 0.45f, 1.05f, 0.7f, 1.2f, 0.95f, 1.4f },
            MixSign.Solid => new[] { 0.7f, 0.55f, 1.1f, 0.6f, 1.5f, 0.5f },
            MixSign.Dissolves => new[] { 0.3f, 1f, 0.9f, 1.1f },
            _ => new float[0],
        };

        private const float ShowSeconds = 2.4f, FirstLook = 1.2f;
        private Coroutine signature;

        /// <summary>Each sign's big moment on the full-screen bench (04 §3): the foam snake, a balloon, a colour bloom, snow that settles, a thermometer.</summary>
        private IEnumerator Signature(MixSign sign, Color end, MixResult result, float speed)
        {
            bool foam = result != null && result.ID == Opening.Foam, balloon = sign == MixSign.Gas && !foam && GameSaveManager.Instance.Data.chapter >= KitBenchUI.FoldChapter;
            var pieces = new List<Image>();
            Image bloom = null, air = null, mercury = null;
            if (foam)
            {
                if (Shakes) shakeUntil = Time.unscaledTime + 0.8f;
                for (int i = 0; i < 26; i++) pieces.Add(Shape("ქაფი", new Vector2(0, FlaskMouth), Vector2.one * 10, Color.Lerp(new Color32(250, 170, 205, 255), Color.white, i % 3 * 0.35f), true));
            }
            else if (balloon) air = Shape("ბუშტი", new Vector2(0, FlaskMouth), Vector2.one * 20, new Color32(240, 120, 120, 255), true);
            else if (sign == MixSign.Colour) bloom = Shape("ფერი", new Vector2(0, -54), Vector2.one * 10, end, true, inside: true);
            else if (sign == MixSign.Solid)
                for (int i = 0; i < 22; i++) pieces.Add(Shape("თოვლი", new Vector2(-70 + i * 37 % 140, -40), Vector2.one * (8 + i % 3 * 3), Color.Lerp(end, Color.white, 0.45f), true, inside: true));
            else if (sign == MixSign.Heat)
            {
                Shape("თერმომეტრი", new Vector2(150, -20), new Vector2(26, 200), new Color(1, 1, 1, 0.85f));
                Shape("ბურთულა", new Vector2(150, -116), Vector2.one * 40, LabUI.Coral, true);
                mercury = Shape("სვეტი", new Vector2(150, -110), new Vector2(12, 10), LabUI.Coral);
                mercury.sprite = null;
            }
            for (float t = 0; t < ShowSeconds; t += Time.unscaledDeltaTime * speed)
            {
                float k = Mathf.SmoothStep(0, 1, t / 1.8f);
                for (int i = 0; i < pieces.Count; i++)
                {
                    if (pieces[i] == null) yield break;
                    if (foam)
                    {
                        float reach = k * i / (pieces.Count - 1);
                        float sway = 0.35f + 0.65f * Mathf.Sin(t * 4 + reach * 2);
                        pieces[i].rectTransform.anchoredPosition = new Vector2(sway * reach * 78, FlaskMouth + reach * 104 - reach * reach * 28);
                        pieces[i].rectTransform.sizeDelta = Vector2.one * Mathf.Lerp(16, 36, reach);
                    }
                    else
                    {
                        float s = Mathf.Clamp01((t - i * 0.05f) / 1.1f);
                        pieces[i].rectTransform.anchoredPosition = new Vector2(-70 + i * 37 % 140 + Mathf.Sin(t * 4 + i) * 5 * (1 - s), Mathf.Lerp(-40, -129 + i % 4 * 6, s)) - FlaskCenter;
                    }
                }
                if (bloom != null) { bloom.rectTransform.sizeDelta = new Vector2(174, 68) * k; bloom.rectTransform.anchoredPosition = new Vector2(0, Mathf.Lerp(-68, -112, k)) - FlaskCenter; bloom.color = new Color(end.r, end.g, end.b, 1 - k * 0.4f); }
                if (air != null) { float size = 20 + 60 * k; air.rectTransform.sizeDelta = new Vector2(size * 0.85f, size); air.rectTransform.anchoredPosition = new Vector2(Mathf.Sin(t * 3) * 3, FlaskMouth + size / 2); }
                if (mercury != null) { mercury.rectTransform.sizeDelta = new Vector2(12, 10 + 150 * k); mercury.rectTransform.anchoredPosition = new Vector2(150, -110 + (10 + 150 * k) / 2); }
                yield return null;
            }
            if (bloom != null) Destroy(bloom.gameObject);
        }

        private Image Shape(string name, Vector2 point, Vector2 size, Color color, bool round = false, bool inside = false)
        {
            var image = LabUI.Panel(inside ? flaskInterior : stage, name, color);
            if (round) image.sprite = Disc;
            Place(image.rectTransform, new Vector2(0.5f, 0.5f), inside ? point - FlaskCenter : point, size);
            image.raycastTarget = false;
            return image;
        }

        // ------------------------------------------------------------ pixel sprites

        private static Sprite disc, glass, fill;
        private static Sprite interiorSprite;
        private static Sprite FlaskInteriorSprite => interiorSprite ??= PixelArt.Make(54, 54, (x, y) =>
        {
            int edge = y < 6 ? 12 - y : y < 30 ? 9 + (y - 6) / 2 : 21;
            return y >= 3 && y < 51 && x >= edge && x < 54 - edge ? Color.white : Color.clear;
        });
        private static readonly Dictionary<MixSign, Sprite> signs = new Dictionary<MixSign, Sprite>();
        private static Sprite Disc => disc ??= PixelArt.Make(32, 32, (x, y) => Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f)) < 15.5f ? Color.white : Color.clear);

        /// <summary>A small jar: <paramref name="liquid"/> is the white fill to tint, otherwise the glass outline and shine.</summary>
        public static Sprite Glass(bool liquid)
        {
            if (liquid && fill != null) return fill;
            if (!liquid && glass != null) return glass;
            var ink = new Color32(46, 58, 64, 255);
            var sprite = PixelArt.Make(10, 12, (x, y) =>
            {
                bool neck = y >= 9 && x >= 3 && x <= 6, body = y <= 8 && x >= 1 && x <= 8;
                bool edge = neck ? x == 3 || x == 6 || y == 11 : body && (x == 1 || x == 8 || y == 0 || (y == 8 && (x < 3 || x > 6)));
                if (liquid) return body && !edge && y <= 6 ? Color.white : Color.clear;
                if (edge) return ink;
                if (body && x == 2 && y >= 2 && y <= 6) return new Color(1, 1, 1, 0.7f);
                return (neck || body) && y > 6 ? new Color(0.85f, 0.95f, 1f, 0.35f) : Color.clear;
            });
            return liquid ? fill = sprite : glass = sprite;
        }

        /// <summary>A 12px icon for each sign, so the guess tiles read without the words.</summary>
        public static Sprite SignSprite(MixSign sign)
        {
            if (signs.TryGetValue(sign, out var cached)) return cached;
            if (sign == MixSign.Heat) return signs[sign] = LabIcons.Get(LabIcon.Flame);
            Color ink = new Color32(46, 58, 64, 255), blue = new Color32(120, 190, 235, 255), white = Color.white;
            Color32[] rainbow = { new Color32(220, 70, 90, 255), new Color32(240, 190, 70, 255), new Color32(90, 190, 120, 255), new Color32(90, 140, 230, 255) };
            var sprite = PixelArt.Make(12, 12, (x, y) =>
            {
                switch (sign)
                {
                    case MixSign.Gas:
                        foreach (var (cx, cy, r) in new[] { (3.5f, 3.5f, 2.6f), (8f, 6f, 2.2f), (4.5f, 9f, 1.8f) })
                        {
                            float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                            if (d < r - 0.9f) return blue; if (d < r) return ink;
                        }
                        return Color.clear;
                    case MixSign.Colour: return x >= 1 && x <= 10 && y >= 1 && y <= 10 ? (Color)rainbow[(x - 1) / 3 % 4] : Color.clear;
                    case MixSign.Solid:
                        if (y <= 1 && x >= 1 && x <= 10) return ink;
                        return y >= 2 && y <= 4 && (x + y) % 2 == 0 && x >= 2 && x <= 9 ? (Color)new Color32(110, 170, 230, 255) : Color.clear;
                    case MixSign.Dissolves:
                        if (x >= 4 && x <= 8 && y >= 6 && y <= 10) return x == 4 || x == 8 || y == 6 || y == 10 ? ink : white;
                        return y >= 1 && y <= 3 && x % 3 == 1 ? (Color)blue : Color.clear;
                    default: // nothing: a calm dash
                        return y >= 5 && y <= 6 && x >= 2 && x <= 9 ? ink : Color.clear;
                }
            });
            return signs[sign] = sprite;
        }
    }
}
