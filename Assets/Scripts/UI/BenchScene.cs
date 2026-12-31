using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// The full-screen bench frame shared by the redesign's benches (04 §2): a top bar (← back, the name, tools, 📖),
    /// a big stage, a guess row that appears only when needed, and a sideways tray of ≥ 96 px slots.
    /// It is a LabWindow stretched over the whole screen with no dark backdrop, so the push-in, Back/Escape
    /// and the one-overlay rule keep working.
    /// </summary>
    public sealed class BenchScene
    {
        public LabWindow Window;
        /// <summary>Top bar; callers add tool buttons (Heat) before the book.</summary>
        public RectTransform Tools, Stage, Guesses, Tray, TrayView;
        public TMP_Text Headline, Detail;
        public Button Book;
        /// <summary>The ← button, for a hint that leads away from the bench.</summary>
        public RectTransform Back;

        /// <summary>A full-screen page with a top bar (← and the name); returns the window and the bar's free row.</summary>
        public static LabWindow Screen(string title, out RectTransform bar)
        {
            var window = LabUI.Window(title, 1280, 720);
            window.GetComponent<Image>().color = Color.clear; // no backdrop: the page replaces the world
            window.EnterSeconds = 0.25f; window.Spring = false;
            var card = window.Card;
            card.anchorMin = Vector2.zero; card.anchorMax = Vector2.one; card.sizeDelta = Vector2.zero;
            card.GetComponent<Image>().color = UiTokens.Enamel;
            card.Find("სათაური").gameObject.SetActive(false);
            var stack = card.GetComponent<VerticalLayoutGroup>();
            stack.padding = new RectOffset(20, 20, 14, 14); stack.spacing = 8;
            card.gameObject.AddComponent<BenchSafePadding>().Apply();
            var top = LabUI.Row(window.Body, "ზედა ზოლი", 12);
            top.childAlignment = TextAnchor.MiddleLeft;
            LabUI.Size(top.gameObject, UiTokens.Icon);
            var back = LabUI.Button(top.transform, "←", window.Close, UiTokens.Icon);
            back.GetComponent<Image>().color = UiTokens.Paper;
            Ink(back, UiTokens.Title, UiTokens.Title);
            LabUI.Size(back.gameObject, UiTokens.Icon, UiTokens.Icon, 0);
            var name = LabUI.Text(top.transform, title, UiTokens.Title, UiTokens.Ink);
            name.fontStyle = FontStyles.Bold; name.alignment = TextAlignmentOptions.MidlineLeft;
            name.enableAutoSizing = true; name.fontSizeMin = UiTokens.Minimum; name.fontSizeMax = UiTokens.Size(UiTokens.Title); // a crowded top bar
            LabUI.Size(name.gameObject, UiTokens.Icon, -1, 1);
            bar = (RectTransform)top.transform;
            return window;
        }

        /// <param name="chip">The model chip (04 §2): a small tag on the stage; tapping it opens <paramref name="chipWhy"/> as one card.</param>
        public static BenchScene Open(string title, Action book, string chip = null, string chipWhy = null)
        {
            var scene = new BenchScene();
            var window = Screen(title, out var bar);
            window.PushIn();
            scene.Window = window; scene.Back = (RectTransform)bar.GetComponentInChildren<Button>().transform;
            var top = bar;
            var tools = LabUI.Row(top, "ხელსაწყოები", 12);
            LabUI.Size(tools.gameObject, UiTokens.Icon, -1, 0);
            scene.Tools = (RectTransform)tools.transform;
            if (book != null)
            {
                scene.Book = LabUI.Button(top, "წიგნი", book, UiTokens.Icon);
                scene.Book.GetComponent<Image>().color = new Color32(120, 86, 160, 255);
                Ink(scene.Book, UiTokens.Label, UiTokens.Title, Color.white);
                LabUI.Size(scene.Book.gameObject, UiTokens.Icon, 200, 0);
            }

            var gear = LabUI.Button(top, "", JournalHub.Settings, UiTokens.Icon);
            gear.GetComponent<Image>().color = UiTokens.Paper;
            LabUI.Size(gear.gameObject, UiTokens.Icon, UiTokens.Icon, 0);
            var cog = LabUI.Icon(gear.transform, LabIcon.Gear, Color.white);
            LabUI.Fill(cog.rectTransform, 20);

            // The stage: about 60% of the screen, "virtual experiment" in one corner and the model chip in the other.
            var stage = LabUI.Panel(window.Body, "სცენა", UiTokens.Slate);
            stage.sprite = null;
            LabUI.FlexibleHeight(stage.gameObject);
            scene.Stage = stage.rectTransform;
            var virtualLabel = LabUI.Text(stage.transform, "ვირტუალური ცდა", UiTokens.Minimum, RoomArt.Cream);
            var v = virtualLabel.rectTransform; v.anchorMin = v.anchorMax = v.pivot = Vector2.zero; v.anchoredPosition = new Vector2(16, 10); v.sizeDelta = new Vector2(220, 30);
            stage.raycastTarget = true; // things are dropped on it
            if (chip != null) scene.Chip(chip, chipWhy);

            // One line for what happened, one for why.
            var result = LabUI.Column(window.Body, "შედეგი", 2);
            LabUI.Size(result.gameObject, 70);
            scene.Headline = LabUI.Text(result.transform, "", UiTokens.Body, LabUI.Green);
            scene.Headline.fontStyle = FontStyles.Bold; scene.Headline.alignment = TextAlignmentOptions.Center;
            Shrink(scene.Headline, UiTokens.Body); LabUI.Size(scene.Headline.gameObject, 32);
            scene.Detail = LabUI.Text(result.transform, "", UiTokens.Minimum, UiTokens.Ink);
            scene.Detail.alignment = TextAlignmentOptions.Center;
            Shrink(scene.Detail, UiTokens.Label); LabUI.Size(scene.Detail.gameObject, 36);

            // The guess row (96 tall) lies over the stage's lower edge and shows only when the bench asks, so the stage keeps its height.
            var guesses = LabUI.Row(stage.transform, "ვარაუდები", 10);
            guesses.childForceExpandWidth = true;
            var g = (RectTransform)guesses.transform;
            g.anchorMin = Vector2.zero; g.anchorMax = new Vector2(1, 0); g.pivot = new Vector2(0.5f, 0);
            g.offsetMin = new Vector2(10, 8); g.offsetMax = new Vector2(-10, 8 + UiTokens.Primary);
            scene.Guesses = g;
            guesses.gameObject.AddComponent<CanvasGroup>();
            scene.ShowGuesses(false);

            // The tray: slots scroll sideways.
            var view = LabUI.Object(window.Body, "უჯრა", typeof(Image), typeof(ScrollRect), typeof(RectMask2D));
            var traySkin = view.GetComponent<Image>();
            traySkin.sprite = LabUI.Frame();
            traySkin.type = Image.Type.Sliced;
            traySkin.pixelsPerUnitMultiplier = 1 / LabUI.PixelScale;
            traySkin.color = new Color32(192, 157, 107, 255);
            LabUI.Size(view, 128);
            var content = LabUI.Row(view.transform, "ქილები", 10);
            content.padding = new RectOffset(10, 10, 8, 8);
            content.childForceExpandWidth = false;
            var rect = (RectTransform)content.transform;
            rect.anchorMin = Vector2.zero; rect.anchorMax = new Vector2(0, 1); rect.pivot = new Vector2(0, 0.5f); rect.sizeDelta = Vector2.zero;
            content.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = view.GetComponent<ScrollRect>();
            scroll.content = rect; scroll.horizontal = true; scroll.vertical = false; scroll.viewport = (RectTransform)view.transform;
            scene.Tray = rect;
            scene.TrayView = (RectTransform)view.transform;
            return scene;
        }

        public bool GuessesShown => Guesses.GetComponent<CanvasGroup>().alpha > 0;
        public void ShowGuesses(bool show)
        {
            var group = Guesses.GetComponent<CanvasGroup>();
            group.alpha = show ? 1 : 0; group.interactable = group.blocksRaycasts = show;
            if (show) Guesses.SetAsLastSibling();
        }

        /// <summary>The model chip: a small tag on the stage; tapping it opens one card.</summary>
        public Button Chip(string chip, string why)
        {
            var tag = LabUI.Button(Stage, chip, () => CompletionCard.Show(chip, why, "გასაგებია", null), UiTokens.Secondary);
            tag.GetComponent<Image>().color = UiTokens.Worktop; // pale words need a dark tag
            Ink(tag, UiTokens.Minimum, UiTokens.Minimum, UiTokens.Paper);
            var r = (RectTransform)tag.transform; r.anchorMin = r.anchorMax = r.pivot = Vector2.one; r.anchoredPosition = new Vector2(-12, -10); r.sizeDelta = new Vector2(340, UiTokens.Secondary);
            return tag;
        }

        /// <summary>How big the reaction strip (760×260) plays: up to 2× (04 §2), as far as the stage has room.</summary>
        public float StripScale => Mathf.Clamp(Mathf.Min(Stage.rect.height / 260f, Stage.rect.width / 760f), 1.01f, 2f);

        /// <summary>A tool button in the top bar (e.g. Heat); <paramref name="on"/> paints it as switched on.</summary>
        private static int Shown(Transform row) { int n = 0; foreach (Transform child in row) if (child.gameObject.activeSelf) n++; return n; }
        public Button Tool(string label, Action pressed, bool on)
        {
            var button = LabUI.Button(Tools, label, pressed, UiTokens.Icon);
            button.GetComponent<Image>().color = on ? UiTokens.Sage : UiTokens.Paper; LabUI.Pick(button, on);
            Ink(button, UiTokens.Minimum, UiTokens.Label);
            LabUI.Size(button.gameObject, UiTokens.Icon, 162, 0);
            Tools.GetComponent<LayoutElement>().minWidth = Shown(Tools) * 174 - 12; // the name gives way, never the buttons
            return button;
        }

        public static void Ink(Button button, float min, float max, Color? color = null)
        {
            var text = button.GetComponentInChildren<TMP_Text>();
            text.color = color ?? UiTokens.Ink; text.fontStyle = FontStyles.Bold;
            text.enableAutoSizing = true; text.fontSizeMin = min; text.fontSizeMax = max;
        }

        private static void Shrink(TMP_Text text, float max) { text.enableAutoSizing = true; text.fontSizeMin = UiTokens.Minimum; text.fontSizeMax = max; }
    }

    /// <summary>Keeps full-screen bench artwork and controls inside the same safe area.</summary>
    internal sealed class BenchSafePadding : MonoBehaviour
    {
        private VerticalLayoutGroup layout;
        private Canvas canvas;
        private Vector2 previousScreen;
        private Rect previousArea;
        private float previousScale;

        private void Update() => Apply();

        public void Apply()
        {
            if (layout == null) layout = GetComponent<VerticalLayoutGroup>();
            if (canvas == null) canvas = GetComponentInParent<Canvas>().rootCanvas;
            var screen = SafeInset.ScreenSize;
            var area = SafeInset.Area;
            float scale = Mathf.Max(0.01f, canvas.scaleFactor);
            if (screen == previousScreen && area == previousArea && Mathf.Approximately(scale, previousScale)) return;
            previousScreen = screen; previousArea = area; previousScale = scale;
            layout.padding = new RectOffset(
                Mathf.Max(20, Mathf.CeilToInt(area.xMin / scale)),
                Mathf.Max(20, Mathf.CeilToInt((screen.x - area.xMax) / scale)),
                Mathf.Max(14, Mathf.CeilToInt((screen.y - area.yMax) / scale)),
                Mathf.Max(14, Mathf.CeilToInt(area.yMin / scale)));
        }
    }
}
