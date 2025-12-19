using UnityEngine;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Managers;

namespace SuddenEarthDefense.Core
{
    /// <summary>
    /// 몬스터 관련 이벤트 핸들러
    /// MonsterSpawnEvent, MonsterSyncEvent, MonsterRemoveEvent 처리
    /// </summary>
    public class MonsterEventHandler
    {
        private MonsterManager _monsterManager;

        public MonsterEventHandler(MonsterManager monsterManager)
        {
            _monsterManager = monsterManager;
        }

        /// <summary>
        /// MonsterSpawnEvent 처리
        /// </summary>
        public void HandleMonsterSpawn(MonsterSpawnEvent evt)
        {
            if (evt.Monster == null || _monsterManager == null) return;

            Debug.Log($"[MonsterEventHandler] MonsterSpawn: Monster {evt.Monster.InstanceID} spawned at ({evt.Monster.PositionX}, {evt.Monster.PositionZ})");
            
            // 몬스터 시각화 생성
            _monsterManager.UpdateOrCreateMonsterVisual(evt.Monster);
        }

        /// <summary>
        /// MonsterSyncEvent 처리
        /// </summary>
        public void HandleMonsterSync(MonsterSyncEvent evt)
        {
            if (_monsterManager == null) return;

            // 몬스터 위치 동기화
            _monsterManager.UpdateMonsterPosition(evt.MonsterInstanceId, evt.PositionX, evt.PositionZ, evt.WaypointIndex);
        }

        /// <summary>
        /// MonsterRemoveEvent 처리
        /// </summary>
        public void HandleMonsterRemove(MonsterRemoveEvent evt)
        {
            if (_monsterManager == null) return;

            Debug.Log($"[MonsterEventHandler] MonsterRemove: Monster {evt.MonsterInstanceId} removed");
            
            // 몬스터 시각화 제거
            _monsterManager.RemoveMonsterVisual(evt.MonsterInstanceId);
        }

        /// <summary>
        /// MonsterDeathEvent 처리
        /// </summary>
        public void HandleMonsterDeath(MonsterDeathEvent evt)
        {
            if (_monsterManager == null) return;

            Debug.Log($"[MonsterEventHandler] MonsterDeath: Monster {evt.MonsterInstanceId} died, Gold Reward: {evt.GoldReward}, IsBoss: {evt.IsBoss}");
            
            // 몬스터 시각화 제거 (사망 연출은 MonsterView에서 처리)
            _monsterManager.RemoveMonsterVisual(evt.MonsterInstanceId);
        }
    }
}

