using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// Conversation with the teacher. The camera zooms in on her, her lines are typed out one
    /// letter at a time with a short voice blip per syllable, and she offers quests or explains
    /// chemistry topics. E / Space / Enter / click skips the typing or moves on; 1-9 pick an answer.
    /// </summary>
    /// <summary>Anyone who can be talked to through the dialogue box.</summary>
    public interface ISpeaker
    {
        Transform transform { get; }
        bool Talking { get; set; }
        float Voice { get; }
        void Pulse();
    }

    public sealed class TeacherDialogueUI : MonoBehaviour
    {
        private struct Choice
        {
            public string Label; public Action Act;
            public Choice(string label, Action act) { Label = label; Act = act; }
        }

        private sealed class Topic
        {
            public readonly string Title; public readonly string[] Pages;
            public Topic(string title, params string[] pages) { Title = title; Pages = pages; }
        }

        private static readonly Topic[] Topics =
        {
            new Topic("რა არის ატომი?",
                "ატომი ნივთიერების უმცირესი ნაწილაკია, რომელიც ელემენტის თვისებებს ინარჩუნებს.",
                "ატომის ცენტრში ბირთვია, ბირთვში კი პროტონები და ნეიტრონებია. ბირთვის გარშემო პაწაწინა ელექტრონები მოძრაობს.",
                "პროტონების რაოდენობა ატომურ ნომერს გვიჩვენებს. წყალბადს ერთი პროტონი აქვს, ნახშირბადს ექვსი, ჟანგბადს რვა."),
            new Topic("მოლეკულა და ფორმულა",
                "მოლეკულა ერთმანეთთან დაკავშირებული ატომების ჯგუფია.",
                "H2O ნიშნავს: ორი წყალბადის ატომი და ერთი ჟანგბადის ატომი. ელემენტის შემდეგ პატარა რიცხვს ინდექსი ჰქვია.",
                "ფორმულის წინ დიდი რიცხვი კოეფიციენტია. 2H2O ორ წყლის მოლეკულას ნიშნავს."),
            new Topic("ქიმიური რეაქცია",
                "რეაქციისას ატომები არ ქრება და არც ახლიდან ჩნდება. ისინი უბრალოდ ახლებურად ერთდება.",
                "საწყის ნივთიერებებს რეაგენტები ჰქვია, მიღებულს კი პროდუქტები. მათ შორის ისარს ვწერთ.",
                "მაგალითად, 2H2 + O2 → 2H2O. წყალბადი და ჟანგბადი ერთად წყალს ქმნის!"),
            new Topic("განტოლების დაბალანსება",
                "მასის შენახვის კანონი ამბობს: ისრის ორივე მხარეს თითოეული ელემენტის ატომების რაოდენობა ტოლი უნდა იყოს.",
                "ჯერ ორივე მხარეს ატომები დაითვალე. შემდეგ მხოლოდ კოეფიციენტები შეცვალე. ინდექსს ნუ შეეხები, თორემ სულ სხვა ნივთიერება გამოვა!",
                "2H2 + O2 → 2H2O: მარცხნივ ოთხი წყალბადი და ორი ჟანგბადია, მარჯვნივაც ოთხი წყალბადი და ორი ჟანგბადი. დაბალანსებულია!"),
            new Topic("მჟავები და ფუძეები",
                "მჟავები წყალში წყალბადის იონებს, H+, გამოყოფს. ფუძეები კი ჰიდროქსიდის იონებს, OH-.",
                "pH შკალა ჩვეულებრივ 0-დან 14-მდეა. 7-ზე ნაკლები მჟავაა, 7 ნეიტრალურია, 7-ზე მეტი კი ფუძე.",
                "როცა მჟავა და ფუძე ერთმანეთს ანეიტრალებს, მარილი და წყალი მიიღება."),
            new Topic("პერიოდული ცხრილი",
                "პერიოდულ ცხრილში ელემენტები ატომური ნომრის მიხედვით ლაგდება.",
                "ერთ სვეტში, ანუ ჯგუფში, მყოფ ელემენტებს მსგავსი თვისებები აქვს.",
                "მაგალითად, ლითიუმი, ნატრიუმი და კალიუმი ერთ ჯგუფშია. სამივე წყალთან ძალიან აქტიურად რეაგირებს."),
            new Topic("ლაბორატორიის უსაფრთხოება",
                "ლაბორატორიაში ყოველთვის ატარე ხალათი და დამცავი სათვალე.",
                "ნივთიერება არასდროს გასინჯო და პირდაპირ არ დაყნოსო. სუნი ხელის მოძრაობით მიიზიდე შენკენ.",
                "და დაიმახსოვრე: მჟავის განზავებისას მჟავა წყალს დაუმატე და არა პირიქით."),
        };

        /// <summary>A topic's pages, for the collection's „ახსნა“.</summary>
        public static string[] TopicPages(string title) => Topics.FirstOrDefault(t => t.Title == title)?.Pages;

        private const float LetterDelay = 0.05f;
        private const float FocusZoom = 6.5f;
        private LabGame game;
        private TeacherNPC teacher;
        private ISpeaker speaker;
        private AudioSource voice;
        private AudioClip blip;

        private LabWindow window;
        private TMP_Text line;
        private TMP_Text hint;
        private RectTransform choiceRoot;
        private readonly List<Button> choiceButtons = new List<Button>();

        private string[] pages = Array.Empty<string>();
        private int page;
        private Choice[] choices;
        private Action finished;
        private int shown, total;
        private float nextLetter;
        private float acceptInputAfter;

        public bool IsOpen => window != null;
        public TeacherNPC Teacher => teacher;
        private Image portrait;
        private string portraitId;
        private Mood mood;
        private bool mouthOpen;

        public void Initialize(LabGame lab, TeacherNPC npc)
        {
            game = lab; teacher = npc;
            voice = gameObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.volume = 0.45f;
            blip = MakeBlip();
        }

        // ---------- Conversation flow ----------

        public void Talk()
        {
            if (IsOpen) return;
            Begin(teacher, "მასწავლებელი");

            var data = GameSaveManager.Instance.Data;
            string name = string.IsNullOrWhiteSpace(data.playerName) ? "ჩემო მოსწავლე" : data.playerName;
            Say(OpeningMenu, "გამარჯობა, " + name + "!");
        }

        /// <summary>Opens the dialogue box for any speaker; <paramref name="opening"/> starts the conversation.</summary>
        public void Converse(ISpeaker who, string title, Action opening)
        {
            if (IsOpen || who == null) return;
            Begin(who, title);
            opening?.Invoke();
        }
        public void Line(Action then, params string[] lines) => Say(then, lines);
        public void Offer(string question, params (string label, Action act)[] options) =>
            Ask(question, options.Select(o => new Choice(o.label, o.act)).ToArray());
        public void End() { if (window != null) window.Close(); }

        private void Begin(ISpeaker who, string title)
        {
            speaker = who;
            portraitId = who is SchoolNPC npc ? npc.Def.ID : who is TeacherNPC ? "teacher" : who is StandIn stand ? stand.Portrait : null;
            BuildWindow(title);
            var camera = Camera.main != null ? Camera.main.GetComponent<ClassroomCamera>() : null;
            if (camera != null) camera.Focus(who.transform, new Vector2(0, -0.5f), FocusZoom);
            who.Talking = true;
            who.Pulse();
            StepAside();
            SetPlayerLabel(false);
        }

        /// <summary>The redesign's three options (05 §5.3); "what now?" always comes first, a finished research project next.</summary>
        public void OpeningMenu()
        {
            var list = new List<Choice>
            {
                new Choice("რა ვქნა ახლა?", () => Ask(Opening.WhatNow, new Choice("მაჩვენე", () => { End(); GoalBanner.Instance?.ShowMe(); }), new Choice("კარგი", End))),
            };
            var research = ResearchProjects.Submittable;
            if (research != null) list.Add(new Choice("კვლევის ჩაბარება", () => SubmitResearch(research)));
            list.Add(new Choice("მომიყევი…", () => ExplainMenu("რა გაინტერესებს?")));
            list.Add(new Choice("ნახვამდის", Goodbye));
            Ask("რით დაგეხმარო?", list.ToArray());
        }

        private void ExplainMenu(string question)
        {
            var list = Topics.Select(t => new Choice(t.Title, () => Say(() => ExplainMenu("კიდევ რამე გაინტერესებს?"), t.Pages))).ToList();
            list.Add(new Choice("საკმარისია, მადლობა!", OpeningMenu));
            Ask(question, list.ToArray());
        }

        private void SubmitResearch(ProjectProgress state)
        {
            var project = ResearchProjects.Get(state.id);
            string reward = ResearchProjects.Submit(state);
            if (reward == null) { OpeningMenu(); return; }
            game.HUD?.Notify("პროექტი \"" + project.Title + "\" ჩაბარებულია! " + reward);
            ChemFx.ResearchDone(project, reward);
            Say(OpeningMenu, "\"" + project.Title + "\" კარგად შესრულებული ნაშრომია.",
                state.mistakes == 0 ? "ერთი შეცდომაც არ დაგიშვია. ჯილდო: " + reward
                    : "შეცდომები სწავლის ნაწილია და მათგან ბევრი რამ ისწავლე. ჯილდო: " + reward,
                "ეს ნაშრომი სამეცნიერო ბაზრობაზეც შეგიძლია წარადგინო. გამოფენის დარბაზში დერეფნიდან შეხვალ.");
        }

        private void Goodbye()
        {
            string[] lines =
            {
                "ნახვამდის! და არ დაგავიწყდეს: უსაფრთხოება პირველ ადგილზეა!",
                "წარმატებები! ცდები ფრთხილად ჩაატარე.",
                "კარგი, წადი, აღმოაჩინე რამე საინტერესო!",
            };
            Say(() => window?.Close(), lines[UnityEngine.Random.Range(0, lines.Length)]);
        }

        // ---------- Staging ----------

        private Rigidbody2D playerBody;
        private Vector2 stepFrom, stepTo;
        private float stepStart = -1;
        private const float StepTime = 0.3f;

        /// <summary>
        /// If the player stands in front of the teacher they would hide her during the close-up,
        /// so they take a step to her side (or back) and turn to face her.
        /// </summary>
        private void StepAside()
        {
            playerBody = game.player.GetComponent<Rigidbody2D>();
            var feet = game.player.GetComponent<BoxCollider2D>();
            Vector2 t = speaker.transform.position, p = playerBody.position;
            stepStart = -1;
            if (Mathf.Abs(p.x - t.x) < 1.2f && p.y > t.y - 2.2f && p.y < t.y + 2.6f)
            {
                float side = p.x < t.x ? -1 : 1;
                Vector2[] spots = { t + new Vector2(1.5f * side, -0.35f), t + new Vector2(-1.5f * side, -0.35f), t + new Vector2(0, -2.35f) };
                foreach (var spot in spots)
                {
                    bool blocked = Physics2D.OverlapBoxAll(spot + feet.offset, feet.size + Vector2.one * 0.25f, 0)
                        .Any(c => !c.isTrigger && c.attachedRigidbody != playerBody);
                    if (blocked) continue;
                    stepFrom = p; stepTo = spot; stepStart = Time.unscaledTime;
                    p = spot;
                    break;
                }
            }
            Vector2 look = t - p;
            if (look.sqrMagnitude > 0.01f) game.player.SetMovement(look.normalized);
        }

        private void SetPlayerLabel(bool visible)
        {
            var label = game.player.transform.Find("მოთამაშის წოდება");
            if (label != null) label.gameObject.SetActive(visible);
        }

        private void UpdateStep()
        {
            if (stepStart < 0 || playerBody == null) return;
            float k = Mathf.Clamp01((Time.unscaledTime - stepStart) / StepTime);
            playerBody.position = Vector2.Lerp(stepFrom, stepTo, Mathf.SmoothStep(0, 1, k));
            if (k >= 1) { stepStart = -1; Physics2D.SyncTransforms(); }
        }

        // ---------- Typewriter ----------

        /// <summary>Types out the pages one after another, then runs <paramref name="then"/>.</summary>
        private void Say(Action then, params string[] lines)
        {
            if (!IsOpen) return;
            ClearChoices();
            choices = null;
            finished = then;
            var queued = new List<string>();
            // Chained Say(null, ...) + Ask(...) calls queue up rather than replacing each other.
            if (pendingChain) { queued.AddRange(pages.Skip(page)); }
            queued.AddRange(lines);
            pages = queued.ToArray();
            page = 0;
            pendingChain = then == null;
            BeginPage();
        }

        private bool pendingChain;

        /// <summary>Types the question, then shows numbered answer buttons.</summary>
        private void Ask(string question, params Choice[] options)
        {
            Say(null, question);
            pendingChain = false;
            choices = options;
        }

        private void BeginPage()
        {
            line.text = pages[page];
            line.maxVisibleCharacters = 0;
            line.ForceMeshUpdate();
            total = line.textInfo.characterCount;
            shown = 0;
            nextLetter = Time.unscaledTime + 0.12f;
            hint.text = "";
            if (portraitId != null)
            {
                mood = Portraits.Guess(pages[page]);
                portrait.sprite = Portraits.Get(portraitId, mood, mouthOpen = false);
                portrait.transform.localScale = Vector3.one * 0.9f;
            }
            hint.gameObject.SetActive(true);
        }

        private bool Typing => shown < total;

        private void Update()
        {
            if (!IsOpen) return;
            UpdateStep();
            if (portraitId != null && portrait != null)
            {
                bool open = Typing && Time.unscaledTime * 7 % 2 < 1;
                if (open != mouthOpen) portrait.sprite = Portraits.Get(portraitId, mood, mouthOpen = open);
                portrait.transform.localScale = Vector3.MoveTowards(portrait.transform.localScale, Vector3.one, Time.unscaledDeltaTime * 1.2f);
            }
            if (Typing)
            {
                while (Typing && Time.unscaledTime >= nextLetter)
                {
                    char c = line.textInfo.characterInfo[shown].character;
                    shown++;
                    line.maxVisibleCharacters = shown;
                    nextLetter += Pause(c);
                    if (char.IsLetterOrDigit(c) && shown % 2 == 1) Speak();
                }
                if (!Typing) PageComplete();
            }
            if (Time.unscaledTime < acceptInputAfter) return;

            if (choiceButtons.Count > 0)
            {
                for (int i = 0; i < choiceButtons.Count && i < 9; i++)
                    if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i))
                    { choiceButtons[i].onClick.Invoke(); return; }
                return;
            }
            bool advance = Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space) ||
                Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetMouseButtonDown(0);
            if (advance) Advance();
        }

        /// <summary>What a tap does: finish the typing, turn the page, or end the conversation (no-op while choices show).</summary>
        public void Advance()
        {
            if (!IsOpen || choiceButtons.Count > 0) return;
            if (Typing)
            {
                shown = total;
                line.maxVisibleCharacters = total;
                PageComplete();
                return;
            }
            if (page < pages.Length - 1) { page++; BeginPage(); return; }
            if (choices == null)
            {
                var next = finished;
                finished = null;
                if (next != null) next();
                else window?.Close();
            }
        }

        /// <summary>The answer buttons showing now, for checks.</summary>
        public IReadOnlyList<Button> Choices => choiceButtons;
        public string Page => IsOpen && pages.Length > 0 ? pages[page] : "";

        private static float Pause(char c)
        {
            switch (c)
            {
                case '.': case '!': case '?': return 0.34f;
                case ',': case ';': case ':': case '—': return 0.16f;
                case '\n': return 0.2f;
                default: return LetterDelay;
            }
        }

        private void PageComplete()
        {
            acceptInputAfter = Mathf.Max(acceptInputAfter, Time.unscaledTime + 0.12f);
            bool last = page >= pages.Length - 1;
            if (last && choices != null) { ShowChoices(choices); hint.text = ""; }
            else hint.text = Application.isMobilePlatform ? "შეეხე — შემდეგი" : "შეეხე / Space — შემდეგი";
        }

        private void Speak()
        {
            voice.pitch = UnityEngine.Random.Range(0.94f, 1.08f) * (speaker != null ? speaker.Voice : 1);
            if (!GameSaveManager.Instance.Data.blipsOff) voice.PlayOneShot(blip);
            speaker?.Pulse();
        }

        /// <summary>A short square-wave "bip", the classic retro talking sound.</summary>
        private static AudioClip MakeBlip()
        {
            const int rate = 44100;
            int length = Mathf.RoundToInt(rate * 0.06f);
            var samples = new float[length];
            double phase = 0;
            for (int i = 0; i < length; i++)
            {
                float t = i / (float)rate;
                float frequency = 640f - 1400f * t; // a slight downward glide sounds more like a voice
                phase += frequency / rate;
                float square = phase % 1 < 0.5 ? 1f : -1f;
                float triangle = (float)(4 * Math.Abs(phase % 1 - 0.5) - 1);
                float envelope = Mathf.Clamp01(t / 0.004f) * Mathf.Exp(-t * 38f);
                samples[i] = (square * 0.55f + triangle * 0.45f) * envelope * 0.5f;
            }
            var clip = AudioClip.Create("მასწავლებლის ხმა", length, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // ---------- Layout ----------

        // The redesign's bottom sheet (05 §5.3): ≤25% of the height, a 128 px portrait, Body 24 text, at most 2 lines.
        private const float Width = 1240, BaseHeight = 180;
        private TMP_Text speakerName;

        private void BuildWindow(string title)
        {
            window = LabUI.Window(title, Width, BaseHeight);
            window.Closed += OnClosed;
            // Light veil instead of the usual dark backdrop so the zoomed-in teacher stays visible.
            window.GetComponent<Image>().color = new Color(0.05f, 0.08f, 0.06f, 0);
            var card = window.Card;
            card.GetComponent<Image>().color = UiTokens.Enamel;
            card.anchorMin = card.anchorMax = new Vector2(0.5f, 0);
            card.pivot = new Vector2(0.5f, 0);
            card.anchoredPosition = new Vector2(0, 0);
            card.gameObject.AddComponent<SafeInset>();
            card.Find("სათაური").gameObject.SetActive(false);
            var stack = card.GetComponent<VerticalLayoutGroup>();
            stack.padding = new RectOffset(portraitId != null ? 176 : 32, 32, 18, 14);
            stack.spacing = 6;
            speakerName = LabUI.Text(window.Body, title.Split('•')[0].Trim(), UiTokens.Body, UiTokens.Worktop);
            speakerName.fontStyle = FontStyles.Bold;
            LabUI.Size(speakerName.gameObject, 26);

            line = LabUI.Text(window.Body, "", UiTokens.Body, LabUI.Ink);
            line.richText = false;
            line.enableAutoSizing = true;
            line.fontSizeMin = UiTokens.Minimum;
            line.fontSizeMax = UiTokens.Size(UiTokens.Body);
            LabUI.Size(line.gameObject, 66);

            var grid = LabUI.Object(window.Body, "პასუხები", typeof(GridLayoutGroup));
            choiceRoot = (RectTransform)grid.transform;
            var layout = grid.GetComponent<GridLayoutGroup>();
            layout.cellSize = new Vector2((Width - 56 - 24) / 3f, 44);
            layout.spacing = new Vector2(12, 10);
            layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            layout.constraintCount = 3;
            LabUI.Size(grid, 0);

            // The speaker's portrait sits on the top-left corner of the box and changes expression line by line.
            var face = LabUI.Panel(window.Card, "პორტრეტი", UiTokens.LightSage);
            face.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var faceRect = face.rectTransform;
            faceRect.anchorMin = faceRect.anchorMax = new Vector2(0, 1); faceRect.pivot = new Vector2(0, 1);
            faceRect.anchoredPosition = new Vector2(24, -24);
            faceRect.sizeDelta = new Vector2(128, 128);
            LabUI.Shadow(face);
            portrait = LabUI.Object(face.transform, "სახე", typeof(Image)).GetComponent<Image>();
            portrait.raycastTarget = false; portrait.preserveAspect = true;
            var portraitRect = portrait.rectTransform;
            portraitRect.anchorMin = Vector2.zero; portraitRect.anchorMax = Vector2.one;
            portraitRect.offsetMin = new Vector2(8, 8); portraitRect.offsetMax = new Vector2(-8, -8);
            face.gameObject.SetActive(portraitId != null);
            mood = Mood.Neutral; mouthOpen = false;
            if (portraitId != null) portrait.sprite = Portraits.Get(portraitId, mood, false);

            hint = LabUI.Text(window.Body, "", UiTokens.Minimum, LabUI.Muted);
            hint.alignment = TextAlignmentOptions.Right;
            LabUI.Size(hint.gameObject, 24);
            // 2–3 buttons above the sheet, right-aligned (05 §5.3); the sheet itself never grows.
            choiceRoot.SetParent(window.Card, false);
            choiceRoot.GetComponent<LayoutElement>().ignoreLayout = true;
            choiceRoot.anchorMin = choiceRoot.anchorMax = Vector2.one; choiceRoot.pivot = new Vector2(1, 0);
            choiceRoot.anchoredPosition = new Vector2(0, 14); choiceRoot.sizeDelta = new Vector2(480, 0);
            var sheetGrid = choiceRoot.GetComponent<GridLayoutGroup>();
            sheetGrid.cellSize = new Vector2(480, UiTokens.Secondary); sheetGrid.constraintCount = 1;
            acceptInputAfter = Time.unscaledTime + 0.25f;
        }

        private void ShowChoices(Choice[] options, int from = 0)
        {
            ClearChoices();
            // A long list comes in pages of two, with "more" and the way out always last.
            if (options.Length > 4)
            {
                var all = options;
                int rest = all.Length - 1, next = from + 2 < rest ? from + 2 : 0;
                options = all.Skip(from).Take(Mathf.Min(2, rest - from)).Append(new Choice("კიდევ…", () => ShowChoices(all, next))).Append(all[rest]).ToArray();
            }
            foreach (var option in options)
            {
                var pick = option;
                var plain = LabUI.Secondary(choiceRoot, pick.Label, () => Choose(pick), UiTokens.Secondary);
                plain.GetComponent<Image>().color = UiTokens.Enamel;
                BenchScene.Ink(plain, UiTokens.Minimum, UiTokens.Label);
                choiceButtons.Add(plain);
            }
            choiceRoot.sizeDelta = new Vector2(480, options.Length * (UiTokens.Secondary + 10) - 10);
            hint.gameObject.SetActive(false);
        }

        private void Choose(Choice choice)
        {
            if (Time.unscaledTime < acceptInputAfter) return;
            acceptInputAfter = Time.unscaledTime + 0.15f;
            ClearChoices();
            choice.Act?.Invoke();
        }

        private void ClearChoices()
        {
            foreach (var button in choiceButtons) if (button != null) Destroy(button.gameObject);
            choiceButtons.Clear();
            if (window != null && hint != null) hint.gameObject.SetActive(true);
        }

        private void OnClosed()
        {
            window = null;
            choiceButtons.Clear();
            pendingChain = false;
            if (speaker != null) speaker.Talking = false;
            speaker = null;
            SetPlayerLabel(true);
            var camera = Camera.main != null ? Camera.main.GetComponent<ClassroomCamera>() : null;
            if (camera != null) camera.Release();
        }
    }
}
