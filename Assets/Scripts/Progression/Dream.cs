using System;
using System.Collections.Generic;
using UnityEngine;
using Recipe = ChemistryGame.GlassTable.Recipe;

namespace ChemistryGame
{
    /// <summary>
    /// Phase 9.6: a dream inside something made that day. Sleepy molecules drift about; each one that is touched wakes and goes where the
    /// reaction takes it, and those nobody touches find the way alone, so a dream always ends. The rules only; <see cref="DreamScreen"/> shows it.
    /// </summary>
    public sealed class Dream
    {
        public enum Kind { Water, Sodium, Chloride, Carbon, Carbonate, Acid, Base, Calcium, Chalk, Purple, Pink, Blue, CopperIon, Copper, Sulfate, Zinc, ZincIon, Electron, Hydrogen, Oxygen, Peroxide, Acetate, Fat, Tail, Glycerol, Soda }
        /// <summary>What each is made of, and its charge: a dream may be silly, but nothing in it appears or is lost.</summary>
        public static (string Atoms, int Charge) Made(Kind kind) => kind switch
        {
            Kind.Water => ("HHO", 0), Kind.Sodium => ("N", 1), Kind.Chloride => ("L", -1), Kind.Carbon => ("COO", 0), Kind.Carbonate => ("COOO", -2), Kind.Acid => ("H", 1), Kind.Base => ("HO", -1), Kind.Calcium => ("A", 2), Kind.Chalk => ("ACOOO", 0),
            Kind.Purple => ("DH", 0), Kind.Pink => ("DHH", 1), Kind.Blue => ("D", -1), Kind.CopperIon => ("U", 2), Kind.Copper => ("U", 0), Kind.Sulfate => ("OOOOS", -2), Kind.Zinc => ("Z", 0), Kind.ZincIon => ("Z", 2), Kind.Electron => ("", -1),
            Kind.Hydrogen => ("HH", 0), Kind.Oxygen => ("OO", 0), Kind.Peroxide => ("HHOO", 0),
            // K: a long oily tail with its end, G: what three of them hang on.
            Kind.Fat => ("GK", 0), Kind.Tail => ("KO", -1), Kind.Glycerol => ("GH", 0), Kind.Soda => ("CHOOO", -1), _ => ("CCHHHOO", -1),
        };

        public enum Stage { Asleep, Meeting, Going, Home }
        public sealed class Mote
        {
            public Kind Kind; public Vector2 At, Rest; public Stage Stage; public bool Fixed;
            internal Vector2 from, to, via; internal bool bent; internal float t, length, phase;
            /// <summary>Scenery that only drifts.</summary>
            public bool Idle;
        }
        public sealed class Piece
        {
            public readonly List<Mote> Motes = new List<Mote>(); public bool Gone;
            internal (Kind Kind, Vector2 Home, Vector2? Via)[] To;
        }

        /// <summary>Half of the space everything happens in.</summary>
        public static readonly Vector2 Half = new Vector2(470, 200);
        public const float Reach = 74, Patience = 2.4f, Longest = 17;

        public readonly Recipe Recipe;
        public readonly List<Mote> Motes = new List<Mote>();
        public readonly List<Piece> Pieces = new List<Piece>();
        /// <summary>Those that came home since the last look, for sounds and sparks.</summary>
        public readonly List<Mote> News = new List<Mote>();
        public float Age { get; private set; }
        public int Touched { get; private set; }
        private readonly System.Random random; private float next = Patience, pace; private bool chain;

        public int Woken { get { int n = 0; foreach (var p in Pieces) if (p.Gone) n++; return n; } }
        /// <summary>How much of it has happened, 0 to 1.</summary>
        public float Part { get { int home = 0, all = 0; foreach (var p in Pieces) { all++; if (p.Gone && p.Motes.TrueForAll(m => m.Stage == Stage.Home)) home++; } return all == 0 ? 1 : home / (float)all; } }
        public bool Done => Part >= 1;

        public Dream(Recipe recipe, int seed = 0) { Recipe = recipe; random = new System.Random(seed * 31 + (int)recipe); Build(); pace = 8.5f / Mathf.Max(1, Pieces.Count); }

        // ------------------------------------------------------------ every moment

        public void Step(float dt)
        {
            Age += dt; if ((next -= dt) <= 0) { var late = Pieces.Find(p => !p.Gone); if (late != null) Wake(late); next = chain && Woken > 1 ? 0.22f : pace; }
            foreach (var piece in Pieces)
            {
                if (!piece.Gone) continue; bool met = true; foreach (var m in piece.Motes) if (m.Stage == Stage.Meeting) met &= Fly(m, dt);
                if (met && piece.Motes.Exists(m => m.Stage == Stage.Meeting)) Turn(piece); foreach (var m in piece.Motes) if (m.Stage == Stage.Going && Fly(m, dt)) { m.Stage = Stage.Home; m.Rest = m.At = m.to; News.Add(m); }
            }
            foreach (var m in Motes) if (m.Stage is Stage.Asleep or Stage.Home) { float wide = m.Fixed ? 0 : m.Stage == Stage.Home ? 2.5f : 17; m.At = m.Rest + new Vector2(Mathf.Sin(Age * 0.9f + m.phase), Mathf.Sin(Age * 1.27f + m.phase * 1.7f)) * wide; }
        }

        private static bool Fly(Mote m, float dt)
        {
            m.t = Mathf.Min(1, m.t + dt / m.length); float k = m.t * m.t * (3 - 2 * m.t);
            m.At = m.bent ? (1 - k) * (1 - k) * m.from + 2 * k * (1 - k) * m.via + k * k * m.to : Vector2.Lerp(m.from, m.to, k) + new Vector2(0, Mathf.Sin(k * Mathf.PI) * 14); return m.t >= 1;
        }
        private static void Send(Mote m, Stage stage, Vector2 to, Vector2? via, float speed)
        {
            m.Stage = stage; m.from = m.At; m.to = to; m.t = 0; m.bent = via != null; if (via is Vector2 over) m.via = over * 2 - (m.from + to) / 2; // the curve touches the point
            m.length = Mathf.Clamp((m.bent ? Vector2.Distance(m.from, via.Value) + Vector2.Distance(via.Value, to) : Vector2.Distance(m.from, to)) / speed, 0.3f, 1.5f);
        }

        /// <summary>A finger on the dream: the nearest sleeper under it wakes.</summary>
        public Piece Touch(Vector2 at)
        {
            Piece best = null; float near = Reach; foreach (var p in Pieces) if (!p.Gone) foreach (var m in p.Motes) { float d = Vector2.Distance(m.At, at); if (d < near) { near = d; best = p; } }
            if (best == null) return null; Touched++; Wake(best); next = chain ? 0.3f : Mathf.Max(next, 1.6f); return best;
        }

        private void Wake(Piece p)
        {
            p.Gone = true; if (p.Motes.Count == 1) { if (p.Motes[0].Kind == p.To[0].Kind && p.To.Length == 1) Send(p.Motes[0], Stage.Going, p.To[0].Home, p.To[0].Via, 330); else Turn(p); return; }
            var meet = p.Motes[0].At; for (int i = 0; i < p.Motes.Count; i++) Send(p.Motes[i], Stage.Meeting, meet + (i == 0 ? Vector2.zero : new Vector2(i % 2 == 0 ? -22 : 22, 6)), null, 420);
        }

        /// <summary>What met becomes something else, there and then.</summary>
        private void Turn(Piece p)
        {
            var at = p.Motes[0].At; foreach (var old in p.Motes) Motes.Remove(old); p.Motes.Clear();
            for (int i = 0; i < p.To.Length; i++) { var m = Add(p.To[i].Kind, at + new Vector2((i - (p.To.Length - 1) / 2f) * 26, 0)); p.Motes.Add(m); Send(m, Stage.Going, p.To[i].Home, p.To[i].Via, 300); }
        }

        // ------------------------------------------------------------ the twenty dreams

        private Mote Add(Kind kind, Vector2 at, bool still = false) { var m = new Mote { Kind = kind, At = at, Rest = at, Fixed = still, phase = (float)random.NextDouble() * 6.28f }; Motes.Add(m); return m; }
        private void Idle(Kind kind, params Vector2[] spots) { foreach (var at in spots) Add(kind, at).Idle = true; }
        private void Will((Kind, Vector2, bool)[] from, params (Kind, Vector2, Vector2?)[] to)
        {
            var p = new Piece { To = to }; foreach (var (kind, at, still) in from) p.Motes.Add(Add(kind, at, still)); Pieces.Add(p);
        }
        private static (Kind, Vector2, bool) Free(Kind kind, Vector2 at) => (kind, at, false);
        private static (Kind, Vector2, bool) Still(Kind kind, Vector2 at) => (kind, at, true);
        private static (Kind, Vector2, Vector2?) Go(Kind kind, Vector2 to) => (kind, to, null);

        /// <summary>Places that keep clear of each other: a loose grid with every spot pushed a little.</summary>
        private Vector2[] Scatter(int count, float left, float right, float low, float high)
        {
            float wide = right - left, tall = high - low; int across = Mathf.Max(1, Mathf.RoundToInt(Mathf.Sqrt(count * wide / tall))), rows = Mathf.CeilToInt(count / (float)across); while (across * rows < count) across++;
            var cells = new List<int>(); for (int i = 0; i < across * rows; i++) cells.Add(i); var spots = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                int k = random.Next(cells.Count), c = cells[k]; cells.RemoveAt(k); float push() => ((float)random.NextDouble() - 0.5f) * 0.3f;
                spots[i] = new Vector2(left + (c % across + 0.5f + push()) * wide / across, low + (c / across + 0.5f + push()) * tall / rows);
            }
            return spots;
        }
        private static Vector2[] Grid(int across, int rows, Vector2 first, Vector2 right, Vector2 up) { var all = new Vector2[across * rows]; for (int i = 0; i < all.Length; i++) all[i] = first + right * (i % across) + up * (i / across); return all; }

        private void Build()
        {
            switch (Recipe)
            {
                case Recipe.PureWater: // water flies up and over, salt cannot follow
                {
                    var from = Scatter(12, -460, -60, -190, 30); var salt = Scatter(6, -440, -80, -180, 0); Idle(Kind.Sodium, salt[0], salt[1], salt[2]); Idle(Kind.Chloride, salt[3], salt[4], salt[5]);
                    for (int i = 0; i < 12; i++) { int row = i < 3 ? 0 : i < 7 ? 1 : i < 10 ? 2 : i < 11 ? 3 : 4; int n = new[] { 3, 4, 3, 1, 1 }[row], k = i - new[] { 0, 3, 7, 10, 11 }[row]; Will(new[] { Free(Kind.Water, from[i]) }, (Kind.Water, new Vector2(300 + (k - (n - 1) / 2f) * 56, -130 + row * 50), new Vector2(120, 190))); }
                    break;
                }
                case Recipe.Crystals:
                {
                    var from = Scatter(20, -460, -40, -190, 190); var to = Grid(5, 4, new Vector2(120, -80), new Vector2(45, 0), new Vector2(0, 45)); for (int i = 0; i < 20; i++) { var kind = (i % 5 + i / 5) % 2 == 0 ? Kind.Chloride : Kind.Sodium; Will(new[] { Free(kind, from[i]) }, Go(kind, to[i])); }
                    break;
                }
                case Recipe.Gas: // it runs down and along the floor to the candle
                {
                    var from = Scatter(9, -450, -130, -60, 180); var wet = Scatter(9, -450, -150, -180, -90); var low = Grid(5, 2, new Vector2(20, -178), new Vector2(88, 0), new Vector2(20, 62)); for (int i = 0; i < 9; i++) Will(new[] { Free(Kind.Carbonate, from[i]), Free(Kind.Acid, from[i] + new Vector2(44, 24)), Free(Kind.Acid, from[i] + new Vector2(-40, 30)) }, Go(Kind.Carbon, low[i]), Go(Kind.Water, wet[i]));
                    break;
                }
                case Recipe.Fizz:
                {
                    Idle(Kind.Water, Scatter(12, -460, 460, -190, 40)); var from = Scatter(12, -440, 440, -190, 20); for (int i = 0; i < 12; i++) { var bubble = new Vector2(-280 + i % 3 * 280, 125 + i % 3 % 2 * 18); int k = i / 3; Will(new[] { Free(Kind.Carbon, from[i]) }, Go(Kind.Carbon, bubble + new Vector2(k % 2 == 0 ? -34 : 34, k < 2 ? -24 : 24))); }
                    break;
                }
                case Recipe.Purple:
                {
                    Idle(Kind.Water, Scatter(9, -120, 460, -180, 180)); var leaf = Grid(3, 4, new Vector2(-400, -95), new Vector2(64, 0), new Vector2(10, 60)); var to = Scatter(12, -130, 460, -185, 185); for (int i = 0; i < 12; i++) Will(new[] { Free(Kind.Purple, leaf[i]) }, Go(Kind.Purple, to[i]));
                    break;
                }
                case Recipe.Pink:
                {
                    var dye = Grid(5, 2, new Vector2(-330, -110), new Vector2(150, 0), new Vector2(60, 120)); var acid = Scatter(10, -440, 440, 90, 190); for (int i = 0; i < 10; i++) Will(new[] { Free(Kind.Purple, dye[i]), Free(Kind.Acid, acid[i]) }, Go(Kind.Pink, dye[i]));
                    break;
                }
                case Recipe.Blue:
                {
                    var dye = Grid(5, 2, new Vector2(-330, -110), new Vector2(150, 0), new Vector2(60, 120)); var soda = Scatter(10, -440, 440, 90, 190); for (int i = 0; i < 10; i++) Will(new[] { Free(Kind.Purple, dye[i]), Free(Kind.Base, soda[i]) }, Go(Kind.Blue, dye[i]), Go(Kind.Water, soda[i]));
                    break;
                }
                case Recipe.White: // snow
                {
                    var from = Scatter(12, -460, 460, 0, 190); var heap = new List<Vector2>(); foreach (var (n, y) in new[] { (6, -178f), (4, -126f), (2, -74f) }) for (int k = 0; k < n; k++) heap.Add(new Vector2((k - (n - 1) / 2f) * 84, y)); for (int i = 0; i < 12; i++) Will(new[] { Free(Kind.Calcium, from[i]), Free(Kind.Carbonate, from[i] + new Vector2(i % 2 == 0 ? 62 : -62, -34)) }, Go(Kind.Chalk, heap[i]));
                    break;
                }
                case Recipe.Vitriol: // a slanted crystal
                {
                    var from = Scatter(12, -460, -60, -190, 190); var to = Grid(4, 3, new Vector2(-6, -140), new Vector2(100, 0), new Vector2(38, 104)); for (int i = 0; i < 12; i++) Will(new[] { Free(Kind.CopperIon, from[i]), Free(Kind.Sulfate, from[i] + new Vector2(58, 22)) }, Go(Kind.CopperIon, to[i]), Go(Kind.Sulfate, to[i] + new Vector2(62, 46)));
                    break;
                }
                case Recipe.Tower: // salt makes the lower water heavy
                {
                    Idle(Kind.Pink, Grid(5, 1, new Vector2(-360, 105), new Vector2(180, 0), Vector2.zero)); Idle(Kind.Blue, Grid(5, 1, new Vector2(-360, -100), new Vector2(180, 0), Vector2.zero)); var from = Scatter(12, -450, 450, 50, 190); var to = Grid(6, 2, new Vector2(-430, -165), new Vector2(172, 0), new Vector2(0, 125)); for (int i = 0; i < 12; i++) { var kind = (i + i / 6) % 2 == 0 ? Kind.Sodium : Kind.Chloride; Will(new[] { Free(kind, from[i]) }, Go(kind, to[i])); }
                    break;
                }
                case Recipe.Metal: // one metal leaves, the other takes its place
                {
                    var plate = Grid(2, 5, new Vector2(260, -160), new Vector2(66, 0), new Vector2(0, 68)); var from = Scatter(10, -450, 130, -180, 180); var away = Scatter(10, -460, 150, -190, 190); for (int i = 0; i < 10; i++) Will(new[] { Still(Kind.Zinc, plate[i]), Free(Kind.CopperIon, from[i]) }, Go(Kind.Copper, plate[i]), Go(Kind.ZincIon, away[i]));
                    break;
                }
                case Recipe.Cell: // through the lamp and round
                {
                    Idle(Kind.Sodium, Scatter(4, -200, 200, -180, -60)); Idle(Kind.Chloride, Scatter(4, -200, 200, -180, -60)); var from = Grid(3, 4, new Vector2(-410, -150), new Vector2(50, 0), new Vector2(0, 56)); var to = Grid(3, 4, new Vector2(310, -150), new Vector2(50, 0), new Vector2(0, 56)); for (int i = 0; i < 12; i++) Will(new[] { Free(Kind.Electron, from[11 - i]) }, (Kind.Electron, to[i], new Vector2(0, 150)));
                    break;
                }
                case Recipe.Key: // two small sparks for every copper
                {
                    Idle(Kind.Sulfate, Scatter(5, -460, -130, -180, 180)); var from = Scatter(12, -460, -90, -190, 190); var to = new List<Vector2>(); for (int k = 0; k < 6; k++) to.Add(new Vector2(70, 10) + new Vector2(Mathf.Cos(k * Mathf.PI / 3), Mathf.Sin(k * Mathf.PI / 3)) * 66); for (int k = 0; k < 4; k++) to.Add(new Vector2(190 + k * 58, 10)); to.Add(new Vector2(306, -48)); to.Add(new Vector2(364, -48));
                    for (int i = 0; i < 12; i++) Will(new[] { Free(Kind.CopperIon, from[i]), Still(Kind.Electron, to[i] + new Vector2(-10, 0)), Still(Kind.Electron, to[i] + new Vector2(12, 4)) }, Go(Kind.Copper, to[i]));
                    break;
                }
                case Recipe.Hydrogen: // twice as much of the one as of the other
                {
                    var from = Scatter(6, -360, 360, -180, -20); var light = Grid(6, 2, new Vector2(-440, 80), new Vector2(64, 0), new Vector2(0, 74)); var heavy = Grid(3, 2, new Vector2(190, 80), new Vector2(92, 0), new Vector2(0, 74)); for (int i = 0; i < 6; i++) Will(new[] { Free(Kind.Water, from[i]), Free(Kind.Water, from[i] + new Vector2(60, 34)) }, Go(Kind.Hydrogen, light[i * 2]), Go(Kind.Hydrogen, light[i * 2 + 1]), Go(Kind.Oxygen, heavy[i]));
                    break;
                }
                case Recipe.Oxygen:
                {
                    var from = Scatter(6, -440, 60, -170, 110); var wet = Scatter(12, -460, 120, -190, 60); var up = Grid(3, 2, new Vector2(250, 60), new Vector2(86, 0), new Vector2(0, 76)); for (int i = 0; i < 6; i++) Will(new[] { Free(Kind.Peroxide, from[i]), Free(Kind.Peroxide, from[i] + new Vector2(70, 36)) }, Go(Kind.Oxygen, up[i]), Go(Kind.Water, wet[i * 2]), Go(Kind.Water, wet[i * 2 + 1]));
                    break;
                }
                case Recipe.Soap: // the lye cuts an oily tail loose, and the tails stand in rows
                {
                    Idle(Kind.Sodium, Scatter(5, -40, 460, -180, 180)); var from = Scatter(10, -440, -60, -150, 180); var rows = Grid(5, 2, new Vector2(70, -70), new Vector2(92, 0), new Vector2(0, 130)); var rest = Scatter(10, -450, -60, -190, -60); for (int i = 0; i < 10; i++) Will(new[] { Free(Kind.Fat, from[i]), Free(Kind.Base, from[i] + new Vector2(30, 52)) }, Go(Kind.Tail, rows[i]), Go(Kind.Glycerol, rest[i]));
                    break;
                }
                case Recipe.Bubbles: // tails hold hands round a bubble
                {
                    Idle(Kind.Water, Scatter(8, -460, 460, -190, -110)); var from = Scatter(14, -450, 450, -190, 190); for (int i = 0; i < 14; i++) { float turn = i * Mathf.PI * 2 / 14; Will(new[] { Free(Kind.Tail, from[i]) }, Go(Kind.Tail, new Vector2(Mathf.Cos(turn) * 210, 20 + Mathf.Sin(turn) * 165))); }
                    break;
                }
                case Recipe.Bomb: // what slept side by side meets in the water and flies up as gas
                {
                    var from = Scatter(10, -380, 380, -180, -40); var up = Grid(5, 2, new Vector2(-370, 90), new Vector2(178, 0), new Vector2(40, 76)); var wet = Scatter(10, -450, 450, -195, -90); for (int i = 0; i < 10; i++) Will(new[] { Free(Kind.Soda, from[i]), Free(Kind.Acid, from[i] + new Vector2(46, 26)) }, Go(Kind.Carbon, up[i]), Go(Kind.Water, wet[i]));
                    break;
                }
                case Recipe.Stick: // plaster takes water by the hand and nobody moves any more
                {
                    Idle(Kind.Purple, Scatter(5, -460, 460, 60, 190)); var from = Scatter(8, -450, 400, -150, 170); var wall = Grid(4, 2, new Vector2(-250, -150), new Vector2(150, 0), new Vector2(38, 108)); for (int i = 0; i < 8; i++) Will(new[] { Free(Kind.Calcium, from[i]), Free(Kind.Sulfate, from[i] + new Vector2(54, 20)), Free(Kind.Water, from[i] + new Vector2(0, -44)) }, Go(Kind.Calcium, wall[i]), Go(Kind.Sulfate, wall[i] + new Vector2(66, 4)), Go(Kind.Water, wall[i] + new Vector2(34, 46)));
                    break;
                }
                default: // hot ice: the first one wakes all the others, in needles from the middle
                {
                    chain = true; var from = Scatter(14, -460, 460, -190, 190); for (int i = 0; i < 14; i++) { float turn = i % 7 * Mathf.PI * 2 / 7 + 0.3f, far = 70 + i / 7 * 92; var out_ = new Vector2(Mathf.Cos(turn) * 1.25f, Mathf.Sin(turn) * 0.95f); Will(new[] { Free(Kind.Sodium, from[i]), Free(Kind.Acetate, from[i] + new Vector2(52, 18)) }, Go(Kind.Sodium, out_ * far), Go(Kind.Acetate, out_ * (far + 42))); }
                    break;
                }
            }
        }

        // ------------------------------------------------------------ words

        /// <summary>The one line a dream leaves behind: what was seen, never a lesson.</summary>
        public static string Words(Recipe recipe) => recipe switch
        {
            Recipe.PureWater => "წყალი აფრინდა, მარილი კი ვერ გაჰყვა.", Recipe.Crystals => "ერთი მწვანე, ერთი იისფერი... ასე იზრდება კუბი.", Recipe.Gas => "აირი მძიმეა: ძირს ჩამოცურდა და სანთელი დააძინა.", Recipe.Fizz => "აირი წყალში იმალებოდა. მერე ბუშტებად შეიკრიბა!",
            Recipe.Purple => "ფერი ფოთოლში ცხოვრობდა. თბილმა წყალმა გამოუშვა.", Recipe.Pink => "ერთი პაწაწინა სტუმარი და იისფერი გავარდისფრდა.", Recipe.Blue => "სტუმარი წავიდა და იისფერი გალურჯდა.", Recipe.White => "ორი ერთმანეთს შეხვდა და თოვლივით ჩამოთოვა.",
            Recipe.Vitriol => "ლურჯი და ყვითელი წყვილ-წყვილად დადგნენ, ოდნავ ირიბად.", Recipe.Tower => "მარილი ქვემოთ ჩაჯდა. მძიმე წყალი ზემოთ ვეღარ ავა.", Recipe.Metal => "თუთია წყალში წავიდა, სპილენძი კი მის ადგილას დაჯდა.", Recipe.Cell => "პაწაწინა ნაპერწკლებმა სადენში გაირბინეს და ნათურა აანთეს.",
            Recipe.Key => "სპილენძმა გასაღები პერანგივით შემოსა.", Recipe.Hydrogen => "წყალი გაიყო: ორი წყალბადი და ერთი ჟანგბადი.", Recipe.Oxygen => "ზედმეტი ჟანგბადი გაფრინდა და სანთელი გააღვიძა.", Recipe.HotIce => "ერთი გაიღვიძა და ყველა დალაგდა. რა თბილა!",
            Recipe.Soap => "გრძელკუდები ზეთს გამოეყვნენ და მწკრივში დადგნენ.", Recipe.Bubbles => "ყველამ ხელი ჩაჰკიდა და შუაში ბუშტი გაჩნდა.", Recipe.Bomb => "მშრალად ეძინათ. წყალმა გააღვიძა და აფრინდნენ!", Recipe.Stick => "წყალი კედელში ჩადგა და აღარ განძრეულა.", _ => "",
        };
        /// <summary>Who came by at night and for what.</summary>
        public static string Buyer(Recipe recipe) => recipe switch
        {
            Recipe.PureWater => "მეთევზემ აკვარიუმისთვის სუფთა წყალი წაიღო.", Recipe.Crystals => "მცხობელმა პურისთვის მარილი იყიდა.", Recipe.Gas => "ლიმონათის ოსტატმა აირის ქილა წაიღო.", Recipe.Fizz => "ღამის დარაჯს გაზიანი წყალი მოუნდა.",
            Recipe.Purple => "მკერავმა იისფერით ძაფი შეღება.", Recipe.Pink => "ფოსტალიონმა ვარდისფერი მელანი იყიდა.", Recipe.Blue => "პოეტმა ლურჯი მელანი წაიღო.", Recipe.White => "მხატვარმა მთვარე თეთრი საღებავით დახატა.",
            Recipe.Vitriol => "მუზეუმმა ლურჯი კრისტალი იყიდა.", Recipe.Tower => "კაფემ ფერადი კოშკი ვიტრინაში დადგა.", Recipe.Metal => "მეზარემ სპილენძი წაიღო.", Recipe.Cell => "მეთევზემ ფარნისთვის ბატარეა იყიდა.",
            Recipe.Key => "ციხე-სიმაგრის დარაჯმა გასაღები იყიდა.", Recipe.Hydrogen => "ასტრონომმა ბურთი ვარსკვლავებთან გაუშვა.", Recipe.Oxygen => "მყვინთავმა ჟანგბადი წაიღო.", Recipe.HotIce => "ღამის ავტობუსის მძღოლმა ხელები გაითბო.",
            Recipe.Soap => "მეპურემ ცომიანი ხელებისთვის საპონი იყიდა.", Recipe.Bubbles => "ჯამბაზმა მთელი ქუჩა ბუშტებით აავსო.", Recipe.Bomb => "დაღლილმა მეზღვაურმა აბაზანა ააშუშხუნა.", Recipe.Stick => "ვიღაცამ ტროტუარზე იისფერი კატა დახატა.", _ => "",
        };
    }
}
