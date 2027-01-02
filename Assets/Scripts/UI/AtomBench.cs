using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Atom = ChemistryGame.AtomBoard.Atom;
using Mol = ChemistryGame.AtomBoard.Mol;
using Recipe = ChemistryGame.GlassTable.Recipe;

namespace ChemistryGame
{
    /// <summary>
    /// The school's atom table on the screen (Phase 9.5): wooden atoms with hands. Bring two together and they hold on; tap what joins them for
    /// one hand more. A task shows what to make; without one anything that fits together is a find.
    /// </summary>
    public sealed class AtomBench : MonoBehaviour
    {
        public static AtomBench Current { get; private set; }
        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static GlassLab Lab => Data.plain;
        private static SchoolWork Work => Lab.school;
        private static bool Audible => !Data.effectsOff;

        private static readonly Vector2 Size = new Vector2(1000, 440);
        /// <summary>The cloth the atoms lie on; it takes the width the screen has.</summary>
        private Rect Room = new Rect(-222, -206, 712, 412); private Vector2 fitted; private RectTransform card, hem, cloth;
        private const float Reach = 62;

        private sealed class View { public RectTransform Root; public Image Halo; public readonly Image[] Hands = new Image[4]; }
        private sealed class Link { public RectTransform Root, Pad; public Image Plus; public readonly Image[] Bars = new Image[3]; }
        private BenchScene scene; private RectTransform board, aim, picture; private Guide guide; private TMP_Text goalName, goalWords, goalMore;
        private readonly Dictionary<AtomBoard.One, View> views = new Dictionary<AtomBoard.One, View>(); private readonly Dictionary<AtomBoard.Bond, Link> links = new Dictionary<AtomBoard.Bond, Link>(); private readonly TMP_Text[] names = new TMP_Text[7]; private readonly Dictionary<Atom, RectTransform> tiles = new Dictionary<Atom, RectTransform>();
        private AtomBoard table = new AtomBoard(); private SchoolWork.Task task; private bool free; private float idle, finish = -1; private AtomBoard.One held, picked; private Mol wish; private bool raised;

        // For checks.
        public AtomBoard Table => table; public string Hint => guide.Words; public string Headline => scene.Headline.text; public bool Free => free; public SchoolWork.Task Task => task; public RectTransform Board => board; public Rect Cloth => Room; public string Goals => goalName.isActiveAndEnabled ? goalName.text : "";
        public RectTransform Tile(Atom kind) => tiles.TryGetValue(kind, out var tile) ? tile : null; public RectTransform Spot(AtomBoard.One one) => views[one].Root; public RectTransform Spot(AtomBoard.Bond bond) => links[bond].Pad;
        /// <summary>What the teacher would show next.</summary>
        public AtomBoard.Move Next => Goal == null ? default : table.Next(Goal);
        private Mol[] Goal => !free && task?.Goal != null ? task.Goal : wish != Mol.None ? new[] { wish } : null;

        public static AtomBench Open()
        {
            if (Current != null) return Current; if (!Work.seen) { Work.seen = true; SchoolHouse.Kept(0); }
            var scene = BenchScene.Open("ატომების მაგიდა", null, "ეს მოდელია", "ნამდვილ ატომებს ხელები არ აქვთ: ერთმანეთს ელექტრონებით უკავშირდებიან. ყველა ატომი ძალიან, ძალიან პატარაა. ფერებიც მხოლოდ იმისთვის არის, რომ არ აგვერიოს.");
            var bench = scene.Window.gameObject.AddComponent<AtomBench>(); bench.scene = scene; Current = bench; scene.Window.Closed += () => { bench.Keep(); if (Current == bench) Current = null; }; bench.Build(); bench.Turn(true); bench.board.localScale = Vector3.zero; return bench;
        }
        public void Close() => scene.Window.Close();

        private void Build()
        {
            scene.Stage.GetComponentInChildren<TMP_Text>().gameObject.SetActive(false); // the scene's own caption; the sign says what this is
            board = (RectTransform)LabUI.Object(scene.Stage, "დაფა").transform; board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = Size; board.SetAsFirstSibling(); scene.Stage.gameObject.AddComponent<RectMask2D>(); scene.Stage.GetComponent<Image>().color = new Color32(196, 146, 98, 255);
            for (int i = 0; i < 9; i++) ReactionWorkbench.Rect(board, "ფიცარი", new Vector2(0, -260 + i * 66), new Vector2(3000, 4), new Color32(170, 118, 76, 255)); // a table seen from above
            Image Cloth(Color32 color) { var part = ReactionWorkbench.Rect(board, "ქსოვილი", Vector2.zero, Vector2.one, color, LabUI.Rounded()); part.type = Image.Type.Sliced; return part; } hem = Cloth(new Color32(74, 104, 104, 255)).rectTransform; cloth = Cloth(new Color32(94, 130, 126, 255)).rectTransform;
            var paper = ReactionWorkbench.Rect(board, "მიზანი", Vector2.zero, new Vector2(252, 420), UiTokens.Paper, LabUI.Frame()); paper.type = Image.Type.Sliced; paper.pixelsPerUnitMultiplier = 1 / LabUI.PixelScale; card = paper.rectTransform;
            goalName = Words(card, 160, 70, 30); goalWords = Words(card, -78, 100, 24); goalMore = Words(card, -160, 74, 24); picture = (RectTransform)LabUI.Object(card.transform, "სურათი").transform; picture.anchorMin = picture.anchorMax = new Vector2(0.5f, 0.5f); picture.anchoredPosition = new Vector2(0, 58); picture.sizeDelta = Vector2.zero;
            aim = (RectTransform)LabUI.Object(board, "აქ").transform; aim.anchorMin = aim.anchorMax = new Vector2(0.5f, 0.5f); aim.sizeDelta = Vector2.one * 60;
            for (int i = 0; i < names.Length; i++) { names[i] = SaltBench.Label("", Vector2.zero, 24, board); names[i].richText = true; names[i].fontStyle = FontStyles.Bold; names[i].raycastTarget = false; names[i].rectTransform.sizeDelta = new Vector2(320, 60); }
            guide = Guide.Under(scene);
        }
        /// <summary>The goal at the left, the sign of the model at the right, and the cloth between them.</summary>
        private void Fit(Vector2 area, float k)
        {
            if (area == fitted) return; fitted = area; float half = area.x / k / 2; var old = Room.center; float left = -half + 280, right = Mathf.Max(left + 560, half - 366 / k); Room = Rect.MinMaxRect(left, -206, right, 206);
            card.anchoredPosition = new Vector2(-half + 138, 0); hem.anchoredPosition = cloth.anchoredPosition = Room.center; cloth.sizeDelta = Room.size; hem.sizeDelta = Room.size + new Vector2(18, 8); foreach (var one in table.Atoms) one.At += Room.center - old;
        }
        private static TMP_Text Words(RectTransform area, float y, float high, float most) { var text = LabUI.Text(area, "", most, UiTokens.Ink); SchoolPick.Style(text, 14, most); text.raycastTarget = false; var r = text.rectTransform; r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.sizeDelta = new Vector2(226, high); r.anchoredPosition = new Vector2(0, y); return text; }

        // ------------------------------------------------------------ what to make

        /// <summary>The task of now, or free play when there is none or it was chosen.</summary>
        /// <param name="back">The player has just come to the table: what was left on it still lies there.</param>
        private void Turn(bool back = false)
        {
            task = Work.Now(SchoolWork.Line.Atoms); if (task == null || task.Goal == null) free = true; finish = -1; idle = 0; wish = Mol.None; held = picked = null; laid = Work.steps[0];
            var left = back && Work.left != null && (Work.left.free || !free && Work.left.step == laid) ? AtomBoard.Unpack(Work.left, Room.center) : null; if (left != null) { free = Work.left.free; table = left; }
            else Lay(!free && task.Given != null ? AtomBoard.Of(task.Given) : new AtomBoard());
            Tray(); Aim(); Ui.Clear(scene.Tools);
            if (task?.Goal != null) scene.Tool(free ? "დავალება" : "თავისუფალი", () => { free = !free; Turn(); }, false); scene.Tool("ნაპოვნი " + Work.Finds + "/" + (AtomBoard.Kinds - 1), Album, false);
            if (free) { Say(task == null ? "შეაერთე, რაც გინდა!" : task.Goal == null ? task.Name + ": " + Work.Finds + " / " + task.Finds : "თავისუფალი ცდა", "მოლეკულა მზადაა, როცა ყველა ხელი დაკავებულია."); if (task != null && Work.Ready(SchoolWork.Line.Atoms, Lab) && task.Goal == null) finish = 0.6f; } else Say(task.Name, task.Ask);
            if (left != null) Changed(); // it may have been finished in the moment of leaving
        }
        private int laid;
        /// <summary>What lies on the table stays for the next time, unless its task is done.</summary>
        private void Keep() { Work.left = !free && laid != Work.steps[0] ? new AtomBoard.Left() : table.Pack(Room.center); Work.left.step = laid; Work.left.free = free; GameSaveManager.Instance.Commit(); }
        /// <summary>A new board: the pieces lie in the middle of the cloth.</summary>
        private void Lay(AtomBoard next)
        {
            foreach (var view in views.Values) Destroy(view.Root.gameObject); foreach (var link in links.Values) { Destroy(link.Root.gameObject); Destroy(link.Pad.gameObject); } views.Clear(); links.Clear(); table = next; if (table.Atoms.Count == 0) return; float middle = 0; foreach (var one in table.Atoms) middle += one.At.x; middle /= table.Atoms.Count; foreach (var one in table.Atoms) one.At += new Vector2(Room.center.x - middle, 0); for (int i = 0; i < 60; i++) table.Step(Room);
        }
        private void Tray()
        {
            Ui.Clear(scene.Tray); tiles.Clear();
            if (free || task.Given == null) foreach (var kind in Work.Atoms)
            {
                var one = kind; tiles[one] = SaltBench.Tile(scene, AtomBoard.Name(one), SchoolArt.Ball(one), Color.white, () => New(one, FreeSpot()), e => { var at = At(e); if (Room.Contains(at)) New(one, at); }, _ => idle = 0);
            }
            var again = SaltBench.Tile(scene, free || task.Given == null ? "გასუფთავება" : "თავიდან", GlassArt.Sink, Color.white, () => { if (finish >= 0) return; Lay(!free && task.Given != null ? AtomBoard.Of(task.Given) : new AtomBoard()); if (Audible) AmbientAudio.Instance?.SetDown(0.8f); idle = 0; }, _ => { }, _ => { }); again.name = "თავიდან";
        }
        private void Aim()
        {
            Ui.Clear(picture); if (free)
            {
                for (int i = 1; i < AtomBoard.Kinds && wish == Mol.None; i++) if (!Work.found[i] && Array.TrueForAll(AtomBoard.Of((Mol)i).Atoms.ToArray(), a => Array.IndexOf(Work.Atoms, a.Kind) >= 0)) wish = (Mol)i;
                goalName.text = wish == Mol.None ? "<b>ყველა ნაპოვნია!</b>" : "<b>სცადე: " + SchoolWork.Name(wish) + "</b>\n" + SchoolWork.Formula(wish); goalWords.text = wish == Mol.None ? "ახალ-ახალი ფორმები მაინც სცადე." : "ან ააწყვე, რაც მოგაფიქრდება."; goalMore.text = "ნაპოვნი: " + Work.Finds + " / " + (AtomBoard.Kinds - 1); if (wish != Mol.None) Draw(new[] { wish }); return;
            }
            goalName.text = "<b>" + task.Name + "</b>\n" + Formula(task.Given, task.Goal); goalWords.text = task.Tip ?? (task.Given != null ? "სხვა ატომი არ გჭირდება: გადაალაგე!" : "ასეთი ააწყვე!"); var opens = SchoolWork.Opens(SchoolWork.Line.Atoms, Work.steps[0]); goalMore.text = "დავალება " + (Work.steps[0] + 1) + "/" + SchoolWork.Lines[0].Length + " · <b>+" + task.Pay + "</b>" + (opens != Recipe.None ? "\nხსნის რეცეპტს: <b>" + GlassGuide.Name(opens) + "</b>" : ""); Draw(task.Goal);
            void Draw(Mol[] mols)
            {
                var small = AtomBoard.Of(mols); for (int i = 0; i < 400; i++) small.Step(new Rect(-1000, -300, 3000, 600)); Vector2 low = Vector2.one * 9999, high = -low; foreach (var one in small.Atoms) { low = Vector2.Min(low, one.At - Vector2.one * AtomBoard.Radius(one.Kind)); high = Vector2.Max(high, one.At + Vector2.one * AtomBoard.Radius(one.Kind)); }
                float k = Mathf.Min(0.72f, 222 / (high.x - low.x), 146 / (high.y - low.y)); Vector2 Put(Vector2 at) => (at - (low + high) / 2) * k;
                foreach (var bond in small.Bonds) for (int b = 0; b < bond.N; b++) Bar(ReactionWorkbench.Rect(picture, "ხელი", Vector2.zero, Vector2.one, new Color32(120, 84, 62, 255)).rectTransform, Put(bond.A.At), Put(bond.B.At), (b - (bond.N - 1) / 2f) * 13 * k, 7 * k); foreach (var one in small.Atoms) ReactionWorkbench.Rect(picture, "ატომი", Put(one.At), Vector2.one * AtomBoard.Radius(one.Kind) * 2 * k, Color.white, SchoolArt.Ball(one.Kind));
            }
        }
        private static string Formula(Mol[] from, Mol[] to)
        {
            string Side(Mol[] mols) { string text = ""; for (int i = 0; i < mols.Length; i++) { if (Array.IndexOf(mols, mols[i]) < i) continue; int n = Array.FindAll(mols, m => m == mols[i]).Length; text += (text == "" ? "" : " + ") + (n > 1 ? n + " " : "") + SchoolWork.Formula(mols[i]); } return text; } return from == null ? Side(to) : Side(from) + " → " + Side(to);
        }
        private static void Bar(RectTransform bar, Vector2 a, Vector2 b, float aside, float thick) { var way = b - a; var across = new Vector2(-way.y, way.x).normalized; bar.anchoredPosition = (a + b) / 2 + across * aside; bar.sizeDelta = new Vector2(way.magnitude, thick); bar.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg); }

        /// <summary>The molecules found so far, and room for the others.</summary>
        private void Album()
        {
            var window = LabUI.Window("ნაპოვნი მოლეკულები", 1160, 690); HorizontalLayoutGroup row = null;
            for (int i = 1; i < AtomBoard.Kinds; i++)
            {
                if ((i - 1) % 3 == 0) { row = LabUI.Row(window.Body, "მოლეკულები", 10); row.childForceExpandWidth = true; LabUI.Size(row.gameObject, 94); } var mol = (Mol)i; bool got = Work.found[i]; var card = LabUI.Panel(row.transform, "მოლეკულა", got ? UiTokens.Paper : new Color32(226, 216, 196, 255)); LabUI.Size(card.gameObject, 100, 0, 1); var text = LabUI.Text(card.transform, "", 24, UiTokens.Ink); SchoolPick.Style(text, 14, 24); LabUI.Fill(text.rectTransform, 10);
                text.text = got ? "<b>" + SchoolWork.Name(mol) + "</b> · " + SchoolWork.Formula(mol) + "\n<size=78%>" + SchoolWork.About(mol) + "</size>" : "<b>?</b> · " + SchoolWork.Formula(mol);
            }
        }

        // ------------------------------------------------------------ hands on

        private Vector2 At(PointerEventData e) => RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var local) ? local : Vector2.one * 9999;
        private Vector2 FreeSpot() { for (int i = 0; i < 30; i++) { var at = Room.center + new Vector2(Mathf.Cos(i * 2.4f), Mathf.Sin(i * 2.4f) * 0.55f) * (i * 17); if (Room.Contains(at) && !table.Atoms.Exists(a => Vector2.Distance(a.At, at) < 105)) return at; } return Room.center; }
        private void New(Atom kind, Vector2 at)
        {
            idle = 0; if (finish >= 0) return; if (table.Atoms.Count >= AtomBoard.Most) { Say("მაგიდა სავსეა", "ზედმეტი ატომი გვერდზე გაიტანე."); return; } var one = table.Add(kind, at); if (Audible) AmbientAudio.Instance?.SetDown(1.2f); Meet(one);
        }
        /// <summary>The nearest one it can hold on to, or null.</summary>
        private AtomBoard.One Near(AtomBoard.One one) { AtomBoard.One best = null; float least = 9999; foreach (var other in table.Atoms) { float d = Vector2.Distance(one.At, other.At) - AtomBoard.Radius(one.Kind) - AtomBoard.Radius(other.Kind); if (d < Reach && d < least && table.CanJoin(one, other)) { best = other; least = d; } } return best; }
        private void Meet(AtomBoard.One one) { var other = Near(one); if (other != null) Join(one, other); }
        private void Join(AtomBoard.One one, AtomBoard.One other)
        {
            if (!table.Join(one, other)) return; if (Audible) AmbientAudio.Instance?.Clink(1.2f + 0.1f * table.Bonds.Count);
            if (table.Free(one) > 0 && table.Free(other) > 0) Say("ერთი ხელით უკვე უჭირავთ", "ორივეს კიდევ აქვს თავისუფალი ხელი. „+“-ს შეეხე და ორმაგი კავშირი გახდება!"); Changed();
        }
        /// <summary>One atom tapped after another: they take hands, or one hand more when they hold on already.</summary>
        private void Pick(AtomBoard.One one)
        {
            idle = 0; if (finish >= 0) return; var first = picked; picked = null; if (first == one) return;
            if (first == null || !table.Atoms.Contains(first)) { picked = one; Say(AtomBoard.Name(one.Kind) + " · " + one.Kind, "ხელი აქვს: " + AtomBoard.Hands(one.Kind) + ". თავისუფალია: " + table.Free(one) + ". ახლა მეორე ატომს შეეხე!"); return; }
            var bond = table.Between(first, one); if (bond != null) { if (table.Free(first) > 0 && table.Free(one) > 0) Tap(bond); else Say("თავისუფალი ხელი აღარ არის", "კავშირს შეეხე, თუ გინდა, რომ გაუშვან."); return; }
            if (table.CanJoin(first, one)) { Join(first, one); return; }
            var full = table.Free(first) <= 0 ? first : table.Free(one) <= 0 ? one : null; Say(full == null ? "უკვე ერთად არიან" : AtomBoard.Name(full.Kind) + ": ყველა ხელი დაკავებულია", full == null ? "ერთ მოლეკულაში წრე აქ არ იკვრება." : "ჯერ კავშირს შეეხე, რომ ხელი გაუთავისუფლდეს.");
        }
        private void Drop(AtomBoard.One one)
        {
            one.Held = false; held = null; idle = 0; if (!table.Atoms.Contains(one)) return;
            if (!Room.Contains(one.At)) { if (!free && task.Given != null) Say("ატომები არ იკარგება!", "ამ დავალებაში ყველა ატომი გჭირდება."); else { table.Remove(one); if (Audible) AmbientAudio.Instance?.SetDown(0.8f); Changed(); return; } } Meet(one);
        }
        private void Tap(AtomBoard.Bond bond) { idle = 0; if (finish >= 0) return; bool more = table.Tap(bond); if (Audible) AmbientAudio.Instance?.Clink(more ? 1.5f + 0.2f * bond.N : 0.7f); Changed(); }

        /// <summary>After every change: what has come out, and is the task done?</summary>
        private void Changed()
        {
            foreach (var group in table.Groups())
            {
                if (!table.Full(group)) continue; var mol = table.Known(group); if (mol == Mol.None) { Say("ყველა ხელი დაკავებულია!", "ასეთი მოლეკულა ჩვენს წიგნში არ არის. სხვანაირადაც სცადე!"); continue; } bool fresh = !Work.found[(int)mol]; if (!fresh) continue;
                Work.found[(int)mol] = true; GameSaveManager.Instance.Commit(); Say("ახალი მოლეკულა: " + SchoolWork.Name(mol) + "!", SchoolWork.About(mol)); if (views.TryGetValue(group[0], out var view)) Juice.Sparkle(view.Root, 12); if (Audible) AmbientAudio.Instance?.Sparkle(); if (scene.Tools.childCount > 0) scene.Tools.GetChild(scene.Tools.childCount - 1).GetComponentInChildren<TMP_Text>().text = "ნაპოვნი " + Work.Finds + "/" + (AtomBoard.Kinds - 1); if (free && wish == mol) { wish = Mol.None; Aim(); } else if (free) goalMore.text = "ნაპოვნი: " + Work.Finds + " / " + (AtomBoard.Kinds - 1);
            }
            if (task == null || finish >= 0) return; if (free ? task.Goal == null && Work.Ready(SchoolWork.Line.Atoms, Lab) : Array.TrueForAll(task.Goal, m => table.Count(m) >= Array.FindAll(task.Goal, x => x == m).Length)) { finish = 2.4f; guide.Say(null); }
        }
        private void Done()
        {
            finish = -1; int step = Work.steps[0]; var done = Work.Finish(SchoolWork.Line.Atoms, Lab, ref Data.chemCoins, true); if (done == null) return; Work.Worked(SchoolWork.Line.Atoms, Data.saltLab.day); SchoolHouse.Kept(done.Pay); var opens = SchoolWork.Opens(SchoolWork.Line.Atoms, step); Juice.Sparkle(board, 14);
            string more = opens != Recipe.None ? "\n\n<b>სახლის წიგნში ახალი რეცეპტია: " + GlassGuide.Name(opens) + "!</b>" : ""; if (Work.steps[0] == 1) more += "\n\n<b>უჯრაში ახალი ატომი გაჩნდა: ნახშირბადი!</b>"; if (Work.steps[0] == 6) more += "\n\n<b>უჯრაში ახალი ატომებია: აზოტი და ქლორი!</b>";
            bool last = Work.Now(SchoolWork.Line.Atoms) == null; if (!last && Work.Tired(Data.saltLab.day)) { more += "\n\nდღეს ბევრი გააკეთე: <b>" + Work.steps[0] + "/" + SchoolWork.Lines[0].Length + "</b>. დანარჩენი ხვალაც დაგელოდება."; var card = CompletionCard.Show(done.Name + ": მზადაა! +" + done.Pay, done.Thanks + more, "დღეს კმარა", () => { if (Current == this) Close(); }, "შემდეგი", () => { if (Current == this) { free = false; Turn(); } }); var row = card.Body.GetChild(card.Body.childCount - 1); row.GetChild(0).SetAsLastSibling(); /* "next" keeps its place */ return; }
            CompletionCard.Show(done.Name + ": მზადაა! +" + done.Pay, done.Thanks + more, last ? "ყოჩაღ მე!" : "შემდეგი", () => { if (Current == this) { free = false; Turn(); } }, last ? null : "კმარა", last ? (Action)null : () => { if (Current == this) Close(); });
        }

        private void Say(string head, string why) { scene.Headline.color = LabUI.Green; scene.Headline.text = head; scene.Detail.text = why; }

        // ------------------------------------------------------------ every frame

        private void Update()
        {
            var area = scene.Stage.rect; float k = Mathf.Min(area.width / Size.x, area.height / Size.y); board.localScale = Vector3.one * k; Fit(area.size, k); float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            table.Step(Room, Mathf.Clamp(dt * 14, 0.05f, 0.4f)); Draw(); if (finish >= 0 && !CompletionCard.IsOpen && (finish -= dt) < 0) { Done(); return; } if (CompletionCard.IsOpen || held != null) { idle = 0; guide.Say(null); return; } idle += dt; Teach();
        }
        private void Teach()
        {
            float patience = free ? 14 : Work.steps[0] == 0 ? 0.8f : Work.steps[0] == 1 ? 1.5f : 5; if (finish >= 0 || Goal == null || idle < patience) { guide.Say(null); return; }
            var move = table.Next(Goal); switch (move.Act)
            {
                case AtomBoard.Act.Take: aim.anchoredPosition = FreeSpot(); guide.Say("აიღე " + AtomBoard.Name(move.Kind) + " და მაგიდაზე დადე.", Tile(move.Kind), aim); break;
                case AtomBoard.Act.Join: guide.Say("მიაახლოვე, ან ჯერ ერთს შეეხე და მერე მეორეს: ხელს ჩაჰკიდებენ!", views[move.A].Root, views[move.B].Root); break;
                case AtomBoard.Act.More: guide.Say("ორივეს კიდევ აქვს თავისუფალი ხელი! „+“-ს შეეხე: ორმაგი კავშირი გახდება.", links[move.Bond].Pad); break;
                case AtomBoard.Act.Cut: guide.Say(table.Free(move.Bond.A) > 0 && table.Free(move.Bond.B) > 0 ? "აქ სხვანაირად გვჭირდება. კავშირს შეეხე, სანამ გაუშვებენ." : "შეეხე კავშირს: ხელს გაუშვებენ.", links[move.Bond].Pad); break;
                case AtomBoard.Act.Away: guide.Say("ეს ატომი ზედმეტია. უჯრისკენ გაიტანე.", views[move.A].Root, scene.TrayView); break; default: guide.Say(null); break;
            }
        }
        private void Draw()
        {
            foreach (var bond in table.Bonds) if (!links.ContainsKey(bond)) { var link = new Link { Root = (RectTransform)LabUI.Object(board, "კავშირი").transform }; link.Root.anchorMin = link.Root.anchorMax = new Vector2(0.5f, 0.5f); link.Root.sizeDelta = Vector2.one * 58; for (int i = 0; i < 3; i++) link.Bars[i] = ReactionWorkbench.Rect(board, "ხელი", Vector2.zero, Vector2.one, Color.white); var one = bond; link.Pad = (RectTransform)LabUI.Object(board, "კავშირის შეხება").transform; link.Pad.anchorMin = link.Pad.anchorMax = new Vector2(0.5f, 0.5f); link.Pad.sizeDelta = Vector2.one * 48; SaltBench.Tap(link.Pad, () => Tap(one)); link.Pad.GetChild(0).gameObject.AddComponent<RoundTouch>(); link.Plus = ReactionWorkbench.Rect(link.Pad, "კიდევ ერთი ხელი", Vector2.zero, Vector2.one * 36, UiTokens.Gold, ReactionWorkbench.Disc); link.Plus.raycastTarget = false; var plus = SaltBench.Label("+", new Vector2(0, 1), 32, link.Plus.rectTransform); plus.color = UiTokens.Ink; plus.fontStyle = FontStyles.Bold; plus.raycastTarget = false; plus.rectTransform.sizeDelta = Vector2.one * 36; links[bond] = link; raised = true; for (int i = 0; i < 3; i++) link.Bars[i].transform.SetParent(link.Root, true); }
            foreach (var one in table.Atoms) if (!views.ContainsKey(one)) { views[one] = Make(one); raised = true; } List<AtomBoard.One> gone = null; foreach (var one in views.Keys) if (!table.Atoms.Contains(one)) (gone ??= new List<AtomBoard.One>()).Add(one); if (gone != null) foreach (var one in gone) { Destroy(views[one].Root.gameObject); views.Remove(one); }
            List<AtomBoard.Bond> cut = null; foreach (var bond in links.Keys) if (!table.Bonds.Contains(bond)) (cut ??= new List<AtomBoard.Bond>()).Add(bond); if (cut != null) foreach (var bond in cut) { Destroy(links[bond].Root.gameObject); Destroy(links[bond].Pad.gameObject); links.Remove(bond); } if (raised) foreach (var link in links.Values) link.Pad.SetAsLastSibling(); raised = false; // a bond is touched before the atoms beside it
            var near = held != null ? Near(held) : null; float pulse = Juice.Calm ? 0.6f : 0.55f + 0.25f * Mathf.Sin(Time.unscaledTime * 7);
            foreach (var (bond, link) in links) { var mid = (bond.A.At + bond.B.At) / 2; link.Root.anchoredPosition = mid; link.Pad.anchoredPosition = mid + (bond.B.At - bond.A.At).normalized * ((AtomBoard.Radius(bond.A.Kind) - AtomBoard.Radius(bond.B.Kind)) / 2); /* between their edges */ bool room = finish < 0 && table.Free(bond.A) > 0 && table.Free(bond.B) > 0; if (link.Plus.gameObject.activeSelf != room) link.Plus.gameObject.SetActive(room); if (room) link.Plus.transform.localScale = Vector3.one * (Juice.Calm ? 1 : 1 + 0.1f * Mathf.Sin(Time.unscaledTime * 5)); for (int i = 0; i < 3; i++) { bool on = i < bond.N; link.Bars[i].enabled = on; if (!on) continue; Bar(link.Bars[i].rectTransform, bond.A.At - mid, bond.B.At - mid, (i - (bond.N - 1) / 2f) * 15, 9); link.Bars[i].color = new Color32(250, 226, 168, 255); } link.Root.SetSiblingIndex(aim.GetSiblingIndex()); }
            foreach (var (one, view) in views)
            {
                view.Root.anchoredPosition = one.At; view.Halo.color = near == one || picked == one ? new Color(1, 0.86f, 0.4f, pulse) : Color.clear; int free = table.Free(one); var used = new List<float>(); foreach (var bond in table.Bonds) if (bond.Has(one)) { var way = bond.Other(one).At - one.At; used.Add(Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg); }
                for (int h = 0; h < 4; h++)
                {
                    view.Hands[h].enabled = h < free; if (h >= free) continue; float angle = 35 + h * 90; if (used.Count > 0) { used.Sort(); float widest = -1; for (int i = 0; i < used.Count; i++) { float gap = i + 1 < used.Count ? used[i + 1] - used[i] : used[0] + 360 - used[i]; if (gap > widest) { widest = gap; angle = used[i] + gap / 2; } } } used.Add(Mathf.Repeat(angle + 180, 360) - 180);
                    float far = AtomBoard.Radius(one.Kind) + 9 + (Juice.Calm ? 0 : 3 * Mathf.Sin(Time.unscaledTime * 4 + h * 1.7f)); view.Hands[h].rectTransform.anchoredPosition = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)) * far;
                }
            }
            int n = 0; foreach (var group in table.Groups()) { if (n >= names.Length) break; var mol = table.Known(group); if (mol == Mol.None) continue; float low = 9999, x = 0; foreach (var one in group) { low = Mathf.Min(low, one.At.y - AtomBoard.Radius(one.Kind)); x += one.At.x; } names[n].text = SchoolWork.Name(mol) + " " + SchoolWork.Formula(mol); names[n].rectTransform.anchoredPosition = new Vector2(x / group.Count, Mathf.Max(Room.yMin + 14, low - 18)); names[n].transform.SetAsLastSibling(); n++; } for (; n < names.Length; n++) names[n].text = "";
        }
        private View Make(AtomBoard.One one)
        {
            float r = AtomBoard.Radius(one.Kind); var view = new View { Root = (RectTransform)LabUI.Object(board, "ატომი " + one.Kind, typeof(Image)).transform }; view.Root.anchorMin = view.Root.anchorMax = new Vector2(0.5f, 0.5f); view.Root.sizeDelta = Vector2.one * (r * 2 + 16); view.Root.GetComponent<Image>().color = Color.clear; view.Root.gameObject.AddComponent<RoundTouch>();
            view.Halo = ReactionWorkbench.Rect(view.Root, "სად", Vector2.zero, Vector2.one * r * 4, Color.clear, DecorArt.Soft()); for (int h = 0; h < 4; h++) view.Hands[h] = ReactionWorkbench.Rect(view.Root, "ხელი", Vector2.zero, Vector2.one * 24, Color.white, SchoolArt.Hand(one.Kind)); ReactionWorkbench.Rect(view.Root, "ბურთი", Vector2.zero, Vector2.one * r * 2, Color.white, SchoolArt.Ball(one.Kind));
            var letter = SaltBench.Label(one.Kind.ToString(), new Vector2(0, -1), one.Kind == Atom.H ? 28 : 34, view.Root); letter.fontStyle = FontStyles.Bold; letter.color = SchoolArt.Letter(one.Kind); letter.raycastTarget = false; letter.rectTransform.sizeDelta = Vector2.one * r * 2;
            GlassHand.On(view.Root.gameObject, e => { if (finish >= 0) return; picked = null; held = one; one.Held = true; idle = 0; view.Root.SetAsLastSibling(); raised = true; if (Audible) AmbientAudio.Instance?.Drop(1.3f); }, e => { if (one.Held) one.At = At(e); }, e => { if (one.Held) Drop(one); }, () => Pick(one));
            return view;
        }
    }
}
