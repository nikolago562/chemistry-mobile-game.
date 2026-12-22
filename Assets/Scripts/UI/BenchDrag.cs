using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// Drag-and-drop on the benches (04 §2): pulling a tray tile up lifts a copy of its picture; letting go over the target drops it.
    /// A sideways pull still scrolls the tray, and the tile's own tap keeps working.
    /// </summary>
    public sealed class BenchDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private Sprite sprite;
        private Color color;
        private RectTransform target, ghost;
        private Action<PointerEventData> dropped;
        private Func<PointerEventData, bool> over;
        private Action held;
        private Action<bool> lifted;
        private ScrollRect scroll;
        private PointerEventData pointer;
        private float overFor;
        /// <summary>How long the flame needs (the storage burner's timing).</summary>
        public const float HoldSeconds = 1.2f;

        public static BenchDrag On(GameObject tile, Sprite sprite, Color color, RectTransform target, Action<PointerEventData> dropped)
        {
            var drag = tile.AddComponent<BenchDrag>();
            drag.sprite = sprite; drag.color = color; drag.target = target; drag.dropped = dropped;
            return drag;
        }

        /// <summary>Also acts when the drag is held over a spot for <see cref="HoldSeconds"/>, without letting go.</summary>
        public BenchDrag Hold(Func<PointerEventData, bool> spot, Action act) { over = spot; held = act; return this; }

        /// <summary>Told when the picture leaves the tile (true) and when it is let go (false).</summary>
        public BenchDrag Lift(Action<bool> changed) { lifted = changed; return this; }

        public void OnBeginDrag(PointerEventData e)
        {
            e.eligibleForClick = false;
            var tray = GetComponentInParent<ScrollRect>();
            var pull = e.position - e.pressPosition;
            if (tray != null && Mathf.Abs(pull.x) > Mathf.Abs(pull.y) && tray.content.rect.width > ((RectTransform)tray.transform).rect.width)
            {
                scroll = tray;
                scroll.OnBeginDrag(e);
                return;
            }
            var image = LabUI.Object(LabUI.Root, "გადასატანი", typeof(Image)).GetComponent<Image>();
            image.sprite = sprite; image.color = color; image.preserveAspect = true; image.raycastTarget = false;
            ghost = image.rectTransform;
            ghost.sizeDelta = Vector2.one * 88;
            pointer = e; overFor = 0;
            lifted?.Invoke(true);
            OnDrag(e);
        }

        public void OnDrag(PointerEventData e)
        {
            if (scroll != null) { scroll.OnDrag(e); return; }
            if (ghost != null && RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)LabUI.Root, e.position, e.pressEventCamera, out var at)) ghost.localPosition = at;
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (scroll != null) { scroll.OnEndDrag(e); scroll = null; return; }
            if (ghost == null) return;
            Drop();
            if (target != null && RectTransformUtility.RectangleContainsScreenPoint(target, e.position, e.pressEventCamera)) dropped?.Invoke(e);
        }

        private void Update()
        {
            if (ghost == null || held == null) return;
            overFor = over(pointer) ? overFor + Time.unscaledDeltaTime : 0;
            ghost.localScale = Vector3.one * (1 + 0.4f * Mathf.Clamp01(overFor / HoldSeconds));
            if (overFor < HoldSeconds) return;
            Drop();
            held();
        }

        private void Drop()
        {
            if (ghost == null) return;
            Destroy(ghost.gameObject); ghost = null; pointer = null;
            lifted?.Invoke(false);
        }
        // A bench that redraws its tiles mid-drag must not leave the picture hanging.
        private void OnDisable() => Drop();
    }
}
