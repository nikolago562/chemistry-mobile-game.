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
using UnityEngine.UI;

/// <summary>
/// Walks the redesigned opening (Opening on) from a fresh save, beat 1 to the chapter-2 banner, the way a player would:
/// walk to the teacher, mix at the bench, enter the lab, print the ID card, buy a tool, solve the investigation, go to the exhibition.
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
    private static int beat, maxOverlays, coinsAtShop = -1;
    private static readonly Queue<string[]> mixes = new Queue<string[]>();
    private static readonly Kit[] HeroKits = { Kits.Atoms, Kits.Molecules, Kits.Potions, Kits.Solutions, LabKits.Analysis };
    // Hydrogen atom, H₂, violet cabbage potion, salt water, sodium flame (the old suite's recipes).
    private static readonly int[][] HeroRecipes = { new[] { 1, 0, 1 }, new[] { 2, 0, 0, 0, 0, 0 }, new[] { 0, 0, 1 }, new[] { 1, 2, 0, 0, 0 }, new[] { 1, 0, 0, 0, 0, 0, 1 } };
    private static int kitIndex, page;
    private static bool pagesDone, foldsDone;
    private static bool kitBuilt;
    private static bool bought, colourQueued, mixedThisOpen, sawHallway, heatDone, cardShot, discoveryShot;
    private const double BeatTimeout = 150, Step = 0.3;
    // Force-kill points for LabDeviceChecks: the save on disk every few seconds is exactly what a killed game resumes from.
    public const string ResumeDirectory = "Logs/resume";
    private static int resumeIndex;
    private static double nextResume;

    public static void Run()
    {
        if (EditorApplication.isPlaying) throw new Exception("Stop Play mode first.");
        GameSaveManager.DevOverride = false; // the real economy: no 10k dev coins
        errors.Clear(); log.Clear(); mixes.Clear(); smallText.Clear(); newSmallText.Clear();
        beat = 0; roomStep = 0; roomsDone = false; shot = null; loggedChapter = 0; coinLog.Clear(); maxOverlays = 0; kitIndex = 0; kitBuilt = false; page = 0; pagesDone = foldsDone = false; coinsAtShop = -1; bought = colourQueued = mixedThisOpen = sawHallway = heatDone = cardShot = discoveryShot = false;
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
        if (CompletionCard.IsOpen) { Press(LastActive("არჩევანი").GetComponentInChildren<Button>()); return; }
        var bench = game.Bench;
        if (bench.IsOpen) { MixNext(bench); return; }
        mixedThisOpen = false;

        switch (beat)
        {
            case Opening.Beats.Classroom:
                Teleport(game.Dialogue.Teacher.transform.position + new Vector3(0, -2f));
                break;
            case Opening.Beats.Demo:
                if (mixes.Count == 0) mixes.Enqueue(new[] { "peroxide", "yeast" });
                Teleport(game.Dialogue.Teacher.transform.position + new Vector3(0, -2f)); // the bench opens itself near her
                break;
            case Opening.Beats.ToLab:
                if (!game.Personal.Inside) Ensure(game.Personal.Travel(false), "The lab door opens");
                break;
            case Opening.Beats.Mixing:
                Ensure(MixBenchUI.JarToTry() != null, "A stuck player has a jar to try");
                if (mixes.Count == 0) { mixes.Enqueue(new[] { "vinegar", "soda" }); mixes.Enqueue(new[] { "lemon", "chalk" }); }
                if (game.Personal.Inside) bench.Open();
                break;
            case Opening.Beats.Shop:
                if (!bought)
                {
                    coinsAtShop = Data.chemCoins;
                    Ensure(Data.chemCoins >= 40, "At least 40 coins before the catalogue (have " + Data.chemCoins + ")");
                    // Through the real board: tap the price, then "ვიყიდი" on the confirm card (pressed next tick).
                    stage.Catalogue();
                    Snapshot("opening-catalogue");
                    Press(LastActive("cabbage").GetComponentInChildren<Button>());
                    Ensure(CompletionCard.IsOpen && CompletionCard.Title == "იყიდი?", "The purchase asks first");
                    bought = true;
                }
                else if (!colourQueued && !CompletionCard.IsOpen)
                {
                    Ensure(Data.tools.Contains("cabbage") && Data.chemCoins == coinsAtShop - 40, "The indicator was bought for 40");
                    colourQueued = true; mixes.Enqueue(new[] { "cabbage", "vinegar" }); bench.Open();
                }
                break;
        }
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

    private static void MixNext(MixBenchUI bench)
    {
        // The demo opens its own bench the moment the teacher stops talking, possibly before the Demo step below ran.
        if (beat == Opening.Beats.Demo && mixes.Count == 0 && !mixedThisOpen && !LabProgress.Owns(Opening.Foam)) mixes.Enqueue(new[] { "peroxide", "yeast" });
        if (mixedThisOpen || mixes.Count == 0)
        {
            // The demo closes its own bench; later beats close it once the result has shown.
            if (beat != Opening.Beats.Demo && EditorApplication.timeSinceStartup - mixedAt > 11) bench.Close(); // after the strip and the discovery card
            return;
        }
        var pair = mixes.Dequeue();
        var sign = Mixing.Find(pair[0], pair[1], bench.Heat)?.Sign ?? MixSign.Nothing;
        // Pour, predict (the optional bonus, between the pours), pour; the demo's teacher may already have poured the first.
        foreach (var id in pair)
        {
            if (bench.Picked.Contains(id)) continue;
            if (bench.Picked.Count == 1) bench.Guess(sign);
            bench.Pick(id);
        }
        Ensure(bench.Picked.Count == 2, "Picked " + string.Join("+", pair) + " (got " + string.Join("+", bench.Picked) + ")");
        bench.Mix(); // the landing of the second jar would start it; a check doesn't wait for the flight
        mixedThisOpen = true;
        mixedAt = EditorApplication.timeSinceStartup;
        log.Add("mixed " + string.Join("+", pair) + ": " + bench.Feedback.Replace("\n", " "));
        if (pair[0] == "vinegar") Snapshot("opening-bench");
    }

    private static bool varyShot, rankShot;
    private static void Investigate(LabStage stage)
    {
        if (stage.Predicted < 0) stage.Predict(0); // a wrong guess first: the check must still be solvable
        else if (!stage.Tested) stage.Test();
        else if (stage.NeedsVary) { if (!varyShot) { varyShot = true; Snapshot("opening-vary"); } else stage.Vary(0); }
        else
        {
            var done = UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).FirstOrDefault(b => b.GetComponentInChildren<TMP_Text>()?.text.StartsWith("ექსპონატად!") == true);
            if (done == null) stage.Conclude(stage.Answer); else Press(done);
        }
    }

    private static void Done()
    {
        if (game.HUD.Queued > 0) return; // every held toast still gets its turn
        if (loggedChapter == 0)
        {
            Ensure(Data.chapter == 2, "Chapter 2 began (chapter " + Data.chapter + ")");
            Ensure(GoalBanner.Instance != null && GoalBanner.Instance.Goal.Contains("ელემენტების გალერეა"), "Banner shows the elements gallery: \"" + GoalBanner.Instance?.Goal + "\"");
            Ensure(Data.rank >= 1, "Rank 1 after the first exhibition");
            Ensure(Data.exhibits.Count >= 3 || Chapters.Pins(1).Count() >= 3, "Three exhibits pinned for chapter 1");
            Ensure(Opening.Instance.Stage.ShelfCount >= 3, "The shelf shows the finds (" + Opening.Instance.Stage.ShelfCount + ")");
            Ensure(errors.Count == 0, "Runtime errors: " + string.Join("\n", errors));
        }
        if (!heatDone)
        {
            // The burner: buy it, light it on the bench, and heat-only chemistry happens (02 beat 7).
            var bench = game.Bench;
            if (!Data.tools.Contains("burner")) { Snapshot("opening-end"); Ensure(Opening.Instance.Stage.Buy("burner"), "Buying the burner"); return; }
            if (!bench.IsOpen) { bench.Open(); return; }
            if (!bench.Heat)
            {
                var heat = (Button)typeof(MixBenchUI).GetField("heatButton", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(bench);
                Ensure(heat != null, "The bench shows the Heat button once the burner is owned");
                Press(heat);
                Ensure(bench.Heat, "Heat lights");
                return;
            }
            mixes.Enqueue(new[] { "water", "soda" });
            MixNext(bench);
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
        log.Add($"done in {EditorApplication.timeSinceStartup - started:0}s; coins at shop {coinsAtShop}, max overlays {maxOverlays}, toasts shown {game.HUD.Shown} queued {game.HUD.Queued}");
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
            Ensure(Opening.Instance.Stage.LitCases >= 3, "The first exhibition's cases are lit (" + Opening.Instance.Stage.LitCases + ")");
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
            Ensure(Opening.Instance.Stage.LitCases == Chapters.Last * Chapters.Needed, "All 18 hall cases are lit (" + Opening.Instance.Stage.LitCases + ")");
            foreach (var m in new[] { "mariam_mineral", "nika_breath", "nika_battery", "yellow_basil", "levani_expedition" })
                Ensure(Mysteries.Get(m).Solved, "Mystery solved: " + m);
            Ensure(Data.olympiadScore == 10, "The olympiad round counted 10/10 (" + Data.olympiadScore + ")");
            Snapshot("ending-hall");
            log.AddRange(coinLog);
            return true;
        }
        if (Chapters.Ready || LabUI.AnyOpen || game.Dialogue.IsOpen) return false; // the exhibition runs itself
        var next = Tasks.FirstOrDefault(t => t.chapter == chapter && !Chapters.Pinned(t.id) && !(Chapters.Current.Options.First(o => o.ID == t.id).Done()));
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

    private static void Snapshot(string name)
    {
        if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
        var camera = Camera.main;
        var canvas = LabUI.Root.GetComponent<Canvas>();
        var target = new RenderTexture(1280, 720, 24);
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = camera;
        canvas.planeDistance = 0.5f;
        camera.targetTexture = target;
        camera.aspect = 16f / 9f;
        camera.SendMessage("LateUpdate");
        // Batch mode's screen is 640×480 (scale 0.5); let the scaler recompute for the 1280×720 texture, or every window renders at half size.
        var scaler = canvas.GetComponent<CanvasScaler>();
        typeof(CanvasScaler).GetMethod("Handle", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(scaler, null);
        Canvas.ForceUpdateCanvases();
        foreach (var window in UnityEngine.Object.FindObjectsByType<LabWindow>(FindObjectsSortMode.None))
        {
            // Capture windows fully faded in, even when opened in this same frame.
            typeof(LabWindow).GetField("opened", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(window, Time.unscaledTime - 1);
            window.SendMessage("LateUpdate");
        }
        foreach (var glow in UnityEngine.Object.FindObjectsByType<NextGlow>(FindObjectsSortMode.None)) glow.SendMessage("LateUpdate");
        foreach (var picture in Camera.allCameras) if (picture != camera && picture.targetTexture != null) picture.Render(); // the teacher's picture-in-picture
        camera.Render();
        var previous = RenderTexture.active;
        RenderTexture.active = target;
        var pixels = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        pixels.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
        Directory.CreateDirectory("Logs/LabScreens");
        File.WriteAllBytes("Logs/LabScreens/" + name + ".png", pixels.EncodeToPNG());
        RenderTexture.active = previous;
        camera.targetTexture = null;
        camera.ResetAspect();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        typeof(CanvasScaler).GetMethod("Handle", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(scaler, null);
        UnityEngine.Object.Destroy(pixels); UnityEngine.Object.Destroy(target);
    }
    private static void Finish(string failure)
    {
        Application.logMessageReceived -= Observe;
        EditorApplication.update -= Tick;
        File.WriteAllText("Logs/opening-checks-result.txt", (failure ?? "PASS") + "\n\n" + string.Join("\n", log));
        if (failure != null) Debug.LogError(failure); else Debug.Log("LAB_OPENING_CHECKS_PASSED\n" + string.Join("\n", log));
        EditorSettings.enterPlayModeOptions = previousOptions;
        GameSaveManager.TestDirectory = previousDirectory;
        GameSaveManager.DevOverride = null;
        game = null;
        if (Application.isBatchMode) EditorApplication.Exit(failure == null ? 0 : 1);
        else EditorApplication.isPlaying = false;
    }
}
