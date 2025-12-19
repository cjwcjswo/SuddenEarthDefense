using UnityEngine;
using System.Collections.Generic;
using SuddenEarthDefense.Common.GameLogic;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Core;

namespace SuddenEarthDefense.Game
{
    public class FieldManager : MonoBehaviour
    {
        [Header("Grid Settings")]
        [SerializeField] private Transform _gridParent;
        
        [Header("Tile Settings")]
        [SerializeField] private Material _tileMaterial; // 타일 Material
        [SerializeField] private Texture2D _tileTexture; // 타일 텍스처
        [SerializeField] private Vector2 _tileTiling = new Vector2(4, 4); // 타일 텍스처 타일링 (4x6 그리드)
        
        [Header("Grid Lines Settings")]
        [SerializeField] private Material _gridLinesMaterial; // 경계선 Material
        [SerializeField] private Texture2D _gridLinesTexture; // 경계선 텍스처 (GridLinesTextureGenerator로 생성)
        [SerializeField] private float _gridLinesAlpha = 0.5f; // 드래그 시 표시될 Alpha 값
        
        [Header("Tile Colliders")]
        [SerializeField] private GameObject _tileColliderPrefab; // Collider만 있는 프리팹 (시각적 요소 없음)

        [Header("Unit Visualization")]
        [SerializeField] private GameObject _unitPrefab; // Basic prefab for units
        [SerializeField] private Transform _unitContainer;
        [SerializeField] private float _unitYOffset = 0.5f; // 유닛이 타일/슬롯 위에 떠 있도록 하는 Y축 오프셋

        [Header("Bench Settings")]
        [SerializeField] private Transform _benchOrigin; // 대기석 원점 (없으면 자동 계산)
        [SerializeField] private GameObject _benchSlotPrefab;
        [SerializeField] private Transform _benchContainer;

        [Header("Track Settings")]
        [SerializeField] private Material _trackMaterial; // Track 타일 Material
        [SerializeField] private GameObject _trackTilePrefab; // Track 타일 프리팹 (선택사항)
        [SerializeField] private Transform _trackContainer; // Track 부모 Transform

        private Dictionary<int, TileSlot> _tiles = new Dictionary<int, TileSlot>();
        private Dictionary<int, BenchSlot> _benchSlots = new Dictionary<int, BenchSlot>();
        private Dictionary<long, GameObject> _unitVisuals = new Dictionary<long, GameObject>();
        
        // Grid Tiles and Lines (타일과 경계선을 분리)
        private GameObject _tileObject; // 타일용 GameObject
        private GameObject _gridLinesObject; // 경계선용 GameObject
        private Renderer _tileRenderer;
        private Renderer _gridLinesRenderer;
        private Material _tileMaterialInstance; // 타일 Material 인스턴스
        private Material _gridLinesMaterialInstance; // 경계선 Material 인스턴스 (Alpha 조절용)

        private void Start()
        {
            GenerateGrid();
            GenerateBench();
            GenerateTrack();
        }

        private void GenerateGrid()
        {
            // 방법 B: 전체 4x6 영역을 덮는 하나의 Grid Lines 텍스처 생성
            GenerateGridLines();
            
            // 각 타일 위치에 Collider만 배치 (Raycast용)
            GenerateTileColliders();
        }

        /// <summary>
        /// 타일과 경계선을 분리하여 생성
        /// 타일은 항상 표시, 경계선은 드래그 시에만 표시
        /// </summary>
        private void GenerateGridLines()
        {
            // 전체 그리드 크기 계산
            float gridWidth = RectGridUtils.Cols * RectGridUtils.CellSize;
            float gridHeight = RectGridUtils.Rows * RectGridUtils.CellSize;
            
            // 그리드 중심 위치 계산
            float centerX = (RectGridUtils.Cols - 1) * RectGridUtils.CellSize / 2f;
            float centerZ = (RectGridUtils.Rows - 1) * RectGridUtils.CellSize / 2f;
            Vector3 gridCenter = new Vector3(centerX, 0.01f, centerZ); // Y를 약간 올려서 타일 위에 표시
            
            // 1. 타일 GameObject 생성 (항상 표시)
            _tileObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
            _tileObject.name = "GridTiles";
            _tileObject.transform.SetParent(_gridParent != null ? _gridParent : transform);
            _tileObject.transform.position = gridCenter;
            _tileObject.transform.rotation = Quaternion.Euler(90, 0, 0); // XZ 평면에 배치
            _tileObject.transform.localScale = new Vector3(gridWidth, gridHeight, 1f);
            
            // Collider 제거 (Raycast 방해 방지)
            Destroy(_tileObject.GetComponent<Collider>());
            
            // 타일 Material 설정
            _tileRenderer = _tileObject.GetComponent<Renderer>();
            if (_tileMaterial != null)
            {
                _tileMaterialInstance = new Material(_tileMaterial);
                if (_tileTexture != null)
                {
                    _tileMaterialInstance.mainTexture = _tileTexture;
                    // 타일링 설정 (4x6 그리드에 맞춰)
                    _tileMaterialInstance.mainTextureScale = _tileTiling;
                }
                _tileRenderer.material = _tileMaterialInstance;
            }
            else
            {
                // Material이 없으면 기본 Material 사용
                _tileMaterialInstance = _tileRenderer.material;
                if (_tileTexture != null)
                {
                    _tileMaterialInstance.mainTexture = _tileTexture;
                    _tileMaterialInstance.mainTextureScale = _tileTiling;
                }
            }
            
            // 2. 경계선 GameObject 생성 (드래그 시에만 표시, 타일 위에)
            _gridLinesObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
            _gridLinesObject.name = "GridLines";
            _gridLinesObject.transform.SetParent(_gridParent != null ? _gridParent : transform);
            _gridLinesObject.transform.position = gridCenter + Vector3.up * 0.001f; // 타일보다 약간 위
            _gridLinesObject.transform.rotation = Quaternion.Euler(90, 0, 0); // XZ 평면에 배치
            _gridLinesObject.transform.localScale = new Vector3(gridWidth, gridHeight, 1f);
            
            // Collider 제거 (Raycast 방해 방지)
            Destroy(_gridLinesObject.GetComponent<Collider>());
            
            // 경계선 Material 설정
            _gridLinesRenderer = _gridLinesObject.GetComponent<Renderer>();
            if (_gridLinesMaterial != null)
            {
                // Material 인스턴스 생성 (원본 Material 수정 방지)
                _gridLinesMaterialInstance = new Material(_gridLinesMaterial);
                if (_gridLinesTexture != null)
                {
                    _gridLinesMaterialInstance.mainTexture = _gridLinesTexture;
                }
                _gridLinesRenderer.material = _gridLinesMaterialInstance;
            }
            else
            {
                // Material이 없으면 기본 Material 사용
                _gridLinesMaterialInstance = _gridLinesRenderer.material;
                if (_gridLinesTexture != null)
                {
                    _gridLinesMaterialInstance.mainTexture = _gridLinesTexture;
                }
            }
            
            // 초기 Alpha = 0 (평소엔 보이지 않음)
            SetGridLinesAlpha(0f);
        }

        /// <summary>
        /// 각 타일 위치에 Collider만 배치 (Raycast 및 하이라이트용)
        /// </summary>
        private void GenerateTileColliders()
        {
            // Collider 프리팹이 없으면 자동 생성
            if (_tileColliderPrefab == null)
            {
                // 기본 Collider GameObject 생성
                GameObject defaultCollider = new GameObject("TileColliderTemplate");
                BoxCollider collider = defaultCollider.AddComponent<BoxCollider>();
                collider.size = new Vector3(RectGridUtils.CellSize * 0.9f, 0.1f, RectGridUtils.CellSize * 0.9f); // 타일보다 약간 작게
                defaultCollider.SetActive(false);
                defaultCollider.layer = LayerMask.NameToLayer("Tile");
                _tileColliderPrefab = defaultCollider;
            }

            for (int row = 0; row < RectGridUtils.Rows; row++)
            {
                for (int col = 0; col < RectGridUtils.Cols; col++)
                {
                    var (x, z) = RectGridUtils.GetWorldPosition(row, col);
                    Vector3 pos = new Vector3(x, 0, z); // Y=0

                    // Collider만 있는 GameObject 생성
                    GameObject tileColliderObj;
                    if (_tileColliderPrefab != null && !_tileColliderPrefab.activeSelf)
                    {
                        // 프리팹이 비활성화된 템플릿이면 복사
                        tileColliderObj = Instantiate(_tileColliderPrefab, _gridParent != null ? _gridParent : transform);
                        tileColliderObj.SetActive(true);
                    }
                    else
                    {
                        // 프리팹이 없거나 활성화되어 있으면 새로 생성
                        tileColliderObj = new GameObject($"TileCollider_{row}_{col}");
                        tileColliderObj.transform.SetParent(_gridParent != null ? _gridParent : transform);
                        BoxCollider collider = tileColliderObj.AddComponent<BoxCollider>();
                        collider.size = new Vector3(RectGridUtils.CellSize * 0.9f, 0.1f, RectGridUtils.CellSize * 0.9f);
                    }
                    
                    tileColliderObj.name = $"TileCollider_{row}_{col}";
                    tileColliderObj.transform.position = pos;

                    // TileSlot 컴포넌트 추가
                    TileSlot slot = tileColliderObj.GetComponent<TileSlot>();
                    if (slot == null) slot = tileColliderObj.AddComponent<TileSlot>();
                    
                    slot.Initialize(row, col);
                    int gridIndex = slot.GridIndex;
                    _tiles[gridIndex] = slot;
                }
            }
        }

        public TileSlot GetTile(int gridIndex)
        {
            if (_tiles.TryGetValue(gridIndex, out var tile))
                return tile;
            return null;
        }

        public void HighlightTile(int gridIndex, bool highlight)
        {
            var tile = GetTile(gridIndex);
            if (tile != null)
            {
                tile.SetHighlight(highlight);
            }
        }
        
        public void ClearHighlights()
        {
            foreach (var tile in _tiles.Values)
            {
                tile.SetHighlight(false);
            }
        }

        // --- Bench Generation ---

        private void GenerateBench()
        {
            if (_benchSlotPrefab == null)
            {
                Debug.LogWarning("Bench Slot Prefab is missing. Bench will not be generated.");
                return;
            }

            // BenchOrigin이 없으면 필드 하단에 자동 배치
            Vector3 benchOriginPos;
            if (_benchOrigin != null)
            {
                benchOriginPos = _benchOrigin.position;
            }
            else
            {
                // 필드 하단 중앙에 배치 (Z축 음의 방향)
                // 직사각형 그리드: 중앙 X = (Cols - 1) * CellSize / 2
                float fieldCenterX = (RectGridUtils.Cols - 1) * RectGridUtils.CellSize / 2f;
                float fieldBottomZ = -RectGridUtils.CellSize * 2; // 필드 아래쪽
                benchOriginPos = new Vector3(fieldCenterX, 0, fieldBottomZ);
            }

            for (int i = 0; i < 9; i++)
            {
                var (x, z) = RectGridUtils.GetBenchPosition(i, RectGridUtils.CellSize, benchOriginPos.x, benchOriginPos.z);
                Vector3 pos = new Vector3(x, benchOriginPos.y, z);

                GameObject benchSlotObj = Instantiate(_benchSlotPrefab, _benchContainer != null ? _benchContainer : transform);
                benchSlotObj.name = $"BenchSlot_{i}";
                benchSlotObj.transform.position = pos;

                BenchSlot slot = benchSlotObj.GetComponent<BenchSlot>();
                if (slot == null) slot = benchSlotObj.AddComponent<BenchSlot>();
                
                slot.Initialize(i);
                _benchSlots[i] = slot;
            }
        }

        public BenchSlot GetBenchSlot(int benchIndex)
        {
            if (_benchSlots.TryGetValue(benchIndex, out var slot))
                return slot;
            return null;
        }

        public void HighlightBenchSlot(int benchIndex, bool highlight)
        {
            var slot = GetBenchSlot(benchIndex);
            if (slot != null)
            {
                slot.SetHighlight(highlight);
            }
        }

        public void ClearBenchHighlights()
        {
            foreach (var slot in _benchSlots.Values)
            {
                slot.SetHighlight(false);
            }
        }

        // --- Grid Lines Control (방법 B) ---

        /// <summary>
        /// Grid Lines의 Alpha 값을 설정합니다.
        /// 평소엔 0, 드래그 시 0.5로 설정
        /// </summary>
        public void SetGridLinesAlpha(float alpha)
        {
            if (_gridLinesMaterialInstance != null)
            {
                Color color = _gridLinesMaterialInstance.color;
                color.a = Mathf.Clamp01(alpha);
                _gridLinesMaterialInstance.color = color;
            }
        }

        /// <summary>
        /// Grid Lines를 표시합니다 (드래그 시작 시 호출)
        /// </summary>
        public void ShowGridLines()
        {
            SetGridLinesAlpha(_gridLinesAlpha);
        }

        /// <summary>
        /// Grid Lines를 숨깁니다 (드래그 종료 시 호출)
        /// </summary>
        public void HideGridLines()
        {
            SetGridLinesAlpha(0f);
        }

        // --- Track Generation ---

        /// <summary>
        /// Track 타일 생성 (필드 외곽을 감싸는 몬스터 이동 경로)
        /// System_Monster_Path.md 2.1 섹션에 따라 구현
        /// </summary>
        private void GenerateTrack()
        {
            if (_trackContainer == null)
            {
                _trackContainer = new GameObject("TrackContainer").transform;
                _trackContainer.SetParent(_gridParent != null ? _gridParent : transform);
            }

            // Track 범위: Row -1 ~ 4, Col -1 ~ 6 (필드 외곽)
            for (int trackRow = RectGridUtils.TrackMinRow; trackRow <= RectGridUtils.TrackMaxRow; trackRow++)
            {
                for (int trackCol = RectGridUtils.TrackMinCol; trackCol <= RectGridUtils.TrackMaxCol; trackCol++)
                {
                    // 필드 내부는 제외
                    if (!TrackUtils.IsValidTrackPosition(trackRow, trackCol))
                    {
                        continue;
                    }

                    var (x, z) = TrackUtils.GetTrackPosition(trackRow, trackCol);
                    Vector3 pos = new Vector3(x, 0, z);

                    // Track 타일 생성
                    GameObject trackTile;
                    if (_trackTilePrefab != null)
                    {
                        trackTile = Instantiate(_trackTilePrefab, _trackContainer);
                    }
                    else
                    {
                        // 프리팹이 없으면 기본 Quad 생성
                        trackTile = GameObject.CreatePrimitive(PrimitiveType.Quad);
                        trackTile.name = $"TrackTile_{trackRow}_{trackCol}";
                        trackTile.transform.SetParent(_trackContainer);
                        trackTile.transform.position = pos;
                        trackTile.transform.rotation = Quaternion.Euler(90, 0, 0); // XZ 평면에 배치
                        trackTile.transform.localScale = new Vector3(RectGridUtils.CellSize, RectGridUtils.CellSize, 1f);

                        // Material 설정
                        if (_trackMaterial != null)
                        {
                            Renderer renderer = trackTile.GetComponent<Renderer>();
                            if (renderer != null)
                            {
                                renderer.material = _trackMaterial;
                            }
                        }

                        // Collider 제거 (Raycast 방해 방지, 필요시 추가 가능)
                        Collider collider = trackTile.GetComponent<Collider>();
                        if (collider != null)
                        {
                            Destroy(collider);
                        }
                    }

                    trackTile.name = $"TrackTile_{trackRow}_{trackCol}";
                    trackTile.transform.position = pos;
                }
            }
        }

        /// <summary>
        /// 웨이포인트 위치 반환 (Gizmos 표시용)
        /// </summary>
        public Vector3[] GetWaypoints()
        {
            var waypoints = TrackUtils.GetAllWaypoints();
            Vector3[] result = new Vector3[waypoints.Length];
            for (int i = 0; i < waypoints.Length; i++)
            {
                result[i] = new Vector3(waypoints[i].x, 0.1f, waypoints[i].z); // Y를 약간 올려서 표시
            }
            return result;
        }

        // --- Unit Visualization ---

        /// <summary>
        /// 필드와 대기석의 모든 유닛 시각화를 업데이트합니다.
        /// </summary>
        public void UpdateAllVisuals()
        {
            UpdateFieldVisuals();
            UpdateBenchVisuals();
        }

        public void UpdateFieldVisuals()
        {
            // 서버에서 InventoryManager를 통해 필드 유닛 조회
            if (GameManager.Instance == null || GameManager.Instance.Server == null) return;
            
            var serverSimulator = GameManager.Instance.Server as Server.ServerSimulator;
            if (serverSimulator == null) return;
            
            var inventory = serverSimulator.InventoryManager;
            if (inventory == null) return;

            // Track active field units
            HashSet<long> activeFieldInstanceIds = new HashSet<long>();

            foreach (var unit in inventory.FieldUnits)
            {
                activeFieldInstanceIds.Add(unit.InstanceID);
                UpdateOrCreateUnitVisual(unit);
            }

            // Remove stale field visuals (대기석 유닛은 제외)
            RemoveStaleVisuals(activeFieldInstanceIds, inventory.BenchUnits);
        }

        private void UpdateOrCreateUnitVisual(UnitInstance unit)
        {
            GameObject visual;
            UnitView unitView;
            UnitCombatController combatController;

            if (!_unitVisuals.TryGetValue(unit.InstanceID, out visual))
            {
                if (_unitPrefab != null)
                {
                    visual = Instantiate(_unitPrefab, _unitContainer != null ? _unitContainer : transform);
                    visual.name = $"Unit_{unit.InstanceID}";
                    _unitVisuals[unit.InstanceID] = visual;
                    
                    // Add or Get UnitView
                    unitView = visual.GetComponent<UnitView>();
                    if (unitView == null) unitView = visual.AddComponent<UnitView>();
                    
                    unitView.Initialize(unit);

                    // Add UnitCombatController (필드에 배치된 유닛만)
                    if (unit.IsOnField())
                    {
                        combatController = visual.GetComponent<UnitCombatController>();
                        if (combatController == null)
                        {
                            combatController = visual.AddComponent<UnitCombatController>();
                        }
                        combatController.Initialize(unit);
                    }
                }
                else
                {
                    return;
                }
            }
            else
            {
                unitView = visual.GetComponent<UnitView>();
                if (unitView != null)
                {
                    unitView.UpdateVisuals();
                }

                // 전투 컨트롤러 업데이트 (필드에 배치된 유닛만)
                if (unit.IsOnField())
                {
                    combatController = visual.GetComponent<UnitCombatController>();
                    if (combatController == null)
                    {
                        combatController = visual.AddComponent<UnitCombatController>();
                    }
                    combatController.Initialize(unit);
                }
                else
                {
                    // 대기석으로 이동한 경우 전투 컨트롤러 제거
                    combatController = visual.GetComponent<UnitCombatController>();
                    if (combatController != null)
                    {
                        Destroy(combatController);
                    }
                }
            }

            // Update Position with Y offset
            if (unit.IsOnField())
            {
                var tile = GetTile(unit.GridIndex);
                if (tile != null)
                {
                    Vector3 pos = tile.transform.position;
                    pos.y += _unitYOffset;
                    visual.transform.position = pos;
                }
            }
            else if (unit.IsOnBench())
            {
                var benchSlot = GetBenchSlot(unit.BenchIndex);
                if (benchSlot != null)
                {
                    Vector3 pos = benchSlot.transform.position;
                    pos.y += _unitYOffset;
                    visual.transform.position = pos;
                }
            }
        }

        public void UpdateBenchVisuals()
        {
            // 서버에서 InventoryManager를 통해 대기석 유닛 조회
            if (GameManager.Instance == null || GameManager.Instance.Server == null) return;
            
            var serverSimulator = GameManager.Instance.Server as Server.ServerSimulator;
            if (serverSimulator == null) return;
            
            var inventory = serverSimulator.InventoryManager;
            if (inventory == null) return;

            // Track active bench units
            HashSet<long> activeBenchInstanceIds = new HashSet<long>();

            foreach (var unit in inventory.BenchUnits)
            {
                activeBenchInstanceIds.Add(unit.InstanceID);
                UpdateOrCreateUnitVisual(unit);
            }

            // Remove stale bench visuals (필드 유닛은 제외)
            RemoveStaleVisuals(activeBenchInstanceIds, inventory.FieldUnits);
        }

        /// <summary>
        /// 활성 유닛 목록과 보호할 유닛 목록을 기반으로 오래된 시각화를 제거합니다.
        /// </summary>
        private void RemoveStaleVisuals(HashSet<long> activeInstanceIds, System.Collections.Generic.IReadOnlyList<UnitInstance> protectedUnits)
        {
            HashSet<long> protectedInstanceIds = new HashSet<long>();
            foreach (var unit in protectedUnits)
            {
                protectedInstanceIds.Add(unit.InstanceID);
            }

            List<long> toRemove = new List<long>();
            foreach (var id in _unitVisuals.Keys)
            {
                // 보호된 유닛은 제외 (예: 필드 유닛은 대기석 업데이트 시 제외)
                if (protectedInstanceIds.Contains(id))
                    continue;
                
                // 활성 유닛이 아니면 제거 대상
                if (!activeInstanceIds.Contains(id))
                {
                    toRemove.Add(id);
                }
            }

            foreach (var id in toRemove)
            {
                if (_unitVisuals.TryGetValue(id, out var obj))
                {
                    Destroy(obj);
                    _unitVisuals.Remove(id);
                }
            }
        }
    }
}

