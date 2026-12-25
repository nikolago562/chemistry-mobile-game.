using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Item = ChemistryGame.Workshop.Item;

namespace ChemistryGame
{
    /// <summary>The kit's place on the workshop wall: two funnels, a sample in each, and the same water through both. What stays in the soil is the finding.</summary>
    public sealed class SoilRack : MonoBehaviour
    {
        public static SoilRack Current { get; private set; }
        private static readonly Color32 Water = new Color32(120, 196, 226, 255);
        private static Workshop Shop => GameSaveManager.Instance.Data.saltLab.workshop;
        private static bool Audible => !GameSaveManager.Instance.Data.effectsOff;

        private BenchScene scene;
        private RectTransform board;
        private readonly Image[] soil = new Image[2], above = new Image[2], cup = new Image[2], drip = new Image[2];
        private readonly TMP_Text[] through = new TMP_Text[2], kept = new TMP_Text[2];
        private readonly Dictionary<string, RectTransform> tiles = new Dictionary<string, RectTransform>();
        private Guide guide;
        private string offered;
        private float nextDrop;
        private bool tested;
        public RectTransform BoardRect => board;
        public RectTransform Tile(string id) => tiles[id];
        public static Vector2 FunnelAt(int which) => new Vector2(which == 0 ? -150 : 190, 78);

        public static void Open()
        {
            if (Current != null) return;
            // Whatever was brought down is in hand at once.
            foreach (int one in new[] { Workshop.Light, Workshop.Dark }) if (Shop.Sample(one) && !IsSample(Shop.Holding)) Shop.Place(Workshop.TubeOf(one));
            var scene = BenchScene.Open("მიწის ცდა", null);
            var self = scene.Window.gameObject.AddComponent<SoilRack>(); self.scene = scene; Current = self; self.tested = Shop.known != 0; Shop.soaking = 0;
            scene.Window.Closed += () => { if (Current == self) Current = null; Shop.soaking = 0; GameSaveManager.Instance.Commit(); };
            self.Build(); self.Update();
        }
        private static bool IsSample(Item item) => item is Item.LightSoil or Item.DarkSoil;

        private Image Box(string name, Vector2 at, Vector2 size, Color color, Sprite sprite = null) => ReactionWorkbench.Rect(board, name, at, size, color, sprite);

        private void Build()
        {
            board = (RectTransform)LabUI.Object(scene.Stage, "დაფა").transform; board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = new Vector2(1000, 440);
            scene.Stage.gameObject.AddComponent<RectMask2D>(); scene.Stage.GetComponent<Image>().color = WorkshopLook.Now.Stage;
            Box("სინათლე", new Vector2(20, 60), new Vector2(900, 620), new Color(1, 0.7f, 0.34f, 0.16f), DecorArt.Soft());
            Box("მაგიდა", new Vector2(0, -230), new Vector2(2600, 106), new Color32(134, 88, 54, 255)); Box("მაგიდის კიდე", new Vector2(0, -180), new Vector2(2600, 6), new Color32(214, 156, 96, 255));
            foreach (int x in new[] { -290, 330 }) Box("დგარი", new Vector2(x, 10), new Vector2(16, 376), new Color32(150, 104, 60, 255)); Box("თარო", new Vector2(20, 26), new Vector2(636, 14), new Color32(150, 104, 60, 255));
            for (int i = 0; i < 2; i++)
            {
                var at = FunnelAt(i); int one = i + 1;
                above[i] = Box("წყალი ზემოთ", at + new Vector2(0, 14), new Vector2(172, 108), Water, SaltBench.Cone); above[i].type = Image.Type.Filled; above[i].fillMethod = Image.FillMethod.Vertical; above[i].fillOrigin = 0;
                soil[i] = Box("მიწა", at + new Vector2(0, 14), new Vector2(172, 108), GreenhouseSoil.Tone(one), SaltBench.Cone); soil[i].type = Image.Type.Filled; soil[i].fillMethod = Image.FillMethod.Vertical; soil[i].fillOrigin = 0; soil[i].fillAmount = 0.62f;
                Box("ძაბრი", at, new Vector2(222, 176), Color.white, SaltBench.FunnelGlass);
                drip[i] = Box("წვეთი", at, new Vector2(16, 20), Color.white, ValveBench.DropSprite);
                var glass = (RectTransform)LabUI.Object(board, "ჭიქა").transform; glass.anchorMin = glass.anchorMax = new Vector2(0.5f, 0.5f); glass.anchoredPosition = new Vector2(at.x, -114); glass.sizeDelta = new Vector2(130, 126);
                cup[i] = SaltBench.Level(glass, new Vector2(0, -63), 118, Water); SaltBench.Glass(glass, 130, 126, true);
                through[i] = SaltBench.Label("", new Vector2(at.x + 98, -120), 24, board); kept[i] = SaltBench.Label("", at + new Vector2(0, 112), 24, board);
            }
            QuickSlots.Beside(scene.Stage); guide = Guide.Under(scene);
        }

        public bool Do(string what)
        {
            bool done = false;
            switch (what)
            {
                case "kit":
                    if (!Shop.TakeKit()) break;
                    GameSaveManager.Instance.Commit(); if (Audible) AmbientAudio.Instance?.SetDown(1.2f); scene.Window.Close();
                    LabGame.Instance.HUD.Notify("ნაკრები თან გაქვს. ზემოთ, სათბურში, მიწის ორი ადგილი ნახე!"); return true;
                case "sample":
                    int one = Shop.Holding == Item.LightSoil ? Workshop.Light : Workshop.Dark; done = Shop.Rack(one); if (!done) break;
                    if (Audible) AmbientAudio.Instance?.SetDown(0.8f); Juice.Bounce(soil[one - 1].transform);
                    if (Shop.Sample(Workshop.Soils - one)) Shop.Place(Workshop.TubeOf(Workshop.Soils - one)); // the other one follows
                    break;
                case "water": done = Shop.Water(); if (done && Audible) AmbientAudio.Instance?.Splash(); break;
            }
            if (done) GameSaveManager.Instance.Commit();
            return done;
        }

        private void Tray()
        {
            string now = Shop.Soaking ? "" : (IsSample(Shop.Holding) ? "sample" + Shop.Holding + " " : "") + (Shop.racked != 0 ? "water " : "") + (!Shop.kit && Shop.dug != Workshop.Soils ? "kit" : "");
            if (now == offered) return;
            offered = now; Ui.Clear(scene.Tray); tiles.Clear();
            if (now.Contains("sample")) Put("sample", QuickSlots.Name(Shop.Holding), QuickSlots.Picture(Shop.Holding), 170);
            if (now.Contains("water")) Put("water", Shop.racked == Workshop.Soils ? "თითოს " + Workshop.SoilWater + " გ" : "წყალი: " + Workshop.SoilWater + " გ", SaltLineArt.Carried(5, false), 400);
            if (now.Contains("kit")) Put("kit", "ნაკრების აღება", GreenhouseSoil.KitSprite(0), 2000);
            void Put(string id, string name, Sprite sprite, float reach) => tiles[id] = SaltBench.Tile(scene, name, sprite, Color.white, () => Do(id), e =>
            {
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var at) && Mathf.Min(Vector2.Distance(at, FunnelAt(0)), Vector2.Distance(at, FunnelAt(1))) < reach) Do(id);
            }, _ => { });
        }

        private void Update()
        {
            var area = scene.Stage.rect; board.localScale = Vector3.one * Mathf.Min(area.width / 1000, area.height / 440);
            if (Shop.StepSoil(Mathf.Min(Time.unscaledDeltaTime, 0.05f)))
            {
                GameSaveManager.Instance.Commit(); for (int i = 0; i < 2; i++) if ((Shop.racked & i + 1) != 0) Juice.Sparkle(cup[i].rectTransform, 8);
                tested = true; if (Audible) AmbientAudio.Instance?.Sparkle();
            }
            float time = Shop.soaking; bool ran = time > 0, falls = false;
            for (int i = 0; i < 2; i++)
            {
                int one = i + 1; bool on = (Shop.racked & one) != 0; float out_ = on && ran ? Workshop.Drained(one, time) : 0, rate = on && Shop.Soaking ? Workshop.Drained(one, Mathf.Min(1, time + 0.03f)) - out_ : 0;
                soil[i].enabled = on; soil[i].color = on && ran ? Color32.Lerp(GreenhouseSoil.Tone(one), new Color32(46, 40, 44, 255), 0.35f * Mathf.Clamp01(time * 3)) : (Color)GreenhouseSoil.Tone(one);
                above[i].enabled = on && ran && time < 1; above[i].fillAmount = Mathf.Lerp(0.95f, 0.62f, time / (i == 0 ? 0.3f : 0.95f));
                SaltBench.Set(cup[i], out_ / Workshop.SoilWater * 106);
                drip[i].enabled = rate > 0.02f; if (drip[i].enabled) { falls = true; drip[i].rectTransform.anchoredPosition = new Vector2(FunnelAt(i).x, Mathf.Lerp(-14, -150, Mathf.Repeat(Time.unscaledTime * (i == 0 ? 3.4f : 1.5f), 1))); }
                Set(through[i], on && ran ? Mathf.RoundToInt(out_) + " გ" : ""); Set(kept[i], !on ? "" : GreenhouseSoil.Name(one) + (time >= 1 || !ran && (Shop.known & one) != 0 ? ": დარჩა " + Workshop.Keeps(one) + " გ" : ""));
            }
            if (falls && Audible && Time.unscaledTime >= nextDrop) { nextDrop = Time.unscaledTime + (time < 0.35f ? 0.16f : 0.5f); AmbientAudio.Instance?.Drop(0.8f + UnityEngine.Random.value * 0.4f); }
            Tray(); Words();
        }
        private static void Set(TMP_Text label, string text) { if (label.text != text) label.text = text; }

        private void Words()
        {
            bool both = Shop.racked == Workshop.Soils, held = IsSample(Shop.Holding);
            string head, why;
            if (Shop.Soaking) (head, why) = ("ერთნაირი წყალი, სხვადასხვა მიწა", "უყურე, რომელი გაუშვებს უფრო ჩქარა.");
            else if (Shop.known == Workshop.Soils) (head, why) = ("მუქი მიწა წყალს ინახავს, ღია კი უშვებს", "დათესვისას აირჩიე: ლუფას წყალი უყვარს, ბაბუაწვერას ფესვს კი ფხვიერი მიწა.");
            else if (both) (head, why) = ("ორივე ნიმუში ძაბრშია", "ერთნაირი წყალი დაასხი. რომელი შეინახავს მეტს?");
            else if (Shop.racked != 0) (head, why) = (tested ? "ერთი ნიმუში გამოცდილია" : "ნიმუში ძაბრშია", held ? "მეორეც ჩაყარე და შეადარე." : "მეორე ადგილის ნიმუშიც მოიტანე და შეადარე.");
            else if (Shop.Sample(Workshop.Soils)) (head, why) = ("ნიმუში მოიტანე!", held ? "ძაბრში ჩაყარე." : "სწრაფ უჯრაში ნიმუში აირჩიე.");
            else (head, why) = ("სათბურში ორი სხვადასხვა მიწაა", Shop.kit ? "ნაკრები თან გაქვს. ზემოთ ადი და ნიმუშები აიღე." : "რომელი ინახავს წყალს? აიღე ნაკრები და ნიმუშები მოიტანე.");
            Set(scene.Headline, head); Set(scene.Detail, why);
            var tile = tiles.TryGetValue("sample", out var s) ? s : both && Shop.known != Workshop.Soils && tiles.TryGetValue("water", out var w) ? w : null;
            guide.Say(null, tile, tile == null ? null : soil[Shop.Holding == Item.DarkSoil ? 1 : 0].rectTransform);
        }
    }
}
