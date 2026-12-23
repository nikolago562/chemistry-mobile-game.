using System;
using Stage = ChemistryGame.SaltValve.Stage;

namespace ChemistryGame
{
    /// <summary>
    /// Ana's exhibition (HANDOFF, Phase 2.5): one evening made of three things the player already knows how to make — a salt
    /// picture, an ink strip and one of Nika's lights. The parts are counted from what was made, so nothing is handed over twice.
    /// </summary>
    [Serializable]
    public sealed class SaltShow
    {
        public const int FirstPay = 60, Pay = 30;
        /// <summary>None, Offered or Accepted; opening returns it to None.</summary>
        public Stage stage;
        /// <summary>What already existed when this one was taken on.</summary>
        public int pictures, strips, lights;
        /// <summary>Exhibitions opened, and the lab day of the last one.</summary>
        public int opened, day;

        /// <summary>Follows both ink requests; the next one can start a day after the last.</summary>
        public bool Open(SaltLab lab) => lab.school.ink.help == Stage.Claimed && (opened == 0 || day < lab.day);
        /// <summary>The last exhibition hangs until the next one is taken on.</summary>
        public bool Hangs => opened > 0 && stage != Stage.Accepted;
        public int Reward => opened == 0 ? FirstPay : Pay;

        public void Offer() { if (stage == Stage.None) stage = Stage.Offered; }
        public bool Accept(SaltLab lab)
        {
            if (!Open(lab) || stage > Stage.Offered) return false;
            var school = lab.school;
            stage = Stage.Accepted;
            // Today's picture and lights count: Ana paints once a day, and waiting for tomorrow would punish doing it first.
            pictures = school.pictures - (school.pictureDay == lab.day ? 1 : 0);
            lights = school.lightsDay == lab.day ? school.lightsBefore : school.lights;
            strips = school.ink.matched;
            return true;
        }

        public bool Picture(SaltSchool school) => stage == Stage.Accepted && school.pictures > pictures;
        public bool Strip(SaltSchool school) => stage == Stage.Accepted && school.ink.matched > strips;
        public bool Light(SaltSchool school) => stage == Stage.Accepted && school.lights > lights;
        public bool Ready(SaltSchool school) => Picture(school) && Strip(school) && Light(school);

        /// <summary>Opens it and returns the coins; 0 when a part is missing.</summary>
        public int Begin(SaltLab lab)
        {
            if (!Ready(lab.school)) return 0;
            int coins = Reward;
            opened++; day = lab.day; stage = Stage.None;
            return coins;
        }
    }
}
