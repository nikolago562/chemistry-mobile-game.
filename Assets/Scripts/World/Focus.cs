using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>What an interactable is for; picks its highlight colour.</summary>
    public enum Glow { Equipment, Reward, Teacher, Urgent, Door, Done, Optional, Hidden }

    /// <summary>
    /// Shared highlight for everything the player can use: a coloured floor outline that wakes up
    /// near the player, brightens and sparkles when it is the one [E] will use, and blinks softly
    /// from afar when it is the current objective. Only one interactable is focused at a time:
    /// the objective first, then the closest object, then doors, then optional decorations.
    /// </summary>
    public sealed class Focus : MonoBehaviour
    {
        public static readonly Color[] Colors =
        {
            new Color32(92, 232, 206, 255),  // Equipment: mint
            new Color32(255, 204, 92, 255),  // Reward: gold
            new Color32(178, 140, 255, 255), // Teacher: violet
            new Color32(255, 128, 104, 255), // Urgent: coral
            new Color32(108, 170, 255, 255), // Door: blue
            new Color32(120, 220, 120, 255), // Done: green
            new Color32(230, 230, 220, 255), // Optional: soft white
            Color.clear,
        };
        private const float WakeDistance = 4.5f;
        private static readonly List<Focus> all = new List<Focus>();
        private static Sprite ringSprite, sparkSprite;

        public Func<Glow> Kind = () => Glow.Equipment;
        public Func<bool> Objective;
        /// <summary>Set by the owner every frame: the player stands in its zone and may use it.</summary>
        public bool Near;
        /// <summary>Doors light up but never take the [E] prompt.</summary>
        public bool Selectable = true;
        /// <summary>Somebody to talk to: a tap has to be on them, not only near them, so they never stand in the way of a table or a board.</summary>
        public bool Person;
        /// <summary>How far above its zone the furniture still reaches, for a tap on its upper part.</summary>
        public float Tall = 1.5f;
        private SpriteRenderer ring;
        private SpriteRenderer[] tint = new SpriteRenderer[0];
        private Color[] baseColors = new Color[0];
        private readonly SpriteRenderer[] sparks = new SpriteRenderer[3];
        private float level, nextCheck;
        private bool wasFocused, cachedObjective;
        private Glow cachedKind = Glow.Hidden;

        /// <summary>The glow kind as last read (for the action button's icon).</summary>
        public Glow ShownKind => cachedKind;
        /// <summary>Draw the outline above this order (for objects on a wall, whose art sits above the floor).</summary>
        public int RingOrder { set { if (ring != null) ring.sortingOrder = value; } }
        public bool IsObjective => Objective != null && Objective();
        public bool IsFocused => Selectable && Near && Current == this;

        // Every Focus asks for Current each frame; work it out once per frame (and again when the tap target changes).
        private static int currentFrame = -1;
        private static Focus currentCached, currentTapped;
        public static Focus Current
        {
            get
            {
                if (currentFrame == Time.frameCount && ReferenceEquals(currentTapped, Tapped)) return currentCached;
                currentFrame = Time.frameCount; currentTapped = Tapped;
                Focus current = null;
                float best = float.MaxValue;
                foreach (var f in all)
                {
                    if (!f.Selectable || !f.Near || !f.isActiveAndEnabled) continue;
                    float rank = f.Rank();
                    if (rank < best) { best = rank; current = f; }
                }
                return currentCached = current;
            }
        }

        /// <summary>What the player tapped and is walking to; it beats every other focus once in range.</summary>
        public static Focus Tapped;
        /// <summary>Where to walk to reach this object: the middle of its zone.</summary>
        public Vector2 Spot => ring.transform.position;

        /// <summary>The visible usable object whose zone (plus a thumb's margin) holds a world point, nearest first.</summary>
        public static Focus At(Vector2 point)
        {
            Focus best = null;
            float bestDistance = float.MaxValue;
            foreach (var f in all)
            {
                if (f.ring == null || !f.isActiveAndEnabled || f.cachedKind == Glow.Hidden) continue;
                var bounds = f.ring.bounds;
                bounds.Expand(new Vector3(1.2f, 1.6f, 0)); // generous: thumbs are wide and props are drawn above their zone
                if (!bounds.Contains(new Vector3(point.x, point.y, bounds.center.z))) continue;
                float d = Vector2.Distance(point, bounds.center);
                if (f.Person) { var body = (Vector2)bounds.center; if (Mathf.Abs(point.x - body.x) > 0.95f || point.y < body.y - 1.1f || point.y > body.y + 1.7f) continue; d = 0; }
                if (d < bestDistance) { bestDistance = d; best = f; }
            }
            // A tap on the far edge of the furniture, which stands above its zone, means it too.
            if (best == null) foreach (var f in all)
            {
                if (f.ring == null || !f.isActiveAndEnabled || f.cachedKind == Glow.Hidden) continue; var box = f.ring.bounds; if (point.x < box.min.x || point.x > box.max.x || point.y < box.max.y || point.y > box.max.y + f.Tall || f.Person) continue;
                float d = Vector2.Distance(point, box.center); if (d < bestDistance) { bestDistance = d; best = f; }
            }
            return best;
        }

        /// <summary>Adds a highlight around a zone (local size and offset) of the given object.</summary>
        public static Focus Attach(GameObject owner, Vector2 size, Vector2 offset, Func<Glow> kind, Func<bool> objective = null, params SpriteRenderer[] tinted)
        {
            var focus = owner.AddComponent<Focus>();
            if (kind != null) focus.Kind = kind;
            focus.Objective = objective;
            focus.tint = tinted == null ? new SpriteRenderer[0] : Array.FindAll(tinted, r => r != null);
            focus.baseColors = Array.ConvertAll(focus.tint, r => r != null ? r.color : Color.white);
            var go = new GameObject("მონიშვნა", typeof(SpriteRenderer));
            go.transform.SetParent(owner.transform, false);
            go.transform.localPosition = offset;
            focus.ring = go.GetComponent<SpriteRenderer>();
            focus.ring.sprite = Ring();
            focus.ring.drawMode = SpriteDrawMode.Sliced;
            focus.ring.size = size + Vector2.one * 0.3f;
            // shortcut: rooms past x=100 draw floors at -300 and props below 0; the classroom tilemap tops out at 3.
            focus.ring.sortingOrder = owner.transform.position.x > 100 ? -299 : 4;
            focus.ring.color = Color.clear;
            for (int i = 0; i < focus.sparks.Length; i++)
            {
                var spark = new GameObject("ნაპერწკალი", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
                spark.transform.SetParent(go.transform, false);
                spark.sprite = Spark();
                spark.sortingOrder = 14;
                spark.color = Color.clear;
                focus.sparks[i] = spark;
            }
            return focus;
        }

        private void OnEnable() => all.Add(this);
        private void OnDisable() { all.Remove(this); Near = false; }

        private float Distance()
        {
            var player = LabGame.Instance != null ? LabGame.Instance.player : null;
            return player == null || ring == null ? 999 : Vector2.Distance(player.transform.position, ring.transform.position);
        }

        /// <summary>Lower is better: objective, then nearest interactive, then doors, then optional or finished things.</summary>
        private float Rank()
        {
            if (ReferenceEquals(this, Tapped)) return -1;
            // The cached kind/objective (refreshed 5× a second in Update): calling the closures here allocated every frame.
            var kind = cachedKind;
            float tier = cachedObjective ? 0 : kind == Glow.Door ? 200 : kind == Glow.Optional || kind == Glow.Done ? 300 : 100;
            return tier + Distance();
        }

        private void Update()
        {
            if (ring == null) return;
            // Kind and objective read the lesson and mission lists (garbage on every call, × dozens of objects): under twice a
            // second is enough for a glow, and nothing glows while a window covers the world.
            if (Time.unscaledTime >= nextCheck && !LabUI.AnyOpen)
            {
                nextCheck = Time.unscaledTime + 0.6f + UnityEngine.Random.value * 0.1f;
                cachedKind = Kind();
                cachedObjective = cachedKind != Glow.Hidden && IsObjective;
            }
            var kind = cachedKind;
            bool focused = IsFocused && !LabUI.AnyOpen;
            bool objective = cachedObjective;
            if (focused && !wasFocused) AudioManager.Instance?.Hover();
            wasFocused = focused;

            float distance = Distance();
            // The objective is the strongest cue: a soft outline from afar that grows clearer on approach, with a slow
            // breath (none with reduce motion). Everything else stays quiet and fades out at once when the player leaves.
            float breath = Juice.Calm ? 1 : 0.85f + 0.15f * Mathf.Sin(Time.time * 2f);
            float target = kind == Glow.Hidden || LabUI.AnyOpen ? 0
                : focused ? 1
                : objective ? Mathf.Lerp(0.9f, 0.35f, Mathf.Clamp01(distance / 12f)) * breath
                : kind == Glow.Done || kind == Glow.Optional ? (distance < WakeDistance * 0.6f ? 0.2f : 0)
                : distance < WakeDistance ? Mathf.Lerp(0.45f, 0.12f, distance / WakeDistance) : 0;
            level = Mathf.MoveTowards(level, target, Time.deltaTime * (target < level ? 10 : 4));

            var color = Colors[(int)kind];
            float pulse = focused && !Juice.Calm ? 0.8f + 0.2f * Mathf.Sin(Time.time * 6) : 1;
            ring.color = new Color(color.r, color.g, color.b, level * pulse);
            for (int i = 0; i < tint.Length; i++)
                if (tint[i] != null) tint[i].color = Color.Lerp(baseColors[i], color, 0.3f * level * pulse);

            // A few sparks rise from the outline while the object is focused or is the objective.
            bool sparkle = level > 0.5f && (focused || objective);
            var half = ring.size / 2;
            for (int i = 0; i < sparks.Length; i++)
            {
                float t = (Time.time * 0.6f + i / 3f) % 1;
                sparks[i].transform.localPosition = new Vector3(Mathf.Sin(i * 2.3f + 1) * half.x * 0.8f, -half.y * 0.4f + t * (half.y + 1.4f));
                sparks[i].color = sparkle ? new Color(color.r, color.g, color.b, Mathf.Sin(t * Mathf.PI) * level) : Color.clear;
            }
        }

        private static Sprite Ring()
        {
            if (ringSprite != null) return ringSprite;
            const int n = 16;
            var texture = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                int edge = Mathf.Min(Mathf.Min(x, n - 1 - x), Mathf.Min(y, n - 1 - y));
                bool corner = (x < 2 || x > n - 3) && (y < 2 || y > n - 3);
                texture.SetPixel(x, y, corner ? Color.clear : edge < 2 ? Color.white : edge < 3 ? new Color(1, 1, 1, 0.45f) : new Color(1, 1, 1, 0.1f));
            }
            texture.Apply();
            return ringSprite = PixelArt.Keep(texture, new Rect(0, 0, n, n), Vector2.one * 0.5f, 16, 0, SpriteMeshType.FullRect, new Vector4(5, 5, 5, 5));
        }

        private static Sprite Spark() => sparkSprite ??= PixelArt.Make(3, 3, (x, y) => x == 1 || y == 1 ? Color.white : Color.clear);
    }
}
