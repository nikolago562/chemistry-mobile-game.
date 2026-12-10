using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// The redesigned first 15 minutes (02): boot into the live classroom, the elephant-toothpaste demo, your own lab,
    /// the ID card, the first goal, free mixing, the first purchase, Ana's visit, a tiny investigation and the first
    /// exhibition, then the next goal. One coroutine per beat; the save keeps the beat, so a quit resumes at its start.
    /// Placeholder art: the existing mix bench window and sprites (Phase 3 replaces the views).
    /// </summary>
    public sealed class Opening : MonoBehaviour
    {
        public static Opening Instance { get; private set; }

        public static class Beats
        {
            public const int Classroom = 1, Demo = 2, ToLab = 3, IdCard = 4, Goal = 5, Mixing = 6, Shop = 7, Ana = 8,
                Investigation = 9, Exhibition = 10, NextGoal = 11, Done = 12;
        }

        public const string Foam = "mix:peroxide+yeast", AcidTest = "acid_test", FoamExhibit = "foam";
        public static readonly (string id, int count)[] StarterJars = { ("vinegar", 4), ("soda", 4), ("lemon", 3), ("chalk", 3), ("yeast", 2), ("sugar", 3) };

        private static GameSaveData Data => GameSaveManager.Instance.Data;
        public static int Beat => GameSaveManager.Instance != null && GameSaveManager.Instance.Data != null ? GameSaveManager.Instance.Data.openingBeat : 0;
        public static bool ShowCoins => !ScreenFade.Cinema && Beat >= Beats.ToLab;
        public static bool ShowJournal => !ScreenFade.Cinema && Beat >= Beats.Goal;
        public static bool ShowBanner => !ScreenFade.Cinema && GameSaveManager.Instance != null && Data.chapter >= 1;
        public static bool LabOpen => Beat >= Beats.ToLab;

        private LabGame game;
        private LabStage stage;
        private StandIn labTeacher, hallTeacher, ana, luka;
        private TMPro.TMP_Text bubble, labBubble;
        private bool cutscene, anaWantsColour;
        /// <summary>The exhibition's speeches were skipped.</summary>
        private bool skipped;
        private float lastProgress, nextProgressCheck, shopSince = -1;
        private long progressMark = -1;

        /// <summary>Seconds of standing in the world doing nothing: walking, an open window, a talk or any progress starts it again.</summary>
        public float IdleSeconds => Time.unscaledTime - lastProgress;
        /// <summary>After 40 s without progress in a chapter, the banner offers the ideas (a tap opens them).</summary>
        public bool IdeasHint => Beat >= Beats.Done && Data.chapter <= Chapters.Last && IdleSeconds > 40 && Chapters.Ideas.Length > 0;
        public LabStage Stage => stage;

        /// <summary>A brand-new v4 save starts playing at once: no form, no coat closet (02 R1).</summary>
        public static void Prepare(GameSaveData data)
        {
            if (data.openingBeat > 0) return;
            data.openingBeat = Beats.Classroom;
            data.profileCompleted = true;
            if (!data.unlockedCosmeticIDs.Contains("coat_white")) data.unlockedCosmeticIDs.Add("coat_white");
            data.equippedLabCoatID = "coat_white";
            // A neutral look until the ID card; the real one is chosen at minute 4.
            var random = new System.Random();
            data.skinTone = random.Next(4); data.hairColor = random.Next(4); data.shirtColor = random.Next(4);
        }

        public void Initialize(LabGame lab)
        {
            game = lab;
            Instance = this;
            lastProgress = Time.unscaledTime;
            stage = gameObject.AddComponent<LabStage>();
            stage.Initialize(lab);
            gameObject.AddComponent<Trail>().Initialize(lab);
            DefineChapters();
            Missions.Guide = Target;
            BuildStandIns();
            PersonalLab.Label(game.Dialogue.Teacher.transform, "bubble", new Vector2(0, 3.6f), LabUI.Paper);
            bubble = game.Dialogue.Teacher.transform.Find("bubble").GetComponentInChildren<TMPro.TMP_Text>();
            PersonalLab.Label(labTeacher.transform, "bubble", new Vector2(0, 3.6f), LabUI.Paper);
            labBubble = labTeacher.transform.Find("bubble").GetComponentInChildren<TMPro.TMP_Text>(true);
            bubble.text = labBubble.text = "";
            // The teacher's lines must be readable whole on every screen shape, never under the goal banner.
            game.Dialogue.Teacher.transform.Find("bubble").gameObject.AddComponent<KeepInView>();
            labTeacher.transform.Find("bubble").gameObject.AddComponent<KeepInView>();
            bubble.fontSize = labBubble.fontSize = UiTokens.Body;

            // Resume rules (02 §9): the demo restarts; from beat 3 on the player always wakes up in their own lab.
            if (Beat == Beats.Demo) Data.openingBeat = LabProgress.Owns(Foam) ? Beats.ToLab : Beats.Classroom;
            if (Beat >= Beats.Goal) game.Personal.SetDoorName(LabTitle);
            if (Beat > Beats.ToLab) game.Personal.Move(false);
            JournalHub.Apply();
            if (Beat > Beats.IdCard) JournalHub.Continue();
            StartCoroutine(Run());
        }

        public static string LabTitle => Georgian.Genitive(string.IsNullOrWhiteSpace(Data.playerName) ? "ჩემი" : Data.playerName) + " ლაბორატორია";

        private void OnDestroy()
        {
            if (Instance != this) return;
            Instance = null;
            Missions.Guide = null;
            MixBenchUI.Allowed = null;
            MixBenchUI.HintJar = null;
            Chapters.Focus = null;
        }

        // ------------------------------------------------------------------ chapters

        private void DefineChapters()
        {
            var storage = SchoolAreas.Def("storage").Origin;
            var hallway = SchoolAreas.Def("hallway").Origin;
            Vector3 atoms() => Route("classroom", game.StationPoint(StationType.AtomTable));
            int built() => ActTwo.ElementsBuilt;
            Chapters.All = new[]
            {
                new GoalChapter { Number = 1, Goal = "პირველი გამოფენა", Reward = 50, Rank = 1, Scripted = true },
                new GoalChapter
                {
                    Number = 2, Goal = "ელემენტების გალერეა", Reward = 100, Rank = 2, Options = new[]
                    {
                        new Exhibit { ID = "first_atoms", Title = "ჩემი პირველი ატომები",
                            Step = () => built() == 0 ? "ატომების მაგიდაზე ააწყვე პირველი ატომი" : "ააწყვე სამი ელემენტი: " + Mathf.Min(built(), 3) + "/3",
                            Done = () => built() >= 3, Target = () => atoms() },
                        new Exhibit { ID = "mystery_boxes", Title = "უცნობი ყუთები",
                            Step = () => "სათავსოში ამოიცანი სამი ნიმუში: " + ActTwo.BoxesSolved + "/3",
                            Done = () => ActTwo.BoxesSolved == ActTwo.Samples.Length,
                            Target = () => Route("storage", (Vector3)(storage + ActTwo.BoxPoints[Mathf.Min(ActTwo.BoxesSolved, ActTwo.BoxPoints.Length - 1)] + new Vector2(0, -0.3f))) },
                        new Exhibit { ID = "flame_colours", Title = "ფერადი ალი",
                            Step = () => "სათავსოს სანთურაზე გამოცადე სამი მარილი: " + ActTwo.SaltsSolved + "/3",
                            Done = () => ActTwo.SaltsSolved == ActTwo.Salts.Length,
                            Target = () => Route("storage", (Vector3)(storage + ActTwo.BurnerPoint + new Vector2(0, -0.3f))) },
                        new Exhibit { ID = "element_gallery", Title = "ექვსი ელემენტი",
                            Step = () => built() < ActTwo.GalleryNeeds ? "ააწყვე ექვსი ელემენტი: " + built() + "/" + ActTwo.GalleryNeeds : "გამოფინე ელემენტები დერეფნის ვიტრინაში",
                            Done = () => Missions.Flag("gallery"),
                            Target = () => built() < ActTwo.GalleryNeeds ? atoms() : Route("hallway", (Vector3)(hallway + ActTwo.GalleryPoint + new Vector2(0, -0.6f))) },
                    },
                },
                new GoalChapter
                {
                    Number = 3, Goal = "მოლეკულების მოდელები", Reward = 150, Rank = 3, Options = new[]
                    {
                        Build("water", "წყლის მოლეკულა", "მოლეკულების მაგიდაზე ააწყვე წყალი: H2O", Kits.Molecules, "H2O"),
                        Build("co2", "ნახშირორჟანგი", "ააწყვე ნახშირორჟანგი — სოდის შიშინის აირი: CO2", Kits.Molecules, "CO2"),
                        Build("methane", "მეთანის ოთხკუთხედი", "ააწყვე მეთანი: CH4", Kits.Molecules, "CH4"),
                        Many("five_molecules", "ფორმულის თამაში", "ააწყვე ხუთი სხვადასხვა მოლეკულა", Kits.Molecules, 5),
                        new Exhibit { ID = "triple_bond", Bench = "molecule", Title = "სამმაგი ბმა", Step = () => "ააწყვე მოლეკულა სამმაგი ბმით (N2 ან HCN)",
                            Done = () => Has(Kits.Molecules, "N2") || Has(Kits.Molecules, "HCN"), Target = () => Station(StationType.MoleculeTable) },
                        Solve("nika_breath"),
                    },
                },
                new GoalChapter
                {
                    Number = 4, Goal = "რეაქციების ფესტივალი", Reward = 200, Rank = 4, Options = new[]
                    {
                        new Exhibit { ID = "four_types", Title = "ოთხი ტიპი",
                            Step = () => "შერევის მაგიდაზე იპოვე ოთხივე ტიპის რეაქცია: " + TypesFound + "/4", Done = () => TypesFound >= 4, Target = () => Lab(stage.BenchPoint) },
                        Many("balanced", "გაწონასწორებული", "შერევის მაგიდის „სასწორზე“ გააწონასწორე სამი რეაქცია", LabKits.Balance, 3, true),
                        Many("fast_slow", "სწრაფი და ნელი", "შერევის მაგიდის „სიჩქარეზე“ შეადარე ორი რეაქცია", LabKits.Speed, 2, true),
                        Solve("nika_battery"),
                        Many("balloon", "ბუშტი", "შერევის მაგიდის „სარქველით“ რეაქციის აირით ბუშტი გაბერე", LabKits.Valve, 1, true),
                        Board("luka_quiz", "ლუკას გამოწვევა", "ლუკას სამი კითხვა: ჩანაწერების დაფა ლაბორატორიაში",
                            () => QuizScreen.Open("ლუკას გამოწვევა", QuizScreen.Luka, score => { Missions.Set("luka_quiz"); GameSaveManager.Instance.Commit(); })),
                    },
                },
                new GoalChapter
                {
                    Number = 5, Goal = "სათბური და კრისტალები", Reward = 250, Rank = 4, Options = new[]
                    {
                        new Exhibit { ID = "my_crystal", Bench = "solution", Title = "ჩემი კრისტალი", Step = () => "ხსნარების ქვაბში გაზარდე კრისტალი",
                            Done = () => Has(Kits.Solutions, "saltcrystals") || Has(Kits.Solutions, "bluecrystals"), Target = () => Station(StationType.SolutionStation) },
                        new Exhibit { ID = "saturated", Bench = "solution", Title = "ნაჯერი ხსნარი", Step = () => "იპოვე, რამდენი იხსნება ცივში და ცხელში: ნაჯერი ხსნარი და სიროფი",
                            Done = () => Has(Kits.Solutions, "saturated") && Has(Kits.Solutions, "syrup"), Target = () => Station(StationType.SolutionStation) },
                        Many("ph_rainbow", "pH-ის ცისარტყელა", "pH ნაყენებით ექვსი სხვადასხვა ფერი მიიღე", Kits.Potions, 6),
                        Many("colour_race", "ფერების რბოლა", "ფერების ლაბორატორიის „ფერების რბოლაში“ დაყავი ანას მელანი", LabKits.Paper, 1),
                        new Exhibit { ID = "steam_wheel", Bench = "solution", Title = "სათბურის ორთქლის ბორბალი", Step = () => "ხსნარების მაგიდის თერმოსტატზე წყალი ადუღე — ორთქლი ბორბალს დაატრიალებს",
                            Done = () => Has(LabKits.Thermo, "boil"), Target = () => Station(StationType.SolutionStation),
                            Pinned = () => { if (!Data.ownedLabItems.Contains("steam_wheel")) { Data.ownedLabItems.Add("steam_wheel"); game.Personal.PlaceAnywhere("steam_wheel"); } } },
                        Solve("yellow_basil"),
                    },
                },
                new GoalChapter
                {
                    Number = 6, Goal = "დიდი სამეცნიერო ბაზრობა", Reward = 500, Rank = 5, Options = new[]
                    {
                        new Exhibit { ID = "big_investigation", Title = "ჩემი დიდი გამოკვლევა", Step = () => "კვლევების დაფაზე აირჩიე და დაასრულე ერთი დიდი კვლევა",
                            Done = () => ResearchProjects.All.Any(p => ResearchProjects.State(p.ID)?.timesCompleted > 0), Target = () => Lab(stage.NotesPoint),
                            Start = () => game.Research.Open() },
                        Board("olympiad", "ოლიმპიადა", "ოლიმპიადის ათი კითხვა: ჩანაწერების დაფა ლაბორატორიაში",
                            () => QuizScreen.Open("ოლიმპიადა", QuizScreen.Olympiad, score => { Missions.Set("olympiad"); Data.olympiadScore = Mathf.Max(Data.olympiadScore, score); GameSaveManager.Instance.Commit(); })),
                        Board("top_five", "საუკეთესო ხუთეული", "აირჩიე ხუთი საყვარელი აღმოჩენა ბაზრობის სტენდისთვის", () => QuizScreen.TopFive(null)),
                        Solve("levani_expedition"),
                        new Exhibit { ID = "whole_school", Title = "მთელი სკოლის დახმარება", Step = () => "დაუმეგობრდი ოთხ კლასელს: " + Friends + "/4",
                            Done = () => Friends >= 4, Target = () => Route("hallway", (Vector3)hallway) },
                    },
                },
                new GoalChapter { Number = 7, Goal = "თავისუფალი კვლევა", Rank = 5 },
            };
            // Mariam's mineral is a chapter-2 option too (03 §3.2).
            var two = Chapters.All[1];
            two.Options = two.Options.Concat(new[] { Solve("mariam_mineral") }).ToArray();
        }

        // ---------- exhibit helpers ----------
        private static bool Has(Kit kit, string find) => LabProgress.Owns("kit:" + kit.ID + ":" + find);
        private static int Finds(Kit kit) => kit.Finds.Count(f => LabProgress.Owns(kit.Key(f)));
        private Vector3 Station(StationType kind) => Route("classroom", game.StationPoint(kind));
        /// <summary>Folded kits (balance, speed, valve) open from the lab's mixing bench; the others from their classroom table.</summary>
        private Vector3 KitPoint(Kit kit, bool lab) => lab ? Lab(stage.BenchPoint)
            : kit == Kits.Molecules ? Station(StationType.MoleculeTable) : kit == Kits.Solutions || kit == LabKits.Thermo ? Station(StationType.SolutionStation)
            : Station(StationType.AcidBaseStation);
        private Exhibit Build(string id, string title, string step, Kit kit, string find) =>
            new Exhibit { ID = id, Title = title, Bench = Benches.Of(kit), Step = () => step, Done = () => Has(kit, find), Target = () => KitPoint(kit, false) };
        private Exhibit Many(string id, string title, string step, Kit kit, int needed, bool lab = false) =>
            new Exhibit { ID = id, Title = title, Bench = Benches.Of(kit), Step = () => step + (needed > 1 ? ": " + Mathf.Min(Finds(kit), needed) + "/" + needed : ""), Done = () => Finds(kit) >= needed, Target = () => KitPoint(kit, lab) };
        private Exhibit Board(string id, string title, string step, Action start) =>
            new Exhibit { ID = id, Title = title, Step = () => step, Done = () => Missions.Flag(id), Target = () => Lab(stage.NotesPoint), Start = start };
        private Exhibit Solve(string id)
        {
            var m = Mysteries.Get(id);
            return new Exhibit { ID = m.ID, Title = m.Title, Done = () => m.Solved, Locked = m.OwnerID == "levani" ? null : (Func<bool>)(() => !m.Open),
                Step = () => m.Open ? m.Owner + "ს გამოკვლევა: ჩანაწერების დაფა ლაბორატორიაში" : "ჯერ დაუმეგობრდი: " + m.Owner + " (2 გული)",
                // shortcut: the hall, where everyone passes; lead to the classmate's own room if players ask.
                Target = () => m.Open ? Lab(stage.NotesPoint) : Route("hallway", SchoolAreas.Def("hallway").Origin),
                Start = () => { if (m.Open) stage.Investigate(m); } };
        }

        /// <summary>The mixing results of each reaction type (04 §3): decomposition, neutralisation, exchange, displacement.</summary>
        private static readonly string[][] Types =
        {
            new[] { Mixing.Key("peroxide", "yeast"), "heat:soda+water" },
            new[] { Mixing.Key("hcl", "naoh"), Mixing.Key("lemon", "naoh"), Mixing.Key("vinegar", "naoh"), Mixing.Key("cuoh2", "hcl"), Mixing.Key("cuoh2", "vinegar") },
            new[] { Mixing.Key("cuso4", "naoh"), Mixing.Key("cuso4", "soda"), Mixing.Key("zncl2", "naoh"), Mixing.Key("fecl2", "naoh"), Mixing.Key("cacl2", "soda") },
            new[] { Mixing.Key("hcl", "zinc"), Mixing.Key("hcl", "nail"), Mixing.Key("vinegar", "zinc"), Mixing.Key("cuso4", "nail"), Mixing.Key("cuso4", "zinc") },
        };
        public static int TypesFound => Types.Count(t => t.Any(LabProgress.Owns));
        /// <summary>Classmates (not mentors) at friend level or more (03 §3.6 "three hearts").</summary>
        public static int Friends => new[] { "nika", "mariam", "giorgi", "ana", "luka" }.Count(id => Classmates.Level(Classmates.State(id)) >= 2);

        // ------------------------------------------------------------------ where to go

        private string Here => game.Personal.Inside ? "lab" : game.Areas.Current;

        /// <summary>The point itself when the player is in <paramref name="area"/>, otherwise the door that leads toward it.</summary>
        public Vector3 Route(string area, Vector3 point)
        {
            string here = Here;
            if (here == area) return point;
            const float doorY = SchoolAreas.BackWall - 1.2f;
            if (here == "lab") return game.Personal.ExitPosition;
            if (here == "classroom")
                return game.classroom.TransformPoint(area == "lab" ? SchoolLayout.LabDoor + new Vector2(0, -1f) : SchoolAreas.ClassroomDoor + new Vector2(0, 1f));
            var hall = SchoolAreas.Def("hallway").Origin;
            if (here == "hallway")
            {
                string door = area == "lab" ? "classroom" : area;
                var x = SchoolLayout.HallDoors.FirstOrDefault(d => d.to == door).x;
                return hall + new Vector2(x, doorY);
            }
            return SchoolAreas.Def(here).Origin + new Vector2(0, doorY);
        }

        private Vector3 Lab(Vector3 point) => Route("lab", point);

        /// <summary>The one target the trail, the glows and "show me" use.</summary>
        /// <summary>A room picked on the map (05 §5.14): the trail leads there until the player arrives.</summary>
        public static string MapPin;

        public Vector3? Target()
        {
            if (cutscene) return null;
            if (MapPin != null)
            {
                if (Here == MapPin) MapPin = null;
                else return Route(MapPin, MapPin == "lab" ? (Vector3)game.Personal.SpawnPosition
                    : MapPin == "classroom" ? game.Dialogue.Teacher.transform.position : (Vector3)SchoolAreas.Def(MapPin).Origin);
            }
            switch (Beat)
            {
                case Beats.Classroom:
                case Beats.Demo: return Route("classroom", game.Dialogue.Teacher.transform.position);
                case Beats.ToLab: return Route("lab", game.Personal.SpawnPosition);
                case Beats.IdCard:
                case Beats.Goal: return null;
                case Beats.Shop:
                    if (Data.tools.Count == 0) return Lab(stage.BoardPoint);
                    return Lab(stage.BenchPoint);
                case Beats.Mixing:
                case Beats.Ana:
                case Beats.Investigation: return Lab(stage.BenchPoint);
                case Beats.Exhibition: return Route("exhibition", SchoolAreas.Def("exhibition").Origin + new Vector2(0, -1f));
                case Beats.NextGoal: return null;
            }
            if (Chapters.Ready) return Route("exhibition", SchoolAreas.Def("exhibition").Origin + new Vector2(0, -1f));
            return Chapters.Next?.Target();
        }

        /// <summary>The banner's second line: always one step.</summary>
        public static string StepText
        {
            get
            {
                if (Instance == null) return "";
                switch (Beat)
                {
                    case Beats.Goal:
                    case Beats.Mixing: return Chapters.Count < 2 ? "აღმოაჩინე ახალი რეაქცია მაგიდასთან" : "მესამე ექსპონატი მალე";
                    case Beats.Shop:
                        if (Data.tools.Count == 0 && Instance.shopSince >= 0 && Time.unscaledTime - Instance.shopSince > 30) return "ნახე შეკვეთის დაფა";
                        return Chapters.Count < 2 ? "აღმოაჩინე ახალი რეაქცია მაგიდასთან" : "ახალი ხელსაწყოთი ახალ აღმოჩენებს გააკეთებ";
                    case Beats.Ana: return Instance.anaWantsColour ? "აჩვენე ანას ფერის ცვლილება" : "აღმოაჩინე ახალი რეაქცია მაგიდასთან";
                    case Beats.Investigation: return Chapters.Count < 2 ? "აღმოაჩინე ახალი რეაქცია მაგიდასთან" : "მესამე ექსპონატი: პატარა გამოკვლევა";
                    case Beats.Exhibition: return "გამოფენის დარბაზისკენ!";
                }
                if (Chapters.Ready) return "გამოფენის დარბაზისკენ!";
                if (Data.chapter > Chapters.Last) return "იკვლიე, მორთე ლაბორატორია, დაეხმარე კლასელებს";
                return Chapters.Next?.Step() ?? "ახალი ექსპონატები მალე გაჩნდება";
            }
        }

        /// <summary>The teacher's one-line answer to "what should I do now?" (02 R8).</summary>
        public static string WhatNow
        {
            get
            {
                switch (Beat)
                {
                    case Beats.Classroom:
                    case Beats.Demo: return "მოდი ჩემს მაგიდასთან — რაღაც საინტერესოს გაჩვენებ!";
                    case Beats.ToLab: return "შენს ლაბორატორიას გაჩვენებ — უკანა კარისკენ წამოდი.";
                    case Beats.Shop when Data.tools.Count == 0: return "შეკვეთის დაფაზე ახალ ხელსაწყოს იყიდი.";
                }
                string step = StepText;
                return string.IsNullOrEmpty(step) ? "თავისუფლად იკვლიე — ყველაფერი შენს ლაბორატორიაში ინახება." : step + "." + (Benches.Hint != null ? " " + Benches.Hint : "");
            }
        }

        // ------------------------------------------------------------------ the beats

        private bool Free => !LabUI.AnyOpen && !game.Dialogue.IsOpen && !cutscene;

        private void Advance(int beat)
        {
            Data.openingBeat = beat;
            GameSaveManager.Instance.Commit();
            game.HUD.Refresh();
        }

        private IEnumerator Run()
        {
            while (Beat < Beats.Done)
            {
                int beat = Beat;
                switch (beat)
                {
                    case Beats.Classroom: yield return Classroom(); break;
                    case Beats.Demo: yield return Demo(); break;
                    case Beats.ToLab: yield return ToLab(); break;
                    case Beats.IdCard: yield return IdCard(); break;
                    case Beats.Goal: yield return Goal(); break;
                    case Beats.Mixing: yield return FreeMixing(); break;
                    case Beats.Shop: yield return Shop(); break;
                    case Beats.Ana: yield return AnaVisit(); break;
                    case Beats.Investigation: yield return Investigation(); break;
                    case Beats.Exhibition: yield return FirstExhibition(); break;
                    case Beats.NextGoal: yield return NextGoal(); break;
                    default: Advance(Beats.Done); break;
                }
                if (Beat == beat) yield return null; // a beat that did not advance waits a frame, never spins
            }
            yield return Chapter();
        }

        /// <summary>One short conversation (2 lines a page) with whoever stands in the current room.</summary>
        private IEnumerator Talk(ISpeaker who, string title, params string[] lines)
        {
            // Backing out of a key line offers it once more (05 §5.3), then lets it go.
            bool heard = false;
            for (int offer = 0; offer < 2 && !heard && !skipped; offer++)
            {
                if (offer > 0) yield return new WaitForSeconds(1.5f);
                yield return new WaitUntil(() => Free);
                if (skipped) yield break;
                game.Dialogue.Converse(who, title, () => game.Dialogue.Line(() => { heard = true; game.Dialogue.End(); }, lines));
                yield return new WaitUntil(() => !game.Dialogue.IsOpen);
            }
        }

        private ISpeaker Teacher()
        {
            if (game.Personal.Inside) return labTeacher;
            if (game.Areas.Current == "exhibition") return hallTeacher;
            return game.Dialogue.Teacher;
        }

        private void Say(string line) { if (bubble != null) bubble.text = line; if (labBubble != null) labBubble.text = line; }

        private IEnumerator Classroom()
        {
            Say("ახალი მოსწავლე ხარ? მოდი, რაღაც საინტერესოს გაჩვენებ!");
            Vector2 from = game.player.transform.position;
            float start = Time.unscaledTime, away = 0;
            bool moved = false;
            GhostHand thumb = null;
            while (true)
            {
                Vector2 feet = game.player.transform.position;
                if (!moved && Vector2.Distance(from, feet) > 1) moved = true;
                if (moved && thumb != null) Destroy(thumb.gameObject);
                if (!moved && thumb == null && Free && Time.unscaledTime - start > 3 && TouchControls.Instance != null) thumb = GhostHand.Circle(TouchControls.Instance.Pad, "გადაადგილდი");
                float distance = Vector2.Distance(feet, game.Dialogue.Teacher.transform.position);
                if (distance < 3.2f && Free && !game.Personal.Inside && !game.Areas.InArea) break;
                away = distance > 6 ? away + Time.unscaledDeltaTime : 0;
                if (away > 20) { away = 0; Say("აქეთ, აქეთ!"); Trail.Instance?.Pulse(); }
                yield return null;
            }
            if (thumb != null) Destroy(thumb.gameObject);
            Say("");
            Advance(Beats.Demo);
        }

        private IEnumerator Demo()
        {
            if (LabProgress.Has("peroxide") < 1) LabProgress.Give("peroxide", 1);
            if (LabProgress.Has("yeast") < 1) LabProgress.Give("yeast", 1);
            GameSaveManager.Instance.Commit();
            var bench = game.Bench;
            yield return Talk(game.Dialogue.Teacher, "მასწავლებელი", "ნახე: ზეჟანგს მე ჩავასხამ, საპონსა და ფერს დავამატებ.", "საფუარი კი შენ ჩაყარე!");
            float pourAt = 0;
            while (!LabProgress.Owns(Foam))
            {
                float distance = Vector2.Distance(game.player.transform.position, game.Dialogue.Teacher.transform.position);
                // Closing the bench is fine: walking back to her opens it again, and she pours again.
                if (!bench.IsOpen && Free && distance < 3.6f && !game.Areas.InArea && !game.Personal.Inside)
                {
                    Say("");
                    MixBenchUI.Allowed = new[] { "peroxide", "yeast" };
                    bench.Open();
                    pourAt = Time.unscaledTime + 0.7f;
                }
                else if (!bench.IsOpen && distance >= 3.6f) Say("კიდევ სცადე — მოდი!");
                // The teacher demonstrates once, then hands over the last ingredient: the yeast is the player's pour.
                if (bench.IsOpen && pourAt > 0 && Time.unscaledTime > pourAt) { pourAt = 0; bench.PourForPlayer("peroxide"); }
                yield return null;
            }
            MixBenchUI.Allowed = null;
            bool right = MixBenchUI.LastGuessRight;
            // Let the foam and the reaction strip play, then step back from the table.
            for (float t = 0; t < 8 && bench.IsOpen; t += Time.unscaledDeltaTime) yield return null;
            if (bench.IsOpen) bench.Close();
            Say("");
            yield return Talk(game.Dialogue.Teacher, "მასწავლებელი", right ? "ზუსტად გამოიცანი! ქაფი ამოვიდა." : "ვაუ — ქაფი ამოვიდა!",
                "საფუარმა ზეჟანგი დაშალა. ქაფი ჟანგბადის ბუშტუკებია.");
            Advance(Beats.ToLab);
            bool seen = false;
            CompletionCard.Discovery("სპილოს კბილის პასტა", "2H₂O₂ → 2H₂O + O₂↑", "საფუარი ზეჟანგს წამებში შლის.", 25, () => seen = true);
            yield return new WaitUntil(() => seen);
            yield return Talk(game.Dialogue.Teacher, "მასწავლებელი", "ასეთ ცნობისმოყვარე მოსწავლეს საკუთარი ლაბორატორია ეკუთვნის.",
                "ჩვენს სკოლაში ერთი ცარიელი ოთახი დგას. წამოდი, გაჩვენებ!");
            GoalBanner.Instance?.ShowMe();
        }

        private IEnumerator ToLab()
        {
            float idleFrom = Time.unscaledTime;
            Vector2 last = game.player.transform.position;
            while (!game.Personal.Inside)
            {
                Vector2 feet = game.player.transform.position;
                if (Vector2.Distance(feet, last) > 0.5f) { last = feet; idleFrom = Time.unscaledTime; }
                if (Time.unscaledTime - idleFrom > 5 && !Data.knowsChemistry) { idleFrom = Time.unscaledTime; Trail.Instance?.Pulse(); Say("უკანა კარისკენ წამოდი!"); }
                yield return null;
            }
            Say("");
            yield return new WaitForSecondsRealtime(0.6f);
            stage.PopShelf();
            yield return Talk(labTeacher, "მასწავლებელი", "ეს შენია. ყოველი აღმოჩენა აქ, თაროზე დაიდება.",
                "ახლა მტვრიანია, მაგრამ ერთ დღეს მთელი სკოლა აქ მოვა სანახავად.");
            stage.GlowBoard();
            Advance(Beats.IdCard);
        }

        private IEnumerator IdCard()
        {
            yield return new WaitUntil(() => game.Personal.Inside && Free);
            yield return Talk(labTeacher, "მასწავლებელი", "ლაბორატორიას ბარათი სჭირდება. მოდი, გაგიკეთოთ!");
            bool printed = false;
            game.Profile.OpenIdCard(() => printed = true);
            yield return new WaitUntil(() => printed);
            game.Personal.SetDoorName(LabTitle);
            Advance(Beats.Goal);
        }

        private IEnumerator Goal()
        {
            Chapters.Begin(1);
            Chapters.Pin(FoamExhibit);
            stage.Refresh();
            yield return Talk(labTeacher, "მასწავლებელი", "ორ კვირაში სკოლაში პირველი გამოფენაა. სამი ექსპონატი მოამზადე!",
                "შენი ქაფი უკვე პირველი ექსპონატია. დანარჩენ ორს შენ თვითონ აღმოაჩენ.");
            if (!Missions.Flag("starter_jars"))
            {
                foreach (var (id, count) in StarterJars) LabProgress.Give(id, count);
                Missions.Set("starter_jars");
            }
            Advance(Beats.Mixing);
        }

        /// <summary>Discoveries after the foam that show something (a "nothing happens" card is not an exhibit).</summary>
        private static IEnumerable<MixResult> NewDiscoveries() => Data.collection
            .Where(id => id.StartsWith("mix:", StringComparison.Ordinal) && id != Foam)
            .Select(id => Mixing.Results.FirstOrDefault(r => r.ID == id))
            .Where(r => r != null && r.Sign != MixSign.Nothing);

        /// <summary>Offers the newest unoffered discovery as exhibit 2, once each (02 beat 6).</summary>
        private IEnumerator OfferExhibit()
        {
            if (Data.chapter != 1 || Chapters.Count >= 2 || !Free) yield break;
            var candidate = NewDiscoveries().FirstOrDefault(r => !Missions.Flag("offered:" + r.ID));
            if (candidate == null) yield break;
            Data.missionFlags.Add("offered:" + candidate.ID);
            bool? yes = null;
            CompletionCard.Show("ექსპონატად დავამატოთ?", candidate.Title + " • " + Mixing.SignName(candidate.Sign), "კი", () => yes = true, "სხვას ვიპოვი", () => yes = false);
            yield return new WaitUntil(() => yes != null);
            if (yes == true) { Chapters.Pin(candidate.ID); stage.Refresh(); }
            GameSaveManager.Instance.Commit();
        }

        private IEnumerator FreeMixing()
        {
            float lastNew = Time.unscaledTime;
            int seen = NewDiscoveries().Count();
            int hints = 0;
            while (true)
            {
                yield return OfferExhibit();
                int now = NewDiscoveries().Count();
                if (now != seen) { seen = now; lastNew = Time.unscaledTime; hints = 0; MixBenchUI.HintJar = null; Say(""); }
                if (now >= 2 && Free) break;
                // A minute without a find: a jar that makes something new wiggles; a minute more and the teacher says it.
                float dry = Data.knowsChemistry ? 0 : Time.unscaledTime - lastNew;
                if (hints == 0 && dry > 60) { hints = 1; stage.Wiggle(); MixBenchUI.HintJar = MixBenchUI.JarToTry(); }
                if (hints == 1 && dry > 120)
                {
                    hints = 2;
                    string jar = MixBenchUI.JarToTry();
                    string line = !LabProgress.Owns(Mixing.Key("vinegar", "soda")) ? "ძმარი და სოდა სცადე — ხმაურიანი წყვილია!" : jar != null ? "ეს ქილა სცადე: " + Mixing.Get(jar).Name + "!" : "სხვა წყვილი სცადე!";
                    Say(line);
                    game.Bench.Hint("მასწავლებელი: „" + line + "“");
                }
                yield return null;
            }
            MixBenchUI.HintJar = null;
            Say("");
            Advance(Beats.Shop);
        }

        private IEnumerator Shop()
        {
            yield return new WaitUntil(() => Free && (game.Personal.Inside || !game.Areas.InArea));
            yield return Talk(Teacher(), "მასწავლებელი", "ქიმქოინები გროვდება! ახალი ხელსაწყოთი ახალ აღმოჩენებს გააკეთებ.",
                "კედელზე შეკვეთის დაფაა — ნახე, რა გინდა.");
            stage.GlowBoard();
            shopSince = Time.unscaledTime;
            // Ana knocks a minute after the first purchase, or a few minutes in if nothing was bought.
            float since = -1;
            while (true)
            {
                yield return OfferExhibit();
                if (since < 0 && Data.tools.Count > 0) since = Time.unscaledTime;
                if ((since >= 0 && Time.unscaledTime - since > 60 || Time.unscaledTime - shopSince > 240) && Free) break;
                yield return null;
            }
            Advance(Beats.Ana);
        }

        private static MixResult ColourShow => Data.collection.Select(id => Mixing.Results.FirstOrDefault(r => r.ID == id))
            .FirstOrDefault(r => r != null && r.Sign == MixSign.Colour && (r.A == "cabbage" || r.B == "cabbage"));

        private IEnumerator AnaVisit()
        {
            yield return new WaitUntil(() => game.Personal.Inside && Free);
            AmbientAudio.Instance?.Door();
            ana.Show(game.Personal.SpawnPosition + new Vector2(-1.4f, -0.2f));
            yield return Talk(ana, "ანა", "გამარჯობა! შენ ხარ ახალი? ამბობენ, საკუთარი ლაბორატორია გაქვსო!");
            if (Data.tools.Contains("cabbage"))
            {
                yield return Talk(ana, "ანა", "ფერებს აკეთებ? მაჩვენე! მე ფერები ყველაზე მეტად მიყვარს.");
                anaWantsColour = true;
                float since = Time.unscaledTime;
                while ((ColourShow == null || !Free) && Time.unscaledTime - since < 240) yield return null;
                anaWantsColour = false;
                var colour = ColourShow;
                if (colour != null)
                {
                    Emotes.Show(ana.transform, EmoteKind.Wow);
                    yield return Talk(ana, "ანა", "ვაუ! ეს ექსპონატად წაიღე — ყველას მოეწონება.", "გამოფენაზე შევხვდებით!");
                    var second = Chapters.Pins(1).Skip(1).FirstOrDefault();
                    if (second == null) Chapters.Pin(colour.ID);
                    else if (second != colour.ID) Chapters.Pin(colour.ID, second);
                }
                else yield return Talk(ana, "ანა", "კარგი, ფერები მერე მაჩვენე!", "გამოფენაზე შევხვდებით!");
            }
            else
            {
                yield return Talk(ana, "ანა", "ფერებიც შეიძლება აქ? როცა ფერებს აღმოაჩენ, დამიძახე!", "გამოფენაზე შევხვდებით!");
                Missions.Set("ana_note");
            }
            var state = Classmates.State("ana");
            state.friendship = Mathf.Max(state.friendship, Classmates.FriendshipSteps[1]);
            stage.Refresh();
            ana.Hide();
            GameSaveManager.Instance.Commit();
            Advance(Beats.Investigation);
        }

        private IEnumerator Investigation()
        {
            while (Chapters.Count < 2) { yield return OfferExhibit(); yield return null; }
            yield return new WaitUntil(() => game.Personal.Inside && Free);
            yield return Talk(labTeacher, "მასწავლებელი", "მესამე ექსპონატი პატარა გამოკვლევა იყოს. სამი უცნობი სითხე მაქვს.",
                Data.knowsChemistry ? "ეს ალბათ იცი — ერთი წამით დაამტკიცე!" : "ერთ-ერთი მჟავაა. გაარკვევ, რომელი?");
            bool solved = false;
            while (!solved)
            {
                bool closed = false;
                stage.Investigation(() => solved = true, () => closed = true);
                yield return new WaitUntil(() => closed);
                if (!solved) yield return new WaitUntil(() => game.Personal.Inside && Free && IdleSeconds > 3);
            }
            Data.chemCoins += 20;
            game.HUD.Coins(20);
            if (!Data.stamps.Contains("researcher")) Data.stamps.Add("researcher");
            Chapters.Pin(AcidTest);
            stage.Refresh();
            Advance(Beats.Exhibition);
        }

        private IEnumerator FirstExhibition()
        {
            yield return new WaitUntil(() => Free);
            bool? go = null;
            CompletionCard.Show("სამივე ექსპონატი მზადაა!", "გამოფენის დარბაზი გელოდება.", "წავიდეთ", () => go = true, "ცოტა ხანში", () => go = false);
            yield return new WaitUntil(() => go != null);
            if (go == false) yield return new WaitUntil(() => game.Areas.Current == "exhibition" && Free);
            yield return Exhibition(1);
            Advance(Beats.NextGoal);
        }

        private IEnumerator NextGoal()
        {
            yield return new WaitUntil(() => Free);
            yield return Talk(Teacher(), "მასწავლებელი", "შემდეგი გამოფენა — ელემენტების გალერეაა. სამყარო სულ რაღაც ასიოდე ელემენტისგან შედგება!",
                "ექსპონატები თვითონ აირჩიე — აი, რამდენიმე იდეა.");
            Chapters.Begin(2);
            yield return Ideas();
            hallTeacher.Hide();
            game.HUD.Notify("შეკვეთები: დამატებითი ქოინები");
            Advance(Beats.Done);
        }

        private IEnumerator Ideas()
        {
            bool done = false;
            CompletionCard.Ideas("რა შემიძლია გავაკეთო?", Chapters.Ideas, idea => { Chapters.Focus = idea.ID; GoalBanner.Instance?.ShowMe(); }, () => done = true);
            yield return new WaitUntil(() => done);
        }

        /// <summary>After the opening: finished options pin themselves, each with a small card; three open the exhibition.</summary>
        private IEnumerator Chapter()
        {
            while (true)
            {
                yield return new WaitForSecondsRealtime(0.5f);
                if (!Free) continue;
                var pinned = Chapters.Settle();
                if (pinned != null)
                {
                    pinned.Pinned?.Invoke();
                    GameSaveManager.Instance.Commit();
                    bool closed = false;
                    var next = Chapters.Next;
                    CompletionCard.Show("ექსპონატი მზადაა!", pinned.Title + (Chapters.Ready ? "" : next != null ? "\nშემდეგი: " + next.Step() : ""),
                        Chapters.Ready ? "კარგი" : "წავიდეთ", () => { closed = true; if (!Chapters.Ready) GoalBanner.Instance?.ShowMe(); },
                        Chapters.Ready ? null : "კიდევ ვიკვლევ", () => closed = true, null, "+" + Chapters.PinCoins + " ქიმქოინი");
                    yield return new WaitUntil(() => closed);
                    continue;
                }
                if (Chapters.Ready)
                {
                    bool? go = null;
                    CompletionCard.Show("სამივე ექსპონატი მზადაა!", "გამოფენის დარბაზი გელოდება.", "წავიდეთ", () => go = true, "ცოტა ხანში", () => go = false);
                    yield return new WaitUntil(() => go != null);
                    if (go == false) yield return new WaitUntil(() => game.Areas.Current == "exhibition" && Free);
                    int number = Data.chapter;
                    yield return Exhibition(number);
                    Chapters.Begin(number + 1);
                    if (number == Chapters.Last) yield return Ending();
                    hallTeacher.Hide();
                    continue;
                }
                // Later in the game hints wait 30 s (the banner breathes), then the banner's step line points at the ideas
                // (IdeasHint); the ideas card opens only by choice, never on its own.
            }
        }

        // ------------------------------------------------------------------ the exhibition

        private IEnumerator Exhibition(int chapter)
        {
            cutscene = true;
            yield return Fade(1);
            if (game.Personal.Inside) game.Personal.Move(true);
            game.Areas.Move("exhibition"); // always: Current can still say "exhibition" after a trip straight home to the lab
            var hall = SchoolAreas.Def("exhibition").Origin;
            var body = game.player.GetComponent<Rigidbody2D>();
            body.position = hall + new Vector2(0, -2.6f) - game.player.GetComponent<BoxCollider2D>().offset;
            game.player.SetMovement(Vector2.up);
            Physics2D.SyncTransforms();
            stage.BuildCases();
            hallTeacher.Show(hall + new Vector2(0, 0.2f));
            ana.Show(hall + new Vector2(-3.2f, -1.2f));
            luka.Show(hall + new Vector2(3.2f, -1.2f));
            Letterbox(true);
            yield return Fade(0);
            cutscene = false;
            // Skippable after the first exhibition ever (05 §5.16).
            var skip = chapter > 1 ? ExhibitionScene.Skip(() => { skipped = true; game.Dialogue.End(); }) : null;
            if (chapter == 1) yield return Talk(luka, "ლუკა", "არაუშავს… ახალბედისთვის.");
            string before = LabProgress.RankTitles[Mathf.Clamp(Data.rank, 0, LabProgress.RankTitles.Length - 1)];
            Data.rank = Mathf.Max(Data.rank, Mathf.Min(Chapters.All.FirstOrDefault(c => c.Number == chapter)?.Rank ?? chapter, LabProgress.RankTitles.Length - 1));
            string after = LabProgress.RankTitles[Data.rank];
            bool promoted = after != before;
            if (chapter == Chapters.Last) yield return Talk(hallTeacher, "ჟიური", JudgeLines());
            yield return Talk(hallTeacher, "მასწავლებელი", chapter == 1 ? "ჩვენს სკოლას ახალი ლაბორანტი ჰყავს!"
                : promoted ? "ყოჩაღ! გამოფენა ყველას მოეწონა. ახალი წოდება: " + after + "!" : "ყოჩაღ! ეს გამოფენა ყველაზე ლამაზი იყო. სათბური შენი წყალობით ყვავის!");
            if (skip != null) Destroy(skip);
            skipped = false;
            if (chapter == Chapters.Last && !Data.stamps.Contains("legend")) Data.stamps.Add("legend");
            int reward = Chapters.All.FirstOrDefault(c => c.Number == chapter)?.Reward ?? 0;
            Data.chemCoins += reward;
            if (chapter == 1 && !Data.ownedLabItems.Contains("fair_trophy"))
            {
                Data.ownedLabItems.Add("fair_trophy");
                game.Personal.PlaceAnywhere("fair_trophy");
            }
            GameSaveManager.Instance.Commit();
            bool closed = false;
            var card = CompletionCard.Show(promoted ? "ახალი წოდება!" : "გამოფენა დასრულდა!", chapter == 1 ? "ბრინჯაოს თასი შენს ლაბორატორიაშია." : "", "მშვენიერია!", () => closed = true,
                null, null, null, "+" + reward + " ქიმქოინი", new Color32(176, 122, 30, 255));
            ExhibitionScene.FlipRank(card, before, after);
            for (float clap = 0; !closed; clap -= Time.unscaledDeltaTime)
            {
                if (clap <= 0) { clap = 0.4f; ana.Pulse(); if (UnityEngine.Random.value < 0.2f) Emotes.Show(ana.transform, EmoteKind.Heart); }
                yield return null;
            }
            Letterbox(false);
            if (chapter == 1) yield return ExhibitionScene.FlyHome(DecorArt.Decor("fair_trophy"), game.HUD.LabKeyButton);
            ana.Hide(); luka.Hide();
            game.HUD.Refresh();
        }

        /// <summary>
        /// The Grand Fair judges (03 §3.6): lines from the player's own history (top five, olympiad, friends).
        /// No fail state: three tiers of praise, every fair is a win.
        /// </summary>
        public static string[] JudgeLines()
        {
            var top = Mixing.Results.Where(r => Missions.Flag("top5:" + r.ID)).Select(r => r.Title).Take(2).ToList();
            int friends = Friends, tier = (Data.olympiadScore >= 8 ? 1 : 0) + (friends >= 4 ? 1 : 0) + (Data.collection.Count >= 30 ? 1 : 0);
            string first = top.Count > 0 ? "„" + string.Join("“ და „", top) + "“ — ჟიურიმ ეს სტენდთან დიდხანს უყურა." : "შენმა სტენდმა ჟიური გააოცა.";
            string second = tier >= 2 ? "ასეთი მკვლევარი სკოლას დიდი ხანია არ ჰყოლია. პირველი ადგილი!"
                : tier == 1 ? "ცოდნაც და გულიც — ორივე ჩანს შენს ნამუშევარში. პირველი ადგილი!"
                : "ყოველი ცდა ნაბიჯი იყო — და აი, აქ ხარ. პირველი ადგილი!";
            return new[] { first, second };
        }

        /// <summary>The ending (03 §3.6): the legend's stamp, credits over the player's own exhibits, then free play.</summary>
        private IEnumerator Ending()
        {
            cutscene = true;
            yield return ExhibitionScene.Credits();
            cutscene = false;
            bool closed = false;
            CompletionCard.Show("სკოლის ლეგენდა", "შენი ლაბორატორია. შენი აღმოჩენები.\nკვლევა გრძელდება!", "გავაგრძელოთ", () => closed = true,
                null, null, LabProgress.RankTitles[LabProgress.RankTitles.Length - 1], null, new Color32(176, 122, 30, 255));
            yield return new WaitUntil(() => closed);
            Ended = true;
        }

        /// <summary>True once the ending has played this session (checks).</summary>
        public static bool Ended { get; private set; }

        private static void Letterbox(bool on) => ScreenFade.Letterbox(on);
        private static IEnumerator Fade(float to) => ScreenFade.To(to);

        // ------------------------------------------------------------------ stand-ins and per frame

        private StandIn Guest(string name, string id, SpriteRenderer fallback)
        {
            var npc = game.Classmates.FirstOrDefault(n => n.Def.ID == id);
            return StandIn.Create(name, id, npc != null ? npc.Voice : 1, npc != null ? npc.transform.Find("Sprite").GetComponent<SpriteRenderer>() : fallback);
        }

        /// <summary>A solved mystery: its owner gains a heart at once, then drops in to say what it means to them (04 §9).</summary>
        public void Thank(Mystery m)
        {
            var state = Classmates.State(m.OwnerID);
            state.friendship = Mathf.Max(state.friendship, Classmates.FriendshipSteps[Mathf.Min(Classmates.Level(state) + 1, Classmates.FriendshipSteps.Length - 1)]);
            StartCoroutine(Thanks(m));
        }

        private IEnumerator Thanks(Mystery m)
        {
            yield return new WaitUntil(() => Free);
            var guest = Guest(m.Owner, m.OwnerID, null);
            guest.Show(game.Personal.Inside ? (Vector2)game.Personal.SpawnPosition + new Vector2(-1.4f, -0.2f) : (Vector2)game.player.transform.position + new Vector2(1.4f, 0));
            Emotes.Show(guest.transform, EmoteKind.Heart);
            yield return Talk(guest, m.Owner, m.Thanks);
            Destroy(guest.gameObject);
            game.HUD.Notify("+1 გული: " + m.Owner);
        }

        private void BuildStandIns()
        {
            var teacherArt = game.Dialogue.Teacher.transform.Find("Sprite")?.GetComponent<SpriteRenderer>() ?? game.Dialogue.Teacher.GetComponentInChildren<SpriteRenderer>();
            labTeacher = StandIn.Create("მასწავლებელი", "teacher", 1f, teacherArt);
            hallTeacher = StandIn.Create("მასწავლებელი", "teacher", 1f, teacherArt);
            // Wherever she stands she answers „რა ვქნა ახლა?" (02 R8).
            foreach (var teacher in new[] { labTeacher, hallTeacher })
            {
                var who = teacher;
                WorldInteractable.Create(who.transform, new Vector2(0, -0.2f), new Vector2(2, 1.8f), 3.2f, () => "[E] მასწავლებელი",
                    () => game.Dialogue.Converse(who, "მასწავლებელი", game.Dialogue.OpeningMenu), () => Free || game.Dialogue.IsOpen);
            }
            ana = Guest("ანა", "ana", teacherArt);
            luka = Guest("ლუკა", "luka", teacherArt);
        }

        private void Update()
        {
            // The teacher keeps the new student company in the lab during the opening.
            bool teacherInLab = Beat >= Beats.ToLab && Beat <= Beats.NextGoal && game.Personal.Inside;
            if (teacherInLab && !labTeacher.gameObject.activeSelf) labTeacher.Show(game.Personal.SpawnPosition + new Vector2(2.2f, -0.6f));
            else if (!teacherInLab && labTeacher.gameObject.activeSelf) labTeacher.Hide();
            if (Time.unscaledTime < nextProgressCheck) return;
            nextProgressCheck = Time.unscaledTime + 0.5f;
            long mark = Data.chemCoins + 1000L * Data.collection.Count + 100000L * Data.exhibits.Count + 10000000L * Data.openingBeat;
            Vector2 feet = game.player.transform.position;
            if (mark != progressMark || (feet - lastFeet).sqrMagnitude > 0.04f || !Free) { progressMark = mark; lastFeet = feet; lastProgress = Time.unscaledTime; }
            Hesitate();
        }
        private Vector2 lastFeet;
        private int hintStep;
        private GhostHand hintHand;

        /// <summary>Hesitating in the opening (02 §6), from the first free mixing on: the target moves at 5 s, a hand shows the control at 10, the teacher says it at 15.</summary>
        private void Hesitate()
        {
            if (Beat < Beats.Mixing || Beat >= Beats.Done || Data.knowsChemistry || IdleSeconds < 5)
            {
                if (hintStep == 3) Say("");
                if (hintHand != null) Destroy(hintHand.gameObject);
                hintStep = 0;
                return;
            }
            var target = Target();
            if (target == null) return;
            if (hintStep == 0)
            {
                hintStep = 1;
                Trail.Instance?.Pulse();
                if (Vector2.Distance(target.Value, stage.BenchPoint) < 0.5f) stage.Wiggle(); else Teacher().Pulse();
            }
            else if (hintStep == 1 && IdleSeconds > 10 && TouchControls.Instance != null)
            {
                hintStep = 2;
                var use = TouchControls.Instance.Action;
                hintHand = use != null ? GhostHand.Drag(use, null) : GhostHand.Circle(TouchControls.Instance.Pad, "გადაადგილდი");
            }
            else if (hintStep == 2 && IdleSeconds > 15) { hintStep = 3; Say(WhatNow); }
        }
    }

    /// <summary>Georgian grammar for player names.</summary>
    public static class Georgian
    {
        /// <summary>
        /// "X's": ნიკოლოზი → ნიკოლოზის, ანა → ანას, თამარ → თამარის.
        /// shortcut: the simple vowel rule; exceptions need a Georgian teacher's review of ~30 names before release.
        /// </summary>
        public static string Genitive(string name)
        {
            name = (name ?? "").Trim();
            if (name.Length == 0) return name;
            char last = name[name.Length - 1];
            if (last == 'ი') return name.Substring(0, name.Length - 1) + "ის";
            if ("აეოუ".IndexOf(last) >= 0) return name + "ს";
            return name + "ის";
        }

        public static readonly string[] DiceNames = { "ნიკოლოზი", "ნინო", "დავითი", "ელენე", "საბა", "თამარი", "ილია", "სოფო", "გაბრიელი", "ბარბარე", "ლაშა", "ნუცა" };
    }

    /// <summary>
    /// A character standing in a room the real NPC is not in (the teacher in your lab, Ana at your door, the exhibition
    /// crowd). It talks through the normal dialogue sheet with the right portrait.
    /// </summary>
    public sealed class StandIn : MonoBehaviour, ISpeaker
    {
        public string Portrait { get; private set; }
        public bool Talking { get; set; }
        public float Voice { get; private set; }
        private Transform body;
        private float hop;

        public static StandIn Create(string name, string portrait, float voice, SpriteRenderer source)
        {
            var go = new GameObject(name + " (სტუმარი)");
            var art = new GameObject("Sprite", typeof(SpriteRenderer));
            art.transform.SetParent(go.transform, false);
            var renderer = art.GetComponent<SpriteRenderer>();
            if (source != null) { renderer.sprite = source.sprite; renderer.sharedMaterial = source.sharedMaterial; renderer.color = source.color; }
            go.AddComponent<UnityEngine.Rendering.SortingGroup>();
            var self = go.AddComponent<StandIn>();
            self.Portrait = portrait; self.Voice = voice; self.body = art.transform;
            AcademyArt.ContactShadow(go.transform, Vector2.zero, 1.1f);
            go.SetActive(false);
            return self;
        }

        public void Show(Vector2 at)
        {
            transform.position = at;
            // In the lab, the furniture's depth rule (lower on screen in front); elsewhere the teacher's own layer.
            var lab = LabGame.Instance.Personal;
            bool inLab = Vector2.Distance(at, lab.RoomOrigin) < 40;
            GetComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder = inLab ? -50 - Mathf.RoundToInt((at.y - lab.RoomOrigin.y) * 10) : 8;
            gameObject.SetActive(true);
        }
        public void Hide() => gameObject.SetActive(false);
        public void Pulse() => hop = 1;

        private void Update()
        {
            hop = Mathf.MoveTowards(hop, 0, Time.unscaledDeltaTime * 6);
            body.localPosition = new Vector3(0, hop * 0.08f + (Talking ? Mathf.Abs(Mathf.Sin(Time.unscaledTime * 3)) * 0.03f : 0), 0);
        }
    }
}
