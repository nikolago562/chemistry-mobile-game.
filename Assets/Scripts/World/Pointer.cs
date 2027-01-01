using UnityEngine;
using Spot = ChemistryGame.SaltLead.Spot;

namespace ChemistryGame
{
    /// <summary>
    /// Shows <see cref="SaltLead"/> in the world: the place glows at once (through <see cref="Missions.Guide"/>, or its door from another
    /// room), and after a pause an arrow stands over it and the teacher says why. She is quiet while something else leads.
    /// </summary>
    public sealed class Pointer : MonoBehaviour
    {
        private const float WordSeconds = 7;
        /// <summary>At the start nobody is kept waiting for a word.</summary>
        private static float Patience => ConnectedLab.Compact && GameSaveManager.Instance.Data.plain.Learning ? 1.2f : 8;
        /// <summary>At the start her words stay until the step is done; later they come once.</summary>
        private static bool Stays => ConnectedLab.Compact && GameSaveManager.Instance.Data.plain.Learning;
        public static Pointer Instance { get; private set; }
        public Spot At { get; private set; }
        public string Text { get; private set; } = "";
        /// <summary>What the teacher says now, for checks.</summary>
        public string Words => guide.Words;
        public bool Arrow => arrow.enabled;
        /// <summary>Where the glow is: the place itself, or the door towards it.</summary>
        public Vector2 Target { get; private set; }
        private LabGame game;
        private Guide guide;
        private SpriteRenderer arrow;
        private float quiet, next, height;
        private string said = "";
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;

        public void Initialize(LabGame lab)
        {
            game = lab; Instance = this;
            guide = Guide.On((RectTransform)LabUI.Root, new Vector2(0.5f, 1), new Vector2(0, -14)); guide.transform.SetAsFirstSibling(); // windows open over her
            arrow = LaboratoryArt.Draw(null, "საით", Vector2.zero, FirstProject.ArrowSprite, 13); arrow.enabled = false;
            Look();
            Missions.Guide = Where;
        }
        /// <summary>Nothing glows while the player is already where the work is: there the teacher and the plan note lead.</summary>
        private Vector3? Where() => At == Spot.Workshop && (WorkshopRoom.Inside || MoleculeRoom.Inside && Lab.workshop.Next == Workshop.Hint.Chamber) ? null : Target;
        private void OnDestroy() { if (Instance != this) return; Instance = null; Missions.Guide = null; }

        private void Look()
        {
            next = Time.unscaledTime + 0.25f;
            var (at, text) = SaltLead.Next(Lab, GameSaveManager.Instance.Data.chemCoins, game.Personal.Level, game.Personal.Inside || Bedroom.Inside || WorkshopRoom.Inside || MoleculeRoom.Inside || GlassRoom.Inside, game.Areas.Current);
            if (at != At || text != Text) quiet = 0;
            At = at; Text = text;
            (Target, height) = Find(at);
        }

        private void Update()
        {
            if (Time.unscaledTime >= next) Look();
            bool busy = LabUI.AnyOpen || game.Dialogue.IsOpen || ScreenFade.Busy || Lab.LineStarted && Lab.Making && game.Personal.Inside && !Lab.workshop.PlanterLeads || FirstProject.Leading || WorkshopRoom.Inside || MoleculeRoom.Inside || !GameSaveManager.Instance.Data.profileCompleted;
            quiet = busy ? 0 : quiet + Time.unscaledDeltaTime;
            bool show = quiet > Patience;
            // The words come once for each new thing; the arrow comes back whenever the player pauses.
            bool speak = show && (Stays || quiet < Patience + WordSeconds && said != Text);
            if (quiet >= Patience + WordSeconds) said = Text;
            // From elsewhere, first of all where that bench is.
            guide.Say(!speak ? null : !game.Personal.Inside && SaltLead.Area(At) == "classroom" ? "სკოლის ლაბორატორიაში: " + Text : Text);
            arrow.enabled = show;
            if (!show) return;
            var camera = Camera.main; float tall = camera.orthographicSize, wide = tall * camera.aspect;
            Vector2 centre = camera.transform.position, over = Target + new Vector2(0, height + (Juice.Calm ? 0 : 0.12f * Mathf.Sin(Time.time * 4)));
            // Off the screen, it waits at the edge on that side and leans that way.
            var seen = new Vector2(Mathf.Clamp(over.x, centre.x - wide + 0.8f, centre.x + wide - 0.8f), Mathf.Clamp(over.y, centre.y - tall + 1.4f, centre.y + tall * 0.45f));
            arrow.transform.position = seen;
            arrow.transform.rotation = Mathf.Abs(seen.x - over.x) < 0.5f ? Quaternion.identity : Quaternion.Euler(0, 0, over.x > seen.x ? 90 : -90);
        }

        // ------------------------------------------------------------ places

        private (Vector2, float) Find(Spot at)
        {
            string here = game.Areas.Current, there = SaltLead.Area(at);
            if (game.Personal.Inside) return there != "classroom" ? (game.Personal.ExitPosition, 2.6f) : ((Vector2)game.Personal.RoomOrigin + Inside(at, out float up), up);
            if (here == there) return Outside(at);
            if (here == "classroom") return (game.player.transform.position, 3); // the campaign's classroom, for a moment between two rooms
            var origin = SchoolAreas.Def(here).Origin;
            string step = SchoolLayout.Toward(here, there);
            if (here == "hallway" && step == SchoolAreas.Courtyard) return (origin + new Vector2(0, SchoolLayout.HallFront + 0.45f), 1.6f);
            return (origin + new Vector2(SchoolLayout.DoorX(here, step), SchoolAreas.BackWall - 0.6f), 2.4f);
        }

        /// <summary>The middle of the zone the place is used from, and how high the arrow stands over it.</summary>
        private Vector2 Inside(Spot at, out float up)
        {
            up = 3.6f;
            var front = new Vector2(0, -0.5f);
            switch (at)
            {
                case Spot.Filter: return SaltLabRoom.FilterBench + front;
                case Spot.Crystals: return SaltLabRoom.DishBench + front;
                case Spot.Lamp: return SaltLabRoom.LampAt + front;
                case Spot.Packer: return LabWing.PackerAt + front;
                case Spot.Room0: case Spot.Room1: return LabWing.Benches[at - Spot.Room0] + front;
                case Spot.Board: up = 2.9f; return SaltLabRoom.PlanBoard + new Vector2(0, -0.6f);
                case Spot.Ana: up = 4.5f; return (Vector2)game.Classmates.Find(n => n.Def.ID == "ana").transform.position - (Vector2)game.Personal.RoomOrigin;
                case Spot.Inks: up = 2.8f; return PersonalLab.NookAt + LabInks.TableAt + front;
                case Spot.Ink: return InkTable.At + front;
                case Spot.Grow: up = 3; return GrowShelf.At + new Vector2(0, -0.6f);
                case Spot.Shelf: up = 2.9f; return SaltLabRoom.ShelfSpots[Mathf.Max(0, Lab.shelf - 1)] + new Vector2(0, -0.6f);
                case Spot.Rooms: up = 2.6f; return (Vector2)game.Personal.PlanStand - (Vector2)game.Personal.RoomOrigin + front;
                default: up = 2.6f; return ProductTable.At + new Vector2(0, 0.5f);
            }
        }

        private (Vector2, float) Outside(Spot at)
        {
            string who = at == Spot.Nika ? "nika" : at == Spot.Giorgi ? "giorgi" : at == Spot.Mariam ? "mariam" : at == Spot.Ketevan ? "ketevan" : at == Spot.Luka ? "luka" : at == Spot.Elene ? "elene" : at == Spot.Lasha ? "lasha" : null;
            if (who != null)
            {
                var person = game.Classmates.Find(n => n.Def.ID == who);
                return person != null ? ((Vector2)person.transform.position, 4.5f) : (game.player.transform.position, 3);
            }
            var origin = SchoolAreas.Def(SaltLead.Area(at)).Origin;
            return at switch
            {
                >= Spot.Tasks => (origin + SchoolHouse.Use(at), at is Spot.Quiz or Spot.Tasks ? 3.4f : 3.8f),
                Spot.Sofa => (origin + Bedroom.BedUse, 3.6f),
                Spot.Home => (origin + Bedroom.StandUse, 2.6f),
                Spot.Workshop => ConnectedLab.Compact ? (origin + GlassRoom.TableUse, 3.2f) : (origin, 3),
                Spot.Guest => (origin + GlassLab.GuestAt, 4.2f),
                Spot.Store => (origin + GlassLab.StoreUse, 3),
                Spot.Goods => (origin + GlassLab.GoodsUse, 3),
                Spot.Notices => (origin + LabSchool.BoardAt + new Vector2(0, -0.7f), 3),
                Spot.Paint or Spot.Bubbles or Spot.Slate => (origin + LabUpstairs.UseAt(at - Spot.Paint), 3),
                Spot.Banners or Spot.Flags or Spot.Wall => (origin + LabRewards.Places[at - Spot.Banners], 3),
                Spot.Lights => (origin + LabSchool.TestAt + new Vector2(0, -0.9f), 3),
                Spot.Crates => (origin + LabSchool.CratesAt, 2.4f),
                Spot.Flowers => (origin + LabSchool.BedsAt, 2.2f),
                Spot.Corner => (origin + LabCorner.UseAt[Lab.workshop.CanMend(Workshop.Canopy) ? Workshop.Canopy : Lab.workshop.CanMend(Workshop.Cushion) ? Workshop.Cushion : Workshop.Bowl], 2),
                Spot.Stage => (origin + WorkshopFair.StageUse, 3.6f),
                Spot.Soil => (origin + GreenhouseSoil.At((Lab.workshop.dug & Workshop.Light) == 0 ? Workshop.Light : Workshop.Dark) + new Vector2(0, 0.4f), 1.8f),
                Spot.Planter => (origin + GreenhousePlanter.At + new Vector2(0, -0.6f), 3.9f),
                Spot.Barrel => (origin + LabGarden.BarrelAt + new Vector2(0, -0.4f), 2.8f),
                Spot.Gate => (origin + LabGarden.GateAt, 1.4f),
                _ => (origin + LabGarden.BedsAt[Mathf.Max(0, System.Array.IndexOf(Lab.school.garden.stage, SaltGarden.Bloom))] + new Vector2(0, 0.4f), 1.6f),
            };
        }
    }
}
