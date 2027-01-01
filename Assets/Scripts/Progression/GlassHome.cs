using UnityEngine;

namespace ChemistryGame
{
    /// <summary>Phase 9.8: everyday things. Oil and lye make soap, soap makes bubbles, citric acid and soda wait for water, plaster takes water in and sets. Also what the helpers do.</summary>
    public sealed partial class GlassTable
    {
        /// <summary>Lye to one gram of oil, and how much water plaster still sets with.</summary>
        public const float LyeShare = 0.135f, Thin = 1.5f, Dense = 0.4f;
        public bool Helped(GlassLab.Upgrade what) => Grade(what) > 0;
        /// <summary>The little magnet turns in the flask: everything dissolves and mixes faster.</summary>
        public float Stirred => Helped(GlassLab.Upgrade.Stir) ? 1.8f : 1;
        /// <summary>The fan over a dish: water leaves and things set faster, as gently as before.</summary>
        public float Aired => Helped(GlassLab.Upgrade.Fan) ? 1.6f : 1;
        /// <summary>Something in this vessel is being stirred or aired right now, for the picture.</summary>
        public static bool Dissolving(Place p) => p.vessel is Piece.Flask or Piece.Beaker && p.mix.Liquid > 2 && (p.mix.ore > 0.05f || p.mix.leaf > p.mix.dye + 0.1f && p.heat > 0.3f || p.mix.bar > 0.05f || p.mix.oil > 0.1f && p.mix.lye > 0.02f);
        public static bool Airing(Place p) => p.vessel == Piece.Dish && (p.mix.water > 0.1f || Setting(p));
        /// <summary>Soap or plaster in a dish on its way to being solid.</summary>
        public static bool Setting(Place p) => p.vessel == Piece.Dish && (p.mix.soap > 0.02f || p.mix.plaster > 0.02f && (p.mix.stone > 6 || p.mix.water >= (p.mix.stone > 0 ? 0.05f : Dense) * p.mix.plaster && p.mix.water <= Thin * p.mix.plaster));

        private void Household(Place p, int at, float dt)
        {
            var m = p.mix; if (m.Other < 0.01f) return;
            if (m.lye > 0 && m.acid + m.citric > 0.01f) { float both = Mathf.Min(m.lye, m.acid + m.citric), sour = Mathf.Min(both, m.acid); m.lye -= both; m.acid -= sour; m.citric -= both - sour; m.water += both; m.left += both; }
            // Oil and lye, once warm: soap. What is too much of the one or the other stays.
            if (m.oil > 0 && m.lye > 0 && p.heat > 0.25f) { float part = Mathf.Min(m.oil, m.lye / LyeShare, (1 + 6 * p.heat) * Stirred * dt); m.oil -= part; m.lye = Mathf.Max(0, m.lye - part * LyeShare); m.soap += part * (1 + LyeShare); if (m.oil < 0.01f) m.oil = 0; if (m.lye < 0.002f) m.lye = 0; }
            if (p.vessel == Piece.Dish)
            {
                if (m.soap > 0 && p.heat < 0.3f) { float part = Mathf.Min(m.soap, 1.5f * Aired * dt); m.water *= 1 - part / m.soap; m.soap -= part; m.bar += part; }
                if (m.plaster > 0.02f && Setting(p)) { float part = Mathf.Min(m.plaster, 1.3f * Aired * dt); m.water *= 1 - part / m.plaster; m.plaster -= part; m.stone += part; if (m.plaster < 0.02f) { m.stone += m.plaster; m.plaster = 0; } p.heat = Mathf.Max(p.heat, 0.2f); } // it warms by itself
                return;
            }
            // Shavings dissolve; water with salts in it turns the soap to grey flakes.
            if (m.bar > 0 && m.water > 2) { float part = Mathf.Min(m.bar, 1.1f * Stirred * dt); m.bar -= part; m.soap += part; }
            if (m.soap > 0.3f && !m.Thick && (m.salt > 0.007f * m.water || m.lime > 0.05f)) { float part = Mathf.Min(m.soap, 2 * dt); m.soap -= part; bool clear = m.scum < 1; m.scum += part; if (clear && m.scum >= 1) Tell(Mishap.Scum, at); }
        }

        /// <summary>The four everyday things, each with a little room for a hand that is not exact.</summary>
        private Recipe Everyday(Place p)
        {
            var m = p.mix; if (p.filter || m.Other < 1 || m.acid + m.chalk + m.leaf + m.lime + m.copper + m.ore + m.white + m.perox + m.yeast + m.ice + m.sand > 0.5f) return Recipe.None;
            if (p.vessel == Piece.Dish)
            {
                if (m.bar >= 18 && m.soap < 0.05f && m.water < 1 && m.oil < 4 && m.lye <= 0.01f * m.bar && m.salt + m.soda + m.dye + m.citric + m.plaster + m.stone < 0.5f) return Recipe.Soap;
                if (m.citric >= 4.5f && m.soda >= 7 && m.oil is >= 1.2f and <= 8 && m.water < 0.1f && m.salt + m.dye + m.soap + m.bar + m.plaster + m.stone + m.lye < 0.5f) return Recipe.Bomb;
                if (m.stone >= 14 && m.plaster < 0.05f && m.water < 1 && m.dye >= 1.5f && m.soda < 3 && m.salt + m.oil + m.soap + m.bar + m.citric < 0.5f) return Recipe.Stick; return Recipe.None;
            }
            return p.vessel == Piece.Beaker && p.top.Empty && m.water >= 26 && m.soap >= 3.5f && m.bar < 0.05f && m.scum < 0.3f && m.salt < 0.007f * m.water && m.dye + m.soda + m.oil + m.lye + m.citric + m.plaster + m.stone < 0.3f ? Recipe.Bubbles : Recipe.None;
        }
    }
}
