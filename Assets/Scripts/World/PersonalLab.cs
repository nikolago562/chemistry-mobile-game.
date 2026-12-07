using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ChemistryGame
{
    [Serializable]
    public sealed class LabPlacement { public string itemID; public int column; public int row; }

    public sealed class LabEquipment
    {
        public readonly string ID, Name, Description;
        public readonly int Price;
        public readonly Color Color;
        /// <summary>Decorations change the room's look and mood instead of opening an activity.</summary>
        public readonly bool Decor;
        public readonly int ReputationLevel;
        /// <summary>Non-empty for items that are earned rather than bought.</summary>
        public readonly string Unlock;
        public LabEquipment(string id, string name, string description, int price, Color color, bool decor = false, int reputation = 0, string unlock = "")
        { ID = id; Name = name; Description = description; Price = price; Color = color; Decor = decor; ReputationLevel = reputation; Unlock = unlock; }
    }

    public sealed class PersonalLab : MonoBehaviour
    {
        public const int ExpansionPrice = 250;
        public static readonly LabEquipment[] Catalog = {
            new LabEquipment("molecule", "მოლეკულების აწყობა", "შეაერთე ატომები და ააწყვე წყალი, ჟანგბადი და სხვა მოლეკულები.", 90, LabUI.Mint),
            new LabEquipment("solution", "ხსნარების სადგური", "შეცვალე გახსნილი ნივთიერების რაოდენობა და ხსნარის მოცულობა. დააკვირდი კონცენტრაციის ცვლილებას.", 150, LabUI.Green),
            new LabEquipment("ph", "მჟავებისა და ფუძეების მაგიდა", "შეურიე მჟავასა და ფუძის ხსნარები და დააკვირდი ნეიტრალიზაციას.", 120, LabUI.Coral),
            new LabEquipment("atom", "ატომების სახელოსნო", "დაამატე პროტონები, ნეიტრონები და ელექტრონები. შექმენი ატომები და იონები.", 90, LabUI.Gold),
            new LabEquipment("membrane", "მემბრანული ტრანსპორტი", "გახსენი არხი და დააკვირდი დიფუზიას. ტუმბოს საშუალებით ნაწილაკები გრადიენტის საწინააღმდეგოდ გადაიტანე.", 110, LabUI.Mint),
            new LabEquipment("chromatography", "ფერების დეტექტივი", "აირჩიე გამხსნელი, გამოთქვი ვარაუდი და ქაღალდზე პიგმენტები ერთმანეთისგან განაცალკევე.", 120, LabUI.Coral),
            new LabEquipment("gas", "აირის წნევის სადგური", "შეკუმშე აირი, შეცვალე ტემპერატურა და დააკვირდი, როგორ იცვლება წნევა.", 140, LabUI.Gold),
            // New hands-on activities.
            new LabEquipment("balance", "დაბალანსების დაფა", "კოეფიციენტები შეცვალე და დააკვირდი, როგორ თანაბრდება ატომების სასწორი.", 50, LabUI.Mint),
            new LabEquipment("thermo", "თერმოსტატი", "ტემპერატურა ზუსტ ზოლში შეინარჩუნე: კრისტალების ზრდა და ორთქლით გამოხდა.", 60, LabUI.Coral),
            new LabEquipment("analysis", "ანალიზის სადგური", "ალის ფერი, pH, ხსნადობა და ძმრის ტესტი: ამოიცანი უცნობი ნიმუშები.", 80, LabUI.Gold),
            new LabEquipment("valve", "დოზირების სარქველი", "მართე სარქველი და მანომეტრი, ფერი ან წნევა მიზნამდე მიიყვანე.", 55, LabUI.Green),
            new LabEquipment("particles", "ნაწილაკების დამჭერი", "დაიჭირე ელექტრონები და ნახე, როგორ მუშაობს ბატარეა.", 75, LabUI.Mint, false, 1),
            new LabEquipment("compare", "რეაქციების შედარების მაგიდა", "იწინასწარმეტყველე, რომელი რეაქციაა სწრაფი, მერე დააკვირდი ბუშტუკებს.", 70, LabUI.Coral, false, 1),
            new LabEquipment("spectroscope", "სპექტროსკოპი", "ელემენტის სინათლე ფერად ხაზებად დაშალე და ამოიცანი მისი თითის ანაბეჭდით.", 60, LabUI.Gold),
            // Decorations.
            new LabEquipment("research", "კვლევების დაფა", "აჩვენებს დაუსრულებელ პროექტებს და ხსნის კვლევების დაფას.", 0, LabUI.Green, true),
            new LabEquipment("plant", "ოთახის მცენარე", "ყოველდღე მორწყე. მცენარეები ოთახს ამშვიდებს.", 0, LabUI.Green, true),
            new LabEquipment("ficus", "ფიკუსი", "დიდი მწვანე ფოთლები და მეტი სიმშვიდე.", 25, LabUI.Green, true),
            new LabEquipment("radio", "რადიო", "სამი სადგური: ლოფაი, ფორტეპიანო და ჩიპტიუნი. გამოყენება მუსიკას ცვლის.", 45, LabUI.Coral, true),
            new LabEquipment("photos", "ცდების ფოტოდაფა", "დასრულებული ცდების ფოტოები ავტომატურად ჩნდება.", 30, LabUI.Gold, true),
            new LabEquipment("storage", "მასალების საწყობი", "მასალების მარაგს აჩვენებს.", 40, LabUI.Paper, true),
            new LabEquipment("samples", "ნიმუშების თარო", "ყოველი შეგროვებული ნიმუში და მინერალი თაროზე ჩნდება.", 45, LabUI.Mint, true),
            new LabEquipment("poster_table", "პლაკატი: პერიოდული ცხრილი", "[E] ახალ ფაქტს გასწავლის.", 15, LabUI.Gold, true),
            new LabEquipment("poster_safety", "პლაკატი: უსაფრთხოება", "[E] ახალ ფაქტს გასწავლის.", 15, LabUI.Coral, true),
            new LabEquipment("lamp", "იატაკის ლამპა", "საღამოს თბილ შუქს აფრქვევს.", 35, LabUI.Gold, true),
            new LabEquipment("rug", "ხალიჩა", "რბილი და ფერადი. ოთახს ამშვიდებს.", 25, LabUI.Coral, true),
            new LabEquipment("sofa", "მყუდრო სავარძელი", "დასასვენებელი კუთხე.", 55, LabUI.Navy, true),
            new LabEquipment("display", "ცდების ვიტრინა", "დასრულებული პროექტების შედეგებს აჩვენებს.", 60, LabUI.Mint, true, 1),
            new LabEquipment("trophy", "ჯილდოების თარო", "მედლები და ნიშნები თაროზე.", 50, LabUI.Gold, true, 1),
            new LabEquipment("plasma", "პლაზმური სფერო", "ცოცხალი იისფერი ელვები.", 70, LabUI.Coral, true, 1),
            new LabEquipment("lava_lamp", "ლავის ნათურა", "ფერადი ცვილის ბურთულები ნელა ადის და ეშვება: სითბო სიმკვრივეს ცვლის.", 65, LabUI.Coral, true),
            new LabEquipment("cradle", "ნიუტონის ქანქარა", "ბურთულები ერთმანეთს იმპულსს გადასცემს. ჩხაკ-ჩხაკ.", 55, LabUI.Paper, true),
            new LabEquipment("terrarium", "ტერარიუმი", "დახურული პატარა ბაღი: წყალი ორთქლდება, მინაზე კონდენსირდება და ისევ წვიმს.", 75, LabUI.Green, true, 1),
            new LabEquipment("aquarium", "აკვარიუმი", "სამი პატარა თევზი და ბუშტუკები. დიდი სიმშვიდე.", 90, LabUI.Mint, true, 2),
            new LabEquipment("season", "სეზონური მორთულობა", "იცვლება სეზონის მიხედვით.", 0, LabUI.Paper, true, 0, "სეზონური სუვენირი განცხადებების დაფიდან"),
            new LabEquipment("crystal_lamp", "კრისტალის ნათურა", "შენ მიერ გაზრდილი კრისტალი.", 0, LabUI.Mint, true, 0, "პროექტი: კრისტალების გაზრდა"),
            new LabEquipment("glow_jar", "მანათობელი ქილა", "ფერცვალებადი ხსნარის სუვენირი.", 0, LabUI.Mint, true, 0, "პროექტი: ფერცვალებადი ხსნარი"),
            new LabEquipment("mineral_case", "მინერალების ყუთი", "იშვიათი მინერალების ვიტრინა.", 0, LabUI.Gold, true, 0, "პროფესორი ლევანი (ხუთშაბათი, პარასკევი)"),
            new LabEquipment("fair_trophy", "ბაზრობის თასი", "სამეცნიერო ბაზრობის პირველი ადგილი.", 0, LabUI.Gold, true, 0, "სამეცნიერო ბაზრობის გამარჯვება"),
            new LabEquipment("steam_wheel", "ორთქლის ბორბალი", "შენი პირველი ორთქლის მანქანა.", 0, LabUI.Mint, true, 0, "მისია: ორთქლის მანქანა"),
        };
        private static readonly int[] OldPrices = { 200, 450, 800 }, OldReputation = { 0, 2, 3 }, StagePrices = { 300, 600, 900 }, StageRanks = { 2, 3, 4 };
        /// <summary>The redesign's expansions are lab stages 2–4 (07 §1): 300/600/900, opened by the chapter 3/4/5 ranks.</summary>
        public static int[] ExpansionPrices => Opening.Enabled ? StagePrices : OldPrices;
        public static int[] ExpansionReputation => Opening.Enabled ? StageRanks : OldReputation;
        public static readonly int[] LevelColumns = { 4, 6, 8, 8 }, LevelRows = { 3, 4, 4, 5 };
        public int Level => Mathf.Clamp(GameSaveManager.Instance.Data.labExpansionLevel, 0, 3);
        /// <summary>The redesign's lab stage, 1–4 (07 §1): the storeroom, a working lab, the researcher's lab, the legend's lab.</summary>
        public int Stage => Level + 1;

        // ---------- zones with slots (07 §1.5): every slot has a fixed, art-directed spot, so every mix looks placed ----------
        public enum Zone { Work, Storage, Cozy, Display, Wall }
        public static readonly string[] ZoneNames = { "სამუშაო ადგილი", "საცავი", "მყუდრო კუთხე", "ვიტრინა", "კედელი" };
        /// <summary>Slot spots per zone, local to the room, with the stage that opens each. Wall y counts from the back wall.</summary>
        // shortcut: one display slot from stage 1 (07 says 0) so the first exhibition's trophy has a home; the wall stops at 4 (the back wall is full).
        // Stage 2's room ends at x 17 (stages 3–4 at 25), so every stage-2 slot stays left of it.
        private static readonly (float x, float y, int stage)[][] ZoneSpots =
        {
            new[] { (-6f, -3.5f, 1), (12f, -3.5f, 2), (20f, -3.5f, 3), (23.5f, 1f, 4) },
            new[] { (3f, -4.6f, 1), (8f, -4.6f, 2), (16.5f, -4.8f, 4) },
            new[] { (16f, 3.6f, 2), (-6.5f, 4.6f, 3), (23f, 6f, 4) },
            new[] { (8.4f, 4.6f, 1), (-2f, -4.6f, 3), (19.5f, 1f, 3), (21f, 3.2f, 4) },
            new[] { (-8.4f, 2.4f, 1), (9.6f, 2.4f, 1), (11.6f, 2.4f, 2), (25f, 2.4f, 3) },
        };
        public static Zone ZoneOf(LabEquipment item)
        {
            if (!item.Decor) return Zone.Work;
            switch (item.ID)
            {
                case "storage": case "samples": case "mineral_case": return Zone.Storage;
                case "poster_table": case "poster_safety": case "photos": case "research": case "season": return Zone.Wall;
                case "display": case "trophy": case "fair_trophy": case "crystal_lamp": case "glow_jar": case "plasma": case "cradle": case "steam_wheel": return Zone.Display;
                default: return Zone.Cozy;
            }
        }
        /// <summary>How many slots <paramref name="zone"/> has at the current stage.</summary>
        public int Slots(Zone zone) => ZoneSpots[(int)zone].Count(s => s.stage <= Stage);
        /// <summary>Where a placement stands, local to the room: a zone slot in the redesign (row = zone, column = slot), a grid cell before.</summary>
        public Vector2 Spot(int column, int row)
        {
            if (!Opening.Enabled) return Cell(column, row);
            var spot = ZoneSpots[row][column];
            return new Vector2(spot.x, row == (int)Zone.Wall ? BackWallY + spot.y : spot.y);
        }
        private bool ValidSlot(string id, int column, int row)
        {
            var item = Catalog.FirstOrDefault(c => c.ID == id);
            return item != null && row >= 0 && row < ZoneSpots.Length && (int)ZoneOf(item) == row && column >= 0 && column < Slots((Zone)row);
        }
        public bool Inside { get; private set; }
        public int Columns => LevelColumns[Level];
        public int Rows => LevelRows[Level];
        public Vector2 RoomOrigin => new Vector2(120, 0);
        /// <summary>Area id for a classmate visiting the player's lab (see Classmates.LabVisitor).</summary>
        public const string Area = "lab";
        public float BackWallY => Rows <= 3 ? 8.5f : Rows * 4 - 4.5f;
        public Vector2 ExitPosition => RoomOrigin + new Vector2(0, BackWallY - 0.8f);
        public Vector2 SpawnPosition => RoomOrigin + new Vector2(0, BackWallY - 2.5f);
        public Vector2 RoomMinimum => RoomOrigin + new Vector2(-10, -7);
        public Vector2 RoomMaximum => RoomOrigin + new Vector2(Columns * 4 - 5, BackWallY + 5);
        public int UsableSlots => Columns * Rows - 2;
        public bool IsEntranceCell(int column, int row) => row == Rows - 1 && (column == 1 || column == 2);
        public Transform Room { get; private set; }
        /// <summary>The shop and room-plan stand, in world space (a mission target).</summary>
        public Vector3 PlanStand { get; private set; }
        public LabWorkshopUI Workshop { get; private set; }
        private LabGame game;
        private Vector2 returnPoint;
        private float travelAfter;

        public void Initialize(LabGame lab)
        {
            game = lab;
            Workshop = gameObject.AddComponent<LabWorkshopUI>(); Workshop.Initialize(this);
            // Repair invalid or duplicate placements from older/corrupt save files without charging the player.
            var data = GameSaveManager.Instance.Data;
            var ids = new HashSet<string>(); var cells = new HashSet<Vector2Int>();
            data.labPlacements.RemoveAll(p => p == null || !Catalog.Any(c => c.ID == p.itemID) ||
                !data.ownedLabItems.Contains(p.itemID) || (Opening.Enabled ? !ValidSlot(p.itemID, p.column, p.row) : p.column < 0 || p.column >= Columns || p.row < 0 || p.row >= Rows) ||
                !ids.Add(p.itemID) || !cells.Add(new Vector2Int(p.column, p.row)));
            if (Opening.Enabled) data.labStage = Stage;
            // Keep owned furniture when clearing the new entrance landing in existing saves.
            bool relocated = false;
            foreach (var placement in data.labPlacements.Where(p => !Opening.Enabled && IsEntranceCell(p.column, p.row)))
            {
                var free = Enumerable.Range(0, Columns * Rows)
                    .Select(i => new Vector2Int(i % Columns, i / Columns))
                    .Where(c => !IsEntranceCell(c.x, c.y) && !data.labPlacements.Any(p => p.column == c.x && p.row == c.y))
                    .OrderBy(c => Mathf.Abs(c.x - placement.column) + Mathf.Abs(c.y - placement.row))
                    .ThenBy(c => Mathf.Abs(c.y - placement.row)).First();
                placement.column = free.x; placement.row = free.y; relocated = true;
            }
            if (relocated) GameSaveManager.Instance.Commit();
            var depth = game.player.gameObject.AddComponent<PersonalLabDepth>(); depth.Initialize(this);
            BuildRoom();
            var portal = Portal(game.classroom, SchoolLayout.LabDoor, false);
            EntryDoor = portal.transform;
            var door = LaboratoryArt.Draw(game.classroom, "პირადი ლაბორატორიის კარი", new Vector2(SchoolLayout.LabDoor.x, 11), LaboratoryArt.Door, 5);
            door.transform.localScale = new Vector3(1.5f, 1, 1);
            // Framed name plate on the door's upper panel (the door reaches the top of the wall).
            doorName = DoorSign(game.classroom, Opening.Enabled ? "საწყობი" : "ჩემი ლაბორატორია", new Vector2(SchoolLayout.LabDoor.x, 14.15f), 6, 2.8f, Opening.Enabled);
        }
        /// <summary>The classroom's back door into the lab (the HUD's lab key walks to it).</summary>
        public Transform EntryDoor { get; private set; }
        private TMPro.TMP_Text doorName;
        /// <summary>The classroom's back-door sign: "storeroom" until the ID card, then "X's lab".</summary>
        public void SetDoorName(string text) { if (doorName != null) doorName.text = text; }
        public string DoorName => doorName != null ? doorName.text : "";
        /// <summary>Cells the lab's fixed stage-1 pieces stand on (row 1: board, bench, slot A, shelf) are not for furniture.</summary>
        public bool IsReserved(int column, int row) => IsEntranceCell(column, row) || Opening.Enabled && row == 1;
        private GameObject Portal(Transform parent, Vector2 point, bool exit)
        {
            var go = new GameObject(exit ? "კლასში დაბრუნება" : "პირად ლაბორატორიაში შესვლა", typeof(BoxCollider2D), typeof(LabDoorway));
            go.transform.SetParent(parent, false); go.transform.localPosition = point;
            var zone = go.GetComponent<BoxCollider2D>(); zone.isTrigger = true; zone.size = new Vector2(2.4f, 1.1f);
            go.GetComponent<LabDoorway>().Initialize(this, exit);
            LaboratoryArt.Draw(go.transform, "კარის ფეხსაწმენდი", new Vector2(0, -0.1f), PixelArt.Make(40, 6,
                (x, y) => x < 2 || x > 37 || y == 0 || y == 5 ? new Color32(105, 81, 53, 255) : new Color32(182, 155, 105, 255)), exit ? -295 : 3);
            return go;
        }
        /// <summary>Wakes the lab room for the teacher's picture-in-picture while the player is elsewhere.</summary>
        public void Peek(Vector3? at)
        {
            if (Room != null) Room.gameObject.SetActive(Inside || at != null && Vector2.Distance(RoomOrigin, at.Value) < 30);
        }

        public bool Travel(bool exit)
        {
            if (Time.unscaledTime < travelAfter || LabUI.AnyOpen || !GameSaveManager.Instance.Data.profileCompleted) return false;
            if (exit != Inside) return false;
            if (!exit && !GameSaveManager.Instance.Data.tutorialCompleted)
            { game.HUD.Notify("ჯერ მასწავლებელთან პირველი ცდა დაასრულე. შემდეგ საკუთარი ლაბორატორია გელოდება!"); return false; }
            if (!exit && !Opening.LabOpen)
            { game.HUD.Notify("ჯერ მასწავლებელთან მიდი — რაღაც საინტერესოს გაჩვენებს!"); travelAfter = Time.unscaledTime + 1.5f; return false; }
            Move(exit);
            if (!Opening.Enabled) game.HUD.Notify(Inside ? "შენს ლაბორატორიაში ხარ! გეგმის დაფასთან ხელსაწყოებს იყიდი და დადგამ." : "კლასში დაბრუნდი!");
            return true;
        }

        /// <summary>Moves the player into (or out of) the lab with no checks: resumes and cutscenes.</summary>
        public void Move(bool exit)
        {
            if (!exit) returnPoint = game.classroom.TransformPoint(SchoolLayout.LabDoor + new Vector2(0, -1.8f));
            Inside = !exit;
            if (Inside) Missions.Set("lab_visited");
            // The lab room (~480 sprites) is only active while the player is in it.
            Room.gameObject.SetActive(Inside);
            travelAfter = Time.unscaledTime + 1.0f;
            var body = game.player.GetComponent<Rigidbody2D>();
            body.linearVelocity = Vector2.zero;
            body.position = exit ? returnPoint : SpawnPosition;
            game.player.SetMovement(Vector2.zero);
            Physics2D.SyncTransforms();
            var camera = Camera.main.GetComponent<ClassroomCamera>();
            camera.SetRoom(RoomMinimum, RoomMaximum, Inside);
            game.HUD.Refresh();
        }
        public bool Buy(string id)
        {
            var item = Catalog.FirstOrDefault(c => c.ID == id);
            var save = GameSaveManager.Instance;
            if (item == null || save.Data.ownedLabItems.Contains(id) || save.Data.chemCoins < item.Price) return false;
            save.Data.chemCoins -= item.Price; save.Data.ownedLabItems.Add(id); save.Commit();
            AudioManager.Instance?.Coin();
            return true;
        }
        /// <summary>Buys (once) and puts on a floor, wall or table style ("floor", "wall", "table"), then rebuilds the room. False when coins are short.</summary>
        public bool Restyle(string kind, CozyLabArt.RoomStyle style)
        {
            var save = GameSaveManager.Instance;
            string key = kind + ":" + style.ID;
            bool owned = style.Price == 0 || save.Data.labStyles.Contains(key);
            if (!owned)
            {
                if (save.Data.chemCoins < style.Price) return false;
                save.Data.chemCoins -= style.Price; save.Data.labStyles.Add(key);
                AudioManager.Instance?.Coin();
            }
            if (kind == "floor") save.Data.labFloor = style.ID; else if (kind == "wall") save.Data.labWall = style.ID; else save.Data.labTable = style.ID;
            save.Commit();
            BuildRoom();
            return true;
        }

        // ---------- photo mode ----------
        private GameObject photo;
        private Transform photoCentre;
        public bool InPhotoMode => photo != null;
        /// <summary>Points the camera at <paramref name="centre"/>, zoomed so the whole room fits (the camera's own formula, solved for this half-height).</summary>
        public void Frame(Transform centre, float margin = 1)
        {
            var view = Camera.main;
            float need = Mathf.Max((RoomMaximum.y - RoomMinimum.y) / 2, (RoomMaximum.x - RoomMinimum.x) / 2 / view.aspect) * margin + 0.3f;
            view.GetComponent<ClassroomCamera>().Focus(centre, Vector2.zero, Mathf.Max(648f, 1152f / view.aspect) / (32f * need));
        }
        /// <summary>Hides the interface and frames the whole lab with a caption, for a phone screenshot. A tap anywhere leaves.</summary>
        public void PhotoMode()
        {
            if (photo != null || !Inside) return;
            if (!LabUI.Root.TryGetComponent(out CanvasGroup group)) group = LabUI.Root.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0; group.blocksRaycasts = false;
            photoCentre = new GameObject("ფოტოს ცენტრი").transform; photoCentre.SetParent(Room, false);
            photoCentre.position = (RoomMinimum + RoomMaximum) / 2;
            Frame(photoCentre);
            photo = new GameObject("ფოტო რეჟიმი", typeof(Canvas), typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
            var canvas = photo.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 500;
            var scaler = photo.GetComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1280, 720);
            scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.Expand;
            var catcher = LabUI.Panel(photo.transform, "ფოტო", new Color(0, 0, 0, 0)); LabUI.Fill(catcher.rectTransform); catcher.raycastTarget = true;
            catcher.gameObject.AddComponent<UnityEngine.UI.Button>().onClick.AddListener(LeavePhotoMode);
            var card = UIArt.Paper(photo.transform, "წარწერა", false);
            var rect = card.rectTransform; rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0); rect.pivot = new Vector2(0.5f, 0);
            rect.anchoredPosition = new Vector2(0, 24); rect.sizeDelta = new Vector2(640, 84); card.raycastTarget = false;
            var data = GameSaveManager.Instance.Data;
            var caption = LabUI.Text(card.transform, "<b>" + (string.IsNullOrWhiteSpace(data.playerName) ? "ჩემი" : data.playerName) + "</b> • პირადი ლაბორატორია\n<size=18>სიმშვიდე: "
                + PersonalDecor.CalmName + " • " + data.labPlacements.Count + " ნივთი • " + LabProgress.ReputationTitles[LabProgress.ReputationLevel] + "</size>", 24, LabUI.Ink);
            caption.alignment = TMPro.TextAlignmentOptions.Center; LabUI.Fill(caption.rectTransform, 8); caption.raycastTarget = false;
            var hint = LabUI.Text(photo.transform, "გადაიღე ეკრანის სურათი • შეეხე ეკრანს დასაბრუნებლად", 16, Color.white);
            hint.alignment = TMPro.TextAlignmentOptions.Center; hint.raycastTarget = false;
            var hintRect = hint.rectTransform; hintRect.anchorMin = hintRect.anchorMax = new Vector2(0.5f, 1); hintRect.pivot = new Vector2(0.5f, 1);
            hintRect.anchoredPosition = new Vector2(0, -16); hintRect.sizeDelta = new Vector2(900, 30);
            StartCoroutine(FadeHint(hint));
            AudioManager.Instance?.Click();
        }
        private System.Collections.IEnumerator FadeHint(TMPro.TMP_Text hint)
        {
            yield return new WaitForSecondsRealtime(2.5f);
            for (float t = 0; t < 1 && hint != null; t += Time.unscaledDeltaTime) { hint.alpha = 1 - t; yield return null; }
        }
        public void LeavePhotoMode()
        {
            if (photo == null) return;
            Destroy(photo); photo = null;
            var group = LabUI.Root.GetComponent<CanvasGroup>();
            if (group != null) { group.alpha = 1; group.blocksRaycasts = true; }
            Camera.main.GetComponent<ClassroomCamera>().Release();
            if (photoCentre != null) Destroy(photoCentre.gameObject);
        }
        public bool Expand()
        {
            var save = GameSaveManager.Instance;
            int level = Level;
            if (level >= ExpansionPrices.Length || save.Data.chemCoins < ExpansionPrices[level] || LabProgress.ReputationLevel < ExpansionReputation[level]) return false;
            save.Data.chemCoins -= ExpansionPrices[level]; save.Data.labExpansionLevel = level + 1; save.Data.labExpanded = true; save.Data.labStage = Stage; save.Commit();
            BuildRoom();
            if (Inside) Camera.main.GetComponent<ClassroomCamera>().SetRoom(RoomMinimum, RoomMaximum, true);
            AudioManager.Instance?.Milestone(); return true;
        }
        public bool Place(string id, int column, int row)
        {
            var save = GameSaveManager.Instance;
            if (!save.Data.ownedLabItems.Contains(id)) return false;
            if (Opening.Enabled ? !ValidSlot(id, column, row) : column < 0 || column >= Columns || row < 0 || row >= Rows || IsReserved(column, row)) return false;
            var occupant = save.Data.labPlacements.FirstOrDefault(p => p.column == column && p.row == row && p.itemID != id);
            var point = RoomOrigin + Spot(column, row);
            var feet = game.player.GetComponent<Rigidbody2D>().position + game.player.GetComponent<BoxCollider2D>().offset;
            if (Inside && row != (int)Zone.Wall && Mathf.Abs(point.x - feet.x) < 1.9f && feet.y > point.y - 0.4f && feet.y < point.y + 1.8f)
                return false;
            // Replacing: whatever already stands there swaps into the old cell, or goes back to storage.
            var previous = save.Data.labPlacements.FirstOrDefault(p => p.itemID == id);
            if (occupant != null)
            {
                if (previous != null) { occupant.column = previous.column; occupant.row = previous.row; }
                else save.Data.labPlacements.Remove(occupant);
            }
            save.Data.labPlacements.RemoveAll(p => p.itemID == id);
            save.Data.labPlacements.Add(new LabPlacement { itemID = id, column = column, row = row });
            save.Commit(); BuildEquipment(); return true;
        }
        /// <summary>The first placed piece of equipment (not decor), in world space, or null.</summary>
        public Vector3? EquipmentPoint()
        {
            var placed = GameSaveManager.Instance.Data.labPlacements.FirstOrDefault(p => Catalog.Any(c => c.ID == p.itemID && !c.Decor));
            return placed == null || equipmentRoot == null ? (Vector3?)null : equipmentRoot.TransformPoint(Spot(placed.column, placed.row));
        }
        /// <summary>Puts an earned item in the first free cell, so the reward is already standing in the lab.</summary>
        public bool PlaceAnywhere(string id)
        {
            var data = GameSaveManager.Instance.Data;
            if (Opening.Enabled)
            {
                var item = Catalog.FirstOrDefault(c => c.ID == id);
                if (item == null) return false;
                int zone = (int)ZoneOf(item);
                for (int slot = 0; slot < Slots((Zone)zone); slot++)
                    if (!data.labPlacements.Any(p => p.column == slot && p.row == zone) && Place(id, slot, zone)) return true;
                return false;
            }
            for (int row = 0; row < Rows; row++)
                for (int column = 0; column < Columns; column++)
                    if (!IsReserved(column, row) && !data.labPlacements.Any(p => p.column == column && p.row == row) && Place(id, column, row)) return true;
            return false;
        }
        public void Store(string id)
        {
            var save = GameSaveManager.Instance;
            save.Data.labPlacements.RemoveAll(p => p.itemID == id); save.Commit(); BuildEquipment();
        }
        public static Vector2 Cell(int col, int row) => new Vector2(-6 + col * 4, -3 + row * 4);
        private Transform equipmentRoot;
        /// <summary>Sorting order for things lying on the floor: above the tiles (-300) and rugs (-299), under all furniture.</summary>
        private const int FloorShade = -298;
        private void BuildRoom()
        {
            if (Room != null) { Room.gameObject.SetActive(false); Destroy(Room.gameObject); }
            Room = new GameObject("შენი ლაბორატორია").transform; Room.position = RoomOrigin;
            int right = Columns * 4 - 7, top = Mathf.CeilToInt(BackWallY + 0.5f);
            var floor = new GameObject("იატაკი").transform; floor.SetParent(Room, false);
            for (int x = -9; x <= right; x++)
            for (int y = -6; y <= top; y++)
                LaboratoryArt.Draw(floor, "ფილა", new Vector2(x + 0.5f, y), CozyLabArt.Floor, -300);
            Wall(new Vector2(-9.5f, (top - 3) / 2f), new Vector2(0.5f, top + 10));
            Wall(new Vector2(right + 1.5f, (top - 3) / 2f), new Vector2(0.5f, top + 10));
            Wall(new Vector2((right - 8) / 2f, BackWallY + 0.15f), new Vector2(right + 11, 0.3f));
            Wall(new Vector2((right - 8) / 2f, -6.5f), new Vector2(right + 11, 0.5f));
            // Assemble a full-height wall from clean pieces of the same CC0 laboratory sheet.
            for (int x = -9; x <= right; x++)
                BackWallColumn(x + 0.5f);
            BackWallColumn(-9.125f, 0.25f);
            BackWallColumn(right + 1.125f, 0.25f);
            LaboratoryArt.Draw(Room, "კარის ჩარჩო", new Vector2(0, BackWallY - 0.05f),
                PixelArt.Make(40, 66, (px, py) => new Color32(47, 53, 55, 255), new Vector2(0.5f, 0)), -289);
            LaboratoryArt.Draw(Room, "გასასვლელი კარი", new Vector2(0, BackWallY), LaboratoryArt.LabDoor, -288);
            var exit = Portal(Room, ExitPosition - RoomOrigin, true);
            DoorSign(Room, "კლასი", new Vector2(0, BackWallY + 3.3f), -287, 2.2f);
            // A window to the sky outside, so time of day reaches the lab too.
            LabAtmosphere.Instance?.AddWindow(Room, new Vector2(-2.7f, BackWallY + 2.2f), new Vector2(1.4f, 1.4f));
            var sun = Room.gameObject.AddComponent<AcademyAmbience>();
            sun.Beams.Add((LaboratoryArt.Draw(Room, "მზის სხივი", new Vector2(-3.65f, BackWallY + 1.35f), AcademyArt.Beam, -289), 0.22f));
            var patch = LaboratoryArt.Draw(Room, "მზის ლაქა", new Vector2(-0.9f, BackWallY - 3.4f), AcademyArt.Patch, FloorShade);
            patch.transform.localScale = new Vector3(1, 1.25f, 1);
            sun.Beams.Add((patch, 0.45f));
            BuildCozyWall(right);
            LabAtmosphere.Instance?.AddGlow(Room, new Vector2(-2, BackWallY - 3), new Color(1f, 0.72f, 0.4f), 9, true);
            LabAtmosphere.Instance?.AddDust(Room, new Vector2(-5, BackWallY - 3), new Vector2(6, 5));
            // Optional support is furniture: the notebook on a lectern, the shop and room plan on a clipboard stand.
            Furniture(new Vector2(-8, BackWallY - 1.7f), DecorArt.Lectern(), "[E] რვეული", () => game.Notebook.Open(), Glow.Optional);
            // In the redesign the stand is the order board: the opening's three tools first.
            Furniture(new Vector2(right - 0.2f, BackWallY - 1.7f), DecorArt.PlanStand(), Opening.Enabled ? "[E] შეკვეთის დაფა" : "[E] აღჭურვილობა და მოწყობა",
                () => { if (Opening.Enabled && LabStage.Instance != null) LabStage.Instance.Catalogue(); else Workshop.Open(); }, Glow.Reward);
            PlanStand = Room.TransformPoint(new Vector2(right - 0.2f, BackWallY - 1.7f));
            BuildEquipment();
            Room.gameObject.SetActive(Inside);
        }
        /// <summary>
        /// The cozy back wall: a copper boiler puffing steam, a long honey-wood counter with glassware,
        /// an arched bookshelf, a clock, a doodle screen, a vial shelf and a hanging plant, lit warm.
        /// </summary>
        private void BuildCozyWall(int right)
        {
            float wall = BackWallY;
            SpriteRenderer Prop(string name, Vector2 at, Sprite sprite, int order) => LaboratoryArt.Draw(Room, name, at, sprite, order);
            int Floor(float y) => -50 - Mathf.RoundToInt(y * 10);
            void Solid(Vector2 centre, Vector2 size)
            {
                var go = new GameObject("ავეჯის საზღვარი", typeof(BoxCollider2D)); go.transform.SetParent(Room, false);
                go.transform.localPosition = centre; go.GetComponent<BoxCollider2D>().size = size;
            }

            // Left: the boiler with a glowing bulb and steam.
            Prop("ორთქლის ქვაბი", new Vector2(-5.4f, wall - 1.3f), CozyLabArt.Boiler, Floor(wall - 1.3f));
            AcademyArt.ContactShadow(Room, new Vector2(-5.4f, wall - 1.3f), 3.8f, FloorShade);
            Solid(new Vector2(-5.4f, wall - 0.8f), new Vector2(3.2f, 1f));
            CozyLabArt.Steam(Room, new Vector2(-3.8f, wall + 1.4f), -286);
            LabAtmosphere.Instance?.AddGlow(Room, new Vector2(-4.0f, wall + 1.2f), new Color(0.45f, 0.75f, 1f), 2.4f, false);
            Prop("ჩამოკიდებული მცენარე", new Vector2(-7.0f, wall + 2.0f), CozyLabArt.HangingPlant, -286);

            // Right of the door: the long counter, with the shelf, clock, screen and vials on the wall above it.
            // The counter is built from whole 2-unit pieces, so it really ends at the last full piece.
            float from = 1.9f, to = from + 2 * Mathf.Floor((right - 1.6f - from) / 2);
            for (float x = from + 1; x < to; x += 2)
                Prop("დახლი", new Vector2(x, wall - 1.4f), CozyLabArt.Counter, Floor(wall - 1.4f));
            Solid(new Vector2((from + to) / 2, wall - 0.9f), new Vector2(to - from, 1f));
            AcademyArt.ContactShadow(Room, new Vector2((from + to) / 2, wall - 1.4f), to - from + 0.4f, FloorShade);
            int top = Floor(wall - 1.4f) + 1;
            Prop("საათი", new Vector2(2.9f, wall + 3.0f), CozyLabArt.Clock, -286);
            Prop("ეკრანი", new Vector2(2.9f, wall + 1.5f), CozyLabArt.Screen, -286);
            Prop("წიგნების თარო", new Vector2(5.4f, wall + 0.1f), CozyLabArt.Bookshelf, -287);
            for (float x = 7.6f; x < right - 1.6f; x += 6)
            {
                Prop("ბოთლების თარო", new Vector2(x, wall + 1.8f), CozyLabArt.VialShelf, -286);
                LabAtmosphere.Instance?.AddGlow(Room, new Vector2(x, wall + 2.2f), new Color(1f, 0.85f, 0.55f), 1.8f, false);
            }
            // Glassware on the counter, in the pastel colours of the reference shelf.
            var glass = new (float x, GlassShape shape, Color color)[]
            {
                (2.2f, GlassShape.Erlenmeyer, new Color32(120, 220, 160, 255)), (3.3f, GlassShape.Round, new Color32(244, 196, 150, 255)),
                (4.5f, GlassShape.Tube, new Color32(110, 210, 220, 255)), (5.3f, GlassShape.Round, new Color32(240, 140, 180, 255)),
            };
            foreach (var (x, shape, color) in glass)
                if (x < to - 0.4f) Prop("მინის ჭურჭელი", new Vector2(x, wall + 0.05f), Glassware.Get(shape, color, 0.45f, 26), top);
            LabAtmosphere.Instance?.AddGlow(Room, new Vector2(4.5f, wall + 0.6f), new Color(1f, 0.78f, 0.45f), 5f, false);
        }

        private void Furniture(Vector2 local, Sprite sprite, string prompt, System.Action use, Glow glow)
        {
            var art = LaboratoryArt.Draw(Room, prompt, local, sprite, -50 - Mathf.RoundToInt(local.y * 10));
            AcademyArt.ContactShadow(Room, local, sprite.bounds.size.x + 0.3f, FloorShade);
            var shape = art.gameObject.AddComponent<BoxCollider2D>(); shape.size = new Vector2(1f, 0.4f); shape.offset = new Vector2(0, 0.2f);
            WorldInteractable.Create(Room, local + new Vector2(0, -0.5f), new Vector2(1.8f, 1.4f), 2.6f, () => prompt, use, () => Inside, glow);
        }
        private void BackWallColumn(float x, float width = 1)
        {
            void Piece(string name, float height, Sprite sprite, float scaleY = 1, int order = -290)
            {
                var art = LaboratoryArt.Draw(Room, name, new Vector2(x, BackWallY + height), sprite, order);
                art.transform.localScale = new Vector3(width, scaleY, 1);
            }
            Piece("კედლის ცოკოლი", 0, CozyLabArt.Skirting);
            Piece("კედლის ქვედა პანელი", 0.25f, CozyLabArt.WallLow);
            Piece("კედლის ზედა პანელი", 1.25f, CozyLabArt.WallPanel);
            Piece("კედლის ზედა პანელი", 2.25f, CozyLabArt.WallPanel);
            Piece("კედლის ზედა პანელი", 3.25f, CozyLabArt.WallPanel, 0.5f);
            Piece("კედლის ზედა კიდე", 3.75f, CozyLabArt.WallTop, 1, -289);
        }
        private void Wall(Vector2 point, Vector2 size)
        {
            var go = new GameObject("ოთახის საზღვარი", typeof(BoxCollider2D));
            go.transform.SetParent(Room, false); go.transform.localPosition = point; go.GetComponent<BoxCollider2D>().size = size;
            // Back-wall collision is hidden behind the painted face; other edges are cutaway caps.
            if (point.y > BackWallY) return;
            var edge = LaboratoryArt.Draw(go.transform, "კედლის კიდე", new Vector2(0, -size.y * 0.5f), CozyLabArt.SideWall, -289);
            edge.transform.localScale = new Vector3(size.x, size.y * 4, 1);
        }
        public void BuildEquipment()
        {
            if (equipmentRoot != null) { equipmentRoot.gameObject.SetActive(false); Destroy(equipmentRoot.gameObject); }
            equipmentRoot = new GameObject("შენი აღჭურვილობა").transform; equipmentRoot.SetParent(Room, false);
            foreach (var placement in GameSaveManager.Instance.Data.labPlacements)
            {
                var item = Catalog.First(c => c.ID == placement.itemID);
                if (item.Decor) { BuildDecor(item, placement); continue; }
                var at = Spot(placement.column, placement.row);
                var art = LaboratoryArt.Draw(equipmentRoot, item.Name, at, CozyLabArt.Table, 4);
                if (Benches.Is(item.ID)) art.color = Benches.TableTint(item.ID);
                AcademyArt.ContactShadow(equipmentRoot, at, 3.3f, FloorShade);
                art.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder = -50 - Mathf.RoundToInt((at.y + 0.65f) * 10);
                // Cover the full footprint up to the countertop's back edge (sprite is 1.5 units tall).
                var shape = art.gameObject.AddComponent<BoxCollider2D>(); shape.size = new Vector2(2.6f, 1.3f);
                shape.offset = new Vector2(0, 0.73f); shape.edgeRadius = 0.08f;
                shape.sharedMaterial = game.player.GetComponent<BoxCollider2D>().sharedMaterial;
                var tool = LaboratoryArt.Draw(art.transform, item.Name, new Vector2(0, 1.1f),
                    item.ID == "atom" || item.ID == "membrane" || item.ID == "gas" || item.ID == "spectroscope" ? LaboratoryArt.Device :
                    item.ID == "chromatography" ? PixelArt.Poster() : item.ID == "molecule" ? PixelArt.Globe() : Glassware.Get(Glassware.ShapeFor(item.ID), item.Color, 0.5f, 24), 6);
                if (tool.sprite.name.StartsWith("glass:")) tool.transform.localPosition = new Vector2(0, 1.3f);
                else tool.color = Color.Lerp(Color.white, item.Color, 0.35f);
                // Each station idles like the classroom tables: orbiting electrons, a bobbing molecule, shifting pH colour, twinkles, bubbles.
                tool.gameObject.AddComponent<StationIdle>().Kind = item.ID == "atom" ? 0 : item.ID == "molecule" ? 3 : item.ID == "ph" ? 5
                    : item.ID == "chromatography" || item.ID == "membrane" || item.ID == "gas" || item.ID == "spectroscope" ? 1 : 2;
                LabAtmosphere.Instance?.AddGlow(art.transform, new Vector2(0, 1.6f), Color.Lerp(item.Color, Color.white, 0.4f), 1.4f, true);
                var zone = new GameObject("ცდის დაწყება", typeof(BoxCollider2D), typeof(PersonalEquipment));
                zone.transform.SetParent(art.transform, false); zone.transform.localPosition = new Vector2(0, -0.5f);
                zone.GetComponent<BoxCollider2D>().isTrigger = true; zone.GetComponent<BoxCollider2D>().size = new Vector2(3.1f, 2.5f);
                zone.GetComponent<PersonalEquipment>().Initialize(this, item);
            }
            LabProgress.CheckFurnitureSets();
            Physics2D.SyncTransforms();
        }
        private void BuildDecor(LabEquipment item, LabPlacement placement)
        {
            var point = Spot(placement.column, placement.row);
            var sprite = DecorArt.Decor(item.ID);
            if (Opening.Enabled && placement.row == (int)Zone.Wall)
            {
                // Wall slots hang on the back wall: no footprint, used from the floor below.
                var hung = LaboratoryArt.Draw(equipmentRoot, item.Name, point, sprite, -286);
                hung.gameObject.AddComponent<PersonalDecor>().Initialize(item.ID, hung);
                var reach = new GameObject("დეკორაცია", typeof(BoxCollider2D), typeof(PersonalEquipment));
                reach.transform.SetParent(hung.transform, false); reach.transform.localPosition = new Vector2(0, BackWallY - point.y - 1.2f);
                reach.GetComponent<BoxCollider2D>().isTrigger = true; reach.GetComponent<BoxCollider2D>().size = new Vector2(2.0f, 1.6f);
                reach.GetComponent<PersonalEquipment>().Initialize(this, item);
                return;
            }
            bool flat = item.ID == "rug";
            var art = LaboratoryArt.Draw(equipmentRoot, item.Name, point + new Vector2(0, flat ? 0.5f : 0), sprite, flat ? -299 : 0);
            if (!flat)
            {
                AcademyArt.ContactShadow(equipmentRoot, point, Mathf.Min(2.4f, sprite.bounds.size.x) + 0.2f, FloorShade);
                art.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder = -50 - Mathf.RoundToInt((point.y + 0.4f) * 10);
                var shape = art.gameObject.AddComponent<BoxCollider2D>();
                float width = Mathf.Min(2.2f, sprite.bounds.size.x * 0.9f);
                shape.size = new Vector2(width, 0.6f); shape.offset = new Vector2(0, 0.35f); shape.edgeRadius = 0.06f;
                shape.sharedMaterial = game.player.GetComponent<BoxCollider2D>().sharedMaterial;
            }
            art.gameObject.AddComponent<PersonalDecor>().Initialize(item.ID, art);
            var zone = new GameObject("დეკორაცია", typeof(BoxCollider2D), typeof(PersonalEquipment));
            zone.transform.SetParent(art.transform, false); zone.transform.localPosition = new Vector2(0, flat ? 0 : -0.3f);
            zone.GetComponent<BoxCollider2D>().isTrigger = true; zone.GetComponent<BoxCollider2D>().size = new Vector2(2.4f, 2.0f);
            zone.GetComponent<PersonalEquipment>().Initialize(this, item);
        }
        public LabGame Game => game;
        private static Sprite signPlate, brassPlate;
        /// <summary>A small wooden-framed plaque with lettering, like a room sign above a door.</summary>
        public static TMPro.TMP_Text DoorSign(Transform parent, string text, Vector2 point, int order, float width = 3.6f, bool brass = false)
        {
            signPlate ??= PixelArt.Make(48, 14, (x, y) =>
            {
                if ((x == 0 || x == 47) && (y == 0 || y == 13)) return Color.clear;
                if (x == 0 || x == 47 || y == 0 || y == 13) return new Color32(52, 34, 22, 255);
                if (x == 1 || x == 46 || y == 1 || y == 12) return new Color32(150, 104, 60, 255);
                if (x == 2 || x == 45 || y == 2 || y == 11) return new Color32(104, 70, 41, 255);
                if ((x == 4 || x == 43) && (y == 4 || y == 9)) return new Color32(214, 190, 128, 255);
                return y >= 10 ? new Color32(48, 84, 69, 255) : new Color32(36, 66, 54, 255);
            });
            // The player's own door: polished brass, engraved, a screw in each corner.
            brassPlate ??= PixelArt.Make(48, 14, (x, y) =>
            {
                if ((x == 0 || x == 47) && (y == 0 || y == 13)) return Color.clear;
                if (x == 0 || x == 47 || y == 0 || y == 13) return new Color32(92, 62, 24, 255);
                if ((x == 3 || x == 44) && (y == 3 || y == 10)) return new Color32(120, 84, 36, 255);
                if (y == 12 || x == 1) return new Color32(255, 232, 160, 255);
                if (y == 1 || x == 46) return new Color32(176, 122, 50, 255);
                return (x + y) % 24 < 3 ? new Color32(248, 214, 136, 255) : new Color32(232, 186, 96, 255);
            });
            // Native plate is 3 x 0.875 units; stretch only horizontally so the frame stays crisp.
            var plate = LaboratoryArt.Draw(parent, "კარის აბრა", point, brass ? brassPlate : signPlate, order);
            plate.transform.localScale = new Vector3(width / 3f, 1, 1);
            var go = new GameObject(text, typeof(RectTransform), typeof(Canvas)); go.transform.SetParent(parent, false);
            go.transform.localPosition = point; go.transform.localScale = Vector3.one / 64;
            go.GetComponent<RectTransform>().sizeDelta = new Vector2(width * 64 - 36, 40);
            go.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace; go.GetComponent<Canvas>().sortingOrder = order + 1;
            var label = LabUI.Text(go.transform, text, 24, brass ? new Color32(64, 40, 12, 255) : LabUI.Paper);
            label.alignment = TMPro.TextAlignmentOptions.Center;
            label.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
            label.enableAutoSizing = true; label.fontSizeMin = 10; label.fontSizeMax = 24;
            label.fontStyle = TMPro.FontStyles.Bold;
            LabUI.Fill(label.rectTransform);
            return label;
        }
        public static RectTransform Label(Transform parent, string text, Vector2 point, Color color)
        {
            var go = new GameObject(text, typeof(RectTransform), typeof(Canvas)); go.transform.SetParent(parent, false);
            go.transform.localPosition = point; go.transform.localScale = Vector3.one / 65;
            go.GetComponent<RectTransform>().sizeDelta = new Vector2(380, 75);
            go.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace; go.GetComponent<Canvas>().sortingOrder = 12;
            var label = LabUI.Text(go.transform, LabUI.Prompt(text), 18, color); label.alignment = TMPro.TextAlignmentOptions.Center;
            LabUI.WorldLabel(label, color); LabUI.Fill(label.rectTransform);
            return go.GetComponent<RectTransform>();
        }
    }
    public sealed class LabDoorway : MonoBehaviour
    {
        private PersonalLab lab; private bool exit;
        public void Initialize(PersonalLab owner, bool isExit)
        {
            lab = owner; exit = isExit;
            var zone = GetComponent<BoxCollider2D>();
            Focus.Attach(gameObject, zone.size, zone.offset, () => Glow.Door).Selectable = false;
        }
        private void OnTriggerEnter2D(Collider2D other)
        { if (other.GetComponentInParent<PlayerController>() != null) lab.Travel(exit); }
    }
    public sealed class PersonalEquipment : MonoBehaviour
    {
        private PersonalLab lab; private LabEquipment item; private bool near; private GameObject prompt;
        public void Initialize(PersonalLab owner, LabEquipment equipment)
        {
            lab = owner; item = equipment;
            prompt = new GameObject("მინიშნება"); prompt.transform.SetParent(transform, false);
            PersonalLab.Label(prompt.transform, "[E] " + item.Name, new Vector2(0, 3.4f), item.Color); prompt.SetActive(false);
            var zone = GetComponent<BoxCollider2D>();
            // Machines a research project is waiting on call out in coral; decorations stay quiet.
            focus = Focus.Attach(gameObject, zone.size, zone.offset, () => item.Decor ? Glow.Optional : Waiting() != null ? Glow.Urgent : Glow.Equipment);
        }
        private Focus focus;
        /// <summary>A research project waiting on this kind of experiment takes priority over free play.</summary>
        private ProjectProgress Waiting() => item.Decor ? null : ResearchProjects.Active.FirstOrDefault(p =>
        {
            var stage = ResearchProjects.Stage(p);
            return stage != null && stage.Kind == StageKind.Experiment &&
                (stage.Target == item.ID || stage.Target == "water" && item.ID == "analysis" || stage.Target == "distill" && item.ID == "thermo");
        });
        private void Update()
        {
            focus.Near = near && lab.Inside;
            bool focused = focus.IsFocused && !LabUI.AnyOpen;
            prompt.SetActive(focused);
            if (!focused || !TouchControls.Interact) return;
            var game = lab.Game;
            if (item.Decor) { PersonalDecor.Use(game, item.ID); return; }
            var waiting = Waiting();
            Missions.Set("lab_bench_used");
            LabProgress.CountStat("activity:any"); LabProgress.CountStat("activity:" + item.ID);
            // Every lab table is a build-and-discover bench; a waiting research project rides along.
            game.Lessons.Tables.Open(LabKits.For(waiting != null ? ResearchProjects.Stage(waiting).Target : item.ID), waiting?.id);
        }
        private void OnTriggerEnter2D(Collider2D other) { if (other.GetComponentInParent<PlayerController>() != null) near = true; }
        private void OnTriggerExit2D(Collider2D other) { if (other.GetComponentInParent<PlayerController>() != null) near = false; }
    }
}
