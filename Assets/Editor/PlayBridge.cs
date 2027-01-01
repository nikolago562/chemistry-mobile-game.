using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using ChemistryGame;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Lets somebody who is not at the keyboard play the game: taps, drags and waits are read from Logs/play/NAME/do.txt, the screen and
/// the words that came and went are written next to it. The game stands still between two orders, so thinking takes no game time.
/// Every player has a save folder of their own in Logs/play; the owner's save is never opened. See Logs/play/play.sh.
/// </summary>
[InitializeOnLoad]
public static class PlayBridge
{
    private const string Root = "Logs/play", Key = "play-bridge", Size = "play-bridge-size"; private const int W = 1560, H = 720;
    private static string Who { get => SessionState.GetString(Key, ""); set => SessionState.SetString(Key, value); }
    private static IEnumerator<float> steps; private static double next; private static readonly StringBuilder said = new StringBuilder(); private static Dictionary<string, int> seen = new Dictionary<string, int>(); private static float from; private static bool framed;
    static PlayBridge() { EditorApplication.update += Tick; EditorApplication.playModeStateChanged += Changed; Application.logMessageReceived += (m, s, t) => { if (Who != "" && t is LogType.Exception or LogType.Error) said.AppendLine("  !! " + m + " " + s.Split('\n')[0]); }; }
    private static bool Ours => GameSaveManager.TestDirectory is string dir && Path.GetFullPath(dir).StartsWith(Path.GetFullPath(Root));
    private static void Changed(PlayModeStateChange change)
    {
        if (change == PlayModeStateChange.ExitingEditMode && Who == "" && Ours) GameSaveManager.TestDirectory = null;
        if (change != PlayModeStateChange.EnteredEditMode || Who == "") return;
        if (Ours) GameSaveManager.TestDirectory = null; GameSaveManager.DevOverride = null; EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.None; SafeInset.Simulated = null; steps = null; framed = false; View(SessionState.GetInt(Size, 0)); File.WriteAllText(Path.Combine(Root, Who, "out.txt"), "ENDED"); Who = "";
    }
    private static int View(int set = -1)
    {
        var type = typeof(Editor).Assembly.GetType("UnityEditor.GameView"); var views = Resources.FindObjectsOfTypeAll(type); if (views.Length == 0) return 0; var index = type.GetProperty("selectedSizeIndex", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (index == null) return 0; if (set >= 0) index.SetValue(views[0], set); return (int)index.GetValue(views[0]);
    }

    private static void Tick()
    {
        string begin = Path.Combine(Root, "begin.txt");
        if (!EditorApplication.isPlayingOrWillChangePlaymode)
        {
            if (!File.Exists(begin) || EditorApplication.isCompiling || EditorApplication.isUpdating) return; string name = File.ReadAllText(begin).Trim(); File.Delete(begin); if (name == "" || UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty) return;
            string folder = Path.GetFullPath(Path.Combine(Root, name)); Directory.CreateDirectory(Path.Combine(folder, "save")); Who = name; GameSaveManager.TestDirectory = Path.Combine(folder, "save"); GameSaveManager.DevOverride = false; ConnectedLab.ForceDemo = ConnectedLab.StartInLab = ConnectedLab.OldStart = false; JournalHub.SkipContinue = false;
            SessionState.SetInt(Size, View()); EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload; EditorSceneManager.OpenScene("Assets/Scenes/MainLab.unity"); steps = null; framed = false; seen.Clear(); said.Clear(); next = 0; EditorApplication.isPlaying = true; return;
        }
        if (Who == "" || !EditorApplication.isPlaying) return; double now = EditorApplication.timeSinceStartup;
        if (!framed) { PlayModeWindow.SetCustomRenderingResolution(W, H, "Play bridge"); SafeInset.Simulated = new Rect(96, 20, W - 136, H - 20); SafeInset.SimulatedScreen = new Vector2(W, H); framed = true; steps = Run(new[] { "wait 2.5" }).GetEnumerator(); next = now + 1; return; }
        Listen(); if (now < next) return;
        if (steps == null)
        {
            string orders = Path.Combine(Root, Who, "do.txt"); if (!File.Exists(orders)) return; string[] lines; try { lines = File.ReadAllText(orders).Split(new[] { '\n', ';' }, StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim()).Where(l => l != "").ToArray(); File.Delete(orders); } catch (IOException) { return; }
            if (lines.Contains("end")) { EditorApplication.isPlaying = false; return; } steps = Run(lines).GetEnumerator();
        }
        try { if (steps.MoveNext()) next = EditorApplication.timeSinceStartup + steps.Current; else steps = null; } catch (Exception e) { said.AppendLine("  !! " + e.Message); steps = null; Time.timeScale = 0; Write(); }
    }

    /// <summary>Words that came on the screen or left it since the last look, with the time.</summary>
    private static void Listen()
    {
        if (LabUI.Root == null || Time.timeScale == 0) return; var here = new Dictionary<string, int>();
        foreach (var text in UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None))
        {
            if (!text.enabled || string.IsNullOrWhiteSpace(text.text) || text.color.a < 0.2f || text.GetComponentsInParent<CanvasGroup>().Any(g => g.alpha < 0.3f)) continue; string plain = System.Text.RegularExpressions.Regex.Replace(text.text, "<[^>]+>", "").Replace('\n', ' ').Trim();
            if (plain.Any(c => char.IsLetter(c) || c == '+')) here[plain] = 1;
        }
        string at = (Time.time - from).ToString("0.0", CultureInfo.InvariantCulture).PadLeft(7) + "s ";
        foreach (var word in here.Keys) if (!seen.ContainsKey(word)) said.AppendLine(at + "+ " + word); foreach (var word in seen.Keys) if (!here.ContainsKey(word)) said.AppendLine(at + "- " + (word.Length > 50 ? word.Substring(0, 50) + "…" : word)); seen = here;
    }

    private static IEnumerable<float> Run(string[] lines)
    {
        Time.timeScale = 1;
        foreach (string line in lines)
        {
            said.AppendLine("> " + line); var part = line.Split(' ', StringSplitOptions.RemoveEmptyEntries); float N(int i) => float.Parse(part[i], CultureInfo.InvariantCulture);
            switch (part[0])
            {
                case "tap": Tap(new Vector2(N(1), H - N(2))); yield return 0.5f; break;
                case "drag": foreach (float w in Drag(new Vector2(N(1), H - N(2)), new Vector2(N(3), H - N(4)), part.Length > 5 ? N(5) : 0)) yield return w; yield return 0.4f; break;
                case "use": if (TouchControls.Instance?.Action != null) TouchControls.Press(); else said.AppendLine("  (the action button is not showing)"); yield return 0.7f; break;
                case "stick": var way = part[1] switch { "up" => Vector2.up, "down" => Vector2.down, "left" => Vector2.left, _ => Vector2.right }; typeof(TouchControls).GetProperty("Move").GetSetMethod(true).Invoke(null, new object[] { way }); yield return Mathf.Min(6, N(2)); typeof(TouchControls).GetProperty("Move").GetSetMethod(true).Invoke(null, new object[] { Vector2.zero }); yield return 0.2f; break;
                case "wait": float until = Time.time + Mathf.Min(120, N(1)); if (N(1) > 4) Time.timeScale = 3; while (Time.time < until) yield return 0.05f; Time.timeScale = 1; break;
                default: said.AppendLine("  (no such order)"); break;
            }
            // A walk that was started by a tap is waited for.
            float limit = Time.time + 8; var player = LabGame.Instance?.player; while (player != null && player.Walking && Time.time < limit) yield return 0.05f; if (part[0] == "tap") yield return 0.4f;
        }
        yield return 0.3f; Listen(); Time.timeScale = 0; foreach (float w in Shot()) yield return w; Write();
    }

    private static void Tap(Vector2 at)
    {
        var pointer = new PointerEventData(EventSystem.current) { position = at, pressPosition = at, button = PointerEventData.InputButton.Left }; var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(pointer, hits); var talk = LabGame.Instance?.Dialogue;
        if (hits.Count > 0)
        {
            var top = hits[0].gameObject; pointer.pointerPressRaycast = pointer.pointerCurrentRaycast = hits[0]; var button = ExecuteEvents.GetEventHandler<IPointerClickHandler>(top); said.AppendLine("  touched: " + (button != null ? button.name : top.name + " (nothing happens)"));
            var down = ExecuteEvents.ExecuteHierarchy(top, pointer, ExecuteEvents.pointerDownHandler); if (down != null) ExecuteEvents.Execute(down, pointer, ExecuteEvents.pointerUpHandler); if (button != null) { ExecuteEvents.Execute(button, pointer, ExecuteEvents.pointerClickHandler); if (button.GetComponent<UnityEngine.UI.Button>() != null) return; }
            if (talk != null && talk.IsOpen) talk.Advance(); return;
        }
        if (talk != null && talk.IsOpen) { talk.Advance(); return; } var player = LabGame.Instance?.player; if (player == null || LabUI.AnyOpen || Camera.main == null) return;
        Vector2 point = Camera.main.ViewportToWorldPoint(new Vector3(at.x / W, at.y / H, 10)); var focus = Focus.At(point); said.AppendLine(focus != null ? "  walks to the thing there and uses it" : "  walks there"); player.WalkTo(focus != null ? focus.Spot : point);
        if (focus != null) { typeof(PlayerController).GetField("walkFocus", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(player, focus); typeof(Focus).GetProperty("Tapped", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.SetValue(null, focus); typeof(Focus).GetField("Tapped", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.SetValue(null, focus); }
    }

    private static IEnumerable<float> Drag(Vector2 a, Vector2 b, float hold)
    {
        var pointer = new PointerEventData(EventSystem.current) { position = a, pressPosition = a, button = PointerEventData.InputButton.Left }; var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(pointer, hits); var hand = hits.Count > 0 ? ExecuteEvents.GetEventHandler<IDragHandler>(hits[0].gameObject) : null;
        if (hand == null) { said.AppendLine("  (nothing to drag there)"); yield break; } said.AppendLine("  takes: " + hand.name); pointer.pointerPressRaycast = pointer.pointerCurrentRaycast = hits[0]; pointer.dragging = true;
        ExecuteEvents.Execute(hand, pointer, ExecuteEvents.pointerDownHandler); ExecuteEvents.Execute(hand, pointer, ExecuteEvents.beginDragHandler); yield return 0.03f;
        for (int i = 1; i <= 8; i++) { var to = Vector2.Lerp(a, b, i / 8f); pointer.delta = to - pointer.position; pointer.position = to; if (hand == null) yield break; ExecuteEvents.Execute(hand, pointer, ExecuteEvents.dragHandler); yield return 0.03f; }
        float end = Time.time + Mathf.Min(30, hold); while (Time.time < end && hand != null) { pointer.delta = Vector2.zero; ExecuteEvents.Execute(hand, pointer, ExecuteEvents.dragHandler); yield return 0.03f; } if (hand == null) yield break; ExecuteEvents.Execute(hand, pointer, ExecuteEvents.endDragHandler); ExecuteEvents.Execute(hand, pointer, ExecuteEvents.pointerUpHandler);
    }

    private static IEnumerable<float> Shot()
    {
        var camera = Camera.main; var canvas = LabUI.Root != null ? LabUI.Root.GetComponent<Canvas>() : null; if (camera == null || canvas == null) yield break; var scaler = canvas.GetComponent<UnityEngine.UI.CanvasScaler>(); var handle = typeof(UnityEngine.UI.CanvasScaler).GetMethod("Handle", BindingFlags.Instance | BindingFlags.NonPublic);
        var target = new RenderTexture(W, H, 24); var mode = canvas.renderMode; canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 0.5f; camera.targetTexture = target; camera.aspect = (float)W / H; handle.Invoke(scaler, null); yield return 0.05f; yield return 0.05f; yield return 0.05f;
        camera.Render(); var before = RenderTexture.active; RenderTexture.active = target; var pixels = new Texture2D(W, H, TextureFormat.RGB24, false); pixels.ReadPixels(new Rect(0, 0, W, H), 0, 0); RenderTexture.active = before; File.WriteAllBytes(Path.Combine(Root, Who, "screen.png"), pixels.EncodeToPNG()); UnityEngine.Object.Destroy(pixels);
        camera.targetTexture = null; camera.ResetAspect(); canvas.renderMode = mode; handle.Invoke(scaler, null); UnityEngine.Object.Destroy(target);
    }

    private static void Write()
    {
        var data = GameSaveManager.Instance?.Data; string path = Path.Combine(Root, Who, "out.txt"), text = said + "played " + ((Time.time - from) / 60).ToString("0.0", CultureInfo.InvariantCulture) + " min, coins " + data?.chemCoins + "\n"; said.Clear(); File.AppendAllText(Path.Combine(Root, Who, "all.txt"), text); File.WriteAllText(path + ".tmp", text); if (File.Exists(path)) File.Delete(path); File.Move(path + ".tmp", path);
    }
}
