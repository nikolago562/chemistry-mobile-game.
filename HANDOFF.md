# Handoff — Chemistry Lab (Unity 6000.6.9f1)

This is a Georgian-language cozy chemistry life-sim for grades 7–12, built mobile-first. It is free, offline, with no ads and no purchases.
- **Scene:** `Assets/Scenes/MainLab.unity`.
- **Language:** all player-facing text must be Georgian.

> **Status (2026-12-04): on branch `redesign`, Phases 2, 3 (code), 5 (code), 6 (code), 7 (code) and 8 (the part that needs no phone) are done. Phase 3's art and audio, Phase 4 (the student test) and Phase 8's phone matrix need the owner and are not done.**
> - The full design is in `Docs/redesign/00–11`.
> - **Phase 2 and Phase 3 status are in the next sections.** **Work a whole phase at a time** (all of 2A–2D in one go, then straight into the next phase); don't split a phase into one-step sessions.
> - Part A of this file lists every change the redesign requires.
> - Part B describes the game as it is built today. Items marked **→ replace** or **→ remove** are scheduled to change.

## Remaining-work plan Phase 8 — the old flow is deleted (7 Dec 2026)
**The eight-phase plan is finished.** Where Parts A and B below describe missions, the coach, lessons, the learning map, streaks, combos or the grid, that is history.
- **Gone:** `Opening.Enabled`, `Coach`, `ActOne`, `TeacherGuide`, `LabBoardUI`, `ChemChallengeUI`, `ChemMinigameUI`, `TutorialManager`, `Curriculum`, `CurriculumUI`, the old bench windows, the mission card, waypoint and menu rail, streak and combo, daily goals, grid placement, the Workshop's shop tabs, the old character form, and the two old suites. `git tag before-phase-8` is the last commit with them.
- **Moved:** `game.Bench` and `game.Tables` (were `game.Lessons.*`). `Missions` is only story flags and the one target. `ActTwo` is only its props.
- **The quiz desk** opens `QuizScreen` after the opening; right answers count for the classmates' "solve N" requests, which nothing else could finish. **The element station** opens the periodic table, which shows group, period and type from the start. **The notebook** has only its three reference pages.
- **Fixed:** the teacher had no way to take a finished research project, which chapter 6's investigation exhibit needs; she now offers „კვლევის ჩაბარება".
- **Removed because nothing could earn them:** the rank, tidy-lab and chapter badges, the competition and exam awards, and the inspection and competition calendar days. The other badges stay in the collection; the ID card shows stamps.
- **Save:** unused fields are dropped; old files load and ignore them.
- Checked: `LabOpeningChecks` passes with the moved checks (`Core`: question banks, research, the fair, buy-once, photo mode, save recovery). Not checked: `LabDeviceChecks`, the teacher's hand-in by hand, the quiz desk by hand, a phone.

## Remaining-work plan Phase 7 — school and world (7 Dec 2026)
- **Hallway** is 16 wide (was 22, −27%; the width is a whole number, so not exactly 30%). Doors, the noticeboard and trophy-wall gaps and the plants are in `SchoolLayout` (`HallDoors`, `HallBoardX`, `HallTrophyX`, `HallPlants`).
- **The lab door** wears a brass plate (`PersonalLab.DoorSign(..., brass: true)`); the back door stays the lab entrance.
- **Levani** is in the exhibition hall on Thursday and Friday once it is open; otherwise he waits at the hallway noticeboard with a "back soon" line and sells nothing (`Classmates.Here`).
- **`SchoolNPC`**: no LINQ or array-returning physics calls while thinking; the lab visitor is worked out once a second for everyone.
- Checked: `LabOpeningChecks` passes, every hallway door and spot reachable (8/8). Not checked: the garbage numbers (`LabDeviceChecks` not run), the brass sign up close, a phone.

## Remaining-work plan Phase 6 — progression content (7 Dec 2026)
- **`Progression/Benches.cs`**: flame 80 (lent ch. 2), molecules 90 (ch. 3), colour lab 120 (ch. 5), solutions 150 (ch. 5), spectroscope 60 (ch. 6). Prices are in `PersonalLab.Catalog`. The classroom gate is `LabGame.OpenBench`; the lent flame bench is the storage burner after the three salts; the spectroscope is a mode of the flame bench. The atom table is always open.
- **Owning**: opens early, stands in the lab, `KitFind.Own` finds (molecules 3, colour lab 2, solutions 2, spectroscope 2, flame 1), a colour (the catalogue's „ფერის შეცვლა"), and the last setup kept until the game closes.
- **Shop**: Ketevan's „ხელსაწყოები" opens the catalogue; `LabStage.BuyBench` is the purchase moment. Near a chapter's end the teacher mentions the next lent bench (`Benches.Hint`).
- **Mysteries need two hearts** (`Mystery.Open`, friendship level 1 = 10 points, per 03 §9; the plan's "level 2" would be three hearts). Levani's needs none. Locked ones sort last.
- **Stories**: six beats each, one per chapter (`Classmates.ChapterReady`); nine new scenes.
- **Orders**: `Orders.Rich` (off) pays 30 instead of 12.
- Checked: `LabOpeningChecks` passes, with new asserts (every chapter doable on lent benches and without hearts, owner finds, buying). Not checked: buying through Ketevan by hand, the colour change, a phone. The old suites (`LabGameChecks`, `LabExpansionChecks`) now disagree with the new prices; they go in Phase 8.
- New Georgian lines need the native proof-read.

## Remaining-work plan Phase 5 — guidance and hints (7 Dec 2026)
- **`Opening.IdleSeconds`** counts standing in the world doing nothing; walking, an open window, a talk or progress restarts it.
- **Opening, from beat 6** (`Opening.Hesitate`): 5 s the trail brightens and the bench rocks or the teacher hops, 10 s `GhostHand` on the joystick or action button, 15 s the teacher's bubble. Off with „ქიმია უკვე ვიცი".
- **On benches** (`NextGlow`): ring at 5 s, the hand at 10 s, one line at 20 s (mixing bench only). Investigations have the ring and hand too.
- **Beat 1:** a thumb circles on the joystick after 3 s. **Beat 6:** after 60 s without a find, `MixBenchUI.HintJar` wiggles (`JarToTry`); after 120 s the teacher says which.
- **Later chapters:** the banner breathes at 30 s, the ideas card opens at 40 s, at most every 4 minutes.
- **The teacher** answers „რა ვქნა ახლა?" in beats 1–2 too, and wherever her stand-in is (lab, hall).
- Checked: `LabOpeningChecks` passes; the lab hints and the bench hand seen in a screenshot run. Not checked: the bench's last line, the thumb in beat 1, the ideas card by waiting, a phone.

## Remaining-work plan Phase 4 — investigations, exhibitions, stamps (7 Dec 2026)
- **Investigations** run full screen on `BenchScene` (`LabStage.Begin/Page/Setups`): Predict → Run → Vary → Conclude. `Mystery` holds `Vary`, `Statements` (each wrong one has its own reply), `Truth`, `OwnerID`, `Thanks`. The opening's acid test is `Mysteries.Acid`, so there is one code path. Nika's breath and the acid test have no Vary step (04 §9).
- **Solving** gives the owner one friendship level; `Opening.Thank` brings them in as a guest to say one line.
- **`UI/ExhibitionScene.cs`**: skip button (from the second exhibition), rank card flip, trophy flight, credits over the hall's cases. The flow itself stays in `Opening.Exhibition`. `ScreenFade.Cinema` hides the HUD while the letterbox is on.
- **`Progression/Stamps.cs`**: twelve stamps, computed from the save; empty slots show on the ID card. No pop-ups.
- Fixed: an exhibition after a trip straight home played in the classroom (`Areas.Current` was stale).
- Checked: `LabOpeningChecks` passes. Not checked: the skip button by hand, the trophy flight, a phone. All new Georgian lines need the native proof-read.
- Tip: if the Editor is unfocused, `delayCall` may fire minutes late; call `LabOpeningChecks.Run()` directly.

## Remaining-work plan Phase 3 (six benches with drag) — done 2026-12-07
- **Shared** (`UI/BenchDrag.cs`, `BenchScene`): pull a tray tile up to drag it onto the stage (sideways still scrolls; tap still adds). The guess row lies over the stage's lower edge, so the stage is taller. ⚙ opens settings. The reaction strip plays up to 2× where it fits. The `NextGlow` ring waits 5 s in the opening, 30 s later.
- **Hands-on stages** are in `UI/KitBenchHero.cs`; judging stays in `Kits`/`LabKits`:
  - Atom forge: live element card, ion shown on it, a doomed nucleus trembles, tap a particle to remove it, the new element's tile flips and flies to the book.
  - Molecules: atoms show free hands; drag (or tap-tap) between atoms to bond, up to triple; when every hand is used it builds itself and snaps to shape. „შეერთება!" still builds by formula, so no bonds are required.
  - Colour lab: six tubes, pH strip, swirl when emptied, rainbow when all six differ. Colour race asks which colour wins first.
  - Solutions: grains fall, saturation ring, heat dial (drag or tap), „გაცივება" grows crystals for 8 s, „გაფილტვრა" removes what is undissolved.
  - Flame: the burner is lit, one salt at a time, hold it in the flame 1.2 s. Spectroscope: drop the right tube on the unknown spectrum.
- **Mixing bench:** foam snake (with a screen shake, switchable in settings), balloon from chapter 4, colour bloom, settling snow, thermometer; ionic model chip; in the demo peroxide goes first and the teacher adds soap.
- Folded kits have a button back to their own bench. **Not built:** side-by-side "vary" flasks and the "balance it" step after a discovery (balance stays its own mode).
- **Safety text fixed:** the salt-water find told players to taste it.
- **Checked:** `LabOpeningChecks` (now with a real drag and a drawn bond) ran to the ending; its one complaint was text popping in at 0 px, which the scan now ignores. Not re-run after that; other suites not run. Not seen on screen: the foam snake, crystal growth, spectrum matching by touch, anything on a phone.

## Remaining-work plan Phase 2 (screens) — done 2026-12-07
- **Collection** (`UI/CollectionScreen.cs`): full screen, tabs per kind, 160 px tiles, detail on the right with „ახსნა" (teacher topics) and „ხელახლა ნახვა" (needs the magnifier). Bench books and the lab shelf open it filtered. „ალბომი" opens the old book (photos, samples, badges, materials).
- **ID card** (`CharacterCreationUI`): full-screen editor (6 skins, 8 hair colours, 6 coats, 88 px swatches), print-and-fly animation, "ქიმია უკვე ვიცი" on the first print only. The journal opens `OpenView` (rank, stamps, „შეცვლა"); only the two existing stamps are named until Phase 4.
- **Order board tabs** tools / decor / room after the opening (`LabStage.Catalogue`); the Workshop only arranges now.
- **Placement in the lab** (`UI/PlacementMode.cs`, „მოწყობა" on the order board). On stage 4 a few slot buttons overlap at the right.
- **Continue card** on later launches (`JournalHub.Continue`; a new game needs two confirms, and back never deletes). `JournalHub.SkipContinue` is for checks.
- **Classmate card** („ჩვენი მეგობრობა"), **ideas page** (full width, max 3), **dialogue choices** above the sheet (long lists paged with „კიდევ…"), **key lines re-offered once** after Back, **dream board** as a full-screen chalk sketch.
- **Phase 1 bugs fixed:** the kit benches' action button was in a hidden row (players could not build); the goal banner covered the coin icon; page titles sat too high.
- **Checked:** `LabOpeningChecks` ran start to end with one complaint (the flying card's shrinking text, fixed after); then a manual look at the new screens. The suite was not re-run after those last fixes. Not run: device checks and the two old suites.
- **Known limit of the strict scan:** `ScanLayout` skips windows open under 0.5 s, and the suite closes most pages faster than that, so its button/accent rules only cover longer-lived screens.

## Remaining-work plan Phase 1 (interface foundation) — done 2026-12-05
Compiles; `LabOpeningChecks` (now with the strict interface scan: text ≥ 18, buttons reach ≥ 72, one accent, no old banner, dim ≤ 0.4, sheet ≤ 180, every toast shown) and `LabDeviceChecks` (now asserts the banner is 560 on 4:3) both pass. `LabGameChecks` was started but not waited for; the expansion suite was not run. The owner prefers light verification: one quick suite per phase, not every long suite.

Notes from the first version of this section:
Plan: `C:\Users\user\.claude\plans\c-users-user-downloads-qimia-concurrent-valley-of-4bfb7644-73dd-47b2-b61e-8076409262e6.md` (8 phases; art, audio, student test and phone matrix excluded).
- **Done in code (unverified):** redesign windows have ← + Ink title instead of green banner/×, 40% dim (`LabUI.Window`); buttons in redesign screens never below 72 (`LabUI.Size`); `LabUI.Lock` (disabled = 40% + reason toast) and `LabUI.Mark` (pixel icon, since FiraGO has no ★/✓); new icons Star, Hand, Key; ★/✓ removed from text; one-accent and coral fixes (catalogue, map, settings, Heat, NextGlow ring, quiz, investigation, ID stamp, kit burst/−); kit action moved to a bottom Primary; guess tiles 96; HUD full size (no ×0.78), ≡ 88, **lab key** (walks home door by door, `GameHUD.GoHome`), action button shows an icon; `UI/ScreenFade.cs` (Opening uses it; map „სწრაფად" fades); bench push-in 0.4 s with toasts paused; `CompletionCard.Sheet` bottom sheet for the purchase confirm; banner 560 wide on 4:3.
- **Left for Phase 1:** compile in the Editor and fix errors; make `LabOpeningChecks` strict (18 px scan actually failing, accent/button/banner/backdrop/sheet scans, `Notify` enqueued = shown) and the 4:3 banner assert in `LabDeviceChecks`; run all four suites; review screenshots (new 88 px window header may crowd small windows); commit. Moved to Phase 2: ID card sizes (rebuilt there). Moved to Phase 6: the bought item flying to its slot.

## Phase 2 progress (branch `redesign`)

**Everything new runs only while `Opening.Enabled` is true** (the default on this branch). With it off, the old flow (coach, coat, Act 1) runs unchanged. Both old check suites switch it off at start, so they keep guarding the old game.

### Done (compiles in the Editor; not play-tested, no checks run yet)
- **Opening** — `World/Opening.cs`: beats 1–11 as one coroutine per beat. The beat is saved, so a quit resumes at the beat's start. It also holds `Georgian.Genitive` and `StandIn` (a stand-in teacher, Ana and Luka in rooms where the real NPC isn't).
- **Lab stage 1** — `World/LabStage.cs`: the mixing bench, a 12-slot discovery shelf, the dream board with 3 pins, slot A, the 3-item order-board catalogue, the "which liquid is the acid?" investigation, and the exhibition-hall cases.
- **Goal layer:**
  - `Progression/Chapters.cs` (`GoalChapter`, `Exhibit`): chapter 1 is scripted; chapter 2 uses the Act 2 content as options; chapter 3 has its title only.
  - `UI/GoalBanner.cs`, `UI/CompletionCard.cs`, `World/Trail.cs` (a straight line, no A*), `UI/UiTokens.cs`.
  - `Missions.Guide` lets the goal layer own the single target (glows, trail).
- **HUD:** a notify queue (one toast for 2.5 s, held during dialogue and cards, coin gains merged). XP, streak, combo, the mission card, the waypoint and the leaderboard station are hidden.
- **Dialogue:** a bottom sheet (180 tall, 128 px portrait, Body 24) and the 3-option teacher menu. `TeacherDialogueUI.Advance()` is public for checks.
- **ID card:** `CharacterCreationUI.OpenIdCard` with a dice name (an empty name is never refused) and the "I already know chemistry" toggle.
- **Save v4:**
  - A v3 save is copied to `save_v3_backup.json` and the game starts fresh; the old `Migrate` and `UpgradeLayout` are deleted.
  - New fields: `openingBeat`, `chapter`, `exhibits`, `rank`, `labStage`, `slots`, `tools`, `stamps`, `nothingTried`, `hairStyle`, `knowsChemistry`, settings, `playSeconds`.
- **Play-time day:** `SchoolCalendar.PlayClock`: 1 day = 540 s of play, 08:00–20:00.
- **Ranks come from exhibitions:** `LabProgress.RankTitles`; `ReputationLevel` = `rank` in the redesign.
- **Economy:** first discovery 10 (+2 for a right guess), the opening foam 25, first "nothing happens" 2, repeats 1, exhibit pinned +15. Orders are hidden until rank 1.
- **Dev coins:** the 10k fresh start is now behind the menu item *Chemistry Lab → Dev playtest mode*, **off** by default.
- **Old flow off in the redesign:** Act 1 props, the coach and the old welcome lessons don't run. Act 2 props are gated by `chapter >= 2`.
- **Checks:** the old suite now expects "v3 save → fresh + backup" instead of the v1 migration.

### Done 2026-12-03 (steps 2A and 2B.4, 2B.6)
- Both old suites pass unchanged (`LabGameChecks.Run`, `LabExpansionChecks.RunInMainLab`).
- **`Editor/LabOpeningChecks.cs`** walks the opening from a fresh save (dev coins off) to the chapter-2 banner in ~95 s and passes. Run it like the main suite: `-executeMethod LabOpeningChecks.Run`; result in `Logs/opening-checks-result.txt` (with a beat-by-beat log), marker `LAB_OPENING_CHECKS_PASSED`.
  - Asserts: every beat advances within 150 s, ≥ 40 coins at the shop (79 today), one overlay at a time (closing windows excluded; the dialogue sheet is itself a `LabWindow`), the toast queue drains, chapter 2 + "ელემენტების გალერეა" banner, rank ≥ 1, 3 pins, shelf ≥ 3, no runtime errors.
  - It predicts the wrong bottle first, so a wrong guess stays solvable.
  - Screenshots: `Logs/LabScreens/opening-01…12.png` and `opening-end.png`.
- No blockers found. Layout fix: the chapter-1 exhibit cases were drawn over the hall's old stands; they now sit at y 2.9.
- Not looked at yet: chapter-2 cases (x 5.5–9.5) may hit the glass cabinet at the hall's right; check when a chapter-2 exhibition is walked.

- **TMP ≥ 18 scan (2B.5)** in `LabOpeningChecks.ScanText`, every tick: fails on text under 18 (or auto-size min under 18) in the banner, the toast, the dialogue sheet, completion cards, the order board and the investigation; everything else is listed as a warning in the result file (66 today: mostly the old mix bench and ID card, plus the HUD's "ქიმქოინები" caption at 10 and the action button at 11).
  - Fixes it found: every window title now auto-sizes down to 18 (was 16), the window "×" is 18–24 (the shared button label stays 13–19 for old windows), and the investigation's two buttons are 18–24.

- **Step 2C (done):**
  - Hallway doors show one-line purposes on the door (`SchoolAreas.PurposeOf`, the 02 beat 11 lines; the arrival toast uses the same line). Shown from the start of the redesign, not revealed at beat 11.
  - The lab bench rocks for 3 s with the 60 s "try vinegar and soda" hint (`LabStage.Wiggle`).
  - The ≡ journal button sits top-left in the redesign.
  - `LabOpeningChecks` now also visits the hallway and asserts the four door purposes (`opening-hallway.png`), and takes `opening-bench.png`.
- **Screenshot fix (the "bench renders small" mystery, 05 §7):** batch mode's screen is 640×480 (canvas scale 0.5) and `LabGameChecks.Snapshot` rendered into a 1280×720 texture without re-running the `CanvasScaler`, so every centred window came out half size. The snapshot now re-runs the scaler; in the game the card's own fit is 0.99. Not a game bug, so nothing carries into `BenchScene`.

**Step 2D — Gate (owner):** review the beat screenshots `Logs/LabScreens/opening-*.png` (or play the opening in the Editor) before Phase 3 lands.

## Phase 3 — the vertical slice (code done; art, audio and device pass left)
Everything below runs only with `Opening.Enabled`; the old flow keeps the old windows.
- **`UI/BenchScene.cs`:** the full-screen bench frame (04 §2): ← back, name, "ვირტუალური ცდა", tool buttons, a book button, the stage, a guess row shown by alpha (the stage never jumps), a sideways tray. `BenchScene.Screen` is the plain full-screen page (used by the catalogue).
- **Mixing bench on it** (`MixBenchUI.OpenScene`): 112 px jars, the guess row appears after two jars and **the guess itself mixes** (no mix button). `FullScreen` tells checks the bench is the scene, not an overlay. Orders are not shown on the bench (a mix still fills them).
  - The six signs stay as six guess buttons (the design lists five; "dissolves" results exist, so it stays).
  - The reaction strip plays inside the stage (`ChemFx.Reaction(..., scale)`, 1.01–1.5× by stage height, text still ≥ 18), then the shared **discovery card** (`CompletionCard.Discovery` with a flask picture). The opening's foam keeps its scripted card.
- **Heat:** the burner adds a „გაცხელება" button; three heat-only results (`heat:` IDs, `Mixing.Find(a, b, heat)`): baking soda decomposes (gas), sugar dissolves far more, salt barely changes. The burner card line now says Heat appeared.
- **Catalogue** (`LabStage.Catalogue`): full screen, coins top-right, three 320×400 cards with the price on a Primary button, and a **purchase confirm** card („იყიდი?" → „ვიყიდი" / „არა" back to the board).
- **ID card:** six hair styles (`PlayerAppearance.HairSprite`, a tinted overlay at the sheet's 8 px/unit, on the player and the photo; saved in `hairStyle`) and a rank stamp on the photo. shortcut: one hair sprite for all eight facings until the character art.
- **`Editor/AssetQC.cs`** (08 §2 checks 1, 2, 5 plus Point/uncompressed import) over `Assets/Art/Redesign`, with a self-test. The palette rule is skipped until `Assets/Art/Redesign/palette.png` (the 48-colour strip from the reference sheet) exists. Run `-executeMethod AssetQC.Run`; marker `ASSET_QC_PASSED`.
- **`LabOpeningChecks`** now also buys through the board and confirm, checks the bench text strictly, lights Heat and expects `heat:soda+water`, picks hair style 2 on the ID card, and saves `opening-catalogue / -discovery / -bench / -heat / -idcard.png`.
- **Screenshot caveat:** batch mode's screen is 4:3, so the strip is sized for a taller stage than the 16:9 screenshot shows and looks oversized there; on a 16:9 phone it fits (≈1.28×).
- **Left in Phase 3 (needs the owner or an artist):** the reference sheet and palette, character/lab/bench art under `Assets/Art/Redesign/`, the Priority 1 sounds, and the device pass (60 FPS during the foam, notches, force-kill at each beat). `09` build checks 6, 7, 8 and 9 are open until then. Then Phase 4, the student test.
- Not built (judged not needed yet): a separate `ExhibitionScene` (the cutscene lives in `Opening.Exhibition`), drag-and-drop on the bench (tap-to-select works), a bottom-sheet confirm (a centred card for now).

## Phase 4 — student test (owner; not run)
- Phase 4 is people work (`11`): two groups of 5–8 students, parent consent, an observer, the pre/post quiz. Nothing in code replaces it, and **no results exist**; `playtest-01-results.md` must not be written before the test.
- A release APK of the current redesign is at `Builds/Android/ChemistryLab.apk` (built from the Phase 5 code; no dev restart button). The design wants the test after Phase 3's art and device checks; testing the flow on placeholder art is the owner's call (the "looks" rating would then mean little).
- Not prepared yet: the Georgian observer kit (script, consent form, per-student sheet, quiz in two orders).

## Phase 5 — benches 2–6 and the UI system everywhere (code done)
- **Every kit bench is full screen in the redesign** (`KitBenchUI.OpenScene` on `BenchScene`): parts in the sideways tray (112×160), the stage drawings in a 420×330 box scaled to the stage, recipe top-left, the action and "clear" in the top bar, no guess row. Finds use the shared discovery card; atoms skip the old element reveal there.
  - Hero benches: atom forge (`Kits.Atoms`), molecules (`Kits.Molecules`), colour lab (`Kits.Potions`), solutions (`Kits.Solutions`), flame and light (`LabKits.Analysis`). Each has its **model chip** (04 §4–8) on the stage; a tap opens one explanation card.
  - **Folded kits** open as top-bar modes from chapter 4 (`KitBenchUI.FoldChapter`): colour lab → colour race (`Paper`); solutions → heat dial (`Thermo`), filter (`Membrane`); flame → spectroscope (`Spectro`); mixing → balance, balloon valve, speed. They are the same kits on the same frame, not new mechanics.
  - Not built: the per-bench drag interactions of 04 §4–8 (tap-to-add works everywhere), the mixing chip on ionic results, the "vary" side-by-side flasks. The old kit windows stay for the old flow until the flag goes (09 §5).
- **18 ref-px everywhere:** `LabUI.Text` raises screen text to ≥ 18 and adds the text-size step; button labels are 18–20; every auto-size floor and `<size=…>` tag under 18 in `Scripts/UI` was raised. World labels keep their size. The opening check's text scan is now **strict on every screen** it visits.
- **Journal hub (≡)** in the redesign (`UI/JournalHub.cs`): Ideas, Collection, ID card, Map, Settings.
  - **Map:** rooms as cards, open ones coloured, locked ones grey with the rank they need; "მაჩვენე" sets the trail (`Opening.MapPin`), "სწრაფად" moves to the room (no fade yet).
  - **Settings:** music/ambience, effects, voice blips, reduce motion (no bounces, sparkles, confetti or window spring), left-handed (stick right, action button left), text size +0/+2/+4 (applies to screens opened after), save info and the one known licence. Camera shake has no setting because the game has none.
- **Checks:** `LabOpeningChecks` also builds one find on each hero bench, opens the colour race from the colour lab at chapter 4, and visits the journal, map and settings (left-handed is asserted). It takes ~145 s (~160 s with the Phase 6 steps). A race in the check (the demo bench opening before the pair was queued) was fixed.
- `Docs/redesign/asset-log.csv` exists (header only) for the art provenance the release checklist needs.

## Phase 6 — rooms, lab stages 2–4, zones, A* (code done; art and device pass left)
- **Grid A*** (`World/GridPath.cs`): half-unit cells built on demand around start and goal, tested lazily with `Physics2D.OverlapBox` (body size + 0.1, triggers ignored), 8-way with no corner cutting, string-pulled to corners. A blocked goal moves to the nearest open cell within 2 units. `GridPath.SelfTest()` (wall with a gap / closed wall / open floor).
  - Tap-to-walk follows the route (`PlayerController.Route`); the old sidesteps stay as the fallback for things that moved, and the route is re-planned after a sidestep.
  - The footprint trail follows the same route, re-planned twice a second.
- **Lab stages 2–4** (`LabStage.BuildStage`, rebuilt when stage, rank or mezzanine count changes). Stage = expansion level + 1, saved in `labStage`. Expansions cost **300/600/900** at ranks **2/3/4** in the redesign (old flow keeps 200/450/800).
  - Stage 1: dusty boxes, a cobweb, a bare bulb (gone from stage 2).
  - Stage 2: a second bench (opens the molecule bench), a reading nook (armchair, lamp, side table, rug), the periodic wall.
  - Stage 3: the mezzanine shelf (finds 13–36), the display wall (one photo per exhibition), a molecule rack, a plant corner.
  - Stage 4: a brass spectroscope and telescope, a crystal display, the trophy alcove (one per exhibition), string lights.
- **Zones with slots** (`PersonalLab.Zone`, `ZoneSpots`, `ZoneOf`, `Spot`): in the redesign a placement's `row` is the zone and `column` the slot. Work 1→4, storage 1→3, cozy 0→3, display 1→4, wall 2→4. The workshop's layout tab lists zones; tapping a slot shows only items that fit.
  - Deviations from 07: display has 1 slot at stage 1 (the bronze trophy needs a home); the wall zone stops at 4 slots (the back wall is full). Stage 2's room ends at x 17, stages 3–4 at x 25. Floor style stays in the style shop.
- **Rooms (redesign only):**
  - Hallway: each door has its colour and icon (storage mustard/crate, reading brown/book, greenhouse green/leaf, exhibition gold double door/star); a **trophy wall** (`TrophyWall`) fills one cup per exhibition.
  - Exhibition hall: the old 4 stands are replaced by a curtained stage (right of the door) and **6 groups × 3 cases** (`LabStage.CasePoint`), dark until the chapter's exhibition, then lit with the exhibits and a banner. The centre aisle stays clear for the cutscene.
  - Classroom: the teacher's corner (desk, mug, papers, plant; `SchoolLayout.TeacherCorner`) and a half-finished experiment bubbling alone (`SchoolLayout.HalfExperiment`).
  - Storage: Ketevan's counter with a bell is the focal point and sells/gives the day's materials from its front.
  - Greenhouse: stepping stones from the door.
- **Checks (all three suites pass, run in the open Editor through the Unity MCP):** `LabOpeningChecks` now also: runs the A* self-test; asserts the trophy wall and lit cases; visits every room and asserts an A* route from the door to every interactable and door (`room-*.png`); expands the lab to stages 2, 3, 4 (prices, ranks, stage pieces, boxes gone, zone placement and refusal, slot counts) with routes and `lab-stage-1…4.png`; opens the zone plan (`lab-zones.png`, text scanned).
- **Not done (needs the owner or an artist):** character art (24×36 base, signatures, animations, 64 px portraits, the remaining classmates), the hand-made room art (station silhouettes, curved greenhouse beds, the hall's art), re-paletting the procedural art to the 48-colour palette (needs `palette.png`), a 30% shorter hallway (07 leaves the length open until routes are tested with people; every hallway prop and NPC spot uses fixed x), the classroom back door, the brass door sign, Levani's spot, the map's fade for „სწრაფად", and FPS on a device. Room screenshots need the owner's review (`Logs/LabScreens/room-*.png`, `lab-stage-*.png`).

## Phase 7 — chapters 2–6, mysteries, economy, olympiad, ending (code done)
- **Chapters 3–6** (`Opening.DefineChapters`, 6 options each, any 3 make the exhibition). Done tests read real state: kit finds (`kit:<kit>:<find>`), mix results, mystery flags, research projects, friendship. Each option's `Target` drives the trail.
  - 3 Molecule models: water, CO2, methane, five molecules („ფორმულის თამაში" became "build 5 molecules"), triple bond (N2/HCN; 03's "three bonds"), Nika's breath.
  - 4 Reaction festival: four types (decomposition, neutralisation, exchange, displacement — the mixing set has no synthesis), balance ×3, speed ×2, balloon (valve), Nika's battery, Luka's challenge (3 questions).
  - 5 Greenhouse and crystals: my crystal, saturated (saturated + syrup), pH rainbow (6 potions), colour race, the steam wheel (boil on the thermostat; the wheel lands in the lab on pin), the yellow basil.
  - 6 Grand Science Fair: big investigation (any research project), olympiad (10 questions from `ChemistryChallenges.General`), top five (pick 5 discoveries), Levani's expedition, whole school (4 classmates at friend level 2+).
  - Chapter 2 also gets Mariam's mineral. Chapter 7 is free play (banner „თავისუფალი კვლევა", ★).
- **Ranks** per `GoalChapter.Rank`: 1, 2, 3, 4, 4 (chapter 5 keeps the rank, its own line and card), 5 at the fair. Exhibition rewards 50/100/150/200/250/500.
- **Mysteries** (`Progression/Mysteries.cs`): 5 classmate mysteries in the acid test's Predict → Test → Conclude frame (`LabStage.Investigate`), 30–50 coins, no purchase gates. A wrong guess still solves.
- **Notes board** in the lab (`LabStage.OpenNotes`, between the dream board and the bench): lists the current goal's board tasks (mysteries, quizzes, top five, research) with „დაწყება". It only shows while a task is open.
- **`UI/QuizScreen.cs`**: full-screen question rounds with shuffled choices and a "why" after each answer, no fail state (three closing tiers), and the top-five picker.
- **The fair and the ending**: judges' lines from the player's top five, olympiad score and friends (`Opening.JudgeLines`, three tiers, always first place); the legend stamp; a credits card listing every exhibit per chapter; then free play.
- **Economy**: first finds pay atom 8, molecule 12, flame/spectrum 10, crystal/solution 12 (`KitBenchUI.PayFor`; old flow stays 6). Orders stay 12 × 3 a day.
- **Deleted**: `TeacherQuests.cs`, `WeeklyLeaderboardManager.cs`, the leaderboard window and station, the weekly crown settlement, XP (`dailyXP/totalXP/xpGoal`, `AddXP` → `Touch()` which only keeps the streak, the HUD XP ring and goal picker, XP in lesson rewards). The old HUD's XP card now shows the rank. The `weekly_crown` cosmetic asset still exists but can no longer be earned.
- **Checks:** `LabOpeningChecks` now continues after Phase 6 through chapters 2–6, the fair and the ending (~200 s). Mysteries, quizzes, the top five and the notes board are driven through their buttons; bench finds already covered by Phase 5 are recorded directly. It asserts ranks, the legend stamp, free play, the steam wheel, 18 lit cases, all 5 mysteries, olympiad 10/10. It also logs coins per chapter against the 03 §7.3 estimate.
  - **Coin log (scripted minimal path: 3 exhibits a chapter, no orders, no repeats):** earned 175 / 230 / 285 / 340 / 595 in chapters 2–6 against the estimate's 580 / 765 / 995 / 1270 / 1825 (which assumes ~70% of optional content and orders). Even the minimal path can afford each expansion in its chapter only with savings (coins at chapter 3 start: 343 vs 300). Re-run with real timings after a student test.
- **Not done:** streaks still exist inside the old flow (A3 wants them gone; the redesign HUD already hides them), Mastery stays internal, the "orders top-up to 50%" tuning option, a story beat per classmate per chapter, Ketevan's tool shop (flame bench 80, spectroscope 60, molecule kit 90, colour lab 120, solutions 150 — the hero benches are free classroom stations today), hearts gate for mysteries (2 hearts), stamps beyond the legend, credits as a montage (a card for now).

## Phase 8 — device and performance pass (no-phone part done; the matrix needs the owner's phones)
- **`Editor/LabDeviceChecks.cs`** (new suite; run `LabOpeningChecks` first, then `LabDeviceChecks.Run`, result `Logs/device-checks-result.txt`, marker `LAB_DEVICE_CHECKS_PASSED`):
  1. **Force-kill resume** (11 §9 "force-kill at each beat resumes"): `LabOpeningChecks` now copies the save on disk every 6 s to `Logs/resume/NNN.json` (33 points from beat 1 to the fair). Each one is loaded into a fresh Play session. The check asserts no errors, the same beat (the demo restarts by design), chapter, coins, finds and exhibits, a goal on the banner, and a sane player position.
     - **Bug found and fixed:** resuming at beat 4+ threw in `ClassroomCamera.UpdateView`, because `LabGame.Awake` moved the player into the lab before the camera's own `Awake`. The camera reference is now fetched lazily.
  2. **Layout** at 16:9, 20:9, 4:3 and a 19.5:9 phone with a left notch, rounded corners and a gesture bar (`SafeInset.Simulated`). Every safe-area element and an open card must sit inside the safe area. Pictures are in `Logs/LabScreens/device-*.png`.
  3. **Cost per frame** in the lab, at the bench and in all six rooms: game-only garbage (profiler hierarchy, Editor excluded) and player-loop ms. The budget is ≤ 1 KB of garbage a frame standing still.
     - **Before:** 2.4–4 KB a frame (12 KB with the Editor's own garbage).
     - **After:** 0.4–0.9 KB.
     - **Fixes:**
       - `Focus.Current` is worked out once a frame, and ranks use the cached kind.
       - `Focus` reads kind/objective every ~0.6 s, and not at all while a window is open.
       - `Trail` reads the target 4× a second and re-plans A* only while the player moves.
       - `PersonalDecor` updates shelves and watering twice a second.
       - `AmbientAudio` reads Calm once a second.
       - `ActTwo` reads its flags twice a second.
       - `SchoolNPC` thinks once a second.
     - Editor loop times: 1.5–2 ms in rooms, ~4 ms at the bench. These are for comparison only, not phone numbers.
  4. **Offline:** no networking API anywhere in `Assets/Scripts`.
- **Release APK** (`BuildChemistryLab.RunAndroid`, IL2CPP ARM64, no `CHEMLAB_DEV`): `Builds/Android/ChemistryLab.apk`, for the owner’s phone tests (33.4 MB on 2026-12-04).
- **Not done (needs phones):** the 11 §9 matrix itself:
  - boot < 10 s and ≥ 30 FPS on a low-end Android (2–3 GB);
  - 60 FPS on a 2022 mid-range phone;
  - a real notch phone and a 4:3 tablet;
  - force-kill on the device;
  - 30-minute battery drain;
  - airplane mode.

  Record the results in `Docs/redesign/` next to the playtest results. Other gaps:
  - SchoolNPC's think still allocates ~250 B a frame on average, from schedule strings.
  - The bench's loop time is the highest; profile it on a phone first.

**Open questions still standing:**
- The teacher's name (she says only „მასწავლებელი").
- The genitive rule needs a teacher's review.

## Repo state
- **Branch:** `redesign` (from `life-sim-expansion`). Nothing is pushed.
- **Never commit these** (local changes only):
  - `Assets/Art/Fonts/FiraGO/TMP/FiraGO-Regular.asset`
  - `Packages/manifest.json`
  - `Packages/packages-lock.json`
  - `ProjectSettings/EditorSettings.asset`
- Redesign work from Phase 2 on goes on a new branch, `redesign`.
- **Editor path:** `D:/unity/editors/6000.6.9f1/Editor/Unity.exe`.

## How to verify
- **In the open Editor**, not in Play mode: call `LabOpeningChecks.Run()` (about 4½ minutes). It plays the whole game on a throwaway save.
- **With the Editor closed:**
```bash
"/d/unity/editors/6000.6.9f1/Editor/Unity.exe" -batchmode -projectPath "D:/UnityGame/chemistry game" -executeMethod LabOpeningChecks.Run -logFile <log>
```
- **Pass:** `LAB_OPENING_CHECKS_PASSED` in the log, `PASS` in `Logs/opening-checks-result.txt`. Screens go to `Logs/LabScreens/`.
- **`LabDeviceChecks.Run`** adds screen shapes, resumes from the saves the first suite left in `Logs/resume`, and garbage numbers.

---

# Part A — The redesign: changes that have to be made

**Why.** A playtester finished the first table and asked **"So what now?"**. The code trace (`Docs/redesign/00` §2) shows why:

- **The completion message is lost.** The first mix completes mission 1, then `Missions.Refresh` sends two toasts in the same frame. `GameHUD.Notify` has no queue, so "Mission done" is overwritten at once.
- **The bench hides the HUD and the teacher is silent.** The bench stays open behind an 80% backdrop that covers the HUD.
- **Four cues point four ways:**
  - the HUD card says "hazards 0/3";
  - the "მისია" (mission) waypoint points at a cart;
  - the coach says "talk to the teacher";
  - the teacher shows "!" for an *optional* tour.
- **Coins, the lab and the fair are never explained in the main path.** They are only in that opt-in tour lesson.
- **The lab comes late.** It appears in mission 5.
- **Too many systems at once:** about 24 in the first 10 minutes.
- **The Editor start breaks the economy.** Editor playtests start with 10,000 coins, which makes every reward meaningless.

**New identity** (`01`): *You're the newest student at a chemistry academy, with your own little lab: discover reactions, fill your lab with your finds, help your classmates, and earn your place at the school's Grand Science Fair.*
- **Fantasy:** "შენი ლაბორატორია. შენი აღმოჩენები." (Your lab. Your discoveries.)
- **Core loop:** discover → keep it (shelf + coins) → buy a tool → bigger discoveries → show them at an exhibition → rank up.
- **Pillars:**
  1. a surprise every minute;
  2. everything you find, you keep and see;
  3. one clear goal, many free choices;
  4. phenomenon first, words second;
  5. phone-first and cozy.

**Owner decisions already made:**
- **Art:** a mix. Characters, hero benches and the lab come from an artist or AI; floors, walls, light and small props stay procedural.
- **Activities:** 6 excellent benches.
- **Saves:** a fresh start is fine (no migration).
- **Docs:** live in `Docs/redesign/`.

**Still open:**
- **The teacher's name.** She is unnamed in code; the proposal is „ქალბატონი ნათია" (Ms Natia).
- **The Georgian genitive rule for typed player names** (for "X's lab"). It needs a teacher's review.
- **How the lab connects to the classroom.** The proposal is a back door; whether it fits is **[Unknown]**.

## A1. New opening (`02`). Replaces the coach, the welcome talk and the Act 1 chores

The opening is 12 beats over about 15 minutes. It is driven by a new `World/Opening.cs`, behind a flag `Opening.Enabled` until the slice passes the student test.

| Time | Beat | Code impact |
|---|---|---|
| 0:00 | Boot straight into the live classroom; no menu on first launch, no HUD | `LabGame` boot: no character-creation call first |
| 0:05 | The teacher waves; a footprint trail; a joystick hint only after 3 s idle | New `Trail` |
| 0:30 | **Hero demo:** elephant toothpaste (peroxide + yeast, `Mixing.cs:98`), in a full-screen bench; guess, eruption, molecule strip at 2× | `BenchScene` + `MixingBench` (Phase 3; Phase 2 uses the old bench window) |
| 2:15 | First discovery card, **+25 coins** (a one-off opening bonus), the coin counter appears | Reward path in `LabProgress` |
| 2:30 | „ასეთ ცნობისმოყვარე მოსწავლეს საკუთარი ლაბორატორია ეკუთვნის." The teacher walks the player to **their lab**; the foam jar goes on shelf slot 1 | Lab reached in the opening, not mission 5 |
| 4:00 | **The ID card** = character creation (name with a dice button; skin; **6 hair styles (new)**; hair colour; coat colour); the "ქიმია უკვე ვიცი" (I already know chemistry) toggle | New `IdCardUI`; new save field for hair style |
| 5:00 | **Goal set:** „პირველი გამოფენა — 1/3" (First exhibition 1/3) on the new banner; 3 pin spots on the dream board | `GoalBanner`, `Chapters.cs` |
| 6:00 | Free mixing at the lab bench, 7 starter jars (vinegar, soda, lemon, water, chalk, yeast, sugar); wiggle hints after 60 s | — |
| ≈7:00 | 2nd discovery → **full-screen catalogue with 3 items:** burner 40, cabbage indicator 40, magnifier 30. The item lands on fixed slot A | Re-skinned plan stand |
| ≈9:00 | **Ana knocks.** If the player owns the indicator, a colour result becomes exhibit 2 and Ana becomes a friend; otherwise she leaves a sticky note | Scripted visit (not the life-sim schedule) |
| ≈12:00 | **Mini-investigation „რომელი სითხეა მჟავა?"** (Which liquid is the acid?): bottles ა/ბ/გ = water / vinegar / soda water. Test with the indicator, or with soda lent by the teacher. No purchase gate | `ResearchProjects` stages in investigation mode |
| ≈14:30 | **First exhibition cutscene:** 3 spotlit cases, Luka's cameo, rank-up ახალი მოსწავლე → ლაბორანტი (New student → Lab assistant), +50 coins, a bronze trophy | New `ExhibitionScene` |
| 15:30 | **Next goal:** „ელემენტების გალერეა — 0/3" (Elements gallery 0/3), with 3 idea cards (atoms, flames, Mariam). Room doors get signs. Orders appear (optional) | Chapter 2 data from `ActTwo` |

**Rules:**
- No form before play.
- No forced tap sequences; the only exception is the single peroxide drag.
- Hints wait 5 s in the opening and 30 s later.
- At most 2 lines per dialogue page.
- One goal, one step, one trail.
- Tapping the teacher always offers „რა ვქნა ახლა?" (What should I do now?).

**Saves:** the game saves at each beat boundary. After beat 3 it always resumes in the player's lab.

## A2. Goal and objective layer (`02` §6, `03` §1, `05`)

- **New `Progression/Chapters.cs`.** Chapter → Goal (exhibition) → 5–7 exhibit options (each `MissionStep`-shaped: `Text`, `Done`, `Target`) → 3 needed.
  - `Missions.cs` stays as the engine.
  - The chapter list replaces the flat `Missions.All` order.
- **New `UI/GoalBanner.cs`** (top-centre, 640×104).
  - It shows the goal in 32 px and the step in 20 px, with progress pips.
  - Tapping it gives „მაჩვენე" (Show me): a camera pan plus the trail.
  - It replaces the top-left objective card in `GameHUD`.
- **New `UI/CompletionCard.cs`.** It replaces the "Mission done" and "New mission" toast pair:
  - what you did and what it unlocked;
  - **„წავიდეთ"** (Let's go): a pan plus the trail, never an auto-walk;
  - **„კიდევ ვიკვლევ"** (I'll keep exploring).
- **Notification queue in `GameHUD.Notify`.** One toast at a time for 2.5 s. Paused during dialogue and cards. Coin gains merge.
- **New `World/Trail.cs`.** Footprints work across rooms via doors. It replaces the classroom-only „მისია" waypoint arrow.
- **Ideas page** in the journal: at most 3 optional suggestions (exhibit options, a classmate beat, an order, a discovery hint). It is **never on the HUD**.

## A3. Progression and economy (`03`)

**Meters kept (5):** coins, rank, discoveries, friendship (0–5 hearts), lab level.

**Remove or hide:**

| Item | Action |
|---|---|
| XP, `dailyXP`, `totalXP`, `xpGoal` and the HUD goal ring | **Remove** (hidden in Phase 2, deleted in Phase 7) |
| `Progression/TeacherQuests.cs` | **Remove** |
| Daily goals with a streak | Become optional "today's ideas", **no streak** |
| Mastery | Hidden, internal only |
| Reputation as a number | Replaced by rank |
| `WeeklyLeaderboardManager` HUD | **Remove**; Luka's rivalry replaces it |
| Badges | Become up to 12 stamps on the ID card; no pop-ups in the first hour |

**Ranks come only from exhibitions:**

| Rank | Georgian | Earned at |
|---|---|---|
| New student | ახალი მოსწავლე | Start |
| Lab assistant | ლაბორანტი | Chapter 1 |
| Young researcher | ახალგაზრდა მკვლევარი | Chapter 2 |
| Experienced chemist | გამოცდილი ქიმიკოსი | Chapter 3 |
| Young scientist | ახალგაზრდა მეცნიერი | Chapter 4 |
| School Legend | სკოლის ლეგენდა | Grand Fair |

Replace the current rank titles and thresholds in `LabProgress`.

**Six chapters, each ending in an exhibition** (no calendar deadlines):

| # | Chapter | Content |
|---|---|---|
| 1 | First exhibition | The opening |
| 2 | Elements gallery | Act 2 content: atoms, mystery boxes, flames, Mariam |
| 3 | Molecule models | Molecule builder; **lab expansion 1** |
| 4 | Reaction festival | Types, balancing, rates, Nika's battery mystery, Luka; **expansion 2** |
| 5 | Greenhouse and crystals | Solutions, crystals, pH, chromatography; the **Act 1 steam wheel** returns here; **expansion 3** |
| 6 | Grand Science Fair | Olympiad (the old `ChemChallengeUI` content), the ending, free play continues |

**Recycle the Acts:**
- Act 1 hazards and states → **cut** from the main path (the states visuals become explanation cards).
- The steam wheel → chapter 5.
- Act 2 → chapter 2 exhibit options.

**Economy (proposed):**
- **Income:**

  | Source | Coins |
  |---|---|
  | First mix discovery | 10 (+2 for a right guess) |
  | First "nothing happens" result | 2 |
  | Repeat | 1 |
  | First atom | 8 |
  | First molecule | 12 |
  | First flame | 10 |
  | First crystal | 12 |
  | Exhibit pinned | +15 |
  | Mystery | 30–50 |
  | Order | 8–20, **at most 3 per in-game day** |
  | Exhibitions (chapters 1–6) | 50 / 100 / 150 / 200 / 250 / 500 |

- **Prices:**

  | Item | Coins |
  |---|---|
  | Flame bench | 80 |
  | Spectroscope | 60 |
  | Molecule kit | 90 |
  | Colour lab | 120 |
  | Solutions bench | 150 |
  | **Expansions** (today 200 / 450 / 800) | **300 / 600 / 900** |

- The hand simulation is in `03` §7.3. **Re-run it with real timings after the slice test.**

**Must change: the day clock.**
- Today `GameSaveManager.Today` = `SchoolCalendar.Now.Date` follows the **real local clock**. So do orders, daily goals, teacher quests and the time of day.
- The redesign needs a **play-time day** (about 8–10 minutes of play), so that nothing needs a daily login.
- Remove streaks, login rewards and any "come back or miss out".

## A4. Six hero benches (`04`). Replace 14 kit windows

**New `UI/BenchScene.cs`:**
- a full-screen painted bench with a 0.4 s push-in and **no dark backdrop**;
- the stage takes about 60%;
- a bottom tray with items of 96 px or more;
- ← back, 📖 book;
- a model chip and the „ვირტუალური ცდა" (virtual experiment) label;
- one overlay at most;
- drag plus tap-tap input;
- failures are funny, never punishing;
- an investigation mode (Predict → Run → Vary → Conclude, 2–3 setups side by side).

**Logic is kept.** The `Mixing.cs`, `Kits.cs` and `LabKits.cs` data and judges stay; only the view changes.

| Hero | Absorbs | Signature moment |
|---|---|---|
| 1. Mixing bench (`MixBenchUI` → `MixingBench`) | Balance (balance-it step), valve (balloon), compare and speed (Vary mode) | Foam, fizz, colour bloom, precipitate "snow" |
| 2. Atom forge | — | The element tile flips onto the periodic wall |
| 3. Molecule builder | — | Atoms with valence "hands"; bonds are drawn; the shape snaps |
| 4. Colour lab | pH potions, indicator, chromatography ("colour race") | A rainbow tube rack |
| 5. Solutions and crystals | Solution pot, thermostat, membrane (filter mode) | Time-lapse crystal |
| 6. Flame and light | Flame test, spectroscope | Flame colour plus its spectral lines |

- **The battery kit** becomes the chapter 4 research mystery. **Gas pressure** is postponed.
- **Research** becomes classmate mysteries played in bench investigation mode:
  - Mariam's mineral;
  - Nika's breath;
  - Nika's battery;
  - the yellow basil;
  - Levani's expedition.
  - There are no purchase gates inside a mystery; classmates lend tools.
- **Delete** the 8 kit UIs in `KitBenchLab.cs` as each bench replaces them.

**[Unknown], to investigate first in Phase 3:** `MixBenchUI` requests 1260×712 but renders about 600×340 in screenshot 61.

## A5. UI system (`05`)

- **New `UI/UiTokens.cs`**, read by `LabUI` builders so every screen inherits the new sizes.
- **Type** (FiraGO, line height 1.25; never below 18; text boxes sized for +40% Georgian length):

  | Token | Size |
  |---|---|
  | Display | 40 |
  | Title | 32 |
  | Body | 24 |
  | Label | 20 |
  | Minimum | 18 |

- **Buttons:**

  | Kind | Size |
  |---|---|
  | Primary | 96 tall |
  | Secondary | 72 tall |
  | Icon | 88×88 |

  Today `LabUI.Button` is 52 tall and `Secondary` is 48.
- **Colours:**

  | Token | Hex |
  |---|---|
  | Ink | #27392F |
  | Paper | #F7EFD7 |
  | Sage | #69C7A4 |
  | Accent | #E8A13A |
  | Coral | #E08566 |
  | Gold | #EFC266 |
  | Night | #1B2A24 |

  Use one accent per screen.
- **Only three screen types:**
  1. world + HUD;
  2. full-screen scene;
  3. bottom sheet (dialogue at most 25% of the height, 128 px portrait, at most 2 lines).
- **Remove:**
  - the green banner and coral × on every window;
  - nested dim layers;
  - the 80% backdrop;
  - the 40%-height dialogue box;
  - the 7-button teacher menu (it becomes 3 options).
- **HUD:**
  - goal banner, top-centre;
  - coins plus the lab key, top-right;
  - the ≡ journal, top-left;
  - the joystick and the 120 px action button at the bottom.
- **Remove from the HUD:**
  - the XP ring;
  - the rank text;
  - the orders strip;
  - the leaderboard;
  - the mission card;
  - the waypoint.
- **Journal hub:** 5 tiles (Ideas, Collection, ID card, Map, Settings). The learning map, the daily board, teacher quests, badges and the mastery screen go.
- **Settings:** text size +0/+2/+4, reduce motion, camera shake off, left-handed mode.
- **New check:** a TMP scan that fails if any active text is below 18.

## A6. Art and rooms (`06`, `07`, `08`)

**Style:**
- 16 px/unit everywhere (fix today's mixed densities);
- 3/4 view;
- a 1 px warm outline #3A2A2A on characters and props only;
- a 48-colour master palette;
- one light direction per room;
- contact shadows;
- **every prop in a cluster**;
- wear paths under routes.

**Characters:**
- A new 24×36 base, replacing the short chibi.
- A signature look per character:

  | Character | Signature |
  |---|---|
  | Nika | Goggles, tool belt |
  | Mariam | Geode pendant, satchel |
  | Ana | Paint apron, beret |
  | Luka | Varsity jacket, medal |
  | Giorgi | Big gloves, hunched |
  | Ketevan | Clipboard, keys |
  | Levani | Travel coat, hat |
  | Teacher | Silver bun, long coat |

- **Animations:** walk 6×4, idle 4, reach 3, cheer 4, think 2, signature 4.
- **Portraits:** 64 px with 6 moods. These replace the 40 px code-painted `Portraits.cs`.

**Personal lab: 4 stages** (8×6 → 12×8):
1. dusty storeroom with a shelf, dream board, order board and slot A;
2. a second bench, a reading nook and the periodic wall;
3. a mezzanine shelf, a display wall and the molecule rack;
4. a golden corner, the crystal display and the trophy alcove.

**Placement: zones with slots** (work, storage, cozy, display, wall, floor) replace the free grid. Map the existing `PersonalLab` catalogue to zones.

**Rooms:**

| Room | Changes |
|---|---|
| Classroom | Break the mirror symmetry; a unique silhouette per station; a teacher's corner; a half-finished experiment; a back door to the lab ([Unknown] whether it fits) |
| Hallway | About 30% shorter; each door has its own colour, sign and icon; the trophy wall fills per exhibition |
| Storage | Ketevan's counter is the focal point; labelled shelves; the Act 2 crates and burner |
| Reading corner | Two clusters |
| Greenhouse | Curved beds, stepping stones, roof light beams, the steam wheel |
| Exhibition hall | A stage plus 6×3 spotlit cases that fill with **your** exhibits; it unlocks at chapter 1, replacing `Reputation = 1` |

**Movement:** add grid A* for tap-to-walk; today there is no pathfinding, only up to 4 sidesteps.

**Assets:**
- **Reference sheet first.** Then QC every asset for palette, pixel grid, scale, outline, light, silhouette, frame alignment and licence. An `Editor/AssetQC.cs` script covers the palette, pixel and outline checks.
- The Priority 1 asset list for the slice is in `08` §3.
- Record each asset in `Docs/redesign/asset-log.csv`.
- **Licences:** replace the unknown-licence tilesets and the 8 WAVs (see Known gaps).
- **Keep procedural:** floors, walls, light, weather, liquids, ChemFx, particles.

**Audio:** per-room ambience (reuse the synthesized beds), a reaction sound set, UI clicks, 4 stings, 3 calm music loops.

## A7. Save (`10` §3)

- `GameSaveData.Current` goes 3 → **4**. A v3 save is **not migrated**: copy it to `save_v3_backup.json` and start fresh, with no error shown.
- **New fields:**
  - chapter index;
  - exhibit pins;
  - opening beat;
  - lab stage;
  - slot contents;
  - hair style;
  - rank;
  - hearts;
  - the "I know chemistry" toggle;
  - settings (text size, reduce motion, left-handed).
- **Dropped fields** (ignored on load): XP, `xpGoal`, teacher quests, streak.
- **The Editor's `FreshStartEachLaunch` + 10,000 `PlaytestCoins`** move behind an explicit dev toggle that is **off by default**, so Editor playtests are honest.

## A8. Code to delete (after its replacement passes the checks)

- `UI/Coach.cs`
- `Progression/TutorialManager.cs` remnants and `TutorialStep.ReadNotebook` (dead)
- The `TeacherGuide` welcome (lines 54–64) and tour lesson (lines 76–89)
- The XP ring and fields
- `TeacherQuests.cs`
- The leaderboard HUD
- `ChemChallengeUI` (its content is parked for chapter 6)
- The 8 kit UIs in `KitBenchLab.cs`
- The `ActOne.cs` chores
- The dead daily quests board (`LabGame.OpenMenu(4)`)
- Two dead `Talk` lines (`TeacherDialogueUI.cs:190-192`)

**Documentation inconsistencies to fix along the way:**
- The coat toast (`TutorialManager.cs:67`, the reaction table) and the coat lesson (`TeacherGuide.cs:71`, the pH table) send the player to different tables.
- Part B below mentions both a 12-line and a 5-line welcome; the code runs the **5-line** one (`TeacherGuide.cs:54-64`).
- The GDD's "monthly inspection" is unverified in code.
- Where Levani stands while the hall is locked is unknown.

## A9. Phases (`10`). Each needs the owner's go-ahead

| # | Phase | Estimate | Done when |
|---|---|---|---|
| 1 | Design docs | Done, **awaiting approval** | Owner approves |
| 2 | Opening + goal layer with placeholder art (`Chapters`, `GoalBanner`, `CompletionCard`, notify queue, `Trail`, `Opening`, basic `UiTokens`, save v4, play-time day, dev-coins toggle, hide XP/leaderboard, bottom-sheet dialogue, new opening check) | ≈1.5–2 weeks | Boot → "Elements gallery" via the new flow; checks pass; the owner reviews a recorded playthrough |
| 3 | Vertical slice: bench-size bug, reference sheet, `BenchScene` + `MixingBench`, `IdCardUI`, lab stage 1, catalogue, Ana, investigation, `ExhibitionScene`, final art + audio, device pass | ≈3–5 weeks (art-dependent) | `09` §3 build checks, incl. 60 FPS on a mid-range Android |
| 4 | **Student test (gate)** | ≈1–2 weeks | Results written honestly in `Docs/redesign/playtest-01-results.md`; if 2+ targets are missed, redesign and retest before scaling |
| 5 | Benches 2–6 + UI tokens everywhere | ≈5–7 weeks | Each bench's automated path; TMP ≥ 18 everywhere |
| 6 | Rooms + characters + lab stages 2–4 + A* | ≈4–6 weeks | Room screenshots reviewed; FPS on device |
| 7 | Chapters 2–6, mysteries, economy, delete the old systems, olympiad, ending | ≈4–6 weeks | Scripted full run; coin log vs the `03` simulation |
| 8 | Device and performance pass | ≈2 weeks | `11` §9 matrix |
| 9 | Content expansion | Ongoing | After a second student test |

- **Total to a release candidate:** about 5–7 months part-time. Art throughput is the largest unknown.
- **Slice player targets** (`11`, targets, not results):

  | Measure | Target |
  |---|---|
  | Can state the goal at about 6 minutes | ≥80% |
  | Reach the lab unaided | ≥90% |
  | Know what coins buy at about 10 minutes | ≥80% |
  | Keep playing | ≥70% |
  | Median fun rating in both attitude groups | ≥4/5 |

- **Release checklist:** `11` §10. It covers the Families policy, "No data collected", licences, a native-speaker proof-read, and no dev button or dev coins in the release build.

---

# Part B — The game as built today (reference)

Everything is built in code at play time from `LabGame.Awake`.

## Architecture
- **`LabGame.cs`:**
  - wiring;
  - menus (keys: Tab, N, B, L, R research, C collection, J noticeboard);
  - runtime cosmetics;
  - the welcome-back message.
- **`Progression/GameSaveManager.cs`:** the JSON save (`chem-lab.json`), compact, atomic, with `.bak`.
  - `Migrate` copies the file to `chem-lab.json.v{old}` and upgrades it step by step:
    - v2 renames a mastery key;
    - v3 calls `ResearchProjects.UpgradeLayout`.
  - **→ v4 fresh start (A7).**
- **`LabProgress.cs`:**
  - reputation (**→ rank by exhibitions**);
  - mastery (**→ hidden**);
  - materials;
  - collections;
  - `SchoolCalendar` (time of day from the local clock; saved daily weather; events).
- **`ResearchProjects.cs`:** 7 projects. Stages: gather → equipment → Predict → run(s) → Vary → wait → conclusion → submit. Also the weekly science fair. **→ classmate mysteries (A4).**
- **`TeacherQuests.cs` (→ remove), `TutorialManager.cs` (→ remove).**
- **`UI/TeacherDialogueUI.cs`:** the shared dialogue box (typewriter, voice blips, camera zoom, `Tour` page hooks, `PointAt` pans, `Snap` picture-in-picture). **→ bottom sheet.**
- **`UI/TeacherGuide.cs`:** 6 tutorial lessons (welcome, coat, tour, lab, school, growth). **→ replaced by `Opening`.**
- **`UI/LifeSimUI.cs`:** research board, collection/progress/storage, noticeboard/fair.
- **`UI/GameHUD.cs`:** compact HUD, `HudFade`, `Highlight`. **→ A2/A5.**
- **`World/SchoolAreas.cs`:**
  - rooms at world x 200–390: hallway, storage, reading, greenhouse, exhibition (`Reputation = 1`);
  - `Room(id)` returns a room root.
- **`World/Classmates.cs`:** 7 NPCs (data + dialogue + `SchoolNPC`).
- **`World/LabAtmosphere.cs`:** lighting, windows, rain, clock, glows, `AmbientAudio`.
- **`World/PersonalLab.cs` + `PersonalDecor.cs`:**
  - a catalogue (equipment + decorations);
  - 3 expansions (200 / 450 / 800, **→ 300 / 600 / 900**);
  - swap-on-place (**→ zones with slots**).
- **`World/DecorArt.cs`:** procedural pixel sprites.

## Missions and opening (→ replaced by A1/A2)
- **Opening today:**
  1. character creation first;
  2. the 5-line welcome talk (today, jars, tables, controls, coat; orders, lessons, previews and the golden desk sit in the optional "tour" talk);
  3. the coat closet: finishes the intro, pays 10 coins, gives `Mixing.StarterKit`;
  4. mission "first_mix".
- **Forced coach** (`UI/Coach.cs`): ring + arrow + caption at joystick → closet → action button → vinegar → soda → guess → mix. Until vinegar + soda is found, the bench accepts only those two jars (`MixBenchUI.Teaching`). **→ remove.**
- **First mission path ("first_mix"):** coat → any potion (`Kits.PotionMade`) → vinegar + soda. The pH table is at (52, 1) beside the closet. The bench shelf grows with discoveries: 7 starter jars, then `Mixing.Unlocks` at 2/4/6/8/10 discoveries.
- **`Progression/Missions.cs`:** ordered missions of steps (text, done rule, world target). The current step owns the HUD line, the objective glow and the waypoint. Completion pays coins, reputation and an optional lab item. Flags are set with `Missions.Set`. **Kept as the engine under `Chapters`.**
- **Act 1** (`World/ActOne.cs`): first_mix → safety → states → steam (`steam_wheel` in the lab) → "my_lab" (enter your lab → buy at the plan stand → use it) → "school_life" (hallway → talk to a classmate → start research).
  - Flags come from `PersonalLab.Travel` (`lab_visited`), `PersonalEquipment` (`lab_bench_used`), `SchoolAreas` travel (`hall_visited`) and `Classmates.Talk` (`met_classmate`).
  - **→ cut from the main path; the steam wheel goes to chapter 5.**
- **Act 2** (`World/ActTwo.cs`, 2026-12-02), appended after Act 1. **→ chapter 2 exhibit options.**
  - **"first_atoms":** build 1, then 3 elements.
  - **"mystery_boxes":** 3 storage crates, flags `box_0..2`.
  - **"flame_colours":** the storage burner, Sr/Na/Cu, flags `salt_0..2`.
  - **"element_gallery":** build 6 elements and fill the hallway display case. Pays +30 coins and +2 reputation; Mariam gives `mineral:fluorite`.
  - **Checks:** `LabGameChecks.ActTwoChecks`, with screens `54-act2-*`.
  - **Older plan:** the plan for Acts 3–6 in `Docs/progression-design.md` is **superseded by `Docs/redesign/03`**.

## Activities today (→ six benches, A4)
- **Mixing bench** (`UI/MixBenchUI.cs`, rules in `Progression/Mixing.cs`):
  - 40 results; product jars (brine, syrup, Cu(OH)2, ZnCl2, FeCl2, CaCl2, plus copper and chalk) act as ingredients;
  - mixing uses 1 of each ingredient (water is free);
  - an empty jar buys one at the storage price;
  - a discovery book with "ingredient + ???" hints;
  - a 4×4 jar grid and 6 guess tiles;
  - a gold "NEW!" card (`Juice.Popup`) on a dimmed backdrop.
- **Orders** (`Progression/Orders.cs`): 3 a day, fixed by **real date**. Each pays 12 coins plus friendship, reputation and XP.
- **Classroom kits** (`Progression/Kits.cs`, `UI/KitBenchUI.cs`):
  - atom forge (wrong neutron counts burst);
  - molecule kit (18 molecules);
  - pH potions;
  - solution pot (11 finds).
  - Finds are collection ids `kit:<table>:<id>`.
- **Lab kits** (`Progression/LabKits.cs`, `UI/KitBenchLab.cs`): balance, thermo, analysis (flame), valve, particles (fruit battery), compare, membrane, chromatography, gas, and the spectroscope (160 coins, `LabKits.SpectrumLines`).
- **`UI/NextGlow.cs`:** a pulsing ring on whatever to touch next inside benches. The book button is a progress bar.
- **`UI/ChemFx.cs`:** the formula parser and ball-and-stick models.
  - **Reaction strip:** atoms fly from reactants to products, so conservation is visible.
  - **Element reveal.**
  - **`ResearchDone` journal page.**
  - **Kept, shown at 2×.**
- **`UI/Juice.cs`:** `Bounce`, `Fly`, reward tiles and the chest. **`UIFx.cs`/`SafeMishaps`:** spills.

## Learning (→ explanations unlocked by discoveries)
- **`Progression/Curriculum.cs`:** 8 chapters, 34 lessons + 8 reviews; gates; rewards; mistakes.
- **`UI/CurriculumUI.cs`:** 4-card Duolingo-style decks (Pick, TrueFalse, Choice, SelectAll, Drag, Blank, Build) and the learning map [M].
- **Lessons are optional today.** Only the advanced quiz floor waits for them.
- **`ChemChallengeUI`:** tiers 1–4 and an exam. **→ parked for the chapter 6 olympiad.**
- **XP:** `dailyXP`, `totalXP`, `xpGoal` 10/20/50 fill the HUD ring. **→ remove.**

## Economy today
- A question reward is paid once (first try). Repeats pay 1, capped at 30 a day.
- The combo is ×1.5 from 3 in a row.
- The exam pays 60, then 15 a day.
- One teacher quest is paid per day.
- Repeat research pays 25%.
- The fair opens after the first project at rank 2.
- **The day comes from the real local clock (`GameSaveManager.Today`).** → play-time day, A3.

## Interaction and controls
- **`World/Focus.cs`:** coloured floor outlines per `Glow` kind. One object is focused at a time (objective → closest → doors → optional).
- **Phone controls** (`UI/TouchControls.cs`):
  - a floating joystick;
  - the "გამოყენება" (Use) button;
  - `TouchControls.Interact`;
  - no player-facing key names.
- **Tap-to-walk:** a straight line with up to 4 sidesteps (`PlayerController.Steer`), and no pathfinding (**→ A\***). Walk speed is 5.25.
- **Menu drawer:** a ≡ button under the coins folds out `GameHUD.RailMenus` (**→ journal hub**). Other menus are world objects (the periodic wall chart, the notebook lectern, the shop/plan stand, the shelf, the cabinet, boards).
- **Touch sizes and safe area:**
  - `LabUI.Button` is 52 tall (`Secondary` 48), with 6 units of `raycastPadding`;
  - `LabWindow` fits windows inside `Screen.safeArea`;
  - the HUD uses `SafeInset`;
  - the target frame rate is 60.

## Look today (→ A6)
- **Compact school:** `World/SchoolLayout.cs` is the single source for classroom and hallway positions.
  - Classroom floor cells are x 32..59 and y -12..10.
  - The hallway is 22 × 8.7, with doors at -9/-4.5/0/4.5/9.
  - `SchoolLayout.P(old)` maps old points into the new room.
  - Change the room there, not in the callers.
  - The scene's tilemaps still hold the old 42 × 35 room; `AcademyArt.RetileClassroom` rebuilds them at play time.
- **`World/AcademyArt.cs`:** classroom planks, wainscot, sage wallpaper, windows, desks, contact shadows, and `AcademyAmbience` (sun shafts, sway, blinks).
  - The Built-in render pipeline is used, so there are no 2D lights.
- **`World/AlchemyArt.cs`:** apparatus racks, pendant lamps, bench clutter.
- **`World/RoomArt.cs`:** a tiled floor and wall per room; `RoomArt.Dress` adds furnishings.
- **`World/CozyLabArt.cs`:** the personal lab look, plus floor, wall and table styles (`labFloor`, `labWall`, `labTable`).
  - **Photo mode** (`PersonalLab.PhotoMode`).
  - **Furniture sets** (`LabProgress.FurnitureSets`, 6 sets).
  - **Animated decor:** lava lamp, Newton's cradle, terrarium.
- **`World/Glassware.cs`:** pastel glassware sprites.
- **`World/Emotes.cs`:** emote bubbles (Wow, Question, Heart, Idea, Note, Sweat). Classmates react to discoveries, greet the player, chat with each other, and work in rooms.
- **Lab visits:** a level 2+ friend visits the lab (`Classmates.LabVisitor`, `LabComment`); there are reply choices after story beats.
- **`UI/Portraits.cs`:** 40 px code-painted portraits in 6 moods, with `Portraits.Guess` per line. **→ 64 px artist/AI portraits.**
- **`UI/UIArt.cs`:** notebook paper, medals, swatches.
- **`LabUI.Frame()`/`Chunky()`:** procedural pixel 9-slices.
  - Windows have a green title banner and a coral ×. **→ A5.**
  - Windows shrink and fade on close.
- **Time of day:** golden morning → neutral afternoon → amber dusk (18–21) → blue night (21–06), from the real clock. Weather is rain or clear only.
- **Classroom:** each table has a coloured mat and an animated signature prop (`StationIdle`); there are no name plates.

## Dev and testing
- **Editor playtest mode:**
  - `GameSaveManager.FreshStartEachLaunch` is true in the Editor: every Play starts fresh with `PlaytestCoins` (10,000);
  - F1–F8 jump to a chapter's lesson, F9 skips;
  - the "DEV: თავიდან" (DEV: restart) button appears in the Editor and in `CHEMLAB_DEV` builds.
  - **→ off by default (A7).**
- **Builds:**
  - `BuildChemistryLab.RunAndroid` builds `Builds/Android/ChemistryLab.apk` (release, IL2CPP ARM64);
  - `RunAndroidDev` builds the dev APK. **Never publish it.**
- **Performance** (`Docs/performance-notes.md`):
  - Only the current room and the lab are active.
  - Per-frame code stays allocation-free; use the cached `SchoolCalendar.DayKey` and `LabProgress.Today`.
  - Hidden rooms use `LabUI.WorldLabel`.
  - `LabUI.Prewarm` loads the Georgian glyphs; `RainPerfProbe.Run` repeats the performance measurements.
- **`ReactionCategory`:** index 2 is Displacement, 6 is Exchange. Append enum values only, because assets store ints.

## Known gaps and risks
- **Asset licences unknown:**
  - the classroom tilesets in `Art/tilesets` (used by the MainLab tilemaps);
  - the 8 WAVs in `Assets/Audio`.
  - **→ replace (A6).**
- **Not shipped:** the AI Teacher/Student sheets, `character-spritesheet.png` and the legacy controllers.
- **The scene still stores the old classroom tiles.** The compact room exists only at play time, so editing the scene by hand shows the old room.
- **Phone tests so far:**
  - One test on 2026-11-30 (release APK): smooth, nothing reported broken.
  - **Not measured:** boot time, memory, battery, a low-end device, iOS.
- **No human playtest beyond one friend ("So what now?").** Pacing and difficulty are untested. No student tests yet.
- **The day and time of day follow the real clock.** The redesign needs a play-time day (A3).
- **Fonts:** FiraGO-Regular (Medium/Bold via its weight table, NotoSans fallback). The TMP assets are about 28 MB each.
- **Georgian text** was hand-reviewed; a native-speaker pass is still needed, especially for the new opening lines.
- **Bash heredocs with apostrophes break** in this environment; write Python edit scripts with the Write tool.
