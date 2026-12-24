# Qimia Lab design research

This note supports [Chapter 5 of the handoff](../../HANDOFF.md#chapter-5--build-your-own-laboratory). It compares documented mechanics, developer changes, and research with the six-session plan. The comparisons come from developer descriptions and published studies. The proposals below still need a Qimia phone playtest.

## The strongest opportunity

**Make a pipe connection a way to ask a different question about the same material.** After filtering a cloudy salt sample, one player puts it on a route that lets them collect water. Another sends it toward crystal growth. A layout is worth changing because the result, the hands-on work, or the next experiment changes. That gives the player a reason to care about both the chemistry and the room they built.

The previous build is a useful warning about pacing. Its scripted first session logged 24–29 new things, with a longest gap of roughly 2½–4 minutes. Later sessions often had 0–2 new things. Those are model results. The owner's separate playthrough felt like the lab ran out of meaningful content around ten minutes. Track the number of distinct decisions and useful capabilities a player actually finds. The number of prompts, shop entries, or recipe variants is a weak proxy. [Chapter 4 pacing record](../../HANDOFF.md#phase-47-record-23-december-2026)

## The closest games

| Game | What the game or its developers show | What Qimia can use |
|---|---|---|
| **Alchemy Factory** | A small alchemy shop grows through linked grinding, extraction, distilling and other processes. Products feed shop sales and commissions. Later logistics integrate functional areas, including across floors. [Developer overview](https://store.steampowered.com/app/3669570/Alchemy_Factory/) | Give growing rooms a visible job and make their outputs useful in another part of the lab. Put the first wall pipe where the player has already been carrying batches. Qimia's experiments stay hands-on after that pipe is installed. |
| **The Magical Mixture Mill** | Connected workstations produce mixtures. In an update, the developers added moving entire workstation networks and reduced workstation material costs to ease rearrangement and grinding. They also clarified terminology players had been confusing. [Game overview](https://store.steampowered.com/app/1883800/The_Magical_Mixture_Mill/) · [Developer update notes](https://steamcommunity.com/app/1883800/allnews/) | Treat editing a setup as part of play. Preview the move before committing. If a pipe loses its route, show which connection needs attention. Keep compatible links and liquids recoverable. Test moving a single table first. Moving a whole connected group becomes valuable when several rooms actually make rearranging cumbersome. |
| **Potion Craft** | Ingredient handling, grinding, stirring and heating affect the run. Its ingredient devlog also describes building authoring tools to handle the growing amount of art, physics and ingredient data. [Developer overview](https://store.steampowered.com/app/1210320/Potion_Craft_Alchemist_Simulator/) · [Ingredient authoring devlog](https://store.steampowered.com/news/app/1210320/view/3683420840238759928) | Give every bench an input the player controls and a change they can read. Reuse drag, tap, fill, port and state feedback across equipment. Spend custom work on what makes the bench play differently, such as observing a filter, controlling a valve or releasing a cast. |
| **PlateUp!** | Players choose and place appliances, then operate the kitchen. Its advanced guide advises automating one process at a time. The guide also notes that some manual jobs are faster and use less space when a player is free to do them. [Game overview](https://store.steampowered.com/app/1599600/PlateUp/) · [Developer advanced guide](https://store.steampowered.com/news/posts/?enddate=1671905572&feed=steam_community_announcements#:~:text=Official%20PlateUp!%20Advanced%20Guide) | Let a player carry a flask, then earn a pipe where it saves a repeated trip. Keep both routes useful. Carrying is quick for one trial. Piping makes sense when a player repeats the same transfer across a room. |
| **Opus Magnum and SpaceChem** | Opus Magnum allows different alchemical machines for the same goal, with speed, size and simplicity as distinct priorities. SpaceChem links chemical machines into pipelines and uses fictional representations of molecule manipulation. [Opus Magnum developer overview](https://www.zachtronics.com/opus-magnum/) · [SpaceChem educator guide](https://www.zachtronics.com/images/SpaceChem%20-%20A%20Guide%20for%20Educators.pdf#page=1) | Allow a short direct setup and a larger setup with more options. Let people see the difference in use. Keep the molecular view tied to what just happened in the flask. The player can understand the result without learning a programming language or optimizing against a score. |
| **Builderment** | A mobile factory builder supports machine networks, directional routing, splitters and reusable blueprints. [Developer press kit](https://builderment.com/press/index.html) | Use it as a phone benchmark for selecting the right device or connector on a busy floor. Qimia can start with two tapped ports, a visible route preview, and a clear cancel or undo. Keep manual pipe routing an open question until phone tests show a need. |

## Ideas worth testing in the current plan

### 1. Give every starter route something to do next

The proposed routes below use the same physical equipment and sample. Their payoffs should be visible before players buy or borrow a table. This preserves starter choice and gives players a reason to try a second route.

| Route from the filter | Hands-on decision | Immediate result and use |
|---|---|---|
| **Heat, then cool the vapor** | Choose when to send the filtered batch onward. Fit the cooling attachment and follow where the vapor goes. | Condensed drops collect in a separate vessel. The player can compare a drop of the collected water and a drop of the starting salt solution on a bench tile. Show the contrast through what is left after the game speeds up drying. |
| **Concentrate, then feed a seed crystal** | Adjust what reaches the growth vessel and decide when to end the run. | A small crystal becomes visible and can be kept. Leaving it in place starts a player-chosen growth project. |
| **Try a different sample in the filter** | Switch the sample and decide which output is worth keeping or inspecting. | A short optional comparison shows that some samples leave visible particles in the filter and a clear salt solution can still contain dissolved material. |

Keep the operations readable. Filtration catches suspended solids. Evaporation leaves dissolved solid behind. Condensing the vapor gives the player a separate liquid collection point. For crystal growth, treat concentration and feed as deliberate choices. Fast-forward the result when needed and make the time jump visible. [Royal Society of Chemistry separation fact sheet](https://edu.rsc.org/download?ac=544765#page=2) · [RSC distillation primer](https://edu.rsc.org/resources/distillation/1070.article)

**Small but important valve test.** Give the receiving flask a visible level, its own contents and an outlet or next action. One clear consequence per control is enough. A weak feed fills slowly. Too much water dilutes the sample. The player can close the valve and correct the mixture before continuing. If players spend the whole run trying to hover over a sweet spot, try a valve that stays where they set it while they move and observe the rest of the bench.

### 2. Unlock enough of a new capability to use it today

Factorio's developers use actions such as producing a material to trigger some early discoveries. The shapez 2 team described two problems with earlier designs. Unlocking the pieces of one mechanic separately made it hard to use, and milestones asking for unrelated outputs led players to dismantle earlier work. Stardew Valley's sprinkler attachments are another useful example of extending a tool players have already used. [Factorio research design](https://factorio.com/blog/post/fff-376) · [shapez 2 progression devlog](https://store.steampowered.com/news/posts/?enddate=1709825440&feed=steam_community_announcements#:~:text=The%20evolution%20of%20the%20Research%20System) · [Stardew Valley 1.5 changelog](https://www.stardewvalley.net/stardew-valley-1-5-update-full-changelog/)

- **Preview a real outcome.** A table preview can show where it fits with equipment the player has and one thing they can do after installing it. A cooling attachment preview can show drops reaching a second vessel.
- **Include the parts needed for a first success.** When a reaction experiment unlocks, the player gets access to a suitable vessel and a way to collect the output. Extra copies, improved capacity and layout options can come later.
- **Give each new family its own action and a job for an old bench.** The molding project can end with a holder that mounts to a sample station. The reaction project can end with an output the player compares in their familiar test area. The first combined invention should do something beyond the two original demonstrations. A proposed side-by-side stand could let the player change one sample while keeping the gas feed comparable, then see both results together.
- **Make rooms valuable before charging for convenience.** A dedicated room earns its place by letting the player try something new. After a few manual transfers, a wall pipe pays off in remembered effort. Sell useful improvements to known work, such as a second vessel slot or a connection for a common route.

Before adding a bench family, capture its **player action, visible state change, two useful outputs or uses, one meaningful link to existing equipment, and one reason to use it again**. For example, the shaping bench can let the player choose and fill a mold, then make a holder or tray. The holder clips to the test bench. A later double holder makes a new comparison possible. This is a practical check on content depth while the number of tables grows.

### 3. Make the lab readable and satisfying at the same time

Good Pizza, Great Pizza gives repeated cooking motions distinct sounds and makes the act of preparing an order part of the appeal. Assemble with Care makes handling and fitting pieces the focus on mobile. A separate study of feedback in an action RPG found poorer player experience at both minimal and extreme levels of visual and audio feedback compared with moderate treatments. That study supports testing the amount of feedback. It does not establish a preferred amount for Qimia. [Good Pizza, Great Pizza developer overview](https://store.steampowered.com/app/770810/) · [Assemble with Care developer listing](https://play.google.com/store/apps/details?id=com.ustwo.awc) · [The effects of juiciness in an action RPG](https://www.sciencedirect.com/science/article/pii/S1875952118300879)

| Bench moment | Visible response | Sound to try |
|---|---|---|
| Fit a connector | The collar seats and the selected path stays visible. | A short mechanical click. |
| Open the valve | The handle turns, liquid starts moving, and the receiving level changes. Show direction by movement and shape as well as hue. | A quiet change in flow that follows the valve position. |
| Over-dilute a sample | The level rises and the mixture changes appearance. Keep the correction action visible nearby. | A soft cue only if it helps the player notice. |
| Collect the first drops | Drops appear at the outlet and the receiving vessel shows what it collected. | A few distinct drops. |
| Release the first cast | The mold opens and shows the new part clearly against the bench. | A small release sound and a tap as the piece lands. |

Test one room, one close-up and one dialogue at real phone size with the agreed teal, amber, glass and copper direction. Keep bright liquid, moving indicators and ports legible against the darker room. Restore the old portraits as planned. Ask a player using muted sound to identify the inlet, tell which way liquid is moving, and spot when collection has finished. Compare the same actions with a restrained sound pass and a fuller one.

### 4. Let unfinished work carry the next visit

Little Alchemy 2 offers a hint about something the player can make with items they already found, leaving the method for them to discover. Qimia can use a similar principle for a physical project. Show one useful possibility within reach, such as a card at the workbench showing what a cooling attachment makes possible with the player's current gear. [Little Alchemy 2 developer help](https://help.littlealchemy2.com/hints/using-hints)

At a natural stop, the lab can show a small crystal the player chose to grow, the actual progress of their unfinished batch, or the result a table could make next. On reopening, show the work in its real state where the player left it. Keep the invitation connected to an experiment or personal goal. The school stays available for an optional change of pace.

### 5. Observe chemistry in the player's actions

Habgood and Ainsworth's study embedded learning into the mechanics of a maths game for children aged 7–11 and compared it with a version where the learning was separate. This is a reason to test learning through purposeful actions. It cannot establish what Qimia's players will learn. Use a brief particle view only when it helps explain an observation the player just made. [Original intrinsic-integration study](https://www.tandfonline.com/doi/abs/10.1080/10508406.2010.508029)

After a player filters a cloudy sample, give them a clear salt solution and let them choose what to try. A good signal is that they try heating or compare the residue and can explain their choice in their own words. Later, offer a different sample and watch whether they reuse the idea without an arrow or prompt. The result can inform the tutorial without turning the observation into an in-game quiz.

## What to verify first

| Question | Observe | Decision it informs |
|---|---|---|
| **Do the second and third starter routes earn their space?** | After the first result, see what a player reconnects without coaching. Record what result they expected and whether they preferred the original setup. | If a route gets ignored, check whether its preview hides the payoff or the payoff itself is weak. |
| **Will people risk moving a connected bench?** | Have a batch in progress when another bench becomes available. Watch where the player puts it, how they connect it, and whether they notice any interrupted link. | Adjust preview, undo and recovery before adding more placement options. |
| **Is the valve a satisfying tool?** | Watch a player use it, do something else briefly, and recover from an over-diluted batch. | Decide how much attention the valve needs and whether stronger flow feedback helps. |
| **Does a new bench feel like a new kind of play?** | Ask a player to show how they operate the filter and the mold with the text minimized. | If the same input and feedback could describe both, change one of the interactions before adding more recipes. |
| **Did the player choose a reason to return?** | At a natural stop and on a later reopen, record what they intend to finish and where they head first. Note whether they return when there is no prompt. | Keep the project or growth signal that helped, and revisit the available goals if nobody names anything they want to do. |

Use these as qualitative phone tests. Keep the first three priorities in order: **a second route players choose voluntarily, a workshop they can rearrange confidently, and a different action that makes the next bench worth owning**.
