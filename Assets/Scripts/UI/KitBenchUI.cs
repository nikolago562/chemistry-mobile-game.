using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// A build-and-discover table in the mixing bench's style: big part tiles on the left (tap to
    /// add, the small − to take one back), a live stage in the middle, the recipe so far and one big
    /// action button on the right. New finds pop a "NEW!" card and fill the table's book; failures
    /// burst on the stage instead of scolding.
    /// </summary>
    public sealed partial class KitBenchUI : MonoBehaviour
    {
        /// <summary>First-find coins (03 §7.1): atom 8, molecule 12, flame or spectrum 10, crystal or solution 12; 6 elsewhere.</summary>
        public static int PayFor(Kit kit) => kit == Kits.Atoms ? 8 : kit == Kits.Molecules ? 12
            : kit == LabKits.Analysis || kit == LabKits.Spectro ? 10 : kit == Kits.Solutions || kit == LabKits.Thermo ? 12 : 6;
        private int Pay => ConnectedLab.Active ? 0 : PayFor(kit); // in the connected lab a model is knowledge, not income
        /// <summary>Told what was built; true when it answered someone's question.</summary>
        public System.Func<Kit, int[], bool> Made;
        private LabGame game;
        private Kit kit;
        private LabWindow window;
        private RectTransform stage;
        private Transform parts;
        private TMP_Text headline, detail, recipe;
        private Button build, book;
        private NextGlow next;
        private int[] counts;
        private Coroutine anim;
        private string last = "", project;
        private Coroutine loop;
        /// <summary>The last good result, so lab stages can show what happened (null until the next build).</summary>
        private KitResult shown;

        public bool IsOpen => window != null;
        private readonly Dictionary<int, RectTransform> tiles = new Dictionary<int, RectTransform>();
        /// <summary>Where part <paramref name="i"/> and the action button are, for the tutorial pointer.</summary>
        public RectTransform PartSpot(int i) => window != null && tiles.TryGetValue(i, out var t) && t != null ? t : null;
        public RectTransform BuildSpot => window != null && build != null ? (RectTransform)build.transform : null;
        public int Count(int i) => window != null && i >= 0 && i < counts.Length ? counts[i] : 0;
        public Kit Current => window != null ? kit : null;
        public string Feedback => last;
        public void Initialize(LabGame lab) => game = lab;

        /// <summary>Opens a table; <paramref name="projectID"/> is a research project waiting for a result here.</summary>
        public void Open(Kit table, string projectID = null)
        {
            if (table == null) return;
            if (window != null) window.Close();
            kit = table; counts = new int[kit.Parts.Length]; last = ""; shown = null; project = projectID;
            var research = projectID != null ? ResearchProjects.Get(projectID) : null;
            OpenScene(kit.Title + (research != null ? " • " + research.Title : ""));
        }

        /// <summary>Someone's question for the open table, with the parts it starts from.</summary>
        public void Ask(string question, string how, int[] start)
        {
            counts = (int[])start.Clone(); Refresh();
            headline.text = question; detail.text = how;
        }

        /// <summary>The full-screen bench (04 §2); null while closed.</summary>
        private BenchScene scene;
        // shortcut: an owned bench keeps its last setup until the game is closed; save it if players ask for more.
        private readonly Dictionary<Kit, int[]> setups = new Dictionary<Kit, int[]>();
        public bool FullScreen => scene != null;
        /// <summary>The stage drawings are laid out for 420×330; on the full-screen bench they sit in a box of that size, scaled to fit.</summary>
        private static readonly Vector2 StageBox = new Vector2(420, 330);

        /// <summary>Each hero bench's model chip and the one card behind it (04 §4–8).</summary>
        private static (string chip, string why) Chip(Kit k) =>
            k == Kits.Atoms ? ("ბორის მოდელი — რეალურად ელექტრონები ღრუბელს ჰგავს", "ელექტრონები წრეებზე არ დადიან: ისინი ბირთვის ირგვლივ „ღრუბელში“ არიან, სადაც მათი პოვნა ყველაზე სავარაუდოა. წრეები ამარტივებს, რომ დათვლა ადვილი იყოს.")
            : k == Kits.Molecules ? ("ბურთულა-ღეროს მოდელი — ატომები სინამდვილეში ერთმანეთს ფარავს", "ნამდვილ მოლეკულაში ატომები ერთმანეთს ეხება და ნაწილობრივ ფარავს. ღეროები მხოლოდ იმას გვაჩვენებს, რომელი ატომი რომელს უკავშირდება.")
            : k == Kits.Potions ? ("pH-ის მნიშვნელობები მიახლოებითია", "ნამდვილი pH იმაზეც არის დამოკიდებული, რამდენად გაზავებულია ხსნარი. აქ რიცხვები მიახლოებითია — მთავარია, მჟავაა, ნეიტრალური თუ ფუძე.")
            : k == Kits.Solutions ? ("დრო დაჩქარებულია — ნამდვილ კრისტალს დღეები სჭირდება", "ნამდვილი კრისტალი ნელა იზრდება — საათები ან დღეები. აქ დრო დაჩქარებულია, რომ შედეგი მაშინვე ნახო.")
            : k == LabKits.Analysis ? ("ფერები გამარტივებულია", "ნამდვილი ალის ფერი ცოტათი იცვლება სანთურისა და მარილის მიხედვით. აქ თითო ლითონს თითო ფერი აქვს.")
            : (null, null);

        /// <summary>Folded kits (04 §1): from chapter 4 they open as modes from their hero bench's top bar.</summary>
        private static Kit[] Folds(Kit k) =>
            k == Kits.Potions ? new[] { LabKits.Paper }
            : k == Kits.Solutions ? new[] { LabKits.Thermo, LabKits.Membrane }
            : k == LabKits.Analysis ? new[] { LabKits.Spectro }
            : new Kit[0];
        public const int FoldChapter = 4;

        private void OpenScene(string title)
        {
            var (chip, why) = Chip(kit);
            string finds = CollectionScreen.TabOf(kit);
            scene = BenchScene.Open(title, finds != null && !ConnectedLab.Active ? () => CollectionScreen.Open(finds) : (System.Action)Book, chip, why);
            if (GameSaveManager.Instance.Data.chapter >= FoldChapter)
                foreach (var mode in Folds(kit).Where(f => f != LabKits.Spectro || Benches.Open("spectroscope"))) { var m = mode; scene.Tool(m.Title, () => Open(m), false); }
            // A folded kit leads back to its bench.
            var hero = HeroOf(kit);
            if (hero != null) scene.Tool(hero.Title, () => Open(hero), false);
            else if (FromMixing(kit)) scene.Tool("შერევის მაგიდა", () => { window.Close(); game.Bench.Open(); }, false);
            window = scene.Window;
            string bench = Benches.Of(kit);
            bool own = bench != null && Benches.Owned(bench);
            if (own) scene.Stage.GetComponent<Image>().color = Benches.StageTint(bench);
            window.Closed = () => { if (own) setups[kit] = (int[])counts.Clone(); StopAllCoroutines(); window = null; anim = null; loop = null; scene = null; };
            next = NextGlow.On(window);
            book = scene.Book;
            parts = scene.Tray;
            var box = LabUI.Panel(scene.Stage, "სცენა", Color.clear); box.sprite = null;
            Place(box.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(kit == Kits.Potions ? -90 : 0, 0), Box); // the rack stays clear of the model chip
            box.gameObject.AddComponent<RectMask2D>();
            stage = box.rectTransform;
            recipe = LabUI.Text(scene.Stage, "", UiTokens.Title, LabUI.Gold);
            recipe.fontStyle = FontStyles.Bold; recipe.alignment = TextAlignmentOptions.TopLeft;
            recipe.enableAutoSizing = true; recipe.fontSizeMin = UiTokens.Minimum; recipe.fontSizeMax = UiTokens.Title;
            Place(recipe.rectTransform, new Vector2(0, 1), new Vector2(170, -70), new Vector2(300, 120));
            scene.Tool("გასუფთავება", Clear, false);
            // The one Primary, in the stage's lower corner under the right thumb.
            build = LabUI.Button(scene.Stage, kit.Action, Act, UiTokens.Primary);
            build.GetComponent<Image>().color = UiTokens.Accent;
            BenchScene.Ink(build, UiTokens.Minimum, UiTokens.Body);
            var corner = (RectTransform)build.transform;
            corner.anchorMin = corner.anchorMax = corner.pivot = new Vector2(1, 0);
            corner.anchoredPosition = new Vector2(-12, 10); corner.sizeDelta = new Vector2(240, UiTokens.Primary);
            headline = scene.Headline; detail = scene.Detail;
            headline.text = kit.Ask + ": ჩააგდე ნაწილები სცენაზე, მერე — „" + kit.Action + "“"; detail.text = kit.Hint;
            HeroOpen();
            Refresh();
        }

        private void Update()
        {
            if (scene == null || stage == null) return;
            stage.localScale = Vector3.one * Mathf.Min(1.3f, scene.Stage.rect.height / Box.y);
        }

        public void Add(int part, int delta)
        {
            if (window == null || part < 0 || part >= counts.Length) return;
            int before = counts[part];
            // The wire loop holds one salt at a time.
            if (kit == LabKits.Analysis && delta > 0 && part < 6) for (int i = 0; i < 6; i++) if (i != part) counts[i] = 0;
            counts[part] = Mathf.Clamp(counts[part] + delta, 0, kit.Parts[part].Max);
            shown = null;
            AudioManager.Instance?.Click();
            Refresh();
            if (counts[part] <= before) return;
            if (kit == Kits.Solutions && part >= 1 && part <= 3) StartCoroutine(Grains(kit.Parts[part].Color));
            Juice.Bounce(PartSpot(part));
            Juice.Fly(PartSpot(part), stage, kit.Parts[part].Color, () => { if (stage != null) Juice.Bounce(stage); }, 1 + 0.08f * Mathf.Min(counts.Sum(), 8));
        }

        public void Clear()
        {
            if (window == null) return;
            var drained = kit == Kits.Potions && counts.Sum() > 0 ? potion : null;
            counts = new int[kit.Parts.Length]; shown = null;
            atoms.Clear(); bonds.Clear(); chosen = null;
            if (kit == Kits.Potions) { tubes[tube] = counts; rainbow = false; }
            if (kit == LabKits.Analysis) counts[6] = 1;
            scene.ShowGuesses(false);
            Vector2 at = drained != null ? drained.rectTransform.anchoredPosition : Vector2.zero, size = drained != null ? drained.rectTransform.sizeDelta : Vector2.zero;
            var tint = drained != null ? drained.color : Color.clear;
            Refresh();
            if (drained != null) StartCoroutine(Swirl(at, size, tint));
        }

        private string ProjectTarget => project == null ? null : ResearchProjects.State(project) is ProjectProgress state ? ResearchProjects.Stage(state)?.Target : null;

        public void Build()
        {
            if (window == null) return;
            var result = kit.Judge(counts);
            bool fresh = result.Find != null && LabProgress.Collect(kit.Key(result.Find));
            if (fresh)
            {
                GameSaveManager.Instance.Data.chemCoins += Pay;
                if (!ConnectedLab.Active) LabProgress.AddReputation(1);
                // Atoms you forge light up their square in the periodic table.
                if (kit == Kits.Atoms && !GameSaveManager.Instance.Data.unlockedElements.Contains(Kits.Symbols[counts[0]])) GameSaveManager.Instance.Data.unlockedElements.Add(Kits.Symbols[counts[0]]);
                GameSaveManager.Instance.Commit();
            }
            if (result.Find != null)
            {
                if (!ConnectedLab.Active) LabProgress.AddMastery("equipment:" + kit.ID, SchoolCalendar.IsWeekend ? 2 : 1);
                // A waiting research project counts any find here (distilling needs the distill find).
                if (project != null && (ProjectTarget != "distill" || result.Find.ID == "distill"))
                {
                    ResearchProjects.ExperimentResult(project, true);
                    game.HUD.Notify("პროექტის ცდა შესრულდა! ნახე კვლევების დაფა.");
                    project = null;
                }
            }
            else if (result.Boom && project != null) ResearchProjects.ExperimentResult(project, false);
            bool answered = Made?.Invoke(kit, counts) ?? false;
            last = result.Head + "\n" + result.Why + (result.Find != null && !fresh ? " (უკვე აღმოჩენილია)" : "");
            headline.text = result.Head; headline.color = result.Boom ? UiTokens.Ink : LabUI.Green; // a burst is funny, never an error
            detail.text = result.Why + (result.Find != null && !fresh ? "  (უკვე წიგნშია)" : "");
            shown = result.Boom ? null : result;
            if (kit.Lab) { if (result.Boom) StopLoop(); else Draw(); }
            if (result.Boom) { AudioManager.Instance?.Wrong(); Play(Burst()); if (kit.Lab) game.Mishaps?.Spawn(FxKind.Smoke); }
            else if (result.Find != null) { if (fresh) AmbientAudio.Instance?.Sparkle(); else AudioManager.Instance?.Correct(); Play(Glow(result.Find.Color)); }
            if (fresh)
            {
                StartCoroutine(Discovered(result.Find, kit == Kits.Molecules ? Joined() : null));
                Juice.Confetti(stage, 4, 160);
            }
            else if (result.Find != null || answered) { if (answered && result.Find == null) AmbientAudio.Instance?.Sparkle(); Juice.Sparkle(stage, 12); }
            Refresh(false);
        }

        // ------------------------------------------------------------ layout

        private void Refresh(bool redraw = true)
        {
            Ui.Clear(parts);
            for (int i = 0; i < kit.Parts.Length; i++)
                if (kit != Kits.Solutions || i != 4) PartTile(i); // the heat is the dial
            if (kit == Kits.Solutions) { TrayAct("გაცივება", Cool); TrayAct("გაფილტვრა", Filter); }
            int found = kit.Finds.Count(f => LabProgress.Owns(kit.Key(f)));
            NextGlow.Progress(book, project != null ? "პროექტი: " + (ProjectTarget == "distill" ? "გამოხადე მარილიანი წყალი" : "აღმოაჩინე რამე ამ მაგიდაზე")
                : "წიგნი " + found + "/" + kit.Finds.Length, found, kit.Finds.Length);
            // The big button and the gold ring say what comes next: parts first, then the table's action.
            bool empty = counts.Sum() == 0;
            LabUI.Lock(build, empty, "ჯერ აირჩიე ნაწილები ქვემოთ.");
            build.GetComponentInChildren<TMP_Text>().text = empty ? "აირჩიე ნაწილები" : kit.Action;
            next.Drop = empty ? stage : null;
            next.Target = empty ? (RectTransform)parts : (RectTransform)build.transform;
            recipe.text = Recipe();
            if (redraw) Draw();
        }

        private string Recipe()
        {
            if (kit.Lab) return LabRecipe();
            if (kit == Kits.Solutions)
            {
                string brew = string.Join("\n", kit.Parts.Take(4).Select((p, i) => counts[i] == 0 ? null : p.Name + " ×" + counts[i]).Where(t => t != null));
                if (counts[4] > 0) brew += (brew == "" ? "" : "\n") + (counts[4] == 2 ? "დუღილი" : "თბილი");
                return brew == "" ? "—" : "<size=22>" + brew + "</size>";
            }
            if (kit == Kits.Potions) return counts[2] == 0 ? "უფერო" : "pH ≈ " + Kits.PotionPH(counts).ToString("0.0");
            if (kit == Kits.Atoms) return counts[0] == 0 ? "—" : Kits.Names[counts[0]] + "\n<size=22>" + counts[0] + "p  " + counts[1] + "n  " + counts[2] + "e</size>";
            var text = string.Concat(kit.Parts.Select((p, i) => counts[i] == 0 ? "" : p.Symbol + (counts[i] > 1 ? counts[i].ToString() : "")));
            return text == "" ? "—" : text;
        }

        private void TrayAct(string label, System.Action act)
        {
            var tile = LabUI.Button(parts, label, act, 112);
            tile.GetComponent<Image>().color = UiTokens.Sage;
            BenchScene.Ink(tile, UiTokens.Minimum, UiTokens.Label);
            LabUI.Size(tile.gameObject, 112, 160, 0);
        }

        private void PartTile(int i)
        {
            var part = kit.Parts[i];
            var tile = LabUI.Button(parts, "", () => Add(i, 1), 128);
            LabUI.Size(tile.gameObject, 112, 160, 0); // thumb-sized slots in the sideways tray
            var icon = kit == Kits.Potions ? BenchArt.Dropper : Disc;
            var drag = BenchDrag.On(tile.gameObject, icon, part.Color, scene.Stage, e => DropPart(i, e));
            if (kit == LabKits.Analysis && i < 6) drag.Hold(OverFlame, () => { Add(i, 1); Build(); });
            tiles[i] = (RectTransform)tile.transform;
            tile.GetComponent<Image>().color = counts[i] > 0 ? LabUI.Mint : LabUI.Paper;
            var ball = LabUI.Panel(tile.transform, "ნიშანი", part.Color); ball.sprite = icon;
            ball.type = Image.Type.Simple;
            ball.preserveAspect = true;
            Place(ball.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -32), Vector2.one * 44); // above a two-line name
            var symbol = Outlined(LabUI.Text(ball.transform, part.Symbol, 20, Color.white));
            symbol.alignment = TextAlignmentOptions.Center; symbol.fontStyle = FontStyles.Bold; LabUI.Fill(symbol.rectTransform);
            var label = tile.GetComponentInChildren<TMP_Text>();
            label.text = part.Name; label.color = LabUI.Ink; label.alignment = TextAlignmentOptions.Bottom; label.fontSizeMin = UiTokens.Minimum; label.fontSizeMax = 20;
            label.rectTransform.offsetMax = new Vector2(-8, -54);
            var badge = LabUI.Panel(tile.transform, "რაოდენობა", counts[i] > 0 ? LabUI.Navy : new Color32(150, 156, 140, 255));
            Place(badge.rectTransform, Vector2.one, new Vector2(-26, -20), new Vector2(46, 30));
            var count = LabUI.Text(badge.transform, "×" + counts[i], 16, Color.white); count.alignment = TextAlignmentOptions.Center; count.fontStyle = FontStyles.Bold; LabUI.Fill(count.rectTransform, 2);
            if (counts[i] == 0) return;
            var minus = LabUI.Button(tile.transform, "−", () => Add(i, -1), 44);
            minus.GetComponent<Image>().color = UiTokens.Paper;
            minus.GetComponentInChildren<TMP_Text>().color = UiTokens.Ink;
            minus.GetComponent<Image>().raycastPadding = Vector4.one * -24; // drawn small on the tile, touched like an 88 icon
            Place((RectTransform)minus.transform, new Vector2(0, 1), new Vector2(24, -24), new Vector2(40, 40));
        }

        private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = anchor; rect.anchoredPosition = position; rect.sizeDelta = size;
        }

        // ------------------------------------------------------------ the stage

        private void Draw()
        {
            if (anim != null) { StopCoroutine(anim); anim = null; }
            StopLoop();
            Ui.Clear(stage);
            if (kit.Lab)
            {
                DrawLab();
                if (kit == LabKits.Analysis) DrawLoop();
                if (kit == LabKits.Spectro) DrawUnknown();
                return;
            }
            if (kit == Kits.Atoms) DrawForge();
            else if (kit == Kits.Molecules) DrawBuilder();
            else if (kit == Kits.Solutions) DrawPot();
            else DrawRack();
        }

        private Image Ball(Vector2 at, float size, Color color, string text = "")
        {
            var image = LabUI.Panel(stage, "ბურთი", color); image.sprite = Disc;
            Place(image.rectTransform, new Vector2(0.5f, 0.5f), at, Vector2.one * size);
            if (text != "")
            {
                var label = Outlined(LabUI.Text(image.transform, text, size * 0.4f, Color.white));
                label.alignment = TextAlignmentOptions.Center; label.fontStyle = FontStyles.Bold; LabUI.Fill(label.rectTransform);
            }
            return image;
        }

        private IEnumerator Orbit(List<Image> electrons)
        {
            while (true)
            {
                float t = Time.unscaledTime;
                for (int i = 0; i < electrons.Count; i++)
                {
                    if (electrons[i] == null) yield break;
                    bool inner = i < 2;
                    int count = inner ? Mathf.Min(2, electrons.Count) : electrons.Count - 2;
                    int slot = inner ? i : i - 2;
                    float angle = slot * Mathf.PI * 2 / Mathf.Max(1, count) + t * (inner ? 1.6f : 0.9f);
                    electrons[i].rectTransform.anchoredPosition = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (inner ? 85 : 150);
                }
                yield return null;
            }
        }

        private void Line(Vector2 a, Vector2 b)
        {
            var bar = LabUI.Panel(stage, "ბმა", new Color(0.85f, 0.88f, 0.9f, 0.9f)); bar.sprite = null;
            var rect = bar.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = (a + b) / 2; rect.sizeDelta = new Vector2((b - a).magnitude, 8);
            rect.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg);
        }

        private Image potion;
        /// <summary>A beaker: liquid rises with each cup, takes the result's colour, keeps undissolved powder on the bottom; flames below, steam above.</summary>
        private void DrawSolution()
        {
            int w = counts[0], s = counts[1], g = counts[2], c = counts[3], h = counts[4];
            var result = kit.Judge(counts);
            for (int i = 0; i < h * 3; i++)
                Ball(new Vector2(-40 + i * 16, -178 + (i % 2) * 6), 20 + h * 5, i % 2 == 0 ? new Color32(240, 130, 50, 255) : new Color32(250, 210, 80, 255));
            Apparatus(BenchArt.Beaker, new Vector2(0, -20), new Vector2(256, 280));
            float height = w == 0 ? 0 : Mathf.Min(238, 50 + w * 52);
            Color liquid = result.Find != null ? result.Find.Color : w > 0 ? new Color32(120, 190, 240, 255) : Color.clear;
            if (height > 0)
            {
                var fill = LabUI.Panel(stage, "სითხე", new Color(liquid.r, liquid.g, liquid.b, 0.85f));
                fill.sprite = null;
                Place(fill.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -146 + height / 2), new Vector2(192, height));
            }
            // Whatever the water can't hold (or all of it, with no water) lies on the bottom.
            int pile = w == 0 ? s + g + c : Mathf.Max(0, s - Kits.Capacity(1, w, h)) + Mathf.Max(0, g - Kits.Capacity(2, w, h)) + Mathf.Max(0, c - Kits.Capacity(3, w, h));
            Color powder = c > 0 ? new Color32(60, 130, 230, 255) : g > 0 && w == 0 && h == 2 ? new Color32(150, 80, 30, 255) : Color.white;
            for (int i = 0; i < Mathf.Min(pile, 12); i++)
            {
                var grain = LabUI.Panel(stage, "კრისტალი", powder);
                Place(grain.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-88 + (i * 37) % 176, -150 + (i / 5) * 14), new Vector2(18, 14));
            }
            if (h == 2 && w > 0)
                for (int i = 0; i < 3; i++) Ball(new Vector2(-50 + i * 50, 150 + (i % 2) * 18), 46, new Color(1, 1, 1, 0.35f));
        }

        private void Play(IEnumerator routine) { if (anim != null) StopCoroutine(anim); anim = StartCoroutine(routine); }

        /// <summary>A good result: the molecule snaps its bonds / the potion brightens, and the stage glows.</summary>
        private IEnumerator Glow(Color color)
        {
            if (kit == Kits.Molecules) StopLoop();
            // All hands joined: the molecule snaps into its real shape.
            if (kit == Kits.Molecules) { Ui.Clear(stage); if (!ChemFx.Molecule(stage, shown.Find.Formula, Vector2.zero, 2.2f)) DrawBuilder(); }
            if (kit == Kits.Potions) { Ui.Clear(stage); DrawRack(); }
            if (kit == Kits.Solutions) { Ui.Clear(stage); DrawPot(); }
            var halo = LabUI.Panel(stage, "ნათება", color); halo.sprite = Disc; halo.transform.SetAsFirstSibling();
            Place(halo.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.one * 80);
            for (float t = 0; t < 1.2f; t += Time.unscaledDeltaTime)
            {
                if (halo == null) yield break;
                halo.rectTransform.sizeDelta = Vector2.one * Mathf.Lerp(80, 420, t / 1.2f);
                halo.color = new Color(color.r, color.g, color.b, 0.55f * (1 - t / 1.2f));
                if (potion != null) potion.color = Color.Lerp(color, Color.white, 0.35f * (1 - Mathf.Sin(t * 8) * 0.5f));
                yield return null;
            }
            if (halo != null) Destroy(halo.gameObject);
            anim = null;
        }

        /// <summary>A failure: the stage shakes, everything flies apart in a puff, then the parts come back.</summary>
        private IEnumerator Burst()
        {
            var bits = stage.Cast<Transform>().Select(t => (RectTransform)t).ToList();
            var from = bits.Select(b => b.anchoredPosition).ToList();
            var away = bits.Select(_ => Random.insideUnitCircle.normalized * Random.Range(180f, 320f)).ToList();
            var puff = LabUI.Panel(stage, "ბოლი", new Color(0.9f, 0.6f, 0.9f, 0.6f)); puff.sprite = Disc;
            Place(puff.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.one * 60);
            for (float t = 0; t < 0.9f; t += Time.unscaledDeltaTime)
            {
                float k = Mathf.Clamp01(t / 0.6f);
                for (int i = 0; i < bits.Count; i++) if (bits[i] != null) bits[i].anchoredPosition = from[i] + away[i] * Mathf.SmoothStep(0, 1, k);
                if (puff != null) { puff.rectTransform.sizeDelta = Vector2.one * Mathf.Lerp(60, 380, k); puff.color = new Color(0.9f, 0.6f, 0.9f, 0.6f * (1 - k)); }
                yield return null;
            }
            anim = null;
            Draw();
        }

        // ------------------------------------------------------------ book and discovery

        public void Book()
        {
            var book = LabUI.Window(kit.Title + " • წიგნი", 900, 620);
            Ui.Line(book.Body, "აღმოჩენილია " + kit.Finds.Count(f => LabProgress.Owns(kit.Key(f))) + " / " + kit.Finds.Length + ". სახელი უკვე იცი — აწყობა შენ მოიფიქრე!", 17, LabUI.Muted, 28);
            var scroll = LabUI.Scroll(book.Body);
            foreach (var f in kit.Finds)
            {
                bool owned = LabProgress.Owns(kit.Key(f));
                var card = LabUI.Card(scroll, f.ID, owned ? LabUI.Paper : new Color(0.86f, 0.86f, 0.82f), 10);
                var row = LabUI.Row(card.transform, "ჩანაწერი", 12); LabUI.Size(row.gameObject, 52);
                var swatch = LabUI.Panel(row.transform, "ფერი", owned ? f.Color : new Color(0.7f, 0.7f, 0.7f)); swatch.sprite = Disc; LabUI.Size(swatch.gameObject, 48, 48, 0);
                var text = LabUI.Text(row.transform, owned ? "<b>" + f.Title + "</b>  •  " + f.Formula + "\n<size=18>" + f.Why + "</size>" : "<b>" + f.Title + " — ???</b>\n<size=18>ჯერ არ აგიწყვია.</size>", 17, owned ? LabUI.Ink : LabUI.Muted);
                text.enableAutoSizing = true; text.fontSizeMin = UiTokens.Minimum; text.fontSizeMax = UiTokens.Minimum;
                LabUI.Size(text.gameObject, 52, -1, 1);
            }
        }

        /// <summary>The parts on the stage as the left side of an equation: "2H + O → H2O".</summary>
        private string Joined() => string.Join(" + ", kit.Parts.Select((p, i) => counts[i] == 0 ? null : (counts[i] > 1 ? counts[i].ToString() : "") + p.Symbol).Where(s => s != null));

        private IEnumerator Discovered(KitFind find, string from)
        {
            // The full-screen bench: the strip in the stage, then the shared discovery card (04 §2).
            if (from != null) yield return ChemFx.Reaction(scene.Stage, from + " → " + find.Formula, scene.StripScale);
            if (kit == Kits.Atoms) yield return FlipTile(find);
            if (window == null) yield break;
            bool seen = false;
            CompletionCard.Discovery(find.Title, find.Formula, find.Why, Pay, () => seen = true, find.Color);
            yield return new WaitUntil(() => seen || window == null);
        }

        private static Sprite disc, ring;
        /// <summary>A coin: dark outline, a darker inner ring, a lit face and a small shine (tinted by the part colour).</summary>
        private static Sprite Disc => disc ??= PixelArt.Make(32, 32, (x, y) =>
        {
            float d = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f));
            if (d >= 15.5f) return Color.clear;
            if (d >= 14f) return new Color(0.12f, 0.1f, 0.14f, 1);
            if (d >= 11.5f) return new Color(0.72f, 0.72f, 0.72f, 1);
            if (Vector2.Distance(new Vector2(x, y), new Vector2(10, 21)) < 2.2f) return Color.white;
            return new Color(0.93f, 0.93f, 0.93f, 1);
        });

        /// <summary>White letters with a dark outline, readable on any coin colour.</summary>
        private static TMP_Text Outlined(TMP_Text text)
        {
            text.fontStyle = FontStyles.Bold;
            text.outlineWidth = 0.28f;
            text.outlineColor = new Color32(24, 20, 30, 255);
            return text;
        }
        private static Sprite RingSprite => ring ??= PixelArt.Make(64, 64, (x, y) =>
        {
            float d = Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f));
            return d < 31.5f && d > 30 ? Color.white : Color.clear;
        });
    }
}
