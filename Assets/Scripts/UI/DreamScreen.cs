using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Kind = ChemistryGame.Dream.Kind;
using Recipe = ChemistryGame.GlassTable.Recipe;

namespace ChemistryGame
{
    /// <summary>A finger that presses or is drawn over something.</summary>
    public sealed class Stroke : MonoBehaviour, IPointerDownHandler, IDragHandler
    {
        public System.Action<PointerEventData> At;
        public void OnPointerDown(PointerEventData e) => At(e);
        public void OnDrag(PointerEventData e) => At(e);
    }

    /// <summary>A dream on the whole screen (Phase 9.6): the bed floats past, and sleepy molecules wait to be touched. It can be left at any time.</summary>
    public sealed class DreamScreen : MonoBehaviour
    {
        public static DreamScreen Current { get; private set; }
        public Dream Dream { get; private set; }
        /// <summary>Over, left or closed; whoever opened it takes it down.</summary>
        public bool Finished { get; private set; }
        public LabWindow Window { get; private set; }
        public RectTransform Board { get; private set; }
        public Button Leave { get; private set; }
        public string Words => words.text;
        private const float Scale = 1.75f, Rest = 6;
        private static bool Audible => !GameSaveManager.Instance.Data.effectsOff;

        private RectTransform root, bed; private TMP_Text words; private Image strip, glow, pool, second, wick; private Image[] bubbles; private CanvasGroup say; private RectTransform snore;
        private readonly Dictionary<Dream.Mote, Image> views = new Dictionary<Dream.Mote, Image>(); private readonly Stack<Image> spare = new Stack<Image>();
        private float over = -1; private int note; private bool hinted;
        private static readonly int[] Song = { 0, 4, 7, 9, 7, 4, 2, 4, 7, 12, 9, 7, 4, 2, 0, 7, 9, 12, 14, 12 };

        public static DreamScreen Open(Recipe recipe, int seed)
        {
            var window = LabUI.Window("სიზმარი", 1280, 720); window.EnterSeconds = 0.05f; window.Spring = false; window.GetComponent<Image>().color = Color.black; window.Card.gameObject.SetActive(false);
            var self = window.gameObject.AddComponent<DreamScreen>(); self.Window = window; self.Dream = new Dream(recipe, seed); Current = self; window.Closed += () => { self.Finished = true; if (Current == self) Current = null; }; self.Build(); self.LateUpdate(); return self;
        }

        private static (Color32, Color32) Sky(Recipe recipe) => recipe switch
        {
            Recipe.PureWater => (new Color32(26, 36, 92, 255), new Color32(70, 120, 176, 255)), Recipe.Crystals => (new Color32(38, 30, 84, 255), new Color32(120, 112, 186, 255)), Recipe.Gas => (new Color32(34, 30, 66, 255), new Color32(122, 90, 120, 255)), Recipe.Fizz => (new Color32(20, 52, 92, 255), new Color32(70, 156, 176, 255)),
            Recipe.Purple => (new Color32(48, 24, 78, 255), new Color32(132, 84, 156, 255)), Recipe.Pink => (new Color32(64, 28, 84, 255), new Color32(214, 120, 150, 255)), Recipe.Blue => (new Color32(20, 30, 84, 255), new Color32(72, 110, 196, 255)), Recipe.White => (new Color32(30, 42, 82, 255), new Color32(140, 160, 200, 255)),
            Recipe.Vitriol => (new Color32(16, 32, 86, 255), new Color32(50, 120, 190, 255)), Recipe.Tower => (new Color32(58, 32, 92, 255), new Color32(90, 100, 180, 255)), Recipe.Metal or Recipe.Key => (new Color32(44, 30, 62, 255), new Color32(168, 100, 92, 255)), Recipe.Cell => (new Color32(22, 24, 58, 255), new Color32(84, 82, 130, 255)),
            Recipe.Hydrogen => (new Color32(24, 48, 104, 255), new Color32(120, 170, 206, 255)), Recipe.Oxygen => (new Color32(52, 26, 58, 255), new Color32(190, 104, 96, 255)),
            Recipe.Soap => (new Color32(46, 40, 84, 255), new Color32(206, 166, 120, 255)), Recipe.Bubbles => (new Color32(28, 44, 104, 255), new Color32(150, 170, 222, 255)), Recipe.Bomb => (new Color32(50, 34, 92, 255), new Color32(216, 140, 172, 255)), Recipe.Stick => (new Color32(42, 30, 76, 255), new Color32(150, 124, 178, 255)), _ => (new Color32(28, 44, 92, 255), new Color32(196, 140, 130, 255)),
        };

        private Image Box(Transform parent, string name, Vector2 at, Vector2 size, Color color, Sprite sprite = null) => ReactionWorkbench.Rect(parent, name, at, size, color, sprite);
        private Image Art(string name, Vector2 at, Sprite sprite, float k) => Box(Board, name, at, sprite.rect.size * k, Color.white, sprite);

        private void Build()
        {
            root = (RectTransform)LabUI.Object(transform, "სიზმარი").transform; LabUI.Fill(root); var (top, low) = Sky(Dream.Recipe); var sky = LabUI.Panel(root, "ცა", Color.white); sky.sprite = DreamArt.Sky(top, low); sky.type = Image.Type.Simple; LabUI.Fill(sky.rectTransform); sky.raycastTarget = true; sky.gameObject.AddComponent<Stroke>().At = Touch;
            glow = Box(root, "შუქი", Vector2.zero, new Vector2(900, 620), Color.clear, DecorArt.Soft()); Board = (RectTransform)LabUI.Object(root, "ველი").transform; Board.anchorMin = Board.anchorMax = new Vector2(0.5f, 0.5f); Board.sizeDelta = Dream.Half * 2; Scene();
            bed = Box(root, "საწოლი", Vector2.zero, new Vector2(78, 50) * 3, Color.white, DreamArt.FloatingBed(GameSaveManager.Instance.Data.skinTone, GameSaveManager.Instance.Data.hairColor)).rectTransform; bed.anchorMin = bed.anchorMax = Vector2.zero; var z = SaltBench.Label("z", Vector2.zero, 30, bed); z.fontStyle = FontStyles.Bold; z.color = Color.white; z.raycastTarget = false; snore = z.rectTransform;
            strip = Box(root, "სიტყვების ფონი", Vector2.zero, new Vector2(700, 72), new Color(0.1f, 0.08f, 0.2f, 0.72f), LabUI.Frame()); strip.type = Image.Type.Sliced; strip.rectTransform.anchorMin = strip.rectTransform.anchorMax = new Vector2(0.5f, 0); say = strip.gameObject.AddComponent<CanvasGroup>(); say.alpha = 0; say.blocksRaycasts = false;
            words = SaltBench.Label("", Vector2.zero, 27, strip.rectTransform); words.color = UiTokens.Paper; words.fontStyle = FontStyles.Bold; words.enableAutoSizing = true; words.fontSizeMin = 19; words.fontSizeMax = 27; words.raycastTarget = false; LabUI.Fill(words.rectTransform, 10); words.alignment = TextAlignmentOptions.Center;
            Leave = LabUI.Button(root, "გაღვიძება", () => Finished = true, UiTokens.Icon); Leave.name = "გაღვიძება"; Leave.GetComponent<Image>().color = UiTokens.Paper; var text = Leave.GetComponentInChildren<TMP_Text>(); SchoolPick.Style(text, 18, 24); text.fontStyle = FontStyles.Bold; text.text = "გაღვიძება"; var r = (RectTransform)Leave.transform; r.anchorMin = r.anchorMax = r.pivot = Vector2.one; r.sizeDelta = new Vector2(180, UiTokens.Icon); r.anchoredPosition = new Vector2(-16, -14); Leave.gameObject.AddComponent<SafeInset>();
        }

        /// <summary>What stands about in it: water, a leaf, a candle, a lamp.</summary>
        private void Scene()
        {
            Image Water(float left, float right, float low, float high, Color c) => Box(Board, "წყალი", new Vector2((left + right) / 2, (low + high) / 2), new Vector2(right - left, high - low), c, DreamArt.Pool);
            void Candle() { Art("სანთელი", new Vector2(446, -176), GlassArt.Candle, 3.4f); wick = Box(Board, "ალი", new Vector2(446, -142), new Vector2(64, 80), Color.white, GlassArt.Flame(0)); wick.rectTransform.pivot = new Vector2(0.5f, 0); }
            void Round(params (Vector2 at, Vector2 size)[] all) { bubbles = new Image[all.Length]; for (int i = 0; i < all.Length; i++) bubbles[i] = Box(Board, "ბუშტი", all[i].at, all[i].size, Color.white, DreamArt.Bubble); }
            switch (Dream.Recipe)
            {
                case Recipe.PureWater: Water(-500, -20, -230, 60, new Color(0.45f, 0.75f, 0.95f, 0.6f)); Round((new Vector2(300, -30), new Vector2(290, 320))); break;
                case Recipe.Gas: Water(-500, -90, -230, -50, new Color(0.7f, 0.8f, 0.95f, 0.5f)); Candle(); break;
                case Recipe.Fizz: Water(-520, 520, -240, 200, new Color(0.45f, 0.8f, 0.92f, 0.5f)); Round((new Vector2(-280, 125), new Vector2(210, 170)), (new Vector2(0, 143), new Vector2(210, 170)), (new Vector2(280, 125), new Vector2(210, 170))); break;
                case Recipe.Purple: pool = Water(-180, 520, -240, 230, new Color(0.6f, 0.8f, 0.95f, 0.4f)); Art("ფოთოლი", new Vector2(-325, 0), DreamArt.Leaf, 3.6f); break;
                case Recipe.Pink: case Recipe.Blue: pool = Water(-520, 520, -240, 90, new Color(0.62f, 0.42f, 0.8f, 0.5f)); break;
                case Recipe.Tower: second = Water(-520, 520, -240, 20, new Color(0.4f, 0.55f, 0.95f, 0.55f)); Water(-520, 520, 4, 190, new Color(0.96f, 0.55f, 0.7f, 0.45f)); break;
                case Recipe.Metal: pool = Water(-520, 520, -240, 220, new Color(0.35f, 0.6f, 0.95f, 0.5f)); Art("თუთია", new Vector2(293, -26), DreamArt.Plate, 4.3f); break;
                case Recipe.Cell:
                    Water(-290, 290, -240, -20, new Color(0.55f, 0.8f, 0.92f, 0.5f)); Art("თუთია", new Vector2(-360, -66), DreamArt.Plate, 4.3f); var copper = Art("სპილენძი", new Vector2(360, -66), DreamArt.Plate, 4.3f); copper.color = new Color(1, 0.66f, 0.45f);
                    foreach (int side in new[] { -1, 1 }) { Box(Board, "სადენი", new Vector2(side * 360, 142), new Vector2(10, 34), new Color(0.3f, 0.2f, 0.25f)); Box(Board, "სადენი", new Vector2(side * 205, 155), new Vector2(320, 10), new Color(0.3f, 0.2f, 0.25f)); } second = Box(Board, "ნათურა", new Vector2(0, 156), GlassArt.Lamp(false).rect.size * 3, Color.white, GlassArt.Lamp(false)); break;
                case Recipe.Key: Art("გასაღები", new Vector2(226, -8), DreamArt.Key, 2.5f); break;
                case Recipe.Hydrogen: Water(-520, 520, -240, 30, new Color(0.5f, 0.78f, 0.96f, 0.5f)); Round((new Vector2(-280, 117), new Vector2(470, 190)), (new Vector2(282, 117), new Vector2(330, 190))); break;
                case Recipe.Bubbles: Water(-520, 520, -240, -90, new Color(0.5f, 0.78f, 0.96f, 0.5f)); Round((new Vector2(0, 20), new Vector2(390, 330))); break;
                case Recipe.Bomb: Water(-520, 520, -240, 30, new Color(0.96f, 0.68f, 0.82f, 0.45f)); break;
                case Recipe.Oxygen: Water(-520, 170, -240, 130, new Color(0.7f, 0.75f, 0.95f, 0.45f)); Candle(); break;
            }
        }

        private void Touch(PointerEventData e)
        {
            if (over > 2.5f) { Finished = true; return; } if (over >= 0) return; if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(Board, e.position, e.pressEventCamera, out var at)) return; if (Dream.Touch(at) is not Dream.Piece piece) return;
            hinted = true; if (Audible) AmbientAudio.Instance?.Drop(1.5f); if (views.TryGetValue(piece.Motes[0], out var art)) Juice.Sparkle(art.transform, 5);
        }

        private void LateUpdate()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f), t = Time.unscaledTime, wide = root.rect.width > 1 ? root.rect.width : 1560, high = root.rect.height > 1 ? root.rect.height : 720; Dream.Step(dt);
            var screen = SafeInset.ScreenSize; float side = Mathf.Max(SafeInset.Area.xMin, screen.x - SafeInset.Area.xMax) * wide / Mathf.Max(1, screen.x); float fit = Mathf.Min((wide - side * 2 - 40) / 1040, (high - 200) / 440); Board.localScale = Vector3.one * fit; Board.anchoredPosition = new Vector2(0, 26);
            bed.anchoredPosition = new Vector2(side + 140, 92 + (Juice.Calm ? 0 : Mathf.Sin(t * 1.1f) * 8)); bed.localRotation = Quaternion.Euler(0, 0, Juice.Calm ? 0 : Mathf.Sin(t * 0.8f) * 2); float z = Mathf.Repeat(t * 0.4f, 1); snore.anchoredPosition = new Vector2(-20 + z * 26, 50 + z * 46); snore.localScale = Vector3.one * (0.6f + z * 0.7f); snore.GetComponent<TMP_Text>().alpha = Mathf.Sin(z * Mathf.PI);
            var gone = new List<Dream.Mote>(); foreach (var m in views.Keys) if (!Dream.Motes.Contains(m)) gone.Add(m); foreach (var m in gone) { views[m].enabled = false; spare.Push(views[m]); views.Remove(m); }
            foreach (var m in Dream.Motes)
            {
                if (!views.TryGetValue(m, out var art)) { art = spare.Count > 0 ? spare.Pop() : Box(Board, "მოლეკულა", Vector2.zero, Vector2.one, Color.white); art.enabled = true; art.transform.SetAsLastSibling(); views[m] = art; }
                art.sprite = DreamArt.Molecule(m.Kind, m.Stage != Dream.Stage.Asleep); art.rectTransform.sizeDelta = art.sprite.rect.size * Scale * (m.Kind is Kind.Electron or Kind.Acid ? 0.9f : 1); art.rectTransform.anchoredPosition = m.At; art.color = m.Idle ? new Color(1, 1, 1, 0.62f) : Color.white; if (m.Idle) art.transform.SetSiblingIndex(Mathf.Min(art.transform.GetSiblingIndex(), 8));
                float tilt = m.Stage is Dream.Stage.Going or Dream.Stage.Meeting && !Juice.Calm ? Mathf.Sin(t * 9 + m.Rest.x) * 12 : m.Stage == Dream.Stage.Asleep && !m.Fixed ? Mathf.Sin(t * 0.9f + m.Rest.x) * 7 : 0; art.rectTransform.localRotation = Quaternion.Euler(0, 0, tilt);
            }
            if (Dream.News.Count > 0) { if (Audible) AmbientAudio.Instance?.Clink(0.75f * Mathf.Pow(2, Song[note++ % Song.Length] / 12f)); foreach (var m in Dream.News) if (views.TryGetValue(m, out var art)) { Juice.Bounce(art.transform); break; } Dream.News.Clear(); }
            Change(Dream.Part, t);
            if (Dream.Done && over < 0) { over = 0; if (Audible) AmbientAudio.Instance?.Sparkle(); } if (over >= 0 && (over += dt) > Rest) Finished = true;
            bool asks = !hinted && over < 0 && Dream.Age > 0.8f; words.text = over >= 0 ? Dream.Words(Dream.Recipe) : asks ? "შეეხე მძინარეებს!" : words.text; say.alpha = Mathf.MoveTowards(say.alpha, over >= 0 || asks ? 1 : 0, dt * 3);
            float left = side + 270, room = wide - left - side - 24; strip.rectTransform.sizeDelta = new Vector2(Mathf.Min(760, room), 72); strip.rectTransform.anchoredPosition = new Vector2(left + room / 2 - wide / 2, 62);
        }

        /// <summary>The place changes with what has happened: the colour of the water, the lamp, the flame, the bubbles.</summary>
        private void Change(float part, float t)
        {
            var shine = new Color(1, 1, 1, 0.06f + part * 0.1f); if (bubbles != null) foreach (var one in bubbles) { one.color = new Color(1, 1, 1, 0.25f + part * 0.75f); one.rectTransform.localScale = Vector3.one * (0.86f + part * 0.14f); }
            switch (Dream.Recipe)
            {
                case Recipe.Purple: pool.color = Color.Lerp(new Color(0.6f, 0.8f, 0.95f, 0.4f), new Color(0.66f, 0.42f, 0.86f, 0.6f), part); break;
                case Recipe.Pink: pool.color = Color.Lerp(new Color(0.62f, 0.42f, 0.8f, 0.5f), new Color(1, 0.5f, 0.66f, 0.6f), part); break;
                case Recipe.Blue: pool.color = Color.Lerp(new Color(0.62f, 0.42f, 0.8f, 0.5f), new Color(0.3f, 0.5f, 1, 0.6f), part); break;
                case Recipe.Metal: pool.color = Color.Lerp(new Color(0.35f, 0.6f, 0.95f, 0.5f), new Color(0.75f, 0.85f, 0.95f, 0.35f), part); break;
                case Recipe.Cell: second.sprite = GlassArt.Lamp(part > 0.15f); shine = new Color(1, 0.84f, 0.4f, part * 0.55f); break;
                case Recipe.Gas: case Recipe.Oxygen: float fire = Dream.Recipe == Recipe.Gas ? Mathf.Clamp01(1 - part * 1.15f) : 0.3f + part * 1.1f; wick.enabled = fire > 0.05f; wick.sprite = GlassArt.Flame(Juice.Calm ? 0 : (int)(t * 9) % 3); wick.rectTransform.localScale = Vector3.one * fire; shine = new Color(1, 0.7f, 0.35f, fire * 0.3f); break;
                case Recipe.HotIce: shine = new Color(1, 0.55f, 0.3f, part * 0.5f); break;
            }
            glow.color = shine;
        }
        private void OnDestroy() { if (Current == this) Current = null; }
    }
}
