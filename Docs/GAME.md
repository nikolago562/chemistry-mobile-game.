# Qimia Lab / ქიმიის ლაბორატორია — the game today, and where it goes next

As of 2 January 2027, Phase 9.8 and the fixes after the first play-through (what is open: [next work](#next-work-open-on-2-january-2027)); Part A as of commit `385a08e` (Phase 7.5). Checked against the code and `HANDOFF.md`; the game was not played for this document.

- **Part A** describes what is built for saves made before Phase 9.2. A **new game** no longer has the workshop: it plays in the compact lab of the [9.2 record](#phase-92-record-31-december-2026).
- **Part B** is the new plan from the owner's play-through: one compact lab, plain tables and glassware, real recipes. Phases 9.1 (one table), 9.2 (a new game starts in the one compact lab), 9.3 (ten recipes, orders and the sale box), 9.4 (electricity, metals and the double table), 9.5 (the school: atoms, flames, tasks, and a hall and yard with something to do), 9.6 (a clock, changing light, night sales and dreams), 9.7 (the player's own walls, floors, lights and things, and a second room) and 9.8 (soap, bubbles, a bath bomb, coloured chalk and three small helpers) are built; the owner plays them after all changes.
- **Part C** is the earlier Chapter 8, with the records of phases 8.1 to 8.3.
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

# Part B — The new plan: one lab, built from glassware

From the owner's play-through and answers on 31 December 2026. It replaces the unfinished part of Chapter 8. **Owner** marks what the owner asked for; **proposal** marks what still needs a yes. Nothing in this part is built yet.

## 11. The direction

> **You start with one table and a few pieces of glassware. You learn recipes, build the setup for each one with your own hands, sell what you make, and your small lab grows into one that is yours.**

The player learns real chemistry because it is how things get made, not because a lesson stops the game.

| What the owner said | What it changes |
|---|---|
| Tables that do one thing, joined by long pipes, are not fun | Plain tables; several pieces work together on one table |
| Rooms are mostly empty | One compact room that grows slowly; fewer, fuller school rooms |
| Coins were never needed | Equipment, better versions and looks are bought |
| It is too easy and teaches too little | Recipes with real steps; harder ones come with mastery |
| The best part was tasks that connect things, after the hot room | Recipes use the results of other recipes, and orders give them a reason |
| Stopped soon after the first school tasks | A new recipe or order is always close |

## 12. The systems

### Tables and equipment
- **Plain table (owner).** About five places in a row. A **double table (owner)** has about ten and carries big setups. Tables stand close together.
- **Equipment (owner).** Bought piece by piece and put on a place: burner, flask, filter, cooling tube, gas tube and jar, crystal dish, electrodes, battery, lamp.
- **Joining (owner).** Short glass or rubber tubes between neighbours, also from one table to the one beside it. No long pipes across the floor.
- **By hand first (owner).** Pouring, heating, stirring and watching are the game. Helpers come late and only save a little time. They never do a whole recipe, so the player keeps coming back to the table.
- **Funny failures (owner).** Foam over the table, a sooty face, a cork that flies off. Nothing valuable is lost for good.
- **Better versions (owner).** For example a bigger flask, a steadier burner, a clearer cooling tube.

### Recipes and mastery
- **Recipe book (owner, after Kebab Chefs).** Pick a recipe and follow its steps on the table. The book shows the setup as a picture.
- **Mastery (proposal).** Making a thing well raises its level, and levels open new recipes. The first times the book shows every step; later it shows less, so the player remembers it alone.
- **Free mixing too (owner).** An unknown setup that works writes itself into the book.
- **Chains (owner).** Results are ingredients: pure water → copper solution → copper-plated key.

### Chemistry
Owner's order: electricity, metals, atoms and molecules, everyday products. Electricity leads but does not take over. The examples are proposals and need a chemistry teacher's check.

| Direction | Example recipes | What stays with the player |
|---|---|---|
| **Foundation** | Pure water, salt crystals, gas from vinegar and chalk | Mixtures can be separated; a gas is a substance too |
| **Electricity** | Which liquids light a lamp, a battery from two metals, splitting water | Ions carry current; reactions can make electricity, and electricity can drive reactions |
| **Metals** | Copper growing on iron, plating a key, slowing rust, flame colours | Some metals are more reactive; metals can be recognised |
| **Atoms and molecules** | Build the molecule of what was just made | Everything is made of the same few atoms, rearranged |
| **Everyday products** | Soap, bath bombs, chalk, dyes | Why the things at home work |

Anything unsafe to copy at home says so in one short line.

### Places
- **The lab (owner).** One compact room. It grows by small pieces. Only the part the player is in is lit; the part they left goes dark behind a wall opening, with glowing glass and burners still visible.
- **The school lab (owner).** The reason to go: it opens recipes with atoms and molecules, has special equipment too big to buy, and gives tasks.
- **School (owner).** Fewer rooms, each with several uses. The storeroom and the rooms upstairs lose their separate rooms; what is worth keeping moves (proposal). The courtyard stays.

### Coins
- **Earned (owner)** by selling products and by orders. **Spent (owner)** on tables, equipment, better versions, room pieces and looks.
- **Looks (owner)** have no function: table styles, walls with patterns, floors, lights, things to hang, room shape.
- **The far goal (owner)** is a glass roof with a telescope for 2400 coins, offered when every recipe is open. Also only for looks and a quiet evening.

### Day and sleep
Stardew Valley's day runs from 6:00 to 2:00 at 0.7 real seconds a minute, about 14 minutes. Ours is 12 minutes, from 8:00 to 22:00.

- **Take (owner).** A visible clock, light that changes, and a day that has a shape.
- **Proposal.** Orders come in the morning. Products left in the sale box are paid at night. Slow recipes, such as large crystals, are set up in the evening.
- **Dream (owner).** Sleeping shows a short dream inside something made that day. It is where atoms and molecules appear without a lesson, and it can be skipped.
- **Leave out (proposal).** Energy and punishment. Whoever stays up too late falls asleep at the table and wakes in bed with everything in place.

### Look and small details
- **Look (owner).** Still pixel art, cozy and warm, with Stardew Valley as the reference for feeling, never for copying. Tables, rooms and equipment are redrawn.
- **Details (owner).** Steam on glass, stains that can be wiped, a cat that knocks things over. **More (proposal).** The cat sleeps near the warm burner, glass clinks, a soot mark stays on the face until washed, moths at the lamp, rain on the window.

## 13. What stays and what goes

The owner allows content that does not fit to be removed. It is removed only when its replacement works.

| Stays | Changes form | Goes |
|---|---|---|
| Character, bedroom, cat, courtyard | Filter, crystals, distillation, gas, casting: from tables to equipment and recipes | Ready-made benches |
| Coins, saving, decoration, teacher's short hints | Salt-water lamp and voltages: the start of electricity | Long pipes, valve wheels, hub, switch |
| People, gifts and stories | Product table's goods: recipes | Separate hot, gas and materials areas |
| Handling sounds | Atom and molecule tables: school lab and dreams | The old salt line and the old school campaign |
| | Request board: orders | School rooms with one use |

## 14. The plan: Chapter 9

Each phase ends with something the owner can play. The first is a test of the main idea: if it is not fun, the rest changes.

| Phase | Work | Done when |
|---|---|---|
| **9.1 One table** | A test room with one plain table, five places, about seven pieces, short tubes and three recipes (pure water, crystals, gas); hands-on steps, one funny failure each, new warm art for this one table | The owner builds all three and wants a fourth |
| **9.2 New start** | The compact lab replaces the workshop's areas; first five minutes; buying equipment; table moving; a soft background behind the table, and night at the table (see below) | A new game never meets an old bench, and the experiment stands out by day and by night |
| **9.3 Recipes and orders** | Recipe book, mastery, sale box, orders, about ten recipes that use each other | Coins are always wanted for something |
| **9.4 Electricity and metals** | Electrodes, battery, lamp, plating; double table | The owner can explain a battery after playing |
| **9.5 School** | School lab with atoms, molecules, special equipment and tasks; fewer rooms | Every room has at least three reasons to visit |
| **9.6 Day and dreams** | Clock, evening light, night sales, dreams | Going to bed is something to look forward to |
| **9.7 Make it yours** | Table styles, walls, floors, lights, hangings, the second room that goes dark | Two players' labs look different |
| **9.8 Finish** | Everyday products, small helpers, details, balance, Georgian proofreading, teacher's check, phone test | Ready for other people |

New art and small details are part of every phase, not left to the end.

### Phase 9.1 record (31 December 2026)

Built, and waiting for the owner to try it. It is done when the owner has made all three and wants a fourth.

**How to try it.** In the Editor press Play, then **DEV: ტესტი** and the first entry, **★ 9.1: ახალი მაგიდა**. It opens a separate test game; **← ჩემს თამაშში დაბრუნება** in the same window leads back. No other door leads to the new room, and nothing in the old game changed because of it.

**What there is**

- One small warm room (`GlassRoom`) with one plain table. The table keeps what stands on it, also in the save (`GameSaveData.glass`).
- Five places and seven kinds of glassware: flask, beaker, evaporating dish, cooler, gas jar, burner, filter. A burner goes under a flask or dish, a filter over a beaker. Four materials: muddy salt water, tap water, vinegar, chalk. A sink empties any vessel.
- Everything is done by hand: carry a piece to a place, hold a bottle or vessel over another to pour for as long as you hold it, tap + to join neighbours with a short tube, slide the flame.
- Three recipes in the book, and free mixing with the same rules:

| Recipe | How | Funny failure |
|---|---|---|
| Pure water, H₂O | Flask on a burner, tube, cooler, tube, beaker | Flame too strong: it boils over and salty foam lands in the clean water. No cup: it drips on the table. No cooler: the window steams up |
| Salt crystals, NaCl | Filter over a beaker, then the dish on a burner. Slow drying gives big crystals, fast drying small ones | Poured too fast: sand goes over the filter's edge. Too hot at the end: the crystals jump out |
| Carbon dioxide, CO₂ | Chalk and vinegar in a flask, tube, gas jar; then poured over a candle | Too much vinegar at once: a foam volcano |

- Names and formulas always stand under a vessel. A tap on it opens a lens with its particles.
- Small things: stains and the steamed window are wiped with a finger; the cat sleeps when a burner is warm, jumps at a failure and knocks the pencils over.
- The teacher's sentence and a pale outline show the next step. They are read from the table itself, so a mistake never blocks the way.

**Not real:** the seconds, the amounts and how early the foam climbs are changed for play. Boiling, filtering, evaporating and the reaction go the way they do in reality.

**Checks.** `RunGlass`: the rules; 300 random messes, each led by the guide to all three recipes; then all three recipes and four failures played on the real screen with a finger's events, and a relaunch. By the script the recipes take about 20 to 35 seconds each; a person will need longer. The old game was rerun with the new table in place and passes: test menu, one lab, a new game's opening, corner, motion. The other old routes were not rerun. Pictures: `Docs/connected-lab/phase-9.1/`.

**Not checked:** on a phone, and whether it is fun. No coins, orders or mastery yet: those are later phases.

### Phase 9.2 record (31 December 2026)

Built, and waiting for the owner to play it.

**How to try it.** In the Editor press Play. **DEV: თავიდან** starts a new game over the current save. To keep the save, use **DEV: ტესტი**: the 9.2 entries open a separate test game (a new start, all the glassware, evening and night at the table).

**What a new game is now**

- After the character card the player stands in one room, **ჩემი ლაბორატორია**, with one plain table. Its stairs lead to the bedroom, and from there to the school. The old workshop and molecule room are not built, and the school's old benches and classroom are not there or are locked.
- **The first minutes.** Mariam walks in and wants pure water for her plant. The player makes it by hand, gives it to her and gets 20 coins. That buys the first piece: a gas jar or a dish (15), or a filter (20). The jar opens carbon dioxide at once; crystals need dish and filter. The next customer asks for something the owned pieces can make.
- **Customers.** One at a time, all eight people of the school in turn. What they want is shown over their head. Whoever is in the lab is missing from the school.
- **Catalogue.** Glassware and a second table (60) with picture, use and price. On the table, pieces not owned yet are pale with their price; a tap opens the catalogue. What is made waits on a shelf in the room.
- **Moving tables.** From the catalogue: drag a table, it goes by half steps and is red where it would block the way or another thing. Both tables share the glassware.
- **The first jar of gas** goes to the candle, as in 9.1. Later jars are kept and can be sold.
- **Soft background.** Wall, shelves, books and window are out of focus and paler. Every vessel and tube has a thin pale rim. The cat stays sharp.
- **Evening and night at the table.** The sky, wall and table follow the game's hour in three steps with a slow change. A lamp hangs over the table; it and the burners give warm light, more of it at night.

**Old saves are untouched.** They keep the old workshop. Which kind a save is, is decided once, when it is started (`GameSaveData.compact`). What to do with old saves is still open (section 15).

**In the code.** `GlassLab` holds the rules and the save, `GlassRoom` the room and customers, `GlassStore` the catalogue, `GlassMove` the moving.

**Checks.** `RunNewStart`, `RunNewTables` and `RunNewSchool` play it on the real screen with a finger's events, each from its own new game. By the script the first sale comes 46 seconds after the character card and the second recipe after 103; a person will need longer. `RunGlass` repeats the 9.1 route in the new lab, now with 600 random messes, half of them with only one of each piece. The old game was rerun with an old save and passes: workshop opening, test menu, one lab, motion, corner. The other old routes were not rerun. Pictures: `Docs/connected-lab/phase-9.2/`.

**Not checked:** on a phone, how long a person needs, and the prices over a longer game.

### Phase 9.3 record (31 December 2026)

Built. The owner chose to go on without playing 9.2 first and will play after all changes.

**How to try it.** In the Editor press Play, then **DEV: ტესტი**. The first three entries open a separate test game: **9.3: ათივე რეცეპტი** (everything owned, all ten recipes), **9.3: შეკვეთები და ყუთი** (orders and the sale box), **9.3: წიგნი იხსნება** (a recipe about to open).

**Ten recipes.** Seven are new, and results are ingredients for others.

| Recipe | Made from | What the player sees |
|---|---|---|
| Fizzy water | pure water, gas from chalk and vinegar | bubbles go through the tube and dissolve |
| Purple dye | pure water, red cabbage | the colour leaves the leaves; the filter keeps them |
| Pink ink | purple dye, vinegar | acid turns it pink |
| Blue ink | purple dye, baking soda | a base turns it blue |
| White pigment | lime water, gas | clear water turns milky; the powder stays on the paper |
| Blue crystals | pure water, copper sulfate | dried slowly they grow, dried hot they jump |
| Colour tower | pink ink, blue ink, salt crystals | salty water is heavier and stays below |

- **Guide.** If an ingredient is missing, the guide first leads through making it. It also leads out of a mess. While the book or a card is open, it is quiet.
- **Recipe book.** Ten cards with the glassware as a picture, name, formula and stars. A closed recipe says what it still needs. Free mixing is the last row, and a setup that works there writes itself into the book.
- **Mastery.** A make gives 2 points, a make with a mishap 1. Stars come at 2, 6 and 12 points. Stars open recipes, raise the price a little and make the guide wait longer before it speaks.
- **Orders.** A board with up to three orders for one or two kinds of things, paying about 1.6 times the price. There is no deadline and no penalty. Customers still walk in.
- **Sale box.** What is put in is sold at night at the full price; the morning card says how much came in. Until then it can be taken out.
- **What coins buy.** Four materials (15 to 60) and three levels each of a better filter, burner, cooler and box (50 to 480), on the catalogue's second page.
- **New mishaps.** Poured too fast, the tower's layers mix; a colour can vanish. Nothing bought is lost.
- **Safety.** Lime water and copper sulfate carry a warning sign and a line not to touch them by hand.

**In the code.** The recipes' chemistry is in `GlassTable`, points, orders and prices in `GlassLab`, the steps in `GlassGuide`, the board and box window in `GlassShelf`.

**Checks.** `RunInks`, `RunPigment` and `RunShelf` (`Assets/Editor/RecipeChecks.cs`) play all of it on the real screen. `RunGlass` now leads 600 random messes to all ten recipes, and checks that one of each ingredient is enough. In a simulated game of quick play, all ten recipes are made after 24 minutes and everything is bought after 97. **After that coins pile up** (2871 after three hours) until later phases add more to buy. A person will be slower.
The 9.2 routes were rerun and pass, and so do these with an old save: workshop opening, test menu, one lab, motion, corner. The other old routes were not rerun.
Pictures: `Docs/connected-lab/phase-9.3/`.

**Not checked:** on a phone, with a person, and by a chemistry teacher.

### Phase 9.4 record (31 December 2026)

Built. The owner plays after all changes.

**How to try it.** In the Editor press Play, then **DEV: ტესტი**. The first two entries open a separate test game: **9.4: დენი და ლითონები** (everything but the battery, which the player makes) and **9.4: ორმაგი მაგიდა** (the double table with everything).

**Four recipes**, on the book's second page.

| Recipe | Made from | What the player sees |
|---|---|---|
| Copper | pure water, copper sulfate, a zinc strip | copper grows on the zinc while the blue fades |
| Beaker battery | zinc, copper, salt water, a lamp | pure water stays dark; salt goes in and the lamp lights |
| Copper-plated key | battery, lamp, copper, blue crystals, an old key | copper moves through the water onto the key |
| Hydrogen | battery, pure water, baking soda | water bubbles apart; the light gas fills the jar from the top and pops at a candle |

- **New pieces.** A holder stands over a beaker and two strips hang in it; an empty clip is a carbon rod. A lamp, and a battery. The first battery is made by the player and stays as a piece; it drives the key and the hydrogen.
- **Wires.** Neighbours are joined with + like tubes. A second wire runs back along the table, so the circle is visible, and electrons run round it from minus to plus. A gap anywhere, or pure water, and the lamp is dark.
- **Free mixing** works for all of it: which liquids light the lamp, or several cells in a row for a brighter lamp. Several cells are taken as several batteries.
- **New mishaps.** Without a lamp between, the key turns black; the wrong way round it is eaten away until the holder is turned with a tap; salt instead of soda smells of a swimming pool. The key is never lost.
- **Safety.** Copper sulfate and hydrogen each say not to try it at home.
- **Double table.** 180 coins turn a plain table into one with ten places. The view slides: by arrows, by carrying something to the edge, and to where the guide points. The room allows more beakers and holders then.
- **What coins buy.** Holder 25, lamp 20, zinc 30, old key 35, a second battery 70, three levels of a stronger battery (90 to 520) and the double table, on the catalogue's third page. Four new customers and four new board orders.
- **Also changed.** A recipe made once now opens what follows it even if the first try was messy; before, the hint said "make it first" although it had been made. If a hot flask still drips into a beaker that has to be emptied, the guide first has the flame put out.

**Left out.** Flame colours and slowing rust, both named in section 12, are not built. A tube or wire from one table to another is not either; the double table does that job.

**In the code.** `GlassCircuit` has the current and the strips, `GlassGuideMetal` the steps, `GlassBenchCurrent` the wires, light and sliding, `GlassArtMetal` the pictures. A table's places are counted by `places.Length`; `GlassTable.Places` is only a plain one's five.

**Checks.** `RunCurrent` and `RunDouble` (`Assets/Editor/MetalChecks.cs`) play it on the real screen; `MetalRulesOnly` checks the current without Play mode. `RunGlass` leads 600 random messes, some on double tables, to all fourteen recipes. In a simulated game of quick play the battery comes after 22 minutes, all recipes after 32 and everything is bought after 119 (97 before this phase); **then coins still pile up**. A person will be slower. `CheckQueue.Start(names)` runs several routes one after another and writes to `Logs/check-queue.txt`.
Rerun with this code and passing: `RunNewStart`, `RunShelf`, `RunNewTables`, `RunInks`, `RunPigment`, `RunNewSchool`, `RunGlass`, `RunDevTests`, and the older `RunWorkshopOpening`, `RunOneLab`, `RunMotion` and `RunCorner`.
Pictures: `Docs/connected-lab/phase-9.4/`.

**Not checked:** on a phone, with a person, and by a chemistry teacher. Whether the owner can explain a battery after playing, which is this phase's goal, only their play can tell.

### Phase 9.5 record (1 January 2027)

Built. The owner plays after all changes.

**How to try it.** In the Editor press Play, then **DEV: ტესტი**. The first five entries open a separate test game: **9.5: სკოლა თავიდან** (the school's lab, nothing done yet), **9.5: ყველა ატომი** (free play with all five atoms), **9.5: ვიტრინა და კითხვა** (the hall), **9.5: ეზო დილით** (the yard, one night later) and **9.5: ჟანგბადი და ცხელი ყინული** (the two new recipes at home).

**Three places instead of nine.** A new game's school is the hall, the school lab and the yard. The other rooms are left to old saves. All eight people stay, and each says what there is to do where they stand.

| Place | Reasons to go |
|---|---|
| School lab | task board, atom table, flame instrument |
| Hall | showcase, a question a day, Nika's lights |
| Yard | a balloon a day, the hydrangea, three nails |

- **Why the player goes.** After three customers the pointer leads to school once. After that it calls only for a recipe to open or when something the school asked for is ready.
- **Atom table.** Atoms are balls with hands: hydrogen one, oxygen two, nitrogen three, carbon four. Bring two together and they hold on; tap what joins them for another hand. Seven tasks: water, carbon dioxide, splitting water, peroxide, splitting peroxide, vinegar, a flame. The splitting ones give no new atoms: the player rearranges what lies there. Then twelve of fifteen molecules are to be found freely.
- **It opens two recipes at home.** *Oxygen*: peroxide and yeast foam, and a glowing candle flares up in the jar. *Hot ice*: vinegar and soda are dried to white needles. The sacks for them are in the catalogue.
- **Flame instrument.** A wire loop goes into one of seven jars and then into the flame. A prism shows the light's lines. Salt and baking soda are both yellow, because both hold sodium; two are red and only the lines tell them apart. Each day an unknown sample waits. Without rinsing the loop everything turns yellow and nothing is learned.
- **Task board.** Three lines: atoms, flames, and five things to make at home and bring. They pay more than the sale box.
- **Hall.** Three made things stand in the showcase and visitors leave coins each morning, for different things only. The question has one try, and the answer is explained either way.
- **Yard.** Guess whether a balloon with a jar of gas rises, then watch it. Water the hydrangea with vinegar, plain or soda water and see the colour in the morning; Mariam asks for one. Bet on which of three nails rusts most.
- **Catalogue.** Four pages now: glassware, materials, electricity and metals, better glassware.

**Simplified.** Atoms have no hands and the colours are only to tell them apart; the atom table says so. The spectrum shows a few main lines, and the flame scene says the experiment is virtual and that only a teacher does it with fire. A hydrangea takes weeks to change colour, not a night. **A chemistry teacher should check** the lines, the hydrangea and the nails with zinc and copper.

**In the code.** `AtomBoard` has the atoms and the next step to any goal, `SchoolWork` the tasks, daily things and what is saved, `SchoolHouse` the rooms, `AtomBench`, `FlameBench`, `SchoolBoard` and `SchoolPick` the screens, `SchoolArt` the pictures.

**Checks.** `RunAtoms`, `RunSchoolPlaces` and `RunTaught` (`Assets/Editor/SchoolChecks.cs`) play it on the real screen; `SchoolRulesOnly` checks the rules without Play mode: every molecule, each atom task from 60 muddles, 39 days of samples. `CheckQueue` now stops at the first failure.
Passing with this code: these three and `RunShelf`, `RunNewStart`, `RunNewTables`, `RunInks`, `RunPigment`, `RunDouble`, `RunGlass` (600 random messes, now to sixteen recipes), `RunDevTests`, `RunCurrent`, `RunNewSchool`, and the older `RunWorkshopOpening`, `RunOneLab`, `RunMotion` and `RunCorner`. In the simulated quick game all recipes come after 34 minutes and everything is bought after 117; **coins still pile up after that**, and the school pays more on top.
Pictures: `Docs/connected-lab/phase-9.5/`.

**Not checked:** on a phone, with a person, and by a chemistry teacher.

### Phase 9.6 record (1 January 2027)

Built. The owner plays after all changes.

**How to try it.** In the Editor press Play, then **DEV: ტესტი**. Three entries open a separate test game: **9.6: საღამო და ძილი** (evening in the lab), **9.6: ღამე და სიზმარი** (ready for bed, with things made today) and **9.6: ყველა სიზმარი** (every dream can be seen from the bed).

- **Clock.** A small round clock with the sun, or the moon, moving over a hill, the hour and the day. It stands in the corner of every room and at the table. Tapping it offers to go to bed, also from the table.
- **Light.** The colour of the room changes little by little from morning gold to dusk and night. A patch of sunlight crosses the floor, and at night there is moonlight. Rain makes both fainter.
- **The day has a shape.** Orders are on the board in the morning. After dark nobody new comes; the pointer leads to the sale box if there is something to sell, and then to bed. A dish of salt water left out dries overnight, and the morning card says so.
- **Before bed.** The player chooses which of today's things to put under the pillow. That decides the dream.
- **Dreams.** Sixteen, one for each recipe. The bed floats with the cat on it, and the particles of that thing sleep around it. Touch or stroke them and they wake and do what they do: water leaves and salt cannot follow, green and violet balls form a cube, zinc goes into the water and copper takes its place. One short line ends it. Nobody has to touch anything: a dream ends by itself in 8 to 13 seconds, and a button wakes the player at once.
- **Morning.** A card shows who came to the sale box in the night, what they took and what they paid, what has dried, and how many orders wait.
- **What stays.** The first dream of each recipe gives one mastery point and lights a star on the garland over the bed. Dreams give no coins. A seen dream can be seen again from the bed window.
- **Bedroom.** A moon rug, a moon lamp, the star garland, and the cat asleep on the bed at night.

**Different from the proposal.** Nobody falls asleep at the table: the clock stops at 22:00 and waits, so nothing is ever cut short. If nothing was made that day there is no dream, only a quiet night.

**Simplified.** Particles have faces, and their sizes and colours only tell them apart. Each dream shows a few of them, and the water around them is often left out. The violet and blue dye molecules are drawn as flowers. **A chemistry teacher should check** the sixteen dreams and their lines.

**In the code.** `Dream` has the scenes and their rules, `DreamArt` the pictures, `DreamScreen` the dream, `BedWindow` the choice, the night and the morning card, `DayClock` the clock. `GlassLab` keeps what was made today and which dreams were seen; `LabAtmosphere` has the light.

**Checks.** `RunNight` and `RunDreams` (`Assets/Editor/DreamChecks.cs`) play an evening, three nights and all sixteen dreams on the real screen. `DreamRulesOnly` runs every dream 24 times without Play mode: atoms and charge stay the same from the first moment to the last, each ends by itself, and nothing leaves the picture.
Passing with this code: these two and `RunShelf`, `RunNewStart`, `RunAtoms`, `RunSchoolPlaces`, `RunNewTables`, `RunInks`, `RunPigment`, `RunDouble`, `RunTaught`, `RunGlass`, `RunDevTests`, `RunCurrent`, `RunNewSchool`, and the older `RunWorkshopOpening`, `RunOneLab`, `RunMotion` and `RunCorner`. They found one old mistake: a game that started over in the middle of a fade never showed its character card. That is fixed.

Pictures: `Docs/connected-lab/phase-9.6/`.

**Not checked:** on a phone, with a person, and by a chemistry teacher.

### Phase 9.7 record (1 January 2027)

Built. The owner plays after all changes.

**How to try it.** In the Editor press Play, then **DEV: ტესტი**. Two entries open a separate test game: **9.7: მორთე შენებურად** (the plain lab and 3000 coins) and **9.7: მეორე ოთახი** (a lab already decorated, with the second room and burners lit on the tables). In a normal game: **კატალოგი → მორთვა**.

- **Changing the lab in the lab.** The room stays in view and a list stands beside it. The player touches what should be different (a wall, the floor, a table, a lamp, a corner), or picks it from the list, and sees it in the room at once. Trying on is free. Only **იყიდე** costs coins, and what was not bought is gone after leaving.
- **What there is.** 8 walls, 7 floors, 6 kinds of table, 5 lights, 5 rugs, 5 garlands, 9 things to hang and 8 things for the corners. The wall clock shows the game's hour, and one garland is made of molecules. None of it changes how anything works.
- **Bought once.** A wall, floor or wood that was bought can be used in both rooms and on every table. A picture or a telescope is one thing: put somewhere else, it moves.
- **At the table too.** The blurred wall and the table top in the experiment view follow the choice.
- **The second room.** 320 coins open a passage in the side wall. Behind it are a tiled stove with a fire, a place for a third table (140 coins), two more hooks and two corners, and a cabinet that shows each of the sixteen recipes the player has made; the others are only shadows.
- **The room that was left goes dark.** Only the part the player is in is lit. In the other one the flames still burn, the glass has a faint shine, and the stove, the small lights and the glowing flask glow. Both are lit while a table is moved.
- **Coins.** All the looks cost 4215 coins together, which gives coins a use after the glassware is bought.
- **A single hint.** After five customers, when nothing more useful waits, the pointer once leads to the catalogue for this.

**Simplified.** The double table does not fit in the second room, so it stays in the first. Tables can stand in 18 of the 96 places tried there; the rest would close somebody's way.

**In the code.** `GlassLook` keeps what is owned and where it is, `LookArt` draws all of it, `GlassRoomLook` (a part of `GlassRoom`) puts it in the room and has the second room and the darkness, and `GlassStyle` is the screen. `GlassLab` has the wing, the third table and the way between the rooms. Old saves get the plain look.

**Checks.** `RunStyle` is the new route; `StyleRulesOnly` checks its rules without Play mode. Passed with the final code: `RunStyle`, `RunNewTables`, `RunNewStart`, `RunDevTests`, `RunNight`, `RunShelf`, `RunDouble`, `RunGlass`, `RunTaught`, `RunDreams`, `RunAtoms`, `RunSchoolPlaces`, `RunInks` (twice), `RunPigment`, `RunCurrent`, `RunNewSchool`, `RunWorkshopOpening`, `RunOneLab`, `RunMotion` and `RunCorner`. `RunInks` had failed once before with nothing under the finger for a moment. The cause is not known; the check now waits up to two seconds and writes down what was drawn, and it has not happened again.

Pictures: `Docs/connected-lab/phase-9.7/`.

**Not checked:** on a phone, and with a person who has not seen it.

### Phase 9.8 record (1 January 2027)

Built. The owner plays after all changes.

**How to try it.** In the Editor press Play, then **DEV: ტესტი**. Two entries open a separate test game: **9.8: საპონი და ბუშტები** (everything bought, soap chosen) and **9.8: დამხმარეები** (the three helpers on the table, a bath bomb chosen). In a normal game the new recipes are on the book's third page, **სახლისთვის**, and their materials in the catalogue.

- **Four everyday recipes, twenty in all.** Soap (warm olive oil, lye in small portions, then it sets in a dish). Soap bubbles (pure water and shavings of your own soap). A bath bomb (soda, citric acid and a few drops of oil, all dry). Coloured chalk (plaster and purple water; it warms by itself while it sets). They lean on earlier things: pure water, soda, the purple dye, the soap.
- **Three new ways to go wrong.** Too hot, the soap climbs out as foam. In tap water the soap turns to grey flakes, which is why it is pure water that is asked for. A bath bomb that meets water goes off early. Nothing of value is lost. Too much lye is not a failure: the guide asks for a little more oil.
- **Three helpers, late and small.** A magnetic stirrer (160), a measuring scoop that stops when the guide has what it asked for (120) and a fan over the dishes (200). They stand on the left of the table and move while they work. Measured by the rules: soap 29 → 19 s, crystals 35 → 26 s, purple dye 14 → 13 s. None of them makes anything by itself.
- **Everything around them.** Four jobs, four board orders, four dreams and four night customers; the shelf, the bedside, the cabinet and the garland hold twenty. The lens shows soap with one end for water and one for oil.
- **Coins.** In the simulated quick game all useful things are bought after about 2 hours and 100 makes, and by 3 hours about 2500 coins are left over. Looks cost 4215 coins, the second room 320, so there is something to save for after that.
- **Georgian.** All texts of the new lab and the school were read through. Wrong words were corrected, among them the hand warmer, the cooler, one rude-sounding pop and a quiz answer that said "breathed in" for "breathed out".
- **Lists for people.** [teacher-check.md](teacher-check.md) is in Georgian for a chemistry teacher, [phone-test.md](phone-test.md) is for a real phone.

**In the code.** `GlassHome.cs` (rules), `GlassGuideHome.cs` (the next move), `GlassBenchHome.cs` (the table), `GlassArtHome.cs` (pictures). Old saves and saves from 9.7 get room for the new things when they load.

**Checks.** `RunHome` (`Assets/Editor/HomeChecks.cs`) buys the materials and helpers in the catalogue, makes all four things with a finger on the real table, lets three of them go wrong, makes chalk and soap again with the helpers, and looks at the shelf, the bedside and the cabinet. `HomeRulesOnly` needs no Play mode. All seven rules-only checks pass, with 600 random messes that now lead to twenty recipes. All 21 routes pass with the final code: `RunHome` and the twenty named under Phase 9.7.

Pictures: `Docs/connected-lab/phase-9.8/`.

**Not checked:** a real phone, a person who has not seen it, a chemistry teacher, and a native proofreader for the Georgian.

**After the first look (owner, 1 January 2027).** The same people asked for water at every start. Visitors came in a fixed list, and with only water to make that left Mariam, Nika and Ana, always in that order. Now eight people can ask for water, each for a reason of their own, but only one of them comes (owner, same day: making water again and again was not fun). The next visitor is somebody with a wish that was never met yet, else whoever and whatever was here the longest ago, and chance decides among equals.

**The opening, one thing at a time (owner, same evening: "messy").** The owner had bought a filter and a lamp with the first coins; neither made anything new, so water was asked for again. The steps are now: (1) one person asks for clean water; (2) it is made, given, and pays 20; (3) nobody comes, the teacher and the arrow stay on the catalogue, and only the jar can be bought; (4) somebody wants carbon dioxide at once, and the table is already set to it; (5) the first jar is tried on the candle and kept, so it can be given; (6) from there the catalogue is open and points at the next useful piece. The teacher's words stay on the screen until three different things were sold, and a board order for water alone waits until then. Whoever already spent the first coins gets the jar for what is left. In later play a customer's wish also sets an idle table to that recipe.

### After the owner's first full play-through (1 January 2027)

The owner played all of Chapter 9 and listed what was confusing. What changed:

- **Hints.** They come within a second, stay nine seconds and come back after half a minute without progress. After six visitors only the arrow stays. When something is finished, the table says so and does not ask to begin again. While gas is collected it says how full the jar is and what to add.
- **The next wish stays on the screen.** A card under the clock shows the next thing to buy with its price, or the stars still missing. A tap opens the catalogue on the right page, so yeast is found.
- **Atoms.** Two free hands between joined atoms show a "+"; tapping one atom and then another joins them in any order. Two tasks a day, then the table says it is enough for today (going on is allowed). Atoms and flames take turns by the day.
- **Flames.** The table says what it is for (every metal has its own colour, like a fingerprint) and lights the current one of three steps.
- **The book** is a page of pictures with one chosen recipe beside it. **The shelf** shows only posted orders and things in stock.
- **What you gave matters.** Each of the 30 orders has a line about what came of it; the person tells it at the next visit, at school, or in the morning card.
- **Tapping** the far edge of a table or cabinet now uses it. Loading a save with another number of tables no longer throws errors.

### After five test players (2 January 2027)

Five agents with different characters played the same version one after another: a confused young beginner, an impatient player, an experienced gamer, a grinder and a casual player. What they met, and what changed:

- **Pouring** starts only where the hand stops; what is carried past a glass no longer drips into it. Until a recipe was made once, a wrong pour cannot spoil a finished thing. Later it can, and the table says what happened.
- **Less repetition.** One boiling gives two or three bottles of pure water, and runs faster; violet gives two or three as well. A red mark on the glass shows how much is enough.
- **Failures speak.** Colour made with tap water is labelled salty, too little of it says "add water", and a need on another tray page opens that page.
- **Taps.** A short tap in the joystick's area counts. A person has to be tapped on the body, so they no longer stand in the way of a table. The upper part of a tall thing uses it. The tap that ends a talk starts no walk.
- **Seeing the result.** The candle test and a finished molecule stay in sight about two seconds before a card. The morning card and a dream's last line no longer close on a stray tap.
- **The visitor's reminder** shows briefly during work; then only the way out stays gold. Visitors can be given what already lies in the sale box.
- **Money.** The box is sold only after a night that began in the evening. Prices stand in the book and on the shelf, upgrades say what they add, the tower is worth 125 and the copper key 165. School pays a little more. The book counts recipes and stars found.
- **The next card** says how many other things a recipe still needs, and sends to the atom table instead of only "school".
- **Friends** have three or four words of their own each, after the useful one.
- **Small things.** The cat by the table can be petted. The display case shows what stands in it (it was drawn behind the case). Its window fits all 20 goods. A day without experiments brings back an old one as a dream. The loop can be washed while the flame still burns. The day stands still in a dream.

#### What the test players left open, built (2 January 2027)

- **Inks.** The button "აღება" lay over the filter, so a finger met the button. It now stands above the filter, and the filter can be dragged away.
- **Decorating the bedroom** works like "მორთვა" in the lab: a panel at the side (furniture, wall, floor), everything is seen in the room before it is paid for, and touching a thing or the wall picks it. Things can be moved, put away and put back for free. With no free place left nothing is sold. Bought walls are now clearly coloured (before, the tint was hardly visible), and the cards show the real wall and floor.
- **The helper rests** for 14 seconds after a finished job: no words and no arrow. Not while the first steps are being learned.
- **Atoms stay** on the table with their bonds, also after the game is closed.
- **Elene** has the same curls in the room as in her portrait.
- **The far goal (owner's choice): a glass roof and a telescope, 2400 coins.** When every recipe is open, the card under the clock shows it with the coins saved. It can be seen in the room before it is paid for. The roof shows the sky of the hour. In the evening and at night, without rain, the telescope finds seven sights (Moon, Jupiter, Saturn, Mars, Betelgeuse, the Orion nebula, Andromeda). It gives no coins and no tasks.
- **Found while trying things by hand.** A tap on a wall or outside the room made the player shuffle about for up to 16 seconds; now they walk to the nearest floor and stop (under two seconds). The top of the task board counts as the board. The heart over the petted cat is at the cat. The goal card hides while decorating. The other things on the list (a tap in the joystick's area, a table with a person beside it, the top of the flame table, the red mark, a bottle carried past a glass) worked.

**Checks.** All passed with the final code on 2 January 2027: the eight rule checks and 21 runs in Play mode. New: `SkyRulesOnly`, `RunSky`, `RunOwnRoom` and `RunKept` in `Assets/Editor/SkyChecks.cs`. Not tried on a phone.

#### Next work (open on 2 January 2027)

Nothing is left from the list of the test players. Next is the owner's own play; what they find sets the next plan, and they decide about old saves then. Still to be judged by people: whether 2400 coins is the right price, and whether 14 seconds of rest feels right.

### Added to Phase 9.2 by the owner (31 December 2026)

After seeing the 9.1 table: the room looks nice, but the experiment has to stand out from it.

1. **A soft background.** Behind the table the wall, shelves, books and window are blurred or faded, so the glassware, liquids, tubes and flame are what the eye finds first. The cat stays sharp. Today only the shelves are paler, which is not enough. Done when every vessel and tube reads at a glance on a phone, also where a tube crosses a shelf.
2. **Night outside and inside.** When it is night in the game, it is night at the table too: dark sky in the window, a darker wall and table, and warm light from the lamp and the burner. Today only the view in the window changes, and only from 21:00; the rest stays as bright as by day. Evening should be a step between the two. The day's clock itself is Phase 9.6; this uses the hour the game already has.

## 15. Decisions still open

1. Whether old saves may start again. The new tables cannot hold the old benches; restarting is the proposal. The owner decides after playing, once all changes are built (said on 31 December 2026); do not ask before. Until then old saves keep the old workshop and only new games get the new lab.
2. How recipes explain themselves: name and formula always visible, with a tap for more, is the proposal.
3. Whether the day may end by itself without punishment.
4. Which people stay. The owner had no preference; 9.5 keeps all eight, in three places. Their play decides whether that is too many.
5. The first five minutes are built as proposed (9.2): one table, pure water made by hand, sold to the first customer, and the first piece bought. The owner's play decides whether they stay.

---

# Part C — Chapter 8, built and now history

The earlier "workshop first" direction and the records of phases 8.1 to 8.3. Part B replaces its plan.

Agreed by the owner on 31 December 2026: **the workshop is the game, and the school only supports it.** Details marked "open" below are not settled. Phase 8.1 is built.

## C1. Why

**Two games share one save.** The workshop is about building and connecting. The school lab is about making products and automating salt. Each has its own beginning, and they repeat each other:

| Repeated | Workshop | School lab |
|---|---|---|
| Filter and salt crystals | Taught in the opening | Taught again as "the first project" |
| Automation | Pipes, valve, hub, switch | Tube, tank, fan, packer |
| Big crystal | Seed crystal table | Crystal vat and growing shelf |
| Exhibition | Stage with five projects | Ana's wall, and Luka's three tables |
| Growing | Planter | Growing shelf, garden beds, flowers |
| What to do next | Project note and teacher | A separate order of hints and a request board |

## C2. The direction

> **You run an alchemist's workshop. You make parts with your own hands, connect them, and each one changes what your workshop can do.**

A feature belongs in the game if it does at least one of these:

1. It makes the workshop able to do something new.
2. It gives something made in the workshop a visible use.
3. It is a short, pleasant break that asks for nothing.

If it needs its own economy, tutorial or production line, it does not belong.

## C3. What happens to each part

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

## C4. The plan: Chapter 8, one workshop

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

## C5. Decisions

| # | Question | State |
|---|---|---|
| 1 | Is the workshop the main game? | **Agreed: yes** |
| 2 | What happens to the school lab's production line? | **Agreed: it no longer leads.** Hidden for new players as in section C3 |
| 3 | What is the player finally building? | Open. One idea: a large machine that uses water, heat, gas and grown materials, shown at a final exhibition |
| 4 | How long should the first release last? | Open. Suggested: 2–3 hours of new things, then free play |
| 5 | Does the old school campaign stay in Settings? | Open. Suggested: remove it; it stays in git at `324e034` |
| 6 | Who are the three testers, and when? | Open. Suggested: ages 13–16, one of whom does not play this kind of game |
