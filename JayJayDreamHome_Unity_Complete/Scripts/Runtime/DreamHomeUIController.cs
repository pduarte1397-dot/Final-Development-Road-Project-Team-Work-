using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LeosDreamHome
{
    public class DreamHomeUIController : MonoBehaviour
    {
        private Font _font;
        private Text _coinsText;
        private Text _stylePointsText;
        private Text _rankText;
        private Text _levelBtnText;
        private Text _roomHeaderText;
        private Text _toastText;
        private float _toastTimer;

        private RectTransform _catalogContent;
        private readonly List<Button> _roomTabButtons = new List<Button>();
        private readonly List<Image> _roomTabImages = new List<Image>();

        private HybridPuzzleController _puzzleController;
        private HouseWorldBuilder _worldBuilder;

        public void Initialize(HouseWorldBuilder worldBuilder)
        {
            _worldBuilder = worldBuilder;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_font == null) _font = Font.CreateDynamicFontFromOSFont("Arial", 16);

            BuildMainCanvas();

            DreamHomeGameManager.Instance.OnStateChanged += RefreshAllUI;
            RefreshAllUI();
        }

        private void OnDestroy()
        {
            if (DreamHomeGameManager.Instance != null)
                DreamHomeGameManager.Instance.OnStateChanged -= RefreshAllUI;
        }

        private void Update()
        {
            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.deltaTime;
                if (_toastTimer <= 0f && _toastText != null)
                    _toastText.transform.parent.gameObject.SetActive(false);
            }
        }

        private void BuildMainCanvas()
        {
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 800);
            scaler.matchWidthOrHeight = 0.5f;
            gameObject.AddComponent<GraphicRaycaster>();

            // TOP HUD BAR
            RectTransform topBar = CreatePanel("TopHUD", transform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -68), Vector2.zero, new Color(0.12f, 0.14f, 0.20f, 0.95f));

            _coinsText = CreateText("CoinsTxt", topBar, new Vector2(24, -14), new Vector2(210, 40), "Coins: 250", 22, TextAnchor.MiddleLeft, new Color(0.98f, 0.82f, 0.28f));
            _stylePointsText = CreateText("StyleTxt", topBar, new Vector2(240, -14), new Vector2(250, 40), "Style Points: 0", 22, TextAnchor.MiddleLeft, new Color(0.45f, 0.88f, 0.98f));
            _rankText = CreateText("RankTxt", topBar, new Vector2(500, -14), new Vector2(340, 40), "Empty Fixer-Upper", 20, TextAnchor.MiddleLeft, new Color(0.85f, 0.92f, 0.85f));

            // Play Level Button
            RectTransform playBtnRt = CreatePanel("PlayLevelBtn", topBar, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-285, -24), new Vector2(-95, 24), new Color(0.24f, 0.74f, 0.42f));
            Button playBtn = playBtnRt.gameObject.AddComponent<Button>();
            playBtn.onClick.AddListener(() => _puzzleController.StartLevel(DreamHomeGameManager.Instance.SaveData.currentLevel));
            _levelBtnText = CreateText("Lbl", playBtnRt, Vector2.zero, Vector2.zero, "Play Level 1", 19, TextAnchor.MiddleCenter, Color.white, true);

            // Reset Save Button
            RectTransform resetBtnRt = CreatePanel("ResetBtn", topBar, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-85, -20), new Vector2(-16, 20), new Color(0.42f, 0.30f, 0.32f));
            Button resetBtn = resetBtnRt.gameObject.AddComponent<Button>();
            resetBtn.onClick.AddListener(() =>
            {
                DreamHomeGameManager.Instance.ResetProgress();
                ShowToast("Save reset! Welcome back to Leo's empty house.");
            });
            CreateText("Lbl", resetBtnRt, Vector2.zero, Vector2.zero, "Reset", 14, TextAnchor.MiddleCenter, Color.white, true);

            // Toast Notification Banner
            RectTransform toastBg = CreatePanel("ToastBanner", transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-320, -118), new Vector2(320, -78), new Color(0.16f, 0.20f, 0.28f, 0.95f));
            _toastText = CreateText("ToastTxt", toastBg, Vector2.zero, Vector2.zero, "", 16, TextAnchor.MiddleCenter, new Color(0.98f, 0.88f, 0.42f), true);
            toastBg.gameObject.SetActive(false);

            // BOTTOM DESIGN CATALOG DRAWER
            RectTransform drawer = CreatePanel("DesignDrawer", transform, new Vector2(0, 0), new Vector2(1, 0), Vector2.zero, new Vector2(0, 210), new Color(0.12f, 0.14f, 0.20f, 0.96f));

            // Room Tabs
            var rooms = DreamHomeGameManager.Instance.Rooms;
            for (int i = 0; i < rooms.Count; i++)
            {
                int idx = i;
                RoomType rType = rooms[i].roomType;
                float x0 = 20f + i * 175f;
                RectTransform tabRt = CreatePanel($"Tab_{rType}", drawer, new Vector2(0, 1), new Vector2(0, 1), new Vector2(x0, -44), new Vector2(x0 + 165f, -8), new Color(0.22f, 0.26f, 0.36f));
                Button tabBtn = tabRt.gameObject.AddComponent<Button>();
                tabBtn.onClick.AddListener(() =>
                {
                    DreamHomeGameManager.Instance.SelectedRoom = rType;
                    if (_worldBuilder != null && DreamHomeGameManager.Instance.IsRoomUnlocked(rType))
                        _worldBuilder.MoveLeoToRoom(rType);
                    RefreshAllUI();
                });
                CreateText("TabLbl", tabRt, Vector2.zero, Vector2.zero, rooms[i].displayName, 15, TextAnchor.MiddleCenter, Color.white, true);
                _roomTabButtons.Add(tabBtn);
                _roomTabImages.Add(tabRt.GetComponent<Image>());
            }

            _roomHeaderText = CreateText("RoomStatus", drawer, new Vector2(740, -10), new Vector2(510, 32), "", 16, TextAnchor.MiddleRight, new Color(0.75f, 0.85f, 0.95f));

            // Horizontal Scroll View for Furniture Cards
            RectTransform scrollArea = CreatePanel("CatalogScroll", drawer, new Vector2(0, 0), new Vector2(1, 1), new Vector2(20, 12), new Vector2(-20, -52), new Color(0.09f, 0.11f, 0.16f));
            ScrollRect scrollRect = scrollArea.gameObject.AddComponent<ScrollRect>();
            scrollRect.horizontal = true;
            scrollRect.vertical = false;
            scrollArea.gameObject.AddComponent<RectMask2D>();

            GameObject contentGo = new GameObject("Content");
            contentGo.transform.SetParent(scrollArea, false);
            _catalogContent = contentGo.AddComponent<RectTransform>();
            _catalogContent.anchorMin = new Vector2(0, 0);
            _catalogContent.anchorMax = new Vector2(0, 1);
            _catalogContent.pivot = new Vector2(0, 0.5f);
            _catalogContent.sizeDelta = new Vector2(1400, 0);
            scrollRect.content = _catalogContent;

            // Hybrid Puzzle Modal
            GameObject puzzleGo = new GameObject("HybridPuzzleModal");
            puzzleGo.transform.SetParent(transform, false);
            _puzzleController = puzzleGo.AddComponent<HybridPuzzleController>();
            _puzzleController.BuildUI(transform, _font);
            _puzzleController.OnVictory += (coins, newlyUnlocked) =>
            {
                string msg = $"Level Complete! +{coins} Coins earned!";
                if (newlyUnlocked.Count > 0)
                    msg += $" UNLOCKED: {newlyUnlocked[0]}!";
                ShowToast(msg);
                RefreshAllUI();
            };
            puzzleGo.SetActive(false);
        }

        public void RefreshAllUI()
        {
            var gm = DreamHomeGameManager.Instance;
            if (gm == null) return;

            _coinsText.text = $"Coins: {gm.SaveData.coins}";
            _stylePointsText.text = $"Style Points: {gm.GetTotalStylePoints()}";
            _rankText.text = $"Worth: {gm.GetHouseWorthRank()}";
            _levelBtnText.text = $"Play Level {gm.SaveData.currentLevel}";

            for (int i = 0; i < gm.Rooms.Count; i++)
            {
                RoomType r = gm.Rooms[i].roomType;
                bool unlocked = gm.IsRoomUnlocked(r);
                bool selected = gm.SelectedRoom == r;

                if (selected) _roomTabImages[i].color = new Color(0.26f, 0.58f, 0.86f);
                else if (unlocked) _roomTabImages[i].color = new Color(0.22f, 0.26f, 0.36f);
                else _roomTabImages[i].color = new Color(0.16f, 0.16f, 0.20f);

                Text lbl = _roomTabButtons[i].GetComponentInChildren<Text>();
                lbl.text = unlocked ? gm.Rooms[i].displayName : $"[Locked Lv.{gm.Rooms[i].unlockLevel}]";
            }

            RoomDefinition activeDef = gm.GetRoomDef(gm.SelectedRoom);
            bool activeUnlocked = gm.IsRoomUnlocked(gm.SelectedRoom);
            _roomHeaderText.text = activeUnlocked
                ? $"Designing: {activeDef.displayName} (Higher tier furniture = more Style Points)"
                : $"Complete Level {activeDef.unlockLevel - 1} to unlock {activeDef.displayName}!";

            RebuildFurnitureCards(activeUnlocked);
        }

        private void RebuildFurnitureCards(bool roomUnlocked)
        {
            foreach (Transform child in _catalogContent)
                Destroy(child.gameObject);

            var gm = DreamHomeGameManager.Instance;
            var items = gm.Catalog.FindAll(f => f.room == gm.SelectedRoom);

            float cardWidth = 215f;
            float spacing = 14f;
            _catalogContent.sizeDelta = new Vector2(Mathf.Max(1240f, items.Count * (cardWidth + spacing) + 20f), 0f);

            for (int i = 0; i < items.Count; i++)
            {
                FurnitureDefinition item = items[i];
                float x = 10f + i * (cardWidth + spacing);

                RectTransform card = CreatePanel($"Item_{item.id}", _catalogContent, new Vector2(0, 0), new Vector2(0, 1),
                    new Vector2(x, 8f), new Vector2(x + cardWidth, -8f), new Color(0.16f, 0.19f, 0.27f));

                // Tier badge & swatch
                string tierLabel = item.tier == FurnitureTier.Thrifted ? "TIER 1: THRIFTED"
                                 : item.tier == FurnitureTier.ModernCozy ? "TIER 2: MODERN"
                                 : "TIER 3: LUXURY";
                Color tierColor = item.tier == FurnitureTier.Thrifted ? new Color(0.68f, 0.62f, 0.54f)
                                : item.tier == FurnitureTier.ModernCozy ? new Color(0.36f, 0.78f, 0.86f)
                                : new Color(0.96f, 0.76f, 0.24f);

                CreateText("Tier", card, new Vector2(10, -6), new Vector2(195, 20), tierLabel, 11, TextAnchor.MiddleLeft, tierColor);
                CreatePanel("Swatch", card, new Vector2(0, 1), new Vector2(0, 1), new Vector2(10, -56), new Vector2(44, -28), item.primaryColor);
                CreateText("Name", card, new Vector2(52, -26), new Vector2(155, 34), item.name, 14, TextAnchor.MiddleLeft, Color.white);
                CreateText("SP", card, new Vector2(10, -60), new Vector2(195, 22), $"+{item.stylePoints} Style Points", 13, TextAnchor.MiddleLeft, new Color(0.45f, 0.92f, 0.62f));

                bool owned = gm.IsOwned(item.id);
                bool equipped = gm.IsEquipped(item.id);

                string btnText = !roomUnlocked ? "Locked"
                               : equipped ? "Equipped"
                               : owned ? "Equip"
                               : $"Buy ({item.cost}c)";

                Color btnColor = !roomUnlocked ? new Color(0.28f, 0.28f, 0.32f)
                               : equipped ? new Color(0.25f, 0.55f, 0.38f)
                               : owned ? new Color(0.26f, 0.54f, 0.82f)
                               : (gm.SaveData.coins >= item.cost ? new Color(0.86f, 0.62f, 0.18f) : new Color(0.45f, 0.28f, 0.28f));

                RectTransform btnRt = CreatePanel("ActionBtn", card, new Vector2(0, 0), new Vector2(1, 0), new Vector2(10, 8), new Vector2(-10, 38), btnColor);
                Button btn = btnRt.gameObject.AddComponent<Button>();
                btn.interactable = roomUnlocked && !equipped;
                btn.onClick.AddListener(() =>
                {
                    if (gm.TryBuyOrEquip(item))
                        ShowToast($"Placed {item.name}! (+{item.stylePoints} Style Points)");
                    else
                        ShowToast("Not enough coins! Beat a puzzle level to earn more.");
                });
                CreateText("BtnLbl", btnRt, Vector2.zero, Vector2.zero, btnText, 14, TextAnchor.MiddleCenter, Color.white, true);
            }
        }

        private void ShowToast(string message)
        {
            if (_toastText == null) return;
            _toastText.text = message;
            _toastText.transform.parent.gameObject.SetActive(true);
            _toastTimer = 3.2f;
        }

        private RectTransform CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            Image img = go.AddComponent<Image>();
            img.sprite = ProceduralSpriteFactory.GetRoundedSquare();
            img.type = Image.Type.Sliced;
            img.color = color;
            return rt;
        }

        private Text CreateText(string name, Transform parent, Vector2 pos, Vector2 size, string content, int fontSize, TextAnchor align, Color color, bool stretch = false)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            if (stretch)
            {
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
            }
            else
            {
                rt.anchorMin = new Vector2(0, 1);
                rt.anchorMax = new Vector2(0, 1);
                rt.pivot = new Vector2(0, 1);
                rt.anchoredPosition = pos;
                rt.sizeDelta = size;
            }
            Text txt = go.AddComponent<Text>();
            txt.font = _font;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.alignment = align;
            txt.color = color;
            return txt;
        }
    }
}
