using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>The hands-on stages of the redesign's build benches (04 §4–8). Judging stays in <see cref="Kits"/> and <see cref="LabKits"/>.</summary>
    public sealed partial class KitBenchUI
    {
        /// <summary>The box a kit's stage drawing is laid out in; it is scaled to the stage's height.</summary>
        private Vector2 Box => kit == Kits.Molecules || kit == Kits.Potions ? new Vector2(700, 330)
            : kit == Kits.Solutions || kit == LabKits.Analysis || kit == LabKits.Spectro ? new Vector2(700, 400) : StageBox;

        /// <summary>The bench a folded kit belongs to, so its top bar leads back (null: the mixing bench).</summary>
        private static Kit HeroOf(Kit k) => k == LabKits.Paper ? Kits.Potions : k == LabKits.Thermo || k == LabKits.Membrane ? Kits.Solutions : k == LabKits.Spectro ? LabKits.Analysis : null;
        private static bool FromMixing(Kit k) => k == LabKits.Balance || k == LabKits.Valve || k == LabKits.Speed;

        private void HeroOpen()
        {
            atoms.Clear(); bonds.Clear(); chosen = null; dropAt = null;
            tube = 0; rainbow = false;
            tubes = Enumerable.Range(0, 6).Select(_ => new int[kit.Parts.Length]).ToArray();
            if (kit == Kits.Potions) counts = tubes[0];
            if (setups.TryGetValue(kit, out var kept)) System.Array.Copy(kept, counts, counts.Length);
            if (kit == LabKits.Analysis) counts[6] = 1; // the burner is already lit
            if (kit == LabKits.Spectro) unknown = UnityEngine.Random.Range(0, 5);
            if (kit == Kits.Atoms) ElementCard();
            if (kit == Kits.Solutions) Dial();
        }

        /// <summary>A tray tile was dropped on the stage.</summary>
        private void DropPart(int part, PointerEventData e)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(stage, e.position, e.pressEventCamera, out var at);
            if (kit == Kits.Molecules) dropAt = at;
            if (kit == Kits.Potions) PickTube(Mathf.Clamp(Mathf.RoundToInt((at.x + 255) / 102), 0, 5));
            if (kit == LabKits.Spectro && part < 5 && at.y > 60) { Match(part); return; }
            Add(part, 1);
        }

        /// <summary>The big button: the colour race asks for a guess first; everything else builds at once.</summary>
        private void Act()
        {
            if (kit == LabKits.Paper && AskWinner()) return;
            Build();
        }

        // ------------------------------------------------------------ atom forge

        private TMP_Text element;
        /// <summary>The live element card (04 §4): the name appears the moment the proton count matches.</summary>
        private void ElementCard()
        {
            recipe.gameObject.SetActive(false);
            var card = LabUI.Panel(scene.Stage, "ელემენტი", UiTokens.Paper);
            Place(card.rectTransform, new Vector2(0, 0.5f), new Vector2(150, 20), new Vector2(250, 210));
            element = LabUI.Text(card.transform, "", UiTokens.Label, UiTokens.Ink);
            element.alignment = TextAlignmentOptions.Center;
            LabUI.Fill(element.rectTransform, 12);
        }

        private void DrawForge()
        {
            int p = counts[0], n = counts[1], e = counts[2];
            Apparatus(BenchArt.Rack, new Vector2(0, -116), new Vector2(240, 18));
            if (element != null)
                element.text = p == 0 ? "ჩააგდე პროტონი\nბირთვში" : "<size=56><b>" + Kits.Symbols[p] + "</b></size>\n<b>" + Kits.Names[p] + "</b>\np " + p + "   n " + n + "   e " + e
                    + (e == p ? "" : "\n<b>იონი! " + (p > e ? "+" : "−") + Mathf.Abs(p - e) + "</b>");
            for (int shell = 0; shell < 2; shell++)
            {
                var ring = LabUI.Panel(stage, "გარსი", new Color(1, 1, 1, 0.18f)); ring.sprite = RingSprite;
                Place(ring.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.one * (shell == 0 ? 170 : 300));
            }
            var nucleus = new List<(Image ball, Vector2 home)>();
            var order = new List<int>();
            for (int i = 0; i < Mathf.Max(p, n); i++) { if (i < p) order.Add(0); if (i < n) order.Add(1); }
            for (int i = 0; i < order.Count; i++)
            {
                float angle = i * 2.4f, radius = 7 * Mathf.Sqrt(i);
                var at = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                nucleus.Add((Particle(Ball(at, 22, kit.Parts[order[i]].Color), order[i]), at));
            }
            var electrons = new List<Image>();
            for (int i = 0; i < e; i++) electrons.Add(Particle(Ball(Vector2.zero, 18, kit.Parts[2].Color), 2));
            anim = StartCoroutine(Orbit(electrons));
            // A nucleus that will not hold trembles before it is ever built.
            if (p > 0 && !Kits.Holds(p, n) && !Juice.Calm)
                Loop(t =>
                {
                    for (int i = 0; i < nucleus.Count; i++) Move(nucleus[i].ball, nucleus[i].home + new Vector2(Mathf.Sin(t * 31 + i), Mathf.Cos(t * 37 + i * 2)) * 3);
                    return true;
                });
        }

        /// <summary>A tap on a particle takes it back out.</summary>
        private Image Particle(Image ball, int part)
        {
            ball.raycastTarget = true;
            ball.raycastPadding = Vector4.one * -12;
            ball.gameObject.AddComponent<Button>().onClick.AddListener(() => Add(part, -1));
            return ball;
        }

        /// <summary>The new element's tile turns over and flies to the book.</summary>
        private IEnumerator FlipTile(KitFind find)
        {
            if (Juice.Calm) yield break;
            var tile = LabUI.Panel(scene.Window.Card, "ელემენტის ფილა", UiTokens.Ink);
            tile.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            Place(tile.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150, 170));
            var text = LabUI.Text(tile.transform, "?", 64, UiTokens.Paper);
            text.alignment = TextAlignmentOptions.Center; text.fontStyle = FontStyles.Bold;
            LabUI.Fill(text.rectTransform, 8);
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 0.6f)
            {
                if (tile == null) yield break;
                if (t > 0.5f && text.text == "?") { text.text = find.Formula; text.color = UiTokens.Ink; tile.color = Color.Lerp(find.Color, Color.white, 0.3f); AmbientAudio.Instance?.Sparkle(); }
                tile.transform.localScale = new Vector3(Mathf.Max(0.02f, Mathf.Abs(1 - 2 * t)), 1, 1);
                yield return null;
            }
            if (tile == null) yield break;
            tile.transform.localScale = Vector3.one;
            yield return new WaitForSecondsRealtime(0.5f);
            if (tile == null || book == null) yield break;
            text.gameObject.SetActive(false);
            Vector3 from = tile.transform.position, to = book.transform.position;
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 0.4f)
            {
                if (tile == null) yield break;
                tile.transform.position = Vector3.Lerp(from, to, t * t);
                tile.transform.localScale = Vector3.one * Mathf.Lerp(1, 0.2f, t);
                yield return null;
            }
            if (tile != null) Destroy(tile.gameObject);
        }

        // ------------------------------------------------------------ molecule builder

        private sealed class Atom { public int Part; public Vector2 At; }
        private sealed class Bond { public Atom A, B; public int Order; }
        private readonly List<Atom> atoms = new List<Atom>();
        private readonly List<Bond> bonds = new List<Bond>();
        private Atom chosen;
        private Vector2? dropAt;

        private int FreeHands(Atom a) => Kits.Hands[a.Part] - bonds.Where(b => b.A == a || b.B == a).Sum(b => b.Order);
        /// <summary>Atoms on the stage and bonds drawn, for checks.</summary>
        public int BondCount => bonds.Sum(b => b.Order);

        /// <summary>Keeps the atoms on the stage equal to the counts, whichever way a part came or went.</summary>
        private void SyncAtoms()
        {
            for (int i = 0; i < counts.Length; i++)
            {
                while (atoms.Count(a => a.Part == i) > counts[i]) Forget(atoms.Last(a => a.Part == i));
                while (atoms.Count(a => a.Part == i) < counts[i]) { atoms.Add(new Atom { Part = i, At = Spot(dropAt) }); dropAt = null; }
            }
            dropAt = null;
        }
        private void Forget(Atom atom)
        {
            atoms.Remove(atom);
            bonds.RemoveAll(b => b.A == atom || b.B == atom);
            if (chosen == atom) chosen = null;
        }

        /// <summary>Where a new atom lands: where it was dropped, or the nearest open place to the middle.</summary>
        private Vector2 Spot(Vector2? wanted)
        {
            bool Open(Vector2 at, float gap) => atoms.All(a => Vector2.Distance(a.At, at) >= gap);
            if (wanted is Vector2 w)
            {
                w = new Vector2(Mathf.Clamp(w.x, -300, 300), Mathf.Clamp(w.y, -120, 120));
                if (Open(w, 50)) return w;
            }
            foreach (float gap in new[] { 100f, 74f, 52f })
                for (int i = 0; i < 240; i++)
                {
                    var at = new Vector2(Mathf.Cos(i * 2.4f) * 2f, Mathf.Sin(i * 2.4f)) * (9 * Mathf.Sqrt(i));
                    if (Mathf.Abs(at.x) <= 300 && Mathf.Abs(at.y) <= 120 && Open(at, gap)) return at;
                }
            return UnityEngine.Random.insideUnitCircle * 110;
        }

        private void DrawBuilder()
        {
            SyncAtoms();
            Apparatus(BenchArt.Rack, new Vector2(0, -114), new Vector2(320, 18));
            float size = atoms.Count > 10 ? 40 : 56;
            foreach (var bond in bonds)
            {
                var along = (bond.B.At - bond.A.At).normalized;
                var side = new Vector2(-along.y, along.x) * 11;
                for (int k = 0; k < bond.Order; k++) Line(bond.A.At + side * (k - (bond.Order - 1) / 2f), bond.B.At + side * (k - (bond.Order - 1) / 2f));
            }
            var hands = new List<RectTransform>();
            foreach (var atom in atoms)
            {
                var a = atom;
                int free = FreeHands(a);
                for (int k = 0; k < free; k++)
                {
                    float angle = k * Mathf.PI * 2 / free + Mathf.PI / 2;
                    var hand = Block(a.At, new Vector2(size + 30, 8), new Color(1, 1, 1, 0.75f));
                    hand.sprite = null;
                    hand.rectTransform.pivot = new Vector2(0, 0.5f);
                    hand.rectTransform.sizeDelta = new Vector2(size / 2 + 16, 8);
                    hand.rectTransform.localRotation = Quaternion.Euler(0, 0, angle * Mathf.Rad2Deg);
                    hands.Add(hand.rectTransform);
                }
            }
            foreach (var atom in atoms)
            {
                var a = atom;
                if (a == chosen) { var halo = Ball(a.At, size + 22, UiTokens.Gold); halo.raycastTarget = false; }
                var ball = Ball(a.At, size, kit.Parts[a.Part].Color, kit.Parts[a.Part].Symbol);
                ball.raycastTarget = true;
                ball.raycastPadding = Vector4.one * -14;
                ball.gameObject.AddComponent<Button>().onClick.AddListener(() => TapAtom(a));
                var handle = ball.gameObject.AddComponent<AtomHandle>();
                handle.Owner = this; handle.Atom = a;
            }
            if (hands.Count > 0 && !Juice.Calm)
            {
                var rest = hands.Select(h => h.localEulerAngles.z).ToArray();
                Loop(t =>
                {
                    for (int i = 0; i < hands.Count; i++) if (hands[i] != null) hands[i].localRotation = Quaternion.Euler(0, 0, rest[i] + Mathf.Sin(t * 5 + i) * 7);
                    return true;
                });
            }
        }

        /// <summary>Tap-tap: first an atom, then its partner. The same atom twice takes it off the stage.</summary>
        private void TapAtom(Atom atom)
        {
            AudioManager.Instance?.Click();
            if (chosen == null) { chosen = atom; Draw(); return; }
            var first = chosen; chosen = null;
            if (first == atom) { Forget(atom); Add(atom.Part, -1); return; }
            Join(first, atom);
        }

        /// <summary>Draws one more bond between two atoms while both have a free hand.</summary>
        private void Join(Atom a, Atom b)
        {
            var bond = bonds.FirstOrDefault(x => x.A == a && x.B == b || x.A == b && x.B == a);
            if (FreeHands(a) == 0 || FreeHands(b) == 0 || bond != null && bond.Order == 3)
            {
                headline.text = "თავისუფალი ხელი აღარ არის."; detail.text = kit.Hint;
                Draw();
                return;
            }
            if (bond == null) bonds.Add(new Bond { A = a, B = b, Order = 1 }); else bond.Order++;
            AmbientAudio.Instance?.Drop(1 + 0.1f * bonds.Count);
            Draw();
            if (atoms.Any(x => FreeHands(x) > 0) || !Connected()) return;
            // Every hand is holding another: the molecule is whole and snaps into its shape.
            if (kit.Match(counts) != null) Build();
            else { headline.text = "ნამდვილი მოლეკულაა!"; detail.text = "ჩვენს წიგნში ის ჯერ არ წერია — სცადე სხვაც."; }
        }

        /// <summary>For checks: bonds the atoms at two places in the order they were added.</summary>
        public void JoinAt(int a, int b) { if (kit == Kits.Molecules && a < atoms.Count && b < atoms.Count) Join(atoms[a], atoms[b]); }

        private bool Connected()
        {
            if (atoms.Count < 2) return false;
            var seen = new HashSet<Atom> { atoms[0] };
            bool grew = true;
            while (grew)
            {
                grew = false;
                foreach (var b in bonds)
                {
                    if (seen.Contains(b.A) && seen.Add(b.B)) grew = true;
                    if (seen.Contains(b.B) && seen.Add(b.A)) grew = true;
                }
            }
            return seen.Count == atoms.Count;
        }

        /// <summary>Pulling from one atom to another draws a bond; it snaps to the nearest atom within 60.</summary>
        private sealed class AtomHandle : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
        {
            public KitBenchUI Owner;
            public Atom Atom;
            private Image band;
            private Vector2 At(PointerEventData e)
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle(Owner.stage, e.position, e.pressEventCamera, out var at);
                return at;
            }
            public void OnBeginDrag(PointerEventData e)
            {
                e.eligibleForClick = false;
                band = LabUI.Panel(Owner.stage, "ახალი ბმა", UiTokens.Gold);
                band.sprite = null;
                band.transform.SetAsFirstSibling();
                OnDrag(e);
            }
            public void OnDrag(PointerEventData e)
            {
                if (band == null) return;
                Vector2 to = At(e), gap = to - Atom.At;
                Place(band.rectTransform, new Vector2(0.5f, 0.5f), (Atom.At + to) / 2, new Vector2(gap.magnitude, 10));
                band.rectTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(gap.y, gap.x) * Mathf.Rad2Deg);
            }
            public void OnEndDrag(PointerEventData e)
            {
                if (band != null) Destroy(band.gameObject);
                var to = At(e);
                var near = Owner.atoms.Where(a => a != Atom).OrderBy(a => Vector2.Distance(a.At, to)).FirstOrDefault();
                if (near != null && Vector2.Distance(near.At, to) <= 60) Owner.Join(Atom, near);
            }
        }

        // ------------------------------------------------------------ colour lab

        private int[][] tubes;
        private int tube;
        private bool rainbow;

        public void PickTube(int i)
        {
            if (kit != Kits.Potions || tubes == null || i == tube) return;
            tube = i; counts = tubes[i]; shown = null;
            Refresh();
        }

        private static KitFind Potion(int[] v) => v[2] == 0 ? null : Kits.Potions.Judge(v).Find;

        private void DrawRack()
        {
            for (int i = 0; i < tubes.Length; i++)
            {
                int at = i, drops = tubes[i].Sum();
                float x = -255 + i * 102;
                if (i == tube)
                    Block(new Vector2(x, -62), new Vector2(76, 12), UiTokens.Sage);
                var glass = Apparatus(BenchArt.Tube, new Vector2(x, 30), new Vector2(84, 190));
                glass.raycastTarget = true;
                glass.gameObject.AddComponent<Button>().onClick.AddListener(() => PickTube(at));
                if (drops == 0) continue;
                float height = Mathf.Min(160, 24 + drops * 14);
                var find = Potion(tubes[i]);
                var liquid = Block(new Vector2(x, -51 + height / 2), new Vector2(48, height), find != null ? Color.Lerp(find.Color, Color.white, 0.15f) : new Color(0.85f, 0.92f, 0.95f, 0.8f));
                liquid.sprite = null;
                if (i == tube) potion = liquid;
            }
            Apparatus(BenchArt.Rack, new Vector2(0, -82), new Vector2(610, 30));
            Apparatus(BenchArt.Dropper, new Vector2(323, 70), new Vector2(42, 110));
            // The pH strip 1–14 with a marker at the chosen tube's value.
            for (int ph = 1; ph <= 14; ph++)
            {
                var cell = Block(new Vector2(-299 + ph * 40, -110), new Vector2(40, 34), Kits.Potions.Finds[Kits.PotionBand(ph)].Color);
                var number = LabUI.Text(cell.transform, ph.ToString(), 20, Color.white);
                number.alignment = TextAlignmentOptions.Center;
                LabUI.Fill(number.rectTransform);
            }
            if (counts[2] > 0)
            {
                float ph = Mathf.Clamp((float)Kits.PotionPH(counts), 1, 14);
                Ball(new Vector2(-299 + ph * 40, -142), 24, UiTokens.Gold);
            }
            if (rainbow || tubes.Any(t => t[2] == 0) || tubes.Select(t => Potion(t).ID).Distinct().Count() < tubes.Length) return;
            rainbow = true;
            headline.text = "ცისარტყელა! ექვსივე სინჯარა სხვადასხვა ფერისაა."; detail.text = "";
            Juice.Confetti(stage, 6, 300);
        }

        /// <summary>Emptying a tube: the liquid swirls away.</summary>
        private IEnumerator Swirl(Vector2 at, Vector2 size, Color color)
        {
            var ghost = Block(at, size, color);
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 0.5f)
            {
                if (ghost == null) yield break;
                ghost.transform.localScale = new Vector3(1 - t, 1 - t, 1);
                ghost.transform.localRotation = Quaternion.Euler(0, 0, t * 360);
                yield return null;
            }
            if (ghost != null) Destroy(ghost.gameObject);
        }

        // ------------------------------------------------------------ colour race

        private static string ColourName(Color c)
        {
            Color.RGBToHSV(c, out float h, out _, out _);
            return h < 0.04f || h > 0.94f ? "წითელი" : h < 0.11f ? "ნარინჯისფერი" : h < 0.19f ? "ყვითელი" : h < 0.45f ? "მწვანე" : h < 0.7f ? "ლურჯი" : "იისფერი";
        }

        /// <summary>"Which colour climbs highest?" before the paper runs; false when there is nothing to race.</summary>
        private bool AskWinner()
        {
            var find = kit.Judge(counts).Find;
            if (find == null || !LabKits.Bands.TryGetValue(find.ID, out var bands) || bands.Length < 2) return false;
            var winner = bands.OrderByDescending(b => b.height).First().color;
            headline.text = "რომელი ფერი ავა ყველაზე მაღლა?"; detail.text = "გამოიცანი, სანამ რბოლა დაიწყება.";
            Ui.Clear(scene.Guesses);
            foreach (var (color, _) in bands.OrderBy(b => b.color.g))
            {
                var pick = color;
                var button = LabUI.Button(scene.Guesses, ColourName(color), () =>
                {
                    scene.ShowGuesses(false);
                    Build();
                    if (pick == winner) headline.text += "  სწორად გამოიცანი!";
                }, UiTokens.Primary);
                button.GetComponent<Image>().color = Color.Lerp(color, Color.white, 0.55f);
                BenchScene.Ink(button, UiTokens.Minimum, UiTokens.Body);
            }
            scene.ShowGuesses(true);
            return true;
        }

        // ------------------------------------------------------------ solutions and crystals

        private RectTransform dialHand;
        private TMP_Text dialText;

        /// <summary>The 200 px heat dial. It lives beside the drawing, which is cleared on every change, so a turn is never cut short.</summary>
        private void Dial()
        {
            var disc = LabUI.Panel(scene.Stage, "სითბო", UiTokens.Paper);
            disc.sprite = Disc; disc.raycastTarget = true;
            Place(disc.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(270, 20), Vector2.one * 200);
            var hand = LabUI.Panel(disc.transform, "ისარი", Fire);
            hand.sprite = null;
            hand.rectTransform.pivot = new Vector2(0.5f, 0);
            Place(hand.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(14, 78));
            dialHand = hand.rectTransform;
            dialText = LabUI.Text(disc.transform, "", UiTokens.Label, UiTokens.Ink);
            dialText.alignment = TextAlignmentOptions.Center; dialText.fontStyle = FontStyles.Bold;
            Place(dialText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -44), new Vector2(150, 34));
            disc.gameObject.AddComponent<HeatDial>().Turned = turn => { if (window == null) return; int heat = turn < 0 ? (counts[4] + 1) % 3 : turn; if (heat != counts[4]) { counts[4] = heat; shown = null; AudioManager.Instance?.Click(); Refresh(); } };
        }

        /// <summary>Turn it, or tap it for the next step; Turned gets 0–2, or -1 for a tap.</summary>
        private sealed class HeatDial : MonoBehaviour, IBeginDragHandler, IDragHandler, IPointerClickHandler
        {
            public Action<int> Turned;
            public void OnBeginDrag(PointerEventData e) => e.eligibleForClick = false;
            public void OnDrag(PointerEventData e)
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, e.position, e.pressEventCamera, out var at);
                float angle = Mathf.Atan2(at.x, at.y) * Mathf.Rad2Deg; // clockwise from straight up
                Turned(angle < -35 ? 0 : angle > 35 ? 2 : 1);
            }
            public void OnPointerClick(PointerEventData e) => Turned(-1);
        }

        private int Dissolvable(int part) => Kits.Capacity(part, counts[0], counts[4]);
        private bool Undissolved => counts[0] > 0 && Enumerable.Range(1, 3).Any(i => counts[i] > Dissolvable(i));

        private void DrawPot()
        {
            DrawSolution();
            if (dialHand != null) { dialHand.localRotation = Quaternion.Euler(0, 0, 70 - counts[4] * 70); dialText.text = counts[4] == 0 ? "ცივი" : counts[4] == 1 ? "თბილი" : "დუღს"; }
            int solute = Enumerable.Range(1, 3).FirstOrDefault(i => counts[i] > 0);
            if (solute == 0 || counts[0] == 0) return;
            // The saturation ring: how much of what the water can hold is already in it.
            int room = Dissolvable(solute);
            var track = LabUI.Panel(stage, "ნაჯერობა", new Color(1, 1, 1, 0.2f)); track.sprite = Disc;
            Place(track.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-240, 20), Vector2.one * 150);
            var fill = LabUI.Panel(stage, "ნაჯერობა", counts[solute] > room ? UiTokens.Gold : UiTokens.Sage); fill.sprite = Disc;
            fill.type = Image.Type.Filled; fill.fillMethod = Image.FillMethod.Radial360; fill.fillOrigin = (int)Image.Origin360.Top;
            fill.fillAmount = Mathf.Clamp01(counts[solute] / (float)room);
            Place(fill.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-240, 20), Vector2.one * 150);
            Ball(new Vector2(-240, 20), 108, new Color32(0x2C, 0x45, 0x3B, 255));
            Words(counts[solute] + "/" + room, new Vector2(-240, 20), 30, Color.white, 110);
            if (counts[solute] >= room) Words(counts[solute] > room ? "ნაჯერია!" : "სავსეა", new Vector2(-240, -80), 26, LabUI.Gold, 200);
        }

        /// <summary>A spoonful falling in: grains that dissolve vanish on the way down.</summary>
        private IEnumerator Grains(Color color)
        {
            var grains = Enumerable.Range(0, 8).Select(i => (image: Block(new Vector2(-70 + i * 20, 150), new Vector2(12, 10), color), delay: i * 0.05f)).ToList();
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime)
            {
                foreach (var (image, delay) in grains)
                {
                    if (image == null) continue;
                    float k = Mathf.Clamp01((t - delay) / 0.5f);
                    image.rectTransform.anchoredPosition = new Vector2(image.rectTransform.anchoredPosition.x, Mathf.Lerp(150, -120, k * k));
                    image.color = new Color(color.r, color.g, color.b, 1 - k * k);
                }
                yield return null;
            }
            foreach (var (image, _) in grains) if (image != null) Destroy(image.gameObject);
        }

        /// <summary>Cooling a hot pot: what cold water cannot hold comes out as crystals, sped up and labelled so.</summary>
        public void Cool()
        {
            if (kit != Kits.Solutions || window == null) return;
            if (counts[4] == 0) { headline.text = "ხსნარი უკვე ცივია."; detail.text = "ჯერ გაათბე: ცხელ წყალში მეტი იხსნება."; return; }
            counts[4] = 0; shown = null;
            Refresh();
            if (!Undissolved) { headline.text = "გაცივდა."; detail.text = "კრისტალებისთვის ცხელ წყალში მეტი უნდა გახსნა, ვიდრე ცივში ეტევა."; return; }
            Play(Crystals());
        }

        private IEnumerator Crystals()
        {
            headline.text = "კრისტალები იზრდება…"; detail.text = "დაჩქარებული";
            int solute = Enumerable.Range(1, 3).First(i => counts[i] > Dissolvable(i));
            var tint = solute == 3 ? new Color(0.25f, 0.5f, 0.95f) : new Color(0.95f, 0.97f, 1f);
            var gems = Enumerable.Range(0, 9).Select(i =>
            {
                var gem = LabUI.Object(stage, "კრისტალი", typeof(Image)).GetComponent<Image>();
                gem.sprite = UIArt.Crystal; gem.color = tint; gem.preserveAspect = true; gem.raycastTarget = false;
                Place(gem.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-84 + i * 21, -130 + (i % 3) * 16), Vector2.one * 70);
                gem.transform.localScale = Vector3.zero;
                return gem;
            }).ToList();
            float seconds = Juice.Calm ? 1 : 8, sparkle = 1;
            for (float t = 0; t < seconds; t += Time.unscaledDeltaTime)
            {
                for (int i = 0; i < gems.Count; i++) if (gems[i] != null) gems[i].transform.localScale = Vector3.one * Mathf.Clamp01(t / seconds * 1.6f - i * 0.06f);
                if (t > sparkle) { sparkle += 1; UIFx.Burst(stage, new Vector2(UnityEngine.Random.Range(-70, 70), -100), tint, 3); }
                yield return null;
            }
            anim = null;
            Build();
        }

        /// <summary>Filtering: the solid stays on the paper, the solution runs through.</summary>
        public void Filter()
        {
            if (kit != Kits.Solutions || window == null) return;
            if (!Undissolved) { headline.text = "გასაფილტრი არაფერია."; detail.text = "ფილტრი მხოლოდ გაუხსნელ ნაწილაკებს იჭერს."; return; }
            for (int i = 1; i <= 3; i++) counts[i] = Mathf.Min(counts[i], Dissolvable(i));
            shown = null;
            Refresh();
            headline.text = "ფილტრმა მყარი ნაწილაკები დაიჭირა!"; detail.text = "გახსნილი ნივთიერება ფილტრში სითხესთან ერთად გავიდა.";
            StartCoroutine(Filtering());
        }

        private IEnumerator Filtering()
        {
            var paper = Block(new Vector2(0, 130), new Vector2(190, 26), new Color(0.98f, 0.97f, 0.92f));
            var solids = Enumerable.Range(0, 7).Select(i => Block(new Vector2(-66 + i * 22, 148), new Vector2(16, 12), Color.white)).ToList();
            var drip = Ball(new Vector2(0, 110), 16, new Color(0.6f, 0.85f, 1f));
            for (float t = 0; t < 2.4f; t += Time.unscaledDeltaTime)
            {
                if (drip == null) yield break;
                Move(drip, new Vector2(0, 110 - t * 2.5f % 1 * 180));
                yield return null;
            }
            foreach (var image in solids.Append(paper).Append(drip)) if (image != null) Destroy(image.gameObject);
        }

        // ------------------------------------------------------------ flame and light

        private bool OverFlame(PointerEventData e)
        {
            if (stage == null || e == null) return false;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(stage, e.position, e.pressEventCamera, out var at);
            return Mathf.Abs(at.x) < 80 && at.y > -110 && at.y < 110;
        }

        /// <summary>The wire loop with its salt: hold it in the flame.</summary>
        private void DrawLoop()
        {
            int salt = Array.FindIndex(counts, 0, 6, c => c > 0);
            if (salt < 0) { Words("ჩააგდე მარილი მარყუჟზე", new Vector2(210, -60), 22, Color.white, 260); return; }
            Line(new Vector2(249, -60), new Vector2(137, -60));
            var handle = Ball(new Vector2(220, -60), 76, kit.Parts[salt].Color, kit.Parts[salt].Symbol);
            handle.raycastTarget = true;
            handle.raycastPadding = Vector4.one * -14;
            BenchDrag.On(handle.gameObject, Disc, kit.Parts[salt].Color, scene.Stage, e => { if (OverFlame(e)) Build(); }).Hold(OverFlame, Build);
            if (shown == null) Words("გააჩერე ალში", new Vector2(220, -130), 22, Color.white, 220);
        }

        private int unknown;
        /// <summary>An unknown light above the screen; dropping the right tube on it solves it.</summary>
        private void DrawUnknown()
        {
            Words("უცნობი სხივი — რომელი აირია?", new Vector2(0, 182), 22, LabUI.Gold, 420);
            Apparatus(BenchArt.Display, new Vector2(0, 124), new Vector2(286, 78));
            foreach (int nm in LabKits.SpectrumLines[kit.Parts[unknown].ID]) Block(new Vector2(-120 + (nm - 400) * 0.8f, 124), new Vector2(3, 56), Wavelength(nm));
        }

        private void Match(int part)
        {
            counts = new int[kit.Parts.Length];
            counts[part] = 1; counts[5] = 1;
            bool right = part == unknown;
            if (right) unknown = (unknown + UnityEngine.Random.Range(1, 5)) % 5;
            shown = null;
            Refresh();
            if (right) { Build(); headline.text = "დაემთხვა! " + headline.text; }
            else { headline.text = "ხაზები არ ემთხვევა."; detail.text = "შეადარე ორივე ზოლი და სცადე სხვა მილი."; }
        }
    }
}
