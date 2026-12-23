using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>HANDOFF Phase 3.4: every salt-game bench, a dialogue, a prompt, a request card and the plan chooser at phone size, with no words cut off.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check bench backdrops and frames")]
    public static void RunFrames() => Run(folder => Record("frames", FramesRoute(folder), folder));

    /// <summary>Captures the screen and reads it: everything written in a frame fits it.</summary>
    private static IEnumerable<float> Framed(string name)
    {
        yield return 0.6f;
        foreach (var text in LabUI.Root.GetComponentsInChildren<TMP_Text>())
            Ensure(!text.isTextTruncated && (text.overflowMode != TextOverflowModes.Ellipsis || !text.isTextOverflowing), "\"" + text.text + "\" is cut off on " + name);
        foreach (var _ in Phone("frames-" + name)) yield return 0.2f;
    }

    private static IEnumerable<float> FramesRoute(string folder)
    {
        GameSaveManager.TestDirectory = Path.Combine(folder, "frames"); Relaunch(); yield return 1.6f;
        Start("a new player"); Ensure(Game.Dialogue.IsOpen, "The teacher greets a new player");
        for (int i = 0; i < 12 && Game.Dialogue.Choices.Count == 0; i++) { Game.Dialogue.Advance(); yield return 0.05f; }
        foreach (var wait in Framed("dialogue")) yield return wait; Game.Dialogue.End(); yield return 0.3f;
        foreach (var wait in Framed("prompt")) yield return wait;
        Lab.walked = true; Lab.PlacePaper(); Lab.PlaceBeaker(); Lab.PourSample(); Run(Lab, 7);
        var salt = SaltBench.Open(true); foreach (var wait in Framed("filter")) yield return wait; salt.Close(); yield return 0.4f;

        Start("a returning player"); string profile = Path.Combine(folder, "frames-old"); Directory.CreateDirectory(Path.Combine(profile, ConnectedLab.Folder));
        File.Copy(Fixture, Path.Combine(profile, ConnectedLab.Folder, "chem-lab.json"), true);
        GameSaveManager.TestDirectory = profile; Relaunch(); yield return 1.6f;
        salt = SaltBench.Open(true); foreach (var wait in Framed("filter-line")) yield return wait; salt.Close(); yield return 0.4f;
        salt = SaltBench.Open(false); foreach (var wait in Framed("crystals")) yield return wait; salt.Close(); yield return 0.4f;
        var lamp = LampBench.Open(); foreach (var wait in Framed("lamp")) yield return wait; lamp.Close(); yield return 0.4f;
        Lab.school.ink.strip = new InkStrip { left = 0, right = 1, front = SaltInk.Mark };
        var ink = InkBench.Open(true); foreach (var wait in Framed("ink")) yield return wait; ink.Close(); yield return 0.4f;
        var valve = ValveBench.Open(null); foreach (var wait in Framed("valve")) yield return wait; valve.Close(); yield return 0.4f;
        var light = SampleBench.Open(_ => { }); foreach (var wait in Framed("samples")) yield return wait; light.Close(); yield return 0.4f;

        Start("cards");
        CompletionCard.Request("ანას მელნები", "იპოვე ნიმუშის წყვილი\nანას მაგიდასთან", BenchArt.Beaker, "<b>მელნების მაგიდა შენს ლაბორატორიაში</b>\nახალ მელნებს შინ შეადარებ.", LabIcons.Get(LabIcon.Star), "დავეხმარები", () => { }, "მერე", () => { });
        foreach (var wait in Framed("request")) yield return wait; LabUI.CloseTop(); yield return 0.4f;
        Lab.plan.Pin(SaltPlan.Offers(Lab)[0].kind, Lab); yield return 0.3f;
        foreach (var wait in Framed("world")) yield return wait;
        GameObject.Find("ჩემი გეგმა").GetComponent<Button>().onClick.Invoke(); foreach (var wait in Framed("plans")) yield return wait; LabUI.CloseTop(); yield return 0.4f;
        // The four states of a button, side by side: normal, held, chosen, unavailable.
        var states = LabUI.Window("ღილაკები", 960, 420); var row = LabUI.Row(states.Body, "ღილაკები", 16); var keys = new List<Button>();
        foreach (string word in new[] { "ჩვეულებრივი", "დაჭერილი", "არჩეული", "მიუწვდომელი" })
        { var key = LabUI.Secondary(row.transform, word, () => { }, UiTokens.Primary); key.GetComponent<Image>().color = UiTokens.Paper; BenchScene.Ink(key, UiTokens.Minimum, UiTokens.Label); keys.Add(key); }
        keys[2].GetComponent<Image>().color = UiTokens.Brass; LabUI.Pick(keys[2], true); LabUI.Lock(keys[3], true, "ჯერ არა"); yield return 0.3f;
        var touch = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
        UnityEngine.EventSystems.ExecuteEvents.Execute(keys[1].gameObject, touch, UnityEngine.EventSystems.ExecuteEvents.pointerDownHandler);
        foreach (var wait in Framed("buttons")) yield return wait;
        var up = keys[0].image.overrideSprite;
        Ensure(keys[1].image.overrideSprite != up && keys[2].image.overrideSprite != up && keys[3].image.overrideSprite != up && keys[2].image.overrideSprite != keys[1].image.overrideSprite, "Held, chosen and unavailable buttons have their own shapes");
        UnityEngine.EventSystems.ExecuteEvents.Execute(keys[1].gameObject, touch, UnityEngine.EventSystems.ExecuteEvents.pointerUpHandler); yield return 0.2f;
        Ensure(keys[1].image.overrideSprite == up, "A released button rises again"); LabUI.CloseTop();
        Note("done");
    }
}
