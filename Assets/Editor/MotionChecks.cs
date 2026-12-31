using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChemistryGame;
using UnityEditor;
using UnityEngine;
using Kind = ChemistryGame.Workshop.Kind;

/// <summary>Things that move while the player walks or watches: the kitten at the player's heels, the player's own steps, and the filter's explanation in a joined line.</summary>
public static partial class ConnectedLabChecks
{
    [MenuItem("Chemistry Lab/Check motion")]
    public static void RunMotion() => Run(folder => Record("motion", MotionRoute(folder), folder));
    private static IEnumerable<float> MotionRoute(string folder)
    {
        ConnectedLab.StartInLab = false; Start("motion"); GameSaveManager.TestDirectory = Path.Combine(folder, "motion"); SaltLabRoom.ClockShift = 0; Relaunch(); yield return 1.5f;
        foreach (var wait in Until("the character card", () => Object.FindAnyObjectByType<CharacterCreationUI>()?.IsOpen == true, 10)) yield return wait; Card().Confirm();
        foreach (var wait in Until("the first choice", () => WorkshopRoom.Inside && LabUI.AnyOpen, 8)) yield return wait; Named(WorkshopRoom.Name(Kind.Dish)).onClick.Invoke(); yield return 0.6f;

        // Tank, filter and dish joined by pipes: the explanation plays while the sample runs through.
        var shop = Lab.workshop; Workshop.Table tank = shop.tables.Find(t => t.kind == Kind.Source), filter = shop.tables.Find(t => t.kind == Kind.Filter), dish = shop.tables.Find(t => t.kind == Kind.Dish);
        Ensure(shop.Connect(tank, filter) && shop.Connect(filter, dish), "A joined line"); shop.Lay(); tank.valve = 2; tank.open = 0.5f; Ensure(shop.Pour(tank), "A sample");
        WorkshopTable.Open(filter); foreach (var wait in Until("the filter's explanation", () => ScienceClip.Current != null, 12)) yield return wait; Note("clip with " + filter.mix.water.ToString("0.0") + " g under the paper");
        yield return 2.5f; foreach (var _ in Phone("motion-clip")) yield return 0.1f; LabUI.CloseTop(); yield return 0.4f;

        // Along the hall with the kitten: how often it changes between walking and sitting, and the player's own pictures.
        shop.taken = 3; shop.found = 127; shop.been = 7; shop.planter = Workshop.Works; shop.sown = shop.harvests = 1; shop.corner = 7; shop.pet = 1; shop.petOut = true; Lab.school.visited = true;
        Game.Areas.Move("hallway"); yield return 1.2f; if (LabUI.AnyOpen) LabUI.CloseTop(); var cat = Companion.Instance.Cat; var body = Game.player.GetComponent<Rigidbody2D>();
        foreach (float side in new[] { -7f, 7f, -7f })
        {
            var looks = new HashSet<Sprite>(); int stops = 0, sits = 0, frames = 0; bool went = false, started = false; float far = 0;
            Game.player.WalkTo(Game.Areas.World("hallway", new Vector2(side, -1))); yield return 0.05f; float from = Time.time;
            while (Game.player.Walking && Time.time - from < 12)
            {
                yield return 0.01f; frames++; foreach (var part in Game.player.GetComponentsInChildren<SpriteRenderer>()) if (part.sprite != null) looks.Add(part.sprite);
                started |= cat.Moving; if (started && went && !cat.Moving) stops++; if (started && cat.Sitting) sits++; went = cat.Moving; far = Mathf.Max(far, Vector2.Distance(cat.At, body.position));
                if (frames == 60) foreach (var _ in Phone("motion-walk")) yield return 0.01f;
            }
            Note($"walk to {side}: {frames} looks at it, cat stopped {stops}, sat {sits}, at most {far:0.0} away, player pictures {looks.Count}");
            Ensure(frames > 40 && stops <= 1 && sits == 0 && far < 4, $"The kitten walks along: stopped {stops}, sat {sits}, {far:0.0} away"); Ensure(looks.Count > 3, "The player steps: " + looks.Count);
        }
        yield return 1.5f; Ensure(cat.Sitting && Vector2.Distance(cat.At, body.position) < 2.1f, $"Then it sits down beside the player: sits {cat.Sitting}, moves {cat.Moving}, asleep {cat.Asleep}, {Vector2.Distance(cat.At, body.position):0.00} away, speed {body.linearVelocity.magnitude:0.000}, area {Game.Areas.Current}, window {LabUI.AnyOpen}"); foreach (var _ in Phone("motion-sit")) yield return 0.1f; Note("done");
    }
}
