using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Demo = ChemistryGame.Workshop.Demo;

namespace ChemistryGame
{
    /// <summary>On the exhibition stage: the player shows a project with one steady hand, then tells the audience what they just saw.</summary>
    public sealed class ShowBench : MonoBehaviour
    {
        public static ShowBench Current { get; private set; }
        private static Workshop Shop => GameSaveManager.Instance.Data.saltLab.workshop;
        internal static readonly string[] Audience = { "luka", "ana", "nika" };
        private const float Middle = -60, GaugeTall = 300;

        private sealed class Words { public string Name, Start, Hint, Spill, Refill; public string[] Lines, Looks; public int[] Order; }
        /// <summary>The first line fits what is seen; each of the others has a word on where to look again.</summary>
        private static readonly Words[] All =
        {
            new Words { Name = "თვითმორწყავი ქოთანი", Start = "ავზში წყალი ჩაასხი", Hint = "დააჭირე და გეჭიროს, მწვანეში კი გაუშვი.", Spill = "წყალი გადმოიღვარა!", Refill = "ავზის დაცლა",
                Lines = new[] { "წყალი ზოლს აჰყვა და მიწა დაასველა", "მიწა ზემოდან მოვრწყე", "ზოლი მშრალი დარჩა" }, Looks = new[] { "", "მიწას ზემოდან წვეთიც არ დასცემია.", "ზოლს უყურე: ქვემოდან ზემოთ მუქდება." }, Order = new[] { 1, 0, 2 } },
            new Words { Name = "გაზი და სანთელი", Start = "ქილა სანთელთან გადახარე", Hint = "გაზი უხილავია, აქ ღრუბლად ჩანს. მწვანეში გაუშვი.", Spill = "გაზი სანთელს ასცდა!", Refill = "ახალი ქილა",
                Lines = new[] { "გაზი ქვემოთ ჩაიღვარა და ალი დაფარა", "სანთელი ქარმა ჩააქრო", "გაზი მაღლა აფრინდა" }, Looks = new[] { "", "ალი მშვიდად იდგა, სანამ გაზი არ მიწვდა.", "ქილა ზემოთაა, სანთელი კი ქვემოთ. სად წავიდა გაზი?" }, Order = new[] { 2, 1, 0 } },
            new Words { Name = "შეერთება, რომელიც არ ჟონავს", Start = "ორივე მილში გაზი გაუშვი", Hint = "დააჭირე და გეჭიროს, მწვანეში კი გაუშვი.", Spill = "წნევამ წყალი გადმოასხა!", Refill = "აბაზანის შევსება",
                Lines = new[] { "შალთან ბუშტები ამოდის, რეზინთან კი არც ერთი", "ორივე ერთნაირად ჟონავს", "რეზინი მეტ გაზს უშვებს" }, Looks = new[] { "", "მარჯვენა შეერთებას დააკვირდი.", "ნახე, რომელ მხარეს ამოდის ბუშტები." }, Order = new[] { 0, 2, 1 } },
            new Words { Name = "ერთი გაზი, ორი პასუხი", Start = "ორივე სინჯარაში გაზი გაატარე", Hint = "დააჭირე და გეჭიროს, მწვანეში კი გაუშვი.", Spill = "სითხე ამოშხეფდა!", Refill = "სინჯარების შევსება",
                Lines = new[] { "გაზი ორივეშია, მაგრამ მხოლოდ კირიანი წყალი გათეთრდა", "ორივე სინჯარა გათეთრდა", "უბრალო წყალი გათეთრდა" }, Looks = new[] { "", "მარჯვენა ისევ გამჭვირვალეა.", "ნახე, რომელ სინჯარაში ჩნდება თეთრი." }, Order = new[] { 1, 2, 0 } },
        };
        public static string NameOf(int project) => project == Workshop.ShowHub ? "წყლის გამანაწილებელი" : All[project].Name;
        public static Sprite Picture(int project) => project switch { Workshop.ShowPlanter => GreenhousePlanter.Picture(Shop.wick, GreenhousePlanter.Steps), Workshop.ShowGas => WorkshopTable.JarSprite, Workshop.ShowJoint => WorkshopTable.SwitchSprite(0), Workshop.ShowHub => WorkshopTable.HubSprite(6, false, true, true, 2), _ => WorkshopTable.PlaqueSprite(0) };

        private BenchScene scene;
        private RectTransform board;
        private Demo demo;
        private Words words;
        private Action closed;
        private Mood mood;
        private string state;
        private readonly Image[] faces = new Image[Audience.Length];
        private Image[] puffs, drops;
        private Image gauge, main, stream, tool, left;
        /// <summary>Buttons that share the whole tray, and the width they were last fitted to.</summary>
        private readonly List<GameObject> filling = new List<GameObject>();
        private float trayWide;
        public Demo Now => demo;
        public string Headline => scene.Headline.text;

        public static ShowBench Open(int project, Action closed)
        {
            if (Current != null || !Shop.CanShow(project)) return Current;
            var scene = BenchScene.Open(All[project].Name, null);
            var self = scene.Window.gameObject.AddComponent<ShowBench>();
            self.scene = scene; self.closed = closed; self.words = All[project]; self.demo = new Demo { project = project }; Current = self;
            scene.Window.Closed += () => { if (Current == self) Current = null; closed?.Invoke(); };
            self.Build();
            return self;
        }

        private Image Box(string name, Vector2 at, Vector2 size, Color color, Sprite sprite = null) => ReactionWorkbench.Rect(board, name, at, size, color, sprite);
        private Image[] Dots(int count, float size, Color color) { var all = new Image[count]; for (int i = 0; i < count; i++) { all[i] = Box("ბუშტი", Vector2.zero, Vector2.one * size, color, WorkshopTable.Round); all[i].enabled = false; } return all; }

        private void Build()
        {
            board = (RectTransform)LabUI.Object(scene.Stage, "დაფა").transform;
            board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = new Vector2(1000, 440);
            scene.Stage.gameObject.AddComponent<RectMask2D>();
            float low = -GaugeTall / 2;
            Box("საზომი", new Vector2(-440, 0), new Vector2(44, GaugeTall + 10), RoomArt.Ink); Box("საზომი", new Vector2(-440, 0), new Vector2(34, GaugeTall), new Color32(38, 72, 78, 255));
            Box("მწვანე ზოლი", new Vector2(-440, low + GaugeTall * (Demo.Need + Demo.Most) / 2), new Vector2(34, GaugeTall * (Demo.Most - Demo.Need)), new Color32(96, 176, 104, 255));
            gauge = Box("რამდენი", new Vector2(-440, low), new Vector2(18, 0), RoomArt.Cream); gauge.rectTransform.pivot = new Vector2(0.5f, 0);
            for (int i = 0; i < faces.Length; i++) faces[i] = Box("მაყურებელი", new Vector2(420, 138 - 138 * i), Vector2.one * 124, Color.white, Portraits.Get(Audience[i], Mood.Neutral, false));
            switch (demo.project) { case Workshop.ShowPlanter: BuildPlanter(); break; case Workshop.ShowGas: BuildGas(); break; case Workshop.ShowJoint: BuildJoint(); break; default: BuildTubes(); break; }
            drops = Dots(9, 18, demo.project == Workshop.ShowGas ? new Color32(206, 222, 214, 170) : Blue);
            for (int i = 0; i < drops.Length; i++) drops[i].rectTransform.anchoredPosition = new Vector2(Middle - 250 + i * 62, -196 + i * 5 % 3 * 4);
            // Anywhere on the stage holds, so a thumb never covers what happens.
            var pad = Box("შეხება", Vector2.zero, new Vector2(1600, 440), new Color(1, 1, 1, 0.004f)); pad.raycastTarget = true; pad.gameObject.AddComponent<Press>().Bench = this;
            Show("start", words.Start, words.Hint);
        }

        // ------------------------------------------------------------ what the player does

        public void Hold(bool on)
        {
            bool was = demo.held; demo.Hold(on); if (demo.held == was && !demo.worked) return;
            if (demo.held && Audible) AmbientAudio.Instance?.Drop(0.9f);
            if (was && !on && !demo.worked && !demo.spilled) Show("start", "ცოტაც!", "კიდევ დააჭირე, სანამ მწვანემდე ავა.");
        }
        public void Refill() { if (!demo.Refill()) return; if (Audible) AmbientAudio.Instance?.Splash(); Show("start", "თავიდან!", words.Hint); }
        public void Tell(int line)
        {
            if (!demo.Asks) return;
            if (!demo.Say(line)) { Show("again", "მოდი, კიდევ ერთხელ ვნახოთ", words.Looks[line]); return; }
            var (head, why) = Claim(scene, Shop.Award(demo)); Show("done", head, why);
        }
        /// <summary>What a finished demonstration brings, saved before any of the celebration, so it can be claimed only once.</summary>
        internal static (string head, string why) Claim(BenchScene scene, int coins)
        {
            if (coins > 0) GameSaveManager.Instance.Data.chemCoins += coins;
            GameSaveManager.Instance.Commit(); if (coins != Workshop.NoAward && !Juice.Calm) Juice.Confetti(scene.Stage);
            if (Audible) AmbientAudio.Instance?.Sparkle();
            return coins == Workshop.NoAward ? ("ტაში! ისევ კარგად გამოვიდა.", "ეს ნამუშევარი დარბაზში უკვე დგას.") : Shop.medal == 1 ? ("ოქროს მედალი შენია!", "აირჩიე ერთი პრიზი შენი სახელოსნოსთვის.") : ("დარბაზი ტაშს უკრავს: +" + coins + " ქიმქოინი", "შენი ნამუშევარი დარბაზში დარჩება.");
        }

        private void Show(string to, string head, string why)
        {
            state = to; scene.Headline.text = head; scene.Detail.text = why;
            Ui.Clear(scene.Tray); filling.Clear(); trayWide = 0;
            if (to == "start")
            {
                var hold = LabUI.Button(scene.Tray, "დააჭირე და გეჭიროს", () => { }, 100); filling.Add(hold.gameObject); BenchScene.Ink(hold, UiTokens.Minimum, UiTokens.Body, Color.white); hold.gameObject.AddComponent<Press>().Bench = this;
            }
            else if (to == "spilled") Put(words.Refill, demo.project == Workshop.ShowGas ? WorkshopTable.JarSprite : SaltLineArt.Carried(5, false), Refill);
            else if (to == "done") { if (Shop.medal == 1) Put("პრიზი", MedalSprite, () => { scene.Window.Close(); Prize(Shop, true, closed); }); else Put("მზადაა", MedalSprite, scene.Window.Close); }
            else if (to == "ask") foreach (int line in words.Order)
            {
                int one = line; var button = LabUI.Button(scene.Tray, words.Lines[one], () => Tell(one), 100); button.name = "სიტყვა " + one; button.GetComponent<Image>().color = UiTokens.Paper;
                filling.Add(button.gameObject); BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label); button.GetComponentInChildren<TMPro.TMP_Text>().textWrappingMode = TMPro.TextWrappingModes.Normal; button.interactable = (demo.wrong & 1 << one) == 0;
            }
            void Put(string name, Sprite sprite, Action tap) => SaltBench.Tile(scene, name, sprite, Color.white, tap, _ => tap(), _ => { });
        }

        private void Update()
        {
            demo.Step(Mathf.Min(Time.unscaledDeltaTime, 0.05f));
            if (demo.spilled && state == "start") { if (Audible) AmbientAudio.Instance?.Splash(); Show("spilled", words.Spill, "არა უშავს! ეს არ ითვლება: გაიმეორე და ისევ აჩვენე."); }
            else if (demo.worked && state == "start") Show("run", "უყურე…", "");
            else if (demo.Asks && state is ("run" or "again")) Show("ask", "ლუკა: რა მოხდა?", "უთხარი მაყურებელს, რაც ახლა დაინახეთ.");
            if (filling.Count > 0 && trayWide != scene.TrayView.rect.width) { trayWide = scene.TrayView.rect.width; foreach (var one in filling) LabUI.Size(one, 112, (trayWide - 20 - 10 * (filling.Count - 1)) / filling.Count, 0); }
            var area = scene.Stage.rect; board.localScale = Vector3.one * Mathf.Min(area.width / 1000, area.height / 440);
            gauge.rectTransform.sizeDelta = new Vector2(18, GaugeTall * Mathf.Min(1, demo.level));
            foreach (var drop in drops) drop.enabled = demo.spilled;
            var now = demo.done ? Mood.Excited : demo.spilled ? Mood.Concerned : state == "ask" ? Mood.Happy : demo.worked && demo.run > 0.45f ? Mood.Surprised : demo.held || demo.worked ? Mood.Thinking : Mood.Neutral;
            if (now != mood) { mood = now; for (int i = 0; i < faces.Length; i++) faces[i].sprite = Portraits.Get(Audience[i], now, false); }
            float t = Juice.Calm ? 0.4f : Time.unscaledTime;
            switch (demo.project) { case Workshop.ShowPlanter: DrawPlanter(); break; case Workshop.ShowGas: DrawGas(t); break; case Workshop.ShowJoint: DrawJoint(t); break; default: DrawTubes(t); break; }
        }
        private void OnApplicationFocus(bool on) { if (!on && demo != null) Hold(false); }

        // ------------------------------------------------------------ the four projects

        private static readonly Color32 Blue = new Color32(120, 196, 226, 255), Glass = new Color32(196, 228, 224, 255), Copper = new Color32(201, 127, 80, 255), White = new Color32(246, 248, 244, 255);

        private void BuildPlanter()
        {
            main = Box("ქოთანი", new Vector2(Middle + 30, -16), new Vector2(62, 48) * 7.4f, Color.white);
            stream = Box("ნაკადი", new Vector2(-286, 30), new Vector2(12, 150), Blue); stream.rectTransform.pivot = new Vector2(0.5f, 1);
            tool = Box("დოქი", new Vector2(-330, 70), new Vector2(92, 92), Color.white, SaltLineArt.Carried(5, false)); tool.preserveAspect = true;
        }
        private void DrawPlanter()
        {
            int step = !demo.worked ? 0 : Mathf.Clamp((int)(demo.run * (GreenhousePlanter.Steps + 1)), 0, GreenhousePlanter.Steps);
            main.sprite = GreenhousePlanter.Picture(Shop.wick, step, 0, -1, Mathf.RoundToInt(17 * Mathf.Min(1, demo.level)));
            stream.enabled = demo.held; tool.rectTransform.localRotation = Quaternion.Euler(0, 0, demo.held ? -55 : 0);
        }

        private void BuildGas()
        {
            Box("მაგიდა", new Vector2(Middle, -186), new Vector2(520, 16), new Color32(134, 88, 54, 255));
            Box("სანთელი", new Vector2(Middle + 60, -122), new Vector2(54, 112), RoomArt.Ink); Box("სანთელი", new Vector2(Middle + 60, -122), new Vector2(44, 104), RoomArt.Cream);
            main = Box("ალი", new Vector2(Middle + 60, -66), new Vector2(66, 92), Color.white, WorkshopTable.FlameSprite); main.rectTransform.pivot = new Vector2(0.5f, 0);
            puffs = Dots(14, 34, new Color32(206, 222, 214, 170));
            tool = Box("ქილა", new Vector2(Middle - 70, 96), new Vector2(108, 156), Color.white, WorkshopTable.JarSprite);
        }
        private void DrawGas(float t)
        {
            float tilt = demo.spilled ? 150 : demo.worked && demo.run > 0.7f ? 0 : 118 * demo.level; tool.rectTransform.localRotation = Quaternion.Euler(0, 0, -tilt);
            bool falls = demo.held && demo.level > 0.25f || demo.worked && demo.run < 0.7f; Vector2 from = new Vector2(Middle, 70), to = new Vector2(Middle + 60, -40);
            for (int i = 0; i < puffs.Length; i++) { float k = Mathf.Repeat(t * 0.7f + i / (float)puffs.Length, 1); puffs[i].enabled = falls; puffs[i].rectTransform.anchoredPosition = Vector2.Lerp(from, to, k) + new Vector2((i * 37 % 100 / 100f - 0.5f) * (20 + 90 * k), -60 * k * k); }
            float flame = demo.worked ? 1 - Mathf.Clamp01((demo.run - 0.25f) * 4) : 1; main.enabled = flame > 0.02f;
            main.rectTransform.sizeDelta = new Vector2(66 * flame, (92 + (Juice.Calm ? 0 : 5 * Mathf.Sin(t * 13))) * flame);
        }

        private void BuildJoint()
        {
            Box("აბაზანა", new Vector2(Middle, -66), new Vector2(520, 252), RoomArt.Ink); Box("აბაზანა", new Vector2(Middle, -66), new Vector2(506, 238), Glass);
            main = Box("წყალი", new Vector2(Middle, -185), new Vector2(506, 204), new Color32(96, 168, 196, 255)); main.rectTransform.pivot = new Vector2(0.5f, 0);
            for (int i = 0; i < 2; i++)
            {
                float x = JointX(i); int what = i == 0 ? Workshop.Wool : Workshop.Rubber;
                Box("მილი", new Vector2(x, 62), new Vector2(46, 170), RoomArt.Ink); Box("მილი", new Vector2(x, 62), new Vector2(34, 170), Copper);
                Box("ნაწილი", new Vector2(x, -94), new Vector2(74, 120), RoomArt.Ink); Box("ნაწილი", new Vector2(x, -94), new Vector2(62, 108), White);
                Box("შუასადები", new Vector2(x, -28), new Vector2(92, 22), RoomArt.Ink); Box("შუასადები", new Vector2(x, -28), new Vector2(84, 14), WorkshopTable.Cloth(what));
                SaltBench.Label(WorkshopTable.ClothName(what), new Vector2(x, 172), 26, board);
            }
            puffs = Dots(12, 16, new Color(1, 1, 1, 0.92f));
        }
        private static float JointX(int side) => Middle + (side == 0 ? -130 : 130);
        private void DrawJoint(float t)
        {
            main.rectTransform.sizeDelta = new Vector2(506, demo.spilled ? 110 : 204);
            bool on = demo.held && demo.level > 0.12f || demo.worked && !demo.done;
            for (int i = 0; i < puffs.Length; i++) { float k = Mathf.Repeat(t * 0.8f + i * 0.29f, 1), side = i % 2 == 0 ? 1 : -1; puffs[i].enabled = on; puffs[i].rectTransform.anchoredPosition = new Vector2(JointX(0) + side * (52 + i % 3 * 9), -28 + k * 48); puffs[i].rectTransform.sizeDelta = Vector2.one * (10 + 10 * k); }
        }

        private static float TubeX(int side) => Middle + (side == 0 ? -110 : 110);
        private void BuildTubes()
        {
            for (int i = 0; i < 2; i++)
            {
                float x = TubeX(i); Box("სინჯარა", new Vector2(x, -20), new Vector2(96, 290), RoomArt.Ink); Box("სინჯარა", new Vector2(x, -20), new Vector2(84, 278), new Color32(70, 108, 116, 255));
                var fill = Box("სითხე", new Vector2(x, -159), new Vector2(84, 190), Blue); fill.rectTransform.pivot = new Vector2(0.5f, 0); if (i == 0) left = fill; else main = fill;
                SaltBench.Label(i == 0 ? "კირიანი წყალი" : "სუფთა წყალი", new Vector2(x, 154), 24, board);
            }
            puffs = Dots(14, 14, new Color(1, 1, 1, 0.9f));
            Box("სადგამი", new Vector2(Middle, -150), new Vector2(430, 74), RoomArt.Ink); Box("სადგამი", new Vector2(Middle, -150), new Vector2(418, 62), new Color32(236, 232, 218, 255));
        }
        private void DrawTubes(float t)
        {
            left.rectTransform.sizeDelta = main.rectTransform.sizeDelta = new Vector2(84, demo.spilled ? 90 : 190);
            left.color = Color.Lerp(Blue, White, demo.worked ? Mathf.Clamp01(demo.run * 1.6f) : 0);
            bool on = demo.held || demo.worked && demo.run < 0.8f;
            for (int i = 0; i < puffs.Length; i++) { puffs[i].enabled = on; puffs[i].rectTransform.anchoredPosition = new Vector2(TubeX(i % 2) + (i * 37 % 100 / 100f - 0.5f) * 58, -110 + Mathf.Repeat(t * 0.9f + i * 0.29f, 1) * 132); }
        }

        // ------------------------------------------------------------ choosing a project, and the upgrades

        /// <summary>Everything finished so far; the planter is only a suggestion.</summary>
        public static void Choose(Action closed)
        {
            var shop = Shop; if (!shop.invited) { shop.invited = true; GameSaveManager.Instance.Commit(); }
            LabWindow window = null; window = LabUI.Window("რას აჩვენებ?", 1236, 520);
            var row = LabUI.Row(window.Body, "არჩევანი", 18); row.childForceExpandWidth = true; row.childForceExpandHeight = true; LabUI.FlexibleHeight(row.gameObject);
            for (int i = 0; i < Workshop.Shows; i++)
            {
                if (!shop.CanShow(i)) continue;
                int one = i; WorkshopChoice.Card(row.transform, Workshop.Kind.Strips, () => { window.Close(); if (one == Workshop.ShowHub) HubStage.Open(closed); else Open(one, closed); }, true, shop.Showed(i) ? "უკვე გამოფენილია. ისევ აჩვენე!" : i == Workshop.ShowPlanter ? "ლუკა ამას ელოდება" : i == Workshop.ShowHub ? "სამი მოკლე ნაწილი" : "ჯერ არავის უნახავს", NameOf(i), Picture(i));
            }
        }

        public static readonly (int perk, string name, string what, string where)[] Perks =
        {
            (Workshop.Drip, "წვეთოვანი თავი", "ყოველი მოსავალი ერთი ნაჭრით მეტია", "სათბურში უკვე მუშაობს."),
            (Workshop.DoubleForm, "ორმაგი ფორმა", "ერთი ჩამოსხმა ორ ნაწილს იძლევა", "ცხელი ოთახის მაგიდაზე დევს."),
            (Workshop.Tank, "მინის აუზი", "ახალი ცდა: ბუშტები გაზზე ცურავს", "გაზის მაგიდასთან დგას. ერთი ქილა გაზი მიიტანე!"),
        };
        /// <summary>The same three upgrades: one as the prize, or for coins in the workshop.</summary>
        public static void Prize(Workshop shop, bool free, Action picked)
        {
            var data = GameSaveManager.Instance.Data;
            LabWindow window = null; window = LabUI.Window(free ? "აირჩიე ერთი პრიზი" : "ხელსაწყოები • " + data.chemCoins + " ქიმქოინი", 1120, 540);
            var row = LabUI.Row(window.Body, "არჩევანი", 18); row.childForceExpandWidth = true; row.childForceExpandHeight = true; LabUI.FlexibleHeight(row.gameObject);
            foreach (var one in Perks)
            {
                bool has = shop.HasPerk(one.perk), waits = !free && shop.medal == 1;
                var card = WorkshopChoice.Card(row.transform, Workshop.Kind.Strips, () =>
                {
                    if (!(free ? shop.Pick(one.perk) : shop.BuyPerk(one.perk, ref data.chemCoins))) return;
                    GameSaveManager.Instance.Commit(); window.Close(); picked?.Invoke();
                    LabGame.Instance.HUD.Notify(one.name + " შენია! " + one.where); if (Audible) AmbientAudio.Instance?.Sparkle();
                }, true, one.what + "\n" + (has ? "უკვე გაქვს" : free ? "" : waits ? "ერთი პრიზი დარბაზში გელოდება" : Workshop.PerkPrice + " ქიმქოინი"), one.name, PerkSprite(one.perk));
                card.interactable = !has && (free || !waits && data.chemCoins >= Workshop.PerkPrice);
            }
        }

        private static bool Audible => !GameSaveManager.Instance.Data.effectsOff;

        // ------------------------------------------------------------ pictures

        internal static Sprite MedalSprite => DecorArt.Paint("show_medal", 22, 32, p =>
        {
            Color32 ink = RoomArt.Ink, gold = new Color32(244, 196, 72, 255), pale = new Color32(255, 232, 150, 255), red = new Color32(206, 82, 82, 255);
            p.Box(4, 15, 9, 31, red, ink); p.Box(12, 15, 17, 31, new Color32(92, 146, 190, 255), ink); p.Disc(10.5f, 10, 10, ink); p.Disc(10.5f, 10, 9, gold); p.Disc(10.5f, 10, 6.5f, pale); p.Disc(10.5f, 10, 5.3f, gold); p.Fill(9, 6, 12, 14, pale); p.Fill(7, 9, 14, 11, pale);
        }, LabFixtures.PixelsPerUnit);
        internal static Sprite PerkSprite(int perk) => DecorArt.Paint("show_perk_" + perk, 44, 34, p =>
        {
            Color32 ink = RoomArt.Ink, copper = Copper, plaster = new Color32(236, 232, 218, 255);
            if (perk == Workshop.Drip)
            {
                p.Box(2, 24, 41, 30, copper, ink); foreach (int x in new[] { 7, 20, 33 }) { p.Box(x, 18, x + 4, 24, copper, ink); p.Disc(x + 2, 11, 3.4f, ink); p.Disc(x + 2, 11, 2.4f, Blue); p.Fill(x + 2, 14, x + 2, 15, ink); }
                p.Box(0, 0, 43, 5, new Color32(84, 58, 44, 255), ink); return;
            }
            if (perk == Workshop.DoubleForm)
            {
                p.Box(0, 2, 43, 31, new Color32(151, 107, 79, 255), ink); foreach (int x in new[] { 3, 23 }) { p.Box(x, 6, x + 17, 27, new Color32(94, 64, 48, 255), ink); p.Box(x + 3, 9, x + 14, 24, plaster, ink); p.Fill(x + 4, 22, x + 13, 23, Color.white); }
                return;
            }
            p.Box(0, 0, 43, 24, Glass, ink); p.Fill(1, 1, 42, 9, new Color32(168, 200, 194, 255)); p.Fill(3, 11, 4, 21, Color.white);
            foreach (var (x, y, r) in new[] { (11f, 15f, 5f), (25f, 14f, 4f), (35f, 16f, 5f) }) { p.Disc(x, y, r, ink); p.Disc(x, y, r - 1, new Color32(214, 226, 250, 255)); p.Dot((int)x - 1, (int)y + 1, Color.white); }
        }, LabFixtures.PixelsPerUnit);

        private sealed class Press : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
        {
            public ShowBench Bench;
            public void OnPointerDown(PointerEventData e) => Bench.Hold(true);
            public void OnPointerUp(PointerEventData e) => Bench.Hold(false);
        }
    }
}
