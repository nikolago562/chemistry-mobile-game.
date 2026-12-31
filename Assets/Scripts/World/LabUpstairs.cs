using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Room = ChemistryGame.SaltRooms.Room;

namespace ChemistryGame
{
    /// <summary>The art room, the washroom and the chemistry classroom: someone to talk to, something to do, and walls that keep what the player made.</summary>
    public sealed class LabUpstairs : MonoBehaviour
    {
        public static readonly Vector2 PersonAt = new Vector2(1.2f, 0.7f), TableAt = new Vector2(4, 0.2f), SlateAt = new Vector2(-4.4f, SchoolAreas.BackWall + 1.95f);
        private static readonly Vector2 TeacherAt = new Vector2(-1.9f, 3.1f);
        private static readonly float[] PictureX = { -6, -3.6f, 3.6f }, BasinX = { -6, -3.6f, 3.6f, 6 };
        private const string Teacher = "მასწავლებელი";
        /// <summary>Where each activity is used from.</summary>
        public static Vector2 UseAt(int room) => room == (int)Room.Lessons ? new Vector2(SlateAt.x, SchoolAreas.BackWall - 1) : TableAt + new Vector2(0, -0.6f);

        private static readonly ClassmateDef[] Newcomers =
        {
            Person("elene", "ელენე", "ელენეს", "ხატვა უყვარს", new Color32(226, 172, 128, 255), new Color32(150, 72, 44, 255), new Color32(196, 92, 72, 255), 1.15f),
            Person("lasha", "ლაშა", "ლაშას", "ბუშტების ოსტატი", new Color32(244, 206, 168, 255), new Color32(52, 40, 44, 255), new Color32(74, 168, 178, 255), 0.88f),
        };
        private static ClassmateDef Person(string id, string name, string genitive, string role, Color32 skin, Color32 hair, Color32 shirt, float voice) => new ClassmateDef { ID = id, Name = name, Genitive = genitive, Role = role, Skin = skin, Hair = hair, Shirt = shirt, Voice = voice };
        /// <summary>The two who are only in this game's school.</summary>
        public static ClassmateDef Newcomer(string id) => Array.Find(Newcomers, n => n.ID == id);

        private LabGame game;
        private LabSchool school;
        private StandIn teacher;
        private readonly SpriteRenderer[] pictures = new SpriteRenderer[SaltRooms.Pictures], mirrors = new SpriteRenderer[4], soaps = new SpriteRenderer[4];
        private SpriteRenderer slate, dish;
        private GameObject bubbles;
        private TMP_Text record;

        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        private static SaltRooms Rooms => Lab.rooms;

        public void Build(LabGame lab, LabSchool owner)
        {
            game = lab; school = owner;
            var atmosphere = LabAtmosphere.Instance;
            Transform art = lab.Areas.Room(SaltRooms.Art), wash = lab.Areas.Room(SaltRooms.Wash), lessons = lab.Areas.Room(SaltRooms.Lessons);

            for (int i = 0; i < pictures.Length; i++) pictures[i] = LaboratoryArt.Draw(art, "ნახატი", new Vector2(PictureX[i], SchoolAreas.BackWall + 2.1f), null, -286);
            var table = SchoolAreas.Prop(art, "სახატავი მაგიდა", TableAt, RoomArt.Counter(64), new Vector2(2.6f, 0.6f));
            LaboratoryArt.Draw(table.transform, "სითხეები", new Vector2(-0.1f, 1.05f), JarsSprite, 8);
            Station(art, Room.Art, "[E] ფერმცვლელი ნახატი", () => Do(Room.Art));
            SchoolAreas.Prop(art, "მოლბერტი", new Vector2(-4.6f, -0.6f), EaselSprite, new Vector2(1.2f, 0.4f));
            for (int i = 0; i < 2; i++) SchoolAreas.Prop(art, "თარო", new Vector2(6.6f - i * 13.2f, 3.9f), RoomArt.Cabinet(i), new Vector2(1.8f, 0.6f));
            SchoolAreas.Prop(art, "მცენარე", new Vector2(-7.2f, -4.6f), RoomArt.Plant(0), new Vector2(0.7f, 0.4f)); SchoolAreas.Prop(art, "სკამი", new Vector2(4.6f, -4.4f), RoomArt.Bench, new Vector2(1.6f, 0.5f));

            for (int i = 0; i < BasinX.Length; i++)
            {
                mirrors[i] = LaboratoryArt.Draw(wash, "სარკე", new Vector2(BasinX[i], SchoolAreas.BackWall + 1.15f), null, -286);
                var basin = SchoolAreas.Prop(wash, "ნიჟარა", new Vector2(BasinX[i], SchoolAreas.BackWall - 0.9f), RoomArt.Basin, new Vector2(1.5f, 0.6f));
                soaps[i] = LaboratoryArt.Draw(basin.transform, "საპონი", new Vector2(0.5f, 1.12f), ProductBench.PieceSprite(SaltMakes.Kind.Soap, i % 3, true), 8);
            }
            table = SchoolAreas.Prop(wash, "ბუშტების მაგიდა", TableAt, RoomArt.Counter(64), new Vector2(2.6f, 0.6f));
            dish = LaboratoryArt.Draw(table.transform, "ჯამი", new Vector2(0, 1.02f), null, 8);
            Station(wash, Room.Wash, "[E] საპნის ბუშტები", () => Do(Room.Wash));
            bubbles = new GameObject("ბუშტები"); bubbles.transform.SetParent(wash, false);
            foreach (var at in new[] { TableAt + new Vector2(0, 1.5f), new Vector2(-6, 4.9f), new Vector2(-3.6f, 4.9f), new Vector2(6, 4.9f) }) atmosphere?.AddBubbles(bubbles.transform, at, 9);
            record = PersonalLab.DoorSign(wash, "", new Vector2(-4.8f, SchoolAreas.BackWall + 3.35f), -286, 3.4f, true);
            SchoolAreas.Prop(wash, "მცენარე", new Vector2(7.2f, -4.6f), RoomArt.Plant(1), new Vector2(0.7f, 0.4f)); SchoolAreas.Prop(wash, "სკამი", new Vector2(-4.6f, -4.4f), RoomArt.Bench, new Vector2(1.6f, 0.5f));

            slate = LaboratoryArt.Draw(lessons, "დაფა", SlateAt, null, -286);
            Station(lessons, Room.Lessons, "[E] კლასის დაფა", () => Do(Room.Lessons));
            LaboratoryArt.Draw(lessons, "პერიოდული ცხრილი", new Vector2(4, SchoolAreas.BackWall + 1.2f), DecorArt.PeriodicChart(), -286);
            foreach (float x in new[] { -4.4f, 4.4f }) foreach (float y in new[] { -0.4f, -3.6f }) SchoolAreas.Prop(lessons, "მერხი", new Vector2(x, y), RoomArt.ReadingDesk, new Vector2(2.3f, 0.6f));
            SchoolAreas.Prop(lessons, "თარო", new Vector2(6.8f, 3.9f), RoomArt.Cabinet(2, true), new Vector2(1.8f, 0.6f));
            teacher = StandIn.Create(Teacher, "teacher", 1, game.Dialogue.Teacher.GetComponentInChildren<SpriteRenderer>());
            teacher.transform.SetParent(lessons, true); teacher.Show((Vector2)lessons.position + TeacherAt);
            WorldInteractable.Create(teacher.transform, new Vector2(0, -0.1f), new Vector2(2, 1.6f), 2.5f, () => "[E] " + Teacher, () => game.Dialogue.Converse(teacher, Teacher, () => Speak(Room.Lessons)), null, Glow.Optional);

            foreach (var (room, x) in new[] { (art, -2.3f), (art, 1.9f), (wash, -2f), (wash, 2f), (lessons, 1.9f), (lessons, 6.8f) })
            {
                LaboratoryArt.Draw(room, "ლამპარი", new Vector2(x, SchoolAreas.BackWall + 2.4f), RoomArt.Sconce, -288);
                atmosphere?.AddGlow(room, new Vector2(x, SchoolAreas.BackWall + 2.4f), new Color(1f, 0.8f, 0.5f), 2.2f, false);
            }
            Show();
        }

        private static void Station(Transform room, Room kind, string prompt, Action use) => WorldInteractable.Create(room, UseAt((int)kind), new Vector2(2.8f, 1.4f), kind == Room.Lessons ? 2.4f : 3, () => prompt, use);

        /// <summary>Continues a talk that is already open.</summary>
        public void Talk(SchoolNPC npc) => Speak(npc.Def.ID == "elene" ? Room.Art : Room.Wash);

        private void Speak(Room room)
        {
            var dialogue = game.Dialogue;
            bool first = Rooms.used[(int)room] == 0;
            if (!Rooms.CanUse(Lab, room)) { dialogue.Line(dialogue.End, Missing(room)); return; }
            dialogue.Line(null, room switch
            {
                Room.Art => first && !Lab.makes.Taught(SaltMakes.Kind.Paper) ? "რა ლამაზი ვარსკვლავია! ქაღალდი მე მაქვს, ფერსაც იცვლის." : first ? "შენი ქაღალდი ფერს იცვლის? მაშინ საღებავი არც გვჭირდება! პირველი ფურცელი ჩემგან." : "კედელზე შენი ნახატისთვის ადგილი მაქვს!",
                Room.Wash => first && !Lab.makes.Taught(SaltMakes.Kind.Soap) ? "ნახე, რა ჭუჭყიანი სარკეებია! შენი ლუფა უშველის. ჯერ ბუშტი გავბეროთ!" : first ? "ნახე, რა ჭუჭყიანი სარკეებია! შენი საპონი უშველის. ჯერ ბუშტი გავბეროთ!" : Rooms.record + " სმ! ამაზე დიდს გაბერავ?",
                _ => first && !Lab.makes.Taught(SaltMakes.Kind.Chalk) ? "შენმა გაზმა კირიან წყალში ცარცი გააჩინა! დაფაზე პირველი შენ დახატე." : first ? "ეს დაფა დიდხანს ცარიელი იყო. შენი ცარცით პირველი შენ დახატე!" : "ლამაზია! ახალს დახატავ?",
            });
            dialogue.Offer(room == Room.Wash ? "გავბეროთ?" : "დავხატოთ?", ("კი!", () => { dialogue.End(); Do(room); }), ("მერე", dialogue.End));
        }
        private static string Missing(Room room) => !Lab.makes.Taught(SaltRooms.Key(room)) ? room == Room.Art ? "ახალი ნახატისთვის კიდევ ერთი ვარსკვლავი მომიტანე!" : room == Room.Wash ? "სარკეებს კიდევ ერთი ლუფა სჭირდება. მომიტანე!" : "ცარცი დაილია. ერთი ქილა გაზი მოიტანე, კირიანი წყლით ახალს მივიღებთ!"
            : room == Room.Art ? "ქაღალდი გათავდა. კიდევ ერთი ფერმცვლელი ფურცელი მომიტანე!" : room == Room.Wash ? "საპონი გათავდა. ერთი ნაჭერი მომიტანე!" : "ცარცი დაილია. ერთი ნაჭერი მოიტანე!";

        private void Do(Room room)
        {
            if (!Rooms.CanUse(Lab, room)) { game.HUD.Notify(Missing(room)); return; }
            void Kept(int coins)
            {
                if (coins > 0) school.Paid(coins); else GameSaveManager.Instance.Commit();
                Show();
                var person = room == Room.Lessons ? teacher.transform : game.Classmates.Find(n => n.Def.ID == (room == Room.Art ? "elene" : "lasha")).transform;
                if (room != Room.Wash || coins > 0) Emotes.Show(person, EmoteKind.Heart, 0.4f);
            }
            if (room == Room.Wash) BubbleBench.Open(Kept); else DrawBoard.Open(room, Kept);
        }

        private void Show()
        {
            for (int i = 0; i < pictures.Length; i++) pictures[i].sprite = DrawBoard.Framed(Rooms.pictures[i], false, 2);
            slate.sprite = DrawBoard.Framed(Rooms.board, true, 3);
            bool clean = Rooms.used[(int)Room.Wash] > 0; // dull until the player's soap is first used here
            foreach (var mirror in mirrors) mirror.sprite = RoomArt.Mirror(clean);
            foreach (var soap in soaps) soap.enabled = clean;
            bubbles.SetActive(clean); dish.sprite = BubbleBench.DishSprite(Rooms.breaths > 0);
            record.text = Rooms.record > 0 ? "რეკორდი: " + Rooms.record + " სმ" : "რეკორდი: ?";
        }

        /// <summary>The same picture held by its middle, for signs.</summary>
        internal static Sprite Centred(Sprite art) => Sprite.Create(art.texture, art.rect, new Vector2(0.5f, 0.5f), art.pixelsPerUnit, 0, SpriteMeshType.FullRect);

        private static Sprite JarsSprite => DecorArt.Paint("art_jars", 44, 14, p =>
        {
            for (int i = 0; i < 3; i++) { int x = i * 11; p.Box(x, 0, x + 8, 10, new Color32(206, 230, 240, 255), RoomArt.Ink); p.Fill(x + 2, 10, x + 6, 12, RoomArt.Ink); p.Fill(x + 2, 3, x + 6, 6, i == 0 ? new Color32(246, 220, 96, 255) : i == 1 ? Color.white : new Color32(176, 206, 226, 255)); }
            p.Box(34, 0, 43, 3, new Color32(146, 104, 178, 255), RoomArt.Ink);
        }, LabFixtures.PixelsPerUnit);
        private static Sprite EaselSprite => DecorArt.Paint("art_easel", 40, 56, p =>
        {
            Color32 wood = new Color32(170, 116, 70, 255);
            for (int y = 0; y < 54; y++) { int lean = y / 5; p.Fill(3 + lean, y, 5 + lean, y, y % 54 == 0 ? RoomArt.Ink : wood); p.Fill(34 - lean, y, 36 - lean, y, wood); p.Dot(2 + lean, y, RoomArt.Ink); p.Dot(37 - lean, y, RoomArt.Ink); }
            p.Box(3, 15, 36, 19, wood, RoomArt.Ink); p.Box(5, 19, 34, 47, RoomArt.Cream, RoomArt.Ink);
            p.Disc(20, 32, 7, new Color32(240, 104, 140, 255)); p.Disc(20, 32, 3, new Color32(86, 128, 214, 255)); p.Fill(19, 22, 20, 25, new Color32(74, 172, 128, 255));
        }, LabFixtures.PixelsPerUnit);
    }
}
