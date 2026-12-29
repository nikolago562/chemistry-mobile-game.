using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Hint = ChemistryGame.Workshop.Hint;
using Item = ChemistryGame.Workshop.Item;
using Kind = ChemistryGame.Workshop.Kind;

namespace ChemistryGame
{
    /// <summary>The hub up close: one column of water, and a valve, a destination and its vessel on every line. The empty mount takes the part in the player's hand.</summary>
    public sealed partial class WorkshopTable
    {
        private const float ColumnX = -250, WheelX = -90, LineStep = 112, ColumnHigh = 318;
        private readonly RectTransform[] wheels = new RectTransform[Workshop.MostOutlets];
        private readonly GameObject[] lines = new GameObject[Workshop.MostOutlets];
        private readonly TMP_Text[] lineWords = new TMP_Text[Workshop.MostOutlets];
        private readonly Image[] gauges = new Image[Workshop.MostOutlets], gaugeBacks = new Image[Workshop.MostOutlets];
        private readonly int[] lineNotch = { -1, -1, -1 };
        private readonly float[] lineShift = new float[Workshop.MostOutlets];
        private Image[] lineDrops;
        private Image column, mount, sealRing, leakDrop;
        /// <summary>The joint at the foot of the column, where the seal goes.</summary>
        private static Vector2 SealAt => new Vector2(ColumnX, LineY(0) - ColumnHigh / 2 + 34);
        private static float LineY(int side) => Workshop.ExitRow(side) * LineStep - 12;

        private void BuildHub()
        {
            var feed = Group("შემომავალი"); Tube(feed.transform, -900, ColumnX, LineY(0));
            for (int i = 0; i < lines.Length; i++) { lines[i] = Group("ხაზი " + (i + 1)); Tube(lines[i].transform, ColumnX + 30, 900, LineY(i)); }
            mount = Box("ცარიელი ადგილი", new Vector2(ColumnX + 76, LineY(2)), new Vector2(72, 72), Color.white, MountSprite);
            lineDrops = Boxes(4 * lines.Length + 2, "საით", new Vector2(24, 19), new Color32(160, 226, 246, 255), WorkshopRoom.DropSprite);
            float middle = LineY(0); Box("სვეტი", new Vector2(ColumnX, middle), new Vector2(104, ColumnHigh + 12), Ink); Box("სვეტი", new Vector2(ColumnX, middle), new Vector2(92, ColumnHigh), new Color32(196, 228, 224, 255));
            column = Box("წყალი", new Vector2(ColumnX, middle - ColumnHigh / 2), new Vector2(92, 10), Water); column.rectTransform.pivot = new Vector2(0.5f, 0); Box("ბზინვა", new Vector2(ColumnX - 32, middle), new Vector2(6, ColumnHigh - 40), new Color(1, 1, 1, 0.6f));
            foreach (int end in new[] { -1, 1 }) { Box("სარტყელი", new Vector2(ColumnX, middle + end * (ColumnHigh / 2 - 6)), new Vector2(124, 32), Ink); Box("სარტყელი", new Vector2(ColumnX, middle + end * (ColumnHigh / 2 - 6)), new Vector2(112, 22), RoomArt.Brass); }
            sealRing = Box("შუასადები", SealAt, new Vector2(124, 16), Color.white); leakDrop = Box("ჟონავს", SealAt, new Vector2(15, 19), Color.white, ValveBench.DropSprite);
            for (int i = 0; i < lines.Length; i++)
            {
                int side = i; var at = new Vector2(WheelX, LineY(i)); var parent = lines[i].transform;
                wheels[i] = Box("ონკანი", at, new Vector2(92, 92), Color.white, WheelSprite).rectTransform;
                lineWords[i] = SaltBench.Label("", new Vector2(150, LineY(i) + 42), 24, board); lineWords[i].rectTransform.sizeDelta = new Vector2(370, 34); lineWords[i].alignment = TextAlignmentOptions.Left; lineWords[i].color = RoomArt.Cream;
                gaugeBacks[i] = Box("ჭურჭელი", new Vector2(420, LineY(i) + 42), new Vector2(126, 24), Ink); gauges[i] = Box("რამდენია", new Vector2(361, LineY(i) + 42), new Vector2(10, 14), Water); gauges[i].rectTransform.pivot = new Vector2(0, 0.5f);
                var pad = Box("შეხება", at, new Vector2(132, LineStep), new Color(1, 1, 1, 0.004f)); pad.raycastTarget = true; pad.transform.SetParent(parent, true); // no line, nothing to turn
                pad.gameObject.AddComponent<ValveBench.Slide>().Moved = e =>
                {
                    if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, e.pressEventCamera, out var finger)) return;
                    var d = finger - at; float angle = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
                    if (d.magnitude > 12 && Mathf.Abs(angle) < 165) TurnLine(side, (Mathf.Clamp(angle, -135, 135) + 135) / 270);
                };
            }
        }

        /// <summary>One line's valve; the others keep their setting.</summary>
        public void TurnLine(int side, float to)
        {
            if (!Shop.SetFlow(table, side, to)) return;
            int now = Mathf.RoundToInt(table.flow[side] * 10); if (now == lineNotch[side]) return;
            lineNotch[side] = now; if (Audible) AmbientAudio.Instance?.Ratchet(0.85f + now * 0.04f);
        }

        private void DrawHub(float t)
        {
            inlet.SetActive(false); outlet.SetActive(false); stream.enabled = false; SaltBench.Set(level, 0); foreach (var all in new[] { arrows, sands, heap, steam }) foreach (var one in all) one.enabled = false;
            column.rectTransform.sizeDelta = new Vector2(92, ColumnHigh * Mathf.Clamp01(table.mix.water / table.Capacity)); column.color = table.mix.sand > 0.01f ? new Color32(190, 164, 116, 255) : Water;
            bool springy = Shop.hubSeal == Workshop.Springy; sealRing.color = Shop.hubSeal == 0 ? new Color(0.1f, 0.12f, 0.2f, 0.7f) : (Color)RubberOven.Tone(Shop.hubSeal); sealRing.rectTransform.sizeDelta = new Vector2(Shop.hubSeal == Workshop.Raw ? 140 : 124, Shop.hubSeal == Workshop.Raw ? 8 : 16);
            leakDrop.enabled = Shop.ChamberCalls && !springy && table.mix.water > 1; if (leakDrop.enabled) { float k = Mathf.Repeat(t * 0.8f, 1); leakDrop.rectTransform.anchoredPosition = SealAt + new Vector2(68, -10 - 46 * k * k); }
            bool ready = Shop.Holding == Item.Outlet; mount.enabled = !table.third; mount.color = ready ? Color.white : new Color(1, 1, 1, 0.55f); mount.rectTransform.localScale = Vector3.one * (ready ? Juice.Calm ? 1.15f : 1.1f + 0.08f * Mathf.Sin(t * 5) : 1);
            for (int i = 0; i < lines.Length; i++)
            {
                bool there = i < table.Exits; var pipe = there ? Shop.From(table, i) : null; var to = pipe != null ? Shop.At(pipe.to) : null; float strength = pipe?.strength ?? 0;
                lines[i].SetActive(there); wheels[i].gameObject.SetActive(there); wheels[i].localRotation = Quaternion.Euler(0, 0, 135 - 270 * table.flow[i]);
                gauges[i].enabled = gaugeBacks[i].enabled = to != null; if (to != null) gauges[i].rectTransform.sizeDelta = new Vector2(118 * Mathf.Clamp01(1 - to.Room / (to.Room + to.Inlet.water)), 14);
                if (!Juice.Calm) lineShift[i] += Time.unscaledDeltaTime * Mathf.Lerp(50, 330, strength);
                for (int k = 0; k < 4; k++)
                {
                    var drop = lineDrops[i * 4 + k]; drop.enabled = pipe != null && pipe.flowing; if (!drop.enabled) continue;
                    drop.rectTransform.anchoredPosition = new Vector2(WheelX + 60 + Mathf.Repeat(lineShift[i] + k * 140, 560), LineY(i)); drop.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.6f, 1.5f, strength);
                }
                string text = LineText(i, pipe, to); if (lineWords[i].text != text) lineWords[i].text = text;
            }
            for (int k = 0; k < 2; k++) { var drop = lineDrops[4 * lines.Length + k]; drop.enabled = Shop.To(table) is { flowing: true }; drop.rectTransform.anchoredPosition = new Vector2(ColumnX - 210 + Mathf.Repeat(t * 150 + k * 75, 150), LineY(0)); }
        }

        private string LineText(int side, Workshop.Pipe pipe, Workshop.Table to)
        {
            if (side >= table.Exits) return Shop.Holding == Item.Outlet ? "ნაწილი აქ ჩასვი!" : "მესამე გასასვლელის ადგილი";
            if (pipe == null) return "მილი აკლია";
            string name = WorkshopRoom.Name(to.kind) + ": ";
            if (pipe.path == null) return name + "გზა არ არის";
            if (table.flow[side] <= 0) return name + "დაკეტილია";
            if (to.Room < 0.5f) return name + "სავსეა";
            return name + (!pipe.flowing ? "ელოდება" : pipe.strength < 0.2f ? "სუსტად" : pipe.strength * Workshop.ValveRate <= Workshop.Gentle ? "თანაბრად" : pipe.strength > 1.05f ? "სრული ძალით!" : "ძლიერად");
        }

        private bool DoHub(string what)
        {
            if (what == "gasket")
            {
                if (!Shop.FitSeal()) return false;
                if (Audible) AmbientAudio.Instance?.Seat(); Juice.Bounce(sealRing.transform);
                if (Shop.hubSeal == Workshop.Springy) { Juice.Sparkle(sealRing.rectTransform, 16); if (Audible) AmbientAudio.Instance?.Sparkle(); Say("აღარ ჟონავს!", "შუასადები შეიკუმშა და უკან იწევა. სახელური ბოლომდე გახსენი: ნაკადი უფრო ძლიერია!"); }
                else if (Shop.hubSeal == Workshop.Raw) Say("შუასადები გაიჭყლიტა და ისევ ჟონავს", "უკან ვეღარ გაიწია. სცადე რეზინი, რომელიც ბრუნდება.");
                else Say("შუასადები მაგარია და ისევ ჟონავს", "ღრეჩოს ფორმას ვერ იღებს. სცადე რეზინი, რომელიც იკუმშება.");
                return true;
            }
            if (what != "outlet" || !Shop.Mount(table)) return false;
            if (Audible) AmbientAudio.Instance?.Seat(); Juice.Bounce(wheels[2]); Juice.Sparkle(mount.rectTransform, 14); Say("მესამე გასასვლელი დგას!", "ძველი ხაზები ადგილზე დარჩა. დაფაზე ახალს მილი შეუერთე.");
            return true;
        }

        private void WordsHub()
        {
            var feed = Shop.To(table); int running = Shop.pipes.FindAll(p => p.from == table.id && p.flowing).Count;
            if (feed == null) Show("წყალი ჯერ არსაიდან მოდის", "დაფაზე ავზი ან ფილტრი შემოუერთე.", false);
            else if (running == 0) Show(table.mix.water > 0.5f ? "ხაზები დაკეტილია ან სავსეა" : "სვეტი ცარიელია", table.mix.water > 0.5f ? "სახელური მოატრიალე და გაუშვი." : "წყალი დაიწყებს დენას, როცა ავზში იქნება.", false);
            else if (running > 1 && table.share < 0.95f) Show("წყალი ყველას არ ჰყოფნის", "ღია ხაზები მას იყოფენ. ერთი შეასუსტე და სხვას მეტი შეხვდება.", false);
            else Show(running == 1 ? "ერთი ხაზი მუშაობს" : running == 2 ? "ორი ხაზი ერთად მუშაობს" : "სამივე ხაზი ერთად მუშაობს!", "თითოეულს თავისი ონკანი აქვს: ერთი სუსტად, მეორე ძლიერად.", false);
        }

        private (string id, string words, RectTransform source, RectTransform target) LeadHub()
        {
            if (Shop.Next == Hint.Refit) return Shop.Holding == Item.Gasket ? ("gasket", "შუასადები სვეტის ძირში ჩადე.", null, sealRing.rectTransform) : (null, "შუასადები სწრაფ უჯრაში აირჩიე.", null, null);
            if (Shop.Next != Hint.Mount) return default;
            if (Shop.Holding == Item.Outlet) return ("outlet", "შენი გასასვლელი ცარიელ ადგილზე ჩასვი.", null, mount.rectTransform);
            int at = System.Array.IndexOf(Shop.slots, Item.Outlet); return at >= 0 && slots != null ? (null, "გასასვლელი სწრაფ უჯრაშია. აირჩიე!", slots.Slot(at), null) : (null, "გასასვლელი ჩანთაშია. დარბაზში გახსენი და უჯრაში ჩადე.", null, null);
        }

        // ------------------------------------------------------------ pictures

        /// <summary>The cast outlet with its brass collar.</summary>
        internal static Sprite OutletSprite => DecorArt.Paint("shop_outlet", 34, 26, p =>
        {
            p.Box(6, 7, 33, 18, Plaster, Ink); p.Fill(9, 16, 31, 17, Color.white); p.Box(26, 4, 33, 21, Plaster, Ink); p.Box(0, 3, 8, 22, RoomArt.Brass, Ink); p.Fill(2, 19, 6, 20, PaleCopper); p.Disc(17, 12.5f, 4.5f, Ink); p.Disc(17, 12.5f, 3.2f, Copper);
        });
        internal static Sprite MountSprite => DecorArt.Paint("shop_mount", 30, 30, p => { p.Disc(14.5f, 14.5f, 14.5f, Ink); p.Disc(14.5f, 14.5f, 13, RoomArt.Brass); p.Disc(14.5f, 14.5f, 9, Ink); p.Disc(14.5f, 14.5f, 7.6f, new Color32(26, 54, 62, 255)); foreach (var (x, y) in new[] { (14, 2), (14, 26), (2, 14), (26, 14) }) p.Fill(x, y, x + 1, y + 1, DarkCopper); });

        /// <summary>It stands on the floor by itself. Valve handles lie along an open line and across a shut one; <paramref name="third"/>: 0 an empty mount, 1 shut, 2 open.</summary>
        internal static Sprite HubSprite(int level, bool sandy, bool first, bool second, int third) => DecorArt.Paint($"shop_hub_{level}_{sandy}_{first}_{second}_{third}", 76, 84, p =>
        {
            void Line(int y, bool open) { p.Box(36, y - 4, 72, y + 4, Copper, Ink); p.Fill(37, y + 2, 71, y + 2, PaleCopper); p.Disc(54, y, 7, Ink); p.Disc(54, y, 5.6f, new Color32(214, 92, 72, 255)); if (open) p.Fill(47, y - 1, 61, y + 1, RoomArt.Cream); else p.Fill(53, y - 7, 55, y + 7, RoomArt.Cream); }
            p.Box(3, 26, 24, 34, Copper, Ink); p.Fill(4, 32, 23, 32, PaleCopper);
            Line(30, first); Line(54, second); if (third > 0) Line(6, third == 2); else { p.Disc(43, 9, 6, Ink); p.Disc(43, 9, 4.8f, RoomArt.Brass); p.Disc(43, 9, 2.8f, Ink); }
            p.Box(12, 12, 47, 19, RoomArt.Brass, Ink); p.Fill(13, 17, 46, 17, PaleCopper); p.Box(16, 2, 21, 12, DarkCopper, Ink); p.Box(34, 2, 39, 12, DarkCopper, Ink);
            p.Box(18, 19, 41, 74, new Color32(196, 228, 224, 255), Ink); if (level > 0) p.Fill(19, 20, 40, 20 + level * 8, sandy ? new Color32(190, 164, 116, 255) : new Color32(120, 190, 214, 255)); p.Fill(21, 24, 21, 70, Color.white);
            p.Box(15, 74, 44, 80, RoomArt.Brass, Ink); p.Fill(16, 78, 43, 78, PaleCopper); p.Box(26, 80, 33, 83, DarkCopper, Ink);
        }, LabFixtures.PixelsPerUnit);
    }
}
