using Piece = ChemistryGame.GlassTable.Piece;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Stuff = ChemistryGame.GlassTable.Stuff;

namespace ChemistryGame
{
    /// <summary>Phase 9.8: the next move for the four everyday things.</summary>
    public static partial class GlassGuide
    {
        /// <summary>Warm oil, lye in small portions until the oil is nearly used up, then a dish where it sets.</summary>
        private static Tip Soap(GlassTable t)
        {
            int dish = t.Find(Piece.Dish); var d = dish < 0 ? null : t.places[dish]; if (d != null && t.Ready(dish) == Recipe.Soap) return new Tip("საპონი გამაგრდა! აიღე.", Act.Take, dish);
            int flask = Seek(t, p => p.vessel == Piece.Flask && p.mix.oil + p.mix.soap > 0.05f && !Odd(p.mix, "oep")); if (flask < 0) flask = t.Find(Piece.Flask); var f = flask < 0 ? null : t.places[flask];
            bool half = d != null && d.mix.soap + d.mix.bar > 0.05f && !Odd(d.mix, "ope") && d.mix.lye <= 0.01f * (d.mix.soap + d.mix.bar) && d.mix.oil <= 0.15f * (d.mix.soap + d.mix.bar); if (d != null && !half && !d.mix.Empty) return Dump(t, dish);
            bool done = f != null && f.mix.soap > 0.03f && !Odd(f.mix, "oep") && f.mix.oil <= 0.11f * f.mix.soap && f.mix.lye <= 0.009f * f.mix.soap;
            if (done && (half ? d.mix.soap + d.mix.bar + d.mix.water + f.mix.Liquid < 58 : f.mix.soap >= 19))
            {
                if (dish < 0) return Put(t, Piece.Dish, System.Math.Min(t.places.Length - 1, flask + 1), "სქელია და გლუვი: ეს უკვე საპონია. ახლა ბრტყელი ჯამი დადგი."); if (f.burner && f.flame > 0) return Off(flask); if (d.burner && d.flame > 0) return Off(dish);
                return new Tip("კოლბა ჯამთან მიიტანე და გააჩერე, სანამ ჩაისხმება.", Act.Decant, dish, flask);
            }
            if (half) return d.burner && d.flame > 0 ? Off(dish) : d.mix.soap + d.mix.bar < 18.2f || d.mix.salt + d.mix.soda > 0.4f ? Dump(t, dish) : new Tip("საპონი ცივდება და მაგრდება. დაელოდე.");
            if (Missing(t, Stuff.Oil, 24, out var need) || Missing(t, Stuff.Lye, 13, out need)) return need; if (f == null) return Put(t, Piece.Flask, 1, "დადგი მრგვალი კოლბა.");
            float fat = f.mix.oil + f.mix.soap * 0.88f; if (Odd(f.mix, "oep") || fat > 45 || f.mix.water > 0.55f * fat + 3 || f.mix.bar > 0.1f || f.mix.salt + f.mix.sand > 0.2f) return Dump(t, flask);
            if (fat < 24) return Pour(Stuff.Oil, flask, "კოლბაში ზეთი ჩაასხი.");
            if (!f.burner) return Put(t, Piece.Burner, flask, "კოლბას ქვემოდან სანთურა შეუდგი."); if (f.flame < 0.35f || f.flame > 0.7f) return Fire(flask, 0.45f, "აანთე პატარა ალი: ზეთი უნდა გათბეს."); if (f.heat < 0.3f) return new Tip("ზეთი თბება.");
            if (f.mix.lye > 0.005f * f.mix.soap && f.mix.oil < f.mix.lye / GlassTable.LyeShare + 0.02f) return Pour(Stuff.Oil, flask, "ტუტე ზედმეტია და საპონი ხელს დაწვავს. ცოტა ზეთი დაამატე.");
            if (f.mix.lye > System.Math.Min(0.9f, f.mix.oil * 0.1f) || f.mix.oil <= 0.11f * f.mix.soap) t.rest = true; else if (f.mix.lye < 0.2f) t.rest = false;
            return t.rest ? new Tip("უყურე: ზეთი სქელდება და საპნად იქცევა.") : Pour(Stuff.Lye, flask, "ტუტე ცოტ-ცოტა დაასხი. ხელით არ შეეხო!");
        }

        /// <summary>Pure water first, then shavings of soap.</summary>
        private static Tip Bubbles(GlassTable t)
        {
            for (int i = 0; i < t.places.Length; i++) if (t.Ready(i) == Recipe.Bubbles) return new Tip("ბუშტები მზადაა! აიღე.", Act.Take, i);
            bool Begun(GlassTable.Place p) => p.vessel == Piece.Beaker && !p.filter && !p.clips && p.top.Empty && p.mix.water is > 0.01f and <= 80 && !Odd(p.mix, "p") && p.mix.salt <= 0.0069f * p.mix.water && p.mix.sand < 0.01f && p.mix.soda + p.mix.dye + p.mix.acid < 0.2f && p.mix.fizz < 0.02f * p.mix.water;
            int cup = Seek(t, Begun); var c = cup < 0 ? null : t.places[cup]; float wet = c == null ? 0 : c.mix.water, soap = c == null ? 0 : c.mix.soap + c.mix.bar; Tip need;
            if (soap < 4 && Missing(t, Stuff.Soap, 4 - soap, out need) || wet < 27 && Missing(t, Stuff.Pure, 28 - wet, out need)) return need;
            if (cup < 0) { cup = Seek(t, p => p.vessel == Piece.Beaker && !p.filter); if (cup < 0) cup = t.Find(Piece.Beaker); if (cup < 0) return Put(t, Piece.Beaker, 2, "დადგი ჭიქა."); c = t.places[cup]; if (c.filter) return new Tip("აქ ფილტრი არ გვჭირდება. ქვემოთ, უჯრაში ჩადე.", Act.Clear, cup, cup, Piece.Filter); if (!c.mix.Empty || !c.top.Empty) return Dump(t, cup); }
            if (wet < 27) return Pour(Stuff.Pure, cup, "ჭიქაში სუფთა წყალი ჩაასხი. ონკანის არ გამოდგება!"); if (soap < 4) return Pour(Stuff.Soap, cup, "საპნის ნათალი ჩაყარე.");
            return new Tip("საპონი იხსნება...");
        }

        /// <summary>All of it dry; a drop of oil holds it together.</summary>
        private static Tip Bomb(GlassTable t)
        {
            int dish = t.Find(Piece.Dish); var d = dish < 0 ? null : t.places[dish]; if (d != null && t.Ready(dish) == Recipe.Bomb) return new Tip("ბურთი მზადაა! სანამ მშრალია, აიღე.", Act.Take, dish);
            if (Missing(t, Stuff.Soda, 9, out var need) || Missing(t, Stuff.Citric, 5, out need) || Missing(t, Stuff.Oil, 2, out need)) return need; if (d == null) return Put(t, Piece.Dish, 2, "დადგი ბრტყელი ჯამი. მშრალი უნდა იყოს!");
            if (Odd(d.mix, "bto") || d.mix.water > 0.05f || d.mix.oil > 7.5f || d.mix.acid + d.mix.salt + d.mix.dye + d.mix.chalk + d.mix.leaf + d.mix.yeast + d.mix.perox + d.mix.sand > 0.2f) return Dump(t, dish); if (d.burner && d.flame > 0) return Off(dish);
            return d.mix.soda < 8 ? Pour(Stuff.Soda, dish, "ჯამში სოდა ჩაყარე.") : d.mix.citric < 5 ? Pour(Stuff.Citric, dish, "ლიმონმჟავა ჩაყარე. წყალი არ დაასხა!") : Pour(Stuff.Oil, dish, "ცოტა ზეთი დააწვეთე: ფხვნილს შეაწებებს.");
        }

        /// <summary>Plaster, then coloured water; it sets and warms by itself.</summary>
        private static Tip Stick(GlassTable t)
        {
            int dish = t.Find(Piece.Dish); var d = dish < 0 ? null : t.places[dish]; if (d != null && t.Ready(dish) == Recipe.Stick) return new Tip("ცარცი გამაგრდა! აიღე.", Act.Take, dish);
            bool begun = d != null && !Odd(d.mix, "dg") && d.mix.stone + d.mix.plaster > 0.05f; float dye = begun ? d.mix.dye : 0, powder = begun ? d.mix.stone + d.mix.plaster : 0;
            float enough = System.Math.Max(2.4f, powder * 0.11f); // a little more plaster asks for a little more water
            if (powder < 18 && Missing(t, Stuff.Plaster, 18, out var need) || dye < enough && Missing(t, Stuff.Purple, (enough + 0.1f - dye) * 5, out need)) return need;
            if (d == null) return Put(t, Piece.Dish, 2, "დადგი ბრტყელი ჯამი."); if (!begun && !d.mix.Empty || begun && (d.mix.acid + d.mix.salt + d.mix.soda + d.mix.chalk + d.mix.leaf + d.mix.sand + d.mix.yeast + d.mix.perox + d.mix.ice + d.mix.left > 0.4f || powder < 17.9f && d.mix.Liquid > 0.1f)) return Dump(t, dish); if (d.burner && d.flame > 0) return Off(dish);
            if (powder < 18) return Pour(Stuff.Plaster, dish, "ჯამში თაბაშირი ჩაყარე."); if (dye < enough) return Pour(Stuff.Purple, dish, "ახლა იისფერი წყალი დაასხი.");
            if (GlassTable.Setting(d)) return new Tip("თაბაშირი წყალს იერთებს: თბება და მაგრდება!"); return d.mix.water > d.mix.plaster ? new Tip("ძალიან თხელია. ცოტა წყალი აორთქლდეს.") : Dump(t, dish);
        }
    }
}
