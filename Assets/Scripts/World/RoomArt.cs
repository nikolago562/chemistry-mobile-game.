using System.Collections.Generic;
using UnityEngine;

namespace ChemistryGame
{
    /// <summary>Shared 24 PPU architecture and fixtures for the chemistry academy.</summary>
    public static class RoomArt
    {
        private static Color32 C(byte r, byte g, byte b, byte a = 255) => new Color32(r, g, b, a);
        // Structure and furniture share a quiet palette. Small accents identify the room.
        public static readonly Color32 Ink = C(62, 43, 47), Steel = C(112, 143, 121),
            PaleSteel = C(163, 183, 140), Brass = C(194, 138, 70), Cream = C(247, 225, 175),
            Glint = C(255, 242, 198), Glass = C(160, 204, 190);
        private static readonly Vector2 Ground = new Vector2(0.5f, 0);
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Dictionary<string, Sprite> tiled = new Dictionary<string, Sprite>();

        internal static Sprite Tiled(string key, int w, int h, System.Action<Px> draw, Vector2 pivot, Vector4 border = default)
        {
            if (tiled.TryGetValue(key, out var s) && s != null) return s;
            var px = new Px(w, h);
            draw(px);
            return tiled[key] = px.Build("room:" + key, pivot, LabFixtures.PixelsPerUnit, SpriteMeshType.FullRect, border);
        }
        private static Sprite Paint(string key, int w, int h, System.Action<Px> draw, Vector2? pivot = null) =>
            DecorArt.Paint("room-24:" + key, w, h, draw, LabFixtures.PixelsPerUnit, pivot);
        private static Color32 Shade(Color32 c, int by) => C((byte)Mathf.Clamp(c.r + by, 0, 255),
            (byte)Mathf.Clamp(c.g + by, 0, 255), (byte)Mathf.Clamp(c.b + by, 0, 255), c.a);

        public static Sprite Floor(string room) => room switch
        {
            "storage" => FloorTiles(room, C(153, 166, 158), C(121, 142, 134), 24),
            "reading" => WoodFloor(room, C(190, 138, 91), C(147, 97, 67)),
            "greenhouse" => FloorTiles(room, C(172, 189, 156), C(144, 162, 129), 24),
            "exhibition" => FloorTiles(room, C(205, 198, 181), C(178, 175, 163), 24),
            "courtyard" => Grass,
            SaltRooms.Upstairs => FloorTiles(room, C(196, 186, 168), C(166, 154, 140), 24),
            SaltRooms.Art => WoodFloor(room, C(204, 160, 112), C(160, 114, 78)),
            SaltRooms.Wash => FloorTiles(room, C(206, 224, 224), C(160, 190, 194), 12),
            SaltRooms.Lessons => WoodFloor(room, C(182, 132, 92), C(138, 92, 66)),
            Workshop.Chamber => FloorTiles(room, C(74, 78, 122), C(56, 58, 96), 24),
            GlassRoom.Area => WoodFloor(room, C(206, 150, 98), C(158, 104, 68)),
            SchoolHouse.Area => WoodFloor(room, C(196, 142, 98), C(150, 100, 70)),
            Workshop.MaterialFloor => WoodFloor(room + WorkshopLook.Index, WorkshopLook.Now.Floor[3], WorkshopLook.Now.Joint[3]),
            Workshop.Area or Workshop.HotFloor or Workshop.GasFloor => FloorTiles(room + WorkshopLook.Index, WorkshopLook.Now.Floor[WorkshopLook.AreaOf(room)], WorkshopLook.Now.Joint[WorkshopLook.AreaOf(room)], 24),
            _ => FloorTiles(room, C(210, 174, 129), C(184, 142, 108), 24),
        };

        public static Sprite PersonalFloor(CozyLabArt.RoomStyle style) => style.ID == "cream"
            ? WoodFloor("personal-oak", C(213, 161, 110), C(169, 116, 77))
            : FloorTiles("personal-" + style.ID, style.Base, style.Line, 24);

        internal static Sprite WoodFloor(string key, Color32 wood, Color32 joint) =>
            Tiled("oak:" + key, 96, 72, p =>
            {
                const int boardHeight = 12;
                for (int row = 0; row < 6; row++)
                {
                    int y = row * boardHeight;
                    int offset = row % 3 * 16;
                    for (int x = 0; x < p.W; x++)
                    {
                        int shifted = x + offset;
                        int plank = shifted / 48 % 2;
                        int position = shifted % 48;
                        var tone = Shade(wood, (row * 3 + plank * 7) % 15 - 7);
                        p.Fill(x, y, x, y + 11, tone);
                        p.Dot(x, y, joint);
                        p.Dot(x, y + 1, Shade(tone, 11));
                        if (position == 0) p.Fill(x, y + 1, x, y + 11, Shade(joint, 12));
                        if (position >= 7 && position < 20) p.Dot(x, y + 4 + row % 3, Shade(tone, -7));
                        if (position >= 30 && position < 44) p.Dot(x, y + 8, Shade(tone, 6));
                        if (position == 24 || position == 25) p.Dot(x, y + 5, Shade(tone, -16));
                    }
                }
            }, Center);

        internal static Sprite FloorTiles(string key, Color32 color, Color32 joint, int courses) =>
            Tiled("floor:" + key, 48, 48, p =>
            {
                for (int y = 0; y < 48; y++)
                {
                    int band = y / courses;
                    for (int x = 0; x < 48; x++)
                    {
                        int across = (x + (band % 2) * 12) % 24;
                        int up = y % courses;
                        int value = ((band + (x >= 24 ? 1 : 0)) % 3 - 1) * 2;
                        if (up == courses - 1) value += 5;
                        p.Dot(x, y, up == 0 || across == 0 ? joint : Shade(color, value));
                    }
                }
            }, Center);

        public static Sprite Wall(string room) => room switch
        {
            "classroom" => PaintedWall(room, C(203, 216, 197), C(119, 153, 144)),
            "storage" => PaintedWall(room, C(187, 199, 187), C(112, 137, 131)),
            "reading" => PaintedWall(room, C(213, 222, 198), C(113, 143, 124)),
            "greenhouse" => GlassWall,
            "exhibition" => PaintedWall(room, C(219, 214, 199), C(118, 139, 143)),
            "courtyard" => BrickWall,
            SaltRooms.Upstairs => PaintedWall(room, C(214, 218, 226), C(120, 134, 164)),
            SaltRooms.Art => PaintedWall(room, C(236, 222, 196), C(158, 126, 160)),
            SaltRooms.Wash => TiledWall,
            SaltRooms.Lessons => PaintedWall(room, C(216, 224, 206), C(110, 138, 160)),
            Workshop.Chamber => PaintedWall(room, C(62, 74, 124), C(40, 46, 86)),
            GlassRoom.Area => PaintedWall(room, C(236, 206, 158), C(158, 104, 70)),
            SchoolHouse.Area => PaintedWall(room, C(214, 220, 196), C(98, 128, 124)),
            Workshop.Area or Workshop.HotFloor or Workshop.GasFloor or Workshop.MaterialFloor => PaintedWall(room + WorkshopLook.Index, WorkshopLook.Now.Wall[WorkshopLook.AreaOf(room)], WorkshopLook.Now.Panel[WorkshopLook.AreaOf(room)]),
            _ => PaintedWall(room, C(226, 223, 202), C(132, 156, 149)),
        };

        private static Sprite TiledWall => Tiled("wall:tiles", 48, 96, p =>
        {
            Color32 tile = C(222, 236, 234), joint = C(176, 204, 206), band = C(96, 158, 168);
            p.Fill(0, 0, 47, 95, tile);
            for (int y = 0; y < 96; y += 12) p.Fill(0, y, 47, y, joint);
            for (int x = 0; x < 48; x += 12) p.Fill(x, 0, x, 95, joint);
            p.Fill(0, 36, 47, 47, band); p.Fill(0, 36, 47, 36, Shade(band, -26)); p.Fill(0, 47, 47, 47, Shade(band, 26));
            p.Fill(0, 0, 47, 2, Ink); p.Fill(0, 93, 47, 95, Shade(tile, -24));
        }, Ground);

        /// <summary>An opening in the wall with a flight of steps: up into the light, or down into the shade.</summary>
        public static Sprite Stairs(bool up) => Paint("stairs:" + up, 48, 75, p =>
        {
            Color32 frame = C(142, 108, 82), back = up ? C(232, 224, 196) : C(74, 72, 90), rail = C(123, 79, 62);
            p.Box(0, 0, 47, 74, frame, Ink); p.Box(4, 0, 43, 70, back, Ink); p.Fill(1, 72, 46, 73, Cream);
            for (int i = 0; i < 7; i++)
            {
                int y = up ? i * 8 : i * 5, side = 5 + i * (up ? 1 : 2), tall = up ? 7 : 4;
                Color32 stone = up ? Shade(C(168, 156, 140), i * 7) : Shade(C(178, 164, 146), -i * 18);
                p.Fill(side, y, 47 - side, y + tall, stone); p.Fill(side, y + tall - 1, 47 - side, y + tall, Shade(stone, 24)); p.Fill(side, y, 47 - side, y, Shade(stone, -34));
            }
            for (int i = 0; i < 40; i++) foreach (int x in new[] { 6 + i / (up ? 6 : 3), 41 - i / (up ? 6 : 3) })
            {
                int y = up ? 14 + i : 22 + i / 2;
                if (i % 9 == 0) p.Fill(x, y - 12, x, y, Ink);
                p.Fill(x - 1, y, x, y + 2, rail);
            }
        }, Ground);

        /// <summary>A wash-stand with its tap.</summary>
        public static Sprite Basin => Paint("basin", 40, 38, p =>
        {
            Color32 white = C(240, 246, 246), shade = C(196, 214, 218);
            p.Box(15, 0, 24, 16, shade, Ink); p.Box(2, 14, 37, 27, white, Ink); p.Fill(3, 15, 36, 17, shade);
            p.Box(6, 21, 33, 26, C(150, 196, 208), Ink);
            p.Fill(18, 26, 21, 36, Ink); p.Fill(19, 27, 20, 35, Steel); p.Fill(18, 34, 25, 37, Ink); p.Fill(19, 35, 24, 36, PaleSteel);
        });
        public static Sprite Mirror(bool clean) => Paint("wash-mirror:" + clean, 34, 40, p =>
        {
            p.Box(0, 0, 33, 39, clean ? Brass : C(134, 128, 112), Ink); p.Box(3, 3, 30, 36, clean ? C(176, 220, 232) : C(146, 158, 154), Ink);
            if (clean) for (int i = 0; i < 14; i++) { p.Fill(8 + i, 14 + i, 10 + i, 14 + i, Color.white); p.Dot(16 + i, 9 + i, Color.white); }
            else foreach (var (x, y, r) in new[] { (11f, 27f, 5f), (22f, 17f, 6f), (10f, 11f, 4f) }) p.Disc(x, y, r, C(120, 128, 118));
        });

        public static Sprite PersonalWall(CozyLabArt.RoomStyle style)
        {
            // What was paid for has to be seen: only the first wall stays as pale as the school's.
            bool free = style.Price == 0;
            Color32 upper = Color32.Lerp(C(241, 217, 168), style.Base, free ? 0.18f : 0.5f);
            Color32 lower = Color32.Lerp(C(139, 161, 111), style.Shade, free ? 0.34f : 0.85f);
            return PaintedWall("personal-" + style.ID, upper, lower);
        }

        private static Sprite PaintedWall(string key, Color32 plaster, Color32 panel) =>
            Tiled("wall:" + key, 48, 96, p =>
            {
                p.Fill(0, 0, 47, 95, plaster);
                p.Fill(0, 0, 47, 29, panel);
                p.Fill(0, 0, 47, 2, Ink);
                p.Fill(0, 3, 47, 4, Shade(panel, 12));
                p.Fill(0, 27, 47, 29, Shade(panel, -20));
                p.Fill(0, 29, 47, 34, C(123, 79, 62));
                p.Fill(0, 32, 47, 33, C(192, 139, 86));
                p.Fill(0, 35, 47, 36, Shade(plaster, -12));
                foreach (int x in new[] { 0, 24 })
                {
                    p.Fill(x, 5, x, 26, Shade(panel, -15));
                    p.Fill(x + 1, 6, x + 1, 26, Shade(panel, 9));
                }
                p.Fill(0, 92, 47, 95, Shade(plaster, -19));
                p.Fill(0, 93, 47, 94, Glint);
            }, Ground);

        private static Sprite Grass => Tiled("floor:grass", 48, 48, p =>
        {
            Color32 grass = C(134, 172, 98), dark = C(104, 146, 80), light = C(164, 196, 116);
            p.Fill(0, 0, 47, 47, grass);
            for (int i = 0; i < 26; i++)
            {
                int x = i * 19 % 46, y = i * 29 % 45;
                p.Fill(x, y, x, y + 2, i % 3 == 0 ? light : dark); p.Dot(x + 1, y + 1, i % 3 == 0 ? light : dark);
            }
            p.Dot(9, 33, Cream); p.Dot(37, 12, Cream); p.Dot(24, 24, Brass);
        }, Center);
        /// <summary>The school from outside.</summary>
        private static Sprite BrickWall => Tiled("wall:brick", 48, 96, p =>
        {
            Color32 brick = C(186, 122, 94), joint = C(150, 94, 76);
            for (int y = 0; y < 96; y++)
                for (int x = 0; x < 48; x++)
                    p.Dot(x, y, y % 8 == 0 || (x + y / 8 % 2 * 8) % 16 == 0 ? joint : Shade(brick, (x / 16 * 5 + y / 8 * 7) % 13 - 6));
            p.Fill(0, 0, 47, 11, C(150, 158, 148)); p.Fill(0, 0, 47, 2, Ink); p.Fill(0, 11, 47, 11, PaleSteel);
            p.Fill(0, 90, 47, 95, Cream); p.Fill(0, 89, 47, 89, Ink);
        }, Ground);

        private static Sprite GlassWall => Tiled("wall:glass", 48, 96, p =>
        {
            p.Fill(0, 0, 47, 95, Glass);
            p.Fill(0, 0, 47, 17, Steel);
            p.Fill(0, 0, 47, 2, Ink);
            p.Fill(0, 17, 47, 20, Cream);
            for (int y = 22; y < 93; y++)
            {
                p.Fill(0, y, 47, y, y < 53 ? C(179, 205, 184) : C(186, 216, 204));
                int reflection = (y + 15) % 48;
                p.Fill(reflection, y, Mathf.Min(reflection + 3, 47), y, C(205, 229, 213));
            }
            p.Fill(0, 21, 1, 95, Cream);
            p.Fill(2, 21, 3, 95, Steel);
            p.Fill(24, 21, 25, 95, Glint);
            p.Fill(0, 60, 47, 61, Cream);
            p.Fill(0, 92, 47, 95, Cream);
        }, Ground);

        public static Sprite Door(Color32 painted, bool doubleLeaf = false)
        {
            int w = doubleLeaf ? 58 : 48;
            return Paint($"door:{painted}:{doubleLeaf}", w, 75, p =>
            {
                p.Box(0, 0, w - 1, 74, Shade(painted, -23), Ink);
                p.Fill(1, 72, w - 2, 73, Cream);
                p.Fill(2, 3, 4, 70, PaleSteel);
                p.Fill(w - 5, 3, w - 3, 70, Shade(painted, -32));
                if (doubleLeaf)
                {
                    DoorPanel(p, 5, w / 2 - 1, painted, true);
                    DoorPanel(p, w / 2, w - 6, painted, false);
                }
                else DoorPanel(p, 5, w - 6, painted, true);
                p.Fill(1, 0, w - 2, 2, Ink);
            }, Ground);
        }

        private static void DoorPanel(Px p, int first, int last, Color32 painted, bool knobRight)
        {
            p.Box(first, 3, last, 70, painted, Ink);
            p.Fill(first + 1, 68, last - 1, 69, Shade(painted, 22));
            p.Box(first + 3, 42, last - 3, 64, Glass, Ink);
            p.Fill(first + 4, 62, last - 4, 63, Glint);
            p.Fill(first + 4, 43, last - 4, 45, Steel);
            p.Fill(first + 3, 8, last - 3, 10, Shade(painted, -30));
            int latch = knobRight ? last - 5 : first + 3;
            p.Fill(latch, 32, latch + 2, 35, Ink);
            p.Fill(latch, 34, latch + 3, 35, Brass);
        }

        public static Sprite Plate(bool brass, int w = 72) => Paint($"plate:{brass}:{w}", w, 21, p =>
        {
            p.Box(0, 0, w - 1, 20, brass ? C(226, 191, 117) : C(54, 84, 80), Ink);
            p.Fill(2, 18, w - 3, 19, brass ? Cream : PaleSteel);
            p.Fill(2, 1, w - 3, 2, brass ? Brass : Steel);
            foreach (int x in new[] { 4, w - 5 })
            {
                p.Dot(x, 4, Ink);
                p.Dot(x, 16, Ink);
            }
        }, Center);

        public static Sprite Trim => Paint("trim", 24, 6, p =>
        {
            p.Fill(0, 0, 23, 5, Ink);
            p.Fill(0, 2, 23, 3, Steel);
            p.Fill(0, 4, 23, 5, Cream);
        }, Center);

        public static void Edge(Transform parent, Vector2 size, Vector2 at = default)
        {
            var edge = LaboratoryArt.Draw(parent, "კედლის კიდე", at, Trim, -289);
            bool vertical = size.y > size.x;
            if (vertical) edge.transform.localRotation = Quaternion.Euler(0, 0, 90);
            edge.transform.localScale = vertical ? new Vector3(size.y, size.x * 4, 1) : new Vector3(size.x, size.y * 4, 1);
        }

        public static Sprite Vent => Paint("vent", 28, 13, p =>
        {
            p.Box(0, 0, 27, 12, PaleSteel, Ink);
            for (int y = 3; y <= 9; y += 3) p.Fill(4, y, 23, y, Steel);
        }, Center);

        public static Sprite Counter(int width = 48) => Paint("counter:" + width, width, 36, p =>
        {
            p.Box(0, 0, width - 1, 35, Steel, Ink);
            p.Fill(1, 29, width - 2, 34, Cream);
            p.Fill(1, 29, width - 2, 29, Glint);
            p.Fill(1, 3, width - 2, 5, Shade(Steel, -20));
            for (int x = 3; x + 18 < width; x += 21)
            {
                p.Box(x, 7, x + 18, 25, PaleSteel, Ink);
                p.Fill(x + 7, 19, x + 11, 20, Brass);
            }
        });

        public static Sprite Sofa => Paint("sofa", 57, 33, p =>
        {
            var fabric = C(126, 155, 135);
            p.Box(5, 1, 10, 8, Steel, Ink);
            p.Box(46, 1, 51, 8, Steel, Ink);
            p.Box(5, 7, 51, 32, fabric, Ink);
            p.Fill(7, 29, 49, 31, Shade(fabric, 16));
            p.Box(0, 7, 56, 18, Shade(fabric, -17), Ink);
            p.Fill(7, 15, 49, 17, PaleSteel);
            p.Box(1, 10, 7, 23, fabric, Ink);
            p.Box(49, 10, 55, 23, fabric, Ink);
            p.Fill(28, 19, 28, 28, Shade(fabric, -15));
        });

        public static Sprite Window(int width, int height) => Paint($"window:{width}:{height}", width, height, p =>
        {
            p.Fill(0, 0, width - 1, 2, Ink);
            p.Fill(0, 3, 2, height - 3, Cream);
            p.Fill(width - 3, 3, width - 1, height - 3, Cream);
            p.Fill(0, height - 3, width - 1, height - 1, Cream);
            p.Fill(width / 2 - 1, 3, width / 2, height - 2, PaleSteel);
            p.Fill(2, 2, width - 3, 3, Steel);
        }, Center);

        public static Sprite WindowView => Paint("school-outlook", 44, 40, p =>
        {
            p.Fill(0, 0, 43, 39, C(155, 201, 205));
            p.Fill(0, 0, 43, 13, C(136, 163, 130));
            p.Fill(10, 24, 25, 25, C(199, 221, 210));
            p.Fill(15, 26, 21, 27, C(210, 228, 215));
            for (int i = 0; i < 4; i++)
            {
                int x = 4 + i * 11;
                p.Disc(x, 10, 6 + i % 2, C(116, 151, 126));
                p.Disc(x - 2, 14, 4, C(146, 177, 136));
            }
            p.Fill(0, 3, 43, 4, C(191, 193, 156));
        }, Center);

        public static Sprite Planter(int crop) => Paint("planter:" + crop, 62, 36, p =>
        {
            p.Box(1, 1, 60, 19, Steel, Ink);
            p.Fill(2, 8, 59, 17, PaleSteel);
            p.Fill(4, 5, 5, 14, Steel);
            p.Fill(56, 5, 57, 14, Steel);
            p.Box(3, 16, 58, 26, C(109, 91, 73), Shade(Steel, -18));
            p.Fill(3, 16, 58, 17, Cream);
            Color32 leaf = crop % 2 == 0 ? C(103, 149, 116) : C(132, 151, 105);
            Color32 cropColor = new[] { PaleSteel, C(222, 183, 95), C(194, 135, 155), C(216, 161, 85) }[crop];
            for (int i = 0; i < 4; i++)
            {
                int x = 12 + i * 12, y = 26 + i % 2 * 2;
                p.Disc(x - 2, y, 5, leaf);
                p.Disc(x + 2, y + 2, 5, Shade(leaf, 13));
                p.Disc(x, y + 1, crop == 0 ? 4 : 2.5f, cropColor);
            }
            p.Fill(30, 17, 30, 25, Ink);
            p.Fill(28, 24, 32, 27, Cream);
        });

        public static Sprite PathStone(int i) => Paint("stone:" + i, 19, 11, p =>
        {
            p.Fill(3, 0, 15, 0, Steel);
            p.Box(1, 1, 17, 8, C(165, 183, 162), Steel);
            p.Fill(3, 8, 15, 9, PaleSteel);
            p.Fill(4 + i % 3, 6, 10 + i % 3, 6, Glint);
        }, Center);

        public static Sprite Runner => Tiled("runner", 24, 24, p =>
        {
            p.Box(0, 0, 23, 23, C(226, 226, 226), C(140, 140, 140)); // tinted: a dark hem, one pale line, a flat middle
            p.Box(3, 3, 20, 20, C(226, 226, 226), Color.white);
        }, Center, Vector4.one * 5);

        // ---------- props ----------

        public static Sprite Sconce => Paint("sconce", 12, 18, p =>
        {
            p.Box(2, 2, 9, 16, Steel, Ink);
            p.Fill(3, 10, 8, 14, Cream);
            p.Fill(4, 14, 7, 15, Glint);
            p.Fill(4, 4, 7, 6, Brass);
        }, Center);

        public static Sprite Barrel => Paint("barrel", 24, 30, p =>
        {
            p.Box(2, 0, 21, 24, Steel, Ink);
            p.Fill(3, 5, 6, 23, PaleSteel);
            p.Fill(18, 5, 20, 23, Shade(Steel, -16));
            p.Fill(2, 4, 21, 5, Ink);
            p.Fill(2, 19, 21, 20, Ink);
            p.Box(1, 23, 22, 28, PaleSteel, Ink);
            p.Fill(3, 26, 20, 27, Glint);
            p.Fill(10, 6, 14, 8, Brass);
            p.Dot(14, 5, Brass);
        });

        public static Sprite Crates(int stack = 0) => Paint("crates:" + stack, 52, 35, p =>
        {
            Color32 wood = C(177, 144, 104);
            Crate(p, 1, 1, 26, 17, wood);
            Crate(p, 27, 1, 50, 20, Shade(wood, -10));
            if (stack > 0) Crate(p, 12, 18, 34, 34, wood);
        });

        private static void Crate(Px p, int x, int y, int right, int top, Color32 wood)
        {
            p.Box(x, y, right, top, wood, Ink);
            p.Fill(x + 1, top - 3, right - 1, top - 1, Shade(wood, 19));
            p.Fill(x + 3, y + 2, x + 4, top - 4, Shade(wood, -19));
            p.Fill(right - 4, y + 2, right - 3, top - 4, Shade(wood, -19));
            p.Fill(x + 7, y + 5, right - 7, y + 8, Cream);
        }

        public static Sprite Sacks => Paint("sacks", 36, 24, p =>
        {
            foreach (int x in new[] { 10, 25 })
            {
                p.Disc(x, 9, 8, Ink);
                p.Disc(x, 10, 7, C(194, 180, 146));
                p.Box(x - 3, 16, x + 3, 20, C(194, 180, 146), Ink);
                p.Fill(x - 3, 16, x + 3, 16, Brass);
                p.Fill(x - 4, 11, x - 2, 13, Cream);
            }
        });

        public static Sprite MetalCabinet => Paint("locker", 39, 60, p =>
        {
            p.Box(0, 0, 38, 59, Steel, Ink);
            p.Fill(1, 55, 37, 58, PaleSteel);
            p.Fill(19, 3, 19, 53, Ink);
            foreach (int left in new[] { 3, 22 })
            {
                p.Fill(left, 5, left + 10, 7, Shade(Steel, -18));
                for (int y = 43; y < 52; y += 3) p.Fill(left, y, left + 10, y, Ink);
                p.Fill(left + 9, 23, left + 12, 24, Brass);
                p.Fill(left + 1, 32, left + 7, 35, Cream);
            }
        });

        public static Sprite Ladder => Paint("ladder", 18, 60, p =>
        {
            p.Box(1, 0, 4, 59, PaleSteel, Ink);
            p.Box(13, 0, 16, 59, PaleSteel, Ink);
            for (int y = 6; y < 59; y += 9)
            {
                p.Fill(3, y, 14, y + 2, Ink);
                p.Fill(3, y + 1, 14, y + 1, Cream);
            }
        });

        public static Sprite Sign(int kind) => Paint("sign:" + kind, 21, 18, p =>
        {
            p.Box(0, 0, 20, 17, kind == 0 ? C(221, 173, 98) : Cream, Ink);
            if (kind == 0)
            {
                for (int y = 4; y <= 13; y++) p.Fill(10 - (13 - y) / 2, y, 10 + (13 - y) / 2, y, Ink);
                p.Fill(10, 8, 10, 10, Cream);
                p.Dot(10, 6, Cream);
            }
            else if (kind == 1)
            {
                p.Fill(8, 8, 12, 12, Ink);
                p.Fill(6, 4, 14, 8, Steel);
                p.Fill(7, 4, 13, 5, PaleSteel);
            }
            else
            {
                p.Fill(4, 11, 16, 12, Steel);
                p.Fill(4, 7, 13, 8, Steel);
                p.Fill(4, 4, 9, 4, Brass);
            }
        }, Center);

        public static Sprite ReadingDesk => Paint("reading-desk", 60, 42, p =>
        {
            Worktop(p, 60, 25, C(147, 116, 92));
            p.Box(11, 25, 35, 32, Cream, Ink);
            p.Fill(23, 26, 23, 31, Brass);
            p.Fill(14, 28, 20, 28, Steel);
            p.Fill(26, 29, 32, 29, Steel);
            p.Fill(43, 25, 53, 27, Ink);
            p.Fill(48, 27, 49, 36, Brass);
            p.Box(40, 35, 55, 41, Steel, Ink);
            p.Fill(42, 36, 53, 37, Glint);
        });

        public static Sprite SideTable => Paint("side-table", 24, 25, p => Worktop(p, 24, 23, Steel));

        private static void Worktop(Px p, int width, int top, Color32 legs)
        {
            p.Box(4, 1, 8, top - 5, legs, Ink);
            p.Box(width - 9, 1, width - 5, top - 5, legs, Ink);
            p.Box(0, top - 12, width - 1, top, Cream, Ink);
            p.Fill(1, top - 11, width - 2, top - 8, Shade(legs, -13));
            p.Fill(1, top - 7, width - 2, top - 7, Glint);
        }

        public static Sprite BookStack => Paint("books", 23, 17, p =>
        {
            Color32[] bindings = { C(114, 150, 136), C(188, 125, 109), C(203, 164, 99) };
            for (int i = 0; i < bindings.Length; i++)
            {
                int left = i % 2 + 1, y = i * 5, right = 21 - i * 2;
                p.Box(left, y, right, y + 5, bindings[i], Ink);
                p.Fill(left + 4, y + 2, right - 1, y + 3, Cream);
            }
        });

        public static Sprite PotStack => Paint("pots", 36, 27, p =>
        {
            Pot(p, 1, 1, 15, 10, C(183, 126, 103));
            Pot(p, 17, 1, 34, 11, Steel);
            Pot(p, 9, 12, 25, 22, C(183, 126, 103));
            p.Fill(17, 22, 17, 25, Ink);
            p.Fill(14, 23, 19, 24, PaleSteel);
        });

        private static void Pot(Px p, int left, int bottom, int right, int rim, Color32 color)
        {
            p.Box(left + 2, bottom, right - 2, rim, color, Ink);
            p.Box(left, rim - 3, right, rim, color, Ink);
            p.Fill(left + 1, rim - 1, right - 1, rim - 1, Shade(color, 18));
        }

        public static Sprite Plant(int variant) => Paint("plant:" + variant, 30, 39, p =>
        {
            Pot(p, 7, 0, 22, 13, variant % 2 == 0 ? C(183, 126, 103) : Steel);
            var leaf = variant % 2 == 0 ? C(105, 150, 125) : C(125, 156, 112);
            p.Fill(14, 13, 16, 33, Ink);
            foreach (var (x, y, radius) in new[] { (8, 22, 5), (21, 26, 6), (12, 32, 5), (18, 34, 4) })
            {
                p.Disc(x, y, radius, Ink);
                p.Disc(x, y, radius - 1, leaf);
                p.Fill(x - 2, y + 1, x + 1, y + 1, Shade(leaf, 18));
            }
        });

        public static Sprite WateringCan => Paint("can", 24, 18, p =>
        {
            p.Box(5, 0, 17, 13, Steel, Ink);
            p.Fill(6, 10, 16, 11, PaleSteel);
            p.Fill(8, 13, 14, 16, Ink);
            p.Fill(9, 14, 13, 15, Cream);
            for (int k = 0; k < 6; k++) p.Fill(17 + k, 5 + k, 17 + k, 7 + k, PaleSteel);
            p.Fill(21, 10, 23, 12, Ink);
        });

        public static Sprite Vine => Paint("vine", 18, 60, p =>
        {
            Color32 leaf = C(110, 150, 117);
            for (int y = 3; y < 60; y++)
            {
                int x = 8 + Mathf.RoundToInt(Mathf.Sin(y * 0.23f) * 3);
                p.Dot(x, y, Ink);
                if (y % 9 == 0) p.Disc(x + 3, y, 2.5f, leaf);
                if (y % 9 == 4) p.Disc(x - 3, y, 2.5f, PaleSteel);
            }
        }, new Vector2(0.5f, 1));

        public static Sprite DisplayCase(int kind) => Paint("case:" + kind, 33, 48, p =>
        {
            p.Box(2, 0, 30, 19, Steel, Ink);
            p.Fill(3, 16, 29, 18, Cream);
            p.Fill(11, 7, 21, 10, Brass);
            p.Box(4, 19, 28, 47, C(95, 131, 135), Ink);
            p.Fill(5, 44, 27, 46, Glass);
            p.Fill(6, 22, 7, 43, PaleSteel);
            p.Fill(8, 41, 11, 42, Glint);
            p.Fill(5, 19, 27, 21, Shade(Steel, -16));
            if (kind == 3)
            {
                p.Fill(12, 23, 20, 25, Ink);
                p.Fill(15, 25, 17, 35, Brass);
                p.Box(10, 31, 22, 38, Brass, Ink);
                p.Fill(11, 36, 21, 37, Cream);
            }
            else if (kind != 1)
            {
                p.Fill(11, 23, 21, 25, Ink);
                var sample = kind == 0 ? C(172, 145, 200) : C(106, 184, 171);
                p.Disc(16, 31, 5, sample);
                p.Dot(14, 34, Glint);
            }
        });

        public static Sprite Stage => Paint("stage", 96, 66, p =>
        {
            p.Box(0, 0, 95, 15, Steel, Ink);
            p.Fill(1, 12, 94, 14, Cream);
            p.Fill(1, 5, 94, 6, PaleSteel);
            Color32 drape = C(153, 92, 104);
            foreach (int side in new[] { 0, 78 })
            {
                p.Box(side + 1, 15, side + 16, 64, drape, Ink);
                p.Fill(side + 4, 18, side + 5, 62, Shade(drape, 15));
                p.Fill(side + 10, 18, side + 12, 62, Shade(drape, -20));
                p.Fill(side + 1, 27, side + 16, 28, Brass);
            }
            p.Box(0, 61, 95, 65, Brass, Ink);
            p.Fill(1, 64, 94, 64, Cream);
            p.Box(37, 15, 58, 34, Steel, Ink);
            p.Fill(38, 31, 57, 33, Cream);
            p.Fill(44, 25, 51, 27, Brass);
        });

        public static Sprite Bench => Paint("waiting-bench", 40, 21, p =>
        {
            p.Box(3, 0, 7, 13, Steel, Ink);
            p.Box(32, 0, 36, 13, Steel, Ink);
            p.Box(1, 7, 38, 14, PaleSteel, Ink);
            p.Box(1, 15, 38, 20, PaleSteel, Ink);
            p.Fill(2, 13, 37, 13, Cream);
            p.Fill(2, 19, 37, 19, Cream);
        });

        public static Sprite Cabinet(int variant, bool books = false) => Paint($"cabinet:{variant}:{books}", 48, 62, p =>
        {
            p.Box(0, 0, 47, 61, Steel, Ink);
            p.Fill(1, 57, 46, 60, Cream);
            p.Fill(3, 8, 44, 54, Shade(Steel, -28));
            Color32[] tones = { C(188, 125, 110), C(126, 163, 153), C(206, 169, 109), C(122, 146, 165) };
            for (int shelf = 0; shelf < 3; shelf++)
            {
                int bottom = 9 + shelf * 15;
                p.Fill(3, bottom, 44, bottom + 1, Cream);
                for (int item = 0; item < (books ? 7 : 4); item++)
                {
                    int x = 5 + item * (books ? 5 : 10), h = 6 + (item + variant + shelf) % 4;
                    var tint = tones[(shelf + item + variant) % tones.Length];
                    p.Box(x, bottom + 2, x + (books ? 4 : 7), bottom + 2 + h, tint, Ink);
                    p.Fill(x + 1, bottom + h - 1, x + (books ? 3 : 6), bottom + h, books ? tint : Cream);
                }
            }
            p.Fill(2, 2, 45, 6, PaleSteel);
        });

        public static Sprite Noticeboard => Paint("directory", 65, 38, p =>
        {
            p.Box(0, 1, 64, 37, Steel, Ink);
            p.Fill(2, 32, 62, 35, Cream);
            for (int note = 0; note < 3; note++)
            {
                int x = 5 + note * 19, y = 6 + note % 2 * 4;
                p.Box(x, y, x + 16, y + 20, Cream, Shade(Steel, -13));
                p.Fill(x + 3, y + 13, x + 13, y + 14, Steel);
                p.Fill(x + 3, y + 9, x + 11, y + 10, PaleSteel);
                p.Fill(x + 3, y + 6, x + 9, y + 7, PaleSteel);
                p.Dot(x + 8, y + 18, Brass);
            }
        }, Center);

        public static Sprite Vials => Paint("vial-shelf", 48, 25, p =>
        {
            p.Box(0, 0, 47, 4, Steel, Ink);
            p.Fill(1, 3, 46, 3, Cream);
            var liquids = new[] { C(176, 152, 197), C(125, 177, 169), C(219, 167, 102), C(190, 127, 141) };
            for (int i = 0; i < liquids.Length; i++)
            {
                int x = 5 + i * 10, top = 18 + (i % 2) * 4;
                p.Box(x, 5, x + 7, top - 3, Glass, Ink);
                p.Fill(x + 1, 6, x + 6, 10, liquids[i]);
                p.Fill(x + 1, top - 2, x + 6, top, Cream);
                p.Fill(x + 2, 12, x + 2, top - 5, Glint);
            }
        });

        public static Sprite Lamp => Paint("floor-lamp", 18, 45, p =>
        {
            p.Box(2, 0, 15, 5, Steel, Ink);
            p.Fill(8, 5, 9, 36, Brass);
            p.Box(1, 34, 16, 44, Cream, Ink);
            p.Fill(2, 35, 15, 36, Shade(Cream, -26));
            p.Fill(4, 42, 13, 43, Glint);
        });

        public static Sprite Boiler => Paint("boiler", 84, 72, p =>
        {
            var copper = C(188, 131, 94);
            p.Box(7, 0, 17, 20, Steel, Ink);
            p.Box(59, 0, 69, 20, Steel, Ink);
            p.Box(1, 8, 75, 41, copper, Ink);
            p.Fill(2, 32, 74, 39, Shade(copper, 22));
            p.Fill(2, 10, 74, 12, Shade(copper, -26));
            p.Box(13, 14, 50, 31, Steel, Ink);
            foreach (int x in new[] { 24, 39 })
            {
                p.Disc(x, 23, 5, Cream);
                p.Fill(x, 22, x + 2, 23, Ink);
            }
            p.Fill(53, 15, 63, 18, Ink);
            p.Fill(55, 16, 60, 17, PaleSteel);
            p.Box(60, 40, 66, 62, copper, Ink);
            p.Box(45, 57, 66, 63, copper, Ink);
            p.Disc(40, 61, 9, Ink);
            p.Disc(40, 61, 7, Glass);
            p.Fill(37, 64, 40, 65, Glint);
        });

        public static Sprite Banner => Paint("banner", 25, 33, p =>
        {
            p.Box(2, 4, 22, 32, C(153, 92, 104), Ink);
            p.Fill(0, 30, 24, 32, Brass);
            p.Fill(7, 13, 17, 18, Cream);
            p.Fill(10, 9, 14, 13, Brass);
            p.Fill(7, 8, 17, 9, Brass);
            for (int x = 2; x < 23; x++) p.Fill(x, x <= 12 ? x / 3 : (24 - x) / 3, x, 5, C(153, 92, 104));
        }, Center);

        public static Sprite AwardShelf => Paint("award-shelf", 45, 33, p =>
        {
            p.Box(0, 0, 44, 32, Steel, Ink);
            p.Fill(1, 29, 43, 30, Cream);
            p.Fill(2, 15, 42, 16, PaleSteel);
            p.Fill(2, 2, 42, 3, PaleSteel);
        });

        public static Sprite Medal => Paint("medal", 11, 14, p =>
        {
            p.Fill(3, 7, 7, 13, C(153, 92, 104));
            p.Disc(5, 5, 4, Ink);
            p.Disc(5, 5, 3, Brass);
            p.Dot(4, 6, Cream);
        });

        /// <summary>A shadow-free cone from a gallery light, tinted at runtime.</summary>
        public static Sprite Spot => Paint("spot", 60, 96, p =>
        {
            for (int y = 0; y < 96; y++)
            {
                int half = Mathf.RoundToInt(Mathf.Lerp(25, 5, y / 95f));
                byte alpha = (byte)Mathf.RoundToInt(155 * (y / 95f));
                p.Fill(30 - half, y, 30 + half, y, C(255, 251, 230, alpha));
            }
        }, Center);

        public delegate SpriteRenderer PropMaker(Transform room, string name, Vector2 local, Sprite sprite, Vector2 footprint, int order = 6);

        /// <summary>Adds the room's floor and wall art (replacing the old tinted tiles) and its furnishings.</summary>
        public static void Build(string id, Transform room, int halfWidth, float backWall, float front = -5.7f)
        {
            // From just above the front wall to half a unit under the back wall's foot.
            float bottom = front + 0.25f, top = backWall + 0.5f;
            var floor = LaboratoryArt.Draw(room, "იატაკი", new Vector2(0, (bottom + top) / 2), Floor(id), -300);
            floor.drawMode = SpriteDrawMode.Tiled; floor.size = new Vector2(halfWidth * 2, top - bottom);
            // A soft band of shade along the foot of the back wall.
            var occlusion = LaboratoryArt.Draw(room, "კედლის ჩრდილი", new Vector2(0, backWall - 0.35f), AcademyArt.Shadow, -299);
            occlusion.transform.localScale = new Vector3(halfWidth, 1.4f, 1);
            var wall = LaboratoryArt.Draw(room, "კედელი", new Vector2(0, backWall), Wall(id), -290);
            wall.drawMode = SpriteDrawMode.Tiled; wall.size = new Vector2(halfWidth * 2, 4);
        }

        public static void Dress(string id, Transform room, float backWall, PropMaker prop)
        {
            var atmosphere = LabAtmosphere.Instance;
            var ambience = room.gameObject.AddComponent<AcademyAmbience>();
            SpriteRenderer Wall(string name, Vector2 local, Sprite sprite) => LaboratoryArt.Draw(room, name, local, sprite, -288);
            SpriteRenderer Thing(string name, Vector2 local, Sprite sprite, float width)
            {
                var art = prop(room, name, local, sprite, new Vector2(width, 0.6f));
                AcademyArt.ContactShadow(room, local, width + 0.4f);
                return art;
            }
            SpriteRenderer Loose(string name, Vector2 local, Sprite sprite) { AcademyArt.ContactShadow(room, local, sprite.bounds.size.x + 0.2f); return LaboratoryArt.Draw(room, name, local, sprite, 6); }
            void Lamp(Vector2 local, float strength)
            {
                Wall("ლამპარი", local, Sconce);
                atmosphere?.AddGlow(room, local, new Color(1f, 0.8f, 0.5f), 2.2f * strength, false);
            }
            void Runner(Vector2 centre, Vector2 size, Color color)
            {
                var rug = LaboratoryArt.Draw(room, "ხალიჩა", centre, RoomArt.Runner, -295);
                rug.color = color; rug.drawMode = SpriteDrawMode.Tiled; rug.size = size;
            }
            switch (id)
            {
                case "hallway":
                    Runner(new Vector2(0, 0.9f), new Vector2(SchoolAreas.Def(id).HalfWidth * 2 - 3, 1.5f), new Color(0.46f, 0.62f, 0.57f));
                    foreach (float x in ConnectedLab.Compact ? new[] { -7.6f, 3.9f } : SchoolLayout.HallPlants) Lamp(new Vector2(x, backWall + 2.3f), 1);
                    ambience.Sway(Thing("დიდი მცენარე", new Vector2(0.8f - SchoolAreas.Def(id).HalfWidth, SchoolLayout.HallFront + 0.9f), Plant(0), 0.9f).transform);
                    ambience.Sway(Thing("დიდი მცენარე", new Vector2(SchoolAreas.Def(id).HalfWidth - 0.8f, SchoolLayout.HallFront + 0.9f), Plant(1), 0.9f).transform);
                    Loose("წიგნები", new Vector2(-6, SchoolLayout.HallFront + 0.8f), BookStack);
                    break;
                case SaltRooms.Upstairs:
                    Runner(new Vector2(0, 0.9f), new Vector2(SchoolLayout.HallHalfWidth * 2 - 3, 1.5f), new Color(0.52f, 0.56f, 0.72f));
                    foreach (float x in new[] { -4.8f, -1.6f, 1.6f, 4.9f }) Lamp(new Vector2(x, backWall + 2.3f), 1);
                    ambience.Sway(Thing("დიდი მცენარე", new Vector2(-7.2f, SchoolLayout.HallFront + 0.9f), Plant(1), 0.9f).transform);
                    ambience.Sway(Thing("დიდი მცენარე", new Vector2(7.2f, SchoolLayout.HallFront + 0.9f), Plant(0), 0.9f).transform);
                    Loose("წიგნები", new Vector2(2.1f, SchoolLayout.HallFront + 0.8f), BookStack);
                    break;
                case "storage":
                    Wall("ნიშანი", new Vector2(-6.4f, backWall + 3.0f), Sign(0));
                    Wall("ნიშანი", new Vector2(-4.3f, backWall + 3.0f), Sign(1));
                    Wall("ნიშანი", new Vector2(-2.2f, backWall + 3.0f), Sign(2));
                    LaboratoryArt.Draw(room, "კიბე", new Vector2(4.6f, backWall - 0.1f), Ladder, -287);
                    Thing("ლითონის კარადა", new Vector2(2.6f, 4.0f), MetalCabinet, 1.5f);
                    Thing("კასრი", new Vector2(7.2f, 4.1f), Barrel, 0.9f);
                    Thing("კასრი", new Vector2(7.2f, -3.6f), Barrel, 0.9f);
                    Thing("ტომრები", new Vector2(-7.0f, -0.6f), Sacks, 1.4f);
                    Thing("ტომრები", new Vector2(3.2f, -3.7f), Sacks, 1.4f);
                    Loose("დავიწყებული ჩანაწერები", new Vector2(4.9f, -3.9f), BookStack);
                    atmosphere?.AddGlow(room, new Vector2(0, 2), new Color(1f, 0.85f, 0.55f), 5, false);
                    break;
                case "reading":
                    Wall("ფორმულა", new Vector2(2.4f, backWall + 2.0f), Sign(1));
                    Wall("შენიშვნა", new Vector2(7.2f, backWall + 2.0f), Sign(2));
                    Lamp(new Vector2(-7.3f, backWall + 2.2f), 1.2f);
                    Thing("საკითხავი მაგიდა", new Vector2(-5.2f, -2.6f), ReadingDesk, 2.4f);
                    atmosphere?.AddGlow(room, new Vector2(-4.5f, -1.0f), new Color(1f, 0.85f, 0.5f), 2.4f, false);
                    Thing("პატარა მაგიდა", new Vector2(2.2f, 1.0f), SideTable, 0.9f);
                    ambience.Sway(Thing("დიდი მცენარე", new Vector2(-7.3f, 1.3f), Plant(0), 0.9f).transform);
                    Loose("წიგნები", new Vector2(7.2f, -3.4f), BookStack);
                    Loose("წიგნები", new Vector2(-2.3f, -3.7f), BookStack);
                    break;
                case "greenhouse":
                    foreach (float x in new[] { -8.5f, -5.1f, -1.7f, 1.7f, 5.1f, 8.5f })
                        ambience.Sway(LaboratoryArt.Draw(room, "ვაზი", new Vector2(x, backWall + 4f), Vine, -287).transform);
                    foreach (float x in new[] { -6.8f, ConnectedLab.Active ? 5.9f : 3.4f }) // under a window, never over the yard door
                    {
                        var beam = LaboratoryArt.Draw(room, "მზის სხივი", new Vector2(x - 1.0f, backWall + 1.2f), AcademyArt.Beam, 2);
                        ambience.Beams.Add((beam, 0.3f));
                    }
                    foreach (float x in new[] { -7.6f, -4.4f, 4.4f, 7.6f })
                        ambience.Sway(Thing("ქოთნის მცენარე", new Vector2(x, -4.3f), Plant(x > 0 ? 1 : 0), 0.9f).transform);
                    Thing("ქოთნები", new Vector2(-7.8f, 4.0f), PotStack, 1.4f);
                    Loose("სარწყავი", new Vector2(6.0f, 3.9f), WateringCan);
                    Thing("ბაღის სკამი", new Vector2(0, -4.3f), Bench, 1.6f);
                    Loose("სარწყავი", new Vector2(1.9f, -3.0f), WateringCan);
                    break;
                case "exhibition":
                    Runner(new Vector2(0, -0.6f), new Vector2(2.4f, 10.6f), new Color(0.59f, 0.37f, 0.41f));
                    foreach (float x in new[] { -7.5f, -2.5f, 2.5f, 7.5f })
                    {
                        var cone = LaboratoryArt.Draw(room, "პროჟექტორის შუქი", new Vector2(x, 5.0f), Spot, 2);
                        cone.color = new Color(1f, 0.92f, 0.7f, 0.22f);
                    }
                    Thing("ვიტრინა", new Vector2(-10.0f, 4.0f), DisplayCase(0), 1.3f);
                    Thing("ვიტრინა", new Vector2(9.9f, 4.0f), DisplayCase(1), 1.3f);
                    Thing("ჯილდოების კარადა", new Vector2(8.4f, 4.0f), DisplayCase(3), 1.6f);
                    foreach (float x in new[] { -9.6f, -1.4f, 1.4f, 9.6f }) Lamp(new Vector2(x, backWall + 3.0f), 1);
                    Thing("დიდი მცენარე", new Vector2(-10.3f, -4.2f), Plant(0), 0.9f);
                    Thing("სტუმრების სკამი", new Vector2(-6.2f, -4.1f), Bench, 1.6f);
                    Thing("სტუმრების სკამი", new Vector2(6.2f, -4.1f), Bench, 1.6f);
                    ambience.Sway(Thing("ქოთნის მცენარე", new Vector2(-3.0f, -4.2f), Plant(0), 0.7f).transform);
                    ambience.Sway(Thing("ქოთნის მცენარე", new Vector2(3.0f, -4.2f), Plant(1), 0.7f).transform);
                    Thing("დიდი მცენარე", new Vector2(10.3f, -4.2f), Plant(1), 0.9f);
                    break;
            }
        }
    }
}
