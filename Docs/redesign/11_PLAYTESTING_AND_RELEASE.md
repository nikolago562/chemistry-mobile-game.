# 11 — Playtesting and release

Status: planning document, 2026-12-02. **No student playtests have been run.** The one data point so far is a friend's "So what now?" after the first table. Every number below is a **target**, not a result.

---

## 1. Test goals

The first student test (Phase 4) answers four questions about the vertical slice:

1. Do players **understand the goal**?
2. Do they **reach the lab** and feel it is theirs?
3. Do they **understand coins** (what they buy)?
4. Do they **want to keep playing**, including those who don't like chemistry?

## 2. Participants

- **Two groups:** grades 7–9 and grades 10–12, with **5–8 students each**.
- **A mix of attitudes:** about half who say they like chemistry and half who don't. Ask before the session: „ქიმია მოგწონს?" ("Do you like chemistry?") on a 1–5 scale.
- **Consent:**
  - a parent or guardian consent form for minors, through the school;
  - the student's own agreement;
  - the right to stop at any time.
- **Privacy:**
  - anonymous codes (G1-01, G2-03…);
  - no names in notes;
  - no recordings of faces;
  - screen recording only with consent;
  - **the game collects no data**, and notes stay with the observer.
- **Devices:** students' own Android phones where possible (the real target), plus 2 test phones as a backup.

## 3. Session protocol (about 30 minutes per student)

| Time | Step | Observer does |
|---|---|---|
| 0–2 min | Welcome, consent check, the attitude question | Reads a fixed script |
| 2–17 min | **Free play, no help.** The observer reads the free-play line (see the note below) | Silent. Notes hesitations (>5 s), taps on wrong things, whether the banner is read |
| At ~6 min (after the goal appears) | Pause: **„რას ცდილობ ახლა?"** ("What are you trying to do now?") | Writes the answer word for word |
| At ~10 min | Pause: **„ქოინები რისთვის გჭირდება?"** ("What do you need coins for?") | Word for word |
| 17 min | Stop: **„რა უნდა გააკეთო შემდეგ?"** ("What should you do next?") | Word for word |
| 17–22 min | Questions (§4) | — |
| 22–27 min | 5-item quiz on the slice chemistry (§6) | Collects it |
| 27–30 min | „გინდა, კიდევ ითამაშო?" ("Do you want to keep playing?"). If yes, they may continue for up to 5 minutes | Notes yes/no, and what they do first |

**Note on the free-play prompt.** The script line is: **„ითამაშე, როგორც გინდა. მე უბრალოდ ვუყურებ."** ("Play however you like. I'm just watching.")

**Rules for the observer:**
- Never explain or point.
- If a student is stuck for **over 60 s**, note it, then say only: „რას ფიქრობ, რა შეიძლება გააკეთო?" ("What do you think you could do?").
- If stuck for over 2 minutes, help and mark the beat as **"failed unaided"**.

## 4. Questions after play

| # | Question | Gloss | Answer format |
|---|---|---|---|
| 1 | „რა იყო ყველაზე სახალისო?" | What was the most fun? | Free text |
| 2 | „სად დაიბენი?" | Where did you get confused? | Free text |
| 3 | „რისთვის თამაშობ ამ თამაშში — რა არის მიზანი?" | What are you playing for; what is the goal? | Free text (scored: names the exhibition / lab / fair = yes) |
| 4 | „რამდენად სახალისო იყო?" | How fun was it? | 1–5 |
| 5 | „რამდენად ლამაზი იყო?" | How good-looking was it? | 1–5 |
| 6 | „რამდენად გასაგები იყო, რა უნდა გააკეთო?" | How clear was what to do? | 1–5 |
| 7 | „მეგობარს ურჩევდი?" | Would you recommend it to a friend? | Yes / maybe / no |
| 8 | „რა შეცვლიდი?" | What would you change? | Free text |

## 5. Targets for the slice

| Measure | Target | Source |
|---|---|---|
| States the goal correctly at ~6 min | ≥ 80% | Pause question |
| Reaches the lab without help | ≥ 90% | Observation |
| Knows what coins buy at ~10 min | ≥ 80% | Pause question |
| Finishes the first bench activity unaided | ≥ 90% | Observation |
| Knows what to do next at 17 min | ≥ 80% | Stop question |
| Chooses to keep playing | ≥ 70% | Final question |
| Fun rating, **both** attitude groups | Median ≥ 4/5 | Q4, split by attitude |
| Clarity rating | Median ≥ 4/5 | Q6 |
| Quiz: post-test improvement over the pre-test | **Reported, no target** | §6 |

**Decision rule:**
- If **two or more** of the first six targets are missed, the design changes before Phase 5. The doc gets an update with what changed and why, and the slice is tested again.
- If one is missed, fix it and continue.

## 6. Learning check (small, honest)

- **A 5-item quiz,** given before **and** after play (the same items, in a different order):
  1. Which sign shows a reaction happened (gas, colour, precipitate, heat)?
  2. What does a catalyst do?
  3. How do you tell an acid with an indicator?
  4. What does vinegar + soda produce (gas)?
  5. Which of three liquids is an acid, given an indicator colour?
- **It is reported as is.** A 15-minute session is not expected to produce big learning gains, and the game must not be described as "proven educational" from this.

## 7. Recording results

- One sheet per student: code, group, attitude, the beat timings, hesitation points, answers and ratings.
- A summary in `Docs/redesign/playtest-01-results.md`:
  - real numbers only;
  - quotes in the original Georgian with a gloss;
  - **failures stated plainly**.
- Nothing in that file is to be written before the test happens.

## 8. Later tests

| Test | When | Focus |
|---|---|---|
| 2 | After Phase 5 | Benches 2–6: fun per bench, understanding |
| 3 | After Phase 7 | 1–2 hour sessions: chapter pacing, economy feel, return motivation |
| Teacher review | Before release | Chemistry accuracy, safety wording, curriculum fit (`03` §11 [Unknown]) |

## 9. Device test matrix (Phase 8)

| Device class | Example | Checks |
|---|---|---|
| Low-end Android (2–3 GB RAM) | **[Unknown]**: choose from the students' common phones | Boot < 10 s, ≥ 30 FPS minimum, no crash in 30 min |
| Mid-range Android | A 2022 mid-range model | 60 FPS in benches and rooms |
| Notch / punch-hole phone | Any | HUD in the safe area, nothing hidden |
| Tablet (4:3) | Any Android tablet | Layout (`05` aspect rules) |
| All | — | Force-kill at each beat resumes; 30-min battery drain recorded; airplane mode (fully offline) |

## 10. Release checklist

- [ ] The student test targets met (or the misses explained and accepted)
- [ ] Teacher review done; safety wording approved
- [ ] All assets have a recorded licence (`08` §5); unknown-licence files removed
- [ ] FiraGO licence text included
- [ ] No ads, no in-app purchases, no analytics, no network permissions
- [ ] Google Play **Families** policy reviewed (target audience includes under-13s, grade 7 ≈ age 12–13)
- [ ] Data Safety form: **"No data collected or shared"**
- [ ] Age rating questionnaire completed
- [ ] Georgian text proof-read by a native speaker
- [ ] Device matrix passed
- [ ] Save: v3 backup kept, fresh start works
- [ ] DEV button and dev coins absent from the release build
- [ ] Store page: Georgian description, screenshots of the **new** opening, lab and benches, taken from the actual build (no mock-ups)
