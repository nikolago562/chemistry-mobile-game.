using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// The one goal on screen (05 §5.1): the chapter's exhibition in Title type, the current step under it and a
    /// pip per exhibit. Tapping it is "show me": the camera glances at the target and the footprint trail brightens.
    /// </summary>
    public sealed class GoalBanner : MonoBehaviour
    {
        public static GoalBanner Instance { get; private set; }
        private LabGame game;
        private TMP_Text goal, step, pips;
        private Image[] dots;
        private Image star;
        private RectTransform rect;
        private CanvasGroup group;
        private float nextRefresh;
        private Transform marker;

        public string Goal => goal.text;
        public string Step => step.text;
        public bool Visible => group.alpha > 0.5f;

        public static GoalBanner Create(LabGame lab)
        {
            var card = LabUI.Panel(LabUI.Root, "მიზნის ზოლი", UiTokens.Paper);
            card.raycastTarget = true;
            LabUI.Shadow(card);
            var banner = card.gameObject.AddComponent<GoalBanner>();
            banner.game = lab;
            banner.rect = card.rectTransform;
            banner.rect.anchorMin = banner.rect.anchorMax = banner.rect.pivot = new Vector2(0.5f, 1);
            banner.rect.anchoredPosition = new Vector2(0, -12);
            banner.rect.sizeDelta = new Vector2(640, 104);
            card.gameObject.AddComponent<SafeInset>();
            banner.group = card.gameObject.AddComponent<CanvasGroup>();
            banner.group.alpha = 0;
            card.gameObject.AddComponent<Button>().onClick.AddListener(banner.ShowMe);

            banner.goal = Line(card.transform, UiTokens.Title, new Vector2(24, -10), new Vector2(-140, 46), true);
            banner.step = Line(card.transform, UiTokens.Label, new Vector2(24, -58), new Vector2(-40, 34), false);
            banner.pips = LabUI.Text(card.transform, "", UiTokens.Body, UiTokens.Ink);
            banner.pips.alignment = TextAlignmentOptions.Right;
            banner.pips.textWrappingMode = TextWrappingModes.NoWrap;
            var p = banner.pips.rectTransform;
            p.anchorMin = p.anchorMax = p.pivot = new Vector2(1, 1);
            p.anchoredPosition = new Vector2(-20, -12); p.sizeDelta = new Vector2(56, 40);
            // Free play shows a star; FiraGO has no ★ glyph, so it is the pixel icon.
            banner.star = LabUI.Icon(card.transform, LabIcon.Star, Color.white);
            var st = banner.star.rectTransform; st.anchorMin = st.anchorMax = st.pivot = new Vector2(1, 1);
            st.anchoredPosition = new Vector2(-20, -12); st.sizeDelta = new Vector2(40, 40);
            banner.star.enabled = false;
            banner.dots = new Image[Chapters.Needed];
            for (int i = 0; i < banner.dots.Length; i++)
            {
                var dot = LabUI.Object(card.transform, "ექსპონატი", typeof(Image)).GetComponent<Image>();
                dot.sprite = DecorArt.Disc(); dot.raycastTarget = false;
                var d = dot.rectTransform;
                d.anchorMin = d.anchorMax = d.pivot = new Vector2(1, 1);
                d.anchoredPosition = new Vector2(-84 - (banner.dots.Length - 1 - i) * 26, -22); d.sizeDelta = new Vector2(20, 20);
                banner.dots[i] = dot;
            }
            Instance = banner;
            return banner;
        }

        private static TMP_Text Line(Transform parent, float size, Vector2 at, Vector2 width, bool bold)
        {
            var text = LabUI.Text(parent, "", size, UiTokens.Ink);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Ellipsis;
            text.enableAutoSizing = true; text.fontSizeMin = UiTokens.Minimum; text.fontSizeMax = size;
            if (bold) text.fontStyle = FontStyles.Bold;
            var r = text.rectTransform;
            r.anchorMin = new Vector2(0, 1); r.anchorMax = new Vector2(1, 1); r.pivot = new Vector2(0, 1);
            r.anchoredPosition = at; r.sizeDelta = new Vector2(width.x - at.x, width.y);
            return text;
        }

        /// <summary>Pans the camera to the step's target for a moment and lights the trail; it never walks for the player.</summary>
        public void ShowMe()
        {
            if (game.Dialogue != null && game.Dialogue.IsOpen) return;
            if (Opening.Instance != null && Opening.Instance.IdeasHint) { AudioManager.Instance?.Click(); JournalHub.Ideas(); return; }
            var target = Missions.Target;
            Trail.Instance?.Pulse();
            AudioManager.Instance?.Click();
            Juice.Bounce(transform);
            if (target == null) return;
            if (marker == null) marker = new GameObject("მაჩვენე").transform;
            marker.position = target.Value;
            var camera = Camera.main.GetComponent<ClassroomCamera>();
            camera.Focus(marker, Vector2.zero, 4.6f);
            CancelInvoke(nameof(Release));
            Invoke(nameof(Release), 1.4f);
        }
        private void Release() { if (game.Dialogue == null || !game.Dialogue.IsOpen) Camera.main.GetComponent<ClassroomCamera>().Release(); }

        private void Update()
        {
            bool show = Opening.ShowBanner;
            group.alpha = Mathf.MoveTowards(group.alpha, show ? 1 : 0, Time.unscaledDeltaTime * 4);
            group.blocksRaycasts = show;
            // After 30 s without progress the banner breathes (02 §6); reduce motion keeps it still.
            float idle = Opening.Instance != null ? Opening.Instance.IdleSeconds : 0;
            bool pulse = show && idle > 30 && !GameSaveManager.Instance.Data.reduceMotion;
            rect.localScale = Vector3.one * (pulse ? 1 + 0.03f * Mathf.Sin(Time.unscaledTime * 5) : 1);
            if (!show || Time.unscaledTime < nextRefresh) return;
            nextRefresh = Time.unscaledTime + 0.25f;
            var data = GameSaveManager.Instance.Data;
            string title = Chapters.GoalTitle(data.chapter);
            int count = Chapters.Count;
            if (goal.text != title) goal.text = title;
            string line = Opening.Instance != null && Opening.Instance.IdeasHint ? "იდეები გინდა? შეეხე აქ." : Opening.StepText;
            if (step.text != line) step.text = line;
            bool free = data.chapter > Chapters.Last;
            if (star.enabled != free) star.enabled = free;
            string marks = free ? "" : count + "/" + Chapters.Needed;
            // 05 §5.1: 640 wide, 560 on a 4:3 tablet.
            var root = ((RectTransform)LabUI.Root).rect;
            float width = root.width / Mathf.Max(1, root.height) < 1.5f ? 560 : 640;
            if (rect.sizeDelta.x != width) rect.sizeDelta = new Vector2(width, rect.sizeDelta.y);
            if (pips.text != marks) pips.text = marks;
            for (int i = 0; i < dots.Length; i++) dots[i].color = i < count ? UiTokens.Sage : new Color(UiTokens.Ink.r, UiTokens.Ink.g, UiTokens.Ink.b, 0.2f);
        }

        private void OnDestroy() { if (Instance == this) Instance = null; if (marker != null) Destroy(marker.gameObject); }
    }
}
