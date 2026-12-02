# 10 — Technical implementation roadmap

Status: planning document, 2026-12-02. Durations are **rough estimates** for one developer working with the agent. They are not commitments, and each phase is re-estimated before it starts. **No phase starts without your approval.**

Engine: Unity 6000.6.9f1, uGUI built in code, TextMeshPro, procedural art. Branch: `life-sim-expansion` → a new branch `redesign` for Phase 2+.

---

## 1. What is reused, new and removed

### 1.1 Reused as is (or nearly)

| Code | Role in the redesign |
|---|---|
| `Progression/Mixing.cs` | Reagents and 40 results: the mixing bench data |
| `Progression/Kits.cs`, `LabKits.cs` | Data and judges for the hero benches and folded modes |
| `Progression/ResearchProjects.cs` | Stages for investigations and mysteries |
| `Progression/Missions.cs` | The engine under the goal layer (`MissionStep` = exhibit option) |
| `Progression/GameSaveManager.cs` | Save robustness (atomic write, `.bak`). **Bump to v4, fresh start.** |
| `Progression/LabProgress.cs` | Collections, calendar, coins (ranks rewritten) |
| `UI/ChemFx.cs`, `UI/Juice.cs` | Reaction strip (at 2×), juice effects |
| `UI/TeacherDialogueUI.cs` | Typewriter and voice; restyled as a bottom sheet |
| `World/PersonalLab.cs`, `PersonalDecor.cs`, `CozyLabArt.cs` | Catalogue, decor animations (re-mapped to zones) |
| `World/Emotes.cs`, `LabAtmosphere.cs` | Emotes, ambience, day/night |
| `World/SchoolLayout.cs`, `SchoolAreas.cs` | Rooms (re-dressed in Phase 6) |
| `World/Classmates.cs` | Data, schedules, voices (first interactions rewritten) |
| `World/ActTwo.cs` | Chapter 2 exhibit content |
| `Editor/LabGameChecks.cs`, `LabExpansionChecks.cs` | Safety net (opening checks rewritten) |

### 1.2 New

| Component | Purpose | Phase |
|---|---|---|
| `Chapter` / `Exhibit` data (`Progression/Chapters.cs`) | Goal → exhibit options → exhibition; replaces the flat `Missions.All` order | 2 |
| `GoalBanner` (`UI/GoalBanner.cs`) | Top-centre goal plus step; replaces the objective card in `GameHUD` | 2 |
| `CompletionCard` (`UI/CompletionCard.cs`) | Exhibit/step completion with "Go there" and "Keep exploring" | 2 |
| `NotifyQueue` (inside `GameHUD`) | One toast at a time; paused during sheets and cards | 2 |
| `Trail` (`World/Trail.cs`) | Footprint guidance across rooms via doors | 2 |
| `Opening` (`World/Opening.cs`) | Drives `02` beats 0–11; replaces `Coach` and the welcome | 2 |
| `UiTokens` (`UI/UiTokens.cs`) | Type, colour and button tokens read by `LabUI` | 2 (basic), 5 (everywhere) |
| `BenchScene` (`UI/BenchScene.cs`) | Full-screen bench framework | 3 |
| `MixingBench` (`UI/Benches/MixingBench.cs`) | Hero 1 on `BenchScene`, using `Mixing.cs` | 3 |
| `IdCardUI` | Appearance editor and card | 3 |
| `ExhibitionScene` | Hall cutscene and rank-up | 3 |
| `LabStages` + slot zones | Lab stages and placement | 3 (stage 1), 6 (2–4) |
| Benches 2–6 | `AtomForge`, `MoleculeBuilder`, `ColourLab`, `SolutionsBench`, `FlameLight` | 5 |
| Grid A* for tap-to-walk | Pathfinding around clusters | 6 |
| Asset QC script (`Editor/AssetQC.cs`) | Palette, pixel and outline checks | 3 |

### 1.3 Removed or obsolete

| Code | When |
|---|---|
| `UI/Coach.cs` | After the slice passes (flag removed) |
| `Progression/TutorialManager.cs` remnants, `TutorialStep.ReadNotebook` | Same |
| `TeacherGuide` welcome (lines 54–64) and the tour lesson (76–89) | Same |
| XP, `xpGoal`, and the HUD ring | Phase 2 (hidden), Phase 7 (deleted) |
| `Progression/TeacherQuests.cs` | Phase 7 |
| Leaderboard HUD (`WeeklyLeaderboardManager.cs`) | Phase 2 (hidden), Phase 7 (deleted) |
| `UI/ChemChallengeUI.cs` | Parked; its content returns in chapter 6 (Phase 7) |
| 8 kit UIs in `KitBenchLab.cs` | Phase 5, as benches absorb them (data kept) |
| `World/ActOne.cs` chores | After the slice; the steam wheel moves to chapter 5 |
| Dead code: the daily quests board (`LabGame.OpenMenu(4)`), two `Talk` lines (`TeacherDialogueUI.cs:190-192`) | Phase 2 cleanup |
| Editor 10,000-coin start (`GameSaveManager.cs:161-166`) | Phase 2: keep it only behind an explicit dev toggle, **off** by default, so playtests in the Editor are honest |

## 2. Phases

Each phase lists its files, risk, tests and done criteria.

### Phase 1 — Design documents *(this phase)*

- **Output:** `Docs/redesign/00–11`.
- **Done when:** you approve the docs, or request changes.

### Phase 2 — The opening and goal layer, with placeholder art (≈1.5–2 weeks)

- **Files:**
  - new: `Chapters.cs`, `GoalBanner.cs`, `CompletionCard.cs`, `Trail.cs`, `Opening.cs`, `UiTokens.cs`;
  - edited: `GameHUD.cs` (queue, hide XP and leaderboard), `LabGame.cs` (boot path, flag), `GameSaveManager.cs` (v4, dev coins toggle), `Missions.cs` (chapter hookup), `TeacherDialogueUI.cs` (bottom sheet);
  - checks: `LabGameChecks.cs` (new opening walk).
- **Content:** beats 0–11 using the **existing** mix bench window and existing sprites. Only the flow is real.
- **Risk:**
  - medium: `LabGameChecks` uses reflection on names that will change, so update the checks in the same commit;
  - the calendar must run on play time (`03` §7.1 [Unknown]), so verify it first.
- **Tests:** the new automated opening walk; both suites green; an internal playthrough.
- **Done when:** a new player can go from boot to the "Elements gallery" goal using only the new flow, and the checks pass.
- **Gate:** your review of a recorded playthrough before the art starts.

### Phase 3 — The vertical slice: art, mixing `BenchScene`, lab v1 (≈3–5 weeks, art-dependent)

- **Files:** `BenchScene.cs`, `MixingBench.cs`, `IdCardUI.cs`, `ExhibitionScene.cs`, `LabStages.cs`, `AssetQC.cs`; art under `Assets/Art/Redesign/`.
- **First task:** investigate the bench size bug (`05` §7).
- **Risk:**
  - high on art: AI consistency (mitigated by the reference sheet and QC);
  - medium on performance (the foam).
- **Tests:** the slice definition of done (`09` §3), including the device run.
- **Done when:** all `09` build checks pass.

### Phase 4 — Student test (gate, ≈1–2 weeks including arranging)

- **Plan:** see `11`.
- **Done when:** results are written up honestly. If targets are missed: **change the design and repeat** Phases 2–3 where needed. Do **not** scale up.

### Phase 5 — Benches 2–6 and the UI system everywhere (≈5–7 weeks)

- **Files:** the 5 bench classes; `LabUI` builders read `UiTokens`; folded kit modes; remove the old kit UIs as each bench replaces them.
- **Risk:** medium; many screens change at once, so convert one bench per PR-sized commit, with checks.
- **Tests:** each bench's automated path in the checks; the TMP ≥ 18 scan everywhere.

### Phase 6 — Rooms and characters (≈4–6 weeks, art-dependent)

- **Content:** `07` rooms; the remaining classmates (`08` Priority 2); lab stages 2–4 with zones; grid A*; procedural art re-paletted.
- **Risk:** high on art volume.
- **Tests:** screenshot review of each room; walking-route checks; FPS on device.

### Phase 7 — Chapters 2–6, mysteries, economy (≈4–6 weeks)

- **Content:**
  - `03` chapters with exhibit options;
  - the research mysteries;
  - economy values;
  - removing XP, teacher quests and the leaderboard code;
  - the olympiad in chapter 6;
  - the ending.
- **Tests:**
  - an automated "fast player" run through all chapters (scripted);
  - an economy log comparing coins at each rank-up against the `03` §7.3 simulation.

### Phase 8 — Device and performance pass (≈2 weeks)

- **Devices:** a 2–3 GB Android phone, a mid-range phone, a notch phone, a tablet.
- **Metrics:** FPS in benches and rooms, boot time, memory, a 30-minute battery drain, force-kill save tests.
- **Done when:** the `11` §5 device criteria pass.

### Phase 9 — Content expansion (ongoing)

- More mixes, elements beyond Z 20, more mysteries, decor, seasonal calendar flavour.
- Only after Phases 1–8 are complete and a second student test confirms the full game holds up.

**Total to a release candidate:** roughly **5–7 months** of part-time work, dominated by art. **[Unknown]**: art throughput is the biggest uncertainty.

## 3. Save plan

- `SaveVersion` goes 3 → **4**. A v3 save is **not migrated** (your decision: a fresh start). On first launch with a v3 file, the old file is kept as `save_v3_backup.json`, and the game starts fresh. No error is shown.
- **New fields:**
  - chapter index;
  - exhibit pins;
  - opening beat;
  - lab stage;
  - slot contents;
  - hair style;
  - rank (replacing reputation thresholds);
  - friendship hearts;
  - the "I know chemistry" toggle;
  - settings (text size, reduce motion, left-handed).
- **Removed fields:** XP, `xpGoal`, teacher quests, streak. These are ignored on load.

## 4. Testing strategy

| Layer | Tool | When |
|---|---|---|
| Automated flow | `LabGameChecks` (batch mode, Editor closed) | Every phase, before each commit |
| Expansion suite | `LabExpansionChecks.RunInMainLab` under `timeout 580`, look for `LAB_EXPANSION_CHECKS_PASSED` | Every phase |
| TMP size scan | New check | From Phase 2 |
| Asset QC | `AssetQC.cs` | From Phase 3 |
| Device | Manual, with the profiler | Phases 3, 8 |
| Players | Student tests (`11`) | Phase 4, before release |

## 5. Risks across the roadmap

| Risk | Mitigation |
|---|---|
| Losing the working game during the rebuild | The `redesign` branch; feature flags; the old screens stay until replacements pass checks |
| Art inconsistency between AI, artist and procedural assets | The reference sheet, the QC script and one shared palette |
| Checks break on renames (reflection) | Update checks in the same commit as the rename |
| Scope creep | Pillar test (`01` §6); no new systems until Phase 9 |
| The design doesn't fix the problem | The Phase 4 gate; iterate before scaling |
| Georgian text quality | A native-speaker review of all new lines before the student test |
