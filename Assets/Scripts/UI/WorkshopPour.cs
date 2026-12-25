using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Kind = ChemistryGame.Workshop.Kind;

namespace ChemistryGame
{
    /// <summary>Pouring by hand: the flask is held over the vessel and tilted with a finger. Further over is a stronger stream; let go, and it stands up and stops.</summary>
    public sealed partial class WorkshopTable
    {
        private const float PourRate = 45, MostTilt = 112;
        private Image held, pourStream;
        private bool tilting, touched;
        private float tilt, wants, poured;

        private Vector2 PourAt => new Vector2((table.kind == Kind.Filter ? Middle : Middle + Size.x / 2 - 34) + 40, 158);
        /// <summary>The flask is out and can be tilted.</summary>
        public bool Tilting => tilting;

        private void BuildPour()
        {
            pourStream = Box("ჭავლი კოლბიდან", Vector2.zero, new Vector2(8, 10), Water); pourStream.rectTransform.pivot = new Vector2(0.5f, 1);
            held = Box("კოლბა ხელში", PourAt, new Vector2(104, 120), Color.white); held.raycastTarget = true; held.raycastPadding = new Vector4(-70, -50, -70, -40);
            var pad = held.gameObject.AddComponent<TiltPad>(); float from = 0;
            pad.Down = e => { if (Finger(e, out var at)) from = at.x; };
            pad.Moved = e => { if (Finger(e, out var at)) Tilt((from - at.x) / 170); };
            pad.Up = () => { Tilt(0); GameSaveManager.Instance.Commit(); if (Audible) AmbientAudio.Instance?.SetDown(1.1f); };
            bool Finger(PointerEventData e, out Vector2 at) => RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out at);
        }

        /// <summary>How far the flask is turned over: 0 upright, 1 all the way.</summary>
        public void Tilt(float to) { wants = tilting ? Mathf.Clamp01(to) : 0; touched |= wants > 0; }

        private bool HoldFlask(bool on)
        {
            if (on == tilting || on && (Bare || Shop.Hand.water <= 0 || table.Room <= 0.5f)) return false;
            tilting = on; wants = tilt = poured = 0; touched = false; if (Audible) AmbientAudio.Instance?.SetDown(on ? 1.15f : 0.95f);
            return true;
        }

        private void DrawPour(float dt, float surface)
        {
            if (held == null) return;
            var flask = Shop.Hand;
            if (tilting && wants <= 0 && tilt <= 0.02f && (flask.water <= 0 || table.Room <= 0.01f)) HoldFlask(false);
            held.enabled = tilting; pourStream.enabled = false; if (!tilting) return;
            tilt = Mathf.MoveTowards(tilt, wants, dt * 5);
            // A fuller flask reaches its lip sooner.
            float lip = Mathf.Lerp(0.6f, 0.15f, flask.water / Shop.FlaskCapacity), force = Mathf.Clamp01((tilt - lip) / (1 - lip));
            float turn = tilt * MostTilt, angle = turn * Mathf.Deg2Rad;
            held.sprite = SaltLineArt.Carried(flask.water <= 0 ? 0 : Mathf.Clamp(Mathf.CeilToInt(flask.water / Shop.FlaskCapacity * 8), 1, 8), flask.sand > 0.01f); held.rectTransform.localRotation = Quaternion.Euler(0, 0, turn);
            if (force <= 0) return;
            bool sandy = flask.sand > 0.01f; float before = flask.water;
            if (!Shop.PourIn(table, (3 + PourRate * force) * dt)) return;
            poured += before - flask.water; if (poured > 5) Shop.tilted = true;
            var mouth = PourAt + new Vector2(-Mathf.Sin(angle), Mathf.Cos(angle)) * 56; float end = table.kind == Kind.Filter ? 60 + 70 * Mathf.Clamp01(table.top.water / 100) : surface;
            pourStream.enabled = true; pourStream.color = sandy ? new Color32(190, 164, 116, 255) : Water; pourStream.rectTransform.anchoredPosition = mouth; pourStream.rectTransform.sizeDelta = new Vector2(Mathf.Lerp(4, 24, force), Mathf.Max(8, mouth.y - end));
            if (Audible && Time.unscaledTime >= nextDrop) { nextDrop = Time.unscaledTime + Mathf.Lerp(0.42f, 0.1f, force); AmbientAudio.Instance?.Drop(0.7f + 0.7f * Mathf.Clamp01(table.Inlet.water / table.Capacity) + Random.value * 0.08f); }
        }

        private sealed class TiltPad : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
        {
            public System.Action<PointerEventData> Down, Moved; public System.Action Up;
            private bool on;
            public void OnPointerDown(PointerEventData e) { on = true; Down(e); }
            public void OnDrag(PointerEventData e) => Moved(e);
            public void OnPointerUp(PointerEventData e) => Release();
            private void OnDisable() => Release(); // the window closed under the finger
            private void Release() { if (on) { on = false; Up(); } }
        }
    }
}
