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
        public const string Table = "მეორე მაგიდა";

        private static string Use(Piece piece) => piece switch { Piece.Jar => "აირს დაიჭერს", Piece.Dish => "აქ კრისტალი იზრდება", Piece.Filter => "ქვიშას გააჩერებს", Piece.Beaker => "კიდევ ერთი ჭიქა", Piece.Flask => "კიდევ ერთი კოლბა", Piece.Burner => "ორი ალი ერთად", _ => "მეორე მაგიდისთვის" };

        public static readonly Stuff[] Sacks = { Stuff.Cabbage, Stuff.Soda, Stuff.Lime, Stuff.Copper };
        public const string Other = "მასალები და უკეთესი ჭურჭელი", First = "ჭურჭელი";
        public static string Name(Upgrade what) => what switch { Upgrade.Filter => "დიდი ფილტრი", Upgrade.Burner => "მშვიდი სანთურა", Upgrade.Cooler => "ცივი გამაციებელი", _ => "დიდი ყუთი" };
        private static string Use(Upgrade what) => what switch { Upgrade.Filter => "ჩქარა წურავს", Upgrade.Burner => "ძლიერ ალსაც უძლებს", Upgrade.Cooler => "წყალს ჩქარა აგროვებს", _ => "+3 ნივთი ეტევა" };
        /// <summary>What a sack is for; only once the book has it.</summary>
        private static string Use(Stuff what) { for (var one = Recipe.Crystals; one <= Recipe.Tower; one++) if (Lab.Knows(one) && Array.IndexOf(GlassLab.Stuffs(one), what) >= 0) return GlassGuide.Name(one); return "ჯერ წიგნში არ არის"; }
        private static bool Useful(Stuff what) { for (var one = Recipe.Crystals; one <= Recipe.Tower; one++) if (Lab.Knows(one) && Array.IndexOf(GlassLab.Stuffs(one), what) >= 0) return true; return false; }

        public static void Open(Stuff wanted) => Open(Piece.None, null, 1, wanted);
        /// <param name="wanted">The card to point at, when a recipe asks for it.</param>
        public static void Open(Piece wanted = Piece.None, string say = null, int page = 0, Stuff sack = Stuff.Brine)
        {
            var window = LabUI.Window("კატალოგი", 1120, 690); var body = window.Body;
            void Again(string words) { window.Close(); Open(Piece.None, words, page); }
            var top = LabUI.Text(body, say ?? "შენ გაქვს " + Data.chemCoins + " ქიმქოინი", UiTokens.Body, UiTokens.Ink); top.name = "კატალოგის სიტყვა"; top.alignment = TextAlignmentOptions.Center; top.fontStyle = FontStyles.Bold; LabUI.Size(top.gameObject, 36);
            HorizontalLayoutGroup row = null; int n = 0;
            void Card(string name, string use, Sprite art, int price, int has, int most, bool open, Action buy, bool glow)
            {
                if (n++ % 4 == 0) { row = LabUI.Row(body, "ჭურჭელი", 14); row.childForceExpandWidth = true; LabUI.Size(row.gameObject, 192); }
                bool full = has >= most, can = !full && open && Data.chemCoins >= price;
                var card = LabUI.Button(row.transform, "", () =>
                {
                    if (full) { top.text = has > 0 ? name + " უკვე გაქვს." : name + " ჯერ არ გჭირდება."; return; } if (!open) { top.text = page == 0 ? "ამას მეორე მაგიდა სჭირდება." : name + " ჯერ არ გჭირდება: რეცეპტი წიგნში არ არის."; return; }
                    if (Data.chemCoins < price) { top.text = name + ": კიდევ " + (price - Data.chemCoins) + " ქიმქოინი გაკლია."; return; } buy();
                }, 192); card.name = name; LabUI.Size(card.gameObject, 192, 0, 1); card.GetComponent<Image>().color = full ? UiTokens.Sage : glow ? UiTokens.Gold : UiTokens.Paper;
                float k = Mathf.Min(110 / art.rect.width, 78 / art.rect.height); var picture = ReactionWorkbench.Rect(card.transform, "სურათი", new Vector2(0, 46), art.rect.size * k, new Color(1, 1, 1, can || full ? 1 : 0.55f), art); picture.raycastTarget = false;
                var text = card.GetComponentInChildren<TMP_Text>(); text.color = UiTokens.Ink; text.alignment = TextAlignmentOptions.Bottom; text.richText = true; text.enableAutoSizing = true; text.fontSizeMin = 14; text.fontSizeMax = 23; text.textWrappingMode = TextWrappingModes.Normal; text.rectTransform.offsetMin = new Vector2(8, 14); text.rectTransform.offsetMax = new Vector2(-8, -102); text.lineSpacing = -14;
                text.text = "<b>" + name + "</b>\n<size=78%>" + use + "</size>\n<b>" + (full ? "გაქვს" : price + " ქიმქოინი") + "</b>";
                if (has > 0 && !full) { var badge = SaltBench.Label((page == 0 ? "გაქვს " : "დონე ") + has, new Vector2(0, 80), 17, (RectTransform)card.transform); badge.color = UiTokens.Ink; badge.rectTransform.sizeDelta = new Vector2(120, 24); picture.rectTransform.anchoredPosition = new Vector2(0, 28); }
            }
            if (page == 1)
            {
                foreach (var what in Sacks)
                {
                    var one = what; Card(GlassGuide.Name(one), Use(one), GlassArt.Bottle(one), GlassLab.Price(one), Lab.Has(one) ? 1 : 0, 1, Useful(one), () =>
                    {
                        var before = Makes(); if (!Lab.Buy(one, ref Data.chemCoins)) return; Paid(); Again(News(before) ?? GlassGuide.Name(one) + " უკვე შენს თაროზეა და აღარ გამოილევა.");
                    }, one == sack);
                }
                foreach (Upgrade what in new[] { Upgrade.Filter, Upgrade.Burner, Upgrade.Cooler, Upgrade.Box })
                {
                    var one = what; bool has = what switch { Upgrade.Filter => Lab.Has(Piece.Filter), Upgrade.Burner => Lab.Has(Piece.Burner), Upgrade.Cooler => Lab.Has(Piece.Cooler), _ => true };
                    Card(Name(one), Use(one), GlassArt.Better(one), Lab.Price(one), Lab.Grade(one), GlassLab.Grades, true, () => { if (!has) { top.text = "ჯერ უბრალო იყიდე."; return; } if (!Lab.Buy(one, ref Data.chemCoins)) return; Paid(); Again(Name(one) + ": დონე " + Lab.Grade(one) + "! დარჩა " + Data.chemCoins + " ქიმქოინი."); }, false);
                }
                Foot(); return;
            }
            foreach (var piece in Wares)
            {
                var one = piece; int has = Lab.owned[(int)one], most = Mathf.Max(1, Lab.Most(one)); // what only a second table can use waits for it
                Card(GlassGuide.Name(one), Use(one), GlassArt.Sprite(one), GlassLab.Price(one), has, one == Piece.Cooler ? 2 : most, one != Piece.Cooler || Lab.stands.Count > 1, () =>
                {
                    var before = Makes(); if (!Lab.Buy(one, ref Data.chemCoins)) return; Paid();
                    Again(News(before) ?? GlassGuide.Name(one) + " უკვე შენს თაროზეა. დარჩა " + Data.chemCoins + " ქიმქოინი.");
                }, one == wanted);
            }
            Card(Table, "ორი ცდა ერთად", GlassArt.Small, GlassLab.TablePrice, Lab.stands.Count - 1, GlassLab.MaxTables - 1, true, () =>
            {
                if (!Lab.BuyTable(ref Data.chemCoins)) { top.text = "ჯერ ადგილი გაათავისუფლე: მაგიდა გადადგი."; return; } Paid(); window.Close(); GlassBench.Shut(); GlassRoom.Instance?.Tables(); GlassMove.Open();
            }, false);
            Foot();
            void Foot()
            {
                var last = LabUI.Row(body, "გვერდები", 14); last.childForceExpandWidth = true; LabUI.Size(last.gameObject, 60);
                var turn = LabUI.Secondary(last.transform, page == 0 ? Other + " →" : "← " + First, () => { window.Close(); Open(Piece.None, null, 1 - page); }, 60); turn.name = page == 0 ? Other : First; LabUI.Size(turn.gameObject, 60, 0, 1);
                if (page == 0 && Lab.WishedStuff() != Stuff.Brine && Data.chemCoins >= GlassLab.Price(Lab.WishedStuff())) turn.GetComponent<Image>().color = UiTokens.Gold;
                if (GlassBench.Current == null && GlassRoom.Inside) { var move = LabUI.Secondary(last.transform, "მაგიდის გადადგმა", () => { window.Close(); GlassMove.Open(); }, 60); LabUI.Size(move.gameObject, 60, 0, 1); }
            }
        }
        private static bool[] Makes() { var can = new bool[GlassTable.Recipes]; for (int i = 1; i < can.Length; i++) can[i] = Lab.CanMake((Recipe)i); return can; }
        /// <summary>What can be made now that could not before.</summary>
        private static string News(bool[] before) { for (int i = 1; i < before.Length; i++) if (!before[i] && Lab.CanMake((Recipe)i)) return "ახლა შეგიძლია გააკეთო: " + GlassGuide.Name((Recipe)i) + "!"; return null; }
        private static void Paid() { GameSaveManager.Instance.Commit(); AudioManager.Instance?.Coin(); if (!Data.effectsOff) AmbientAudio.Instance?.Sparkle(); LabGame.Instance.HUD?.Refresh(); }
    }
}
