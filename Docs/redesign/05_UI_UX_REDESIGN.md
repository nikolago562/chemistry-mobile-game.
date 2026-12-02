# 05 — UI/UX redesign

Status: planning document, 2026-12-02. All sizes are in **reference pixels** at the existing CanvasScaler reference of 1280×720 (Expand mode). No visual improvement is claimed until it has been built and checked on a device.

---

## 1. Problems being fixed

1. **Text too small.** The objective card is ~234×87 px with ~11–14 px text; toasts are 12–16 pt; jar labels 11–15 (`00` §3).
2. **Everything looks like the same window:** a green banner, a coral × and panels inside panels.
3. **Nested dim layers.** The atom forge sits over a second dimmed window (screenshot 64), and there is an 80% backdrop over the HUD.
4. **Toasts overwrite each other** (no queue).
5. **The dialogue box covers ~40% of the screen** (screenshot 01a).
6. **Optional and main content mix** on the HUD.

## 2. Principles

- **Three screen types only** (§4).
- **One accent per screen.** The primary action is the only orange thing.
- **One overlay at a time.** Everything else queues.
- **Thumb zones:** nothing important in the top-centre band is tappable except the banner's "show me". Primary actions sit in the bottom third.
- **Readable first:** 18 ref-px minimum, everywhere, with no exceptions.

## 3. Design tokens

### 3.1 Type (FiraGO, Georgian line height 1.25)

| Token | Size | Weight | Use |
|---|---|---|---|
| Display | 40 | Bold | Discovery names, rank-up, chapter titles |
| Title | 32 | Bold | Screen titles, banner goal |
| Body | 24 | Regular | Dialogue, cards, descriptions |
| Label | 20 | Medium | Buttons, tray labels, banner step |
| Minimum | 18 | Regular | Formula subscripts, chips, captions |

Georgian text is longer than English. Every text box is sized for **+40%** over the English gloss and uses auto-size **only downward to 18**, never below.

### 3.2 Colour

| Token | Hex | Use |
|---|---|---|
| Ink | #27392F | Text on light surfaces, outlines |
| Paper | #F7EFD7 | Cards, sheets, secondary buttons |
| Sage | #69C7A4 | Positive state, selected tabs, progress |
| Accent | #E8A13A | The **one** primary action per screen |
| Coral | #E08566 | Errors (rare), destructive confirm |
| Gold | #EFC266 | Rewards, discoveries, rank |
| Night | #1B2A24 | Scene backgrounds behind full-screen UI, 92% |

Contrast: Ink on Paper, Ink on Sage and Night on Gold all target **≥ 4.5:1**. This must be verified with a contrast tool when the tokens go into code: **[Unknown]**, not measured yet.

### 3.3 Buttons

| Kind | Size | Look | States |
|---|---|---|---|
| Primary | 96 tall, min 240 wide | Accent fill, Ink text, 4 px darker lip | Pressed: the lip disappears and the button moves 3 px down |
| Secondary | 72 tall, min 200 wide | Paper fill, Ink outline 2 px | Same |
| Icon | 88×88 | Paper circle, Ink icon 48 px | Same |
| Disabled (any) | — | 40% opacity | Tapping shows the reason in one line |
| Selected (choice) | — | 4 px gold ring | — |

### 3.4 Motion

- Screen enter: a 0.25 s ease-out slide or fade. Bench push-in: 0.4 s.
- Reward fly-to-counter: a 0.6 s arc.
- Nothing loops forever on the HUD except the goal pip pulse after idleness.
- A "reduce motion" setting removes shakes and long pulses.

## 4. Screen types

| Type | Covers | Background | Examples |
|---|---|---|---|
| **1. World + HUD** | — | The game world | Walking, rooms |
| **2. Full-screen scene** | 100% | Its own painted scene | Benches, catalogue, journal, collection, ID card, map, settings |
| **3. Bottom sheet** | ≤ 25% height (dialogue), ≤ 45% (choices) | World stays visible above | Dialogue, small choices, confirmations |

**Cards** (discovery, completion) are a special overlay that sits on top of type 1 or 2. Only one shows at a time.

## 5. Screens (wireframes and rules)

Each screen lists:
- its purpose;
- the **first attention** point (where the eye should land);
- its layout;
- what is removed;
- back behaviour;
- behaviour at different aspect ratios.

### 5.1 HUD (world)

```
┌──────────────────────────────────────────────────────────────────────┐
│ [≡]        ┌───────────────────────────────────────┐       🪙 145 [🔑]│
│            │ 🏛 პირველი გამოფენა           ● ● ○ 2/3│                 │
│            │    ნახე შეკვეთის დაფა                   │                 │
│            └───────────────────────────────────────┘                 │
│                                                                      │
│                          (world)                                     │
│                                                                      │
│  (joystick, appears on touch)                               [ ✋ ]    │ ← action 120×120
└──────────────────────────────────────────────────────────────────────┘
```

- **First attention:** the goal banner.
- **Banner:** 640×104, goal in Title 32 (shrinks to Label 20 on a narrow screen), step in Label 20, pips on the right.
  - Tapping the banner shows **„მაჩვენე"** (camera pan plus trail).
  - Its only other content is pulsing after 30 s idle (§`02` 6).
- **Top-right:** coins (Label 20 with a coin icon) and the **lab key** (88×88, which walks the trail home; it never teleports).
- **Top-left:** the ≡ journal.
- **Bottom:** the joystick (left, appears on touch) and the action button (right, 120×120, shows the interactable's icon).
- **Removed:**
  - XP bar and ring;
  - rank title text;
  - orders strip;
  - leaderboard;
  - daily goal ring;
  - mission card;
  - DEV button (only in development builds, as today);
  - waypoint arrow.
- **Notches:** the HUD lives inside `Screen.safeArea`, as today.
- **Aspect:**

  | Aspect | Behaviour |
  |---|---|
  | 16:9 | The reference |
  | 19.5:9 and 20:9 | Extra width goes to the world; the HUD edges follow the safe area |
  | 4:3 (tablet) | The banner shrinks to 560 wide; the action button stays 120 |

### 5.2 Notification line (toast)

- **Position:** below the banner, centred, 520×64. Text is Label 20 and fits one line; it is cut with "…" at most.
- **Queue:** one shows for 2.5 s; the next waits.
- **Paused:** during dialogue, cards and the bench push-in.
- **Merging:** coin gains within 1 s merge („+12 🪙").
- **First attention:** none, by design; it is peripheral.
- **Removed:** stacked toasts and simultaneous toasts.

### 5.3 Dialogue sheet

```
┌──────────────────────────────────────────────────────────────────────┐
│                               (world visible)                        │
├──────────────────────────────────────────────────────────────────────┤
│ ┌──────┐  ქალბატონი ნათია                                           │
│ │ 128px│  ასეთ ცნობისმოყვარე მოსწავლეს საკუთარი                      │
│ │portrt│  ლაბორატორია ეკუთვნის.                                ▶     │
│ └──────┘                                                              │
└──────────────────────────────────────────────────────────────────────┘
```

- At most 25% of the height (180 ref-px); the portrait is 128 px; the name is Label 20; the text is Body 24, max 2 lines.
- **Tap anywhere** to advance, after the typewriter finishes or on a second tap.
- **Choices**, when present, appear as 2–3 secondary buttons **above** the sheet, right-aligned.
- **First attention:** the text.
- **Removed:** the 40%-height box, multi-paragraph pages, and the 7-button teacher menu. The teacher's options become at most 3: „რა ვქნა ახლა?" (What should I do now?), „მომიყევი…" (Tell me about…), „ნახვამდის" (Goodbye).
- **Back:** the Android back button closes the sheet and skips the rest of the conversation. A key story line instead waits, then re-offers later.

### 5.4 Bench scene

See `04` §2 for the shared framework.
- **First attention:** the flask or stage centre.
- **Back:** ← top-left, or Android back.
- **Aspect:** the stage is centred at 16:9; on wide screens the tray widens with more slots visible; on 4:3 the stage scales down to 52%.

### 5.5 Discovery card

```
        ┌──────────────────────────────────────────┐
        │  აღმოჩენა!                                │ ← Label 20, gold
        │  ┌────────────────────────────────────┐  │
        │  │          picture 360×200           │  │
        │  └────────────────────────────────────┘  │
        │  სპილოს კბილის პასტა                     │ ← Display 40
        │  2H₂O₂ → 2H₂O + O₂↑                      │ ← Body 24
        │  საფუარი ზეჟანგს წამებში შლის.           │ ← Body 24, 1 line
        │                +25 🪙                     │
        │          [   მშვენიერია!   ]              │ ← Primary 96
        └──────────────────────────────────────────┘
```

- 640×560 centred; the background behind it is dimmed 40% (never 80%).
- **First attention:** the name.
- **Removed:** the "NEW!" pop-over, and the reaction strip overlapping the card (the strip plays *before* the card, above the stage).

### 5.6 Completion card (exhibit or step done)

```
        ┌──────────────────────────────────────────┐
        │  ✓  ექსპონატი მზადაა!                     │ ← Title 32
        │  [icon of what it unlocked]               │
        │  შემდეგი: მესამე ექსპონატი                │ ← Body 24
        │  [  წავიდეთ  ]     [ კიდევ ვიკვლევ ]       │ ← Primary + Secondary
        └──────────────────────────────────────────┘
```

The title reads "Exhibit ready!", the next-step line "Next: the third exhibit", and the buttons "Let's go" and "I'll keep exploring".

- **„წავიდეთ"** = camera pan to the destination plus the trail. It **never auto-walks**.
- **„კიდევ ვიკვლევ"** closes the card; the banner keeps the step.
- It replaces the "Mission done" and "New mission" toast pair.

### 5.7 Catalogue (shop)

```
┌──────────────────────────────────────────────────────────────────────┐
│ ←  შეკვეთის დაფა                                       🪙 45         │
│  [ხელსაწყოები] [დეკორი] [ოთახი]          ← tabs, 72 tall             │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐                │
│  │  picture     │  │  picture     │  │  picture     │                │
│  │  სანთურა      │  │  ინდიკატორი   │  │  გამადიდებელი │                │
│  │  1-line promise│ │  ...         │  │  ...         │                │
│  │  [ 40 🪙 ]    │  │  [ 40 🪙 ]    │  │  [ 30 🪙 ]    │                │
│  └──────────────┘  └──────────────┘  └──────────────┘                │
└──────────────────────────────────────────────────────────────────────┘
```

The title is "Order board"; the tabs are Tools, Decor and Room; the items are the burner, the indicator and the magnifier.

- Cards are 320×400. Prices are Label 20 in a Primary button; if the player can't afford it, the button reads „კიდევ 5 🪙" ("5 more").
- **In the opening:** exactly 3 items, with no tabs.
- **First attention:** the item pictures.
- **Removed:** dense list rows and stat tables.

### 5.8 Purchase confirm (bottom sheet, 45%)

- „იყიდი სანთურას 40 🪙-ად?" ("Buy the burner for 40?"), with **„ვიყიდი"** (Buy) as the Primary and „არა" (No) as the Secondary.
- It is skipped for items under 20 coins.

### 5.9 Journal hub (≡)

```
┌──────────────────────────────────────────────────────────────────────┐
│ ←  ჟურნალი                                                           │
│   [ 💡 იდეები ]  [ 📖 კოლექცია ]  [ 🪪 ბარათი ]  [ 🗺 რუკა ]  [ ⚙ ]    │ ← 5 big tiles 200×200
└──────────────────────────────────────────────────────────────────────┘
```

The tiles are Ideas, Collection, ID card, Map and Settings.

- Five destinations, no more. Explanations live inside the Collection (per discovery).
- **Removed:** the separate learning map menu, the daily board, teacher quests, badges, the leaderboard and the mastery screen.

### 5.10 Ideas page

- Up to 3 full-width cards (1160×160): icon, title (Title 32), one line (Body 24) and **„მაჩვენე"** (Secondary).
- An empty state: „ყველაფერი გაკეთებულია — თავისუფლად იკვლიე!" ("Everything's done; explore freely!").

### 5.11 Collection

- **Tabs:** reactions, elements, molecules, colours, crystals, flames, minerals. Tabs only appear once the first of that type is found.
- Grid of tiles (160×160). Unknown ones show a silhouette and a hint line.
- Tapping a tile opens a full card with the picture, formula, "why", the **„ახსნა"** (Explanation) button (existing `Curriculum` content) and **„ხელახლა ნახვა"** (Watch again: replays the ChemFx strip).

### 5.12 ID card

- A large card with the portrait, name, rank, stamps (max 12) and "First discovery".
- **„შეცვლა"** (Change) reopens the appearance editor (§5.13).

### 5.13 Appearance editor

Described in `02` beat 4: a live preview on the left and swatch rows on the right (88×88).

### 5.14 Map

- A schematic school map with room names (Title 32 inside each room).
- Rooms the player has unlocked are coloured; locked rooms are grey with a one-line reason.
- Tapping a room shows the trail. It **never teleports**, but long walks are shortened by the map's **„სწრაფად"** (Quick) option, which fades to that room's door. **[Unknown]** whether a teleport hurts the feel; test both.

### 5.15 Settings

- Music, effects, voice blips, camera shake, reduce motion, text size (+0 / +2 / +4 on every token), left-handed mode (mirrors the action button and joystick), save info and credits.
- No accounts, no online options.

### 5.16 Exhibition cutscene overlay

- Letterbox bars (8%) and the skip button top-right (88×88, after the first view).
- Rank-up: the ID card flips, with Display 40 for the new rank.

### 5.17 Lab placement mode (chapter 3+)

- Zones with slots highlight (`07`). Tapping a slot opens a mini-catalogue filtered to that slot type. An **„ამოღება"** (Remove) button sits on the selected item.
- There is no free grid, so placement is never fiddly.

### 5.18 Investigation stage banner

A strip at the stage top: **ვარაუდი → ცდა → შეცვლა → დასკვნა** (Predict → Run → Vary → Conclude), with the current stage in Sage.

### 5.19 Classmate card

- Opened from a sheet option „ჩვენი მეგობრობა" ("Our friendship"): the portrait, hearts (0–5), what they like, and their next story step as one line.

### 5.20 Continue screen (later launches)

- Over the live lab: **„გაგრძელება"** (Continue, Primary), with **„პარამეტრები"** (Settings) and **„ახალი თამაში"** (New game, Secondary, with a 2-step confirm) beneath it.

## 6. Navigation map

```
World ─┬─ bench (type 2) ── discovery card
       ├─ dialogue (type 3) ── choices
       ├─ order board → catalogue (type 2) ── confirm (type 3)
       ├─ ≡ journal (type 2) ─┬─ ideas ─ "show me" → world + trail
       │                      ├─ collection ─ card ─ explanation
       │                      ├─ ID card ─ appearance
       │                      ├─ map ─ "show me"/quick
       │                      └─ settings
       └─ completion card / exhibition cutscene (overlay)
```

Depth is never more than 3 levels. Back always goes one level up. Android back works everywhere, as today (`LabUI` close handling).

## 7. Implementation notes

- Keep `LabUI` building UI in code. Add a small **`UiTokens`** static class (sizes, colours, fonts) and change the builders (`LabUI.Window`, `Button`, `Text`) to read tokens, so every existing screen inherits the new sizes in one change (`10` Phase 5).
- A **TMP size scan** in `LabGameChecks` fails the run if any active text is below 18 (`02` §11).
- **[Unknown]:** why the mix bench renders at ~600×340 in screenshot 61 despite requesting 1260×712. Investigate it in Phase 3, before building `BenchScene`, so the cause does not carry over.
