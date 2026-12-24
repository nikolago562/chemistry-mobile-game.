using System.Collections.Generic;
using UnityEngine;
using Hint = ChemistryGame.Workshop.Hint;
using Kind = ChemistryGame.Workshop.Kind;
using Pipe = ChemistryGame.Workshop.Pipe;
using Table = ChemistryGame.Workshop.Table;

namespace ChemistryGame
{
    /// <summary>The alchemist's workshop as the player sees it: every table where it was put, with what it holds, and the pipes with what runs through them. The rules are in <see cref="Workshop"/>.</summary>
    public sealed class WorkshopRoom : MonoBehaviour
    {
        public static WorkshopRoom Instance { get; private set; }
        public static bool Inside => Instance != null && Instance.game.Areas != null && Instance.game.Areas.Current == Workshop.Area;
        public static readonly Vector2 BoardAt = new Vector2(3, SchoolAreas.BackWall - 0.2f);
        private static readonly Vector2 ShelfAt = new Vector2(-4.6f, SchoolAreas.BackWall + 1.1f);
        private const float Top = 1.12f;
        /// <summary>Pipes one over the other where they cross, then collars and drops above them all.</summary>
        private const int PipeOrder = -284, Layers = 16;

        private sealed class View
        {
            public Table Table;
            public Transform Root;
            public SpriteRenderer Bench, Set, Ready, Inlet, Outlet, Second, Stuck, Valve;
        }
        private sealed class Line { public Pipe Pipe; public Vector2[] Points; public readonly List<SpriteRenderer> Drops = new List<SpriteRenderer>(); }

        private LabGame game;
        private Transform room, pipes, previews;
        private readonly Dictionary<int, View> views = new Dictionary<int, View>();
        private readonly List<Line> lines = new List<Line>();
        private SpriteRenderer flask;
        private readonly SpriteRenderer[] shelf = new SpriteRenderer[5];
        private Guide guide;
        private int shown = -1;
        private bool asked;
        private Transform walls;
        private readonly Transform[] halls = new Transform[Workshop.Rooms];
        private readonly SpriteRenderer[] plaques = new SpriteRenderer[Workshop.Findings];
        private readonly SpriteRenderer[] gasShelf = new SpriteRenderer[Workshop.MostJars];
        private int opened, full;
        /// <summary>The materials room's shelf: loofah, rubber, cast parts.</summary>
        private readonly SpriteRenderer[] stores = new SpriteRenderer[8];
        /// <summary>From one room's middle to the next: the floor and the wall between them.</summary>
        public const float Step = Workshop.Columns + 0.5f, DoorLow = -2.1f, DoorHigh = 0.3f;
        public static float Extra => (Shop.rooms - 1) * Step;
        public static string RoomName(int at) => at switch { 0 => "სახელოსნო", 1 => "ცხელი ოთახი", 2 => "გაზის ოთახი", _ => "მასალების ოთახი" };

        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        private static Workshop Shop => Lab.workshop;

        public void Initialize(LabGame lab, Transform parent)
        {
            game = lab; room = parent; Instance = this;
            pipes = Group("მილები"); previews = Group("მილის გეგმა");
            float front = SchoolAreas.Def(Workshop.Area).Front;
            for (int i = 0; i < halls.Length; i++)
            {
                int at = i; var hall = halls[i] = i == 0 ? room : Group(RoomName(i));
                if (i > 0)
                {
                    hall.localPosition = new Vector2(i * Step, 0);
                    RoomArt.Build(i == 1 ? Workshop.HotFloor : i == 2 ? Workshop.GasFloor : Workshop.MaterialFloor, hall, Workshop.Columns / 2, SchoolAreas.BackWall, front);
                    SchoolAreas.Solid(hall, new Vector2(0, SchoolAreas.BackWall + 0.15f), new Vector2(Workshop.Columns + 2, 0.3f)); SchoolAreas.Solid(hall, new Vector2(0, front), new Vector2(Workshop.Columns + 2, 0.5f));
                    RoomArt.Edge(hall, new Vector2(Workshop.Columns + 1, 0.5f), new Vector2(0, front));
                }
                LaboratoryArt.Draw(hall, "გეგმის დაფა", BoardAt + new Vector2(0, 1), BoardSprite, -286);
                WorldInteractable.Create(hall, BoardAt + new Vector2(0, -0.9f), new Vector2(2.2f, 1.3f), 2.6f, () => "[E] მოწყობა", () => WorkshopLayout.Open(at), null, Glow.Equipment, () => at == 0 && Shop.pipes.Count == 0);
                foreach (float x in new[] { -6.5f, -2.6f, 6.5f })
                {
                    LaboratoryArt.Draw(hall, "ლამპარი", new Vector2(x, SchoolAreas.BackWall + 2.2f), RoomArt.Sconce, -287);
                    LabAtmosphere.Instance?.AddGlow(hall, new Vector2(x, SchoolAreas.BackWall + 1.6f), new Color(1f, 0.7f, 0.34f), 5, false);
                }
                LabAtmosphere.Instance?.AddGlow(hall, new Vector2(0, 0.5f), i == 2 ? new Color(0.62f, 0.72f, 1f) : i == 3 ? new Color(0.78f, 1f, 0.66f) : new Color(1f, i == 1 ? 0.52f : 0.7f, i == 1 ? 0.24f : 0.34f), 9, false);
            }
            LaboratoryArt.Draw(halls[1], "ღუმელი", new Vector2(-1, SchoolAreas.BackWall), StoveSprite, -286); LabAtmosphere.Instance?.AddGlow(halls[1], new Vector2(-1, SchoolAreas.BackWall + 0.8f), new Color(1f, 0.5f, 0.2f), 4, true);
            LaboratoryArt.Draw(halls[2], "ქილების თარო", ShelfAt, ShelfSprite, -287);
            for (int i = 0; i < gasShelf.Length; i++) gasShelf[i] = LaboratoryArt.Draw(halls[2], "გაზის ქილა", ShelfAt + new Vector2(-1.2f + 0.8f * i, 0.34f), WorkshopTable.JarSprite, -286);
            for (int i = 0; i < plaques.Length; i++) plaques[i] = LaboratoryArt.Draw(halls[2], "დაფიქსირებული ცდა", new Vector2(4.9f + 0.85f * i, SchoolAreas.BackWall + 1.1f), null, -286);
            LaboratoryArt.Draw(halls[3], "მასალების თარო", ShelfAt, ShelfSprite, -287);
            for (int i = 0; i < stores.Length; i++) stores[i] = LaboratoryArt.Draw(halls[3], "მასალა", ShelfAt + new Vector2(-1.5f + 0.43f * i, 0.2f), null, -286);
            LaboratoryArt.Draw(room, "კრისტალების თარო", ShelfAt, ShelfSprite, -287);
            for (int i = 0; i < shelf.Length; i++) shelf[i] = LaboratoryArt.Draw(room, "შენახული კრისტალი", ShelfAt + new Vector2(-1.4f + 0.7f * i, 0.2f), null, -286);
            guide = Guide.On((RectTransform)LabUI.Root, new Vector2(0.5f, 1), new Vector2(0, -14)); guide.transform.SetAsFirstSibling(); // windows open over her
            flask = LaboratoryArt.Draw(game.player.transform, "კოლბა ხელში", new Vector2(0.45f, 0.1f), null, 8);
            Walls(); Show();
        }
        private void OnDestroy() { if (Instance == this) Instance = null; }
        private Transform Group(string name) { var go = new GameObject(name).transform; go.SetParent(room, false); return go; }

        // ------------------------------------------------------------ places

        public static Vector2 Centre(Vector2Int cell) => new Vector2(cell.x - Workshop.Columns / 2f + 0.5f + cell.x / Workshop.Columns * (Step - Workshop.Columns), cell.y - 4.5f);
        /// <summary>The middle of a table's front edge, where its picture stands.</summary>
        public static Vector2 Foot(Table table) => Centre(table.Corner + Vector2Int.right) + new Vector2(0, -0.5f);
        public static Vector2 Port(Table table, bool outlet, int side = 0) => Foot(table) + new Vector2(outlet ? 1.5f : -1.5f, 0.5f + side);
        public Vector2 World(Vector2 local) => (Vector2)room.position + local;
        /// <summary>The nearest corner cell for a table whose front edge has its middle at a point of the world.</summary>
        public Vector2Int Corner(Vector2 world, int hall)
        {
            var at = world - (Vector2)halls[hall].position;
            return new Vector2Int(Mathf.Clamp(Mathf.RoundToInt(at.x + Workshop.Columns / 2f - 1.5f), 1, Workshop.Columns - Workshop.Wide - 1), Mathf.Clamp(Mathf.RoundToInt(at.y + 5), 1, Workshop.Rows - Workshop.Deep));
        }

        // ------------------------------------------------------------ every frame

        /// <summary>The room a point of the world is in.</summary>
        private int HallAt(Vector2 world) => Mathf.Clamp(Mathf.FloorToInt((world.x - room.position.x) / Step + 0.5f), 0, Shop.rooms - 1);

        /// <summary>The walls between the rooms: a doorway where the next room is open, a shut door where it is not.</summary>
        private void Walls()
        {
            if (walls != null) Destroy(walls.gameObject);
            walls = Group("კედლები"); opened = Shop.rooms; full = Shop.full; for (int i = 1; i < opened; i++) Shut(i); float front = SchoolAreas.Def(Workshop.Area).Front, top = SchoolAreas.BackWall + 4;
            for (int i = 0; i < halls.Length; i++)
            {
                if (i > 0) halls[i].gameObject.SetActive(i < opened);
                if (i >= opened) continue;
                float x = i * Step + Workshop.Columns / 2f + 0.25f; bool way = i + 1 < opened;
                foreach (var (low, high) in way ? new[] { (front, DoorLow), (DoorHigh, top) } : new[] { (front, top) })
                {
                    RoomArt.Edge(walls, new Vector2(0.5f, high - low), new Vector2(x, (low + high) / 2)); SchoolAreas.Solid(walls, new Vector2(x, (low + high) / 2), new Vector2(0.5f, high - low));
                }
                if (way) { LaboratoryArt.Draw(walls, "ზღურბლი", new Vector2(x, DoorLow), SillSprite, -296); continue; }
                if (i + 1 >= Workshop.Rooms) continue;
                LaboratoryArt.Draw(walls, "დაკეტილი კარი", new Vector2(x, DoorLow), ShutSprite, -285); int next = i + 1;
                WorldInteractable.Create(walls, new Vector2(x - 1, -0.9f), new Vector2(1.6f, 2), 2.2f, () => "[E] " + RoomName(next), () => game.HUD.Notify(next == 1 ? "ამ კარს ორი სხვადასხვა შედეგი გახსნის: მარილი, სუფთა წყალი ან კრისტალი." : next == 2 ? "ამ კარს თაბაშირის სადგამი გახსნის. ჩამოასხი და ნიმუშის ავზზე დადგი." : "ეს კარი მაშინ გაიღება, როცა სათბურში თვითმორწყავი ქოთანი ამუშავდება."), null, Glow.Door);
            }
        }

        /// <summary>The part of a compact room that is not in use yet: dark, behind crates, with its price on the way in.</summary>
        private void Shut(int hall)
        {
            var cells = Shop.Closed(hall); if (cells.width == 0) return;
            float front = SchoolAreas.Def(Workshop.Area).Front;
            Vector2 low = Centre(cells.min + new Vector2Int(hall * Workshop.Columns, 0)) - Vector2.one / 2, high = low + cells.size;
            if (cells.yMin == 0) low.y = front; bool back = cells.yMax == Workshop.Rows; if (back) high.y = SchoolAreas.BackWall;
            SchoolAreas.Solid(walls, (low + high) / 2, high - low);
            var shade = LaboratoryArt.Draw(walls, "დახურული კუთხე", new Vector2(low.x + high.x, low.y + (back ? high.y + 4 : high.y)) / 2, DecorArt.Square(), -283);
            shade.transform.localScale = new Vector3(high.x - low.x, (back ? high.y + 4 : high.y) - low.y, 1) * 16; shade.color = new Color(0.07f, 0.06f, 0.1f, 0.72f);
            bool side = cells.yMin == 0 && back; // shut from the left; the others from the front or from behind
            if (side) for (float y = front + 0.8f; y < high.y - 0.5f; y += 1.7f) Crate(new Vector2(low.x + 1.1f, y));
            else for (float x = low.x + 1.1f; x < high.x - 0.9f; x += 2.25f) Crate(new Vector2(x, back ? low.y + 0.05f : high.y - 1.2f));
            void Crate(Vector2 at) => LaboratoryArt.Draw(walls, "ყუთები", at, RoomArt.Crates((int)(at.x * 3 + at.y) & 1), -50 - Mathf.RoundToInt(at.y * 10));
            Vector2 way = side ? new Vector2(low.x - 0.6f, -1.2f) : new Vector2((low.x + high.x) / 2, back ? low.y - 0.6f : high.y + 0.5f);
            WorldInteractable.Create(walls, way, side ? new Vector2(1.4f, 3) : new Vector2(3, 1.2f), 2.4f, () => "[E] მეტი ადგილი • " + Workshop.SpacePrice(hall), () => Widen(hall), null, Glow.Optional);
        }
        private void Widen(int hall)
        {
            var data = GameSaveManager.Instance.Data; int price = Workshop.SpacePrice(hall);
            if (data.chemCoins < price) { game.HUD.Notify("ამ კუთხის გასათავისუფლებლად " + price + " ქიმქოინი გჭირდება."); return; }
            CompletionCard.Show("გავათავისუფლოთ ეს კუთხე?", RoomName(hall) + " გაიზრდება. აქ მაგიდებიც დაეტევა და მილებიც.", "კი • " + price, () =>
            {
                if (!Shop.Widen(hall, ref data.chemCoins)) return;
                GameSaveManager.Instance.Commit(); AudioManager.Instance?.Milestone(); game.HUD.Refresh();
            }, "ჯერ არა", () => { });
        }

        private void Update()
        {
            flask.enabled = Inside && Shop.flask.water > 0;
            guide.Say(Inside && !LabUI.AnyOpen && !ScreenFade.Busy ? Words(Shop.Next) : null);
            if (!Inside) { asked = false; return; }
            if (!Shop.seen) { Shop.seen = true; GameSaveManager.Instance.Commit(); }
            if (Shop.Undecided && !asked && !LabUI.AnyOpen && !ScreenFade.Busy && !game.Areas.Settling) { asked = true; WorkshopChoice.First(Pick); }
            if (full != Shop.full && opened == Shop.rooms) Walls();
            if (opened != Shop.rooms)
            {
                Walls(); game.Areas.Limit(Workshop.Area); game.HUD.Notify("მარჯვნივ კარი გაიღო: " + RoomName(opened - 1) + "!"); GameSaveManager.Instance.Commit();
                if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Door();
            }
            int here = 1 << HallAt(game.player.transform.position); if ((Shop.been & here) == 0) { Shop.been |= here; GameSaveManager.Instance.Commit(); }
            for (int i = 0; i < gasShelf.Length; i++) gasShelf[i].enabled = i < Shop.jars;
            for (int i = 0; i < stores.Length; i++)
            {
                int l = Shop.loofah, r = l + Shop.rubber, f = r + Shop.fittings; stores[i].enabled = i < f;
                if (i < f) stores[i].sprite = i < r ? WorkshopTable.CropSprite(i < l ? Workshop.Loofah : Workshop.Rubber) : WorkshopTable.PartSmall;
            }
            for (int i = 0; i < plaques.Length; i++) { plaques[i].enabled = Shop.built; if (!Shop.built) continue; bool noted = (Shop.notes & 1 << i) != 0; plaques[i].sprite = WorkshopTable.PlaqueSprite(noted ? i : -1); plaques[i].color = noted ? Color.white : new Color(1, 1, 1, 0.35f); }
            if (shown != Shop.Version) Show();
            for (int i = 0; i < shelf.Length; i++)
            {
                int at = Mathf.Max(0, Shop.kept.Count - shelf.Length) + i; shelf[i].enabled = at < Shop.kept.Count;
                if (shelf[i].enabled) shelf[i].sprite = WorkshopTable.CrystalSprite(WorkshopTable.CrystalSize(Shop.kept[at].grams), Shop.kept[at].cloudy);
            }
            if (flask.enabled) flask.sprite = SaltLineArt.Carried(Steps(Shop.flask.water / Shop.FlaskCapacity, 8), Shop.flask.sand > 0.01f);
            foreach (var view in views.Values)
            {
                var sprite = Picture(view.Table);
                if (view.Set.sprite != sprite) view.Set.sprite = sprite;
                if (view.Valve != null) { view.Valve.enabled = view.Table.Valved; view.Valve.transform.localRotation = Quaternion.Euler(0, 0, 135 - 270 * view.Table.open); }
                view.Ready.enabled = view.Table.Dry || view.Table.crystal >= 3 || view.Table.kind == Kind.Cooler && view.Table.mix.water > 20 || view.Table.cast && view.Table.hard >= 1 || view.Table.gas >= Workshop.JarSize - 0.5f || Shop.planter == Workshop.Asked && (Workshop.Lifts(view.Table, 0) || Workshop.Lifts(view.Table, 1));
                if (view.Ready.enabled) view.Ready.transform.localPosition = new Vector3(0, Top + 1.1f + Bob);
            }
            foreach (var line in lines) Run(line);
        }
        private static void Pick(Kind kind)
        {
            Shop.Choose(kind); GameSaveManager.Instance.Commit();
            if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Clink(0.8f);
        }

        /// <summary>One sentence for the next step of the first setup; silent once a result was taken and a second way tried.</summary>
        private static string Words(Hint next) => next switch
        {
            Hint.Choose => "დაფასთან მიდი: პირველი მაგიდა აირჩიე.",
            Hint.Join => "დაფასთან მიდი და მაგიდები მილებით შეაერთე.",
            Hint.Pour => "ავზში მღვრიე ნიმუში ჩაასხი!",
            Hint.Coil => "გამაცივებელს ცივი კოჭა აკლია.",
            Hint.Heat => "გამაცხელებელში წყალია. ცეცხლი აანთე!",
            Hint.Wait => "უყურე, საით მიდის. მაგიდებთან შეგიძლია ახლოს მიხვიდე.",
            Hint.Take => "მზადაა! ნახე, რა გამოვიდა.",
            Hint.Another => "იმავე წყლიდან სხვა რამეც გამოვა. დაფაზე ახალი მაგიდა დაამატე!",
            Hint.Door => "მარჯვნივ ახალი ოთახი გაიღო. შედი და ნახე!",
            Hint.Cast when Shop.planter == Workshop.Asked => "ზოლი ნაპოვნია! ახლა ცხელ ოთახში სადგამი ჩამოასხი.",
            Hint.Cast => "ცხელ ოთახში თაბაშირი გელოდება. კოლბით წყალი მიუტანე.",
            Hint.Release => "ფორმაში თაბაშირი მყარდება. მერე გახსენი!",
            Hint.Fit => "სადგამი მზადაა. ნიმუშის ავზზე დადგი: მეტი ბოთლი დაეტევა.",
            Hint.React when Shop.planter == Workshop.Works && Shop.fittings > 0 => "ჟონვის ცდას ერთი ქილა გაზი სჭირდება. შეაგროვე!",
            Hint.React => "გაზის ოთახში ცარცი და ძმარია. ერთი ქილა გაზი შეაგროვე!",
            Hint.Test => "გაზის ქილა თაროზეა. სანთელთან სცადე!",
            Hint.Through => "კოლბით ოთახიდან ოთახში იარე. დაფაზე აქ მილსაც გაიყვან!",
            Hint.Valve => "სანამ მიდის, ავზს ონკანი აუწყვე. ნაკადს შენ მართავ!",
            Hint.Build => Shop.holders == 0 ? "ახალი გამოგონება: საცდელი სადგამი! კიდევ ერთი სადგამი ჩამოასხი." : Shop.jars == 0 ? "საცდელ სადგამს გაზის ქილაც სჭირდება. ერთიც შეაგროვე!" : "ყველაფერი გაქვს! დაფაზე საცდელი სადგამი დადგი.",
            Hint.Greenhouse => "სათბურში ნერგები ჭკნება. ზემოთ ადი და ნახე, რა სჭირდებათ!",
            Hint.Strips => "დაფაზე მასალების მაგიდა დაამატე. იქ ზოლებს შეადარებ.",
            Hint.Wick => "მასალების მაგიდაზე იპოვე ზოლი, რომელიც წყალს მიწამდე აიტანს.",
            Hint.Install => "ქოთანი მზადაა! ზემოთ, სათბურში დადგი.",
            Hint.Sow => Shop.sown == 0 ? "ქოთანი მუშაობს! სათბურში აირჩიე, რა დათესო." : "შუასადებს მკვრივი და დრეკადი მასალა სჭირდება. ნახე, რა დაითესება სათბურში!",
            Hint.Harvest => "სათბურში მოსავალი მწიფეა. ადი და აიღე!",
            Hint.Part => "ახალი გამოგონება: გადამრთველი! ცხელ ოთახში მილის ნაწილი ჩამოასხი.",
            Hint.Seal => "გაზის მაგიდაზე ნახე, რომელი შუასადები არ უშვებს ბუშტებს.",
            Hint.Switch => "გადამრთველი აწყობილია! დაფიდან დადგი.",
            Hint.Branch => "გადამრთველს ორი გასასვლელი აქვს. დაფაზე ორივეს მილი შეუერთე!",
            Hint.Compare => "საცდელ სადგამზე ორი სინჯარაა. ერთი გაზი ორივეში სცადე!",
            Hint.Plate => Shop.plates > 0 ? "ცდა ფირფიტაზე აღბეჭდე და კედელზე დაკიდე!" : "ნანახი რომ შეინახო, თაბაშირის ფირფიტები ჩამოასხი.",
            _ => null,
        };

        private static float Bob => Juice.Calm ? 0 : 0.05f * Mathf.Sin(Time.time * 4);

        /// <summary>Arrow-shaped drops travel the pipe while something runs, so the direction does not hang on colour.</summary>
        private static void Run(Line line)
        {
            float length = line.Points.Length - 1, shift = Juice.Calm ? 0.5f : Time.time * 2.2f % 1.5f;
            for (int i = 0; i < line.Drops.Count; i++)
            {
                var drop = line.Drops[i]; float at = shift + i * 1.5f;
                drop.enabled = line.Pipe.flowing && at < length;
                if (!drop.enabled) continue;
                int part = (int)at; Vector2 a = line.Points[part], b = line.Points[part + 1];
                drop.transform.localPosition = Vector2.Lerp(a, b, at - part);
                drop.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg);
                drop.color = line.Pipe.sandy ? new Color32(226, 178, 96, 255) : new Color32(160, 226, 246, 255);
            }
        }

        // ------------------------------------------------------------ the layout

        private void Show()
        {
            shown = Shop.Version;
            var gone = new List<int>();
            foreach (var pair in views) if (Shop.At(pair.Key) != pair.Value.Table) gone.Add(pair.Key);
            foreach (int id in gone) { Destroy(views[id].Root.gameObject); views.Remove(id); }
            foreach (var table in Shop.tables)
            {
                if (!views.TryGetValue(table.id, out var view)) views[table.id] = view = Stand(table);
                Vector2 foot = Foot(table); int order = -50 - Mathf.RoundToInt(foot.y * 10);
                view.Root.localPosition = foot;
                view.Bench.sortingOrder = order; view.Set.sortingOrder = order + 1;
                if (view.Inlet != null) view.Inlet.sortingOrder = order + 2;
                if (view.Outlet != null) view.Outlet.sortingOrder = order + 2;
                if (view.Second != null) view.Second.sortingOrder = order + 2;
                if (view.Valve != null) view.Valve.sortingOrder = order + 3;
                view.Stuck.enabled = Shop.pipes.Exists(p => p.from == table.id && p.path == null);
                view.Bench.color = view.Set.color = Shop.Fits(table, table.x, table.y) ? Color.white : new Color(1, 0.5f, 0.45f, 0.8f);
            }
            Clear(pipes); lines.Clear();
            for (int i = 0; i < Shop.pipes.Count; i++)
            {
                var pipe = Shop.pipes[i];
                if (pipe.path == null) continue;
                Draw(pipes, pipe.path, PipeOrder + Mathf.Min(i, Layers), Color.white);
                var line = new Line { Pipe = pipe, Points = new Vector2[pipe.path.Count + 2] };
                line.Points[0] = Port(Shop.At(pipe.from), true, pipe.side); line.Points[^1] = Port(Shop.At(pipe.to), false);
                for (int k = 0; k < pipe.path.Count; k++) line.Points[k + 1] = Centre(pipe.path[k]);
                for (float at = 0; at < line.Points.Length - 1; at += 1.5f) { var drop = LaboratoryArt.Draw(pipes, "ნაკადი", Vector2.zero, DropSprite, PipeOrder + Layers + 4); drop.enabled = false; line.Drops.Add(drop); }
                lines.Add(line);
            }
        }

        private View Stand(Table table)
        {
            var root = Group(Name(table.kind));
            var view = new View { Table = table, Root = root };
            view.Bench = LaboratoryArt.Draw(root, "მაგიდა", Vector2.zero, LabFixtures.Bench(table.kind == Kind.Source ? LabWorktop.Island : table.kind == Kind.Filter || table.kind == Kind.Heater || table.kind == Kind.Mold ? LabWorktop.Storage : LabWorktop.Models, compact: true), 0);
            view.Set = LaboratoryArt.Draw(root, "ჭურჭელი", new Vector2(0, Top), Picture(table), 1);
            view.Ready = LaboratoryArt.Draw(root, "მზადაა", Vector2.zero, SaltBench.BadgeSprite(true), 9);
            if (table.HasInlet) view.Inlet = LaboratoryArt.Draw(root, "შესასვლელი", new Vector2(-1.4f, 0.5f), PortSprite(false), 2);
            if (table.HasOutlet) view.Outlet = LaboratoryArt.Draw(root, "გასასვლელი", new Vector2(1.4f, 0.5f), PortSprite(true), 2);
            if (table.Exits > 1) view.Second = LaboratoryArt.Draw(root, "მეორე გასასვლელი", new Vector2(1.4f, 1.5f), PortSprite(true), 2);
            if (table.TakesValve) { view.Valve = LaboratoryArt.Draw(root, "ონკანი", new Vector2(1.4f, 0.98f), WorkshopTable.WheelSprite, 3); view.Valve.transform.localScale = Vector3.one * 0.5f; }
            view.Stuck = LaboratoryArt.Draw(root, "გზა არ არის", new Vector2(1.6f, 1.1f), SaltBench.BadgeSprite(false), 9);
            AcademyArt.ContactShadow(root, Vector2.zero, 3.3f, -298);
            var wall = new GameObject("საზღვარი", typeof(BoxCollider2D)); wall.transform.SetParent(root, false);
            var box = wall.GetComponent<BoxCollider2D>(); box.size = new Vector2(3, 1.3f); box.offset = new Vector2(0, 0.73f);
            WorldInteractable.Create(root, new Vector2(0, -0.5f), new Vector2(3, 1.6f), 3.3f, () => "[E] " + Name(table.kind), () => WorkshopTable.Open(table));
            return view;
        }

        /// <summary>After arranging, nobody is left standing inside a table.</summary>
        public void StepOut()
        {
            var body = game.player.GetComponent<Rigidbody2D>();
            foreach (var table in Shop.tables)
            {
                var feet = body.position - World(Foot(table));
                if (Mathf.Abs(feet.x) < 2.1f && feet.y > -0.5f && feet.y < 2) { body.position = World(Foot(table)) + new Vector2(0, -0.6f); return; }
            }
        }

        /// <summary>Faint pipes for what could be connected; an empty list clears them.</summary>
        public void Preview(List<List<Vector2Int>> ways)
        {
            Clear(previews);
            foreach (var way in ways) Draw(previews, way, PipeOrder + Layers + 1, new Color(1, 0.86f, 0.5f, 0.5f));
        }

        private static void Clear(Transform group) { for (int i = group.childCount - 1; i >= 0; i--) Destroy(group.GetChild(i).gameObject); }
        private static void Draw(Transform group, List<Vector2Int> path, int order, Color color)
        {
            for (int i = 0; i < path.Count; i++)
            {
                var (into, outOf) = Workshop.Turn(path, i);
                LaboratoryArt.Draw(group, "მილი", Centre(path[i]), PipeSprite((into + 2) % 4, outOf), order).color = color;
                if (i == 0 || path[i].x / Workshop.Columns == path[i - 1].x / Workshop.Columns) continue;
                var gap = (Centre(path[i]) + Centre(path[i - 1])) / 2; // through the wall, in a copper collar
                LaboratoryArt.Draw(group, "მილი", gap, PipeSprite(2, 0), order).color = color; LaboratoryArt.Draw(group, "კედლის რგოლი", gap, CollarSprite, PipeOrder + Layers + 2).color = color;
            }
        }

        // ------------------------------------------------------------ pictures

        public static string Name(Kind kind) => kind switch { Kind.Source => "ნიმუშის ავზი", Kind.Filter => "ფილტრი", Kind.Dish => "კრისტალების ჯამი", Kind.Heater => "გამაცხელებელი", Kind.Cooler => "გამაცივებელი", Kind.Mold => "ჩამოსასხმელი", Kind.Reactor => "გაზის მაგიდა", Kind.Stand => "საცდელი სადგამი", Kind.Strips => "მასალების მაგიდა", Kind.Switch => "გადამრთველი", _ => "კრისტალის სახლი" };
        private static int Steps(float k, int steps) => k <= 0.001f ? 0 : Mathf.Clamp(Mathf.CeilToInt(k * steps), 1, steps);
        public static Sprite Picture(Table table) => table.kind switch
        {
            Kind.Source => SourceSprite(Steps(table.mix.water / table.Capacity, 9), table.mix.sand > 0.01f, table.holder),
            Kind.Filter => SaltLineArt.Stand(true, Steps(table.top.water / 100, 4), Mathf.Min(3, Mathf.CeilToInt(table.sand / 20)), true, Steps(table.mix.water / table.Capacity, 6), table.top.sand > 0.01f, table.mix.sand > 0.01f),
            Kind.Heater => HeaterSprite(Steps(table.mix.water / table.Capacity, 7), Steps(table.mix.Crystals / 40, 4), table.mix.sand > 0.01f, table.heat > 0 && table.mix.water > 0),
            Kind.Cooler => CoolerSprite(Steps(table.mix.water / table.Capacity, 5), table.coil),
            Kind.Seed => SeedSprite(Steps(table.mix.water / table.Capacity, 8), WorkshopTable.CrystalSize(table.crystal), table.mix.sand > 0.01f, table.cloudy),
            Kind.Mold => MoldSprite(table.powder > 0 ? 2 : table.mix.water > 0 ? 1 : 0, !table.cast ? 0 : table.hard < 1 ? 1 : 2, table.shape),
            Kind.Reactor => ReactorSprite(Steps(table.gas / Workshop.JarSize, 6), table.mix.water >= Workshop.Bath, table.powder > 0, table.acid > 0, table.foam > 0.5f),
            Kind.Strips => WorkshopTable.StripsSprite(table.strips[0], table.strips[1], Steps(Workshop.Height(table, 0) / 16, 24), Steps(Workshop.Height(table, 1) / 16, 24)),
            Kind.Switch => WorkshopTable.SwitchSprite(table.shape),
            Kind.Stand => StandSprite(WorkshopTable.Look(table, 0), WorkshopTable.Look(table, 1), Shop.doses > 0),
            _ => SaltLineArt.Dish(true, Steps(table.mix.water / table.Capacity, 9), Steps(table.mix.Crystals / 40, 6), table.mix.sand > 0.01f),
        };

        private static readonly Color32 Ink = RoomArt.Ink, Copper = new Color32(204, 116, 70, 255), PaleCopper = new Color32(246, 178, 122, 255), DarkCopper = new Color32(134, 70, 48, 255),
            Glass = new Color32(196, 228, 224, 255), DeepGlass = new Color32(116, 158, 164, 255), Water = new Color32(120, 190, 214, 255), Murky = new Color32(190, 164, 116, 255);

        /// <summary>A copper-bound glass vessel with its tap to the right.</summary>
        private static Sprite SourceSprite(int level, bool sandy, bool holder) => DecorArt.Paint($"shop_source_{level}_{sandy}_{holder}", 36, holder ? 50 : 34, p =>
        {
            p.Fill(4, 0, 7, 4, Ink); p.Fill(24, 0, 27, 4, Ink);
            p.Box(2, 4, 29, 8, Copper, Ink); p.Fill(3, 7, 28, 7, PaleCopper);
            p.Box(3, 8, 28, 28, Glass, Ink);
            if (level > 0) { p.Fill(4, 9, 27, 9 + level * 2, sandy ? Murky : Water); p.Fill(4, 9 + level * 2, 27, 9 + level * 2, sandy ? new Color32(214, 178, 112, 255) : new Color32(206, 228, 240, 255)); }
            p.Fill(4, 17, 27, 18, DarkCopper); p.Fill(4, 18, 27, 18, Copper); p.Fill(6, 11, 6, 25, Color.white);
            p.Box(2, 28, 29, 31, Copper, Ink); p.Fill(3, 30, 28, 30, PaleCopper); p.Box(12, 31, 19, 33, DarkCopper, Ink);
            p.Fill(29, 9, 35, 12, Ink); p.Fill(29, 10, 34, 11, Copper); p.Fill(32, 5, 35, 9, Ink); p.Fill(33, 6, 34, 9, Copper);
            if (!holder) return;
            foreach (int x in new[] { 6, 18 }) { p.Box(x, 36, x + 7, 49, Glass, Ink); p.Fill(x + 1, 37, x + 6, 45, Murky); p.Fill(x + 1, 46, x + 1, 48, Color.white); }
            p.Box(2, 31, 29, 38, Plaster, Ink); p.Fill(3, 37, 28, 37, Color.white); // the player's own cast
        }, LabFixtures.PixelsPerUnit);
        private static readonly Color32 Plaster = new Color32(236, 232, 218, 255), Wood = new Color32(150, 104, 60, 255), PaleWood = new Color32(206, 156, 96, 255);

        /// <summary>The bowl with its spoon, and the wooden form beside it.</summary>
        private static Sprite MoldSprite(int bowl, int form, int shape) => DecorArt.Paint($"shop_mold_{bowl}_{form}_{shape}", 54, 28, p =>
        {
            p.Fill(5, 0, 17, 1, Ink); p.Box(1, 2, 21, 13, new Color32(92, 150, 150, 255), Ink); p.Fill(2, 11, 20, 12, bowl == 2 ? Plaster : bowl == 1 ? Water : new Color32(60, 106, 110, 255)); p.Fill(3, 4, 3, 9, new Color32(158, 206, 202, 255));
            for (int i = 0; i < 12; i++) p.Fill(12 + i / 2, 12 + i, 14 + i / 2, 12 + i, i == 11 ? Ink : PaleWood);
            p.Box(25, 0, 53, 16, Wood, Ink); p.Fill(26, 14, 52, 15, PaleWood); p.Box(28, 3, 50, 12, form == 0 ? new Color32(92, 60, 40, 255) : form == 1 ? new Color32(196, 194, 186, 255) : Plaster, Ink);
            if (shape == 0) { p.Box(32, 5, 37, 10, Wood, Ink); p.Box(41, 5, 46, 10, Wood, Ink); } else { p.Fill(37, 4, 41, 11, Copper); p.Fill(34, 7, 44, 8, Copper); }
        }, LabFixtures.PixelsPerUnit);
        /// <summary>A flask under its funnel, and a jar upside down in a bath of water.</summary>
        private static Sprite ReactorSprite(int gas, bool bath, bool chalk, bool acid, bool foam) => DecorArt.Paint($"shop_reactor_{gas}_{bath}_{chalk}_{acid}_{foam}", 54, 42, p =>
        {
            p.Fill(12, 0, 13, 38, Ink); p.Fill(4, 0, 22, 1, Ink);
            p.Disc(12.5f, 8, 8, Ink); p.Disc(12.5f, 8, 6.8f, Glass); p.Box(9, 14, 16, 21, Glass, Ink); if (chalk) p.Fill(9, 3, 16, 5, Color.white); if (acid) p.Fill(8, 5, 17, 7, new Color32(232, 214, 140, 255)); if (foam) p.Fill(8, 8, 17, 19, RoomArt.Cream);
            p.Box(8, 27, 17, 38, Glass, Ink); if (acid) p.Fill(9, 28, 16, 34, new Color32(232, 214, 140, 255)); p.Fill(11, 21, 14, 27, Copper);
            p.Fill(17, 17, 27, 18, Copper); p.Fill(26, 6, 27, 18, Copper);
            p.Box(24, 0, 53, 12, Glass, Ink); if (bath) p.Fill(25, 1, 52, 9, Water); p.Box(33, 3, 46, 30, Glass, Ink); if (bath) p.Fill(34, 4, 45, 28 - gas * 4, Water); p.Fill(35, 12, 35, 27, Color.white);
        }, LabFixtures.PixelsPerUnit);
        /// <summary>Two tubes in the player's own plaster holder, and the jar of gas beside them.</summary>
        private static Sprite StandSprite(Color32 left, Color32 right, bool gas) => DecorArt.Paint($"shop_stand_{left}_{right}_{gas}", 50, 34, p =>
        {
            foreach (var (x, colour) in new[] { (6, left), (20, right) }) { p.Box(x, 4, x + 8, 33, Glass, Ink); if (colour.a > 0) p.Fill(x + 1, 5, x + 7, 24, colour); p.Fill(x + 2, 8, x + 2, 30, Color.white); }
            p.Box(1, 0, 33, 11, Plaster, Ink); p.Fill(2, 9, 32, 10, Color.white);
            p.Box(37, 0, 49, 17, gas ? new Color32(206, 226, 222, 255) : DeepGlass, Ink); p.Fill(39, 3, 39, 14, Color.white); p.Box(39, 17, 47, 20, Wood, Ink);
        }, LabFixtures.PixelsPerUnit);
        private static Sprite StoveSprite => DecorArt.Paint("shop_stove", 60, 62, p =>
        {
            Color32 brick = new Color32(170, 92, 66, 255), line = new Color32(120, 62, 48, 255); p.Box(0, 0, 59, 44, brick, Ink); p.Box(18, 44, 41, 61, brick, Ink);
            for (int y = 5; y < 60; y += 6) for (int x = y % 12 < 6 ? 4 : 10; x < 58; x += 12) if (y < 43 || x > 19 && x < 40) p.Fill(x, y, x + 1, y + 4, line);
            for (int y = 5; y < 44; y += 6) p.Fill(1, y, 58, y, line);
            p.Box(14, 0, 45, 25, new Color32(48, 28, 28, 255), Ink); p.Fill(18, 1, 41, 5, new Color32(240, 134, 62, 255)); p.Fill(21, 1, 38, 11, new Color32(240, 134, 62, 255)); p.Fill(24, 1, 35, 9, new Color32(255, 214, 110, 255)); p.Fill(27, 10, 31, 16, new Color32(240, 134, 62, 255)); p.Box(0, 42, 59, 46, Copper, Ink);
        }, LabFixtures.PixelsPerUnit);
        /// <summary>The floor of a doorway, and the same doorway shut.</summary>
        private static Sprite SillSprite => DecorArt.Paint("shop_sill", 16, 58, p => { p.Fill(0, 0, 15, 57, new Color32(84, 58, 44, 255)); for (int y = 4; y < 58; y += 9) p.Fill(0, y, 15, y, new Color32(60, 40, 34, 255)); }, LabFixtures.PixelsPerUnit);
        private static Sprite ShutSprite => DecorArt.Paint("shop_shut", 14, 58, p => { p.Box(0, 0, 13, 57, Wood, Ink); p.Fill(6, 1, 6, 56, DarkCopper); p.Fill(1, 10, 12, 12, Copper); p.Fill(1, 45, 12, 47, Copper); p.Box(3, 25, 10, 33, RoomArt.Brass, Ink); p.Fill(6, 27, 7, 30, Ink); }, LabFixtures.PixelsPerUnit);
        private static Sprite CollarSprite => DecorArt.Paint("shop_collar", 14, 20, p => { p.Box(0, 0, 13, 19, Copper, Ink); p.Fill(1, 16, 12, 18, PaleCopper); p.Fill(1, 1, 12, 2, DarkCopper); }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));

        private static void Fluid(Px p, int x0, int x1, int y, int level, bool sandy)
        {
            if (level <= 0) return;
            p.Fill(x0, y, x1, y + level * 2, sandy ? Murky : Water); p.Fill(x0, y + level * 2, x1, y + level * 2, sandy ? new Color32(214, 178, 112, 255) : new Color32(206, 228, 240, 255));
        }
        /// <summary>A round pot on a tripod over its burner, with a neck for the steam.</summary>
        private static Sprite HeaterSprite(int level, int salt, bool sandy, bool lit) => DecorArt.Paint($"shop_heater_{level}_{salt}_{sandy}_{lit}", 36, 38, p =>
        {
            p.Fill(5, 0, 6, 13, Ink); p.Fill(25, 0, 26, 13, Ink); p.Fill(3, 12, 28, 13, Ink); p.Box(12, 0, 19, 4, Copper, Ink);
            if (lit) { p.Fill(13, 5, 18, 8, new Color32(240, 134, 62, 255)); p.Fill(14, 5, 17, 10, new Color32(255, 214, 110, 255)); p.Fill(15, 5, 16, 7, new Color32(150, 214, 246, 255)); }
            p.Box(4, 14, 27, 31, Glass, Ink); Fluid(p, 5, 26, 15, level, sandy);
            if (salt > 0) { int half = 3 + salt * 2; p.Fill(16 - half, 15, 15 + half, 15 + salt, sandy ? new Color32(222, 190, 136, 255) : (Color32)Color.white); }
            p.Fill(6, 17, 6, 28, Color.white); p.Box(3, 31, 28, 33, Copper, Ink);
            p.Box(13, 33, 18, 37, Copper, Ink); p.Box(18, 34, 35, 37, Copper, Ink); p.Fill(19, 36, 34, 36, PaleCopper);
        }, LabFixtures.PixelsPerUnit);
        /// <summary>The cold jacket above, the receiving glass below.</summary>
        private static Sprite CoolerSprite(int level, bool coil) => DecorArt.Paint($"shop_cooler_{level}_{coil}", 34, 38, p =>
        {
            p.Fill(4, 0, 5, 34, Ink); p.Box(2, 0, 31, 2, Copper, Ink); p.Fill(5, 26, 9, 27, Ink);
            p.Box(9, 3, 26, 15, Glass, Ink); Fluid(p, 10, 25, 4, level, false); p.Fill(11, 6, 11, 13, Color.white);
            p.Box(9, 19, 26, 35, coil ? new Color32(176, 220, 234, 255) : new Color32(92, 124, 128, 255), Ink); p.Box(16, 15, 19, 19, Copper, Ink);
            if (coil) for (int y = 21; y < 34; y += 4) { p.Fill(11, y, 24, y + 1, Copper); p.Fill(11, y + 1, 24, y + 1, PaleCopper); }
        }, LabFixtures.PixelsPerUnit);
        /// <summary>A tall glass with a crystal on a thread.</summary>
        private static Sprite SeedSprite(int level, int size, bool sandy, bool cloudy) => DecorArt.Paint($"shop_seed_{level}_{size}_{sandy}_{cloudy}", 32, 34, p =>
        {
            p.Box(3, 0, 28, 28, Glass, Ink); Fluid(p, 4, 27, 1, level, sandy); p.Fill(5, 4, 5, 25, Color.white);
            p.Box(0, 28, 31, 31, new Color32(160, 110, 66, 255), Ink); p.Fill(15, 12, 15, 28, RoomArt.Cream);
            int half = 2 + size; Color32 face = cloudy ? new Color32(214, 188, 142, 255) : new Color32(226, 242, 250, 255), side = cloudy ? new Color32(172, 142, 98, 255) : new Color32(150, 192, 220, 255);
            p.Box(15 - half, 10 - half, 15 + half, 10 + half, face, Ink); p.Fill(14 + half, 11 - half, 14 + half, 9 + half, side); p.Dot(16 - half, 9 + half, Color.white); p.Dot(17 - half, 9 + half, Color.white);
        }, LabFixtures.PixelsPerUnit);
        private static Sprite ShelfSprite => DecorArt.Paint("shop_shelf", 86, 9, p => { p.Box(0, 4, 85, 8, new Color32(150, 104, 60, 255), Ink); p.Fill(1, 7, 84, 7, new Color32(206, 156, 96, 255)); p.Box(8, 0, 11, 4, Copper, Ink); p.Box(74, 0, 77, 4, Copper, Ink); }, LabFixtures.PixelsPerUnit);

        /// <summary>A copper collar: the way out points, the way in is a socket.</summary>
        internal static Sprite PortSprite(bool outlet) => DecorArt.Paint("shop_port_" + outlet, 15, 15, p =>
        {
            p.Disc(7, 7, 7.4f, Ink); p.Disc(7, 7, 6.2f, outlet ? Copper : new Color32(72, 150, 146, 255));
            if (outlet) for (int i = 0; i < 5; i++) p.Fill(5 + i, 3 + i, 5 + i, 11 - i, new Color32(255, 236, 190, 255));
            else { p.Disc(7, 7, 3.6f, Ink); p.Disc(7, 7, 2.4f, new Color32(24, 48, 52, 255)); }
        }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));

        internal static Sprite DropSprite => DecorArt.Paint("shop_drop", 9, 7, p => { for (int i = 0; i < 4; i++) p.Fill(i, i, 5 + i, i, Color.white); for (int i = 0; i < 3; i++) p.Fill(i, 6 - i, 5 + i, 6 - i, Color.white); }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));

        /// <summary>One cell of a glass pipe in copper joints, open to two sides (0 right, 1 up, 2 left, 3 down).</summary>
        private static Sprite PipeSprite(int a, int b) => DecorArt.Paint($"shop_pipe_{Mathf.Min(a, b)}_{Mathf.Max(a, b)}", 24, 24, p =>
        {
            void Arm(int side, int half, Color32 colour, int near, int far)
            {
                if (side == 0) p.Fill(12 + near, 12 - half, 12 + far, 11 + half, colour);
                else if (side == 1) p.Fill(12 - half, 12 + near, 11 + half, 12 + far, colour);
                else if (side == 2) p.Fill(11 - far, 12 - half, 11 - near, 11 + half, colour);
                else p.Fill(12 - half, 11 - far, 11 + half, 11 - near, colour);
            }
            bool bend = (a + b) % 2 == 1;
            foreach (int side in new[] { a, b }) Arm(side, 6, Ink, 0, 11);
            if (bend) p.Fill(6, 6, 17, 17, Ink);
            foreach (int side in new[] { a, b }) { Arm(side, 5, DeepGlass, 0, 11); Arm(side, 3, new Color32(70, 108, 116, 255), 0, 11); Arm(side, 6, Ink, 8, 11); Arm(side, 5, Copper, 9, 11); }
            if (!bend) return;
            p.Fill(7, 7, 16, 16, Copper); p.Fill(7, 15, 16, 16, PaleCopper); p.Fill(9, 9, 14, 14, DarkCopper);
        }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));

        /// <summary>A plan of the room: two tables and the line between them.</summary>
        private static Sprite BoardSprite => DecorArt.Paint("shop_board", 48, 36, p =>
        {
            p.Box(0, 0, 47, 35, new Color32(150, 104, 60, 255), Ink); p.Box(3, 3, 44, 32, new Color32(38, 74, 112, 255), Ink);
            for (int x = 8; x < 44; x += 5) p.Fill(x, 4, x, 31, new Color32(48, 86, 120, 255));
            for (int y = 8; y < 32; y += 5) p.Fill(4, y, 43, y, new Color32(48, 86, 120, 255));
            p.Box(7, 18, 18, 25, Glass, Ink); p.Box(29, 9, 40, 16, Glass, Ink);
            p.Fill(19, 20, 24, 21, PaleCopper); p.Fill(23, 12, 24, 21, PaleCopper); p.Fill(23, 12, 28, 13, PaleCopper);
        }, LabFixtures.PixelsPerUnit);
    }
}
