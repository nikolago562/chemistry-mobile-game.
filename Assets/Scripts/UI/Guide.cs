using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// The teacher's help while something is made for the first time: her portrait, one short sentence and a hand that shows the
    /// move again whenever the player pauses. It only shows; the caller reads the step off the game's own state.
    /// </summary>
    public sealed class Guide : MonoBehaviour
    {
        private const float HandEvery = 4.5f, FirstHand = 0.9f;
        private RectTransform rect, from, to;
        private Image face;
        private TMP_Text words;
        private GhostHand hand;
        private Vector2 home;
        private float shown, talk, idle;
        private bool on;
        public string Words => on ? words.text : "";

        /// <param name="anchor">The corner or edge of <paramref name="parent"/> it hangs from; it slides in from outside.</param>
        public static Guide On(RectTransform parent, Vector2 anchor, Vector2 at)
        {
            var root = LabUI.Object(parent, "მასწავლებლის რჩევა");
            var guide = root.AddComponent<Guide>();
            var r = guide.rect = (RectTransform)root.transform; r.anchorMin = r.anchorMax = r.pivot = anchor; r.sizeDelta = new Vector2(590, 116); guide.home = at;
            var card = LabUI.Panel(r, "სიტყვები", UiTokens.Paper); card.raycastTarget = false;
            LabUI.Fill(card.rectTransform); card.rectTransform.offsetMin = new Vector2(96, 12); card.rectTransform.offsetMax = new Vector2(0, -12);
            guide.words = LabUI.Text(card.transform, "", UiTokens.Body, UiTokens.Ink);
            guide.words.alignment = TextAlignmentOptions.MidlineLeft; guide.words.fontStyle = FontStyles.Bold; guide.words.raycastTarget = false;
            guide.words.enableAutoSizing = true; guide.words.fontSizeMin = UiTokens.Minimum; guide.words.fontSizeMax = UiTokens.Size(UiTokens.Body);
            LabUI.Fill(guide.words.rectTransform); guide.words.rectTransform.offsetMin = new Vector2(30, 6); guide.words.rectTransform.offsetMax = new Vector2(-14, -6);
            var frame = LabUI.Panel(r, "ჩარჩო", UiTokens.Brass); frame.raycastTarget = false;
            var f = frame.rectTransform; f.anchorMin = f.anchorMax = f.pivot = new Vector2(0, 0.5f); f.anchoredPosition = Vector2.zero; f.sizeDelta = Vector2.one * 116;
            guide.face = LabUI.Object(f, "სახე", typeof(Image)).GetComponent<Image>(); guide.face.raycastTarget = false; LabUI.Fill(guide.face.rectTransform, 8);
            guide.Place();
            return guide;
        }

        /// <summary>At a bench whose stage is full: over the two result lines, which take turns with her.</summary>
        public static Guide Under(BenchScene scene)
        {
            var guide = On(scene.Window.Card, new Vector2(0.5f, 0), new Vector2(0, 138));
            guide.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            guide.rect.sizeDelta = new Vector2(860, 112);
            return guide;
        }

        /// <summary>One sentence and the move that goes with it (no <paramref name="target"/>: a tap). Null or empty words send her away.</summary>
        public void Say(string text, RectTransform source = null, RectTransform target = null)
        {
            on = !string.IsNullOrEmpty(text);
            if (source != from || target != to) { from = source; to = target; idle = 0; if (hand != null) Destroy(hand.gameObject); }
            if (!on || words.text == text) return;
            words.text = text; talk = 1.2f; idle = 0; Juice.Bounce(face.transform);
        }

        private void Place() { rect.anchoredPosition = home + new Vector2(0, (1 - Mathf.SmoothStep(0, 1, shown)) * (rect.anchorMin.y > 0.5f ? 220 : -260)); }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            shown = Juice.Calm ? on ? 1 : 0 : Mathf.MoveTowards(shown, on ? 1 : 0, dt / 0.3f); Place();
            talk -= dt;
            face.sprite = Portraits.Get("teacher", Mood.Happy, talk > 0 && !Juice.Calm && (int)(talk * 7) % 2 == 0);
            if (Input.GetMouseButton(0) || Input.touchCount > 0) { idle = 0; return; }
            if (!on || from == null || hand != null) return;
            idle += dt;
            if (idle < FirstHand) return;
            idle = FirstHand - HandEvery;
            hand = GhostHand.Drag(from, to);
        }
        private void OnDisable() { if (hand != null) Destroy(hand.gameObject); }
    }
}
