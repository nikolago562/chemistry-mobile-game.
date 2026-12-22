using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using ChemistryGame;
using UnityEditor.Profiling;
using UnityEditorInternal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;

/// <summary>
/// Phase 8 (11 §9) checks that need no phone:
/// 1. Force-kill resume: every save LabOpeningChecks left in Logs/resume (one per 6 s of a full run) loads into a fresh
///    Play session without errors, on the same chapter/beat/coins/finds, with a goal on the banner.
/// 2. Layout: 16:9, 20:9, 4:3 and a 19.5:9 notch phone; every safe-area element and an open card stay inside the safe area
///    (pictures in Logs/LabScreens/device-*.png).
/// 3. Cost per frame in every room, the lab and the bench: GC bytes and player-loop ms (Editor numbers, for comparison only).
/// 4. Offline: no networking API in the game code.
/// Run LabOpeningChecks first. Then -executeMethod LabDeviceChecks.Run; result in Logs/device-checks-result.txt.
/// </summary>
public static class LabDeviceChecks
{
    private const string Result = "Logs/device-checks-result.txt";
    // GC per frame while standing still; a low-end phone's GC pauses show up as hitches well above this.
    private const long GcBudget = 1024;

    private static readonly List<string> errors = new List<string>();
    private static readonly List<string> log = new List<string>();
    private static readonly Queue<string> resumes = new Queue<string>();
    private static EnterPlayModeOptions previousOptions;
    private static string previousDirectory;
    private static Action next;
    private static double due;
    private static string current;
    private static GameSaveData expected;

    public static void Run()
    {
        if (EditorApplication.isPlaying) throw new Exception("Stop Play mode first.");
        errors.Clear(); log.Clear(); resumes.Clear();
        JournalHub.SkipContinue = true;
        GameSaveManager.DevOverride = false;
        previousOptions = EditorSettings.enterPlayModeOptions;
        previousDirectory = GameSaveManager.TestDirectory;
        EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;
        GameSaveManager.TestDirectory = Path.GetFullPath("Logs/device-qa-profile");
        ConnectedLab.ForceDemo = true; // it resumes campaign saves
        Directory.CreateDirectory(GameSaveManager.TestDirectory);
        Directory.CreateDirectory("Logs/LabScreens");
        try { Offline(); }
        catch (Exception e) { Finish(e.Message); return; }
        if (!Directory.Exists(LabOpeningChecks.ResumeDirectory)) { Finish("No resume points: run LabOpeningChecks first."); return; }
        foreach (var file in Directory.GetFiles(LabOpeningChecks.ResumeDirectory, "*.json").OrderBy(f => f)) resumes.Enqueue(file);
        if (resumes.Count == 0) { Finish("No resume points: run LabOpeningChecks first."); return; }
        log.Add(resumes.Count + " resume points");
        EditorSceneManager.OpenScene("Assets/Scenes/MainLab.unity");
        Application.logMessageReceived += Observe;
        EditorApplication.update += Tick;
        Then(NextResume, 0);
    }

    private static void Observe(string message, string stack, LogType type)
    {
        if ((type == LogType.Exception || type == LogType.Error) && !stack.Contains("UnityEditor.Search") && !message.Contains("FMOD") && !message.Contains("d3d12"))
            errors.Add(message + "\n" + stack);
    }

    private static void Then(Action action, double delay) { next = action; due = EditorApplication.timeSinceStartup + delay; }
    private static void Tick()
    {
        if (next == null || EditorApplication.timeSinceStartup < due) return;
        var step = next; next = null;
        try { step(); }
        catch (Exception e) { Finish((current != null ? "[" + current + "] " : "") + e); }
    }
    private static void Ensure(bool ok, string message) { if (!ok) throw new Exception(message); }
    private static GameSaveData Data => GameSaveManager.Instance.Data;
    private static LabGame Game => UnityEngine.Object.FindAnyObjectByType<LabGame>();

    // ---------------------------------------------------------------- 1. force-kill resume

    private static void NextResume()
    {
        if (EditorApplication.isPlaying) { EditorApplication.isPlaying = false; Then(NextResume, 0.5); return; }
        if (resumes.Count == 0) { Then(() => { EditorApplication.isPlaying = true; Then(Layout, 4); }, 0); current = "layout"; return; }
        string file = resumes.Dequeue();
        current = Path.GetFileName(file);
        expected = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(file));
        foreach (var old in Directory.GetFiles(GameSaveManager.TestDirectory)) File.Delete(old);
        File.Copy(file, Path.Combine(GameSaveManager.TestDirectory, "chem-lab.json"));
        errors.Clear();
        EditorApplication.isPlaying = true;
        Then(Resumed, 3);
    }

    private static void Resumed()
    {
        Ensure(Game != null && Opening.Instance != null, "The lab scene starts");
        Ensure(errors.Count == 0, "Errors after resume: " + string.Join("\n", errors));
        int beat = expected.openingBeat == Opening.Beats.Demo ? Data.openingBeat : expected.openingBeat; // the demo restarts by design (02 §9)
        Ensure(Data.openingBeat >= beat, "Beat " + expected.openingBeat + " resumes (got " + Data.openingBeat + ")");
        Ensure(Data.chapter >= expected.chapter, "Chapter " + expected.chapter + " resumes (got " + Data.chapter + ")");
        Ensure(Data.chemCoins >= expected.chemCoins, "Coins survive (" + expected.chemCoins + " → " + Data.chemCoins + ")");
        Ensure(Data.collection.Count >= expected.collection.Count, "Finds survive (" + expected.collection.Count + " → " + Data.collection.Count + ")");
        Ensure(Data.exhibits.Count >= expected.exhibits.Count, "Exhibits survive");
        if (Opening.ShowBanner) Ensure(!string.IsNullOrWhiteSpace(GoalBanner.Instance?.Goal), "A goal on the banner after resume");
        var feet = Game.player.transform.position;
        Ensure(!float.IsNaN(feet.x) && Mathf.Abs(feet.x) < 500 && Mathf.Abs(feet.y) < 500, "The player stands somewhere sane: " + feet);
        log.Add($"resume {current}: beat {expected.openingBeat}→{Data.openingBeat}, chapter {expected.chapter}→{Data.chapter}, coins {Data.chemCoins}, banner \"{(Opening.ShowBanner ? GoalBanner.Instance.Goal : "-")}\"");
        Then(NextResume, 0);
    }

    // ---------------------------------------------------------------- 2. layout on four screens

    private static readonly (string name, int w, int h, Rect? safe)[] Screens =
    {
        ("16x9", 1280, 720, null),
        ("20x9", 1600, 720, null),
        ("4x3", 1024, 768, null),
        // Landscape punch-hole/notch on the left, rounded corners, gesture bar at the bottom.
        ("notch", 1560, 720, new Rect(96, 20, 1560 - 96 - 40, 720 - 20)),
    };

    private static void Layout()
    {
        // The last resume point is the end of the run (free play, stage-4 lab): the fullest HUD.
        Ensure(Game != null && GoalBanner.Instance != null, "Lab scene for the layout check");
        Ensure(errors.Count == 0, "Errors: " + string.Join("\n", errors));
        foreach (var screen in Screens)
        {
            Shoot(screen, false);
            CompletionCard.Show("ეკრანის შემოწმება", "ბარათი უსაფრთხო არეში უნდა ჩაეტიოს, ჭრილისა და კუთხეების მიუხედავად.", "კარგი", null, "არა", null);
            Shoot(screen, true);
            foreach (var w in UnityEngine.Object.FindObjectsByType<LabWindow>(FindObjectsSortMode.None)) w.Close();
        }
        Then(Perf, 1);
    }

    private static void Shoot((string name, int w, int h, Rect? safe) screen, bool withCard)
    {
        var camera = Camera.main;
        var canvas = LabUI.Root.GetComponent<Canvas>();
        var scaler = canvas.GetComponent<CanvasScaler>();
        var handle = typeof(CanvasScaler).GetMethod("Handle", BindingFlags.Instance | BindingFlags.NonPublic);
        var safe = screen.safe ?? new Rect(0, 0, screen.w, screen.h);
        var target = new RenderTexture(screen.w, screen.h, 24);
        SafeInset.Simulated = safe; SafeInset.SimulatedScreen = new Vector2(screen.w, screen.h);
        canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 0.5f;
        camera.targetTexture = target; camera.aspect = (float)screen.w / screen.h;
        try
        {
            handle.Invoke(scaler, null);
            Canvas.ForceUpdateCanvases();
            foreach (var inset in UnityEngine.Object.FindObjectsByType<SafeInset>(FindObjectsSortMode.None)) inset.Apply();
            foreach (var window in UnityEngine.Object.FindObjectsByType<LabWindow>(FindObjectsSortMode.None))
            {
                typeof(LabWindow).GetField("opened", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(window, Time.unscaledTime - 1);
                window.SendMessage("LateUpdate");
            }
            typeof(GoalBanner).GetField("nextRefresh", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(GoalBanner.Instance, 0f);
            GoalBanner.Instance.SendMessage("Update");
            float bannerWidth = ((RectTransform)GoalBanner.Instance.transform).sizeDelta.x;
            Ensure(bannerWidth == ((float)screen.w / screen.h < 1.5f ? 560 : 640), screen.name + ": the banner is 640 wide, 560 on 4:3 (got " + bannerWidth + ")");
            Canvas.ForceUpdateCanvases();
            var outside = new List<string>();
            foreach (var inset in UnityEngine.Object.FindObjectsByType<SafeInset>(FindObjectsSortMode.None))
                if (Visible(inset.gameObject) && !Inside((RectTransform)inset.transform, camera, safe)) outside.Add(inset.name + " " + Corners((RectTransform)inset.transform, camera));
            if (withCard)
                foreach (var window in UnityEngine.Object.FindObjectsByType<LabWindow>(FindObjectsSortMode.None))
                    if (!Inside(window.Card, camera, safe)) outside.Add("card " + window.name + " " + Corners(window.Card, camera));
            Ensure(outside.Count == 0, screen.name + ": outside the safe area " + safe + ": " + string.Join("; ", outside));
            camera.Render();
            var previous = RenderTexture.active; RenderTexture.active = target;
            var pixels = new Texture2D(screen.w, screen.h, TextureFormat.RGB24, false);
            pixels.ReadPixels(new Rect(0, 0, screen.w, screen.h), 0, 0);
            if (screen.safe != null) // the notch drawn in, so the picture shows what it would hide
                for (int y = 0; y < screen.h; y++) for (int x = 0; x < (int)safe.xMin; x++) if (y > screen.h * 0.35f && y < screen.h * 0.65f) pixels.SetPixel(x, y, Color.black);
            File.WriteAllBytes("Logs/LabScreens/device-" + screen.name + (withCard ? "-card" : "") + ".png", pixels.EncodeToPNG());
            RenderTexture.active = previous;
            UnityEngine.Object.Destroy(pixels);
            log.Add($"layout {screen.name}{(withCard ? " + card" : "")}: {screen.w}×{screen.h}, safe {safe}, scale {canvas.scaleFactor:0.00}, inside");
        }
        finally
        {
            SafeInset.Simulated = null;
            camera.targetTexture = null; camera.ResetAspect();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            handle.Invoke(scaler, null);
            foreach (var inset in UnityEngine.Object.FindObjectsByType<SafeInset>(FindObjectsSortMode.None)) inset.Apply();
            UnityEngine.Object.Destroy(target);
        }
    }

    private static bool Visible(GameObject go)
    {
        if (!go.activeInHierarchy) return false;
        foreach (var group in go.GetComponentsInParent<CanvasGroup>()) if (group.alpha < 0.05f) return false;
        return true;
    }

    private static Vector2[] Points(RectTransform rect, Camera camera)
    {
        var corners = new Vector3[4]; rect.GetWorldCorners(corners);
        return corners.Select(c => RectTransformUtility.WorldToScreenPoint(camera, c)).ToArray();
    }
    private static bool Inside(RectTransform rect, Camera camera, Rect safe) =>
        Points(rect, camera).All(p => p.x >= safe.xMin - 1 && p.x <= safe.xMax + 1 && p.y >= safe.yMin - 1 && p.y <= safe.yMax + 1);
    private static string Corners(RectTransform rect, Camera camera) { var p = Points(rect, camera); return $"({p[0].x:0},{p[0].y:0})–({p[2].x:0},{p[2].y:0})"; }

    // ---------------------------------------------------------------- 3. cost per frame

    private static readonly string[] Spots = { "lab", "bench", "hallway", "storage", "reading", "greenhouse", "exhibition", "classroom" };
    private static int spot;
    private static readonly List<string> overBudget = new List<string>();
    private static readonly List<double> frames = new List<double>();
    private static PlayerLoopSystem original;
    // GC.GetAllocatedBytesForCurrentThread is always 0 in Unity's Mono, and the "GC Allocated In Frame" counter includes
    // the Editor's own garbage; the profiler hierarchy with profileEditor off holds only the game's player loop.
    private static int firstFrame;
    private static readonly Stopwatch watch = new Stopwatch();
    private static bool recording;
    private struct Begin { }
    private struct End { }

    private static void Hook()
    {
        original = PlayerLoop.GetCurrentPlayerLoop();
        var loop = original;
        var systems = loop.subSystemList.ToArray();
        for (int i = 0; i < systems.Length; i++)
        {
            var subs = systems[i].subSystemList?.ToList() ?? new List<PlayerLoopSystem>();
            if (systems[i].type == typeof(Initialization)) subs.Insert(0, new PlayerLoopSystem { type = typeof(Begin), updateDelegate = OnBegin });
            else if (systems[i].type == typeof(PostLateUpdate)) subs.Add(new PlayerLoopSystem { type = typeof(End), updateDelegate = OnEnd });
            else continue;
            systems[i].subSystemList = subs.ToArray();
        }
        loop.subSystemList = systems;
        PlayerLoop.SetPlayerLoop(loop);
    }
    private static void Unhook() { if (original.subSystemList != null) PlayerLoop.SetPlayerLoop(original); original = default; }
    private static void OnBegin() => watch.Restart();
    private static void OnEnd() { if (recording && watch.IsRunning) frames.Add(watch.Elapsed.TotalMilliseconds); }

    private static void Perf()
    {
        spot = 0; overBudget.Clear();
        Hook();
        // Keep the capture running between rooms. Toggling it during a batch run
        // can leave the next room without profiler samples.
        ProfilerDriver.profileEditor = false;
        ProfilerDriver.enabled = true;
        Then(Go, 0);
    }

    private static void Go()
    {
        if (spot >= Spots.Length) { Unhook(); Finish(overBudget.Count == 0 ? null : "GC per frame over " + GcBudget + " B: " + string.Join(", ", overBudget)); return; }
        var game = Game;
        string id = Spots[spot];
        current = "perf " + id;
        if (game.Bench.IsOpen) game.Bench.Close();
        if (id == "lab" || id == "bench") { if (!game.Personal.Inside) game.Personal.Move(false); if (id == "bench") game.Bench.Open(); }
        else
        {
            if (game.Personal.Inside) game.Personal.Move(true);
            game.Areas.Move(id);
            if (id == "classroom")
            {
                var body = game.player.GetComponent<Rigidbody2D>();
                body.position = (Vector2)game.classroom.TransformPoint(SchoolLayout.HallwayDoor + new Vector2(0, 1.8f)) - game.player.GetComponent<BoxCollider2D>().offset;
                Physics2D.SyncTransforms();
            }
        }
        // Let the room settle (camera, fades, first-frame allocations), then record.
        Then(() =>
        {
            frames.Clear(); recording = true;
            firstFrame = ProfilerDriver.lastFrameIndex + 1;
            Then(Measure, 3);
        }, 2);
    }

    private static void Measure()
    {
        recording = false;
        Ensure(errors.Count == 0, "Errors: " + string.Join("\n", errors));
        Ensure(frames.Count >= 30, "Too few frames recorded (" + frames.Count + ")");
        var bytes = new List<long>();
        var culprits = new Dictionary<string, double>();
        var kids = new List<int>();
        int lastFrame = ProfilerDriver.lastFrameIndex;
        for (int f = Math.Max(firstFrame, ProfilerDriver.firstFrameIndex); f <= lastFrame; f++)
            using (var view = ProfilerDriver.GetHierarchyFrameDataView(f, 0, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, HierarchyFrameDataView.columnGcMemory, false))
            {
                if (!view.valid) continue;
                view.GetItemChildren(view.GetRootItemID(), kids);
                bytes.Add((long)kids.Sum(k => view.GetItemColumnDataAsFloat(k, HierarchyFrameDataView.columnGcMemory)));
                var stack = new Stack<int>(kids);
                while (stack.Count > 0)
                {
                    int id = stack.Pop();
                    string name = view.GetItemName(id);
                    float alloc = view.GetItemColumnDataAsFloat(id, HierarchyFrameDataView.columnGcMemory);
                    if (alloc <= 0) continue;
                    if (name.Contains("[Invoke]") || name.Contains("[Coroutine") || name.StartsWith("Canvas.") || name.StartsWith("TextMeshPro"))
                        culprits[name] = (culprits.TryGetValue(name, out var c) ? c : 0) + alloc;
                    var inner = new List<int>(); view.GetItemChildren(id, inner);
                    foreach (int k in inner) stack.Push(k);
                }
            }
        Ensure(bytes.Count > 0, "The GC counter recorded nothing");
        var sorted = frames.OrderBy(m => m).ToList();
        double gc = bytes.Count > 0 ? bytes.Average() : 0, ms = sorted.Average(), p95 = sorted[(int)(sorted.Count * 0.95f)];
        long peak = bytes.Count > 0 ? bytes.Max() : 0;
        log.Add($"cost {Spots[spot],-10} frames {frames.Count,4}  GC {gc,8:0} B/frame over {bytes.Count} (peak {peak,7})  loop {ms,5:0.00} ms (p95 {p95,5:0.00})");
        if (gc > 0) log.Add("     garbage: " + string.Join(", ", culprits.OrderByDescending(p => p.Value).Take(6).Select(p => p.Key.Replace("Assembly-CSharp.dll!ChemistryGame::", "") + " " + (p.Value / Math.Max(1, bytes.Count)).ToString("0"))));
        if (gc > GcBudget) overBudget.Add(Spots[spot] + " " + gc.ToString("0") + " B");
        spot++;
        Then(Go, 0);
    }

    // ---------------------------------------------------------------- 4. offline

    private static void Offline()
    {
        var net = new Regex(@"UnityWebRequest|HttpClient|WebClient|System\.Net\.|TcpClient|UdpClient|Application\.OpenURL");
        var hits = Directory.GetFiles("Assets/Scripts", "*.cs", SearchOption.AllDirectories).Where(f => net.IsMatch(File.ReadAllText(f))).ToList();
        Ensure(hits.Count == 0, "Networking in the game code (it must run fully offline): " + string.Join(", ", hits));
        log.Add("offline: no networking API in Assets/Scripts");
    }

    private static void Finish(string failure)
    {
        Unhook();
        ProfilerDriver.enabled = false;
        SafeInset.Simulated = null;
        JournalHub.SkipContinue = false;
        Application.logMessageReceived -= Observe;
        EditorApplication.update -= Tick;
        next = null;
        File.WriteAllText(Result, (failure ?? "PASS") + "\n\n" + string.Join("\n", log));
        if (failure != null) Debug.LogError(failure); else Debug.Log("LAB_DEVICE_CHECKS_PASSED\n" + string.Join("\n", log));
        EditorSettings.enterPlayModeOptions = previousOptions;
        GameSaveManager.TestDirectory = previousDirectory;
        ConnectedLab.ForceDemo = false;
        GameSaveManager.DevOverride = null;
        if (Application.isBatchMode) EditorApplication.Exit(failure == null ? 0 : 1);
        else EditorApplication.isPlaying = false;
    }
}
