# Handoff — Qimia Lab / ქიმიის ლაბორატორია (Unity 6000.6.9f1)

A cozy chemistry life-sim in Georgian for grades 7–12. It is built phone-first, and is free and offline, with no ads, no purchases and no data collected.

## Current state (19 Dec 2026)

Branch `redesign`, last commit `8667cad`, nothing pushed. The game plays from move-in day in the personal lab through six chapters, the Grand Science Fair, the ending and free play. A new profile's first minute is now the reaction machine (below).

| Area | State |
|---|---|
| **Look** | Visual redesign finished at 24 PPU across the opening lab, personal lab (4 stages), hallway, storage, reading corner, greenhouse and exhibition hall. Original cast and customization kept; hairstyles are drawn into the player sheets. |
| **Interface** | The warm school lab style (cream enamel, sage, brass) covers benches, the acid investigation, dialogue, HUD, journal, shops and exhibitions. |
| **Opening** | New profiles and Start Over: the reaction machine is the first screen. The first bell pays 25 coins once, the machine stands in the lab as exhibit 1, and one teacher line sends the player to the mixing bench. Free mixing, the second exhibit, the investigation and the first exhibition follow. Saves begun earlier keep their route, lab-first: the first pour at your own workbench, the foam on the discovery shelf, the Dream Board's crystal lamp, the evidence-based unknown-liquid investigation, then the first exhibition. |
| **Mixing** | Every mix shows the jar tip, the stream and the contact. Each sign has its own motion and sound, the result caption has a symbol, and a lit burner speeds up reactions that also happen cold. |
| **World consequences** | Ana's basil, Nika's lamp, Mariam's quartz and Levani's map show the problem before the mystery is solved and the result afterwards, each with a next thing to try. |
| **Reaction machine** | `UI/ReactionWorkbench.cs`: one gesture (aim the dropper, release) on a cup riding to a fork. Gas lifts the piston, the gate flips, the cup rings the bell. Misses, no-gas drops and late gas send the cup round for a free retry, each with its own word and symbol. Three boards: vinegar; water or lemon; chalk's slow start. It opens on move-in day, from the machine in the lab, from Settings → „რეაქციის მანქანა (საცდელი)", and in chapter 4 as Nika's lamp. |
| **School problems** | Nika's battery is played on the machine: copper stays dark, zinc or iron lights her lamp, and the 40-coin reward is paid once. Mariam's, Nika's breath, Ana's and Levani's mysteries keep the predict / run / vary / conclude screen until Nika's lamp passes the player checks. |
| **Checks** | `LabOpeningChecks` passed on 19 Dec in the live Editor through Unity MCP (289 s, fresh profile on the machine route to free play, every board, Nika's lamp and all routes). Only the final lamp-glow tweak was checked by hand in Play mode. `LabDeviceChecks` last passed on 11 Dec. |
| **Builds** | Newest APK: `Builds/Android/QimiaLab-warm-school-lab.apk` (19 Dec, 13:17). It has the warm UI and the hair sprites, but none of the mixing, world consequence or reaction machine work. No build has been run on a phone. |

**Next steps**

- **Gameplay priority.** Improve the first ten minutes using the bell-to-exhibition plan below. Fix the bell reward handoff, stage the systems so each gets its own moment, and give the player one school problem to see through. Compare the two openings with first-time players.
- **Existing verification work.** The latest source still needs a physical phone run, first-time player observation, final art and audio, and a Georgian proofread. Rerun `LabDeviceChecks` when preparing a fresh APK. The prop for Nika's breath and the side-by-side mixing comparison are optional follow-ups.

**Unity MCP:** the `unity-mcp` server connects to the open Editor. `Unity_RunCommand` can compile, run `LabOpeningChecks.Run()` (not in Play mode) and capture cameras. In Play mode, point `GameSaveManager.TestDirectory` at a throwaway profile such as `Logs/opening-qa-profile`, then set it back to `null`.

## Next gameplay pass — From the first bell to the first exhibition

**Status.** Phases 0–3 done (21 Dec 2026). Phase 4, the phone playtest of the first ten minutes, needs people. Planned after the source audit. The reaction machine, the existing first exhibition route, and the chapter 4 version of Nika's lamp are playable today. Start the next pass with the bell-to-lab handoff and the first ten minutes. Use Nika's dark lamp as the proposed first school problem.

**What this pass addresses.** The bell gives the player a concrete goal, an action, and a visible result. The route that follows asks them to discover a reaction, choose an exhibit, run a separate investigation, and go to the fair. Those tasks introduce several goals without one shared purpose. Later chapters also award exhibits automatically from counters and flags. The first exhibition should express what the player made work, with a clear reason for each step along the way.

### Target first-session sequence

Use these as beats to playtest. Let the player move on as soon as they are ready.

| Beat | The player sees and does | What the game introduces |
|---|---|---|
| **The bell** | Aim a drop, watch it react, and ring the bell. Give the player back control quickly after a miss. | One action and one obvious target. Let the reaction and bell finish before the next prompt or reward appears. |
| **My lab** | See the machine in their room. They can inspect it, replay it, or move on. | One short teacher line after the payoff. Show the lab as theirs. The Dream Board may quietly preview the crystal lamp or a future apparatus they could make. |
| **The dark lamp** | Notice that Nika's lamp is dark and choose to help get it working. Keep the initial route short and the problem visible at arrival. | One immediate goal and one new apparatus. Provide the parts for this first attempt. |
| **Try, notice, change** | Connect a part, see whether the lamp responds, and swap one part. Let the player make a second attempt immediately. | A single meaningful variable. Explain the chemistry in a short optional note after a result, with a chance to use the observation again in another setup. |
| **See it working** | See the lamp lit in the actual school. Pause long enough to notice the result, then let the player choose what to do. | One acknowledgement. The next objective appears after the payoff has had room to land. |
| **The first exhibition** | Choose whether to bring the working lamp demonstration, the machine, or another ready result that the player can show. | One invitation and a clear purpose for the fair. Give the chosen result a meaningful case label or replay. |

**Pacing rules**

- Keep one active story objective and one primary call to action. The banner, trail, and nearby interaction can point at the same thing. An optional activity can wait in the world or journal for the player to find.
- Introduce one new idea at a time. Let players use it before introducing another tool, counter, menu, or rule. Offer a hint after hesitation where the choice happens.
- Give each payoff its own beat. Show the reaction or changed object first. Follow with the acknowledgement. Show the next objective when control returns. Let the balance update quietly and avoid a balance toast, exhibit card, and new task for the same event.
- Use short action, observation, and quiet room time. A miss should lead quickly to a new attempt. A success should give the player room to notice what changed. Keep quiet moments optional and leave a visible next action available.
- Stage the other systems by use. Keep free mixing available for curiosity and let the shelf or journal wait until the player has a reason to open it. Introduce shop tools with a problem they can help solve, the collection after a personally meaningful find, and explicit exhibition progress once the player has something worth showing. Leave friendship levels, orders, research, and optional quizzes for later encounters. The crystal project can be visible early as a future goal without starting its steps.
- Reuse inputs where they make sense for the apparatus. The gas piston and rail make sense at the bell. A lamp should respond to the connection the player makes. Show both a landed attempt that did nothing and an execution error clearly enough that the player knows what to adjust.

### Phase 0 — Record the opening and fix the bell handoff

Record the current source route from the first playable frame through the first exhibition. Count prompts and introductions, record when an objective changes, and measure time until the next useful action after a missed drop or first success. The current scripted check reports 17.1 seconds to the bell with a hint wait and one miss. Use this as a reproduction trace. Measure first-time behaviour separately. Stage comparisons on D:.

Fix the save sequence in `Opening.cs`. The bell currently saves the completion flag and coins before the machine is granted on leaving the board. On resume the saved flag can advance past that grant. Persist the reward and ownership together, or reconcile any partial save before advancing. For an older affected profile, restore the machine without paying the 25 coins again or overwriting a player's display choice. Test a quit just after the bell and before placement, a normal close, and repeated Continue. Also test that the liquid selected at release stays attached to the drop until it lands, including if the player taps a different jar during the fall.

**Completion check.** The player has an owned machine or a valid inventory entry on every successful resume, no duplicate reward, and no foam-shelf objective on a machine-route save that never made foam.

**Done (20 Dec 2026).**

- **The save fix (`Opening.cs`).** The bell now saves the 25 coins, `first_machine_built`, ownership of `first_machine` (placed in a free display spot) and the "no foam shelf to visit" flag in one commit (`GrantMachine`). Leaving the board only retries placement if the spot was refused while the player stood on it. `ReconcileMachine` runs on every Continue. A machine-route save with the bell rung but no machine gets it back, unpaid. It changes nothing on a second Continue, and never moves a machine the player has placed or put in storage.
- **The drop keeps its liquid (`ReactionWorkbench.cs`).** The liquid is captured when the player releases (`releaseJar` becomes `dropJar` when the drop spawns). Tapping another jar while the drop falls changes only the dropper, never the falling drop or its result.
- **Verified.** `LabOpeningChecks` passed (297 s). At the bell it checks that the machine is owned and already written to the save file on disk, before the board closes. `Core` simulates an affected save (machine and flag removed). Continue restores the machine once, with no second reward and no foam-shelf objective. Continue again changes nothing, and a stored machine stays stored. Board 2 switches to lemon while the water drop is falling, and the cup still only gets wet.
- **The trace.** The suite now writes every objective, teacher line, card and toast from the first frame through the first exhibition to `Logs/opening-trace.txt` ([this run](Docs/next-pass/phase-0/opening-trace.txt)). It is scripted and faster than a person. Counted from bell to hall: **6 objective changes, 7 teacher lines, 4 cards, 3 coin toasts.** Within about 2 s of the bell the player gets two teacher lines, a new objective („აღმოაჩინე ახალი რეაქცია მაგიდასთან") and a „+15 ქიმქოინი" toast for the auto-pinned exhibit. That is the stacking Phase 1 should remove. The second exhibit, the investigation and the hall then each add an objective, a line or two and a card. Bubbles above the teacher are not in the trace.
- **Retry timing on the board (from the code).** After a miss, the next drop can be released as soon as the previous one has landed, about 0.4 s of fall, on the same lap. A cup that arrives flat reaches the tray and is back on the rail about 2.9 s after the fork. After the bell the words come at 0.9 s, together with „კიდევ ერთხელ". The scripted bell came 17.1 s after opening, including the hint wait and one missed lap.
- **Still needs people:** first-time behaviour (the plan measures it separately), and a quit at the bell on a real phone.

### Phase 1 — Tighten the first interaction and simplify the handoff

Separate the cup and dropper labels in the opening view and keep the aim area clear on a phone. Distinguish a miss, a no-effect reaction, and a late effect. Give players a quick way to retry once they can read the outcome. Aim for another actionable attempt within a couple of seconds of a resolved miss. Test whether a fast reset or a visible immediate retry keeps the result understandable. Keep relaxed pace, tap input, and reduced-motion feedback.

After the bell, reveal the lab, show the machine there, and point to one available next action. Keep replays on the owned machine and let the Dream Board stay a quiet invitation. Review every banner, bubble, toast, and card in this transition. Give prompts that repeat the same information one place to appear.

**Completion check.** A fresh player sees what their drop changed, can retry promptly, and can identify the next action without having to close a stack of messages.

**Done (20 Dec 2026).**

- **The board (`ReactionWorkbench.cs`).**
  - The board stays hidden until its first layout. Before this, one frame could show it at the wrong size, with the cup and dropper labels on top of each other (the Phase 4 first-screen capture).
  - The dropper's name now sits on the side away from the piston's label.
  - Miss, no gas and late gas already had their own word and symbol.
  - Retry is faster. A drop can follow as soon as the last one lands (about 0.4 s), and a flat cup is back on the rail about **1.7 s** after the fork instead of 2.9 s (3 s at relaxed pace instead of 4.3 s). It still lands in the „უკან" tray long enough to read.
  - Relaxed pace, tap input and reduced motion are unchanged.
- **The handoff (`Opening.MachineDemo`).** When the board closes, the move-in objective leaves the banner. The camera rests on the machine where it now stands in the lab for 1.6 s, with a sparkle (`RevealMachine`). Then **one** teacher line: „შენი პირველი მანქანა მუშაობს და ახლა შენს ლაბორატორიაშია. გამოფენაზეც მას წაიღებ!" After that the banner and trail show the one next action.
- **Removed or quietened.** The second teacher line, which repeated the banner's next step, is gone. The first-exhibit pin pays its 15 coins with no toast (`Chapters.Pin(..., quiet: true)`). On this route the Dream Board no longer glows at the same moment; it stays a quiet invitation. Replays stay on the machine in the room.
- **Trace, before and after** ([Phase 0](Docs/next-pass/phase-0/opening-trace.txt), [Phase 1](Docs/next-pass/phase-1/opening-trace.txt)). Bell to next objective went from two lines, an objective, a toast and the Dream Board glow to **one line, then one objective**. Through the first exhibition: 6 teacher lines instead of 7, 2 coin toasts instead of 3, and the same 4 cards and 6 objective changes. Those belong to the later exhibit, investigation and hall steps, which Phase 3 revisits.
- **Verified.** `LabOpeningChecks` passed (287 s). [First screen](Docs/next-pass/phase-1/first-screen.png) · [The machine reveal starting](Docs/next-pass/phase-1/machine-reveal.png). Not checked by people: whether players read the faster loop-back, and how the reveal feels on a phone.

### Phase 2 — Make Nika's lamp the first complete school problem

Bring the dark lamp into the opening route after the lab reveal. Offer the introductory problem without a friendship, rank, or purchase requirement. Give the player a reason to look closely. At the bench, keep one visible setup with the lamp and a small choice of parts. Use the connection and the lamp's response as the action and payoff. A failed combination stays dark and leaves the parts ready to swap. A useful combination lights the lamp, and the hallway version stays lit afterwards. Use the curated working setups and an optional explanation specific to what was tested.

Use a second setup or a useful variation to see whether players act on what they noticed. Keep the input consistent and let the result do the teaching. Preserve existing chapter 4 completion and reward state for returning players. When the problem moves earlier, check the remaining chapter 4 exhibit options and route so there is still a way to finish that chapter without duplicating Nika's case or payout.

**Completion check.** The player can see the problem, try an alternative cheaply, verify the outcome in the school, and use the same observation in a fresh setup. The solved state and any reward survive a reload.

**Done (20 Dec 2026), machine route only.**

- **The problem arrives.** At the start of the Mixing beat, right after the lab reveal, Nika comes into the lab holding her dark lamp. She says one line: „ჩემი ნათურა ჩაქრა — ლიმონის ბატარეა აღარ მუშაობს. შენს მანქანაზე ხომ ვერ შევამოწმებთ?" (`Opening.DarkLamp`, saved as `lamp_asked`). No hearts, rank or purchase are needed. The one objective is „ნიკას ნათურა ჩამქრალია: შეამოწმე შენი მანქანით", and the trail leads to the machine standing in the room. Using the machine opens her lamp (`Opening.LampPending`, `OpenLamp`); free mixing stays open on the bench.
- **Try, notice, change.** Her lamp board is unchanged: lemon with copper; tray: copper, zinc and iron. A dark result now names what was tried („ორივე სპილენძი — დენი არა"), and the parts stay ready to swap. A lit result's note names the pair tested, for example „სპილენძი და თუთია ორი სხვადასხვა ლითონია: ლიმონის მჟავაში მათ შორის დენი გადის და ნათურა ანთებს.". After the bell, „მეორე ნათურა" offers a **fresh setup for the same rule**: zinc is now in the cup and loaded first. Zinc again stays dark, while copper or iron lights it. It is optional and unpaid, and „დასრულება" closes it.
- **See it working.** The first lit lamp solves her mystery through `LabStage.Reward(m, quiet: true)`: the 40 coins arrive with no toast, and the flag is saved. When the board closes, Nika's own thanks is the one acknowledgement. Her line plays, then a toast: „+1 გული: ნიკა • ნახე დერეფანში: ნიკას ნათურა". The hallway lamp (Investigations Phase 4) shows lit from then on. Only after that does the next objective, the mixing bench, show on the banner. The banner stays hidden while the board is open.
- **Returning players and chapter 4.** On the machine route, chapter 4 drops Nika's option. It keeps four types, balanced, fast and slow, the balloon and Luka's quiz (any three), so her case and payout never come twice. Older saves keep her chapter 4 option and any reward they already have; its notes-board card opens the same lamp board.
- **Verified.** `LabOpeningChecks` passed (294 s). In the opening (beat 6) the suite waits for Nika's request, checks the objective, and opens the lamp from the machine in the room. Copper stays dark, then zinc lights the lamp, pays exactly 40 and writes `mystery:nika_battery` to the save file. On the second lamp, zinc on zinc stays dark and copper lights it, with no second payout. Afterwards the machine opens the normal boards, and chapter 4 finishes with the balloon in place of Nika. The suite's fixed chapter task list needed that third chapter 4 task. [Nika's lamp](Docs/next-pass/phase-2/nika-lamp.png) · [Second lamp](Docs/next-pass/phase-2/second-lamp.png) · [trace](Docs/next-pass/phase-2/opening-trace.txt)
- **Fixed after the captures, compiled but not rerun:** the dropper's two-word metal name fits on one line, and the second lamp is labelled „ნათურა".
- **Open for Phase 3:** the route still asks for a new reaction, a shelf pick and the acid investigation after the lamp. In the scripted trace that is 4 objectives, 4 lines, 2 toasts and 3 cards between Nika's thanks and the hall.

### Phase 3 — Make the first exhibition about what the player did

Replace the required disconnected opening tasks with a route from the bell to the school problem and its result. Offer an exhibition choice from outcomes the player actually earned. A player who wants to keep experimenting can still mix freely or try the acid investigation, and can bring an eligible result to the fair. Decide the opening exhibit requirement together with this route. Check that relaxing or postponing the fair leaves a clear way back and preserves existing pins on older saves.

Show one exhibition invitation after the school payoff. In the hall, show what the chosen result does and credit the player for it. After the exhibition, introduce the next chapter's first decision. Review future chapters for overlapping counters that earn several exhibit credits from the same underlying action. Start with the first exhibition and use that comparison before revising chapter-wide rules.

**Completion check.** After the exhibit the player can explain in their own words what they got working and pick something they want to try next. Free mixing, older saved routes, and the chapter transition continue to work.

**Done (20–21 Dec 2026), machine route.**

- **The requirement.** On the machine route chapter 1 needs **two** exhibits: the machine (pinned at the bell) and one result the player chooses (`Chapters.NeededIn`). Every other chapter, and the older routes, still need three. `Chapters.Needed` stays the number of cases per chapter. The pin limit, `Ready`, the banner's „N/2", the Dream Board frames and the hall case lighting all use the per-chapter count. The hall lights two cases for chapter 1 here, so 17 in total.
- **No disconnected required tasks.** After Nika's lamp the route no longer requires a new reaction, a shelf pick or the acid investigation.
  1. After her thanks, and once its toast has finished, there is **one invitation**: „ნიკას ანთებული ნათურა შენი მანქანის გვერდით წავიღოთ გამოფენაზე?"
  2. „ნათურას წავიღებ" pins the lamp quietly and goes straight to the hall, with no second "ready" card.
  3. „ჯერ კიდევ ვცდი" leaves one objective, „თაროზე აირჩიე, რას წაიღებ გამოფენაზე". The shelf lists every earned result: the lit lamp first, then any mixing discovery. Meanwhile the teacher offers the acid test as an optional extra (`AcidAttempt`, shared with the older route), and solving it pins it.
  4. With two exhibits the hall opens: „გამოფენა მზადაა!" with what the player is bringing, or straight in after accepting the invitation.
- **Credit in the hall.** The machine and the lit lamp stand in their cases as themselves; other finds show as samples. The teacher says what the player made work before the rank card, for example „რეაქციის მანქანა და მჟავის გამოკვლევა — ეს ყველაფერი შენ აამუშავე!". Chapter 2's first decision (the storage samples) follows unchanged.
- **Older saves.** The lab-first foam route and the classroom route keep three exhibits, the shelf pick and the required investigation. Their pins are untouched.
- **Verified.** `LabOpeningChecks` passed (287 s, final run after the toast spacing). The run declines the invitation, takes the optional acid test (all its evidence checks still run), and checks that chapter 1 is exactly the machine plus the acid test. It also checks the lit-case counts and that chapters 2–6 and free play continue. [Trace](Docs/next-pass/phase-3/opening-trace.txt) · [The invitation](Docs/next-pass/phase-3/invitation.png). The lamp-first path, accepting the invitation, is not driven by the suite. It is a single quiet pin and goes straight to the hall.
- **Trace, bell to hall** (scripted): Phase 0 had 6 objectives, 7 lines, 4 cards and 3 toasts, with a required mix, shelf pick and investigation. Now there are **4 objectives, 7 lines, 3 cards and 1 toast before the rank card**: the bell, the reveal, Nika's lamp and thanks, the invitation, the optional acid test this run took, and the hall. The extra lines are Nika's request and thanks plus the hall credit, each in its own beat.
- **Overlapping counters in later chapters (reviewed, not changed).** One action can still earn several exhibit credits:
  - chapter 2: the first three atoms also count toward the six elements;
  - chapter 3: water, CO₂ and methane each count toward „five molecules";
  - chapter 4: the four reaction types can come from mixes that also feed the balanced and speed modes.

  Revisit these one chapter at a time after the first-session playtest, as the plan says.

### Phase 4 — Playtest the first ten minutes and decide what to expand

Compare the current source opening with the revised first session on a phone. Observe first action, recovery after a mistake, whether players notice the lamp and connect their action to its result, and what they voluntarily do after the bell and after fixing the lamp. Record where they ask what to do, read several prompts in a row, or head toward more than one suggested activity. Ask what they were trying to do only after they have acted. Give them a fresh setup in which the same property is useful and record what they try without a hint.

**Decision gate.** Proceed when first-time players can follow the opening without losing the immediate goal, have room to notice each payoff, and choose to keep playing. Verify fresh start, Continue at each opening boundary, retries, older saves, touch layout, and reduced motion. Use the observations to pace later problems one at a time.

## Planned gameplay redesign — The reaction workbench

**Status (19 Dec 2026).** Phases 0–2, 4 and the first Phase 5 problem are built. New profiles start move-in day on the machine, and Nika's battery mystery is played on the workbench. The owner deferred the Phase 3 playtest until every phase is done. The first-time player checks for the machine and Nika's lamp are carried forward into the bell-to-exhibition plan above. Use that plan to sequence the next implementation and playtest. The committed APK predates all of this. The completed investigation, visual, and interface work is recorded below.

The owner's timing-game example has one satisfying move and a rule that makes the player better at that move. Qimia Lab should have the same relationship between play and chemistry. The player aims and releases a drop into a moving glass cup. The reaction changes what the apparatus does next. The material determines the effect. Timing and placement determine where that effect is useful. The player can see the entire chain in one view.

**How the player learns.** The player is thinking about getting the cup through the machine. As they play, they notice which actions make bubbles and start to expect the same result in other setups. The game lets them use that expectation before asking them to name a gas or read a formula. New boards give them a reason to apply a rule again, with a different material or a different layout. That is the owner's intended learning experience. Understanding shows up in what the player tries, what they change after a miss, and what they can do when the clues look different. Offer the explanation, name, or formula in the journal or exhibit after the discovery. Progress comes from getting the apparatus to work.

**What the player sees and does**

- **One gesture.** Aim the dropper and release. Give the first cup a slow, predictable path and a big target. Offer a tap alternative and a relaxed pace that preserve the choice of material and destination. Pair colours with labels or symbols. The essential feedback must work without sound and with reduced motion.
- **One visible problem.** A cup already holding bicarbonate approaches a fork toward the return tray. An acid drop makes it fizz. In the virtual apparatus, the gas lifts a piston, the piston flips the gate, and the cup reaches the bell. Water wets or dissolves the bicarbonate in this unheated setup without producing gas, so the gate stays where it was. A missed drop lands in the tray. Give a miss and a landed drop with the wrong effect different feedback so the player knows what to change.
- **Free and immediate retries.** A cup loops back after a miss or a weak result. Give the player control again quickly. Keep the decisive change and the payoff visible before any card. No materials or coins are spent on retries.
- **An object worth coming back for.** The first working machine can be kept in the player's own lab. Leave a visible connection or display spot that previews a future project. Let the player choose to try another board, replay the machine, or see it working in the room. Give later machines a purpose in a classmate's problem so the payoff is visible in the school.
- **Pacing.** Start with one object in motion and one usable control. A first reaction makes the next problem imaginable. Put quieter lab activities between short bouts of workbench play. Introduce novelty through a new cup route, an unfamiliar sample, or a different reaction speed while keeping the same interaction.

### Phase 0 — Establish the comparison and define the loop

Use the current Unity source as the comparison. The newest listed APK predates the latest mixing and world-outcome changes. Record a fresh run from the first playable frame through the first reaction and the next voluntary action. Use the latest suite trace and screenshots as a functional baseline and observe first-time players separately. Sketch the incoming cup, dropper, piston, gate, bell, and return tray at phone scale. Use a simple visual goal such as getting the cup to the bell.

**Completion check.** The first goal, player decision, and mechanical result are identifiable from the board. Keep the comparison and prototype separately playable. Use the workspace on D: for test copies and build staging.

**Done (19 Dec 2026).** The baseline is in [`Docs/workbench/phase-0`](Docs/workbench/phase-0): the [suite trace](Docs/workbench/phase-0/baseline-trace.txt) from the current source, plus captures of the [first frame](Docs/workbench/phase-0/baseline-first-frame.png), the [shelf after the first reaction](Docs/workbench/phase-0/baseline-after-first-reaction.png) and [free mixing](Docs/workbench/phase-0/baseline-mixing.png). In that trace the fresh profile reaches the first pour in about 4 s and the foam reward in 4.3 s. The [board sketch](Docs/workbench/phase-0/board-sketch.png) lays out the incoming cup, dropper, piston, gate, bell and return tray on a 20:9 screen. The first-time player observation still needs people.

### Phase 1 — Make the first drop worth playing

Build one self-contained workbench with the existing bench frame and glassware where they fit. Show the cup already moving on the first playable frame. Set a pacing target of about three seconds to the first input and ten seconds to the first full payoff after the bench is ready. Let the drop land, bubbles rise, the gate move, and the bell ring before a message appears. Offer one short gesture hint if the player hesitates. Let the player try again immediately after a miss. Keep the prototype independently replayable while testing the hook.

**Completion check.** A first-time player can discover the gesture, see how their input changed the apparatus, and retry without instructions or resource loss. The tap alternative and relaxed pace can complete the board.

**Built (19 Dec 2026).** `UI/ReactionWorkbench.cs` sits on the shared `BenchScene` frame. Open it from **Settings → „რეაქციის მანქანა (საცდელი)"** (also on a phone) or, in the Editor's Play mode, **Chemistry Lab → Reaction workbench prototype**. It saves nothing and does not touch the opening.

- **The board.** A cup of baking soda (labelled „საცხობი სოდა") is already moving along the rail on the first frame. The tray shows the vinegar jar. The dropper follows a press or drag along its rail, a faint line shows where a drop will fall, and releasing lets one drop go. A tap works the same way.
- **The chain.** A hit fizzes at once: foam, bubbles, pops and a „შიშინებს!" label with the gas symbol. Gas caught by the hood lifts the piston, the piston flips the gate, and the cup knocks the bell (swing, flash, sparkle and sound). The words („ზარი დარეკა!" and why) come 0.9 s after the bell, with a „კიდევ ერთხელ" replay button. The gate and piston stay up while the payoff shows.
- **Misses.** A miss leaves a puddle and an „ასცდა" label with the dash symbol. A flat cup goes to the „უკან" tray and comes back round along the bottom lane for a free retry. Nothing is spent.
- **Help and pace.** After 4 s with no input there is one ghost-hand drag from the dropper to the cup and one line of text. It clears on the first touch. „მშვიდი ტემპი" (relaxed pace) halves the cup speed and stretches the fizz to cover the same stretch of rail. With reduced motion the dropper jumps straight to the finger, there are fewer bubbles, and the bell flashes without swinging. The piston, gate and labels still show every result.
- **Pacing.** At normal speed the cup reaches the fork 6.7 s after opening, so a drop in the first 3–4 s gives the bell at about 7.5 s. That is inside the 10 s target.

**Verified.** `LabOpeningChecks` passed in the live Editor (229 s). Its new workbench step waits for the hint, misses once and checks that the cup stays flat and loops back. It then hits through real pointer events (bell, gate up) and completes the board again at relaxed pace. That step first caught relaxed cups arriving flat, which is now fixed. [First frame](Docs/workbench/phase-1/first-frame.png) · [Bell payoff](Docs/workbench/phase-1/bell.png). Not yet tested by people: whether a first-time player finds the gesture without the hint, and how it feels on a phone.

### Phase 2 — Teach one rule across three boards

| Board | What the player does | What the player can learn in play |
|---|---|---|
| **1. Make it move** | Release vinegar into the slow bicarbonate cup and reach the bell. | The bubbles move the piston. The player sees the cause and effect before it is named. |
| **2. Make it work with a different liquid** | Choose lemon juice or water, with different jar positions and readable labels. Let either choice play out in the same apparatus. | Another familiar acid can make gas with bicarbonate. Water gives a different outcome in the unheated setup. The player can apply the rule to a fresh choice. |
| **3. Use the timing of the reaction** | Use the same gesture on a route where the drop can be released earlier or later. Try the existing acid–chalk and acid–bicarbonate examples if their speed difference can be shown clearly. | A reaction can give the desired effect and still be too late for this gate. An earlier dose can make a slower reaction useful. |

Use the curated reactions in `Progression/Mixing.cs` where they fit. Keep the chemistry result distinct from the apparatus timing. The virtual machine can amplify the motion or speed up a wait, with a clear time-lapse cue when needed. Preserve which inputs produce gas. Accept any route that creates the needed effect in time. Give the player physical results they can read, with no persistent highlight on the correct jar and no required answer buttons.

**Completion check.** The three boards use the same action. A player has reasons to vary the material or release point based on what they observed. The later boards work as trials of the same rule with different layouts or visible cues.

**Built (19 Dec 2026).** All three boards share one board, one gesture and one apparatus (`ReactionWorkbench.Setups`). What a landed drop does comes from `Mixing.Find(drop, cup)`, the bench's curated, unheated results, so the chemistry matches free mixing.

| Board | Tray (in order) | Cup | What happens |
|---|---|---|---|
| 1 · აამოძრავე | vinegar | baking soda | as in Phase 1 |
| 2 · სხვა სითხე | water, lemon juice | baking soda | Water lands and the soda layer turns wet: „იხსნება, ბუშტუკები არა" with the dissolves symbol, then the cup goes round. Lemon juice fizzes and rings. Water is first in the tray, and the tray marks only the current choice. |
| 3 · დროზე | vinegar, water | chalk | Chalk's gas starts 3 s after the drop: „ნელა იწყება…", a few tiny bubbles, then the full fizz. A late dose reaches the fork before its gas: „დაგვიანდა" plus a dash symbol, and the cup goes to the tray. An early dose rings. Water on chalk does nothing („ბუშტუკები არა"). |

There are four distinct outcomes, each with a word and a symbol: miss (puddle), no gas (wet cup), late gas, and the bell. The dropper names its liquid beside the tube, and the cup names its substance. The top-left of the stage shows „დაფა N/3 · name". After the bell, „შემდეგი დაფა" leads on (the last board loops back to the first) and „კიდევ ერთხელ" replays. There are no answer buttons and no persistent highlight on the right jar. The 3 s chalk delay is a design value for the gate's timing. Mixing only says vinegar and chalk make gas, not how fast.

**Verified.** `LabOpeningChecks` passed (272 s) through all three boards. On board 2, water landed without gas and never rang, then lemon rang. On board 3, a dose at x ≥ 0 was flagged late and never rang, then an early dose rang. [Board 2 payoff](Docs/workbench/phase-2/workbench-board-2.png) · [Board 3 payoff](Docs/workbench/phase-2/workbench-board-3.png)

### Phase 3 — Test voluntary play and learning transfer

Compare the current opening and the workbench with first-time players on a phone. Observe time to first action, hesitation, recovery after a miss, and what they do after the first success. Offer an obvious replay and a next board with no instruction to continue. Then give them a fresh setup with the jars rearranged and the answer cue removed. Record what they try first and how they change their approach after seeing the result. Bring the rule back after a short unrelated activity if the session allows. Ask what they expected after they have acted. Using the rule is evidence even when the player never says “carbon dioxide.”

**Decision gate.** Look for both voluntary replay or progression and independent use of the rule in a fresh setup. Record observations only after a real playtest. If players aim well and choose liquids randomly, make the chemical effects easier to read and more consequential. If they understand the rule and stop, improve the gesture, board design, and payoff before adding content. Passing the existing automated suite verifies functionality. First-time player choices answer whether the loop is enjoyable and whether the knowledge carries over.

### Phase 4 — Put the proven loop into move-in day

Start close on the apparatus inside the player's own lab. Give them the first turn as soon as the screen is ready. After the bell, pull back to the room so they can keep or place their first working machine. Use one short teacher line after the payoff to frame the next goal. Let the Dream Board preview a future apparatus or the crystal lamp and show what it will let them do. Keep free mixing available for open-ended experiments. Give the first exhibition a chance to show a machine or result the player made and can revisit. Keep the existing saved-beat route for Continue and award the opening reward once.

**Completion check.** A fresh player acts promptly, can show what changed because of their work, and can point to something they want to make next. Check Start Over, Continue, exit and resume, replay, and a single reward. Compare the revised first minute with the baseline.

**Built (19 Dec 2026).** New profiles (and Start Over, which uses the same `Opening.Prepare`) get the `machine_opening` flag and play the **machine route**. Saves that already have a beat keep the route they started on: the lab-first foam route or the older classroom route.

- **First turn.** The move-in board (`ReactionWorkbench.OpenFirst`: board 1 only, no board counter) is the first screen, in the player's own lab. The banner reads „დარეკე ზარი რეაქციის მანქანით". Leaving early is fine: the lab workbench („[E] რეაქციის მანქანა") reopens the board, and resuming the game at this beat reopens it too.
- **Payoff and reward.** The first bell pays the 25-coin opening reward once and sets `first_machine_built`. After the bell, „ლაბორატორიაში დადგმა" closes the board. The `first_machine` item („რეაქციის მანქანა", drawn as a small machine with a cup, piston and brass bell) is added and placed in a free display spot with `PlaceAnywhere`, the way the steam wheel is. One teacher line follows: the machine works and stands in the lab, it will be the first exhibit, and the second needs a new reaction at the mixing bench.
- **What follows.** The first exhibit is the machine (`Opening.FirstExhibit`, named „ჩემი რეაქციის მანქანა", in brass). The foam shelf visit is skipped, and the existing Dream Board (crystal lamp), free mixing, second exhibit, investigation and first exhibition all follow unchanged. Using the machine in the room opens the workbench with all three boards and pays nothing more. The shelf's second-exhibit picker now opens on this route too, and the foam position button appears only when the foam is owned.
- **Resume.** At the Demo beat, the machine route returns to the board until the bell has rung once, then always resumes at the Goal beat. The foam route's resume rules are unchanged.

**Verified.** `LabOpeningChecks` passed from a fresh profile on the machine route through the fair and free play (267 s). It checked that the board is the first screen, that leaving before the first drop and reopening from the bench keeps the beat, and that the Dream Board previews the lamp. It then hit by touch and checked one bell, the 25 coins and the built flag, and that the machine was placed in the lab and pinned as the first exhibit. Finally, using the machine in the room opened the boards without paying. A hand run in Play mode repeated the bell, the single reward, the teacher line and the placement. [First screen](Docs/workbench/phase-4/opening-machine-first.png) · [Bell](Docs/workbench/phase-4/opening-machine-bell.png) · [Machine in the lab](Docs/workbench/phase-4/machine-in-lab.png)

**Not covered.** Resuming a real saved game at the Demo beat across an app restart is not automated; the rule is in `Opening.Initialize`. The suite's `-foamTapOnly` and `-foamDragOnly` launch flags expect the foam route, which new profiles no longer take, so they would need a pre-machine save. The starting room has two display spots: the machine takes one and the crystal lamp the other. A player who never expands the lab before winning the fair gets the fair trophy in storage rather than auto-placed.

### Phase 5 — Extend the core loop through school problems

Adapt one classmate problem at a time. For example, let the player choose and test a setup that lights Nika's lamp, then see it still working in the hallway. The property they discover should determine the result. Reuse the same interaction and readable feedback where they fit. Bring earlier ideas back across new settings so players benefit from remembering them. Let free mixing, lab ownership, and the exhibition support that play. Keep the rollout focused on problems that make the shared loop more interesting.

**Completion check.** Test each integrated problem at phone size, including accessibility and saves. Watch whether players come back to play again and whether they apply a familiar rule in a new context. Expand the campaign after the first integrated problem meets both checks.

**First problem built (19 Dec 2026): Nika's lamp.** In chapter 4, the „ნიკას ბატარეა" exhibit (notes board, at two hearts) now opens a workbench problem board (`ReactionWorkbench.OpenProblem`) instead of the mystery screen. The other four mysteries keep their screens until this one passes the player checks.

- **Same gesture, same apparatus.** The cup holds lemon with a copper plate already in it („ლიმონი + სპილენძი"). The tray offers the copper plate, the zinc plate and the iron nail, with copper first, as Nika had it. The dropper drops the chosen metal as a plate. The piston is replaced by Nika's lamp.
- **The property decides.** The same metal again gives „ერთნაირი ლითონი — დენი არა" with the dash symbol: the lamp stays dark and the cup goes round. A different metal (zinc *or* iron) gives „დენი!": the lamp lights with a warm glow as the cup passes under the contacts, the gate flips and the bell rings. The words („ნათურა ანთია!" and why) follow the payoff. „დასრულება" closes the board and „კიდევ ერთხელ" replays it. The rule is "two different metals", not "pick zinc": iron works too.
- **Saves and reward.** The first bell calls `LabStage.Reward(m)`, the same coins, flag and thank-you the mystery screen used, which now live in one shared method. It pays once, and a dark lamp never solves it. Her hallway lamp (Investigations Phase 4) then shows lit, and the thank-you toast still says where to see it.

**Verified.** `LabOpeningChecks` passed (289 s). In chapter 4 the suite opens Nika's problem from the notes board. Copper stays dark, does not solve the mystery and never rings. Zinc then lights the lamp, rings the bell and solves the mystery, with exactly 40 coins paid. The end-of-run check confirms the hallway lamp shows lit. A hand run in Play mode checked the lit lamp's look. [Nika's lamp lit](Docs/workbench/phase-5/nika-lamp.png)

**Not done yet, by design:** the other classmate problems (Mariam's quartz, Nika's breath, Ana's basil, Levani's expedition). The plan expands only after this first problem meets both player checks: players come back to it and apply a known rule in a new context.

## Investigations and warm school lab UI

The design goal is for players to decide what to test, use the evidence to reach a conclusion, and see what their work changed. The redesign starts with the teacher's unknown-liquid mystery before the first exhibition.

**Visual direction.** The owner chose a warm school lab. Use cream enamel panels, muted green work surfaces, restrained brass accents, and crisp pixel edges on frames, buttons, and icons. Keep the original Qimia Lab style, readable Georgian text and numbers, and the current touch target and safe area standards. Give the apparatus, samples, and their reactions priority on the screen. Reuse the shared Unity UI and pixel sprite components where practical.

**First mystery.** The teacher lends one virtual test tool. Highlight it and show one short hint, then let the player test the known reference or any unknown sample first. Each test affects only the selected sample. Keep the observations on the tray as readable labels or symbols as well as colours. Replace the existing smell and texture clues with evidence from the bench. Ask the player to choose an answer and the observation that supports it. Let players retry without spending materials, and keep the observations visible after a wrong conclusion.

**Exhibit and saves.** Show the sample and the player's chosen evidence together in a case they can revisit. Reuse the first exhibition route, `acid_test` exhibit ID, and reward rules. Store the evidence in a backward-compatible form and use a standard label for older cases. Confirm that reopening or resuming the mystery never repeats a reward or requires replaying an exhibit already earned. A save version bump requires a real migration because the current loader starts older versions over.

| Phase | Work and completion check |
|---|---|
| **0. Baseline** | Label a build from the current Unity project. Record the existing move-in through first exhibition so the team can compare the same flow with the redesign. |
| **1. Bench UI** | Establish the warm school lab look on the apparatus, sample tray, tool, observation markers, and exhibit case. Verify legibility and touch targets at phone sizes, including safe areas and cues that work without colour. |
| **2. First mystery** | Build the individual tests, evidence comparison, conclusion, and inspectable exhibit. Check tap and drag, a wrong conclusion and retry, back and reopen, save and resume, and a single reward. |
| **3. Playtest and tune mixing** | Compare the old and new mystery with first-time players. Ask what convinced them and see whether they can use the same principle on a different sample. Carry the readable contact and reaction timing into regular mixing. Give fizz, colour changes, and solids distinct feedback. Try one useful variable where it gives the player something to reason about, and keep free mixing quick and exploration affordable. |
| **4. World consequences** | Give existing chapter problems distinct outcomes. For example, let the player see Nika's working lamp or Ana's recovering basil on a later visit. Give tools, lab projects, and exhibitions a purpose in those problems. Watch whether players can point to what they changed and name something they want to do next. |
| **5. UI rollout and campaign verification** | Extend the proven style to dialogue, HUD, journal, shop, and exhibitions. Reduce competing prompts and reward messages as each screen is revised. Test the first exhibition on a physical phone, then check later chapters, reduced motion, screen sizes, and existing saves. |

**Phase 0 baseline.** The Windows build in [`Builds/InvestigationBaseline`](Builds/InvestigationBaseline) was built with Unity 6000.6.9f1 from the preceding project state. The [playthrough trace](Builds/InvestigationBaseline/Playthrough/opening-trace.txt) and captures record the lab-first move-in through the first exhibition, including the previous mystery question and result.

**Phases 1–2 implementation.** The new bench uses a cream frame, sage worktop, select-and-drag indicator dropper, and four pixel-art sample cards with Georgian labels and distinct observation symbols. The player can start with any sample. Comparison unlocks after testing the reference and an unknown. Each observed result is saved as it is revealed, and a wrong conclusion keeps the observations available. Confirming a matching sample and observation awards one exhibit and 35 coins. The first exhibition case opens the player's sample beside the known reference and displays the recorded evidence. Same-version profiles with an earlier `acid_test` award see its standard label.

**Milestone checks.** `LabOpeningChecks.Run` passed from move-in through free play in 184 seconds. It verified that the player can start with an unknown, reload the saved observation, drag the dropper onto the reference, retry a wrong conclusion, and receive the exhibit and reward once. It also opened the evidence case and the standard label from a save without the new fields. The comparison screen was checked at 16:9, 4:3 and a simulated landscape notch. Unity MCP returned `MainLab.unity` as the active scene in the live Editor.

**Phase 5 rollout.** The owner moved this phase ahead of phases 3 and 4. Dialogue, HUD, journal and its pages, both catalogues, and exhibition rewards now share the investigation's cream enamel, muted sage and brass. The goal yields to open screens and shows a single exhibit count. Notifications wait through investigations and exhibition transitions. Cosmetics show the equipped state on the item without repeating it in a separate notification. Exhibition cards show the new rank immediately with reduced motion enabled.

**Phase 5 verification.** The Editor campaign run passed from move-in to free play in 199 seconds, with one overlay at a time and all queued notifications shown. It opened the redesigned journal, map, settings and shops, verified the reduced-motion rank reveal, and exercised the earlier investigation and exhibit saves. The device suite loaded 33 saved checkpoints and checked the HUD and completion card at 16:9, 20:9, 4:3 and simulated notch dimensions. The live Editor reported `MainLab.unity` through Unity MCP. ADB detected no physical phone for the hands-on check.

A focused run with the final source checked dialogue choices and settings controls against landscape notch bounds. It toggled reduced motion in the settings screen and bought a coat in the catalogue, verifying the coin deduction, the equipped state and the single confirmation on the item. The weekly-prize label fit on one line.

The owner asked to keep Unity test copies and build staging on D:. The local Phase 5 project copy uses `Temp/phase5-android` and the test captures and logs use `Temp/qimia-verification` under the workspace.

The signed [Phase 5 Android test APK](Builds/Android/QimiaLab-warm-school-lab.apk) built successfully and passed signature verification. The hands-on phone check is pending.

**Phase 3 mixing (19 Dec 2026).** Every regular mix now uses the opening's readable pour: the jar tips, the stream reaches the liquid with a contact splash and sound, and the second landing starts the reaction (`MixBenchUI.Pour`, formerly `DemoPour`). A new pair starts in a clean flask. Each sign has its own sound over the reaction (high fizzing pops for gas, a rising swirl for colour, low settling taps for a solid), and the settled solid stays in the flask. The result caption under the flask shows the guess-tile symbol beside the words, so it reads without colour. **The variable:** with the burner lit, a reaction that also happens cold runs 1.6× faster and the explanation says why (hot particles move faster). Heat-only results are unchanged. `LabOpeningChecks` now waits for each pour instead of assuming instant picks; it passed from a fresh profile through free play in the live Editor (via Unity MCP). [Gas caption and symbol](Logs/LabScreens/opening-bench.png)

Still open in Phase 3: the first-time player comparison (needs people).

**Phase 4 world consequences (19 Dec 2026).** Four classmate problems now stay visible in the school until solved, then show the result (`World/MysteryOutcomes.cs`, placed in `SchoolAreas.BuildOutcomes`):

| Mystery | Where | Before → after | Purpose it points to |
|---|---|---|---|
| Ana's basil | greenhouse, back left | wilted ochre leaves → green, upright | test other solutions with the indicator |
| Nika's battery | hallway, left of the cases | dark bulb → lit bulb with a warm glow | opens the battery research project on the research board |
| Mariam's mineral | hallway, right of the cases | three unsorted stones → the quartz point on top | minerals turn up in the storage crates |
| Levani's expedition | reading corner wall | map with a question mark → cave pinned in red | the same fizz on the bench: chalk + vinegar |

Each prop's prompt explains what is wrong before the mystery is solved, and what the player changed afterwards. The thank-you toast now ends with where to see the result (`Mystery.Seen`). Nika's breath has no world prop (nothing natural to show). `LabOpeningChecks` passed in the live Editor with all routes reachable (hallway 10/10, greenhouse 4/4, reading 3/3), and `Core` asserts all four outcomes show their solved state at the end. [Hallway before](Docs/visual-redesign/phase-4/outcomes-hallway-before.png) · [after](Docs/visual-redesign/phase-4/outcomes-hallway-after.png) · [Greenhouse before](Docs/visual-redesign/phase-4/outcomes-greenhouse-before.png) · [after](Docs/visual-redesign/phase-4/outcomes-greenhouse-after.png) · [Reading corner after](Docs/visual-redesign/phase-4/outcomes-reading-after.png)

The captures predate a final colour tweak that made the sick basil duller, with brown spots. Still open in Phase 4: watching whether players can point to what they changed (needs people).

## Game feel — Lab-first opening and the crystal project

**Approved order.** Verify the current restart and build, tune the first reaction, then move the opening into the player's own lab. In the later lab-first opening, the teacher points out the jars and the player pours both. Continue with a visible future project and one clear goal at a time, then test through the first exhibition before applying those changes to later chapters.

**Restart and builds.** A fresh profile and Start Over now begin in the personal lab, with the workbench as the first goal. The previous source began with the classroom teacher. Continue keeps existing saved beats, including the old classroom route for saves that were already there. The Windows executable in `Builds/ChemistryLab` is dated 18 Nov 2026 and the newest APK in `Builds/Android` is dated 11 Dec 2026. Both predate this work. The exact executable or APK used in the reported session is unconfirmed.

**First reaction.** In the lab-first opening, the teacher is nearby and the player starts the experiment from their workbench and pours both marked jars. The jar tips, the stream enters the flask, and foam climbs through the liquid and neck before spilling over the rim. Liquid contact and overflow have separate sounds. The discovery card carries the reward after the flask payoff. Predictions and the discovery book become useful after the first experiment with the normal bench.

**Goals and ownership.** Move-in gives the player one goal at the bench and an optional Dream Board showing the crystal lamp. After foam, the next goal is to see the sample and choose its place on the shelf. Opening and closing the shelf introduces exhibition progress with one exhibit already earned. The ID card can be edited from the Dream Board or journal. After the first exhibition, the Dream Board opens the existing crystal research, shows the current step, and links to room placement after completion. The crystal reward uses a free display spot when available. The original room now has space for both the fair trophy and the lamp, with existing saved slot indices preserved.

**Pacing after the first fair.** The next goal points at the storage samples the teacher just mentioned. Ideas are available by choice. Later, classmate thank-yous finish before the exhibit card appears, and postponing an exhibition waits for the player to enter its hall.

**Verification.** The new lab-first tap and drag paths passed in the Editor. The full opening suite passed in 184 seconds through the Grand Fair and free play, including the Dream Board handoff to research and a completed crystal project placing its lamp in the lab. Isolated save checks confirmed that Start Over reaches the personal lab with a route to the workbench, an older demo save stays on its classroom route, and Continue after earning the foam goes to the shelf with the original reward. Physical phone testing remains pending.

## Current gameplay work — Pacing and player ownership

The owner chose two opening priorities. The player's first reason to care is building a lab that feels like theirs. On move-in day, the Dream Board gives them an optional glimpse of a project they could one day make for that room.

Build pacing through changes in activity and intensity. Introduce novelty one idea at a time, show something worth coming back to before it becomes available, and connect each immediate goal to the exhibition and to the player's future lab. Give the player problems that call for a prediction, a choice, or evidence, then show what their work changed.

1. **First exhibition.** The foam becomes the first object on the discovery shelf. Give the player a small choice about where to display it and one clear goal at a time. Once the player chooses a second exhibit, make the unknown-liquid investigation available immediately. The shop and Ana's colour reaction can enrich the opening without holding up the exhibition. Bring the trophy back to the player's own lab.
2. **Rest of the campaign.** Give each chapter a distinct problem and a different kind of play. Revisit a teased unknown sample in the Elements Gallery, model a familiar phenomenon in Molecules, make Nika's battery work at the Reaction Festival, diagnose Ana's greenhouse basil, and let players show discoveries and projects they chose at the Grand Fair. Pay off early hints in play and show results in the lab or school. Review how many systems each milestone introduces at once.
3. **Verification.** Play the first exhibition on a fresh profile without a tool purchase, try the optional colour path, and resume saves made at the previous shop and Ana beats. Watch first-time players on a phone and check whether they can name their immediate goal and something they want to build. Repeat across the campaign once the later chapters are revised.

**First exhibition implementation.** The move-in Dream Board previews a crystal lamp, and the discovery shelf lets players move the foam jar and select their second exhibit. Selection leads directly to the teacher's unknown samples. The player can start the investigation when ready and return if they close it. The shop stays optional. Ana acknowledges a colour discovery at the first exhibition, and the teacher gives the player a reason to look at the storage samples next. Saved beat numbers are retained for profiles that were in the old shop or Ana sequence.

**Verification status.** Game and Editor scripts compiled with the project's Unity Roslyn inputs. In an isolated Unity project, `LabOpeningChecks.Run` passed in 190 seconds from a fresh profile through the Grand Fair, free play, and save recovery. The opening check exercised the Dream Board, shelf placement, exhibit selection, and investigation without a purchase. Two focused load checks passed for the former shop and Ana beats. The shop save could choose a previously declined reaction, and the Ana save kept its pins, tool, and coins on the way to the investigation. The optional colour scene, later chapter redesigns, and first-time player phone testing are pending.

## Visual redesign — Chemistry-first art and layout

**Phase 5 — Automated verification passed. Physical phone check pending.** The whole-map overhaul is implemented locally at **24 pixels per world unit (PPU)**. The owner chose to keep the original in-game player, teacher, classmates, and visitors with their original sprites, animations, and portraits. Preserve the player's appearance and cosmetic customization. The Android phone check below covers the visual pass.

**Historical character studies.** The [side-by-side comparison](Docs/visual-redesign/character-studies/character-comparison.png) records the four styles explored before the owner restored the original cast.

| Option | Character density | Direction |
|---|---:|---|
| A | 16 PPU | Round chibi with pigtails, warm shading, and a short coat |
| B | 24 PPU | Soft workwear with swept hair, muted teal, and a relaxed coat silhouette |
| C | 16 PPU | Chunky retro with curls, a bold outline, and a work apron |
| D | 24 PPU | Taller silhouette with a smaller face, straight bob, and simple work clothes |

**Original character pipeline.** The cast uses the original character art and animator. Skin tone, hair colour, six hairstyles, and shirt colour use their existing saved choices. The cosmetic shop retains coats, hats, and goggles. The [Option C world preview](Docs/visual-redesign/character-studies/c-in-game.png) and [ID-card preview](Docs/visual-redesign/character-studies/c-id-card.png) document the earlier trial.

**Integrated hair sprites (12 Dec 2026).** The five alternate hairstyles are drawn directly into the player's idle and walking frames in `Assets/Resources/PlayerHair`. The game and ID card use the same sheets. Short hair uses the original sheet, and the palette shader still applies the player's saved colours. The Phase 5 Android APK predates this change.

**Verified in Unity.** The player, teacher, classmates, and visitors use the original sheet. A Play Mode check passed for live walking, the six hairstyles, saved player colours, an equipped coat and goggles, and the original ID-card preview. [Original cast in the redesigned lab](Docs/visual-redesign/character-studies/original-characters-world.png) · [Original customization screen](Docs/visual-redesign/character-studies/original-characters-id-card.png)

Make the opening room read as a working chemistry lab through warm-white worktops, recognizable glassware, practical equipment, and experiments in progress. Keep characters simple and expressive, with visible pixel clusters and restrained shading. The owner's attached screenshot is a mood reference for a bright lab with white worktops. Draw original layouts, equipment, and sprites.

### Phase 1 — Compare sprite scales

Review the [side-by-side room and mixing comparison](Docs/visual-redesign/sprite-studies/comparison.png) and the [native-size sprite crops](Docs/visual-redesign/sprite-studies/native-sprite-crops.png). The folder also contains transparent sprite samples and native room and mixing compositions. These are concept assets in `Docs`, separate from Unity's imported art.

| Study | Character frame | Workbench width | Flask height |
|---|---:|---:|---:|
| 16 pixels per world unit (PPU), existing art target | 24 × 36 px | 64 px | 12 px |
| 24 PPU | 36 × 54 px | 96 px | 18 px |
| 32 PPU | 48 × 72 px | 128 px | 24 px |

Each study shows the same player, teacher, 4-unit bench, cabinet, and ¾-unit flask at the same phone display size, with a mixing close-up. Each world study has one density, consistent perspective, light direction, and outlines. Full-screen apparatus uses its own close-up scale.

**Completed (11 Dec 2026).** All nine native PNG dimensions, the visible bench width and flask height, and the study previews were checked. The owner selected **24 PPU**, with a 36 × 54 px character frame, a 96 px workbench width, and an 18 px flask height for the approved proportions.

### Phase 2 — Build the opening lab, personal lab, and mixing bench

Confirm Unity framing at **24 PPU** before importing the set. Use point filtering, disable mipmaps, and align ground pivots. Replace the table grid with a demo bench visible from spawn, a wet-work area with a sink and sample storage, and an area for models and reference materials. Keep the central aisle and both door approaches open. Give the personal lab a worktop, sample storage, and a discovery display that grows through its four existing stages.

Build mixing around an Erlenmeyer flask with visible liquid and reaction layers, overflow anchored at the mouth, and guess controls below the apparatus. Keep the bench canvas, Georgian labels, accessibility settings, and touch targets.

**Completion check.** Compare the opening lab and mixing bench at phone size. Check the flask through a full drag and tap interaction. Use `SchoolLayout` as the source of station placement and verify reach, collision, depth, goal trails, tap-to-walk, and the lab key. Verify routes from spawn to the teacher, every station, and both doors, and check the personal lab across its four stages.

**Implementation (11 Dec 2026).** The opening room has ceramic tiles, warm-white worktops, separate wet-work and model areas, a demo island, and recognizable glassware. The personal lab has a matching worktop and discovery shelf. The mixing bench has a pixel-art Erlenmeyer flask, an interior mask for liquid and reaction particles, overflow at the lip, and space below the apparatus for guesses. New fixture sprites are generated at 24 PPU with point filtering and no mipmaps. The camera retains the existing gameplay framing. At 16:9 its base view is 20 × 11.25 world units, which matches the 480 × 270 study at 24 PPU.

**Verification (11 Dec 2026).** The opening suite passed in 258 seconds, including all four personal-lab stages. After the final shelf and pour refinements, Unity recompiled and a focused Play Mode check passed for a real UI tap and drag, reaction on landing, guess row separation, routes to seven classroom stations and both doors, tap-to-walk, and the lab key. Inspected the [opening lab](Docs/visual-redesign/phase-2/opening-lab.png) and [mixing bench](Docs/visual-redesign/phase-2/mixing-bench.png) captures. The four aspect-ratio camera bounds were checked from the framing formula. Full device layout checks and real-phone testing remain scheduled for Phase 5.

### Phase 3 — Redesign remaining benches, investigations, and characters

Give each activity a recognizable centerpiece, such as a tube rack and dropper, a solution vessel and dial, or a burner and wire loop. Make drag previews, targets, and reactions easy to distinguish. For future character additions, match the original sprite proportions, animation frames, and palette-driven customization. Keep the existing minigame rules, controls, rewards, unlocks, and save data.

**Completion check.** Verify the normal interaction in each bench and investigation mode. Check drag and tap, Georgian text fit, safe areas at 16:9, 20:9, notched, and 4:3, and the existing character customization options.

**Implementation (11 Dec 2026).** The benches share a simple tiled backdrop, a muted tray, and warm-white and steel apparatus. The colour lab has a six-tube rack and dropper, solutions use a graduated beaker, and the flame test uses a burner and wire loop. The folded modes share the same fixtures. Investigations now depict the actual samples, including minerals, limewater, lemon batteries, and soil. The original character pipeline is described at the top of this handoff. [Colour lab](Docs/visual-redesign/phase-3/colour-lab.png) · [Solutions](Docs/visual-redesign/phase-3/solutions.png) · [Flame test](Docs/visual-redesign/phase-3/flame-test.png)

**Verification (11 Dec 2026).** The opening suite passed through free play in 257 seconds in an isolated Unity copy. It exercised the opening, ID card, hero-bench recipes and controls, and investigations. After refining the rack spacing and full-screen safe-area padding, a focused Play Mode check opened all 14 kit screens with parts and verified the primary action stays inside the safe bounds at all four simulated sizes. Real-phone testing is scheduled for Phase 5.

### Phase 4 — Redesign the remaining rooms

Overhaul the whole existing map, including a final consistency pass in the opening room and personal lab. Apply the same 24 PPU treatment, perspective, light direction, and restrained palette to floors, wall and baseboard trim, doors and signage, shelves and counters, furniture, equipment, and small props such as books, boxes, pots, samples, and fixtures. Give each room a distinct landmark and keep detail sparse around paths and controls. Include the hallway, storage, reading corner, greenhouse, and exhibition hall, with the existing room connections and progression.

**Completion check.** Review an overview and a walking-height screenshot from each room against the shared sprite rules. Verify routes, station access, goal trails, and the lab key across the redesigned rooms.

**Implementation (11 Dec 2026).** The whole map shares 24 PPU floor tiles, wall panels and caps, glazed doors, room signs, pale worktops, and muted steel fixtures with brass accents. Timber underfoot marks the reading corner, and a glazed wall and rows of planting beds mark the greenhouse. The hallway has a directory, storage has a supply counter and labeled crates, and the exhibition hall has display cases and a demonstration stage. The opening lab and all four personal lab stages use the same finishes and small props. Personal lab floor, wall, and table styles still use their existing saved selections.

**Verification (11 Dec 2026).** An isolated Unity Play Mode check passed 36 routes to stations, interactables, and doors across the school, plus 50 route checks across personal lab stages 1–4. The goal trail appeared in the exhibition hall and the lab key walked the player through the hallway and classroom into the personal lab. All three expansion purchases succeeded, and the mint floor and sage wall styles appeared after purchase. Reviewed the room and gameplay camera captures at 1280 × 720. Full opening and device suite reruns and physical phone testing are next.

| Room | Overview | Gameplay camera |
|---|---|---|
| Opening lab | [Overview](Docs/visual-redesign/phase-4/classroom-overview.png) | [Gameplay](Docs/visual-redesign/phase-4/classroom-walking.png) |
| Hallway | [Overview](Docs/visual-redesign/phase-4/hallway-overview.png) | [Gameplay](Docs/visual-redesign/phase-4/hallway-walking.png) |
| Storage | [Overview](Docs/visual-redesign/phase-4/storage-overview.png) | [Gameplay](Docs/visual-redesign/phase-4/storage-walking.png) |
| Reading corner | [Overview](Docs/visual-redesign/phase-4/reading-overview.png) | [Gameplay](Docs/visual-redesign/phase-4/reading-walking.png) |
| Greenhouse | [Overview](Docs/visual-redesign/phase-4/greenhouse-overview.png) | [Gameplay](Docs/visual-redesign/phase-4/greenhouse-walking.png) |
| Exhibition hall | [Overview](Docs/visual-redesign/phase-4/exhibition-overview.png) | [Gameplay](Docs/visual-redesign/phase-4/exhibition-walking.png) |
| Personal lab, stage 1 | [Overview](Docs/visual-redesign/phase-4/personal-lab-overview.png) | [Gameplay](Docs/visual-redesign/phase-4/personal-lab-walking.png) |
| Personal lab, stage 4 | [Overview](Docs/visual-redesign/phase-4/personal-lab-expanded-overview.png) | [Gameplay](Docs/visual-redesign/phase-4/personal-lab-expanded-walking.png) |

### Phase 5 — Verify the complete redesign

Run one focused check per production phase, then run the full opening and device suites after integration. Verify the opening, mixing interaction, and room navigation on a real phone before closing device review.

**Completion check.** Record suite results, the phone used, and any open issues in this handoff.

**Opening suite (11 Dec 2026).** The final rerun passed in 266 seconds in an isolated Unity project with a fresh test profile. It exercised the opening through the fair, ending, and free play, including bench input, room routes, lab expansion, and save recovery checks. The run produced 44 resume points for the device suite.

**Device suite (11 Dec 2026).** The final rerun passed all 44 save resumes, HUD and dialog safe-area checks at four simulated sizes, and the offline code check. Peak room average was 310 bytes of managed allocation per frame across the seven rooms and mixing bench, below the 1 KB/frame budget. The Editor test now keeps the profiler running between rooms to prevent missing samples during batch runs. Local reports are in `Logs/phase5-opening-result.txt`, `Logs/phase5-device-result.txt`, and `Logs/phase5-mix-result.txt`. [Notched screen dialog](Docs/visual-redesign/phase-5/device-notch-card.png)

**Mixing bench layout.** The result panel now gives the Georgian reaction explanation more room. A focused Play Mode check tapped the first jar and dragged the second to the flask. It verified that the flask, worktop, and captions clear the guess controls and reaction text at 16:9, 20:9, 4:3, and simulated notched 19.5:9. The opening suite resizes and captures its canvas in one frame, so use these settled-layout captures for the mixing bench. [Notched guess controls](Docs/visual-redesign/phase-5/mixing-notched-guess.png) · [Reaction and explanation](Docs/visual-redesign/phase-5/mixing-reaction.png)

**Physical phone check pending.** Android Debug Bridge found no connected device. The [Phase 5 test APK](Builds/Android/QimiaLab-phase5.apk) built successfully and passed Android signature verification. It is a local ARM64 build for Android 8.0 or later. Use a test phone or separate Android user profile for a fresh game. Play through the opening, tap one ingredient and drag the other into the flask, and check that the liquid and reaction stay visible, with the guess row below the apparatus. In landscape, check Georgian labels, both display edges, touch targets, and taps near the system gesture area. Walk from the classroom into the hallway, then return to the personal lab using the lab key. Record the model, OS version, and any clipping or missed taps.

### Reference findings

- Show each area's purpose through its equipment. [Potion Permit](https://pqube.co.uk/games/potion-permit/)
- Make tool contact and ingredient movement visible during interactions. [Potion Craft](https://store.steampowered.com/app/1210320/Potion_Craft_Alchemist_Simulator/)
- Make the motion from input to result easy to follow. [Opus Magnum](https://www.zachtronics.com/opus-magnum/)

After each phase, record the chosen direction, shipped changes, verified checks, and the next task here. The prior school-first direction in `Docs/redesign/06_ART_DIRECTION.md` and existing screenshots below are historical references for this visual pass.

---

> **Earlier status (10 Dec 2026).** For the state today, see **Current state** at the top.
> - The redesign (`Docs/redesign/00–11`) and the eight-phase remaining-work plan are both finished in code. The game plays from the first second to the Grand Science Fair, its ending and free play.
> - **Not done, and it needs people:**
>   - final art and audio;
>   - the student playtest;
>   - phone testing;
>   - a native-speaker proof-read of the Georgian.
> - **APK at the time:** `Builds/Android/ChemistryLab.apk`, 33 MB, 7 Dec 2026. Newer builds are listed under Current state.
> - **Screenshots** in sections 2–10 are in `Docs/screenshots/` and come from the 7 Dec run (1280×720), before the visual redesign. Current captures are in `Docs/visual-redesign/` and `Logs/LabScreens/`.

**Contents**
1. Working on the project
2. The game in one page
3. The player's journey: the opening, six chapters, the ending
4. Places
5. Activities: the benches
6. Your lab
7. People
8. Investigations, research and the fair
9. Economy and progression
10. Guidance, interface and controls
11. Time, weather and the calendar
12. Save
13. Code map
14. Checks
15. Known gaps, risks and open questions
16. History

---

## 1. Working on the project

- **Scene:** `Assets/Scenes/MainLab.unity`. Everything else is built in code at play time, starting from `LabGame.Awake`.
- **Editor:** `D:/unity/editors/6000.6.9f1/Editor/Unity.exe`.
- **Branch:** `redesign`. The `before-phase-8` tag is the last commit that still has the old pre-redesign flow.
- **Never commit these** (local changes only):
  - `Assets/Art/Fonts/FiraGO/TMP/FiraGO-Regular.asset`
  - `Packages/manifest.json`
  - `Packages/packages-lock.json`
  - `ProjectSettings/EditorSettings.asset`
- **Language:** every player-facing text is Georgian. Code, comments and docs are in English.
- **Editing tip:** in this environment, Bash heredocs that contain apostrophes break. Write Python edit scripts with the Write tool instead.
- **The owner's working rules:**
  - Finish a whole phase in one session.
  - Put fun first; learning is a side effect.
  - Run at most one quick check suite per phase.
  - Keep changes small.
- **Builds** (`Editor/BuildChemistryLab.cs`):
  - `RunAndroid`: release APK, IL2CPP ARM64, `Builds/Android/ChemistryLab.apk`.
  - `RunAndroidDev`: the same with the developer restart button (`CHEMLAB_DEV`). **Never publish it.**
  - `Run`: Windows build.
  - The APK is signed with Unity's debug key. That is fine for testing but not for a store.
- **Dev playtest mode** (menu *Chemistry Lab → Dev playtest mode*): every Play starts a new player with 10,000 coins. It is **off by default**, so Editor playtests are honest. The "DEV: თავიდან" button (tap twice) appears in the Editor and in dev builds.

## 2. The game in one page

**Identity:** you're the newest student at a chemistry academy, with your own little lab. You discover reactions, fill your lab with your finds, help your classmates, and earn your place at the school's Grand Science Fair.
- **Tagline:** „შენი ლაბორატორია. შენი აღმოჩენები." (Your lab. Your discoveries.)

**Core loop:** discover → keep it (shelf + coins) → buy a tool → bigger discoveries → show three of them at an exhibition → rank up → next chapter.

**Pillars:**
1. A surprise every minute.
2. Everything you find, you keep and see.
3. One clear goal, many free choices.
4. The phenomenon first, words second.
5. Phone-first and cozy.

**The reaction machine** is the game's one repeatable action: aim a dropper, release, and watch the reaction drive an apparatus (gas lifts a piston, a gate flips, a bell rings). It opens move-in day and comes back as a lab item and in classmates' problems. The chemistry comes from the mixing bench's curated results, and names and formulas follow the payoff.

**Shape of a playthrough:**
- a 15-minute scripted opening (chapter 1);
- five free-form chapters, each ending in an exhibition;
- the Grand Science Fair, a credits montage, then endless free play.

Nothing has a deadline, nothing can be failed, and there is no daily login: a school day is 9 minutes of play.

| | |
|---|---|
| ![The classroom](Docs/screenshots/room-classroom.png) | ![Your lab at stage 1](Docs/screenshots/lab-stage-1.png) |
| The classroom, where the game starts. | Your lab at stage 1: bench, shelf, dream board. |

**Five meters the player sees:**
- coins;
- rank (six titles);
- discoveries (the collection);
- friendship (0–4 hearts per classmate);
- lab stage (1–4).

## 3. The player's journey

### Chapter 1: the opening (`World/Opening.cs`, beats 1–12, about 15 minutes)
There is no menu, no form and no HUD at first. The beat is saved, so a quit resumes at the start of that beat. From beat 3 on, the player always wakes up in their own lab.

**New profiles (machine route, since 19 Dec 2026).** `Opening.Prepare` sets `lab_first_opening` and `machine_opening`. The player starts at beat 2 in their own lab, on the reaction machine's first board.
- **Beat 2, Demo.** Leaving early is fine: the lab workbench („[E] რეაქციის მანქანა") reopens the board, and so does resuming at this beat. The first bell pays **+25 coins** once (`first_machine_built`). „ლაბორატორიაში დადგმა" places the `first_machine` lab item, and one teacher line says it is the first exhibit and points to the mixing bench.
- **Beat 5, Goal.** The machine is pinned as exhibit 1 („ჩემი რეაქციის მანქანა"). There is no foam and no shelf visit.
- **Beats 6 and later.** Unchanged: free mixing for exhibit 2 (picked on the shelf), the unknown-liquid investigation, then the first exhibition.

The table below is the older classroom route. Saves already past beat 2 on the lab-first route skip beats 1, 3 and 4 and use the foam.

| Beat | What happens |
|---|---|
| 1 Classroom | The game boots into the live classroom. The teacher waves and a footprint trail leads to her. After 3 s of standing still, a ghost thumb circles on the joystick. |
| 2 Demo | **Elephant toothpaste** on the full-screen mixing bench. The teacher demonstrates: she pours the peroxide and adds soap and colour. Then she hands over the yeast: the player's pour starts the foam. A guess before pouring is an optional bonus. Two short lines explain it, then the discovery card pays **+25 coins**, and the coin counter appears. (Quitting here restarts the demo.) |
| 3 To the lab | „ასეთ ცნობისმოყვარე მოსწავლეს საკუთარი ლაბორატორია ეკუთვნის." The teacher walks the player through the classroom's back door into **their lab** (a dusty storeroom). The foam jar goes on shelf slot 1. |
| 4 ID card | Character creation happens here, at minute 4: name with a dice button, skin, hair colour, six hair styles and coat colour. A "ქიმია უკვე ვიცი" (I already know chemistry) toggle turns off beginner hints. The card prints, flies to the ≡ journal, and the door sign becomes „X-ის ლაბორატორია". |
| 5 Goal | The goal banner appears: „პირველი გამოფენა" (First exhibition), with 3 pin spots on the dream board. |
| 6 Free mixing | The lab bench has the starter jars. Hints wait for hesitation. |
| 7 Shop | After the 2nd discovery, the order board offers three tools: **burner 40**, **cabbage indicator 40**, **magnifier 30**. The bought tool lands on slot A. |
| 8 Ana | Ana knocks. With the indicator, a colour change becomes exhibit 2 and Ana becomes a friend; otherwise she leaves a sticky note. |
| 9 Investigation | „რომელი სითხეა მჟავა?" (Which liquid is the acid?) Three bottles; test with the indicator, or with soda lent by the teacher. There is no purchase gate. |
| 10 Exhibition | A letterboxed cutscene in the hall: 3 spotlit cases and Luka's cameo. The rank card flips (ახალი მოსწავლე → ლაბორანტი), +50 coins, and a bronze trophy flies to the lab. |
| 11 Next goal | „ელემენტების გალერეა" with three idea cards. The hallway door signs are explained, and orders appear (optional). |
| 12 Done | Free play inside the chapter system. |

| | | |
|---|---|---|
| ![Beat 1](Docs/screenshots/opening-01.png) | ![Beat 2: the foam](Docs/screenshots/opening-03.png) | ![Beat 4: ID card](Docs/screenshots/opening-idcard.png) |
| Beat 1: the live classroom. | Beat 2: the elephant-toothpaste discovery card. | Beat 4: the ID card. |
| ![Beat 7: the order board](Docs/screenshots/opening-catalogue.png) | ![Beat 10: the exhibition](Docs/screenshots/opening-10.png) | ![The rank card](Docs/screenshots/rank-flip.png) |
| Beat 7: the order board's three tools. | Beat 10: the first exhibition. | The rank-up card. |

### Chapters 2–6 (`Opening.DefineChapters`, `Progression/Chapters.cs`)
Each chapter has one goal, an exhibition, and 5–7 **exhibit options**. **Any 3 finished options** unlock the exhibition, and each pinned option pays +15.

Each option has a step line and a world target; the banner, the glow and the trail all point at the same thing. Picking an idea card („მაჩვენე") makes that option the step.

| # | Goal | Options (any 3) | Exhibition pays | Rank after |
|---|---|---|---|---|
| 2 | ელემენტების გალერეა (Elements gallery) | first atoms (3 elements) · mystery boxes (3 samples in storage) · flame colours (3 salts on the storage burner) · six elements (fill the hallway case) · Mariam's mineral (mystery) | 100 | 2 ახალგაზრდა მკვლევარი |
| 3 | მოლეკულების მოდელები (Molecule models) | water · CO₂ · methane · five molecules · a triple bond (N₂ or HCN) · Nika's breath (mystery) | 150 | 3 გამოცდილი ქიმიკოსი |
| 4 | რეაქციების ფესტივალი (Reaction festival) | four reaction types on the mixing bench · balance 3 equations · compare 2 speeds · Nika's battery (mystery) · a balloon on the valve · Luka's challenge (3 questions) | 200 | 4 ახალგაზრდა მეცნიერი |
| 5 | სათბური და კრისტალები (Greenhouse and crystals) | my crystal · saturated solution + syrup · pH rainbow (6 colours) · colour race · steam wheel (boil on the thermostat; the wheel lands in the lab) · the yellow basil (mystery) | 250 | 4 (unchanged) |
| 6 | დიდი სამეცნიერო ბაზრობა (Grand Science Fair) | a big research project · olympiad (10 questions) · top five (pick 5 favourite discoveries) · Levani's expedition (mystery) · whole school (4 classmates at 2+ hearts) | 500 | 5 სკოლის ლეგენდა |
| 7 | თავისუფალი კვლევა (Free exploration) | none; the game continues | — | — |

**Every chapter can be finished:**
- on lent benches, with **zero coins**;
- with **no hearts**, because at least 3 options need none.

The opening check asserts both.

### Exhibitions and the ending (`Opening.Exhibition`, `UI/ExhibitionScene.cs`)
- **Each exhibition:**
  - a letterbox cutscene in the hall; the chapter's 3 cases light up;
  - the rank-up card flips (Display 40);
  - Ana claps, and a trophy flies to the lab's trophy alcove;
  - a cup fills on the hallway trophy wall.
- **Skip button:** from the second exhibition on there is a skip button (88×88).
- **The Grand Fair:** the judges' lines come from the player's own top five, olympiad score and friends (three tiers; you always win). Then the **legend stamp**.
- **Credits:** a montage of every chapter's lit cases, faded one after another.
- **Free play** follows, with the banner showing „თავისუფალი კვლევა".

| | |
|---|---|
| ![The Grand Fair](Docs/screenshots/ending-hall.png) | ![Top five](Docs/screenshots/top-five.png) |
| The Grand Fair in the hall. | Picking the top five for the fair. |

## 4. Places

All positions come from `World/SchoolLayout.cs`. Change rooms there, not in the callers. Only the room the player stands in (plus their lab) is active.

| Place | What is there |
|---|---|
| **Classroom** | The teacher's corner (desk, mug, papers, plant) and a half-finished experiment bubbling alone. Benches: mixing, atoms, elements (periodic table), molecules, solutions, acid-base (colour lab), the quiz desk. Also the protective-gear closet, the cosmetics shelf, the collection cabinet, a noticeboard and the periodic wall chart. The back door leads to your lab, with a brass name plate. |
| **Hallway** | 16 wide, with five doors, each in its own colour with an icon and a one-line purpose: storage (mustard, crate), reading (brown, book), greenhouse (green, leaf), exhibition (gold double door, star), and back to the classroom. Also the noticeboard (daily tasks, events, the fair), the school trophy case, the trophy wall (one cup per exhibition), the chapter 2 element gallery case, benches and plants. |
| **Storage** | Ketevan's counter with a bell: the day's free materials and buying more. Shelves, the three mystery crates (chapter 2), and the burner stand. The stand is the lent **flame bench** after the three salts. |
| **Reading corner** | Chemistry facts and a quiet rest spot. |
| **Greenhouse** | Stepping stones, plants to water and harvest (cabbage, lemon, flowers, citrus), and a rain barrel that fills on rainy days. |
| **Exhibition hall** | A curtained stage and **6 groups × 3 cases**, dark until each chapter's exhibition. The science-fair booth, and Levani on Thursdays and Fridays. It opens at the first exhibition. |
| **Your lab** | See section 6. |

| | | |
|---|---|---|
| ![Classroom](Docs/screenshots/room-classroom.png) | ![Hallway](Docs/screenshots/room-hallway.png) | ![Storage](Docs/screenshots/room-storage.png) |
| Classroom | Hallway | Storage |
| ![Reading corner](Docs/screenshots/room-reading.png) | ![Greenhouse](Docs/screenshots/room-greenhouse.png) | ![Exhibition hall](Docs/screenshots/room-exhibition.png) |
| Reading corner | Greenhouse | Exhibition hall |

**Moving between places:**
- Walk through doors, or use the journal map's „სწრაფად" (fast), which fades.
- The HUD **lab key** walks you home door by door; it never teleports.
  - It lines up 1.8 units in front of each door, then walks straight in. The hallway's doors share one wall, so a slanted walk would clip the doors in between.
  - It waits out the 1-second pause after each arrival, when doors refuse to travel.
  - Going through any door ends the current walk (`PlayerController.StopWalk`), since its target is in the room just left.
- Tap-to-walk uses grid A* (`World/GridPath.cs`).
- The footprint trail follows the same route, across doors.

## 5. Activities: the benches

Every bench opens full screen on the shared `UI/BenchScene.cs` frame:
- ← back, the title and the „ვირტუალური ცდა" (virtual experiment) label;
- tool buttons, 📖 (opens the collection filtered to this bench), ⚙ (settings);
- the stage, a sideways tray of items;
- a **model chip**: a tap explains what the picture simplifies (for example, "real electrons are a cloud").

**Input:** drag from the tray onto the stage, or tap-tap. Failures are funny, never punishing. A first find shows the reaction strip (atoms fly from reactants to products, up to 2×) and then the discovery card.

**Reaction machine** (`UI/ReactionWorkbench.cs`). It shares the bench frame, but plays differently: the tray picks what the dropper holds, and pressing or dragging on the stage aims the dropper; releasing drops it.

| Board | Tray | Cup | The point |
|---|---|---|---|
| 1 · აამოძრავე | vinegar | baking soda | Bubbles move the piston. |
| 2 · სხვა სითხე | water, lemon juice | baking soda | Lemon makes gas too; water only dissolves the soda. |
| 3 · დროზე | vinegar, water | chalk | Chalk's gas starts 3 s after the drop: dose early. |
| ნიკას ნათურა | copper, zinc, iron | lemon + copper | Two different metals make current; it lights the lamp instead of lifting the piston. |

- **Outcomes,** each with a word and a symbol: miss (puddle, „ასცდა"), no gas („ბუშტუკები არა"), late gas („დაგვიანდა"), and the bell. After the bell come „კიდევ ერთხელ" and „შემდეგი დაფა"; on the move-in board it is „ლაბორატორიაში დადგმა", and on a problem board „დასრულება".
- **Help and pace:** one ghost-hand hint after 4 s idle. „მშვიდი ტემპი" halves the cup speed and stretches the fizz to match. Reduced motion keeps every result readable.
- **Rules:** retries cost nothing, and the boards save nothing. The only rewards are the opening bell (once) and Nika's mystery (once).


| Bench | Where | How it plays | Finds |
|---|---|---|---|
| **Mixing** (`UI/MixBenchUI.cs`, rules in `Progression/Mixing.cs`) | Classroom and your lab, always open | Pour two jars into the flask: each jar tips and its stream lands with a splash and a sound, and **the second jar's landing starts the reaction** (`Pour`). Between the pours, a row of six guesses below the flask (gas, colour, heat, precipitate, dissolves, nothing) is an optional bonus (+2 when right). Tapping the first jar again takes it back; after a reaction, the next pour starts a new pair. A first find gets 3.6 s to play before the strip. Each sign has its own effect and sound: foam snake with a screen shake, colour bloom with a rising swirl, precipitate snow with low taps that settles and stays, fizzing pops, a balloon (from chapter 4), a thermometer. The caption under the flask repeats the guess-tile symbol. With the burner, „გაცხელება" adds three heat-only results and runs other reactions 1.6× faster, with the reason in the explanation. Ionic results show the ions chip. | 22 jars (16 bought or grown, 6 made by mixing and reusable); 43 results incl. the 3 heated. The shelf grows: 7 starter jars, then more after 2/4/6/8/10 discoveries. Water is free; one of each other ingredient is used; an empty jar buys one at the storage price. |
| **Atom forge** (`Kits.Atoms`) | Classroom, always open | Drop protons, neutrons and electrons into the nucleus and shells; a live element card follows. A wrong neutron count makes the nucleus tremble and burst; an ion shows on the card. A new element's tile flips and lights up on the periodic table. | Elements 1–12 |
| **Molecule builder** (`Kits.Molecules`) | Classroom (lent in chapter 3) or owned | Atoms show their free "hands". Drag between atoms to bond (repeat for double or triple); when every hand is used, the molecule snaps into shape. „შეერთება!" also builds from the formula. | 18 molecules + 3 owner-only |
| **Colour lab** (`Kits.Potions`) | Classroom (lent in chapter 5) or owned | Six tubes and a pH strip from 1 to 14. One dropper drag = one drop; emptying a tube swirls. All six different makes a **rainbow rack**. From chapter 4 its **colour race** mode (chromatography, `LabKits.Paper`) asks which colour wins first. | 6 potions + 2 owner-only; colour race 5 |
| **Solutions and crystals** (`Kits.Solutions`) | Classroom (lent in chapter 5) or owned | Spoon grains in; they fall and dissolve, with a saturation ring and a grain counter. A 200 px heat dial. „გაცივება" (cool) grows crystals in an 8 s time-lapse labelled „დაჩქარებული" (sped up); „გაფილტვრა" (filter) removes what didn't dissolve. Modes from chapter 4: **thermostat** (`LabKits.Thermo`) and **filter** (`LabKits.Membrane`). | 11 + 2 owner-only |
| **Flame and light** (`LabKits.Analysis`) | Storage burner (lent in chapter 2) or owned | The burner is lit; drag the wire loop into one salt dish and hold it in the flame 1.2 s. Spectroscope mode (`LabKits.Spectro`, from chapter 4, owned or lent in chapter 6): drop the right reference tube onto an unknown spectrum. | 6 flames + 1 owner-only; spectra 5 + 2 owner-only |

| | | |
|---|---|---|
| ![Mixing bench](Docs/screenshots/opening-heat.png) | ![Atom forge](Docs/screenshots/opening-bench-atom.png) | ![Molecule builder](Docs/screenshots/opening-bench-molecule.png) |
| Mixing bench with the burner | Atom forge | Molecule builder |
| ![Colour lab](Docs/screenshots/opening-bench-ph.png) | ![Solutions and crystals](Docs/screenshots/opening-bench-solution.png) | ![Flame and light](Docs/screenshots/opening-bench-analysis.png) |
| Colour lab | Solutions and crystals | Flame and light |

- **Mixing-bench modes from chapter 4:** **balance** (`LabKits.Balance`), **balloon valve** (`LabKits.Valve`) and **speed** (`LabKits.Speed`).
- **Other lab equipment** bought for your lab opens its own kit when used: lemon battery (`particles`), gas pressure, reaction comparison, and the rest of `PersonalLab.Catalog`.
- **Quiz desk** (classroom, from chapter 4, the Reaction Festival; `QuizScreen.DeskOpen`). Before that its prompt says when it opens, and classmates' "solve N" requests wait. Experiments come first: ten questions from `ChemistryChallenges.General` in `QuizScreen` (shuffled choices, a "why" after each, no fail state). Right answers count toward classmates' "solve N" requests.
- **Element station:** opens the periodic table (`UI/PeriodicTableUI.cs`). Elements you built are coloured; every cell shows its group, period and metal type.
- **Notebook lectern** in the lab (`UI/FormulaNotebookUI.cs`): three reference pages (reaction types; valence and ions; solubility and balancing).

## 6. Your lab (`World/PersonalLab.cs`, `World/LabStage.cs`)

- **Four stages**, bought on the order board's "Room" tab:

  | Stage | Name | Cost | Rank needed | What it adds |
  |---|---|---|---|---|
  | 1 | მტვრიანი საწყობი (Dusty storeroom) | start | — | The mixing bench, a 12-jar discovery shelf, the dream board, slot A, the order board, the notes board, dusty boxes, a cobweb and a bare bulb |
  | 2 | მოქმედი ლაბორატორია (Working lab) | 300 | 2 | A second bench, a reading nook and the periodic wall |
  | 3 | მკვლევრის ლაბორატორია (Researcher's lab) | 600 | 3 | A mezzanine shelf (finds 13–36), a display wall with one photo per exhibition, a molecule rack and a plant corner |
  | 4 | ლეგენდის ლაბორატორია (Legend's lab) | 900 | 4 | A brass spectroscope and telescope, the crystal display, the trophy alcove and string lights |

- **Placement by zones with slots:** work, storage, cozy, display and wall, with more slots at each stage. A placement's `row` is the zone and `column` the slot.
  - „მოწყობა" on the order board lights the slots in the room; tap one to choose an item, and „ამოღება" (remove) takes it out. An item standing elsewhere is listed as „გადატანა" (move) and swaps places.
  - Slot buttons are pushed apart and kept on screen, so close slots never overlap.
  - The Workshop window (`UI/LabWorkshopUI.cs`, key L) is the list view of the same thing, plus the photo button.
- **Order board** (`LabStage.Catalogue`), with three tabs:
  - **Tools:** the opening's three tools, the hero benches and the other equipment.
  - **Decor.**
  - **Room:** the next stage, and floor, wall and table styles. A style is bought once and can be switched back and forth for free.
  - Every purchase goes through a bottom-sheet confirm and lands in its slot.
- **Other lab furniture:**
  - **Dream board:** three pins, the current exhibition.
  - **Notes board:** the current chapter's board tasks (mysteries, quizzes, top five, research), with „დაწყება" (start).
  - **Discovery shelf:** opens the collection; tapping it with the magnifier replays a reaction as molecules.
- **Decor** changes the room's calm. Some pieces are animated: lava lamp, Newton's cradle, terrarium, aquarium, radio with three stations, plasma ball.
  - **Six furniture sets** pay a one-off bonus when complete.
  - Earned items (crystal lamp, glow jar, mineral case, fair trophy, steam wheel) cannot be bought.
- **Photo mode** hides the interface and frames the room with a caption for a screenshot. A tap leaves it.
- **Visitors:** a classmate at 2+ hearts sometimes visits the lab and comments on something placed there.
- **Collision:** each table's solid box is 0.4 wider than its sprite on both sides. The character's feet box is only 0.55 wide, but its body is about 1.5, so a box the sprite's width let the body slide over the tabletop.

| | | |
|---|---|---|
| ![Stage 2](Docs/screenshots/lab-stage-2.png) | ![Stage 3](Docs/screenshots/lab-stage-3.png) | ![Stage 4](Docs/screenshots/lab-stage-4.png) |
| Stage 2: working lab | Stage 3: researcher's lab | Stage 4: legend's lab |
| ![Order board](Docs/screenshots/screen-catalogue.png) | ![Placement](Docs/screenshots/lab-zones.png) | |
| The order board's tabs | „მოწყობა": placing by zones | |

## 7. People

**The teacher** („მასწავლებელი"; she has no name yet):
- Tapping her always offers „რა ვქნა ახლა?" (What should I do now?), with „მაჩვენე" (show me).
- „კვლევის ჩაბარება" (hand in research) appears when a project is finished, then „მომიყევი…" (tell me), with seven explanation topics (atoms, molecules, reactions, balancing, acids and bases, the periodic table, safety), then goodbye.
- In the lab and the hall a stand-in of her answers the same way.

**Classmates** (`World/Classmates.cs`): seven people with schedules across the rooms. They walk, chat with each other, work and react to your discoveries with emote bubbles.

| Who | Role | Their mystery |
|---|---|---|
| ნიკა Nika | inventor, building a battery | Nika's breath (ch. 3), Nika's battery (ch. 4) |
| მარიამი Mariam | mineral collector | Mariam's mineral (ch. 2) |
| გიორგი Giorgi | afraid of experiments, careful | — |
| ანა Ana | loves colours and pigments; the opening's visitor | the yellow basil (ch. 5) |
| ლუკა Luka | loves competition; the rival | — (Luka's challenge quiz, ch. 4) |
| ქეთევანი Ketevan | lab technician in the storage room; **sells the hero benches** („ხელსაწყოები") | — |
| პროფესორი ლევანი Prof. Levani | travelling researcher. In the hall on Thursday and Friday once it is open; otherwise waiting at the hallway noticeboard. Sells rare items. | Levani's expedition (ch. 6) |

- **Friendship:**
  - **0–4 hearts**, at 10/30/60/90 points.
  - **Earned by:** requests (bring X, make Y, solve N questions), daily chats, orders and solved mysteries (+1 level).
  - **Mysteries** other than Levani's need **two hearts** with their owner.
- **Story beats:** each classmate has six, one per chapter, with reply choices.
- **Classmate card** („ჩვენი მეგობრობა"): portrait, hearts, the current request and a mystery hint.

| | |
|---|---|
| ![Classmate card](Docs/screenshots/screen-friend.png) | ![Dialogue](Docs/screenshots/p2-dialogue.png) |
| A classmate card (Nika). | The dialogue sheet with choices. |

## 8. Investigations, research and the fair

- **Mysteries** (`Progression/Mysteries.cs`):
  - Played full screen as **Predict → Run → Vary → Conclude**, with 2–3 setups side by side. Nika's breath and the acid test have no Vary step.
  - **Except Nika's battery,** which is played on the reaction machine (`ReactionWorkbench.OpenProblem`, from the same notes-board card). Copper stays dark; zinc or iron lights her lamp. Both screens pay through `LabStage.Reward`, so the coins, flag and thank-you come once.
  - Every wrong conclusion gets its own reply, and a wrong guess still solves the mystery.
  - Solving pays coins (30 / 35 / 40 / 45 / 50) and brings the owner in to thank you; the toast says where to see the result.
  - Four leave a mark in the school (`World/MysteryOutcomes.cs`): Ana's basil (greenhouse), Nika's lamp and Mariam's quartz (hallway), Levani's map (reading corner). Each prop shows the problem before and the result after, with a next activity.
  - The opening's unknown-liquid investigation uses its own evidence bench (`UI/AcidInvestigation.cs`).
  - The opening's acid test runs on the same code (`Mysteries.Acid`).
- **Research projects** (`Progression/ResearchProjects.cs`, the research board, key R): seven longer projects:
  - grow crystals;
  - a colour-changing solution;
  - identify an unknown sample;
  - a glowing indicator;
  - water quality;
  - a simple battery;
  - a safe perfume.

  Each runs gather materials → equipment → predict → run → vary one thing → wait overnight → conclude → hand in to the teacher. A hand-in pays coins, a photo, sometimes a decoration and a badge. A repeat run pays a quarter.
- **The weekly science fair** (exhibition-hall booth, noticeboard): it opens after the first project at rank 1.
  - Enter one finished project a week against rival scores.
  - Results settle when the week ends; first place gives a gold medal, a coat and a cup.
  - This is separate from the chapter 6 Grand Fair.

| | | |
|---|---|---|
| ![A mystery](Docs/screenshots/mystery-nika-breath.png) | ![Notes board](Docs/screenshots/notes-board.png) | ![Olympiad](Docs/screenshots/olympiad.png) |
| Nika's breath: predict, then run. | The lab's notes board. | The olympiad. |

## 9. Economy and progression

**Coins in:**

| Source | Coins |
|---|---|
| The opening's foam | 25 |
| First mix discovery | 10, +2 for a right guess |
| First "nothing happens" pair | 2 |
| Any repeat | 1 |
| First atom | 8 |
| First molecule | 12 |
| First flame or spectrum | 10 |
| First crystal or solution | 12 |
| Other first finds | 6 |
| Exhibit pinned | +15 |
| Mystery | 30–50 |
| Order | 12, 3 a day from rank 1; `Orders.Rich` (off) would pay 30 |
| Exhibitions (ch. 1–6) | 50 / 100 / 150 / 200 / 250 / 500 |
| Research hand-in, fair, furniture sets, requests | varies |

**Coins out:**

| Item | Coins |
|---|---|
| Opening tools | 30–40 |
| Flame bench (lent ch. 2) | 80 |
| Spectroscope (lent ch. 6) | 60 |
| Molecule kit (lent ch. 3) | 90 |
| Colour lab (lent ch. 5) | 120 |
| Solutions bench (lent ch. 5) | 150 |
| Lab stages | 300 / 600 / 900 |
| Other | decor, room styles, more jars, coats and goggles |

**Benches are lent; owning one is a bonus** (`Progression/Benches.cs`):
- A classroom bench is free from the chapter that needs it.
- **Buying one gives:**
  - early access;
  - a copy in your lab;
  - a few finds only the owned bench makes (tagged „საკუთარი");
  - a colour of your choice;
  - your last setup kept until the game closes.
- Near a chapter's end, the ideas card and the teacher mention the next lent bench, so buying early is a choice, never a warning.

**Coin log from the scripted minimal run** (3 exhibits a chapter, no orders):

| Chapter | Earned | Estimate in `03` §7.3 |
|---|---|---|
| 2 | 175 | 580 |
| 3 | 230 | 765 |
| 4 | 285 | 995 |
| 5 | 340 | 1270 |
| 6 | 595 | 1825 |

- The estimate assumes about 70% of optional content and orders.
- Each lab stage is affordable in its chapter only with savings.
- Re-tune after a real playtest.

**Ranks** come only from exhibitions:
0 ახალი მოსწავლე → 1 ლაბორანტი → 2 ახალგაზრდა მკვლევარი → 3 გამოცდილი ქიმიკოსი → 4 ახალგაზრდა მეცნიერი → 5 სკოლის ლეგენდა.

**Hidden on purpose:**
- **Reputation:** points, doubled on exhibition days.
- **Mastery:** per category and project; it feeds the fair score.

**Stamps** (`Progression/Stamps.cs`): twelve on the ID card, computed from the save, with no pop-ups:
- researcher;
- one per exhibition (ch. 1–5);
- legend;
- all five mysteries;
- top five;
- olympiad;
- four friends;
- the full lab.

**Collection:** every find, mineral, sample, photo, fact, badge, furniture set, seasonal souvenir and award. It is in `UI/CollectionScreen.cs` (tabs, 160 px tiles, „ახსნა" explains, „ხელახლა ნახვა" replays). The older album window (`LifeSimUI`) still holds photos, samples, badges and materials.

## 10. Guidance, interface and controls

**One goal, one step, one trail.** The goal layer (`Chapters`, `Missions.Guide`) owns the single target:
- the **goal banner** (`UI/GoalBanner.cs`, top centre: the goal, the step and progress pips; a tap gives „მაჩვენე");
- the world glow on the right object (`World/Focus.cs`);
- the **footprint trail** (`World/Trail.cs`).

**Hints wait for hesitation** (`Opening.IdleSeconds`, `UI/NextGlow.cs`, `UI/GhostHand.cs`):
- **In the opening:** at 5 s the target bobs, at 10 s a ghost hand shows the move, at 15 s the teacher says it.
- **On benches:** a gold ring after 5 s (30 s after the opening), then the hand.
- **Later chapters:** the banner breathes at 30 s. At 40 s its step line offers ideas („იდეები გინდა? შეეხე აქ."), and a tap opens them. The ideas card never opens on its own.
- **Glows** (`World/Focus.cs`): the objective is soft from afar and clearer up close, with a slow breath (still with reduce motion). Other glows stay quiet and fade at once when you leave. A door on the route is the objective too: its threshold glows and the whole door gets an outline.
- **Speech bubbles** (`World/KeepInView.cs`): the teacher's lines stay whole on screen and below the goal banner. The hallway camera has headroom for the banner, so the door signs stay readable.
- „ქიმია უკვე ვიცი" turns the opening hints off.

**HUD** (`UI/GameHUD.cs`):
- the ≡ journal, top left;
- coins and the lab key, top right;
- the banner, top centre;
- one toast line under it (a queue: one at a time for 2.5 s, held during dialogue and cards, coin gains merged);
- the joystick and the action button (it shows the target's icon), at the bottom.

Corner pieces fade when the player walks behind them and keep clear of notches (`SafeInset`).

**Journal (≡)** (`UI/JournalHub.cs`), five tiles:
1. Ideas: at most 3 suggestions.
2. Collection.
3. ID card: rank, stamps, „შეცვლა" (change).
4. Map: rooms as cards; locked ones show the rank they need; „მაჩვენე" or „სწრაფად".
5. Settings:
   - music and ambience, effects, voice blips;
   - reduce motion;
   - camera shake;
   - left-handed (stick on the right, action button on the left);
   - text size +0 / +2 / +4;
   - save info and licences.

On a later launch a **continue card** shows the goal and coins first. A new game needs two confirms.

| | | |
|---|---|---|
| ![Banner and HUD](Docs/screenshots/opening-06.png) | ![Bench hint](Docs/screenshots/hint-bench.png) | ![Continue card](Docs/screenshots/screen-continue.png) |
| The goal banner and HUD | A hint waiting on the bench | The continue card |
| ![Journal](Docs/screenshots/opening-journal.png) | ![Ideas](Docs/screenshots/screen-ideas.png) | ![Map](Docs/screenshots/opening-map.png) |
| The ≡ journal | Ideas | Map |
| ![Collection](Docs/screenshots/screen-collection.png) | ![ID card](Docs/screenshots/screen-idcard.png) | |
| Collection | ID card | |

**Dialogue** (`UI/TeacherDialogueUI.cs`):
- a bottom sheet, at most 180 tall;
- a 128 px portrait with moods (`UI/Portraits.cs`);
- typewriter text with voice blips, at most 2 lines a page;
- 2–3 choices above it, with long lists paged by „კიდევ…" (more);
- key lines are offered once more after Back.

**Interface rules** (`UI/UiTokens.cs`, enforced by the opening check):

| Rule | Value |
|---|---|
| Type | Display 40, Title 32, Body 24, Label 20, **never below 18** |
| Buttons | Primary 96, Secondary 72, Icon 88 |
| Colours | Ink #27392F, Paper #F7EFD7, Sage #69C7A4, Accent #E8A13A, Coral #E08566 (real errors only), Gold #EFC266, Night #1B2A24 |
| Accent | one per screen |
| Windows | 40% dim, ← back and an Ink title (no green banner, no ×) |
| Screen types | only three: world + HUD, full-screen scene, bottom sheet |

**Controls:**
- **Phone:** floating joystick, action button, tap-to-walk.
- **Keyboard:**

  | Key | Does |
  |---|---|
  | WASD or arrows | Move |
  | E, Space or Enter | Use, or advance dialogue |
  | 1–9 | Dialogue choices |
  | Esc | Closes the top window |
  | Tab | Periodic table |
  | N | Notebook |
  | B | Cosmetics shop |
  | L | Lab workshop |
  | R | Research board |
  | C | Collection album |
  | J | Noticeboard |

  Player-facing text never names keys.

## 11. Time, weather and the calendar (`SchoolCalendar` in `Progression/LabProgress.cs`)

- **One school day** = 540 s of play, from 08:00 to 20:00. It runs on play time (`playSeconds`), never on the wall clock, so nothing waits for a login.
- **Light:** morning gold → afternoon → amber dusk → blue night (`World/LabAtmosphere.cs`). Each change of part of day or weather fades over 8 seconds (the screen tint and the window skies), so the room never jumps colour mid-walk.
- **Weather and seasons:** rain or clear, saved per day; four seasons decorate the school.
- **Calendar events:**
  - the weekly fair;
  - the theme of the month (double project mastery);
  - the season;
  - Levani's visiting days;
  - exhibition day, the 15th of each month (double reputation);
  - weekend experiments;
  - rainy days (rain water).
- **Daily things:**
  - three orders;
  - Ketevan's free materials;
  - watering the greenhouse and lab plants;
  - a seasonal souvenir;
  - classmate chats.

  These are optional and have no streak.
- **Small accidents:** harmless spills appear and can be wiped (`SafeMishaps`, `UIFx`).

## 12. Save (`Progression/GameSaveManager.cs`)

- **Format:** JSON in `Application.persistentDataPath/chem-lab.json`.
  - Writes are atomic (`.tmp`, then replace), with a `.bak`.
  - A broken file falls back to the `.bak`, then to a new game.
- **Version 4.** Older saves (v3 and earlier) are copied once to `save_v3_backup.json` and the game starts fresh, with no error shown. Unknown fields in old files are ignored.
- **Main fields:**

  | Area | Fields |
  |---|---|
  | Opening and goals | `openingBeat`, `chapter`, `exhibits` (pins as "chapter:id"), `rank`, `stamps` |
  | Lab | `labStage`, `labExpansionLevel`, `slots`, `tools` |
  | Money and things | `chemCoins`, `ownedLabItems`, `labPlacements`, `labStyles` / `labFloor` / `labWall` / `labTable` |
  | Progress | `collection`, `materials`, `mastery`, `stats`, `projects`, `npcs`, `fairEntries`, `missionFlags` |
  | Character | `playerName`, `skinTone`, `hairColor`, `hairStyle`, `shirtColor`, cosmetics, `knowsChemistry` |
  | Settings | the toggles, `textSize` |
  | Time | `playSeconds`, weather |

- **When it saves:** at every beat boundary and every reward, and on pause and quit.

## 13. Code map (`Assets/Scripts`, namespace `ChemistryGame`)

**Root**

| File | What |
|---|---|
| `LabGame.cs` | Wiring: builds every system, the classroom stations and the teacher. Keys, `Interact` routing, `game.Bench` / `game.Tables`. |
| `PlayerController.cs` | Movement, tap-to-walk on A* routes. |
| `ClassroomCamera.cs` | Follow, room bounds, focus and zoom for dialogue and cutscenes. |
| `ChemistryChallenges.cs` | Question banks: `General` (olympiad and quiz), equation questions, `Atoms()` counting. |
| `AudioManager.cs`, `PerfWalk.cs` | Sounds; the performance walk for checks. |
| `*SO.cs` | Questions, cosmetics, elements (ScriptableObjects in the scene). |

**Progression**

| File | What |
|---|---|
| `Chapters.cs` | `GoalChapter`, `Exhibit`, pins, the current step. |
| `Missions.cs` | Story flags and the one world target. |
| `Mixing.cs` | Reagents, results, unlocks, heat. |
| `Kits.cs` | Atoms, molecules, potions, solutions. |
| `LabKits.cs` | Balance, thermostat, flame, spectroscope, valve, battery, speed, membrane, chromatography, gas. |
| `Benches.cs` | Lending and owning. |
| `Mysteries.cs`, `ResearchProjects.cs` | Investigations; research and the weekly fair. |
| `Orders.cs`, `Stamps.cs` | Orders; stamps. |
| `LabProgress.cs` | Ranks, mastery, materials, the collection catalogue, furniture sets, `SchoolCalendar`. |
| `GameSaveManager.cs` | The save. |

**UI**

| File | What |
|---|---|
| `LabUI.cs`, `UiTokens.cs` | Window and widget builders; tokens. |
| `BenchScene.cs`, `BenchDrag.cs` | The bench frame; drag. |
| `MixBenchUI.cs` | The mixing bench. |
| `ReactionWorkbench.cs` | The reaction machine: its boards, move-in mode (`OpenFirst`) and problem mode (`OpenProblem`). |
| `AcidInvestigation.cs`, `BenchArt.cs` | The opening's evidence bench; shared bench backdrop and fixtures. |
| `KitBenchUI.cs` + `KitBenchHero.cs` + `KitBenchLab.cs` | Kit benches (frame, hero stages, lab-kit stages). |
| `ChemFx.cs` | Formula parser, ball-and-stick models, the reaction strip. |
| `CompletionCard.cs`, `GoalBanner.cs`, `NextGlow.cs`, `GhostHand.cs` | Cards; the banner; hint ring and hand. |
| `GameHUD.cs`, `TouchControls.cs` | HUD; joystick and action button. |
| `JournalHub.cs`, `CollectionScreen.cs`, `CharacterCreationUI.cs`, `QuizScreen.cs` | Journal, collection, ID card, quizzes. |
| `ExhibitionScene.cs`, `ScreenFade.cs` | Exhibitions; fades and letterbox. |
| `TeacherDialogueUI.cs`, `Portraits.cs` | Dialogue; portraits. |
| `PlacementMode.cs`, `LabWorkshopUI.cs` | Placing things in the lab. |
| `LifeSimUI.cs` | Research board, the album, the noticeboard and fair windows. |
| `PeriodicTableUI.cs`, `FormulaNotebookUI.cs`, `CosmeticShopUI.cs` | Periodic table, notebook, cosmetics. |
| `Juice.cs`, `UIFx.cs`, `UIArt.cs`, `LabIcons.cs` | Effects and drawing helpers. |

**World**

| File | What |
|---|---|
| `Opening.cs` | Beats, chapter data, exhibitions, judges, stand-ins. |
| `LabStage.cs` | Lab fixtures, stages, catalogue, investigations, exhibition cases. |
| `PersonalLab.cs` (+ `PersonalDecor.cs`) | Room, zones, buying, photo mode. |
| `SchoolAreas.cs`, `SchoolLayout.cs` | Rooms and doors; positions. |
| `Classmates.cs` | Data, dialogue, `SchoolNPC`. |
| `TeacherNPC.cs`, `ActTwo.cs` | The teacher; chapter 2 props. |
| `MysteryOutcomes.cs` | Before and after props for solved classmate mysteries. |
| `LabFixtures.cs` | 24 PPU fixtures: flask, tube rack, worktops. |
| `Trail.cs`, `GridPath.cs`, `Focus.cs`, `InteractableStation.cs` | Trail, A*, glows and focus, classroom stations. |
| `LabAtmosphere.cs` | Light, weather, clock, ambient audio. |
| Art: `AcademyArt`, `AlchemyArt`, `CozyLabArt`, `DecorArt`, `RoomArt`, `PixelArt`, `Glassware`, `LaboratoryArt` | All procedural pixel art. |

**Editor**

| File | What |
|---|---|
| `LabOpeningChecks.cs`, `LabDeviceChecks.cs` | The two suites (section 14). |
| `WorkbenchMenu.cs` | Chemistry Lab → Reaction workbench prototype (Play mode). |
| `BuildChemistryLab.cs` | Builds. |
| `AssetQC.cs` | Checks new art in `Assets/Art/Redesign`. |
| `RainPerfProbe.cs`, `LabPlayModePerformance.cs` | Performance probes. |
| `LabProjectSetup.cs`, `PixelLabSetup.cs`, `LabTypographySetup.cs` | One-time scene and font setup. |
| `DevPlaytestMenu.cs` | The dev mode toggle. |

**Design docs:**
- `Docs/redesign/00–11`: critique, vision, tutorial, progression, benches, UI, art, rooms, assets, slice plan, roadmap, playtest and release.
- `Docs/performance-notes.md`.

## 14. Checks

1. **`LabOpeningChecks.Run`** (about 4½ minutes) plays the whole game on a throwaway save in `Logs/opening-qa-profile`, with dev coins off. It covers:
   - every beat (each must advance within 150 s);
   - one overlay at a time;
   - every toast shown;
   - a strict interface scan (text ≥ 18, button heights, one accent, dim ≤ 0.4, sheet ≤ 180);
   - a real drag and a drawn bond on every bench;
   - the shop and confirm;
   - lab stages 2–4 and zones;
   - an A* route to every door and interactable in every room;
   - all chapters and mysteries, the olympiad, the fair, the ending and free play;
   - the reaction machine: move-in day (first screen, leave and reopen, one bell, the 25 coins, the machine placed and pinned, replay pays nothing); the three boards (hint, miss, touch hit, relaxed pace, water vs lemon, late vs early on chalk); and Nika's lamp (copper dark, zinc lights it, 40 coins once);
   - lent benches with 0 coins, and 3 heart-free options per chapter;
   - a coin log per chapter;
   - at the end, **`Core`**: question-bank integrity, equation balance, research end to end, the weekly fair, buy-once styles and coats, photo mode, JSON reload, `.bak` recovery and the v3 backup.

   It copies the save every 6 s to `Logs/resume/`.
2. **`LabDeviceChecks.Run`**:
   - resumes from every one of those saves (force-kill recovery);
   - checks layouts at 16:9, 20:9, 4:3 and a notched 19.5:9;
   - measures garbage per frame in every room (budget ≤ 1 KB standing still; it was 0.4–0.9 KB);
   - checks there is no networking code.

**Test saves:** `GameSaveManager.TestDirectory` (Editor only) points a run at a throwaway save folder. It lives in `SessionState`, so a recompile during Play mode can't switch a test to the real save, and it clears when the Editor restarts. Set it back to `null` to play your own save again in the same Editor session.

**How to run:**
- **In the open Editor, not in Play mode:** call `LabOpeningChecks.Run()` directly. (`delayCall` can fire minutes late while the Editor is unfocused.)
- **With the Editor closed:**
  ```bash
  "/d/unity/editors/6000.6.9f1/Editor/Unity.exe" -batchmode -projectPath "D:/UnityGame/chemistry game" -executeMethod LabOpeningChecks.Run -logFile <log>
  ```
- **Pass:** `LAB_OPENING_CHECKS_PASSED` in the log and `PASS` in `Logs/opening-checks-result.txt`, with a beat-by-beat log. `LabDeviceChecks` writes `Logs/device-checks-result.txt`.
- **Screens:** `Logs/LabScreens/` (opening beats, benches, rooms, lab stages, device shapes). Batch mode's screen is 4:3, so the reaction strip looks oversized in the 16:9 shots.
- **Last results:** `LabOpeningChecks` passed on 19 Dec 2026 in the live Editor (289 s), including the machine route, every board, Nika's lamp, the pour on every mix and the four mystery outcomes. `LabDeviceChecks` last passed on 11 Dec 2026, before the warm UI, mixing and outcome changes.
- The mixing driver pours one jar per tick and waits for each pour (`DemoEffectPlaying`) before the next.

## 15. Known gaps, risks and open questions

**Needs people:**
- **Art:** the 24 PPU whole-map pass is done (Visual redesign, Phase 4); review it on a phone. `AssetQC` still expects a palette file at `Assets/Art/Redesign/palette.png` for imported art in that folder.
- **Audio:** the Priority 1 sounds and music loops. Today there are synthesized beds and 8 WAVs of unknown licence.
- **Reaction machine playtest** (owner's choice: after all phases): first-time players on a phone. Do they find the gesture, replay voluntarily, and use the rule in a rearranged setup? Do they come back to Nika's lamp? This decides when to adapt the next classmate problem.
- **Investigation playtests:** compare the old and new mystery with first-time players, and watch whether players can point to what their work changed (Investigations Phases 3–4).
- **Student test** (`Docs/redesign/11`): two groups of 5–8 students, consent, an observer, and the pre/post quiz. No results exist; don't write `playtest-01-results.md` before the test.
- **Phone matrix:**
  - boot < 10 s and ≥ 30 FPS on a low-end Android;
  - 60 FPS on a 2022 mid-range phone;
  - a real notch phone and a 4:3 tablet;
  - force-kill on a device;
  - 30-minute battery drain;
  - airplane mode.
  - One earlier APK ran smoothly on one phone (30 Nov 2026).
- **Native-speaker proof-read:** all new Georgian lines, and the genitive rule for typed names („X-ის ლაბორატორია").
- **Release checklist** (`11` §10): Families policy, "No data collected", licences, a release keystore, and no dev button or coins.

**Known issues:**
- `SchoolNPC` still allocates about 250 B a frame from schedule strings.
- The mixing bench has the highest frame time; profile it on a phone first.
- **Depth works two ways.**
  - The lab and the side rooms sort by height: `-50 - y × 10`.
  - The classroom draws all furniture at order 6, and the player at 8, or at 5 while its feet are in a "behind" zone (`DepthOccluders`). Standing just in front of a piece always wins. The aisle between desk rows is split at 2.5 units, so a tall prop on the desk in front can still overlap the player's legs near that line.
- The scene file still stores the old, larger classroom tiles. The compact room exists only at play time, so editing the scene by hand shows the old room.
- **Asset licences unknown:** the classroom tilesets in `Art/tilesets` and the 8 WAVs in `Assets/Audio`. Replace them before release.
- **Never verified by hand:** handing in research to the teacher, the quiz desk, buying through Ketevan, a bench's colour change, the foam snake, crystal growth and spectrum matching by touch.
- **Not built:** the side-by-side "vary" flasks on the mixing bench, a "balance it" step after a discovery (balance stays its own mode), and a world prop for Nika's breath.
- **Mixing pace:** each pour now takes about 0.6 s; check on a phone that repeated free mixing still feels quick.
- `ReactionCategory` is stored as ints in assets: append new values only.

**Open questions:**
- The teacher's name (proposal: „ქალბატონი ნათია", Ms Natia).
- Whether to switch `Orders.Rich` on after playtests.

## 16. History

| When | What |
|---|---|
| Before Dec 2026 | Life-sim version: lessons, missions, the coach, XP and streaks. One friend's playtest: "So what now?". The critique is `Docs/redesign/00`. |
| 3 Dec | Redesign Phase 2: opening, goal layer, save v4, play-time day, dev coins off. |
| 4 Dec | Redesign Phases 3, 5, 6, 7 and the no-phone part of 8: bench frame, every bench full screen, rooms, lab stages, A*, chapters 2–6, mysteries, olympiad, ending, device suite. |
| 5–7 Dec | Remaining-work plan, Phases 1–7: interface foundation; screens (collection, ID card, catalogue tabs, placement, continue card, classmate card); six benches with drag; investigations with Vary, the exhibition scene, stamps; hesitation hints; lending and owning benches, hearts before mysteries, six story beats per classmate; the shorter hallway, brass sign, Levani's spot, NPC garbage. |
| 7 Dec | Phase 8: the old flow deleted (about 7,700 lines). Its useful checks moved into `LabOpeningChecks.Core`. The teacher now takes research hand-ins, and quizzes count for "solve N" requests. Tag `before-phase-8`. |
| 7 Dec | Release APK built from Phase 8. |
| 10 Dec | Bug fixes from play: wider table collision boxes; the lab key no longer walks into walls; the player no longer draws behind the classroom desk in front of them; day-part colours fade. Screenshots added to this document. |
| 10 Dec | Gameplay improvement plan, Phases 1–4: the teacher hands over the yeast and the pour starts the foam; guesses are an optional bonus; bubbles stay on screen; objective glows and door outlines; ideas by choice; the quiz desk from chapter 4; placement buttons never overlap. Test saves made safe across recompiles. |
| 11 Dec | Visual redesign Phases 1–5 at 24 PPU: opening lab, personal lab, benches, every room; both suites passed; Phase 5 APK. |
| 12 Dec | Hairstyles drawn into the player sheets. |
| 11–19 Dec | Investigations Phases 0–2 and 5: the evidence-based acid investigation and the warm school lab UI across every screen; warm-school-lab APK. |
| 19 Dec | Investigations Phase 3 (code part): the readable pour on every mix, a distinct sound per sign, a symbol on the result caption, and heat speeding up reactions that also happen cold. |
| 19 Dec | Investigations Phase 4: solved classmate problems change the school (Ana's basil, Nika's lamp, Mariam's quartz, Levani's map), each pointing to a next activity. Commit `4164886`. |
| 19 Dec | Reaction workbench Phases 0–1: baseline and board sketch; the playable prototype board (Settings or the Editor menu), with misses, free loops, a hint, relaxed pace and a suite check. |
| 19 Dec | Reaction workbench Phase 2: three boards (vinegar; water or lemon; chalk's slow start), outcomes from Mixing's curated results, distinct no-gas and too-late feedback. |
| 19 Dec | Reaction workbench Phase 4: new profiles start on the machine; the bell pays the opening reward once, the machine stands in the lab and is the first exhibit. Phase 3 playtest deferred by the owner. |
| 19 Dec | Reaction workbench Phase 5, first problem: Nika's battery is played on the workbench (copper stays dark, zinc or iron lights her lamp), sharing the mystery reward once. |
| 20 Dec | Next gameplay pass Phase 0: the bell saves the machine with its reward; Continue repairs affected saves once; a falling drop keeps its liquid; the opening trace. Storage mystery boxes moved off Ketevan's counter. |
| 20 Dec | Next gameplay pass Phase 1: no wrong-size first frame, dropper label clear of the piston's, a flat cup back in 1.7 s; after the bell the camera shows the machine in the lab, then one teacher line and one objective (quiet pin, no Dream Board glow). |
| 20 Dec | Next gameplay pass Phase 2: on the machine route Nika brings her dark lamp after the lab reveal; the machine tests it, a second lamp reuses the rule, her thanks points to the lit hallway lamp; chapter 4 drops her option on that route. |
| 21 Dec | Next gameplay pass Phase 3: machine-route chapter 1 needs the machine plus one chosen result; one invitation after Nika's thanks; the acid test is optional; the hall credits what the player made work. |

The commits on `redesign` hold the details of each step: `git log --oneline`.
