using System;
using System.IO;
using System.Linq;
using UnityEditor;

/// <summary>Runs several play-through checks one after another without waiting between them. Results are added to Logs/check-queue.txt.</summary>
[InitializeOnLoad]
public static class CheckQueue
{
    private const string Key = "check-queue", Now = "check-queue-now", Result = "Logs/connected-lab-checks-result.txt", Log = "Logs/check-queue.txt";
    private static double ready;
    static CheckQueue() { EditorApplication.update += Step; }

    public static void Start(params string[] names) { SessionState.SetBool(Key + ".all", false); File.WriteAllText(Log, ""); SessionState.SetString(Now, ""); SessionState.SetString(Key, string.Join(",", names)); }
    /// <summary>The same, but a failure does not stop the rest.</summary>
    public static void StartAll(params string[] names) { Start(names); SessionState.SetBool(Key + ".all", true); }
    public static void Stop() { SessionState.SetString(Key, ""); SessionState.SetString(Now, ""); }

    private static void Step()
    {
        string left = SessionState.GetString(Key, ""), now = SessionState.GetString(Now, ""); if (left == "" && now == "") return;
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) { ready = EditorApplication.timeSinceStartup + 1; return; } if (EditorApplication.timeSinceStartup < ready) return;
        if (now != "")
        {
            string said = File.Exists(Result) ? File.ReadAllText(Result).Trim() : "no result"; if (!said.StartsWith("PASS") && left != "" && !SessionState.GetBool(Key + ".all", false)) { Stop(); File.AppendAllText(Log, now + ": " + said + "\nstopped, not run: " + left + "\n"); return; } // scripts are edited after a failure, and that must not meet Play mode
            File.AppendAllText(Log, now + ": " + said + "\n"); SessionState.SetString(Now, ""); if (left == "") File.AppendAllText(Log, "ALL DONE\n"); return; }
        var names = left.Split(','); SessionState.SetString(Key, string.Join(",", names.Skip(1))); SessionState.SetString(Now, names[0]); ready = EditorApplication.timeSinceStartup + 3; if (File.Exists(Result)) File.Delete(Result);
        try { typeof(ConnectedLabChecks).GetMethod(names[0]).Invoke(null, null); } catch (Exception e) { File.WriteAllText(Result, "FAIL to start: " + e.Message); }
    }
}
