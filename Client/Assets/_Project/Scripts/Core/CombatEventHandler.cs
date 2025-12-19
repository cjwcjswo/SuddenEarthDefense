using UnityEngine;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Game;

namespace SuddenEarthDefense.Core
{
    /// <summary>
    /// 전투 이벤트 핸들러
    /// 서버에서 발행된 전투 관련 이벤트를 처리합니다.
    /// </summary>
    public class CombatEventHandler
    {
        /// <summary>
        /// 유닛 공격 이벤트 처리
        /// </summary>
        public void HandleUnitAttack(UnitAttackEvent evt)
        {
            if (evt == null) return;

            // UnitCombatController 찾기
            var unitView = FindUnitView(evt.UnitInstanceId);
            if (unitView == null)
            {
                Debug.LogWarning($"[CombatEventHandler] UnitView not found for UnitInstanceId: {evt.UnitInstanceId}");
                return;
            }

            var combatController = unitView.GetComponent<UnitCombatController>();
            if (combatController == null)
            {
                Debug.LogWarning($"[CombatEventHandler] UnitCombatController not found for UnitInstanceId: {evt.UnitInstanceId}");
                return;
            }

            // 애니메이션 재생
            var visualController = unitView.GetComponent<UnitVisualController>();
            if (visualController != null)
            {
                if (evt.IsSkill)
                {
                    visualController.PlayAnim(UnitState.Skill);
                }
                else
                {
                    visualController.PlayAnim(UnitState.Attack);
                }
            }

            // 타겟 몬스터 찾기 (시각화용)
            var monsterManager = Object.FindFirstObjectByType<Managers.MonsterManager>();
            if (monsterManager != null)
            {
                var targetMonster = monsterManager.GetMonster(evt.TargetMonsterId);
                if (targetMonster != null && combatController != null)
                {
                    // 타겟 방향으로 회전
                    combatController.LookAtTargetPosition(
                        new Vector3(targetMonster.PositionX, 0, targetMonster.PositionZ)
                    );

                    // 투사체 발사 (원거리 공격인 경우)
                    if (!evt.IsSkill) // 평타만 투사체 발사 (스킬은 별도 처리)
                    {
                        combatController.SpawnProjectile(
                            new Vector3(targetMonster.PositionX, 0, targetMonster.PositionZ)
                        );
                    }
                }
            }
        }

        /// <summary>
        /// 몬스터 데미지 이벤트 처리
        /// </summary>
        public void HandleMonsterDamage(MonsterDamageEvent evt)
        {
            if (evt == null) return;

            // TODO: 데미지 숫자 표시 (UI)
            // TODO: 몬스터 HP 바 업데이트
            Debug.Log($"[CombatEventHandler] Monster {evt.MonsterInstanceId} took {evt.Damage} damage. Remaining HP: {evt.RemainingHP}");
        }

        /// <summary>
        /// 유닛 마나 업데이트 이벤트 처리
        /// </summary>
        public void HandleUnitManaUpdate(UnitManaUpdateEvent evt)
        {
            if (evt == null) return;

            // TODO: 유닛 마나 바 업데이트 (UI)
            Debug.Log($"[CombatEventHandler] Unit {evt.UnitInstanceId} mana: {evt.CurrentMana}/{evt.MaxMana}");
        }

        /// <summary>
        /// UnitView 찾기
        /// </summary>
        private UnitView? FindUnitView(long unitInstanceId)
        {
            var fieldManager = Object.FindFirstObjectByType<FieldManager>();
            if (fieldManager == null) return null;

            // FieldManager에서 유닛 찾기
            var allUnits = Object.FindObjectsByType<UnitView>(FindObjectsSortMode.None);
            foreach (var unitView in allUnits)
            {
                // UnitView의 InstanceID 프로퍼티 사용
                if (unitView.InstanceID == unitInstanceId)
                {
                    return unitView;
                }
            }

            return null;
        }
    }
}

