using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Kind = ChemistryGame.Workshop.Kind;
using Table = ChemistryGame.Workshop.Table;

namespace ChemistryGame
{
    /// <summary>
    /// Arranging the workshop in the workshop itself: drag a table to move it, tap a port and then another table's port to lay a
    /// pipe, tap a table to put it away. Everything goes on running meanwhile, and the last changes can be taken back.
    /// </summary>
    public sealed class WorkshopLayout : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        /// <summary>Reference pixels the top bar and the tray cover, and how close to a port a touch has to be, in room units.</summary>
        private const float BarHeight = 118, TrayHeight = 128, Reach = 1.05f;
        private static LabGame Game => LabGame.Instance;
        private static WorkshopRoom Room => WorkshopRoom.Instance;
        private static Workshop Shop => GameSaveManager.Instance.Data.saltLab.workshop;
        public static WorkshopLayout Current { get; private set; }

        private LabWindow window;
        private RectTransform tray;
        private TMP_Text words;
        private Transform centre;
        private Button undo;
        private readonly Stack<Workshop.Plan> past = new Stack<Workshop.Plan>();
        private Table picked, port;
        private bool outlet;
        /// <summary>Which way out of a switch is picked.</summary>
        private int exit;
        /// <summary>The room on the plan now.</summary>
        private int floor;
        // The table under the finger: where it stood, and what the plan was before it moved.
        private Table held;
        private Vector2Int was;
        private Vector2 grip;
        private Workshop.Plan before;
        private readonly List<SpriteRenderer> marks = new List<SpriteRenderer>();

        public static void Open(int room)
        {
            if (!WorkshopRoom.Inside) return;
            var window = BenchScene.Screen("მოწყობა", out var bar);
            window.Card.GetComponent<Image>().color = Color.clear;
            var floor = LabUI.Panel(window.Card, "იატაკი", Color.clear);
            floor.sprite = null; floor.raycastTarget = true;
            floor.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            LabUI.Fill(floor.rectTransform); floor.transform.SetAsFirstSibling();
            var layout = floor.gameObject.AddComponent<WorkshopLayout>();
            layout.floor = room; layout.Build(window, bar);
        }

        private void Build(LabWindow owner, RectTransform bar)
        {
            Current = this; window = owner;
            Strip("ზოლი", 1, BarHeight);
            var low = Strip("უჯრა", 0, TrayHeight);
            undo = Key(bar, "უკან დაბრუნება", Undo, 230);
            var column = LabUI.Column(low, "ქვედა ზოლი", 4); LabUI.Fill((RectTransform)column.transform, 10);
            words = LabUI.Text(column.transform, "", UiTokens.Label, UiTokens.Ink); words.alignment = TextAlignmentOptions.Center; LabUI.Size(words.gameObject, 28);
            var row = LabUI.Row(column.transform, "ღილაკები", 12); row.childAlignment = TextAnchor.MiddleCenter; row.childForceExpandWidth = false; LabUI.Size(row.gameObject, UiTokens.Secondary);
            tray = (RectTransform)row.transform;

            centre = new GameObject("მოწყობის ცენტრი").transform;
            var view = Camera.main; var camera = view.GetComponent<ClassroomCamera>();
            var middle = Room.World(new Vector2(floor * WorkshopRoom.Step, 0)); centre.position = middle;
            camera.SetRoom(middle - Vector2.one * 80, middle + Vector2.one * 80, true); // the bars cover the edges, so the room may leave them
            const float floorHeight = 11.4f;
            float half = Mathf.Max(floorHeight / 2 * 720 / (720 - BarHeight - TrayHeight), (Workshop.Columns / 2f + 0.8f) / view.aspect);
            camera.Focus(centre, new Vector2(0, half * (BarHeight - TrayHeight) / 720 - 0.1f), Mathf.Max(648f, 1152f / view.aspect) / (32f * half));
            window.Closed = () =>
            {
                Current = null;
                if (held != null) Drop(false);
                Room.Preview(new List<List<Vector2Int>>()); Marks(false);
                Destroy(centre.gameObject);
                camera.Release(); Room.StepOut(); Physics2D.SyncTransforms(); Game.Areas.Limit(Workshop.Area);
                GameSaveManager.Instance.Commit();
            };
            Render();
        }

        private Transform Strip(string name, float edge, float height)
        {
            var strip = LabUI.Panel(window.Card, name, new Color32(0xE9, 0xDF, 0xC4, 255)); strip.raycastTarget = true;
            strip.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var r = strip.rectTransform; r.anchorMin = new Vector2(0, edge); r.anchorMax = new Vector2(1, edge); r.pivot = new Vector2(0.5f, edge); r.sizeDelta = new Vector2(0, height); r.anchoredPosition = Vector2.zero;
            strip.transform.SetSiblingIndex(1);
            return strip.transform;
        }
        private static Button Key(Transform parent, string label, Action act, float width)
        {
            var button = LabUI.Secondary(parent, label, act, UiTokens.Secondary);
            button.GetComponent<Image>().color = UiTokens.Paper; BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label);
            LabUI.Size(button.gameObject, UiTokens.Secondary, width, 0);
            return button;
        }

        // ------------------------------------------------------------ what can be done now

        private void Render(string say = null)
        {
            undo.interactable = past.Count > 0;
            for (int i = tray.childCount - 1; i >= 0; i--) { tray.GetChild(i).gameObject.SetActive(false); Destroy(tray.GetChild(i).gameObject); }
            var ways = new List<List<Vector2Int>>();
            if (port != null)
            {
                foreach (var other in Shop.tables) foreach (var (side, at) in Ports(other)) if (side != outlet && Way(other, at) is List<Vector2Int> way) ways.Add(way);
                var pipe = outlet ? Shop.From(port, exit) : Shop.To(port);
                if (pipe != null) Key(tray, "მილის მოხსნა", () => { Change(() => { Shop.Disconnect(pipe); return true; }); }, 220);
                Key(tray, "გაუქმება", Clear, 180); Rooms();
                say ??= Beyond() ? "სხვა ოთახამდე მილისთვის ჯერ ერთხელ კოლბით გაიარე." : ways.Count == 0 ? "აქედან გზა არ არის. მაგიდები გადააადგილე." : outlet ? "საით წავიდეს? აირჩიე ლურჯი შესასვლელი." : "საიდან მოვიდეს? აირჩიე სპილენძის გასასვლელი.";
            }
            else if (picked != null)
            {
                var table = picked;
                Key(tray, "საწყობში", () =>
                {
                    if (!table.Empty) Render("ჯერ დაცალე: მაგიდაზე ჯერ კიდევ რაღაც არის.");
                    else Change(() => Shop.Store(table));
                }, 180);
                Key(tray, "გაუქმება", Clear, 180);
                for (int i = 0; i < Shop.rooms; i++) if (i != floor && Shop.Stands(table.kind, i)) { int to = i; Key(tray, "→ " + WorkshopRoom.RoomName(to), () => { if (Change(() => Shop.Send(table, to))) Show(to); else Render("იქ ადგილი აღარ არის."); }, 250); }
                say ??= WorkshopRoom.Name(table.kind) + ": გადასატანად გაასრიალე.";
            }
            else
            {
                Key(tray, "+ მაგიდა", () => WorkshopChoice.Store(Shop, floor, kind => { if (!Change(() => Shop.Add(kind, floor) != null)) Render("ადგილი აღარ არის. ჯერ სხვა მაგიდა გადასწიე."); }), 270); Rooms();
                say ??= Shop.pipes.Exists(p => p.path == null) ? "ერთ მილს გზა აღარ აქვს. გაათავისუფლე გასასვლელი ან თავიდან შეაერთე." : "მაგიდა გაასრიალე. მილისთვის შეეხე სპილენძის გასასვლელს.";
            }
            words.text = say;
            Room.Preview(ways); Marks(true);
        }

        /// <summary>A key for every other open room; a picked port stays picked on the way.</summary>
        private void Rooms() { for (int i = 0; i < Shop.rooms; i++) if (i != floor) { int to = i; Key(tray, WorkshopRoom.RoomName(to), () => Show(to), 230); } }
        private void Show(int room) { floor = room; centre.position = Room.World(new Vector2(floor * WorkshopRoom.Step, 0)); Render(); }
        /// <summary>The picked port is in another room, and nothing was carried between the two yet.</summary>
        private bool Beyond() => port.room != floor && !Shop.Reaches(port.room, floor);

        private void Clear() { picked = port = null; Render(); }

        /// <summary>One change of the plan: kept for undo and saved at once.</summary>
        private bool Change(Func<bool> act)
        {
            var plan = Shop.Remember();
            if (!act()) return false;
            Keep(plan); Clear();
            return true;
        }
        private void Keep(Workshop.Plan plan)
        {
            past.Push(plan);
            GameSaveManager.Instance.Commit();
            if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Clink(0.8f);
        }

        private void Undo()
        {
            if (past.Count == 0) return;
            if (!Shop.Restore(past.Peek())) { Render("ახალ მაგიდაზე უკვე რაღაც არის. ჯერ დაცალე."); return; }
            past.Pop(); GameSaveManager.Instance.Commit(); Clear();
        }

        /// <summary>A table's ports: the way in, and one or two ways out.</summary>
        private static IEnumerable<(bool side, int at)> Ports(Table table) { if (table.HasInlet) yield return (false, 0); for (int i = 0; i < table.Exits; i++) yield return (true, i); }
        private List<Vector2Int> Way(Table other, int at) => outlet ? Shop.Preview(port, other, exit) : Shop.Preview(other, port, at);

        /// <summary>Rings on the ports that can be tapped now: all of them, or only the ones that fit the picked one.</summary>
        private void Marks(bool on)
        {
            foreach (var mark in marks) if (mark != null) Destroy(mark.gameObject);
            marks.Clear();
            if (!on) return;
            foreach (var table in Shop.tables)
                foreach (var (side, at) in Ports(table))
                {
                    bool chosen = table == port && side == outlet && at == exit;
                    if (port != null && !chosen && (side == outlet || Way(table, at) == null)) continue;
                    var mark = LaboratoryArt.Draw(null, "პორტი", Room.World(WorkshopRoom.Port(table, side, at)), WorkshopRoom.PortSprite(side), 11);
                    mark.transform.localScale = Vector3.one * (chosen ? 1.9f : 1.4f);
                    marks.Add(mark);
                }
        }

        // ------------------------------------------------------------ the finger

        private static Vector2 At(PointerEventData e) => Camera.main.ScreenToWorldPoint(e.position);

        /// <summary>The nearest port in reach, first of all one that fits the picked port.</summary>
        private bool Touch(Vector2 at, out Table table, out bool side, out int way)
        {
            table = null; side = false; way = 0; float best = Reach;
            foreach (var other in Shop.tables)
                foreach (var (kind, index) in Ports(other))
                {
                    if (port != null && (kind == outlet || other == port)) continue;
                    float d = Vector2.Distance(at, Room.World(WorkshopRoom.Port(other, kind, index)));
                    if (d < best) { best = d; table = other; side = kind; way = index; }
                }
            return table != null;
        }

        public void OnPointerDown(PointerEventData e) => Down(At(e));
        public void OnDrag(PointerEventData e) => Drag(At(e));
        public void OnPointerUp(PointerEventData e) { if (held != null) Drop(true); }

        public void Down(Vector2 at)
        {
            if (held != null) return; // a second finger
            if (Touch(at, out var table, out bool side, out int way))
            {
                if (port == null) { port = table; outlet = side; exit = way; picked = null; Render(); }
                else if (!Change(() => outlet ? Shop.Connect(port, table, exit) : Shop.Connect(table, port, way))) Render("იქამდე გზა არ არის. მაგიდები გადააადგილე.");
                return;
            }
            held = Shop.tables.Find(t => { var d = at - Room.World(WorkshopRoom.Foot(t)); return Mathf.Abs(d.x) < 1.6f && d.y > -0.2f && d.y < 2.7f; });
            if (held == null) { if (port != null || picked != null) Clear(); return; }
            port = null; was = new Vector2Int(held.x, held.y); before = Shop.Remember();
            grip = Room.World(WorkshopRoom.Foot(held)) - at;
        }

        public void Drag(Vector2 at)
        {
            if (held == null) return;
            var cell = Room.Corner(at + grip, held.room);
            if (cell.x == held.x && cell.y == held.y) return;
            // The table itself moves, so the pipes show their new ways under the finger. Letting go on a red place takes it back.
            held.x = cell.x; held.y = cell.y; Shop.Lay();
            Room.Preview(new List<List<Vector2Int>>()); Marks(false);
        }

        public void Drop(bool open)
        {
            var table = held; held = null;
            bool moved = table.x != was.x || table.y != was.y, fits = Shop.Fits(table, table.x, table.y);
            if (moved && !fits) { table.x = was.x; table.y = was.y; Shop.Lay(); }
            else if (moved) Keep(before);
            if (!open) return;
            picked = moved ? null : table;
            Render(moved && !fits ? "იქ არ ეტევა: მაგიდებს შორის გასასვლელი უნდა დარჩეს." : null);
        }
    }
}
