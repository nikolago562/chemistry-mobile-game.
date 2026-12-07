using System;
using System.Linq;

namespace ChemistryGame
{
    /// <summary>
    /// The ID card's twelve stamps. Worked out from the save when the card is opened, so older saves have theirs
    /// and nothing ever pops up for one.
    /// </summary>
    public static class Stamps
    {
        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static Func<bool> Shown(int chapter) => () => Data.chapter > chapter;

        public static readonly (string label, Func<bool> earned)[] All =
        {
            ("მკვლევარი", () => Data.stamps.Contains("researcher")),
            ("პირველი გამოფენა", Shown(1)),
            ("ელემენტები", Shown(2)),
            ("მოლეკულები", Shown(3)),
            ("რეაქციები", Shown(4)),
            ("სათბური", Shown(5)),
            ("სკოლის ლეგენდა", () => Data.stamps.Contains("legend")),
            ("ხუთი საიდუმლო", () => Mysteries.All.All(m => m.Solved)),
            ("ხუთეული", () => Missions.Flag("top_five")),
            ("ოლიმპიადა", () => Missions.Flag("olympiad")),
            ("მეგობრობა", () => Opening.Friends >= 4),
            ("სრული ლაბორატორია", () => Data.labExpansionLevel >= 3),
        };
    }
}
