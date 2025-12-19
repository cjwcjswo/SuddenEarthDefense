using System;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Common.GameLogic;

namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// 전투 계산기
    /// 기획서(System_Stats.md)에 명시된 전투 공식을 구현합니다.
    /// 공식: Final = (AD * Crit * Amp) * (100 / (100 + (Def * (1-Pen))))
    /// </summary>
    public static class CombatCalculator
    {
        /// <summary>
        /// 기본 데미지 계산
        /// </summary>
        /// <param name="unitStat">유닛 스탯</param>
        /// <param name="isSkill">스킬 공격 여부</param>
        /// <param name="skillBaseDamage">스킬 기본 데미지 (스킬이 아닌 경우 무시)</param>
        /// <param name="skillAPRatio">스킬 AP 계수 (스킬이 아닌 경우 무시)</param>
        /// <returns>기본 데미지</returns>
        public static float CalculateBaseDamage(UnitStat unitStat, bool isSkill, float skillBaseDamage = 0f, float skillAPRatio = 0f)
        {
            if (isSkill)
            {
                // 스킬 데미지: BaseSkillDmg + (AP계수 * AP%)
                return skillBaseDamage + (skillAPRatio * unitStat.AP);
            }
            else
            {
                // 평타: AD
                return unitStat.AD;
            }
        }

        /// <summary>
        /// 치명타 판정 및 적용
        /// </summary>
        /// <param name="damage">기본 데미지</param>
        /// <param name="critRate">치명타 확률 (0.0 ~ 1.0)</param>
        /// <param name="critDmg">치명타 배율 (1.5 = 150%)</param>
        /// <param name="random">랜덤 생성기</param>
        /// <returns>치명타 적용된 데미지</returns>
        public static float ApplyCrit(float damage, float critRate, float critDmg, Random random)
        {
            // 치명타 판정: Random(0, 100) < Crit Rate
            float roll = (float)random.NextDouble() * 100f;
            if (roll < critRate * 100f)
            {
                // 치명타 발동: Damage * Crit Dmg
                return damage * critDmg;
            }
            else
            {
                return damage;
            }
        }

        /// <summary>
        /// 피해 증폭 적용
        /// </summary>
        /// <param name="damage">데미지</param>
        /// <param name="dmgAmp">피해 증폭 (0.1 = 10%)</param>
        /// <returns>증폭 적용된 데미지</returns>
        public static float ApplyDamageAmplification(float damage, float dmgAmp)
        {
            // 피해 증폭: Damage * (1 + Dmg Amp%)
            return damage * (1.0f + dmgAmp);
        }

        /// <summary>
        /// 방어력 적용 (관통 포함)
        /// </summary>
        /// <param name="damage">데미지</param>
        /// <param name="defense">방어력 (0~300 수치)</param>
        /// <param name="penetration">관통율 (0.0 ~ 1.0)</param>
        /// <param name="isPhysical">물리 공격 여부 (true: DEF 사용, false: MR 사용)</param>
        /// <returns>방어력 적용된 데미지</returns>
        public static float ApplyDefense(float damage, float defense, float penetration, bool isPhysical = true)
        {
            // 관통 적용: TargetDef = Enemy.Def * (1 - Unit.Pen%)
            float effectiveDef = defense * (1.0f - penetration);
            if (effectiveDef < 0) effectiveDef = 0;

            // 감쇄 적용: FinalDamage = Damage * (100 / (100 + TargetDef))
            float mitigation = GameConstants.DefenseConstant / (GameConstants.DefenseConstant + effectiveDef);
            return damage * mitigation;
        }

        /// <summary>
        /// 최종 데미지 계산 (전체 파이프라인)
        /// 공식: Final = (AD * Crit * Amp) * (100 / (100 + (Def * (1-Pen))))
        /// </summary>
        /// <param name="attacker">공격자 유닛 스탯</param>
        /// <param name="target">대상 몬스터 스탯</param>
        /// <param name="isSkill">스킬 공격 여부</param>
        /// <param name="skillBaseDamage">스킬 기본 데미지 (스킬이 아닌 경우 무시)</param>
        /// <param name="skillAPRatio">스킬 AP 계수 (스킬이 아닌 경우 무시)</param>
        /// <param name="random">랜덤 생성기</param>
        /// <param name="isPhysical">물리 공격 여부 (true: DEF 사용, false: MR 사용)</param>
        /// <returns>최종 데미지</returns>
        public static float CalculateFinalDamage(
            UnitStat attacker,
            MonsterStat target,
            bool isSkill = false,
            float skillBaseDamage = 0f,
            float skillAPRatio = 0f,
            Random? random = null,
            bool isPhysical = true)
        {
            // 랜덤 생성기가 없으면 새로 생성
            random ??= new Random();

            // 1. 기본 데미지 계산
            float damage = CalculateBaseDamage(attacker, isSkill, skillBaseDamage, skillAPRatio);

            // 2. 치명타 판정 및 적용
            damage = ApplyCrit(damage, attacker.CritRate, attacker.CritDmg, random);

            // 3. 피해 증폭 적용
            damage = ApplyDamageAmplification(damage, attacker.DmgAmp);

            // 4. 방어력 적용 (관통 포함)
            float defense = isPhysical ? target.Def : target.Mr;
            damage = ApplyDefense(damage, defense, attacker.Penetration, isPhysical);

            return damage;
        }
    }
}

