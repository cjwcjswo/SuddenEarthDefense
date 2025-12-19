namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// 게임 전역 상수 관리 클래스
    /// 하드코딩된 상수들을 중앙에서 관리하여 밸런싱과 유지보수를 용이하게 합니다.
    /// </summary>
    public static class GameConstants
    {
        #region 마나 시스템 상수

        /// <summary>
        /// 공격 1회당 충전되는 마나량
        /// </summary>
        public const float MPPerAttack = 10.0f;

        /// <summary>
        /// 유닛 배치/라운드 시작 시 초기 마나
        /// </summary>
        public const float StartingMP = 0.0f;

        #endregion

        #region 등급별 성장 계수

        /// <summary>
        /// 등급별 스탯 승수 배열 (1성, 2성, 3성)
        /// 공식: BaseStat * StarMultipliers[StarLevel - 1]
        /// </summary>
        public static readonly float[] StarMultipliers = { 1.0f, 1.8f, 3.24f };

        /// <summary>
        /// 등급별 계수 (1.8배)
        /// </summary>
        public const double StarMultiplier = 1.8;

        #endregion

        #region 전투 공식 상수

        /// <summary>
        /// 방어력 감쇄 공식의 상수
        /// 공식: FinalDamage = Damage * (DefenseConstant / (DefenseConstant + EffectiveDef))
        /// </summary>
        public const float DefenseConstant = 100.0f;

        /// <summary>
        /// 기본 치명타 배율
        /// </summary>
        public const float CritBaseDamage = 1.5f;

        #endregion

        #region 공격 속도 상한

        /// <summary>
        /// 최대 공격 속도 상한 (초당 공격 횟수)
        /// </summary>
        public const float MaxAttackSpeedCap = 2.5f;

        #endregion
    }
}

