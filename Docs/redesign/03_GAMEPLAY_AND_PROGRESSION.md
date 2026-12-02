# 03 — Gameplay, progression and economy

Status: planning document, 2026-12-02. All numbers are **design targets** and **estimates**, calculated by hand from the content counts in the current code. They are not measured from play. The coin simulation (§7) must be re-run with real timings after the slice test.

---

## 1. Goal hierarchy

At any moment the player has exactly:

| Level | Count | Example | Where it is shown |
|---|---|---|---|
| **Dream** (long-term) | 1, for the whole game | „დიდი სამეცნიერო ბაზრობა" (Grand Science Fair) | The dream board's top card; the rank path on the ID card |
| **Goal** (chapter) | 1 | „ელემენტების გალერეა — 1/3" (Elements gallery 1/3) | The banner, top-centre |
| **Step** | 1 | „ააწყვე ჰელიუმის ატომი" (Build a helium atom) | The banner, second line |
| **Ideas** (optional) | At most 3 | An order, a classmate, a discovery hint | The journal's Ideas page only |

Rules:
- **Goal progress is always about exhibits.** An exhibit can be filled in several ways (§4), so the player chooses *how*. The step line shows the **nearest** unfinished option and changes whenever the player picks another one.
- **Optional things never sit on the HUD.** Orders, classmate requests and hints live only on the Ideas page.
- **Completion moment:** each exhibit filled gives a small card (`05` §5.6). Each goal completed gives the exhibition cutscene, a rank and the next goal.

## 2. Meters (after the redesign)

| Meter | What it means | Visible as | Earned by | Spent on |
|---|---|---|---|---|
| **ChemCoins** (ქიმქოინები) | Money | The coin counter, top-right | Discoveries, exhibits, orders, mysteries | Tools, decor, expansions |
| **Rank** (წოდება) | Who you are at school | The ID card, the lab door sign, classmates' lines | **Exhibitions only** | — |
| **Discoveries** (აღმოჩენები) | What you have found | The shelf, the periodic wall, the molecule rack, the collection book | First-time results in benches | — |
| **Friendship** (მეგობრობა) | Closeness with each classmate | Hearts on their card (0–5) | Helping, visiting, gifts, story steps | — |
| **Lab level** (ლაბორატორიის დონე) | How developed your lab is | The room itself (size, furniture, light) | Expansions bought with coins, after rank gates | — |

**Removed or hidden:**

| System | Current code | Decision |
|---|---|---|
| XP + daily XP goal ring | `GameSaveManager` fields, `GameHUD` | **Remove.** It unlocks nothing; ranks come from exhibitions now. |
| Teacher quests | `Progression/TeacherQuests.cs` | **Remove.** They duplicate orders and daily goals. |
| Daily goals with a streak | `UI/LabBoardUI.cs` | **Become optional "today's ideas"**, with no streak and no penalty. |
| Mastery | `LabProgress.AddMastery` | **Hidden**, internal. Used only for Grand Fair judge lines (§3.6) and hint choice. |
| Reputation as a number | `LabProgress` | **Hidden**, replaced by rank. Existing reputation hooks feed friendship or nothing. |
| Weekly leaderboard (fake rivals) | `WeeklyLeaderboardManager.cs` | **Remove from the HUD.** Luka's rivalry is a story, not a table. |
| Badges | `LabProgress` badges | **Merge into the collection book** as "stamps" on the ID card (at most 12). No pop-ups in the first hour. |

## 3. The journey: six chapters

Each chapter has:
- a **goal** (an exhibition with 3 exhibits);
- **5–7 exhibit options**, of which the player needs 3;
- a **new place or tool**;
- a **classmate story beat**;
- a **lab change**.

Exhibitions trigger the moment the third exhibit is pinned. There are **no calendar deadlines**.

### 3.1 Chapter 1 — „პირველი გამოფენა" (First exhibition)

- **Rank after it:** ლაბორანტი (Lab assistant)
- **Chemistry:** reactions you can see (gas, colour, heat); acids and bases.
- **Exhibit options:** elephant toothpaste (fixed, exhibit 1), any new mix result, a cabbage colour result, the "which liquid is the acid?" investigation (fixed, exhibit 3). The full script is in `02`.
- **New:** the lab (stage 1), the mixing bench, the first shop (3 items), the exhibition hall.
- **Classmate:** Ana (first friend).
- **Target time:** 0–15 min.

### 3.2 Chapter 2 — „ელემენტების გალერეა" (Elements gallery)

- **Rank after it:** ახალგაზრდა მკვლევარი (Young researcher)
- **Chemistry:** atoms (protons, neutrons, electrons), elements, the periodic table (first 12), flame colours.
- **Exhibit options (need 3):**

  | Option | Gloss | Content source | Location |
  |---|---|---|---|
  | „ჩემი პირველი ატომები" | My first atoms | Build 3 elements (`ActTwo.FirstAtoms`) | Atom forge (classroom) |
  | „უცნობი ყუთები" | Mystery boxes | Identify 3 samples (`ActTwo.Boxes`) | Storage |
  | „ფერადი ალი" | Coloured flames | 3 salts (`ActTwo.Flames`) | Flame and light bench |
  | „მარიამის მინერალი" | Mariam's mineral | Mariam story step 1–2 | Hallway, then storage |
  | „ექვსი ელემენტი" | Six elements | Build 6 elements (`ActTwo.Gallery`) | Atom forge |
  | „ცის ფერი" | Colour of the sky (optional, if flame bench owned) | One spectroscope match | Flame and light bench |

- **New:**
  - the atom forge becomes a hero bench (`04` §4);
  - the flame and light bench (a tool bought in the storage shop);
  - the storage shop with Ketevan;
  - the periodic wall in the lab (tiles fill as elements are built).
- **Classmate:** Mariam (minerals); Ketevan introduced.
- **Lab change:** the periodic wall is mounted (free, story reward).
- **Target time:** 0:15–1:30.

### 3.3 Chapter 3 — „მოლეკულების მოდელები" (Molecule models)

- **Rank after it:** გამოცდილი ქიმიკოსი (Experienced chemist)
- **Chemistry:** molecules, bonds, valence, formulas, simple shapes.
- **Exhibit options:**

  | Option | Gloss | Content |
  |---|---|---|
  | „წყლის მოლეკულა" | The water molecule | Build H₂O in the molecule builder |
  | „ნახშირორჟანგი" | Carbon dioxide | Build CO₂, and link it to the soda fizz discovery |
  | „მეთანის ოთხკუთხედი" | Methane's tetrahedron | Build CH₄ (shape snap) |
  | „ფორმულის თამაში" | Formula game | Name 5 molecules from formulas (existing `Curriculum` formula content as a bench mini-round) |
  | „ნიკას სუნთქვა" | Nika's breath | Nika story: why does limewater go cloudy? (research mystery) |
  | „სამი ბმა" | Three bonds | Build any molecule with a double bond |

- **New:**
  - the molecule builder (hero bench 3);
  - **the first lab expansion (stage 2)**, available to buy after the rank-up;
  - zones with slots begin (`07`).
- **Classmate:** Nika (inventor).
- **Target time:** 1:30–3:30.

### 3.4 Chapter 4 — „რეაქციების ფესტივალი" (Reaction festival)

- **Rank after it:** ახალგაზრდა მეცნიერი (Young scientist)
- **Chemistry:** reaction types (synthesis, decomposition, exchange, neutralisation), balancing (as a step inside mixing), reaction rates.
- **Exhibit options:**

  | Option | Gloss | Content |
  |---|---|---|
  | „ოთხი ტიპი" | Four types | One discovery of each reaction type (category exists: `ReactionCategory`) |
  | „გაწონასწორებული" | Balanced | Balance 3 equations after discovering them (absorbs the balance kit) |
  | „სწრაფი და ნელი" | Fast and slow | Rate comparison with powder versus lump and warm versus cold (absorbs compare and speed) |
  | „ნიკას ბატარეა" | Nika's battery | Research mystery "Why did Nika's battery die?" (absorbs the battery kit) |
  | „ბუშტი" | The balloon | Gas from a reaction inflates a balloon (absorbs the valve kit) |
  | „ლუკას გამოწვევა" | Luka's challenge | Beat Luka's 3-question reaction quiz, a friendly rivalry |

- **New:**
  - balancing and rate steps inside the mixing bench;
  - Luka's rivalry storyline;
  - **lab expansion 2** (stage 3).
- **Classmates:** Luka; Giorgi (overcoming fear: he watches *your* safe experiments).
- **Target time:** 3:30–6:30.

### 3.5 Chapter 5 — „სათბური და კრისტალები" (Greenhouse and crystals)

- **Rank after it:** stays ახალგაზრდა მეცნიერი. This chapter is a "breadth" chapter: no rank change, but it gives the biggest lab content.
- **Chemistry:** solutions, solubility, saturation, crystals, concentration, pH numbers.
- **Exhibit options:**

  | Option | Gloss | Content |
  |---|---|---|
  | „ჩემი კრისტალი" | My crystal | Grow a crystal in the solutions bench (time-lapse, `04` §7) |
  | „ნაჯერი ხსნარი" | Saturated solution | Find the saturation point at two temperatures (absorbs thermo) |
  | „pH-ის ცისარტყელა" | pH rainbow | Make 6 tube colours with the indicator (colour lab) |
  | „ფერების რბოლა" | Colour race | Chromatography of Ana's ink (colour lab, absorbs chromatography) |
  | „სათბურის ორთქლის ბორბალი" | The greenhouse steam wheel | Reuses the Act 1 steam wheel as a heat exhibit (`ActOne.cs` content) |
  | „მცენარის ნიადაგი" | Plant soil | The greenhouse pH mystery: why is the basil yellow? |

- **New:**
  - the solutions and crystals bench (hero 5);
  - the colour lab (hero 4), if it was not already bought;
  - the greenhouse story.
- **Lab change:** a crystal display corner.
- **Target time:** 6:30–10:00.

### 3.6 Chapter 6 — „დიდი სამეცნიერო ბაზრობა" (Grand Science Fair)

- **Rank after it:** სკოლის ლეგენდა (School Legend)
- **Chemistry:** everything; the "olympiad" questions (the parked advanced quiz floor returns here as an optional exhibit).
- **Exhibit options:**

  | Option | Gloss | Content |
  |---|---|---|
  | „ჩემი დიდი გამოკვლევა" | My big investigation | A 4-stage research of the player's choice from 3 topics |
  | „ოლიმპიადა" | Olympiad | 10 advanced questions (`ChemChallengeUI` content, redesigned) |
  | „საუკეთესო ხუთეული" | Top five | Choose your 5 favourite discoveries for the fair stand |
  | „ლევანის ექსპედიცია" | Levani's expedition | Professor Levani's visiting mystery (Thu/Fri visitor) |
  | „მთელი სკოლის დახმარება" | Helping the whole school | Reach 3 hearts with 4 classmates |

- **The fair:**
  - Judges' lines reference the player's actual history (hidden mastery, the top discoveries, friends).
  - There is no fail state. **Every** fair ends with the win, but the ceremony text varies (three tiers of praise).
- **Ending:**
  - the golden lab (stage 4 finishing touches);
  - the School Legend stamp;
  - credits over a montage of the player's exhibits.
- **Free play continues:** orders, remaining discoveries, decor, and the Ideas page with leftovers.
- **Target time:** 10:00–15:00 (soft range 12–18 h including side content).

## 4. How exhibits work (system rules)

- An **exhibit option** is a small objective defined in data. It has:
  - an id;
  - a title;
  - a one-line purpose;
  - a location (for the trail);
  - a `Done` test.

  It is the existing `MissionStep` shape: `Text`, `Done`, `Target`.
- Completing an option:
  1. pins a **photo** on the dream board;
  2. places a **world prop** in the lab (a jar, a model or a crystal);
  3. pays coins;
  4. shows the small completion card.
- The **third** pinned exhibit triggers the exhibition, even if more options are open.
- Options left unfinished stay available as **Ideas** after the chapter ends, so nothing is lost.
- **Technical mapping:** a new `Chapter` record holds `Goal` → a list of `Exhibit` options (`MissionStep`-like). `Missions.cs` stays as the engine; the chapter list replaces the flat `Missions.All` order (`10`).

## 5. Ranks

| Rank | Georgian | Earned at | What changes |
|---|---|---|---|
| 0 | ახალი მოსწავლე (New student) | Start | — |
| 1 | ლაბორანტი (Lab assistant) | Chapter 1 exhibition | The hall unlocks; school rooms get signs; orders appear |
| 2 | ახალგაზრდა მკვლევარი (Young researcher) | Chapter 2 exhibition | Research mysteries appear; Ketevan sells more |
| 3 | გამოცდილი ქიმიკოსი (Experienced chemist) | Chapter 3 exhibition | Lab expansion 2 can be bought; Luka notices you |
| 4 | ახალგაზრდა მეცნიერი (Young scientist) | Chapter 4 exhibition | The greenhouse story; expansion 3 |
| 5 | სკოლის ლეგენდა (School Legend) | Grand Fair | Golden lab, ending |

The existing rank titles in `LabProgress` change to these five. The rank is shown:
- on the ID card;
- on the lab door sign („ლაბორანტ ნიკოლოზის ლაბორატორია", Lab assistant Nikoloz's lab; **[Unknown]** whether the rank prefix reads naturally in Georgian, to review);
- in classmates' greetings.

## 6. Recycling current content

| Current content | Where it goes |
|---|---|
| Act 1: hazards, states of matter | **Cut** from the main path. The states-of-matter visuals become explanation cards unlocked by the ice/steam discoveries in the solutions bench. |
| Act 1: steam wheel | Chapter 5 exhibit option |
| Act 2: first atoms, boxes, flames, gallery | Chapter 2 exhibit options (as listed) |
| 40 mixes | Chapters 1, 4 and spread throughout |
| 14 kits | 6 hero benches (`04`); 7 kits folded in, gas postponed |
| 7 research projects | Research mysteries in chapters 2–6, one per classmate where possible |
| Lessons (34 decks) | Explanations, unlocked by discoveries, found in the journal and the reading corner |
| Advanced challenges | Chapter 6 olympiad |
| Personal lab catalogue | The shop (tools: chapter-gated; decor: always) |
| Classmate stories | Chapter beats as listed |
| Orders | Optional coins source from rank 1 |

## 7. Economy

### 7.1 Income (proposed values)

| Source | Coins | Notes |
|---|---|---|
| First discovery: reaction (mix) | 10 | Today: 5 + 3 guess bonus |
| First discovery: correct guess | +2 | Small; guessing is for curiosity, not money |
| First "nothing happens" result | 2 | Teaches that not every pair reacts |
| Repeat of a known result | 1 | Not zero, so play never feels wasted; too small to farm |
| First atom built | 8 | Per element (12 in chapter 2, more later) |
| First molecule built | 12 | |
| First flame or spectrum match | 10 | |
| First crystal or saturation result | 12 | |
| Exhibit pinned | 15 | In addition to the activity's own reward |
| Research mystery solved | 30–50 | Grows by chapter |
| Order (noticeboard) | 8–20 | **At most 3 per in-game day**; they refresh by the in-game calendar |
| Exhibition reward | 50 / 100 / 150 / 200 / 250 / 500 | Chapters 1–6 |
| The opening bonus | 25 | Elephant toothpaste only |

**Checked in `HANDOFF.md`:** today the day follows the **real local clock**. `GameSaveManager.Today` = `SchoolCalendar.Now.Date` drives orders, daily goals and teacher quests, and the time of day follows the real hour. **Required change (Phase 2):** a play-time day (for example, 1 in-game day = 8–10 real minutes of play), so that **no mechanic needs a daily login**.

### 7.2 Sinks (proposed prices)

| Item | Price | Chapter available | Type |
|---|---|---|---|
| Burner (Heat on the mixing bench) | 40 | 1 | Tool, unlocks content |
| Cabbage indicator | 40 | 1 | Tool, unlocks content |
| Magnifier | 30 | 1 | Tool, quality of life |
| Flame and light bench | 80 | 2 | Tool (hero 6) |
| Spectroscope add-on | 60 | 2 | Tool |
| Molecule kit | 90 | 3 | Tool (hero 3; the atom forge is free in school) |
| **Lab expansion 1** (stage 2) | 300 | 3 (after rank 2) | Room |
| Colour lab | 120 | 4 | Tool (hero 4) |
| **Lab expansion 2** (stage 3) | 600 | 4 (after rank 3) | Room |
| Solutions and crystals bench | 150 | 5 | Tool (hero 5) |
| **Lab expansion 3** (stage 4) | 900 | 5 (after rank 4) | Room |
| Decor items | 20–250 | Always | Cosmetic (existing catalogue, re-priced) |
| Floor and wall styles | 60–200 | Always | Cosmetic (existing) |

### 7.3 Simulation: content-driven income per chapter (hand estimate)

Assumptions:
- The player does about 70% of the optional content in each chapter.
- 3 orders per in-game day.
- About 6 in-game days per hour of play.
- Repeats earn about 10 coins per hour.

| Chapter | Content income | Orders | Exhibits + exhibition | Total earned | Required spend (tools + expansion) | Left for decor |
|---|---|---|---|---|---|---|
| 1 (0:00–0:15) | 25 + 4×10 + 2×2 + 20 = 89 | 0 | 3×15 + 50 = 95 | **≈184** | 40 (one tool) | ≈144 |
| 2 (0:15–1:30) | 12×8 + 3×10 + 3×10 + 30 (Mariam) + 8×10 (new mixes with tool) = 266 | ≈7 days × 2 × 12 ≈ 170 | 45 + 100 = 145 | **≈580** | 40 (second ch1 tool) + 80 + 60 = 180 | ≈400 |
| 3 (1:30–3:30) | 15×12 + 6×10 + 40 (Nika) = 280 | ≈12 days × 2 × 12 ≈ 290 | 45 + 150 = 195 | **≈765** | 90 + **300** = 390 | ≈375 |
| 4 (3:30–6:30) | 15×10 + 3×10 (balance) + 40 (battery) + 30 (Luka) = 250 | ≈18 days × 2 × 14 ≈ 500 | 45 + 200 = 245 | **≈995** | 120 + **600** = 720 | ≈275 |
| 5 (6:30–10:00) | 12×12 + 10×8 + 50 (greenhouse) + 30 (wheel) = 304 | ≈21 days × 2 × 16 ≈ 670 | 45 + 250 = 295 | **≈1,270** | 150 + **900** = 1,050 | ≈220 |
| 6 (10:00–15:00) | 100 (olympiad) + 50 (investigation) + 50 (Levani) = 200 | ≈30 days × 2 × 18 ≈ 1,080 | 45 + 500 = 545 | **≈1,825** | 0 | ≈1,825 (decor, golden finishes) |

Reading the simulation:
- **Every expansion is affordable within its own chapter.** This is so, even if the player skips about 30% of optional content and spends some on decor.
- **Orders become the main income from chapter 3.** This is acceptable only because they are capped, optional and refreshed by **play time**. **Risk:** if players ignore orders, expansion 3 could take about 2 extra hours. Mitigation: if a player has fewer than 50% of the expansion price at the chapter's rank-up, the exhibition reward adds the difference up to a floor. Mark as a tuning option.
- **Chapter 6 is coin-rich by design** (decor and golden finishes). The ending must not depend on money.
- **[Unknown]:** actual minutes per discovery and per order. These numbers are **estimates**, to be replaced by slice-test data.

### 7.4 Daily player simulation (estimates)

| Player | Session | Days to first exhibition | Days to chapter 3 | Days to Grand Fair |
|---|---|---|---|---|
| Light | 10 min/day | 2 | ≈9 | ≈72–108 |
| Typical | 30 min/day | 1 | ≈3 | ≈24–36 |
| Binge | 2 h on a weekend | Same session | Same session | ≈6–9 weekends |

- No day is "lost" by not playing.
- No energy, no timers, no streaks.
- **[Unknown]:** whether a 72+ day path is too long for light players. If tests show drop-off before chapter 3, shorten chapters 4–5 (fewer exhibits needed, larger exhibition rewards) rather than adding pressure mechanics.

## 8. Reasons to return (without pressure)

1. **An unfinished goal** that is always visible: the exhibition at 2/3.
2. **The lab** to look at and decorate. Seeing it grow is its own pull.
3. **Classmate stories** with a next step ("Mariam found something…").
4. **In-game calendar events** (existing weather and calendar), such as a rainy-day greenhouse mood or Levani's Thursday visit. These are flavour, never "come back or lose it".
5. **Today's ideas** in the journal: up to 3 light suggestions that change each in-game day.

**Explicitly not used:** streaks, login rewards, energy, timers that complete while away, notifications pushing return, and any "you'll miss out" message.

## 9. The Ideas page (journal)

- Up to **3** cards. Each has a 1-line purpose, a reward hint and **„მაჩვენე"** (Show me: camera pan plus trail).
- **Source priority:**
  1. unfinished exhibit options of the current goal;
  2. a classmate's next story beat;
  3. the best open order;
  4. a discovery hint ("ცარცი და ლიმონი ჯერ არ გიცდია", "You haven't tried chalk and lemon yet").
- It is never shown on the HUD. The banner shows only the goal and step.

## 10. Friendship

- Each classmate (Nika, Mariam, Ana, Luka, Giorgi) has 0–5 hearts. Ketevan and Levani are mentor figures and have no hearts.
- **Earned by:**
  - visiting their spot (once per in-game day, +small);
  - completing their story beats (+1 heart each);
  - showing them a discovery they care about (Ana: colours; Mariam: minerals; Nika: electricity; Luka: speed; Giorgi: anything *safe and calm*);
  - gifting a made product (existing gift logic in `Classmates.cs`, if present; **[Unknown]**, check in Phase 7).
- **Rewards:**
  - a classmate visits your lab;
  - they leave a decor gift at 3 hearts;
  - their mystery becomes available at 2 hearts;
  - they cheer at your exhibitions (their emote and line change with hearts).

## 11. Chemistry learning flow

The rule is **phenomenon → name → explanation → practice**, and the player never meets them in reverse.

1. **Phenomenon:** something happens on the bench.
2. **Name:** the discovery card names it in one line with a formula.
3. **Explanation:** an optional card in the journal, unlocked by that discovery (existing `Curriculum` decks are split into per-discovery cards).
4. **Practice:** exhibits and mysteries ask the player to *use* the idea ("which liquid is the acid?"). They never ask the player to recite it.

Grade mapping (for teachers; see `04` for each bench):

| Grades | Main content | Chapters |
|---|---|---|
| 7–8 | Observable reactions, acids and bases, states, atoms | 1–2 |
| 8–9 | Elements, molecules, formulas | 2–3 |
| 9–10 | Reaction types, balancing, rates | 4 |
| 10–11 | Solutions, concentration, pH | 5 |
| 11–12 | Mixed, olympiad level | 6 |

**[Unknown]:** an exact match to the Georgian national curriculum standard. It needs a review by a chemistry teacher before release.
