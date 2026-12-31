using Piece = ChemistryGame.GlassTable.Piece;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Stuff = ChemistryGame.GlassTable.Stuff;

namespace ChemistryGame
{
    /// <summary>The next move of the chosen recipe, read from the table itself, so a mistake or a relaunch never breaks it.</summary>
    public static class GlassGuide
    {
        public enum Act { Wait, Put, Pour, Decant, Join, Flame, Take, Empty, Clear }
        public readonly struct Tip
        {
            public readonly string Words; public readonly Act Act; public readonly Piece Piece; public readonly Stuff Stuff;
            /// <summary>Where it goes, and where it comes from when it is already on the table.</summary>
            public readonly int To, From;
            public Tip(string words, Act act = Act.Wait, int to = -1, int from = -1, Piece piece = Piece.None, Stuff stuff = default) { Words = words; Act = act; To = to; From = from; Piece = piece; Stuff = stuff; }
        }

        public static string Name(Recipe recipe) => recipe switch { Recipe.Crystals => "მარილის კრისტალები", Recipe.PureWater => "სუფთა წყალი", Recipe.Gas => "ნახშირორჟანგი", _ => "თავისუფალი ცდა" };
        public static string Formula(Recipe recipe) => recipe switch { Recipe.Crystals => "NaCl", Recipe.PureWater => "H<sub>2</sub>O", Recipe.Gas => "CO<sub>2</sub>", _ => "" };
        public static string Name(Piece piece) => piece switch { Piece.Flask => "კოლბა", Piece.Beaker => "ჭიქა", Piece.Dish => "ჯამი", Piece.Cooler => "გამაციებელი", Piece.Jar => "ქილა", Piece.Burner => "სანთურა", Piece.Filter => "ფილტრი", _ => "" };
        public static string Name(Stuff stuff) => stuff switch { Stuff.Brine => "მღვრიე წყალი", Stuff.Tap => "ონკანის წყალი", Stuff.Vinegar => "ძმარი", _ => "ცარცი" };

        public static Tip Next(GlassTable t) => t.recipe switch { Recipe.Crystals => Crystals(t), Recipe.PureWater => Water(t), Recipe.Gas => Gas(t), _ => default };

        /// <summary>The wanted place, or the nearest that still takes the piece.</summary>
        private static int Spot(GlassTable t, Piece piece, int want)
        {
            for (int d = 0; d < GlassTable.Places; d++) foreach (int at in new[] { want + d, want - d }) if (t.Fits(piece, at) && (t.places[at].Bare || at == want)) return at;
            return -1;
        }
        /// <summary>A place in the way is emptied, and then its piece goes back to the shelf.</summary>
        private static Tip Free(GlassTable t, int at)
        {
            var p = t.places[at]; if (p.vessel != Piece.None && !p.mix.Empty) return new Tip("ეს ადგილი გვჭირდება. " + Name(p.vessel) + " ნიჟარაში დაცალე.", Act.Empty, at);
            var piece = p.vessel != Piece.None ? p.vessel : p.burner ? Piece.Burner : Piece.Filter; return new Tip("ეს ადგილი გვჭირდება. " + Name(piece) + " თაროზე დააბრუნე.", Act.Clear, at, at, piece);
        }
        /// <summary>The place the recipe needs least when the table is full.</summary>
        private static int Spare(GlassTable t)
        {
            bool Needed(Piece piece) => t.recipe switch { Recipe.Crystals => piece is Piece.Beaker or Piece.Dish, Recipe.PureWater => piece is Piece.Flask or Piece.Cooler or Piece.Beaker, _ => piece is Piece.Flask or Piece.Jar };
            for (int i = 0; i < GlassTable.Places; i++) if (!Needed(t.places[i].vessel)) return i;
            for (int i = 0; i < GlassTable.Places; i++) for (int k = 0; k < i; k++) if (t.places[i].vessel == t.places[k].vessel) return t.places[i].mix.salt > t.places[k].mix.salt ? k : i; return 0;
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
            if (d != null && (d.mix.acid > 0.5f || d.mix.chalk > 0.01f)) return new Tip("ჯამში სხვა რამეა. ნიჟარაში დაცალე.", Act.Empty, dish);
            int full = -1; if (d != null && d.flame <= 0 && d.mix.Liquid > 0.5f && d.mix.Liquid < 48 && d.mix.Solid < 0.1f) for (int i = 0; i < GlassTable.Places; i++) if (t.places[i].vessel == Piece.Beaker && t.places[i].mix.water > 1 && t.places[i].mix.salt > 0.1f * t.places[i].mix.water && t.places[i].mix.acid + t.places[i].mix.chalk < 0.01f && !t.Sandy(i)) full = i;
            if (full >= 0) return new Tip("ჭიქა ჯამთან მიიტანე და გააჩერე, სანამ ჩაისხმება.", Act.Decant, dish, full);
            if (d != null && d.mix.Liquid > 15 || d != null && d.mix.Solid > 1)
            {
                if (!d.burner) return t.Left(Piece.Burner) > 0 || t.Find(Piece.Burner) >= 0 ? new Tip("ჯამს ქვემოდან სანთურა შეუდგი.", Act.Put, dish, t.Left(Piece.Burner) > 0 ? -1 : t.Find(Piece.Burner), Piece.Burner) : new Tip("დაელოდე, წყალი თავისითაც შრება.");
                bool late = d.mix.Solid > 0.5f && d.mix.water < 18;
                if (late && d.flame > 0.5f) return new Tip("კრისტალები ჩნდება! ახლა ალი დაუწიე, თორემ ახტება.", Act.Flame, dish);
                if (!late && d.flame < 0.15f) return new Tip("აანთე: ალი შუამდე ასწიე.", Act.Flame, dish);
                return new Tip(late ? "ნელა თუ გაშრება, კრისტალი დიდი გაიზრდება." : "წყალი ორთქლად მიდის, მარილი კი ჯამში რჩება.");
            }
            int cup = -1; for (int i = 0; i < GlassTable.Places; i++) if (t.places[i].vessel == Piece.Beaker && (cup < 0 || t.places[i].filter || t.places[i].mix.salt > t.places[cup].mix.salt && !t.places[cup].filter)) cup = i;
            var c = cup < 0 ? null : t.places[cup];
            if (c != null && c.mix.water >= 30 && c.mix.salt > 3 && !t.Sandy(cup) && c.funnel.Liquid < 0.05f)
                return dish < 0 ? Put(t, Piece.Dish, System.Math.Min(4, cup + 2), "მარილწყალი სუფთაა. ახლა ბრტყელი ჯამი დადგი.") : new Tip("ჭიქა ჯამთან მიიტანე და გააჩერე, სანამ ჩაისხმება.", Act.Decant, dish, cup);
            if (c == null) return Put(t, Piece.Beaker, 1, "ჯერ ჭიქა დადგი მაგიდაზე.");
            if (c.mix.acid > 0.5f || c.mix.chalk > 0.01f || c.mix.water >= 30 && c.mix.salt <= 3) return new Tip("ჭიქაში სხვა რამეა. ნიჟარაში დაცალე.", Act.Empty, cup);
            if (t.Sandy(cup)) return new Tip("ჭიქაში ქვიშა ჩავიდა. ნიჟარაში დაცალე და უფრო ნელა დაასხი.", Act.Empty, cup);
            if (!c.filter) return Put(t, Piece.Filter, cup, "ჭიქის თავზე ფილტრი დადგი.");
            return c.funnel.Liquid > 18 ? new Tip("შეჩერდი! ფილტრი თითქმის სავსეა.") : c.mix.water + c.funnel.water >= 45 ? new Tip("ქვიშა ქაღალდზე რჩება, მარილი წყალთან ერთად ჩადის.") : new Tip("მღვრიე წყალი ფილტრში ცოტ-ცოტა ჩაასხი.", Act.Pour, cup, -1, Piece.None, Stuff.Brine);
        }

        private static Tip Water(GlassTable t)
        {
            for (int i = 0; i < GlassTable.Places; i++) if (t.Ready(i) == Recipe.PureWater) return new Tip("ჭიქაში სუფთა წყალია. აიღე!", Act.Take, i);
            int flask = t.Find(Piece.Flask); if (flask < 0) return Put(t, Piece.Flask, 1, "დადგი მრგვალი კოლბა.");
            var f = t.places[flask]; int side = flask <= 2 ? 1 : -1, near = flask + side, far = flask + 2 * side;
            if (!f.burner) return Put(t, Piece.Burner, flask, "კოლბას ქვემოდან სანთურა შეუდგი.");
            int cooler = t.Find(Piece.Cooler); if (cooler != near) return !t.Fits(Piece.Cooler, near) ? Free(t, near) : new Tip("კოლბის გვერდით გამაციებელი დადგი.", Act.Put, near, cooler, Piece.Cooler);
            var c = t.places[far]; if (c.vessel != Piece.Beaker) return !t.Fits(Piece.Beaker, far) ? Free(t, far) : new Tip("გამაციებლის მეორე მხარეს ჭიქა დადგი.", Act.Put, far, t.Left(Piece.Beaker) > 0 ? -1 : t.Find(Piece.Beaker), Piece.Beaker);
            if (c.filter) return new Tip("აქ ფილტრი არ გვჭირდება. თაროზე დააბრუნე.", Act.Clear, far, far, Piece.Filter);
            foreach (int a in new[] { flask, near }) { int gap = System.Math.Min(a, a + side); if (!t.tubes[gap]) return new Tip("მეზობლები მოკლე მილით შეაერთე: დააჭირე +.", Act.Join, gap); }
            if (!c.mix.Empty && !t.Pure(far)) return new Tip("ჭიქაში სუფთა წყალი აღარ არის. ნიჟარაში დაცალე.", Act.Empty, far);
            if (f.mix.acid > 0.5f || f.mix.chalk > 0.01f) return new Tip("კოლბაში სხვა რამეა. ნიჟარაში დაცალე.", Act.Empty, flask);
            if (f.mix.water + c.mix.water < 50) return new Tip("კოლბაში მღვრიე წყალი ჩაასხი.", Act.Pour, flask, -1, Piece.None, Stuff.Brine);
            if (f.flame > GlassTable.Calm) return new Tip("ძალიან ძლიერია! ალი შუამდე დაუწიე.", Act.Flame, flask);
            if (f.flame < 0.45f) return new Tip("აანთე და ალი შუამდე ასწიე.", Act.Flame, flask);
            return new Tip(c.mix.water < 1 ? "წყალი ცხელდება. მილს უყურე." : "ორთქლი ცივდება და ისევ წყალი ხდება. მარილი კოლბაში დარჩა.");
        }

        private static Tip Gas(GlassTable t)
        {
            for (int i = 0; i < GlassTable.Places; i++) if (t.Ready(i) == Recipe.Gas) return new Tip("ქილა სავსეა. ანთებულ სანთელზე სცადე!", Act.Take, i);
            int flask = t.Find(Piece.Flask); if (flask < 0) return Put(t, Piece.Flask, 1, "დადგი მრგვალი კოლბა.");
            var f = t.places[flask]; int jar = t.Find(Piece.Jar), side = flask == 4 || flask > 0 && (jar == flask - 1 || !t.Fits(Piece.Jar, flask + 1) && jar != flask + 1) ? -1 : 1, near = flask + side;
            if (jar != near) return !t.Fits(Piece.Jar, near) ? Free(t, near) : new Tip("კოლბის გვერდით ქილა დადგი.", Act.Put, near, jar, Piece.Jar);
            int gap = System.Math.Min(flask, near); if (!t.tubes[gap]) return new Tip("შეაერთე მოკლე მილით: დააჭირე +.", Act.Join, gap);
            if (f.mix.salt > 1) return new Tip("კოლბაში ძველი ხსნარია. ნიჟარაში დაცალე.", Act.Empty, flask);
            if (f.mix.chalk < 1.5f) t.heap = true; else if (f.mix.chalk >= 13) t.heap = false;
            if (t.heap) return new Tip("კოლბაში ცარცი ჩაყარე.", Act.Pour, flask, -1, Piece.None, Stuff.Chalk);
            if (f.mix.Liquid > 80) return new Tip("კოლბა ივსება. ნიჟარაში დაცალე და ახლიდან დაიწყე.", Act.Empty, flask);
            if (f.foam > 0.62f || f.mix.acid > 4.5f) t.rest = true; else if (f.foam < 0.3f && f.mix.acid < 0.8f) t.rest = false;
            return f.foam > 0.62f ? new Tip("შეჩერდი, ქაფი ადის!") : t.rest ? new Tip("შუშხუნებს! აირი მილით ქილაში მიდის.") : new Tip("ძმარი ცოტა დაასხი.", Act.Pour, flask, -1, Piece.None, Stuff.Vinegar);
        }

        /// <summary>The first time each is made: what happened, and what is unsafe to copy.</summary>
        public static string Lesson(Recipe recipe, bool big) => recipe switch
        {
            Recipe.Crystals => (big ? "ნელა გაშრა, ამიტომ დიდი კრისტალები გაიზარდა." : "სწრაფად გაშრა, ამიტომ კრისტალები წვრილია. ნელ ალზე უფრო დიდი გამოვა.") + "\n\nფილტრმა ქვიშა დაიჭირა, გახსნილი მარილი კი წყალთან ერთად გავიდა. წყალი აორთქლდა და მარილი დარჩა.",
            Recipe.PureWater => "დუღილისას ორთქლად მხოლოდ წყალი ადის. მარილი და ქვიშა კოლბაში რჩება. ამას გამოხდა ჰქვია.\n\nცხელ ჭურჭელს სახლში უფროსის გარეშე ნუ გააცხელებ.",
            Recipe.Gas => "ძმარმა და ცარცმა ახალი ნივთიერება შექმნა: ნახშირორჟანგი. ჰაერზე მძიმეა, ამიტომ ქილაში რჩება და სანთელს აქრობს.\n\nსახლში დახურულ ჭურჭელში ნუ სცდი: აირი მას გახეთქავს.",
            _ => "",
        };
    }
}
