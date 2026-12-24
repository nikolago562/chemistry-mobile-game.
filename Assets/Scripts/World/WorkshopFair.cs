using UnityEngine;

namespace ChemistryGame
{
    /// <summary>The exhibition hall's stage and counter, put to use for the workshop's projects: what was shown stays, and so does the medal.</summary>
    public sealed class WorkshopFair : MonoBehaviour
    {
        /// <summary>In front of the stage, and the counter where shown projects stay.</summary>
        public static readonly Vector2 StageUse = new Vector2(5.6f, 2.6f), CounterAt = new Vector2(-6, SchoolAreas.BackWall - 1.5f);
        private static Workshop Shop => GameSaveManager.Instance.Data.saltLab.workshop;
        private readonly SpriteRenderer[] shown = new SpriteRenderer[Workshop.Shows];
        private SpriteRenderer medal;
        /// <summary>Projects standing on the counter, for checks.</summary>
        public int Standing { get { int n = 0; foreach (var one in shown) if (one.enabled) n++; return n; } }

        /// <summary>Called by <see cref="LabSchool"/>, after it has cleared the campaign's stations out of the room.</summary>
        public void Build(Transform room)
        {
            for (int i = 0; i < shown.Length; i++) shown[i] = LaboratoryArt.Draw(room, "გამოფენილი ნამუშევარი", CounterAt, null, 7);
            medal = LaboratoryArt.Draw(room, "ოქროს მედალი", new Vector2(StageUse.x, SchoolAreas.BackWall - 1.6f + 1.3f), ShowBench.MedalSprite, 7);
            WorldInteractable.Create(room, StageUse, new Vector2(3.6f, 1.6f), 3.6f, () => Shop.medal == 1 ? "[E] პრიზის არჩევა" : "[E] ნამუშევრის ჩვენება",
                () => { if (Shop.medal == 1) ShowBench.Prize(Shop, true, Show); else ShowBench.Choose(Show); }, () => Shop.AnyShow, Glow.Optional, () => Shop.medal == 1 || Shop.NewShow);
            Show();
        }

        private void Show()
        {
            medal.enabled = Shop.medal > 0;
            for (int i = 0; i < shown.Length; i++)
            {
                shown[i].enabled = Shop.Showed(i); if (!shown[i].enabled) continue;
                var art = shown[i].sprite = ShowBench.Picture(i); float size = 0.75f / Mathf.Max(art.bounds.size.x, art.bounds.size.y);
                shown[i].transform.localScale = Vector3.one * size; shown[i].transform.localPosition = CounterAt + new Vector2(-1.05f + 0.7f * i, 1.2f - art.bounds.min.y * size); // stands on the counter, whatever its pivot
            }
        }
    }
}
