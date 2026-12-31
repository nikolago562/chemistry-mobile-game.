using System;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>One small cat: it goes where it is sent, sits when it is there, and sleeps when told to.</summary>
    public sealed class Kitten : MonoBehaviour
    {
        private const float Pixels = LabFixtures.PixelsPerUnit;
        private SpriteRenderer art, shadow;
        private Transform head;
        private Vector2 goal;
        private float speed = 1.6f, stride, still = 1;
        /// <summary>It stands this long before it sits down.</summary>
        private const float SitAfter = 0.6f;
        public bool Sitting => !Moving && !Asleep && still >= SitAfter;
        public int Coat { get; private set; }
        public bool Asleep { get; private set; }
        public bool Moving { get; private set; }
        public Vector2 At => transform.position;

        public static Kitten Create(Transform parent, int coat, Func<string> prompt, Action pat, Func<bool> available)
        {
            var shadow = LaboratoryArt.Draw(parent, "კნუტი", Vector2.zero, ShadowSprite, 4);
            var self = shadow.gameObject.AddComponent<Kitten>(); self.Coat = coat; self.shadow = shadow;
            self.art = LaboratoryArt.Draw(shadow.transform, "ბეწვი", Vector2.zero, Picture(coat, 0), 5);
            self.head = new GameObject("თავი").transform; self.head.SetParent(shadow.transform, false); self.head.localPosition = new Vector3(0, 0.9f - Emotes.Height);
            WorldInteractable.Create(shadow.transform, new Vector2(0, 0.1f), new Vector2(1.6f, 1.4f), 1.2f, prompt, pat, available, Glow.Optional);
            self.goal = self.At; return self;
        }

        /// <summary>The player's own kitten may change with the save.</summary>
        public void Wear(int coat) => Coat = coat;
        public void Feel(EmoteKind kind) => Emotes.Show(head, kind);
        public void Go(Vector2 world, float pace = 1.6f) { goal = world; speed = pace; Asleep = false; }
        public void Place(Vector2 world) { transform.position = goal = world; Asleep = Moving = false; still = SitAfter; }
        public void Sleep() => Asleep = true;
        /// <summary>On its feet for a moment longer.</summary>
        public void Stand() => still = 0;

        private void Update()
        {
            var way = goal - At; Moving = way.magnitude > 0.05f;
            if (Moving)
            {
                transform.position = At + way.normalized * Mathf.Min(way.magnitude, speed * Time.deltaTime);
                still = 0; stride += (3 + speed) * Time.deltaTime; if (Mathf.Abs(way.x) > 0.3f * way.magnitude) art.flipX = way.x < 0;
            }
            else still += Time.deltaTime;
            art.sprite = Picture(Coat, Moving ? 1 + (int)stride % 2 : Asleep ? 3 : Sitting ? 0 : 1);
            // The player's own rooms sort by depth; elsewhere it is in front of the player, or behind.
            var game = LabGame.Instance; bool deep = game.Personal.Inside || WorkshopRoom.Inside || Bedroom.Inside || GlassRoom.Inside;
            art.sortingOrder = deep ? -50 - Mathf.RoundToInt((At.y - game.Personal.RoomOrigin.y) * 10) : At.y < game.player.transform.position.y ? 10 : 5;
            shadow.sortingOrder = art.sortingOrder - 1;
        }

        // ------------------------------------------------------------ art

        private static Sprite ShadowSprite => DecorArt.Paint("kitten_shadow", 18, 5, p => { for (int x = 0; x < 18; x++) for (int y = 0; y < 5; y++) if (Mathf.Pow((x - 8.5f) / 8.5f, 2) + Mathf.Pow((y - 2) / 2.5f, 2) < 1) p.Dot(x, y, new Color32(30, 18, 15, 80)); }, Pixels, new Vector2(0.5f, 0.5f));
        /// <summary>Facing right. Pose 0 sits, 1 and 2 walk, 3 sleeps.</summary>
        public static Sprite Picture(int coat, int pose) => DecorArt.Paint($"kitten_{coat}_{pose}", 24, 20, p =>
        {
            Color32 ink = RoomArt.Ink, white = new Color32(250, 244, 230, 255), pink = new Color32(232, 140, 140, 255), eye = new Color32(38, 32, 34, 255);
            var (fur, dark) = coat switch { 1 => (new Color32(232, 152, 72, 255), new Color32(190, 106, 44, 255)), 2 => (new Color32(152, 160, 172, 255), new Color32(108, 116, 130, 255)), _ => (white, new Color32(92, 76, 72, 255)) };
            void Head(int x, int y, bool open)
            {
                p.Fill(x, y + 7, x + 2, y + 10, ink); p.Fill(x + 8, y + 7, x + 10, y + 10, ink); p.Dot(x, y + 10, default); p.Dot(x + 10, y + 10, default); // ears
                p.Box(x - 1, y, x + 11, y + 8, fur, ink); foreach (int c in new[] { x - 1, x + 11 }) { p.Dot(c, y, default); }
                p.Fill(x + 1, y + 7, x + 1, y + 9, pink); p.Fill(x + 9, y + 7, x + 9, y + 9, pink);
                foreach (int s in new[] { x + 3, x + 5, x + 7 }) p.Fill(s, y + 6, s, y + 7, dark);
                p.Fill(x + 3, y + 1, x + 7, y + 2, white); p.Dot(x + 5, y + 2, pink);
                if (open) { p.Fill(x + 2, y + 3, x + 3, y + 5, eye); p.Fill(x + 7, y + 3, x + 8, y + 5, eye); p.Dot(x + 2, y + 5, Color.white); p.Dot(x + 7, y + 5, Color.white); }
                else { p.Fill(x + 1, y + 4, x + 3, y + 4, eye); p.Fill(x + 7, y + 4, x + 9, y + 4, eye); }
            }
            if (pose == 0)
            {
                p.Box(1, 0, 7, 3, fur, ink); p.Fill(1, 1, 3, 2, dark);                                       // tail around the feet
                p.Box(5, 0, 17, 10, fur, ink); p.Fill(6, 6, 7, 8, dark); p.Fill(11, 1, 15, 7, white); p.Fill(13, 0, 13, 2, ink);
                Head(7, 8, true);
            }
            else if (pose == 3)
            {
                p.Box(1, 0, 20, 7, fur, ink); p.Dot(1, 7, default); p.Dot(1, 0, default); foreach (int s in new[] { 4, 7 }) p.Fill(s, 4, s, 6, dark);
                Head(11, 0, false); p.Box(3, 0, 11, 2, dark, ink);
            }
            else
            {
                int a = pose == 1 ? 0 : 2;
                p.Box(0, 8, 2, 15, dark, ink);                                                               // tail up
                foreach (int x in new[] { 3 + a, 13 - a }) p.Box(x, 0, x + 3, 5, fur, ink);
                p.Box(2, 4, 17, 11, fur, ink); p.Fill(3, 5, 16, 5, white); foreach (int s in new[] { 5, 8 }) p.Fill(s, 8, s, 10, dark);
                Head(12, 6, true);
            }
        }, Pixels);
        /// <summary>A round cushion of loofah; <paramref name="cloth"/> is the ring around it.</summary>
        public static Sprite BedSprite(bool home) => DecorArt.Paint("kitten_bed_" + home, 36, 14, p =>
        {
            Color32 ring = home ? new Color32(74, 132, 138, 255) : new Color32(196, 104, 92, 255), light = home ? new Color32(116, 172, 172, 255) : new Color32(228, 146, 124, 255), soft = new Color32(238, 214, 150, 255), hole = new Color32(206, 172, 104, 255);
            void Oval(float cy, float rx, float ry, Color32 c) { for (int x = 0; x < 36; x++) for (int y = 0; y < 14; y++) if (Mathf.Pow((x - 17.5f) / rx, 2) + Mathf.Pow((y - cy) / ry, 2) <= 1) p.Dot(x, y, c); }
            Oval(6.5f, 17.5f, 6.5f, RoomArt.Ink); Oval(6.5f, 16.5f, 5.5f, ring); Oval(7.5f, 15, 4.5f, light); Oval(7.5f, 12.5f, 3.2f, soft);
            for (int x = 8; x < 28; x += 4) for (int y = 6; y < 10; y += 2) p.Dot(x + y % 4, y, hole);
        }, Pixels);
    }
}
