using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// The pinned plan on screen, in the lab and at school: its next action and place. Tapping it chooses, changes or takes
    /// it down. Without a plan it is a small tab, and nothing asks for one.
    /// </summary>
    public sealed class PlanNote : MonoBehaviour
    {
        private const float DoneSeconds = 4;
        private LabGame game;
        private RectTransform card;
        private TMP_Text words;
        private float doneUntil;
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        /// <summary>The plan's next step is out at school: the lab's door glows.</summary>
        public static bool Out => Lab.plan.Next(Lab).school;

        public void Initialize(LabGame lab)
        {
            game = lab;
            var button = LabUI.Button(LabUI.Root, "", Choose, UiTokens.Secondary);
            button.name = "ჩემი გეგმა"; button.GetComponent<Image>().color = UiTokens.Paper;
            card = (RectTransform)button.transform;
            card.SetAsFirstSibling(); // under every window
            card.anchorMin = card.anchorMax = card.pivot = Vector2.one; card.anchoredPosition = new Vector2(-16, -96); // under the coins; the left corner would cover the lab door on a 16:9 screen
            button.gameObject.AddComponent<HudFade>().Initialize(game);
            button.gameObject.AddComponent<SafeInset>();
            words = button.GetComponentInChildren<TMP_Text>();
            words.color = UiTokens.Ink; words.fontStyle = FontStyles.Normal; words.fontSizeMin = UiTokens.Minimum - 2;
            Update();
        }

        private void Update()
        {
            var plan = Lab.plan;
            if (plan.Done(Lab, game.Personal.Inside ? "" : game.Areas.Current))
            {
                Write(plan.Title, "გამოვიდა!");
                doneUntil = Time.unscaledTime + DoneSeconds;
                plan.kind = SaltPlan.Kind.None; GameSaveManager.Instance.Commit();
                Juice.Bounce(card);
            }
            bool told = Time.unscaledTime < doneUntil;
            bool show = !LabUI.AnyOpen && !game.Dialogue.IsOpen && !ScreenFade.Busy && (told || plan.kind != SaltPlan.Kind.None || SaltPlan.Offers(Lab).Count > 0);
            if (card.gameObject.activeSelf != show) card.gameObject.SetActive(show);
            if (!show || told) return;
            if (plan.kind == SaltPlan.Kind.None) { Write("ჩემი გეგმა", null); return; }
            Write(plan.Title, plan.Next(Lab).text);
        }

        private void Write(string title, string step)
        {
            string text = "<b>" + title + "</b>" + (step == null ? "" : "\n" + step);
            if (words.text == text) return;
            words.text = text;
            card.sizeDelta = new Vector2(step == null ? 150 : 212, step == null ? 60 : 168);
        }

        private void OnDestroy() { if (card != null) Destroy(card.gameObject); }

        private void Choose()
        {
            doneUntil = 0;
            var window = LabUI.Window("რას გავაგრძელებ?", 900, 800);
            window.Card.GetComponent<Image>().color = UiTokens.Enamel;
            foreach (var offer in SaltPlan.Offers(Lab))
            {
                var kind = offer.kind; bool pinned = Lab.plan.kind == kind; var plan = pinned ? Lab.plan : offer;
                var button = LabUI.Button(window.Body, "<b>" + plan.Title + "</b>" + (pinned ? " (დამაგრებულია)" : "") + "\n" + plan.Next(Lab).text, () => Pin(window, kind), 84);
                button.name = "გეგმა " + kind;
                button.GetComponent<Image>().color = pinned ? UiTokens.Brass : UiTokens.Paper; LabUI.Pick(button, pinned);
                BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label);
                button.GetComponentInChildren<TMP_Text>().fontStyle = FontStyles.Normal;
            }
            if (Lab.plan.kind == SaltPlan.Kind.None) return;
            var off = LabUI.Secondary(window.Body, "მოვხსნი", () => Pin(window, SaltPlan.Kind.None), UiTokens.Secondary);
            BenchScene.Ink(off, UiTokens.Minimum, UiTokens.Label);
        }

        private static void Pin(LabWindow window, SaltPlan.Kind kind)
        {
            if (kind != Lab.plan.kind) Lab.plan.Pin(kind, Lab);
            GameSaveManager.Instance.Commit(); window.Close();
        }
    }
}
