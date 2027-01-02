using System.Collections.Generic;
using UnityEngine;

namespace ChemistryGame
{
    public enum EmoteKind { Wow, Question, Heart, Idea, Note, Sweat }

    /// <summary>
    /// Little pixel speech bubbles over characters: a classmate's "wow" when you discover something nearby,
    /// a heart or a note when a friend greets you, a sweat drop after a wrong answer.
    /// </summary>
    public static class Emotes
    {
        public const float Height = 3.45f;
        private static float lastCrowd = -10;

        /// <summary>Shows one bubble over a character, replacing any bubble it already has.</summary>
        public static void Show(Transform who, EmoteKind kind, float delay = 0, float height = Height)
        {
            if (who == null || !who.gameObject.activeInHierarchy) return;
            var old = who.GetComponentInChildren<EmoteBubble>();
            if (old != null) Object.Destroy(old.gameObject);
            var art = LaboratoryArt.Draw(who, "ემოცია", new Vector2(0, height), Bubble(kind), 50);
            art.transform.localScale = Vector3.zero;
            art.gameObject.AddComponent<EmoteBubble>().Delay = delay;
        }

        public static void Player(EmoteKind kind)
        {
            var game = LabGame.Instance;
            if (game != null && game.player != null) Show(game.player.transform, kind);
        }

        /// <summary>A discovery: the player gets an idea bubble and classmates within a few steps react.</summary>
        public static void Discovery()
        {
            var game = LabGame.Instance;
            if (game == null || game.player == null || Time.unscaledTime - lastCrowd < 1) return;
            lastCrowd = Time.unscaledTime;
            Player(EmoteKind.Idea);
            Vector2 at = game.player.transform.position;
            foreach (var npc in game.Classmates)
                if (npc != null && npc.Present && Vector2.Distance(npc.transform.position, at) < 6)
                    Show(npc.transform, Random.value < 0.5f ? EmoteKind.Wow : EmoteKind.Heart, Random.Range(0.1f, 0.5f));
        }

        // ---------- art ----------

        private static readonly Dictionary<EmoteKind, Sprite> sprites = new Dictionary<EmoteKind, Sprite>();
        private static readonly Dictionary<EmoteKind, (Color32 colour, string[] rows)> Icons = new Dictionary<EmoteKind, (Color32, string[])>
        {
            { EmoteKind.Wow, (new Color32(222, 150, 30, 255), new[] { "...#...", "...#...", "...#...", "...#...", ".......", "...#...", "......." }) },
            { EmoteKind.Question, (new Color32(70, 125, 205, 255), new[] { "..###..", ".#...#.", ".....#.", "...##..", "...#...", ".......", "...#..." }) },
            { EmoteKind.Heart, (new Color32(222, 84, 96, 255), new[] { ".##.##.", "#######", "#######", ".#####.", "..###..", "...#...", "......." }) },
            { EmoteKind.Idea, (new Color32(236, 182, 40, 255), new[] { "...#...", "..###..", "#######", ".#####.", "..###..", ".##.##.", ".#...#." }) },
            { EmoteKind.Note, (new Color32(58, 150, 104, 255), new[] { "...####", "...#..#", "...#..#", "...#..#", ".###.##", "####.##", ".##...." }) },
            { EmoteKind.Sweat, (new Color32(96, 166, 226, 255), new[] { "...#...", "..###..", ".#####.", ".##.##.", ".#####.", "..###..", "......." }) },
        };

        /// <summary>A 13×14 bubble with a tail at the bottom and a 7×7 icon inside.</summary>
        private static Sprite Bubble(EmoteKind kind)
        {
            if (sprites.TryGetValue(kind, out var cached)) return cached;
            var (colour, rows) = Icons[kind];
            var outline = new Color32(42, 32, 48, 255);
            bool Corner(int x, int y, int x0, int x1, int y0, int y1) => (x == x0 || x == x1) && (y == y0 || y == y1);
            bool Inner(int x, int y) => (x >= 1 && x <= 11 && y >= 3 && y <= 12 && !Corner(x, y, 1, 11, 3, 12)) || (y == 2 && x >= 5 && x <= 7) || (x == 6 && y == 1);
            bool Body(int x, int y) => (x >= 0 && x <= 12 && y >= 2 && y <= 13 && !Corner(x, y, 0, 12, 2, 13)) || (y == 1 && x >= 5 && x <= 7) || (x == 6 && y == 0);
            return sprites[kind] = PixelArt.Make(13, 14, (x, y) =>
            {
                int row = 10 - y, column = x - 3;
                if (row >= 0 && row < 7 && column >= 0 && column < 7 && rows[row][column] == '#') return colour;
                return Inner(x, y) ? Color.white : Body(x, y) ? (Color)outline : Color.clear;
            }, new Vector2(0.5f, 0));
        }
    }

    /// <summary>Pops in with a little overshoot, bobs, then fades and removes itself.</summary>
    public sealed class EmoteBubble : MonoBehaviour
    {
        public float Delay;
        private const float Life = 1.8f;
        private float age;
        private SpriteRenderer art;
        private Vector3 home;
        private void Start() { art = GetComponent<SpriteRenderer>(); home = transform.localPosition; }
        private void Update()
        {
            age += Time.unscaledDeltaTime;
            float t = age - Delay;
            if (t < 0) return;
            if (t >= Life) { Destroy(gameObject); return; }
            float pop = t < 0.18f ? Mathf.Sin(t / 0.18f * Mathf.PI * 0.75f) / 0.707f : 1; // 0 → 1.4 → 1
            transform.localScale = Vector3.one * pop * 1.15f;
            transform.localPosition = home + Vector3.up * Mathf.Round(Mathf.Sin(t * 5) * 1.5f) / 16f;
            var c = art.color; c.a = Mathf.Clamp01((Life - t) / 0.35f); art.color = c;
        }
    }
}
