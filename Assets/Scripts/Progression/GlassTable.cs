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
        public float Liquid => water + acid;
        public bool Empty => Liquid + salt + sand + chalk < 0.05f;
        /// <summary>Salt the water cannot hold any more: 36 g to 100 g of water.</summary>
        public float Solid => Mathf.Max(0, salt - 0.36f * water);
        public GlassMix() { }
        public GlassMix(float water, float salt = 0, float sand = 0, float acid = 0, float chalk = 0) { this.water = water; this.salt = salt; this.sand = sand; this.acid = acid; this.chalk = chalk; }
        public void Add(GlassMix other) { water += other.water; salt += other.salt; sand += other.sand; acid += other.acid; chalk += other.chalk; }
        public GlassMix Take(float part)
        {
            part = Mathf.Clamp01(part); var taken = new GlassMix(water * part, salt * part, sand * part, acid * part, chalk * part);
            water -= taken.water; salt -= taken.salt; sand -= taken.sand; acid -= taken.acid; chalk -= taken.chalk; return taken;
        }
        public void Clear() => water = salt = sand = acid = chalk = 0;
    }

    /// <summary>
    /// Chapter 9.1: one plain table with five places. The player puts separate glassware on it, joins neighbours with short tubes and does the
    /// pouring and heating by hand. The rules only; <see cref="GlassBench"/> draws them and <see cref="GlassGuide"/> suggests the next move.
    /// </summary>
    [Serializable]
    public sealed class GlassTable
    {
        /// <summary>Only add at the end: the numbers are in the save.</summary>
        public enum Piece { None, Flask, Beaker, Dish, Cooler, Jar, Burner, Filter }
        public enum Stuff { Brine, Tap, Vinegar, Chalk }
        public enum Recipe { None, Crystals, PureWater, Gas }
        public enum Mishap { Spill, SandThrough, BoilOver, Pop, FoamOver, Drip }

        public const int Places = 5;
        public const float FunnelHolds = 26, JarHolds = 100, PureEnough = 40, Calm = 0.78f, Hop = 0.6f, BoilsAt = 0.35f;

        [Serializable]
        public sealed class Place
        {
            public Piece vessel;
            public bool burner, filter;
            /// <summary>The flame as set, and how hot the vessel has become.</summary>
            public float flame, heat;
            public GlassMix mix = new GlassMix(), funnel = new GlassMix();
            /// <summary>Sand on the paper, foam in the neck, gas in the jar, and what was spilt in front of it.</summary>
            public float caught, foam, gas, stain, dripped;
            /// <summary>How close it is to boiling over or jumping out, 0 to 1.</summary>
            public float rage;
            /// <summary>Heat while crystals grew, weighed by the water that left: slow drying makes big ones.</summary>
            public float warmth, dried;
            public bool Bare => vessel == Piece.None && !burner && !filter;
            public float Holds => vessel == Piece.Dish ? 60 : vessel is Piece.Flask or Piece.Beaker ? 100 : 0;
            public bool Open => Holds > 0;
        }

        public Place[] places = NewPlaces();
        /// <summary>Tube i joins place i to the next one.</summary>
        public bool[] tubes = new bool[Places - 1];
        /// <summary>Times each recipe was finished, by its number, and the big crystals among them.</summary>
        public int[] made = new int[4];
        public int big;
        public Recipe recipe;
        /// <summary>Steam on the window, until it is wiped or clears.</summary>
        public float fog;
        public bool seen;
        /// <summary>The guide asks for a whole heap of chalk, and for a rest between portions of vinegar.</summary>
        [NonSerialized] public bool rest, heap;
        /// <summary>What went wrong since the screen last looked, and where.</summary>
        [NonSerialized] public List<(Mishap what, int place)> News = new List<(Mishap, int)>();

        private static Place[] NewPlaces() { var all = new Place[Places]; for (int i = 0; i < Places; i++) all[i] = new Place(); return all; }

        /// <summary>A damaged or older save is put right.</summary>
        public void Settle()
        {
            News ??= new List<(Mishap, int)>();
            if (places == null || places.Length != Places) places = NewPlaces();
            if (tubes == null || tubes.Length != Places - 1) tubes = new bool[Places - 1];
            if (made == null || made.Length != 4) Array.Resize(ref made, 4);
            foreach (var p in places) { p.mix ??= new GlassMix(); p.funnel ??= new GlassMix(); if (p.burner && p.filter) p.filter = false; p.flame = p.burner ? Mathf.Clamp01(p.flame) : 0; }
            for (int i = 0; i < tubes.Length; i++) tubes[i] &= Joins(i);
        }

        // ------------------------------------------------------------ placing

        public static int Stock(Piece piece) => piece is Piece.Flask or Piece.Beaker or Piece.Burner ? 2 : 1;
        public int Left(Piece piece)
        {
            int used = 0; foreach (var p in places) if (p.vessel == piece || piece == Piece.Burner && p.burner || piece == Piece.Filter && p.filter) used++;
            return Stock(piece) - used;
        }
        /// <summary>A burner stands under a flask or a dish, the filter over a beaker.</summary>
        public bool Fits(Piece piece, int at)
        {
            if (at < 0 || at >= Places) return false; var p = places[at];
            return piece switch
            {
                Piece.Burner => !p.burner && !p.filter && (p.vessel is Piece.None or Piece.Flask or Piece.Dish),
                Piece.Filter => !p.filter && !p.burner && (p.vessel is Piece.None or Piece.Beaker),
                Piece.None => false,
                _ => p.vessel == Piece.None && (!p.filter || piece == Piece.Beaker) && (!p.burner || piece is Piece.Flask or Piece.Dish),
            };
        }
        public bool Put(Piece piece, int at)
        {
            if (Left(piece) <= 0 || !Fits(piece, at)) return false; var p = places[at];
            if (piece == Piece.Burner) { p.burner = true; p.flame = 0; } else if (piece == Piece.Filter) p.filter = true; else p.vessel = piece;
            return true;
        }
        private bool Has(Piece piece, int at) => piece == Piece.Burner ? places[at].burner : piece == Piece.Filter ? places[at].filter : piece != Piece.None && places[at].vessel == piece;
        public bool Move(Piece piece, int from, int to)
        {
            if (from == to || !Has(piece, from) || !Fits(piece, to)) return false; Place a = places[from], b = places[to];
            if (piece == Piece.Burner) { b.burner = true; b.flame = a.flame; a.burner = false; a.flame = 0; }
            else if (piece == Piece.Filter) { b.filter = true; (a.funnel, b.funnel) = (b.funnel, a.funnel); b.caught = a.caught; a.caught = 0; a.filter = false; }
            else { b.vessel = piece; (a.mix, b.mix) = (b.mix, a.mix); b.heat = a.heat; b.foam = a.foam; b.gas = a.gas; b.warmth = a.warmth; b.dried = a.dried; Bared(from); }
            return true;
        }
        /// <summary>Back on the shelf. A vessel has to be empty; the filter gets new paper there.</summary>
        public bool Store(Piece piece, int at)
        {
            if (!Has(piece, at)) return false; var p = places[at];
            if (piece == Piece.Burner) { p.burner = false; p.flame = 0; return true; }
            if (piece == Piece.Filter) { p.filter = false; p.caught = 0; p.funnel.Clear(); return true; }
            if (!p.mix.Empty) return false; Bared(at); return true;
        }
        private void Bared(int at)
        {
            var p = places[at]; p.vessel = Piece.None; p.mix.Clear(); p.heat = p.foam = p.gas = p.rage = p.warmth = p.dried = p.dripped = 0;
            if (at > 0) tubes[at - 1] = false; if (at < tubes.Length) tubes[at] = false;
        }
        /// <summary>Down the sink: a mistake can always be begun again.</summary>
        public void Empty(int at) { var p = places[at]; p.mix.Clear(); p.foam = p.gas = p.rage = p.warmth = p.dried = 0; }

        // ------------------------------------------------------------ tubes

        public bool Joins(int i)
        {
            if (i < 0 || i >= tubes.Length) return false; Piece a = places[i].vessel, b = places[i + 1].vessel;
            bool Pair(Piece x, Piece y) => a == x && b == y || a == y && b == x;
            return Pair(Piece.Flask, Piece.Cooler) || Pair(Piece.Cooler, Piece.Beaker) || Pair(Piece.Flask, Piece.Jar);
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
        public int Find(Piece piece) { for (int i = 0; i < Places; i++) if (Has(piece, i)) return i; return -1; }

        // ------------------------------------------------------------ pouring

        /// <summary>What a gram of each bottle is made of. Tap water has a trace of salts, so only distilling makes it pure.</summary>
        private static GlassMix Of(Stuff stuff) => stuff switch { Stuff.Brine => new GlassMix(1, 0.2f, 0.12f), Stuff.Tap => new GlassMix(1, 0.012f), Stuff.Vinegar => new GlassMix(0, 0, 0, 1), _ => new GlassMix(0, 0, 0, 0, 1) };
        public static float Rate(Stuff stuff) => stuff switch { Stuff.Vinegar => 5, Stuff.Chalk => 10, _ => 14 };
        public bool Takes(int at, bool powder = false) => at >= 0 && at < Places && (places[at].filter && !powder || !places[at].filter && places[at].Open);
        public bool Pour(Stuff stuff, int at, float grams)
        {
            if (!Takes(at, stuff == Stuff.Chalk)) return false; var part = Of(stuff);
            if (stuff == Stuff.Chalk) { if (places[at].mix.chalk + grams > 40) return false; }
            part.water *= grams; part.salt *= grams; part.sand *= grams; part.acid *= grams; part.chalk *= grams; Into(at, part); return true;
        }
        /// <summary>From one vessel into another.</summary>
        public bool Decant(int from, int to, float grams)
        {
            var mix = places[from].mix; if (from == to || mix.Liquid < 0.05f || !Takes(to)) return false;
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
            Land(at, part);
        }
        private void Land(int at, GlassMix part)
        {
            var p = places[at]; float room = p.Holds - p.mix.Liquid;
            if (part.Liquid > room) { var spilt = part.Take(1 - Mathf.Max(0, room) / part.Liquid); Spill(at, spilt.Liquid); }
            if (p.Open) p.mix.Add(part);
        }
        private void Spill(int at, float grams) { places[at].stain = Mathf.Min(1, places[at].stain + grams / 25); if (grams > 0.01f) Tell(Mishap.Spill, at); }
        private void Tell(Mishap what, int at) { if (!News.Contains((what, at))) News.Add((what, at)); }

        // ------------------------------------------------------------ time

        /// <summary>Something is under way that goes on by itself.</summary>
        public bool Busy { get { foreach (var p in places) if (p.heat > 0.02f || p.flame > 0 && p.burner || p.funnel.Liquid > 0.05f || Reaction(p) > 0) return true; return false; } }
        public static float Reaction(Place p) => p.mix.chalk < 0.05f || p.mix.acid < 0.02f ? 0 : 0.4f * Mathf.Min(p.mix.acid, p.mix.chalk * 2);
        /// <summary>Steam a second at this heat.</summary>
        public static float Steam(Place p) => p.vessel != Piece.Flask || p.mix.Liquid < 0.5f ? 0 : Mathf.Clamp01((p.heat - BoilsAt) / (1 - BoilsAt)) * 5;

        public void Step(float dt)
        {
            fog = Mathf.Max(0, fog - dt / 120);
            for (int i = 0; i < Places; i++)
            {
                var p = places[i]; float aim = p.burner && p.vessel != Piece.None ? p.flame : 0;
                p.heat = Mathf.MoveTowards(p.heat, aim, dt * (aim > p.heat ? 0.22f : 0.3f));
                if (p.filter) Drain(p, i, dt);
                if (p.Open) React(p, i, dt);
                if (p.vessel == Piece.Flask) Boil(p, i, dt); else if (p.vessel == Piece.Dish) Dry(p, i, dt);
            }
        }

        private void Drain(Place p, int at, float dt)
        {
            if (p.funnel.Liquid < 0.02f) { p.caught += p.funnel.sand; p.funnel.Clear(); return; }
            var part = p.funnel.Take(6 * dt / p.funnel.Liquid); p.caught += part.sand; part.sand = 0; Land(at, part);
        }

        /// <summary>Vinegar and chalk: gas, and foam that climbs faster than it settles when there is too much at once.</summary>
        private void React(Place p, int at, float dt)
        {
            float rate = Reaction(p); p.foam = Mathf.Max(0, p.foam + (0.22f * rate - 0.5f * p.foam - 0.02f) * dt); if (rate <= 0) return;
            float used = Mathf.Min(rate * dt, p.mix.acid); p.mix.acid -= used; p.mix.water += used; p.mix.chalk = Mathf.Max(0, p.mix.chalk - used / 2);
            int jar = p.vessel == Piece.Flask ? Next(at, Piece.Jar) : -1; if (jar >= 0) places[jar].gas = Mathf.Min(JarHolds, places[jar].gas + used * 5.5f);
            if (p.foam < 1) return;
            p.mix.Take(0.5f); p.mix.acid *= 0.3f; p.foam = 0.5f; p.stain = 1; Tell(Mishap.FoamOver, at);
        }

        /// <summary>Only the water leaves the flask. A cooler turns its steam back into drops; without one it ends up on the window.</summary>
        private void Boil(Place p, int at, float dt)
        {
            float steam = Mathf.Min(Steam(p) * dt, p.mix.water);
            p.rage = Mathf.Clamp01(p.rage + (p.heat > Calm && p.mix.Liquid > 5 ? dt / 2.5f : -dt)); if (steam <= 0) return;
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
            float gone = Mathf.Min((0.4f + 3.6f * p.heat) * dt, p.mix.water), solid = p.mix.Solid;
            p.mix.water -= gone; if (p.mix.water < 0.05f) p.mix.water = 0;
            if (p.mix.Solid > solid) { p.warmth += p.heat * gone; p.dried += gone; }
            p.rage = Mathf.Clamp01(p.rage + (p.heat > Hop && p.mix.Solid > 2 && p.mix.water < 12 ? dt / 2.5f : -dt)); if (p.rage < 1) return;
            p.mix.salt *= 0.5f; p.flame = p.rage = 0; p.heat = 0.2f; Tell(Mishap.Pop, at); // the water shut inside the crystals bursts them
        }

        // ------------------------------------------------------------ results

        public bool Dried(int at) => places[at].vessel == Piece.Dish && places[at].mix.Liquid <= 0 && places[at].mix.salt > 0.5f;
        public bool Sandy(int at) => places[at].mix.sand > 0.3f;
        public bool Pure(int at) { var m = places[at].mix; return m.water > 0 && m.salt < 0.007f * m.water && m.sand < 0.01f && m.acid < 0.01f && m.chalk < 0.01f; }
        public bool BigOnes(int at) => places[at].dried > 0 && places[at].warmth / places[at].dried < 0.42f;
        /// <summary>The finished thing that can be taken from a place.</summary>
        public Recipe Ready(int at)
        {
            var p = places[at];
            if (Dried(at) && !Sandy(at) && p.mix.salt >= 2 && p.mix.chalk < 0.01f) return Recipe.Crystals;
            if (p.vessel == Piece.Beaker && !p.filter && p.mix.water >= PureEnough && Pure(at)) return Recipe.PureWater;
            return p.vessel == Piece.Jar && p.gas >= JarHolds ? Recipe.Gas : Recipe.None;
        }
        /// <summary>Takes it; the vessel is clean again.</summary>
        public Recipe Take(int at)
        {
            var what = Ready(at); if (what == Recipe.None) return what;
            made[(int)what]++; if (what == Recipe.Crystals && BigOnes(at)) big++; places[at].flame = 0; Empty(at); return what;
        }
    }
}
