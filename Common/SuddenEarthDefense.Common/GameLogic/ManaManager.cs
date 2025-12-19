using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// 마나 관리자
    /// 마나 충전 로직을 중앙에서 관리합니다.
    /// </summary>
    public static class ManaManager
    {
        /// <summary>
        /// 유닛 공격 시 마나 충전
        /// 공격 1회당 고정 10 MP를 회복합니다.
        /// </summary>
        /// <param name="unit">공격한 유닛</param>
        public static void OnUnitAttack(UnitInstance unit)
        {
            if (unit == null) return;

            // 공격당 고정 10 MP 충전
            unit.ChargeMana(GameConstants.MPPerAttack);
        }

        /// <summary>
        /// 유닛이 스킬을 사용할 수 있는지 확인
        /// </summary>
        /// <param name="unit">유닛</param>
        /// <returns>스킬 사용 가능 여부</returns>
        public static bool CanCastSkill(UnitInstance unit)
        {
            if (unit == null) return false;
            return unit.CanCastSkill();
        }

        /// <summary>
        /// 유닛이 스킬을 사용했을 때 마나 소모 처리
        /// </summary>
        /// <param name="unit">스킬을 사용한 유닛</param>
        public static void OnSkillCast(UnitInstance unit)
        {
            if (unit == null) return;
            unit.ConsumeMana();
        }
    }
}

