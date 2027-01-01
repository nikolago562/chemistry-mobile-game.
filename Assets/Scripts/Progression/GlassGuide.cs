using Piece = ChemistryGame.GlassTable.Piece;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Stuff = ChemistryGame.GlassTable.Stuff;

namespace ChemistryGame
{
    /// <summary>The next move of the chosen recipe, read from the table itself, so a mistake or a relaunch never breaks it.</summary>
    public static partial class GlassGuide
    {
        public enum Act { Wait, Put, Pour, Decant, Join, Flame, Take, Empty, Clear, Buy, Hang, Swap }
        public struct Tip
        {
            public readonly string Words; public readonly Act Act; public readonly Piece Piece; public readonly Stuff Stuff;
            /// <summary>Where it goes, and where it comes from when it is already on the table.</summary>
            public readonly int To, From;
            /// <summary>The flame it asks for, and the recipe it belongs to: the chosen one, or one that is needed for it first.</summary>
            public float Fire; public Recipe Of;
            public Tip(string words, Act act = Act.Wait, int to = -1, int from = -1, Piece piece = Piece.None, Stuff stuff = default) { Words = words; Act = act; To = to; From = from; Piece = piece; Stuff = stuff; Fire = 0.55f; Of = Recipe.None; }
        }

        public static string Name(Recipe recipe) => recipe switch { Recipe.Crystals => "მარილის კრისტალები", Recipe.PureWater => "სუფთა წყალი", Recipe.Gas => "ნახშირორჟანგი", Recipe.Fizz => "გაზიანი წყალი", Recipe.Purple => "იისფერი საღებავი", Recipe.Pink => "ვარდისფერი მელანი", Recipe.Blue => "ლურჯი მელანი", Recipe.White => "თეთრი საღებავი", Recipe.Vitriol => "ლურჯი კრისტალები", Recipe.Tower => "ფერადი კოშკი", Recipe.Metal => "სპილენძი", Recipe.Cell => "ჭიქის ბატარეა", Recipe.Key => "სპილენძის გასაღები", Recipe.Hydrogen => "წყალბადი", Recipe.Oxygen => "ჟანგბადი", Recipe.HotIce => "ცხელი ყინული", Recipe.Soap => "საპონი", Recipe.Bubbles => "საპნის ბუშტები", Recipe.Bomb => "შუშხუნა ბურთი", Recipe.Stick => "ფერადი ცარცი", _ => "თავისუფალი ცდა" };
        public static string Formula(Recipe recipe) => recipe switch { Recipe.Crystals => "NaCl", Recipe.PureWater => "H<sub>2</sub>O", Recipe.Gas => "CO<sub>2</sub>", Recipe.Fizz => "H<sub>2</sub>O + CO<sub>2</sub>", Recipe.Purple => "ანთოციანი", Recipe.Pink => "ანთოციანი + მჟავა", Recipe.Blue => "ანთოციანი + NaHCO<sub>3</sub>", Recipe.White => "CaCO<sub>3</sub>", Recipe.Vitriol => "CuSO<sub>4</sub>·5H<sub>2</sub>O", Recipe.Tower => "H<sub>2</sub>O / H<sub>2</sub>O + NaCl", Recipe.Metal => "Cu", Recipe.Cell => "Zn + Cu + NaCl", Recipe.Key => "Cu + Fe", Recipe.Hydrogen => "H<sub>2</sub>", Recipe.Oxygen => "O<sub>2</sub>", Recipe.HotIce => "CH<sub>3</sub>COONa", Recipe.Soap => "C<sub>17</sub>H<sub>33</sub>COONa", Recipe.Bubbles => "H<sub>2</sub>O + C<sub>17</sub>H<sub>33</sub>COONa", Recipe.Bomb => "C<sub>6</sub>H<sub>8</sub>O<sub>7</sub> + NaHCO<sub>3</sub>", Recipe.Stick => "CaSO<sub>4</sub>·2H<sub>2</sub>O", _ => "" };
        public static string Name(Piece piece) => piece switch { Piece.Flask => "კოლბა", Piece.Beaker => "ჭიქა", Piece.Dish => "ჯამი", Piece.Cooler => "გამაციებელი", Piece.Jar => "ქილა", Piece.Burner => "სანთურა", Piece.Filter => "ფილტრი", Piece.Clips => "დამჭერი", Piece.Battery => "ბატარეა", Piece.Lamp => "ნათურა", _ => "" };
        public static string Name(Stuff stuff) => stuff switch { Stuff.Brine => "მღვრიე წყალი", Stuff.Tap => "ონკანის წყალი", Stuff.Vinegar => "ძმარი", Stuff.Chalk => "ცარცი", Stuff.Cabbage => "წითელი კომბოსტო", Stuff.Soda => "საჭმელი სოდა", Stuff.Lime => "კირიანი წყალი", Stuff.Copper => "ლურჯი ფხვნილი", Stuff.Zinc => "თუთიის ფირფიტა", Stuff.Key => "ძველი გასაღები", Stuff.Peroxide => "ზეჟანგი", Stuff.Yeast => "საფუარი", Stuff.Oil => "ზეითუნის ზეთი", Stuff.Lye => "ტუტე", Stuff.Citric => "ლიმონმჟავა", Stuff.Plaster => "თაბაშირი", _ => Name(GlassTable.From(stuff)) };
        /// <summary>What the book says a recipe is about.</summary>
        public static string About(Recipe recipe) => recipe switch
        {
            Recipe.PureWater => "ორთქლი ისევ წყლად აქციე.", Recipe.Crystals => "გაფილტრე და ააორთქლე.", Recipe.Gas => "ორი ნივთიერება აირს გააჩენს.", Recipe.Fizz => "აირი სუფთა წყალში გაუშვი.", Recipe.Purple => "ფოთლებს ფერი გამოართვი.",
            Recipe.Pink => "იისფერს ძმარი დაუმატე.", Recipe.Blue => "იისფერს სოდა დაუმატე.", Recipe.White => "აირით წყალი გაათეთრე.", Recipe.Vitriol => "გახსენი და ნელა გააშრე.", Recipe.Tower => "მძიმე ქვემოთ, მსუბუქი ზემოთ.",
            Recipe.Metal => "ლურჯი წყლიდან ლითონი ამოიყვანე.", Recipe.Cell => "ორი ლითონი და მარილწყალი.", Recipe.Key => "დენით სპილენძი გადაიტანე.", Recipe.Hydrogen => "დენით წყალი გაყავი.", Recipe.Oxygen => "საფუარი ზეჟანგს დაშლის.", Recipe.HotIce => "ძმარი და სოდა, მერე ნელი ალი.",
            Recipe.Soap => "ზეთი საპნად აქციე.", Recipe.Bubbles => "სუფთა წყალი და საპონი.", Recipe.Bomb => "მშრალად შეურიე, წყლის გარეშე.", Recipe.Stick => "ფერადი წყალი გაამაგრე.", _ => "",
        };

        public static Tip Next(GlassTable t)
        {
            var tip = Solve(t, t.recipe);
            if (tip.Act != Act.Put || tip.From >= 0 || t.Left(tip.Piece) > 0) return tip;
            // Not on the shelf and not on this table: it is still in the catalogue, or on the other table.
            return new Tip(t.lab != null && t.lab.Used(tip.Piece) > t.Used(tip.Piece) ? Name(tip.Piece) + " მეორე მაგიდაზე დგას. იქ ქვემოთ, უჯრაში დააბრუნე, ან კიდევ ერთი იყიდე." : (t.lab != null && t.lab.Has(tip.Piece) ? "კიდევ ერთი " + Name(tip.Piece) : Name(tip.Piece)) + " გვჭირდება. შეეხე და იყიდე!", Act.Buy, -1, -1, tip.Piece) { Of = tip.Of };
        }
        /// <summary>The recipe that is being worked on, which may be one that the chosen recipe needs first.</summary>
        private static Recipe now;
        private static Tip Solve(GlassTable t, Recipe recipe)
        {
            now = recipe; if (Unneeded(t, out var away)) { away.Of = recipe; return away; }
            var tip = recipe switch
            {
                Recipe.Crystals => Crystals(t), Recipe.PureWater => Water(t), Recipe.Gas => Gas(t), Recipe.Fizz => Fizz(t), Recipe.Purple => Purple(t), Recipe.Pink => Ink(t, true), Recipe.Blue => Ink(t, false),
                Recipe.White => White(t), Recipe.Vitriol => Vitriol(t), Recipe.Tower => Tower(t), Recipe.Metal => Metal(t), Recipe.Cell => Cell(t), Recipe.Key => Key(t), Recipe.Hydrogen => Hydrogen(t), Recipe.Oxygen => Oxygen(t), Recipe.HotIce => HotIce(t), Recipe.Soap => Soap(t), Recipe.Bubbles => Bubbles(t), Recipe.Bomb => Bomb(t), Recipe.Stick => Stick(t), _ => default,
            };
            if (tip.Of == Recipe.None) tip.Of = recipe; return tip;
        }
        /// <summary>A material is missing: a sack is bought, and a made thing is made first.</summary>
        private static bool Missing(GlassTable t, Stuff stuff, float grams, out Tip tip)
        {
            tip = default; if (t.lab == null) return false; var from = GlassTable.From(stuff);
            if (from != Recipe.None) { if (t.lab.Grams(stuff) >= grams - 0.1f) return false; tip = Solve(t, from); return true; }
            if (t.lab.Has(stuff)) return false; tip = new Tip(Name(stuff) + " გვჭირდება. შეეხე და იყიდე!", Act.Buy, -1, -1, Piece.None, stuff); return true;
        }
        /// <summary>Something is in it that does not belong: s salt, n sand, a vinegar, c chalk, f cabbage, d colour, b soda, l lime, u copper, w white, r leftovers, x peroxide, y yeast, i hot ice, o oil, e lye, p soap, m scum, t citric acid, g plaster.</summary>
        private static bool Odd(GlassMix m, string fine)
        {
            bool Bad(char kind, bool there) => there && fine.IndexOf(kind) < 0;
            return Bad('s', m.salt > 1.2f) || Bad('n', m.sand > 0.3f) || Bad('a', m.acid > 0.3f) || Bad('c', m.chalk > 0.05f) || Bad('f', m.leaf > 0.3f) || Bad('d', m.dye > 0.3f) || Bad('b', m.soda > 0.2f) || Bad('l', m.lime > 0.1f) || Bad('u', m.copper + m.ore > 0.15f) || Bad('w', m.white > 0.1f) || Bad('r', m.left > 0.5f) || Bad('x', m.perox > 0.3f) || Bad('y', m.yeast > 0.3f) || Bad('i', m.ice > 0.5f)
                || Bad('o', m.oil > 0.05f) || Bad('e', m.lye > 0.02f) || Bad('p', m.soap + m.bar > 0.05f) || Bad('m', m.scum > 0.05f) || Bad('t', m.citric > 0.05f) || Bad('g', m.plaster + m.stone > 0.05f);
        }
        private static Tip Pour(Stuff stuff, int at, string words) => new Tip(words, Act.Pour, at, -1, Piece.None, stuff);
        /// <summary>A beaker that a hot flask still drips into would fill again at once: first the flame, then a moment.</summary>
        private static bool Fed(GlassTable t, int at, out Tip tip)
        {
            tip = default; int cooler = t.places[at].vessel == Piece.Beaker ? t.Next(at, Piece.Cooler) : -1, flask = cooler < 0 ? -1 : t.Next(cooler, Piece.Flask); if (flask < 0 || GlassTable.Steam(t.places[flask]) < 0.05f) return false;
            tip = t.places[flask].flame > 0 ? Fire(flask, 0, "ჯერ ალი ჩააქრე, თორემ ჭიქა ისევ აივსება.") : new Tip("ცოტა მოიცადე: კოლბა ცივდება."); return true;
        }
        private static Tip Dump(GlassTable t, int at) => Fed(t, at, out var first) ? first : t.places[at].mix.Dyed && t.places[at].mix.salt > 1.2f ? new Tip("ფერში მარილია: ონკანის წყლიდან დარჩა. ნიჟარაში დაცალე და სუფთა წყლით სცადე.", Act.Empty, at) : new Tip(Name(t.places[at].vessel) + ": აქ სხვა რამეა. ნიჟარაში დაცალე.", Act.Empty, at);
        private static Tip Fire(int at, float flame, string words) => new Tip(words, Act.Flame, at) { Fire = flame };
        private static Tip Off(int at) => Fire(at, 0, "საკმარისია. ალი ჩააქრე.");
        /// <summary>The first place that answers, or -1.</summary>
        private static int Seek(GlassTable t, System.Func<GlassTable.Place, bool> good) { for (int i = 0; i < t.places.Length; i++) if (good(t.places[i])) return i; return -1; }

        /// <summary>The wanted place, or the nearest that still takes the piece.</summary>
        private static int Spot(GlassTable t, Piece piece, int want)
        {
            for (int d = 0; d < t.places.Length; d++) foreach (int at in new[] { want + d, want - d }) if (t.Fits(piece, at) && (t.places[at].Bare || at == want)) return at;
            return -1;
        }
        /// <summary>A place in the way is emptied, and then its piece goes back to the shelf.</summary>
        private static Tip Free(GlassTable t, int at)
        {
            var p = t.places[at]; if (Fed(t, at, out var first)) return first; if (p.vessel != Piece.None && !p.mix.Empty) return new Tip("ეს ადგილი გვჭირდება. " + Name(p.vessel) + " ნიჟარაში დაცალე.", Act.Empty, at);
            var piece = p.vessel != Piece.None ? p.vessel : p.burner ? Piece.Burner : p.filter ? Piece.Filter : Piece.Clips; return new Tip("ეს ადგილი გვჭირდება. " + Name(piece) + " ქვემოთ, უჯრაში ჩადე.", Act.Clear, at, at, piece);
        }
        /// <summary>The place the recipe needs least when the table is full.</summary>
        private static int Spare(GlassTable t)
        {
            bool Needed(Piece piece) => piece is not (Piece.None or Piece.Burner or Piece.Filter) && System.Array.IndexOf(GlassLab.Needs(now), piece) >= 0;
            for (int i = 0; i < t.places.Length; i++) if (!Needed(t.places[i].vessel)) return i;
            for (int i = 0; i < t.places.Length; i++) for (int k = 0; k < i; k++) if (t.places[i].vessel == t.places[k].vessel) return t.places[i].mix.salt > t.places[k].mix.salt ? k : i; return 0;
        }
        private static Tip Put(GlassTable t, Piece piece, int want, string words)
        {
            int at = Spot(t, piece, want); if (at < 0) return Free(t, Spare(t));
            if (t.Left(piece) > 0) return new Tip(words, Act.Put, at, -1, piece);
            int from = t.Find(piece); return new Tip(words, Act.Put, at, from, piece);
        }

        private static Tip Crystals(GlassTable t)
        {
            int dish = t.Find(Piece.Dish); var d = dish < 0 ? null : t.places[dish];
            if (dish >= 0 && t.Ready(dish) == Recipe.Crystals) return new Tip(d.flame > 0 ? "მზადაა! კრისტალები აიღე." : "კრისტალები მზადაა. აიღე!", Act.Take, dish);
            if (dish >= 0 && t.Dried(dish)) return new Tip("კრისტალებს ქვიშა შერევია. ჯამი ნიჟარაში დაცალე და წყალი ჯერ გაფილტრე.", Act.Empty, dish);
            if (d != null && Odd(d.mix, "sn")) return new Tip("ჯამში სხვა რამეა. ნიჟარაში დაცალე.", Act.Empty, dish);
            int full = -1; if (d != null && d.flame <= 0 && d.mix.Liquid > 0.5f && d.mix.Liquid < 48 && d.mix.Solid < 0.1f) for (int i = 0; i < t.places.Length; i++) if (t.places[i].vessel == Piece.Beaker && t.places[i].mix.water > 1 && t.places[i].mix.salt > 0.1f * t.places[i].mix.water && !Odd(t.places[i].mix, "s") && t.places[i].top.Empty) full = i;
            if (full >= 0) return new Tip("ჭიქა ჯამთან მიიტანე და გააჩერე, სანამ ჩაისხმება.", Act.Decant, dish, full);
            if (d != null && d.mix.Liquid > 15 || d != null && d.mix.Solid > 1)
                return Drying(t, dish);
            int cup = -1; for (int i = 0; i < t.places.Length; i++) if (t.places[i].vessel == Piece.Beaker && (cup < 0 || t.places[i].filter || t.places[i].mix.salt > t.places[cup].mix.salt && !t.places[cup].filter)) cup = i;
            var c = cup < 0 ? null : t.places[cup];
            if (c != null && c.mix.water >= 30 && c.mix.salt > 3 && !t.Sandy(cup) && c.funnel.Liquid < 0.05f)
                return dish < 0 ? Put(t, Piece.Dish, System.Math.Min(t.places.Length - 1, cup + 2), "მარილწყალი სუფთაა. ახლა ბრტყელი ჯამი დადგი.") : new Tip("ჭიქა ჯამთან მიიტანე და გააჩერე, სანამ ჩაისხმება.", Act.Decant, dish, cup);
            if (c == null) return Put(t, Piece.Beaker, 1, "ჯერ ჭიქა დადგი მაგიდაზე.");
            if (Odd(c.mix, "sn") || c.mix.water >= 30 && c.mix.salt <= 3) return new Tip("ჭიქაში სხვა რამეა. ნიჟარაში დაცალე.", Act.Empty, cup);
            if (t.Sandy(cup)) return new Tip("ჭიქაში ქვიშა ჩავიდა. ნიჟარაში დაცალე და უფრო ნელა დაასხი.", Act.Empty, cup);
            if (!c.filter) return Put(t, Piece.Filter, cup, "ჭიქის თავზე ფილტრი დადგი.");
            return c.funnel.Liquid > t.FunnelHolds - 8 ? new Tip("შეჩერდი! ფილტრი თითქმის სავსეა.") : c.mix.water + c.funnel.water >= 45 ? new Tip("ქვიშა ქაღალდზე რჩება, მარილი წყალთან ერთად ჩადის.") : new Tip("მღვრიე წყალი ფილტრში ცოტ-ცოტა ჩაასხი.", Act.Pour, cup, -1, Piece.None, Stuff.Brine);
        }

        private static Tip Drying(GlassTable t, int dish)
        {
            var d = t.places[dish];
            if (!d.burner) return t.Left(Piece.Burner) > 0 || t.Find(Piece.Burner) >= 0 ? new Tip("ჯამს ქვემოდან სანთურა შეუდგი.", Act.Put, dish, t.Left(Piece.Burner) > 0 ? -1 : t.Find(Piece.Burner), Piece.Burner) : t.places[dish].filter || t.places[dish].clips ? Free(t, dish) : new Tip("დაელოდე, წყალი თავისითაც შრება.");
            bool late = d.mix.Solid > 0.5f && d.mix.water < 18;
            if (late && d.flame > 0.5f) return Fire(dish, 0.3f, "კრისტალები ჩნდება! ახლა ალი დაუწიე, თორემ ახტება.");
            if (d.flame < 0.15f && (!late || d.mix.ice > 0.5f)) return late ? Fire(dish, 0.3f, "აანთე სულ პატარა ალი.") : Fire(dish, 0.55f, "აანთე: ალი შუამდე ასწიე.");
            return new Tip(late ? "ნელა თუ გაშრება, კრისტალი დიდი გაიზრდება." : "წყალი ორთქლად მიდის, გახსნილი კი ჯამში რჩება.");
        }

        private static Tip Water(GlassTable t)
        {
            for (int i = 0; i < t.places.Length; i++) if (t.Ready(i) == Recipe.PureWater) return new Tip("ჭიქაში სუფთა წყალია. აიღე!", Act.Take, i);
            int flask = t.Find(Piece.Flask); if (flask < 0) return Put(t, Piece.Flask, 1, "დადგი მრგვალი კოლბა.");
            var f = t.places[flask]; int side = flask + 2 < t.places.Length ? 1 : -1, near = flask + side, far = flask + 2 * side;
            if (!f.burner) return Put(t, Piece.Burner, flask, "კოლბას ქვემოდან სანთურა შეუდგი.");
            int cooler = t.Find(Piece.Cooler); if (cooler != near) return !t.Fits(Piece.Cooler, near) ? Free(t, near) : new Tip("კოლბის გვერდით გამაციებელი დადგი.", Act.Put, near, cooler, Piece.Cooler);
            var c = t.places[far]; if (c.vessel != Piece.Beaker) return !t.Fits(Piece.Beaker, far) ? Free(t, far) : new Tip("გამაციებლის მეორე მხარეს ჭიქა დადგი.", Act.Put, far, t.Left(Piece.Beaker) > 0 ? -1 : t.Find(Piece.Beaker), Piece.Beaker);
            if (c.filter) return new Tip("აქ ფილტრი არ გვჭირდება. ქვემოთ, უჯრაში ჩადე.", Act.Clear, far, far, Piece.Filter);
            foreach (int a in new[] { flask, near }) { int gap = System.Math.Min(a, a + side); if (!t.tubes[gap]) return new Tip("მეზობლები მოკლე მილით შეაერთე: დააჭირე +.", Act.Join, gap); }
            if (!c.mix.Empty && !t.Pure(far)) return new Tip("ჭიქაში სუფთა წყალი აღარ არის. ნიჟარაში დაცალე.", Act.Empty, far);
            if (Odd(f.mix, "sn")) return new Tip("კოლბაში სხვა რამეა. ნიჟარაში დაცალე.", Act.Empty, flask);
            if (f.mix.water + c.mix.water < 50) return new Tip(c.mix.water > 1 ? "ცოტაა! კოლბას მღვრიე წყალი დაამატე." : "კოლბაში მღვრიე წყალი ჩაასხი.", Act.Pour, flask, -1, Piece.None, Stuff.Brine);
            if (f.flame > t.Calm) return new Tip("ძალიან ძლიერია! ალი შუამდე დაუწიე.", Act.Flame, flask);
            if (f.flame < 0.45f) return new Tip("აანთე და ალი შუამდე ასწიე.", Act.Flame, flask);
            return new Tip(c.mix.water < 1 ? "წყალი ცხელდება. მილს უყურე." : c.mix.water < GlassTable.PureEnough * 0.6f ? "ორთქლი ცივდება და ისევ წყალი ხდება. ჭიქა წითელ ხაზამდე აავსე!" : "სულ ცოტაც და წითელ ხაზამდე მივა! მარილი კოლბაში დარჩა.");
        }

        private static Tip Gas(GlassTable t)
        {
            for (int i = 0; i < t.places.Length; i++) if (t.Ready(i) == Recipe.Gas) return new Tip(t.lab != null && t.lab.Made(Recipe.Gas) > 0 ? "ქილა სავსეა. აიღე!" : "ქილა სავსეა. ანთებულ სანთელზე სცადე!", Act.Take, i);
            return Bubbles(t, Piece.Jar, "კოლბის გვერდით ქილა დადგი.", "შუშხუნებს! აირი მილით ქილაში მიდის.", at => t.places[at].light > 1 || t.places[at].oxy > 1 ? Dump(t, at) : default);
        }

        /// <summary>Chalk and vinegar in a flask, and a tube to the neighbour that gets the gas; that one is made ready first.</summary>
        private static int Near(GlassTable t, int flask, Piece piece)
        {
            bool Is(int i) => i >= 0 && i < t.places.Length && t.places[i].vessel == piece;
            return flask + (flask == t.places.Length - 1 || flask > 0 && !Is(flask + 1) && (Is(flask - 1) || !t.Fits(piece, flask + 1)) ? -1 : 1);
        }
        private static Tip Bubbles(GlassTable t, Piece piece, string beside, string going, System.Func<int, Tip> ready, bool oxygen = false)
        {
            int flask = t.Find(Piece.Flask); if (flask < 0) return Put(t, Piece.Flask, 1, "დადგი მრგვალი კოლბა.");
            var f = t.places[flask]; bool Is(int i) => t.places[i].vessel == piece; int near = Near(t, flask, piece);
            if (!Is(near)) return !t.Fits(piece, near) ? Free(t, near) : new Tip(beside, Act.Put, near, t.Left(piece) > 0 ? -1 : t.Find(piece), piece);
            if (t.places[near].filter) return new Tip("აქ ფილტრი არ გვჭირდება. ქვემოთ, უჯრაში ჩადე.", Act.Clear, near, near, Piece.Filter);
            int gap = System.Math.Min(flask, near); if (!t.tubes[gap]) return new Tip("შეაერთე მოკლე მილით: დააჭირე +.", Act.Join, gap);
            var first = ready(near); if (first.Words != null) return first;
            if (Odd(f.mix, oxygen ? "xy" : "acr")) return new Tip("კოლბაში ძველი ხსნარია. ნიჟარაში დაცალე.", Act.Empty, flask); float wet = oxygen ? f.mix.perox : f.mix.acid;
            if (f.burner && f.flame > 0) return Off(flask);
            if (oxygen ? f.mix.yeast < 2 : f.mix.chalk < 1.5f) t.heap = true; else if (oxygen ? f.mix.yeast >= 5 : f.mix.chalk >= 13) t.heap = false;
            string far = Far(t.places[near], oxygen); // how full it is already: otherwise one pours the same again and does not know why
            if (t.heap && oxygen) return Pour(Stuff.Yeast, flask, far == null ? "კოლბაში ცოტა საფუარი ჩაყარე." : far + " კოლბას კიდევ საფუარი სჭირდება."); if (t.heap) return new Tip(far == null ? "კოლბაში ცარცი ჩაყარე." : far + " კოლბას კიდევ ცარცი სჭირდება.", Act.Pour, flask, -1, Piece.None, Stuff.Chalk);
            if (f.mix.Liquid > 80) return new Tip("კოლბა ივსება. ნიჟარაში დაცალე და ახლიდან დაიწყე.", Act.Empty, flask);
            if (f.foam > 0.62f || wet > 4.5f) t.rest = true; else if (f.foam < 0.3f && wet < 0.8f) t.rest = false;
            return f.foam > 0.62f ? new Tip("შეჩერდი, ქაფი ადის!") : t.rest ? new Tip(going) : oxygen ? Pour(Stuff.Peroxide, flask, far == null ? "ზეჟანგი ცოტა დაასხი." : far + " კიდევ ცოტა ზეჟანგი დაუმატე!") : new Tip(far == null ? "ძმარი ცოტა დაასხი." : far + " კიდევ ცოტა ძმარი დაუმატე!", Act.Pour, flask, -1, Piece.None, Stuff.Vinegar);
        }
        /// <summary>How full the jar or the glass of fizzy water is, in words that do not change with every bubble; null: nothing yet.</summary>
        private static string Far(GlassTable.Place p, bool oxygen)
        {
            bool jar = p.vessel == Piece.Jar; float full = jar ? (oxygen ? p.oxy : p.gas) / GlassTable.JarHolds : p.mix.water < 1 ? 0 : p.mix.fizz / (0.09f * p.mix.water);
            return full < 0.04f ? null : full < 0.4f ? jar ? "ქილაში აირი ჯერ ცოტაა." : "წყალში აირი ჯერ ცოტაა." : full < 0.75f ? jar ? "ქილა ნახევრამდე სავსეა." : "ნახევარი აირი უკვე გაიხსნა." : "სულ ცოტა აკლია!";
        }

        /// <summary>Phase 9.5: yeast takes peroxide apart, and the jar beside it gets the oxygen.</summary>
        private static Tip Oxygen(GlassTable t)
        {
            for (int i = 0; i < t.places.Length; i++) if (t.Ready(i) == Recipe.Oxygen) return new Tip(t.lab != null && t.lab.Made(Recipe.Oxygen) > 0 ? "ქილა სავსეა. აიღე!" : "ქილა სავსეა. მბჟუტავ სანთელზე სცადე!", Act.Take, i);
            if (Missing(t, Stuff.Yeast, 4, out var need) || Missing(t, Stuff.Peroxide, 4, out need)) return need;
            return Bubbles(t, Piece.Jar, "კოლბის გვერდით ქილა დადგი.", "ქაფი ადის! ჟანგბადი მილით ქილაში მიდის.", at => t.places[at].light > 1 || t.places[at].gas > 1 ? Dump(t, at) : default, true);
        }
        /// <summary>Vinegar and soda until neither is left over, then a slow flame under a dish.</summary>
        private static Tip HotIce(GlassTable t)
        {
            int dish = t.Find(Piece.Dish); var d = dish < 0 ? null : t.places[dish]; if (d != null && t.Ready(dish) == Recipe.HotIce) return new Tip("თეთრი ნემსები გაიზარდა! აიღე.", Act.Take, dish);
            if (d != null && (Odd(d.mix, "ia") || t.Dried(dish))) return Dump(t, dish);
            int cup = Seek(t, p => p.vessel == Piece.Beaker && p.mix.ice > 0.2f && !Odd(p.mix, "iab")); if (cup < 0) cup = Seek(t, p => p.vessel == Piece.Beaker && !p.filter); if (cup < 0) cup = t.Find(Piece.Beaker); var c = cup < 0 ? null : t.places[cup];
            bool half = d != null && d.mix.ice > 0.2f, done = c != null && c.top.Empty && !Odd(c.mix, "ia") && c.mix.Liquid is > 0.5f and < 50 && c.mix.soda < 0.05f && c.mix.ice > 0.2f;
            if (done && (half ? d.flame <= 0 && d.mix.Liquid + c.mix.Liquid < 58 : c.mix.ice >= 7))
            {
                if (dish < 0) return Put(t, Piece.Dish, System.Math.Min(t.places.Length - 1, cup + 1), "აღარ შუშხუნებს. ახლა ბრტყელი ჯამი დადგი."); if (!half && d.flame > 0) return Off(dish); if (!half && d.mix.Liquid > 5) return Dump(t, dish);
                return new Tip("ჭიქა ჯამთან მიიტანე და გააჩერე, სანამ ჩაისხმება.", Act.Decant, dish, cup);
            }
            if (half) return d.mix.ice < 3.2f ? Dump(t, dish) : Drying(t, dish);
            if (Missing(t, Stuff.Soda, 5, out var need)) return need; if (c == null) return Put(t, Piece.Beaker, 2, "დადგი ჭიქა.");
            if (c.filter) return new Tip("აქ ფილტრი არ გვჭირდება. ქვემოთ, უჯრაში ჩადე.", Act.Clear, cup, cup, Piece.Filter);
            if (Odd(c.mix, "iab") || !c.top.Empty || c.mix.Liquid > 45 || c.mix.water > c.mix.ice * 2 + 3) return Dump(t, cup);
            if (c.mix.ice / 2 + c.mix.soda < 4.6f && c.mix.acid < 1) return Pour(Stuff.Soda, cup, "ჭიქაში სოდა ჩაყარე.");
            if (c.foam > 0.62f || c.mix.acid > 4.5f) t.rest = true; else if (c.foam < 0.3f && c.mix.acid < 0.8f) t.rest = false;
            return c.foam > 0.62f ? new Tip("შეჩერდი, ქაფი ადის!") : t.rest || c.mix.soda < 0.05f ? new Tip("შუშხუნებს! დაელოდე, სანამ დაწყნარდება.") : Pour(Stuff.Vinegar, cup, "ძმარი ცოტა დაასხი.");
        }

        private static Tip Fizz(GlassTable t)
        {
            for (int i = 0; i < t.places.Length; i++) if (t.Ready(i) == Recipe.Fizz) return new Tip("წყალი აირით გაივსო. აიღე!", Act.Take, i);
            // What is poured already counts, or the guide would send for more in the middle of pouring.
            int flask = t.Find(Piece.Flask); var cup = flask < 0 ? null : t.places[Near(t, flask, Piece.Beaker)]; float have = cup != null && cup.vessel == Piece.Beaker && Fresh(cup.mix) ? cup.mix.water : 0;
            if (have < 35 && Missing(t, Stuff.Pure, 36 - have, out var need)) return need;
            return Bubbles(t, Piece.Beaker, "კოლბის გვერდით ჭიქა დადგი.", "ბუშტები წყალში იხსნება.", at =>
            {
                var c = t.places[at]; if (!c.mix.Empty && !Fresh(c.mix)) return Dump(t, at);
                return c.mix.water >= 35 ? default : Missing(t, Stuff.Pure, 36 - c.mix.water, out var more) ? more : Pour(Stuff.Pure, at, "ჭიქაში სუფთა წყალი ჩაასხი.");
            });
        }

        /// <summary>Water poured into a hot flask would boil away while the rest is fetched.</summary>
        private static bool Hot(GlassTable.Place p, int at, out Tip tip) { tip = p.flame > 0 ? Off(at) : new Tip("კოლბა ცხელია. ცოტა გაცივდეს."); return p.flame > 0 || p.heat > 0.3f; }
        private static Tip Loose(int cooler) => new Tip("აქ გამაციებელი არ გვჭირდება: წყალი გაგვეპარება. ქვემოთ, უჯრაში ჩადე.", Act.Clear, cooler, cooler, Piece.Cooler);
        private static bool Fresh(GlassMix m) => GlassTable.Plain(m) && m.salt <= 0.007f * m.water && m.sand <= 0.01f;

        /// <summary>Pours a flask or beaker through paper into another beaker. The filter's paper has to be new.</summary>
        private static Tip Through(GlassTable t, int from, int beside, string fine, string words)
        {
            int cup = Seek(t, p => p.vessel == Piece.Beaker && p.filter); if (cup == from || cup < 0) { cup = -1; for (int i = 0; i < t.places.Length; i++) if (i != from && t.places[i].vessel == Piece.Beaker) cup = i; }
            if (cup < 0) { int at = Spot(t, Piece.Beaker, beside); return at < 0 ? Free(t, Spare(t)) : new Tip("გვერდით კიდევ ერთი ჭიქა დადგი.", Act.Put, at, -1, Piece.Beaker); }
            var c = t.places[cup]; if (Odd(c.mix, fine) || c.mix.Liquid + t.places[from].mix.Liquid > 96) return Dump(t, cup);
            if (!c.filter) return t.places[cup].burner ? new Tip("აქ სანთურა არ გვჭირდება. ქვემოთ, უჯრაში ჩადე.", Act.Clear, cup, cup, Piece.Burner) : new Tip("ჭიქის თავზე ფილტრი დადგი.", Act.Put, cup, t.Left(Piece.Filter) > 0 ? -1 : t.Find(Piece.Filter), Piece.Filter);
            if (Odd(c.funnel, "dfwlacr") || c.caught > 0.4f && c.funnel.dye + c.funnel.white + c.mix.dye < 0.1f && now == Recipe.White) return new Tip("ფილტრს ახალი ქაღალდი უნდა. ქვემოთ, უჯრაში ჩადე.", Act.Clear, cup, cup, Piece.Filter);
            return c.funnel.Liquid > t.FunnelHolds - 8 ? new Tip("შეჩერდი! ფილტრი თითქმის სავსეა.") : new Tip(words, Act.Decant, cup, from);
        }

        private static Tip Purple(GlassTable t)
        {
            for (int i = 0; i < t.places.Length; i++) if (t.Ready(i) == Recipe.Purple) return new Tip("რა ფერია! იისფერი საღებავი აიღე.", Act.Take, i);
            int flask = Seek(t, p => p.vessel == Piece.Flask && p.mix.leaf > 0.05f); if (flask < 0) flask = t.Find(Piece.Flask); var f = flask < 0 ? null : t.places[flask];
            if (f != null && f.mix.Liquid > 0.5f && f.mix.leaf > 0.03f && f.mix.Dyed && f.mix.dye >= f.mix.leaf * 0.95f && !Odd(f.mix, "fd"))
            {
                if (f.mix.Liquid > 55) return Dump(t, flask); if (f.burner && f.flame > 0) return Off(flask);
                return Through(t, flask, flask + (flask < t.places.Length - 1 ? 1 : -1), "d", "კოლბა ფილტრთან მიიტანე. ფოთლები ქაღალდზე დარჩება.");
            }
            if (Seek(t, p => p.filter && p.funnel.dye > 0.003f && p.funnel.Liquid > 0.02f) >= 0) return new Tip("ფერი ჩადის, ფოთლები ქაღალდზე რჩება.");
            int cup = Seek(t, p => p.vessel == Piece.Beaker && p.mix.Dyed && p.mix.salt > 1.5f && p.mix.Liquid > 10 && p.funnel.Empty); if (cup >= 0) return Dump(t, cup);
            // Too little came through: a splash of clean water makes it enough, the colour is strong.
            cup = Seek(t, p => p.vessel == Piece.Beaker && p.mix.Dyed && p.mix.Liquid is > 6 and < 24 && !Odd(p.mix, "d") && p.funnel.Empty); if (cup >= 0 && t.lab != null && t.lab.Grams(Stuff.Pure) > 24 - t.places[cup].mix.Liquid) return Pour(Stuff.Pure, cup, "ცოტა გამოვიდა! სუფთა წყალი დაუმატე.");
            if (Missing(t, Stuff.Cabbage, 8, out var need)) return need;
            if (f != null && f.flame > 0 && f.mix.leaf < 0.05f && f.mix.Liquid > 0.5f && !Odd(f.mix, "fd") && t.Next(flask, Piece.Cooler) < 0) return Off(flask);
            float have = f != null && !Odd(f.mix, "fd") && f.mix.sand <= 0.05f ? f.mix.water : 0, least = f != null && f.mix.leaf >= 7.9f ? 24 : 35; if (have < least && (f == null || f.mix.dye < 0.5f) && Missing(t, Stuff.Pure, 36 - have, out need)) return need;
            if (f == null) return Put(t, Piece.Flask, 1, "დადგი მრგვალი კოლბა.");
            if (t.Next(flask, Piece.Cooler) is var cold && cold >= 0) return Loose(cold);
            if (Odd(f.mix, "fd") || f.mix.Liquid > 55 || f.mix.dye > f.mix.leaf + 0.3f || f.mix.dye > 0.5f && f.mix.water < 26 || f.mix.sand > 0.05f) return Dump(t, flask);
            if (f.mix.dye <= 0.5f && f.mix.water < least) return Hot(f, flask, out var cool) ? cool : Missing(t, Stuff.Pure, 36 - f.mix.water, out need) ? need : Pour(Stuff.Pure, flask, "კოლბაში სუფთა წყალი ჩაასხი.");
            if (f.mix.leaf < 8) return Pour(Stuff.Cabbage, flask, "დაჭრილი კომბოსტო ჩაყარე.");
            if (!f.burner) return Put(t, Piece.Burner, flask, "კოლბას ქვემოდან სანთურა შეუდგი.");
            if (f.flame < 0.4f || f.flame > t.Calm) return Fire(flask, 0.5f, "აანთე: ალი შუამდე ასწიე.");
            return new Tip("უყურე: ფერი ფოთლებიდან წყალში გადადის.");
        }

        /// <summary>The purple turns pink with something sour and blue with soda.</summary>
        private static Tip Ink(GlassTable t, bool pink)
        {
            for (int i = 0; i < t.places.Length; i++) if (t.Ready(i) == (pink ? Recipe.Pink : Recipe.Blue)) return new Tip(pink ? "გავარდისფრდა! აიღე." : "გალურჯდა! აიღე.", Act.Take, i);
            string fine = pink ? "da" : "db"; if (Missing(t, pink ? Stuff.Vinegar : Stuff.Soda, 3, out var need)) return need;
            bool Begun(GlassTable.Place p) => p.vessel == Piece.Beaker && p.top.Empty && p.mix.Liquid is > 0.5f and <= 90 && p.mix.Dyed && !Odd(p.mix, fine) && p.funnel.Empty;
            int cup = Seek(t, p => Begun(p)); float have = cup < 0 ? 0 : t.places[cup].mix.Liquid; if (have < 25 && Missing(t, Stuff.Purple, 26 - have, out need)) return need;
            if (cup < 0) cup = t.Find(Piece.Beaker); if (cup < 0) return Put(t, Piece.Beaker, 2, "დადგი ჭიქა.");
            var c = t.places[cup]; if (c.filter) return new Tip("აქ ფილტრი არ გვჭირდება. ქვემოთ, უჯრაში ჩადე.", Act.Clear, cup, cup, Piece.Filter);
            if (Odd(c.mix, fine) || !c.top.Empty || c.mix.Liquid > 0.5f && !c.mix.Dyed || c.mix.Liquid > 90) return Dump(t, cup);
            if (c.mix.Liquid < 25) return Missing(t, Stuff.Purple, 26 - c.mix.Liquid, out need) ? need : Pour(Stuff.Purple, cup, "ჭიქაში იისფერი საღებავი ჩაასხი.");
            return pink ? Pour(Stuff.Vinegar, cup, "ახლა ძმარი დაასხი და ფერს უყურე!") : Pour(Stuff.Soda, cup, "ახლა სოდა ჩაყარე და ფერს უყურე!");
        }

        private static Tip White(GlassTable t)
        {
            for (int i = 0; i < t.places.Length; i++) if (t.Ready(i) == Recipe.White) return new Tip("ქაღალდზე თეთრი ფხვნილი დარჩა. აიღე!", Act.Take, i);
            bool under = Seek(t, p => p.filter && p.funnel.white + p.paper > 0.1f) >= 0;
            int milk = Seek(t, p => p.vessel == Piece.Beaker && p.mix.Liquid > 0.5f && p.mix.lime < 0.3f && !Odd(p.mix, "wlr") && (p.mix.white > 3.3f || under && p.mix.white > 0.05f));
            if (milk >= 0) return Through(t, milk, milk + (milk < t.places.Length - 1 ? 1 : -1), "lr", "რძესავით თეთრი წყალი ფილტრში ჩაასხი.");
            if (Seek(t, p => p.filter && p.funnel.white + p.paper > 0.05f && p.funnel.Liquid > 0.02f) >= 0) return new Tip("წყალი გადის, თეთრი ფხვნილი ქაღალდზე რჩება.");
            if (Missing(t, Stuff.Lime, 40, out var need)) return need;
            return Bubbles(t, Piece.Beaker, "კოლბის გვერდით ჭიქა დადგი.", "ნახე, გამჭვირვალე წყალი თეთრდება!", at =>
            {
                var c = t.places[at]; if (!c.mix.Empty && (Odd(c.mix, "lwr") || c.mix.lime < 0.05f || c.mix.lime + c.mix.white < 0.09f * c.mix.water)) return Dump(t, at);
                return c.mix.Liquid < 38 && c.mix.white < 0.5f ? Pour(Stuff.Lime, at, "ჭიქაში კირიანი წყალი ჩაასხი. ხელით არ შეეხო!") : default;
            });
        }

        private static Tip Vitriol(GlassTable t)
        {
            int dish = t.Find(Piece.Dish); if (dish >= 0 && t.Ready(dish) == Recipe.Vitriol) return new Tip("ძვირფას ქვებს ჰგავს! კრისტალები აიღე.", Act.Take, dish); var d = dish < 0 ? null : t.places[dish];
            if (d != null && (Odd(d.mix, "u") || t.Dried(dish) || d.mix.ore > 0.9f || d.mix.Liquid > 0.5f && d.mix.copper < 0.08f * d.mix.water)) return Dump(t, dish);
            int flask = Seek(t, p => p.vessel == Piece.Flask && p.mix.copper > 0.05f); if (flask < 0) flask = t.Find(Piece.Flask); var f = flask < 0 ? null : t.places[flask];
            bool melted = f != null && f.mix.Liquid > 0.5f && f.mix.ore < 0.05f && f.mix.copper > 0.15f * f.mix.water && !Odd(f.mix, "u") && f.mix.Liquid <= 58, half = d != null && d.mix.copper > 0.05f;
            if (melted && (half ? d.flame <= 0 && d.mix.Liquid + f.mix.Liquid < 59 : f.mix.copper > 4.5f))
            {
                if (dish < 0) return Put(t, Piece.Dish, System.Math.Min(t.places.Length - 1, flask + 1), "ლურჯი ხსნარი მზადაა. ახლა ბრტყელი ჯამი დადგი."); if (f.burner && f.flame > 0) return Off(flask); if (!half && d.flame > 0) return Off(dish);
                return new Tip("კოლბა ჯამთან მიიტანე და გააჩერე, სანამ ჩაისხმება.", Act.Decant, dish, flask);
            }
            if (half) return d.mix.copper < 4 ? Dump(t, dish) : Drying(t, dish);
            if (Missing(t, Stuff.Copper, 12, out var need)) return need; float have = f != null && !Odd(f.mix, "u") && f.mix.sand <= 0.05f ? f.mix.water : 0;
            if (have < (f != null && f.mix.copper + f.mix.ore > 1 ? 20 : 35) && Missing(t, Stuff.Pure, 36 - have, out need)) return need; if (f == null) return Put(t, Piece.Flask, 1, "დადგი მრგვალი კოლბა.");
            if (t.Next(flask, Piece.Cooler) is var cold && cold >= 0) return Loose(cold);
            if (Odd(f.mix, "u") || f.mix.Liquid > 58 || f.mix.sand > 0.05f || f.mix.copper + f.mix.ore > 1 && f.mix.water < 20) return Dump(t, flask);
            if (f.mix.copper + f.mix.ore <= 1 && f.mix.water < 35) return Hot(f, flask, out var cool) ? cool : Missing(t, Stuff.Pure, 36 - f.mix.water, out need) ? need : Pour(Stuff.Pure, flask, "კოლბაში სუფთა წყალი ჩაასხი.");
            if (f.mix.copper + f.mix.ore < 13) return Pour(Stuff.Copper, flask, "ლურჯი ფხვნილი ჩაყარე. ხელით არ შეეხო!");
            if (!f.burner) return Put(t, Piece.Burner, flask, "თბილ წყალში უკეთ იხსნება. სანთურა შეუდგი.");
            if (f.flame < 0.4f || f.flame > t.Calm) return Fire(flask, 0.5f, "აანთე: ალი შუამდე ასწიე."); return new Tip("ფხვნილი იხსნება და წყალი ლურჯდება.");
        }

        /// <summary>Everything is brought together before the first drop is poured, so the half-built tower never has to give up its beaker.</summary>
        private static Tip Tower(GlassTable t)
        {
            for (int i = 0; i < t.places.Length; i++) if (t.Ready(i) == Recipe.Tower && t.places[i].top.Liquid >= 25) return new Tip("ორი წყალი ერთმანეთზე დგას! აიღე.", Act.Take, i);
            int cup = Seek(t, p => p.vessel == Piece.Beaker && p.mix.Liquid > 0.5f && p.mix.Dyed && p.mix.Sour && !Odd(p.mix, "das") && !p.filter); var c = cup < 0 ? null : t.places[cup];
            bool pink = c != null && c.mix.Liquid >= 25, salted = pink && c.mix.salt >= 0.16f * c.mix.Liquid; float top = c == null ? 0 : c.top.Liquid;
            Tip need; if (!pink && Missing(t, Stuff.Pink, 26 - (c == null ? 0 : c.mix.Liquid), out need) || !salted && Lacking(t, Stuff.Salt, 5 - (pink ? c.mix.salt : 0), out need) || Lacking(t, Stuff.Blue, 26 - top, out need)) return need;
            if (cup < 0) { cup = t.Find(Piece.Beaker); if (cup < 0) return Put(t, Piece.Beaker, 2, "დადგი ჭიქა."); c = t.places[cup]; if (c.filter) return new Tip("აქ ფილტრი არ გვჭირდება. ქვემოთ, უჯრაში ჩადე.", Act.Clear, cup, cup, Piece.Filter); if (!c.mix.Empty) return Dump(t, cup); }
            if (c.mix.Liquid > 60) return Dump(t, cup);
            if (!pink) return Missing(t, Stuff.Pink, 26 - c.mix.Liquid, out need) ? need : Pour(Stuff.Pink, cup, "ქვემოთ ვარდისფერი ჩაასხი.");
            if (!salted) return Pour(Stuff.Salt, cup, "ვარდისფერში მარილი ჩაყარე: დამძიმდება.");
            if (c.stir > 0.7f) t.rest = true; else if (c.stir < 0.15f) t.rest = false; return t.rest ? new Tip("შეჩერდი, დამშვიდდეს!") : Pour(Stuff.Blue, cup, "ახლა ლურჯი ძალიან ნაზად, ცოტ-ცოტა დაასხი.");
        }
        /// <summary>Missing, but first a finished ink is saved from the beaker that is about to be needed.</summary>
        private static bool Lacking(GlassTable t, Stuff stuff, float grams, out Tip tip)
        {
            tip = default; if (t.lab == null || t.lab.Grams(stuff) >= grams - 0.1f) return false;
            for (int i = 0; i < t.places.Length; i++) if (t.Ready(i) is Recipe.Pink or Recipe.Blue) { tip = new Tip("ჯერ თაროზე შევინახოთ. აიღე!", Act.Take, i); return true; }
            return Missing(t, stuff, grams, out tip);
        }

        /// <summary>The first time each is made: what happened, and what is unsafe to copy.</summary>
        public static string Lesson(Recipe recipe, bool big) => recipe switch
        {
            Recipe.Crystals => (big ? "ნელა გაშრა, ამიტომ დიდი კრისტალები გაიზარდა." : "სწრაფად გაშრა, ამიტომ კრისტალები წვრილია. ნელ ალზე უფრო დიდი გამოვა.") + "\n\nფილტრმა ქვიშა დაიჭირა, გახსნილი მარილი კი წყალთან ერთად გავიდა. წყალი აორთქლდა და მარილი დარჩა.",
            Recipe.PureWater => "დუღილისას ორთქლად მხოლოდ წყალი ადის. მარილი და ქვიშა კოლბაში რჩება. ამას გამოხდა ჰქვია.\n\nცხელ ჭურჭელს სახლში უფროსის გარეშე ნუ გააცხელებ.",
            Recipe.Gas => "ძმარმა და ცარცმა ახალი ნივთიერება შექმნა: ნახშირორჟანგი. ჰაერზე მძიმეა, ამიტომ ქილაში რჩება და სანთელს აქრობს.\n\nსახლში დახურულ ჭურჭელში ნუ სცდი: აირი მას გახეთქავს.",
            Recipe.Fizz => "აირი წყალში გაიხსნა. ზუსტად ასეთი ბუშტებია გაზიან სასმელშიც.\n\nლაბორატორიაში გაკეთებულს არასოდეს ვსვამთ!",
            Recipe.Purple => "თბილმა წყალმა ფოთლებიდან ფერი გამოიტანა. ეს ფერადი ნივთიერება ანთოციანია. ის მოცვსა და ყურძენშიც არის.\n\nფერს მალე გამოსცდი: ის საიდუმლოს მალავს!",
            Recipe.Pink => "ძმარი მჟავაა, მჟავაში კი კომბოსტოს ფერი წითლდება. ასე იგებენ, რომელი სითხეა მჟავე.",
            Recipe.Blue => "სოდიანი წყალი მჟავას საპირისპიროა, ამიტომ იგივე ფერი გალურჯდა. ვარდისფერს თუ შეურევ, აშუშხუნდება!",
            Recipe.White => "აირი და გახსნილი კირი შეერთდა და ცარცად იქცა. ცარცი წყალში არ იხსნება, ამიტომ გამოჩნდა. აირი დიდხანს თუ გაუშვი, ისევ გაქრება.\n\nკირიანი წყალი კანს და თვალს წვავს. სახლში ნუ სცდი.",
            Recipe.Vitriol => "სპილენძის მარილი წყალში გაიხსნა და გაშრობისას ისევ ლაგდება. " + (big ? "ნელა გაშრა, ამიტომ დიდი კრისტალები გაიზარდა." : "უფრო ნელა თუ გააშრობ, უფრო დიდი გაიზრდება.") + "\n\nშხამიანია: ხელით არ ვეხებით და სახლში არ ვაკეთებთ.",
            Recipe.Tower => "მარილიანი წყალი უფრო მძიმეა, ამიტომ ქვემოთ რჩება. ზღვაშიც ასეა: მდინარის წყალი ზემოდან დაცურავს.",
            Recipe.Metal => "თუთია ელექტრონებს უფრო იოლად გასცემს, ვიდრე სპილენძი. ამიტომ თუთია წყალში გავიდა, სპილენძი კი ლითონად იქცა და მასზე დაჯდა. ლურჯი ფერიც ამიტომ გაქრა.\n\nლურჯი ხსნარი შხამიანია. სახლში ნუ სცდი.",
            Recipe.Cell => "თუთია ელექტრონებს გასცემს. ისინი სადენით სპილენძისკენ გარბიან და გზაში ნათურას ანთებენ. მარილწყალი წრეს კრავს. ორი სხვადასხვა ლითონი და მათ შორის ხსნარი: ეს არის ბატარეა!\n\n<b>პირველი შენთან რჩება: ის სხვა ცდებს დენს მისცემს.</b>",
            Recipe.Key => "ბატარეამ ელექტრონები გასაღებისკენ გაგზავნა. იქ სპილენძის იონებმა ისინი აიღეს და ლითონად იქცნენ. ასე ფარავენ სამკაულებსაც.\n\nნათურა დენს ამცირებს, ამიტომ ფენა გლუვი გამოვიდა.",
            Recipe.Hydrogen => "დენმა წყალი ორ აირად გაყო: ჭიქაში ორჯერ მეტი წყალბადი გაჩნდა, ვიდრე ჟანგბადი. H<sub>2</sub>O-შიც ასეა: ორი წყალბადი და ერთი ჟანგბადი.\n\nწყალბადი ცეცხლთან ფეთქდება. სახლში ნუ სცდი!",
            Recipe.Oxygen => "საფუარმა ზეჟანგის მოლეკულები დაშალა: H<sub>2</sub>O<sub>2</sub>-ისგან წყალი და ჟანგბადი გამოვიდა. თვითონ საფუარი არ დახარჯულა. ჟანგბადში ცეცხლი ბევრად უკეთ იწვის.\n\nძლიერი ზეჟანგი კანს წვავს. სახლში ნუ სცდი.",
            Recipe.HotIce => "ძმარმა და სოდამ ახალი მარილი შექმნა: ნატრიუმის აცეტატი. წყალი წავიდა და ის თეთრ ნემსებად დალაგდა.\n\nგახსნილი რომ სწრაფად კრისტალდება, თბება. ამიტომ დებენ ხელის გამათბობლებში. შეჭმა არ შეიძლება!",
            Recipe.Soap => "ტუტემ ზეთის მოლეკულები გაყო და საპნად აქცია. საპნის ერთი ბოლო ცხიმს ეკვრის, მეორე კი წყალს. ასე მიჰყვება ჭუჭყი წყალს.\n\nტუტე კანსა და თვალს წვავს. სახლში ნუ სცდი!",
            Recipe.Bubbles => "ბუშტის კედელი წყლის თხელი აპკია, ორივე მხარეს საპნით. საპონი წყალს გაწყვეტისგან იცავს.\n\nონკანის წყალში კალციუმია: ის საპონს ფიფქებად აქცევს. სუფთა წყალში ეს არ ხდება.",
            Recipe.Bomb => "ლიმონმჟავა და სოდა მშრალად ერთმანეთზე არ მოქმედებს. წყალში იხსნება, ერთმანეთს ხვდება და ნახშირორჟანგი ჩნდება. ამიტომ შუშხუნებს!\n\nზეთი მარცვლებს აწებებს, წყალი კი მაშინვე ააშუშხუნებდა.",
            Recipe.Stick => "თაბაშირმა წყალი შეიერთა და კრისტალებად ჩაეწნა, ამიტომ გამაგრდა და გათბა. ფერი შიგნით დარჩა.\n\nთაბაშირში ხელს ნუ ჩადებ: ცხელდება და მაგრდება.",
            _ => "",
        };
    }
}
