using UnityEngine;

namespace ChemistryGame
{
    /// <summary>The far goal: a glass roof over the lab, and a big telescope under it. Only for looks and for a quiet moment in the evening.</summary>
    public sealed partial class GlassRoom
    {
        /// <summary>How high the glass stands over the wall.</summary>
        public const float RoofHigh = 3;
        private const float RoofFoot = Top + 4;
        /// <summary>How much further up the camera may look.</summary>
        public static float Above => Look.sky ? RoofHigh : 0;
        private readonly GameObject[] roofs = new GameObject[2]; private readonly SpriteRenderer[] heavens = new SpriteRenderer[2], rays = new SpriteRenderer[2];
        private SpriteRenderer scope; private Collider2D scopeFoot;
        /// <summary>Seen before it is bought, while it is offered.</summary>
        public bool Dreaming { get; private set; }
        public void Dream(bool on) { Dreaming = on; Skies(); }
        public bool Roofed => roofs[0] != null && roofs[0].activeSelf;

        private void BuildSky()
        {
            var at = GlassLab.ScopeAt; scope = Paint("დიდი ტელესკოპი", at, Order(at.y), SkyArt.Telescope);
            var foot = new GameObject("ტელესკოპის საზღვარი", typeof(BoxCollider2D)); foot.transform.SetParent(room, false); foot.transform.localPosition = at + new Vector2(0, 0.15f); var box = foot.GetComponent<BoxCollider2D>(); box.size = new Vector2(0.6f, 0.3f); scopeFoot = box;
            WorldInteractable.Create(room, GlassLab.ScopeAt + new Vector2(-0.1f, 0.1f), new Vector2(2, 1.5f), 2.4f, () => "[E] ტელესკოპი", Gaze, () => Look.sky, Glow.Optional); Skies();
        }
        private void Roof(int at)
        {
            float from = at == 0 ? -GlassLab.HalfWidth - 0.25f : Between, to = at == 0 ? Between + (Look.wing ? 0 : 0.25f) : Right + 0.25f, wide = to - from, middle = (from + to) / 2, high = RoofFoot + RoofHigh / 2;
            var root = new GameObject("შუშის სახურავი"); root.transform.SetParent(room, false); roofs[at] = root;
            LabAtmosphere.Instance?.AddWindow(root.transform, new Vector2(middle, high), new Vector2(wide, RoofHigh), false);
            int pixels = Mathf.RoundToInt(wide * LabFixtures.PixelsPerUnit); heavens[at] = LaboratoryArt.Draw(root.transform, "ვარსკვლავიანი ცა", new Vector2(middle, high), SkyArt.Heaven(pixels, at == 0), -287); LaboratoryArt.Draw(root.transform, "სახურავის ჩარჩო", new Vector2(middle, high), SkyArt.Frame(pixels), -286);
            rays[at] = LaboratoryArt.Draw(root.transform, "ცის შუქი", new Vector2(middle, 0.9f), SkyArt.Rays, -297);
        }
        /// <summary>Shows or hides all of it, and colours the light by the hour.</summary>
        private void Skies()
        {
            bool on = Look.sky || Dreaming; scope.enabled = on; scopeFoot.enabled = Look.sky;
            for (int i = 0; i < 2; i++)
            {
                if (roofs[i] == null) { if (!on || i == 1 && !Look.wing) continue; Roof(i); } roofs[i].SetActive(on); if (!on) continue; bool rain = SchoolCalendar.Raining, night = LabAtmosphere.Night; float evening = LabAtmosphere.Evening;
                heavens[i].color = new Color(1, 1, 1, rain ? 0 : night ? 1 : evening * 0.35f); rays[i].color = rain ? Color.clear : Color.Lerp(new Color(1, 0.94f, 0.72f, 0.16f * (1 - evening)), new Color(0.62f, 0.78f, 1, 0.2f), night ? 1 : 0);
            }
        }
        /// <summary>Stars are there when it is dark and dry; otherwise the telescope says when to come.</summary>
        private void Gaze()
        {
            string wait = SchoolCalendar.Raining ? "წვიმს: ღრუბლები ცას მალავს. სხვა საღამოს სცადე." : LabAtmosphere.Evening < 0.6f ? "დღისით ვარსკვლავები არ ჩანს. მოსაღამოვდება და მოდი! მზეს კი ტელესკოპით არასოდეს შეხედო." : null;
            if (wait != null) game.HUD.Notify(wait); else SkyBench.Open();
        }
    }
}
