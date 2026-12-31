# Qimia Lab / ქიმიის ლაბორატორია — the game today, and where it goes next

As of 31 December 2026, commit `385a08e` (Phase 7.5). Checked against the code and `HANDOFF.md`; the game was not played for this document.

- **Part A** describes what is built. Update it when the game changes.
- **Part B** is the agreed direction and plan: workshop first. Phases 8.1 to 8.3 are built. On 31 December 2026 the owner dropped phases 8.4 to 8.7: the owner plays the whole game, and the next plan comes from those impressions.
- [HANDOFF.md](../HANDOFF.md) keeps the full history: plans, phase records and checks. If its older chapters disagree with this file, this file is newer.
- `README.md`, `GAMEPLAY_EXPANSION.md`, `Docs/progression-design.md` and `Docs/redesign/` describe the old school campaign, not this game.

---

# Part A — What is built

## 1. The game in short

A cozy pixel-art game in Georgian about running your own alchemist's workshop under your bedroom at school. The player places tables, connects them with pipes and does the experiments by hand. What comes out (salt, plaster parts, gas, rubber, soil samples) is used to build the next device, improve the school or help a classmate. The chemistry is real but simplified, and shown through what happens rather than through lessons.

| | |
|---|---|
| **Players** | Georgian speakers aged 13–16, on Android phones, landscape |
| **Session** | 10–15 minutes at first, later 20–30 |
| **Promises** | Free, offline, no ads, purchases, accounts or data collection. No quizzes, streaks, energy meter or lost progress |
| **Engine** | Unity 6. The committed version is 6000.6.9f1; the current laptop uses 6000.7.1f1 with uncommitted upgrade files |
| **Player's priorities, set by the owner** | Builder → inventor → problem solver → discoverer |

## 2. The main loop

1. **Notice** a problem that can be seen: wilted seedlings, a bench without water, a leaking joint.
2. **Make** a part or material by hand: pour, stir, cast, heat, drip, bake.
3. **Carry** it in a quick slot to where it is needed.
4. **Fit and test** it, and see what changes.
5. **Use** the working device for the next idea, or show it at school.

Crops, crystals and drying go on meanwhile, partly while the game is closed.

## 3. The places

| Place | What it is for |
|---|---|
| **Bedroom** | Every launch starts here. Bed (sleep to morning), mirror (looks and clothes), decoration stand, photos, the kitten's basket. Stairs to the workshop, door to the hall |
| **Workshop** | One open floor, 50 cells long: water (18), hot (12), gas (12), materials (8). It opens area by area |
| **Molecule room** | Behind the gas area. Compares rubber bands and shows a molecule model |
| **Hall** | Nika's wall of lights and test table, the request board, all main doors |
| **School lab** | Ana's corner and the product table. Saves that used the older benches also have the filter, crystals, lamp, inks, packer, growing shelf, two buyable extensions and the atom and molecule tables; new games have those two model tables in the molecule room |
| **Storeroom** | Giorgi, Ketevan's shop, rock salt and supplies |
| **Greenhouse** | The self-watering planter, soil samples, flowers, cabbage |
| **Courtyard** | Channel puzzle with three beds, Mariam's barrel, the corner project, kittens |
| **Upstairs** | Corridor, exhibition hall, art room (Elene), washroom (Lasha), chemistry classroom |

## 4. The workshop: the player's route

A new player makes a character and lands in the workshop.

| Step | What the player does | What it opens |
|---|---|---|
| **1. First result** | Picks salt, pure water or a big crystal from three previews; joins tank, filter and a third table; builds a valve | Nothing is locked: the other starting tables are free to add at any time |
| **2. Hot area** | Takes two different good results by hand | Casting plaster |
| **3. Gas area** | Casts a bottle holder and fits it on a tank | Vinegar and chalk make gas |
| **4. Several projects** | Tries the gas on a candle or in limewater | The projects below, and the way to school |

From step 4 a note shows the main project and one alternative, and the player can swap them.

| Project | What it is | Result |
|---|---|---|
| **Hub** | Offered after carrying water by hand to the hot and gas areas. Two outlets, and the player casts and fits a third | One tank feeds three benches, each with its own flow. Opens the molecule room |
| **Planter** | Compare strips of cloth, pick a wick, cast a holder, install it in the greenhouse | Grows loofah or rubber dandelion. Opens the materials area and the courtyard corner |
| **Testing stand** | Two tubes that differ in one thing; five findings to discover and record on plaster plates | 15 coins for each recorded finding |
| **Switch** | Cast a pipe part, find a seal that does not leak | A pipe that can go two ways |
| **Soil secret** | Take two soil samples in the greenhouse and pour water through them | The right soil gives one more piece at harvest |
| **Stronger flow** | Bake rubber with no, a little or a lot of sulfur, compare it, try the model, bake a seal | The hub's wheels open up to 1.5 times the old flow |

**Courtyard corner.** A bowl (1 rubber), a canopy (2 holders) and a cushion (2 loofah). Three kittens come, and one can be adopted. It follows the player and finds one material a day.

**Exhibition.** Five projects can be shown on stage: planter, gas, leakproof joint, two tubes, hub. The player performs the experiment and picks the line that fits what was seen. The first brings a medal and one of three upgrades; later ones pay 25 coins. It is optional, and each upgrade also costs 120 coins in the workshop.

**After these projects the workshop has no larger goal.** Harvests, stars to sell and free experiments remain.

## 5. Workshop equipment

| Table | Action | Makes or shows |
|---|---|---|
| Sample tank | Pour | Water with salt and sand |
| Filter | Pour, empty the sand | Clear salt water |
| Crystal dish | Wait, collect | Salt |
| Heater and cooler | Set the flame, fit a cold coil | Pure water, with salt left behind |
| Seed crystal | Set a gentle flow | One big crystal |
| Mold | Add plaster, stir, pour, wait | Holder, star, plates, pipe part, hub outlet |
| Gas bench | Drip vinegar on chalk | Jars of gas; also the leak test |
| Testing stand | Compare two tubes | Five findings |
| Materials table | Hang two strips over water | How high each one lifts it |
| Switch, hub | Turn a lever or wheels | Where the water goes and how strongly |
| Soil rack, rubber furnace, molecule room | Test, bake, pull | Findings used by a project |

**Rules that make it work.** Pipes hold nothing, so moving a table never loses material. A route is worked out from the layout. Too strong a flow spoils filtering and crystals, and every mistake can be put right. There are two labelled flasks, four quick slots and a bag.

## 6. The school lab and school: the older layer

Chapters 2–4 were built before the workshop and still run beside it. They share the player's coins and salt, but have their own first project, benches, upgrades and guidance.

- **Product table.** Bath bombs, colour paper, soap, foam, chalk, dye and copper charms, plus free mixing of substances.
- **Salt line.** Filter → crystal dishes → jars → shelf → sale, automated with a tube, fan, tank and packer.
- **Other benches.** Salt-water lamp with saved designs, ink comparison with a lift, large crystal vat, lantern orders.
- **Growing shelf.** Five crystals in real time, from 5 minutes to 20 hours.
- **School activities.** Nika's lights, garden channels, Mariam's barrel, Ana's paintings and her own exhibition, drawing, soap bubbles, the blackboard, atom and molecule models.
- **People.** Eight characters with gifts, hearts and three story moments each. Three requests a day and one a week.
- **Luka's tables** (older saves only). Three more exhibits for salt, the salt line and a lamp design.

The original school campaign is still in the build too, under Settings as "სკოლის თამაში (ძველი ვერსია)".

## 7. Time, money and saving

- **Day.** 12 real minutes from 08:00 to 22:00. No forced sleep.
- **Real time.** Crops take about 3 minutes the first time and up to 5 later. Growing continues while the game is closed; benches run on for up to an hour.
- **Earning.** Star 12, salt jar 10, finding 15, later exhibits 25, plus products, requests and school jobs.
- **Spending.** Second tables 30–100, bigger flask 60, workshop upgrades 120 each, packer 120, school lab extensions 120 and 240, decoration.
- **Known weakness.** In a simulation of 14 sessions (about a week) of the school layer, 2,500–2,900 coins were left with nothing to buy. The workshop's economy was not simulated together with it.
- **Saving.** Automatic, with a backup. Old saves are carried over.

## 8. Guidance, look and sound

- **Guidance.** The workshop leads (since Phase 8.1). The teacher says one short sentence, the useful place glows, and an arrow appears after about 8 quiet seconds. The next step is read from the real state, so a mistake or restart does not break it.
- **Look.** Flat pixel art. The workshop uses "After-school glow": indigo, brass and bright liquid. The school is warm wood and green. Text is FiraGO.
- **Sound.** Handling sounds (glass, brass, valves), drops that follow the flow, room ambience. Most of the newer sounds have never been listened to.
- **Comfort.** Reduced motion, left-handed layout, text size, separate music and effects.

## 9. Science rules

Show the effect first and explain briefly afterwards. Models are labelled as models. Amounts and times are changed for play. Still to be confirmed by a chemistry teacher: the metal voltages at the lamp, and crystal growth.

## 10. What we know and do not know

| Known | Not known |
|---|---|
| Scripted checks have passed for each phase, though many older ones were not repeated after later changes | **No observed newcomer playtest is recorded for any chapter** |
| The owner enjoyed Chapter 5 up to the gas area, then found too little to do | Whether Chapters 6 and 7 fixed that |
| A script gets its first result in 39–63 seconds | How long a real person takes |
| One viewer said it looks complicated and rarely plays this kind of game | Whether players who like the genre keep going |
| | How it feels by touch, sounds and runs on a real phone: no phone test is recorded |

New Georgian text also needs proofreading. [Chapter 6's list](connected-lab/chapter-6-georgian-proofreading.md) is ready to fill in.

---

# Part B — The agreed direction: workshop first

Agreed by the owner on 31 December 2026: **the workshop is the game, and the school only supports it.** Details marked "open" below are not settled. Phase 8.1 is built.

## 11. Why

**Two games share one save.** The workshop is about building and connecting. The school lab is about making products and automating salt. Each has its own beginning, and they repeat each other:

| Repeated | Workshop | School lab |
|---|---|---|
| Filter and salt crystals | Taught in the opening | Taught again as "the first project" |
| Automation | Pipes, valve, hub, switch | Tube, tank, fan, packer |
| Big crystal | Seed crystal table | Crystal vat and growing shelf |
| Exhibition | Stage with five projects | Ana's wall, and Luka's three tables |
| Growing | Planter | Growing shelf, garden beds, flowers |
| What to do next | Project note and teacher | A separate order of hints and a request board |

## 12. The direction

> **You run an alchemist's workshop. You make parts with your own hands, connect them, and each one changes what your workshop can do.**

A feature belongs in the game if it does at least one of these:

1. It makes the workshop able to do something new.
2. It gives something made in the workshop a visible use.
3. It is a short, pleasant break that asks for nothing.

If it needs its own economy, tutorial or production line, it does not belong.

## 13. What happens to each part

"Hide" means a new player never meets it. Code and old saves stay.

| Keep and polish | Change so it supports the workshop | Hide |
|---|---|---|
| Workshop opening, tables, pipes, valve | Requests: ask for things made in the workshop | The second filter and crystal tutorial |
| Hot and gas areas, hub, planter | Friends: keep the stories, accept workshop things as gifts | Tube, fan, tank and packer salt line, with Mariam's barrel |
| Molecule room, testing stand, soil | Atom and molecule tables: move to the molecule room | Crystal vat, lantern orders, growing shelf |
| Quick slots, plan note, exhibition stage | Ana, Giorgi and Nika: their requests use workshop salt, or are hidden | Luka's three tables, Ana's inks and separate exhibition |
| Courtyard corner and kitten | Product table: a free break with no tutorial, until its recipes can use workshop materials | |
| Bedroom and decoration | Lamp bench: hidden for now, first candidate for a new workshop table | |
| Garden channels, Nika's wall of lights | Switch: decide after testing whether the hub replaces it | |

**What the code tied together.** Hiding the salt line alone would have broken these. Phases 8.1 and 8.2 freed them for players who have not begun the line:

- **Requests** opened only after a salt jar from the school lab had been sold.
- **Gifts** were only product-table goods and growing-shelf crystals. Without them no friendship story could open.
- **Upstairs rooms** opened only with colour paper, soap and chalk from the product table. They now also open with a plaster star, a loofah and the limewater test. The table stays as a free break.
- **Giorgi's ice and Ana's paintings** needed salt jars that only the school lab's crystal bench could pack. Loose workshop salt now counts, 30 g to a jar.
- **Alum and copper sulfate crystals** are rewards from Ketevan and Luka for the growing shelf, so workshop players get a plasma globe and a wall poster instead.
- **The teacher's hints** sent the player to the product table, then the filter, once the workshop had nothing urgent. Phase 8.1 changed this.

## 14. The plan: Chapter 8, one workshop

**Rule for the whole chapter:** no new rooms, benches or projects before Phase 8.6. Each phase is small enough to finish and check in one session.

| Phase | Work | Done when | State |
|---|---|---|---|
| **8.1 One guide** | The glow, the arrow and the teacher lead a new player to the workshop, never to the product table or the salt line. School breaks are suggested only while the workshop has nothing to do | No mix of progress leads a new player to an old bench, and a game with the salt line begun keeps its guide | **Built**, see the record below |
| **8.2 Things people want** | Requests and gifts use workshop things. Ana, Giorgi, Nika, Ketevan and Luka no longer need the salt line. | A player who only uses the workshop can fill requests and open every friendship story | **Built**, see the record below |
| **8.3 One lab** | The salt line, lamp, inks, vat, growing shelf, Mariam's barrel, Luka's tables and Ana's exhibition are absent from new games. The atom and molecule tables move to the molecule room | A new player never meets a second beginning, and old saves load and play as before | **Built**, see the record below |
| **8.4 Watch** | Phone build, observer sheet, three newcomers from the start through the gas area, without help | We know where each one stopped and what they wanted next | Needs the owner: build go-ahead and testers |
| **8.5 Repair** | Fix the three biggest problems from 8.4, and only those | A second group gets past those points | |
| **8.6 The big goal** | One large, visible thing to build towards, using parts from every area | Players can say what they are building | Needs decision 3 |
| **8.7 Finish** | Proofreading, sound on a phone, teacher's science check, release build | It can be given to strangers | |

8.4 can happen as soon as testers are available. It covers the opening through the gas area, which 8.2 and 8.3 barely touch.

### Phase 8.1 record (31 December 2026)

- **Who gets the new guide.** Everyone who has not begun the salt line: no crystals seen, no portion poured, no filter paper placed (`SaltLab.LineStarted`). Nothing new is saved. A player who begins the line gets its old guide, until 8.3 hides the benches.
- **Where it leads.** The workshop's next step first, including the ones in the greenhouse. Then a corner piece or a friend's story that is ready. Nika's lights and the garden are suggested only while the workshop has nothing to do. When everything is quiet, the teacher suggests connecting the pipes another way (`SaltLead.Shop`).
- **In the school lab.** The teacher no longer offers bath bombs or the filter; asked, she says where the workshop is and that everything here is free to try. All benches still stand and work.
- **Also fixed.** In a new game the stairs glowed while the player worked, calling them up to the bath bombs. And after the hub had been chosen as the main project and finished, the greenhouse was no longer pointed out upstairs.
- **Checks.** Passed: the workshop rules, now with `GuideRules` (4,000 random mixes of progress, asked from every room), the never-lost and pacing rules for the old line, and in Play mode `RunWorkshopOpening`, `RunCorner`, `RunSoilKit`, `RunFirstProject` and `RunWorkshopPlanter`. The last one first failed on a line whose text was proofread earlier; only its expectation was changed. Routes that start beside the old benches keep the old guide on purpose (`ConnectedLab.OldGuide`).
- **Not rerun.** Every other Play route.
- **Open.** Not tried by touch, on a phone or by a newcomer. Ana and others still show "!" and may ask for salt-line things until 8.2. Six new Georgian lines need proofreading: four in `SaltLead.Shop` (the waiting pot, the grown workshop, work waiting below, another way to connect the pipes) and two in `FirstProject.Talk`. Evidence: [phase-8.1](connected-lab/phase-8.1/).

### Phase 8.2 record (31 December 2026)

- **Who gets it.** The same players as in 8.1. Workshop goods are also welcome as gifts and requests in a game with the salt line begun; everything it had before still works there.
- **Things people want.** Plaster stars, thread-grown crystals, jars of gas and loofahs can be asked for and given, once the player has made one. Everyone has a favourite among them. What the player still needs is never taken: the stand's first gas jar and the loofah for the cushion and the wick.
- **Plaster stars are kept.** They used to sell themselves the moment they were cast. Now the player sells one at the mould (+12) or gives it away.
- **School errands.** They open from the workshop's second area. Nika's lamp needs one jar of salt, Giorgi's ice two, Ana's picture one and a flower, all from the workshop's salt.
- **Friends.** All 24 stories open with workshop gifts alone. Ketevan sells kits only, not filter parts.
- **Correction.** The earlier plan said the bedroom's decoration stand waited for a sold salt jar. It never did; only the school lab's room extension does.
- **Checks.** Passed: the workshop rules with `PeopleRules`, the pacing, never-lost and guide rules, and in Play mode the new `RunPeople` and `RunUpstairs`, `RunWorkshopStand`, `RunWorkshopPlanter`, `RunWorkshopCrops`, `RunCorner`, `RunExhibition`, `RunWorkshopOpening`, `RunSchoolDay`, `RunSoilKit`, `RunReturn` and `RunRewards`. The last two failed first, and only the checks were changed: `RunReturn` depended on the hour it was run at, and `RunRewards` had a tube without a bowl and did not count the 50 coins for a completed furniture set.
- **Known and left.** After four counted hours, a phone clock turned back a day brings a new request list. Nothing begun is lost.
- **Open.** Not tried by touch, on a phone or by a newcomer. The new Georgian lines need proofreading: `SaltLead.Shop`, the talks in `LabSchool` and `LabUpstairs`, `LabRewards.Shelfless`, the item names in `SaltAsks` and the star's lines in `WorkshopCraft`. Evidence: [phase-8.2](connected-lab/phase-8.2/).

### Phase 8.3 record (31 December 2026)

- **What a new game no longer has.** The filter, crystal, lamp and ink benches, the drawing board, the packer and its extensions, the growing shelf, Mariam's barrel, Luka's three tables, Ana's ink requests and her exhibition. The storeroom crates give kits but no rock salt.
- **What stays in the school lab.** Ana and her pictures, the teacher and the product table as a free break. Cabinets, a sofa and a plant stand where the line was; none of them can be used.
- **The models.** In a new game the atom and molecule tables stand in the molecule room. Nika and Ana mention them only once the player has seen that room.
- **Older saves.** `SaltLab.OldLab` reads the save: anyone who has used any part of the old line keeps all of it, with the model tables where they were. Nothing new is saved. A finished bath bomb, a school picture or a salt jar on Luka's table is not enough to bring the line back.
- **Checks.** Passed: the workshop rules with `OneLabRules`, the pacing, never-lost and guide rules, and in Play mode the new `RunOneLab` (every school room of a new game, then the same save with the line used), `RunPeople`, `RunWorkshopOpening`, `RunWorkshop`, `RunWorkshopFloor`, `RunWorkshopFloorOld`, `RunMolecules`, `RunCorner`, `RunFirstProject`, `RunBedroom`, `RunLab`, `RunSchool`, `RunSchoolDay`, `RunRewards` and `RunReturn`. `RunBedroom`, `RunLab` and `RunSchool` failed first on expectations from before Phase 7.2, and only those checks were changed.
- **Not rerun after 8.3.** `RunUpstairs`, `RunExhibition`, `RunSoilKit`, `RunWorkshopStand`, `RunWorkshopPlanter` and `RunWorkshopCrops`, which passed on 8.2; and the routes not run in this chapter, among them `RunGarden`, `RunTravel`, `RunDoors` and the campaign suites.
- **Open.** Not tried by touch, on a phone or by a newcomer. Two Georgian lines about the models changed (`LabSchool.Chat` and `Pictures`) and need proofreading. Evidence: [phase-8.3](connected-lab/phase-8.3/).

**Old saves.** A player who has already used the old line keeps it. It is hidden only in games where it was never started.

## 15. Decisions

| # | Question | State |
|---|---|---|
| 1 | Is the workshop the main game? | **Agreed: yes** |
| 2 | What happens to the school lab's production line? | **Agreed: it no longer leads.** Hidden for new players as in section 13 |
| 3 | What is the player finally building? | Open. One idea: a large machine that uses water, heat, gas and grown materials, shown at a final exhibition |
| 4 | How long should the first release last? | Open. Suggested: 2–3 hours of new things, then free play |
| 5 | Does the old school campaign stay in Settings? | Open. Suggested: remove it; it stays in git at `324e034` |
| 6 | Who are the three testers, and when? | Open. Suggested: ages 13–16, one of whom does not play this kind of game |
