using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>The first investigation. Observations belong to individual samples and survive closing the bench.</summary>
    internal sealed class AcidInvestigation
    {
        public const string Title = "რომელი სითხეა მჟავა?";
        public const string ExhibitTitle = "გამოკვლევის მტკიცებულება";
        private static readonly Color Glass = new Color32(211, 231, 231, 255);
        private static GameSaveData Data => GameSaveManager.Instance.Data;

        // Stable IDs for the exhibit. The first slot is the reference and is never a possible answer.
        private static readonly (string id, string name, int reading)[] Samples =
        {
            ("reference", "ცნობილი მჟავა", 0), ("a", "ნიმუში ა", 1), ("b", "ნიმუში ბ", 0), ("c", "ნიმუში გ", 2)
        };
        private static readonly (string id, string label, string match, Color tint)[] Readings =
        {
            ("pink", "ვარდისფერი", "ორივე ვარდისფერი გახდა", new Color32(223, 125, 157, 255)),
            ("purple", "იისფერი", "ორივე იისფერი დარჩა", new Color32(170, 143, 196, 255)),
            ("blue", "ლურჯი", "ორივე ლურჯი გახდა", new Color32(113, 175, 200, 255))
        };
        private static readonly Sprite[] Markers = new Sprite[Readings.Length];

        private readonly LabWindow window;
        private readonly Action<string, string> solved;
        private readonly (Button button, Image vial, Image marker, TMP_Text reading)[] cards =
            new (Button, Image, Image, TMP_Text)[Samples.Length];
        private readonly TMP_Text prompt;
        private readonly GameObject tests, evidence;
        private readonly Button conclude;
        private bool comparing, completed;
        private int chosen = -1;

        public AcidInvestigation(Action<string, string> solved, Action closed)
        {
            this.solved = solved;
            window = Screen(Title);
            window.Closed += closed;
            prompt = Caption(window.Body, "აირჩიე ნებისმიერი ნიმუში ან მიიტანე მასთან საწვეთური.", UiTokens.Body, 64);

            var bench = LabUI.Panel(window.Body, "ნიმუშების მაგიდა", UiTokens.Worktop);
            LabUI.FlexibleHeight(bench.gameObject);
            var tray = LabUI.Row(bench.transform, "ნიმუშები", 12);
            tray.childForceExpandHeight = true;
            LabUI.Fill((RectTransform)tray.transform, 18);
            for (int i = 0; i < Samples.Length; i++)
            {
                int sample = i;
                var button = ActionButton(tray.transform, "acid-sample-" + Samples[i].id, "", () => Select(sample));
                var stack = LabUI.Column(button.transform, "ნიმუშის ჩვენება", 8);
                LabUI.Fill((RectTransform)stack.transform, 12);
                Caption(stack.transform, Samples[i].name, UiTokens.Label, 52);
                var vial = Picture(stack.transform, "სითხე", null, 70);
                LabUI.FlexibleHeight(vial.gameObject);
                var observation = LabUI.Row(stack.transform, "დაკვირვება", 4);
                LabUI.Size(observation.gameObject, 54);
                var marker = Picture(observation.transform, "ნიშანი", null, 34, 28);
                var reading = Caption(observation.transform, "", UiTokens.Label, 54);
                LabUI.Size(reading.gameObject, 54, -1, 1);
                cards[i] = (button, vial, marker, reading);
            }

            var testRow = LabUI.Row(window.Body, "ხელსაწყოები", 12);
            tests = testRow.gameObject;
            LabUI.Size(tests, UiTokens.Secondary);
            var tool = ActionButton(testRow.transform, "acid-dropper", "ინდიკატორის საწვეთური", () =>
                prompt.text = "შეეხე ნიმუშს ან გადაათრიე საწვეთური ნიმუშზე.", UiTokens.Brass);
            var tip = Picture(tool.transform, "საწვეთური", BenchArt.Dropper, 52, 40);
            var icon = tip.rectTransform;
            icon.anchorMin = icon.anchorMax = new Vector2(0, 0.5f);
            icon.anchoredPosition = new Vector2(38, 4);
            icon.sizeDelta = new Vector2(40, 52);
            tool.GetComponentInChildren<TMP_Text>().rectTransform.offsetMin = new Vector2(70, 12);
            BenchDrag.On(tool.gameObject, BenchArt.Dropper, Color.white, bench.rectTransform, pointer =>
            {
                for (int i = 0; i < cards.Length; i++)
                    if (RectTransformUtility.RectangleContainsScreenPoint((RectTransform)cards[i].button.transform, pointer.position, pointer.pressEventCamera))
                    { Select(i); return; }
            });
            conclude = ActionButton(testRow.transform, "acid-conclude", "შედარება და დასკვნა", () => SetComparing(true));

            var evidenceRow = LabUI.Row(window.Body, "მტკიცებულების არჩევა", 12);
            evidence = evidenceRow.gameObject;
            LabUI.Size(evidence, UiTokens.Secondary);
            ActionButton(evidenceRow.transform, "acid-back-to-tests", "ცდაზე დაბრუნება", () => SetComparing(false));
            for (int i = 0; i < Readings.Length; i++)
            {
                int result = i;
                ActionButton(evidenceRow.transform, "acid-evidence-" + Readings[i].id, Readings[i].match, () => Submit(result));
            }
            Refresh();
        }

        private static bool Tested(int sample) => (Data.acidTestedSamples & (1 << sample)) != 0;

        private void Select(int sample)
        {
            if (completed) return;
            if (comparing)
            {
                if (sample == 0) { prompt.text = "ცნობილი მჟავა შესადარებლად გამოიყენე. აირჩიე უცნობი ნიმუში."; return; }
                if (!Tested(sample)) { prompt.text = "ამ ნიმუშის შედეგი ჯერ არ გაქვს. ცდაზე დაბრუნდი."; return; }
                chosen = sample;
                prompt.text = Samples[sample].name + ": რომელი დაკვირვება აკავშირებს მას ცნობილ მჟავასთან?";
            }
            else
            {
                if (!Tested(sample))
                {
                    Data.acidTestedSamples |= 1 << sample;
                    GameSaveManager.Instance.Commit();
                    if (!Data.effectsOff) AmbientAudio.Instance?.Drop();
                    Juice.Bounce(cards[sample].vial.transform);
                }
                prompt.text = (Data.acidTestedSamples & 1) == 0 ? "შედეგი შენახულია. ცნობილ მჟავასაც ჩაუტარე ცდა, რომ შეადარო."
                    : (Data.acidTestedSamples & 14) == 0 ? "ახლა რომელიმე უცნობი ნიმუში გამოსცადე."
                    : "შეადარე შედეგები. შეგიძლია გააგრძელო ცდა ან გამოიტანო დასკვნა.";
            }
            Refresh();
        }

        private void SetComparing(bool value)
        {
            comparing = value;
            chosen = -1;
            prompt.text = value ? "აირჩიე შემოწმებული უცნობი ნიმუში, შემდეგ — მტკიცებულება."
                : "აირჩიე ნიმუში ან მიიტანე მასთან საწვეთური.";
            Refresh();
        }

        private void Submit(int reading)
        {
            if (completed || !comparing) return;
            if (chosen < 0) { prompt.text = "ჯერ აირჩიე, რომელი უცნობი ნიმუშია მჟავა."; return; }
            if (Samples[chosen].reading != Samples[0].reading || reading != Samples[chosen].reading)
            {
                prompt.text = "შედეგები შენახულია. მოძებნე ნიმუში, რომლის ნიშანი ცნობილ მჟავას ემთხვევა.";
                return;
            }
            completed = true;
            solved(Samples[chosen].id, Readings[reading].id);
            window.Close();
        }

        private void Refresh()
        {
            tests.SetActive(!comparing);
            evidence.SetActive(comparing);
            bool ready = Tested(0) && (Data.acidTestedSamples & 14) != 0;
            conclude.interactable = ready;
            conclude.GetComponent<Image>().color = ready ? UiTokens.Brass : UiTokens.LightSage;
            for (int i = 0; i < cards.Length; i++)
            {
                var card = cards[i];
                bool tested = Tested(i);
                int reading = Samples[i].reading;
                card.button.GetComponent<Image>().color = chosen == i ? UiTokens.Brass : tested ? UiTokens.LightSage : UiTokens.Enamel;
                card.vial.sprite = Sample(tested ? Readings[reading].tint : Glass);
                card.marker.sprite = tested ? Marker(reading) : null;
                card.marker.enabled = tested;
                card.reading.text = tested ? Readings[reading].label : "შეუმოწმებელია";
            }
        }

        public static void OpenExhibit()
        {
            var exhibit = Screen(ExhibitTitle);
            int sample = Array.FindIndex(Samples, item => item.id == Data.acidEvidenceSampleId);
            int reading = Array.FindIndex(Readings, item => item.id == Data.acidEvidenceReadingId);
            var casePanel = LabUI.Card(exhibit.Body, "გამოფენის ვიტრინა", UiTokens.Worktop, 20);
            LabUI.FlexibleHeight(casePanel.gameObject);
            var display = LabUI.Row(casePanel.transform, "ნიმუშები შედარებისთვის", 16);
            LabUI.FlexibleHeight(display.gameObject);
            display.childForceExpandHeight = true;
            var tint = reading >= 0 ? Readings[reading].tint : Glass;
            if (sample > 0 && reading >= 0)
            {
                DisplaySample(display.transform, Samples[0].name, tint, reading);
                DisplaySample(display.transform, Samples[sample].name, tint, reading);
                Caption(exhibit.Body, "შენი მტკიცებულება: " + Readings[reading].match + ". ნიმუში მჟავაა.", UiTokens.Body, 80);
            }
            else
            {
                DisplaySample(display.transform, "მჟავის ნიმუში", tint, -1);
                Caption(exhibit.Body, "პირველ გამოფენაზე უცნობი სითხე მჟავად ამოიცანი.", UiTokens.Body, 80);
            }
        }

        private static void DisplaySample(Transform parent, string title, Color tint, int reading)
        {
            var card = LabUI.Card(parent, title, UiTokens.Enamel, 14);
            LabUI.Size(card.gameObject, 160, -1, 1);
            Caption(card.transform, title, UiTokens.Title, 60);
            LabUI.FlexibleHeight(Picture(card.transform, "ნიმუში", Sample(tint), 90).gameObject);
            if (reading >= 0)
            {
                Picture(card.transform, "მტკიცებულების ნიშანი", Marker(reading), 38);
                Caption(card.transform, Readings[reading].label, UiTokens.Label, 48);
            }
        }

        private static LabWindow Screen(string title)
        {
            var screen = BenchScene.Screen(title, out _);
            screen.Card.GetComponent<Image>().color = UiTokens.Enamel;
            return screen;
        }

        private static Button ActionButton(Transform parent, string id, string label, Action action, Color? color = null)
        {
            var button = LabUI.Button(parent, label, action, UiTokens.Secondary);
            button.name = id;
            button.GetComponent<Image>().color = color ?? UiTokens.Enamel;
            BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Body);
            LabUI.Size(button.gameObject, UiTokens.Secondary, -1, 1);
            return button;
        }

        private static TMP_Text Caption(Transform parent, string text, float size, float height)
        {
            var caption = LabUI.Text(parent, text, size, UiTokens.Ink);
            caption.enableAutoSizing = true;
            caption.fontSizeMin = UiTokens.Minimum;
            caption.fontSizeMax = UiTokens.Size(size);
            caption.alignment = TextAlignmentOptions.Center;
            LabUI.Size(caption.gameObject, height);
            return caption;
        }

        private static Image Picture(Transform parent, string id, Sprite sprite, float height, float width = -1)
        {
            var image = LabUI.Object(parent, id, typeof(Image)).GetComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            LabUI.Size(image.gameObject, height, width);
            return image;
        }

        private static Sprite Sample(Color tint) => Glassware.Get(GlassShape.Tube, tint, 0.55f, 24);

        private static Sprite Marker(int reading) => Markers[reading] ??= PixelArt.Make(12, 12, (x, y) =>
        {
            bool drawn = reading switch
            {
                0 => y >= 1 && y <= 10 && Mathf.Abs(x - 5.5f) < (11 - y) * 0.55f,
                1 => y >= 4 && y <= 7 && x >= 1 && x <= 10,
                _ => (new Vector2(x, y) - new Vector2(5.5f, 5.5f)).sqrMagnitude < 23
            };
            return drawn ? UiTokens.Ink : Color.clear;
        });
    }
}
