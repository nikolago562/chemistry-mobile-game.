using System;
using System.Collections.Generic;
using System.Linq;
using ChemistryGame;
using TMPro;
using UnityEditor;
using UnityEngine;
using Todo = ChemistryGame.AtomBoard.Act;
using Atom = ChemistryGame.AtomBoard.Atom;
using Line = ChemistryGame.SchoolWork.Line;
using Mol = ChemistryGame.AtomBoard.Mol;
using Piece = ChemistryGame.GlassTable.Piece;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Where = ChemistryGame.SaltLead.Spot;

/// <summary>Phase 9.5: the school's atom table, flame instrument, task board, hall and yard, and the two recipes it opens.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check school atoms")]
    public static void RunAtoms() => Run(folder => Record("atoms", AtomTable(folder), folder));
    [MenuItem("Chemistry Lab/Check school flames, hall and yard")]
    public static void RunSchoolPlaces() => Run(folder => Record("school-places", SchoolPlaces(folder), folder));
    [MenuItem("Chemistry Lab/Check oxygen and hot ice")]
    public static void RunTaught() => Run(folder => Record("taught", Taught(folder), folder));
    public static string SchoolRulesOnly() { trace = new System.Text.StringBuilder(); try { SchoolRules(); return "PASS\n" + trace; } catch (Exception e) { return "FAIL " + e.Message + "\n" + trace; } }

    private static SchoolWork Work => Compact.school;
    private static AtomBench Atoms => AtomBench.Current;
    private static FlameBench Flames => FlameBench.Current;

    /// <summary>Does what the teacher would show until the goal lies there; -1 when it never does.</summary>
    private static int Follow(AtomBoard t, Mol[] goal, out int taken, out int away)
    {
        taken = away = 0; for (int i = 0; i < 80; i++)
        {
            var move = t.Next(goal); switch (move.Act) { case Todo.Done: return i; case Todo.Take: t.Add(move.Kind, Vector2.zero); taken++; break; case Todo.Join: if (!t.Join(move.A, move.B)) return -2; break; case Todo.More: if (!t.Tap(move.Bond)) return -3; break; case Todo.Cut: t.Tap(move.Bond); break; case Todo.Away: t.Remove(move.A); away++; break; }
        }
        return -1;
    }

    private static void SchoolRules()
    {
        // Every molecule is itself and no other, all hands are used, and it can be built from nothing.
        var signs = new HashSet<string>(); for (int i = 1; i < AtomBoard.Kinds; i++) { var mol = (Mol)i; var t = AtomBoard.Of(mol); Ensure(t.Groups().Count == 1 && t.Full(t.Atoms.ToList()) && t.Known(t.Atoms.ToList()) == mol && signs.Add(t.Sign(t.Atoms.ToList())), mol + " is itself"); Ensure(SchoolWork.Name(mol) != "" && SchoolWork.Formula(mol) != "" && SchoolWork.About(mol) != "", mol + " has words"); var from = new AtomBoard(); int n = Follow(from, new[] { mol }, out _, out _); Ensure(n > 0 && from.Count(mol) == 1, mol + " can be built: " + n); }
        // Tasks that only rearrange have the same atoms before and after, also from any muddle in between.
        var random = new System.Random(5); int longest = 0; foreach (var task in SchoolWork.Lines[0].Where(k => k.Goal != null)) for (int seed = 0; seed < 60; seed++)
        {
            var t = task.Given != null ? AtomBoard.Of(task.Given) : new AtomBoard(); var kinds = task.Goal.Max(m => (int)AtomBoard.Of(m).Atoms.Max(a => a.Kind)); if (task.Given != null) Ensure(string.Join("", t.Atoms.Select(a => a.Kind).OrderBy(k => k)) == string.Join("", AtomBoard.Of(task.Goal).Atoms.Select(a => a.Kind).OrderBy(k => k)), task.Name + " keeps every atom");
            for (int k = 0; k < seed / 3; k++) { if (task.Given == null && t.Atoms.Count < AtomBoard.Most && random.Next(3) == 0) t.Add((Atom)random.Next(kinds + 1), Vector2.zero); else if (t.Bonds.Count > 0 && random.Next(3) == 0) t.Tap(t.Bonds[random.Next(t.Bonds.Count)]); else if (t.Atoms.Count > 1) t.Join(t.Atoms[random.Next(t.Atoms.Count)], t.Atoms[random.Next(t.Atoms.Count)]); }
            int n = Follow(t, task.Goal, out int taken, out int away); Ensure(n >= 0, task.Name + " from muddle " + seed + ": " + n); Ensure(task.Given == null || taken + away == 0, task.Name + " needs no other atom"); longest = Mathf.Max(longest, n);
        }
        Note("atom tasks from 60 muddles each, at most " + longest + " moves");
        // Oxygen joined O-O-O or with a free hand is not a molecule of the book.
        var three = new AtomBoard(); var a1 = three.Add(Atom.O, Vector2.zero); var a2 = three.Add(Atom.O, Vector2.zero); three.Join(a1, a2); Ensure(three.Known(three.Group(a1)) == Mol.None && three.Tap(three.Between(a1, a2)) && three.Known(three.Group(a1)) == Mol.Oxygen && !three.Tap(three.Between(a1, a2)) && three.Bonds.Count == 0, "Two hands make oxygen, a third tap lets go");
        // The tray has what each task needs.
        for (int step = 0; step < 7; step++) { var w = new SchoolWork(); w.steps[0] = step; var need = SchoolWork.Lines[0][step]; if (need.Given == null) Ensure(AtomBoard.Of(need.Goal).Atoms.All(x => w.Atoms.Contains(x.Kind)), need.Name + " can be made with the tray"); }
        // A whole run of the three lines, and what they open.
        var lab = new GlassLab(); lab.Settle(); var work = lab.school; int coins = 0; for (int i = 1; i < lab.points.Length; i++) lab.points[i] = 0; lab.points[1] = lab.points[2] = lab.points[3] = 2; Ensure(!lab.Knows(Recipe.Oxygen) && !lab.Knows(Recipe.HotIce), "Taught at school only");
        for (int i = 0; i < 7; i++) { Ensure(work.Finish(Line.Atoms, lab, ref coins) == null, "Not by itself"); Ensure(work.Finish(Line.Atoms, lab, ref coins, true) != null, "Shown"); Ensure(lab.Knows(Recipe.Oxygen) == i >= SchoolWork.OxygenStep && lab.Knows(Recipe.HotIce) == i >= SchoolWork.IceStep, "Recipes open at their step " + i); }
        for (int i = 1; i <= 12; i++) { Ensure(!work.Ready(Line.Atoms, lab), "Not yet"); work.found[i] = true; } Ensure(work.Finish(Line.Atoms, lab, ref coins) != null && work.Now(Line.Atoms) == null, "The collection");
        work.burnt[0] = work.burnt[1] = work.burnt[2] = true; Ensure(work.Burnt(false) == 2 && !work.Ready(Line.Flames, lab), "Two yellows are one colour"); Ensure(!work.SampleOpen(1), "No sample before the first task"); work.burnt[3] = true; Ensure(work.Finish(Line.Flames, lab, ref coins) != null, "Three colours"); for (int i = 0; i < 7; i++) work.burnt[i] = true; Ensure(work.Finish(Line.Flames, lab, ref coins) != null, "All jars");
        for (int day = 1; day < 40; day++) { var three_ = work.Guesses(day); string right = SchoolWork.Salts[work.Sample(day)].Metal; Ensure(three_.Length == 3 && three_.Distinct().Count() == 3 && three_.Contains(right) && right != SchoolWork.Salts[work.Sample(day + 1)].Metal, "Sample of day " + day + ": " + right); Ensure(!work.Guess(three_.First(m => m != right), day, ref coins) && work.Guess(right, day, ref coins) && !work.Guess(right, day, ref coins), "Once a day"); } Ensure(work.Finish(Line.Flames, lab, ref coins) != null && work.Now(Line.Flames) == null, "The detective");
        foreach (var task in SchoolWork.Lines[2]) { Ensure(!work.Ready(Line.Bring, lab), "Nothing yet"); lab.stock[(int)task.Want] = task.Count; Ensure(task.Pay > GlassLab.Worth(task.Want) * task.Count, task.Name + " pays more than the box"); Ensure(work.Finish(Line.Bring, lab, ref coins) == task && lab.stock[(int)task.Want] == 0, task.Name); }
        // The hall and the yard: once a day, seen the next morning.
        lab.stock[2] = 3; Ensure(work.Show(0, Recipe.PureWater, lab, 5) && !work.Show(0, Recipe.PureWater, lab, 5) && work.Show(1, Recipe.PureWater, lab, 5) && lab.stock[2] == 1, "On show"); int once = work.Tips; Ensure(work.Collect(5, ref coins) == 0 && work.Collect(6, ref coins) == once && work.Collect(6, ref coins) == 0 && work.Collect(7, ref coins) == once && work.Unshow(1, lab) && work.Tips == once && lab.stock[2] == 2, "Tips each morning, doubles count once");
        Ensure(SchoolWork.Questions.All(q => q.Answers.Length == 3 && q.Right is >= 0 and < 3 && q.Why != ""), "Questions"); Ensure(work.Answer(work.Today.Right, 5, ref coins) && !work.AskOpen(5) && work.AskOpen(6) && !work.Answer((work.Today.Right + 1) % 3, 6, ref coins), "A question a day");
        lab.stock[3] = 1; Ensure(work.Fly(Recipe.Gas, true, lab, 5, ref coins) > GlassLab.Worth(Recipe.Gas) && lab.stock[3] == 0 && work.Fly(Recipe.Gas, true, lab, 5, ref coins) == 0, "A balloon a day"); int[] pays = new int[3]; for (int i = 0; i < 3; i++) { int want = work.Wanted; Ensure(want is >= 1 and <= 3 && work.Water(want, 10 + i) && work.Pick(10 + i, ref coins) == 0, "Not on the same day"); pays[i] = work.Pick(11 + i, ref coins); Ensure(pays[i] == 24 && work.Wanted != want, "The wanted colour, then another one"); }
        for (int i = 0; i < 6; i++) { var trial = work.Trying; Ensure(trial.Rust.Count(r => r == 2) == 1, "One rusts most"); Ensure(work.Bet(Array.IndexOf(trial.Rust, 2), 20 + i) && work.Look(20 + i, out _, ref coins) == 0 && work.Look(21 + i, out bool good, ref coins) > 0 && good, "Nails"); }
        // Saved and read again, also from a save without a school.
        var again = JsonUtility.FromJson<GlassLab>(JsonUtility.ToJson(lab)); again.Settle(); Ensure(again.school.steps.SequenceEqual(work.steps) && again.school.Finds == work.Finds && again.school.guess == -1, "Saved"); var old = JsonUtility.FromJson<GlassLab>("{\"stock\":[0,2,1,3]}"); old.Settle(); Ensure(old.school != null && old.school.guess == -1 && old.school.steps.Length == 3, "A 9.4 save"); Note($"school rules done, {coins} coins from all of it");
        // The two tables take turns by the day, and two atom tasks are enough for one.
        var empty = new GlassLab(); empty.Settle(); var pace = new SchoolWork { seen = true }; pace.Settle(); Ensure(pace.Next(empty, 1, SchoolHouse.Area).at == Where.Atoms, "Atoms first"); pace.steps[0] = 1; pace.Worked(Line.Atoms, 1); Ensure(pace.Next(empty, 1, SchoolHouse.Area).at == Where.Atoms && !pace.Tired(1), "A second one"); pace.steps[0] = 2; pace.Worked(Line.Atoms, 1); Ensure(pace.Tired(1) && !pace.Tired(2) && pace.Next(empty, 1, SchoolHouse.Area).at is not (Where.Atoms or Where.Flames), "Then something else: " + pace.Next(empty, 1, SchoolHouse.Area).at);
        Ensure(pace.Next(empty, 2, SchoolHouse.Area).at == Where.Flames, "The flame on the next day"); pace.steps[1] = 1; pace.burnt[0] = pace.burnt[2] = pace.burnt[3] = true; pace.Worked(Line.Flames, 2); Ensure(pace.Next(empty, 3, SchoolHouse.Area).at == Where.Atoms, "And atoms again: " + pace.Next(empty, 3, SchoolHouse.Area).at);
        // Everybody has something to tell of what they got.
        Ensure(GlassLab.Told && GlassLab.Orders.All(o => GlassLab.After(o).Length > 10), "What came of every order"); var kind = new GlassLab(); kind.Settle(); kind.guest = 1; kind.stock[2] = 1; int none = 0; Ensure(!kind.Helped(GlassLab.Orders[0]) && kind.Give(ref none) && kind.Helped(GlassLab.Orders[0]) && kind.LastFor("mariam") == GlassLab.Orders[0] && kind.LastFor("nika") == null, "Remembered");
        // Each room has at least three things to do, now or on another day.
        foreach (string room in new[] { SchoolHouse.Area, "hallway", SchoolAreas.Courtyard }) { var things = Enum.GetValues(typeof(Where)).Cast<Where>().Where(s => s >= Where.Tasks && SchoolWork.Room(s) == room).ToArray(); Note(room + ": " + string.Join(", ", things)); Ensure(things.Length + (room == "hallway" ? 1 : 0) >= 3, "Three reasons for " + room); } // and Nika's lights in the hall
    }

    // ------------------------------------------------------------ with a finger

    private static IEnumerable<float> PressIn(string room, Where at)
    {
        if (Game.Areas.Current != room) { Game.Areas.Move(room); yield return 1.3f; } Game.player.GetComponent<Rigidbody2D>().position = Game.Areas.Room(room).TransformPoint(SchoolHouse.Use(at)); yield return 0.5f; Ensure(TouchControls.Instance.Action != null, "A button at " + at); TouchControls.Instance.Action.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return 0.8f;
    }
    private static IEnumerable<float> Both(string name) { foreach (var _ in Phone(name)) yield return 0.05f; foreach (var _ in Phone(name + "-16x9", 1280)) yield return 0.05f; yield return 0.25f; /* the layout settles after the screen changes its size */ }
    private static void PressText(string words) { var button = LabUI.Root.GetComponentsInChildren<UnityEngine.UI.Button>().LastOrDefault(b => b.GetComponentInChildren<TMP_Text>()?.text == words); Ensure(button != null, "A button saying " + words); button.onClick.Invoke(); }

    private static IEnumerable<float> AtomTable(string folder)
    {
        SchoolRules(); foreach (var w in Known(folder, "atoms")) yield return w; Ensure(!Compact.Knows(Recipe.Oxygen), "Oxygen is taught at school"); Compact.stock[2] = 1; Compact.sold[2] = Mathf.Max(1, Compact.sold[2]); Game.Areas.Move("hallway"); yield return 1.4f; Ensure(Pointer.Instance.At == Where.Tasks, "The way to the board: " + Pointer.Instance.At); foreach (var w in Both("school-hall")) yield return w;
        Game.Areas.Move(SchoolHouse.Area); yield return 1.4f; foreach (var w in Both("school-lab")) yield return w; foreach (var w in PressIn(SchoolHouse.Area, Where.Tasks)) yield return w; Ensure(Work.seen, "The board is seen"); foreach (var w in Both("school-board")) yield return w;
        int coins = Save.Data.chemCoins; Named(SchoolBoard.ButtonName(Line.Bring)).onClick.Invoke(); yield return 0.4f; Ensure(Save.Data.chemCoins == coins + 26 && Compact.stock[2] == 0, "Water for the instrument"); foreach (var _ in Phone("school-board-paid")) yield return 0.05f; Named(SchoolBoard.ButtonName(Line.Atoms)).onClick.Invoke(); yield return 0.6f; Ensure(Atoms != null, "The atom table opens");
        foreach (var w in Until("a first hint", () => Atoms.Hint != null, 4)) yield return w; foreach (var w in Both("atoms-start")) yield return w;
        for (int step = 0; step < 7; step++)
        {
            var task = Atoms.Task; Ensure(task == SchoolWork.Lines[0][step], "Task " + step); Ensure(Atoms.Goals.Contains(task.Name), "The card names the goal"); coins = Save.Data.chemCoins; float from = Time.time; int moves = 0; bool shot = false;
            while (Work.steps[0] == step)
            {
                Ensure(Time.time - from < 60, task.Name + " is done in time: " + Atoms.Next.Act); var move = Atoms.Next; if (!shot && (moves == 3 || move.Act == Todo.Done)) { shot = true; foreach (var w in Both("atoms-task-" + step)) yield return w; } if (move.Act == Todo.Done) { yield return 0.2f; continue; } moves++;
                switch (move.Act)
                {
                    case Todo.Take: int had = Atoms.Table.Atoms.Count; if (moves % 2 == 1) Tap(Atoms.Tile(move.Kind)); else Drag(Atoms.Board, Atoms.Tile(move.Kind), Atoms.Cloth.center + new Vector2(-190 + 76 * (moves % 6), moves % 4 < 2 ? 110 : -110)); yield return 0.25f; Ensure(Atoms.Table.Atoms.Count == had + 1, "An atom lies on the table"); break;
                    case Todo.Join: foreach (var w in Carry(Middle(Atoms.Spot(move.A)), Atoms.Spot(move.B))) yield return w; yield return 0.2f; break; case Todo.Away: foreach (var w in Carry(Middle(Atoms.Spot(move.A)), (RectTransform)LabUI.Root.transform)) yield return w; break; default: Tap(Atoms.Spot(move.Bond)); yield return 0.2f; break;
                }
            }
            yield return 0.4f; Ensure(CompletionCard.IsOpen && Save.Data.chemCoins == coins + task.Pay, task.Name + " is paid"); Note($"  {task.Name}: {moves} moves, {Time.time - from:0} s"); if (step is 0 or 4) foreach (var _ in Phone("atoms-card-" + step)) yield return 0.05f; if (step == SchoolWork.OxygenStep) Ensure(Compact.Knows(Recipe.Oxygen), "Oxygen is open at home"); PressText("შემდეგი"); yield return 0.6f;
        }
        // Free play: a tangle that is in no book, an atom carried off, the album, and too many.
        Ensure(Atoms.Free, "Free play now"); Tap(Atoms.Tile(Atom.N)); yield return 0.3f; foreach (var w in Both("atoms-free")) yield return w; foreach (var w in Carry(Middle(Atoms.Spot(Atoms.Table.Atoms[0])), Atoms.Tile(Atom.H))) yield return w; Ensure(Atoms.Table.Atoms.Count == 0, "Carried off"); PressText("ნაპოვნი " + Work.Finds + "/15"); yield return 0.4f; foreach (var w in Both("atoms-album")) yield return w; LabUI.CloseTop(); yield return 0.3f;
        for (int i = 0; i < 16; i++) { Tap(Atoms.Tile(Atom.O)); yield return 0.06f; } Ensure(Atoms.Table.Atoms.Count == AtomBoard.Most && Atoms.Headline.Contains("სავსეა"), "The table is full: " + Atoms.Table.Atoms.Count); foreach (var _ in Phone("atoms-full")) yield return 0.05f; Tap(Atoms.Tile(Atom.H).parent.GetChild(Atoms.Tile(Atom.H).parent.childCount - 1) as RectTransform); yield return 0.3f; Ensure(Atoms.Table.Atoms.Count == 0, "Cleared"); for (int i = 8; i < 14; i++) Work.found[i] = true;
        LabUI.CloseTop(); yield return 0.5f; foreach (var w in PressIn(SchoolHouse.Area, Where.Atoms)) yield return w; foreach (var w in Until("the collection's card", () => CompletionCard.IsOpen, 6)) yield return w; Ensure(Work.Now(Line.Atoms) == null, "The line is over"); PressText("ყოჩაღ მე!"); yield return 0.5f; foreach (var _ in Phone("atoms-end")) yield return 0.05f; LabUI.CloseTop(); yield return 0.5f; Save.Commit(); Save.Reload(); yield return 2.5f; Ensure(Work.steps[0] == 8 && Compact.Knows(Recipe.HotIce), "Saved"); Note("done");
    }

    private static IEnumerable<float> SchoolPlaces(string folder)
    {
        foreach (var w in Known(folder, "schoolday")) yield return w; Work.seen = true; Work.steps[0] = 6; for (int i = 1; i < Compact.stock.Length; i++) Compact.stock[i] = 2; int Day() => Save.Data.saltLab.day;
        // The flame: dip, burn, rinse, by the teacher's own hints; two things on one loop turn yellow.
        foreach (var w in PressIn(SchoolHouse.Area, Where.Flames)) yield return w; Ensure(Flames != null, "The instrument opens"); foreach (var w in Until("a first hint", () => Flames.Hint != null, 4)) yield return w; foreach (var w in Both("flames-start")) yield return w; int coins = Save.Data.chemCoins;
        IEnumerable<float> Burn(int jar) { if (!Flames.Clean) { Tap(Flames.Water); yield return 0.3f; } foreach (var w in Carry(Middle(Flames.Loop), Flames.Jar(jar))) yield return w; yield return 0.3f; Ensure(Flames.Loaded == jar, "Jar " + jar + " is on the loop: " + Flames.Loaded); foreach (var w in Carry(Middle(Flames.Loop), Flames.Fire)) yield return w; yield return 0.7f; Ensure(Flames.Burning, "It burns"); }
        foreach (int jar in new[] { 0, 2 }) { foreach (var w in Burn(jar)) yield return w; if (jar == 2) foreach (var w in Both("flames-green")) yield return w; foreach (var w in Until("burnt", () => !Flames.Burning, 5)) yield return w; }
        Tap(Flames.Water); yield return 0.3f; Tap(Flames.Jar(0)); yield return 0.2f; Tap(Flames.Jar(3)); yield return 0.2f; Tap(Flames.Fire); yield return 0.5f; Ensure(Flames.Headline.Contains("გაყვითლდა") && !Work.burnt[3], "Everything turns yellow and nothing is learned"); foreach (var _ in Phone("flames-mixed")) yield return 0.05f; foreach (var w in Until("burnt", () => !Flames.Burning, 5)) yield return w;
        foreach (var w in Burn(3)) yield return w; foreach (var w in Until("the first card", () => CompletionCard.IsOpen, 6)) yield return w; Ensure(Save.Data.chemCoins == coins + 14, "Three colours are paid"); foreach (var _ in Phone("flames-card")) yield return 0.05f; PressText("გასაგებია"); yield return 0.5f;
        foreach (int jar in new[] { 1, 4, 5, 6 }) { foreach (var w in Burn(jar)) yield return w; if (jar == 5) foreach (var _ in Phone("flames-red")) yield return 0.05f; if (jar == 6) break; foreach (var w in Until("burnt", () => !Flames.Burning, 5)) yield return w; } foreach (var w in Until("the second card", () => CompletionCard.IsOpen, 6)) yield return w; PressText("გასაგებია"); yield return 0.5f;
        foreach (var w in Burn(FlameBench.Sample)) yield return w; Ensure(Flames.Asks, "It asks for the metal"); foreach (var w in Both("flames-sample")) yield return w; string right = SchoolWork.Salts[Work.Sample(Day())].Metal; Named(Work.Guesses(Day()).First(m => m != right)).onClick.Invoke(); yield return 0.3f; Ensure(Flames.Asks && Work.sampled == 0, "Another try"); coins = Save.Data.chemCoins; Named(right).onClick.Invoke(); yield return 0.4f; Ensure(!Flames.Asks && Work.sampled == 1 && Save.Data.chemCoins == coins + SchoolWork.SamplePay && !Flames.Jar(FlameBench.Sample).gameObject.activeSelf, "The sample is named"); foreach (var _ in Phone("flames-named")) yield return 0.05f; LabUI.CloseTop(); yield return 0.5f;
        // The hall.
        foreach (var w in PressIn("hallway", Where.Quiz)) yield return w; foreach (var w in Both("hall-quiz")) yield return w; coins = Save.Data.chemCoins; Named(Work.Today.Answers[Work.Today.Right]).onClick.Invoke(); yield return 0.4f; Ensure(Save.Data.chemCoins == coins + SchoolWork.AskPay && CompletionCard.IsOpen, "The answer is paid"); PressText("გასაგებია"); yield return 0.4f;
        foreach (var w in PressIn("hallway", Where.Case)) yield return w; foreach (var w in Both("hall-case-empty")) yield return w; foreach (var what in new[] { Recipe.Vitriol, Recipe.Tower, Recipe.Crystals, Recipe.Key }) { if (what == Recipe.Key) { Named(SchoolPick.PlaceName(2)).onClick.Invoke(); yield return 0.4f; } Named(GlassGuide.Name(what)).onClick.Invoke(); yield return 0.4f; } Ensure(Work.shown.SequenceEqual(new[] { (int)Recipe.Vitriol, (int)Recipe.Tower, (int)Recipe.Key }) && Compact.stock[(int)Recipe.Crystals] == 2, "Three on show, one taken back"); foreach (var good in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Where(r => r.name == "ვიტრინის ნივთი")) Ensure(good.sprite != null && good.sortingOrder > good.transform.parent.Find("ვიტრინა").GetComponent<SpriteRenderer>().sortingOrder, "It can be seen in the glass case"); foreach (var w in Both("hall-case")) yield return w; LabUI.CloseTop(); yield return 0.6f; foreach (var _ in Phone("hall-shown")) yield return 0.05f;
        // The yard.
        Game.Areas.Move(SchoolAreas.Courtyard); yield return 1.4f; foreach (var w in Both("yard")) yield return w; foreach (var w in PressIn(SchoolAreas.Courtyard, Where.Balloon)) yield return w; foreach (var _ in Phone("yard-gases")) yield return 0.05f; Named(GlassGuide.Name(Recipe.Hydrogen)).onClick.Invoke(); yield return 0.4f; foreach (var w in Both("yard-guess")) yield return w; coins = Save.Data.chemCoins; Named("აფრინდება").onClick.Invoke(); yield return 1.6f; foreach (var _ in Phone("yard-balloon")) yield return 0.05f; foreach (var w in Until("it is away", () => CompletionCard.IsOpen, 6)) yield return w; Ensure(Save.Data.chemCoins == coins + GlassLab.Worth(Recipe.Hydrogen) + 12, "The crowd pays"); foreach (var _ in Phone("yard-up")) yield return 0.05f; PressText("გასაგებია"); yield return 0.4f;
        foreach (var w in PressIn(SchoolAreas.Courtyard, Where.Bush)) yield return w; foreach (var _ in Phone("yard-waters")) yield return 0.05f; int wanted = Work.Wanted; Named(SchoolWork.Waters[wanted]).onClick.Invoke(); yield return 0.4f; Ensure(Work.watered == wanted, "Watered"); foreach (var w in PressIn(SchoolAreas.Courtyard, Where.Nails)) yield return w; foreach (var _ in Phone("yard-nails")) yield return 0.05f; Named(Work.Trying.Nails[2]).onClick.Invoke(); yield return 0.4f; Ensure(Work.guess == 2, "Set up");
        foreach (string id in SaltFriends.Ids) { var (room, at) = SchoolHouse.Place(id); Ensure(SchoolHouse.Says(id).All(s => !string.IsNullOrEmpty(s)), id + " says something"); var own = SchoolHouse.Chats(id); Ensure(own.Length >= 3 && own.Distinct().Count() == own.Length, id + " has words of their own"); }
        // The next morning.
        Save.Data.saltLab.day++; yield return 1; foreach (var _ in Phone("yard-morning")) yield return 0.05f; coins = Save.Data.chemCoins; foreach (var w in PressIn(SchoolAreas.Courtyard, Where.Bush)) yield return w; Ensure(Save.Data.chemCoins == coins + 24, "Mariam's colour"); foreach (var _ in Phone("yard-bunch")) yield return 0.05f; PressText("გასაგებია"); yield return 0.4f; foreach (var w in PressIn(SchoolAreas.Courtyard, Where.Nails)) yield return w; Ensure(Save.Data.chemCoins == coins + 44, "The rusty one"); foreach (var _ in Phone("yard-rust")) yield return 0.05f; PressText("გასაგებია"); yield return 0.4f;
        coins = Save.Data.chemCoins; int tips = Work.Tips; foreach (var w in PressIn("hallway", Where.Case)) yield return w; Ensure(Save.Data.chemCoins == coins + tips && tips > 0, "Visitors left " + tips); foreach (var _ in Phone("hall-tips")) yield return 0.05f; LabUI.CloseTop(); yield return 0.4f; Save.Commit(); Save.Reload(); yield return 2.5f; Ensure(Work.steps[1] == 2 && Work.shown[2] == (int)Recipe.Key && Work.round == 1, "Saved"); Note("done");
    }

    private static IEnumerable<float> Taught(string folder)
    {
        foreach (var w in Known(folder, "taught")) yield return w; Work.seen = true; Work.steps[0] = 6; for (int i = 1; i < 15; i++) Compact.stock[i] = 6; GlassBench.Open(0); yield return 0.6f; if (CompletionCard.IsOpen) LabUI.CloseTop();
        Named("წიგნი").onClick.Invoke(); yield return 0.5f; Named(GlassBench.Current2).onClick.Invoke(); yield return 0.5f; foreach (var w in Both("taught-book")) yield return w; PickRecipe(GlassGuide.Name(Recipe.Oxygen)); yield return 0.5f; Ensure(Plain.recipe == Recipe.Oxygen && Plates.Shown("Peroxide") && Plates.Shown("Yeast"), "Its own tray");
        foreach (var w in Play(Recipe.Oxygen, 0, "oxygen", () => Plain.places.Any(p => p.oxy > 45))) yield return w; Ensure(Compact.stock[(int)Recipe.Oxygen] == 0, "The first jar goes to the candle"); Tidy();
        Plain.recipe = Recipe.Oxygen; yield return 0.4f; foreach (var w in Play(Recipe.Oxygen, 0, "oxygen-2", () => true)) yield return w; Ensure(Compact.stock[(int)Recipe.Oxygen] == 1, "The second is kept"); Tidy();
        Plain.recipe = Recipe.HotIce; yield return 0.4f; foreach (var w in Play(Recipe.HotIce, 0, "hotice", () => Amount(Piece.Dish, p => p.mix.Solid) > 2.5f)) yield return w; Ensure(Compact.stock[(int)Recipe.HotIce] == 1, "Hot ice is kept"); foreach (var _ in Phone("taught-done")) yield return 0.05f; Note("done");
    }
}
