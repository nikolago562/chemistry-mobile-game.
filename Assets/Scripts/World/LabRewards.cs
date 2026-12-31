using System.Linq;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// What friendship and the later products change at school (HANDOFF, Phase 4.6): gifts and the short moments they open, dyed banners
    /// upstairs and in the yard, a chalk drawing on the yard's wall, and the lights upstairs. The rules are in SaltFriends and SaltRooms.
    /// </summary>
    public sealed class LabRewards : MonoBehaviour
    {
        /// <summary>Where each of the three places is used from, by SaltRooms' place.</summary>
        public static readonly Vector2[] Places = { new Vector2(1.6f, SchoolAreas.BackWall - 1), new Vector2(2.4f, SchoolAreas.BackWall - 1.1f), new Vector2(-5, SchoolAreas.BackWall - 1.1f) };
        private static readonly float[] UpstairsX = { -4.8f, -1.6f, 1.6f, 4.9f }, YardX = { -1.7f, 1.7f, 2.6f, 3.5f };
        private LabGame game;
        private LabSchool school;
        private SpriteRenderer[] banners, flags, lights;
        private SpriteRenderer drawing, dusk;
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;

        public void Build(LabGame lab, LabSchool owner)
        {
            game = lab; school = owner;
            Transform upstairs = lab.Areas.Room(SaltRooms.Upstairs), yard = lab.Areas.Room(SchoolAreas.Courtyard);
            banners = UpstairsX.Select(x => LaboratoryArt.Draw(upstairs, "დროშა", new Vector2(x, SchoolAreas.BackWall + 0.35f), null, -286)).ToArray();
            flags = YardX.Select(x => LaboratoryArt.Draw(yard, "დროშა", new Vector2(x, SchoolAreas.BackWall + 0.9f), null, -286)).ToArray();
            lights = UpstairsX.Select((x, i) => LaboratoryArt.Draw(upstairs, "ნიკას სანათი", new Vector2(x, SchoolAreas.BackWall + 3.3f), LabSchool.LightSprite((SaltSchool.Wish)(i % 3), 1, 1 + i % 3), -285)).ToArray();
            foreach (var light in lights) { var glow = LaboratoryArt.Draw(light.transform, "შუქი", Vector2.zero, DecorArt.Soft(), 9); glow.transform.localScale = Vector3.one * 1.5f; glow.color = new Color(1f, 0.86f, 0.5f, 0.35f); }
            // Evening upstairs until Nika hangs the lights.
            dusk = LaboratoryArt.Draw(upstairs, "ბინდი", new Vector2(0, (SchoolLayout.HallFront + SchoolAreas.BackWall + 4) / 2), DecorArt.Square(), 9);
            dusk.transform.localScale = new Vector3(SchoolLayout.HallHalfWidth * 2 + 0.4f, SchoolAreas.BackWall + 4 - SchoolLayout.HallFront, 1) * 16; dusk.color = new Color(0.08f, 0.09f, 0.24f, 0.3f);
            drawing = LaboratoryArt.Draw(yard, "ცარცის ნახატი", new Vector2(-5, SchoolAreas.BackWall + 1.7f), null, -286);
            for (int i = 0; i < Places.Length; i++)
            {
                int place = i;
                WorldInteractable.Create(i == 0 ? upstairs : yard, Places[i], new Vector2(1.5f, 1), 3.9f, () => (place == 2 ? "[E] ცარცის ნახატი" : "[E] დროშები") + (Lab.rooms.Bare(Lab, place) ? " • +" + SaltRooms.FirstPay : ""), () => Adorn(place), () => Lab.makes.Taught((SaltMakes.Kind)SaltAsks.Make(SaltRooms.PlaceItem(place))), Glow.Optional);
            }
            Show();
        }

        private void Adorn(int place)
        {
            string item = SaltRooms.PlaceItem(place);
            if (SaltAsks.Stock(Lab, item) == 0) { game.HUD.Notify(SaltAsks.Name(item) + " გჭირდება. შენს მაგიდასთან გააკეთე!"); return; }
            if (!Lab.rooms.Adorn(Lab, place, out int coins)) return;
            if (coins > 0) school.Paid(coins); else GameSaveManager.Instance.Commit();
            Show();
            foreach (var art in place == 0 ? banners : place == 1 ? flags : new[] { drawing }) Juice.Bounce(art.transform);
        }

        private void Update() => Show(); // a new save or a night never leaves it behind
        private void Show()
        {
            foreach (var banner in banners) banner.sprite = Hung(0, false);
            foreach (var flag in flags) flag.sprite = Hung(1, true);
            drawing.sprite = Lab.rooms.chalks == 0 ? null : ProductBench.SlateSprite(Lab.rooms.chalks, Lab.rooms.chalkColour, true);
            foreach (var light in lights) light.gameObject.SetActive(Lab.rooms.lit);
            dusk.enabled = !Lab.rooms.lit;
        }
        /// <summary>A bare rod once the player can dye, then the cloth on it.</summary>
        private static Sprite Hung(int place, bool big) => Lab.rooms.banners[place] > 0 || Lab.makes.Taught(SaltMakes.Kind.Dye) ? BannerSprite(Lab.rooms.banners[place], big) : null;

        // ------------------------------------------------------------ gifts and moments

        public void Gift(SchoolNPC npc)
        {
            var dialogue = game.Dialogue; string id = npc.Def.ID;
            var options = Lab.friends.Choices(Lab, id).Take(3).Select(item => (SaltAsks.Name(item), (System.Action)(() =>
            {
                if (!Lab.friends.Gift(Lab, id, item)) { dialogue.End(); return; }
                GameSaveManager.Instance.Commit(); Emotes.Show(npc.transform, EmoteKind.Heart, 0.4f);
                if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Sparkle();
                bool ready = Lab.friends.Ready(id);
                dialogue.Line(ready ? () => Moment(npc) : dialogue.End, (SaltFriends.Loves(id, item) ? "ვაა, " + SaltAsks.Name(item) + "! ეს ყველაზე მეტად მიყვარს." : "ჩემთვის? მადლობა!") + (ready ? "" : " მეგობრობა: " + Lab.friends.Progress(id)));
            }))).ToList();
            options.Add(("მერე", dialogue.End));
            dialogue.Offer("რას აჩუქებ?", options.ToArray());
        }

        /// <summary>A few lines, then what they give. Leaving half way keeps the moment for the next talk.</summary>
        public void Moment(SchoolNPC npc)
        {
            string id = npc.Def.ID;
            game.Dialogue.Line(() =>
            {
                game.Dialogue.End();
                string reward = Lab.friends.See(Lab, id); if (reward == null) return;
                var (title, text) = HandOver(id, reward);
                GameSaveManager.Instance.Commit(); Show(); Emotes.Show(npc.transform, EmoteKind.Heart, 0.4f);
                CompletionCard.Show(title, text, "მადლობა!", null);
            }, !Lab.LineStarted && id is "ketevan" or "luka" && Lab.friends.Seen(id) == 0 ? Shelfless[id == "luka" ? 1 : 0] : Stories[System.Array.IndexOf(SaltFriends.Ids, id)][Lab.friends.Seen(id)]);
        }

        private (string, string) HandOver(string id, string reward)
        {
            switch (reward)
            {
                case "dye": return ("ახალი რეცეპტი: ქსოვილის შეღებვა", "პირველი ნაკრები უკვე შენს მაგიდაზეა.");
                case "charm": return ("ახალი რეცეპტი: სპილენძის სამკაული", "პირველი ნაკრები უკვე შენს მაგიდაზეა.");
                case "alum": return ("ახალი რეცეპტი: შაბის კრისტალი", "საზრდელ თაროზე ახალი ჭიქა დგას.");
                case "vitriol": return ("ახალი რეცეპტი: ლურჯი კრისტალი", "საზრდელ თაროზე ახალი ჭიქა დგას.");
                case "lit": return ("მეორე სართული განათდა!", "ნიკამ დერეფანში სანათები ჩამოკიდა.");
                case "photo": return ("მეგობრის ფოტო", Classmates.Get(id).Name + " ახლა შენი ლაბორატორიის კედელზეა.");
            }
            string what = reward.Substring(reward.IndexOf(':') + 1);
            if (reward.StartsWith("wear:", System.StringComparison.Ordinal))
            {
                GameSaveManager.Instance.UnlockCosmetic(what); GameSaveManager.Instance.Data.equippedHatOrGogglesID = what;
                return ("საჩუქარი: " + (what == "hat_violet" ? "იისფერი ქუდი" : what == "goggles_gold" ? "ოქროსფერი სათვალე" : "გამჭვირვალე სათვალე"), "უკვე გიკეთია. სარკესთან მოიხსნი.");
            }
            var item = PersonalLab.Catalog.First(c => c.ID == what);
            if (item.Price > 0 && GameSaveManager.Instance.Data.ownedLabItems.Contains(what))
            {
                GameSaveManager.Instance.Data.chemCoins += item.Price; game.HUD.Coins(item.Price);
                return ("საჩუქარი: +" + item.Price + " ქიმქოინი", item.Name + " უკვე გქონდა. ამით სხვა რამე აირჩიე!");
            }
            bool stands = game.Personal.Award(what);
            return ("საჩუქარი: " + item.Name, stands ? "უკვე შენს ოთახში დგას." : "ლაბორატორიაში ადგილი აურჩიე: დეკორაციების სიაშია.");
        }

        /// <summary>Ketevan's and Luka's first moments for a player without the growing shelf.</summary>
        private static readonly string[][] Shelfless =
        {
            new[] { "ამ სათავსოში ერთი საიდუმლო მაქვს: პლაზმური სფერო.", "შიგნით იისფერი ელვები ცოცხლობს. შენს ოთახს მოუხდება!" },
            new[] { "ეს პერიოდული ცხრილი ჩემს პირველ გამოფენაზე ეკიდა.", "ახლა შენს კედელზე ჩამოკიდე. ყველა ელემენტი აქაა!" },
        };
        /// <summary>By person and moment, in SaltFriends' order.</summary>
        private static readonly string[][][] Stories =
        {
            new[]
            {
                new[] { "იცი, პატარა რომ ვიყავი, სიბნელის მეშინოდა.", "მერე ბაბუამ ეს ნათურა მაჩუქა. ახლა შენთან იყოს!" },
                new[] { "ზედა დერეფანში საღამოს არავინ ადის. ბნელა!", "ჩვენი სანათები იქაც ჩამოვკიდე. წამო, ნახე!" },
                new[] { "ადრე ყველაფერს მარტო ვაწყობდი.", "შენთან ერთად უკეთესია. აი, ჩვენი ფოტო!" },
            },
            new[]
            {
                new[] { "ბებიაჩემი ძაფს მცენარეებით ღებავდა.", "ფერი რომ არ გადავიდეს, ჯერ შაბი უნდა. მისი რეცეპტი შენი იყოს!" },
                new[] { "გუშინ გამთენიამდე ვხატავდი.", "ამ ლამპის შუქზე ყველა ფერი თბილია. შენც გამოგადგება!" },
                new[] { "გამოფენაზე შენი ფერები ყველამ შეამჩნია.", "ფოტოც გადავიღე. ერთი შენ დაგიტოვე!" },
            },
            new[]
            {
                new[] { "ძველი ლურსმანი ლურჯ ხსნარში ჩამივარდა და სპილენძისფერი გახდა!", "ახლა ასე სამკაულებს ვაკეთებ. გასწავლი!" },
                new[] { "სახელოსნოში სათვალის გარეშე არ შევდივარ.", "ეს ოქროსფერი ჩემი საუკეთესოა. შენ უფრო მოგიხდება!" },
                new[] { "ყინულზე რომ არ დამეხმარე, ახლაც იქ ვიდგებოდი!", "ეს ფოტო ამის სახსოვრად იყოს." },
            },
            new[]
            {
                new[] { "ამ სათავსოში ერთი საიდუმლო მაქვს: შაბი.", "ძაფზე პატარა კრისტალი ჩაკიდე და მოიცადე. დიდი გაიზრდება!" },
                new[] { "ყუთებს რომ ვალაგებ, მუსიკას ვუსმენ.", "ახალი რადიო მომივიდა, ძველი შენი იყოს. კარგად მუშაობს!" },
                new[] { "ამდენი წელია აქ ვარ და შენნაირი სტუმარი არ მყოლია.", "ფოტო გადავიღოთ? კედელზე ჩამოკიდე!" },
            },
            new[]
            {
                new[] { "ამ დარბაზს ერთი ლურჯი კრისტალი აკლია.", "შაბიამნისგან იზრდება. ნელა, მაგრამ ლამაზად. აი, როგორ!" },
                new[] { "როცა ვფიქრობ, ამ ბურთულებს ვუყურებ. ჩხაკ-ჩხაკ.", "შენთვის მეორე ვიპოვე!" },
                new[] { "პირველად რომ მოხვედი, დარბაზი ცარიელი იყო.", "ახლა ნახე! ეს ფოტო შენთვის დავბეჭდე." },
            },
            new[]
            {
                new[] { "ქილაში პატარა ტყე მაქვს. წყალი იქ თვითონ წვიმს!", "ერთი შენც გაგიკეთე." },
                new[] { "ეს ფიკუსი თითქმის გახმა, მაგრამ გადავარჩინე.", "შენთან კარგად იქნება. მზიანი კუთხე გაქვს!" },
                new[] { "ბაღი შენ გარეშე ასე ვერ აყვავდებოდა.", "ყვავილებთან გადაღებული ფოტო მოგიტანე!" },
            },
            new[]
            {
                new[] { "ამ ქუდში ყოველთვის კარგი იდეები მომდის.", "ორი მაქვს. ერთი შენი იყოს!" },
                new[] { "წუხელ ყველა ფერი ერთ წრეში დავალაგე.", "შენი ლაბორატორიისთვის დავხატე!" },
                new[] { "შენი პორტრეტის დახატვა მინდოდა, მაგრამ გამეცინა.", "ამიტომ ფოტო გადავიღე!" },
            },
            new[]
            {
                new[] { "ბუშტები ყველაზე მეტად ჩემს თევზებს უყვართ.", "შენთვისაც მოვაწყვე აკვარიუმი. კარგად მიხედე!" },
                new[] { "დიდი ბუშტი რომ სკდება, საპონი თვალში მხვდება!", "ამიტომ სათვალე მიკეთია. ერთი შენც გქონდეს." },
                new[] { "ფოტოზე ბუშტი ზუსტად გასკდომამდე დავიჭირე!", "უკან ჩვენ ვართ. შენი იყოს!" },
            },
        };

        /// <param name="dye">0: only the rod.</param>
        private static Sprite BannerSprite(int dye, bool big) => DecorArt.Paint("reward_banner" + dye + big, 20, big ? 48 : 34, p =>
        {
            int top = p.H - 1; p.Fill(0, top - 2, 19, top, RoomArt.Ink); p.Fill(1, top - 1, 18, top - 1, RoomArt.Brass);
            if (dye == 0) return;
            Color32 body = SaltMakes.Dyes[dye - 1], dim = Color32.Lerp(body, new Color32(70, 50, 80, 255), 0.28f);
            for (int x = 2; x < 18; x++)
            {
                int low = Mathf.Abs(x * 2 - 19) / 3; // a pointed lower edge
                p.Fill(x, 6 - low, x, top - 3, x == 2 || x == 17 ? RoomArt.Ink : x > 14 ? dim : body); p.Dot(x, 6 - low, RoomArt.Ink);
            }
            int mid = p.H / 2 + 1; p.Disc(9.5f, mid, 4.4f, RoomArt.Cream); p.Fill(9, mid - 1, 10, mid + 3, dim); for (int i = 0; i < 3; i++) p.Fill(8 - i, mid - 1 - i, 11 + i, mid - 1 - i, dim); // a flask
        }, LabFixtures.PixelsPerUnit);
    }
}
