using System.Collections.Generic;

namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// 레벨별 상점 확률 테이블
    /// 플레이어 레벨에 따른 등급별 등장 확률을 관리합니다.
    /// LevelDataTable을 참조하여 확률을 가져옵니다.
    /// </summary>
    public class ShopProbabilityTable
    {
        private readonly LevelDataTable _levelDataTable;

        public ShopProbabilityTable(LevelDataTable levelDataTable)
        {
            _levelDataTable = levelDataTable;
        }

        /// <summary>
        /// 레벨별 등급 확률 조회
        /// </summary>
        /// <param name="level">플레이어 레벨</param>
        /// <param name="tier">등급 (1~5)</param>
        /// <returns>확률 (%)</returns>
        public int GetTierProbability(int level, int tier)
        {
            if (tier < 1 || tier > 5)
                return 0;

            if (_levelDataTable == null)
                return 0;

            var rates = _levelDataTable.GetTierRates(level);
            if (rates == null || rates.Count < 5)
                return 0;

            return rates[tier - 1];
        }

        /// <summary>
        /// 확률 테이블에 따라 등급 결정
        /// </summary>
        /// <param name="level">플레이어 레벨</param>
        /// <param name="randomValue">1~100 사이의 랜덤 값</param>
        /// <returns>결정된 등급 (1~5), 실패 시 0</returns>
        public int DetermineTier(int level, int randomValue)
        {
            if (randomValue < 1 || randomValue > 100)
                return 0;

            if (_levelDataTable == null)
                return 0;

            var rates = _levelDataTable.GetTierRates(level);
            if (rates == null || rates.Count < 5)
                return 0;

            int cumulative = 0;
            for (int tier = 1; tier <= 5; tier++)
            {
                cumulative += rates[tier - 1];
                if (randomValue <= cumulative)
                {
                    return tier;
                }
            }

            // 확률 합이 100이 아닌 경우를 대비해 마지막 등급 반환
            return 5;
        }

        /// <summary>
        /// 레벨별 전체 확률 배열 조회
        /// </summary>
        /// <param name="level">플레이어 레벨</param>
        /// <returns>등급별 확률 배열 [1코, 2코, 3코, 4코, 5코]</returns>
        public int[] GetProbabilityArray(int level)
        {
            if (_levelDataTable == null)
                return new int[] { 100, 0, 0, 0, 0 };

            var rates = _levelDataTable.GetTierRates(level);
            return rates.ToArray();
        }
    }
}
