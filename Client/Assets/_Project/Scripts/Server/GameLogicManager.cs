#nullable enable
using UnityEngine;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Common.GameLogic;
using SuddenEarthDefense.Server;

namespace SuddenEarthDefense.Server
{
    /// <summary>
    /// 게임 로직 관리자
    /// ServerSimulator의 게임 로직을 보조하는 헬퍼 클래스
    /// 복잡한 로직 조합이나 추가 기능을 제공
    /// </summary>
    public static class GameLogicManager
    {
        /// <summary>
        /// 유닛 구매 및 대기석 배치 (상점 시스템 통합)
        /// 주의: ShopManager.BuyUnit이 이미 모든 로직을 포함하므로, 이 메서드는 단순 래퍼입니다.
        /// </summary>
        public static bool TryPurchaseAndPlaceUnit(
            ServerSimulator server,
            int slotIndex,
            int playerId,
            ref int gold)
        {
            if (server == null) return false;

            // ShopManager.BuyUnit은 이미 구매, 대기석 배치, 합성까지 모두 처리합니다.
            var shopResult = server.ShopManager.BuyUnit(
                slotIndex,
                ref gold,
                playerId,
                server.UnitPoolManager,
                server.InventoryManager,
                server.BenchManager,
                server.MergeManager,
                server.UnitDataTable ?? throw new System.Exception("UnitDataTable is not initialized"));

            if (!shopResult.Success)
            {
                return false;
            }

            // 골드 업데이트
            server.SetGold(gold);

            return true;
        }

        /// <summary>
        /// 유닛 판매 처리
        /// </summary>
        public static bool TrySellUnit(
            ServerSimulator server,
            long unitInstanceId,
            ref int gold)
        {
            if (server == null) return false;

            UnitInstance? unit = null;
            foreach (var u in server.InventoryManager.AllUnits)
            {
                if (u.InstanceID == unitInstanceId)
                {
                    unit = u;
                    break;
                }
            }

            if (unit == null) return false;

            // 판매 처리 (SellManager.SellUnit은 이미 인벤토리에서 제거함)
            var sellResult = server.SellManager.SellUnit(
                unit, 
                server.UnitDataTable, 
                server.InventoryManager, 
                server.UnitPoolManager);
            
            if (!sellResult.Success)
            {
                return false;
            }

            // 필드에 있던 경우 GridSystem에서도 제거
            if (unit.IsOnField())
            {
                server.GridSystem.RemoveUnit(unit.GridIndex);
            }

            // 골드 추가 (RefundGold 속성 사용)
            gold += sellResult.RefundGold;
            server.SetGold(gold);

            return true;
        }

        /// <summary>
        /// 유닛 합성 시도 (자동 합성)
        /// </summary>
        public static bool TryMergeUnit(
            ServerSimulator server,
            UnitInstance newUnit)
        {
            if (server == null || newUnit == null) return false;

            // MergeManager.TryMerge는 UnitDataTable도 필요합니다.
            var mergeResult = server.MergeManager.TryMerge(
                newUnit, 
                server.InventoryManager, 
                server.UnitDataTable);
            
            return mergeResult.Success;
        }
    }
}

