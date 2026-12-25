using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// The courtyard's corner by the wall: a cracked bowl, a rolled-up canopy and a bare spot, until the player brings what each needs. Then
    /// kittens drink and sleep there, and the friends who wanted it come by whenever the player is in the yard.
    /// </summary>
    public sealed class LabCorner : MonoBehaviour
    {
        public static LabCorner Instance { get; private set; }
        /// <summary>Where each thing is, by the workshop's corner numbers, and where it is used from.</summary>
        public static readonly Vector2[] At = { new Vector2(-3.5f, 2.3f), new Vector2(-6.4f, 3.05f), new Vector2(-5, 2.15f) }, UseAt = { new Vector2(-3.4f, 2.0f), new Vector2(-6.7f, 2.8f), new Vector2(-5, 1.95f) };
        private static readonly Vector2 AnaAt = new Vector2(-7.1f, 2.75f), LukaAt = new Vector2(-4.3f, 3.3f);
        private readonly SpriteRenderer[] things = new SpriteRenderer[Workshop.Corners];
        private readonly Kitten[] kittens = new Kitten[Workshop.Kittens];
        private readonly float[] waits = new float[Workshop.Kittens];
        private SpriteRenderer water, shade;
        private LabGame game;
        private Transform yard;
        private SchoolNPC ana, luka;
        private (string, Vector2) anaHome, lukaHome;
        private int shown = -1;
        private bool here;
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        private static Workshop Shop => Lab.workshop;
        /// <summary>Kittens in the yard, for checks.</summary>
        public Kitten Stray(int i) => kittens[i].gameObject.activeSelf ? kittens[i] : null;

        public void Build(LabGame lab, Transform room)
        {
            game = lab; yard = room; Instance = this;
            ana = game.Classmates.Find(n => n.Def.ID == "ana"); luka = game.Classmates.Find(n => n.Def.ID == "luka");
            anaHome = ana.Def.Schedule[0]; lukaHome = luka.Def.Schedule[0];
            shade = LaboratoryArt.Draw(room, "ჩრდილი", new Vector2(-6.4f, 2.7f), DecorArt.Soft(), -290); shade.transform.localScale = new Vector3(2.1f, 0.9f, 1); shade.color = new Color(0.06f, 0.12f, 0.1f, 0.5f);
            for (int i = 0; i < things.Length; i++)
            {
                int thing = i;
                things[i] = LaboratoryArt.Draw(room, "ეზოს კუთხე", At[i], null, i == Workshop.Canopy ? 9 : 3);
                WorldInteractable.Create(room, UseAt[i], i == Workshop.Canopy ? new Vector2(2, 1.6f) : new Vector2(1.5f, 1.4f), i == Workshop.Canopy ? 3.4f : 1.5f, () => !Shop.Mended(thing) ? "[E] " + Name(thing) : "[E] წყლის დასხმა", () => Use(thing),
                    () => Shop.CornerOpen && (!Shop.Mended(thing) || thing == Workshop.Bowl), Glow.Optional, () => Shop.CanMend(thing));
            }
            water = LaboratoryArt.Draw(things[Workshop.Bowl].transform, "წყალი", Vector2.zero, WaterSprite, 4);
            for (int i = 0; i < kittens.Length; i++)
            {
                int one = i;
                kittens[i] = Kitten.Create(room, i + 1, () => "[E] მოფერება", () => Meet(one), null);
                kittens[i].Place(game.Areas.World(SchoolAreas.Courtyard, At[Workshop.Bowl] + Around(i)));
            }
            Show();
        }
        private void OnDestroy() { if (Instance == this) Instance = null; }

        private static string Name(int thing) => thing == Workshop.Bowl ? "გაბზარული ჯამი" : thing == Workshop.Canopy ? "დახვეული ჩარდახი" : "კნუტების ბალიში";
        private static string Material(int thing) => thing == Workshop.Bowl ? "რეზინი" : thing == Workshop.Canopy ? "სადგამი" : "ლუფა";
        private static Vector2 Around(int i) => new[] { new Vector2(-0.75f, 0.05f), new Vector2(0.75f, 0.1f), new Vector2(0.1f, 0.5f), new Vector2(0.15f, -0.4f) }[i];

        private void Use(int thing)
        {
            if (Shop.Mended(thing)) { if (!Data.effectsOff) AmbientAudio.Instance?.Splash(); Juice.Bounce(things[thing].transform); Call(); return; }
            if (!Shop.cornerSeen) { Shop.cornerSeen = true; GameSaveManager.Instance.Commit(); }
            string task = thing == Workshop.Bowl ? "<b>ბზარი ამოავსე</b>\nრეზინი წყალს არ უშვებს." : thing == Workshop.Canopy ? "<b>ბოძები დაამაგრე</b>\nჩამოსხმული სადგამი ბოძს დაიჭერს." : "<b>რბილი ბალიში გააკეთე</b>\nლუფა ზამბარასავით რბილია.";
            string reward = thing == Workshop.Bowl ? "<b>წყალი ეზოს კნუტებს</b>\nნახე, ვინ მოვა დასალევად!" : thing == Workshop.Canopy ? "<b>ჩრდილი სკამთან</b>\nანა აქ წიგნის წასაკითხად მოვა." : "<b>საძილე ადგილი</b>\nლუკა კნუტების სანახავად მოვა.";
            int has = Mathf.Min(Shop.CornerHas(thing), Workshop.CornerNeeds(thing));
            string title = (thing == Workshop.Bowl ? "მარიამს" : thing == Workshop.Canopy ? "ანას" : "ლუკას") + " უნდა: " + (thing == Workshop.Bowl ? "მთელი ჯამი" : thing == Workshop.Canopy ? "ჩარდახი" : "ბალიში");
            task += "\n" + Material(thing) + ": " + has + "/" + Workshop.CornerNeeds(thing);
            // What else the same material is wanted for, before it is spent.
            if (thing == Workshop.Bowl && Shop.switches == 0) task += "\nსახელოსნოში გადამრთველსაც სჭირდება."; else if (thing == Workshop.Cushion && Shop.wick.what != Workshop.Loofah) task += "\nქოთნის ზოლადაც გამოდგება.";
            var part = thing == Workshop.Canopy ? WorkshopTable.HolderSprite : WorkshopTable.CropSprite(thing == Workshop.Bowl ? Workshop.Rubber : Workshop.Loofah);
            var gift = thing == Workshop.Bowl ? Kitten.Picture(1, 0) : thing == Workshop.Canopy ? CanopySprite(true) : Kitten.BedSprite(false);
            if (!Shop.CanMend(thing)) { CompletionCard.Request(title, task, part, reward, gift, "გასაგებია", () => { }); return; }
            CompletionCard.Request(title, task, part, reward, gift, thing == Workshop.Bowl ? "შევაკეთოთ" : "დავდგათ", () =>
            {
                if (!Shop.Mend(thing)) return;
                GameSaveManager.Instance.Commit(); if (!Data.effectsOff) { AmbientAudio.Instance?.Clink(0.8f); AmbientAudio.Instance?.Sparkle(); }
                Show(); Friends(); Juice.Bounce(things[thing].transform);
                if (thing == Workshop.Bowl) for (int i = 0; i < kittens.Length; i++) kittens[i].Place(game.Areas.World(SchoolAreas.Courtyard, new Vector2(-8.3f + i * 0.6f, 4.4f))); // out of the bushes
                Call(); Emotes.Show((thing == Workshop.Canopy ? ana : thing == Workshop.Cushion ? luka : game.Classmates.Find(n => n.Def.ID == "mariam")).transform, EmoteKind.Heart, 0.6f);
            }, "მერე", () => { });
        }
        private static GameSaveData Data => GameSaveManager.Instance.Data;

        /// <summary>Everyone to the bowl.</summary>
        private void Call() { if (!Shop.Mended(Workshop.Bowl)) return; for (int i = 0; i < kittens.Length; i++) if (kittens[i].gameObject.activeSelf) { kittens[i].Go(World(At[Workshop.Bowl] + Around(i)), 3); waits[i] = 4; } }
        private Vector2 World(Vector2 local) => game.Areas.World(SchoolAreas.Courtyard, local);

        private void Meet(int i)
        {
            if (Shop.pet != 0) { Pat(kittens[i]); return; }
            CompletionCard.Request("ამ კნუტს მოეწონე!", null, null, "<b>შენი კნუტი</b>\nშენს ოთახში იცხოვრებს და ეზოში გამოგყვება.", Kitten.Picture(i + 1, 0), "წამოვიყვანოთ", () =>
            {
                if (!Shop.Adopt(i + 1)) return;
                GameSaveManager.Instance.Commit(); Show(); Emotes.Player(EmoteKind.Heart); if (!Data.effectsOff) AmbientAudio.Instance?.Sparkle();
                game.HUD.Notify("კნუტი შენთან ცხოვრობს! მისი კალათა შენს ოთახშია.");
            }, "ჯერ არა", () => { });
        }
        internal static void Pat(Kitten cat) { cat.Feel(EmoteKind.Heart); if (!Data.effectsOff) AmbientAudio.Instance?.Drop(1.5f); }

        /// <summary>What a kitten does next in the corner: a drink, a nap, or a look around.</summary>
        internal void Amuse(Kitten cat, ref float wait, int place)
        {
            if (cat.Moving || (wait -= Time.deltaTime) > 0) return;
            var bed = World(At[Workshop.Cushion] + new Vector2(place % 2 == 0 ? -0.35f : 0.4f, 0.12f + 0.12f * (place / 2)));
            if (Shop.Mended(Workshop.Cushion) && !cat.Asleep && Vector2.Distance(cat.At, bed) < 0.1f) { cat.Sleep(); wait = 9; return; }
            wait = Random.Range(2f, 5f); float pick = Random.value;
            cat.Go(pick < 0.35f && Shop.Mended(Workshop.Bowl) ? World(At[Workshop.Bowl] + Around(place)) : pick < 0.7f && Shop.Mended(Workshop.Cushion) ? bed : World(new Vector2(Random.Range(-5.6f, -2.6f), Random.Range(1.8f, 3.6f))));
        }

        /// <summary>Two friends are in the yard while the player is, and in their own rooms otherwise.</summary>
        private void Friends()
        {
            Send(ana, here && Shop.Mended(Workshop.Canopy) ? (SchoolAreas.Courtyard, AnaAt) : anaHome);
            Send(luka, here && Shop.Mended(Workshop.Cushion) ? (SchoolAreas.Courtyard, LukaAt) : lukaHome);
        }
        private static void Send(SchoolNPC who, (string, Vector2) to) { if (who.Def.Schedule[0] == to) return; for (int i = 0; i < who.Def.Schedule.Length; i++) who.Def.Schedule[i] = to; who.Settle(); }

        /// <summary>What a friend says here, or null when they are not visiting.</summary>
        public string Line(string id) => !here ? null : id == "ana" && Shop.Mended(Workshop.Canopy) ? "აქ, ჩრდილში, კითხვა ყველაზე კარგია. შენი სადგამები ქარსაც უძლებს!" : id == "luka" && Shop.Mended(Workshop.Cushion) ? "ჩუმად! ამ ბალიშზე კნუტებს წამში ეძინებათ." : null;

        private void Update()
        {
            bool now = !game.Personal.Inside && game.Areas.Current == SchoolAreas.Courtyard;
            if (now != here) { here = now; Friends(); }
            if (!now) return;
            if (shown != Look) Show();
            for (int i = 0; i < kittens.Length; i++) if (kittens[i].gameObject.activeSelf) Amuse(kittens[i], ref waits[i], i);
        }

        private static int Look => (Shop.CornerOpen ? 1 : 0) | Shop.corner << 1 | Shop.pet << 4;
        private void Show()
        {
            shown = Look;
            for (int i = 0; i < things.Length; i++) things[i].enabled = Shop.CornerOpen;
            things[Workshop.Bowl].sprite = BowlSprite(Shop.Mended(Workshop.Bowl)); things[Workshop.Canopy].sprite = CanopySprite(Shop.Mended(Workshop.Canopy)); things[Workshop.Cushion].sprite = Shop.Mended(Workshop.Cushion) ? Kitten.BedSprite(false) : SpotSprite;
            things[Workshop.Canopy].sortingOrder = Shop.Mended(Workshop.Canopy) ? 9 : 3;
            water.enabled = Shop.Mended(Workshop.Bowl); shade.enabled = Shop.Mended(Workshop.Canopy);
            for (int i = 0; i < kittens.Length; i++) kittens[i].gameObject.SetActive(Shop.Mended(Workshop.Bowl) && Shop.pet != i + 1); // the player's own comes and goes with them
        }

        // ------------------------------------------------------------ art

        private static readonly Color32 Ink = RoomArt.Ink, Clay = new Color32(204, 122, 84, 255), ClayLight = new Color32(232, 160, 116, 255), Wood = new Color32(150, 104, 60, 255), Cream = new Color32(246, 234, 204, 255), Teal = new Color32(74, 150, 144, 255);
        private static Sprite BowlSprite(bool whole) => DecorArt.Paint("corner_bowl_" + whole, 28, 13, p =>
        {
            p.Fill(4, 0, 23, 1, Ink); p.Box(2, 1, 25, 8, Clay, Ink); p.Box(0, 6, 27, 12, ClayLight, Ink); p.Fill(3, 8, 24, 10, new Color32(120, 66, 50, 255));
            foreach (var (x, y) in new[] { (12, 7), (13, 6), (12, 5), (13, 4), (14, 3), (13, 2) }) { p.Dot(x, y, whole ? new Color32(56, 58, 66, 255) : Ink); if (whole) { p.Dot(x - 1, y, new Color32(56, 58, 66, 255)); p.Dot(x + 1, y, new Color32(84, 88, 98, 255)); } } // a rubber patch over the crack
            if (!whole) p.Fill(12, 8, 14, 12, default(Color32));
        }, LabFixtures.PixelsPerUnit);
        private static Sprite WaterSprite => DecorArt.Paint("corner_water", 28, 13, p => { p.Fill(3, 8, 24, 10, new Color32(92, 172, 212, 255)); p.Fill(6, 10, 11, 10, new Color32(196, 232, 240, 255)); p.Fill(16, 9, 19, 9, new Color32(196, 232, 240, 255)); }, LabFixtures.PixelsPerUnit);
        /// <summary>Where the cushion will go: flattened grass.</summary>
        private static Sprite SpotSprite => DecorArt.Paint("corner_spot", 36, 14, p => { for (int x = 0; x < 36; x++) for (int y = 0; y < 14; y++) { float d = Mathf.Pow((x - 17.5f) / 17.5f, 2) + Mathf.Pow((y - 6.5f) / 6.5f, 2); if (d <= 1) p.Dot(x, y, d > 0.8f && (x / 3 + y / 3) % 2 == 0 ? Cream : new Color32(128, 158, 86, 255)); } }, LabFixtures.PixelsPerUnit);
        /// <summary>Up on two poles in cast holders over the bench, or a roll of cloth on the grass beside it.</summary>
        private static Sprite CanopySprite(bool up) => DecorArt.Paint("corner_canopy_" + up, 76, 74, p =>
        {
            if (!up) { p.Box(4, 0, 34, 7, Cream, Ink); foreach (int x in new[] { 9, 17, 25 }) p.Fill(x, 1, x + 3, 6, Teal); p.Box(0, 2, 40, 4, Wood, Ink); return; }
            foreach (int x in new[] { 3, 69 }) { p.Box(x, 4, x + 3, 60, Wood, Ink); p.Box(x - 3, 0, x + 6, 6, new Color32(238, 232, 220, 255), Ink); }
            p.Box(0, 56, 75, 73, Cream, Ink); for (int x = 1; x < 75; x += 16) p.Fill(x, 57, Mathf.Min(74, x + 7), 72, Teal);
            for (int x = 0; x < 76; x++) { int tooth = Mathf.Abs(x % 8 - 4); p.Fill(x, 52 + tooth, x, 56, (x / 8) % 2 == 0 ? Teal : Cream); p.Dot(x, 51 + tooth, Ink); }
            p.Fill(1, 71, 74, 72, new Color32(255, 250, 232, 255));
        }, LabFixtures.PixelsPerUnit);
    }
}
