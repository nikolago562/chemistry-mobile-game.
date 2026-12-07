using System.Linq;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    public sealed class GameHUD : MonoBehaviour
    {
        private TMP_Text coins, streak, combo, title, objective, taskTitle, toast, waypoint, xp;
        private Image progress;
        private Image toastCard;
        private Image waypointCard;
        private LabGame game;
        private float toastUntil;
        private float displayedCoins;
        private int targetCoins;
        private int visibleCoins = -1;
        private Camera worldCamera;
        private RectTransform statsRect;

        public void Initialize(LabGame lab)
        {
            game = lab;
            worldCamera = Camera.main;
            var stats = LabUI.Row(LabUI.Root, "რესურსები", 10);
            Anchor((RectTransform)stats.transform, new Vector2(1, 1), new Vector2(-16, -14), new Vector2(570, 68));
            stats.childForceExpandWidth = true;
            coins = Stat(stats.transform, LabIcon.Coin, LabUI.Gold, "ქიმქოინები");
            xp = Stat(stats.transform, LabIcon.Trophy, LabUI.Mint, "წოდება");
            // The rank card replaces the old XP ring (03 §2: XP is gone).
            title = xp.transform.parent.GetComponentsInChildren<TMP_Text>()[0];
            streak = Stat(stats.transform, LabIcon.Flame, LabUI.Coral, "დღიური სერია");
            combo = Stat(stats.transform, LabIcon.Flask, LabUI.Mint, "სწორი პასუხების სერია");

            stats.childForceExpandWidth = false;
            statsRect = (RectTransform)stats.transform;
            // One objective and one progress bar; the main menus sit on a rail at the right edge.
            var tracker = LabUI.Card(LabUI.Root, "აქტიური მიზანი", LabUI.Paper, 14);
            Anchor(tracker.rectTransform, new Vector2(0, 1), new Vector2(16, -14), new Vector2(300, 112));
            LabUI.Shadow(tracker);
            taskTitle = LabUI.Text(tracker.transform, "", 15, LabUI.Green);
            taskTitle.fontStyle = FontStyles.Bold;
            taskTitle.textWrappingMode = TextWrappingModes.NoWrap;
            taskTitle.enableAutoSizing = true;
            taskTitle.fontSizeMin = UiTokens.Minimum;
            taskTitle.fontSizeMax = UiTokens.Minimum;
            LabUI.Size(taskTitle.gameObject, 22);
            objective = LabUI.Text(tracker.transform, "", 18);
            objective.enableAutoSizing = true;
            objective.fontSizeMin = UiTokens.Minimum;
            objective.fontSizeMax = 18;
            LabUI.Size(objective.gameObject, 44);
            progress = LabUI.Progress(tracker.transform, 0, LabUI.Mint);
            // Tap the card to fold it to its title and bar (and back); folding also blinks the objective in the world.
            tracker.raycastTarget = true;
            tracker.gameObject.AddComponent<Button>().onClick.AddListener(() =>
            {
                bool fold = objective.gameObject.activeSelf;
                objective.gameObject.SetActive(!fold);
                tracker.rectTransform.sizeDelta = new Vector2(300, fold ? 66 : 112);
                Juice.Bounce(tracker.transform);
            });

            toastCard = LabUI.Panel(LabUI.Root, "შეტყობინება", LabUI.Navy);
            Anchor(toastCard.rectTransform, new Vector2(0.5f, 1), new Vector2(-135, -24), new Vector2(340, 88));
            LabUI.Shadow(toastCard);
            toast = LabUI.Text(toastCard.transform, "", 16, LabUI.Paper);
            toast.enableAutoSizing = true;
            toast.fontSizeMin = UiTokens.Minimum;
            toast.fontSizeMax = UiTokens.Minimum;
            LabUI.Fill(toast.rectTransform, 16);
            toast.alignment = TextAlignmentOptions.Center;
            toastCard.gameObject.SetActive(false);

            waypointCard = LabUI.Panel(LabUI.Root, "მიზნის მაჩვენებელი", LabUI.Green);
            // Isolate the moving marker so it cannot rebuild every static HUD graphic.
            waypointCard.gameObject.AddComponent<Canvas>();
            waypointCard.rectTransform.sizeDelta = new Vector2(CompactWidth, 44);
            waypointGroup = waypointCard.gameObject.AddComponent<CanvasGroup>();
            waypointGroup.alpha = 0;
            waypointGroup.blocksRaycasts = false;
            // Label on the left (only in the wide card), a pointer on the right that turns toward the target.
            waypoint = LabUI.Text(waypointCard.transform, "", 18, Color.white);
            waypoint.alignment = TextAlignmentOptions.Center;
            waypoint.textWrappingMode = TextWrappingModes.NoWrap;
            LabUI.Fill(waypoint.rectTransform, 7);
            waypoint.rectTransform.offsetMax = new Vector2(-40, -7);
            waypoint.alpha = 0;
            pointer = LabUI.Text(waypointCard.transform, "→", 26, LabUI.Gold);
            pointer.alignment = TextAlignmentOptions.Center;
            pointer.fontStyle = FontStyles.Bold;
            // Anchored to the card's right edge but pivoting on its own centre, so it turns in place
            // (CompactWidth / 2 from the edge = the middle of the small arrow-only tile).
            Anchor(pointer.rectTransform, new Vector2(1, 0.5f), new Vector2(-CompactWidth / 2, 0), new Vector2(40, 40));
            pointer.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            waypointCard.raycastTarget = false;
            waypointCard.gameObject.SetActive(false);
            panels["stats"] = Compact((RectTransform)stats.transform);
            panels["tracker"] = Compact(tracker.rectTransform);
            panels["menu"] = Compact(MenuRail());
#if UNITY_EDITOR || CHEMLAB_DEV
            DevRestart();
#endif
            toastCard.rectTransform.localScale = Vector3.one * 0.85f;
            if (Opening.Enabled)
            {
                // Redesign HUD (05 §5.1): coins top-right, the goal banner top-centre, one toast line under it.
                xp.transform.parent.gameObject.SetActive(false);
                tracker.gameObject.SetActive(false);
                Anchor(toastCard.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -128), new Vector2(520, 64));
                toastCard.rectTransform.localScale = Vector3.one;
                toastCard.gameObject.AddComponent<SafeInset>();
                toast.fontSizeMin = UiTokens.Minimum; toast.fontSizeMax = UiTokens.Label;
                toast.textWrappingMode = TextWrappingModes.NoWrap; toast.overflowMode = TextOverflowModes.Ellipsis;
                LabUI.Fill(toast.rectTransform, 10);
                // Full size: the old ×0.78 shrink put HUD text under 18 (05 §3.1).
                statsRect.localScale = Vector3.one;
                Anchor(statsRect, new Vector2(1, 1), new Vector2(-16 - UiTokens.Icon - 12, -14), new Vector2(196, 68));
                drawer.localScale = Vector3.one;
                Anchor(drawer, new Vector2(0, 1), new Vector2(16, -14), Vector2.one * UiTokens.Icon);
                LabKey();
                GoalBanner.Create(game);
            }
            GameSaveManager.Instance.Changed += Refresh;
            game.Tutorial.Changed += Refresh;
            displayedCoins = GameSaveManager.Instance.Data.chemCoins;
            Refresh();
        }

        private Button labKey;
        private bool homeward;
        private int homeSteps;
        /// <summary>The lab key (05 §5.1): 88×88 beside the coins; it walks the trail home door by door and never teleports.</summary>
        public Transform LabKeyButton => labKey.transform;
        private void LabKey()
        {
            labKey = LabUI.Button(LabUI.Root, "", GoHome, UiTokens.Icon);
            labKey.name = "ლაბორატორიის გასაღები";
            labKey.GetComponent<Image>().color = UiTokens.Paper;
            Anchor((RectTransform)labKey.transform, new Vector2(1, 1), new Vector2(-16, -14), Vector2.one * UiTokens.Icon);
            labKey.GetComponentInChildren<TMP_Text>().text = "";
            var icon = LabUI.Icon(labKey.transform, LabIcon.Key, Color.white);
            Anchor(icon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 3), Vector2.one * 48);
            labKey.gameObject.AddComponent<HudFade>().Initialize(game);
            labKey.gameObject.AddComponent<SafeInset>();
        }

        public void GoHome()
        {
            if (game.Personal.Inside) { Notify("შენს ლაბორატორიაში ხარ."); return; }
            Opening.MapPin = "lab";
            Trail.Instance?.Pulse();
            homeward = true; homeSteps = 0;
        }

        /// <summary>One door at a time toward the lab; a stick touch, a window or arriving ends it.</summary>
        private void WalkHome()
        {
            if (!homeward) return;
            var player = game.player;
            if (game.Personal.Inside || PlayerController.ReadMovement() != Vector2.zero || homeSteps > 8) { homeward = false; return; }
            if (LabUI.AnyOpen || player.Walking) return;
            var door = HomeDoor();
            if (door == null) { homeward = false; return; }
            player.WalkTo(door.position);
            homeSteps++;
        }

        private Transform HomeDoor()
        {
            string here = game.Areas.Current;
            if (here == "classroom") return game.Personal.EntryDoor;
            string to = here == "hallway" ? "classroom" : "hallway";
            foreach (var door in FindObjectsByType<AreaDoor>(FindObjectsSortMode.None))
                if (door.To == to && door.isActiveAndEnabled) return door.transform;
            return null;
        }

        /// <summary>Menus a phone player can't reach with keys, as big buttons on the right edge (the keys still work).</summary>
        public static readonly (LabIcon icon, string label, int menu)[] RailMenus =
        {
            (LabIcon.Book, "გაკვეთილები", 9), (LabIcon.Trophy, "კოლექცია", 7), (LabIcon.Flask, "კვლევები", 6), (LabIcon.Coin, "მაღაზია", 2),
        };
        private RectTransform rail, drawer;
        private bool drawerOpen;
        private RectTransform MenuRail()
        {
            // One drawer button under the coins; the menus fold out below it, clear of the action button.
            drawer = LabUI.Button(LabUI.Root, "", () =>
            {
                if (Opening.Enabled) { JournalHub.Open(); return; } // the redesign's five-tile journal (05 §5.9)
                rail.gameObject.SetActive(!rail.gameObject.activeSelf); drawerOpen = rail.gameObject.activeSelf;
            }, 64).GetComponent<RectTransform>();
            drawer.name = "მენიუს ღილაკი";
            drawer.GetComponent<Image>().color = LabUI.Navy;
            // The redesign keeps the top-right for coins only; the journal (≡) lives top-left (05 HUD).
            bool left = Opening.Enabled;
            Anchor(drawer, new Vector2(left ? 0 : 1, 1), new Vector2(left ? 16 : -16, left ? -16 : -92), new Vector2(64, 64));
            Compact(drawer);
            var lines = LabUI.Text(drawer, "≡", 34, Color.white);
            lines.alignment = TextAlignmentOptions.Center; LabUI.Fill(lines.rectTransform);
            var column = LabUI.Column(LabUI.Root, "მენიუ", 10);
            rail = (RectTransform)column.transform;
            Anchor(rail, new Vector2(left ? 0 : 1, 1), new Vector2(left ? 16 : -16, left ? -88 : -164), new Vector2(96, RailMenus.Length * 106 - 10));
            foreach (var (kind, label, menu) in RailMenus)
            {
                int m = menu;
                var button = LabUI.Button(rail, label, () => { drawerOpen = false; rail.gameObject.SetActive(false); game.OpenMenu(m); }, 96);
                button.GetComponent<Image>().color = LabUI.Navy;
                var art = LabUI.Icon(button.transform, kind, Color.white);
                Anchor(art.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -10), new Vector2(44, 44));
                var text = button.GetComponentInChildren<TMP_Text>();
                text.alignment = TextAlignmentOptions.Bottom; text.fontSizeMin = UiTokens.Minimum; text.fontSizeMax = UiTokens.Minimum;
                text.rectTransform.offsetMin = new Vector2(4, 12); text.rectTransform.offsetMax = new Vector2(-4, -56);
            }
            return rail;
        }

#if UNITY_EDITOR || CHEMLAB_DEV
        /// <summary>Developer-only: a small top-centre button that starts a new player with 10k coins (tap twice within 3 s).</summary>
        private void DevRestart()
        {
            TMP_Text label = null;
            float armedUntil = 0;
            var button = LabUI.Button(LabUI.Root, "", () =>
            {
                if (Time.unscaledTime > armedUntil) { armedUntil = Time.unscaledTime + 3; label.text = "კიდევ ერთხელ!"; return; }
                GameSaveManager.Instance.StartOver();
            }, 40);
            var rect = button.GetComponent<RectTransform>();
            rect.name = "dev-restart";
            button.GetComponent<Image>().color = LabUI.Coral;
            // The top-centre band belongs to the goal banner in the redesign.
            if (Opening.Enabled) Anchor(rect, new Vector2(0.5f, 0), new Vector2(0, 8), new Vector2(150, 40));
            else Anchor(rect, new Vector2(0.5f, 1), new Vector2(0, -8), new Vector2(150, 40));
            rect.gameObject.AddComponent<SafeInset>();
            label = button.GetComponentInChildren<TMP_Text>();
            label.text = "DEV: თავიდან";
            StartCoroutine(Disarm());
            System.Collections.IEnumerator Disarm()
            {
                while (rect != null)
                {
                    if (Time.unscaledTime > armedUntil && label.text != "DEV: თავიდან") label.text = "DEV: თავიდან";
                    yield return new WaitForSecondsRealtime(0.5f);
                }
            }
        }
#endif

        private TMP_Text Stat(Transform parent, LabIcon kind, Color accent, string label)
        {
            var card = LabUI.Panel(parent, label, LabUI.Navy);
            LabUI.Size(card.gameObject, 68, -1, 1);
            var badge = LabUI.Panel(card.transform, "ნიშნის ფონი", new Color32(61, 83, 65, 255));
            Anchor(badge.rectTransform, new Vector2(0, 0.5f), new Vector2(8, 0), new Vector2(40, 44));
            var icon = LabUI.Icon(badge.transform, kind, accent);
            Anchor(icon.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(32, 32));
            var caption = LabUI.Text(card.transform, label, 12, new Color32(187, 211, 180, 255));
            caption.enableAutoSizing = true;
            caption.fontSizeMin = UiTokens.Minimum;
            caption.fontSizeMax = UiTokens.Minimum;
            caption.textWrappingMode = TextWrappingModes.NoWrap;
            PlaceText(caption.rectTransform, new Vector2(50, -10), new Vector2(125, 22));
            var value = LabUI.Text(card.transform, "", 23, Color.white);
            PlaceText(value.rectTransform, new Vector2(50, -32), new Vector2(125, 28));
            value.fontStyle = FontStyles.Bold;
            return value;
        }

        private void Update()
        {
            displayedCoins = Mathf.MoveTowards(displayedCoins, targetCoins, Time.unscaledDeltaTime * Mathf.Max(25, Mathf.Abs(targetCoins - displayedCoins) * 8));
            int roundedCoins = Mathf.RoundToInt(displayedCoins);
            if (visibleCoins != roundedCoins) { visibleCoins = roundedCoins; coins.SetText("{0}", roundedCoins); }
            if (Opening.Enabled) { UpdateQueue(); WalkHome(); return; }
            toastCard.gameObject.SetActive(Time.unscaledTime < toastUntil);
            // Mission and lesson lookups run five times a second; only the card's position follows every frame.
            if (Time.unscaledTime >= nextWaypoint)
            {
                nextWaypoint = Time.unscaledTime + 0.2f;
                bool tutorial = game.Tutorial.Step != TutorialManager.TutorialStep.Completed;
                // After the tutorial the arrow keeps pointing at the station of the next experiment, until you are there.
                bool inClass = game.Areas != null && game.Areas.Current == "classroom" && game.Personal != null && !game.Personal.Inside;
                // A running mission step points at its own target; otherwise the tutorial or next lesson.
                waypointTarget = Missions.Target ?? game.Tutorial.Target;
                bool mission = Missions.Steering;
                waypointWanted = tutorial || (mission || Curriculum.Next != null) && inClass &&
                    Vector2.Distance(game.player.transform.position, waypointTarget) > 4;
                waypointLabel = game.Tutorial.Step == TutorialManager.TutorialStep.CollectCoat ? "დამცავი ხალათი" : mission ? "მისია" : tutorial ? "პირველი ცდა" : "ახალი ცდა";
            }
            // Fade in and out instead of popping.
            float dt = Time.unscaledDeltaTime;
            bool show = waypointWanted && !LabUI.AnyOpen;
            waypointGroup.alpha = Mathf.MoveTowards(waypointGroup.alpha, show ? 1 : 0, dt * 5);
            bool visible = waypointGroup.alpha > 0.001f;
            if (waypointCard.gameObject.activeSelf != visible) waypointCard.gameObject.SetActive(visible);
            if (!visible) { waypointShown = false; return; }

            Vector3 point = worldCamera.WorldToViewportPoint(waypointTarget);
            Vector3 feet = worldCamera.WorldToViewportPoint(game.player.transform.position);
            Vector2 size = ((RectTransform)LabUI.Root).rect.size;
            // Kept inside the middle of the screen, clear of the top-left mission card and top-right coins.
            var goal = new Vector2(Mathf.Clamp(point.x, 0.08f, 0.92f) * size.x - size.x / 2,
                Mathf.Clamp(point.y, 0.12f, 0.70f) * size.y - size.y / 2);
            waypointPosition = waypointShown ? Vector2.Lerp(waypointPosition, goal, 1 - Mathf.Exp(-8 * dt)) : goal;
            waypointCard.rectTransform.anchoredPosition = waypointPosition + Vector2.up * Mathf.Sin(Time.unscaledTime * 3) * 3;

            // The pointer turns smoothly toward the target, seen from the player.
            float wanted = Mathf.Atan2((point.y - feet.y) * size.y, (point.x - feet.x) * size.x) * Mathf.Rad2Deg;
            pointerAngle = waypointShown ? Mathf.LerpAngle(pointerAngle, wanted, 1 - Mathf.Exp(-10 * dt)) : wanted;
            pointer.rectTransform.localRotation = Quaternion.Euler(0, 0, pointerAngle);

            // Far away: just the arrow. Closer: it widens into the labelled card (with hysteresis so it doesn't flicker).
            float distance = Vector2.Distance(game.player.transform.position, waypointTarget);
            waypointWide = distance < (waypointWide ? 10f : 8.5f);
            waypointBlend = Mathf.MoveTowards(waypointBlend, waypointWide ? 1 : 0, dt * 3);
            float s = Mathf.SmoothStep(0, 1, waypointBlend);
            waypointCard.rectTransform.sizeDelta = new Vector2(Mathf.Lerp(CompactWidth, WideWidth, s), 44);
            waypoint.alpha = Mathf.Clamp01(s * 2 - 1);
            if (!ReferenceEquals(waypointLabel, shownLabel)) { shownLabel = waypointLabel; waypoint.text = waypointLabel; }
            waypointShown = true;
        }
        private const float CompactWidth = 48, WideWidth = 200;
        private float nextWaypoint, pointerAngle, waypointBlend;
        private bool waypointWanted, waypointShown, waypointWide;
        private Vector2 waypointPosition;
        private Vector3 waypointTarget;
        private string waypointLabel, shownLabel;
        private TMP_Text pointer;
        private CanvasGroup waypointGroup;
        private readonly System.Collections.Generic.Dictionary<string, RectTransform> panels = new System.Collections.Generic.Dictionary<string, RectTransform>();
        private Image highlight;
        private RectTransform highlighted;
        public const float Scale = 0.78f;
        /// <summary>The objective card, for the tutorial pointer.</summary>
        public RectTransform Tracker => panels.TryGetValue("tracker", out var rect) ? rect : null;

        /// <summary>Shrinks a HUD panel toward its corner and lets it fade when the player walks behind it.</summary>
        private RectTransform Compact(RectTransform rect)
        {
            rect.localScale = Vector3.one * Scale;
            rect.gameObject.AddComponent<HudFade>().Initialize(game);
            rect.gameObject.AddComponent<SafeInset>();
            return rect;
        }

        /// <summary>Pulses a frame around a HUD panel ("stats", "tracker", "menu"); "" clears it.</summary>
        public void Highlight(string id)
        {
            highlighted = id != null && panels.TryGetValue(id, out var rect) ? rect : null;
            if (highlight == null)
            {
                highlight = LabUI.Panel(LabUI.Root, "ჩვენება", LabUI.Gold);
                highlight.raycastTarget = false;
                highlight.gameObject.AddComponent<Canvas>().overrideSorting = true;
                highlight.GetComponent<Canvas>().sortingOrder = 60;
            }
            highlight.gameObject.SetActive(highlighted != null);
        }

        private void LateUpdate()
        {
            if (highlight == null || highlighted == null) return;
            var corners = new Vector3[4];
            highlighted.GetWorldCorners(corners);
            var root = (RectTransform)LabUI.Root;
            Vector2 min = root.InverseTransformPoint(corners[0]), max = root.InverseTransformPoint(corners[2]);
            var rect = highlight.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = max - min + Vector2.one * 14;
            rect.anchoredPosition = (min + max) / 2;
            highlight.color = new Color(LabUI.Gold.r, LabUI.Gold.g, LabUI.Gold.b, 0.25f + 0.25f * Mathf.Sin(Time.unscaledTime * 6));
            highlight.transform.SetAsLastSibling();
        }

        private readonly System.Collections.Generic.Queue<string> queued = new System.Collections.Generic.Queue<string>();
        private int coinGain;
        private float coinGainAt;
        public const float ToastSeconds = 2.5f;
        /// <summary>Messages waiting, and how many were shown (no notification is ever dropped).</summary>
        public int Queued => queued.Count;
        public int Shown { get; private set; }
        public int Enqueued { get; private set; }
        public string Showing => toastCard.gameObject.activeSelf ? toast.text : "";

        /// <summary>One toast at a time for 2.5 s, held while a dialogue or a card is up; coin gains within 1 s merge.</summary>
        private void UpdateQueue()
        {
            float now = Time.unscaledTime;
            if (coinGain != 0 && now - coinGainAt > 1) { queued.Enqueue("+" + coinGain + " ქიმქოინი"); Enqueued++; coinGain = 0; }
            bool paused = game.Dialogue != null && game.Dialogue.IsOpen || CompletionCard.IsOpen || LabWindow.PushingIn;
            if (paused) toastUntil += Time.unscaledDeltaTime;
            else if (now >= toastUntil && queued.Count > 0)
            {
                toast.text = queued.Dequeue();
                Shown++;
                toastUntil = now + ToastSeconds;
                toastCard.transform.SetAsLastSibling();
            }
            bool show = !paused && now < toastUntil;
            if (toastCard.gameObject.activeSelf != show) toastCard.gameObject.SetActive(show);
        }

        /// <summary>Announces coins earned; several gains close together become one "+N" toast.</summary>
        public void Coins(int amount)
        {
            if (!Opening.Enabled || amount == 0) return;
            coinGain += amount;
            coinGainAt = Time.unscaledTime;
        }

        public void Notify(string message)
        {
            if (string.IsNullOrEmpty(message)) return;
            if (Opening.Enabled) { queued.Enqueue(message); Enqueued++; return; }
            toastCard.transform.SetAsLastSibling();
            toast.text = message;
            toastUntil = Time.unscaledTime + 5;
        }
        public void Refresh()
        {
            var save = GameSaveManager.Instance;
            // The menu rail waits until the intro is done, so the first minute stays uncluttered.
            if (drawer != null && drawer.gameObject.activeSelf != save.Data.tutorialCompleted) drawer.gameObject.SetActive(save.Data.tutorialCompleted);
            if (rail != null && rail.gameObject.activeSelf != (drawerOpen && save.Data.tutorialCompleted)) rail.gameObject.SetActive(drawerOpen && save.Data.tutorialCompleted);
            targetCoins = save.Data.chemCoins;
            if (Opening.Enabled)
            {
                // No XP, streak, combo, rank text or mission card: coins (once earned) and the journal (once made).
                bool journal = Opening.ShowJournal;
                if (drawer.gameObject.activeSelf != journal) drawer.gameObject.SetActive(journal);
                if (!journal && rail.gameObject.activeSelf) rail.gameObject.SetActive(false);
                if (statsRect.gameObject.activeSelf != Opening.ShowCoins) statsRect.gameObject.SetActive(Opening.ShowCoins);
                bool key = Opening.ShowCoins && Opening.LabOpen;
                if (labKey.gameObject.activeSelf != key) labKey.gameObject.SetActive(key);
                streak.transform.parent.gameObject.SetActive(false);
                combo.transform.parent.gameObject.SetActive(false);
                statsRect.sizeDelta = new Vector2(196, statsRect.sizeDelta.y); // clear of the 640 banner on a 1280 screen
                return;
            }
            streak.text = save.Data.currentDailyStreak + " დღე";
            xp.text = LabProgress.ReputationTitles[LabProgress.ReputationLevel];
            combo.text = save.Combo >= 3 ? "×" + save.ComboMultiplier.ToString("0.0", CultureInfo.InvariantCulture) : save.Combo.ToString();
            title.text = "წოდება";
            // Streak and combo only matter on the advanced floor; a beginner sees just the coins.
            bool advanced = Curriculum.Complete;
            streak.transform.parent.gameObject.SetActive(advanced);
            combo.transform.parent.gameObject.SetActive(advanced);
            statsRect.sizeDelta = new Vector2(advanced ? 760 : 380, statsRect.sizeDelta.y);
            bool tutorial = game.Tutorial.Step != TutorialManager.TutorialStep.Completed;
            int found = Mixing.Results.Count(r => LabProgress.Owns(r.ID));
            taskTitle.text = tutorial ? "პირველი დღე ლაბორატორიაში" : "შეკვეთები " + (Orders.PerDay - Orders.Left) + "/" + Orders.PerDay + " • აღმოჩენები " + found + "/" + Mixing.Results.Length;
            objective.text = game.Tutorial.Objective;
            float amount = tutorial ? 0.1f : (Orders.PerDay - Orders.Left) / (float)Orders.PerDay;
            if (Missions.Steering)
            {
                taskTitle.text = "მისია • " + Missions.Current.Title;
                objective.text = Missions.Step.Text();
                amount = (Missions.StepIndex + 0.15f) / Missions.Current.Steps.Length;
            }
            else if (game.Personal != null && game.Personal.Inside)
            {
                taskTitle.text = "შენი ლაბორატორია";
                objective.text = "მიდი მბზინავ ხელსაწყოსთან და სცადე ცდა.";
            }
            progress.rectTransform.anchorMax = new Vector2(amount, 1);
        }
        private static void Anchor(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }
        private static void PlaceText(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }
        private void OnDestroy()
        {
            if (GameSaveManager.Instance != null) GameSaveManager.Instance.Changed -= Refresh;
            if (game != null && game.Tutorial != null) game.Tutorial.Changed -= Refresh;
        }
    }

    /// <summary>Makes a HUD panel see-through while the player (or what the camera is showing) is behind it.</summary>
    public sealed class HudFade : MonoBehaviour
    {
        private LabGame game;
        private CanvasGroup group;
        private RectTransform rect;
        private readonly Vector3[] corners = new Vector3[4];
        public void Initialize(LabGame lab)
        {
            game = lab;
            rect = (RectTransform)transform;
            group = GetComponent<CanvasGroup>();
            if (group == null) group = gameObject.AddComponent<CanvasGroup>();
        }
        private void LateUpdate()
        {
            var camera = Camera.main;
            if (camera == null || game.player == null) return;
            rect.GetWorldCorners(corners);
            var panel = Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
            Vector3 feet = game.player.transform.position;
            Vector2 a = camera.WorldToScreenPoint(feet + new Vector3(-0.7f, -0.2f)), b = camera.WorldToScreenPoint(feet + new Vector3(0.7f, 2.9f));
            var body = Rect.MinMaxRect(a.x, a.y, b.x, b.y);
            float target = panel.Overlaps(body) ? 0.22f : 1f;
            group.alpha = Mathf.MoveTowards(group.alpha, target, Time.unscaledDeltaTime * 4);
        }
    }

    /// <summary>Keeps a corner-anchored UI element clear of notches and rounded corners (Screen.safeArea).</summary>
    public sealed class SafeInset : MonoBehaviour
    {
        private RectTransform rect;
        private Vector2 home;
        private Rect seen;
        /// <summary>Checks only: a pretend screen (pixels) and its safe area, for notch and aspect layouts without a device.</summary>
        public static Rect? Simulated;
        public static Vector2 SimulatedScreen;
        public static Rect Area => Simulated ?? Screen.safeArea;
        public static Vector2 ScreenSize => Simulated != null ? SimulatedScreen : new Vector2(Screen.width, Screen.height);
        private void Start() { rect = (RectTransform)transform; home = rect.anchoredPosition; Apply(); }
        private void Update() { if (Area != seen) Apply(); }
        public void Apply()
        {
            seen = Area;
            var canvas = GetComponentInParent<Canvas>();
            float scale = canvas != null ? canvas.rootCanvas.scaleFactor : 1;
            if (scale <= 0) return;
            var screen = ScreenSize;
            float left = seen.xMin, right = screen.x - seen.xMax, bottom = seen.yMin, top = screen.y - seen.yMax;
            var a = rect.anchorMin;
            var shift = new Vector2(a.x < 0.5f ? left : a.x > 0.5f ? -right : 0, a.y < 0.5f ? bottom : a.y > 0.5f ? -top : 0) / scale;
            rect.anchoredPosition = home + shift;
        }
    }
}
