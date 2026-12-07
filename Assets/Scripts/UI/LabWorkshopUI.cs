using System.Linq;
using TMPro;
using UnityEngine;

namespace ChemistryGame
{
    public sealed class LabWorkshopUI : MonoBehaviour
    {
        private PersonalLab lab;
        private LabWindow window;
        private TMP_Text status;
        public bool IsOpen => window != null;
        public void Initialize(PersonalLab owner) => lab = owner;
        public void Toggle() { if (window != null) window.Close(); else Open(); }
        public void Open()
        {
            if (!lab.Inside) return;
            if (window != null) { LabUI.BringToFront(window); return; }
            window = LabUI.Window("შენი ლაბორატორია • მოწყობა", 1100, 650);
            window.Closed = () => window = null;
            Render();
        }
        private void Render()
        {
            foreach (Transform child in window.Body) { child.gameObject.SetActive(false); Destroy(child.gameObject); }
            var save = GameSaveManager.Instance;
            var tabs = LabUI.Row(window.Body, "ჩანართები", 10);
            var coins = LabUI.Pill(tabs.transform, save.Data.chemCoins + " ქიმქოინი", LabUI.Mint, 180);
            if (lab.Inside) LabUI.Size(LabUI.Secondary(tabs.transform, "ფოტო", () => { window.Close(); lab.PhotoMode(); }).gameObject, 46, 110, 0);
            status = LabUI.Text(window.Body, "", 16, LabUI.Muted); LabUI.Size(status.gameObject, 34);
            Zones();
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
    }
}
