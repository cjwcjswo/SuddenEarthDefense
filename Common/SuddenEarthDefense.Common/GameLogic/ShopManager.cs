using System;
using System.Linq;
using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// 상점 관리 시스템
    /// 리롤, 구매, 경험치 구매, 잠금 기능을 처리합니다.
    /// </summary>
    public class ShopManager
    {
        /// <summary>
        /// 상점 슬롯 (5개)
        /// null이면 빈 슬롯, int는 UnitID
        /// </summary>
        public int?[] ShopSlots { get; private set; } = new int?[5];

        /// <summary>
        /// 잠금 상태
        /// </summary>
        public bool IsLocked { get; private set; }

        /// <summary>
        /// 리롤 비용
        /// </summary>
        private const int RerollCost = 2;

        /// <summary>
        /// 경험치 구매 비용
        /// </summary>
        private const int BuyXPCost = 4;

        /// <summary>
        /// 경험치 구매 시 획득 경험치
        /// </summary>
        private const int XPAmount = 4;

        /// <summary>
        /// 리롤 실행
        /// </summary>
        /// <param name="playerLevel">플레이어 레벨</param>
        /// <param name="playerGold">플레이어 골드</param>
        /// <param name="poolManager">유닛 풀 매니저</param>
        /// <param name="unitDataTable">유닛 데이터 테이블</param>
        /// <param name="probTable">확률 테이블</param>
        /// <param name="random">랜덤 생성기 (선택사항)</param>
        /// <returns>리롤 결과</returns>
        public ShopResult Reroll(
            int playerLevel,
            ref int playerGold,
            UnitPoolManager poolManager,
            UnitDataTable unitDataTable,
            ShopProbabilityTable probTable,
            Random? random = null)
        {
            var result = new ShopResult();

            // 골드 검증
            if (playerGold < RerollCost)
            {
                result.Success = false;
                result.FailureReason = $"골드가 부족합니다. (필요: {RerollCost}G, 보유: {playerGold}G)";
                return result;
            }

            // 잠금 상태 체크
            if (IsLocked)
            {
                result.Success = false;
                result.FailureReason = "상점이 잠겨있습니다.";
                return result;
            }

            random ??= new Random();

            // 골드 차감
            playerGold -= RerollCost;
            result.GoldSpent = RerollCost;

            // 슬롯 초기화 및 새 유닛 생성
            for (int i = 0; i < 5; i++)
            {
                // Step 1: 확률로 티어 결정
                int randomValue = random.Next(1, 101); // 1~100
                int tier = probTable.DetermineTier(playerLevel, randomValue);

                if (tier == 0)
                {
                    ShopSlots[i] = null; // 확률 결정 실패 시 빈 슬롯
                    continue;
                }

                // Step 2: 풀에서 유닛 선택
                int? unitId = poolManager.GetRandomUnitId(tier, unitDataTable, random);
                ShopSlots[i] = unitId;
            }

            result.Success = true;
            return result;
        }

        /// <summary>
        /// 유닛 구매
        /// </summary>
        /// <param name="slotIndex">슬롯 인덱스 (0~4)</param>
        /// <param name="playerGold">플레이어 골드 (ref)</param>
        /// <param name="playerId">플레이어 ID</param>
        /// <param name="poolManager">유닛 풀 매니저</param>
        /// <param name="inventory">인벤토리 매니저</param>
        /// <param name="benchManager">대기석 매니저</param>
        /// <param name="mergeManager">합성 매니저</param>
        /// <param name="unitDataTable">유닛 데이터 테이블</param>
        /// <returns>구매 결과</returns>
        public ShopResult BuyUnit(
            int slotIndex,
            ref int playerGold,
            int playerId,
            UnitPoolManager poolManager,
            InventoryManager inventory,
            BenchManager benchManager,
            MergeManager mergeManager,
            UnitDataTable unitDataTable)
        {
            var result = new ShopResult();

            // 슬롯 인덱스 검증
            if (slotIndex < 0 || slotIndex >= 5)
            {
                result.Success = false;
                result.FailureReason = "잘못된 슬롯 인덱스입니다.";
                return result;
            }

            // 슬롯이 비어있는지 확인
            int? unitId = ShopSlots[slotIndex];
            if (unitId == null)
            {
                result.Success = false;
                result.FailureReason = "빈 슬롯입니다.";
                return result;
            }

            // UnitData 조회
            var unitData = unitDataTable.GetUnitData(unitId.Value);
            if (unitData == null)
            {
                result.Success = false;
                result.FailureReason = $"유닛 데이터를 찾을 수 없습니다: {unitId.Value}";
                return result;
            }

            // 1. 골드 검증
            if (playerGold < unitData.Cost)
            {
                result.Success = false;
                result.FailureReason = $"골드가 부족합니다. (필요: {unitData.Cost}G, 보유: {playerGold}G)";
                return result;
            }

            // 2. 풀 수량 확인
            int remainingCount = poolManager.GetRemainingCount(unitId.Value);
            if (remainingCount <= 0)
            {
                result.Success = false;
                result.FailureReason = "해당 유닛의 풀이 고갈되었습니다.";
                return result;
            }

            // 3. 대기석 공간 확인 (합성 가능 여부 포함)
            var newUnit = new UnitInstance
            {
                DataID = unitData.Id,
                StarLevel = 1,
                OwnerPlayerID = playerId
            };

            // 스탯 계산 (새로운 방식 사용)
            UnitStatCalculator.UpdateUnitStatsNew(newUnit, unitData);

            if (!benchManager.CanPurchaseUnit(newUnit, inventory, mergeManager, unitDataTable))
            {
                result.Success = false;
                result.FailureReason = "대기석이 가득 찼고 합성도 불가능합니다.";
                return result;
            }

            // 4. 실행: 골드 차감, 풀 감소, 슬롯 비우기
            playerGold -= unitData.Cost;
            result.GoldSpent = unitData.Cost;

            if (!poolManager.DecreaseCount(unitId.Value))
            {
                result.Success = false;
                result.FailureReason = "풀 수량 감소 실패";
                return result;
            }

            ShopSlots[slotIndex] = null;

            // 5. 유닛 생성 및 대기석 배치
            int benchIndex = benchManager.TryAddUnitToBench(newUnit, inventory);
            if (benchIndex == -1)
            {
                result.Success = false;
                result.FailureReason = "대기석 배치 실패";
                return result;
            }

            result.PurchasedUnit = newUnit;

            // 6. 합성 체크
            var mergeResult = mergeManager.TryMerge(newUnit, inventory, unitDataTable);
            if (mergeResult.Success)
            {
                // 합성 성공 시 업그레이드된 유닛이 PurchasedUnit이 됨
                result.PurchasedUnit = mergeResult.UpgradedUnit;
            }

            result.Success = true;
            return result;
        }

        /// <summary>
        /// 경험치 구매
        /// </summary>
        /// <param name="playerGold">플레이어 골드 (ref)</param>
        /// <param name="playerLevel">플레이어 레벨 객체</param>
        /// <returns>구매 결과</returns>
        public ShopResult BuyXP(ref int playerGold, PlayerLevel playerLevel)
        {
            var result = new ShopResult();

            // 골드 검증
            if (playerGold < BuyXPCost)
            {
                result.Success = false;
                result.FailureReason = $"골드가 부족합니다. (필요: {BuyXPCost}G, 보유: {playerGold}G)";
                return result;
            }

            // 최대 레벨 체크
            if (playerLevel.Level >= 9)
            {
                result.Success = false;
                result.FailureReason = "이미 최대 레벨입니다.";
                return result;
            }

            // 골드 차감 및 경험치 추가
            playerGold -= BuyXPCost;
            result.GoldSpent = BuyXPCost;
            result.ExperienceGained = XPAmount;

            bool leveledUp = playerLevel.AddExperience(XPAmount);
            if (leveledUp)
            {
                // 레벨업 발생 (이벤트는 PlayerLevel에서 처리하지 않음, 필요시 추가 가능)
            }

            result.Success = true;
            return result;
        }

        /// <summary>
        /// 잠금 토글
        /// </summary>
        public void ToggleLock()
        {
            IsLocked = !IsLocked;
        }

        /// <summary>
        /// 잠금 설정
        /// </summary>
        /// <param name="locked">잠금 상태</param>
        public void SetLocked(bool locked)
        {
            IsLocked = locked;
        }

        /// <summary>
        /// 상점 초기화 (모든 슬롯 비우기)
        /// </summary>
        public void Clear()
        {
            for (int i = 0; i < ShopSlots.Length; i++)
            {
                ShopSlots[i] = null;
            }
            IsLocked = false;
        }
    }
}

