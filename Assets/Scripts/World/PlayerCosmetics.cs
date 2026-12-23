using System.Linq;
using TMPro;
using UnityEngine;

namespace ChemistryGame
{
    public sealed class PlayerCosmetics : MonoBehaviour
    {
        private LabGame game;
        private SpriteRenderer playerSprite, accessory, desk;
        private Sprite renderedFrame;
        internal Sprite OriginalFrame { get; private set; }
        private int hairStyle;
        private TMP_Text title;
        private Material clothing;
        private CosmeticItemSO accessoryItem;

        public void Initialize(LabGame lab)
        {
            game = lab;
            playerSprite = transform.Find("Sprite").GetComponent<SpriteRenderer>();
            OriginalFrame = playerSprite.sprite;
            clothing = playerSprite.material;
            var shadow = Renderer("ფეხების ჩრდილი", transform, new Vector3(0, 0.05f), 0);
            shadow.sprite = PixelArt.Make(18, 6, (x, y) =>
                Mathf.Pow((x - 8.5f) / 8f, 2) + Mathf.Pow((y - 2.5f) / 2.5f, 2) < 1
                    ? new Color(0.12f, 0.07f, 0.06f, 0.32f) : Color.clear);
            accessory = Renderer("სათვალე ან ქუდი", transform, Vector3.zero, 7);
            desk = Renderer("პირადი მაგიდის დეკორი", game.classroom, SchoolLayout.ElementBench + new Vector2(0, 1.5f), 7);
            var label = new GameObject("მოთამაშის წოდება", typeof(RectTransform), typeof(Canvas));
            label.transform.SetParent(transform, false);
            label.transform.localPosition = new Vector3(0, 2.55f);
            label.transform.localScale = Vector3.one / 70f;
            label.GetComponent<RectTransform>().sizeDelta = new Vector2(500, 76);
            label.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            label.GetComponent<Canvas>().sortingOrder = 10;
            title = LabUI.Text(label.transform, "", 20, Color.white);
            title.alignment = TextAlignmentOptions.Center;
            LabUI.WorldLabel(title);
            LabUI.Fill(title.rectTransform);
            GameSaveManager.Instance.Changed += Refresh;
            Refresh();
        }

        private void ApplyHairFrame()
        {
            var frame = playerSprite.sprite;
            if (frame == null) return;
            // The Animator supplies the original frame. Replace it with the matching authored variant.
            if (frame != renderedFrame) OriginalFrame = frame;
            renderedFrame = PlayerAppearance.StyleFrame(OriginalFrame, hairStyle);
            if (frame != renderedFrame) playerSprite.sprite = renderedFrame;
        }

        private static SpriteRenderer Renderer(string name, Transform parent, Vector3 position, int order)
        {
            var go = new GameObject(name, typeof(SpriteRenderer));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            var renderer = go.GetComponent<SpriteRenderer>();
            renderer.sortingOrder = order;
            return renderer;
        }

        private void Refresh()
        {
            var data = GameSaveManager.Instance.Data;
            PlayerAppearance.Apply(clothing, data.skinTone, data.hairColor, data.shirtColor);
            hairStyle = data.hairStyle;
            ApplyHairFrame();
            var coat = game.cosmetics.FirstOrDefault(c => c.itemID == data.equippedLabCoatID);
            int dye = data.equippedLabCoatID == SaltMakes.Coat ? data.saltLab.makes.coat : 0;
            clothing.SetFloat("_HasCoat", coat != null || dye > 0 ? 1 : 0);
            clothing.SetColor("_CoatColor", dye > 0 ? SaltMakes.Dyes[dye - 1] : coat != null ? coat.color : Color.white);
            accessoryItem = game.cosmetics.FirstOrDefault(c => c.itemID == data.equippedHatOrGogglesID);
            var decor = game.cosmetics.FirstOrDefault(c => c.itemID == data.equippedDeskDecorID);
            accessory.enabled = accessoryItem != null;
            if (accessoryItem != null)
            {
                accessory.sprite = PixelArt.Hat(accessoryItem.itemID == "weekly_crown"); // goggles are put on frame by frame
                accessory.color = accessoryItem.color; accessory.flipX = false;
                accessory.transform.localScale = Vector3.one * 0.8f;
            }
            desk.enabled = decor != null;
            if (decor != null)
            {
                desk.sprite = decor.itemID == "decor_globe" ? PixelArt.Globe()
                    : decor.itemID == "decor_poster" ? PixelArt.Poster() : PixelArt.Flask();
                desk.color = decor.color;
                desk.transform.localPosition = SchoolLayout.ElementBench + new Vector2(0, 1.45f - desk.sprite.bounds.min.y);
            }
            title.richText = false;
            title.text = (data.profileCompleted ? data.playerName + "\n" : "") + LabProgress.ReputationTitles[LabProgress.ReputationLevel];
        }

        private void LateUpdate()
        {
            ApplyHairFrame();
            if (desk.enabled)
            {
                float glow = 0.93f + Mathf.Sin(Time.time * 2f) * 0.07f;
                desk.color = new Color(glow, glow, 1);
            }
            if (accessoryItem == null || OriginalFrame == null) return;
            if (accessoryItem.category == CosmeticCategory.SafetyGoggles) HeadAccessory.Glasses(accessory, OriginalFrame, GoggleRim, true);
            else accessory.transform.localPosition = new Vector2(0, 1.84f) + HeadAccessory.Lift(OriginalFrame);
        }
        private static readonly Color32 GoggleRim = new Color32(37, 59, 66, 255);

        private void OnDestroy()
        {
            if (GameSaveManager.Instance != null) GameSaveManager.Instance.Changed -= Refresh;
            if (clothing != null) Destroy(clothing);
        }
    }
}
