using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// 판매 관리 시스템
    /// 유닛 판매 및 골드 환급을 처리합니다.
    /// </summary>
    public class SellManager
    {
        /// <summary>
        /// 유닛 판매 및 골드 환급
        /// </summary>
        /// <param name="unit">판매할 유닛</param>
        /// <param name="unitDataTable">유닛 데이터 테이블</param>
        /// <param name="inventory">인벤토리 매니저 (유닛 제거용)</param>
        /// <param name="poolManager">유닛 풀 매니저 (풀 복구용, 선택사항)</param>
        /// <returns>판매 결과</returns>
        public SellResult SellUnit(UnitInstance unit, UnitDataTable unitDataTable, InventoryManager inventory, UnitPoolManager? poolManager = null)
        {
            if (unit == null)
            {
                return new SellResult
                {
                    Success = false,
                    FailureReason = "Unit is null"
                };
            }

            // UnitData 조회
            var unitData = unitDataTable.GetUnitData(unit.DataID);
            if (unitData == null)
            {
                return new SellResult
                {
                    Success = false,
                    FailureReason = $"UnitData not found: {unit.DataID}"
                };
            }

            // 판매 가격 계산
            int sellPrice = UnitStatCalculator.CalculateSellPrice(unitData.Cost, unit.StarLevel);

            // 인벤토리에서 제거
            bool removed = inventory.RemoveUnit(unit);
            if (!removed)
            {
                return new SellResult
                {
                    Success = false,
                    FailureReason = "Failed to remove unit from inventory"
                };
            }

            // 풀 복구 (판매 시 유닛이 다시 풀로 돌아감)
            if (poolManager != null)
            {
                poolManager.IncreaseCount(unit.DataID, unitDataTable);
            }

            return new SellResult
            {
                Success = true,
                RefundGold = sellPrice,
                SoldUnit = unit
            };
        }
    }
}

