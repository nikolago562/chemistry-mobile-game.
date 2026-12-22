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

    private const string TrialPath = "Chemistry Lab/Connected lab trial";

    [MenuItem(TrialPath)]
    private static void Trial() { if (ConnectedLab.Active) ConnectedLab.Leave(); else ConnectedLab.Enter(); }

    [MenuItem(TrialPath, true)]
    private static bool CanTrial()
    {
        Menu.SetChecked(TrialPath, ConnectedLab.Active);
        return EditorApplication.isPlaying && LabUI.Root != null;
    }
}
