using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// Keeps a world-space label (a speech bubble) whole on screen: it stays at its spot above its owner,
    /// but slides inside the camera view and below the HUD's top band (the goal banner) when it would be cut off.
    /// </summary>
    public sealed class KeepInView : MonoBehaviour
    {
        /// <summary>Share of the view's height the top HUD band covers.</summary>
        private const float TopBand = 0.18f;
        private Vector3 home;
        private RectTransform rect;

        private void Awake() { home = transform.localPosition; rect = (RectTransform)transform; }

        private void LateUpdate()
        {
            var camera = Camera.main;
            if (camera == null || transform.parent == null) return;
            float viewHeight = camera.orthographicSize * 2, viewWidth = viewHeight * camera.aspect;
            Vector2 centre = camera.transform.position;
            Vector2 half = Vector2.Scale(rect.rect.size, transform.lossyScale) * 0.5f;
            Vector2 want = transform.parent.TransformPoint(home);
            float left = centre.x - viewWidth / 2 + half.x, right = centre.x + viewWidth / 2 - half.x;
            float top = centre.y + viewHeight / 2 - viewHeight * TopBand - half.y, bottom = centre.y - viewHeight / 2 + half.y;
            var at = new Vector2(left <= right ? Mathf.Clamp(want.x, left, right) : centre.x, bottom <= top ? Mathf.Clamp(want.y, bottom, top) : want.y);
            transform.position = new Vector3(at.x, at.y, transform.position.z);
        }
    }
}
