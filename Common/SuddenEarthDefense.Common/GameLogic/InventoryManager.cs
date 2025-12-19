using System.Collections.Generic;
using System.Linq;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Common.GameLogic;

namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// 인벤토리 관리 시스템
    /// 필드와 대기석의 유닛을 관리합니다.
    /// </summary>
    public class InventoryManager
    {
        private readonly List<UnitInstance> _fieldUnits = new List<UnitInstance>(); // GridIndex 0~23 (4x6 = 24 tiles)
        private readonly List<UnitInstance> _benchUnits = new List<UnitInstance>();  // GridIndex -1

        /// <summary>필드 유닛 리스트 (읽기 전용)</summary>
        public IReadOnlyList<UnitInstance> FieldUnits => _fieldUnits;

        /// <summary>대기석 유닛 리스트 (읽기 전용)</summary>
        public IReadOnlyList<UnitInstance> BenchUnits => _benchUnits;

        /// <summary>모든 유닛 리스트 (필드 + 대기석)</summary>
        public IEnumerable<UnitInstance> AllUnits => _fieldUnits.Concat(_benchUnits);

        /// <summary>
        /// 유닛 추가
        /// </summary>
        /// <param name="unit">추가할 유닛</param>
        public void AddUnit(UnitInstance unit)
        {
            System.Diagnostics.Debug.WriteLine($"[InventoryManager] AddUnit - UnitID: {unit.InstanceID}, GridIndex: {unit.GridIndex}, BenchIndex: {unit.BenchIndex}, IsOnField: {unit.IsOnField()}, IsOnBench: {unit.IsOnBench()}");
            
            if (unit.IsOnField())
            {
                System.Diagnostics.Debug.WriteLine($"[InventoryManager] AddUnit - Unit is on field");
                // 필드에 배치
                if (unit.GridIndex >= 0 && unit.GridIndex < RectGridUtils.TotalTiles)
                {
                    // 중복 체크
                    if (_fieldUnits.Any(u => u.GridIndex == unit.GridIndex))
                    {
                        System.Diagnostics.Debug.WriteLine($"[InventoryManager] AddUnit FAILED - GridIndex {unit.GridIndex} is already occupied");
                        throw new System.Exception($"GridIndex {unit.GridIndex} is already occupied");
                    }
                    unit.BenchIndex = -1; // 필드에 배치 시 대기석 인덱스 초기화
                    _fieldUnits.Add(unit);
                    System.Diagnostics.Debug.WriteLine($"[InventoryManager] AddUnit SUCCESS - Unit added to field. FieldUnits count: {_fieldUnits.Count}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[InventoryManager] AddUnit FAILED - Invalid GridIndex: {unit.GridIndex}, Valid range: 0-{RectGridUtils.TotalTiles - 1}");
                }
            }
            else if (unit.IsOnBench())
            {
                System.Diagnostics.Debug.WriteLine($"[InventoryManager] AddUnit - Unit is on bench");
                // 대기석에 배치
                if (unit.BenchIndex >= 0 && unit.BenchIndex < 9)
                {
                    // 중복 체크
                    if (_benchUnits.Any(u => u.BenchIndex == unit.BenchIndex))
                    {
                        System.Diagnostics.Debug.WriteLine($"[InventoryManager] AddUnit FAILED - BenchIndex {unit.BenchIndex} is already occupied");
                        throw new System.Exception($"BenchIndex {unit.BenchIndex} is already occupied");
                    }
                }
                _benchUnits.Add(unit);
                System.Diagnostics.Debug.WriteLine($"[InventoryManager] AddUnit SUCCESS - Unit added to bench. BenchUnits count: {_benchUnits.Count}");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"[InventoryManager] AddUnit FAILED - Unit is neither on field nor bench. GridIndex: {unit.GridIndex}, BenchIndex: {unit.BenchIndex}");
            }
        }

        /// <summary>
        /// 유닛 제거
        /// </summary>
        /// <param name="unit">제거할 유닛</param>
        /// <returns>제거 성공 여부</returns>
        public bool RemoveUnit(UnitInstance unit)
        {
            System.Diagnostics.Debug.WriteLine($"[InventoryManager] RemoveUnit - UnitID: {unit.InstanceID}, GridIndex: {unit.GridIndex}, BenchIndex: {unit.BenchIndex}, IsOnField: {unit.IsOnField()}, IsOnBench: {unit.IsOnBench()}");
            
            bool removed = false;
            if (unit.IsOnField())
            {
                removed = _fieldUnits.Remove(unit);
                System.Diagnostics.Debug.WriteLine($"[InventoryManager] RemoveUnit - From field, Result: {removed}, FieldUnits count: {_fieldUnits.Count}");
            }
            else if (unit.IsOnBench())
            {
                removed = _benchUnits.Remove(unit);
                System.Diagnostics.Debug.WriteLine($"[InventoryManager] RemoveUnit - From bench, Result: {removed}, BenchUnits count: {_benchUnits.Count}");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"[InventoryManager] RemoveUnit FAILED - Unit is neither on field nor bench");
            }
            
            return removed;
        }

        /// <summary>
        /// 유닛 이동 (필드 ↔ 대기석)
        /// </summary>
        /// <param name="unit">이동할 유닛</param>
        /// <param name="newGridIndex">새로운 GridIndex (-1: 대기석, 0~23: 필드)</param>
        public void MoveUnit(UnitInstance unit, int newGridIndex)
        {
            RemoveUnit(unit);
            unit.GridIndex = newGridIndex;
            if (newGridIndex == -1)
            {
                // 대기석으로 이동 시 BenchIndex는 별도로 설정해야 함
                // MoveUnitToBench 메서드 사용 권장
            }
            else
            {
                unit.BenchIndex = -1;
            }
            AddUnit(unit);
        }

        /// <summary>
        /// 동일한 DataID를 가진 유닛 검색
        /// </summary>
        /// <param name="dataId">UnitData ID</param>
        /// <returns>조건에 맞는 유닛 리스트</returns>
        public List<UnitInstance> FindUnitsByDataId(int dataId)
        {
            return AllUnits
                .Where(u => u.DataID == dataId)
                .ToList();
        }

        /// <summary>
        /// 동일한 DataID와 StarLevel을 가진 유닛 검색
        /// </summary>
        /// <param name="dataId">UnitData ID</param>
        /// <param name="starLevel">등급</param>
        /// <returns>조건에 맞는 유닛 리스트</returns>
        public List<UnitInstance> FindUnitsByDataIdAndStarLevel(int dataId, int starLevel)
        {
            return AllUnits
                .Where(u => u.DataID == dataId && u.StarLevel == starLevel)
                .ToList();
        }

        /// <summary>
        /// 특정 GridIndex의 유닛 조회
        /// </summary>
        public UnitInstance? GetUnitByGridIndex(int gridIndex)
        {
            if (gridIndex == -1)
            {
                return _benchUnits.FirstOrDefault();
            }
            else if (gridIndex >= 0 && gridIndex < RectGridUtils.TotalTiles)
            {
                return _fieldUnits.FirstOrDefault(u => u.GridIndex == gridIndex);
            }
            return null;
        }

        /// <summary>
        /// 대기석 인덱스로 유닛 조회
        /// </summary>
        public UnitInstance? GetBenchUnit(int benchIndex)
        {
            if (benchIndex < 0 || benchIndex >= 9)
                return null;
            
            return _benchUnits.FirstOrDefault(u => u.BenchIndex == benchIndex);
        }

        /// <summary>
        /// 가장 앞쪽 빈 대기석 슬롯 찾기 (0~8 순차 탐색)
        /// </summary>
        /// <returns>빈 슬롯 인덱스, 없으면 -1</returns>
        public int GetFirstEmptyBenchSlot()
        {
            for (int i = 0; i < 9; i++)
            {
                if (IsBenchSlotEmpty(i))
                {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>
        /// 대기석 슬롯이 비어있는지 확인
        /// </summary>
        public bool IsBenchSlotEmpty(int benchIndex)
        {
            if (benchIndex < 0 || benchIndex >= 9)
                return false;
            
            return !_benchUnits.Any(u => u.BenchIndex == benchIndex);
        }

        /// <summary>
        /// 유닛을 대기석 특정 인덱스로 이동
        /// </summary>
        public void MoveUnitToBench(UnitInstance unit, int benchIndex)
        {
            if (benchIndex < 0 || benchIndex >= 9)
                throw new System.Exception($"Invalid bench index: {benchIndex}");

            RemoveUnit(unit);
            unit.GridIndex = -1;
            unit.BenchIndex = benchIndex;
            AddUnit(unit);
        }

        /// <summary>
        /// 유닛을 필드 특정 인덱스로 이동
        /// </summary>
        public void MoveUnitToField(UnitInstance unit, int gridIndex)
        {
            System.Diagnostics.Debug.WriteLine($"[InventoryManager] MoveUnitToField - UnitID: {unit.InstanceID}, TargetGridIndex: {gridIndex}, Current GridIndex: {unit.GridIndex}, BenchIndex: {unit.BenchIndex}");
            
            if (gridIndex < 0 || gridIndex >= RectGridUtils.TotalTiles)
            {
                System.Diagnostics.Debug.WriteLine($"[InventoryManager] MoveUnitToField FAILED - Invalid grid index: {gridIndex}, Valid range: 0-{RectGridUtils.TotalTiles - 1}");
                throw new System.Exception($"Invalid grid index: {gridIndex}");
            }

            System.Diagnostics.Debug.WriteLine($"[InventoryManager] MoveUnitToField - Before RemoveUnit: FieldUnits={_fieldUnits.Count}, BenchUnits={_benchUnits.Count}");
            RemoveUnit(unit);
            System.Diagnostics.Debug.WriteLine($"[InventoryManager] MoveUnitToField - After RemoveUnit: FieldUnits={_fieldUnits.Count}, BenchUnits={_benchUnits.Count}");
            
            unit.GridIndex = gridIndex;
            unit.BenchIndex = -1;
            
            System.Diagnostics.Debug.WriteLine($"[InventoryManager] MoveUnitToField - Unit updated: GridIndex={unit.GridIndex}, BenchIndex={unit.BenchIndex}, IsOnField={unit.IsOnField()}, IsOnBench={unit.IsOnBench()}");
            
            System.Diagnostics.Debug.WriteLine($"[InventoryManager] MoveUnitToField - Before AddUnit: FieldUnits={_fieldUnits.Count}, BenchUnits={_benchUnits.Count}");
            AddUnit(unit);
            System.Diagnostics.Debug.WriteLine($"[InventoryManager] MoveUnitToField - After AddUnit: FieldUnits={_fieldUnits.Count}, BenchUnits={_benchUnits.Count}");
            System.Diagnostics.Debug.WriteLine($"[InventoryManager] MoveUnitToField SUCCESS - Unit moved to field");
        }

        /// <summary>
        /// 대기석 내 두 유닛의 위치를 교환 (Swap)
        /// </summary>
        public void SwapBenchUnits(int index1, int index2)
        {
            if (index1 < 0 || index1 >= 9 || index2 < 0 || index2 >= 9)
                throw new System.Exception($"Invalid bench indices: {index1}, {index2}");

            var unit1 = GetBenchUnit(index1);
            var unit2 = GetBenchUnit(index2);

            if (unit1 != null)
            {
                unit1.BenchIndex = index2;
            }
            if (unit2 != null)
            {
                unit2.BenchIndex = index1;
            }
        }

        /// <summary>
        /// 필드 빈 슬롯 찾기
        /// </summary>
        /// <returns>빈 GridIndex, 없으면 -1</returns>
        public int FindEmptyFieldSlot()
        {
            for (int i = 0; i < RectGridUtils.TotalTiles; i++)
            {
                if (_fieldUnits.All(u => u.GridIndex != i))
                {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>
        /// 대기석 빈 슬롯 개수
        /// </summary>
        public int GetAvailableBenchSlots()
        {
            return 9 - _benchUnits.Count;
        }

        /// <summary>
        /// 대기석이 가득 찼는지 확인
        /// </summary>
        public bool IsBenchFull()
        {
            return _benchUnits.Count >= 9;
        }

        /// <summary>
        /// 필드 최대 유닛 수 체크
        /// </summary>
        public bool CanDeployToField(int maxFieldUnits = RectGridUtils.TotalTiles)
        {
            return _fieldUnits.Count < maxFieldUnits;
        }

        /// <summary>
        /// 필드 유닛 수
        /// </summary>
        public int FieldUnitCount => _fieldUnits.Count;

        /// <summary>
        /// 모든 유닛 초기화
        /// </summary>
        public void Clear()
        {
            _fieldUnits.Clear();
            _benchUnits.Clear();
        }
    }
}

