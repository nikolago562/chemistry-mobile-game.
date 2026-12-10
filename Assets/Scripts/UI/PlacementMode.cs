using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// Furnishing the lab in the lab itself (05 §5.17): the camera frames the room and every zone slot of this stage gets a button
    /// over its spot. Tapping one lists only the items that fit it, with „ამოღება" for what stands there.
    /// </summary>
    public sealed class PlacementMode : MonoBehaviour
    {
        private static LabGame Game => LabGame.Instance;
        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private readonly List<(RectTransform rect, Vector3 world)> marks = new List<(RectTransform, Vector3)>();
        private LabWindow window;
        private RectTransform layer;
        private GameObject side;
        private Transform centre;
        private int zone = -1, slot = -1;

        public static void Open()
        {
            var lab = Game.Personal;
            if (!lab.Inside) return;
            var window = BenchScene.Screen("მოწყობა", out var bar);
            window.Card.GetComponent<Image>().color = Color.clear; // the lab itself is the page
            var mode = window.gameObject.AddComponent<PlacementMode>();
            mode.window = window;
            LabUI.Size(LabUI.Secondary(bar, "სიით", () => { window.Close(); lab.Workshop.Open(); }, UiTokens.Secondary).gameObject, UiTokens.Secondary, 140, 0);
            LabUI.Size(LabUI.Secondary(bar, "ფოტო", () => { window.Close(); lab.PhotoMode(); }, UiTokens.Secondary).gameObject, UiTokens.Secondary, 140, 0);
            // Right after the world, so the top bar stays above the slot buttons.
            mode.layer = (RectTransform)LabUI.Object(window.Card, "ადგილები", typeof(LayoutElement)).transform;
            mode.layer.GetComponent<LayoutElement>().ignoreLayout = true;
            mode.layer.SetAsFirstSibling();
            LabUI.Fill(mode.layer);
            // A solid strip under the top bar hides the HUD behind it.
            var strip = LabUI.Panel(window.Card, "ზოლი", new Color32(0xE9, 0xDF, 0xC4, 255));
            strip.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var s = strip.rectTransform; s.anchorMin = new Vector2(0, 1); s.anchorMax = s.pivot = Vector2.one; s.offsetMin = new Vector2(0, -118); s.offsetMax = Vector2.zero;
            strip.transform.SetSiblingIndex(1);
            mode.centre = new GameObject("მოწყობის ცენტრი").transform;
            mode.centre.position = (lab.RoomMinimum + lab.RoomMaximum) / 2;
            lab.Frame(mode.centre, 1.4f); // room for the top bar
            window.Closed = () =>
            {
                Destroy(mode.centre.gameObject);
                if (Camera.main != null) Camera.main.GetComponent<ClassroomCamera>().Release();
            };
            mode.Render();
        }

        private void Render()
        {
            var lab = Game.Personal;
            Ui.Clear(layer);
            marks.Clear();
            if (side != null) Destroy(side);
            for (int z = 0; z < PersonalLab.ZoneNames.Length; z++)
                for (int i = 0; i < lab.Slots((PersonalLab.Zone)z); i++)
                {
                    int atZone = z, atSlot = i;
                    var item = ItemAt(z, i);
                    var button = LabUI.Button(layer, item == null ? "+" : "", () => { zone = atZone; slot = atSlot; Render(); }, UiTokens.Secondary);
                    button.GetComponent<Image>().color = z == zone && i == slot ? UiTokens.Gold : item == null ? UiTokens.Sage : UiTokens.Paper;
                    BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Title);
                    if (item != null)
                    {
                        var art = LabUI.Object(button.transform, item.Name, typeof(Image)).GetComponent<Image>();
                        art.sprite = item.Decor ? DecorArt.Decor(item.ID) : LabIcons.Get(LabIcon.Flask);
                        art.preserveAspect = true; art.raycastTarget = false;
                        LabUI.Fill(art.rectTransform, 12);
                    }
                    var rect = (RectTransform)button.transform;
                    rect.anchorMin = rect.anchorMax = Vector2.zero;
                    rect.sizeDelta = Vector2.one * UiTokens.Secondary;
                    marks.Add((rect, (Vector3)(lab.RoomOrigin + lab.Spot(i, z)) + Vector3.up * 0.6f));
                }
            if (zone >= 0) Side();
        }

        private static LabEquipment ItemAt(int zone, int slot)
        {
            var placed = Data.labPlacements.FirstOrDefault(p => p.row == zone && p.column == slot);
            return placed == null ? null : PersonalLab.Catalog.FirstOrDefault(c => c.ID == placed.itemID);
        }

        /// <summary>The mini-catalogue of the picked slot: owned items of its zone.</summary>
        private void Side()
        {
            var lab = Game.Personal;
            var card = LabUI.Card(window.Card, "ნივთები", UiTokens.Paper, 14);
            side = card.gameObject;
            side.AddComponent<LayoutElement>().ignoreLayout = true;
            var r = card.rectTransform;
            r.anchorMin = new Vector2(1, 0); r.anchorMax = Vector2.one; r.pivot = new Vector2(1, 0.5f);
            r.offsetMin = new Vector2(-380, 14); r.offsetMax = new Vector2(-14, -116);
            card.raycastTarget = true;
            var title = LabUI.Text(side.transform, PersonalLab.ZoneNames[zone], UiTokens.Body, UiTokens.Ink); title.fontStyle = FontStyles.Bold;
            var here = ItemAt(zone, slot);
            if (here != null) Choice(side.transform, "ამოღება", UiTokens.Paper, () => { lab.Store(here.ID); Done(); });
            Choice(side.transform, "დახურვა", UiTokens.Paper, Done);
            var fits = PersonalLab.Catalog.Where(c => Data.ownedLabItems.Contains(c.ID) && (int)PersonalLab.ZoneOf(c) == zone && c != here).ToArray();
            if (fits.Length == 0) LabUI.Text(side.transform, "ამ ადგილისთვის სხვა ნივთი ჯერ არ გაქვს. ნახე შეკვეთის დაფა.", UiTokens.Label, UiTokens.Ink);
            var list = LabUI.Scroll(side.transform);
            foreach (var item in fits)
            {
                var pick = item;
                bool elsewhere = Data.labPlacements.Any(p => p.itemID == pick.ID);
                Choice(list, item.Name + (elsewhere ? " • გადატანა" : ""), UiTokens.Sage, () =>
                {
                    if (lab.Place(pick.ID, slot, zone)) Done();
                    else Game.HUD.Notify("ამ ადგილას შენ დგახარ — ჯერ გვერდზე გადადი.");
                });
            }
        }

        private void Done() { zone = slot = -1; Render(); }

        private static void Choice(Transform parent, string label, Color color, System.Action act)
        {
            var button = LabUI.Secondary(parent, label, act, UiTokens.Secondary);
            button.GetComponent<Image>().color = color;
            BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label);
        }

        private void LateUpdate()
        {
            var camera = Camera.main;
            if (camera == null || layer == null) return;
            var area = layer.rect.size;
            float size = UiTokens.Secondary, gap = size + 8, half = size / 2 + 6;
            for (int i = 0; i < marks.Count; i++)
            {
                var at = camera.WorldToViewportPoint(marks[i].world);
                spots[i] = new Vector2(at.x * area.x, at.y * area.y);
            }
            // Slots that sit close in the room (the right edge at stage 4) would overlap on screen: push them apart sideways,
            // then keep every button whole on screen and under the top bar.
            for (int pass = 0; pass < 8; pass++)
            {
                for (int i = 0; i < marks.Count; i++)
                    spots[i] = new Vector2(Mathf.Clamp(spots[i].x, half, area.x - half), Mathf.Clamp(spots[i].y, half, area.y - 118 - half));
                for (int i = 0; i < marks.Count; i++)
                    for (int j = i + 1; j < marks.Count; j++)
                    {
                        var d = spots[j] - spots[i];
                        if (Mathf.Abs(d.x) >= gap || Mathf.Abs(d.y) >= gap) continue;
                        float push = (gap - Mathf.Abs(d.x)) / 2 * (d.x >= 0 ? 1 : -1);
                        spots[i].x -= push; spots[j].x += push;
                    }
            }
            for (int i = 0; i < marks.Count; i++)
                marks[i].rect.anchoredPosition = new Vector2(Mathf.Clamp(spots[i].x, half, area.x - half), Mathf.Clamp(spots[i].y, half, area.y - 118 - half));
        }
        private readonly Vector2[] spots = new Vector2[32];
    }
}
