using System.Linq;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// A classmate's mystery (03 §3, 04 §1): predict which of three setups shows the effect, test them side by side, conclude.
    /// Played in the same investigation frame as "which liquid is the acid?". No purchase gates: the classmate lends the tools.
    /// </summary>
    public sealed class Mystery
    {
        public string ID, Owner, Title, Intro, Question, Test, Conclusion;
        public (string look, string result, Color colour)[] Setups;
        public int Answer, Coins;
        public string Flag => "mystery:" + ID;
        public bool Solved => Missions.Flag(Flag);
    }

    public static class Mysteries
    {
        private static Color C(byte r, byte g, byte b) => new Color32(r, g, b, 255);

        public static readonly Mystery[] All =
        {
            new Mystery
            {
                ID = "mariam_mineral", Owner = "მარიამი", Title = "მარიამის მინერალი", Coins = 30, Answer = 2,
                Intro = "მარიამმა სამი გამჭვირვალე ქვა იპოვა. ერთ-ერთი კვარცია — ის მინასაც კი კაწრავს.",
                Question = "რომელი ქვაა კვარცი?",
                Test = "თითოეული ქვით მინის ნატეხი გაკაწრე.",
                Setups = new[] { ("რბილი, თეთრი", "მინა უვნებელია", C(236, 236, 228)), ("მწვანე, ბრტყელი", "მინა უვნებელია", C(150, 210, 170)), ("წვეტიანი, მბზინავი", "მინაზე ნაკაწრი!", C(220, 230, 245)) },
                Conclusion = "კვარცი მინაზე მაგარია. სიმაგრით მინერალებს ასე არჩევენ.",
            },
            new Mystery
            {
                ID = "nika_breath", Owner = "ნიკა", Title = "ნიკას სუნთქვა", Coins = 35, Answer = 1,
                Intro = "ნიკამ კირიან წყალში ჩალით ჩაბერა და წყალი აიმღვრა. რატომ?",
                Question = "რომელი აირი აამღვრევს კირიან წყალს?",
                Test = "სამივე ჭიქაში სხვადასხვა აირი გაატარე.",
                Setups = new[] { ("ოთახის ჰაერი ტუმბოთი", "თითქმის გამჭვირვალე", C(214, 230, 236)), ("ამოსუნთქული ჰაერი", "რძესავით აიმღვრა!", C(240, 240, 236)), ("სუფთა ჟანგბადი", "გამჭვირვალე", C(214, 230, 236)) },
                Conclusion = "ამოსუნთქულ ჰაერში ბევრი CO2-ია. CO2 + Ca(OH)2 → CaCO3↓ — თეთრი ცარცის ნაწილაკები.",
            },
            new Mystery
            {
                ID = "nika_battery", Owner = "ნიკა", Title = "ნიკას ბატარეა", Coins = 40, Answer = 0,
                Intro = "ნიკას ლიმონის ბატარეამ ნათურა ვეღარ აანთო. სამი ბატარეა ავაწყოთ და შევადაროთ.",
                Question = "რომელი ბატარეა აანთებს ნათურას?",
                Test = "თითოეულ ლიმონში ორი ფირფიტა ჩაარჭე და ნათურა მიაერთე.",
                Setups = new[] { ("სპილენძი + თუთია", "ნათურა ანთია!", C(250, 220, 110)), ("სპილენძი + სპილენძი", "ჩამქრალი", C(150, 140, 120)), ("თუთია + თუთია", "ჩამქრალი", C(150, 140, 120)) },
                Conclusion = "ბატარეას ორი სხვადასხვა ლითონი სჭირდება: ელექტრონები თუთიიდან სპილენძისკენ მიდიან. ნიკას ორივე ფირფიტა ერთნაირი ჰქონდა!",
            },
            new Mystery
            {
                ID = "yellow_basil", Owner = "ანა", Title = "მცენარის ნიადაგი", Coins = 45, Answer = 2,
                Intro = "სათბურში რეჰანი გაყვითლდა. ანა ფიქრობს, რომ ნიადაგს რაღაც სჭირს.",
                Question = "რომელი ნიადაგია ზედმეტად ტუტე?",
                Test = "თითოეულ ნიადაგს წყალი და კომბოსტოს ინდიკატორი დაამატე.",
                Setups = new[] { ("ჯანსაღი ქოთანი", "იისფერი — ნეიტრალური", C(120, 70, 160)), ("კომპოსტი", "ვარდისფერი — ოდნავ მჟავე", C(214, 90, 140)), ("რეჰანის ქოთანი", "მწვანე — ტუტე", C(90, 170, 110)) },
                Conclusion = "ტუტე ნიადაგში რეჰანი რკინას ვერ იღებს და ყვითლდება. ოდნავ მჟავე კომპოსტი დაეხმარება.",
            },
            new Mystery
            {
                ID = "levani_expedition", Owner = "პროფესორი ლევანი", Title = "ლევანის ექსპედიცია", Coins = 50, Answer = 1,
                Intro = "ლევანმა მთებიდან სამი ქვა ჩამოიტანა. მისი რუკის მიხედვით, მღვიმე კირქვაშია.",
                Question = "რომელი ქვაა კირქვა?",
                Test = "თითოეულ ქვას ძმრის წვეთი დააწვეთე.",
                Setups = new[] { ("შავი, მძიმე", "არაფერი", C(80, 80, 90)), ("ნაცრისფერი, რბილი", "შიშინებს!", C(200, 196, 186)), ("წითელი, მარცვლოვანი", "არაფერი", C(180, 100, 80)) },
                Conclusion = "კირქვა CaCO3-ია: მჟავასთან CO2-ს გამოყოფს. წვიმის სუსტი მჟავა კირქვას ათასობით წელიწადში ხსნის — ასე ჩნდება მღვიმეები.",
            },
        };

        public static Mystery Get(string id) => All.FirstOrDefault(m => m.ID == id);
    }
}
