using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace LeosDreamHome
{
    public class HouseWorldBuilder : MonoBehaviour
    {
        private class RoomVisual
        {
            public RoomDefinition def;
            public GameObject lockOverlay;
            public SpriteRenderer seatBase;
            public SpriteRenderer seatAccent;
            public SpriteRenderer decorBase;
            public SpriteRenderer decorAccent;
        }

        private readonly Dictionary<RoomType, RoomVisual> _roomVisuals = new Dictionary<RoomType, RoomVisual>();
        private Transform _leoTransform;
        private Vector3 _leoTargetPos;
        private float _leoCelebrateTimer;

        private void Start()
        {
            BuildHouseExteriorAndRooms();
            BuildLeoCharacter();

            if (DreamHomeGameManager.Instance != null)
            {
                DreamHomeGameManager.Instance.OnStateChanged += RefreshAllRooms;
                DreamHomeGameManager.Instance.OnFurniturePlaced += OnFurniturePlaced;
                RefreshAllRooms();
            }
        }

        private void OnDestroy()
        {
            if (DreamHomeGameManager.Instance != null)
            {
                DreamHomeGameManager.Instance.OnStateChanged -= RefreshAllRooms;
                DreamHomeGameManager.Instance.OnFurniturePlaced -= OnFurniturePlaced;
            }
        }

        private void Update()
        {
            if (_leoTransform == null) return;

            Vector3 current = _leoTransform.position;
            Vector3 target = new Vector3(_leoTargetPos.x, _leoTargetPos.y, current.z);
            float dist = Vector2.Distance(current, target);

            if (dist > 0.03f)
            {
                _leoTransform.position = Vector3.MoveTowards(current, target, 4.2f * Time.deltaTime);
                float bob = Mathf.Abs(Mathf.Sin(Time.time * 14f)) * 0.12f;
                _leoTransform.GetChild(0).localPosition = new Vector3(0, bob, 0);
            }
            else if (_leoCelebrateTimer > 0f)
            {
                _leoCelebrateTimer -= Time.deltaTime;
                float jump = Mathf.Abs(Mathf.Sin(_leoCelebrateTimer * 16f)) * 0.25f;
                _leoTransform.GetChild(0).localPosition = new Vector3(0, jump, 0);
            }
            else
            {
                _leoTransform.GetChild(0).localPosition = Vector3.zero;
            }
        }

        private void BuildHouseExteriorAndRooms()
        {
            Sprite sq = ProceduralSpriteFactory.GetWhiteSquare();
            Sprite rounded = ProceduralSpriteFactory.GetRoundedSquare();

            // Sky & Grass backdrop
            CreateSprite("GrassGround", transform, sq, new Vector3(0, -4.4f, 5f), new Vector3(24f, 2.2f, 1f), new Color(0.38f, 0.70f, 0.36f), -20);

            // House Shell & Roof
            CreateSprite("HouseOuterFrame", transform, sq, new Vector3(0, -0.25f, 3f), new Vector3(13.2f, 7.1f, 1f), new Color(0.32f, 0.24f, 0.20f), -10);
            CreateSprite("HouseRoof", transform, sq, new Vector3(0, 3.65f, 2f), new Vector3(14.0f, 0.85f, 1f), new Color(0.76f, 0.28f, 0.24f), -5);
            CreateSprite("Chimney", transform, sq, new Vector3(4.6f, 4.35f, 2.5f), new Vector3(0.85f, 1.1f, 1f), new Color(0.58f, 0.22f, 0.20f), -6);

            foreach (var roomDef in DreamHomeGameManager.Instance.Rooms)
            {
                GameObject roomRoot = new GameObject($"Room_{roomDef.roomType}");
                roomRoot.transform.SetParent(transform);
                roomRoot.transform.position = new Vector3(roomDef.worldCenter.x, roomDef.worldCenter.y, 0f);

                // Wall & Floor
                CreateSprite("Wall", roomRoot.transform, sq, new Vector3(0, 0.25f, 1f), new Vector3(6.1f, 2.6f, 1f), roomDef.wallColor, 0);
                CreateSprite("Floor", roomRoot.transform, sq, new Vector3(0, -1.25f, 1f), new Vector3(6.1f, 0.45f, 1f), roomDef.floorColor, 1);

                // Window
                CreateSprite("WindowFrame", roomRoot.transform, sq, new Vector3(0, 0.55f, 0.8f), new Vector3(1.4f, 1.1f, 1f), new Color(0.45f, 0.32f, 0.22f), 2);
                CreateSprite("WindowGlass", roomRoot.transform, sq, new Vector3(0, 0.55f, 0.7f), new Vector3(1.2f, 0.9f, 1f), new Color(0.78f, 0.92f, 0.99f), 3);

                // Furniture Slot 1 (Seating / Centerpiece)
                var seatBase = CreateSprite("Slot1_Base", roomRoot.transform, rounded, new Vector3(-0.9f, -0.5f, 0f), Vector3.one, Color.white, 5);
                var seatAccent = CreateSprite("Slot1_Accent", roomRoot.transform, rounded, new Vector3(-0.9f, -0.35f, -0.1f), Vector3.one, Color.white, 6);
                seatBase.gameObject.SetActive(false);
                seatAccent.gameObject.SetActive(false);

                // Furniture Slot 2 (Decor)
                var decorBase = CreateSprite("Slot2_Base", roomRoot.transform, rounded, new Vector3(1.1f, -0.5f, 0f), Vector3.one, Color.white, 5);
                var decorAccent = CreateSprite("Slot2_Accent", roomRoot.transform, rounded, new Vector3(1.1f, -0.35f, -0.1f), Vector3.one, Color.white, 6);
                decorBase.gameObject.SetActive(false);
                decorAccent.gameObject.SetActive(false);

                // Locked Room Fog Overlay
                var lockGo = new GameObject("LockedOverlay");
                lockGo.transform.SetParent(roomRoot.transform);
                lockGo.transform.localPosition = new Vector3(0, -0.1f, -1f);
                var lockSr = lockGo.AddComponent<SpriteRenderer>();
                lockSr.sprite = sq;
                lockSr.color = new Color(0.14f, 0.16f, 0.22f, 0.84f);
                lockSr.sortingOrder = 25;
                lockGo.transform.localScale = new Vector3(6.15f, 3.15f, 1f);

                _roomVisuals[roomDef.roomType] = new RoomVisual
                {
                    def = roomDef,
                    lockOverlay = lockGo,
                    seatBase = seatBase,
                    seatAccent = seatAccent,
                    decorBase = decorBase,
                    decorAccent = decorAccent
                };
            }
        }

        private void BuildLeoCharacter()
        {
            Sprite sq = ProceduralSpriteFactory.GetRoundedSquare();
            Sprite circle = ProceduralSpriteFactory.GetCircle();

            GameObject leoRoot = new GameObject("LeoCharacter");
            leoRoot.transform.SetParent(transform);
            Vector2 startRoom = DreamHomeGameManager.Instance.Rooms[0].worldCenter;
            leoRoot.transform.position = new Vector3(startRoom.x, startRoom.y - 0.65f, -0.5f);
            _leoTransform = leoRoot.transform;
            _leoTargetPos = _leoTransform.position;

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(leoRoot.transform);
            visual.transform.localPosition = Vector3.zero;

            // Body (Cozy sweater)
            CreateSprite("Torso", visual.transform, sq, new Vector3(0, 0.25f, 0f), new Vector3(0.48f, 0.55f, 1f), new Color(0.22f, 0.52f, 0.88f), 15);
            // Head
            CreateSprite("Head", visual.transform, circle, new Vector3(0, 0.72f, 0f), new Vector3(0.46f, 0.46f, 1f), new Color(0.98f, 0.80f, 0.66f), 16);
            // Hair
            CreateSprite("Hair", visual.transform, circle, new Vector3(0, 0.84f, -0.05f), new Vector3(0.48f, 0.28f, 1f), new Color(0.28f, 0.18f, 0.12f), 17);
        }

        public void MoveLeoToRoom(RoomType room)
        {
            var def = DreamHomeGameManager.Instance.GetRoomDef(room);
            if (def != null)
            {
                _leoTargetPos = new Vector3(def.worldCenter.x, def.worldCenter.y - 0.65f, -0.5f);
            }
        }

        private void OnFurniturePlaced(RoomType room, FurnitureDefinition item)
        {
            MoveLeoToRoom(room);
            _leoCelebrateTimer = 1.1f;
            RefreshAllRooms();
        }

        public void RefreshAllRooms()
        {
            var gm = DreamHomeGameManager.Instance;
            if (gm == null) return;

            foreach (var kvp in _roomVisuals)
            {
                RoomType rType = kvp.Key;
                RoomVisual vis = kvp.Value;

                bool unlocked = gm.IsRoomUnlocked(rType);
                vis.lockOverlay.SetActive(!unlocked);

                FurnitureSlotType primarySlot = (rType == RoomType.LivingRoom) ? FurnitureSlotType.Seating : FurnitureSlotType.Centerpiece;
                FurnitureDefinition item1 = gm.GetEquippedItem(rType, primarySlot);
                ApplyFurnitureSprite(item1, vis.seatBase, vis.seatAccent);

                FurnitureDefinition item2 = gm.GetEquippedItem(rType, FurnitureSlotType.Decor);
                ApplyFurnitureSprite(item2, vis.decorBase, vis.decorAccent);
            }
        }

        private void ApplyFurnitureSprite(FurnitureDefinition item, SpriteRenderer baseSr, SpriteRenderer accentSr)
        {
            if (item == null)
            {
                baseSr.gameObject.SetActive(false);
                accentSr.gameObject.SetActive(false);
                return;
            }

            baseSr.gameObject.SetActive(true);
            accentSr.gameObject.SetActive(true);

            baseSr.transform.localPosition = new Vector3(item.localOffset.x, item.localOffset.y, 0f);
            baseSr.transform.localScale = new Vector3(item.size.x, item.size.y, 1f);
            baseSr.color = item.primaryColor;

            accentSr.transform.localPosition = new Vector3(item.localOffset.x, item.localOffset.y + item.size.y * 0.22f, -0.05f);
            accentSr.transform.localScale = new Vector3(item.size.x * 0.72f, item.size.y * 0.36f, 1f);
            accentSr.color = item.accentColor;
        }

        private SpriteRenderer CreateSprite(string name, Transform parent, Sprite sprite, Vector3 localPos, Vector3 scale, Color color, int order)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = order;
            return sr;
        }
    }
}
