using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ChemistryGame
{
    /// <summary>A thing on the glassware table that a finger can pick up, carry and let go, or tap.</summary>
    public sealed class GlassHand : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
    {
        public Action<PointerEventData> Lift, Carry, Drop;
        public Action Tap;
        private bool held;
        public static GlassHand On(GameObject part, Action<PointerEventData> lift, Action<PointerEventData> carry, Action<PointerEventData> drop, Action tap)
        {
            var hand = part.AddComponent<GlassHand>(); hand.Lift = lift; hand.Carry = carry; hand.Drop = drop; hand.Tap = tap; return hand;
        }
        public void OnBeginDrag(PointerEventData e) { e.eligibleForClick = false; held = true; Lift(e); }
        public void OnDrag(PointerEventData e) { if (held) Carry(e); }
        public void OnEndDrag(PointerEventData e) { if (!held) return; held = false; Drop(e); }
        public void OnPointerClick(PointerEventData e) { if (!e.dragging) Tap?.Invoke(); }
    }
}
