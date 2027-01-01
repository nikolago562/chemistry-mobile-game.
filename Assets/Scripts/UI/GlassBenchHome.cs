using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Piece = ChemistryGame.GlassTable.Piece;
using Recipe = ChemistryGame.GlassTable.Recipe;
using Stuff = ChemistryGame.GlassTable.Stuff;
using Upgrade = ChemistryGame.GlassLab.Upgrade;

namespace ChemistryGame
{
    /// <summary>Phase 9.8 at the table: how soap, bubbles, a bath bomb and chalk look and are called, and the three helpers.</summary>
    public sealed partial class GlassBench
    {
        private static readonly Color Oily = new Color32(232, 166, 30, 255), Soapy = new Color32(244, 206, 136, 255), Flaky = new Color32(150, 150, 142, 255);
        private static readonly Vector2 FanAt = new Vector2(-655, Top - 12), StirAt = new Vector2(-560, Top - 12), ScoopAt = new Vector2(-478, Top + 58);
        private Image fan, stirrer, scoop; private readonly Image[] magnets = new Image[Table.places.Length], casts = new Image[Table.places.Length]; private float nextBubble; private bool scooped;

        private void Helpers()
        {
            Image Stand(string name, Vector2 at, Sprite sprite, Upgrade what) { var image = Box(name, at, sprite.rect.size * S, Color.white, sprite); image.rectTransform.pivot = new Vector2(0.5f, 0); var pad = PadOf(name + " ხელი", sprite.rect.size * S + new Vector2(10, 16)); pad.anchoredPosition = at + new Vector2(0, sprite.rect.height * S / 2); GlassHandTap(pad, () => { Clink(1.3f); Say(GlassStore.Name(what), GlassStore.Use(what)); }); image.gameObject.SetActive(Table.Helped(what)); pad.gameObject.SetActive(Table.Helped(what)); return image; }
            scoop = Stand("საზომი", ScoopAt, GlassArt.Scoop, Upgrade.Scoop); fan = Stand("ვენტილატორი", FanAt, GlassArt.Fan(0), Upgrade.Fan); stirrer = Stand("სარეველა", StirAt, GlassArt.Stirrer(false), Upgrade.Stir);
        }
        /// <summary>The magnet in a vessel and the cast thing in a dish; drawn with the vessel they are in.</summary>
        private void Inside(int at) { magnets[at] = Box("მაგნიტი", Vector2.zero, GlassArt.Magnet.rect.size * S, Color.white, GlassArt.Magnet); casts[at] = Box("ნაკეთები", Vector2.zero, Vector2.one * 66, Color.white); magnets[at].enabled = casts[at].enabled = false; }

        private void Home(float t, float dt)
        {
            bool airs = false, stirs = false;
            for (int i = 0; i < magnets.Length; i++)
            {
                var p = Table.places[i]; bool turns = Table.Helped(Upgrade.Stir) && GlassTable.Dissolving(p); stirs |= turns; airs |= GlassTable.Airing(p); magnets[i].enabled = turns; var ready = p.vessel == Piece.Dish ? Table.Ready(i) : Recipe.None; bool cast = ready is Recipe.Soap or Recipe.Bomb or Recipe.Stick;
                if (turns) { magnets[i].rectTransform.anchoredPosition = new Vector2(X(i), Foot(i) + 16); magnets[i].rectTransform.localScale = new Vector3(Juice.Calm ? 1 : Mathf.Cos(t * 14), 1, 1); }
                casts[i].enabled = cast; if (cast) { casts[i].sprite = GlassArt.Good(ready); casts[i].rectTransform.anchoredPosition = new Vector2(X(i), Foot(i) + 42); }
            }
            if (fan.gameObject.activeSelf) fan.sprite = GlassArt.Fan(airs && !Juice.Calm ? (int)(t * 14) % 2 : 0); if (stirrer.gameObject.activeSelf) stirrer.sprite = GlassArt.Stirrer(stirs);
            // A bubble now and then from a glass that is ready.
            if ((nextBubble -= dt) > 0) return; nextBubble = 0.55f; for (int i = 0; i < Table.places.Length; i++) if (Table.places[i].vessel == Piece.Beaker && Table.Ready(i) == Recipe.Bubbles) Float(new Vector2(X(i), Foot(i) + Height(Piece.Beaker)), 1);
        }
        /// <summary>Soap bubbles drift up and away.</summary>
        private void Float(Vector2 at, int count)
        {
            foreach (var one in specks) { if (count == 0) return; if (one.Life > 0) continue; count--; one.Light = true; one.Life = Random.Range(1.6f, 2.8f); one.At = at + new Vector2(Random.Range(-24f, 24f), 0); one.Speed = new Vector2(Random.Range(-40f, 40f), Random.Range(50f, 95f)); one.Art.sprite = DreamArt.Bubble; one.Art.color = Color.white; one.Art.rectTransform.sizeDelta = Vector2.one * Random.Range(20, 46); one.Art.transform.SetAsLastSibling(); }
        }

        /// <summary>The scoop knows how much is needed: once the guide has what it asked for, the stream stops by itself.</summary>
        private bool Enough(int to)
        {
            if (!(stuff is Stuff one) || to < 0 || !Table.Helped(Upgrade.Scoop) || Table.recipe == Recipe.None) return false;
            var ask = GlassGuide.Next(Table); if (ask.Act == GlassGuide.Act.Pour && ask.Stuff == one && ask.To == to) { scooped = true; return false; } return scooped;
        }

        /// <summary>Oil, soap and grey flakes over the colour the rest has.</summary>
        private static Color Everyday(Color c, GlassMix m)
        {
            if (m.Liquid < 0.05f) return c; c = Color.Lerp(c, Oily, Mathf.Clamp01(m.oil / m.Liquid * 3)); c = Color.Lerp(c, Soapy, Mathf.Clamp01(m.soap / m.Liquid * 1.2f)); return Color.Lerp(c, Flaky, Mathf.Clamp01(m.scum / m.Liquid * 14) * 0.8f);
        }
        private static Color Lump(GlassMix m)
        {
            float cast = m.plaster + m.stone; if (m.bar > cast && m.bar > m.scum) return Soapy; if (m.scum > cast) return Flaky; return Color.Lerp(new Color32(244, 240, 230, 255), m.Sour ? Rose : m.Basic ? Azure : Violet, cast < 0.1f ? 0 : Mathf.Clamp01(m.dye / cast * 4.5f) * 0.75f);
        }

        /// <summary>Name and formula; null when nothing everyday is in it.</summary>
        private static string Called(GlassMix m)
        {
            if (m.Other < 0.3f) return null; const string water = "H<sub>2</sub>O", soap = "C<sub>17</sub>H<sub>33</sub>COONa"; string Line(string name, string formula) => "<b>" + name + "</b>\n<size=88%>" + formula + "</size>";
            if (m.scum > 1) return Line("საპნის ფიფქები", "Ca<sup>2+</sup> + საპონი"); if (m.stone > 0.5f) return Line(m.plaster > 0.1f ? "მაგრდება და თბება" : m.dye > 1 ? "ფერადი ცარცი" : "გამაგრებული თაბაშირი", "CaSO<sub>4</sub>·2" + water);
            if (m.plaster > 0.5f) return Line(m.water > GlassTable.Thin * m.plaster ? "ძალიან თხელია" : "თაბაშირი", "2CaSO<sub>4</sub>·" + water);
            if (m.citric > 0.3f) return m.soda > 0.5f ? Line("მშრალი ნარევი", "C<sub>6</sub>H<sub>8</sub>O<sub>7</sub> + NaHCO<sub>3</sub>") : Line("ლიმონმჟავა", "C<sub>6</sub>H<sub>8</sub>O<sub>7</sub>");
            float all = m.soap + m.bar; if (m.oil > 0.3f && m.lye > 0.05f) return Line("ზეთი და ტუტე", "NaOH"); if (all > 1 && m.oil < 0.3f && m.lye > 0.01f * all) return Line("მწვავე საპონი", soap + " + NaOH");
            if (all > 0.3f && all > m.oil) return m.water > 2 * all ? Line("საპნიანი წყალი", water + " + " + soap) : Line(m.bar > 1 && m.soap < 0.1f ? "საპონი" : "თხევადი საპონი", soap + " · " + Mathf.RoundToInt(all) + " გ");
            return m.oil > 0.3f ? Line("ზეითუნის ზეთი", "C<sub>57</sub>H<sub>104</sub>O<sub>6</sub> · " + Mathf.RoundToInt(m.oil) + " გ") : m.lye > 0.05f ? Line("ტუტე", "NaOH + " + water) : null;
        }

        /// <summary>The lens on everyday things.</summary>
        private static string Seen(GlassMix m, List<int> kinds, string words)
        {
            void Add(int kind, int n, string word) { for (int i = 0; i < n; i++) kinds.Add(kind); words += (words == "" ? "" : " + ") + word; } if (m.water < 0.5f && m.oil + m.soap > 0.3f) { kinds.RemoveAll(k => k == 0); words = ""; }
            if (m.oil > 0.3f) Add(18, 4, "ზეთი"); if (m.soap + m.bar > 0.3f) Add(17, 5, "საპონი"); if (m.lye > 0.05f) Add(19, 2, "OH<sup>−</sup>"); if (m.scum > 0.5f) { Add(17, 2, "ფიფქები"); kinds.Add(10); } if (m.citric > 0.3f) Add(5, 3, "ლიმონმჟავა"); if (m.plaster + m.stone > 0.3f) { Add(10, 3, "CaSO<sub>4</sub>"); if (m.stone > 0.3f) { kinds.Add(0); kinds.Add(0); } } return words;
        }
    }
}
