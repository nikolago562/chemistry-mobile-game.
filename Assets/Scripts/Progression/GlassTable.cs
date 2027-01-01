using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>What a vessel holds, in grams. Vinegar counts as liquid; amounts and speeds are changed for play.</summary>
    [Serializable]
    public sealed class GlassMix
    {
        public float water, salt, sand, acid, chalk;
        /// <summary>Cabbage and its colour, baking soda, limewater's lime, dissolved and undissolved copper salt, white chalk made new, dissolved gas, and what a reaction leaves in the water.</summary>
        public float leaf, dye, soda, lime, copper, ore, white, fizz, left;
        /// <summary>Phase 9.5: hydrogen peroxide (a liquid), yeast, and the sodium acetate that vinegar and soda leave: "hot ice".</summary>
        public float perox, yeast, ice;
        /// <summary>Phase 9.8, everyday things: oil, lye, soap that is soft or dissolved and soap that has set, the grey scum of soap in hard water, citric acid, plaster, and plaster that has set.</summary>
        public float oil, lye, soap, bar, scum, citric, plaster, stone;
        public float Liquid => water + acid + perox + oil + soap;
        /// <summary>All of the everyday things together: none of it belongs in the recipes before them.</summary>
        public float Other => oil + lye + soap + bar + scum + citric + plaster + stone;
        public bool Empty => water + acid + perox + salt + sand + chalk + leaf + soda + lime + copper + ore + white + yeast + ice + Other < 0.05f;
        /// <summary>Salt the water cannot hold any more: 36 g of table salt or 32 g of the blue copper salt to 100 g of water.</summary>
        public float Solid => Mathf.Max(0, salt - 0.36f * water) + Mathf.Max(0, copper - 0.32f * water) + Mathf.Max(0, ice - 0.5f * water);
        public bool Dyed => dye > 0.12f * Liquid;
        public bool Sour => acid + citric > 0.06f * Liquid;
        public bool Basic => soda > 0.04f * Liquid || lye > 0.01f * Liquid && lye > 0.05f;
        /// <summary>Oil and soap: too thick to boil.</summary>
        public bool Thick => oil + soap > 0.4f * Liquid;
        public GlassMix() { }
        public GlassMix(float water, float salt = 0, float sand = 0, float acid = 0, float chalk = 0) { this.water = water; this.salt = salt; this.sand = sand; this.acid = acid; this.chalk = chalk; }
        public void Add(GlassMix o, float k = 1)
        {
            water += k * o.water; salt += k * o.salt; sand += k * o.sand; acid += k * o.acid; chalk += k * o.chalk; leaf += k * o.leaf; dye += k * o.dye;
            soda += k * o.soda; lime += k * o.lime; copper += k * o.copper; ore += k * o.ore; white += k * o.white; fizz += k * o.fizz; left += k * o.left; perox += k * o.perox; yeast += k * o.yeast; ice += k * o.ice;
            oil += k * o.oil; lye += k * o.lye; soap += k * o.soap; bar += k * o.bar; scum += k * o.scum; citric += k * o.citric; plaster += k * o.plaster; stone += k * o.stone;
        }
        public GlassMix Take(float part)
        {
            part = Mathf.Clamp01(part); var taken = new GlassMix(); taken.Add(this, part); if (part >= 1) Clear(); else Add(taken, -1); return taken;
        }
        public void Clear() => water = salt = sand = acid = chalk = leaf = dye = soda = lime = copper = ore = white = fizz = left = perox = yeast = ice = oil = lye = soap = bar = scum = citric = plaster = stone = 0;
    }

    /// <summary>
    /// Chapter 9.1: one plain table with five places. The player puts separate glassware on it, joins neighbours with short tubes and does the
    /// pouring and heating by hand. The rules only; <see cref="GlassBench"/> draws them and <see cref="GlassGuide"/> suggests the next move.
    /// </summary>
    [Serializable]
    public sealed partial class GlassTable
    {
        /// <summary>Only add at the end: the numbers are in the save.</summary>
        public enum Piece { None, Flask, Beaker, Dish, Cooler, Jar, Burner, Filter, Clips, Battery, Lamp }
        public enum Stuff { Brine, Tap, Vinegar, Chalk, Cabbage, Soda, Lime, Copper, Pure, Salt, Purple, Pink, Blue, Zinc, Key, Plate, Gem, Peroxide, Yeast, Oil, Lye, Citric, Plaster, Soap }
        public enum Recipe { None, Crystals, PureWater, Gas, Fizz, Purple, Pink, Blue, White, Vitriol, Tower, Metal, Cell, Key, Hydrogen, Oxygen, HotIce, Soap, Bubbles, Bomb, Stick }
        public enum Mishap { Spill, SandThrough, BoilOver, Pop, FoamOver, Drip, Mixed, Vanish, Burnt, Backward, Pool, Lather, Scum, Early }

        /// <summary>Places on a plain table; a double one has twice as many, so loops go by <see cref="places"/>.</summary>
        public const int Places = 5, Recipes = 21, Pieces = 11, Stuffs = 24;
        public const Recipe Last = Recipe.Stick;
        public const float JarHolds = 100, PureEnough = 40, Hop = 0.6f, BoilsAt = 0.35f, PaperEnough = 3;
        /// <summary>Better pieces from the catalogue: a wider filter, a steadier flame, a colder cooler.</summary>
        public float FunnelHolds => 26 + 11 * Grade(GlassLab.Upgrade.Filter);
        public float Calm => 0.78f + 0.075f * Grade(GlassLab.Upgrade.Burner); // the best one never boils over
        private int Grade(GlassLab.Upgrade what) => lab == null ? 0 : lab.Grade(what);

        /// <summary>Some materials are results of other recipes, taken from the shelf.</summary>
        public static Recipe From(Stuff stuff) => stuff switch { Stuff.Pure => Recipe.PureWater, Stuff.Salt => Recipe.Crystals, Stuff.Purple => Recipe.Purple, Stuff.Pink => Recipe.Pink, Stuff.Blue => Recipe.Blue, Stuff.Plate => Recipe.Metal, Stuff.Gem => Recipe.Vitriol, Stuff.Soap => Recipe.Soap, _ => Recipe.None };
        /// <summary>Grams in one finished thing.</summary>
        public static float Portion(Recipe recipe) => recipe switch { Recipe.PureWater => PureEnough, Recipe.Crystals => 8, Recipe.Metal => 1, Recipe.Vitriol or Recipe.Soap => 12, _ => 30 };
        public static bool Powder(Stuff stuff) => stuff is Stuff.Citric or Stuff.Plaster or Stuff.Soap or Stuff.Chalk or Stuff.Cabbage or Stuff.Soda or Stuff.Copper or Stuff.Salt or Stuff.Gem or Stuff.Yeast;

        [Serializable]
        public sealed class Place
        {
            public Piece vessel;
            public bool burner, filter;
            /// <summary>The holder over a beaker and what hangs in it: copper grown on a strip, how close it is to spoiling, seconds its lamp was lit, bad air, the current now, and the light gas in a jar.</summary>
            public bool clips; public Metal minus, plus; public float coat, rough, lit, fume, flow, light;
            /// <summary>Oxygen in a jar.</summary>
            public float oxy;
            /// <summary>A bath bomb has met water too early here, and it was said.</summary>
            public bool early;
            /// <summary>The flame as set, and how hot the vessel has become.</summary>
            public float flame, heat;
            public GlassMix mix = new GlassMix(), funnel = new GlassMix();
            /// <summary>Sand on the paper, foam in the neck, gas in the jar, and what was spilt in front of it.</summary>
            public float caught, foam, gas, stain, dripped;
            /// <summary>How close it is to boiling over or jumping out, 0 to 1.</summary>
            public float rage;
            /// <summary>Heat while crystals grew, weighed by the water that left: slow drying makes big ones.</summary>
            public float warmth, dried;
            /// <summary>White chalk on the filter's paper, and the most there was in the vessel, to one gram of water.</summary>
            public float paper, peak;
            /// <summary>A lighter layer floating on a salty one, and how much it is being stirred up, 0 to 1.</summary>
            public GlassMix top = new GlassMix(); public float stir;
            public bool Bare => vessel == Piece.None && !burner && !filter && !clips;
            public float Holds => vessel == Piece.Dish ? 60 : vessel is Piece.Flask or Piece.Beaker ? 100 : 0;
            public bool Open => Holds > 0;
        }

        public Place[] places = NewPlaces();
        /// <summary>Tube i joins place i to the next one.</summary>
        public bool[] tubes = new bool[Places - 1];
        /// <summary>Times each recipe was finished, by its number, and the big crystals among them.</summary>
        public int[] made = new int[Recipes];
        /// <summary>Something went wrong since the last finished thing.</summary>
        public bool messy;
        public int big;
        public Recipe recipe;
        /// <summary>Two tables in one.</summary>
        public bool wide;
        /// <summary>Steam on the window, until it is wiped or clears.</summary>
        public float fog;
        public bool seen;
        /// <summary>Whose glassware this is; without one (rules checks) the shelf is always full.</summary>
        [NonSerialized] public GlassLab lab;
        /// <summary>The guide asks for a whole heap of chalk, and for a rest between portions of vinegar.</summary>
        [NonSerialized] public bool rest, heap;
        /// <summary>What went wrong since the screen last looked, and where.</summary>
        [NonSerialized] public List<(Mishap what, int place)> News = new List<(Mishap, int)>();

        private static Place[] NewPlaces() { var all = new Place[Places]; for (int i = 0; i < Places; i++) all[i] = new Place(); return all; }

        /// <summary>A damaged or older save is put right.</summary>
        public void Settle()
        {
            News ??= new List<(Mishap, int)>();
            Fit();
            if (made == null || made.Length != Recipes) Array.Resize(ref made, Recipes);
            foreach (var p in places) { p.top ??= new GlassMix(); p.mix ??= new GlassMix(); p.funnel ??= new GlassMix(); if (p.burner && p.filter) p.filter = false; if (p.clips && (p.burner || p.filter)) p.clips = false; p.flame = p.burner ? Mathf.Clamp01(p.flame) : 0; }
            for (int i = 0; i < tubes.Length; i++) tubes[i] &= Joins(i);
        }

        // ------------------------------------------------------------ placing

        public static int Stock(Piece piece) => piece is Piece.Flask or Piece.Beaker or Piece.Burner or Piece.Clips ? 2 : 1;
        public int Used(Piece piece) { int used = 0; for (int i = 0; i < places.Length; i++) if (Has(piece, i)) used++; return used; }
        public int Left(Piece piece) => lab != null ? lab.Left(piece) : Stock(piece) - Used(piece);
        /// <summary>A burner stands under a flask or a dish, the filter over a beaker.</summary>
        public bool Fits(Piece piece, int at)
        {
            if (at < 0 || at >= places.Length) return false; var p = places[at];
            return piece switch
            {
                Piece.Clips => !p.clips && !p.filter && !p.burner && (p.vessel is Piece.None or Piece.Beaker),
                Piece.Burner => !p.burner && !p.filter && !p.clips && (p.vessel is Piece.None or Piece.Flask or Piece.Dish),
                Piece.Filter => !p.filter && !p.burner && !p.clips && (p.vessel is Piece.None or Piece.Beaker),
                Piece.None => false,
                _ => p.vessel == Piece.None && (!p.filter && !p.clips || piece == Piece.Beaker) && (!p.burner || piece is Piece.Flask or Piece.Dish),
            };
        }
        public bool Put(Piece piece, int at)
        {
            if (Left(piece) <= 0 || !Fits(piece, at)) return false; var p = places[at];
            if (piece == Piece.Burner) { p.burner = true; p.flame = 0; } else if (piece == Piece.Filter) p.filter = true; else if (piece == Piece.Clips) p.clips = true; else p.vessel = piece;
            Loosen(); return true;
        }
        /// <summary>A tube or wire whose ends no longer belong together falls off.</summary>
        private void Loosen() { for (int i = 0; i < tubes.Length; i++) tubes[i] &= Joins(i); }
        private bool Has(Piece piece, int at) => piece == Piece.Burner ? places[at].burner : piece == Piece.Filter ? places[at].filter : piece == Piece.Clips ? places[at].clips : piece != Piece.None && places[at].vessel == piece;
        public bool Move(Piece piece, int from, int to)
        {
            if (from == to || !Has(piece, from) || !Fits(piece, to)) return false; Place a = places[from], b = places[to];
            if (piece == Piece.Burner) { b.burner = true; b.flame = a.flame; a.burner = false; a.flame = 0; }
            else if (piece == Piece.Filter) { b.filter = true; (a.funnel, b.funnel) = (b.funnel, a.funnel); b.caught = a.caught; b.paper = a.paper; a.caught = a.paper = 0; a.filter = false; }
            else if (piece == Piece.Clips) { b.clips = true; b.minus = a.minus; b.plus = a.plus; b.coat = a.coat; b.rough = b.lit = 0; a.clips = false; a.minus = a.plus = Metal.None; a.coat = a.rough = a.lit = 0; }
            else { b.vessel = piece; (a.mix, b.mix) = (b.mix, a.mix); (a.top, b.top) = (b.top, a.top); b.stir = a.stir; b.peak = a.peak; b.heat = a.heat; b.foam = a.foam; b.gas = a.gas; b.light = a.light; b.oxy = a.oxy; b.warmth = a.warmth; b.dried = a.dried; Bared(from); }
            Loosen(); return true;
        }
        /// <summary>Back on the shelf. A vessel has to be empty; the filter gets new paper there.</summary>
        public bool Store(Piece piece, int at)
        {
            if (!Has(piece, at)) return false; var p = places[at];
            if (piece == Piece.Burner) { p.burner = false; p.flame = 0; return true; }
            if (piece == Piece.Filter) { p.filter = false; p.caught = p.paper = 0; p.funnel.Clear(); return true; }
            if (piece == Piece.Clips) { Unhang(at); p.clips = false; Loosen(); return true; }
            if (!p.mix.Empty) return false; Bared(at); return true;
        }
        private void Bared(int at)
        {
            var p = places[at]; p.vessel = Piece.None; p.mix.Clear(); p.top.Clear(); p.stir = p.peak = 0; p.heat = p.foam = p.oxy = p.gas = p.light = p.lit = p.rage = p.warmth = p.dried = p.dripped = 0;
            if (at > 0) tubes[at - 1] = false; if (at < tubes.Length) tubes[at] = false;
        }
        /// <summary>Down the sink: a mistake can always be begun again.</summary>
        public void Empty(int at) { var p = places[at]; p.mix.Clear(); p.top.Clear(); p.stir = p.peak = 0; p.foam = p.oxy = p.gas = p.light = p.lit = p.rage = p.warmth = p.dried = 0; }

        // ------------------------------------------------------------ tubes

        public bool Joins(int i)
        {
            if (i < 0 || i >= tubes.Length) return false; Piece a = places[i].vessel, b = places[i + 1].vessel;
            bool Pair(Piece x, Piece y) => a == x && b == y || a == y && b == x;
            if (Wire(i)) return true; if (places[i].clips || places[i + 1].clips) return Pair(Piece.Beaker, Piece.Jar);
            return Pair(Piece.Flask, Piece.Cooler) || Pair(Piece.Cooler, Piece.Beaker) || Pair(Piece.Flask, Piece.Jar) || Pair(Piece.Flask, Piece.Beaker);
        }
        /// <summary>Puts a tube in or takes it out. A flask has one stopper, so one tube.</summary>
        public bool Tube(int i)
        {
            if (!Joins(i)) return false; if (tubes[i]) { tubes[i] = false; return true; }
            foreach (int end in new[] { i, i + 1 }) if (places[end].vessel == Piece.Flask) { if (end > 0) tubes[end - 1] = false; if (end < tubes.Length) tubes[end] = false; }
            return tubes[i] = true;
        }
        /// <summary>The neighbour of a kind that a tube leads to, or -1.</summary>
        public int Next(int at, Piece kind)
        {
            if (at > 0 && tubes[at - 1] && places[at - 1].vessel == kind) return at - 1;
            return at >= 0 && at < tubes.Length && tubes[at] && places[at + 1].vessel == kind ? at + 1 : -1;
        }
        public int Find(Piece piece) { for (int i = 0; i < places.Length; i++) if (Has(piece, i)) return i; return -1; }

        // ------------------------------------------------------------ pouring

        /// <summary>What a gram of each bottle is made of. Tap water has a trace of salts, so only distilling makes it pure.</summary>
        private static GlassMix Of(Stuff stuff) => stuff switch
        {
            Stuff.Brine => new GlassMix(1, 0.2f, 0.12f), Stuff.Tap => new GlassMix(1, 0.012f), Stuff.Vinegar => new GlassMix(0, 0, 0, 1), Stuff.Chalk => new GlassMix(0, 0, 0, 0, 1), Stuff.Pure => new GlassMix(1), Stuff.Salt => new GlassMix(0, 1),
            Stuff.Cabbage => new GlassMix { leaf = 1 }, Stuff.Soda => new GlassMix { soda = 1 }, Stuff.Lime => new GlassMix(1) { lime = 0.15f }, Stuff.Copper or Stuff.Gem => new GlassMix { ore = 1 },
            Stuff.Oil => new GlassMix { oil = 1 }, Stuff.Lye => new GlassMix(0.75f) { lye = 0.25f }, Stuff.Citric => new GlassMix { citric = 1 }, Stuff.Plaster => new GlassMix { plaster = 1 }, Stuff.Soap => new GlassMix { bar = 1 },
            Stuff.Peroxide => new GlassMix { perox = 1 }, Stuff.Yeast => new GlassMix { yeast = 1 }, Stuff.Purple => new GlassMix(1) { dye = 0.2f }, Stuff.Pink => new GlassMix(0.9f, 0, 0, 0.1f) { dye = 0.18f }, _ => new GlassMix(1) { dye = 0.18f, soda = 0.06f },
        };
        public static float Rate(Stuff stuff) => stuff switch { Stuff.Vinegar or Stuff.Peroxide => 5, Stuff.Lye => 4, Stuff.Soda or Stuff.Yeast or Stuff.Citric or Stuff.Soap => 3, Stuff.Oil or Stuff.Plaster => 8, Stuff.Chalk or Stuff.Copper => 10, Stuff.Gem => 6, Stuff.Cabbage or Stuff.Salt => 6, _ => 14 };
        public bool Takes(int at, bool powder = false) => at >= 0 && at < places.Length && (places[at].filter && !powder || !places[at].filter && places[at].Open);
        public bool Pour(Stuff stuff, int at, float grams)
        {
            if (Hangs(stuff) || !Takes(at, Powder(stuff)) || Heaped(stuff, at, grams)) return false; if (lab != null && From(stuff) != Recipe.None && (grams = lab.Use(stuff, grams)) <= 0) return false;
            var part = new GlassMix(); part.Add(Of(stuff), grams); Into(at, part); return true;
        }
        /// <summary>A vessel takes only so much of a powder.</summary>
        public bool Heaped(Stuff stuff, int at, float grams = 1) { var m = places[at].mix; return stuff switch { Stuff.Chalk => m.chalk + grams > 40, Stuff.Cabbage => m.leaf + grams > 20, Stuff.Soda => m.soda + grams > 20, Stuff.Yeast => m.yeast + grams > 12, Stuff.Copper or Stuff.Gem => m.ore + m.copper + grams > 30, Stuff.Salt => m.salt + grams > 40, Stuff.Citric => m.citric + grams > 20, Stuff.Plaster => m.plaster + m.stone + grams > 30, Stuff.Soap => m.bar + m.soap + grams > 20, _ => false }; }
        /// <summary>From one vessel into another.</summary>
        public bool Decant(int from, int to, float grams)
        {
            var mix = places[from].mix; if (from == to || mix.Liquid < 0.05f || !Takes(to)) return false; Merge(from);
            Into(to, mix.Take(grams / mix.Liquid)); if (mix.Liquid < 0.05f && mix.Solid < 0.1f) mix.Clear(); return true;
        }
        private void Into(int at, GlassMix part)
        {
            var p = places[at];
            if (p.filter)
            {
                p.funnel.Add(part); float over = p.funnel.Liquid - FunnelHolds; if (over <= 0) return;
                var past = p.funnel.Take(over / p.funnel.Liquid); // over the paper's edge, sand and all
                bool clear = p.mix.sand <= 0.3f; Land(at, past); if (clear && p.mix.sand > 0.3f) Tell(Mishap.SandThrough, at); return;
            }
            // A coloured liquid without salt floats on a salty one, as long as it comes gently.
            if (p.vessel == Piece.Beaker && p.mix.Dyed && part.dye > 0 && p.mix.salt > 0.12f * p.mix.Liquid && part.salt < 0.05f * part.Liquid)
            {
                float over = p.mix.Liquid + p.top.Liquid + part.Liquid - p.Holds; if (over > 0) Spill(at, part.Take(over / part.Liquid).Liquid);
                p.top.Add(part); p.stir += part.Liquid * 0.09f; if (p.stir <= 1) return; Merge(at); p.foam = Mathf.Max(p.foam, 0.4f); Tell(Mishap.Mixed, at); return;
            }
            Merge(at); Land(at, part);
        }
        private void Merge(int at) { var p = places[at]; if (p.top.Empty) return; p.mix.Add(p.top); p.top.Clear(); p.stir = 0; }
        private void Land(int at, GlassMix part)
        {
            var p = places[at]; float room = p.Holds - p.mix.Liquid - p.top.Liquid;
            if (part.Liquid > room) { var spilt = part.Take(1 - Mathf.Max(0, room) / part.Liquid); Spill(at, spilt.Liquid); }
            if (p.Open) p.mix.Add(part);
        }
        private void Spill(int at, float grams) { places[at].stain = Mathf.Min(1, places[at].stain + grams / 25); if (grams > 0.01f) Tell(Mishap.Spill, at); }
        private void Tell(Mishap what, int at) { messy = true; if (!News.Contains((what, at))) News.Add((what, at)); }

        // ------------------------------------------------------------ time

        /// <summary>Something is under way that goes on by itself.</summary>
        public bool Busy { get { foreach (var p in places) if (p.heat > 0.02f || p.flame > 0 && p.burner || p.funnel.Liquid > 0.05f || p.flow > 0.02f || Reaction(p) > 0) return true; return false; } }
        /// <summary>Citric acid and soda do nothing to each other until water comes between them.</summary>
        public static float Sizzle(Place p) => p.mix.citric < 0.02f || p.mix.soda < 0.02f || p.mix.water < 0.5f ? 0 : 0.5f * Mathf.Min(p.mix.citric, p.mix.soda);
        public static float Reaction(Place p) { float solid = p.mix.chalk + p.mix.soda + p.mix.white; return Splitting(p) + Sizzle(p) + (solid < 0.05f || p.mix.acid < 0.02f ? 0 : 0.4f * Mathf.Min(p.mix.acid, solid * 2)); }
        /// <summary>Peroxide that yeast is taking apart, a second. The yeast stays.</summary>
        public static float Splitting(Place p) => p.mix.perox < 0.02f || p.mix.yeast < 0.05f ? 0 : 0.4f * Mathf.Min(p.mix.perox, p.mix.yeast * 1.6f);
        /// <summary>Steam a second at this heat.</summary>
        public float Speed(int at) => Next(at, Piece.Cooler) >= 0 ? 1.4f * (1 + 0.4f * Grade(GlassLab.Upgrade.Cooler)) : 1;
        public static float Steam(Place p) => p.vessel != Piece.Flask || p.mix.Liquid < 0.5f || p.mix.Thick ? 0 : Mathf.Clamp01((p.heat - BoilsAt) / (1 - BoilsAt)) * 5;

        public void Step(float dt)
        {
            fog = Mathf.Max(0, fog - dt / 120);
            Electricity(dt);
            for (int i = 0; i < places.Length; i++)
            {
                var p = places[i]; float aim = p.burner && p.vessel != Piece.None ? p.flame : 0;
                p.heat = Mathf.MoveTowards(p.heat, aim, dt * (aim > p.heat ? 0.22f : 0.3f));
                if (p.filter) Drain(p, i, dt);
                p.stir = Mathf.Max(0, p.stir - 0.5f * dt); if (p.Open) { React(p, i, dt); Soak(p, dt * Stirred); Household(p, i, dt); }
                if (p.vessel == Piece.Flask) Boil(p, i, dt); else if (p.vessel == Piece.Dish) Dry(p, i, dt);
            }
        }

        private void Drain(Place p, int at, float dt)
        {
            if (p.funnel.Liquid < 0.02f) { p.caught += p.funnel.sand + p.funnel.leaf + p.funnel.yeast + p.funnel.scum + p.funnel.bar + p.funnel.plaster + p.funnel.stone; p.paper += p.funnel.white; p.funnel.Clear(); return; }
            var part = p.funnel.Take(6 * dt * FunnelHolds / 26 / p.funnel.Liquid); p.caught += part.sand + part.leaf + part.yeast + part.scum + part.bar + part.plaster + part.stone; p.paper += part.white; part.sand = part.leaf = part.yeast = part.white = part.scum = part.bar = part.plaster = part.stone = 0; Land(at, part);
        }

        /// <summary>Warm water draws the colour out of cabbage and dissolves more of the copper salt.</summary>
        private static void Soak(Place p, float dt)
        {
            var m = p.mix; if (m.leaf > m.dye && p.heat > 0.3f && m.water > 1) m.dye = Mathf.Min(m.leaf, m.dye + 2.5f * dt);
            float more = Mathf.Min(m.ore, 3 * dt, (0.3f + p.heat) * m.water - m.copper); if (more > 0) { m.ore -= more; m.copper += more; if (m.ore < 0.02f) m.ore = 0; }
        }

        /// <summary>Gas led into a beaker: limewater turns white first, and clears again when it goes on for too long; plain water keeps the gas.</summary>
        private void Bubble(int at, float gas)
        {
            var p = places[at]; var m = p.mix; if (m.water < 1) return;
            if (m.lime > 0.02f) { float used = Mathf.Min(m.lime, gas * 0.11f); m.lime -= used; m.white += used * 1.3f; p.peak = Mathf.Max(p.peak, m.white / m.water); return; }
            if (m.white > 0.02f) { float lost = Mathf.Min(m.white, gas * 0.04f); m.white -= lost; m.left += lost; if (p.peak > 0.07f && m.white / m.water < p.peak / 2) { p.peak = 0; Tell(Mishap.Vanish, at); } return; }
            m.fizz = Mathf.Min(0.1f * m.water, m.fizz + gas * 0.04f);
        }

        /// <summary>Vinegar and chalk: gas, and foam that climbs faster than it settles when there is too much at once.</summary>
        private void React(Place p, int at, float dt)
        {
            if (p.mix.lime > 0 && p.mix.acid > 0) { float both = Mathf.Min(p.mix.lime, p.mix.acid); p.mix.lime -= both; p.mix.acid -= both; p.mix.water += both; p.mix.left += both; }
            if (p.mix.citric < 0.05f) p.early = false; float rate = Reaction(p); p.foam = Mathf.Max(0, p.foam + (0.22f * rate - 0.5f * p.foam - 0.02f) * dt); if (rate <= 0) return;
            float split = Splitting(p), apart = Mathf.Min(split * dt, p.mix.perox); p.mix.perox -= apart; p.mix.water += apart; if (apart > 0 && p.vessel == Piece.Flask && Next(at, Piece.Jar) is var bottle && bottle >= 0) places[bottle].oxy = Mathf.Min(JarHolds, places[bottle].oxy + apart * 5.5f);
            float fizz = Sizzle(p), met = Mathf.Min(fizz * dt, p.mix.citric, p.mix.soda / 1.3f); p.mix.citric -= met; p.mix.soda -= met * 1.3f; p.mix.left += met * 1.5f; p.mix.water += met * 0.3f;
            if (met > 0 && p.vessel == Piece.Dish && !p.early && p.mix.citric > 1) { p.early = true; Tell(Mishap.Early, at); }
            if (met > 0 && p.vessel == Piece.Flask) { int to = Next(at, Piece.Jar), into = Next(at, Piece.Beaker); if (to >= 0) places[to].gas = Mathf.Min(JarHolds, places[to].gas + met * 8); if (into >= 0 && !places[into].filter) Bubble(into, met * 8); }
            float used = Mathf.Min((rate - split - fizz) * dt, p.mix.acid); p.mix.acid -= used; p.mix.water += used; float eaten = used / 2, part = Mathf.Min(eaten, p.mix.soda); p.mix.soda -= part; p.mix.ice += part * 2; p.mix.left += used - part * 2; eaten -= part; part = Mathf.Min(eaten, p.mix.chalk); p.mix.chalk -= part; p.mix.white = Mathf.Max(0, p.mix.white - eaten + part);
            int jar = p.vessel == Piece.Flask ? Next(at, Piece.Jar) : -1, cup = p.vessel == Piece.Flask ? Next(at, Piece.Beaker) : -1; if (cup >= 0 && !places[cup].filter) Bubble(cup, used * 5.5f); if (jar >= 0) places[jar].gas = Mathf.Min(JarHolds, places[jar].gas + used * 5.5f);
            if (p.foam < 1) return;
            p.mix.Take(0.5f); p.mix.acid *= 0.3f; p.mix.perox *= 0.3f; p.mix.citric *= 0.3f; p.foam = 0.5f; p.stain = 1; Tell(Mishap.FoamOver, at);
        }

        /// <summary>Only the water leaves the flask. A cooler turns its steam back into drops; without one it ends up on the window.</summary>
        private void Boil(Place p, int at, float dt)
        {
            float steam = Mathf.Min(Steam(p) * Speed(at) * dt, p.mix.water);
            p.rage = Mathf.Clamp01(p.rage + (p.heat > Calm && p.mix.Liquid > 5 ? dt / 2.5f : -dt));
            if (p.mix.Thick && p.rage >= 1) { p.mix.Take(0.4f); p.flame = p.rage = 0; p.heat = 0.3f; p.stain = 1; Tell(Mishap.Lather, at); return; } if (steam <= 0) return;
            int cooler = Next(at, Piece.Cooler), cup = cooler < 0 ? -1 : Next(cooler, Piece.Beaker);
            p.mix.water -= steam;
            if (cup >= 0) Land(cup, new GlassMix(steam));
            else if (cooler >= 0) { var c = places[cooler]; c.dripped += steam; c.stain = Mathf.Min(1, c.stain + steam / 25); if (c.dripped > 5) { c.dripped = 0; Tell(Mishap.Drip, cooler); } }
            else fog = Mathf.Min(1, fog + steam / 45);
            if (p.rage < 1) return;
            var lost = p.mix.Take(0.4f); if (cup >= 0) { lost.Take(0.5f); Land(cup, lost); } // salty foam runs through the tube
            p.flame = p.rage = 0; p.heat = 0.3f; p.stain = 1; Tell(Mishap.BoilOver, at);
        }

        private void Dry(Place p, int at, float dt)
        {
            float airy = dt * Aired, gone = Mathf.Min((0.4f + 3.6f * p.heat) * airy, p.mix.water), solid = p.mix.Solid;
            p.mix.water -= gone; if (p.mix.water < 0.05f) p.mix.water = 0; p.mix.acid = Mathf.Max(0, p.mix.acid - (0.2f + 1.8f * p.heat) * airy); p.mix.perox = Mathf.Max(0, p.mix.perox - (0.2f + 1.8f * p.heat) * airy); // vinegar goes into the air too
            if (p.mix.Solid > solid) { p.warmth += p.heat * gone; p.dried += gone; }
            p.rage = Mathf.Clamp01(p.rage + (p.heat > Hop && p.mix.Solid > 2 && p.mix.water < 12 ? dt / 2.5f : -dt)); if (p.rage < 1) return;
            p.mix.salt *= 0.5f; p.mix.copper *= 0.5f; p.mix.ice *= 0.5f; p.flame = p.rage = 0; p.heat = 0.2f; Tell(Mishap.Pop, at); // the water shut inside the crystals bursts them
        }

        // ------------------------------------------------------------ results

        public bool Dried(int at) => places[at].vessel == Piece.Dish && places[at].mix.Liquid <= 0 && places[at].mix.salt + places[at].mix.copper + places[at].mix.ice > 0.5f;
        public bool Sandy(int at) => places[at].mix.sand > 0.3f;
        public bool Pure(int at) { var m = places[at].mix; return m.water > 0 && m.salt < 0.007f * m.water && m.fizz < 0.02f * m.water && Plain(m) && m.sand < 0.01f; }
        /// <summary>Nothing in it but water, salt, sand and gas.</summary>
        public static bool Plain(GlassMix m) => m.acid + m.chalk + m.leaf + m.dye + m.soda + m.lime + m.copper + m.ore + m.white + m.left + m.perox + m.yeast + m.ice + m.Other < 0.02f;
        public bool BigOnes(int at) => places[at].dried > 0 && places[at].warmth / places[at].dried < 0.42f;
        /// <summary>The finished thing that can be taken from a place.</summary>
        public Recipe Ready(int at)
        {
            var p = places[at]; var m = p.mix; if (p.clips) return Made(at); if (Everyday(p) is var daily && daily != Recipe.None) return daily; if (m.Other + p.top.Other > 0.3f) return Recipe.None;
            if (p.filter && p.paper >= PaperEnough && p.caught < 0.5f && p.funnel.Liquid < 0.05f) return Recipe.White;
            if (Dried(at) && !Sandy(at) && m.chalk + m.ore + m.leaf + m.white < 0.5f && m.dye < 0.5f && m.soda + m.yeast < 0.5f) return m.ice > 0.5f ? m.ice >= 3 && m.salt + m.copper < 0.5f ? Recipe.HotIce : Recipe.None : m.salt >= 2 && m.copper < 0.2f ? Recipe.Crystals : m.copper >= 4 && m.salt < 0.5f ? Recipe.Vitriol : Recipe.None;
            if (p.vessel == Piece.Jar) return Gases(p) > 1 ? Recipe.None : p.oxy >= JarHolds ? Recipe.Oxygen : p.gas >= JarHolds ? Recipe.Gas : p.light >= JarHolds ? Recipe.Hydrogen : Recipe.None;
            if (p.vessel != Piece.Beaker || p.funnel.Liquid > 0.05f) return Recipe.None;
            if (!p.top.Empty) return m.Sour && p.top.Basic && p.top.Liquid >= 20 && m.Liquid >= 20 ? Recipe.Tower : Recipe.None;
            if (!p.filter && m.water >= PureEnough && Pure(at)) return Recipe.PureWater;
            if (!p.filter && m.water >= 34 && m.fizz >= 0.09f * m.water && m.salt < 0.007f * m.water && m.sand < 0.01f && Plain(m)) return Recipe.Fizz;
            if (!m.Dyed || m.Liquid < 24 || m.sand + m.leaf + m.chalk + m.white + m.yeast + m.perox > 0.3f || m.copper + m.ore + m.lime > 0.3f || m.salt > 1.5f || Reaction(p) > 0) return Recipe.None;
            return m.Sour ? Recipe.Pink : m.Basic ? Recipe.Blue : m.acid < 0.02f * m.Liquid && m.soda < 0.015f * m.Liquid ? Recipe.Purple : Recipe.None;
        }
        public static int Gases(Place p) => (p.gas > 1 ? 1 : 0) + (p.light > 1 ? 1 : 0) + (p.oxy > 1 ? 1 : 0);
        /// <summary>One boiling fills two bottles of what other recipes begin with; a vessel with twice as much liquid gives one more.</summary>
        public int Count(int at) { var m = places[at].mix; return Ready(at) switch { Recipe.PureWater => m.water >= 80 ? 3 : 2, Recipe.Purple => m.Liquid >= 56 ? 3 : 2, Recipe.Pink or Recipe.Blue => m.Liquid >= 56 ? 2 : 1, Recipe.Fizz => m.water >= 76 ? 2 : 1, Recipe.Cell => Cells(at), _ => 1 }; }
        /// <summary>Takes it to the lab's shelf, unless it was used up in a test; the vessel is clean again.</summary>
        public Recipe Take(int at, bool keep = true)
        {
            var what = Ready(at); if (what == Recipe.None) return what; int count = Count(at); var p = places[at];
            bool large = what is Recipe.Crystals or Recipe.Vitriol && BigOnes(at); made[(int)what]++; if (large && what == Recipe.Crystals) big++;
            // The first battery stays on the lab's own shelf as a piece: it drives what comes after.
            if (what == Recipe.Cell && lab != null && lab.owned[(int)Piece.Battery] == 0) { lab.owned[(int)Piece.Battery] = 1; count--; }
            if (keep && count > 0) lab?.Keep(what, large, count); lab?.Learn(what, messy); messy = false;
            if (what == Recipe.White) { p.paper = p.caught = 0; return what; }
            if (what == Recipe.Cell) { var (a, b) = Loop(at); for (int i = a; i <= b; i++) if (places[i].lit >= 2) { Unhang(i, true); Empty(i); } return what; } if (p.clips) Unhang(at, what == Recipe.Key); p.flame = 0; Empty(at); return what;
        }
    }
}
