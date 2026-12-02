# 00 — Current game critique

Status: planning document, 2026-12-02. Source of truth: the code on branch `life-sim-expansion` (commit a8b0b97). I also used the screenshots in `Logs/LabScreens`, `HANDOFF.md` and a line-by-line trace of the first 15 minutes.

Nothing here comes from a student playtest. The one real data point is a friend who asked **"So what now?"** right after the first table. Claims marked **[Unknown]** could not be verified without running on a device.

---

## 1. The verdict in one paragraph

The game is technically rich, but it does not yet work as a game. Four things are missing:

- **No goal:** it never tells the player what they are becoming.
- **No early ownership:** it gives them nothing of their own until mission 5.
- **Busy forms:** its activities look like dense forms in a window, not toys.
- **Too much at once:** about 24 systems reach the player in the first 10 minutes.

The friend's question is the predictable result of how the first mix is wired (section 2). It is not bad luck. The chemistry content, the reaction animations, the save system and the cozy tone are worth keeping. The opening, the objective layer, the activity screens, the room composition and the characters need a redesign.

---

## 2. What happens at the "So what now?" moment (traced)

The opening, as the code runs it today:

1. **Character creation.** It is the very first screen: a form (name plus 3 rows of 4 colour swatches) over a blurred classroom. The mission card and the coin and XP bars are already visible behind it (screenshot `00-character-creation`).
2. **The teacher's welcome:** 5 lines (`UI/TeacherGuide.cs:54-64`), about 10 taps for an impatient reader. Only line 2 hints at a goal ("N discoveries in total").
3. **The coach** (`UI/Coach.cs`) draws rings and arrows: joystick → coat closet → pH table → cabbage → acid → stir → reaction table → vinegar → soda → guess → mix. Until vinegar and soda are mixed, the bench only accepts those two jars (`MixBenchUI.cs:100`).
4. **The first mix** pays +5 (+3 for a correct guess) coins, +1 reputation and +5 XP. It may also quietly fill a daily order (+12 coins). A reaction animation and a gold card follow.
5. `Missions.Refresh` (`Progression/Missions.cs:69,72`) sends **two toasts in the same frame**: "Mission done: First reaction +10" and "New mission: Safety first 0/3". `GameHUD.Notify` has **no queue**, so the first toast is overwritten at once. **The player never sees that they finished anything.**
6. The bench window stays open, and its 80% dark backdrop hides the HUD. **The teacher says nothing.**
7. When the bench closes, **four cues point in four directions:**
   - the HUD card says "find and fix hazards 0/3";
   - the waypoint, labelled only "მისია" (mission), points at a cart;
   - the coach says "talk to the teacher";
   - the teacher shows "!" for an *optional* classroom tour, chosen from a 7-button menu.

Nothing so far has said what coins are for, that a personal lab exists, or that there is a fair. All of that lives in the **opt-in** tour lesson (`TeacherGuide.cs:76-89`). The personal lab appears in mission 5, after the safety hazards, the three states of matter and the steam machine.

**Extra finding.** The Editor starts every playtest with **10,000 coins** (`GameSaveManager.cs:161-166`). If the friend played in the Editor, every reward was meaningless by construction.

---

## 3. Root causes, ranked by impact

| # | Problem | Evidence | Impact |
|---|---|---|---|
| 1 | **No stated goal or identity.** The player never learns what they are working toward. | Objective card shows instructions, never purpose; goal talk is opt-in | Critical: directly causes "So what now?" |
| 2 | **Mission completion is invisible and the next step is contradictory.** | Overwritten toast; four conflicting cues | Critical |
| 3 | **Ownership arrives too late.** The lab comes at mission 5, and coins have nothing to buy. | `ActOne.cs` order; first reachable shop is the cosmetics catalogue | High |
| 4 | **Activities feel like forms.** | Screenshots 61 and 64: tiny jars and ~10 px text, an overlapping reaction strip, the atom forge opened on top of a second dimmed window | High |
| 5 | **Too many systems at once.** | About 24 in the first 10 min: XP ring, rank title, orders strip, discovery book, jar prices, toasts, badges, DEV button… | High |
| 6 | **The tutorial is instructions without stakes.** | Forced coach sequence, then chores (fix hazards, melt ice) with no emotional reason | High |
| 7 | **Rewards don't mean anything yet.** | "+10 ChemCoins" before any shop is known; XP fills a ring that unlocks nothing; a badge pops in the first minute (`01a`) | Medium–high |
| 8 | **Rooms look empty and artificial.** | Hallway (31): 5 identical doors, empty middle band. Greenhouse (34): 4 boxes in a row. Lab (52): two-thirds bare floor | Medium–high (store page and first impression) |
| 9 | **Characters are small and generic.** | Same body; only hat and colour differ; unreadable at phone scale | Medium |
| 10 | **Research is a menu checklist.** | Screenshot 39: list + struck-through steps | Medium |
| 11 | **Text is too small for phones.** | Objective card ~234×87 px with ~11–14 px text; toasts 12–16 pt; jar labels 11–15 | Medium |
| 12 | **Movement friction.** | Tap-to-walk is a straight line with up to 4 sidesteps and no pathfinding; long walks between rooms | Medium |

---

## 4. Answers to the reviewer questions

1. **Is the first screen appealing?** No. It is a registration form over a blurred room, with HUD bars showing behind it.
2. **Does the game communicate its identity at once?** Partly. The classroom art says "cozy chemistry school", but nothing says "you".
3. **Character creation: enjoyable or friction?** Friction at this point. It is a form before any play, with no hairstyle choice.
4. **Does the teacher's introduction create interest?** Little. It promises tables and atoms, but sets no stakes or dream.
5. **Does the player understand the main objective?** No (section 2).
6. **Is the first experiment fun?** Vinegar + soda is fine chemistry, but it is played as forced jar taps in a dense window. The payoff animation is good, but it is small and is covered by the card.
7. **What motivates the player after it?** Nothing clear: a chore list (hazards) plus three other cues.
8. **Does the player understand rewards?** No. Coins, XP, reputation and badges arrive before they mean anything.
9. **Is exploration enjoyable?** Not yet. The rooms are mostly empty, with few interactive things off the main path.
10. **Are the chemistry activities satisfying?** The logic is good (40 real reactions, atom bursts, flame colours), but the presentation buries it.
11. **Does the school feel alive?** Somewhat. Emotes, chats and the calendar help, but the characters are too small and too similar to care about.
12. **Are the interfaces attractive and intuitive?** They are consistent but form-like: green banner, × button, panels inside panels.
13. **Would students keep playing voluntarily?** **[Unknown]**, not tested. The evidence (one friend) says no.
14. **Would someone who dislikes chemistry enjoy it?** Unlikely today. The non-chemistry pleasures (lab, friends) arrive too late.
15. **Does it look like a polished mobile game?** The classroom almost does; the rest does not.
16. **Is there a reason to return tomorrow?** Weak: orders and daily goals, and no personal goal.
17. **What feels unfinished, repetitive or artificial?**
    - 14 kit tables share one window layout.
    - Rooms are grids of props.
    - Toasts pile up.
    - The fake leaderboard.
    - The DEV button is visible in Editor screenshots.
18. **Which features are unnecessary?** The XP ring, teacher quests (they duplicate daily goals), the visible mastery meter, the fake leaderboard, the advanced quiz floor this early, and 8 of the 14 kit screens as stand-alone activities.

---

## 5. Verdict per system

| System | Files | Verdict | Why |
|---|---|---|---|
| Mixing rules: 40 results, products as ingredients | `Progression/Mixing.cs` | **Keep** logic, **rebuild** screen | The best mechanic; it deserves a toy-like stage |
| ChemFx reaction strip, element reveal | `UI/ChemFx.cs` | **Keep**, enlarge | It makes conservation of mass visible |
| Kit data and judges | `Progression/Kits.cs`, `LabKits.cs` | **Keep** data; **fold** 8 kits | Six excellent activities beat 14 repetitive ones |
| Bench windows | `UI/MixBenchUI.cs`, `KitBenchUI.cs`, `KitBenchLab.cs` | **Redesign** as full-screen close-ups | Root cause 4 |
| Missions engine | `Progression/Missions.cs` | **Keep**, add a goal layer | Works; lacks purpose and completion |
| Act 1 missions (hazards, states, steam) | `World/ActOne.cs` | **Remove from opening**; reuse the steam wheel later | Chores before ownership |
| Act 2 missions | `World/ActTwo.cs` | **Keep content**, move to chapter 2 | Good mystery/flame content |
| Coach, welcome talk, `TutorialManager` | `UI/Coach.cs`, `UI/TeacherGuide.cs`, `Progression/TutorialManager.cs` | **Replace** | Instructions without stakes; dead steps |
| HUD objective card, toasts, waypoint | `UI/GameHUD.cs` | **Redesign** | Tiny, unqueued, classroom-only arrow |
| XP, daily XP goal ring | `GameSaveManager` fields, `GameHUD` | **Remove** | Unlocks nothing; duplicates other meters |
| Teacher quests | `Progression/TeacherQuests.cs` | **Remove** | Duplicate of daily goals |
| Daily goals and streak | `UI/LabBoardUI.cs` | **Simplify** to optional "ideas", no streak | Avoid forced daily play |
| Reputation ranks | `Progression/LabProgress.cs` | **Keep titles**, earn by exhibitions | A milestone beats a number |
| Mastery | `LabProgress.AddMastery` | **Hide** (internal) | Invisible value to the player |
| Lessons (34 decks), learning map | `Progression/Curriculum.cs`, `UI/CurriculumUI.cs` | **Keep**, demote to "explanations" unlocked by discoveries | Phenomenon first |
| Advanced quiz floor | `UI/ChemChallengeUI.cs`, `ChemistryChallenges.cs` | **Postpone** to the late-game olympiad | Too test-like early |
| Research projects | `Progression/ResearchProjects.cs`, `UI/LifeSimUI.cs` | **Keep** stages; **redesign** as mysteries inside benches | Checklist feel |
| Personal lab catalogue, styles, decor animation | `World/PersonalLab.cs`, `PersonalDecor.cs`, `CozyLabArt.cs` | **Keep** content; **redesign** room and placement | The grid look kills coziness |
| Classmates | `World/Classmates.cs` | **Keep** data; **rewrite** first interactions; **new** sprites | Too similar, too quest-like |
| Calendar, weather, ambience, emotes | `LabProgress.cs` (SchoolCalendar), `LabAtmosphere.cs`, `Emotes.cs` | **Keep** | Cheap atmosphere that already works |
| Save system | `Progression/GameSaveManager.cs` | **Keep**; bump to v4 with a fresh start | Robust; no migration needed |
| Leaderboard (fixed rivals) | `WeeklyLeaderboardManager` | **Remove** from the HUD | Fake competition; Luka's rivalry replaces it |
| Check runners | `Editor/LabGameChecks.cs`, `LabExpansionChecks.cs` | **Keep**, rewrite the opening checks | A safety net for the redesign |

---

## 6. Visual problems (from screenshots)

- **Classroom (19b).** The strongest room. Problems:
  - Perfect mirror symmetry: 6 identical walnut tables on coloured rugs.
  - Stations differ only by small props, so you can't tell them apart without labels.
  - The middle runner and empty side aisles.
- **Hallway (31).** Five identical blue doors, an empty middle band and a runner rug. The display cases cluster at the front edge. You can't tell which door leads where.
- **Greenhouse (34).** Four rectangular beds in one row, two potted trees, two watering cans and wide bare flagstones. Not lush at all.
- **Personal lab (52).**
  - A large tiled floor with furniture spread in rows, like a placement grid.
  - The back counter is a long repeated drawer strip.
  - No zones, no window light pool.
- **Characters.** Short chibi bodies of the same shape; identity comes only from hat and colour. The player and NPCs are similar in size to a chair.
- **UI.**
  - Every window has the same green banner and coral ×.
  - Panels are nested.
  - The dark 80% backdrop.
  - Text is 10–15 px in places (screenshots 61, 64).
  - A dialogue box covers 40% of the screen (01a).
- **Mixed pixel densities.** Some props are drawn at a different effective resolution than others (for example, glassware next to furniture). **[Unknown]** how visible this is on device.

---

## 7. Remove or postpone list

- **Remove:** XP ring and `xpGoal`; teacher quests; the leaderboard HUD; the forced coach; the Act 1 chores in the opening; the visible DEV button outside dev builds (already gated, keep it so).
- **Postpone:** the advanced quiz floor and exam (back as the late olympiad); gas pressure kit; extra research projects; Acts 3–6 as written (replaced by the chapter plan in `03`).
- **Fold:**
  - balance → mixing;
  - valve → mixing;
  - compare → research Vary;
  - membrane → solutions;
  - thermo → solutions;
  - chromatography → colour lab;
  - battery → research.

---

## 8. Inconsistencies in existing documentation

- `HANDOFF.md` describes both a 12-line welcome talk and a 5-line opening. The code runs the **5-line** version (`TeacherGuide.cs:54-64`).
- The coat toast sends the player to the **reaction** table (`TutorialManager.cs:67`); the coat lesson sends them to the **pH** table (`TeacherGuide.cs:71`).
- Dead or unreachable code:
  - `TutorialStep.ReadNotebook` (skipped immediately);
  - two `Talk` lines (`TeacherDialogueUI.cs:190-192`);
  - the daily quests board (`LabGame.OpenMenu(4)`, never called).
- The GDD mentions a "monthly inspection"; this is **unverified** in code.
- The older plan's Phase 4 (topic mastery and difficulty) was built and reverted; older documents still describe it.
- The GDD says Levani appears in the exhibition hall, which unlocks at rank 2. Check his actual spot when the hall is locked **[Unknown]**.
