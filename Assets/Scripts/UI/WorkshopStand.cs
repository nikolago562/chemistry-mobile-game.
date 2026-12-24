using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Table = ChemistryGame.Workshop.Table;

namespace ChemistryGame
{
    /// <summary>The testing stand up close: two tubes in the player's plaster holder. Each part goes into the tube it is let go over, and the colours are compared side by side.</summary>
    public sealed partial class WorkshopTable
    {
        private static readonly Vector2 JarAt = new Vector2(300, -90);
        private static float TubeX(int side) => side == 0 ? -170 : 50;
        private const float BubbleSeconds = 1.6f;
        private readonly Image[] fill = new Image[2], haze = new Image[2];
        private readonly Image[][] tubeBubbles = new Image[2][];
        private readonly float[] bubbled = { -99, -99 };
        private Image standJar, plate;
        private float plateUntil;

        private static readonly (string head, string why)[] FindingWords =
        {
            ("ერთი გაზი, ორი პასუხი!", "კირიანი წყალი გათეთრდა, უბრალო წყალი კი არა."),
            ("ერთი წვენი, ორი ფერი!", "მჟავე ძმარში წითლდება, კირიან წყალში მწვანდება."),
            ("გაზიანი წყალი მჟავეა!", "გაზი წყალში გაიხსნა და წვენმა ფერი იცვალა."),
            ("თეთრი ისევ გაქრა!", "მეტმა გაზმა ცარცი გახსნა. ასე ჩნდება მღვიმეებიც."),
            ("მარილწყალმა ნაკლები გაზი დაიჭირა", "ფერი ნაკლებად შეიცვალა, ვიდრე სუფთა წყალში."),
        };

        /// <summary>The colour of a tube, clear when it is empty.</summary>
        public static Color32 Look(Table table, int side)
        {
            var tube = side == 0 ? table.left : table.right; var mix = side == 0 ? table.top : table.mix;
            bool white = tube.what == Workshop.Limewater && tube.gas == 1;
            if (tube.what == 0) return new Color32(0, 0, 0, 0);
            if (!tube.dye) return white ? new Color32(244, 246, 242, 255) : tube.what == Workshop.Vinegar ? Vinegar : Water;
            if (white) return new Color32(210, 214, 238, 255);
            if (tube.what == Workshop.Vinegar) return new Color32(226, 72, 92, 255);
            if (tube.what == Workshop.Limewater) return tube.gas == 0 ? new Color32(92, 184, 108, 255) : new Color32(128, 128, 214, 255);
            return tube.gas == 0 ? new Color32(136, 92, 196, 255) : Workshop.Salty(mix) ? new Color32(172, 92, 188, 255) : new Color32(220, 98, 168, 255);
        }

        private void BuildStand()
        {
            for (int i = 0; i < 2; i++)
            {
                float x = TubeX(i);
                Box("სინჯარა", new Vector2(x, -30), new Vector2(92, 276), Ink); Box("სინჯარა", new Vector2(x, -30), new Vector2(80, 264), new Color32(70, 108, 116, 255));
                fill[i] = Box("სითხე", new Vector2(x, -162), new Vector2(80, 0), Water); fill[i].rectTransform.pivot = new Vector2(0.5f, 0);
                haze[i] = Box("ნალექი", new Vector2(x, -110), new Vector2(80, 26), Color.white);
                tubeBubbles[i] = Boxes(7, "ბუშტი", Vector2.one * 12, new Color(1, 1, 1, 0.85f), Round);
                Box("ბზინვა", new Vector2(x - 28, -20), new Vector2(6, 200), new Color(1, 1, 1, 0.5f));
            }
            var middle = new Vector2((TubeX(0) + TubeX(1)) / 2, -148); // the player's own cast
            Box("თაბაშირის სადგამი", middle, new Vector2(400, 74), Ink); Box("თაბაშირის სადგამი", middle, new Vector2(388, 62), Plaster); Box("ბზინვა", middle + new Vector2(0, 25), new Vector2(388, 10), Color.white);
            standJar = Box("გაზის ქილა", JarAt, new Vector2(108, 156), Color.white, JarSprite);
            plate = Box("ფირფიტა", middle + new Vector2(0, 130), new Vector2(100, 122), Color.white, PlaqueSprite(-1)); plate.enabled = false;
        }

        private void DrawStand(float t)
        {
            SaltBench.Set(level, 0); standJar.color = new Color(1, 1, 1, Shop.doses > 0 ? 1 : 0.25f); plate.enabled = Time.unscaledTime < plateUntil;
            for (int i = 0; i < 2; i++)
            {
                var tube = i == 0 ? table.left : table.right; var look = (Color)Look(table, i); float since = Time.unscaledTime - bubbled[i], turn = Mathf.Clamp01(Time.unscaledDeltaTime * 3);
                bool full = tube.what != 0; var rect = fill[i].rectTransform; rect.sizeDelta = new Vector2(80, Mathf.MoveTowards(rect.sizeDelta.y, full ? 190 : 0, Time.unscaledDeltaTime * 500));
                if (full && since > 0.5f) fill[i].color = rect.sizeDelta.y < 100 ? look : Color.Lerp(fill[i].color, look, turn);
                haze[i].enabled = tube.what == Workshop.Limewater && tube.gas == 1 && since > 1; // the white settles
                for (int k = 0; k < tubeBubbles[i].Length; k++) { var bubble = tubeBubbles[i][k]; bubble.enabled = since < BubbleSeconds; bubble.rectTransform.anchoredPosition = new Vector2(TubeX(i) + (k * 37 % 100 / 100f - 0.5f) * 56, -150 + Mathf.Repeat(t * 0.9f + k * 0.29f, 1) * 170); }
            }
        }

        private bool OverTubes(Vector2 at)
        {
            aim = Mathf.Abs(at.x - TubeX(0)) < Mathf.Abs(at.x - TubeX(1)) ? 0 : 1;
            return Mathf.Abs(at.x - TubeX(aim)) < 120;
        }
        /// <summary>For a tap: an empty tube from the left; gas goes where there is less of it.</summary>
        private int Pick(bool gas) => aim >= 0 ? aim : gas ? table.right.what != 0 && (table.left.what == 0 || table.right.gas < table.left.gas) ? 1 : 0 : table.left.what == 0 ? 0 : 1;
        /// <summary>One move over a given tube, for the checks.</summary>
        public bool Do(string what, int side) { aim = side; bool done = Do(what); aim = -1; return done; }

        private bool DoStand(string what)
        {
            int side = Pick(what == "bubble"); bool done;
            switch (what)
            {
                case "plain": done = Shop.FillTube(table, side, Workshop.Liquid); if (done) Splash(); break;
                case "own": done = Shop.FillTube(table, side, Workshop.Liquid, true); if (done) Splash(); break;
                case "limewater": done = Shop.FillTube(table, side, Workshop.Limewater); if (done) Splash(); break;
                case "sour": done = Shop.FillTube(table, side, Workshop.Vinegar); if (done) Splash(); break;
                case "dye": done = Shop.Dye(table); if (done && Audible) AmbientAudio.Instance?.Drop(1.3f); break;
                case "bubble": done = Shop.Bubble(table, side); if (done) { bubbled[side] = Time.unscaledTime; hold = 0; if (Audible) AmbientAudio.Instance?.Drop(0.8f); } break;
                case "load": done = Shop.LoadJar(); if (done) Seat(1); break;
                case "note":
                    int finding = Workshop.Finding(table); done = Shop.Note(table); if (!done) break;
                    GameSaveManager.Instance.Data.chemCoins += Workshop.NotePay; plate.sprite = PlaqueSprite(finding); plateUntil = Time.unscaledTime + 3; Juice.Bounce(plate.transform); Juice.Sparkle((RectTransform)plate.transform, 12); if (Audible) AmbientAudio.Instance?.Sparkle();
                    Say("ცდა აღბეჭდილია: +" + Workshop.NotePay + " ქიმქოინი", "გაზის ოთახის კედელზე კიდია."); break;
                default: done = false; break;
            }
            return done;
        }

        private void TrayStand(List<string> now)
        {
            int finding = Workshop.Finding(table); bool space = table.left.what == 0 || table.right.what == 0, any = table.left.what != 0 || table.right.what != 0;
            if (finding >= 0 && Shop.plates > 0 && (Shop.notes & 1 << finding) == 0) now.Add("note");
            if (space) { now.Add("limewater"); now.Add("plain"); now.Add("sour"); if (Shop.flask.water >= Workshop.TubeGrams - 0.01f && Shop.flask.sand < 0.01f) now.Add("own"); }
            if (any && (table.left.what != 0 && !table.left.dye || table.right.what != 0 && !table.right.dye)) now.Add("dye");
            if (any && Shop.doses > 0 && (table.left.what != 0 && table.left.gas < 2 || table.right.what != 0 && table.right.gas < 2)) now.Add("bubble");
            if (Shop.doses == 0 && Shop.jars > 0) now.Add("load");
        }

        private void PutStand(string id)
        {
            var (name, sprite) = id switch
            {
                "limewater" => ("კირიანი წყალი", SaltLineArt.Carried(7, false)), "plain" => ("სუფთა წყალი", SaltLineArt.Carried(5, false)), "sour" => ("ძმარი", VinegarSprite), "own" => ("ჩემი კოლბიდან", SaltLineArt.Carried(6, false)),
                "dye" => ("კომბოსტოს წვენი", DyeSprite), "bubble" => ("გაზი: " + Shop.doses, BubbleSprite), "load" => ("ახალი ქილა", JarSprite), _ => ("აღბეჭდვა", PlaqueSprite(Workshop.Finding(table))),
            };
            Put(id, name, sprite, Color.white);
        }

        private void WordsStand()
        {
            Workshop.Tube a = table.left, b = table.right; int finding = Workshop.Finding(table), differ = Workshop.Differences(table);
            if (a.what == 0 && b.what == 0) Show("ორი ცარიელი სინჯარა", "ორივეში რამე ჩაასხი და ერთი რამ შეცვალე.", false);
            else if (a.what == 0 || b.what == 0) Show("მეორე სინჯარაც შეავსე", "შედარებას ორი სჭირდება.", false);
            else if (finding >= 0) Show(FindingWords[finding].head, FindingWords[finding].why + ((Shop.notes & 1 << finding) != 0 ? "" : Shop.plates > 0 ? " აღბეჭდე!" : " შესანახად თაბაშირის ფირფიტა გჭირდება."), false);
            else if (differ == 0) Show("ორივე ერთნაირია", Shop.doses > 0 ? "ერთ სინჯარაში რამე შეცვალე: გაზი გაატარე, ან სხვა სითხით დაიწყე." : "გაზი გათავდა. ახალი ქილა გაზის მაგიდიდან მოიტანე.", false);
            else if (differ > 1) Show("ბევრი რამ განსხვავდება", "ვერ გაიგებ, რომელმა იმოქმედა. მხოლოდ ერთი შეცვალე.", true);
            else if (a.gas == 0 && b.gas == 0) Show("ჯერ განსხვავება არ ჩანს", a.dye ? "ორივეში გაზი გაატარე." : "გაზი გაატარე ან კომბოსტოს წვენი დააწვეთე.", false);
            else Show("შეადარე ფერები", a.dye || b.dye ? "სხვა სითხე ან სხვა რაოდენობის გაზი სცადე." : "კომბოსტოს წვენი უხილავსაც აჩვენებს.", false);
        }

        private (string id, string words, RectTransform source, RectTransform target) LeadStand()
        {
            Workshop.Tube a = table.left, b = table.right; RectTransform At(int side) => fill[side].rectTransform;
            if (Shop.Next == Workshop.Hint.Plate) return Workshop.Finding(table) >= 0 && Shop.plates > 0 ? ("note", "ეს ცდა ფირფიტაზე აღბეჭდე!", null, (RectTransform)plate.transform) : default;
            if (a.what == 0) return ("limewater", "მარცხნივ კირიანი წყალი ჩაასხი.", null, At(0));
            if (b.what == 0) return ("plain", "მარჯვნივ სუფთა წყალი ჩაასხი.", null, At(1));
            if (Shop.doses == 0) return Shop.jars > 0 ? ("load", "ახალი ქილა დადგი.", null, standJar.rectTransform) : default;
            if (a.gas == 0) return ("bubble", "გაზი მარცხენაში გაატარე...", null, At(0));
            return b.gas == 0 ? ("bubble", "...და მარჯვენაშიც. რა შეიცვლება?", null, At(1)) : default;
        }

        // ------------------------------------------------------------ pictures

        private static Sprite DyeSprite => DecorArt.Paint("shop_dye", 22, 34, p => { p.Box(3, 0, 18, 18, new Color32(136, 92, 196, 255), Ink); p.Fill(5, 3, 5, 14, Color.white); p.Box(7, 18, 14, 24, new Color32(196, 228, 224, 255), Ink); p.Box(6, 24, 15, 32, new Color32(214, 92, 72, 255), Ink); });
        private static Sprite BubbleSprite => DecorArt.Paint("shop_bubbles", 28, 28, p => { foreach (var (x, y, r) in new[] { (9f, 8f, 7f), (20f, 13f, 5.5f), (11f, 21f, 4.5f) }) { p.Disc(x, y, r, Ink); p.Disc(x, y, r - 1.3f, new Color32(206, 232, 240, 255)); p.Dot((int)x - 2, (int)y + 2, Color.white); } });
        /// <summary>A plaster plate: blank, or with the two tubes of a finding.</summary>
        internal static Sprite PlaqueSprite(int finding) => DecorArt.Paint("shop_plaque_" + finding, 18, 22, p =>
        {
            p.Box(0, 0, 17, 21, Plaster, Ink); p.Fill(1, 19, 16, 20, Color.white); if (finding < 0) return;
            var (left, right) = finding switch
            {
                0 => (new Color32(255, 255, 255, 255), new Color32(120, 196, 226, 255)), 1 => (new Color32(92, 184, 108, 255), new Color32(226, 72, 92, 255)), 2 => (new Color32(136, 92, 196, 255), new Color32(220, 98, 168, 255)),
                3 => (new Color32(120, 196, 226, 255), new Color32(255, 255, 255, 255)), _ => (new Color32(220, 98, 168, 255), new Color32(172, 92, 188, 255)),
            };
            p.Box(3, 3, 7, 17, left, Ink); p.Box(10, 3, 14, 17, right, Ink);
        }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));
    }
}
