using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>Grams of water, table salt and sand in one place.</summary>
    [Serializable]
    public sealed class SaltMix
    {
        /// <summary>Grams of salt that 100 g of water holds at room temperature, as a fraction.</summary>
        public const float Solubility = 0.36f;
        public float water, salt, sand;
        public SaltMix() { }
        public SaltMix(float water, float salt, float sand) { this.water = water; this.salt = salt; this.sand = sand; }
        public float Total => water + salt + sand;
        public bool Empty => Total < 0.01f;
        /// <summary>Salt the water can no longer hold. More water dissolves it again.</summary>
        public float Crystals => Mathf.Max(0, salt - Solubility * water);
        public void Add(SaltMix other) { water += other.water; salt += other.salt; sand += other.sand; }
        /// <summary>Removes and returns a fraction of everything here.</summary>
        public SaltMix Take(float fraction)
        {
            if (fraction >= 1) { var all = new SaltMix(water, salt, sand); water = salt = sand = 0; return all; }
            var part = new SaltMix(water * fraction, salt * fraction, sand * fraction);
            water -= part.water; salt -= part.salt; sand -= part.sand;
            return part;
        }
    }

    [Serializable]
    public sealed class SaltDish
    {
        public bool wide;
        /// <summary>-1 on the tray, 0 the left place (the tube ends here), 1 the right place.</summary>
        public int spot = -1;
        public SaltMix mix = new SaltMix();
        /// <summary>Seconds since the dish was filled, and when its first crystals showed (-1: not yet). The last result stays until the next fill.</summary>
        public float age, firstCrystals = -1;
        /// <summary>The most water this fill has held: the mark the level sinks from.</summary>
        public float filled;
        /// <summary>This fill came down the tube.</summary>
        public bool piped;
        public float Area => wide ? 2 : 1;
        public float Capacity => SaltLab.DishDepth * Area;
        public bool Dry => mix.water <= 0;
        public bool Ready => Dry && mix.Crystals > 0.01f;
    }

    /// <summary>
    /// The connected lab's first pair (HANDOFF §2, pair A): filter sand from salt water, carry the clear filtrate, let it
    /// crystallize. One state that the room, both close-ups and the trial save all read. Every gram taken from the sample
    /// jar stays accounted for. Time is compressed; the wet sand's own water is ignored.
    /// </summary>
    [Serializable]
    public sealed class SaltLab
    {
        public const int Current = 1;
        public const float BeakerCapacity = 130, DishDepth = 160;
        /// <summary>Grams of water per second: through clean paper, through an open funnel, and off a narrow dish.</summary>
        private const float FilterRate = 14, OpenRate = 45, EvaporationRate = 5f / 6;
        public static SaltMix Portion => new SaltMix(100, 30, 20);
        public enum Place { Tray, Stand, Hand }
        /// <summary>What the drawing board offers: carry less, wait less, pour less, or a new bench that uses the salt.</summary>
        public enum Idea { Tube, Fan, Tank, Lamp }
        /// <summary>The header tank's portions, the grams of salt in one jar, the shelf's jars, and prices in coins.</summary>
        public const int TankPortions = 3, JarGrams = 30, ShelfJars = 6, JarPrice = 10, SecondPrice = 30, TankPrice = 50, LampPrice = 60, Spoon = 3;
        /// <summary>Moving air carries the damp air off a dish.</summary>
        private const float FanBoost = 2;

        public int version = Current;
        public bool paper, tube, planPinned, fan, fanPinned, tubeBuilt, fanBuilt, tank, tankPinned, tankBuilt, lampPinned;
        public Place beakerPlace;
        /// <summary>
        /// The first project's next step. It is read off the apparatus and never stored, so a mistake, a detour or a
        /// relaunch always comes back to the instruction that is useful now.
        /// </summary>
        public enum Goal { None, Filter, Watch, Take, Refilter, Carry, Grow, Choose }
        public Goal Next
        {
            get
            {
                if (sawCrystals) return FirstChoice ? Goal.Choose : Goal.None;
                if (narrow.mix.water > 0 || wide.mix.water > 0) return Goal.Grow;
                bool full = !beaker.Empty, sandy = full && !BeakerClear;
                if (beakerPlace == Place.Hand && full) return sandy ? Goal.Refilter : Goal.Carry;
                if (Dripping) return Goal.Watch;
                return sandy ? Goal.Refilter : full ? Goal.Take : Goal.Filter;
            }
        }
        /// <summary>The teacher leads until the first crystals, unless the player would rather try alone.</summary>
        public bool Guided => !sawCrystals && !solo;
        public SaltMix funnel = new SaltMix(), beaker = new SaltMix(), spill = new SaltMix(), held = new SaltMix(); // held: in the tank
        public float paperSand, jar;
        public SaltDish narrow = new SaltDish(), wide = new SaltDish { wide = true };
        /// <summary>Where the shelf stands (0: not placed yet), the jars on it, and the jars sold.</summary>
        public int shelf, jars, sold;
        public SaltBattery battery = new SaltBattery();
        public SaltSchool school = new SaltSchool();
        public SaltWing wing = new SaltWing();
        public SaltProducts products = new SaltProducts();
        public SaltMakes makes = new SaltMakes();
        public SaltGrow grow = new SaltGrow();
        public SaltAsks asks = new SaltAsks();
        public SaltRooms rooms = new SaltRooms();
        public SaltFriends friends = new SaltFriends();
        public SaltPace pace = new SaltPace();
        public Workshop workshop = new Workshop();
        /// <summary>A new game starts at the product bench, and its first sale leads on to the salt. A player who has begun the salt already is not held back.</summary>
        public bool Making => products.sold == 0 && !sawCrystals && portions == 0 && !paper;
        /// <summary>The player has begun the school lab's salt line, so its guide stays with them. For everyone else the workshop leads (Docs/GAME.md, Phase 8.1).</summary>
        public bool LineStarted => sawCrystals || portions > 0 || paper || ConnectedLab.OldGuide;
        /// <summary>
        /// The school lab's old production line stands only for those who have used any of it: the salt line, lamp, inks, growing shelf, Mariam's barrel,
        /// Luka's tables and Ana's exhibition (Docs/GAME.md, Phase 8.3). Read off the save, so nothing in an older one is lost; a new game never has them.
        /// </summary>
        public bool OldLab => LineStarted || sold > 0 || jars > 0 || lampPinned || battery.worked || wing.packer || school.ink.bench > SaltValve.Stage.Offered || school.ink.matched > 0
            || school.valve.stage > SaltValve.Stage.Offered || school.show.opened > 0 || grow.AnyGrown;
        // What the player has already done; guidance fades with it.
        public int portions, pours;
        public bool sawCrystals, walked;
        /// <summary>The player has looked at the furniture for sale.</summary>
        public bool homeSeen;
        /// <summary>The player asked to work without the teacher's step-by-step help.</summary>
        public bool solo;
        /// <summary>First uses led to their result, one bit each. The teacher helps with an improvement until its bit is set.</summary>
        public enum Lesson { Tube, Fan, Tank, Packer, Crystal }
        public int known;
        public bool Knows(Lesson lesson) => (known & 1 << (int)lesson) != 0;
        public void Learn(Lesson lesson) => known |= 1 << (int)lesson;
        /// <summary>Something new for the two salt benches has not shown yet what it does.</summary>
        public bool Learning => planPinned && !Knows(Lesson.Tube) || fanPinned && !Knows(Lesson.Fan) || tankPinned && !Knows(Lesson.Tank) || SaltLead.Brine(this);
        // The books: everything taken from the jar, and everything that left the apparatus.
        public SaltMix supplied = new SaltMix(), discarded = new SaltMix();
        public float packed;
        public double evaporated; // a running total of tiny steps: a float drifts by grams over a long game

        /// <summary>A day is 12 real minutes, 08:00 to 22:00. The clock then waits: nothing is lost by staying up, and only sleep starts a new day.</summary>
        public const float DaySeconds = 720, Morning = 8, Bedtime = 22;
        public int day = 1;
        public float dayTime;
        /// <summary>Grams that dried last night or while the app was closed (away), until the crystal bench is opened.</summary>
        public int nightSalt;
        public bool away;
        /// <summary>Seconds the news still stays when the packer has already taken the salt.</summary>
        public float news;
        private const float NewsSeconds = 120;
        /// <summary>The result stays while its salt waits in a dish, and for two minutes in any case.</summary>
        public bool NightNews => nightSalt > 0 && (narrow.Ready || wide.Ready || news > 0);
        public float Hour => Morning + (Bedtime - Morning) * Mathf.Clamp01(dayTime / DaySeconds);

        /// <summary>Set by Step for sound and motion; never saved.</summary>
        [NonSerialized] public bool FirstCrystalsNow, SpillingNow;

        public SaltDish At(int spot) => narrow.spot == spot ? narrow : wide.spot == spot ? wide : null;
        public bool Dripping => funnel.water > 0;
        public bool BeakerClear => !beaker.Empty && beaker.sand < 0.01f;
        public float FlowRate => paper ? FilterRate * (school.pleated ? 2 : 1) / (1 + paperSand / 40) : OpenRate; // sand slows the paper; shaking it out restores it

        /// <summary>Grams of water the vessel under the funnel can still take; none when nothing stands there.</summary>
        public bool PortionFits => Room >= Portion.water - 0.01f;
        private float Room => tube ? At(0) == null ? 0 : At(0).Capacity - At(0).mix.water : beakerPlace == Place.Stand ? BeakerCapacity - beaker.water : 0;

        // ------------------------------------------------------------ time

        public void Step(float dt)
        {
            Line(dt);
            news -= dt;
            battery.Step(dt);
            makes.Pass(dt);
            school.ink.strip.Step(dt, SaltInk.HomeSeconds, school.ink.lift);
        }

        /// <summary>An hour dries everything a full tank, or the packer with an empty box, can make.</summary>
        private const float LongestAway = 3600;
        /// <summary>
        /// The app was closed this long: the salt line went on as if the player had stayed, and the soap hardened. The battery and the
        /// ink strip waited, because nothing may be worn out or spoiled by being away.
        /// </summary>
        public void Away(float seconds)
        {
            const float step = 0.1f;
            float before = Harvest;
            for (float t = 0; t < Mathf.Min(seconds, LongestAway); t += step) Line(step);
            makes.Pass(seconds);
            int grams = Mathf.RoundToInt(Harvest - before);
            if (grams > 0) { nightSalt = grams; away = true; news = NewsSeconds; }
        }

        private void Line(float dt)
        {
            FirstCrystalsNow = SpillingNow = false;
            // The tank's float valve: the next portion runs only when the funnel is empty and the vessel below can take all of it.
            if (tank && held.water > 0 && funnel.Empty && PortionFits)
            {
                funnel.Add(held.Take(Portion.water / held.water));
                if (held.Empty) Learn(Lesson.Tank); // it has let every portion go by itself
            }
            if (funnel.Total > 0) // to the last trace, or it would drip for ever
            {
                var part = funnel.Take(funnel.water <= 0 ? 1 : FlowRate * dt / funnel.water);
                if (paper) { paperSand += part.sand; part.sand = 0; }
                var dish = At(0);
                if (tube ? dish != null : beakerPlace == Place.Stand)
                {
                    if (tube) { Fill(dish, part); dish.piped = true; } else Pour(part, beaker, BeakerCapacity);
                }
                if (part.Total > 0) { SpillingNow = true; spill.Add(part); }
            }
            Evaporate(narrow, dt); Evaporate(wide, dt);
            wing.Step(this, dt);
            workshop.Step(dt);
        }

        /// <summary>All dry salt so far: in the dishes, loose, and packed.</summary>
        private float Harvest => (narrow.Ready ? narrow.mix.salt : 0) + (wide.Ready ? wide.mix.salt : 0) + jar + packed;

        /// <summary>
        /// Until morning the apparatus runs exactly as it does while the player is there, so the night makes only what was
        /// prepared and what fits. Returns the grams of salt that dried meanwhile.
        /// </summary>
        public float Sleep()
        {
            const float step = 0.1f;
            float before = Harvest, night = (24 - Hour + Morning) * DaySeconds / (Bedtime - Morning);
            for (float t = 0; t < night; t += step) Step(step);
            day++; dayTime = 0;
            nightSalt = Mathf.RoundToInt(Harvest - before); away = false; news = NewsSeconds;
            return Harvest - before;
        }

        private void Evaporate(SaltDish dish, float dt)
        {
            if (dish.mix.water <= 0) return;
            float lost = Mathf.Min(EvaporationRate * (fan ? FanBoost : 1) * (school.warm ? 1.5f : 1) * dish.Area * dt, dish.mix.water);
            dish.mix.water -= lost; evaporated += lost; dish.age += dt;
            if (dish.firstCrystals >= 0 || dish.mix.Crystals < 0.05f) return;
            dish.firstCrystals = dish.age;
            sawCrystals = FirstCrystalsNow = true;
        }

        /// <summary>Moves what fits from one place to another; the rest stays where it was.</summary>
        private static bool Pour(SaltMix from, SaltMix to, float capacity)
        {
            float room = capacity - to.water;
            if (from.water > 0 && room <= 0.01f) return false;
            to.Add(from.Take(from.water <= room ? 1 : room / from.water));
            return true;
        }

        private static bool Fill(SaltDish dish, SaltMix from)
        {
            if (dish.mix.Empty) { dish.age = 0; dish.firstCrystals = -1; dish.filled = 0; dish.piped = false; }
            if (!Pour(from, dish.mix, dish.Capacity)) return false;
            dish.filled = Mathf.Max(dish.filled, dish.mix.water);
            return true;
        }

        // ------------------------------------------------------------ what the player does; false means nothing moved

        public bool PlacePaper() { if (paper) return false; paper = true; return true; }
        /// <summary>Lifts the paper out and shakes its sand into the bin.</summary>
        public bool TakePaper() { if (!paper) return false; paper = false; discarded.sand += paperSand; paperSand = 0; return true; }

        public bool PlaceBeaker() { if (tube || beakerPlace == Place.Stand) return false; beakerPlace = Place.Stand; return true; }
        public bool TakeBeaker() { if (beakerPlace == Place.Hand) return false; beakerPlace = Place.Hand; return true; }

        public bool PourSample()
        {
            if (!funnel.Empty) return false;
            var portion = NextPortion();
            supplied.Add(portion); funnel.Add(portion); portions++;
            return true;
        }

        /// <summary>Rock salt gathered at school makes a portion as salty as water can get.</summary>
        private SaltMix NextPortion()
        {
            var portion = Portion;
            if (school.rocks > 0) { school.rocks--; portion.salt = SaltMix.Solubility * portion.water; }
            return portion;
        }

        /// <summary>Fills the tank with as many whole portions as fit.</summary>
        public bool FillTank()
        {
            int count = Mathf.FloorToInt(TankPortions - held.water / Portion.water + 0.01f);
            if (!tank || count < 1) return false;
            for (int i = 0; i < count; i++) { var portion = NextPortion(); supplied.Add(portion); held.Add(portion); }
            portions += count;
            return true;
        }
        public bool PlaceTank() { if (!tankPinned || tank) return false; tank = tankBuilt = true; return true; }
        /// <summary>Only an empty tank comes down.</summary>
        public bool TakeTank() { if (!tank || !held.Empty) return false; tank = false; return true; }

        /// <summary>Back through the funnel: sandy water can always be filtered again.</summary>
        public bool PourBack() { if (beaker.Empty || !funnel.Empty) return false; funnel.Add(beaker.Take(1)); return true; }

        public bool PourInto(SaltDish dish)
        {
            if (dish.spot < 0 || beakerPlace != Place.Hand || beaker.Empty || !Fill(dish, beaker)) return false;
            pours++;
            return true;
        }

        public bool PlaceDish(SaltDish dish, int spot)
        {
            if (dish.spot == spot || At(spot) != null) return false;
            dish.spot = spot; return true;
        }
        /// <summary>Only an empty dish goes back on the tray.</summary>
        public bool TakeDish(SaltDish dish) { if (dish.spot < 0 || !dish.mix.Empty) return false; dish.spot = -1; return true; }

        /// <summary>Scrapes a dry dish: clean salt goes in the salt jar, sandy salt back to the sample jar (free, to filter again).</summary>
        public bool Collect(SaltDish dish)
        {
            if (!dish.Ready) return false;
            var dry = dish.mix.Take(1);
            if (dish.piped) Learn(Lesson.Tube);
            if (fan) Learn(Lesson.Fan);
            if (dry.sand > 0.01f) discarded.Add(dry); else jar += dry.salt;
            return true;
        }

        /// <summary>Whole jars the loose salt fills and the shelf has room for.</summary>
        public int Packable => Mathf.Min(ShelfJars - jars, Mathf.FloorToInt((jar + 0.5f) / JarGrams));
        public int Pack()
        {
            int count = Packable;
            if (count < 1) return 0;
            float grams = Mathf.Min(jar, count * JarGrams);
            jar -= grams; packed += grams; jars += count;
            return count;
        }
        /// <summary>Jars of salt to give away. Without the school lab's shelf the workshop's loose salt is counted in whole jars.</summary>
        public int SaltJars => LineStarted ? jars : jars + Mathf.FloorToInt((jar + 0.5f) / JarGrams);
        public void TakeJars(int count)
        {
            count = Mathf.Min(count, SaltJars); int more = Mathf.Max(0, count - jars);
            float grams = Mathf.Min(jar, more * JarGrams); jar -= grams; packed += grams; jars += more - count;
        }
        /// <summary>Takes jars off the shelf and returns the coins they bring.</summary>
        public int Sell(int count) { count = Mathf.Clamp(count, 0, jars); jars -= count; sold += count; return count * JarPrice; }

        public bool Wipe() { if (spill.Empty) return false; discarded.Add(spill.Take(1)); return true; }

        // The lamp bench takes the same salt water, or tap water and a spoon of the player's own salt.
        public bool PourCup(int cup) => beakerPlace == Place.Hand && !beaker.Empty && Pour(beaker, battery.cups[cup].mix, SaltCup.Capacity);
        public bool WaterCup(int cup)
        {
            var mix = battery.cups[cup].mix;
            float add = SaltCup.Capacity - mix.water;
            if (add <= 0.01f) return false;
            mix.water += add; supplied.water += add;
            return true;
        }
        /// <summary>A spoon only goes in while the water can still dissolve it.</summary>
        public bool SpoonCup(int cup)
        {
            var mix = battery.cups[cup].mix;
            if (jar < Spoon || mix.salt + Spoon > SaltMix.Solubility * mix.water) return false;
            jar -= Spoon; mix.salt += Spoon;
            return true;
        }
        public bool EmptyCup(int cup) { var mix = battery.cups[cup].mix; if (mix.Empty) return false; discarded.Add(mix.Take(1)); return true; }
        /// <summary>Hangs a saved design's strips. Cups it does not use are emptied, or they would break the row.</summary>
        public void Rebuild(SaltDesign design)
        {
            for (int i = 0; i < battery.cups.Length; i++)
            {
                Metal left = SaltBattery.Read(design.metals, i * 2), right = SaltBattery.Read(design.metals, i * 2 + 1);
                battery.Put(i, false, left); battery.Put(i, true, right);
                if (left == Metal.None && right == Metal.None) EmptyCup(i);
            }
        }

        /// <summary>There is salt water or salt to take to the lamp.</summary>
        public bool HasBrine => beakerPlace == Place.Hand && !beaker.Empty || jar >= Spoon || Array.Exists(battery.cups, c => c.mix.water > 0.5f);

        public bool Pinned(Idea idea) => idea == Idea.Tube ? planPinned : idea == Idea.Fan ? fanPinned : idea == Idea.Tank ? tankPinned : lampPinned;
        public bool Built(Idea idea) => idea == Idea.Tube ? tubeBuilt || tube : idea == Idea.Fan ? fanBuilt || fan : idea == Idea.Tank ? tankBuilt : lampPinned && battery.worked;
        /// <summary>A drawing can be pinned once both benches have been used; the tank only after the first choice.</summary>
        public bool CanPin(Idea idea) => sawCrystals && !Pinned(idea) && Offers(idea);
        /// <summary>The tank follows the first choice; the lamp bench follows the first improvement that works.</summary>
        private bool Offers(Idea idea) => idea == Idea.Tank ? !FirstChoice : idea != Idea.Lamp || Built(Idea.Tube) || Built(Idea.Fan);
        /// <summary>The board has room for three sheets: the oldest one that already works makes way.</summary>
        public List<Idea> Board()
        {
            var ideas = new List<Idea> { Idea.Tube, Idea.Fan, Idea.Tank, Idea.Lamp }.FindAll(Offers);
            if (ideas.Count > 3) ideas.Remove(ideas.Find(Built));
            return ideas;
        }
        /// <summary>The first improvement is free, and so is changing that choice before it is built.</summary>
        public int Price(Idea idea) => idea == Idea.Tank ? school.valve.stage == SaltValve.Stage.Complete ? 0 : TankPrice : idea == Idea.Lamp ? LampPrice - (school.wires ? SaltSchool.WiresOff : 0) : Built(idea == Idea.Tube ? Idea.Fan : Idea.Tube) ? SecondPrice : 0;
        /// <summary>The board has something new the player can pay for, and nothing bought still waits to be built.</summary>
        public bool CanAfford(int coins)
        {
            bool any = false;
            foreach (var idea in new[] { Idea.Tube, Idea.Fan, Idea.Tank, Idea.Lamp })
            {
                if (Pinned(idea) && !Built(idea)) return false;
                any |= CanPin(idea) && Price(idea) > 0 && Price(idea) <= coins;
            }
            return any;
        }
        /// <summary>
        /// Nika's lamp set stands in the lamp bench's corner from the first choice until the player buys a bench: something to
        /// do with the next portion while the first one dries. It has zinc and copper only, and keeps no designs.
        /// </summary>
        public bool Lent => sawCrystals && !FirstChoice && !lampPinned;
        /// <summary>The player has seen what the benches do and has not chosen an improvement yet.</summary>
        public bool FirstChoice => sawCrystals && !planPinned && !fanPinned;
        /// <summary>Pays for a drawing and pins it. An unbuilt first choice gives way to the other one.</summary>
        public bool Pin(Idea idea, ref int coins)
        {
            if (!CanPin(idea) || Price(idea) > coins) return false;
            coins -= Price(idea);
            if (idea == Idea.Tank)
            {
                if (school.valve.stage == SaltValve.Stage.Complete) school.valve.stage = SaltValve.Stage.Claimed; // earned, whichever way it is picked up
                return tankPinned = true;
            }
            if (idea == Idea.Lamp) return lampPinned = true;
            planPinned = idea == Idea.Tube || planPinned && Built(Idea.Tube);
            fanPinned = idea == Idea.Fan || fanPinned && Built(Idea.Fan);
            return true;
        }
        public bool PlaceFan() { if (!fanPinned || fan) return false; fan = fanBuilt = true; return true; }
        public bool TakeFan() { if (!fan) return false; fan = false; return true; }
        public bool PlaceTube()
        {
            if (!planPinned || tube) return false;
            if (beakerPlace == Place.Stand) beakerPlace = Place.Tray; // the beaker makes room, contents and all
            tube = tubeBuilt = true; return true;
        }
        public bool TakeTube() { if (!tube) return false; tube = false; return true; }

        /// <summary>Grams missing from the books; anything but about zero is a bug.</summary>
        public float Imbalance()
        {
            float water = held.water + funnel.water + beaker.water + spill.water + narrow.mix.water + wide.mix.water + discarded.water + (float)(evaporated - supplied.water);
            float salt = packed + held.salt + funnel.salt + beaker.salt + spill.salt + narrow.mix.salt + wide.mix.salt + discarded.salt + jar - supplied.salt;
            float sand = held.sand + funnel.sand + beaker.sand + spill.sand + narrow.mix.sand + wide.mix.sand + discarded.sand + paperSand - supplied.sand;
            water += wing.vat.water; salt += wing.vat.salt; sand += wing.vat.sand;
            foreach (var cup in battery.cups) { water += cup.mix.water; salt += cup.mix.salt; sand += cup.mix.sand; }
            return Mathf.Max(Mathf.Abs(water), Mathf.Abs(salt), Mathf.Abs(sand));
        }
    }
}
