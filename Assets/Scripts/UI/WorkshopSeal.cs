using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Hint = ChemistryGame.Workshop.Hint;
using Kind = ChemistryGame.Workshop.Kind;

namespace ChemistryGame
{
    /// <summary>Two more close-ups of the workshop: the leak test beside the gas bench, where a cast part is pressed under water, and the switch made from it.</summary>
    public sealed partial class WorkshopTable
    {
        // ------------------------------------------------------------ the leak test

        private static readonly Vector2 JointAt = new Vector2(-20, -40);
        /// <summary>This is the leak test, not the gas bench it belongs to.</summary>
        private bool leak;
        private Image gasket, part, meter;
        private Image[] leaks, turnMarks;
        private RectTransform leakTool;
        private bool pressed;

        private void BuildLeak()
        {
            Box("აბაზანა", new Vector2(-20, -62), new Vector2(520, 250), Ink); Box("აბაზანა", new Vector2(-20, -62), new Vector2(506, 236), new Color32(196, 228, 224, 255)); Box("წყალი", new Vector2(-20, -78), new Vector2(506, 204), new Color32(96, 168, 196, 255));
            var hose = Group("მილი"); Tube(hose.transform, -420, JointAt.x - 96, JointAt.y); meter = Box("გაზის ქილა", new Vector2(-420, -98), new Vector2(110, 160), Color.white, JarSprite);
            part = Box("მილის ნაწილი", JointAt + new Vector2(40, 0), new Vector2(200, 160), Color.white, PartSprite);
            gasket = Box("შუასადები", JointAt + new Vector2(-96, 0), new Vector2(24, 76), Color.white); gasket.rectTransform.pivot = new Vector2(0, 0.5f);
            leaks = Boxes(12, "ბუშტი", Vector2.one * 14, new Color(1, 1, 1, 0.9f), Round);
            turnMarks = Boxes(Workshop.MostTurns, "მოჭერა", new Vector2(34, 18), Color.white);
            for (int i = 0; i < turnMarks.Length; i++) turnMarks[i].rectTransform.anchoredPosition = new Vector2(330, -40 + i * 28);
            SaltBench.Label("მოჭერა", new Vector2(330, -78), 24, board).color = PaleCopper;
        }

        private void DrawLeak(float t)
        {
            inlet.SetActive(false); stream.enabled = false; SaltBench.Set(level, 0); foreach (var all in new[] { sands, heap, steam }) foreach (var one in all) one.enabled = false;
            bool on = Shop.seal != 0; part.color = Shop.fittings > 0 ? Color.white : new Color(1, 1, 1, 0.25f); meter.color = Shop.charged || Shop.jars > 0 ? Color.white : new Color(1, 1, 1, 0.3f);
            gasket.enabled = on; gasket.color = Cloth(Shop.seal); gasket.rectTransform.sizeDelta = new Vector2(30 - 5 * Shop.turns, 76 + (Shop.turns == Workshop.MostTurns ? 26 : 0)); // too tight, and it bulges out
            part.rectTransform.anchoredPosition = JointAt + new Vector2(on ? 3 + gasket.rectTransform.sizeDelta.x : 44, 0); // drawn up against the seal
            for (int i = 0; i < turnMarks.Length; i++) { turnMarks[i].enabled = true; turnMarks[i].color = on && i < Shop.turns ? Copper : new Color32(20, 44, 50, 255); }
            int count = Shop.pressing > 0 && on ? Workshop.Leak(Shop.seal, Shop.turns) * 2 : 0;
            for (int i = 0; i < leaks.Length; i++)
            {
                leaks[i].enabled = i < count; if (i >= count) continue;
                float k = Mathf.Repeat(t * 0.8f + i * 0.29f, 1), side = i % 2 == 0 ? 1 : -1;
                leaks[i].rectTransform.anchoredPosition = JointAt + new Vector2(-84 + side * (8 + i % 3 * 7) + Mathf.Sin(k * 9 + i) * 4, side * 30 + k * (62 - side * 30)); leaks[i].rectTransform.sizeDelta = Vector2.one * (9 + 8 * k);
            }
            if (pressed && !Shop.Pressing && Shop.Tight) { Juice.Sparkle(gasket.rectTransform, 12); if (Audible) AmbientAudio.Instance?.Sparkle(); }
            pressed = Shop.Pressing;
        }

        private bool DoLeak(string what)
        {
            bool done;
            switch (what)
            {
                case "seal2" or "seal4" or "seal5": done = Shop.SetSeal(what[4] - '0'); if (done) { Seat(0.9f); Juice.Bounce(gasket.transform); hold = 0; } break;
                case "tight": done = Shop.Tighten(1); if (done) { Seat(1.2f); hold = 0; } break;
                case "loose": done = Shop.Tighten(-1); if (done) { Seat(0.8f); hold = 0; } break;
                case "press": done = Shop.Press(); if (done) { Splash(); hold = 0; } break;
                case "join": done = Shop.Assemble(); if (done) { Say("გადამრთველი შენია!", "დაფიდან დადგი: ერთი მილი ორ მაგიდას მოემსახურება."); Juice.Sparkle(part.rectTransform, 14); if (Audible) AmbientAudio.Instance?.Sparkle(); } break;
                default: done = false; break;
            }
            return done;
        }

        private void TrayLeak(List<string> now)
        {
            if (Shop.Pressing || !Shop.Seals || Shop.fittings == 0) return;
            if (Shop.Tight) now.Add("join");
            if (Shop.seal != 0 && Shop.pressing <= 0 && (Shop.charged || Shop.jars > 0)) now.Add("press");
            if (Shop.seal != 0) { if (Shop.turns < Workshop.MostTurns) now.Add("tight"); if (Shop.turns > 0) now.Add("loose"); }
            foreach (int what in new[] { Workshop.Wool, Workshop.Loofah, Workshop.Rubber }) if (what != Shop.seal && Shop.Has(what) > 0) now.Add("seal" + what);
        }

        private void PutLeak(string id)
        {
            var (name, sprite) = id switch
            {
                "join" => ("აწყობა", SwitchSprite(0)), "press" => ("გაზის გაშვება", JarSprite), "tight" => ("მოჭერა", WheelSprite), "loose" => ("მოშვება", WheelSprite),
                _ => (ClothName(id[4] - '0'), StripSprite(id[4] - '0', false)),
            };
            Put(id, name, sprite, Color.white);
        }

        private void WordsLeak()
        {
            int out_ = Workshop.Leak(Shop.seal, Shop.turns);
            if (!Shop.Seals) Show("ორივე გადამრთველი აწყობილია", "დაფიდან დადგი და მილები შეუერთე.", false);
            else if (Shop.fittings == 0) Show("მილის ნაწილი აკლია", "ცხელ კუთხეში თაბაშირისგან ჩამოასხი.", false);
            else if (Shop.seal == 0) Show("ნაწილსა და მილს შორის ღრეჩოა", "შუასადები ჩადე. რომელი არ გაუშვებს გაზს?", false);
            else if (Shop.Pressing) Show("უყურე: სად ამოდის ბუშტები?", "ბუშტი იქ ჩნდება, სადაც გაზი გარეთ გამოდის.", false);
            else if (Shop.pressing <= 0) Show(!Shop.charged && Shop.jars == 0 ? "ერთი ქილა გაზი გჭირდება" : "შუასადები ადგილზეა", !Shop.charged && Shop.jars == 0 ? "გაზის მაგიდაზე შეაგროვე. ყველა ცდას ეყოფა." : "მოუჭირე, ან პირდაპირ გაზი გაუშვი.", false);
            else if (out_ == 0) Show("არც ერთი ბუშტი!", "რეზინი დრეკადია: ღრეჩო მთლიანად ამოავსო. ააწყვე!", false);
            else if (Shop.seal != Workshop.Rubber) Show("ბოჭკოებს შორის გაზი გადის", Shop.rubber > 0 ? "რამე მკვრივი და დრეკადი სცადე." : "მკვრივი და დრეკადი მასალა გჭირდება. ნახე, რა იზრდება სათბურში.", true);
            else if (Shop.turns < Workshop.Snug) Show("ნაპირიდან ჟონავს", "რეზინი კარგია, მაგრამ სუსტად ზის. კიდევ მოუჭირე.", true);
            else Show("რეზინი გადმოიბერა", "ზედმეტად მოუჭირე. ცოტა მოუშვი.", true);
        }

        private (string id, string words, RectTransform source, RectTransform target) LeadLeak()
        {
            if (Shop.Pressing || Shop.fittings == 0) return default;
            if (Shop.seal == 0) return Shop.rubber > 0 ? ("seal5", "რეზინი სცადე.", null, gasket.rectTransform) : ("seal2", "ჯერ შალი სცადე: ის უკვე გაქვს.", null, gasket.rectTransform);
            if (Shop.tested == 0 && Shop.pressing <= 0) return ("press", "გაზი გაუშვი და ბუშტებს უყურე.", null, gasket.rectTransform);
            return Shop.Tight ? ("join", "აღარ ჟონავს. ააწყვე!", null, part.rectTransform) : default; // what to change is the player's to find
        }

        // ------------------------------------------------------------ the switch

        private const float WayHigh = 92;
        private RectTransform lever;
        private readonly TMP_Text[] ways = new TMP_Text[2];
        private Image[] running;

        private void BuildSwitch()
        {
            var pipes = Group("მილები"); Tube(pipes.transform, -900, Middle, 0); foreach (int way in new[] { -1, 1 }) Tube(pipes.transform, Middle, 900, way * WayHigh);
            Box("ღერო", new Vector2(Middle, 0), new Vector2(46, 2 * WayHigh + 40), Ink); Box("ღერო", new Vector2(Middle, 0), new Vector2(36, 2 * WayHigh + 30), Plaster);
            running = Boxes(8, "საით", new Vector2(24, 19), new Color32(160, 226, 246, 255), WorkshopRoom.DropSprite);
            Box("კვანძი", new Vector2(Middle, 0), Vector2.one * 124, Ink, Round); Box("კვანძი", new Vector2(Middle, 0), Vector2.one * 110, Plaster, Round);
            lever = Box("სახელური", new Vector2(Middle, 0), new Vector2(26, 116), Copper).rectTransform; lever.pivot = new Vector2(0.5f, 0); Box("ღერძი", new Vector2(Middle, 0), Vector2.one * 34, DarkCopper, Round);
            var touch = Box("შეხება", new Vector2(Middle, 0), Vector2.one * 210, new Color(1, 1, 1, 0.004f)); touch.raycastTarget = true; touch.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("flip"));
            for (int i = 0; i < 2; i++) { ways[i] = SaltBench.Label("", new Vector2(250, (i == 0 ? -1 : 1) * WayHigh + 44), 26, board); ways[i].rectTransform.sizeDelta = new Vector2(360, 36); }
        }

        private void DrawSwitch(float t)
        {
            inlet.SetActive(false); outlet.SetActive(false); stream.enabled = false; SaltBench.Set(level, 0); foreach (var all in new[] { arrows, sands, heap }) foreach (var one in all) one.enabled = false;
            float to = table.shape == 0 ? -140 : -40; lever.localRotation = Quaternion.Euler(0, 0, Juice.Calm ? to : Mathf.LerpAngle(lever.localEulerAngles.z, to, Time.unscaledDeltaTime * 14));
            var now = Shop.From(table, table.shape); bool runs = now != null && now.flowing, comes = Shop.To(table) is { flowing: true };
            for (int i = 0; i < running.Length; i++)
            {
                bool first = i < 4; running[i].enabled = first ? comes : runs; float k = Mathf.Repeat(t * 180 + i % 4 * 130, 520);
                running[i].rectTransform.anchoredPosition = first ? new Vector2(Middle - 580 + k, 0) : new Vector2(Middle + 60 + k, table.shape == 0 ? -WayHigh : WayHigh);
            }
            for (int i = 0; i < 2; i++)
            {
                string text = Shop.From(table, i) is Workshop.Pipe pipe ? "→ " + WorkshopRoom.Name(Shop.At(pipe.to).kind) : "მილი აკლია"; if (ways[i].text != text) ways[i].text = text;
                ways[i].color = i == table.shape ? RoomArt.Cream : new Color(1, 1, 1, 0.45f);
            }
        }

        private void WordsSwitch()
        {
            bool here = Shop.From(table, table.shape) != null;
            if (Shop.To(table) == null) Show("ჯერ არაფერი შემოდის", "დაფაზე მილი შემოუერთე.", false);
            else if (!here) Show("ამ მხარეს მილი აკლია", "დაფაზე შეაერთე, ან გადართე.", true);
            else Show("ახლა აქეთ მიდის: " + WorkshopRoom.Name(Shop.At(Shop.From(table, table.shape).to).kind), "შეეხე და სითხე მეორე მხარეს წავა.", false);
        }

        // ------------------------------------------------------------ pictures

        /// <summary>A plaster pipe part with one way in and two ways out.</summary>
        private static Sprite PartSprite => DecorArt.Paint("shop_part", 40, 32, p =>
        {
            p.Box(0, 11, 20, 20, Plaster, Ink); p.Box(16, 2, 24, 29, Plaster, Ink); p.Box(22, 2, 39, 9, Plaster, Ink); p.Box(22, 22, 39, 29, Plaster, Ink);
            p.Fill(17, 12, 22, 19, Plaster); p.Fill(20, 3, 23, 8, Plaster); p.Fill(20, 23, 23, 28, Plaster); p.Fill(2, 18, 15, 18, Color.white); p.Fill(26, 27, 37, 27, Color.white); p.Fill(26, 7, 37, 7, Color.white);
        });
        /// <summary>The same part, small enough for a shelf.</summary>
        internal static Sprite PartSmall => DecorArt.Paint("shop_part_small", 20, 18, p => { p.Box(0, 6, 9, 11, Plaster, Ink); p.Box(7, 0, 12, 17, Plaster, Ink); p.Box(10, 0, 19, 5, Plaster, Ink); p.Box(10, 12, 19, 17, Plaster, Ink); }, LabFixtures.PixelsPerUnit);
        internal static Sprite SwitchSprite(int side) => DecorArt.Paint("shop_switch_" + side, 46, 36, p =>
        {
            p.Box(0, 11, 22, 19, Copper, Ink); p.Box(20, 1, 28, 30, Plaster, Ink); p.Box(26, 1, 45, 8, Copper, Ink); p.Box(26, 23, 45, 30, Copper, Ink);
            p.Disc(23.5f, 15.5f, 8, Ink); p.Disc(23.5f, 15.5f, 7, Plaster); for (int i = 0; i < 13; i++) p.Fill(23 + i, 15 + (side == 0 ? -i : i) * 2 / 3, 25 + i, 17 + (side == 0 ? -i : i) * 2 / 3, i > 9 ? DarkCopper : Copper);
        }, LabFixtures.PixelsPerUnit);
        /// <summary>A piece of what was grown, for the shelf and the crop cards.</summary>
        internal static Sprite CropSprite(int what) => DecorArt.Paint("shop_crop_" + what, 26, 26, p =>
        {
            Color32 leaf = new Color32(79, 139, 89, 255);
            if (what == Workshop.Loofah)
            {
                p.Disc(13, 8, 7.5f, Ink); p.Disc(13, 16, 7.5f, Ink); p.Disc(13, 8, 6.5f, Cloth(what)); p.Disc(13, 16, 6.5f, Cloth(what)); p.Box(12, 22, 14, 25, leaf, Ink);
                for (int y = 4; y < 21; y += 4) for (int x = 9; x < 18; x += 4) p.Fill(x + y / 4 % 2, y, x + 1 + y / 4 % 2, y + 1, new Color32(150, 128, 70, 255));
                return;
            }
            p.Fill(12, 8, 13, 18, leaf); foreach (int x in new[] { 3, 15 }) p.Box(x, 8, x + 7, 11, leaf, Ink); p.Disc(12.5f, 20, 5.5f, Ink); p.Disc(12.5f, 20, 4.5f, new Color32(244, 204, 82, 255));
            p.Box(9, 0, 16, 8, Cloth(what), Ink);
        }, LabFixtures.PixelsPerUnit);
    }
}
