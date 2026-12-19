using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>What an exhibition puts on screen (05 §5.16): the skip button, the ID-card flip, the trophy's flight and the credits.</summary>
    public static class ExhibitionScene
    {
        /// <summary>An 88×88 button in the top right corner that stays above the dialogue; destroy it when the scene ends.</summary>
        public static GameObject Skip(Action pressed)
        {
            var button = LabUI.Button(LabUI.Root, "გამოტოვება", pressed, UiTokens.Secondary);
            button.name = "გამოტოვება";
            button.GetComponent<Image>().color = UiTokens.Enamel;
            BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label);
            var r = (RectTransform)button.transform;
            r.anchorMin = r.anchorMax = r.pivot = Vector2.one; r.anchoredPosition = new Vector2(-20, -66); r.sizeDelta = new Vector2(178, UiTokens.Secondary);
            button.gameObject.AddComponent<SafeInset>();
            button.gameObject.AddComponent<OnTop>();
            return button.gameObject;
        }

        private sealed class OnTop : MonoBehaviour
        {
            private void LateUpdate() { if (!ScreenFade.Busy) transform.SetAsLastSibling(); }
        }

        /// <summary>The player's card on the completion card; it flips from the old rank to the new one.</summary>
        public static void FlipRank(LabWindow window, string before, string after)
        {
            var card = LabUI.Panel(window.Body, "ბარათი", UiTokens.LightSage);
            LabUI.Size(card.gameObject, 170);
            card.transform.SetSiblingIndex(1);
            var seal = LabUI.Panel(card.transform, "წოდების ნიშანი", UiTokens.Brass);
            var s = seal.rectTransform; s.anchorMin = s.anchorMax = s.pivot = new Vector2(0, 0.5f); s.anchoredPosition = new Vector2(24, 0); s.sizeDelta = Vector2.one * 92;
            var star = LabUI.Icon(seal.transform, LabIcon.Star, Color.white);
            LabUI.Fill(star.rectTransform, 18);
            var name = LabUI.Text(card.transform, GameSaveManager.Instance.Data.playerName, UiTokens.Body, UiTokens.Ink);
            name.richText = false; name.alignment = TextAlignmentOptions.Center;
            var n = name.rectTransform; n.anchorMin = new Vector2(0, 0.6f); n.anchorMax = Vector2.one; n.offsetMin = new Vector2(120, 0); n.offsetMax = new Vector2(-24, -12);
            var rank = LabUI.Text(card.transform, before, UiTokens.Display, UiTokens.Ink);
            rank.fontStyle = FontStyles.Bold; rank.alignment = TextAlignmentOptions.Center;
            rank.enableAutoSizing = true; rank.fontSizeMin = UiTokens.Minimum; rank.fontSizeMax = UiTokens.Size(UiTokens.Display);
            var k = rank.rectTransform; k.anchorMin = Vector2.zero; k.anchorMax = new Vector2(1, 0.65f); k.offsetMin = new Vector2(120, 12); k.offsetMax = new Vector2(-24, 0);
            if (before == after || Juice.Calm) { rank.text = after; return; }
            window.StartCoroutine(Flip());

            IEnumerator Flip()
            {
                yield return new WaitForSecondsRealtime(0.8f);
                yield return Turn(1, 0);
                rank.text = after;
                yield return Turn(0, 1);
                Juice.Confetti(card.transform);
            }
            IEnumerator Turn(float from, float to)
            {
                for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 0.25f) { card.transform.localScale = new Vector3(Mathf.Lerp(from, to, t), 1, 1); yield return null; }
                card.transform.localScale = new Vector3(to, 1, 1);
            }
        }

        /// <summary>A trophy or a new bench flies from the middle of the screen to the lab key.</summary>
        public static IEnumerator FlyHome(Sprite sprite, Transform to)
        {
            if (Juice.Calm) yield break;
            var art = LabUI.Object(LabUI.Root, "თასი", typeof(Image)).GetComponent<Image>();
            art.sprite = sprite; art.preserveAspect = true; art.raycastTarget = false;
            art.rectTransform.sizeDelta = Vector2.one * 160;
            yield return new WaitForSecondsRealtime(0.5f);
            Vector2 end = LabUI.Root.InverseTransformPoint(to.position);
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 0.7f)
            {
                float k = Mathf.SmoothStep(0, 1, t);
                art.rectTransform.anchoredPosition = Vector2.Lerp(Vector2.zero, end, k) + Vector2.up * Mathf.Sin(k * Mathf.PI) * 90;
                art.transform.localScale = Vector3.one * (1 - 0.6f * k);
                yield return null;
            }
            UnityEngine.Object.Destroy(art.gameObject);
            Juice.Bounce(to);
            AudioManager.Instance?.Coin();
        }

        /// <summary>The credits (03 §3.6): the hall's lit cases, one chapter after another; a tap moves on, the corner button ends them.</summary>
        public static IEnumerator Credits()
        {
            var window = BenchScene.Screen("ტიტრები", out var bar);
            window.CanClose = false; // Android back must not strand the fade
            bar.gameObject.SetActive(false);
            window.Card.GetComponent<Image>().color = Color.clear; // the hall itself is the page
            bool next = false, over = false;
            var tap = window.Card.gameObject.AddComponent<Button>();
            tap.transition = Selectable.Transition.None;
            tap.onClick.AddListener(() => next = true);
            var plate = LabUI.Panel(window.Card, "წარწერა", UiTokens.Worktop);
            plate.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var p = plate.rectTransform; p.anchorMin = Vector2.zero; p.anchorMax = new Vector2(1, 0); p.pivot = new Vector2(0.5f, 0); p.offsetMin = new Vector2(120, 76); p.offsetMax = new Vector2(-120, 226);
            var caption = LabUI.Text(plate.transform, "", UiTokens.Body, UiTokens.Paper);
            caption.alignment = TextAlignmentOptions.Center; LabUI.Fill(caption.rectTransform, 16);
            caption.enableAutoSizing = true; caption.fontSizeMin = UiTokens.Minimum; caption.fontSizeMax = UiTokens.Size(UiTokens.Body);
            plate.gameObject.SetActive(false);
            var skip = Skip(() => over = true);
            var spot = new GameObject("ტიტრების ადგილი").transform;
            var view = Camera.main.GetComponent<ClassroomCamera>();
            ScreenFade.Letterbox(true);
            for (int c = 1; c <= Chapters.Last && !over; c++)
            {
                var pins = Chapters.Pins(c).Select(LabStage.ExhibitName).ToArray();
                if (pins.Length == 0) continue;
                yield return ScreenFade.To(1);
                spot.position = (Vector2)SchoolAreas.Def("exhibition").Origin + LabStage.CasePoint(c, 1) + new Vector2(0, -0.2f);
                view.Focus(spot, Vector2.zero, 5.5f);
                caption.text = "<size=" + UiTokens.Size(UiTokens.Title) + "><b>" + Chapters.GoalTitle(c) + "</b></size>\n" + string.Join("  •  ", pins);
                plate.gameObject.SetActive(true);
                yield return new WaitForSecondsRealtime(0.5f); // the camera arrives in the dark
                yield return ScreenFade.To(0);
                next = false;
                for (float t = 0; t < 3.5f && !next && !over; t += Time.unscaledDeltaTime) yield return null;
            }
            yield return ScreenFade.To(1);
            UnityEngine.Object.Destroy(skip);
            window.CanClose = true; window.Close();
            view.Release();
            UnityEngine.Object.Destroy(spot.gameObject);
            ScreenFade.Letterbox(false);
            yield return ScreenFade.To(0);
        }
    }
}
