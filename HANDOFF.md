# Qimia Lab / ქიმიის ლაბორატორია — connected laboratory

**Active design stage.** The player builds a laboratory that keeps working and grows more capable through their inventions. Start with two benches. A useful result from one should make the player want to try something at the other, then return to improve the first.

**Status** — Connected-lab phases 0–8 are built. The owner has played the build and identified the opening, pacing, economy and lab layout as areas to improve. The phone and newcomer tests documented below remain open. The playable Unity project at `324e034` is the previous demo. Its full handoff is available through `git show 324e034:HANDOFF.md`.

**Current roadmap** — The tutorial, compact map, school and courtyard, and pacing work in Reworks 0–5 are built (22 December 2026). Chapter 2 covers reasons to return, meaningful upgrades, NPC follow-ups and connected benches. Phase 2.1 uses the existing Rework 5 phone playtest as its baseline.

## Chapter 2 — Give each session a project to come back to

**Starting point.** The owner likes the compact layout, salt line and visible packer. Keep the existing filter → dish → packer flow and bench art. Reworks 0–5 are built. The borrowed lamp already gives the first batch a second use, the courtyard already grows flowers overnight, and Nika and Ana already have school projects. Use those pieces to create a clearer reason to resume. The ideas below are planned work. The observed first-session phone test is still open.

### What Stardew Valley does across sessions

There are several reasons to resume the same save. A player can have a result ready at home, plans for another place, and a larger project underway at the same time. Closing the game at the end of a day can leave the player with a specific thought about tomorrow. These are observations about the game's design. The sources describe mechanics rather than measuring which ones cause players to return.

| Pattern | What Stardew does | Qimia Lab application |
|---|---|---|
| A near-term result you set up | Crop growth is counted in nights, and the mill gives its processed output the next morning. The player can see what they prepared and anticipate the result. [Crops](https://stardewvalleywiki.com/Crops) · [Mill](https://stardewvalleywiki.com/Mill) | Show what is still running and what the result can be used for. When the player sleeps, reveal the already-supported overnight production. If they quit mid-day, remember the setup and let them resume. |
| Upgrades with different jobs | A sprinkler takes care of watering. A hopper supplies a neighboring machine. A Bee House makes honey, with nearby flowers changing the product. The mill handles a batch for tomorrow. Each leaves different work for the player. [Sprinkler](https://stardewvalleywiki.com/Sprinkler) · [Hopper](https://stardewvalleywiki.com/Hopper) · [Bee House](https://stardewvalleywiki.com/Bee_House) · [Mill](https://stardewvalleywiki.com/Mill) | Keep continuous salt handling as one type of automation. Let the next bench automate a different step, such as lifting a comparison strip at the right point. Keep the part where the player makes a choice and uses the result. |
| Outputs used in several places | Wool becomes cloth through the Loom. Cloth has uses in clothing and crafting, including the Mill. A product matters because of what else it lets the player do. [Loom](https://stardewvalleywiki.com/Loom) · [Cloth](https://stardewvalleywiki.com/Cloth) | Give outputs a sale, experiment, display or project use where it fits. Preserve the existing brine → lamp and salt plus flowers → Ana's art connections. The next connection can be an observation or a useful piece of equipment. |
| Long goals and reasons to leave home | The calendar shows birthdays and festivals. Restoring the greenhouse through the Pantry bundles changes what the player can grow. Some requests unlock equipment. Clint's Cave Patrol unlocks the Geode Crusher recipe. [Calendar](https://stardewvalleywiki.com/Calendar) · [Bundles](https://stardewvalleywiki.com/Bundles) · [Geode Crusher](https://stardewvalleywiki.com/Geode_Crusher) | A classmate's request can lead to something useful in the lab and a visible change at school. Let the player see an ongoing project in the room before it becomes a request. Reveal its next step only after the first one has a visible payoff. |

### Let the player feel why they want the upgrade

The owner specifically wants the sprinkler progression pattern. A player does a useful task by hand, sees equipment that will save them effort, visits another part of the world for something that makes sense for the build, then sees the improvement in use. Use one working example before adding more machine recipes. Keep manual runs short enough that the player learns what the machine does while making their first useful output.

**First prototype suggestion — earn a valve for the existing feed tank.**

1. The player filters and refills by hand during their first useful work. After a batch, show the existing tank plan next to the funnel with the empty valve slot visible. Explain what the upgrade does in one line. One fill feeds three portions when there is room below. The existing tube carries the filtered liquid onward if installed.
2. Introduce a school route to the tank through Mariam at the courtyard or greenhouse. Use the existing water setup as the setting for a short hands-on puzzle. Let the player see a float valve stop water at a marked level, then apply it to one small demonstration. Preview a valve-kit icon with a readable label after her offer. Let the player do it without bringing a delivery, and give them a valve kit to install.
3. Install the kit in the home tank and keep the current 50-coin tank purchase as another route in the prototype. Both routes unlock the same tank once. Test whether the reward should cover the whole upgrade or leave a small cost after the free school trial. Protect earlier owners and keep the free tube or fan choice available.
4. Let one full feed cycle become visibly useful. The player fills the tank, chooses an activity at school or the courtyard, and comes back to see which portion went through. The line runs on saved game time and still respects capacity. Use the existing sleep and resume behaviour. Show an actual saved setup or a finished result when they return.

**Follow the same pattern where it fits.** The packer solves a different problem the player can feel once they already have salt to handle. The proposed ink lift would solve getting back in time to remove a comparison strip. Choose an acquisition activity that demonstrates what each upgrade does. Keep the salt line and equipment layout the owner likes. Ship the tank example first if it works in the first-session test.

**Verify with a newcomer.** Before showing the plan, ask what they would like to improve. After they see it, can they explain why the courtyard visit is useful? After installing it, do they choose to spend their freed time on something interesting? Check duplicate purchase and reward, capacity, and quit/resume before and after installation with existing saves.

### A second bench with its own rhythm

**Recommended prototype — an ink comparison bench.** Reuse the demo's paper chromatography interaction. Ana brings two inks that look the same and asks which matches a reference for a school display. The player selects which inks to compare, runs a strip, watches bands separate and makes the comparison. Use selected water-soluble inks under the same test conditions. Treat a pattern match as evidence within the supplied set. [Royal Society of Chemistry teaching resource](https://edu.rsc.org/outreach/chromatography-how-black-is-a-black-pen/1612.article)

| | Existing salt line | Proposed ink bench |
|---|---|---|
| Main decision | Configure the flow and decide how much to produce and keep. | Choose the samples and decide what the pattern means. |
| First payoff | A clear liquid collects and dries into crystals. The packer turns dry salt into jars. | Two similar-looking inks leave visibly different patterns. Save a finished strip as a reference for another comparison or the school display. |
| Upgrade | The tube transfers liquid, the tank refills the line and the packer handles dry output. | An optional lift removes the strip when the liquid reaches the target mark. Show the mark, lift and finished strip. Keep comparison, interpretation and use of the result in the player's hands. |

**Cross-system use.** Start with Ana using the comparison at the school display and showing what she has made on a later visit. Keep the existing salt-and-flower artwork as another contribution to the same display. Later, test whether Nika's lamp project can supply a viewing light for the completed strips. The display and a reused tool connect the projects. Pitch an equipment connection if it can be seen and its role makes sense. No packer, funnel or overnight timer is needed for every bench. If ink comparison feels like passive waiting, test the old mixing interaction as a different bench based on measured manual actions and a repeatable dispenser upgrade.

### Requests and rewards that are easy to read

- After a classmate explains a visible problem, show one compact card with the **task icon and name**, a short action and place, and the **reward icon and name** with the amount where relevant. Use the actual blueprint, item or coin icon. Preview what the reward does in one short line. Keep the Georgian text readable and the icons understandable without relying on color.
- Example after Ana's dialogue. The task shows a strip icon, “Compare two inks at the school bench,” and what counts as done. The reward shows a blueprint icon and “Ink bench for your lab.” Give the player a free school try first. Revisit the same card through the classmate or notebook, with progress and the next action. On completion, show the resulting display and confirm the reward once.
- Offer one follow-up once the first request is finished and the player has used the relevant tool. Example after Ana mounts the first strip: bring back a comparison with a different reference using the home bench. The reward could be the strip-lift blueprint. Keep “Later” available. Tuck away the preview when declined and leave it available to revisit. Use existing school routines to reveal the offer.

### Chapter 2 implementation phases

| Phase | Work | Verify |
|---|---|---|
| 2.1 · Observe the current build | Use the Rework 5 phone route. At the first natural stop, ask what the player is looking forward to. Let them close the game and check what they can remember and find when they resume. Record the salt, borrowed lamp and school choices they actually notice. | Baseline distinguishes “I have a project I chose” from “there may be more content.” Treat scripted progress as regression coverage. |
| 2.2 · Make a project survive the session | Use the already-built lamp trial and school project. Offer one optional pinned plan containing a next action and place. Show it near the bench or notebook and restore it after relaunch. Keep the morning result visible when work actually finished. Preserve the saved game clock and mid-day saves. | Quit after a pour, on the way to school, and after sleeping. The resume cue reflects actual state and stale or completed plans clear. One newcomer can stop and later resume a project without asking for directions. |
| 2.3 · Show rewards and add the first follow-up | Prototype the tank valve route and add the offer and completion cards to one existing classmate interaction first. In the request state, persist offered, accepted, complete and claimed separately where needed. Test “Later,” reopen, completion, reward claim and relaunch. Add the ink request once its bench trial is ready. | A player can say what to do, where to do it and what they will get after reading the card once. The task and reward icons stay distinct, and a reward cannot be collected twice. |
| 2.4 · Prototype the ink bench | Reuse the demo interaction, build a quick manual test at school, then connect it to one authored request and one saved strip. Add the lifting upgrade and home bench after the manual comparison proves readable. Keep the animation in sync with the saved result. | A first-time player knows when to collect a strip and wants to try another comparison. Compare the two benches in the same session. The ink upgrade removes a different step than the salt automation. |
| 2.5 · Connect and tune | Make one project use two existing systems and the new bench only where the link is useful. Try the display route first. Use the yard and other school activities during production. Review costs, time between decisions, tutorial prompts and physical layout at phone size. | Watch a stop-and-resume test on a fresh profile. Ask what changed, what the player wants to try next and whether they chose to return. Verify the original salt, packer, save and school routes on a returning-player profile. |

Keep rewards and readiness tied to work the player did in the world. Keep the sample, lamp trial or its result playable in the same session. The reason to return is the next idea the player can picture. Use actual voluntary return and observed play as evidence when available.

## Previous rework — Compact lab, first project and school

The owner likes how the current tables look. Keep that art and change how the room is laid out and how its machines work together. The lab feels oversized, the automatic packer appears to pull salt from across the room, and the first session needs stronger guidance. Model activities from the old game should have a use in the new lab. The school also needs a distinct identity and things the player wants to do outside the lab. This section records design direction. The phase records below describe the playable build.

### Latest playthrough priorities

The owner identifies progression, art direction and design, and beginner onboarding as the main problems in the current build. Reworks 1–3 added the compact layout, teacher guidance and school activities. Use those features to revise the first session and validate it with a newcomer.

| Priority | What to revise | What to observe |
|---|---|---|
| Progression | Give the first result an immediate use and show the next thing it makes possible. Test using the player's brine in a borrowed lamp kit while a batch runs. Review time to first crystals, first sale and first useful purchase. The original scripted baseline spent about 68 of 77 seconds waiting for the first jar. Remeasure on the current build and focus on any stretch where there is little to do. | The player can name one thing they earned, one thing they want next and how to get there. The first useful upgrade takes a manageable number of repeated batches. |
| Art direction and design | Review the current lab, one workbench and teacher dialogue side by side at phone size. Preserve the table designs the owner likes. Test how the camera, room composition, props, portraits, highlights and blueprint work together. Give each screen one clear focal point and check that interactive parts are easy to tell apart. | A new player can spot where to act before reading the hint. Room and close-up feel like the same place. Compare screenshots with the owner before applying changes across the school. |
| Beginner onboarding | Walk the existing teacher tutorial with a fresh player who has never seen the game. At the first pause, check whether they know what to touch, where to put it and what result they are trying to get. Put the instruction next to the relevant part and keep it until the action succeeds. Give a direct recovery cue after a missed action or spill. Check the handoff from the beaker to the crystal bench separately. | The player completes the first project without observer coaching or chemistry vocabulary. They understand why the next bench matters and know where to go after the tutorial. |

Record one continuous first-session playtest from the greeting through the first voluntary project or school visit. Bring the progression, visual and tutorial findings into Rework 5. Automated completion verifies that the route works. A phone playtest shows whether a newcomer can follow it and wants to continue.

### 1. Teach the first build and show what it can become

- Start in the personal lab with the teacher beside the first bench. In a short exchange, show a blueprint of the connected filter and crystal bench, then explain the immediate goal in Georgian. The player should see both what they can make now and what the two benches could become.
- Let the teacher demonstrate one placement. The player places the remaining parts and pours. Keep the current instruction and the highlighted target visible until that action succeeds. Once the beaker fills, guide the player to the second bench and let them make their first crystals. Keep the blueprint available and fade guidance after the player has completed the action.
- Let the completed build settle before offering the first improvement. Show the effect in the blueprint and the room. Observe a fresh player on a phone. They should find the first bench, make and transfer a sample, and describe one thing they want to build next without coaching from the observer.

### 2. Rearrange the map around real connections

- **A smaller working room.** Reduce empty floor in both the starting and expanded lab. Try benches along walls or in corners with a clear central aisle. Put the filter and crystal benches next to each other, place the shelf and planning board within a few steps, and leave space in front for touch interaction. Give expansions a specific job and size them for that job. Keep the current bench artwork.
- **The packer belongs beside the crystal bench.** The current Works occupies an extension while the model collects salt from the dishes. Move the packing equipment to the dish outlet or directly beside it. Show the path from dry crystals to jar to box in the room and during operation. A short tray, chute or clearly reaching arm is a design candidate. Show where work pauses when a box is full or an output is blocked. If one device also services the filter, show how it reaches that equipment or handle filter servicing at the filter.
- **Layout check.** Watch one sample carried by hand, one automated batch and one packed jar. The player should be able to point to the source, destination and connection for each without opening a menu. Walk every route on touch controls and confirm the shorter paths leave enough space around the benches and doors.

- **The school route.** Put the personal lab exit directly off the central hall. From the hall, make the science room, reading room and courtyard exit easy to identify by what happens there. Keep related areas one door apart where possible, especially the greenhouse and courtyard. Use signs, open doorways and recognizable room props. A first-time player should be able to walk to a named place and back without a waypoint.
- **Review the route before dressing it.** Walk lab → hall → courtyard → lab and carry a sample from filter to crystals → packer. Mark any unnecessary backtracking, dead floor space or unclear equipment link. Keep the current bench art and test reach on a phone.

### 3. Give the school and grounds something worth doing

Bring the classic benches back into the active game in stages. Introduce the Atom Forge and Molecule Builder at school and reuse their interactions at relevant workbenches in the personal lab. Keep the original interactions that were satisfying, such as snapping particles into the atom model and dragging a bond between atoms. Give each activity a reason to appear in a current project. The model interaction should help the player understand or make a choice at an apparatus they already use. Keep it available for free play and optional during the first project.

| Returning bench | Role in the connected lab |
|---|---|
| Colour lab and investigation | A school testing station. Pick a test for an unfamiliar sample and use the result to decide how to handle it. This is the first returning bench to prototype. |
| Atom Forge | Prototype an optional model linked to the existing lamp bench. Compare an atom and an ion for an electrode material the player has used. Let the player return to the same circuit immediately and try a different metal pair. Review the model so it teaches charge without implying that charge alone determines which pair gives a useful voltage. |
| Molecule Builder | Prototype a model linked to the filter or crystal bench. Build water, then use a separate view of dissolved salt ions to see why a clear solution can still contain salt. Let the player try the same idea in a changed sample. Keep diagrams of molecules and diagrams of ionic solids distinct. |
| Mixing and reaction activities | Reuse tactile pouring and visible reaction feedback in a later project with a useful output. |
| Solutions and crystals | Use the current connected benches for this role. Bring over useful demonstrations when they give those benches a new capability. |
| Flame and light | Give the existing battery bench the first light project. Review the rest of the demo activities for a distinct later use. |

Reuse the existing bench controls and art where they fit. Review the old rules and explanations for accuracy. Atom and molecule activities represent models. Physical samples and production stay in the working lab. The [demo bench designs](Docs/redesign/04_CHEMISTRY_MINIGAME_REDESIGN.md) are a reference for the original interactions.

#### In the school

**Owner direction.** Give players a visible problem they can help with and classmates they enjoy spending time with. Use a busy central hall with changing student projects as the school's shared space. Give the smaller rooms distinct purposes, familiar regulars and activities of their own. Introduce the Atom Forge and Molecule Builder at school, then bring those tools into the player's lab when they fit a project there.

**What to learn from Stardew Valley.** Away from the farm, players can make friends, fish, forage, explore caves, donate museum finds and attend festivals. Different places support different activities, while characters and events give players reasons to revisit. For Qimia Lab, give the hall something to notice today and give at least one room a hands-on activity worth doing without a quest, order or shopping list. The machinery can keep working while the player is out. [Official game overview](https://www.stardewvalley.net/) · [Pelican Town](https://stardewvalleywiki.com/Pelican_Town) · [Festivals](https://stardewvalleywiki.com/Festivals)

**First prototype suggestion.** A student is working on an unfinished demonstration in the hall. The player can stop to talk, see what is going wrong and try one fix right there using shared materials. The room still offers a short, repeatable activity if the player has no project to deliver. Try an open sample-testing table where they can compare two samples with a classmate, then follow up on a later visit to see what the classmate has made with the result. The first demonstration, the room it takes place in and its repeatable activity are open for discussion.

**Playtest.** Observe an unprompted visit while the bench line runs. Look for whether the player notices a change in the hall, chooses to spend time with someone or tries something in a side room, and has a reason to return after the immediate problem is solved.

#### Outside the school building

**Prototype one destination.** Put a school garden in the courtyard, with a working area next to the greenhouse. A classmate is trying to get water to different planters. Let the player place or turn a few short channels and open a gate to watch which bed fills. Swap one layout condition to make repeat visits interesting. The materials are already there, and the activity can be played while the lab is running. Come back later to see what grew and what the classmate has changed. This is a candidate for the first outdoor activity.

**Why it belongs.** The garden has a person worth visiting, an immediate hands-on action and a payoff the next day. It also lets the player apply what they know about flow from building the lab tube. Add occasional student demonstrations in the hall when the everyday school and yard are working. Keep exhibitions optional.

### 4. Tune pacing, prices and feedback

- Prototype a borrowed lamp kit when the first bench upgrade works. Let the player use brine from their own setup to try lighting a lamp. Keep the permanent lamp bench as an equipment goal. The trial should be available during production so the machine frees the player to do something interesting.
- Track hands-on time, idle time, jars sold, first upgrade purchase and first lamp attempt. The current permanent lamp bench costs 60 coins, equivalent to six ordinary jar sales before discounts. Test a useful first school commission or a lower first meaningful purchase against the current economy. Pick prices after seeing where players stop or repeat batches.
- **Give each result a moment.** Show the clean sample or first crystals before presenting the next action. Introduce the board, shop and school through a reason to use them. Surface the first active thing to do while a batch runs. Keep a quiet option for the player who wants to stay and tinker.
- **Preserve the art direction.** Refine the contrast of interactable parts, the visibility of material moving through apparatus, and the labels at doors and stations. Give the garden and rooms distinct uses and recognizable props within the current pixel-art style.
- **Play the four changes together.** On a fresh profile, observe one first build, one trip around the school and courtyard while the line works, and one useful purchase. Record where players wait or repeat salt batches, what they choose to do outside, and what they expect to find when they return. Use that observation to tune costs and timing.

### Implementation phases for the next rework

These phases apply to the connected-lab game. The original phases 0–8 farther down record the existing build. Start with the map because the tutorial cues need to point to the final bench positions. Treat timing and balance targets as playtest questions.

#### Rework 0 — Capture the current opening

1. Open `MainLab.unity` via Unity MCP and use a fresh test profile with dev coins off. Record the first bench, first successful transfer, first crystals, one packed jar, the current packer location and a round trip through the school. Keep the first-batch hands-on time and waiting time separate.
2. Save a second test profile with an installed tube, built packer, boxed jars and a purchased extension. Use it to check that moving equipment preserves progression. Keep the player's real profile out of these tests.
3. Sketch the target layout at phone scale. Label doors, interactable approach sides and the salt path. Compare the sketch against actual room footprints before drawing new environment art.

**Done when** there is a baseline route, a fresh profile and a returning-player fixture. The first can be replayed from the same starting conditions.

**Done (22 Dec 2026).** [Trace](Docs/connected-lab/rework-0/baseline-trace.txt) · [target layout](Docs/connected-lab/rework-0/target-layout.svg) · [returning player](Docs/connected-lab/rework-0/returning-player.json) · captures in the same folder. Nothing in the game changed.

- **Baseline, scripted on a fresh profile.** First jar after about 77 s: 3.7 s of walking to the end of the shelf placement, 14 inputs and 68 s of waiting (filtering 8.7 s, first crystals 9.9 s, drying another 49.6 s). Bench gestures are instant in the script, so hands-on time still needs a real player. The wait for drying is the first thing Rework 5 should look at.
- **The packer.** It stands 10 units from the crystal bench, in the next room, and collects from the dishes with nothing visible between them. Walking there takes 1.9 s, and 3.6 s more to the shelf.
- **The school.** All four rooms and home take 18.4 s of walking. There is no courtyard yet; the greenhouse is 2.1 s from the lab door.
- **Found on the way.** Tapping a far door from the lab end of the hall walks diagonally across the doors between, and the first one takes the player in: greenhouse led to the wrong room. Fix it with the door positions in Rework 1. The notebook lectern in the lab is drawn but cannot be used.
- **Target layout.** The starting floor goes from 288 to 118 square units and fits the width of one phone screen, about a unit taller than its height. Filter, crystals and packer stand in a row on the back wall, with an aisle in front. Filter to crystals is 4.0 units (was 6.8), crystals to packer 3.6 (was 10). The sketch was checked against the measured footprints for overlaps, standing room and walking routes; sprite heights and thumb reach were not. The lab door moves to the middle of the hall, opposite an open doorway to the courtyard.
- **For Rework 1.** `TubeSprite` is drawn for benches 6.8 apart and must be redrawn for 4.0. The packer needs a 2.8-wide stand. The boiler and wall counter have no place in the small room. The works no longer needs a room of its own: keep `Craft.Works` in `SaltWing.crafts` as the unlock and decide what its room becomes. Keep the order of `ShelfSpots`, `LabSpots` and `LabWing.Benches`, whose indices are saved. `SchoolLayout.HallDoors` is shared with the demo.
- **Repeat it.** `Chemistry Lab/Record rework route: first batch`, `school` and `returning player` (`Assets/Editor/ReworkBaseline.cs`), each under a minute, in throwaway profiles with dev coins off. Traces go to `Logs/rework-trace-*.txt`. The returning part loads the fixture and fails if the workshop, coins, rooms or furniture places differ after loading, a walk or a relaunch. The fixture is never rewritten once it exists. Bench positions `AtFilter` and `AtDishes` in that file must follow the benches.
- **Checks.** All three routes passed, and `ConnectedLabChecks.RunRooms` passed after its launcher was shared with them. Not tried on a phone.

#### Rework 1 — Make the map compact and connect the packer

1. In `PersonalLab` and `SaltLabRoom`, set room bounds around the actual work area. Sketch the filter and crystal benches along a wall or in an L, with their approach points facing a clear aisle. Place the shelf and board nearby. Leave room for the lamp and make extensions sized for their equipment. Keep the existing bench art. Update the door landing, camera limits, floor, collision, glow and interaction anchors together.
2. Position the packer at the crystal bench. Keep the existing purchase or unlock in `SaltWing` and preserve stored output. Make the working path visible from the dishes through a short dry tray or reachable arm into the packer and box. Show an idle or stopped state where the player can see why nothing is moving. If cleaning the filter remains automated, place the servicing action at the filter and show it there.
3. Keep the physical simulation authoritative while the player is away. Drive the visible transfer from the same collection event. Check that it takes the same salt only once and that starting, stopping or reopening the view cannot create extra jars. Handle full boxes, no dry salt and incompatible or missing apparatus. Load the returning-player fixture and confirm it has exactly the same workshop and inventory.
4. In `SchoolAreas`, connect the lab directly to the central hall and give the greenhouse and courtyard a readable route. Set doors and return spawn points early. Update location signs, camera bounds and path previews together. Seed only the space the next phases will use.

**Done when** a player can trace one batch from filter to crystals to jar, can reach every interactable using touch controls, and can walk lab → hall → courtyard → lab without hunting for a door. Run the relevant parts of `ConnectedLabChecks` with the returning-player fixture plus a manual walking pass.

**Done (22 Dec 2026).** [First screen](Docs/connected-lab/rework-1/start.png) · [Salt riding to the packer](Docs/connected-lab/rework-1/packer.png) · [Returning player's lab](Docs/connected-lab/rework-1/returning.png) · [Hall](Docs/connected-lab/rework-1/hall.png) · [Courtyard](Docs/connected-lab/rework-1/courtyard.png) · [Walks](Docs/connected-lab/rework-1/traces.txt)

- **The lab.** One phone screen: door, board, filter, crystals and packer in a row on the back wall, with the aisle in front and lamp, sofa and shelves below it. Each extension adds a 6-unit bay on the right. The compact numbers in `PersonalLab` apply only when `ConnectedLab.Active`; the old demo keeps its room. The boiler, wall counter and lectern are not drawn here. The order of `ShelfSpots`, `LabSpots` and `LabWing.Benches` is unchanged, so saved places still mean the same thing.
- **The packer.** It is no longer one of the room workshops. It costs 120 coins (`SaltWing.PackerPrice`, a guess) and stands beside the crystals; its faint outline there opens the purchase. Rooms now hold the crystal vat or the lanterns. `SaltWing.Settle` runs at load: an older save whose room was the works keeps the packer and its box, and that room is free again.
- **What the player sees.** `SaltWing.Work` announces each step's collection, packing and filter service in unsaved fields. `LabWing.Run` draws them: a heap slides along the channel into the hopper, then the jar appears; an arm at the filter shakes out the sand. The room never changes the salt. The sign says working, waiting for salt, stopped, box full or line incomplete. A full box now leaves dry salt in the dishes instead of taking it.
- **The school.** The lab door is in the middle of the hall, opposite an open doorway to the new courtyard. The courtyard and greenhouse also have a door between them. The courtyard's middle is empty for Rework 4.
- **Doors.** A tapped walk that only crosses a door on its way no longer goes in. A player who turns back onto a door within a second of arriving is no longer ignored. Both rules are in `Doorway` and `PlayerController.PassingBy`, and the demo uses them too.
- **Walks, before and after.** Filter to crystals 6.7 → 3.7 units, crystals to packer 9.7 → 3.3, packer to shelf 18.3 → 10.0, the returning route 13.4 → 7.5 s. Lab, hall, courtyard, lab: 2.8 s of walking.
- **Checks.** The three routes and `ConnectedLabChecks` `RunLab`, `RunSchool` and `RunRooms` passed. The fixture came back with the same apparatus, box, coins, rooms and furniture, apart from the works moving out of its room. One of four first-batch runs failed when the walk to the crystals did not start; the cause was not found, and the next three passed. If it returns, the failure message now gives the feet, window and beaker state. Not run: the demo's own checks, although its doors changed, and nothing was tried on a phone.

#### Rework 2 — Teach one complete project with the teacher

1. Start a fresh profile beside the teacher and first bench. Show one small blueprint with the build the player will make now and one visible future connection. Use Georgian dialogue for the current goal. Let the player finish reading before resuming guidance.
2. Demonstrate one drop into a slot. Keep a short instruction and a visible target until the player completes the next step. Sequence the actions through filter paper, receiver and pour. Let the first result happen before showing the carry cue.
3. On picking up the beaker, highlight the crystal bench. Guide the player through setting a dish and pouring into it. Show a visible payoff during that visit and let the player keep experimenting or return later. Reveal the more advanced blueprint only once the player can relate it to the two benches they have used.
4. Put the first-project steps across `ConnectedLab`, `SaltLabRoom` and `SaltBench`. Base completion on real apparatus or transfer events. Make help reopenable and let experienced players continue freely. Check leaving midway, taking the wrong part, spilling, and closing or relaunching the game during the first transfer. Resume with the next useful instruction.

**Done when** a newcomer can make and carry one sample without coaching and can point to something they want to build later. Check first-time behaviour on a phone separately from script and save coverage.

**Built (22 December 2026); the newcomer and phone trial is still open.** Captures and traces: `Docs/connected-lab/rework-2/`.

- **The step.** `SaltLab.Next` reads the current step off the apparatus and nothing stores it, so a spill, sandy water, a detour or a relaunch leads back to the useful instruction. The one new saved field is `solo`, set when the player answers "I'll try myself". Asking the teacher again clears it.
- **The room.** `FirstProject` (new) places the teacher near the first bench, greets a fresh profile, keeps the current step in her bubble and an arrow over its bench. Until the player pins the first idea, each launch starts them beside her. After that she is gone.
- **The bench.** `SaltBench.Coach` keeps one line and an arrow on the target until the step is done, leaves a result readable for 4 s before the next cue, and repeats the hand after a pause. The first dish suggested is the wide one; its crystals show about 10 s after the pour.
- **The drawing.** Before the first crystals the plan board shows only this project and a dashed tube marked "later". The ideas with prices come after them.
- **Checks.** `RunFirstProject` (new) covers the greeting, wrong order, a spill, sandy water, relaunching while it drips and while carrying, leaving before the crystals, and working alone. It passed on the final code, as did `RunFirstBatch`, `RunReturning`, `RunLab` and `RunSchoolRoute`. One earlier run failed waiting for the carry cue; the check now waits in game time (3.8 s measured), but the cause was not proven. Not run: `RunSchool`, `RunRooms` and the demo's own checks.

#### Rework 3 — Give the school an everyday activity and bring back the model benches

1. Use the main hall for a changing student project and a visible reason to talk to someone. Start with one existing classmate and one side room. Make the classmate's problem visible in the room before opening dialogue.
2. Give players an activity using equipment and supplies available there. The proposed first version is a sample-testing table where the player can compare samples, make a choice and see a project change. Make it replayable without a delivery quest. Give a later visit a recognizable change in the classmate's work.
3. Introduce Atom Forge and Molecule Builder at school through relevant projects. Reuse the old drag-and-snap and bond interactions in `KitBenchHero`. Use existing spaces before adding rooms. Add optional links from the lamp and solution workbenches to the corresponding model so the player can apply something they just observed. Keep model progress separate from physical material inventory and review the chemistry before changing outcomes.
4. Use `LabSchool` and `SaltSchool` for the first routine, visit state and durable visible outcomes. Leave room for another purpose for each side room. Keep any school access independent of exhibitions and ensure the lab continues processing while the player is there.

**Done when** a player can choose an activity at school while carrying nothing, see whom it helped or what changed, and name a reason they would return. Verify save/reload and make one full lab-to-school trip with real controls.

**Built (22 December 2026); not tried on a phone or by a newcomer.** Captures and trace: `Docs/connected-lab/rework-3/`.

- **Nika's lights.** The hall has a wall of six dark lights and a test table under it. `SampleBench` (new) shows four unnamed cups and a tester. Each light wants one of three things from its liquid: a strong current, a weak one or none. A wrong pour only shows itself and costs nothing. The cups follow from the number of lights made, so leaving or relaunching brings back the same ones.
- **Reasons to return.** The first light of a lab day pays 10 coins; more are free play. A light leaves the table as plain glass, and Nika has painted it by the next day. After six, new lights replace the old ones in another colour.
- **Models.** The atom and molecule tables stand in the reading corner. Nika asks what carries current in salt water (a sodium ion) and Ana asks for a water molecule; each answer hangs as a card by the person who asked. Afterwards the tables are free to explore. In the connected lab, models pay no coins or reputation and add no materials. The lamp bench gets a "model" button once its lamp has worked, the crystal bench once crystals were seen, both after the first school visit.
- **Chemistry.** Conductivity is simplified to one number per liquid (`SaltSchool.Samples`). `Kits` now names Na+ as an ion that carries current in salt water. Molecules that needed a bought kit in the demo are open here, as nobody sells that kit. The ball-and-stick stage still lets atoms sit in a straight line, so water's bend shows only on its card.
- **Also fixed.** The first-project bubble no longer follows the player to school, and model tags on every bench are readable.
- **Checks.** `RunSchoolDay` (new: 200 generated rounds, a walked trip with empty hands, both models, both links, the next day and a relaunch), `RunSchool`, `RunSchoolRoute`, `RunReturning` and `RunFirstProject` passed. Not run: `RunLab`, `RunRooms` and the demo's own checks, although `Kits`, `KitBenchUI` and the bench tag are shared with the demo.

#### Rework 4 — Build one outdoor activity in the courtyard

1. Greybox the garden beside the greenhouse before producing final art. Show the supply, short channels, one gate and the planter that needs water in one view. Use a compact layout with clear flow paths and shared supplies, so the player can begin right away.
2. Let the player move or turn a channel, open the gate and see which bed gets water. Provide an immediate reset or adjustment when the water misses. Once the basic setup feels good, try one changed arrangement using the same parts.
3. Persist the arrangement and watered beds. Show a later change on the next game day and a classmate tending the result. Use game time and verify that work in the lab can complete during the visit. Keep the garden optional and use compressed time consistently.
4. After the route and interaction work, add garden art, readable entrances and a gathering spot. Keep the school and current workbenches in their existing art direction.

**Done when** a newcomer can route water to a bed, notice a later result and get back to the lab without a quest marker. Watch whether they choose to try another arrangement or return later.

**Built (22 December 2026); not tried on a phone or by a newcomer, so the "Done when" is still open.** Captures and trace: `Docs/connected-lab/rework-4/`.

- **The garden.** A rain tank, one gate, six round channel tiles and three beds fill the middle of the courtyard. Tapping a tile walks to it and turns it a quarter. The water follows at once, with the gate open or shut. An open end makes a puddle and takes a share of the flow, so a miss only slows things down. The first arrangement needs one turn to water its first bed.
- **Another arrangement.** The board by the tank lays the next of four arrangements; two have a boulder in place of a tile. An arrangement with all three beds watered also changes by the next lab day.
- **Later results.** A watered bed grows overnight: seedlings, leaves, flowers. A bed in flower gives 2 flowers for Ana's paint and starts again. The garden pays no coins. Mariam keeps the garden and stands by the bed that has grown most, with a watering can.
- **Where it lives.** Rules and saved state are in `SaltGarden` (`SaltSchool.garden`), the scene in `LabGarden`. The arrangement, gate, watered beds and growth are saved. The water's position is not, and it only runs while the player is in the courtyard.
- **Checks.** `RunGarden` (new) passed: every bed in every arrangement can be watered without a leak; a walked visit using the action button while a dish dries in the lab; a relaunch; two later days; and the walk home. `RunSchool`, `RunSchoolRoute` and `RunReturning` passed. Not run: `RunSchoolDay`, `RunLab`, `RunRooms`, `RunFirstProject` and the demo's own checks.
- **Flowers as income.** Checked in Rework 5: Ana paints once a day, so flowers from the garden do not raise what pictures earn.

#### Rework 5 — Tune the full first session

1. Observe the same route as the baseline, including a school or courtyard visit while a batch runs. Track first meaningful input, first independent transfer, idle time, voluntary repeats, salt sold before a useful purchase and when guidance appears. Ask what the player thinks their machine is for and what they want to try next.
2. Check the first useful fork in play. Compare a borrowed lamp trial using the player's own brine with a useful first commission or a lower entry price. Change one price or reward at a time. Check how each route affects mass-selling, keeping salt for projects and motivation to build the next tool.
3. Tune only the friction observed. Improve placement cues, visible transfers, blocked states and door labels. Give successes time to read before a prompt arrives. Keep the current bench artwork and typography. Verify touch targets and Georgian text on a phone.
4. Run the full connected-lab regression from a fresh fixture and the pre-rework returning-player fixture. Check save/resume, the packer, overnight production, school travel, and optional exhibitions. Record the build, screenshots and known gaps in the handoff.

**Done when** players can get started independently, choose something to do while the lab runs, and return with a purpose. Record remaining experience questions even if the automated checks all pass.

**Built (22 December 2026); the observed playtest has not happened, so the "Done when" is still open.** Captures and trace: `Docs/connected-lab/rework-5/`.

- **The change tried: a borrowed lamp.** After the first choice at the board, Nika's lamp set stands in the lamp bench's corner with a tag on it. The teacher suggests filtering a second portion for it while the first dish dries. The set has zinc and copper only and keeps no designs. The bought bench adds magnesium, iron and saved designs, and only a bought bench can light Nika's lamp in the hall for 50 coins. No price was changed.
- **What it does to the wait.** In the scripted session the stretch with nothing to do between first crystals and first jar fell from 49.6 to 23.9 seconds, and the lamp is lit while the dish still dries. The script knows where to go, so a newcomer will be slower and probably waits less.
- **The first useful fork.** The lamp bench costs 60 coins: six jars sold by a player who stays home. A player who goes to school needs one jar: Nika's wires take off 15, the first light pays 10 and Ana's first picture 40. The school route is far quicker, but nothing at home says so. A playtest should show whether players find it before they start mass-selling.
- **Cues.** The lamp says "one more cup" when two are not enough, and it says where salt water comes from when none is at hand. After a relaunch the teacher is gone and the lamp only glows.
- **Checks.** `RunFirstSession` (new) times one session from the greeting to the first purchase. It walks inside the lab, but jumps between some school rooms. It passed, as did `RunLab`, `RunSchool`, `RunRooms`, `RunFirstProject`, `RunSchoolDay`, `RunGarden`, `RunSchoolRoute` and `RunReturning`. The demo's own `LabOpeningChecks` passed too (286 s), covering the shared code changed since Rework 3. `LabDeviceChecks` and `RunFirstBatch` were not run.

**Playtest sheet.** Give a phone with a fresh game to someone who has never seen it. Do not help. Write down:

1. The time of the first touch that does something, the first transfer to the crystal bench, the first crystals and the first purchase.
2. Every pause longer than about 10 seconds, and what was on the screen.
3. While the first dish dries: do they try Nika's lamp, wait, or do something else?
4. Jars sold before the first purchase. Do they go to school before or after that?
5. At school: what do they choose, and do they turn a garden tile a second time or try another arrangement?
6. Anything they tap that does nothing, or text they cannot read.

Then ask: What is your machine for? What do you want to make next, and how would you get it? Would you come back tomorrow, and to see what?

**Open questions for that playtest.** Does a free lamp make the 60-coin bench less wanted? Is one suggestion from the teacher after the first choice welcome or one too many? Should the shelf say that school pays more for the first jar?

### Visual art reference

Use Stardew Valley as a reference for a warm, lived-in room, readable prop silhouettes and frames that feel like part of the world. Keep the school setting and the art specific to Qimia Lab. Share a palette across the world, equipment and interface. Keep the Georgian type crisp and the touch targets generous.

**Visual pass implemented.** The starter lab has oak planks, a woven work rug and a repositioned blueprint stand. Shared school art uses warmer walls, casework and workstations. Shared close-ups have illustrated backdrops and framed trays. The UI uses stepped frames and parchment tones. In-world characters use warmer outlines and new shading while retaining their animation sheets and customization. Dialogue portraits have framed backgrounds and new shading. The full `ConnectedLabChecks` suite passed through Unity MCP after a clean Play Mode restart. Physical phone review is still open.

[Starter lab](Docs/connected-lab/visual-pass/starter-lab.png) · [Filtration](Docs/connected-lab/visual-pass/filtration.png) · [Crystallization](Docs/connected-lab/visual-pass/crystallization.png) · [Blueprints](Docs/connected-lab/visual-pass/blueprints.png) · [Dialogue](Docs/connected-lab/visual-pass/dialogue.png) · [School hall](Docs/connected-lab/visual-pass/school-hall.png) · [Expanded lab](Docs/connected-lab/visual-pass/expanded-lab.png)

## 1. What the player comes back for

The owner's priorities in order are **builder → inventor → problem solver → discoverer**. Picture walking in tomorrow to a fuller receiver, a moving machine and a place already picked out for the next tool. The player remembers putting the first two pieces together by hand. They have an idea for improving the setup before anyone gives them a task.

1. **Build.** See an attainable result on a drawing. Handle a few real parts and make something work.
2. **Observe.** Follow a material through the apparatus. See what changed, what stayed behind and what could be useful.
3. **Carry.** Take the actual product to another bench. Keep its amount and properties. Try an idea there.
4. **Improve.** A bottleneck or a more ambitious invention makes returning to the first bench worthwhile. Change the arrangement, test it, then earn a way to automate a familiar step.
5. **Return.** Walk away while a process runs. See the result from across the room. Decide what to build or buy next.

The test of the core is whether someone would voluntarily spend 15–20 minutes tinkering with two benches without plot, coins, quizzes or a sequence of assigned jobs. If they finish once and leave, improve the choices and consequences within this loop before adding benches.

## 2. First playable experiment

| Candidate | Bench 1 → Bench 2 | Immediate reward | What the player can improve |
|---|---|---|---|
| **A. Separation → crystallization** | Filter sand from salt water. Carry the clear filtrate to a crystallizing dish. | Sand stays behind, liquid collects, then crystals appear as water evaporates. | Compare the same volume in a narrow and a wider dish under the same conditions. See how exposed area affects the time to crystallize. |
| **B. Gas production → pneumatic motion** | Collect gas from a supported reaction in a movable gas syringe. Transfer the filled module to a compatible piston setup. | See the collector move, then use the stored gas to transmit a push and lift a small flag. | Replace the manual transfer with a direct tube. See how the same gas source moves a light load through a working connection. |

**Why try A first?** It tests the owner's strongest motivation, returning to something that grew. Give the player an immediate filtration payoff and an observable change in the dish during the first visit. Save a bigger result for later. If the second bench feels like a waiting screen, test B's immediate motion before expanding A. For B, show where the force comes from. A hand-driven syringe needs a push. A direct connection needs a pressure difference and a finite source. Review the model before using it to teach.

**Prototype boundary.** One prepared input, two small setups, one useful transfer, one variable the player can change and one improvement worth keeping. Give enough supplies to experiment freely. Offer a simple illustrated build and allow a different valid arrangement. Leave the economy, school and day timer out of this test. Simulate the return with a short run elsewhere in the room. No overnight gate.

### Original prototype sequence using A

| Moment | What happens | Guidance and pacing |
|---|---|---|
| Move in | New Game and Start Over land in the player's own modest lab. Two benches are visible. An illustrated future connection on the wall hints at a bigger lab. | Only the unfolded sheet at the first bench draws attention. No teacher walk, bell challenge, NPC interruption or menu tour. |
| Build | Open a side view. Drag a filter into a funnel and put a receiver under it. Snap compatible parts into place. Pour the sample yourself. | Show the first placement visually. Let the player finish the next one. Offer a short Georgian hint if stuck and keep the drawing available. |
| Notice | Sand accumulates on the filter. Drops land with a glass sound and the receiver fills. Let the player inspect, repeat or take it. | Pause new prompts while the result is happening. Keep controls live. Never cover the result with a reward card. |
| Connect | The filled vessel matches the shape drawn beside the second bench. Carry it across the room and pour it into the dish. | Give help only as needed. Aim for a self-directed transfer and a visibly changed room in roughly five minutes. Timing is a playtest target. |
| Experiment | See the water level drop and crystals begin forming on compressed game time. Try a wider dish with another equal portion or return to filtering. | Let the player decide when to leave. No required explanation, quiz or artificial delay. |
| Plan | The wall sketch now matches the player's equipment. Offer to pin a drawing for a gravity-fed transfer from the filter outlet to a lower dish. | Teach the board by letting the player plan their own improvement. No automatic new assignment. Show the route and height difference on the drawing. |
| Come back | The apparatus remains assembled. Products can be collected. Later, sleep advances eligible work to morning. | Make the payoff visible before suggesting another activity. The player should already have an idea of their own. |

### Tutorial rules for every bench

- Start with strong visual guidance and an accessible drawing. Demonstrate one gesture, let the player do it, then remove the cue on a familiar setup. Help can be reopened at any time. A newcomer needs no chemistry vocabulary to begin.
- Keep a single active question on screen. Never stack teacher dialogue, an objective change, a toast and a new unlock. Introduce storage when something needs storing, the shop when a useful upgrade is visible and people when their problem makes sense.
- Keep early controls forgiving. Later introduce flow or timing only when it creates a meaningful choice. Teach one adjustment at a time and eventually let players automate repeated work.
- Distinguish a missed placement from a valid setup that produced an unexpected result. Keep the working parts in place. Show spills, overflow or wasted material where appropriate. Early mistakes cost little and a free recovery is always available. Preserve the ability to retry immediately.

## 3. How the laboratory should work

**Room and close-up.** Walk around a warm school lab with visible pipes, lighting, moving equipment and changing fill levels. Open a detailed side view to handle components. Start around three or four meaningful parts per setup. Use generous touch targets, physical dragging, compatible snap points and easy disconnection. Complexity comes primarily from how familiar benches work together.

**One consistent state.** The room, close-up, carried vessel, shelf and save should all agree about the same material. A transfer subtracts from its source once. Respect available space, residues, flow direction and where material goes. A full receiver or exhausted supply needs a visible response. Test leaving mid-process, saving during a transfer and collecting after reload. Avoid a full fluid simulator until a playable experiment needs it.

**Real chemistry through play.** Simplify handling and compress time while preserving cause and effect. In A, ordinary filtration removes suspended sand. Dissolved salt remains in the clear liquid. Evaporation concentrates the solution and crystallization depends on saturation. Wider dishes can speed evaporation under comparable conditions without creating extra salt. If density is introduced later, demonstrate layering with immiscible liquids and distinguish it from settling or dissolving. Validate each model, diagram, caption and edge case before shipping.

The original timing-game analogy is about remembering a relationship through repeated useful actions. Let players see consequences first, then offer the scientific name or a short explanation. Change one condition or rearrange the equipment and see whether players apply the idea unprompted. A correct tap on a familiar layout alone tells us little about learning.

**Inventions.** Use rules for parts and materials so valid unplanned arrangements work. A blueprint teaches one possible solution. Players may buy or find plans, or experiment without one. Later, save and name original designs. Recognize a useful repeatable result or improvement, with optional rewards for inventions. Avoid rewarding trivial rearrangements repeatedly. The board is the player's planning space for pinned goals, saved builds and future ideas.

**Visual and sound direction.** Original, lightly pixelated UI with readable Georgian type, warm wood, cream enamel, sage and brass. Architectural blueprints use deep blue paper, pale technical linework, recognizable parts, simple arrows and sparse annotations. Keep hands and labels clear of the action. Pair each meaningful event with restrained motion and sound, such as a component seating, first drop, valve click or piston movement. Preserve relaxed controls, reduced motion and non-colour cues. A working object in the room is the main reward.

## 4. Progression beyond the first pair

- **Equipment first.** The first worthwhile purchase should change what the player can do. Let them see a useful connection before they can afford it. Carry by hand → install a tube → regulate transfer → automate a familiar process. Keep early benches useful as suppliers for new projects. A common preparation bench is a possibility, never a compulsory chore for every recipe.
- **Economy and space.** Gather, buy and process materials. Earn through products, requests, optional exhibitions and eventually selling or licensing inventions. Spend primarily on equipment, with real tradeoffs against supplies, furnishings, additional rooms and specialized labs. Combine a personal slot inventory with physical laboratory storage. Keep the room increasingly personal and visibly productive.
- **Daily life.** Target 10–15 real minutes per day, with day/night, sleep and mornings. No energy meter. Let eligible processes progress while the player is elsewhere and across sleep, bounded by inputs and capacity. Prefer saved game time. No real-world wait is required. Decide clock behaviour during detailed work by testing whether beginners feel rushed.
- **World.** Aim for roughly 60% lab and 40% outside in ordinary play. Let the player set the balance. Exploration, shops, friendships, personal stories and NPC expertise feed projects. Reuse school problems with visible outcomes. Exhibitions are optional opportunities for recognition and money. Ensure a player who skips every fair can still expand and progress.
- **Long-term freedom.** Builder, scientist, entrepreneur or inventor are player choices. Offer increasingly ambitious possibilities and let players choose their own end goal. Preserve time to enjoy a working lab between discoveries.

## 5. Original connected-lab roadmap and built phase records

These are development phases, not a mandatory tutorial sequence. Keep each change small enough to finish and check in one session. Record evidence here as phases land.

| Phase | Scope | Ready to move on when… |
|---|---|---|
| 0 · Baseline | Map demo entry, saves, room interactions and reusable art. Record a short baseline. Isolate the prototype with a separate test profile and explicit entry. Choose one pair for the trial. | Demo Continue still works, the prototype can reset safely and the first experiment has a defined observable result. |
| 1 · Two benches | Build the playable loop in §2 with basic snap, motion, sound, transfer, repeat and one improvement. | A player makes something useful, carries it, changes a setup and sees why they might revisit the first bench. Check conservation and recovery. |
| 2 · Readability and feel | Refine side-view pixel art, technical drawings, sound, visual feedback and active room props. | On a phone, the player can follow the material, distinguish success from a spill and see progress after closing the bench. |
| 3 · Opening | Wire the chosen pair into fresh starts. Fade guidance, introduce planning through use and support save/resume. Preserve demo profiles. | Newcomers complete the first transfer without coaching and can choose their next improvement. Run the playtest below before expanding scope. |
| 4 · Progression | Add first sale, useful tool purchase, storage, placement and an earned connection. | An upgrade removes a repeated chore, survives reload and makes the original bench more valuable. |
| 5 · Days | Add sleep, clock tuning and bounded background work. | Morning shows yesterday's result. No duplicate production, lost setup or forced idle time. |
| 6 · Invention | Add one complementary bench at a time, scientifically reviewed properties, later manual control and saved designs. | Two valid arrangements can achieve a goal. An unfamiliar arrangement works through shared rules. |
| 7 · School | Integrate gathering, people, shops, requests and optional exhibitions. | A lab result visibly helps someone. Skipping the exhibition leaves a viable progression path. |
| 8 · Ownership | Expand rooms, specialization, decoration and advanced automation. | Different labs reflect different ambitions and older equipment still has a purpose. |

### Phase 0 — done (22 Dec 2026)

- **Entry.** Settings → „ახალი ლაბორატორია (საცდელი)", or `Chemistry Lab/Connected lab trial` in Play mode. The lab door („გასვლა") offers stay, back to the demo, or start the trial again. (Phase 0 behaviour; Phase 3 changed launching and new games.) A relaunch always starts in the demo. The trial resumes when entered again. Code: `World/ConnectedLab.cs`.
- **The room.** The stage 1 lab with no story, classmates, coins, goal banner, journal or demo menus. `LabGame.Awake` calls `ConnectedLab.Begin` in place of the classmates and `Opening`, so `Opening.Instance` and `LabStage.Instance` are null here. [Room](Docs/connected-lab/phase-0/trial-room.png) · [Door](Docs/connected-lab/phase-0/trial-door.png)
- **Isolation.** The trial saves to `connected-lab/chem-lab.json` beside the demo save, with the same atomic write and backup. A fresh trial copies only the player's look and comfort settings. `GameSaveManager` now fixes its folder when a profile is loaded or started over. Before this, the path was worked out on every write, so a check that restored `TestDirectory` before Play mode ended could save its test profile over the real Editor save.
- **Demo map for later phases.** Boot: `LabGame.Awake` → `GameSaveManager.Load` → `PersonalLab` → `Opening.Run` by saved beat. Room objects: `WorldInteractable.Create` (prompt, reach, use) and `LaboratoryArt.Draw`. Close-up: `BenchScene.Screen`, `BenchDrag`, `GhostHand`. Reusable art: `LabFixtures.Bench`, `Flask`, `Sample`, `Glassware`, `UIArt.Crystal`. The demo already filters and crystallizes in `KitBenchHero` (`Filter`, `Crystals`); its products never leave the bench.
- **Demo baseline to compare with** (scripted, [trace](Docs/next-pass/phase-3/opening-trace.txt)). First bell to the first exhibition hall takes about 40 s and shows 3 objectives, 5 lines, 2 cards and 1 toast. The player carries nothing between benches and has nothing to return to.
- **Pair A, observable result.** One portion is 100 g water, 30 g salt and 20 g sand. Portions are free and repeatable.
  1. Filtering leaves 20 g of sand on the paper. The receiver holds 100 g water with 30 g salt, clear. The trial ignores the little solution that wet sand keeps.
  2. Pouring empties the receiver and fills the dish with the same amounts.
  3. Salt dissolves to about 36 g per 100 g water at room temperature, so crystals start when about 83 g of water is left and end at 30 g when the dish is dry.
  4. With the same portion, a dish with twice the area reaches the first crystals in half the time and still gives 30 g.
- **Decided for Phase 1.** Apparatus and vessel contents go in their own versioned block of the trial save. The demo save format stays at v4.
- **Checks.** `ConnectedLabChecks` passed (demo Continue, entry, isolation, resume, restart, late save). `LabOpeningChecks` passed (278 s). The real Editor save was byte-identical after both. Not tried on a phone; the new Georgian lines need a proofread.

### Phase 1 — done (22 Dec 2026)

- **Filter bench.** Drag or tap a filter into the funnel, a beaker under it and pour the free sample. Sand stays on the paper, drops ring higher as the beaker fills. Sand slows the paper; tapping it shakes the sand out. [Filtering](Docs/connected-lab/phase-1/filter.png)
- **Carrying.** Tapping the beaker takes it. A full one closes the view and shows in the player's hands, and the second bench glows. [Carrying](Docs/connected-lab/phase-1/carry.png)
- **Crystal bench.** Two places, a narrow and a wide dish. Both can run side by side, and each keeps the time of its first crystal: about 20 s narrow, 10 s wide, 30 g either way. Dry salt goes in the player's jar. A tag says that time is sped up. [Crystals](Docs/connected-lab/phase-1/crystals.png)
- **The improvement.** The drawing board shows the tube from the start. After the first crystals the player can pin it, which puts a tube in the filter bench's tray. It replaces the beaker and feeds the left dish. [Drawing](Docs/connected-lab/phase-1/plan.png) · [Tube](Docs/connected-lab/phase-1/tube.png) · [Room](Docs/connected-lab/phase-1/room-tube.png)
- **Mistakes.** A missed placement says „ცოტა ახლოს მიიტანე" and moves nothing. No filter lets sand through, and the water can go back through the funnel. No beaker, a full beaker or a tube with no dish spills; a tap wipes it. Taking the beaker while it drips needs a second tap. Sandy salt returns to the sample jar.
- **Guidance.** The hand shows the first placement after about 1 s. Later steps wait 3.5–6 s. After the first carried portion only a text line is left, after 15 s.
- **Code.** `Progression/SaltLab.cs` holds the amounts and rules with no Unity objects. `World/SaltLabRoom.cs` runs time and draws the room, whether or not a view is open. `UI/SaltBench.cs` is both close-ups and the drawing. State is saved as `saltLab` (version 1) on every action and every 5 s while something runs. The field also exists, unused, in demo saves; the demo format stays v4. A different `saltLab` version resets the apparatus, which is fine for a trial only.
- **Simplified.** Evaporation has a constant rate per area. Excess salt crystallizes at once and dissolves at once when water is added. Pours move their amount at once while the picture catches up.
- **Checks.** `ConnectedLabChecks` passed. It covers conservation of all three materials, the narrow and wide result, overflow, missing parts, refiltering, the tube, a reload mid-drip, real drag and tap events, and restart. `LabOpeningChecks` was not rerun: the demo only gained the unused save field.
- **Still open.** Nobody has played it, so whether it is fun, and whether waiting for crystals feels slow, is unknown. No phone run. Walking between the benches was not driven by the check. Georgian needs a proofread.

### Phase 2 — built (22 Dec 2026), phone test open

- **Follow the material.** Sandy water shows drifting grains as well as its colour. Every liquid has a surface line. Drops ripple where they land and can be followed through the hollow tube. A gold mark shows how high a dish was filled, and vapour rises from it, more from the wide one. [Filter](Docs/connected-lab/phase-2/filter.png) · [Crystals](Docs/connected-lab/phase-2/crystals.png) · [Tube](Docs/connected-lab/phase-2/tube.png)
- **Success or spill.** A round check means ready to take. A warning triangle means spilled. The two signs differ in shape as well as colour and are the same at the bench and in the room. A spill also has a red-brown headline, scattering drops and a dull knock in place of the rising note. [Spill](Docs/connected-lab/phase-2/spill.png)
- **After closing the bench.** The room shows falling drops, drops in the tube, vapour, finer fill levels and the two signs. A glass note sounds when filtering or drying finishes. [Ready](Docs/connected-lab/phase-2/room-ready.png) · [Spill in the room](Docs/connected-lab/phase-2/room-spill.png)
- **Drawings.** Blueprint grid on all of them. At the filter bench the next part to place is gold and has the arrow. The crystal bench has its own drawing: pour, water leaves, crystals stay. [Plan](Docs/connected-lab/phase-2/plan.png)
- **Handling.** Places that fit a held part light up. Parts seat with a glass sound and a small bounce. The puddle has a larger touch area. Glassware, crystals and tabletop were redrawn.
- **Comfort.** Reduced motion stops the vapour, ripples, scatter, bobbing and drifting grains; levels, signs and falling drops stay. The effects setting mutes the new sounds.
- **Code.** `BenchDrag.Lift` reports a held part, `AmbientAudio.Clink` is the glass sound, `SaltBench.BadgeSprite` draws both signs. `SaltDish.filled` was added to the trial save without a version change.
- **Checks.** `ConnectedLabChecks` passed, now with motion on, the two signs, the spill message and captures at 1560×720 with a notch. The captures are simulated in the Editor. `LabOpeningChecks` was not rerun; shared code changed only by the additions above.
- **Still open.** No phone was connected, so touch, size in the hand, sound and frame rate are untested. The sounds have not been listened to. Georgian needs a proofread.

### Phase 3 — built (22 Dec 2026), newcomer test open

- **Who starts where.** No demo save: straight into the lab, dressed at random like the demo's players, with nothing on screen. With a demo save it is the same since 22 Dec 2026, at the owner's request: every launch opens the lab, and the demo with its progress is behind the lab door („ძველი თამაში") or Settings. (Until then a launch resumed whichever was played last.) An old v3 save or an unreadable demo save is left on disk and the player starts in the lab.
- **New game keeps the demo.** On the demo's Continue card „ახალი თამაში" used to erase the save. It now opens the lab and leaves the demo alone. It reads „ლაბორატორია" once a lab save exists. The lab door goes back („ძველი თამაში") only when there is a demo save. Settings in either game also switch. A player can no longer restart the demo campaign from its menu; the dev button still does. [Door](Docs/connected-lab/phase-3/door.png)
- **First minutes.** Only the first bench glows, with an unfolded drawing on it. The joystick is shown after 2 s to a player who has not moved, and the action button after 2.5 s of standing at the bench. Both go away for good once used. The school bell no longer rings in the lab. [First start](Docs/connected-lab/phase-3/first-start.png)
- **Guidance.** Fading is unchanged from Phase 1. A „მინიშნება" button on both benches shows the next step at any time.
- **Planning.** After the first crystals the board glows and offers two ideas: the tube (carry less) or a fan (wait less). The player pins one and its part appears in that bench's tray. An unbuilt plan can be swapped; a built one stays and the other can be added later. The fan doubles evaporation from both dishes and gives the same 30 g. The factor of two is a game value. [Ideas](Docs/connected-lab/phase-3/ideas.png) · [Fan](Docs/connected-lab/phase-3/fan.png) · [Room](Docs/connected-lab/phase-3/room-fan.png)
- **Code.** `ConnectedLab.Launch` puts every launch in the lab; `GameSaveManager.HasDemo` and `HasLab` report what exists. `SaltLabRoom.Newcomer` is the walking help. `SaltLab.Idea` lists the improvements. Dev playtest mode now starts a fresh lab, not a fresh demo. `ConnectedLab.ForceDemo` keeps demo checks in the demo.
- **Checks.** `ConnectedLabChecks` passed (about 1.5 minutes). New: launch choice both ways, a new game keeping the demo save, a brand-new player walking to the first bench with the joystick and opening it, a killed first session, help, choosing and building the fan. `LabOpeningChecks` passed (the demo campaign, about 5 minutes), before a last one-line change to the lab's board picture.
- **Still open.** Whether newcomers finish the first transfer without coaching, and whether they choose an improvement, needs real players. No phone run. Georgian needs a proofread.

### Phase 4 — built (22 Dec 2026), pacing untested

- **Loop.** Tap the salt jar at the crystal bench: every 30 g of loose salt fills a jar for the shelf. The first jar asks where the shelf should stand. Three places are outlined in the room and the player walks to one. The shelf holds six jars and can be moved later. [Places](Docs/connected-lab/phase-4/shelf-places.png) · [Shelf](Docs/connected-lab/phase-4/shelf.png)
- **First sale.** From the shelf, one jar or all, 10 coins each. The buyer is the school art circle, which sprinkles salt on wet watercolour. The coin counter appears after the first sale. Lab coins are separate from the demo's.
- **Buying.** The planning board is the shop. The first improvement stays free, the other one of the first two costs 30, and a new header tank costs 50. It glows when something is affordable and nothing bought is waiting to be built. Earlier trial saves keep what they had. [Board](Docs/connected-lab/phase-4/board-prices.png)
- **The tank removes a chore.** One pour fills three portions. A float valve lets the next one down only when the funnel is empty and the vessel below has room for all of it, so it cannot cause an overflow. With the tube it runs unattended from one pour to 90 g of salt, which is what makes the filter bench worth more. With the beaker it refills each time an empty beaker is put back. [Bench](Docs/connected-lab/phase-4/tank.png) · [Room](Docs/connected-lab/phase-4/room-tank.png)
- **Code.** `SaltLab`: `Pack`, `Sell`, `Price`, `Pin(idea, ref coins)`, `CanAfford`, `FillTank`, `Room`. `SaltBench.OpenShelf` and `OpenPlan` are the windows; `SaltLabRoom.Shelf` is placement. New fields need no save version change. `evaporated` is now a double, because the running total drifted by about 0.1 g over a long run.
- **Checks.** `ConnectedLabChecks` passed (about two minutes): packing and selling once, prices, the tank waiting for a full or missing vessel, placing and moving the shelf, buying, building by dragging, and a relaunch in the middle of an automatic run. `LabOpeningChecks` was not rerun; the only demo code touched is the condition that shows the coin counter.
- **Phase 3 bug fixed here.** Spawning could count as walking when a frame ran before the first physics step, so some new players never saw the joystick hint. `SaltLabRoom.Newcomer` now reads the physics body's position, and the check covers that order on purpose.
- **Still open.** Prices are guesses. Everything here costs eight jars, about eight portions, and after that coins have no use until a later phase. No phone run, no listening test, and the Georgian needs a proofread.

### Phase 5 — built (22 Dec 2026), day length untested

- **Day.** 12 real minutes from 08:00 to 22:00, saved as game time in `SaltLab.day` and `dayTime`. It runs in the room and at the benches. The light, window, lamps and wall clock follow it. At 22:00 the clock waits: no forced sleep, no penalty, no energy meter. Closing the app stops time; nothing depends on the real clock. [Night](Docs/connected-lab/phase-5/night.png)
- **Sleep.** A sofa in the lab, usable at any hour, so waiting is never forced. It glows after 21:00. A card says the benches keep working and offers to stay up.
- **Overnight work.** `SaltLab.Sleep` runs the same `Step` until 08:00, so a night makes only what was prepared and what fits. A filled tank with the tube gives 90 g by morning; an idle night gives nothing. The night and its save happen in one frame: closing the app before it leaves the evening, after it the morning.
- **Morning.** The dark screen names the day and how much salt dried, then the room opens on the finished dishes with nothing over them. [Asleep](Docs/connected-lab/phase-5/asleep.png) · [Morning](Docs/connected-lab/phase-5/morning.png)
- **Code.** `SchoolCalendar.Now` reads the lab's days while the lab is active and the demo's play clock otherwise. `SaltLabRoom.Night` is the sleep sequence.
- **Checks.** `ConnectedLabChecks` passed in about 70 seconds; ordinary window steps now wait half a second and only scene reloads wait longer. New: overnight yield, an idle night, setup kept, declining sleep, sleeping through the sofa's button, and a relaunch in the morning. `LabOpeningChecks` was not rerun for Phases 4 and 5. They changed two shared demo lines: when the coin counter shows and where the calendar reads its time.
- **Still open.** Whether 12 minutes feels rushed or slow while working at a bench. No phone run, no listening test, and the Georgian needs a proofread.

### Phase 6 — built (22 Dec 2026), untested with players

- **The bench.** Three cups, a switch, a red lamp and a voltmeter: a salt-water battery. It costs 60 coins on the board once the tube or the fan works, and then stands in the lower left corner. The board shows three sheets; the oldest working one makes way. [Board](Docs/connected-lab/phase-6/board.png)
- **Why it fits.** It uses what the first pair makes: clear (or sandy) salt water carried from the filter bench, or tap water with spoons of the player's own salt. Salt now has a use besides selling. The lit lamp glows in the room. [Room](Docs/connected-lab/phase-6/room.png)
- **Shared rules, no recipe list.** `SaltBattery` holds one potential per metal. A cup gives the difference between its two strips, cups in a row add up, turned cups subtract, an unused cup is bridged by the wire, and salt sets the resistance. The lamp starts at 1.7 V. The game never names a correct set.
- **More than one way.** Three zinc–copper cups light it at 2.1 V, two magnesium–copper cups at 2.6 V, and mixed rows such as magnesium–iron, magnesium–zinc, zinc–copper also work. The tradeoff: magnesium is brighter with fewer cups but wastes away, even with the lamp off; zinc lasts. [Too weak](Docs/connected-lab/phase-6/weak.png) · [Zinc](Docs/connected-lab/phase-6/zinc.png) · [Magnesium](Docs/connected-lab/phase-6/magnesium.png)
- **Manual control.** The switch saves the strips. Used strips are replaced free.
- **Saved designs.** A circuit that lights the lamp can be named and kept, up to three, each arrangement once. Rebuilding hangs new strips; the player still fills the cups. No reward is paid for designs. [Designs](Docs/connected-lab/phase-6/designs.png)
- **Science review.**
  - Potentials are rounded sea-water rest potentials against a calomel electrode: magnesium −1.6, zinc −1.0, iron −0.6, copper −0.3 V. The order was checked against a published [galvanic series](https://www.engineeringtoolbox.com/metals-galvanic-series-seawater-d_1495.html). The four numbers are from general knowledge, not a source checked here. A chemistry teacher should confirm them.
  - A red diode starts at about [1.6 to 2.0 V](https://en.wikipedia.org/wiki/Light-emitting_diode_physics). Magnesium's self-corrosion in salt water is described under [galvanic anodes](https://en.wikipedia.org/wiki/Galvanic_anode).
  - Simplified: no polarization or oxygen shortage, so a real lamp would be dimmer and fade; brightness, resistance and strip life are tuned for play; cups do not evaporate; in a cup turned against the others the same strip still wears. The bench's „მარტივი მოდელი" card tells the player about the rounding and the fading.
- **Code.** `Progression/SaltBattery.cs` (rules), `UI/LampBench.cs` (close-up), filling and books in `SaltLab`, the corner in `SaltLabRoom.LampCorner`. The demo's fruit battery in `LabKits` is separate and unchanged.
- **Checks.** `ConnectedLabChecks` passed in about 80 seconds. New: arrangements that light, are too weak or cancel; tap water, one spoon and sandy water; wear; rebuilding; buying, building by drag and by tap, saving two designs, and a relaunch with the lamp lit. `LabOpeningChecks` was not rerun since Phase 3.
- **Still open.** Player tests, phone, sound, Georgian proofread. After this bench coins had no use until Phase 7.

### Phase 7 — built (22 Dec 2026), untested with players

- **Going out.** Once the first jar is packed, the lab door offers „სკოლაში". It opens on the demo's hallway, whose first door is now the player's lab. The door glows after the first sale until the first visit. The benches and the clock keep running meanwhile. The demo's classroom is not reachable from the lab. [Door](Docs/connected-lab/phase-7/door.png)
- **Three problems, each solved by a lab product and visible for good.** People are met where their problem is, with „?" over them when the lab already has what they need.
  - Nika's lemons cannot light the hallway lamp. A battery that has worked in the lab is rebuilt there: the lamp stays lit, 50 coins. Before the lamp bench is bought, Nika gives wires that take 15 coins off its price. [Before](Docs/connected-lab/phase-7/hall-dark.png) · [After](Docs/connected-lab/phase-7/hall-lit.png)
  - Giorgi guards a frozen puddle in the storeroom. Two jars of salt melt it, 45 coins. [Before](Docs/connected-lab/phase-7/storage.png) · [After](Docs/connected-lab/phase-7/storage-dry.png)
  - Ana paints with salt on wet watercolour: one jar and one flower, 40 coins, then one new picture a day for 20. The latest hangs in the reading room. [Picture](Docs/connected-lab/phase-7/picture.png)
- **Gathering, once a lab day.** Flowers from the greenhouse are Ana's paint. Rock salt from the storeroom crates raises the next three portions from 30 g to 36 g of salt, the most 100 g of water holds. Pockets are capped at 6 and 9.
- **Shop.** Ketevan sells a pleated filter (40, twice the flow) and a warm plate (60, evaporation ×1.5). Both speed up the first two benches. The factors are game values. [Shop](Docs/connected-lab/phase-7/shop.png)
- **Optional exhibition.** Three tables, at any time: a salt jar (20), the self-running line (40) and a saved lamp design (60), each once. They add a cup to the hallway wall and raise the title over the player's head. Luka says outright that it can be skipped. [Hall](Docs/connected-lab/phase-7/exhibition.png)
- **Skipping everything works.** No purchase needs a request or an exhibit. The model check buys all equipment from jar sales alone.
- **Code.** `Progression/SaltSchool.cs` (rules, saved inside `saltLab`), `World/LabSchool.cs` (people, props and dialogue, built on the first trip out; it removes the demo's stations and errands from the five rooms). Shared demo code changed only behind `ConnectedLab.Active`: `SchoolAreas.Move`, `Travel`, `Unlocked` and `NameOf`, the `SchoolNPC` marker and `Talk`, the lab door's glow.
- **Checks.** `ConnectedLabChecks` passed. New: each problem paid once, gathering limits, the 36 g limit, buying everything without a request or an exhibit, then a trip through the door, all five people, both gatherings, the shop, three exhibits, home again and a relaunch. `LabOpeningChecks` also passed, for the first time since Phase 3, so the shared changes of Phases 4, 5 and 7 left the demo campaign working. The real Editor save was unchanged.
- **Still open.** Walking between the rooms was not driven by the check, which places the player in front of things. Whether 60% lab and 40% outside comes out in play is unknown. A relaunch always starts in the lab. After the three problems, the only repeating request is Ana's. Player tests, phone, sound, Georgian proofread.

### Phase 8 — built (22 Dec 2026), untested with players

- **More space.** After the first sale the clipboard stand by the back wall opens „ჩემი ლაბორატორია": space, furniture and colours. Two extensions cost 120 and 240 coins and reuse the demo's larger rooms. The stand glows when the next one is affordable. [Space](Docs/connected-lab/phase-8/rooms.png)
- **Three workshops, two places.** The player picks one workshop per extension, so no lab has all three at once. A change is free once the old one is emptied. [Choice](Docs/connected-lab/phase-8/workshops.png)
  - **Works** (advanced automation). An arm collects dry salt from both dishes, packs 12 jars in a box, shakes out the paper and refills the tank. It needs the Phase 1 to 4 line: tank, tube, filter and a dish under the tube, and says which part is missing. The box sells for 6 coins a jar, at once or every morning, against 10 from the shelf. A full box stops the line. Three spoons of salt are left for the lamp bench. [Works](Docs/connected-lab/phase-8/works.png)
  - **Large crystal.** Takes a carried beaker of clear water. Under the lid 100 g of water takes about 400 s and gives one clear crystal; without it 80 s and a heap of small ones. Later portions make it bigger, up to 120 g, but thin brine first dissolves some, so rock salt from school helps. Large and clear is worth more: 30 g from 10 to 25 coins, 120 g from 40 to 220. It can be sold or put on show. [Crystal](Docs/connected-lab/phase-8/crystal.png)
  - **Lanterns.** One order a day for 45 coins: at least 3 V, no magnesium, two cups at most, or no copper. Any lit circuit on the lamp bench that fits is accepted, and its strips and water leave with it. Saved designs become useful, and there is a repeating request besides Ana's. [Order](Docs/connected-lab/phase-8/lantern.png)
- **Decoration.** Twelve pieces of the demo's furniture that need nothing from the campaign, and its floor and wall colours. A second press moves a piece to its next free place, then puts it away. Nothing depends on decoration. [Furniture](Docs/connected-lab/phase-8/decor.png) · [Whole lab](Docs/connected-lab/phase-8/whole-lab.png)
- **Science.** Slow evaporation giving fewer, larger crystals and unsaturated water dissolving them back are standard. The rates, the 0 to 100% clarity and the sizes are game values. Not checked against a source here; the teacher who confirms the metal potentials should also see this.
- **Code.** `Progression/SaltWing.cs` (rules, saved inside `saltLab`), `World/LabWing.cs` (benches, pictures, windows), `UI/LabHome.cs` (the stand). `PersonalLab` has its own furniture spots for the connected lab, and `Expand` was split so `Grow` can be called with other prices. `LabStage.ShopCard` is shared.
- **Checks.** `ConnectedLabChecks` passed. New: the works stopping at a full box and overnight, slow and fast crystals, thin brine, four orders each refusing one circuit and taking another, the books through all of it; then buying both extensions, all three workshops, furniture, a wall colour, a morning sale and a relaunch through what the player touches. `RunRooms` runs this part alone. `LabOpeningChecks` was not rerun; the shared demo code changed only as listed above.
- **Still open.** Prices are guesses, and the works may bring coins faster than there are things to buy. Carrying a beaker from the filter bench to a far extension is a long walk. Walking there was not driven by the check. Player tests, phone, sound, Georgian proofread.

### Playtest before scaling up

Observe fresh players on a phone without coaching. Record time to first meaningful input, first result and first independent transfer. Count interruptions, retries, voluntary repeats and trips back to the first bench. Watch for blind tapping, waiting, missed connections and tutorial dependence. Ask what changed, what they would build next and what they expect to find tomorrow. Try a changed arrangement without the hint. Keep observations separate from scripted checks.

If players follow instructions once and stop, investigate the usefulness of the output and the next interesting decision. If they cannot start, fix the drawing or gesture. If they understand A but lose interest waiting, compare B under the same conditions. Do not solve those problems by adding quests. No player results are claimed yet.

## 6. Demo reference — implemented through `324e034`

The previous design is a playable Georgian school chemistry campaign for grades 7–12, spanning six chapters, the Grand Science Fair, ending and free play. Preserve the working demo as a comparison and source of reusable assets. Its old phase numbers are retired.

- **Latest demo opening.** The moving cup, dropper, gas piston and bell start new profiles. The bell grants 25 coins and machine ownership together. Continue repairs missing ownership without repaying. Drops retain the liquid selected at release. Nika then brings a dark lamp. Solving it pays 40 once, changes the hallway and offers an unpaid variation. Chapter 1 uses the machine plus one chosen exhibit. Taking the lamp goes straight to the hall. Declining leaves other options, including the acid investigation. Older routes keep their three exhibits and earlier requirements.
- **Reuse selectively.** Keep the 24 PPU school world, warm UI, customization, lab growth, material feedback, accessibility options, NPC outcomes, optional mysteries and saved progress. The bell can remain an optional challenge. Its timing gesture, the lamp board, compulsory chapter pins and the demo's 540-second calendar do not define the new opening. Recheck scientific accuracy before reusing any simplified demo rule.
- **Code entry points** under `Assets/Scripts/` — `LabGame.cs` builds the runtime from `Assets/Scenes/MainLab.unity`. See `World/Opening.cs`, `UI/ReactionWorkbench.cs`, `World/PersonalLab.cs`, `World/LabStage.cs`, `Progression/Chapters.cs`, `Progression/LabProgress.cs` and `Progression/GameSaveManager.cs`. Audit chapter gates before making exhibitions optional. Keep room state independent of open UI.
- **Save safety.** Demo v4 uses `Application.persistentDataPath/chem-lab.json` with atomic writes and a backup. Keep old Continue routes and rewards intact. Define versioning and compatibility before saving new apparatus, vessel contents, connections, process times or blueprints. Test interruption during placement, transfer, reward and sleep. Use disposable test profiles.
- **Evidence.** Demo bell-to-exhibition phases 0–3 completed. Compare [baseline trace](Docs/next-pass/phase-0/opening-trace.txt) with [shorter route](Docs/next-pass/phase-3/opening-trace.txt). The last recorded `LabOpeningChecks` pass took 287 seconds and covered declining the invitation, the optional acid test and later chapters. The direct lamp invitation, actual phone pacing and first-time learning still need observation. The previously recorded warm-school-lab APK predates the machine. Verify build contents before sharing. Device checks, Georgian proofreading, audio licences and release signing remain open.

## 7. Working in this repository

- Unity `6000.6.9f1`, branch `redesign`, editor `D:/unity/editors/6000.6.9f1/Editor/Unity.exe`. Keep builds, captures, generated files and temporary work on D:. Phone-first, free and offline, no ads, in-app purchases or data collection. Player-facing text in Georgian. Code, comments and documentation in English.
- Keep local-only changes out of commits for `Assets/Art/Fonts/FiraGO/TMP/FiraGO-Regular.asset`, `Packages/manifest.json`, `Packages/packages-lock.json` and `ProjectSettings/EditorSettings.asset`.
- Use Unity MCP with the open Editor. Outside Play mode call `LabOpeningChecks.Run()` directly for demo regression coverage. Check `Logs/opening-checks-result.txt`. `LabDeviceChecks.Run()` covers resume and display shapes. `ConnectedLabChecks.Run()` covers launch choice, a new player's start, isolation, resume, restart, both benches, the shelf, sales, the tank, sleep, the lamp bench, the school and the extensions in under three minutes. `RunLab`, `RunSchool` and `RunRooms` run one part alone while working on it. Run at most one quick suite per phase. Add focused coverage for the new loop as it lands. Scripted completion cannot establish fun.
- For manual Editor tests use `GameSaveManager.TestDirectory` with a disposable folder such as `Logs/connected-lab-qa`, then restore `null`. Leave dev playtest coins off for honest pacing tests. Build entry points in `Assets/Editor/BuildChemistryLab.cs` include `RunAndroid` and `RunAndroidDev`. Never publish the dev build or debug signing key.
