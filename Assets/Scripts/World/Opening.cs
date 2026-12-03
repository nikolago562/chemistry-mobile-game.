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
        /// <summary>The redesign flag. The old flow (coach, coat, Act 1) runs when this is off.</summary>
        public static bool Enabled = true;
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
        public static bool ShowCoins => !Enabled || Beat >= Beats.ToLab;
        public static bool ShowJournal => !Enabled || Beat >= Beats.Goal;
        public static bool ShowBanner => Enabled && GameSaveManager.Instance != null && Data.chapter >= 1;
        public static bool LabOpen => !Enabled || Beat >= Beats.ToLab;

        private LabGame game;
        private LabStage stage;
        private StandIn labTeacher, hallTeacher, ana, luka;
        private TMPro.TMP_Text bubble;
        private Image fade, barTop, barBottom;
        private bool cutscene, anaWantsColour;
        private float lastProgress, nextProgressCheck, shopSince = -1;
        private long progressMark = -1;

        /// <summary>Seconds since the last coin, discovery, exhibit or beat change (hints wait for hesitation).</summary>
        public float IdleSeconds => Time.unscaledTime - lastProgress;
        public LabStage Stage => stage;

        /// <summary>A brand-new v4 save starts playing at once: no form, no coat closet (02 R1).</summary>
        public static void Prepare(GameSaveData data)
        {
            if (!Enabled || data.openingBeat > 0 || data.profileCompleted) return;
            data.openingBeat = Beats.Classroom;
            data.profileCompleted = data.tutorialCompleted = data.starterCoatCollected = true;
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
            BuildOverlay();
            PersonalLab.Label(game.Dialogue.Teacher.transform, "bubble", new Vector2(0, 3.6f), LabUI.Paper);
            bubble = game.Dialogue.Teacher.transform.Find("bubble").GetComponentInChildren<TMPro.TMP_Text>();
            bubble.text = "";

            // Resume rules (02 §9): the demo restarts; from beat 3 on the player always wakes up in their own lab.
            if (Beat == Beats.Demo) Data.openingBeat = LabProgress.Owns(Foam) ? Beats.ToLab : Beats.Classroom;
            if (Beat >= Beats.Goal) game.Personal.SetDoorName(LabTitle);
            if (Beat > Beats.ToLab) game.Personal.Move(false);
            JournalHub.Apply();
            StartCoroutine(Run());
        }

        public static string LabTitle => Georgian.Genitive(string.IsNullOrWhiteSpace(Data.playerName) ? "ჩემი" : Data.playerName) + " ლაბორატორია";

        private void OnDestroy()
        {
            if (Instance != this) return;
            Instance = null;
            Missions.Guide = null;
            MixBenchUI.Allowed = null;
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
                        new Exhibit { ID = "triple_bond", Title = "სამმაგი ბმა", Step = () => "ააწყვე მოლეკულა სამმაგი ბმით (N2 ან HCN)",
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
                        new Exhibit { ID = "my_crystal", Title = "ჩემი კრისტალი", Step = () => "ხსნარების ქვაბში გაზარდე კრისტალი",
                            Done = () => Has(Kits.Solutions, "saltcrystals") || Has(Kits.Solutions, "bluecrystals"), Target = () => Station(StationType.SolutionStation) },
                        new Exhibit { ID = "saturated", Title = "ნაჯერი ხსნარი", Step = () => "იპოვე, რამდენი იხსნება ცივში და ცხელში: ნაჯერი ხსნარი და სიროფი",
                            Done = () => Has(Kits.Solutions, "saturated") && Has(Kits.Solutions, "syrup"), Target = () => Station(StationType.SolutionStation) },
                        Many("ph_rainbow", "pH-ის ცისარტყელა", "pH ნაყენებით ექვსი სხვადასხვა ფერი მიიღე", Kits.Potions, 6),
                        Many("colour_race", "ფერების რბოლა", "ფერების ლაბორატორიის „ფერების რბოლაში“ დაყავი ანას მელანი", LabKits.Paper, 1),
                        new Exhibit { ID = "steam_wheel", Title = "სათბურის ორთქლის ბორბალი", Step = () => "ხსნარების მაგიდის თერმოსტატზე წყალი ადუღე — ორთქლი ბორბალს დაატრიალებს",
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
            new Exhibit { ID = id, Title = title, Step = () => step, Done = () => Has(kit, find), Target = () => KitPoint(kit, false) };
        private Exhibit Many(string id, string title, string step, Kit kit, int needed, bool lab = false) =>
            new Exhibit { ID = id, Title = title, Step = () => step + (needed > 1 ? ": " + Mathf.Min(Finds(kit), needed) + "/" + needed : ""), Done = () => Finds(kit) >= needed, Target = () => KitPoint(kit, lab) };
        private Exhibit Board(string id, string title, string step, Action start) =>
            new Exhibit { ID = id, Title = title, Step = () => step, Done = () => Missions.Flag(id), Target = () => Lab(stage.NotesPoint), Start = start };
        private Exhibit Solve(string id)
        {
            var m = Mysteries.Get(id);
            return new Exhibit { ID = m.ID, Title = m.Title, Step = () => m.Owner + "ს გამოკვლევა: ჩანაწერების დაფა ლაბორატორიაში", Done = () => m.Solved,
                Target = () => Lab(stage.NotesPoint), Start = () => stage.Investigate(m) };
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
                if (!Enabled || Instance == null) return "";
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
                return string.IsNullOrEmpty(step) ? "თავისუფლად იკვლიე — ყველაფერი შენს ლაბორატორიაში ინახება." : step + ".";
            }
        }

        /// <summary>The teacher's talk zone during beats 1–2 just starts the demo (the walk there is the input).</summary>
        public bool TeacherTapped() => Beat <= Beats.Demo;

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
            yield return new WaitUntil(() => Free);
            game.Dialogue.Converse(who, title, () => game.Dialogue.Line(game.Dialogue.End, lines));
            yield return new WaitUntil(() => !game.Dialogue.IsOpen);
        }

        private ISpeaker Teacher()
        {
            if (game.Personal.Inside) return labTeacher;
            if (game.Areas.Current == "exhibition") return hallTeacher;
            return game.Dialogue.Teacher;
        }

        private void Say(string line) { if (bubble != null) bubble.text = line; }

        private IEnumerator Classroom()
        {
            Say("ახალი მოსწავლე ხარ? მოდი, რაღაც საინტერესოს გაჩვენებ!");
            Vector2 from = game.player.transform.position;
            float start = Time.unscaledTime, away = 0;
            bool moved = false, hinted = false;
            while (true)
            {
                Vector2 feet = game.player.transform.position;
                if (!moved && Vector2.Distance(from, feet) > 1) moved = true;
                if (!moved && !hinted && Time.unscaledTime - start > 3 && !Data.knowsChemistry) { hinted = true; game.HUD.Notify("გადაადგილდი: ჯოისტიკით ან იატაკზე შეხებით"); }
                float distance = Vector2.Distance(feet, game.Dialogue.Teacher.transform.position);
                if (distance < 3.2f && Free && !game.Personal.Inside && !game.Areas.InArea) break;
                away = distance > 6 ? away + Time.unscaledDeltaTime : 0;
                if (away > 20) { away = 0; Say("აქეთ, აქეთ!"); Trail.Instance?.Pulse(); }
                yield return null;
            }
            Say("");
            Advance(Beats.Demo);
        }

        private IEnumerator Demo()
        {
            if (LabProgress.Has("peroxide") < 1) LabProgress.Give("peroxide", 1);
            if (LabProgress.Has("yeast") < 1) LabProgress.Give("yeast", 1);
            GameSaveManager.Instance.Commit();
            var bench = game.Lessons.Bench;
            yield return Talk(game.Dialogue.Teacher, "მასწავლებელი", "ეს წყალბადის ზეჟანგია. ჩაასხი კოლბაში.", "ახლა — საფუარი. რას ფიქრობ, რა მოხდება?");
            MixBenchUI.Allowed = new[] { "peroxide", "yeast" };
            while (!LabProgress.Owns(Foam))
            {
                float distance = Vector2.Distance(game.player.transform.position, game.Dialogue.Teacher.transform.position);
                // Closing the bench is fine: walking back to her opens it again.
                if (!bench.IsOpen && Free && distance < 3.6f && !game.Areas.InArea && !game.Personal.Inside) { Say(""); bench.Open(); }
                else if (!bench.IsOpen && distance >= 3.6f) Say("კიდევ სცადე — მოდი!");
                yield return null;
            }
            MixBenchUI.Allowed = null;
            bool right = MixBenchUI.LastGuessRight;
            // Let the reaction strip and the bench's own card play, then step back from the table.
            for (float t = 0; t < 5.5f && bench.IsOpen; t += Time.unscaledDeltaTime) yield return null;
            if (bench.IsOpen) bench.Close();
            Say("");
            yield return Talk(game.Dialogue.Teacher, "მასწავლებელი", right ? "ზუსტად! ქაფი ამოვიდა." : "ხომ არ ელოდი? ქაფი ამოვიდა!",
                "ხედავ? საფუარმა ზეჟანგი წამებში დაშალა — წყლად და ჟანგბადად.",
                "ქაფი ჟანგბადის ბუშტუკებია. საფუარი კი კატალიზატორია — თვითონ არ იხარჯება.");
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
            bool hinted = false;
            while (true)
            {
                yield return OfferExhibit();
                int now = NewDiscoveries().Count();
                if (now != seen) { seen = now; lastNew = Time.unscaledTime; }
                if (now >= 2 && Free) break;
                if (!hinted && Time.unscaledTime - lastNew > 60 && !Data.knowsChemistry) { hinted = true; stage.Wiggle(); game.HUD.Notify("მასწავლებელი: „ძმარი და სოდა სცადე — ხმაურიანი წყვილია!“"); }
                yield return null;
            }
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
            float nextHint = 0;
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
                // Later in the game hints wait 30 s and offer ideas, never an arrow (02 §6).
                if (IdleSeconds > 30 && Time.unscaledTime > nextHint && Chapters.Ideas.Length > 0)
                {
                    nextHint = Time.unscaledTime + 120;
                    Trail.Instance?.Pulse();
                }
            }
        }

        // ------------------------------------------------------------------ the exhibition

        private IEnumerator Exhibition(int chapter)
        {
            cutscene = true;
            yield return Fade(1);
            if (game.Personal.Inside) game.Personal.Move(true);
            if (game.Areas.Current != "exhibition") game.Areas.Move("exhibition");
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
            if (chapter == 1) yield return Talk(luka, "ლუკა", "არაუშავს… ახალბედისთვის.");
            string before = LabProgress.RankTitles[Mathf.Clamp(Data.rank, 0, LabProgress.RankTitles.Length - 1)];
            Data.rank = Mathf.Max(Data.rank, Mathf.Min(Chapters.All.FirstOrDefault(c => c.Number == chapter)?.Rank ?? chapter, LabProgress.RankTitles.Length - 1));
            string after = LabProgress.RankTitles[Data.rank];
            bool promoted = after != before;
            if (chapter == Chapters.Last) yield return Talk(hallTeacher, "ჟიური", JudgeLines());
            yield return Talk(hallTeacher, "მასწავლებელი", chapter == 1 ? "ჩვენს სკოლას ახალი ლაბორანტი ჰყავს!"
                : promoted ? "ყოჩაღ! გამოფენა ყველას მოეწონა. ახალი წოდება: " + after + "!" : "ყოჩაღ! ეს გამოფენა ყველაზე ლამაზი იყო. სათბური შენი წყალობით ყვავის!");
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
            CompletionCard.Show(promoted ? "ახალი წოდება!" : "გამოფენა დასრულდა!", (promoted ? before + "  →  " + after : "წოდება: " + after) + (chapter == 1 ? "\nბრინჯაოს თასი შენს ლაბორატორიაშია." : ""), "მშვენიერია!", () => closed = true,
                null, null, after, "+" + reward + " ქიმქოინი", new Color32(176, 122, 30, 255));
            yield return new WaitUntil(() => closed);
            Letterbox(false);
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
            var lines = new List<string>();
            for (int c = 1; c <= Chapters.Last; c++)
            {
                var pins = Chapters.Pins(c).Select(LabStage.ExhibitName).ToList();
                if (pins.Count > 0) lines.Add("<b>" + Chapters.GoalTitle(c) + "</b>: " + string.Join(", ", pins));
            }
            bool closed = false;
            CompletionCard.Show("სკოლის ლეგენდა", string.Join("\n", lines) + "\n\nშენი ლაბორატორია. შენი აღმოჩენები.\nკვლევა გრძელდება!", "გავაგრძელოთ", () => closed = true,
                null, null, LabProgress.RankTitles[LabProgress.RankTitles.Length - 1], null, new Color32(176, 122, 30, 255));
            yield return new WaitUntil(() => closed);
            Ended = true;
        }

        /// <summary>True once the ending has played this session (checks).</summary>
        public static bool Ended { get; private set; }

        private void BuildOverlay()
        {
            Image Bar(string name, Vector2 anchor)
            {
                var image = LabUI.Panel(LabUI.Root, name, Color.black);
                image.sprite = null;
                var r = image.rectTransform;
                r.anchorMin = new Vector2(0, anchor.y); r.anchorMax = new Vector2(1, anchor.y); r.pivot = new Vector2(0.5f, anchor.y);
                r.sizeDelta = new Vector2(0, 60); r.anchoredPosition = Vector2.zero;
                image.gameObject.SetActive(false);
                return image;
            }
            barTop = Bar("კინოს ზოლი", new Vector2(0, 1));
            barBottom = Bar("კინოს ზოლი", new Vector2(0, 0));
            fade = LabUI.Panel(LabUI.Root, "ჩაბნელება", new Color(0, 0, 0, 0));
            fade.sprite = null;
            LabUI.Fill(fade.rectTransform);
            fade.gameObject.SetActive(false);
        }

        private void Letterbox(bool on)
        {
            barTop.gameObject.SetActive(on); barBottom.gameObject.SetActive(on);
            if (on) { barTop.transform.SetAsLastSibling(); barBottom.transform.SetAsLastSibling(); }
        }

        private IEnumerator Fade(float to)
        {
            fade.gameObject.SetActive(true);
            fade.transform.SetAsLastSibling();
            float from = fade.color.a;
            for (float t = 0; t < 0.4f; t += Time.unscaledDeltaTime)
            {
                fade.color = new Color(0, 0, 0, Mathf.Lerp(from, to, t / 0.4f));
                yield return null;
            }
            fade.color = new Color(0, 0, 0, to);
            fade.gameObject.SetActive(to > 0);
        }

        // ------------------------------------------------------------------ stand-ins and per frame

        private void BuildStandIns()
        {
            var teacherArt = game.Dialogue.Teacher.transform.Find("Sprite")?.GetComponent<SpriteRenderer>() ?? game.Dialogue.Teacher.GetComponentInChildren<SpriteRenderer>();
            SpriteRenderer Art(string id) => game.Classmates.FirstOrDefault(n => n.Def.ID == id)?.transform.Find("Sprite")?.GetComponent<SpriteRenderer>() ?? teacherArt;
            labTeacher = StandIn.Create("მასწავლებელი", "teacher", 1f, teacherArt);
            hallTeacher = StandIn.Create("მასწავლებელი", "teacher", 1f, teacherArt);
            ana = StandIn.Create("ანა", "ana", game.Classmates.FirstOrDefault(n => n.Def.ID == "ana")?.Voice ?? 1.2f, Art("ana"));
            luka = StandIn.Create("ლუკა", "luka", game.Classmates.FirstOrDefault(n => n.Def.ID == "luka")?.Voice ?? 0.9f, Art("luka"));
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
            if (mark != progressMark) { progressMark = mark; lastProgress = Time.unscaledTime; }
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
