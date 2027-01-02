using System;
using UnityEngine;
using Atom = ChemistryGame.AtomBoard.Atom;
using Mol = ChemistryGame.AtomBoard.Mol;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Spot = ChemistryGame.SaltLead.Spot;

namespace ChemistryGame
{
    /// <summary>
    /// Phase 9.5: why a new game's player goes to school. The school's lab has an atom table, a flame instrument too big to buy and three lines
    /// of tasks; the hall a showcase and a question a day; the yard a balloon, a flower that shows what it was watered with, and rusting nails.
    /// The rules and what is saved; <see cref="SchoolHouse"/> shows it.
    /// </summary>
    [Serializable]
    public sealed class SchoolWork
    {
        public bool seen;
        public bool[] found = new bool[AtomBoard.Kinds], burnt = new bool[Salts.Length];
        /// <summary>The atoms as they were left on the table.</summary>
        public AtomBoard.Left left;
        /// <summary>How far each line of tasks is.</summary>
        public int[] steps = new int[3];
        /// <summary>The days on which each daily thing was last done.</summary>
        public int sampleDay, askDay, tipDay, caseDay, balloonDay, bushDay, nailDay;
        public int sampled, asked, flown;
        /// <summary>The last day each table's tasks were worked on, and how many atom tasks were done on it.</summary>
        public int atomDay, atomToday, flameDay;
        public const int AtomsADay = 2;
        /// <summary>Enough for one visit: nobody is sent on, but whoever wants to goes on.</summary>
        public bool Tired(int day) => atomDay == day && atomToday >= AtomsADay;
        public void Worked(Line line, int day) { if (line == Line.Flames) flameDay = day; else if (line == Line.Atoms) { if (atomDay != day) atomToday = 0; atomDay = day; atomToday++; } }
        /// <summary>By <see cref="Recipe"/>, 0: an empty place.</summary>
        public int[] shown = new int[Places];
        /// <summary>What the bush was watered with (0: nothing yet), and how often a bunch was given.</summary>
        public int watered, bunches;
        /// <summary>The nails: which round, and the guess; -1: not set up.</summary>
        public int round, guess = -1;

        public void Settle()
        {
            Array.Resize(ref found, AtomBoard.Kinds); Array.Resize(ref burnt, Salts.Length); Array.Resize(ref steps, 3); Array.Resize(ref shown, Places);
            for (int i = 0; i < 3; i++) steps[i] = Mathf.Clamp(steps[i], 0, Lines[i].Length); for (int i = 0; i < Places; i++) if (shown[i] < 0 || shown[i] >= GlassTable.Recipes) shown[i] = 0; watered = Mathf.Clamp(watered, 0, 3);
            if (guess > 2) guess = -1;
        }

        // ------------------------------------------------------------ tasks

        public enum Line { Atoms, Flames, Bring }
        public sealed class Task
        {
            public string Name, Ask, Thanks; public int Pay;
            /// <summary>What is new in it, on the card beside the picture.</summary>
            public string Tip;
            /// <summary>What has to be on the atom table, and what lies there at the start when nothing may be added.</summary>
            public Mol[] Goal, Given;
            /// <summary>Colours seen, samples named, molecules found.</summary>
            public int Colours, Samples, Finds;
            public Recipe Want; public int Count = 1;
        }
        /// <summary>The steps that open a recipe at home.</summary>
        public const int OxygenStep = 4, IceStep = 5;
        public static readonly Task[][] Lines =
        {
            new[]
            {
                new Task { Name = "წყალი", Goal = new[] { Mol.Water }, Pay = 10, Ask = "სუფთა წყალი ყველგან გვჭირდება. ახლა ნახე, რისგან არის!", Thanks = "ერთი ჟანგბადი და ორი წყალბადი: H<sub>2</sub>O. ჭიქაში ასეთი უამრავია." },
                new Task { Name = "ნახშირორჟანგი", Goal = new[] { Mol.CarbonDioxide }, Pay = 12, Tip = "ხელები: ნახშირბადს 4, ჟანგბადს 2. <b>ორმაგი კავშირი:</b> ატომებს შორის „+“-ს შეეხე!", Ask = "სანთელს ეს მოლეკულა აქრობს. ააწყვე!", Thanks = "ნახშირბადს ოთხი ხელი აქვს, ამიტომ ორივე ჟანგბადს ორ-ორი ხელით იჭერს." },
                new Task { Name = "გაყავი წყალი", Given = new[] { Mol.Water, Mol.Water }, Goal = new[] { Mol.Hydrogen, Mol.Hydrogen, Mol.Oxygen }, Pay = 18, Ask = "ორი წყალი დაშალე და ორ აირად ააწყვე. სხვა ატომი არ გჭირდება!", Thanks = "ატომები იგივეა, მხოლოდ სხვანაირად შეერთდნენ. ბატარეა ზუსტად ამას აკეთებს." },
                new Task { Name = "ზეჟანგი", Goal = new[] { Mol.Peroxide }, Pay = 14, Ask = "წყალს კიდევ ერთი ჟანგბადი დაუმატე. რა გამოვა?", Thanks = "H<sub>2</sub>O<sub>2</sub>: ერთი ატომი მეტია და უკვე სულ სხვა სითხეა!" },
                new Task { Name = "დაშალე ზეჟანგი", Given = new[] { Mol.Peroxide, Mol.Peroxide }, Goal = new[] { Mol.Water, Mol.Water, Mol.Oxygen }, Pay = 20, Ask = "ორი ზეჟანგი წყლად და ჟანგბადად აქციე.", Thanks = "ჟანგბადი გათავისუფლდა! სახლში ამას საფუარი გააკეთებს." },
                new Task { Name = "ძმარი", Goal = new[] { Mol.Vinegar }, Pay = 25, Ask = "ძმრის მოლეკულა დიდია. სურათს უყურე და ააწყვე.", Thanks = "ძმარმჟავა: CH<sub>3</sub>COOH. სოდასთან ერთად ახალ კრისტალს შექმნის." },
                new Task { Name = "ალი", Given = new[] { Mol.Methane, Mol.Oxygen, Mol.Oxygen }, Goal = new[] { Mol.CarbonDioxide, Mol.Water, Mol.Water }, Pay = 28, Ask = "სანთურაში აირი იწვის. ატომები გადაალაგე: რა გამოვა?", Thanks = "წვა ატომების გადალაგებაა. ამიტომ არის ალთან ცოტა წყლის ორთქლიც." },
                new Task { Name = "მოლეკულების კოლექცია", Finds = 12, Pay = 90, Ask = "თორმეტი სხვადასხვა მოლეკულა იპოვე. როგორც გინდა!", Thanks = "ხუთი ატომით ამდენი რამ აიწყო! სამყაროც ასეა აწყობილი." },
            },
            new[]
            {
                new Task { Name = "სამი ფერი", Colours = 3, Pay = 14, Ask = "ქილებში სხვადასხვა ლითონია დამალული. ალი ფერით გვეტყვის, რომელია. სამი ფერი იპოვე!", Thanks = "ყოველ ლითონს თავისი ფერი აქვს. ფეიერვერკიც ასე კეთდება." },
                new Task { Name = "ყველა ქილა", Colours = 7, Pay = 26, Ask = "ყველა ქილა გამოსცადე და ხაზებს შეადარე.", Thanks = "მარილიც და სოდაც ყვითელია: ორივეში ნატრიუმია!" },
                new Task { Name = "დეტექტივი", Samples = 2, Pay = 40, Ask = "უცნობი ნიმუში ხაზებით იცანი. ორჯერ, სხვადასხვა დღეს.", Thanks = "ასე იგებენ, რისგან არის ვარსკვლავები!" },
            },
            new[]
            {
                new Task { Name = "სუფთა მინები", Want = Recipe.PureWater, Pay = 26, Ask = "ხელსაწყოს მინები გასარეცხია. ერთი სუფთა წყალი მოიტანე.", Thanks = "არც ერთი ლაქა. ახლა ხაზები უკეთ ჩანს!" },
                new Task { Name = "ფერის გაკვეთილი", Want = Recipe.Purple, Pay = 42, Ask = "ბავშვებს ვაჩვენოთ, რა არის მჟავე. იისფერი საღებავი გვინდა.", Thanks = "ლიმონი გავარდისფრდა და ყველამ იყვირა!" },
                new Task { Name = "დიდი ალი", Want = Recipe.Oxygen, Count = 2, Pay = 120, Ask = "ორი ქილა ჟანგბადი მოიტანე: ალს გავაძლიერებთ!", Thanks = "ალი გათეთრდა! ჟანგბადში ყველაფერი უკეთ იწვის." },
                new Task { Name = "თბილი გაკვეთილი", Want = Recipe.HotIce, Count = 2, Pay = 110, Ask = "ცივ დღეს ცხელი ყინული ყველას გაათბობს. ორი გვინდა.", Thanks = "მთელმა კლასმა ხელები გაითბო!" },
                new Task { Name = "სკოლის ზარი", Want = Recipe.Cell, Count = 2, Pay = 210, Ask = "ზარს ორი ბატარეა უნდა.", Thanks = "ზარი ისევ რეკავს. შენი ნაკეთებით!" },
            },
        };
        public Task Now(Line line) => steps[(int)line] < Lines[(int)line].Length ? Lines[(int)line][steps[(int)line]] : null;
        public bool Done(Line line, int step) => steps[(int)line] > step;
        public int Finds { get { int n = 0; foreach (bool one in found) if (one) n++; return n; } }
        /// <summary>The task of a line is over when what it asks is there; bringing is checked with the lab's shelf.</summary>
        public bool Ready(Line line, GlassLab lab)
        {
            var task = Now(line); if (task == null) return false; if (task.Want != Recipe.None) return lab != null && lab.stock[(int)task.Want] >= task.Count;
            if (task.Colours > 0) return Burnt(task.Colours >= Salts.Length) >= task.Colours; if (task.Samples > 0) return sampled >= task.Samples; if (task.Finds > 0) return Finds >= task.Finds;
            return task.Given == null && Array.TrueForAll(task.Goal, m => found[(int)m]);
        }
        /// <summary>Jars tried in the flame, or only the different colours among them.</summary>
        public int Burnt(bool jars) { int n = 0; for (int i = 0; i < burnt.Length; i++) { if (!burnt[i]) continue; bool again = false; for (int k = 0; k < i && !jars; k++) again |= burnt[k] && Salts[k].Colour == Salts[i].Colour; if (!again) n++; } return n; }
        /// <summary>Pays for a task and turns to the next one; null when it is not ready.</summary>
        public Task Finish(Line line, GlassLab lab, ref int coins, bool shown = false)
        {
            var task = Now(line); if (task == null || !shown && !Ready(line, lab)) return null;
            if (task.Want != Recipe.None) { lab.stock[(int)task.Want] -= task.Count; lab.sold[(int)task.Want] += task.Count; lab.big = Mathf.Min(lab.big, lab.stock[1]); } steps[(int)line]++; coins += task.Pay; return task;
        }
        /// <summary>The recipe at home that a step has just opened.</summary>
        public static Recipe Opens(Line line, int step) => line != Line.Atoms ? Recipe.None : step == OxygenStep ? Recipe.Oxygen : step == IceStep ? Recipe.HotIce : Recipe.None;

        // ------------------------------------------------------------ molecules

        public static string Name(Mol mol) => mol switch
        {
            Mol.Hydrogen => "წყალბადი", Mol.Oxygen => "ჟანგბადი", Mol.Water => "წყალი", Mol.Peroxide => "ზეჟანგი", Mol.CarbonDioxide => "ნახშირორჟანგი", Mol.Methane => "მეთანი", Mol.Nitrogen => "აზოტი", Mol.Ammonia => "ამიაკი",
            Mol.HydrogenChloride => "ქლორწყალბადი", Mol.Chlorine => "ქლორი", Mol.Carbonic => "ნახშირმჟავა", Mol.Vinegar => "ძმარმჟავა", Mol.Alcohol => "სპირტი", Mol.Ethylene => "ეთილენი", Mol.Acetylene => "აცეტილენი", _ => "",
        };
        public static string Formula(Mol mol)
        {
            string raw = mol switch { Mol.Hydrogen => "H2", Mol.Oxygen => "O2", Mol.Water => "H2O", Mol.Peroxide => "H2O2", Mol.CarbonDioxide => "CO2", Mol.Methane => "CH4", Mol.Nitrogen => "N2", Mol.Ammonia => "NH3", Mol.HydrogenChloride => "HCl", Mol.Chlorine => "Cl2", Mol.Carbonic => "H2CO3", Mol.Vinegar => "CH3COOH", Mol.Alcohol => "C2H5OH", Mol.Ethylene => "C2H4", Mol.Acetylene => "C2H2", _ => "" };
            var text = new System.Text.StringBuilder(); foreach (char c in raw) text.Append(char.IsDigit(c) ? "<sub>" + c + "</sub>" : c.ToString()); return text.ToString();
        }
        /// <summary>Where the player has met it, or will.</summary>
        public static string About(Mol mol) => mol switch
        {
            Mol.Hydrogen => "ყველაზე მსუბუქი აირი.", Mol.Oxygen => "ამას ვსუნთქავთ, და ცეცხლიც ამით იწვის.", Mol.Water => "შენი პირველი ნაკეთი!", Mol.Peroxide => "საფუარი მას წყლად და ჟანგბადად შლის.", Mol.CarbonDioxide => "სანთელს აქრობს და წყალს აგაზიანებს.",
            Mol.Methane => "სანთურის აირი.", Mol.Nitrogen => "ჰაერის დიდი ნაწილი. სამი ხელით უჭირავთ ერთმანეთი!", Mol.Ammonia => "მძაფრი სუნი აქვს. მცენარეების საკვებიც მისგან კეთდება.", Mol.HydrogenChloride => "წყალში ძლიერი მჟავაა.", Mol.Chlorine => "აუზის სუნი. შხამიანია!",
            Mol.Carbonic => "გაზიან წყალში ცოტა ესეც არის.", Mol.Vinegar => "ძმრის მჟავე გემო.", Mol.Alcohol => "ჭრილობის გასაწმენდ სითხეშია.", Mol.Ethylene => "მწიფე ხილი გამოყოფს და სხვა ხილიც მწიფდება.", Mol.Acetylene => "ძალიან ცხელი ალით იწვის: ლითონს ადუღებენ.", _ => "",
        };
        /// <summary>What lies on the tray: more as the tasks go on.</summary>
        public Atom[] Atoms => steps[0] < 1 ? new[] { Atom.H, Atom.O } : steps[0] < 6 ? new[] { Atom.H, Atom.O, Atom.C } : new[] { Atom.H, Atom.O, Atom.C, Atom.N, Atom.Cl };

        // ------------------------------------------------------------ flames

        public sealed class Salt { public string Name, Metal, Colour; public Color32 Flame; /// <summary>Its bright lines, in nanometres.</summary>
            public int[] Lines; }
        /// <summary>Two of them hold the same metal, and three are red: the lines tell what the eye cannot.</summary>
        public static readonly Salt[] Salts =
        {
            new Salt { Name = "მარილი", Metal = "ნატრიუმი", Colour = "ყვითელი", Flame = new Color32(255, 206, 60, 255), Lines = new[] { 589 } },
            new Salt { Name = "სოდა", Metal = "ნატრიუმი", Colour = "ყვითელი", Flame = new Color32(255, 206, 60, 255), Lines = new[] { 589 } },
            new Salt { Name = "ლურჯი ფხვნილი", Metal = "სპილენძი", Colour = "მწვანე", Flame = new Color32(76, 226, 140, 255), Lines = new[] { 511, 522, 540 } },
            new Salt { Name = "ცარცი", Metal = "კალციუმი", Colour = "ნარინჯისფერი", Flame = new Color32(255, 128, 58, 255), Lines = new[] { 554, 603, 622 } },
            new Salt { Name = "სკოლის № 1", Metal = "ლითიუმი", Colour = "წითელი", Flame = new Color32(240, 54, 84, 255), Lines = new[] { 610, 671 } },
            new Salt { Name = "სკოლის № 2", Metal = "სტრონციუმი", Colour = "წითელი", Flame = new Color32(244, 62, 54, 255), Lines = new[] { 461, 606, 636, 662 } },
            new Salt { Name = "სკოლის № 3", Metal = "კალიუმი", Colour = "იისფერი", Flame = new Color32(196, 140, 246, 255), Lines = new[] { 404, 690 } },
        };
        public const int SamplePay = 24;
        /// <summary>Today's unknown powder: never the same metal two days running, and only one that has been seen.</summary>
        public int Sample(int day) { int from = (day * 3 + 2) % Salts.Length; for (int i = 0; i < Salts.Length; i++) { int k = (from + i) % Salts.Length; if (burnt[k]) return k; } return -1; }
        public bool SampleOpen(int day) => sampleDay != day && Sample(day) >= 0 && steps[1] >= 1;
        /// <summary>Three metals to choose from, the right one among them.</summary>
        public string[] Guesses(int day)
        {
            string right = Salts[Sample(day)].Metal; var all = new System.Collections.Generic.List<string>(); for (int i = 0; all.Count < 2; i++) { string one = Salts[(day * 2 + i) % Salts.Length].Metal; if (one != right && !all.Contains(one)) all.Add(one); } all.Insert(day % 3, right); return all.ToArray();
        }
        public bool Guess(string metal, int day, ref int coins) { if (!SampleOpen(day) || Salts[Sample(day)].Metal != metal) return false; sampleDay = day; sampled++; coins += SamplePay; return true; }

        // ------------------------------------------------------------ the hall: a showcase and a question

        public const int Places = 3;
        /// <summary>What visitors leave for the things that stood there overnight: different ones only.</summary>
        public int Tips { get { int all = 0; for (int i = 0; i < Places; i++) if (shown[i] > 0 && Array.IndexOf(shown, shown[i]) == i) all += Mathf.Max(3, GlassLab.Worth((Recipe)shown[i]) / 4); return all; } }
        public bool TipsWait(int day) => Tips > 0 && caseDay > 0 && caseDay < day && tipDay != day;
        public int Collect(int day, ref int coins) { if (!TipsWait(day)) return 0; tipDay = day; int all = Tips; coins += all; return all; }
        public bool Show(int place, Recipe what, GlassLab lab, int day) { if (shown[place] > 0 || lab.stock[(int)what] <= 0) return false; lab.stock[(int)what]--; lab.big = Mathf.Min(lab.big, lab.stock[1]); shown[place] = (int)what; if (!TipsWait(day)) caseDay = day; return true; }
        public bool Unshow(int place, GlassLab lab) { if (shown[place] == 0) return false; lab.stock[shown[place]]++; shown[place] = 0; return true; }

        public sealed class Question { public string Ask, Why; public string[] Answers; public int Right; }
        public const int AskPay = 14;
        public static readonly Question[] Questions =
        {
            new Question { Ask = "ჩაიდანში წყალი დუღს და ფანჯარა იორთქლება. რა დაჯდა მინაზე?", Answers = new[] { "წყალი", "მარილი", "ჰაერი" }, Right = 0, Why = "ორთქლი ცივ მინაზე ისევ წყლად იქცა. შენს გამაციებელშიც ასეა." },
            new Question { Ask = "ზღვის წყალი გაშრა. რა დარჩა თეფშზე?", Answers = new[] { "არაფერი", "მარილი", "შაქარი" }, Right = 1, Why = "ჰაერში მხოლოდ წყალი გავიდა, მარილი კი დარჩა." },
            new Question { Ask = "ნამცხვარი რატომ ფუვდება სოდით?", Answers = new[] { "სოდა მძიმეა", "ის აირს აჩენს", "ის ტკბილია" }, Right = 1, Why = "სოდა ნახშირორჟანგს გამოყოფს და ცომში ბუშტები ჩნდება." },
            new Question { Ask = "რომელი ბუშტი ავა ჭერამდე?", Answers = new[] { "ნახშირორჟანგით", "ამოსუნთქული ჰაერით", "წყალბადით" }, Right = 2, Why = "წყალბადი ჰაერზე ბევრად მსუბუქია. ეზოში თვითონაც სცადე!" },
            new Question { Ask = "წითელ კომბოსტოს ლიმონი დაასხეს. რა ფერი გახდება?", Answers = new[] { "ვარდისფერი", "მწვანე", "ლურჯი" }, Right = 0, Why = "ლიმონი მჟავეა, ძმარივით." },
            new Question { Ask = "სანთელს ქილა დააფარეს. რატომ ჩაქრა?", Answers = new[] { "დაღამდა", "ჟანგბადი გაუთავდა", "ქილა ცივია" }, Right = 1, Why = "ცეცხლს ჟანგბადი სჭირდება." },
            new Question { Ask = "ზამთარში გზაზე მარილს რატომ ყრიან?", Answers = new[] { "ყინული რომ გადნეს", "გზა რომ გათეთრდეს", "ჩიტებისთვის" }, Right = 0, Why = "მარილიანი წყალი უფრო დიდ სიცივეში იყინება." },
            new Question { Ask = "ფეიერვერკი მწვანედ ანათებს. რა ლითონი შეიძლება იყოს შიგნით?", Answers = new[] { "ნატრიუმი", "სპილენძი", "რკინა" }, Right = 1, Why = "სპილენძი ალს ამწვანებს. სკოლის ლაბორატორიაში ნახავ." },
            new Question { Ask = "რომელი ატარებს დენს?", Answers = new[] { "სუფთა წყალი", "მშრალი მარილი", "მარილწყალი" }, Right = 2, Why = "წყალში გახსნილი იონები მოძრაობენ და დენი გადის." },
            new Question { Ask = "ველოსიპედი წვიმაში დარჩა. რა მოუვა?", Answers = new[] { "დაიჟანგება", "გადნება", "არაფერი" }, Right = 0, Why = "რკინა წყალთან და ჰაერთან ერთად იჟანგება." },
            new Question { Ask = "რამდენი ხელი აქვს ჟანგბადის ატომს?", Answers = new[] { "ერთი", "ორი", "ოთხი" }, Right = 1, Why = "ამიტომ იჭერს ორ წყალბადს: H<sub>2</sub>O." },
            new Question { Ask = "ხელის გამათბობელი თბება. რა კრისტალდება შიგნით?", Answers = new[] { "ცხელი ყინული", "შუშა", "შაქარი" }, Right = 0, Why = "ნატრიუმის აცეტატი კრისტალდება და სითბოს გასცემს." },
        };
        public Question Today => Questions[asked % Questions.Length];
        public bool AskOpen(int day) => askDay != day;
        /// <summary>One try a day; a wrong answer is explained and pays nothing.</summary>
        public bool Answer(int which, int day, ref int coins) { bool right = Today.Right == which; if (right) coins += AskPay; askDay = day; asked++; return right; }

        // ------------------------------------------------------------ the yard

        /// <summary>How a balloon with it moves: 1 up, -1 down, 0 slowly down.</summary>
        public static int Rises(Recipe gas) => gas == Recipe.Hydrogen ? 1 : gas == Recipe.Gas ? -1 : 0;
        public bool BalloonOpen(int day) => balloonDay != day;
        /// <summary>The jar is used up; the crowd pays more than the box would, and more again for a right guess.</summary>
        public int Fly(Recipe gas, bool guessed, GlassLab lab, int day, ref int coins) { if (!BalloonOpen(day) || lab.stock[(int)gas] <= 0) return 0; lab.stock[(int)gas]--; balloonDay = day; flown++; int pay = GlassLab.Worth(gas) + (guessed ? 12 : 5); coins += pay; return pay; }

        public static readonly string[] Waters = { "", "ძმრიანი წყალი", "სუფთა წყალი", "სოდიანი წყალი" }, Blooms = { "", "ლურჯი", "იისფერი", "ვარდისფერი" };
        public bool Bloomed(int day) => watered > 0 && bushDay < day;
        public int Wanted => 1 + (bunches * 2 + 2) % 3;
        public bool Water(int with, int day) { if (watered > 0) return false; watered = with; bushDay = day; return true; }
        public int Pick(int day, ref int coins) { if (!Bloomed(day)) return 0; int pay = watered == Wanted ? 24 : 9; if (watered == Wanted) bunches++; watered = 0; coins += pay; return pay; }

        public sealed class Trial { public string Ask, Why; public string[] Nails; public int[] Rust; }
        public static readonly Trial[] Trials =
        {
            new Trial { Ask = "სამი ლურსმანი: რომელი დაიჟანგება ყველაზე მეტად?", Nails = new[] { "მშრალი", "წყალში", "მარილწყალში" }, Rust = new[] { 0, 1, 2 }, Why = "ჟანგს წყალი და ჰაერი სჭირდება, მარილი კი საქმეს აჩქარებს. ზღვასთან მანქანებიც ამიტომ იჟანგება." },
            new Trial { Ask = "სამივე წყალშია. რომელი დაიჟანგება ყველაზე მეტად?", Nails = new[] { "შეღებილი", "შიშველი", "ზეთიანი" }, Rust = new[] { 0, 2, 0 }, Why = "საღებავი და ზეთი რკინას წყლისა და ჰაერისგან იცავს." },
            new Trial { Ask = "სამივე მარილწყალშია. რომელი დაიჟანგება ყველაზე მეტად?", Nails = new[] { "თუთიით", "სპილენძით", "მარტო" }, Rust = new[] { 0, 2, 1 }, Why = "თუთია რკინის ნაცვლად იხარჯება და იცავს. სპილენძთან კი რკინა უფრო სწრაფად იჟანგება: პატარა ბატარეაა!" },
        };
        public Trial Trying => Trials[round % Trials.Length];
        public bool Rusted(int day) => guess >= 0 && nailDay < day;
        public bool Bet(int nail, int day) { if (guess >= 0) return false; guess = nail; nailDay = day; return true; }
        public int Look(int day, out bool right, ref int coins) { right = false; if (!Rusted(day)) return 0; right = Trying.Rust[guess] == 2; int pay = (right ? 20 : 8) / (round < Trials.Length ? 1 : 2); coins += pay; guess = -1; round++; return pay; }

        // ------------------------------------------------------------ where to go

        public static string Room(Spot at) => at is Spot.Atoms or Spot.Flames or Spot.Tasks ? SchoolHouse.Area : at is Spot.Balloon or Spot.Bush or Spot.Nails ? SchoolAreas.Courtyard : "hallway";
        /// <summary>What is useful in the school now; None when everything for today is done.</summary>
        public (Spot at, string text) Next(GlassLab lab, int day, string area)
        {
            (Spot, string) best = (Spot.None, ""); bool here = false;
            void Offer(bool open, Spot at, string text) { if (!open || here) return; bool near = Room(at) == area; if (best.Item1 != Spot.None && !near) return; best = (at, text); here = near; }
            if (!seen) return (Spot.Tasks, "სკოლის ლაბორატორია გაიხსნა! დაფაზე ნახე, რა გველოდება."); // the lab first, whatever stands nearer
            Offer(Ready(Line.Bring, lab), Spot.Tasks, "დაფაზე რასაც გთხოვდნენ, უკვე გაქვს. დაფასთან ჩააბარე!");
            // One of the two tables a day, in turn: two atom tasks, or a task at the flame. The rest of the visit belongs to the hall and the yard.
            bool flames = Now(Line.Flames) != null && steps[1] < 2 && flameDay != day && atomDay != day, atoms = Now(Line.Atoms) != null && steps[0] < 7 && !Tired(day) && flameDay != day;
            if (atoms && flames) { if (atomDay > flameDay) atoms = false; else flames = false; }
            Offer(atoms, Spot.Atoms, "ატომების მაგიდასთან: " + Now(Line.Atoms)?.Name + ".");
            Offer(flames, Spot.Flames, "ფერადი ალი: ნახე, რა ფერს აძლევს ალს თითო ქილა!");
            Offer(SampleOpen(day), Spot.Flames, "დღეს უცნობი ნიმუშია. ალში ნახე, რა არის!");
            Offer(TipsWait(day), Spot.Case, "ვიტრინასთან ვიღაცამ ქიმქოინები დაგიტოვა!");
            Offer(AskOpen(day), Spot.Quiz, "დაფაზე დღის კითხვაა.");
            Offer(Bloomed(day), Spot.Bush, "ეზოში ბუჩქი აყვავდა. ნახე, რა ფერია!");
            Offer(Rusted(day), Spot.Nails, "ნახე, რომელი ლურსმანი დაიჟანგა!");
            Offer(watered == 0, Spot.Bush, "ეზოში ბუჩქი მოსარწყავია. რას დაასხამ?");
            Offer(guess < 0, Spot.Nails, "ეზოში სამი ლურსმანი გელოდება.");
            Offer(BalloonOpen(day) && (lab.stock[(int)Recipe.Gas] > 0 || lab.stock[(int)Recipe.Hydrogen] > 0 || lab.stock[(int)Recipe.Oxygen] > 0), Spot.Balloon, "ეზოში ბუშტი გავუშვათ! ქილა აირი უკვე გაქვს.");
            Offer(Array.IndexOf(shown, 0) >= 0 && Shares(lab), Spot.Case, "ვიტრინაში შენი ნაკეთი დადე: მნახველები მოვლენ.");
            return best;
        }
        private static bool Shares(GlassLab lab) { for (int i = 1; i < lab.stock.Length; i++) if (lab.stock[i] > 1) return true; return false; }
        /// <summary>From home: only what is worth a walk.</summary>
        public (Spot at, string text) Call(GlassLab lab, int day)
        {
            if (lab.Served < 3) return default; if (!seen) return (Spot.Tasks, "სკოლის ლაბორატორია გაიხსნა! ატომების მაგიდა და ფერადი ალი გელოდება.");
            if (Ready(Line.Bring, lab)) return (Spot.Tasks, "სკოლაში რასაც გთხოვდნენ, უკვე გაქვს. დაფასთან ჩააბარე!"); if (steps[0] <= IceStep && !Tired(day) && lab.Made(Recipe.Gas) > 0) return (Spot.Atoms, "სკოლაში, ატომების მაგიდასთან, ახალი რეცეპტი იხსნება!");
            return default;
        }
    }
}
