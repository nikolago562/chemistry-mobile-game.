using System;
using System.Collections.Generic;

namespace ChemistryGame
{
    /// <summary>
    /// When the player met each new thing (HANDOFF, Phase 4.7), in seconds of play. It stays in the save on the device and changes nothing
    /// in the game; a watched playtest reads it in a development build.
    /// </summary>
    [Serializable]
    public sealed class SaltPace
    {
        public List<string> things = new List<string>();
        public List<int> at = new List<int>();

        /// <summary>Notes what is new since the last look.</summary>
        public bool Look(SaltLab lab, int extraRooms, float seconds)
        {
            bool any = false;
            foreach (var (id, done) in Things(lab, extraRooms))
                if (done && !things.Contains(id)) { things.Add(id); at.Add((int)seconds); any = true; }
            return any;
        }

        private static IEnumerable<(string, bool)> Things(SaltLab lab, int rooms)
        {
            var school = lab.school; var made = lab.products;
            yield return ("bomb fizzes", made.tried > 0);
            yield return ("first sale", made.sold > 0);
            yield return ("salt crystals", lab.sawCrystals);
            yield return ("tube", lab.tubeBuilt);
            yield return ("fan", lab.fanBuilt);
            yield return ("tank", lab.tankBuilt);
            yield return ("lamp shines", lab.battery.worked);
            yield return ("lamp bench", lab.lampPinned);
            yield return ("jar sold", lab.sold > 0);
            yield return ("salted bomb", made.saltedMade > 0);
            for (int i = 1; i < SaltMakes.Kinds; i++) yield return ("made " + (SaltMakes.Kind)i, lab.makes.used[i] > 0);
            yield return ("free mixing", lab.makes.jars);
            foreach (var glass in SaltGrow.All) { yield return ("started " + glass, lab.grow.growing[(int)glass] || lab.grow.taken[(int)glass] > 0); yield return ("grown " + glass, lab.grow.taken[(int)glass] > 0); }
            yield return ("school", school.visited);
            yield return ("ice melted", school.iceGone);
            yield return ("Nika's light", school.lights > 0);
            yield return ("hall lamp", school.lampLit);
            yield return ("Ana's picture", school.pictures > 0);
            yield return ("garden blooms", Array.IndexOf(school.garden.stage, SaltGarden.Bloom) >= 0);
            yield return ("Mariam's barrel", school.valve.stage >= SaltValve.Stage.Complete);
            yield return ("ink bench", school.ink.Home);
            yield return ("ink lift", school.ink.lift);
            yield return ("exhibition", school.show.opened > 0);
            yield return ("request done", lab.asks.finished > 0);
            for (int i = 0; i < lab.rooms.used.Length; i++) yield return ("room " + (SaltRooms.Room)i, lab.rooms.used[i] > 0);
            yield return ("hall banners", lab.rooms.banners[0] > 0);
            yield return ("yard banners", lab.rooms.banners[1] > 0);
            yield return ("yard drawing", lab.rooms.chalks > 0);
            for (int i = 0; i < SaltFriends.Ids.Length; i++) for (int n = 1; n <= SaltFriends.Moments; n++) yield return (SaltFriends.Ids[i] + " " + n, lab.friends.seen[i] >= n);
            yield return ("packer", lab.wing.packer);
            for (int i = 1; i <= SaltWing.MaxRooms; i++) yield return ("extra room " + i, rooms >= i);
            yield return ("big crystal", lab.Knows(SaltLab.Lesson.Crystal));
            yield return ("lantern", lab.wing.lanterns > 0);
        }
    }
}
