using System;
using TMPro;
using UnityEngine;

namespace ChemistryGame
{
    public sealed class TutorialManager : MonoBehaviour
    {
        public enum TutorialStep { CollectCoat, ReadNotebook, Completed }
        public TutorialStep Step { get; private set; }
        public event Action Changed;
        private LabGame game;
        private bool welcomeShown;
        public Vector3 Target => Step == TutorialStep.CollectCoat ? game.classroom.TransformPoint(game.lockerPosition + new Vector2(0, -1f))
            : game.StationPoint(StationType.ReactionTable);
        public string Objective => Step == TutorialStep.CollectCoat ? "აიღე ხალათი მბზინავ კარადაში." : Orders.Objective;

        public void Initialize(LabGame lab)
        {
            game = lab;
            var data = GameSaveManager.Instance.Data;
            // The coat is the whole intro now; older saves that stopped after it count as finished.
            if (data.starterCoatCollected) data.tutorialCompleted = true;
            Step = data.tutorialCompleted ? TutorialStep.Completed : TutorialStep.CollectCoat;
        }

        private void Start()
        {
            if (Step == TutorialStep.CollectCoat) gameObject.AddComponent<CoatArrows>().Initialize(game);
            game.Profile.Begin(ShowWelcome);
        }
        private void ShowWelcome()
        {
            if (Step == TutorialStep.Completed || welcomeShown) return;
            welcomeShown = true;
            game.Guide.Queue("welcome");
        }

        public bool Allows(InteractableStation station)
        {
            if (Step == TutorialStep.Completed || station.stationType == StationType.TeacherNPC) return true;
            if (Step == TutorialStep.CollectCoat) return station.supplyCloset;
            return station.stationType == StationType.TutorialStation;
        }
        public void CollectCoat()
        {
            if (Step != TutorialStep.CollectCoat) return;
            var save = GameSaveManager.Instance;
            save.Data.starterCoatCollected = true;
            save.UnlockCosmetic("coat_white");
            save.Data.equippedLabCoatID = "coat_white";
            foreach (var (id, count) in Mixing.StarterKit) LabProgress.Give(id, count);
            Step = TutorialStep.ReadNotebook;
            CompleteIntro();
            game.Guide.Queue("coat");
        }
        /// <summary>Finishes the opening at the teacher's desk; the caller starts the first hands-on lesson.</summary>
        public void CompleteIntro()
        {
            if (Step != TutorialStep.ReadNotebook) return;
            var save = GameSaveManager.Instance;
            save.Data.tutorialCompleted = true;
            save.RecordLesson(10);
            Step = TutorialStep.Completed;
            Changed?.Invoke();
            AudioManager.Instance?.Milestone();
            game.HUD.Notify("+10 ქიმქოინი და საწყისი ნაკრები • რეაქციების მაგიდა გელოდება!");
        }
    }

    /// <summary>Yellow floor arrows that chase toward the coat closet, plus one bobbing above it, until the coat is taken.</summary>
    public sealed class CoatArrows : MonoBehaviour
    {
        private LabGame game;
        private readonly System.Collections.Generic.List<SpriteRenderer> trail = new System.Collections.Generic.List<SpriteRenderer>();
        private SpriteRenderer marker;
        private Vector3 markerBase;
        private static Sprite arrow;

        public void Initialize(LabGame lab)
        {
            game = lab;
            Vector2 from = SchoolLayout.PlayerStart + new Vector2(2, 0.4f), to = game.lockerPosition + new Vector2(-1.8f, -1.1f);
            float angle = Mathf.Atan2(to.y - from.y, to.x - from.x) * Mathf.Rad2Deg;
            for (int i = 0; i < 6; i++)
            {
                var art = Draw("ისარი ხალათისკენ", Vector2.Lerp(from, to, i / 5f), 4);
                art.transform.localRotation = Quaternion.Euler(0, 0, angle);
                trail.Add(art);
            }
            marker = Draw("ისარი კარადაზე", game.lockerPosition + new Vector2(0, 3.7f), 12);
            marker.transform.localRotation = Quaternion.Euler(0, 0, -90);
            marker.transform.localScale = Vector3.one * 1.6f;
            markerBase = marker.transform.localPosition;
        }

        private SpriteRenderer Draw(string name, Vector2 local, int order)
        {
            arrow ??= PixelArt.Make(14, 12, (x, y) =>
            {
                // A right-pointing chevron arrow with a dark rim so it reads on any floor colour.
                bool head = x >= 7 && Mathf.Abs(y - 5.5f) <= 13 - x;
                bool shaft = x < 8 && y >= 4 && y <= 7;
                bool rimHead = x >= 6 && Mathf.Abs(y - 5.5f) <= 14 - x;
                bool rimShaft = x < 8 && y >= 3 && y <= 8;
                if (head || shaft) return new Color32(255, 214, 64, 255);
                return rimHead || rimShaft ? new Color32(120, 78, 20, 255) : Color.clear;
            });
            var art = LaboratoryArt.Draw(game.classroom, name, local, arrow, order);
            return art;
        }

        private void Update()
        {
            bool show = game.Tutorial.Step == TutorialManager.TutorialStep.CollectCoat;
            if (!show) { foreach (var a in trail) Destroy(a.gameObject); Destroy(marker.gameObject); Destroy(this); return; }
            float t = Time.time;
            for (int i = 0; i < trail.Count; i++)
            {
                // A wave runs along the trail toward the closet.
                float wave = Mathf.Max(0, Mathf.Sin(t * 4 - i * 0.9f));
                trail[i].color = new Color(1, 1, 1, 0.35f + 0.65f * wave);
                trail[i].transform.localScale = Vector3.one * (1 + 0.2f * wave);
            }
            marker.transform.localPosition = markerBase + Vector3.up * Mathf.Abs(Mathf.Sin(t * 3)) * 0.35f;
        }
    }
}
