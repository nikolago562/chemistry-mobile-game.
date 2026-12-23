using System.Collections.Generic;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>The first six are the player's choices in saved order; the rest belong to the cast.</summary>
    public enum HairShape { Short, Tail, Buns, Curly, Long, Spiky, SidePart, Bob, Bun, Bald }
    public enum Outfit { Jacket, Overalls, Skirt, Vest, Smock, Track, Coat, Tweed }
    public enum Wear { None, Cap, Bow, Glasses, Beret, Headband, GogglesUp, Spectacles, HalfMoon, Goggles, Hat, Crown }

    /// <summary>What someone looks like. Dialogue portraits are drawn from it; the walking sprites are the student sheet, recoloured.</summary>
    public sealed class CharacterLook
    {
        public Color32 Skin, Hair, Top, Under = new Color32(247, 232, 200, 255), Legs = new Color32(62, 78, 128, 255), Shoes = new Color32(132, 76, 48, 255), Eyes = new Color32(70, 120, 90, 255), WearColor = Color.white;
        public HairShape Shape;
        public Outfit Outfit;
        public Wear Wear;
        public bool Beard;
        public bool OnEyes => Wear is Wear.Glasses or Wear.Spectacles or Wear.HalfMoon or Wear.Goggles;

        private static readonly Dictionary<string, CharacterLook> cast = new Dictionary<string, CharacterLook>();
        /// <summary>The teacher, or a classmate by id.</summary>
        public static CharacterLook For(string id)
        {
            if (cast.TryGetValue(id, out var look)) return look;
            Color32 C(byte r, byte g, byte b) => new Color32(r, g, b, 255);
            look = id switch
            {
                "nika" => new CharacterLook { Shape = HairShape.Short, Outfit = Outfit.Overalls, Under = C(236, 150, 50), Legs = C(104, 112, 78), Wear = Wear.Cap, WearColor = C(214, 66, 58), Eyes = C(120, 78, 40) },
                "mariam" => new CharacterLook { Shape = HairShape.Long, Outfit = Outfit.Skirt, Legs = C(196, 78, 96), Shoes = C(110, 54, 70), Wear = Wear.Bow, WearColor = C(238, 96, 128), Eyes = C(58, 124, 190) },
                "giorgi" => new CharacterLook { Shape = HairShape.SidePart, Outfit = Outfit.Vest, Legs = C(122, 92, 66), Wear = Wear.Glasses, WearColor = C(50, 40, 56), Eyes = C(60, 120, 74) },
                "ana" => new CharacterLook { Shape = HairShape.Bob, Outfit = Outfit.Smock, Under = C(240, 214, 90), Legs = C(84, 66, 130), Shoes = C(84, 60, 100), Wear = Wear.Beret, WearColor = C(140, 92, 206), Eyes = C(130, 70, 170) },
                "luka" => new CharacterLook { Shape = HairShape.Spiky, Outfit = Outfit.Track, Legs = C(48, 60, 110), Shoes = C(226, 226, 232), Wear = Wear.Headband, WearColor = C(222, 62, 62), Eyes = C(48, 128, 196) },
                "ketevan" => new CharacterLook { Shape = HairShape.Bun, Outfit = Outfit.Coat, Under = C(150, 106, 190), Legs = C(66, 60, 92), Wear = Wear.GogglesUp, WearColor = C(110, 206, 232), Eyes = C(70, 140, 130) },
                "levani" => new CharacterLook { Shape = HairShape.Bald, Outfit = Outfit.Tweed, Legs = C(96, 72, 62), Shoes = C(84, 50, 40), Wear = Wear.Spectacles, WearColor = C(222, 172, 70), Eyes = C(80, 110, 140), Beard = true },
                "elene" => new CharacterLook { Shape = HairShape.Curly, Outfit = Outfit.Overalls, Under = C(248, 226, 190), Legs = C(196, 92, 72), Eyes = C(76, 120, 96) },
                "lasha" => new CharacterLook { Shape = HairShape.SidePart, Outfit = Outfit.Track, Legs = C(52, 84, 112), Eyes = C(110, 76, 46) },
                _ => new CharacterLook { Skin = C(242, 196, 156), Hair = C(206, 208, 222), Top = C(238, 232, 226), Shape = HairShape.Short, Outfit = Outfit.Jacket, Under = C(238, 232, 226), Legs = C(62, 72, 96), Wear = Wear.None, Eyes = C(60, 120, 150) },
            };
            var def = Classmates.Get(id);
            if (def != null)
            {
                look.Skin = def.Skin; look.Hair = def.Hair;
                look.Top = id == "ketevan" ? C(248, 244, 232) : id == "levani" ? C(170, 118, 72) : id is "nika" or "elene" ? look.Legs : (Color32)def.Shirt;
            }
            return cast[id] = look;
        }
    }

    public static class CharacterArt
    {
        /// <summary>Outline, dark, middle, light, shine: darker turns violet, lighter turns yellow.</summary>
        internal static Color32[] Ramp(Color32 middle)
        {
            Color c = middle;
            Color To(Color tint, float by, float bright) { var t = Color.Lerp(c, tint, by) * bright; t.a = 1; return t; }
            var night = new Color(0.30f, 0.10f, 0.32f); var sun = new Color(1f, 0.93f, 0.62f);
            return new Color32[] { To(night, 0.55f, 0.52f), To(night, 0.24f, 0.86f), middle, To(sun, 0.26f, 1.03f), To(sun, 0.58f, 1.06f) };
        }
    }
}
