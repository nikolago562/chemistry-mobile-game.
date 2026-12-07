using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    public sealed class CharacterCreationUI : MonoBehaviour
    {
        public TMP_InputField NameInput { get; private set; }
        public int Skin { get; private set; }
        public int Hair { get; private set; }
        public int Shirt { get; private set; }
        public bool IsOpen => window != null;
        private LabGame game;
        private LabWindow window;
        private Action ready;
        private Material previewMaterial;
        private Image portrait;
        private TMP_Text previewName, error;
        private readonly List<Sprite> previewFrames = new List<Sprite>();
        private readonly List<Action> refreshChoices = new List<Action>();
        private int direction;

        public void Initialize(LabGame lab) => game = lab;
        public void Begin(Action onReady)
        {
            if (GameSaveManager.Instance.Data.profileCompleted) { onReady?.Invoke(); return; }
            if (window != null) return;
            Build(onReady);
        }

        /// <summary>The redesign's lab ID card (02 beat 4): the same editor, at minute 4, with a dice name and the "I know chemistry" toggle.</summary>
        public void OpenIdCard(Action printed)
        {
            if (window != null) return;
            BuildCard(printed);
        }

        private bool idCard;
        public bool KnowsChemistry { get; set; }
        public int HairStyle { get; set; }
        private Image hairPreview;

        private void Load(Action onReady, bool asCard)
        {
            idCard = asCard;
            ready = onReady;
            var data = GameSaveManager.Instance.Data;
            SelectAppearance(data.skinTone, data.hairColor, data.shirtColor);
            KnowsChemistry = data.knowsChemistry;
            HairStyle = Mathf.Clamp(data.hairStyle, 0, PlayerAppearance.HairStyles.Length - 1);
        }

        /// <summary>The appearance editor (05 §5.13): full screen, the live preview on the left and 88 px swatches on the right.</summary>
        private void BuildCard(Action onReady)
        {
            Load(onReady, true);
            // Only the first print is asked whether beginner hints are wanted, and only it cannot be backed out of.
            bool first = Opening.Beat <= Opening.Beats.IdCard;
            window = BenchScene.Screen("ლაბორატორიის ბარათი", out var bar);
            window.CanClose = !first;
            bar.GetChild(0).gameObject.SetActive(!first);
            window.Closed = () => { window = null; Cleanup(); };
            var split = LabUI.Row(window.Body, "პერსონაჟის შექმნა", 20);
            split.childForceExpandHeight = true;
            LabUI.FlexibleHeight(split.gameObject);
            var card = LabUI.Card(split.transform, "მოსწავლის ბარათი", UiTokens.Paper, 12);
            LabUI.Size(card.gameObject, 0, 340, 0);
            LabUI.FlexibleHeight(Photo(card.transform, 1.5f).gameObject);
            var turn = LabUI.Row(card.transform, "ბრუნი", 8); turn.childForceExpandWidth = true;
            LabUI.Size(turn.gameObject, UiTokens.Secondary);
            LabUI.Secondary(turn.transform, "←", () => Turn(-1), UiTokens.Secondary);
            LabUI.Secondary(turn.transform, "→", () => Turn(1), UiTokens.Secondary);

            var settings = LabUI.Column(split.transform, "შენი არჩევანი", 8);
            LabUI.Size(settings.gameObject, 0, -1, 1);
            var nameRow = LabUI.Row(settings.transform, "სახელი", 8);
            LabUI.Size(nameRow.gameObject, UiTokens.Secondary);
            NameInput = LabUI.Input(nameRow.transform, "შენი სახელი…");
            if (!first) NameInput.SetTextWithoutNotify(GameSaveManager.Instance.Data.playerName);
            // The dice: a random Georgian first name, for players who don't want to type.
            var dice = LabUI.Secondary(nameRow.transform, "?", RollName, UiTokens.Secondary);
            LabUI.Size(dice.gameObject, UiTokens.Secondary, UiTokens.Icon, 0);
            RestrictName();
            Choices(settings.transform, "კანი", PlayerAppearance.Skin, () => Skin, value => Skin = value, UiTokens.Icon);
            Choices(settings.transform, "ფერი", PlayerAppearance.Hair, () => Hair, value => Hair = value, UiTokens.Icon);
            HairStyles(settings.transform);
            Choices(settings.transform, "ხალათი", PlayerAppearance.Shirt, () => Shirt, value => Shirt = value, UiTokens.Icon);
            var footer = LabUI.Row(settings.transform, "დაბეჭდვა", 12);
            LabUI.Size(footer.gameObject, UiTokens.Primary);
            if (first)
            {
                // Turns off beginner hints only; the lab, the goal, the shop and Ana are the game, never skipped (02 §8).
                Button toggle = null;
                toggle = LabUI.Secondary(footer.transform, "ქიმია უკვე ვიცი", () => { KnowsChemistry = !KnowsChemistry; LabUI.Mark(toggle, KnowsChemistry ? LabIcon.Check : (LabIcon?)null); }, UiTokens.Secondary);
            }
            var print = LabUI.Button(footer.transform, "ბარათის დაბეჭდვა", () => Confirm(), UiTokens.Primary);
            print.GetComponent<Image>().color = UiTokens.Accent;
            BenchScene.Ink(print, UiTokens.Minimum, UiTokens.Body);
            NameInput.onSubmit.AddListener(_ => Confirm());
            RefreshPreview();
        }

        /// <summary>The ID card itself (05 §5.12): portrait, name, rank, stamps, first discovery and „შეცვლა".</summary>
        public void OpenView()
        {
            if (window != null) return;
            Load(null, true);
            var data = GameSaveManager.Instance.Data;
            window = BenchScene.Screen("ბარათი", out _);
            window.Closed = () => { window = null; Cleanup(); };
            var card = LabUI.Row(LabUI.Card(window.Body, "ბარათი", UiTokens.Paper, 28).transform, "ბარათი", 32);
            LabUI.FlexibleHeight(card.transform.parent.gameObject); LabUI.FlexibleHeight(card.gameObject);
            LabUI.Size(Photo(card.transform, 1.5f).gameObject, 380, 340, 0);
            var copy = LabUI.Column(card.transform, "აღწერა", 14);
            LabUI.Size(copy.gameObject, 380, -1, 1);
            LabUI.Text(copy.transform, Opening.LabTitle, UiTokens.Label, LabUI.Muted);
            var name = LabUI.Text(copy.transform, data.playerName, UiTokens.Display, UiTokens.Ink); name.richText = false; name.fontStyle = FontStyles.Bold;
            LabUI.Text(copy.transform, LabProgress.RankTitles[Mathf.Clamp(data.rank, 0, LabProgress.RankTitles.Length - 1)], UiTokens.Title, RankInk).fontStyle = FontStyles.Bold;
            LabUI.Text(copy.transform, "პირველი აღმოჩენა: სპილოს კბილის პასტა", UiTokens.Body, UiTokens.Ink);
            var stamps = LabUI.Object(copy.transform, "ბეჭდები", typeof(GridLayoutGroup)).GetComponent<GridLayoutGroup>();
            stamps.cellSize = new Vector2(240, 48); stamps.spacing = new Vector2(16, 14);
            foreach (var id in data.stamps)
                if (StampNames.TryGetValue(id, out var label)) Stamp(stamps.transform, label);
            var change = LabUI.Button(window.Body, "შეცვლა", () => { window.Close(); OpenIdCard(() => game.Personal.SetDoorName(Opening.LabTitle)); }, UiTokens.Primary);
            change.GetComponent<Image>().color = UiTokens.Accent;
            BenchScene.Ink(change, UiTokens.Minimum, UiTokens.Body);
            RefreshPreview();
        }
        // shortcut: the two stamps the game gives today; Phase 4 brings the full table of twelve.
        private static readonly Dictionary<string, string> StampNames = new Dictionary<string, string> { { "researcher", "მკვლევარი" }, { "legend", "სკოლის ლეგენდა" } };

        private static void Stamp(Transform parent, string label)
        {
            var ring = LabUI.Panel(parent, "ბეჭედი", new Color(RankInk.r, RankInk.g, RankInk.b, 0.18f));
            ring.transform.localRotation = Quaternion.Euler(0, 0, -4);
            var text = LabUI.Text(ring.transform, label, UiTokens.Label, RankInk);
            text.fontStyle = FontStyles.Bold; text.alignment = TextAlignmentOptions.Center;
            LabUI.Fill(text.rectTransform, 4);
        }

        /// <summary>The player's photo with the chosen hair on it; <paramref name="scale"/> grows the 176 px picture.</summary>
        private Image Photo(Transform parent, float scale)
        {
            var photo = LabUI.Panel(parent, "ფოტო", LabUI.Navy);
            portrait = LabUI.Object(photo.transform, "პიქსელური პერსონაჟი", typeof(Image)).GetComponent<Image>();
            portrait.preserveAspect = true; portrait.raycastTarget = false;
            var pr = portrait.rectTransform; pr.anchorMin = pr.anchorMax = new Vector2(0.5f, 0.5f); pr.sizeDelta = new Vector2(176, 176);
            // The photo crops frame rows 8–23 at 11 UI px a pixel; the overlay starts at row 6, so 2 pixels above.
            hairPreview = LabUI.Object(portrait.transform, "ვარცხნილობა", typeof(Image)).GetComponent<Image>();
            hairPreview.raycastTarget = false;
            var h = hairPreview.rectTransform; h.anchorMin = h.anchorMax = h.pivot = new Vector2(0.5f, 1); h.anchoredPosition = new Vector2(0, 22); h.sizeDelta = new Vector2(176, 132);
            photoScale = scale;
            LoadFrames();
            return photo;
        }
        private float photoScale = 1;
        /// <summary>The preview breathes (its idle), unless motion is reduced.</summary>
        private void Update()
        {
            if (window == null || !idCard || portrait == null) return;
            portrait.transform.localScale = new Vector3(photoScale, photoScale * (Juice.Calm ? 1 : 1 + 0.015f * Mathf.Sin(Time.unscaledTime * 3)), 1);
        }

        private void LoadFrames()
        {
            var source = game.player.transform.Find("Sprite").GetComponent<SpriteRenderer>();
            previewMaterial = new Material(source.sharedMaterial);
            previewMaterial.SetFloat("_HasCoat", 0);
            portrait.material = previewMaterial;
            var texture = source.sprite.texture;
            for (int row = 0; row < 8; row++)
                previewFrames.Add(PixelArt.Keep(texture, new Rect(8, texture.height - row * 32 - 24, 16, 16), Vector2.one * 0.5f, 8));
        }

        private void RestrictName()
        {
            NameInput.characterLimit = 18;
            NameInput.textComponent.richText = false;
            NameInput.onValidateInput = (text, index, c) => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) || c == '-' || c == '\'' ? c : '\0';
        }

        /// <summary>The printed card slides up, waits a moment and flies into the journal button.</summary>
        private System.Collections.IEnumerator Print(string name)
        {
            if (Juice.Calm) yield break;
            var card = LabUI.Panel(LabUI.Root, "დაბეჭდილი ბარათი", UiTokens.Paper);
            var r = card.rectTransform; r.sizeDelta = new Vector2(360, 200);
            var text = LabUI.Text(card.transform, "<b>" + name + "</b>\n" + Opening.LabTitle, UiTokens.Body, UiTokens.Ink);
            text.alignment = TextAlignmentOptions.Center; LabUI.Fill(text.rectTransform, 16);
            AudioManager.Instance?.Milestone();
            var root = ((RectTransform)LabUI.Root).rect;
            Vector2 below = new Vector2(0, -root.height / 2 - 120), corner = new Vector2(-root.width / 2 + 60, root.height / 2 - 58);
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 0.5f) { r.anchoredPosition = Vector2.Lerp(below, Vector2.zero, Mathf.SmoothStep(0, 1, t)); yield return null; }
            yield return new WaitForSecondsRealtime(0.5f);
            text.gameObject.SetActive(false);
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 0.5f)
            {
                r.anchoredPosition = Vector2.Lerp(Vector2.zero, corner, t * t); r.localScale = Vector3.one * Mathf.Lerp(1, 0.15f, t);
                yield return null;
            }
            Destroy(card.gameObject);
        }

        private void Build(Action onReady)
        {
            Load(onReady, false);
            window = LabUI.Window("აკადემიაში რეგისტრაცია", 1020, 650, false);
            var intro = LabUI.Text(window.Body, "კეთილი იყოს შენი მობრძანება ქიმიის აკადემიაში! შეავსე მოსწავლის ბარათი.", 20, LabUI.Muted);
            LabUI.Size(intro.gameObject, 30);
            var split = LabUI.Row(window.Body, "პერსონაჟის შექმნა", 26);
            LabUI.FlexibleHeight(split.gameObject);
            // The student card: a green strip with the academy's name, a photo and the name on it.
            var card = LabUI.Card(split.transform, "მოსწავლის ბარათი", LabUI.Paper, 0);
            LabUI.Size(card.gameObject, 372, 330, 0);
            card.GetComponent<VerticalLayoutGroup>().spacing = 8;
            card.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 14);
            LabUI.Shadow(card, 8);
            var strip = LabUI.Panel(card.transform, "ზოლი", LabUI.Green); LabUI.Size(strip.gameObject, 46);
            var stripText = LabUI.Text(strip.transform, "<b>ქიმიის აკადემია</b>  <size=18>• მოსწავლის ბარათი</size>", 18, Color.white);
            stripText.alignment = TextAlignmentOptions.Center; LabUI.Fill(stripText.rectTransform, 6);
            var photo = LabUI.Panel(card.transform, "ფოტო", LabUI.Navy); LabUI.Size(photo.gameObject, 196);
            var light = UIArt.Picture(photo.transform, "შუქი", DecorArt.Soft(), new Vector2(300, 300), new Color(0.55f, 0.85f, 0.75f, 0.35f));
            portrait = LabUI.Object(photo.transform, "პიქსელური პერსონაჟი", typeof(Image)).GetComponent<Image>();
            portrait.preserveAspect = true;
            portrait.raycastTarget = false;
            var pr = portrait.rectTransform; pr.anchorMin = pr.anchorMax = new Vector2(0.5f, 0.5f); pr.sizeDelta = new Vector2(176, 176);
            hairPreview = null;
            LoadFrames();
            var turnLeft = LabUI.Secondary(photo.transform, "←", () => Turn(-1)); Corner(turnLeft, 0);
            var turnRight = LabUI.Secondary(photo.transform, "→", () => Turn(1)); Corner(turnRight, 1);
            previewName = LabUI.Text(card.transform, "შენი ქიმიკოსი", 26, LabUI.Ink);
            previewName.richText = false; previewName.fontStyle = FontStyles.Bold;
            previewName.alignment = TextAlignmentOptions.Center;
            LabUI.Size(previewName.gameObject, 34);
            var note = LabUI.Text(card.transform, "კლასი: დამწყები ქიმიკოსი  •  № " + (1000 + UnityEngine.Random.Range(1, 9000)) + "\nხალათს პირველ დღეს კარადაში მიიღებ", 14, LabUI.Muted);
            note.alignment = TextAlignmentOptions.Center;
            LabUI.Size(note.gameObject, 40);
            var settings = LabUI.Column(split.transform, "შენი არჩევანი", 10);
            LabUI.Size(settings.gameObject, 350, -1, 1);
            LabUI.Size(LabUI.Text(settings.transform, "რა გქვია?", 23).gameObject, 30);
            NameInput = LabUI.Input(settings.transform, "შენი სახელი…");
            RestrictName();
            NameInput.onValueChanged.AddListener(value =>
            {
                previewName.text = string.IsNullOrWhiteSpace(value) ? "შენი ქიმიკოსი" : value.Trim();
                if (error != null)
                {
                    error.text = "სახელი და გარეგნობა შენს პროგრესთან ერთად შეინახება.";
                    error.color = LabUI.Muted;
                }
            });
            Choices(settings.transform, "კანის ტონი", PlayerAppearance.Skin, () => Skin, value => Skin = value);
            Choices(settings.transform, "თმის ფერი", PlayerAppearance.Hair, () => Hair, value => Hair = value);
            Choices(settings.transform, "მაისურის ფერი", PlayerAppearance.Shirt, () => Shirt, value => Shirt = value);
            error = LabUI.Text(window.Body, "სახელი და გარეგნობა შენს პროგრესთან ერთად შეინახება.", 16, LabUI.Muted);
            LabUI.Size(error.gameObject, 30);
            var footer = LabUI.Row(window.Body, "დაწყება");
            var tip = LabUI.Text(footer.transform, "შენი არჩევანი • შენი თავგადასავალი", 17, LabUI.Muted);
            LabUI.Size(tip.gameObject, 48, -1, 1);
            LabUI.Size(LabUI.Button(footer.transform, "ლაბორატორიაში შესვლა", () => Confirm(), 56).gameObject, 56, 300, 0);
            NameInput.onSubmit.AddListener(_ => Confirm());
            RefreshPreview();
        }

        private void Choices(Transform parent, string label, Color[] colors, Func<int> selected, Action<int> set, float size = 52)
        {
            var row = LabUI.Row(parent, label, 8);
            LabUI.Size(row.gameObject, size > 60 ? size : 60);
            var name = LabUI.Text(row.transform, label, 19, LabUI.Ink); name.fontStyle = FontStyles.Bold; name.alignment = TextAlignmentOptions.MidlineLeft;
            LabUI.Size(name.gameObject, 52, -1, 1);
            for (int i = 0; i < colors.Length; i++)
            {
                int choice = i;
                var button = LabUI.Button(row.transform, "", () => { set(choice); RefreshPreview(); Juice.Bounce(row.transform.GetChild(choice + 1)); }, size);
                LabUI.Size(button.gameObject, size, size, 0);
                var image = button.GetComponent<Image>();
                image.sprite = UIArt.Swatch; image.type = Image.Type.Simple; image.color = colors[i]; image.preserveAspect = true;
                var mark = UIArt.Picture(button.transform, "არჩეული", UIArt.SelectRing, Vector2.one * (size + 12), LabUI.Gold);
                button.GetComponentInChildren<TMP_Text>().text = "";
                refreshChoices.Add(() => mark.enabled = selected() == choice);
            }
        }
        /// <summary>Six hair styles, each button showing its own shape in the chosen colour.</summary>
        private void HairStyles(Transform parent)
        {
            var row = LabUI.Row(parent, "ვარცხნილობა", 8);
            LabUI.Size(row.gameObject, UiTokens.Icon);
            var name = LabUI.Text(row.transform, "თმა", 19, LabUI.Ink); name.fontStyle = FontStyles.Bold; name.alignment = TextAlignmentOptions.MidlineLeft;
            LabUI.Size(name.gameObject, 52, -1, 1);
            for (int i = 0; i < PlayerAppearance.HairStyles.Length; i++)
            {
                int choice = i;
                var button = LabUI.Button(row.transform, "", () => { HairStyle = choice; RefreshPreview(); Juice.Bounce(row.transform.GetChild(choice + 1)); }, UiTokens.Icon);
                LabUI.Size(button.gameObject, UiTokens.Icon, UiTokens.Icon, 0);
                button.GetComponent<Image>().color = LabUI.Paper;
                var shape = LabUI.Object(button.transform, "ფორმა", typeof(Image)).GetComponent<Image>();
                shape.raycastTarget = false; shape.preserveAspect = true;
                LabUI.Fill(shape.rectTransform, 6);
                var mark = UIArt.Picture(button.transform, "არჩეული", UIArt.SelectRing, Vector2.one * 100, LabUI.Gold);
                var label = button.GetComponentInChildren<TMP_Text>();
                label.text = choice == 0 ? "–" : "";
                refreshChoices.Add(() =>
                {
                    mark.enabled = HairStyle == choice;
                    shape.sprite = PlayerAppearance.HairSprite(choice); shape.enabled = shape.sprite != null;
                    shape.color = PlayerAppearance.Hair[Hair];
                });
            }
        }

        /// <summary>The turn buttons sit in the photo's lower corners.</summary>
        private static void Corner(Button button, int side)
        {
            button.GetComponent<LayoutElement>().ignoreLayout = true;
            var r = (RectTransform)button.transform;
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(side, 0);
            r.anchoredPosition = new Vector2(side == 0 ? 8 : -8, 8); r.sizeDelta = new Vector2(48, 40);
        }
        public void SelectAppearance(int skin, int hair, int shirt)
        {
            Skin = Mathf.Clamp(skin, 0, PlayerAppearance.Skin.Length - 1); Hair = Mathf.Clamp(hair, 0, PlayerAppearance.Hair.Length - 1); Shirt = Mathf.Clamp(shirt, 0, PlayerAppearance.Shirt.Length - 1);
            RefreshPreview();
        }
        private void Turn(int amount) { direction = (direction + amount + 8) % 8; RefreshPreview(); }
        private void RefreshPreview()
        {
            if (previewMaterial == null) return;
            PlayerAppearance.Apply(previewMaterial, Skin, Hair, Shirt);
            portrait.sprite = previewFrames[direction];
            if (hairPreview != null)
            {
                hairPreview.sprite = PlayerAppearance.HairSprite(HairStyle);
                hairPreview.enabled = hairPreview.sprite != null;
                hairPreview.color = PlayerAppearance.Hair[Hair];
            }
            foreach (var refresh in refreshChoices) refresh();
        }
        private static readonly Color RankInk = new Color32(176, 122, 30, 255); // the rank is gold ink, coral stays for errors
        public void RollName()
        {
            NameInput.text = Georgian.DiceNames[UnityEngine.Random.Range(0, Georgian.DiceNames.Length)];
            Juice.Bounce(NameInput.transform);
        }

        public bool Confirm()
        {
            if (window == null) return false;
            string name = string.Join(" ", NameInput.text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
            // The card never refuses to print: an empty name takes the dice's pick.
            if (name.Length == 0 && idCard) { RollName(); name = NameInput.text; }
            if (name.Length == 0)
            {
                error.text = "ჯერ შენი სახელი ჩაწერე.";
                error.color = LabUI.Coral;
                NameInput.ActivateInputField();
                return false;
            }
            var save = GameSaveManager.Instance;
            save.Data.playerName = name;
            save.Data.skinTone = Skin; save.Data.hairColor = Hair; save.Data.shirtColor = Shirt;
            save.Data.profileCompleted = true;
            if (idCard) { save.Data.knowsChemistry = KnowsChemistry; save.Data.hairStyle = HairStyle; }
            save.Commit();
            window.CanClose = true;
            window.Close();
            window = null;
            Cleanup();
            if (idCard) game.StartCoroutine(Print(name));
            // Cleared first: the next card can open from inside the callback.
            var then = ready; ready = null;
            then?.Invoke();
            return true;
        }
        private void Cleanup()
        {
            if (previewMaterial != null) Destroy(previewMaterial);
            previewMaterial = null;
            foreach (var frame in previewFrames) Destroy(frame);
            previewFrames.Clear(); refreshChoices.Clear();
        }
        private void OnDestroy() => Cleanup();
    }
}

