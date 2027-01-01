using System.Collections.Generic;
using System.IO;
using ChemistryGame;
using UnityEditor;

/// <summary>The developer's test tab: every button arrives beside something to use, and the player's own save stays as it was.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check DEV test tab")]
    public static void RunDevTests() => Run(folder => Record("devtests", DevTestRoute(folder), folder));
    private static IEnumerable<float> DevTestRoute(string folder)
    {
        ConnectedLab.StartInLab = false; Start("dev tests"); GameSaveManager.TestDirectory = Path.Combine(folder, "devtests"); SaltLabRoom.ClockShift = 0; Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => UnityEngine.Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Card().Confirm();
        foreach (var wait in Until("the first choice", () => WorkshopRoom.Inside && LabUI.AnyOpen, 8)) yield return wait; Named(WorkshopRoom.Name(Workshop.Kind.Dish)).onClick.Invoke(); yield return 0.6f;
        Save.Data.chemCoins = 77; string mine = Save.SavePath;
        DevTests.Open(); yield return 0.4f; foreach (var _ in Phone("dev-tab")) yield return 0.1f;
        foreach (var test in DevTests.All)
        {
            if (!LabUI.AnyOpen) { DevTests.Open(); yield return 0.3f; }
            Named(test.Name).onClick.Invoke(); yield return 2.2f;
            // A busy computer may load longer than that: wait for the arrival, and write down how late it was.
            if (Game.Areas.Current != test.Room) { float from = UnityEngine.Time.realtimeSinceStartup; foreach (var wait in Until(test.Name + " is reached", () => Game != null && Game.Areas.Current == test.Room, 10)) yield return wait; Note($"{test.Name} came {UnityEngine.Time.realtimeSinceStartup - from:0.0} s late"); yield return 0.8f; }
            Ensure(ConnectedLab.Testing && Save.SavePath != mine && Game.Areas.Current == test.Room, test.Name + " is in " + Game.Areas.Current);
            Ensure(!LabUI.AnyOpen, test.Name + " opens onto nothing in the way"); int at = System.Array.IndexOf(DevTests.All, test);
            foreach (var _ in Phone("dev-" + at)) yield return 0.1f;
            Ensure(test.Room == Bedroom.Area || TouchControls.Instance.Action != null, test.Name + " has something to use"); Note(test.Name + ": " + Save.Data.chemCoins + " " + Pointer.Instance?.Text);
        }
        DevTests.Leave(); yield return 1.5f; Ensure(!ConnectedLab.Testing && Save.SavePath == mine && Save.Data.chemCoins == 77 && Lab.workshop.planter == 0 && Lab.workshop.rooms == 1, "Back in the player's own game, as it was"); Note("done");
    }
}
