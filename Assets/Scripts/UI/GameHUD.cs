using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    public sealed class GameHUD : MonoBehaviour
    {
        private TMP_Text coins, toast;
        private Image toastCard;
        private LabGame game;
        private float toastUntil;
        private float displayedCoins;
        private int targetCoins;
        private int visibleCoins = -1;
        private RectTransform statsRect;

        public void Initialize(LabGame lab)
        {
            game = lab;
            var stats = LabUI.Row(LabUI.Root, "რესურსები", 10);
            Anchor((RectTransform)stats.transform, new Vector2(1, 1), new Vector2(-16 - UiTokens.Icon - 12, -14), new Vector2(196, 68)); // clear of the 640 banner on a 1280 screen
            coins = Stat(stats.transform, LabIcon.Coin, LabUI.Gold, "ქიმქოინები");
            stats.childForceExpandWidth = false;
            statsRect = Corner((RectTransform)stats.transform);

            toastCard = LabUI.Panel(LabUI.Root, "შეტყობინება", UiTokens.Worktop);
            Anchor(toastCard.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -128), new Vector2(520, 76));
            toastCard.gameObject.AddComponent<SafeInset>();
            LabUI.Shadow(toastCard);
            toast = LabUI.Text(toastCard.transform, "", UiTokens.Label, UiTokens.Paper);
            toast.enableAutoSizing = true;
            toast.fontSizeMin = UiTokens.Minimum;
            toast.fontSizeMax = UiTokens.Label;
            toast.overflowMode = TextOverflowModes.Ellipsis;
            LabUI.Fill(toast.rectTransform, 12);
            toast.alignment = TextAlignmentOptions.Center;
            toastCard.gameObject.SetActive(false);

            // The HUD (05 §5.1): the journal top-left, coins and the lab key top-right, the goal banner top-centre.
            JournalButton(); if (ConnectedLab.Compact) { DayClock.Hud(game, drawer); NextCard.Hud(game); }
#if UNITY_EDITOR || CHEMLAB_DEV
            DevRestart();
#endif
            LabKey();
            GoalBanner.Create(game);
            GameSaveManager.Instance.Changed += Refresh;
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
            labKey.GetComponent<Image>().color = UiTokens.Brass;
            Anchor((RectTransform)labKey.transform, new Vector2(1, 1), new Vector2(-16, -14), Vector2.one * UiTokens.Icon);
            labKey.GetComponentInChildren<TMP_Text>().text = "";
            var icon = LabUI.Icon(labKey.transform, LabIcon.Key, Color.white);
            Anchor(icon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 3), Vector2.one * 48);
            labKey.gameObject.AddComponent<HudFade>().Initialize(game);
            labKey.gameObject.AddComponent<SafeInset>();
        }

        /// <summary>Home is the bedroom in the connected lab, and the personal lab in the campaign.</summary>
        private bool AtHome => ConnectedLab.Active ? Bedroom.Inside : game.Personal.Inside;
        public void GoHome()
        {
            if (AtHome) { Notify(ConnectedLab.Active ? "შენს ოთახში ხარ." : "შენს ლაბორატორიაში ხარ."); return; }
            Opening.MapPin = "lab";
            Trail.Instance?.Pulse();
            homeward = true; homeSteps = 0;
        }

        /// <summary>One door at a time toward the lab; a stick touch, a window or arriving ends it.</summary>
        private void WalkHome()
        {
            if (!homeward) return;
            var player = game.player;
            if (AtHome || PlayerController.ReadMovement() != Vector2.zero || homeSteps > 8) { homeward = false; return; }
            // Wait out the arrival pause: a door reached during it refuses, and the player would stand in it.
            if (LabUI.AnyOpen || player.Walking || game.Areas.Settling) return;
            var door = HomeDoor();
            if (door == null) { homeward = false; return; }
            // Line up in front of the door first: the hallway's doors share one wall, and a slanted walk clips the doors on the way.
            Vector2 front = (Vector2)door.position + Vector2.down * 1.8f;
            player.WalkTo(Vector2.Distance(player.transform.position, front) > 0.5f ? front : (Vector2)door.position);
            homeSteps++;
        }

        private Transform HomeDoor()
        {
            string here = game.Areas.Current;
            if (here == "classroom") return ConnectedLab.Active ? game.Personal.ExitDoor : game.Personal.EntryDoor;
            string to = SchoolLayout.Toward(here, ConnectedLab.Active ? Bedroom.Area : "classroom");
            // The nearest one: the classroom's own hallway door stays active while the player is in a side room.
            Transform best = null;
            Vector2 at = game.player.transform.position;
            foreach (var door in FindObjectsByType<AreaDoor>(FindObjectsSortMode.None))
                if (door.To == to && door.isActiveAndEnabled && (best == null || Vector2.Distance(at, door.transform.position) < Vector2.Distance(at, best.position)))
                    best = door.transform;
            return best;
        }

        private RectTransform drawer;
        private void JournalButton()
        {
            drawer = LabUI.Button(LabUI.Root, "", JournalHub.Open, UiTokens.Icon).GetComponent<RectTransform>();
            drawer.name = "მენიუს ღილაკი";
            drawer.GetComponent<Image>().color = UiTokens.LightSage;
            Anchor(drawer, new Vector2(0, 1), new Vector2(16, -14), Vector2.one * UiTokens.Icon);
            Corner(drawer);
            var book = LabUI.Icon(drawer, LabIcon.Book, Color.white);
            Anchor(book.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 3), Vector2.one * 48);
        }

#if UNITY_EDITOR || CHEMLAB_DEV
        /// <summary>Developer-only: a small button that starts a new player with 10k coins (tap twice within 3 s).</summary>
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
            // Bottom: the top-centre band belongs to the goal banner.
            Anchor(rect, new Vector2(0.5f, 0), new Vector2(0, 8), new Vector2(150, 40));
            rect.gameObject.AddComponent<SafeInset>();
            label = button.GetComponentInChildren<TMP_Text>();
            label.text = "DEV: თავიდან";
            if (ConnectedLab.Active)
            {
                var times = LabUI.Button(LabUI.Root, "DEV: დრო", PlayTimes, 40).GetComponent<RectTransform>();
                times.name = "dev-times"; times.GetComponent<Image>().color = LabUI.Coral;
                Anchor(times, new Vector2(0.5f, 0), new Vector2(135, 8), new Vector2(110, 40)); times.gameObject.AddComponent<SafeInset>();
                var tests = LabUI.Button(LabUI.Root, ConnectedLab.Testing ? "DEV: ტესტი ●" : "DEV: ტესტი", DevTests.Open, 40).GetComponent<RectTransform>();
                tests.name = "dev-tests"; tests.GetComponent<Image>().color = LabUI.Coral;
                Anchor(tests, new Vector2(0.5f, 0), new Vector2(-150, 8), new Vector2(140, 40)); tests.gameObject.AddComponent<SafeInset>();
            }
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

        /// <summary>Developer-only: when this player met each new thing, for a watched playtest.</summary>
        private static void PlayTimes()
        {
            var data = GameSaveManager.Instance.Data; var pace = data.saltLab.pace;
            var window = LabUI.Window("თამაშის დრო " + Clock((int)data.playSeconds), 900, 640);
            var lines = new System.Text.StringBuilder(); int before = 0;
            for (int i = 0; i < pace.things.Count; i++) { lines.AppendLine(Clock(pace.at[i]) + "  (+" + Clock(pace.at[i] - before) + ")  " + pace.things[i]); before = pace.at[i]; }
            var text = LabUI.Text(LabUI.Scroll(window.Body), lines.ToString(), UiTokens.Body, UiTokens.Ink); text.alignment = TextAlignmentOptions.TopLeft;
            static string Clock(int s) => s / 60 + ":" + (s % 60).ToString("00");
        }
#endif

        private TMP_Text Stat(Transform parent, LabIcon kind, Color accent, string label)
        {
            var card = LabUI.Panel(parent, label, UiTokens.Enamel);
            LabUI.Size(card.gameObject, 68, -1, 1);
            var badge = LabUI.Panel(card.transform, "ნიშნის ფონი", UiTokens.Worktop);
            Anchor(badge.rectTransform, new Vector2(0, 0.5f), new Vector2(8, 0), new Vector2(40, 44));
            var icon = LabUI.Icon(badge.transform, kind, accent);
            Anchor(icon.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(32, 32));
            var caption = LabUI.Text(card.transform, label, UiTokens.Minimum, UiTokens.Ink);
            caption.enableAutoSizing = true;
            caption.fontSizeMin = UiTokens.Minimum;
            caption.fontSizeMax = UiTokens.Minimum;
            caption.textWrappingMode = TextWrappingModes.NoWrap;
            PlaceText(caption.rectTransform, new Vector2(56, -10), new Vector2(125, 22));
            var value = LabUI.Text(card.transform, "", UiTokens.Body, UiTokens.Ink);
            PlaceText(value.rectTransform, new Vector2(56, -32), new Vector2(125, 28));
            value.fontStyle = FontStyles.Bold;
            return value;
        }

        private void Update()
        {
            displayedCoins = Mathf.MoveTowards(displayedCoins, targetCoins, Time.unscaledDeltaTime * Mathf.Max(25, Mathf.Abs(targetCoins - displayedCoins) * 8));
            int roundedCoins = Mathf.RoundToInt(displayedCoins);
            if (visibleCoins != roundedCoins) { visibleCoins = roundedCoins; coins.SetText("{0}", roundedCoins); }
            UpdateQueue();
            WalkHome();
        }

        /// <summary>A corner panel fades when the player walks behind it and keeps clear of the notch.</summary>
        private RectTransform Corner(RectTransform rect)
        {
            rect.gameObject.AddComponent<HudFade>().Initialize(game);
            rect.gameObject.AddComponent<SafeInset>();
            return rect;
        }

        private readonly System.Collections.Generic.Queue<string> queued = new System.Collections.Generic.Queue<string>();
        private int coinGain;
        private float coinGainAt;
        public const float ToastSeconds = 2.5f;
        /// <summary>Messages waiting, and how many were shown (no notification is ever dropped).</summary>
        public int Queued => queued.Count;
        public int Shown { get; private set; }
        /// <summary>The toast on screen now (for the opening trace).</summary>
        public string LastToast { get; private set; } = "";
        public int Enqueued { get; private set; }
        public string Showing => toastCard.gameObject.activeSelf ? toast.text : "";

        /// <summary>One toast at a time for 2.5 s, held while a dialogue or a card is up; coin gains within 1 s merge.</summary>
        private void UpdateQueue()
        {
            float now = Time.unscaledTime;
            if (coinGain != 0 && now - coinGainAt > 1) { queued.Enqueue("+" + coinGain + " ქიმქოინი"); Enqueued++; coinGain = 0; }
            bool paused = ScreenFade.Busy || ScreenFade.Cinema || (game.Dialogue != null && game.Dialogue.IsOpen)
                || CompletionCard.IsOpen || LabWindow.PushingIn || Opening.Instance?.Stage.InvestigationOpen == true;
            if (paused) toastUntil += Time.unscaledDeltaTime;
            else if (now >= toastUntil && queued.Count > 0)
            {
                toast.text = LastToast = queued.Dequeue();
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
            if (amount == 0) return;
            coinGain += amount;
            coinGainAt = Time.unscaledTime;
        }

        public void Notify(string message)
        {
            if (string.IsNullOrEmpty(message)) return;
            queued.Enqueue(message); Enqueued++;
        }
        public void Refresh()
        {
            var save = GameSaveManager.Instance;
            targetCoins = save.Data.chemCoins;
            bool journal = Opening.ShowJournal;
            if (drawer.gameObject.activeSelf != journal) drawer.gameObject.SetActive(journal);
            if (statsRect.gameObject.activeSelf != Opening.ShowCoins) statsRect.gameObject.SetActive(Opening.ShowCoins);
            bool key = Opening.ShowCoins && Opening.LabOpen;
            if (labKey.gameObject.activeSelf != key) labKey.gameObject.SetActive(key);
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
