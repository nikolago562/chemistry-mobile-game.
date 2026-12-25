using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Kind = ChemistryGame.Workshop.Kind;
using Strip = ChemistryGame.Workshop.Strip;

namespace ChemistryGame
{
    /// <summary>The materials table up close: two strips hang over water and are let down together. A line shows where the planter's soil starts.</summary>
    public sealed partial class WorkshopTable
    {
        private const float WaterY = -146, StripLow = -160, StripLift = 60, StripTall = 280, PerCm = 18;
        private readonly Image[] strip = new Image[2], layer = new Image[2], soaked = new Image[2], clip = new Image[2];
        private readonly TMP_Text[] reached = new TMP_Text[2];
        private Image pot;
        private float lifted = StripLift;
        private bool climbed;

        /// <summary>Two sides that take what is let go over them.</summary>
        private bool Sided => table.kind == Kind.Stand || table.kind == Kind.Strips;

        internal static Color32 Cloth(int what) => what switch { Workshop.Cotton => new Color32(246, 240, 224, 255), Workshop.Wool => new Color32(168, 146, 122, 255), Workshop.Loofah => new Color32(222, 200, 128, 255), Workshop.Rubber => new Color32(92, 88, 96, 255), _ => new Color32(214, 156, 192, 255) };
        internal static string ClothName(int what) => what switch { Workshop.Cotton => "ბამბა", Workshop.Wool => "შალი", Workshop.Loofah => "ლუფა", Workshop.Rubber => "რეზინი", _ => "მიკროფიბრა" };

        private void BuildStrips()
        {
            for (int i = 0; i < 2; i++)
            {
                float x = TubeX(i);
                Box("აბაზანა", new Vector2(x, -160), new Vector2(156, 52), Ink); Box("აბაზანა", new Vector2(x, -158), new Vector2(144, 44), new Color32(70, 108, 116, 255)); Box("წყალი", new Vector2(x, -163), new Vector2(144, 34), Water);
                layer[i] = Box("მეორე ფენა", Vector2.zero, new Vector2(48, StripTall), Color.white); strip[i] = Box("ზოლი", Vector2.zero, new Vector2(48, StripTall), Color.white); soaked[i] = Box("სველი", Vector2.zero, new Vector2(48, 0), Water);
                foreach (var part in new[] { layer[i], strip[i], soaked[i] }) part.rectTransform.pivot = new Vector2(0.5f, 0);
                clip[i] = Box("სამაგრი", Vector2.zero, new Vector2(84, 16), Copper);
                reached[i] = SaltBench.Label("", Vector2.zero, 24, board); reached[i].rectTransform.sizeDelta = new Vector2(90, 34);
            }
            float soil = WaterY + Workshop.SoilAt * PerCm;
            for (int i = 0; i < 12; i++) Box("მიწის დონე", new Vector2(-236 + i * 32, soil), new Vector2(18, 5), new Color32(246, 178, 122, 255));
            SaltBench.Label("მიწა", new Vector2((TubeX(0) + TubeX(1)) / 2, soil + 22), 24, board).color = PaleCopper;
            pot = Box("ქოთანი", new Vector2(310, -80), new Vector2(248, 192), Color.white);
        }

        private void DrawStrips()
        {
            SaltBench.Set(level, 0);
            lifted = Mathf.MoveTowards(lifted, table.wicked > 0 ? 0 : StripLift, Time.unscaledDeltaTime * 160);
            for (int i = 0; i < 2; i++)
            {
                var now = table.strips[i]; bool hung = now.what != 0; float x = TubeX(i), low = StripLow + lifted, high = Workshop.Height(table, i);
                strip[i].enabled = hung; layer[i].enabled = hung && now.folded; soaked[i].enabled = hung && table.wicked > 0;
                clip[i].rectTransform.anchoredPosition = new Vector2(x, low + StripTall);
                strip[i].rectTransform.anchoredPosition = new Vector2(x, low); layer[i].rectTransform.anchoredPosition = new Vector2(x + 12, low + 6); soaked[i].rectTransform.anchoredPosition = new Vector2(x, low);
                soaked[i].rectTransform.sizeDelta = new Vector2(48, Mathf.Min(StripTall, WaterY - StripLow + high * PerCm));
                Color cloth = Cloth(now.what); strip[i].color = cloth; layer[i].color = Color.Lerp(cloth, Ink, 0.25f); soaked[i].color = Color.Lerp(cloth, new Color32(40, 120, 170, 255), 0.65f);
                reached[i].rectTransform.anchoredPosition = new Vector2(x + (i == 0 ? -72 : 78), WaterY + high * PerCm);
                string text = hung && table.wicked > 0 ? Mathf.RoundToInt(high) + " სმ" : ""; if (reached[i].text != text) reached[i].text = text;
            }
            pot.sprite = GreenhousePlanter.Now(Shop);
            if (climbed && table.wicked >= 1 && (Workshop.Lifts(table, 0) || Workshop.Lifts(table, 1)))
            {
                for (int i = 0; i < 2; i++) if (Workshop.Lifts(table, i)) Juice.Sparkle(clip[i].rectTransform, 10);
                if (Audible) AmbientAudio.Instance?.Sparkle();
            }
            climbed = Workshop.Climbing(table);
        }

        /// <summary>For a tap: a new cloth takes the empty or the worse place, folding the better strip, and the wick is one that works.</summary>
        private int PickStrip(string what)
        {
            if (aim >= 0) return aim;
            Strip a = table.strips[0], b = table.strips[1];
            if (what == "wick") return !Workshop.Lifts(table, 0) || Workshop.Lifts(table, 1) && Shop.planter == Workshop.Works && Workshop.Climb(b) > Workshop.Climb(a) ? 1 : 0;
            if (what == "fold") return a.what == 0 || b.what != 0 && (a.folded && !b.folded || a.folded == b.folded && Workshop.Climb(b) > Workshop.Climb(a)) ? 1 : 0;
            return a.what == 0 ? 0 : b.what == 0 || Workshop.Climb(b) <= Workshop.Climb(a) ? 1 : 0;
        }

        private bool DoStrips(string what)
        {
            int side = PickStrip(what); bool done;
            switch (what)
            {
                case "cotton": done = Shop.Hang(table, side, Workshop.Cotton); if (done) Seat(1); break;
                case "wool": done = Shop.Hang(table, side, Workshop.Wool); if (done) Seat(0.9f); break;
                case "fibre": done = Shop.Hang(table, side, Workshop.Microfibre); if (done) Seat(1.1f); break;
                case "loofah": done = Shop.Hang(table, side, Workshop.Loofah); if (done) Seat(1); break;
                case "rubber": done = Shop.Hang(table, side, Workshop.Rubber); if (done) Seat(0.7f); break;
                case "fold": done = Shop.Fold(table, side); if (done) { Seat(1.2f); Juice.Bounce(strip[side].transform); } break;
                case "dip": done = Shop.Dip(table); if (done) { hold = 0; Splash(); } break;
                case "wick":
                    done = Shop.FitWick(table, side);
                    if (done) { if (Shop.planter == Workshop.Works) Say("ქოთანს უკეთესი ზოლი აქვს!", "წყალი მეტია და მოსავალი უფრო ჩქარა გაიზრდება."); else Say("ქოთანი მზადაა!", "ზემოთ, სათბურში წაიღე და დადგი."); Juice.Bounce(pot.transform); Juice.Sparkle(pot.rectTransform, 12); if (Audible) AmbientAudio.Instance?.Sparkle(); }
                    else if (Shop.planter == Workshop.Asked) Say("ეს ზოლი მიწამდე ვერ აღწევს", "ის ჩასვი, რომელიც ხაზს გასცდა.");
                    break;
                default: done = false; break;
            }
            return done;
        }

        private void TrayStrips(List<string> now)
        {
            if (Workshop.Climbing(table)) return;
            Strip a = table.strips[0], b = table.strips[1];
            if (Shop.planter == Workshop.Asked && Shop.holders > 0 && (Workshop.Lifts(table, 0) || Workshop.Lifts(table, 1)) || Shop.Better(table, 0) || Shop.Better(table, 1)) now.Add("wick");
            if (table.wicked <= 0 && a.what != 0 && b.what != 0) now.Add("dip");
            now.Add("cotton"); now.Add("wool"); now.Add("fibre"); if (Shop.loofah > 0) now.Add("loofah"); if (Shop.rubber > 0) now.Add("rubber");
            if (a.what != 0 || b.what != 0) now.Add("fold");
        }

        private void PutStrips(string id)
        {
            var (name, sprite) = id switch
            {
                "cotton" => (ClothName(Workshop.Cotton), StripSprite(Workshop.Cotton, false)), "wool" => (ClothName(Workshop.Wool), StripSprite(Workshop.Wool, false)), "fibre" => (ClothName(Workshop.Microfibre), StripSprite(Workshop.Microfibre, false)),
                "loofah" => (ClothName(Workshop.Loofah), StripSprite(Workshop.Loofah, false)), "rubber" => (ClothName(Workshop.Rubber), StripSprite(Workshop.Rubber, false)),
                "fold" => ("გაკეცვა", StripSprite(Workshop.Cotton, true)), "dip" => ("წყალში ჩაშვება", SaltLineArt.Carried(5, false)), _ => ("სადგამში ჩასმა", HolderSprite),
            };
            Put(id, name, sprite, Color.white);
        }

        private void WordsStrips()
        {
            Strip a = table.strips[0], b = table.strips[1];
            if (a.what == 0 && b.what == 0) Show("ორი ცარიელი სამაგრი", "ორი ზოლი ჩამოკიდე და შეადარე.", false);
            else if (a.what == 0 || b.what == 0) Show("მეორე ზოლიც ჩამოკიდე", "შედარებას ორი სჭირდება.", false);
            else if (Workshop.Climbing(table)) Show("წყალი ზემოთ მიიწევს!", "ბოჭკოებს შორის ვიწრო ღრეჩოებში თვითონ ადის.", false);
            else if (table.wicked <= 0) Show(a.what == b.what && a.folded == b.folded ? "ორივე ერთნაირია" : "ორივე ზოლი მზადაა", a.what == b.what && a.folded == b.folded ? "ერთი გაკეცე, ან სხვა ქსოვილი აიღე." : "წყალში ჩაუშვი. რომელი აიტანს წყალს მიწამდე?", false);
            else if (!Workshop.Lifts(table, 0) && !Workshop.Lifts(table, 1)) Show("ვერცერთმა ვერ გაიხარა", a.what == Workshop.Rubber || b.what == Workshop.Rubber ? "რეზინში ღრეჩოები არ არის: წყალი ვერსად შედის." : a.what == Workshop.Wool || b.what == Workshop.Wool ? "შალი ცხიმიანია და წყალს ცუდად იწოვს. სხვა ქსოვილი სცადე, ან ზოლი გაკეცე." : "სხვა ქსოვილი სცადე, ან ზოლი გაკეცე.", true);
            else if (Shop.Better(table, 0) || Shop.Better(table, 1)) Show("ეს ქოთნის ზოლს სჯობს!", "ჩასვი, და მოსავალი უფრო ჩქარა გაიზრდება." + (Shop.Mended(Workshop.Cushion) || Shop.loofah == 0 ? "" : " ლუფა ეზოს ბალიშსაც უნდა."), false);
            else Show("წყალი მიწამდე ავიდა!", Shop.planter != Workshop.Asked ? a.folded || b.folded ? "ორ ფენას შორის წყალს მეტი ვიწრო გზა აქვს." : "ამ ქსოვილში ბევრი ვიწრო ღრეჩოა." : Shop.holders > 0 ? "ეს ზოლი სადგამში ჩასვი." : "სადგამიც გჭირდება: ცხელ კუთხეში ჩამოასხი.", false);
        }

        /// <summary>Only how the table works; what to change after a failed strip is the player's to find.</summary>
        private (string id, string words, RectTransform source, RectTransform target) LeadStrips()
        {
            if (Workshop.Climbing(table)) return default;
            if (table.strips[0].what == 0) return ("cotton", "ბამბის ზოლი მარცხნივ ჩამოკიდე.", null, clip[0].rectTransform);
            if (table.strips[1].what == 0) return ("wool", "მარჯვნივ შალი. რომელი აიტანს წყალს უფრო მაღლა?", null, clip[1].rectTransform);
            if (table.wicked <= 0) return ("dip", "ორივე ერთად წყალში ჩაუშვი.", null, vessel);
            for (int i = 0; i < 2; i++) if (Workshop.Lifts(table, i)) return ("wick", "ეს ზოლი სადგამში ჩასვი!", null, clip[i].rectTransform);
            return default;
        }

        private static Sprite StripSprite(int what, bool folded) => DecorArt.Paint($"shop_strip_{what}_{folded}", 26, 32, p =>
        {
            Color32 cloth = Cloth(what), line = Color32.Lerp(cloth, Ink, 0.25f);
            if (folded) p.Box(10, 3, 21, 31, line, Ink);
            p.Box(5, 0, 16, 28, cloth, Ink); for (int y = 4; y < 27; y += 4) p.Fill(7, y, 14, y, line);
        });
        /// <summary>The table in the room: two strips on a rail over their water.</summary>
        internal static Sprite StripsSprite(Strip a, Strip b, int wetA, int wetB) => DecorArt.Paint($"shop_strips_{a.what}{a.folded}_{b.what}{b.folded}_{wetA}_{wetB}", 50, 36, p =>
        {
            p.Box(3, 0, 6, 35, PaleWood, Ink); p.Box(43, 0, 46, 35, PaleWood, Ink); p.Box(1, 31, 48, 35, PaleWood, Ink);
            foreach (var (now, x, wet) in new[] { (a, 12, wetA), (b, 28, wetB) })
            {
                p.Box(x - 2, 0, x + 11, 6, Water, Ink); if (now.what == 0) continue;
                p.Box(x, 4, x + (now.folded ? 9 : 7), 31, Cloth(now.what), Ink); if (wet > 0) p.Fill(x + 1, 5, x + (now.folded ? 8 : 6), 5 + wet, Color32.Lerp(Cloth(now.what), new Color32(40, 120, 170, 255), 0.65f));
            }
        }, LabFixtures.PixelsPerUnit);
    }
}
