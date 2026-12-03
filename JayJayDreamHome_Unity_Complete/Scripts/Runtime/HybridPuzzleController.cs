using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LeosDreamHome
{
    public class HybridPuzzleController : MonoBehaviour
    {
        public const int GRID_SIZE = 8;
        public const int TRAY_LIMIT = 7;

        private struct CellState
        {
            public bool occupied;
            public Color color;
            public EmojiSuit emoji;
        }

        private class DockPiece
        {
            public BlockShapeDefinition shape;
            public EmojiSuit[] cellEmojis;
            public GameObject rootObj;
            public bool used;
        }

        private CellState[,] _grid = new CellState[GRID_SIZE, GRID_SIZE];
        private Image[,] _cellImages = new Image[GRID_SIZE, GRID_SIZE];
        private Image[,] _cellBadges = new Image[GRID_SIZE, GRID_SIZE];
        private Text[,] _cellTexts = new Text[GRID_SIZE, GRID_SIZE];

        private List<EmojiSuit> _trayCards = new List<EmojiSuit>();
        private Image[] _traySlotBgs = new Image[TRAY_LIMIT];
        private Text[] _traySlotTexts = new Text[TRAY_LIMIT];

        private DockPiece[] _dockPieces = new DockPiece[3];
        private RectTransform _boardRect;
        private RectTransform _dockRect;
        private RectTransform _dragLayer;

        private Text _scoreText;
        private Text _statusBannerText;
        private Image _progressFill;

        private int _score;
        private int _targetScore;
        private int _coinReward;
        private Font _uiFont;

        public Action<int, List<RoomType>> OnVictory;
        public Action OnClosed;

        public void BuildUI(Transform parentCanvas, Font font)
        {
            _uiFont = font;

            // Dimmed full-screen backdrop
            RectTransform root = CreatePanel("PuzzleModal", parentCanvas, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.08f, 0.10f, 0.16f, 0.94f));

            // Center Card Container
            RectTransform card = CreatePanel("PuzzleCard", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-280f, -430f), new Vector2(280f, 430f), new Color(0.14f, 0.17f, 0.25f, 1f));

            // Header Bar
            _scoreText = CreateText("ScoreText", card, new Vector2(20, -18), new Vector2(360, 42), "Score: 0 / 1000", 24, TextAnchor.MiddleLeft, Color.white);
            Button closeBtn = CreateButton("CloseBtn", card, new Vector2(465, -18), new Vector2(75, 42), "Exit", new Color(0.75f, 0.28f, 0.28f), () =>
            {
                gameObject.SetActive(false);
                OnClosed?.Invoke();
            });

            // Progress Bar
            RectTransform progBg = CreatePanel("ProgressBg", card, new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, -76), new Vector2(-20, -64), new Color(0.22f, 0.26f, 0.36f));
            _progressFill = CreatePanel("ProgressFill", progBg, new Vector2(0, 0), new Vector2(0, 1), Vector2.zero, Vector2.zero, new Color(0.30f, 0.85f, 0.52f)).GetComponent<Image>();

            // Solitaire Combo Tray (7 slots)
            CreateText("TrayLabel", card, new Vector2(20, -84), new Vector2(520, 26), "SOLITAIRE TRAY: Match 3 of a kind or [KEY + BOX + HOME] Run!", 14, TextAnchor.MiddleLeft, new Color(0.95f, 0.82f, 0.38f));
            RectTransform trayRow = CreatePanel("SolitaireTray", card, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-250f, -172f), new Vector2(250f, -112f), new Color(0.10f, 0.12f, 0.18f));

            for (int i = 0; i < TRAY_LIMIT; i++)
            {
                float x = -210f + i * 70f;
                RectTransform slot = CreatePanel($"TraySlot_{i}", trayRow, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x - 30f, -25f), new Vector2(x + 30f, 25f), new Color(0.20f, 0.24f, 0.34f));
                _traySlotBgs[i] = slot.GetComponent<Image>();
                _traySlotTexts[i] = CreateText("Txt", slot, Vector2.zero, Vector2.zero, "", 13, TextAnchor.MiddleCenter, Color.white, true);
            }

            // Status Banner
            _statusBannerText = CreateText("Banner", card, new Vector2(20, -178), new Vector2(520, 28), "Drag blocks onto the 8x8 board to clear lines & collect cards!", 15, TextAnchor.MiddleCenter, new Color(0.65f, 0.90f, 1f));

            // 8x8 Grid Board
            float cellStep = 54f;
            float boardPx = GRID_SIZE * cellStep;
            _boardRect = CreatePanel("Board8x8", card, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-boardPx * 0.5f, -212f - boardPx), new Vector2(boardPx * 0.5f, -212f), new Color(0.09f, 0.11f, 0.16f));

            for (int y = 0; y < GRID_SIZE; y++)
            {
                for (int x = 0; x < GRID_SIZE; x++)
                {
                    float px = x * cellStep;
                    float py = y * cellStep;
                    RectTransform cell = CreatePanel($"Cell_{x}_{y}", _boardRect, Vector2.zero, Vector2.zero, new Vector2(px + 2f, py + 2f), new Vector2(px + cellStep - 2f, py + cellStep - 2f), new Color(0.19f, 0.23f, 0.32f));
                    _cellImages[x, y] = cell.GetComponent<Image>();

                    RectTransform badge = CreatePanel("Badge", cell, new Vector2(0.15f, 0.15f), new Vector2(0.85f, 0.85f), Vector2.zero, Vector2.zero, Color.clear);
                    _cellBadges[x, y] = badge.GetComponent<Image>();
                    _cellTexts[x, y] = CreateText("EmojiTxt", cell, Vector2.zero, Vector2.zero, "", 12, TextAnchor.MiddleCenter, Color.white, true);
                }
            }

            // Bottom Dock for 3 Spawnable Polyomino Pieces
            _dockRect = CreatePanel("BlockDock", card, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-255f, 18f), new Vector2(255f, 195f), new Color(0.11f, 0.13f, 0.20f));

            // Top Drag Layer so dragged pieces render above everything
            _dragLayer = CreatePanel("DragLayer", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, Color.clear);
            _dragLayer.GetComponent<Image>().raycastTarget = false;
        }

        public void StartLevel(int level)
        {
            gameObject.SetActive(true);
            _score = 0;
            _targetScore = 650 + (level - 1) * 280;
            _coinReward = 140 + (level - 1) * 45;
            _trayCards.Clear();

            for (int x = 0; x < GRID_SIZE; x++)
            {
                for (int y = 0; y < GRID_SIZE; y++)
                {
                    _grid[x, y] = new CellState { occupied = false, color = Color.clear, emoji = EmojiSuit.None };
                }
            }

            // Seed a few starter blocks on level 2+ for immediate line-clear opportunities
            if (level >= 2)
            {
                EmojiSuit[] suits = { EmojiSuit.Sofa, EmojiSuit.Plant, EmojiSuit.Key, EmojiSuit.Box, EmojiSuit.House };
                for (int x = 0; x < 6; x++)
                {
                    _grid[x, 0] = new CellState
                    {
                        occupied = true,
                        color = new Color(0.36f, 0.48f, 0.68f),
                        emoji = (x % 2 == 0) ? suits[UnityEngine.Random.Range(0, suits.Length)] : EmojiSuit.None
                    };
                }
            }

            SpawnDockWave();
            RefreshVisuals();
        }

        private void SpawnDockWave()
        {
            for (int i = 0; i < 3; i++)
            {
                if (_dockPieces[i] != null && _dockPieces[i].rootObj != null)
                    Destroy(_dockPieces[i].rootObj);

                var shapes = DreamHomeGameManager.Instance.Shapes;
                BlockShapeDefinition shape = shapes[UnityEngine.Random.Range(0, shapes.Count)];
                EmojiSuit[] emojis = new EmojiSuit[shape.offsets.Length];

                EmojiSuit[] pool = { EmojiSuit.Sofa, EmojiSuit.Plant, EmojiSuit.Coffee, EmojiSuit.Art, EmojiSuit.Key, EmojiSuit.Box, EmojiSuit.House };
                for (int c = 0; c < emojis.Length; c++)
                {
                    emojis[c] = (UnityEngine.Random.value < 0.65f) ? pool[UnityEngine.Random.Range(0, pool.Length)] : EmojiSuit.None;
                }

                _dockPieces[i] = CreateDockPieceVisual(i, shape, emojis);
            }

            CheckStuckBoard();
        }

        private DockPiece CreateDockPieceVisual(int slotIndex, BlockShapeDefinition shape, EmojiSuit[] emojis)
        {
            float slotX = -165f + slotIndex * 165f;
            GameObject pieceObj = new GameObject($"DockPiece_{slotIndex}");
            pieceObj.transform.SetParent(_dockRect, false);
            RectTransform rt = pieceObj.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(slotX, 0f);
            rt.sizeDelta = new Vector2(140f, 140f);
            rt.localScale = Vector3.one * 0.68f;

            // Invisible hit target for easy dragging
            Image hitImg = pieceObj.AddComponent<Image>();
            hitImg.color = new Color(1, 1, 1, 0.01f);

            float cellStep = 54f;
            for (int i = 0; i < shape.offsets.Length; i++)
            {
                Vector2Int off = shape.offsets[i];
                RectTransform blockCell = CreatePanel($"Blk_{i}", rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(off.x * cellStep - 25f, off.y * cellStep - 25f),
                    new Vector2(off.x * cellStep + 25f, off.y * cellStep + 25f), shape.color);
                blockCell.GetComponent<Image>().raycastTarget = false;

                if (emojis[i] != EmojiSuit.None)
                {
                    RectTransform badge = CreatePanel("Badge", blockCell, new Vector2(0.15f, 0.15f), new Vector2(0.85f, 0.85f), Vector2.zero, Vector2.zero, EmojiHelper.GetBadgeColor(emojis[i]));
                    badge.GetComponent<Image>().raycastTarget = false;
                    Text t = CreateText("Txt", blockCell, Vector2.zero, Vector2.zero, EmojiHelper.GetSymbol(emojis[i]), 11, TextAnchor.MiddleCenter, Color.white, true);
                    t.raycastTarget = false;
                }
            }

            DockPiece piece = new DockPiece { shape = shape, cellEmojis = emojis, rootObj = pieceObj, used = false };
            DockPieceDragHandler handler = pieceObj.AddComponent<DockPieceDragHandler>();
            handler.Init(this, piece, _boardRect, _dragLayer, cellStep);
            return piece;
        }

        private bool TryPlacePiece(DockPiece piece, Vector2Int gridOrigin)
        {
            if (piece.used || !CanPlace(piece.shape, gridOrigin)) return false;

            for (int i = 0; i < piece.shape.offsets.Length; i++)
            {
                int gx = gridOrigin.x + piece.shape.offsets[i].x;
                int gy = gridOrigin.y + piece.shape.offsets[i].y;
                _grid[gx, gy] = new CellState
                {
                    occupied = true,
                    color = piece.shape.color,
                    emoji = piece.cellEmojis[i]
                };
            }

            piece.used = true;
            Destroy(piece.rootObj);
            _score += piece.shape.offsets.Length * 15;

            EvaluateLinesAndSolitaire();
            RefreshVisuals();

            if (_score >= _targetScore)
            {
                var unlocked = DreamHomeGameManager.Instance.CompleteCurrentLevel(_coinReward);
                gameObject.SetActive(false);
                OnVictory?.Invoke(_coinReward, unlocked);
                return true;
            }

            bool allUsed = true;
            for (int i = 0; i < 3; i++)
            {
                if (_dockPieces[i] != null && !_dockPieces[i].used) allUsed = false;
            }

            if (allUsed) SpawnDockWave();
            else CheckStuckBoard();

            return true;
        }

        private bool CanPlace(BlockShapeDefinition shape, Vector2Int origin)
        {
            foreach (var off in shape.offsets)
            {
                int gx = origin.x + off.x;
                int gy = origin.y + off.y;
                if (gx < 0 || gx >= GRID_SIZE || gy < 0 || gy >= GRID_SIZE) return false;
                if (_grid[gx, gy].occupied) return false;
            }
            return true;
        }

        private void EvaluateLinesAndSolitaire()
        {
            List<int> rows = new List<int>();
            List<int> cols = new List<int>();

            for (int y = 0; y < GRID_SIZE; y++)
            {
                bool full = true;
                for (int x = 0; x < GRID_SIZE; x++) if (!_grid[x, y].occupied) { full = false; break; }
                if (full) rows.Add(y);
            }

            for (int x = 0; x < GRID_SIZE; x++)
            {
                bool full = true;
                for (int y = 0; y < GRID_SIZE; y++) if (!_grid[x, y].occupied) { full = false; break; }
                if (full) cols.Add(x);
            }

            HashSet<Vector2Int> toClear = new HashSet<Vector2Int>();
            foreach (int y in rows) for (int x = 0; x < GRID_SIZE; x++) toClear.Add(new Vector2Int(x, y));
            foreach (int x in cols) for (int y = 0; y < GRID_SIZE; y++) toClear.Add(new Vector2Int(x, y));

            if (toClear.Count == 0) return;

            int lineCount = rows.Count + cols.Count;
            _score += toClear.Count * 25 * lineCount;
            _statusBannerText.text = $"LINE CLEAR x{lineCount}! +{toClear.Count * 25 * lineCount} pts!";

            foreach (var pos in toClear)
            {
                EmojiSuit suit = _grid[pos.x, pos.y].emoji;
                if (suit != EmojiSuit.None)
                {
                    AddCardToSolitaireTray(suit);
                }
                _grid[pos.x, pos.y] = new CellState();
            }
        }

        private void AddCardToSolitaireTray(EmojiSuit suit)
        {
            _trayCards.Add(suit);

            // Check Move-In Run: Key + Box + House
            if (_trayCards.Contains(EmojiSuit.Key) && _trayCards.Contains(EmojiSuit.Box) && _trayCards.Contains(EmojiSuit.House))
            {
                _trayCards.Remove(EmojiSuit.Key);
                _trayCards.Remove(EmojiSuit.Box);
                _trayCards.Remove(EmojiSuit.House);
                _score += 450;
                ClearRandomCells(5);
                _statusBannerText.text = "MOVE-IN RUN (KEY+BOX+HOME)! +450 pts & 5 tiles cleared!";
                return;
            }

            // Check 3-of-a-kind
            foreach (EmojiSuit s in Enum.GetValues(typeof(EmojiSuit)))
            {
                if (s == EmojiSuit.None) continue;
                if (_trayCards.FindAll(c => c == s).Count >= 3)
                {
                    int removed = 0;
                    _trayCards.RemoveAll(c => c == s && removed++ < 3);
                    _score += 220;
                    ClearRandomCells(2);
                    _statusBannerText.text = $"SOLITAIRE TRIPLE {EmojiHelper.GetSymbol(s)}! +220 pts!";
                    return;
                }
            }

            if (_trayCards.Count > TRAY_LIMIT)
            {
                _trayCards.RemoveAt(0);
            }
        }

        private void ClearRandomCells(int count)
        {
            List<Vector2Int> occ = new List<Vector2Int>();
            for (int x = 0; x < GRID_SIZE; x++)
                for (int y = 0; y < GRID_SIZE; y++)
                    if (_grid[x, y].occupied) occ.Add(new Vector2Int(x, y));

            for (int i = 0; i < count && occ.Count > 0; i++)
            {
                int idx = UnityEngine.Random.Range(0, occ.Count);
                _grid[occ[idx].x, occ[idx].y] = new CellState();
                occ.RemoveAt(idx);
            }
        }

        private void CheckStuckBoard()
        {
            bool anyMove = false;
            for (int i = 0; i < 3; i++)
            {
                if (_dockPieces[i] == null || _dockPieces[i].used) continue;
                for (int x = 0; x < GRID_SIZE; x++)
                {
                    for (int y = 0; y < GRID_SIZE; y++)
                    {
                        if (CanPlace(_dockPieces[i].shape, new Vector2Int(x, y)))
                        {
                            anyMove = true;
                            break;
                        }
                    }
                    if (anyMove) break;
                }
            }

            if (!anyMove)
            {
                // Auto-rescue shuffle so player is never hard-locked
                ClearRandomCells(10);
                _statusBannerText.text = "Tight board! Leo cleared 10 clutter tiles so you can keep playing!";
                RefreshVisuals();
            }
        }

        private void RefreshVisuals()
        {
            _scoreText.text = $"Score: {_score} / {_targetScore}";
            float pct = Mathf.Clamp01((float)_score / Mathf.Max(1, _targetScore));
            _progressFill.rectTransform.anchorMax = new Vector2(pct, 1f);

            for (int x = 0; x < GRID_SIZE; x++)
            {
                for (int y = 0; y < GRID_SIZE; y++)
                {
                    CellState cell = _grid[x, y];
                    if (cell.occupied)
                    {
                        _cellImages[x, y].color = cell.color;
                        if (cell.emoji != EmojiSuit.None)
                        {
                            _cellBadges[x, y].color = EmojiHelper.GetBadgeColor(cell.emoji);
                            _cellTexts[x, y].text = EmojiHelper.GetSymbol(cell.emoji);
                        }
                        else
                        {
                            _cellBadges[x, y].color = Color.clear;
                            _cellTexts[x, y].text = "";
                        }
                    }
                    else
                    {
                        _cellImages[x, y].color = new Color(0.19f, 0.23f, 0.32f);
                        _cellBadges[x, y].color = Color.clear;
                        _cellTexts[x, y].text = "";
                    }
                }
            }

            for (int i = 0; i < TRAY_LIMIT; i++)
            {
                if (i < _trayCards.Count)
                {
                    EmojiSuit suit = _trayCards[i];
                    _traySlotBgs[i].color = EmojiHelper.GetBadgeColor(suit);
                    _traySlotTexts[i].text = EmojiHelper.GetSymbol(suit);
                }
                else
                {
                    _traySlotBgs[i].color = new Color(0.20f, 0.24f, 0.34f);
                    _traySlotTexts[i].text = "";
                }
            }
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
            txt.font = _uiFont;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.alignment = align;
            txt.color = color;
            return txt;
        }

        private Button CreateButton(string name, Transform parent, Vector2 pos, Vector2 size, string label, Color bgColor, UnityEngine.Events.UnityAction onClick)
        {
            RectTransform rt = CreatePanel(name, parent, new Vector2(0, 1), new Vector2(0, 1), new Vector2(pos.x, pos.y - size.y), new Vector2(pos.x + size.x, pos.y), bgColor);
            Button btn = rt.gameObject.AddComponent<Button>();
            btn.onClick.AddListener(onClick);
            CreateText("Label", rt, Vector2.zero, Vector2.zero, label, 16, TextAnchor.MiddleCenter, Color.white, true);
            return btn;
        }

        private class DockPieceDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
        {
            private HybridPuzzleController _controller;
            private DockPiece _piece;
            private RectTransform _boardRect;
            private RectTransform _dragLayer;
            private Transform _originalParent;
            private Vector2 _originalAnchoredPos;
            private float _cellStep;
            private RectTransform _rt;

            public void Init(HybridPuzzleController ctrl, DockPiece piece, RectTransform boardRect, RectTransform dragLayer, float cellStep)
            {
                _controller = ctrl;
                _piece = piece;
                _boardRect = boardRect;
                _dragLayer = dragLayer;
                _cellStep = cellStep;
                _rt = GetComponent<RectTransform>();
            }

            public void OnBeginDrag(PointerEventData eventData)
            {
                _originalParent = _rt.parent;
                _originalAnchoredPos = _rt.anchoredPosition;
                _rt.SetParent(_dragLayer, true);
                _rt.localScale = Vector3.one;
            }

            public void OnDrag(PointerEventData eventData)
            {
                _rt.position = eventData.position + new Vector2(0, 55f);
            }

            public void OnEndDrag(PointerEventData eventData)
            {
                Vector2 localPoint;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(_boardRect, _rt.position, eventData.pressEventCamera, out localPoint);

                // Board pivot is center (0.5, 0.5), convert to bottom-left (0..GRID_SIZE)
                float halfBoard = (GRID_SIZE * _cellStep) * 0.5f;
                int gx = Mathf.RoundToInt((localPoint.x + halfBoard - _cellStep * 0.5f) / _cellStep);
                int gy = Mathf.RoundToInt((localPoint.y + halfBoard - _cellStep * 0.5f) / _cellStep);

                if (!_controller.TryPlacePiece(_piece, new Vector2Int(gx, gy)))
                {
                    _rt.SetParent(_originalParent, false);
                    _rt.anchoredPosition = _originalAnchoredPos;
                    _rt.localScale = Vector3.one * 0.68f;
                }
            }
        }
    }
}
