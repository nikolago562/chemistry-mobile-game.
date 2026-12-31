using System.Collections.Generic;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>
    /// The player's kitten: at home it has a basket in the bedroom; taken along, it walks in the player's own steps through every room and
    /// plays with the others in the courtyard's corner.
    /// </summary>
    public sealed class Companion : MonoBehaviour
    {
        public static Companion Instance { get; private set; }
        public static readonly Vector2 BasketAt = new Vector2(3.4f, 0.5f), BasketUse = BasketAt + new Vector2(0, -0.5f);
        /// <summary>It sets off when the player is Leash away and stops at Heel. The gap between them keeps it from sitting down and getting up at every step.</summary>
        private const float Heel = 1.2f, Leash = 1.9f, FindAfter = 5;
        private readonly List<Vector2> steps = new List<Vector2>();
        private LabGame game;
        private SpriteRenderer basket;
        private string room = "";
        private float wait, played;
        private bool inside, was, following;
        public Kitten Cat { get; private set; }
        private static SaltLab Lab => GameSaveManager.Instance.Data.saltLab;
        private static Workshop Shop => Lab.workshop;
        private bool InYard => !game.Personal.Inside && game.Areas.Current == SchoolAreas.Courtyard;
        /// <summary>Playing in the corner, off the player's heels.</summary>
        public bool Playing => Shop.petOut && InYard && LabCorner.Instance != null;

        public void Initialize(LabGame lab, Transform bedroom)
        {
            game = lab; Instance = this;
            basket = LaboratoryArt.Draw(bedroom, "კნუტის კალათა", BasketAt, Kitten.BedSprite(true), -290);
            WorldInteractable.Create(bedroom, BasketUse, new Vector2(2.2f, 1.6f), 1.6f, () => Shop.petOut ? "[E] კალათაში დატოვება" : "[E] ეზოში წაყვანა", Toggle, () => Shop.pet != 0, Glow.Optional);
            Cat = Kitten.Create(null, 1, () => "[E] მოფერება", () => LabCorner.Pat(Cat), () => Playing || !Shop.petOut);
            Cat.gameObject.SetActive(false);
        }
        private void OnDestroy() { if (Instance == this) Instance = null; if (Cat != null) Destroy(Cat.gameObject); }

        private void Toggle()
        {
            Shop.petOut = !Shop.petOut; wait = 0; GameSaveManager.Instance.Commit(); LabCorner.Pat(Cat);
            if (Shop.petOut) game.HUD.Notify("კნუტი გამოგყვება. ეზოში მეგობრები ელოდებიან!");
        }

        private void Update()
        {
            basket.enabled = Shop.pet != 0;
            bool here = Shop.pet != 0 && (Shop.petOut || Bedroom.Inside);
            if (Cat.gameObject.activeSelf != here) Cat.gameObject.SetActive(here);
            if (!here) { was = false; return; }
            Cat.Wear(Shop.pet);
            Vector2 player = game.player.transform.position;
            bool moved = !was || room != game.Areas.Current || inside != game.Personal.Inside || Shop.petOut && Vector2.Distance(Cat.At, player) > 14;
            if (moved)
            {
                was = true; room = game.Areas.Current; inside = game.Personal.Inside; steps.Clear(); following = false; wait = played = 0;
                Cat.Place(Shop.petOut ? player + new Vector2(-0.7f, -0.1f) : game.Areas.World(Bedroom.Area, BasketAt + new Vector2(0, 0.15f)));
            }
            if (Playing) { steps.Clear(); Play(); } else if (Shop.petOut) Follow(player); else Home();
        }

        private void Follow(Vector2 player)
        {
            if (steps.Count == 0 || Vector2.Distance(steps[^1], player) > 0.3f) steps.Add(player);
            float far = Vector2.Distance(Cat.At, player); following = far > (following ? Heel : Leash);
            if (game.player.GetComponent<Rigidbody2D>().linearVelocity.sqrMagnitude > 0.04f) Cat.Stand(); // it does not sit down while the player walks past it
            if (!following) { if (Cat.Moving) Cat.Go(Cat.At); while (steps.Count > 1) steps.RemoveAt(0); return; }
            while (steps.Count > 1 && Vector2.Distance(Cat.At, steps[0]) < 0.15f) steps.RemoveAt(0);
            Cat.Go(steps[0], Mathf.Lerp(3.5f, 6.5f, Mathf.InverseLerp(Heel, Leash + 0.6f, far))); // beside a walking player it keeps the player's own pace
        }

        private void Home()
        {
            if (Cat.Moving || (wait -= Time.deltaTime) > 0) return;
            var bed = game.Areas.World(Bedroom.Area, BasketAt + new Vector2(0, 0.15f));
            if (!Cat.Asleep && Vector2.Distance(Cat.At, bed) < 0.1f) { Cat.Sleep(); wait = 12; return; }
            wait = 4; if (Cat.Asleep && LabAtmosphere.Night) return;
            Cat.Go(!Cat.Asleep && Random.value < 0.5f ? bed : game.Areas.World(Bedroom.Area, new Vector2(Random.Range(0.2f, 4.5f), Random.Range(-1, 1.6f)))); // the middle of the floor has no furniture
        }

        private void Play()
        {
            if (LabCorner.Instance == null) return; // a new game has no pets' corner
            LabCorner.Instance.Amuse(Cat, ref wait, 3);
            if (Lab.workshop.petDay == Lab.day || (played += Time.deltaTime) < FindAfter || LabUI.AnyOpen || game.Dialogue.IsOpen) return;
            int what = Shop.PetFind(Lab.day); if (what == 0) return;
            GameSaveManager.Instance.Commit(); Cat.Feel(EmoteKind.Wow);
            if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Sparkle();
            game.HUD.Notify("კნუტმა რაღაც იპოვა! +1 " + (what == Workshop.Loofah ? "ლუფა" : "რეზინი"));
        }
    }
}
