using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using SuddenEarthDefense.Core;
using SuddenEarthDefense.Game;
using SuddenEarthDefense.UI;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Common.Interfaces;

namespace SuddenEarthDefense.Input
{
    public class DragDropManager : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private LayerMask _tileLayer;
        [SerializeField] private GameObject _dragVisualPrefab; // 3D Ghost for dragging

        [Header("References")]
        [SerializeField] private SellZoneUI _sellZone;
        [SerializeField] private InspectorUI _inspectorUI;

        [Header("Click Detection")]
        [SerializeField] private float _dragThreshold = 10f; // 픽셀 단위

        private Camera _mainCamera;
        private UnitInstance _draggedUnit;
        private GameObject _ghostVisual;
        private bool _isDragging;
        
        // State tracking
        private BenchSlot _dragSourceBench;
        private TileSlot _dragSourceTile;
        private FieldManager _fieldManager;

        // Click vs Drag detection
        private Vector2 _touchStartPosition;
        private float _touchStartTime;
        private bool _hasMovedThreshold;
        
        // Click target tracking
        private UnitInstance _clickedUnit;
        private MonsterView _clickedMonsterView;

        private void Start()
        {
            _mainCamera = Camera.main;
            if (_tileLayer == 0) _tileLayer = LayerMask.GetMask("Default");
            _fieldManager = FindFirstObjectByType<FieldManager>();
            
            // InspectorUI 자동 찾기
            if (_inspectorUI == null)
            {
                _inspectorUI = FindFirstObjectByType<InspectorUI>();
            }
        }

        private void Update()
        {
            HandleInput();
        }

        private void HandleInput()
        {
            var mouse = Mouse.current;
            if (mouse == null) return;

            if (mouse.leftButton.wasPressedThisFrame)
            {
                OnPointerDown();
            }
            else if (mouse.leftButton.isPressed)
            {
                OnDrag();
            }
            else if (mouse.leftButton.wasReleasedThisFrame)
            {
                OnPointerUp();
            }
        }

        private void OnPointerDown()
        {
            _isDragging = false;
            _hasMovedThreshold = false;
            _draggedUnit = null;
            _dragSourceBench = null;
            _dragSourceTile = null;
            _clickedUnit = null;
            _clickedMonsterView = null;

            Vector2 mousePos = Mouse.current.position.ReadValue();
            _touchStartPosition = mousePos;
            _touchStartTime = Time.time;

            // Check World (Field, Bench, and Monsters) - 3D Raycast
            Ray ray = _mainCamera.ScreenPointToRay(mousePos);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, _tileLayer))
            {
                // 1. Check Monster (MonsterView 컴포넌트)
                var monsterView = hit.collider.GetComponent<MonsterView>();
                if (monsterView != null)
                {
                    _clickedMonsterView = monsterView;
                    return; // 드래그 시작하지 않음, 클릭 대기
                }

                // 2. Check Bench Slot
                var benchSlot = hit.collider.GetComponent<BenchSlot>();
                if (benchSlot != null && GameManager.Instance != null)
                {
                    var unit = GameManager.Instance.GetBenchUnit(benchSlot.BenchIndex);
                    if (unit != null)
                    {
                        _clickedUnit = unit;
                        StartDrag(unit, benchSlot: benchSlot);
                        return;
                    }
                }

                // 3. Check Field Tile
                var tile = hit.collider.GetComponent<TileSlot>();
                if (tile != null && GameManager.Instance != null)
                {
                    var unit = GameManager.Instance.GetUnitByGridIndex(tile.GridIndex);
                    if (unit != null)
                    {
                        _clickedUnit = unit;
                        StartDrag(unit, tile: tile);
                    }
                }
            }
        }

        private void StartDrag(UnitInstance unit, BenchSlot benchSlot = null, TileSlot tile = null)
        {
            _draggedUnit = unit;
            _dragSourceBench = benchSlot;
            _dragSourceTile = tile;
            _isDragging = true;

            // Show Grid Lines (방법 B: 드래그 시작 시 Grid Lines 표시)
            if (_fieldManager != null)
            {
                _fieldManager.ShowGridLines();
            }

            // Show Sell Zone visual
            if (_sellZone != null) _sellZone.OnDragStart();

            // Hide original unit visual (if exists)
            if (_fieldManager != null)
            {
                var originalVisual = GameObject.Find($"Unit_{unit.InstanceID}");
                if (originalVisual != null)
                {
                    // Make it semi-transparent or hide
                    var renderers = originalVisual.GetComponentsInChildren<Renderer>();
                    foreach (var renderer in renderers)
                    {
                        if (renderer != null)
                        {
                            var material = renderer.material;
                            var color = material.color;
                            color.a = 0.3f; // 반투명
                            material.color = color;
                        }
                    }
                }
            }

            // Create Ghost
            if (_dragVisualPrefab != null)
            {
                _ghostVisual = Instantiate(_dragVisualPrefab);
                // Setup visual (Scale, Color) if possible
            }
            else
            {
                _ghostVisual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Destroy(_ghostVisual.GetComponent<Collider>());
            }
        }

        private void OnDrag()
        {
            Vector2 currentPos = Mouse.current.position.ReadValue();
            float moveDistance = Vector2.Distance(_touchStartPosition, currentPos);

            // Threshold 체크: 이동 거리가 임계값 이상이면 드래그로 판정
            if (!_hasMovedThreshold && moveDistance >= _dragThreshold)
            {
                _hasMovedThreshold = true;
                
                // 유닛 드래그인 경우에만 처리
                if (_isDragging && _draggedUnit != null)
                {
                    // 정보 패널 닫기
                    if (_inspectorUI != null)
                    {
                        _inspectorUI.Hide();
                    }
                }
            }

            // 드래그 중인 유닛 처리
            if (!_isDragging || _ghostVisual == null) return;

            // Move Ghost
            Ray ray = _mainCamera.ScreenPointToRay(currentPos);
            Plane ground = new Plane(Vector3.up, Vector3.zero);
            if (ground.Raycast(ray, out float enter))
            {
                _ghostVisual.transform.position = ray.GetPoint(enter);
            }

            // Highlight hovered tile or bench slot
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, _tileLayer))
            {
                if (_fieldManager != null)
                {
                    // Check Bench Slot
                    var benchSlot = hit.collider.GetComponent<BenchSlot>();
                    if (benchSlot != null)
                    {
                        _fieldManager.ClearHighlights();
                        _fieldManager.ClearBenchHighlights();
                        _fieldManager.HighlightBenchSlot(benchSlot.BenchIndex, true);
                        return;
                    }

                    // Check Field Tile
                    var tile = hit.collider.GetComponent<TileSlot>();
                    if (tile != null)
                    {
                        _fieldManager.ClearHighlights();
                        _fieldManager.ClearBenchHighlights();
                        _fieldManager.HighlightTile(tile.GridIndex, true);
                        return;
                    }
                }
            }
            else
            {
                // Clear highlights when not hovering over valid target
                if (_fieldManager != null)
                {
                    _fieldManager.ClearHighlights();
                    _fieldManager.ClearBenchHighlights();
                }
            }
        }

        private void OnPointerUp()
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();

            // 클릭 vs 드래그 판정
            if (!_hasMovedThreshold)
            {
                // 클릭으로 판정
                HandleClick(mousePos);
            }
            else if (_isDragging)
            {
                // 드래그 종료 처리
                HandleDragEnd(mousePos);
            }

            // 상태 초기화
            _isDragging = false;
            _hasMovedThreshold = false;
            _draggedUnit = null;
            _clickedUnit = null;
            _clickedMonsterView = null;
        }

        private void HandleClick(Vector2 mousePos)
        {
            // 몬스터 클릭 처리
            if (_clickedMonsterView != null && _inspectorUI != null)
            {
                var monster = _clickedMonsterView.GetMonsterInstance();
                if (monster != null)
                {
                    _inspectorUI.ShowMonsterInfo(monster);
                    return;
                }
            }

            // 유닛 클릭 처리
            if (_clickedUnit != null && _inspectorUI != null)
            {
                _inspectorUI.ShowUnitInfo(_clickedUnit);
                return;
            }

            // 빈 땅 클릭: 정보 패널 닫기
            if (_inspectorUI != null)
            {
                _inspectorUI.Hide();
            }
        }

        private void HandleDragEnd(Vector2 mousePos)
        {
            if (_draggedUnit == null) return;

            Debug.Log($"[DragDrop] OnPointerUp - DraggedUnit: {(_draggedUnit != null ? $"ID={_draggedUnit.InstanceID}, IsOnBench={_draggedUnit.IsOnBench()}, IsOnField={_draggedUnit.IsOnField()}" : "NULL")}");

            bool actionTaken = false;

            // 1. Check Sell Zone
            if (_sellZone != null && _sellZone.IsPointerOver(mousePos))
            {
                Debug.Log("[DragDrop] Sell Zone detected");
                // Sell Unit (서버를 통해 처리)
                if (GameManager.Instance != null && GameManager.Instance.Server != null)
                {
                    GameManager.Instance.Server.RequestSellUnit(_draggedUnit.InstanceID);
                    actionTaken = true;
                }
            }
            else
            {
                // 2. Check World (Deploy, Move, or Recall)
                Ray ray = _mainCamera.ScreenPointToRay(mousePos);
                Debug.Log($"[DragDrop] Raycast check - Ray: {ray.origin}, Direction: {ray.direction}, LayerMask: {_tileLayer.value}");
                
                if (Physics.Raycast(ray, out RaycastHit hit, 100f, _tileLayer))
                {
                    Debug.Log($"[DragDrop] Raycast hit - GameObject: {hit.collider.gameObject.name}, Position: {hit.point}");
                    
                    // Check Bench Slot
                    var targetBenchSlot = hit.collider.GetComponent<BenchSlot>();
                    if (targetBenchSlot != null)
                    {
                        Debug.Log($"[DragDrop] Target Bench Slot detected - Index: {targetBenchSlot.BenchIndex}");
                        actionTaken = TryMoveToBench(targetBenchSlot.BenchIndex);
                    }
                    // Check Field Tile
                    else
                    {
                        var targetTile = hit.collider.GetComponent<TileSlot>();
                        if (targetTile != null)
                        {
                            Debug.Log($"[DragDrop] Target Tile detected - GridIndex: {targetTile.GridIndex}, Row: {targetTile.Row}, Col: {targetTile.Col}");
                            actionTaken = TryMoveOrDeploy(targetTile.GridIndex);
                        }
                        else
                        {
                            Debug.LogWarning($"[DragDrop] Raycast hit but no BenchSlot or TileSlot found - GameObject: {hit.collider.gameObject.name}");
                        }
                    }
                }
                else
                {
                    Debug.LogWarning("[DragDrop] Raycast failed - No hit detected");
                }
            }

            // Restore original unit visual opacity
            if (_draggedUnit != null && _fieldManager != null)
            {
                var originalVisual = GameObject.Find($"Unit_{_draggedUnit.InstanceID}");
                if (originalVisual != null)
                {
                    var renderers = originalVisual.GetComponentsInChildren<Renderer>();
                    foreach (var renderer in renderers)
                    {
                        if (renderer != null)
                        {
                            var material = renderer.material;
                            var color = material.color;
                            color.a = 1.0f; // 불투명으로 복원
                            material.color = color;
                        }
                    }
                }
            }

            // Cleanup
            if (_ghostVisual != null) Destroy(_ghostVisual);
            if (_sellZone != null) _sellZone.OnDragEnd();
            
            // Hide Grid Lines (방법 B: 드래그 종료 시 Grid Lines 숨김)
            if (_fieldManager != null)
            {
                _fieldManager.HideGridLines();
                _fieldManager.ClearHighlights();
                _fieldManager.ClearBenchHighlights();
            }

            // Refresh Field and Bench
            if (_fieldManager != null)
            {
                _fieldManager.UpdateAllVisuals();
            }
        }

        private bool TryMoveOrDeploy(int targetGridIndex)
        {
            if (_draggedUnit == null || GameManager.Instance == null || GameManager.Instance.Server == null) return false;

            Debug.Log($"[DragDrop] TryMoveOrDeploy - UnitID: {_draggedUnit.InstanceID}, TargetGridIndex: {targetGridIndex}");
            
            // 서버에 배치 요청 (서버가 검증 및 처리)
            GameManager.Instance.Server.RequestPlaceUnit(_draggedUnit.InstanceID, targetGridIndex);
            
            // 서버가 이벤트를 발행하면 클라이언트가 자동으로 시각화 업데이트
            return true; // 요청 성공 (실제 성공 여부는 서버 이벤트로 확인)
        }

        private bool TryMoveToBench(int targetBenchIndex)
        {
            if (_draggedUnit == null || GameManager.Instance == null || GameManager.Instance.Server == null) return false;

            Debug.Log($"[DragDrop] TryMoveToBench - UnitID: {_draggedUnit.InstanceID}, TargetBenchIndex: {targetBenchIndex}, SourceBench: {(_dragSourceBench != null ? _dragSourceBench.BenchIndex.ToString() : "null")}, SourceTile: {(_dragSourceTile != null ? _dragSourceTile.GridIndex.ToString() : "null")}");

            // 드래그 시작 시 저장한 소스 정보 사용 (더 신뢰할 수 있음)
            if (_dragSourceTile != null)
            {
                // Field -> Bench (Recall)
                Debug.Log($"[DragDrop] Recall from Field - GridIndex: {_dragSourceTile.GridIndex}");
                GameManager.Instance.Server.RequestRecallUnit(_draggedUnit.InstanceID);
            }
            else if (_dragSourceBench != null)
            {
                // Bench -> Bench (Move or Swap)
                Debug.Log($"[DragDrop] Move within Bench - From: {_dragSourceBench.BenchIndex}, To: {targetBenchIndex}");
                GameManager.Instance.Server.RequestMoveUnitToBench(_draggedUnit.InstanceID, targetBenchIndex);
            }
            else
            {
                // Fallback: UnitInstance 상태 체크 (드래그 소스 정보가 없는 경우)
                Debug.LogWarning($"[DragDrop] TryMoveToBench - No source info, using UnitInstance state check");
                if (_draggedUnit.IsOnField())
                {
                    GameManager.Instance.Server.RequestRecallUnit(_draggedUnit.InstanceID);
                }
                else if (_draggedUnit.IsOnBench())
                {
                    GameManager.Instance.Server.RequestMoveUnitToBench(_draggedUnit.InstanceID, targetBenchIndex);
                }
                else
                {
                    Debug.LogWarning($"[DragDrop] TryMoveToBench - Unit is neither on field nor bench");
                    return false;
                }
            }
            
            // 서버가 이벤트를 발행하면 클라이언트가 자동으로 시각화 업데이트
            return true; // 요청 성공 (실제 성공 여부는 서버 이벤트로 확인)
        }
    }
}

