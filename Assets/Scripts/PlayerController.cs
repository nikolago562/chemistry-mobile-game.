using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ChemistryGame
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
    public sealed class PlayerController : MonoBehaviour
    {
        public bool canMove = true;
        [SerializeField] private float speed = 5.25f; // quicker than the first 4.25 so walks between tables stay short
        [SerializeField] private float acceleration = 28f;
        [SerializeField] private float deceleration = 40f;
        private static readonly int MoveX = Animator.StringToHash("MoveX");
        private static readonly int MoveY = Animator.StringToHash("MoveY");
        private static readonly int IsMoving = Animator.StringToHash("IsMoving");
        private Vector2 previousFeet;
        private float strideDistance, idle;
        public Vector2 Facing { get; private set; } = Vector2.down;
        public Vector2 Movement { get; private set; }
        private Rigidbody2D body;
        private Animator animator;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            previousFeet = body.position;
        }
        private void Update()
        {
            canMove = !LabUI.AnyOpen;
            SetMovement(canMove ? Steer() : Vector2.zero);
            if (!canMove) body.linearVelocity = Vector2.zero;
            // Use displacement after collision resolution: pushing against a wall is not walking.
            float distance = Vector2.Distance(body.position, previousFeet);
            previousFeet = body.position;
            if (distance < speed * 0.1f) strideDistance += distance; // Ignore room teleports.
            bool walking = canMove && body.linearVelocity.sqrMagnitude > 0.04f;
            // Left alone for a while, the player glances around now and then, then turns back.
            idle = walking || !canMove ? 0 : idle + Time.deltaTime;
            var look = Facing;
            float glance = (idle - 8) % 10;
            if (idle > 8 && glance < 2.4f)
            {
                bool sideways = Mathf.Abs(Facing.x) > 0.5f;
                look = glance < 1.2f ? (sideways ? Vector2.down : Vector2.left) : (sideways ? Facing : Vector2.right);
            }
            animator.SetFloat(MoveX, look.x);
            animator.SetFloat(MoveY, look.y);
            animator.SetBool(IsMoving, walking);
            animator.speed = walking ? Mathf.Clamp(body.linearVelocity.magnitude / speed, 0.4f, 1.25f) : 1;
            if (walking && strideDistance >= 1.05f)
            {
                strideDistance %= 1.05f;
                AudioManager.Instance?.Step();
            }
            if (!walking) strideDistance = 0;
        }
        // Tap-to-walk: a tap on the world walks there; a tap on (or near) something usable walks to it and uses it.
        private Vector2? walkTo;
        private Focus walkFocus;
        private float stuck, detourUntil;
        private int detours;
        private Vector2 detour;
        private List<Vector2> route;
        private BoxCollider2D feet;
        private readonly RaycastHit2D[] hits = new RaycastHit2D[4];
        // Interaction zones are triggers; only solid furniture and walls block a step.
        private static readonly ContactFilter2D Solid = new ContactFilter2D { useTriggers = false };
        private Vector2 Steer()
        {
            var manual = ReadMovement();
            var dialogue = LabGame.Instance != null ? LabGame.Instance.Dialogue : null;
            if (TappedWorld(out var point) && (dialogue == null || !dialogue.IsOpen))
            {
                walkFocus = Focus.At(point);
                walkTo = walkFocus != null ? walkFocus.Spot : point;
                Focus.Tapped = walkFocus;
                stuck = 0; detours = 0; detourUntil = 0;
                route = Route(walkTo.Value);
                if (walkFocus == null) Nearest(point);
            }
            if (manual != Vector2.zero || walkTo == null) { if (manual != Vector2.zero) StopWalk(); return manual; }
            if (walkFocus != null && walkFocus.IsFocused) { TouchControls.Press(); StopWalk(); return Vector2.zero; }
            // Grid A* corners first; the sidesteps below only handle what moved since (a classmate in the way).
            while (route != null && route.Count > 1 && Vector2.Distance(route[0], body.position) < 0.3f) route.RemoveAt(0);
            var next = route != null && route.Count > 1 ? route[0] : walkTo.Value;
            var offset = next - body.position;
            if ((walkTo.Value - body.position).magnitude < 0.2f) { StopWalk(); return Vector2.zero; }
            var ahead = offset.normalized;
            if (detourUntil > 0)
            {
                // Keep sidestepping for at least 0.2 s, then until nothing solid is straight ahead (1.5 s at most).
                if (Time.time < detourUntil && (Time.time < detourUntil - 1.3f || body.Cast(ahead, Solid, hits, 0.6f) > 0)) return detour;
                detourUntil = 0; stuck = 0;
                route = Route(walkTo.Value); // plan again from wherever the sidestep left us
            }
            stuck = body.linearVelocity.sqrMagnitude < 0.5f ? stuck + Time.deltaTime : 0;
            if (stuck > 0.3f)
            {
                // A tap on a wall ends at the wall: there is nowhere nearer to go.
                if (walkFocus == null && route != null && route.Count == 1 && Vector2.Distance(route[0], body.position) < 0.7f || detours >= 4) { StopWalk(); return Vector2.zero; }
                var side = new Vector2(-ahead.y, ahead.x);
                // Take the side that is open; with both open, alternate so repeated blocks try the other way.
                bool open = body.Cast(side, Solid, hits, 1.2f) == 0, otherOpen = body.Cast(-side, Solid, hits, 1.2f) == 0;
                if (!open && otherOpen || open && otherOpen && detours % 2 == 1) side = -side;
                detour = side; detourUntil = Time.time + 1.5f; detours++; stuck = 0;
                return detour;
            }
            return ahead;
        }
        public void StopWalk() { walkTo = null; walkFocus = null; Focus.Tapped = null; route = null; }
        public bool Walking => walkTo != null;
        /// <summary>A tapped walk that only crosses this door on its way elsewhere. A tap on the door's leaf, above its threshold, is a walk to it.</summary>
        public bool PassingBy(Collider2D door)
        {
            if (walkTo == null) return false;
            var near = door.bounds; near.Expand(new Vector3(1.2f, 7, 1));
            return !near.Contains(new Vector3(walkTo.Value.x, walkTo.Value.y, near.center.z));
        }
        /// <summary>Walks to a point along an A* route, like a tap on the floor (the HUD's lab key uses it).</summary>
        public void WalkTo(Vector2 point) { walkFocus = null; walkTo = point; stuck = 0; detours = 0; detourUntil = 0; route = Route(point); Nearest(point); }
        /// <summary>No way there, so it is outside the room or behind something: the last floor on the line to it is meant.</summary>
        private void Nearest(Vector2 point)
        {
            for (float back = Mathf.Min(12, Vector2.Distance(point, body.position)) - 1; back > 0.5f && route == null; back--) { walkTo = body.position + (point - body.position).normalized * back; route = Route(walkTo.Value); }
        }

        /// <summary>The A* corners (in body positions) from here to <paramref name="goal"/>, or null to walk straight.</summary>
        public List<Vector2> Route(Vector2 goal)
        {
            if (feet == null) feet = GetComponent<BoxCollider2D>();
            var offset = feet != null ? feet.offset : Vector2.zero;
            var size = feet != null ? feet.size + Vector2.one * 0.1f : new Vector2(0.9f, 0.45f);
            var path = GridPath.Find(body.position + offset, goal + offset, GridPath.Physics(size, body));
            if (path == null) return null;
            for (int i = 0; i < path.Count; i++) path[i] -= offset;
            return path;
        }

        private static float closedAt = -1;
        private static bool TappedWorld(out Vector2 point)
        {
            point = default;
            var camera = Camera.main; if (camera == null) return false; var talk = LabGame.Instance != null ? LabGame.Instance.Dialogue : null;
            // The tap that closed a talk or a window is not a walk as well.
            if (LabUI.AnyOpen || talk != null && talk.IsOpen) closedAt = Time.unscaledTime; bool early = Time.unscaledTime - closedAt < 0.4f;
            if (TouchControls.Tapped(out var short_)) { if (early) return false; point = camera.ScreenToWorldPoint(short_); return true; }
            if (!Input.GetMouseButtonDown(0) || early) return false;
            var events = EventSystem.current;
            if (events != null && (events.IsPointerOverGameObject() || Input.touchCount > 0 && events.IsPointerOverGameObject(Input.GetTouch(0).fingerId))) return false;
            point = camera.ScreenToWorldPoint(Input.mousePosition);
            return true;
        }

        public void SetMovement(Vector2 direction)
        {
            Movement = Vector2.ClampMagnitude(direction, 1);
            if (Movement != Vector2.zero) Facing = Movement.normalized;
        }
        private void FixedUpdate()
        {
            if (!canMove || LabUI.AnyOpen) { body.linearVelocity = Vector2.zero; return; }
            float rate = Movement == Vector2.zero ? deceleration : acceleration;
            body.linearVelocity = Vector2.MoveTowards(body.linearVelocity, Movement * speed, rate * Time.fixedDeltaTime);
        }
        public static Vector2 ReadMovement()
        {
            if (TouchControls.Move != Vector2.zero) return TouchControls.Move;
            float x = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0)
                - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
            float y = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1 : 0)
                - (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1 : 0);
            return new Vector2(x, y).normalized;
        }
    }
}
