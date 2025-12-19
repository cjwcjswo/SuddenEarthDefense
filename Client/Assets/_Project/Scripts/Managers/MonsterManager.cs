using UnityEngine;
using System.Collections.Generic;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Common.GameLogic;
using SuddenEarthDefense.Core;
using SuddenEarthDefense.Game;

namespace SuddenEarthDefense.Managers
{
    /// <summary>
    /// 몬스터 시각화 통합 관리자
    /// FieldManager 패턴을 참고하여 구현
    /// </summary>
    public class MonsterManager : MonoBehaviour
    {
        [Header("Monster Visualization")]
        [SerializeField] private GameObject _monsterPrefab; // 몬스터 프리팹
        [SerializeField] private Transform _monsterContainer; // 몬스터 부모 Transform
        [SerializeField] private float _monsterYOffset = 0.5f; // 몬스터 Y 오프셋

        private Dictionary<long, GameObject> _monsterVisuals = new Dictionary<long, GameObject>();

        private void Awake()
        {
            // Prefab 검증
            if (_monsterPrefab != null)
            {
                if (_monsterPrefab.GetComponent<MonsterView>() == null)
                {
                    Debug.LogError($"[MonsterManager] MonsterPrefab에 MonsterView 컴포넌트가 없습니다! " +
                                  $"Prefab: {_monsterPrefab.name}. Prefab에 MonsterView 컴포넌트를 추가하세요.");
                }
                
                if (_monsterPrefab.GetComponent<MonsterMovementView>() == null)
                {
                    Debug.LogError($"[MonsterManager] MonsterPrefab에 MonsterMovementView 컴포넌트가 없습니다! " +
                                  $"Prefab: {_monsterPrefab.name}. Prefab에 MonsterMovementView 컴포넌트를 추가하세요.");
                }
            }
        }

        private void Start()
        {
            // GameManager에서 MonsterSpawner 업데이트를 구독
            // TODO: GameManager에 이벤트 추가 필요
        }

        /// <summary>
        /// 모든 몬스터 시각화 업데이트
        /// </summary>
        public void UpdateAllVisuals()
        {
            if (GameManager.Instance == null) return;

            // TODO: GameManager에서 MonsterSpawner 접근
            // var spawner = GameManager.Instance.MonsterSpawner;
            // if (spawner == null) return;

            // 임시로 직접 접근 (나중에 GameManager 통합 후 수정)
            // var activeMonsters = spawner.GetActiveMonsters();
            // foreach (var monster in activeMonsters)
            // {
            //     UpdateOrCreateMonsterVisual(monster);
            // }
        }

        /// <summary>
        /// 몬스터 시각화 생성 또는 업데이트
        /// </summary>
        public void UpdateOrCreateMonsterVisual(MonsterInstance monster)
        {
            if (monster == null) return;

            GameObject visual;
            MonsterView monsterView;
            MonsterMovementView movementView;

            if (!_monsterVisuals.TryGetValue(monster.InstanceID, out visual))
            {
                // 새 몬스터 시각화 생성
                if (_monsterPrefab != null)
                {
                    visual = Instantiate(_monsterPrefab, _monsterContainer != null ? _monsterContainer : transform);
                    visual.name = $"Monster_{monster.InstanceID}";
                    _monsterVisuals[monster.InstanceID] = visual;

                    // MonsterView 컴포넌트 가져오기 (Prefab에 미리 할당되어 있어야 함)
                    monsterView = visual.GetComponent<MonsterView>();
                    if (monsterView == null)
                    {
                        Debug.LogError($"[MonsterManager] MonsterPrefab에 MonsterView 컴포넌트가 없습니다! " +
                                      $"InstanceID: {monster.InstanceID}, Prefab: {_monsterPrefab.name}. " +
                                      $"Prefab에 MonsterView 컴포넌트를 추가하고 설정하세요.");
                        return;
                    }
                    monsterView.Initialize(monster);

                    // MonsterMovementView 컴포넌트 가져오기 (Prefab에 미리 할당되어 있어야 함)
                    movementView = visual.GetComponent<MonsterMovementView>();
                    if (movementView == null)
                    {
                        Debug.LogError($"[MonsterManager] MonsterPrefab에 MonsterMovementView 컴포넌트가 없습니다! " +
                                      $"InstanceID: {monster.InstanceID}, Prefab: {_monsterPrefab.name}. " +
                                      $"Prefab에 MonsterMovementView 컴포넌트를 추가하세요.");
                        return;
                    }
                    movementView.Initialize(monster, isSinglePlayer: true); // TODO: 싱글/멀티 모드 분기
                }
                else
                {
                    return;
                }
            }
            else
            {
                // 기존 몬스터 시각화 업데이트
                monsterView = visual.GetComponent<MonsterView>();
                if (monsterView != null)
                {
                    monsterView.UpdateVisuals();
                }

                movementView = visual.GetComponent<MonsterMovementView>();
                // MonsterMovementView는 Update()에서 자동으로 처리
            }

            // 위치 업데이트 (Y 오프셋 적용)
            var pos = monster.GetPosition();
            Vector3 worldPos = new Vector3(pos.x, _monsterYOffset, pos.z);
            visual.transform.position = worldPos;
        }

        /// <summary>
        /// 몬스터 시각화 제거
        /// </summary>
        public void RemoveMonsterVisual(long instanceId)
        {
            if (_monsterVisuals.TryGetValue(instanceId, out var visual))
            {
                Destroy(visual);
                _monsterVisuals.Remove(instanceId);
            }
        }

        /// <summary>
        /// 모든 몬스터 시각화 제거
        /// </summary>
        public void ClearAllMonsterVisuals()
        {
            foreach (var visual in _monsterVisuals.Values)
            {
                if (visual != null)
                {
                    Destroy(visual);
                }
            }
            _monsterVisuals.Clear();
        }

        /// <summary>
        /// 몬스터 위치 업데이트 (서버 동기화 이벤트 처리용)
        /// </summary>
        public void UpdateMonsterPosition(long instanceId, float x, float z, int waypointIndex)
        {
            if (_monsterVisuals.TryGetValue(instanceId, out var visual))
            {
                var movementView = visual.GetComponent<Game.MonsterMovementView>();
                if (movementView != null)
                {
                    movementView.UpdateServerPosition(x, z, waypointIndex);
                }
            }
        }

        /// <summary>
        /// 활성 몬스터 목록과 동기화하여 오래된 시각화 제거
        /// </summary>
        public void SyncWithActiveMonsters(IReadOnlyList<MonsterInstance> activeMonsters)
        {
            HashSet<long> activeInstanceIds = new HashSet<long>();
            foreach (var monster in activeMonsters)
            {
                activeInstanceIds.Add(monster.InstanceID);
                UpdateOrCreateMonsterVisual(monster);
            }

            // 활성 목록에 없는 몬스터 시각화 제거
            List<long> toRemove = new List<long>();
            foreach (var id in _monsterVisuals.Keys)
            {
                if (!activeInstanceIds.Contains(id))
                {
                    toRemove.Add(id);
                }
            }

            foreach (var id in toRemove)
            {
                RemoveMonsterVisual(id);
            }
        }

        /// <summary>
        /// 몬스터 인스턴스 ID로 MonsterInstance 조회
        /// </summary>
        /// <param name="instanceId">몬스터 인스턴스 ID</param>
        /// <returns>MonsterInstance 또는 null</returns>
        public MonsterInstance? GetMonster(long instanceId)
        {
            if (_monsterVisuals.TryGetValue(instanceId, out var visual))
            {
                var monsterView = visual.GetComponent<Game.MonsterView>();
                if (monsterView != null)
                {
                    return monsterView.GetMonsterInstance();
                }
            }
            return null;
        }
    }
}

