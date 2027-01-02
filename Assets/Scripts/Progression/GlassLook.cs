using System;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// Phase 9.7: how the player's lab looks. Everything here is only for the eye: nothing makes the work faster or pays more. A style is
    /// bought once and can then be used in both rooms and on every table; a thing to hang or to stand is one thing, in one place.
    /// </summary>
    [Serializable]
    public sealed class GlassLook
    {
        /// <summary>Only add at the end, here and to <see cref="Items"/>: the numbers are in the save.</summary>
        public enum Kind { Wall, Floor, Wood, Light, Rug, Garland, Hang, Stand }
        public const int Kinds = 8;
        /// <summary>Hooks and corners: how many there are in the first room and in both.</summary>
        public const int Hooks = 5, FirstHooks = 3, Corners = 4, FirstCorners = 2;

        private static readonly (string name, int price)[][] Items =
        {
            new[] { ("თაფლისფერი", 0), ("ზოლები", 40), ("ყვავილები", 60), ("აგური", 80), ("ფიცრები", 90), ("ფოთლები", 120), ("კაფელი", 150), ("ვარსკვლავები", 220) },
            new[] { ("თბილი ხე", 0), ("მუქი ხე", 40), ("ღია ხე", 50), ("თიხის ფილა", 70), ("ჭადრაკი", 90), ("ქვა", 120), ("პარკეტი", 180) },
            new[] { ("მუხა", 0), ("კაკალი", 50), ("თეთრი", 70), ("მწვანე", 90), ("ალუბალი", 120), ("ლურჯი", 150) },
            new[] { ("ლამპრები", 0), ("სანთლები", 40), ("ქაღალდის ფარნები", 70), ("კოლბის ნათურები", 120), ("მთვარეები", 180) },
            new[] { ("წითელი", 0), ("ფოთლები", 40), ("ტალღები", 60), ("კატის კვალი", 90), ("მზე", 130) },
            new[] { ("არაფერი", 0), ("დროშები", 30), ("გამხმარი ბალახი", 50), ("ქაღალდის ვარსკვლავები", 70), ("პატარა ნათურები", 110), ("მოლეკულები", 160) },
            new[] { ("არაფერი", 0), ("მთის სურათი", 25), ("ლავანდა", 30), ("კატის სურათი", 40), ("კედლის საათი", 60), ("ჩამოკიდებული ყვავილი", 60), ("ქილების თარო", 80), ("ელემენტები", 90), ("გიტარა", 120), ("მანათობელი კოლბა", 160) },
            new[] { ("არაფერი", 0), ("ქოთნის მცენარე", 0), ("ვარდები", 35), ("კაქტუსი", 30), ("წიგნების გროვა", 45), ("გლობუსი", 80), ("ფარანი", 90), ("აკვარიუმი", 140), ("ტელესკოპი", 190) },
        };
        public static string Title(Kind kind) => kind switch { Kind.Wall => "კედელი", Kind.Floor => "იატაკი", Kind.Wood => "მაგიდა", Kind.Light => "სინათლე", Kind.Rug => "ხალიჩა", Kind.Garland => "გირლანდა", Kind.Hang => "კედელზე", _ => "კუთხეში" };
        public static int Count(Kind kind) => Items[(int)kind].Length;
        public static string Name(Kind kind, int one) => Items[(int)kind][one].name;
        public static int Price(Kind kind, int one) => Items[(int)kind][one].price;
        /// <summary>A single thing, which leaves its old place when it is put in a new one.</summary>
        public static bool Single(Kind kind) => kind is Kind.Hang or Kind.Stand;

        /// <summary>What is bought, a bit for each, by <see cref="Kind"/>.</summary>
        public int[] bought = new int[Kinds];
        /// <summary>By room: the first, then the second.</summary>
        public int[] wall = new int[2], floor = new int[2], light = new int[2], rug = new int[2], garland = new int[2];
        /// <summary>By table, in the order they were bought.</summary>
        public int[] wood = new int[3];
        public int[] hung = new int[Hooks], stood = { 1, 1, 0, 0 };
        /// <summary>The second room is there; the player has been told that the lab can be changed.</summary>
        public bool wing, seen;
        /// <summary>The far goal: the glass roof with the telescope is there, it was looked at in the list, and what was found in the sky, a bit for each.</summary>
        public bool sky, skySeen; public int stars;

        [NonSerialized] private bool trying; [NonSerialized] private Kind tried; [NonSerialized] private int triedAt, triedOne;
        /// <summary>Grows with every change, so that who draws the room knows when to look again.</summary>
        [NonSerialized] public int Version;

        private int[] Of(Kind kind) => kind switch { Kind.Wall => wall, Kind.Floor => floor, Kind.Wood => wood, Kind.Light => light, Kind.Rug => rug, Kind.Garland => garland, Kind.Hang => hung, _ => stood };
        public int Places(Kind kind, int tables) => kind switch { Kind.Wood => tables, Kind.Hang => wing ? Hooks : FirstHooks, Kind.Stand => wing ? Corners : FirstCorners, _ => wing ? 2 : 1 };
        public static int RoomOf(Kind kind, int place) => kind == Kind.Hang ? place < FirstHooks ? 0 : 1 : kind == Kind.Stand ? place < FirstCorners ? 0 : 1 : kind == Kind.Wood ? 0 : place;

        public void Settle()
        {
            Array.Resize(ref bought, Kinds); Array.Resize(ref wall, 2); Array.Resize(ref floor, 2); Array.Resize(ref light, 2); Array.Resize(ref rug, 2); Array.Resize(ref garland, 2); Array.Resize(ref wood, 3); Array.Resize(ref hung, Hooks);
            if (stood == null || stood.Length == 0) stood = new[] { 1, 1, 0, 0 }; Array.Resize(ref stood, Corners);
            for (var kind = Kind.Wall; kind <= Kind.Stand; kind++) { var all = Of(kind); for (int i = 0; i < all.Length; i++) if (all[i] < 0 || all[i] >= Count(kind) || !Has(kind, all[i])) all[i] = 0; }
        }

        public bool Has(Kind kind, int one) => Price(kind, one) == 0 || (bought[(int)kind] >> one & 1) == 1;
        /// <summary>What is seen at a place now: what is tried on, or what is there.</summary>
        public int Shown(Kind kind, int place)
        {
            if (trying && tried == kind) { if (triedAt == place) return triedOne; if (Single(kind) && triedOne > 0 && !Many(kind, triedOne) && Of(kind)[place] == triedOne) return 0; }
            return Of(kind)[place];
        }
        public int Real(Kind kind, int place) => Of(kind)[place];
        /// <summary>The plain potted plant is free, and there can be one in every corner.</summary>
        private static bool Many(Kind kind, int one) => kind == Kind.Stand && one == 1;

        /// <summary>Shows something at a place without buying it.</summary>
        public void Try(Kind kind, int place, int one) { trying = true; tried = kind; triedAt = place; triedOne = one; Version++; }
        public void Forget() { if (!trying) return; trying = false; Version++; }

        /// <summary>Puts what is owned at a place.</summary>
        public bool Put(Kind kind, int place, int one)
        {
            if (!Has(kind, one)) return false; var all = Of(kind); if (Single(kind) && one > 0 && !Many(kind, one)) for (int i = 0; i < all.Length; i++) if (all[i] == one) all[i] = 0;
            all[place] = one; trying = false; Version++; return true;
        }
        public bool Buy(Kind kind, int one, ref int coins)
        {
            if (Has(kind, one) || coins < Price(kind, one)) return false; coins -= Price(kind, one); bought[(int)kind] |= 1 << one; return true;
        }
        /// <summary>How many things are bought here, and what everything costs.</summary>
        public int Bought { get { int n = 0; foreach (int bits in bought) for (int i = 0; i < 16; i++) n += bits >> i & 1; return n; } }
        public static int Everything { get { int all = 0; foreach (var kind in Items) foreach (var (_, price) in kind) all += price; return all; } }
    }
}
