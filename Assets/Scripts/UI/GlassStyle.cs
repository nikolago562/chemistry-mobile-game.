using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Kind = ChemistryGame.GlassLook.Kind;

namespace ChemistryGame
{
    /// <summary>
    /// Phase 9.7: changing how the lab looks, in the lab itself. The player touches what should be different, or picks it from the list;
    /// every choice is seen in the room at once, and only what is kept is paid for.
    /// </summary>
    public sealed class GlassStyle : MonoBehaviour, IPointerDownHandler
    {
        public static GlassStyle Current { get; private set; }
        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static GlassLab Lab => Data.plain;
        private static GlassLook Look => Data.plain.look;
        private static GlassRoom Room => GlassRoom.Instance;
        public const string Wing = "მეორე ოთახი", Other = "სხვა ოთახი", Roof = "შუშის სახურავი", Buy = "ყიდვა"; public const float Side = 560;
        private LabWindow window; private RectTransform panel; private Transform tabs, cards, foot, centre; private TMP_Text words, purse;
        /// <summary>What is being changed, where, what is tried on and not owned (-1: nothing), and whether the second room is offered.</summary>
        public Kind Chosen { get; private set; } public int Place { get; private set; } private int tried = -1; private bool offer, roof; private int room;
        public string Words => words.text; public int View => room; public int Tried => tried;
        public static string CardName(Kind kind, int one) => GlassLook.Title(kind) + ": " + GlassLook.Name(kind, one);

        /// <param name="wing">Opens at the second room that can be bought.</param><param name="roof">Opens at the glass roof.</param>
        public static void Open(bool wing = false, bool roof = false)
        {
            if (!GlassRoom.Inside || Current != null) return; var window = BenchScene.Screen("მორთვა", out var bar); window.Card.GetComponent<Image>().color = Color.clear;
            var touch = LabUI.Panel(window.Card, "ოთახი", Color.clear); touch.sprite = null; touch.raycastTarget = true; touch.gameObject.AddComponent<LayoutElement>().ignoreLayout = true; LabUI.Fill(touch.rectTransform); touch.transform.SetAsFirstSibling();
            var self = touch.gameObject.AddComponent<GlassStyle>(); Current = self; self.window = window; self.Build(bar, wing, roof);
        }

        /// <summary>The sheet at the right of the screen with what is said on top, and the coins beside it.</summary>
        internal static (RectTransform panel, TMP_Text words, TMP_Text purse) Sheet(LabWindow window, RectTransform bar)
        {
            var back = LabUI.Panel(window.Card, "მორთვის ფურცელი", new Color32(0xE9, 0xDF, 0xC4, 255)); back.raycastTarget = true; back.gameObject.AddComponent<LayoutElement>().ignoreLayout = true; var panel = back.rectTransform; panel.anchorMin = new Vector2(1, 0); panel.anchorMax = Vector2.one; panel.pivot = new Vector2(1, 0.5f); panel.sizeDelta = new Vector2(Side, 0); panel.anchoredPosition = Vector2.zero; panel.SetSiblingIndex(1);
            var list = back.gameObject.AddComponent<VerticalLayoutGroup>(); list.padding = new RectOffset(14, 14, 12, 12); list.spacing = 8; list.childControlHeight = list.childControlWidth = true; list.childForceExpandHeight = false; list.childForceExpandWidth = true;
            bar.SetParent(panel, false); var words = bar.GetChild(1).GetComponent<TMP_Text>(); words.enableAutoSizing = true; words.fontSizeMin = 17; words.fontSizeMax = 25; words.textWrappingMode = TextWrappingModes.Normal; words.lineSpacing = -14;
            var bag = LabUI.Panel(window.Card, "ქიმქოინები", UiTokens.Paper); bag.gameObject.AddComponent<LayoutElement>().ignoreLayout = true; var spot = bag.rectTransform; spot.anchorMin = spot.anchorMax = spot.pivot = Vector2.one; spot.sizeDelta = new Vector2(176, 46); spot.anchoredPosition = new Vector2(-Side - 12, -14); var purse = LabUI.Text(bag.transform, "", 21, UiTokens.Ink); purse.alignment = TextAlignmentOptions.Center; LabUI.Fill(purse.rectTransform); return (panel, words, purse);
        }
        private void Build(RectTransform bar, bool wing, bool roof)
        {
            (panel, words, purse) = Sheet(window, bar); tabs = Grid(panel, "სია", 4, 62, 2); cards = Grid(panel, "არჩევანი", 4, 124, 3); foot = LabUI.Row(panel, "ქვედა", 10).transform; LabUI.Size(foot.gameObject, 62);
            var view = Camera.main.GetComponent<ClassroomCamera>(); centre = new GameObject("მორთვის ცენტრი").transform; Free();
            if (!Look.seen) { Look.seen = true; GameSaveManager.Instance.Commit(); } room = GlassRoom.RoomAt(Room.Local(LabGame.Instance.player.transform.position).x); Place = room;
            window.Closed += () =>
            {
                Look.Forget(); Current = null; Room.Dream(false); Room.Mark(null, 0); Room.Lit = -1; Destroy(centre.gameObject); view.Release(); Room.StepOut(); LabGame.Instance.Areas.Limit(GlassRoom.Area); GameSaveManager.Instance.Commit();
            };
            if (roof && !Look.sky) Offer(true); else if (wing && !Look.wing) Offer(); else { Aim(); Fill("შეეხე, რისი შეცვლაც გინდა!"); }
        }
        internal static Transform Grid(Transform panel, string name, int across, float high, int rows)
        {
            var go = LabUI.Object(panel, name, typeof(GridLayoutGroup)); var grid = go.GetComponent<GridLayoutGroup>(); grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount = across; grid.spacing = new Vector2(8, 8); grid.cellSize = new Vector2((Side - 28 - 8 * (across - 1)) / across, high); LabUI.Size(go, high * rows + 8 * (rows - 1)); return go.transform;
        }

        /// <summary>The camera may go anywhere while the lab is changed.</summary>
        private static void Free() { var middle = Room.World(new Vector2(4, 3)); Camera.main.GetComponent<ClassroomCamera>().SetRoom(middle - Vector2.one * 80, middle + Vector2.one * 80, true); }
        /// <summary>The room that is changed stands in the middle of what the list leaves free; the other one is dark.</summary>
        private void Aim()
        {
            bool up = offer && roof; var camera = Camera.main; float wide = 720 * camera.aspect, half = Mathf.Max(up ? 8.4f : 6.9f, 7.7f * 720 / (wide - Side)); centre.position = Room.World(new Vector2(room == 0 ? 0 : 11.4f, up ? 4.6f : 3)); Room.Dream(up); camera.GetComponent<ClassroomCamera>().Focus(centre, new Vector2(Side / 2 * 2 * half / 720, 0), Mathf.Max(648f, 1152f / camera.aspect) / (32f * half)); Room.Lit = room;
        }

        private void Fill(string say = null)
        {
            Ui.Clear(tabs); Ui.Clear(cards); Ui.Clear(foot); purse.text = Data.chemCoins + " ქიმქოინი";
            for (var kind = Kind.Wall; kind <= Kind.Stand; kind++) { var one = kind; var tab = LabUI.Secondary(tabs, GlassLook.Title(one), () => Pick(one, First(one)), 62); tab.name = GlassLook.Title(one); Small(tab, 15, 21); tab.GetComponent<Image>().color = !offer && one == Chosen ? UiTokens.Gold : UiTokens.Paper; }
            if (offer) { Offered(); return; }
            for (int i = 0; i < GlassLook.Count(Chosen); i++) Card(i); Room.Mark(Chosen, Place);
            if (tried >= 0)
            {
                int price = GlassLook.Price(Chosen, tried), left = price - Data.chemCoins; var buy = LabUI.Button(foot, left > 0 ? "კიდევ " + left + " ქიმქოინი გაკლია" : "იყიდე: " + price + " ქიმქოინი", Pay, 62); Price(buy, left);
            }
            else { var way = LabUI.Secondary(foot, Look.wing ? Other : Wing, () => { if (!Look.wing) { Offer(); return; } room = 1 - room; Look.Forget(); Place = First(Chosen); Aim(); Fill(); }, 62); way.name = Look.wing ? Other : Wing; Small(way, 17, 25); LabUI.Size(way.gameObject, 62, 0, 1); if (!Look.sky) { var high = LabUI.Secondary(foot, Roof, () => Offer(true), 62); high.name = Roof; Small(high, 17, 25); LabUI.Size(high.gameObject, 62, 0, 1); if (!Look.skySeen && Data.chemCoins >= GlassLab.SkyPrice) high.GetComponent<Image>().color = UiTokens.Gold; } }
            words.text = say ?? (tried >= 0 ? GlassLook.Name(Chosen, tried) + ": მოგწონს?" : GlassLook.Name(Chosen, Look.Real(Chosen, Place)) is var name && name == "არაფერი" ? GlassLook.Single(Chosen) ? "რა დავდოთ აქ?" : "აქ ჯერ არაფერია." : GlassLook.Title(Chosen) + ": " + name);
        }
        internal static void Small(Button button, float least, float most) { var text = button.GetComponentInChildren<TMP_Text>(); text.enableAutoSizing = true; text.fontSizeMin = least; text.fontSizeMax = most; text.color = UiTokens.Ink; text.textWrappingMode = TextWrappingModes.Normal; }
        private void Card(int one)
        {
            bool has = Look.Has(Chosen, one), on = Look.Shown(Chosen, Place) == one; var card = LabUI.Button(cards, "", () => Choose(one), 124); card.name = CardName(Chosen, one); card.GetComponent<Image>().color = on ? UiTokens.Gold : has ? UiTokens.Sage : UiTokens.Paper;
            var art = LookArt.Card(Chosen, one); if (art != null) { float k = Mathf.Min(96 / art.rect.width, 62 / art.rect.height); ReactionWorkbench.Rect(card.transform, "სურათი", new Vector2(0, 24), art.rect.size * k, Color.white, art).raycastTarget = false; }
            var text = card.GetComponentInChildren<TMP_Text>(); Caption(text); text.text = GlassLook.Name(Chosen, one) + (has ? "" : "\n<b>" + GlassLook.Price(Chosen, one) + "</b>");
        }

        /// <summary>The words under a card's picture.</summary>
        internal static void Caption(TMP_Text text) { text.richText = true; text.color = UiTokens.Ink; text.alignment = TextAlignmentOptions.Bottom; text.enableAutoSizing = true; text.fontSizeMin = 13; text.fontSizeMax = 18; text.textWrappingMode = TextWrappingModes.Normal; text.lineSpacing = -18; text.rectTransform.offsetMin = new Vector2(5, 9); text.rectTransform.offsetMax = new Vector2(-5, -70); }

        // ------------------------------------------------------------ choosing

        /// <summary>The first place of a kind in the room that is looked at; an empty one for things.</summary>
        private int First(Kind kind)
        {
            int all = Look.Places(kind, Lab.stands.Count), best = -1; for (int i = 0; i < all; i++) { if ((kind == Kind.Wood ? GlassRoom.RoomOf(i) : GlassLook.RoomOf(kind, i)) != room) continue; if (best < 0) best = i; if (GlassLook.Single(kind) && Look.Real(kind, i) == 0) return i; } return Mathf.Max(0, best);
        }
        public void Pick(Kind kind, int place) { if (offer) { offer = false; Aim(); } tried = -1; Look.Forget(); Chosen = kind; Place = place; Click(1.1f); Fill(); }
        public void Choose(int one)
        {
            if (Look.Has(Chosen, one)) { tried = -1; Look.Put(Chosen, Place, one); GameSaveManager.Instance.Commit(); Click(0.8f); } else { tried = one; Look.Try(Chosen, Place, one); Click(1.3f); } Fill();
        }
        private void Pay()
        {
            if (offer && roof)
            {
                if (!Lab.BuySky(ref Data.chemCoins)) return; Paid(); offer = false; for (int i = 0; i < Lab.stands.Count; i++) Room.Place(i, new Vector2(Lab.stands[i].x, Lab.stands[i].y), true); Aim(); Fill("ცა ახლა შენს ლაბორატორიაშია! საღამოს ტელესკოპში ჩაიხედე."); return;
            }
            if (offer)
            {
                if (!Lab.BuyWing(ref Data.chemCoins)) return; Paid(); offer = false; Room.Open(); Free(); room = 1; Chosen = Kind.Wall; Place = 1; Aim(); Fill("შენი მეორე ოთახია! აქ მესამე მაგიდაც დაეტევა."); return;
            }
            if (tried < 0 || !Look.Buy(Chosen, tried, ref Data.chemCoins)) return; int one = tried; tried = -1; Look.Put(Chosen, Place, one); Paid(); Fill(GlassLook.Name(Chosen, one) + " უკვე შენია! დარჩა " + Data.chemCoins + " ქიმქოინი.");
        }
        private static void Paid() { GameSaveManager.Instance.Commit(); AudioManager.Instance?.Coin(); if (!Data.effectsOff) AmbientAudio.Instance?.Sparkle(); LabGame.Instance.HUD?.Refresh(); }
        private static void Click(float pitch) { if (!Data.effectsOff) AmbientAudio.Instance?.SetDown(pitch); }

        private void Offer(bool high = false) { offer = true; roof = high; if (high) Look.skySeen = true; tried = -1; Look.Forget(); room = 0; Aim(); Fill(); }
        private void Offered()
        {
            Room.Mark(null, 0); words.text = roof ? "შუშის სახურავი და დიდი ტელესკოპი: საღამოს ვარსკვლავებს უყურებ. მხოლოდ სილამაზისთვის!" : "მეორე ოთახი: კიდევ ერთი მაგიდის ადგილი, თბილი ღუმელი და კარადა ყველაფრისთვის, რაც გაგიკეთებია.";
            foreach (var art in roof ? new[] { SkyArt.Telescope, SkyArt.Sight(0), SkyArt.Sight(2) } : new[] { LookArt.Stove, LookArt.Cabinet, GlassArt.Small }) { var card = LabUI.Panel(cards, "სურათი", UiTokens.Paper); float k = Mathf.Min(104 / art.rect.width, 104 / art.rect.height); ReactionWorkbench.Rect(card.transform, "ნივთი", Vector2.zero, art.rect.size * k, Color.white, art); }
            int cost = roof ? GlassLab.SkyPrice : GlassLab.WingPrice, left = cost - Data.chemCoins; var buy = LabUI.Button(foot, left > 0 ? "კიდევ " + left + " ქიმქოინი გაკლია" : "იყიდე: " + cost + " ქიმქოინი", Pay, 62); Price(buy, left);
        }
        internal static void Price(Button buy, int left) { buy.name = Buy; Small(buy, 17, 25); buy.GetComponentInChildren<TMP_Text>().color = UiTokens.Paper; LabUI.Size(buy.gameObject, 62, 0, 1); buy.interactable = left <= 0; }

        // ------------------------------------------------------------ touching the room itself

        public void OnPointerDown(PointerEventData e) => Touch(Room.Local(Camera.main.ScreenToWorldPoint(e.position)));
        /// <summary>Whatever is there is what will be changed.</summary>
        public void Touch(Vector2 at)
        {
            int there = GlassRoom.RoomAt(at.x); if (there != room) { room = there; Aim(); }
            for (int i = 0; i < Look.Places(Kind.Hang, 0); i++) if ((GlassRoom.HookAt[i] - at).magnitude < 0.8f) { Pick(Kind.Hang, i); return; }
            for (int i = 0; i < Look.Places(Kind.Stand, 0); i++) if ((GlassRoom.CornerAt[i] + new Vector2(0, 0.7f) - at).magnitude < 0.9f) { Pick(Kind.Stand, i); return; }
            for (int i = 0; i < Lab.stands.Count; i++) { var d = at - new Vector2(Lab.stands[i].x, Lab.stands[i].y); if (Mathf.Abs(d.x) < Lab.Span(i) / 2 && d.y > -0.2f && d.y < 1.6f) { Pick(Kind.Wood, i); return; } }
            float wall = at.y - SchoolAreas.BackWall; if (wall > 3) { Pick(Kind.Garland, room); return; } if (wall > 0) { foreach (float x in GlassRoom.Lamps(room)) if (Mathf.Abs(at.x - x) < 0.5f && wall > 1.6f) { Pick(Kind.Light, room); return; } Pick(Kind.Wall, room); return; }
            float middle = room == 0 ? 0 : 11.5f; Pick(Mathf.Abs(at.x - middle) < 2.7f && at.y > -1.8f && at.y < 0 ? Kind.Rug : Kind.Floor, room);
        }
    }
}
