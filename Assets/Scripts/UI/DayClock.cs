using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>The time of day (Phase 9.6): a little window on the sky, the hour and the day. Touched, it opens what is done before sleep.</summary>
    public sealed class DayClock : MonoBehaviour
    {
        public static DayClock Current { get; private set; }
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        private Image dial; private TMP_Text words; private int shown = -1; private RectTransform hud, beside;
        public string Words => words.text;

        public static DayClock Make(Transform parent, float wide)
        {
            var button = LabUI.Button(parent, "", Press, UiTokens.Icon); button.name = "საათი"; button.GetComponent<Image>().color = UiTokens.Paper; LabUI.Size(button.gameObject, UiTokens.Icon, wide, 0); var self = button.gameObject.AddComponent<DayClock>();
            self.dial = GlassBench.Pin((RectTransform)button.transform, "ცა", new Vector2(0, 0.5f), new Vector2(43, 2), new Vector2(68, 68), DreamArt.Dial(16), 1); self.words = button.GetComponentInChildren<TMP_Text>(); SchoolPick.Style(self.words, 15, 27); self.words.fontFeatures = new System.Collections.Generic.List<UnityEngine.TextCore.OTL_FeatureTag>(); // FiraGO takes ":" for an accent and hangs it on a digit
            self.words.rectTransform.offsetMin = new Vector2(80, 8); self.words.rectTransform.offsetMax = new Vector2(-8, -6); self.Update(); return self;
        }
        /// <summary>The one on the screen's corner; it makes way for the journal when there is one.</summary>
        public static void Hud(LabGame game, RectTransform drawer)
        {
            var self = Make(LabUI.Root, 172); self.hud = (RectTransform)self.transform; self.beside = drawer; self.hud.anchorMin = self.hud.anchorMax = self.hud.pivot = new Vector2(0, 1); self.hud.sizeDelta = new Vector2(172, UiTokens.Icon); self.hud.anchoredPosition = new Vector2(16 + (drawer.gameObject.activeSelf ? UiTokens.Icon + 12 : 0), -14);
            self.gameObject.AddComponent<HudFade>().Initialize(game); self.gameObject.AddComponent<SafeInset>(); Current = self;
        }

        private static void Press()
        {
            var game = LabGame.Instance; if (ScreenFade.Busy || game.Dialogue.IsOpen || DreamScreen.Current != null || GlassMove.Current != null) return; BedWindow.Open();
        }

        private void Update()
        {
            int now = Lab.day * 10000 + Mathf.FloorToInt(Lab.Hour * 6); if (now == shown) return; shown = now; int ten = now % 10000; dial.sprite = DreamArt.Dial(ten / 3); words.text = "<b>" + ten / 6 + ":" + ten % 6 + "0</b>\n<size=70%>დღე " + Lab.day + "</size>";
        }
        private void OnDestroy() { if (Current == this) Current = null; }
    }
}
