using ChemistryGame;
using UnityEditor;

/// <summary>Opens the reaction workbench prototype in Play mode, apart from the opening.</summary>
public static class WorkbenchMenu
{
    private const string Path = "Chemistry Lab/Reaction workbench prototype";

    [MenuItem(Path)]
    private static void Open() => ReactionWorkbench.Open();

    [MenuItem(Path, true)]
    private static bool CanOpen() => EditorApplication.isPlaying && LabUI.Root != null;
}
