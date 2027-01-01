using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>Moving the plain tables in the room itself: drag one, it goes by half steps and is red where it cannot stay.</summary>
    public sealed class GlassMove : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public static GlassMove Current { get; private set; }
        private static GlassLab Lab => GameSaveManager.Instance.Data.plain;
        private static GlassRoom Room => GlassRoom.Instance;
        private const float Bar = 90, Low = 76;
        private TMP_Text words;
        private Transform centre;
        private int held = -1;
        private Vector2 grip, at;
        public string Words => words.text;

        public static void Open()
        {
            if (!GlassRoom.Inside || Current != null) return;
            var window = BenchScene.Screen("მაგიდის გადადგმა", out _); window.Card.GetComponent<Image>().color = Color.clear;
            var floor = LabUI.Panel(window.Card, "იატაკი", Color.clear); floor.sprite = null; floor.raycastTarget = true; floor.gameObject.AddComponent<LayoutElement>().ignoreLayout = true; LabUI.Fill(floor.rectTransform); floor.transform.SetAsFirstSibling();
            var self = floor.gameObject.AddComponent<GlassMove>(); Current = self; self.Build(window);
        }

        private void Build(LabWindow window)
        {
            Strip(window, 1, Bar); var low = Strip(window, 0, Low); words = LabUI.Text(low, "", UiTokens.Label, UiTokens.Ink); words.alignment = TextAlignmentOptions.Center; words.fontStyle = FontStyles.Bold; LabUI.Fill(words.rectTransform, 8); Say(true);
            var view = Camera.main; var camera = view.GetComponent<ClassroomCamera>(); centre = new GameObject("გადადგმის ცენტრი").transform; var middle = Room.World(new Vector2(GlassRoom.Extra / 2, 0.7f)); centre.position = middle;
            camera.SetRoom(middle - Vector2.one * 80, middle + Vector2.one * 80, true); // the strips cover the edges, so the picture may leave the room
            float half = Mathf.Max(5.1f * 720 / (720 - Bar - Low), (GlassLab.HalfWidth + GlassRoom.Extra / 2 + 0.6f) / view.aspect); camera.Focus(centre, new Vector2(0, half * (Bar - Low) / 720), Mathf.Max(648f, 1152f / view.aspect) / (32f * half));
            window.Closed += () =>
            {
                if (held >= 0) Drop(); Current = null; Destroy(centre.gameObject); camera.Release(); Room.StepOut(); Physics2D.SyncTransforms(); LabGame.Instance.Areas.Limit(GlassRoom.Area); GameSaveManager.Instance.Commit();
            };
        }
        private static Transform Strip(LabWindow window, float edge, float height)
        {
            var strip = LabUI.Panel(window.Card, "ზოლი", new Color32(0xE9, 0xDF, 0xC4, 255)); strip.raycastTarget = true; strip.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var r = strip.rectTransform; r.anchorMin = new Vector2(0, edge); r.anchorMax = new Vector2(1, edge); r.pivot = new Vector2(0.5f, edge); r.sizeDelta = new Vector2(0, height); r.anchoredPosition = Vector2.zero; strip.transform.SetSiblingIndex(1); return strip.transform;
        }
        private void Say(bool good) => words.text = good ? "მაგიდა თითით გაასრიალე, სადაც გინდა." : "აქ ვერ დადგება: გზა ან ადგილი დაკავებულია.";

        private static Vector2 Finger(PointerEventData e) => Room.Local(Camera.main.ScreenToWorldPoint(e.position));
        public void OnPointerDown(PointerEventData e)
        {
            var p = Finger(e); held = -1; for (int i = 0; i < Lab.stands.Count; i++) { var d = p - new Vector2(Lab.stands[i].x, Lab.stands[i].y); if (Mathf.Abs(d.x) < Lab.Span(i) / 2 + 0.3f && d.y > -0.4f && d.y < 2.2f) held = i; }
            if (held < 0) return; at = new Vector2(Lab.stands[held].x, Lab.stands[held].y); grip = at - p;
        }
        public void OnDrag(PointerEventData e)
        {
            if (held < 0) return; var to = GlassLab.Snap(Finger(e) + grip); to = new Vector2(Mathf.Clamp(to.x, -4.5f, GlassRoom.Extra > 0 ? 12.5f : 4.5f), Mathf.Clamp(to.y, -2.5f, 2.5f)); if (to == at) return; at = to; bool good = Lab.Free(held, at); Room.Place(held, at, good); Say(good);
            if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Ratchet(good ? 1 : 0.7f);
        }
        public void OnPointerUp(PointerEventData e) { if (held >= 0) Drop(); }
        private void Drop()
        {
            var s = Lab.stands[held]; if (Lab.Free(held, at)) { Lab.moved |= at != new Vector2(s.x, s.y); s.x = at.x; s.y = at.y; GameSaveManager.Instance.Commit(); if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.SetDown(0.7f); }
            Room.Place(held, new Vector2(s.x, s.y), true); held = -1; Say(true);
        }
    }
}
