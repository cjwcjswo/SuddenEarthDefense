#nullable enable
using UnityEngine;
using System;
using System.Collections.Generic;
using SuddenEarthDefense.Common.Interfaces;
using SuddenEarthDefense.Common.Models;
using SuddenEarthDefense.Common.GameLogic;

namespace SuddenEarthDefense.Server
{
    /// <summary>
    /// 서버 시뮬레이터
    /// 싱글 모드용 가짜 서버로, 모든 게임 로직을 실행하고 이벤트를 발행
    /// IGameServer 인터페이스를 구현하여 나중에 실제 서버로 교체 가능
    /// </summary>
    public class ServerSimulator : MonoBehaviour, IGameServer
    {
        [Header("Server Settings")]
        [SerializeField] private float _tickRate = 0.1f; // 서버 틱 주기 (0.1초 = 100ms)

        // Data Tables
        private UnitDataTable _unitDataTable = null!;
        private LevelDataTable _levelDataTable = null!;
        private MonsterDataTable _monsterDataTable = null!;
        private WaveDataTable _waveDataTable = null!;

        // Shared Logic Managers
        private GridSystem _gridSystem = null!;
        private InventoryManager _inventoryManager = null!;
        private BenchManager _benchManager = null!;
        private MergeManager _mergeManager = null!;
        private SellManager _sellManager = null!;
        private ShopManager _shopManager = null!;
        private UnitPoolManager _unitPoolManager = null!;
        private ShopProbabilityTable _shopProbabilityTable = null!;
        private PlayerLevel _playerLevel = null!;
        private WaveManager _waveManager = null!;
        private MonsterSpawner _monsterSpawner = null!;
        private MonsterDeathManager _monsterDeathManager = null!;
        private CombatManager _combatManager = null!;

        // Game State
        private int _gold = 10;
        private Dictionary<int, MonsterData> _monsterDataMap = new Dictionary<int, MonsterData>();

        // 서버 틱 시스템
        private float _tickTimer = 0f;

        // IGameServer 구현
        public event Action<IGameEvent> OnGameEvent;

        private void Awake()
        {
            Initialize();
        }

        private void Initialize()
        {
            // Shared Logic 매니저 초기화
            _gridSystem = new GridSystem();
            _inventoryManager = new InventoryManager();
            _benchManager = new BenchManager();
            _mergeManager = new MergeManager();
            _sellManager = new SellManager();
            _shopManager = new ShopManager();
            _unitPoolManager = new UnitPoolManager();
            _waveManager = new WaveManager();
            _monsterSpawner = new MonsterSpawner(_waveManager);
            _monsterDeathManager = new MonsterDeathManager();
            _combatManager = new CombatManager();

            // 이벤트 구독
            _mergeManager.OnUnitUpgrade += OnUnitUpgrade;

            Debug.Log("[ServerSimulator] Initialized");
        }

        private void Update()
        {
            // 서버 틱 시스템: 0.1초마다 로직 실행
            _tickTimer += Time.deltaTime;
            if (_tickTimer >= _tickRate)
            {
                _tickTimer -= _tickRate;
                ServerTick(_tickRate);
            }
        }

        /// <summary>
        /// 서버 틱 실행
        /// </summary>
        private void ServerTick(float deltaTime)
        {
            // 1. 웨이브 진행 처리
            UpdateWaveProgress(deltaTime);

            // 2. 몬스터 이동 계산
            UpdateMonsterMovement(deltaTime);

            // 3. 몬스터 스폰 처리
            UpdateMonsterSpawn(deltaTime);

            // 4. 전투 로직 처리
            UpdateCombat(deltaTime);
        }

        /// <summary>
        /// 몬스터 이동 업데이트
        /// </summary>
        private void UpdateMonsterMovement(float deltaTime)
        {
            var activeMonsters = _monsterSpawner.GetActiveMonsters();
            var waypoints = TrackUtils.GetAllWaypoints();

            // 리스트를 복사하여 순회 (원본 리스트 수정 가능)
            var monstersCopy = new List<MonsterInstance>(activeMonsters);

            foreach (var monster in monstersCopy)
            {
                // 몬스터 사망 체크
                if (monster.IsDead())
                {
                    ProcessMonsterDeath(monster);
                    continue;
                }

                // 몬스터 스탯에서 속도 가져오기
                float speed = monster.Stats.MoveSpeed;
                if (speed <= 0)
                {
                    speed = 3.0f; // 기본 속도 (스탯이 초기화되지 않은 경우)
                }

                bool waypointReached = MonsterMovement.Update(monster, deltaTime, waypoints, speed);

                // 서버 틱마다 동기화 이벤트 발행
                var syncEvent = new MonsterSyncEvent
                {
                    MonsterInstanceId = monster.InstanceID,
                    PositionX = monster.PositionX,
                    PositionZ = monster.PositionZ,
                    WaypointIndex = monster.CurrentWaypointIndex
                };
                OnGameEvent?.Invoke(syncEvent);

                // 보스 몬스터 1바퀴 완주 처리
                if (waypointReached && monster.IsBoss && monster.LapCount >= 1)
                {
                    _monsterSpawner.RemoveMonster(monster);
                    var removeEvent = new MonsterRemoveEvent { MonsterInstanceId = monster.InstanceID };
                    OnGameEvent?.Invoke(removeEvent);
                }
            }
        }

        /// <summary>
        /// 몬스터 사망 처리
        /// </summary>
        private void ProcessMonsterDeath(MonsterInstance monster)
        {
            if (monster == null) return;

            // MonsterData 조회
            if (!_monsterDataMap.TryGetValue(monster.DataID, out var monsterData))
            {
                // 데이터 없으면 기본 처리
                _monsterSpawner.RemoveMonster(monster);
                var monsterRemoveEvent = new MonsterRemoveEvent { MonsterInstanceId = monster.InstanceID };
                OnGameEvent?.Invoke(monsterRemoveEvent);
                return;
            }

            // 골드 보상 지급
            int goldReward = _monsterDeathManager.ProcessMonsterDeath(monster, monsterData, _monsterSpawner);
            if (goldReward > 0)
            {
                _gold += goldReward;

                // 골드 업데이트 이벤트 발행
                var playerEvent = new PlayerStateUpdateEvent
                {
                    Gold = _gold,
                    Level = _playerLevel?.Level ?? 1,
                    Experience = _playerLevel?.Experience ?? 0
                };
                OnGameEvent?.Invoke(playerEvent);
            }

            // 몬스터 사망 이벤트 발행
            var deathEvent = new MonsterDeathEvent
            {
                MonsterInstanceId = monster.InstanceID,
                GoldReward = goldReward,
                IsBoss = monster.IsBoss
            };
            OnGameEvent?.Invoke(deathEvent);

            // 몬스터 제거 이벤트 발행
            var finalRemoveEvent = new MonsterRemoveEvent { MonsterInstanceId = monster.InstanceID };
            OnGameEvent?.Invoke(finalRemoveEvent);
        }

        /// <summary>
        /// 웨이브 진행 업데이트
        /// </summary>
        private void UpdateWaveProgress(float deltaTime)
        {
            // 웨이브 준비 시간 업데이트
            if (_waveManager.IsWavePreparation)
            {
                _waveManager.UpdateWavePreparation(deltaTime);
                
                // 준비 시간 완료 시 웨이브 시작
                if (_waveManager.IsWavePreparationComplete())
                {
                    _waveManager.StartNextWave();
                    int currentWave = _waveManager.CurrentWave;
                    _monsterSpawner.StartWave(currentWave);
                    
                    var waveStartEvent = new WaveStartEvent { WaveNumber = currentWave };
                    OnGameEvent?.Invoke(waveStartEvent);
                }
            }
            else if (_waveManager.IsWaveActive)
            {
                // 웨이브 타이머 업데이트
                _waveManager.UpdateWaveTimer(deltaTime);
                
                // 웨이브 종료 조건 체크
                bool waveComplete = _monsterSpawner.IsWaveComplete();
                bool timeLimitExceeded = _waveManager.IsWaveTimeLimitExceeded();
                
                if (waveComplete || timeLimitExceeded)
                {
                    int completedWave = _waveManager.CurrentWave;
                    _waveManager.EndWave();
                    
                    var waveEndEvent = new WaveEndEvent { WaveNumber = completedWave };
                    OnGameEvent?.Invoke(waveEndEvent);
                    
                    // 다음 웨이브 준비 시작
                    _waveManager.StartWavePreparation();
                }
            }
            else if (!_waveManager.IsWaveActive && !_waveManager.IsWavePreparation)
            {
                // 초기 상태: 첫 웨이브 준비 시작
                _waveManager.StartWavePreparation();
            }
        }

        /// <summary>
        /// 몬스터 스폰 업데이트
        /// </summary>
        private void UpdateMonsterSpawn(float deltaTime)
        {
            var spawnedMonsters = _monsterSpawner.Update(deltaTime);
            foreach (var monster in spawnedMonsters)
            {
                var spawnEvent = new MonsterSpawnEvent { Monster = monster };
                OnGameEvent?.Invoke(spawnEvent);
            }

            // 오버플로우 체크
            if (_monsterSpawner.IsOverflow())
            {
                var gameOverEvent = new GameOverEvent { Reason = "Monster Overflow (80+ monsters)" };
                OnGameEvent?.Invoke(gameOverEvent);
            }
        }

        /// <summary>
        /// 전투 로직 업데이트
        /// </summary>
        private void UpdateCombat(float deltaTime)
        {
            var fieldUnits = _inventoryManager.FieldUnits;
            var activeMonsters = _monsterSpawner.GetActiveMonsters();

            _combatManager.UpdateCombat(
                deltaTime,
                fieldUnits,
                activeMonsters,
                OnGameEvent
            );
        }

        /// <summary>
        /// 유닛 업그레이드 이벤트 처리
        /// </summary>
        private void OnUnitUpgrade(UnitInstance unit)
        {
            var upgradeEvent = new UnitUpgradeEvent
            {
                UpgradedUnit = unit,
                NewStarLevel = unit.StarLevel
            };
            OnGameEvent?.Invoke(upgradeEvent);

            // 인벤토리 상태 동기화 이벤트 발행 (합성으로 인한 유닛 제거/업그레이드 반영)
            var inventoryEvent = new InventoryStateUpdateEvent
            {
                AllUnits = new System.Collections.Generic.List<UnitInstance>(_inventoryManager.AllUnits)
            };
            OnGameEvent?.Invoke(inventoryEvent);
        }

        // IGameServer 구현

        public void RequestPlaceUnit(long unitInstanceId, int gridIndex)
        {
            // 유닛 찾기
            UnitInstance? unit = null;
            foreach (var u in _inventoryManager.AllUnits)
            {
                if (u.InstanceID == unitInstanceId)
                {
                    unit = u;
                    break;
                }
            }

            if (unit == null)
            {
                Debug.LogWarning($"[ServerSimulator] RequestPlaceUnit: Unit {unitInstanceId} not found");
                return;
            }

            // 배치 검증
            if (!_gridSystem.CanPlaceUnit(gridIndex))
            {
                Debug.LogWarning($"[ServerSimulator] RequestPlaceUnit: GridIndex {gridIndex} is not available");
                return;
            }

            // 배치 로직 실행
            if (unit.IsOnBench())
            {
                // 대기석 → 필드
                if (_benchManager.TryDeployUnit(unit, gridIndex, _inventoryManager, RectGridUtils.TotalTiles))
                {
                    _gridSystem.PlaceUnit(unit, gridIndex);
                    
                    // 전투 상태 초기화 (마나 초기화 포함)
                    _combatManager.InitializeUnit(unit);
                    
                    var placeEvent = new PlaceUnitEvent
                    {
                        Unit = unit,
                        GridIndex = gridIndex
                    };
                    OnGameEvent?.Invoke(placeEvent);

                    // 인벤토리 상태 동기화 이벤트 발행 (GridIndex 변경 반영)
                    var inventoryEvent = new InventoryStateUpdateEvent
                    {
                        AllUnits = new System.Collections.Generic.List<UnitInstance>(_inventoryManager.AllUnits)
                    };
                    OnGameEvent?.Invoke(inventoryEvent);
                }
            }
            else if (unit.IsOnField())
            {
                // 필드 내 이동
                int fromGridIndex = unit.GridIndex;
                if (_gridSystem.MoveUnit(fromGridIndex, gridIndex))
                {
                    var moveEvent = new MoveUnitEvent
                    {
                        UnitInstanceId = unit.InstanceID,
                        FromGridIndex = fromGridIndex,
                        ToGridIndex = gridIndex
                    };
                    OnGameEvent?.Invoke(moveEvent);

                    // 인벤토리 상태 동기화 이벤트 발행 (GridIndex 변경 반영)
                    var inventoryEvent = new InventoryStateUpdateEvent
                    {
                        AllUnits = new System.Collections.Generic.List<UnitInstance>(_inventoryManager.AllUnits)
                    };
                    OnGameEvent?.Invoke(inventoryEvent);
                }
            }
        }

        public void RequestRemoveUnit(long unitInstanceId)
        {
            UnitInstance? unit = null;
            int gridIndex = -1;

            foreach (var u in _inventoryManager.AllUnits)
            {
                if (u.InstanceID == unitInstanceId)
                {
                    unit = u;
                    gridIndex = u.GridIndex;
                    break;
                }
            }

            if (unit == null)
            {
                Debug.LogWarning($"[ServerSimulator] RequestRemoveUnit: Unit {unitInstanceId} not found");
                return;
            }

            if (unit.IsOnField())
            {
                _gridSystem.RemoveUnit(gridIndex);
                _inventoryManager.RemoveUnit(unit);
                
                var removeEvent = new RemoveUnitEvent
                {
                    UnitInstanceId = unitInstanceId,
                    GridIndex = gridIndex
                };
                OnGameEvent?.Invoke(removeEvent);

                // 인벤토리 상태 동기화 이벤트 발행 (클라이언트 캐시 업데이트)
                var inventoryEvent = new InventoryStateUpdateEvent
                {
                    AllUnits = new System.Collections.Generic.List<UnitInstance>(_inventoryManager.AllUnits)
                };
                OnGameEvent?.Invoke(inventoryEvent);
            }
        }

        public void RequestSpawnMonster()
        {
            // 테스트용: 수동 스폰 요청
            // 실제로는 WaveManager를 통해 자동으로 처리됨
            Debug.Log("[ServerSimulator] RequestSpawnMonster: Manual spawn request (for testing)");
        }

        // 상점 시스템

        public void RequestBuyUnit(int slotIndex)
        {
            if (_unitDataTable == null || _shopProbabilityTable == null || _playerLevel == null)
            {
                var errorEvent = new GameErrorEvent
                {
                    ErrorCode = "NOT_INITIALIZED",
                    ErrorMessage = "서버가 초기화되지 않았습니다.",
                    RequestType = "RequestBuyUnit"
                };
                OnGameEvent?.Invoke(errorEvent);
                return;
            }

            int gold = _gold;
            var result = _shopManager.BuyUnit(
                slotIndex,
                ref gold,
                0, // Player ID (0 for local)
                _unitPoolManager,
                _inventoryManager,
                _benchManager,
                _mergeManager,
                _unitDataTable
            );

            if (!result.Success)
            {
                var errorEvent = new GameErrorEvent
                {
                    ErrorCode = "BUY_UNIT_FAILED",
                    ErrorMessage = result.FailureReason ?? "유닛 구매에 실패했습니다.",
                    RequestType = "RequestBuyUnit"
                };
                OnGameEvent?.Invoke(errorEvent);
                return;
            }

            // 골드 업데이트
            _gold = gold;

            // 이벤트 발행
            var shopEvent = new ShopStateUpdateEvent
            {
                ShopSlots = _shopManager.ShopSlots,
                IsLocked = _shopManager.IsLocked
            };
            OnGameEvent?.Invoke(shopEvent);

            var playerEvent = new PlayerStateUpdateEvent
            {
                Gold = _gold,
                Level = _playerLevel.Level,
                Experience = _playerLevel.Experience
            };
            OnGameEvent?.Invoke(playerEvent);

            // 유닛이 대기석에 배치되었으므로 PlaceUnitEvent 발행 (BenchIndex 포함)
            if (result.PurchasedUnit != null)
            {
                var placeEvent = new PlaceUnitEvent
                {
                    Unit = result.PurchasedUnit,
                    GridIndex = result.PurchasedUnit.BenchIndex // 대기석 인덱스 (음수로 처리하거나 별도 필드 필요할 수 있음)
                };
                OnGameEvent?.Invoke(placeEvent);
            }

            // 인벤토리 상태 동기화 이벤트 발행 (클라이언트 캐시 업데이트)
            var inventoryEvent = new InventoryStateUpdateEvent
            {
                AllUnits = new System.Collections.Generic.List<UnitInstance>(_inventoryManager.AllUnits)
            };
            OnGameEvent?.Invoke(inventoryEvent);
        }

        public void RequestReroll()
        {
            if (_unitDataTable == null || _shopProbabilityTable == null || _playerLevel == null)
            {
                var errorEvent = new GameErrorEvent
                {
                    ErrorCode = "NOT_INITIALIZED",
                    ErrorMessage = "서버가 초기화되지 않았습니다.",
                    RequestType = "RequestReroll"
                };
                OnGameEvent?.Invoke(errorEvent);
                return;
            }

            int gold = _gold;
            var result = _shopManager.Reroll(
                _playerLevel.Level,
                ref gold,
                _unitPoolManager,
                _unitDataTable,
                _shopProbabilityTable
            );

            if (!result.Success)
            {
                var errorEvent = new GameErrorEvent
                {
                    ErrorCode = "REROLL_FAILED",
                    ErrorMessage = result.FailureReason ?? "리롤에 실패했습니다.",
                    RequestType = "RequestReroll"
                };
                OnGameEvent?.Invoke(errorEvent);
                return;
            }

            // 골드 업데이트
            _gold = gold;

            // 이벤트 발행
            var shopEvent = new ShopStateUpdateEvent
            {
                ShopSlots = _shopManager.ShopSlots,
                IsLocked = _shopManager.IsLocked
            };
            OnGameEvent?.Invoke(shopEvent);

            var playerEvent = new PlayerStateUpdateEvent
            {
                Gold = _gold,
                Level = _playerLevel.Level,
                Experience = _playerLevel.Experience
            };
            OnGameEvent?.Invoke(playerEvent);
        }

        public void RequestBuyXP()
        {
            if (_playerLevel == null)
            {
                var errorEvent = new GameErrorEvent
                {
                    ErrorCode = "NOT_INITIALIZED",
                    ErrorMessage = "서버가 초기화되지 않았습니다.",
                    RequestType = "RequestBuyXP"
                };
                OnGameEvent?.Invoke(errorEvent);
                return;
            }

            int gold = _gold;
            var result = _shopManager.BuyXP(ref gold, _playerLevel);

            if (!result.Success)
            {
                var errorEvent = new GameErrorEvent
                {
                    ErrorCode = "BUY_XP_FAILED",
                    ErrorMessage = result.FailureReason ?? "경험치 구매에 실패했습니다.",
                    RequestType = "RequestBuyXP"
                };
                OnGameEvent?.Invoke(errorEvent);
                return;
            }

            // 골드 업데이트
            _gold = gold;

            // 이벤트 발행
            var playerEvent = new PlayerStateUpdateEvent
            {
                Gold = _gold,
                Level = _playerLevel.Level,
                Experience = _playerLevel.Experience
            };
            OnGameEvent?.Invoke(playerEvent);
        }

        public void RequestToggleLock()
        {
            if (_shopManager == null)
            {
                var errorEvent = new GameErrorEvent
                {
                    ErrorCode = "NOT_INITIALIZED",
                    ErrorMessage = "서버가 초기화되지 않았습니다.",
                    RequestType = "RequestToggleLock"
                };
                OnGameEvent?.Invoke(errorEvent);
                return;
            }

            _shopManager.ToggleLock();

            // 이벤트 발행
            var shopEvent = new ShopStateUpdateEvent
            {
                ShopSlots = _shopManager.ShopSlots,
                IsLocked = _shopManager.IsLocked
            };
            OnGameEvent?.Invoke(shopEvent);
        }

        // 유닛 관리

        public void RequestSellUnit(long unitInstanceId)
        {
            if (_unitDataTable == null)
            {
                var errorEvent = new GameErrorEvent
                {
                    ErrorCode = "NOT_INITIALIZED",
                    ErrorMessage = "서버가 초기화되지 않았습니다.",
                    RequestType = "RequestSellUnit"
                };
                OnGameEvent?.Invoke(errorEvent);
                return;
            }

            UnitInstance? unit = null;
            foreach (var u in _inventoryManager.AllUnits)
            {
                if (u.InstanceID == unitInstanceId)
                {
                    unit = u;
                    break;
                }
            }

            if (unit == null)
            {
                var errorEvent = new GameErrorEvent
                {
                    ErrorCode = "UNIT_NOT_FOUND",
                    ErrorMessage = $"유닛을 찾을 수 없습니다: {unitInstanceId}",
                    RequestType = "RequestSellUnit"
                };
                OnGameEvent?.Invoke(errorEvent);
                return;
            }

            int gridIndex = unit.GridIndex;
            var sellResult = _sellManager.SellUnit(
                unit,
                _unitDataTable,
                _inventoryManager,
                _unitPoolManager
            );

            if (!sellResult.Success)
            {
                var errorEvent = new GameErrorEvent
                {
                    ErrorCode = "SELL_UNIT_FAILED",
                    ErrorMessage = "유닛 판매에 실패했습니다.",
                    RequestType = "RequestSellUnit"
                };
                OnGameEvent?.Invoke(errorEvent);
                return;
            }

            // 필드에 있던 경우 GridSystem에서도 제거
            if (unit.IsOnField())
            {
                _gridSystem.RemoveUnit(gridIndex);
            }

            // 골드 추가
            _gold += sellResult.RefundGold;

            // 이벤트 발행
            var removeEvent = new RemoveUnitEvent
            {
                UnitInstanceId = unitInstanceId,
                GridIndex = gridIndex
            };
            OnGameEvent?.Invoke(removeEvent);

            var playerEvent = new PlayerStateUpdateEvent
            {
                Gold = _gold,
                Level = _playerLevel?.Level ?? 1,
                Experience = _playerLevel?.Experience ?? 0
            };
            OnGameEvent?.Invoke(playerEvent);

            // 인벤토리 상태 동기화 이벤트 발행 (클라이언트 캐시 업데이트)
            var inventoryEvent = new InventoryStateUpdateEvent
            {
                AllUnits = new System.Collections.Generic.List<UnitInstance>(_inventoryManager.AllUnits)
            };
            OnGameEvent?.Invoke(inventoryEvent);
        }

        public void RequestMoveUnitToBench(long unitInstanceId, int benchIndex)
        {
            if (benchIndex < 0 || benchIndex >= 9)
            {
                var errorEvent = new GameErrorEvent
                {
                    ErrorCode = "INVALID_BENCH_INDEX",
                    ErrorMessage = $"잘못된 대기석 인덱스입니다: {benchIndex}",
                    RequestType = "RequestMoveUnitToBench"
                };
                OnGameEvent?.Invoke(errorEvent);
                return;
            }

            UnitInstance? unit = null;
            foreach (var u in _inventoryManager.AllUnits)
            {
                if (u.InstanceID == unitInstanceId)
                {
                    unit = u;
                    break;
                }
            }

            if (unit == null)
            {
                var errorEvent = new GameErrorEvent
                {
                    ErrorCode = "UNIT_NOT_FOUND",
                    ErrorMessage = $"유닛을 찾을 수 없습니다: {unitInstanceId}",
                    RequestType = "RequestMoveUnitToBench"
                };
                OnGameEvent?.Invoke(errorEvent);
                return;
            }

            int fromGridIndex = unit.IsOnField() ? unit.GridIndex : -1;
            bool success = _benchManager.TryMoveUnit(unit, benchIndex, _inventoryManager);

            if (!success)
            {
                var errorEvent = new GameErrorEvent
                {
                    ErrorCode = "MOVE_TO_BENCH_FAILED",
                    ErrorMessage = "대기석으로 이동에 실패했습니다.",
                    RequestType = "RequestMoveUnitToBench"
                };
                OnGameEvent?.Invoke(errorEvent);
                return;
            }

            // 필드에 있던 경우 GridSystem에서 제거
            if (fromGridIndex >= 0)
            {
                _gridSystem.RemoveUnit(fromGridIndex);
            }

            // 이벤트 발행
            var moveEvent = new MoveUnitEvent
            {
                UnitInstanceId = unitInstanceId,
                FromGridIndex = fromGridIndex,
                ToGridIndex = -1 // 대기석은 -1로 표시
            };
            OnGameEvent?.Invoke(moveEvent);

            // 인벤토리 상태 동기화 이벤트 발행 (클라이언트 캐시 업데이트)
            var inventoryEvent = new InventoryStateUpdateEvent
            {
                AllUnits = new System.Collections.Generic.List<UnitInstance>(_inventoryManager.AllUnits)
            };
            OnGameEvent?.Invoke(inventoryEvent);
        }

        public void RequestRecallUnit(long unitInstanceId)
        {
            UnitInstance? unit = null;
            foreach (var u in _inventoryManager.AllUnits)
            {
                if (u.InstanceID == unitInstanceId)
                {
                    unit = u;
                    break;
                }
            }

            if (unit == null)
            {
                var errorEvent = new GameErrorEvent
                {
                    ErrorCode = "UNIT_NOT_FOUND",
                    ErrorMessage = $"유닛을 찾을 수 없습니다: {unitInstanceId}",
                    RequestType = "RequestRecallUnit"
                };
                OnGameEvent?.Invoke(errorEvent);
                return;
            }

            if (!unit.IsOnField())
            {
                var errorEvent = new GameErrorEvent
                {
                    ErrorCode = "UNIT_NOT_ON_FIELD",
                    ErrorMessage = "필드에 있는 유닛만 복귀할 수 있습니다.",
                    RequestType = "RequestRecallUnit"
                };
                OnGameEvent?.Invoke(errorEvent);
                return;
            }

            int fromGridIndex = unit.GridIndex;
            bool success = _benchManager.TryRecallUnit(unit, _inventoryManager);

            if (!success)
            {
                var errorEvent = new GameErrorEvent
                {
                    ErrorCode = "RECALL_FAILED",
                    ErrorMessage = "대기석이 가득 찼습니다.",
                    RequestType = "RequestRecallUnit"
                };
                OnGameEvent?.Invoke(errorEvent);
                return;
            }

            // GridSystem에서 제거
            _gridSystem.RemoveUnit(fromGridIndex);

            // 이벤트 발행
            var moveEvent = new MoveUnitEvent
            {
                UnitInstanceId = unitInstanceId,
                FromGridIndex = fromGridIndex,
                ToGridIndex = -1 // 대기석은 -1로 표시
            };
            OnGameEvent?.Invoke(moveEvent);

            // 인벤토리 상태 동기화 이벤트 발행 (클라이언트 캐시 업데이트)
            var inventoryEvent = new InventoryStateUpdateEvent
            {
                AllUnits = new System.Collections.Generic.List<UnitInstance>(_inventoryManager.AllUnits)
            };
            OnGameEvent?.Invoke(inventoryEvent);
        }

        // Internal Getters (ServerSimulator 내부 및 GameLogicManager에서만 사용)
        // 클라이언트는 Request 메서드를 통해 접근해야 함

        internal GridSystem GridSystem => _gridSystem;
        internal InventoryManager InventoryManager => _inventoryManager;
        internal BenchManager BenchManager => _benchManager;
        internal MergeManager MergeManager => _mergeManager;
        internal SellManager SellManager => _sellManager;
        internal ShopManager ShopManager => _shopManager;
        internal UnitPoolManager UnitPoolManager => _unitPoolManager;
        internal ShopProbabilityTable ShopProbabilityTable => _shopProbabilityTable;
        internal PlayerLevel PlayerLevel => _playerLevel;
        internal WaveManager WaveManager => _waveManager;
        internal MonsterSpawner MonsterSpawner => _monsterSpawner;
        internal UnitDataTable UnitDataTable => _unitDataTable;
        internal LevelDataTable LevelDataTable => _levelDataTable;
        internal int Gold => _gold;

        /// <summary>
        /// 골드 설정 (게임 상태 업데이트)
        /// </summary>
        public void SetGold(int gold)
        {
            _gold = gold;
            var stateEvent = new GameStateUpdateEvent
            {
                Gold = _gold,
                Level = _playerLevel?.Level ?? 1,
                Experience = _playerLevel?.Experience ?? 0
            };
            OnGameEvent?.Invoke(stateEvent);
        }

        /// <summary>
        /// 데이터 테이블 설정 (GameManager에서 호출)
        /// </summary>
        public void SetDataTables(UnitDataTable unitDataTable, LevelDataTable levelDataTable, int initialLevel = 3, int initialExperience = 0)
        {
            _unitDataTable = unitDataTable;
            _levelDataTable = levelDataTable;
            
            _unitPoolManager.Initialize(unitDataTable);
            _shopProbabilityTable = new ShopProbabilityTable(levelDataTable);
            _playerLevel = new PlayerLevel(levelDataTable, initialLevel, initialExperience);
            
            // 초기 상태 전송
            SendInitialState();
        }

        /// <summary>
        /// 몬스터 및 웨이브 데이터 테이블 설정 (GameManager에서 호출)
        /// </summary>
        public void SetMonsterWaveDataTables(MonsterDataTable monsterDataTable, WaveDataTable waveDataTable)
        {
            _monsterDataTable = monsterDataTable;
            _waveDataTable = waveDataTable;

            // MonsterSpawner에 몬스터 데이터 등록
            foreach (var monsterData in monsterDataTable.GetAllMonsterData())
            {
                RegisterMonsterData(monsterData);
            }

            // WaveManager에 웨이브 데이터 등록
            foreach (var waveData in waveDataTable.GetAllWaveData())
            {
                _waveManager.AddWaveData(waveData);
            }

            // 초기 웨이브 준비 시작
            _waveManager.StartWavePreparation();
        }

        /// <summary>
        /// 몬스터 데이터 등록
        /// </summary>
        public void RegisterMonsterData(MonsterData monsterData)
        {
            if (monsterData != null)
            {
                _monsterDataMap[monsterData.Id] = monsterData;
                _monsterSpawner.RegisterMonsterData(monsterData);
            }
        }

        /// <summary>
        /// 초기 상태 전송 (클라이언트 동기화)
        /// </summary>
        private void SendInitialState()
        {
            // 상점 상태
            var shopEvent = new ShopStateUpdateEvent
            {
                ShopSlots = _shopManager.ShopSlots,
                IsLocked = _shopManager.IsLocked
            };
            OnGameEvent?.Invoke(shopEvent);

            // 플레이어 상태
            var playerEvent = new PlayerStateUpdateEvent
            {
                Gold = _gold,
                Level = _playerLevel?.Level ?? 1,
                Experience = _playerLevel?.Experience ?? 0
            };
            OnGameEvent?.Invoke(playerEvent);

            // 인벤토리 상태 (필요시)
            var inventoryEvent = new InventoryStateUpdateEvent
            {
                AllUnits = new System.Collections.Generic.List<UnitInstance>(_inventoryManager.AllUnits)
            };
            OnGameEvent?.Invoke(inventoryEvent);
        }

        private void OnDestroy()
        {
            if (_mergeManager != null)
            {
                _mergeManager.OnUnitUpgrade -= OnUnitUpgrade;
            }
        }
    }
}

