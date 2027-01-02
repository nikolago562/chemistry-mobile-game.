using System;
using System.Collections.Generic;
using UnityEngine;
using Piece = ChemistryGame.GlassTable.Piece;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Stuff = ChemistryGame.GlassTable.Stuff;

namespace ChemistryGame
{
    /// <summary>
    /// Chapter 9.2: the one compact lab of a new game. Which glassware is owned, where the plain tables stand, what has been made and not yet
    /// given away, and who is waiting for it. The rules only; <see cref="GlassRoom"/> shows them.
    /// </summary>
    [Serializable]
    public sealed class GlassLab
    {
        [Serializable]
        public sealed class Stand { public float x, y; public GlassTable table = new GlassTable(); }

        /// <summary>Someone who comes in and wants one thing the lab can make.</summary>
        public sealed class Order { public string Who, Ask, Why, Thanks; public Recipe Want; public int Pay; }

        public const int TablePrice = 60, ThirdPrice = 140, WidePrice = 180, WingPrice = 320, BigBonus = 5, SkyPrice = 2400;
        /// <summary>Where the big telescope stands, and from where it is used.</summary>
        public static readonly Vector2 ScopeAt = new Vector2(3.05f, -2.85f); private static readonly Vector2 ScopeUse = new Vector2(2.2f, -2.65f); private static readonly Rect Scope = new Rect(2.75f, -2.85f, 0.6f, 0.3f);
        /// <summary>A third table has its place in the second room.</summary>
        public int MaxTables => look.wing ? 3 : 2;
        public int NextPrice => stands.Count < 2 ? TablePrice : ThirdPrice;
        /// <summary>Seconds between two visitors.</summary>
        public const float Gap = 7;
        /// <summary>A table's footprint; its lower middle is where it "stands".</summary>
        public const float Wide = 5.6f, Long = 10.8f, Deep = 1.2f, Grid = 0.5f;
        public const float HalfWidth = 7, Lowest = -2, Highest = 1.5f;
        public static readonly Vector2 First = new Vector2(0, 0.5f), Entry = new Vector2(0, 3.2f), GuestAt = new Vector2(2.4f, 3), StoreUse = new Vector2(-2.9f, 3.4f), GoodsUse = new Vector2(5.1f, 3.3f);
        /// <summary>What stands in front of the back wall's aisle and never moves: the sofa, a plant and the cat's bed.</summary>
        public static readonly Rect[] Fixed = { new Rect(4.1f, -2.8f, 2.4f, 0.7f), new Rect(-6.8f, -2.8f, 0.8f, 0.5f), new Rect(-5.7f, -2.9f, 1.3f, 0.7f) };

        /// <summary>The second room's corners, and where tables can stand there.</summary>
        private static readonly Rect[] Beyond = { new Rect(8, -2.8f, 0.8f, 0.5f), new Rect(14.5f, -2.8f, 0.8f, 0.5f) }; private const float WingFrom = 7.9f, WingTo = 15.2f;

        public List<Stand> stands = new List<Stand>();
        /// <summary>By <see cref="Piece"/>, and by <see cref="Recipe"/>: made and not yet given, and given so far.</summary>
        public int[] owned = new int[GlassTable.Pieces], stock = new int[GlassTable.Recipes], sold = new int[GlassTable.Recipes];
        /// <summary>By <see cref="Recipe"/>: grams left in an opened one, how well it is known, and how many lie in the sale box.</summary>
        public float[] open = new float[GlassTable.Recipes];
        public int[] points = new int[GlassTable.Recipes], box = new int[GlassTable.Recipes];
        /// <summary>Bought materials by <see cref="Stuff"/>, and better pieces by <see cref="Upgrade"/>.</summary>
        public bool[] supplies = new bool[GlassTable.Stuffs]; public int[] grades = new int[Upgrades];
        /// <summary>The orders on the board, counted from 1; where the search for the next begins, and seconds until it comes.</summary>
        public int[] jobs = new int[Board]; public int jobTurn; public float jobWait; public int jobsDone;
        /// <summary>The sale box was used once.</summary>
        public bool sent;
        /// <summary>Big crystals among the ones in stock.</summary>
        public int big;
        /// <summary>The waiting visitor's order, counted from 1; 0: nobody. Then the last visitors' orders, newest first, and the dice for the next.</summary>
        public int guest, luck; public List<int> lately = new List<int>();
        /// <summary>By order: how often it was filled.</summary>
        public int[] helped = Array.Empty<int>();
        public bool heard, bought, moved;
        /// <summary>Phase 9.6, by <see cref="Recipe"/>: how many had been made by the last morning, and which were dreamt of.</summary>
        public int[] dawn = new int[GlassTable.Recipes]; public bool[] dreamt = new bool[GlassTable.Recipes];
        /// <summary>Phase 9.5: what is found out and done at school.</summary>
        public SchoolWork school = new SchoolWork();
        /// <summary>Phase 9.7: walls, floors, things to hang, and the second room.</summary>
        public GlassLook look = new GlassLook();
        public float wait;

        // ------------------------------------------------------------ the save

        public void Settle()
        {
            (look ??= new GlassLook()).Settle(); (school ??= new SchoolWork()).Settle(); Array.Resize(ref dawn, GlassTable.Recipes); Array.Resize(ref dreamt, GlassTable.Recipes);
            helped ??= Array.Empty<int>(); Array.Resize(ref helped, Orders.Length); stands ??= new List<Stand>(); stands.RemoveAll(s => s == null); if (stands.Count > MaxTables) stands.RemoveRange(MaxTables, stands.Count - MaxTables);
            Array.Resize(ref owned, GlassTable.Pieces); Array.Resize(ref stock, GlassTable.Recipes); Array.Resize(ref sold, GlassTable.Recipes); Array.Resize(ref open, GlassTable.Recipes); Array.Resize(ref points, GlassTable.Recipes); Array.Resize(ref box, GlassTable.Recipes);
            Array.Resize(ref supplies, GlassTable.Stuffs); Array.Resize(ref grades, Upgrades); Array.Resize(ref jobs, Board); for (int i = 0; i < Board; i++) if (jobs[i] < 0 || jobs[i] > Jobs.Length || jobs[i] > 0 && Learning && OnlyWater(Jobs[jobs[i] - 1])) jobs[i] = 0; jobTurn = Mathf.Clamp(jobTurn, 0, Jobs.Length - 1);
            // The first table opens on pure water, and nobody has to choose anything first.
            if (stands.Count == 0) stands.Add(new Stand { x = First.x, y = First.y, table = new GlassTable { recipe = Recipe.PureWater, seen = true } });
            foreach (var piece in new[] { Piece.Flask, Piece.Beaker, Piece.Cooler, Piece.Burner }) owned[(int)piece] = Mathf.Max(1, owned[(int)piece]);
            foreach (var s in stands) { s.table ??= new GlassTable(); s.table.Settle(); s.table.lab = this; }
            Straighten();
            if (guest < 0 || guest > Orders.Length) guest = 0; if (guest > 0 && Waiting.Want == Recipe.PureWater && sold[(int)Recipe.PureWater] > 0 && !CanServe) guest = 0; lately ??= new List<int>(); lately.RemoveAll(i => i < 1 || i > Orders.Length); big = Mathf.Clamp(big, 0, stock[(int)Recipe.Crystals]);
        }

        // ------------------------------------------------------------ equipment

        public static int Price(Piece piece) => piece switch { Piece.Dish => 15, Piece.Jar => 15, Piece.Filter => 20, Piece.Beaker => 12, Piece.Flask => 20, Piece.Burner => 25, Piece.Cooler => 30, Piece.Clips => 25, Piece.Lamp => 20, Piece.Battery => 70, _ => 0 };
        /// <summary>Rows of five places; a double table counts twice.</summary>
        public int Rows { get { int rows = 0; foreach (var s in stands) rows += s.table.wide ? 2 : 1; return rows; } }
        /// <summary>More places can use more of everything, beakers and holders most of all.</summary>
        public int Most(Piece piece) => Rows < 2 ? GlassTable.Stock(piece) : piece == Piece.Beaker ? 4 : piece == Piece.Clips ? Mathf.Min(4, Rows + 1) : 2;
        public int Used(Piece piece) { int used = 0; foreach (var s in stands) used += s.table.Used(piece); return used; }
        public int Left(Piece piece) => Mathf.Max(0, owned[(int)piece] - Used(piece));
        public bool Has(Piece piece) => owned[(int)piece] > 0;
        public bool Buy(Piece piece, ref int coins)
        {
            if (piece == Piece.None || owned[(int)piece] >= Most(piece) || coins < Cost(piece, coins)) return false; bool first = Starting;
            coins -= Cost(piece, coins); owned[(int)piece]++; bought = true; if (first && !Starting) { wait = Mathf.Min(wait, 1); Suit(Recipe.Gas); } return true;
        }
        /// <summary>The opening: only water can be made, so the jar is the one thing worth buying. It ends with the first new recipe.</summary>
        public bool Starting => !Array.Exists(Orders, o => o.Want != Recipe.PureWater && CanMake(o.Want));
        /// <summary>Until three different things were sold, the teacher stays and says every step.</summary>
        public bool Learning { get { int kinds = 0; foreach (int n in sold) if (n > 0) kinds++; return kinds < 3; } }
        /// <summary>What a piece costs now. Whoever spent the first coins on something else still gets the jar, for whatever is left.</summary>
        public int Cost(Piece piece, int coins) => piece == Piece.Jar && sold[(int)Recipe.PureWater] > 0 && Starting ? Mathf.Min(coins, Price(piece)) : Price(piece);
        /// <summary>Sets a table to what somebody asked for, so nobody has to look for the recipe. Free mixing and, later on, work in progress are left alone.</summary>
        public void Suit(Recipe want)
        {
            if (stock[(int)want] > 0 || stands.Exists(s => s.table.recipe == want)) return;
            foreach (var s in stands) if (s.table.recipe != Recipe.None && (Learning || !s.table.Busy)) { s.table.recipe = want; s.table.seen = true; return; }
        }
        /// <summary>A table that stands where it may not, or in somebody's way, goes to the first free place.</summary>
        private void Straighten() { for (int i = 0; i < stands.Count; i++) if (!Free(i, new Vector2(stands[i].x, stands[i].y)) && Room(i) is Vector2 at) { stands[i].x = at.x; stands[i].y = at.y; } }
        public bool BuyWing(ref int coins) { if (look.wing || coins < WingPrice) return false; coins -= WingPrice; look.wing = true; Straighten(); return true; }
        /// <summary>The far goal, for when nothing else is left to save for. It is only for looks.</summary>
        public bool BuySky(ref int coins) { if (look.sky || coins < SkyPrice) return false; coins -= SkyPrice; look.sky = true; Straighten(); return true; }
        public bool BuyTable(ref int coins)
        {
            if (stands.Count >= MaxTables || coins < NextPrice || !(Room(-1) is Vector2 at)) return false;
            coins -= NextPrice; bought = true; stands.Add(new Stand { x = at.x, y = at.y, table = new GlassTable { lab = this } }); return true;
        }

        /// <summary>The first plain table that has room for a second one beside it becomes a double one.</summary>
        public bool BuyWide(ref int coins)
        {
            if (coins < WidePrice) return false;
            for (int i = 0; i < stands.Count; i++)
            {
                var s = stands[i]; if (s.table.wide) continue; var here = new Vector2(s.x, s.y); if (!Free(i, here, Long)) { if (!(Room(i, Long) is Vector2 at)) continue; here = at; }
                s.x = here.x; s.y = here.y; s.table.Widen(); coins -= WidePrice; return bought = true;
            }
            return false;
        }
        public int Wides { get { int n = 0; foreach (var s in stands) if (s.table.wide) n++; return n; } }

        // ------------------------------------------------------------ materials, better pieces, mastery

        /// <summary>Only add at the end: the numbers are in the save.</summary>
        public enum Upgrade { Filter, Burner, Cooler, Box, Battery, Stir, Scoop, Fan }
        public const int Grades = 3, Upgrades = 8;
        /// <summary>Phase 9.8: a helper is bought once. It saves a little time and never does a recipe.</summary>
        public static bool Helper(Upgrade what) => what >= Upgrade.Stir;
        public static int Top(Upgrade what) => Helper(what) ? 1 : Grades;
        /// <summary>How often it was made better, 0 to 3; each time costs more. That is where coins go when all glassware is there.</summary>
        public int Grade(Upgrade what) => grades[(int)what];
        /// <summary>The next step's price, or 0 at the best.</summary>
        public int Price(Upgrade what) => Grade(what) >= Top(what) ? 0 : (what switch { Upgrade.Stir => new[] { 160 }, Upgrade.Scoop => new[] { 120 }, Upgrade.Fan => new[] { 200 }, Upgrade.Filter => new[] { 50, 140, 320 }, Upgrade.Burner => new[] { 60, 170, 380 }, Upgrade.Cooler => new[] { 80, 220, 480 }, Upgrade.Battery => new[] { 90, 240, 520 }, _ => new[] { 50, 150, 350 } })[Grade(what)];
        public bool Better(Upgrade what) => Grade(what) > 0;
        public bool Buy(Upgrade what, ref int coins) { int price = Price(what); if (price == 0 || coins < price) return false; coins -= price; grades[(int)what]++; return bought = true; }
        /// <summary>One sack lasts for good; 0: it is always there.</summary>
        public static int Price(Stuff stuff) => stuff switch { Stuff.Cabbage => 15, Stuff.Soda => 20, Stuff.Lime => 35, Stuff.Copper => 60, Stuff.Zinc => 30, Stuff.Key => 35, Stuff.Peroxide => 40, Stuff.Yeast => 25, Stuff.Oil => 20, Stuff.Lye => 45, Stuff.Citric => 30, Stuff.Plaster => 40, _ => 0 };
        public bool Has(Stuff stuff) => GlassTable.From(stuff) is var from && from != Recipe.None ? stock[(int)from] > 0 || open[(int)from] > 0.05f : Price(stuff) == 0 ? stuff is Stuff.Brine or Stuff.Tap || Has(Piece.Jar) : supplies[(int)stuff];
        public bool Buy(Stuff stuff, ref int coins) { if (Price(stuff) == 0 || supplies[(int)stuff] || coins < Price(stuff)) return false; coins -= Price(stuff); return supplies[(int)stuff] = bought = true; }
        /// <summary>How much of a made thing the shelf holds for pouring.</summary>
        public float Grams(Stuff stuff) { var from = GlassTable.From(stuff); return from == Recipe.None ? float.MaxValue : open[(int)from] + stock[(int)from] * GlassTable.Portion(from); }
        /// <summary>Pours from the shelf, opening the next one when the last is empty.</summary>
        public float Use(Stuff stuff, float grams)
        {
            int k = (int)GlassTable.From(stuff); grams = Mathf.Min(grams, Grams(stuff)); if (grams <= 0) return 0;
            if (open[k] < grams && stock[k] > 0) { stock[k]--; open[k] += GlassTable.Portion((Recipe)k); if (k == (int)Recipe.Crystals) big = Mathf.Min(big, stock[k]); }
            open[k] -= grams; if (open[k] < 0.05f) open[k] = 0; return grams;
        }

        public static readonly int[] Stars = { 2, 6, 12 };
        /// <summary>0 to 3 stars. A thing made without a mishap counts double.</summary>
        public int Level(Recipe recipe) { int level = 0; foreach (int need in Stars) if (points[(int)recipe] >= need) level++; return level; }
        public void Learn(Recipe recipe, bool messy) => points[(int)recipe] += messy ? 1 : 2;
        /// <summary>What has to be known, and with how many stars, before the book opens a recipe.</summary>
        public static (Recipe what, int stars)[] Opens(Recipe recipe) => recipe switch
        {
            Recipe.Fizz => new[] { (Recipe.Gas, 1) }, Recipe.Purple => new[] { (Recipe.PureWater, 1), (Recipe.Crystals, 1) }, Recipe.Pink or Recipe.Blue => new[] { (Recipe.Purple, 1) },
            Recipe.White => new[] { (Recipe.Fizz, 1), (Recipe.Crystals, 1) }, Recipe.Vitriol => new[] { (Recipe.Crystals, 2) }, Recipe.Tower => new[] { (Recipe.Pink, 1), (Recipe.Blue, 1) },
            Recipe.Metal => new[] { (Recipe.Crystals, 1), (Recipe.Fizz, 1) }, Recipe.Cell => new[] { (Recipe.Metal, 1) }, Recipe.Key => new[] { (Recipe.Cell, 1), (Recipe.Vitriol, 1) }, Recipe.Hydrogen => new[] { (Recipe.Cell, 1) }, Recipe.Oxygen => new[] { (Recipe.Gas, 1) }, Recipe.HotIce => new[] { (Recipe.Gas, 1), (Recipe.Crystals, 1) },
            Recipe.Soap => new[] { (Recipe.Crystals, 1), (Recipe.Purple, 1) }, Recipe.Bubbles => new[] { (Recipe.Soap, 1) }, Recipe.Bomb => new[] { (Recipe.Fizz, 1), (Recipe.Soap, 1) }, Recipe.Stick => new[] { (Recipe.White, 1), (Recipe.Purple, 1) }, _ => Array.Empty<(Recipe, int)>(),
        };
        /// <summary>In the book: opened by what is mastered, or found out alone.</summary>
        public bool Knows(Recipe recipe) => Made(recipe) > 0 || Taught(recipe) && Array.TrueForAll(Opens(recipe), n => Met(n.what, n.stars));
        /// <summary>Two recipes come from the school's atom table: whoever has seen the molecules there can make the thing here.</summary>
        public bool Taught(Recipe recipe) => recipe == Recipe.Oxygen ? school.Done(SchoolWork.Line.Atoms, SchoolWork.OxygenStep) : recipe != Recipe.HotIce || school.Done(SchoolWork.Line.Atoms, SchoolWork.IceStep);
        /// <summary>One star is met by having made it at all, even messily.</summary>
        public bool Met(Recipe what, int stars) => Level(what) >= stars || stars == 1 && Made(what) > 0;

        public static Stuff[] Stuffs(Recipe recipe) => recipe switch
        {
            Recipe.PureWater or Recipe.Crystals => new[] { Stuff.Brine }, Recipe.Gas => new[] { Stuff.Chalk, Stuff.Vinegar }, Recipe.Fizz => new[] { Stuff.Pure, Stuff.Chalk, Stuff.Vinegar }, Recipe.Purple => new[] { Stuff.Pure, Stuff.Cabbage },
            Recipe.Pink => new[] { Stuff.Purple, Stuff.Vinegar }, Recipe.Blue => new[] { Stuff.Purple, Stuff.Soda }, Recipe.White => new[] { Stuff.Lime, Stuff.Chalk, Stuff.Vinegar }, Recipe.Vitriol => new[] { Stuff.Pure, Stuff.Copper },
            Recipe.Tower => new[] { Stuff.Pink, Stuff.Salt, Stuff.Blue }, Recipe.Metal => new[] { Stuff.Pure, Stuff.Copper, Stuff.Zinc }, Recipe.Cell => new[] { Stuff.Zinc, Stuff.Plate, Stuff.Pure, Stuff.Salt },
            Recipe.Key => new[] { Stuff.Key, Stuff.Plate, Stuff.Pure, Stuff.Gem }, Recipe.Hydrogen => new[] { Stuff.Pure, Stuff.Soda }, Recipe.Oxygen => new[] { Stuff.Yeast, Stuff.Peroxide }, Recipe.HotIce => new[] { Stuff.Soda, Stuff.Vinegar },
            Recipe.Soap => new[] { Stuff.Oil, Stuff.Lye }, Recipe.Bubbles => new[] { Stuff.Pure, Stuff.Soap }, Recipe.Bomb => new[] { Stuff.Soda, Stuff.Citric, Stuff.Oil }, Recipe.Stick => new[] { Stuff.Plaster, Stuff.Purple }, _ => Array.Empty<Stuff>(),
        };
        /// <summary>Materials of a recipe that still have to be bought.</summary>
        public List<Stuff> Short(Recipe recipe) => new List<Stuff>(Array.FindAll(Stuffs(recipe), s => Price(s) > 0 && !Has(s)));

        public static Piece[] Needs(Recipe recipe) => recipe switch
        {
            Recipe.Fizz => new[] { Piece.Flask, Piece.Beaker }, Recipe.Purple => new[] { Piece.Flask, Piece.Burner, Piece.Filter, Piece.Beaker }, Recipe.Pink or Recipe.Blue or Recipe.Tower => new[] { Piece.Beaker },
            Recipe.White => new[] { Piece.Flask, Piece.Beaker, Piece.Filter, Piece.Beaker }, Recipe.Vitriol => new[] { Piece.Flask, Piece.Burner, Piece.Dish },
            Recipe.PureWater => new[] { Piece.Flask, Piece.Burner, Piece.Cooler, Piece.Beaker }, Recipe.Crystals => new[] { Piece.Beaker, Piece.Filter, Piece.Dish, Piece.Burner },
            Recipe.Gas => new[] { Piece.Flask, Piece.Jar }, Recipe.Metal => new[] { Piece.Beaker, Piece.Clips }, Recipe.Cell => new[] { Piece.Beaker, Piece.Clips, Piece.Lamp },
            Recipe.Key => new[] { Piece.Battery, Piece.Lamp, Piece.Beaker, Piece.Clips }, Recipe.Hydrogen => new[] { Piece.Battery, Piece.Beaker, Piece.Clips, Piece.Jar }, Recipe.Oxygen => new[] { Piece.Flask, Piece.Jar }, Recipe.HotIce => new[] { Piece.Beaker, Piece.Dish, Piece.Burner },
            Recipe.Soap => new[] { Piece.Flask, Piece.Burner, Piece.Dish }, Recipe.Bubbles => new[] { Piece.Beaker }, Recipe.Bomb or Recipe.Stick => new[] { Piece.Dish }, _ => Array.Empty<Piece>(),
        };
        /// <summary>With what is owned, and with what can be made from it.</summary>
        public bool CanMake(Recipe recipe) => Knows(recipe) && Lacks(recipe).Count == 0 && Short(recipe).Count == 0 && Array.TrueForAll(Stuffs(recipe), s => GlassTable.From(s) == Recipe.None || CanMake(GlassTable.From(s)));
        public List<Piece> Lacks(Recipe recipe)
        {
            var lacks = new List<Piece>(); var needs = Needs(recipe); for (int i = 0; i < needs.Length; i++) { int want = 0; for (int k = 0; k <= i; k++) if (needs[k] == needs[i]) want++; if (owned[(int)needs[i]] < want) lacks.Add(needs[i]); } return lacks;
        }
        public int Made(Recipe recipe) { int all = 0; foreach (var s in stands) all += s.table.made[(int)recipe]; return all; }
        public void Keep(Recipe recipe, bool large, int count = 1) { stock[(int)recipe] += count; if (large && recipe == Recipe.Crystals) big++; }

        // ------------------------------------------------------------ the sale box and the board

        /// <summary>What one is worth in the sale box; a mastered thing is worth more.</summary>
        public static int Worth(Recipe recipe) => recipe switch { Recipe.PureWater => 10, Recipe.Gas => 10, Recipe.Crystals => 13, Recipe.Fizz => 20, Recipe.Purple => 20, Recipe.Pink => 26, Recipe.Blue => 26, Recipe.White => 28, Recipe.Vitriol => 32, Recipe.Tower => 125, Recipe.Metal => 30, Recipe.Cell => 65, Recipe.Key => 165, Recipe.Hydrogen => 32, Recipe.Oxygen => 38, Recipe.HotIce => 34, Recipe.Soap => 42, Recipe.Bubbles => 36, Recipe.Bomb => 38, Recipe.Stick => 40, _ => 0 };
        /// <summary>More for the second and the third star.</summary>
        public int Skill(Recipe recipe) => 2 * Mathf.Max(0, Level(recipe) - 1);
        public int Value(Recipe recipe) => Worth(recipe) + Skill(recipe);
        public int BoxHolds => 5 + 3 * Grade(Upgrade.Box);
        public int Boxed { get { int all = 0; foreach (int n in box) all += n; return all; } }
        public int BoxPay { get { int pay = 0; for (int i = 1; i < box.Length; i++) pay += box[i] * Value((Recipe)i); return pay; } }
        public bool ToBox(Recipe recipe) { int k = (int)recipe; if (stock[k] <= 0 || Boxed >= BoxHolds) return false; stock[k]--; box[k]++; sent = true; big = Mathf.Min(big, stock[1]); return true; }
        public bool FromBox(Recipe recipe) { int k = (int)recipe; if (box[k] <= 0) return false; box[k]--; stock[k]++; return true; }

        /// <summary>A bigger order on the board: several things for one person, better paid than one by one.</summary>
        public sealed class Job
        {
            public string Who, Ask, Thanks; public (Recipe what, int n)[] Wants;
            public int Pay { get { float all = 0; foreach (var (what, n) in Wants) all += Worth(what) * n; return Mathf.RoundToInt(all * 1.6f / 5) * 5; } }
        }
        public const int Board = 3;
        public const float JobGap = 45;
        public static readonly Job[] Jobs =
        {
            new Job { Who = "mariam", Wants = new[] { (Recipe.PureWater, 2) }, Ask = "მწერიჭამიას დები ჰყავს. ორი ჭიქა სუფთა წყალი მინდა.", Thanks = "ახლა მთელი ოჯახი გაიხარებს!" },
            new Job { Who = "giorgi", Wants = new[] { (Recipe.Crystals, 2), (Recipe.PureWater, 1) }, Ask = "კიბისთვის მარილი მინდა, აკუმულატორისთვის კი სუფთა წყალი.", Thanks = "კიბეც მზადაა და მანქანაც!" },
            new Job { Who = "lasha", Wants = new[] { (Recipe.Gas, 2) }, Ask = "ორი ქილა აირი მინდა: ბუშტების შეჯიბრი გვაქვს!", Thanks = "ჩემი ბუშტი ყველაზე დიდხანს ცურავდა!" },
            new Job { Who = "luka", Wants = new[] { (Recipe.Crystals, 2), (Recipe.Gas, 1) }, Ask = "გამოფენაზე კრისტალებს და ჩამქრალ სანთელს ვაჩვენებ.", Thanks = "ყველას უკვირდა, სანთელი ვინ ჩააქრო!" },
            new Job { Who = "ketevan", Wants = new[] { (Recipe.Fizz, 1), (Recipe.PureWater, 1) }, Ask = "წყალმცენარეს გაზიან და უბრალო წყალში შევადარებ.", Thanks = "გაზიანში უფრო სწრაფად იზრდება!" },
            new Job { Who = "elene", Wants = new[] { (Recipe.Purple, 1), (Recipe.Crystals, 1) }, Ask = "იისფერ ცაზე მარილის ფიფქები უნდა დავხატო.", Thanks = "ნახე, როგორ ბრწყინავს!" },
            new Job { Who = "ana", Wants = new[] { (Recipe.Purple, 2) }, Ask = "კომბოსტოს საღებავით გავარკვევ, რომელი სითხეა მჟავე.", Thanks = "ლიმონში ვარდისფერი გახდა!" },
            new Job { Who = "elene", Wants = new[] { (Recipe.Pink, 1), (Recipe.Blue, 1) }, Ask = "მზის ჩასვლას ვხატავ: ვარდისფერი და ლურჯი მელანი მინდა.", Thanks = "ორივე ერთი კომბოსტოდანაა? წარმოუდგენელია!" },
            new Job { Who = "nika", Wants = new[] { (Recipe.White, 1), (Recipe.PureWater, 1) }, Ask = "ღობეს თეთრად ვღებავ. საღებავი და სუფთა წყალი მინდა.", Thanks = "ღობე ახალივითაა!" },
            new Job { Who = "luka", Wants = new[] { (Recipe.Vitriol, 1), (Recipe.Crystals, 1) }, Ask = "გამოფენაზე თეთრი და ლურჯი კრისტალი გვერდიგვერდ დავდოთ!", Thanks = "ფორმებიც სხვადასხვა აქვთ, არა მარტო ფერი." },
            new Job { Who = "mariam", Wants = new[] { (Recipe.Blue, 1), (Recipe.White, 1) }, Ask = "სათბურის აბრისთვის ლურჯი და თეთრი საღებავი მინდა.", Thanks = "ახლა ყველა იპოვის სათბურს!" },
            new Job { Who = "ana", Wants = new[] { (Recipe.Tower, 1), (Recipe.Fizz, 1) }, Ask = "დაბადების დღისთვის რაღაც საოცარი მინდა მაგიდაზე!", Thanks = "ფენები მართლა არ ირევა! ეს საუკეთესო საჩუქარია." },
            new Job { Who = "giorgi", Wants = new[] { (Recipe.Cell, 1), (Recipe.Metal, 1) }, Ask = "ზარი უნდა შევაკეთო: ბატარეა და ცოტა სპილენძი მინდა.", Thanks = "ზარი ისევ რეკავს!" },
            new Job { Who = "lasha", Wants = new[] { (Recipe.Hydrogen, 1), (Recipe.Gas, 1) }, Ask = "ორი ბუშტი მინდა: ერთი აფრინდეს, მეორე ჩამოვარდეს!", Thanks = "ერთი ჭერზეა, მეორე იატაკზე. ვერავინ მიხვდა, რატომ!" },
            new Job { Who = "luka", Wants = new[] { (Recipe.Key, 1), (Recipe.Vitriol, 1) }, Ask = "გამოფენაზე ლურჯ კრისტალს და მისგან გაკეთებულ სპილენძს ვაჩვენებ.", Thanks = "ლურჯიდან წითელი! ყველას უკვირს." },
            new Job { Who = "nika", Wants = new[] { (Recipe.Cell, 2) }, Ask = "ბებიას რადიოს ორი ბატარეა უნდა.", Thanks = "რადიო მღერის და ბებიაც!" },
            new Job { Who = "ketevan", Wants = new[] { (Recipe.Oxygen, 1), (Recipe.Gas, 1) }, Ask = "ორ ქილას გვერდიგვერდ დავდგამ და სანთლით შევამოწმებთ.", Thanks = "ერთში ჩაქრა, მეორეში აენთო. ბავშვები ტაშს უკრავდნენ!" },
            new Job { Who = "elene", Wants = new[] { (Recipe.HotIce, 1), (Recipe.Vitriol, 1) }, Ask = "თეთრი ნემსები და ლურჯი ქვები უნდა დავხატო.", Thanks = "ორივე კრისტალია, მაგრამ რა განსხვავებულია!" },
            // Phase 9.8.
            new Job { Who = "nika", Wants = new[] { (Recipe.Soap, 1), (Recipe.Bomb, 1) }, Ask = "ბებიას დაბადების დღეა. საპონი და შუშხუნა ბურთი მინდა.", Thanks = "ბებია აბაზანიდან აღარ გამოდის!" },
            new Job { Who = "lasha", Wants = new[] { (Recipe.Bubbles, 2) }, Ask = "ბუშტების დღესასწაული გვაქვს. ორი ჭიქა საპნიანი წყალი მინდა!", Thanks = "ეზო ბუშტებით გაივსო!" },
            new Job { Who = "elene", Wants = new[] { (Recipe.Stick, 2) }, Ask = "ეზოში დიდი სურათი უნდა დავხატო. ორი ფერადი ცარცი მინდა.", Thanks = "სურათი მეორე სართულიდანაც ჩანს!" },
            new Job { Who = "mariam", Wants = new[] { (Recipe.Soap, 2) }, Ask = "სათბურის ონკანთან ორი საპონი უნდა დავდო.", Thanks = "ახლა ყველა სუფთა ხელებით მოდის!" },
        };
        /// <summary>At the start water was just made for the first customer; an order for more of it comes later.</summary>
        private static bool OnlyWater(Job job) => Array.TrueForAll(job.Wants, w => w.what == Recipe.PureWater);
        public Job Posted(int slot) => jobs[slot] > 0 ? Jobs[jobs[slot] - 1] : null;
        public bool CanFill(int slot) => Posted(slot) is Job job && Array.TrueForAll(job.Wants, w => stock[(int)w.what] >= w.n);
        public bool AnyFilled { get { for (int i = 0; i < Board; i++) if (CanFill(i)) return true; return false; } }
        /// <summary>The first orders come after a few customers; then an empty place is filled after a while, and all of them by morning.</summary>
        public bool Post(float dt)
        {
            if (Served < 2 || (jobWait -= dt) > 0) return false; int slot = Array.IndexOf(jobs, 0); if (slot < 0) return false;
            for (int k = 0; k < Jobs.Length; k++) { int i = (jobTurn + k) % Jobs.Length; if (Array.IndexOf(jobs, i + 1) >= 0 || Learning && OnlyWater(Jobs[i]) || !Array.TrueForAll(Jobs[i].Wants, w => CanMake(w.what))) continue; jobs[slot] = i + 1; jobTurn = (i + 1) % Jobs.Length; jobWait = JobGap; return true; }
            jobWait = 5; return false;
        }
        public Job Fill(int slot, ref int coins)
        {
            if (!CanFill(slot)) return null; var job = Posted(slot); foreach (var (what, n) in job.Wants) { stock[(int)what] -= n; sold[(int)what] += n; } big = Mathf.Min(big, stock[1]);
            coins += job.Pay; jobs[slot] = 0; jobsDone++; jobWait = Mathf.Max(jobWait, 12); return job;
        }

        // ------------------------------------------------------------ visitors

        public static readonly Order[] Orders =
        {
            new Order { Who = "mariam", Want = Recipe.PureWater, Pay = 20, Ask = "ჩემი მწერიჭამია მცენარე ჭკნება. ერთი ჭიქა სუფთა წყალი მჭირდება!", Why = "ონკანის წყალში მარილების კვალია და მის ფესვებს ვნებს.", Thanks = "ზუსტად ეს უნდოდა! ხვალ ფოთლებს ისევ გაშლის." },
            new Order { Who = "lasha", Want = Recipe.Gas, Pay = 20, Ask = "ერთი ქილა ნახშირორჟანგი მინდა. საპნის ბუშტი უნდა გავაჩერო ჰაერში!", Why = "ეს აირი ჰაერზე მძიმეა, ბუშტი კი მსუბუქია.", Thanks = "ვაა! ბუშტი აირზე დაცურავს და ძირს აღარ ვარდება!" },
            new Order { Who = "elene", Want = Recipe.Crystals, Pay = 25, Ask = "ზამთრის სურათს ვხატავ. მარილის კრისტალები მომცემ?", Why = "სველ საღებავზე მარილს თუ მოაყრი, ფიფქები გაჩნდება.", Thanks = "ნახე, საღებავი მარილისკენ გაიქცა! ნამდვილი ფიფქებია." },
            new Order { Who = "nika", Want = Recipe.PureWater, Pay = 20, Ask = "ბებიას უთოსთვის სუფთა წყალი მინდა. ონკანის წყალი მას აფუჭებს.", Why = "წყალი ორთქლად მიდის, მარილები კი უთოში რჩება და ჭედავს.", Thanks = "ახლა უთო აღარ გაიჭედება. ბებია გაიხარებს!" },
            new Order { Who = "ketevan", Want = Recipe.Gas, Pay = 20, Ask = "აკვარიუმის მცენარეებს ნახშირორჟანგი აკლია. ერთი ქილა გაქვს?", Why = "მცენარე სინათლეზე ამ აირისგან საკვებს ამზადებს.", Thanks = "უკვე პატარა ბუშტები ჩნდება: ეს ჟანგბადია!" },
            new Order { Who = "giorgi", Want = Recipe.Crystals, Pay = 25, Ask = "კიბე მოიყინა და ყველას ფეხი უცურდება. მარილი გაქვს?", Why = "მარილიანი წყალი უფრო დიდ სიცივეში იყინება, ამიტომ ყინული დნება.", Thanks = "ყინული უკვე დნება. ახლა კიბეზე ავალთ!" },
            new Order { Who = "ana", Want = Recipe.PureWater, Pay = 20, Ask = "ჩემს წყალმცენარეებს მიკროსკოპში ვაკვირდები. მინა სუფთა წყლით უნდა გავრეცხო.", Why = "ონკანის წყალი როცა შრება, მინაზე თეთრი ლაქები რჩება.", Thanks = "არც ერთი ლაქა! ახლა ყველაფერი ჩანს." },
            new Order { Who = "luka", Want = Recipe.Crystals, Pay = 25, Ask = "გამოფენისთვის მარილის კრისტალები მინდა. დიდებში მეტს გადავიხდი!", Why = "ნელა თუ გააშრობ, კრისტალი დიდი იზრდება.", Thanks = "კუბებია! ყველა კრისტალს სწორი კუთხეები აქვს." },
            // Phase 9.3; only add at the end, the numbers are in the save.
            new Order { Who = "giorgi", Want = Recipe.Fizz, Pay = 35, Ask = "ერთი ჭიქა გაზიანი წყალი მინდა ცდისთვის. ქიშმიში უნდა ვაცეკვო!", Why = "ბუშტები ქიშმიშს ეკვრის და ზემოთ აჰყავს.", Thanks = "ცეკვავს! ადის, ჩამოდის და ისევ ადის!" },
            new Order { Who = "ana", Want = Recipe.Purple, Pay = 32, Ask = "კომბოსტოს იისფერი საღებავი მომცემ? მჟავეს უნდა ვეძებო.", Why = "ეს საღებავი ფერს იცვლის: მჟავეში წითლდება, სოდიანში ლურჯდება.", Thanks = "ახლა საიდუმლო დეტექტივი ვარ!" },
            new Order { Who = "elene", Want = Recipe.Pink, Pay = 42, Ask = "ატმის ყვავილს ვხატავ. ვარდისფერი მელანი მინდა!", Why = "ყვავილების ფერსაც ასეთივე ნივთიერება ქმნის.", Thanks = "ზუსტად ატმის ფერია!" },
            new Order { Who = "nika", Want = Recipe.Blue, Pay = 42, Ask = "ზღვის რუკას ვხატავ. ლურჯი მელანი გაქვს?", Why = "ცოტა სოდა და იისფერი ლურჯდება.", Thanks = "ახლა ზღვა ნამდვილ ზღვას ჰგავს!" },
            new Order { Who = "elene", Want = Recipe.White, Pay = 45, Ask = "თოვლისთვის თეთრი საღებავი გამითავდა. გააკეთებ?", Why = "თეთრი ფხვნილი ცარცია, ოღონდ ძალიან წვრილი.", Thanks = "რა რბილი თეთრია! მთა უკვე თოვლიანია." },
            new Order { Who = "luka", Want = Recipe.Vitriol, Pay = 50, Ask = "ლურჯი კრისტალი უნდა ვაჩვენო გამოფენაზე. შეგიძლია?", Why = "ეს ფერი სპილენძისგან მოდის. ხელით არ შევეხები!", Thanks = "ძვირფას ქვას ჰგავს! მინის ქვეშ დავდებ." },
            new Order { Who = "lasha", Want = Recipe.Tower, Pay = 180, Ask = "ფერადი კოშკი მინდა: ორი წყალი ერთ ჭიქაში, რომ არ აირიოს!", Why = "მარილიანი წყალი მძიმეა და ქვემოთ რჩება.", Thanks = "არ ირევა! მართლა ერთმანეთზე დგანან!" },
            // Phase 9.4.
            new Order { Who = "giorgi", Want = Recipe.Metal, Pay = 48, Ask = "გაწყვეტილი სადენი უნდა შევაკეთო. ცოტა სპილენძი გაქვს?", Why = "სპილენძი დენს ძალიან კარგად ატარებს.", Thanks = "ახლა სადენი ისევ მთელია!" },
            new Order { Who = "nika", Want = Recipe.Cell, Pay = 100, Ask = "ბებიას საათი გაჩერდა. ბატარეას გააკეთებ?", Why = "ბატარეაში ორი სხვადასხვა ლითონია და მათ შორის მარილწყალი.", Thanks = "ტიკ-ტაკ! ისევ დადის!" },
            new Order { Who = "mariam", Want = Recipe.Key, Pay = 230, Ask = "სათბურის გასაღები დაჟანგდა. სპილენძით დამიფარავ?", Why = "სპილენძის ფენა რკინას წყალს და ჰაერს აშორებს.", Thanks = "როგორ ბრწყინავს! ახლა აღარ დამეკარგება." },
            new Order { Who = "lasha", Want = Recipe.Hydrogen, Pay = 50, Ask = "საპნის ბუშტი ჭერამდე უნდა ავუშვა. ყველაზე მსუბუქი აირი მომცემ?", Why = "წყალბადი ჰაერზე ბევრად მსუბუქია. ცეცხლთან არ მივიტან!", Thanks = "აფრინდა! პირდაპირ ჭერს მიეკრა!" },
            // Phase 9.5.
            new Order { Who = "ketevan", Want = Recipe.Oxygen, Pay = 58, Ask = "აკვარიუმში თევზები ძლივს სუნთქავენ. ერთი ქილა ჟანგბადი გაქვს?", Why = "თევზები წყალში გახსნილ ჟანგბადს სუნთქავენ.", Thanks = "უკვე დაცურავენ! მადლობა." },
            new Order { Who = "nika", Want = Recipe.HotIce, Pay = 52, Ask = "ბებიას ხელები სცივა. ხელის გამათბობელს გავუკეთებ. ცხელი ყინული გაქვს?", Why = "გახსნილი რომ კრისტალდება, სითბოს გასცემს.", Thanks = "დააჭირა და გათბა! ბებიამ ჯადოქარი დამიძახა." },
            // Phase 9.8.
            new Order { Who = "mariam", Want = Recipe.Soap, Pay = 64, Ask = "მთელი დღე მიწაში ვმუშაობდი. ხელები ვერაფრით დავიბანე. საპონი გაქვს?", Why = "საპონი ცხიმსაც ეკვრის და წყალსაც, ამიტომ ჭუჭყი წყალს მიჰყვება.", Thanks = "ხელები ისევ ჩემი ფერისაა!" },
            new Order { Who = "lasha", Want = Recipe.Bubbles, Pay = 56, Ask = "ყველაზე დიდი ბუშტი უნდა გავბერო! საპნიანი წყალი გაქვს?", Why = "საპონი წყალს თხელ აპკად აქცევს და აპკი აღარ სკდება.", Thanks = "ჩემხელა ბუშტი გამოვიდა!" },
            new Order { Who = "nika", Want = Recipe.Bomb, Pay = 58, Ask = "ბებიას აბაზანაში რაღაც შუშხუნა უნდა ჩავუგდო. გამიკეთებ?", Why = "წყალში მჟავა სოდას ხვდება და აირის ბუშტები ჩნდება.", Thanks = "აბაზანა მღეროდა! ბებიაც აჰყვა." },
            new Order { Who = "ana", Want = Recipe.Stick, Pay = 60, Ask = "ეზოში კლასობანა უნდა დავხატო. ფერადი ცარცი გაქვს?", Why = "თაბაშირი წყალს იერთებს და მაგრდება.", Thanks = "ხვალ მოდი, ერთად ვითამაშოთ!" },
            // More people who may want water: only one of them comes, and it should not be the same one in every game.
            new Order { Who = "lasha", Want = Recipe.PureWater, Pay = 20, Ask = "საპნის ბუშტებისთვის სუფთა წყალი მინდა. ონკანის წყალში ცუდად გამოდის!", Why = "ონკანის წყალში კალციუმია და საპონს ფიფქებად აქცევს.", Thanks = "აი, ეს ბუშტია! ნახე, როგორ დაცურავს!" },
            new Order { Who = "elene", Want = Recipe.PureWater, Pay = 20, Ask = "აკვარელით ვხატავ. საღებავისთვის სუფთა წყალი მომცემ?", Why = "ზოგ საღებავს ონკანის წყლის მარილები ფერს უცვლის.", Thanks = "რა სუფთა ფერია! ცა ნამდვილს ჰგავს." },
            new Order { Who = "ketevan", Want = Recipe.PureWater, Pay = 20, Ask = "აკვარიუმში წყალმა იკლო. დასამატებლად სუფთა წყალი მინდა.", Why = "წყალი აორთქლდა, მარილები კი დარჩა. ამიტომ მხოლოდ წყალს ვამატებ.", Thanks = "თევზები ისევ მხიარულად დაცურავენ!" },
            new Order { Who = "giorgi", Want = Recipe.PureWater, Pay = 20, Ask = "მანქანის აკუმულატორს წყალი აკლია. სუფთა წყალი გაქვს?", Why = "ონკანის წყლის მარილები აკუმულატორს აფუჭებს.", Thanks = "დაიქოქა! ახლა გზას გავუდგები." },
            new Order { Who = "luka", Want = Recipe.PureWater, Pay = 20, Ask = "გამოფენისთვის გამჭვირვალე ყინული უნდა გავყინო. სუფთა წყალი მომცემ?", Why = "წყალში გახსნილი მარილები და ჰაერი ყინულს ამღვრევს.", Thanks = "ყინულში ყველაფერი ჩანს, როგორც ფანჯარაში!" },
        };
        /// <summary>What came of each order, in the customer's own words; in the order of <see cref="Orders"/>.</summary>
        private static readonly string[] Afters =
        {
            "იცი, ჩემმა მწერიჭამიამ ახალი ფოთოლი გაშალა! შენი წყლით.", "შენს აირზე ბუშტი დიდხანს ცურავდა. ყველას ვაჩვენე!", "შენმა მარილმა ჩემს ნახატზე ფიფქები გააჩინა. კედელზე მიკიდია!", "ბებიას უთო ისევ ორთქლს უშვებს. შენ დაგლოცა!",
            "აკვარიუმის მცენარეებმა ახალი ყლორტები გამოიღეს. შენი აირი მოეწონათ!", "კიბეზე აღარავის უცურდება. შენმა მარილმა ყინული გაადნო!", "სუფთა მინაზე ინფუზორია ვნახე! შენი წყლის წყალობით.", "შენი კრისტალები გამოფენაზეა. ყველა კუთხეებს ითვლის!",
            "ქიშმიშის ცეკვა კლასსაც ვაჩვენე. გამეორება მოითხოვეს!", "შენი საღებავით ლიმონიც გამოვიჭირე და სოდაც!", "ატმის ყვავილი დავხატე. მარიამს ნამდვილი ეგონა!", "ზღვის რუკა დავასრულე. ყველაზე ღრმა ადგილი შენი ფერისაა!",
            "ჩემს მთაზე შენი თოვლი დევს. ზაფხულშიც არ დნება!", "შენს ლურჯ კრისტალთან რიგი დგას!", "შენი კოშკი მთელ კლასს ვაჩვენე. ვერავინ მიხვდა, როგორ დგას!", "შენი სპილენძით შეკეთებული ნათურა ისევ ანათებს!",
            "ბებიას საათი შენი ბატარეით დადის. აღარ ვაგვიანებთ!", "გასაღები ისევ ბრწყინავს. წვიმაშიც არ დაჟანგდა!", "ბუშტი ჭერთან გავუშვი და ყველამ ზემოთ აიხედა!", "თევზები ისევ დაცურავენ. ერთს შენი სახელი დავარქვი!",
            "ბებია გამათბობელს ჯიბით ატარებს. ხელები აღარ სცივა!", "შენმა საპონმა ბაღის ტალახიც კი მოაშორა!", "ისეთი ბუშტი გავბერე, შიგ კატა ჩაეტეოდა!", "ბებია ახლა ყოველ კვირას შუშხუნა აბაზანას ითხოვს!",
            "კლასობანა ეზოში ისევ ხატია. ყველა თამაშობს!", "შენი წყლით ბუშტები უფრო დიდხანს ძლებს!", "შენი წყლით დახატული ცა გამოფენაზე წავიღე!", "აკვარიუმი სავსეა და მინაზე ლაქებიც აღარ არის!",
            "მანქანა ყოველ დილით მაშინვე იქოქება!", "შენი წყლის ყინული ისეთი გამჭვირვალეა, შიგ ყვავილი ჩავყინე!",
        };
        public static string After(Order order) => Afters[Array.IndexOf(Orders, order)];
        public static bool Told => Afters.Length == Orders.Length;
        public bool Helped(Order order) => Array.IndexOf(Orders, order) is var i && i >= 0 && i < helped.Length && helped[i] > 0;
        /// <summary>The last thing someone was helped with, or null.</summary>
        public Order LastFor(string who) { foreach (int i in lately) if (Orders[i - 1].Who == who) return Orders[i - 1]; for (int i = 0; i < helped.Length; i++) if (helped[i] > 0 && Orders[i].Who == who) return Orders[i]; return null; }
        public Order Waiting => guest > 0 ? Orders[guest - 1] : null;
        public int Served { get { int all = 0; foreach (int n in sold) all += n; return all; } }
        /// <summary>What already lies in the sale box can still be given to somebody who asks for it, and pays more.</summary>
        public bool CanServe => Waiting is Order o && stock[(int)o.Want] + box[(int)o.Want] > 0;
        /// <summary>What the waiting visitor pays; a big crystal is worth more to everyone.</summary>
        public int Pay => Waiting is Order o ? o.Pay + Skill(o.Want) + (o.Want == Recipe.Crystals && big > 0 ? BigBonus : 0) : 0;

        /// <summary>Time between visitors. True when someone has just come: only for something the owned glassware can make.</summary>
        public bool Visit(float dt)
        {
            if (guest > 0 || (wait -= dt) > 0) return false;
            guest = Next(); heard = false; if (guest == 0) wait = 1; return guest > 0;
        }
        /// <summary>One visitor asks for water, the very first. Then somebody else with another wish: first what was never sold yet, then whatever and whoever was here the longest ago. Among equals chance decides, so no two games start alike.</summary>
        private int Next()
        {
            bool water = sold[(int)Recipe.PureWater] == 0; int best = int.MaxValue; var wants = new List<Recipe>(); var fits = new List<int>();
            for (int i = 0; i < Orders.Length; i++)
            {
                var o = Orders[i]; if (!CanMake(o.Want) || o.Want == Recipe.PureWater && !water) continue; int weight = sold[(int)o.Want] == 0 ? -50 : 0;
                for (int k = 0; k < lately.Count; k++) { var was = Orders[lately[k] - 1]; if (lately[k] == i + 1) weight += 20 - k; if (was.Who == o.Who && k < 4) weight += 12 - 3 * k; if (was.Want == o.Want && k < 3) weight += 6 - 2 * k; }
                if (weight < best) { best = weight; wants.Clear(); fits.Clear(); } if (weight > best) continue; fits.Add(i + 1); if (!wants.Contains(o.Want)) wants.Add(o.Want);
            }
            if (fits.Count == 0) return 0; var want = wants[Roll(wants.Count)]; fits.RemoveAll(i => Orders[i - 1].Want != want); return fits[Roll(fits.Count)];
        }
        private int Roll(int sides) { if (luck == 0) luck = Guid.NewGuid().GetHashCode() | 1; luck = unchecked(luck * 1103515245 + 12345); return (luck >> 16 & 0x7fff) % sides; }
        public bool Give(ref int coins)
        {
            if (!CanServe) return false; var o = Waiting; coins += Pay; if (stock[(int)o.Want] == 0) FromBox(o.Want); stock[(int)o.Want]--; sold[(int)o.Want]++; if (o.Want == Recipe.Crystals && big > 0) big--;
            if (helped.Length < Orders.Length) Array.Resize(ref helped, Orders.Length); helped[guest - 1]++; lately.Insert(0, guest); if (lately.Count > 8) lately.RemoveAt(8); guest = 0; heard = false; wait = Gap; return true;
        }

        /// <summary>The cheapest missing piece that brings an open recipe nearer, or none.</summary>
        public Piece Wished()
        {
            var best = Piece.None; foreach (var recipe in new[] { Recipe.Gas, Recipe.Crystals, Recipe.Fizz, Recipe.Purple, Recipe.Pink, Recipe.Blue, Recipe.White, Recipe.Vitriol, Recipe.Tower, Recipe.Metal, Recipe.Cell, Recipe.Key, Recipe.Hydrogen, Recipe.Oxygen, Recipe.HotIce, Recipe.Soap, Recipe.Bubbles, Recipe.Bomb, Recipe.Stick }) if (Knows(recipe)) foreach (var piece in Lacks(recipe)) if (best == Piece.None || Price(piece) < Price(best)) best = piece; return best;
        }
        /// <summary>The same for materials; Brine: nothing is missing.</summary>
        public Stuff WishedStuff()
        {
            var best = Stuff.Brine; for (var recipe = Recipe.Crystals; recipe <= GlassTable.Last; recipe++) if (Knows(recipe)) foreach (var stuff in Short(recipe)) if (best == Stuff.Brine || Price(stuff) < Price(best)) best = stuff; return best;
        }
        /// <summary>The price of the cheapest thing that opens the way to a recipe, or 0.</summary>
        public int WishPrice { get { int a = Price(Wished()), b = Price(WishedStuff()); return a == 0 ? b : b == 0 ? a : Mathf.Min(a, b); } }
        /// <summary>The night: the sale box is paid, flames go out, what is left in a dish dries slowly, and the board is full by morning.</summary>
        public int Sleep(bool evening = true)
        {
            int paid = evening ? BoxPay : 0; if (evening) for (int i = 0; i < box.Length; i++) { sold[i] += box[i]; box[i] = 0; } for (int i = 0; i < Board; i++) { jobWait = 0; Post(0); }
            foreach (var s in stands) { foreach (var p in s.table.places) { p.flame = p.heat = p.foam = p.rage = 0; } for (int i = 0; i < 900; i++) s.table.Step(0.2f); s.table.News.Clear(); }
            for (int i = 1; i < dawn.Length; i++) dawn[i] = Made((Recipe)i); return paid;
        }
        /// <summary>How many of it were made since the morning: what one can dream of.</summary>
        public int Today(Recipe recipe) => Mathf.Max(0, Made(recipe) - dawn[(int)recipe]);
        public bool AnyToday { get { for (var one = Recipe.Crystals; one <= GlassTable.Last; one++) if (Today(one) > 0) return true; return false; } }
        /// <summary>On a day of rest an old thing comes back in a dream.</summary>
        public Recipe Memory(int day) { var all = new List<Recipe>(); for (var one = Recipe.Crystals; one <= GlassTable.Last; one++) if (Made(one) > 0) all.Add(one); return all.Count == 0 ? Recipe.None : all[day % all.Count]; }
        public int Dreams { get { int n = 0; foreach (bool one in dreamt) if (one) n++; return n; } }
        /// <summary>What lies under the pillow unless the player chooses: something not dreamt of yet, else the rarest thing of the day.</summary>
        public Recipe Pillow
        {
            get { var best = Recipe.None; for (var one = Recipe.Crystals; one <= GlassTable.Last; one++) if (Today(one) > 0 && (best == Recipe.None || dreamt[(int)best] && !dreamt[(int)one] || dreamt[(int)best] == dreamt[(int)one] && Worth(one) > Worth(best))) best = one; return best; }
        }
        /// <summary>The first dream of a thing makes it better understood. True when it was the first.</summary>
        public bool Dreamed(Recipe recipe) { if (recipe == Recipe.None || dreamt[(int)recipe]) return false; points[(int)recipe]++; return dreamt[(int)recipe] = true; }
        /// <summary>Dishes with something ready in them, and ones where water still dries: the reason to set one up in the evening.</summary>
        public int Ready { get { int n = 0; foreach (var s in stands) for (int p = 0; p < s.table.places.Length; p++) if (s.table.Ready(p) != Recipe.None) n++; return n; } }
        public bool Drying { get { foreach (var s in stands) foreach (var p in s.table.places) if (p.vessel == Piece.Dish && p.mix.water > 1 && p.mix.salt + p.mix.copper + p.mix.ice > 1) return true; return false; } }

        // ------------------------------------------------------------ where tables stand

        private static Rect Foot(Vector2 at, float span) => new Rect(at.x - span / 2, at.y, span, Deep);
        /// <summary>How long a table is; -1 is one that is still to come.</summary>
        public float Span(int i) => i >= 0 && stands[i].table.wide ? Long : Wide;
        public static Vector2 Front(Vector2 at) => at + new Vector2(0, -0.6f);
        public static Vector2 Snap(Vector2 at) => new Vector2(Mathf.Round(at.x / Grid) * Grid, Mathf.Round(at.y / Grid) * Grid);

        /// <summary>A free place for a table: inside the room, on nothing, and everybody can still walk to everything.</summary>
        public bool Free(int index, Vector2 at) => Free(index, at, Span(index));
        private bool Free(int index, Vector2 at, float span)
        {
            bool beyond = look.wing && at.x - span / 2 > WingFrom && at.x + span / 2 < WingTo; if (!beyond && Mathf.Abs(at.x) + span / 2 > HalfWidth - 0.2f || at.y < Lowest - 0.01f || at.y > Highest + 0.01f) return false;
            var feet = new List<Rect> { Foot(at, span) }; var fronts = new List<Vector2> { Front(at) }; foreach (var solid in Fixed) if (solid.Overlaps(feet[0])) return false; if (look.wing) { foreach (var solid in Beyond) if (solid.Overlaps(feet[0])) return false; feet.AddRange(Beyond); fronts.Add(new Vector2(8.3f, 0)); fronts.Add(new Vector2(11.5f, 3.2f)); }
            for (int i = 0; i < stands.Count; i++) { if (i == index) continue; var p = new Vector2(stands[i].x, stands[i].y); if (Foot(p, Span(i)).Overlaps(feet[0])) return false; feet.Add(Foot(p, Span(i))); fronts.Add(Front(p)); }
            if (look.sky) { if (Scope.Overlaps(feet[0])) return false; feet.Add(Scope); fronts.Add(ScopeUse); }
            fronts.Add(StoreUse); fronts.Add(GuestAt); fronts.Add(GoodsUse); return Reach(feet, fronts, look.wing);
        }
        /// <summary>The first free place for a table, from the back of the room.</summary>
        private Vector2? Room(int index) => Room(index, Span(index));
        private Vector2? Room(int index, float span)
        {
            if (index < 0 && look.wing && stands.Count > 1) for (float y = First.y; y >= Lowest; y -= Grid) foreach (float x in new[] { 11.5f, 11, 12, 10.5f, 12.5f }) if (Free(index, new Vector2(x, y), span)) return new Vector2(x, y);
            if (Free(index, First, span)) return First;
            for (float y = Highest; y >= Lowest; y -= Grid) for (float x = 0; x <= HalfWidth; x += Grid) foreach (float side in new[] { x, -x }) if (Free(index, new Vector2(side, y), span)) return new Vector2(side, y);
            return null;
        }
        /// <summary>Walks the floor from the door in quarter steps, as wide as the player is.</summary>
        private static bool Reach(List<Rect> feet, List<Vector2> wanted, bool wing)
        {
            const float cell = 0.25f; const int high = 27; int wide = wing ? 87 : 53; var origin = new Vector2(-6.5f, -2.9f); var seen = new bool[wide, high]; var open = new Queue<(int, int)>();
            (int, int) Cell(Vector2 p) => (Mathf.Clamp(Mathf.RoundToInt((p.x - origin.x) / cell), 0, wide - 1), Mathf.Clamp(Mathf.RoundToInt((p.y - origin.y) / cell), 0, high - 1));
            bool Blocked(int x, int y) { var p = origin + new Vector2(x, y) * cell; if (p.x > 6.6f && p.x < 7.9f && (p.y > 1.5f || p.y < -1.3f)) return true; bool In(Rect r) => p.x > r.xMin - 0.4f && p.x < r.xMax + 0.4f && p.y > r.yMin - 0.35f && p.y < r.yMax + 0.1f; return feet.Exists(In) || Array.Exists(Fixed, In); }
            void Go(int x, int y) { if (x < 0 || y < 0 || x >= wide || y >= high || seen[x, y] || Blocked(x, y)) return; seen[x, y] = true; open.Enqueue((x, y)); }
            var (sx, sy) = Cell(Entry); Go(sx, sy); while (open.Count > 0) { var (x, y) = open.Dequeue(); Go(x + 1, y); Go(x - 1, y); Go(x, y + 1); Go(x, y - 1); }
            return wanted.TrueForAll(p => { var (x, y) = Cell(p); return seen[x, y]; });
        }
    }
}
