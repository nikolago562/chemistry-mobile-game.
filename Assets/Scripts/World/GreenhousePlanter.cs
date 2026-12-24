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
            WorldInteractable.Create(room, At + new Vector2(0, -0.6f), new Vector2(2.6f, 1.5f), 3.6f, () => Shop.planter == Workshop.Works ? "ქოთანი თვითონ ირწყვება" : "[E] " + (Shop.planter == Workshop.WickReady ? "ქოთნის დადგმა" : "დამჭკნარი ნერგები"),
                self.Use, () => Shop.Calls, Glow.Equipment, () => Shop.planter is 0 or Workshop.WickReady);
            self.Update();
        }

        private void Use()
        {
            if (Shop.planter == Workshop.Works) return;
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

        private void Update()
        {
            art.enabled = Shop.Calls; if (!art.enabled) return;
            int step = Shop.planter < Workshop.Works ? 0 : Juice.Calm ? Steps : Mathf.Clamp((int)((Time.unscaledTime - since) / StepSeconds), 0, Steps);
            var now = Picture(Shop.planter == Workshop.Works ? Shop.wick : null, step); if (art.sprite != now) art.sprite = now;
            if (!filling || step < Steps) return;
            filling = false; game.HUD.Notify("მუშაობს! შენი ზოლი წყალს თვითონ აწვდის და ნერგები გასწორდა.");
            if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Sparkle();
        }

        /// <summary>A glass tank, the player's plaster holder with its wick, and a box of seedlings on top.</summary>
        internal static Sprite Picture(Workshop.Strip wick, int step) => DecorArt.Paint($"greenhouse_planter_{wick?.what ?? 0}_{wick?.folded}_{step}", 62, 48, p =>
        {
            Color32 ink = RoomArt.Ink, water = new Color32(120, 196, 226, 255), plaster = new Color32(236, 232, 218, 255), soil = step >= 4 ? new Color32(84, 58, 44, 255) : new Color32(170, 130, 94, 255);
            p.Box(3, 0, 58, 19, new Color32(206, 230, 228, 255), ink); p.Fill(4, 1, 57, 8, water); p.Fill(6, 11, 6, 17, Color.white);
            if (wick != null)
            {
                Color32 cloth = wick.what switch { Workshop.Cotton => new Color32(246, 240, 224, 255), Workshop.Wool => new Color32(168, 146, 122, 255), _ => new Color32(214, 156, 192, 255) };
                p.Box(20, 14, 41, 19, plaster, ink); p.Box(27, 2, wick.folded ? 35 : 33, 21, cloth, ink); if (step > 0) p.Fill(28, 3, wick.folded ? 34 : 32, Mathf.Min(20, 6 + step * 4), Color32.Lerp(cloth, new Color32(40, 120, 170, 255), 0.65f));
            }
            p.Box(0, 19, 61, 30, new Color32(151, 107, 79, 255), ink); p.Fill(2, 26, 59, 29, soil);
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
