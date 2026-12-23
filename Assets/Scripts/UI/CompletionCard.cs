using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// The one card overlay (05 §5.5–5.6): what you did, what it unlocked, and at most two choices. It replaces the
    /// "Mission done" + "New mission" toast pair. The world stays visible behind a 40% dim, never 80%.
    /// </summary>
    public static class CompletionCard
    {
        private static LabWindow open;
        public static bool IsOpen => open != null;
        /// <summary>The card's main line, for checks.</summary>
        public static string Title { get; private set; } = "";

        public static LabWindow Show(string title, string body, string primary, Action onPrimary, string secondary = null, Action onSecondary = null,
            string display = null, string reward = null, Color? accent = null)
        {
            if (open != null) open.Close();
            bool chosen = false;
            var window = LabUI.Window(title, 720, 200);
            window.Card.GetComponent<Image>().color = UiTokens.Enamel;
            window.GetComponent<Image>().color = new Color(UiTokens.Night.r, UiTokens.Night.g, UiTokens.Night.b, 0.4f);
            window.Card.Find("სათაური").gameObject.SetActive(false);
            var stack = window.Card.GetComponent<VerticalLayoutGroup>();
            stack.padding = new RectOffset(36, 36, 30, 30);
            window.Card.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            Title = display ?? title;
            Add(window.Body, title, UiTokens.Title, accent ?? UiTokens.Ink, true);
            if (display != null) Add(window.Body, display, UiTokens.Display, UiTokens.Ink, true);
            if (!string.IsNullOrEmpty(body)) Add(window.Body, body, UiTokens.Body, UiTokens.Ink, false);
            if (reward != null) Add(window.Body, reward, UiTokens.Title, new Color32(176, 122, 30, 255), true);
            var row = LabUI.Row(window.Body, "არჩევანი", 16);
            row.childAlignment = TextAnchor.MiddleCenter;
            LabUI.Size(row.gameObject, 96);
            void Pick(Action act) { if (chosen) return; chosen = true; window.Close(); act?.Invoke(); }
            var main = LabUI.Button(row.transform, primary, () => Pick(onPrimary), UiTokens.Primary);
            main.GetComponent<Image>().color = UiTokens.Brass;
            Label(main, UiTokens.Ink);
            LabUI.Size(main.gameObject, UiTokens.Primary, 280, 0);
            if (secondary != null)
            {
                var other = LabUI.Secondary(row.transform, secondary, () => Pick(onSecondary), 72);
                other.GetComponent<Image>().color = UiTokens.Paper;
                Label(other, UiTokens.Ink);
                LabUI.Size(other.gameObject, 72, 260, 0);
            }
            // Android back / Escape counts as the quiet choice.
            window.Closed += () => { if (open == window) open = null; if (!chosen) { chosen = true; (onSecondary ?? onPrimary)?.Invoke(); } };
            open = window;
            AudioManager.Instance?.Milestone();
            return window;
        }

        /// <summary>The same card as a bottom sheet (05 §5.8, ≤ 45% of the height): small choices such as a purchase confirm.</summary>
        public static LabWindow Sheet(string title, string body, string primary, Action onPrimary, string secondary = null, Action onSecondary = null)
        {
            var window = Show(title, body, primary, onPrimary, secondary, onSecondary);
            window.Docked = true;
            var card = window.Card;
            card.anchorMin = Vector2.zero; card.anchorMax = new Vector2(1, 0); card.pivot = new Vector2(0.5f, 0);
            card.sizeDelta = new Vector2(-48, card.sizeDelta.y);
            card.gameObject.AddComponent<SafeInset>();
            return window;
        }

        /// <summary>The discovery card: the name big, the formula and one line, the coins it paid.</summary>
        /// <param name="picture">The result's colour in a flask (05 §5.5's 360×200 picture); null for none.</param>
        public static LabWindow Discovery(string name, string formula, string line, int coins, Action done, Color? picture = null)
        {
            var window = Show("აღმოჩენა!", (string.IsNullOrEmpty(formula) ? "" : formula + "\n") + line, "მშვენიერია!", done, null, null, name,
                coins > 0 ? "+" + coins + " ქიმქოინი" : null, new Color32(176, 122, 30, 255));
            if (picture != null)
            {
                var art = LabUI.Object(window.Body, "სურათი", typeof(Image)).GetComponent<Image>();
                art.sprite = Glassware.Get(GlassShape.Erlenmeyer, picture.Value, 0.6f, 24); art.preserveAspect = true; art.raycastTarget = false;
                LabUI.Size(art.gameObject, 200, 360, 0);
                art.transform.SetSiblingIndex(1); // under "აღმოჩენა!", above the name
            }
            return window;
        }

        /// <summary>Someone's request: what to do and where, and what it gives, each with its own picture and heading. The same card offers it, reminds of it and hands the reward over.</summary>
        /// <param name="task">Null when the work is done and only the reward is left.</param>
        public static LabWindow Request(string title, string task, Sprite taskArt, string reward, Sprite rewardArt, string primary, Action onPrimary, string secondary = null, Action onSecondary = null)
        {
            var window = Show(title, null, primary, onPrimary, secondary, onSecondary);
            void Part(string heading, string text, Sprite art, Color color)
            {
                var card = LabUI.Card(window.Body, heading, color, 12);
                LabUI.Size(card.gameObject, text.Split('\n').Length > 3 ? 168 : 124);
                var row = LabUI.Row(card.transform, "ნაწილი", 20); LabUI.FlexibleHeight(row.gameObject);
                var slot = LabUI.Panel(row.transform, "ჩარჩო", UiTokens.Slate); LabUI.Size(slot.gameObject, 96, 110, 0); // pale glass and gold both read on it
                var icon = LabUI.Object(slot.transform, "სურათი", typeof(Image)).GetComponent<Image>();
                icon.sprite = art; icon.preserveAspect = true; icon.raycastTarget = false; LabUI.Fill(icon.rectTransform, 12);
                var words = LabUI.Text(row.transform, "<size=" + UiTokens.Size(UiTokens.Minimum) + ">" + heading + "</size>\n" + text, UiTokens.Body, UiTokens.Ink);
                words.alignment = TextAlignmentOptions.MidlineLeft;
                words.enableAutoSizing = true; words.fontSizeMin = UiTokens.Minimum; words.fontSizeMax = UiTokens.Size(UiTokens.Body);
                LabUI.Size(words.gameObject, 100, -1, 1);
                card.transform.SetSiblingIndex(window.Body.childCount - 2); // above the buttons
            }
            if (task != null) Part("საქმე", task, taskArt, UiTokens.Paper);
            Part("ჯილდო", reward, rewardArt, UiTokens.LightSage);
            return window;
        }

        /// <summary>The exhibition's ideas: up to 3 options, each with "show me".</summary>
        public static LabWindow Ideas(string title, Exhibit[] ideas, Action<Exhibit> show, Action done, string action = "მაჩვენე")
        {
            var window = Show(title, ideas.Length == 0 ? "ყველაფერი გაკეთებულია — თავისუფლად იკვლიე!" : ideas.Length < 3 ? Benches.Hint : "", // three cards leave no room for a line
                 "კარგი", done);
            window.Card.sizeDelta = new Vector2(1232, window.Card.sizeDelta.y); // full-width cards (05 §5.10)
            var body = window.Body;
            foreach (var idea in ideas)
            {
                var card = LabUI.Card(body, idea.ID, UiTokens.Paper, 16);
                // shortcut: 144 tall, not 160, so three cards and the button fit 720 unscaled.
                LabUI.Size(card.gameObject, 144);
                var row = LabUI.Row(card.transform, "იდეა", 20);
                var icon = LabUI.Icon(row.transform, LabIcon.Flask, Color.white);
                LabUI.Size(icon.gameObject, 88, 88, 0);
                var text = LabUI.Text(row.transform, "<size=" + UiTokens.Size(UiTokens.Title) + "><b>" + idea.Title + "</b></size>\n" + idea.Step(), UiTokens.Body, UiTokens.Ink);
                text.enableAutoSizing = true; text.fontSizeMin = UiTokens.Minimum; text.fontSizeMax = UiTokens.Size(UiTokens.Body);
                LabUI.Size(text.gameObject, 108, -1, 1);
                var pick = idea;
                var button = LabUI.Secondary(row.transform, action, () => { window.Close(); show(pick); }, 72);
                button.GetComponent<Image>().color = UiTokens.Sage;
                Label(button, UiTokens.Ink);
                LabUI.Size(button.gameObject, 72, 180, 0);
                if (idea.IsLocked && action == "დაწყება") LabUI.Lock(button, true, idea.Step());
                card.transform.SetSiblingIndex(body.childCount - 2);
            }
            return window;
        }

        private static void Add(Transform parent, string text, float size, Color color, bool bold)
        {
            var label = LabUI.Text(parent, text, size, color);
            label.alignment = TextAlignmentOptions.Center;
            if (bold) label.fontStyle = FontStyles.Bold;
        }

        private static void Label(Button button, Color color)
        {
            var text = button.GetComponentInChildren<TMP_Text>();
            text.color = color;
            text.fontSizeMin = UiTokens.Minimum; text.fontSizeMax = UiTokens.Label;
        }
    }
}
