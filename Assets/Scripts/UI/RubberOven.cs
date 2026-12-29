using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>The hot area's furnace: dandelion rubber gets no, a little or a lot of sulfur and is baked into a sample band or, once the player has compared bands, into the hub's seal.</summary>
    public sealed class RubberOven : MonoBehaviour
    {
        public static RubberOven Current { get; private set; }
        private static readonly Color32 Sulfur = new Color32(242, 212, 72, 255);
        private static Workshop Shop => GameSaveManager.Instance.Data.saltLab.workshop;
        private static bool Audible => !GameSaveManager.Instance.Data.effectsOff;

        private BenchScene scene;
        private RectTransform board;
        private Image dough, glow, bar, barBack;
        private readonly Image[] grains = new Image[14];
        private TMP_Text words;
        private readonly Dictionary<string, RectTransform> tiles = new Dictionary<string, RectTransform>();
        private string offered;
        private int sulfur;
        private bool rang;
        public RectTransform BoardRect => board;
        public RectTransform Tile(string id) => tiles[id];
        public static readonly Vector2 DishAt = new Vector2(-190, -60), FireAt = new Vector2(210, -10);

        public static void Open()
        {
            if (Current != null) return;
            var scene = BenchScene.Open("რეზინის ღუმელი", null);
            var self = scene.Window.gameObject.AddComponent<RubberOven>(); self.scene = scene; Current = self; self.rang = Shop.Ready;
            scene.Window.Closed += () => { if (Current == self) Current = null; GameSaveManager.Instance.Commit(); };
            self.Build(); self.Update();
        }

        // ------------------------------------------------------------ names and pictures, shared with the molecular room

        public static string Recipe(int what) => what switch { Workshop.Raw => "გოგირდის გარეშე", Workshop.Springy => "ცოტა გოგირდი", _ => "ბევრი გოგირდი" };
        internal static Color32 Tone(int what) => what switch { Workshop.Raw => new Color32(226, 196, 134, 255), Workshop.Springy => new Color32(178, 100, 68, 255), _ => new Color32(58, 50, 60, 255) };
        internal static Sprite BandSprite(int what) => DecorArt.Paint("rubber_band_" + what, 26, 32, p =>
        {
            p.Box(8, 0, 17, 31, Tone(what), RoomArt.Ink); p.Fill(10, 3, 10, 28, Color32.Lerp(Tone(what), Color.white, 0.4f)); p.Box(4, 11, 21, 20, RoomArt.Cream, RoomArt.Ink);
            for (int i = 0; i < what - 1 + (what == Workshop.Ebonite ? 1 : 0); i++) p.Fill(7 + i * 5, 14, 9 + i * 5, 17, new Color32(222, 178, 40, 255)); // the label shows its sulfur
        });
        internal static Sprite GasketSprite(int what) => DecorArt.Paint("rubber_seal_" + what, 32, 32, p =>
        {
            for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++) { float r = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f)); if (r <= 15.4f && r >= 6.6f) p.Dot(x, y, r > 14.2f || r < 7.8f ? RoomArt.Ink : r > 11.6f && x < 14 && y > 16 ? Color32.Lerp(Tone(what), Color.white, 0.35f) : Tone(what)); }
        });

        private Image Box(string name, Vector2 at, Vector2 size, Color color, Sprite sprite = null) => ReactionWorkbench.Rect(board, name, at, size, color, sprite);

        private void Build()
        {
            board = (RectTransform)LabUI.Object(scene.Stage, "დაფა").transform; board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = new Vector2(1000, 440);
            scene.Stage.gameObject.AddComponent<RectMask2D>(); scene.Stage.GetComponent<Image>().color = WorkshopLook.Now.Stage;
            Box("მაგიდა", new Vector2(0, -196), new Vector2(2600, 130), new Color32(134, 88, 54, 255)); Box("მაგიდის კიდე", new Vector2(0, -132), new Vector2(2600, 6), new Color32(214, 156, 96, 255));
            Color32 brick = new Color32(170, 92, 66, 255), joint = new Color32(120, 62, 48, 255);
            Box("ღუმელი", FireAt + new Vector2(0, 20), new Vector2(372, 312), RoomArt.Ink); Box("ღუმელი", FireAt + new Vector2(0, 20), new Vector2(360, 300), brick);
            for (int row = 0; row < 7; row++) { Box("ნაკერი", FireAt + new Vector2(0, -108 + row * 42), new Vector2(360, 5), joint); if (row < 6) for (int i = 0; i < 4; i++) Box("ნაკერი", FireAt + new Vector2(-135 + i * 90 + row % 2 * 40, -87 + row * 42), new Vector2(5, 42), joint); }
            Box("ღუმლის პირი", FireAt, new Vector2(256, 172), RoomArt.Ink); Box("ღუმლის პირი", FireAt, new Vector2(240, 158), new Color32(52, 28, 30, 255));
            glow = Box("სითბო", FireAt + new Vector2(0, -20), new Vector2(300, 220), new Color(1, 0.5f, 0.16f, 0.5f), DecorArt.Soft());
            Box("ბადე", FireAt + new Vector2(0, -48), new Vector2(240, 8), new Color32(150, 150, 160, 255));
            barBack = Box("რამდენი დარჩა", FireAt + new Vector2(0, 118), new Vector2(228, 24), RoomArt.Ink); bar = Box("რამდენი დარჩა", FireAt + new Vector2(-108, 118), new Vector2(0, 14), new Color32(255, 196, 84, 255)); bar.rectTransform.pivot = new Vector2(0, 0.5f);
            Box("ჯამი", DishAt + new Vector2(0, -36), new Vector2(262, 52), RoomArt.Ink); Box("ჯამი", DishAt + new Vector2(0, -36), new Vector2(250, 40), new Color32(196, 228, 224, 255));
            dough = Box("რეზინი", DishAt, new Vector2(190, 46), Tone(Workshop.Raw));
            for (int i = 0; i < grains.Length; i++) grains[i] = Box("გოგირდი", Vector2.zero, new Vector2(11, 11), Sulfur);
            words = SaltBench.Label("", DishAt + new Vector2(0, 76), 28, board);
            QuickSlots.Beside(scene.Stage);
        }

        public bool Do(string what)
        {
            bool done;
            switch (what)
            {
                case "none": case "pinch": case "spoon": int to = what == "none" ? 0 : what == "pinch" ? 1 : 2; done = Shop.baking == 0 && sulfur != to; if (done) { sulfur = to; Juice.Bounce(dough.transform); if (Audible) AmbientAudio.Instance?.SetDown(1.5f); } return done;
                case "band": case "seal": done = Shop.Bake(sulfur + Workshop.Raw, what == "seal"); if (done) { rang = false; if (Audible) AmbientAudio.Instance?.SetDown(0.8f); } break;
                case "take": done = Shop.TakeOut(); if (done) { sulfur = 0; if (Audible) AmbientAudio.Instance?.Clink(1.1f); } break;
                default: done = false; break;
            }
            if (done) GameSaveManager.Instance.Commit();
            return done;
        }

        private void Tray()
        {
            int what = sulfur + Workshop.Raw; var now = new List<string>();
            if (Shop.Ready) now.Add("take");
            else if (Shop.baking == 0)
            {
                foreach (var (id, spoons) in new[] { ("none", 0), ("pinch", 1), ("spoon", 2) }) if (spoons != sulfur) now.Add(id);
                if (Shop.CanBake(what, false)) now.Add("band"); if (Shop.CanBake(what, true)) now.Add("seal");
            }
            string key = string.Join(",", now) + sulfur + Shop.baking; if (key == offered) return;
            offered = key; Ui.Clear(scene.Tray); tiles.Clear();
            foreach (string id in now)
            {
                string one = id; bool bake = id is "band" or "seal";
                var (name, sprite) = id switch
                {
                    "none" => ("გოგირდის გარეშე", SulfurSprite(0)), "pinch" => ("ცოტა გოგირდი", SulfurSprite(1)), "spoon" => ("ბევრი გოგირდი", SulfurSprite(2)),
                    "band" => ("ზოლად", BandSprite(what)), "seal" => ("შუასადებად", GasketSprite(what)), _ => ("აღება", Shop.sealing ? GasketSprite(Shop.baking) : BandSprite(Shop.baking)),
                };
                tiles[id] = SaltBench.Tile(scene, name, sprite, Color.white, () => Do(one), e =>
                {
                    if (RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var at) && (one == "take" || Vector2.Distance(at, bake ? FireAt : DishAt) < 190)) Do(one);
                }, _ => { });
                if (bake || id == "take") tiles[id].GetComponent<Image>().color = UiTokens.Gold;
            }
        }

        private void Update()
        {
            var area = scene.Stage.rect; board.localScale = Vector3.one * Mathf.Min(area.width / 1000, area.height / 440);
            bool inside = Shop.baking != 0; int what = inside ? Shop.baking : sulfur + Workshop.Raw; float t = Juice.Calm ? 0 : Time.unscaledTime;
            if (Shop.Ready && !rang) { rang = true; GameSaveManager.Instance.Commit(); Juice.Sparkle(dough.rectTransform, 10); if (Audible) AmbientAudio.Instance?.Sparkle(); }
            glow.color = new Color(1, 0.5f, 0.16f, inside && !Shop.Ready ? 0.75f + 0.12f * Mathf.Sin(t * 7) : 0.35f); bar.enabled = barBack.enabled = inside; bar.rectTransform.sizeDelta = new Vector2(216 * Shop.baked, 14);
            Vector2 at = inside ? FireAt + new Vector2(0, -24) : DishAt; bool ring = inside && Shop.sealing;
            dough.rectTransform.anchoredPosition = ring ? at + new Vector2(0, 32) : at; dough.sprite = ring ? GasketSprite(what) : null; dough.rectTransform.sizeDelta = ring ? new Vector2(104, 104) : new Vector2(190, inside ? 30 : 46);
            dough.color = ring ? Color.white : inside ? Color32.Lerp(Tone(Workshop.Raw), Tone(what), Shop.baked) : (Color)Tone(Workshop.Raw);
            int shown = ring || Shop.Ready ? 0 : what == Workshop.Raw ? 0 : what == Workshop.Springy ? 4 : grains.Length;
            for (int i = 0; i < grains.Length; i++) { grains[i].enabled = i < shown; grains[i].rectTransform.anchoredPosition = at + new Vector2(-78 + i * 53 % 160, -10 + i * 7 % 21); }
            string label = Recipe(what); if (inside) label = ""; if (words.text != label) words.text = label;
            Tray(); Words(what);
        }

        private void Words(int what)
        {
            string head, why; bool two = (Shop.bands & Shop.bands - 1) != 0;
            if (Shop.Ready) (head, why) = (Shop.sealing ? "შუასადები მზადაა" : "ზოლი მზადაა: " + Recipe(what), "აიღე ღუმლიდან.");
            else if (Shop.baking != 0) (head, why) = ("ცხვება…", "სიცხეში გოგირდი რეზინს ცვლის. შეგიძლია ამასობაში სხვა საქმე გააკეთო.");
            else if (Shop.gasket != 0) (head, why) = ("შუასადები თან გაქვს: " + Recipe(Shop.gasket), "გამანაწილებელს მოარგე და ნახე, უძლებს თუ არა.");
            else if (Shop.hubSeal == Workshop.Springy) (head, why) = ("გამანაწილებელს კარგი შუასადები უდგას", "დანარჩენი ზოლებიც შეგიძლია გამოაცხო და ოთახში შეადარო.");
            else if (Shop.Compared) (head, why) = ("შუასადები უნდა შეიკუმშოს და უკან გაიწიოს", "რომელი ზოლი იქცეოდა ასე? იმდენი გოგირდი აურიე და შუასადებად გამოაცხვე.");
            else if (two) (head, why) = ("ორი ზოლი გაქვს შესადარებლად", "მოლეკულების ოთახში წაიღე და გაწელე.");
            else if (Shop.bands != 0) (head, why) = ("ახლა სხვანაირი ზოლი", "გოგირდი შეცვალე, სიცხე იგივე დარჩება.");
            else (head, why) = ("ბაბუაწვერას რეზინი ჯამშია", "ორი ზოლი გამოაცხვე: ერთნაირი სიცხე, სხვადასხვა გოგირდი.");
            if (scene.Headline.text != head) scene.Headline.text = head; if (scene.Detail.text != why) scene.Detail.text = why;
        }

        private static Sprite SulfurSprite(int spoons) => DecorArt.Paint("sulfur_" + spoons, 30, 26, p =>
        {
            p.Fill(4, 0, 25, 1, RoomArt.Ink); p.Box(1, 2, 28, 9, new Color32(196, 228, 224, 255), RoomArt.Ink); if (spoons == 0) return;
            float r = spoons == 1 ? 5 : 11; for (int y = 0; y <= r; y++) { int w = (int)((r - y) * 1.1f); p.Fill(14 - w - 1, 8 + y, 15 + w + 1, 8 + y, RoomArt.Ink); p.Fill(14 - w, 8 + y, 15 + w, 8 + y, Sulfur); }
        });
    }
}
