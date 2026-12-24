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
        private const int PipeOrder = -290;

        private sealed class View
        {
            public Table Table;
            public Transform Root;
            public SpriteRenderer Bench, Set, Ready, Inlet, Outlet, Stuck, Valve;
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

        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        private static Workshop Shop => Lab.workshop;

        public void Initialize(LabGame lab, Transform parent)
        {
            game = lab; room = parent; Instance = this;
            pipes = Group("მილები"); previews = Group("მილის გეგმა");
            LaboratoryArt.Draw(room, "გეგმის დაფა", BoardAt + new Vector2(0, 1), BoardSprite, -286);
            WorldInteractable.Create(room, BoardAt + new Vector2(0, -0.9f), new Vector2(2.2f, 1.3f), 2.6f, () => "[E] მოწყობა", WorkshopLayout.Open, null, Glow.Equipment, () => Shop.pipes.Count == 0);
            foreach (float x in new[] { -6.5f, -2.6f, 6.5f })
            {
                LaboratoryArt.Draw(room, "ლამპარი", new Vector2(x, SchoolAreas.BackWall + 2.2f), RoomArt.Sconce, -287);
                LabAtmosphere.Instance?.AddGlow(room, new Vector2(x, SchoolAreas.BackWall + 1.6f), new Color(1f, 0.7f, 0.34f), 5, false);
            }
            LabAtmosphere.Instance?.AddGlow(room, new Vector2(0, 0.5f), new Color(1f, 0.7f, 0.34f), 9, false);
            LaboratoryArt.Draw(room, "კრისტალების თარო", ShelfAt, ShelfSprite, -287);
            for (int i = 0; i < shelf.Length; i++) shelf[i] = LaboratoryArt.Draw(room, "შენახული კრისტალი", ShelfAt + new Vector2(-1.4f + 0.7f * i, 0.2f), null, -286);
            guide = Guide.On((RectTransform)LabUI.Root, new Vector2(0.5f, 1), new Vector2(0, -14)); guide.transform.SetAsFirstSibling(); // windows open over her
            flask = LaboratoryArt.Draw(game.player.transform, "კოლბა ხელში", new Vector2(0.45f, 0.1f), null, 8);
            Show();
        }
        private void OnDestroy() { if (Instance == this) Instance = null; }
        private Transform Group(string name) { var go = new GameObject(name).transform; go.SetParent(room, false); return go; }

        // ------------------------------------------------------------ places

        public static Vector2 Centre(Vector2Int cell) => new Vector2(cell.x - Workshop.Columns / 2f + 0.5f, cell.y - 4.5f);
        /// <summary>The middle of a table's front edge, where its picture stands.</summary>
        public static Vector2 Foot(Table table) => Centre(new Vector2Int(table.x + 1, table.y)) + new Vector2(0, -0.5f);
        public static Vector2 Port(Table table, bool outlet) => Foot(table) + new Vector2(outlet ? 1.5f : -1.5f, 0.5f);
        public Vector2 World(Vector2 local) => (Vector2)room.position + local;
        /// <summary>The nearest corner cell for a table whose front edge has its middle at a point of the world.</summary>
        public Vector2Int Corner(Vector2 world)
        {
            var at = world - (Vector2)room.position;
            return new Vector2Int(Mathf.Clamp(Mathf.RoundToInt(at.x + Workshop.Columns / 2f - 1.5f), 1, Workshop.Columns - Workshop.Wide - 1), Mathf.Clamp(Mathf.RoundToInt(at.y + 5), 1, Workshop.Rows - Workshop.Deep));
        }

        // ------------------------------------------------------------ every frame

        private void Update()
        {
            flask.enabled = Inside && Shop.flask.water > 0;
            guide.Say(Inside && !LabUI.AnyOpen && !ScreenFade.Busy ? Words(Shop.Next) : null);
            if (!Inside) { asked = false; return; }
            if (!Shop.seen) { Shop.seen = true; GameSaveManager.Instance.Commit(); }
            if (Shop.Undecided && !asked && !LabUI.AnyOpen && !ScreenFade.Busy && !game.Areas.Settling) { asked = true; WorkshopChoice.First(Pick); }
            if (shown != Shop.Version) Show();
            for (int i = 0; i < shelf.Length; i++)
            {
                int at = Mathf.Max(0, Shop.kept.Count - shelf.Length) + i; shelf[i].enabled = at < Shop.kept.Count;
                if (shelf[i].enabled) shelf[i].sprite = WorkshopTable.CrystalSprite(WorkshopTable.CrystalSize(Shop.kept[at].grams), Shop.kept[at].cloudy);
            }
            if (flask.enabled) flask.sprite = SaltLineArt.Carried(Steps(Shop.flask.water / Workshop.FlaskCapacity, 8), Shop.flask.sand > 0.01f);
            foreach (var view in views.Values)
            {
                var sprite = Picture(view.Table);
                if (view.Set.sprite != sprite) view.Set.sprite = sprite;
                if (view.Valve != null) { view.Valve.enabled = view.Table.Valved; view.Valve.transform.localRotation = Quaternion.Euler(0, 0, 135 - 270 * view.Table.open); }
                view.Ready.enabled = view.Table.Dry || view.Table.crystal >= 3 || view.Table.kind == Kind.Cooler && view.Table.mix.water > 20;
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
                if (view.Valve != null) view.Valve.sortingOrder = order + 3;
                view.Stuck.enabled = Shop.From(table) is Pipe pipe && pipe.path == null;
                view.Bench.color = view.Set.color = Shop.Fits(table, table.x, table.y) ? Color.white : new Color(1, 0.5f, 0.45f, 0.8f);
            }
            Clear(pipes); lines.Clear();
            for (int i = 0; i < Shop.pipes.Count; i++)
            {
                var pipe = Shop.pipes[i];
                if (pipe.path == null) continue;
                Draw(pipes, pipe.path, PipeOrder + i, Color.white);
                var line = new Line { Pipe = pipe, Points = new Vector2[pipe.path.Count + 2] };
                line.Points[0] = Port(Shop.At(pipe.from), true); line.Points[^1] = Port(Shop.At(pipe.to), false);
                for (int k = 0; k < pipe.path.Count; k++) line.Points[k + 1] = Centre(pipe.path[k]);
                for (float at = 0; at < line.Points.Length - 1; at += 1.5f) { var drop = LaboratoryArt.Draw(pipes, "ნაკადი", Vector2.zero, DropSprite, PipeOrder + Workshop.Stock * 3); drop.enabled = false; line.Drops.Add(drop); }
                lines.Add(line);
            }
        }

        private View Stand(Table table)
        {
            var root = Group(Name(table.kind));
            var view = new View { Table = table, Root = root };
            view.Bench = LaboratoryArt.Draw(root, "მაგიდა", Vector2.zero, LabFixtures.Bench(table.kind == Kind.Source ? LabWorktop.Island : table.kind == Kind.Filter || table.kind == Kind.Heater ? LabWorktop.Storage : LabWorktop.Models, compact: true), 0);
            view.Set = LaboratoryArt.Draw(root, "ჭურჭელი", new Vector2(0, Top), Picture(table), 1);
            view.Ready = LaboratoryArt.Draw(root, "მზადაა", Vector2.zero, SaltBench.BadgeSprite(true), 9);
            if (table.HasInlet) view.Inlet = LaboratoryArt.Draw(root, "შესასვლელი", new Vector2(-1.4f, 0.5f), PortSprite(false), 2);
            if (table.HasOutlet) view.Outlet = LaboratoryArt.Draw(root, "გასასვლელი", new Vector2(1.4f, 0.5f), PortSprite(true), 2);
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
            foreach (var way in ways) Draw(previews, way, PipeOrder + 10, new Color(1, 0.86f, 0.5f, 0.5f));
        }

        private static void Clear(Transform group) { for (int i = group.childCount - 1; i >= 0; i--) Destroy(group.GetChild(i).gameObject); }
        private static void Draw(Transform group, List<Vector2Int> path, int order, Color color)
        {
            for (int i = 0; i < path.Count; i++)
            {
                var (into, outOf) = Workshop.Turn(path, i);
                LaboratoryArt.Draw(group, "მილი", Centre(path[i]), PipeSprite((into + 2) % 4, outOf), order).color = color;
            }
        }

        // ------------------------------------------------------------ pictures

        public static string Name(Kind kind) => kind switch { Kind.Source => "ნიმუშის ავზი", Kind.Filter => "ფილტრი", Kind.Dish => "კრისტალების ჯამი", Kind.Heater => "გამაცხელებელი", Kind.Cooler => "გამაცივებელი", _ => "კრისტალის სახლი" };
        private static int Steps(float k, int steps) => k <= 0.001f ? 0 : Mathf.Clamp(Mathf.CeilToInt(k * steps), 1, steps);
        public static Sprite Picture(Table table) => table.kind switch
        {
            Kind.Source => SourceSprite(Steps(table.mix.water / table.Capacity, 9), table.mix.sand > 0.01f),
            Kind.Filter => SaltLineArt.Stand(true, Steps(table.top.water / 100, 4), Mathf.Min(3, Mathf.CeilToInt(table.sand / 20)), true, Steps(table.mix.water / table.Capacity, 6), table.top.sand > 0.01f, table.mix.sand > 0.01f),
            Kind.Heater => HeaterSprite(Steps(table.mix.water / table.Capacity, 7), Steps(table.mix.Crystals / 40, 4), table.mix.sand > 0.01f, table.heat > 0 && table.mix.water > 0),
            Kind.Cooler => CoolerSprite(Steps(table.mix.water / table.Capacity, 5), table.coil),
            Kind.Seed => SeedSprite(Steps(table.mix.water / table.Capacity, 8), WorkshopTable.CrystalSize(table.crystal), table.mix.sand > 0.01f, table.cloudy),
            _ => SaltLineArt.Dish(true, Steps(table.mix.water / table.Capacity, 9), Steps(table.mix.Crystals / 40, 6), table.mix.sand > 0.01f),
        };

        private static readonly Color32 Ink = RoomArt.Ink, Copper = new Color32(204, 116, 70, 255), PaleCopper = new Color32(246, 178, 122, 255), DarkCopper = new Color32(134, 70, 48, 255),
            Glass = new Color32(196, 228, 224, 255), DeepGlass = new Color32(116, 158, 164, 255), Water = new Color32(120, 190, 214, 255), Murky = new Color32(190, 164, 116, 255);

        /// <summary>A copper-bound glass vessel with its tap to the right.</summary>
        private static Sprite SourceSprite(int level, bool sandy) => DecorArt.Paint($"shop_source_{level}_{sandy}", 36, 34, p =>
        {
            p.Fill(4, 0, 7, 4, Ink); p.Fill(24, 0, 27, 4, Ink);
            p.Box(2, 4, 29, 8, Copper, Ink); p.Fill(3, 7, 28, 7, PaleCopper);
            p.Box(3, 8, 28, 28, Glass, Ink);
            if (level > 0) { p.Fill(4, 9, 27, 9 + level * 2, sandy ? Murky : Water); p.Fill(4, 9 + level * 2, 27, 9 + level * 2, sandy ? new Color32(214, 178, 112, 255) : new Color32(206, 228, 240, 255)); }
            p.Fill(4, 17, 27, 18, DarkCopper); p.Fill(4, 18, 27, 18, Copper); p.Fill(6, 11, 6, 25, Color.white);
            p.Box(2, 28, 29, 31, Copper, Ink); p.Fill(3, 30, 28, 30, PaleCopper); p.Box(12, 31, 19, 33, DarkCopper, Ink);
            p.Fill(29, 9, 35, 12, Ink); p.Fill(29, 10, 34, 11, Copper); p.Fill(32, 5, 35, 9, Ink); p.Fill(33, 6, 34, 9, Copper);
        }, LabFixtures.PixelsPerUnit);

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
