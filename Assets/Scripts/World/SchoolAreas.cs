using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>A trigger zone with an "[E] …" prompt that runs an action. Used for most new props.</summary>
    public sealed class WorldInteractable : MonoBehaviour
    {
        public Func<string> PromptText;
        public Func<bool> Available;
        public Action Use;
        private bool near;
        private GameObject prompt;
        private TMPro.TMP_Text label;
        private Focus focus;

        private bool Usable => Available == null || Available();

        /// <summary>A tap this far above the zone still means this thing.</summary>
        public float Tall { set => focus.Tall = value; }
        public static WorldInteractable Create(Transform parent, Vector2 local, Vector2 size, float promptHeight, Func<string> text, Action use, Func<bool> available = null, Glow glow = Glow.Equipment, Func<bool> objective = null)
        {
            var go = new GameObject("ურთიერთქმედება", typeof(BoxCollider2D), typeof(WorldInteractable));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = local;
            var zone = go.GetComponent<BoxCollider2D>(); zone.isTrigger = true; zone.size = size;
            var item = go.GetComponent<WorldInteractable>();
            item.PromptText = text; item.Use = use; item.Available = available;
            item.prompt = new GameObject("მინიშნება");
            item.prompt.transform.SetParent(go.transform, false);
            PersonalLab.Label(item.prompt.transform, text(), new Vector2(0, promptHeight), Color.white);
            item.label = item.prompt.GetComponentInChildren<TMPro.TMP_Text>();
            item.prompt.SetActive(false);
            // A prompt without "[E]" means today's use is spent ("…ხვალამდე ისვენებს"), so it turns green and quiet.
            item.focus = Focus.Attach(go, size, Vector2.zero, () =>
                !item.Usable ? Glow.Hidden : item.PromptText().StartsWith("[E]") ? glow : Glow.Done, () => objective != null && objective() || ConnectedLab.Active && Missions.IsTarget(go.transform.position));
            return item;
        }

        private void Update()
        {
            focus.Near = near && Usable;
            bool allowed = focus.IsFocused && !LabUI.AnyOpen;
            if (prompt.activeSelf != allowed) { prompt.SetActive(allowed); if (allowed) label.text = LabUI.Prompt(PromptText()); }
            if (allowed && TouchControls.Interact) { Use?.Invoke(); if (prompt.activeSelf) label.text = LabUI.Prompt(PromptText()); }
        }
        private void OnTriggerEnter2D(Collider2D other) { if (other.GetComponentInParent<PlayerController>() != null) near = true; }
        private void OnTriggerExit2D(Collider2D other) { if (other.GetComponentInParent<PlayerController>() != null) near = false; }
    }

    /// <summary>A threshold that takes the player through, unless a tapped walk only crosses it.</summary>
    public abstract class Doorway : MonoBehaviour
    {
        protected abstract bool Settling { get; }
        protected abstract void Enter();
        private void OnTriggerEnter2D(Collider2D other) { if (other.GetComponentInParent<PlayerController>() is { } player) StartCoroutine(Step(player, other)); }
        /// <summary>Doors rest for a moment after an arrival; feet already waiting on this one then go through.</summary>
        private System.Collections.IEnumerator Step(PlayerController player, Collider2D feet)
        {
            var zone = GetComponent<BoxCollider2D>();
            if (Settling) { while (Settling) yield return null; if (!zone.IsTouching(feet)) yield break; }
            if (!player.PassingBy(zone)) Enter();
        }
    }

    /// <summary>Door trigger between school areas.</summary>
    public sealed class AreaDoor : Doorway
    {
        protected override bool Settling => Areas.Settling;
        protected override void Enter() => Areas.Travel(To, gameObject);
        public string To;
        public SchoolAreas Areas;
        /// <summary>The door's own art: it takes on the glow, so the destination door stands out, not just its threshold.</summary>
        public SpriteRenderer Leaf;
        private void Start()
        {
            var zone = GetComponent<BoxCollider2D>();
            // The door the trail leads to is the objective: it gets the strongest glow, not just the quiet door one.
            bool Destination() => Missions.IsTarget(transform.position);
            Focus.Attach(gameObject, zone.size, zone.offset, () => Glow.Door, Destination).Selectable = false;
            // The destination door also gets an outline around the whole door, above the wall art (the threshold ring alone is easy to miss).
            if (Leaf == null) return;
            var frame = new GameObject("კარის კონტური"); frame.transform.SetParent(transform, false);
            var outline = Focus.Attach(frame, new Vector2(Leaf.bounds.size.x + 0.2f, Leaf.bounds.size.y + 0.2f), (Vector2)(Leaf.bounds.center - transform.position),
                () => Destination() ? Glow.Door : Glow.Hidden, Destination);
            outline.Selectable = false;
            outline.RingOrder = Leaf.sortingOrder + 3;
        }
    }

    public sealed class AreaDef
    {
        public string ID, Name, Purpose;
        public Vector2 Origin;
        private int half;
        /// <summary>Set where the connected lab's room is wider than the campaign's.</summary>
        public int Wide;
        public int HalfWidth { get => Wide > 0 && ConnectedLab.Active ? Wide : half; set => half = value; }
        /// <summary>The front (bottom) wall's height; the back wall is <see cref="SchoolAreas.BackWall"/>.</summary>
        public float Front = -5.7f;
        public int Reputation;
        /// <summary>Only the connected lab's school has it.</summary>
        public bool Connected;
    }

    /// <summary>
    /// The small school around the classroom: hallway hub, storage room, reading corner,
    /// greenhouse and science-fair exhibition room. Each area has its own reason to visit.
    /// </summary>
    public sealed class SchoolAreas : MonoBehaviour
    {
        public const float BackWall = 5.5f;
        public const string Courtyard = "courtyard";
        public static readonly AreaDef[] Defs =
        {
            new AreaDef { Wide = 10, ID = "hallway", Name = "დერეფანი", Purpose = "განცხადებების დაფა, ჯილდოების ვიტრინა და კლასელები", Origin = new Vector2(200, 0), HalfWidth = SchoolLayout.HallHalfWidth, Front = SchoolLayout.HallFront },
            new AreaDef { ID = "storage", Name = "სათავსო", Purpose = "ყოველდღიური მასალები და ლაბორანტი ქეთევანი", Origin = new Vector2(260, 0), HalfWidth = 8 },
            new AreaDef { ID = "reading", Name = "კითხვის კუთხე", Purpose = "ქიმიური ფაქტები და წყნარი დასვენება", Origin = new Vector2(300, 0), HalfWidth = 8 },
            new AreaDef { ID = "greenhouse", Name = "სათბური", Purpose = "მცენარეების მორწყვა, მოსავალი და წვიმის წყალი", Origin = new Vector2(340, 0), HalfWidth = 9 },
            new AreaDef { ID = "exhibition", Name = "გამოფენის დარბაზი", Purpose = "სამეცნიერო ბაზრობა და მოგზაური მკვლევარი", Origin = new Vector2(390, 0), HalfWidth = 11, Reputation = 1 },
            new AreaDef { ID = Courtyard, Name = "ეზო", Purpose = "სკოლის ეზო სათბურის გვერდით", Origin = new Vector2(440, 0), HalfWidth = 9, Connected = true },
            new AreaDef { ID = SaltRooms.Upstairs, Name = "მეორე სართული", Origin = new Vector2(490, 0), HalfWidth = SchoolLayout.HallHalfWidth, Front = SchoolLayout.HallFront, Connected = true },
            new AreaDef { ID = SaltRooms.Lessons, Name = "ქიმიის კლასი", Origin = new Vector2(540, 0), HalfWidth = 8, Connected = true },
            new AreaDef { ID = SaltRooms.Art, Name = "სამხატვრო", Origin = new Vector2(590, 0), HalfWidth = 8, Connected = true },
            new AreaDef { ID = Workshop.Area, Name = "ალქიმიკოსის სახელოსნო", Origin = new Vector2(690, 0), HalfWidth = Workshop.Columns / 2, Connected = true },
            new AreaDef { ID = Workshop.Chamber, Name = "მოლეკულების ოთახი", Origin = new Vector2(830, 0), HalfWidth = 8, Front = -3.4f, Connected = true },
            new AreaDef { ID = GlassRoom.Area, Name = "ჩემი ლაბორატორია", Origin = new Vector2(880, 0), HalfWidth = (int)GlassLab.HalfWidth, Front = -3.4f, Connected = true },
            new AreaDef { ID = SchoolHouse.Area, Name = "სკოლის ლაბორატორია", Origin = new Vector2(930, 0), HalfWidth = 9, Front = -3.4f, Connected = true },
            new AreaDef { ID = Bedroom.Area, Name = "ჩემი ოთახი", Origin = new Vector2(780, 0), HalfWidth = 8, Front = -3.4f, Connected = true },
            new AreaDef { ID = SaltRooms.Wash, Name = "აბაზანა", Origin = new Vector2(640, 0), HalfWidth = 8, Connected = true },
        };

        public string Current { get; private set; } = "classroom";
        public bool InArea => Current != "classroom";
        public static Vector2 ClassroomDoor = SchoolLayout.HallwayDoor;
        private LabGame game;
        private float travelAfter;
        private readonly Dictionary<string, Transform> roots = new Dictionary<string, Transform>();

        public Transform Room(string id) => roots[id];
        public static AreaDef Def(string id)
        {
            foreach (var d in Defs) if (d.ID == id) return d;
            return null;
        }
        public static string NameOf(string id) => id == "classroom" ? ConnectedLab.Active ? "სკოლის ლაბორატორია" : "ქიმიის კლასი" : id == "personal" ? "პირადი ლაბორატორია" : Def(id)?.Name ?? id;
        /// <summary>The redesign's one-line door purposes (02 beat 11).</summary>
        private static readonly Dictionary<string, string> Signs = new Dictionary<string, string>
        {
            { "storage", "ნივთიერებები და ხელსაწყოები" }, { "greenhouse", "მცენარეები და ხსნარები" },
            { "reading", "წიგნები და ახსნები" }, { "exhibition", "შენი ექსპონატები" },
        };
        private static readonly Dictionary<string, (Color32 colour, int icon)> DoorLooks = new Dictionary<string, (Color32, int)>
        {
            { "storage", (new Color32(164, 130, 79, 255), 0) }, { "reading", (new Color32(153, 118, 95, 255), 1) },
            { SchoolHouse.Area, (new Color32(86, 122, 158, 255), 4) }, { "greenhouse", (new Color32(93, 132, 105, 255), 2) }, { "exhibition", (new Color32(153, 98, 109, 255), 3) },
            { SaltRooms.Lessons, (new Color32(86, 122, 158, 255), 4) }, { SaltRooms.Art, (new Color32(142, 104, 162, 255), 5) }, { SaltRooms.Wash, (new Color32(84, 146, 158, 255), 6) },
        };

        private static Sprite DoorIcon(int kind) => DecorArt.Paint("door_symbol:" + kind, 15, 15, p =>
        {
            p.Box(0, 0, 14, 14, RoomArt.Cream, RoomArt.Ink);
            switch (kind)
            {
                case 0:
                    p.Box(3, 4, 11, 10, RoomArt.Brass, RoomArt.Ink);
                    p.Fill(4, 7, 10, 7, RoomArt.Cream);
                    break;
                case 1:
                    p.Box(2, 4, 7, 11, RoomArt.Cream, RoomArt.Ink);
                    p.Box(7, 4, 12, 11, RoomArt.Cream, RoomArt.Ink);
                    p.Fill(4, 7, 5, 7, RoomArt.Steel);
                    p.Fill(9, 7, 10, 7, RoomArt.Steel);
                    break;
                case 2:
                    p.Disc(8, 8, 4, RoomArt.Steel);
                    for (int i = 3; i < 11; i++) p.Dot(i, i, RoomArt.Ink);
                    break;
                case 4: // a flask
                    p.Disc(7, 5, 3.4f, RoomArt.Ink); p.Disc(7, 5, 2.4f, RoomArt.Steel);
                    p.Fill(6, 8, 8, 12, RoomArt.Ink); p.Fill(7, 7, 7, 11, RoomArt.Cream);
                    break;
                case 5: // a palette
                    p.Disc(7, 7, 5, RoomArt.Ink); p.Disc(7, 7, 4, RoomArt.Brass);
                    p.Fill(4, 7, 5, 8, new Color32(214, 84, 100, 255)); p.Fill(7, 9, 8, 10, new Color32(84, 120, 200, 255)); p.Fill(9, 6, 10, 7, new Color32(84, 160, 110, 255)); p.Fill(6, 4, 7, 5, RoomArt.Ink);
                    break;
                case 6: // bubbles
                    foreach (var (x, y, r) in new[] { (6f, 6f, 3.4f), (10f, 10f, 2.4f) }) { p.Disc(x, y, r, RoomArt.Ink); p.Disc(x, y, r - 1, new Color32(176, 222, 236, 255)); p.Dot((int)x - 1, (int)y + 1, Color.white); }
                    break;
                default:
                    p.Box(4, 7, 10, 11, RoomArt.Brass, RoomArt.Ink);
                    p.Fill(6, 4, 8, 7, RoomArt.Brass);
                    p.Fill(4, 3, 10, 4, RoomArt.Brass);
                    break;
            }
        }, LabFixtures.PixelsPerUnit);
        public static string PurposeOf(string id) => Signs.TryGetValue(id, out var line) ? line : Def(id)?.Purpose ?? "";
        public static bool Unlocked(string id) => ConnectedLab.Compact ? Ours(id) : ConnectedLab.Active ? SaltRooms.Of(id) is not SaltRooms.Room room || SaltRooms.Open(GameSaveManager.Instance.Data.saltLab, room) : (Def(id)?.Reputation ?? 0) <= LabProgress.ReputationLevel
            || id == "exhibition" && Opening.Beat >= Opening.Beats.Exhibition;

        public Vector2 World(string area, Vector2 local) =>
            area == "classroom" ? (Vector2)game.classroom.TransformPoint(local) : area == PersonalLab.Area ? game.Personal.RoomOrigin + local : Def(area).Origin + local;

        /// <summary>A new game has the compact lab and a school of three places (Phase 9.5); an older one the workshop and all the rooms, never both.</summary>
        private static bool Ours(string id) => ConnectedLab.Compact ? id is "hallway" or Courtyard or Bedroom.Area or GlassRoom.Area or SchoolHouse.Area : id != GlassRoom.Area && id != SchoolHouse.Area;

        public void Initialize(LabGame lab)
        {
            game = lab;
            var defs = Defs.Where(d => !d.Connected || ConnectedLab.Active).Where(d => Ours(d.ID)).ToArray();
            foreach (var def in defs) roots[def.ID] = BuildRoom(def);
            if (ConnectedLab.Compact)
            {
                foreach (var door in SchoolLayout.HallDoors) Door(roots["hallway"], door.x, door.to, door.to == SchoolHouse.Area ? "ლაბორატორია" : NameOf(door.to)); FrontDoorway(roots["hallway"]);
                Yard(roots[Courtyard]); GlassRoom.Build(game, roots[GlassRoom.Area]); BuildBedroom(roots[Bedroom.Area]);
                foreach (var def in defs) RoomArt.Dress(def.ID, roots[def.ID], BackWall, Prop); ShowCurrentRoom(); return; // SchoolHouse furnishes the school on the first trip out
            }
            BuildHallway(roots["hallway"]);
            BuildStorage(roots["storage"]);
            BuildReading(roots["reading"]);
            BuildGreenhouse(roots["greenhouse"]);
            BuildExhibition(roots["exhibition"]);
            BuildClassroomExtras();
            BuildOutcomes();
            if (ConnectedLab.Active) { BuildCourtyard(roots[Courtyard]); BuildUpstairs(roots[SaltRooms.Upstairs]); if (ConnectedLab.Compact) GlassRoom.Build(game, roots[GlassRoom.Area]); else { gameObject.AddComponent<WorkshopRoom>().Initialize(game, roots[Workshop.Area]); MoleculeRoom.Build(roots[Workshop.Chamber]); } BuildBedroom(roots[Bedroom.Area]); }
            foreach (var def in defs) RoomArt.Dress(def.ID, roots[def.ID], BackWall, Prop);
            ShowCurrentRoom();
        }

        /// <summary>
        /// Only the room the player stands in is active. The other rooms held ~2,000 sprites
        /// (one per floor tile) that Unity still culled and sorted every frame.
        /// </summary>
        private void ShowCurrentRoom()
        {
            foreach (var room in roots) room.Value.gameObject.SetActive(room.Key == Current);
        }

        // ---------------- travel ----------------

        /// <summary>True for a moment after arriving, while doors refuse to travel.</summary>
        public bool Settling => Time.unscaledTime < travelAfter;
        public bool Travel(string to, GameObject door = null)
        {
            if (Time.unscaledTime < travelAfter || LabUI.AnyOpen || !GameSaveManager.Instance.Data.profileCompleted) return false;
            if (!Unlocked(to))
            {
                if (ConnectedLab.Compact) game.HUD.Notify(to == "classroom" ? "სკოლის ლაბორატორია რემონტზეა. შენი კი შენს ოთახთანაა, კიბის ქვემოთ!" : "ეს ოთახი ჯერ დაკეტილია.");
                else if (SaltRooms.Of(to) is SaltRooms.Room room) game.HUD.Notify(!GameSaveManager.Instance.Data.saltLab.LineStarted ? room == SaltRooms.Room.Art ? "ამ კარს თაბაშირის ვარსკვლავი გახსნის. სახელოსნოში ჩამოასხი!" : room == SaltRooms.Room.Wash ? "ამ კარს ლუფა გახსნის. სათბურში მოიყვანე!" : "ამ კარს გაზის ქილა გახსნის. კირიან წყალს დააფარე!"
                    : room == SaltRooms.Room.Art ? "ამ კარს ფერმცვლელი ქაღალდი გახსნის. გააკეთე და გაყიდე!" : room == SaltRooms.Room.Wash ? "ამ კარს საპონი გახსნის. გააკეთე და გაყიდე!" : "ამ კარს ფერადი ცარცი გახსნის. გააკეთე და გაყიდე!");
                else game.HUD.Notify(NameOf(to) + " ჯერ დაკეტილია. საჭიროა რეპუტაციის დონე: " + LabProgress.ReputationTitles[Def(to).Reputation] + ".");
                travelAfter = Time.unscaledTime + 1.5f; return false;
            }
            Move(to);
            if (!ConnectedLab.Active) game.HUD.Notify(NameOf(to) + (to == "classroom" ? "" : " • " + PurposeOf(to)));
            return true;
        }

        /// <summary>Puts the player in a room with no checks (cutscenes); the hallway arrival uses the door of the room left.</summary>
        public void Move(string to)
        {
            if (to == "classroom" && ConnectedLab.Active)
            {
                // In the connected lab this door leads to the school's lab, which is the campaign's personal one.
                LabSchool.Ready(game); Current = to; ShowCurrentRoom(); game.Personal.Move(false); AmbientAudio.Instance?.Door();
                return;
            }
            if (ConnectedLab.Active)
            {
                if (game.Personal.Inside) game.Personal.Move(true);
                if (to != Bedroom.Area && to != Workshop.Area && to != Workshop.Chamber && to != GlassRoom.Area) LabSchool.Arrive(game);
            }
            string from = Current;
            Vector2 arrival;
            bool below = to == Workshop.Area && from == Workshop.Chamber, front = to == "hallway" && from == Courtyard || below; // in through a front doorway
            if (below) arrival = Def(to).Origin + new Vector2(WorkshopRoom.ChamberDoor, Def(to).Front + 1.25f);
            else if (front) arrival = Def(to).Origin + new Vector2(0, SchoolLayout.HallFront + 1.6f);
            else if (to == "classroom") arrival = game.classroom.TransformPoint(ClassroomDoor + new Vector2(0, 1.8f));
            else arrival = Def(to).Origin + new Vector2(SchoolLayout.DoorX(to, from), BackWall - 2.4f); // the door of the room left

            var body = game.player.GetComponent<Rigidbody2D>();
            body.linearVelocity = Vector2.zero;
            body.position = arrival;
            game.player.StopWalk(); // a walk's target lies in the room just left
            game.player.SetMovement(to == "classroom" || front ? Vector2.up : Vector2.down);
            Current = to;
            if (to == "hallway") Missions.Set("hall_visited");
            ShowCurrentRoom();
            Physics2D.SyncTransforms();
            travelAfter = Time.unscaledTime + 1f;
            if (to == "classroom") Camera.main.GetComponent<ClassroomCamera>().SetRoom(Vector2.zero, Vector2.zero, false);
            else Limit(to);
            AmbientAudio.Instance?.Door();
            game.HUD.Refresh();
        }

        /// <summary>Keeps the camera inside a room.</summary>
        public void Limit(string to)
        {
            var def = Def(to);
            // The hallway's door signs hang high: headroom for the goal banner's band keeps them readable below it.
            Camera.main.GetComponent<ClassroomCamera>().SetRoom(def.Origin + new Vector2(-def.HalfWidth - 1, def.Front - 0.3f), def.Origin + new Vector2(def.HalfWidth + 1 + (to == Workshop.Area ? WorkshopRoom.Extra : to == GlassRoom.Area && GlassRoom.Instance != null ? GlassRoom.Extra : 0), BackWall + 4.6f + (to == GlassRoom.Area ? GlassRoom.Above : 0) + (to != "hallway" && to != SaltRooms.Upstairs ? 0 : ConnectedLab.Active ? 0.6f : 2.4f)), true);
        }

        // ---------------- room kit ----------------

        private Transform BuildRoom(AreaDef def)
        {
            var room = new GameObject(def.Name).transform;
            room.position = def.Origin;
            int w = def.HalfWidth;
            RoomArt.Build(def.ID, room, w, BackWall, def.Front);
            Solid(room, new Vector2(0, BackWall + 0.15f), new Vector2(w * 2 + 2, 0.3f));
            Solid(room, new Vector2(0, def.Front), new Vector2(w * 2 + 2, 0.5f));
            Solid(room, new Vector2(-w - 0.25f, 0), new Vector2(0.5f, 14));
            bool grows = def.ID == Workshop.Area || def.ID == GlassRoom.Area; // its right wall has a doorway once the next room is open: WorkshopRoom builds it
            if (!grows) Solid(room, new Vector2(w + 0.25f, 0), new Vector2(0.5f, 14));
            RoomArt.Edge(room, new Vector2(w * 2 + 1, 0.5f), new Vector2(0, def.Front));
            foreach (float x in grows ? new[] { -w - 0.25f } : new[] { -w - 0.25f, w + 0.25f })
                RoomArt.Edge(room, new Vector2(0.5f, BackWall + 4 - def.Front),
                    new Vector2(x, (BackWall + 4 + def.Front) / 2f)); // up to the top of the back wall
            if (def.ID != "hallway" && def.ID != SaltRooms.Upstairs && def.ID != Bedroom.Area) Door(room, 0, SchoolLayout.Corridor(def.ID), def.ID is Workshop.Area or GlassRoom.Area ? "ჩემი ოთახი" : def.ID == Workshop.Chamber ? "სახელოსნო" : "დერეფანი");
            return room;
        }

        internal static void Solid(Transform room, Vector2 point, Vector2 size)
        {
            var go = new GameObject("კედლის საზღვარი", typeof(BoxCollider2D));
            go.transform.SetParent(room, false); go.transform.localPosition = point;
            go.GetComponent<BoxCollider2D>().size = size;
        }

        private void Door(Transform room, float x, string to, string sign)
        {
            bool hasLook = DoorLooks.TryGetValue(to, out var look), up = to == SaltRooms.Upstairs || room.name == Def(Workshop.Area).Name || room.name == Def(GlassRoom.Area).Name, stairs = up || to == GlassRoom.Area || to == Workshop.Area && room.name != Def(Workshop.Chamber).Name || ConnectedLab.Active && Mathf.Approximately(x, SchoolLayout.StairsX);
            var leaf = LaboratoryArt.Draw(room, "კარი", new Vector2(x, BackWall),
                stairs ? RoomArt.Stairs(up) : RoomArt.Door(hasLook ? look.colour : RoomArt.Steel, to == "exhibition"), -288);
            if (hasLook)
                LaboratoryArt.Draw(room, "კარის ნიშანი", new Vector2(x, BackWall + (ConnectedLab.Active ? 0.72f : 0.34f)), DoorIcon(look.icon), -286);
            PersonalLab.DoorSign(room, sign, new Vector2(x, BackWall + 3.3f), -287, room == roots.GetValueOrDefault("hallway") && to == "classroom" ? ConnectedLab.Active ? 2.3f : 2.75f : 2.1f);
            if (Signs.ContainsKey(to) && !ConnectedLab.Active) // the connected lab's doors say it with a colour and a symbol
            {
                var point = new Vector2(x, BackWall + 1.31f);
                var purpose = LaboratoryArt.Draw(room, "კარის დანიშნულება", point, RoomArt.Plate(false), -287);
                purpose.transform.localScale = new Vector3(0.57f, 0.88f, 1);
                var label = PersonalLab.Label(room, Signs[to], point, LabUI.Paper);
                label.sizeDelta = new Vector2(103, 46);
                var type = label.GetComponentInChildren<TMPro.TMP_Text>();
                type.enableAutoSizing = true;
                type.fontSizeMin = 13;
                type.fontSizeMax = 18;
            }
            var go = new GameObject("კარი: " + sign, typeof(BoxCollider2D), typeof(AreaDoor));
            go.transform.SetParent(room, false); go.transform.localPosition = new Vector2(x, BackWall - 0.6f);
            var zone = go.GetComponent<BoxCollider2D>(); zone.isTrigger = true; zone.size = new Vector2(1.6f, 0.9f);
            var door = go.GetComponent<AreaDoor>(); door.To = to; door.Areas = this; door.Leaf = leaf;
            if (!Unlocked(to))
            {
                if (!ConnectedLab.Compact && SaltRooms.Of(to) is SaltRooms.Room opens)
                {
                    // What the door is waiting for.
                    LaboratoryArt.Draw(room, "რა გახსნის", new Vector2(x, BackWall + 2.1f), LabSchool.BubbleSprite, -285).gameObject.AddComponent<UnlockWatcher>().Initialize(to);
                    LaboratoryArt.Draw(room, "რა გახსნის", new Vector2(x, BackWall + 2.1f), GameSaveManager.Instance.Data.saltLab.LineStarted ? ProductBench.Centred(SaltRooms.Key(opens)) : LabUpstairs.Centred(AskBoard.Picture(SaltRooms.Good(opens))), -284).gameObject.AddComponent<UnlockWatcher>().Initialize(to);
                }
                var lockSign = LaboratoryArt.Draw(room, "საკეტი", new Vector2(x + 0.61f, BackWall + 1.8f), PixelArt.Make(9, 11, (px, py) =>
                {
                    if (py < 6) return RoomArt.Brass;
                    return px == 1 || px == 7 || py == 10 ? (Color)RoomArt.Ink : Color.clear;
                }, new Vector2(0.5f, 0.5f), LabFixtures.PixelsPerUnit), -287);
                lockSign.gameObject.AddComponent<UnlockWatcher>().Initialize(to);
            }
        }

        internal static SpriteRenderer Prop(Transform room, string name, Vector2 local, Sprite sprite, Vector2 footprint, int order = 6)
        {
            var art = LaboratoryArt.Draw(room, name, local, sprite, order);
            if (footprint != Vector2.zero)
            {
                var shape = art.gameObject.AddComponent<BoxCollider2D>();
                shape.size = footprint; shape.offset = new Vector2(0, footprint.y * 0.5f);
                DepthOccluders.Add(art.transform.position, footprint.x * 0.5f + 0.35f, footprint.y * 0.6f, footprint.y + 2.6f);
            }
            return art;
        }

        // ---------------- hallway ----------------

        private void BuildHallway(Transform room)
        {
            // One word a sign in the connected lab: the full names shrank too far to read on a phone.
            foreach (var door in SchoolLayout.HallDoors) Door(room, door.x, door.to, !ConnectedLab.Active ? NameOf(door.to) : door.to == "classroom" ? "ლაბორატორია" : door.to == "exhibition" ? "გამოფენა" : door.to == SaltRooms.Upstairs ? "↑ ზემოთ" : NameOf(door.to));
            if (ConnectedLab.Active) FrontDoorway(room);
            // Compact hallway: five doors share the back wall, so the noticeboard hangs small between two of them
            // and the trophy case, benches and plants stand along the front.
            var board = LaboratoryArt.Draw(room, "განცხადებების დაფა", new Vector2(SchoolLayout.HallBoardX, BackWall + 1.6f), RoomArt.Noticeboard, -287);
            board.transform.localScale = Vector3.one * 0.64f;
            WorldInteractable.Create(room, new Vector2(SchoolLayout.HallBoardX, BackWall - 1.2f), new Vector2(1.8f, 1.6f), 2.2f, () => "[E] განცხადებების დაფა", () => game.Journal.Open());
            Prop(room, "ჯილდოების ვიტრინა", new Vector2(2.4f, SchoolLayout.HallFront + 1.0f), RoomArt.DisplayCase(3), new Vector2(1.6f, 0.8f));
            WorldInteractable.Create(room, new Vector2(2.4f, SchoolLayout.HallFront + 0.55f), new Vector2(2.4f, 1.0f), 2.9f, () => "[E] სკოლის ჯილდოები", () => game.Collection.Open(CollectionKind.Award));
            Prop(room, "სკამი", new Vector2(-4.4f, SchoolLayout.HallFront + 0.9f), RoomArt.Bench, new Vector2(1.6f, 0.5f));
            Prop(room, "სკამი", new Vector2(5.2f, SchoolLayout.HallFront + 0.9f), RoomArt.Bench, new Vector2(1.6f, 0.5f));
            Prop(room, "ქოთნის მცენარე", new Vector2(SchoolLayout.HallPlants[1], 4.4f), RoomArt.Plant(0), new Vector2(0.7f, 0.4f));
            if (!ConnectedLab.Active) Prop(room, "ქოთნის მცენარე", new Vector2(SchoolLayout.HallPlants[0], 4.4f), RoomArt.Plant(1), new Vector2(0.7f, 0.4f));
            if (ConnectedLab.Active) Prop(room, "წიგნების თარო", new Vector2(8.9f, 4), RoomArt.Cabinet(1, books: true), new Vector2(1.9f, 0.6f)); // past the stairs
            LaboratoryArt.Draw(room, "ვენტილაცია", new Vector2(SchoolLayout.HallTrophyX, BackWall + 3.4f), RoomArt.Vent, -287);
            LabAtmosphere.Instance?.AddFan(room, new Vector2(SchoolLayout.HallTrophyX, BackWall + 3.4f));
            LabAtmosphere.Instance?.AddDust(room, new Vector2(0, 1), new Vector2(SchoolLayout.HallHalfWidth * 2 - 2, 6));
            Seasonal(room, new Vector2(0, BackWall + 3.5f), SchoolLayout.HallHalfWidth * 2 - 2);
            room.gameObject.AddComponent<TrophyWall>().Initialize(room, new Vector2(SchoolLayout.HallTrophyX, BackWall + 1.0f));
        }

        /// <summary>The way out to the courtyard: an open doorway in the front wall, opposite the lab, with daylight on its step.</summary>
        private void FrontDoorway(Transform room)
        {
            float y = SchoolLayout.HallFront;
            var step = LaboratoryArt.Draw(room, "ეზოს ზღურბლი", new Vector2(0, y + 0.45f), RoomArt.Floor(Courtyard), -294);
            step.drawMode = SpriteDrawMode.Tiled; step.size = new Vector2(3, 1.4f);
            LabAtmosphere.Instance?.AddGlow(room, new Vector2(0, y + 0.7f), new Color(1f, 0.95f, 0.7f), 3.4f, false);
            PersonalLab.DoorSign(room, "↓ ეზო", new Vector2(0, y - 0.02f), 7, 2.4f);
            var go = new GameObject("კარი: ეზო", typeof(BoxCollider2D), typeof(AreaDoor));
            go.transform.SetParent(room, false); go.transform.localPosition = new Vector2(0, y + 0.45f);
            var zone = go.GetComponent<BoxCollider2D>(); zone.isTrigger = true; zone.size = new Vector2(2.4f, 0.6f);
            var door = go.GetComponent<AreaDoor>(); door.To = Courtyard; door.Areas = this;
        }

        /// <summary>The stairs down to the workshop and the way out to school; the rest is in <see cref="Bedroom"/>.</summary>
        private void BuildBedroom(Transform room)
        {
            foreach (var (to, x) in SchoolLayout.Doors(Bedroom.Area)) Door(room, x, to, to == Workshop.Area ? "↓ სახელოსნო" : to == GlassRoom.Area ? "↓ ლაბორატორია" : "სკოლა");
            gameObject.AddComponent<Bedroom>().Initialize(game, room);
        }

        /// <summary>The second floor's corridor: a lounge along the front, the exhibition in the middle and the three rooms that products open.</summary>
        private void BuildUpstairs(Transform room)
        {
            foreach (var (to, x) in SchoolLayout.Doors(SaltRooms.Upstairs)) Door(room, x, to, to == "hallway" ? "↓ ქვემოთ" : to == "exhibition" ? "გამოფენა" : to == SaltRooms.Lessons ? "კლასი" : to == SaltRooms.Art ? "ხატვა" : NameOf(to));
            Prop(room, "სკამი", new Vector2(-4.4f, SchoolLayout.HallFront + 0.9f), RoomArt.Bench, new Vector2(1.6f, 0.5f));
            Prop(room, "სკამი", new Vector2(4.4f, SchoolLayout.HallFront + 0.9f), RoomArt.Bench, new Vector2(1.6f, 0.5f));
            Prop(room, "სავარძელი", new Vector2(0, SchoolLayout.HallFront + 0.7f), RoomArt.Sofa, new Vector2(2.2f, 0.6f));
        }

        /// <summary>The yard behind the school. Its middle is left open for the garden (HANDOFF, Rework 4).</summary>
        private void BuildCourtyard(Transform room)
        {
            Door(room, SchoolLayout.YardGreenhouseDoor, "greenhouse", NameOf("greenhouse"));
            for (int i = 1; i < 7; i++) LaboratoryArt.Draw(room, "ბილიკის ქვა", new Vector2(i, BackWall - 2.6f + (i % 2) * 0.2f), RoomArt.PathStone(i % 3), -294);
            Yard(room);
        }
        private void Yard(Transform room)
        {
            for (int i = 0; i < 3; i++) LaboratoryArt.Draw(room, "ბილიკის ქვა", new Vector2(Mathf.Sin(i * 0.9f) * 0.3f, BackWall - 1.4f - i * 0.75f), RoomArt.PathStone(i % 3), -294);
            Prop(room, "სკამი", new Vector2(-6.4f, 3.4f), RoomArt.Bench, new Vector2(1.6f, 0.5f));
            foreach (var (x, y) in new[] { (-8.2f, 4.3f), (-3.2f, 4.5f), (-8.2f, -4.9f), (8.2f, -4.9f) })
                Prop(room, "ბუჩქი", new Vector2(x, y), RoomArt.Plant(x > 0 ? 1 : 0), new Vector2(0.7f, 0.4f));
        }

        // ---------------- storage room ----------------

        private void BuildStorage(Transform room)
        {
            // Ketevan's counter with a bell is the room's focal point (07 §4); she stands behind it at (-3, 1).
            Prop(room, "ქეთევანის დახლი", new Vector2(-3, -0.2f), RoomArt.Counter(84), new Vector2(3.4f, 0.6f));
            LaboratoryArt.Draw(room, "ზარი", new Vector2(-1.9f, 1.18f), DecorArt.Paint("academy:counter-bell", 9, 8, p =>
            {
                p.Fill(0, 0, 8, 1, RoomArt.Ink);
                p.Disc(4, 3, 3, RoomArt.Brass);
                p.Fill(3, 6, 5, 7, RoomArt.Ink);
                p.Dot(3, 4, RoomArt.Cream);
            }, LabFixtures.PixelsPerUnit), 8);
            LabAtmosphere.Instance?.AddGlow(room, new Vector2(-3, 2.4f), new Color(1f, 0.85f, 0.55f), 3.2f, false);
            WorldInteractable.Create(room, new Vector2(-3, -1.3f), new Vector2(3.6f, 1.4f), 2.6f,
                () => LabProgress.Data.storagePickupDay == LabProgress.Today ? "[E] მასალების ყიდვა" : "[E] დღის მასალების აღება",
                () => game.Collection.OpenStorage(), null, Glow.Reward);
            for (int i = 0; i < 3; i++) Prop(room, "თარო", new Vector2(-6.4f + i * 2.1f, BackWall - 1.4f), RoomArt.Cabinet(i), new Vector2(1.8f, 0.6f));
            Prop(room, "ყუთები", new Vector2(5.5f, 2.5f), RoomArt.Crates(1), new Vector2(2.2f, 0.8f));
            Prop(room, "ყუთები", new Vector2(-6f, -3f), RoomArt.Crates(), new Vector2(2.2f, 0.8f));
            LabAtmosphere.Instance?.AddSafetyLight(room, new Vector2(4, BackWall + 3.6f));
            LabAtmosphere.Instance?.AddFan(room, new Vector2(2.6f, BackWall + 3f));
            LaboratoryArt.Draw(room, "ვენტილაცია", new Vector2(2.6f, BackWall + 3f), RoomArt.Vent, -287);
            WorldInteractable.Create(room, new Vector2(-4, BackWall - 2.6f), new Vector2(6, 1.4f), 2.6f,
                () => LabProgress.Data.storagePickupDay == LabProgress.Today ? "[E] მასალების ყიდვა" : "[E] დღის მასალების აღება",
                () => game.Collection.OpenStorage());
            WorldInteractable.Create(room, new Vector2(5.5f, 1.3f), new Vector2(2.6f, 1.4f), 2.6f, () => "[E] ყუთების დათვალიერება", () =>
            {
                string key = "crates:" + LabProgress.Today;
                if (LabProgress.Data.claimedEvents.Contains(key)) { game.HUD.Notify("ყუთებში დღეს მეტი აღარაფერია. ხვალ ახალი მიწოდებაა."); return; }
                LabProgress.Data.claimedEvents.Add(key);
                var random = new System.Random(key.GetHashCode());
                if (random.NextDouble() < 0.35)
                {
                    var minerals = LabProgress.Items(CollectionKind.Mineral).Where(m => !LabProgress.Owns(m.ID)).ToList();
                    if (minerals.Count > 0) { LabProgress.Collect(minerals[random.Next(minerals.Count)].ID); GameSaveManager.Instance.Commit(); return; }
                }
                LabProgress.Give("wire", 1);
                GameSaveManager.Instance.Commit();
                game.HUD.Notify("ყუთში სადენის ხვია იპოვე. +1 სადენი");
            });
        }

        // ---------------- reading corner ----------------

        private void BuildReading(Transform room)
        {
            for (int i = 0; i < 3; i++) Prop(room, "წიგნების თარო", new Vector2(-6.3f + i * 2.05f, BackWall - 1.5f), RoomArt.Cabinet(i, books: true), new Vector2(1.9f, 0.6f));
            Prop(room, "სავარძელი", new Vector2(4.5f, 1), RoomArt.Sofa, new Vector2(2.2f, 0.6f));
            var mat = Prop(room, "ხალიჩა", new Vector2(4.5f, -1.4f), RoomArt.Runner, Vector2.zero, -295);
            mat.drawMode = SpriteDrawMode.Tiled;
            mat.size = new Vector2(2.9f, 1.25f);
            mat.color = new Color32(121, 150, 137, 255);
            Prop(room, "ლამპა", new Vector2(6.8f, 1.3f), RoomArt.Lamp, new Vector2(0.5f, 0.3f));
            LabAtmosphere.Instance?.AddGlow(room, new Vector2(6.8f, 3.1f), new Color(1f, 0.8f, 0.45f), 2.6f, true);
            LabAtmosphere.Instance?.AddWindow(room, new Vector2(5, BackWall + 2.2f), new Vector2(1.6f, 1.4f));
            LabAtmosphere.Instance?.AddDust(room, new Vector2(4, 1), new Vector2(8, 6));
            WorldInteractable.Create(room, new Vector2(-4.3f, BackWall - 2.6f), new Vector2(6, 1.4f), 2.6f,
                () => LabProgress.Data.readingDay == LabProgress.Today ? "[E] ფაქტების კოლექცია" : "[E] წიგნის წაკითხვა", ReadBook);
        }

        private void ReadBook()
        {
            var data = LabProgress.Data;
            if (data.readingDay == LabProgress.Today) { game.Collection.Open(CollectionKind.Fact); return; }
            data.readingDay = LabProgress.Today;
            var unread = LabProgress.Items(CollectionKind.Fact).Where(f => !LabProgress.Owns(f.ID)).ToList();
            if (unread.Count == 0) { LabProgress.AddReputation(1); GameSaveManager.Instance.Commit(); game.HUD.Notify("ყველა წიგნი უკვე წაკითხული გაქვს. საყვარელი წიგნი ხელახლა გადაიკითხე. +1 რეპუტაცია"); return; }
            var fact = unread[new System.Random(LabProgress.Today.GetHashCode()).Next(unread.Count)];
            LabProgress.Collect(fact.ID);
            LabProgress.CountStat("read");
            GameSaveManager.Instance.Commit();
            game.Collection.ShowFact(fact);
        }

        // ---------------- greenhouse ----------------

        private void BuildGreenhouse(Transform room)
        {
            if (ConnectedLab.Active) Door(room, SchoolLayout.GreenhouseYardDoor, Courtyard, "ეზო");
            foreach (float x in ConnectedLab.Active ? new[] { -6.8f, -3.4f, 6.8f } : new[] { -6.8f, -3.4f, 3.4f, 6.8f })
                LabAtmosphere.Instance?.AddWindow(room, new Vector2(x, BackWall + 2.2f), new Vector2(2.2f, 2.2f));
            for (int i = 0; i < 4; i++)
            {
                var bed = Prop(room, "საწოლი", new Vector2(-6 + i * 4, 0.4f), RoomArt.Planter(i), new Vector2(2.6f, 0.9f));
                bed.gameObject.AddComponent<PlantGrowth>();
            }
            WorldInteractable.Create(room, new Vector2(0, -1.4f), new Vector2(16, 1.6f), 3.2f, () =>
                LabProgress.Data.greenhouseWateredDay != LabProgress.Today ? "[E] მცენარეების მორწყვა"
                : LabProgress.Data.greenhouseHarvestDay != LabProgress.Today ? "[E] მოსავლის აღება" : "მცენარეები ხვალამდე ისვენებს",
                WaterOrHarvest);
            Prop(room, "წვიმის კასრი", new Vector2(7.6f, 3.6f), RoomArt.Barrel, new Vector2(1f, 0.6f));
            WorldInteractable.Create(room, new Vector2(7.6f, 2.5f), new Vector2(1.8f, 1.4f), 2.4f,
                () => SchoolCalendar.Raining ? "[E] წვიმის წყლის აღება" : "კასრი ცარიელია • წვიმას დაელოდე", () =>
                {
                    string key = "rain:" + LabProgress.Today;
                    if (!SchoolCalendar.Raining) { game.HUD.Notify("დღეს არ წვიმს. წვიმის წყალი მხოლოდ წვიმიან დღეს გროვდება."); return; }
                    if (LabProgress.Data.claimedEvents.Contains(key)) { game.HUD.Notify("დღევანდელი წვიმის წყალი უკვე აიღე."); return; }
                    LabProgress.Data.claimedEvents.Add(key);
                    LabProgress.Give("rainwater", 2);
                    GameSaveManager.Instance.Commit();
                    game.HUD.Notify("+2 წვიმის წყალი. ახლა წყლის ხარისხს შეისწავლი!");
                });
            LabAtmosphere.Instance?.AddDust(room, new Vector2(0, 1), new Vector2(16, 7));
            for (int i = 0; i < 7; i++)
                LaboratoryArt.Draw(room, "ბილიკის ქვა", new Vector2(Mathf.Sin(i * 0.9f) * 0.8f, BackWall - 2.3f - i * 1.05f),
                    RoomArt.PathStone(i % 3), -294);
        }

        private void WaterOrHarvest()
        {
            var data = LabProgress.Data;
            string today = LabProgress.Today;
            if (data.greenhouseWateredDay != today)
            {
                data.greenhouseWateredDay = today;
                LabProgress.CountStat("water");
                LabProgress.CountStat("water_days");
                if (LabProgress.Stat("water_days") >= 7) LabProgress.Collect("badge:gardener");
                GameSaveManager.Instance.Commit();
                AmbientAudio.Instance?.Splash();
                game.HUD.Notify("მცენარეები მორწყულია! ახლა მოსავლის აღებაც შეგიძლია.");
                return;
            }
            if (data.greenhouseHarvestDay == today) { game.HUD.Notify("დღევანდელი მოსავალი უკვე აღებულია. ხვალ ისევ მოდი!"); return; }
            data.greenhouseHarvestDay = today;
            int amount = SchoolCalendar.IsWeekend ? 2 : 1;
            foreach (var crop in new[] { "cabbage", "lemon", "flowers", "citrus" }) LabProgress.Give(crop, amount);
            GameSaveManager.Instance.Commit();
            AudioManager.Instance?.Coin();
            game.HUD.Notify("მოსავალი: +" + amount + " კომბოსტო, ლიმონი, ყვავილები და ციტრუსის ქერქი" + (amount > 1 ? " (შაბათ-კვირის ბონუსი!)" : "") + ".");
        }

        // ---------------- exhibition room ----------------

        private void BuildExhibition(Transform room)
        {
            // A stage with a curtain (07 §7); the 6×3 cases are LabStage.BuildCases, dark until earned.
            Prop(room, "სცენა", new Vector2(5.6f, BackWall - 1.6f), RoomArt.Stage, new Vector2(4f, 0.6f));
            var light = LaboratoryArt.Draw(room, "სცენის შუქი", new Vector2(5.6f, 1.2f), RoomArt.Spot, 2);
            light.color = new Color(1f, 0.92f, 0.7f, 0.25f);
            Prop(room, "ბაზრობის სტენდი", new Vector2(-6, BackWall - 1.5f), RoomArt.Counter(72), new Vector2(3f, 0.6f));
            WorldInteractable.Create(room, new Vector2(-6, BackWall - 2.7f), new Vector2(3.6f, 1.4f), 2.8f, () => "[E] სამეცნიერო ბაზრობა", () => game.Journal.OpenFair());
            PersonalLab.DoorSign(room, "სამეცნიერო ბაზრობა", new Vector2(5.6f, BackWall + 2.6f), -287, 3.8f);
            LabAtmosphere.Instance?.AddGlow(room, new Vector2(-7.5f, 2.1f), new Color(0.7f, 0.6f, 1f), 1.6f, false);
            LabAtmosphere.Instance?.AddGlow(room, new Vector2(7.5f, 2.1f), new Color(1f, 0.85f, 0.5f), 1.6f, false);
            Seasonal(room, new Vector2(0, BackWall + 3.5f), 20);
        }

        // ---------------- what solved mysteries changed ----------------

        /// <summary>Each classmate's problem stays visible in the school until it is solved, then shows the result (Investigations Phase 4).</summary>
        private void BuildOutcomes()
        {
            var front = SchoolLayout.HallFront + 0.9f;
            MysteryOutcome.Place(Prop(roots["greenhouse"], "ანას რეჰანი", new Vector2(-5.6f, 3.6f), OutcomeArt.Basil(false), new Vector2(0.8f, 0.4f)),
                "yellow_basil", "ანას რეჰანი", OutcomeArt.Basil(true),
                "რეჰანი ყვითლდება. ანა ფიქრობს, რომ ნიადაგს რაღაც სჭირს.",
                "რეჰანი ისევ მწვანეა: კომპოსტმა ტუტე ნიადაგი განეიტრალა. ინდიკატორით სხვა ხსნარებიც შეამოწმე!");
            MysteryOutcome.Place(Prop(roots["hallway"], "ნიკას ნათურა", new Vector2(-2.8f, front), OutcomeArt.Lamp(false), new Vector2(1f, 0.4f)),
                "nika_battery", "ნიკას ნათურა", OutcomeArt.Lamp(true),
                "ლიმონის ბატარეა ნათურას ვერ ანთებს. ნიკა ამბობს, რომ რაღაც აკლია.",
                "ნათურა ანთია: თუთია + სპილენძი. შენც ააწყვე ბატარეა — კვლევების დაფაზეა.",
                () => game.Research.Open("battery"), OutcomeArt.Halo, 0.9f);
            MysteryOutcome.Place(Prop(roots["hallway"], "მარიამის კოლექცია", new Vector2(3.8f, front), OutcomeArt.Quartz(false), new Vector2(0.7f, 0.4f)),
                "mariam_mineral", "მარიამის კოლექცია", OutcomeArt.Quartz(true),
                "სამი გამჭვირვალე ქვა. მარიამი ჯერ არ იცის, რომელია კვარცი.",
                "კვარცი ვიტრინის თავზეა — შენ სიმაგრით გაარჩიე. სათავსოს ყუთებში ახალი მინერალებიც გვხვდება.", reach: 0.9f);
            MysteryOutcome.Place(LaboratoryArt.Draw(roots["reading"], "ლევანის რუკა", new Vector2(2.2f, BackWall + 1.4f), OutcomeArt.Map(false), -287),
                "levani_expedition", "ლევანის რუკა", OutcomeArt.Map(true),
                "ლევანის რუკაზე მღვიმე ჯერ კითხვის ნიშანია.",
                "მღვიმე ნაპოვნია — კირქვაშია! იგივე შიშინი შერევის მაგიდაზეც ნახე: ცარცი + ძმარი.");
        }

        // ---------------- classroom extras ----------------

        private void BuildClassroomExtras()
        {
            var classroom = game.classroom;
            // Exit to the hallway on the front (bottom) edge of the classroom.
            var threshold = LaboratoryArt.Draw(classroom, "დერეფნის ზღურბლი", ClassroomDoor + new Vector2(0, -0.2f), RoomArt.Trim, 3);
            threshold.transform.localScale = new Vector3(2.5f, 1.8f, 1);
            PersonalLab.Label(classroom, "↓ დერეფანი", ClassroomDoor + new Vector2(0, 1.0f), LabUI.Paper);
            var go = new GameObject("კარი: დერეფანი", typeof(BoxCollider2D), typeof(AreaDoor));
            go.transform.SetParent(classroom, false); go.transform.localPosition = ClassroomDoor + new Vector2(0, -0.2f);
            var zone = go.GetComponent<BoxCollider2D>(); zone.isTrigger = true; zone.size = new Vector2(2.4f, 0.8f);
            var door = go.GetComponent<AreaDoor>(); door.To = "hallway"; door.Areas = this;

            // The old decorative book stack is replaced by a working collection cabinet and the noticeboards are live.
            RemoveDecorTiles(new Rect(32.2f, 8.9f, 1.6f, 1.8f));
            var cabinet = Prop(classroom, "კოლექციის კარადა", SchoolLayout.CollectionCabinet, LabFixtures.Cabinet, new Vector2(1.8f, 0.8f));
            cabinet.gameObject.AddComponent<CollectionShelfView>();
            WorldInteractable.Create(classroom, SchoolLayout.CollectionCabinet + new Vector2(0, -1.1f), new Vector2(2.2f, 1.4f), 3.6f, () => "[E] კოლექციის კარადა", () => game.Collection.Open(CollectionKind.Mineral), null, Glow.Reward);
            LaboratoryArt.Draw(classroom, "განცხადებების დაფა", new Vector2(SchoolLayout.Noticeboard.x, 13.0f), RoomArt.Noticeboard, 3);
            WorldInteractable.Create(classroom, SchoolLayout.Noticeboard, new Vector2(2.0f, 1.4f), 2.4f, () => "[E] განცხადებების დაფა", () => game.Journal.Open(), null, Glow.Optional);
            // The periodic table is a wall chart you walk up to, not a menu tab.
            LaboratoryArt.Draw(classroom, "პერიოდული ცხრილის პლაკატი", new Vector2(SchoolLayout.PeriodicChart.x, 13.2f), DecorArt.PeriodicChart(), 4);
            WorldInteractable.Create(classroom, SchoolLayout.PeriodicChart, new Vector2(2.0f, 1.2f), 3.9f, () => "[E] პერიოდული ცხრილი", () => game.Periodic.Open(), null, Glow.Optional);
            Seasonal(classroom, new Vector2(SchoolLayout.LabDoor.x, 14.95f), SchoolLayout.FloorMaxX - SchoolLayout.FloorMinX);
            // The teacher's corner (desk, plant, mug, papers) and a half-finished experiment bubbling alone (07 §2).
            var desk = Prop(classroom, "მასწავლებლის მაგიდა", SchoolLayout.TeacherCorner, LabFixtures.Bench(LabWorktop.Models), new Vector2(4.8f, 0.6f));
            LaboratoryArt.Draw(desk.transform, "რვეულები", new Vector2(-0.55f, 1.45f), RoomArt.BookStack, 7);
            LaboratoryArt.Draw(desk.transform, "ნიმუში", new Vector2(0.55f, 1.45f),
                LabFixtures.Sample(GlassShape.Round, new Color32(145, 184, 167, 255)), 7);
            Prop(classroom, "მასწავლებლის მცენარე", SchoolLayout.TeacherCorner + new Vector2(-2.5f, 0.1f), RoomArt.Plant(1), new Vector2(0.6f, 0.4f));
            var flask = LaboratoryArt.Draw(classroom, "დაუმთავრებელი ცდა", SchoolLayout.HalfExperiment, LabFixtures.Flask(false, new Color32(111, 191, 153, 255)), 6);
            LaboratoryArt.Draw(classroom, "სადგამი", SchoolLayout.HalfExperiment + new Vector2(0, -0.15f), RoomArt.SideTable, 5);
            LabAtmosphere.Instance?.AddBubbles(classroom, SchoolLayout.HalfExperiment + new Vector2(0, 1.0f), 7);
            var solid = new GameObject("სადგამის საზღვარი", typeof(BoxCollider2D)); solid.transform.SetParent(classroom, false);
            solid.transform.localPosition = SchoolLayout.HalfExperiment + new Vector2(0, 0.1f); solid.GetComponent<BoxCollider2D>().size = new Vector2(0.8f, 0.4f);
        }

        private static void RemoveDecorTiles(Rect localArea)
        {
            foreach (var map in FindObjectsByType<UnityEngine.Tilemaps.Tilemap>())
            {
                if (map.name != "Decor") continue;
                var bounds = map.cellBounds;
                var classroom = LabGame.Instance.classroom;
                foreach (var cell in bounds.allPositionsWithin)
                {
                    if (!map.HasTile(cell)) continue;
                    Vector2 local = classroom.InverseTransformPoint(map.GetCellCenterWorld(cell));
                    if (localArea.Contains(local)) map.SetTile(cell, null);
                }
            }
        }

        private void Seasonal(Transform parent, Vector2 local, float width)
        {
            var season = SchoolCalendar.Season;
            int count = Mathf.RoundToInt(width / 1.2f);
            for (int i = 0; i < count; i++)
            {
                float x = local.x - width / 2 + (i + 0.5f) * width / count;
                LaboratoryArt.Draw(parent, "სეზონური მორთულობა", new Vector2(x, local.y - Mathf.Abs(Mathf.Sin(i * 0.9f)) * 0.15f),
                    DecorArt.SeasonPiece(season, i), parent == game.classroom ? 4 : -286);
            }
        }
    }

    /// <summary>Hides a lock badge once the area opens.</summary>
    public sealed class UnlockWatcher : MonoBehaviour
    {
        private string area;
        public void Initialize(string id) => area = id;
        private void Update() { if (SchoolAreas.Unlocked(area)) gameObject.SetActive(false); }
    }

    /// <summary>Greenhouse beds look lush after watering and sprout fruit once harvest is ready.</summary>
    public sealed class PlantGrowth : MonoBehaviour
    {
        private SpriteRenderer art;
        private void Awake() => art = GetComponent<SpriteRenderer>();
        private void Update()
        {
            var data = GameSaveManager.Instance.Data;
            bool watered = data.greenhouseWateredDay == LabProgress.Today;
            float sway = 1 + Mathf.Sin(Time.time * 1.4f + transform.position.x) * 0.015f;
            transform.localScale = new Vector3(1, sway * (watered ? 1.05f : 0.95f), 1);
            art.color = watered ? Color.white : new Color(0.86f, 0.84f, 0.7f);
        }
    }

    /// <summary>The classroom collection cabinet shows one jar per collected mineral or sample.</summary>
    public sealed class CollectionShelfView : MonoBehaviour
    {
        private int shown = -1;
        private readonly List<GameObject> jars = new List<GameObject>();
        private float next;
        private void Update()
        {
            // The collection changes rarely; scanning the catalogue once a second is enough.
            if (Time.unscaledTime < next) return;
            next = Time.unscaledTime + 1;
            var items = LabProgress.Catalog.Where(c => (c.Kind == CollectionKind.Mineral || c.Kind == CollectionKind.Sample) && LabProgress.Owns(c.ID)).Take(12).ToList();
            if (items.Count == shown) return;
            shown = items.Count;
            foreach (var jar in jars) Destroy(jar);
            jars.Clear();
            for (int i = 0; i < items.Count; i++)
            {
                var piece = LaboratoryArt.Draw(transform, "ნიმუში", new Vector2(-0.65f + (i % 4) * 0.43f, 0.95f + (i / 4) * 0.62f), DecorArt.Jar(), 7);
                piece.color = items[i].Color;
                jars.Add(piece.gameObject);
            }
        }
    }
}

namespace ChemistryGame
{
    /// <summary>The hallway trophy wall (07 §3): six spots that fill with one trophy per exhibition.</summary>
    public sealed class TrophyWall : MonoBehaviour
    {
        private readonly SpriteRenderer[] cups = new SpriteRenderer[6];
        private int shown = -1;
        /// <summary>Trophies standing now, for checks.</summary>
        public int Filled => Mathf.Clamp(shown, 0, cups.Length);

        public void Initialize(Transform room, Vector2 at)
        {
            var board = LaboratoryArt.Draw(room, "ჯილდოების კედელი", at, RoomArt.AwardShelf, -287);
            for (int i = 0; i < cups.Length; i++)
            {
                cups[i] = LaboratoryArt.Draw(board.transform, "თასი", new Vector2(-0.55f + (i % 3) * 0.55f, 0.13f + (i < 3 ? 0.58f : 0)), RoomArt.Medal, -286);
            }
        }

        private void Update()
        {
            int rank = GameSaveManager.Instance.Data.rank;
            if (rank == shown) return;
            shown = rank;
            for (int i = 0; i < cups.Length; i++) cups[i].color = i < rank ? Color.white : new Color(0.3f, 0.25f, 0.2f, 0.35f);
        }
    }
}
