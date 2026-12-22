using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Piece = ChemistryGame.SaltSchool.Piece;
using Ware = ChemistryGame.SaltSchool.Ware;

namespace ChemistryGame
{
    /// <summary>
    /// The demo's school as the connected lab's outside world: the same rooms without the campaign's desks and errands,
    /// five people, and props that show what the lab's products changed. Built on the first trip out.
    /// </summary>
    public sealed class LabSchool : MonoBehaviour
    {
        public static readonly Vector2 LampAt = new Vector2(-2.8f, SchoolLayout.HallFront + 0.9f), IceAt = new Vector2(2.6f, -0.6f), CratesAt = new Vector2(5.5f, 1.3f), BedsAt = new Vector2(0, -1.4f);
        public static readonly Vector2[] Stands = { new Vector2(-6.2f, -0.6f), new Vector2(-3.2f, -0.6f), new Vector2(3.2f, -0.6f) };
        private static readonly string[] People = { "nika", "ana", "giorgi", "ketevan", "luka" };
        private LabGame game;
        private SpriteRenderer lamp, halo, ice, picture;
        private readonly SpriteRenderer[] exhibits = new SpriteRenderer[3];

        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static SaltLab Lab => Data.saltLab;
        private static SaltSchool School => Lab.school;
        /// <summary>The first jar is the first thing worth taking to anyone.</summary>
        public static bool Open => Lab.packed > 0;
        /// <summary>The lab's door glows after the first sale, until the first visit and while the board has nothing to ask.</summary>
        public static bool Calls => Lab.sold > 0 && !School.visited && !Lab.FirstChoice && !Lab.CanAfford(Data.chemCoins);

        public static void GoOut(LabGame game)
        {
            if (!game.TryGetComponent<LabSchool>(out _)) game.gameObject.AddComponent<LabSchool>().Build(game);
            School.visited = true; GameSaveManager.Instance.Commit();
            game.Personal.Move(true);
            game.Areas.Move("hallway");
        }

        private void Build(LabGame lab)
        {
            game = lab;
            // The campaign's stations, errands and locked problems are not part of this game.
            Destroy(game.ActTwo);
            foreach (var def in SchoolAreas.Defs)
            {
                var room = game.Areas.Room(def.ID);
                foreach (var item in room.GetComponentsInChildren<WorldInteractable>(true)) Destroy(item.gameObject);
                for (int i = room.childCount - 1; i >= 0; i--)
                {
                    var child = room.GetChild(i).gameObject;
                    if (child.name is "იდუმალი ყუთი" or "სანთურას მაგიდა" or "ელემენტების ვიტრინა" || child.GetComponent<MysteryOutcome>() != null) Destroy(child);
                    else if (def.ID == "hallway" && child.name == "განცხადებების დაფა") Destroy(child);
                }
            }
            Transform hall = game.Areas.Room("hallway"), storage = game.Areas.Room("storage"), reading = game.Areas.Room("reading"), greenhouse = game.Areas.Room("greenhouse"), fair = game.Areas.Room("exhibition");
            lamp = SchoolAreas.Prop(hall, "ნიკას ნათურა", LampAt, OutcomeArt.Lamp(false), new Vector2(1.4f, 0.4f));
            halo = LaboratoryArt.Draw(hall, "ნათურის შუქი", LampAt + new Vector2(0.6f, 0.9f), DecorArt.Soft(), 9);
            halo.transform.localScale = Vector3.one * 5; halo.color = new Color(1f, 0.5f, 0.34f, 0.5f);
            ice = LaboratoryArt.Draw(storage, "ყინული", IceAt, IceSprite, -290);
            picture = LaboratoryArt.Draw(reading, "ანას ნახატი", new Vector2(2.2f, SchoolAreas.BackWall + 1.5f), null, -286);
            WorldInteractable.Create(storage, CratesAt, new Vector2(2.6f, 1.4f), 2.6f, () => School.rocksDay == Lab.day ? "ყუთებში ახალი ხვალ იქნება" : School.rocks >= SaltSchool.MaxRocks ? "ქვამარილი საკმარისი გაქვს" : "[E] ქვამარილის აღება", () =>
            {
                if (School.Dig(Lab)) Got("+3 ნატეხი ქვამარილი: შემდეგი " + School.rocks + " ულუფა უფრო მარილიანი იქნება.");
            });
            WorldInteractable.Create(greenhouse, BedsAt, new Vector2(16, 1.6f), 3.2f, () => School.flowersDay == Lab.day ? "ახალი ყვავილები ხვალ გაიშლება" : School.flowers >= SaltSchool.MaxFlowers ? "ყვავილები საკმარისი გაქვს" : "[E] მორწყვა და ყვავილების დაკრეფა", () =>
            {
                if (!School.Pick(Lab)) return;
                Data.greenhouseWateredDay = LabProgress.Today;
                AmbientAudio.Instance?.Splash();
                Got("+2 ყვავილი საღებავისთვის.");
            });
            for (int i = 0; i < Stands.Length; i++) Stand(fair, (Piece)i);
            foreach (var id in People) game.Classmates.Add(SchoolNPC.Spawn(game, Person(id)));
            Show();
        }

        private void Got(string line) { GameSaveManager.Instance.Commit(); game.HUD.Notify(line); }

        /// <summary>The demo's person with one place to be and none of the campaign's stories and errands.</summary>
        private static ClassmateDef Person(string id)
        {
            var known = Classmates.Get(id);
            (string, Vector2) at = id switch
            {
                "nika" => ("hallway", new Vector2(-0.6f, -0.9f)), "ana" => ("reading", new Vector2(3.0f, 3.0f)), "giorgi" => ("storage", new Vector2(0.6f, -1.8f)),
                "ketevan" => ("storage", new Vector2(-3, 1)), _ => ("exhibition", new Vector2(0, 0.4f)),
            };
            return new ClassmateDef
            {
                ID = id, Name = known.Name, Genitive = known.Genitive, Role = known.Role, Skin = known.Skin, Hair = known.Hair, Shirt = known.Shirt, Voice = known.Voice,
                Schedule = new[] { at, at, at }, Activities = Array.Empty<string>(), SmallTalk = Array.Empty<string>(), Story = Array.Empty<StoryBeat>(), Requests = Array.Empty<RequestDef>(),
            };
        }

        // ------------------------------------------------------------ people

        private static int Bit(string id) => 1 << Array.IndexOf(People, id);
        private static bool Ready(string id) => id == "nika" ? School.CanLight(Lab) : id == "giorgi" ? School.CanMelt(Lab) : id == "ana" && School.CanPaint(Lab);
        /// <summary>"?" when the lab already has what this person needs, "!" before the first talk.</summary>
        public static string Marker(string id) => Ready(id) ? "?" : (School.met & Bit(id)) == 0 ? "!" : "";

        public void Talk(SchoolNPC npc)
        {
            string id = npc.Def.ID;
            var dialogue = game.Dialogue;
            dialogue.Converse(npc, npc.Def.Name, () =>
            {
                if ((School.met & Bit(id)) == 0) { School.met |= Bit(id); GameSaveManager.Instance.Commit(); }
                switch (id)
                {
                    case "nika":
                        if (School.lampLit) dialogue.Line(dialogue.End, "ახლა საღამოობითაც ნათელია. ყველა მეკითხება, მარილწყალი ნათურას როგორ ანთებსო!");
                        else if (Ready(id)) Offer(npc, new[] { "შენი ბატარეა ნათურას მართლა ანთებს?" }, "აქაც ავაწყოთ?", "ავაწყოთ", SaltSchool.LampPay, () => School.Light(Lab));
                        else if (Lab.lampPinned) dialogue.Line(dialogue.End, "ჯერ შენთან აანთე ნათურა. მერე აქაც ზუსტად ისე ავაწყობთ.");
                        else
                        {
                            if (!School.wires) { School.wires = true; GameSaveManager.Instance.Commit(); }
                            dialogue.Line(dialogue.End, "ლიმონებით ეს ნათურა არ აინთო. მარილწყალი დენს უკეთ ატარებს, შენ კი მარილი გაქვს.",
                                "სადენები მომიგროვდა. შენს დაფაზე ნათურის მაგიდა ახლა " + Lab.Price(SaltLab.Idea.Lamp) + " ქიმქოინი ღირს.");
                        }
                        break;
                    case "giorgi":
                        if (School.iceGone) dialogue.Line(dialogue.End, "ყინული აღარ არის, ახლა აქ თამამად დავდივარ. მადლობა!");
                        else Offer(npc, new[] { "ფრთხილად! მილიდან წყალმა ჩამოწვეთა და აქ გაიყინა.", "მარილი ყინულს ადნობს. ორი ქილა ეყოფა." }, "მარილს მოაყრი?", "მოვაყრი 2 ქილას", SaltSchool.IcePay, () => School.Melt(Lab),
                            "თაროზე " + Lab.jars + " ქილა გაქვს. ორი რომ დაგიგროვდება, მოდი.");
                        break;
                    case "ana":
                        if (School.pictureDay == Lab.day) { dialogue.Line(dialogue.End, "ნახე, მარილის ირგვლივ საღებავი როგორ გაიფანტა! ხვალ სხვა ფერს ვცდი."); break; }
                        Offer(npc, School.pictures == 0 ? new[] { "სველ აკვარელზე მარილს თუ მოაყრი, ფიფქები გაჩნდება.", "ერთი ქილა მარილი მინდა და ერთი ყვავილი საღებავისთვის. ყვავილები სათბურშია." } : new[] { "ახალი ნახატისთვის ისევ ერთი ქილა და ერთი ყვავილი მინდა." },
                            "დავხატოთ?", "დავხატოთ", School.pictures == 0 ? SaltSchool.FirstPicturePay : SaltSchool.PicturePay, () => School.Paint(Lab),
                            "ახლა გაქვს: " + Lab.jars + " ქილა, " + School.flowers + " ყვავილი.");
                        break;
                    case "ketevan": Shop(npc, "იქით ყუთებში ქვამარილია, ყოველდღე შეგიძლია აიღო. ხელსაწყოებიც მაქვს."); break;
                    default:
                        dialogue.Line(dialogue.End, School.Shown == Stands.Length ? "დარბაზი შენი ნამუშევრებით არის სავსე!"
                            : "აქ სამი მაგიდაა. რაც გააკეთე, გამოფინე და პრიზს მიიღებ.", "თუ არ გინდა, ნუ გამოფენ. ლაბორატორია უამისოდაც გაიზრდება.");
                        break;
                }
            });
        }

        /// <summary>A problem and, once the lab can solve it, the choice to. The result shows in the room, so the talk ends there.</summary>
        private void Offer(SchoolNPC npc, string[] problem, string question, string yes, int pay, Func<int> act, string missing = null)
        {
            var dialogue = game.Dialogue;
            if (!Ready(npc.Def.ID)) { var lines = new List<string>(problem) { missing }; dialogue.Line(dialogue.End, lines.ToArray()); return; }
            dialogue.Line(null, problem);
            dialogue.Offer(question, (yes + " (+" + pay + ")", () =>
            {
                dialogue.End();
                int coins = act();
                if (coins == 0) return;
                Paid(coins);
                Emotes.Show(npc.transform, EmoteKind.Heart, 0.4f);
                if (npc.Def.ID == "giorgi") StartCoroutine(Melt());
            }), ("მერე", dialogue.End));
        }

        private void Paid(int coins)
        {
            Data.chemCoins += coins; Data.rank = School.Shown; // the hallway's trophy wall counts exhibits
            GameSaveManager.Instance.Commit();
            AudioManager.Instance?.Coin();
            if (!Data.effectsOff) AmbientAudio.Instance?.Sparkle();
            Show();
        }

        private IEnumerator Melt()
        {
            ice.enabled = true;
            for (float t = 0; t < 1; t += Time.deltaTime / 2.5f)
            {
                ice.color = new Color(1, 1, 1, 1 - t); ice.transform.localScale = Vector3.one * (1 - 0.35f * t);
                yield return null;
            }
            ice.enabled = false;
        }

        private void Shop(SchoolNPC npc, string line)
        {
            var dialogue = game.Dialogue;
            var options = new List<(string, Action)>();
            void Add(Ware ware, string name, string what)
            {
                if (School.Has(ware)) return;
                options.Add((name + ": " + SaltSchool.Price(ware), () =>
                {
                    if (School.Buy(ware, ref Data.chemCoins))
                    {
                        GameSaveManager.Instance.Commit(); AudioManager.Instance?.Coin();
                        dialogue.Line(dialogue.End, what + " უკვე შენს მაგიდაზეა.");
                    }
                    else dialogue.Line(dialogue.End, what + " " + (SaltSchool.Price(ware) - Data.chemCoins) + " ქიმქოინი გაკლია.");
                }));
            }
            Add(Ware.Pleated, "ნაოჭიანი ფილტრი", "მეტი ნაოჭი, მეტი ადგილი: წყალი ორჯერ სწრაფად გადის.");
            Add(Ware.Warm, "თბილი ფირფიტა", "ჯამებს ქვემოდან ათბობს, წყალი უფრო სწრაფად ორთქლდება.");
            if (options.Count == 0) { dialogue.Line(dialogue.End, "ყველაფერი უკვე შენთან არის. ქვამარილისთვის კი ყოველდღე შემოიარე."); return; }
            options.Add(("არაფერი, მადლობა", dialogue.End));
            dialogue.Line(null, line);
            dialogue.Offer("რამე გინდა?", options.ToArray());
        }

        // ------------------------------------------------------------ the hall

        private void Stand(Transform room, Piece kind)
        {
            int i = (int)kind;
            var table = SchoolAreas.Prop(room, "გამოფენის მაგიდა", Stands[i], RoomArt.SideTable, new Vector2(1f, 0.5f));
            exhibits[i] = LaboratoryArt.Draw(table.transform, "ექსპონატი", new Vector2(0, 0.92f), kind == Piece.Salt ? JarSprite : kind == Piece.Line ? LineSprite : LampSprite, 7);
            string name = kind == Piece.Salt ? "მარილის ქილა" : kind == Piece.Line ? "თვითმოქმედი ხაზი" : "მარილწყლის ბატარეა";
            WorldInteractable.Create(room, Stands[i] + new Vector2(0, -0.5f), new Vector2(2f, 1.5f), 2.7f, () => School.shown[i] ? name : "[E] " + name + (School.CanShow(kind, Lab) ? " • +" + SaltSchool.Prize(kind) : ""), () =>
            {
                if (School.shown[i]) return;
                int coins = School.Show(kind, Lab);
                if (coins > 0) { Paid(coins); foreach (var npc in game.Classmates) if (npc.Def.ID == "luka") Emotes.Show(npc.transform, EmoteKind.Wow); }
                else game.HUD.Notify(kind == Piece.Salt ? "გამოსაფენად ერთი ქილა მარილი გჭირდება." : kind == Piece.Line ? "ამ მაგიდაზე მილისა და ავზის მოდელი დაიდგმება, როცა ორივეს ააწყობ." : "აქ შენი შენახული ნათურის სქემა დაიდგმება.");
            }, null, Glow.Optional);
        }

        /// <summary>The rooms always show the save, whoever is talking and whatever window is open.</summary>
        private void Show()
        {
            lamp.sprite = School.lampLit ? HallLampSprite : OutcomeArt.Lamp(false);
            halo.enabled = School.lampLit;
            ice.enabled = !School.iceGone;
            picture.sprite = PictureSprite(School.pictures == 0 ? 0 : 1 + (School.pictures - 1) % 3);
            for (int i = 0; i < exhibits.Length; i++) exhibits[i].enabled = School.shown[i];
        }

        private static readonly Color32 Ink = RoomArt.Ink, Glass = new Color32(214, 238, 225, 255), Water = new Color32(120, 190, 214, 255), Salt = new Color32(252, 254, 255, 255), Gold = new Color32(239, 194, 102, 255), Copper = new Color32(196, 112, 72, 255), Zinc = new Color32(150, 162, 172, 255);
        private static Sprite Art(string key, int w, int h, Action<Px> draw, Vector2? pivot = null) => DecorArt.Paint("lab_school_" + key, w, h, draw, LabFixtures.PixelsPerUnit, pivot);

        private static void Cups(Px p, int x)
        {
            for (int i = 0; i < 3; i++, x += 8)
            {
                p.Fill(x, 1, x + 6, 9, Ink); p.Fill(x + 1, 2, x + 5, 9, Glass); p.Fill(x + 1, 2, x + 5, 6, Water);
                p.Fill(x + 2, 3, x + 2, 11, Zinc); p.Fill(x + 4, 3, x + 4, 11, Copper);
                if (i < 2) p.Fill(x + 4, 12, x + 10, 12, Ink);
            }
        }
        private static void Bulb(Px p, int x, int y) { p.Fill(x - 1, 1, x + 1, y - 5, Ink); p.Disc(x, y, 5, Ink); p.Disc(x, y, 4, new Color32(255, 132, 96, 255)); p.Disc(x, y, 2, new Color32(255, 236, 214, 255)); }

        private static Sprite HallLampSprite => Art("lamp", 38, 30, p => { p.Fill(0, 0, 37, 1, Ink); Cups(p, 1); p.Fill(22, 12, 30, 12, Ink); Bulb(p, 31, 22); });
        private static Sprite LampSprite => Art("exhibit_lamp", 34, 20, p => { Cups(p, 0); p.Fill(20, 12, 28, 12, Ink); Bulb(p, 28, 14); });
        private static Sprite JarSprite => Art("exhibit_salt", 14, 16, p => { p.Fill(0, 0, 13, 13, Ink); p.Fill(1, 1, 12, 12, Glass); p.Fill(1, 1, 12, 9, Salt); p.Fill(1, 13, 12, 15, Gold); p.Fill(1, 4, 12, 5, Water); });
        private static Sprite LineSprite => Art("exhibit_line", 26, 24, p =>
        {
            p.Fill(3, 0, 3, 22, Ink); p.Fill(1, 15, 12, 22, Ink); p.Fill(2, 16, 11, 22, Glass); p.Fill(2, 16, 11, 20, Water); // the tank on its post
            for (int x = 0; x < 11; x++) { int y = 14 - x * x / 14; p.Fill(8 + x, y, 8 + x, y + 1, Water); }
            p.Fill(14, 0, 25, 6, Ink); p.Fill(15, 1, 24, 6, Glass); p.Fill(15, 1, 24, 3, Salt);
        });
        private static Sprite IceSprite => Art("ice", 74, 28, p =>
        {
            Color32 edge = new Color32(138, 184, 206, 235), sheet = new Color32(198, 228, 240, 235);
            for (int y = 0; y < 28; y++)
                for (int x = 0; x < 74; x++)
                {
                    float dx = (x - 36.5f) / 36, dy = (y - 13.5f) / 13, turn = Mathf.Atan2(dy, dx), rim = 0.9f + 0.05f * Mathf.Sin(turn * 3 + 1) + 0.05f * Mathf.Sin(turn * 5), d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d < rim) p.Dot(x, y, d > rim - 0.1f ? edge : sheet);
                }
            for (int i = 0; i < 16; i++) { p.Dot(20 + i, 9 + i / 3, edge); p.Dot(34 + i, 14 + (i % 5 < 3 ? i / 4 : i / 3), edge); } // cracks
            for (int i = 0; i < 9; i++) { p.Fill(14 + i, 17 + i / 3, 15 + i, 17 + i / 3, Salt); p.Fill(46 + i, 8 + i / 3, 47 + i, 8 + i / 3, Salt); } // shine
        }, new Vector2(0.5f, 0.5f));
        /// <param name="colour">0: an empty sheet waiting; 1 to 3: a wash with pale snowflakes where the salt drank the paint.</param>
        private static Sprite PictureSprite(int colour) => Art("picture_" + colour, 50, 36, p =>
        {
            p.Box(0, 0, 49, 35, new Color32(150, 104, 60, 255), Ink); p.Fill(3, 3, 46, 32, RoomArt.Cream);
            if (colour == 0) return;
            Color32 deep = colour == 1 ? new Color32(88, 108, 178, 255) : colour == 2 ? new Color32(176, 84, 122, 255) : new Color32(74, 142, 128, 255), pale = Color32.Lerp(deep, Color.white, 0.75f);
            for (int y = 5; y < 31; y++) for (int x = 5; x < 45; x++) p.Dot(x, y, Color32.Lerp(deep, pale, 0.55f * y / 31 + 0.08f * ((x * 7 + y * 3) % 3)));
            foreach (var (x, y) in new[] { (12, 12), (24, 22), (37, 13), (39, 26), (13, 26), (26, 9) })
                for (int r = -3; r <= 3; r++) { p.Dot(x + r, y, pale); p.Dot(x, y + r, pale); if (Mathf.Abs(r) < 3) { p.Dot(x + r, y + r, pale); p.Dot(x + r, y - r, pale); } }
        }, new Vector2(0.5f, 0.5f));
    }
}
