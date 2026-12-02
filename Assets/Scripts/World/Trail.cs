using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// Soft footprints from the player toward the one current target (Missions.Target). A target in another room is
    /// already a door point in this room, so the trail leads door to door. It replaces the classroom-only waypoint.
    /// shortcut: a straight line, no pathfinding around furniture; upgrade with the Phase 6 grid A*.
    /// </summary>
    public sealed class Trail : MonoBehaviour
    {
        public static Trail Instance { get; private set; }
        private const int Count = 14;
        private const float Spacing = 0.95f;
        private LabGame game;
        private readonly SpriteRenderer[] prints = new SpriteRenderer[Count];
        private float pulseUntil, alpha;
        private static Sprite foot;

        /// <summary>Footprints drawn now, for checks.</summary>
        public int Visible { get; private set; }

        public void Initialize(LabGame lab)
        {
            game = lab;
            Instance = this;
            foot ??= PixelArt.Make(5, 8, (x, y) =>
            {
                bool sole = y <= 4 && x >= 1 && x <= 3 || y == 2 && (x == 0 || x == 4);
                bool toes = y >= 6 && (x == 0 || x == 2 || x == 4);
                return sole || toes ? Color.white : Color.clear;
            });
            var root = new GameObject("კვალი").transform;
            for (int i = 0; i < Count; i++)
            {
                var go = new GameObject("ნაკვალევი", typeof(SpriteRenderer));
                go.transform.SetParent(root, false);
                prints[i] = go.GetComponent<SpriteRenderer>();
                prints[i].sprite = foot;
                prints[i].enabled = false;
            }
        }

        /// <summary>Brightens the trail for a few seconds ("show me", hesitation hints).</summary>
        public void Pulse(float seconds = 3) => pulseUntil = Time.unscaledTime + seconds;

        private void LateUpdate()
        {
            var target = Missions.Target;
            Vector2 from = game.player.transform.position;
            bool busy = LabUI.AnyOpen || game.Dialogue != null && game.Dialogue.IsOpen;
            float distance = target == null ? 0 : Vector2.Distance(from, target.Value);
            bool want = target != null && !busy && distance > 2.2f;
            alpha = Mathf.MoveTowards(alpha, want ? 1 : 0, Time.unscaledDeltaTime * 3);
            Visible = 0;
            if (alpha <= 0.001f) { foreach (var p in prints) if (p.enabled) p.enabled = false; return; }
            Vector2 to = target ?? from;
            Vector2 direction = (to - from).normalized;
            Vector2 side = new Vector2(-direction.y, direction.x);
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90;
            // Footprints lie on the floor: under furniture in the lab (floor at -300), over the classroom planks.
            int order = game.Personal != null && game.Personal.Inside ? -297 : 4;
            float bright = Time.unscaledTime < pulseUntil ? 1 : 0.55f;
            for (int i = 0; i < Count; i++)
            {
                float along = 1.2f + i * Spacing;
                var print = prints[i];
                bool on = along < distance - 0.6f;
                if (print.enabled != on) print.enabled = on;
                if (!on) continue;
                Visible++;
                var point = from + direction * along + side * (i % 2 == 0 ? 0.16f : -0.16f);
                print.transform.position = point;
                print.transform.rotation = Quaternion.Euler(0, 0, angle);
                print.sortingOrder = order;
                // A slow wave runs toward the target so the direction reads at a glance.
                float wave = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 4 - i * 0.7f);
                print.color = new Color(1f, 0.93f, 0.62f, alpha * bright * (0.35f + 0.5f * wave));
            }
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }
    }
}
