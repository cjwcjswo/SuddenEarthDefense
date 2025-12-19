using System;
using SuddenEarthDefense.Common.GameLogic;

namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// 몬스터 스탯 구조체
    /// 몬스터의 모든 방어 및 이동 관련 스탯을 포함합니다.
    /// </summary>
    [Serializable]
    public struct MonsterStat
    {
        /// <summary>최대 체력</summary>
        public float MaxHP;

        /// <summary>물리 방어력 (0~300)</summary>
        public float Def;

        /// <summary>마법 저항력 (0~300)</summary>
        public float Mr;

        /// <summary>이동 속도 (초당 그리드 단위)</summary>
        public float MoveSpeed;

        /// <summary>강인함 (0.0 ~ 1.0, CC 지속 시간 감소율)</summary>
        public float Tenacity;

        /// <summary>
        /// 물리 방어력 감쇄율 계산
        /// 공식: 100 / (100 + EffectiveDef)
        /// </summary>
        /// <param name="penetration">관통율 (0.0 ~ 1.0)</param>
        /// <returns>최종 데미지 비율 (0.0 ~ 1.0)</returns>
        public float CalcMitigation(float penetration = 0f)
        {
            float effectiveDef = Def * (1.0f - penetration);
            if (effectiveDef < 0) effectiveDef = 0;
            return GameConstants.DefenseConstant / (GameConstants.DefenseConstant + effectiveDef);
        }

        /// <summary>
        /// 마법 저항 감쇄율 계산
        /// 공식: 100 / (100 + EffectiveMR)
        /// </summary>
        /// <param name="penetration">관통율 (0.0 ~ 1.0)</param>
        /// <returns>최종 데미지 비율 (0.0 ~ 1.0)</returns>
        public float CalcMagicMitigation(float penetration = 0f)
        {
            float effectiveMR = Mr * (1.0f - penetration);
            if (effectiveMR < 0) effectiveMR = 0;
            return GameConstants.DefenseConstant / (GameConstants.DefenseConstant + effectiveMR);
        }
    }
}

