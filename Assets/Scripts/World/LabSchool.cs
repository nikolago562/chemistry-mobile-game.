using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Piece = ChemistryGame.SaltSchool.Piece;
using Ware = ChemistryGame.SaltSchool.Ware;

namespace ChemistryGame
{
    /// <summary>
    /// The demo's school as the connected lab's outside world: the same rooms without the campaign's desks and errands,
    /// six people, a garden, and props that show what the lab's products changed. Built on the first trip out.
    /// </summary>
    public sealed class LabSchool : MonoBehaviour
    {
        public static readonly Vector2 LampAt = new Vector2(-2.8f, SchoolLayout.HallFront + 0.9f), IceAt = new Vector2(2.6f, -0.6f), CratesAt = new Vector2(5.5f, 1.3f), BoardAt = new Vector2(2.1f, 4.2f), BedsAt = new Vector2(-2, -1.4f);
        /// <summary>Nika's test table under the wall of lights, and the two model tables in the reading corner.</summary>
        public static readonly Vector2 TestAt = new Vector2(SchoolLayout.HallBoardX, 4.1f), AtomsAt = new Vector2(-0.3f, -0.1f), MoleculesAt = new Vector2(2.5f, -0.1f);
        public static readonly Vector2[] Stands = { new Vector2(-6.2f, -0.6f), new Vector2(-3.2f, -0.6f), new Vector2(3.2f, -0.6f) };
        private static readonly string[] People = SaltFriends.Ids;
        private LabGame game;
        private SpriteRenderer lamp, halo, ice, picture, ionCard, waterCard, next, wallGlow;
        private readonly SpriteRenderer[] lights = new SpriteRenderer[SaltSchool.LightSlots];
        private readonly SpriteRenderer[] exhibits = new SpriteRenderer[3];

        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static SaltLab Lab => Data.saltLab;
        private static SaltSchool School => Lab.school;
        /// <summary>The first jar is the first thing worth taking to anyone; the workshop's planter has its place out there too.</summary>
        public static bool Open => SaltSchool.Calls(Lab);

        /// <summary>Every way into the school comes through here. Its errands start with something to bring; before that it is only the way to the lab.</summary>
        public static void Arrive(LabGame game)
        {
            Ready(game);
            if (School.visited || !Open) return;
            School.visited = true; GameSaveManager.Instance.Commit();
        }
        /// <summary>The people and what they need are there from the first step into the school or its lab.</summary>
        public static void Ready(LabGame game) { if (!game.TryGetComponent<LabSchool>(out _)) game.gameObject.AddComponent<LabSchool>().Build(game); }
        /// <summary>Straight to the hallway with the errands open, for checks.</summary>
        public static void GoOut(LabGame game) { School.visited = true; game.Areas.Move("hallway"); }

        private void Build(LabGame lab)
        {
            game = lab;
            // The campaign's stations, errands and locked problems are not part of this game.
            Destroy(game.ActTwo);
            foreach (var def in SchoolAreas.Defs)
            {
                if (def.ID == Workshop.Area || def.ID == Workshop.Chamber || def.ID == GlassRoom.Area || def.ID == Bedroom.Area) continue; // the player's own rooms have nothing of the campaign's
                var room = game.Areas.Room(def.ID);
                foreach (var item in room.GetComponentsInChildren<WorldInteractable>(true)) Destroy(item.gameObject);
                for (int i = room.childCount - 1; i >= 0; i--)
                {
                    var child = room.GetChild(i).gameObject;
                    if (child.name is "იდუმალი ყუთი" or "სანთურას მაგიდა" or "ელემენტების ვიტრინა" || child.GetComponent<MysteryOutcome>() != null) Destroy(child);
                    else if (def.ID == "hallway" && child.name == "განცხადებების დაფა") Destroy(child);
                }
            }
            if (ConnectedLab.Compact) { Lights(game.Areas.Room("hallway")); foreach (var id in People) game.Classmates.Add(SchoolNPC.Spawn(game, Person(id))); Show(); return; }
            Transform hall = game.Areas.Room("hallway"), storage = game.Areas.Room("storage"), nook = game.Personal.Nook, greenhouse = game.Areas.Room("greenhouse"), fair = game.Areas.Room("exhibition");
            lamp = SchoolAreas.Prop(hall, "ნიკას ნათურა", LampAt, OutcomeArt.Lamp(false), new Vector2(1.4f, 0.4f));
            halo = LaboratoryArt.Draw(hall, "ნათურის შუქი", LampAt + new Vector2(0.6f, 0.9f), DecorArt.Soft(), 9);
            halo.transform.localScale = Vector3.one * 5; halo.color = new Color(1f, 0.5f, 0.34f, 0.5f);
            ice = LaboratoryArt.Draw(storage, "ყინული", IceAt, IceSprite, -290);
            picture = LaboratoryArt.Draw(nook, "ანას ნახატი", new Vector2(LabInks.PictureX, SchoolAreas.BackWall + 1.5f), null, -286);
            WorldInteractable.Create(storage, CratesAt, new Vector2(2.6f, 1.4f), 2.6f, () => Lab.makes.crateDay == Lab.day && (!Lab.OldLab || School.rocksDay == Lab.day) ? "ყუთებში ახალი ხვალ იქნება" : Lab.makes.crateDay == Lab.day && School.rocks >= SaltSchool.MaxRocks ? "ქვამარილი საკმარისი გაქვს" : "[E] ყუთების ნახვა", () =>
            {
                bool dug = Lab.OldLab && School.Dig(Lab), found = Lab.makes.Crate(Lab);
                if (found) foreach (string id in new[] { "vinegar", "soda", "sugar", "peroxide", "yeast" }) LabProgress.Give(id);
                if (dug || found) Got((dug ? "+3 ქვამარილი: " + School.rocks + " ულუფა უფრო მარილიანი იქნება. " : "") + (found ? "+ ზეჟანგი და საფუარი შენი მაგიდისთვის." : ""));
            });
            for (int i = -1; i < 3; i++) WorldInteractable.Create(greenhouse, BedsAt + new Vector2(i * 4, 0), new Vector2(3.5f, 1.6f), 3.7f, () => Lab.makes.cabbageDay == Lab.day && School.flowersDay == Lab.day ? "ახალი ყვავილები ხვალ გაიშლება" : Lab.makes.cabbageDay == Lab.day && School.flowers >= SaltSchool.MaxFlowers ? "ყვავილები საკმარისი გაქვს" : "[E] მორწყვა და დაკრეფა", () =>
            {
                bool picked = School.Pick(Lab), cabbage = Lab.makes.Cabbage(Lab);
                if (!picked && !cabbage) return;
                if (cabbage) { LabProgress.Give("cabbage"); LabProgress.Give("lemon"); }
                Data.greenhouseWateredDay = LabProgress.Today;
                AmbientAudio.Instance?.Splash();
                Got((picked ? "+2 ყვავილი " : "") + (cabbage ? "+2 წითელი კომბოსტო" : ""));
            });
            GreenhousePlanter.Build(game, greenhouse);
            GreenhouseSoil.Build(game, greenhouse);
            if (Lab.OldLab) for (int i = 0; i < Stands.Length; i++) Stand(fair, (Piece)i);
            gameObject.AddComponent<WorkshopFair>().Build(fair);
            Lights(hall);
            Board(hall);
            Corner(nook);
            // The models stand by the instrument that shows real molecules; an older lab keeps them where they were.
            var models = Lab.OldLab ? nook : game.Areas.Room(Workshop.Chamber);
            ModelTable(models, Lab.OldLab ? AtomsAt : MoleculeRoom.AtomsAt, Kits.Atoms, IonSprite, "[E] ატომების მოდელი");
            ModelTable(models, Lab.OldLab ? MoleculesAt : MoleculeRoom.MoleculesAt, Kits.Molecules, WaterSprite, "[E] მოლეკულების მოდელი");
            waterCard = LaboratoryArt.Draw(nook, "წყლის მოლეკულის ბარათი", new Vector2(2.15f, SchoolAreas.BackWall + 1.5f), WaterSprite, -286);
            foreach (var id in People) game.Classmates.Add(SchoolNPC.Spawn(game, Person(id)));
            gameObject.AddComponent<LabGarden>().Build(game, game.Areas.Room(SchoolAreas.Courtyard), game.Classmates.Find(n => n.Def.ID == "mariam"));
            gameObject.AddComponent<LabCorner>().Build(game, game.Areas.Room(SchoolAreas.Courtyard));
            gameObject.AddComponent<LabInks>().Build(game, nook, game.Classmates.Find(n => n.Def.ID == "ana"));
            gameObject.AddComponent<LabUpstairs>().Build(game, this);
            gameObject.AddComponent<LabRewards>().Build(game, this);
            Show();
        }

        private void Got(string line) { GameSaveManager.Instance.Commit(); game.HUD.Notify(line); }

        /// <summary>The demo's person with one place to be and none of the campaign's stories and errands.</summary>
        private static ClassmateDef Person(string id)
        {
            var known = Classmates.Get(id);
            // Until the school is made over (Phase 9.5), everyone stands where a new game can walk.
            (string, Vector2) at = !ConnectedLab.Compact ? Place(id) : id switch
            {
                "ana" => ("hallway", new Vector2(2.6f, 1.6f)), "elene" => (SaltRooms.Upstairs, new Vector2(-3.4f, 1.6f)), "lasha" => (SaltRooms.Upstairs, new Vector2(3.4f, 1.6f)), _ => Place(id),
            };
            return new ClassmateDef
            {
                ID = id, Name = known.Name, Genitive = known.Genitive, Role = known.Role, Skin = known.Skin, Hair = known.Hair, Shirt = known.Shirt, Voice = known.Voice,
                Schedule = new[] { at, at, at }, Activities = Array.Empty<string>(), SmallTalk = Array.Empty<string>(), Story = Array.Empty<StoryBeat>(), Requests = Array.Empty<RequestDef>(),
            };
        }
        /// <summary>The same person as a customer in the compact lab.</summary>
        internal static ClassmateDef Customer(string id, string area, Vector2 at) { var def = Person(id); for (int i = 0; i < def.Schedule.Length; i++) def.Schedule[i] = (area, at); return def; }
        private static (string, Vector2) Place(string id)
        {
            return id switch
            {
                "nika" => ("hallway", new Vector2(-3.4f, 1.9f)), "ana" => (PersonalLab.Area, PersonalLab.NookAt + new Vector2(-1.4f, 3.7f)), "giorgi" => ("storage", new Vector2(0.6f, -1.8f)),
                "ketevan" => ("storage", new Vector2(-3, -0.7f)), "mariam" => (SchoolAreas.Courtyard, new Vector2(5.2f, -0.4f)),
                "elene" => (SaltRooms.Art, LabUpstairs.PersonAt), "lasha" => (SaltRooms.Wash, LabUpstairs.PersonAt), _ => ("exhibition", new Vector2(0, 0.4f)),
            };
        }

        // ------------------------------------------------------------ people

        private static int Bit(string id) => 1 << Array.IndexOf(People, id);
        private static bool Ready(string id) => id == "nika" ? School.CanLight(Lab) : id == "giorgi" ? School.CanMelt(Lab) : id == "mariam" ? School.valve.stage == SaltValve.Stage.Complete : id == "ana" && (School.CanPaint(Lab) || LabInks.Asks(SaltValve.Stage.Complete) || School.show.Ready(School));
        /// <summary>"?" when the lab already has what this person needs, "!" before the first talk.</summary>
        public static string Marker(string id) => ConnectedLab.Compact ? "" : Ready(id) || Lab.asks.CanGive(Lab, id) ? "?" : (School.met & Bit(id)) == 0 || Lab.friends.Ready(id) || id == "mariam" && School.valve.stage == SaltValve.Stage.None && School.valve.Open(Lab) || id == "ana" && (LabInks.Asks(SaltValve.Stage.None) || School.show.stage == SaltValve.Stage.None && School.show.Open(Lab)) ? "!" : Lab.asks.Of(id) != null || Story(id) != null && LabUpstairs.Newcomer(id) != null ? " " : ""; // a wish alone needs no mark

        /// <summary>A picture of what this person wants from the lab, or null when they only talk or have something to give.</summary>
        public static Sprite Wish(string id)
        {
            if (ConnectedLab.Compact) return null;
            var ask = Lab.asks.Of(id) is SaltAsks.Ask a ? AskBoard.Picture(a.item) : null;
            return !Ready(id) && Lab.asks.CanGive(Lab, id) ? ask : Story(id) ?? ask;
        }
        private static Sprite Story(string id) => id switch
        {
            "nika" => LampSprite,
            "giorgi" => School.iceGone ? null : JarSprite,
            "mariam" => School.valve.Open(Lab) && School.valve.stage < SaltValve.Stage.Complete ? ValveBench.FloatSprite : null,
            "ana" => LabInks.Asks(SaltValve.Stage.None) ? LabInks.StripSprite(0, 0, 1, SaltInk.Mark) : School.CanPaint(Lab) ? JarSprite : null,
            "elene" => Lab.rooms.CanUse(Lab, SaltRooms.Room.Art) ? null : Lab.makes.Taught(SaltMakes.Kind.Paper) ? ProductBench.PieceSprite(SaltMakes.Kind.Paper, -1) : AskBoard.Picture(SaltRooms.Good(SaltRooms.Room.Art)),
            "lasha" => Lab.rooms.CanUse(Lab, SaltRooms.Room.Wash) ? null : Lab.makes.Taught(SaltMakes.Kind.Soap) ? ProductBench.PieceSprite(SaltMakes.Kind.Soap, -1) : AskBoard.Picture(SaltRooms.Good(SaltRooms.Room.Wash)),
            "ketevan" => Pointer.Instance != null && Pointer.Instance.At == SaltLead.Spot.Ketevan ? ProductBench.PieceSprite(Pointer.Instance.Text.Contains("საპნ") ? SaltMakes.Kind.Soap : Pointer.Instance.Text.Contains("ცარც") ? SaltMakes.Kind.Chalk : Pointer.Instance.Text.Contains("საღებ") ? SaltMakes.Kind.Dye : SaltMakes.Kind.Charm, -1) : null,
            _ => null,
        };
        internal static Sprite BubbleSprite => Art("wish_bubble", 30, 21, p => p.Box(0, 0, 29, 20, RoomArt.Cream, Ink), new Vector2(0.5f, 0.5f));

        public void Talk(SchoolNPC npc)
        {
            string id = npc.Def.ID;
            var dialogue = game.Dialogue;
            if (ConnectedLab.Compact) { dialogue.Converse(npc, npc.Def.Name, () => { if (id == "nika") Chat(npc); else dialogue.Line(dialogue.End, Small(id)); }); return; }
            dialogue.Converse(npc, npc.Def.Name, () =>
            {
                if ((School.met & Bit(id)) == 0) { School.met |= Bit(id); GameSaveManager.Instance.Commit(); }
                if (!Ready(id) && Lab.asks.CanGive(Lab, id)) Hand(npc, More); else if (Ready(id)) Usual(); else More();
            });

            void More()
            {
                if (Lab.friends.Ready(id)) GetComponent<LabRewards>().Moment(npc);
                else if (Lab.friends.Choices(Lab, id).Length > 0) dialogue.Offer("გამარჯობა! მეგობრობა: " + Lab.friends.Progress(id), ("საჩუქარი", () => GetComponent<LabRewards>().Gift(npc)), ("საუბარი", Usual));
                else Usual();
            }

            void Usual()
            {
                if (!Ready(id) && GetComponent<LabCorner>().Line(id) is string line) { dialogue.Line(dialogue.End, line); return; }
                switch (id)
                {
                    case "nika":
                        if (Ready(id) && !Lab.LineStarted) Offer(npc, new[] { "ლიმონებით ეს ნათურა არ აინთო. მარილწყალი დენს უკეთ ატარებს.", "ბატარეა ავაწყვე, მხოლოდ მარილი აკლია." }, "ერთ ქილას მომცემ?", "აიღე ერთი ქილა", SaltSchool.LampPay, () => School.Light(Lab));
                        else if (Ready(id)) Offer(npc, new[] { "შენი ბატარეა ნათურას მართლა ანთებს?" }, "აქაც ავაწყოთ?", "ავაწყოთ", SaltSchool.LampPay, () => School.Light(Lab));
                        else Chat(npc);
                        break;
                    case "giorgi":
                        if (School.iceGone) dialogue.Line(dialogue.End, "ყინული აღარ არის, ახლა აქ თამამად დავდივარ. მადლობა!");
                        else Offer(npc, new[] { "ფრთხილად! მილიდან წყალმა ჩამოწვეთა და აქ გაიყინა.", "მარილი ყინულს ადნობს. ორი ქილა ეყოფა." }, "მარილს მოაყრი?", "მოვაყრი 2 ქილას", SaltSchool.IcePay, () => School.Melt(Lab),
                            (Lab.LineStarted ? "თაროზე " + Lab.jars : "ახლა " + Lab.SaltJars) + " ქილა გაქვს. ორი რომ დაგიგროვდება, მოდი.");
                        break;
                    case "ana": if (!GetComponent<LabInks>().Talk(() => Pictures(npc))) Pictures(npc); break;
                    case "mariam": GetComponent<LabGarden>().Talk(); break;
                    case "elene": case "lasha": GetComponent<LabUpstairs>().Talk(npc); break;
                    case "ketevan": Shop(npc, !Lab.LineStarted ? "აქ ნაკრებებს ვყიდი. სკოლის ლაბორატორიაში, მაგიდასთან გამოცდი." : "იქით ყუთებში ქვამარილია, ყოველდღე შეგიძლია აიღო. ხელსაწყოებიც მაქვს."); break;
                    default:
                        if (Lab.workshop.medal == 1 || Lab.workshop.NewShow) dialogue.Line(dialogue.End, Lab.workshop.medal == 1 ? "შენი პრიზი სცენასთან გელოდება. აირჩიე!" : "სახელოსნოში გაკეთებული რამე სცენაზე აჩვენე! რომელი, შენ აირჩიე.", "თუ რამე დაიღვარა ან შეგეშალა, თავიდან აჩვენებ. ეს სულ არ ითვლება.");
                        else if (!Lab.LineStarted) dialogue.Line(dialogue.End, Lab.workshop.showed != 0 ? "შენი ნამუშევარი ყველას მოეწონა! ახალს რომ გააკეთებ, ისიც მოიტანე." : "სახელოსნოში რამეს რომ დაასრულებ, აქ, სცენაზე აჩვენე!");
                        else dialogue.Line(dialogue.End, School.Shown == Stands.Length ? "დარბაზი შენი ნამუშევრებით არის სავსე!"
                            : "აქ სამი მაგიდაა. რაც გააკეთე, გამოფინე და პრიზს მიიღებ.", "თუ არ გინდა, ნუ გამოფენ. ლაბორატორია უამისოდაც გაიზრდება.");
                        break;
                }
            }
        }

        private void Pictures(SchoolNPC npc)
        {
            var dialogue = game.Dialogue;
            if (School.pictureDay == Lab.day) { dialogue.Line(dialogue.End, "ნახე, მარილის ირგვლივ საღებავი როგორ გაიფანტა! ხვალ სხვა ფერს ვცდი.", School.waterModel ? "შენი წყლის მოლეკულა კი ნახატის გვერდით ჩამოვკიდე." : "ნამდვილი ფიფქის ექვსი სხივი წყლის მოლეკულების წყობიდან მოდის. " + (Lab.OldLab ? "ერთს ააწყობ? მოდელები აქვე დგას." : Lab.workshop.chamberSeen ? "ერთს ააწყობ? მოდელები შენს მოლეკულების ოთახში დგას." : "")); return; }
            Offer(npc, School.pictures == 0 ? new[] { "სველ აკვარელზე მარილს თუ მოაყრი, ფიფქები გაჩნდება.", "ერთი ქილა მარილი მინდა და ერთი ყვავილი საღებავისთვის. ყვავილები სათბურშია." } : new[] { "ახალი ნახატისთვის ისევ ერთი ქილა და ერთი ყვავილი მინდა." },
                "დავხატოთ?", "დავხატოთ", School.pictures == 0 ? SaltSchool.FirstPicturePay : SaltSchool.PicturePay, () => School.Paint(Lab),
                "ახლა გაქვს: " + Lab.SaltJars + " ქილა, " + School.flowers + " ყვავილი.");
        }

        /// <summary>A word in passing: the errands of a new game come to the lab by themselves.</summary>
        private static string[] Small(string id) => id switch
        {
            "mariam" => new[] { "ჩემი მცენარე ბუზებს იჭერს! ნიადაგიდან საკვები არ ჰყოფნის და ასე შოულობს." },
            "giorgi" => new[] { "ზამთარში კიბე სულ მოყინულია. ფრთხილად იარე!" },
            "ketevan" => new[] { "აკვარიუმს დილის მზე რომ მიადგება, მცენარეებს პაწაწინა ბუშტები უჩნდებათ." },
            "ana" => new[] { "ერთ წვეთ ტბის წყალში მთელი ქალაქია. მიკროსკოპში ჩანს!" },
            "elene" => new[] { "დღეს ფიფქებს ვხატავ. ყველას ექვსი სხივი აქვს." },
            "lasha" => new[] { "ბუშტი მრგვალია, რადგან საპნის აპკი სულ იკუმშება." },
            _ => new[] { "ამ დარბაზში მალე ახალი გამოფენა იქნება!" },
        };

        /// <summary>Nika's wall of lights first; the lamp by the bench when the player asks about it.</summary>
        private void Chat(SchoolNPC npc)
        {
            var dialogue = game.Dialogue;
            dialogue.Line(null, School.lights == 0 ? "კედელს სანათებით ვრთავ, მაგრამ ყველა ჩამქრალია. ოთხი სითხე მაქვს და არ ვიცი, რომელი ატარებს დენს."
                : School.lightsDay < Lab.day ? "ნახე, ბოლო სანათები შევღებე! ახალი მინები უკვე მაგიდაზეა."
                : !ConnectedLab.Compact && !School.ionModel && (Lab.OldLab || Lab.workshop.chamberSeen) ? "ლამაზია! ნეტავ მარილწყალში დენს რა ატარებს? " + (Lab.OldLab ? "სკოლის ლაბორატორიაში" : "შენს მოლეკულების ოთახში") + " ატომების მოდელი დგას." : "ლამაზია! ხვალამდე ამათაც შევღებავ.");
            var options = new List<(string, Action)> { ("გამოვცადოთ", () => { dialogue.End(); Test(); }) };
            if (!School.lampLit && !ConnectedLab.Compact) options.Add(("დიდი ნათურა", () =>
            {
                if (!Lab.LineStarted) { dialogue.Line(dialogue.End, "ლიმონებით ეს ნათურა არ აინთო. მარილწყალი დენს უკეთ ატარებს.", "ერთი ქილა მარილი მომიტანე და ერთად ავანთებთ!"); return; }
                if (Lab.lampPinned) { dialogue.Line(dialogue.End, "ჯერ შენთან აანთე ნათურა. მერე აქაც ზუსტად ისე ავაწყობთ."); return; }
                if (!School.wires) { School.wires = true; GameSaveManager.Instance.Commit(); }
                dialogue.Line(dialogue.End, "ლიმონებით ეს ნათურა არ აინთო. მარილწყალი დენს უკეთ ატარებს, შენ კი მარილი გაქვს.",
                    "სადენები მომიგროვდა. შენს დაფაზე ნათურის მაგიდა ახლა " + Lab.Price(SaltLab.Idea.Lamp) + " ქიმქოინი ღირს.");
            }));
            options.Add(("მერე", dialogue.End));
            dialogue.Offer("დამეხმარები?", options.ToArray());
        }

        /// <summary>Someone sees the thing they asked for in the player's bag.</summary>
        private void Hand(SchoolNPC npc, Action usual)
        {
            var dialogue = game.Dialogue; var ask = Lab.asks.Of(npc.Def.ID); string name = SaltAsks.Name(ask.item);
            bool all = SaltAsks.Stock(Lab, ask.item) >= ask.count - ask.given;
            dialogue.Line(null, "ვაა, " + name + "! ზუსტად ეს მინდოდა.");
            dialogue.Offer("მომცემ?", (all ? "აიღე (+" + ask.pay + ")" : "აიღე", () =>
            {
                int coins = Lab.asks.Give(Lab, npc.Def.ID);
                Emotes.Show(npc.transform, EmoteKind.Heart, 0.4f);
                if (coins > 0) { dialogue.End(); Paid(coins); return; }
                GameSaveManager.Instance.Commit();
                dialogue.Line(dialogue.End, "მადლობა! კიდევ " + (ask.count - ask.given) + " მინდა, როცა გექნება.");
            }), ("სხვა საქმე", usual));
        }

        private void Board(Transform hall)
        {
            SchoolAreas.Prop(hall, "სურვილების დაფა", BoardAt, AskBoard.StandSprite, new Vector2(1.7f, 0.4f));
            WorldInteractable.Create(hall, BoardAt + new Vector2(0, -0.7f), new Vector2(2f, 1.4f), 3f, () => "[E] ვის რა უნდა", AskBoard.Open, null, Glow.Optional);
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

        internal void Paid(int coins)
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
            void Set(string name, string what, int price, Func<bool> buy) => options.Add((name + ": " + price, () =>
            {
                if (!buy()) { dialogue.Line(dialogue.End, what + " " + (price - Data.chemCoins) + " ქიმქოინი გაკლია."); return; }
                GameSaveManager.Instance.Commit(); AudioManager.Instance?.Coin(); dialogue.Line(dialogue.End, what + " უკვე შენს მაგიდაზეა.");
            }));
            void Kit(SaltMakes.Kind kind, string name, string what) { if (Lab.makes.sets[(int)kind] < SaltMakes.MaxSets) Set(name, what, SaltMakes.SetPrice(kind), () => Lab.makes.Buy(kind, ref Data.chemCoins)); }
            Kit(SaltMakes.Kind.Soap, "საპნის ნაკრები", "ზეთი და ტუტე. სათვალე და ხელთათმანიც შიგნითაა.");
            if (Lab.makes.Taught(SaltMakes.Kind.Soap)) Kit(SaltMakes.Kind.Chalk, "ცარცის ნაკრები", "ორი გამჭვირვალე სითხე. ერთად საინტერესოა!");
            if (Lab.makes.dye) Kit(SaltMakes.Kind.Dye, "საღებავის ნაკრები", "შაბი, ენდრო, ხავერდა და თეთრი ქსოვილი.");
            if (Lab.makes.charm) Kit(SaltMakes.Kind.Charm, "სამკაულის ნაკრები", "შაბიამანი და რკინის სამკაულები.");
            if (Lab.makes.jars && MixBenchUI.Empty.Any()) Set("ქილების შევსება", "დაცლილი ქილები შევავსე.", SaltMakes.JarsPrice, () =>
            {
                if (Data.chemCoins < SaltMakes.JarsPrice) return false;
                Data.chemCoins -= SaltMakes.JarsPrice;
                foreach (var jar in MixBenchUI.Empty.ToArray()) LabProgress.Give(jar.ID, 3);
                return true;
            });
            if (Lab.LineStarted) Add(Ware.Pleated, "ნაოჭიანი ფილტრი", "მეტი ნაოჭი, მეტი ადგილი: წყალი ორჯერ სწრაფად გადის.");
            if (Lab.LineStarted) Add(Ware.Warm, "თბილი ფირფიტა", "ჯამებს ქვემოდან ათბობს, წყალი უფრო სწრაფად ორთქლდება.");
            if (options.Count == 0) { dialogue.Line(dialogue.End, Lab.LineStarted ? "ყველაფერი უკვე შენთან არის. ქვამარილისთვის კი ყოველდღე შემოიარე." : "ყველაფერი უკვე შენთან არის!"); return; }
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

        // ------------------------------------------------------------ Nika's lights and the model tables

        private static Vector2 LightAt(int slot) => new Vector2(SchoolLayout.HallBoardX + (slot % 3 - 1) * 0.66f, SchoolAreas.BackWall + (slot < 3 ? 2.55f : 1.45f));

        private void Lights(Transform hall)
        {
            LaboratoryArt.Draw(hall, "სანათების კედელი", new Vector2(SchoolLayout.HallBoardX, SchoolAreas.BackWall + 2), LightWall, -287);
            wallGlow = LaboratoryArt.Draw(hall, "სანათების შუქი", new Vector2(SchoolLayout.HallBoardX, SchoolAreas.BackWall + 1.8f), DecorArt.Soft(), -284);
            wallGlow.transform.localScale = Vector3.one * 6;
            for (int i = 0; i < lights.Length; i++) lights[i] = LaboratoryArt.Draw(hall, "სანათი", LightAt(i), null, -285);
            next = LaboratoryArt.Draw(hall, "მოციმციმე სანათი", Vector2.zero, DecorArt.Soft(), -284);
            next.transform.localScale = Vector3.one * 1.4f;
            var table = SchoolAreas.Prop(hall, "გამოცდის მაგიდა", TestAt, RoomArt.Counter(46), new Vector2(1.9f, 0.5f));
            LaboratoryArt.Draw(table.transform, "ჭიქები", new Vector2(-0.1f, 1.02f), TestCups, 8);
            ionCard = LaboratoryArt.Draw(table.transform, "იონის ბარათი", new Vector2(0.7f, 1.3f), IonSprite, 9);
            WorldInteractable.Create(hall, TestAt + new Vector2(0, -0.9f), new Vector2(2.2f, 1.3f), 3f, () => "[E] ნიკას სანათები", Test);
        }

        private void Test() => SampleBench.Open(coins =>
        {
            if (coins > 0) Paid(coins); else { GameSaveManager.Instance.Commit(); Show(); }
            foreach (var npc in game.Classmates) if (npc.Def.ID == "nika") Emotes.Show(npc.transform, EmoteKind.Heart, 0.4f);
        });

        /// <summary>What makes Ana's side of the lab a place to sit and look: her desk, books, a rug and a lamp.</summary>
        private static void Corner(Transform nook)
        {
            var rug = LaboratoryArt.Draw(nook, "ხალიჩა", new Vector2(0, 2.2f), RoomArt.Runner, -295); rug.color = new Color(0.72f, 0.5f, 0.66f); rug.drawMode = SpriteDrawMode.Tiled; rug.size = new Vector2(7.5f, 1.6f);
            void Stand(string name, Vector2 at, Sprite sprite, float width) { SchoolAreas.Prop(nook, name, at, sprite, new Vector2(width, 0.6f)); AcademyArt.ContactShadow(nook, at, width + 0.4f, -298); }
            Stand("ანას მაგიდა", LabInks.TableAt, RoomArt.ReadingDesk, 2.4f);
            Stand("წიგნების კარადა", new Vector2(3.8f, SchoolAreas.BackWall - 0.5f), RoomArt.Cabinet(0, books: true), 1.9f);
            Stand("დიდი მცენარე", new Vector2(-4.4f, SchoolAreas.BackWall - 0.7f), RoomArt.Plant(0), 0.8f);
            foreach (float x in new[] { -1.1f, 4.75f })
            {
                LaboratoryArt.Draw(nook, "ლამპარი", new Vector2(x, SchoolAreas.BackWall + (x > 0 ? 2.9f : 1.4f)), RoomArt.Sconce, -287);
                LabAtmosphere.Instance?.AddGlow(nook, new Vector2(x, SchoolAreas.BackWall + 0.8f), new Color(1f, 0.8f, 0.5f), 3.5f, false);
            }
            PersonalLab.DoorSign(nook, "ანას კუთხე", new Vector2(LabInks.PictureX, SchoolAreas.BackWall + 3.3f), -286, 2.6f, true);
        }

        private void ModelTable(Transform room, Vector2 at, Kit kit, Sprite model, string prompt)
        {
            var table = SchoolAreas.Prop(room, "მოდელების მაგიდა", at, RoomArt.SideTable, new Vector2(1f, 0.5f));
            LaboratoryArt.Draw(table.transform, "მოდელი", new Vector2(0, 1.35f), model, 7);
            WorldInteractable.Create(room, at + new Vector2(0, -0.5f), new Vector2(2f, 1.5f), 2.7f, () => prompt, () => Model(kit));
        }

        /// <summary>A model table from the school or from a bench in the lab. An open question sets it up; after that it is free to explore.</summary>
        public static void Model(Kit kit)
        {
            var game = LabGame.Instance;
            game.Tables.Made = Answered;
            game.Tables.Open(kit);
            if (kit == Kits.Atoms && !School.ionModel) game.Tables.Ask("რა ატარებს დენს მარილწყალში?", "ეს ნატრიუმის ატომია. შეეხე ერთ ელექტრონს, რომ მოაცილო, და დააჭირე „" + kit.Action + "“", new[] { 11, 12, 11 });
            else if (kit == Kits.Molecules && !School.waterModel) game.Tables.Ask("როგორია წყლის მოლეკულა?", "ჩააგდე ორი წყალბადი და ერთი ჟანგბადი. მერე ჟანგბადიდან თითო წყალბადამდე ბმა გაავლე.", new int[kit.Parts.Length]);
        }

        private static bool Answered(Kit kit, int[] parts)
        {
            bool ion = kit == Kits.Atoms && !School.ionModel && parts[0] == 11 && parts[2] == 10 && Kits.Holds(parts[0], parts[1]);
            bool water = kit == Kits.Molecules && !School.waterModel && Kits.Molecules.Match(parts)?.ID == "H2O";
            if (!ion && !water) return false;
            School.ionModel |= ion; School.waterModel |= water;
            GameSaveManager.Instance.Commit();
            if (LabGame.Instance.TryGetComponent<LabSchool>(out var school)) school.Show();
            return true;
        }

        /// <summary>The next place on the wall flickers: that is what the hall is missing.</summary>
        private void Update()
        {
            if (ConnectedLab.Compact) foreach (var npc in game.Classmates) npc.Away = Data.plain.Waiting is GlassLab.Order order && order.Who == npc.Def.ID; // that one is at the lab
            if (next != null) next.color = new Color(1f, 0.86f, 0.5f, Juice.Calm ? 0.25f : 0.1f + 0.35f * Mathf.Clamp01(Mathf.PerlinNoise(Time.time * 3, 0) * 2 - 0.8f));
        }

        /// <summary>The rooms always show the save, whoever is talking and whatever window is open.</summary>
        private void Show()
        {
            if (lamp != null) // not in a new game's school
            {
                lamp.sprite = School.lampLit ? HallLampSprite : OutcomeArt.Lamp(false); halo.enabled = School.lampLit; ice.enabled = !School.iceGone;
                picture.sprite = PictureSprite(School.pictures == 0 ? 0 : 1 + (School.pictures - 1) % 3); waterCard.enabled = School.waterModel;
            }
            for (int i = 0; i < exhibits.Length; i++) if (exhibits[i] != null) exhibits[i].enabled = School.shown[i];
            // The newest light of each place: after a full wall the next round replaces them in another colour.
            int count = School.lights, painted = School.Painted(Lab);
            for (int i = 0; i < lights.Length; i++)
            {
                int made = count - 1 - i < 0 ? -1 : count - 1 - (count - 1 - i) % lights.Length;
                lights[i].sprite = made < 0 ? LightSprite((SaltSchool.Wish)(i % 3), 0, 0) : LightSprite((SaltSchool.Wish)(made % 3), 1, made < painted ? 1 + made / lights.Length % 3 : 0);
            }
            next.transform.localPosition = LightAt(count % lights.Length);
            wallGlow.color = new Color(1f, 0.84f, 0.5f, 0.06f * Mathf.Min(count, lights.Length));
            ionCard.enabled = School.ionModel;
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

        /// <param name="level">0 dark, 1 lit.</param>
        /// <param name="paint">0: plain glass, as it leaves the test table; 1 to 3: painted by Nika.</param>
        public static Sprite LightSprite(SaltSchool.Wish kind, int level, int paint) => Art("light_" + kind + level + paint, 15, 20, p =>
        {
            Color32 tint = paint == 1 ? new Color32(232, 104, 84, 255) : paint == 2 ? new Color32(92, 132, 214, 255) : new Color32(150, 98, 190, 255);
            Color32 glass = level == 0 ? new Color32(92, 108, 112, 255) : paint == 0 ? new Color32(250, 240, 204, 255) : tint, core = level == 0 ? new Color32(120, 134, 136, 255) : new Color32(255, 226, 120, 255);
            p.Fill(7, 16, 7, 19, Ink);
            if (kind == SaltSchool.Wish.Bright)
            {
                p.Box(2, 2, 12, 14, glass, Ink); p.Fill(4, 15, 10, 16, Ink); p.Fill(4, 0, 10, 1, Ink);
                p.Fill(5, 4, 9, 12, core); if (paint > 0) { p.Fill(3, 5, 11, 5, tint); p.Fill(3, 11, 11, 11, tint); }
            }
            else if (kind == SaltSchool.Wish.Dim)
            {
                for (int y = 0; y < 16; y++) for (int x = 0; x < 15; x++)
                {
                    float disc = Vector2.Distance(new Vector2(x, y), new Vector2(7, 8)), bite = Vector2.Distance(new Vector2(x, y), new Vector2(12, 10));
                    if (disc <= 7.2f && bite > 5) p.Dot(x, y, disc > 6 || bite <= 6 ? Ink : disc < 5 && bite > 7 ? core : glass);
                }
                p.Fill(7, 15, 7, 19, Ink);
            }
            else
            {
                p.Disc(7, 8, 7, Ink); p.Disc(7, 8, 6, glass);
                foreach (var (x, y) in new[] { (4, 9), (7, 12), (10, 8), (6, 5), (9, 4), (7, 8) }) p.Fill(x, y, x + 1, y + 1, core);
            }
        }, new Vector2(0.5f, 0.5f));
        private static Sprite LightWall => Art("light_wall", 50, 56, p =>
        {
            p.Box(0, 0, 49, 55, new Color32(74, 98, 96, 255), Ink); p.Fill(2, 52, 47, 53, new Color32(150, 104, 60, 255)); p.Fill(2, 2, 47, 3, new Color32(150, 104, 60, 255));
            foreach (int y in new[] { 26, 50 }) for (int x = 3; x < 47; x++) p.Dot(x, y + (x % 16 < 8 ? 0 : 1), Ink); // two wires
        }, new Vector2(0.5f, 0.5f));
        private static Sprite TestCups => Art("test_cups", 32, 12, p => { for (int x = 0; x < 32; x += 8) { p.Fill(x, 0, x + 6, 8, Ink); p.Fill(x + 1, 1, x + 5, 8, Glass); p.Fill(x + 1, 1, x + 5, 5, Water); } });
        private static Sprite IonSprite => Art("card_ion", 15, 15, p => { p.Box(0, 0, 14, 14, RoomArt.Cream, Ink); p.Disc(7, 7, 5, new Color32(150, 104, 210, 255)); p.Fill(5, 7, 9, 7, Color.white); p.Fill(7, 5, 7, 9, Color.white); }, new Vector2(0.5f, 0.5f));
        private static Sprite WaterSprite => Art("card_water", 19, 15, p => { p.Box(0, 0, 18, 14, RoomArt.Cream, Ink); p.Disc(4, 5, 2.4f, Ink); p.Disc(14, 5, 2.4f, Ink); p.Disc(4, 5, 1.5f, Color.white); p.Disc(14, 5, 1.5f, Color.white); p.Disc(9, 8, 4, new Color32(226, 84, 80, 255)); }, new Vector2(0.5f, 0.5f));

        private static Sprite HallLampSprite => Art("lamp", 38, 30, p => { p.Fill(0, 0, 37, 1, Ink); Cups(p, 1); p.Fill(22, 12, 30, 12, Ink); Bulb(p, 31, 22); });
        private static Sprite LampSprite => Art("exhibit_lamp", 34, 20, p => { Cups(p, 0); p.Fill(20, 12, 28, 12, Ink); Bulb(p, 28, 14); });
        internal static Sprite JarSprite => Art("exhibit_salt", 14, 16, p => { p.Fill(0, 0, 13, 13, Ink); p.Fill(1, 1, 12, 12, Glass); p.Fill(1, 1, 12, 9, Salt); p.Fill(1, 13, 12, 15, Gold); p.Fill(1, 4, 12, 5, Water); });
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
        internal static Sprite PictureSprite(int colour) => Art("picture_" + colour, 50, 36, p =>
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
