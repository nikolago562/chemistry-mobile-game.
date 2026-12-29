using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// A few seconds of what the smallest parts did, on a card over a bench's stage. It plays by itself once, right after the result it explains;
    /// from then on a button on that bench replays it. It never stops the bench: a tap puts it away and it leaves on its own.
    /// </summary>
    public sealed class ScienceClip : MonoBehaviour
    {
        /// <summary>Only add at the end: the bit is in the save.</summary>
        public const int Filter = 0, Bridges = 1;
        public const float Seconds = 8;
        private const int Beads = 8;
        public static ScienceClip Current { get; private set; }
        private static readonly Color32 Sand = new Color32(196, 146, 82, 255), Water = new Color32(120, 196, 226, 255), Salt = new Color32(250, 250, 255, 255), Sulfur = new Color32(242, 212, 72, 255), Chain = new Color32(226, 196, 134, 255);
        private static Workshop Shop => GameSaveManager.Instance.Data.saltLab.workshop;

        private int what;
        private float time;
        private RectTransform view;
        private Image[] dots, links;
        private TMP_Text words;
        public string Words => words.text;

        /// <summary>The first time only.</summary>
        public static void First(BenchScene scene, int clip) { if (!Shop.FirstClip(clip)) return; GameSaveManager.Instance.Commit(); Play(scene, clip); }
        public static void Play(BenchScene scene, int clip)
        {
            if (Current != null) { if (Current.what == clip) Current.time = 0; return; }
            var card = LabUI.Button(scene.Stage, "", () => { if (Current != null) Destroy(Current.gameObject); }, 100); card.name = "ახსნა"; card.GetComponent<Image>().color = UiTokens.Paper;
            var r = (RectTransform)card.transform; r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f); r.anchoredPosition = Vector2.zero; r.sizeDelta = new Vector2(620, 290);
            Current = card.gameObject.AddComponent<ScienceClip>(); Current.what = clip; Current.Build(r); Current.Update(); Juice.Bounce(r);
        }
        /// <summary>The replay button in the stage's lower right corner; it is there once the clip has played.</summary>
        public static GameObject Button(BenchScene scene, int clip)
        {
            var button = LabUI.Button(scene.Stage, "რა მოხდა?", () => Play(scene, clip), UiTokens.Secondary); button.name = "ახსნა ისევ"; button.GetComponent<Image>().color = UiTokens.Gold; BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label);
            var r = (RectTransform)button.transform; r.anchorMin = r.anchorMax = r.pivot = new Vector2(1, 0); r.anchoredPosition = new Vector2(-12, 12); r.sizeDelta = new Vector2(170, UiTokens.Secondary);
            button.gameObject.SetActive(Shop.HasClip(clip)); return button.gameObject;
        }

        private void Build(RectTransform card)
        {
            var back = ReactionWorkbench.Rect(card, "ხედი", new Vector2(0, 34), new Vector2(588, 192), WorkshopLook.Now.Stage); back.gameObject.AddComponent<RectMask2D>(); view = back.rectTransform;
            links = Pool(3 * (Beads - 1) + 4, new Vector2(1, 1)); dots = Pool(3 * Beads + 10, new Vector2(20, 20));
            words = LabUI.Text(card, "", UiTokens.Label, UiTokens.Ink); words.alignment = TextAlignmentOptions.Center; words.fontStyle = FontStyles.Bold; words.raycastTarget = false;
            words.enableAutoSizing = true; words.fontSizeMin = UiTokens.Minimum; words.fontSizeMax = UiTokens.Label;
            var w = words.rectTransform; w.anchorMin = Vector2.zero; w.anchorMax = new Vector2(1, 0); w.pivot = new Vector2(0.5f, 0); w.offsetMin = new Vector2(18, 14); w.offsetMax = new Vector2(-18, 80);
        }
        private Image[] Pool(int count, Vector2 size) { var all = new Image[count]; for (int i = 0; i < count; i++) { all[i] = ReactionWorkbench.Rect(view, "ნაწილაკი", Vector2.zero, size, Color.white); all[i].enabled = false; } return all; }

        private void Update()
        {
            time += Time.unscaledDeltaTime; if (time >= Seconds) { Destroy(gameObject); return; }
            float k = time / Seconds; if (Juice.Calm) k = k < 0.33f ? 0.2f : k < 0.66f ? 0.6f : 0.95f; // three still pictures
            foreach (var one in dots) one.enabled = false; foreach (var one in links) one.enabled = false;
            string text = what == Filter ? Paper(k) : Vulcanize(k); if (words.text != text) words.text = text;
        }
        private void OnDestroy() { if (Current == this) Current = null; }

        private void Dot(int i, Vector2 at, float size, Color color) { var dot = dots[i]; dot.enabled = true; dot.rectTransform.anchoredPosition = at; dot.rectTransform.sizeDelta = Vector2.one * size; dot.color = color; }
        private void Link(int i, Vector2 a, Vector2 b, float width, Color color) { links[i].enabled = true; Line(links[i], a, b, width, color); }
        internal static void Line(Image line, Vector2 a, Vector2 b, float width, Color color)
        {
            var r = line.rectTransform; r.anchoredPosition = (a + b) / 2; r.sizeDelta = new Vector2((b - a).magnitude, width); r.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg); line.color = color;
        }

        /// <summary>Grains of sand stay on the paper; water, and the salt dissolved in it, go through.</summary>
        private string Paper(float k)
        {
            for (int i = 0; i < 9; i++) Dot(i, new Vector2(-256 + i * 64, -6), 34, new Color32(250, 244, 226, 255));
            for (int i = 0; i < 6; i++) Dot(9 + i, new Vector2(-224 + i * 88, Mathf.Lerp(116, 30, Mathf.Clamp01(k * 4 - i * 0.08f))), 38, Sand);
            for (int i = 0; i < 18; i++) { float fall = Mathf.Clamp01(k * 1.7f - 0.1f - i * 5 % 18 * 0.035f); Dot(15 + i, new Vector2(-224 + i % 8 * 64, Mathf.Lerp(112, -78 + i * 7 % 3 * 14, fall)), i % 3 == 0 ? 17 : 13, i % 3 == 0 ? Salt : Water); } // through the gaps
            return k < 0.33f ? "ქვიშის მარცვალი ქაღალდის ღრეჩოზე დიდია და ზემოთ რჩება." : k < 0.66f ? "წყალი და გახსნილი მარილი კი ღრეჩოებში გადის." : "ამიტომ გაფილტრული წყალი გამჭვირვალეა, მაგრამ ისევ მარილიანი!";
        }

        /// <summary>Three chains; sulfur sits down between them in the heat, and the chains stretch and come back together.</summary>
        private string Vulcanize(float k)
        {
            float settle = Mathf.SmoothStep(0, 1, (k - 0.3f) / 0.25f), pull = k < 0.66f ? 0 : Mathf.Sin(Mathf.Clamp01((k - 0.68f) / 0.26f) * Mathf.PI), slide = k < 0.33f ? 26 * Mathf.Sin(k * 19) : 0;
            Vector2 Bead(int chain, int bead) => new Vector2((bead - (Beads - 1) / 2f) * Mathf.Lerp(48, 72, pull) + slide * (chain - 1), (1 - chain) * 58 + (bead % 2 == 0 ? 1 : -1) * Mathf.Lerp(12, 3, pull));
            int n = 0;
            for (int c = 0; c < 3; c++) for (int b = 0; b < Beads; b++) { Dot(c * Beads + b, Bead(c, b), 21, Chain); if (b > 0) Link(n++, Bead(c, b - 1), Bead(c, b), 7, Chain); }
            for (int i = 0; i < 4; i++)
            {
                int chain = i % 2, bead = 1 + i * 5 / 3; Vector2 a = Bead(chain, bead), b = Bead(chain + 1, bead); if (k < 0.24f) continue;
                Dot(3 * Beads + i, Vector2.Lerp(new Vector2(-210 + i * 140, 130), (a + b) / 2, settle), 20, Sulfur); if (settle >= 1) Link(n++, a, b, 8, Sulfur);
            }
            return k < 0.33f ? "რეზინი გრძელი ძაფებია. ისინი ერთმანეთზე თავისუფლად სრიალებს." : k < 0.66f ? "სიცხეში გოგირდი ძაფებს შორის ჯდება და ხიდებად აბამს." : "ხიდები გაწელილ ძაფებს უკან აბრუნებს. ამას ვულკანიზაცია ჰქვია!";
        }
    }
}
