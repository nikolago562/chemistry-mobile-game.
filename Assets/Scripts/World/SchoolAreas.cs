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

        /// <summary>Usable now: its own rule when given (mission props work during the tutorial), otherwise after the tutorial.</summary>
        private bool Usable => Available != null ? Available() : GameSaveManager.Instance.Data.tutorialCompleted;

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
                !item.Usable ? Glow.Hidden : item.PromptText().StartsWith("[E]") ? glow : Glow.Done, objective);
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

    /// <summary>Door trigger between school areas.</summary>
    public sealed class AreaDoor : MonoBehaviour
    {
        public string To;
        public SchoolAreas Areas;
        private void Start()
        {
            var zone = GetComponent<BoxCollider2D>();
            Focus.Attach(gameObject, zone.size, zone.offset, () => Glow.Door).Selectable = false;
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerController>() != null) Areas.Travel(To, gameObject);
        }
    }

    public sealed class AreaDef
    {
        public string ID, Name, Purpose;
        public Vector2 Origin;
        public int HalfWidth;
        /// <summary>The front (bottom) wall's height; the back wall is <see cref="SchoolAreas.BackWall"/>.</summary>
        public float Front = -5.7f;
        public int Reputation;
    }

    /// <summary>
    /// The small school around the classroom: hallway hub, storage room, reading corner,
    /// greenhouse and science-fair exhibition room. Each area has its own reason to visit.
    /// </summary>
    public sealed class SchoolAreas : MonoBehaviour
    {
        public const float BackWall = 5.5f;
        public static readonly AreaDef[] Defs =
        {
            new AreaDef { ID = "hallway", Name = "დერეფანი", Purpose = "განცხადებების დაფა, ჯილდოების ვიტრინა და კლასელები", Origin = new Vector2(200, 0), HalfWidth = SchoolLayout.HallHalfWidth, Front = SchoolLayout.HallFront },
            new AreaDef { ID = "storage", Name = "სათავსო", Purpose = "ყოველდღიური მასალები და ლაბორანტი ქეთევანი", Origin = new Vector2(260, 0), HalfWidth = 8 },
            new AreaDef { ID = "reading", Name = "კითხვის კუთხე", Purpose = "ქიმიური ფაქტები და წყნარი დასვენება", Origin = new Vector2(300, 0), HalfWidth = 8 },
            new AreaDef { ID = "greenhouse", Name = "სათბური", Purpose = "მცენარეების მორწყვა, მოსავალი და წვიმის წყალი", Origin = new Vector2(340, 0), HalfWidth = 9 },
            new AreaDef { ID = "exhibition", Name = "გამოფენის დარბაზი", Purpose = "სამეცნიერო ბაზრობა და მოგზაური მკვლევარი", Origin = new Vector2(390, 0), HalfWidth = 11, Reputation = 1 },
        };
        private static (string to, float x)[] HallwayDoors => SchoolLayout.HallDoors;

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
        public static string NameOf(string id) => id == "classroom" ? "ქიმიის კლასი" : id == "personal" ? "პირადი ლაბორატორია" : Def(id)?.Name ?? id;
        /// <summary>The redesign's one-line door purposes (02 beat 11); the old flow keeps each area's own purpose.</summary>
        private static readonly Dictionary<string, string> Signs = new Dictionary<string, string>
        {
            { "storage", "ნივთიერებები და ხელსაწყოები" }, { "greenhouse", "მცენარეები და ხსნარები" },
            { "reading", "წიგნები და ახსნები" }, { "exhibition", "შენი ექსპონატები" },
        };
        private static readonly Dictionary<string, (Color colour, int icon)> DoorLooks = new Dictionary<string, (Color, int)>
        {
            { "storage", (new Color(0.95f, 0.78f, 0.35f), 0) }, { "reading", (new Color(0.78f, 0.6f, 0.45f), 1) },
            { "greenhouse", (new Color(0.6f, 0.9f, 0.6f), 2) }, { "exhibition", (new Color(1f, 0.85f, 0.4f), 3) },
        };
        /// <summary>Door icons: 0 crate, 1 book, 2 leaf, 3 star (10×10 px).</summary>
        private static Sprite DoorIcon(int kind) => DecorArt.Paint("door_icon" + kind, 10, 10, p =>
        {
            var ink = new Color32(58, 42, 42, 255);
            switch (kind)
            {
                case 0: p.Box(1, 1, 8, 8, new Color32(196, 140, 70, 255), ink); p.Fill(2, 5, 7, 5, ink); p.Fill(4, 2, 5, 7, ink); break;
                case 1: p.Box(0, 1, 4, 8, new Color32(214, 90, 80, 255), ink); p.Box(5, 1, 9, 8, new Color32(240, 230, 200, 255), ink); break;
                case 2: p.Disc(4.5f, 5, 4, new Color32(90, 180, 90, 255)); p.Fill(1, 1, 7, 1, ink); for (int i = 1; i < 8; i++) p.Dot(i, i, ink); break;
                default:
                    var gold = new Color32(255, 214, 90, 255);
                    p.Fill(4, 0, 5, 9, gold); p.Fill(0, 6, 9, 6, gold); p.Fill(1, 5, 8, 5, gold); p.Fill(2, 2, 7, 4, gold); p.Dot(1, 0, gold); p.Dot(8, 0, gold); p.Fill(2, 1, 3, 1, gold); p.Fill(6, 1, 7, 1, gold);
                    break;
            }
        });
        public static string PurposeOf(string id) => Opening.Enabled && Signs.TryGetValue(id, out var line) ? line : Def(id)?.Purpose ?? "";
        public static bool Unlocked(string id) => (Def(id)?.Reputation ?? 0) <= LabProgress.ReputationLevel
            || Opening.Enabled && id == "exhibition" && Opening.Beat >= Opening.Beats.Exhibition;

        public Vector2 World(string area, Vector2 local) =>
            area == "classroom" ? (Vector2)game.classroom.TransformPoint(local) : area == PersonalLab.Area ? game.Personal.RoomOrigin + local : Def(area).Origin + local;

        public void Initialize(LabGame lab)
        {
            game = lab;
            foreach (var def in Defs) roots[def.ID] = BuildRoom(def);
            BuildHallway(roots["hallway"]);
            BuildStorage(roots["storage"]);
            BuildReading(roots["reading"]);
            BuildGreenhouse(roots["greenhouse"]);
            BuildExhibition(roots["exhibition"]);
            BuildClassroomExtras();
            foreach (var def in Defs) RoomArt.Dress(def.ID, roots[def.ID], BackWall, Prop);
            ShowCurrentRoom();
        }

        /// <summary>
        /// Only the room the player stands in is active. The other rooms held ~2,000 sprites
        /// (one per floor tile) that Unity still culled and sorted every frame.
        /// </summary>
        private void ShowCurrentRoom()
        {
            foreach (var room in roots) room.Value.gameObject.SetActive(room.Key == Current || room.Key == peeked);
        }

        private string peeked;
        /// <summary>Wakes the room around <paramref name="at"/> for the teacher's picture-in-picture; null puts it back to sleep.</summary>
        public void Peek(Vector3? at)
        {
            peeked = at == null ? null : Defs.Where(d => Vector2.Distance(d.Origin, at.Value) < 30).OrderBy(d => Vector2.Distance(d.Origin, at.Value)).FirstOrDefault()?.ID;
            ShowCurrentRoom();
        }

        // ---------------- travel ----------------

        public bool Travel(string to, GameObject door = null)
        {
            if (Time.unscaledTime < travelAfter || LabUI.AnyOpen || !GameSaveManager.Instance.Data.profileCompleted) return false;
            if (!GameSaveManager.Instance.Data.tutorialCompleted)
            { game.HUD.Notify("ჯერ მასწავლებელთან პირველი ცდა დაასრულე. შემდეგ სკოლის დათვალიერებაც შეგეძლება!"); travelAfter = Time.unscaledTime + 1.5f; return false; }
            if (!Unlocked(to))
            {
                game.HUD.Notify(NameOf(to) + " ჯერ დაკეტილია. საჭიროა რეპუტაციის დონე: " + LabProgress.ReputationTitles[Def(to).Reputation] + ".");
                travelAfter = Time.unscaledTime + 1.5f; return false;
            }
            Move(to);
            game.HUD.Notify(NameOf(to) + (to == "classroom" ? "" : " • " + PurposeOf(to)));
            return true;
        }

        /// <summary>Puts the player in a room with no checks (cutscenes); the hallway arrival uses the door of the room left.</summary>
        public void Move(string to)
        {
            string from = Current;
            Vector2 arrival;
            if (to == "classroom") arrival = game.classroom.TransformPoint(ClassroomDoor + new Vector2(0, 1.8f));
            else if (to == "hallway")
            {
                float x = HallwayDoors.FirstOrDefault(d => d.to == from).x;
                arrival = Def("hallway").Origin + new Vector2(x, BackWall - 2.4f);
            }
            else arrival = Def(to).Origin + new Vector2(0, BackWall - 2.4f);

            var body = game.player.GetComponent<Rigidbody2D>();
            body.linearVelocity = Vector2.zero;
            body.position = arrival;
            game.player.SetMovement(to == "classroom" ? Vector2.up : Vector2.down);
            Current = to;
            if (to == "hallway") Missions.Set("hall_visited");
            ShowCurrentRoom();
            Physics2D.SyncTransforms();
            travelAfter = Time.unscaledTime + 1f;
            var camera = Camera.main.GetComponent<ClassroomCamera>();
            if (to == "classroom") camera.SetRoom(Vector2.zero, Vector2.zero, false);
            else
            {
                var def = Def(to);
                camera.SetRoom(def.Origin + new Vector2(-def.HalfWidth - 1, def.Front - 0.3f), def.Origin + new Vector2(def.HalfWidth + 1, BackWall + 4.6f), true);
            }
            AmbientAudio.Instance?.Door();
            game.HUD.Refresh();
        }

        // ---------------- room kit ----------------

        private Transform BuildRoom(AreaDef def)
        {
            var room = new GameObject(def.Name).transform;
            room.position = def.Origin;
            int w = def.HalfWidth;
            RoomArt.Build(def.ID, room, w, BackWall, def.Front);
            Solid(room, new Vector2(0, BackWall + 0.15f), new Vector2(w * 2 + 2, 0.3f));
            Solid(room, new Vector2(0, def.Front), new Vector2(w * 2 + 2, 0.5f), true);
            Solid(room, new Vector2(-w - 0.25f, 0), new Vector2(0.5f, 14), true);
            Solid(room, new Vector2(w + 0.25f, 0), new Vector2(0.5f, 14), true);
            if (def.ID != "hallway") Door(room, 0, "hallway", "დერეფანი");
            return room;
        }

        private static void Solid(Transform room, Vector2 point, Vector2 size, bool cap = false)
        {
            var go = new GameObject("კედლის საზღვარი", typeof(BoxCollider2D));
            go.transform.SetParent(room, false); go.transform.localPosition = point;
            go.GetComponent<BoxCollider2D>().size = size;
            if (!cap) return;
            var edge = LaboratoryArt.Draw(go.transform, "კედლის კიდე", Vector2.zero, DecorArt.Square(), -289);
            edge.transform.localScale = new Vector3(size.x * 16, size.y * 16, 1);
            edge.color = new Color32(92, 56, 36, 255);
        }

        private void Door(Transform room, float x, string to, string sign)
        {
            LaboratoryArt.Draw(room, "კარის ჩარჩო", new Vector2(x, BackWall - 0.05f),
                PixelArt.Make(36, 66, (px, py) => new Color32(47, 53, 55, 255), new Vector2(0.5f, 0)), -289);
            var leaf = LaboratoryArt.Draw(room, "კარი", new Vector2(x, BackWall), to == "classroom" ? LaboratoryArt.Door : LaboratoryArt.LabDoor, -288);
            if (Opening.Enabled && room == roots.GetValueOrDefault("hallway") && DoorLooks.TryGetValue(to, out var look))
            {
                // Each hallway door has its own colour and icon (07 §3); the exhibition's is a gold double door.
                leaf.color = look.colour;
                if (to == "exhibition") leaf.transform.localScale = new Vector3(1.2f, 1, 1); // as wide as the wall has room
                var icon = LaboratoryArt.Draw(room, "კარის ნიშანი", new Vector2(x, BackWall + 0.45f), DoorIcon(look.icon), -286);
                icon.transform.localScale = Vector3.one * 1.5f;
            }
            PersonalLab.DoorSign(room, sign, new Vector2(x, BackWall + 3.3f), -287, 2.1f);
            // shortcut: shown from the start of the redesign, not revealed at beat 11; gate it if playtests want the reveal.
            if (Opening.Enabled && Signs.ContainsKey(to))
                PersonalLab.Label(room, Signs[to], new Vector2(x, BackWall + 1.7f), LabUI.Paper).sizeDelta = new Vector2(150, 75); // two short lines on the door
            var go = new GameObject("კარი: " + sign, typeof(BoxCollider2D), typeof(AreaDoor));
            go.transform.SetParent(room, false); go.transform.localPosition = new Vector2(x, BackWall - 0.6f);
            var zone = go.GetComponent<BoxCollider2D>(); zone.isTrigger = true; zone.size = new Vector2(1.6f, 0.9f);
            var door = go.GetComponent<AreaDoor>(); door.To = to; door.Areas = this;
            if (!Unlocked(to))
            {
                var lockSign = LaboratoryArt.Draw(room, "საკეტი", new Vector2(x + 0.55f, BackWall + 1.6f), PixelArt.Make(6, 7, (px, py) =>
                    py < 4 ? new Color32(214, 170, 70, 255) : (px == 0 || px == 5 || py == 6) ? new Color32(150, 150, 160, 255) : Color.clear), -287);
                lockSign.gameObject.AddComponent<UnlockWatcher>().Initialize(to);
            }
        }

        private static SpriteRenderer Prop(Transform room, string name, Vector2 local, Sprite sprite, Vector2 footprint, int order = 6)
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
            foreach (var door in HallwayDoors) Door(room, door.x, door.to, NameOf(door.to));
            // Compact hallway: five doors share the back wall, so the noticeboard hangs small between two of them
            // and the trophy case, benches and plants stand along the front.
            var board = LaboratoryArt.Draw(room, "განცხადებების დაფა", new Vector2(SchoolLayout.HallBoardX, BackWall + 1.6f), DecorArt.Noticeboard(), -287);
            board.transform.localScale = Vector3.one * 0.64f;
            WorldInteractable.Create(room, new Vector2(SchoolLayout.HallBoardX, BackWall - 1.2f), new Vector2(1.8f, 1.6f), 2.2f, () => "[E] განცხადებების დაფა", () => game.Journal.Open());
            Prop(room, "ჯილდოების ვიტრინა", new Vector2(2.4f, SchoolLayout.HallFront + 1.0f), DecorArt.TrophyCase(), new Vector2(1.6f, 0.8f));
            WorldInteractable.Create(room, new Vector2(2.4f, SchoolLayout.HallFront + 0.55f), new Vector2(2.4f, 1.0f), 2.9f, () => "[E] სკოლის ჯილდოები", () => game.Collection.Open(CollectionKind.Award));
            Prop(room, "სკამი", new Vector2(-4.4f, SchoolLayout.HallFront + 0.9f), DecorArt.Bench(), new Vector2(1.6f, 0.5f));
            Prop(room, "სკამი", new Vector2(5.2f, SchoolLayout.HallFront + 0.9f), DecorArt.Bench(), new Vector2(1.6f, 0.5f));
            Prop(room, "ქოთნის მცენარე", new Vector2(SchoolLayout.HallPlants[1], 4.4f), DecorArt.Plant(0), new Vector2(0.7f, 0.4f));
            Prop(room, "ქოთნის მცენარე", new Vector2(SchoolLayout.HallPlants[0], 4.4f), DecorArt.Plant(1), new Vector2(0.7f, 0.4f));
            LaboratoryArt.Draw(room, "ვენტილაცია", new Vector2(SchoolLayout.HallTrophyX, BackWall + 3.4f), DecorArt.VentGrille(), -287);
            LabAtmosphere.Instance?.AddFan(room, new Vector2(SchoolLayout.HallTrophyX, BackWall + 3.4f));
            LabAtmosphere.Instance?.AddSafetyLight(room, new Vector2(-7.5f, BackWall + 4.3f));
            LabAtmosphere.Instance?.AddDust(room, new Vector2(0, 1), new Vector2(SchoolLayout.HallHalfWidth * 2 - 2, 6));
            Seasonal(room, new Vector2(0, BackWall + 3.5f), SchoolLayout.HallHalfWidth * 2 - 2);
            if (Opening.Enabled) room.gameObject.AddComponent<TrophyWall>().Initialize(room, new Vector2(SchoolLayout.HallTrophyX, BackWall + 1.0f));
        }

        // ---------------- storage room ----------------

        private void BuildStorage(Transform room)
        {
            if (Opening.Enabled)
            {
                // Ketevan's counter with a bell is the room's focal point (07 §4); she stands behind it at (-3, 1).
                Prop(room, "ქეთევანის დახლი", new Vector2(-3, -0.2f), DecorArt.Paint("storage_counter", 56, 20, p =>
                {
                    p.Box(0, 0, 55, 15, new Color32(150, 104, 60, 255), new Color32(58, 42, 42, 255));
                    p.Fill(1, 14, 54, 18, new Color32(196, 150, 100, 255)); p.Fill(0, 19, 55, 19, new Color32(58, 42, 42, 255));
                    for (int x = 8; x < 55; x += 12) p.Fill(x, 2, x, 12, new Color32(120, 84, 50, 255));
                }), new Vector2(3.4f, 0.6f));
                LaboratoryArt.Draw(room, "ზარი", new Vector2(-1.9f, 1.0f), DecorArt.Paint("counter_bell", 6, 5, p =>
                {
                    p.Fill(0, 0, 5, 0, new Color32(120, 84, 50, 255)); p.Disc(2.5f, 1.5f, 2.2f, new Color32(239, 194, 102, 255)); p.Dot(2, 4, new Color32(176, 122, 30, 255));
                }), 8);
                LabAtmosphere.Instance?.AddGlow(room, new Vector2(-3, 2.4f), new Color(1f, 0.85f, 0.55f), 3.2f, false);
                WorldInteractable.Create(room, new Vector2(-3, -1.3f), new Vector2(3.6f, 1.4f), 2.6f,
                    () => LabProgress.Data.storagePickupDay == LabProgress.Today ? "[E] მასალების ყიდვა" : "[E] დღის მასალების აღება",
                    () => game.Collection.OpenStorage(), null, Glow.Reward);
            }
            for (int i = 0; i < 3; i++) Prop(room, "თარო", new Vector2(-6 + i * 2.1f, BackWall - 1.4f), DecorArt.Shelf(i), new Vector2(1.8f, 0.6f));
            Prop(room, "ყუთები", new Vector2(5.5f, 2.5f), DecorArt.Crates(), new Vector2(2.2f, 0.8f));
            Prop(room, "ყუთები", new Vector2(-6f, -3f), DecorArt.Crates(), new Vector2(2.2f, 0.8f));
            LabAtmosphere.Instance?.AddSafetyLight(room, new Vector2(4, BackWall + 3.6f));
            LabAtmosphere.Instance?.AddFan(room, new Vector2(-3, BackWall + 3f));
            LaboratoryArt.Draw(room, "ვენტილაცია", new Vector2(-3, BackWall + 3f), DecorArt.VentGrille(), -287);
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
            for (int i = 0; i < 3; i++) Prop(room, "წიგნების თარო", new Vector2(-5 + i * 2.2f, BackWall - 1.5f), DecorArt.Bookshelf(i), new Vector2(1.9f, 0.6f));
            Prop(room, "სავარძელი", new Vector2(4.5f, 1), DecorArt.Sofa(), new Vector2(2.2f, 0.6f));
            Prop(room, "ხალიჩა", new Vector2(4.5f, -1.4f), DecorArt.Rug(), Vector2.zero, -295);
            Prop(room, "ლამპა", new Vector2(6.8f, 1.3f), DecorArt.Lamp(), new Vector2(0.5f, 0.3f));
            LabAtmosphere.Instance?.AddGlow(room, new Vector2(6.8f, 3.1f), new Color(1f, 0.8f, 0.45f), 2.6f, true);
            LabAtmosphere.Instance?.AddWindow(room, new Vector2(5, BackWall + 2.2f), new Vector2(1.6f, 1.4f));
            LabAtmosphere.Instance?.AddDust(room, new Vector2(4, 1), new Vector2(8, 6));
            WorldInteractable.Create(room, new Vector2(-3, BackWall - 2.6f), new Vector2(6.6f, 1.4f), 2.6f,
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
            foreach (float x in new[] { -6.8f, -3.4f, 3.4f, 6.8f })
                LabAtmosphere.Instance?.AddWindow(room, new Vector2(x, BackWall + 2.2f), new Vector2(2.2f, 2.2f));
            string[] crops = { "cabbage", "lemon", "flowers", "citrus" };
            for (int i = 0; i < crops.Length; i++)
            {
                string crop = crops[i];
                var bed = Prop(room, "საწოლი", new Vector2(-6 + i * 4, 0.4f), DecorArt.PlantBed(i), new Vector2(2.6f, 0.9f));
                bed.gameObject.AddComponent<PlantGrowth>();
            }
            WorldInteractable.Create(room, new Vector2(0, -1.4f), new Vector2(16, 1.6f), 3.2f, () =>
                LabProgress.Data.greenhouseWateredDay != LabProgress.Today ? "[E] მცენარეების მორწყვა"
                : LabProgress.Data.greenhouseHarvestDay != LabProgress.Today ? "[E] მოსავლის აღება" : "მცენარეები ხვალამდე ისვენებს",
                WaterOrHarvest);
            Prop(room, "წვიმის კასრი", new Vector2(7.6f, 3.6f), DecorArt.RainBarrel(), new Vector2(1f, 0.6f));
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
            if (Opening.Enabled)
                for (int i = 0; i < 7; i++) // stepping stones from the door down to the bench (07 §6)
                    LaboratoryArt.Draw(room, "ბილიკის ქვა", new Vector2(Mathf.Sin(i * 0.9f) * 0.8f, BackWall - 2.3f - i * 1.05f), DecorArt.Paint("stone", 12, 7, p =>
                    {
                        p.Disc(5.5f, 3, 3.4f, new Color32(150, 150, 140, 255)); p.Disc(5f, 3.6f, 2.4f, new Color32(176, 174, 162, 255));
                    }), -294);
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
            if (Opening.Enabled)
            {
                // A stage with a curtain (07 §7); the 6×3 cases are LabStage.BuildCases, dark until earned.
                Prop(room, "სცენა", new Vector2(5.6f, BackWall - 1.6f), DecorArt.Paint("hall_stage", 64, 44, p =>
                {
                    var red = new Color32(170, 50, 60, 255); var dark = new Color32(120, 30, 44, 255);
                    p.Box(0, 0, 63, 9, new Color32(150, 104, 60, 255), new Color32(58, 42, 42, 255));
                    for (int x = 0; x < 64; x++) for (int y = 10; y < 44; y++) if (x < 14 || x > 49 || y > 38) p.Dot(x, y, (x / 3) % 2 == 0 ? red : dark);
                    p.Fill(0, 39, 63, 40, new Color32(239, 194, 102, 255));
                }), new Vector2(4f, 0.6f));
                var light = LaboratoryArt.Draw(room, "სცენის შუქი", new Vector2(5.6f, 1.2f), RoomArt.Spot, 2);
                light.color = new Color(1f, 0.92f, 0.7f, 0.25f);
            }
            else
                for (int i = 0; i < 4; i++)
                    Prop(room, "საგამოფენო სტენდი", new Vector2(-7.5f + i * 5, 0.6f), RoomArt.DisplayCase(i), new Vector2(1.4f, 0.6f));
            Prop(room, "ბაზრობის სტენდი", new Vector2(-6, BackWall - 1.5f), DecorArt.FairBooth(), new Vector2(3f, 0.6f));
            WorldInteractable.Create(room, new Vector2(-6, BackWall - 2.7f), new Vector2(3.6f, 1.4f), 2.8f, () => "[E] სამეცნიერო ბაზრობა", () => game.Journal.OpenFair());
            LaboratoryArt.Draw(room, "ბანერი", new Vector2(4, BackWall + 2.6f), DecorArt.Banner(), -287);
            LabAtmosphere.Instance?.AddGlow(room, new Vector2(-7.5f, 2.1f), new Color(0.7f, 0.6f, 1f), 1.6f, false);
            LabAtmosphere.Instance?.AddGlow(room, new Vector2(7.5f, 2.1f), new Color(1f, 0.85f, 0.5f), 1.6f, false);
            Seasonal(room, new Vector2(0, BackWall + 3.5f), 20);
        }

        // ---------------- classroom extras ----------------

        private void BuildClassroomExtras()
        {
            var classroom = game.classroom;
            // Exit to the hallway on the front (bottom) edge of the classroom.
            LaboratoryArt.Draw(classroom, "დერეფნის ფეხსაწმენდი", ClassroomDoor + new Vector2(0, -0.2f), PixelArt.Make(40, 8,
                (x, y) => x < 2 || x > 37 || y == 0 || y == 7 ? new Color32(105, 81, 53, 255) : (x / 4 + y / 2) % 2 == 0 ? new Color32(182, 155, 105, 255) : new Color32(160, 132, 88, 255)), 3);
            PersonalLab.Label(classroom, "↓ დერეფანი", ClassroomDoor + new Vector2(0, 1.0f), LabUI.Paper);
            var go = new GameObject("კარი: დერეფანი", typeof(BoxCollider2D), typeof(AreaDoor));
            go.transform.SetParent(classroom, false); go.transform.localPosition = ClassroomDoor + new Vector2(0, -0.2f);
            var zone = go.GetComponent<BoxCollider2D>(); zone.isTrigger = true; zone.size = new Vector2(2.4f, 0.8f);
            var door = go.GetComponent<AreaDoor>(); door.To = "hallway"; door.Areas = this;

            // The old decorative book stack is replaced by a working collection cabinet and the noticeboards are live.
            RemoveDecorTiles(new Rect(32.2f, 8.9f, 1.6f, 1.8f));
            var cabinet = Prop(classroom, "კოლექციის კარადა", SchoolLayout.CollectionCabinet, DecorArt.CollectionCabinet(), new Vector2(1.8f, 0.8f));
            cabinet.gameObject.AddComponent<CollectionShelfView>();
            WorldInteractable.Create(classroom, SchoolLayout.CollectionCabinet + new Vector2(0, -1.1f), new Vector2(2.2f, 1.4f), 3.6f, () => "[E] კოლექციის კარადა", () => game.Collection.Open(CollectionKind.Mineral), null, Glow.Reward);
            LaboratoryArt.Draw(classroom, "განცხადებების დაფა", new Vector2(SchoolLayout.Noticeboard.x, 13.0f), DecorArt.Noticeboard(), 3);
            WorldInteractable.Create(classroom, SchoolLayout.Noticeboard, new Vector2(2.0f, 1.4f), 2.4f, () => "[E] განცხადებების დაფა", () => game.Journal.Open(), null, Glow.Optional);
            // The periodic table is a wall chart you walk up to, not a menu tab.
            LaboratoryArt.Draw(classroom, "პერიოდული ცხრილის პლაკატი", new Vector2(SchoolLayout.PeriodicChart.x, 13.2f), DecorArt.PeriodicChart(), 4);
            WorldInteractable.Create(classroom, SchoolLayout.PeriodicChart, new Vector2(2.0f, 1.2f), 3.9f, () => "[E] პერიოდული ცხრილი", () => game.Periodic.Open(), null, Glow.Optional);
            Seasonal(classroom, new Vector2(SchoolLayout.LabDoor.x, 14.95f), SchoolLayout.FloorMaxX - SchoolLayout.FloorMinX);
            if (!Opening.Enabled) return;
            // The teacher's corner (desk, plant, mug, papers) and a half-finished experiment bubbling alone (07 §2).
            var desk = Prop(classroom, "მასწავლებლის მაგიდა", SchoolLayout.TeacherCorner, AcademyArt.Desk(false), new Vector2(3.6f, 0.6f));
            LaboratoryArt.Draw(desk.transform, "ფინჯანი", new Vector2(0.55f, 1.05f), DecorArt.Paint("mug", 5, 5, p =>
            {
                p.Box(0, 0, 3, 4, new Color32(224, 133, 102, 255), new Color32(58, 42, 42, 255)); p.Dot(4, 2, new Color32(58, 42, 42, 255));
            }), 1);
            LaboratoryArt.Draw(desk.transform, "ქაღალდები", new Vector2(-0.5f, 1.0f), DecorArt.Paint("papers", 9, 6, p =>
            {
                p.Box(0, 0, 7, 4, new Color32(247, 239, 215, 255), new Color32(180, 170, 150, 255)); p.Box(1, 1, 8, 5, new Color32(250, 246, 236, 255), new Color32(180, 170, 150, 255));
            }), 1);
            Prop(classroom, "მასწავლებლის მცენარე", SchoolLayout.TeacherCorner + new Vector2(-2.5f, 0.1f), DecorArt.Plant(1), new Vector2(0.6f, 0.4f));
            var flask = LaboratoryArt.Draw(classroom, "დაუმთავრებელი ცდა", SchoolLayout.HalfExperiment, Glassware.Get(GlassShape.Erlenmeyer, new Color32(150, 220, 130, 255), 0.6f, 24), 6);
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
            var board = LaboratoryArt.Draw(room, "ჯილდოების კედელი", at, DecorArt.Paint("trophy_wall", 30, 22, p =>
            {
                p.Box(0, 0, 29, 21, new Color32(120, 84, 50, 255), new Color32(58, 42, 42, 255));
                p.Fill(1, 10, 28, 11, new Color32(196, 150, 100, 255)); p.Fill(1, 1, 28, 2, new Color32(196, 150, 100, 255));
            }), -287);
            for (int i = 0; i < cups.Length; i++)
            {
                cups[i] = LaboratoryArt.Draw(board.transform, "თასი", new Vector2(-0.55f + (i % 3) * 0.55f, 0.2f + (i < 3 ? 0.7f : 0)), DecorArt.Medal(new Color32(239, 194, 102, 255)), -286);
                cups[i].transform.localScale = Vector3.one * 1.4f;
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
