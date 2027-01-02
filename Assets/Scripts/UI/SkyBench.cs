using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// The sky through the big telescope: a round view that a finger drags over the stars. Seven things are there to be found; each says one short
    /// thing when it is held in the middle. There is nothing to win, and afterwards one can simply look.
    /// </summary>
    public sealed class SkyBench : MonoBehaviour, IDragHandler, IPointerDownHandler
    {
        public static SkyBench Current { get; private set; }
        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static GlassLook Look => Data.plain.look;
        /// <summary>Only add at the end: what was seen is kept as bits in the save.</summary>
        public static readonly (string name, string words, Vector2 at)[] Sights =
        {
            ("მთვარე", "მუქი ლაქები გაციებული ლავაა. იქ ჰაერი არ არის, ამიტომ ნაფეხურებიც არ იშლება.", new Vector2(-140, 110)),
            ("იუპიტერი", "უზარმაზარი ბურთია წყალბადისა და ჰელიუმისგან. გვერდით ოთხი მთვარე დაჰყვება.", new Vector2(-1020, 250)),
            ("სატურნი", "რგოლები ყინულისა და ქვის უამრავი ნატეხია.", new Vector2(470, -210)),
            ("მარსი", "წითელია, რადგან მის ქვიშაში ჟანგია: რკინა და ჟანგბადი ერთად.", new Vector2(-650, -230)),
            ("ბეტელგეიზე", "წითელი ვარსკვლავი თეთრზე გრილია. მაინც 3000 გრადუსზე ცხელია!", new Vector2(760, 330)),
            ("ორიონის ნისლეული", "აქ ახალი ვარსკვლავები იბადება. ვარდისფრად წყალბადი ანათებს.", new Vector2(1080, 20)),
            ("ანდრომედა", "მეზობელი გალაქტიკაა. ეს სინათლე შენამდე ორნახევარი მილიონი წელი მოდიოდა.", new Vector2(240, 350)),
        };
        public static int Seen { get { int n = 0; for (int i = 0; i < Sights.Length; i++) n += Look.stars >> i & 1; return n; } }
        private const float View = 560, Near = 70, Hold = 0.6f;
        private static readonly Vector2 Edge = new Vector2(SkyArt.Wide * 2 - View / 2, SkyArt.Tall * 2 - View / 2), Start = new Vector2(-330, 30);
        private RectTransform sky, stage, arrow, streak; private TMP_Text title, words, count; private readonly Image[] marks = new Image[Sights.Length]; private readonly Image[] stars = new Image[14];
        /// <summary>The point of the sky in the middle of the view, and what is held there (-1: nothing).</summary>
        public Vector2 At { get; private set; } = Start; public int Held { get; private set; } = -1;
        private float held, falling, nextFall = 7; private Vector2 fallFrom;
        public string Words => words.text;

        public static void Open()
        {
            if (Current != null) return; var window = BenchScene.Screen("ტელესკოპი", out var bar); window.Card.GetComponent<Image>().color = new Color32(18, 20, 42, 255); bar.GetChild(1).GetComponent<TMP_Text>().color = UiTokens.Paper;
            var back = LabUI.Panel(window.Card, "ცის არე", Color.clear); back.sprite = null; back.gameObject.AddComponent<LayoutElement>().ignoreLayout = true; LabUI.Fill(back.rectTransform); back.transform.SetAsFirstSibling(); back.raycastTarget = true;
            var self = back.gameObject.AddComponent<SkyBench>(); Current = self; window.Closed += () => { if (Current == self) Current = null; GameSaveManager.Instance.Commit(); }; self.Build();
        }

        private static RectTransform Centre(Transform parent, string name, Vector2 at, Vector2 size) { var r = (RectTransform)LabUI.Object(parent, name).transform; r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f); r.anchoredPosition = at; r.sizeDelta = size; return r; }
        private void Build()
        {
            stage = Centre(transform, "ხედი", new Vector2(0, -24), Vector2.one * View);
            Image Round(string name, float size, Color color) { var ring = ReactionWorkbench.Rect(stage, name, Vector2.zero, Vector2.one * size, color, SkyArt.Lens); ring.raycastTarget = false; return ring; }
            Round("მილი", View + 52, new Color32(43, 34, 31, 255)); Round("მილი", View + 40, new Color32(226, 174, 84, 255)); Round("მილი", View + 12, new Color32(112, 74, 44, 255));
            var hole = Round("მინა", View, Color.white); hole.gameObject.AddComponent<Mask>().showMaskGraphic = false; sky = Centre(hole.transform, "ცა", -At, new Vector2(SkyArt.Wide, SkyArt.Tall) * 4); var all = sky.gameObject.AddComponent<Image>(); all.sprite = SkyArt.Sky; all.raycastTarget = false;
            for (int i = 0; i < stars.Length; i++) { stars[i] = ReactionWorkbench.Rect(sky, "ციმციმა", new Vector2(Mathf.Sin(i * 12.9f) * 1400, Mathf.Sin(i * 7.3f) * 600), Vector2.one * 8, Color.white); stars[i].raycastTarget = false; }
            for (int i = 0; i < Sights.Length; i++) { var art = SkyArt.Sight(i); ReactionWorkbench.Rect(sky, Sights[i].name, Sights[i].at, art.rect.size * 4, Color.white, art).raycastTarget = false; }
            streak = ReactionWorkbench.Rect(sky, "ვარდნილი ვარსკვლავი", Vector2.zero, new Vector2(90, 4), Color.white).rectTransform; streak.GetComponent<Image>().raycastTarget = false; streak.pivot = new Vector2(1, 0.5f); streak.gameObject.SetActive(false);
            arrow = ReactionWorkbench.Rect(stage, "საით", Vector2.zero, FirstProject.ArrowSprite.rect.size * 3, Color.white, FirstProject.ArrowSprite).rectTransform; arrow.GetComponent<Image>().raycastTarget = false;

            var paper = LabUI.Panel(transform, "რას ვხედავ", UiTokens.Paper); paper.raycastTarget = false; var card = paper.rectTransform; card.anchorMin = card.anchorMax = card.pivot = new Vector2(0.5f, 0.5f); card.anchoredPosition = new Vector2(-View / 2 - 176, -24); card.sizeDelta = new Vector2(270, 330);
            title = Text(card, 106, 70, 30); title.fontStyle = FontStyles.Bold; words = Text(card, -34, 200, 24);
            var found = Centre(transform, "ნანახი", new Vector2(View / 2 + 150, -24), new Vector2(200, 560)); count = Text(found, 236, 44, 26); count.color = UiTokens.Paper; count.rectTransform.sizeDelta = new Vector2(200, 44);
            for (int i = 0; i < marks.Length; i++) { var art = SkyArt.Sight(i); marks[i] = ReactionWorkbench.Rect(found, "ნახული " + i, new Vector2(0, 174 - i * 62), art.rect.size * Mathf.Min(96 / art.rect.width, 50 / art.rect.height), Color.white, art); marks[i].raycastTarget = false; }
            Show(-1);
        }
        private static TMP_Text Text(RectTransform area, float y, float high, float most) { var text = LabUI.Text(area, "", most, UiTokens.Ink); SchoolPick.Style(text, 15, most); text.raycastTarget = false; var r = text.rectTransform; r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f); r.sizeDelta = new Vector2(240, high); r.anchoredPosition = new Vector2(0, y); return text; }

        private void Show(int which)
        {
            bool all = Seen == Sights.Length; count.text = "ნანახი " + Seen + "/" + Sights.Length; for (int i = 0; i < marks.Length; i++) marks[i].color = (Look.stars >> i & 1) == 1 ? Color.white : new Color(0.16f, 0.18f, 0.34f);
            title.text = which >= 0 ? Sights[which].name : all ? "მშვიდი ღამეა" : "ცას გადაატარე თითი"; words.text = which >= 0 ? Sights[which].words : all ? "ყველაფერი ნახე. ახლა უბრალოდ უყურე!" : "ისარი გაჩვენებს, სად არის რაღაც საინტერესო. შუაში მოიყვანე! ნამდვილ ცაზე ყველა ერთად არ ჩანს.";
        }

        public void OnPointerDown(PointerEventData e) { }
        public void OnDrag(PointerEventData e) { var canvas = GetComponentInParent<Canvas>(); Turn(e.delta / canvas.scaleFactor); }
        /// <summary>The sky goes with the finger.</summary>
        public void Turn(Vector2 by) { var to = At - by; At = new Vector2(Mathf.Clamp(to.x, -Edge.x, Edge.x), Mathf.Clamp(to.y, -Edge.y, Edge.y)); sky.anchoredPosition = -At; }

        private void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f), t = Time.unscaledTime; int near = -1, next = -1; float least = Near, nearest = 99999;
            for (int i = 0; i < Sights.Length; i++) { float far = (Sights[i].at - At).magnitude; if (far < least) { least = far; near = i; } if ((Look.stars >> i & 1) == 0 && far < nearest) { nearest = far; next = i; } }
            if (near != Held) { held = near >= 0 ? held + dt : 0; if (near < 0 || held > Hold) { Held = near; held = 0; if (near >= 0) Meet(near); else Show(-1); } } else held = 0;
            arrow.gameObject.SetActive(next >= 0 && nearest > Near); if (next >= 0) { var way = (Sights[next].at - At).normalized; arrow.anchoredPosition = way * (View / 2 - 34 + (Juice.Calm ? 0 : 5 * Mathf.Sin(t * 4))); arrow.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg + 90); }
            for (int i = 0; i < stars.Length; i++) stars[i].color = new Color(1, 1, 0.9f, Juice.Calm ? 0.7f : 0.45f + 0.45f * Mathf.Sin(t * (1.3f + i % 4 * 0.5f) + i));
            if (Juice.Calm) return; if (falling > 0) { falling -= dt; streak.anchoredPosition = fallFrom + new Vector2(620, -260) * (0.7f - falling); streak.GetComponent<Image>().color = new Color(1, 1, 0.92f, Mathf.Clamp01(falling * 3)); if (falling <= 0) streak.gameObject.SetActive(false); return; }
            if ((nextFall -= dt) > 0) return; nextFall = 11 + 9 * Mathf.PerlinNoise(t, 3); falling = 0.7f; fallFrom = At + new Vector2(-230, 150); streak.localRotation = Quaternion.Euler(0, 0, -23); streak.gameObject.SetActive(true);
        }
        private void Meet(int which)
        {
            bool fresh = (Look.stars >> which & 1) == 0; Look.stars |= 1 << which; Show(which); if (!fresh) return; GameSaveManager.Instance.Commit(); Juice.Bounce(marks[which].transform); Juice.Sparkle(stage, 10); if (!Data.effectsOff) AmbientAudio.Instance?.Sparkle();
        }
    }
}
