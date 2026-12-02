# 04 — Chemistry activity redesign (six hero benches)

Status: planning document, 2026-12-02. All activities are **virtual simulations**. No screen gives real-world quantities, concentrations or procedures for hazardous materials. The wireframes are layout intentions at the 1280×720 reference, not final art.

---

## 1. From 14 windows to 6 benches

| Current kit / screen | Decision | Goes into |
|---|---|---|
| Mixing (`MixBenchUI`) | **Hero 1** | Mixing bench |
| Balance | Fold | Mixing: "balance it" step after a discovery |
| Valve | Fold | Mixing: gas inflates a balloon on the flask |
| Compare | Fold | Mixing: "vary" mode (side-by-side flasks) |
| Speed | Fold | Mixing: powder vs lump, warm vs cold |
| Atom forge | **Hero 2** | Atom forge |
| Molecule builder | **Hero 3** | Molecule builder |
| pH potions / indicator | **Hero 4** | Colour lab |
| Chromatography | Fold | Colour lab: "colour race" mode |
| Solution pot | **Hero 5** | Solutions and crystals |
| Thermostat | Fold | Solutions: the heat dial |
| Membrane | Fold | Solutions: "filter and separate" mode |
| Flame test / analysis | **Hero 6** | Flame and light |
| Spectroscope | Fold | Flame and light: a view mode |
| Battery | Research | Chapter 4 mystery "Nika's battery" |
| Gas pressure | **Postpone** | Not in the redesign scope |

The data and judge logic of every kit (`Progression/Kits.cs`, `LabKits.cs`, `Mixing.cs`) is **kept**. Only the view and the interaction layer are new.

## 2. The `BenchScene` framework (shared by all six)

```
┌──────────────────────────────────────────────────────────────────────┐
│ ←  [bench name]                                    [📖 book]  [⚙]   │ ← 88×88 icons
│                                                                      │
│            ┌─────────────────────────────────────┐                   │
│            │                                     │                   │
│            │     EXPERIMENT STAGE (~60%)         │   [model chip]    │
│            │     big flask / atom / tubes        │                   │
│            │                                     │                   │
│            └─────────────────────────────────────┘                   │
│   [guess / mode buttons, 96 tall, appear only when needed]           │
│ ┌──────────────────────────────────────────────────────────────────┐ │
│ │  TRAY: ingredient or tool slots, ≥ 96×96, scroll sideways        │ │
│ └──────────────────────────────────────────────────────────────────┘ │
└──────────────────────────────────────────────────────────────────────┘
```

**Rules:**
- **Full screen.** It opens with a 0.4 s push-in from the world, has no dark backdrop and replaces the world view.
- **One overlay at most:** a discovery card, a guess row or one explanation card. A second one waits in the queue.
- **Input:** drag-and-drop, with **tap-to-select then tap-target** always working.
- **Back (←)** always returns to the world at the same spot. Nothing is lost except an unfinished single attempt.
- **Book (📖)** opens the collection filtered to this bench.
- **Model chip:** a small tag on the stage, e.g. „ბორის მოდელი — რეალურად ელექტრონები ღრუბელს ჰგავს" ("Bohr model; real electrons are more like a cloud"). Tapping it opens one explanation card.
- **„ვირტუალური ცდა"** ("virtual experiment") is a permanent small label on every bench.
- **Discovery card** (shared): a picture, a name, the formula, the reward and one line of "why". The ChemFx molecule strip plays above it at **2×** the current size.
- **Failure is funny, never punishing.** No lives, no score loss, no red error screens. Wrong builds wobble, puff or fizzle with a light sound.
- **Performance target:** 60 FPS on a mid-range Android, at most 1 full-screen particle system at a time. **[Unknown]** until tested on a device (`11`).

**Investigation mode** (research mysteries, used by any bench):
- A stage banner shows **ვარაუდი → ცდა → შეცვლა → დასკვნა** (Predict → Run → Vary → Conclude), the existing `ResearchProjects` stages.
- The stage shows **two or three** setups side by side for comparison.
- The conclusion is a choice among 2–3 statements. Every choice gets a reply. Only the correct one pins the exhibit, and retry is instant.

---

## 3. Hero 1 — Mixing bench („შერევის მაგიდა")

**Current problems:**
- A dense window with tiny jars and ~10 px text (screenshot 61).
- The reaction strip overlaps the jar grid.
- The "NEW!" card covers everything.
- Prices sit on jars.
- The guess is a small row.

**Layout:**

```
┌──────────────────────────────────────────────────────────────────────┐
│ ←  შერევის მაგიდა                      [🔥 Heat] [📖]          [⚙]   │
│                     ┌──────────────┐                                  │
│     [jar A slot]    │   BIG FLASK  │    [jar B slot]                  │
│        ○            │   (liquid)   │        ○                         │
│                     └──────────────┘                                  │
│              burner (if owned) under the flask                       │
│    [ არაფერი ]   [ ფერი ]   [ აირი ]   [ ნალექი ]   [ სითბო ]          │ ← guess row (96)
│ ┌──────────────────────────────────────────────────────────────────┐ │
│ │ [ძმარი] [სოდა] [ლიმონი] [წყალი] [ცარცი] [საფუარი] [შაქარი]  ▶     │ │ ← jars 112×112
│ └──────────────────────────────────────────────────────────────────┘ │
└──────────────────────────────────────────────────────────────────────┘
```

The guess buttons read: nothing, colour, gas, precipitate, heat.

**Interaction:**
1. Drag jar 1 to the flask: it pours.
2. Drag jar 2 to the flask: the guess row slides up.
3. Tap a guess.
4. Watch the reaction.
5. Optionally press Heat (if the burner is owned) before step 2.

**Feedback by sign** (`MixSign`):

| Sign | Show |
|---|---|
| Gas | Bubbles; foam for big reactions; a balloon puffs if the valve add-on is owned |
| Colour | A colour bloom that spreads from the pour point |
| Precipitate | "Snow" falling and settling at the bottom |
| Heat | A heat shimmer, the flask glows orange, a thermometer pops up |
| Nothing | A gentle "plip"; the liquids just mix; the card says „არაფერი არ მოხდა" ("Nothing happened") |

**Folded modes (unlocked by chapter):**
- **Balance it** (chapter 4): after a discovery, the equation appears with coefficient spinners. Atoms are counted visually on both sides (left and right bars fill). Correct → +5 and a "balanced" stamp. This uses the balance kit's judge.
- **Vary** (chapter 4): two flasks side by side, one variable changed (powder vs lump, warm vs cold). A race bar shows which finishes first. This uses the compare and speed kit logic.
- **Balloon** (chapter 4): gas reactions inflate a balloon on the flask's neck. Its size depends on the amount of gas. This uses the valve logic.

**Educational goal:** observable signs of reactions; reactants and products; a catalyst (chapter 1); conservation and balancing (chapter 4); rates (chapter 4).

**Failure and retry:** there is no failure, only "nothing happened" (which is also a discovery once) and repeats.

**Rewards:** see `03` §7.1. Each new result puts a jar on the shelf.

**Touch:** jars 112×112, guess buttons 96 tall, the flask target is about 300×380 (very forgiving).

**Complexity:** low in chapter 1, medium in chapter 4.

**Model chip:** „ფორმულა ამარტივებს: ხსნარში იონებია" ("The formula is simplified: the solution actually holds ions"), shown on ionic results.

---

## 4. Hero 2 — Atom forge („ატომების სამჭედლო")

**Current problems:**
- It opens on top of a second dimmed window (screenshot 64).
- The particle buttons are small.
- The result is a text line.

**Layout:**

```
┌──────────────────────────────────────────────────────────────────────┐
│ ←  ატომების სამჭედლო                                 [📖]      [⚙]   │
│          ┌─────────────────────────────┐      ┌────────────────┐     │
│          │   orbit rings (2–3 shells)  │      │  ELEMENT CARD  │     │
│          │        ( nucleus )          │      │   He  Z=2      │     │
│          │   electrons on shells       │      │   „ჰელიუმი"     │     │
│          └─────────────────────────────┘      │  p 2  n 2  e 2 │     │
│                                              └────────────────┘     │
│ ┌──────────────────────────────────────────────────────────────────┐ │
│ │      [ + პროტონი ]        [ + ნეიტრონი ]        [ + ელექტრონი ]   │ │ ← 160×112 dispensers
│ └──────────────────────────────────────────────────────────────────┘ │
└──────────────────────────────────────────────────────────────────────┘
```

The dispensers add a proton, a neutron or an electron.

**Interaction:**
- Flick or drag a particle from a dispenser: protons and neutrons go into the nucleus, electrons onto a shell.
- Tapping a particle removes it.
- The element card updates live: the name appears the moment the proton count matches an element.

**Feedback:**
- A stable atom gives a soft glow and a chime. The element tile **flips onto the periodic wall** (in the lab too).
- A wrong neutron count makes the nucleus **wobble**. If it is very wrong, it **bursts** comically into particles, which return to the dispensers.
- A wrong electron count is not an error: the card says „იონი!" ("Ion!") with the charge. This is a teaching moment, not a failure.

**Educational goal:**
- The proton count defines the element.
- Neutrons give isotopes and stability.
- Electron shells: 2, then 8.
- The periodic table order.

**Failure and retry:** bursting is funny and instant to retry.

**Rewards:** first element +8, and a periodic wall tile.

**Touch:** the dispensers are 160×112. Drop zones are large: the whole nucleus circle, and each shell ring is ±40 px.

**Complexity:** Z 1–12 in chapter 2, up to Z 20 later.

**Model chip:** „ბორის მოდელი — რეალურად ელექტრონები ღრუბელს ჰგავს" (Bohr model).

---

## 5. Hero 3 — Molecule builder („მოლეკულების კონსტრუქტორი")

**Current problems:** it is currently a kit window; bonds are not drawn by the player.

**Layout:**

```
┌──────────────────────────────────────────────────────────────────────┐
│ ←  მოლეკულების კონსტრუქტორი           target: „წყალი"   [📖]  [⚙]   │
│       ┌──────────────────────────────────────────────┐               │
│       │   build area: atoms with "hands" (valence)   │   formula     │
│       │      H —— O —— H   (bonds drawn by drag)     │   H₂O ✓       │
│       └──────────────────────────────────────────────┘               │
│ ┌──────────────────────────────────────────────────────────────────┐ │
│ │   [H]   [C]   [N]   [O]   [Cl]      (atoms, 112×112)              │ │
│ └──────────────────────────────────────────────────────────────────┘ │
└──────────────────────────────────────────────────────────────────────┘
```

**Interaction:**
- Drag atoms onto the area. Each atom shows its **free "hands"** (valence: H 1, O 2, N 3, C 4).
- Drag from one atom to another to draw a bond. Dragging again on the same bond makes it double, then triple.
- Free play also works: any valid molecule that is in the content list becomes a discovery.

**Feedback:**
- When all hands are used, the molecule **snaps into its shape**: H₂O bent, CO₂ linear, CH₄ tetrahedral (a 3D-ish ball-and-stick, slowly spinning).
- The formula is written beside it.
- Leftover hands wiggle. Over-bonding is impossible: there are no more hands to bond.

**Educational goal:** valence, single and double bonds, formulas, basic shapes.

**Failure and retry:** incomplete molecules just show wiggling hands; the player can reset with one button.

**Rewards:** first molecule +12, and a model on the lab's molecule rack.

**Touch:** atoms 112×112. The bond drag snaps to the nearest atom within 60 px.

**Complexity:** chapter 3; 15 target molecules.

**Model chip:** „ბურთულა-ღეროს მოდელი — ატომები სინამდვილეში ერთმანეთს ფარავს" ("Ball-and-stick model; atoms actually overlap").

---

## 6. Hero 4 — Colour lab („ფერების ლაბორატორია")

It absorbs the pH potions, the indicator and chromatography.

**Layout (pH mode):**

```
┌──────────────────────────────────────────────────────────────────────┐
│ ←  ფერების ლაბორატორია      [ pH ] [ ფერების რბოლა ]   [📖]  [⚙]    │
│                                                                      │
│     ┌──┐ ┌──┐ ┌──┐ ┌──┐ ┌──┐ ┌──┐       pH strip 1 ─────────── 14    │
│     │  │ │  │ │  │ │  │ │  │ │  │       (glows at current value)     │
│     │▓▓│ │▓▓│ │▓▓│ │  │ │  │ │  │                                    │
│     └──┘ └──┘ └──┘ └──┘ └──┘ └──┘       six-tube rack                │
│ ┌──────────────────────────────────────────────────────────────────┐ │
│ │ [ინდიკატორი] [ძმარი] [ლიმონი] [სოდა] [ტუტე] [წყალი]  (droppers)   │ │
│ └──────────────────────────────────────────────────────────────────┘ │
└──────────────────────────────────────────────────────────────────────┘
```

The modes are pH and "colour race". The droppers are indicator, vinegar, lemon, soda, base and water.

**pH mode interaction:** drag a dropper to a tube. Every drag is one "drop". The colour shifts gradually, and the pH strip shows the value.

**Colour race mode (chromatography):**
- A paper strip with an ink dot dips into water.
- Colours separate as they climb (a slow 5–8 s race).
- The player predicts which colour wins (goes highest).

**Feedback:** smooth colour gradients, plus a **rainbow tube rack** when all 6 tubes differ (an exhibit).

**Educational goal:** acids and bases, the pH scale, indicators, neutralisation, separating mixtures.

**Failure and retry:** a drain button empties a tube (with a swirl animation).

**Rewards:** the first colour at each pH band +8; the first chromatography result +10.

**Touch:** droppers 112×112; tubes are 120 px wide drop targets.

**Complexity:** cabbage only in chapter 1 (the mixing bench); the full lab in chapters 4–5.

**Model chip:** „pH-ის მნიშვნელობები მიახლოებითია" ("pH values are approximate").

---

## 7. Hero 5 — Solutions and crystals („ხსნარები და კრისტალები")

It absorbs the solution pot, the thermostat and the membrane.

**Layout:**

```
┌──────────────────────────────────────────────────────────────────────┐
│ ←  ხსნარები და კრისტალები   [ გახსნა ] [ გაფილტვრა ] [📖]  [⚙]       │
│     ┌──────────┐     temperature dial     ┌──────────────────────┐   │
│     │  BEAKER  │        (  40°  )         │  grains settled: ▓▓   │   │
│     │  ~~~~~~  │                          │  „ნაჯერია!"           │   │
│     └──────────┘                          └──────────────────────┘   │
│ ┌──────────────────────────────────────────────────────────────────┐ │
│ │  [ კოვზი მარილი ] [ კოვზი შაქარი ] [ კოვზი CuSO₄ ] [ ❄ გაცივება ] │ │
│ └──────────────────────────────────────────────────────────────────┘ │
└──────────────────────────────────────────────────────────────────────┘
```

The modes are "dissolve" and "filter". The tray holds a spoon of salt, a spoon of sugar, a spoon of CuSO₄ and a "cool" button.

**Interaction:**
- Tap or drag a spoon to the beaker: the grains fall and vanish (they dissolve).
- Eventually the grains **stay on the bottom**: the solution is saturated.
- Turn the heat dial: more dissolves.
- Press **cool** to start a **time-lapse crystal growth** (8–10 s, accelerated, labelled „დაჩქარებული" for "sped up").

**Filter mode (membrane):** pour a mixture through a filter. The solid stays and the liquid passes through.

**Feedback:**
- A grain counter and a "saturation" ring around the beaker.
- Crystal growth with sparkle.
- The crystal becomes a lab prop (the crystal corner, chapter 5).

**Educational goal:** dissolving, solubility versus temperature, saturation, crystallisation, filtering.

**Failure and retry:** an "empty" button with a swirl.

**Rewards:** first saturation +12, first crystal +12 plus a prop.

**Touch:** spoons 112×112; the dial is 200 px with a large thumb.

**Complexity:** chapter 5.

**Model chip:** „დრო დაჩქარებულია — ნამდვილ კრისტალს დღეები სჭირდება" ("Time is sped up; a real crystal takes days").

---

## 8. Hero 6 — Flame and light („ალი და სინათლე")

It absorbs the flame test and the spectroscope.

**Layout:**

```
┌──────────────────────────────────────────────────────────────────────┐
│ ←  ალი და სინათლე           [ ალი ] [ სპექტროსკოპი ]    [📖]  [⚙]   │
│          ┌─────────────┐            ┌───────────────────────────┐    │
│          │   FLAME     │            │ spectrum: ▌  ▌▌    ▌       │    │
│          │  (tinted)   │            │ match:   ▌  ▌▌    ▌  ✓     │    │
│          └─────────────┘            └───────────────────────────┘    │
│                wire loop (drag into flame)                           │
│ ┌──────────────────────────────────────────────────────────────────┐ │
│ │  [Na მარილი] [Sr მარილი] [Cu მარილი] [K მარილი] [Li მარილი]  ...  │ │
│ └──────────────────────────────────────────────────────────────────┘ │
└──────────────────────────────────────────────────────────────────────┘
```

The modes are "flame" and "spectroscope". The tray holds salts (Na, Sr, Cu, K, Li …).

**Interaction:**
1. Drag the wire loop into a salt dish.
2. Hold it in the flame for 1.2 s (the existing `ActTwo.Burn` timing). The flame tints.
3. In spectroscope mode, the flame's line pattern appears. Drag reference cards to match.

**Feedback:** strong flame colours and a soft roar sound. The spectrum lines appear one by one.

**Educational goal:** elements emit specific colours; spectra are "fingerprints"; how astronomers know what stars are made of.

**Failure and retry:** a wrong match just slides back.

**Rewards:** first flame +10, first spectrum +10.

**Touch:** salt dishes 112×112; the loop handle is 120 px.

**Complexity:** chapter 2; the spectroscope add-on comes later in chapter 2.

**Model chip:** „ფერები გამარტივებულია" ("Colours are simplified").

---

## 9. Research as classmate mysteries

The existing research projects (`ResearchProjects.cs`) become **mysteries told by a classmate**, played in a hero bench's investigation mode (§2):

| Mystery | Classmate | Bench | Chapter | Stages |
|---|---|---|---|---|
| „რომელი სითხეა მჟავა?" (Which liquid is the acid?) | Teacher (opening) | Mixing | 1 | Predict → Test → Conclude |
| „მარიამის მინერალი" (Mariam's mineral) | Mariam | Flame and light | 2 | Predict → Run → Vary → Conclude |
| „ნიკას სუნთქვა" (Nika's breath) | Nika | Mixing | 3 | Predict → Run → Conclude |
| „რატომ მოკვდა ნიკას ბატარეა?" (Why did Nika's battery die?) | Nika | Mixing (electrodes add-on) | 4 | Predict → Run → Vary → Conclude |
| „ყვითელი ბაზილიკი" (The yellow basil) | Greenhouse / Giorgi | Colour lab | 5 | Predict → Run → Vary → Conclude |
| „ლევანის ექსპედიცია" (Levani's expedition) | Levani | Any (player choice) | 6 | All four |

**Rules:**
- No purchase gates within a mystery. If a tool is needed, the classmate lends it.
- The conclusion is pinned on the dream board and becomes an exhibit option.
- Every mystery ends with the classmate's reaction, a friendship heart and a line that ties the result to their life.

## 10. Safety content rules (all benches)

- All reactions are simulations. The label „ვირტუალური ცდა" is always visible.
- No quantities, concentrations, temperatures or procedures that could be followed at home for hazardous reactions (strong acids and bases, peroxide, flames, metals in acid).
- Strong reagents (HCl, NaOH) appear only with gloves and goggles drawn on the player's hands in the bench view, and their discovery cards carry the line „ნამდვილ ლაბორატორიაში — მხოლოდ მასწავლებელთან ერთად" ("In a real lab, only with a teacher").
- **[Unknown]:** whether teachers want an explicit "do not try at home" card. Ask in the first teacher review.
