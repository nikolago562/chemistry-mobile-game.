using UnityEngine;
using Stage = ChemistryGame.SaltValve.Stage;

namespace ChemistryGame
{
    /// <summary>Ana's side of the inks: the trial table and the display of finished strips in the reading room, her two requests, and the exhibition they lead to.</summary>
    public sealed class LabInks : MonoBehaviour
    {
        /// <summary>The room's own reading desk (RoomArt); the inks stand on its free end.</summary>
        public static readonly Vector2 TableAt = new Vector2(-5.2f, -2.6f);
        private const int Shown = 3;
        private LabGame game;
        private SchoolNPC ana;
        private GameObject table;
        private SpriteRenderer board, title, light, glow;
        private readonly SpriteRenderer[] garlands = new SpriteRenderer[2];
        private readonly SpriteRenderer[] strips = new SpriteRenderer[Shown];

        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static SaltLab Lab => Data.saltLab;
        private static SaltInk Ink => Lab.school.ink;
        private static SaltShow Exhibition => Lab.school.show;

        public void Build(LabGame lab, Transform room, SchoolNPC person)
        {
            game = lab; ana = person;
            table = new GameObject("მელნების მაგიდა"); table.transform.SetParent(room, false);
            LaboratoryArt.Draw(table.transform, "ჭიქა", TableAt + new Vector2(0.85f, 0.95f), BeakerSprite, 8);
            for (int i = 0; i < 2; i++) LaboratoryArt.Draw(table.transform, "მელანი", TableAt + new Vector2(i * 0.42f - 0.05f, 0.95f), InkBench.BottleSprite(SaltInk.Look(0)), 8).transform.localScale = Vector3.one * 0.55f;
            WorldInteractable.Create(table.transform, TableAt + new Vector2(0, -0.5f), new Vector2(2f, 1.5f), 2.7f, () => Ink.Home ? "მელნების ნაკრები შენთანაა" : "[E] ანას მელნები", () =>
            {
                if (Ink.Home) return;
                if (Ink.bench == Stage.Accepted) InkBench.Open(false, () => { Show(); if (Ink.bench == Stage.Complete) Card(); });
                else Card();
            }, null, Glow.Equipment, () => Ink.bench is Stage.Accepted or Stage.Complete);
            board = LaboratoryArt.Draw(room, "მელნების გამოფენა", new Vector2(-4, SchoolAreas.BackWall + 2.2f), DisplaySprite, -287);
            for (int i = 0; i < Shown; i++) strips[i] = LaboratoryArt.Draw(board.transform, "ზოლი", new Vector2(-0.52f + i * 0.52f, -0.5f), null, -286);
            title = LaboratoryArt.Draw(room, "ნახატის წარწერა", new Vector2(2.2f, SchoolAreas.BackWall + 0.45f), TitleSprite, -285);
            // One of Nika's lights by the strips, and paper flags along the wall on an open exhibition.
            light = LaboratoryArt.Draw(room, "გამოფენის სანათი", new Vector2(-2.55f, SchoolAreas.BackWall + 2.3f), null, -285);
            glow = LaboratoryArt.Draw(room, "გამოფენის შუქი", new Vector2(-3.4f, SchoolAreas.BackWall + 2.2f), DecorArt.Soft(), -284); glow.transform.localScale = Vector3.one * 6; glow.color = new Color(1f, 0.84f, 0.5f, 0.4f);
            for (int i = 0; i < 2; i++) garlands[i] = LaboratoryArt.Draw(room, "ალმები", new Vector2(i == 0 ? -4.4f : 3.7f, SchoolAreas.BackWall + 2.8f), GarlandSprite, -283); // either side of the door, low enough for the camera
            Show();
        }

        /// <summary>Ana is waiting to tell or give something about the inks.</summary>
        public static bool Asks(Stage stage) => Ink.Open(Lab) && Ink.Now == stage;

        /// <summary>Returns false when there is nothing to say about inks, so she talks about her pictures.</summary>
        public bool Talk(System.Action pictures)
        {
            if (!Ink.Open(Lab)) return Invite(pictures);
            var dialogue = game.Dialogue;
            void Request() { dialogue.End(); Card(); }
            if (Ink.Now == Stage.None && !Ink.Home) dialogue.Line(Request, "ნახატს წარწერა აკლია. ძველი მელანი გამითავდა.", "ორი ბოთლი ვიპოვე, ორივე შავია. რომელია ის, ძველი?");
            else if (Ink.Now == Stage.None) dialogue.Line(Request, "შენი ზოლები გამოფენაზე ჩამოვკიდე, ნახე!", "კიდევ ერთი წარწერა მინდა. თან რაღაც მოვიფიქრე, რომ ზოლს აღარ უდარაჯო.");
            else if (Ink.Now == Stage.Complete) dialogue.Line(Request, Ink.Home ? "ზუსტად ეს მელანია! აი, რაც დაგპირდი." : "ზუსტად ეს მელანია! წარწერა უკვე დავასრულე.");
            else dialogue.Offer("რაზე ვილაპარაკოთ?", ("მელანი", Request), ("ნახატი", pictures), ("მერე", dialogue.End));
            return true;
        }

        /// <summary>Her exhibition, once both ink requests are done.</summary>
        private bool Invite(System.Action pictures)
        {
            if (!Exhibition.Open(Lab)) return false;
            var dialogue = game.Dialogue;
            void Request() { dialogue.End(); Invitation(); }
            if (Exhibition.Ready(Lab.school)) dialogue.Line(Request, "სურათი, ზოლი, სანათი... ყველაფერი თავის ადგილზეა!");
            else if (Exhibition.stage == Stage.None && Exhibition.opened == 0) dialogue.Line(Request, "ამ კედელს ვუყურებ და ვფიქრობ: ნამდვილი გამოფენა გამოვა!", "შენი მარილის სურათი, შენი ზოლი და ნიკას სანათი, ერთად.");
            else if (Exhibition.stage == Stage.None) dialogue.Line(Request, "გამოფენა ყველას მოეწონა! ახლის გაკეთება არ გინდა?");
            else dialogue.Offer("რაზე ვილაპარაკოთ?", ("გამოფენა", Request), ("ნახატი", pictures), ("მერე", dialogue.End));
            return true;
        }

        private void Invitation()
        {
            var school = Lab.school;
            string left = (Exhibition.Picture(school) ? "" : "\n• მარილის სურათი: აქ, ანასთან") + (Exhibition.Strip(school) ? "" : "\n• ფერების ზოლი: შენს მაგიდასთან") + (Exhibition.Light(school) ? "" : "\n• სანათი: დერეფანში, ნიკასთან");
            string task = (Exhibition.stage == Stage.Accepted ? "<b>კიდევ აკლია</b>" : "<b>სამი ახალი ნამუშევარი</b>") + left;
            string reward = "<b>" + Exhibition.Reward + " ქიმქოინი</b>\nდა ანათებული კედელი შენი ნამუშევრებით.";
            var taskArt = LabSchool.PictureSprite(1 + school.pictures % 3);
            if (Exhibition.Ready(school))
                CompletionCard.Request("გამოფენა მზადაა!", null, null, reward, CoinSprite, "გავხსნათ", () =>
                {
                    int coins = Exhibition.Begin(Lab);
                    if (coins == 0) return;
                    GetComponent<LabSchool>().Paid(coins); Show();
                    Emotes.Show(ana.transform, EmoteKind.Heart, 0.4f);
                    game.HUD.Notify("გამოფენა გაიხსნა! +" + coins);
                });
            else if (Exhibition.stage == Stage.Accepted) CompletionCard.Request("ანას გამოფენა", task, taskArt, reward, CoinSprite, "გასაგებია", () => { });
            else
            {
                Exhibition.Offer(); Save();
                CompletionCard.Request("ანას გამოფენა", task, taskArt, reward, CoinSprite, "გავაკეთოთ", () =>
                {
                    if (!Exhibition.Accept(Lab)) return;
                    if (Lab.plan.kind == SaltPlan.Kind.None) Lab.plan.Pin(SaltPlan.Kind.Show, Lab);
                    Save();
                }, "მერე", () => { });
            }
        }

        /// <summary>One card per request: the offer, the reminder and the reward.</summary>
        private void Card()
        {
            bool second = Ink.Home;
            string name = second ? "ანას ახალი წარწერა" : "ანას მელანი";
            string task = second ? "<b>კიდევ ერთი მელანი</b>\nშენს ლაბორატორიაში, მელნების მაგიდასთან: იპოვე ნიმუშის წყვილი." : "<b>შეადარე ორი მელანი</b>\nმელნების მაგიდასთან, აქვე: იპოვე, რომელი ჰგავს ანას ნიმუშს.";
            string reward = second ? "<b>ზოლის ამწე</b>\nხაზთან ზოლს თვითონ ამოიღებს, შენ კი სხვა საქმეს მიხედავ." : "<b>მელნების მაგიდა შენს ლაბორატორიაში</b>\nახალ მელნებს შინ შეადარებ.";
            Sprite taskArt = StripSprite(0, 0, 1, SaltInk.Mark), rewardArt = second ? LiftSprite : TableSprite;
            if (Ink.Now == Stage.Complete)
                CompletionCard.Request("ნიმუშის წყვილი ნაპოვნია!", null, null, reward, rewardArt, "ავიღებ", () =>
                {
                    if (!Ink.Claim()) return;
                    if (!Data.effectsOff) AmbientAudio.Instance?.Sparkle();
                    Emotes.Show(ana.transform, EmoteKind.Heart, 0.4f);
                    Save(); game.HUD.Notify(second ? "ამწე შენი მელნების მაგიდის უჯრაშია." : "მელნების მაგიდა უკვე შენს ლაბორატორიაში დგას.");
                });
            else if (Ink.Now == Stage.Accepted) CompletionCard.Request(name, task, taskArt, reward, rewardArt, "გასაგებია", () => { });
            else
            {
                Ink.Offer(); Save();
                CompletionCard.Request(name, task, taskArt, reward, rewardArt, "დავეხმარები", () =>
                {
                    if (!Ink.Accept(Lab)) return;
                    if (Lab.plan.kind == SaltPlan.Kind.None) Lab.plan.Pin(SaltPlan.Kind.Ink, Lab);
                    Save();
                }, "მერე", () => { });
            }
        }

        private void Save() { GameSaveManager.Instance.Commit(); Show(); }

        private int seen = -1, lit = -1;
        /// <summary>Strips matched at home hang here by the next visit; the first picture brings the table.</summary>
        private void Update() { if (seen != Ink.matched || lit != Lab.school.lights || table.activeSelf != Lab.school.pictures > 0) Show(); }

        private void Show()
        {
            seen = Ink.matched; lit = Lab.school.lights;
            // Taken on: a faint light marks the free place until a new one is made. Open: it shines.
            bool ready = Exhibition.Hangs || Exhibition.Light(Lab.school);
            light.enabled = Exhibition.Hangs || Exhibition.stage == Stage.Accepted; light.color = new Color(1, 1, 1, ready ? 1 : 0.4f);
            light.sprite = LabSchool.LightSprite((SaltSchool.Wish)((ready ? Mathf.Max(0, lit - 1) : lit) % 3), Exhibition.Hangs ? 1 : 0, 0);
            glow.enabled = Exhibition.Hangs; foreach (var flags in garlands) flags.enabled = Exhibition.Hangs;
            table.SetActive(Lab.school.pictures > 0);
            board.gameObject.SetActive(Ink.matched > 0); title.enabled = Ink.matched > 0;
            for (int i = 0; i < Shown; i++)
            {
                int round = Ink.matched - 1 - i;
                strips[i].enabled = round >= 0;
                if (round >= 0) strips[i].sprite = StripSprite(round, SaltInk.Answer(round), -1, SaltInk.Mark);
            }
        }

        private static Sprite Art(string key, int w, int h, System.Action<Px> draw) => DecorArt.Paint("lab_ink_" + key, w, h, draw, LabFixtures.PixelsPerUnit);

        /// <summary>The strip as it is now, small: one or two inks, and how far they have climbed.</summary>
        internal static Sprite StripSprite(int round, int left, int right, float front)
        {
            int step = Mathf.RoundToInt(front * 20);
            return Art($"strip_{round % 6}_{left}_{right}_{step}", 12, 26, p =>
            {
                p.Box(0, 0, 11, 25, new Color32(252, 250, 242, 255), RoomArt.Ink);
                int Row(float share) => 4 + Mathf.RoundToInt(share * 19);
                for (int x = 2; x < 10; x += 2) p.Dot(x, Row(SaltInk.Mark), UiTokens.Coral);
                foreach (var (ink, x) in new[] { (left, right < 0 ? 3 : 2), (right, 7) })
                {
                    if (ink < 0) continue;
                    int wide = right < 0 ? 5 : 2;
                    if (step == 0) { p.Fill(x, 3, x + wide, 5, SaltInk.Look(round)); continue; }
                    foreach (int pigment in SaltInk.Inks(round)[ink]) { int y = Row(SaltInk.Pigments[pigment].climb * step / 20f); p.Fill(x, y, x + wide, y + 1, SaltInk.Pigments[pigment].color); }
                }
            });
        }
        private static Sprite CoinSprite => Art("coin", 24, 24, p => { p.Disc(11.5f, 11.5f, 11, RoomArt.Ink); p.Disc(11.5f, 11.5f, 10, new Color32(239, 194, 102, 255)); p.Disc(11.5f, 11.5f, 7.5f, new Color32(214, 160, 70, 255)); p.Disc(11.5f, 11.5f, 6.5f, new Color32(250, 216, 130, 255)); p.Fill(10, 8, 13, 15, new Color32(170, 118, 48, 255)); });
        private static Sprite GarlandSprite => Art("garland", 116, 18, p =>
        {
            for (int x = 0; x < 116; x++) p.Dot(x, 16 - Mathf.RoundToInt(3 * Mathf.Sin(x % 50 / 50f * Mathf.PI)), RoomArt.Ink);
            for (int i = 0; i < 9; i++)
            {
                int x = 2 + i * 25 / 2, y = 15 - Mathf.RoundToInt(3 * Mathf.Sin((x + 4) % 50 / 50f * Mathf.PI)); Color32 color = SaltInk.Pigments[i % SaltInk.Pigments.Length].color;
                for (int row = 0; row < 9; row++) p.Fill(x + row / 2, y - row, x + 8 - row / 2, y - row, color);
            }
        });
        internal static Sprite BeakerSprite => Art("beaker", 18, 14, p =>
        {
            p.Fill(0, 0, 17, 12, RoomArt.Ink); p.Fill(1, 1, 16, 13, new Color32(214, 238, 225, 255)); p.Fill(1, 1, 16, 7, new Color32(120, 190, 214, 255)); p.Fill(3, 9, 3, 12, Color.white);
        });
        internal static Sprite LiftSprite => Art("lift", 22, 34, p =>
        {
            p.Fill(0, 0, 9, 2, RoomArt.Ink); p.Box(3, 2, 6, 33, RoomArt.Brass, RoomArt.Ink); p.Box(3, 29, 18, 33, RoomArt.Brass, RoomArt.Ink); p.Box(14, 24, 20, 30, RoomArt.Steel, RoomArt.Ink);
        });
        internal static Sprite TableSprite => Art("table", 34, 40, p =>
        {
            p.Box(3, 0, 7, 14, RoomArt.Steel, RoomArt.Ink); p.Box(26, 0, 30, 14, RoomArt.Steel, RoomArt.Ink); p.Box(0, 12, 33, 19, RoomArt.Cream, RoomArt.Ink);
            p.Box(3, 19, 11, 29, SaltInk.Look(0), RoomArt.Ink); p.Box(5, 29, 9, 32, RoomArt.Brass, RoomArt.Ink);
            p.Box(17, 19, 30, 39, new Color32(252, 250, 242, 255), RoomArt.Ink);
            p.Fill(19, 23, 28, 24, SaltInk.Pigments[0].color); p.Fill(19, 28, 28, 29, SaltInk.Pigments[2].color); p.Fill(19, 34, 28, 35, SaltInk.Pigments[4].color);
        });
        private static Sprite DisplaySprite => DecorArt.Paint("lab_ink_display", 42, 34, p => { p.Box(0, 0, 41, 33, new Color32(150, 104, 60, 255), RoomArt.Ink); p.Fill(3, 3, 38, 30, new Color32(92, 122, 112, 255)); }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));
        private static Sprite TitleSprite => DecorArt.Paint("lab_ink_title", 34, 9, p =>
        {
            p.Box(0, 0, 33, 8, RoomArt.Cream, RoomArt.Ink);
            for (int x = 4; x < 30; x += 4) { p.Fill(x, 3, x + 2, 3, RoomArt.Ink); p.Dot(x + x / 4 % 3, 5, RoomArt.Ink); p.Dot(x, 4, RoomArt.Ink); }
        }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));
    }

    /// <summary>The ink table at home. Its strip climbs on the lab's time, wherever the player is.</summary>
    public sealed class InkTable : MonoBehaviour
    {
        /// <summary>Behind the furniture place at (6.6, -3.1), with room to stand between them.</summary>
        public static readonly Vector2 At = new Vector2(6.3f, -1.1f);
        private const float Top = 0.98f;
        private SpriteRenderer strip, beaker, lift, ready, late;
        private SaltLabRoom room;
        private Transform root;
        private bool wasWet;
        private static SaltInk Ink => GameSaveManager.Instance.Data.saltLab.school.ink;

        public void Initialize(SaltLabRoom lab, Transform parent) { room = lab; root = parent; Update(); }

        private void Stand()
        {
            room.Draw("მელნების მაგიდა", At, Vector2.zero, 0).sprite = RoomArt.Counter(46);
            AcademyArt.ContactShadow(root, At, 2, -298);
            room.Solid(At, new Vector2(1.9f, 0.5f), new Vector2(0, 0.25f));
            room.Draw("მელანი", At, new Vector2(-0.62f, Top), 1).sprite = InkBench.BottleSprite(SaltInk.Look(0));
            lift = room.Draw("ზოლის ამწე", At, new Vector2(0.05f, Top), 1); lift.sprite = LabInks.LiftSprite;
            strip = room.Draw("ზოლი", At, Vector2.zero, 2);
            beaker = room.Draw("ჭიქა", At, new Vector2(0.45f, Top), 3); beaker.sprite = LabInks.BeakerSprite;
            ready = LaboratoryArt.Draw(root, "ზოლი მზადაა", At + new Vector2(0.45f, Top + 1.4f), SaltBench.BadgeSprite(true), 9);
            late = LaboratoryArt.Draw(root, "ზოლი გადღაბნილია", At + new Vector2(0.45f, Top + 1.4f), SaltBench.BadgeSprite(false), 9);
            WorldInteractable.Create(root, At + new Vector2(0, -0.5f), new Vector2(2.4f, 1.5f), 2.7f, () => "[E] მელნების მაგიდა", () => InkBench.Open(true), null, Glow.Equipment, () => Ink.matched < 2 && !Ink.strip.wet || Ink.help == Stage.Claimed && !Ink.lift);
            wasWet = Ink.strip.wet;
        }

        private void Update()
        {
            if (strip == null) { if (!Ink.Home) return; Stand(); }
            var now = Ink.strip;
            var art = LabInks.StripSprite(Ink.matched, now.left, now.right, now.front);
            if (strip.sprite != art) strip.sprite = art;
            strip.transform.localPosition = At + new Vector2(0.45f, Top + (now.wet ? 0.1f : 0.45f));
            lift.enabled = Ink.lift;
            ready.enabled = now.Good; late.enabled = now.Over;
            if (wasWet && !now.wet && Ink.lift && InkBench.Current == null && !GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Clink(1.3f);
            wasWet = now.wet;
        }
    }
}
