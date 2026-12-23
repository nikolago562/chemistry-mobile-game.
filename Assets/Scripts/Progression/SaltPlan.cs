using System;
using System.Collections.Generic;

namespace ChemistryGame
{
    /// <summary>
    /// The one plan a player may pin to come back to (HANDOFF, Phase 2.2). Only the choice is saved: the next action and its
    /// place are read off the lab, so they are true after any detour, night or relaunch.
    /// </summary>
    [Serializable]
    public sealed class SaltPlan
    {
        public enum Kind { None, Lamp, Light, Garden, Picture, Valve, Ink, Show }
        public Kind kind;
        /// <summary>Lights or pictures that already existed; the plan is one more. For the inks, the requests already rewarded; for Ana's exhibition, those already opened.</summary>
        public int from;

        /// <summary>What can be pinned now, each as it would be pinned.</summary>
        public static List<SaltPlan> Offers(SaltLab lab)
        {
            var plans = new List<SaltPlan>();
            void Add(Kind kind) { var plan = new SaltPlan(); plan.Pin(kind, lab); plans.Add(plan); }
            if (lab.FirstChoice || !lab.sawCrystals) return plans; // the teacher leads until then
            if ((lab.Lent || lab.lampPinned) && !lab.battery.worked) Add(Kind.Lamp);
            if (!lab.school.visited) return plans;
            var valve = lab.school.valve;
            if (valve.stage != SaltValve.Stage.None && valve.Open(lab) || valve.stage == SaltValve.Stage.Claimed && !lab.tankBuilt) Add(Kind.Valve);
            var ink = lab.school.ink;
            if (ink.Open(lab) && ink.Now != SaltValve.Stage.None || ink.help == SaltValve.Stage.Claimed && !ink.lift) Add(Kind.Ink);
            if (lab.school.show.Open(lab) && lab.school.show.stage != SaltValve.Stage.None) Add(Kind.Show);
            Add(Kind.Light);
            if (!Blooms(lab)) Add(Kind.Garden);
            Add(Kind.Picture);
            return plans;
        }

        public void Pin(Kind choice, SaltLab lab)
        {
            var school = lab.school;
            kind = choice;
            // A light made today still has its painted morning ahead, so it can be the plan.
            from = choice == Kind.Light ? school.Painted(lab) : choice == Kind.Picture ? school.pictures : choice == Kind.Show ? school.show.opened : choice == Kind.Ink && school.ink.Home ? 1 : 0;
        }

        private static bool Blooms(SaltLab lab) => Array.IndexOf(lab.school.garden.stage, SaltGarden.Bloom) >= 0;

        /// <summary>Reached, or no longer possible.</summary>
        /// <param name="area">Where the player stands: a painted light is a result only once it is seen.</param>
        public bool Done(SaltLab lab, string area) => kind switch
        {
            Kind.Lamp => lab.battery.worked,
            Kind.Light => area == "hallway" && lab.school.Painted(lab) > from,
            Kind.Garden => Blooms(lab),
            Kind.Picture => lab.school.pictures > from,
            Kind.Valve => lab.tankBuilt,
            Kind.Show => lab.school.show.opened > from,
            Kind.Ink => from == 0 ? lab.school.ink.Home : lab.school.ink.lift,
            _ => false,
        };

        public string Title => kind switch
        {
            Kind.Lamp => "ნათურის ანთება", Kind.Light => "ნიკას სანათები", Kind.Garden => "ეზოს ყვავილები", Kind.Picture => "ანას ნახატი", Kind.Valve => "ავზი ფილტრისთვის", Kind.Ink => "ანას მელნები", Kind.Show => "ანას გამოფენა", _ => "",
        };

        /// <summary>What to do next and where, and whether that is out at school.</summary>
        public (string text, bool school) Next(SaltLab lab)
        {
            var school = lab.school; var garden = school.garden;
            switch (kind)
            {
                case Kind.Lamp:
                    return (lab.HasBrine ? "მარილწყალი ნათურის მაგიდასთან სცადე." : lab.tube ? Salt(lab) : "მარილწყალი ფილტრის მაგიდასთან გაფილტრე.", false);
                case Kind.Light:
                    return school.lights <= from ? ("დერეფანში ახალი სანათი აანთე.", true)
                        : school.lightsDay == lab.day ? ("ნიკა სანათს ღამით შეღებავს. დაიძინე და ხვალ ნახე.", false) : ("ნიკამ სანათი შეღება! დერეფანში ნახე.", true);
                case Kind.Garden:
                    return garden.wet == 0 ? ("სკოლის ეზოში კვალი მორწყე.", true)
                        : garden.day == lab.day ? ("მორწყული კვალი ღამით გაიზრდება. დაიძინე და ხვალ ნახე.", false) : ("კვალი ღამით გაიზარდა! სკოლის ეზოში ნახე.", true);
                case Kind.Picture:
                    if (school.pictureDay == lab.day) return ("ანა ხვალ ისევ ხატავს. დაიძინე დივანზე.", false);
                    if (lab.jars == 0) return (Salt(lab), false);
                    if (school.flowers > 0) return ("ქილა და ყვავილი ანას წაუღე, კითხვის კუთხეში.", true);
                    if (Blooms(lab)) return ("სკოლის ეზოში ყვავილები დაკრიფე.", true);
                    return school.flowersDay != lab.day ? ("სათბურში ყვავილები დაკრიფე.", true) : ("სათბურში ახალი ყვავილები ხვალ იქნება. დაიძინე.", false);
                case Kind.Valve:
                    return lab.tankPinned ? ("ავზი უჯრაშია. ფილტრის მაგიდასთან დადგი.", false)
                        : school.valve.stage == SaltValve.Stage.Complete ? ("სკოლის ეზოში მარიამს ავზი გამოართვი.", true) : ("სკოლის ეზოში კასრის ტივტივა გაასწორე.", true);
                case Kind.Ink:
                    var ink = school.ink;
                    if (ink.Now == SaltValve.Stage.Complete) return (ink.Home ? "ამწე ანას გამოართვი, კითხვის კუთხეში." : "მელნების მაგიდა ანას გამოართვი, კითხვის კუთხეში.", true);
                    if (!ink.Home) return ("კითხვის კუთხეში მელნები შეადარე.", true);
                    if (ink.help == SaltValve.Stage.Claimed) return ("ამწე მელნების მაგიდაზე დაამაგრე.", false);
                    if (ink.help != SaltValve.Stage.Accepted) return ("კითხვის კუთხეში ანას დაელაპარაკე.", true);
                    return (Strip(ink), false);
                case Kind.Show:
                    var show = school.show;
                    if (show.stage != SaltValve.Stage.Accepted) return ("კითხვის კუთხეში ანას დაელაპარაკე.", true);
                    if (show.Ready(school)) return ("სამივე მზადაა! ანასთან გახსენი.", true);
                    // While a strip climbs there is time for the other two.
                    bool strip = show.Strip(school);
                    if (!strip && (!school.ink.strip.wet || school.ink.strip.Good || school.ink.strip.Over)) return (Strip(school.ink), false);
                    if (!show.Light(school)) return ("დერეფანში ნიკასთან სანათი აანთე.", true);
                    return show.Picture(school) ? (Strip(school.ink), false) : new SaltPlan { kind = Kind.Picture, from = show.pictures }.Next(lab);
                default: return ("", false);
            }
        }

        private static string Strip(SaltInk ink) => ink.strip.Over ? "ზოლი გადღაბნილია. მელნების მაგიდასთან ახალი აიღე." : ink.strip.Good ? "ზოლი მზადაა! მელნების მაგიდასთან ნახე." : ink.strip.wet ? "ზოლზე წყალი ადის. ხაზთან ამოიღე." : "შენს მელნების მაგიდასთან წყვილი იპოვე.";

        /// <summary>The way to a jar of salt from wherever the last batch stopped.</summary>
        private static string Salt(SaltLab lab)
        {
            if (lab.wing.boxed > 0) return "საამქროდან ქილა თაროზე გადმოდგი.";
            if (lab.Packable > 0 || lab.narrow.Ready || lab.wide.Ready) return "მარილი გაშრა! კრისტალების მაგიდასთან ქილა გაავსე.";
            if (lab.narrow.mix.water > 0 || lab.wide.mix.water > 0) return "კრისტალების მაგიდაზე მარილი შრება. ცოტა ხანში ნახე.";
            if (lab.beakerPlace == SaltLab.Place.Hand && lab.BeakerClear) return "მარილწყალი კრისტალების ჯამში ჩაასხი.";
            return "ახალი ულუფა ფილტრის მაგიდასთან გაფილტრე.";
        }
    }
}
