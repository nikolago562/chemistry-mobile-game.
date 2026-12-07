using System;
using System.Collections;
using System.Linq;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// Act 2, "Tiny building blocks": first atoms at the atom table, three mystery samples in the
    /// storage room, flame colours at the storage burner and the showpiece element gallery in the
    /// hallway (Mariam gives a rare mineral). Runs after Act 1 in the same mission list.
    /// </summary>
    public sealed class ActTwo : MonoBehaviour
    {
        public static Mission FirstAtoms, Boxes, Flames, Gallery;
        // Room-local positions in open floor (storage props sit along the walls).
        public static readonly Vector2[] BoxPoints = { new Vector2(-2.6f, 0.6f), new Vector2(0, 0.6f), new Vector2(2.6f, 0.6f) };
        public static readonly Vector2 BurnerPoint = new Vector2(0, -2.4f), GalleryPoint = new Vector2(-1.2f, SchoolLayout.HallFront + 1.0f);

        /// <summary>Mystery samples: what you see, the right element, the three choices and the line that names it.</summary>
        public static readonly (string look, string answer, string[] options, string why)[] Samples =
        {
            ("რბილი, ვერცხლისფერი ლითონი. ზეთში ინახება, რადგან წყალთან შიშინებს.", "ნატრიუმი", new[] { "რკინა", "ნატრიუმი", "ოქრო" },
                "ნატრიუმი ისეთი აქტიურია, რომ ჰაერსა და წყალს ერიდება. ცხრილში პირველ ჯგუფშია."),
            ("შავი და რბილი. ქაღალდზე ნაცრისფერ კვალს ტოვებს.", "ნახშირბადი", new[] { "ნახშირბადი", "გოგირდი", "სპილენძი" },
                "ფანქრის გრაფიტი სუფთა ნახშირბადია. ალმასიც ნახშირბადია, ოღონდ სხვანაირად დალაგებული."),
            ("უფერო აირი ბუშტში. ბუშტი ჭერისკენ მიიწევს.", "ჰელიუმი", new[] { "ჟანგბადი", "აზოტი", "ჰელიუმი" },
                "ჰელიუმი ჰაერზე მსუბუქია და არაფერთან რეაგირებს: ის კეთილშობილი აირია."),
        };
        /// <summary>Flame-test salts: flame colour, its name, the metal, the choices and the line that names it.</summary>
        public static readonly (Color flame, string colour, string answer, string[] options, string why)[] Salts =
        {
            (new Color(0.95f, 0.2f, 0.2f), "წითელი", "სტრონციუმი", new[] { "სტრონციუმი", "ნატრიუმი", "სპილენძი" }, "წითელი ალი სტრონციუმისაა. სასიგნალო რაკეტებიც ასე ანათებს."),
            (new Color(1f, 0.85f, 0.2f), "ყვითელი", "ნატრიუმი", new[] { "სპილენძი", "ნატრიუმი", "სტრონციუმი" }, "ყვითელი ალი ნატრიუმისაა. სუფრის მარილიც ასე იწვის."),
            (new Color(0.25f, 0.85f, 0.5f), "მწვანე", "სპილენძი", new[] { "ნატრიუმი", "სტრონციუმი", "სპილენძი" }, "მწვანე ალი სპილენძისაა. ფეიერვერკის მწვანე ფერიც მისგან არის."),
        };
        public const int GalleryNeeds = 6;

        private LabGame game;
        private SpriteRenderer flame;
        private SpriteRenderer[] lids, tiles;
        private float nextSlow;
        private bool testing;
        private static bool F(string flag) => Missions.Flag(flag);
        /// <summary>Elements (Z 1–12) built at the atom table.</summary>
        public static int ElementsBuilt => Kits.Atoms.Finds.Take(12).Count(f => LabProgress.Owns(Kits.Atoms.Key(f)));
        public static int BoxesSolved => Enumerable.Range(0, Samples.Length).Count(i => F("box_" + i));
        public static int SaltsSolved => Enumerable.Range(0, Salts.Length).Count(i => F("salt_" + i));

        public void Initialize(LabGame lab)
        {
            game = lab;
            BuildProps();
            DefineMissions();
            Missions.Refresh();
        }

        // Inside the room: the spot itself; elsewhere: the classroom door out to the hallway.
        private Vector3 Spot(string area, Vector2 local) =>
            game.Areas.Current == area ? (Vector3)(SchoolAreas.Def(area).Origin + local) : game.classroom.TransformPoint(SchoolAreas.ClassroomDoor + new Vector2(0, 1f));

        private void DefineMissions()
        {
            Vector3? atomTable() => game.StationPoint(StationType.AtomTable);
            FirstAtoms = new Mission
            {
                ID = "first_atoms", Title = "პირველი ატომები", Coins = 15,
                Steps = new[]
                {
                    new MissionStep { Text = () => "ატომების მაგიდაზე ააწყვე პირველი ატომი.", Done = () => ElementsBuilt >= 1, Target = atomTable },
                    new MissionStep { Text = () => "ააწყვე სამი სხვადასხვა ელემენტი: " + Mathf.Min(ElementsBuilt, 3) + "/3", Done = () => ElementsBuilt >= 3, Target = atomTable },
                },
            };
            Boxes = new Mission
            {
                ID = "mystery_boxes", Title = "იდუმალი ყუთები", Coins = 20,
                Steps = new[]
                {
                    new MissionStep { Text = () => "სათავსოში სამი იდუმალი ყუთია. გახსენი და ამოიცანი: " + BoxesSolved + "/3", Done = () => BoxesSolved == Samples.Length,
                        Target = () => Spot("storage", BoxPoints[Enumerable.Range(0, Samples.Length).First(i => !F("box_" + i))]) },
                },
            };
            Flames = new Mission
            {
                ID = "flame_colours", Title = "ალის ფერები", Coins = 20,
                Steps = new[]
                {
                    new MissionStep { Text = () => "სათავსოს სანთურაზე სამი მარილი გამოცადე: " + SaltsSolved + "/3", Done = () => SaltsSolved == Salts.Length,
                        Target = () => Spot("storage", BurnerPoint) },
                },
            };
            Gallery = new Mission
            {
                ID = "element_gallery", Title = "ელემენტების გალერეა", Coins = 30, Reputation = 2,
                Steps = new[]
                {
                    new MissionStep { Text = () => "ატომების მაგიდაზე აღმოაჩინე " + GalleryNeeds + " ელემენტი: " + Mathf.Min(ElementsBuilt, GalleryNeeds) + "/" + GalleryNeeds,
                        Done = () => ElementsBuilt >= GalleryNeeds, Target = atomTable },
                    new MissionStep { Text = () => "დერეფნის ცარიელ ვიტრინაში გამოფინე შენი ელემენტები.", Done = () => F("gallery"), Target = () => Spot("hallway", GalleryPoint + new Vector2(0, -0.6f)) },
                },
            };
            // In the redesign these are chapter 2's exhibit options (Opening.DefineChapters), not a fixed order.
            if (!Opening.Enabled) Missions.All = Missions.All.Concat(new[] { FirstAtoms, Boxes, Flames, Gallery }).ToArray();
        }

        /// <summary>Whether a mission's props are usable: in the redesign from chapter 2 on, in any order, and they stay open afterwards.</summary>
        private static bool Live(Mission mission) => Opening.Enabled ? GameSaveManager.Instance.Data.chapter >= 2 : Missions.Current == mission;

        // ---------------------------------------------------------------- props

        private void BuildProps()
        {
            var storage = game.Areas.Room("storage");
            var hallway = game.Areas.Room("hallway");
            bool Here(string area, Vector2 local) => Missions.IsTarget(SchoolAreas.Def(area).Origin + local);

            lids = new SpriteRenderer[Samples.Length];
            for (int i = 0; i < Samples.Length; i++)
            {
                int box = i;
                var crate = LaboratoryArt.Draw(storage, "იდუმალი ყუთი", BoxPoints[i], DecorArt.Crates(), 6);
                crate.transform.localScale = Vector3.one * 0.45f;
                lids[i] = LaboratoryArt.Draw(crate.transform, "კითხვის ნიშანი", new Vector2(0, 3f), DecorArt.Square(), 7);
                lids[i].transform.localScale = new Vector3(9, 9, 1);
                lids[i].color = DecorArt.Gold;
                WorldInteractable.Create(storage, BoxPoints[i] + new Vector2(0, -0.3f), new Vector2(1.6f, 1.2f), 2.2f, () => "[E] ყუთის გახსნა",
                    () => OpenBox(box), () => Live(Boxes) && !F("box_" + box), Glow.Equipment, () => Here("storage", BoxPoints[box]));
            }

            var stand = LaboratoryArt.Draw(storage, "სანთურას მაგიდა", BurnerPoint, DecorArt.Paint("a2_stand", 20, 10, p =>
            {
                p.Box(0, 6, 19, 9, DecorArt.Metal, DecorArt.MetalDark); p.Fill(2, 0, 3, 5, DecorArt.MetalDark); p.Fill(16, 0, 17, 5, DecorArt.MetalDark);
                p.Box(7, 6, 12, 9, DecorArt.MetalDark, DecorArt.Line);
            }), 6);
            flame = LaboratoryArt.Draw(stand.transform, "ალი", new Vector2(0, 0.95f), PixelArt.Flame(), 8);
            flame.transform.localScale = Vector3.one * 0.5f;
            WorldInteractable.Create(storage, BurnerPoint + new Vector2(0, -0.3f), new Vector2(2f, 1.2f), 2.4f, () => "[E] მარილის შეტანა ალში",
                TestSalt, () => !testing && Live(Flames) && SaltsSolved < Salts.Length, Glow.Equipment, () => Here("storage", BurnerPoint));
            // After the three salts the stand is the school's flame bench, lent from chapter 2.
            WorldInteractable.Create(storage, BurnerPoint + new Vector2(0, -0.3f), new Vector2(2f, 1.2f), 2.4f, () => "[E] " + LabKits.Analysis.Title,
                () => game.Lessons.Tables.Open(LabKits.Analysis), () => Opening.Enabled && !testing && SaltsSolved == Salts.Length && Benches.Open("analysis"));

            var gallery = LaboratoryArt.Draw(hallway, "ელემენტების ვიტრინა", GalleryPoint, RoomArt.DisplayCase(1), 6);
            tiles = new SpriteRenderer[GalleryNeeds];
            for (int i = 0; i < tiles.Length; i++)
            {
                tiles[i] = LaboratoryArt.Draw(gallery.transform, "ელემენტი", new Vector2(-0.45f + (i % 3) * 0.45f, 1.25f + (i / 3) * 0.42f), DecorArt.Square(), 7);
                tiles[i].transform.localScale = new Vector3(5, 5, 1);
            }
            WorldInteractable.Create(hallway, GalleryPoint + new Vector2(0, -0.6f), new Vector2(2f, 1.2f), 2.8f, () => "[E] ელემენტების გამოფენა",
                FillGallery, () => Live(Gallery) && ElementsBuilt >= GalleryNeeds && !F("gallery"), Glow.Equipment, () => Here("hallway", GalleryPoint + new Vector2(0, -0.6f)));
        }

        // ---------------------------------------------------------------- actions

        private void OpenBox(int box)
        {
            var s = Samples[box];
            AudioManager.Instance?.Click();
            Choose("იდუმალი ყუთი", s.look + "\nრომელი ელემენტია?", s.options, pick =>
            {
                if (pick != s.answer) { game.HUD.Notify("ჯერ არა. კიდევ დააკვირდი: " + s.look); return; }
                AmbientAudio.Instance?.Sparkle();
                Missions.Set("box_" + box);
                game.HUD.Notify(s.answer + "! " + s.why);
            });
        }

        private void TestSalt() { if (!testing) StartCoroutine(Burn(SaltsSolved)); }

        private IEnumerator Burn(int salt)
        {
            var s = Salts[salt];
            testing = true;
            AudioManager.Instance?.Click();
            for (float t = 0; t < 1.2f; t += Time.deltaTime)
            {
                flame.color = Color.Lerp(Color.white, s.flame, t / 0.4f);
                yield return null;
            }
            Choose("ალის ტესტი", "ალი " + s.colour + " გახდა. რომელი ლითონია მარილში?", s.options, pick =>
            {
                if (pick != s.answer) { game.HUD.Notify("არა. დაუკვირდი ფერს: " + s.colour + " ალი. კიდევ სცადე!"); return; }
                AmbientAudio.Instance?.Sparkle();
                Missions.Set("salt_" + salt);
                game.HUD.Notify(s.why);
            }, () => { testing = false; flame.color = Color.white; });
        }

        private void FillGallery()
        {
            if (F("gallery")) return;
            AmbientAudio.Instance?.Sparkle();
            Emotes.Discovery();
            LabProgress.Collect("mineral:fluorite");
            Missions.Set("gallery");
            game.HUD.Notify("შენი ელემენტები ვიტრინაშია! კლასელები სანახავად მოდიან. მარიამმა იშვიათი მინერალი, ფლუორიტი, გაჩუქა.");
        }

        /// <summary>A small question window: a line and one button per option.</summary>
        private static void Choose(string title, string question, string[] options, Action<string> picked, Action closed = null)
        {
            var window = LabUI.Window(title, 760, 400);
            window.Closed = closed;
            LabUI.Text(window.Body, question, 24);
            var row = LabUI.Row(window.Body, "პასუხები", 12);
            foreach (var option in options)
                LabUI.Button(row.transform, option, () => { window.Close(); picked(option); }, 88);
        }

        // ---------------------------------------------------------------- per frame

        private void Update()
        {
            // Flags and the gallery list allocate; they change only when a box or element is solved.
            bool slow = Time.unscaledTime >= nextSlow;
            if (slow) nextSlow = Time.unscaledTime + 0.5f;
            for (int i = 0; i < lids.Length; i++)
            {
                if (slow) lids[i].enabled = !F("box_" + i);
                lids[i].transform.localPosition = new Vector3(0, 3f + Mathf.Sin(Time.time * 3 + i) * 0.3f, 0);
            }
            flame.transform.localScale = Vector3.one * (0.5f + Mathf.Sin(Time.time * 18) * 0.04f);
            if (!slow) return;
            if (!F("gallery")) { foreach (var t in tiles) t.enabled = false; return; }
            var built = Kits.Atoms.Finds.Take(12).Where(f => LabProgress.Owns(Kits.Atoms.Key(f))).ToList();
            for (int i = 0; i < tiles.Length; i++)
            {
                tiles[i].enabled = i < built.Count;
                if (tiles[i].enabled) tiles[i].color = built[i].Color;
            }
        }
    }
}
