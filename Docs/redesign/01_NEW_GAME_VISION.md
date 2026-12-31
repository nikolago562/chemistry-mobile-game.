# 01 — New game vision

**Superseded.** This describes the old school campaign. The current game is in [Docs/GAME.md](../GAME.md).

Status: planning document, 2026-12-02. This is a proposal for approval, not a description of the current build.

---

## 1. The game in one sentence

> **You're the newest student at a chemistry academy, with your own little lab: discover reactions, fill your lab with your finds, help your classmates, and earn your place at the school's Grand Science Fair.**

Georgian pitch line (store page, title screen subtitle):

> **„შენი ლაბორატორია. შენი აღმოჩენები."** ("Your lab. Your discoveries.")

## 2. Identity

| Question | Answer |
|---|---|
| Who is the player? | A new student at the academy who is given their own small lab on day one. |
| What do they want? | To turn a dusty back room into the best lab in the school and to be the star of the Grand Science Fair. |
| What is the fantasy? | **"My lab, my discoveries."** Every discovery becomes a physical thing you own: a jar on your shelf, a photo on your wall, a model on your bench, a trophy in your alcove. |
| What is the long-term goal? | Six exhibitions, one per chapter, leading to the **Grand Science Fair**. Winning it makes you **სკოლის ლეგენდა** (School Legend) and plays the ending. Free play continues after. |
| What makes it special? | It is a cozy life-sim where the chemistry is real: every result is a true reaction, and you watch the atoms move. |
| What does it never do? | Ads, purchases, accounts, online data, timers that punish absence, real-world instructions for dangerous chemistry. |

## 3. Who it is for

- **Primary:** Georgian students aged 12–18 (grades 7–12), on Android phones, often mid-range.
- **Must also work for:** students who *don't* like chemistry. They should stay for the lab, the friends and the surprises, and learn as a side effect (see the fun-first rule in memory and in `03`).
- **Secondary:** teachers who recommend it. They need trust (accurate chemistry, model labels, offline) and not much else. No teacher dashboard is planned.

## 4. Core loop

```
   ┌──────────────► DISCOVER something surprising (a bench activity)
   │                         │
   │                         ▼
   │               KEEP it: it appears in your lab (shelf, wall, board) + coins
   │                         │
   │                         ▼
   │               UPGRADE: buy a tool that adds new ingredients / actions
   │                         │
   │                         ▼
   └────────── SHOW it: fill exhibits for the next exhibition → rank up → new chapter
```

- **Moment to moment (seconds):** drag, pour, heat, watch, react with surprise.
- **Session (10–30 min):** finish 1–3 exhibits, buy one thing, talk to one friend.
- **Long-term (hours):** six chapters, each with a new bench, a new room story, a lab expansion and an exhibition.

## 5. Emotional drivers (in priority order)

1. **Curiosity.** "What does this make?" Answered within seconds and always with a show.
2. **Ownership.** "That's my lab." The lab is given in minute 2–4 and grows visibly every chapter.
3. **Pride.** "Look what I made." Exhibitions put your work in a lit hall where classmates gather.
4. **Belonging.** "They know me now." Classmates come to *your* lab, ask for help and remember it.
5. **Mastery.** "I get it." This feeling comes after the others, never before them.

## 6. Five design pillars

Every feature must serve at least one pillar. A feature that serves none is cut.

| # | Pillar | Test question | Example |
|---|---|---|---|
| 1 | **A surprise every minute** | Does the player see something unexpected within 60 s of starting this? | Foam erupting out of the flask |
| 2 | **Everything you find, you keep and see** | Does this leave a visible trace in the world? | A new jar pops onto the shelf |
| 3 | **One clear goal, many free choices** | Can the player say what they're working toward *and* pick how? | "Exhibition 2/3", three exhibit options |
| 4 | **Phenomenon first, words second** | Does the player see the effect before reading an explanation? | Colour change, then "acids turn cabbage red" |
| 5 | **Phone-first and cozy** | Does it work with one thumb, at 18 px minimum, with no rush? | Big jars, a bottom-sheet dialogue, no timers |

## 7. What changes, at a glance

| Today | After the redesign |
|---|---|
| Form first, then a 5-line welcome | Live classroom, then a hero experiment in 30 s |
| Lab in mission 5 | Lab given at 2:30–4:00 |
| Goal: "N discoveries" (said once) | Named exhibition goal, always visible on the banner |
| Four cues pointing four ways | One goal, one step, one trail |
| 14 kit windows | 6 full-screen hero benches |
| XP, daily XP ring, teacher quests, leaderboard, mastery | Coins, rank (by exhibitions), discoveries, friendship, lab level |
| Lessons up front | Explanations unlocked *by* discoveries |
| Research as a checklist menu | Research as a classmate's mystery, played at a bench |
| Generic small characters | Taller characters with a signature look each |
| Rooms as prop grids | Rooms built from clusters, routes and light |

## 8. What stays

- **The chemistry content:** 40 mixes, atom building, flames, pH, solutions, crystals and research stages.
- **ChemFx** molecule animations.
- **The cozy notebook tone**, the calendar, weather, ambience and emotes.
- **Georgian-first text**, using the FiraGO font.
- **The robust save system** (new version, fresh start).
- **Offline, free, with no ads and no purchases.**
- **Automated batch checks** as a safety net.

## 9. Tone and voice

- **Warm and curious, never preachy.** The teacher is enthusiastic, not a lecturer. Classmates have their own problems and jokes.
- **Lines are short:** one or two lines per dialogue page, at most about 90 Georgian characters per line.
- **Explanations are optional and come after the effect,** in the second person: "ხედავ? …" ("See? …").
- **Safety is in the fiction, not in warnings.** Everything is a lab simulation. The game never gives real-world quantities or procedures for anything hazardous. Model labels like "ბორის მოდელი" (Bohr model) are shown where a simplification is used.

## 10. Success criteria for the vision

These are targets for student tests, not results (see `11`):

- A new player can say what they are working toward within 6 minutes.
- They own a lab within 4 minutes.
- They make their first purchase within about 6–10 minutes.
- Players who say they dislike chemistry still rate the slice at least 4/5 for fun.
- **[Unknown]** whether any of this holds until it is tested with students.
