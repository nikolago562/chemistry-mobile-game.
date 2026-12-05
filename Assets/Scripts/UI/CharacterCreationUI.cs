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
            Build(onReady, false);
        }

        /// <summary>The redesign's lab ID card (02 beat 4): the same editor, at minute 4, with a dice name and the "I know chemistry" toggle.</summary>
        public void OpenIdCard(Action printed)
        {
            if (window != null) return;
            Build(printed, true);
        }

        private bool idCard;
        public bool KnowsChemistry { get; set; }
        public int HairStyle { get; set; }
        private Image hairPreview;

        private void Build(Action onReady, bool asCard)
        {
            idCard = asCard;
            ready = onReady;
            var data = GameSaveManager.Instance.Data;
            Skin = Mathf.Clamp(data.skinTone, 0, 3);
            Hair = Mathf.Clamp(data.hairColor, 0, 3);
            Shirt = Mathf.Clamp(data.shirtColor, 0, 3);
            KnowsChemistry = data.knowsChemistry;
            HairStyle = Mathf.Clamp(data.hairStyle, 0, PlayerAppearance.HairStyles.Length - 1);
            window = LabUI.Window(asCard ? "ლაბორატორიის ბარათი" : "აკადემიაში რეგისტრაცია", 1020, asCard ? 716 : 650, false);
            var intro = LabUI.Text(window.Body, asCard ? "შენი ლაბორატორიის ბარათი: სახელი და გარეგნობა." : "კეთილი იყოს შენი მობრძანება ქიმიის აკადემიაში! შეავსე მოსწავლის ბარათი.", 20, LabUI.Muted);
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
            if (asCard)
            {
                // The photo crops frame rows 8–23 at 11 UI px a pixel; the overlay starts at row 6, so 2 pixels above.
                hairPreview = LabUI.Object(portrait.transform, "ვარცხნილობა", typeof(Image)).GetComponent<Image>();
                hairPreview.raycastTarget = false;
                var h = hairPreview.rectTransform; h.anchorMin = h.anchorMax = h.pivot = new Vector2(0.5f, 1); h.anchoredPosition = new Vector2(0, 22); h.sizeDelta = new Vector2(176, 132);
            }
            var source = game.player.transform.Find("Sprite").GetComponent<SpriteRenderer>();
            previewMaterial = new Material(source.sharedMaterial);
            previewMaterial.SetFloat("_HasCoat", 0);
            portrait.material = previewMaterial;
            var texture = source.sprite.texture;
            for (int row = 0; row < 8; row++)
                previewFrames.Add(PixelArt.Keep(texture, new Rect(8, texture.height - row * 32 - 24, 16, 16), Vector2.one * 0.5f, 8));
            var turnLeft = LabUI.Secondary(photo.transform, "←", () => Turn(-1)); Corner(turnLeft, 0);
            var turnRight = LabUI.Secondary(photo.transform, "→", () => Turn(1)); Corner(turnRight, 1);
            previewName = LabUI.Text(card.transform, "შენი ქიმიკოსი", 26, LabUI.Ink);
            previewName.richText = false; previewName.fontStyle = FontStyles.Bold;
            previewName.alignment = TextAlignmentOptions.Center;
            LabUI.Size(previewName.gameObject, 34);
            var note = LabUI.Text(card.transform, idCard ? LabProgress.RankTitles[0] + "\nპირველი აღმოჩენა: სპილოს კბილის პასტა"
                : "კლასი: დამწყები ქიმიკოსი  •  № " + (1000 + UnityEngine.Random.Range(1, 9000)) + "\nხალათს პირველ დღეს კარადაში მიიღებ", idCard ? 18 : 14, LabUI.Muted);
            note.alignment = TextAlignmentOptions.Center;
            LabUI.Size(note.gameObject, 40);
            if (idCard)
            {
                // The rank stamp, inked at an angle across the photo's corner; it changes with each exhibition.
                var stamp = LabUI.Text(photo.transform, LabProgress.RankTitles[Mathf.Clamp(data.rank, 0, LabProgress.RankTitles.Length - 1)], UiTokens.Label, RankInk);
                stamp.fontStyle = FontStyles.Bold | FontStyles.UpperCase; stamp.alignment = TextAlignmentOptions.Center; stamp.textWrappingMode = TextWrappingModes.NoWrap;
                stamp.enableAutoSizing = true; stamp.fontSizeMin = UiTokens.Minimum; stamp.fontSizeMax = UiTokens.Label;
                var s = stamp.rectTransform; s.anchorMin = s.anchorMax = s.pivot = new Vector2(1, 1); s.anchoredPosition = new Vector2(-10, -16); s.sizeDelta = new Vector2(200, 32);
                s.localRotation = Quaternion.Euler(0, 0, -10);
                var ring = LabUI.Panel(stamp.transform, "ბეჭდის ჩარჩო", new Color(RankInk.r, RankInk.g, RankInk.b, 0.18f));
                LabUI.Fill(ring.rectTransform, -4); ring.transform.SetAsFirstSibling(); ring.raycastTarget = false;
            }

            var settings = LabUI.Column(split.transform, "შენი არჩევანი", 10);
            LabUI.Size(settings.gameObject, 350, -1, 1);
            LabUI.Size(LabUI.Text(settings.transform, idCard ? "სახელი" : "რა გქვია?", 23).gameObject, 30);
            var nameParent = idCard ? LabUI.Row(settings.transform, "სახელი", 8).transform : settings.transform;
            NameInput = LabUI.Input(nameParent, "შენი სახელი…");
            if (idCard)
            {
                // The dice: a random Georgian first name, for players who don't want to type.
                var dice = LabUI.Secondary(nameParent, "?", RollName, 60);
                LabUI.Size(dice.gameObject, 60, 64, 0);
            }
            NameInput.characterLimit = 18;
            NameInput.textComponent.richText = false;
            NameInput.onValidateInput = (text, index, c) => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) || c == '-' || c == '\'' ? c : '\0';
            NameInput.onValueChanged.AddListener(value =>
            {
                previewName.text = string.IsNullOrWhiteSpace(value) ? "შენი ქიმიკოსი" : value.Trim();
                if (error != null)
                {
                    error.text = "სახელი და გარეგნობა შენს პროგრესთან ერთად შეინახება.";
                    error.color = LabUI.Muted;
                }
            });
            Choices(settings.transform, idCard ? "კანი" : "კანის ტონი", PlayerAppearance.Skin, () => Skin, value => Skin = value);
            Choices(settings.transform, "თმის ფერი", PlayerAppearance.Hair, () => Hair, value => Hair = value);
            if (idCard) HairStyles(settings.transform);
            Choices(settings.transform, idCard ? "ხალათის ფერი" : "მაისურის ფერი", PlayerAppearance.Shirt, () => Shirt, value => Shirt = value);
            error = LabUI.Text(window.Body, "სახელი და გარეგნობა შენს პროგრესთან ერთად შეინახება.", 16, LabUI.Muted);
            LabUI.Size(error.gameObject, 30);
            var footer = LabUI.Row(window.Body, "დაწყება");
            if (idCard)
            {
                // Turns off beginner hints only; the lab, the goal, the shop and Ana are the game, never skipped (02 §8).
                Button toggle = null;
                toggle = LabUI.Secondary(footer.transform, "", () => { KnowsChemistry = !KnowsChemistry; LabUI.Mark(toggle, KnowsChemistry ? LabIcon.Check : (LabIcon?)null); }, 56);
                toggle.GetComponentInChildren<TMP_Text>().text = ToggleText;
                LabUI.Mark(toggle, KnowsChemistry ? LabIcon.Check : (LabIcon?)null);
                LabUI.Size(toggle.gameObject, 56, -1, 1);
            }
            else
            {
                var tip = LabUI.Text(footer.transform, "შენი არჩევანი • შენი თავგადასავალი", 17, LabUI.Muted);
                LabUI.Size(tip.gameObject, 48, -1, 1);
            }
            LabUI.Size(LabUI.Button(footer.transform, idCard ? "ბარათის დაბეჭდვა" : "ლაბორატორიაში შესვლა", () => Confirm(), 56).gameObject, 56, 300, 0);
            NameInput.onSubmit.AddListener(_ => Confirm());
            RefreshPreview();
        }

        private void Choices(Transform parent, string label, Color[] colors, Func<int> selected, Action<int> set)
        {
            var row = LabUI.Row(parent, label, 10);
            LabUI.Size(row.gameObject, 60);
            var name = LabUI.Text(row.transform, label, 19, LabUI.Ink); name.fontStyle = FontStyles.Bold; name.alignment = TextAlignmentOptions.MidlineLeft;
            LabUI.Size(name.gameObject, 52, -1, 1);
            for (int i = 0; i < colors.Length; i++)
            {
                int choice = i;
                var button = LabUI.Button(row.transform, "", () => { set(choice); RefreshPreview(); Juice.Bounce(row.transform.GetChild(choice + 1)); }, 52);
                LabUI.Size(button.gameObject, 52, 52, 0);
                var image = button.GetComponent<Image>();
                image.sprite = UIArt.Swatch; image.type = Image.Type.Simple; image.color = colors[i]; image.preserveAspect = true;
                var mark = UIArt.Picture(button.transform, "არჩეული", UIArt.SelectRing, new Vector2(64, 64), LabUI.Gold);
                button.GetComponentInChildren<TMP_Text>().text = "";
                refreshChoices.Add(() => mark.enabled = selected() == choice);
            }
        }
        /// <summary>Six hair styles, each button showing its own shape in the chosen colour.</summary>
        private void HairStyles(Transform parent)
        {
            var row = LabUI.Row(parent, "ვარცხნილობა", 8);
            LabUI.Size(row.gameObject, 60);
            var name = LabUI.Text(row.transform, "თმა", 19, LabUI.Ink); name.fontStyle = FontStyles.Bold; name.alignment = TextAlignmentOptions.MidlineLeft;
            LabUI.Size(name.gameObject, 52, -1, 1);
            for (int i = 0; i < PlayerAppearance.HairStyles.Length; i++)
            {
                int choice = i;
                var button = LabUI.Button(row.transform, "", () => { HairStyle = choice; RefreshPreview(); Juice.Bounce(row.transform.GetChild(choice + 1)); }, 52);
                LabUI.Size(button.gameObject, 52, 52, 0);
                button.GetComponent<Image>().color = LabUI.Paper;
                var shape = LabUI.Object(button.transform, "ფორმა", typeof(Image)).GetComponent<Image>();
                shape.raycastTarget = false; shape.preserveAspect = true;
                LabUI.Fill(shape.rectTransform, 6);
                var mark = UIArt.Picture(button.transform, "არჩეული", UIArt.SelectRing, new Vector2(64, 64), LabUI.Gold);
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
            Skin = Mathf.Clamp(skin, 0, 3); Hair = Mathf.Clamp(hair, 0, 3); Shirt = Mathf.Clamp(shirt, 0, 3);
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
        private const string ToggleText = "ქიმია უკვე ვიცი";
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
            ready?.Invoke();
            ready = null;
            return true;
        }
        private void Cleanup()
        {
            if (previewMaterial != null) Destroy(previewMaterial);
            foreach (var frame in previewFrames) Destroy(frame);
            previewFrames.Clear(); refreshChoices.Clear();
        }
        private void OnDestroy() => Cleanup();
    }
}

