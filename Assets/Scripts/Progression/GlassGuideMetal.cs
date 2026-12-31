using Hung = ChemistryGame.GlassTable.Metal;
using Piece = ChemistryGame.GlassTable.Piece;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Stuff = ChemistryGame.GlassTable.Stuff;

namespace ChemistryGame
{
    /// <summary>Phase 9.4: the next move of the recipes with metals and current.</summary>
    public static partial class GlassGuide
    {
        private static int Last(GlassTable t) => t.places.Length - 1;
        private static Tip Off(int at, Piece piece, string words) => new Tip(words, Act.Clear, at, at, piece);

        /// <summary>A holder left over a beaker is in the way of a recipe that needs none.</summary>
        private static bool Unneeded(GlassTable t, out Tip tip)
        {
            tip = default; if (now == Recipe.None || System.Array.IndexOf(GlassLab.Needs(now), Piece.Clips) >= 0 || System.Array.IndexOf(GlassLab.Needs(now), Piece.Beaker) < 0) return false;
            int at = Seek(t, p => p.clips && p.vessel == Piece.Beaker); if (at < 0) return false;
            if (t.Ready(at) != Recipe.None) { tip = new Tip("ჯერ თაროზე შევინახოთ. აიღე!", Act.Take, at); return true; }
            tip = Off(at, Piece.Clips, "აქ დამჭერი არ გვჭირდება. თაროზე დააბრუნე."); return true;
        }
        /// <summary>The beaker of the experiment: the one under a holder first.</summary>
        private static int Vat(GlassTable t) { int at = Seek(t, p => p.clips && p.vessel == Piece.Beaker); return at >= 0 ? at : t.Find(Piece.Beaker); }

        private static bool Holder(GlassTable t, int at, out Tip tip)
        {
            tip = default; if (t.places[at].clips) return false; if (t.places[at].filter) { tip = Off(at, Piece.Filter, "აქ ფილტრი არ გვჭირდება. თაროზე დააბრუნე."); return true; }
            tip = new Tip("ჭიქის თავზე დამჭერი დადგი.", Act.Put, at, t.Left(Piece.Clips) > 0 ? -1 : t.Find(Piece.Clips), Piece.Clips); return true;
        }
        private static Stuff Of(Hung one) => one == Hung.Zinc ? Stuff.Zinc : one == Hung.Key ? Stuff.Key : Stuff.Plate;
        private static bool Hanging(GlassTable t, int at, Hung one) => at >= 0 && t.places[at].clips && (t.places[at].minus == one || t.places[at].plus == one);
        /// <summary>Hangs what belongs there. "Any": it does not matter which side is which.</summary>
        private static bool Strips(GlassTable t, int at, Hung minus, Hung plus, bool any, out Tip tip)
        {
            tip = default; var p = t.places[at]; Hung a = p.minus, b = p.plus; if (a == minus && b == plus || any && a == plus && b == minus) return false;
            bool Fine(Hung one) => one == Hung.None || one == minus || one == plus;
            if (!Fine(a) || !Fine(b) || a == b && a != Hung.None) { tip = Off(at, Piece.Clips, "სხვა ფირფიტა ჰკიდია. დამჭერი თაროზე დააბრუნე."); return true; }
            if (a == plus && b == minus) { tip = new Tip("გასაღები მინუსზე უნდა იყოს. დამჭერს შეეხე და გადაატრიალე!", Act.Swap, at); return true; }
            var next = minus != Hung.None && a != minus && b != minus ? minus : plus; var stuff = Of(next);
            tip = new Tip(next switch { Hung.Zinc => "დამჭერზე თუთიის ფირფიტა ჩამოკიდე.", Hung.Key => "დამჭერზე გასაღები ჩამოკიდე.", _ => "მეორე მხარეს სპილენძი ჩამოკიდე." }, Act.Hang, at, -1, Piece.None, stuff); return true;
        }
        /// <summary>A piece on exactly this place.</summary>
        private static bool Beside(GlassTable t, int at, Piece piece, string words, out Tip tip)
        {
            tip = default; if (t.places[at].vessel == piece) return false; tip = !t.Fits(piece, at) ? Free(t, at) : new Tip(words, Act.Put, at, t.Left(piece) > 0 ? -1 : t.Find(piece), piece); return true;
        }
        /// <summary>Nothing else hangs on the loop.</summary>
        private static bool Alone(GlassTable t, int from, int to, out Tip tip)
        {
            tip = default; foreach (int gap in new[] { from - 1, to }) if (gap >= 0 && gap < t.tubes.Length && t.tubes[gap] && t.Wire(gap)) { tip = new Tip("ეს სადენი ზედმეტია. მოხსენი: დააჭირე ×.", Act.Join, gap); return true; } return false;
        }
        private static bool Wired(GlassTable t, int a, int b, string words, out Tip tip) { int gap = System.Math.Min(a, b); tip = default; if (t.tubes[gap]) return false; tip = new Tip(words, Act.Join, gap); return true; }
        private const string Join = "სადენით შეაერთე: დააჭირე +.";

        /// <summary>Clean water that is there already, for a solution of what "fine" names. Only a beaker under the holder counts: another may still belong to what is made on the way.</summary>
        private static float Water(GlassTable t, int at, string fine) => at < 0 || !t.places[at].clips || Odd(t.places[at].mix, fine) || t.places[at].mix.sand > 0.05f ? 0 : t.places[at].mix.water;

        private static Tip Metal(GlassTable t)
        {
            int at = Seek(t, p => p.clips && p.coat >= GlassTable.CoatEnough); if (at >= 0 && t.Ready(at) == Recipe.Metal) return new Tip("წყალი გაუფერულდა: მთელი სპილენძი ფირფიტაზეა. აიღე!", Act.Take, at);
            at = Vat(t); float grown = Hanging(t, at, Hung.Zinc) ? t.places[at].coat : 0, blue = at < 0 || !t.places[at].clips || Odd(t.places[at].mix, "ur") ? 0 : t.places[at].mix.copper + t.places[at].mix.ore, have = Water(t, at, "ur");
            Tip need; if (!Hanging(t, at, Hung.Zinc) && Missing(t, Stuff.Zinc, 1, out need) || Missing(t, Stuff.Copper, 10, out need) || have < (blue > 1 ? 20 : 35) && Missing(t, Stuff.Pure, 36 - have, out need)) return need;
            if (at < 0) return Put(t, Piece.Beaker, 2, "დადგი ჭიქა."); if (Holder(t, at, out need)) return need; var p = t.places[at];
            if (p.minus is not (Hung.None or Hung.Zinc) || p.plus is not (Hung.None or Hung.Zinc)) return Off(at, Piece.Clips, "სხვა ფირფიტა ჰკიდია. დამჭერი თაროზე დააბრუნე."); if (Alone(t, at, at, out need)) return need;
            if (Odd(p.mix, "ur") || p.mix.Liquid > 60 || blue > 1 && p.mix.water < 20 || blue <= 1 && grown < 0.2f && p.mix.left > 2 || p.mix.sand > 0.05f) return Dump(t, at);
            if (blue <= 1 && p.mix.water < 35) return Pour(Stuff.Pure, at, "ჭიქაში სუფთა წყალი ჩაასხი.");
            if (blue + 4 * grown < 9.9f) return Pour(Stuff.Copper, at, "ლურჯი ფხვნილი ჩაყარე. ხელით არ შეეხო!"); if (grown < 0.1f && p.mix.ore > 0.2f) return new Tip("ფხვნილი იხსნება და წყალი ლურჯდება.");
            return Strips(t, at, Hung.Zinc, Hung.None, true, out need) ? need : new Tip("ნახე, თუთიაზე სპილენძი იზრდება, ლურჯი კი ქრება!");
        }

        private static Tip Cell(GlassTable t)
        {
            int at = Seek(t, p => p.lit >= 2 && p.clips); if (at >= 0) return new Tip("ნათურა ანთია: ეს შენი ბატარეაა! აიღე.", Act.Take, at);
            at = Vat(t); var m = at < 0 ? new GlassMix() : t.places[at].mix; bool odd = Odd(m, "s"); float have = Water(t, at, "s"), salt = odd || at < 0 || !t.places[at].clips ? 0 : m.salt; bool copper = Hanging(t, at, Hung.Copper) && !Hanging(t, at, Hung.Key);
            Tip need; if (Missing(t, Stuff.Zinc, 1, out need) || !copper && Missing(t, Stuff.Plate, 1, out need) || salt < 3.9f && Missing(t, Stuff.Salt, 4 - salt, out need) || have < 35 && Missing(t, Stuff.Pure, 36 - have, out need)) return need;
            if (at < 0) return Put(t, Piece.Beaker, 1, "დადგი ჭიქა."); if (Holder(t, at, out need) || Strips(t, at, Hung.Zinc, Hung.Copper, true, out need)) return need;
            int lamp = at < Last(t) && (at == 0 || t.places[at + 1].vessel == Piece.Lamp || t.places[at - 1].vessel != Piece.Lamp) ? at + 1 : at - 1;
            if (Beside(t, lamp, Piece.Lamp, "გვერდით ნათურა დადგი.", out need) || Alone(t, System.Math.Min(at, lamp), System.Math.Max(at, lamp), out need) || Wired(t, at, lamp, Join, out need)) return need;
            var p = t.places[at]; if (odd || p.mix.Liquid > 80 || p.mix.salt > 14 || p.mix.sand > 0.05f) return Dump(t, at); if (p.mix.water < 35) return Pour(Stuff.Pure, at, "ჭიქაში სუფთა წყალი ჩაასხი და ნათურას უყურე.");
            return p.mix.salt < 3.9f ? Pour(Stuff.Salt, at, "ბნელა: სუფთა წყალი დენს ვერ ატარებს. მარილი ჩაყარე!") : new Tip("აინთო! მარილმა დენს გზა გაუხსნა.");
        }

        private static Tip Key(GlassTable t)
        {
            int at = Seek(t, p => p.clips && p.minus == Hung.Key && p.coat >= GlassTable.KeyEnough && p.vessel == Piece.Beaker); if (at >= 0) return new Tip("გასაღები მთლიანად სპილენძისფერია. აიღე!", Act.Take, at);
            at = Vat(t); float have = Water(t, at, "ur"), blue = at < 0 || !t.places[at].clips || Odd(t.places[at].mix, "ur") ? 0 : t.places[at].mix.copper + t.places[at].mix.ore; bool copper = Hanging(t, at, Hung.Copper) && !Hanging(t, at, Hung.Zinc);
            Tip need; if (Missing(t, Stuff.Key, 1, out need) || !copper && Missing(t, Stuff.Plate, 1, out need) || blue < 6 && Missing(t, Stuff.Gem, 10 - blue, out need) || have < (blue > 1 ? 20 : 35) && Missing(t, Stuff.Pure, 36 - have, out need)) return need;
            if (at < 0) return Put(t, Piece.Beaker, 3, "დადგი ჭიქა."); if (Holder(t, at, out need) || Strips(t, at, Hung.Key, Hung.Copper, false, out need)) return need;
            bool Kin(int side) => at + 2 * side >= 0 && at + 2 * side <= Last(t); int way = Kin(-1) && (!Kin(1) || t.places[at + 1].vessel != Piece.Lamp) ? -1 : 1, lamp = at + way, source = at + 2 * way;
            if (Beside(t, lamp, Piece.Lamp, "გვერდით ნათურა დადგი: დენს შეარბილებს.", out need) || Beside(t, source, Piece.Battery, "ნათურის იქით შენი ბატარეა დადგი.", out need) || Alone(t, System.Math.Min(at, source), System.Math.Max(at, source), out need)) return need;
            var p = t.places[at]; if (Odd(p.mix, "ur") || p.mix.Liquid > 60 || blue > 1 && p.mix.water < 20 || p.mix.left > 6 || p.mix.sand > 0.05f) return Dump(t, at);
            if (blue <= 1 && p.mix.water < 35) return Pour(Stuff.Pure, at, "ჭიქაში სუფთა წყალი ჩაასხი."); if (blue < (p.coat > 0 || t.tubes[System.Math.Min(at, lamp)] ? 6 : 9.9f)) return Pour(Stuff.Gem, at, "ლურჯი კრისტალები ჩაყარე. ხელით არ შეეხო!");
            return Wired(t, at, lamp, Join, out need) || Wired(t, lamp, source, "ბატარეაც შეაერთე: დააჭირე +.", out need) ? need : new Tip("დენი მიდის: სპილენძი გასაღებზე გადადის.");
        }

        private static Tip Hydrogen(GlassTable t)
        {
            for (int i = 0; i < t.places.Length; i++) if (t.Ready(i) == Recipe.Hydrogen) return new Tip(t.lab != null && t.lab.Made(Recipe.Hydrogen) > 0 ? "ქილა სავსეა. აიღე!" : "ქილა სავსეა. შორიდან სანთელზე სცადე!", Act.Take, i);
            int at = Vat(t); float have = Water(t, at, "br"), soda = at < 0 || !t.places[at].clips || Odd(t.places[at].mix, "br") ? 0 : t.places[at].mix.soda, least = soda < 3 ? 30 : 20; // splitting uses a little up
            Tip need; if (Missing(t, Stuff.Soda, 4, out need) || have < least && Missing(t, Stuff.Pure, 36 - have, out need)) return need;
            if (at < 0) return Put(t, Piece.Beaker, 2, "დადგი ჭიქა.");
            if (at == 0 || at == Last(t)) { int to = -1; for (int i = 1; i < Last(t); i++) if (t.Fits(Piece.Beaker, i) && (to < 0 || System.Math.Abs(i - 2) < System.Math.Abs(to - 2))) to = i; if (to < 0 || to == at) return Free(t, at == 0 ? 1 : Last(t) - 1); return new Tip("ჭიქა შუაში გადადგი: ორივე მხარეს ადგილი გვჭირდება.", Act.Put, to, at, Piece.Beaker); }
            if (Holder(t, at, out need) || Strips(t, at, Hung.None, Hung.None, true, out need)) return need;
            int way = t.places[at - 1].vessel == Piece.Jar || t.places[at + 1].vessel == Piece.Battery ? -1 : 1, jar = at + way, source = at - way;
            if (Beside(t, jar, Piece.Jar, "ერთ მხარეს ქილა დადგი.", out need) || Beside(t, source, Piece.Battery, "მეორე მხარეს შენი ბატარეა დადგი.", out need) || Alone(t, System.Math.Min(at, source), System.Math.Max(at, source), out need)) return need; if (t.places[jar].gas > 1 || t.places[jar].oxy > 1) return Dump(t, jar);
            var p = t.places[at]; if (Odd(p.mix, "br") || p.mix.Liquid > 80 || p.mix.sand > 0.05f) return Dump(t, at); if (p.mix.water < least) return Pour(Stuff.Pure, at, "ჭიქაში სუფთა წყალი ჩაასხი.");
            if (p.mix.soda < 3) return Pour(Stuff.Soda, at, "სოდა ჩაყარე, რომ წყალმა დენი გაატაროს.");
            return Wired(t, at, jar, "შეაერთე მოკლე მილით: დააჭირე +.", out need) || Wired(t, at, source, "ახლა ბატარეა სადენით შეაერთე.", out need) ? need : new Tip("წყალი ორ აირად იყოფა. წყალბადი ქილაში მიდის.");
        }
    }
}
