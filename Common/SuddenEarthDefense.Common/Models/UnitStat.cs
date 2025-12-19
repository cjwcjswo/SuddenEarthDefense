using System;
using SuddenEarthDefense.Common.GameLogic;

namespace SuddenEarthDefense.Common.Models
{
    /// <summary>
    /// 유닛 스탯 구조체
    /// 유닛의 모든 공격 관련 스탯을 포함합니다.
    /// </summary>
    [Serializable]
    public struct UnitStat
    {
        #region 공격 스탯

        /// <summary>공격력 (Attack Damage)</summary>
        public float AD;

        /// <summary>주문력 (Ability Power, 1.0 = 100%)</summary>
        public float AP;

        /// <summary>공격 속도 (초당 공격 횟수, Attacks Per Second)</summary>
        public float AS;

        /// <summary>사거리 (그리드 단위)</summary>
        public float Range;

        #endregion

        #region 치명타 및 증폭

        /// <summary>치명타 확률 (0.25 = 25%)</summary>
        public float CritRate;

        /// <summary>치명타 배율 (1.5 = 150%)</summary>
        public float CritDmg;

        /// <summary>피해 증폭 (0.1 = 10%)</summary>
        public float DmgAmp;

        /// <summary>방어 관통 (0.3 = 30%)</summary>
        public float Penetration;

        #endregion

        #region 마나

        /// <summary>최대 마나</summary>
        public float MaxMP;

        #endregion

        /// <summary>
        /// UnitData와 등급으로부터 UnitStat 생성
        /// </summary>
        public static UnitStat CreateFromUnitData(UnitData data, int starLevel)
        {
            var stat = new UnitStat
            {
                // 등급별 성장 스탯 (AD는 등급에 따라 증가)
                AD = UnitStatCalculator.CalculateFinalStat(data.BaseAd, starLevel),
                
                // 등급별 변화 없는 스탯들
                AP = UnitStatCalculator.CalculateAP(data.BaseAP, starLevel),
                AS = data.AttackSpeed,
                Range = data.AttackRange,
                CritRate = data.BaseCritRate,
                CritDmg = data.BaseCritDmg,
                DmgAmp = data.BaseDmgAmp,
                Penetration = data.BasePenetration,
                MaxMP = UnitStatCalculator.CalculateMaxMP(data.BaseMaxMP, starLevel)
            };

            return stat;
        }

        /// <summary>
        /// 스탯 합산 연산자 (아이템 등 확장용)
        /// </summary>
        public static UnitStat operator +(UnitStat a, UnitStat b)
        {
            return new UnitStat
            {
                AD = a.AD + b.AD,
                AP = a.AP + b.AP,
                AS = a.AS + b.AS,
                Range = a.Range + b.Range,
                CritRate = a.CritRate + b.CritRate,
                CritDmg = a.CritDmg + b.CritDmg,
                DmgAmp = a.DmgAmp + b.DmgAmp,
                Penetration = a.Penetration + b.Penetration,
                MaxMP = a.MaxMP + b.MaxMP
            };
        }

        /// <summary>
        /// 빈 스탯 반환 (아이템 보너스 초기화용)
        /// </summary>
        public static UnitStat Zero => new UnitStat();
    }
}

