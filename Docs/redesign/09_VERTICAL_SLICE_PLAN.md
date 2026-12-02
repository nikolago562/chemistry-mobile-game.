# 09 — Vertical slice plan

Status: planning document, 2026-12-02. The slice is the **first 15 minutes** of the new game (`02` beats 0–11), built to final quality. It answers one question with real students: **does the new opening fix "So what now?"**

---

## 1. Why a slice before anything else

- The biggest risk is not technical. It is whether players **understand the goal and want to continue**. That can only be learned by building the opening to near-final quality and watching students play it (`11`).
- Building all six benches, all rooms and all chapters first would cost months before the first answer.
- If the slice fails its targets, the design changes **before** the rest is built.

## 2. Scope

### In

| Area | Content |
|---|---|
| Opening flow | `02` beats 0–11, every line, every hint and recovery rule |
| Goal layer | Goal banner, step line, one chapter (3 exhibits), completion card, queued notifications, footprint trail across rooms |
| Bench | **Mixing bench** as a full `BenchScene`: 7 starter jars + peroxide/yeast demo, guess row, all 5 sign shows, Heat (burner), cabbage indicator, investigation mode for "which liquid is the acid?" |
| Lab | Stage 1 lab with shelf (12 slots), dream board (3 exhibit pins), order board, slot A |
| Shop | Full-screen catalogue with 3 items |
| ID card | Appearance editor (6 hair styles), card print, rank stamp |
| Classmate | Ana: scripted visit, two branches, first heart |
| Exhibition | Hall with 3 cases, cutscene, Luka cameo, rank-up, trophy |
| Next goal | Elements gallery set, with 3 idea cards (each leads to existing content, which may still use the **old** screens) |
| Art | Player, teacher and Ana in the new style; the classroom's back half and teacher bench; the lab stage 1 set; the mixing bench backdrop; the UI kit; ~30 icons |
| Audio | The Priority 1 sound set (`08` §3 item 18) |
| Save | v4 save, beat-boundary saves, resume rules (`02` §9) |
| Checks | The automated opening walk (`02` §11) |

### Out (stays old, or hidden)

- benches 2–6 (the idea cards may open the existing kit screens);
- other classmates' new art (old sprites stay);
- hallway, storage, reading and greenhouse redesigns;
- lab stages 2–4 and placement mode;
- chapters 2–6 beyond the first idea cards;
- the economy beyond chapter 1;
- music (ambience only).

## 3. Definition of done

**Build checks (verified by us before any student test):**

| # | Criterion | How it is verified |
|---|---|---|
| 1 | The opening plays start to finish without blocking | The automated walk in `LabGameChecks` passes |
| 2 | No text below 18 ref-px on any screen in the slice | The TMP scan in the check runner |
| 3 | Never more than one overlay at a time | An assert on every beat |
| 4 | No notification is lost | A queue log in the check |
| 5 | Coins ≥ 40 when the catalogue opens, in the scripted path | Check assert |
| 6 | **60 FPS on a mid-range Android phone** (target device to be named, e.g. a 2022 mid-range Samsung A-series) during the foam eruption | Manual device run with the Unity profiler. **[Unknown]**: not yet tested |
| 7 | Every A/AI asset passes the QC checklist | `08` §2 |
| 8 | Screenshots of all beats are reviewed by eye on a phone | `Logs/LabScreens/opening-*.png` |
| 9 | Force-kill at each beat resumes correctly | Manual test on device |
| 10 | Both existing check suites still pass (with the opening checks rewritten) | Batch mode runs |

**Player targets (measured in the student test, `11`; not assumed):**
- ≥ 80% can state the goal after minute 6;
- ≥ 90% reach the lab door without help;
- ≥ 80% know what coins buy by minute 10;
- ≥ 70% choose to keep playing at minute 15.

## 4. Order of work inside the slice

1. **Investigate the bench size bug** (`05` §7 [Unknown]): find why `MixBenchUI` renders small. This is ½ day and prevents a repeat in `BenchScene`.
2. **The goal layer with placeholder art:** banner, completion card, notification queue, trail. These reuse `Missions`.
3. **The opening script with placeholder art:** the `Opening` component drives beats 0–11 with existing sprites. **First internal playthrough here.** Fix the flow before the art is made.
4. **The reference sheet** (art), in parallel with steps 2–3.
5. **`BenchScene` + the mixing bench** with placeholder backdrop, then final art.
6. **Lab stage 1 + catalogue + ID card.**
7. **Ana's visit, the investigation, the exhibition cutscene.**
8. **Final art pass + audio.**
9. **Device pass:** FPS, text size on real screens, notches, force-kill.
10. **Internal review**, then the student test (`11`).

## 5. Feature flag

- The new opening runs behind a flag, `Opening.Enabled` (a static bool or a save flag), during development, so the old game stays playable and both check suites keep running.
- When the slice passes the student test, the flag is removed together with the old opening code (`Coach.cs`, the `TeacherGuide` welcome, `TutorialManager` remnants, the Act 1 opening missions).

## 6. Risks for the slice

| Risk | Likelihood | Effect | Mitigation |
|---|---|---|---|
| AI art fails QC repeatedly | Medium | Delay | Fall back to the artist for characters; keep procedural props upgraded |
| The foam effect drops FPS on low-end phones | Medium | Feel | A particle budget; fewer particles on low quality |
| Georgian lines don't fit at 24 px | Medium | Layout | Text boxes sized +40%; a reviewer reads every screen |
| The 15-minute target is too long for some students | Unknown | Retention | Measure per-beat timings; cut beat 9 to 2 tubes if slow |
| Students still ask "what now?" after the exhibition | Unknown | Core | The idea cards + banner; test question in `11` |
