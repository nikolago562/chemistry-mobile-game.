using UnityEngine;

namespace ChemistryGame
{
    /// <summary>The greenhouse corner where the workshop's wick is put to work: dry seedlings until water climbs to their soil by itself.</summary>
    public sealed class GreenhousePlanter : MonoBehaviour
    {
        public static readonly Vector2 At = new Vector2(-3.8f, 3.7f);
        /// <summary>From a dry wick to seedlings that stand up.</summary>
        public const int Steps = 5;
        private const float StepSeconds = 0.6f;
        private static Workshop Shop => GameSaveManager.Instance.Data.saltLab.workshop;
        private LabGame game;
        private SpriteRenderer art;
        private float since = -99;
        private bool filling;

        /// <summary>Called by <see cref="LabSchool"/>, after it has cleared the campaign's stations out of the room.</summary>
        public static void Build(LabGame game, Transform room)
        {
            var art = SchoolAreas.Prop(room, "თვითმორწყავი ქოთანი", At, null, new Vector2(2.5f, 0.6f));
            var self = art.gameObject.AddComponent<GreenhousePlanter>(); self.game = game; self.art = art;
            WorldInteractable.Create(room, At + new Vector2(0, -0.6f), new Vector2(2.6f, 1.5f), 3.6f, () => Shop.planter == Workshop.Works ? "[E] " + (Shop.Ripe ? "მოსავლის აღება" : Shop.crop == 0 ? "დათესვა" : "იზრდება: კიდევ " + Left()) : "[E] " + (Shop.planter == Workshop.WickReady ? "ქოთნის დადგმა" : "დამჭკნარი ნერგები"),
                self.Use, () => Shop.Calls, Glow.Equipment, () => Shop.planter is 0 or Workshop.WickReady || Shop.planter == Workshop.Works && (Shop.sown == 0 || Shop.Ripe));
            self.Update();
        }

        private void Use()
        {
            if (Shop.planter == Workshop.Works) { Garden(); return; }
            if (Shop.Install())
            {
                since = Time.unscaledTime; filling = true; GameSaveManager.Instance.Commit();
                if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Splash();
                game.player.WalkTo((Vector2)transform.position + new Vector2(2.3f, -0.7f)); // out of the way of what happens now
                return;
            }
            LabWindow window = null; window = LabUI.Window("დამჭკნარი ნერგები", 820, 460);
            var text = LabUI.Text(window.Body, "ნერგების მორწყვა ხშირად ავიწყდებათ. ქვემოთ წყლის ავზია, მიწა კი მის ზემოთ, და წყალი იქამდე ვერ ადის.\n\nსახელოსნოში იპოვე ზოლი, რომელიც წყალს მიწამდე თვითონ აიტანს, და თაბაშირის სადგამში ჩასვი.", 26, UiTokens.Ink);
            LabUI.Size(text.gameObject, 210);
            LabUI.Button(window.Body, Shop.planter == 0 ? "გავაკეთებ!" : "გასაგებია", () => { if (Shop.Ask()) GameSaveManager.Instance.Commit(); window.Close(); }, 72);
        }

        private static string Left() { float seconds = (1 - Shop.grown) * Shop.GrowSeconds; return seconds > 90 ? Mathf.RoundToInt(seconds / 60) + " წუთი" : Mathf.Max(1, Mathf.CeilToInt(seconds)) + " წამი"; }

        /// <summary>Bring in what is ripe, look at what grows, or choose the next crop by what its material can do.</summary>
        private void Garden()
        {
            if (Shop.Ripe)
            {
                int what = Shop.crop, pieces = Shop.PerHarvest; bool suited = Workshop.Suits(what, Shop.bed), other = !suited && Shop.known != 0; Shop.Harvest(); GameSaveManager.Instance.Commit(); Juice.Sparkle(transform, 12);
                game.HUD.Notify("+" + pieces + " " + WorkshopTable.ClothName(what) + ". " + (what == Workshop.Loofah ? "მასალების მაგიდაზე ნახე, რამდენად მაღლა აიტანს წყალს!" : "დრეკადია და წყალს არ უშვებს. კარგი შუასადები იქნება!") + (suited ? " მიწაც მოუხდა: ერთით მეტია!" : other ? " სხვა მიწაშიც სცადე!" : ""));
                if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Sparkle();
                return;
            }
            if (Shop.crop != 0) { game.HUD.Notify(WorkshopTable.ClothName(Shop.crop) + " იზრდება: კიდევ " + Left() + ". ამასობაში სახელოსნოში იმუშავე."); return; }
            LabWindow window = null; window = LabUI.Window("რა დავთესოთ?", 1040, 640);
            var row = LabUI.Row(window.Body, "არჩევანი", 18); row.childForceExpandWidth = true; row.childForceExpandHeight = true; LabUI.FlexibleHeight(row.gameObject);
            foreach (int what in new[] { Workshop.Loofah, Workshop.Rubber })
            {
                int one = what; bool sponge = one == Workshop.Loofah;
                WorkshopChoice.Card(row.transform, Workshop.Kind.Strips, () => { window.Close(); if (Shop.known != 0) Bed(one); else Sow(one, 0); }, true, (sponge ? "წყურვილიანი მცენარეა\nსახელოსნოში: ქოთნის ზოლი\nეზოში: კნუტების ბალიში" : "ფესვს ფხვიერი მიწა უყვარს\nსახელოსნოში: შუასადები\nეზოში: ჯამის შეკეთება") + "\nგაქვს: " + Shop.Has(one), sponge ? "ლუფა" : "რეზინის ბაბუაწვერა", WorkshopTable.CropSprite(one));
            }
        }

        private static void Sow(int what, int soil)
        {
            if (!Shop.Sow(what, soil)) return;
            GameSaveManager.Instance.Commit(); if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.SetDown(0.8f);
        }
        /// <summary>What the workshop's test found, put to use: the soil is chosen by how much water it keeps.</summary>
        private static void Bed(int what)
        {
            LabWindow window = null; window = LabUI.Window(WorkshopTable.ClothName(what) + ": რომელ მიწაში?", 1040, 560);
            var row = LabUI.Row(window.Body, "არჩევანი", 18); row.childForceExpandWidth = true; row.childForceExpandHeight = true; LabUI.FlexibleHeight(row.gameObject);
            foreach (int soil in new[] { Workshop.Light, Workshop.Dark, 0 })
            {
                int one = soil; if (one != 0 && (Shop.known & one) == 0) continue;
                WorkshopChoice.Card(row.transform, Workshop.Kind.Strips, () => { Sow(what, one); window.Close(); }, true, one == 0 ? "ჩვეულებრივი" : Workshop.SoilWater + " გრამი წყლიდან\n" + Workshop.Keeps(one) + " გ შეინახა", one == 0 ? "ქოთნის მიწა" : GreenhouseSoil.Name(one), one == 0 ? Picture(null, 0, water: 0) : GreenhouseSoil.TubeSprite(one));
            }
        }

        private void Update()
        {
            art.enabled = Shop.Calls; if (!art.enabled) return;
            int step = Shop.planter < Workshop.Works ? 0 : Juice.Calm ? Steps : Mathf.Clamp((int)((Time.unscaledTime - since) / StepSeconds), 0, Steps);
            var now = Shop.planter == Workshop.Works && step == Steps ? Now(Shop) : Picture(Shop.planter == Workshop.Works ? Shop.wick : null, step); if (art.sprite != now) art.sprite = now;
            if (!filling || step < Steps) return;
            filling = false; game.HUD.Notify("მუშაობს! შენი ზოლი წყალს თვითონ აწვდის. ახლა შენ აირჩიე, რა დათესო!");
            if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Sparkle();
        }

        /// <summary>A glass tank, the player's plaster holder with its wick, and a box of seedlings on top.</summary>
        internal static Sprite Now(Workshop shop) => shop.planter == Workshop.Works ? Picture(shop.wick, Steps, shop.crop, shop.crop == 0 ? shop.sown > 0 ? 0 : -1 : shop.Ripe ? 4 : 1 + Mathf.Min(2, (int)(shop.grown * 3)), bed: shop.bed) : Picture(shop.planter == Workshop.WickReady ? shop.wick : null, 0);

        /// <param name="stage">-1 the first seedlings, 0 bare soil, then sprouts to 4, ripe.</param>
        /// <param name="water">How high it stands in the tank, up to 17.</param>
        internal static Sprite Picture(Workshop.Strip wick, int step, int crop = 0, int stage = -1, int water = 8, int bed = 0) => DecorArt.Paint($"greenhouse_planter_{wick?.what ?? 0}_{wick?.folded}_{step}_{crop}_{stage}_{water}_{bed}", 62, 48, p =>
        {
            Color32 ink = RoomArt.Ink, wet = new Color32(120, 196, 226, 255), plaster = new Color32(236, 232, 218, 255), soil = step >= 4 && bed != 0 ? GreenhouseSoil.Tone(bed) : step >= 4 ? new Color32(84, 58, 44, 255) : new Color32(170, 130, 94, 255);
            p.Box(3, 0, 58, 19, new Color32(206, 230, 228, 255), ink); if (water > 0) p.Fill(4, 1, 57, water, wet); p.Fill(6, 11, 6, 17, Color.white);
            if (wick != null)
            {
                Color32 cloth = WorkshopTable.Cloth(wick.what);
                p.Box(20, 14, 41, 19, plaster, ink); p.Box(27, 2, wick.folded ? 35 : 33, 21, cloth, ink); if (step > 0) p.Fill(28, 3, wick.folded ? 34 : 32, Mathf.Min(20, 6 + step * 4), Color32.Lerp(cloth, new Color32(40, 120, 170, 255), 0.65f));
            }
            p.Box(0, 19, 61, 30, new Color32(151, 107, 79, 255), ink); p.Fill(2, 26, 59, 29, soil);
            if (stage >= 0)
            {
                Color32 green = new Color32(79, 139, 89, 255), light = new Color32(117, 176, 96, 255);
                if (stage > 0) for (int i = 0; i < 4; i++)
                {
                    int x = 9 + i * 14, tall = 29 + stage * (crop == Workshop.Loofah ? 4 : 2); p.Fill(x, 29, x + 1, tall, green);
                    for (int y = 32; y <= tall; y += 4) { p.Disc(x - 2, y, 2.2f, light); p.Disc(x + 3, y + 1, 2.2f, light); }
                    if (stage < 3) continue;
                    if (crop == Workshop.Loofah) { p.Box(x + 3, 47 - stage * 4, x + 7, 42, stage == 4 ? WorkshopTable.Cloth(crop) : light, ink); continue; }
                    p.Disc(x + 0.5f, tall + 3, 4, ink); p.Disc(x + 0.5f, tall + 3, 3, stage == 4 ? new Color32(250, 246, 232, 255) : new Color32(244, 204, 82, 255));
                }
                return;
            }
            bool up = step >= 5; Color32 stem = up ? new Color32(79, 139, 89, 255) : new Color32(156, 146, 84, 255), leaf = up ? new Color32(117, 176, 96, 255) : new Color32(188, 172, 104, 255);
            for (int i = 0; i < 5; i++)
            {
                int x = 8 + i * 11;
                if (up) { p.Fill(x, 29, x + 1, 39 + i % 2 * 3, stem); p.Disc(x - 2, 37 + i % 2 * 3, 2.6f, leaf); p.Disc(x + 3, 40 + i % 2 * 3, 2.6f, leaf); }
                else { p.Fill(x, 29, x + 1, 33, stem); p.Fill(x + 1, 33, x + 4, 34, stem); p.Disc(x + 5, 31.5f, 2, leaf); }
            }
        }, LabFixtures.PixelsPerUnit);
    }
}
