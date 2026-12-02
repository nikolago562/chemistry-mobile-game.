using ChemistryGame;
using UnityEditor;

/// <summary>Explicit, off-by-default switch for the 10,000-coin fresh start on every Play.</summary>
public static class DevPlaytestMenu
{
    private const string Path = "Chemistry Lab/Dev playtest mode (fresh start + 10k coins)";

    [MenuItem(Path)]
    private static void Toggle() => EditorPrefs.SetBool(GameSaveManager.DevPlaytestKey, !EditorPrefs.GetBool(GameSaveManager.DevPlaytestKey, false));

    [MenuItem(Path, true)]
    private static bool Check()
    {
        Menu.SetChecked(Path, EditorPrefs.GetBool(GameSaveManager.DevPlaytestKey, false));
        return true;
    }
}
