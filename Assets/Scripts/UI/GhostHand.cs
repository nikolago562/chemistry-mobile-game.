using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>The see-through hand that shows a move once (02 §6): a drag, a tap, or the thumb on the joystick. Any touch sends it away.</summary>
    public sealed class GhostHand : MonoBehaviour
    {
        private RectTransform from, to;
        private bool circle;
        private float t;
        private Image hand;

        private static GhostHand Make(RectTransform at)
        {
            var image = LabUI.Icon(LabUI.Root, LabIcon.Hand, new Color(1, 1, 1, 0.85f));
            image.name = "ხელი"; image.raycastTarget = false;
            image.rectTransform.anchorMin = image.rectTransform.anchorMax = Vector2.one * 0.5f;
            image.rectTransform.sizeDelta = Vector2.one * 88;
            var ghost = image.gameObject.AddComponent<GhostHand>();
            ghost.hand = image; ghost.from = at;
            ghost.LateUpdate();
            return ghost;
        }

        /// <summary>Drags from one thing to another once; with no <paramref name="to"/> it taps.</summary>
        public static GhostHand Drag(RectTransform from, RectTransform to) { var ghost = Make(from); ghost.to = to; return ghost; }

        /// <summary>The thumb circling on the joystick, until it is destroyed.</summary>
        public static GhostHand Circle(RectTransform at, string label)
        {
            var ghost = Make(at);
            ghost.circle = true;
            var text = LabUI.Text(ghost.transform, label, UiTokens.Body, UiTokens.Paper);
            text.alignment = TextAlignmentOptions.Center; text.fontStyle = FontStyles.Bold;
            LabUI.WorldLabel(text, UiTokens.Paper); // outlined: it lies on the room
            var r = text.rectTransform; r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.sizeDelta = new Vector2(280, 40); r.anchoredPosition = new Vector2(0, 110);
            return ghost;
        }

        private void LateUpdate()
        {
            t += Time.unscaledDeltaTime;
            bool touched = !circle && (Input.anyKeyDown || Input.touchCount > 0);
            if (from == null || !from.gameObject.activeInHierarchy || touched || !circle && t > 2) { Destroy(gameObject); return; }
            transform.SetAsLastSibling();
            Vector2 at = transform.parent.InverseTransformPoint(from.TransformPoint(from.rect.center));
            // Reduced motion: the hand only rests on the spot.
            if (circle) at += Juice.Calm ? Vector2.zero : 34 * new Vector2(Mathf.Cos(t * 4), Mathf.Sin(t * 4));
            else if (!Juice.Calm)
            {
                if (to != null) at = Vector2.Lerp(at, transform.parent.InverseTransformPoint(to.TransformPoint(to.rect.center)), Mathf.SmoothStep(0, 1, (t - 0.3f) / 1.2f));
                else transform.localScale = Vector3.one * (1 - 0.15f * Mathf.Abs(Mathf.Sin(t * 5)));
                hand.color = new Color(1, 1, 1, 0.85f * Mathf.Clamp01((2 - t) / 0.4f));
            }
            transform.localPosition = at;
        }
    }
}
