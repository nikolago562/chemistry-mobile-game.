using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// The academy supply catalogue: coloured section tabs, a grid of illustrated item cards with
    /// price tags, owned / worn status, and weekly prizes shown as silhouettes until won.
    /// </summary>
    public sealed class CosmeticShopUI : MonoBehaviour
    {
        private LabGame game;
        private LabWindow window;
        private RectTransform content;
        private TMP_Text balance;
        private CosmeticCategory category;
        private readonly System.Collections.Generic.List<Button> tabs = new System.Collections.Generic.List<Button>();
        private static readonly string[] Names = { "სათვალე", "ხალათები", "ქუდები", "მაგიდის დეკორი" };

        public void Initialize(LabGame lab) => game = lab;
        public void Toggle() { if (window != null) window.Close(); else Open(); }
        public void Open()
        {
            if (window != null) { LabUI.BringToFront(window); return; }
            window = LabUI.Window("აკადემიის მარაგების კატალოგი", 1060, 650);
            window.Card.GetComponent<Image>().color = UiTokens.Enamel;
            window.Closed = () => window = null;
            var top = LabUI.Row(window.Body, "კატალოგის თავი", 12); LabUI.Size(top.gameObject, 36);
            balance = UIArt.Chip(top.transform, LabIcon.Coin, "", UiTokens.Brass);
            var tabRow = LabUI.Row(window.Body, "კატეგორიები", 8);
            LabUI.Size(tabRow.gameObject, UiTokens.Secondary);
            tabs.Clear();
            for (int i = 0; i < Names.Length; i++)
            {
                var value = (CosmeticCategory)i;
                var tab = LabUI.Button(tabRow.transform, Names[i], () =>
                {
                    if (category == value) return;
                    category = value;
                    Refresh();
                    var scroll = content.GetComponentInParent<ScrollRect>();
                    scroll.StopMovement();
                    scroll.verticalNormalizedPosition = 1;
                }, UiTokens.Secondary);
                BenchScene.Ink(tab, UiTokens.Minimum, UiTokens.Label);
                tabs.Add(tab);
            }
            content = LabUI.Scroll(window.Body);
            Refresh();
        }

        private void Refresh()
        {
            foreach (Transform child in content) { child.gameObject.SetActive(false); Destroy(child.gameObject); }
            var save = GameSaveManager.Instance;
            balance.text = save.Data.chemCoins + " ქიმქოინი";
            for (int i = 0; i < tabs.Count; i++)
            {
                bool on = i == (int)category;
                tabs[i].GetComponent<Image>().color = on ? UiTokens.Brass : UiTokens.LightSage; LabUI.Pick(tabs[i], on);
            }
            var grid = LabUI.Object(content, "კატალოგი", typeof(GridLayoutGroup)).GetComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(310, 286); grid.spacing = new Vector2(14, 14);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount = 3;
            var fit = grid.gameObject.AddComponent<ContentSizeFitter>(); fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            foreach (var item in game.cosmetics.Where(c => c.category == category)) ItemCard(grid.transform, item);
        }

        private static Sprite Illustration(CosmeticItemSO item) =>
            item.category == CosmeticCategory.HairOrHat ? PixelArt.Hat(item.weeklyExclusive)
            : item.category == CosmeticCategory.SafetyGoggles ? PixelArt.Goggles()
            : item.itemID == "decor_globe" ? PixelArt.Globe() : item.itemID == "decor_poster" ? PixelArt.Poster()
            : item.category == CosmeticCategory.PersonalDeskDecor ? PixelArt.Flask() : LabIcons.Get(LabIcon.Coat);

        private void ItemCard(Transform parent, CosmeticItemSO item)
        {
            var save = GameSaveManager.Instance;
            bool owned = save.Data.unlockedCosmeticIDs.Contains(item.itemID);
            string equipped = category == CosmeticCategory.LabCoat ? save.Data.equippedLabCoatID
                : category == CosmeticCategory.PersonalDeskDecor ? save.Data.equippedDeskDecorID : save.Data.equippedHatOrGogglesID;
            bool wearing = equipped == item.itemID, prize = item.weeklyExclusive && !owned, affordable = save.Data.chemCoins >= item.price;

            var card = LabUI.Panel(parent, item.displayName, LabUI.Paper);
            LabUI.Shadow(card, 4);
            var plate = LabUI.Panel(card.transform, "ილუსტრაცია", UiTokens.LightSage);
            var pr = plate.rectTransform; pr.anchorMin = new Vector2(0, 1); pr.anchorMax = Vector2.one; pr.pivot = new Vector2(0.5f, 1);
            pr.offsetMin = new Vector2(12, -118); pr.offsetMax = new Vector2(-12, -12);
            bool whiteCoat = item.category == CosmeticCategory.LabCoat && item.itemID == "coat_white";
            var art = UIArt.Picture(plate.transform, "ნივთი", Illustration(item), new Vector2(150, 84),
                prize ? new Color(0.2f, 0.24f, 0.22f, 0.65f) : whiteCoat ? Color.white : item.color);
            if (prize) Badge(plate.transform, "კვირის პრიზი", UiTokens.Worktop);

            var name = LabUI.Text(card.transform, "<b>" + item.displayName + "</b>", UiTokens.Label, UiTokens.Ink);
            name.enableAutoSizing = true; name.fontSizeMin = UiTokens.Minimum; name.fontSizeMax = 19;
            Place(name.rectTransform, new Vector2(16, 134), new Vector2(-16, -124));
            var description = LabUI.Text(card.transform, item.description, UiTokens.Minimum, UiTokens.Ink);
            description.enableAutoSizing = true; description.fontSizeMin = UiTokens.Minimum; description.fontSizeMax = UiTokens.Minimum;
            description.overflowMode = TextOverflowModes.Ellipsis;
            Place(description.rectTransform, new Vector2(16, 86), new Vector2(-16, -152));

            string label = wearing ? "მორგებულია" : owned ? "მორგება" : prize ? "მოიგე რეიტინგში" : item.price + " ქიმქოინი";
            var buy = LabUI.Button(card.transform, label, () =>
            {
                if (!save.PurchaseAndEquip(item)) return;
                AudioManager.Instance?.Coin();
                Juice.Confetti(card.transform, 2, 90);
                Refresh();
            }, UiTokens.Secondary);
            var bl = (RectTransform)buy.transform; bl.anchorMin = new Vector2(0, 0); bl.anchorMax = new Vector2(1, 0); bl.pivot = new Vector2(0.5f, 0);
            bl.offsetMin = new Vector2(14, 10); bl.offsetMax = new Vector2(-14, 82);
            buy.GetComponent<LayoutElement>().ignoreLayout = true;
            buy.GetComponent<Image>().color = wearing || owned ? UiTokens.LightSage : !prize && affordable ? UiTokens.Brass : LabUI.Soft;
            BenchScene.Ink(buy, UiTokens.Minimum, UiTokens.Label);
            if (!owned && !prize)
            {   // a coin on the price tag
                var coin = LabUI.Icon(buy.transform, LabIcon.Coin, Color.white);
                var cr = coin.rectTransform; cr.anchorMin = cr.anchorMax = new Vector2(0, 0.58f); cr.sizeDelta = Vector2.one * 24; cr.anchoredPosition = new Vector2(22, 0);
            }
            buy.interactable = !wearing && (owned || !item.weeklyExclusive && affordable);
        }

        private static void Badge(Transform parent, string text, Color color)
        {
            var tag = LabUI.Panel(parent, text, color);
            var r = tag.rectTransform; r.anchorMin = r.anchorMax = r.pivot = Vector2.one; r.anchoredPosition = new Vector2(-6, -6); r.sizeDelta = new Vector2(180, 34);
            var label = LabUI.Text(tag.transform, text, UiTokens.Minimum, Color.white); label.alignment = TextAlignmentOptions.Center; label.fontStyle = FontStyles.Bold;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            LabUI.Fill(label.rectTransform, 4);
        }

        private static void Place(RectTransform rect, Vector2 min, Vector2 maxFromTop)
        {
            rect.anchorMin = new Vector2(0, 0); rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(min.x, min.y); rect.offsetMax = new Vector2(maxFromTop.x, maxFromTop.y);
        }
    }
}
