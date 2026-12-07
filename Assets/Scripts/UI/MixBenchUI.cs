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
        public const int Pay = 5, PayGuess = 3;
        /// <summary>The opening mix. Until it is found the bench only takes these two jars.</summary>
        public static readonly string[] FirstPair = { "vinegar", "soda" };
        public static bool Teaching => !Opening.Enabled && !LabProgress.Owns(Mixing.Key(FirstPair[0], FirstPair[1]));
        /// <summary>When set (the opening's hero demo), the tray holds only these jars.</summary>
        public static string[] Allowed;
        public static bool LastGuessRight { get; private set; }
        /// <summary>Orders are an optional coin source from the first rank on (03 §6).</summary>
        private static bool OrdersOpen => !Opening.Enabled || LabProgress.ReputationLevel >= 1;
        public void Close() { if (window != null) window.Close(); }

        /// <summary>
        /// Redesign income (03 §7.1): a first discovery 10 (+2 for a right guess), the opening foam 25, a first
        /// "nothing happens" 2, any repeat 1. <paramref name="note"/> says "you already know this", never an error.
        /// </summary>
        public static int OpeningPay(MixResult result, bool fresh, bool right, string a, string b, out string note)
        {
            note = "";
            var data = GameSaveManager.Instance.Data;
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

        private LabWindow window;
        private Transform shelf, guesses, ordersRow;
        private RectTransform stage, shelfView;
        private TMP_Text headline, detail, pairText;
        private Button mixButton, book;
        private NextGlow next;
        private Image beakerLiquid;
        private readonly List<string> picked = new List<string>();
        private readonly Dictionary<string, RectTransform> spots = new Dictionary<string, RectTransform>();
        private MixSign? guess;
        private Coroutine show;
        /// <summary>The redesign's full-screen bench (04 §3); null in the old flow's window.</summary>
        private BenchScene scene;
        private Button heatButton;
        /// <summary>The burner is lit: heat-only results can happen (02 beat 7).</summary>
        public bool Heat { get; private set; }
        private string last = "";

        public bool IsOpen => window != null;
        /// <summary>The redesign's full-screen bench is the scene itself, not an overlay (04 §2).</summary>
        public bool FullScreen => scene != null;
        /// <summary>Everything the last action said, headline and explanation together.</summary>
        public string Feedback => last;
        public IReadOnlyList<string> Picked => picked;
        public MixSign? Guessed => guess;
        /// <summary>Where a jar ("vinegar"…), the guess tiles ("guess") or the mix button ("mix") is, for the tutorial pointer.</summary>
        public RectTransform Spot(string key) => window != null && spots.TryGetValue(key, out var rect) && rect != null ? rect : null;

        public void Open()
        {
            if (window != null) { LabUI.BringToFront(window); return; }
            picked.Clear(); guess = null; last = "";
            if (Opening.Enabled) { OpenScene(); return; }
            scene = null;
            window = LabUI.Window("შერევის მაგიდა", 1260, 712);
            window.Closed = () => { window = null; show = null; spots.Clear(); };
            next = NextGlow.On(window);

            // Top strip: today's orders and the book, whose fill is the bench's goal.
            var top = LabUI.Row(window.Body, "ზედა ზოლი", 10); LabUI.Size(top.gameObject, 58);
            var orderBox = LabUI.Row(top.transform, "შეკვეთები", 8); LabUI.Size(orderBox.gameObject, 62, -1, 1); ordersRow = orderBox.transform;
            book = LabUI.Button(top.transform, "", Book, 62); book.GetComponent<Image>().color = new Color32(120, 86, 160, 255);
            LabUI.Size(book.gameObject, 62, 240, 0);

            // Middle: jars | beaker | guesses and the mix button.
            var middle = LabUI.Row(window.Body, "მაგიდა", 14); LabUI.FlexibleHeight(middle.gameObject);
            middle.childForceExpandHeight = true;
            // The shelf scrolls: jars the bench makes are added at the end.
            var view = LabUI.Scroll(middle.transform);
            shelfView = (RectTransform)view.parent.parent; LabUI.Size(shelfView.gameObject, 418, 464, 0);
            var jars = LabUI.Object(view, "თარო", typeof(GridLayoutGroup));
            var grid = jars.GetComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(108, 100); grid.spacing = new Vector2(6, 6);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount = 4;
            shelf = jars.transform;

            var panel = LabUI.Panel(middle.transform, "ჭიქა", LabUI.Navy); LabUI.Size(panel.gameObject, 418, 290, 0); stage = panel.rectTransform;
            pairText = LabUI.Text(panel.transform, "", 24, LabUI.Gold); pairText.alignment = TextAlignmentOptions.Center; pairText.fontStyle = FontStyles.Bold;
            pairText.enableAutoSizing = true; pairText.fontSizeMin = UiTokens.Minimum; pairText.fontSizeMax = 24;
            Place(pairText.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -28), new Vector2(270, 44));

            var right = LabUI.Column(middle.transform, "ვარაუდი", 8); LabUI.Size(right.gameObject, -1, -1, 1);
            var ask = LabUI.Text(right.transform, "რა მოხდება?", 20, LabUI.Ink); ask.fontStyle = FontStyles.Bold; LabUI.Size(ask.gameObject, 28);
            var tiles = LabUI.Object(right.transform, "ვარაუდები", typeof(GridLayoutGroup));
            var tileGrid = tiles.GetComponent<GridLayoutGroup>();
            tileGrid.cellSize = new Vector2(206, 88); tileGrid.spacing = new Vector2(8, 8);
            tileGrid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; tileGrid.constraintCount = 2;
            LabUI.Size(tiles, 280); guesses = tiles.transform; spots["guess"] = (RectTransform)tiles.transform;
            mixButton = LabUI.Button(right.transform, "შერევა!", Mix, 96); mixButton.GetComponent<Image>().color = new Color32(224, 160, 60, 255);
            LabUI.Size(mixButton.gameObject, 96); spots["mix"] = (RectTransform)mixButton.transform;

            // Bottom: one big line for what happened, one small line for why.
            var result = LabUI.Card(window.Body, "შედეგი", LabUI.Soft, 8); LabUI.Size(result.gameObject, 84);
            result.GetComponent<VerticalLayoutGroup>().spacing = 2;
            headline = LabUI.Text(result.transform, "შეეხე ორ ქილას, გამოიცანი და შეურიე!", 22, LabUI.Green); headline.fontStyle = FontStyles.Bold;
            headline.enableAutoSizing = true; headline.fontSizeMin = UiTokens.Minimum; headline.fontSizeMax = 25; LabUI.Size(headline.gameObject, 30);
            detail = LabUI.Text(result.transform, "", 15, LabUI.Ink);
            detail.enableAutoSizing = true; detail.fontSizeMin = UiTokens.Minimum; detail.fontSizeMax = UiTokens.Minimum; LabUI.Size(detail.gameObject, 38);
            Refresh();
            Beaker(null, null);
        }

        private void OpenScene()
        {
            scene = BenchScene.Open("შერევის მაგიდა", () => CollectionScreen.Open("reactions"));
            window = scene.Window;
            window.Closed = () => { StopAllCoroutines(); window = null; show = null; scene = null; heatButton = null; chip = null; spots.Clear(); };
            next = NextGlow.On(window);
            next.Nudge = () => Say(picked.Count < 2 ? Allowed != null ? "შეეხე ბოთლს" : "შეეხე ქილას" : "რას ფიქრობ, რა მოხდება?", picked.Count < 2 ? "ან გადაიტანე კოლბაში." : "აირჩიე ერთი — ნებისმიერი ვარაუდი კარგია.");
            ordersRow = null; // orders live on the noticeboard in the redesign; a mix still fills them
            book = scene.Book;
            shelf = scene.Tray; shelfView = scene.TrayView;
            guesses = scene.Guesses; spots["guess"] = scene.Guesses;
            // The drawing has its own box, so clearing it never takes the stage's labels with it.
            var box = LabUI.Panel(scene.Stage, "სცენა", Color.clear); box.sprite = null;
            stage = box.rectTransform;
            Place(stage, new Vector2(0.5f, 0.5f), Vector2.zero, MixBox);
            chip = scene.Chip("ფორმულა ამარტივებს: ხსნარში იონებია", "მარილები წყალში იონებად იშლება — დამუხტულ ნაწილაკებად. ფორმულა მათ ერთად წერს, რომ წაკითხვა ადვილი იყოს.");
            chip.gameObject.SetActive(false);
            headline = scene.Headline; detail = scene.Detail;
            if (GameSaveManager.Instance.Data.tools.Contains("burner"))
                heatButton = scene.Tool("გაცხელება", () => { Heat = !Heat; AudioManager.Instance?.Click(); Refresh(); Beaker(null, null); }, Heat);
            // Folded kits (04 §1): balance it, the balloon valve and speed, as modes from chapter 4.
            if (GameSaveManager.Instance.Data.chapter >= KitBenchUI.FoldChapter)
                foreach (var mode in new[] { LabKits.Balance, LabKits.Valve, LabKits.Speed })
                { var m = mode; scene.Tool(m.Title, () => { window.Close(); LabGame.Instance.Lessons.Tables.Open(m); }, false); }
            pairText = LabUI.Text(scene.Stage, "", UiTokens.Title, LabUI.Gold); pairText.alignment = TextAlignmentOptions.Center; pairText.fontStyle = FontStyles.Bold;
            pairText.enableAutoSizing = true; pairText.fontSizeMin = UiTokens.Minimum; pairText.fontSizeMax = UiTokens.Title;
            Place(pairText.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(520, 44)); // clear of the model chip
            // No mix button: the guess is the last tap, then the reaction plays (04 §3).
            mixButton = LabUI.Button(window.Body, "", Mix, 1); mixButton.gameObject.SetActive(false);
            Say("ჩაასხი ორი ქილა კოლბაში — მერე გამოიცანი, რა მოხდება!", Heat ? "სანთურა ანთია." : "");
            Refresh();
            Beaker(null, null);
        }

        private static readonly Vector2 MixBox = new Vector2(420, 380);
        private Button chip;

        private void Update()
        {
            if (scene == null || stage == null) return;
            // The flask steps up above the guess row and grows back for the reaction.
            bool asking = picked.Count == 2 && show == null;
            if (scene.GuessesShown != asking) scene.ShowGuesses(asking);
            if (HintJar != null && picked.Count == 0 && show == null && Time.unscaledTime > nextWiggle)
            {
                nextWiggle = Time.unscaledTime + 2.5f;
                Juice.Bounce(Spot(HintJar));
            }
            float room = scene.Stage.rect.height - (asking ? UiTokens.Primary + 12 : 0);
            stage.localScale = Vector3.one * (room / MixBox.y);
            stage.anchoredPosition = new Vector2(Time.unscaledTime < shakeUntil ? Random.Range(-7f, 7f) : 0, (asking ? (UiTokens.Primary + 12) / 2 : 0) + (Time.unscaledTime < shakeUntil ? Random.Range(-5f, 5f) : 0));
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

        /// <summary>The demo's soap and colour: the teacher adds them to the peroxide (02 beat 2).</summary>
        private IEnumerator Soap()
        {
            yield return new WaitForSecondsRealtime(0.6f);
            if (window == null || beakerLiquid == null || picked.Count != 1) yield break;
            Say("მასწავლებელმა საპონი და ფერი ჩაამატა.", "ახლა — საფუარი!");
            beakerLiquid.color = new Color32(244, 150, 190, 255);
            Juice.Bounce(beakerLiquid.transform);
        }

        public void Pick(string id)
        {
            if (window == null || Mixing.Get(id) == null || !Mixing.Known(Mixing.Get(id))) return;
            if (picked.Remove(id)) { Refresh(); Preview(); return; }
            if (Teaching && !FirstPair.Contains(id)) { Say("ჯერ ძმარი და სოდა!", "პირველ ცდას მასწავლებელი გვთავაზობს — დანარჩენს მერე სცდი."); return; }
            if (Allowed != null && !Allowed.Contains(id)) return;
            if (Allowed != null && id == "yeast" && !picked.Contains("peroxide")) { Say("ჯერ ზეჟანგი!", "საფუარს მის მერე ჩავყრით."); return; }
            if (Mixing.Stock(id) == 0 && !Buy(id)) return;
            if (picked.Count == 2) picked.RemoveAt(1);
            picked.Add(id);
            if (HintJar == id) HintJar = null;
            AudioManager.Instance?.Click();
            Refresh();
            Juice.Bounce(spots[id]);
            Juice.Fly(spots[id], stage, Mixing.Get(id).Color, Preview, picked.Count == 1 ? 1 : 1.25f);
            if (Allowed != null && id == "peroxide" && scene != null) StartCoroutine(Soap());
        }

        /// <summary>An empty jar buys one more from the storage shop on tap; greenhouse plants are picked there.</summary>
        private bool Buy(string id)
        {
            var material = LabProgress.Material(id);
            var data = GameSaveManager.Instance.Data;
            string name = Mixing.Get(id).Name;
            if (Mixing.Get(id).Product) { var again = Mixing.Recipe(id); Say(name + " გამოგელია.", "ისევ გააკეთე: " + Mixing.Get(again.A).Name + " + " + Mixing.Get(again.B).Name + "."); return false; }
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
            guess = sign; AudioManager.Instance?.Click();
            if (scene != null && picked.Count == 2) { Mix(); return; }
            Refresh();
            // The old tiles are still children until the end of the frame, so count from the end.
            int tile = guesses.childCount - Mixing.SignNames.Length + (int)sign;
            if (tile >= 0 && tile < guesses.childCount) Juice.Bounce(guesses.GetChild(tile));
        }

        /// <summary>The beaker shows what is in it before mixing: one jar's colour, or the two blended.</summary>
        private void Preview()
        {
            if (window == null) return;
            Beaker(null, null);
            if (picked.Count == 0 || beakerLiquid == null) return;
            var a = Mixing.Get(picked[0]).Color;
            beakerLiquid.color = picked.Count == 1 ? a : Color.Lerp(a, Mixing.Get(picked[1]).Color, 0.5f);
            Juice.Bounce(beakerLiquid.transform);
        }

        public void Mix()
        {
            if (window == null) return;
            if (picked.Count < 2) { Say("შეეხე ორ ქილას.", "ორი ნივთიერება გვჭირდება."); return; }
            if (guess == null) { Say("ჯერ გამოიცანი, რა მოხდება!", "აირჩიე ერთი მარჯვნივ — ვარაუდი მეცნიერების პირველი ნაბიჯია."); return; }
            if (picked.Any(p => Mixing.Stock(p) == 0)) { Say("ინგრედიენტი გამოგელია.", "შეეხე ქილას, რომ იყიდო."); return; }
            foreach (string p in picked) if (!Mixing.Free(p)) LabProgress.Take(p, 1);
            var a = Mixing.Get(picked[0]); var b = Mixing.Get(picked[1]);
            var result = Mixing.Find(a.ID, b.ID, scene != null && Heat);
            var sign = result?.Sign ?? MixSign.Nothing;
            var made = result?.Makes != null ? Mixing.Get(result.Makes) : null;
            bool newJar = made != null && made.Product && !Mixing.Known(made); // before the result is collected
            bool right = guess == sign, fresh = result != null && LabProgress.Collect(result.ID);
            LabProgress.CountStat("mix");
            LastGuessRight = right;
            int paid = 0;
            string known = "";
            if (Opening.Enabled)
            {
                paid = OpeningPay(result, fresh, right, a.ID, b.ID, out known);
                GameSaveManager.Instance.Data.chemCoins += paid;
                LabGame.Instance?.HUD?.Coins(paid);
            }
            else if (fresh)
            {
                paid = Pay + (right ? PayGuess : 0);
                GameSaveManager.Instance.Data.chemCoins += paid;
                LabProgress.AddReputation(1);
                GameSaveManager.Instance.Touch();
            }
            // What the mix made goes on the shelf as a jar you can mix again.
            if (made != null) LabProgress.Give(made.ID, 1);
            var order = OrdersOpen ? Orders.Deliver(sign) : null;
            GameSaveManager.Instance.Commit();
            Missions.Refresh(); // a mix can finish a story step (the first mission is a mix)

            // What happened, big; whether the guess was right and why, small.
            string head = Mixing.SignName(sign) + "!" + (right ? "  სწორად გამოიცანი!" : "");
            string why = (right ? "" : "შენ ფიქრობდი: „" + Mixing.SignName(guess) + "“, სინამდვილეში — „" + Mixing.SignName(sign) + "“. ")
                + (result != null ? result.Why : Mixing.NoReaction(a, b))
                + (Opening.Enabled ? known + (paid > 0 ? "  +" + paid + " ქიმქოინი" : "") : result != null && !fresh ? " (ეს წყვილი უკვე გამოცდილი გაქვს.)" : "")
                + (made != null ? "  თაროზე: +1 " + made.Name + (newJar ? " — ახალი ქილა!" : "") : "")
                + (fresh && Mixing.UnlockedAt(Mixing.Discovered).Length > 0 ? "  ახალი ქილები თაროზე: " + string.Join(", ", Mixing.UnlockedAt(Mixing.Discovered).Select(r => r.Name)) + "!" : "")
                + (order != null ? "  " + order.Name + ": შეკვეთა შესრულდა! +" + Orders.Pay + " ქიმქოინი" : "");
            Say(head, why, right ? LabUI.Green : LabUI.Ink);
            if (fresh || order != null) AmbientAudio.Instance?.Sparkle(); else if (right) AudioManager.Instance?.Correct();
            guess = null;
            Refresh();
            Beaker(a, b, result);
            Juice.Bounce(stage);
            UIFx.Burst(stage, Vector2.zero, result?.Color ?? a.Color, 16);
            if (fresh) StartCoroutine(Discovered(result, paid, newJar ? made : Mixing.UnlockedAt(Mixing.Discovered).FirstOrDefault()));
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
            if (ordersRow != null) Ui.Clear(ordersRow);
            if (ordersRow != null && OrdersOpen) foreach (var o in Orders.Today)
            {
                bool done = Orders.Done(o);
                var card = LabUI.Panel(ordersRow, o.Name, done ? new Color32(176, 222, 190, 255) : LabUI.Paper);
                LabUI.Size(card.gameObject, 62, -1, 1);
                var icon = LabUI.Object(card.transform, "ნიშანი", typeof(Image)).GetComponent<Image>();
                icon.sprite = done ? LabIcons.Get(LabIcon.Check) : SignSprite(o.Wants); icon.preserveAspect = true; icon.raycastTarget = false;
                Place(icon.rectTransform, new Vector2(0, 0.5f), new Vector2(28, 0), new Vector2(34, 34));
                var text = LabUI.Text(card.transform, "<b>" + o.Name + "</b>" + (done ? "" : " უკვეთავს:") + "\n<size=18>" + (done ? "შესრულდა!" : Mixing.SignName(o.Wants)) + "</size>", 16, LabUI.Ink);
                text.enableAutoSizing = true; text.fontSizeMin = UiTokens.Minimum; text.fontSizeMax = UiTokens.Minimum;
                LabUI.Fill(text.rectTransform, 6); text.rectTransform.offsetMin = new Vector2(52, 6);
            }
            int found = Mixing.Results.Count(r => LabProgress.Owns(r.ID));
            NextGlow.Progress(book, "წიგნი " + found + "/" + Mixing.Results.Length, found, Mixing.Results.Length);
            // The beaker's two slots: "? + ?" fills in as jars are picked.
            pairText.text = (picked.Count > 0 ? Mixing.Get(picked[0]).Name : "?") + "  +  " + (picked.Count > 1 ? Mixing.Get(picked[1]).Name : "?");
            // The big button and the gold ring both say what comes next: jars, then a guess, then mix.
            bool ready = picked.Count == 2 && guess != null;
            mixButton.interactable = ready;
            mixButton.GetComponentInChildren<TMP_Text>().text = picked.Count < 2 ? "აირჩიე 2 ქილა" : guess == null ? "რა მოხდება? გამოიცანი" : "შეურიე!";
            string jar = picked.Count < 2 ? Allowed?.FirstOrDefault(id => !picked.Contains(id)) ?? HintJar : null;
            next.Drop = picked.Count < 2 ? stage : null;
            next.Target = jar != null && Spot(jar) != null ? Spot(jar) : picked.Count < 2 ? shelfView : guess == null ? (RectTransform)guesses : (RectTransform)mixButton.transform;
            if (scene != null)
            {
                scene.ShowGuesses(picked.Count == 2 && show == null);
                if (picked.Count == 2) next.Target = (RectTransform)guesses;
                if (heatButton != null) heatButton.GetComponent<Image>().color = Heat ? UiTokens.Sage : UiTokens.Paper; // "on" is a state (Sage), not the screen's action
                if (Heat) pairText.text = "გაცხელებული: " + pairText.text;
            }
        }

        /// <summary>One jar on the shelf: its colour in a glass, the name and how many are left (or the price).</summary>
        private void Jar(Reagent r)
        {
            string id = r.ID;
            bool selected = picked.Contains(id), locked = Teaching && !FirstPair.Contains(id);
            var tile = LabUI.Button(shelf, "", () => Pick(id), 100);
            if (scene != null)
            {
                LabUI.Size(tile.gameObject, 112, 150, 0); // thumb-sized jars in the sideways tray
                BenchDrag.On(tile.gameObject, Glassware.Get(Glassware.ShapeFor(id), r.Color, 0.5f), Color.white, scene.Stage, e => { if (!picked.Contains(id)) Pick(id); });
            }
            tile.GetComponent<Image>().color = selected ? LabUI.Mint : locked ? new Color32(205, 205, 196, 255) : LabUI.Paper;
            spots[id] = (RectTransform)tile.transform;
            // Pastel pixel glassware: each jar keeps its own shape (flask, round flask or tube).
            var glass = LabUI.Object(tile.transform, "მინა", typeof(Image)).GetComponent<Image>();
            glass.sprite = Glassware.Get(Glassware.ShapeFor(id), r.Color, Mixing.Stock(id) > 0 ? 0.5f : 0.08f); glass.raycastTarget = false;
            glass.preserveAspect = true;
            Place(glass.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(40, 50));
            var label = tile.GetComponentInChildren<TMP_Text>();
            label.text = r.Name; label.color = LabUI.Ink; label.fontStyle = FontStyles.Bold;
            label.fontSizeMin = scene != null ? UiTokens.Minimum : 11; label.fontSizeMax = scene != null ? UiTokens.Label : 15; label.alignment = TextAlignmentOptions.Bottom;
            label.rectTransform.offsetMin = new Vector2(4, 11); label.rectTransform.offsetMax = new Vector2(-4, -54);
            int stock = Mixing.Stock(id);
            var material = LabProgress.Material(id);
            string badgeText = Mixing.Free(id) ? "∞" : stock > 0 ? "×" + stock : r.Product ? "×0" : material != null && material.Price > 0 ? material.Price.ToString() : "სათბ.";
            var badge = LabUI.Panel(tile.transform, "რაოდენობა", stock > 0 ? LabUI.Navy : new Color32(150, 156, 140, 255));
            Place(badge.rectTransform, Vector2.one, new Vector2(-22, -16), new Vector2(42, 26));
            var count = LabUI.Text(badge.transform, badgeText, 12, Color.white); count.alignment = TextAlignmentOptions.Center; count.fontStyle = FontStyles.Bold;
            count.enableAutoSizing = true; count.fontSizeMin = scene != null ? UiTokens.Minimum : 10; count.fontSizeMax = scene != null ? UiTokens.Minimum : 15;
            if (scene != null) Place(badge.rectTransform, Vector2.one, new Vector2(-28, -18), new Vector2(54, 30));
            LabUI.Fill(count.rectTransform, 2);
        }

        private void GuessTile(MixSign sign)
        {
            var tile = LabUI.Button(guesses, "", () => Guess(sign), scene != null ? UiTokens.Primary : 88);
            tile.GetComponent<Image>().color = guess == sign ? LabUI.Green : LabUI.Paper;
            var icon = LabUI.Object(tile.transform, "ნიშანი", typeof(Image)).GetComponent<Image>();
            icon.sprite = SignSprite(sign); icon.preserveAspect = true; icon.raycastTarget = false;
            Place(icon.rectTransform, new Vector2(0, 0.5f), new Vector2(36, 4), new Vector2(46, 46));
            var label = tile.GetComponentInChildren<TMP_Text>();
            label.text = Mixing.SignNames[(int)sign]; label.color = guess == sign ? Color.white : LabUI.Ink;
            label.alignment = TextAlignmentOptions.Left; label.fontSizeMin = scene != null ? UiTokens.Minimum : 13; label.fontSizeMax = scene != null ? UiTokens.Label : 19;
            label.rectTransform.offsetMin = new Vector2(68, 12);
        }

        private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = anchor; rect.anchoredPosition = position; rect.sizeDelta = size;
        }

        // ------------------------------------------------------------ the book and the "NEW!" card

        /// <summary>The discovery book: found results in full, the rest as "ingredient + ???" hints.</summary>
        public void Book()
        {
            var book = LabUI.Window("აღმოჩენების წიგნი", 900, 620);
            Ui.Line(book.Body, "აღმოჩენილია " + Mixing.Results.Count(r => LabProgress.Owns(r.ID)) + " / " + Mixing.Results.Length + ". ერთი ინგრედიენტი უკვე იცი — მეორე შენ იპოვე!", 17, LabUI.Muted, 28);
            var scroll = LabUI.Scroll(book.Body);
            foreach (var r in Mixing.Results)
            {
                bool owned = LabProgress.Owns(r.ID);
                var card = LabUI.Card(scroll, r.ID, owned ? LabUI.Paper : new Color(0.86f, 0.86f, 0.82f), 10);
                var row = LabUI.Row(card.transform, "ჩანაწერი", 12); LabUI.Size(row.gameObject, 52);
                var icon = LabUI.Panel(row.transform, "ფერი", owned ? r.Color : new Color(0.7f, 0.7f, 0.7f)); LabUI.Size(icon.gameObject, 48, 48, 0);
                var text = LabUI.Text(row.transform, owned ? "<b>" + r.Title + "</b>  •  " + Mixing.SignName(r.Sign) + "\n<size=18>" + r.Why + "</size>"
                    : "<b>" + Mixing.Get(r.A).Name + " + ???</b>\n<size=18>ჯერ არ გიცდია. რას შეურევდი?</size>", 17, owned ? LabUI.Ink : LabUI.Muted);
                text.enableAutoSizing = true; text.fontSizeMin = UiTokens.Minimum; text.fontSizeMax = UiTokens.Minimum;
                LabUI.Size(text.gameObject, 52, -1, 1);
                // Found reactions with an equation can be watched again.
                if (owned && r.Equation.Contains("→"))
                {
                    var result = r;
                    var replay = LabUI.Secondary(row.transform, "▶", () => StartCoroutine(ChemFx.Reaction(book.Card, result.Equation)), 52);
                    LabUI.Size(replay.gameObject, 52, 56, 0);
                }
            }
        }

        /// <summary>A first discovery: watch the atoms regroup, then the gold card.</summary>
        private IEnumerator Discovered(MixResult result, int paid, Reagent jar)
        {
            // On the full-screen bench the strip fills the stage (up to 2×) and never covers the tray.
            if (window != null)
            {
                // See the reaction itself first, then its molecules.
                if (scene != null) { for (float t = 0; t < ShowSeconds && window != null; t += Time.unscaledDeltaTime) yield return null; if (window == null) yield break; }
                yield return scene != null ? ChemFx.Reaction(scene.Stage, result.Equation, scene.StripScale) : ChemFx.Reaction(window.Card, result.Equation);
            }
            if (window == null) yield break;
            if (scene == null) { yield return NewCard(result, paid, jar); yield break; }
            // The full-screen bench: the strip played above the stage; now the shared discovery card (05 §5.5).
            // The opening's foam has its own card from the teacher's script.
            if (result.ID == Opening.Foam && Opening.Beat <= Opening.Beats.Demo) yield break;
            bool seen = false;
            CompletionCard.Discovery(result.Title, ChemFx.Pretty(result.Equation), result.Why + (jar != null ? "\nახალი ქილა თაროზე: " + jar.Name + "!" : ""),
                paid, () => seen = true, result.Color);
            yield return new WaitUntil(() => seen || window == null);
        }

        /// <summary>A gold card pops over the bench for every first discovery, then fades away.</summary>
        private IEnumerator NewCard(MixResult result, int paid, Reagent jar)
        {
            // Show the new jar at the end of the shelf once the layout has it.
            if (jar != null) { yield return null; if (window == null) yield break; if (shelfView != null) shelfView.GetComponent<ScrollRect>().verticalNormalizedPosition = 0; }
            var card = LabUI.Panel(window.Card, "ახალი აღმოჩენა", LabUI.Gold);
            card.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 30), new Vector2(460, 210));
            var swatch = LabUI.Panel(card.transform, "ფერი", result.Color);
            Place(swatch.rectTransform, new Vector2(0, 0.5f), new Vector2(70, 0), new Vector2(92, 92));
            string reward = jar != null ? "<b>ახალი ქილა თაროზე: " + jar.Name + "!</b>" : "+" + paid + " ქიმქოინი";
            var text = scene != null
                ? LabUI.Text(card.transform, "<size=32><b>ახალი აღმოჩენა!</b></size>\n<b>" + result.Title + "</b>\n" + Mixing.SignName(result.Sign) + "\n" + reward, UiTokens.Body, LabUI.Ink)
                : LabUI.Text(card.transform, "<size=30><b>ახალი აღმოჩენა!</b></size>\n<b>" + result.Title + "</b>\n" + Mixing.SignName(result.Sign) + "\n<size=18>" + reward + "</size>", 21, LabUI.Ink);
            text.enableAutoSizing = true; text.fontSizeMin = scene != null ? UiTokens.Minimum : 12; text.fontSizeMax = scene != null ? UiTokens.Body : 21;
            if (scene != null) Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 30), new Vector2(620, 260));
            LabUI.Fill(text.rectTransform, 14); text.rectTransform.offsetMin = new Vector2(132, 14);
            yield return Juice.Popup(window.Card, card.rectTransform);
        }

        // ------------------------------------------------------------ the beaker

        private void Beaker(Reagent a, Reagent b, MixResult result = null)
        {
            if (show != null) StopCoroutine(show);
            show = null;
            if (chip != null) chip.gameObject.SetActive(result != null && result.Ionic);
            foreach (Transform child in stage) if (child != pairText.transform) { child.gameObject.SetActive(false); Destroy(child.gameObject); }
            Shape("შუქი", new Vector2(0, -40), new Vector2(210, 270), new Color(1, 1, 1, 0.12f));
            var start = a == null ? new Color(0.6f, 0.75f, 0.85f, 0.5f) : Color.Lerp(a.Color, b.Color, 0.5f);
            var liquid = Shape("სითხე", new Vector2(0, -100), new Vector2(194, 140), start);
            beakerLiquid = liquid;
            if (a == null) return;
            var label = LabUI.Text(stage, "", 20, Color.white);
            label.alignment = TextAlignmentOptions.Center; label.fontStyle = FontStyles.Bold;
            Place(label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 110), new Vector2(280, 40));
            show = StartCoroutine(Animate(liquid, label, start, result));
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
                    bits.Add((Shape("ნაწილაკი", from, Vector2.one * size, color, true), from, Random.Range(0f, 1.2f)));
                }
            if (scene != null) StartCoroutine(Signature(sign, end, result));
            for (float t = 0; t < ShowSeconds; t += Time.unscaledDeltaTime)
            {
                if (liquid == null) yield break;
                liquid.color = Color.Lerp(start, end, Mathf.Clamp01(t / 1.4f));
                if (sign == MixSign.Heat) liquid.color = Color.Lerp(liquid.color, LabUI.Coral, 0.35f * Mathf.Abs(Mathf.Sin(t * 4)));
                // The beaker jolts once when something happens; nothing happens quietly.
                if (sign != MixSign.Nothing && t < 0.35f) liquid.rectTransform.anchoredPosition = new Vector2(Mathf.Sin(t * 70) * 5 * (1 - t / 0.35f), -100);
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
                    else image.rectTransform.localScale = Vector3.one * (1 - s);
                    image.color = tint;
                }
                yield return null;
            }
            if (label != null) label.text = Mixing.SignName(sign);
            show = null;
        }

        private const float ShowSeconds = 2.4f;

        /// <summary>Each sign's big moment on the full-screen bench (04 §3): the foam snake, a balloon, a colour bloom, snow that settles, a thermometer.</summary>
        private IEnumerator Signature(MixSign sign, Color end, MixResult result)
        {
            bool foam = result != null && result.ID == Opening.Foam, balloon = sign == MixSign.Gas && !foam && GameSaveManager.Instance.Data.chapter >= KitBenchUI.FoldChapter;
            var pieces = new List<Image>();
            Image bloom = null, air = null, mercury = null;
            if (foam)
            {
                if (Shakes) shakeUntil = Time.unscaledTime + 0.8f;
                for (int i = 0; i < 26; i++) pieces.Add(Shape("ქაფი", new Vector2(0, -60), Vector2.one * 10, Color.Lerp(new Color32(250, 170, 205, 255), Color.white, i % 3 * 0.35f), true));
            }
            else if (balloon) { Shape("ყელი", new Vector2(0, 100), new Vector2(40, 34), new Color(1, 1, 1, 0.3f)); air = Shape("ბუშტი", new Vector2(0, 118), Vector2.one * 20, new Color32(240, 120, 120, 255), true); }
            else if (sign == MixSign.Colour) bloom = Shape("ფერი", new Vector2(0, -34), Vector2.one * 10, end, true);
            else if (sign == MixSign.Solid)
                for (int i = 0; i < 22; i++) pieces.Add(Shape("თოვლი", new Vector2(-86 + i * 37 % 172, -30), Vector2.one * (8 + i % 3 * 3), Color.Lerp(end, Color.white, 0.45f), true));
            else if (sign == MixSign.Heat)
            {
                Shape("თერმომეტრი", new Vector2(150, -20), new Vector2(26, 200), new Color(1, 1, 1, 0.85f));
                Shape("ბურთულა", new Vector2(150, -116), Vector2.one * 40, LabUI.Coral, true);
                mercury = Shape("სვეტი", new Vector2(150, -110), new Vector2(12, 10), LabUI.Coral);
                mercury.sprite = null;
            }
            for (float t = 0; t < ShowSeconds; t += Time.unscaledDeltaTime)
            {
                float k = Mathf.SmoothStep(0, 1, t / 1.8f);
                for (int i = 0; i < pieces.Count; i++)
                {
                    if (pieces[i] == null) yield break;
                    if (foam)
                    {
                        // A snake of foam climbs out of the neck, wags and topples over the rim.
                        float s = Mathf.Max(0, k * 1.15f - i * 0.02f), up = s * (40 + i * 9);
                        pieces[i].rectTransform.anchoredPosition = new Vector2(Mathf.Sin(t * 5 + i * 0.35f) * s * i * 2.2f, -60 + up);
                        pieces[i].rectTransform.sizeDelta = Vector2.one * (10 + 56 * Mathf.Clamp01(s * 1.4f));
                    }
                    else
                    {
                        float s = Mathf.Clamp01((t - i * 0.05f) / 1.1f);
                        pieces[i].rectTransform.anchoredPosition = new Vector2(-86 + i * 37 % 172 + Mathf.Sin(t * 4 + i) * 5 * (1 - s), Mathf.Lerp(-30, -160 + i % 4 * 6, s));
                    }
                }
                if (bloom != null) { bloom.rectTransform.sizeDelta = new Vector2(190, 136) * k; bloom.rectTransform.anchoredPosition = new Vector2(0, Mathf.Lerp(-34, -100, k)); bloom.color = new Color(end.r, end.g, end.b, 1 - k * 0.4f); }
                if (air != null) { float size = 20 + 60 * k; air.rectTransform.sizeDelta = new Vector2(size * 0.85f, size); air.rectTransform.anchoredPosition = new Vector2(Mathf.Sin(t * 3) * 3, 112 + size / 2); }
                if (mercury != null) { mercury.rectTransform.sizeDelta = new Vector2(12, 10 + 150 * k); mercury.rectTransform.anchoredPosition = new Vector2(150, -110 + (10 + 150 * k) / 2); }
                yield return null;
            }
            if (bloom != null) Destroy(bloom.gameObject);
        }

        private Image Shape(string name, Vector2 point, Vector2 size, Color color, bool round = false)
        {
            var image = LabUI.Panel(stage, name, color);
            if (round) image.sprite = Disc;
            Place(image.rectTransform, new Vector2(0.5f, 0.5f), point, size);
            image.raycastTarget = false;
            return image;
        }

        // ------------------------------------------------------------ pixel sprites

        private static Sprite disc, glass, fill;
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
