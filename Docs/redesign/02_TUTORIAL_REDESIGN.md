# 02 — Tutorial and first-time experience redesign

Status: planning document, 2026-12-02. This is the most detailed of the redesign docs. Nothing here has been built or tested. All timings are **design targets**; real timings come from the student tests in `11`.

---

## 1. Purpose

The current opening ends with a player who has mixed one thing and asks **"So what now?"** (see `00` §2). The new opening has to leave the player, by minute 15, with:

1. a **lab of their own**, with their finds visibly in it;
2. a **named goal** that is always on screen ("პირველი გამოფენა — 2/3", First exhibition 2/3);
3. a clear idea of **what coins buy**, because they have already bought something;
4. **one friend** who came to see their work;
5. a **choice** of what to do next, with nothing forcing them.

## 2. Rules for the whole opening

| # | Rule | Why |
|---|---|---|
| R1 | **No form before play.** Character creation moves to minute 4, as the "lab ID card". | First 30 s must be the world, not a registration screen. |
| R2 | **No forced tap sequences.** Nothing blocks input waiting for one specific tap, except the single drag in the hero demo. | The coach's forced taps feel like instructions, not play. |
| R3 | **Hints wait for hesitation.** A hint appears after 5 s of no useful input in the opening, and after 30 s later in the game. | Players who understand are never interrupted. |
| R4 | **Every step leaves something you keep.** A jar, a coin, a card, a friend, a board pin. | Pillar 2. |
| R5 | **One goal, one step, one trail.** Never two arrows, never two objectives. | Root cause 2 in `00`. |
| R6 | **No toast stacking.** Notifications queue, one at a time, never over a dialogue or a completion card. | The overwritten "Mission done" toast. |
| R7 | **Dialogue: at most 2 lines per page, at most 3 pages per conversation in the first 10 minutes.** | The current 5-line welcome is about 10 taps. |
| R8 | **The teacher always knows the current goal.** Tapping her offers „რა ვქნა ახლა?" ("What should I do now?") with a one-line answer. | A guaranteed recovery path. |
| R9 | **Safe virtual chemistry only.** All experiments are labelled as simulations, and the game shows no real-world amounts. | Project rule. |

## 3. Cast for the opening

| Character | Role in the opening | Notes |
|---|---|---|
| **The teacher** | Guide; gives the lab | Currently unnamed in code ("მასწავლებელი"). **Proposal:** name her **ქალბატონი ნათია** (Ms Natia) so players can refer to her. Decision needed; see §12. |
| **Ana** (ანა) | First friend; visits the lab | Existing classmate, interested in colours and pigments (`Classmates.cs:115`). |
| **Ketevan** (ქეთევანი) | Lab assistant; mentioned only | Runs storage; appears in chapter 1 after the exhibition. |
| **Luka** (ლუკა) | Cameo at the exhibition | Plants the rivalry for chapter 4. |

## 4. Minute-by-minute script

Each beat lists:
- what the player sees;
- what the camera does;
- what the player does;
- the exact lines (Georgian, with an English gloss);
- what they keep;
- where they might get confused, and how the game recovers.

Speaker abbreviations: **T** = teacher, **A** = Ana, **L** = Luka.

---

### Beat 0 — Boot (0:00–0:05)

- **Screen:** the FiraGO splash ("ქიმიის ლაბორატორია") fades straight into the live classroom. There is no main menu on first launch.
  - On later launches, a small **„გაგრძელება"** (Continue) card appears over the live classroom, with **„პარამეტრები"** (Settings).
- **Audio:** the morning classroom ambience fades in (existing synthesized bed), then birds outside.
- **Tech:** the existing `LabGame` boot path, without the character-creation call. `SaveVersion = 4`; a v3 save is ignored, so the player starts fresh (decision in `10`).

### Beat 1 — Morning classroom (0:05–0:30)

- **Screen:**
  - The classroom in warm morning light. The title **„ქიმიის ლაბორატორია"** is painted into the window glow for 3 s, then fades.
  - The player stands at the classroom door in a default coat, with a neutral look chosen at random from 4 presets. The real look is chosen on the ID card at minute 4.
  - The teacher is at her front bench, which holds a **tall flask on a tray**.
- **Camera:** starts at a slight zoom-in on the teacher's bench (about 1.2×), then eases out to the normal view over 1.5 s.
- **HUD:** **none** yet. No coins, no goal banner, no journal button. The joystick appears only when touched or after the hint below.
- **T (bubble over her head, no dialogue sheet):**
  - „ახალი მოსწავლე ხარ? მოდი, რაღაც საინტერესოს გაჩვენებ!"
  - *("You're the new student? Come here, I'll show you something interesting!")*
- **Player:** walks to the teacher. A soft **footprint trail** pulses from the player to the bench.
- **Confusion points:**
  - *Doesn't know how to move* → after 3 s with no movement, a ghost thumb appears in the bottom-left drawing a small circle, with the label „გადაადგილდი" ("Move"). Tapping the floor also walks (existing tap-to-walk).
  - *Wanders elsewhere* → allowed. After 20 s away, the teacher waves and repeats a shorter bubble: „აქეთ, აქეთ!" ("Over here!").
- **Keeps:** nothing yet; this beat is about the look of the world.

### Beat 2 — The hero demo: elephant toothpaste (0:30–2:30)

**Why this reaction:**
- It is the most dramatic *safe virtual* reaction already in the game: `Mixing.cs:98` peroxide + yeast → gas, and the `LabKits.cs:276` "სპილოს კბილის პასტა" (elephant toothpaste) entry.
- It needs no prior knowledge.
- It answers "why should I care about chemistry?" in a few seconds.

**2a. Entering the bench (0:30–0:40)**
- Arriving at the bench opens the **close-up bench scene** (the `BenchScene` framework, `04`). This is a full-screen painted bench, not a window.
- **Camera:** a quick push-in transition (0.4 s zoom plus fade), as if leaning over the table.
- **On the bench:**
  - a tall empty flask in the centre;
  - a dish of soap with a dropper of food colour already beside it;
  - the tray at the bottom with **two** items: a bottle **„წყალბადის ზეჟანგი"** (hydrogen peroxide) and a packet **„საფუარი"** (yeast).
  - A small chip top-right reads **„ვირტუალური ცდა"** ("virtual experiment").
- **T (bottom sheet, portrait left, 1 page):**
  - „ეს წყალბადის ზეჟანგია. ჩაასხი კოლბაში."
  - *("This is hydrogen peroxide. Pour it into the flask.")*

**2b. First drag (0:40–1:05)**
- **Player:** drags the peroxide bottle onto the flask, or taps the bottle and then the flask. The bottle tilts and pours, and the flask fills about a third, clear.
- The teacher squeezes in a few soap drops and colour herself (an automatic 0.6 s animation), so the player has only one action here.
- **Confusion:** if there is no drag after 5 s, the bottle bobs and a hand ghost drags it to the flask once. If there is still nothing after 10 s more, the label **„შეეხე ბოთლს"** ("Tap the bottle") appears. This is the only "forced" step in the opening (R2): the flask accepts only the peroxide.
- **T:** „ახლა — საფუარი. რას ფიქრობ, რა მოხდება?" *("Now the yeast. What do you think will happen?")*

**2c. The guess (1:05–1:20)**
- Three big round buttons above the tray (96 px). The guess is never graded harshly.

  | Button | Gloss |
  |---|---|
  | „არაფერი" | "Nothing" |
  | „ფერი შეიცვლება" | "The colour will change" |
  | „ქაფი ამოვა" | "Foam will rise" |

- **Tech:** the existing guess mechanic in `MixBenchUI`, now as big buttons in the scene.

**2d. The eruption (1:20–1:50)**
- **Player:** drags the yeast onto the flask.
- **Show (about 6 s):**
  1. A 0.5 s fizz builds.
  2. **Foam erupts** out of the flask's neck and coils over the bench in a thick coloured snake.
  3. The camera does a small upward shake and a slight zoom-out to fit the foam.
  4. A steam puff rises.
  5. Sound: a rising fizz, then a soft "whoomp", then crackling bubbles.
- **Molecule strip:** after the foam settles, the ChemFx strip slides in at the top, **twice the current size**: `2H₂O₂ → 2H₂O + O₂↑`. The O₂ molecules float up out of the foam.
- **Guess reaction:**
  - If the guess was "foam": T says „ზუსტად!" ("Exactly!") and a gold sparkle appears on the guess button.
  - Otherwise: T says „ხომ არ ელოდი?" ("Didn't expect that, did you?") with a smile. There is no penalty.

**2e. The explanation, after the effect (1:50–2:15)**
- **T (2 pages, 2 lines max each):**
  1. „ხედავ? საფუარმა ზეჟანგი წამებში დაშალა — წყლად და ჟანგბადად."
     *("See? The yeast broke the peroxide down in seconds, into water and oxygen.")*
  2. „ქაფი ჟანგბადის ბუშტუკებია. საფუარი კი კატალიზატორია — თვითონ არ იხარჯება."
     *("The foam is oxygen bubbles. And the yeast is a catalyst: it isn't used up itself.")*
- The word **„კატალიზატორი"** (catalyst) is underlined. Tapping it opens a one-card explanation (the existing `Curriculum` content). It is optional.

**2f. The first discovery card (2:15–2:30)**
- A **discovery card** rises from the bench (the redesigned version of today's gold card; see `05`):
  - the title **„აღმოჩენა! სპილოს კბილის პასტა"** ("Discovery! Elephant toothpaste");
  - a picture of the foam;
  - the formula;
  - **+25** ChemCoins, flying to a coin counter that **appears now for the first time**, top-right.
- Button: **„მშვენიერია!"** ("Wonderful!").
- **Keeps:** the first discovery (it goes into the collection), 25 coins, and the foam jar (see beat 3).
- **Tech:**
  - The reward is paid through `LabProgress` as today.
  - `Discoveries` gets `catalyst_foam` (the existing mix id).
  - The first discovery uses a fixed **25** instead of the current 5+3, a one-off opening bonus (see `03`).

### Beat 3 — "A student like you deserves a lab" (2:30–4:00)

**3a. The offer (2:30–2:45)**
- Back in the classroom view. The foam is still slowly settling on the teacher's bench, as a world prop for 60 s.
- **T (bottom sheet, 2 pages):**
  1. „ასეთ ცნობისმოყვარე მოსწავლეს საკუთარი ლაბორატორია ეკუთვნის."
     *("A student as curious as you deserves a lab of their own.")*
  2. „ჩვენს სკოლაში ერთი ცარიელი ოთახი დგას. წამოდი, გაჩვენებ!"
     *("There's an empty room in our school. Come, I'll show you!")*

**3b. The walk (2:45–3:15)**
- The teacher walks to the classroom's back door and stops at it. A footprint trail runs from the player to her.
- **Camera:** pans to the door for 1 s to show the destination, then returns to the player. It **never auto-walks** the player.
- **Confusion:** if there is no movement for 5 s, the trail brightens and the teacher waves. If the player wanders, the teacher waits indefinitely at the door. If the player taps her, she says „რა ვქნა ახლა?" → „შენს ლაბორატორიას გაჩვენებ — უკანა კარისკენ წამოდი." ("I'll show you your lab; come to the back door.")
- **Tech:** this replaces the hallway → lab trip of mission 5. The lab is reached through a classroom back door in the opening. Whether the existing personal lab room can be connected to the classroom directly, or needs a short hallway hop, is a `SchoolAreas` routing decision (see `07` §3 and `10`). **[Unknown]**: how cleanly a second classroom door fits the current classroom layout.

**3c. The empty lab (3:15–4:00)**
- **Screen:**
  - A small, dusty room (stage 1 of the lab, `07`), with sunlight through one window. In it:
    - one **work bench**;
    - an empty **discovery shelf** with 12 visible slots;
    - a **cork dream board** with a chalk sketch of the finished lab;
    - a few cardboard boxes.
  - Dust motes float in the sunbeam.
- **The moment:** the teacher sets a small jar of the foam on the shelf, in **slot 1**. It pops, and a little label appears: „სპილოს კბილის პასტა".
- **T (2 pages):**
  1. „ეს შენია. ყოველი აღმოჩენა აქ, თაროზე დაიდება."
     *("This is yours. Every discovery goes here, on the shelf.")*
  2. „ახლა მტვრიანია, მაგრამ ერთ დღეს მთელი სკოლა აქ მოვა სანახავად."
     *("It's dusty now, but one day the whole school will come here to see it.")*
- The dream board briefly glows. Tapping it shows the chalk sketch full-screen for 2 s: "this could be your lab".
- **Keeps:** **ownership.** The room's door sign changes from „საწყობი" ("storeroom") to „???-ის ლაბორატორია" ("???'s lab"), with the name filled in at beat 4.

### Beat 4 — The lab ID card, where the character is made (4:00–5:00)

- **T (1 page):** „ლაბორატორიას ბარათი სჭირდება. მოდი, გაგიკეთოთ!" *("A lab needs an ID card. Let's make yours!")*
- **Screen:** a full-screen **ID card editor** (screen type 2, `05`):
  - **Left:** a large live preview of the character (about 3× the world scale), with an idle animation.
  - **Right:** a single column of choices, each a row of large swatches (88×88):
    1. **„სახელი"** (Name): a text field prefilled with an empty placeholder „შენი სახელი" ("Your name"). There is also a dice button that picks a random Georgian first name, for players who don't want to type.
    2. **„კანი"** (Skin): 6 swatches.
    3. **„ვარცხნილობა"** (Hair style): 6 styles. **New:** the current build has no style choice.
    4. **„თმის ფერი"** (Hair colour): 8 swatches.
    5. **„ხალათის ფერი"** (Coat colour): 6 swatches.
  - **Bottom:** a preview of the printed card, showing the name, the portrait, the rank „ახალი მოსწავლე" (New student), and **„პირველი აღმოჩენა: სპილოს კბილის პასტა"** ("First discovery: elephant toothpaste").
  - A small toggle on the card: **„ქიმია უკვე ვიცი"** ("I already know chemistry"). It turns off beginner hints only (§8).
  - Primary button: **„ბარათის დაბეჭდვა"** ("Print the card").
- **Print moment:** the card slides out of a little printer animation and flies into the journal icon, which **appears now for the first time**, top-left (≡). The lab door sign updates to **„ნიკოლოზის ლაბორატორია"** ("Nikoloz's lab"), using the genitive form; see the tech note below.
- **Confusion:**
  - *Empty name* → the print button stays enabled. An empty name uses the dice result, so there is no error.
  - *Takes too long* → no timer.
- **Tech:**
  - Uses `PlayerAppearance`, plus a new hair-style field in the save.
  - **Georgian genitive.** Building "X-ის" from an arbitrary typed name is not always correct (names ending in -ი drop it: ნიკოლოზი → ნიკოლოზის; names ending in a vowel add -ს: ანა → ანას). **Proposal:** use the simple rule (ends in ი → replace with ის; ends in another vowel → add ს; consonant → add ის). Mark it as **[Unknown]** until a Georgian teacher reviews a sample of 30 names.

### Beat 5 — The goal is set (5:00–6:00)

- **T (2 pages; the most important lines in the opening):**
  1. „ორ კვირაში სკოლაში პირველი გამოფენაა. სამი ექსპონატი მოამზადე!"
     *("In two weeks the school has its first exhibition. Prepare three exhibits!")*
  2. „შენი ქაფი უკვე პირველი ექსპონატია. დანარჩენ ორს შენ თვითონ აღმოაჩენ."
     *("Your foam is already the first exhibit. You'll discover the other two yourself.")*
- **The goal banner appears** top-centre for the first time, sliding down:

  ```
  ┌────────────────────────────────────────────┐
  │  🏛  პირველი გამოფენა          ● ○ ○  1/3  │
  │      აღმოაჩინე ახალი რეაქცია მაგიდასთან     │
  └────────────────────────────────────────────┘
  ```

  The goal reads "First exhibition 1/3"; the step line reads "Discover a new reaction at the bench".
- The **dream board** in the lab gets three empty pin spots labelled „ექსპონატი 1–3" ("Exhibit 1–3"). The foam photo pins itself into spot 1.
- **"Two weeks" in game time** maps to the existing `SchoolCalendar`. The exhibition **does not wait for the date**: it triggers as soon as 3 exhibits are ready. The calendar line is flavour, with no deadline and no penalty. (Pillar 5: no rush.)
- **Keeps:** **the goal**, plus a place where its progress is physically shown (the board).

### Beat 6 — Free mixing in your own lab (6:00–9:00)

- **Screen:** the lab bench glows softly. The footprint trail leads from the player to it (2 m away).
- **The lab bench** opens the full mixing `BenchScene` with **7 starter jars**:

  | Jar | Gloss |
  |---|---|
  | ძმარი | vinegar |
  | საცხობი სოდა | baking soda |
  | ლიმონის წვენი | lemon juice |
  | წყალი | water |
  | ცარცი | chalk |
  | საფუარი | yeast |
  | შაქარი | sugar |

  All exist as reagents in `Mixing.cs:46-61`. Peroxide is used up for now and is restocked later. Made products (brine, syrup) appear as jars only once discovered, as today.
- **Free play:** any two jars into the flask, with a guess, then the show.
  - **New discoveries** add a jar to the shelf (pop and label) and pay coins (`03`): +10 for each first discovery.
  - **Repeats** pay +1 and say „ეს უკვე იცი" ("You already know this"). It is never an error.
  - **"Nothing happens"** results are also recorded once, as *„არაფერი არ მოხდა"* ("Nothing happened") cards. They teach that not every pair reacts, and they pay +2 the first time.
- **Hint system:**
  - If the player makes no new discovery for 60 s, a jar **wiggles**: one that forms a new reaction with something they have already used.
  - If nothing happens after 60 s more, the teacher (off-screen, voice bubble) says: „ძმარი და სოდა სცადე — ხმაურიანი წყვილია!" *("Try vinegar and soda; they're a noisy pair!")*
- **Exhibit 2 trigger:** the **first new discovery** in the lab bench counts as exhibit 2 candidate. The game asks once, with a small card: „ექსპონატად დავამატოთ?" ("Add it as an exhibit?"), with **„კი"** (Yes) and „სხვას ვიპოვი" ("I'll find another").
  - Choosing **Yes** pins it on the board, and the banner shows 2/3.
  - Choosing the other leaves the slot open. The next new discovery asks again.
  - **Exception:** if the player buys the cabbage indicator (beat 7) and makes a colour change, that colour discovery is offered as the exhibit **even if exhibit 2 is filled**, by replacing it. This is for Ana's beat (beat 8).
- **The second discovery** (whichever it is) triggers the shop beat.

### Beat 7 — Coins mean something: the first purchase (≈7:00–9:00)

Triggered by the second new discovery, about 7:00 by design target.

- **T (voice bubble, then the sheet when the player closes the bench):**
  1. „ქიმქოინები გროვდება! ახალი ხელსაწყოთი ახალ აღმოჩენებს გააკეთებ."
     *("Your ChemCoins are piling up! A new tool means new discoveries.")*
  2. „კედელზე შეკვეთის დაფაა — ნახე, რა გინდა."
     *("There's an order board on the wall; see what you want.")*
- The **order board** (the existing `PersonalLab` plan stand, re-skinned) glows. Tapping it opens a **full-screen catalogue** with exactly **3 items** (pictured, with a one-line promise each):

  | Item | Georgian name | Price | Promise (one line) | What it adds |
  |---|---|---|---|---|
  | Burner | „სანთურა" | 40 | „გაათბე და ნახე, რა შეიცვლება" ("Heat it and see what changes") | A **Heat** button on the mixing bench; heat-only results in `Mixing.cs` become reachable |
  | Cabbage indicator | „კომბოსტოს ინდიკატორი" | 40 | „სითხეები ფერს იცვლიან" ("Liquids change colour") | The `cabbage` jar; colour results |
  | Magnifier | „გამადიდებელი შუშა" | 30 | „ყველა რეაქციას მოლეკულებად დაინახავ" ("See every reaction as molecules") | Replays the molecule strip on any shelf jar (a shelf-tap feature) |

- **Pricing check:**
  - 25 (foam) + 2×10 (two discoveries) = **45**, so the player can afford exactly **one** item at this point.
  - Choice is the lesson.
  - Coins from repeats (+1) make the second purchase reachable within a few minutes of play.
  - Full simulation in `03`.
- **Purchase moment:** the item flies out of the catalogue into the lab and lands on a **fixed slot** beside the bench, glowing. There is no placement grid in the opening. A small card says: „ახალი: სანთურა — მაგიდაზე „გაცხელება" გამოჩნდა" ("New: burner; a 'Heat' button appeared on the bench").
- **Confusion:**
  - *Doesn't open the board* → after 30 s, the board pulses and the goal banner's step changes to „ნახე შეკვეთის დაფა" ("Look at the order board").
  - *Can't afford anything* (impossible by design if beat 6 played as above) → the catalogue shows **„კიდევ 5 ქოინი"** ("5 more coins") on each item, with no error.
  - *Wants to buy nothing* → allowed. Leaving the catalogue is fine; the banner step returns to discovery.
- **Keeps:** **the first purchase**, and the knowledge that "coins → tools → new discoveries".

### Beat 8 — Ana knocks (≈9:00–12:00)

Triggered 60 s after the first purchase, or at 11:00 at the latest.

- A knock sound. Ana appears in the lab doorway with an emote (`Emotes.cs`).
- **A (sheet, portrait of Ana):**
  - „გამარჯობა! შენ ხარ ახალი? ამბობენ, საკუთარი ლაბორატორია გაქვსო!"
    *("Hi! Are you the new one? They say you have your own lab!")*
- **The branch:**
  - **If the player bought the cabbage indicator:**
    - **A:** „ფერებს აკეთებ? მაჩვენე! მე ფერები ყველაზე მეტად მიყვარს."
      *("You make colours? Show me! I love colours more than anything.")*
    - The bench glows. The player mixes the cabbage indicator with vinegar or soda, gets a colour change, and Ana gasps (emote).
    - **A:** „ვაუ! ეს ექსპონატად წაიღე — ყველას მოეწონება." *("Wow! Take that to the exhibition; everyone will love it.")*
    - The colour result becomes **exhibit 2**, or replaces it (beat 6 rule). Ana becomes a friend, with the first heart on her card.
  - **Otherwise:**
    - **A:** „ფერებიც შეიძლება აქ? როცა ფერებს აღმოაჩენ, დამიძახე!"
      *("Can you do colours here too? When you discover colours, call me!")*
    - Ana leaves a **sticky note** on the dream board: „ფერები → ანა 🎨" ("Colours → Ana"). It becomes a later idea (see `03` Ideas page). Ana still becomes an acquaintance, with 1 heart.
- **Ana's exit line (both branches):**
  - „გამოფენაზე შევხვდებით!" *("See you at the exhibition!")*
- **Keeps:** **the first friend**, and the knowledge that classmates come to *you*.
- **Tech:** uses `Classmates.cs` (ana) and her friendship level.
  - Today, her first visit to the lab is triggered by the life-sim schedule, not the opening.
  - The opening needs a scripted visit (`Opening` component, `10`).

### Beat 9 — The first mini-investigation: "Which liquid is the acid?" (≈12:00–14:30)

This is exhibit 3. It is always the same in the opening, so the exhibition has a "research" piece and the player sees what research means.

- **Trigger:** once exhibit 2 is filled, the teacher appears in the lab doorway.
- **T (2 pages):**
  1. „მესამე ექსპონატი პატარა გამოკვლევა იყოს. სამი უცნობი სითხე მაქვს."
     *("Let the third exhibit be a small investigation. I have three unknown liquids.")*
  2. „ერთ-ერთი მჟავაა. გაარკვევ, რომელი?"
     *("One of them is an acid. Can you find out which?")*
- **The investigation** (in the mixing `BenchScene`, investigation mode; `04` §3):
  1. **Predict:** three bottles labelled **ა / ბ / გ** (A / B / C), each with a short description. The player taps the one they think is the acid. This is the existing `ResearchProjects` Predict stage. It is not graded.

     | Bottle | Description | Gloss | Truth |
     |---|---|---|---|
     | ა | „სუნი არ აქვს" | "No smell" | water |
     | ბ | „ცოტა მჟავე სუნი" | "A slightly sour smell" | vinegar |
     | გ | „ოდნავ მოლიპულია" | "A bit slippery" | baking-soda water (weak base) |

     The game has no soap reagent today, so bottle გ uses the existing `soda` reagent dissolved in water. This is new investigation data only, not a new reagent.

  2. **Test:** the tool depends on what the player owns.
     - **With the cabbage indicator:** a drop in each bottle; the acid turns red-pink, the base turns green.
     - **Otherwise:** the teacher lends a **pinch of soda**: the acid fizzes, and the others don't.
     - Either way it works, so **no purchase gate** blocks the opening.
  3. **See:** the results stand side by side in a 3-tube rack (the comparison scene).
  4. **Conclude:** „მჟავაა — ბ" ("The acid is B"), confirmed with one tap.
     - **T:** „ზუსტად. მჟავები სოდასთან შიშინებენ და ინდიკატორს აწითლებენ." *("Exactly. Acids fizz with soda and turn the indicator red.")*
     - If the player first picked wrong in Predict: **T:** „ვარაუდი შეცდა — ესეა მეცნიერება! ცდამ სიმართლე გვითხრა." *("The guess was wrong; that's science! The experiment told us the truth.")*
- **Keeps:**
  - exhibit 3, a photo of the 3-tube rack, pinned on the board;
  - +20 coins;
  - the **„მკვლევარი"** (researcher) stamp on the ID card.
- **Confusion:** every step has one obvious target. Hesitating 5 s pulses it.

### Beat 10 — The first exhibition (≈14:30–15:30)

- When the third exhibit pins, the board glows gold.
  - **Banner:** „პირველი გამოფენა — 3/3 ✓" ("First exhibition 3/3 ✓"), and the step reads „გამოფენის დარბაზისკენ!" ("To the exhibition hall!").
  - **T (bubble):** „მზად ხარ? გამოფენა იწყება!" *("Ready? The exhibition is starting!")*
- **A completion card** (the first one the player sees; format in `05`):
  - the title **„სამივე ექსპონატი მზადაა!"** ("All three exhibits are ready!");
  - an icon of the hall's doors;
  - the button **„წავიდეთ"** ("Let's go"), which starts the cutscene. **„ცოტა ხანში"** ("In a little while") is the secondary; the hall door glows, and the banner keeps the step.
- **The exhibition cutscene (about 30–40 s, skippable after first view):**
  1. Fade to the **exhibition hall**. Three spotlit glass cases hold the player's three exhibits as world props: the foam jar, the colour or reaction jar, and the tube rack.
  2. Classmates gather. Ana claps. **Luka** stands with crossed arms.
     - **L:** „არაუშავს… ახალბედისთვის." *("Not bad… for a beginner.")*
  3. The teacher steps forward.
     - **T:** „ჩვენს სკოლას ახალი ლაბორანტი ჰყავს!" *("Our school has a new lab assistant!")*
  4. **Rank-up:** the ID card flips; **ახალი მოსწავლე → ლაბორანტი** (New student → Lab assistant). A gold stamp hits the card.
  5. Reward: +50 coins, and a **trophy** (a little bronze flask) that goes to the lab's trophy spot.
- **Keeps:** the **first medium goal is complete**, the first rank, and the first trophy. The hall is now unlocked and remembers the three exhibits; they stay displayed.
- **Tech:** this replaces the `Reputation` ranks as a point threshold. The rank is now set by exhibitions (`03`).

### Beat 11 — The next goal and free choice (15:30–30:00)

- Back in the hall, the teacher sets the next goal.
  - **T (2 pages):**
    1. „შემდეგი გამოფენა — ელემენტების გალერეაა. სამყარო სულ რაღაც ასიოდე ელემენტისგან შედგება!"
       *("The next exhibition is the elements gallery. The world is made of only about a hundred elements!")*
    2. „ექსპონატები თვითონ აირჩიე — აი, რამდენიმე იდეა."
       *("Pick the exhibits yourself; here are a few ideas.")*
  - **Banner:** „ელემენტების გალერეა — 0/3" ("Elements gallery 0/3").
- **Three idea cards** (full-width, tap to see where):

  | Card | Gloss | Where | Content source |
  |---|---|---|---|
  | „ააწყვე პირველი ატომი" | "Build your first atom" | Atom forge in the classroom | `ActTwo.FirstAtoms` |
  | „აალე ცეცხლი ფერებად" | "Turn flames into colours" | Storage flame stand | `ActTwo.Flames` |
  | „დაეხმარე მარიამს მინერალებში" | "Help Mariam with minerals" | Mariam in the hallway | Existing Mariam story (`Classmates.cs:69`) |

  Each card shows a 1-line purpose. Tapping one sets the footprint trail; it never auto-walks.
- **The school opens:** hallway doors get signs and one-line purposes.

  | Sign | Gloss | Purpose |
  |---|---|---|
  | „სათავსო — ნივთიერებები და ხელსაწყოები" | Storage | Substances and tools |
  | „სათბური — მცენარეები და ხსნარები" | Greenhouse | Plants and solutions |
  | „სამკითხველო — წიგნები და ახსნები" | Reading corner | Books and explanations |
  | „გამოფენის დარბაზი — შენი ექსპონატები" | Exhibition hall | Your exhibits |

- **Optional systems arrive one at a time, each with a 1-line intro the first time:**
  - **Orders** on the noticeboard, optional: „შეკვეთები: დამატებითი ქოინები" ("Orders: extra coins").
  - **The journal's Ideas page**: at most 3 suggestions.
  - **The calendar and weather** (already in the game): no intro needed.
- **Guidance level changes:** idle hints now wait **30 s**, and show a "რა შემიძლია გავაკეთო?" ("What can I do?") card with the 3 ideas, **never an arrow**.

## 5. The opening on one page

| Time | Beat | Player has after it | First appearance of |
|---|---|---|---|
| 0:00 | Boot | — | — |
| 0:05 | Classroom | — | The world |
| 0:30 | Hero demo | Discovery 1, 25 coins | Coins counter, discovery card, bench scene |
| 2:30 | The lab | A lab, jar on shelf | The lab, the shelf, the dream board |
| 4:00 | ID card | Name, look, card | Journal |
| 5:00 | The goal | "First exhibition 1/3" | Goal banner |
| 6:00 | Free mixing | 2–4 discoveries | Hint wiggle |
| 7:00 | Catalogue | First purchase | Shop |
| 9:00 | Ana | First friend | Classmate visit, hearts |
| 12:00 | Investigation | Exhibit 3, researcher stamp | Research stages |
| 14:30 | Exhibition | Rank, trophy, hall | Completion card, rank |
| 15:30 | Next goal | 3 ideas, the school | Ideas page, orders, room signs |

**Count of systems the player meets in the first 10 minutes:** world, movement, bench, coins, discoveries, shelf, goal banner, journal, ID card, shop, friend = **11**, down from about 24 (`00` §3). XP, badges, rank title, orders, leaderboard, lessons, daily goals, mastery and the advanced quiz are **not** shown in the first 10 minutes.

## 6. Recovery from confusion (global rules)

| Situation | Detection | Response, in order (each step waits for the previous one to fail) |
|---|---|---|
| Player idle, opening (before 15:00) | No useful input for 5 s | 1. Target pulses → 2. A hand ghost demonstrates once → 3. The teacher says the step in one line |
| Player idle, later | No progress for 30 s | 1. The banner pulses → 2. A "რა შემიძლია გავაკეთო?" card with the 3 ideas, each with **„მაჩვენე"** ("Show me"): a camera pan plus a trail |
| Player lost between rooms | A trail target is in another room | The trail runs to the right door. The door glows. The trail continues inside. |
| Player taps the teacher | Any time | „რა ვქნა ახლა?" is always the first option → the current step in one line + **„მაჩვენე"** |
| Player closes the bench without finishing | Any bench | No penalty. The step stays. The bench glows faintly. |
| Player quits mid-opening | App backgrounded or killed | Saves at each beat boundary (§9). Resume at the start of the current beat. |
| Player repeatedly fails the guess | Any | Guesses never block. No "wrong" sound; the teacher reacts warmly. |
| Player ignores the goal entirely | 10+ minutes without progress | Nothing forces them. Ideas stay available; Ana or the teacher occasionally comments on the board. |

## 7. Accessibility in the opening

- Every drag also works as **tap the item, then tap the target**.
- Text is at least 18 ref-px, dialogue at 24 (`05`).
- No information is carried by colour alone. Exhibits on the board are numbered, and indicator colours also come with a label: „მჟავა / ნეიტრალური / ფუძე" ("acid / neutral / base").
- No timers and no fail states.
- Camera shake can be turned off in **„პარამეტრები"** (Settings); the foam eruption still plays without shake.

## 8. The "I already know chemistry" option

- This is a toggle on the ID card (beat 4), shown only on the first run.
- **It turns off:**
  - the 5 s hesitation hints;
  - the hand ghost;
  - the optional explanations' auto-open.
- **It never skips:** the lab, the goal, the shop or Ana. Those are the game, not the tutorial.
- It also changes the investigation's tone: the teacher says „ეს ალბათ იცი — ერთი წამით დაამტკიცე!" *("You probably know this; prove it in a second!")*.

## 9. Save points in the opening

The game saves after each beat boundary: 2f, 3c, 4, 5, each discovery, each purchase, 8, 9, 10. On resume:

- Mid-beat progress inside a bench is **not** saved. The beat restarts, which is at most about 1 minute lost.
- Beats 1–2 resume at the classroom with the teacher waving.
- After beat 3, the game always resumes **in the player's lab**. It is their home.

## 10. What is removed from the current opening

| Removed | Where it lives today | Replacement |
|---|---|---|
| Character creation first | `LabGame` boot → creation | ID card at minute 4 |
| 5-line welcome talk | `TeacherGuide.cs:54-64` | 2-line pages per beat |
| Coach forced taps | `UI/Coach.cs` | Hesitation hints (§6) |
| Coat closet step | `TutorialManager` | Removed. A default coat is worn; the coat colour is chosen on the ID card. |
| Act 1 chores (hazards, states of matter, steam) in the first hour | `World/ActOne.cs` | Moved or reused later (`03` §6) |
| Two toasts per completion | `Missions.Refresh` + `GameHUD.Notify` | Queued notifications + completion card |
| The waypoint labelled „მისია" | `GameHUD` | The footprint trail |
| Opt-in tour lesson about coins, the lab and the fair | `TeacherGuide.cs:76-89` | Shown through play in beats 3–7 |
| A badge in the first minute | `01a` screenshot | Badges stay internal or are removed (`03`) |

## 11. Acceptance criteria (for the slice build, before student tests)

These are **checks of the build**, not of players:

1. An automated check (`LabGameChecks`, a new opening path) walks beats 0–11 with simulated input and asserts:
   - each beat's state;
   - banner text;
   - that the coin total is at least 40 before the catalogue;
   - shelf jar count;
   - the rank after the exhibition.
2. No screen in the opening shows text below 18 ref-px. This is checked by a TMP scan in the check runner.
3. At most one overlay is open at any time. The check asserts this on every beat.
4. No notification is lost: the queue length is logged, and every queued message is shown.
5. Screenshots of every beat are captured to `Logs/LabScreens/opening-*.png` and reviewed by eye.

The **player** criteria are in `11` (≥80% can state the goal by minute 6, and so on).

## 12. Open decisions and unknowns

| # | Question | Proposal | Status |
|---|---|---|---|
| 1 | Teacher's name | „ქალბატონი ნათია" | **Needs your decision** |
| 2 | How the lab connects to the classroom | A back door from the classroom to the lab (shorter route) | **[Unknown]**, needs a layout check (`07`) |
| 3 | Genitive rule for typed names | The simple vowel rule (beat 4) | **[Unknown]**, needs review by a Georgian teacher |
| 4 | Whether elephant toothpaste reads as "safe" to parents and teachers | Labelled as a virtual experiment; no quantities or concentrations; the real classroom demo uses only low-strength peroxide under supervision, which the game does **not** mention | Proposal; get a teacher's opinion in the first test |
| 5 | Is 7 starter jars too many for beat 6? | Start with 7 and watch the first test | **[Unknown]** |
| 6 | Is 15 minutes to the first exhibition too long or too short? | A target, measured in `11` | **[Unknown]** |
| 7 | Do players understand that the foam is exhibit 1 automatically? | The board pin animation, plus the teacher's line in beat 5 | **[Unknown]**, test question in `11` |
