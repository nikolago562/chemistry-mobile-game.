using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// The redesign's journal (≡, 05 §5.9): five big tiles — Ideas, Collection, ID card, Map, Settings — and nothing else.
    /// The map (§5.14) and settings (§5.15) pages live here too. Redesign only; the old flow keeps its menu rail.
    /// </summary>
    public static class JournalHub
    {
        private static LabGame Game => LabGame.Instance;
        private static GameSaveData Data => GameSaveManager.Instance.Data;

        public static void Open()
        {
            var window = BenchScene.Screen("ჟურნალი", out _);
            var row = LabUI.Row(window.Body, "გვერდები", 24);
            row.childAlignment = TextAnchor.MiddleCenter; row.childForceExpandWidth = false;
            LabUI.FlexibleHeight(row.gameObject);
            Tile(row.transform, "იდეები", LabIcon.Flask, () => { window.Close(); Ideas(); });
            Tile(row.transform, "კოლექცია", LabIcon.Trophy, () => { window.Close(); CollectionScreen.Open(); });
            Tile(row.transform, "ბარათი", LabIcon.Coat, () => { window.Close(); Game.Profile.OpenView(); });
            Tile(row.transform, "რუკა", LabIcon.Book, () => { window.Close(); Map(); });
            Tile(row.transform, "პარამეტრები", LabIcon.Gear, () => { window.Close(); Settings(); });
        }

        private static void Tile(Transform parent, string label, LabIcon icon, Action open)
        {
            var tile = LabUI.Button(parent, label, open, 200);
            tile.GetComponent<Image>().color = UiTokens.Paper;
            LabUI.Size(tile.gameObject, 200, 200, 0);
            var art = LabUI.Icon(tile.transform, icon, Color.white);
            var r = art.rectTransform; r.anchorMin = r.anchorMax = new Vector2(0.5f, 1); r.anchoredPosition = new Vector2(0, -64); r.sizeDelta = new Vector2(88, 88);
            var text = tile.GetComponentInChildren<TMP_Text>();
            text.color = UiTokens.Ink; text.alignment = TextAlignmentOptions.Bottom; text.fontSizeMin = UiTokens.Minimum; text.fontSizeMax = UiTokens.Body;
        }

        /// <summary>The ideas page (05 §5.10): up to three, each with "show me", which sets the trail and never walks.</summary>
        public static void Ideas() =>
            CompletionCard.Ideas("რა შემიძლია გავაკეთო?", Chapters.Ideas, idea => { Chapters.Focus = idea.ID; GoalBanner.Instance?.ShowMe(); }, null);

        // ------------------------------------------------------------------ map

        private static readonly string[] Rooms = { "lab", "classroom", "hallway", "storage", "reading", "greenhouse", "exhibition" };

        /// <summary>A schematic school: open rooms coloured, locked ones grey with the reason; a tap sets the trail, "სწრაფად" travels.</summary>
        public static void Map()
        {
            var window = BenchScene.Screen("რუკა", out _);
            var grid = LabUI.Object(window.Body, "ოთახები", typeof(GridLayoutGroup)).GetComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(290, 250); grid.spacing = new Vector2(16, 16);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount = 4;
            grid.childAlignment = TextAnchor.MiddleCenter;
            LabUI.FlexibleHeight(grid.gameObject);
            foreach (var id in Rooms)
            {
                bool open = id == "lab" ? Opening.LabOpen : SchoolAreas.Unlocked(id);
                string name = id == "lab" ? Opening.LabTitle : SchoolAreas.NameOf(id);
                var card = LabUI.Card(grid.transform, id, open ? UiTokens.Sage : new Color32(196, 196, 188, 255), 12);
                var title = LabUI.Text(card.transform, name, UiTokens.Title, UiTokens.Ink);
                title.fontStyle = FontStyles.Bold; title.alignment = TextAlignmentOptions.Center;
                title.enableAutoSizing = true; title.fontSizeMin = UiTokens.Label; title.fontSizeMax = UiTokens.Title;
                LabUI.Size(title.gameObject, 76);
                string line = !open ? (id == "lab" ? "ჯერ მასწავლებელს მიჰყევი" : "საჭიროა წოდება: " + LabProgress.RankTitles[Mathf.Clamp(SchoolAreas.Def(id).Reputation, 0, LabProgress.RankTitles.Length - 1)])
                    : id == "lab" || id == "classroom" || id == "hallway" ? "" : SchoolAreas.PurposeOf(id);
                var why = LabUI.Text(card.transform, line, UiTokens.Minimum, UiTokens.Ink); why.alignment = TextAlignmentOptions.Center;
                LabUI.Size(why.gameObject, 50);
                if (!open) continue;
                string room = id;
                var row = LabUI.Row(card.transform, "ღილაკები", 8);
                LabUI.Size(row.gameObject, UiTokens.Secondary);
                var show = LabUI.Button(row.transform, "მაჩვენე", () => { Opening.MapPin = room; window.Close(); Trail.Instance?.Pulse(); }, UiTokens.Secondary);
                BenchScene.Ink(show, UiTokens.Minimum, UiTokens.Label);
                show.GetComponent<Image>().color = UiTokens.Paper;
                if (id != "lab")
                {
                    var quick = LabUI.Button(row.transform, "სწრაფად", () => { window.Close(); Quick(room); }, UiTokens.Secondary);
                    BenchScene.Ink(quick, UiTokens.Minimum, UiTokens.Label);
                    quick.GetComponent<Image>().color = UiTokens.Paper;
                }
            }
        }

        /// <summary>The map's quick trip: a 0.4 s fade, then straight to the room's door (lab first leaves it).</summary>
        private static void Quick(string room)
        {
            Game.StartCoroutine(ScreenFade.Through(() =>
            {
                if (Game.Personal.Inside) Game.Personal.Move(true);
                if (Game.Areas.Current != room) Game.Areas.Move(room);
                Game.HUD.Notify(SchoolAreas.NameOf(room));
            }));
        }

        // ------------------------------------------------------------------ continue screen

        /// <summary>Checks only: resume straight into the game.</summary>
        public static bool SkipContinue;

        /// <summary>The later-launch card over the live lab (05 §5.20): continue, settings, or a new game behind two confirms.</summary>
        public static void Continue()
        {
            if (SkipContinue) return;
            var window = CompletionCard.Show(Opening.LabTitle, (Data.chapter >= 1 ? Chapters.GoalTitle(Data.chapter) + "\n" : "") + Data.chemCoins + " ქიმქოინი", "გაგრძელება", null);
            var row = window.Body.Find("არჩევანი");
            void Side(string label, Action act)
            {
                var button = LabUI.Secondary(row, label, () => { window.Close(); act(); }, UiTokens.Secondary);
                button.GetComponent<Image>().color = UiTokens.Paper;
                BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label);
                LabUI.Size(button.gameObject, UiTokens.Secondary, 165, 0);
            }
            Side("პარამეტრები", Settings);
            // Deleting is never the quiet choice: back and "არა" both keep the save.
            Side("ახალი თამაში", () => CompletionCard.Show("ახალი თამაში?", "მიმდინარე პროგრესი წაიშლება.", "დავიწყებ თავიდან", () =>
                CompletionCard.Show("ნამდვილად წავშალო?", "ამის დაბრუნება შეუძლებელია.", "წაშლა", () => GameSaveManager.Instance.StartOver(), "არა", Continue), "არა", Continue));
        }

        // ------------------------------------------------------------------ settings

        public static void Settings()
        {
            var window = BenchScene.Screen("პარამეტრები", out _);
            var list = LabUI.Column(window.Body, "პარამეტრები", 10);
            LabUI.FlexibleHeight(list.gameObject);
            Toggle(list.transform, "მუსიკა და გარემოს ხმები", () => !Data.musicOff, v => Data.musicOff = !v);
            Toggle(list.transform, "ეფექტების ხმები", () => !Data.effectsOff, v => Data.effectsOff = !v);
            Toggle(list.transform, "საუბრის ხმა", () => !Data.blipsOff, v => Data.blipsOff = !v);
            Toggle(list.transform, "ნაკლები მოძრაობა", () => Data.reduceMotion, v => Data.reduceMotion = v);
            Toggle(list.transform, "ეკრანის რყევა", () => !Data.shakeOff, v => Data.shakeOff = !v);
            Toggle(list.transform, "მარცხენა ხელით თამაში", () => Data.leftHanded, v => Data.leftHanded = v);
            var sizes = LabUI.Row(list.transform, "ტექსტის ზომა", 10);
            LabUI.Size(sizes.gameObject, UiTokens.Secondary);
            var label = LabUI.Text(sizes.transform, "ტექსტის ზომა", UiTokens.Body, UiTokens.Ink);
            LabUI.Size(label.gameObject, UiTokens.Secondary, -1, 1);
            for (int i = 0; i < 3; i++)
            {
                int step = i;
                var b = LabUI.Button(sizes.transform, i == 0 ? "ჩვეული" : "+" + i * 2, () => { Data.textSize = step; Save(); window.Close(); Settings(); }, UiTokens.Secondary);
                b.GetComponent<Image>().color = Data.textSize == i ? UiTokens.Sage : UiTokens.Paper;
                BenchScene.Ink(b, UiTokens.Minimum, UiTokens.Label);
                LabUI.Size(b.gameObject, UiTokens.Secondary, 150, 0);
            }
            var about = LabUI.Text(list.transform, "პროგრესი ავტომატურად ინახება ამ ტელეფონზე. თამაში ინტერნეტს არ იყენებს და მონაცემებს არ აგროვებს.\n"
                + "შრიფტი: FiraGO (SIL Open Font License). სხვა გრაფიკისა და ხმების სია გამოშვებამდე შეივსება.", UiTokens.Minimum, LabUI.Muted);
            LabUI.Size(about.gameObject, 64);
        }

        private static void Toggle(Transform parent, string label, Func<bool> on, Action<bool> set)
        {
            Button button = null;
            button = LabUI.Button(parent, "", () => { set(!on()); Save(); Paint(button, label, on()); }, UiTokens.Secondary);
            LabUI.Size(button.gameObject, UiTokens.Secondary);
            BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Body);
            Paint(button, label, on());
        }

        private static void Paint(Button button, string label, bool on)
        {
            button.GetComponent<Image>().color = on ? UiTokens.Sage : UiTokens.Paper;
            button.GetComponentInChildren<TMP_Text>().text = label + ":  " + (on ? "ჩართულია" : "გამორთულია");
        }

        private static void Save() { GameSaveManager.Instance.Commit(); Apply(); }

        /// <summary>Puts the saved settings into effect: sound sources, the controls' side. Text size applies to screens opened after.</summary>
        public static void Apply()
        {
            if (GameSaveManager.Instance == null) return;
            if (AudioManager.Instance != null) foreach (var s in AudioManager.Instance.GetComponents<AudioSource>()) s.mute = Data.effectsOff;
            if (AmbientAudio.Instance != null) foreach (var s in AmbientAudio.Instance.GetComponentsInChildren<AudioSource>(true)) s.mute = Data.musicOff;
            TouchControls.Instance?.Mirror(Data.leftHanded);
        }
    }
}
