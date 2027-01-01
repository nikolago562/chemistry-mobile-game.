using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// The school's flame instrument (Phase 9.5): a wire loop goes into a salt and then into the flame. The colour is seen at once, and the prism
    /// shows its lines. What stays on the loop is burnt next time too, so it is rinsed in between. A day's unknown sample is told by its lines.
    /// </summary>
    public sealed class FlameBench : MonoBehaviour
    {
        public static FlameBench Current { get; private set; }
        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static GlassLab Lab => Data.plain;
        private static SchoolWork Work => Lab.school;
        private static int Day => Data.saltLab.day;
        private static bool Audible => !Data.effectsOff;

        public const int Sample = 7; // the unknown jar comes after the seven known ones
        private static readonly Vector2 Size = new Vector2(1000, 440); private const float Table = -156, Reach = 78;
        private static Vector2 JarAt(int i) => new Vector2(-440 + i * 84, Table + 40); private static readonly Vector2 WashAt = new Vector2(256, Table + 44), FireAt = new Vector2(392, Table + 178), Home = new Vector2(170, Table + 128);
        private BenchScene scene; private RectTransform board, loop; private Image flame, glow, beam, wet, speck, waterTint; private readonly RectTransform[] jars = new RectTransform[8]; private readonly Image[] marks = new Image[8]; private readonly TMP_Text[] names = new TMP_Text[8]; private RectTransform strip, water, fire; private Guide guide; private readonly Image[] stages = new Image[3];
        /// <summary>The whole work in three steps; the one that is next is lit.</summary>
        private static readonly string[] Steps = { "1. მარყუჟი ქილაში", "2. მარყუჟი ალში", "3. წყალში გარეცხე" };
        /// <summary>Which jars are on the loop.</summary>
        private readonly List<int> on = new List<int>(); private bool burnt, lifted; private float burning, idle, finish = -1; private Color colour = Blue; private static readonly Color Blue = new Color32(108, 164, 236, 255);

        // For checks.
        public RectTransform Loop => loop; public RectTransform Jar(int i) => jars[i]; public RectTransform Water => water; public RectTransform Fire => fire; public string Hint => guide.Words; public string Headline => scene.Headline.text; public bool Asks => scene.GuessesShown; public int Loaded => on.Count == 1 && !burnt ? on[0] : -1; public bool Burning => burning > 0; public bool Clean => on.Count == 0;

        public static FlameBench Open()
        {
            if (Current != null) return Current; if (!Work.seen) { Work.seen = true; SchoolHouse.Kept(0); }
            var scene = BenchScene.Open("ფერადი ალი", null, "ეს ვირტუალური ცდაა", "ალი ნივთიერებას აცხელებს და ლითონის ატომები თავის ფერს ანათებს. პრიზმა ამ სინათლეს ხაზებად შლის. ხაზები აქ გამარტივებულია. ცეცხლთან ასეთ ცდას მხოლოდ მასწავლებელი ატარებს!");
            var bench = scene.Window.gameObject.AddComponent<FlameBench>(); bench.scene = scene; Current = bench; scene.Window.Closed += () => { if (Current == bench) Current = null; }; bench.Build(); bench.Turn(); bench.board.localScale = Vector3.zero; return bench;
        }
        public void Close() => scene.Window.Close();
        private Image Box(string name, Vector2 at, Vector2 size, Color color, Sprite sprite = null) => ReactionWorkbench.Rect(board, name, at, size, color, sprite);

        private void Build()
        {
            board = (RectTransform)LabUI.Object(scene.Stage, "დაფა").transform; board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = Size; board.SetAsFirstSibling(); scene.Stage.gameObject.AddComponent<RectMask2D>(); scene.Stage.GetComponent<Image>().color = new Color32(66, 58, 82, 255); scene.Stage.GetComponentInChildren<TMP_Text>().gameObject.SetActive(false);
            Box("მაგიდის წინა მხარე", new Vector2(0, Table - 60), new Vector2(3000, 110), new Color32(140, 92, 62, 255)); Box("მაგიდა", new Vector2(0, Table - 2), new Vector2(3000, 26), new Color32(216, 164, 108, 255)); Box("მაგიდის კიდე", new Vector2(0, Table + 10), new Vector2(3000, 4), new Color32(250, 210, 150, 255));
            glow = Box("შუქი", FireAt, Vector2.one * 760, Color.clear, DecorArt.Soft());
            Box("ეკრანის ჩარჩო", new Vector2(-176, 118), new Vector2(624, 154), new Color32(120, 78, 54, 255), LabUI.Rounded()).type = Image.Type.Sliced; strip = Box("ეკრანი", new Vector2(-176, 122), new Vector2(596, 116), new Color32(26, 24, 40, 255)).rectTransform; strip.gameObject.AddComponent<RectMask2D>();
            beam = Box("სხივი", new Vector2(294, 65), new Vector2(214, 9), Color.clear); beam.rectTransform.localRotation = Quaternion.Euler(0, 0, -24); Box("პრიზმა", new Vector2(196, 108), new Vector2(76, 66), Color.white, SchoolArt.Prism); var about = SaltBench.Label("ეს ლითონის „თითის ანაბეჭდია“: ყველას თავისი ხაზები აქვს", new Vector2(-176, 52), 17, board); about.rectTransform.sizeDelta = new Vector2(560, 24); about.raycastTarget = false;
            for (int i = 0; i < 3; i++) { stages[i] = Box("ნაბიჯი " + (i + 1), new Vector2(-384 + i * 208, 4), new Vector2(200, 46), UiTokens.Paper, LabUI.Rounded()); stages[i].type = Image.Type.Sliced; stages[i].raycastTarget = false; var step = SaltBench.Label(Steps[i], Vector2.zero, 20, stages[i].rectTransform); step.color = UiTokens.Ink; step.fontStyle = FontStyles.Bold; step.raycastTarget = false; step.rectTransform.sizeDelta = new Vector2(192, 40); }
            for (int i = 0; i < jars.Length; i++)
            {
                int jar = i; var art = SchoolArt.Jar(i == Sample ? -1 : i); jars[i] = Box("ქილა " + i, JarAt(i), new Vector2(70, 92), Color.white, art).rectTransform; names[i] = SaltBench.Label("", new Vector2(0, -66), 15, jars[i]); names[i].rectTransform.sizeDelta = new Vector2(84, 38); names[i].textWrappingMode = TextWrappingModes.Normal; names[i].enableAutoSizing = true; names[i].fontSizeMin = 12; names[i].fontSizeMax = 17; names[i].fontStyle = FontStyles.Bold; names[i].raycastTarget = false;
                marks[i] = ReactionWorkbench.Rect(jars[i], "ფერი", new Vector2(0, 62), Vector2.one * 24, Color.clear, ReactionWorkbench.Disc); SaltBench.Tap(jars[i], () => { idle = 0; Dip(jar); }, new Vector2(6, 20));
            }
            water = Box("წყალი", WashAt, new Vector2(92, 98), Color.white, SchoolArt.Wash).rectTransform; waterTint = ReactionWorkbench.Rect(water, "ფერი", new Vector2(0, -16), new Vector2(76, 54), Color.clear); SaltBench.Tap(water, () => { idle = 0; Rinse(); }, new Vector2(10, 20));
            Box("სანთურა", FireAt + new Vector2(0, -100), new Vector2(112, 122), Color.white, SchoolArt.Burner); flame = Box("ალი", FireAt + new Vector2(0, 26), new Vector2(108, 188), Blue, SchoolArt.Flame(0)); fire = (RectTransform)LabUI.Object(board, "ალის ადგილი", typeof(Image)).transform; fire.GetComponent<Image>().color = Color.clear; fire.anchorMin = fire.anchorMax = new Vector2(0.5f, 0.5f); fire.sizeDelta = new Vector2(130, 180); fire.anchoredPosition = FireAt; SaltBench.Tap(fire, () => { idle = 0; Burn(); });
            loop = Box("მარყუჟი", Home, new Vector2(44, 186), Color.white, SchoolArt.Loop).rectTransform; loop.GetComponent<Image>().raycastTarget = true; speck = ReactionWorkbench.Rect(loop, "მარილი", new Vector2(0, -76), Vector2.one * 24, Color.clear, ReactionWorkbench.Disc); wet = ReactionWorkbench.Rect(loop, "წვეთი", new Vector2(0, -92), new Vector2(8, 10), Color.clear, ReactionWorkbench.Disc);
            GlassHand.On(loop.gameObject, _ => { lifted = true; idle = 0; }, e => { if (RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var at)) loop.anchoredPosition = at + new Vector2(0, 40); }, _ => Drop(loop.anchoredPosition + new Vector2(0, -76)), () => { idle = 0; Say("მავთულის მარყუჟი", "ჯერ ქილაში ჩაყავი, მერე ალში."); });
            guide = Guide.Under(scene); scene.TrayView.gameObject.SetActive(false); // everything stands on the table
        }

        private void Turn()
        {
            var task = Work.Now(SchoolWork.Line.Flames); bool open = Work.SampleOpen(Day); jars[Sample].gameObject.SetActive(open); for (int i = 0; i < jars.Length; i++) { bool known = i < Sample && Work.burnt[i]; names[i].text = i == Sample ? "უცნობი" : known ? SchoolWork.Salts[i].Metal : SchoolWork.Salts[i].Name; marks[i].color = known ? SchoolWork.Salts[i].Flame : Color.clear; }
            Say(task != null ? task.Name + Far(task) : "რა ფერი დაიმალა?", open ? "დღეს უცნობი ნიმუშია! ალში ნახე და ხაზებით იცანი." : task != null ? task.Ask : "შემდეგი უცნობი ნიმუში ხვალ მოვა."); idle = 0;
            if (Work.Ready(SchoolWork.Line.Flames, Lab)) finish = 1.4f;
        }

        private static string Far(SchoolWork.Task task) => task.Samples > 0 ? ": " + Work.sampled + " / " + task.Samples : task.Colours > 0 ? ": " + Mathf.Min(task.Colours, Work.Burnt(task.Colours >= SchoolWork.Salts.Length)) + " / " + task.Colours : "";

        // ------------------------------------------------------------ hands on

        private void Drop(Vector2 ring)
        {
            lifted = false; idle = 0; for (int i = 0; i < jars.Length; i++) if (jars[i].gameObject.activeSelf && Mathf.Abs(ring.x - JarAt(i).x) < 44 && ring.y < JarAt(i).y + 130) { Dip(i); return; } if (Mathf.Abs(ring.x - WashAt.x) < Reach && ring.y < WashAt.y + 130) Rinse(); else if (Vector2.Distance(ring, FireAt) < 130) Burn();
        }
        private void Dip(int jar)
        {
            if (burning > 0 || finish >= 0) return; if (Audible) AmbientAudio.Instance?.Clink(1.2f); if (burnt || !on.Contains(jar)) { if (!on.Contains(jar)) on.Add(jar); burnt = false; } bool mixed = Metals().Count > 1; Say(jar == Sample ? "უცნობი ნიმუში მარყუჟზეა" : SchoolWork.Salts[jar].Name + " მარყუჟზეა", mixed ? "ოჰო, ძველიც ზედ არის. ნეტავ რა გამოვა?" : "ახლა ალში შეიტანე!"); Juice.Bounce(jars[jar]);
        }
        private bool washNext;
        private void Rinse() { if (finish >= 0) return; if (burning > 0) { washNext = true; burning = Mathf.Min(burning, 0.5f); return; } washNext = false; bool dirty = on.Count > 0; if (dirty) waterTint.color = new Color(colour.r, colour.g, colour.b, 0.25f); on.Clear(); burnt = false; scene.ShowGuesses(false); if (Audible) AmbientAudio.Instance?.Splash(); Say("მარყუჟი სუფთაა", "ახლა ქილაში ჩაყავი."); Juice.Bounce(water); }
        private static int Salt(int jar) => jar == Sample ? Work.Sample(Day) : jar;
        private List<string> Metals() { var all = new List<string>(); foreach (int jar in on) { string one = SchoolWork.Salts[Salt(jar)].Metal; if (!all.Contains(one)) all.Add(one); } return all; }
        private void Burn()
        {
            if (burning > 0 || finish >= 0) return; if (on.Count == 0) { Say("მარყუჟი სუფთაა", "ალი თავის ფერზე იწვის. ჯერ მარილი აიღე."); if (Audible) AmbientAudio.Instance?.Clink(0.9f); return; }
            var metals = Metals(); burning = 3.2f; burnt = true; if (Audible) { AmbientAudio.Instance?.SetDown(1.5f); AmbientAudio.Instance?.Sparkle(); } var main = SchoolWork.Salts[Salt(on[on.Count - 1])]; foreach (int jar in on) if (SchoolWork.Salts[Salt(jar)].Metal == "ნატრიუმი") main = SchoolWork.Salts[Salt(jar)]; colour = main.Flame; Lines(strip, on.ConvertAll(Salt), 596, 5);
            if (metals.Count > 1) { Say(main.Metal == "ნატრიუმი" ? "უი, ყველაფერი გაყვითლდა!" : "ფერები აირია!", "მარყუჟზე ორი ლითონია. წყალში გარეცხე და თავიდან სცადე."); scene.ShowGuesses(false); return; }
            if (on.Contains(Sample)) { Say("რომელი ლითონია?", "ხაზები ქვედა ბარათებს შეადარე."); Guesses(); return; } int salt = on[0]; bool fresh = !Work.burnt[salt]; Work.burnt[salt] = true; if (fresh) GameSaveManager.Instance.Commit();
            Say(main.Name + ": " + main.Colour + " ალი!", main.Metal + (salt == 1 && Work.burnt[0] || salt == 0 && Work.burnt[1] ? "! მარილშიც და სოდაშიც ერთი და იგივე ლითონია." : " ალს ასე აფერადებს. ესე იგი, ქილაში ის იმალებოდა!") + (Work.Now(SchoolWork.Line.Flames) is SchoolWork.Task now && now.Colours > 0 ? " ნახულია" + Far(now) + "." : "")); names[salt].text = main.Metal; marks[salt].color = main.Flame; if (fresh) Juice.Bounce(marks[salt].transform);
            if (Work.Ready(SchoolWork.Line.Flames, Lab)) finish = 3.4f;
        }
        private void Guesses()
        {
            Ui.Clear(scene.Guesses); foreach (string metal in Work.Guesses(Day))
            {
                string one = metal; var button = LabUI.Button(scene.Guesses, "", () => Answer(one), UiTokens.Primary); button.name = one; LabUI.Size(button.gameObject, UiTokens.Primary, 0, 1); button.GetComponent<Image>().color = UiTokens.Paper; var text = button.GetComponentInChildren<TMP_Text>(); SchoolPick.Style(text, 18, 26); text.text = "<b>" + one + "</b>"; text.alignment = TextAlignmentOptions.Bottom; text.rectTransform.offsetMin = new Vector2(6, 8);
                var dark = GlassBench.Pin((RectTransform)button.transform, "ხაზები", new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(260, 36), null, 1); dark.color = new Color32(26, 24, 40, 255); dark.gameObject.AddComponent<RectMask2D>(); Lines(dark.rectTransform, new List<int> { Array.FindIndex(SchoolWork.Salts, s => s.Metal == one) }, 260, 4);
            }
            scene.ShowGuesses(true);
        }
        private void Answer(string metal)
        {
            idle = 0; if (!Work.Guess(metal, Day, ref Data.chemCoins)) { Say("ხაზები სხვანაირია", metal + " სხვა ადგილას ანათებს. კიდევ შეადარე!"); if (Audible) AmbientAudio.Instance?.Clink(0.6f); return; }
            SchoolHouse.Kept(SchoolWork.SamplePay); scene.ShowGuesses(false); on.Clear(); burnt = false; Juice.Sparkle(strip, 14); Turn(); Say("იცანი: " + metal + "! +" + SchoolWork.SamplePay, "ხვალ სხვა უცნობი ნიმუში მოვა."); if (finish >= 0) finish = 2.2f;
        }
        private void Done()
        {
            finish = -1; var done = Work.Finish(SchoolWork.Line.Flames, Lab, ref Data.chemCoins); if (done == null) return; Work.Worked(SchoolWork.Line.Flames, Day); SchoolHouse.Kept(done.Pay); Juice.Sparkle(board, 14); bool first = Work.steps[1] == 1; CompletionCard.Show(done.Name + ": მზადაა! +" + done.Pay, done.Thanks + (first ? "\n\n<b>ახლა ყოველდღე ერთი უცნობი ნიმუშიც მოვა!</b>" : ""), "გასაგებია", () => { if (Current == this) Turn(); });
        }

        /// <summary>The bright lines of these salts on a dark strip.</summary>
        private static void Lines(RectTransform area, List<int> salts, float wide, float thick)
        {
            Ui.Clear(area); foreach (int salt in salts) foreach (int nm in SchoolWork.Salts[salt].Lines) { float x = ((nm - 385) / 325f - 0.5f) * wide; var c = Hue(nm); ReactionWorkbench.Rect(area, "შუქი", new Vector2(x, 0), new Vector2(thick * 5, 300), new Color(c.r, c.g, c.b, 0.28f)); ReactionWorkbench.Rect(area, "ხაზი", new Vector2(x, 0), new Vector2(thick, 300), c); }
        }
        private static Color Hue(int nm) => nm < 430 ? new Color32(164, 96, 240, 255) : nm < 480 ? new Color32(84, 128, 255, 255) : nm < 530 ? new Color32(84, 226, 128, 255) : nm < 560 ? new Color32(170, 236, 92, 255) : nm < 596 ? new Color32(255, 220, 70, 255) : nm < 626 ? new Color32(255, 150, 60, 255) : new Color32(246, 72, 66, 255);
        private void Say(string head, string why) { scene.Headline.color = LabUI.Green; scene.Headline.text = head; scene.Detail.text = why; }

        // ------------------------------------------------------------ every frame

        private void Update()
        {
            var area = scene.Stage.rect; board.localScale = Vector3.one * Mathf.Min(area.width / Size.x, area.height / Size.y); float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f), t = Time.unscaledTime; burning = Mathf.Max(0, burning - dt); bool hot = burning > 0; if (!hot && washNext) Rinse();
            flame.sprite = SchoolArt.Flame(Juice.Calm ? 0 : (int)(t * 9) % 3); flame.color = Color.Lerp(flame.color, hot ? colour : Blue, dt * 7); flame.rectTransform.sizeDelta = new Vector2(108, 188) * (hot ? 1.18f : 1); var shine = flame.color; glow.color = new Color(shine.r, shine.g, shine.b, hot ? 0.5f : 0.22f); beam.color = new Color(shine.r, shine.g, shine.b, hot ? 0.6f : 0);
            if (!lifted) loop.anchoredPosition = Vector2.Lerp(loop.anchoredPosition, hot ? FireAt + new Vector2(0, 70) : on.Count > 0 && !burnt ? Home + new Vector2(0, 26) : Home, 1 - Mathf.Exp(-9 * dt)); loop.SetAsLastSibling(); speck.color = on.Count == 0 ? Color.clear : burnt && !hot ? new Color(0.35f, 0.3f, 0.34f, 1) : on[on.Count - 1] == 2 ? (Color)new Color32(74, 138, 226, 255) : Color.white; waterTint.color = Color.Lerp(waterTint.color, Color.clear, dt * 0.5f);
            int stage = hot ? 1 : on.Count == 0 ? 0 : burnt ? 2 : 1; for (int i = 0; i < 3; i++) stages[i].color = i == stage ? UiTokens.Gold : new Color(UiTokens.Paper.r, UiTokens.Paper.g, UiTokens.Paper.b, 0.5f);
            if (CompletionCard.IsOpen) { idle = 0; guide.Say(null); return; } if (finish >= 0 && (finish -= dt) < 0) { Done(); return; } if (hot || lifted || finish >= 0 || scene.GuessesShown) { idle = 0; guide.Say(null); return; } idle += dt; Teach();
        }
        /// <summary>The jar worth trying next: today's sample, or one not seen yet; -1 when there is none.</summary>
        public int Wanted => Work.SampleOpen(Day) && Work.steps[1] >= 2 ? Sample : Array.IndexOf(Work.burnt, false) is var one && one >= 0 ? (Work.steps[1] == 0 && Work.burnt[0] && !Work.burnt[2] ? 2 : Work.steps[1] == 0 && Work.burnt[2] && !Work.burnt[3] ? 3 : one) : Work.SampleOpen(Day) ? Sample : -1;
        private void Teach()
        {
            if (idle < (Work.steps[1] == 0 ? Array.TrueForAll(Work.burnt, b => !b) ? 3.5f : 0.8f : 5)) { guide.Say(null); return; } // first what this is about can be read int want = Wanted; if (on.Count > 0 && !burnt && Metals().Count == 1) guide.Say("ახლა ალში შეიტანე!", loop, fire); else if (on.Count > 0) guide.Say("მარყუჟი წყალში გარეცხე, თორემ ფერები აირევა.", loop, water); else if (want >= 0) guide.Say(want == Sample ? "უცნობი ნიმუში აიღე. ხაზებით ვიპოვით, რომელი ლითონია!" : "მარყუჟი ამ ქილაში ჩაყავი: ვნახოთ, რა იმალება!", loop, jars[want]); else guide.Say(null);
        }
    }
}
