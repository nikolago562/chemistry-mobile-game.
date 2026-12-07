using System.Linq;
using TMPro;
using UnityEngine;

namespace ChemistryGame
{
    public sealed class LabWorkshopUI : MonoBehaviour
    {
        private PersonalLab lab;
        private LabWindow window;
        private string selected = "molecule", tab = "shop";
        private bool decorShop, styleShop;
        private TMP_Text status;
        public bool IsOpen => window != null;
        public void Initialize(PersonalLab owner) => lab = owner;
        public void Toggle() { if (window != null) window.Close(); else Open(); }
        public void Open()
        {
            if (!lab.Inside) return;
            if (window != null) { LabUI.BringToFront(window); return; }
            window = LabUI.Window("შენი ლაბორატორია • აღჭურვილობა და მოწყობა", 1100, 650);
            window.Closed = () => window = null;
            Render();
        }
        private void Render()
        {
            foreach (Transform child in window.Body) { child.gameObject.SetActive(false); Destroy(child.gameObject); }
            var save = GameSaveManager.Instance;
            var tabs = LabUI.Row(window.Body, "ჩანართები", 10);
            // In the redesign buying lives in the order board's tabs; the workshop only arranges.
            if (Opening.Enabled) tab = "layout";
            else
            {
                Tab(tabs.transform, "მაღაზია", "shop");
                Tab(tabs.transform, "ოთახის მოწყობა", "layout");
                Tab(tabs.transform, "გაფართოება", "upgrade");
            }
            var coins = LabUI.Pill(tabs.transform, save.Data.chemCoins + " ქიმქოინი", LabUI.Mint, 180);
            if (lab.Inside) LabUI.Size(LabUI.Secondary(tabs.transform, "ფოტო", () => { window.Close(); lab.PhotoMode(); }).gameObject, 46, 110, 0);
            status = LabUI.Text(window.Body, "", 16, LabUI.Muted); LabUI.Size(status.gameObject, 34);
            if (tab == "shop") Shop(); else if (tab == "layout") { if (Opening.Enabled) Zones(); else Layout(); } else Upgrade();
        }
        private void Tab(Transform parent, string name, string id)
        {
            var button = tab == id ? LabUI.Button(parent, name, () => { tab = id; Render(); }) :
                LabUI.Secondary(parent, name, () => { tab = id; Render(); });
            LabUI.Size(button.gameObject, 46, -1, 1);
        }
        private void Shop()
        {
            status.text = styleShop ? "იატაკი, კედლები და მაგიდები: იყიდე ერთხელ და შეცვალე, როცა გინდა." : decorShop ? "დეკორაციები ცვლის ოთახის განწყობას • სიმშვიდე: " + PersonalDecor.CalmName : "იყიდე ერთხელ • ჩაატარე ცდები უფასოდ • შეცვალე განლაგება ნებისმიერ დროს";
            var kinds = LabUI.Row(window.Body, "კატეგორია", 10); LabUI.Size(kinds.gameObject, 40);
            void Shelf(string name, bool on, System.Action pick) =>
                LabUI.Size((on ? LabUI.Button(kinds.transform, name, () => { }, 38) : LabUI.Secondary(kinds.transform, name, () => { pick(); Render(); }, 38)).gameObject, 38, -1, 1);
            Shelf("აღჭურვილობა", !decorShop && !styleShop, () => { decorShop = false; styleShop = false; });
            Shelf("დეკორაციები", decorShop && !styleShop, () => { decorShop = true; styleShop = false; });
            Shelf("ოთახის სტილი", styleShop, () => styleShop = true);
            if (decorShop && !styleShop)
            {
                var sets = string.Join(" • ", LabProgress.FurnitureSets.Select(s => LabProgress.Catalog.First(c => c.ID == "set:" + s.id).Name + " " +
                    (LabProgress.Owns("set:" + s.id) ? "შენია" : s.items.Count(i => GameSaveManager.Instance.Data.labPlacements.Any(p => p.itemID == i)) + "/3")));
                var line = LabUI.Text(window.Body, "ნაკრებები (სამივე დადგი: ქიმქოინები და სიმშვიდე): " + sets, 14, LabUI.Muted);
                line.enableAutoSizing = true; line.fontSizeMin = UiTokens.Minimum; line.fontSizeMax = UiTokens.Minimum; LabUI.Size(line.gameObject, 40);
            }
            var content = LabUI.Scroll(window.Body);
            if (styleShop) { Styles(content); return; }
            foreach (var item in PersonalLab.Catalog.Where(c => c.Decor == decorShop))
            {
                bool owned = GameSaveManager.Instance.Data.ownedLabItems.Contains(item.ID);
                bool locked = !owned && LabProgress.ReputationLevel < item.ReputationLevel;
                bool earned = !owned && !string.IsNullOrEmpty(item.Unlock);
                var card = LabUI.Card(content, item.Name, LabUI.Soft, 14);
                var row = LabUI.Row(card.transform, item.Name, 16);
                var icon = LabUI.Icon(row.transform, LabIcon.Flask, item.Color); LabUI.Size(icon.gameObject, 58, 58);
                var copy = LabUI.Column(row.transform, "აღწერა", 4); LabUI.Size(copy.gameObject, 72, -1, 1);
                var title = LabUI.Text(copy.transform, item.Name, 21, item.Color); title.fontStyle = FontStyles.Bold; LabUI.Size(title.gameObject, 28);
                var description = LabUI.Text(copy.transform, item.Description, 16);
                description.enableAutoSizing = true; description.fontSizeMin = UiTokens.Minimum; description.fontSizeMax = UiTokens.Minimum;
                LabUI.Size(description.gameObject, 40);
                string label = owned ? "მოწყობა" : earned ? "იხსნება: " + item.Unlock : locked ? "საჭიროა: " + LabProgress.ReputationTitles[item.ReputationLevel]
                    : item.Price == 0 ? "უფასოა • აიღე" : item.Price + " ქიმქოინი • ყიდვა";
                var buy = LabUI.Button(row.transform, label, () =>
                {
                    if (earned || locked) { status.text = earned ? "ეს ნივთი იყიდება არა, იმსახურება: " + item.Unlock + "." : "გაზარდე ლაბორატორიის რეპუტაცია: კვლევები, თხოვნები და ბაზრობები."; return; }
                    if (!owned && !lab.Buy(item.ID)) { status.text = "ქიმქოინები არ გყოფნის. შეასრულე დავალებები, დააგროვე ქიმქოინები და დაბრუნდი."; return; }
                    selected = item.ID; tab = "layout"; Render();
                });
                buy.interactable = !(earned || locked) || true;
                if (earned || locked) buy.GetComponent<UnityEngine.UI.Image>().color = LabUI.Muted;
                buy.GetComponentInChildren<TMP_Text>().fontSizeMin = UiTokens.Minimum;
                LabUI.Size(buy.gameObject, 48, 240, 0);
            }
        }
        private void Styles(Transform content)
        {
            var data = GameSaveManager.Instance.Data;
            void Row(string kind, CozyLabArt.RoomStyle style)
            {
                bool floor = kind == "floor";
                bool owned = style.Price == 0 || data.labStyles.Contains(kind + ":" + style.ID);
                bool worn = CozyLabArt.Current(kind) == style;
                var card = LabUI.Card(content, style.Name, LabUI.Soft, 14);
                var row = LabUI.Row(card.transform, style.Name, 16);
                var swatch = LabUI.Panel(row.transform, "ნიმუში", style.Base); LabUI.Size(swatch.gameObject, 58, 58, 0);
                var stripe = LabUI.Panel(swatch.transform, "ზოლი", floor ? style.Line : style.Detail);
                var stripeRect = stripe.rectTransform; stripeRect.anchorMin = new Vector2(0, 0); stripeRect.anchorMax = new Vector2(1, 0.25f); stripeRect.offsetMin = stripeRect.offsetMax = Vector2.zero;
                var copy = LabUI.Column(row.transform, "აღწერა", 4); LabUI.Size(copy.gameObject, 60, -1, 1);
                var title = LabUI.Text(copy.transform, style.Name, 21, LabUI.Ink); title.fontStyle = FontStyles.Bold; LabUI.Size(title.gameObject, 28);
                LabUI.Size(LabUI.Text(copy.transform, floor ? "იატაკი" : kind == "wall" ? "კედლები" : "ცდების მაგიდები", 16, LabUI.Muted).gameObject, 24);
                string label = worn ? "ახლა ეს გაქვს" : owned ? "არჩევა" : style.Price + " ქიმქოინი • ყიდვა";
                var pick = LabUI.Button(row.transform, label, () =>
                {
                    if (worn) return;
                    if (!lab.Restyle(kind, style)) { status.text = "ქიმქოინები არ გყოფნის. შეასრულე დავალებები და დაბრუნდი."; return; }
                    Render();
                });
                if (worn) pick.GetComponent<UnityEngine.UI.Image>().color = LabUI.Muted;
                LabUI.Size(pick.gameObject, 48, 240, 0);
            }
            foreach (string kind in new[] { "floor", "wall", "table" })
                foreach (var style in CozyLabArt.Styles(kind)) Row(kind, style);
        }
        private void Layout()
        {
            status.text = "აირჩიე ნივთი, შემდეგ უჯრა. დაკავებულ უჯრაზე დადებისას ნივთები ადგილს გაცვლიან. კარის წინ ორი უჯრა თავისუფალი რჩება.";
            var split = LabUI.Row(window.Body, "მოწყობა", 20); LabUI.FlexibleHeight(split.gameObject);
            var inventory = LabUI.Card(split.transform, "შენი ნივთები", LabUI.Soft, 16);
            LabUI.Size(inventory.gameObject, 390, 270, 0);
            LabUI.Size(LabUI.Text(inventory.transform, "შენი აღჭურვილობა", 20).gameObject, 30);
            var owned = PersonalLab.Catalog.Where(c => GameSaveManager.Instance.Data.ownedLabItems.Contains(c.ID)).ToArray();
            if (!owned.Any())
                LabUI.Size(LabUI.Text(inventory.transform, "ჯერ მაღაზიის ჩანართიდან იყიდე პირველი ხელსაწყო.", 18).gameObject, 100);
            var inventoryList = LabUI.Scroll(inventory.transform);
            foreach (var item in owned)
            {
                var choose = LabUI.Button(inventoryList, (selected == item.ID ? "● " : "") + item.Name, () => { selected = item.ID; Render(); }, 54);
                choose.GetComponent<UnityEngine.UI.Image>().color = selected == item.ID ? item.Color : LabUI.Navy;
            }
            if (owned.Any(c => c.ID == selected))
                LabUI.Secondary(inventory.transform, "აღჭურვილობის შენახვა", () => { lab.Store(selected); Render(); });
            var plan = LabUI.Column(split.transform, "ოთახის გეგმა", 8); LabUI.Size(plan.gameObject, 390, -1, 1);
            LabUI.Size(LabUI.Text(plan.transform, "ოთახის გეგმა • ზედხედიდან", 20).gameObject, 30);
            for (int row = lab.Rows - 1; row >= 0; row--)
            {
                var line = LabUI.Row(plan.transform, "რიგი", 7);
                for (int col = 0; col < lab.Columns; col++)
                {
                    int c = col, r = row;
                    bool entrance = lab.IsEntranceCell(c, r);
                    var placed = GameSaveManager.Instance.Data.labPlacements.FirstOrDefault(p => p.column == c && p.row == r);
                    var item = placed == null ? null : PersonalLab.Catalog.FirstOrDefault(i => i.ID == placed.itemID);
                    var button = LabUI.Button(line.transform, entrance ? "გასასვლელი" : item == null ? "+" : item.Name, () =>
                    {
                        if (!lab.Place(selected, c, r))
                        { status.text = "აირჩიე შეძენილი აღჭურვილობა და თავისუფალი უჯრა. თუ ამ ადგილას დგახარ, ჯერ გვერდზე გადადი."; status.color = LabUI.Coral; return; }
                        Render();
                    }, CellHeight);
                    button.interactable = !entrance;
                    button.GetComponent<UnityEngine.UI.Image>().color = item?.Color ?? new Color32(216, 226, 228, 255);
                    button.GetComponentInChildren<TMP_Text>().color = item == null ? LabUI.Muted : Color.white;
                    button.GetComponentInChildren<TMP_Text>().fontSizeMin = UiTokens.Minimum;
                    button.GetComponentInChildren<TMP_Text>().fontSizeMax = UiTokens.Minimum;
                    LabUI.Size(button.gameObject, CellHeight, -1, 1);
                }
            }
            LabUI.Size(LabUI.Text(plan.transform, "↑ კარი ზედა კედელშია • მის წინ ორი ადგილი თავისუფალი რჩება", 16, LabUI.Muted).gameObject, 44);
        }
        /// <summary>The slot picked in the zone plan (zone, slot); -1 when none.</summary>
        private int pickedZone = -1, pickedSlot = -1;
        /// <summary>
        /// Placement by zones (07 §1.5): each zone lists its slots for this stage; tapping a slot shows only the items that fit it,
        /// and tapping one puts it there (an item standing elsewhere moves).
        /// </summary>
        private void Zones()
        {
            var data = GameSaveManager.Instance.Data;
            status.text = "შეეხე ადგილს და აირჩიე, რა დადგა იქ. ყოველ ადგილს თავისი ნივთები ერგება.";
            var split = LabUI.Row(window.Body, "მოწყობა", 20); LabUI.FlexibleHeight(split.gameObject);
            var plan = LabUI.Column(split.transform, "ზონები", 8); LabUI.Size(plan.gameObject, 390, -1, 1);
            for (int z = 0; z < PersonalLab.ZoneNames.Length; z++)
            {
                int slots = lab.Slots((PersonalLab.Zone)z);
                if (slots == 0) continue;
                var line = LabUI.Row(plan.transform, PersonalLab.ZoneNames[z], 7); LabUI.Size(line.gameObject, 64);
                var name = LabUI.Text(line.transform, PersonalLab.ZoneNames[z], UiTokens.Minimum, LabUI.Ink); LabUI.Size(name.gameObject, 60, 190, 0);
                for (int i = 0; i < slots; i++)
                {
                    int zone = z, slot = i;
                    var placed = data.labPlacements.FirstOrDefault(p => p.row == zone && p.column == slot);
                    var item = placed == null ? null : PersonalLab.Catalog.FirstOrDefault(c => c.ID == placed.itemID);
                    bool picked = pickedZone == zone && pickedSlot == slot;
                    var button = LabUI.Button(line.transform, item == null ? "+" : item.Name, () => { pickedZone = zone; pickedSlot = slot; Render(); }, 60);
                    button.GetComponent<UnityEngine.UI.Image>().color = picked ? UiTokens.Accent : item?.Color ?? new Color32(216, 226, 228, 255);
                    var text = button.GetComponentInChildren<TMP_Text>();
                    text.color = item == null || picked ? UiTokens.Ink : Color.white; text.fontSizeMin = text.fontSizeMax = UiTokens.Minimum;
                    LabUI.Size(button.gameObject, 60, -1, 1);
                }
            }
            var side = LabUI.Card(split.transform, "ნივთები", LabUI.Soft, 16); LabUI.Size(side.gameObject, 390, 330, 0);
            if (pickedZone < 0 || pickedSlot >= lab.Slots((PersonalLab.Zone)pickedZone))
            {
                LabUI.Size(LabUI.Text(side.transform, "აირჩიე ადგილი მარცხნივ.", UiTokens.Minimum, LabUI.Muted).gameObject, 60);
                return;
            }
            LabUI.Size(LabUI.Text(side.transform, PersonalLab.ZoneNames[pickedZone] + " • ადგილი " + (pickedSlot + 1), UiTokens.Label, LabUI.Ink).gameObject, 34);
            var fits = PersonalLab.Catalog.Where(c => data.ownedLabItems.Contains(c.ID) && (int)PersonalLab.ZoneOf(c) == pickedZone).ToArray();
            if (fits.Length == 0) LabUI.Size(LabUI.Text(side.transform, "ამ ადგილისთვის ნივთი ჯერ არ გაქვს. იყიდე მაღაზიაში.", UiTokens.Minimum, LabUI.Muted).gameObject, 80);
            var list = LabUI.Scroll(side.transform);
            foreach (var item in fits)
            {
                var pick = item;
                var choose = LabUI.Button(list, item.Name, () =>
                {
                    if (!lab.Place(pick.ID, pickedSlot, pickedZone)) { status.text = "აქ ახლა ვერ დადგება: გადადი გვერდზე და სცადე ისევ."; status.color = LabUI.Coral; return; }
                    Render();
                }, 60);
                choose.GetComponent<UnityEngine.UI.Image>().color = item.Color;
                choose.GetComponentInChildren<TMP_Text>().fontSizeMin = UiTokens.Minimum;
            }
            var here = data.labPlacements.FirstOrDefault(p => p.row == pickedZone && p.column == pickedSlot);
            if (here != null) LabUI.Secondary(side.transform, "ადგილის გათავისუფლება", () => { lab.Store(here.itemID); Render(); });
        }
        private int CellHeight => lab.Rows >= 5 ? 48 : lab.Rows == 4 ? 61 : 76;
        private void Upgrade()
        {
            int level = lab.Level;
            bool max = level >= PersonalLab.ExpansionPrices.Length;
            status.text = "შეძენილი აღჭურვილობა და განლაგება ყოველი გაფართოებისას შენარჩუნდება.";
            var card = LabUI.Card(window.Body, "მეტი ადგილი შენი აღმოჩენებისთვის", LabUI.Soft, 28);
            LabUI.FlexibleHeight(card.gameObject);
            LabUI.Size(LabUI.Text(card.transform, max ? "ყველაზე დიდი ლაბორატორია შენია!" : "გაფართოება " + (level + 1) + " / " + PersonalLab.ExpansionPrices.Length, 30, LabUI.Green).gameObject, 55);
            string sizes = "";
            for (int i = 0; i < PersonalLab.LevelColumns.Length; i++)
                if (Opening.Enabled) sizes += (i == level ? "→ " : "") + (i + 1) + ". " + LabStage.StageNames[i] + (i > 0 ? " • " + PersonalLab.ExpansionPrices[i - 1] + " ქიმქოინი • " + LabProgress.ReputationTitles[PersonalLab.ExpansionReputation[i - 1]] : "") + "\n";
                else sizes += (i == level ? "→ " : "") + PersonalLab.LevelColumns[i] + " × " + PersonalLab.LevelRows[i] + " (" + (PersonalLab.LevelColumns[i] * PersonalLab.LevelRows[i] - 2) + " ადგილი)" +
                    (i > 0 ? " • " + PersonalLab.ExpansionPrices[i - 1] + " ქიმქოინი" + (PersonalLab.ExpansionReputation[i - 1] > 0 ? " • " + LabProgress.ReputationTitles[PersonalLab.ExpansionReputation[i - 1]] : "") : " • საწყისი") + "\n";
            LabUI.Size(LabUI.Text(card.transform, sizes + "\nკარის წინ ორი უჯრა გასავლელად რჩება. გადაადგილება და შენახვა უფასოა.", 21).gameObject, 220);
            var button = LabUI.Button(card.transform, max ? "უკვე მაქსიმალურია" : PersonalLab.ExpansionPrices[level] + " ქიმქოინი • გაფართოება", () =>
            {
                if (!lab.Expand())
                {
                    status.text = LabProgress.ReputationLevel < PersonalLab.ExpansionReputation[lab.Level] ? "ამ გაფართოებისთვის საჭიროა რეპუტაცია: " + LabProgress.ReputationTitles[PersonalLab.ExpansionReputation[lab.Level]] + "."
                        : "ქიმქოინები არ გყოფნის. გაფართოება მოგვიანებითაც შეგიძლია.";
                    return;
                }
                Render();
            }, 54);
            LabUI.Lock(button, max, "ლაბორატორია უკვე სრულად გაფართოებულია.");
        }
    }
}
