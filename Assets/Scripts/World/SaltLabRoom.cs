using System.Collections;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// The connected lab's room: runs the apparatus whether or not a close-up is open, and shows the same contents on the
    /// two benches, in the player's hands and on the planning board.
    /// </summary>
    public sealed class SaltLabRoom : MonoBehaviour
    {
        public static bool Spilling { get; private set; }
        /// <summary>When the latest first crystals showed (unscaled time).</summary>
        public static float CrystalsAt { get; private set; } = -1;

        // The salt line stands along the back wall: board, filter, crystals, then the packer (LabWing), with the aisle in front.
        public static readonly Vector2 FilterBench = new Vector2(-2.2f, 2.5f), DishBench = new Vector2(1.8f, 2.5f), PlanBoard = new Vector2(-5, 3.4f);
        public static readonly Vector2 LampAt = new Vector2(2.4f, -1.8f);
        /// <summary>Free floor where the shelf can stand; the shelf's place in the save counts from 1.</summary>
        public static readonly Vector2[] ShelfSpots = { new Vector2(-7, 0.2f), new Vector2(-4.8f, -2) };
        /// <summary>The player is choosing a new place; the shelf stays where it is until then.</summary>
        public static bool MovingShelf;
        public static readonly Vector2 SofaAt = new Vector2(-6.85f, -2.2f);
        /// <summary>The hatch down to the alchemist's workshop.</summary>
        public static readonly Vector2 HatchAt = new Vector2(-5, 0.55f);
        private const float Top = 1.12f, SaveSeconds = 5, StemX = 0.1f;
        /// <summary>From the funnel's stem to over the left dish.</summary>
        private static readonly int TubePixels = Mathf.RoundToInt((DishBench.x - 0.95f - FilterBench.x - StemX) * 24);
        private LabGame game;
        private Transform root;
        private SpriteRenderer stand, tube, puddle, carried, plan, jar;
        private readonly SpriteRenderer[] dishes = new SpriteRenderer[2];
        private readonly SpriteRenderer[] ready = new SpriteRenderer[2];
        private SpriteRenderer drop, clear, warning, sheet, fan, tank, clock, plate;
        private SpriteRenderer hatch, cups, lamp, lampGlow, lampWarning, loan;
        private bool wasLit;
        private bool sleeping;
        private readonly SpriteRenderer[] shelves = new SpriteRenderer[ShelfSpots.Length];
        private readonly GameObject[] shelfWalls = new GameObject[ShelfSpots.Length];
        private GhostHand hand;
        private Vector2 from;
        private TMPro.TMP_Text morning;
        private float still, atBench;
        private float nextSave, fall, nextWisp;
        private bool wasDripping;
        private readonly bool[] wasReady = new bool[2];

        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;

        public void Initialize(LabGame lab)
        {
            game = lab;
            PhoneAlert.Back(Lab.grow);
            Lab.shelf = Mathf.Min(Lab.shelf, ShelfSpots.Length); // the third place is the mirror's now
            CrystalsAt = -1; Spilling = MovingShelf = false;
            root = new GameObject("ორი მაგიდა").transform;
            root.position = game.Personal.RoomOrigin;
            LaboratoryArt.Draw(root, "სამუშაო ხალიჩა", new Vector2(0.9f, 0.45f), WorkRug, -299);
            Bench(FilterBench, "საფილტრავი მაგიდა", LabWorktop.Storage, () => SaltBench.Open(true));
            Bench(DishBench, "კრისტალების მაგიდა", LabWorktop.Models, () => SaltBench.Open(false));
            sheet = Draw("გაშლილი ნახაზი", FilterBench, new Vector2(0.95f, Top), 2); sheet.sprite = SheetSprite;
            fan = Draw("ვენტილატორი", DishBench, new Vector2(0.68f, Top + 0.1f), 0);
            plate = Draw("თბილი ფირფიტა", DishBench, new Vector2(-0.45f, Top - 0.08f), 0); plate.sprite = PlateSprite;
            tank = Draw("ავზი", FilterBench, new Vector2(-0.38f, Top + 1.42f), 2);
            for (int i = 0; i < ShelfSpots.Length; i++) Shelf(i);
            hatch = LaboratoryArt.Draw(root, "ლუკი", HatchAt, HatchSprite, -298);
            WorldInteractable.Create(root, HatchAt + new Vector2(0, 0.45f), new Vector2(1.9f, 1.2f), 2.2f, () => "[E] ქვემოთ, სახელოსნოში", () => { game.Personal.Move(true); game.Areas.Move(Workshop.Area); }, () => Lab.sawCrystals || Lab.workshop.seen, Glow.Door, () => !Lab.workshop.seen);
            Draw("სავარძელი", SofaAt, Vector2.zero, 0).sprite = RoomArt.Sofa;
            Draw("საბანი", SofaAt, new Vector2(0.45f, 0.62f), 1).sprite = BlanketSprite;
            AcademyArt.ContactShadow(root, SofaAt, 2.6f, -298);
            Solid(SofaAt, new Vector2(2.3f, 0.7f), new Vector2(0, 0.4f));
            WorldInteractable.Create(root, SofaAt + new Vector2(0, -0.6f), new Vector2(2.4f, 1.4f), 2.6f, () => "[E] ძილი", Bed, () => !sleeping, Glow.Optional, () => LabAtmosphere.Night);
            foreach (var lamp in new[] { SofaAt, FilterBench, DishBench }) LabAtmosphere.Instance?.AddGlow(root, lamp + new Vector2(0, 1.2f), new Color(1f, 0.76f, 0.44f), 6, true);
            clock = LaboratoryArt.Draw(root, "კედლის საათი", new Vector2(2.2f, game.Personal.BackWallY + 3), null, -285);
            stand = Draw("ძაბრი და ჭიქა", FilterBench, new Vector2(0, Top), 1);
            for (int i = 0; i < 2; i++) dishes[i] = Draw("ჯამი", DishBench, new Vector2(-0.95f + i * 1.0f, Top), 1);
            jar = Draw("მარილის ქილა", DishBench, new Vector2(1.1f, Top + 0.05f), 1);
            tube = Draw("მილი", FilterBench, new Vector2(0.1f, Top + 0.42f), 3);
            tube.sprite = SaltLineArt.Tube(TubePixels);
            puddle = LaboratoryArt.Draw(root, "გუბე", Vector2.zero, DecorArt.Puddle(1), -298);
            drop = Draw("წვეთი", FilterBench, Vector2.zero, 4); drop.sprite = DropSprite;
            clear = Badge(true); warning = Badge(false); ready[0] = Badge(true); ready[1] = Badge(true);
            wasDripping = Lab.Dripping; wasLit = Lab.battery.Lit;
            for (int i = 0; i < 2; i++) wasReady[i] = Lab.At(i)?.Ready == true;
            plan = Draw("ნახაზების დაფა", PlanBoard, Vector2.zero, 0);
            Solid(PlanBoard, new Vector2(1.5f, 0.4f), new Vector2(0, 0.2f));
            AcademyArt.ContactShadow(root, PlanBoard, 1.9f, -298);
            WorldInteractable.Create(root, PlanBoard + new Vector2(0, -0.6f), new Vector2(2f, 1.4f), 2.9f, () => "[E] ნახაზი", SaltBench.OpenPlan, null, Glow.Optional);
            carried = LaboratoryArt.Draw(game.player.transform, "ჭიქა ხელში", new Vector2(0.45f, 0.1f), null, 8);
            gameObject.AddComponent<LabWing>().Initialize(this, game, root);
            gameObject.AddComponent<InkTable>().Initialize(this, root);
            gameObject.AddComponent<ProductTable>().Initialize(this, game, root);
            gameObject.AddComponent<GrowShelf>().Initialize(this, root);
            gameObject.AddComponent<FirstProject>().Initialize(game, root);
            gameObject.AddComponent<Pointer>().Initialize(game);
            var note = PersonalLab.Label(root, "", DishBench + new Vector2(0, 3.4f), UiTokens.Ink); // over the dishes it is about
            note.sizeDelta = new Vector2(230, 44); note.name = "ღამის შედეგი";
            LabUI.Fill(LabUI.Panel(note, "ფონი", UiTokens.Paper).rectTransform);
            morning = LabUI.Text(note, "", 20, UiTokens.Ink); morning.alignment = TMPro.TextAlignmentOptions.Center; morning.fontStyle = TMPro.FontStyles.Bold;
            LabUI.Fill(morning.rectTransform, 4);
            Show();
        }

        /// <summary>Sleeping is always allowed and never required; the card says what the night does.</summary>
        private void Bed() => CompletionCard.Show("დავიძინოთ დილამდე?", "დღე " + Lab.day + ". ღამით მაგიდები მუშაობას აგრძელებს.", "ძილი", () => StartCoroutine(Night()), "ჯერ არა", () => { });

        private IEnumerator Night()
        {
            if (sleeping) yield break;
            sleeping = true;
            yield return ScreenFade.To(1);
            // The whole night and its save are one step: closing the app before it leaves the evening, after it the morning.
            int grams = Mathf.RoundToInt(Lab.Sleep()), coins = Lab.wing.Ship();
            GameSaveManager.Instance.Data.chemCoins += coins;
            GameSaveManager.Instance.Commit();
            game.HUD.Refresh();
            SchoolCalendar.Refresh();
            LabAtmosphere.Instance?.Apply(true);
            // Told on the dark screen, so the morning opens on the benches with nothing over them.
            var words = LabUI.Text(LabUI.Root, "<b>დღე " + Lab.day + "</b>" + (grams > 0 ? "\n<size=70%>ღამით " + grams + " გ მარილი გაშრა</size>" : "") + (coins > 0 ? "\n<size=70%>დილით კოლოფი გაიყიდა: +" + coins + " ქიმქოინი</size>" : ""), UiTokens.Display, UiTokens.Paper);
            words.name = "დილა"; words.alignment = TMPro.TextAlignmentOptions.Center; words.raycastTarget = false;
            LabUI.Fill(words.rectTransform);
            yield return new WaitForSecondsRealtime(grams > 0 ? 1.6f : 0.8f);
            Destroy(words.gameObject);
            sleeping = false;
            yield return ScreenFade.To(0);
        }

        /// <summary>The bench arrives in its corner, lent with Nika's tag on it or bought; nobody ends up inside it.</summary>
        private void LampCorner()
        {
            Bench(LampAt, "ნათურის მაგიდა", LabWorktop.Island, () => LampBench.Open(), () => Lab.Lent ? "[E] ნიკას ნათურა" : "[E] ნათურის მაგიდა");
            loan = Draw("ნიკას იარლიყი", LampAt, new Vector2(-1.35f, 0.35f), 1); loan.sprite = LoanSprite;
            cups = Draw("ბატარეა", LampAt, new Vector2(-0.45f, Top), 1);
            lamp = Draw("ნათურა", LampAt, new Vector2(1.05f, Top), 1);
            lampGlow = LaboratoryArt.Draw(root, "ნათურის შუქი", LampAt + new Vector2(1.05f, Top + 0.9f), DecorArt.Soft(), 10);
            lampGlow.transform.localScale = Vector3.one * 7;
            lampWarning = Badge(false);
            var body = game.player.GetComponent<Rigidbody2D>();
            var feet = body.position - (Vector2)root.position - LampAt;
            if (Mathf.Abs(feet.x) < 2.3f && feet.y > -0.7f && feet.y < 1.8f) body.position = (Vector2)root.position + LampAt + new Vector2(0, -1);
        }

        /// <summary>The first jar needs a shelf, or the player is moving it.</summary>
        private static bool ChoosingShelf => Lab.shelf == 0 ? Lab.jars > 0 : MovingShelf;

        /// <summary>One possible place: a faint outline while choosing, and the shelf itself once it stands here.</summary>
        private void Shelf(int i)
        {
            Vector2 at = ShelfSpots[i];
            shelves[i] = Draw("თარო", at, Vector2.zero, 0);
            shelfWalls[i] = Solid(at, new Vector2(1.7f, 0.4f), new Vector2(0, 0.2f));
            bool Here() => Lab.shelf == i + 1;
            WorldInteractable.Create(root, at + new Vector2(0, -0.6f), new Vector2(2f, 1.4f), 2.9f, () => Here() ? "[E] თარო" : "[E] აქ დავდგამ", () =>
            {
                if (Here()) { MovingShelf = false; SaltBench.OpenShelf(); return; }
                Lab.shelf = i + 1; MovingShelf = false;
                GameSaveManager.Instance.Commit();
                // Nobody ends up inside the furniture.
                var body = game.player.GetComponent<Rigidbody2D>();
                if (body.position.y > root.position.y + at.y - 0.7f) body.position = (Vector2)root.position + at + new Vector2(0, -0.9f);
                if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Clink(0.6f);
            }, () => Here() || ChoosingShelf, Glow.Equipment, () => ChoosingShelf && !Here());
        }

        internal static bool CarryingFull => Lab.beakerPlace == SaltLab.Place.Hand && !Lab.beaker.Empty;

#if UNITY_EDITOR
        /// <summary>What a check adds to the clock; it never touches a real save.</summary>
        public static long ClockShift;
        private static long Shift => GameSaveManager.TestDirectory != null ? ClockShift : 0;
#else
        private const long Shift = 0;
#endif
        /// <summary>The phone's clock in UTC seconds.</summary>
        public static long Now => System.DateTimeOffset.UtcNow.ToUnixTimeSeconds() + Shift;
        private const float AwaySeconds = 30;

        /// <summary>Real time: what grows, the new day's requests, and what the lab made while the app was closed.</summary>
        private void Look()
        {
            float passed = Lab.grow.Look(Now); Lab.workshop.Ripen(passed);
            bool away = passed > AwaySeconds;
            if (away) Lab.Away(passed);
            if (Lab.asks.Refresh(Lab, Lab.grow.total, System.DateTimeOffset.FromUnixTimeSeconds(Now).LocalDateTime) || away) GameSaveManager.Instance.Commit();
        }

        private void OnApplicationPause(bool paused) { if (paused) Leave(); else PhoneAlert.Back(Lab.grow); }
        private void OnApplicationQuit() => Leave();
        private static void Leave() { if (GameSaveManager.Instance == null) return; PhoneAlert.Leave(Lab.grow); GameSaveManager.Instance.Commit(); }

        private float nextPace;
        private void Update()
        {
            Look();
            if (Time.unscaledTime >= nextPace) { nextPace = Time.unscaledTime + 1; Lab.pace.Look(Lab, LabGame.Instance.Personal.Level, GameSaveManager.Instance.Data.playSeconds); }
            float dt = Mathf.Min(Time.deltaTime, 0.1f);
            Lab.Step(dt);
            Lab.dayTime = Mathf.Min(Lab.dayTime + dt, SaltLab.DaySeconds);
            Spilling = Lab.SpillingNow;
            if (Lab.FirstCrystalsNow)
            {
                CrystalsAt = Time.unscaledTime;
                if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Sparkle();
            }
            Show();
            Move();
            Newcomer();
            bool busy = !Lab.funnel.Empty || Lab.narrow.mix.water > 0 || Lab.wide.mix.water > 0 || Lab.battery.Lit || Lab.wing.vat.water > 0 || Lab.school.ink.strip.wet || Lab.workshop.Busy;
            if (!busy || Time.unscaledTime < nextSave) return;
            nextSave = Time.unscaledTime + SaveSeconds;
            GameSaveManager.Instance.Commit();
        }

        /// <summary>
        /// The only help outside the benches: how to walk, until the player has walked, and how to use the first bench, until
        /// it has been opened. The glowing bench and its unfolded drawing do the rest.
        /// </summary>
        private void Newcomer()
        {
            if (Lab.portions > 0 || Lab.paper || Lab.Making && (Lab.products.Powder || Lab.products.made > 0)) return;
            // The body, not the transform: after a spawn the transform only catches up at the next physics step, which would count as walking.
            var feet = game.player.GetComponent<Rigidbody2D>().position;
            if (still == 0) from = feet;
            still += Time.unscaledDeltaTime;
            if (!Lab.walked && Vector2.Distance(from, feet) > 1) { Lab.walked = true; if (hand != null) Destroy(hand.gameObject); }
            if (LabUI.AnyOpen || TouchControls.Instance == null) { atBench = 0; if (hand != null) Destroy(hand.gameObject); return; }
            if (!Lab.walked) { if (hand == null && still > 2) hand = GhostHand.Circle(TouchControls.Instance.Pad, "გადაადგილდი"); return; }
            if (Lab.solo && !Lab.Making) return;
            bool near = Vector2.Distance(feet, (Vector2)game.Personal.RoomOrigin + (Lab.Making ? ProductTable.At : FilterBench)) < 2.6f && TouchControls.Instance.Action != null;
            atBench = near ? atBench + Time.unscaledDeltaTime : 0;
            if (atBench < 2.5f || hand != null) return;
            atBench = -4; // again only after a pause
            hand = GhostHand.Drag(TouchControls.Instance.Action, null);
        }

        /// <summary>What is moving: drops under the funnel or along the tube, vapour over wet dishes, and a sound when something finishes.</summary>
        private void Move()
        {
            var lab = Lab;
            bool standing = lab.beakerPlace == SaltLab.Place.Stand, audible = !GameSaveManager.Instance.Data.effectsOff;
            drop.enabled = lab.Dripping;
            if (lab.Dripping)
            {
                fall = Mathf.Repeat(fall + Time.deltaTime / (lab.tube ? 1.6f : lab.paper ? 0.5f : 0.2f), 1);
                drop.color = lab.paper ? (Color)Water : Murky;
                drop.transform.localPosition = FilterBench + (lab.tube ? new Vector2(0.1f + fall * TubePixels / 24f, Top + 0.42f + (SaltLineArt.TubeY(fall) + 2) / 24f)
                    : new Vector2(StemX, Mathf.Lerp(Top + SaltLineArt.StemEnd, Top + (standing ? SaltLineArt.BeakerFloor + SaltLineArt.BeakerDepth * lab.beaker.water / SaltLab.BeakerCapacity : 0), fall * fall)));
            }
            float bob = Juice.Calm ? 0 : 0.05f * Mathf.Sin(Time.time * 4);
            sheet.transform.localPosition = FilterBench + new Vector2(0.95f, Top + (lab.pours == 0 && !lab.paper ? 0.06f + bob : 0));
            fan.enabled = lab.fan;
            if (lab.fan) Swap(fan, FanSprite(Juice.Calm ? 0 : (int)(Time.time * 12) % 3));
            Place(clear, !lab.Dripping && !lab.tube && standing && lab.BeakerClear, FilterBench + new Vector2(0.75f, Top + 0.75f + bob));
            Place(warning, lab.spill.Total > 0.5f, (Vector2)puddle.transform.localPosition + new Vector2(0, 0.5f + bob));
            for (int i = 0; i < 2; i++)
            {
                bool dry = lab.At(i)?.Ready == true;
                Place(ready[i], dry, DishBench + new Vector2(-0.95f + i, Top + 0.95f + bob));
                if (dry && !wasReady[i] && audible) AmbientAudio.Instance?.Clink(1.3f);
                wasReady[i] = dry;
            }
            if (cups != null)
            {
                float light = lab.battery.Brightness;
                bool lit = lab.battery.Lit, worn = System.Array.Exists(lab.battery.cups, c => c.Worn);
                lampGlow.color = new Color(1f, 0.42f, 0.3f, light * (LabAtmosphere.Night ? 0.6f : 0.35f));
                Place(lampWarning, worn, LampAt + new Vector2(-0.45f, Top + 1.5f + bob));
                if (lit && !wasLit && audible) AmbientAudio.Instance?.Sparkle();
                wasLit = lit;
            }
            if (wasDripping && !lab.Dripping && !Spilling && audible) AmbientAudio.Instance?.Clink(1.6f);
            wasDripping = lab.Dripping;

            if (Juice.Calm || Time.time < nextWisp) return;
            nextWisp = Time.time + (lab.fan ? 0.22f : 0.45f);
            for (int i = 0; i < 2; i++)
            {
                var dish = lab.At(i);
                if (dish == null || dish.mix.water <= 0 || !dish.wide && Random.value < 0.5f) continue; // a wide dish steams twice as much
                float half = dish.wide ? 0.4f : 0.25f;
                LabAtmosphere.Instance?.Puff(root, DishBench + new Vector2(-0.95f + i + Random.Range(-half, half), Top + 0.5f), new Color(0.62f, 0.78f, 0.82f), new Vector2(lab.fan ? -0.35f : 0, 0.45f), 1.5f, dishes[i].sortingOrder + 3, WispSprite);
            }
        }

        private static void Place(SpriteRenderer badge, bool on, Vector2 at) { badge.enabled = on; if (on) badge.transform.localPosition = at; }
        private SpriteRenderer Badge(bool good) { var badge = LaboratoryArt.Draw(root, "ნიშანი", Vector2.zero, SaltBench.BadgeSprite(good), 9); badge.enabled = false; return badge; }

        // ------------------------------------------------------------ the same contents, seen from across the room

        private void Show()
        {
            var lab = Lab;
            bool standing = lab.beakerPlace == SaltLab.Place.Stand;
            Swap(stand, SaltLineArt.Stand(lab.paper, Steps(lab.funnel.water / 100, 4), Mathf.Min(3, Mathf.CeilToInt(lab.paperSand / 20)), standing, Steps(lab.beaker.water / SaltLab.BeakerCapacity, 6), lab.funnel.sand > 0.5f, lab.beaker.sand > 0.5f));
            for (int i = 0; i < 2; i++)
            {
                var dish = lab.At(i);
                dishes[i].enabled = dish != null;
                if (dish != null) Swap(dishes[i], SaltLineArt.Dish(dish.wide, Steps(dish.mix.water / dish.Capacity, 9), Steps(dish.mix.Crystals / 40, 6), dish.mix.sand > 0.5f));
            }
            hatch.enabled = lab.sawCrystals || lab.workshop.seen;
            clock.transform.localPosition = new Vector2(2.2f, game.Personal.BackWallY + 3);
            Swap(clock, ClockSprite(Mathf.FloorToInt(lab.Hour * 4)));
            if (lab.lampPinned || lab.Lent)
            {
                if (cups == null) LampCorner();
                loan.enabled = lab.Lent;
                string key = lab.battery.Metals;
                foreach (var cup in lab.battery.cups) key += cup.mix.water > 0.5f ? cup.mix.sand > 0.5f ? '2' : '1' : '0';
                Swap(cups, CupsSprite(key));
                Swap(lamp, LampSprite(Steps(lab.battery.Brightness, 3)));
            }
            bool news = lab.NightNews;
            if (morning.transform.parent.gameObject.activeSelf != news) morning.transform.parent.gameObject.SetActive(news);
            if (news) morning.text = (lab.away ? "უშენოდ " : "ღამით ") + lab.nightSalt + " გ გაშრა";
            plate.enabled = lab.school.warm;
            bool wanted = !lab.tank && lab.portions >= 2 && lab.CanPin(SaltLab.Idea.Tank); // a faint outline where one would save refilling
            tank.enabled = lab.tank || wanted; tank.color = new Color(1, 1, 1, wanted ? 0.4f : 1);
            if (tank.enabled) Swap(tank, SaltLineArt.Tank(Steps(lab.held.water / (SaltLab.TankPortions * SaltLab.Portion.water), 6)));
            for (int i = 0; i < shelves.Length; i++)
            {
                bool here = lab.shelf == i + 1;
                shelves[i].enabled = here || ChoosingShelf;
                shelves[i].color = here ? Color.white : new Color(1, 1, 1, 0.4f);
                Swap(shelves[i], SaltLineArt.Shelf(here ? lab.jars : 0));
                if (shelfWalls[i].activeSelf != here) shelfWalls[i].SetActive(here);
            }
            Swap(jar, SaltLineArt.SaltJar(Steps(1 - Mathf.Exp(-lab.jar / 150), 8)));
            tube.enabled = lab.tube;
            puddle.enabled = lab.spill.Total > 0.5f;
            puddle.color = SaltBench.LiquidColor(lab.spill);
            puddle.transform.localPosition = (lab.tube ? DishBench : FilterBench) + new Vector2(-0.9f, -0.35f);
            carried.enabled = lab.beakerPlace == SaltLab.Place.Hand;
            Swap(carried, SaltLineArt.Carried(Steps(lab.beaker.water / SaltLab.BeakerCapacity, 8), lab.beaker.sand > 0.5f));
            Swap(plan, PlanSprite(lab.planPinned || lab.fanPinned, lab.sawCrystals));
        }

        /// <summary>A level as one of a few steps; anything at all shows at least one.</summary>
        private static int Steps(float k, int steps) => k <= 0.001f ? 0 : Mathf.Clamp(Mathf.CeilToInt(k * steps), 1, steps);
        private static void Swap(SpriteRenderer renderer, Sprite sprite) { if (renderer.sprite != sprite) renderer.sprite = sprite; }

        internal SpriteRenderer Draw(string name, Vector2 foot, Vector2 up, int lift) =>
            LaboratoryArt.Draw(root, name, foot + up, null, -50 - Mathf.RoundToInt(foot.y * 10) + lift);

        internal void Bench(Vector2 at, string name, LabWorktop kind, System.Action open, System.Func<string> prompt = null, float width = 3.8f)
        {
            Draw(name, at, Vector2.zero, 0).sprite = LabFixtures.Bench(kind, compact: true);
            AcademyArt.ContactShadow(root, at, 3.3f, -298);
            Solid(at, new Vector2(width, 1.3f), new Vector2(0, 0.73f));
            WorldInteractable.Create(root, at + new Vector2(0, -0.5f), new Vector2(3.1f, 2f), 3.4f, prompt ?? (() => "[E] " + name), open);
        }

        internal GameObject Solid(Vector2 at, Vector2 size, Vector2 offset)
        {
            var go = new GameObject("საზღვარი", typeof(BoxCollider2D));
            go.transform.SetParent(root, false); go.transform.localPosition = at;
            var box = go.GetComponent<BoxCollider2D>(); box.size = size; box.offset = offset;
            return go;
        }

        private static readonly Color32 Ink = RoomArt.Ink, Glass = new Color32(214, 238, 225, 255), Water = new Color32(120, 190, 214, 255),
            Murky = new Color32(190, 164, 116, 255), Paper = new Color32(248, 240, 220, 255),
            Steel = new Color32(117, 144, 140, 255), Blue = new Color32(38, 74, 112, 255), Pale = new Color32(206, 228, 240, 255), Gold = new Color32(239, 194, 102, 255);

        /// <summary>A paper tag with Nika's red cap: this one is borrowed.</summary>
        private static Sprite LoanSprite => DecorArt.Paint("salt_loan", 17, 14, p =>
        {
            p.Fill(0, 0, 16, 11, Ink); p.Fill(1, 1, 15, 10, Paper); p.Fill(8, 11, 8, 13, Ink);
            p.Fill(5, 5, 10, 8, new Color32(214, 74, 66, 255)); p.Fill(5, 4, 13, 4, new Color32(150, 44, 44, 255));
        }, LabFixtures.PixelsPerUnit);

        private static Sprite WorkRug => DecorArt.Paint("salt_work_rug", 228, 44, p =>
        {
            var edge = new Color32(100, 55, 53, 255);
            var weave = new Color32(151, 90, 73, 255);
            var thread = new Color32(217, 167, 105, 255);
            p.Box(4, 1, 223, 42, weave, edge);
            p.Box(9, 5, 218, 38, new Color32(166, 103, 80, 255), thread);
            for (int x = 0; x < 228; x++)
            {
                if (x % 3 == 1)
                {
                    p.Dot(x, 0, thread);
                    p.Dot(x, 43, thread);
                }
                if (x <= 9 || x >= 218) continue;
                for (int y = 7; y < 37; y++)
                    if ((x + 3 * y) % 13 == 0) p.Dot(x, y, weave);
            }
            for (int x = 16; x < 218; x += 12)
            {
                p.Dot(x, 8, thread);
                p.Dot(x, 35, thread);
                p.Dot(x + 1, 9, thread);
                p.Dot(x + 1, 34, thread);
            }
        }, LabFixtures.PixelsPerUnit);

        private static Sprite PlanSprite(bool pinned, bool ideas) => DecorArt.Paint("salt_plan_" + pinned + ideas, 44, 46, p =>
        {
            p.Fill(6, 0, 8, 12, Ink); p.Fill(35, 0, 37, 12, Ink);
            p.Box(0, 10, 43, 45, new Color32(150, 104, 60, 255), Ink);
            p.Fill(2, 43, 41, 44, RoomArt.Brass);
            p.Fill(3, 13, 40, 42, Blue);
            var grid = new Color32(48, 86, 120, 255);
            for (int x = 4; x <= 40; x += 4) p.Fill(x, 13, x, 42, grid);
            for (int y = 14; y <= 42; y += 4) p.Fill(3, y, 40, y, grid);
            for (int i = 0; i < 7; i++) { p.Dot(8 + i, 38 - i, Pale); p.Dot(21 - i, 38 - i, Pale); } // the funnel
            p.Fill(8, 38, 21, 38, Pale);
            // The tube is drawn in once both benches have been used.
            if (ideas) for (int i = 0; i < 12; i++) p.Fill(15 + i, 31 - i * 2 / 3, 16 + i, 31 - i * 2 / 3, Gold);        // the tube falling
            p.Fill(25, 16, 25, 21, Pale); p.Fill(36, 16, 36, 21, Pale); p.Fill(25, 16, 36, 16, Pale);          // the lower dish
            if (pinned) p.Fill(20, 40, 23, 43, new Color32(224, 133, 102, 255));
        }, LabFixtures.PixelsPerUnit);

        /// <summary>The lab's wall clock, over the painted one: it shows the lab's own time in quarter hours.</summary>
        private static Sprite ClockSprite(int quarter) => DecorArt.Paint("salt_clock_" + quarter, 16, 16, p =>
        {
            p.Disc(7.5f, 7.5f, 7.6f, Ink); p.Disc(7.5f, 7.5f, 6.5f, new Color32(150, 104, 60, 255)); p.Disc(7.5f, 7.5f, 5.4f, Paper);
            void Hand(float turn, float length) { for (float r = 0; r <= length; r += 0.5f) p.Dot(Mathf.RoundToInt(7.5f + r * Mathf.Sin(turn * Mathf.PI * 2)), Mathf.RoundToInt(7.5f + r * Mathf.Cos(turn * Mathf.PI * 2)), Ink); }
            Hand(quarter / 48f, 2.6f); Hand(quarter % 4 / 4f, 4.4f);
        }, 16, new Vector2(0.5f, 0.5f));
        /// <param name="key">Two letters a cup for its strips, then a digit a cup for its water.</param>
        private static Sprite CupsSprite(string key) => DecorArt.Paint("salt_cups_" + key, 40, 24, p =>
        {
            for (int i = 0; i < 3; i++)
            {
                int x = i * 14;
                p.Fill(x, 0, x + 11, 13, Ink); p.Fill(x + 1, 1, x + 10, 13, Glass);
                if (key[6 + i] != '0') p.Fill(x + 1, 1, x + 10, 9, key[6 + i] == '2' ? Murky : Water);
                for (int side = 0; side < 2; side++)
                {
                    var metal = SaltBattery.Read(key, i * 2 + side);
                    if (metal != Metal.None) p.Fill(x + 2 + side * 6, 3, x + 3 + side * 6, 18, LampBench.Shade(metal));
                }
                if (i < 2) p.Fill(x + 9, 19, x + 17, 19, Ink);
            }
        }, LabFixtures.PixelsPerUnit);
        private static Sprite LampSprite(int light) => DecorArt.Paint("salt_lamp_" + light, 18, 34, p =>
        {
            p.Fill(3, 0, 14, 2, Ink); p.Fill(8, 2, 9, 16, Steel); p.Fill(5, 16, 12, 19, Ink);
            p.Disc(8.5f, 25, 7.6f, Ink); p.Disc(8.5f, 25, 6.5f, Color32.Lerp(new Color32(128, 66, 62, 255), new Color32(255, 132, 96, 255), light / 3f));
            if (light > 0) p.Disc(8.5f, 25, 1.5f + light, new Color32(255, 236, 214, 255));
            else p.Fill(5, 27, 6, 29, new Color32(190, 130, 120, 255));
        }, LabFixtures.PixelsPerUnit);
        private static Sprite PlateSprite => DecorArt.Paint("salt_plate", 52, 4, p => { p.Box(0, 0, 51, 3, new Color32(224, 133, 102, 255), Ink); p.Fill(2, 2, 49, 2, Gold); }, LabFixtures.PixelsPerUnit);
        private static Sprite BlanketSprite => DecorArt.Paint("salt_blanket", 22, 10, p =>
        {
            p.Box(0, 0, 21, 9, new Color32(224, 133, 102, 255), Ink);
            p.Fill(1, 2, 20, 2, Gold); p.Fill(1, 6, 20, 6, Gold);
        }, LabFixtures.PixelsPerUnit);
        private static Sprite HatchSprite => DecorArt.Paint("salt_hatch", 44, 26, p =>
        {
            p.Box(0, 0, 43, 25, new Color32(112, 72, 53, 255), Ink); p.Fill(3, 3, 40, 22, Ink);
            for (int i = 0; i < 4; i++) { var step = new Color32((byte)(150 - i * 28), (byte)(104 - i * 20), (byte)(70 - i * 12), 255); p.Fill(6 + i * 2, 4 + i * 5, 37 - i * 2, 6 + i * 5, step); }
            p.Fill(4, 23, 39, 23, Gold); p.Fill(1, 6, 2, 9, Gold); p.Fill(1, 17, 2, 20, Gold);
        }, LabFixtures.PixelsPerUnit);
        private static Sprite SheetSprite => DecorArt.Paint("salt_sheet", 18, 12, p =>
        {
            p.Box(0, 0, 17, 11, Blue, Ink); p.Fill(1, 10, 16, 10, Pale); p.Fill(14, 1, 16, 2, Pale); // a curled corner
            for (int i = 0; i < 4; i++) { p.Dot(4 + i, 8 - i, Pale); p.Dot(11 - i, 8 - i, Pale); }
            p.Fill(5, 2, 10, 2, Pale); p.Dot(5, 3, Pale); p.Dot(10, 3, Pale);
        }, LabFixtures.PixelsPerUnit);
        private static Sprite FanSprite(int turn) => DecorArt.Paint("salt_fan_" + turn, 17, 30, p =>
        {
            p.Fill(7, 0, 9, 14, Ink); p.Fill(3, 0, 13, 1, Ink); p.Disc(8, 21, 8.3f, Ink); p.Disc(8, 21, 7.2f, Gold); p.Disc(8, 21, 6, new Color32(48, 78, 80, 255));
            for (int b = 0; b < 3; b++)
                for (int r = 1; r < 6; r++)
                {
                    float a = (b + turn / 3f) * Mathf.PI * 2 / 3;
                    int x = Mathf.RoundToInt(8 + r * Mathf.Cos(a)), y = Mathf.RoundToInt(21 + r * Mathf.Sin(a));
                    p.Fill(x, y, x + 1, y + 1, Pale);
                }
        }, LabFixtures.PixelsPerUnit);
        private static Sprite DropSprite => DecorArt.Paint("salt_drop", 3, 4, p => { p.Fill(0, 0, 2, 2, Color.white); p.Dot(1, 3, Color.white); }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));
        private static Sprite WispSprite => DecorArt.Paint("salt_wisp", 4, 6, p => { p.Fill(1, 0, 1, 1, Color.white); p.Fill(2, 2, 2, 3, Color.white); p.Fill(1, 4, 1, 5, Color.white); }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));
    }
}
