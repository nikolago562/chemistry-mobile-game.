# 06 — Art direction

Status: planning document, 2026-12-02. These are style rules for new and upgraded assets. No asset described here exists yet unless marked "existing". Visual quality is **not** claimed until assets are made and reviewed on a phone screen.

The production source is **mixed** (decided): characters, hero bench scenes and the personal lab come from an artist or AI with a reference sheet and a QC gate. Floors, walls, lighting and small props stay procedural, but are upgraded to these rules.

---

## 1. The look in one line

> **Warm, lived-in, cozy pixel art: a school at golden hour, full of things that belong to someone.**

Mood words: *warm, curious, lived-in, glowing glass, sunlight through dust.*
Not: *sterile, clinical, neon, grimy, plastic.*

## 2. Technical style rules

| Rule | Value | Why |
|---|---|---|
| Pixel density | **16 px per world unit**, everywhere | Today's mixed densities (glassware vs furniture) make props look pasted in |
| Perspective | 3/4 top-down: tops visible, fronts visible, no side walls | Matches the existing rooms |
| Outline | 1 px, **warm dark #3A2A2A**, on characters and props only; none on floors and walls | Black outlines look harsh and "generated" |
| Shading | 2–3 tones per material; light comes from the **window side** of each room (one direction per room) | Gives rooms a light source and depth |
| Palette | One shared **48-colour master palette** (§3); new colours need approval | Consistency between AI-made, artist-made and procedural assets |
| Shadows | Soft oval contact shadow under every standing object (Ink at 25%) | Grounds objects; the current props float |
| Scale | The player is 24×36 px (1.5×2.25 units); a door is 2×3 units; a table top is at about chest height | Characters must read at phone scale |
| Clusters | Every prop belongs to a **cluster** (desk + chair + lamp + clutter), never alone on the floor | Fixes the "grid of props" look (`00` §6) |
| Wear | Rugs, worn paths and scuffs under walking routes | Rooms feel used |
| Animation | Idle motion in every room: dust in sunbeams, a bubbling flask, a swaying plant | "Alive" at low cost |

## 3. Master palette (48 colours, groups)

The hex values are to be fixed when the reference sheet is made. The groups are:

| Group | Count | Use |
|---|---|---|
| Ink and outline | 3 | #3A2A2A outline, #27392F text ink, a near-black for deep shadow |
| Paper and wood light | 6 | Paper, parchment, light oak, honey wood |
| Wood dark | 5 | Walnut, mahogany, floor planks |
| Wall greens | 5 | Sage walls (existing), deep green, mint |
| Warm accents | 6 | Orange (Accent #E8A13A), gold (#EFC266), coral (#E08566), brick |
| Glass and liquid | 8 | Clear glass highlights, blue, teal, purple (indicator), pink, yellow, foam white |
| Skin | 6 | Six skin tones (match the ID card swatches) |
| Hair | 5 | Black, dark brown, auburn, blond, grey |
| Night and shadow | 4 | Night #1B2A24, blue shadow, purple shadow, window-night |

## 4. Lighting

- **Time of day:** every room has a morning, day, golden and evening tint (the existing `LabAtmosphere` keeps driving it).
- **Window pools:** each room's window casts a soft parallelogram of light onto the floor (procedural, additive, 15–25%). Dust motes float in it.
- **Practical lights:** desk lamps, the burner and glowing flasks add small radial glows (the existing `Glow`). At evening the room darkens to 70% and the practical lights carry the mood.
- **The personal lab** gets the best light in the game: one big window, a lamp cluster and the glow of the shelf jars.

## 5. Characters

### 5.1 Base

- A new **24×36** body, replacing the current short chibi base.
- Proportions: the head is about 40% of the height, so faces still read.
- Four directions; side views are mirrored.
- Each character has:
  - a **unique silhouette**: hair shape, plus one oversized signature item;
  - a **unique palette pair**: two main colours nobody else uses;
  - a **posture**: idle animation differences (Giorgi hunches, Luka stands chest out).

### 5.2 Cast sheet

| Character | Silhouette and signature | Palette pair | Personality in posture |
|---|---|---|---|
| Player | Chosen hair (6 styles) + lab coat in a chosen colour | Player choice | Neutral, curious head tilt on idle |
| Teacher (ქალბატონი ნათია, proposal) | Silver bun, long lab coat to the ankles, pointer stick | Silver + deep green | Upright, gestures when talking |
| Nika | Goggles on forehead, tool belt with a screwdriver | Orange + steel | Fiddles with a gadget on idle |
| Mariam | Geode pendant, satchel of rocks, braid | Purple + stone grey | Turns a rock in her hand |
| Ana | Paint-splashed apron, beret | Coral + teal | Sketches in the air |
| Luka | Varsity jacket with a medal, spiky hair | Red + gold | Chest out; checks his watch |
| Giorgi | Oversized gloves, big goggles worn properly, hunched | Pale blue + beige | Hides behind his clipboard |
| Ketevan | Clipboard, ring of keys, short apron | Brown + mustard | Counts items on the clipboard |
| Levani | Travel coat, wide hat, map tube | Olive + sand | Leans on a walking stick |

### 5.3 Animation list (per character)

| Animation | Frames | Notes |
|---|---|---|
| Walk (4 directions) | 6 | Side views mirrored |
| Idle | 4 | Includes a blink |
| Reach / use | 3 | Benches, shelves |
| Cheer | 4 | Discoveries, exhibitions |
| Think | 2 | Hesitation, the guess moment |
| Signature idle | 4 | The personality loop (table above) |

### 5.4 Portraits

- 64 px source, shown at 128 in the dialogue sheet.
- Six moods: neutral, happy, surprised, thinking, worried, proud.
- The same palette and outline rules apply.

## 6. Props and furniture

- **Hero props** (benches, shelf, dream board, display cases) come from the artist or AI.
- **Small props** (books, jars, plants, boxes) are procedural or AI-made, matching the 16 px rule.
- **Glassware liquids** stay procedural (existing `LaboratoryArt`), so colours can change with the reaction.
- **Every new prop needs:** a contact shadow, an outline, palette-only colours and a cluster it belongs to.

## 7. UI art

- Paper cards with a 2 px Ink outline and a soft 6 px drop shadow, in the notebook style.
- Icons: 48 px on an 88 px button, 2 px line, Ink colour, flat fills from the palette.
- **Removed:** the green banner on every window and the coral × on every panel.
- 9-slice sprites for cards, buttons and sheets (`08`).

## 8. Bench scene art

- Each bench is a **painted backdrop** (1280×720 reference), at the same 16 px/unit **scaled ×3** for the close-up, so the pixels stay crisp.
- **Foreground:** the stage object (flask, atom, tubes) is drawn larger and smoothly animated (procedural shapes + ChemFx).
- **Background:** a blurred classroom or lab behind the bench, so the bench sits in the world.

## 9. Audio direction

| Layer | Content | Source |
|---|---|---|
| Room ambience | Classroom chatter (low), hallway echo, greenhouse birds and drip, lab hum and clock, rain on windows | Existing synthesized beds; extend per room |
| Reactions | Pour, fizz, foam whoomp, crackle, plip, sizzle, chime (stable atom), wobble, comic burst, crystal tinkle, flame roar | New set; synthesized or CC0 |
| UI | Soft click, page turn, coin clink, card whoosh, stamp thunk (rank-up) | New set |
| Stings | Discovery (2 s), exhibit ready (3 s), exhibition fanfare (6 s), rank-up (4 s) | New: artist or synthesized |
| Voice | Per-character "blip" voices (existing `Voice` pitch per classmate) | Existing |
| Music | One calm loop per area (lab, school, hall), 60–90 s each, low volume | New or CC0; **[Unknown]** whether a composer is available |

**Licences:** the 8 existing WAVs with unknown licences are **replaced**, not reused (`08` §5).

## 10. Reference games

The following list covers what to learn from each game, **not** what to copy. Do not take art, characters, layouts or text from any of them. Screenshots are linked only from their official store pages when reviewing; none go into the repo.

| Game | What works | Why | What we lack | What to adapt | What not to copy |
|---|---|---|---|---|---|
| **Stardew Valley** | Ownership and a clear early goal (restore the farm, Community Center bundles) | A run-down place that you fix gives instant purpose | A personal place early, goals that fill visibly | The **exhibition board** as bundle-like slots that fill | The farm setting, art, characters, the energy system |
| **Potion Permit** | Profession minigames as full-screen bench scenes | Each activity is a short, tactile toy | Benches that feel like toys | The **close-up bench** framing | The art style, specific minigame designs |
| **Eastward** | Interiors and light: rooms full of lived-in clutter, strong light sources | Light and clutter tell stories | Light pools, clusters, wear | **Window light pools** and cluster density | The art style, the world |
| **Fields of Mistria** | Character personality through silhouette and portrait | Readable, likeable cast at small sizes | Distinct silhouettes | **Signature items** and mood portraits | Characters, UI skins |
| **Moonlighter** | A loop of explore → sell → upgrade, where upgrades visibly change the shop | Visible upgrades make money feel meaningful | Purchases that change the world | **Lab expansions** as visible steps | Combat, the dungeon loop |
| **Travellers Rest** | Furniture clusters and room decorating | Decoration as a reward loop | Placement that's easy and good-looking | **Zones with slots** (no free grid on phones) | The art, the tavern economy |

**[Unknown]:** how each of these plays on a phone at 18 px text; most are PC/console games. They are references for *design*, not for UI sizes.
