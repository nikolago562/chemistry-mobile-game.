using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>Two stands, one window: more space in the school's lab, and furniture and colours in the bedroom. All of it is optional.</summary>
    public static class LabHome
    {
        /// <summary>Demo furniture that needs nothing from the campaign.</summary>
        public static readonly string[] Decor = { "plant", "ficus", "poster_table", "poster_safety", "rug", "lamp", "radio", "cradle", "lava_lamp", "plasma", "terrarium", "aquarium" };

        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static PersonalLab Personal => LabGame.Instance.Personal;
        /// <summary>Not before the first sale: until then the benches are enough.</summary>
        public static bool Offered => Data.saltLab.sold > 0;
        private static bool MoreRooms => Personal.Level < SaltWing.MaxRooms;

        public static bool BuyRoom()
        {
            if (!MoreRooms || Data.chemCoins < SaltWing.RoomPrice(Personal.Level)) return false;
            Data.chemCoins -= SaltWing.RoomPrice(Personal.Level);
            Personal.Grow();
            return true;
        }

        /// <summary>Bought once; after that a press moves it to its next free place, and after the last one puts it away.</summary>
        public static void Use(string id)
        {
            var item = Array.Find(PersonalLab.Catalog, c => c.ID == id);
            if (!Data.ownedLabItems.Contains(id)) { if (Personal.Buy(id)) Personal.PlaceAnywhere(id); return; }
            var now = Data.labPlacements.Find(p => p.itemID == id);
            int zone = (int)PersonalLab.ZoneOf(item);
            for (int slot = now == null ? 0 : now.column + 1; slot < Personal.Slots((PersonalLab.Zone)zone); slot++)
                if (!Data.labPlacements.Exists(p => p.row == zone && p.column == slot) && Personal.Place(id, slot, zone)) return;
            if (now != null) Personal.Store(id); else LabGame.Instance.HUD.Notify("თავისუფალი ადგილი არ არის. რამე გადაინაცვლე ან შეინახე.");
        }

        public static void Open(string tab)
        {
            if (tab == "decor") Data.saltLab.homeSeen = true;
            var window = BenchScene.Screen(tab == "rooms" ? "სკოლის ლაბორატორია" : "ჩემი ოთახი", out var bar);
            window.Card.GetComponent<Image>().color = UiTokens.Enamel;
            UIArt.Chip(bar, LabIcon.Coin, Data.chemCoins + " ქიმქოინი", UiTokens.Brass);
            void Again(Action act) { act(); window.Close(); Open(tab); }
            if (tab != "rooms")
            {
                var tabs = LabUI.Row(window.Body, "ჩანართები", 8);
                LabUI.Size(tabs.gameObject, UiTokens.Secondary);
                foreach (var (id, name) in new[] { ("decor", "ავეჯი"), ("colours", "ფერები") }) Tab(tabs.transform, id, name);
            }
            void Tab(Transform row, string id, string name)
            {
                var to = id;
                var button = LabUI.Button(row, name, () => { window.Close(); Open(to); }, UiTokens.Secondary);
                button.GetComponent<Image>().color = id == tab ? UiTokens.Brass : UiTokens.LightSage; LabUI.Pick(button, id == tab);
                BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label);
            }
            var grid = LabUI.Object(LabUI.Scroll(window.Body), "ბარათები", typeof(GridLayoutGroup)).GetComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(380, 400); grid.spacing = new Vector2(20, 20);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount = 3; grid.childAlignment = TextAnchor.UpperCenter;
            if (tab == "rooms")
            {
                bool packer = Data.saltLab.wing.packer;
                LabStage.ShopCard(grid.transform, "packer", LabWing.Name(SaltWing.Craft.Works), LabWing.Promise(SaltWing.Craft.Works), LabWing.Sample(SaltWing.Craft.Works), Color.white,
                    SaltWing.PackerPrice, packer, null, "შენია", () =>
                    {
                        if (!Data.saltLab.wing.BuyPacker(ref Data.chemCoins)) return;
                        GameSaveManager.Instance.Commit(); AudioManager.Instance?.Coin(); LabGame.Instance.HUD.Refresh(); window.Close();
                    });
                for (int i = 0; i < SaltWing.MaxRooms; i++)
                {
                    bool owned = Personal.Level > i;
                    var craft = Data.saltLab.wing.crafts[i];
                    LabStage.ShopCard(grid.transform, "room" + i, i == 0 ? "მეტი ადგილი" : "კიდევ მეტი ადგილი",
                        owned ? LabWing.Name(craft) + ". შეცვლა იქვე შეგიძლია." : "ერთი სახელოსნო: დიდი კრისტალი ან ფარნები. შენ აირჩევ.",
                        LabIcons.Get(LabIcon.Key), Color.white, SaltWing.RoomPrice(i), owned, i > Personal.Level ? "ჯერ წინა გაფართოება." : null, "შენია",
                        () => { if (!owned && BuyRoom()) window.Close(); }); // the player sees the wall gone
                }
            }
            else if (tab == "decor")
                foreach (string id in Decor.Concat(PersonalLab.Catalog.Where(c => c.Decor && Data.ownedLabItems.Contains(c.ID) && !Decor.Contains(c.ID)).Select(c => c.ID)))
                {
                    var item = Array.Find(PersonalLab.Catalog, c => c.ID == id);
                    bool owned = Data.ownedLabItems.Contains(id);
                    LabStage.ShopCard(grid.transform, id, item.Name, LabUI.Prompt(item.Description), DecorArt.Decor(id), Color.white, item.Price, owned, null,
                        Data.labPlacements.Exists(p => p.itemID == id) ? "გადადგმა" : "დადგმა", () => Again(() => Use(id)));
                }
            else
                foreach (string kind in new[] { "floor", "wall" })
                    foreach (var style in CozyLabArt.Styles(kind))
                        LabStage.ShopCard(grid.transform, kind + ":" + style.ID, style.Name, kind == "floor" ? "იატაკი" : "კედლები", LabUI.Rounded(), style.Base,
                            style.Price == 0 || Data.labStyles.Contains(kind + ":" + style.ID) ? 0 : style.Price, CozyLabArt.Current(kind) == style, null, "ახლა ეს გაქვს", () => Again(() => Personal.Restyle(kind, style)));
        }
    }
}
