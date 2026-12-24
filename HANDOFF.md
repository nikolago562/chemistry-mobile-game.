# Qimia Lab / ქიმიის ლაბორატორია — connected laboratory

**Active design direction.** Build a personal alchemist's workshop. Players choose, arrange and connect tables, then run most experiments by hand. Changing the route can change what they make or discover. Chemistry comes through the actions and what players see happen.

**Current roadmap** — [Chapter 6](#chapter-6--give-the-lab-a-life-outside-the-basement) is the agreed design plan. Built so far: the greenhouse planter ([6.1](#phase-61-record-24-december-2026)) the crops, materials room and connector ([6.2](#phase-62-record-24-december-2026)), the bedroom, shared lab and room sizing ([6.3](#phase-63-record-24-december-2026)), the judged exhibition ([6.4](#phase-64-record-24-december-2026)), and the courtyard corner and kitten ([6.5](#phase-65-record-24-december-2026)). All five phases are built; the newcomer phone playtest is next. [Chapter 5](#chapter-5--build-your-own-laboratory) is the current game. All four phases, from movable tables and pipes through the testing stand and scripted pacing pass, were pushed to `redesign` and `life-sim-expansion` on 24 December 2026 (`cfa98e5`). Chapter 5 still awaits a newcomer phone playtest.

**Playable baseline** — Connected-lab phases 0–8, Reworks 0–5, and Chapters 2–5 are recorded below. The previous demo is at `324e034`. Read its original handoff with `git show 324e034:HANDOFF.md`.

## Chapter 6 — Give the lab a life outside the basement

### Goal and scope

The owner enjoyed the pace of Chapter 5 through opening the gas room. After that point the lab ran out of meaningful things to do too quickly. Chapter 6 gives the gas room unlock an immediate follow-up, adds a connected materials system, and gives the player useful reasons to leave and return to their lab.

Aim for about **65–70% of play in the personal lab and 30–35% outside it** across several projects. Treat this as a playtest target. A session can be spent mostly downstairs, with another spent harvesting, helping in the courtyard, or preparing an exhibition. The lab still supports hands-on experiments, room layouts the player chooses, and chemistry learned through visible effects.

### Main progression

| Milestone | Player experience | Payoff |
|---|---|---|
| **1 · A project beyond the gas room** | After opening the gas room, the player learns that a greenhouse bed needs a self-watering planter. They see where it will go and return downstairs with a clear project. | A visible goal gives the new materials equipment a purpose as soon as the previous chapter's momentum fades. |
| **2 · Test and install a planter** | Use one familiar bench to cast a holder. Compare starter wick materials with the new tools. The player can swap materials or reshape or layer a strip, test it again, and fit the chosen wick into the planter. Show it working in the greenhouse. | The player gets a greenhouse corner to develop. The compact materials room becomes available **after** the planter works. Players can keep the new equipment in existing rooms or move it into the dedicated room. |
| **3 · Grow materials for later parts** | Preview crops by the properties their materials offer, pick what fits the next project, and plant it. The first sample is ready after the player has had time to do something else in the lab. If they leave first, they can return to harvest. | The greenhouse visibly grows and gives players new materials to compare and use. The first planter uses starter materials, so the player can complete it before planting a crop. |
| **4 · Use the hot, gas, and materials rooms together** | Cast a fitting in the hot room, prepare and compare seal materials, and use a virtual bubble test at the gas bench to see which seal leaks. Let the player adjust the part and retest. | A switchable connector sends liquid to either of two tables. It changes how players can use and rearrange the pipes in their personal lab. |

The new bench family is about designing parts from observed material properties. Prepare a sample, test what it does, fit it into a part, and see the part work. Later projects can ask for different properties so a material unsuitable for one job can be useful for another. Keep each action distinct. Reuse the existing hands-on and layout controls where they fit.

### Bedroom, workshop, and school

- **Bedroom above the workshop.** Make the upper room a personal bedroom with a bed, decorations, and space for the player's pet. The working lab remains underneath it. Move the older upstairs experiment benches into a shared school lab. Preserve the player's existing progress, contents, and work in progress through the move.
- **Distinct, expandable rooms.** Start the hot and gas rooms a little smaller and give each a different layout. Let the player expand them and choose how to use the space for experiments, additional tables, storage, or display. A proposed implementation is to use different usable footprints within the current grid, then open more floor space. Check existing table positions and routing before changing room dimensions. The current world coordinates depend on the common room grid. [Workshop grid](Assets/Scripts/Progression/Workshop.cs#L19)
- **Courtyard corner.** Give classmates a short series of small projects for the same corner. Pieces players make should stay in place and have a visible use, such as fittings for a shaded spot or a repaired water dish. Show classmates and pets using the finished area. Let the player keep a personal companion in the bedroom and take it to the courtyard.
- **Shared school lab.** The moved benches give players another reason to visit the school and a way to resume older activities. The personal workshop remains the main place to design and connect equipment.

### Exhibition

The exhibition is optional and the player chooses any eligible completed project. After the planter is installed, the game can suggest exhibiting it. The player can instead choose another experiment they want to show.

- **Demonstrate and explain.** The player performs an action on their apparatus and chooses a line that fits what the audience just saw. Use real observations from the demonstration, such as water reaching the tray through the wick.
- **Recover before judging finishes.** If something spills, let the player refill and demonstrate again. If they choose the wrong explanation, let them revisit the observation and correct it. Judge the result they finish with.
- **One medal, one upgrade choice.** Offer useful alternatives such as an attachment, extra bench capacity, or a tool that opens another experiment. Core capabilities also need a lab route so the exhibition can remain optional.
- **Reuse the hall.** Keep the existing exhibition location and persistent displays where they fit. Give Chapter 6 projects their own eligibility so the player's path from the gas room does not depend on the older ink storyline. [Existing exhibition rules](Assets/Scripts/Progression/SaltShow.cs#L22)

### Build order and exit checks

1. **Greenhouse planter and starter materials tools. Built (24 December 2026); the newcomer test is open.** Make the first round trip playable, from the gas room follow-up through installing the planter and seeing it work. Reuse the mold for the holder. Verify both swapping a material and changing a strip. Watch whether a newcomer finds the greenhouse project and understands the test without coaching.
2. **Crops, materials room, and connector. Built (24 December 2026).** Start with two selectable crops that provide meaningfully different materials. Verify growth and harvest after relaunch, and that the player can do useful lab work while waiting. Open the optional materials room after installation. Build the three-room connector project and use its finished output in a normal pipe layout.
3. **Bedroom, shared lab, and room sizing. Built (24 December 2026).** Move the legacy stations into the school, repurpose the upstairs room, and make the hot and gas rooms compact and individually expandable. Verify travel and existing saves with pipes, tables, inventory, and work in progress. Check a compact room and the same room after expansion.
4. **Judged exhibition and prizes. Built (24 December 2026).** Build project selection, the hands-on action, evidence-based lines, recovery during judging, and the medal upgrade pick. Test both a suggested and a freely chosen project. Verify that an award cannot be claimed twice and that the chosen perk works after relaunch.
5. **Courtyard projects and a companion. Built (24 December 2026); trip pacing needs real players.** Add the related improvements and the bedroom-to-courtyard pet route. Verify that each improvement has a visible effect and stays after relaunch. Play through the full lab-and-school loop and adjust the frequency and length of trips.

### Phase 6.1 record (24 December 2026)

- **The project.** Once a jar of gas was tried on the candle or limewater, the teacher sends the player to wilted seedlings in the greenhouse. It comes before the testing stand, which can still be built at any time. A finished Chapter 5 save gets it too.
- **Getting there.** The school door used to open only after the first packed jar, so a player who had only used the workshop could not leave. `LabSchool.Open` now also opens for this project. `SaltLead` puts it first upstairs and at school (`Spot.Planter`, and `Spot.Workshop` for the hatch) until the planter works, ahead of the first upstairs bench.
- **Materials table.** `Kind.Strips`, free, from the plan board after the project is taken on. Rules in `Progression/WorkshopPlanter.cs`, close-up in `UI/WorkshopStrips.cs`. Two strips hang over water, are let down together and soak for 8 seconds; a line shows where the soil starts (10 cm). Cotton reaches 8, wool 2, microfibre 11; a folded strip climbs 1.35 times as high. So swapping the cloth and folding the cotton both work. The heights are model values chosen for play, not measurements.
- **The wick.** A strip that reaches the soil goes into a cast holder from the existing mold. In the greenhouse (`World/GreenhousePlanter.cs`) the player steps aside, water climbs the chosen strip and the seedlings stand up.
- **Trap for later phases.** `LabSchool.Build` destroys every `WorldInteractable` built into a school room before it. New school stations must be built from there, as the planter is.
- **Checks.** `RunWorkshopPlanter` (new, about 56 s) plays the round trip on a save with nothing made upstairs, with a relaunch during a test and one at the end; the cast holder is given, not cast. `RunWorkshopRules` now includes the planter. Those, `RunLeadRules`, `RunWorkshopPacing` and `RunWorkshopStand` passed. The pacing script and the stand check skip the planter. Not rerun: the opening, the rooms and the older suites.
- **Open.** Not tried by touch, on a phone or by a newcomer. New Georgian text needs the owner's proofreading. Evidence: [phase-6.1](Docs/connected-lab/phase-6.1/).

### Phase 6.2 record (24 December 2026)

- **Crops.** The working planter grows loofah or rubber dandelion, chosen by what the material does. Growth follows the phone clock through `SaltLabRoom.Look`, also while the game is closed: about 3 minutes for the first crop and 5 later, divided by how far the wick climbs past 10 cm. A harvest gives 2 pieces. There is no phone alert for a ripe crop.
- **Both have a job.** Loofah climbs best at the materials table, and a better wick can replace the one in the planter without a new holder, which speeds up later crops. Rubber is useless as a wick and is the only seal that holds.
- **Materials room.** `Workshop.Rooms` is 4; the room opens by itself when the planter works and nothing requires it. Its shelf shows loofah, rubber and cast parts. It still has the full grid: compact footprints belong to 6.3.
- **Leak test.** A button on the gas bench opens it (`UI/WorkshopSeal.cs`). It needs a pipe part (a fourth form on the mold) and one jar of gas, which lasts for every try. Wool can be tested while rubber grows. Rubber holds at two turns; looser leaks and tighter bulges.
- **The switch.** `Kind.Switch`, made and never bought, two at most. A pipe now has a `side`, and a table has `Exits` and `Exit(side)`; use those instead of `Out` for anything that lists ports. `Table.shape` says which way is open.
- **Trays.** On 16:9 a seventh tile used to sit out of sight past the edge. `WorkshopTable.FitTray` narrows the tiles so all stay visible; keep labels short.
- **Project order.** Hints go planter, first crop, testing stand, then the switch. A player who skips the stand gets no switch hints, but can still build it. Rules are in `Progression/WorkshopCrops.cs`.
- **Checks.** `RunWorkshopCrops` (new, about 38 s) plays sowing, growth over a relaunch, harvest, the leak test, and a switch placed and piped from the plan. The cast part, the jar and some loofah are given in it. `RunWorkshopRules` covers the rest, including random layouts with a switch. `RunLeadRules`, `RunWorkshopPacing`, `RunWorkshopStand` and `RunWorkshopPlanter` also passed. Not rerun: the opening, the rooms and the older suites.
- **Open.** Not tried by touch, on a phone or by a newcomer. Growing times are a first guess; the pacing script does not cover Chapter 6. New Georgian text needs proofreading. Evidence: [phase-6.2](Docs/connected-lab/phase-6.2/).

### Phase 6.3 record (24 December 2026)

- **The old bench room became the school's lab.** It keeps its place, its area id (`classroom`, `Personal.Inside`) and every bench, so saves, contents and running work did not have to move. Its door is in the hall. Its stand now opens only the space page, and its colours are fixed.
- **Bedroom.** `World/Bedroom.cs`, area `bedroom`: every launch starts here (a new player still goes on to the workshop after the card). Stairs lead down to the workshop, the other door to the hall. It has the bed, mirror, photos, hung charms and a decorating stand. The player's furniture, floor and walls moved here from the lab; the indices in `labPlacements` are the same, with new positions in `PersonalLab.LabSpots`. The middle of the floor is free for the 6.5 pet.
- **Hall.** Two units wider on each side in the connected lab only (`AreaDef.Wide`). The middle door is the player's room; the lab is the next one to its left. The hatch and the door card are gone. "Start over" and "old game" are in the settings.
- **School errands.** The hall can now be walked from the start, because the lab is there. The errands (`school.visited`) still begin only when `LabSchool.Open` holds.
- **Room sizes.** `Workshop.full` holds a bit for each full-size room. It is all ones by default, so rooms open in older saves stay full; a room that opens from now on starts compact. The hot room is short of its back right corner (60 coins), the gas room of a strip along the front and the materials room of its far end (80 each). `Closed(room)` is what `Fits` and `Route` respect. Extra floor takes any table or pipe; separate storage or display furniture was not built.
- **Checks.** `RunBedroom` (new, about 43 s) loads a save written without the new field, with a batch, a table in the far corner and furniture; then sleep, every new door on foot, the walk home, and the hot and gas rooms before and after they grow. `SpaceRules` is part of `RunWorkshopRules`. Most older routes start in the lab through the Editor-only `ConnectedLab.StartInLab`. Also passed: `RunWorkshopRules`, `RunLeadRules`, `RunWorkshopPacing`, `RunDoors`, `RunWorkshopOpening`, `RunWorkshop`, `RunWorkshopRooms`, `RunWorkshopCrops`, `RunWorkshopPlanter`, `RunProduct`, `RunLab`, `RunSchool`, `RunRooms`, `RunUpstairs`, `RunResume`, `RunFirstProject` and `RunSchoolRoute`. Not rerun, though their doors moved: `RunFirstSession`, `RunSchoolDay`, `RunRewards`, `RunTravel`, `RunWorkshopStand` and the campaign suites.
- **Open.** The materials room's compact shape is not in any check or screenshot. Not tried by touch, on a phone or by a newcomer. Prices are a first guess. New Georgian text needs proofreading. Evidence: [phase-6.3](Docs/connected-lab/phase-6.3/).

### Phase 6.4 record (24 December 2026)

- **On stage.** `World/WorkshopFair.cs` puts the hall's existing stage to use. Four finished projects can be shown, each with its own condition in `Workshop.CanShow`: the planter, gas over a candle, the joint that does not leak (a switch was made), and one gas with two answers (a finding was noted). None depends on the ink story; Ana's exhibition in the reading room is unchanged. The pointer suggests the planter only while the first crop grows and only until the player has looked at the choice. Luka mentions the stage as well.
- **One demonstration.** `UI/ShowBench.cs` and the rules in `Workshop.Demo` (`Progression/WorkshopShow.cs`): hold, let go in the green. All four use this same action with their own apparatus and picture. Too little can be continued; too much spills and is refilled. Then the player tells the audience what they saw, out of three lines. A line that does not fit plays the result again with a word on where to look, and drops out. Mistakes cost nothing. Leaving in the middle starts the demonstration afresh.
- **Medal and upgrades.** The first project shown brings the one medal and one free pick; each other project pays 25 coins once and all of them stay on the hall's counter. The award is saved before the celebration, and an unpicked prize waits at the stage. Upgrades: a drip head (one piece more per harvest), a double form (two pieces from each cast) and a glass tank (a new experiment: soap bubbles float on the gas). All three also cost 120 coins each under "ხელსაწყოები" in the table store once the planter works. A player who bought all three first gets 120 coins with the medal.
- **Checks.** `RunExhibition` (new, about 73 s): the suggested planter with a spill and a wrong line, a relaunch before the prize is picked, a freely chosen project shown twice and paid once, the other two, and the tank after another relaunch. `FairRules` is part of `RunWorkshopRules`; the planter rules now expect the suggestion after sowing. Also passed: `RunWorkshopRules`, `RunWorkshopPlanter`, `RunWorkshopCrops`, `RunWorkshopRooms`, `RunSchool`, `RunLeadRules`, `RunWorkshopPacing`. Correction to 6.3: `RunLeadRules` was failing there, because its simulated player did not know the bedroom's decorating stand and the failure went only to `Logs/rework-trace-lead-rules.txt`. The check is fixed and now logs an error when it fails. `PaceChecks` hides failures the same way and was not rerun.
- **Open.** Not tried by touch, on a phone or by a newcomer; whether players can say why they picked their upgrade is a playtest question. The timing window, prices and payments are first guesses. New Georgian text needs proofreading. The upgrades are not drawn on the planter or the mold. Evidence: [phase-6.4](Docs/connected-lab/phase-6.4/).

### Phase 6.5 record (24 December 2026)

- **The corner.** Three small projects by the courtyard's left wall, open once the planter works, in any order (`Progression/WorkshopCorner.cs`, `World/LabCorner.cs`). Mariam's cracked bowl takes one rubber, Ana's canopy two cast holders, and Luka's cushion two loofah. Before that the player sees the cracked bowl, a rolled-up canopy and a bare spot. Each card says what is needed and why that material fits. The pointer suggests the corner once after the first harvest, and again when there is something to bring; that second hint waits until the school lab's first crystals, so a player who has only used the workshop relies on the cards.
- **In use.** Three kittens come to the mended bowl, drink when water is poured and nap on the cushion. Ana reads under the canopy and Luka watches the kittens while the player is in the yard; in any other room they are back in their usual places, so their errands are unaffected.
- **The companion.** Petting a kitten offers to take it home (`World/Kitten.cs`, `World/Companion.cs`). It has a basket in the bedroom, where it can be left or taken along. Out, it follows the player's own steps through every room and plays with the others in the yard. Once a lab day it finds one piece of loofah or rubber there, whichever is scarcer. Its art is new; the walking characters are unchanged.
- **Fix to 6.3.** The first visit to school removed the bedroom's interactions, so the bed, mirror and decorating stand stopped working until the next launch. `LabSchool.Build` now leaves the player's own rooms alone, and `RunCorner` covers it.
- **Pacing.** `RunWorkshopPacing` now also plays Chapter 6 from the planter to the finished corner with a player who knows what to do: 276 s active in the workshop, 95 s outside (26% of active time), 120 s walking between them in 6 trips, 217 s waiting, mostly for crops. The outside action times are estimates. Watching the kittens and school errands are not counted, so the real outside share should be higher. Walking takes longer than what is done on each trip; nothing was retuned, because this needs real players.
- **Checks.** `RunCorner` (new, about 75 s): the corner with empty hands, all three projects with their visitors, a relaunch, adopting a kitten, its find, the walk home, the basket, and a second relaunch and trip. `CornerRules` is part of `RunWorkshopRules`. Also passed: `RunLeadRules`, `RunBedroom`, `RunGarden`, `RunWorkshopCrops`, `RunSchool`, `RunWorkshopPacing`. `RunGarden` still expected the hall's middle door to lead to the lab and was updated for 6.3's bedroom. Not rerun: `RunTravel`, `RunDoors`, `RunRewards`, `RunSchoolDay`, `RunFirstSession`, `PaceChecks`; some may hold the same old expectation.
- **Open.** Not tried by touch, on a phone or by a newcomer. New Georgian text needs proofreading. Kittens cannot be named. Evidence: [phase-6.5](Docs/connected-lab/phase-6.5/).

### Playtest plan

| Test | What to observe |
|---|---|
| **A newcomer after the gas room unlock** | Do they discover the greenhouse project, return to the lab with a goal, and choose or modify a wick based on what they see? Where is the first natural stop? |
| **Harvest and return** | Do they do something purposeful in the lab while a crop grows? If they close the game, can they name what they planted and use the harvest to make a part after reopening? |
| **Lab and outside pacing** | Track active time by location across several activities. Record transit and idle time separately. Check whether the outside share is filled by growing, demonstrating, helping, and spending time with the pet. |
| **The combined experiment** | Can the player explain what each bench contributed? Do they choose a place in their own layout where the finished connector helps? |
| **Exhibition and recovery** | Can the player recover from one mistake, use evidence to explain the result, and say why they picked their upgrade? |
| **Phone and saved progress** | Check touch targets, Georgian text, room travel, saved batches, old equipment after the move, expansion with existing pipes, crop growth across relaunch, and rewards retained after reopening. |

**Success.** The player goes upstairs for something they want to do, comes back with a new idea or material, and uses it in the lab. The planter proves the first round trip. The connector, exhibition, and courtyard show whether it keeps working after that project.

### Reference games

- **My Time at Sandrock** ties workshop projects to visible changes in town. This supports installing the planter and courtyard parts where players can see them in use. [Pathea overview](https://sandrock.pathea.net/)
- **Slime Rancher 2 and New Pokémon Snap** give players reasons to revisit a familiar place when an upgrade or new observation changes what they can do there. Qimia's greenhouse can change through crops, harvested materials, and work the player has installed. [Slime Rancher 2 overview](https://monomipark.com/press-slime-rancher-2/) · [New Pokémon Snap exploration](https://newpokemonsnap.pokemon.com/en-gb/explore/)
- **Pokémon Super Contest Shows** distinguish preparation from live performance. Qimia can use that distinction while judging a working demonstration and the player's explanation of what happened. [Contest features](https://diamondpearl.pokemon.com/en-ca/features/)

## Chapter 5 — Build your own laboratory

### Player experience

The owner's priorities are lab content, pacing, visual and sound design, then reasons to return. The current lab felt close to exhausted after about ten minutes in the owner's playthrough. The new opening should use those first 10–15 minutes to let the player try several setups, get different results, and leave with a favorite. The longer goal is a lab they are proud to show, with rooms and equipment arranged around the work they enjoy.

- **Choose equipment from the start.** Give each starter table a short visual preview of something it can make or reveal. Offer enough access to try more than one setup in the opening. Temporary access to unchosen starter equipment is the proposed way to support that.
- **Build and operate the lab.** Place tables on a room grid. Tap compatible ports and let the pipe find a route. Connections take over travel and repeated transfers. Keep most experiments hands-on, with distinct actions such as adjusting a valve, fitting a cooling attachment, feeding a crystal, pouring into a mold and observing a reaction.
- **Make early results useful.** The first thing the player builds is an attachment for their own lab. The planned first attachment is a flow valve between tables. Both too little and too much flow should have visible effects. Let the player adjust while the batch runs and recover it. The first larger invention should enable a new experiment and get an immediate first use.
- **Teach through the work.** Use short particle views during normal experiments when they help explain a visible change. For example, show water leaving a solution during heating while the salt stays behind. Keep the player-facing experience in Georgian and age-appropriate for players aged 13–16. The milestone uses brief cues and observations in place of required quizzes.
- **Grow by doing new work.** An experiment earns access to new capabilities. Coins buy extra copies or improvements for equipment the player already knows. Dedicated rooms give new kinds of work a home. Carry the first batches between rooms, then let players install a pipe through a wall port for a route they use often.
- **Give players something they chose to return to.** Let the player see a small crystal grow during their first session. They can keep it or leave it growing, including while the game is closed. Keep school visits available as optional breaks, with lab progression available for an entire session without a school visit. The milestone uses no streaks or daily login rewards.
- **Make the workshop feel alive.** Explore a small alchemist's workshop with deep teal, amber light, glass and copper as the first palette and material study. Check the room, bench close-up and dialogue together on a phone. Use sound and effects to convey actions and state changes, such as a valve click, a change in the sound of water and drops appearing in the receiving flask. Restore the old dialogue portraits alongside the restored walking sprites. Match the old portrait style for characters added later.

### Six-session progression

The sessions are a pacing target. Play can overlap the rows, and progress comes from experiments and player choices. Exact products and their costs are proposals to tune with playtests.

| Session | What the player does | What changes in the lab |
|---|---|---|
| **1 · Find a favorite setup** | Preview and choose starter equipment, place it and fit a manual valve. Try different routes with a cloudy salt mixture. Filter suspended particles, route a clear portion through heating and cooling to collect water separately from the salt left behind, or feed a seed crystal. Adjust an over-diluted batch while it runs. | Within 10–15 minutes, the player can compare at least two useful outcomes and choose a favorite setup. Keep a small crystal now or leave it growing. |
| **2 · Open a dedicated room** | Build on a starter experiment. A useful result opens a room with its own job, such as heating and cooling. Carry initial batches there and arrange the tables around the work. | The new space serves a purpose the player understands. Regular trips show where a later connection would help. |
| **3 · Shape a material** | Learn a molding bench in its own project. Mix, pour and release a useful part. A cast holder that fits onto an existing sample table is the proposed result. | Shaping gives the player a distinct hands-on action and a practical reason to reuse earlier equipment. |
| **4 · Control a reaction** | Learn a reaction bench in a separate project. Adjust the feed, see gas form, and collect an output to use in a later step. A test cell is the proposed place to observe its first effect. | The player gains a kind of control they did not have at the starter tables. A brief particle view can show the change underlying the visible result. |
| **5 · Connect the rooms** | Install a pipe between rooms on a route the player has already walked. Choose which transfer to connect first. Use coins for a duplicate bench or a practical improvement. | The player sees what their layout and investment save. They still operate the experiments themselves. |
| **6 · Combine bench families** | Bring shaping and reactions together in a new invention. The proposed project is a side-by-side testing stand that uses the molded holder and an output from the reaction bench. Run the first comparison immediately. | The invention unlocks a new kind of experiment and gives the player a reason to maintain both work areas. |

### Build order and exit checks

1. **Movable tables and pipes. Built (24 December 2026).** Give individual tables persistent identities, room and grid positions, compatible ports and their own contents. Preview a connection and show where the material is going. Make movement, interruption and disconnection preserve contents or give the player a clear way to collect them. Verify several layouts, blocked routes, duplicate tables and save/resume. The current tube is a single fixed route and existing furniture placement is a useful interaction reference. [Fixed world layout](Assets/Scripts/World/SaltLabRoom.cs#L17) · [Current routing](Assets/Scripts/Progression/SaltLab.cs#L146) · [Furniture placement](Assets/Scripts/World/PersonalLab.cs#L96)
2. **One complete starter room. Built (24 December 2026).** Build the equipment previews, valve, filter, heating and cooling, and crystal paths. Play through different starter choices and check that each can reach a useful setup. Test moving a table, adding too much water, correcting a live batch, switching routes and seeing an early crystal. Tune one close-up and one room together for touch, palette and feedback before expanding the art across the lab.
3. **Rooms, shaping, reactions and progression. Built (24 December 2026).** Give shaping and reactions separate first projects and different actions. Reuse touch, port and material rules underneath them. Open rooms with a meaningful experiment, support carrying and then cross-room connections, and test purchases and ownership across relaunches. Keep current saves readable and define a migration for apparatus state. The existing save loader can reset apparatus on a version mismatch. [Save loading](Assets/Scripts/Progression/GameSaveManager.cs#L255)
4. **Combined invention and pacing.** Build a new experiment that visibly depends on both the shaping and reaction projects. Try different room layouts and equipment choices across the six sessions. Remove stretches dominated by repeated walking, passive waiting or purchases without a new purpose. Fill quiet stretches with another useful material route or experiment where the existing bench families can support it. **Built, see the phase 5.4 record. Pacing is checked by script only.**

### Phase 5.1 record (24 December 2026)

- **Where.** A new room under the lab, the alchemist's workshop (`Workshop.Area`). Its hatch in the lab floor appears after the first crystals. The existing lab, its salt line and the current opening are unchanged; step 2 decides how the workshop becomes the opening.
- **Rules.** `Progression/Workshop.cs` (`SaltLab.workshop`). Three kinds of table: sample tank, filter, crystal dish. Each table has its own id, room number, grid place and contents. The floor is 18 by 9 cells. Tables keep a lane between them, so feet and pipes always fit, and the way in stays free. One of each stands there at the start, and a second of each is free until prices come in step 3.
- **Pipes.** One pipe a port, a way out to a way in. The route is worked out from the layout and not saved. Pipes may cross at a right angle and never share a lane. **A pipe holds nothing itself**, so moving or disconnecting cannot lose material. A pipe without a way stays, shows a warning on its table and runs again by itself when there is room.
- **The route decides the result.** Through the filter: clean crystals, which join the lab's own salt. Straight from the tank: salt with sand in it, which cannot be used.
- **Arranging.** `UI/WorkshopLayout.cs`, from the plan board on the wall. Drag a table, and the pipes follow under the finger; red means too close, and letting go there takes it back. Tap a port to see every possible way, then tap the other port. Undo goes back through every change since the plan was opened. Only an empty table can be put away.
- **By hand.** `UI/WorkshopTable.cs`: pour a sample, take a flask from one table to another, empty the filter's sand, collect salt, drain. These are plain buttons; the hands-on close-ups belong to step 2.
- **Saves.** Older saves load with the first three tables. `Workshop.Settle` repairs a damaged layout without dropping contents. Add table kinds only at the end of `Workshop.Kind`. The workshop runs while the player is elsewhere, asleep or away (up to an hour).
- **Checks.** `RunWorkshop` (new, about 75 s) passed: 40 random layouts of 40 moves each with no grams lost, a blocked route, a crossing, second tables, undo, an older and a damaged save, then the room played with a relaunch in the middle of a batch. `RunWorkshopRules` runs the rules alone in about a second. `RunLeadRules` passed. Not rerun: lab half, school half, every door on foot and the rest. Screenshots viewed at 20:9 and 16:9.
- **Open.** Not tried by touch, on a phone or by a player: the check calls the drag and tap code directly. New Georgian text needs the owner's proofreading. Only one room exists, so pipes between rooms wait for step 3. Evidence: [phase-5.1](Docs/connected-lab/phase-5.1/).

### Phase 5.2 record (24 December 2026)

- **The opening.** After the character card, a new game now starts in the workshop. The player picks a result from three cards that play a short preview: salt (crystal dish), pure water (heater and cooler) or a big crystal. The tank and filter already stand there. Every other table is free to add from the plan board, so no choice closes anything. The lab upstairs and its first bench are unchanged and wait at the top of the stairs. Existing saves are not moved. The lab's hatch shows once the workshop has been seen or the first crystals have grown.
- **New tables.** `Workshop.Kind` gained `Heater`, `Cooler` and `Seed`. Heating sends off only the water. A pipe to a cooler with its cold coil on collects it, otherwise the steam is lost. Only a heater fits a cooler, and a heater never takes a valve, so steam always has a way out. The crystal grows from salt the water cannot hold, up to 60 g.
- **The valve.** The first thing the player builds: a body, then a handle, on the way out of a tank, filter or cooler. It belongs to the table and moves with it. Without a valve the pipe runs evenly.
- **Too much, too little.** A jet above 18 g/s throws half the sand past the paper, and shakes a growing crystal so that it stops. A shut or weak valve leaves the crystal above the water. Weak brine takes salt back from the crystal. Each can be put right during the batch: turn the valve, filter again by flask, wait, or add another sample.
- **By hand.** `UI/WorkshopTable.cs` is now a close-up. Parts are dragged or tapped from the tray, and the valve and flame are turned. One drop can be dried on glass: pure water leaves nothing, clear brine leaves salt. A small particle view shows only while something changes. Drops sound faster with the flow and higher as the vessel fills.
- **Crystals.** The player can keep one from 1 g on, and it stands on the wall shelf (the newest five show). Left alone it grows while the game is closed, up to an hour's worth as for the rest of the lab. It turns out cloudy if it grew in sandy water.
- **Guidance.** `Workshop.Next` is read off the tables and never stored. The teacher leads to the first result, then suggests one other way.
- **Portraits.** The dialogue portraits from before Chapter 3 are back, from commit `108f269`. Elene and Lasha came later and are drawn in the same style. `PortraitBust.cs` and `CharacterArt.cs` had no other use and were removed.
- **Moved upstairs.** The teacher stood on the hatch. She now stands beside it, and the player arrives in front of it.
- **Checks.** `RunWorkshopOpening` (new, about 57 s) plays a new game from the card to a second setup. `RunWorkshop` (about 75 s) plays the 5.1 room, and `RunWorkshopRules` holds the rules of both phases in about a second. All passed. One earlier run found no button at the hatch in a new game. The cause was not established: it has not come back since the teacher and the arrival spot moved. Not rerun: `RunFirstProject` (the teacher and starting spot moved), `RunProduct` (its start was edited), `RunCast` and the other older suites.
- **Open.** Not tried on a phone or by a player, so the 10-15 minute pacing and the valve's feel are unknown. Sound was not listened to. New Georgian text needs the owner's proofreading. Tables are free until prices come in step 3. Evidence: [phase-5.2](Docs/connected-lab/phase-5.2/).

### Phase 5.3 record (24 December 2026)

- **Rooms.** The workshop is now a row of up to three rooms on one floor (`Workshop.Rooms`, `Progression/WorkshopRooms.cs`). The player walks between them through a doorway and the camera follows. Two different good results taken by hand open the hot room; the first cast holder on a sample tank opens the gas room. Shut doors say what opens them. Tables can be sent to any open room with what they hold. The molding bench and the gas bench stay in their own rooms. A heater in the hot room boils twice as fast.
- **Carrying, then pipes.** A flask of liquid carried from one room and poured out in another opens that wall for pipes. All rooms share one grid, so a pipe finds its way through the wall by the same rules as before. The plan board shows one room at a time, and a picked port stays picked when switching.
- **Shaping.** Water goes into the bowl by flask or pipe. The player adds plaster until it is like cream, stirs in circles, pours it into the form, waits 20 seconds (15 since 5.4) and opens it. Too thin, too thick, lumpy and too early each fail in their own way; plaster is free. Salt water sets it up to twice as fast. The first form is a bottle holder that raises a tank from three samples to five. After that a star form sells for 8 coins, so the workshop has its own income.
- **Reaction.** Vinegar drips onto chalk through a tap the player turns, and the gas is caught in a jar standing in water. Too quick and it foams over. Without water the gas gets away. Salt water keeps more of it. A full jar goes to the shelf and is used on a candle (it goes out) or on limewater (it turns white). The amounts per gram are close to the real ones; the time is not.
- **Coins.** The first table of each kind is free and a second costs 30 to 100. It stays bought when put away. A bigger flask costs 60.
- **Saves.** The loader no longer resets the lab on another version number. It keeps the lab, fills in what is missing and leaves the file as it was beside it (`save_lab<version>_backup.json`). A second table from before prices stays the player's.
- **Checks.** `RunWorkshopRules` now includes the rooms and both benches. `RunWorkshopRooms` (new, under a minute) plays both rooms with a purchase, a pipe through the wall and a relaunch. `RunWorkshopOpening` and `RunWorkshop` still pass with the new rooms. All four passed. Not rerun: the older suites, as the owner asked.
- **Open.** Not tried on a phone or by a player. Prices, the 20-second wait and the pace of sessions 2 to 5 are first guesses (some changed in 5.4). Sound was not listened to. New Georgian text needs the owner's proofreading. Jars of gas had only the two tests until the 5.4 testing stand. Evidence: [phase-5.3](Docs/connected-lab/phase-5.3/).

### Phase 5.4 record (24 December 2026)

- **Testing stand.** Made once from a cast holder and a jar of gas, after the gas was tried on the candle or limewater (`UI/WorkshopStand.cs`, rules at the end of `WorkshopRooms.cs`). It has two tubes. The player fills each with limewater, plain water, vinegar or clear liquid from the flask, drips cabbage juice into both, and bubbles gas into either. A jar gives three doses.
- **Five findings.** One gas with two answers; vinegar red and limewater green; gas makes water sour; more gas clears white limewater again; salt water takes up less gas. A finding counts only when the tubes differ in one thing, and the bench says so when they differ in more.
- **Reason to keep both benches.** A third form casts two plaster plates. A plate records a finding for 15 coins, once each, and hangs on the gas room wall. More gas needs more jars.
- **Pacing changes.** Salt dries in the dish at 2.5 g/s (was 1.67), plaster hardens in 15 s (was 20), and a star pays 12 coins (was 8). While the first line runs, the hint now offers the valve to build. The crystal's growing speed is unchanged.
- **Pacing, measured by script.** `RunWorkshopPacing` plays all six sessions for three first choices in three layouts (nine runs, no Play mode). First result after 39-63 s, longest wait 36 s, walking 19-21% and waiting 20-25% of the time, first comparison after about 5 min, all five findings after about 10 min. This player knows every step and never fails, so real play is slower. Hand times are estimates, and the pass limits were chosen here. The old timings were not run through it. [Table](Docs/connected-lab/phase-5.4/pacing.txt).
- **Checks.** `RunWorkshopRules` now covers the stand, and `RunWorkshopStand` (new, about 26 s) plays it through a relaunch. Those, `RunWorkshopPacing`, `RunWorkshopOpening`, `RunWorkshopRooms` and `RunWorkshop` all passed. The older first bench, first project and cast suites have not been run since before 5.2.
- **Open.** Not tried on a phone or by a player. Sound was not listened to. New Georgian text needs the owner's proofreading. After the fifth finding the workshop suggests nothing further. Evidence: [phase-5.4](Docs/connected-lab/phase-5.4/).

**Making plaster plates.** Build the testing stand first: plan board, "+ მაგიდა", "საცდელი სადგამი", for one cast holder and one jar of gas. At the molding bench ("ჩამოსასხმელი") tap "ფირფიტები"; the chosen form's button is green and the box shows two rectangles. Pour in a full 100 g flask, add plaster 4 times (3 is too thin, 5 still works, 6 is too thick), stir about 4 turns, pour it into the form, wait and open it. Each casting gives 2 plates. "აღბეჭდვა" on the stand uses one per finding.

### Next after Chapter 5

1. **Make the plates easier to find. Done.** The owner had to ask how to make them (24 December 2026). Each form now has its own button in place of one that cycled, the chosen one is green, and the teacher points at "ფირფიტები" when a first plate is needed. The plate button still appears only after the stand is built. `RunWorkshopRules`, `RunWorkshopPacing`, `RunWorkshopStand` and `RunWorkshopRooms` passed with it.
2. **Phone playtest** by the plan below. No APK has been built for Chapter 5; build one only when the owner asks.
3. **Georgian proofreading** of the text new in Chapter 5.
4. **Older checks.** Run the first bench, first project and cast suites, last run before 5.2.
5. **After the fifth finding** the workshop has nothing new to suggest. Decide what comes next once the playtest shows where players stop.

### Playtest plan

| Check | Watch for | Learn from the result |
|---|---|---|
| **Fresh 10–15 minutes on a phone** | Without coaching, the player picks by preview, makes a connection, notices a flow problem, recovers, and tries a second setup. Record time to first purposeful action, first useful result, first voluntary reconnection and first natural stop. | If they stop after one result, see whether they missed the alternatives, could not make the connection, or saw no reason to try it. |
| **Chemistry through play** | After filtering, ask what they expect heating a clear-looking sample to reveal. Let them adjust an over-diluted batch or intentionally repeat an earlier result. | Can they predict or reproduce a change in their own words and actions? |
| **Stop, return and grow** | At the natural stop, ask what they want to do next. On return, see if they find that work. Later, watch whether they install a pipe on a route they actually used, and use the final invention for a new experiment. | Distinguish interest in an unfinished project from following the next prompt. Note where the player runs out of useful choices. |
| **Phone, feedback and saves** | Check touch targets, readable pipes and equipment, Georgian text and cues with sound muted. Resume during a batch, after moving a connected table and while a crystal grows. Check a pre-Chapter-5 save as well as a fresh one. | Separate device, interaction and save problems from progression problems. Use scripted checks to verify behavior and observed play to assess whether the game holds interest. |

**Milestone acceptance.** A newcomer can choose a favorite setup during the opening, then build something they could not make in the starter room within the five-to-seven-session stretch. Their layout and first room connection reflect choices they made themselves. An actual Android playtest and Georgian proofreading are still open.

### Reference games and design takeaways

- **Potion Craft.** Grinding and stirring affect the brewing process, and different ingredients change the route to an effect. Give each Qimia table an action that visibly affects the result. Use a common touch and material system so adding a bench does not require rebuilding common controls. [Developer overview](https://store.steampowered.com/app/1210320/Potion_Craft_Alchemist_Simulator/) · [Ingredient authoring devlog](https://store.steampowered.com/news/app/1210320/view/3683420840238759928)
- **PlateUp! and Opus Magnum.** PlateUp! combines hands-on work with appliances that the player can arrange and connect a few at a time. Opus Magnum supports several valid machine layouts with different tradeoffs. Give Qimia a first useful connection early, then enough freedom to find a route the player prefers. Keep hands-on experiments central. [PlateUp!](https://store.steampowered.com/app/1599600/PlateUp/) · [Opus Magnum](https://www.zachtronics.com/opus-magnum/)
- **Factorio and shapez 2.** Factorio's developers describe unlocking early technologies through relevant player actions. The shapez 2 developers describe revising milestones after disconnected goals made players tear down old lines. Let each new capability build on work the player has already done, and give old benches another job as the lab expands. [Factorio research design](https://factorio.com/blog/post/fff-376) · [shapez 2 progression devlog](https://store.steampowered.com/news/posts/?enddate=1709825440&feed=steam_community_announcements)
- **Stardew Valley and the tycoon references.** The owner's sprinkler example is the pattern for a pipe upgrade. Let players feel a short repeated task before giving them a tool that takes it over. Hotel Empire Tycoon and Idle Supermarket Tycoon are comparable examples of making growth visible through new facilities and departments. Apply that to distinct lab rooms and keep the pacing tied to player projects. [Hotel Empire Tycoon](https://codigames.com/game/hotel-empire-tycoon/) · [Idle Supermarket Tycoon](https://play.google.com/store/apps/details?id=com.codigames.market.idle.tycoon)

## Chapter 4 — Make things, watch them grow, change the school

This chapter records the current playable baseline. Its opening, targets and build notes describe that version.

**Why.** The owner found that the game holds a player for about five minutes, leaves them lost once the tube is connected, gives little reason to come back and has too simple a map. Almost everything was salt, guidance ended at the first crystals, and nothing happened while the app was closed.

**Decisions.** Players aged 13–16. The main activity is mixing real substances into products to use, give or sell. Very little text, no quizzes, no failing: every mix shows something real. The teacher's portrait, a camera move and a pointing hand lead the first product on every bench. The world shows what is next, and the "ჩემი გეგმა" button goes. Things grow in real time (minutes, hours, overnight). Three small daily requests and one weekly, no streaks, nothing spoils. Two floors with about ten rooms, opened gradually. Rewards: school changes, clothes, lab decoration, friendships. The character is made at the very start. A phone alert only if the player agrees, one a day at most. Sessions of 10–15 minutes, later 20–30.

**The loop.** Collect what grew → make two or three products → give, sell or use them → see something change → start something growing.

| Phase | Content |
|---|---|
| 4.1 The new beginning | **Built.** Character card, the guide, the product bench and bath bomb to the first sale, then salt as the second bench |
| 4.2 Never lost | **Built.** Guided first use of every existing bench and upgrade, the tube first. `PlanNote` is gone; `SaltLead` decides what glows. An arrow after about 8 idle seconds. Something useful always glows |
| 4.3 More to make | **Built.** Colour paper, soap, foam and chalk. Free mixing with `Mixing`'s reactions. Ingredients from the storeroom, greenhouse and Ketevan |
| 4.4 Reasons to return | **Built.** A real-time growing shelf, the salt line while closed, daily and weekly requests, the optional alert. A clock turned back removes nothing |
| 4.5 Second floor | **Built.** Stairs in the hall. Upstairs: corridor, exhibition, chemistry classroom, art room, washroom |
| 4.6 Rewards you can see | **Built.** Dye, big crystals, copper charms, school changes, story moments |
| 4.7 Pacing | **Built.** Prices, guidance and order tuned with a simulated week. A real new player is still open |

**Pacing targets** (ours, not industry standards): first action within 30 s of the character card, first bomb fizzing in 2–3 minutes, first sale under 5, longest wait under 20 s.

### Phase 4.1 record (23 December 2026)

- **Character first.** `ConnectedLab.Prepare` no longer completes a new profile, so `ProductTable` opens the ID card before anything else. The coat colour picked there is the coat worn. The white coat stays in the wardrobe. A standing mirror reopens the card. Finished profiles are untouched.
- **The product bench.** `SaltProducts` holds the rules and `ProductBench` the close-up. Soda and dry citric acid go into a bowl, then a colour, then the press makes two bombs: one to try in water, one to sell. Two scoops of soda to one of acid fizz best. Water in the bowl fizzes it away at once, with a result and no loss. A bomb with one powder dissolves quietly and says what is missing. Reaction and dry-mixing advice: [RSC, making bath bombs](https://edu.rsc.org/primary-science/making-bath-bombs/4011691.article). The scoop ratio is simplified.
- **Money.** The first bomb pays 10, a plain one 3 and one with 20 g of the player's own salt 7. Bath salt counts as packed in the salt's books, so it also opens the school.
- **The guide.** `Guide` shows the portrait, one sentence and a repeating hand. `SaltProducts.Next` is read off the bench and never stored, so a mistake or a relaunch returns to the useful step. It is reusable for 4.2.
- **Salt second.** After the first sale the teacher says Mariam wants the next one with bath salt, and `FirstProject` goes on as before. When the player has 20 g the product bench glows again.
- **The room.** The bench stands beside the start and works from both sides. The sofa and the two left shelf places moved. The third shelf place is now the mirror's; a shelf saved there moves to the second place.
- **The teacher's portrait** now has short grey hair, a white top and no glasses or bun, as her walking sprite does. Replaced in 5.2 by the portrait from before Chapter 3, which has the bun and glasses.
- **Checks.** `RunProduct` (new) plays the card, every step with a kill and relaunch, a miss, an early fizz, the first sale, the salt's introduction, the mirror, a salted bomb and a copy of a real older save. `RunProduct`, `RunFirstProject`, `RunFirstSession` and `RunLab` passed with no console errors. `Greeted()` in the older checks now skips the card and the first bomb. The school, rooms, garden, ink, show, travel, cast and frames checks were not rerun.
- **Open.** No real new player has tried it, and the times above come from a script that does not read. New Georgian text needs the owner's proofreading. The guide's words appear in the bench and the room; the salt benches still use the older line of text until 4.2. Evidence: [phase-4.1](Docs/connected-lab/phase-4.1/).

### Phase 4.2 record (23 December 2026)

- **One rule for what is next.** `SaltLead.Next` reads the save and always names a place and a sentence: what is in the player's hands or a drawer, then ready results, people, shopping, salt, the daily things, bed, and at last another bomb. Nothing is stored. Out at school the player's own room comes first, then the rest of the school, then home. `SaltPlan`, `PlanNote` and the pinned plan (Phase 2.2) are deleted; old saves ignore the field.
- **How it shows.** `Pointer` sets `Missions.Guide`, so the place glows, or the door towards it. After 8 quiet seconds an arrow stands over it and the teacher says why, once per new thing. It is silent during the first bomb, the first project, windows and dialogues.
- **The tube.** It is asked for before the beaker, then the empty place at its end leads to the crystal bench, the dish leads back to the filter, and the water arriving leads to the crystals. The help ends when salt that came through the tube has been taken.
- **Other first uses.** `SaltLab.known` keeps one bit each for tube, fan, tank, packer and big crystal. The lamp is guided until it has shone, the inks until the first match at school and the first at home. The packer and the workshops get a hand on their main button. The big crystal's first brine asks for the tube to come off and go back on.
- **People.** Nika, Giorgi, Ana and Mariam show a small picture of what they want beside the "?" or "!".
- **Checks.** `RunLead` (new) plays the rules by only doing what glows: both first ideas lead to every upgrade, room, workshop and school request in about 100 steps. The filter table then shows the tube's guidance live, and six school rooms each have something lit. `RunLead`, `RunInk`, `RunRequest`, `RunShow`, `RunResume`, `RunFirstProject`, `RunProduct`, `RunFirstSession`, `RunLab`, `RunSchool`, `RunFrames`, `RunGarden` and `RunSchoolDay` passed with no console errors. `RunLead` failed once in the seven runs counted from its first pass, waiting for the "the water arrived by itself" line; the cause was not found, and the check now prints what it saw. Not rerun: rooms, line, cast and travel.
- **Open.** No real new player has tried it. New Georgian text needs the owner's proofreading. The lamp, ink, packer and workshop guidance was run by the older checks but not judged by eye. Evidence: [phase-4.2](Docs/connected-lab/phase-4.2/).

### Phase 4.3 record (23 December 2026)

- **Four products on the product bench.** Colour paper (test it in lemon, soda, water or soapy water), soap (goggles and gloves first, then it hardens), a foam fountain that uses a bar of that soap, and coloured chalk (draws on a blackboard). Each is guided from the first part to its use and first sale. "Something else" in the tray changes the product; unfinished work and leftovers wait.
- **Rules.** `Progression/SaltMakes.cs`, saved as `SaltLab.makes` (older saves load with it empty). The bench's half is `UI/ProductBenchMakes.cs`. Parts go in in any order, and a set of ingredients is spent only when the thing is made.
- **Ingredients.** Greenhouse: 2 cabbage sets a day. Storeroom crates: 1 fountain set a day, with the rock salt. Ketevan: soap set 6 coins, chalk set 4 (after soap is known). `SaltLead` has two new places, `Ketevan` and `Crates`.
- **Free mixing.** The old `MixBenchUI` opens from the same tray. In the connected lab a find pays 3 coins, repeats nothing, there are no orders, new jars come with 2 uses, and the burner comes after 12 finds. Empty jars are refilled by Ketevan for 8 coins, and some daily at the crates and greenhouse. The book has a new page for pairs that only stand there.
- **Science.** Recipes were compared with search summaries of RSC (cabbage indicator, soap), ACS and University of Utah (chalk) and Science Buddies / Scientific American (peroxide, yeast, soap) material; the full pages were not opened. Simplified: soap hardens in 90 s of lab time (weeks in reality), and nothing says that home-made soap needs a pH check before use on skin.
- **Checks.** Passed: `RunMakes`, `RunMixing` (both new), `RunLead` (extended: the glow alone leads to all four and to free mixing), `RunProduct`, `RunSchool`; 0 console errors. Not rerun: lab half, rooms, ink, request, show, resume, frames, garden.
- **Open.** Soap uses lab time, so it stops while the app is closed until Phase 4.4. Drawing on the board is a ready picture, not the player's own lines. Products do not change the school yet (4.6). Prices are guesses until 4.7. New Georgian text needs the owner's proofreading. Evidence: [phase-4.3](Docs/connected-lab/phase-4.3/).

### Phase 4.4 record (23 December 2026)

- **Growing shelf.** Right of the plan stand, from the first sold jar. Three glasses, each unlocked by the one before: salt snowflake (5 minutes, 10 g salt, sells for 6), soda stalactite (3 hours, 14), crystal egg (8 hours, 20 g, 30). A finished one waits forever and shows a green tick across the room. Rules `Progression/SaltGrow.cs` (`SaltLab.grow`), room and window `World/GrowShelf.cs`. The decoration place that stood there moved under the mirror; saves keep their item.
- **Time.** `SaltLabRoom.Look` counts real seconds since the last look. Everything counts down, nothing is compared with a date, so a clock turned back is simply no time. After more than 30 s it calls `SaltLab.Away`: the salt line runs as if the player had stayed (at most an hour, which fills everything) and soap hardens. The battery and ink strips wait, so nothing wears out. The label over the dishes says what dried "without you".
- **Requests.** `Progression/SaltAsks.cs`, board `UI/AskBoard.cs` in the hall. Three a day and one a week, only for things made before, shown over people's heads and handed over in their talk. A big one can be handed over in parts. Begun or weekly ones stay until done. New ones need a new date and 4 real hours, so moving the clock does not pay twice. `SaltLead` has new places `Grow`, `Luka`, `Notices`.
- **Phone alert.** `Progression/PhoneAlert.cs`, asked once after the first thing is left growing, also in settings. At most one in 24 hours, never between 21:00 and 9:00. **It needs `com.unity.mobile.notifications` 2.5.0: commit that line of `Packages/manifest.json` and its block in `packages-lock.json` with this phase, separately from the local-only lines in those files.**
- **Science.** Compared with search summaries (Ontario Science Centre and ORAU snowflakes, Steve Spangler and US National Park Service stalactites, museum egg geodes); full pages were not opened. Real ones take from a night to several days. Salt only looks like a snowflake because it covers a wire one, so the wire is drawn. Most sources prefer alum for the egg; a museum handout uses table salt.
- **Checks.** Passed: `RunReturn` (new: 10 minutes, 4 hours, 3 days, clock back a day, in the rules and in the running game), `RunLead` (extended), lab half, school half, `RunMakes`, stop and resume; the phone's scripts compile. Not rerun: rooms, ink, request, show, frames, garden, mixing, product.
- **Open.** The alert has never rung on a real phone. Times and prices are guesses until 4.7. New Georgian text needs the owner's proofreading. Evidence: [phase-4.4](Docs/connected-lab/phase-4.4/).

### Phase 4.5 record (23 December 2026)

- **Map.** Stairs stand where the hall's exhibition door was. Upstairs: a corridor (`SaltRooms.Upstairs`), the exhibition, classroom, art room and washroom. `SchoolLayout.Doors(room)` lists each room's doors and `Toward(from, to)` gives the next room on the way; arrivals, the glow (`Pointer`) and the walk home all use them. New rooms are `AreaDef.Connected`, so the old school game keeps its map.
- **Opening.** Corridor and exhibition are open at once. Colour paper opens the art room, soap the washroom, chalk the classroom, each once made, used and sold (`SaltMakes.Taught`), so older saves open what they have earned. A shut door shows its product.
- **Activities.** `Progression/SaltRooms.cs` (`SaltLab.rooms`), rooms `World/LabUpstairs.cs`. First use is free and pays 20; later ones spend one product and pay 10 once a lab day. Nothing is spent before a drawing is kept or soap goes in.
  - Art room, Elene: clear liquids colour cabbage paper (lemon pink, baking soda blue, washing soda green). The last three pictures hang on the wall. `UI/DrawBoard.cs`.
  - Washroom, Lasha: hold to blow a bubble and let go before it bursts; sugar makes bigger ones. The mirrors come clean, bubbles stay in the room and the record is on the wall. `UI/BubbleBench.cs`.
  - Classroom, the teacher: chalk that draws both halves at once, and vinegar that fizzes it away. The drawing stays on the blackboard.
- **People.** Elene and Lasha are the first walking sprites recoloured (`LabUpstairs.Newcomer`). They do not take part in the daily requests.
- **Science.** From general knowledge, not looked up for this phase: cabbage pigment is pink in acid, blue near pH 8 to 9 and green near 10 to 11; chalk (CaCO3) gives CO2 with vinegar; a thinning soap film loses its colours before it bursts; sugar slows its drying. Sizes are shortened for play.
- **Checks.** Passed on the final code: `RunUpstairs` (rules and all rooms played), every door on foot both ways, returning player, never lost, reasons to return, more to make and the school half. The lab half passed before the last change to the glow. Screenshots viewed at 20:9 and 16:9.
- **Fixed on the way.** A trace of water under 0.01 g stayed in the funnel for ever, so the bench kept saying the water was running; it now drains fully. A request for something without ingredients glowed at the bench; it now glows at the greenhouse or Ketevan's shop (`SaltMakes.Source`). The never-lost rules run eight times, because requests are random, and allow rounding of the salt books (about 0.0003%) but not a jump in one turn.
- **Open.** The corridor and the greenhouse have nobody in them. The journal's map page is not reachable in this game, so it was left alone. New Georgian text needs the owner's proofreading. Not tried on a phone. Evidence: [phase-4.5](Docs/connected-lab/phase-4.5/).

### Phase 4.6 record (23 December 2026)

- **Friendship.** `Progression/SaltFriends.cs` (`SaltLab.friends`), world part `World/LabRewards.cs`. One gift a person a lab day (liked 2 hearts, anything else 1) and every finished request (2) open three short moments each, at 2, 5 and 9 hearts. Hearts are never lost. Eight people, 24 moments.
- **What moments give.** First ones: Ana the dye recipe, Giorgi copper charms, Ketevan the alum crystal, Luka the copper sulfate crystal. The others give decorations, two pairs of goggles, a hat, and Nika's lights upstairs. Everyone's third is their photo on the board in the lab.
- **Products.** Dye and Charm are two more `SaltMakes` kinds. The recipe brings the first set; later ones are sold by Ketevan (8 and 6 coins). One cloth dyes the player's own coat, one charm hangs in the lab window. Alum (12 h) and copper sulfate (20 h) are two more `SaltGrow` glasses on the lower board. The first of each stays in the lab.
- **School.** Dyed banners upstairs and in the yard, and a chalk drawing on the yard's wall. The first at each place pays 20, later ones only change the colour (`SaltRooms.Adorn`). The upstairs corridor is dim until Nika's second moment.
- **Clothes.** The mirror shows the dyed coat and what friends gave, under the photo. A second tap takes a thing off.
- **Older saves.** `Settle()` in `SaltMakes` and `SaltGrow` lengthens the saved lists. Add a kind only at the end of its enum.
- **Science looked up.** Alum fixes plant dyes such as madder ([RSC](https://edu.rsc.org/resources/natural-dyeing/1157.article)); marigold with alum gives yellow, also on cotton ([marigold guide](https://shepherdtextiles.squarespace.com/guides/marigold-extract)). Alum grows from a seed crystal, with copper sulfate as the harmful extension ([RSC](https://edu.rsc.org/resources/crystal-chemistry/4012517.article)); alum is an octahedron ([potassium alum](https://dmishin.github.io/crystals/potassium-alum.html)). Iron takes copper out of copper sulfate and the blue fades, goggles needed ([RSC teacher notes](https://edu.rsc.org/download?ac=513327)). Purple from logwood was dropped: the sources did not support it. Not confirmed: real growing times, and orange from madder and marigold together.
- **Checks.** `RunRewards` (`Assets/Editor/RewardChecks.cs`: rules, an older save, gifts, both benches, the big crystals, the school and the mirror) passed, and so did never lost (eight random runs reach everything new), more to make, reasons to return, second floor, every door on foot, returning player, school half and lab half. Four of these needed their scripts updated for the longer lists, the gift question and a longer first frame; no game code changed after the queue that passed the others. Screenshots viewed at 20:9 and 16:9. `RunLeadRules` runs the never-lost rules without Play mode in under a second.
- **Open.** Georgian text needs the owner's proofreading, the 24 moments most of all. Hearts, prices and growing times are guesses until 4.7. Not tried on a phone or by a new player. Evidence: [phase-4.6](Docs/connected-lab/phase-4.6/).

### Phase 4.7 record (23 December 2026)

- **How it was measured.** `RunPace` (`Assets/Editor/PaceChecks.cs`, no Play mode) plays 14 sessions with the game's own rules: 30 minutes, then 15 minutes twice a day, always doing what glows. The seconds a person needs for each task are guesses, so it compares prices and order. **It is not a real player, and no real new player has been watched yet.**
- **Faults it found, now fixed.** With the fan first, the glow asked for a salted bomb while plain ones still lay on the plate, and nothing moved for 8 to 13 sessions. With the tube first, the glow kept adding water to the first salt, so it never dried and the first jar sold at about 9 minutes. The packer kept too little loose salt for a salted bomb, and took the two jars Giorgi's ice needs.
- **Result in the model.** First session: 24 to 29 new things, longest gap 2:29 to 3:57, first jar sold at about 4 to 5½ minutes. Before: a gap of 5:52. The model puts the first bomb and its sale at 0:59, which is a guess.
- **Coins.** They grew to about 6,400 in a week with nothing to buy. A packed jar now pays 3 (was 6), a lantern 30 (45), a repeated exhibition 20 (30). Larger decorations and room colours cost more. Once the packer and both rooms are bought, the glow shows the decorations once. The model's player spends coins until about session 8; after that they still pile up (2,500 to 2,900 by session 14).
- **Friends.** Once a lab day the glow suggests a gift for whoever is nearest to their next story. A story decoration the player already bought pays its price in coins.
- **Two placement faults.** The first furniture spot blocked the sofa, so a player with a plant there could not sleep; it is now to the right of the sofa. The request board stood in front of the greenhouse door; it is now between the lab and greenhouse doors. Saves keep the spot's number, so old furniture moves with it.
- **Watching a new player.** `Progression/SaltPace.cs` writes down the play second of each new thing, in the save on the device only. In the Editor or a development build, press "DEV: დრო" at the bottom. Say nothing while they play, and note where they stop, what they press for nothing, and when they want to quit.
- **Checks.** Pacing passed ten times in a row and never lost: rules four times. Passed in Play mode: first session, first product, rewards, more to make, reasons to return, second floor, never lost, every door on foot, returning player, Ana's exhibition, lab half, school half and rooms part. Rooms part had old prices in its script. Ana's exhibition compared clocks, daily requests and play times that change by themselves, so `Apparatus` now leaves those out. Reasons to return stopped once at the opening character card and then passed twice; the cause was not found.
- **Open.** A real new player and a phone. Later sessions in the model often bring only 0 to 2 new things, so the second week needs new content rather than new prices. New Georgian text needs the owner's proofreading. Evidence: [phase-4.7](Docs/connected-lab/phase-4.7/).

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

#### Phase 2.1 — prepared (22 December 2026); the observation itself is still open

Nobody has played it yet, so nothing below says whether players want to return. Captures and trace: [trace](Docs/connected-lab/phase-2.1/trace.txt) · [after a pour](Docs/connected-lab/phase-2.1/poured.png) · [lamp trial](Docs/connected-lab/phase-2.1/lamp.png) · [after school](Docs/connected-lab/phase-2.1/school.png) · [morning](Docs/connected-lab/phase-2.1/morning.png). The captures come from the Editor; its red DEV button is not in the release APK.

**Scripted baseline.** `ConnectedLabChecks.RunResume` (`Chemistry Lab/Record stop and resume`, about 30 s) closes the game at four stops and lists every text and glow the player sees before and after. It passed. The salt, carried water, coins, clock, light and garden all came back. The reasons to continue came back less well:

| Closed when | What comes back | What the player no longer sees |
|---|---|---|
| The first pour is drying | The teacher, "the water is evaporating, watch the dish", and the arrow | Nothing. This is the best resume in the game. |
| Carrying salt water to Nika's lamp | The beaker in hand; the lamp and crystal bench glow | The teacher and her line "try the salt water at Nika's lamp". Nothing in words says what the water is for. |
| In the courtyard, one light made and one bed watered | The state, but the player reopens in the lab | Any sign of school. The shelf, crystal bench and lamp glow alike; the light, the bed that will grow and Mariam are not mentioned. |
| The morning after a night's drying | The dry dish and its ready sign | "30 g dried overnight", which shows once for under two seconds and never again. |

So Phase 2.2 should start with the school stop, which leaves the least behind, then the lamp trial.

**The build.** `Builds/Android/QimiaLab-phase2.1.apk`, the game before Phase 2.2, built 22 December 2026 23:09 (release, ARM64, 35 MB, no developer tools; it contains the courtyard garden). It was not installed or started on a phone. If the phone already has the game, use the lab door and „თავიდან" for a fresh start. The previous file is kept as `ChemistryLab-2026-12-07.apk`. Every earlier APK in that folder predates the reworks; do not test with them.

**Observer's sheet: stop and resume.** Use it after the Rework 5 playtest sheet, with the same player, phone and save. Do not help or name anything in the game.

1. Wait for the first natural stop: they put the phone down, say they are done, or sleep in the game. If none comes by 20 minutes, ask them to stop. Write down which it was, the time, and what was on the screen.
2. Before they close it, ask: "What are you in the middle of?" and "Is there anything you are looking forward to?" Write their exact words. Do not offer examples.
3. They close the app fully. Wait at least 10 minutes with something else; the next day is better.
4. Before opening it, ask: "What were you doing? What will you do first?"
5. They open it. Time until the first purposeful action. Is it what they said? Write down where they look and anything they search for.
6. Afterwards, tick what they brought up without being asked: salt drying · Nika's lamp · the plan on the board · Nika's lights · the garden · Ana's picture · something they want to buy · nothing.
7. Leave the phone with them if you can. Did they open it again without being asked?

Mark the answer to 2 and 4 as **a project I chose** (names a thing and what they will do with it), **a result I am waiting for** (names a thing, no plan) or **more content** ("see what else there is", or nothing). One line per player:

| Player, date | Stopped at (min, where) | Answer before closing | Answer before reopening | First action, seconds | Same as said? | Came back unasked? |
|---|---|---|---|---|---|---|
| | | | | | | |

**Moving on.** One player is enough to judge 2.2. If they name a project and find it alone, keep the pinned plan small. If they name one and cannot find it, fix the resume cue first. If they name nothing, the reason to return is missing and a pin will not supply it; look at the lamp and school offers before adding to the pin.

#### Phase 2.2 — built (23 December 2026); not tried on a phone or by a newcomer. The plan note was removed in Phase 4.2; the morning result stays

The owner chose to build this before the 2.1 phone test, so it rests on the scripted baseline and not on a player's words. Captures and trace: [lamp plan](Docs/connected-lab/phase-2.2/lamp.png) · [choosing](Docs/connected-lab/phase-2.2/choose.png) · [after school](Docs/connected-lab/phase-2.2/school.png) · [morning](Docs/connected-lab/phase-2.2/morning.png) · [trace](Docs/connected-lab/phase-2.2/trace.txt)

- **The plan.** A note under the coins holds one plan with its next action and place, in the lab and at school. Tapping it chooses, changes or removes the plan. Until one is pinned it is a small „ჩემი გეგმა" tab. It is absent while the teacher still leads.
- **What can be pinned.** Lighting the lamp, Nika's next light, flowers in the courtyard, and a picture with Ana. The last three appear after the first school visit. A light or bed already prepared today can be pinned too; its next step is tomorrow.
- **Always current.** Only the choice is saved (`SaltLab.plan`). `SaltPlan.Next` reads the step off the lab, so it stays true after a detour, a night or a relaunch. A finished plan says so for four seconds and clears itself. When the next step is at school, the lab's door glows.
- **The morning.** "30 g dried overnight" hangs over the dishes until the crystal bench is opened (`SaltLab.nightSalt`). If the packer has already taken the salt it stays for the first two minutes of the day. A night that made nothing shows nothing.
- **Unchanged.** The game clock, mid-day saves, and reopening in the lab after closing at school. Older saves load with no plan.
- **Checks.** `RunResume` passed (34 s): the plan's rules, pinning through the note, the four stops with relaunches, and a finished plan not coming back. No other suite was run, though `FirstProject`, `SaltBench` and the lab door's glow were touched.
- **Still open.** Nobody is told to pin a plan; watch whether a newcomer finds the tab. Buying something from the board cannot be pinned. On a 16:9 screen the note covers part of the right wall. The Georgian needs a proofread.
- **For the 2.1 sheet.** Test `Builds/Android/ChemistryLab.apk` (it also has Phase 2.3) and add to step 6: did they pin a plan, and did they read it after reopening? `QimiaLab-phase2.1.apk` is the game without the note and Mariam's request, for a comparison with another player.

#### Phase 2.3 — valve request built (23 December 2026); not tried on a phone or by a newcomer

The ink request is left for Phase 2.4, once its bench trial is ready. Captures and trace: [offer](Docs/connected-lab/phase-2.3/request-offer.png) · [reward](Docs/connected-lab/phase-2.3/request-reward.png) · [overflow](Docs/connected-lab/phase-2.3/valve-over.png) · [set right](Docs/connected-lab/phase-2.3/valve-done.png) · [empty tank slot](Docs/connected-lab/phase-2.3/request-slot.png) · [board](Docs/connected-lab/phase-2.3/request-board.png) · [courtyard](Docs/connected-lab/phase-2.3/request-yard.png) · [trace](Docs/connected-lab/phase-2.3/trace.txt)

- **Wanting the tank.** After two portions poured by hand and the first choice at the board, a faint tank stands over the filter, in the room and at the bench: "place for a tank: one filling, three portions". The board's tank sheet also points to Mariam once school is open.
- **Mariam's barrel.** It runs over in the courtyard while the player does not have the tank. She explains it once, then one card shows the task and the reward, each with its own picture, heading and colour. "Later" costs nothing. The same card comes back from her or the barrel, and she still talks about the garden.
- **The puzzle.** Slide the float along its rod and let the water in. The float must sink a little before it shuts the valve, so a float set at the mark stops the water above it. Set right, a bucket takes water out and the valve refills the barrel alone. That is what the tank does at the filter.
- **The reward.** The whole tank, for no coins, handed over on the completion card. Accepting pins the request as the plan if none is pinned; the plan then leads to the barrel, to Mariam and to the filter, and ends when the tank stands.
- **One tank only.** `SaltValve.stage` saves offered, accepted, complete and claimed. Buying the tank for 50 withdraws the request. If the work is done but the reward not collected, the board gives the same tank free, which counts as the claim. Players who already own a tank never see the request.
- **Science.** The float valve is simplified: it shuts at a fixed depth, and the flow slows as it closes.
- **Code.** `Progression/SaltValve.cs` (rules), `UI/ValveBench.cs` (close-up), `CompletionCard.Request` (the card, ready for the next request), the barrel in `LabGarden`.
- **Checks.** `RunRequest` (new, 42 s) passed: the rules above, "Later", relaunches when offered, accepted, complete and claimed, a wrong try, and the tank placed and filled. Not run: `RunGarden`, `RunSchool`, `RunFirstSession` and `RunLab`, although the courtyard, the board and the filter bench changed; `RunResume` was not repeated after this phase.
- **Still open.** Does a free tank make the 50-coin one pointless, or should a small cost remain? Do players notice Mariam before they buy it? The barrel's close-up uses the indoor backdrop. The Georgian needs a proofread.
- **Building from Unity MCP.** `EditorApplication.delayCall` does not run while the Editor is in the background. Start `BuildChemistryLab.RunAndroid` from `EditorApplication.update` and check that `bee_backend` appears.

#### Phase 2.4 — ink bench built (23 December 2026); not tried on a phone or by a newcomer

Captures and trace: [offer](Docs/connected-lab/phase-2.4/offer.png) · [two dots](Docs/connected-lab/phase-2.4/dots.png) · [comparison](Docs/connected-lab/phase-2.4/compare.png) · [too late](Docs/connected-lab/phase-2.4/smeared.png) · [reward](Docs/connected-lab/phase-2.4/reward.png) · [display](Docs/connected-lab/phase-2.4/display.png) · [strip forgotten at home](Docs/connected-lab/phase-2.4/late.png) · [second request](Docs/connected-lab/phase-2.4/second.png) · [lift](Docs/connected-lab/phase-2.4/lift.png) · [lab](Docs/connected-lab/phase-2.4/room.png) · [plans](Docs/connected-lab/phase-2.4/plans.png) · [trace](Docs/connected-lab/phase-2.4/trace.txt)

- **First request.** After her first picture Ana needs its title, and two bottles look equally black. The trial is on the reading desk in her room, with nothing to bring. The reward is an ink bench for the lab. It uses the card of Phase 2.3: "Later", a reminder, one claim.
- **The comparison.** Dot two inks on a strip, stand it in water and take it out when the water reaches the mark, about 6 seconds at school. Too early, the strip can go back in. Too late, the colours have run and a new strip is free. Thin lines join the reference's bands to the strip, so height tells as much as colour. A wrong answer costs nothing.
- **At home.** The bench stands to the right of the lamp corner (moved back in Phase 2.5). Its paper takes 25 seconds and climbs on the lab's time while the player does something else, at school or asleep too. A sign over the table says ready or too late. Later sets have three inks and room for two dots, so the player chooses which to compare and can find the third by elimination.
- **Second request.** Once a strip has been matched at home, Ana asks for one more and gives the lift. Mounted on the bench, it takes the strip out at the mark, even at night. Dotting, choosing and comparing stay with the player.
- **After that.** Six sets repeat with other answers. Each match hangs a strip on Ana's display, which shows the last three. Repeats pay no coins by themselves; Phase 2.5 gives them a use.
- **Plan and save.** "Ana's inks" can be pinned; its next step also says when the strip at home is ready or spoiled. The strip in the water, both requests, the lift and the matches are saved, and the picture is always drawn from the saved height. A strip left at the school desk is not kept.
- **Science.** Water climbs with the square root of time. The pigments, their colours and how far each climbs are simplified, and a match is evidence only within the set.
- **Code.** `Progression/SaltInk.cs` (rules and sets), `UI/InkBench.cs` (close-up), `World/LabInks.cs` (Ana's side, and `InkTable` at home).
- **Checks.** `RunInk` (new, 64 s) passed: the rules above, both requests with a relaunch between their stages, early, late and good strips, a relaunch with a strip in the water, a night with and without the lift, and an older save. Not run: `RunSchool`, `RunFirstSession`, `RunRequest` and `RunLab`, although Ana's talk and the lab room changed.
- **No APK.** `Builds/Android/ChemistryLab.apk` ends at Phase 2.3. The owner wants builds only on request.
- **Still open.** The roadmap wanted the manual comparison proven readable before the lift and the home bench; all three are here together, so ask a newcomer when they would take the strip out. Is 25 seconds long enough to miss, or just a wait? Do players want another set without coins? The Georgian needs a proofread.

#### Phase 2.5 — shared exhibition built (23 December 2026); the watched playtest is still open

Captures and trace: [offer](Docs/connected-lab/phase-2.5/offer.png) · [taken on](Docs/connected-lab/phase-2.5/empty.png) · [one part left](Docs/connected-lab/phase-2.5/left.png) · [ready](Docs/connected-lab/phase-2.5/ready.png) · [open](Docs/connected-lab/phase-2.5/open.png) · [lab at 16:9](Docs/connected-lab/phase-2.5/lab-16x9.png) · [returning player](Docs/connected-lab/phase-2.5/returning.png) · [the same at 16:9](Docs/connected-lab/phase-2.5/returning-16x9.png) · [trace](Docs/connected-lab/phase-2.5/trace.txt)

- **Ana's exhibition.** After both ink requests Ana wants to light up her wall. It needs one new salt picture (a jar and a flower, from the greenhouse or the courtyard beds), one new ink strip from the home bench and one new light from Nika's table. The three can be made in any order. No packer, tank or timer was tied to the ink bench.
- **Nothing is delivered twice.** `SaltShow` counts what was made since the player agreed. A picture or a light made earlier the same day counts, because Ana paints once a day.
- **The result.** The new picture, the last three strips and the new light share the wall, with flags and a warm glow, until the next exhibition is taken on. The first pays 60 coins, later ones 30, at most one a lab day. This gives further ink sets a use.
- **Something to do while a strip climbs.** The pinned plan sends the player for the light and the picture while the strip is in the water, and back when it is ready.
- **Costs reviewed, none changed.** A day at school brings at most 30 coins for a picture and a light, or 60 with an exhibition. The later prices run from 30 to 60, and rooms cost 120 and 240. Only a playtest can say whether that is too generous.
- **Layout fixed.** The ink table of Phase 2.4 stood where a player's own furniture can stand (cozy place 6.6, -3.1). It moved to (6.3, -1.1). In the returning player's lab an aquarium is there, and the table can still be reached, although the aquarium hides part of the player.
- **Cards.** A task with more than two lines gets a taller card.
- **16:9 captured for the first time.** The plan note stays clear of the lab door. The movement pad covers the sofa or the shelf at the left, as before.
- **Checks.** `RunShow` (new, 56 s) passed: the rules above, the whole exhibition with a relaunch in the middle and after opening, and all of `RunReturning` (salt line, packer and shelf walked, the old save equal to the letter twice). Not run: `RunSchool`, `RunFirstSession`, `RunResume`, `RunRequest`, `RunInk` after the table moved, and `RunLab`.
- **Still open, and it needs people.** Watch a newcomer stop and resume on a fresh profile: what changed, what do they want next, did they choose to come back? Is the way to the exhibition too long? It takes a picture and three matched strips. Would players rather choose what hangs? The Georgian needs a proofread. The APK still ends at Phase 2.3.

Keep rewards and readiness tied to work the player did in the world. Keep the sample, lamp trial or its result playable in the same session. The reason to return is the next idea the player can picture. Use actual voluntary return and observed play as evidence when available.

## Chapter 3 — Flat 2D pixel art for Qimia Lab

**Approved visual reference** — Match the level of detail, scale and readability of actual Stardew Valley gameplay screenshots. The world should read as a flat 2D tile map with compact pixel sprites. Draw original Qimia Lab students, teacher, lab tables, props and interface art using that visual vocabulary. The earlier concept boards are retired as art references.

### Actual Stardew Valley screenshots

![Official Stardew Valley gameplay screenshot for 2D tile and sprite scale](https://www.stardewvalley.net/wp-content/uploads/2016/02/StardewValley_4_1-1024x576.png)

![Official Stardew Valley gameplay screenshot for character and prop proportions](https://www.stardewvalley.net/wp-content/uploads/2018/12/1_1screenshot15.png)

Look at these at gameplay size. Pay attention to how much detail fits into a walking character, how furniture reads in silhouette, and how the character and floor tiles share a consistent pixel scale. Use the interior reference for walls and furniture placement, and the inventory view for simple panel framing and item slots. [Official ConcernedApe press gallery](https://www.stardewvalley.net/press/#images) · [Farmhouse interiors](https://stardewvalleywiki.com/Farmhouse) · [Inventory screen](https://stardewvalleywiki.com/Inventory#Inventory_Screen)

### Rules for sprite and UI work

- **Characters, decided later.** Walking characters are the game's very first sprites at 8 PPU. This overrides the character scale below.
- **World and characters.** Use a straight-on, top-down 2D tile view with simple visible furniture fronts. Draw compact walking sprites with a clear head, outfit and feet, using a few flat shades and clean edges. Establish a shared pixel scale using one Qimia Lab student beside a door and workbench. Keep the game's original character identities, outfits and silhouettes. Match portrait colors and features to the walking sprites.
- **Lab and tables.** Keep the compact room and the visible filter → crystal dish → packer route. Give each machine a recognizable silhouette and draw its tube, chute and moving material on separate layers. Check feet, prop pivots, wall bounds and foreground overlap in the live scene. Scale doors, tables, carried objects and interaction points together if character proportions change.
- **Bench backgrounds.** Use one quiet, flat color behind the active apparatus by default, such as muted sage or slate. A simple worktop edge can ground the bench. Choose the background color after checking the glass outline, clear liquid, pale crystals, ink bands, slot highlights and blueprint. Each should remain distinct at phone size. Keep detailed shelves, plants and patterned textures out of the working area.
- **Pixel UI.** Use stepped pixel edges, simple inner outlines, flat fills and a few pixel icons or corner details. Apply the framing to bench screens, tutorial prompts, dialogue, rewards and notebook panels. Keep Georgian text crisp inside the panels. Check the visible difference between normal, pressed, selected and unavailable controls, as well as touch areas and safe insets.

### Production phases

| Phase | Work | Review in Unity |
|---|---|---|
| **3.1 · Set the pixel scale** | Mock up one student facing front, side and back beside the existing door and filter bench. Choose a sprite grid, a few material colors, foot pivots and a simple outline treatment. View the result beside the official references. | The student and equipment look consistent at actual game zoom. The student is easy to recognize from each direction. |
| **3.2 · Fit the compact lab** | Redraw the filter, dish, packer and shelf as one set. Align their height and placement with the test character. Keep the bench approach clear and the physical route between machines visible. | Walk the room, carry liquid and watch a batch get packed. Check for sprites crossing walls or covering interaction targets. |
| **3.3 · Redraw the cast** | Produce the player and teacher animation sheets and portraits. Preserve existing appearance options and matched pivots, then extend the agreed style to classmates. | Compare walking, standing, carrying and dialogue portraits at phone size. Check for sprite jitter and layering problems. |
| **3.4 · Simplify bench backgrounds and pixel-frame the UI** | First apply a plain backdrop to filtration and verify apparatus contrast. Carry the treatment into the crystal, lamp and ink screens. Build shared pixel-framed trays, dialogue boxes, tutorial prompts and reward cards. | The glass and moving material are clear immediately. The next action, task icon and reward icon stay readable on a phone. |
| **3.5 · Extend the style and verify travel** | Apply the agreed sprite and UI rules to the hall, courtyard, greenhouse and expanded lab. Capture a fresh opening and a returning-player route. | Check room edges, door transitions, object scale and UI at mobile and desktop aspect ratios. |

#### Phase 3.1 — mock-up built and approved by the owner (23 December 2026)

- **What exists.** One student from the front, side and back, in `StudentMockup.cs` (removed in 3.3). It is Editor-only. The game still shows the old student until Phase 3.3. `ConnectedLabChecks.RunStudent` (menu: Chemistry Lab → Show the student mock-up) stands them in the live lab at game zoom and captures them.
- **Cause of the mismatch.** The old student and teacher are drawn at 8 pixels per unit and the room at 24, so one character pixel covers nine room pixels.
- **Sprite grid.** 24 PPU, 24 × 42 pixels, 1.75 units tall, close to the old student's size on screen, beside a door of 3.13 units. Left is the side view flipped. Walking frames may need a wider cell, with the same foot line.
- **Foot pivot.** Bottom centre `(0.5, 0)`, as for furniture. The old sheets use `(0.5, 9/32)`.
- **Outline and colors.** A one-pixel outline in `RoomArt.Ink`, the same as the benches. Hair has three shades. Skin, shirt, trousers and shoes have two. Light comes from the upper left. The shades are computed from the skin, hair and shirt colors the player already picks, and a second capture tries four other combinations.
- **Still to draw in 3.3.** The five other hairstyles, the coat, hats and goggles, walking and carrying, and the teacher. Only the short hairstyle is drawn here.
- **Checked.** `RunStudent` passed. The official references were viewed in a browser for proportion and detail and are not copied into the repository. Not viewed on a phone.

[Before, after and other choices, enlarged](Docs/connected-lab/phase-3.1/compare.png) · [Before](Docs/connected-lab/phase-3.1/before.png) · [Three views](Docs/connected-lab/phase-3.1/views.png) · [16:9](Docs/connected-lab/phase-3.1/views-16x9.png) · [Other choices](Docs/connected-lab/phase-3.1/choices.png) · [Trace](Docs/connected-lab/phase-3.1/trace.txt)

#### Phase 3.2 — compact lab redrawn (23 December 2026); not tried on a phone

- **One set.** [SaltLineArt.cs](Assets/Scripts/World/SaltLineArt.cs) draws the filter, dishes, tank, tube, chute, packer, servicing arm, shelf, jars and doormat with the outline, oak, brass and green of the benches. `SaltLabRoom` and `LabWing` place and animate them. The close-ups keep their own art until 3.4.
- **Machines.** The filter stands on an oak base with a brass post. The tube turns down over the left dish. The packer is a green cabinet with a hopper, turning gears, a plunger and a crate of up to twelve jars. The chute is green so it stands out from the bench top. Drops and salt heaps are still separate layers.
- **Scale.** The beaker is the same 13 × 15 pixels on the stand and in the hand, and is held at hand height. Bench places, colliders and interaction points did not move.
- **Room.** The bar by the door was the doormat, drawn at 16 PPU and running into the wall. It is redrawn at 24 PPU inside the wall. The floor now reaches the walls, which closes a dark gap.
- **Camera.** The zoom in `Player.prefab` went from 2.8 to 2.7, so one room pixel is exactly 2 screen pixels at 720 lines on 16:9 or wider (measured in a capture). It shows about 4% more in every room, and only the lab was looked at.
- **Checked.** `RunLine` (a carried beaker) and `RunPacking` (the returning player's lab) passed: every window on the line opens from its place, no line art crosses a wall, a dry dish rides the chute and the box fills with the salt books balanced. The packer's moving frames were rendered on their own and did not show in a room capture. The full `ConnectedLabChecks` suite was not run.
- **Seen, not changed.** The player's name label covers the dishes when they stand at that bench. The player and teacher were still the old sprites here; 3.3 redrew them.

[Close-ups](Docs/connected-lab/phase-3.2/close.png) · [Filter](Docs/connected-lab/phase-3.2/filter.png) · [Carrying](Docs/connected-lab/phase-3.2/carry.png) · [Chute](Docs/connected-lab/phase-3.2/chute.png) · [Packing](Docs/connected-lab/phase-3.2/packing.png) · [16:9](Docs/connected-lab/phase-3.2/packing-16x9.png) · [Full box](Docs/connected-lab/phase-3.2/done.png) · [Packer frames](Docs/connected-lab/phase-3.2/packer-frames.png) · [Trace](Docs/connected-lab/phase-3.2/trace.txt)

#### Phase 3.3 — cast redrawn (23 December 2026); not tried on a phone

**The walking sprites described here were replaced; see "Characters: the very first sprites are back" below.**

- **Style.** The owner asked for characters as stylised as a line-up of Stardew Valley villagers. That sheet is a style reference only. Outlines are tinted by material, each material has a few shades, eyes have whites and a coloured iris, and everyone has their own outfit and silhouette.
- **One source.** [CharacterArt.cs](Assets/Scripts/World/CharacterArt.cs) draws every walking character in code from rows of letters, one letter a pixel: a `CharacterLook` says who they are, `CharacterArt` draws a frame, `CharacterView` shows it. It replaces the plan for sheets on disk. Front, side and back each have standing, four walking frames and a blink, with or without something in both hands. Left is the side view flipped. The pivot is between the feet.
- **Pixel count.** The owner rejected three earlier versions: rectangular limbs stuck onto the body, then 32 × 56 cells at 24 PPU, then the right size but still too detailed and all with one body. The reference was measured at 16 × 32 pixels a villager, 13 to 15 wide and 29 to 31 tall. Ours have that size at 16 PPU, in a 20 × 36 cell so that buns, hats and an outstretched arm fit. A character pixel is 3 screen pixels at 720 lines and a room pixel is 2; that difference is intended.
- **Few details.** Three shades a material and a dark outline of the same colour. No mouth, no shine, no badges or buttons. Do not add detail back.
- **Builds.** `CharacterLook` gives each person a height (`Tall`), shoulders (`Broad`), legs (`Stance`: apart, close with a seam, slim) and standing hands (`Arms`: at the hips, joined in front, in the pockets). Everyone swings their arms while walking. The player always has the middle build. The side view has one body for all; only height differs there.
- **Animator kept.** The old clips and `MoveX`, `MoveY` and `IsMoving` still decide direction and walking. `CharacterView` replaces the sprite after them, so diagonals show the side view.
- **Appearance options.** All six skins, eight hair colours, six hairstyles and six shirt colours keep their saved numbers. Coats, goggles, the hat and the crown are now drawn into the figure.
- **Portraits.** [PortraitBust.cs](Assets/Scripts/UI/PortraitBust.cs) keeps the finer head and shoulders from the second version, only for the 64 × 64 portraits. [Portraits.cs](Assets/Scripts/UI/Portraits.cs) paints six expressions on it. Both read the same `CharacterLook`, so colours match, but a new outfit or hairstyle must be drawn in both files.
- **Carrying.** The beaker is held in both hands and is hidden from behind.
- **Moved.** Ketevan stood on the storage counter; she now stands in front of it, at (-3, -0.7).
- **Checks.** `ConnectedLabChecks.RunCast` (menu: Chemistry Lab → Check the cast in the game) passed. It covers the demo classroom, a dialogue, the ID card, walking and carrying in four directions, coats and hats, and all six classmates in five rooms. "Draw the cast sheet" draws everyone without Play mode. Not run: the full suite, `RunFirstProject`, `RunSchoolDay`, the demo's own checks and any phone.
- **Left over.** `StudentMockup.cs` and `RunStudent` from 3.1 are removed. `Resources/PlayerHair`, the `PixelCharacter` shader and the two character materials no longer draw anyone, but are still in the project; the prefab still refers to the student material.

[Cast](Docs/connected-lab/phase-3.3/cast.png) · [Portraits](Docs/connected-lab/phase-3.3/portraits.png) · [Dialogue](Docs/connected-lab/phase-3.3/dialogue.png) · [ID card](Docs/connected-lab/phase-3.3/card.png) · [Carrying](Docs/connected-lab/phase-3.3/carry-front.png) · [Hall](Docs/connected-lab/phase-3.3/at-hallway.png) · [Demo classroom](Docs/connected-lab/phase-3.3/demo.png)

#### Characters: the very first sprites are back (owner's decision, 23 December 2026); replaces the look described in 3.3

- **Decision.** The owner tried the villager style of 3.3 and a redrawn big-headed cast, and chose the original sprites. Do not redraw the walking characters unless asked.
- **What is shown.** The Puny student sheet at 8 PPU, recoloured by the `PixelCharacter` shader, with the hairstyle sheets in `Resources/PlayerHair`, the eight-way Animator and the teacher's own material, all as before Chapter 3.
- **Sword.** The walk clips played sheet columns 2 to 5, and columns 4 and 5 hold a raised sword. They now play a step, the raised standing frame, the other step and the standing frame. `PixelLabSetup` builds them the same way.
- **Glasses.** They were drawn a pixel too high and did not follow the head. [HeadAccessory.cs](Assets/Scripts/World/HeadAccessory.cs) now draws glasses and the player's goggles on the eye pixels of each frame, for every facing. Hats rise and fall with the head.
- **Kept from 3.3, until 5.2 brought the older portraits back.** The finer dialogue portraits, drawn from `CharacterLook` in [CharacterArt.cs](Assets/Scripts/World/CharacterArt.cs). The teacher's portrait has a bun and half-moon glasses, but her walking sprite does not.
- **Checks.** `RunCast` passed; it now also fails if anyone shows a weapon frame. `RunTravel` passed. Not run: the full suite and any phone.

[Hall](Docs/connected-lab/characters/hall.png) · [Glasses](Docs/connected-lab/characters/glasses.png) · [Dialogue](Docs/connected-lab/characters/dialogue.png) · [ID card](Docs/connected-lab/characters/card.png) · [Carrying](Docs/connected-lab/characters/carrying.png)

#### Phase 3.4 — plain benches and pixel frames (23 December 2026); not tried on a phone

- **One wall colour.** Every bench stands in front of flat `UiTokens.Slate` (84, 104, 114). The panelling, shelves and jars are gone. Slate was picked by measuring colour distance from the bench materials: on the old wall cloudy water, brass and the steel stand nearly vanished in places. Sage was too close to the steel stand. The worktops stay. Words, arrows and ink guide lines drawn on the wall are now cream or pale.
- **Demo benches too.** The kit, mixing and reaction benches share `BenchScene`, so they also have the slate wall. They were not looked at.
- **One frame.** `LabUI.Frame()` has a dark outline with stepped corners, one inner line and a flat fill. Windows, trays, dialogue, prompts, notes and reward cards all use it.
- **Button states.** Normal has a lip. Held has none and is darker. Chosen has a double outline as well as its colour (`LabUI.Pick`). Unavailable has no lip and 40% opacity, as before. Sizes and touch areas did not change.
- **Request cards.** Task and reward pictures sit in a slate slot, so pale paper and gold both read.
- **Checks.** `ConnectedLabChecks.RunFrames` (menu: Chemistry Lab → Check bench backdrops and frames) passed. It opens every salt-game bench, a dialogue, a card, the plan chooser and the four button states at 1560 × 720 with simulated insets, and fails if words are cut off. `RunInk` passed on the final version. Not run: the full suite, the demo's own checks and any phone.

[Before](Docs/connected-lab/phase-3.4/before.png) · [After](Docs/connected-lab/phase-3.4/after.png) · [Filter](Docs/connected-lab/phase-3.4/filter.png) · [Crystals](Docs/connected-lab/phase-3.4/crystals.png) · [Lamp](Docs/connected-lab/phase-3.4/lamp.png) · [Ink](Docs/connected-lab/phase-3.4/ink.png) · [Dialogue](Docs/connected-lab/phase-3.4/dialogue.png) · [Request](Docs/connected-lab/phase-3.4/request.png) · [Reward](Docs/connected-lab/phase-3.4/reward.png) · [Buttons](Docs/connected-lab/phase-3.4/buttons.png)

#### Phase 3.5 — school rooms and travel (23 December 2026); not tried on a phone

- **What was already right.** The rooms, furniture and lab share one palette at 24 PPU, so nothing was redrawn from scratch. The work went into edges, doors, signs and clutter.
- **Room edges.** Side walls now reach the top of the back wall in every school room, as they do in the lab. Walls and tiled floors lost their speckles. Rugs have a dark hem and one pale line.
- **Doors stay clear.** Shelves covered part of the hall door in the storeroom and the reading room; they moved left. A display case stood in front of the exhibition stage, and a sunbeam crossed the greenhouse's yard door. Both moved.
- **Hall signs.** In the connected lab the small purpose plates are gone, because they could not be read on a phone. Each door has one word, its colour and its symbol: „კითხვა" and „გამოფენა" replace the long names on the signs only. The demo keeps its plates. The sign to the yard now fits on the screen. In the Editor and dev builds the DEV button covers it.
- **Greenhouse.** One highlight as wide as the room became one for each bed, with the same action.
- **Expanded lab.** Looked at at both screen shapes; only its wall speckles changed.
- **Other pixel sizes, left alone.** Fans and seasonal garlands are 16 PPU like the characters. Shadows and glows are soft.
- **Checks.** `ConnectedLabChecks.RunTravel` captures both ends of every room at 1560 × 720 and 1280 × 720. It fails if something crosses a side wall, covers a doorway or if a sign has the wrong pixel size. `RunDoors` walks 13 door trips, arrives free of obstacles each time, picks flowers at the last bed and goes home. `RunFirstProject` played the fresh opening. All three passed. Not run: the full suite, the demo's own checks (its rooms changed too, but were not looked at), 4:3 and any phone.

[Before](Docs/connected-lab/phase-3.5/before.png) · [After](Docs/connected-lab/phase-3.5/after.png) · [Hall](Docs/connected-lab/phase-3.5/hall.png) · [Hall 16:9](Docs/connected-lab/phase-3.5/hall-16x9.png) · [Storeroom](Docs/connected-lab/phase-3.5/storage.png) · [Reading](Docs/connected-lab/phase-3.5/reading.png) · [Greenhouse](Docs/connected-lab/phase-3.5/greenhouse.png) · [Courtyard](Docs/connected-lab/phase-3.5/courtyard.png) · [Exhibition](Docs/connected-lab/phase-3.5/exhibition.png) · [Lab](Docs/connected-lab/phase-3.5/lab.png) · [Fresh opening](Docs/connected-lab/phase-3.5/opening-room.png) · [Door trace](Docs/connected-lab/phase-3.5/doors-trace.txt)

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
- Use Unity MCP with the open Editor. Outside Play mode call `LabOpeningChecks.Run()` directly for demo regression coverage. Check `Logs/opening-checks-result.txt`. `LabDeviceChecks.Run()` covers resume and display shapes. `ConnectedLabChecks.RunWorkshopOpening()` covers the workshop opening and `RunWorkshopRooms()` its other two rooms. `RunBedroom()` covers the bedroom, the walk to the school's lab and room sizes. `RunExhibition()` covers the judged exhibition and `RunCorner()` the courtyard corner and the kitten. `ConnectedLabChecks.Run()` covers launch choice, a new player's start, isolation, resume, restart, both benches, the shelf, sales, the tank, sleep, the lamp bench, the school and the extensions in under three minutes. `RunLab`, `RunSchool` and `RunRooms` run one part alone while working on it, `RunResume` records what a player sees after closing and reopening, `RunRequest` covers Mariam's barrel, `RunInk` covers Ana's inks, `RunFrames` captures every bench, card and button state, `RunTravel` every room and `RunDoors` walks every door, `RunShow` covers her exhibition and the returning player, `RunWorkshop` covers Chapter 5's tables and pipes, `RunWorkshopPlanter` the greenhouse planter of 6.1, and `RunWorkshopCrops` the crops, leak test and switch of 6.2. Build an APK only when the owner asks. Run at most one quick suite per phase. Add focused coverage for the new loop as it lands. Scripted completion cannot establish fun.
- For manual Editor tests use `GameSaveManager.TestDirectory` with a disposable folder such as `Logs/connected-lab-qa`, then restore `null`. Leave dev playtest coins off for honest pacing tests. Build entry points in `Assets/Editor/BuildChemistryLab.cs` include `RunAndroid` and `RunAndroidDev`. Never publish the dev build or debug signing key.
