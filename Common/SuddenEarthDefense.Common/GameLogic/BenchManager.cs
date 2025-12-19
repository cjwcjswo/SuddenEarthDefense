using System;
using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// 대기석 관리 시스템
    /// 대기석 관련 로직을 처리합니다.
    /// </summary>
    public class BenchManager
    {
        /// <summary>
        /// 대기석에 유닛 추가 (자동 빈 슬롯 찾기)
        /// </summary>
        /// <param name="unit">추가할 유닛</param>
        /// <param name="inventory">인벤토리 매니저</param>
        /// <returns>성공 시 배치된 BenchIndex, 실패 시 -1</returns>
        public int TryAddUnitToBench(UnitInstance unit, InventoryManager inventory)
        {
            int emptySlot = inventory.GetFirstEmptyBenchSlot();
            if (emptySlot == -1)
            {
                return -1; // 대기석 가득 참
            }

            unit.GridIndex = -1;
            unit.BenchIndex = emptySlot;
            inventory.AddUnit(unit);
            return emptySlot;
        }

        /// <summary>
        /// 유닛 구매 가능 여부 체크 (가득 찬 경우 합성 가능 여부 확인)
        /// </summary>
        public bool CanPurchaseUnit(UnitInstance newUnit, InventoryManager inventory, MergeManager mergeManager, UnitDataTable unitDataTable)
        {
            // 대기석에 빈 자리가 있으면 구매 가능
            if (!inventory.IsBenchFull())
            {
                return true;
            }

            // 대기석이 가득 찬 경우, 합성이 가능한지 확인
            // 합성 가능 = 동일한 DataID와 StarLevel을 가진 유닛이 2개 이상 있으면 합성 후 공간 확보 가능
            var candidates = inventory.FindUnitsByDataIdAndStarLevel(newUnit.DataID, newUnit.StarLevel);
            
            // 기존 유닛 2개 + 새 유닛 1개 = 합성 가능 (공간 1개 확보)
            if (candidates.Count >= 2)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// 대기석 내 유닛 이동 (Swap 포함)
        /// </summary>
        public bool TryMoveUnit(UnitInstance unit, int targetBenchIndex, InventoryManager inventory)
        {
            if (targetBenchIndex < 0 || targetBenchIndex >= 9)
            {
                return false;
            }

            if (!unit.IsOnBench())
            {
                return false;
            }

            int currentIndex = unit.BenchIndex;
            var targetUnit = inventory.GetBenchUnit(targetBenchIndex);

            if (targetUnit == null)
            {
                // 빈 슬롯으로 이동
                inventory.RemoveUnit(unit);
                unit.BenchIndex = targetBenchIndex;
                inventory.AddUnit(unit);
                return true;
            }
            else
            {
                // Swap
                inventory.SwapBenchUnits(currentIndex, targetBenchIndex);
                return true;
            }
        }

        /// <summary>
        /// 대기석 → 필드 출전
        /// </summary>
        public bool TryDeployUnit(UnitInstance unit, int targetGridIndex, InventoryManager inventory, int maxFieldUnits = RectGridUtils.TotalTiles)
        {
            System.Diagnostics.Debug.WriteLine($"[BenchManager] TryDeployUnit - UnitID: {unit.InstanceID}, TargetGridIndex: {targetGridIndex}, MaxFieldUnits: {maxFieldUnits}");
            
            if (!unit.IsOnBench())
            {
                System.Diagnostics.Debug.WriteLine($"[BenchManager] TryDeployUnit FAILED - Unit is not on bench. IsOnBench: {unit.IsOnBench()}, GridIndex: {unit.GridIndex}, BenchIndex: {unit.BenchIndex}");
                return false;
            }

            if (targetGridIndex < 0 || targetGridIndex >= RectGridUtils.TotalTiles)
            {
                System.Diagnostics.Debug.WriteLine($"[BenchManager] TryDeployUnit FAILED - Invalid grid index. TargetGridIndex: {targetGridIndex}, Valid range: 0-{RectGridUtils.TotalTiles - 1}");
                return false;
            }

            // 인구수 제한 체크
            int currentFieldCount = inventory.FieldUnitCount;
            bool canDeploy = inventory.CanDeployToField(maxFieldUnits);
            System.Diagnostics.Debug.WriteLine($"[BenchManager] Population check - CurrentFieldCount: {currentFieldCount}, MaxFieldUnits: {maxFieldUnits}, CanDeploy: {canDeploy}");
            
            if (!canDeploy)
            {
                System.Diagnostics.Debug.WriteLine($"[BenchManager] TryDeployUnit FAILED - Population limit reached. Current: {currentFieldCount}, Max: {maxFieldUnits}");
                return false;
            }

            // 목표 위치가 이미 차있는지 확인
            var existingUnit = inventory.GetUnitByGridIndex(targetGridIndex);
            if (existingUnit != null)
            {
                System.Diagnostics.Debug.WriteLine($"[BenchManager] TryDeployUnit FAILED - Target grid index already occupied. ExistingUnitID: {existingUnit.InstanceID}");
                return false; // 이미 유닛이 있음
            }

            System.Diagnostics.Debug.WriteLine($"[BenchManager] TryDeployUnit - All checks passed, calling MoveUnitToField");
            try
            {
                inventory.MoveUnitToField(unit, targetGridIndex);
                System.Diagnostics.Debug.WriteLine($"[BenchManager] TryDeployUnit SUCCESS - Unit moved to field. New GridIndex: {unit.GridIndex}, BenchIndex: {unit.BenchIndex}");
                return true;
            }
            catch (System.Exception e)
            {
                System.Diagnostics.Debug.WriteLine($"[BenchManager] TryDeployUnit FAILED - Exception in MoveUnitToField: {e.Message}\n{e.StackTrace}");
                return false;
            }
        }

        /// <summary>
        /// 필드 → 대기석 복귀
        /// </summary>
        public bool TryRecallUnit(UnitInstance unit, InventoryManager inventory)
        {
            if (!unit.IsOnField())
            {
                return false;
            }

            // 대기석에 빈 자리가 있는지 확인
            int emptySlot = inventory.GetFirstEmptyBenchSlot();
            if (emptySlot == -1)
            {
                return false; // 대기석 가득 참
            }

            inventory.MoveUnitToBench(unit, emptySlot);
            return true;
        }
    }
}

