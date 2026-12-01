using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    internal static class Ui
    {
        public static void Clear(Transform root) { foreach (Transform child in root) { child.gameObject.SetActive(false); UnityEngine.Object.Destroy(child.gameObject); } }
        public static TMP_Text Line(Transform parent, string text, float size, Color color, float height, bool bold = false)
        {
            var label = LabUI.Text(parent, text, size, color);
            if (bold) label.fontStyle = FontStyles.Bold;
            label.enableAutoSizing = true; label.fontSizeMin = Mathf.Min(12, size); label.fontSizeMax = size;
            LabUI.Size(label.gameObject, height);
            return label;
        }
        public static Button Tab(Transform parent, string text, bool active, Action pressed)
        {
            var button = active ? LabUI.Button(parent, text, pressed, 40) : LabUI.Secondary(parent, text, pressed, 40);
            LabUI.Size(button.gameObject, 40, -1, 1);
            return button;
        }
    }

    // =====================================================================
    /// <summary>Research board: accept projects, see every stage and push the current one forward.</summary>
    public sealed class ResearchUI : MonoBehaviour
    {
        private LabGame game;
        private LabWindow window;
        private string selected;
        private TMP_Text status;
        public bool IsOpen => window != null;
        public void Initialize(LabGame lab) => game = lab;
        public void Toggle() { if (window != null) window.Close(); else Open(); }

        public void Open(string project = null)
        {
            if (project != null) selected = project;
            selected ??= ResearchProjects.Active.FirstOrDefault()?.id ?? ResearchProjects.All[0].ID;
            if (window == null)
            {
                window = LabUI.Window("კვლევების დაფა", 1120, 650);
                window.Closed = () => window = null;
            }
            Render();
        }

        private static readonly Color Ink = new Color32(70, 48, 34, 255);

        /// <summary>One project in the index: its flask (a dark silhouette while locked), title, status and progress.</summary>
        private void IndexEntry(Transform parent, ResearchProject project)
        {
            var state = ResearchProjects.State(project.ID);
            bool unlocked = ResearchProjects.Unlocked(project), active = state != null && !state.completed;
            string tag = !unlocked ? "დაკეტილია • " + LabProgress.ReputationTitles[project.ReputationLevel] : state == null ? "ახალი" : active ? "მიმდინარე • " + (state.stage + 1) + "/" + project.Stages.Length : "დასრულებულია ×" + state.timesCompleted;
            var id = project.ID;
            var button = LabUI.Button(parent, "", () => { selected = id; Render(); }, 70);
            button.GetComponent<Image>().color = selected == id ? Color.Lerp(project.Color, Color.white, 0.45f) : unlocked ? LabUI.Paper : new Color32(214, 210, 196, 255);
            var label = button.GetComponentInChildren<TMP_Text>(); label.gameObject.SetActive(false);
            var flask = UIArt.Picture(button.transform, "კოლბა", Glassware.Get(Glassware.ShapeFor(project.ID), project.Color, active ? 0.6f : 0.4f), new Vector2(40, 50), unlocked ? Color.white : new Color(0.25f, 0.3f, 0.28f, 0.55f));
            flask.rectTransform.anchorMin = flask.rectTransform.anchorMax = new Vector2(0, 0.55f); flask.rectTransform.anchoredPosition = new Vector2(30, 0);
            var text = LabUI.Text(button.transform, "<b>" + project.Title + "</b>\n<size=13>" + tag + "</size>", 16, unlocked ? Ink : LabUI.Muted);
            text.enableAutoSizing = true; text.fontSizeMin = 10; text.fontSizeMax = 16;
            LabUI.Fill(text.rectTransform, 6); text.rectTransform.offsetMin = new Vector2(58, 14);
            if (active)
            {
                var bar = LabUI.Progress(button.transform, state.stage / (float)project.Stages.Length, project.Color, 6);
                var r = bar.transform.parent.GetComponent<RectTransform>(); r.anchorMin = new Vector2(0, 0); r.anchorMax = new Vector2(1, 0); r.pivot = new Vector2(0.5f, 0);
                r.offsetMin = new Vector2(58, 12); r.offsetMax = new Vector2(-10, 18);
            }
        }

        /// <summary>The stage list as a checklist: ticked, current (coral arrow) or still to come.</summary>
        private static void StageLine(Transform parent, ProjectStage stage, int index, bool done, bool current)
        {
            var row = LabUI.Row(parent, "ეტაპი", 10); LabUI.Size(row.gameObject, 34);
            var box = LabUI.Panel(row.transform, "ნიშანი", done ? LabUI.Mint : current ? LabUI.Coral : new Color32(236, 228, 206, 255));
            LabUI.Size(box.gameObject, 26, 26, 0);
            if (done) LabUI.Fill(LabUI.Icon(box.transform, LabIcon.Check, Color.white).rectTransform, 3);
            else { var n = LabUI.Text(box.transform, current ? "→" : (index + 1).ToString(), 15, current ? Color.white : LabUI.Muted); n.alignment = TextAlignmentOptions.Center; n.fontStyle = FontStyles.Bold; LabUI.Fill(n.rectTransform); }
            var text = LabUI.Text(row.transform, "<b>" + stage.Title + "</b>  <size=13>" + stage.Text + "</size>", 15, done ? LabUI.Muted : current ? Ink : new Color32(110, 96, 84, 255));
            if (done) text.text = "<s>" + text.text + "</s>";
            text.enableAutoSizing = true; text.fontSizeMin = 10; text.fontSizeMax = 15;
            LabUI.Size(text.gameObject, 34, -1, 1);
        }

        private void Render()
        {
            Ui.Clear(window.Body);
            var split = LabUI.Row(window.Body, "კვლევები", 18); LabUI.FlexibleHeight(split.gameObject);
            split.childControlHeight = true; split.childForceExpandHeight = true;
            // Left: the journal's index of projects, like a leather cover with tabs.
            var list = LabUI.Card(split.transform, "პროექტები", UIArt.Walnut, 12); LabUI.Size(list.gameObject, 480, 330, 0);
            Ui.Line(list.transform, "პროექტების სარჩევი", 19, LabUI.Paper, 28, true);
            var scroll = LabUI.Scroll(list.transform);
            foreach (var project in ResearchProjects.All) IndexEntry(scroll, project);
            // Right: the open page of the journal.
            var page = UIArt.Paper(split.transform, "ჟურნალის გვერდი"); LabUI.Size(page.gameObject, 480, -1, 1);
            var detail = page.gameObject.AddComponent<VerticalLayoutGroup>();
            detail.padding = new RectOffset(62, 18, 14, 14); detail.spacing = 6;
            detail.childControlWidth = detail.childControlHeight = true; detail.childForceExpandWidth = true; detail.childForceExpandHeight = false;
            var p = ResearchProjects.Get(selected);
            var s = ResearchProjects.State(selected);
            bool open = ResearchProjects.Unlocked(p);
            var head = LabUI.Row(page.transform, "სათაური", 14); LabUI.Size(head.gameObject, 92);
            var plate = LabUI.Panel(head.transform, "ილუსტრაცია", Color.Lerp(p.Color, Color.white, 0.6f)); LabUI.Size(plate.gameObject, 84, 84, 0);
            var art = UIArt.Picture(plate.transform, "კოლბა", Glassware.Get(Glassware.ShapeFor(p.ID), p.Color, 0.6f), new Vector2(54, 68), open ? Color.white : new Color(0.25f, 0.3f, 0.28f, 0.6f));
            Juice.Bounce(art.transform);
            var words = LabUI.Column(head.transform, "სიტყვები", 2); LabUI.Size(words.gameObject, 92, -1, 1);
            Ui.Line(words.transform, p.Title, 25, Color.Lerp(p.Color, LabUI.Ink, 0.6f), 34, true);
            Ui.Line(words.transform, p.Summary, 15, Ink, 54);
            var chips = LabUI.Row(page.transform, "ჯილდოები", 8); LabUI.Size(chips.gameObject, 34);
            UIArt.Chip(chips.transform, LabIcon.Coin, p.Coins.ToString(), LabUI.Gold);
            UIArt.Chip(chips.transform, LabIcon.Trophy, "+" + p.Reputation, new Color32(240, 214, 170, 255));
            UIArt.Chip(chips.transform, LabIcon.Book, LabProgress.Stars(LabProgress.MasteryLevel("project:" + p.ID)), new Color32(214, 230, 214, 255));
            if (SchoolCalendar.ThemeProject == p.ID) UIArt.Chip(chips.transform, LabIcon.Flame, "თვის თემა", LabUI.Coral);
            // What it needs from the storage room, with how many you have.
            var needs = p.Stages.Where(st => st.Kind == StageKind.Gather && LabProgress.Material(st.Target) != null).ToList();
            if (needs.Count > 0)
            {
                var need = LabUI.Row(page.transform, "მასალები", 8); LabUI.Size(need.gameObject, 34);
                Ui.Line(need.transform, "საჭიროა:", 15, LabUI.Muted, 30).GetComponent<LayoutElement>().preferredWidth = 74;
                foreach (var st in needs)
                {
                    int have = LabProgress.Has(st.Target);
                    UIArt.Chip(need.transform, LabIcon.Flask, LabProgress.Material(st.Target).Name + " " + have + "/" + st.Count, have >= st.Count ? new Color32(200, 236, 210, 255) : new Color32(246, 214, 200, 255));
                }
            }
            var stages = LabUI.Scroll(page.transform);
            for (int i = 0; i < p.Stages.Length; i++)
                StageLine(stages, p.Stages[i], i, s != null && (s.completed || i < s.stage), s != null && !s.completed && i == s.stage);
            // The lab journal: hypothesis, what changed, conclusion.
            if (s != null && s.notes.Count > 0)
            {
                Ui.Line(stages, "ჩანაწერები", 16, Color.Lerp(p.Color, LabUI.Ink, 0.6f), 26, true);
                foreach (string note in s.notes) Ui.Line(stages, "• " + note, 14, Ink, 34);
            }
            status = Ui.Line(detail.transform, "", 16, LabUI.Green, 40);
            var actions = LabUI.Row(detail.transform, "მოქმედებები", 8); LabUI.Size(actions.gameObject, 48);
            if (!ResearchProjects.Unlocked(p))
            {
                status.text = "იხსნება რეპუტაციის დონეზე: " + LabProgress.ReputationTitles[p.ReputationLevel] + ". შეასრულე სხვა პროექტები და დაეხმარე კლასელებს.";
                return;
            }
            if (s == null || s.completed)
            {
                if (s != null) status.text = "დასრულებულია! შედეგი შეგიძლია სამეცნიერო ბაზრობაზე წარადგინო ან ოსტატობისთვის თავიდან ჩაატარო.";
                Button(actions.transform, s == null ? "პროექტის აღება" : "ხელახლა დაწყება", () =>
                {
                    if (ResearchProjects.Accept(p.ID)) { game.HUD.Notify("ახალი კვლევა: " + p.Title); AudioManager.Instance?.Milestone(); }
                    Render();
                });
                return;
            }
            var current = ResearchProjects.Stage(s);
            status.text = ResearchProjects.Requirement(s) + (s.mistakes > 0 ? "  •  შეცდომები: " + s.mistakes + " (ესეც სწავლაა!)" : "");
            switch (current.Kind)
            {
                case StageKind.Gather:
                case StageKind.Equipment:
                case StageKind.Wait:
                    Button(actions.transform, current.Kind == StageKind.Gather ? "მასალის გამოყენება" : current.Kind == StageKind.Equipment ? "შემოწმება" : "შედეგის შემოწმება", () =>
                    {
                        bool ok = ResearchProjects.TryAdvance(s, out var message);
                        Render(); status.text = message; status.color = ok ? LabUI.Green : LabUI.Coral;
                    });
                    // Never a dead end: while the project waits overnight, offer today's order at the mixing bench.
                    if (current.Kind == StageKind.Wait && !ResearchProjects.Ready(s))
                    {
                        status.text += "\nსანამ ელოდები • " + Orders.Objective;
                        Button(actions.transform, "შერევის მაგიდა", () => { window.Close(); game.Lessons.Bench.Open(); }, true);
                    }
                    if (current.Kind == StageKind.Equipment && game.Personal.Inside)
                        Button(actions.transform, "ლაბორატორიის მოწყობა", () => { window.Close(); game.Personal.Workshop.Open(); }, true);
                    break;
                case StageKind.Experiment:
                    Button(actions.transform, "ცდის დაწყება", () =>
                    {
                        if (!game.Personal.Inside) { status.text = "ცდა შენს პირად ლაბორატორიაში ჩაატარე: ზედა კარი კლასში."; status.color = LabUI.Coral; return; }
                        window.Close(); game.Lessons.Tables.Open(LabKits.For(current.Target), p.ID);
                    });
                    break;
                case StageKind.Predict:
                case StageKind.Vary:
                    Ui.Line(detail.transform, current.Text, 16, LabUI.Ink, 30, true);
                    for (int i = 0; i < current.Options.Length; i++)
                    {
                        int option = i;
                        var pick = LabUI.Secondary(detail.transform, current.Options[i], () =>
                        {
                            ResearchProjects.Choose(s, option);
                            Render();
                            status.text = current.Kind == StageKind.Predict ? "ჰიპოთეზა ჩაწერილია! ახლა ცდით შეამოწმე."
                                : current.Results[option] + "\nმხოლოდ ერთი რამ შეიცვალა, ამიტომ ვიცით, რამ გამოიწვია განსხვავება.";
                            status.color = LabUI.Green;
                            AudioManager.Instance?.Correct();
                        }, 38);
                        LabUI.Size(pick.gameObject, 38);
                    }
                    break;
                case StageKind.Observe:
                    string hypothesis = ResearchProjects.PredictionLine(s);
                    if (hypothesis != "") Ui.Line(detail.transform, hypothesis, 15, LabUI.Muted, 30);
                    Ui.Line(detail.transform, current.Text, 16, LabUI.Ink, 30, true);
                    for (int i = 0; i < current.Options.Length; i++)
                    {
                        int option = i;
                        var answer = LabUI.Secondary(detail.transform, current.Options[i], () =>
                        {
                            bool right = ResearchProjects.Answer(s, option);
                            Render();
                            status.text = (right ? "სწორია! " : "არა ზუსტად, მაგრამ შეცდომა სწავლის ნაწილია. ") + current.Lesson;
                            status.color = right ? LabUI.Green : LabUI.Coral;
                            if (right) AudioManager.Instance?.Correct(); else AudioManager.Instance?.Wrong();
                        }, 38);
                        LabUI.Size(answer.gameObject, 38);
                    }
                    break;
                case StageKind.Submit:
                    status.text = "მზადაა! წაიღე შედეგი მასწავლებელთან ან გამოფენის დარბაზის ბაზრობის სტენდთან.";
                    break;
            }
        }

        private static void Button(Transform parent, string text, Action pressed, bool secondary = false)
        {
            var button = secondary ? LabUI.Secondary(parent, text, pressed, 46) : LabUI.Button(parent, text, pressed, 46);
            LabUI.Size(button.gameObject, 46, -1, 1);
        }
    }

    // =====================================================================
    /// <summary>Collections, materials and long-term progress in one journal.</summary>
    public sealed class CollectionUI : MonoBehaviour
    {
        private LabGame game;
        private LabWindow window;
        private string tab = "Reaction";
        public bool IsOpen => window != null;
        public void Initialize(LabGame lab) => game = lab;
        public void Toggle() { if (window != null) window.Close(); else Open(CollectionKind.Reaction); }

        /// <summary>Ribbon tabs down the book's left edge: id, label and ribbon colour.</summary>
        private static readonly (string id, string name, Color32 color)[] Tabs =
        {
            ("Reaction", "რეაქციები", new Color32(236, 168, 92, 255)), ("Mineral", "მინერალები", new Color32(120, 186, 230, 255)),
            ("Sample", "ნიმუშები", new Color32(132, 200, 150, 255)), ("Fact", "ფაქტები", new Color32(232, 202, 110, 255)),
            ("Photo", "ფოტოები", new Color32(196, 158, 222, 255)), ("Badge", "ნიშნები", new Color32(240, 148, 128, 255)),
            ("Award", "ჯილდოები", new Color32(250, 210, 92, 255)), ("Seasonal", "სეზონური", new Color32(140, 208, 208, 255)),
            ("FurnitureSet", "ავეჯი", new Color32(204, 168, 128, 255)), ("materials", "მასალები", new Color32(168, 180, 204, 255)),
            ("progress", "პროგრესი", new Color32(156, 208, 166, 255)),
        };
        private static readonly Color32 Leather = new Color32(112, 72, 48, 255), PageColor = new Color32(246, 236, 212, 255),
            Spine = new Color32(120, 92, 60, 70), InkBrown = new Color32(92, 70, 52, 255), FoundTile = new Color32(186, 228, 192, 255),
            MissingTile = new Color32(70, 100, 78, 255), Frame = new Color32(128, 86, 54, 255);

        private RectTransform leftPage, rightPage, ribbons;
        private readonly Dictionary<string, RibbonSlide> ribbonSlides = new Dictionary<string, RibbonSlide>();
        private CollectionItem shown;
        private static Sprite ring;

        public void Open(CollectionKind kind) => OpenTab(kind.ToString());
        /// <summary>Opens the book on a tab; switching tabs in an open book turns the page.</summary>
        public void OpenTab(string id)
        {
            if (window == null || leftPage == null) { BuildBook(); tab = id; shown = null; Fill(); return; }
            if (id == tab) return;
            tab = id; shown = null;
            foreach (var pair in ribbonSlides) pair.Value.Out = pair.Key == tab; // the ribbon moves at once, the page follows
            StopAllCoroutines();
            StartCoroutine(TurnPage());
        }

        private void BuildBook()
        {
            window = LabUI.Window("კოლექცია", 1180, 680);
            window.Closed = () => { window = null; ribbonSlides.Clear(); };
            var card = window.Card;
            card.GetComponent<Image>().color = Leather;
            card.GetChild(0).gameObject.SetActive(false); // the green title banner: a book needs none
            card.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(18, 34, 30, 26);
            var close = LabUI.Button(card, "×", window.Close, 64);
            close.GetComponent<Image>().color = LabUI.Coral;
            close.gameObject.GetComponent<LayoutElement>().ignoreLayout = true;
            var closeRect = (RectTransform)close.transform;
            closeRect.anchorMin = closeRect.anchorMax = Vector2.one; closeRect.pivot = new Vector2(0.5f, 0.5f);
            closeRect.anchoredPosition = new Vector2(-14, -14); closeRect.sizeDelta = new Vector2(64, 64);
            close.GetComponentInChildren<TMP_Text>().fontSizeMax = 34;

            var spread = LabUI.Row(window.Body, "გაშლილი წიგნი", 0);
            LabUI.FlexibleHeight(spread.gameObject);
            spread.childForceExpandHeight = true;
            ribbons = (RectTransform)LabUI.Column(spread.transform, "ჩანართები", 4).transform;
            LabUI.Size(ribbons.gameObject, -1, 150, 0);
            foreach (var (id, name, color) in Tabs) Ribbon(id, name, color);
            leftPage = Page(spread.transform, "მარცხენა გვერდი", new Vector2(1, 0.5f));
            rightPage = Page(spread.transform, "მარჯვენა გვერდი", new Vector2(0, 0.5f));
        }

        private RectTransform Page(Transform parent, string name, Vector2 pivot)
        {
            var page = LabUI.Panel(parent, name, PageColor);
            LabUI.Size(page.gameObject, -1, 0, 1); // zero preferred width: the two pages split the spread evenly
            var rect = page.rectTransform; rect.pivot = pivot;
            var column = page.gameObject.AddComponent<VerticalLayoutGroup>();
            column.padding = new RectOffset(26, 26, 18, 18); column.spacing = 10;
            column.childControlHeight = column.childControlWidth = true; column.childForceExpandHeight = false; column.childForceExpandWidth = true;
            return rect;
        }

        /// <summary>A soft shadow where a page meets the spine.</summary>
        private static void SpineShade(RectTransform page)
        {
            float side = page.pivot.x;
            var shade = LabUI.Object(page, "ხერხემლის ჩრდილი", typeof(Image)).GetComponent<Image>();
            shade.color = Spine; shade.raycastTarget = false;
            shade.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            shade.rectTransform.anchorMin = new Vector2(side, 0); shade.rectTransform.anchorMax = new Vector2(side, 1);
            shade.rectTransform.pivot = new Vector2(side, 0.5f); shade.rectTransform.sizeDelta = new Vector2(16, 0);
        }

        private void Ribbon(string id, string name, Color color)
        {
            var holder = LabUI.Object(ribbons, name);
            LabUI.Size(holder, 46);
            var button = LabUI.Button(holder.transform, name, () => OpenTab(id), 46);
            button.GetComponent<LayoutElement>().ignoreLayout = true;
            button.GetComponent<Image>().color = color;
            var label = button.GetComponentInChildren<TMP_Text>(); label.fontSizeMin = 11; label.fontSizeMax = 16; label.color = InkBrown;
            var rect = (RectTransform)button.transform;
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(26, 0); rect.offsetMax = new Vector2(10, 0);
            ribbonSlides[id] = button.gameObject.AddComponent<RibbonSlide>();
        }

        /// <summary>Folds both pages to the spine, swaps their content and opens them again.</summary>
        private IEnumerator TurnPage()
        {
            AudioManager.Instance?.Click();
            for (float t = 0; t < 0.13f; t += Time.unscaledDeltaTime) { Squash(1 - Mathf.SmoothStep(0, 1, t / 0.13f)); yield return null; }
            Squash(0);
            Fill();
            for (float t = 0; t < 0.18f; t += Time.unscaledDeltaTime) { Squash(Mathf.SmoothStep(0, 1, t / 0.18f)); yield return null; }
            Squash(1);
        }
        private void Squash(float s)
        {
            if (leftPage == null) return;
            leftPage.localScale = new Vector3(Mathf.Max(0.001f, s), 1, 1);
            rightPage.localScale = new Vector3(Mathf.Max(0.001f, s), 1, 1);
        }

        private List<CollectionItem> ItemsOf(string id)
        {
            if (id == "Reaction")
                return LabProgress.Items(CollectionKind.Reaction).Concat(game.questions.Where(q => q != null).Select(q =>
                    new CollectionItem(CollectionKind.Reaction, "reaction:" + q.questionID, q.equationPrompt.Replace("?", q.correctAnswer), q.CategoryName + " • " + q.hintText, LabUI.Mint))).ToList();
            return LabProgress.Items((CollectionKind)Enum.Parse(typeof(CollectionKind), id)).ToList();
        }

        /// <summary>Draws the current tab: ribbons, the item grid on the left, progress and the display case on the right.</summary>
        private void Fill()
        {
            foreach (var pair in ribbonSlides) pair.Value.Out = pair.Key == tab;
            Ui.Clear(leftPage); Ui.Clear(rightPage);
            SpineShade(leftPage); SpineShade(rightPage);
            var tabInfo = Tabs.First(t => t.id == tab);
            if (tab == "materials" || tab == "progress")
            {
                Ui.Line(leftPage, tabInfo.name, 26, InkBrown, 36, true);
                var list = LabUI.Scroll(leftPage);
                if (tab == "materials") Materials(list); else Progress(list);
                Overview(null);
                return;
            }
            var items = ItemsOf(tab);
            int owned = items.Count(i => LabProgress.Owns(i.ID));
            var header = LabUI.Row(leftPage, "სათაური", 10); LabUI.Size(header.gameObject, 40);
            var title = LabUI.Text(header.transform, "<b>" + tabInfo.name + "</b>", 26, InkBrown); LabUI.Size(title.gameObject, 40, -1, 1);
            var count = LabUI.Text(header.transform, owned + "/" + items.Count, 22, InkBrown); count.alignment = TextAlignmentOptions.Right; LabUI.Size(count.gameObject, 40, 110, 0);
            var scroll = LabUI.Scroll(leftPage);
            var grid = LabUI.Object(scroll, "ბადე", typeof(GridLayoutGroup)).GetComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(86, 86); grid.spacing = new Vector2(10, 10);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount = 4;
            if (items.Count == 0) Ui.Line(scroll, "აქ ჯერ არაფერია.", 17, LabUI.Muted, 30);
            shown ??= items.FirstOrDefault(i => LabProgress.Owns(i.ID));
            foreach (var item in items) Tile(grid.transform, item, LabProgress.Owns(item.ID));
            Overview(items);
        }

        private void Tile(Transform grid, CollectionItem item, bool owned)
        {
            var tile = LabUI.Button(grid, "", () => { shown = item; Fill(); }, 86);
            tile.GetComponent<Image>().color = owned ? FoundTile : MissingTile;
            // Undiscovered things show as silhouettes (medals and glassware) so you can guess what's missing.
            // Every kind has its own shape (medal, glassware, crystal, book), so a locked tile hints at what it is.
            ItemIcon(tile.transform, item, 56, owned);
            if (shown != null && shown.ID == item.ID)
            {
                var mark = LabUI.Object(tile.transform, "არჩეული", typeof(Image)).GetComponent<Image>();
                mark.sprite = LabUI.Ring(); mark.type = Image.Type.Sliced; mark.pixelsPerUnitMultiplier = 1 / LabUI.PixelScale;
                mark.color = LabUI.Coral; mark.raycastTarget = false;
                LabUI.Fill(mark.rectTransform, -4);
            }
        }

        /// <summary>A reaction or sample shows as glassware in its colour; everything else as a coloured medal.</summary>
        private static bool Medal(CollectionItem item) => item.Kind == CollectionKind.Badge || item.Kind == CollectionKind.Award;
        private static Image ItemIcon(Transform parent, CollectionItem item, float size, bool owned = true)
        {
            var image = LabUI.Object(parent, "ხატულა", typeof(Image)).GetComponent<Image>();
            bool glass = item.Kind == CollectionKind.Reaction || item.Kind == CollectionKind.Sample;
            image.sprite = Medal(item) ? (owned ? UIArt.Medal : UIArt.LockedMedal) : glass ? Glassware.Get(Glassware.ShapeFor(item.ID), item.Color, 0.5f)
                : item.Kind == CollectionKind.Mineral ? UIArt.Crystal : item.Kind == CollectionKind.Fact ? LabIcons.Get(LabIcon.Book) : DecorArt.Disc();
            // Locked: a dark silhouette with a hint of the item's own colour.
            var shadow = Color.Lerp(new Color(0.2f, 0.26f, 0.23f), item.Color, 0.22f); shadow.a = 0.6f;
            image.color = Medal(item) ? (owned ? Color.Lerp(Color.white, item.Color, 0.25f) : Color.white) : !owned ? shadow
                : glass || item.Kind == CollectionKind.Fact ? Color.white : Color.Lerp(item.Color, Color.white, 0.2f);
            image.preserveAspect = true; image.raycastTarget = false;
            var rect = image.rectTransform; rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f); rect.sizeDelta = Vector2.one * size;
            return image;
        }

        /// <summary>The right page: overall progress as a ring, counts per shelf and the display case.</summary>
        private void Overview(List<CollectionItem> items)
        {
            var kinds = new[] { "Reaction", "Mineral", "Sample", "Fact", "Award" };
            int all = 0, got = 0;
            var counts = new List<string>();
            foreach (string k in kinds)
            {
                var list = ItemsOf(k);
                int n = list.Count(i => LabProgress.Owns(i.ID));
                all += list.Count; got += n;
                counts.Add(Tabs.First(t => t.id == k).name + "  " + n + "/" + list.Count);
            }
            var pill = LabUI.Pill(rightPage, "კოლექციის პროგრესი", Frame);
            pill.fontStyle = FontStyles.Bold;
            var row = LabUI.Row(rightPage, "პროგრესი", 18); LabUI.Size(row.gameObject, 170);
            var dial = LabUI.Object(row.transform, "რგოლი"); LabUI.Size(dial, 170, 170, 0);
            Ring(dial.transform, 1, new Color32(222, 208, 180, 255));
            Ring(dial.transform, all == 0 ? 0 : (float)got / all, LabUI.Gold);
            var percent = LabUI.Text(dial.transform, "<size=40><b>" + (all == 0 ? 0 : got * 100 / all) + "%</b></size>\n" + got + "/" + all, 22, InkBrown);
            percent.alignment = TextAlignmentOptions.Center; LabUI.Fill(percent.rectTransform);
            var lines = LabUI.Text(row.transform, string.Join("\n", counts), 18, InkBrown);
            lines.alignment = TextAlignmentOptions.Left; lines.lineSpacing = 12; LabUI.Size(lines.gameObject, 170, -1, 1);
            Ui.Line(rightPage, "•••  ვიტრინა  •••", 20, InkBrown, 30, true).alignment = TextAlignmentOptions.Center;
            // The display case: a wooden frame holding the chosen find.
            var frame = LabUI.Panel(rightPage, "ვიტრინა", Frame); LabUI.Size(frame.gameObject, 200);
            var glassPane = LabUI.Panel(frame.transform, "მინა", new Color32(240, 232, 214, 255)); LabUI.Fill(glassPane.rectTransform, 12);
            var item = items != null ? shown : null;
            if (item != null && LabProgress.Owns(item.ID))
            {
                var big = ItemIcon(glassPane.transform, item, 110);
                big.rectTransform.anchoredPosition = new Vector2(0, 14);
                Juice.Bounce(big.transform);
                var name = LabUI.Text(glassPane.transform, "<b>" + item.Name + "</b>", 18, InkBrown);
                name.alignment = TextAlignmentOptions.Bottom; name.enableAutoSizing = true; name.fontSizeMin = 11; name.fontSizeMax = 18;
                LabUI.Fill(name.rectTransform, 8);
                var note = Ui.Line(rightPage, item.Description, 16, InkBrown, 54);
                note.alignment = TextAlignmentOptions.Center;
            }
            else if (item != null)
            {   // Not found yet: its silhouette, and for badges what earns it.
                var ghost = ItemIcon(glassPane.transform, item, 110, false);
                ghost.rectTransform.anchoredPosition = new Vector2(0, 14);
                var name = LabUI.Text(glassPane.transform, "<b>???</b>", 18, InkBrown);
                name.alignment = TextAlignmentOptions.Bottom; LabUI.Fill(name.rectTransform, 8);
                var hint = Ui.Line(rightPage, Medal(item) ? "როგორ მოვიპოვო: " + item.Description : "ჯერ არ გაქვს აღმოჩენილი. განაგრძე ცდები!", 16, LabUI.Muted, 54);
                hint.alignment = TextAlignmentOptions.Center;
            }
            else
            {
                var empty = LabUI.Text(glassPane.transform, items == null ? "აირჩიე თარო მარცხნივ" : "შეეხე აღმოჩენას, რომ აქ გამოჩნდეს", 17, LabUI.Muted);
                empty.alignment = TextAlignmentOptions.Center; LabUI.Fill(empty.rectTransform, 12);
            }
        }

        private static void Ring(Transform parent, float amount, Color color)
        {
            ring ??= PixelArt.Make(64, 64, (x, y) =>
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f));
                return d < 31.5f && d > 24 ? Color.white : Color.clear;
            });
            var image = LabUI.Object(parent, "რკალი", typeof(Image)).GetComponent<Image>();
            image.sprite = ring; image.color = color; image.raycastTarget = false;
            image.type = Image.Type.Filled; image.fillMethod = Image.FillMethod.Radial360; image.fillOrigin = (int)Image.Origin360.Top; image.fillClockwise = true;
            image.fillAmount = amount;
            LabUI.Fill(image.rectTransform);
        }

        /// <summary>A ribbon slides out of the book when its tab is open and tucks back when it isn't.</summary>
        private sealed class RibbonSlide : MonoBehaviour
        {
            public bool Out;
            private float at = -1;
            private void Update()
            {
                float want = Out ? 1 : 0;
                at = at < 0 ? want : Mathf.MoveTowards(at, want, Time.unscaledDeltaTime * 6);
                var rect = (RectTransform)transform;
                float k = Mathf.SmoothStep(0, 1, at);
                rect.offsetMin = new Vector2(Mathf.Lerp(26, 0, k), 0);
                rect.offsetMax = new Vector2(Mathf.Lerp(10, 24, k), 0);
                var label = GetComponentInChildren<TMP_Text>();
                if (label != null) label.fontStyle = Out ? FontStyles.Bold : FontStyles.Normal;
            }
        }

        private static void Card(Transform parent, CollectionItem item, bool owned)
        {
            var card = LabUI.Card(parent, item.Name, owned ? LabUI.Soft : new Color(0.9f, 0.9f, 0.88f), 10);
            var row = LabUI.Row(card.transform, "ჩანაწერი", 12); LabUI.Size(row.gameObject, 48);
            var swatch = LabUI.Panel(row.transform, "ფერი", owned ? item.Color : new Color(0.75f, 0.75f, 0.75f)); LabUI.Size(swatch.gameObject, 40, 40, 0);
            var text = LabUI.Text(row.transform, owned ? "<b>" + item.Name + "</b>\n<size=14>" + item.Description + "</size>" : "<b>???</b>\n<size=14>" + (item.Kind == CollectionKind.Badge || item.Kind == CollectionKind.FurnitureSet ? item.Description : "ჯერ არ გაქვს აღმოჩენილი.") + "</size>", 17, owned ? LabUI.Ink : LabUI.Muted);
            text.enableAutoSizing = true; text.fontSizeMin = 11; text.fontSizeMax = 17;
            LabUI.Size(text.gameObject, 48, -1, 1);
        }

        private void Materials(Transform content)
        {
            Ui.Line(content, "შენი მასალები. მცენარეები სათბურშია, დანარჩენი სათავსოში.", 17, LabUI.Muted, 26);
            foreach (var m in LabProgress.Materials)
                Card(content, new CollectionItem(CollectionKind.Sample, m.ID, m.Name + " × " + LabProgress.Has(m.ID), "წყარო: " + m.Source, m.Color), true);
        }

        private void Progress(Transform content)
        {
            var data = LabProgress.Data;
            Ui.Line(content, "ლაბორატორიის რეპუტაცია: " + LabProgress.ReputationTitle + " (" + data.reputation + ")", 20, LabUI.Green, 30, true);
            LabUI.Progress(content, LabProgress.ReputationProgress, LabUI.Mint, 10);
            int next = LabProgress.ReputationLevel + 1;
            if (next < LabProgress.ReputationSteps.Length)
            {
                var opens = LabProgress.UnlocksAt(next);
                Ui.Line(content, "შემდეგი წოდება „" + LabProgress.ReputationTitles[next] + "“ (" + LabProgress.ReputationSteps[next] + " რეპუტაცია)" +
                    (opens.Count > 0 ? " გახსნის: " + string.Join(", ", opens) + "." : "."), 16, LabUI.Ink, 48);
            }
            Ui.Line(content, "პროექტების ოსტატობა", 18, LabUI.Ink, 28, true);
            foreach (var p in ResearchProjects.All)
                Ui.Line(content, p.Title + ": " + LabProgress.Stars(LabProgress.MasteryLevel("project:" + p.ID)), 15, LabUI.Ink, 22);
            Ui.Line(content, "თემების ოსტატობა", 18, LabUI.Ink, 28, true);
            Ui.Line(content, "თითო თემა ცალკე იზრდება ბოლო 10 პასუხით: გაკვეთილებით, გამოწვევებით და აღმოჩენებით.", 14, LabUI.Muted, 34);
            foreach (var (id, name) in TopicMastery.Topics)
            {
                var record = TopicMastery.Get(id);
                string state = record == null ? "ჯერ არ გივარჯიშია" : LabProgress.Stars(TopicMastery.Level(id)) +
                    (TopicMastery.NeedsReview(id) ? " • გასამეორებელი" : "");
                Ui.Line(content, name + ": " + state, 15, TopicMastery.NeedsReview(id) ? LabUI.Coral : LabUI.Ink, 22);
            }
            Ui.Line(content, "სირთულე: " + TopicMastery.DifficultyNames[(int)TopicMastery.Difficulty], 18, LabUI.Ink, 28, true);
            Ui.Line(content, TopicMastery.DifficultyNotes[(int)TopicMastery.Difficulty], 14, LabUI.Muted, 22);
            var levels = LabUI.Row(content, "სირთულის არჩევა", 8);
            LabUI.Size(levels.gameObject, 48);
            for (int i = 0; i < TopicMastery.DifficultyNames.Length; i++)
            {
                int level = i;
                var choice = (int)TopicMastery.Difficulty == level
                    ? LabUI.Button(levels.transform, TopicMastery.DifficultyNames[level], () => { }, 44)
                    : LabUI.Secondary(levels.transform, TopicMastery.DifficultyNames[level], () =>
                    {
                        GameSaveManager.Instance.Data.difficulty = level; GameSaveManager.Instance.Commit();
                        game.HUD.Notify("სირთულე: " + TopicMastery.DifficultyNames[level] + ". " + TopicMastery.DifficultyNotes[level] + ".");
                        OpenTab("progress");
                    }, 44);
                LabUI.Size(choice.gameObject, 44, -1, 1);
            }
            Ui.Line(content, "აღჭურვილობის ოსტატობა", 18, LabUI.Ink, 28, true);
            foreach (var kit in LabKits.All)
                Ui.Line(content, kit.Title + ": " + LabProgress.Stars(LabProgress.MasteryLevel("equipment:" + kit.ID)), 15, LabUI.Ink, 22);
            Ui.Line(content, "მეგობრობა", 18, LabUI.Ink, 28, true);
            foreach (var c in Classmates.All)
            {
                var state = Classmates.State(c.ID);
                Ui.Line(content, c.Name + " • " + c.Role + ": " + Classmates.FriendshipNames[Classmates.Level(state)] + " (" + state.friendship + ") • ამბავი " + state.story + "/" + c.Story.Length + " • თხოვნები: " + state.requestsDone, 15, LabUI.Ink, 22);
            }
            Ui.Line(content, "სამეცნიერო ბაზრობები", 18, LabUI.Ink, 28, true);
            if (data.fairEntries.Count == 0) Ui.Line(content, "ჯერ არ მიგიღია მონაწილეობა.", 15, LabUI.Muted, 22);
            foreach (var f in data.fairEntries.OrderByDescending(f => f.week).Take(8))
                Ui.Line(content, f.week + ": " + ResearchProjects.Get(f.projectID)?.Title + " • " + f.score + " ქულა • " + f.rank + " ადგილი" + (f.settled ? "" : " (შედეგები კვირის ბოლოს)"), 15, LabUI.Ink, 22);
        }

        // ---------- storage room ----------
        public void OpenStorage()
        {
            if (window != null) window.Close();
            window = LabUI.Window("სათავსო • მასალები", 1000, 620);
            window.Closed = () => window = null;
            RenderStorage();
        }

        private void RenderStorage()
        {
            Ui.Clear(window.Body);
            var data = LabProgress.Data;
            bool picked = data.storagePickupDay == LabProgress.Today;
            Ui.Line(window.Body, picked ? "დღის მასალები უკვე აიღე. დამატებით შეგიძლია იყიდო." : "ქეთევანმა დღის მასალები მოამზადა. აიღე უფასოდ!", 18, LabUI.Green, 30);
            var pickup = LabUI.Button(window.Body, picked ? "ხვალ ახალი მიწოდება იქნება" : "დღის მასალების აღება (3 ნივთი)", () =>
            {
                data.storagePickupDay = LabProgress.Today;
                var pool = LabProgress.Materials.Where(m => m.Price > 0 && m.ID != "sample").ToList();
                var random = new System.Random(LabProgress.Today.GetHashCode());
                var got = Enumerable.Range(0, 3).Select(_ => pool[random.Next(pool.Count)]).ToList();
                foreach (var m in got) LabProgress.Give(m.ID, 1);
                GameSaveManager.Instance.Commit();
                AudioManager.Instance?.Coin();
                game.HUD.Notify("მიიღე: " + string.Join(", ", got.Select(m => m.Name)));
                RenderStorage();
            }, 48);
            pickup.interactable = !picked;
            var content = LabUI.Scroll(window.Body);
            foreach (var m in LabProgress.Materials.Where(m => m.Price > 0))
            {
                var card = LabUI.Card(content, m.Name, LabUI.Soft, 8);
                var row = LabUI.Row(card.transform, m.Name, 10); LabUI.Size(row.gameObject, 40);
                var swatch = LabUI.Panel(row.transform, "ფერი", m.Color); LabUI.Size(swatch.gameObject, 34, 34, 0);
                var text = LabUI.Text(row.transform, m.Name + "  •  გაქვს: " + LabProgress.Has(m.ID), 17); LabUI.Size(text.gameObject, 40, -1, 1);
                var material = m;
                var buy = LabUI.Button(row.transform, material.Price + " ქიმქოინი", () =>
                {
                    if (data.chemCoins < material.Price) { game.HUD.Notify("ქიმქოინები არ გყოფნის."); return; }
                    data.chemCoins -= material.Price; LabProgress.Give(material.ID, 1); GameSaveManager.Instance.Commit();
                    AudioManager.Instance?.Click(); RenderStorage();
                }, 40);
                LabUI.Size(buy.gameObject, 40, 170, 0);
            }
        }

        public void ShowFact(CollectionItem fact)
        {
            if (window != null) window.Close();
            window = LabUI.Window("ახალი ფაქტი", 720, 380);
            window.Closed = () => window = null;
            Ui.Line(window.Body, fact.Name, 28, LabUI.Green, 44, true);
            Ui.Line(window.Body, fact.Description, 21, LabUI.Ink, 140);
            LabUI.Button(window.Body, "კოლექციაში ჩაწერა", () => window.Close(), 48);
        }
    }

    // =====================================================================
    /// <summary>Noticeboard: today's events, small daily tasks, seasonal souvenirs and the science fair.</summary>
    public sealed class JournalUI : MonoBehaviour
    {
        private LabGame game;
        private LabWindow window;
        private float nextCheck;
        public bool IsOpen => window != null;
        public void Initialize(LabGame lab) => game = lab;
        public void Toggle() { if (window != null) window.Close(); else Open(); }

        private void Update()
        {
            if (Time.unscaledTime < nextCheck || GameSaveManager.Instance == null) return;
            nextCheck = Time.unscaledTime + 10;
            var message = ResearchProjects.SettleFairs();
            if (message != null) game.HUD.Notify(message);
        }

        public void Open()
        {
            if (window == null) { window = LabUI.Window("განცხადებების დაფა • " + SchoolCalendar.DateText, 1080, 640); window.Closed = () => window = null; }
            Ui.Clear(window.Body);
            var data = LabProgress.Data;
            Ui.Line(window.Body, SchoolCalendar.PartName + " • " + SchoolCalendar.WeatherName + " • " + SchoolCalendar.SeasonName + " • რეპუტაცია: " + LabProgress.ReputationTitle, 17, LabUI.Muted, 26);
            var split = LabUI.Row(window.Body, "დაფა", 16); LabUI.FlexibleHeight(split.gameObject);
            var events = LabUI.Card(split.transform, "მოვლენები", LabUI.Soft, 12); LabUI.Size(events.gameObject, 430, -1, 1);
            Ui.Line(events.transform, "დღევანდელი მოვლენები", 19, LabUI.Ink, 28, true);
            var scroll = LabUI.Scroll(events.transform);
            foreach (var e in SchoolCalendar.TodayEvents())
            {
                var card = LabUI.Card(scroll, e.Title, LabUI.Paper, 8);
                Ui.Line(card.transform, "<color=#" + ColorUtility.ToHtmlStringRGB(e.Color * 0.7f) + "><b>" + e.Title + "</b></color>\n<size=14>" + e.Text + "</size>", 17, LabUI.Ink, 58);
            }
            var tasks = LabUI.Card(split.transform, "დღის საქმეები", LabUI.Soft, 12); LabUI.Size(tasks.gameObject, 430, 430, 0);
            Ui.Line(tasks.transform, "დღის პატარა საქმეები", 19, LabUI.Ink, 28, true);
            string today = LabProgress.Today;
            int talked = data.npcs.Count(n => n.lastTalkDay == today);
            Task(tasks.transform, "სათბურის მორწყვა", data.greenhouseWateredDay == today);
            Task(tasks.transform, "დღის მასალები სათავსოდან", data.storagePickupDay == today);
            Task(tasks.transform, "ესაუბრე სამ კლასელს (" + Mathf.Min(3, talked) + "/3)", talked >= 3);
            Task(tasks.transform, "ლაბორატორიის მცენარეების მორწყვა", data.labPlantsWateredDay == today || !data.labPlacements.Any(p => p.itemID == "plant" || p.itemID == "ficus"));
            Task(tasks.transform, "ავარიების დასუფთავება", data.pendingSpills == 0);
            Task(tasks.transform, "კვლევის ერთი ეტაპის წინსვლა", ResearchProjects.Active.Any(p => p.notes.Count > 0) || data.projects.Any(p => p.completed));
            var actions = LabUI.Row(tasks.transform, "ღილაკები", 8); LabUI.Size(actions.gameObject, 44);
            string seasonal = "seasonal:" + SchoolCalendar.SeasonID;
            var souvenir = LabUI.Button(actions.transform, LabProgress.Owns(seasonal) ? "სუვენირი აღებულია" : "სეზონური სუვენირი", () =>
            {
                if (LabProgress.Collect(seasonal)) { if (!data.ownedLabItems.Contains("season")) data.ownedLabItems.Add("season"); GameSaveManager.Instance.Commit(); AmbientAudio.Instance?.Sparkle(); }
                Open();
            }, 42);
            souvenir.interactable = !LabProgress.Owns(seasonal);
            LabUI.Size(souvenir.gameObject, 42, -1, 1);
            string competition = "competition:" + SchoolCalendar.Week;
            if (SchoolCalendar.IsCompetitionDay)
            {
                bool claimed = data.claimedEvents.Contains(competition);
                var claim = LabUI.Button(actions.transform, claimed ? "შეჯიბრი მოგებულია" : "შეჯიბრი: " + Mathf.Min(5, data.dailyQuizzesSolved) + "/5", () =>
                {
                    if (data.dailyQuizzesSolved < 5 || data.claimedEvents.Contains(competition)) return;
                    data.claimedEvents.Add(competition); data.chemCoins += 40; LabProgress.AddReputation(10); LabProgress.Collect("award:competition");
                    GameSaveManager.Instance.Commit(); Open();
                }, 42);
                claim.interactable = !claimed && data.dailyQuizzesSolved >= 5;
                LabUI.Size(claim.gameObject, 42, -1, 1);
            }
            var fair = LabUI.Secondary(window.Body, "სამეცნიერო ბაზრობის ცხრილი", OpenFair, 44);
            LabUI.Size(fair.gameObject, 44);
        }

        private static void Task(Transform parent, string text, bool done) =>
            Ui.Line(parent, done ? "<s>" + text + "</s>  • შესრულდა" : "•  " + text, 16, done ? LabUI.Muted : LabUI.Ink, 30);

        public void OpenFair()
        {
            if (!ResearchProjects.FairOpen) { game.HUD.Notify(Curriculum.LockedText + " " + ResearchProjects.FairLocked); return; }
            if (window != null) window.Close();
            window = LabUI.Window("სამეცნიერო ბაზრობა • კვირა " + SchoolCalendar.Week, 980, 620);
            window.Closed = () => window = null;
            var entry = ResearchProjects.ThisWeek;
            if (entry == null)
            {
                Ui.Line(window.Body, "ამ კვირის ბაზრობაზე ერთი დასრულებული პროექტი წარადგინე. შედეგები კვირის ბოლოს ცხადდება.", 18, LabUI.Ink, 50);
                var submittable = ResearchProjects.Submittable;
                if (submittable != null)
                    LabUI.Button(window.Body, "ჯერ ჩააბარე: " + ResearchProjects.Get(submittable.id).Title, () =>
                    {
                        string reward = ResearchProjects.Submit(submittable);
                        if (reward != null) { game.HUD.Notify("პროექტი ჩაბარებულია! " + reward); ChemFx.ResearchDone(ResearchProjects.Get(submittable.id), reward); }
                        OpenFair();
                    }, 46);
                var done = ResearchProjects.All.Where(p => ResearchProjects.State(p.ID)?.timesCompleted > 0).ToList();
                if (done.Count == 0) Ui.Line(window.Body, "ჯერ დასრულებული პროექტი არ გაქვს. კვლევების დაფა ლაბორატორიაში გელოდება!", 17, LabUI.Coral, 40);
                foreach (var p in done)
                {
                    var project = p;
                    LabUI.Secondary(window.Body, "წარადგინე: " + p.Title + " (ოსტატობა " + LabProgress.Stars(LabProgress.MasteryLevel("project:" + p.ID)) + ")", () =>
                    {
                        var result = ResearchProjects.EnterFair(project.ID);
                        if (result != null) { AudioManager.Instance?.Milestone(); game.HUD.Notify("წარდგენილია! წინასწარი ადგილი: " + result.rank); }
                        OpenFair();
                    }, 44);
                }
                return;
            }
            Ui.Line(window.Body, "შენი პროექტი: " + ResearchProjects.Get(entry.projectID)?.Title + " • " + entry.score + " ქულა", 20, LabUI.Green, 32, true);
            var table = LabUI.Card(window.Body, "ცხრილი", LabUI.Soft, 12); LabUI.FlexibleHeight(table.gameObject);
            var rows = ResearchProjects.Rivals.Select(r => (name: r, score: ResearchProjects.RivalScore(r, entry.week))).Append(("შენ", entry.score)).OrderByDescending(r => r.Item2).ToList();
            for (int i = 0; i < rows.Count; i++)
                Ui.Line(table.transform, (i + 1) + ".  " + rows[i].Item1 + "  —  " + rows[i].Item2 + " ქულა", 19, rows[i].Item1 == "შენ" ? LabUI.Coral : LabUI.Ink, 32, rows[i].Item1 == "შენ");
            Ui.Line(window.Body, entry.settled ? "შედეგები დამტკიცებულია." : "საბოლოო შედეგები და ჯილდოები კვირის დასრულების შემდეგ. პირველი ადგილი: ოქროს მედალი, ექსკლუზიური ხალათი და თასი!", 16, LabUI.Muted, 40);
        }
    }
}
