# 08 — Asset production plan

Status: planning document, 2026-12-02. The style rules are in `06`. Sizes are source pixels at 16 px per unit unless noted. "Source" means:

| Source | Meaning |
|---|---|
| **A/AI** | Artist or AI-generated from the reference sheet, then QC'd and cleaned by hand |
| **Proc** | Procedural (code-drawn), upgraded to the `06` rules |
| **Keep** | Existing asset, kept as is |

---

## 1. The reference sheet (do first)

Before any production asset, one **reference sheet** is made and approved. It contains:

1. the 48-colour master palette with hex values;
2. the player at 24×36 in 4 directions (with 1 hair style), the teacher, and Ana;
3. one bench, one chair, one shelf, one jar and one plant, on a 16 px grid with outlines and shadows;
4. a **ruler sprite**: a 1×1-unit checker and a 2×3 door outline for scale checks;
5. one portrait (64 px) in 2 moods.

Every later asset is checked against this sheet.

## 2. QC checklist (every A/AI asset)

| # | Check | How |
|---|---|---|
| 1 | Palette: only master-palette colours | Script: count unique colours not in the palette = 0 |
| 2 | Pixel grid: no half-pixels, no anti-aliasing blur | Visual check at 400% plus the script (no alpha between 1–254 except glow sprites) |
| 3 | Scale matches the ruler sprite | Overlay in the Editor |
| 4 | Perspective is 3/4, matching the reference | Visual |
| 5 | Outline is 1 px #3A2A2A on characters and props | Script: edge colour check |
| 6 | Light comes from the room's window side | Visual |
| 7 | Silhouette reads at phone size | View at 1× on a phone screenshot |
| 8 | Animation frames align (no jitter) | Flipbook in the Editor |
| 9 | Licence or provenance recorded | §5 table |

An asset that fails any check goes back. Steps 1, 2 and 5 can be an Editor script in `Assets/Editor` (Phase 3).

## 3. Priority 1: the vertical slice (`09`)

| # | Asset | Size | Frames | Source | Replaces | Depends on |
|---|---|---|---|---|---|---|
| 1 | Player body + 6 hair styles + coat colours | 24×36 | Walk 6×4, idle 4, reach 3, cheer 4, think 2 | A/AI | Current player sheet | Reference sheet |
| 2 | Teacher | 24×36 | Same + signature idle 4 | A/AI | Current teacher sprite | 1 |
| 3 | Ana | 24×36 | Same + signature idle 4 | A/AI | Current Ana | 1 |
| 4 | Portraits: player, teacher, Ana | 64×64 | 6 moods | A/AI | — (new) | 1–3 |
| 5 | Lab stage 1 set: bench, 12-slot shelf, dream board, order board, boxes, window, door, rug, lamp, slot-A pedestal | ~14 props | — | A/AI | `PersonalLab` stage art | Reference sheet |
| 6 | Mixing bench backdrop | 1280×720 ref (×3 pixel scale) | — | A/AI | `MixBenchUI` window | 5 |
| 7 | Flask (large, layered for liquid) | ~96×128 at ×3 | — | A/AI outline + Proc liquid | Current flask | 6 |
| 8 | Jars ×22 (one base, tinted labels) | 32×40 | — | A/AI base + Proc tint | Current jars | Reference sheet |
| 9 | Foam / fizz / snow / heat FX | — | Particles | Proc | Current FX | 7 |
| 10 | Burner, cabbage indicator, magnifier (world + bench) | 32–48 px | — | A/AI | Catalogue icons | 5 |
| 11 | Classroom hero stations: teacher bench + 2 stations | ~48×48 each | Idle 2–4 | A/AI | Current tables | Reference sheet |
| 12 | Classroom back door | 32×48 | Open 3 | A/AI | — | 11 |
| 13 | Exhibition hall: stage, 3 cases, spotlight | Various | — | A/AI cases + Proc light | Current hall | Reference sheet |
| 14 | UI kit: card, button (primary, secondary, icon), sheet, banner 9-slices | 9-slice | Pressed 2 | A/AI or Proc | `LabUI` sprites | `05` tokens |
| 15 | Icons ×30 (coin, key, journal, book, ideas, map, settings, heat…) | 48 px | — | A/AI | Current icons | 14 |
| 16 | ID card frame + rank stamps ×6 | 512×320 | Stamp 3 | A/AI | — (new) | 14 |
| 17 | Discovery card frame + gold burst | 640×560 | Burst 6 | A/AI + Proc | Current gold card | 14 |
| 18 | Audio: pour, fizz, foam, plip, coin, card, stamp, discovery sting, exhibit sting, fanfare | — | — | Synth / CC0 | 8 unlicensed WAVs (partly) | — |

**Estimated count:** about 3 character sheets, about 30 props, 1 bench backdrop, about 45 UI pieces and about 12 sounds.

**[Unknown]:** the production time. It depends on whether AI generation passes QC on the first tries; estimate after the reference sheet.

## 4. Priority 2–3 (after the slice test)

| Group | Assets | Phase |
|---|---|---|
| Benches 2–6 | 5 backdrops + stage objects (atom rings, molecule atoms, tube rack, beaker and dial, flame and spectrum) | 5 |
| Classmates | Nika, Mariam, Luka, Giorgi, Ketevan, Levani sheets + portraits | 6 |
| Rooms | Hallway doors and trophy wall; storage counter and shelving; reading nook; greenhouse beds; full hall | 6 |
| Lab stages 2–4 | Second bench, nook, periodic wall, mezzanine, display wall, golden corner, crystal display | 6–7 |
| Decor re-skin | Existing catalogue items redrawn to the 16 px rule (or cut) | 7 |
| Music | 3 loops (lab, school, hall) | 8 |

## 5. Licences and provenance

| Asset | Current status | Action |
|---|---|---|
| Tilesets in `Assets/Art` | **[Unknown]** licence | Find the source; replace if unclear |
| `character-spritesheet.png` | **[Unknown]** licence | Replaced by the new characters (Priority 1) |
| 8 WAV files | **[Unknown]** licence | Replace with synthesized or CC0 sounds |
| AI-generated Student/Teacher sheets | AI-made; tool terms **[Unknown]** | Replaced; record the tool and its terms for new AI assets |
| FiraGO font | SIL Open Font License | Keep; include the licence text |
| Procedural art | Own code | Keep |

**For every new asset:** record the source, the author or tool, the date, the licence and the prompt (if AI) in `Docs/redesign/asset-log.csv` (to be created in Phase 3). **No asset ships without a recorded licence** (release checklist, `11`).

## 6. What stays procedural

- floors, walls and wall trims (styles from `PersonalLab`);
- lighting (window pools, glows, day and night tint);
- weather (rain, snow, sunbeams);
- glassware liquids and their colours;
- ChemFx molecule animations;
- particles (foam, bubbles, snow, heat shimmer);
- dust motes.

These get the `06` palette and 16 px rule applied in code (Phase 6). **[Unknown]**: how much of `PixelArt` / `DecorArt` needs rewriting versus re-paletting.

## 7. Import settings (all new sprites)

- Filter mode: Point. Compression: none (or lossless) for sprites under 256 px. Pixels per unit: 16.
- Sprite atlases per area (lab, classroom, school, UI) to keep draw calls low. The existing setup is in `VisualUpgradeSetup` / `PixelLabSetup`; extend it.
- Bench backdrops are imported at ×3, Point filter.
