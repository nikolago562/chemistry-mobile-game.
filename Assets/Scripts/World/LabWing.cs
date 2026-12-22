using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Craft = ChemistryGame.SaltWing.Craft;

namespace ChemistryGame
{
    /// <summary>The packer beside the crystal bench and the bought rooms' workshops: what stands there, and its window. The rules are in SaltWing.</summary>
    public sealed class LabWing : MonoBehaviour
    {
        public static readonly Vector2[] Benches = { new Vector2(13, 2.5f), new Vector2(19, 2.5f) };
        public static readonly Vector2 PackerAt = new Vector2(5.4f, 2.5f);
        private const float Top = 1.12f;
        private static readonly Color[] Mats = { LabUI.Soft, LabUI.Gold, new Color32(150, 190, 220, 255), LabUI.Coral };
        private SaltLabRoom room;
        private LabGame game;
        private Transform root;
        private readonly SpriteRenderer[] stations = new SpriteRenderer[SaltWing.MaxRooms], mats = new SpriteRenderer[SaltWing.MaxRooms], signs = new SpriteRenderer[SaltWing.MaxRooms], glows = new SpriteRenderer[SaltWing.MaxRooms];
        private SpriteRenderer trophy;
        // The packer. What it did is told by SaltWing's events; nothing here changes the salt.
        private SpriteRenderer packerPlace, packer, belt, servicer, full;
        private TMP_Text packerSign;
        private int onBelt, shownJars;
        private static float swingUntil;
        private float serviceUntil, nextSand;
        /// <summary>Heaps of salt on their way to the packer, for checks.</summary>
        public int OnBelt => onBelt;
        private const float BeltFrom = -4.85f, BeltFlat = 2.65f, BeltLength = 3.7f, BeltSeconds = 1.6f; // from the packer's middle to over the left dish
        private int built;
        // The open window: its picture and words follow the workshop, its buttons are redrawn when what is possible changes.
        private static LabWindow window;
        private static Action refresh;
        private float next;

        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        private static SaltWing Wing => Lab.wing;

        public void Initialize(SaltLabRoom owner, LabGame lab, Transform parent)
        {
            room = owner; game = lab; root = parent; window = null; refresh = null; swingUntil = 0;
            packerPlace = room.Draw("საამქროს ადგილი", PackerAt, Vector2.zero, 0); packerPlace.sprite = LabFixtures.Bench(LabWorktop.Models, compact: true); packerPlace.color = new Color(1, 1, 1, 0.35f);
            WorldInteractable.Create(root, PackerAt + new Vector2(0, -0.5f), new Vector2(3, 2), 2.6f, () => "[E] აქ საამქრო დაიდგმება", LabHome.Open, () => LabHome.Offered && !Wing.packer, Glow.Optional);
            Show();
        }

        private void Update()
        {
            if (packer != null) Run();
            if (Time.unscaledTime < next) return;
            next = Time.unscaledTime + 0.15f;
            Show();
            if (window != null) refresh?.Invoke();
        }

        /// <summary>The bought packer arrives in its place; nobody ends up inside it.</summary>
        private void Packer()
        {
            room.Bench(PackerAt, "საამქრო", LabWorktop.Models, Works, () => Wing.boxed >= SaltWing.BoxJars, () => "[E] " + Name(Craft.Works), 3);
            belt = room.Draw("მარილის ღარი", PackerAt, new Vector2(BeltFrom, Top - 0.2f), 2); belt.sprite = BeltSprite;
            packer = room.Draw("საამქრო", PackerAt, new Vector2(0, Top), 1);
            servicer = room.Draw("ფილტრის ხელი", SaltLabRoom.FilterBench, new Vector2(-1.2f, Top), 1);
            full = LaboratoryArt.Draw(root, "ყუთი სავსეა", PackerAt + new Vector2(0.6f, Top + 1.5f), SaltBench.BadgeSprite(true), 9);
            packerSign = PersonalLab.DoorSign(root, "საამქროს აბრა", PackerAt + new Vector2(0, 0.42f), packer.sortingOrder + 1, 2.7f);
            LabAtmosphere.Instance?.AddGlow(root, PackerAt + new Vector2(0, 1.2f), new Color(1f, 0.76f, 0.44f), 6, true);
            shownJars = Wing.boxed;
            var body = game.player.GetComponent<Rigidbody2D>();
            var feet = body.position - (Vector2)root.position - PackerAt;
            if (Mathf.Abs(feet.x) < 1.9f && feet.y > -0.7f) body.position = (Vector2)root.position + PackerAt + new Vector2(0, -1);
        }

        private void Run()
        {
            for (int spot = 0; spot < 2; spot++) if ((Wing.CollectedNow & 1 << spot) != 0) StartCoroutine(Carry(spot));
            if (Wing.PackedNow > 0) swingUntil = Mathf.Max(swingUntil, Time.time + (onBelt > 0 ? BeltSeconds : 0) + 1.5f);
            if (Wing.ServicedNow) serviceUntil = Time.time + 1.6f;
            // A jar appears in the box once its salt has arrived; one that was sold leaves at once.
            shownJars = onBelt > 0 ? Mathf.Min(shownJars, Wing.boxed) : Wing.boxed;
            packer.sprite = WorksSprite(shownJars, Swing);
            full.enabled = shownJars >= SaltWing.BoxJars;
            bool servicing = Time.time < serviceUntil;
            servicer.sprite = ServicerSprite(servicing && !Juice.Calm ? (int)(Time.time * 5) % 3 : 0);
            if (servicing && Time.time > nextSand)
            {
                nextSand = Time.time + 0.12f;
                LabAtmosphere.Instance?.Puff(root, SaltLabRoom.FilterBench + new Vector2(-0.7f + UnityEngine.Random.Range(-0.15f, 0.15f), Top + 0.9f), new Color(0.84f, 0.7f, 0.44f), new Vector2(-0.3f, -0.7f), 0.7f, servicer.sortingOrder + 3);
            }
            string sign = onBelt > 0 || Time.time < swingUntil ? "აწყობს" : Wing.State(Lab) switch
            {
                SaltWing.Packing.Stopped => "გაჩერებულია", SaltWing.Packing.BoxFull => "ყუთი სავსეა", SaltWing.Packing.NoLine => "ხაზს ნაწილი აკლია", _ => "მარილს ელოდება",
            };
            if (packerSign.text != sign) packerSign.text = sign;
        }
        private static int Swing => Time.time < swingUntil && !Juice.Calm ? (int)(Time.time * 4) % 4 : 0;

        private static Vector2 BeltPoint(float x) => new Vector2(BeltFrom + x, Top - 0.02f + Mathf.Max(0, x - BeltFlat) * 0.6f);
        /// <summary>One dish's dry salt slides along the bench and up into the hopper.</summary>
        private System.Collections.IEnumerator Carry(int spot)
        {
            onBelt++;
            var heap = room.Draw("მშრალი მარილი", PackerAt, BeltPoint(spot + 0.3f), 3); heap.sprite = HeapSprite;
            for (float t = 0; t < 1; t += Time.deltaTime / BeltSeconds)
            {
                heap.transform.localPosition = PackerAt + BeltPoint(Mathf.Lerp(spot + 0.3f, BeltLength, t));
                yield return null;
            }
            Destroy(heap.gameObject);
            onBelt--;
            if (Audible) AmbientAudio.Instance?.Clink(1.2f);
        }

        private void Show()
        {
            packerPlace.enabled = LabHome.Offered && !Wing.packer;
            if (Wing.packer && packer == null) Packer();
            for (; built < Mathf.Min(game.Personal.Level, SaltWing.MaxRooms); built++) Station(built);
            for (int i = 0; i < built; i++)
            {
                var craft = Wing.crafts[i];
                stations[i].sprite = Picture(craft);
                mats[i].color = Mats[(int)craft];
                bool glowing = craft == Craft.Lantern && Wing.lanterns > 0;
                glows[i].enabled = glowing;
                signs[i].enabled = Finished(craft);
                if (craft != Craft.Crystal) continue;
                trophy.transform.localPosition = Benches[i] + new Vector2(1.2f, Top);
            }
            if (trophy == null) return;
            trophy.enabled = Wing.kept > 0 && Wing.Has(Craft.Crystal);
            if (trophy.enabled) trophy.sprite = CrystalSprite(Size(Wing.kept), Clear(Wing.keptClarity));
        }

        private void Station(int i)
        {
            Vector2 at = Benches[i];
            mats[i] = LaboratoryArt.Draw(root, "ხალიჩა", at + new Vector2(0, -1.1f), MatSprite, -299);
            room.Bench(at, "სახელოსნო", LabWorktop.Models, () => Open(i), () => Wing.crafts[i] == Craft.None || Finished(Wing.crafts[i]) || Wing.crafts[i] == Craft.Crystal && SaltLabRoom.CarryingFull && Wing.CanGrow(Lab),
                () => "[E] " + (Wing.crafts[i] == Craft.None ? "რას მოვაწყობთ აქ?" : Name(Wing.crafts[i])));
            stations[i] = room.Draw("სახელოსნო", at, new Vector2(-0.3f, Top), 1);
            signs[i] = LaboratoryArt.Draw(root, "სახელოსნო მზადაა", at + new Vector2(-0.3f, Top + 2.1f), SaltBench.BadgeSprite(true), 9);
            glows[i] = LaboratoryArt.Draw(root, "ფარნების შუქი", at + new Vector2(-0.3f, Top + 0.9f), DecorArt.Soft(), 10);
            glows[i].transform.localScale = Vector3.one * 6; glows[i].color = new Color(1f, 0.7f, 0.4f, 0.35f);
            LabAtmosphere.Instance?.AddGlow(root, at + new Vector2(0, 1.2f), new Color(1f, 0.76f, 0.44f), 6, true);
            if (trophy == null) trophy = room.Draw("გამოფენილი კრისტალი", at, new Vector2(1.2f, Top), 2);
        }

        private static bool Finished(Craft craft) => craft == Craft.Crystal ? Wing.vat.water <= 0 && Wing.CanCut : craft == Craft.Lantern && Wing.CanDeliver(Lab);

        // ------------------------------------------------------------ windows

        public static string Name(Craft craft) => craft switch { Craft.Works => "საამქრო", Craft.Crystal => "დიდი კრისტალი", Craft.Lantern => "ფარნების სახელოსნო", _ => "ცარიელი ადგილი" };
        internal static string Promise(Craft craft) => craft switch
        {
            Craft.Works => "კრისტალების მაგიდასთან დადგება: მშრალ მარილს აიღებს, ქილებს ყუთში ჩააწყობს და ფილტრსაც მოუვლის.",
            Craft.Crystal => "გაფილტრული მარილწყლიდან ერთი დიდი კრისტალი იზრდება. ნელა უკეთესი გამოდის.",
            _ => "ყოველდღე ახალი შეკვეთა: ფარანი შენივე ნათურის სქემით.",
        };

        public static void Open(int i)
        {
            switch (Wing.crafts[i])
            {
                case Craft.Crystal: Vat(i); break;
                case Craft.Lantern: Lanterns(i); break;
                default: Choose(i); break;
            }
        }

        /// <summary>One workshop a room, in whichever room the player wants it.</summary>
        public static void Choose(int i)
        {
            window = LabUI.Window("რას მოვაწყობთ აქ?", 860, 620); refresh = null;
            window.Card.GetComponent<Image>().color = UiTokens.Enamel;
            var card = window;
            var row = LabUI.Row(window.Body, "სახელოსნოები", 20);
            row.childForceExpandHeight = row.childForceExpandWidth = true;
            LabUI.FlexibleHeight(row.gameObject);
            foreach (var craft in new[] { Craft.Crystal, Craft.Lantern })
            {
                var pick = craft;
                var column = LabUI.Column(row.transform, craft.ToString(), 10);
                LabUI.Size(column.gameObject, 0, 0, 1); LabUI.FlexibleHeight(column.gameObject);
                var plate = LabUI.Panel(column.transform, "სურათი", UiTokens.LightSage); LabUI.FlexibleHeight(plate.gameObject);
                var art = LabUI.Object(plate.transform, "სახელოსნო", typeof(Image)).GetComponent<Image>();
                art.sprite = Sample(craft); art.preserveAspect = true; art.raycastTarget = false; LabUI.Fill(art.rectTransform, 24);
                Words(column.transform, "<b>" + Name(craft) + "</b>\n" + Promise(craft), 128);
                bool can = Wing.CanChoose(i, craft);
                var button = LabUI.Button(column.transform, can ? "ავირჩევ" : Wing.crafts[i] == craft ? "ახლა ეს დგას" : Wing.Has(craft) ? "უკვე გაქვს" : "ჯერ დაცალე", () =>
                {
                    if (!Wing.Choose(i, pick)) return;
                    GameSaveManager.Instance.Commit(); if (Audible) AmbientAudio.Instance?.Sparkle();
                    card.Close();
                }, UiTokens.Primary);
                button.interactable = can;
                button.GetComponent<Image>().color = can ? UiTokens.Brass : UiTokens.LightSage;
                BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label);
            }
        }

        public static void Works() => View(-1, Craft.Works, () =>
            Wing.boxed >= SaltWing.BoxJars ? "ყუთი სავსეა. საწყობი თითო ქილაში " + SaltWing.BoxPrice + " ქიმქოინს იხდის და ყუთს ყოველ დილით თვითონ წაიღებს."
            : Wing.stopped ? "ხელი გაჩერებულია."
            : !SaltWing.LineReady(Lab) ? "ხელი მშრალ მარილს აგროვებს. თვითონ რომ შეავსოს, გაფილტვრის მაგიდას სჭირდება: " + Missing() + "."
            : "ხაზი თვითონ მუშაობს. ყუთში " + Wing.boxed + " ქილაა " + SaltWing.BoxJars + "-დან. დილით საწყობი წაიღებს.",
            () => new List<(string, Color, Action)>
            {
                Wing.boxed > 0 ? ("გავყიდი ყუთს: +" + Wing.boxed * SaltWing.BoxPrice, UiTokens.Brass, () => Pay(Wing.Ship())) : default,
                Wing.boxed > 0 && Lab.shelf > 0 && Lab.jars < SaltLab.ShelfJars ? ("თაროზე გადავიტან", UiTokens.Paper, () => Wing.Stock(Lab)) : default,
                (Wing.stopped ? "ჩართვა" : "გაჩერება", UiTokens.Paper, () => Wing.stopped = !Wing.stopped),
            });

        private static string Missing()
        {
            var parts = new List<string>();
            if (!Lab.tank) parts.Add("ავზი"); if (!Lab.tube) parts.Add("მილი"); if (!Lab.paper) parts.Add("ფილტრი");
            if (Lab.At(0) == null) parts.Add("ჯამი მილის ქვეშ");
            return string.Join(", ", parts);
        }

        private static void Vat(int i) => View(i, Craft.Crystal, () =>
        {
            var vat = Wing.vat; float grams = vat.Crystals;
            string grown = grams < 0.5f ? "" : Mathf.RoundToInt(grams) + " გ, გამჭვირვალობა " + Mathf.RoundToInt(Wing.Clarity * 100) + "%. ";
            if (SaltLabRoom.CarryingFull && !Wing.CanGrow(Lab)) return grown + (!Lab.BeakerClear ? "ამ წყალში ქვიშაა. ჯერ გაფილტრე." : vat.salt + Lab.beaker.salt > SaltWing.MaxCrystal ? "კრისტალი უფრო დიდი აღარ დაეტევა." : "ჯერ წყალი უნდა აორთქლდეს.");
            if (vat.Empty) return "გაფილტრული მარილწყალი მოიტანე. ხუფის ქვეშ წყალი ნელა ორთქლდება და ერთი სუფთა კრისტალი იზრდება. უხუფოდ ჩქარია, მაგრამ ბევრი წვრილი გამოდის.";
            if (vat.water <= 0) return grown + "წყალი აღარ დარჩა. ახალ მარილწყალს თუ დაამატებ, კრისტალი გაიზრდება, ოღონდ ჯერ ცოტა გაიხსნება.";
            return grown + (Wing.open ? "ხუფი ახდილია: ჩქარა ორთქლდება." : "ხუფი ახურავს: ნელა იზრდება, ღამითაც.");
        }, () => new List<(string, Color, Action)>
        {
            SaltLabRoom.CarryingFull && Wing.CanGrow(Lab) ? ("ჩავასხამ", UiTokens.Brass, () => { if (Wing.Grow(Lab) && Audible) AmbientAudio.Instance?.Splash(); }) : default,
            Wing.vat.water > 0 || Wing.vat.Empty ? (Wing.open ? "ხუფს დავახურავ" : "ხუფს ავხდი", UiTokens.Paper, () => Wing.open = !Wing.open) : default,
            Wing.CanCut ? ("გავყიდი: +" + SaltWing.Worth(Wing.vat.Crystals, Wing.Clarity), UiTokens.Brass, () => Pay(Wing.Cut(Lab, false))) : default,
            Wing.CanCut ? ("გამოვფენ", UiTokens.Paper, () => { Wing.Cut(Lab, true); if (Audible) AmbientAudio.Instance?.Sparkle(); }) : default,
        });

        private static void Lanterns(int i) => View(i, Craft.Lantern, () =>
        {
            if (Wing.lanternDay == Lab.day) return "დღევანდელი ფარანი გაიყიდა. შეკვეთა ხვალ: " + Order(Lab.day + 1);
            return "დღეს გვთხოვენ: " + Order(Lab.day) + " " + (Wing.Fits(Lab) ? "შენი აანთებული სქემა ზუსტად გამოდგება!"
                : !Lab.lampPinned ? "სქემა ნათურის მაგიდასთან იწყობა. ის ნახაზების დაფაზე იყიდება." : Lab.battery.Lit ? "ახლანდელი სქემა ანთია, მაგრამ ამ შეკვეთას არ ერგება." : "ააწყვე და აანთე სქემა ნათურის მაგიდასთან.");
        }, () => new List<(string, Color, Action)>
        {
            Wing.CanDeliver(Lab) ? ("ფარანში ჩავდგამ: +" + SaltWing.LanternPay, UiTokens.Brass, () => Pay(Wing.Deliver(Lab))) : default,
        });

        private static string Order(int day) => SaltWing.Order(day) switch
        {
            SaltWing.Brief.Bright => "ძალიან კაშკაშა ფარანი, სულ ცოტა 3 ვოლტი.",
            SaltWing.Brief.Lasting => "დიდხანს რომ გაძლოს, მაგნიუმის გარეშე.",
            SaltWing.Brief.Small => "პატარა ფარანი, არაუმეტეს ორი ჭიქისა.",
            _ => "სპილენძი გამოგველია. უსპილენძოდ ააწყვე.",
        };

        private static void Pay(int coins)
        {
            GameSaveManager.Instance.Data.chemCoins += coins;
            if (coins > 0) AudioManager.Instance?.Coin();
        }

        private static bool Audible => !GameSaveManager.Instance.Data.effectsOff;

        private static void Words(Transform parent, string text, float height)
        {
            var note = LabUI.Text(parent, text, UiTokens.Body, UiTokens.Ink);
            note.name = "სიტყვები"; note.alignment = TextAlignmentOptions.Center; LabUI.Size(note.gameObject, height);
            note.enableAutoSizing = true; note.fontSizeMin = UiTokens.Minimum; note.fontSizeMax = UiTokens.Body;
        }

        private static void View(int i, Craft craft, Func<string> words, Func<List<(string label, Color color, Action act)>> choices)
        {
            window = LabUI.Window(Name(craft), 940, 600);
            window.Card.GetComponent<Image>().color = UiTokens.Enamel;
            var card = window;
            var plate = LabUI.Panel(window.Body, "სურათი", UiTokens.LightSage); LabUI.FlexibleHeight(plate.gameObject);
            var art = LabUI.Object(plate.transform, "სახელოსნო", typeof(Image)).GetComponent<Image>();
            art.preserveAspect = true; art.raycastTarget = false; LabUI.Fill(art.rectTransform, 16);
            Words(window.Body, words(), 104);
            var note = window.Body.Find("სიტყვები").GetComponent<TMP_Text>();
            var row = LabUI.Row(window.Body, "არჩევანი", 14);
            row.childForceExpandWidth = true; LabUI.Size(row.gameObject, UiTokens.Primary);
            string drawn = null;
            void Draw()
            {
                art.sprite = Picture(craft);
                string text = words(); if (note.text != text) note.text = text;
                var list = choices().FindAll(c => c.label != null);
                if (i >= 0) list.Add(("შეცვლა", UiTokens.LightSage, () => { card.Close(); Choose(i); }));
                string key = string.Join("|", list.ConvertAll(c => c.label));
                if (key == drawn) return;
                drawn = key;
                for (int n = row.transform.childCount - 1; n >= 0; n--) { var old = row.transform.GetChild(n).gameObject; old.SetActive(false); Destroy(old); }
                foreach (var choice in list)
                {
                    var act = choice.act;
                    var button = LabUI.Button(row.transform, choice.label, () => { act(); GameSaveManager.Instance.Commit(); LabGame.Instance.HUD.Refresh(); if (window == card) refresh?.Invoke(); }, UiTokens.Primary);
                    button.GetComponent<Image>().color = choice.color;
                    BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label);
                }
            }
            refresh = Draw; Draw();
        }

        // ------------------------------------------------------------ pictures, the same in the room and in the window

        private static int Size(float grams) => grams < 0.5f ? 0 : Mathf.Clamp(Mathf.CeilToInt(grams / 20), 1, 6);
        private static int Clear(float clarity) => Mathf.RoundToInt(clarity * 2);

        private static Sprite Picture(Craft craft) => craft switch
        {
            Craft.Works => WorksSprite(Wing.boxed, Swing),
            Craft.Crystal => VatSprite(Mathf.CeilToInt(Wing.vat.water / SaltWing.VatCapacity * 6), Size(Wing.vat.Crystals), Clear(Wing.Clarity), Wing.open),
            Craft.Lantern => LanternSprite(Mathf.Min(Wing.lanterns, 5)),
            _ => EmptySprite,
        };
        internal static Sprite Sample(Craft craft) => craft == Craft.Works ? WorksSprite(7, 0) : craft == Craft.Crystal ? VatSprite(4, 5, 2, false) : LanternSprite(4);

        private static readonly Color32 Ink = new Color32(41, 58, 66, 255), Glass = new Color32(214, 238, 225, 255), Water = new Color32(120, 190, 214, 255), Pale = new Color32(206, 228, 240, 255),
            Salt = new Color32(252, 254, 255, 255), Steel = new Color32(117, 144, 140, 255), Gold = new Color32(239, 194, 102, 255), Wood = new Color32(176, 124, 74, 255), Coral = new Color32(224, 133, 102, 255);

        private static Sprite MatSprite => DecorArt.Paint("wing_mat", 104, 34, p => { p.Box(0, 0, 103, 33, new Color32(236, 236, 236, 255), new Color32(150, 150, 150, 255)); p.Fill(4, 4, 99, 4, Color.white); p.Fill(4, 29, 99, 29, Color.white); }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));
        private static Sprite EmptySprite => DecorArt.Paint("wing_empty", 34, 18, p => { p.Box(0, 0, 33, 17, new Color32(38, 74, 112, 255), Ink); p.Fill(1, 16, 32, 16, Pale); p.Fill(14, 4, 19, 13, Pale); p.Fill(10, 7, 23, 10, Pale); }, LabFixtures.PixelsPerUnit);

        /// <summary>A jointed arm between a hopper of salt and a crate that fills with jars.</summary>
        private static Sprite WorksSprite(int jars, int swing) => DecorArt.Paint($"wing_works_{jars}_{swing}", 64, 42, p =>
        {
            p.Box(0, 0, 15, 15, Steel, Ink); p.Fill(2, 12, 13, 16, Salt); p.Fill(5, 16, 10, 17, Salt); p.Fill(2, 3, 4, 5, Gold);
            p.Box(19, 0, 29, 6, Coral, Ink); p.Fill(23, 6, 25, 32, Ink); p.Fill(24, 6, 24, 32, Gold); p.Disc(24, 32, 3.2f, Ink); p.Disc(24, 32, 2, Gold);
            int reach = swing == 0 ? -14 : swing == 2 ? 16 : 2;
            for (int x = 0; x <= Mathf.Abs(reach); x++) { int at = 24 + (reach < 0 ? -x : x); p.Fill(at, 33, at, 36, Ink); p.Fill(at, 34, at, 35, Gold); }
            p.Fill(23 + reach, 26, 25 + reach, 34, Ink); p.Fill(21 + reach, 24, 22 + reach, 26, Ink); p.Fill(26 + reach, 24, 27 + reach, 26, Ink);
            if (swing != 3) p.Fill(22 + reach, 21, 26 + reach, 25, Salt);
            p.Box(33, 0, 63, 19, Wood, Ink);
            for (int i = 0; i < jars; i++)
            {
                int x = 35 + i % 6 * 5 - (i % 6 > 4 ? 1 : 0), y = i < 6 ? 2 : 10;
                p.Fill(x, y, x + 3, y + 6, Ink); p.Fill(x + 1, y + 1, x + 2, y + 4, Salt); p.Fill(x + 1, y + 5, x + 2, y + 5, Gold);
            }
        }, LabFixtures.PixelsPerUnit);

        /// <summary>The steel channel from under the dishes, along the bench top and up to the hopper's rim.</summary>
        private static Sprite BeltSprite => DecorArt.Paint("wing_belt", 89, 20, p =>
        {
            for (int x = 0; x < 89; x++)
            {
                int y = Mathf.RoundToInt(Mathf.Max(0, x / 24f - BeltFlat) * 0.6f * 24);
                p.Fill(x, y, x, y + 4, Ink); p.Fill(x, y + 1, x, y + 3, Steel); p.Dot(x, y + 3, x % 6 == 0 ? Gold : Pale);
            }
        }, LabFixtures.PixelsPerUnit, Vector2.zero);
        private static Sprite HeapSprite => DecorArt.Paint("wing_heap", 10, 7, p => { p.Fill(0, 0, 9, 3, Ink); p.Fill(2, 3, 7, 6, Ink); p.Fill(1, 1, 8, 3, Salt); p.Fill(3, 3, 6, 5, Salt); }, LabFixtures.PixelsPerUnit);
        /// <summary>A small arm at the filter: it lifts the paper, shakes the sand out and refills the tank.</summary>
        private static Sprite ServicerSprite(int swing) => DecorArt.Paint("wing_servicer_" + swing, 24, 30, p =>
        {
            p.Box(2, 0, 11, 5, Coral, Ink); p.Fill(5, 5, 8, 22, Ink); p.Fill(6, 5, 7, 22, Gold); p.Disc(6.5f, 23, 3.2f, Ink); p.Disc(6.5f, 23, 2, Gold);
            int hand = 14 + swing * 3;
            p.Fill(7, 23, hand, 26, Ink); p.Fill(8, 24, hand - 1, 25, Gold); p.Fill(hand - 1, 19, hand + 1, 24, Ink);
        }, LabFixtures.PixelsPerUnit);

        private static Sprite VatSprite(int level, int size, int clear, bool open) => DecorArt.Paint($"wing_vat_{level}_{size}_{clear}_{open}", 44, 42, p =>
        {
            p.Box(3, 0, 40, 34, new Color32(176, 208, 208, 255), Ink);
            if (level > 0) { p.Fill(4, 1, 39, 2 + level * 4, Water); p.Fill(4, 2 + level * 4, 39, 2 + level * 4, Pale); }
            Crystal(p, 21, 1, size, clear);
            if (!open) { p.Fill(1, 34, 42, 36, Ink); p.Fill(2, 35, 41, 35, Gold); p.Fill(19, 37, 24, 39, Ink); p.Fill(20, 37, 23, 38, Gold); }
            else { p.Fill(41, 2, 43, 34, Ink); p.Fill(42, 3, 42, 33, Gold); } // the lid leans on the side
        }, LabFixtures.PixelsPerUnit);
        private static Sprite CrystalSprite(int size, int clear) => DecorArt.Paint($"wing_crystal_{size}_{clear}", 34, 32, p =>
        {
            p.Fill(4, 0, 29, 3, Ink); p.Fill(5, 1, 28, 2, Wood);
            Crystal(p, 16, 4, size, clear);
        }, LabFixtures.PixelsPerUnit);

        /// <summary>Table salt grows as cubes: one large one when it had time, a heap of small ones when it did not.</summary>
        private static void Crystal(Px p, int x, int y, int size, int clear)
        {
            if (size == 0) return;
            void Cube(int left, int low, int side, bool pure)
            {
                p.Fill(left, low, left + side, low + side, Ink);
                p.Fill(left + 1, low + 1, left + side - 1, low + side - 1, pure ? new Color32(226, 246, 255, 255) : Salt);
                if (side < 6) return;
                p.Fill(left + 1, low + side - 2, left + side - 1, low + side - 1, Color.white);
                p.Fill(left + side - 2, low + 1, left + side - 1, low + side - 3, new Color32(160, 204, 226, 255));
                p.Fill(left + 2, low + 3, left + 2, low + side / 2, Color.white);
            }
            int side = clear == 0 ? 0 : (clear == 2 ? 6 : 4) + size * (clear == 2 ? 3 : 2);
            int heap = clear == 2 ? 2 : clear == 1 ? 3 + size : 4 + size * 3;
            int width = Mathf.Min(28, side / 2 + 8 + size * 2);
            for (int i = 0; i < heap; i++) Cube(x - width / 2 + i * 7 % Mathf.Max(1, width - 3), y + (clear == 0 ? i / 5 * 3 : 0), 4, false);
            if (side > 0) Cube(x - side / 2, y, side, clear == 2);
        }

        private static Sprite LanternSprite(int lit) => DecorArt.Paint("wing_lanterns_" + lit, 64, 42, p =>
        {
            p.Fill(1, 0, 3, 40, Ink); p.Fill(60, 0, 62, 40, Ink); p.Fill(2, 0, 2, 39, Wood); p.Fill(61, 0, 61, 39, Wood);
            for (int x = 3; x <= 60; x++) { int y = 38 - Mathf.RoundToInt(5 * Mathf.Sin((x - 3) / 57f * Mathf.PI)); p.Fill(x, y, x, y + 1, Ink); }
            for (int i = 0; i < 5; i++)
            {
                int x = 6 + i * 11, y = 21 - (i == 2 ? 3 : i % 2 == 1 ? 2 : 0);
                bool on = i < lit;
                p.Fill(x + 3, y + 12, x + 4, y + 15, Ink); p.Fill(x + 1, y + 11, x + 6, y + 12, Ink);
                p.Fill(x, y, x + 7, y + 11, Ink); p.Fill(x + 1, y + 1, x + 6, y + 10, on ? new Color32(255, 150, 104, 255) : new Color32(120, 132, 130, 255));
                if (on) p.Fill(x + 3, y + 3, x + 4, y + 8, new Color32(255, 240, 200, 255));
            }
            p.Box(16, 0, 47, 7, Steel, Ink); for (int i = 0; i < 3; i++) p.Fill(20 + i * 9, 3, 24 + i * 9, 10, Glass);
        }, LabFixtures.PixelsPerUnit);
    }
}
