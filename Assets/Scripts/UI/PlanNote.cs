using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Hint = ChemistryGame.Workshop.Hint;
using Aim = ChemistryGame.Workshop.Aim;

namespace ChemistryGame
{
    /// <summary>Chapter 7.3: a small note in the workshop with the project under way and one other that can be done now. A tap on the other makes it the main one; the note folds away and comes back.</summary>
    public sealed class PlanNote : MonoBehaviour
    {
        private const float Wide = 330, High = 74, Fold = 64;
        private static Workshop Shop => GameSaveManager.Instance.Data.saltLab.workshop;
        private readonly Button[] rows = new Button[2];
        private readonly Image[] pictures = new Image[2];
        private readonly Aim[] shown = new Aim[2];
        private Button fold;
        public Aim Shown(int row) => rows[row].gameObject.activeSelf ? shown[row] : Aim.None;

        public static PlanNote On(Transform parent)
        {
            var root = LabUI.Object(parent, "გეგმა"); var r = (RectTransform)root.transform; r.anchorMin = r.anchorMax = r.pivot = Vector2.one; r.anchoredPosition = new Vector2(-12, -134); r.sizeDelta = new Vector2(Wide + Fold + 6, High * 2 + 6); root.AddComponent<SafeInset>();
            var note = root.AddComponent<PlanNote>();
            for (int i = 0; i < 2; i++)
            {
                int row = i; var button = note.rows[i] = LabUI.Button(r, "", () => note.Pick(row), High); button.name = i == 0 ? "მთავარი გეგმა" : "სხვა გეგმა"; Pin(button, new Vector2(Fold + 6, (1 - i) * (High + 6)), new Vector2(Wide, High)); button.GetComponent<Image>().color = i == 0 ? UiTokens.Gold : UiTokens.Paper;
                BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label); var text = button.GetComponentInChildren<TMP_Text>(); text.alignment = TextAlignmentOptions.MidlineLeft; text.rectTransform.offsetMin = new Vector2(70, 10); text.rectTransform.offsetMax = new Vector2(-8, -4);
                var picture = note.pictures[i] = LabUI.Object(button.transform, "ნახატი", typeof(Image)).GetComponent<Image>(); picture.preserveAspect = true; picture.raycastTarget = false;
                var p = picture.rectTransform; p.anchorMin = p.anchorMax = p.pivot = new Vector2(0, 0.5f); p.anchoredPosition = new Vector2(12, 3); p.sizeDelta = new Vector2(50, 46);
            }
            note.fold = LabUI.Button(r, "×", note.Turn, Fold); note.fold.name = "გეგმის დაკეცვა"; note.fold.GetComponent<Image>().color = UiTokens.Paper; BenchScene.Ink(note.fold, UiTokens.Minimum, UiTokens.Title);
            root.SetActive(false);
            return note;
        }
        private static void Pin(Button button, Vector2 at, Vector2 size) { var r = (RectTransform)button.transform; r.anchorMin = r.anchorMax = r.pivot = Vector2.zero; r.anchoredPosition = at; r.sizeDelta = size; }

        /// <summary>Folds the note away, or brings it back.</summary>
        public void Turn() { Shop.planShut = !Shop.planShut; GameSaveManager.Instance.Commit(); Refresh(); }
        /// <summary>The main project stays; the other one becomes the main.</summary>
        public void Pick(int row)
        {
            if (row == 0 || shown[1] == Aim.None) { Juice.Bounce(rows[0].transform); return; }
            Shop.plan = shown[1]; GameSaveManager.Instance.Commit(); Refresh(); Juice.Bounce(rows[0].transform);
            if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.SetDown(1.2f);
        }

        private void OnEnable() { if (fold != null) Refresh(); }
        private void Update() => Refresh();
        private void Refresh()
        {
            bool shut = Shop.planShut; shown[0] = Shop.Lead; shown[1] = Shop.Other;
            for (int i = 0; i < 2; i++)
            {
                bool on = !shut && shown[i] != Aim.None; if (rows[i].gameObject.activeSelf != on) rows[i].gameObject.SetActive(on); if (!on) continue;
                pictures[i].sprite = Picture(shown[i]); string text = (i == 0 ? "" : "ან: ") + Title(shown[i]) + "\n<size=85%>" + Short(Shop.StepOf(shown[i])) + "</size>"; var label = rows[i].GetComponentInChildren<TMP_Text>(); if (label.text != text) label.text = text;
            }
            Pin(fold, shut ? new Vector2(Wide + 6 - 40, High + 6 + High - Fold) : new Vector2(0, High + 6 + High - Fold), new Vector2(shut ? Fold + 40 : Fold, Fold));
            var word = fold.GetComponentInChildren<TMP_Text>(); string name = shut ? "გეგმა" : "×"; if (word.text != name) word.text = name;
        }

        private static string Title(Aim plan) => plan switch { Aim.Hub => "გამანაწილებელი", Aim.Planter => "ჭკვიანი ქოთანი", Aim.Stand => "საცდელი სადგამი", Aim.Switch => "გადამრთველი", Aim.Rubber => "ძლიერი ნაკადი", _ => "მიწის საიდუმლო" };
        private static Sprite Picture(Aim plan) => plan switch { Aim.Hub => WorkshopTable.OutletSprite, Aim.Planter => WorkshopTable.CropSprite(Workshop.Loofah), Aim.Stand => WorkshopTable.JarSprite, Aim.Switch => WorkshopTable.PartSmall, Aim.Rubber => RubberOven.GasketSprite(Workshop.Springy), _ => GreenhouseSoil.KitSprite(Shop.dug) };
        /// <summary>What is missing, or the one thing to do.</summary>
        private static string Short(Hint step) => step switch
        {
            Hint.Hub or Hint.Switch => "დაფიდან დადგი", Hint.Feed => "მილები შეუერთე", Hint.Outlet => "აკლია: გასასვლელი", Hint.Release => "თაბაშირი მყარდება", Hint.Collect => "გასასვლელი აიღე", Hint.Mount => "გასასვლელი დაამაგრე", Hint.Third => "აკლია: მესამე მილი",
            Hint.Greenhouse => "სათბურში ნერგები ნახე", Hint.Strips => "აკლია: მასალების მაგიდა", Hint.Wick => "აკლია: კარგი ზოლი", Hint.Cast => "აკლია: სადგამი", Hint.Install => "სათბურში დადგი", Hint.Sow => "სათბურში დათესე", Hint.Harvest => "მოსავალი აიღე",
            Hint.Through => "მილი გაიყვანე", Hint.Build => Shop.holders == 0 ? "აკლია: სადგამი" : Shop.jars == 0 ? "აკლია: გაზის ქილა" : "დაფაზე ააწყვე", Hint.Compare => "ორი სინჯარა შეადარე", Hint.Plate => Shop.plates > 0 ? "ცდა ჩაინიშნე" : "აკლია: ფირფიტა",
            Hint.Part => "აკლია: მილის ნაწილი", Hint.React => "აკლია: გაზის ქილა", Hint.Seal => "აკლია: შუასადები", Hint.Branch => "ორი მილი შეუერთე",
            Hint.Bake => Shop.bands == 0 ? "აკლია: რეზინის ორი ზოლი" : "აკლია: მეორე ზოლი", Hint.Chamber => "ზოლები გაწელე", Hint.Gasket => "აკლია: შუასადები", Hint.Refit => "შუასადები მოარგე",
            Hint.Kit => "ნაკრები აიღე", Hint.Dig => Shop.dug == 0 ? "აკლია: ორი ნიმუში" : "აკლია: მეორე ნიმუში", _ => "ნიმუშები გამოსცადე",
        };
    }
}
