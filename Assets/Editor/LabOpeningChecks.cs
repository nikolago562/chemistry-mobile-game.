using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using ChemistryGame;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Walks the lab-first opening from a fresh save through the campaign and free play.
/// Batch mode: -executeMethod LabOpeningChecks.Run (Editor closed). Result in Logs/opening-checks-result.txt.
/// </summary>
public static class LabOpeningChecks
{
    private static LabGame game;
    private static EnterPlayModeOptions previousOptions;
    private static string previousDirectory;
    private static readonly List<string> errors = new List<string>();
    private static readonly List<string> log = new List<string>();
    private static double started, beatSince, nextStep, mixedAt;
    private static int beat, maxOverlays;
    private static readonly Queue<string[]> mixes = new Queue<string[]>();
    private static readonly Kit[] HeroKits = { Kits.Atoms, Kits.Molecules, Kits.Potions, Kits.Solutions, LabKits.Analysis };
    // Hydrogen atom, H₂, violet cabbage potion, salt water, sodium flame (the old suite's recipes).
    private static readonly int[][] HeroRecipes = { new[] { 1, 0, 1 }, new[] { 2, 0, 0, 0, 0, 0 }, new[] { 0, 0, 1 }, new[] { 1, 2, 0, 0, 0 }, new[] { 1, 0, 0, 0, 0, 0, 1 } };
    private static int kitIndex, page;
    private static bool pagesDone, foldsDone;
    private static bool kitBuilt;
    private static bool dreamChecked, shelfArranged, projectLinkChecked, mixedThisOpen, sawHallway, heatDone, cardShot, discoveryShot, workbenchDone;
    private static int workbenchStep, moveInStep, problemStep, problemCoins;
    private static bool machineRang, replayChecked, invited;
    private static bool foamInput, foamPeak, foamTap, foamOnly;
    private static bool evidenceReopened, evidenceRetried, evidenceExhibitChecked;
    private static double foamAt;
    private const double BeatTimeout = 150, Step = 0.3;
    // Force-kill points for LabDeviceChecks: the save on disk every few seconds is exactly what a killed game resumes from.
    public const string ResumeDirectory = "Logs/resume";
    private static int resumeIndex;
    private static double nextResume;

    public static void Run()
    {
        if (EditorApplication.isPlaying) throw new Exception("Stop Play mode first.");
        GameSaveManager.DevOverride = false; // the real economy: no 10k dev coins
        ConnectedLab.ForceDemo = true; // new players start in the connected lab; this checks the campaign
        errors.Clear(); log.Clear(); mixes.Clear(); smallText.Clear(); newSmallText.Clear(); trace.Clear(); tGoal = tPage = tCard = tToast = null;
        foamInput = foamPeak = false;
        evidenceReopened = evidenceRetried = evidenceExhibitChecked = false;
        foamAt = 0;
        var launchArgs = Environment.GetCommandLineArgs();
        foamTap = launchArgs.Contains("-foamTapOnly");
        foamOnly = foamTap || launchArgs.Contains("-foamDragOnly");
        beat = 0; roomStep = 0; roomsDone = false; shot = null; loggedChapter = 0; coinLog.Clear(); maxOverlays = 0; kitIndex = 0; kitBuilt = false; page = 0; pagesDone = foldsDone = false; dreamChecked = shelfArranged = projectLinkChecked = mixedThisOpen = sawHallway = heatDone = cardShot = discoveryShot = workbenchDone = false; workbenchStep = 0; moveInStep = 0; problemStep = 0; machineRang = replayChecked = invited = false;
        previousOptions = EditorSettings.enterPlayModeOptions;
        previousDirectory = GameSaveManager.TestDirectory;
        EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;
        GameSaveManager.TestDirectory = Path.GetFullPath("Logs/opening-qa-profile");
        Directory.CreateDirectory(GameSaveManager.TestDirectory);
        foreach (var file in Directory.GetFiles(GameSaveManager.TestDirectory)) File.Delete(file);
        if (Directory.Exists(ResumeDirectory)) Directory.Delete(ResumeDirectory, true);
        Directory.CreateDirectory(ResumeDirectory);
        resumeIndex = 0; nextResume = 0;
        EditorSceneManager.OpenScene("Assets/Scenes/MainLab.unity");
        Application.logMessageReceived += Observe;
        EditorApplication.update += Tick;
        started = beatSince = nextStep = EditorApplication.timeSinceStartup + 1.5;
        EditorApplication.isPlaying = true;
    }

    private static void Observe(string message, string stack, LogType type)
    {
        if ((type == LogType.Exception || type == LogType.Error) && !stack.Contains("UnityEditor.Search") && !message.Contains("FMOD") && !message.Contains("d3d12"))
            errors.Add(message + "\n" + stack);
    }

    private static void Tick()
    {
        double now = EditorApplication.timeSinceStartup;
        if (!EditorApplication.isPlaying || now < nextStep) return;
        nextStep = now + Step;
        try { Drive(now); }
        catch (Exception e) { Finish(e.ToString()); }
    }

    private static void Ensure(bool ok, string message) { if (!ok) throw new Exception(message); }
    private static GameSaveData Data => GameSaveManager.Instance.Data;

    private static void Drive(double now)
    {
        if (game == null) { game = UnityEngine.Object.FindAnyObjectByType<LabGame>(); Ensure(game != null && Opening.Instance != null, "Lab scene with the opening"); }
        Ensure(errors.Count == 0, "Runtime errors at beat " + beat + ": " + string.Join("\n", errors));

        if (now >= nextResume && File.Exists(GameSaveManager.Instance.SavePath))
        {
            nextResume = now + 6;
            File.Copy(GameSaveManager.Instance.SavePath, Path.Combine(ResumeDirectory, (resumeIndex++).ToString("000") + ".json"), true);
        }
        if (Opening.Beat != beat)
        {
            log.Add($"beat {beat} → {Opening.Beat} after {now - beatSince:0.0}s, coins {Data.chemCoins}, banner \"{GoalBanner.Instance?.Goal}\" / \"{GoalBanner.Instance?.Step}\"");
            beat = Opening.Beat; beatSince = now;
            Snapshot("opening-" + beat.ToString("00"));
        }
        Trace(now);
        Ensure(now - beatSince < BeatTimeout, "Stuck at beat " + beat + "; windows: " + string.Join(", ", UnityEngine.Object.FindObjectsByType<LabWindow>(FindObjectsSortMode.None).Select(w => w.name))
            + "; dialogue " + game.Dialogue.IsOpen + " \"" + game.Dialogue.Page + "\"; bench " + game.Bench.IsOpen + "; card " + CompletionCard.IsOpen
            + "; player " + game.player.transform.position + " teacher " + game.Dialogue.Teacher.transform.position + " in area " + game.Areas.InArea + "\n" + string.Join("\n", log));

        // The dialogue sheet is a LabWindow too, so this counts every overlay once; a closing window only fades out.
        var closing = typeof(LabWindow).GetField("closing", BindingFlags.Instance | BindingFlags.NonPublic);
        var open = UnityEngine.Object.FindObjectsByType<LabWindow>(FindObjectsSortMode.None).Where(w => !(bool)closing.GetValue(w)).Select(w => w.name).ToList();
        if (game.Bench.FullScreen) open.Remove("შერევის მაგიდა"); // the full-screen bench is the scene, not an overlay
        if (game.Tables.FullScreen) open.Remove(game.Tables.Current.Title);
        Ensure(open.Count <= 1, "One overlay at a time at beat " + beat + ": " + string.Join(" + ", open));
        maxOverlays = Mathf.Max(maxOverlays, open.Count);
        ScanText();

        // Mysteries and question rounds can open after the opening too: answer them before the post-opening steps.
        if (Opening.Instance.Stage.InvestigationOpen && !game.Dialogue.IsOpen) { Investigate(Opening.Instance.Stage); return; }
        if (QuizScreen.IsOpen && !game.Dialogue.IsOpen) { DriveQuiz(); return; }
        if (beat == Opening.Beats.Done && Opening.Instance != null && !game.Dialogue.IsOpen && !CompletionCard.IsOpen) { Done(); return; }

        // Whatever is on screen first, the way a player taps through it.
        if (game.Dialogue.IsOpen) { if (game.Dialogue.Choices.Count > 0) game.Dialogue.Choices[0].onClick.Invoke(); else game.Dialogue.Advance(); return; }
        if (game.Profile.IsOpen)
        {
            if (!cardShot) { cardShot = true; game.Profile.HairStyle = 2; game.Profile.SelectAppearance(1, 2, 0); Snapshot("opening-idcard"); return; }
            Ensure(game.Profile.Confirm(), "The ID card prints");
            Ensure(Data.hairStyle == 2, "The hair style is saved");
            return;
        }
        var stage = Opening.Instance.Stage;
        if (stage.InvestigationOpen) { Investigate(stage); return; }
        if (QuizScreen.IsOpen) { DriveQuiz(); return; }
        if (CompletionCard.IsOpen && game.Bench.FullScreen && !discoveryShot) { discoveryShot = true; Snapshot("opening-discovery"); }
        if (CompletionCard.IsOpen && CompletionCard.Title == "ახალი წოდება!" && !rankShot) { rankShot = true; Snapshot("rank-flip"); nextStep = now + 2; return; }
        if (CompletionCard.IsOpen && CompletionCard.Title == Opening.InvitationTitle && !invited)
        {
            // One invitation after Nika's thanks: the lit lamp is offered; this run keeps experimenting and brings the acid test instead.
            Ensure(Opening.LampReady && Chapters.Count == 1, "The invitation offers the lit lamp beside the machine");
            Snapshot("opening-invitation");
            Press(LastActive("არჩევანი").GetComponentsInChildren<Button>()[1]); // "ჯერ კიდევ ვცდი"
            invited = true; return;
        }
        if (CompletionCard.IsOpen) { Press(LastActive("არჩევანი").GetComponentInChildren<Button>()); return; }
        var machine = ReactionWorkbench.Current;
        if (machine != null && beat == Opening.Beats.Demo) { DriveMoveIn(machine, now); return; }
        if (machine != null && machine.Problem) { DriveProblem(machine); return; }
        var bench = game.Bench;
        if (bench.IsOpen)
        {
            if (beat == Opening.Beats.Demo) DriveFoam(bench);
            else MixNext(bench);
            return;
        }
        mixedThisOpen = false;

        switch (beat)
        {
            case Opening.Beats.Classroom:
                throw new Exception("A fresh profile must start in its own lab.");
            case Opening.Beats.Demo:
                Ensure(Opening.FirstLabDemo && game.Personal.Inside, "The first experiment starts in the personal lab");
                Ensure(Missions.Target == stage.BenchPoint, "The workbench is the first goal");
                if (LabUI.AnyOpen) break;
                if (!dreamChecked)
                {
                    UseOpeningProp("[E] ოცნების დაფა");
                    Ensure(LastActive("კრისტალის ნათურა") != null, "The move-in board previews a future lab project");
                    Snapshot("opening-dream-board");
                    LabUI.CloseTop();
                    dreamChecked = true;
                }
                else if (Opening.MachineFirst)
                {
                    Ensure(moveInStep == 1 && !Missions.Flag("first_machine_built"), "Leaving the board early keeps move-in day on the machine");
                    UseOpeningProp("[E] რეაქციის მანქანა");
                    Ensure(ReactionWorkbench.Current != null && ReactionWorkbench.Current.MoveIn, "The workbench reopens the move-in board");
                    moveInStep = 2;
                }
                else UseOpeningProp("[E] შერევის მაგიდა");
                break;
            case Opening.Beats.ToLab:
            case Opening.Beats.IdCard:
                throw new Exception("The fresh opening must stay in the lab without opening a required ID form.");
            case Opening.Beats.Goal when Opening.MachineFirst:
                Ensure(machineRang && Data.chemCoins == 25 && game.Personal.Inside, "The bell pays the single opening reward in the lab");
                Ensure(Data.ownedLabItems.Contains(Opening.FirstMachine) && Data.labPlacements.Any(p => p.itemID == Opening.FirstMachine), "The first machine stands in the lab");
                break;
            case Opening.Beats.Goal:
                Ensure(foamPeak && Data.chemCoins == 25 && game.Personal.Inside, "Foam reaches the rim before the single discovery reward in the lab");
                if (!Opening.FirstShelfVisit || LabUI.AnyOpen) break;
                Ensure(Chapters.Count == 0 && Missions.Target == stage.ShelfPoint, "The shelf is the goal before the exhibition begins");
                UseOpeningProp("[E] აღმოჩენების თარო");
                Snapshot("opening-first-shelf");
                Press(LastActive("ქაფი მარჯვნივ დადგი").GetComponent<Button>());
                Ensure(Missions.Flag("foam_on_right"), "The shelf saves the placement choice");
                shelfArranged = true;
                break;
            case Opening.Beats.Mixing:
                if (LabUI.AnyOpen || Chapters.Count >= 2) break;
                Ensure((Opening.MachineFirst || shelfArranged) && Chapters.Pinned(Opening.FirstExhibit), "The first exhibit is the machine (or, on the older route, the foam after the shelf visit)");
                if (Opening.LampPending)
                {
                    // Nika asks first (no hearts needed); then the machine in the room opens her lamp.
                    if (!Missions.Flag("lamp_asked") || LabUI.AnyOpen) break;
                    Ensure(Missions.Target != null && GoalBanner.Instance.Step.Contains("ნიკას ნათურა"), "Nika's dark lamp is the one objective after the lab reveal");
                    PersonalDecor.Use(game, Opening.FirstMachine);
                    Ensure(ReactionWorkbench.Current != null && ReactionWorkbench.Current.Problem, "The machine in the lab opens Nika's lamp");
                    break;
                }
                if (Opening.MachineFirst && !replayChecked)
                {
                    // The machine in the room replays the boards and pays nothing more.
                    int coins = Data.chemCoins;
                    PersonalDecor.Use(game, Opening.FirstMachine);
                    Ensure(ReactionWorkbench.Current != null && !ReactionWorkbench.Current.MoveIn && !ReactionWorkbench.Current.Problem, "After the lamp, the machine in the lab opens the workbench boards");
                    LabUI.CloseTop();
                    Ensure(Data.chemCoins == coins, "Replaying the machine pays nothing");
                    replayChecked = true;
                    break;
                }
                if (foamOnly) { Finish(null); return; }
                if (!cardShot)
                {
                    UseOpeningProp("[E] ოცნების დაფა");
                    Press(LastActive("ჩემი ბარათი").GetComponent<Button>());
                    Press(LastActive("შეცვლა").GetComponent<Button>());
                }
                else if (Opening.MachineFirst)
                {
                    // Keep experimenting: the teacher's optional acid test becomes the second exhibit; no new reaction or shelf pick is required.
                    if (!invited || Chapters.Pinned(Opening.AcidTest)) break;
                    Ensure(Opening.LampReady && GoalBanner.Instance.Step.Contains("რას წაიღებ"), "After the invitation, one objective: choose what to show");
                    UseOpeningProp("[E] გამოიკვლიე უცნობი ნიმუშები");
                }
                else if (LabProgress.Owns(Mixing.Key("vinegar", "soda")))
                {
                    Ensure(Missions.Guide() == stage.ShelfPoint, "The guide points to the shelf after the first free discovery");
                    UseOpeningProp("[E] აღმოჩენების თარო");
                    var result = Mixing.Find("vinegar", "soda");
                    Press(LastActive(result.Title + " • " + Mixing.SignName(result.Sign)).GetComponent<Button>());
                    Ensure(Chapters.Pinned(result.ID), "The player's chosen reaction becomes the second exhibit");
                    Ensure(Data.tools.Count == 0, "A tool purchase is unnecessary for exhibit progress");
                }
                else
                {
                    Ensure(MixBenchUI.JarToTry() != null, "A stuck player has a jar to try");
                    mixes.Enqueue(new[] { "vinegar", "soda" });
                    bench.Open();
                }
                break;
            case Opening.Beats.Shop:
            case Opening.Beats.Ana:
                throw new Exception("The fresh opening should skip the old waiting beats.");
            case Opening.Beats.Investigation:
                if (!LabUI.AnyOpen) UseOpeningProp("[E] გამოიკვლიე უცნობი ნიმუშები");
                break;
        }
    }

    private static void UseOpeningProp(string prompt)
    {
        var prop = UnityEngine.Object.FindObjectsByType<WorldInteractable>(FindObjectsSortMode.None)
            .First(item => item.PromptText() == prompt && (item.Available?.Invoke() ?? true));
        prop.Use();
    }

    // The redesign's windows (05 §2: 18 ref-px minimum, auto-size only down to 18). Old windows only warn until Phase 5.
    private static readonly string[] NewWindows = { "შეკვეთის დაფა", "რომელი სითხეა მჟავა?", "შერევის მაგიდა" };
    private static readonly SortedSet<string> smallText = new SortedSet<string>(), newSmallText = new SortedSet<string>();

    private static void ScanText()
    {
        var hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        var strict = new List<Transform> { ((Component)typeof(GameHUD).GetField("toastCard", hidden).GetValue(game.HUD)).transform };
        if (GoalBanner.Instance != null) strict.Add(GoalBanner.Instance.transform);
        var sheet = (LabWindow)typeof(TeacherDialogueUI).GetField("window", hidden).GetValue(game.Dialogue);
        if (sheet != null) strict.Add(sheet.transform);
        foreach (var w in UnityEngine.Object.FindObjectsByType<LabWindow>(FindObjectsSortMode.None))
            if (NewWindows.Contains(w.name) || w.GetComponentsInChildren<RectTransform>().Any(t => t.name == "არჩევანი")) strict.Add(w.transform); // a completion card
        foreach (var text in LabUI.Root.GetComponentsInChildren<TMP_Text>())
        {
            if (string.IsNullOrWhiteSpace(text.text)) continue;
            // Rendered size: deliberate inner scaling counts (the 1.5× reaction strip), a window's pop-in does not.
            var reference = text.GetComponentInParent<LabWindow>() is LabWindow w ? (Transform)w.Card
                : text.GetComponentInParent<GoalBanner>() is GoalBanner banner ? banner.transform : LabUI.Root; // the banner's idle pulse is motion, not size
            float scale = text.transform.lossyScale.y / Mathf.Max(0.0001f, reference.lossyScale.y);
            float size = (text.enableAutoSizing ? Mathf.Min(text.fontSize, text.fontSizeMin) : text.fontSize) * scale;
            if (size >= UiTokens.Minimum - 0.01f || size < 1) continue; // under 1 px it is still popping in, unseen
            string where = string.Join("/", text.GetComponentsInParent<Transform>().Reverse().Skip(1).Take(3).Select(t => t.name));
            string line = $"{size:0} px \"{Clip(text.text)}\" in {where}";
            // Phase 5: the 18 ref-px minimum holds on every screen, old windows included.
            newSmallText.Add("beat " + beat + ": " + line);
        }
        ScanLayout();
    }

    /// <summary>05 §2–3 on every screen visited: buttons ≥ 72 tall to the touch, one accent, no old banner, a ≤ 40% dim, a ≤ 180 dialogue sheet.</summary>
    private static void ScanLayout()
    {
        var closing = typeof(LabWindow).GetField("closing", BindingFlags.Instance | BindingFlags.NonPublic);
        foreach (var w in UnityEngine.Object.FindObjectsByType<LabWindow>(FindObjectsSortMode.None))
        {
            if ((bool)closing.GetValue(w)) continue;
            if (Time.unscaledTime - (float)typeof(LabWindow).GetField("opened", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(w) < 0.5f) continue; // still entering
            string at = "beat " + beat + " in " + w.name + ": ";
            var dim = w.GetComponent<Image>().color.a;
            if (dim > 0.41f) newSmallText.Add(at + $"backdrop {dim:0.00} > 0.40");
            foreach (var img in w.GetComponentsInChildren<Image>())
                if (img.name == "სათაური" && img.color == LabUI.Green) newSmallText.Add(at + "old green banner");
            int accents = 0;
            foreach (var b in w.GetComponentsInChildren<Button>())
            {
                var image = b.GetComponent<Image>();
                if (image != null && image.color == UiTokens.Accent) accents++;
                var label = b.GetComponentInChildren<TMP_Text>();
                if (label == null || string.IsNullOrWhiteSpace(label.text) || b.GetComponentInParent<ScrollRect>() != null && b.transform.parent.name == "ხილული არე") continue;
                float scale = b.transform.lossyScale.y / Mathf.Max(0.0001f, w.Card.lossyScale.y);
                float pad = image != null ? -(image.raycastPadding.y + image.raycastPadding.w) : 0;
                float reach = (((RectTransform)b.transform).rect.height + pad) * scale;
                if (reach < UiTokens.Secondary - 0.5f) newSmallText.Add(at + $"button \"{Clip(label.text)}\" reaches {reach:0} < 72");
            }
            if (accents > 1) newSmallText.Add(at + accents + " accent buttons");
        }
        var sheet = (LabWindow)typeof(TeacherDialogueUI).GetField("window", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(game.Dialogue);
        if (sheet != null && sheet.Card.rect.height > 180.5f) newSmallText.Add("beat " + beat + $": dialogue sheet {sheet.Card.rect.height:0} > 180");
    }

    private static string Clip(string text) { text = text.Replace("\n", " "); return text.Length > 30 ? text.Substring(0, 30) + "…" : text; }

    /// <summary>Move-in day on the machine: the board is the first screen; leave early, come back, ring, keep it.</summary>
    private static void DriveMoveIn(ReactionWorkbench machine, double now)
    {
        switch (moveInStep)
        {
            case 0:
                if (machine.OpenSeconds < 0.5f) return; // let the push-in and the first layout settle before the capture
                Ensure(machine.MoveIn && now - beatSince < 5, "The machine is the first screen of a fresh profile");
                Snapshot("opening-machine-first");
                LabUI.CloseTop(); moveInStep = 1; return; // leave before the first drop
            case 2:
                if (!machine.Running || machine.CupX > -380) return;
                Tap(machine, machine.CupX + 40); moveInStep = 3; return;
            case 3:
                if (!machine.WaitingForRetry) return;
                Snapshot("opening-machine-bell"); moveInStep = 4; return;
            case 4:
                Ensure(machine.Rings == 1 && Missions.Flag("first_machine_built") && Data.chemCoins == 25, "The bell pays the opening reward once");
                Ensure(Data.ownedLabItems.Contains(Opening.FirstMachine) && Missions.Flag("first_foam_shelf_seen") && File.ReadAllText(GameSaveManager.Instance.SavePath).Contains(Opening.FirstMachine),
                    "The bell saves the machine with its reward, before the player leaves the board");
                machine.NextBoard(); // "ლაბორატორიაში დადგმა"
                machineRang = true; moveInStep = 5; return;
        }
    }

    private static void DriveFoam(MixBenchUI bench)
    {
        if (foamInput)
        {
            if (!LabProgress.Owns(Opening.Foam)) return;
            Ensure(!CompletionCard.IsOpen, "The discovery card leaves the reaction visible");
            if (foamPeak || !bench.Feedback.StartsWith("ქაფი ამოვიდა")) return;
            var now = EditorApplication.timeSinceStartup;
            if (foamAt == 0) foamAt = now;
            if (now - foamAt < 0.32) return;
            foamPeak = true;
            Snapshot("opening-foam-overflow");
            log.Add("Foam overflow was visible before the reward after a " + (foamTap ? "tap" : "drag"));
            return;
        }
        if (bench.DemoEffectPlaying) return;
        if (bench.Picked.Count == 0)
        {
            Press(bench.Spot("peroxide").GetComponent<Button>());
            Ensure(bench.Picked.SequenceEqual(new[] { "peroxide" }) && bench.DemoEffectPlaying, "The player starts the first pour");
            return;
        }
        Ensure(bench.Guessed == null && bench.Picked.Count == 1, "The first experiment asks only for the two pours");
        var jar = bench.Spot("yeast");
        Ensure(jar != null, "The yeast jar is available after the player's first pour");
        if (foamTap) Press(jar.GetComponent<Button>());
        else
        {
            Canvas.ForceUpdateCanvases();
            var mouth = (RectTransform)typeof(MixBenchUI).GetField("pourTarget", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(bench);
            var pointer = new PointerEventData(EventSystem.current)
            {
                pressPosition = RectTransformUtility.WorldToScreenPoint(null, jar.position),
                position = RectTransformUtility.WorldToScreenPoint(null, mouth.position)
            };
            ExecuteEvents.Execute(jar.gameObject, pointer, ExecuteEvents.beginDragHandler);
            ExecuteEvents.Execute(jar.gameObject, pointer, ExecuteEvents.endDragHandler);
        }
        Ensure(bench.Picked.Count == 2 && bench.DemoEffectPlaying, "The input starts the second pour");
        Ensure(!LabProgress.Owns(Opening.Foam), "The reaction waits for the pour to reach the flask");
        foamInput = true;
    }

    /// <summary>The workbench prototype: the hint for an idle player, a miss, a hit through real pointer events, and the relaxed pace.</summary>
    private static void DriveWorkbench()
    {
        var bench = ReactionWorkbench.Current;
        if (bench == null)
        {
            Ensure(workbenchStep == 0, "The workbench stayed open through its check");
            ReactionWorkbench.Open(); workbenchStep = 1; return;
        }
        switch (workbenchStep)
        {
            case 1: // an idle player gets one gesture hint
                if (!bench.Hinted) return;
                Ensure(bench.Rings == 0 && bench.Misses == 0, "Nothing happens before the first input");
                workbenchStep = 2; return;
            case 2: // a miss: well behind the cup
                if (bench.CupX < -340) return;
                bench.Aim(bench.CupX - 170); bench.Release(); workbenchStep = 3; return;
            case 3:
                if (bench.Misses == 0) return;
                Ensure(bench.Hits == 0 && !bench.Fizzing, "A missed drop leaves the cup flat");
                workbenchStep = 4; return;
            case 4: // the flat cup goes to the tray and comes round again; then a hit by touch, leading the cup
                if (bench.WaitingForRetry) { Ensure(false, "A flat cup never rings the bell"); return; }
                if (!bench.Running || bench.CupX > -380) return;
                Tap(bench, bench.CupX + 40); workbenchStep = 5; return; // the drop falls ~0.4 s: lead the cup
            case 5:
                if (!bench.WaitingForRetry) return;
                Ensure(bench.Hits >= 1 && bench.Rings == 1 && bench.GateUp, "A hit fizzes, lifts the piston, flips the gate and rings the bell");
                Snapshot("workbench-bell");
                log.Add($"Workbench: first input {bench.FirstInputSeconds:0.0}s, bell {bench.PayoffSeconds:0.0}s after opening (scripted, includes the hint wait and a missed lap).");
                bench.ToggleRelaxed(); bench.Restart(); workbenchStep = 6; return;
            case 6: // the relaxed pace finishes the board with the same tap
                if (!bench.Running || bench.CupX < -300) return;
                Tap(bench, bench.CupX + 20); workbenchStep = 7; return;
            case 7:
                if (!bench.WaitingForRetry) return;
                Ensure(bench.Rings == 2 && bench.Relaxed, "The relaxed pace completes the board");
                log.Add("Workbench: the miss, the touch hit and the relaxed pace all completed the board.");
                bench.ToggleRelaxed(); bench.NextBoard(); workbenchStep = 8; return;
            case 8: // board 2: water first. It lands, wets the soda and makes no gas.
                Ensure(bench.BoardIndex == 1 && bench.Jar == "water", "Board 2 offers water first and lemon second");
                if (!bench.Running || bench.CupX > -380) return;
                Tap(bench, bench.CupX + 40);
                bench.SelectJar("lemon"); // switched while the water drop falls: the drop stays water
                workbenchStep = 9; return;
            case 9: // the wet cup goes round; then lemon juice
                if (bench.WaitingForRetry) { Ensure(false, "Water on soda never rings the bell"); return; }
                if (bench.Wets == 0 || !bench.Running || bench.CupX > -380) return;
                bench.SelectJar("lemon");
                Tap(bench, bench.CupX + 40); workbenchStep = 10; return;
            case 10:
                if (!bench.WaitingForRetry) return;
                Ensure(bench.Rings == 3 && bench.Wets == 1, "Lemon juice rings the bell where water only wet the soda");
                Snapshot("workbench-board-2");
                bench.NextBoard(); workbenchStep = 11; return;
            case 11: // board 3: chalk starts slowly; a late dose has the right effect too late for the gate
                Ensure(bench.BoardIndex == 2 && bench.Jar == "vinegar", "Board 3 rides chalk with vinegar loaded");
                if (!bench.Running || bench.CupX < 0) return;
                Tap(bench, bench.CupX + 40); workbenchStep = 12; return;
            case 12:
                if (bench.WaitingForRetry) { Ensure(false, "A late dose on chalk never rings the bell"); return; }
                if (bench.Late == 0 || !bench.Running || bench.CupX > -380) return;
                Tap(bench, bench.CupX + 40); workbenchStep = 13; return; // early this time
            case 13:
                if (!bench.WaitingForRetry) return;
                Ensure(bench.Rings == 4 && bench.Late == 1, "An early dose on chalk rings the bell");
                Snapshot("workbench-board-3");
                log.Add("Workbench boards 2–3: water wet the soda without gas, lemon rang; a late dose on chalk was flagged late, an early one rang.");
                LabUI.CloseTop(); workbenchDone = true; return;
        }
    }

    /// <summary>Nika's lamp on the workbench (Phase 5): her copper-on-copper stays dark, a different metal lights the lamp and solves her mystery once.</summary>
    private static void DriveProblem(ReactionWorkbench bench)
    {
        switch (problemStep)
        {
            case 0:
                Ensure(bench.Jar == "copper" && !Mysteries.Get("nika_battery").Solved, "Nika's lamp opens on the workbench with copper loaded");
                if (!bench.Running || bench.CupX > -380) return;
                Tap(bench, bench.CupX + 40); problemStep = 1; return;
            case 1:
                if (bench.WaitingForRetry) { Ensure(false, "Copper on copper never lights the lamp"); return; }
                if (bench.Wets == 0 || !bench.Running || bench.CupX > -380) return;
                Ensure(!Mysteries.Get("nika_battery").Solved, "A dark lamp does not solve the mystery");
                problemCoins = Data.chemCoins;
                bench.SelectJar("zinc");
                Tap(bench, bench.CupX + 40); problemStep = 2; return;
            case 2:
                if (!bench.WaitingForRetry) return;
                Ensure(bench.LampLit && bench.Rings == 1, "Zinc with copper lights Nika's lamp and rings the bell");
                Ensure(Mysteries.Get("nika_battery").Solved && Data.chemCoins == problemCoins + Mysteries.Get("nika_battery").Coins, "The lamp solves Nika's mystery and pays once");
                Ensure(File.ReadAllText(GameSaveManager.Instance.SavePath).Contains("mystery:nika_battery"), "The solved lamp is in the save file");
                Snapshot("problem-nika-lamp");
                log.Add("Nika's lamp on the workbench (beat " + Opening.Beat + "): copper stayed dark, zinc lit the lamp and solved her mystery.");
                bench.NextBoard(); // "მეორე ნათურა"
                problemStep = 3; return;
            case 3: // the second lamp: zinc is in the cup now; zinc again stays dark
                Ensure(bench.Problem && bench.Jar == "zinc", "The second lamp rides zinc, with zinc loaded");
                if (!bench.Running || bench.CupX > -380) return;
                Tap(bench, bench.CupX + 40); problemStep = 4; return;
            case 4:
                if (bench.WaitingForRetry) { Ensure(false, "Zinc on zinc never lights the lamp"); return; }
                if (bench.Wets < 2 || !bench.Running || bench.CupX > -380) return;
                bench.SelectJar("copper");
                Tap(bench, bench.CupX + 40); problemStep = 5; return;
            case 5:
                if (!bench.WaitingForRetry) return;
                Ensure(bench.Rings == 2 && bench.LampLit && Data.chemCoins == problemCoins + Mysteries.Get("nika_battery").Coins, "Copper lights the second lamp, and nothing is paid twice");
                Snapshot("problem-second-lamp");
                log.Add("The second lamp: zinc on zinc stayed dark, copper lit it; no second payout.");
                bench.NextBoard(); // "დასრულება"
                problemStep = 6; return;
        }
    }

    /// <summary>A tap on the workbench board at a board x, sent as real pointer events.</summary>
    private static void Tap(ReactionWorkbench bench, float x)
    {
        var board = bench.BoardRect;
        var canvas = board.GetComponentInParent<Canvas>().rootCanvas;
        var camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        var screen = RectTransformUtility.WorldToScreenPoint(camera, board.TransformPoint(new Vector3(x, 0)));
        var data = new PointerEventData(EventSystem.current) { position = screen }; // an overlay canvas: no event camera
        ExecuteEvents.Execute(board.gameObject, data, ExecuteEvents.pointerDownHandler);
        ExecuteEvents.Execute(board.gameObject, data, ExecuteEvents.pointerUpHandler);
    }

    private static void MixNext(MixBenchUI bench)
    {
        if (mixedThisOpen || mixes.Count == 0)
        {
            if (EditorApplication.timeSinceStartup - mixedAt > 11) bench.Close(); // after the strip and the discovery card
            return;
        }
        if (bench.DemoEffectPlaying) return; // each pour plays out; the second landing starts the reaction
        var pair = mixes.Peek();
        var sign = Mixing.Find(pair[0], pair[1], bench.Heat)?.Sign ?? MixSign.Nothing;
        // Pour, predict (the optional bonus, between the pours), pour: one pour per tick.
        foreach (var id in pair)
        {
            if (bench.Picked.Contains(id)) continue;
            if (bench.Picked.Count == 1) bench.Guess(sign);
            bench.Pick(id);
            Ensure(bench.Picked.Contains(id) && bench.DemoEffectPlaying, "Pouring " + id + " plays out in the flask (got " + string.Join("+", bench.Picked) + ")");
            return;
        }
        mixes.Dequeue();
        mixedThisOpen = true;
        mixedAt = EditorApplication.timeSinceStartup;
        log.Add("mixed " + string.Join("+", pair) + ": " + bench.Feedback.Replace("\n", " "));
        if (pair[0] == "vinegar") Snapshot("opening-bench");
    }

    private static bool varyShot, rankShot;
    private static void Investigate(LabStage stage)
    {
        if (stage.AcidInvestigationOpen) { DriveAcidEvidence(); return; }
        if (stage.Predicted < 0) stage.Predict(0); // a wrong guess first: the check must still be solvable
        else if (!stage.Tested) stage.Test();
        else if (stage.NeedsVary) { if (!varyShot) { varyShot = true; Snapshot("opening-vary"); } else stage.Vary(0); }
        else
        {
            var done = UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).FirstOrDefault(b => b.GetComponentInChildren<TMP_Text>()?.text.StartsWith("ექსპონატად!") == true);
            if (done == null) stage.Conclude(stage.Answer); else Press(done);
        }
    }

    private static void DriveAcidEvidence()
    {
        int mask = Data.acidTestedSamples;
        if (mask == 0)
        {
            Press(LastActive("acid-sample-c").GetComponent<Button>());
            Ensure(Data.acidTestedSamples == 8, "The player can start with an unknown and observe only that sample");
            LabUI.CloseTop();
            GameSaveManager.Instance.Load();
            Ensure(Data.acidTestedSamples == 8, "Reloading the save restores the first observation");
            evidenceReopened = true;
            return;
        }
        Ensure(evidenceReopened && (mask & 8) != 0, "The sample's observation survives closing and reopening the bench");
        if ((mask & 1) == 0)
        {
            Canvas.ForceUpdateCanvases();
            var tool = LastActive("acid-dropper");
            var sample = LastActive("acid-sample-reference");
            var pointer = new PointerEventData(EventSystem.current)
            {
                pressPosition = RectTransformUtility.WorldToScreenPoint(null, tool.position),
                position = RectTransformUtility.WorldToScreenPoint(null, sample.position)
            };
            ExecuteEvents.Execute(tool.gameObject, pointer, ExecuteEvents.beginDragHandler);
            ExecuteEvents.Execute(tool.gameObject, pointer, ExecuteEvents.endDragHandler);
            Ensure(Data.acidTestedSamples == (mask | 1), "Dragging the dropper tests the selected reference only");
            return;
        }
        if ((mask & 4) == 0)
        {
            Press(LastActive("acid-sample-b").GetComponent<Button>());
            Ensure(Data.acidTestedSamples == (mask | 4), "A tap tests the chosen sample without changing the others");
            return;
        }
        if (!evidenceRetried)
        {
            Press(LastActive("acid-conclude").GetComponent<Button>());
            Press(LastActive("acid-sample-c").GetComponent<Button>());
            Press(LastActive("acid-evidence-pink").GetComponent<Button>());
            Ensure(Data.acidTestedSamples == mask && !Chapters.Pinned(Opening.AcidTest), "A wrong conclusion retains observations and earns no exhibit");
            Snapshot("investigation-evidence-comparison");
            Snapshot("investigation-evidence-4x3", 1024, 768, new Rect(0, 0, 1024, 768));
            Snapshot("investigation-evidence-notch", 1560, 720, new Rect(96, 20, 1424, 700));
            log.Add("The evidence controls fit the 4:3 and notched landscape safe areas.");
            evidenceRetried = true;
            return;
        }
        int coins = Data.chemCoins;
        Press(LastActive("acid-sample-b").GetComponent<Button>());
        Press(LastActive("acid-evidence-pink").GetComponent<Button>());
        Ensure(Data.acidEvidenceSampleId == "b" && Data.acidEvidenceReadingId == "pink" && Chapters.Pinned(Opening.AcidTest)
            && Data.chemCoins == coins + Chapters.PinCoins + 20, "The accepted evidence and single exhibit reward are saved together");
        var accepted = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(GameSaveManager.Instance.SavePath));
        Ensure(accepted.acidEvidenceSampleId == "b" && accepted.acidEvidenceReadingId == "pink"
            && accepted.exhibits.Count(id => id == "1:" + Opening.AcidTest) == 1 && accepted.chemCoins == Data.chemCoins,
            "The saved evidence, exhibit, and reward survive loading");
        log.Add("First investigation tested one sample at a time, preserved observations on reopen, retried and saved the evidence.");
    }

    private static void Done()
    {
        var problem = ReactionWorkbench.Current;
        if (problem != null && problem.Problem) { DriveProblem(problem); return; }
        if (game.HUD.Queued > 0) return; // every held toast still gets its turn
        if (loggedChapter == 0)
        {
            Ensure(Data.chapter == 2, "Chapter 2 began (chapter " + Data.chapter + ")");
            Ensure(GoalBanner.Instance != null && GoalBanner.Instance.Goal.Contains("ელემენტების გალერეა"), "Banner shows the elements gallery: \"" + GoalBanner.Instance?.Goal + "\"");
            Ensure(Data.rank >= 1, "Rank 1 after the first exhibition");
            Ensure(Chapters.Pins(1).Count() == Chapters.NeededIn(1), "Chapter 1 has its exhibits (" + Chapters.NeededIn(1) + " on this route)");
            if (Opening.MachineFirst) Ensure(Chapters.Pins(1).SequenceEqual(new[] { Opening.FirstMachine, Opening.AcidTest }), "The first exhibition shows the machine and the result the player chose");
            Ensure(Opening.MachineFirst || Opening.Instance.Stage.ShelfCount >= 2, "The shelf shows the finds; on the machine route mixing is optional (" + Opening.Instance.Stage.ShelfCount + ")");
            Ensure(errors.Count == 0, "Runtime errors: " + string.Join("\n", errors));
        }
        if (!evidenceExhibitChecked)
        {
            UseOpeningProp("[E] გამოკვლევის მტკიცებულება");
            Ensure(LastActive("ნიმუში ბ") != null && LastActive("ცნობილი მჟავა") != null, "The exhibit displays the saved sample beside its reference");
            Snapshot("investigation-evidence-exhibit");
            LabUI.CloseTop();
            var save = GameSaveManager.Instance;
            string completedSave = File.ReadAllText(save.SavePath);
            try
            {
                // Same-version profiles from before the redesign have no evidence fields.
                string legacy = System.Text.RegularExpressions.Regex.Replace(completedSave, ",\"acid(?:TestedSamples|EvidenceSampleId|EvidenceReadingId)\":(?:[0-9]+|\"[^\"]*\")", "");
                File.WriteAllText(save.SavePath, legacy);
                save.Load();
                Ensure(Chapters.Pins(1).Contains(Opening.AcidTest) && Data.acidTestedSamples == 0 && string.IsNullOrEmpty(Data.acidEvidenceSampleId),
                    "A pre-redesign profile retains its earned exhibit without evidence fields");
                UseOpeningProp("[E] გამოკვლევის მტკიცებულება");
                Ensure(LastActive("მჟავის ნიმუში") != null, "An older exhibit opens with its standard label");
                LabUI.CloseTop();
            }
            finally
            {
                File.WriteAllText(save.SavePath, completedSave);
                save.Load();
            }
            log.Add("An older profile retained its earned acid exhibit and could inspect its standard label.");
            evidenceExhibitChecked = true;
            return;
        }
        if (!projectLinkChecked)
        {
            if (!game.Personal.Inside) { game.Personal.Move(false); return; }
            UseOpeningProp("[E] ოცნების დაფა");
            Press(LastActive("კრისტალის გაზრდა").GetComponent<Button>());
            Ensure(LastActive("კვლევების დაფა") != null, "The future project opens from the Dream Board after the fair");
            LabUI.CloseTop();
            game.Personal.Move(true);
            game.Areas.Move("exhibition");
            projectLinkChecked = true;
            return;
        }
        if (!workbenchDone) { DriveWorkbench(); return; }
        if (!heatDone)
        {
            // The burner: buy it, light it on the bench, and heat-only chemistry happens (02 beat 7).
            var bench = game.Bench;
            if (!Data.tools.Contains("burner")) { Snapshot("opening-end"); Ensure(Opening.Instance.Stage.Buy("burner"), "Buying the burner"); return; }
            if (!bench.IsOpen) { mixedThisOpen = false; bench.Open(); return; }
            if (!bench.Heat)
            {
                var heat = (Button)typeof(MixBenchUI).GetField("heatButton", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(bench);
                Ensure(heat != null, "The bench shows the Heat button once the burner is owned");
                Press(heat);
                Ensure(bench.Heat, "Heat lights");
                return;
            }
            if (!mixedThisOpen)
            {
                if (mixes.Count == 0) mixes.Enqueue(new[] { "water", "soda" });
                MixNext(bench);
                return;
            }
            Ensure(LabProgress.Owns("heat:soda+water"), "Heated water + soda is a new discovery: " + bench.Feedback);
            heatDone = true;
            Snapshot("opening-heat");
            return;
        }
        if (game.Bench.IsOpen) { game.Bench.Close(); return; }
        if (kitIndex < HeroKits.Length)
        {
            // Benches 2–6 (04 §4–8) on the full-screen frame: build each one's first find from its recipe.
            var tables = game.Tables;
            var kit = HeroKits[kitIndex];
            var recipe = HeroRecipes[kitIndex];
            var find = kit.Judge(recipe).Find;
            Ensure(find != null, kit.ID + " test recipe finds something");
            if (tables.Current != kit) { tables.Open(kit); Ensure(tables.FullScreen, kit.ID + " opens full screen"); kitBuilt = false; return; }
            if (!kitBuilt)
            {
                if (kit == Kits.Atoms)
                {
                    // A real drag: from the proton's tile to the middle of the stage.
                    var spot = (RectTransform)typeof(KitBenchUI).GetField("stage", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(tables);
                    var e = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current) { pressPosition = tables.PartSpot(0).position, position = spot.position };
                    var tile = tables.PartSpot(0).gameObject;
                    UnityEngine.EventSystems.ExecuteEvents.Execute(tile, e, UnityEngine.EventSystems.ExecuteEvents.beginDragHandler);
                    UnityEngine.EventSystems.ExecuteEvents.Execute(tile, e, UnityEngine.EventSystems.ExecuteEvents.endDragHandler);
                    Ensure(tables.Count(0) == 1, "Dragging a proton onto the stage adds it (" + tables.Count(0) + ")");
                    tables.Clear();
                }
                for (int i = 0; i < recipe.Length; i++) for (int k = 0; k < recipe[i]; k++) tables.Add(i, 1);
                if (kit == Kits.Molecules)
                {
                    tables.JoinAt(0, 1);
                    Ensure(tables.BondCount == 1 && LabProgress.Owns(kit.Key(find)), "Drawing the bond finishes H2");
                }
                var act = (Button)typeof(KitBenchUI).GetField("build", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(tables);
                Ensure(act != null && act.gameObject.activeInHierarchy, kit.ID + " shows its action button");
                tables.Build();
                Ensure(LabProgress.Owns(kit.Key(find)), kit.ID + " builds " + find.ID + ": " + tables.Feedback);
                Snapshot("opening-bench-" + kit.ID);
                kitBuilt = true; mixedAt = EditorApplication.timeSinceStartup;
                return;
            }
            if (EditorApplication.timeSinceStartup - mixedAt < 6) return; // the strip and the discovery card
            LabUI.CloseTop();
            kitIndex++;
            return;
        }
        if (!foldsDone)
        {
            // Folded kits open from their hero bench from chapter 4 (04 §1).
            if (LabUI.AnyOpen) { LabUI.CloseTop(); return; }
            int chapter = Data.chapter;
            Data.chapter = KitBenchUI.FoldChapter;
            game.Tables.Open(Kits.Potions);
            Data.chapter = chapter;
            var mode = UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).FirstOrDefault(b => b.GetComponentInChildren<TMP_Text>()?.text == LabKits.Paper.Title);
            Ensure(mode != null, "The colour lab offers the colour race mode in chapter 4");
            Press(mode);
            Ensure(game.Tables.Current == LabKits.Paper && game.Tables.FullScreen, "The colour race opens full screen");
            Snapshot("opening-fold-paper");
            foldsDone = true;
            return;
        }
        if (!pagesDone)
        {
            // The journal (05 §5.9), the map (§5.14) and settings (§5.15), each on screen once, text scanned.
            if (LabUI.AnyOpen) { LabUI.CloseTop(); return; }
            switch (page++)
            {
                case 0: JournalHub.Open(); Snapshot("opening-journal"); return;
                case 1: JournalHub.Map(); Snapshot("opening-map"); return;
                case 2:
                    JournalHub.Settings(); Snapshot("opening-settings");
                    Data.leftHanded = true; JournalHub.Apply();
                    var stick = (RectTransform)typeof(TouchControls).GetField("zone", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(TouchControls.Instance);
                    Ensure(TouchControls.Instance == null || stick.anchorMin.x > 0.5f, "Left-handed mode moves the stick right");
                    Data.leftHanded = false; JournalHub.Apply();
                    return;
                // The Phase 2 screens, on screen once each.
                case 3: CollectionScreen.Open(); Snapshot("screen-collection"); return;
                case 4: game.Profile.OpenView(); Snapshot("screen-idcard"); return;
                case 5: Opening.Instance.Stage.Catalogue(); Snapshot("screen-catalogue"); return;
                case 6: Classmates.FriendCard(Classmates.All[0]); Snapshot("screen-friend"); return;
                case 7: JournalHub.Ideas(); Snapshot("screen-ideas"); return;
                case 8: JournalHub.Continue(); Snapshot("screen-continue"); return;
            }
            pagesDone = true;
            return;
        }
        if (!sawHallway)
        {
            // The school opens: each hallway door says what the room is for (02 beat 11).
            game.Areas.Move("hallway");
            game.player.GetComponent<Rigidbody2D>().position = SchoolAreas.Def("hallway").Origin + new Vector2(-2.25f, SchoolAreas.BackWall - 2.4f);
            Physics2D.SyncTransforms();
            sawHallway = true;
            return;
        }
        if (roomStep == 0) foreach (var id in new[] { "storage", "greenhouse", "reading", "exhibition" })
            Ensure(GameObject.Find(SchoolAreas.PurposeOf(id)) != null, "Hallway door purpose for " + id);
        if (roomStep == 0) Snapshot("opening-hallway");
        if (!roomsDone && !(roomsDone = RoomsAndStages())) return;
        if (!ChaptersRun()) return;
        log.Add($"done in {EditorApplication.timeSinceStartup - started:0}s; max overlays {maxOverlays}, toasts shown {game.HUD.Shown} queued {game.HUD.Queued}");
        if (smallText.Count > 0) { log.Add("warning: " + smallText.Count + " old-UI texts below 18 (fixed in Phase 5):"); log.AddRange(smallText.Select(t => "  " + t)); }
        Ensure(game.HUD.Enqueued == game.HUD.Shown, "Every toast shown: " + game.HUD.Enqueued + " queued, " + game.HUD.Shown + " shown");
        Ensure(newSmallText.Count == 0, newSmallText.Count + " interface rule breaks (05 §2-3):\n" + string.Join("\n", newSmallText.Take(80)));
        Core();
        Finish(null);
    }

    // ---------------------------------------------------------------- Phase 6: rooms, routes, lab stages, zones

    private static int roomStep, shotWait;
    private static bool roomsDone;
    private static string shot;
    private static void Shot(string name) { shot = name; shotWait = 4; }
    private static readonly string[] Rooms = { "hallway", "storage", "reading", "greenhouse", "exhibition", "classroom" };

    /// <summary>One step per tick; true when every room and stage was walked.</summary>
    private static bool RoomsAndStages()
    {
        // A room's picture waits a second, so the camera has arrived.
        if (shot != null) { if (--shotWait > 0) return false; Snapshot(shot); shot = null; return false; }
        int step = roomStep++;
        beatSince = EditorApplication.timeSinceStartup;
        if (step == 0)
        {
            rankBefore = Data.rank;
            GridPath.SelfTest();
            var wall = UnityEngine.Object.FindAnyObjectByType<TrophyWall>(FindObjectsInactive.Include);
            Ensure(wall != null && wall.Filled == Data.rank, "The hallway trophy wall shows one trophy per exhibition (" + wall?.Filled + " of rank " + Data.rank + ")");
            Ensure(Opening.Instance.Stage.LitCases >= Chapters.NeededIn(1), "The first exhibition's cases are lit (" + Opening.Instance.Stage.LitCases + ")");
            return false;
        }
        if (step <= Rooms.Length)
        {
            // Every room: arrive, then an A* route exists from the door to every interactable in it (07 §8).
            string id = Rooms[step - 1];
            if (id == "classroom") { game.Areas.Move("classroom"); Teleport(game.classroom.TransformPoint(SchoolLayout.HallwayDoor + new Vector2(0, 1.8f))); }
            else { game.Areas.Move(id); }
            Routes(id == "classroom" ? game.classroom : game.Areas.Room(id), id);
            Shot("room-" + id);
            return false;
        }
        int stageStep = step - Rooms.Length - 1; // 0..3: lab stages 1..4
        if (stageStep < 4)
        {
            if (stageStep > 0)
            {
                // Expansions are stages 2–4: 300/600/900 coins at the chapter 3/4/5 ranks.
                Data.rank = Mathf.Max(Data.rank, PersonalLab.ExpansionReputation[stageStep - 1]);
                Data.chemCoins += PersonalLab.ExpansionPrices[stageStep - 1];
                int coins = Data.chemCoins;
                Ensure(game.Personal.Expand(), "Expansion to stage " + (stageStep + 1));
                Ensure(Data.chemCoins == coins - PersonalLab.ExpansionPrices[stageStep - 1] && Data.labStage == stageStep + 1, "Stage " + (stageStep + 1) + " costs " + PersonalLab.ExpansionPrices[stageStep - 1]);
            }
            if (!game.Personal.Inside) game.Personal.Move(false);
            var stage = Opening.Instance.Stage;
            stage.Refresh();
            string[] expected = { "მტვრიანი ყუთები", "მეორე მაგიდა", "მეზონინის თარო", "ოქროს სპექტროსკოპი" };
            Ensure(stage.StagePieces.Contains(expected[stageStep]), "Stage " + (stageStep + 1) + " shows " + expected[stageStep] + ": " + string.Join(", ", stage.StagePieces));
            Ensure(stageStep == 0 || !stage.StagePieces.Contains("მტვრიანი ყუთები"), "The dusty boxes go after stage 1");
            // Zones: an owned item lands in its zone's slot; a wrong zone is refused.
            foreach (var item in new[] { "plant", "research", "lamp", "storage" })
                if (!Data.ownedLabItems.Contains(item)) Data.ownedLabItems.Add(item);
            if (stageStep == 1)
            {
                Ensure(game.Personal.PlaceAnywhere("plant"), "A plant takes a cozy slot at stage 2");
                Ensure(Data.labPlacements.Any(p => p.itemID == "plant" && p.row == (int)PersonalLab.Zone.Cozy), "The plant stands in the cozy zone");
                Ensure(!game.Personal.Place("lamp", 0, (int)PersonalLab.Zone.Work), "A lamp is refused by a work slot");
                Ensure(game.Personal.PlaceAnywhere("research"), "The research board hangs on a wall slot");
                Ensure(game.Personal.PlaceAnywhere("storage"), "The materials store takes a storage slot");
            }
            if (stageStep == 3)
            {
                Ensure(game.Personal.Slots(PersonalLab.Zone.Work) == 4 && game.Personal.Slots(PersonalLab.Zone.Display) == 4, "Stage 4 has 4 work and 4 display slots");
                Ensure(stage.StagePieces.Contains("ნათურების გირლანდა"), "String lights at stage 4");
            }
            Physics2D.SyncTransforms();
            game.player.GetComponent<Rigidbody2D>().position = game.Personal.SpawnPosition;
            Physics2D.SyncTransforms();
            Routes(null, "lab stage " + (stageStep + 1));
            Shot("lab-stage-" + (stageStep + 1));
            return false;
        }
        if (stageStep == 4)
        {
            // The zone plan screen (05 §5.17): zones and slots, scanned for text size.
            var workshop = game.Personal.Workshop;
            workshop.Open();
            var render = typeof(LabWorkshopUI).GetMethod("Render", BindingFlags.Instance | BindingFlags.NonPublic);
            typeof(LabWorkshopUI).GetField("pickedZone", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(workshop, (int)PersonalLab.Zone.Cozy);
            typeof(LabWorkshopUI).GetField("pickedSlot", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(workshop, 0);
            render.Invoke(workshop, null);
            ScanText();
            Snapshot("lab-zones");
            return false;
        }
        if (LabUI.AnyOpen) { LabUI.CloseTop(); return false; }
        Data.rank = rankBefore; // the stage checks lent ranks 2–4; the chapter run earns them for real
        return true;
    }

    // ---------------------------------------------------------------- Phase 7: chapters 2–6, the fair and the ending

    private static int rankBefore, loggedChapter;
    private static readonly List<string> coinLog = new List<string>();
    /// <summary>03 §7.3's hand estimate of coins earned per chapter (≈70% of optional content), for the log.</summary>
    private static readonly int[] Simulated = { 0, 184, 580, 765, 995, 1270, 1825 };
    private static int coinsAtChapterStart;

    /// <summary>One step per tick; true once the ending played and free play began.</summary>
    /// <summary>Nobody gets stuck: every chapter can be done on lent benches with no coins and no hearts; owner finds are only extras.</summary>
    private static void Lending()
    {
        foreach (var c in Chapters.All)
        {
            foreach (var o in c.Options.Where(o => o.Bench != null)) Ensure(Benches.Lend(o.Bench) <= c.Number, o.ID + " is made on a bench lent by chapter " + c.Number);
            if (!c.Scripted && c.Options.Length > 0) Ensure(c.Options.Count(o => o.Locked == null) >= Chapters.Needed, "Chapter " + c.Number + " has three options without hearts");
        }
        foreach (var b in Benches.All) Ensure(Benches.Owned(b.id) || Benches.Open(b.id) == Data.chapter >= b.lend, b.id + " is lent from chapter " + b.lend);
        var acetylene = new[] { 2, 2, 0, 0, 0, 0 };
        Ensure(Kits.Molecules.Judge(acetylene).Find == null, "An owner's find needs the owned bench");
        Data.ownedLabItems.Add("molecule");
        Ensure(Kits.Molecules.Judge(acetylene).Find?.ID == "C2H2" && Benches.Open("molecule"), "The owned bench opens early and makes it");
        Data.ownedLabItems.Remove("molecule");
        var item = PersonalLab.Catalog.First(c => c.ID == "ph");
        int coins = Data.chemCoins;
        Data.chemCoins = item.Price;
        Ensure(Opening.Instance.Stage.BuyBench(item) && Data.chemCoins == 0 && Benches.Open("ph"), "Ketevan sells the colour lab");
        Snapshot("bench-bought");
        Data.chemCoins = coins;
        foreach (var d in Classmates.All) Ensure(d.Story.Length == 6, d.ID + " has a story beat for each chapter");
        coinLog.Add($"orders, 3 a day for 3 days a chapter: +{9 * Orders.BasePay} now, +{9 * Orders.RichPay} with Orders.Rich");
    }

    private static bool ChaptersRun()
    {
        int chapter = Data.chapter;
        if (chapter != loggedChapter)
        {
            if (loggedChapter == 0) Lending();
            if (loggedChapter > 0)
                coinLog.Add($"chapter {loggedChapter} → rank {Data.rank} ({LabProgress.RankTitles[Data.rank]}): coins {Data.chemCoins}, earned in the scripted run {Data.chemCoins - coinsAtChapterStart}, 03 §7.3 estimate ≈{Simulated[loggedChapter]}");
            loggedChapter = chapter; coinsAtChapterStart = Data.chemCoins;
            beatSince = EditorApplication.timeSinceStartup; // each chapter gets the beat timeout afresh
        }
        if (chapter > Chapters.Last)
        {
            if (!Opening.Ended) { if (!ScreenFade.Busy) Snapshot("credits"); return false; } // the credits; a stuck one hits the beat timeout
            Ensure(Stamps.All.Length == 12 && Stamps.All.Count(s => s.earned()) >= 8, "The ID card shows its stamps (" + Stamps.All.Count(s => s.earned()) + ")");
            Ensure(Data.rank == LabProgress.RankTitles.Length - 1, "School Legend after the fair (rank " + Data.rank + ")");
            Ensure(Data.stamps.Contains("legend"), "The legend stamp is on the ID card");
            Ensure(GoalBanner.Instance.Goal == "თავისუფალი კვლევა", "Free play on the banner: \"" + GoalBanner.Instance.Goal + "\"");
            Ensure(Data.ownedLabItems.Contains("steam_wheel"), "The steam wheel exhibit landed in the lab");
            int cases = Enumerable.Range(1, Chapters.Last).Sum(Chapters.NeededIn);
            Ensure(Opening.Instance.Stage.LitCases == cases, "All " + cases + " hall cases are lit (" + Opening.Instance.Stage.LitCases + ")");
            foreach (var m in new[] { "mariam_mineral", "nika_breath", "nika_battery", "yellow_basil", "levani_expedition" })
                Ensure(Mysteries.Get(m).Solved, "Mystery solved: " + m);
            Ensure(Data.olympiadScore == 10, "The olympiad round counted 10/10 (" + Data.olympiadScore + ")");
            Snapshot("ending-hall");
            log.AddRange(coinLog);
            return true;
        }
        if (Chapters.Ready || LabUI.AnyOpen || game.Dialogue.IsOpen) return false; // the exhibition runs itself
        // An option a route leaves out (Nika's lamp on the machine route) is simply skipped.
        var next = Tasks.FirstOrDefault(t => t.chapter == chapter && !Chapters.Pinned(t.id) && Chapters.Current.Options.FirstOrDefault(o => o.ID == t.id) is var option && option != null && !option.Done());
        if (next.id == null) return false; // finished ones pin themselves on the chapter's half-second tick
        next.act();
        return false;
    }

    private static void Collect(params string[] keys) { foreach (var k in keys) LabProgress.Collect(k); GameSaveManager.Instance.Commit(); }

    /// <summary>Opens the lab's notes board and taps "start" on <paramref name="id"/>'s card (the real path).</summary>
    private static void Board(string id)
    {
        if (!game.Personal.Inside) game.Personal.Move(false);
        var mystery = Mysteries.Get(id);
        if (mystery != null && !mystery.Open)
        {
            Ensure(Chapters.Current.Options.First(o => o.ID == id).IsLocked, id + " waits for two hearts");
            Classmates.State(mystery.OwnerID).friendship = Classmates.FriendshipSteps[1];
            Ensure(mystery.Open, id + " opens at two hearts");
        }
        Ensure(LabStage.BoardTasks.Any(t => t.ID == id), "The notes board offers " + id + ": " + string.Join(", ", LabStage.BoardTasks.Select(t => t.ID)));
        Opening.Instance.Stage.OpenNotes();
        if (id == "olympiad") Snapshot("notes-board");
        Press(LastActive(id).GetComponentInChildren<Button>());
        if (id == "nika_breath") Snapshot("mystery-nika-breath");
    }

    private static readonly (int chapter, string id, Action act)[] Tasks =
    {
        (2, "mariam_mineral", () => Board("mariam_mineral")),
        (2, "first_atoms", () => Collect(Kits.Atoms.Finds.Take(3).Select(f => Kits.Atoms.Key(f)).ToArray())),
        (2, "mystery_boxes", () => { for (int i = 0; i < 3; i++) Missions.Set("box_" + i); GameSaveManager.Instance.Commit(); }),
        (3, "water", () => Collect("kit:molecule:H2O")),
        (3, "co2", () => Collect("kit:molecule:CO2")),
        (3, "nika_breath", () => Board("nika_breath")),
        (4, "four_types", () => Collect(Mixing.Key("hcl", "naoh"), Mixing.Key("cuso4", "naoh"), Mixing.Key("hcl", "zinc"))),
        (4, "luka_quiz", () => Board("luka_quiz")),
        (4, "nika_battery", () => Board("nika_battery")),
        (4, "balloon", () => Collect(LabKits.Valve.Key(LabKits.Valve.Finds[0]))), // the machine route's third: Nika's lamp was solved in the opening
        (5, "my_crystal", () => Collect("kit:solution:saltcrystals")),
        (5, "steam_wheel", () => Collect("kit:thermo:boil")),
        (5, "yellow_basil", () => Board("yellow_basil")),
        (6, "olympiad", () => Board("olympiad")),
        (6, "top_five", () => Board("top_five")),
        (6, "levani_expedition", () => Board("levani_expedition")),
    };

    /// <summary>Answers every question right (Luka, the olympiad), or picks the first five finds for the fair stand.</summary>
    private static void DriveQuiz()
    {
        if (QuizScreen.PickingTopFive)
        {
            var stand = UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).FirstOrDefault(b => b.GetComponentInChildren<TMP_Text>()?.text == "სტენდზე!");
            if (stand != null) { Snapshot("top-five"); Press(stand); return; }
            var pick = UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None)
                .Where(b => b.GetComponentInParent<ScrollRect>() != null && b.GetComponentInChildren<TMP_Text>()?.text.StartsWith("★") == false).FirstOrDefault();
            Ensure(pick != null, "The top five lists enough discoveries");
            Press(pick);
            return;
        }
        if (QuizScreen.Current != null)
        {
            if (Data.chapter == 6 && QuizScreen.Score == 0) Snapshot("olympiad");
            QuizScreen.Answer(QuizScreen.Current.Correct);
        }
        else QuizScreen.Finish();
    }

    /// <summary>An A* route from where the player stands to every active interactable under <paramref name="room"/> (null: the player's lab).</summary>
    private static void Routes(Transform room, string name)
    {
        Physics2D.SyncTransforms();
        var origin = game.Personal.RoomOrigin;
        var targets = room != null
            ? room.GetComponentsInChildren<WorldInteractable>().Select(w => (Vector2)w.transform.position)
                .Concat(room.GetComponentsInChildren<AreaDoor>().Select(d => (Vector2)d.transform.position)).ToList()
            : UnityEngine.Object.FindObjectsByType<WorldInteractable>(FindObjectsSortMode.None).Select(w => (Vector2)w.transform.position)
                .Concat(UnityEngine.Object.FindObjectsByType<PersonalEquipment>(FindObjectsSortMode.None).Select(e => (Vector2)e.transform.position))
                .Where(p => Vector2.Distance(p, origin) < 40).ToList();
        var missing = targets.Where(t => game.player.Route(t) == null).ToList();
        log.Add($"routes in {name}: {targets.Count - missing.Count}/{targets.Count}");
        Ensure(missing.Count == 0, "No walking route in " + name + " to " + string.Join(", ", missing));
    }

    private static Transform LastActive(string name) => UnityEngine.Object.FindObjectsByType<RectTransform>(FindObjectsSortMode.None)
        .Where(t => t.name == name && t.gameObject.activeInHierarchy).Select(t => (Transform)t).LastOrDefault() ?? throw new Exception("No " + name + " on screen");

    private static void Press(Button button) { Ensure(button != null, "Button on screen"); button.onClick.Invoke(); }

    private static void Teleport(Vector3 at)
    {
        var body = game.player.GetComponent<Rigidbody2D>();
        body.position = (Vector2)at - game.player.GetComponent<BoxCollider2D>().offset;
        Physics2D.SyncTransforms();
    }

    // ---------------------------------------------------------------- kept from the old suites
    /// <summary>Banks, routes, research, the fair, room styles, shop and save recovery, on the finished save. Corrupts the save, so it runs last.</summary>
    private static void Core()
    {
        var save = GameSaveManager.Instance;
        // Next gameplay pass, Phase 0: a save from between the bell and the machine grant gets the machine back, once, unpaid.
        if (Opening.MachineFirst)
        {
            var owned = new List<string>(Data.ownedLabItems);
            var placed = Data.labPlacements.Select(p => new LabPlacement { itemID = p.itemID, column = p.column, row = p.row }).ToList();
            int machineCoins = Data.chemCoins;
            Data.ownedLabItems.Remove(Opening.FirstMachine); Data.labPlacements.RemoveAll(p => p.itemID == Opening.FirstMachine);
            Data.missionFlags.Remove("first_foam_shelf_seen");
            Opening.Instance.ReconcileMachine();
            Ensure(Data.ownedLabItems.Count(i => i == Opening.FirstMachine) == 1 && Data.chemCoins == machineCoins && Missions.Flag("first_foam_shelf_seen"),
                "An affected save gets its machine back without a second reward or a foam-shelf objective");
            int placements = Data.labPlacements.Count(p => p.itemID == Opening.FirstMachine);
            Opening.Instance.ReconcileMachine();
            Ensure(Data.labPlacements.Count(p => p.itemID == Opening.FirstMachine) == placements && Data.ownedLabItems.Count(i => i == Opening.FirstMachine) == 1 && Data.chemCoins == machineCoins,
                "Continue again changes nothing");
            Data.labPlacements.RemoveAll(p => p.itemID == Opening.FirstMachine); // the player stored it
            Opening.Instance.ReconcileMachine();
            Ensure(!Data.labPlacements.Any(p => p.itemID == Opening.FirstMachine), "A machine the player stored stays stored");
            Data.ownedLabItems.Clear(); Data.ownedLabItems.AddRange(owned);
            Data.labPlacements.Clear(); Data.labPlacements.AddRange(placed);
            save.Commit(); game.Personal.BuildEquipment();
            log.Add("The machine grant survives a quit between the bell and the board closing; Continue repairs older saves once, unpaid.");
        }

        // Investigations Phase 4: each solved classmate problem shows its result in the school.
        var outcomes = UnityEngine.Object.FindObjectsByType<MysteryOutcome>(FindObjectsInactive.Include);
        Ensure(outcomes.Length == 4, "Four mystery outcomes stand in the school (got " + outcomes.Length + ")");
        foreach (var o in outcomes)
        {
            typeof(MysteryOutcome).GetMethod("Apply", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(o, null); // rooms not visited lately don't Update
            Ensure(Mysteries.Get(o.MysteryID).Solved && o.ShowsSolved && Mysteries.Get(o.MysteryID).Seen != null, o.MysteryID + " shows its solved result in the world");
        }
        log.Add("Mystery outcomes in the world: " + string.Join(", ", outcomes.Select(o => o.MysteryID + (o.ShowsSolved ? " (solved)" : ""))));
        foreach (var q in ChemistryChallenges.General)
            Ensure(q.Choices.Length >= 2 && q.Choices.Distinct().Count() == q.Choices.Length && q.Correct >= 0 && q.Correct < q.Choices.Length && q.Explanation != "", "Question " + q.ID);
        Ensure(ChemistryChallenges.General.Select(q => q.ID).Distinct().Count() == ChemistryChallenges.General.Length && ChemistryChallenges.General.Length >= 10, "Question IDs are unique");
        foreach (var source in game.questions)
        {
            var q = ChemistryChallenges.Equation(source);
            var sides = q.Choices[q.Correct].Split('→');
            if (sides.Length != 2) continue;
            var left = ChemistryChallenges.Atoms(sides[0]); var right = ChemistryChallenges.Atoms(sides[1]);
            Ensure(left.Count == right.Count && left.All(e => right.TryGetValue(e.Key, out int n) && n == e.Value), "Equation " + q.ID + " balances");
        }

        // Research end to end: materials, a wrong guess, the overnight wait, one hand-in, the fair.
        foreach (var project in ResearchProjects.All)
            Ensure(project.Stages.Count(st => st.Kind == StageKind.Predict) == 1 && project.Stages.Count(st => st.Kind == StageKind.Vary) == 1
                && project.Stages.All(st => st.Kind != StageKind.Vary || st.Results.Length == st.Options.Length), "Project " + project.ID + " predicts once and varies once");
        save.Data.chemCoins += 500;
        var state = ResearchProjects.State("crystals");
        Ensure(state == null || !state.completed, "Crystals are untouched before the core checks");
        Ensure(ResearchProjects.Accept("crystals"), "Accept a research project");
        state = ResearchProjects.State("crystals");
        save.Data.materials.RemoveAll(m => m.key == "alum" || m.key == "tapwater");
        Ensure(!ResearchProjects.TryAdvance(state, out _) && state.stage == 0, "Missing materials block gathering");
        LabProgress.Give("alum", 2); LabProgress.Give("tapwater", 1);
        Ensure(ResearchProjects.TryAdvance(state, out _) && ResearchProjects.TryAdvance(state, out _) && state.stage == 2, "Gathering consumes materials");
        if (!save.Data.ownedLabItems.Contains("thermo")) Ensure(game.Personal.Buy("thermo"), "Buy the thermostat");
        if (!save.Data.labPlacements.Any(p => p.itemID == "thermo")) Ensure(game.Personal.PlaceAnywhere("thermo"), "Place the thermostat");
        Ensure(ResearchProjects.TryAdvance(state, out _) && ResearchProjects.Stage(state).Kind == StageKind.Predict && ResearchProjects.Choose(state, 1), "Equipment, then a guess");
        ResearchProjects.ExperimentResult("crystals", true);
        Ensure(ResearchProjects.Choose(state, 0) && !ResearchProjects.TryAdvance(state, out _) && state.readyDay != "", "Crystals grow overnight");
        SchoolCalendar.Override = SchoolCalendar.Now.Date.AddDays(1).AddHours(9);
        Ensure(ResearchProjects.TryAdvance(state, out _) && ResearchProjects.Answer(state, 1) && ResearchProjects.Submittable == state, "The next day the project is ready to hand in");
        int coins = save.Data.chemCoins;
        Ensure(ResearchProjects.Submit(state) != null && save.Data.chemCoins > coins, "Handing in pays");
        Ensure(save.Data.labPlacements.Any(p => p.itemID == "crystal_lamp"), "The completed crystal project puts the lamp in the lab");
        coins = save.Data.chemCoins;
        Ensure(ResearchProjects.Submit(state) == null && save.Data.chemCoins == coins, "A project is handed in once");
        var entry = ResearchProjects.EnterFair("crystals");
        Ensure(entry != null && ResearchProjects.EnterFair("crystals") == null, "One fair entry a week");
        SchoolCalendar.Override = SchoolCalendar.Now.Date.AddDays(8).AddHours(9);
        Ensure(ResearchProjects.SettleFairs() != null && entry.settled, "The fair settles after the week");
        SchoolCalendar.Override = null;

        // Looks: bought once, photo mode, cosmetics.
        save.Data.chemCoins = 1000;
        save.Data.labStyles.Clear();
        Ensure(game.Personal.Restyle("floor", CozyLabArt.Floors[1]) && game.Personal.Restyle("floor", CozyLabArt.Floors[0]) && game.Personal.Restyle("floor", CozyLabArt.Floors[1])
            && save.Data.chemCoins == 1000 - CozyLabArt.Floors[1].Price, "A floor style is bought once");
        game.Personal.Move(false);
        game.Personal.PhotoMode();
        Ensure(game.Personal.InPhotoMode && LabUI.Root.GetComponent<CanvasGroup>().alpha == 0, "Photo mode hides the interface");
        game.Personal.LeavePhotoMode();
        Ensure(LabUI.Root.GetComponent<CanvasGroup>().alpha == 1, "Leaving photo mode brings it back");
        save.Data.chemCoins = 100; save.Data.unlockedCosmeticIDs.Remove("coat_yellow");
        var coat = game.cosmetics.First(c => c.itemID == "coat_yellow");
        Ensure(save.PurchaseAndEquip(coat) && save.PurchaseAndEquip(coat) && save.Data.chemCoins == 50, "A coat is paid for once");
        Ensure(!save.PurchaseAndEquip(game.cosmetics.First(c => c.itemID == "weekly_crown")), "An exclusive cannot be bought");

        // The save file: reload, .bak recovery, and a v3 save starts fresh with a backup.
        save.Commit();
        save.Load();
        Ensure(save.Data.chemCoins == 50 && save.Data.equippedLabCoatID == "coat_yellow" && save.Data.projects.Any(p => p.id == "crystals" && p.completed), "JSON reload");
        File.WriteAllText(save.SavePath, "{broken");
        save.Load();
        Ensure(save.Data.unlockedCosmeticIDs.Contains("coat_yellow"), "Backup recovery");
        File.WriteAllText(save.SavePath, JsonUtility.ToJson(new GameSaveData { version = 3, chemCoins = 77 }));
        string backup = Path.Combine(GameSaveManager.TestDirectory, "save_v3_backup.json");
        save.Load();
        Ensure(save.Data.version == GameSaveData.Current && save.Data.chemCoins == 0 && File.Exists(backup) && File.ReadAllText(backup).Contains("\"chemCoins\":77"), "A v3 save starts fresh and is kept");
        log.Add("core checks passed");
    }

    private static void Snapshot(string name, int width = 1280, int height = 720, Rect? evidenceSafeArea = null)
    {
        if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
        var camera = Camera.main;
        var canvas = LabUI.Root.GetComponent<Canvas>();
        var target = new RenderTexture(width, height, 24);
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = camera;
        canvas.planeDistance = 0.5f;
        camera.targetTexture = target;
        camera.aspect = (float)width / height;
        if (evidenceSafeArea.HasValue)
        {
            SafeInset.Simulated = evidenceSafeArea;
            SafeInset.SimulatedScreen = new Vector2(width, height);
        }
        camera.SendMessage("LateUpdate");
        // Batch mode's screen is 640×480 (scale 0.5); let the scaler recompute for the 1280×720 texture, or every window renders at half size.
        var scaler = canvas.GetComponent<CanvasScaler>();
        typeof(CanvasScaler).GetMethod("Handle", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(scaler, null);
        Canvas.ForceUpdateCanvases();
        foreach (var window in UnityEngine.Object.FindObjectsByType<LabWindow>(FindObjectsSortMode.None))
        {
            if (evidenceSafeArea.HasValue) window.Card.SendMessage("Apply", SendMessageOptions.DontRequireReceiver);
            // Capture windows fully faded in, even when opened in this same frame.
            typeof(LabWindow).GetField("opened", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(window, Time.unscaledTime - 1);
            window.SendMessage("LateUpdate");
        }
        if (evidenceSafeArea is Rect safe)
        {
            Canvas.ForceUpdateCanvases();
            var window = LastActive("acid-sample-reference").GetComponentInParent<LabWindow>();
            // The tray is anchored inside a panel. Rebuild after the card has applied its new insets.
            LayoutRebuilder.ForceRebuildLayoutImmediate(window.Card);
            var tray = (RectTransform)LastActive("acid-sample-reference").parent;
            LayoutRebuilder.ForceRebuildLayoutImmediate(tray);
            foreach (var button in window.Body.GetComponentsInChildren<Button>())
            {
                var corners = new Vector3[4];
                ((RectTransform)button.transform).GetWorldCorners(corners);
                var points = corners.Select(corner => RectTransformUtility.WorldToScreenPoint(camera, corner)).ToArray();
                Ensure(points.All(point =>
                    point.x >= safe.xMin - 1 && point.x <= safe.xMax + 1 && point.y >= safe.yMin - 1 && point.y <= safe.yMax + 1),
                    $"{name}: {button.name} spans {points[0]}–{points[2]} outside {safe}; scale {canvas.scaleFactor}");
            }
        }
        foreach (var glow in UnityEngine.Object.FindObjectsByType<NextGlow>(FindObjectsSortMode.None)) glow.SendMessage("LateUpdate");
        foreach (var picture in Camera.allCameras) if (picture != camera && picture.targetTexture != null) picture.Render(); // the teacher's picture-in-picture
        camera.Render();
        var previous = RenderTexture.active;
        RenderTexture.active = target;
        var pixels = new Texture2D(width, height, TextureFormat.RGB24, false);
        pixels.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        Directory.CreateDirectory("Logs/LabScreens");
        File.WriteAllBytes("Logs/LabScreens/" + name + ".png", pixels.EncodeToPNG());
        RenderTexture.active = previous;
        camera.targetTexture = null;
        camera.ResetAspect();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        if (evidenceSafeArea.HasValue) SafeInset.Simulated = null;
        typeof(CanvasScaler).GetMethod("Handle", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(scaler, null);
        if (evidenceSafeArea.HasValue)
            foreach (var window in UnityEngine.Object.FindObjectsByType<LabWindow>())
                window.Card.SendMessage("Apply", SendMessageOptions.DontRequireReceiver);
        UnityEngine.Object.Destroy(pixels); UnityEngine.Object.Destroy(target);
    }
    // ---------------------------------------------------------------- the first-session trace (next gameplay pass, Phase 0)

    /// <summary>Every objective, line, card and toast from the first frame through the first exhibition, timed from the start.</summary>
    private static readonly List<string> trace = new List<string>();
    private static string tGoal, tPage, tCard, tToast;
    private static void Trace(double now)
    {
        if (beat > Opening.Beats.Exhibition) return;
        void Note(ref string last, string value, string kind)
        {
            if (value == last) return;
            last = value;
            if (!string.IsNullOrEmpty(value)) trace.Add($"{now - started,6:0.0}s  beat {beat,2}  {kind,-9} {value.Replace("\n", " / ")}");
        }
        Note(ref tGoal, Opening.ShowBanner && GoalBanner.Instance != null ? GoalBanner.Instance.Goal + " — " + GoalBanner.Instance.Step : "", "objective");
        Note(ref tPage, game.Dialogue.IsOpen ? game.Dialogue.Page : "", "line");
        Note(ref tCard, CompletionCard.IsOpen ? CompletionCard.Title : "", "card");
        Note(ref tToast, game.HUD.LastToast, "toast");
    }

    private static void Finish(string failure)
    {
        Application.logMessageReceived -= Observe;
        EditorApplication.update -= Tick;
        File.WriteAllText("Logs/opening-checks-result.txt", (failure ?? "PASS") + "\n\n" + string.Join("\n", log));
        File.WriteAllLines("Logs/opening-trace.txt", trace);
        if (failure != null) Debug.LogError(failure); else Debug.Log("LAB_OPENING_CHECKS_PASSED\n" + string.Join("\n", log));
        EditorSettings.enterPlayModeOptions = previousOptions;
        GameSaveManager.TestDirectory = previousDirectory;
        GameSaveManager.DevOverride = null;
        ConnectedLab.ForceDemo = false;
        game = null;
        if (Application.isBatchMode) EditorApplication.Exit(failure == null ? 0 : 1);
        else EditorApplication.isPlaying = false;
    }
}
