using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Item = ChemistryGame.Workshop.Item;

namespace ChemistryGame
{
    /// <summary>Chapter 7.1: what the player carries, in the workshop and beside every bench. A tap selects; the bag holds everything else.</summary>
    public sealed class QuickSlots : MonoBehaviour
    {
        private const float Side = 72, Gap = 6;
        private static Workshop Shop => GameSaveManager.Instance.Data.saltLab.workshop;
        private readonly Image[] plates = new Image[Workshop.Slots], pictures = new Image[Workshop.Slots];
        private readonly TMP_Text[] words = new TMP_Text[Workshop.Slots];
        public RectTransform Slot(int at) => plates[at].rectTransform;

        /// <summary>Along the bottom of the screen, with the bag.</summary>
        public static QuickSlots InRoom()
        {
            float up = 10;
#if UNITY_EDITOR || CHEMLAB_DEV
            up = 56; // over the developer's buttons
#endif
            var bar = On(LabUI.Root, new Vector2(0.5f, 0), new Vector2(0, up), new Vector2((Side + Gap) * (Workshop.Slots + 1), Side), i => new Vector2(i * (Side + Gap), 0));
            bar.gameObject.AddComponent<SafeInset>();
            var bag = LabUI.Button(bar.transform, "ჩანთა", Bag, Side); Pin(bag, new Vector2(Workshop.Slots * (Side + Gap), 0)); bag.GetComponent<Image>().color = UiTokens.Brass; BenchScene.Ink(bag, 14, UiTokens.Minimum);
            return bar;
        }
        /// <summary>Down the left edge of a bench's stage.</summary>
        public static QuickSlots Beside(RectTransform stage) => On(stage, new Vector2(0, 1), new Vector2(8, -8), new Vector2(Side, (Side + Gap) * Workshop.Slots), i => new Vector2(0, (Workshop.Slots - 1 - i) * (Side + Gap)));

        private static QuickSlots On(Transform parent, Vector2 anchor, Vector2 at, Vector2 size, Func<int, Vector2> place)
        {
            var root = LabUI.Object(parent, "სწრაფი უჯრები"); var r = (RectTransform)root.transform; r.anchorMin = r.anchorMax = r.pivot = anchor; r.anchoredPosition = at; r.sizeDelta = size;
            var bar = root.AddComponent<QuickSlots>();
            for (int i = 0; i < Workshop.Slots; i++)
            {
                int slot = i; var button = LabUI.Button(root.transform, "", () => bar.Pick(slot), Side); button.name = "უჯრა " + (i + 1); Pin(button, place(i)); bar.plates[i] = button.GetComponent<Image>();
                bar.pictures[i] = ReactionWorkbench.Rect(button.transform, "სურათი", new Vector2(0, 11), new Vector2(46, 38), Color.white, null); bar.pictures[i].preserveAspect = true;
                BenchScene.Ink(button, 14, UiTokens.Minimum); var text = bar.words[i] = button.GetComponentInChildren<TMP_Text>(); text.alignment = TextAlignmentOptions.Bottom; text.textWrappingMode = TextWrappingModes.NoWrap; text.rectTransform.offsetMin = new Vector2(2, 6); text.rectTransform.offsetMax = new Vector2(-2, -44);
            }
            bar.Update();
            return bar;
        }
        private static void Pin(Button button, Vector2 at) { var r = (RectTransform)button.transform; r.anchorMin = r.anchorMax = r.pivot = Vector2.zero; r.anchoredPosition = at; r.sizeDelta = Vector2.one * Side; }

        public void Pick(int slot)
        {
            Shop.Select(slot); GameSaveManager.Instance.Commit(); Juice.Bounce(plates[slot].transform);
            if (GameSaveManager.Instance.Data.effectsOff) return;
            if (Shop.Holding is Item.FlaskA or Item.FlaskB) AmbientAudio.Instance?.SetDown(1.15f); else AmbientAudio.Instance?.Clink(0.9f);
        }

        private void Update()
        {
            for (int i = 0; i < plates.Length; i++)
            {
                var item = Shop.InSlot(i); bool on = i == Shop.slot;
                plates[i].color = on ? UiTokens.Gold : UiTokens.Paper; pictures[i].enabled = item != Item.None; if (pictures[i].enabled) pictures[i].sprite = Picture(item);
                string text = item == Item.None ? "" : Short(item); if (on && text != "") text = "<u>" + text + "</u>"; if (words[i].text != text) words[i].text = text;
            }
        }

        // ------------------------------------------------------------ what things are called

        public static string Letter(int flask) => flask == 0 ? "ა" : "ბ";
        private static string Short(Item item) => item is Item.FlaskA or Item.FlaskB ? Letter(item - Item.FlaskA) + ": " + Mathf.RoundToInt(Shop.flasks[item - Item.FlaskA].mix.water) + " გ" : item == Item.Kit ? Shop.dug == 0 ? "0/2" : "1/2" : item == Item.LightSoil ? "ღია" : item == Item.DarkSoil ? "მუქი" : item == Item.Gasket ? "რგოლი" : Workshop.IsBand(item) ? "ზოლი" : "×" + Shop.Carried(item);
        public static Sprite Picture(Item item)
        {
            if (item is Item.FlaskA or Item.FlaskB) { var mix = Shop.flasks[item - Item.FlaskA].mix; return SaltLineArt.Carried(mix.water <= 0 ? 0 : Mathf.Clamp(Mathf.CeilToInt(mix.water / Shop.FlaskCapacity * 8), 1, 8), mix.sand > 0.01f); }
            return item switch { Item.Outlet => WorkshopTable.OutletSprite, Item.Holder => WorkshopTable.HolderSprite, Item.Part => WorkshopTable.PartSmall, Item.Jar => WorkshopTable.JarSprite, Item.Plate => WorkshopTable.PlaqueSprite(-1), Item.Loofah => WorkshopTable.CropSprite(Workshop.Loofah),
                Item.Kit => GreenhouseSoil.KitSprite(Shop.dug), Item.LightSoil => GreenhouseSoil.TubeSprite(Workshop.Light), Item.DarkSoil => GreenhouseSoil.TubeSprite(Workshop.Dark), Item.Gasket => RubberOven.GasketSprite(Shop.gasket), Item.RawBand or Item.SpringyBand or Item.HardBand => RubberOven.BandSprite(Workshop.WhatBand(item)), _ => WorkshopTable.CropSprite(Workshop.Rubber) };
        }
        internal static string Name(Item item) => item switch { Item.FlaskA or Item.FlaskB => "კოლბა " + Letter(item - Item.FlaskA), Item.Outlet => "გასასვლელი", Item.Holder => "სადგამი", Item.Part => "მილის ნაწილი", Item.Jar => "გაზის ქილა", Item.Plate => "ფირფიტა", Item.Loofah => "ლუფა", Item.Kit => "მიწის ნაკრები", Item.LightSoil => GreenhouseSoil.Name(Workshop.Light), Item.DarkSoil => GreenhouseSoil.Name(Workshop.Dark), Item.Gasket => "შუასადები", Item.RawBand or Item.SpringyBand or Item.HardBand => RubberOven.Recipe(Workshop.WhatBand(item)), _ => "რეზინი" };
        /// <summary>A flask says what is really in it and where that came from; anything else, how many there are and what it is for.</summary>
        private static string About(Item item)
        {
            if (item is Item.FlaskA or Item.FlaskB)
            {
                var flask = Shop.flasks[item - Item.FlaskA]; var mix = flask.mix; if (mix.Empty) return "ცარიელია";
                return (mix.sand > 0.01f ? "მღვრიე მარილწყალი" : mix.salt > 0.05f ? "მარილწყალი" : "სუფთა წყალი") + ", " + Mathf.RoundToInt(mix.water) + " გ" + (flask.from < 0 ? "" : "\nსაიდან: " + WorkshopRoom.Name((Workshop.Kind)flask.from));
            }
            return Shop.Carried(item) + " ცალი • " + item switch { Item.Outlet => "გამანაწილებელზე", Item.Holder => "ავზზე, ქოთანზე, ჩარდახზე", Item.Part => "გადამრთველისთვის", Item.Jar => "გაზის ცდებისთვის", Item.Plate => "ნანახის ჩასანიშნად", Item.Loofah => "ზოლად და ბალიშად", Item.Kit => "სათბურის ნიმუშებისთვის", Item.LightSoil => "ფანჯარასთან, სათბურში", Item.DarkSoil => "კასრთან, სათბურში", Item.Gasket => RubberOven.Recipe(Shop.gasket) + ", გამანაწილებელზე", Item.RawBand or Item.SpringyBand or Item.HardBand => "რეზინის ზოლი, კამერისთვის", _ => "შუასადებად და ჯამისთვის" };
        }

        /// <summary>Everything the player has. A tap puts it into the selected slot.</summary>
        private static void Bag()
        {
            LabWindow window = null; window = LabUI.Window("ჩანთა • რა ჩავდო მონიშნულ უჯრაში?", 1000, 600);
            var list = LabUI.Scroll(window.Body); HorizontalLayoutGroup row = null; int n = 0;
            foreach (Item item in Enum.GetValues(typeof(Item)))
            {
                if (Shop.Carried(item) == 0) continue;
                if (n++ % 4 == 0) { row = LabUI.Row(list, "რიგი", 12); row.childForceExpandWidth = true; LabUI.Size(row.gameObject, 210); }
                var one = item; WorkshopChoice.Card(row.transform, Workshop.Kind.Source, () => { Shop.Place(one); GameSaveManager.Instance.Commit(); window.Close(); }, false, About(one), Name(one), Picture(one));
            }
        }
    }
}
