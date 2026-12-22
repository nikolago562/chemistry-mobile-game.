using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChemistryGame
{
    /// <summary>
    /// The reaction workbench prototype (workbench plan, Phases 1–2): a cup rides toward a fork.
    /// Aim the dropper and release: a drop that makes gas with what is in the cup (from Mixing's curated results) fizzes,
    /// the gas lifts the piston, the piston flips the gate and the cup reaches the bell. A miss, a drop that only wets
    /// the cup, or gas that comes too late sends the cup to the tray, and it loops back free. Three boards, one gesture.
    /// Separate from the opening, so the two can be compared (opened from Settings or the Editor menu).
    /// </summary>
    public sealed class ReactionWorkbench : MonoBehaviour
    {
        public static ReactionWorkbench Current { get; private set; }

        // Board space: 1000 × 460, origin in the middle; the board scales to fit the stage.
        private static readonly Vector2 Board = new Vector2(1000, 460);
        private const float StartX = -440, RailY = -40, ForkX = 160, HoodX = 110, DropperY = 175, ReturnY = -205;
        private static readonly Vector2 BellAt = new Vector2(420, 120), TrayAt = new Vector2(400, -165);
        private const float CupW = 96, CupH = 78, Speed = 90, RelaxedSpeed = 50, FizzSeconds = 6, Gravity = 1400;
        private const float DownAngle = -32, UpAngle = 24;

        private enum Leg { Run, Moving, Rang }

        /// <summary>One board: what rides in the cup, which jars the tray offers (in this order), and how long its gas takes to start.</summary>
        private sealed class Setup
        {
            public string Name, Cup, Done; public string[] Jars; public float Onset;
            /// <summary>Electric boards: the metal already standing in the cup. A different metal makes current (two metals in a fruit acid).</summary>
            public string Strip;
            public bool Electric => Strip != null;
        }
        /// <summary>Workbench plan Phase 5, the first school problem: Nika's lamp. Copper is first in the tray, as Nika had it.</summary>
        private static readonly Setup NikaLamp = new Setup { Name = "ნიკას ნათურა", Cup = "lemon", Strip = "copper", Jars = new[] { "copper", "zinc", "nail" } };
        /// <summary>A second lamp with zinc already in the cup: does the player carry over "a different metal"? Optional, unpaid.</summary>
        private static readonly Setup SecondLamp = new Setup { Name = "მეორე ნათურა", Cup = "lemon", Strip = "zinc", Jars = new[] { "zinc", "copper", "nail" } };
        private string litWith;
        private Setup problem;
        private Action solvedAction;
        private Image bulb, strip, glow;
        private TMP_Text pistonLabel;
        private bool current;
        private static readonly Setup[] Setups =
        {
            new Setup { Name = "აამოძრავე", Cup = "soda", Jars = new[] { "vinegar" },
                Done = "ძმარმა სოდაში ბუშტუკები გააჩინა. აირმა დგუში ასწია და ჩამკეტი გადართო." },
            new Setup { Name = "სხვა სითხე", Cup = "soda", Jars = new[] { "water", "lemon" },
                Done = "ლიმონის წვენმაც გააშიშინა სოდა. წყალი სოდას მხოლოდ ხსნის, ბუშტუკების გარეშე." },
            // Chalk starts slowly: the right drop still has to come early enough for this gate.
            new Setup { Name = "დროზე", Cup = "chalk", Jars = new[] { "vinegar", "water" }, Onset = 3,
                Done = "ცარცი ნელა იწყებს შიშინს. ადრე დაწვეთებულმა ძმარმა დგუში დროზე ასწია." },
        };
        private int index;
        private string jar;
        private Image cupLayer, dropperLiquid;
        private TMP_Text cupLabel, dropperLabel, boardLabel;
        private Button next;
        private float onsetLeft;

        private BenchScene scene;
        private RectTransform board, cup, dropper, rod, gate, bell, guide;
        private Image foam, puddle;
        private Button relaxedButton, again;
        private readonly List<(Image image, float age, float x)> bubbles = new List<(Image, float, float)>();
        private readonly List<(TMP_Text text, Image icon, float age)> pops = new List<(TMP_Text, Image, float)>();

        private Leg leg;
        private Vector2 cupPos, legFrom, legTo;
        private float legT, legSeconds;
        private Action legDone;
        private float aimX = -250, dropperX = -250;
        private bool releasing;
        private Vector2? dropPos;
        private Image dropImage;
        private float dropV, fizz, lift, gateK, bubbleClock, popClock, messageAt = -1, swing = -1, openedAt;
        private bool gateUp;

        /// <summary>Half speed for the cup: same choices, more time (accessibility).</summary>
        public bool Relaxed { get; private set; }
        // For checks and pacing notes.
        public int Rings { get; private set; }
        public int Misses { get; private set; }
        public int Hits { get; private set; }
        public float FirstInputSeconds { get; private set; } = -1;
        public float PayoffSeconds { get; private set; } = -1;
        public bool GateUp => gateK > 0.5f;
        public bool Fizzing => fizz > 0;
        public float CupX => cupPos.x;
        public bool WaitingForRetry => leg == Leg.Rang;
        public bool Hinted => hinted;
        public bool Running => leg == Leg.Run;
        public float OpenSeconds => Time.unscaledTime - openedAt;
        /// <summary>Drops that landed in the cup but made no gas, and cups whose gas started after the fork.</summary>
        public int Wets { get; private set; }
        public int Late { get; private set; }
        public int BoardIndex => index;
        public string Jar => jar;
        private Setup Here => problem ?? Setups[index]; // the current board's setup
        public bool Problem => problem != null;
        public bool LampLit => current && GateUp;
        public RectTransform BoardRect => board;
        public void ToggleRelaxed() { Relaxed = !Relaxed; AudioManager.Instance?.Click(); Paint(); }

        public static ReactionWorkbench Open()
        {
            if (Current != null) return Current;
            var scene = BenchScene.Open("რეაქციის მანქანა", null);
            var bench = scene.Window.gameObject.AddComponent<ReactionWorkbench>();
            bench.scene = scene;
            Current = bench;
            var closed = scene.Window.Closed;
            scene.Window.Closed = () => { closed?.Invoke(); if (Current == bench) Current = null; };
            bench.Build();
            bench.Restart();
            bench.board.localScale = Vector3.zero; // laid out on its first Update, so no frame shows the board at the wrong size
            bench.openedAt = Time.unscaledTime;
            return bench;
        }

        /// <summary>Move-in day (workbench plan Phase 4): board 1 only; after the bell the player keeps the machine in their lab.</summary>
        public static ReactionWorkbench OpenFirst()
        {
            var bench = Open();
            if (!bench.moveIn) { bench.moveIn = true; bench.ShowBoard(0); }
            return bench;
        }
        private bool moveIn;
        public bool MoveIn => moveIn;

        /// <summary>A classmate's problem on the board (Phase 5): <paramref name="solved"/> runs once, at the first bell.</summary>
        public static ReactionWorkbench OpenProblem(Action solved)
        {
            var bench = Open();
            bench.problem = NikaLamp; bench.solvedAction = solved;
            bench.ShowBoard(0);
            return bench;
        }

        // ------------------------------------------------------------ input

        /// <summary>Press or drag: the dropper follows the finger along its rail. Release: one drop falls.</summary>
        public void Aim(float x) { aimX = Mathf.Clamp(x, StartX - 30, ForkX - 40); if (FirstInputSeconds < 0) { FirstInputSeconds = Time.unscaledTime - openedAt; if (hinted) Say("", ""); } }
        public void Release() { if (dropPos == null) { releasing = true; releaseJar = jar; } } // the liquid chosen at release stays with the drop
        private string releaseJar, dropJar;

        private sealed class BoardInput : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
        {
            public ReactionWorkbench bench;
            private void At(PointerEventData e)
            {
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(bench.board, e.position, e.pressEventCamera, out var local)) bench.Aim(local.x);
            }
            public void OnPointerDown(PointerEventData e) => At(e);
            public void OnDrag(PointerEventData e) => At(e);
            public void OnPointerUp(PointerEventData e) { At(e); bench.Release(); }
        }

        // ------------------------------------------------------------ layout

        private void Build()
        {
            relaxedButton = scene.Tool("მშვიდი ტემპი", ToggleRelaxed, Relaxed);
            boardLabel = LabUI.Text(scene.Stage, "", UiTokens.Label, RoomArt.Cream);
            boardLabel.fontStyle = FontStyles.Bold; boardLabel.alignment = TextAlignmentOptions.TopLeft; boardLabel.raycastTarget = false;
            var bl = boardLabel.rectTransform; bl.anchorMin = bl.anchorMax = bl.pivot = new Vector2(0, 1); bl.anchoredPosition = new Vector2(16, -10); bl.sizeDelta = new Vector2(420, 34);

            var surface = LabUI.Panel(scene.Stage, "დაფა", Color.clear);
            surface.sprite = null;
            board = surface.rectTransform;
            board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f); board.sizeDelta = Board;
            surface.raycastTarget = true;
            surface.gameObject.AddComponent<BoardInput>().bench = this;

            Color rail = new Color32(158, 178, 164, 255), dark = RoomArt.Ink, steel = RoomArt.Steel, brass = RoomArt.Brass;
            Segment("დაბრუნების ზოლი", new Vector2(TrayAt.x, ReturnY), new Vector2(StartX, ReturnY), 4, new Color(1, 1, 1, 0.18f));
            Segment("ლიანდაგი", new Vector2(StartX - 40, RailY), new Vector2(ForkX, RailY), 8, rail);
            Segment("ზარისკენ", new Vector2(ForkX, RailY), BellFoot, 8, rail);
            Segment("უჯრისკენ", new Vector2(ForkX, RailY), TrayFoot, 8, rail);
            // The tray and the bell are the two places a cup can end up: labelled, not only coloured.
            Rect(board, "უჯრა", TrayAt, new Vector2(130, 36), new Color32(185, 169, 148, 255));
            Label("უკან", TrayAt + new Vector2(0, -42), 26, RoomArt.Cream);
            bell = Rect(board, "ზარი", BellAt, new Vector2(76, 76), Color.white, BellSprite).rectTransform;
            bell.pivot = new Vector2(0.5f, 1); bell.anchoredPosition = BellAt + new Vector2(0, 38);
            Label("ზარი", BellAt + new Vector2(0, 62), 28, RoomArt.Cream).fontStyle = FontStyles.Bold;

            // Piston over the fork: the hood catches the gas, the rod rises, the gate follows.
            rod = Rect(board, "დგუში", new Vector2(HoodX, 100), new Vector2(18, 90), brass).rectTransform;
            rod.pivot = new Vector2(0.5f, 0);
            Rect(board, "დგუშის ცილინდრი", new Vector2(HoodX, 140), new Vector2(70, 80), steel);
            glow = Rect(board, "ნათურის შუქი", new Vector2(HoodX, 198), new Vector2(130, 130), new Color(1, 0.9f, 0.5f, 0), Disc);
            bulb = Rect(board, "ნათურა", new Vector2(HoodX, 198), new Vector2(46, 46), new Color32(110, 110, 100, 255), Disc);
            Rect(board, "თავსახური", new Vector2(HoodX, 72), new Vector2(150, 18), steel);
            pistonLabel = Label("დგუში", new Vector2(HoodX + 140, 150), 24, RoomArt.Cream);
            gate = Rect(board, "ჩამკეტი", new Vector2(ForkX, RailY), new Vector2(118, 12), RoomArt.Cream).rectTransform;
            gate.pivot = new Vector2(0, 0.5f); gate.anchoredPosition = new Vector2(ForkX, RailY);

            // The cup: glass, a white layer of soda with its name, and foam that grows while it fizzes.
            cup = (RectTransform)LabUI.Object(board, "ჭიქა").transform;
            cup.anchorMin = cup.anchorMax = new Vector2(0.5f, 0.5f); cup.pivot = new Vector2(0.5f, 0); cup.sizeDelta = new Vector2(CupW, CupH);
            cupLayer = Rect(cup, "ნივთიერება", new Vector2(0, 18 - CupH / 2), new Vector2(CupW - 18, 22), Color.white);
            strip = Rect(cup, "ლითონის ფირფიტა", new Vector2(-22, 0), new Vector2(9, 54), Color.white);
            foam = Rect(cup, "ქაფი", new Vector2(0, 30 - CupH / 2), new Vector2(CupW - 14, 0), new Color(1, 1, 1, 0.92f));
            foam.rectTransform.pivot = new Vector2(0.5f, 0);
            Rect(cup, "მინის კედლები", Vector2.zero, new Vector2(CupW, CupH), Color.white, CupSprite);
            cupLabel = Label("", new Vector2(0, -16 - CupH / 2), 24, RoomArt.Cream, cup); // ≥ 18 px on the smallest board scale
            cupLabel.rectTransform.sizeDelta = new Vector2(280, 30);

            // The dropper on its rail, with a faint line showing where a drop will fall.
            Segment("პიპეტის რელსი", new Vector2(StartX - 40, DropperY + 34), new Vector2(ForkX - 30, DropperY + 34), 5, brass);
            guide = Rect(board, "მიზანი", Vector2.zero, new Vector2(3, 10), new Color(1, 1, 1, 0.22f)).rectTransform;
            dropper = (RectTransform)LabUI.Object(board, "პიპეტი").transform;
            dropper.anchorMin = dropper.anchorMax = new Vector2(0.5f, 0.5f); dropper.sizeDelta = new Vector2(40, 90);
            Rect(dropper, "მილი", new Vector2(0, -6), new Vector2(22, 62), RoomArt.Glass);
            Rect(dropper, "წვერი", new Vector2(0, -42), new Vector2(8, 12), RoomArt.Glass);
            Rect(dropper, "ბოლქვი", new Vector2(0, 34), new Vector2(34, 30), new Color32(214, 108, 96, 255), Disc);
            dropperLiquid = Rect(dropper, "სითხე პიპეტში", new Vector2(0, -16), new Vector2(14, 30), Color.white);
            // What is loaded, in words, next to the dropper (colours alone never carry the choice).
            dropperLabel = Label("", new Vector2(84, -10), 24, RoomArt.Cream, dropper);
            dropperLabel.alignment = TextAlignmentOptions.Left; dropperLabel.rectTransform.sizeDelta = new Vector2(220, 30); // two-word metal names stay on one line

            puddle = Rect(board, "გუბე", Vector2.zero, new Vector2(46, 10), Mixing.Get("vinegar").Color, Disc);
            puddle.enabled = false;
            dropImage = Rect(board, "წვეთი", Vector2.zero, new Vector2(18, 22), Mixing.Get("vinegar").Color, Disc);
            dropImage.enabled = false;

            again = LabUI.Button(scene.Stage, "კიდევ ერთხელ", Restart, UiTokens.Primary);
            again.GetComponent<Image>().color = UiTokens.Paper;
            BenchScene.Ink(again, UiTokens.Minimum, UiTokens.Label);
            next = LabUI.Button(scene.Stage, "შემდეგი დაფა", NextBoard, UiTokens.Primary);
            foreach (var (button, x) in new[] { (again, -165f), (next, 165f) })
            {
                var r = (RectTransform)button.transform;
                r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0); r.anchoredPosition = new Vector2(x, 12); r.sizeDelta = new Vector2(300, UiTokens.Primary);
                button.gameObject.SetActive(false);
            }
            ShowBoard(0);
        }

        /// <summary>The next board after a bell; after the last, back to the first.</summary>
        public void NextBoard()
        {
            AudioManager.Instance?.Click();
            if (problem == NikaLamp) { problem = SecondLamp; ShowBoard(0); return; } // a fresh setup for the same rule
            if (moveIn || problem != null) { scene.Window.Close(); return; } // the machine goes to the lab / the problem is done
            ShowBoard((index + 1) % Setups.Length);
        }

        private void ShowBoard(int board)
        {
            index = board;
            jar = Here.Jars[0];
            boardLabel.text = problem != null ? Here.Name : "დაფა " + (index + 1) + "/" + Setups.Length + " · " + Here.Name;
            next.GetComponentInChildren<TMP_Text>().text = moveIn ? "ლაბორატორიაში დადგმა" : problem == NikaLamp ? "მეორე ნათურა" : problem != null ? "დასრულება" : index + 1 < Setups.Length ? "შემდეგი დაფა" : "პირველი დაფა";
            // The electric board swaps the piston for Nika's lamp and the drop for a metal plate; the gesture stays.
            rod.gameObject.SetActive(!Here.Electric); bulb.gameObject.SetActive(Here.Electric); glow.gameObject.SetActive(Here.Electric); strip.gameObject.SetActive(Here.Electric);
            pistonLabel.text = !Here.Electric ? "დგუში" : problem == SecondLamp ? "ნათურა" : "ნიკას ნათურა";
            if (Here.Electric) strip.color = Mixing.Get(Here.Strip).Color;
            dropImage.sprite = Here.Electric ? null : Disc; dropImage.rectTransform.sizeDelta = Here.Electric ? new Vector2(10, 34) : new Vector2(18, 22);
            boardLabel.gameObject.SetActive(!moveIn); // move-in day is one board, not "1/3"
            Tray();
            Restart();
        }

        /// <summary>Picks the liquid the dropper holds; the tray marks the current choice, never the right one.</summary>
        public void SelectJar(string id)
        {
            if (Array.IndexOf(Here.Jars, id) < 0) return;
            if (id != jar) AudioManager.Instance?.Click();
            jar = id;
            Tray();
        }

        private void Tray()
        {
            Ui.Clear(scene.Tray);
            foreach (string id in Here.Jars)
            {
                var reagent = Mixing.Get(id);
                string pick = id;
                var tile = LabUI.Button(scene.Tray, "", () => SelectJar(pick), 100);
                LabUI.Size(tile.gameObject, 112, 150, 0);
                tile.GetComponent<Image>().color = id == jar ? LabUI.Mint : LabUI.Paper;
                var glass = Rect(tile.transform, "მინა", new Vector2(0, 34), new Vector2(40, 50), Color.white, Glassware.Get(Glassware.ShapeFor(id), reagent.Color, 0.5f));
                glass.preserveAspect = true;
                var name = tile.GetComponentInChildren<TMP_Text>();
                name.text = Name(id); name.color = LabUI.Ink; name.fontStyle = FontStyles.Bold;
                name.enableAutoSizing = true; name.fontSizeMin = UiTokens.Minimum; name.fontSizeMax = UiTokens.Label;
                name.alignment = TextAlignmentOptions.Bottom; name.rectTransform.offsetMin = new Vector2(4, 11); name.rectTransform.offsetMax = new Vector2(-4, -54);
            }
            var loaded = Mixing.Get(jar);
            dropperLiquid.color = loaded.Color; // a drop already falling keeps its own liquid
            dropperLabel.text = Name(jar);
        }

        private static string Metal(string id) => id == "copper" ? "სპილენძი" : id == "zinc" ? "თუთია" : id == "nail" ? "რკინა" : Mixing.Get(id).Name;

        /// <summary>On the electric board the metals are plates, as in Nika's battery; elsewhere the bench's own names.</summary>
        private string Name(string id) => !Here.Electric ? Mixing.Get(id).Name : id == "copper" ? "სპილენძის ფირფიტა" : id == "zinc" ? "თუთიის ფირფიტა" : Mixing.Get(id).Name;

        private static Vector2 BellFoot => BellAt + new Vector2(-10, -122); // the cup stops just under the bell and knocks it
        private static Vector2 TrayFoot => TrayAt + new Vector2(-40, 18);

        private void Paint() => relaxedButton.GetComponent<Image>().color = Relaxed ? UiTokens.Sage : UiTokens.Paper;

        /// <summary>A fresh cup at the start; the board keeps no score and costs nothing.</summary>
        public void Restart()
        {
            leg = Leg.Run; cupPos = new Vector2(StartX, RailY); lift = 0; gateK = 0; gateUp = false;
            dropPos = null; releasing = false; messageAt = -1; swing = -1;
            again.gameObject.SetActive(false); next.gameObject.SetActive(false);
            FreshCup();
            Say("", "");
        }

        /// <summary>A clean cup of this board's substance, named on the cup.</summary>
        private void FreshCup()
        {
            fizz = 0; onsetLeft = 0; current = false;
            var substance = Mixing.Get(Here.Cup);
            cupLayer.color = substance.Color;
            cupLabel.text = Here.Electric ? "ლიმონი + " + Metal(Here.Strip) : substance.Name;
        }

        // ------------------------------------------------------------ the machine

        private void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f), now = Time.unscaledTime;
            var area = scene.Stage.rect;
            board.localScale = Vector3.one * Mathf.Min(area.width / Board.x, area.height / Board.y); // the replay button lies over the empty lower band

            // One hint, once, for a player who hasn't touched anything (plan: "one short gesture hint").
            if (FirstInputSeconds < 0 && now - openedAt > 4 && guide.gameObject.activeSelf && !hinted)
            {
                hinted = true;
                GhostHand.Drag(dropper, cup);
                Say("", "გადაათრიე პიპეტი ჭიქის თავზე და გაუშვი.");
            }

            dropperX = Juice.Calm ? aimX : Mathf.MoveTowards(dropperX, aimX, 2400 * dt);
            dropper.anchoredPosition = new Vector2(dropperX, DropperY - 10);
            // The dropper's name sits on the side away from the piston's label, so the two never overlap.
            bool labelLeft = dropperX > -60;
            dropperLabel.rectTransform.anchoredPosition = new Vector2(labelLeft ? -134 : 134, -10);
            dropperLabel.alignment = labelLeft ? TextAlignmentOptions.Right : TextAlignmentOptions.Left;
            guide.anchoredPosition = new Vector2(dropperX, (DropperY - 60 + RailY) / 2); guide.sizeDelta = new Vector2(3, DropperY - 60 - RailY);
            if (releasing && Mathf.Abs(dropperX - aimX) < 1)
            {
                releasing = false; dropPos = new Vector2(dropperX, DropperY - 58); dropV = 0;
                dropJar = releaseJar; dropImage.color = Mixing.Get(dropJar).Color;
            }
            Fall(dt);
            Move(dt);
            Fizz(dt);

            // The hood catches the gas of a fizzing cup beneath it; the gate follows the piston until a cup commits to a branch.
            bool under = leg == Leg.Run && (fizz > 0 || current) && cupPos.x > HoodX - 90;
            if (leg != Leg.Rang) lift = Mathf.Clamp01(lift + (under ? 2.2f : -0.7f) * dt); // the payoff keeps the piston up and the gate open
            rod.anchoredPosition = new Vector2(HoodX, 100 + lift * 46);
            float target = leg != Leg.Run ? (gateUp ? 1 : 0) : (lift > 0.5f ? 1 : 0);
            float before = gateK;
            gateK = Mathf.MoveTowards(gateK, target, 4 * dt);
            if ((before < 0.5f) != (gateK < 0.5f)) AudioManager.Instance?.Click();
            gate.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(DownAngle, UpAngle, gateK));
            if (Here.Electric)
            {
                // The lamp lights with the current and stays fully lit while the payoff shows.
                float light = leg == Leg.Rang && gateUp ? 1 : lift;
                bulb.color = Color.Lerp(new Color32(110, 110, 100, 255), new Color32(255, 232, 120, 255), light);
                glow.color = new Color(1, 0.9f, 0.5f, 0.45f * light);
            }

            if (swing >= 0)
            {
                swing += dt;
                bell.localRotation = Quaternion.Euler(0, 0, Juice.Calm ? 0 : 18 * Mathf.Sin(swing * 14) * Mathf.Exp(-swing * 2));
                bell.GetComponent<Image>().color = Color.Lerp(new Color(1, 0.95f, 0.6f), Color.white, swing); // a flash that also reads with reduced motion
            }
            if (messageAt >= 0 && now >= messageAt)
            {
                messageAt = -1;
                // The note names what was actually tested.
                Say(Here.Electric ? "ნათურა ანთია!" : "ზარი დარეკა!", Here.Electric
                    ? Metal(Here.Strip) + " და " + Metal(litWith) + " ორი სხვადასხვა ლითონია: ლიმონის მჟავაში მათ შორის დენი გადის და ნათურა ანთებს." : Here.Done);
                again.gameObject.SetActive(true); next.gameObject.SetActive(true);
            }
            Pops(dt);
        }
        private bool hinted;

        private void Fall(float dt)
        {
            dropImage.enabled = dropPos != null;
            if (dropPos == null) return;
            var p = dropPos.Value;
            dropV += Gravity * dt;
            float y = p.y - dropV * dt;
            float top = cupPos.y + CupH - 6;
            bool overCup = leg != Leg.Rang && Mathf.Abs(p.x - cupPos.x) <= CupW / 2 && cup.gameObject.activeSelf;
            if (overCup && p.y > top && y <= top)
            {
                Hits++; dropPos = null;
                if (Here.Electric)
                {
                    // Two different metals in the lemon make current; the same metal twice makes none.
                    Effects(1.3f);
                    if (dropJar != Here.Strip) { current = true; litWith = dropJar; Pop("დენი!", new Vector2(cupPos.x, top + 40), LabIcons.Get(LabIcon.Star)); }
                    else { Wets++; Pop("ორივე " + Metal(dropJar) + " — დენი არა", new Vector2(cupPos.x, top + 40), MixBenchUI.SignSprite(MixSign.Nothing)); }
                    return;
                }
                // A landed drop does what the curated result says, before any words: gas, or only a wet cup.
                var result = Mixing.Find(dropJar, Here.Cup);
                var sign = result?.Sign ?? MixSign.Nothing;
                Effects(1);
                if (!Juice.Calm) UIFx.Burst(board, new Vector2(cupPos.x, top), Mixing.Get(dropJar).Color, 8);
                if (sign == MixSign.Gas)
                {
                    if (Here.Onset > 0 && fizz <= 0) { onsetLeft = Here.Onset; Pop("ნელა იწყება…", new Vector2(cupPos.x, top + 40), MixBenchUI.SignSprite(MixSign.Gas)); }
                    else StartFizz();
                }
                else
                {
                    Wets++;
                    cupLayer.color = Color.Lerp(Mixing.Get(Here.Cup).Color, Mixing.Get(dropJar).Color, 0.6f);
                    Pop(sign == MixSign.Dissolves ? "იხსნება, ბუშტუკები არა" : "ბუშტუკები არა", new Vector2(cupPos.x, top + 40), MixBenchUI.SignSprite(sign));
                }
                return;
            }
            if (y <= RailY + 4)
            {
                // A miss looks different from a dull hit: a puddle on the bench and the word.
                Misses++; dropPos = null;
                puddle.enabled = true; puddle.color = Mixing.Get(dropJar).Color;
                puddle.rectTransform.anchoredPosition = new Vector2(p.x, RailY + 2);
                Effects(0.6f);
                Pop("ასცდა", new Vector2(p.x, RailY + 44), MixBenchUI.SignSprite(MixSign.Nothing));
                return;
            }
            dropPos = new Vector2(p.x, y);
            dropImage.rectTransform.anchoredPosition = dropPos.Value;
        }

        private void Move(float dt)
        {
            if (puddle.enabled) { var c = puddle.color; c.a -= dt * 0.5f; puddle.color = c; puddle.enabled = c.a > 0; }
            if (leg == Leg.Run)
            {
                cupPos.x += (Relaxed ? RelaxedSpeed : Speed) * dt;
                if (cupPos.x >= ForkX)
                {
                    cupPos.x = ForkX;
                    gateUp = lift > 0.5f;
                    // The right gas, too late for this gate: said apart from a miss or a drop that made no gas.
                    if (!gateUp && onsetLeft > 0) { Late++; Pop("დაგვიანდა", new Vector2(ForkX, RailY + 70), MixBenchUI.SignSprite(MixSign.Nothing)); }
                    if (gateUp) Go(BellFoot, 0.9f, Ring);
                    // A flat cup lands in the tray long enough to read, then is back on the rail in about 1.7 s (3 s relaxed).
                    else Go(TrayFoot, 0.6f, () => Go(new Vector2(TrayAt.x, ReturnY), 0.2f, () => Go(new Vector2(StartX, ReturnY), Relaxed ? 2.0f : 0.7f,
                        () => Go(new Vector2(StartX, RailY), 0.2f, () => { FreshCup(); leg = Leg.Run; }))));
                }
            }
            else if (leg == Leg.Moving)
            {
                legT += dt / legSeconds;
                cupPos = Vector2.Lerp(legFrom, legTo, Mathf.SmoothStep(0, 1, Mathf.Min(legT, 1)));
                if (legT >= 1) { var done = legDone; legDone = null; done?.Invoke(); }
            }
            cup.anchoredPosition = cupPos;
            float fill = Mathf.Clamp01(fizz / 1.2f) * (fizz > 0 ? 1 : 0);
            foam.rectTransform.sizeDelta = new Vector2(CupW - 14, Mathf.Lerp(0, CupH - 30, fill));
        }

        private void Go(Vector2 to, float seconds, Action done)
        {
            leg = Leg.Moving; legFrom = cupPos; legTo = to; legT = 0; legSeconds = seconds; legDone = done;
        }

        private void Ring()
        {
            leg = Leg.Rang; Rings++;
            var solved = solvedAction; solvedAction = null; solved?.Invoke(); // the problem's reward, once
            if (PayoffSeconds < 0) PayoffSeconds = Time.unscaledTime - openedAt;
            swing = 0;
            if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Sparkle();
            AudioManager.Instance?.Correct();
            UIFx.Burst(board, BellAt, new Color32(240, 200, 90, 255), Juice.Calm ? 6 : 16);
            messageAt = Time.unscaledTime + 0.9f; // the payoff first, then the words
        }

        private void StartFizz()
        {
            fizz = FizzSeconds * (Relaxed ? Speed / RelaxedSpeed : 1); // the same stretch of rail at either pace
            Pop("შიშინებს!", new Vector2(cupPos.x, cupPos.y + CupH + 34), MixBenchUI.SignSprite(MixSign.Gas));
        }

        private void Fizz(float dt)
        {
            if (fizz > 0) fizz -= dt;
            if (onsetLeft > 0) { onsetLeft -= dt; if (onsetLeft <= 0) StartFizz(); }
            bubbleClock -= dt;
            if ((fizz > 0 || onsetLeft > 0) && bubbleClock <= 0)
            {
                // A slow start shows a few tiny bubbles, then the full fizz.
                bubbleClock = onsetLeft > 0 ? 0.6f : Juice.Calm ? 0.35f : 0.1f;
                var b = Rect(board, "ბუშტუკი", Vector2.zero, Vector2.one * UnityEngine.Random.Range(8f, 16f), new Color(1, 1, 1, 0.85f), Disc);
                bubbles.Add((b, 0, UnityEngine.Random.Range(-CupW / 3, CupW / 3)));
            }
            popClock -= dt;
            if (fizz > 0 && popClock <= 0) { popClock = 0.22f; Effects(UnityEngine.Random.Range(1.8f, 2.4f)); }
            float ceiling = cupPos.x > HoodX - 90 && cupPos.x < HoodX + 90 ? 64 : 200; // gas stops at the hood
            for (int i = bubbles.Count - 1; i >= 0; i--)
            {
                var (image, age, x) = bubbles[i];
                age += dt;
                float y = cupPos.y + CupH - 10 + age * 110;
                if (age > 1.4f || y > ceiling) { Destroy(image.gameObject); bubbles.RemoveAt(i); continue; }
                image.rectTransform.anchoredPosition = new Vector2(cupPos.x + x + Mathf.Sin(age * 9 + x) * 4, y);
                bubbles[i] = (image, age, x);
            }
        }

        private static void Effects(float pitch) { if (!GameSaveManager.Instance.Data.effectsOff) AmbientAudio.Instance?.Drop(pitch); }

        // ------------------------------------------------------------ words and helpers

        private void Say(string head, string why) { scene.Headline.text = head; scene.Detail.text = why; }

        /// <summary>A short label with its symbol where something happened; it rises and fades.</summary>
        private void Pop(string text, Vector2 at, Sprite icon)
        {
            var label = Label(text, at, 28, Color.white);
            label.fontStyle = FontStyles.Bold;
            var mark = Rect(board, "ნიშანი", at + new Vector2(-label.preferredWidth / 2 - 22, 0), Vector2.one * 32, Color.white, icon);
            pops.Add((label, mark, 0));
        }

        private void Pops(float dt)
        {
            for (int i = pops.Count - 1; i >= 0; i--)
            {
                var (text, icon, age) = pops[i];
                age += dt;
                if (age > 1.4f) { Destroy(text.gameObject); Destroy(icon.gameObject); pops.RemoveAt(i); continue; }
                float rise = Juice.Calm ? 0 : dt * 30, a = Mathf.Clamp01((1.4f - age) / 0.4f);
                text.rectTransform.anchoredPosition += new Vector2(0, rise); icon.rectTransform.anchoredPosition += new Vector2(0, rise);
                text.alpha = a; icon.color = new Color(1, 1, 1, a);
                pops[i] = (text, icon, age);
            }
        }

        private TMP_Text Label(string text, Vector2 at, float size, Color color, RectTransform parent = null)
        {
            var label = LabUI.Text(parent != null ? parent : board, text, size, color);
            label.alignment = TextAlignmentOptions.Center; label.raycastTarget = false;
            var r = label.rectTransform; r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.anchoredPosition = at; r.sizeDelta = new Vector2(220, 40);
            return label;
        }

        internal static Image Rect(Transform parent, string name, Vector2 at, Vector2 size, Color color, Sprite sprite = null)
        {
            var image = LabUI.Panel(parent, name, color);
            image.sprite = sprite; image.raycastTarget = false;
            var r = image.rectTransform; r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.anchoredPosition = at; r.sizeDelta = size;
            return image;
        }

        private void Segment(string name, Vector2 from, Vector2 to, float width, Color color)
        {
            var d = to - from;
            var r = Rect(board, name, (from + to) / 2, new Vector2(d.magnitude, width), color).rectTransform;
            r.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
        }

        private static Sprite disc, cupSprite, bellSprite;
        internal static Sprite Disc => disc ??= PixelArt.Make(16, 16, (x, y) => Vector2.Distance(new Vector2(x, y), new Vector2(7.5f, 7.5f)) < 7.6f ? Color.white : Color.clear);
        /// <summary>An open beaker outline; the soda and foam show through.</summary>
        private static Sprite CupSprite => cupSprite ??= PixelArt.Make(24, 20, (x, y) =>
        {
            Color ink = RoomArt.Ink;
            bool wall = (x <= 1 || x >= 22) && y >= 1, bottom = y <= 1 && x >= 1 && x <= 22;
            if (wall || bottom) return ink;
            if (x == 3 && y >= 4 && y <= 16) return new Color(1, 1, 1, 0.6f);
            return x > 1 && x < 22 && y > 1 ? new Color(0.84f, 0.93f, 0.88f, 0.28f) : Color.clear;
        });
        private static Sprite BellSprite => bellSprite ??= PixelArt.Make(18, 18, (x, y) =>
        {
            Color ink = RoomArt.Ink, brass = new Color32(228, 186, 84, 255), shine = new Color32(255, 232, 150, 255);
            if (y >= 15 && x >= 8 && x <= 9) return ink;                       // hanger
            float half = y >= 4 ? 2 + (14 - y) * 0.45f : 7.5f;                  // dome to rim
            if (y >= 2 && y <= 14 && Mathf.Abs(x - 8.5f) <= half + 0.5f)
                return Mathf.Abs(x - 8.5f) > half - 0.5f || y == 2 ? ink : x < 7 && y > 6 ? shine : brass;
            if (y <= 1 && x >= 7 && x <= 10) return ink;                        // clapper
            return Color.clear;
        });
    }
}
