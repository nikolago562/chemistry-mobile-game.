using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// Decorating the bedroom in the bedroom itself, the way <see cref="GlassStyle"/> does it in the lab: a list at the side, everything is seen
    /// in the room before it is paid for, and touching a thing or a wall picks it.
    /// </summary>
    public sealed class BedroomStyle : MonoBehaviour, IPointerDownHandler
    {
        public static BedroomStyle Current { get; private set; }
        public enum Page { Things, Wall, Floor }
        public const string Move = "გადადგმა", Away = "შენახვა", Put = "დადგმა";
        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static PersonalLab Personal => LabGame.Instance.Personal;
        private static Bedroom Room => LabGame.Instance.GetComponent<Bedroom>();
        private LabWindow window; private RectTransform panel; private Transform tabs, cards, foot, centre; private TMP_Text words, purse;
        /// <summary>The thing or the style that is looked at; null: nothing yet.</summary>
        public string Chosen { get; private set; } public Page At { get; private set; }
        public string Words => words.text;
        public static string Title(Page page) => page switch { Page.Things => "ავეჯი", Page.Wall => "კედელი", _ => "იატაკი" };
        private string Kind => At == Page.Wall ? "wall" : "floor";

        public static void Open()
        {
            if (!Bedroom.Inside || Current != null) return; Data.saltLab.homeSeen = true;
            var window = BenchScene.Screen("მორთვა", out var bar); window.Card.GetComponent<Image>().color = Color.clear;
            var touch = LabUI.Panel(window.Card, "ოთახი", Color.clear); touch.sprite = null; touch.raycastTarget = true; touch.gameObject.AddComponent<LayoutElement>().ignoreLayout = true; LabUI.Fill(touch.rectTransform); touch.transform.SetAsFirstSibling();
            var self = touch.gameObject.AddComponent<BedroomStyle>(); Current = self; self.window = window; self.Build(bar);
        }

        private void Build(RectTransform bar)
        {
            (panel, words, purse) = GlassStyle.Sheet(window, bar);
            tabs = GlassStyle.Grid(panel, "სია", 3, 62, 1);
            var list = LabUI.Object(LabUI.Scroll(panel), "არჩევანი", typeof(GridLayoutGroup)).GetComponent<GridLayoutGroup>(); list.constraint = GridLayoutGroup.Constraint.FixedColumnCount; list.constraintCount = 4; list.spacing = new Vector2(8, 8); list.cellSize = new Vector2(122, 124); list.childAlignment = TextAnchor.UpperLeft; cards = list.transform;
            foot = LabUI.Row(panel, "ქვედა", 10).transform; LabUI.Size(foot.gameObject, 62);
            var view = Camera.main.GetComponent<ClassroomCamera>(); centre = new GameObject("მორთვის ცენტრი").transform; Vector2 middle = (Vector2)Bedroom.Root.position + new Vector2(0, 3); centre.position = middle; view.SetRoom(middle - Vector2.one * 80, middle + Vector2.one * 80, true);
            float wide = 720 * Camera.main.aspect, half = Mathf.Max(6.9f, 8.7f * 720 / (wide - GlassStyle.Side)); view.Focus(centre, new Vector2(GlassStyle.Side * half / 720, 0), Mathf.Max(648f, 1152f / Camera.main.aspect) / (32f * half));
            window.Closed += () =>
            {
                Current = null; Personal.TryOn(null); Room.Paint(); Destroy(centre.gameObject); view.Release(); LabGame.Instance.Areas.Limit(Bedroom.Area); GameSaveManager.Instance.Commit();
            };
            Fill("შეეხე, რისი შეცვლაც გინდა!");
        }

        // ------------------------------------------------------------ the list

        private static LabEquipment Thing(string id) => Array.Find(PersonalLab.Catalog, c => c.ID == id);
        private static bool Owned(string id) => Data.ownedLabItems.Contains(id);
        private static LabPlacement Stands(string id) => Data.labPlacements.Find(p => p.itemID == id);
        private bool Has(CozyLabArt.RoomStyle style) => style.Price == 0 || Data.labStyles.Contains(Kind + ":" + style.ID);
        /// <summary>The first wall is dark only in the old lab; in the bedroom it is a pale one.</summary>
        private static string Name(CozyLabArt.RoomStyle style) => style.ID == "navy" ? "ღია კედელი" : style.Name;
        private CozyLabArt.RoomStyle Style(string id) => Array.Find(CozyLabArt.Styles(Kind), s => s.ID == id);

        private void Fill(string say = null)
        {
            Ui.Clear(tabs); Ui.Clear(cards); Ui.Clear(foot); purse.text = Data.chemCoins + " ქიმქოინი";
            for (var page = Page.Things; page <= Page.Floor; page++) { var one = page; var tab = LabUI.Secondary(tabs, Title(one), () => Turn(one), 62); tab.name = Title(one); GlassStyle.Small(tab, 15, 21); tab.GetComponent<Image>().color = one == At ? UiTokens.Gold : UiTokens.Paper; }
            if (At == Page.Things)
            {
                foreach (string id in LabHome.Decor.Concat(PersonalLab.Catalog.Where(c => c.Decor && Owned(c.ID) && !LabHome.Decor.Contains(c.ID)).Select(c => c.ID)))
                { var item = Thing(id); bool stands = Stands(id) != null; Card(id, item.Name + (Owned(id) && !stands ? "\n<size=84%>შენახულია</size>" : ""), item.Price, Owned(id), DecorArt.Decor(id)); }
                if (Chosen != null) Things(Thing(Chosen));
            }
            else
            {
                foreach (var style in CozyLabArt.Styles(Kind)) Card(style.ID, Name(style), style.Price, Has(style), At == Page.Wall ? RoomArt.PersonalWall(style) : RoomArt.PersonalFloor(style));
                if (Chosen != null && !Has(Style(Chosen))) Buy(Style(Chosen).Price, true);
            }
            words.text = say ?? (Chosen == null ? "შეეხე, რისი შეცვლაც გინდა!" : At == Page.Things ? Thing(Chosen).Name + (Owned(Chosen) ? "" : Personal.Tried == null ? ": ადგილი აღარ არის. ჯერ რამე შეინახე." : ": მოგწონს?") : Name(Style(Chosen)) + (Has(Style(Chosen)) ? "" : ": მოგწონს?"));
        }
        private void Things(LabEquipment item)
        {
            if (!Owned(item.ID)) { Buy(item.Price, Personal.Tried != null); return; }
            bool stands = Stands(item.ID) != null; Act(stands ? Move : Put, () => Fill(Personal.Shift(item.ID) ? null : "თავისუფალი ადგილი აღარ არის. ჯერ რამე შეინახე.")); if (stands) Act(Away, () => { Personal.Store(item.ID); Fill(item.Name + " შენახულია. როცა გინდა, ისევ დადგი."); });
            void Act(string name, Action press) { var button = LabUI.Secondary(foot, name, () => { Click(0.8f); press(); }, 62); button.name = name; GlassStyle.Small(button, 17, 25); LabUI.Size(button.gameObject, 62, 0, 1); }
        }
        private void Buy(int price, bool can) { int left = price - Data.chemCoins; var buy = LabUI.Button(foot, left > 0 ? "კიდევ " + left + " ქიმქოინი გაკლია" : "იყიდე: " + price + " ქიმქოინი", Pay, 62); GlassStyle.Price(buy, left); if (!can) buy.interactable = false; }
        private void Card(string id, string name, int price, bool has, Sprite art)
        {
            bool on = id == Chosen || At == Page.Wall && Chosen == null && CozyLabArt.WallStyle.ID == id || At == Page.Floor && Chosen == null && CozyLabArt.FloorStyle.ID == id;
            var card = LabUI.Button(cards, "", () => Choose(id), 124); card.name = id; card.GetComponent<Image>().color = on ? UiTokens.Gold : has ? UiTokens.Sage : UiTokens.Paper;
            var size = art.rect.size * Mathf.Min(96 / art.rect.width, 62 / art.rect.height); ReactionWorkbench.Rect(card.transform, "სურათი", new Vector2(0, 24), size, Color.white, art).raycastTarget = false;
            var text = card.GetComponentInChildren<TMP_Text>(); GlassStyle.Caption(text); text.text = name + (has ? "" : "\n<b>" + price + "</b>");
        }

        // ------------------------------------------------------------ choosing

        public void Turn(Page page) { At = page; Chosen = null; Personal.TryOn(null); Room.Paint(); Click(1.1f); Fill(); }
        /// <summary>What is owned is used at once; anything else is only tried on.</summary>
        public void Choose(string id)
        {
            Chosen = id; Click(1.3f);
            if (At == Page.Things) Personal.TryOn(Owned(id) ? null : id);
            else if (Has(Style(id))) Personal.Restyle(Kind, Style(id));
            else Room.Paint(At == Page.Floor ? Style(id) : null, At == Page.Wall ? Style(id) : null);
            Fill();
        }
        private void Pay()
        {
            string name;
            if (At == Page.Things)
            {
                var spot = Personal.Tried; if (spot == null || !Personal.Buy(Chosen)) return; Personal.TryOn(null); Personal.Place(Chosen, spot.column, spot.row); name = Thing(Chosen).Name;
            }
            else { if (!Personal.Restyle(Kind, Style(Chosen))) return; name = Name(Style(Chosen)); }
            if (!Data.effectsOff) AmbientAudio.Instance?.Sparkle(); LabGame.Instance.HUD?.Refresh(); Fill(name + " უკვე შენია! დარჩა " + Data.chemCoins + " ქიმქოინი.");
        }
        private static void Click(float pitch) { if (!Data.effectsOff) AmbientAudio.Instance?.SetDown(pitch); }

        // ------------------------------------------------------------ touching the room itself

        public void OnPointerDown(PointerEventData e) => Touch((Vector2)Camera.main.ScreenToWorldPoint(e.position) - (Vector2)Bedroom.Root.position);
        /// <summary>The nearest thing there, or else the wall or the floor.</summary>
        public void Touch(Vector2 at)
        {
            string found = null; float least = 1.1f; foreach (var p in Data.labPlacements) { if (!Thing(p.itemID).Decor) continue; float far = (Personal.Spot(p.column, p.row) + new Vector2(0, p.row == (int)PersonalLab.Zone.Wall ? 0.5f : 0.6f) - at).magnitude; if (far < least) { least = far; found = p.itemID; } }
            if (found != null) { if (At != Page.Things) Turn(Page.Things); Choose(found); } else Turn(at.y > SchoolAreas.BackWall ? Page.Wall : Page.Floor);
        }
    }
}
