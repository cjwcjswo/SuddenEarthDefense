using System;
using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// 몬스터 스탯 계산 유틸리티
    /// 웨이브별 성장 공식 및 데미지 계산
    /// </summary>
    public static class MonsterStatCalculator
    {
        /// <summary>
        /// 일반 몬스터 HP 성장 배율 (웨이브당)
        /// </summary>
        private const float NormalMonsterGrowthRate = 1.2f;

        /// <summary>
        /// 보스 몬스터 HP 성장 배율 (보스 등장 횟수당)
        /// </summary>
        private const float BossMonsterGrowthRate = 1.5f;

        /// <summary>
        /// 일반 몬스터 HP 계산
        /// 공식: BaseHP * (1.2 ^ (WaveIndex - 1))
        /// </summary>
        /// <param name="baseHP">기본 HP</param>
        /// <param name="waveIndex">웨이브 번호 (1부터 시작)</param>
        /// <returns>계산된 HP</returns>
        public static float CalculateNormalMonsterHP(int baseHP, int waveIndex)
        {
            if (waveIndex <= 0)
            {
                return baseHP; // 웨이브 0 이하는 기본값
            }

            // BaseHP * (1.2 ^ (WaveIndex - 1))
            float growthMultiplier = (float)Math.Pow(NormalMonsterGrowthRate, waveIndex - 1);
            return baseHP * growthMultiplier;
        }

        /// <summary>
        /// 보스 몬스터 HP 계산
        /// 공식: BossBaseHP * (1.5 ^ (BossCount - 1))
        /// </summary>
        /// <param name="baseHP">기본 HP</param>
        /// <param name="bossCount">보스 등장 횟수 (1, 2, 3...)</param>
        /// <returns>계산된 HP</returns>
        public static float CalculateBossMonsterHP(int baseHP, int bossCount)
        {
            if (bossCount <= 0)
            {
                return baseHP; // 보스 카운트 0 이하는 기본값
            }

            // BossBaseHP * (1.5 ^ (BossCount - 1))
            float growthMultiplier = (float)Math.Pow(BossMonsterGrowthRate, bossCount - 1);
            return baseHP * growthMultiplier;
        }

        /// <summary>
        /// 방어력 적용 데미지 계산 (레거시 메서드, 하위 호환성 유지)
        /// </summary>
        /// <param name="baseDamage">기본 데미지</param>
        /// <param name="defense">방어력 (0.0~1.0, 0.1이면 10% 감쇄)</param>
        /// <returns>최종 데미지</returns>
        [System.Obsolete("Use CombatCalculator.CalculateFinalDamage instead. This method uses the old formula.")]
        public static float CalculateFinalDamage(float baseDamage, float defense)
        {
            // 방어력은 0.0~1.0 범위로 제한
            defense = Math.Max(0.0f, Math.Min(1.0f, defense));
            
            // 최종 데미지 = 기본 데미지 * (1 - 방어력) (레거시 공식)
            return baseDamage * (1.0f - defense);
        }

        /// <summary>
        /// 방어력 웨이브별 계산
        /// 기획서: 1~10R: 0, 11~20R: 20~50, 21R~: 100+
        /// </summary>
        /// <param name="baseDef">기본 방어력</param>
        /// <param name="waveIndex">웨이브 번호</param>
        /// <returns>계산된 방어력</returns>
        public static float CalculateDefense(float baseDef, int waveIndex)
        {
            // 기획서에 따르면 웨이브별로 방어력이 증가하지만, 현재는 기본값만 반환
            // 추후 웨이브별 공식 추가 가능
            return baseDef;
        }

        /// <summary>
        /// 마법 저항 웨이브별 계산
        /// </summary>
        /// <param name="baseMR">기본 마법 저항</param>
        /// <param name="waveIndex">웨이브 번호</param>
        /// <returns>계산된 마법 저항</returns>
        public static float CalculateMR(float baseMR, int waveIndex)
        {
            // 현재는 기본값만 반환, 추후 웨이브별 공식 추가 가능
            return baseMR;
        }

        /// <summary>
        /// 전체 MonsterStat 계산
        /// </summary>
        /// <param name="data">몬스터 정적 데이터</param>
        /// <param name="waveIndex">웨이브 번호</param>
        /// <param name="bossCount">보스 등장 횟수 (보스가 아닌 경우 0)</param>
        /// <returns>계산된 MonsterStat</returns>
        public static MonsterStat CalculateMonsterStat(MonsterData data, int waveIndex, int bossCount = 0)
        {
            var stat = new MonsterStat
            {
                // HP 계산
                MaxHP = data.IsBoss 
                    ? CalculateBossMonsterHP(data.BaseHp, bossCount)
                    : CalculateNormalMonsterHP(data.BaseHp, waveIndex),

                // 방어력 계산
                Def = CalculateDefense(data.BaseDef, waveIndex),
                Mr = CalculateMR(data.BaseMR, waveIndex),

                // 이동 속도 (변화 없음)
                MoveSpeed = data.Speed,

                // 강인함 (변화 없음)
                Tenacity = data.BaseTenacity
            };

            return stat;
        }

        /// <summary>
        /// 보스 등장 횟수 계산 (웨이브 번호로부터)
        /// 매 10라운드마다 보스 등장 (10, 20, 30...)
        /// </summary>
        /// <param name="waveNumber">웨이브 번호</param>
        /// <returns>보스 등장 횟수 (보스 웨이브가 아니면 0)</returns>
        public static int CalculateBossCount(int waveNumber)
        {
            if (waveNumber % 10 == 0 && waveNumber > 0)
            {
                return waveNumber / 10;
            }
            return 0;
        }
    }
}

