using System;
using System.Collections;
using UnityEngine;
using Mol = ChemistryGame.AtomBoard.Mol;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Spot = ChemistryGame.SaltLead.Spot;

namespace ChemistryGame
{
    /// <summary>
    /// The school of a new game (Phase 9.5): three places, each with several uses. The lab has the atom table, the flame instrument and the
    /// task board; the hall a showcase, a question a day and Nika's lights; the yard a balloon, a hydrangea and three nails.
    /// The rules are in <see cref="SchoolWork"/>.
    /// </summary>
    public sealed class SchoolHouse : MonoBehaviour
    {
        public const string Area = "schoollab";
        public static SchoolHouse Instance { get; private set; }
        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static GlassLab Lab => Data.plain;
        private static SchoolWork Work => Lab.school;
        private static int Day => Data.saltLab.day;

        // ------------------------------------------------------------ where things are

        private static readonly Vector2 AtomsAt = new Vector2(-4.7f, -1), FlamesAt = new Vector2(4.7f, -1), CaseAt = new Vector2(3.9f, 4.1f), EaselAt = new Vector2(-7.7f, 4), LaunchAt = new Vector2(0.4f, -2.9f), BushAt = new Vector2(-5.4f, 0), RackAt = new Vector2(5.4f, 0.4f);
        private const float BoardX = -4.7f;
        /// <summary>Where each thing is used from, in its room.</summary>
        public static Vector2 Use(Spot at) => at switch
        {
            Spot.Tasks => new Vector2(BoardX, 4.4f), Spot.Atoms => AtomsAt + Front, Spot.Flames => FlamesAt + Front, Spot.Case => CaseAt + Front, Spot.Quiz => EaselAt + Front, Spot.Balloon => LaunchAt + Front, Spot.Bush => BushAt + Front, _ => RackAt + Front,
        };
        private static readonly Vector2 Front = new Vector2(0, -0.65f);
        public static (string, Vector2) Place(string id) => id switch
        {
            "nika" => ("hallway", new Vector2(-3.2f, 1.7f)), "ana" => ("hallway", new Vector2(-6.2f, 1.2f)), "luka" => ("hallway", new Vector2(7, 1.3f)),
            "ketevan" => (Area, new Vector2(-2, 3.1f)), "elene" => (Area, new Vector2(-1.1f, -1.3f)), "giorgi" => (Area, new Vector2(1.6f, -0.4f)),
            "mariam" => (SchoolAreas.Courtyard, new Vector2(-2.9f, 1)), _ => (SchoolAreas.Courtyard, new Vector2(3, -1.6f)),
        };

        // ------------------------------------------------------------ where to go

        /// <summary>What is useful now: at school the next thing there, and from home the school only when it is worth the walk.</summary>
        public static (Spot at, string text) Lead(int coins, bool inside, string room)
        {
            if (LabAtmosphere.Night && Lab.Served > 0) return GlassRoom.Lead(coins);
            if (!inside && Lab.Served > 0 && Work.Next(Lab, Day, room) is var near && near.at != Spot.None) return near;
            var home = GlassRoom.Lead(coins); if (home.at == Spot.Guest || !inside || Lab.guest > 0 && Work.seen) return home;
            var call = Work.Call(Lab, Day); return call.at != Spot.None ? call : home;
        }

        /// <summary>A word in passing that also says what is there to do.</summary>
        public static string[] Says(string id) { var words = Talks(id); if (Lab.LastFor(id) is not GlassLab.Order order) return words; var all = new string[words.Length + 1]; all[0] = GlassLab.After(order); words.CopyTo(all, 1); return all; }
        private static readonly System.Collections.Generic.Dictionary<string, int> told = new System.Collections.Generic.Dictionary<string, int>();
        /// <summary>What they say when spoken to: first what is useful, and the next times something of their own, never the same twice in a row.</summary>
        public static string[] Hears(string id) { told.TryGetValue(id, out int n); told[id] = n + 1; if (n == 0) return Says(id); var own = Chats(id); return new[] { own[(n - 1 + Day) % own.Length] }; }
        public static string[] Chats(string id) => id switch
        {
            "ana" => new[] { "კატამ ჩემი რვეული დაინახა და ზედ დაიძინა. ახლა იქ ვერაფერს ვწერ!", "წვიმის შემდეგ ეზოში გუბეები ცას ირეკლავს. გინახავს?", "ჩემი საყვარელი კითხვაა: „და რა მოხდება, თუ...?“", Lab.look.seen ? "გავიგე, შენი ლაბორატორია მოგირთავს. სტუმრად მოვალ!" : "შენს ლაბორატორიას კედლის ფერი რომ შეუცვალო, რომელს აირჩევდი?" },
            "luka" => new[] { "ერთი კრისტალი ჯიბით დამაქვს. იღბალი მოაქვს!", "დღეს ეზოში ბზინვარე ქვა ვიპოვე. ალბათ კვარცია.", "შენი ნაკეთიდან კრისტალები ყველაზე მეტად მომწონს." },
            "ketevan" => new[] { "ჩემი პირველი ცდა მაგიდაზე დამეღვარა. მაინც საუკეთესო დღე იყო!", "დაისვენე, როცა გინდა. კარგი აზრი ხშირად დასვენებისას მოდის.", "ჩაის ვსვამ და წვიმას ვუსმენ. შენც სცადე ხოლმე!", "მიხარია, რომ აქ ხარ." },
            "elene" => new[] { "დღეს ატომებს სახელები დავარქვი. ჟანგბადს ოთარი ჰქვია!", "ხატვა მიყვარს. ერთხელ შენს კატასაც დავხატავ.", "ხელებს რომ ვკიდებთ ერთმანეთს, ჩვენც მოლეკულა ვართ!", "სკოლის მერე ნაყინზე წავიდეთ?" },
            "giorgi" => new[] { "ადრე ცეცხლის მეშინოდა. ახლა უბრალოდ ფრთხილად ვარ.", "სამი წყვილი სათვალე მაქვს. ყოველი შემთხვევისთვის!", "ფეიერვერკს შორიდან ვუყურებ. ლამაზია, როცა შორსაა.", "შენ რომ გვერდით ხარ, უფრო მამაცი ვარ." },
            "mariam" => new[] { "ბუჩქს სახელი დავარქვი: ლურჯა. ვარდისფერი როცაა, მაშინაც!", "ფუტკარი მოფრინდა და ყვავილზე ჩაეძინა.", "ფოთლებს დილით ცვარი აქვს. პატარა ლინზებს ჰგავს!" },
            _ => new[] { "ბუშტი ერთხელ სახურავზე გაიჭედა. ჩიტებმა ძალიან გაიკვირვეს!", "რომ შემეძლოს, ღრუბელზე დავიძინებდი.", "მე და კატა დღეს ვიჯიბრეთ. კატამ მოიგო.", "დიდი ბუშტის გაბერვას ვვარჯიშობ. ჯერ სკდება!" },
        };
        private static string[] Talks(string id) => id switch
        {
            "ana" => new[] { Work.AskOpen(Day) ? "დაფაზე ახალი კითხვაა! ჯერ თვითონ იფიქრე, მერე მე მკითხე." : "ხვალ ახალ კითხვას დავწერ. ერთი წვეთი ტბის წყალი მთელი ქალაქია: ამაზე ვიფიქრე!" },
            "luka" => new[] { Array.TrueForAll(Work.shown, s => s == 0) ? "ეს ვიტრინა ცარიელია. შენი ნაკეთი დადე და მნახველები ქიმქოინებს დაგიტოვებენ!" : "ყველა შენს ვიტრინასთან ჩერდება. სამი სხვადასხვა ნივთი უფრო მოსწონთ!" },
            "ketevan" => new[] { Work.Now(SchoolWork.Line.Bring) is SchoolWork.Task task ? "დაფაზე ნახე: " + task.Ask : "ზარი ისევ რეკავს. შენი დამსახურებაა!", "ატომების მაგიდასთან კი ახალი რეცეპტები იხსნება." },
            "elene" => new[] { "ატომებს ხელები აქვთ: წყალბადს ერთი, ჟანგბადს ორი, ნახშირბადს ოთხი.", "მოლეკულა მზადაა, როცა ყველა ხელი დაკავებულია!" },
            "giorgi" => new[] { "ეს ხელსაწყო სინათლეს ფერებად შლის. ვარსკვლავებსაც ასე იკვლევენ!", Work.steps[1] == 0 ? "ცდებს შორის მარყუჟი გარეცხე, თორემ ყველაფერი გაყვითლდება." : "შენი ფერები შორიდანაც ჩანდა. ძალიან ლამაზი იყო!" },
            "mariam" => new[] { "ამ ბუჩქის ყვავილის ფერი წყალზეა დამოკიდებული. მჟავეზე ლურჯდება, სოდაზე ვარდისფერდება.", "ახლა " + SchoolWork.Blooms[Work.Wanted] + " მინდა თაიგულისთვის!" },
            _ => new[] { Work.BalloonOpen(Day) ? "ქილით აირი მოიტანე და ბუშტი გავბეროთ! ნეტავ აფრინდება?" : "ხვალ კიდევ ერთი ბუშტი გავუშვათ!" },
        };

        // ------------------------------------------------------------ building

        private LabGame game; private Transform house, hall, yard;
        private SpriteRenderer board, easel, bush, rack, flame, flameGlow; private readonly SpriteRenderer[] shown = new SpriteRenderer[SchoolWork.Places];
        private bool flying;
        /// <summary>A balloon is on its way; for checks.</summary>
        public bool Flying => flying;

        public static void Build(LabGame game) { var self = game.gameObject.AddComponent<SchoolHouse>(); self.game = game; Instance = self; self.Build(); }
        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void Build()
        {
            const float wall = SchoolAreas.BackWall; house = game.Areas.Room(Area); hall = game.Areas.Room("hallway"); yard = game.Areas.Room(SchoolAreas.Courtyard);
            // The lab.
            foreach (var (at, c) in new[] { (AtomsAt, new Color32(92, 128, 142, 255)), (FlamesAt, new Color32(168, 92, 78, 255)) }) LaboratoryArt.Draw(house, "ხალიჩა", at + new Vector2(0, -1.3f), SchoolArt.Runner(c), -299);
            board = LaboratoryArt.Draw(house, "დავალებების დაფა", new Vector2(BoardX, wall + 0.95f), SchoolArt.TaskBoard(0), -288); Thing(house, Spot.Tasks, 3.4f, () => "[E] დავალებები", () => SchoolBoard.Open());
            Stand(house, "ატომების მაგიდა", AtomsAt, SchoolArt.AtomTable, new Vector2(3.9f, 0.7f)); Thing(house, Spot.Atoms, 3.6f, () => "[E] ატომების მაგიდა", () => AtomBench.Open());
            Stand(house, "ალის ხელსაწყო", FlamesAt, SchoolArt.FlameTable, new Vector2(4.2f, 0.7f)); Thing(house, Spot.Flames, 3.6f, () => "[E] ფერადი ალი", () => FlameBench.Open());
            var burner = FlamesAt + new Vector2((16 - 52) / 24f, 34 / 24f); flame = LaboratoryArt.Draw(house, "ალი", burner, SchoolArt.Flame(0), Last(house, "ალის ხელსაწყო").sortingOrder + 1); flame.transform.localScale = Vector3.one * 0.3f; flameGlow = LaboratoryArt.Draw(house, "ალის შუქი", burner + new Vector2(0, 0.4f), DecorArt.Soft(), 10); flameGlow.transform.localScale = Vector3.one * 2.6f;
            Stand(house, "შუშების კარადა", new Vector2(3, 4), RoomArt.Cabinet(0), new Vector2(1.9f, 0.6f)); Stand(house, "შუშების კარადა", new Vector2(5.1f, 4), RoomArt.Cabinet(2), new Vector2(1.9f, 0.6f)); Stand(house, "წიგნების თარო", new Vector2(-7.9f, 4), RoomArt.Cabinet(1, books: true), new Vector2(1.9f, 0.6f));
            LaboratoryArt.Draw(house, "ელემენტების სურათი", new Vector2(4.05f, wall + 1.5f), SchoolArt.Poster, -288); LabAtmosphere.Instance?.AddWindow(house, new Vector2(7.4f, wall + 2.2f), new Vector2(1.9f, 1.6f)); Stand(house, "ქოთნის მცენარე", new Vector2(7.9f, 4.2f), RoomArt.Plant(1), new Vector2(0.7f, 0.4f)); Stand(house, "ქოთნის მცენარე", new Vector2(-8.3f, -2.9f), RoomArt.Plant(0), new Vector2(0.7f, 0.4f)); Stand(house, "ქოთნის მცენარე", new Vector2(8.3f, -2.9f), RoomArt.Plant(1), new Vector2(0.7f, 0.4f));
            foreach (float x in new[] { -7.9f, -1.5f, 1.5f }) Lamp(house, new Vector2(x, wall + 2.3f));
            // The hall.
            Stand(hall, "დღის კითხვა", EaselAt, SchoolArt.Easel(true), new Vector2(1.7f, 0.4f)); easel = Last(hall, "დღის კითხვა"); Thing(hall, Spot.Quiz, 2, () => Work.AskOpen(Day) ? "[E] დღის კითხვა" : "ახალი კითხვა ხვალ იქნება", Ask, () => true);
            Stand(hall, "ვიტრინა", CaseAt, SchoolArt.Case, new Vector2(3.4f, 0.5f)); Thing(hall, Spot.Case, 3.2f, () => Work.TipsWait(Day) ? "[E] მნახველების ქიმქოინები" : "[E] ჩემი ვიტრინა", () => Showcase());
            for (int i = 0; i < shown.Length; i++) shown[i] = LaboratoryArt.Draw(hall, "ვიტრინის ნივთი", CaseAt + new Vector2((16 + i * 26 - 42) / 24f, 27 / 24f), null, Last(hall, "ვიტრინა").sortingOrder + 1);
            LabAtmosphere.Instance?.AddWindow(hall, new Vector2(7.2f, wall + 2.2f), new Vector2(1.9f, 1.6f)); Stand(hall, "წიგნების თარო", new Vector2(8.7f, 4), RoomArt.Cabinet(1, books: true), new Vector2(1.9f, 0.6f));
            foreach (float x in new[] { -4.4f, 5.2f }) Stand(hall, "სკამი", new Vector2(x, SchoolLayout.HallFront + 0.9f), RoomArt.Bench, new Vector2(1.6f, 0.5f));
            // The yard.
            Stand(yard, "ბუშტების მაგიდა", LaunchAt, SchoolArt.Launch, new Vector2(2.4f, 0.6f)); Thing(yard, Spot.Balloon, 2.6f, () => Work.BalloonOpen(Day) ? "[E] ბუშტის გაშვება" : "შემდეგი ბუშტი ხვალ", Launch);
            Stand(yard, "ჰორტენზია", BushAt, SchoolArt.Bush(0, false), new Vector2(2.6f, 0.6f)); bush = Last(yard, "ჰორტენზია"); Thing(yard, Spot.Bush, 3, () => Work.Bloomed(Day) ? "[E] ყვავილების დაკრეფა" : Work.watered > 0 ? "ხვალ აყვავდება" : "[E] ბუჩქის მორწყვა", Garden);
            Stand(yard, "ლურსმნების თარო", RackAt, SchoolArt.Rack(0, 0, 0, 0), new Vector2(3, 0.6f)); rack = Last(yard, "ლურსმნების თარო"); Thing(yard, Spot.Nails, 2.6f, () => Work.Rusted(Day) ? "[E] ლურსმნების ნახვა" : Work.guess >= 0 ? "ხვალ გავიგებთ" : "[E] სამი ლურსმანი", Nails);
            Show();
        }
        private static SpriteRenderer Last(Transform room, string name) { SpriteRenderer found = null; foreach (Transform child in room) if (child.name == name) found = child.GetComponent<SpriteRenderer>(); return found; }
        private static int Order(float y) => -50 - Mathf.RoundToInt(y * 10);
        private static void Stand(Transform room, string name, Vector2 at, Sprite sprite, Vector2 foot) => SchoolAreas.Prop(room, name, at, sprite, foot);
        private static void Lamp(Transform room, Vector2 at) { LaboratoryArt.Draw(room, "ლამპარი", at, RoomArt.Sconce, -287); LabAtmosphere.Instance?.AddGlow(room, at + new Vector2(0, -0.5f), new Color(1, 0.8f, 0.5f), 3.4f, false); }
        private void Thing(Transform room, Spot at, float wide, Func<string> text, Action act, Func<bool> can = null) => WorldInteractable.Create(room, Use(at), new Vector2(wide, 1.3f), 2.9f, text, () => { if (!flying) act(); }, can, Glow.Equipment, () => Pointer.Instance != null && Pointer.Instance.At == at).Tall = at == Spot.Tasks ? 3.3f : at == Spot.Quiz ? 2.9f : at == Spot.Flames ? 2.6f : 2;

        /// <summary>The rooms as they are now.</summary>
        public void Show()
        {
            int ready = 0; for (int i = 0; i < 3; i++) if (Work.Ready((SchoolWork.Line)i, Lab)) ready |= 1 << i; board.sprite = SchoolArt.TaskBoard(ready); easel.sprite = SchoolArt.Easel(Work.AskOpen(Day));
            for (int i = 0; i < shown.Length; i++) shown[i].sprite = Work.shown[i] > 0 ? GlassArt.Good((Recipe)Work.shown[i]) : null; bush.sprite = SchoolArt.Bush(Work.Bloomed(Day) ? Work.watered : 0, Work.watered > 0);
            var rust = Work.Trying.Rust; bool on = Work.guess >= 0, old = Work.Rusted(Day); rack.sprite = SchoolArt.Rack(Work.round % SchoolWork.Trials.Length, old ? rust[0] : on ? 0 : -1, old ? rust[1] : on ? 0 : -1, old ? rust[2] : on ? 0 : -1);
        }
        private float next;
        private void Update()
        {
            if (house.gameObject.activeSelf) { flame.sprite = SchoolArt.Flame(Juice.Calm ? 0 : (int)(Time.time * 9) % 3); var c = (Color)SchoolWork.Salts[(int)(Time.time / 2.5f) % SchoolWork.Salts.Length].Flame; flame.color = Color.Lerp(flame.color, c, Time.deltaTime * 3); flameGlow.color = new Color(c.r, c.g, c.b, 0.3f); }
            if (Time.unscaledTime < next) return; next = Time.unscaledTime + 0.4f; Show(); // a night changes the yard and the hall
        }

        /// <summary>Saves, and lets coins be heard when there were some.</summary>
        internal static void Kept(int coins)
        {
            GameSaveManager.Instance.Commit(); if (coins > 0) { AudioManager.Instance?.Coin(); if (!Data.effectsOff) AmbientAudio.Instance?.Sparkle(); } LabGame.Instance.HUD?.Refresh(); if (Instance != null) Instance.Show();
        }

        // ------------------------------------------------------------ the hall

        private void Ask()
        {
            if (!Work.AskOpen(Day)) return; var question = Work.Today; var answers = new SchoolPick.One[question.Answers.Length];
            for (int i = 0; i < answers.Length; i++) { int which = i; answers[i] = new SchoolPick.One { Name = question.Answers[i], Act = () => { bool right = Work.Answer(which, Day, ref Data.chemCoins); Kept(right ? SchoolWork.AskPay : 0); CompletionCard.Show(right ? "სწორია! +" + SchoolWork.AskPay : "ცოტა სხვანაირადაა", question.Why, "გასაგებია", null); } }; }
            SchoolPick.Open("დღის კითხვა", question.Ask, answers);
        }

        private void Showcase(string say = null)
        {
            int tips = Work.Collect(Day, ref Data.chemCoins); if (tips > 0) { Kept(tips); say = "მნახველებმა " + tips + " ქიმქოინი დაგიტოვეს!"; }
            SchoolPick.Case(Work, Lab, say, (place, what) => { if (what == Recipe.None ? Work.Unshow(place, Lab) : Work.Show(place, what, Lab, Day)) { Kept(0); if (!Data.effectsOff) AmbientAudio.Instance?.SetDown(1.2f); Showcase(what == Recipe.None ? "ნივთი ისევ თაროზეა." : "ლამაზად დგას! დილით მნახველები მოვლენ."); } });
        }

        // ------------------------------------------------------------ the yard

        private void Launch()
        {
            if (!Work.BalloonOpen(Day)) return; var jars = new System.Collections.Generic.List<SchoolPick.One>();
            foreach (var gas in new[] { Recipe.Gas, Recipe.Hydrogen, Recipe.Oxygen }) { if (Lab.stock[(int)gas] <= 0) continue; var one = gas; jars.Add(new SchoolPick.One { Name = GlassGuide.Name(one), Note = GlassGuide.Formula(one) + " · ×" + Lab.stock[(int)one], Art = GlassArt.Good(one), Act = () => Guess(one) }); }
            if (jars.Count == 0) { CompletionCard.Show("ბუშტს აირი უნდა", "შენს ლაბორატორიაში ერთი ქილა აირი შეაგროვე და აქ მოიტანე. ნახე, აფრინდება თუ არა!", "გასაგებია", null); return; }
            SchoolPick.Open("რომელი აირით გავბეროთ?", "ქილა დაიხარჯება, სამაგიეროდ მთელი ეზო უყურებს!", jars.ToArray());
        }
        private void Guess(Recipe gas) => SchoolPick.Open("შენ როგორ ფიქრობ?", GlassGuide.Name(gas) + ": ბუშტი აფრინდება თუ ჩამოვარდება?",
            new SchoolPick.One { Name = "აფრინდება", Art = SchoolArt.Balloon(1), Act = () => Go(gas, true) }, new SchoolPick.One { Name = "ჩამოვარდება", Art = SchoolArt.Balloon(-1), Act = () => Go(gas, false) });
        private void Go(Recipe gas, bool up) { bool right = up == (SchoolWork.Rises(gas) == 1); int pay = Work.Fly(gas, right, Lab, Day, ref Data.chemCoins); if (pay > 0) StartCoroutine(Fly(gas, right, pay)); }
        private IEnumerator Fly(Recipe gas, bool right, int pay)
        {
            flying = true; int way = SchoolWork.Rises(gas); var balloon = LaboratoryArt.Draw(yard, "ბუშტი", LaunchAt, SchoolArt.Balloon(way), 14); var from = LaunchAt + new Vector2(-0.6f, 1.4f); game.player.StopWalk();
            for (float t = 0; t < 1; t += Time.deltaTime / 0.8f) { balloon.transform.localPosition = from; balloon.transform.localScale = Vector3.one * Mathf.Lerp(0.2f, 1, t); yield return null; }
            if (!Data.effectsOff) AmbientAudio.Instance?.Clink(way == 1 ? 1.6f : 0.8f); float long_ = way == 1 ? 2.6f : way == 0 ? 2.8f : 1.5f; var land = LaunchAt + new Vector2(1.5f, -1.1f);
            for (float t = 0; t < 1; t += Time.deltaTime / long_) { balloon.transform.localPosition = way == 1 ? from + new Vector2(0.5f * Mathf.Sin(t * 7), t * t * 12) : Vector2.Lerp(from, land, t) + new Vector2(0, 1.6f * Mathf.Sin(t * Mathf.PI) * (1 - t)); balloon.transform.localRotation = Quaternion.Euler(0, 0, way == 1 ? 6 * Mathf.Sin(t * 7) : -70 * t); yield return null; }
            foreach (var npc in game.Classmates) if (npc != null && npc.Def.ID is "lasha" or "mariam") Emotes.Show(npc.transform, way == 1 ? EmoteKind.Wow : EmoteKind.Idea); if (way == 1) Destroy(balloon.gameObject); else Destroy(balloon.gameObject, 6);
            flying = false; Kept(pay); CompletionCard.Show((way == 1 ? "აფრინდა!" : way == 0 ? "ნელა ჩამოვიდა!" : "დაბლა დაეშვა!") + " +" + pay, (right ? "სწორად გამოიცანი! " : "") + (way == 1 ? "წყალბადის მოლეკულები ყველაზე მსუბუქია, ამიტომ ჰაერი ბუშტს ზემოთ სწევს." : way == 0 ? "ჟანგბადი ჰაერზე ოდნავ მძიმეა." : "ნახშირორჟანგი ჰაერზე მძიმეა. ამიტომ რჩება ღია ქილის ფსკერზეც."), "გასაგებია", null);
        }

        private void Garden()
        {
            if (Work.Bloomed(Day))
            {
                int with = Work.watered; bool wanted = with == Work.Wanted; int pay = Work.Pick(Day, ref Data.chemCoins); Kept(pay);
                CompletionCard.Show((wanted ? "ზუსტად ეს უნდოდა მარიამს!" : "ლამაზი თაიგული") + " +" + pay, SchoolWork.Waters[with] + ": ყვავილები " + SchoolWork.Blooms[with] + "ა. " + (with == 1 ? "მჟავე მიწაში ბუჩქი ალუმინს იწოვს და ლურჯდება." : with == 3 ? "სოდიან მიწაში ალუმინს ვეღარ იწოვს და ვარდისფერია." : "მიწა არც ძალიან მჟავეა და არც სოდიანი.") + "\n\nშემდეგი თაიგული: <b>" + SchoolWork.Blooms[Work.Wanted] + "</b>.", "გასაგებია", null); return;
            }
            if (Work.watered > 0) return; var cans = new SchoolPick.One[3]; for (int i = 0; i < 3; i++) { int with = i + 1; cans[i] = new SchoolPick.One { Name = SchoolWork.Waters[with], Art = SchoolArt.Can(with), Act = () => { if (!Work.Water(with, Day)) return; if (!Data.effectsOff) AmbientAudio.Instance?.Splash(); Kept(0); game.HUD.Notify("მორწყულია! ხვალ ნახე, რა ფერი გამოვა."); } }; }
            SchoolPick.Open("რას დაასხამ?", "მარიამს თაიგული უნდა: <b>" + SchoolWork.Blooms[Work.Wanted] + "</b>. ფერი წყალზეა დამოკიდებული!", cans);
        }

        private void Nails()
        {
            if (Work.Rusted(Day))
            {
                var trial = Work.Trying; int most = Array.IndexOf(trial.Rust, 2); int pay = Work.Look(Day, out bool right, ref Data.chemCoins); Kept(pay);
                CompletionCard.Show((right ? "სწორად გამოიცანი!" : "უი, სხვა დაიჟანგა!") + " +" + pay, "ყველაზე მეტად დაიჟანგა: <b>" + trial.Nails[most] + "</b>.\n" + trial.Why, "გასაგებია", null); return;
            }
            if (Work.guess >= 0) return; var now = Work.Trying; var nails = new SchoolPick.One[3];
            for (int i = 0; i < 3; i++) { int nail = i; nails[i] = new SchoolPick.One { Name = now.Nails[i], Art = SchoolArt.Nail(0), Act = () => { if (!Work.Bet(nail, Day)) return; Kept(0); if (!Data.effectsOff) AmbientAudio.Instance?.Clink(0.9f); game.HUD.Notify("ლურსმნები ჭიქებშია. ხვალ ნახე, ვინ დაიჟანგა!"); } }; }
            SchoolPick.Open("რომელი დაიჟანგება?", now.Ask, nails);
        }
    }
}
