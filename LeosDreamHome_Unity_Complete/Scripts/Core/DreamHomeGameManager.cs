using System;
using System.Collections.Generic;
using UnityEngine;

namespace LeosDreamHome
{
    public class DreamHomeGameManager : MonoBehaviour
    {
        public static DreamHomeGameManager Instance { get; private set; }

        public PlayerSaveData SaveData { get; private set; }
        public List<RoomDefinition> Rooms { get; private set; }
        public List<FurnitureDefinition> Catalog { get; private set; }
        public List<BlockShapeDefinition> Shapes { get; private set; }

        public RoomType SelectedRoom { get; set; } = RoomType.LivingRoom;

        public event Action OnStateChanged;
        public event Action<RoomType, FurnitureDefinition> OnFurniturePlaced;

        private const string SAVE_KEY = "LeosDreamHome_Complete_V1";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            InitializeCatalogs();
            LoadGame();
        }

        private void InitializeCatalogs()
        {
            Rooms = new List<RoomDefinition>
            {
                new RoomDefinition
                {
                    roomType = RoomType.LivingRoom,
                    displayName = "Living Room",
                    unlockLevel = 1,
                    wallColor = new Color(0.96f, 0.92f, 0.84f),
                    floorColor = new Color(0.76f, 0.56f, 0.38f),
                    worldCenter = new Vector2(-3.2f, 1.4f)
                },
                new RoomDefinition
                {
                    roomType = RoomType.Kitchen,
                    displayName = "Sunny Kitchen",
                    unlockLevel = 2,
                    wallColor = new Color(0.88f, 0.95f, 0.92f),
                    floorColor = new Color(0.82f, 0.80f, 0.76f),
                    worldCenter = new Vector2(3.2f, 1.4f)
                },
                new RoomDefinition
                {
                    roomType = RoomType.Bedroom,
                    displayName = "Cozy Bedroom",
                    unlockLevel = 3,
                    wallColor = new Color(0.90f, 0.88f, 0.96f),
                    floorColor = new Color(0.68f, 0.48f, 0.34f),
                    worldCenter = new Vector2(-3.2f, -1.9f)
                },
                new RoomDefinition
                {
                    roomType = RoomType.Studio,
                    displayName = "Creative Studio",
                    unlockLevel = 4,
                    wallColor = new Color(0.86f, 0.92f, 0.97f),
                    floorColor = new Color(0.55f, 0.52f, 0.50f),
                    worldCenter = new Vector2(3.2f, -1.9f)
                }
            };

            Catalog = new List<FurnitureDefinition>
            {
                // LIVING ROOM - Seating
                new FurnitureDefinition { id="lr_seat_1", name="Cardboard Sofa", room=RoomType.LivingRoom, slot=FurnitureSlotType.Seating, tier=FurnitureTier.Thrifted, cost=80, stylePoints=45, primaryColor=new Color(0.76f,0.58f,0.38f), accentColor=new Color(0.55f,0.40f,0.24f), localOffset=new Vector2(-0.9f,-0.45f), size=new Vector2(1.9f,0.75f) },
                new FurnitureDefinition { id="lr_seat_2", name="Teal Loveseat", room=RoomType.LivingRoom, slot=FurnitureSlotType.Seating, tier=FurnitureTier.ModernCozy, cost=210, stylePoints=140, primaryColor=new Color(0.20f,0.55f,0.60f), accentColor=new Color(0.92f,0.78f,0.35f), localOffset=new Vector2(-0.9f,-0.45f), size=new Vector2(2.0f,0.85f) },
                new FurnitureDefinition { id="lr_seat_3", name="Velvet Cloud Sofa", room=RoomType.LivingRoom, slot=FurnitureSlotType.Seating, tier=FurnitureTier.DesignerLuxury, cost=480, stylePoints=350, primaryColor=new Color(0.86f,0.64f,0.22f), accentColor=new Color(0.98f,0.95f,0.88f), localOffset=new Vector2(-0.9f,-0.42f), size=new Vector2(2.2f,0.92f) },
                // LIVING ROOM - Decor
                new FurnitureDefinition { id="lr_dec_1", name="Crate Coffee Table", room=RoomType.LivingRoom, slot=FurnitureSlotType.Decor, tier=FurnitureTier.Thrifted, cost=60, stylePoints=35, primaryColor=new Color(0.65f,0.48f,0.30f), accentColor=new Color(0.45f,0.32f,0.18f), localOffset=new Vector2(1.1f,-0.55f), size=new Vector2(1.1f,0.50f) },
                new FurnitureDefinition { id="lr_dec_2", name="Monstera & Oak Table", room=RoomType.LivingRoom, slot=FurnitureSlotType.Decor, tier=FurnitureTier.ModernCozy, cost=180, stylePoints=120, primaryColor=new Color(0.24f,0.64f,0.34f), accentColor=new Color(0.82f,0.62f,0.40f), localOffset=new Vector2(1.1f,-0.45f), size=new Vector2(1.2f,0.85f) },
                new FurnitureDefinition { id="lr_dec_3", name="Designer Art & Lamp", room=RoomType.LivingRoom, slot=FurnitureSlotType.Decor, tier=FurnitureTier.DesignerLuxury, cost=400, stylePoints=290, primaryColor=new Color(0.92f,0.38f,0.48f), accentColor=new Color(0.98f,0.84f,0.30f), localOffset=new Vector2(1.1f,-0.25f), size=new Vector2(1.3f,1.25f) },

                // KITCHEN - Centerpiece
                new FurnitureDefinition { id="kt_cen_1", name="Folding Camp Table", room=RoomType.Kitchen, slot=FurnitureSlotType.Centerpiece, tier=FurnitureTier.Thrifted, cost=100, stylePoints=55, primaryColor=new Color(0.66f,0.68f,0.70f), accentColor=new Color(0.42f,0.44f,0.46f), localOffset=new Vector2(-0.8f,-0.48f), size=new Vector2(1.8f,0.72f) },
                new FurnitureDefinition { id="kt_cen_2", name="Butcher Block Island", room=RoomType.Kitchen, slot=FurnitureSlotType.Centerpiece, tier=FurnitureTier.ModernCozy, cost=260, stylePoints=175, primaryColor=new Color(0.84f,0.60f,0.36f), accentColor=new Color(0.94f,0.94f,0.92f), localOffset=new Vector2(-0.8f,-0.44f), size=new Vector2(2.0f,0.85f) },
                new FurnitureDefinition { id="kt_cen_3", name="Italian Marble Island", room=RoomType.Kitchen, slot=FurnitureSlotType.Centerpiece, tier=FurnitureTier.DesignerLuxury, cost=580, stylePoints=420, primaryColor=new Color(0.95f,0.96f,0.98f), accentColor=new Color(0.85f,0.68f,0.28f), localOffset=new Vector2(-0.8f,-0.42f), size=new Vector2(2.2f,0.90f) },
                // KITCHEN - Lighting/Decor
                new FurnitureDefinition { id="kt_dec_1", name="Mini Kettle & Stool", room=RoomType.Kitchen, slot=FurnitureSlotType.Decor, tier=FurnitureTier.Thrifted, cost=75, stylePoints=40, primaryColor=new Color(0.78f,0.34f,0.28f), accentColor=new Color(0.55f,0.55f,0.55f), localOffset=new Vector2(1.2f,-0.50f), size=new Vector2(1.0f,0.65f) },
                new FurnitureDefinition { id="kt_dec_2", name="Espresso Bar Cart", room=RoomType.Kitchen, slot=FurnitureSlotType.Decor, tier=FurnitureTier.ModernCozy, cost=230, stylePoints=155, primaryColor=new Color(0.32f,0.24f,0.20f), accentColor=new Color(0.80f,0.82f,0.85f), localOffset=new Vector2(1.2f,-0.40f), size=new Vector2(1.15f,0.90f) },
                new FurnitureDefinition { id="kt_dec_3", name="Chef's Wine & Herb Wall", room=RoomType.Kitchen, slot=FurnitureSlotType.Decor, tier=FurnitureTier.DesignerLuxury, cost=490, stylePoints=350, primaryColor=new Color(0.22f,0.58f,0.36f), accentColor=new Color(0.90f,0.74f,0.26f), localOffset=new Vector2(1.2f,-0.25f), size=new Vector2(1.25f,1.20f) },

                // BEDROOM - Centerpiece
                new FurnitureDefinition { id="bd_cen_1", name="Floor Mattress", room=RoomType.Bedroom, slot=FurnitureSlotType.Centerpiece, tier=FurnitureTier.Thrifted, cost=110, stylePoints=60, primaryColor=new Color(0.52f,0.62f,0.75f), accentColor=new Color(0.88f,0.88f,0.90f), localOffset=new Vector2(-0.85f,-0.52f), size=new Vector2(1.9f,0.58f) },
                new FurnitureDefinition { id="bd_cen_2", name="Scandi Oak Bed", room=RoomType.Bedroom, slot=FurnitureSlotType.Centerpiece, tier=FurnitureTier.ModernCozy, cost=300, stylePoints=200, primaryColor=new Color(0.84f,0.72f,0.55f), accentColor=new Color(0.32f,0.56f,0.64f), localOffset=new Vector2(-0.85f,-0.44f), size=new Vector2(2.1f,0.82f) },
                new FurnitureDefinition { id="bd_cen_3", name="Royal Canopy King Bed", room=RoomType.Bedroom, slot=FurnitureSlotType.Centerpiece, tier=FurnitureTier.DesignerLuxury, cost=680, stylePoints=490, primaryColor=new Color(0.88f,0.76f,0.94f), accentColor=new Color(0.95f,0.78f,0.28f), localOffset=new Vector2(-0.85f,-0.30f), size=new Vector2(2.2f,1.15f) },
                // BEDROOM - Decor
                new FurnitureDefinition { id="bd_dec_1", name="Cardboard Nightstand", room=RoomType.Bedroom, slot=FurnitureSlotType.Decor, tier=FurnitureTier.Thrifted, cost=70, stylePoints=38, primaryColor=new Color(0.72f,0.55f,0.36f), accentColor=new Color(0.95f,0.88f,0.45f), localOffset=new Vector2(1.15f,-0.52f), size=new Vector2(0.95f,0.60f) },
                new FurnitureDefinition { id="bd_dec_2", name="Cozy Bookshelf & Rug", room=RoomType.Bedroom, slot=FurnitureSlotType.Decor, tier=FurnitureTier.ModernCozy, cost=240, stylePoints=160, primaryColor=new Color(0.68f,0.44f,0.28f), accentColor=new Color(0.90f,0.52f,0.38f), localOffset=new Vector2(1.15f,-0.32f), size=new Vector2(1.15f,1.05f) },
                new FurnitureDefinition { id="bd_dec_3", name="Boutique Vanity Suite", room=RoomType.Bedroom, slot=FurnitureSlotType.Decor, tier=FurnitureTier.DesignerLuxury, cost=520, stylePoints=380, primaryColor=new Color(0.96f,0.90f,0.92f), accentColor=new Color(0.92f,0.74f,0.28f), localOffset=new Vector2(1.15f,-0.28f), size=new Vector2(1.25f,1.15f) },

                // STUDIO - Centerpiece
                new FurnitureDefinition { id="st_cen_1", name="Milk Crate Desk", room=RoomType.Studio, slot=FurnitureSlotType.Centerpiece, tier=FurnitureTier.Thrifted, cost=130, stylePoints=70, primaryColor=new Color(0.42f,0.46f,0.54f), accentColor=new Color(0.75f,0.75f,0.78f), localOffset=new Vector2(-0.85f,-0.48f), size=new Vector2(1.9f,0.70f) },
                new FurnitureDefinition { id="st_cen_2", name="Walnut Standing Desk", room=RoomType.Studio, slot=FurnitureSlotType.Centerpiece, tier=FurnitureTier.ModernCozy, cost=340, stylePoints=230, primaryColor=new Color(0.56f,0.36f,0.22f), accentColor=new Color(0.24f,0.26f,0.30f), localOffset=new Vector2(-0.85f,-0.40f), size=new Vector2(2.1f,0.88f) },
                new FurnitureDefinition { id="st_cen_3", name="Pro Creator Battlestation", room=RoomType.Studio, slot=FurnitureSlotType.Centerpiece, tier=FurnitureTier.DesignerLuxury, cost=780, stylePoints=580, primaryColor=new Color(0.22f,0.72f,0.95f), accentColor=new Color(0.85f,0.35f,0.92f), localOffset=new Vector2(-0.85f,-0.34f), size=new Vector2(2.25f,1.05f) },
                // STUDIO - Decor
                new FurnitureDefinition { id="st_dec_1", name="Sketchpad Easel", room=RoomType.Studio, slot=FurnitureSlotType.Decor, tier=FurnitureTier.Thrifted, cost=90, stylePoints=50, primaryColor=new Color(0.82f,0.68f,0.46f), accentColor=new Color(0.96f,0.96f,0.96f), localOffset=new Vector2(1.15f,-0.38f), size=new Vector2(1.0f,0.95f) },
                new FurnitureDefinition { id="st_dec_2", name="Acoustic Guitar & Amp", room=RoomType.Studio, slot=FurnitureSlotType.Decor, tier=FurnitureTier.ModernCozy, cost=280, stylePoints=190, primaryColor=new Color(0.84f,0.48f,0.22f), accentColor=new Color(0.20f,0.20f,0.22f), localOffset=new Vector2(1.15f,-0.36f), size=new Vector2(1.15f,0.98f) },
                new FurnitureDefinition { id="st_dec_3", name="Neon Gallery & Synth", room=RoomType.Studio, slot=FurnitureSlotType.Decor, tier=FurnitureTier.DesignerLuxury, cost=600, stylePoints=440, primaryColor=new Color(0.95f,0.28f,0.68f), accentColor=new Color(0.25f,0.92f,0.88f), localOffset=new Vector2(1.15f,-0.26f), size=new Vector2(1.25f,1.18f) }
            };

            Shapes = new List<BlockShapeDefinition>
            {
                new BlockShapeDefinition("Dot",      new Color(0.98f, 0.80f, 0.22f), new Vector2Int(0,0)),
                new BlockShapeDefinition("DominoH",  new Color(0.25f, 0.78f, 0.92f), new Vector2Int(0,0), new Vector2Int(1,0)),
                new BlockShapeDefinition("DominoV",  new Color(0.25f, 0.78f, 0.92f), new Vector2Int(0,0), new Vector2Int(0,1)),
                new BlockShapeDefinition("Bar3H",    new Color(0.32f, 0.84f, 0.48f), new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,0)),
                new BlockShapeDefinition("Bar3V",    new Color(0.32f, 0.84f, 0.48f), new Vector2Int(0,0), new Vector2Int(0,1), new Vector2Int(0,2)),
                new BlockShapeDefinition("Box2x2",   new Color(0.96f, 0.54f, 0.24f), new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(1,1)),
                new BlockShapeDefinition("CornerL",  new Color(0.76f, 0.42f, 0.94f), new Vector2Int(0,0), new Vector2Int(0,1), new Vector2Int(1,0)),
                new BlockShapeDefinition("CornerJ",  new Color(0.76f, 0.42f, 0.94f), new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(1,1)),
                new BlockShapeDefinition("Tee",      new Color(0.94f, 0.36f, 0.56f), new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,0), new Vector2Int(1,1))
            };
        }

        public bool IsRoomUnlocked(RoomType room)
        {
            return SaveData.unlockedRoomIndices.Contains((int)room);
        }

        public RoomDefinition GetRoomDef(RoomType room)
        {
            return Rooms.Find(r => r.roomType == room);
        }

        public int GetTotalStylePoints()
        {
            int total = 0;
            foreach (var rec in SaveData.equippedSlots)
            {
                var item = Catalog.Find(c => c.id == rec.furnitureId);
                if (item != null) total += item.stylePoints;
            }
            return total;
        }

        public string GetHouseWorthRank()
        {
            int sp = GetTotalStylePoints();
            if (sp >= 2400) return "Architectural Masterpiece";
            if (sp >= 1600) return "Luxury Designer Villa";
            if (sp >= 900)  return "Modern Dream Home";
            if (sp >= 350)  return "Cozy Starter House";
            return "Empty Fixer-Upper";
        }

        public bool IsOwned(string furnitureId) => SaveData.ownedFurnitureIds.Contains(furnitureId);

        public bool IsEquipped(string furnitureId)
        {
            return SaveData.equippedSlots.Exists(e => e.furnitureId == furnitureId);
        }

        public FurnitureDefinition GetEquippedItem(RoomType room, FurnitureSlotType slot)
        {
            string key = $"{room}_{slot}";
            var rec = SaveData.equippedSlots.Find(e => e.slotKey == key);
            if (rec == null || string.IsNullOrEmpty(rec.furnitureId)) return null;
            return Catalog.Find(c => c.id == rec.furnitureId);
        }

        public bool TryBuyOrEquip(FurnitureDefinition item)
        {
            if (!IsRoomUnlocked(item.room)) return false;

            if (!IsOwned(item.id))
            {
                if (SaveData.coins < item.cost) return false;
                SaveData.coins -= item.cost;
                SaveData.ownedFurnitureIds.Add(item.id);
            }

            string key = $"{item.room}_{item.slot}";
            SaveData.equippedSlots.RemoveAll(e => e.slotKey == key);
            SaveData.equippedSlots.Add(new EquippedSlotRecord { slotKey = key, furnitureId = item.id });

            SaveGame();
            OnStateChanged?.Invoke();
            OnFurniturePlaced?.Invoke(item.room, item);
            return true;
        }

        public List<RoomType> CompleteCurrentLevel(int coinsEarned)
        {
            SaveData.coins += coinsEarned;
            SaveData.currentLevel++;

            List<RoomType> newlyUnlocked = new List<RoomType>();
            foreach (var room in Rooms)
            {
                if (SaveData.currentLevel >= room.unlockLevel && !IsRoomUnlocked(room.roomType))
                {
                    SaveData.unlockedRoomIndices.Add((int)room.roomType);
                    newlyUnlocked.Add(room.roomType);
                    SelectedRoom = room.roomType;
                }
            }

            SaveGame();
            OnStateChanged?.Invoke();
            return newlyUnlocked;
        }

        public void ResetProgress()
        {
            PlayerPrefs.DeleteKey(SAVE_KEY);
            SaveData = new PlayerSaveData();
            SelectedRoom = RoomType.LivingRoom;
            SaveGame();
            OnStateChanged?.Invoke();
        }

        public void SaveGame()
        {
            PlayerPrefs.SetString(SAVE_KEY, JsonUtility.ToJson(SaveData));
            PlayerPrefs.Save();
        }

        public void LoadGame()
        {
            if (PlayerPrefs.HasKey(SAVE_KEY))
            {
                SaveData = JsonUtility.FromJson<PlayerSaveData>(PlayerPrefs.GetString(SAVE_KEY));
                if (SaveData == null) SaveData = new PlayerSaveData();
            }
            else
            {
                SaveData = new PlayerSaveData();
            }
        }
    }
}
