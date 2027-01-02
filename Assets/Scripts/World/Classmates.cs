using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace ChemistryGame
{
    public sealed class StoryBeat
    {
        public int Friendship; public string[] Lines; public string Gift;
        public StoryBeat(int friendship, string gift, params string[] lines) { Friendship = friendship; Gift = gift; Lines = lines; }
    }

    public sealed class RequestDef
    {
        public string ID, Ask, Thanks, Kind, Key, Gift;
        public int Count, Coins, Friendship, Reputation;
    }

    public sealed class ClassmateDef
    {
        public string ID, Name, Role;
        /// <summary>Genitive form of the name ("ნიკას", "მარიამის") used in prompts and notices.</summary>
        public string Genitive;
        public Color Skin, Hair, Shirt;
        public float Voice;
        /// <summary>Area and local position for morning, afternoon and evening ("" = not at school).</summary>
        public (string area, Vector2 point)[] Schedule;
        public string[] Activities;
        public string[] SmallTalk;
        public StoryBeat[] Story;
        public RequestDef[] Requests;
        public bool Visitor;
    }

    public static class Classmates
    {
        private static RequestDef R(string id, string kind, string key, int count, int coins, string ask, string thanks, string gift = "", int friendship = 10, int reputation = 4) =>
            new RequestDef { ID = id, Kind = kind, Key = key, Count = count, Coins = coins, Ask = ask, Thanks = thanks, Gift = gift, Friendship = friendship, Reputation = reputation };

        public static readonly ClassmateDef[] All =
        {
            new ClassmateDef
            {
                ID = "nika", Name = "ნიკა", Genitive = "ნიკას", Role = "გამომგონებელი • ბატარეას აწყობს", Voice = 0.82f,
                Skin = new Color32(232, 180, 130, 255), Hair = new Color32(60, 40, 30, 255), Shirt = new Color32(230, 160, 60, 255),
                Schedule = new[] { ("classroom", SchoolLayout.P(44.5f, -2.5f)), ("storage", new Vector2(2.5f, 0)), ("hallway", SchoolLayout.Hall(-8, 1)) },
                Activities = new[] { "სადენებს ვახვევ", "ფირფიტებს ვითვლი", "სქემას ვხატავ" },
                SmallTalk = new[] { "მინდა, საათი ლიმონებით ავამუშავო. უცნაურად ჟღერს, მაგრამ შესაძლებელია.", "იცი, რომ ელექტრონები თუთიიდან სპილენძისკენ მოძრაობს? ბატარეის მთავარი იდეა ესაა.", "გუშინ სადენს იზოლაცია მოვაცილე. სადენი მთელია, არ ინერვიულო." },
                Story = new[]
                {
                    new StoryBeat(0, "", "გამარჯობა! მე ნიკა ვარ. მინდა, ისეთი ბატარეა ავაწყო, რომელიც ნათურას აანთებს.", "ჯერ არ გამომდის, მაგრამ ვცდილობ."),
                    new StoryBeat(5, "", "გუშინ ჩემი ბატარეა არ ამუშავდა. ორივე ფირფიტა ერთი და იმავე ლითონისგან იყო.", "ქეთევანმა ამიხსნა, რომ ორი სხვადასხვა ლითონი მჭირდება."),
                    new StoryBeat(15, "", "ახალი იდეა მაქვს: ლიმონი. მისი წვენი ელექტროლიტია და მასში იონები მოძრაობს.", "თუ ლიმონებს მოიტან, ერთად ვცადოთ."),
                    new StoryBeat(30, "mineral:pyrite", "ნათურა აინთო! ოთხი ლიმონი მიმდევრობით შევაერთე.", "ეს პირიტი ჩემი იღბლიანი ქვაა. შენ გაჩუქებ, დახმარებისთვის მადლობა."),
                    new StoryBeat(55, "", "ბაზრობაზე ლიმონის საათს წარვადგენ. ლუკა ამაზე იცინის, მაგრამ ვნახოთ.", "კარგია, რომ ლაბორატორიაში მეგობარი მყავს."),
                    new StoryBeat(60, "", "მთელი დღეა, ლიმონის საათი უშეცდომოდ მუშაობს. ბაზრობა აღარ მაშინებს!", "ლუკამაც აღიარა, რომ კარგია. შენ რომ არა, ისევ ერთნაირ ფირფიტებს ვაწვალებდი."),
                },
                Requests = new[]
                {
                    R("nika_copper", "deliver", "copper", 1, 20, "სპილენძის ფირფიტა მჭირდება. სათავსოში უნდა იყოს. მომიტან?", "გმადლობ! ახლა ბატარეას ორი სხვადასხვა ლითონი ექნება."),
                    R("nika_lemons", "deliver", "lemon", 2, 18, "სათბურიდან ორი ლიმონი მჭირდება. ძველები უკვე გამოშრა.", "კარგი ლიმონებია. ამათით ბატარეა იმუშავებს."),
                    R("nika_particles", "stat", "activity:particles", 1, 25, "ნაწილაკების დამჭერი ერთხელ სცადე და მითხარი, როგორ მოძრაობს ელექტრონები.", "ანუ ელექტრონები თუთიიდან გარე სადენით მიდის. ახლა გასაგებია.", "fact:battery"),
                    R("nika_solve", "solved", "solved", 3, 15, "სამი რეაქცია ამოხსენი. ბაზრობამდე ერთად ვივარჯიშოთ.", "კარგია! ხვალაც ასე ვივარჯიშოთ."),
                }
            },
            new ClassmateDef
            {
                ID = "mariam", Name = "მარიამი", Genitive = "მარიამის", Role = "მინერალების კოლექციონერი", Voice = 1.12f,
                Skin = new Color32(250, 205, 160, 255), Hair = new Color32(140, 80, 50, 255), Shirt = new Color32(120, 170, 200, 255),
                Schedule = new[] { ("reading", new Vector2(-4, 1)), ("exhibition", new Vector2(-2, -1.5f)), ("", Vector2.zero) },
                Activities = new[] { "ლუპით ქვას ვათვალიერებ", "კატალოგს ვავსებ", "კრისტალის წახნაგებს ვითვლი" },
                SmallTalk = new[] { "იცი, რომ ფლუორიტი ზოგჯერ ულტრაიისფერ შუქზე ანათებს?", "ბაბუაჩემი კავკასიონზე მინერალებს აგროვებდა. მისი ყუთი ახლა ჩემთანაა.", "კრისტალის ფორმა ატომების განლაგებაზე მიგვანიშნებს." },
                Story = new[]
                {
                    new StoryBeat(0, "", "გამარჯობა. მარიამი ვარ, მინერალებს ვაგროვებ.", "ბევრს მოსაწყენი ჰგონია, მაგრამ ყველა ქვას თავისი ისტორია აქვს."),
                    new StoryBeat(5, "mineral:quartz", "ეს კვარცია, SiO2. ძალიან გავრცელებული და ლამაზი მინერალია.", "შენთვის მოვიტანე, კოლექცია რომ დაიწყო."),
                    new StoryBeat(15, "", "ბაბუას ყუთში ერთ ნიმუშს წარწერა წაშლილი აქვს. არ ვიცი, რა არის.", "ძმარზე შიშინებს. იქნებ კალციტია? უცნობი ნიმუშის კვლევით შეგვიძლია შევამოწმოთ."),
                    new StoryBeat(30, "mineral:amethyst", "კალციტი ყოფილა! ძმარში ნახშირორჟანგი გამოიყო.", "ეს ამეთვისტო ჩემი საყვარელი ქვაა. მინდა, შენთან იყოს."),
                    new StoryBeat(55, "mineral:malachite", "გადავწყვიტე, ბაზრობაზე ბაბუას კოლექცია გამოვფინო. ცოტა ვღელავ.", "მადლობა, რომ ყოველთვის მისმენ. ეს მალაქიტი შენთვისაა."),
                    new StoryBeat(60, "", "ბაბუა ბაზრობაზე მოვა და თავის კოლექციას პირველად ნახავს ვიტრინაში.", "ყველა ქვას წარწერა გავუკეთე. ერთზე შენი სახელიც წერია — შენ ხომ დამეხმარე."),
                },
                Requests = new[]
                {
                    R("mariam_salt", "deliver", "salt", 1, 15, "მარილი მომიტანე. ჰალიტის კრისტალების გაზრდა მინდა.", "ვნახოთ, კუბური კრისტალები გამოვა თუ არა.", "mineral:halite"),
                    R("mariam_analysis", "stat", "activity:analysis", 1, 22, "ანალიზის სადგურზე ერთი ნიმუში ამოიცანი. მინდა, ვნახო, როგორ კეთდება.", "ხსნადობის ტესტი ძალიან გამოსადეგია. ახლა ჩემს ნიმუშებსაც შევამოწმებ.", "mineral:gypsum"),
                    R("mariam_crystal", "collect", "sample:crystal", 1, 30, "თუ შაბის კრისტალს გაზრდი, მაჩვენე. ჩემს კოლექციაში ასეთი არ მაქვს.", "რა სწორი წახნაგები აქვს! ნელი გაციება ნამდვილად მუშაობს."),
                    R("mariam_read", "stat", "read", 1, 12, "კითხვის კუთხეში ერთი წიგნი წაიკითხე და მერე მომიყევი.", "საინტერესოა. ყოველდღე რაღაც ახალს ვსწავლობთ."),
                }
            },
            new ClassmateDef
            {
                ID = "giorgi", Name = "გიორგი", Genitive = "გიორგის", Role = "ცდების ეშინია • ფრთხილია", Voice = 0.95f,
                Skin = new Color32(200, 150, 110, 255), Hair = new Color32(40, 30, 30, 255), Shirt = new Color32(140, 190, 120, 255),
                Schedule = new[] { ("classroom", SchoolLayout.P(29.5f, -3)), ("reading", new Vector2(4.5f, 1.4f)), ("", Vector2.zero) },
                Activities = new[] { "უსაფრთხოების წესებს ვკითხულობ", "სათვალეს ვიწმენდ", "ცდისთვის ვემზადები" },
                SmallTalk = new[] { "ხალათი და სათვალე. ხალათი და სათვალე. არ უნდა დამავიწყდეს.", "ერთხელ ქაფი გადმოვიდა და მთელმა კლასმა გაიცინა. მას შემდეგ ცოტა მეშინია.", "მასწავლებელი ამბობს, რომ შეცდომა სწავლის ნაწილია. ვცდილობ, დავიჯერო." },
                Story = new[]
                {
                    new StoryBeat(0, "", "გამარჯობა. მე გიორგი ვარ. ცდების წინ ძალიან ვნერვიულობ.", "სულ მგონია, რომ რაღაც არასწორად წავა."),
                    new StoryBeat(5, "", "შენ ცდებს ისე მშვიდად ატარებ. როგორ ახერხებ?", "იქნებ ერთხელ ერთად ვცადოთ რამე პატარა და უსაფრთხო?"),
                    new StoryBeat(15, "", "გუშინ ქაფი ამომივიდა, მაგრამ სასაცილო იყო და სულაც არ იყო საშიში.", "ქეთევანმა მაჩვენა, როგორ დავასუფთავო. თურმე შეცდომაზეც ვსწავლობთ."),
                    new StoryBeat(30, "", "პირველად თვითონ ჩავატარე ნეიტრალიზაცია. pH შვიდი გამოვიდა!", "მადლობა, რომ არასდროს დამცინე."),
                    new StoryBeat(55, "", "ბაზრობისთვის უსაფრთხოების სტენდს ვამზადებ. მინდა, სხვებსაც აღარ ეშინოდეთ.", "შენ დამეხმარე, რომ უფრო თამამი გავმხდარიყავი."),
                    new StoryBeat(60, "", "დღეს პირველკლასელებს ცდა ვაჩვენე. ხელები სულ არ მიკანკალებდა!", "ერთმა მკითხა, როგორ არ გეშინიაო. ვუთხარი: მეშინოდა, მაგრამ კარგი მეგობარი მყავს."),
                },
                Requests = new[]
                {
                    R("giorgi_any", "stat", "activity:any", 1, 15, "ერთი ცდა ჩაატარე და მერე მითხარი, როგორ ჩაიარა.", "ხედავ? ყველაფერი რიგზეა. შემდეგ ჯერზე იქნებ მეც ვცადო."),
                    R("giorgi_clean", "stat", "clean", 1, 15, "თუ რამე დაიღვრება, დაასუფთავე და მაჩვენე, როგორ გააკეთე.", "ანუ ჯერ ვასუფთავებთ და მერე ვაგრძელებთ. ეს შემიძლია!"),
                    R("giorgi_solve", "solved", "solved", 2, 12, "ორი რეაქცია ამოხსენი. ქაღალდზე დაწერილი რეაქციის არ მეშინია.", "მადლობა! ქაღალდიდან ჭიქამდე ერთი ნაბიჯია, არა?"),
                    R("giorgi_safety", "collect", "fact:rust", 1, 15, "კითხვის კუთხეში ჟანგზე წიგნია. წაიკითხავ და მომიყვები?", "ჟანგს წყალიც სჭირდება და ჟანგბადიც. ესე იგი, ველოსიპედი მშრალ ადგილას უნდა შევინახო."),
                }
            },
            new ClassmateDef
            {
                ID = "ana", Name = "ანა", Genitive = "ანას", Role = "ფერებითა და პიგმენტებით დაინტერესებული", Voice = 1.2f,
                Skin = new Color32(245, 200, 170, 255), Hair = new Color32(180, 70, 90, 255), Shirt = new Color32(200, 120, 200, 255),
                Schedule = new[] { ("greenhouse", new Vector2(-4, -2)), ("classroom", SchoolLayout.P(59.5f, -2)), ("hallway", SchoolLayout.Hall(6, 1)) },
                Activities = new[] { "ფურცლებს ვაგროვებ", "ფერებს ვურევ", "ესკიზს ვხატავ" },
                SmallTalk = new[] { "იისფერი ჩემი საყვარელი ფერია. ის წითელი კომბოსტოს წვენშიც არის.", "ძველად ლურჯი საღებავი ძალიან ძვირი ღირდა.", "ფერი სინათლისა და ნივთიერების ურთიერთქმედების შედეგია." },
                Story = new[]
                {
                    new StoryBeat(0, "", "გამარჯობა! ანა ვარ. ქიმიით ფერების გამო დავინტერესდი.", "მინდა გავიგო, საიდან ჩნდება ბუნებაში ამდენი ფერი."),
                    new StoryBeat(5, "", "იცი, რომ ზოგი ყვავილის ფერი ნიადაგის pH-ზეა დამოკიდებული? ჰორტენზია ცისფერი ან ვარდისფერი შეიძლება იყოს.", "ძალიან საინტერესოა."),
                    new StoryBeat(15, "fact:colour", "ფოიერვერკის ფერებს ლითონები იძლევა: სტრონციუმი წითელს, სპილენძი მწვანე-ცისფერს.", "ოდესმე ფერადი ალი მინდა ვნახო. რა თქმა უნდა, მასწავლებელთან ერთად."),
                    new StoryBeat(30, "", "ფერცვალებადი ხსნარი გავაკეთე. ძალიან ლამაზი გამოვიდა.", "წითელი, იისფერი, ლურჯი, მწვანე... ყველა ფერი ერთ ჭიქაში."),
                    new StoryBeat(55, "", "ბაზრობისთვის ბუნებრივი საღებავების პალიტრის გაკეთება მინდა. დამეხმარები?", "შენთან ერთად მუშაობა ძალიან მომწონს."),
                    new StoryBeat(60, "", "პალიტრა მზადაა: კომბოსტოს იისფერი, ჭარხლის წითელი, კურკუმის ყვითელი.", "ბაზრობის აბრა ამ საღებავებით დავხატე. შენი ლაბორატორიაც იქ არის!"),
                },
                Requests = new[]
                {
                    R("ana_flowers", "deliver", "flowers", 2, 16, "სათბურიდან ყვავილის ფურცლები მომიტანე. ბუნებრივი პიგმენტი მჭირდება.", "ვარდისფერი ანთოციანები! სწორედ ეს მჭირდებოდა."),
                    R("ana_cabbage", "deliver", "cabbage", 1, 16, "წითელი კომბოსტო მჭირდება. მერე აგიხსნი, რისთვის.", "ახლა ინდიკატორს მოვამზადებ."),
                    R("ana_valve", "stat", "activity:valve", 1, 22, "დოზირების სარქველით ფერი მიზნამდე მიიყვანე. მე ხელი მიკანკალებს.", "რა ზუსტად გამოგივიდა! ეს მწვანე ჩემს ნახატს მოუხდება."),
                    R("ana_photo", "collect", "photo:colour", 1, 30, "ფერცვალებადი ხსნარის ფოტო მინდა ჩემი ალბომისთვის.", "მადლობა! ამ ფოტოს კედელზე დავკიდებ."),
                }
            },
            new ClassmateDef
            {
                ID = "luka", Name = "ლუკა", Genitive = "ლუკას", Role = "შეჯიბრი უყვარს • ბაზრობისთვის ემზადება", Voice = 0.9f,
                Skin = new Color32(240, 190, 150, 255), Hair = new Color32(220, 180, 90, 255), Shirt = new Color32(80, 110, 190, 255),
                Schedule = new[] { ("exhibition", new Vector2(4, -1)), ("classroom", SchoolLayout.P(45, -12)), ("exhibition", new Vector2(-4, -2)) },
                Activities = new[] { "ჩემს ქულებს ვითვლი", "პრეზენტაციას ვიმეორებ", "წამზომით ვვარჯიშობ" },
                SmallTalk = new[] { "ამ კვირის ბაზრობაზე პირველი ადგილის აღება მინდა. წინასწარ გეუბნები.", "ჩემი რეკორდი ზედიზედ თორმეტი სწორი პასუხია. სცადე, გადააჭარბო.", "მწვრთნელი მეუბნება, რომ კარგი შედეგისთვის ყოველდღე უნდა ივარჯიშო." },
                Story = new[]
                {
                    new StoryBeat(0, "", "ახალი ხარ? მე ლუკა ვარ. სამეცნიერო ბაზრობაზე ორჯერ გავიმარჯვე.", "იმედია, კარგი მეტოქე იქნები."),
                    new StoryBeat(5, "", "შენი პროექტი ვნახე. ცუდი არ იყო.", "მაგრამ ჩემი უკეთესი იქნება."),
                    new StoryBeat(15, "", "გუშინ ჩემი ცდა ყველას თვალწინ ჩავარდა.", "არავის ვეუბნები, მაგრამ ზოგჯერ ძალიან ვღელავ, რომ პირველი ვერ ვიქნები."),
                    new StoryBeat(30, "", "იცი, შენთან შეჯიბრი საინტერესოა. მარტო რომ ვმუშაობ, ნაკლებს ვსწავლობ.", "მოდი, ბაზრობამდე ერთმანეთის პროექტები შევამოწმოთ."),
                    new StoryBeat(55, "award:competition", "კლასის შეჯიბრში ორივემ ერთნაირი ქულა ავიღეთ. ორი გამარჯვებული. მომწონს.", "ეს ჯილდო ორივესია. თუმცა მომავალ კვირას მაინც გაჯობებ!"),
                    new StoryBeat(60, "", "წელს ბაზრობაზე გამარჯვებაზე აღარ ვფიქრობ. კარგი, ცოტას მაინც ვფიქრობ.", "თუ შენ მოიგებ, პირველი მე დაგიკრავ ტაშს. ოღონდ არავის უთხრა!"),
                },
                Requests = new[]
                {
                    R("luka_solve", "solved", "solved", 5, 25, "შეჯიბრი: ხუთი რეაქცია ამოხსენი, მე კი ჩემს ხუთს ამოვხსნი.", "სწრაფი ხარ. შემდეგ ჯერზე ათი იყოს!"),
                    R("luka_balance", "stat", "activity:balance", 1, 22, "დაბალანსების დაფაზე ივარჯიშე და ნახე, რამდენად სწრაფი ხარ.", "ცუდი არ არის. ჩემი რეკორდი მაინც ჩემია."),
                    R("luka_project", "stat", "projects", 1, 35, "ერთი კვლევითი პროექტი დაასრულე. მინდა, ვნახო, რას აკეთებ.", "კარგი პროექტია. ბაზრობაზე საინტერესო შეჯიბრი იქნება."),
                    R("luka_compare", "stat", "activity:compare", 1, 22, "რეაქციების შედარებისას გამოიცანი, რომელი უფრო სწრაფია. მე სამივე გამოვიცანი.", "ტემპერატურა რეაქციას აჩქარებს. ეს ჩემი საიდუმლო იყო."),
                }
            },
            new ClassmateDef
            {
                ID = "ketevan", Name = "ქეთევანი", Genitive = "ქეთევანის", Role = "ლაბორანტი • სათავსოზე ზრუნავს", Voice = 1.05f,
                Skin = new Color32(230, 185, 150, 255), Hair = new Color32(90, 60, 110, 255), Shirt = new Color32(235, 235, 235, 255),
                Schedule = new[] { ("storage", new Vector2(-3, 1)), ("hallway", SchoolLayout.Hall(11, 1)), ("storage", new Vector2(-3, 1)) },
                Activities = new[] { "ბოთლებს წარწერებს ვაკრავ", "მარაგს ვითვლი", "ჭურჭელს ვრეცხავ" },
                SmallTalk = new[] { "ყველა ბოთლს წარწერა უნდა ჰქონდეს. ეს ჩემი მთავარი წესია.", "დილით ყველა ნიჟარა შევამოწმე. სუფთა ლაბორატორიაში მუშაობა უფრო ადვილია.", "თუ რამე დაგჭირდება, აქ ვარ. ოღონდ თაროებზე წესრიგი არ დაარღვიო." },
                Story = new[]
                {
                    new StoryBeat(0, "", "გამარჯობა, მე ქეთევანი ვარ, ლაბორანტი. სათავსოზე მე ვზრუნავ.", "ყოველდღე აქ მასალები დაგხვდება. უბრალოდ თაროსთან მიდი."),
                    new StoryBeat(5, "sample", "მასწავლებელმა მთხოვა, უცნობი ნიმუში მოგცე. ამოიცნობ?", "ტესტები გამოიყენე და არაფერი გასინჯო. ეს ფხვნილი საჭმელი არ არის!"),
                    new StoryBeat(15, "", "ოცი წელია, ამ სკოლაში ვმუშაობ. ერთხელ ერთმა მოსწავლემ ჭერამდე ქაფი ააყენა.", "ახლა ის ქიმიის პროფესორია. ამიტომ შეცდომების ნუ შეგეშინდება."),
                    new StoryBeat(30, "", "შენი ლაბორატორია ერთ-ერთი ყველაზე მოწესრიგებულია. ინსპექციაზე ამას მასწავლებელსაც ვეტყვი.", "მადლობა, რომ წესრიგს იცავ."),
                    new StoryBeat(55, "mineral:fluorite", "ეს ფლუორიტი ჩემი პირველი კოლექციიდანაა. ულტრაიისფერ შუქზე ანათებს.", "შენგან კარგი მეცნიერი დადგება. დარწმუნებული ვარ."),
                    new StoryBeat(60, "", "ბაზრობის წინ სათავსო სულ ცარიელდება. წელს ყველა შენს ცდებს იმეორებს!", "ოც წელიწადში ბევრი მოსწავლე მინახავს. შენნაირი ცნობისმოყვარე — ცოტა."),
                },
                Requests = new[]
                {
                    R("ketevan_clean", "stat", "clean", 2, 18, "ორი უვნებელი ავარია დაასუფთავე. ძველი წესია: დაღვარე, მოწმინდე, ისწავლე.", "კარგია. ასე შენი ლაბორატორია სუფთა იქნება."),
                    R("ketevan_water", "stat", "water", 1, 15, "სათბურის მცენარეები მორწყე, თორემ ანა ინერვიულებს.", "მადლობა! მცენარეები უკვე უკეთ გამოიყურება."),
                    R("ketevan_tap", "deliver", "vinegar", 1, 12, "ცოტა ძმარი მომიტანე, ჩაიდნის ნადები უნდა მოვაშორო.", "ძმარი კალციუმის კარბონატს ხსნის. მადლობა!", "fact:catalyst"),
                    R("ketevan_any", "stat", "activity:any", 2, 18, "შენს ლაბორატორიაში ორი ცდა ჩაატარე. ხელსაწყოები გამოსაყენებლადაა.", "სწორია. აღჭურვილობა მაშინ გამოგადგება, როცა მას იყენებ."),
                }
            },
            new ClassmateDef
            {
                ID = "levani", Name = "პროფესორი ლევანი", Genitive = "პროფესორ ლევანის", Role = "მოგზაური მკვლევარი • ხუთშაბათს და პარასკევს", Voice = 0.7f, Visitor = true,
                Skin = new Color32(220, 170, 130, 255), Hair = new Color32(200, 200, 205, 255), Shirt = new Color32(110, 90, 60, 255),
                Schedule = new[] { ("exhibition", new Vector2(8, 1)), ("exhibition", new Vector2(8, 1)), ("exhibition", new Vector2(8, 1)) },
                Activities = new[] { "რუკას ვათვალიერებ", "ნიმუშებს ვალაგებ", "ჩანაწერებს ვაკეთებ" },
                SmallTalk = new[] { "ახლახან ბორჯომიდან დავბრუნდი. იქაური მინერალური წყალიც ხსნარია.", "ყოველი მოგზაურობიდან ახალი ნიმუში მომაქვს.", "მეცნიერისთვის ცნობისმოყვარეობა ყველაზე მნიშვნელოვანია." },
                Story = new[]
                {
                    new StoryBeat(0, "", "გამარჯობა, ახალგაზრდა კოლეგა! მე პროფესორი ლევანი ვარ, მოგზაური მკვლევარი.", "ხუთშაბათობით და პარასკევობით აქ ვარ და იშვიათ ნიმუშებს ვყიდი."),
                    new StoryBeat(10, "fact:helium", "იცი, რომ ჰელიუმი ჯერ მზის სპექტრში აღმოაჩინეს და მხოლოდ მერე დედამიწაზე?", "ეს ფაქტი შენს კოლექციას დაამატე."),
                    new StoryBeat(30, "", "ამ სკოლაში შენზე ბევრს ლაპარაკობენ. შენი ნაშრომები მომწონს.", "ერთ დღეს შეიძლება ექსპედიციაშიც წაგიყვანო."),
                    new StoryBeat(35, "", "ექსპედიციიდან ახალი ამბავი მაქვს: მღვიმის კედლები თეთრი კრისტალებით იყო დაფარული.", "კალციტი წვეთ-წვეთ იზრდება. ერთ სანტიმეტრს ასობით წელი სჭირდება."),
                    new StoryBeat(40, "", "მთაში ერთი და იგივე ყვავილი სხვადასხვა ნიადაგზე სხვადასხვა ფერისაა.", "შენს სათბურშიც დააკვირდი: ნიადაგი მცენარეს ბევრ რამეს კარნახობს."),
                    new StoryBeat(45, "", "ბაზრობის ჟიურიში დამპატიჟეს. ნუ გეშინია, მკაცრი არ ვარ.", "რაც უნდა მოხდეს, შემდეგ ექსპედიციაში ერთი ადგილი შენთვის მაქვს."),
                },
                Requests = new RequestDef[0]
            },
        };

        /// <summary>Levani is in the exhibition hall on his days once it is open; otherwise he waits by the hallway noticeboard.</summary>
        public static bool Here(ClassmateDef def) => !def.Visitor || SchoolCalendar.ResearcherVisiting && SchoolAreas.Unlocked("exhibition");

        public static ClassmateDef Get(string id) => All.FirstOrDefault(c => c.ID == id) ?? LabUpstairs.Newcomer(id);
        private static GameSaveData Data => GameSaveManager.Instance.Data;
        public static NpcProgress State(string id)
        {
            foreach (var known in Data.npcs) if (known.id == id) return known; // every classmate asks each second: no closures
            var state = new NpcProgress { id = id };
            Data.npcs.Add(state);
            return state;
        }
        public static readonly string[] FriendshipNames = { "უცნობი", "ნაცნობი", "მეგობარი", "ახლო მეგობარი", "საუკეთესო მეგობარი" };
        public static readonly int[] FriendshipSteps = { 0, 10, 30, 60, 90 };
        public static int Level(NpcProgress state) { int level = 0; for (int i = 0; i < FriendshipSteps.Length; i++) if (state.friendship >= FriendshipSteps[i]) level = i; return level; }

        /// <summary>Today's visitor to the player's lab while they are inside it: one friend (level 2+), picked by the day; null without friends.</summary>
        public static ClassmateDef LabVisitor()
        {
            // Seven classmates ask within the same second; one answer serves them all.
            float age = Time.unscaledTime - visitorAt;
            if (age >= 0 && age < 1) return visitor;
            visitorAt = Time.unscaledTime;
            friends.Clear();
            foreach (var d in All) if (!d.Visitor && d.ID != "ketevan" && Level(State(d.ID)) >= 2) friends.Add(d);
            int day = 0;
            foreach (char c in LabProgress.Today) day += c;
            return visitor = friends.Count == 0 ? null : friends[day % friends.Count];
        }
        private static readonly List<ClassmateDef> friends = new List<ClassmateDef>();
        private static ClassmateDef visitor;
        private static float visitorAt = -1;
        /// <summary>What a visiting friend says about the lab: one placed piece, named.</summary>
        public static string LabComment(ClassmateDef def, string name)
        {
            var placed = Data.labPlacements.Select(p => Array.Find(PersonalLab.Catalog, c => c.ID == p.itemID)).Where(c => c != null).ToList();
            if (placed.Count == 0) return "სტუმრად მოვედი, " + name + "! შენი ლაბორატორია ძალიან მყუდროა.";
            var item = placed[(LabProgress.Today.Sum(c => c) + def.ID.Length) % placed.Count];
            return "სტუმრად მოვედი, " + name + "! შენი „" + item.Name + "“ ძალიან მომწონს.";
        }

        /// <summary>One story beat a chapter: the first in chapter 1, the sixth in chapter 6.</summary>
        private static bool ChapterReady(NpcProgress state) => Data.chapter > state.story;

        public static bool StoryReady(ClassmateDef def, NpcProgress state) =>
            state.story < def.Story.Length && ChapterReady(state) && state.friendship >= def.Story[state.story].Friendship && state.lastStoryDay != LabProgress.Today;

        public static int Progress(RequestDef request, NpcProgress state)
        {
            switch (request.Kind)
            {
                case "deliver": return LabProgress.Has(request.Key);
                case "solved": return Data.totalQuizzesSolved - state.requestStart;
                case "stat": return LabProgress.Stat(request.Key) - state.requestStart;
                case "collect": return LabProgress.Owns(request.Key) ? 1 : 0;
                default: return 0;
            }
        }
        public static RequestDef Request(ClassmateDef def, NpcProgress state) 
        {
            foreach (var r in def.Requests) if (r.ID == state.requestID) return r;
            return null;
        }
        public static bool RequestDone(ClassmateDef def, NpcProgress state)
        {
            var request = Request(def, state);
            return request != null && Progress(request, state) >= request.Count;
        }

        // ---------------- conversation ----------------

        public static void Talk(LabGame game, SchoolNPC npc)
        {
            var def = npc.Def;
            var state = State(def.ID);
            var dialogue = game.Dialogue;
            string today = LabProgress.Today;
            string name = string.IsNullOrWhiteSpace(Data.playerName) ? "მეგობარო" : Data.playerName;
            Missions.Set("met_classmate");
            bool firstToday = state.lastTalkDay != today;
            if (firstToday) { state.lastTalkDay = today; AddFriendship(state, 2); GameSaveManager.Instance.Commit(); }
            string greeting = SchoolCalendar.Part == DayPart.Morning ? "დილა მშვიდობისა" : SchoolCalendar.Part == DayPart.Afternoon ? "გამარჯობა" : "საღამო მშვიდობისა";
            dialogue.Converse(npc, def.Name + " • " + FriendshipNames[Level(state)], () =>
                dialogue.Line(() => Menu(game, npc), npc.Visiting ? LabComment(def, name)
                    : !Here(def) ? greeting + "! ექსპედიციისთვის ვემზადები. დარბაზში მალე დავბრუნდები — ხუთშაბათს და პარასკევს."
                    : Level(state) >= 2 ? greeting + ", " + name + "! რა კარგია, რომ მოხვედი." : greeting + "! " + Activity(def) + "."));
        }

        private static string Activity(ClassmateDef def) => "ახლა " + def.Activities[(SchoolCalendar.Now.Hour + DateTime.Now.Minute / 20) % def.Activities.Length];

        private static void Menu(LabGame game, SchoolNPC npc)
        {
            var def = npc.Def;
            var state = State(def.ID);
            var dialogue = game.Dialogue;
            var options = new List<(string, Action)>();
            options.Add((StoryReady(def, state) ? "როგორ ხარ? (ახალი ამბავი)" : "როგორ ხარ?", () => Chat(game, npc)));
            if (def.Requests.Length > 0)
                options.Add((RequestDone(def, state) ? "თხოვნა შევასრულე" : state.requestID != "" ? "შენი თხოვნა" : "რამე ხომ არ გჭირდება?", () => Requests(game, npc)));
            if (def.ID == "ketevan") options.Add(("ნიმუში მჭირდება", () => Sample(game, npc)));
            if (def.ID == "ketevan" && Opening.Beat >= Opening.Beats.Done) options.Add(("ხელსაწყოები", () => { dialogue.End(); LabStage.Instance.Catalogue(); }));
            if (def.ID == "levani" && Here(def)) options.Add(("რას ყიდით?", () => Shop(game, npc)));
            options.Add(("ჩვენი მეგობრობა", () => { dialogue.End(); FriendCard(def); }));
            options.Add(("ნახვამდის", () => dialogue.Line(dialogue.End, "კარგი, მერე ვილაპარაკოთ!")));
            dialogue.Offer("რაზე ვილაპარაკოთ?", options.ToArray());
        }

        /// <summary>The classmate card (05 §5.19): portrait, hearts, what they are like, their request and what comes next.</summary>
        public static void FriendCard(ClassmateDef def)
        {
            var state = State(def.ID);
            var lines = new List<string> { def.Role };
            var request = Request(def, state);
            if (request != null) lines.Add("თხოვნა: " + request.Ask);
            var mystery = Mysteries.All.FirstOrDefault(m => m.Owner == def.Name && !m.Solved);
            if (mystery != null) lines.Add("საიდუმლო: " + mystery.Title + (mystery.Open ? "" : " (2 გულზე გაგიმხელს)"));
            lines.Add(StoryReady(def, state) ? "ახალი ამბავი აქვს შენთვის!" : state.story < def.Story.Length ? "რაც უფრო დაუმეგობრდები, მით მეტს მოგიყვება." : "ყველა ამბავი უკვე მოგიყვა.");
            var window = CompletionCard.Show(def.Name, string.Join("\n", lines), "კარგი", null);
            var face = LabUI.Object(window.Body, "პორტრეტი", typeof(UnityEngine.UI.Image)).GetComponent<UnityEngine.UI.Image>();
            face.sprite = Portraits.Get(def.ID, Mood.Neutral, false); face.preserveAspect = true; face.raycastTarget = false;
            LabUI.Size(face.gameObject, 128);
            face.transform.SetSiblingIndex(0);
            var hearts = LabUI.Row(window.Body, "გულები", 8);
            hearts.childAlignment = TextAnchor.MiddleCenter;
            LabUI.Size(hearts.gameObject, 40);
            hearts.transform.SetSiblingIndex(2); // under the name
            for (int i = 0; i < FriendshipSteps.Length; i++)
                LabUI.Size(LabUI.Icon(hearts.transform, LabIcon.Heart, new Color(1, 1, 1, i <= Level(state) && state.friendship > 0 ? 1 : 0.2f)).gameObject, 40, 40, 0);
        }

        private static void Chat(LabGame game, SchoolNPC npc)
        {
            var def = npc.Def; var state = State(def.ID); var dialogue = game.Dialogue;
            if (StoryReady(def, state))
            {
                var beat = def.Story[state.story];
                state.story++; state.lastStoryDay = LabProgress.Today;
                AddFriendship(state, 4);
                string gift = "";
                if (!string.IsNullOrEmpty(beat.Gift))
                {
                    if (beat.Gift == "sample") { LabProgress.Give("sample", 1); gift = "მიიღე: უცნობი ნიმუში"; }
                    else if (LabProgress.Collect(beat.Gift)) gift = "საჩუქარი: " + LabProgress.Catalog.FirstOrDefault(c => c.ID == beat.Gift)?.Name;
                }
                GameSaveManager.Instance.Commit();
                var lines = beat.Lines.ToList();
                if (state.story < def.Story.Length) lines.Add("(" + def.Genitive + " ამბავი სხვა დღეს გაგრძელდება.)");
                dialogue.Line(() => Reply(game, npc), lines.ToArray());
                if (gift.Length > 0) game.HUD.Notify(gift);
                return;
            }
            string line = def.SmallTalk[UnityEngine.Random.Range(0, def.SmallTalk.Length)];
            string later = state.story < def.Story.Length ? "" : "";
            if (state.story < def.Story.Length && state.lastStoryDay == LabProgress.Today) later = "ხვალ მოდი, კიდევ რაღაცას მოგიყვები.";
            else if (state.story < def.Story.Length && !ChapterReady(state)) later = "შემდეგი გამოფენის მერე კიდევ რაღაცას მოგიყვები.";
            else if (state.story < def.Story.Length) later = "როცა უკეთ გავიცნობთ ერთმანეთს, მეტს მოგიყვები.";
            dialogue.Line(() => Menu(game, npc), later.Length > 0 ? new[] { line, later } : new[] { line });
        }

        /// <summary>After a story beat the player answers: ask for more (a small-talk line) or say they are glad to hear it.</summary>
        private static void Reply(LabGame game, SchoolNPC npc)
        {
            var def = npc.Def; var state = State(def.ID); var dialogue = game.Dialogue;
            void Answer(Action then) { AddFriendship(state, 1); GameSaveManager.Instance.Commit(); then(); }
            dialogue.Offer("რას ეტყვი?",
                ("ძალიან საინტერესოა! კიდევ მომიყევი.", () => Answer(() =>
                    dialogue.Line(() => Menu(game, npc), def.SmallTalk[UnityEngine.Random.Range(0, def.SmallTalk.Length)]))),
                ("მიხარია, რომ ამას მიყვები.", () => Answer(() =>
                {
                    Emotes.Show(npc.transform, EmoteKind.Heart);
                    dialogue.Line(() => Menu(game, npc), "მადლობა, რომ მისმენ! ეს ბევრს ნიშნავს ჩემთვის.");
                })));
        }

        private static void Requests(LabGame game, SchoolNPC npc)
        {
            var def = npc.Def; var state = State(def.ID); var dialogue = game.Dialogue;
            var request = Request(def, state);
            if (request != null)
            {
                if (RequestDone(def, state))
                {
                    if (request.Kind == "deliver") LabProgress.Take(request.Key, request.Count);
                    Data.chemCoins += request.Coins;
                    AddFriendship(state, request.Friendship);
                    LabProgress.AddReputation(request.Reputation);
                    state.requestsDone++; state.requestID = ""; state.lastRequestDay = LabProgress.Today;
                    LabProgress.CountStat("requests");
                    if (LabProgress.Stat("requests") >= 5) LabProgress.Collect("badge:helper");
                    if (!string.IsNullOrEmpty(request.Gift)) LabProgress.Collect(request.Gift);
                    GameSaveManager.Instance.Commit();
                    AudioManager.Instance?.Coin();
                    dialogue.Line(() => Menu(game, npc), request.Thanks, "+" + request.Coins + " ქიმქოინი • მეგობრობა გაიზარდა.");
                    return;
                }
                dialogue.Line(() => Menu(game, npc), request.Ask, "ჯერჯერობით: " + Mathf.Min(Progress(request, state), request.Count) + " / " + request.Count + ".");
                return;
            }
            if (state.lastRequestDay == LabProgress.Today)
            { dialogue.Line(() => Menu(game, npc), "დღეს უკვე ბევრი დამეხმარე. ხვალ ახალი თხოვნა მექნება!"); return; }
            // "Solve N questions" waits for the quiz desk to open; until then the next other request comes first.
            var next = Enumerable.Range(0, def.Requests.Length).Select(k => def.Requests[(state.requestsDone + k) % def.Requests.Length])
                .FirstOrDefault(r => r.Kind != "solved" || QuizScreen.DeskOpen) ?? def.Requests[state.requestsDone % def.Requests.Length];
            dialogue.Line(null, next.Ask);
            dialogue.Offer("დამეხმარები? (+" + next.Coins + " ქიმქოინი)",
                ("რა თქმა უნდა!", () =>
                {
                    state.requestID = next.ID;
                    state.requestStart = next.Kind == "solved" ? Data.totalQuizzesSolved : next.Kind == "stat" ? LabProgress.Stat(next.Key) : 0;
                    GameSaveManager.Instance.Commit();
                    game.HUD.Notify(def.Genitive + " თხოვნა: " + next.Ask);
                    dialogue.Line(() => Menu(game, npc), "მადლობა! როცა მზად იქნები, მომაკითხე.");
                }),
                ("მოგვიანებით", () => Menu(game, npc)));
        }

        private static void Sample(LabGame game, SchoolNPC npc)
        {
            var dialogue = game.Dialogue;
            string key = "ketevan_sample:" + LabProgress.Today;
            if (Data.claimedEvents.Contains(key)) { dialogue.Line(() => Menu(game, npc), "დღეს უკვე მოგეცი ნიმუში. ხვალ ახალს მოგიმზადებ."); return; }
            Data.claimedEvents.Add(key);
            LabProgress.Give("sample", 1);
            GameSaveManager.Instance.Commit();
            dialogue.Line(() => Menu(game, npc), "აი, ახალი უცნობი ნიმუში. წარწერა არ აქვს, ამიტომ ფრთხილად გამოიკვლიე.");
        }

        public static readonly (string id, string name, int price)[] Wares =
        {
            ("mineral:fluorite", "ფლუორიტი", 30), ("mineral:malachite", "მალაქიტი", 35), ("mineral:pyrite", "პირიტი", 30),
            ("mineral:amethyst", "ამეთვისტო", 40), ("decor:mineral_case", "მინერალების ყუთი (დეკორაცია)", 80), ("cosmetic:hat_researcher", "მკვლევრის ქუდი", 60),
        };

        private static void Shop(LabGame game, SchoolNPC npc)
        {
            var dialogue = game.Dialogue;
            var options = Wares.Where(w => !Owned(w.id)).Take(5).Select(w => (w.name + " • " + w.price, (Action)(() => Buy(game, npc, w.id, w.name, w.price)))).ToList();
            options.Add(("არაფერი, მადლობა", () => Menu(game, npc)));
            dialogue.Offer(options.Count == 1 ? "ყველაფერი უკვე შენია. შემდეგ კვირას ახალს მოვიტან." : "ეს ნიმუშები ექსპედიციებიდან ჩამოვიტანე. რა მოგწონს?", options.ToArray());
        }
        private static bool Owned(string id) =>
            id.StartsWith("decor:") ? Data.ownedLabItems.Contains(id.Substring(6)) : id.StartsWith("cosmetic:") ? Data.unlockedCosmeticIDs.Contains(id.Substring(9)) : LabProgress.Owns(id);
        private static void Buy(LabGame game, SchoolNPC npc, string id, string name, int price)
        {
            var dialogue = game.Dialogue;
            if (Data.chemCoins < price) { dialogue.Line(() => Shop(game, npc), "ქიმქოინები არ გყოფნის. არაუშავს, მოგიცდი."); return; }
            Data.chemCoins -= price;
            if (id.StartsWith("decor:")) Data.ownedLabItems.Add(id.Substring(6));
            else if (id.StartsWith("cosmetic:")) Data.unlockedCosmeticIDs.Add(id.Substring(9));
            else LabProgress.Collect(id);
            GameSaveManager.Instance.Commit();
            AudioManager.Instance?.Coin();
            dialogue.Line(() => Shop(game, npc), "კარგი არჩევანია. " + name + " ახლა შენია.");
        }

        private static void AddFriendship(NpcProgress state, int amount)
        {
            state.friendship = Mathf.Min(100, state.friendship + amount);
            if (state.friendship >= 90) LabProgress.Collect("badge:friend");
        }
    }

    /// <summary>A classmate walking the school on a daily schedule.</summary>
    public sealed class SchoolNPC : MonoBehaviour, ISpeaker
    {
        public ClassmateDef Def { get; private set; }
        public bool Talking { get; set; }
        public float Voice => Def.Voice;
        private LabGame game;
        private Animator animator;
        private SpriteRenderer sprite;
        private TMP_Text marker;
        private SpriteRenderer bubble, wish;
        /// <summary>The picture of what this person wants, or null; for checks.</summary>
        public Sprite Wish => bubble != null && bubble.enabled ? wish.sprite : null;
        private GameObject nameTag;
        private Vector2 anchor, target;
        private string area = "";
        private float wait, hop, stride, nextThink, nextGreet;
        /// <summary>In a room right now (classmates are away outside their schedule slots).</summary>
        public bool Present => area != "";
        /// <summary>Visiting the player's personal lab right now.</summary>
        public bool Visiting => area == PersonalLab.Area;
        private static readonly ContactFilter2D Solids = new ContactFilter2D { useTriggers = false };
        private static readonly Collider2D[] Hit = new Collider2D[1];
        private static readonly EmoteKind[] Chatter = { EmoteKind.Note, EmoteKind.Idea, EmoteKind.Question, EmoteKind.Heart, EmoteKind.Wow };
        /// <summary>Turns to someone and stays put for a moment (a partner in a chat).</summary>
        public void Face(Vector2 direction)
        {
            animator.SetFloat(MoveX, direction.x); animator.SetFloat(MoveY, direction.y);
            wait = Mathf.Max(wait, 6f);
        }
        private string goalArea;
        private Vector2 goalTarget, goal;
        private static readonly int MoveX = Animator.StringToHash("MoveX"), MoveY = Animator.StringToHash("MoveY"), IsMoving = Animator.StringToHash("IsMoving");

        /// <summary>Shows a small picture of the wanted thing over the head, beside the marker.</summary>
        private void Want(Sprite picture)
        {
            if (bubble == null)
            {
                if (picture == null) return;
                bubble = LaboratoryArt.Draw(transform, "სურვილი", new Vector2(0.1f, 3), LabSchool.BubbleSprite, 11);
                wish = LaboratoryArt.Draw(bubble.transform, "სურვილის სურათი", Vector2.zero, picture, 12); wish.sprite = null;
                var group = bubble.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>(); group.sortAtRoot = true; group.sortingOrder = 11; // over the furniture behind
            }
            if (wish.sprite == picture && picture != null) return;
            wish.sprite = picture;
            if (picture == null) return;
            var size = picture.bounds.size;
            float scale = Mathf.Min(1, 0.95f / size.x, 0.62f / size.y);
            wish.transform.localScale = new Vector3(scale, scale, 1);
            wish.transform.localPosition = (Vector2)(-picture.bounds.center) * scale;
        }

        public static SchoolNPC Spawn(LabGame lab, ClassmateDef def)
        {
            var root = new GameObject(def.Name, typeof(Rigidbody2D));
            var body = root.GetComponent<Rigidbody2D>(); body.bodyType = RigidbodyType2D.Kinematic; body.simulated = true;
            var visual = new GameObject("Sprite", typeof(SpriteRenderer));
            visual.transform.SetParent(root.transform, false);
            var playerSprite = lab.player.transform.Find("Sprite").GetComponent<SpriteRenderer>();
            var renderer = visual.GetComponent<SpriteRenderer>();
            renderer.sprite = lab.player.GetComponent<PlayerCosmetics>().OriginalFrame;
            var material = new Material(playerSprite.sharedMaterial);
            material.SetColor("_SkinColor", def.Skin); material.SetColor("_HairColor", def.Hair); material.SetColor("_ShirtColor", def.Shirt);
            material.SetFloat("_HasCoat", def.ID == "ketevan" || def.ID == "levani" ? 1 : 0);
            material.SetColor("_CoatColor", def.ID == "levani" ? new Color32(170, 140, 100, 255) : Color.white);
            renderer.sharedMaterial = material;
            var group = root.AddComponent<UnityEngine.Rendering.SortingGroup>(); group.sortingOrder = 7;
            var animator = root.AddComponent<Animator>();
            animator.runtimeAnimatorController = lab.player.GetComponent<Animator>().runtimeAnimatorController;
            NpcHair.Attach(renderer, def.ID); HeadAccessory.Attach(root.transform, renderer, def.ID);
            var shadow = LaboratoryArt.Draw(root.transform, "ჩრდილი", new Vector2(0, 0.05f), PixelArt.Make(18, 6, (x, y) =>
                Mathf.Pow((x - 8.5f) / 8f, 2) + Mathf.Pow((y - 2.5f) / 2.5f, 2) < 1 ? new Color(0.12f, 0.07f, 0.06f, 0.32f) : Color.clear), -1);

            var label = new GameObject("სახელი", typeof(RectTransform), typeof(Canvas));
            label.transform.SetParent(root.transform, false);
            label.transform.localPosition = new Vector3(0, 2.45f);
            label.transform.localScale = Vector3.one / 70f;
            label.GetComponent<RectTransform>().sizeDelta = new Vector2(420, 70);
            label.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            label.GetComponent<Canvas>().sortingOrder = 11;
            var text = LabUI.Text(label.transform, def.Name, 19, Color.white);
            text.alignment = TextAlignmentOptions.Center; text.textWrappingMode = TextWrappingModes.NoWrap;
            LabUI.WorldLabel(text); LabUI.Fill(text.rectTransform);

            var markerCanvas = new GameObject("ნიშანი", typeof(RectTransform), typeof(Canvas));
            markerCanvas.transform.SetParent(root.transform, false);
            markerCanvas.transform.localPosition = new Vector3(0, 3.0f);
            markerCanvas.transform.localScale = Vector3.one / 60f;
            markerCanvas.GetComponent<RectTransform>().sizeDelta = new Vector2(60, 50);
            markerCanvas.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            markerCanvas.GetComponent<Canvas>().sortingOrder = 11;
            var marker = LabUI.Text(markerCanvas.transform, "", 34, LabUI.Gold);
            marker.alignment = TextAlignmentOptions.Center; LabUI.WorldLabel(marker, LabUI.Gold); LabUI.Fill(marker.rectTransform);

            var talk = new GameObject("საუბარი", typeof(BoxCollider2D), typeof(InteractableStation));
            talk.transform.SetParent(root.transform, false);
            var zone = talk.GetComponent<BoxCollider2D>(); zone.size = new Vector2(2.4f, 2.4f); zone.offset = new Vector2(0, 0.4f);
            var station = talk.GetComponent<InteractableStation>();
            station.stationType = StationType.Classmate;
            station.stationPrompt = "[E] " + def.Genitive + "თან საუბარი";
            station.promptHeight = 3.6f;
            station.Initialize(lab);

            var npc = root.AddComponent<SchoolNPC>();
            npc.game = lab; npc.Def = def; npc.animator = animator; npc.sprite = renderer; npc.marker = marker; npc.nameTag = label;
            npc.Reposition(true);
            return npc;
        }

        public void Pulse() => hop = 1;

        private (string area, Vector2 point) Slot()
        {
            if (game.Personal != null && game.Personal.Inside && Classmates.LabVisitor() == Def) return (PersonalLab.Area, new Vector2(0, -1));
            if (Def.Visitor && !Classmates.Here(Def)) return ("hallway", new Vector2(SchoolLayout.HallBoardX, 1.6f));
            return Away ? ("", Vector2.zero) : Def.Schedule[(int)SchoolCalendar.Part];
        }

        /// <summary>Straight to where the schedule says, before anyone sees the empty place.</summary>
        public void Settle() => Reposition(true);

        private void Reposition(bool force)
        {
            var slot = Slot();
            if (!force && slot.area == area && (anchor - slot.point).sqrMagnitude < 0.01f) return;
            bool sameArea = slot.area == area && !force;
            area = slot.area;
            bool present = area != "" && (area == "classroom" || area == PersonalLab.Area || SchoolAreas.Def(area) != null);
            foreach (Transform child in transform) child.gameObject.SetActive(present);
            if (!present) return;
            anchor = slot.point;
            target = anchor;
            if (!sameArea) transform.position = game.Areas.World(area, anchor);
            if (!sameArea && Visiting) Emotes.Show(transform, EmoteKind.Heart, 0.8f);
        }

        private void Update()
        {
            if (game == null || game.Areas == null) return;
            // Schedule and quest-marker checks read the save and the clock (allocating strings);
            // once a second is plenty, movement below still runs every frame.
            if (Time.unscaledTime >= nextThink)
            {
                nextThink = Time.unscaledTime + 1f + UnityEngine.Random.value * 0.2f;
                Reposition(false);
                if (area != "")
                {
                    var state = Classmates.State(Def.ID);
                    string symbol = Talked != null ? "" : ConnectedLab.Active ? LabSchool.Marker(Def.ID) : Classmates.RequestDone(Def, state) ? "?" : Classmates.StoryReady(Def, state) ? "!" : "";
                    if (marker.text != symbol) marker.text = symbol;
                    if (Wanted != null) Want(Wanted()); else if (ConnectedLab.Active) Want(symbol == "" ? null : LabSchool.Wish(Def.ID));
                }
            }
            if (area == "") return;
            marker.alpha = Talking ? 0 : 1;
            if (nameTag.activeSelf == Talking) nameTag.SetActive(!Talking);
            bool wants = wish != null && wish.sprite != null;
            if (bubble != null) bubble.enabled = wish.enabled = wants && !Talking;
            marker.rectTransform.localPosition = new Vector3(wants ? -54 : 0, Mathf.Abs(Mathf.Sin(Time.time * 2.6f)) * 9f, 0);

            hop = Mathf.MoveTowards(hop, 0, Time.unscaledDeltaTime * 9);
            sprite.transform.localPosition = new Vector3(0, Mathf.Sin(hop * Mathf.PI) * 0.08f, 0);

            Vector2 world = transform.position;
            if (goalArea != area || goalTarget != target) { goalArea = area; goalTarget = target; goal = game.Areas.World(area, target); }
            if (Talking)
            {
                var toPlayer = (Vector2)game.player.transform.position - world;
                animator.SetFloat(MoveX, toPlayer.normalized.x); animator.SetFloat(MoveY, toPlayer.normalized.y);
                animator.SetBool(IsMoving, false);
                return;
            }
            var delta = goal - world;
            if (delta.magnitude > 0.05f)
            {
                var step = delta.normalized * Mathf.Min(delta.magnitude, 1.5f * Time.deltaTime);
                transform.position = world + step;
                animator.SetFloat(MoveX, delta.normalized.x); animator.SetFloat(MoveY, delta.normalized.y);
                animator.SetBool(IsMoving, true);
                stride += step.magnitude;
                if (stride > 1.1f)
                {
                    stride = 0;
                    if (Vector2.Distance(world, game.player.transform.position) < 6) AudioManager.Instance?.Step();
                }
                return;
            }
            animator.SetBool(IsMoving, false);
            // Standing still: turn to the player when they come close, and now and then greet them with a bubble.
            var toYou = (Vector2)game.player.transform.position - world;
            if (toYou.sqrMagnitude < 2.6f * 2.6f)
            {
                animator.SetFloat(MoveX, toYou.normalized.x); animator.SetFloat(MoveY, toYou.normalized.y);
                if (Time.unscaledTime >= nextGreet && marker.text == "")
                    Emotes.Show(transform, Classmates.Level(Classmates.State(Def.ID)) >= 2 ? EmoteKind.Heart : EmoteKind.Note);
                nextGreet = Time.unscaledTime + 30;
            }
            wait -= Time.deltaTime;
            if (wait > 0 || Talked != null) return;
            wait = UnityEngine.Random.Range(3f, 7f);
            // A classmate close by: turn to each other and chat in bubbles.
            SchoolNPC partner = null;
            foreach (var o in game.Classmates)
                if (o != this && o.Present && !o.Talking && Vector2.Distance(o.transform.position, world) < 3.5f) { partner = o; break; }
            if (partner != null && UnityEngine.Random.value < 0.35f)
            {
                var to = ((Vector2)partner.transform.position - world).normalized;
                Face(to); partner.Face(-to);
                wait = UnityEngine.Random.Range(6f, 10f);
                Emotes.Show(transform, Chatter[UnityEngine.Random.Range(0, Chatter.Length)]);
                Emotes.Show(partner.transform, Chatter[UnityEngine.Random.Range(0, Chatter.Length)], 1.0f);
                return;
            }
            // At a work spot (greenhouse beds, storage shelves, the reading shelves) they get on with the work.
            if ((area == "greenhouse" || area == "storage" || area == "reading") && UnityEngine.Random.value < 0.4f)
            {
                Face(Vector2.up);
                if (UnityEngine.Random.value < 0.3f) Emotes.Show(transform, EmoteKind.Idea);
                return;
            }
            // Sometimes just look around instead of wandering.
            if (UnityEngine.Random.value < 0.35f)
            {
                var look = UnityEngine.Random.insideUnitCircle.normalized;
                animator.SetFloat(MoveX, look.x); animator.SetFloat(MoveY, look.y);
                return;
            }
            var candidate = anchor + UnityEngine.Random.insideUnitCircle * 1.6f;
            var candidateWorld = game.Areas.World(area, candidate);
            if (Physics2D.OverlapBox(candidateWorld + new Vector2(0, 0.1f), new Vector2(0.8f, 0.5f), 0, Solids, Hit) == 0) target = candidate;
        }

        /// <summary>A customer in the player's lab: what a talk does and what the bubble shows. Everyone else leaves these empty.</summary>
        public System.Action<SchoolNPC> Talked;
        public System.Func<Sprite> Wanted;
        /// <summary>Somewhere else for now, so not to be seen here.</summary>
        public bool Away;
        public bool Arrived => (goal - (Vector2)transform.position).sqrMagnitude < 0.02f;
        /// <summary>Walks somewhere else in the same room and stays there.</summary>
        public void Walk(Vector2 local) { for (int i = 0; i < Def.Schedule.Length; i++) Def.Schedule[i] = (area, local); Reposition(false); goal = game.Areas.World(area, local); }

        public void Talk()
        {
            if (Talked != null) { Talked(this); return; }
            if (game.TryGetComponent<LabSchool>(out var school)) school.Talk(this); else Classmates.Talk(game, this);
        }
    }
}
