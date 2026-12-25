using System;
using UnityEngine;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>The player's own case on the workshop wall: three places for things they have made. Showing one costs and uses up nothing.</summary>
    public static class WorkshopDisplay
    {
        private static Workshop Shop => GameSaveManager.Instance.Data.saltLab.workshop;
        private static int place;

        public static void Open()
        {
            LabWindow window = LabUI.Window("ჩემი ვიტრინა", 1000, 620);
            place = Mathf.Max(0, Array.IndexOf(Shop.shownThings, 0));
            Fill(window);
        }

        private static void Fill(LabWindow window)
        {
            for (int i = window.Body.childCount - 1; i >= 0; i--) { window.Body.GetChild(i).gameObject.SetActive(false); UnityEngine.Object.Destroy(window.Body.GetChild(i).gameObject); }
            var places = LabUI.Row(window.Body, "ადგილები", 16); places.childAlignment = TextAnchor.MiddleCenter; places.childForceExpandWidth = false; LabUI.Size(places.gameObject, 130);
            for (int i = 0; i < Workshop.ShownPlaces; i++)
            {
                int at = i; var button = LabUI.Button(places.transform, "", () => { place = at; Fill(window); }, 130); button.name = "ადგილი " + (i + 1); LabUI.Size(button.gameObject, 130, 190, 0);
                button.GetComponent<Image>().color = i == place ? UiTokens.Gold : UiTokens.Paper;
                if (Shop.shownThings[i] == 0) { button.GetComponentInChildren<TMPro.TMP_Text>().text = "+"; BenchScene.Ink(button, UiTokens.Title, UiTokens.Title); continue; }
                var picture = LabUI.Object(button.transform, "ნახატი", typeof(Image)).GetComponent<Image>(); picture.sprite = Picture(Shop.shownThings[i]); picture.preserveAspect = true; picture.raycastTarget = false; LabUI.Fill(picture.rectTransform, 22);
            }
            var list = LabUI.Scroll(window.Body); HorizontalLayoutGroup row = null; int n = 0;
            void Card(int thing, string name, string note)
            {
                if (n++ % 4 == 0) { row = LabUI.Row(list, "რიგი", 12); row.childForceExpandWidth = true; LabUI.Size(row.gameObject, 210); }
                WorkshopChoice.Card(row.transform, Workshop.Kind.Source, () =>
                {
                    Shop.Exhibit(place, thing); GameSaveManager.Instance.Commit(); if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.SetDown();
                    if (thing != 0) place = (place + 1) % Workshop.ShownPlaces; Fill(window);
                }, false, note, name, thing == 0 ? Nothing : Picture(thing));
            }
            for (int thing = 1; thing <= Workshop.ShownKinds; thing++) if (Shop.CanExhibit(thing)) Card(thing, Name(thing), Array.IndexOf(Shop.shownThings, thing) >= 0 ? "ვიტრინაშია" : "გამოფინე");
            if (n == 0) { var words = LabUI.Text(list, "რასაც პირველად გამოიყვან, აქ გამოჩნდება.", UiTokens.Body, UiTokens.Ink); words.alignment = TMPro.TextAlignmentOptions.Center; LabUI.Size(words.gameObject, 120); }
            else if (Shop.shownThings[place] != 0) Card(0, "ცარიელი", "ადგილი გაათავისუფლე");
        }

        private static string Name(int thing) => thing switch { 1 => "მარილი", 2 => "სუფთა წყალი", 3 => "დიდი კრისტალი", 4 => "სადგამი", 5 => "გაზის ქილა", 6 => "ლუფა", 7 => "გასასვლელი", _ => "ცდის ფირფიტა" };
        private static Sprite Nothing => DecorArt.Paint("shop_case_nothing", 4, 4, p => { }, LabFixtures.PixelsPerUnit);
        internal static Sprite Picture(int thing) => thing switch
        {
            1 => LabSchool.JarSprite, 2 => SaltLineArt.Carried(8, false), 3 => WorkshopTable.CrystalSprite(3, false), 4 => WorkshopTable.HolderSprite,
            5 => WorkshopTable.JarSprite, 6 => WorkshopTable.CropSprite(Workshop.Loofah), 7 => WorkshopTable.OutletSprite, _ => WorkshopTable.PlaqueSprite(0),
        };
    }
}
