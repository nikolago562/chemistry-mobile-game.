using UnityEngine;

namespace ChemistryGame
{
    /// <summary>The garden of <see cref="SaltGarden"/> in the courtyard: tap a round tile to turn it, tap the gate, watch where the water goes.</summary>
    public sealed class LabGarden : MonoBehaviour
    {
        public static readonly Vector2 BarrelAt = new Vector2(7.4f, 1.5f), GateAt = new Vector2(-5.6f, 0.4f), BoardAt = new Vector2(-5.8f, -3.2f);
        public static Vector2 CellAt(int cell) => new Vector2(-3.6f + cell % SaltGarden.Columns * 2, 0.4f - cell / SaltGarden.Columns * 2);
        /// <summary>The front middle of each bed: two at the right ends of the rows, one below the middle.</summary>
        public static readonly Vector2[] BedsAt = { new Vector2(2.7f, -0.2f), new Vector2(2.7f, -2.2f), new Vector2(-1.6f, -3.9f) };
        private static readonly Vector2[] MariamAt = { new Vector2(5.2f, -0.4f), new Vector2(5.2f, -2.2f), new Vector2(0.9f, -4f) };

        private LabGame game;
        private SchoolNPC mariam;
        private readonly SpriteRenderer[] tiles = new SpriteRenderer[SaltGarden.Cells], water = new SpriteRenderer[SaltGarden.Cells],
            beds = new SpriteRenderer[SaltGarden.Beds], basins = new SpriteRenderer[SaltGarden.Beds], puddles = new SpriteRenderer[8];
        private readonly float[] spin = new float[SaltGarden.Cells];
        private SpriteRenderer gate, gateWater, can, barrel, barrelPuddle;
        private int frame = -1;

        private static GameSaveData Data => GameSaveManager.Instance.Data;
        private static SaltSchool School => Data.saltLab.school;
        private static SaltGarden Garden => School.garden;

        public void Build(LabGame lab, Transform yard, SchoolNPC keeper)
        {
            game = lab; mariam = keeper;
            SchoolAreas.Prop(yard, "წვიმის ავზი", new Vector2(-7.6f, -0.4f), TankSprite, new Vector2(1.9f, 0.7f));
            LaboratoryArt.Draw(yard, "ონკანის არხი", GateAt, ChannelSprite(10, false), -292);
            gateWater = LaboratoryArt.Draw(yard, "წყალი", GateAt, WaterSprite(10, 0), -291);
            gate = LaboratoryArt.Draw(yard, "ონკანი", GateAt, null, -290);
            WorldInteractable.Create(yard, GateAt, Vector2.one * 1.7f, 1.7f, () => Garden.open ? "[E] წყლის დაკეტვა" : "[E] წყლის გაშვება", () =>
            {
                Garden.open = !Garden.open; AudioManager.Instance?.Click(); Save();
            });
            for (int i = 0; i < tiles.Length; i++)
            {
                int cell = i;
                tiles[i] = LaboratoryArt.Draw(yard, "არხის ფილა", CellAt(i), null, -292);
                water[i] = LaboratoryArt.Draw(tiles[i].transform, "წყალი", Vector2.zero, null, -291);
                WorldInteractable.Create(yard, CellAt(i), Vector2.one * 1.7f, 1.5f, () => "[E] მობრუნება", () =>
                {
                    if (!Garden.Turn(cell)) return;
                    spin[cell] = 90; if (!Data.effectsOff) AmbientAudio.Instance?.Clink(0.8f); Save();
                }, () => Garden.Kind(cell) != 'X');
            }
            for (int i = 0; i < puddles.Length; i++) puddles[i] = LaboratoryArt.Draw(yard, "გუბე", Vector2.zero, PuddleSprite, -290);
            for (int i = 0; i < beds.Length; i++)
            {
                int bed = i;
                beds[i] = SchoolAreas.Prop(yard, "ყვავილების კვალი", BedsAt[i], BedSprite(0, false), new Vector2(2.3f, 0.7f));
                basins[i] = LaboratoryArt.Draw(beds[i].transform, "კვლის წყალი", new Vector2(-1.04f, 0.19f), DecorArt.Square(), 7);
                basins[i].color = Blue;
                WorldInteractable.Create(yard, BedsAt[i] + new Vector2(0, 0.4f), new Vector2(3.2f, 2f), 2.2f, () => School.flowers >= SaltSchool.MaxFlowers ? "ყვავილები საკმარისი გაქვს" : "[E] ყვავილების დაკრეფა", () =>
                {
                    if (!Garden.Pick(bed, School)) return;
                    if (!Data.effectsOff) AmbientAudio.Instance?.Sparkle();
                    Save(); game.HUD.Notify("+" + SaltGarden.FlowersPerBed + " ყვავილი საღებავისთვის.");
                }, () => Garden.stage[bed] == SaltGarden.Bloom);
            }
            can = LaboratoryArt.Draw(yard, "სარწყავი", Vector2.zero, RoomArt.WateringCan, 6);
            SchoolAreas.Prop(yard, "ბაღის დაფა", BoardAt, BoardSprite, new Vector2(1f, 0.4f));
            WorldInteractable.Create(yard, BoardAt + new Vector2(0, -0.3f), new Vector2(2f, 1.6f), 2.2f, () => "[E] სხვა განლაგება", () =>
            {
                Garden.Rearrange(); for (int i = 0; i < spin.Length; i++) spin[i] = 90;
                if (!Data.effectsOff) AmbientAudio.Instance?.Clink();
                Save();
            }, null, Glow.Optional);
            barrelPuddle = LaboratoryArt.Draw(yard, "კასრის გუბე", BarrelAt + new Vector2(0, -0.05f), PuddleSprite, -290); barrelPuddle.transform.localScale = Vector3.one * 2.2f;
            barrel = SchoolAreas.Prop(yard, "მარიამის კასრი", BarrelAt, BarrelSprite(false), new Vector2(1.3f, 0.6f));
            WorldInteractable.Create(yard, BarrelAt + new Vector2(0, -0.4f), new Vector2(2.4f, 1.8f), 2.6f, () => Valve.stage == SaltValve.Stage.Claimed ? "ტივტივა ონკანს თვითონ კეტავს" : "[E] მარიამის კასრი", Barrel, () => BarrelShown, Glow.Equipment, () => Valve.stage is SaltValve.Stage.Accepted or SaltValve.Stage.Complete);
            // A place to sit and watch the beds from.
            SchoolAreas.Prop(yard, "სკამი", new Vector2(7.1f, -0.8f), RoomArt.Bench, new Vector2(1.6f, 0.5f));
            SchoolAreas.Prop(yard, "ბაღის მაგიდა", new Vector2(7.1f, -2.4f), RoomArt.SideTable, new Vector2(1f, 0.5f));
            Show();
        }

        // ------------------------------------------------------------ Mariam's barrel: a float valve to set, and the feed tank it earns

        private static SaltValve Valve => School.valve;
        /// <summary>Hers to fix, or fixed by the player. Whoever bought the tank first never sees the request.</summary>
        private static bool BarrelShown => Valve.stage == SaltValve.Stage.Claimed || Valve.Open(Data.saltLab);

        public void Talk()
        {
            var dialogue = game.Dialogue;
            if (Valve.stage == SaltValve.Stage.Claimed || !Valve.Open(Data.saltLab)) { dialogue.Line(dialogue.End, Lines()); return; }
            void Card() { dialogue.End(); Request(); }
            if (Valve.stage == SaltValve.Stage.None) dialogue.Line(Card, "კასრს ვავსებ, მაგრამ სანამ მოვბრუნდები, წყალი უკვე გადმოდის!", "ონკანს ტივტივა აქვს. წესით, თვითონ უნდა კეტავდეს.");
            else if (Valve.stage == SaltValve.Stage.Complete) dialogue.Line(Card, "აღარ გადმოდის! ონკანთან დგომა აღარ მჭირდება.");
            else dialogue.Offer("რაზე ვილაპარაკოთ?", ("კასრი", Card), ("ბაღი", () => dialogue.Line(dialogue.End, Lines())), ("მერე", dialogue.End));
        }

        private void Barrel()
        {
            if (Valve.stage == SaltValve.Stage.Accepted) ValveBench.Open(() => { Show(); if (Valve.stage == SaltValve.Stage.Complete) Request(); });
            else if (Valve.stage != SaltValve.Stage.Claimed) Request();
        }

        /// <summary>One card for the whole request: the offer, the reminder and the reward.</summary>
        private void Request()
        {
            const string reward = "<b>ავზი შენი ფილტრისთვის</b>\nერთხელ შეავსებ, სამ ულუფას თვითონ გაუშვებს.";
            const string task = "<b>გაასწორე ტივტივა</b>\nკასრთან, აქვე ეზოში: წყალი ნიშნულთან უნდა გაჩერდეს.";
            if (Valve.stage == SaltValve.Stage.Complete)
                CompletionCard.Request("მარიამის კასრი აღარ გადმოდის!", null, null, reward, SaltBench.TankIcon, "ავიღებ", () =>
                {
                    if (!Valve.Claim(Data.saltLab)) return;
                    if (!Data.effectsOff) AmbientAudio.Instance?.Sparkle();
                    Emotes.Show(mariam.transform, EmoteKind.Heart, 0.4f);
                    Save(); game.HUD.Notify("ავზი შენი ფილტრის მაგიდის უჯრაშია.");
                });
            else if (Valve.stage == SaltValve.Stage.Accepted)
                CompletionCard.Request("მარიამის კასრი", task, ValveBench.FloatSprite, reward, SaltBench.TankIcon, "გასაგებია", () => { });
            else
            {
                Valve.Offer(); Save();
                CompletionCard.Request("მარიამის კასრი", task, ValveBench.FloatSprite, reward, SaltBench.TankIcon, "დავეხმარები", () =>
                {
                    if (!Valve.Accept(Data.saltLab)) return;
                    if (Data.saltLab.plan.kind == SaltPlan.Kind.None) Data.saltLab.plan.Pin(SaltPlan.Kind.Valve, Data.saltLab); // taken on, so it is the plan unless there is one
                    Save();
                }, "მერე", () => { });
            }
        }

        private void Save() { GameSaveManager.Instance.Commit(); Show(); }

        private void Update()
        {
            if (game == null || game.Personal.Inside || game.Areas.Current != SchoolAreas.Courtyard) return;
            if (barrel.gameObject.activeSelf != BarrelShown) Show(); // the lab has moved on since the last visit
            if (Garden.day != Data.saltLab.day)
            {
                bool grew = Garden.Morning(Data.saltLab.day); Save();
                if (grew) { Emotes.Show(mariam.transform, EmoteKind.Heart, 0.8f); game.HUD.Notify("მორწყული კვლები გაიზარდა!"); }
            }
            bool before = Garden.open; int today = Garden.wet;
            for (int i = 0; i < tiles.Length; i++)
            {
                if (spin[i] > 0) spin[i] = Mathf.Max(0, spin[i] - 540 * Time.deltaTime);
                tiles[i].transform.localRotation = Quaternion.Euler(0, 0, spin[i]);
            }
            int filled = Garden.Step(Mathf.Min(Time.deltaTime, 0.1f));
            if (filled >= 0)
            {
                Emotes.Show(mariam.transform, Garden.Done ? EmoteKind.Heart : EmoteKind.Wow);
                if (!Data.effectsOff) { AmbientAudio.Instance?.Splash(); AmbientAudio.Instance?.Sparkle(); }
                if (Garden.Done && today != Garden.wet) game.HUD.Notify("სამივე კვალი მოირწყა. ხვალ ნახე, რა გაიზრდება.");
            }
            if (filled >= 0 || before != Garden.open) Save();
            Flow();
        }

        /// <summary>The water as it runs, every frame.</summary>
        private void Flow()
        {
            int now = Juice.Calm ? 0 : (int)(Time.time * 4) % 2;
            bool step = now != frame; frame = now;
            gateWater.enabled = Garden.open; if (step) gateWater.sprite = WaterSprite(10, now);
            for (int i = 0; i < water.Length; i++)
            {
                water[i].enabled = Garden.water[i] > 0; water[i].color = new Color(1, 1, 1, Garden.water[i]);
                if (step) water[i].sprite = WaterSprite(Garden.Mask(i), now);
            }
            for (int i = 0; i < puddles.Length; i++)
            {
                bool runs = Garden.open && i < Garden.leakCount;
                var (cell, side) = runs ? Garden.leaks[i] : default;
                float size = !runs ? 0 : side == 3 && cell == 0 ? 1 : Garden.water[cell];
                puddles[i].enabled = size >= 1; if (size < 1) continue;
                puddles[i].transform.localPosition = CellAt(cell) + new[] { Vector2.up, Vector2.right, Vector2.down, Vector2.left }[side];
                puddles[i].transform.localScale = Vector3.one * (Juice.Calm ? 1 : 1 + 0.06f * Mathf.Sin(Time.time * 5 + i));
            }
            for (int b = 0; b < basins.Length; b++)
            {
                basins[b].transform.localPosition = new Vector3(-1.04f + 1.04f * Garden.basin[b], 0.19f);
                basins[b].transform.localScale = new Vector3(2.08f * Garden.basin[b], 0.13f, 1) * DecorArt.Square().pixelsPerUnit;
            }
        }

        /// <summary>What the save says: tiles, gate and plants, and Mariam beside what has grown.</summary>
        private void Show()
        {
            for (int i = 0; i < tiles.Length; i++)
            {
                tiles[i].sprite = Garden.Kind(i) == 'X' ? RockSprite : ChannelSprite(Garden.Mask(i), true);
                water[i].sprite = WaterSprite(Garden.Mask(i), 0);
            }
            gate.sprite = GateSprite(Garden.open);
            bool mended = Valve.stage >= SaltValve.Stage.Complete;
            barrel.gameObject.SetActive(BarrelShown); barrel.sprite = BarrelSprite(mended); barrelPuddle.enabled = BarrelShown && !mended;
            int beside = 0, best = -1;
            for (int b = 0; b < beds.Length; b++)
            {
                beds[b].sprite = BedSprite(Garden.stage[b], Garden.Wet(b));
                if (Garden.stage[b] > best) { best = Garden.stage[b]; beside = b; }
            }
            can.enabled = best > 0; can.transform.localPosition = BedsAt[beside] + new Vector2(1.6f, -0.35f);
            for (int i = 0; i < mariam.Def.Schedule.Length; i++) mariam.Def.Schedule[i] = (SchoolAreas.Courtyard, MariamAt[beside]);
            Flow();
        }

        public static string[] Lines() =>
            System.Array.IndexOf(Garden.stage, SaltGarden.Bloom) >= 0 ? new[] { "ნახე, აყვავდა! დაკრიფე, თუ გინდა. ანას საღებავისთვის გამოადგება." }
            : Garden.Done ? new[] { "სამივე კვალი მოირწყა! ხვალ ნახე, როგორ გაიზრდება.", "თუ გინდა, დაფიდან სხვა განლაგება სცადე." }
            : System.Array.IndexOf(Garden.stage, 1) >= 0 ? new[] { "გუშინდელმა წყალმა უშველა, ნახე, როგორ გაიზარდა! დღეს ისევ წყალი სჭირდებათ." }
            : new[] { "ქვებს ვეძებდი და არხები გავთხარე. ახლა ბაღი მაქვს, მაგრამ წყალი კვლებამდე ვერ მივიყვანე.", "ავზიდან წყალი გაუშვი და მრგვალი ფილები მოაბრუნე. თუ გვერდზე წავა, ისევ მოაბრუნებ." };

        // ------------------------------------------------------------ art

        private static readonly Color32 Ink = RoomArt.Ink, Blue = new Color32(92, 172, 212, 255), Shine = new Color32(176, 222, 236, 255),
            Earth = new Color32(150, 112, 78, 255), Pale = new Color32(196, 158, 112, 255), Dry = new Color32(110, 82, 62, 255), Oak = new Color32(176, 120, 72, 255), OakLight = new Color32(212, 160, 102, 255);
        private static Sprite Art(string key, int w, int h, System.Action<Px> draw, Vector2? pivot = null) => DecorArt.Paint("garden_" + key, w, h, draw, LabFixtures.PixelsPerUnit, pivot);
        private static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

        /// <summary>Paints the arms of a channel: <paramref name="half"/> its half width, up to the tile's edge.</summary>
        private static void Arms(Px p, int mask, int half, Color32 c)
        {
            int a = 24 - half, b = 23 + half;
            p.Fill(a, a, b, b, c);
            if ((mask & 1) != 0) p.Fill(a, a, b, 47, c);
            if ((mask & 2) != 0) p.Fill(a, a, 47, b, c);
            if ((mask & 4) != 0) p.Fill(a, 0, b, b, c);
            if ((mask & 8) != 0) p.Fill(0, a, b, b, c);
        }
        private static Sprite ChannelSprite(int mask, bool round) => Art("channel_" + mask + round, 48, 48, p =>
        {
            if (round) { p.Disc(23.5f, 23.5f, 22.5f, Ink); p.Disc(23.5f, 23.5f, 21.5f, Pale); p.Disc(23.5f, 23.5f, 18.5f, Earth); }
            Arms(p, mask, 9, Ink); Arms(p, mask, 8, OakLight); Arms(p, mask, 6, Ink); Arms(p, mask, 5, Dry);
        }, Middle);
        private static Sprite WaterSprite(int mask, int step) => Art("water_" + mask + step, 48, 48, p =>
        {
            Arms(p, mask, 5, Blue);
            for (int i = 2 + step * 4; i < 48; i += 8)
            {
                bool low = i < 24;
                if ((mask & (low ? 8 : 2)) != 0) p.Fill(i, 24 + i % 3, i + 2, 24 + i % 3, Shine);
                if ((mask & (low ? 4 : 1)) != 0) p.Fill(22 + i % 3, i, 22 + i % 3, i + 2, Shine);
            }
        }, Middle);
        private static Sprite RockSprite => Art("rock", 48, 48, p =>
        {
            Color32 stone = RoomArt.Steel, light = RoomArt.PaleSteel;
            p.Disc(17, 20, 13, Ink); p.Disc(30, 22, 15, Ink); p.Disc(17, 20, 12, stone); p.Disc(30, 22, 14, stone);
            p.Disc(29, 27, 8, light); p.Disc(15, 24, 5, light); p.Fill(24, 14, 25, 20, Ink); p.Fill(26, 11, 27, 14, Ink);
        }, Middle);
        private static Sprite PuddleSprite => Art("puddle", 30, 22, p =>
        {
            for (int y = 0; y < 22; y++) for (int x = 0; x < 30; x++)
            {
                float d = Mathf.Pow((x - 14.5f) / 14.5f, 2) + Mathf.Pow((y - 10.5f) / 10.5f, 2);
                if (d < 1) p.Dot(x, y, d > 0.75f ? new Color32(96, 134, 92, 255) : Blue);
            }
            p.Fill(8, 13, 13, 13, Shine); p.Fill(17, 8, 21, 8, Shine);
        }, Middle);
        private static Sprite GateSprite(bool open) => Art("gate_" + open, 14, 44, p =>
        {
            p.Fill(0, 8, 3, 40, Ink); p.Fill(10, 8, 13, 40, Ink); p.Fill(1, 9, 2, 39, Oak); p.Fill(11, 9, 12, 39, Oak);
            int y = open ? 27 : 12; p.Box(3, y, 10, y + 15, open ? new Color32(104, 164, 110, 255) : new Color32(206, 96, 74, 255), Ink);
            p.Fill(4, y + 13, 9, y + 13, RoomArt.Cream);
        }, Middle);
        private static Sprite TankSprite => Art("tank", 48, 60, p =>
        {
            p.Box(0, 0, 47, 48, RoomArt.Steel, Ink); p.Fill(1, 1, 8, 47, RoomArt.PaleSteel); p.Fill(40, 1, 46, 47, new Color32(90, 118, 100, 255));
            p.Fill(0, 8, 47, 9, Ink); p.Fill(0, 38, 47, 39, Ink);
            p.Box(0, 44, 47, 58, RoomArt.PaleSteel, Ink); p.Box(3, 47, 44, 56, Blue, Ink); p.Fill(10, 53, 20, 53, Shine); p.Fill(26, 50, 34, 50, Shine);
            p.Disc(24, 24, 7, Ink); p.Disc(24, 23, 6, Blue); p.Fill(23, 29, 24, 33, Blue); p.Fill(21, 24, 22, 26, Shine); // a drop: what it holds
            p.Box(40, 12, 47, 22, OakLight, Ink);
        });
        private static Sprite BedSprite(int stage, bool wet) => Art("bed_" + stage + wet, 58, 48, p =>
        {
            p.Box(1, 0, 56, 26, Oak, Ink); p.Fill(2, 9, 55, 9, Ink); p.Fill(2, 7, 55, 8, OakLight); p.Fill(3, 3, 54, 6, Dry); // the basin's window
            p.Box(3, 11, 54, 25, wet ? new Color32(88, 62, 50, 255) : new Color32(180, 146, 104, 255), Ink);
            if (!wet) for (int x = 8; x < 52; x += 9) { p.Fill(x, 14 + x % 4, x + 3, 14 + x % 4, Earth); p.Dot(x + 4, 15 + x % 4, Earth); } // cracks
            Color32 leaf = wet ? new Color32(92, 152, 92, 255) : new Color32(134, 152, 66, 255), dark = wet ? new Color32(62, 114, 74, 255) : new Color32(84, 98, 48, 255);
            for (int i = 0; i < 4; i++)
            {
                int x = 11 + i * 12, y = 18 + i % 2 * 2, tall = stage == 0 ? 5 : stage == 1 ? 10 : 15, bow = wet ? 0 : 2;
                p.Fill(x, y, x + 1, y + tall - bow, dark);
                if (stage == 0) { p.Fill(x - 2, y + 4 - bow, x - 1, y + 5 - bow, leaf); p.Fill(x + 2, y + 4 - bow, x + 3, y + 5 - bow, leaf); continue; }
                p.Disc(x - 2, y + 4 - bow, 3, dark); p.Disc(x + 3, y + 5 - bow, 3, dark); p.Disc(x - 2, y + 5 - bow, 2, leaf); p.Disc(x + 3, y + 6 - bow, 2, leaf);
                if (stage == 1) { p.Disc(x, y + 10 - bow, 3, dark); p.Disc(x, y + 11 - bow, 2, leaf); continue; }
                Color32 petal = new[] { new Color32(226, 108, 122, 255), new Color32(238, 190, 88, 255), new Color32(170, 122, 202, 255) }[i % 3];
                p.Disc(x, y + 17 - bow, 5, Ink); p.Disc(x, y + 17 - bow, 4, petal); p.Disc(x, y + 17 - bow, 1.5f, RoomArt.Cream);
            }
        });
        private static Sprite BarrelSprite(bool mended) => Art("barrel_" + mended, 36, 56, p =>
        {
            p.Box(3, 0, 32, 36, Oak, Ink); p.Fill(4, 1, 9, 35, OakLight); p.Fill(16, 1, 16, 35, Ink); p.Fill(25, 1, 25, 35, Ink);
            p.Fill(3, 7, 32, 9, RoomArt.Steel); p.Fill(3, 26, 32, 28, RoomArt.Steel);
            p.Box(2, 33, 33, 40, OakLight, Ink); p.Fill(5, 35, 30, mended ? 37 : 39, Blue); p.Fill(8, 37, 14, 37, Shine);
            if (!mended) { p.Fill(6, 14, 8, 36, Blue); p.Fill(27, 4, 29, 36, Blue); p.Fill(7, 18, 7, 30, Shine); } // running over
            p.Fill(0, 38, 1, 55, Ink); p.Fill(0, 52, 13, 55, Ink); p.Fill(1, 53, 12, 54, RoomArt.Steel); p.Box(10, 46, 15, 54, RoomArt.Brass, Ink); // the tap
            if (!mended) p.Fill(12, 40, 13, 45, Blue);
            p.Fill(16, 49, 24, 50, Ink); p.Fill(24, mended ? 42 : 46, 24, 50, Ink); p.Disc(24, mended ? 40 : 46, 4, Ink); p.Disc(24, mended ? 40 : 46, 3, new Color32(224, 104, 84, 255));
        });
        private static Sprite BoardSprite => Art("board", 30, 36, p =>
        {
            p.Fill(5, 0, 7, 14, Ink); p.Fill(22, 0, 24, 14, Ink); p.Box(0, 11, 29, 35, OakLight, Ink); p.Box(3, 14, 26, 32, RoomArt.Cream, Ink);
            p.Fill(5, 26, 14, 28, Blue); p.Fill(12, 19, 14, 28, Blue); p.Fill(12, 18, 24, 20, Blue);
            foreach (var (x, y) in new[] { (5, 17), (20, 25) }) { p.Box(x, y, x + 4, y + 4, new Color32(92, 152, 92, 255), Ink); }
        });
    }
}
