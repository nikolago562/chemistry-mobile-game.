using TMPro;
using UnityEngine;

namespace ChemistryGame
{
    public enum StationType
    {
        TutorialStation, QuizDesk, VisualExperimentDesk, CosmeticShopStation, LeaderboardBoard, TeacherNPC, Classmate,
        AtomTable, ElementStation, MoleculeTable, ReactionTable, SolutionStation, AcidBaseStation, ScienceFairDesk
    }
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class InteractableStation : MonoBehaviour
    {
        public StationType stationType;
        public string stationPrompt = "[E] ექსპერიმენტის დაწყება";
        public bool supplyCloset;
        /// <summary>Prompt height above the station; negative keeps the default.</summary>
        public float promptHeight = -1;
        /// <summary>Optional live prompt, e.g. to show that a station is still locked.</summary>
        public System.Func<string> promptText;
        public bool inRange { get; private set; }
        private CanvasGroup prompt;
        private TMP_Text label;
        private LabGame game;
        private Focus focus;

        public void Initialize(LabGame lab)
        {
            game = lab;
            var zone = GetComponent<BoxCollider2D>();
            focus = Focus.Attach(gameObject, zone.size, zone.offset, Kind, Objective, GetComponentsInChildren<SpriteRenderer>()); focus.Person = stationType == StationType.Classmate;
            var root = new GameObject("მინიშნება", typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup));
            root.transform.SetParent(transform, false);
            root.transform.localPosition = new Vector3(0, promptHeight >= 0 ? promptHeight : supplyCloset ? 3.35f : 2.6f);
            root.transform.localScale = Vector3.one / 48f;
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(520, 50);
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 15;
            prompt = root.GetComponent<CanvasGroup>();
            prompt.alpha = 0;
            label = LabUI.Text(root.transform, LabUI.Prompt(stationPrompt), 22, Color.white);
            label.alignment = TextAlignmentOptions.Center;
            LabUI.WorldLabel(label);
            LabUI.Fill(label.rectTransform);
            GetComponent<BoxCollider2D>().isTrigger = true;
        }
        private void Update()
        {
            if (game == null) return;
            focus.Near = inRange;
            bool focused = focus.IsFocused;
            prompt.alpha = Mathf.MoveTowards(prompt.alpha, focused && !LabUI.AnyOpen ? 1 : 0, Time.deltaTime * 8);
            if (promptText != null && focused) label.text = LabUI.Prompt(promptText());
            if (focused && !LabUI.AnyOpen && TouchControls.Interact)
                game.Interact(this);
        }
        private Glow Kind()
        {
            switch (stationType)
            {
                case StationType.TeacherNPC:
                case StationType.Classmate: return Glow.Teacher;
                case StationType.CosmeticShopStation: return Glow.Reward;
                // Optional corners stay quiet until the opening is over.
                case StationType.QuizDesk: return QuizScreen.DeskOpen ? Glow.Reward : Glow.Hidden;
                case StationType.ElementStation: return Opening.Beat >= Opening.Beats.Done ? Glow.Equipment : Glow.Hidden;
                default: return Glow.Equipment;
            }
        }
        /// <summary>The current goal's station glows.</summary>
        private bool Objective() => stationType != StationType.TeacherNPC && Missions.IsTarget(transform.position);
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerController>() != null) inRange = true;
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerController>() != null) inRange = false;
        }
    }
}

