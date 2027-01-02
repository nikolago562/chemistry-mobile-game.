using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Piece = ChemistryGame.GlassTable.Piece;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Stuff = ChemistryGame.GlassTable.Stuff;

namespace ChemistryGame
{
    /// <summary>
    /// What comes next, always in the same corner under the clock: the thing that opens the next recipe with how much of it is saved, or the
    /// stars that are still missing. A hint can be missed; this stays. A tap opens the catalogue at that very thing.
    /// </summary>
    public sealed class NextCard : MonoBehaviour
    {
        public static NextCard Current { get; private set; }
        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static GlassLab Lab => Data.plain;
        private const float Wide = 262, High = 82, BarWide = 168;
        private GameObject card; private Image picture; private TMP_Text words; private RectTransform bar; private Image fill; private string shown; private float next;
        /// <summary>For checks; empty when it is not there.</summary>
        public string Words => card.activeSelf ? words.text : "";

        public static void Hud(LabGame game)
        {
            var holder = LabUI.Object(LabUI.Root, "შემდეგი მიზანი"); var self = holder.AddComponent<NextCard>(); var at = (RectTransform)holder.transform; at.anchorMin = at.anchorMax = at.pivot = new Vector2(0, 1); at.anchoredPosition = new Vector2(16, -14 - UiTokens.Icon - 10); at.sizeDelta = new Vector2(Wide, High);
            holder.AddComponent<HudFade>().Initialize(game); holder.AddComponent<SafeInset>(); var button = LabUI.Button(holder.transform, "", Press, High); button.name = "შემდეგი"; button.GetComponent<Image>().color = UiTokens.Paper; var area = (RectTransform)button.transform; LabUI.Fill(area); self.card = button.gameObject;
            self.picture = GlassBench.Pin(area, "სურათი", new Vector2(0, 0.5f), new Vector2(42, 3), Vector2.one * 54, GlassArt.Good(Recipe.PureWater), 1); self.words = button.GetComponentInChildren<TMP_Text>(); SchoolPick.Style(self.words, 14, 20); self.words.alignment = TextAlignmentOptions.MidlineLeft; self.words.lineSpacing = -12; self.words.rectTransform.offsetMin = new Vector2(80, 28); self.words.rectTransform.offsetMax = new Vector2(-8, -6);
            var back = GlassBench.Pin(area, "ზოლი", new Vector2(0, 0), new Vector2(80 + BarWide / 2, 20), new Vector2(BarWide, 9), null, 1); back.color = new Color32(206, 180, 138, 255); self.bar = back.rectTransform; self.fill = ReactionWorkbench.Rect(back.transform, "სავსე", Vector2.zero, new Vector2(0, 9), UiTokens.Sage); self.fill.raycastTarget = false; var f = self.fill.rectTransform; f.anchorMin = f.anchorMax = f.pivot = new Vector2(0, 0.5f); f.anchoredPosition = Vector2.zero;
            Current = self; self.Show();
        }
        private void OnDestroy() { if (Current == this) Current = null; }
        private static void Press()
        {
            var game = LabGame.Instance; if (ScreenFade.Busy || game.Dialogue.IsOpen || LabUI.AnyOpen || GlassMove.Current != null) return;
            if (Far) { if (GlassRoom.Inside) GlassStyle.Open(roof: true); else game.HUD.Notify("შუშის სახურავი შენს ლაბორატორიას დაადგება."); return; }
            if (Lab.WishPrice == 0) { var (what, _, _) = Star(); if (what != Recipe.None) game.HUD.Notify(GlassGuide.Name(what) + ": " + GlassBench.Asks(what)); return; }
            if (GlassRoom.Inside) GlassStore.OpenWish(); else game.HUD.Notify("კატალოგი შენს ლაბორატორიაშია.");
        }

        /// <summary>The closed recipe that is nearest, and how far its star is.</summary>
        private static (Recipe what, int have, int need) Star()
        {
            (Recipe, int, int) best = default; float most = -1;
            for (var one = Recipe.Crystals; one <= GlassTable.Last; one++)
            {
                if (Lab.Knows(one)) continue; if (!Lab.Taught(one)) { if (most < 0) { most = 0; best = (one, 0, 0); } continue; }
                foreach (var (what, stars) in GlassLab.Opens(one)) { if (Lab.Met(what, stars)) continue; int need = GlassLab.Stars[stars - 1], have = Lab.points[(int)what]; if (Lab.Made(what) > 0 && (float)have / need > most) { most = (float)have / need; best = (one, have, need); } break; }
            }
            return best;
        }
        /// <summary>Every recipe is open and nothing is missing: what is left is the one big thing to save for.</summary>
        private static bool Far => !Lab.look.sky && Lab.WishPrice == 0 && Star().what == Recipe.None;
        private static Recipe For(Piece piece, Stuff stuff) { for (var one = Recipe.Crystals; one <= GlassTable.Last; one++) if (Lab.Knows(one) && (piece != Piece.None ? Lab.Lacks(one).Contains(piece) : Lab.Short(one).Contains(stuff))) return one; return Recipe.None; }

        private void Update() { if (Time.unscaledTime < next) return; next = Time.unscaledTime + 0.3f; Show(); }
        private void Show()
        {
            bool on = ConnectedLab.Compact && Data.profileCompleted && Lab.Served > 0 && GlassMove.Current == null && GlassStyle.Current == null && BedroomStyle.Current == null; if (!on) { card.SetActive(false); return; }
            var piece = Lab.Wished(); var stuff = Lab.WishedStuff(); int p = GlassLab.Price(piece), s = GlassLab.Price(stuff); Sprite art; string text; float part; bool ready = false;
            if (p > 0 || s > 0)
            {
                bool glass = p > 0 && (s == 0 || p <= s); int cost = glass ? Lab.Cost(piece, Data.chemCoins) : s; var opens = For(glass ? piece : Piece.None, stuff); ready = Data.chemCoins >= cost; art = glass ? GlassArt.Sprite(piece) : GlassArt.Bottle(stuff); part = cost == 0 ? 1 : Mathf.Clamp01((float)Data.chemCoins / cost);
                int lacks = opens == Recipe.None ? 1 : Lab.Lacks(opens).Count + Lab.Short(opens).Count;
                text = "<b>" + (glass ? GlassGuide.Name(piece) : GlassGuide.Name(stuff)) + "</b> " + Mathf.Min(Data.chemCoins, cost) + "/" + cost + "\n<size=84%>" + (ready ? "იყიდე! " : "") + GlassGuide.Name(opens) + (lacks > 1 ? ": კიდევ " + lacks + " რამ" : "") + "</size>";
            }
            else if (Far)
            {
                int cost = GlassLab.SkyPrice; ready = Data.chemCoins >= cost; art = SkyArt.Telescope; part = Mathf.Clamp01((float)Data.chemCoins / cost); text = "<b>შუშის სახურავი</b>\n<size=84%>" + (ready ? "უკვე გეყოფა!" : Data.chemCoins + "/" + cost + " ქიმქოინი") + "</size>";
            }
            else
            {
                var (what, have, need) = Star(); if (what == Recipe.None) { card.SetActive(false); return; } art = GlassArt.Good(what); part = need == 0 ? 0 : Mathf.Clamp01((float)have / need);
                text = "<b>" + GlassGuide.Name(what) + "</b>\n<size=84%>" + (need == 0 ? "სკოლაში, ატომებთან" : "ვარსკვლავამდე " + have + "/" + need) + "</size>";
            }
            card.SetActive(true); if (text == shown) return; shown = text; words.text = text; picture.sprite = art; picture.rectTransform.sizeDelta = SchoolPick.Fit(art, 54); fill.rectTransform.sizeDelta = new Vector2(BarWide * part, 9); card.GetComponent<Image>().color = ready ? UiTokens.Gold : UiTokens.Paper;
        }
    }
}
