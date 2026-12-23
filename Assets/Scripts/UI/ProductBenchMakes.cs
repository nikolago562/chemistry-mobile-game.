using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Make = ChemistryGame.SaltMakes.Kind;
using Phase = ChemistryGame.SaltMakes.Step;
using Random = UnityEngine.Random;

namespace ChemistryGame
{
    /// <summary>The bench's other things: a tray to choose one, its parts and last move, then trying and selling it. The rules are in SaltMakes.</summary>
    public sealed partial class ProductBench
    {
        private delegate void Tiler(string id, string name, Sprite art, Color color, Action act, Vector2 place);
        private static SaltMakes Makes => Lab.makes;
        private static Make Kind => Makes.Now;
        private static readonly Color32 Violet = new Color32(120, 70, 160, 255), Acid = new Color32(226, 80, 120, 255), Base = new Color32(70, 150, 140, 255), Clear = new Color32(206, 230, 240, 255), Vitriol = new Color32(64, 142, 214, 255), Copper = new Color32(206, 116, 72, 255), Iron = new Color32(158, 168, 178, 255);

        private bool choosing;
        private float lather;
        private Image gear, slate, strip;
        private RectTransform tub;
        private TMP_Text count;

        private static string State => Kind == Make.Bomb ? "" : Makes.bowl[(int)Kind] + "/" + Makes.colour[(int)Kind] + "/" + Makes.pieces[(int)Kind] + "/" + Makes.sets[(int)Kind] + Makes.goggles + Makes.Hard + Makes.CanSell(Kind) + Makes.CanMake(Kind);

        /// <summary>Something unfinished stays as it was (leftovers for sale wait); otherwise the bench is set to what is worth making next.</summary>
        private void Suggest()
        {
            int i = Makes.kind;
            if (Lab.Making || i == 0 && Made.Powder || i > 0 && (Makes.bowl[i] > 0 || Makes.pieces[i] > 0 && !Makes.Taught(Kind) && Makes.Next(Kind) != Phase.Dry)) return;
            if (Made.saltedMade == 0 && Lab.jar >= SaltProducts.SaltGrams) { Makes.kind = 0; return; }
            var (at, kind) = Makes.Lead(Lab, 0);
            if (at == SaltLead.Spot.Product) Makes.kind = (int)kind;
            else if (Fresh) choosing = true;
        }
        /// <summary>The free-mixing jars are waiting for their first use.</summary>
        private static bool Fresh => !Makes.jars && Makes.Taught(Make.Paper);

        private void BuildMakes()
        {
            tub = tubSpot;
            gear = Box("სათვალე და ხელთათმანი", BowlAt + new Vector2(-125, -54), new Vector2(110, 66), Color.white, GearSprite); gear.preserveAspect = true;
            slate = Box("დაფა", TubAt + new Vector2(0, 40), new Vector2(270, 200), Color.white); slate.preserveAspect = true;
            strip = ReactionWorkbench.Rect(tub, "ზოლი", new Vector2(0, 20), new Vector2(42, 130), Color.white, StripSprite); strip.enabled = false;
            count = SaltBench.Label("", PlateAt + new Vector2(0, 74), 24, board);
        }

        private void ShowMakes()
        {
            bool bomb = Kind == Make.Bomb; int i = (int)Kind;
            tub.gameObject.SetActive(Kind < Make.Foam); slate.enabled = Kind > Make.Foam;
            gear.enabled = SaltMakes.Goggles(Kind) && Makes.goggles;
            count.text = bomb || Makes.pieces[i] < 2 ? "" : "×" + Makes.pieces[i];
            for (int n = 0; n < bombs.Length; n++) bombs[n].raycastTarget = bomb;
            if (bomb) return;
            bowl.sprite = Glassware.Get(GlassShape.Erlenmeyer, Liquid(Kind), Makes.bowl[i] == 0 ? 0.03f : Makes.Missing(Kind) == null ? 0.6f : 0.4f);
            bool dry = Kind != Make.Soap || Makes.Hard;
            for (int n = 0; n < bombs.Length; n++) { bombs[n].enabled = n < Makes.pieces[i]; bombs[n].sprite = PieceSprite(Kind, Makes.look[i]); bombs[n].color = dry ? Color.white : new Color(1, 1, 1, 0.65f); }
            boxSpot.GetComponentInChildren<TMP_Text>().text = Makes.CanSell(Kind) ? "+" + SaltMakes.Price(Kind) : "";
            slate.sprite = Kind == Make.Dye ? CoatSprite(Makes.coat) : Kind == Make.Charm ? WindowSprite(Makes.charms) : SlateSprite(Makes.used[(int)Make.Chalk], Makes.drawn);
            if (Kind == Make.Soap && Makes.pieces[i] > 0 && !Makes.Hard) scene.Headline.text = "საპონი მაგრდება: " + Mathf.CeilToInt(Makes.drying) + " წმ";
        }

        private static Color Liquid(Make kind)
        {
            Color c = kind == Make.Paper ? Makes.Has(kind, "cabbage") ? (Color)Violet : Clear : kind == Make.Soap ? Makes.Has(kind, "lye") && Makes.Has(kind, "oil") ? new Color32(246, 236, 206, 255) : Makes.Has(kind, "oil") ? new Color32(236, 204, 84, 255) : (Color)Clear
                : kind == Make.Chalk && Makes.Has(kind, "calcium") && Makes.Has(kind, "washsoda") ? Color.white : (Color)Clear;
            if (kind == Make.Charm) return Makes.Has(kind, "vitriol") ? Vitriol : Clear;
            int dye = Makes.colour[(int)kind]; return dye == 0 ? c : kind == Make.Dye ? (Color)SaltMakes.Dyes[dye - 1] : Color.Lerp(c, SaltProducts.Colours[dye - 1], 0.75f);
        }

        // ------------------------------------------------------------ choosing

        public void Choose() { if (Busy) return; choosing = !choosing; Say(choosing ? "რა გავაკეთოთ?" : "", ""); }

        private void ChooseTray(Tiler put)
        {
            var nowhere = Vector2.one * 9999;
            put("kind0", "შუშხუნა", BombSprite(0, false), Color.white, () => Pick(Make.Bomb), nowhere);
            for (int i = 1; i < SaltMakes.Kinds; i++)
            {
                var kind = (Make)i;
                if (!Makes.Known(kind)) continue;
                bool ready = Makes.pieces[i] > 0 || Makes.CanMake(kind);
                put("kind" + i, NameOf(kind), PieceSprite(kind, 0), ready ? Color.white : new Color(1, 1, 1, 0.4f), () => Pick(kind), nowhere);
            }
            put("mix", "თავისუფლად", Glassware.Get(GlassShape.Round, Violet, 0.5f), Color.white, Mix, nowhere);
        }

        public void Pick(Make kind)
        {
            if (Busy) return;
            if (kind != Make.Bomb && Makes.pieces[(int)kind] == 0 && !Makes.CanMake(kind))
            {
                Say(NameOf(kind), kind == Make.Paper ? "წითელი კომბოსტო სათბურში იზრდება." : kind == Make.Foam && Makes.sets[(int)kind] > 0 ? "ამას შენი საპონი სჭირდება." : kind == Make.Foam ? "ზეჟანგი და საფუარი სათავსოს ყუთშია." : "ნაკრები ქეთევანს აქვს, სათავსოში.");
                return;
            }
            choosing = false; Makes.kind = (int)kind; bath = Clean; Save(); Say("", "");
        }

        /// <summary>Any two jars together, at the old mixing bench; its first jars come with the first visit.</summary>
        public void Mix()
        {
            if (Busy) return;
            if (!Makes.jars) { Makes.jars = true; foreach (var (id, n) in Mixing.StarterKit) LabProgress.Give(id, n); }
            Save(); Close(); LabGame.Instance.Bench.Open();
        }

        internal static string NameOf(Make kind) => kind switch { Make.Paper => "ქაღალდი", Make.Soap => "საპონი", Make.Foam => "შადრევანი", Make.Chalk => "ცარცი", Make.Dye => "ქსოვილი", Make.Charm => "სამკაული", _ => "შუშხუნა" };

        // ------------------------------------------------------------ making

        /// <summary>A part's name on its tile, the teacher's words for it, and what is said when it goes in.</summary>
        private static (string name, string guide, string head, string why) Words(string part) => part switch
        {
            "cabbage" => ("კომბოსტო", "წითელი კომბოსტო ჩაყარე.", "რა იისფერია!", ""),
            "hot" => ("ცხელი წყალი", "ახლა ცხელი წყალი დაასხი.", "წყალი ფერს იღებს!", ""),
            "goggles" => ("სათვალე", "ჯერ სათვალე და ხელთათმანი გაიკეთე!", "ახლა უსაფრთხოა!", ""),
            "oil" => ("ზეთი", "ზეთი ჩაასხი.", "ოქროსფერი ზეთი", ""),
            "lye" => ("ტუტე", "ახლა ტუტე. ფრთხილად, კანს წვავს!", "სქელდება!", "ზეთი და ტუტე საპნად იქცევა."),
            "bar" => ("შენი საპონი", "შენი საპონი ჩააგდე.", "საპონი დნება", ""),
            "peroxide" => ("ზეჟანგი", "ახლა ზეჟანგი ჩაასხი.", "ჯერ სულ წყნარია...", ""),
            "calcium" => ("კალციუმი", "ეს გამჭვირვალე სითხე ჩაასხი.", "გამჭვირვალეა", ""),
            "washsoda" => ("სოდის წყალი", "ახლა მეორე გამჭვირვალე სითხე!", "თეთრი ღრუბელი!", "ორი გამჭვირვალე სითხიდან მყარი ცარცი გაჩნდა."),
            "alum" => ("შაბი", "შაბი ჩაყარე. ის ფერს ქსოვილზე დაიჭერს!", "თეთრი კრისტალები", ""),
            "vitriol" => ("შაბიამანი", "შაბიამანი ჩაყარე. ხელით არ შეეხო!", "რა ლურჯია!", ""),
            _ => ("", "რა ფერი იყოს? აირჩიე!", "", ""),
        };
        private static (Sprite art, Color color) Look(string part) => part switch
        {
            "cabbage" => (CabbageSprite, Color.white), "hot" => (JugSprite, Color.white), "goggles" => (GearSprite, Color.white), "bar" => (PieceSprite(Make.Soap, Makes.look[(int)Make.Soap]), Color.white),
            "oil" => (Glassware.Get(GlassShape.Round, new Color32(236, 204, 84, 255), 0.6f), Color.white), "lye" => (Glassware.Get(GlassShape.Erlenmeyer, new Color32(214, 226, 240, 255), 0.5f), Color.white),
            "alum" => (HeapSprite(false), Color.white), "vitriol" => (HeapSprite(true), Color.white),
            "peroxide" => (Glassware.Get(GlassShape.Round, Clear, 0.6f), Color.white), "calcium" => (Glassware.Get(GlassShape.Erlenmeyer, Clear, 0.5f), Color.white), _ => (Glassware.Get(GlassShape.Tube, Clear, 0.6f), Color.white),
        };
        private static (string name, string guide, Sprite art) Last(Make kind) => kind switch
        {
            Make.Paper => ("ქაღალდი", "ქაღალდი ფერში ჩაყავი.", BlankSprite), Make.Foam => ("საფუარი", "საფუარი ჩაყარე და უყურე!", YeastSprite),
            Make.Dye => ("ქსოვილი", "თეთრი ქსოვილი ჩაყავი.", ClothSprite(-1, false)), Make.Charm => ("რკინა", "რკინის სამკაული ჩაყავი და უყურე!", CharmSprite(Makes.colour[(int)Make.Charm] - 1, false, false)),
            _ => ("ყალიბი", kind == Make.Soap ? "ყალიბში ჩაასხი." : "თეთრი ცარცი ყალიბში ჩადე.", MouldSprite),
        };

        private void MakeTray(Tiler put)
        {
            int i = (int)Kind; var next = Makes.Next(Kind);
            if (Makes.pieces[i] > 0)
            {
                if (next == Phase.Dry) return;
                if (Kind == Make.Paper) for (int n = 0; n < Tests.Length; n++) { int test = n; put("use" + n, Tests[n].name, Glassware.Get(GlassShape.Tube, Tests[n].liquid, 0.6f), Color.white, () => TryIt(test), TubAt); }
                else put("use0", Kind == Make.Soap ? "წყალში" : Kind == Make.Dye ? "ხალათზე" : Kind == Make.Charm ? "ფანჯარაზე" : "დაფაზე", PieceSprite(Kind, Makes.look[i]), Color.white, () => TryIt(0), TubAt);
                if (Makes.CanSell(Kind)) put("sell", "გაყიდვა", CrateSprite, Color.white, Sell, BoxAt);
                return;
            }
            if (!Makes.CanMake(Kind)) return;
            foreach (string part in SaltMakes.Parts(Kind))
                if (part != "colour" && !Makes.Has(Kind, part)) { string id = part; var (art, color) = Look(part); put(id, Words(part).name, art, color, () => Add(id), BowlAt); }
            if (next == Phase.Finish) { var (name, _, art) = Last(Kind); put("finish", name, art, Color.white, () => Add("finish"), BowlAt); }
            if (Kind == Make.Paper || Makes.bowl[i] == 0 || Kind == Make.Chalk && !Makes.Has(Kind, "washsoda") || Kind == Make.Dye && !Makes.Has(Kind, "hot")) return;
            string[] names = Kind == Make.Dye ? new[] { "ენდრო", "ხავერდა", "ორივე ერთად" } : Kind == Make.Charm ? new[] { "ვარსკვლავი", "გული", "ფოთოლი" } : new[] { "ვარდისფერი", "ლურჯი", "ყვითელი" };
            for (int n = 0; n < names.Length; n++) if (Makes.colour[i] != n + 1)
            {
                string id = "colour" + n;
                put(id, names[n], Kind == Make.Dye ? PlantSprite(n) : Kind == Make.Charm ? CharmSprite(n, false, false) : DecorArt.Disc(), Kind > Make.Chalk ? Color.white : (Color)SaltProducts.Colours[n], () => Add(id), BowlAt);
            }
        }

        private void AddPart(string what)
        {
            if (what == "finish") { if (Makes.Next(Kind) == Phase.Finish) StartCoroutine(Finish()); return; }
            if (what.StartsWith("colour", StringComparison.Ordinal))
            {
                int c = what[^1] - '0';
                if (Makes.Paint(Kind, c)) Powder(Kind == Make.Dye ? SaltMakes.Dyes[c] : Kind == Make.Charm ? Iron : SaltProducts.Colours[c], "ლამაზია!", "");
            }
            else if (Makes.Add(Kind, what))
            {
                var (_, _, head, why) = Words(what); bool cloud = Kind == Make.Chalk && Makes.Has(Kind, "calcium") && Makes.Has(Kind, "washsoda"), thick = Kind == Make.Soap && Makes.Has(Kind, "oil") && Makes.Has(Kind, "lye");
                if (what == "goggles") { Juice.Bounce(gear.transform); AudioManager.Instance?.Click(); Say(head, why); }
                // Two parts can go in either way round: the second one makes the change.
                else if (Kind == Make.Chalk) { var said = Words(cloud ? "washsoda" : "calcium"); Powder(cloud ? Color.white : Clear, said.head, said.why); }
                else if (Kind == Make.Soap) { var said = thick ? Words("lye") : (name: "", guide: "", head: what == "oil" ? head : "გამჭვირვალე ტუტე", why: ""); Powder(Liquid(Kind), said.head, said.why); }
                else Powder(Liquid(Kind), Kind == Make.Dye && what == "hot" ? "შაბი იხსნება" : head, why);
            }
            else if (!Makes.goggles && SaltMakes.Goggles(Kind)) { Say("ჯერ სათვალე და ხელთათმანი!", ""); Juice.Bounce(Tile("goggles")); }
            Save();
        }

        private static WaitForSecondsRealtime Pause(float seconds) => new WaitForSecondsRealtime(seconds);

        private IEnumerator Finish()
        {
            pressing = true; var kind = Kind;
            Color dip = Liquid(kind); int shape = Makes.colour[(int)kind] - 1;
            var tool = Box("ბოლო", BowlAt + new Vector2(0, 190), kind == Make.Foam ? new Vector2(80, 90) : kind >= Make.Dye ? new Vector2(100, 100) : kind == Make.Paper ? new Vector2(60, 130) : new Vector2(150, 110), Color.white, Last(kind).art);
            tool.preserveAspect = true;
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 0.4f) { tool.rectTransform.anchoredPosition = BowlAt + new Vector2(0, Mathf.Lerp(190, 60, t * t)); yield return null; }
            Makes.Finish(kind, out int coins); GameSaveManager.Instance.Data.chemCoins += coins; Save(); // a kill before this leaves everything in the glass
            Juice.Bounce(bowl.transform); UIFx.Burst(board, BowlAt + new Vector2(0, 60), dip, 14);
            if (kind == Make.Paper) { for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 0.8f) { tool.color = Color.Lerp(Color.white, Violet, t); yield return null; } }
            else if (kind == Make.Dye) { for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 1.1f) { tool.color = Color.Lerp(Color.white, dip, t); yield return null; } }
            else if (kind == Make.Charm)
            {
                // The copper creeps over the iron while the blue fades.
                var copper = Box("სპილენძი", tool.rectTransform.anchoredPosition, new Vector2(100, 100), new Color(1, 1, 1, 0), CharmSprite(shape, true, false)); copper.preserveAspect = true;
                for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 1.6f) { copper.color = new Color(1, 1, 1, t); bowl.color = Color.Lerp(Color.white, new Color(0.86f, 0.98f, 0.88f), t); yield return null; }
                Destroy(copper.gameObject); bowl.color = Color.white;
            }
            else yield return Pause(0.25f);
            Destroy(tool.gameObject);
            if (kind == Make.Foam) yield return Fountain(coins, dip);
            pressing = false;
            foreach (var piece in bombs) Juice.Bounce(piece.transform);
            if (kind == Make.Paper) Say("ოთხი ზოლი მზადაა!", "");
            else if (kind == Make.Chalk) Say("სამი ცარცი!", "");
            else if (kind == Make.Soap) Say("საპონი ყალიბშია!", "");
            else if (kind == Make.Dye) Say("ფერი აღარ გადავა!", "შაბმა საღებავი ქსოვილს მიამაგრა.");
            else if (kind == Make.Charm) Say("რკინა სპილენძით დაიფარა!", "სპილენძი ლურჯი ხსნარიდან რკინაზე გადავიდა.");
        }

        private IEnumerator Fountain(int coins, Color color)
        {
            Color white = Color.Lerp(color, Color.white, 0.5f);
            if (Audible) AmbientAudio.Instance?.Splash();
            Say("ქაფის შადრევანი!", "საფუარმა ზეჟანგი დაშალა, გაზი კი საპონმა ბუშტებად დაიჭირა.");
            float next = 0;
            // Foam wells out of the neck, climbs, then slides down both sides and heaps up round the glass.
            var foam = new Image[56]; Vector2 mouth = BowlAt + new Vector2(0, 74);
            for (int i = 0; i < foam.Length; i++) { foam[i] = Box("ქაფი", mouth, Vector2.zero, i % 3 == 0 ? Color.white : white, DecorArt.Disc()); foam[i].transform.SetSiblingIndex(bowl.transform.GetSiblingIndex() + (i % 2)); }
            for (float t = 0; t < 3.4f; t += Time.unscaledDeltaTime)
            {
                for (int i = 0; i < foam.Length; i++)
                {
                    float age = t - i * 0.035f, k = Mathf.Clamp01(age / 1.3f); if (age <= 0) continue;
                    float side = Mathf.Sin(i * 2.4f), reach = 0.3f + 0.7f * (i * 37 % 56) / 56f;
                    foam[i].rectTransform.anchoredPosition = mouth + new Vector2(side * 150 * reach * k, Mathf.Sin(Mathf.PI * Mathf.Min(k, 0.5f)) * 95 * (1.1f - Mathf.Abs(side)) - Mathf.Max(0, k - 0.4f) * 230 * Mathf.Abs(side));
                    foam[i].rectTransform.sizeDelta = Vector2.one * (24 + 36 * k + i % 4 * 6);
                }
                for (next -= Time.unscaledDeltaTime; next <= 0; next += 0.018f)
                    UIFx.Bubble(board, BowlAt + new Vector2(Random.Range(-16, 16), 76), Random.Range(20, 50), Random.value < 0.4f ? Color.white : white, new Vector2(Random.Range(-130, 130), Random.Range(120, 330)), Random.Range(0.7f, 1.5f));
                if (Audible && Random.value < 0.06f) AmbientAudio.Instance?.Drop(Random.Range(1.3f, 2.1f));
                yield return null;
            }
            foreach (var blob in foam) Destroy(blob.gameObject);
            Paid(coins, "მაყურებელი აღფრთოვანებულია!");
        }

        private void Paid(int coins, string why)
        {
            LabGame.Instance.HUD.Refresh(); // the bench says it; the HUD's own message would lie over the teacher
            AudioManager.Instance?.Coin(); Juice.Bounce(boxSpot); Juice.Sparkle(boxSpot, 10);
            Say("+" + coins + " ქიმქოინი!", why);
        }

        // ------------------------------------------------------------ using and selling

        private static readonly (string name, Color32 liquid, Color32 turns, string head, string why)[] Tests =
        {
            ("ლიმონი", new Color32(246, 230, 120, 255), Acid, "გავარდისფრდა!", "ლიმონი მჟავაა."),
            ("სოდიანი წყალი", new Color32(226, 236, 240, 255), Base, "გამწვანდა!", "სოდიანი წყალი ფუძეა."),
            ("წყალი", new Color32(170, 214, 235, 255), Violet, "იისფერი დარჩა", "წყალი არც მჟავაა, არც ფუძე."),
            ("საპნიანი წყალი", new Color32(240, 240, 226, 255), Base, "გამწვანდა!", "საპონიც ფუძეა."),
        };

        public void TryIt(int test) { if (!Busy && Makes.Use(Kind)) { Save(); StartCoroutine(Trying(test)); } }

        private IEnumerator Trying(int test)
        {
            pressing = true;
            if (Kind == Make.Paper)
            {
                var (_, liquid, turns, head, why) = Tests[test];
                Color pale = liquid; pale.a = 0.75f; bath = pale; strip.enabled = true; Say("", "");
                for (float t = 0; t < 1.6f; t += Time.unscaledDeltaTime)
                {
                    strip.rectTransform.anchoredPosition = new Vector2(0, Mathf.Lerp(110, 6, Mathf.Clamp01(t / 0.4f)));
                    strip.color = Color.Lerp(Violet, turns, Mathf.Clamp01((t - 0.5f) / 0.8f)); yield return null;
                }
                if (Audible) AmbientAudio.Instance?.Sparkle();
                Say(head, why); yield return Pause(1.1f);
                strip.enabled = false; bath = Clean;
            }
            else if (Kind == Make.Soap)
            {
                lather = 74; Say("", "");
                if (Audible) AmbientAudio.Instance?.Splash();
                for (float t = 0; t < 2.4f; t += 0.05f)
                {
                    UIFx.Bubble(tub, new Vector2(Random.Range(-100, 100), 20), Random.Range(12, 34), new Color(1, 1, 1, 0.85f), new Vector2(Random.Range(-30, 30), Random.Range(50, 130)), Random.Range(0.8f, 1.6f));
                    yield return Pause(0.05f);
                }
                Say("რამდენი ქაფია!", "საპონი წყალსაც ეკიდება და ცხიმსაც."); lather = 0;
            }
            else
            {
                if (Kind == Make.Chalk) Makes.drawn = Makes.look[(int)Make.Chalk];
                if (Kind == Make.Dye) GameSaveManager.Instance.Data.equippedLabCoatID = SaltMakes.Coat;
                Save(); Juice.Bounce(slate.transform); UIFx.Burst(board, TubAt + new Vector2(0, 40), Kind == Make.Dye ? SaltMakes.Dyes[Makes.coat - 1] : Kind == Make.Charm ? Copper : Shade(Makes.drawn), 16);
                if (Audible) AmbientAudio.Instance?.Drop(1.6f);
                Say(Kind == Make.Dye ? "შენი ახალი ხალათი!" : "რა ლამაზია!", Kind == Make.Dye ? "შენი ძველი ფერი სარკესთან დაგხვდება." : ""); yield return Pause(0.6f);
            }
            pressing = false;
        }

        private void SellMade()
        {
            if (Busy) return;
            var kind = Kind; bool first = Makes.sold[(int)kind] == 0; int coins = Makes.Sell(kind);
            if (coins == 0) return;
            GameSaveManager.Instance.Data.chemCoins += coins; Save();
            Paid(coins, !first ? "" : kind == Make.Paper ? "ანამ ფერმცვლელი ქაღალდი იყიდა!" : kind == Make.Soap ? "გიორგიმ შენი საპონი იყიდა!" : kind == Make.Dye ? "მარიამმა შეღებილი ქსოვილი იყიდა!" : kind == Make.Charm ? "ნიკამ შენი სამკაული იყიდა!" : "მასწავლებელმა შენი ცარცი იყიდა!");
        }

        // ------------------------------------------------------------ the teacher

        private void AdviseMakes()
        {
            if (choosing)
            {
                var (at, kind) = Makes.Lead(Lab, 0);
                if (at == SaltLead.Spot.Product) guide.Say("ეს ახალია. ვცადოთ!", Tile("kind" + (int)kind));
                else guide.Say(Fresh ? "აქ რაც გინდა, ის შეურიე!" : null, Fresh ? Tile("mix") : null);
                return;
            }
            var next = Makes.Next(Kind);
            if (Makes.Taught(Kind))
            {
                bool idle = next == Phase.None || next == Phase.Dry;
                guide.Say(idle ? "სხვა რამე გავაკეთოთ?" : null, idle ? Tile("more") : null); return;
            }
            switch (next)
            {
                case Phase.Part: string part = Makes.Missing(Kind); guide.Say(part == "colour" && Kind == Make.Dye ? "რომელი მცენარით შევღებოთ?" : part == "colour" && Kind == Make.Charm ? "რა ფორმა გინდა? აირჩიე!" : Words(part).guide, Tile(part == "colour" ? "colour0" : part), bowlSpot); break;
                case Phase.Finish: guide.Say(Last(Kind).guide, Tile("finish"), bowlSpot); break;
                case Phase.Dry: guide.Say("საპონს გამაგრება უნდა. სხვა რამე გავაკეთოთ?", Tile("more")); break;
                case Phase.Use:
                    bool second = Makes.used[(int)Kind] > 0;
                    guide.Say(Kind == Make.Paper ? second ? "ახლა სოდიან წყალში სცადე." : "ერთი ზოლი ლიმონში ჩადე და ნახე!" : Kind == Make.Soap ? "ერთი წყალში სცადე!" : Kind == Make.Dye ? "ამით შენი ხალათი შევღებოთ!" : Kind == Make.Charm ? "ერთი ფანჯარაზე ჩამოკიდე!" : "დაფაზე დახატე რამე!", Tile(second ? "use1" : "use0"), Kind > Make.Foam ? slate.rectTransform : tubSpot); break;
                case Phase.Sell: guide.Say(Kind == Make.Paper ? "ერთი ანას უნდა. ყუთში ჩადე!" : Kind == Make.Soap ? "ერთი გიორგის უნდა. ყუთში ჩადე!" : Kind == Make.Dye ? "ერთი მარიამს უნდა. ყუთში ჩადე!" : Kind == Make.Charm ? "ერთი ნიკას უნდა. ყუთში ჩადე!" : "ერთი მასწავლებელს უნდა. ყუთში ჩადე!", Tile("sell"), boxSpot); break;
                default: guide.Say("ნაკრები გაგითავდა. სხვა რამე გავაკეთოთ?", Tile("more")); break;
            }
        }

        // ------------------------------------------------------------ pictures

        internal static Sprite PieceSprite(Make kind, int colour, bool small = false) => kind switch
        {
            Make.Paper => small ? DecorArt.Paint("make_strips", 7, 9, p => { p.Box(0, 0, 6, 8, Violet, RoomArt.Ink); p.Fill(3, 1, 3, 7, RoomArt.Ink); }, LabFixtures.PixelsPerUnit)
                : DecorArt.Paint("make_strips_big" + (colour < 0), 19, 19, p => { p.Box(2, 1, 7, 18, Violet, RoomArt.Ink); p.Box(7, 1, 12, 18, colour < 0 ? Violet : Acid, RoomArt.Ink); p.Box(12, 1, 17, 18, colour < 0 ? Violet : Base, RoomArt.Ink); }, LabFixtures.PixelsPerUnit),
            Make.Soap => DecorArt.Paint("make_soap" + colour + small, small ? 10 : 20, small ? 7 : 13, p =>
            {
                Color32 body = Shade(colour); int w = p.W - 1, h = p.H - 1;
                p.Box(0, 0, w, h, body, RoomArt.Ink); p.Fill(1, 1, w - 1, small ? 1 : 3, Dark(body)); p.Fill(2, h - 1, w - 2, h - 1, Color.white);
                if (!small) { p.Fill(6, 6, 13, 6, Dark(body)); p.Fill(6, 8, 13, 8, Dark(body)); }
            }, LabFixtures.PixelsPerUnit),
            Make.Foam => DecorArt.Paint("make_fountain", 19, 19, p =>
            {
                p.Box(6, 0, 12, 8, new Color32(214, 238, 232, 255), RoomArt.Ink);
                foreach (var (x, y, r) in new[] { (9f, 11f, 3.4f), (5f, 13f, 3f), (14f, 13f, 3f), (9f, 15f, 3.4f), (3f, 9f, 2.2f), (16f, 9f, 2.2f) }) { p.Disc(x, y, r + 0.8f, RoomArt.Ink); }
                foreach (var (x, y, r) in new[] { (9f, 11f, 3.4f), (5f, 13f, 3f), (14f, 13f, 3f), (9f, 15f, 3.4f), (3f, 9f, 2.2f), (16f, 9f, 2.2f) }) p.Disc(x, y, r, x < 8 ? new Color32(250, 206, 222, 255) : (Color32)Color.white);
            }, LabFixtures.PixelsPerUnit),
            Make.Dye => ClothSprite(colour, small), Make.Charm => CharmSprite(colour, true, small),
            _ => DecorArt.Paint("make_chalk" + colour + small, small ? 9 : 19, small ? 9 : 19, p =>
            {
                Color32 body = Shade(colour); int s = small ? 1 : 2;
                p.Box(1 * s, 0, 4 * s, 8 * s, body, RoomArt.Ink); p.Fill(3 * s, 1, 4 * s - 1, 8 * s - 1, Dark(body));
                p.Box(5 * s, 0, 8 * s, 6 * s, Color.white, RoomArt.Ink);
            }, LabFixtures.PixelsPerUnit),
        };

        /// <summary>The same picture held in the middle, for a sign.</summary>
        internal static Sprite Centred(Make kind)
        {
            var art = PieceSprite(kind, kind == Make.Paper ? -1 : 0);
            return Sprite.Create(art.texture, art.rect, new Vector2(0.5f, 0.5f), art.pixelsPerUnit);
        }

        private static Sprite StripSprite => DecorArt.Paint("make_strip", 7, 20, p => p.Box(0, 0, 6, 19, Color.white, new Color32(90, 80, 90, 255)), LabFixtures.PixelsPerUnit);
        private static Sprite BlankSprite => DecorArt.Paint("make_blank", 13, 18, p => { p.Box(0, 0, 12, 17, RoomArt.Cream, RoomArt.Ink); p.Fill(4, 1, 4, 16, new Color32(214, 204, 182, 255)); p.Fill(8, 1, 8, 16, new Color32(214, 204, 182, 255)); }, LabFixtures.PixelsPerUnit);
        private static Sprite YeastSprite => DecorArt.Paint("make_yeast", 13, 16, p => { p.Box(0, 0, 12, 15, new Color32(214, 186, 140, 255), RoomArt.Ink); p.Fill(1, 13, 11, 14, new Color32(170, 136, 90, 255)); p.Disc(6, 6.5f, 3.6f, RoomArt.Cream); p.Disc(6, 6.5f, 1.6f, new Color32(170, 136, 90, 255)); }, LabFixtures.PixelsPerUnit);
        internal static Sprite CabbageSprite => DecorArt.Paint("make_cabbage", 17, 16, p =>
        {
            Color32 leaf = new Color32(142, 78, 168, 255), light = new Color32(196, 146, 212, 255);
            p.Disc(8, 7.5f, 8, RoomArt.Ink); p.Disc(8, 7.5f, 6.9f, leaf); p.Disc(8, 6, 4.8f, new Color32(112, 58, 140, 255)); p.Disc(8, 5.5f, 3.6f, leaf);
            p.Fill(8, 1, 8, 12, light); for (int i = 0; i < 4; i++) { p.Dot(7 - i, 6 + i, light); p.Dot(9 + i, 6 + i, light); }
        }, LabFixtures.PixelsPerUnit);
        private static Sprite GearSprite => DecorArt.Paint("make_gear", 25, 15, p =>
        {
            Color32 glass = new Color32(150, 214, 232, 255), glove = new Color32(110, 176, 120, 255);
            p.Box(0, 7, 14, 14, new Color32(74, 122, 178, 255), RoomArt.Ink); p.Fill(2, 9, 6, 12, glass); p.Fill(8, 9, 12, 12, glass); p.Fill(3, 11, 4, 12, Color.white); p.Fill(9, 11, 10, 12, Color.white);
            p.Box(16, 0, 23, 6, glove, RoomArt.Ink); for (int i = 0; i < 3; i++) p.Box(16 + i * 3, 6, 18 + i * 3, 11, glove, RoomArt.Ink); p.Fill(17, 5, 22, 7, glove); p.Fill(17, 1, 22, 1, RoomArt.Cream);
        }, LabFixtures.PixelsPerUnit);
        private static Sprite MoreSprite => DecorArt.Paint("make_more", 19, 19, p =>
        {
            for (int i = 0; i < 4; i++) { int x = i % 2 * 10, y = i / 2 * 10; p.Box(x, y, x + 8, y + 8, i == 0 ? (Color32)Violet : i == 3 ? SaltProducts.Colours[2] : SaltProducts.Colours[i - 1], RoomArt.Ink); }
        }, LabFixtures.PixelsPerUnit);

        /// <summary>A folded cloth, its edge showing; white before the dye.</summary>
        internal static Sprite ClothSprite(int colour, bool small) => DecorArt.Paint("make_cloth" + colour + small, small ? 10 : 20, small ? 7 : 15, p =>
        {
            Color32 body = colour < 0 ? new Color32(250, 246, 236, 255) : SaltMakes.Dyes[colour]; int w = p.W - 1, h = p.H - 1;
            // A soft hanging piece: the lower edge waves and the folds run down from it.
            for (int x = 0; x <= w; x++)
            {
                int wave = Mathf.RoundToInt(Mathf.Sin(x * (small ? 1.5f : 1.05f)) * (small ? 0.6f : 1.4f)), low = (small ? 1 : 2) + wave, top = x == 0 || x == w ? h - 1 : h;
                bool side = x == 0 || x == w, fold = !side && Mathf.Sin(x * (small ? 1.5f : 1.05f)) > 0.6f;
                p.Fill(x, low, x, top, side ? RoomArt.Ink : body); if (fold) p.Fill(x, low, x, top - (small ? 3 : 5), Dark(body));
                p.Dot(x, low, RoomArt.Ink); p.Dot(x, top, RoomArt.Ink);
            }
        }, LabFixtures.PixelsPerUnit);

        /// <summary>A star, a heart or a leaf on a ring, bare iron or covered with copper.</summary>
        internal static Sprite CharmSprite(int shape, bool copper, bool small) => DecorArt.Paint("make_charm" + shape + copper + small, small ? 9 : 19, small ? 10 : 22, p =>
        {
            Color32 metal = copper ? Copper : Iron; float mid = small ? 4 : 9, r = small ? 3.4f : 7.6f;
            bool In(float x, float y, float grow)
            {
                x = (x - mid) / (r + grow); y = (y - mid) / (r + grow);
                if (shape == 1) { y = y * 1.15f + 0.1f; float a = x * x * 1.35f + y * y - 0.62f; return a * a * a - x * x * y * y * y * 1.6f < 0; }
                if (shape == 2) { float turn = (x + y) * 0.707f, across = (y - x) * 0.707f; return Mathf.Abs(across) < 0.55f * (1 - turn * turn); }
                float angle = Mathf.Atan2(x, y), step = Mathf.PI / 5, d = Mathf.Abs(Mathf.Repeat(angle, 2 * step) - step) / step; // 1 at a point, 0 between two
                return Mathf.Sqrt(x * x + y * y) < Mathf.Lerp(0.5f, 1.08f, d);
            }
            if (small) p.Fill(4, 7, 4, 9, RoomArt.Ink); else { p.Disc(9, 19, 2.6f, RoomArt.Ink); p.Disc(9, 19, 1.2f, new Color32(0, 0, 0, 0)); }
            for (int y = 0; y < p.H; y++) for (int x = 0; x < p.W; x++) if (In(x, y, 1.3f)) p.Dot(x, y, In(x, y, 0) ? x + y < mid * 2 - 3 ? Dark(metal) : metal : RoomArt.Ink);
            if (!small) { p.Fill(7, 11, 8, 11, Color.white); p.Dot(7, 10, Color.white); }
        }, LabFixtures.PixelsPerUnit);

        /// <summary>Madder root, marigold, and both.</summary>
        private static Sprite PlantSprite(int which) => DecorArt.Paint("make_plant" + which, 20, 19, p =>
        {
            Color32 root = SaltMakes.Dyes[0], petal = SaltMakes.Dyes[1], leaf = new Color32(98, 152, 88, 255);
            if (which != 1) foreach (int s in new[] { 0, 1, 2 }) for (int i = 0; i < 12; i++) { int x = (which == 2 ? 3 : 7) + s * 2 + (i * (s - 1)) / 5, y = 14 - i; p.Fill(x - 1, y, x + 1, y, RoomArt.Ink); }
            if (which != 1) { foreach (int s in new[] { 0, 1, 2 }) for (int i = 0; i < 12; i++) p.Dot((which == 2 ? 3 : 7) + s * 2 + (i * (s - 1)) / 5, 14 - i, root); p.Fill(which == 2 ? 3 : 7, 14, which == 2 ? 7 : 11, 17, leaf); }
            if (which == 0) return;
            float cx = which == 2 ? 14 : 9.5f; p.Fill((int)cx, 0, (int)cx + 1, 6, leaf);
            for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4; p.Disc(cx + 3.6f * Mathf.Cos(a), 11 + 3.6f * Mathf.Sin(a), 2.6f, RoomArt.Ink); }
            for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4; p.Disc(cx + 3.6f * Mathf.Cos(a), 11 + 3.6f * Mathf.Sin(a), 1.8f, petal); }
            p.Disc(cx, 11, 2.6f, SaltMakes.Dyes[2]);
        }, LabFixtures.PixelsPerUnit);

        /// <summary>A heap of crystals on a paper: white alum or blue copper sulfate.</summary>
        private static Sprite HeapSprite(bool blue) => DecorArt.Paint("make_heap" + blue, 22, 14, p =>
        {
            Color32 body = blue ? Vitriol : new Color32(240, 246, 250, 255), dim = Dark(body);
            p.Box(0, 0, 21, 3, RoomArt.Cream, RoomArt.Ink);
            for (int y = 0; y < 9; y++) { int half = 8 - y + (y > 5 ? 1 : 0); p.Fill(10 - half, 3 + y, 11 + half, 3 + y, RoomArt.Ink); if (y < 8) p.Fill(11 - half, 3 + y, 10 + half, 3 + y, body); }
            foreach (var (x, y) in new[] { (6, 4), (10, 5), (14, 4), (8, 7), (12, 7), (10, 9) }) p.Fill(x, y, x + 1, y, dim);
        }, LabFixtures.PixelsPerUnit);

        /// <summary>The player's coat on a hanger, white until it is dyed.</summary>
        internal static Sprite CoatSprite(int dye) => DecorArt.Paint("make_coat" + dye, 40, 40, p =>
        {
            Color32 body = dye == 0 ? new Color32(248, 246, 240, 255) : SaltMakes.Dyes[dye - 1], dim = Dark(body);
            p.Fill(19, 34, 20, 39, RoomArt.Ink); p.Fill(18, 39, 21, 39, RoomArt.Ink);
            for (int i = 0; i < 9; i++) { p.Fill(9 - i / 2, 30 - i * 2, 13, 31 - i * 2, RoomArt.Ink); p.Fill(26, 30 - i * 2, 30 + i / 2, 31 - i * 2, RoomArt.Ink); p.Fill(10 - i / 2, 30 - i * 2, 13, 31 - i * 2, body); p.Fill(26, 30 - i * 2, 29 + i / 2, 31 - i * 2, body); }
            p.Box(10, 2, 29, 34, body, RoomArt.Ink); p.Fill(19, 3, 20, 27, dim);
            for (int i = 0; i < 7; i++) { p.Fill(19 - i, 34 - i / 2 - 1, 19 - i, 34, dim); p.Fill(20 + i, 34 - i / 2 - 1, 20 + i, 34, dim); }
            p.Box(12, 9, 17, 14, body, dim); p.Box(22, 9, 27, 14, body, dim); foreach (int y in new[] { 8, 15, 22 }) p.Fill(22, y, 22, y, RoomArt.Ink);
        }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));

        /// <summary>The lab's window with the charms hung in it.</summary>
        private static Sprite WindowSprite(int[] charms) => DecorArt.Paint("make_window" + charms[0] + charms[1] + charms[2], 62, 46, p =>
        {
            Color32 sky = new Color32(190, 226, 236, 255), wood = new Color32(150, 104, 60, 255), thread = new Color32(110, 90, 90, 255);
            p.Box(0, 0, 61, 45, wood, RoomArt.Ink); p.Box(3, 3, 58, 42, sky, RoomArt.Ink); p.Fill(30, 3, 31, 42, wood); p.Fill(8, 10, 9, 14, Color.white); p.Fill(10, 12, 11, 16, Color.white);
            for (int i = 0; i < 3; i++)
            {
                if (charms[i] == 0) continue;
                var art = CharmSprite(charms[i] - 1, true, false); int left = 5 + i * 17, low = 12 - i % 2 * 5;
                p.Fill(left + 9, low + 21, left + 9, 42, thread);
                for (int y = 0; y < 22; y++) for (int x = 0; x < 19; x++) { Color32 c = art.texture.GetPixel((int)art.rect.x + x, (int)art.rect.y + y); if (c.a > 0) p.Dot(left + x, low + y, c); }
            }
        }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));

        /// <summary>The blackboard with the last drawing: a sun, a flower, a fish, in turn.</summary>
        /// <param name="bare">Only the chalk lines, for a wall.</param>
        internal static Sprite SlateSprite(int drawings, int colour, bool bare = false) => DecorArt.Paint("make_slate" + (drawings == 0 ? 0 : 1 + drawings % 3) + "_" + colour + bare, 54, 40, p =>
        {
            Color32 line = Shade(colour), board = bare ? new Color32(0, 0, 0, 0) : new Color32(52, 92, 78, 255);
            if (!bare) { p.Box(0, 0, 53, 39, new Color32(150, 104, 60, 255), RoomArt.Ink); p.Box(3, 3, 50, 36, board, RoomArt.Ink); }
            if (drawings == 0) return;
            void Ring(float x, float y, float r) { p.Disc(x, y, r, line); p.Disc(x, y, r - 1.4f, board); }
            switch (drawings % 3)
            {
                case 1:
                    Ring(26, 20, 7);
                    for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4; for (float r = 9.5f; r < 14; r += 0.5f) p.Dot(Mathf.RoundToInt(26 + r * Mathf.Cos(a)), Mathf.RoundToInt(20 + r * Mathf.Sin(a)), line); }
                    p.Fill(23, 21, 24, 22, line); p.Fill(28, 21, 29, 22, line); p.Fill(24, 17, 28, 17, line); p.Dot(23, 18, line); p.Dot(29, 18, line); break;
                case 2:
                    for (int i = 0; i < 5; i++) { float a = Mathf.PI / 2 + i * Mathf.PI * 0.4f; Ring(26 + 6.5f * Mathf.Cos(a), 24 + 6.5f * Mathf.Sin(a), 4.2f); }
                    p.Disc(26, 24, 3, line); p.Fill(26, 5, 26, 15, line); p.Fill(27, 9, 30, 9, line); p.Fill(29, 10, 32, 10, line); break;
                default:
                    p.Disc(24, 20, 10, line); p.Disc(24, 20, 8.6f, board); for (int i = 0; i < 8; i++) { p.Dot(34 + i, 20 + i, line); p.Dot(34 + i, 20 - i, line); p.Dot(41, 13 + i * 2, line); p.Dot(41, 14 + i * 2, line); }
                    p.Fill(18, 22, 19, 23, line); p.Fill(16, 17, 19, 17, line); break;
            }
        }, LabFixtures.PixelsPerUnit, new Vector2(0.5f, 0.5f));
    }
}
