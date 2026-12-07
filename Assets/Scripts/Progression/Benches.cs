using System.Linq;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// The hero benches Ketevan sells. Each is lent free from the chapter that needs it, so nobody can get stuck; owning one
    /// gives it early, in your own lab, with a few finds only it makes, a colour of your choice, and your last setup kept.
    /// Prices live in PersonalLab.Catalog.
    /// </summary>
    public static class Benches
    {
        /// <summary>Catalogue id, the chapter that lends it, and what owning it adds.</summary>
        public static readonly (string id, int lend, string promise)[] All =
        {
            ("analysis", 2, "შენს ლაბორატორიაში + სუფთა ალის საიდუმლო."),
            ("molecule", 3, "ახლავე შენთან + სამი საკუთარი მოლეკულა."),
            ("ph", 5, "ახლავე შენთან + ორი საკუთარი ნაყენი."),
            ("solution", 5, "ახლავე შენთან + ორი საკუთარი ხსნარი."),
            ("spectroscope", 6, "ახლავე შენთან + ორი საკუთარი სპექტრი."),
        };
        private static GameSaveData Data => GameSaveManager.Instance.Data;

        public static bool Is(string id) => All.Any(b => b.id == id);
        public static int Lend(string id) => All.FirstOrDefault(b => b.id == id).lend;
        public static bool Owned(string id) => GameSaveManager.Instance != null && Data != null && Data.ownedLabItems.Contains(id);
        public static bool Open(string id) => !Opening.Enabled || !Is(id) || Owned(id) || Data.chapter >= Lend(id);
        public static string Name(string id) => PersonalLab.Catalog.First(c => c.ID == id).Name;

        /// <summary>The bench a table is played on: folded tables belong to their hero bench. Null for the ones that are always open.</summary>
        public static string Of(Kit kit) =>
            kit == Kits.Molecules ? "molecule" : kit == Kits.Potions || kit == LabKits.Paper ? "ph"
            : kit == Kits.Solutions || kit == LabKits.Thermo || kit == LabKits.Membrane ? "solution"
            : kit == LabKits.Analysis ? "analysis" : kit == LabKits.Spectro ? "spectroscope" : null;

        /// <summary>A bench that is not lent yet: when it will be, and that Ketevan sells it now.</summary>
        public static void Explain(LabGame game, string id)
        {
            string when = "„" + Chapters.GoalTitle(Lend(id)) + "“ — მაშინ მასწავლებელი უფასოდ გათხოვებს.";
            if (Opening.Beat < Opening.Beats.Done) { game.HUD.Notify(Name(id) + ": " + when); return; }
            CompletionCard.Show(Name(id), when + "\nან ახლავე იყიდე ქეთევანისგან — და სამუდამოდ შენი იქნება.", "ვნახოთ", () => LabStage.Instance.Catalogue(), "მოგვიანებით", null);
        }

        /// <summary>Near a chapter's end: the bench the next one lends, so buying it early is a choice. Null when there is none.</summary>
        public static string Hint
        {
            get
            {
                if (Opening.Beat < Opening.Beats.Done || Chapters.Count < Chapters.Needed - 1) return null;
                var soon = All.FirstOrDefault(b => b.lend == Data.chapter + 1 && !Owned(b.id));
                return soon.id == null ? null : "მალე გათხოვებ: „" + Name(soon.id) + "“. თუ გინდა, ქეთევანთან ახლავე იყიდი.";
            }
        }

        // ---------- the owner's colour, saved as a "trim:id:n" slot ----------
        private static readonly Color[] TableTints = { Color.white, new Color(0.72f, 0.84f, 1f), new Color(1f, 0.78f, 0.92f), new Color(1f, 0.9f, 0.6f) };
        private static readonly Color[] StageTints = { new Color32(0x2C, 0x45, 0x3B, 255), new Color32(0x27, 0x39, 0x58, 255), new Color32(0x4A, 0x2D, 0x4C, 255), new Color32(0x52, 0x3D, 0x22, 255) };
        private static int Trim(string id)
        {
            string prefix = "trim:" + id + ":", saved = id == null ? null : Data.slots.FirstOrDefault(s => s.StartsWith(prefix, System.StringComparison.Ordinal));
            return saved != null && int.TryParse(saved.Substring(prefix.Length), out int n) ? Mathf.Clamp(n, 0, TableTints.Length - 1) : 0;
        }
        public static Color TableTint(string id) => TableTints[Trim(id)];
        public static Color StageTint(string id) => StageTints[Trim(id)];
        public static void NextTrim(string id)
        {
            int next = (Trim(id) + 1) % TableTints.Length;
            Data.slots.RemoveAll(s => s.StartsWith("trim:" + id + ":", System.StringComparison.Ordinal));
            Data.slots.Add("trim:" + id + ":" + next);
            GameSaveManager.Instance.Commit();
        }
    }
}
