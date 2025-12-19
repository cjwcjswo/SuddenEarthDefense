using System;
using System.Collections.Generic;
using System.Linq;
using SuddenEarthDefense.Common.Models;

namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// 전투 매니저
    /// 서버에서 유닛의 전투 로직을 관리합니다.
    /// 타겟 탐색, 공격 처리, 데미지 계산, 마나 관리를 담당합니다.
    /// </summary>
    public class CombatManager
    {
        // 유닛별 전투 상태 관리
        private Dictionary<long, UnitCombatState> _unitStates = new Dictionary<long, UnitCombatState>();
        private Dictionary<long, float> _attackCooldowns = new Dictionary<long, float>();
        private Dictionary<long, long?> _currentTargets = new Dictionary<long, long?>();
        private Dictionary<long, float> _targetSearchTimers = new Dictionary<long, float>();
        private Dictionary<long, float> _skillAnimationTimers = new Dictionary<long, float>();

        // 설정
        private const float TargetSearchInterval = 0.1f; // 타겟 탐색 간격 (초)
        private const float SkillAnimationDuration = 1.0f; // 스킬 애니메이션 지속 시간 (초, 추후 데이터에서 가져올 수 있음)
        private Random _random = new Random();

        /// <summary>
        /// 전투 업데이트 (서버 틱마다 호출)
        /// </summary>
        /// <param name="deltaTime">델타 타임</param>
        /// <param name="fieldUnits">필드에 배치된 유닛 리스트</param>
        /// <param name="activeMonsters">활성 몬스터 리스트</param>
        /// <param name="onEvent">이벤트 발행 콜백</param>
        public void UpdateCombat(
            float deltaTime,
            IReadOnlyList<UnitInstance> fieldUnits,
            IReadOnlyList<MonsterInstance> activeMonsters,
            Action<IGameEvent> onEvent)
        {
            foreach (var unit in fieldUnits)
            {
                if (unit == null || !unit.IsOnField()) continue;

                // 전투 상태 초기화 (필요시)
                if (!_unitStates.ContainsKey(unit.InstanceID))
                {
                    InitializeUnitCombat(unit);
                }

                // 상태 머신 업데이트
                UpdateUnitStateMachine(unit, deltaTime, activeMonsters, onEvent);
            }

            // 필드에서 제거된 유닛 정리
            CleanupRemovedUnits(fieldUnits);
        }

        /// <summary>
        /// 유닛 전투 상태 초기화
        /// </summary>
        private void InitializeUnitCombat(UnitInstance unit)
        {
            _unitStates[unit.InstanceID] = UnitCombatState.IDLE;
            _attackCooldowns[unit.InstanceID] = 0f;
            _currentTargets[unit.InstanceID] = null;
            _targetSearchTimers[unit.InstanceID] = 0f;
            _skillAnimationTimers[unit.InstanceID] = 0f;
        }

        /// <summary>
        /// 유닛 상태 머신 업데이트
        /// </summary>
        private void UpdateUnitStateMachine(
            UnitInstance unit,
            float deltaTime,
            IReadOnlyList<MonsterInstance> activeMonsters,
            Action<IGameEvent> onEvent)
        {
            var state = _unitStates[unit.InstanceID];

            // 공격 쿨타임 감소
            if (_attackCooldowns[unit.InstanceID] > 0f)
            {
                _attackCooldowns[unit.InstanceID] -= deltaTime;
            }

            switch (state)
            {
                case UnitCombatState.IDLE:
                    UpdateIdleState(unit, deltaTime, activeMonsters, onEvent);
                    break;
                case UnitCombatState.ATTACK:
                    UpdateAttackState(unit, deltaTime, activeMonsters, onEvent);
                    break;
                case UnitCombatState.SKILL:
                    UpdateSkillState(unit, deltaTime, activeMonsters, onEvent);
                    break;
            }
        }

        /// <summary>
        /// IDLE 상태 업데이트
        /// </summary>
        private void UpdateIdleState(
            UnitInstance unit,
            float deltaTime,
            IReadOnlyList<MonsterInstance> activeMonsters,
            Action<IGameEvent> onEvent)
        {
            // 마나가 MAX인지 확인 → 스킬 발동
            if (unit.CanCastSkill())
            {
                TransitionToSkill(unit, activeMonsters, onEvent);
                return;
            }

            // 타겟 탐색
            _targetSearchTimers[unit.InstanceID] += deltaTime;
            if (_targetSearchTimers[unit.InstanceID] >= TargetSearchInterval)
            {
                _targetSearchTimers[unit.InstanceID] = 0f;
                var target = FindTarget(unit, activeMonsters);

                if (target != null)
                {
                    _currentTargets[unit.InstanceID] = target.InstanceID;
                    _unitStates[unit.InstanceID] = UnitCombatState.ATTACK;
                }
            }
        }

        /// <summary>
        /// ATTACK 상태 업데이트
        /// </summary>
        private void UpdateAttackState(
            UnitInstance unit,
            float deltaTime,
            IReadOnlyList<MonsterInstance> activeMonsters,
            Action<IGameEvent> onEvent)
        {
            // 타겟 유효성 체크
            var targetId = _currentTargets[unit.InstanceID];
            if (targetId == null)
            {
                TransitionToIdle(unit);
                return;
            }

            var target = activeMonsters.FirstOrDefault(m => m.InstanceID == targetId.Value);
            if (target == null || target.IsDead() || !IsTargetInRange(unit, target))
            {
                _currentTargets[unit.InstanceID] = null;
                TransitionToIdle(unit);
                return;
            }

            // 마나가 MAX인지 확인 (스킬 우선)
            if (unit.CanCastSkill())
            {
                TransitionToSkill(unit, activeMonsters, onEvent);
                return;
            }

            // 공격 쿨타임 체크
            if (_attackCooldowns[unit.InstanceID] <= 0f)
            {
                ProcessAttack(unit, target, onEvent);
            }
        }

        /// <summary>
        /// SKILL 상태 업데이트
        /// </summary>
        private void UpdateSkillState(
            UnitInstance unit,
            float deltaTime,
            IReadOnlyList<MonsterInstance> activeMonsters,
            Action<IGameEvent> onEvent)
        {
            // 스킬 애니메이션 타이머 업데이트
            _skillAnimationTimers[unit.InstanceID] += deltaTime;

            // 스킬 애니메이션 완료 시 IDLE로 전환
            if (_skillAnimationTimers[unit.InstanceID] >= SkillAnimationDuration)
            {
                _skillAnimationTimers[unit.InstanceID] = 0f;
                TransitionToIdle(unit);
            }
        }

        /// <summary>
        /// 타겟 탐색
        /// </summary>
        private MonsterInstance? FindTarget(UnitInstance unit, IReadOnlyList<MonsterInstance> activeMonsters)
        {
            if (activeMonsters == null || activeMonsters.Count == 0) return null;

            // 사거리 내 몬스터 필터링
            var monstersInRange = activeMonsters
                .Where(m => !m.IsDead() && IsTargetInRange(unit, m))
                .ToList();

            if (monstersInRange.Count == 0) return null;

            // 도착지(골인 지점)에 가장 가까운 적 선택
            var waypoints = TrackUtils.GetAllWaypoints();
            if (waypoints == null || waypoints.Length == 0) return null;

            var goalPoint = waypoints[waypoints.Length - 1]; // 마지막 웨이포인트

            MonsterInstance? closestToGoal = null;
            float minDistanceToGoal = float.MaxValue;

            foreach (var monster in monstersInRange)
            {
                float dx = goalPoint.x - monster.PositionX;
                float dz = goalPoint.z - monster.PositionZ;
                float distanceToGoal = (float)Math.Sqrt(dx * dx + dz * dz);

                if (distanceToGoal < minDistanceToGoal)
                {
                    minDistanceToGoal = distanceToGoal;
                    closestToGoal = monster;
                }
            }

            return closestToGoal;
        }

        /// <summary>
        /// 타겟이 사거리 내에 있는지 확인
        /// </summary>
        private bool IsTargetInRange(UnitInstance unit, MonsterInstance target)
        {
            if (unit == null || target == null) return false;

            // 유닛의 GridIndex를 월드 위치로 변환
            var (row, col) = RectGridUtils.GetRowCol(unit.GridIndex);
            if (row < 0 || col < 0) return false;

            var (unitX, unitZ) = RectGridUtils.GetWorldPosition(row, col);
            var unitPos = (unitX, unitZ);
            var targetPos = (target.PositionX, target.PositionZ);

            // 사거리 체크 (Range는 그리드 단위)
            return RectGridUtils.IsInAttackRange(unitPos, targetPos, (int)unit.Stats.Range);
        }

        /// <summary>
        /// 공격 처리
        /// </summary>
        private void ProcessAttack(UnitInstance unit, MonsterInstance target, Action<IGameEvent> onEvent)
        {
            if (unit == null || target == null) return;

            // 데미지 계산
            var random = new Random();
            float damage = CombatCalculator.CalculateFinalDamage(
                unit.Stats,
                target.Stats,
                isSkill: false,
                skillBaseDamage: 0f,
                skillAPRatio: 0f,
                random: random,
                isPhysical: true
            );

            // 치명타 여부 확인
            // CombatCalculator에서 치명타가 적용되었는지 확인하기 위해
            // 기본 데미지와 최종 데미지를 비교
            float baseDamage = CombatCalculator.CalculateBaseDamage(unit.Stats, false, 0f, 0f);
            float damageWithCrit = CombatCalculator.ApplyCrit(baseDamage, unit.Stats.CritRate, unit.Stats.CritDmg, random);
            bool isCritical = damageWithCrit > baseDamage * 1.01f; // 1% 오차 고려

            // 데미지 적용
            target.TakeDamage(damage);

            // 마나 충전
            unit.ChargeMana(GameConstants.MPPerAttack);

            // 공격 쿨타임 설정
            float attackSpeed = unit.Stats.AS;
            if (attackSpeed > 0)
            {
                _attackCooldowns[unit.InstanceID] = 1f / attackSpeed;
            }
            else
            {
                _attackCooldowns[unit.InstanceID] = 1f; // 기본값
            }

            // 이벤트 발행
            var attackEvent = new UnitAttackEvent
            {
                UnitInstanceId = unit.InstanceID,
                TargetMonsterId = target.InstanceID,
                Damage = damage,
                IsCritical = isCritical,
                IsSkill = false
            };
            onEvent?.Invoke(attackEvent);

            var damageEvent = new MonsterDamageEvent
            {
                MonsterInstanceId = target.InstanceID,
                Damage = damage,
                RemainingHP = target.CurrentHP
            };
            onEvent?.Invoke(damageEvent);

            var manaEvent = new UnitManaUpdateEvent
            {
                UnitInstanceId = unit.InstanceID,
                CurrentMana = (int)unit.CurrentMP,
                MaxMana = (int)unit.Stats.MaxMP
            };
            onEvent?.Invoke(manaEvent);
        }

        /// <summary>
        /// 스킬 처리
        /// </summary>
        private void ProcessSkill(UnitInstance unit, MonsterInstance? target, Action<IGameEvent> onEvent)
        {
            if (unit == null) return;

            // 마나 소모
            unit.ConsumeMana();

            // 스킬 데미지 계산 (TODO: 스킬 데이터에서 정보 가져오기)
            float skillBaseDamage = unit.Stats.AD * 2f; // 예시: AD의 200%
            float skillAPRatio = 2f; // 예시: AP 계수 200%

            if (target != null && !target.IsDead())
            {
                var random = new Random();
                
                // 치명타 여부를 먼저 확인하기 위해 기본 스킬 데미지 계산
                float baseSkillDamage = CombatCalculator.CalculateBaseDamage(unit.Stats, true, skillBaseDamage, skillAPRatio);
                float damageWithCrit = CombatCalculator.ApplyCrit(baseSkillDamage, unit.Stats.CritRate, unit.Stats.CritDmg, random);
                bool isCritical = damageWithCrit > baseSkillDamage * 1.01f; // 1% 오차 고려
                
                // 최종 데미지 계산
                float damage = CombatCalculator.CalculateFinalDamage(
                    unit.Stats,
                    target.Stats,
                    isSkill: true,
                    skillBaseDamage: skillBaseDamage,
                    skillAPRatio: skillAPRatio,
                    random: random,
                    isPhysical: true
                );

                // 데미지 적용
                target.TakeDamage(damage);

                // 이벤트 발행
                var attackEvent = new UnitAttackEvent
                {
                    UnitInstanceId = unit.InstanceID,
                    TargetMonsterId = target.InstanceID,
                    Damage = damage,
                    IsCritical = isCritical,
                    IsSkill = true
                };
                onEvent?.Invoke(attackEvent);

                var damageEvent = new MonsterDamageEvent
                {
                    MonsterInstanceId = target.InstanceID,
                    Damage = damage,
                    RemainingHP = target.CurrentHP
                };
                onEvent?.Invoke(damageEvent);
            }

            // 마나 업데이트 이벤트
            var manaEvent = new UnitManaUpdateEvent
            {
                UnitInstanceId = unit.InstanceID,
                CurrentMana = (int)unit.CurrentMP,
                MaxMana = (int)unit.Stats.MaxMP
            };
            onEvent?.Invoke(manaEvent);
        }

        /// <summary>
        /// IDLE 상태로 전환
        /// </summary>
        private void TransitionToIdle(UnitInstance unit)
        {
            _unitStates[unit.InstanceID] = UnitCombatState.IDLE;
            _currentTargets[unit.InstanceID] = null;
        }

        /// <summary>
        /// SKILL 상태로 전환
        /// </summary>
        private void TransitionToSkill(
            UnitInstance unit,
            IReadOnlyList<MonsterInstance> activeMonsters,
            Action<IGameEvent> onEvent)
        {
            _unitStates[unit.InstanceID] = UnitCombatState.SKILL;
            _skillAnimationTimers[unit.InstanceID] = 0f;

            // 현재 타겟이 있으면 스킬 사용, 없으면 타겟 탐색
            var targetId = _currentTargets[unit.InstanceID];
            MonsterInstance? target = null;
            if (targetId != null)
            {
                target = activeMonsters.FirstOrDefault(m => m.InstanceID == targetId.Value);
            }

            // 타겟이 없거나 사망했으면 새로 탐색
            if (target == null || target.IsDead())
            {
                target = FindTarget(unit, activeMonsters);
                if (target != null)
                {
                    _currentTargets[unit.InstanceID] = target.InstanceID;
                }
            }

            // 스킬 처리
            ProcessSkill(unit, target, onEvent);
        }

        /// <summary>
        /// 필드에서 제거된 유닛 정리
        /// </summary>
        private void CleanupRemovedUnits(IReadOnlyList<UnitInstance> fieldUnits)
        {
            var fieldUnitIds = new HashSet<long>(fieldUnits.Select(u => u.InstanceID));

            var toRemove = _unitStates.Keys.Where(id => !fieldUnitIds.Contains(id)).ToList();
            foreach (var id in toRemove)
            {
                _unitStates.Remove(id);
                _attackCooldowns.Remove(id);
                _currentTargets.Remove(id);
                _targetSearchTimers.Remove(id);
                _skillAnimationTimers.Remove(id);
            }
        }

        /// <summary>
        /// 유닛 전투 상태 초기화 (외부에서 호출 가능)
        /// 예: 유닛 배치 시 마나 초기화
        /// </summary>
        public void InitializeUnit(UnitInstance unit)
        {
            if (unit == null) return;

            InitializeUnitCombat(unit);
            unit.CurrentMP = GameConstants.StartingMP; // 마나 초기화
        }
    }
}

