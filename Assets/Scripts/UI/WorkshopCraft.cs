using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Cast = ChemistryGame.Workshop.Cast;
using Kind = ChemistryGame.Workshop.Kind;

namespace ChemistryGame
{
    /// <summary>The two benches with a room of their own: plaster is stirred, poured and taken out of its form; vinegar is let onto chalk and the gas caught under water.</summary>
    public sealed partial class WorkshopTable
    {
        private static readonly Vector2 FormAt = new Vector2(345, -118), ChalkAt = new Vector2(-190, -100), FunnelAt = new Vector2(-190, 172), CellAt = new Vector2(390, 60);
        private static readonly Color32 Plaster = new Color32(236, 232, 218, 255), WetPlaster = new Color32(196, 194, 186, 255), Vinegar = new Color32(232, 214, 140, 255);
        private const float TestSeconds = 6;

        private bool Craft => table.kind == Kind.Mold || table.kind == Kind.Reactor || Bare;
        /// <summary>Nothing of the usual vessel, dial and flask: these close-ups draw their own.</summary>
        private bool Bare => Sided || leak || table.kind == Kind.Switch || table.kind == Kind.Hub;
        private Vector2 DialAt => table.kind == Kind.Mold ? new Vector2(150, -112) : new Vector2(-190, 48);
        private Image form, piece, rod, chalk, funnel, jarWater, jarGas, wick, lime;
        private Image[] fizz, rising, foam, afloat;
        private Image tank;
        private float spoon, pieceUntil, snuffed = -99, clouded = -99, floated = -99;

        private void BuildCraft()
        {
            if (leak) { BuildLeak(); return; }
            if (table.kind == Kind.Switch) { BuildSwitch(); return; }
            if (table.kind == Kind.Hub) { BuildHub(); return; }
            if (table.kind == Kind.Stand) { BuildStand(); return; }
            if (table.kind == Kind.Strips) { BuildStrips(); return; }
            if (table.kind == Kind.Mold)
            {
                rod = Box("კოვზი", new Vector2(Middle, Bottom + 20), new Vector2(14, 170), new Color32(206, 156, 96, 255)); rod.rectTransform.pivot = new Vector2(0.5f, 0); rod.transform.SetSiblingIndex(vessel.GetSiblingIndex());
                form = Box("ფორმა", FormAt, new Vector2(216, 132), Color.white, FormSprite(0, 0));
                piece = Box("ნამუშევარი", FormAt + new Vector2(0, 130), new Vector2(120, 96), Color.white, HolderSprite); piece.enabled = false;
                return;
            }
            // The flask with its funnel, and the bent tube that ends under the jar.
            Box("ცარცის კოლბა", ChalkAt + new Vector2(0, -12), new Vector2(140, 140), Color.white, FlaskSprite);
            chalk = Box("ცარცი", ChalkAt + new Vector2(0, -68), new Vector2(76, 12), RoomArt.Cream);
            foam = Boxes(22, "ქაფი", Vector2.one * 30, new Color32(255, 250, 232, 255), Round);
            fizz = Boxes(8, "ბუშტი", Vector2.one * 10, new Color(1, 1, 1, 0.85f), Round);
            Box("ღერო", new Vector2(-190, 96), new Vector2(14, 160), Ink); Box("ძაბრი", FunnelAt, new Vector2(96, 72), Ink); Box("ძაბრი", FunnelAt, new Vector2(86, 62), new Color32(196, 228, 224, 255));
            funnel = Box("ძმარი", FunnelAt - new Vector2(0, 31), new Vector2(86, 10), Vinegar); funnel.rectTransform.pivot = new Vector2(0.5f, 0);
            foreach (var (from, to) in new[] { (new Vector2(-166, -66), new Vector2(-62, -66)), (new Vector2(-66, -62), new Vector2(-66, -20)), (new Vector2(-70, -20), new Vector2(-6, -20)), (new Vector2(-10, -16), new Vector2(-10, -160)), (new Vector2(-14, -160), new Vector2(72, -160)) }) { SaltBench.Segment(board, from, to, 14, Ink); SaltBench.Segment(board, from, to, 7, Copper); }
            var at = new Vector2(Middle + 20, Floor + 104);
            Box("ქილა", at, new Vector2(96, 186), Ink); jarGas = Box("გაზი", at, new Vector2(84, 174), new Color32(206, 222, 214, 255)); jarWater = Box("ქილის წყალი", at - new Vector2(0, 87), new Vector2(84, 10), Water); jarWater.rectTransform.pivot = new Vector2(0.5f, 0); Box("ბზინვა", at + new Vector2(-30, 10), new Vector2(6, 130), new Color(1, 1, 1, 0.6f));
            rising = Boxes(6, "ბუშტი", Vector2.one * 12, Color.white, Round);
            // The test cell: a candle and a glass of limewater.
            Box("თარო", CellAt + new Vector2(0, -58), new Vector2(210, 14), new Color32(134, 88, 54, 255));
            Box("სანთელი", CellAt + new Vector2(-50, -30), new Vector2(26, 44), RoomArt.Cream); wick = Box("ალი", CellAt + new Vector2(-50, -8), new Vector2(30, 42), Color.white, FlameSprite); wick.rectTransform.pivot = new Vector2(0.5f, 0);
            Box("კირიანი წყალი", CellAt + new Vector2(48, -18), new Vector2(66, 70), Ink); Box("კირიანი წყალი", CellAt + new Vector2(48, -18), new Vector2(56, 62), new Color32(196, 228, 224, 255)); lime = Box("კირიანი წყალი", CellAt + new Vector2(48, -26), new Vector2(56, 44), Water);
            // The glass tank from the exhibition: it stands before the test cell while bubbles float in it.
            tank = Box("მინის აუზი", CellAt + new Vector2(0, 6), new Vector2(220, 136), Color.white, TankSprite); afloat = Boxes(4, "საპნის ბუშტი", Vector2.one * 40, Color.white, BubbleBench.BubbleSprite);
        }

        private void DrawCraft(float t)
        {
            if (leak) { DrawLeak(t); return; }
            if (table.kind == Kind.Switch) { DrawSwitch(t); return; }
            if (table.kind == Kind.Hub) { DrawHub(t); return; }
            if (table.kind == Kind.Stand) { DrawStand(t); return; }
            if (table.kind == Kind.Strips) { DrawStrips(); return; }
            if (table.kind == Kind.Mold)
            {
                float water = table.mix.water, powder = table.powder;
                SaltBench.Set(level, Mathf.Clamp01((water + powder * 0.4f) / 200) * (Size.y - 14));
                if (powder > 0) level.color = water > 0 ? Color.Lerp(new Color32(168, 206, 214, 255), Plaster, Mathf.Clamp01(powder / water / 2)) : Plaster;
                rod.rectTransform.localRotation = Quaternion.Euler(0, 0, -24 * Mathf.Sin(spoon * Mathf.Deg2Rad));
                form.sprite = FormSprite(table.shape, !table.cast ? 0 : table.hard < 1 ? 1 : 2);
                bool fresh = Time.unscaledTime < pieceUntil; piece.enabled = fresh || table.made > 0; if (!fresh) piece.sprite = OutletSprite; // it lies there until it is picked up
                return;
            }
            bool full = table.gas >= Workshop.JarSize - 0.5f, bath = table.mix.water >= Workshop.Bath;
            chalk.enabled = table.powder > 0; chalk.rectTransform.sizeDelta = new Vector2(44 + 14 * Mathf.Min(3, table.powder), 6 + 6 * table.powder);
            funnel.rectTransform.sizeDelta = new Vector2(86, 62 * table.acid / Workshop.MostAcid);
            for (int i = 0; i < foam.Length; i++)
            {   // it climbs the neck, then runs down both sides
                bool over = i >= 14; foam[i].enabled = over ? table.foam >= 1 : i < table.foam * 14; if (!foam[i].enabled) continue;
                float up = i / 14f, side = i % 2 == 0 ? -1 : 1, slide = over ? Mathf.Repeat(t * 0.5f + i * 0.13f, 1) : 0;
                foam[i].rectTransform.anchoredPosition = ChalkAt + (over ? new Vector2(side * (26 + 42 * slide), 56 - 120 * slide) : new Vector2(side * Mathf.Lerp(30, 9, up), -62 + 124 * up));
            }
            for (int i = 0; i < fizz.Length; i++) { fizz[i].enabled = table.fizzing; fizz[i].rectTransform.anchoredPosition = ChalkAt + new Vector2((i * 37 % 100 / 100f - 0.5f) * 70, -60 + Mathf.Repeat(t * (0.6f + table.open) + i * 0.29f, 1) * 50); }
            for (int i = 0; i < rising.Length; i++) { rising[i].enabled = table.fizzing && bath && table.foam < 1; rising[i].rectTransform.anchoredPosition = new Vector2(Middle + 10 + i * 13 % 30, -158 + Mathf.Repeat(t * (0.4f + table.open) + i * 0.37f, 1) * 150 * Mathf.Max(0.15f, 1 - table.gas / Workshop.JarSize)); }
            jarWater.enabled = bath && !full; jarWater.rectTransform.sizeDelta = new Vector2(84, 174 * (1 - table.gas / Workshop.JarSize));
            wick.enabled = Time.unscaledTime > snuffed + TestSeconds; wick.rectTransform.sizeDelta = new Vector2(30, 42 + (Juice.Calm ? 0 : 3 * Mathf.Sin(t * 13)));
            lime.color = Color.Lerp(Water, new Color32(246, 248, 244, 255), Time.unscaledTime < clouded + TestSeconds ? Mathf.Clamp01(Time.unscaledTime - clouded) : 0);
            float since = Time.unscaledTime - floated; tank.enabled = since < TestSeconds;
            for (int i = 0; i < afloat.Length; i++)
            {   // they fall in from above and stop on the gas, short of the bottom
                afloat[i].enabled = tank.enabled && since > i * 0.3f; float fall = Mathf.Clamp01((since - i * 0.3f) / 0.9f), rock = Juice.Calm ? 0 : 5 * Mathf.Sin(t * 2.2f + i * 1.7f);
                afloat[i].rectTransform.anchoredPosition = CellAt + new Vector2(-72 + i * 48, Mathf.Lerp(130, 8, fall * (2 - fall)) + rock * fall);
            }
        }

        /// <summary>The finger goes round, and so does the spoon.</summary>
        public void StirTo(float angle)
        {
            if (table.powder <= 0 || table.mix.water <= 0) return;
            float by = Mathf.DeltaAngle(spoon, angle), was = table.stirred; if (Mathf.Abs(by) > 90) { spoon = angle; return; } // a new touch, not a turn
            spoon = angle; Shop.Stir(table, Mathf.Abs(by) / 360);
            if (was < 1 && table.stirred >= 1) { Seat(1.4f); Juice.Sparkle(vessel, 6); GameSaveManager.Instance.Commit(); }
        }

        private bool DoCraft(string what)
        {
            if (leak) return DoLeak(what);
            if (what == "flip") { if (!Shop.Flip(table)) return false; Seat(1.2f); Juice.Bounce(lever); return true; }
            if (table.kind == Kind.Hub) return DoHub(what);
            if (table.kind == Kind.Stand) return DoStand(what);
            if (table.kind == Kind.Strips) return DoStrips(what);
            bool done = false;
            switch (what)
            {
                case "holder": done = Shop.FitHolder(table); if (done) { Say("შენი სადგამი დგას!", "ახლა ავზს ორი ბოთლი მეტი ეტევა."); Win(); } break;
                case "powder": done = Shop.AddPowder(table); if (done) Seat(0.6f); break;
                case "chalk": done = Shop.AddPowder(table); if (done) Seat(1.1f); break;
                case "pick": done = Shop.PickUp(table); if (done) { pieceUntil = 0; Seat(0.9f); bool free = System.Array.IndexOf(Shop.slots, Workshop.Item.Outlet) >= 0; Say("გასასვლელი შენთანაა", free ? "სწრაფ უჯრაში დევს. აირჩიე და გამანაწილებელთან მიიტანე." : "უჯრები სავსეა, ამიტომ ჩანთაში დევს."); if (slots != null && free) Juice.Bounce(slots.Slot(System.Array.IndexOf(Shop.slots, Workshop.Item.Outlet))); } break;
                case "form0" or "form1" or "form2" or "form3" or "form4": done = Shop.ChangeForm(table, what[4] - '0'); if (done) { Seat(1); Juice.Bounce(form.transform); } break;
                case "pour": done = Shop.PourForm(table); if (done) { Say("ფორმა სავსეა", "თაბაშირი წყალს იერთებს და ცოტა თბება კიდეც."); Splash(); } break;
                case "release":
                    var cast = Shop.Release(table); done = cast != Cast.None; if (!done) break;
                    pieceUntil = Time.unscaledTime + 4; piece.sprite = cast != Cast.Good ? BrokenSprite : ShapeSprite(table.shape); Juice.Bounce(piece.transform);
                    if (cast != Cast.Good) { if (Audible) AmbientAudio.Instance?.Clink(0.4f); hold = Time.unscaledTime + 4.5f; Show(cast switch { Cast.Early => "ჯერ რბილი იყო", Cast.Thin => "დაიფშვნა: წყალი ბევრი იყო", Cast.Thick => "კუთხეები აკლია: ძალიან სქელი იყო", _ => "შიგნით კოშტები დარჩა" }, cast switch { Cast.Early => "შემდეგ ჯერზე გამაგრებას დაელოდე.", Cast.Lumpy => "შემდეგ ჯერზე ბოლომდე მოურიე.", _ => "თავიდან აურიე: თაბაშირი ბევრია." }, true); break; }
                    if (table.shape == 0) Say("სადგამი გამოვიდა!", (Shop.found & Workshop.Fitted) == 0 ? "ნიმუშის ავზზე დადგი." : Shop.planter == Workshop.Asked ? "მასალების მაგიდაზე ზოლი ჩასვი." : "მეორე ავზზე, ან საცდელ სადგამად გამოგადგება.");
                    else if (table.shape == Workshop.OutletForm) Say("გასასვლელი გამოვიდა!", "მაგიდაზე დევს. აიღე და გამანაწილებელთან წაიღე.");
                    else if (table.shape == 3) Say("მილის ნაწილი მზადაა!", "გაზის მაგიდაზე ნახე, ჟონავს თუ არა.");
                    else if (table.shape == 2) Say(Shop.PerCast > 1 ? "ოთხი სუფთა ფირფიტა!" : "ორი სუფთა ფირფიტა!", "საცდელ სადგამზე ნანახს ზედ აღბეჭდავ.");
                    else Say("ვარსკვლავი მზადაა!", "გაყიდე: +" + Workshop.StarPay + " ქიმქოინი. ან ვინმეს აჩუქე.");
                    Juice.Sparkle((RectTransform)piece.transform, 12); if (Audible) AmbientAudio.Instance?.Sparkle(); break;
                case "star": { int paid = Shop.SellStar(); done = paid > 0; if (done) { GameSaveManager.Instance.Data.chemCoins += paid; Say("ვარსკვლავი გაიყიდა: +" + paid + " ქიმქოინი", "მაღაზიას კიდევ უნდა."); AudioManager.Instance?.Coin(); } break; }
                case "vinegar": done = Shop.AddAcid(table); if (done) Splash(); break;
                case "jar": done = Shop.TakeJar(table); if (done) { Say("ერთი ქილა გაზი", "თაროზე დევს. ნახე, რას შვება!"); Win(); } break;
                case "candle": done = Shop.Try(Workshop.Candle); if (done) { snuffed = Time.unscaledTime; Say("სანთელი ჩაქრა!", "ეს გაზი ჰაერზე მძიმეა: ალს დაეფარა და ჟანგბადი მოაშორა."); if (Audible) AmbientAudio.Instance?.Drop(0.6f); } break;
                case "float": done = Shop.HasPerk(Workshop.Tank) && Shop.Try(Workshop.Afloat); if (done) { floated = Time.unscaledTime; Say("ბუშტები ჰაერში გაჩერდა!", "აუზის ფსკერზე მძიმე გაზი წევს. ჰაერით სავსე ბუშტი მასზე ცურავს."); if (Audible) AmbientAudio.Instance?.Sparkle(); } break;
                case "lime": done = Shop.Try(Workshop.Lime); if (done) { clouded = Time.unscaledTime; Say("კირიანი წყალი გათეთრდა!", "გაზი კირს შეუერთდა და ისევ ცარცი გაჩნდა."); if (Audible) AmbientAudio.Instance?.Sparkle(); } break;
            }
            if (done && (what is "candle" or "lime" or "float")) hold = Time.unscaledTime + TestSeconds;
            return done;
        }

        private void TrayCraft(List<string> now)
        {
            if (leak) TrayLeak(now);
            else if (table.kind == Kind.Switch) now.Add("flip");
            else if (table.kind == Kind.Hub) { if (!table.third && Shop.Holding == Workshop.Item.Outlet) now.Add("outlet"); if (Shop.Holding == Workshop.Item.Gasket) now.Add("gasket"); }
            else if (table.kind == Kind.Source && Shop.holders > 0 && !table.holder) now.Insert(0, "holder");
            else if (table.kind == Kind.Stand) TrayStand(now);
            else if (table.kind == Kind.Strips) TrayStrips(now);
            else if (table.kind == Kind.Mold)
            {
                if (table.made > 0) now.Insert(0, "pick");
                if (Shop.stars > 0 && !table.cast && table.shape == 1) now.Insert(0, "star"); // before the forms, which can run off the tray
                if (table.cast) now.Insert(0, "release"); else if (Workshop.Enough(table)) now.Insert(0, "pour");
                if (table.powder + Workshop.Scoop <= Workshop.MostPlaster) now.Add("powder");
                if (!table.cast && Shop.HasForm(1)) for (int i = 0; i < Workshop.Forms; i++) if (Shop.HasForm(i)) now.Add("form" + i);
            }
            else if (table.kind == Kind.Reactor)
            {
                if (table.gas >= Workshop.JarSize - 0.5f && Shop.jars < Workshop.MostJars) now.Insert(0, "jar");
                if (table.powder + Workshop.ChalkScoop <= Workshop.MostChalk + 0.01f) now.Add("chalk");
                if (table.acid + Workshop.AcidPour <= Workshop.MostAcid + 0.01f) now.Add("vinegar");
                if (Shop.jars > 0) { if (Shop.HasPerk(Workshop.Tank)) now.Add("float"); now.Add("candle"); now.Add("lime"); }
            }
        }

        private static Sprite ShapeSprite(int shape) => shape == 0 ? HolderSprite : shape == 1 ? StarSprite : shape == 3 ? PartSprite : shape == Workshop.OutletForm ? OutletSprite : PlaqueSprite(-1);

        private void PutCraft(string id)
        {
            if (leak) { PutLeak(id); return; }
            if (table.kind == Kind.Stand) { PutStand(id); return; }
            if (table.kind == Kind.Strips) { PutStrips(id); return; }
            var (name, sprite) = id switch
            {
                "holder" => ("სადგამი", HolderSprite), "powder" => ("თაბაშირი", BagSprite), "pour" => ("ჩამოსხმა", FormSprite(table.shape, 1)), "release" => ("ფორმის გახსნა", FormSprite(table.shape, 2)),
                "form0" => ("სადგამი", ShapeSprite(0)), "form1" => ("ვარსკვლავი", ShapeSprite(1)), "form2" => ("ფირფიტები", ShapeSprite(2)), "form3" => ("მილის ნაწილი", ShapeSprite(3)), "form4" or "outlet" => ("გასასვლელი", OutletSprite), "gasket" => ("შუასადები", RubberOven.GasketSprite(Shop.gasket)), "pick" => ("აღება", OutletSprite), "flip" => ("გადართვა", SwitchSprite(1 - table.shape)), "chalk" => ("ცარცი", ChalkSprite), "vinegar" => ("ძმარი", VinegarSprite),
                "star" => ("გაყიდე" + (Shop.stars > 1 ? " ×" + Shop.stars : ""), StarSprite), "jar" => ("ქილის გადადგმა", JarSprite), "candle" => ("ქილა სანთელს", FlameSprite), "float" => ("ქილა აუზში", BubbleBench.BubbleSprite), _ => ("ქილა კირიან წყალს", JarSprite),
            };
            Put(id, name, sprite, Color.white);
            if (id == "form" + table.shape) tiles[id].GetComponent<Image>().color = UiTokens.Sage; // the one in place
        }

        private void WordsCraft()
        {
            if (leak) { WordsLeak(); return; }
            if (table.kind == Kind.Switch) { WordsSwitch(); return; }
            if (table.kind == Kind.Hub) { WordsHub(); return; }
            if (table.kind == Kind.Stand) { WordsStand(); return; }
            if (table.kind == Kind.Strips) { WordsStrips(); return; }
            float water = table.mix.water, powder = table.powder;
            if (table.kind == Kind.Mold)
            {
                float ratio = powder > 0 ? water / powder : 99;
                if (table.cast) { if (table.hard < 1) Show("მყარდება: " + Mathf.FloorToInt(table.hard * 100) + "%", table.pace > 1.2f ? "მარილიანი წყლით უფრო ჩქარა მყარდება." : "ფორმა ჯერ არ გახსნა.", false); else Show("გამაგრდა!", "ფორმა გახსენი.", false); }
                else if (water <= 0 && powder <= 0) Show("ჯამი ცარიელია", Shop.Hand.water > 0 ? "კოლბიდან წყალი ჩაასხი, მერე თაბაშირი დაამატე." : "წყალი სხვა მაგიდიდან კოლბით მოიტანე.", false);
                else if (water <= 0) Show("მშრალი თაბაშირი", "წყალი სჭირდება. კოლბით მოიტანე.", false);
                else if (powder <= 0) Show("ჯამში მხოლოდ წყალია", "თაბაშირი დაამატე.", false);
                else if (ratio > Workshop.Thin) Show("თხელია, რძესავით", "კიდევ თაბაშირი დაამატე.", true);
                else if (ratio < Workshop.Thick) Show("სქელია, ცომივით", "ცოტა წყალი დაამატე.", true);
                else if (!Workshop.Enough(table)) Show("ფორმას არ ეყოფა", "ცოტა წყალიც დაამატე და თაბაშირიც.", true);
                else Show("არაჟანივითაა. ზუსტად ასე!", table.stirred < 1 ? "ახლა სახელური წრეზე ატრიალე და მოურიე." : "ფორმაში ჩაასხი.", false);
                return;
            }
            string jar = "ქილაში " + Mathf.RoundToInt(table.gas) + " მლ";
            if (table.foam >= 1) Show("ქაფი გადმოდის!", "გაზი იკარგება. ონკანი შეასუსტე.", true);
            else if (table.gas >= Workshop.JarSize - 0.5f) Show("ქილა სავსეა გაზით!", Shop.jars < Workshop.MostJars ? "გადადგი და სცადე." : "თარო სავსეა. ჯერ ერთი ქილა სცადე.", false);
            else if (water < Workshop.Bath) Show("აბაზანაში წყალი ცოტაა", "ქილა წყალში უნდა იდგეს, თორემ გაზი გაიპარება. კოლბით მოიტანე.", true);
            else if (powder <= 0) Show(jar, "კოლბას ცარცი სჭირდება.", false);
            else if (table.acid <= 0) Show(jar, "ძაბრში ძმარი ჩაასხი.", false);
            else if (table.open <= 0) Show("ყველაფერი მზადაა", "ონკანი ნელა გახსენი.", false);
            else if (table.open > Workshop.Foams) Show("ქაფი იწევს!", "ასე ჩქარა გადმოვა. ონკანი ცოტა დახურე.", true);
            else Show("შიშინებს: " + jar, table.mix.salt / water > 0.1f ? "მარილწყალი გაზს თითქმის არ ხსნის: ქილა ჩქარა ივსება." : "წყალი გაზის ნაწილს ხსნის. მარილწყალი ნაკლებს წაიღებდა.", false);
        }

        /// <summary>The next move of a first project, one at a time.</summary>
        private (string id, string words, RectTransform source, RectTransform target) LeadCraft()
        {
            if (leak) return LeadLeak();
            if (Shop.Next == Workshop.Hint.Seal) return leakTool != null ? (null, "აქ ნახავ, ჟონავს თუ არა.", leakTool, null) : default;
            if (table.kind == Kind.Hub) return LeadHub();
            if (table.kind == Kind.Switch || Shop.Next is Workshop.Hint.Part or Workshop.Hint.Outlet or Workshop.Hint.Collect or Workshop.Hint.Mount && table.kind != Kind.Mold) return default;
            if (Shop.Next == Workshop.Hint.Mount) return default;
            if (table.made > 0) return ("pick", "გასასვლელი მზადაა. აიღე!", null, null);
            if (Shop.Next == Workshop.Hint.Outlet && !table.cast && table.shape != Workshop.OutletForm) return ("form4", "გასასვლელის ფორმა აირჩიე.", null, form.rectTransform);
            if (Shop.Next == Workshop.Hint.Part && table.shape != 3) return ("form3", "მილის ნაწილის ფორმა აირჩიე.", null, form.rectTransform);
            if (Shop.Next == Workshop.Hint.Wick) return table.kind == Kind.Strips ? LeadStrips() : default;
            if (Shop.Next is Workshop.Hint.Cast or Workshop.Hint.Release && table.kind != Kind.Mold) return default;
            if (Shop.Next == Workshop.Hint.Cast && table.shape != 0) return ("form0", "სადგამის ფორმა აირჩიე.", null, form.rectTransform);
            if (table.kind == Kind.Stand) return LeadStand();
            if (Shop.Next == Workshop.Hint.Plate && Shop.plates == 0 && table.kind == Kind.Mold && !table.cast && table.shape != 2) return ("form2", "ფირფიტების ფორმა აირჩიე.", null, form.rectTransform);
            if (Shop.Next is Workshop.Hint.Compare or Workshop.Hint.Plate) return default;
            bool water = table.kind == Kind.Mold ? table.mix.water > 0 : table.mix.water >= Workshop.Bath;
            if (table.kind == Kind.Mold)
            {
                if (table.cast) return table.hard >= 1 ? ("release", "გამაგრდა. ფორმა გახსენი!", null, form.rectTransform) : default;
                if (!water) return Shop.Hand.water > 0 ? (Shop.tilted ? "give" : "tilt", "წყალი ჯამში ჩაასხი.", null, vessel) : default;
                if (table.powder <= 0 || table.mix.water / table.powder > Workshop.Thin) return ("powder", "თაბაშირი დაამატე, სანამ არაჟანივით არ გახდება.", null, vessel);
                if (!Workshop.Enough(table) || table.mix.water / table.powder < Workshop.Thick) return default;
                return table.stirred < 1 ? (null, "სახელური წრეზე ატრიალე.", dial, null) : ("pour", "ახლა ფორმაში ჩაასხი.", null, form.rectTransform);
            }
            if (Shop.jars > 0) return ("candle", "ქილა სანთელს დააფარე. რა მოხდება?", null, wick.rectTransform);
            if (table.gas >= Workshop.JarSize - 0.5f) return ("jar", "ქილა სავსეა. გადადგი!", null, vessel);
            if (!water) return Shop.Hand.water > 0 ? (Shop.tilted ? "give" : "tilt", "წყალი აბაზანაში ჩაასხი.", null, vessel) : default;
            if (table.powder <= 0) return ("chalk", "ცარცი კოლბაში ჩაყარე.", null, chalk.rectTransform);
            if (table.acid <= 0) return ("vinegar", "ძმარი ძაბრში ჩაასხი.", null, funnel.rectTransform);
            return table.open <= 0 ? (null, "ონკანი ნელა გახსენი.", dial, null) : default;
        }

        // ------------------------------------------------------------ pictures

        private static readonly Color32 Wood = new Color32(150, 104, 60, 255), PaleWood = new Color32(206, 156, 96, 255);
        private static void Star(Px p, float cx, float cy, float radius, Color32 colour)
        {
            for (int y = 0; y < p.H; y++) for (int x = 0; x < p.W; x++)
            {
                float dx = x - cx, dy = y - cy, turn = Mathf.Repeat(Mathf.Atan2(dx, dy) / (2 * Mathf.PI) * 5, 1);
                if (Mathf.Sqrt(dx * dx + dy * dy) < radius * Mathf.Lerp(1, 0.45f, 1 - Mathf.Abs(turn * 2 - 1))) p.Dot(x, y, colour);
            }
        }
        private static Sprite FormSprite(int shape, int state) => DecorArt.Paint($"shop_form_{shape}_{state}", 72, 44, p =>
        {
            Color32 inside = state == 0 ? new Color32(84, 54, 38, 255) : state == 1 ? WetPlaster : Plaster;
            p.Box(0, 0, 71, 43, Wood, Ink); p.Fill(1, 40, 70, 42, PaleWood);
            if (shape == 0) { p.Box(8, 7, 63, 35, inside, Ink); foreach (int x in new[] { 24, 47 }) { p.Disc(x, 21, 9, Ink); p.Disc(x, 21, 8, Wood); } }
            else if (shape == 3) { p.Box(8, 17, 34, 27, inside, Ink); p.Box(30, 5, 40, 38, inside, Ink); p.Box(38, 5, 63, 14, inside, Ink); p.Box(38, 29, 63, 38, inside, Ink); p.Fill(31, 18, 36, 26, inside); p.Fill(37, 6, 39, 13, inside); p.Fill(37, 30, 39, 37, inside); }
            else if (shape == Workshop.OutletForm) { p.Box(16, 14, 56, 28, inside, Ink); p.Box(10, 9, 20, 33, inside, Ink); p.Box(48, 10, 58, 32, inside, Ink); p.Fill(17, 15, 21, 27, inside); p.Fill(47, 15, 50, 27, inside); }
            else if (shape == 2) foreach (int x in new[] { 8, 38 }) p.Box(x, 7, x + 25, 35, inside, Ink);
            else { Star(p, 35.5f, 20, 21, Ink); Star(p, 35.5f, 20, 18, inside); }
        });
        internal static Sprite HolderSprite => DecorArt.Paint("shop_holder", 40, 32, p => { p.Box(1, 2, 38, 20, Plaster, Ink); p.Fill(2, 17, 37, 19, Color.white); p.Fill(2, 3, 37, 5, WetPlaster); foreach (int x in new[] { 11, 28 }) { p.Box(x - 6, 16, x + 6, 26, Plaster, Ink); p.Fill(x - 4, 22, x + 4, 24, new Color32(92, 88, 82, 255)); } });
        internal static Sprite StarSprite => DecorArt.Paint("shop_star", 40, 32, p => { Star(p, 19.5f, 14, 17, Ink); Star(p, 19.5f, 14, 14.5f, Plaster); Star(p, 18.5f, 15, 8, Color.white); });
        private static Sprite BrokenSprite => DecorArt.Paint("shop_broken", 40, 32, p => { p.Box(2, 2, 15, 13, WetPlaster, Ink); p.Box(19, 2, 28, 9, WetPlaster, Ink); p.Box(31, 2, 37, 6, WetPlaster, Ink); p.Box(11, 15, 18, 20, WetPlaster, Ink); });
        private static Sprite BagSprite => DecorArt.Paint("shop_bag", 30, 32, p => { p.Box(3, 0, 26, 23, new Color32(214, 190, 146, 255), Ink); p.Fill(4, 1, 25, 4, new Color32(182, 154, 110, 255)); p.Box(7, 23, 22, 27, Plaster, Ink); p.Disc(14.5f, 26, 5, Plaster); p.Box(9, 8, 20, 16, Plaster, Ink); });
        private static Sprite ChalkSprite => DecorArt.Paint("shop_chalk", 30, 26, p => { p.Box(1, 1, 14, 10, RoomArt.Cream, Ink); p.Box(14, 1, 28, 8, Color.white, Ink); p.Box(7, 10, 21, 20, Color.white, Ink); p.Fill(8, 11, 20, 12, new Color32(210, 206, 192, 255)); });
        private static Sprite VinegarSprite => DecorArt.Paint("shop_vinegar", 22, 36, p => { p.Box(2, 0, 19, 22, Vinegar, Ink); p.Fill(4, 3, 4, 18, Color.white); p.Box(7, 22, 14, 31, new Color32(196, 228, 224, 255), Ink); p.Box(6, 31, 15, 35, new Color32(160, 110, 66, 255), Ink); p.Box(6, 6, 16, 14, RoomArt.Cream, Ink); });
        /// <summary>A stoppered jar: the gas cannot be seen, so its label shows bubbles.</summary>
        internal static Sprite JarSprite => DecorArt.Paint("shop_jar", 18, 26, p => { p.Box(1, 0, 16, 20, new Color32(206, 226, 222, 255), Ink); p.Fill(3, 3, 3, 17, Color.white); p.Box(3, 20, 14, 24, new Color32(160, 110, 66, 255), Ink); p.Box(5, 5, 14, 14, RoomArt.Cream, Ink); p.Disc(8, 8, 1.4f, new Color32(84, 146, 158, 255)); p.Disc(11.5f, 11, 1.4f, new Color32(84, 146, 158, 255)); }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));
        private static Sprite TankSprite => DecorArt.Paint("shop_tank", 44, 27, p => { p.Box(0, 0, 43, 26, new Color32(38, 72, 78, 255), Ink); p.Fill(1, 1, 42, 9, new Color32(150, 186, 180, 255)); p.Fill(1, 26, 42, 26, new Color32(196, 228, 224, 255)); p.Fill(3, 11, 3, 22, new Color32(196, 228, 224, 255)); });
        private static Sprite FlaskSprite => DecorArt.Paint("shop_flask", 46, 46, p =>
        {
            for (int y = 0; y < 30; y++) { int half = Mathf.RoundToInt(Mathf.Lerp(21, 7, y / 29f)); p.Fill(23 - half, y, 22 + half, y, Ink); if (y > 0) p.Fill(24 - half, y, 21 + half, y, new Color32(150, 186, 188, 255)); }
            p.Box(16, 29, 29, 45, new Color32(150, 186, 188, 255), Ink); p.Fill(17, 27, 28, 30, new Color32(150, 186, 188, 255)); p.Box(14, 41, 31, 45, new Color32(160, 110, 66, 255), Ink); for (int y = 3; y < 24; y++) p.Dot(6 + y / 2, y, Color.white);
        });
    }
}
