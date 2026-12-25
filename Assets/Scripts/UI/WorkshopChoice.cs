using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Kind = ChemistryGame.Workshop.Kind;
using Table = ChemistryGame.Workshop.Table;

namespace ChemistryGame
{
    /// <summary>The workshop's tables as cards that play a short preview of what each one makes: the first choice of a new game, and later the store behind the plan's "+".</summary>
    public static class WorkshopChoice
    {
        /// <summary>The first choice. The other tables stay free to add from the plan, so nothing is lost by picking one.</summary>
        public static void First(Action<Kind> picked)
        {
            LabWindow window = null;
            window = LabUI.Window("ამ მღვრიე წყალში რაღაც იმალება. რას გამოიყვან?", 1120, 560);
            var row = LabUI.Row(window.Body, "არჩევანი", 18); row.childForceExpandWidth = true; row.childForceExpandHeight = true; LabUI.FlexibleHeight(row.gameObject);
            foreach (var kind in new[] { Kind.Dish, Kind.Heater, Kind.Seed }) { var one = kind; Card(row.transform, one, () => { window.Close(); picked(one); }, true); }
        }

        /// <summary>The first of each kind is free; a second is bought once and stays the player's.</summary>
        public static void Store(Workshop shop, int room, Action<Kind> picked)
        {
            var data = GameSaveManager.Instance.Data;
            LabWindow window = null; bool hub = shop.HubCalls; int wide = shop.switches > 0 ? hub ? 7 : 6 : hub && shop.planter > 0 ? 6 : shop.rooms > 2 ? 5 : shop.rooms > 1 ? 4 : 3; // two rows
            window = LabUI.Window("რომელი მაგიდა დავდგათ? • " + data.chemCoins + " ქიმქოინი", wide > 5 ? 1236 : 1120, 640);
            var column = LabUI.Column(window.Body, "მაგიდები", 14); LabUI.FlexibleHeight(column.gameObject); column.childForceExpandHeight = true;
            HorizontalLayoutGroup row = null; int n = 0;
            void Next()
            {
                if (n++ % wide == 0) { row = LabUI.Row(column.transform, "რიგი", 14); row.childForceExpandWidth = true; row.childForceExpandHeight = true; LabUI.FlexibleHeight(row.gameObject); }
            }
            foreach (Kind kind in Enum.GetValues(typeof(Kind)))
            {
                if (kind == Kind.Stand)
                {   // an invention: made of a cast holder and a jar of gas
                    if (!shop.built && (shop.found & (Workshop.Candle | Workshop.Lime)) == 0) continue;
                    Next(); bool stands = shop.Count(kind) > 0;
                    var stand = Card(row.transform, kind, () => { if (!shop.built && !shop.Build()) return; window.Close(); picked(Kind.Stand); GameSaveManager.Instance.Commit(); if (!data.effectsOff) AmbientAudio.Instance?.Sparkle(); }, false, stands ? "უკვე დგას" : shop.built ? null : "სადგამი " + Mathf.Min(1, shop.holders) + "/1, ქილა " + Mathf.Min(1, shop.jars) + "/1");
                    stand.interactable = !stands && (shop.built || shop.CanBuild); continue;
                }
                if (!shop.Stands(kind, room) || shop.Owned(kind) == 0) continue;
                var one = kind; bool more = shop.Count(one) < shop.Owned(one), sold = !more && !Workshop.Made(one) && shop.Owned(one) < Workshop.Stock; Next();
                var card = Card(row.transform, one, () => { if (sold && !shop.Buy(one, ref data.chemCoins)) return; window.Close(); picked(one); GameSaveManager.Instance.Commit(); }, false, sold ? "მეორე: " + Workshop.Price(one) + " ქიმქოინი" : more ? null : Workshop.Made(one) ? "უკვე დგას" : "ორივე უკვე დგას");
                card.interactable = more || sold && data.chemCoins >= Workshop.Price(one);
            }
            if (shop.planter == Workshop.Works)
            {   // the exhibition's prizes, for coins
                Next(); Card(row.transform, Kind.Source, () => { window.Close(); ShowBench.Prize(shop, false, null); }, false, shop.perks == Workshop.AllPerks ? "სამივე უკვე გაქვს" : "სამი გაუმჯობესება", "ხელსაწყოები", ShowBench.PerkSprite(Workshop.DoubleForm));
            }
            if (shop.rooms == 1 || shop.bigFlask) return;
            Next(); // the one thing here that is not a table
            var flask = Card(row.transform, Kind.Source, () => { if (!shop.BuyFlask(ref data.chemCoins)) return; window.Close(); GameSaveManager.Instance.Commit(); if (!data.effectsOff) AmbientAudio.Instance?.Sparkle(); }, false, "ორჯერ მეტს იტევს: " + Workshop.FlaskPrice + " ქიმქოინი", "დიდი კოლბა", SaltLineArt.Carried(8, false));
            flask.interactable = data.chemCoins >= Workshop.FlaskPrice;
        }

        internal static Button Card(Transform parent, Kind kind, Action act, bool big, string note = null, string title = null, Sprite only = null)
        {
            var card = LabUI.Button(parent, (title ?? Title(kind, big)) + "\n<size=75%>" + (note ?? What(kind, big)) + "</size>", act, big ? 380 : 210);
            card.name = title ?? WorkshopRoom.Name(kind); card.GetComponent<Image>().color = UiTokens.Paper; LabUI.Size(card.gameObject, big ? 380 : 210, 0, 1);
            BenchScene.Ink(card, UiTokens.Minimum, big ? UiTokens.Title : UiTokens.Label);
            var text = card.GetComponentInChildren<TMP_Text>(); text.alignment = TextAlignmentOptions.Center; text.textWrappingMode = TextWrappingModes.Normal;
            text.rectTransform.anchorMin = Vector2.zero; text.rectTransform.anchorMax = new Vector2(1, big ? 0.36f : 0.42f); text.rectTransform.offsetMin = new Vector2(big ? 12 : 5, 8); text.rectTransform.offsetMax = new Vector2(big ? -12 : -5, 0);
            var plate = LabUI.Panel(card.transform, "ფონი", WorkshopLook.Now.Stage); plate.raycastTarget = false;
            var p = plate.rectTransform; p.anchorMin = new Vector2(0, big ? 0.38f : 0.44f); p.anchorMax = Vector2.one; p.offsetMin = new Vector2(14, 0); p.offsetMax = new Vector2(-14, -14);
            var picture = LabUI.Object(plate.transform, "ნახატი", typeof(Image)).GetComponent<Image>(); picture.preserveAspect = true; picture.raycastTarget = false; LabUI.Fill(picture.rectTransform, big ? 26 : 12);
            picture.gameObject.AddComponent<Preview>().Show(picture, only != null ? new[] { only, only, only } : Frames(kind));
            return card;
        }

        private static string Title(Kind kind, bool result) => !result ? WorkshopRoom.Name(kind) : kind switch { Kind.Dish => "მარილი", Kind.Heater => "სუფთა წყალი", _ => "დიდი კრისტალი" };
        private static string What(Kind kind, bool result) => kind switch
        {
            Kind.Source => "აქ ნიმუში ესხმება", Kind.Filter => "ქვიშას იჭერს", Kind.Dish => "წყალი შრება, მარილი რჩება", Kind.Heater => result ? "ცეცხლი და ცივი კოჭა" : "წყალს ორთქლად აქცევს",
            Kind.Cooler => "ორთქლს წვეთებად აქცევს", Kind.Mold => "თაბაშირს ფორმას აძლევს", Kind.Reactor => "ცარცი და ძმარი გაზს უშვებს", Kind.Stand => "ორი სინჯარა, ერთი განსხვავება", Kind.Strips => "რომელი აიტანს წყალს მაღლა?", Kind.Switch => "ერთი შესასვლელი, ორი გზა", Kind.Hub => "წყალი რამდენიმე მაგიდას", _ => "ერთი მარცვალი იზრდება",
        };

        /// <summary>The table empty, at work and with its result: its own pictures, so the card cannot promise something else.</summary>
        private static Sprite[] Frames(Kind kind)
        {
            Sprite At(SaltMix mix, SaltMix top = null, float sand = 0, float heat = 0, float crystal = 0) => WorkshopRoom.Picture(new Table { kind = kind, mix = mix, top = top ?? new SaltMix(), sand = sand, heat = heat, crystal = crystal, coil = true });
            Sprite Bench(Table table) { table.kind = kind; return WorkshopRoom.Picture(table); }
            Sprite Hung(float wicked) => Bench(new Table { strips = new[] { new Workshop.Strip { what = Workshop.Wool }, new Workshop.Strip { what = Workshop.Cotton } }, wicked = wicked });
            return kind switch
            {
                Kind.Source => new[] { At(new SaltMix()), At(new SaltMix(100, 30, 20)), At(new SaltMix(280, 80, 50)) },
                Kind.Filter => new[] { At(new SaltMix(), new SaltMix(100, 30, 20)), At(new SaltMix(60, 18, 0), new SaltMix(40, 12, 8), 12), At(new SaltMix(120, 30, 0), null, 40) },
                Kind.Dish => new[] { At(new SaltMix(180, 40, 0)), At(new SaltMix(60, 40, 0)), At(new SaltMix(0, 40, 0)) },
                Kind.Heater => new[] { At(new SaltMix(180, 40, 0)), At(new SaltMix(120, 40, 0), null, 0, 1), At(new SaltMix(20, 40, 0), null, 0, 1) },
                Kind.Cooler => new[] { At(new SaltMix()), At(new SaltMix(70, 0, 0)), At(new SaltMix(180, 0, 0)) },
                Kind.Mold => new[] { Bench(new Table { powder = 40 }), Bench(new Table { cast = true }), Bench(new Table { cast = true, hard = 1 }) },
                Kind.Stand => new[] { Bench(new Table { left = new Workshop.Tube { what = 1 }, right = new Workshop.Tube { what = 2 } }), Bench(new Table { left = new Workshop.Tube { what = 1, dye = true }, right = new Workshop.Tube { what = 2, dye = true } }), Bench(new Table { left = new Workshop.Tube { what = 1, dye = true, gas = 1 }, right = new Workshop.Tube { what = 2, dye = true, gas = 1 } }) },
                Kind.Switch => new[] { Bench(new Table()), Bench(new Table { shape = 1 }), Bench(new Table()) },
                Kind.Hub => new[] { Bench(new Table { mix = new SaltMix(20, 0, 0) }), Bench(new Table { mix = new SaltMix(70, 0, 0) }), Bench(new Table { third = true, mix = new SaltMix(110, 0, 0) }) },
                Kind.Strips => new[] { Hung(0), Hung(0.3f), Hung(1) },
                Kind.Reactor => new[] { Bench(new Table { powder = 2, acid = 50, mix = new SaltMix(100, 0, 0) }), Bench(new Table { powder = 2, acid = 30, gas = 120, mix = new SaltMix(100, 0, 0) }), Bench(new Table { powder = 1, gas = 250, mix = new SaltMix(100, 0, 0) }) },
                _ => new[] { At(new SaltMix(90, 30, 0), null, 0, 0, 0), At(new SaltMix(90, 32, 0), null, 0, 0, 12), At(new SaltMix(90, 32, 0), null, 0, 0, 60) },
            };
        }

        private sealed class Preview : MonoBehaviour
        {
            private Image image; private Sprite[] frames;
            public void Show(Image picture, Sprite[] all) { image = picture; frames = all; image.sprite = all[^1]; }
            private void Update() { if (!Juice.Calm) image.sprite = frames[Mathf.Min((int)(Time.unscaledTime / 0.8f) % 4, 2)]; } // the result stays twice as long
        }
    }
}
