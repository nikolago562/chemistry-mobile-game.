using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>The shared black fade and cinema letterbox (05 §3.4): cutscenes, the map's quick trip, the credits.</summary>
    public static class ScreenFade
    {
        private static Image fade, barTop, barBottom;
        public const float Seconds = 0.4f;
        /// <summary>The screen is dark or on its way. A scene that reloads in the middle of a fade takes the fade with it, and then nobody must wait for it any more.</summary>
        public static bool Busy => busy && fade != null;
        private static bool busy;
        /// <summary>The letterbox is on: the HUD steps aside.</summary>
        public static bool Cinema => barTop != null && barTop.gameObject.activeSelf;

        private static void Build()
        {
            if (fade != null) return;
            Image Bar(float y)
            {
                var image = LabUI.Panel(LabUI.Root, "კინოს ზოლი", Color.black);
                image.sprite = null;
                var r = image.rectTransform;
                r.anchorMin = new Vector2(0, y); r.anchorMax = new Vector2(1, y); r.pivot = new Vector2(0.5f, y);
                r.sizeDelta = new Vector2(0, 60); r.anchoredPosition = Vector2.zero;
                image.gameObject.SetActive(false);
                return image;
            }
            barTop = Bar(1);
            barBottom = Bar(0);
            fade = LabUI.Panel(LabUI.Root, "ჩაბნელება", new Color(0, 0, 0, 0));
            fade.sprite = null;
            LabUI.Fill(fade.rectTransform);
            fade.gameObject.SetActive(false);
        }

        public static void Letterbox(bool on)
        {
            Build();
            barTop.gameObject.SetActive(on); barBottom.gameObject.SetActive(on);
            LabGame.Instance.HUD.Refresh();
            if (on) { barTop.transform.SetAsLastSibling(); barBottom.transform.SetAsLastSibling(); }
        }

        /// <summary>Fades the screen to black (1) or back (0) over 0.4 s of real time.</summary>
        public static IEnumerator To(float alpha)
        {
            Build();
            busy = true;
            fade.gameObject.SetActive(true);
            fade.transform.SetAsLastSibling();
            float from = fade.color.a;
            for (float t = 0; t < Seconds; t += Time.unscaledDeltaTime)
            {
                fade.color = new Color(0, 0, 0, Mathf.Lerp(from, alpha, t / Seconds));
                yield return null;
            }
            fade.color = new Color(0, 0, 0, alpha);
            fade.gameObject.SetActive(alpha > 0);
            busy = alpha > 0;
        }

        /// <summary>Fade out, do <paramref name="between"/>, fade back in.</summary>
        public static IEnumerator Through(System.Action between)
        {
            yield return To(1);
            between?.Invoke();
            yield return To(0);
        }
    }
}
