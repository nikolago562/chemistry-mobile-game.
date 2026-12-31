using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>The hall's board: who wants what, in pictures. Things are handed over to the people themselves.</summary>
    public static class AskBoard
    {
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;

        public static void Open()
        {
            if (!Lab.asks.seen) { Lab.asks.seen = true; GameSaveManager.Instance.Commit(); }
            var window = LabUI.Window("ვის რა უნდა", 1120, 640);
            window.Card.GetComponent<Image>().color = UiTokens.Enamel;
            var row = LabUI.Row(window.Body, "სურვილები", 14); row.childForceExpandWidth = true; LabUI.FlexibleHeight(row.gameObject);
            for (int i = 0; i < Lab.asks.list.Length; i++) if (Lab.asks.list[i].who != "") Card(row.transform, Lab.asks.list[i], i == SaltAsks.Weekly);
        }

        private static void Card(Transform row, SaltAsks.Ask ask, bool week)
        {
            bool have = !ask.done && Lab.asks.CanGive(Lab, ask.who);
            var card = LabUI.Card(row, ask.who, ask.done || have ? UiTokens.LightSage : UiTokens.Paper, 12); LabUI.Size(card.gameObject, -1, 100, 1); LabUI.FlexibleHeight(card.gameObject);
            TMP_Text Line(string text, float size, float height) { var line = LabUI.Text(card.transform, text, size, UiTokens.Ink); line.alignment = TextAlignmentOptions.Center; LabUI.Size(line.gameObject, height); return line; }
            Image Art(Sprite sprite, float height) { var art = LabUI.Object(card.transform, "სურათი", typeof(Image)); var image = art.GetComponent<Image>(); image.sprite = sprite; image.preserveAspect = true; image.raycastTarget = false; LabUI.Size(art, height); return image; }
            Line(week ? "კვირის დიდი სურვილი" : "დღეს", UiTokens.Minimum, 30);
            Art(Portraits.Get(ask.who, Mood.Happy, false), 96);
            Line(Classmates.Get(ask.who).Name, UiTokens.Body, 34).fontStyle = FontStyles.Bold;
            LabUI.FlexibleHeight(Art(Picture(ask.item), 84).gameObject);
            var name = Line(SaltAsks.Name(ask.item), UiTokens.Body, 60); name.enableAutoSizing = true; name.fontSizeMin = UiTokens.Minimum; name.fontSizeMax = UiTokens.Size(UiTokens.Body);
            Line(ask.done ? "მადლობა!" : ask.given + " / " + ask.count + "   +" + ask.pay, UiTokens.Body, 36).fontStyle = FontStyles.Bold;
            Line(have ? "გაქვს! წაუღე" : "", UiTokens.Minimum, 28);
        }

        public static Sprite Picture(string item) => item switch
        {
            "bomb" => ProductBench.BombSprite(0, false), "jar" => LabSchool.JarSprite,
            "paper" => ProductBench.PieceSprite(SaltMakes.Kind.Paper, -1), "soap" => ProductBench.PieceSprite(SaltMakes.Kind.Soap, -1), "chalk" => ProductBench.PieceSprite(SaltMakes.Kind.Chalk, 1),
            "cloth" => ProductBench.PieceSprite(SaltMakes.Kind.Dye, 0), "charm" => ProductBench.PieceSprite(SaltMakes.Kind.Charm, 0),
            "star" => WorkshopTable.StarSprite, "crystal" => WorkshopTable.CrystalSprite(3, false), "gas" => WorkshopTable.JarSprite, "loofah" => WorkshopTable.CropSprite(Workshop.Loofah),
            "flake" => GrowShelf.Crystal(SaltGrow.Kind.Flake), "stalactite" => GrowShelf.Crystal(SaltGrow.Kind.Stalactite), _ => GrowShelf.Crystal(SaltGrow.Kind.Egg),
        };

        /// <summary>A cork board on two legs with four pinned notes.</summary>
        internal static Sprite StandSprite => DecorArt.Paint("ask_board", 42, 42, p =>
        {
            Color32 ink = RoomArt.Ink, wood = new Color32(150, 104, 60, 255), cork = new Color32(206, 160, 104, 255), pin = new Color32(214, 84, 70, 255);
            p.Fill(5, 0, 8, 14, ink); p.Fill(33, 0, 36, 14, ink); p.Fill(6, 1, 7, 14, wood); p.Fill(34, 1, 35, 14, wood);
            p.Box(0, 11, 41, 41, wood, ink); p.Box(3, 14, 38, 38, cork, ink);
            for (int i = 0; i < 4; i++)
            {
                int x = 6 + i % 2 * 16, y = 16 + i / 2 * 11;
                p.Fill(x, y, x + 12, y + 8, i == 3 ? RoomArt.Brass : RoomArt.Cream); p.Fill(x + 2, y + 2, x + 9, y + 2, ink); p.Fill(x + 2, y + 4, x + 7, y + 4, ink); p.Fill(x + 6, y + 7, x + 7, y + 8, pin);
            }
        }, LabFixtures.PixelsPerUnit);
    }
}
