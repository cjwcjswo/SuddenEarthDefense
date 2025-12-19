using System;
using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// 유닛 스탯 계산 유틸리티
    /// 등급별 계수를 적용하여 최종 스탯을 계산합니다.
    /// </summary>
    public static class UnitStatCalculator
    {
        /// <summary>등급별 계수 (1.8배)</summary>
        private const double StarMultiplier = 1.8;

        /// <summary>
        /// 최종 스탯 계산
        /// 공식: BaseStat * Math.Pow(1.8, StarLevel - 1)
        /// </summary>
        /// <param name="baseStat">기본 스탯 (1성 기준)</param>
        /// <param name="starLevel">등급 (1~3)</param>
        /// <returns>계산된 최종 스탯</returns>
        public static float CalculateFinalStat(float baseStat, int starLevel)
        {
            if (starLevel < 1) starLevel = 1;
            if (starLevel > 3) starLevel = 3;

            if (starLevel == 1)
                return baseStat;

            double multiplier = Math.Pow(StarMultiplier, starLevel - 1);
            return (float)(baseStat * multiplier);
        }

        /// <summary>
        /// HP 계산
        /// </summary>
        public static float CalculateHp(int baseHp, int starLevel)
        {
            return CalculateFinalStat(baseHp, starLevel);
        }

        /// <summary>
        /// 공격력 계산
        /// </summary>
        public static float CalculateAttackDamage(int baseAd, int starLevel)
        {
            return CalculateFinalStat(baseAd, starLevel);
        }

        /// <summary>
        /// 모델 크기 계산
        /// 1성: 1.0, 2성: 1.2, 3성: 1.4
        /// </summary>
        public static float CalculateScale(int starLevel)
        {
            return starLevel switch
            {
                1 => 1.0f,
                2 => 1.2f,
                3 => 1.4f,
                _ => 1.0f
            };
        }

        /// <summary>
        /// 판매 가격 계산
        /// 1성: Cost x 1, 2성: Cost x 3 - 1, 3성: Cost x 9 - 2
        /// </summary>
        public static int CalculateSellPrice(int cost, int starLevel)
        {
            return starLevel switch
            {
                1 => cost,
                2 => cost * 3 - 1,
                3 => cost * 9 - 2,
                _ => cost
            };
        }

        /// <summary>
        /// AP 계산 (등급별 변화 없음)
        /// </summary>
        public static float CalculateAP(float baseAP, int starLevel)
        {
            // AP는 등급별 변화 없음
            return baseAP;
        }

        /// <summary>
        /// MaxMP 계산 (등급별 변화 없음)
        /// </summary>
        public static float CalculateMaxMP(float baseMaxMP, int starLevel)
        {
            // MaxMP는 등급별 변화 없음
            return baseMaxMP;
        }

        /// <summary>
        /// 전체 UnitStat 계산
        /// </summary>
        /// <param name="data">유닛 정적 데이터</param>
        /// <param name="starLevel">등급 (1~3)</param>
        /// <returns>계산된 UnitStat</returns>
        public static UnitStat CalculateUnitStat(UnitData data, int starLevel)
        {
            return UnitStat.CreateFromUnitData(data, starLevel);
        }

        /// <summary>
        /// UnitInstance의 스탯을 업데이트 (레거시 메서드, 하위 호환성 유지)
        /// </summary>
        [System.Obsolete("Use CalculateUnitStat and set unit.Stats instead.")]
        public static void UpdateUnitStats(UnitInstance unit, UnitData unitData)
        {
            unit.MaxHp = CalculateHp(unitData.BaseHp, unit.StarLevel);
            unit.AttackDamage = CalculateAttackDamage(unitData.BaseAd, unit.StarLevel);
            
            // HP 회복 (업그레이드 시)
            if (unit.CurrentHp > 0)
            {
                unit.RestoreHp();
            }
            else
            {
                unit.CurrentHp = unit.MaxHp;
            }
        }

        /// <summary>
        /// UnitInstance의 스탯을 업데이트 (새로운 방식)
        /// </summary>
        public static void UpdateUnitStatsNew(UnitInstance unit, UnitData unitData)
        {
            // UnitStat 계산
            unit.Stats = CalculateUnitStat(unitData, unit.StarLevel);
            
            // HP 계산 및 설정
            unit.MaxHp = CalculateHp(unitData.BaseHp, unit.StarLevel);
            
            // HP 회복 (업그레이드 시)
            if (unit.CurrentHp > 0)
            {
                unit.RestoreHp();
            }
            else
            {
                unit.CurrentHp = unit.MaxHp;
            }

            // 마나 초기화
            unit.CurrentMP = GameConstants.StartingMP;
        }
    }
}

