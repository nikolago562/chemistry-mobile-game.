using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Piece = ChemistryGame.GlassTable.Piece;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Stuff = ChemistryGame.GlassTable.Stuff;
using Upgrade = ChemistryGame.GlassLab.Upgrade;

namespace ChemistryGame
{
    /// <summary>The catalogue, two pages: glassware and a second table; materials and better pieces. A picture, what it is for, and what is owned.</summary>
    public static class GlassStore
    {
        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static GlassLab Lab => Data.plain;
        public static readonly Piece[] Wares = { Piece.Jar, Piece.Dish, Piece.Filter, Piece.Beaker, Piece.Flask, Piece.Burner, Piece.Cooler };
        public const string Look = "მორთვა", Third = "მესამე მაგიდა", Table = "მეორე მაგიდა", Double = "ორმაგი მაგიდა", Metals = "დენი და ლითონები";
        private static readonly Piece[] Electric = { Piece.Clips, Piece.Lamp, Piece.Battery }; private static readonly Stuff[] Strips = { Stuff.Zinc, Stuff.Key };
        private static int PageOf(Piece piece) => Array.IndexOf(Electric, piece) >= 0 ? 2 : 0;
        private static int PageOf(Stuff stuff) => Array.IndexOf(Strips, stuff) >= 0 ? 2 : 1;
        /// <summary>The page with what is wished for and can be paid.</summary>
        private static int Wanted() { var piece = Lab.Wished(); var stuff = Lab.WishedStuff(); int p = GlassLab.Price(piece), s = GlassLab.Price(stuff); return p > 0 && (s == 0 || p <= s) ? Data.chemCoins >= p ? PageOf(piece) : -1 : s > 0 && Data.chemCoins >= s ? PageOf(stuff) : -1; }

        private static string Use(Piece piece) => piece switch { Piece.Jar => "აირს დაიჭერს", Piece.Dish => "აქ კრისტალი იზრდება", Piece.Filter => "ქვიშას გააჩერებს", Piece.Beaker => "კიდევ ერთი ჭიქა", Piece.Flask => "კიდევ ერთი კოლბა", Piece.Burner => "ორი ალი ერთად", Piece.Clips => "ლითონს წყალში დაკიდებს", Piece.Lamp => "დენს გაჩვენებს", Piece.Battery => "კიდევ ერთი, უფრო დიდი წრისთვის", _ => "მეორე მაგიდისთვის" };

        public static readonly Stuff[] Sacks = { Stuff.Cabbage, Stuff.Soda, Stuff.Lime, Stuff.Copper, Stuff.Yeast, Stuff.Peroxide, Stuff.Oil, Stuff.Lye, Stuff.Citric, Stuff.Plaster };
        public const string Other = "მასალები", Upgrades = "უკეთესი და დამხმარე", First = "ჭურჭელი";
        public static string Name(Upgrade what) => what switch { Upgrade.Filter => "დიდი ფილტრი", Upgrade.Burner => "მშვიდი სანთურა", Upgrade.Cooler => "ცივი გამაციებელი", Upgrade.Battery => "ძლიერი ბატარეა", Upgrade.Stir => "მაგნიტური სარეველა", Upgrade.Scoop => "საზომი კოვზი", Upgrade.Fan => "ვენტილატორი", _ => "დიდი ყუთი" };
        public static string Use(Upgrade what) => what switch { Upgrade.Filter => "სწრაფად წურავს", Upgrade.Burner => "ძლიერ ალსაც უძლებს", Upgrade.Cooler => "წყალს სწრაფად აგროვებს", Upgrade.Battery => "დენით სწრაფად მუშაობს", Upgrade.Stir => "სითხეში ყველაფერი სწრაფად იხსნება", Upgrade.Scoop => "რეცეპტის ზომაზე თვითონ ჩერდება", Upgrade.Fan => "ჯამში ყველაფერი სწრაფად შრება", _ => "+3 ნივთი ეტევა" };
        /// <summary>What a sack is for; only once the book has it.</summary>
        private static string Use(Stuff what) { for (var one = Recipe.Crystals; one <= GlassTable.Last; one++) if (Lab.Knows(one) && Array.IndexOf(GlassLab.Stuffs(one), what) >= 0) return GlassGuide.Name(one); return what is Stuff.Peroxide or Stuff.Yeast ? "სკოლა გახსნის" : "ჯერ წიგნში არ არის"; }
        /// <summary>What the next step gives, in numbers.</summary>
        private static string Gain(Upgrade what)
        {
            int next = Mathf.Min(GlassLab.Top(what), Lab.Grade(what) + 1); return Use(what) + what switch { Upgrade.Filter => ": +" + 42 * next + "%", Upgrade.Cooler or Upgrade.Battery => ": +" + 40 * next + "%", Upgrade.Burner => next >= 3 ? ": სულ არ გადმოდის" : ": " + next + "/3", Upgrade.Box => "", _ => "" };
        }
        private static bool Useful(Stuff what) { for (var one = Recipe.Crystals; one <= GlassTable.Last; one++) if (Lab.Knows(one) && Array.IndexOf(GlassLab.Stuffs(one), what) >= 0) return true; return false; }

        public static void Open(Stuff wanted) => Open(Piece.None, null, PageOf(wanted), wanted);
        public static void Open(Piece wanted) => Open(wanted, null, PageOf(wanted));
        /// <summary>Opens where the thing is that is wished for and can be paid.</summary>
        public static void Open() => Open(Piece.None, null, Lab.Starting ? 0 : Mathf.Max(0, Wanted()));
        /// <summary>Opens at the next wish, also when there is not enough for it yet.</summary>
        public static void OpenWish() { var piece = Lab.Wished(); var stuff = Lab.WishedStuff(); int p = GlassLab.Price(piece), s = GlassLab.Price(stuff); if (p > 0 && (s == 0 || p <= s)) Open(piece); else if (s > 0) Open(stuff); else Open(); }
        public static string PageName(Stuff stuff) => PageOf(stuff) == 2 ? Metals : Other;
        /// <param name="wanted">The card to point at, when a recipe asks for it.</param>
        private static void Open(Piece wanted, string say, int page, Stuff sack = Stuff.Brine)
        {
            var window = LabUI.Window("კატალოგი", 1120, 690); var body = window.Body;
            void Again(string words) { window.Close(); Open(Piece.None, words, page); }
            var top = LabUI.Text(body, say ?? "შენ გაქვს " + Data.chemCoins + " ქიმქოინი", UiTokens.Body, UiTokens.Ink); top.name = "კატალოგის სიტყვა"; top.alignment = TextAlignmentOptions.Center; top.fontStyle = FontStyles.Bold; LabUI.Size(top.gameObject, 36);
            HorizontalLayoutGroup row = null; int n = 0; bool first = Lab.Starting; var wish = Lab.Wished();
            void Card(string name, string use, Sprite art, int price, int has, int most, bool open, Action buy, bool glow)
            {
                if (n++ % (page == 1 ? 5 : 4) == 0) { row = LabUI.Row(body, "ჭურჭელი", 14); row.childForceExpandWidth = true; LabUI.Size(row.gameObject, 192); }
                bool full = has >= most, can = !full && open && !(first && name != GlassGuide.Name(Piece.Jar)) && Data.chemCoins >= price;
                var card = LabUI.Button(row.transform, "", () =>
                {
                    if (first && name != GlassGuide.Name(Piece.Jar)) { top.text = "ჯერ ქილა აირჩიე: ის ახალ რეცეპტს გახსნის."; return; }
                    if (full) { top.text = has > 0 ? name + " უკვე გაქვს." : name + " ჯერ არ გჭირდება."; return; } if (!open) { top.text = page == 0 ? "ამას მეორე მაგიდა სჭირდება." : name == GlassGuide.Name(Piece.Battery) ? "პირველ ბატარეას თვითონ გააკეთებ მაგიდასთან." : name + " ჯერ არ გჭირდება: რეცეპტი წიგნში არ არის."; return; }
                    if (Data.chemCoins < price) { top.text = name + ": კიდევ " + (price - Data.chemCoins) + " ქიმქოინი გაკლია."; return; } buy();
                }, 192); card.name = name; LabUI.Size(card.gameObject, 192, 0, 1); card.GetComponent<Image>().color = full ? UiTokens.Sage : glow ? UiTokens.Gold : UiTokens.Paper;
                float k = Mathf.Min(110 / art.rect.width, 78 / art.rect.height); var picture = ReactionWorkbench.Rect(card.transform, "სურათი", new Vector2(0, 46), art.rect.size * k, new Color(1, 1, 1, can || full ? 1 : 0.55f), art); picture.raycastTarget = false;
                var text = card.GetComponentInChildren<TMP_Text>(); text.color = UiTokens.Ink; text.alignment = TextAlignmentOptions.Bottom; text.richText = true; text.enableAutoSizing = true; text.fontSizeMin = 14; text.fontSizeMax = 23; text.textWrappingMode = TextWrappingModes.Normal; text.rectTransform.offsetMin = new Vector2(8, 14); text.rectTransform.offsetMax = new Vector2(-8, -102); text.lineSpacing = -14;
                text.text = "<b>" + name + "</b>\n<size=78%>" + use + "</size>\n<b>" + (full ? "გაქვს" : price == 0 ? "უფასოდ" : price + " ქიმქოინი") + "</b>";
                if (has > 0 && !full) { var badge = SaltBench.Label((name == Name(Upgrade.Filter) || name == Name(Upgrade.Burner) || name == Name(Upgrade.Cooler) || name == Name(Upgrade.Box) || name == Name(Upgrade.Battery) ? "დონე " + has + "/" + most : "გაქვს " + has), new Vector2(0, 80), 17, (RectTransform)card.transform); badge.color = UiTokens.Ink; badge.rectTransform.sizeDelta = new Vector2(120, 24); picture.rectTransform.anchoredPosition = new Vector2(0, 28); }
            }
            void Glass(Piece one, bool open)
            {
                int has = Lab.owned[(int)one], most = Mathf.Max(1, Lab.Most(one)); // what only a second table can use waits for it
                Card(GlassGuide.Name(one), Use(one), GlassArt.Sprite(one), Lab.Cost(one, Data.chemCoins), has, one is Piece.Cooler ? 2 : most, open, () =>
                {
                    var before = Makes(); if (!Lab.Buy(one, ref Data.chemCoins)) return; Paid();
                    Again(News(before) ?? GlassGuide.Name(one) + " უკვე შენს თაროზეა. დარჩა " + Data.chemCoins + " ქიმქოინი.");
                }, one == wanted || wanted == Piece.None && one == wish && Lab.Served > 0 && Data.chemCoins >= Lab.Cost(one, Data.chemCoins));
            }
            if (page > 0)
            {
                if (page == 2) foreach (var piece in Electric) Glass(piece, piece != Piece.Battery || Lab.Has(Piece.Battery));
                foreach (var what in page == 1 ? Sacks : page == 3 ? Array.Empty<Stuff>() : Strips)
                {
                    var one = what; Card(GlassGuide.Name(one), Use(one), GlassArt.Bottle(one), GlassLab.Price(one), Lab.Has(one) ? 1 : 0, 1, Useful(one), () =>
                    {
                        var before = Makes(); if (!Lab.Buy(one, ref Data.chemCoins)) return; Paid(); Again(News(before) ?? GlassGuide.Name(one) + " უკვე შენს თაროზეა და აღარ გამოილევა.");
                    }, one == sack || sack == Stuff.Brine && one == Lab.WishedStuff() && Data.chemCoins >= GlassLab.Price(one));
                }
                foreach (Upgrade what in page == 1 ? Array.Empty<Upgrade>() : page == 3 ? new[] { Upgrade.Filter, Upgrade.Burner, Upgrade.Cooler, Upgrade.Box, Upgrade.Stir, Upgrade.Scoop, Upgrade.Fan } : new[] { Upgrade.Battery })
                {
                    var one = what; bool has = what switch { Upgrade.Filter => Lab.Has(Piece.Filter), Upgrade.Burner => Lab.Has(Piece.Burner), Upgrade.Cooler => Lab.Has(Piece.Cooler), Upgrade.Battery => Lab.Has(Piece.Battery), _ => true };
                    Card(Name(one), Gain(one), GlassArt.Better(one), Lab.Price(one), Lab.Grade(one), GlassLab.Top(one), true, () => { if (!has) { top.text = one == Upgrade.Battery ? "ჯერ შენი პირველი ბატარეა გააკეთე." : "ჯერ უბრალო იყიდე."; return; } if (!Lab.Buy(one, ref Data.chemCoins)) return; Paid(); Again(Name(one) + (GlassLab.Helper(one) ? " უკვე შენს მაგიდაზეა. დარჩა " : ": დონე " + Lab.Grade(one) + "! დარჩა ") + Data.chemCoins + " ქიმქოინი."); }, false);
                }
                if (page == 2) Card(Double, "ათი ადგილი ერთ რიგში", GlassArt.Room(true), GlassLab.WidePrice, Lab.Wides, 1, true, () =>
                {
                    if (!Lab.BuyWide(ref Data.chemCoins)) { top.text = "ჯერ ადგილი გაათავისუფლე: მაგიდა გადადგი."; return; } Paid(); window.Close(); GlassBench.Shut(); GlassRoom.Instance?.Tables(); GlassMove.Open();
                }, false);
                Foot(); return;
            }
            foreach (var piece in Wares) Glass(piece, piece != Piece.Cooler || Lab.Rows > 1);
            bool third = Lab.look.wing && Lab.stands.Count > 1; Card(third ? Third : Table, third ? "მეორე ოთახში დადგება" : "ორი ცდა ერთად", GlassArt.Small, Lab.NextPrice, Lab.stands.Count - 1, Lab.MaxTables - 1, true, () =>
            {
                if (!Lab.BuyTable(ref Data.chemCoins)) { top.text = "ჯერ ადგილი გაათავისუფლე: მაგიდა გადადგი."; return; } Paid(); window.Close(); GlassBench.Shut(); GlassRoom.Instance?.Tables(); GlassMove.Open();
            }, false);
            Foot();
            void Foot()
            {
                var last = LabUI.Row(body, "გვერდები", 14); last.childForceExpandWidth = true; LabUI.Size(last.gameObject, 60);
                for (int k = 0; k < 4; k++)
                {
                    int to = k; string name = to == 0 ? First : to == 1 ? Other : to == 3 ? Upgrades : Metals; var turn = LabUI.Secondary(last.transform, name, () => { if (to == page) return; window.Close(); Open(Piece.None, null, to); }, 60); turn.name = name; LabUI.Size(turn.gameObject, 60, 0, 1); if (to == page) turn.GetComponent<Image>().color = UiTokens.Sage; else
                    if (to == Wanted()) turn.GetComponent<Image>().color = UiTokens.Gold;
                }
                if (GlassBench.Current == null && GlassRoom.Inside) { var look = LabUI.Secondary(last.transform, Look, () => { window.Close(); GlassStyle.Open(); }, 60); look.name = Look; LabUI.Size(look.gameObject, 60, 0, 1); if (!Lab.look.seen && GlassRoom.Urge(Data.chemCoins)) look.GetComponent<Image>().color = UiTokens.Gold; var move = LabUI.Secondary(last.transform, "მაგიდის გადადგმა", () => { window.Close(); GlassMove.Open(); }, 60); LabUI.Size(move.gameObject, 60, 0, 1); }
            }
        }
        private static bool[] Makes() { var can = new bool[GlassTable.Recipes]; for (int i = 1; i < can.Length; i++) can[i] = Lab.CanMake((Recipe)i); return can; }
        /// <summary>What can be made now that could not before.</summary>
        private static string News(bool[] before) { for (int i = 1; i < before.Length; i++) if (!before[i] && Lab.CanMake((Recipe)i)) return "ახლა შეგიძლია გააკეთო: " + GlassGuide.Name((Recipe)i) + "!"; return null; }
        private static void Paid() { GameSaveManager.Instance.Commit(); AudioManager.Instance?.Coin(); if (!Data.effectsOff) AmbientAudio.Instance?.Sparkle(); LabGame.Instance.HUD?.Refresh(); }
    }
}
