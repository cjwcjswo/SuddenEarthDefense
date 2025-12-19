using System;
using System.Collections.Generic;
using System.Linq;
using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// 합성 매니저
    /// 유닛 합성 로직을 처리합니다.
    /// </summary>
    public class MergeManager
    {
        private const int MaxRecursionDepth = 10; // 연쇄 합성 최대 깊이 제한

        /// <summary>
        /// 유닛 업그레이드 이벤트
        /// </summary>
        public event Action<UnitInstance>? OnUnitUpgrade;

        /// <summary>
        /// 합성 시도
        /// </summary>
        /// <param name="newUnit">새로 획득한 유닛</param>
        /// <param name="inventory">인벤토리 매니저</param>
        /// <param name="unitDataTable">유닛 데이터 테이블</param>
        /// <returns>합성 결과</returns>
        public MergeResult TryMerge(UnitInstance newUnit, InventoryManager inventory, UnitDataTable unitDataTable)
        {
            return TryMergeRecursive(newUnit, inventory, unitDataTable, 0);
        }

        /// <summary>
        /// 재귀적 합성 처리
        /// </summary>
        private MergeResult TryMergeRecursive(UnitInstance newUnit, InventoryManager inventory, UnitDataTable unitDataTable, int depth)
        {
            if (depth >= MaxRecursionDepth)
            {
                return new MergeResult
                {
                    Success = false,
                    FailureReason = "Maximum recursion depth reached"
                };
            }

            // 1. 스캔: 동일한 DataID와 StarLevel을 가진 유닛 검색
            var candidates = inventory.FindUnitsByDataIdAndStarLevel(newUnit.DataID, newUnit.StarLevel);

            // 2. 검사: 3개 이상인지 확인
            if (candidates.Count < 3)
            {
                return new MergeResult
                {
                    Success = false,
                    FailureReason = $"Not enough units to merge. Found: {candidates.Count}, Required: 3"
                };
            }

            // 3. 타겟 선정
            var target = SelectTarget(candidates, newUnit);

            // 4. 실행: 합성 처리
            var result = ExecuteMerge(target, candidates, inventory, unitDataTable);

            // 5. 피드백: 이벤트 발생
            if (result.Success && result.UpgradedUnit != null)
            {
                OnUnitUpgrade?.Invoke(result.UpgradedUnit);
            }

            // 6. 연쇄 검사: 업그레이드된 유닛에 대해 다시 합성 시도
            if (result.Success && result.UpgradedUnit != null)
            {
                var recursiveResult = TryMergeRecursive(result.UpgradedUnit, inventory, unitDataTable, depth + 1);
                
                // 연쇄 합성이 발생한 경우 결과 병합
                if (recursiveResult.Success)
                {
                    result.RemovedUnits.AddRange(recursiveResult.RemovedUnits);
                    result.UpgradedUnit = recursiveResult.UpgradedUnit;
                }
            }

            return result;
        }

        /// <summary>
        /// 타겟 선정 (우선순위 적용)
        /// </summary>
        private UnitInstance SelectTarget(List<UnitInstance> candidates, UnitInstance newUnit)
        {
            // 우선순위 1: 전투 필드(Grid) 위에 있는 유닛
            var fieldUnits = candidates.Where(u => u.IsOnField()).ToList();
            if (fieldUnits.Any())
            {
                // 우선순위 2: 장비 아이템을 보유한 유닛
                var unitsWithItems = fieldUnits.Where(u => u.Items.Count > 0).ToList();
                if (unitsWithItems.Any())
                {
                    // 우선순위 3: 가장 높은 등급의 장비를 가진 유닛
                    // (현재는 아이템 등급 시스템이 없으므로 첫 번째 유닛 반환)
                    return unitsWithItems.First();
                }
                return fieldUnits.First();
            }

            // 우선순위 4: 방금 구매/획득한 유닛 (NewUnit)
            if (candidates.Contains(newUnit))
            {
                return newUnit;
            }

            // 기본값: 첫 번째 유닛
            return candidates.First();
        }

        /// <summary>
        /// 합성 실행
        /// </summary>
        private MergeResult ExecuteMerge(UnitInstance target, List<UnitInstance> candidates, InventoryManager inventory, UnitDataTable unitDataTable)
        {
            // Target을 제외한 나머지 2개 유닛 (Victims) 선정
            var victims = candidates.Where(u => u.InstanceID != target.InstanceID).Take(2).ToList();

            if (victims.Count < 2)
            {
                return new MergeResult
                {
                    Success = false,
                    FailureReason = "Not enough victims to merge"
                };
            }

            // UnitData 조회
            var unitData = unitDataTable.GetUnitData(target.DataID);
            if (unitData == null)
            {
                return new MergeResult
                {
                    Success = false,
                    FailureReason = $"UnitData not found: {target.DataID}"
                };
            }

            // Victims 제거
            foreach (var victim in victims)
            {
                inventory.RemoveUnit(victim);
            }

            // Target 업그레이드
            target.StarLevel++;
            UnitStatCalculator.UpdateUnitStatsNew(target, unitData);

            // Victims의 아이템을 Target에게 이양
            foreach (var victim in victims)
            {
                foreach (var itemId in victim.Items)
                {
                    if (target.Items.Count < 3) // 아이템 슬롯 제한 (임시)
                    {
                        target.Items.Add(itemId);
                    }
                    // 아이템 슬롯 초과 시 아이템 대기석으로 방출 (추후 구현)
                }
            }

            return new MergeResult
            {
                Success = true,
                UpgradedUnit = target,
                RemovedUnits = victims
            };
        }
    }
}

