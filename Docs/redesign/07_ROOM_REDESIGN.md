# 07 — Room redesign

Status: planning document, 2026-12-02.

**Current rooms (code):**
- the classroom (main scene);
- `SchoolAreas` (`World/SchoolAreas.cs:87-91`): hallway, storage (HalfWidth 8), reading corner (8), greenhouse (9), exhibition hall (11, reputation 1);
- the personal lab (`World/PersonalLab.cs`).

The diagrams are top-down sketches in world units (1 cell ≈ 1 unit = 16 px). Exact sizes are fixed during Phase 6.

Every room needs:
- a **focal point** (where the eye goes first);
- **walking routes** (worn paths, kept clear);
- **clusters** (never lone props);
- **one light direction**;
- **interactables** with a purpose;
- **changes tied to progress** (the room looks different later).

Legend:

| Symbol | Meaning |
|---|---|
| `W` | Window, and the light direction |
| `D` | Door |
| `*` | Focal point |
| `·` | Walking route |
| `[ ]` | Interactable |
| `▒` | Rug |
| `#` | Wall furniture |

---

## 1. Personal lab („ჩემი ლაბორატორია"): the most important room

**Today (screenshot 52):**
- Two-thirds of the room is bare tile floor.
- Furniture stands in rows, like a placement grid.
- A long, repeated drawer strip runs along the back counter.
- There is no light pool.

### 1.1 Stage 1: "the dusty storeroom" (chapter 1, 8×6)

```
  W  W                                  
 ┌──────────────────────────────┐
 │ #shelf(12 slots)*   #dream   │   ← back wall: discovery shelf (focal) + cork dream board
 │  ▒▒▒▒▒▒▒                board │
 │  ▒[BENCH]▒   ·  ·  ·         │   ← work bench in the window light, on a worn rug
 │  ▒▒▒▒▒▒▒   ·      boxes□□    │   ← cardboard boxes (dust, cobweb) = "unfinished"
 │ [order board]  ·   [slot A]  │   ← order board (shop); slot A = first purchase lands here
 │          ·  ·  ·  D          │
 └──────────────D───────────────┘
```

- **Focal point:** the discovery shelf, with the first jar glowing.
- **Light:** from the top-left windows, a sunbeam with dust across the bench.
- **Interactables:**
  - the bench (mixing);
  - the shelf (collection, filtered to "mine");
  - the dream board (goal and exhibits);
  - the order board (catalogue);
  - slot A (the first purchase).
- **"Unfinished" cues:** boxes, a cobweb in a corner, a bare bulb. Each disappears as the lab grows, which is visible progress.

### 1.2 Stage 2: "a working lab" (chapter 3, 10×7)

Expansion 1 adds:
- a **second bench** (for the new hero tool);
- a **reading nook** (armchair + lamp + side table) in the cozy zone;
- the **periodic wall** (chapter 2 reward), mounted on the right wall.

The boxes are gone.

### 1.3 Stage 3: "the researcher's lab" (chapter 4, 11×8)

- A **mezzanine shelf** runs above the back wall: shelf slots 13–36.
- A **display wall** holds exhibition photos and the trophy alcove.
- A **molecule rack** stands beside the second bench.
- A plant corner.

### 1.4 Stage 4: "the legend's lab" (chapter 5–6, 12×8)

- A **golden instrument corner**: a brass spectroscope, a telescope at the window.
- A **crystal display**: the chapter 5 crystals glow.
- The **trophy alcove** is full: one trophy per exhibition.
- Warm string lights.
- The door sign becomes engraved brass.

### 1.5 Placement: zones with slots (replaces the free grid)

| Zone | Slots (stage 1 → 4) | Accepts |
|---|---|---|
| Work | 1 → 4 | Benches, tools |
| Storage | 1 → 3 | Shelves, cabinets |
| Cozy | 0 → 3 | Seating, lamps, rugs, plants |
| Display | 0 → 4 | Trophies, photos, models, crystals |
| Wall | 2 → 6 | Posters, clocks, the periodic wall |
| Floor style | 1 | Floor finishes (existing styles) |

- Tapping a slot in placement mode (`05` §5.17) shows only items that fit.
- Every slot has a fixed, art-directed position, so every combination still looks good. This is the main fix for the grid look.
- **Existing content:** the `PersonalLab` catalogue items, floor and wall styles, and the animated decor (`PersonalDecor.cs`) are mapped to zones. **[Unknown]**: whether every existing item fits a zone; some may be cut (to be checked in Phase 6).

## 2. Classroom (the first impression)

**Today (screenshot 19b):** the strongest room, but:
- mirror symmetric;
- 6 identical walnut tables on coloured rugs;
- stations distinguishable only by small props.

```
          W        W        W
 ┌────────────────────────────────────────────┐
 │ #board   [TEACHER BENCH]*   #periodic chart │  ← focal: teacher's bench with the tall flask
 │  ▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒           │
 │ [atom orrery]  ·  ·   [pH rainbow rack]     │  ← each station has its own silhouette
 │   desk+stool   ·       desk+stool           │
 │ [molecule mobile] ·  [flame stand + hood]   │
 │   desk+stool   ·       desk+stool           │
 │ teacher corner ·   [half-finished experiment]│  ← life: a mug, a stack of papers, a bubbling flask
 │ (desk, plant, mug)  ·  ·                    │
 └──────D (to hallway)──────────D (back: to your lab)
```

- **Break the mirror:** stations differ in **height and silhouette**:

  | Station | Silhouette |
  |---|---|
  | Atom | A brass orrery |
  | Molecule | A hanging mobile |
  | pH | A rainbow rack of tubes |
  | Flame | A small fume hood |

- **The teacher's corner:** a desk, a plant, a mug and papers. It gives the teacher a home.
- **A half-finished experiment:** a bubbling flask nobody is watching. It makes the room feel alive.
- **Back door to the personal lab.** This is a proposal from `02` beat 3. **[Unknown]** whether it fits the current classroom's back wall without moving stations; a hallway hop is the fallback.
- **Progress changes:**
  - the player's exhibits appear as photos on the classroom board;
  - new stations unlock with chapters (lit up and dusted off);
  - classmates sit at stations by schedule (existing).

## 3. Hallway

**Today (screenshot 31):** five identical blue doors, an empty middle band, a runner rug, and display cases bunched at the front edge.

```
 ┌───────────────────────────────────────────────────────────────┐
 │ D:classroom  D:storage   D:reading  D:greenhouse  D:EXHIBITION* │ ← each door: own colour + sign + icon
 │ #lockers  #notice board  #student art   #trophy wall (fills)   │
 │ ▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒ runner ▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒   │
 │  bench+plant   ·   ·   water fountain   ·   ·  bench+bag     │
 └──────────────────────────────────────────────────────────────┘
```

- **Shorter:** cut the walk by about 30% (`SchoolLayout.HallHalfWidth`). **[Unknown]** the exact value until routes are tested.
- **Each door is unique:**

  | Door | Colour | Sign icon |
  |---|---|---|
  | Storage | Mustard | A crate |
  | Reading corner | Brown | A book |
  | Greenhouse | Green | A leaf |
  | Exhibition hall | Gold, double door | A star; the focal point |

- **The trophy wall** fills with each exhibition's trophy, as visible progress in a public place.
- **Student art board:** Ana's drawings change over the chapters.

## 4. Storage („სათავსო")

- **Focal point:** **Ketevan's counter** with a bell. She sells tools from chapter 2.
- **Zones:**
  - labelled shelving (powders, liquids, glass, metals) with colour bands;
  - a crate corner (the Act 2 mystery boxes, `ActTwo.BoxPoints`);
  - the flame stand moved here behind a little safety screen (`ActTwo.BurnerPoint`).
- **Light:** a high small window plus a hanging lamp over the counter.
- **Progress:** shelves fill as the player unlocks substances; empty spots carry labels like „მალე" ("soon").

## 5. Reading corner („კითხვის კუთხე")

- **Two clusters:**
  1. **Armchair nook:** an armchair, a floor lamp, a rug and a side table with tea, by the window.
  2. **Study table:** a long table, 2 chairs, stacked books and a globe.
- **Focal point:** a tall bookcase with a ladder.
- **Purpose:** explanations (the curriculum cards) read as "books". Calm music.
- **Progress:** books on the "my discoveries" shelf grow with the collection.

## 6. Greenhouse („სათბური")

**Today (screenshot 34):** four rectangular beds in a row, two potted trees, wide bare flagstones.

```
     glass roof, light beams ↘↘↘
 ┌──────────────────────────────────────────┐
 │   ⌒⌒ curved bed ⌒⌒     hanging plants      │
 │  ⌒  basil (yellow!)*⌒      ·               │  ← focal: the chapter 5 mystery plant
 │   ⌒⌒⌒⌒⌒⌒⌒⌒⌒   ·  stepping stones  ·        │
 │  [rain barrel] ·     ⌒⌒ round bed ⌒⌒      │
 │  watering corner   ·  [steam wheel]       │  ← reused Act 1 steam wheel (chapter 5)
 │  (cans, hose, bench)    ·  ·  D           │
 └──────────────────────────────────────────┘
```

- **Organic layout:** curved beds, stepping stones, hanging baskets.
- **Light beams** come from the glass roof. Rain on the glass uses the existing weather.
- **Interactables:** the watering corner, the rain barrel, the mystery plant and the steam wheel.
- **Progress:** plants grow per chapter, and flowers bloom after the chapter 5 mystery.

## 7. Exhibition hall („გამოფენის დარბაზი")

- **Focal point:** a central **stage** with a curtain.
- **The player's cases:** 6 groups of 3 spotlit glass cases (one group per chapter). They fill with **the player's own exhibits** as world props.
  - The cases are empty and dark until earned. This makes the hall itself a progress meter.
- **Other features:**
  - banners for each completed exhibition;
  - **Levani's spot** (Thursday and Friday), an existing visitor.
- **Unlock:** after the chapter 1 exhibition (it replaces `Reputation = 1`).
- **[Unknown]:** where Levani currently stands when the hall is locked (noted in `00` §8).

## 8. Movement between rooms

- **The footprint trail** follows doors across rooms (`02` §6).
- **The lab key** on the HUD walks the trail home. The map's **„სწრაფად"** (Quick) option fades to a room's door (`05` §5.14).
- **No pathfinding exists today:** tap-to-walk uses up to 4 sidesteps. **Proposal:** add a simple grid A* over each room's walkable cells in Phase 6, because clusters create more obstacles. **[Unknown]**: the performance cost on low-end phones; it should be small at these grid sizes.
