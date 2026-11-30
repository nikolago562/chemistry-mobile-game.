using UnityEngine;

namespace ChemistryGame
{
    // Values are serialized as ints: append only. Displacement was mislabelled "Stoichiometry" until save v2.
    public enum ReactionCategory { Synthesis, Decomposition, Displacement, Combustion, AcidBase, ElementDiscovery, Exchange }
    [CreateAssetMenu(menuName = "Chemistry/Question")]
    public sealed class ChemistryQuestionSO : ScriptableObject
    {
        public string questionID;
        public string equationPrompt;
        public string correctAnswer;
        [TextArea(2, 5)] public string hintText;
        public ReactionCategory reactionCategory;
        [Range(1, 3)] public int difficultyTier = 1;
        [Min(1)] public int coinReward = 10;
        public string[] involvedElements;
        public bool isVisualExperiment;
        // Indexed by ReactionCategory.
        public static readonly string[] CategoryNames = { "შეერთება", "დაშლა", "ჩანაცვლება", "წვა", "მჟავა და ფუძე", "ელემენტის აღმოჩენა", "მიმოცვლა" };
        public string CategoryName => CategoryNames[(int)reactionCategory];
        /// <summary>Runtime-only payouts (generated questions) that are not about one reaction type skip category mastery.</summary>
        [System.NonSerialized] public bool noCategory;
    }
}

