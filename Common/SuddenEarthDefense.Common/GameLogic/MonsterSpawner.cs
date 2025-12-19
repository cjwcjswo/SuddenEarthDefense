using System;
using System.Collections.Generic;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Common.GameLogic;

namespace SuddenEarthDefense.Common.GameLogic
{
    /// <summary>
    /// 몬스터 스폰 관리자
    /// 웨이브 기반 스폰 로직 및 오버플로우 판정
    /// 서버 권한: 멀티플레이 시 서버에서만 실행
    /// System_Monster_Path.md 4.1, 4.2 섹션에 따라 구현
    /// </summary>
    public class MonsterSpawner
    {
        private Dictionary<int, MonsterData> _monsterDataMap = new Dictionary<int, MonsterData>();
        private List<MonsterInstance> _activeMonsters = new List<MonsterInstance>();
        private WaveManager _waveManager;
        private float _spawnTimer = 0f;
        private WaveData? _currentWaveData = null;
        private List<int> _pendingSpawns = new List<int>(); // 스폰 대기 중인 몬스터 ID 목록

        /// <summary>오버플로우 제한 (80마리)</summary>
        public const int OverflowLimit = 80;

        /// <summary>
        /// MonsterSpawner 생성자
        /// </summary>
        public MonsterSpawner(WaveManager waveManager)
        {
            _waveManager = waveManager ?? throw new ArgumentNullException(nameof(waveManager));
        }

        /// <summary>
        /// 몬스터 데이터 등록
        /// </summary>
        public void RegisterMonsterData(MonsterData monsterData)
        {
            if (monsterData != null)
            {
                _monsterDataMap[monsterData.Id] = monsterData;
            }
        }

        /// <summary>
        /// 몬스터 데이터 조회
        /// </summary>
        public MonsterData? GetMonsterData(int monsterId)
        {
            if (_monsterDataMap.TryGetValue(monsterId, out var data))
            {
                return data;
            }
            return null;
        }

        /// <summary>
        /// 웨이브 시작 처리
        /// </summary>
        public void StartWave(int waveNumber)
        {
            _currentWaveData = _waveManager.GetWaveData(waveNumber);
            _spawnTimer = 0f;
            _pendingSpawns.Clear();

            if (_currentWaveData != null)
            {
                // 스폰 대기 목록 생성
                for (int i = 0; i < _currentWaveData.MonsterDataIDs.Count; i++)
                {
                    int monsterId = _currentWaveData.MonsterDataIDs[i];
                    int spawnCount = i < _currentWaveData.SpawnCounts.Count ? _currentWaveData.SpawnCounts[i] : 1;

                    for (int j = 0; j < spawnCount; j++)
                    {
                        _pendingSpawns.Add(monsterId);
                    }
                }
            }
        }

        /// <summary>
        /// 스폰 업데이트
        /// </summary>
        /// <param name="deltaTime">경과 시간 (초)</param>
        /// <returns>새로 스폰된 몬스터 인스턴스 목록</returns>
        public List<MonsterInstance> Update(float deltaTime)
        {
            List<MonsterInstance> spawnedMonsters = new List<MonsterInstance>();

            if (_currentWaveData == null || _pendingSpawns.Count == 0)
            {
                return spawnedMonsters; // 스폰할 몬스터 없음
            }

            // 오버플로우 체크
            if (_activeMonsters.Count >= OverflowLimit)
            {
                // 오버플로우: 더 이상 스폰하지 않음 (게임 오버 처리 필요)
                return spawnedMonsters;
            }

            _spawnTimer += deltaTime;

            // 스폰 간격 체크
            if (_spawnTimer >= _currentWaveData.SpawnInterval && _pendingSpawns.Count > 0)
            {
                // 스폰 실행
                int monsterId = _pendingSpawns[0];
                _pendingSpawns.RemoveAt(0);

                MonsterInstance? monster = SpawnMonster(monsterId);
                if (monster != null)
                {
                    spawnedMonsters.Add(monster);
                    _activeMonsters.Add(monster);
                }

                _spawnTimer = 0f; // 타이머 리셋
            }

            return spawnedMonsters;
        }

        /// <summary>
        /// 몬스터 스폰
        /// WP 0 (7시 방향)에서 생성
        /// 웨이브별 성장 공식 적용
        /// </summary>
        private MonsterInstance? SpawnMonster(int monsterId)
        {
            MonsterData? data = GetMonsterData(monsterId);
            if (data == null)
            {
                return null;
            }

            // WP 0 좌표 가져오기
            var spawnPos = TrackUtils.GetWaypoint(0);

            // 웨이브별 성장 공식 적용
            int currentWave = _waveManager.CurrentWave;
            int bossCount = data.IsBoss ? MonsterStatCalculator.CalculateBossCount(currentWave) : 0;

            // 전체 MonsterStat 계산
            MonsterStat stats = MonsterStatCalculator.CalculateMonsterStat(data, currentWave, bossCount);

            MonsterInstance monster = new MonsterInstance
            {
                DataID = data.Id,
                CurrentHP = stats.MaxHP, // 최대 HP로 시작
                Stats = stats, // 전체 스탯 설정
                PositionX = spawnPos.x,
                PositionZ = spawnPos.z,
                CurrentWaypointIndex = 1, // WP 0에서 시작하여 WP 1로 향함
                IsBoss = data.IsBoss,
                LapCount = 0
            };

            return monster;
        }

        /// <summary>
        /// 활성 몬스터 목록 조회
        /// </summary>
        public IReadOnlyList<MonsterInstance> GetActiveMonsters()
        {
            return _activeMonsters;
        }

        /// <summary>
        /// 활성 몬스터 수 조회
        /// </summary>
        public int GetActiveMonsterCount()
        {
            return _activeMonsters.Count;
        }

        /// <summary>
        /// 오버플로우 여부 확인
        /// </summary>
        public bool IsOverflow()
        {
            return _activeMonsters.Count > OverflowLimit;
        }

        /// <summary>
        /// 몬스터 제거 (사망 또는 Despawn)
        /// </summary>
        public void RemoveMonster(MonsterInstance monster)
        {
            if (monster != null)
            {
                _activeMonsters.Remove(monster);
            }
        }

        /// <summary>
        /// 모든 활성 몬스터 제거
        /// </summary>
        public void ClearAllMonsters()
        {
            _activeMonsters.Clear();
        }

        /// <summary>
        /// 웨이브 완료 여부 확인 (스폰 대기 목록이 비어있고 스폰 타이머가 간격을 넘지 않음)
        /// </summary>
        public bool IsWaveComplete()
        {
            return _pendingSpawns.Count == 0 && _spawnTimer >= (_currentWaveData?.SpawnInterval ?? 0f);
        }
    }
}

