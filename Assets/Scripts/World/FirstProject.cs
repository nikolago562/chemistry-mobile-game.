using System.Collections;
using TMPro;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// The teacher's side of the first project (HANDOFF, Rework 2): she greets a new player beside the first bench, her
    /// bubble always holds the next step, and an arrow stands over the place it leads to. The step itself is
    /// <see cref="SaltLab.Next"/>; nothing here decides or stores progress.
    /// </summary>
    public sealed class FirstProject : MonoBehaviour
    {
        /// <summary>Between the door and the benches, clear of both.</summary>
        public static readonly Vector2 TeacherAt = new Vector2(-3.3f, -0.2f);
        private const string Teacher = "მასწავლებელი";
        private LabGame game;
        private StandIn teacher;
        private GameObject bubble;
        private TMP_Text words;
        private SpriteRenderer arrow;
        private bool greeting;
        /// <summary>The teacher in the room leads now, so nothing else points.</summary>
        public static bool Leading { get; private set; }
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;

        public void Initialize(LabGame lab, Transform root)
        {
            game = lab; Leading = false;
            if (Lab.Next == SaltLab.Goal.None) { enabled = false; return; } // players past the first project keep their lab to themselves
            teacher = StandIn.Create(Teacher, "teacher", 1, game.Dialogue.Teacher.GetComponentInChildren<SpriteRenderer>());
            teacher.Show((Vector2)root.position + TeacherAt);
            WorldInteractable.Create(teacher.transform, new Vector2(0, -0.1f), new Vector2(2, 1.6f), 2.5f, () => "[E] მასწავლებელი", Talk, null, Glow.Optional);
            var plate = PersonalLab.Label(teacher.transform, "", new Vector2(0, 2.5f), UiTokens.Ink);
            plate.sizeDelta = new Vector2(290, 68);
            bubble = plate.gameObject; bubble.AddComponent<KeepInView>();
            LabUI.Fill(LabUI.Panel(plate, "ფონი", UiTokens.Paper).rectTransform);
            words = LabUI.Text(plate, "", 22, UiTokens.Ink);
            words.alignment = TextAlignmentOptions.Center; words.fontStyle = FontStyles.Bold;
            LabUI.Fill(words.rectTransform);
            words.rectTransform.offsetMin = new Vector2(10, 4); words.rectTransform.offsetMax = new Vector2(-10, -4);
            arrow = LaboratoryArt.Draw(root, "საით", Vector2.zero, ArrowSprite, 9);
            Update();
        }

        /// <summary>After the first sale: why the lab makes salt at all.</summary>
        private IEnumerator Greet()
        {
            greeting = true;
            yield return new WaitForSecondsRealtime(0.6f);
            while (LabUI.AnyOpen || ScreenFade.Busy) yield return null;
            game.Dialogue.Converse(teacher, Teacher, () => game.Dialogue.Line(() => game.Dialogue.Offer("გაჩვენო, როგორ?",
                    ("მაჩვენე", () => Lead(true)), ("თვითონ ვცდი", () => { Lab.solo = Lab.products.saltOffered = true; End(); })),
                "მარიამს შუშხუნა ძალიან მოეწონა! შემდეგი აბაზანის მარილით უნდა.", "ამ წყალში მარილიც არის და ქვიშაც. მოდი, სუფთა კრისტალები მივიღოთ!"));
        }

        /// <summary>Help on request, however often: what to do now, and the drawing.</summary>
        private void Talk() => game.Dialogue.Converse(teacher, Teacher, () =>
        {
            if (!Lab.LineStarted) game.Dialogue.Line(End, "შენი სახელოსნო ქვემოთაა, შენი ოთახის ქვეშ.", "აქ რაც გინდა, თავისუფლად სცადე!");
            else if (Lab.Making) game.Dialogue.Line(End, "შუშხუნების მაგიდასთან მიდი. იქ გაჩვენებ!");
            else if (Trying) game.Dialogue.Line(End, "ნიკამ თავისი ნათურა გვათხოვა. შენი მარილწყალი დენს ატარებს თუ არა, აქვე ვნახოთ!", Words());
            else if (Lab.Next == SaltLab.Goal.None) game.Dialogue.Line(End, "შენ უკვე თვითონ აუმჯობესებ ლაბორატორიას. განაგრძე!");
            else if (Lab.sawCrystals) game.Dialogue.Line(End, "ეს კრისტალები შენი გაკეთებულია!", "დაფაზე ორი იდეაა: ერთი წყლის ტარებას მოგაშორებს, მეორე ლოდინს შეამოკლებს. აირჩიე.");
            else game.Dialogue.Offer(Words(), ("ნახაზი მაჩვენე", () => Lead(true)), ("გასაგებია", () => Lead(false)));
        });

        private void Lead(bool drawing) { Lab.solo = false; Lab.products.saltOffered = true; End(); if (drawing) SaltBench.OpenPlan(); }
        private void End() { game.Dialogue.End(); GameSaveManager.Instance.Commit(); }

        /// <summary>After the first choice, while the first dish dries: Nika's lamp, offered for the rest of this visit and never required.</summary>
        private static bool Trying => Lab.Next == SaltLab.Goal.None && Lab.Lent && !Lab.battery.worked && !Lab.solo && (Lab.HasBrine || !Lab.tube);

        private static string Words() => Trying ? Lab.HasBrine ? "მარილწყალი ნიკას ნათურასთან სცადე!" : "კიდევ გაფილტრე: ნიკას ნათურას ავანთებთ!" : Lab.Next switch
        {
            SaltLab.Goal.Filter => Lab.portions > 0 ? "ნიმუში კიდევ გვაქვს. ფილტრთან სცადე!" : "ფილტრის მაგიდასთან მიდი.",
            SaltLab.Goal.Watch => "უყურე, რა რჩება ფილტრზე.",
            SaltLab.Goal.Take => "წყალი მზადაა! ჭიქა აიღე.",
            SaltLab.Goal.Refilter => "წყალში ქვიშაა. ფილტრში ისევ გაატარე.",
            SaltLab.Goal.Carry => "ახლა კრისტალების მაგიდასთან წაიღე.",
            SaltLab.Goal.Grow => "წყალი ორთქლდება. ჯამს უყურე!",
            SaltLab.Goal.Choose => "კრისტალები გაჩნდა! დაფაზე ახალი იდეებია.",
            _ => "",
        };

        private void Update()
        {
            if (!Lab.LineStarted) { Leading = arrow.enabled = false; if (bubble.activeSelf) bubble.SetActive(false); return; } // the workshop leads
            var next = Lab.Next;
            if (!greeting && !Lab.products.saltOffered && !Lab.Making && Lab.products.sold > 0 && next == SaltLab.Goal.Filter && Lab.portions == 0 && game.Personal.Inside && !LabUI.AnyOpen) StartCoroutine(Greet());
            bool making = Lab.Making && !Lab.workshop.PlanterLeads && game.Personal.Inside && GameSaveManager.Instance.Data.profileCompleted; // there the guide speaks for her
            bool show = !Lab.Making && game.Personal.Inside && (next == SaltLab.Goal.Choose || Lab.Guided || Trying); // the bubble keeps in view, so it would follow the player to school
            if (bubble.activeSelf != (show && !game.Dialogue.IsOpen)) bubble.SetActive(!bubble.activeSelf);
            Leading = show;
            string text = Words();
            if (words.text != text) { words.text = text; teacher.Pulse(); }
            arrow.enabled = show || making;
            Vector2 over = making ? ProductTable.At + new Vector2(0, 3.1f) : Trying && Lab.HasBrine ? SaltLabRoom.LampAt + new Vector2(0, 3.3f) : next == SaltLab.Goal.Choose ? SaltLabRoom.PlanBoard + new Vector2(0, 2.3f)
                : (next == SaltLab.Goal.Carry || next == SaltLab.Goal.Grow ? SaltLabRoom.DishBench : SaltLabRoom.FilterBench) + new Vector2(0, 3.1f);
            arrow.transform.localPosition = over + new Vector2(0, Juice.Calm ? 0 : 0.12f * Mathf.Sin(Time.time * 4));
        }

        /// <summary>"Here": over a bench in the room and over the place for a part at the bench.</summary>
        internal static Sprite ArrowSprite => DecorArt.Paint("first_arrow", 15, 16, p =>
        {
            Color32 ink = new Color32(41, 58, 66, 255), gold = new Color32(239, 194, 102, 255);
            p.Fill(4, 7, 10, 15, ink); p.Fill(5, 7, 9, 14, gold);
            for (int y = 0; y < 8; y++) { p.Fill(7 - y, y, 7 + y, y, ink); if (y > 1 && y < 7) p.Fill(7 - y + 2, y, 7 + y - 2, y, gold); }
            p.Fill(5, 7, 9, 8, gold);
        }, LabFixtures.PixelsPerUnit);
    }
}
