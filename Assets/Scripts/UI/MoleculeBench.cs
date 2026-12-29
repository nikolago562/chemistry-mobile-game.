using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// The molecular chamber: two of the player's own rubber bands are pulled together and let go. Then a model beside them, where the player puts
    /// sulfur bridges between three chains, is pulled by the same handle. The model shows blocks, not atoms, and says so.
    /// </summary>
    public sealed class MoleculeBench : MonoBehaviour
    {
        public static MoleculeBench Current { get; private set; }
        private const int Chains = 3, Beads = 7;
        private const float Top = 150, Rest = 104, BeadStep = 32, HandleX = 0, HandleTop = 126, HandleLow = -112;
        private static readonly Vector2 ModelAt = new Vector2(268, -4);
        private static readonly Color32 Sulfur = new Color32(242, 212, 72, 255);
        private static Workshop Shop => GameSaveManager.Instance.Data.saltLab.workshop;
        private static bool Audible => !GameSaveManager.Instance.Data.effectsOff;

        private BenchScene scene;
        private RectTransform board, handle, model;
        private readonly Image[] band = new Image[2], weight = new Image[2];
        private readonly TMP_Text[] name_ = new TMP_Text[2], size = new TMP_Text[2];
        private readonly Image[] beads = new Image[Chains * Beads], links = new Image[Chains * (Beads - 1)], bridges = new Image[Workshop.BridgeSpots], spots = new Image[Workshop.BridgeSpots];
        private readonly Dictionary<string, RectTransform> tiles = new Dictionary<string, RectTransform>();
        private readonly bool[] placed = new bool[Workshop.BridgeSpots];
        private readonly float[] stays = new float[2];
        private TMP_Text modelWords;
        private GameObject again;
        private Guide guide;
        private string offered;
        private float pull, wants, held, slip;
        private int notch, tried;

        public RectTransform BoardRect => board;
        public RectTransform Tile(string id) => tiles[id];
        public float Pull => pull;
        public bool Held => held >= Workshop.HoldSeconds;
        public int Bridges { get { int n = 0; foreach (bool one in placed) if (one) n++; return n; } }
        public static Vector2 ClampAt(int side) => new Vector2(side == 0 ? -316 : -128, Top);

        public static void Open()
        {
            if (Current != null) return;
            for (int what = Workshop.Raw; what <= Workshop.Ebonite; what++) if (Shop.Band(what) && !Workshop.IsBand(Shop.Holding)) Shop.Place(Workshop.BandOf(what)); // what was brought is in hand
            var scene = BenchScene.Open("მოლეკულების კამერა", null);
            var self = scene.Window.gameObject.AddComponent<MoleculeBench>(); self.scene = scene; Current = self;
            for (int i = 0; i < 2; i++) if (Shop.Pulled(Shop.clamps[i])) self.stays[i] = Workshop.Stays(Shop.clamps[i]);
            scene.Window.Closed += () => { if (Current == self) Current = null; GameSaveManager.Instance.Commit(); };
            self.Build(); self.Update();
        }

        private Image Box(string name, Vector2 at, Vector2 size, Color color, Sprite sprite = null, Transform parent = null) => ReactionWorkbench.Rect(parent == null ? board : parent, name, at, size, color, sprite);

        private void Build()
        {
            board = (RectTransform)LabUI.Object(scene.Stage, "დაფა").transform; board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = new Vector2(1000, 440);
            scene.Stage.gameObject.AddComponent<RectMask2D>(); scene.Stage.GetComponent<Image>().color = WorkshopLook.Now.Stage;
            Box("სინათლე", new Vector2(-220, 30), new Vector2(560, 560), new Color(0.6f, 0.8f, 1, 0.16f), DecorArt.Soft());
            Box("ღერო", new Vector2(-222, Top + 20), new Vector2(400, 24), RoomArt.Ink); Box("ღერო", new Vector2(-222, Top + 20), new Vector2(388, 14), RoomArt.Brass);
            for (int i = 0; i < 9; i++) Box("თავიდან", new Vector2(-374 + i * 38, Top - Rest), new Vector2(20, 4), new Color(1, 1, 1, 0.5f)); // where every band ended before
            for (int i = 0; i < 2; i++)
            {
                var at = ClampAt(i); Box("სამაგრი", at + new Vector2(0, 6), new Vector2(84, 26), RoomArt.Ink); Box("სამაგრი", at + new Vector2(0, 6), new Vector2(72, 16), new Color32(204, 116, 70, 255));
                band[i] = Box("ზოლი", at, new Vector2(46, Rest), Color.white); band[i].rectTransform.pivot = new Vector2(0.5f, 1);
                weight[i] = Box("საწონი", at, new Vector2(74, 34), RoomArt.Brass); name_[i] = SaltBench.Label("", new Vector2(at.x, -196), 22, board); name_[i].rectTransform.sizeDelta = new Vector2(182, 30); name_[i].enableAutoSizing = true; name_[i].fontSizeMin = 20; name_[i].fontSizeMax = 22;
                size[i] = SaltBench.Label("", new Vector2(at.x, -168), 24, board);
            }
            Box("ღარი", new Vector2(HandleX, (HandleTop + HandleLow) / 2), new Vector2(18, HandleTop - HandleLow + 30), RoomArt.Ink); Box("ღარი", new Vector2(HandleX, (HandleTop + HandleLow) / 2), new Vector2(8, HandleTop - HandleLow + 20), new Color32(116, 128, 170, 255));
            handle = Box("სახელური", new Vector2(HandleX, HandleTop), new Vector2(84, 42), RoomArt.Ink).rectTransform; Box("სახელური", Vector2.zero, new Vector2(72, 30), new Color32(214, 92, 72, 255), null, handle); Box("სახელური", new Vector2(0, 5), new Vector2(60, 5), new Color32(250, 176, 150, 255), null, handle);
            var pad = Box("შეხება", new Vector2(HandleX, 0), new Vector2(150, 400), new Color(1, 1, 1, 0.004f)); pad.raycastTarget = true;
            pad.gameObject.AddComponent<ValveBench.Slide>().Moved = e => { if (RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var at)) PullTo(Mathf.InverseLerp(HandleTop, HandleLow, at.y)); };

            model = Box("მოდელი", ModelAt, new Vector2(376, 400), new Color32(24, 28, 58, 255)).rectTransform; model.gameObject.AddComponent<RectMask2D>();
            for (int i = 0; i < links.Length; i++) links[i] = Box("ძაფი", Vector2.zero, Vector2.one, Color.white, null, model);
            for (int i = 0; i < bridges.Length; i++) bridges[i] = Box("ხიდი", Vector2.zero, Vector2.one, Sulfur, null, model);
            for (int i = 0; i < beads.Length; i++) beads[i] = Box("რგოლი", Vector2.zero, new Vector2(20, 20), new Color32(226, 196, 134, 255), null, model);
            for (int i = 0; i < spots.Length; i++)
            {
                int spot = i; spots[i] = Box("ხიდის ადგილი", Vector2.zero, new Vector2(22, 22), new Color(1, 1, 1, 0.3f), DecorArt.Disc(), model);
                var touch = Box("შეხება", SpotAt(i), new Vector2(88, 66), new Color(1, 1, 1, 0.004f), null, model); touch.raycastTarget = true; touch.gameObject.name = "ხიდი " + (i + 1);
                var button = touch.gameObject.AddComponent<Button>(); button.transition = Selectable.Transition.None; button.onClick.AddListener(() => Bridge(spot));
            }
            modelWords = SaltBench.Label("", new Vector2(0, -180), 22, model); modelWords.rectTransform.sizeDelta = new Vector2(360, 32); modelWords.enableAutoSizing = true; modelWords.fontSizeMin = 16; modelWords.fontSizeMax = 22;
            SaltBench.Label("მოდელი", new Vector2(0, 184), 22, model).color = Sulfur;
            scene.Tool("რა მოდელია?", () => CompletionCard.Show("მოდელი და არა ფოტო", "ნამდვილი რეზინის ძაფი ათასობით ნახშირბადისა და წყალბადის ატომისგანაა. აქ თითო ბურთი ბევრ ატომს ნიშნავს, ყვითელი ხიდი კი გოგირდია. მოდელი მხოლოდ იმას გვიჩვენებს, როგორ მოძრაობს ძაფები.", "გასაგებია", null), false);
            QuickSlots.Beside(scene.Stage); again = ScienceClip.Button(scene, ScienceClip.Bridges); guide = Guide.Under(scene);
        }

        // ------------------------------------------------------------ what the player does

        /// <summary>Where the handle should be: 0 let go, 1 all the way down.</summary>
        public void PullTo(float to) => wants = Mathf.Clamp01(to);

        /// <summary>A bridge is put in or taken out; the model starts from its first shape again.</summary>
        public void Bridge(int spot)
        {
            if (Shop.pulled == 0 || pull > 0.05f) return;
            placed[spot] = !placed[spot]; slip = 0; held = 0; Juice.Bounce(spots[spot].transform); if (Audible) AmbientAudio.Instance?.Clink(placed[spot] ? 1.3f : 0.9f);
        }

        public bool Do(string what)
        {
            if (what == "pull") { PullTo(wants > 0.5f ? 0 : 1); return true; }
            if (what != "band" || pull > 0.05f || !Shop.Clamp()) return false;
            held = 0; for (int i = 0; i < 2; i++) stays[i] = Shop.Pulled(Shop.clamps[i]) ? Workshop.Stays(Shop.clamps[i]) : 0;
            if (Audible) AmbientAudio.Instance?.Seat();
            for (int what2 = Workshop.Raw; what2 <= Workshop.Ebonite; what2++) if (Shop.Band(what2) && !Shop.Pulled(what2) && !Workshop.IsBand(Shop.Holding)) Shop.Place(Workshop.BandOf(what2)); // the other one follows
            GameSaveManager.Instance.Commit(); return true;
        }

        private void LetGo()
        {
            held = 0; bool real = Shop.LetGo(); tried = Shop.pulled == 0 ? 0 : Workshop.LikeModel(Bridges);
            bool found = tried == Workshop.Springy && !Shop.modelled; if (found) Shop.modelled = true;
            if (!real && !found) return;
            GameSaveManager.Instance.Commit(); if (Audible) AmbientAudio.Instance?.Sparkle(); Juice.Sparkle(real ? weight[Shop.clamps[0] != 0 ? 0 : 1].rectTransform : model, 12);
            if (Shop.Pulled(Workshop.Springy)) { ScienceClip.First(scene, ScienceClip.Bridges); again.SetActive(true); }
        }

        // ------------------------------------------------------------ every frame

        private void Update()
        {
            var area = scene.Stage.rect; board.localScale = Vector3.one * Mathf.Min(area.width / 1000, area.height / 440);
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f); bool loaded = Shop.clamps[0] != 0 || Shop.clamps[1] != 0; if (!loaded && Shop.pulled == 0) wants = 0;
            pull = Mathf.MoveTowards(pull, wants, dt * (wants < pull ? 3.2f : 1.5f)); int now = Mathf.RoundToInt(pull * 8); if (now != notch) { notch = now; if (Audible) AmbientAudio.Instance?.Ratchet(0.8f + now * 0.05f); }
            if (pull > 0.95f) held += dt; else if (pull < 0.03f && held > 0) { if (Held) LetGo(); held = 0; }
            handle.anchoredPosition = new Vector2(HandleX, Mathf.Lerp(HandleTop, HandleLow, pull));
            for (int i = 0; i < 2; i++)
            {
                int what = Shop.clamps[i]; bool on = what != 0; band[i].enabled = weight[i].enabled = on; if (!on) { Set(name_[i], "ცარიელია"); Set(size[i], ""); continue; }
                if (held > 0) stays[i] = Mathf.Max(stays[i], Workshop.Stays(what) * Mathf.Clamp01(held / Workshop.HoldSeconds)); // held long enough, loose chains have moved for good
                float longer = Mathf.Max(Workshop.Stretch(what, pull), stays[i]); var r = band[i].rectTransform; r.sizeDelta = new Vector2(46 / Mathf.Sqrt(1 + longer), Rest * (1 + longer)); band[i].color = RubberOven.Tone(what);
                weight[i].rectTransform.anchoredPosition = new Vector2(r.anchoredPosition.x, Top - r.sizeDelta.y - 14);
                Set(name_[i], what == Workshop.Raw ? "უგოგირდო" : RubberOven.Recipe(what)); Set(size[i], "10 → " + Mathf.RoundToInt(10 * (1 + longer)) + " სმ");
            }
            Model(); Tray(); Words(loaded);
        }
        private static void Set(TMP_Text label, string text) { if (label.text != text) label.text = text; }

        private static Vector2 SpotAt(int spot) => new Vector2(spot % 2 == 0 ? -52 : 52, (1 - spot / 2) * 2 * BeadStep + 14);
        private void Model()
        {
            bool on = Shop.pulled != 0; int kind = Workshop.LikeModel(Bridges); float free = pull * (kind == Workshop.Ebonite ? 0.08f : 1);
            if (kind == Workshop.Raw && on) slip = Mathf.Max(slip, pull * Mathf.Clamp01(0.4f + held));
            Vector2 At(int chain, int bead)
            {
                float step = BeadStep * (1 + 0.42f * free), zig = Mathf.Lerp(11, 3, free);
                return new Vector2((chain - 1) * 104 + (bead % 2 == 0 ? zig : -zig), ((Beads - 1) / 2f - bead) * step + 14 + (chain - 1) * 46 * slip);
            }
            for (int c = 0; c < Chains; c++) for (int b = 0; b < Beads; b++)
            {
                var bead = beads[c * Beads + b]; bead.enabled = on; bead.rectTransform.anchoredPosition = At(c, b);
                if (b > 0) { var link = links[c * (Beads - 1) + b - 1]; link.enabled = on; ScienceClip.Line(link, At(c, b - 1), At(c, b), 7, new Color32(170, 138, 90, 255)); }
            }
            for (int i = 0; i < placed.Length; i++)
            {
                int chain = i % 2, bead = 1 + i / 2 * 2; Vector2 a = At(chain, bead), b = At(chain + 1, bead); bridges[i].enabled = on && placed[i]; ScienceClip.Line(bridges[i], a, b, 12, Sulfur);
                spots[i].enabled = on && !placed[i] && pull < 0.05f; spots[i].rectTransform.anchoredPosition = (a + b) / 2;
            }
            Set(modelWords, !on ? "ჯერ ნამდვილი ზოლი გაწელე" : "ხიდები: " + Bridges + " • ჰგავს: " + RubberOven.Recipe(kind));
        }

        private void Tray()
        {
            bool hold = Workshop.IsBand(Shop.Holding), loaded = Shop.clamps[0] != 0 || Shop.clamps[1] != 0, can = loaded || Shop.pulled != 0; string key = (hold ? "band" + Shop.Holding : "") + (can ? wants > 0.5f ? "up" : "down" : ""); if (key == offered) return;
            offered = key; Ui.Clear(scene.Tray); tiles.Clear();
            if (hold) Put("band", QuickSlots.Name(Shop.Holding), QuickSlots.Picture(Shop.Holding));
            if (can) Put("pull", wants > 0.5f ? "გაშვება" : "ჩამოწევა", PullSprite(wants > 0.5f));
            void Put(string id, string name, Sprite sprite) => tiles[id] = SaltBench.Tile(scene, name, sprite, Color.white, () => Do(id), e =>
            {
                if (id == "band" && RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var at) && at.x < -40 && at.x > -420) Do(id);
            }, _ => { });
        }

        private void Words(bool loaded)
        {
            bool hold = Workshop.IsBand(Shop.Holding); string head, why; int two = Shop.pulled & Shop.pulled - 1;
            if (pull > 0.9f) (head, why) = Held ? ("ახლა გაუშვი!", "უყურე, რომელი დაბრუნდება.") : ("დაიჭირე…", "ერთნაირი ძალა ორივეს.");
            else if (!loaded && Shop.pulled == 0) (head, why) = hold ? ("ზოლი სამაგრში ჩადე", "მერე მეორეც, და ერთად გაწელე.") : ("რას აკეთებს გოგირდი რეზინში?", "ცხელი კუთხის ღუმელში ორი ზოლი გამოაცხვე და მოიტანე.");
            else if (hold && !Shop.Pulled(Workshop.WhatBand(Shop.Holding))) (head, why) = ("კიდევ ერთი ზოლი გაქვს", "სამაგრში ჩადე და ისიც გაწელე.");
            else if (Shop.pulled == 0) (head, why) = ("სახელური ჩამოწიე", "წყვეტილი ხაზი აჩვენებს, სად მთავრდებოდა ზოლი თავიდან.");
            else if (Shop.Compared && tried is 0 or Workshop.Springy) (head, why) = ("ხიდებმა ძაფები უკან დააბრუნა!", "შუასადებიც ასეთი უნდა: შეიკუმშოს და უკან გაიწიოს. ღუმელში გამოაცხვე.");
            else if (tried == Workshop.Raw && Bridges == 0 && slip > 0.5f) (head, why) = ("ხიდების გარეშე ძაფები გასრიალდა", "უკან არაფერი აბრუნებს. სცადე: ძაფებს შორის წრეს შეეხე და ხიდი ჩასვი.");
            else if (tried == Workshop.Ebonite && Bridges > Workshop.FewBridges) (head, why) = ("ბევრი ხიდი ძაფებს აღარ უშვებს", "ასეთი რეზინი მაგარია და თითქმის არ იწელება. მოაკელი ხიდები!");
            else if (Shop.modelled && two == 0) (head, why) = ("მოდელი უკვე იცი, ახლა შეადარე", "სხვა გოგირდით გამომცხვარი ზოლიც მოიტანე.");
            else if (Bridges > 0) (head, why) = ("მოდელი მზადაა", "სახელური ჩამოწიე, დაიჭირე და გაუშვი.");
            else (head, why) = (Shop.Pulled(Workshop.Raw) ? "უგოგირდო ზოლი გრძელი დარჩა" : "ზოლი უკან დაბრუნდა", "რატომ? მოდელში ძაფებს შორის ხიდები ჩასვი და ისევ გაწელე.");
            Set(scene.Headline, head); Set(scene.Detail, why);
            var tile = tiles.TryGetValue("band", out var t) && Shop.pulled == 0 ? t : null; int side = Shop.clamps[0] == 0 ? 0 : 1;
            guide.Say(null, tile, tile == null ? null : name_[side].rectTransform);
        }

        private static Sprite PullSprite(bool up) => DecorArt.Paint("chamber_pull_" + up, 22, 28, p =>
        {
            Color32 red = new Color32(214, 92, 72, 255); p.Box(8, 0, 13, 27, red, RoomArt.Ink); for (int i = 0; i < 10; i++) { int y = up ? 27 - i : i; p.Fill(10 - i, y, 11 + i, y, RoomArt.Ink); if (i > 1) p.Fill(12 - i, y, 9 + i, y, red); }
        });
    }
}
