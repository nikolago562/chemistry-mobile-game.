using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Kind = ChemistryGame.Workshop.Kind;
using Table = ChemistryGame.Workshop.Table;

namespace ChemistryGame
{
    /// <summary>One workshop table up close: what it holds now and what can be done with it by hand. It goes on running while the window is open.</summary>
    public sealed class WorkshopTable : MonoBehaviour
    {
        private Table table;
        private LabWindow window;
        private Image picture;
        private TMP_Text state;
        private Transform keys;
        private int offered = -1;
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        private static Workshop Shop => Lab.workshop;

        public static void Open(Table table)
        {
            var window = LabUI.Window(WorkshopRoom.Name(table.kind), 860, 560);
            window.Card.GetComponent<Image>().color = UiTokens.Enamel;
            var self = window.gameObject.AddComponent<WorkshopTable>();
            self.table = table; self.window = window;
            var row = LabUI.Row(window.Body, "მაგიდა", 20); row.childForceExpandHeight = true; LabUI.FlexibleHeight(row.gameObject);
            var plate = LabUI.Panel(row.transform, "სურათი", UiTokens.Slate); LabUI.Size(plate.gameObject, 0, 340, 1); LabUI.FlexibleHeight(plate.gameObject);
            self.picture = LabUI.Object(plate.transform, "ჭურჭელი", typeof(Image)).GetComponent<Image>();
            self.picture.preserveAspect = true; self.picture.raycastTarget = false; LabUI.Fill(self.picture.rectTransform, 40);
            var side = LabUI.Column(row.transform, "მოქმედებები", 10); LabUI.Size(side.gameObject, 0, 400, 1); LabUI.FlexibleHeight(side.gameObject);
            self.state = LabUI.Text(side.transform, "", UiTokens.Label, UiTokens.Ink); LabUI.Size(self.state.gameObject, 84);
            self.keys = LabUI.Column(side.transform, "ღილაკები", 8).transform;
            self.Update();
        }

        private void Update()
        {
            picture.sprite = WorkshopRoom.Picture(table);
            string text = State(); if (state.text != text) state.text = text;
            // The buttons change only with what is possible, so a finger never loses one.
            bool pour = table.kind == Kind.Source && table.Room >= SaltLab.Portion.water - 0.01f, take = table.mix.water > 0.5f && Shop.flask.water < Workshop.FlaskCapacity - 0.5f,
                give = Shop.flask.water > 0 && table.Room > 0.5f, clean = table.sand > 0.01f, collect = table.Dry && table.mix.sand < 0.01f, drain = !table.Empty;
            int now = (pour ? 1 : 0) | (take ? 2 : 0) | (give ? 4 : 0) | (clean ? 8 : 0) | (collect ? 16 : 0) | (drain ? 32 : 0);
            if (now == offered) return;
            offered = now;
            for (int i = keys.childCount - 1; i >= 0; i--) { keys.GetChild(i).gameObject.SetActive(false); Destroy(keys.GetChild(i).gameObject); }
            if (pour) Key("ნიმუშის ჩასხმა", () => Shop.Pour(table), true);
            if (collect) Key("მარილის აღება", () => { float grams = Shop.Collect(table, Lab); if (grams <= 0) return false; LabGame.Instance.HUD.Notify("+" + Mathf.RoundToInt(grams) + " გ მარილი შენს ქილაში"); return true; }, true);
            if (give) Key("კოლბიდან ჩასხმა", () => Shop.PourIn(table), true);
            if (take) Key("კოლბაში აღება", () => Shop.Fill(table), false);
            if (clean) Key("ქვიშის გადაყრა", () => Shop.Clean(table), false);
            if (drain) Key("დაცლა ნიჟარაში", () => Shop.Drain(table), false);
        }

        private void Key(string label, Func<bool> act, bool main)
        {
            var button = LabUI.Button(keys, label, () =>
            {
                if (!act()) return;
                GameSaveManager.Instance.Commit();
                if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Splash();
            }, 66);
            button.GetComponent<Image>().color = main ? UiTokens.Brass : UiTokens.Paper; BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Label);
        }

        private static string Grams(float grams) => Mathf.RoundToInt(grams) + " გ";
        private static string Liquid(SaltMix mix) => (mix.sand > 0.01f ? "მღვრიე მარილწყალი: " : "სუფთა მარილწყალი: ") + Grams(mix.Total);
        private string State()
        {
            if (table.Empty) return table.kind == Kind.Source ? "ავზი ცარიელია." : "ჯერ ცარიელია.";
            if (table.kind == Kind.Filter)
                return (table.top.water > 0 ? "ძაბრში ჯერ " + Grams(table.top.Total) + "\n" : "") + (table.mix.water > 0 ? "კოლბაში " + Grams(table.mix.Total) + " სუფთა მარილწყალი\n" : "") + (table.sand > 0.5f ? "ქაღალდზე " + Grams(table.sand) + " ქვიშა" : "");
            if (table.mix.water > 0) return Liquid(table.mix) + (table.mix.Crystals > 0.05f ? "\nკრისტალები: " + Grams(table.mix.Crystals) : "");
            return table.mix.sand > 0.01f ? "მარილი ქვიშაშია არეული. სხვა გზით სუფთა გამოვა?" : "სუფთა კრისტალები: " + Grams(table.mix.salt);
        }
    }
}
