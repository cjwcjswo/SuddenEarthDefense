using System;
using System.Collections.Generic;
using System.Linq;
using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// 유닛 풀 관리 시스템
    /// 게임 내 유닛의 총 개수를 관리하고, 구매/판매 시 수량을 조절합니다.
    /// </summary>
    public class UnitPoolManager
    {
        /// <summary>
        /// 유닛별 남은 수량
        /// Key: UnitID, Value: 남은 개수
        /// </summary>
        private readonly Dictionary<int, int> _poolCounts = new Dictionary<int, int>();

        /// <summary>
        /// 등급별 총 개수 테이블
        /// </summary>
        private static readonly Dictionary<int, int> TierTotalCounts = new Dictionary<int, int>
        {
            { 1, 29 }, // 1코스트: 29개
            { 2, 22 }, // 2코스트: 22개
            { 3, 18 }, // 3코스트: 18개
            { 4, 12 }, // 4코스트: 12개
            { 5, 10 }  // 5코스트: 10개
        };

        /// <summary>
        /// 풀 초기화
        /// UnitDataTable의 모든 유닛을 등급별 총 개수로 초기화합니다.
        /// </summary>
        /// <param name="unitDataTable">유닛 데이터 테이블</param>
        public void Initialize(UnitDataTable unitDataTable)
        {
            _poolCounts.Clear();

            foreach (var unitData in unitDataTable.GetAllUnitData())
            {
                int totalCount = GetTotalCountByCost(unitData.Cost);
                _poolCounts[unitData.Id] = totalCount;
            }
        }

        /// <summary>
        /// 코스트에 따른 총 개수 조회
        /// </summary>
        /// <param name="cost">유닛 코스트</param>
        /// <returns>총 개수</returns>
        private int GetTotalCountByCost(int cost)
        {
            if (cost < 1 || cost > 5)
                return 0;

            return TierTotalCounts.TryGetValue(cost, out var count) ? count : 0;
        }

        /// <summary>
        /// 해당 등급에서 랜덤 유닛 선택
        /// 풀에 남은 수량이 있는 유닛만 선택합니다.
        /// </summary>
        /// <param name="tier">등급 (1~5)</param>
        /// <param name="unitDataTable">유닛 데이터 테이블</param>
        /// <param name="random">랜덤 생성기 (선택사항, null이면 기본 Random 사용)</param>
        /// <returns>선택된 유닛 ID, 풀 고갈 시 null</returns>
        public int? GetRandomUnitId(int tier, UnitDataTable unitDataTable, Random? random = null)
        {
            if (tier < 1 || tier > 5)
                return null;

            random ??= new Random();

            // 해당 등급의 유닛 중 풀에 남은 수량이 있는 것만 필터링
            var availableUnits = unitDataTable.GetUnitDataByCost(tier)
                .Where(u => GetRemainingCount(u.Id) > 0)
                .ToList();

            if (availableUnits.Count == 0)
            {
                // 해당 등급 풀 고갈 시 하위 등급으로 대체 시도
                for (int lowerTier = tier - 1; lowerTier >= 1; lowerTier--)
                {
                    var lowerTierUnits = unitDataTable.GetUnitDataByCost(lowerTier)
                        .Where(u => GetRemainingCount(u.Id) > 0)
                        .ToList();

                    if (lowerTierUnits.Count > 0)
                    {
                        var selected = lowerTierUnits[random.Next(lowerTierUnits.Count)];
                        return selected.Id;
                    }
                }

                // 모든 하위 등급도 고갈된 경우 null 반환
                return null;
            }

            // 랜덤 선택
            var selectedUnit = availableUnits[random.Next(availableUnits.Count)];
            return selectedUnit.Id;
        }

        /// <summary>
        /// 유닛 수량 감소 (구매 시)
        /// </summary>
        /// <param name="unitId">유닛 ID</param>
        /// <returns>성공 여부</returns>
        public bool DecreaseCount(int unitId)
        {
            if (!_poolCounts.ContainsKey(unitId))
                return false;

            if (_poolCounts[unitId] <= 0)
                return false;

            _poolCounts[unitId]--;
            return true;
        }

        /// <summary>
        /// 유닛 수량 증가 (판매 시)
        /// </summary>
        /// <param name="unitId">유닛 ID</param>
        /// <param name="unitDataTable">유닛 데이터 테이블 (최대 개수 확인용)</param>
        /// <returns>성공 여부</returns>
        public bool IncreaseCount(int unitId, UnitDataTable unitDataTable)
        {
            if (!_poolCounts.ContainsKey(unitId))
                return false;

            var unitData = unitDataTable.GetUnitData(unitId);
            if (unitData == null)
                return false;

            int totalCount = GetTotalCountByCost(unitData.Cost);
            
            // 최대 개수를 초과하지 않도록 제한
            if (_poolCounts[unitId] >= totalCount)
                return false;

            _poolCounts[unitId]++;
            return true;
        }

        /// <summary>
        /// 남은 수량 조회
        /// </summary>
        /// <param name="unitId">유닛 ID</param>
        /// <returns>남은 수량</returns>
        public int GetRemainingCount(int unitId)
        {
            return _poolCounts.TryGetValue(unitId, out var count) ? count : 0;
        }

        /// <summary>
        /// 풀 초기화 (테스트용)
        /// </summary>
        public void Reset()
        {
            _poolCounts.Clear();
        }

        /// <summary>
        /// 모든 풀 상태 조회 (디버깅용)
        /// </summary>
        public Dictionary<int, int> GetAllPoolCounts()
        {
            return new Dictionary<int, int>(_poolCounts);
        }
    }
}

